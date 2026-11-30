// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;

using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

using Xamarin.Localization.MSBuild;
using Xamarin.Utils;

namespace Xamarin.MacDev.Tasks {
	public class RunProcess : Task, ICancelableTask {
		readonly object processLock = new ();
		Process? runningProcess;
		bool cancelled;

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
				Log.LogError (MSBStrings.RunProcessConflictingArguments);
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
			process.OutputDataReceived += (_, e) => {
				if (e.Data is not null)
					Log.LogMessage (MessageImportance.High, e.Data);
			};
			process.ErrorDataReceived += (_, e) => {
				if (e.Data is not null)
					Log.LogMessage (MessageImportance.High, e.Data);
			};

			try {
				lock (processLock) {
					if (cancelled) {
						Log.LogError (MSBStrings.RunProcessCancelled, Executable);
						return false;
					}
					process.Start ();
					runningProcess = process;
				}
				process.BeginOutputReadLine ();
				process.BeginErrorReadLine ();
				process.WaitForExit ();
				ExitCode = process.ExitCode;
				if (ExitCode != 0)
					Log.LogError (MSBStrings.E0117, Executable, ExitCode);
			} catch (Exception ex) when (ex is Win32Exception || ex is InvalidOperationException || ex is IOException) {
				Log.LogError (MSBStrings.RunProcessFailed, Executable, ex.Message);
			} finally {
				lock (processLock)
					runningProcess = null;
			}
			return !Log.HasLoggedErrors;
		}

		public void Cancel ()
		{
			lock (processLock) {
				cancelled = true;
				try {
					if (runningProcess is not null && !runningProcess.HasExited) {
#if NET
						runningProcess.Kill (entireProcessTree: true);
#else
						runningProcess.Kill ();
#endif
					}
				} catch (Exception ex) when (ex is Win32Exception || ex is InvalidOperationException) {
					Log.LogError (MSBStrings.RunProcessCancelFailed, Executable, ex.Message);
				}
			}
		}
	}
}
