using System;
using System.IO;
using System.Collections.Generic;

using Microsoft.Build.Framework;

using Xamarin.Localization.MSBuild;

namespace Xamarin.MacDev.Tasks {
	public class CreateXcFramework : XcodeBuildTask {

		// Task input parameters

		// Either XcArchivePath + FrameworkName, or Frameworks, must be specified.
		public string XcArchivePath { get; set; } = string.Empty;

		public string FrameworkName { get; set; } = string.Empty;

		// The frameworks to include in the xcframework. The 'DebugSymbols' metadata can point to a dSYM for the framework.
		public ITaskItem [] Frameworks { get; set; } = [];


		protected override string Command { get; set; } = "-create-xcframework";

		public override bool Execute ()
		{
			if (Frameworks.Length == 0 && (string.IsNullOrEmpty (XcArchivePath) || string.IsNullOrEmpty (FrameworkName))) {
				Log.LogError (MSBStrings.E7169 /* The task '{0}' requires the property '{1}' to be set. */, GetType ().Name, string.IsNullOrEmpty (XcArchivePath) ? nameof (XcArchivePath) : nameof (FrameworkName));
				return false;
			}
			return base.Execute ();
		}

		protected override IList<string> GenerateCommandLineCommands ()
		{
			var args = new List<string> ();

			foreach (var framework in Frameworks) {
				args.Add ("-framework");
				args.Add (Path.GetFullPath (framework.ItemSpec));
				var debugSymbols = framework.GetMetadata ("DebugSymbols");
				if (!string.IsNullOrEmpty (debugSymbols) && Directory.Exists (debugSymbols)) {
					args.Add ("-debug-symbols");
					args.Add (Path.GetFullPath (debugSymbols));
				}
			}

			var fullXcArchivePath = string.IsNullOrEmpty (XcArchivePath) ? "" : Path.GetFullPath (XcArchivePath);
			if (Directory.Exists (fullXcArchivePath)) {
				foreach (var frameworkArchive in Directory.EnumerateDirectories (fullXcArchivePath, "*.xcarchive")) {
					args.Add ("-archive");
					args.Add (frameworkArchive);
					args.Add ("-framework");
					args.Add (FrameworkName);
				}
			}

			if (!string.IsNullOrEmpty (OutputPath)) {
				args.Add ("-output");
				args.Add (Path.GetFullPath (OutputPath));
			}

			return args;
		}

	}
}
