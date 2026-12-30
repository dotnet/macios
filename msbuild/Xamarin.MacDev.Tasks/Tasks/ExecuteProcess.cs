// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Threading;

using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

using Xamarin.Localization.MSBuild;
using Xamarin.Messaging.Build.Client;
using Xamarin.Utils;

#nullable enable

namespace Xamarin.MacDev.Tasks {
	public class ExecuteProcess : XamarinTask, ICancelableTask, ITaskCallback {
		readonly CancellationTokenSource cancellation = new ();

		[Required]
		public string FileName { get; set; } = "";

		public ITaskItem [] Arguments { get; set; } = [];
		public ITaskItem [] EnvironmentVariables { get; set; } = [];
		public string? WorkingDirectory { get; set; }
		public bool IgnoreExitCode { get; set; }
		public bool ConsoleToMSBuild { get; set; }

		[Output]
		public ITaskItem [] ConsoleOutput { get; set; } = [];

		public override bool Execute ()
		{
			if (ShouldExecuteRemotely ())
				return ExecuteRemotely ();

			var startInfo = new ProcessStartInfo { FileName = FileName };
#if NET
			foreach (var argument in Arguments)
				startInfo.ArgumentList.Add (GetArgumentValue (argument));
#else
			startInfo.Arguments = StringUtils.FormatDotNetProcessArguments (Arguments.Select (GetArgumentValue));
#endif

			var output = new List<ITaskItem> ();
			var completed = false;
			void LogLine (string line)
			{
				// The output readers can outlive the process if it left a child holding the pipes open,
				// so stop logging once the task is done.
				lock (output) {
					if (completed)
						return;
					Log.LogMessage (MessageImportance.High, line);
					if (ConsoleToMSBuild && !string.IsNullOrWhiteSpace (line))
						output.Add (new TaskItem (line.Trim ().Replace ("%", "%25")));
				}
			}

			var execution = new Execution {
				CancellationToken = cancellation.Token,
				StandardOutputLineCallback = LogLine,
				StandardErrorLineCallback = LogLine,
				WorkingDirectory = WorkingDirectory,
			};
			foreach (var variable in EnvironmentVariables) {
				var value = variable.ItemSpec;
				var separator = value.IndexOf ('=');
				execution.Environment ??= new Dictionary<string, string?> ();
				if (separator < 0) {
					execution.Environment [value] = null;
				} else {
					execution.Environment [value.Substring (0, separator)] = value.Substring (separator + 1);
				}
			}

			try {
				execution.RunAsync (startInfo).GetAwaiter ().GetResult ();
			} catch (Win32Exception ex) {
				Log.LogErrorFromException (ex);
				return false;
			}

			lock (output) {
				completed = true;
				ConsoleOutput = output.ToArray ();
			}

			if (cancellation.IsCancellationRequested)
				return false;
			if (execution.ExitCode == 0 || IgnoreExitCode)
				return true;

			Log.LogError (117, null, MSBStrings.E0117, FileName, execution.ExitCode); // {0} exited with code {1}
			return false;
		}

		static string GetArgumentValue (ITaskItem argument)
		{
			// Metadata can hold an empty argument or text MSBuild would treat as a path in ItemSpec.
			var value = argument.GetMetadata ("Value");
			if (value.Length > 0 || argument.MetadataNames.Cast<string> ().Contains ("Value", StringComparer.OrdinalIgnoreCase))
				return value;
			return argument.ItemSpec;
		}

		public void Cancel ()
		{
			if (ShouldExecuteRemotely ())
				BuildConnection.CancelAsync (BuildEngine4).Wait ();
			else
				cancellation.Cancel ();
		}

		public bool ShouldCopyToBuildServer (ITaskItem item) => false;
		public bool ShouldCreateOutputFile (ITaskItem item) => false;
		public IEnumerable<ITaskItem> GetAdditionalItemsToBeCopied () => [];
	}
}
