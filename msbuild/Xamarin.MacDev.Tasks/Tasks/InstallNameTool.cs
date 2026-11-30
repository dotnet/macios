using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;

using Microsoft.Build.Framework;

using Xamarin.Messaging.Build.Client;
using Xamarin.Utils;

#nullable enable

namespace Xamarin.MacDev.Tasks {
	public class InstallNameTool : XamarinParallelTask, ITaskCallback {
		[Required]
		public ITaskItem [] DynamicLibrary { get; set; } = [];

		// The intended output directory for reidentified native libraries. Used to make sure we never
		// write outside this directory, even if the reidentified path was influenced by metadata that
		// originates from a (passive) binding resource package manifest.
		[Required]
		public string IntermediateNativeLibraryDir { get; set; } = "";

		// This isn't consumed from the targets files, but it's needed for VSX to create corresponding
		// files on Windows.
		[Output]
		public ITaskItem [] ReidentifiedDynamicLibrary { get; set; } = [];

		// Whether references between libraries in the list of dynamic libraries should be updated.
		public bool FixupLibraryReferences { get; set; }

		public override bool Execute ()
		{
			if (ShouldExecuteRemotely ())
				return ExecuteRemotely ();

			var work = new List<(string Source, string Target, List<string> Arguments, string StampFile, string StampContents)> ();
			var reidentified = new List<ITaskItem> ();

			var changes = new List<string> ();
			if (FixupLibraryReferences) {
				foreach (var lib in DynamicLibrary) {
					var name = Path.GetFileName (lib.ItemSpec);
					var fw = Path.GetFileNameWithoutExtension (name);
					changes.Add ("-change");
					changes.Add ($"@rpath/{name}");
					changes.Add ($"@rpath/{fw}.framework/{fw}");
				}
			}

			foreach (var input in DynamicLibrary) {
				var src = Path.GetFullPath (input.ItemSpec);
				// Make sure we use the correct path separator, these are relative paths, so it doesn't look
				// like MSBuild does the conversion automatically.
				var target = input.GetMetadata ("ReidentifiedPath").Replace ('\\', Path.DirectorySeparatorChar);

				// Defense-in-depth: the 'ReidentifiedPath' can be influenced by metadata that originates
				// from a (passive) binding resource package manifest. Make sure we
				// never create directories or write files outside the intended intermediate output
				// directory, even if the path contains traversal segments, is absolute, or uses symlinks.
				if (!PathUtils.IsPathContained (IntermediateNativeLibraryDir, target)) {
					Log.LogError (MSBStrings.E7181 /* The native library can't be reidentified to '{0}' because that path is outside the intended output directory '{1}'. */, target, IntermediateNativeLibraryDir);
					continue;
				}

				var arguments = new List<string> ();
				// Keep the tool name in the stamp so existing outputs remain up-to-date.
				arguments.Add ("install_name_tool");
				arguments.Add ("-id");
				arguments.Add (input.GetMetadata ("UpdatedId"));
				arguments.AddRange (changes);
				arguments.Add (target + ".tmp");

				var stampFile = input.GetMetadata ("StampFile").Replace ('\\', Path.DirectorySeparatorChar);
				var stampContents = "";
				if (!string.IsNullOrEmpty (stampFile) && IsUpToDate (src, target, arguments, stampFile, out stampContents))
					continue;

				arguments.RemoveAt (0);
				work.Add ((src, target, arguments, stampFile, stampContents));
				reidentified.Add (new Microsoft.Build.Utilities.TaskItem (target));
			}

			if (work.Count > 0) {
				var tool = FindInstallNameTool ();
				if (tool is null)
					return false;

				ForEach (work, (item) => Reidentify (tool, item.Source, item.Target, item.Arguments, item.StampFile, item.StampContents));
			}

			ReidentifiedDynamicLibrary = reidentified.ToArray ();

			return !Log.HasLoggedErrors;
		}

		string? FindInstallNameTool ()
		{
			var result = ExecuteAsync ("xcrun", new [] { "--find", "install_name_tool" }, showErrorIfFailure: false).GetAwaiter ().GetResult ();
			if (result.ExitCode != 0) {
				var stderr = result.Output.StandardError.Trim ();
				if (stderr.Length > 1024)
					stderr = stderr.Substring (0, 1024);
				if (string.IsNullOrEmpty (stderr)) {
					Log.LogError (MSBStrings.E0117 /* {0} exited with code {1} */, "xcrun", result.ExitCode);
				} else {
					Log.LogError (MSBStrings.E0118 /* {0} exited with code {1}:\n{2} */, "xcrun", result.ExitCode, stderr);
				}
				return null;
			}
			var tool = result.Output.StandardOutput.TrimEnd ('\r', '\n');
			if (string.IsNullOrEmpty (tool)) {
				Log.LogError (MSBStrings.E0046 /* Could not find '{0}' */, "install_name_tool");
				return null;
			}
			return tool;
		}

		void Reidentify (string tool, string source, string target, List<string> arguments, string stampFile, string stampContents)
		{
			// install_name_tool modifies the file in-place, so copy it to a temporary file first.
			var temporaryTarget = target + ".tmp";
			Directory.CreateDirectory (Path.GetDirectoryName (temporaryTarget)!);
			File.Copy (source, temporaryTarget, true);
			try {
				var result = ExecuteAsync (tool, arguments).GetAwaiter ().GetResult ();
				if (result.ExitCode != 0)
					return;

				File.Delete (target);
				File.Move (temporaryTarget, target);

				if (!string.IsNullOrEmpty (stampFile)) {
					Directory.CreateDirectory (Path.GetDirectoryName (stampFile)!);
					File.WriteAllText (stampFile, stampContents);
				}
			} finally {
				File.Delete (temporaryTarget);
			}
		}

		bool IsUpToDate (string sourceLibrary, string destinationLibrary, List<string> arguments, string stampFile, out string stampFileContents)
		{
			stampFileContents = string.Join ("\n", arguments);

			if (!File.Exists (destinationLibrary)) {
				Log.LogMessage (MessageImportance.Low, "The destination library '{0}' is not up-to-date, because it doesn't exist.", destinationLibrary);
				return false;
			}

			var srcDate = File.GetLastWriteTimeUtc (sourceLibrary);
			var destDate = File.GetLastWriteTimeUtc (destinationLibrary);
			if (destDate < srcDate) {
				Log.LogMessage (MessageImportance.Low, "The destination library '{0}' is not up-to-date, its timestamp ({1}) is earlier than the timestamp of the source library '{2}: {3}.", destinationLibrary, destDate, sourceLibrary, srcDate);
				return false;
			}

			if (!File.Exists (stampFile)) {
				Log.LogMessage (MessageImportance.Low, "The destination library '{0}' is not up-to-date, its stamp file ({1}) does not exist.", destinationLibrary, stampFile);
				return false;
			}

			var stampContents = File.ReadAllText (stampFile);
			if (stampContents != stampFileContents) {
				Log.LogMessage (MessageImportance.Low, "The destination library '{0}' is not up-to-date, because the contents of the stamp file ({1}) changed.", destinationLibrary, stampFile);
				return false;
			}

			Log.LogMessage (MessageImportance.Low, "The destination library '{0}' is up-to-date.", destinationLibrary);
			return true;
		}

		public bool ShouldCopyToBuildServer (ITaskItem item) => true;
		public bool ShouldCreateOutputFile (ITaskItem item) => true;
		public IEnumerable<ITaskItem> GetAdditionalItemsToBeCopied () => Enumerable.Empty<ITaskItem> ();
	}
}
