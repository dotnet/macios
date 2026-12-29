// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.DotNet.XHarness.Common.CLI;
using Microsoft.DotNet.XHarness.Common.Execution;
using Microsoft.DotNet.XHarness.Common.Logging;
using Microsoft.DotNet.XHarness.iOS.Shared.Execution;
using Microsoft.DotNet.XHarness.iOS.Shared.Hardware;
using Microsoft.DotNet.XHarness.iOS.Shared.Logging;
using Microsoft.DotNet.XHarness.iOS.Shared.Utilities;

namespace Xharness {
	sealed class SimulatorServiceRecovery (IMlaunchProcessManager processManager, ILogs logs, ILog log, string udid, bool inCI) {
		const string ServiceLabel = "com.apple.CoreSimulator.CoreSimulatorService";
		internal const string HostGpuHangMessage = "Simulators can't be used: CoreSimulator is stuck in the GPU driver on this machine. See https://github.com/dotnet/macios/issues/27952.";
		static readonly string? hostGpuHangMarker = Environment.GetEnvironmentVariable ("XHARNESS_HOST_GPU_HANG_MARKER");
		static readonly TimeSpan queryTimeout = TimeSpan.FromSeconds (15);
		static readonly TimeSpan diagnosticTime = TimeSpan.FromMinutes (1);
		// The GPU driver hang affects the whole machine, so remember it for the rest of this process.
		static int hostGpuHung;

		public static bool IsHostGpuHung => Volatile.Read (ref hostGpuHung) != 0;

		internal static bool HasHostGpuHangMarker () => File.Exists (hostGpuHangMarker);

		static readonly SemaphoreSlim verboseLoggingSetup = new (1);
		static readonly HashSet<string> verboseLoggingEnabled = new (StringComparer.OrdinalIgnoreCase);

		public static async Task<bool> PrepareSimulatorAsync (ISimulatorDevice simulator, ILog log, params string [] bundleIdentifiers)
		{
			await verboseLoggingSetup.WaitAsync ();
			try {
				// Preparing the simulator erases its data, including logging settings.
				verboseLoggingEnabled.Remove (simulator.UDID);
				return await simulator.PrepareSimulator (log, bundleIdentifiers);
			} finally {
				verboseLoggingSetup.Release ();
			}
		}

		public async Task EnableVerboseLoggingAsync ()
		{
			await verboseLoggingSetup.WaitAsync ();
			try {
				if (verboseLoggingEnabled.Contains (udid)) {
					log.WriteLine ($"Verbose logging already enabled for simulator {udid}; skipping setup.");
					return;
				}

				log.WriteLine ("Enabling verbose logging");
				await RetryOnTimeoutAsync (EnableVerboseLoggingCoreAsync);
				verboseLoggingEnabled.Add (udid);
				log.WriteLine ("Enabled verbose logging");
			} finally {
				verboseLoggingSetup.Release ();
			}
		}

		async Task EnableVerboseLoggingCoreAsync ()
		{
			using var process = new Process ();
			var args = new MlaunchArguments {
				new SimulatorUDIDArgument (udid),
				new LaunchSimulatorArgument (),
			};
			var timeout = TimeSpan.FromMinutes (2);
			var execution = processManager.RunAsync (process, args, log, timeout + diagnosticTime, verbosity: 2, diagnostics: false);
			var boot = await WaitForCommandAsync (process, execution, timeout, "mlaunch boot");
			CheckResult (boot, "mlaunch boot");

			await RunSimctlAsync (log, queryTimeout, "logverbose", udid, "enable");
			await ShutdownAsync ();
		}

		public async Task<bool> IsServiceUnresponsiveAsync (Process mlaunch)
		{
			try {
				using var output = new MemoryLog { Timestamp = false };
				await ListDeviceAsync (output);
				return false;
			} catch (TimeoutException ex) {
				log.WriteLine (ex.Message);
				await SampleCommandAsync (mlaunch, "mlaunch");
				return true;
			} catch (HostGpuHangException) {
				return true;
			} catch (Exception ex) when (ex is InvalidOperationException or Win32Exception) {
				log.WriteLine ($"Could not check whether CoreSimulatorService is responding: {ex.Message}");
				return false;
			}
		}

		public async Task<bool> TryResetSimulatorAsync ()
		{
			if (!await TryRestartServiceAsync ())
				return false;

			// The old launcher may have started the app without reporting a PID.
			// Shut the device down before letting a new attempt use it.
			try {
				await ShutdownAsync ();
				return true;
			} catch (Exception ex) when (ex is TimeoutException or InvalidOperationException or Win32Exception or JsonException or KeyNotFoundException or HostGpuHangException) {
				log.WriteLine ($"Could not shut down simulator {udid} after restarting CoreSimulatorService: {ex.Message}");
				return false;
			}
		}

		async Task ShutdownAsync ()
		{
			var result = await ExecuteSimctlAsync (log, TimeSpan.FromMinutes (1), "shutdown", udid);
			// A second shutdown can race with the first. Verify the device state instead.
			if (result.ExitCode != 149)
				CheckResult (result, "simctl shutdown");
			await WaitForShutdownAsync ();
		}

		public async Task<bool> TryRestartServiceAsync ()
		{
			if (IsHostGpuHung) {
				log.WriteLine ("Not restarting CoreSimulatorService, because it's stuck in the GPU driver. See https://github.com/dotnet/macios/issues/27952.");
				return false;
			}
			if (!inCI) {
				log.WriteLine ("Automatic restart of CoreSimulatorService is only enabled on CI.");
				return false;
			}

			try {
				using var service = await FindServiceAsync ();
				if (service is not null && !service.HasExited) {
					if (service.ProcessName is not (ServiceLabel or "CoreSimulatorService"))
						throw new InvalidOperationException ($"PID {service.Id} is no longer CoreSimulatorService.");
					log.WriteLine ($"Stopping CoreSimulatorService (PID {service.Id}); the next simulator command will start it again.");
					service.Kill ();
					await service.WaitForExitAsync ().WaitAsync (queryTimeout);
				}
				return true;
			} catch (Exception ex) when (ex is InvalidOperationException or Win32Exception or TimeoutException) {
				log.WriteLine ($"Could not restart CoreSimulatorService: {ex.Message}");
				return false;
			}
		}

		async Task RetryOnTimeoutAsync (Func<Task> operation)
		{
			ThrowIfHostGpuHung ();
			try {
				await operation ();
			} catch (TimeoutException ex) {
				log.WriteLine (ex.Message);
				if (!await TryRestartServiceAsync ())
					throw;
				log.WriteLine ("Retrying the simulator operation.");
				await operation ();
			}
		}

		async Task WaitForShutdownAsync ()
		{
			var watch = Stopwatch.StartNew ();
			log.WriteLine ($"Waiting for simulator {udid} to shut down.");
			while (watch.Elapsed < TimeSpan.FromMinutes (1)) {
				if (await IsShutdownAsync ()) {
					log.WriteLine ($"Simulator {udid} is shut down.");
					return;
				}
				await Task.Delay (TimeSpan.FromSeconds (1));
			}
			await SampleServiceAsync ();
			throw new TimeoutException ($"Simulator {udid} did not reach Shutdown within one minute.");
		}

		async Task<bool> IsShutdownAsync ()
		{
			using var output = new MemoryLog { Timestamp = false };
			await ListDeviceAsync (output);
			using var json = JsonDocument.Parse (output.ToString ());
			foreach (var runtime in json.RootElement.GetProperty ("devices").EnumerateObject ()) {
				foreach (var device in runtime.Value.EnumerateArray ()) {
					if (device.GetProperty ("udid").GetString () == udid)
						return device.GetProperty ("state").GetString () == "Shutdown";
				}
			}
			throw new InvalidOperationException ($"Simulator {udid} was not found in simctl's device list.");
		}

		Task ListDeviceAsync (ILog output)
			=> RunSimctlAsync (output, queryTimeout, "list", "--json", "devices", udid);

		async Task RunSimctlAsync (ILog output, TimeSpan timeout, params string [] arguments)
			=> CheckResult (await ExecuteSimctlAsync (output, timeout, arguments), $"simctl {arguments [0]}");

		async Task<ProcessExecutionResult> ExecuteSimctlAsync (ILog output, TimeSpan timeout, params string [] arguments)
		{
			using var process = new Process ();
			process.StartInfo.FileName = Path.Combine (processManager.XcodeRoot, "Contents", "Developer", "usr", "bin", "simctl");
			foreach (var argument in arguments)
				process.StartInfo.ArgumentList.Add (argument);
			// Keep command and exit messages out of the JSON output.
			var execution = processManager.RunAsync (process, log, output, log, timeout + diagnosticTime, diagnostics: false);
			return await WaitForCommandAsync (process, execution, timeout, $"simctl {arguments [0]}");
		}

		async Task<ProcessExecutionResult> WaitForCommandAsync (Process process, Task<ProcessExecutionResult> execution, TimeSpan timeout, string command)
		{
			ProcessExecutionResult result;
			try {
				result = await execution.WaitAsync (timeout);
			} catch (TimeoutException) {
				log.WriteLine ($"{command} did not respond within {timeout}. Collecting simulator hang diagnostics.");
				try {
					await Task.WhenAll (SampleCommandAsync (process, command), SampleServiceAsync ());
				} finally {
					if (!process.HasExited)
						await processManager.KillTreeAsync (process, log, diagnostics: false);
					await execution;
				}
				ThrowIfHostGpuHung ();
				throw new TimeoutException ($"{command} timed out for simulator {udid}.");
			}
			if (result.TimedOut)
				throw new TimeoutException ($"{command} timed out for simulator {udid}.");
			return result;
		}

		void CheckResult (ProcessExecutionResult result, string command)
		{
			if (!result.Succeeded)
				throw new InvalidOperationException ($"{command} failed for simulator {udid} (exit code {result.ExitCode}).");
		}

		async Task<Process?> FindServiceAsync ()
		{
			using var output = new MemoryLog { Timestamp = false };
			using var process = new Process ();
			process.StartInfo.FileName = "/bin/launchctl";
			process.StartInfo.ArgumentList.Add ("list");
			var result = await processManager.RunAsync (process, log, output, log, queryTimeout, diagnostics: false);
			if (!result.Succeeded)
				throw new InvalidOperationException ($"launchctl list failed (exit code {result.ExitCode}, timed out: {result.TimedOut}).");

			foreach (var line in output.ToString ().Split ('\n')) {
				var columns = line.TrimEnd ().Split ('\t');
				if (columns.Length == 3 && columns [2] == ServiceLabel && int.TryParse (columns [0], out var pid) && pid > 0) {
					try {
						return Process.GetProcessById (pid);
					} catch (ArgumentException) {
						break;
					}
				}
			}
			log.WriteLine ("CoreSimulatorService is not running in this launchd session.");
			return null;
		}

		async Task SampleServiceAsync ()
		{
			try {
				using var service = await FindServiceAsync ();
				if (service is not null)
					await SampleAsync (service.Id, "CoreSimulatorService");
			} catch (Exception ex) when (ex is InvalidOperationException or Win32Exception) {
				log.WriteLine ($"Could not sample CoreSimulatorService: {ex.Message}");
			}
		}

		async Task SampleCommandAsync (Process process, string command)
		{
			try {
				if (process.HasExited)
					return;
				var samples = new List<Task> {
					SampleAsync (process.Id, command),
				};
				foreach (var (pid, startTime) in ProcessDiagnostics.GetDescendants (process.Id, log)) {
					try {
						using var child = Process.GetProcessById (pid);
						if (child.StartTime.ToUniversalTime () == startTime && child.ProcessName == "simctl")
							samples.Add (SampleAsync (pid, "simctl"));
					} catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or Win32Exception) {
						log.WriteLine ($"Could not inspect simulator command child {pid}: {ex.Message}");
					}
				}
				await Task.WhenAll (samples);
			} catch (Exception ex) when (ex is InvalidOperationException or Win32Exception) {
				log.WriteLine ($"Could not sample {command}: {ex.Message}");
			}
		}

		async Task SampleAsync (int pid, string command)
		{
			var path = logs.CreateFile ($"simulator-stacks-{pid}-{DateTime.UtcNow.Ticks}.txt", $"Native stacks of {command}");
			await ProcessDiagnostics.SampleAsync (processManager, log, pid, path);
			if (!IsHostGpuHung && IsHostGpuHang (path) && Interlocked.Exchange (ref hostGpuHung, 1) == 0) {
				log.WriteLine ($"{command} is stuck in the GPU driver (see {path}). Restarting CoreSimulatorService doesn't help, so the remaining simulator tasks in this run will fail immediately. See https://github.com/dotnet/macios/issues/27952.");
				if (inCI) {
					WriteHostGpuHangMarker ();
					await CaptureSpindumpAsync ();
				}
			}
		}

		void WriteHostGpuHangMarker ()
		{
			if (string.IsNullOrEmpty (hostGpuHangMarker))
				return;
			try {
				File.WriteAllText (hostGpuHangMarker, "");
			} catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException) {
				log.WriteLine ($"Could not write the GPU hang marker at {hostGpuHangMarker}: {ex.Message}");
			}
		}

		async Task CaptureSpindumpAsync ()
		{
			try {
				var path = logs.CreateFile ($"simulator-spindump-{DateTime.UtcNow.Ticks}.txt", "System-wide stacks for the simulator GPU hang");
				using var process = new Process ();
				process.StartInfo.FileName = "/usr/bin/sudo";
				// Let spindump time itself out: the harness may not be able to kill the root process.
				string [] arguments = ["-n", "/usr/sbin/spindump", "-notarget", "3", "10", "-timelimit", "20", "-o", path];
				foreach (var argument in arguments)
					process.StartInfo.ArgumentList.Add (argument);
				var result = await processManager.RunAsync (process, log, TimeSpan.FromSeconds (30), diagnostics: false);
				if (!result.Succeeded)
					log.WriteLine ($"Could not capture simulator spindump (exit code {result.ExitCode}, timed out: {result.TimedOut}).");
				else if (!File.Exists (path))
					log.WriteLine ($"Spindump did not write the report to {path}.");
			} catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException or Win32Exception or TimeoutException) {
				log.WriteLine ($"Could not capture simulator spindump: {ex.Message}");
			}
		}

		bool IsHostGpuHang (string path)
		{
			try {
				if (!File.Exists (path))
					return false;
				// CoreSimulator checks for Metal support, and the paravirtual GPU driver never answers.
				// Look for a thread that was in MTLCopyAllDevices, inside that driver, for the whole sample.
				// Call graph lines look like "+   208 MTLCopyAllDevices  (in Metal) + 24  [0x198bde840]".
				var threadSamples = 0;
				var inMetal = false;
				var inCallGraph = false;
				foreach (var line in File.ReadLines (path)) {
					if (!inCallGraph) {
						inCallGraph = line == "Call graph:";
						continue;
					}
					if (line.Length == 0)
						break;
					var text = line.TrimStart (' ', '+', '!', ':', '|');
					var space = text.IndexOf (' ');
					if (space <= 0 || !int.TryParse (text.AsSpan (0, space), out var samples))
						continue;
					var frame = text.Substring (space + 1);
					if (frame.StartsWith ("Thread_", StringComparison.Ordinal)) {
						threadSamples = samples;
						inMetal = false;
					} else if (frame.StartsWith ("MTLCopyAllDevices ", StringComparison.Ordinal)) {
						inMetal = samples == threadSamples;
					} else if (inMetal && samples == threadSamples && frame.Contains ("(in AppleParavirtGPUMetalIOGPUFamily)", StringComparison.Ordinal)) {
						return true;
					}
				}
				return false;
			} catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) {
				log.WriteLine ($"Could not read {path}: {ex.Message}");
				return false;
			}
		}

		static void ThrowIfHostGpuHung ()
		{
			if (IsHostGpuHung)
				throw new HostGpuHangException ();
		}

		sealed class HostGpuHangException () : Exception (HostGpuHangMessage) {
		}
	}
}
