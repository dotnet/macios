// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;

using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

using Xamarin.Localization.MSBuild;
using Xamarin.Utils;

namespace Xamarin.MacDev.Tasks {
	public class RunProcess : Task, ICancelableTask {
		readonly object processLock = new ();
		Process? runningProcess;
		readonly CancellationTokenSource cancellation = new ();

		[Required]
		public string Executable { get; set; } = "";

		public string Arguments { get; set; } = "";
		public ITaskItem []? ArgumentList { get; set; }
		public string WorkingDirectory { get; set; } = "";

		[Output]
		public int ExitCode { get; set; }

		public override bool Execute ()
		{
			if (ArgumentList is not null && !string.IsNullOrEmpty (Arguments)) {
				Log.LogError (7301, null, MSBStrings.E7301); // RunProcess accepts either Arguments or ArgumentList, but not both.
				return false;
			}
			using var process = new Process ();
			process.StartInfo = new ProcessStartInfo {
				FileName = Executable,
				Arguments = Arguments,
				WorkingDirectory = WorkingDirectory,
				UseShellExecute = false,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
			};
			if (ArgumentList is not null) {
#if NET
				foreach (var argument in ArgumentList)
					process.StartInfo.ArgumentList.Add (argument.ItemSpec);
#else
				process.StartInfo.Arguments = string.Join (" ", ArgumentList.Select (v => v.ItemSpec.Length == 0 ? "\"\"" : StringUtils.QuoteForProcess (v.ItemSpec)));
#endif
			}
			var outputClosed = new System.Threading.Tasks.TaskCompletionSource<bool> ();
			var errorClosed = new System.Threading.Tasks.TaskCompletionSource<bool> ();
			process.OutputDataReceived += (_, e) => {
				if (e.Data is not null)
					Log.LogMessage (MessageImportance.High, e.Data);
				else
					outputClosed.TrySetResult (true);
			};
			process.ErrorDataReceived += (_, e) => {
				if (e.Data is not null)
					Log.LogMessage (MessageImportance.High, e.Data);
				else
					errorClosed.TrySetResult (true);
			};

			var readingOutput = false;
			try {
				lock (processLock) {
					cancellation.Token.ThrowIfCancellationRequested ();
					process.Start ();
					runningProcess = process;
				}
				process.BeginOutputReadLine ();
				process.BeginErrorReadLine ();
				readingOutput = true;
				// The parameterless overload also waits for inherited output pipes to close.
				while (!process.WaitForExit (100))
					cancellation.Token.ThrowIfCancellationRequested ();
				System.Threading.Tasks.Task.WhenAll (outputClosed.Task, errorClosed.Task).Wait (cancellation.Token);
				cancellation.Token.ThrowIfCancellationRequested ();
				ExitCode = process.ExitCode;
				if (ExitCode != 0)
					Log.LogError (117, null, MSBStrings.E0117, Executable, ExitCode); // {0} exited with code {1}
			} catch (OperationCanceledException) {
				if (readingOutput) {
					process.CancelOutputRead ();
					process.CancelErrorRead ();
				}
				Log.LogError (7302, null, MSBStrings.E7302, Executable); // Running '{0}' was cancelled.
			} catch (Exception ex) when (ex is Win32Exception || ex is InvalidOperationException || ex is IOException) {
				Log.LogError (7303, null, MSBStrings.E7303, Executable, ex.Message); // Could not run '{0}': {1}
			} finally {
				lock (processLock)
					runningProcess = null;
			}
			return !Log.HasLoggedErrors;
		}

		public void Cancel ()
		{
			lock (processLock) {
				cancellation.Cancel ();
				try {
					if (runningProcess is not null && !runningProcess.HasExited) {
#pragma warning disable MSBuildTask0001 // Only terminate the child process started by this task, never the MSBuild host.
#if NET
						runningProcess.Kill (entireProcessTree: true);
#else
						runningProcess.Kill ();
#endif
#pragma warning restore MSBuildTask0001
					}
				} catch (Exception ex) when (ex is Win32Exception || ex is InvalidOperationException) {
					Log.LogError (7304, null, MSBStrings.E7304, Executable, ex.Message); // Could not cancel '{0}': {1}
				}
			}
		}
	}
}
