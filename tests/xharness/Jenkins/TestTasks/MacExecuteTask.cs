using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Xml;
using Microsoft.DotNet.XHarness.Common.Execution;
using Microsoft.DotNet.XHarness.Common.Logging;
using Microsoft.DotNet.XHarness.Common.Utilities;
using Microsoft.DotNet.XHarness.iOS.Shared;
using Microsoft.DotNet.XHarness.iOS.Shared.Execution;
using Microsoft.DotNet.XHarness.iOS.Shared.Logging;
using Microsoft.DotNet.XHarness.iOS.Shared.Utilities;

namespace Xharness.Jenkins.TestTasks {
	class MacExecuteTask : MacTask {
		protected CrashSnapshotReporterFactory CrashReportSnapshotFactory { get; }

		public string? Path;
		public bool IsUnitTest;

		public MacExecuteTask (Jenkins jenkins, BuildToolTask build_task, IMlaunchProcessManager processManager, CrashSnapshotReporterFactory crashReportSnapshotFactory)
			: base (jenkins, build_task, processManager)
		{
			this.CrashReportSnapshotFactory = crashReportSnapshotFactory ?? throw new ArgumentNullException (nameof (crashReportSnapshotFactory));
		}

		public override bool SupportsParallelExecution {
			get {
				return base.SupportsParallelExecution;
			}
		}

		public override IEnumerable<ILog> AggregatedLogs {
			get {
				return base.AggregatedLogs.Union (BuildTask.Logs);
			}
		}

		public override async Task RunTestAsync ()
		{
			var projectDir = System.IO.Path.GetDirectoryName (ProjectFile);
			var name = System.IO.Path.GetFileName (projectDir);
			if (string.Equals ("mac", name, StringComparison.OrdinalIgnoreCase))
				name = System.IO.Path.GetFileName (System.IO.Path.GetDirectoryName (projectDir));
			var suffix = string.Empty;
			if (ProjectFile.EndsWith (".slnx", StringComparison.Ordinal)) {
				Path = System.IO.Path.Combine (System.IO.Path.GetDirectoryName (ProjectFile)!, "bin", BuildTask.ProjectPlatform!, BuildTask.ProjectConfiguration + suffix, name + ".app", "Contents", "MacOS", name!);
			} else {
				var project = new XmlDocument ();
				project.LoadWithoutNetworkAccess (ProjectFile);
				var outputPath = await Harness.AppBundleLocator.LocateAppBundle (project, ProjectFile, TestTarget.None, BuildTask.ProjectConfiguration!);
				var assemblyName = project.GetAssemblyName ();
				Path = System.IO.Path.Combine (System.IO.Path.GetDirectoryName (ProjectFile)!, outputPath!, assemblyName + ".app", "Contents", "MacOS", assemblyName);
			}
			var appBundlePath = System.IO.Path.GetFullPath (System.IO.Path.Combine (System.IO.Path.GetDirectoryName (Path)!, "..", ".."));
			var appInformation = new AppBundleInformation (name!, "N/A", appBundlePath, appBundlePath, true, null, System.IO.Path.GetFileName (Path));

			using (var resource = await NotifyAndAcquireDesktopResourceAsync ()) {
				using (var proc = new Process ()) {
					proc.StartInfo.FileName = Path;
					var arguments = new List<string> ();
					IFileBackedLog? xmlLog = null;
					var useXmlOutput = Harness.InCI || true;
					if (IsUnitTest) {
						var extension = useXmlOutput ? "xml" : "log";
						var type = useXmlOutput ? LogType.XmlLog : LogType.NUnitResult;
						xmlLog = Logs.Create ($"test-{Platform}-{Timestamp}.{extension}", type.ToString ());
						arguments.Add ($"-transport:FILE");
						proc.StartInfo.EnvironmentVariables ["NUNIT_TRANSPORT"] = "FILE";
						arguments.Add ($"--logfile:{xmlLog.FullPath}");
						proc.StartInfo.EnvironmentVariables ["NUNIT_LOG_FILE"] = xmlLog.FullPath;
						if (useXmlOutput) {
							arguments.Add ("--enablexml");
							proc.StartInfo.EnvironmentVariables ["NUNIT_ENABLE_XML_OUTPUT"] = "true";
							arguments.Add ("--xmlmode=wrapped");
							proc.StartInfo.EnvironmentVariables ["NUNIT_ENABLE_XML_MODE"] = "wrapped";
							arguments.Add ("--xmlversion=nunitv3");
							proc.StartInfo.EnvironmentVariables ["NUNIT_XML_VERSION"] = "nunitv3";
						}
						arguments.Add ("--autostart");
						proc.StartInfo.EnvironmentVariables ["NUNIT_AUTOSTART"] = "true";
						arguments.Add ("--autoexit");
						proc.StartInfo.EnvironmentVariables ["NUNIT_AUTOEXIT"] = "true";
					}
					if (Harness.GetIncludeSystemPermissionTests (Platform, false)) {
						proc.StartInfo.EnvironmentVariables.Remove ("DISABLE_SYSTEM_PERMISSION_TESTS");
						proc.StartInfo.EnvironmentVariables ["ENABLE_SYSTEM_PERMISSION_TESTS"] = "1";
					} else {
						proc.StartInfo.EnvironmentVariables.Remove ("ENABLE_SYSTEM_PERMISSION_TESTS");
						proc.StartInfo.EnvironmentVariables ["DISABLE_SYSTEM_PERMISSION_TESTS"] = "1";
					}
					proc.StartInfo.EnvironmentVariables ["MONO_DEBUG"] = "no-gdb-backtrace";
					proc.StartInfo.EnvironmentVariables.Remove ("DYLD_FALLBACK_LIBRARY_PATH"); // VSMac might set this, and the test may end up crashing

					// Use the spawner to launch the app, to avoid issues with macOS getting confused who's the responsible process
					Harness.UseSpawner (proc.StartInfo, arguments);

					Jenkins.MainLog.WriteLine ("Executing {0} ({1} - {2})", TestName, Mode, Variation);
					var log = Logs.Create ($"execute-{Platform}-{Timestamp}.txt", LogType.ExecutionLog.ToString ());
					ICrashSnapshotReporter? snapshot = null;
					ProcessExecutionResult? result = null;
					var timeout = TimeSpan.FromMinutes (20);
					if (!Jenkins.Harness.DryRun) {
						ExecutionResult = TestExecutingResult.Running;

						snapshot = CrashReportSnapshotFactory.Create (log, Logs, isDevice: false, deviceName: null, appInformation);
						await snapshot.StartCaptureAsync ();

						try {
							var execution = ProcessManager.RunAsync (proc, log, timeout + TimeSpan.FromMinutes (3), diagnostics: false);
							DateTime? started = null;
							try {
								started = proc.StartTime.ToUniversalTime ();
							} catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception) {
								// The app may already have exited; the execution result below reports that.
								log.WriteLine ($"Could not get the start time of the test app: {ex.Message}");
							}
							using var timeoutCancellation = new System.Threading.CancellationTokenSource ();
							var timedOut = await Task.WhenAny (execution, Task.Delay (timeout, timeoutCancellation.Token)) != execution;
							timeoutCancellation.Cancel ();
							if (timedOut) {
								// Remember the app's child processes, because they're no longer the app's children once the app is gone.
								// CollectAndTerminateAsync adds the child processes it finds right before terminating the app.
								var descendants = ProcessDiagnostics.GetDescendants (proc.Id, log);
								if (started.HasValue)
									await ProcessDiagnostics.CollectAndTerminateAsync (ProcessManager, Logs, log, proc.Id, appInformation.BundleExecutable, started.Value, descendants);
								else
									log.WriteLine ("Cannot collect hang diagnostics without the test app's start time.");
								if (!proc.HasExited)
									await ProcessManager.KillTreeAsync (proc, log, diagnostics: false);
								ProcessDiagnostics.KillProcessTrees (descendants, log);
							}
							result = await execution;
							result.TimedOut |= timedOut;
							if (result.TimedOut) {
								FailureMessage = $"Execution timed out after {timeout.TotalSeconds} seconds.";
								log.WriteLine (FailureMessage);
								ExecutionResult = TestExecutingResult.TimedOut;
							} else if (result.Succeeded) {
								ExecutionResult = TestExecutingResult.Succeeded;
							} else {
								ExecutionResult = TestExecutingResult.Failed;
								FailureMessage = result.ExitCode != 1 ? $"Test run crashed (exit code: {result.ExitCode})." : "Test run failed.";
								log.WriteLine (FailureMessage);
							}
						} finally {
							await snapshot.EndCaptureAsync (TimeSpan.FromSeconds (Succeeded ? 0 : result?.ExitCode > 1 ? 120 : 5));
						}
					}
					Jenkins.MainLog.WriteLine ("Executed {0} ({1})", TestName, Mode);

					if (IsUnitTest) {
						var reporterFactory = new TestReporterFactory (ProcessManager);
						var listener = new Microsoft.DotNet.XHarness.iOS.Shared.Listeners.SimpleFileListener (xmlLog!.FullPath, log, xmlLog, useXmlOutput);
						var reporter = reporterFactory.Create (Harness.HarnessLog!, log, Logs, snapshot!, listener, Harness.ResultParser, appInformation, RunMode.MacOS, Harness.XmlJargon, "no device here", timeout);
						if (result?.TimedOut == true)
							await reporter.CollectDeviceResult (result);
						var rv = await reporter.ParseResult ();

						if (ExecutionResult == TestExecutingResult.Succeeded) {
							// The process might have crashed, timed out at exit, or otherwise returned a non-zero exit code when all the unit tests passed, in which we shouldn't override the execution result here,
							ExecutionResult = rv.ExecutingResult;
						}

						// Set or replace the failure message, depending on whether there already is a failure message or not.
						if (string.IsNullOrEmpty (FailureMessage))
							FailureMessage = rv.ResultMessage;
						else if (!string.IsNullOrEmpty (rv.ResultMessage))
							FailureMessage += "\n" + rv.ResultMessage;
					}
				}
			}
		}
	}
}
