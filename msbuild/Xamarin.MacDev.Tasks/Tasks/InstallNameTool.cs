using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

using Microsoft.Build.Framework;

using Xamarin.Messaging.Build.Client;
using Xamarin.Utils;

#nullable enable

namespace Xamarin.MacDev.Tasks {
	public class InstallNameTool : XamarinParallelTask, ITaskCallback, ICancelableTask {
		readonly CancellationTokenSource cancellationTokenSource = new ();

		protected override string MaxDegreeOfParallelismPropertyName => "InstallNameToolMaxDegreeOfParallelism";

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

		public string InstallNameToolPath { get; set; } = "";

		public override bool Execute ()
		{
			if (ShouldExecuteRemotely ())
				return ExecuteRemotely ();

			var cancellationToken = cancellationTokenSource.Token;
			if (cancellationToken.IsCancellationRequested)
				return false;

			var work = new List<(string Executable, string Source, string Target, List<string> Arguments, string StampFile, string StampContents)> ();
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
					Log.LogError (7181, null, MSBStrings.E7181 /* The native library can't be reidentified to '{0}' because that path is outside the intended output directory '{1}'. */, target, IntermediateNativeLibraryDir);
					continue;
				}

				var arguments = new List<string> ();
				arguments.Add ("-id");
				arguments.Add (input.GetMetadata ("UpdatedId"));
				arguments.AddRange (changes);
				arguments.Add (target + ".tmp");
				var executable = GetExecutable (arguments, "install_name_tool", InstallNameToolPath);

				var stampFile = input.GetMetadata ("StampFile").Replace ('\\', Path.DirectorySeparatorChar);
				var stampContents = "";
				if (!string.IsNullOrEmpty (stampFile) && IsUpToDate (src, target, executable, arguments, stampFile, out stampContents))
					continue;

				work.Add ((executable, src, target, arguments, stampFile, stampContents));
				reidentified.Add (new Microsoft.Build.Utilities.TaskItem (target));
			}

			ForEach (work, (item) => {
				if (cancellationToken.IsCancellationRequested)
					return;
				Reidentify (item.Executable, item.Source, item.Target, item.Arguments, item.StampFile, item.StampContents, cancellationToken);
			});

			ReidentifiedDynamicLibrary = reidentified.ToArray ();

			return !cancellationToken.IsCancellationRequested && !Log.HasLoggedErrors;
		}

		void Reidentify (string executable, string source, string target, List<string> arguments, string stampFile, string stampContents, CancellationToken cancellationToken)
		{
			// install_name_tool re-signs linker-signed libraries, and the identifier of the new ad-hoc
			// signature comes from the file name. So edit a copy that has the target's own name, in a
			// unique temporary directory, to get the same output for the same input. Otherwise merging
			// the slices of a universal app fails in lipo: https://github.com/dotnet/macios/issues/27999
			var temporaryDirectory = Path.Combine (Path.GetDirectoryName (target)!, Guid.NewGuid ().ToString ("N") + ".tmp");
			var temporaryTarget = Path.Combine (temporaryDirectory, Path.GetFileName (target));
			Directory.CreateDirectory (temporaryDirectory);
			try {
				File.Copy (source, temporaryTarget);
				if (cancellationToken.IsCancellationRequested)
					return;

				var actualArguments = new List<string> (arguments);
				actualArguments [actualArguments.Count - 1] = temporaryTarget;
				var result = ExecuteAsync (executable, actualArguments, cancellationToken: cancellationToken, suppressErrorIfCancelled: true).GetAwaiter ().GetResult ();
				if (result.ExitCode != 0 || cancellationToken.IsCancellationRequested)
					return;

				if (File.Exists (target))
					File.Replace (temporaryTarget, target, null);
				else
					File.Move (temporaryTarget, target);

				if (!string.IsNullOrEmpty (stampFile)) {
					Directory.CreateDirectory (Path.GetDirectoryName (stampFile)!);
					File.WriteAllText (stampFile, stampContents);
				}
			} catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) {
				// Cancellation is requested by MSBuild; don't report it as a tool failure.
			} catch (AggregateException e) when (e.InnerException is OperationCanceledException && cancellationToken.IsCancellationRequested) {
				// Cancellation is requested by MSBuild; don't report it as a tool failure.
			} finally {
				if (Directory.Exists (temporaryDirectory))
					Directory.Delete (temporaryDirectory, true);
			}
		}

		public void Cancel ()
		{
			if (ShouldExecuteRemotely ())
				BuildConnection.CancelAsync (BuildEngine4).Wait ();
			else
				cancellationTokenSource.Cancel ();
		}

		bool IsUpToDate (string sourceLibrary, string destinationLibrary, string executable, List<string> arguments, string stampFile, out string stampFileContents)
		{
			stampFileContents = string.Join ("\n", arguments);
			// Preserve existing stamps when using xcrun.
			if (!string.IsNullOrEmpty (InstallNameToolPath))
				stampFileContents = "tool-path: " + executable + "\n" + stampFileContents;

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
