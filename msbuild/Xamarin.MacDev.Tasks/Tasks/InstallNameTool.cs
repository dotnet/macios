using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.Build.Framework;

using Xamarin.Messaging.Build.Client;
using Xamarin.Utils;

#nullable enable

namespace Xamarin.MacDev.Tasks {
	public class InstallNameTool : XamarinTask, ITaskCallback {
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

			var processes = new List<Task> ();
			var reidentified = new List<ITaskItem> ();
			using var slots = new SemaphoreSlim (Math.Min (Environment.ProcessorCount, 4));
			string? tool = null;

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

			try {
				for (var i = 0; i < DynamicLibrary.Length; i++) {
					var input = DynamicLibrary [i];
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

					var temporaryTarget = target + ".tmp";

					var arguments = new List<string> ();
					// Keep the tool name in the stamp so existing outputs remain up-to-date.
					arguments.Add ("install_name_tool");
					arguments.Add ("-id");
					arguments.Add (input.GetMetadata ("UpdatedId"));
					arguments.AddRange (changes);

					arguments.Add (temporaryTarget);

					var stampFile = input.GetMetadata ("StampFile").Replace ('\\', Path.DirectorySeparatorChar);
					var stampContents = "";
					if (!string.IsNullOrEmpty (stampFile) && IsUpToDate (src, target, arguments, stampFile, out stampContents))
						continue;

					if (tool is null) {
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
							return false;
						}
						tool = result.Output.StandardOutput.TrimEnd ('\r', '\n');
						if (string.IsNullOrEmpty (tool)) {
							Log.LogError (MSBStrings.E0046 /* Could not find '{0}' */, "install_name_tool");
							return false;
						}
					}

					arguments.RemoveAt (0);
					processes.Add (Reidentify (tool, src, target, temporaryTarget, arguments, stampFile, stampContents));

					reidentified.Add (new Microsoft.Build.Utilities.TaskItem (target));
				}
			} finally {
				Task.WaitAll (processes.ToArray ());
			}

			ReidentifiedDynamicLibrary = reidentified.ToArray ();

			return !Log.HasLoggedErrors;

			async Task Reidentify (string executable, string source, string destination, string temporary, List<string> args, string stamp, string contents)
			{
				await slots.WaitAsync ();
				try {
					// install_name_tool modifies the file in-place, so copy it to a temporary file first.
					Directory.CreateDirectory (Path.GetDirectoryName (temporary)!);
					File.Copy (source, temporary, true);
					try {
						var result = await ExecuteAsync (executable, args);
						if (result.ExitCode == 0) {
							File.Delete (destination);
							File.Move (temporary, destination);

							if (!string.IsNullOrEmpty (stamp)) {
								Directory.CreateDirectory (Path.GetDirectoryName (stamp)!);
								File.WriteAllText (stamp, contents);
							}
						}
					} finally {
						File.Delete (temporary);
					}
				} finally {
					slots.Release ();
				}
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
