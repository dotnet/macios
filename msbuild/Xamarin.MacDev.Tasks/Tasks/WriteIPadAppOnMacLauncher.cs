// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.IO;
using System.Linq;
using System.Text;

using Microsoft.Build.Framework;

using Xamarin.Utils;

namespace Xamarin.MacDev.Tasks {
	public class WriteIPadAppOnMacLauncher : XamarinTask {
		[Required]
		public string OutputFile { get; set; } = "";

		[Required]
		public ITaskItem [] Arguments { get; set; } = [];

		public ITaskItem [] EnvironmentVariables { get; set; } = [];

		public string StandardOutputPath { get; set; } = "";
		public string StandardErrorPath { get; set; } = "";

		[Output]
		public string RunArguments { get; set; } = "";

		public override bool Execute ()
		{
			// iOS runtimes only pass app-arg options through to managed Main.
			var script = new StringBuilder ("for arg do\nshift\nset -- \"$@\" --app-arg \"$arg\"\ndone\nexec /usr/bin/open");
			foreach (var argument in Arguments) {
				AppendArgument (script, argument.GetMetadata ("Argument"));
			}
			foreach (var variable in EnvironmentVariables) {
				var assignment = variable.ItemSpec;
				if (variable.MetadataNames.Cast<string> ().Contains ("Value"))
					assignment += "=" + variable.GetMetadata ("Value");
				AppendArgument (script, "--env=" + assignment);
			}
			AppendStream (script, "--stdout", string.IsNullOrEmpty (StandardOutputPath) ? GetMlaunchArguments.GetTerminalName (1) : StandardOutputPath);
			AppendStream (script, "--stderr", string.IsNullOrEmpty (StandardErrorPath) ? GetMlaunchArguments.GetTerminalName (2) : StandardErrorPath);
			script.Append (" --args \"$@\"\n");
			File.WriteAllText (OutputFile, script.ToString ());
			RunArguments = StringUtils.QuoteForProcess (OutputFile);
			return true;
		}

		static void AppendStream (StringBuilder script, string option, string path)
		{
			if (string.IsNullOrEmpty (path))
				return;
			AppendArgument (script, option);
			AppendArgument (script, path);
		}

		static void AppendArgument (StringBuilder script, string argument)
		{
			script.Append (" '");
			script.Append (argument.Replace ("'", "'\\''"));
			script.Append ("'");
		}
	}
}
