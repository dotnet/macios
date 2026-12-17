// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.DotNet.XHarness.Common.Execution;
using Microsoft.DotNet.XHarness.Common.Logging;
using Microsoft.DotNet.XHarness.Common.Utilities;
using Microsoft.DotNet.XHarness.iOS.Shared.Execution;
using Microsoft.DotNet.XHarness.iOS.Shared.Logging;

namespace Xharness {
	static class ProcessDiagnostics {
		public static async Task CollectSimulatorLifecycleAsync (IMlaunchProcessManager processManager, ILogs logs, ILog mainLog, string udid, string bundleIdentifier, TimeSpan timeout, string logName = "simulator-lifecycle.log", string description = "Simulator SpringBoard and test app lifecycle")
		{
			try {
				using var log = logs.Create (logName, description);
				var identifier = bundleIdentifier.Replace ("\\", "\\\\").Replace ("\"", "\\\"");
				var predicate = $"process == \"SpringBoard\" OR (process == \"runningboardd\" AND eventMessage CONTAINS \"{identifier}\")";
				await RunToolAsync (processManager, log, Path.Combine (processManager.XcodeRoot, "Contents", "Developer", "usr", "bin", "simctl"),
					"spawn", udid, "log", "show", "--style", "compact", "--last", $"{Math.Ceiling (timeout.TotalSeconds)}s", "--predicate", predicate);
			} catch (IOException ex) {
				mainLog.WriteLine ($"Could not write simulator lifecycle log: {ex.Message}");
			} catch (UnauthorizedAccessException ex) {
				mainLog.WriteLine ($"Could not write simulator lifecycle log: {ex.Message}");
			}
		}

		public static bool TryParsePid (string line, string bundleIdentifier, out int pid)
		{
			pid = -1;
			if (line.StartsWith ("[", StringComparison.Ordinal)) {
				var end = line.IndexOf ("] ", StringComparison.Ordinal);
				if (end > 0 && TimeSpan.TryParse (line.Substring (1, end - 1), out _))
					line = line.Substring (end + 2);
			}

			const string launched = "Application launched. PID = ";
			if (line.StartsWith (launched, StringComparison.Ordinal))
				line = line.Substring (launched.Length);
			else if (line.StartsWith ("Xamarin.Hosting: Launched ", StringComparison.Ordinal) && line.Contains (" with pid ", StringComparison.Ordinal))
				line = line.Substring (line.LastIndexOf (" with pid ", StringComparison.Ordinal) + " with pid ".Length);
			else if (line.StartsWith (bundleIdentifier + ": ", StringComparison.Ordinal))
				line = line.Substring (bundleIdentifier.Length + 2);
			else
				return false;

			return int.TryParse (line, out pid) && pid > 0;
		}

		public static async Task CollectAndTerminateAsync (IProcessManager processManager, ILogs logs, ILog log, int pid, string? executable, DateTime started, List<(int Pid, DateTime StartTime)>? descendants = null)
		{
			if (pid <= 0 || string.IsNullOrEmpty (executable)) {
				log.WriteLine ("Cannot collect hang diagnostics without a test app PID and executable.");
				return;
			}

			try {
				using var process = Process.GetProcessById (pid);
				var path = process.MainModule?.FileName;
				var startTime = process.StartTime.ToUniversalTime ();
				if (path is null || Path.GetFileName (path) != executable || startTime != started) {
					log.WriteLine ($"Skipping diagnostics for PID {pid}: it does not match the test app '{executable}' launched at {started:O}.");
					return;
				}

				// Watch for the app to exit before collecting diagnostics, so that we still wait for its crash report if it exits in the meantime.
				var exitTask = process.WaitForExitAsync ();
				try {
					using var diagnosticLog = logs.Create ($"hang-diagnostics-{pid}.log", "Hang diagnostic collection");
					await RunToolAsync (processManager, diagnosticLog, "/bin/ps", "-p", pid.ToString (), "-o", "pid,ppid,state,etime,command");
					var samplePath = logs.CreateFile ($"native-stacks-{pid}.txt", "Native stacks of hung test app");
					await SampleAsync (processManager, diagnosticLog, pid, samplePath);

					var stackTool = FindTool ("dotnet-stack");
					if (exitTask.IsCompleted || !IsSameProcess (pid, path, startTime)) {
						log.WriteLine ($"Skipping further diagnostics for PID {pid}: the test app exited or its identity changed.");
					} else if (stackTool is not null) {
						using var stackLog = logs.Create ($"managed-stacks-{pid}.txt", "Managed stacks of hung test app");
						await RunToolAsync (processManager, stackLog, stackTool, "report", "--process-id", pid.ToString ());
					} else {
						diagnosticLog.WriteLine ("dotnet-stack is not on PATH, so managed stacks were not collected. CoreCLR apps need that tool and diagnostics enabled. Mono and NativeAOT cannot use it.");
					}
				} catch (IOException ex) {
					log.WriteLine ($"Could not write hang diagnostics for PID {pid}: {ex.Message}");
				} catch (UnauthorizedAccessException ex) {
					log.WriteLine ($"Could not write hang diagnostics for PID {pid}: {ex.Message}");
				}

				try {
					// Recheck identity after collection: the app may have exited and its PID may have been reused.
					if (exitTask.IsCompleted || !IsSameProcess (pid, path, startTime)) {
						if (await HasExitedAsync (exitTask)) {
							log.WriteLine ($"Test app PID {pid} exited during diagnostic collection.");
							await WaitForCrashReportAsync (pid, executable, startTime, log);
						} else {
							log.WriteLine ($"Skipping termination of PID {pid}: process identity changed during diagnostic collection.");
						}
						return;
					}

					// The app's child processes are reparented once the app exits, so record them right before terminating it.
					descendants?.AddRange (GetDescendants (pid, log));

					log.WriteLine ($"Sending SIGABRT to test app PID {pid} to request a crash report.");
					await RunToolAsync (processManager, log, "/bin/kill", "-ABRT", pid.ToString ());
					if (!exitTask.IsCompleted && IsSameProcess (pid, path, startTime)) {
						// A stopped app cannot handle SIGABRT until it is resumed. Its original state was captured above.
						await RunToolAsync (processManager, log, "/bin/kill", "-CONT", pid.ToString ());
					}
					if (!await exitTask.TimeoutAfter (TimeSpan.FromSeconds (5))) {
						if (!IsSameProcess (pid, path, startTime)) {
							if (await HasExitedAsync (exitTask))
								await WaitForCrashReportAsync (pid, executable, startTime, log);
							else
								log.WriteLine ($"Skipping SIGKILL for PID {pid}: process identity changed.");
							return;
						}
						log.WriteLine ($"Test app PID {pid} did not exit after SIGABRT; sending SIGKILL.");
						process.Kill ();
					} else {
						await WaitForCrashReportAsync (pid, executable, startTime, log);
					}
				} catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or Win32Exception) {
					if (await HasExitedAsync (exitTask))
						await WaitForCrashReportAsync (pid, executable, startTime, log);
					else
						log.WriteLine ($"Could not inspect or terminate test app PID {pid}: {ex.Message}");
				}
			} catch (ArgumentException ex) {
				log.WriteLine ($"Test app PID {pid} is no longer available for diagnostics or termination: {ex.Message}");
			} catch (InvalidOperationException ex) {
				log.WriteLine ($"Could not inspect or terminate test app PID {pid}: {ex.Message}");
			} catch (Win32Exception ex) {
				log.WriteLine ($"Cannot collect hang diagnostics for PID {pid}: {ex.Message}");
			}
		}

		static async Task WaitForCrashReportAsync (int pid, string executable, DateTime started, ILog log)
		{
			var directory = Path.Combine (Environment.GetFolderPath (Environment.SpecialFolder.UserProfile), "Library", "Logs", "DiagnosticReports");
			if (!Directory.Exists (directory)) {
				log.WriteLine ($"Crash report directory does not exist: {directory}");
				return;
			}

			var watch = Stopwatch.StartNew ();
			while (watch.Elapsed < TimeSpan.FromSeconds (30)) {
				try {
					foreach (var path in Directory.EnumerateFiles (directory)) {
						try {
							if (!Path.GetFileName (path).StartsWith (executable + "-", StringComparison.Ordinal) || File.GetLastWriteTimeUtc (path) < started)
								continue;
							if (path.EndsWith (".ips", StringComparison.Ordinal)) {
								using var reader = File.OpenText (path);
								var header = reader.ReadLine ();
								var body = reader.ReadToEnd ();
								using var document = JsonDocument.Parse (body.Length > 0 ? body : header ?? "");
								if (document.RootElement.ValueKind != JsonValueKind.Object || !document.RootElement.TryGetProperty ("pid", out var reportPid) || reportPid.ValueKind != JsonValueKind.Number || !reportPid.TryGetInt32 (out var value) || value != pid)
									continue;
							} else if (path.EndsWith (".crash", StringComparison.Ordinal)) {
								using var reader = File.OpenText (path);
								var processLine = reader.ReadLine ();
								if (processLine is null || !processLine.StartsWith ("Process:", StringComparison.Ordinal) || !processLine.TrimEnd ().EndsWith ($"[{pid}]", StringComparison.Ordinal))
									continue;
							} else {
								continue;
							}
							log.WriteLine ($"Test app crash report is ready for collection: {path}");
							return;
						} catch (IOException ex) {
							log.WriteLine ($"Could not read pending test app crash report '{path}': {ex.Message}");
						} catch (UnauthorizedAccessException ex) {
							log.WriteLine ($"Could not read pending test app crash report '{path}': {ex.Message}");
						} catch (JsonException ex) {
							log.WriteLine ($"Test app crash report '{path}' is not yet readable: {ex.Message}");
						}
					}
				} catch (IOException ex) {
					log.WriteLine ($"Could not read pending test app crash report: {ex.Message}");
				} catch (UnauthorizedAccessException ex) {
					log.WriteLine ($"Could not read pending test app crash report: {ex.Message}");
					return;
				}
				await Task.Delay (TimeSpan.FromSeconds (1));
			}
			log.WriteLine ($"No crash report for test app PID {pid} was found within 30 seconds.");
		}

		public static List<(int Pid, DateTime StartTime)> GetDescendants (int pid, ILog log)
		{
			var rv = new List<(int Pid, DateTime StartTime)> ();
			try {
				var children = new Dictionary<int, List<int>> ();
				using var ps = new Process ();
				ps.StartInfo.FileName = "/bin/ps";
				ps.StartInfo.ArgumentList.Add ("-A");
				ps.StartInfo.ArgumentList.Add ("-o");
				ps.StartInfo.ArgumentList.Add ("pid=,ppid=");
				ps.StartInfo.RedirectStandardOutput = true;
				ps.Start ();
				var output = ps.StandardOutput.ReadToEnd ();
				ps.WaitForExit ();
				foreach (var line in output.Split ('\n', StringSplitOptions.RemoveEmptyEntries)) {
					var fields = line.Split (' ', StringSplitOptions.RemoveEmptyEntries);
					if (fields.Length != 2 || !int.TryParse (fields [0], out var child) || !int.TryParse (fields [1], out var parent))
						continue;
					if (!children.TryGetValue (parent, out var list))
						children [parent] = list = new List<int> ();
					list.Add (child);
				}

				var pending = new Queue<int> ();
				pending.Enqueue (pid);
				while (pending.Count > 0) {
					if (!children.TryGetValue (pending.Dequeue (), out var list))
						continue;
					foreach (var child in list) {
						pending.Enqueue (child);
						try {
							using var process = Process.GetProcessById (child);
							rv.Add ((child, process.StartTime.ToUniversalTime ()));
						} catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or Win32Exception) {
							// The process already exited.
						}
					}
				}
			} catch (Exception ex) when (ex is InvalidOperationException or Win32Exception) {
				log.WriteLine ($"Could not list the child processes of PID {pid}: {ex.Message}");
			}
			return rv;
		}

		// Kills the given processes and all their current descendants, skipping processes whose PID was reused.
		public static void KillProcessTrees (List<(int Pid, DateTime StartTime)> processes, ILog log)
		{
			var targets = new List<(int Pid, DateTime StartTime)> ();
			foreach (var entry in processes) {
				if (!IsRunning (entry))
					continue;
				targets.Add (entry);
				targets.AddRange (GetDescendants (entry.Pid, log));
			}

			var killed = new HashSet<int> ();
			foreach (var (pid, startTime) in targets) {
				if (!killed.Add (pid))
					continue;
				try {
					using var process = Process.GetProcessById (pid);
					if (process.StartTime.ToUniversalTime () != startTime)
						continue;
					log.WriteLine ($"Killing child process {pid} of the timed out test app.");
					process.Kill ();
				} catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or Win32Exception) {
					// The process already exited.
				}
			}
		}

		static bool IsRunning ((int Pid, DateTime StartTime) entry)
		{
			try {
				using var process = Process.GetProcessById (entry.Pid);
				return process.StartTime.ToUniversalTime () == entry.StartTime;
			} catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or Win32Exception) {
				return false;
			}
		}

		static bool IsSameProcess (int pid, string path, DateTime startTime)
		{
			try {
				using var process = Process.GetProcessById (pid);
				return process.StartTime.ToUniversalTime () == startTime && process.MainModule?.FileName == path;
			} catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or Win32Exception) {
				// The process exited.
				return false;
			}
		}

		static async Task<bool> HasExitedAsync (Task exitTask)
		{
			return await Task.WhenAny (exitTask, Task.Delay (TimeSpan.FromSeconds (1))) == exitTask && exitTask.IsCompletedSuccessfully;
		}

		static string? FindTool (string tool)
		{
			foreach (var directory in (Environment.GetEnvironmentVariable ("PATH") ?? "").Split (Path.PathSeparator)) {
				if (string.IsNullOrEmpty (directory))
					continue;
				var path = Path.Combine (directory, tool);
				if (File.Exists (path))
					return path;
			}
			return null;
		}

		public static Task SampleAsync (IProcessManager processManager, ILog log, int pid, string samplePath)
			=> RunToolAsync (processManager, log, "/usr/bin/sample", pid.ToString (), "3", "10", "-file", samplePath);

		static async Task RunToolAsync (IProcessManager processManager, ILog log, string tool, params string [] arguments)
		{
			try {
				using var process = new Process ();
				process.StartInfo.FileName = tool;
				foreach (var argument in arguments)
					process.StartInfo.ArgumentList.Add (argument);
				var result = await processManager.RunAsync (process, log, TimeSpan.FromSeconds (15), diagnostics: false);
				if (!result.Succeeded)
					log.WriteLine ($"Diagnostic command '{tool}' failed (exit code {result.ExitCode}, timed out: {result.TimedOut}).");
			} catch (Win32Exception ex) {
				log.WriteLine ($"Could not start diagnostic command '{tool}': {ex.Message}");
			} catch (InvalidOperationException ex) {
				log.WriteLine ($"Could not run diagnostic command '{tool}': {ex.Message}");
			}
		}
	}
}
