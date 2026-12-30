#nullable enable

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

using Xamarin.Bundler;
using Xamarin.Localization.MSBuild;
using Xamarin.Messaging.Build.Client;
using Xamarin.Utils;

namespace Xamarin.MacDev.Tasks {
	public class Ditto : XamarinTask, ITaskCallback, ICancelableTask {
		CancellationTokenSource? cancellationTokenSource;

		#region Inputs

		public string? AdditionalArguments { get; set; }

		// If the input directory should be copied from Windows to the Mac in
		// a remote build. In some cases we only maintain empty files on
		// Windows to keep track of modified files, so that we don't have to
		// transfer the entire file back to Windows, and in those cases we
		// don't want to copy the empty content back to the Mac. In other
		// cases the input comes from Windows, and in that case we want to
		// copy the entire input to the Mac - so we need an option to select
		// the mode.
		public bool CopyFromWindows { get; set; }

		public string? DittoPath { get; set; }

		[Required]
		public ITaskItem? Source { get; set; }

		[Required]
		public ITaskItem? Destination { get; set; }

		// If set, this file will be created if the source was successfully copied to the destination.
		public ITaskItem? StampFile { get; set; }

		// When set, copy and thin the files ourselves instead of running 'ditto --arch'. See CopyWithThinning.
		public string? TargetArchitectures { get; set; }

		public bool TouchDestinationFiles { get; set; }

		// Whether output files should be created on Windows when executing remotely
		public bool CreateOutputFiles { get; set; } = true;

		// This property is required for XVS to work properly, even though it's not used for anything in the targets.
		[Output]
		public ITaskItem [] CopiedFiles { get; set; } = Array.Empty<ITaskItem> ();

		#endregion

		public override bool Execute ()
		{
			var rv = ExecuteImpl ();

			if (rv) {
				// This is executed directly on Windows for remote builds
				var stampPath = StampFile?.ItemSpec;
				if (!string.IsNullOrEmpty (stampPath)) {
					Directory.CreateDirectory (Path.GetDirectoryName (stampPath)!);
					var src = Source?.ItemSpec;
					var destination = Destination?.ItemSpec;
					File.WriteAllText (stampPath, $"{src} -> {destination}");
				}
			}

			return rv;
		}

		bool ExecuteImpl ()
		{
			if (ShouldExecuteRemotely ()) {
				return ExecuteRemotely (out var _, (taskRunner) => {
					taskRunner.FixReferencedItems (this, new ITaskItem [] { Source! });
				});
			}

			var src = Source!.ItemSpec;
			if (!File.Exists (src) && !Directory.Exists (src)) {
				Log.LogError (7131, null, MSBStrings.E7131 /* The source '{0}' does not exist. */, src);
				return false;
			}

			if (TargetArchitectures is { Length: > 0 } architectures)
				// Like ditto, follow a symlink passed as the source, but preserve symlinks inside it.
				return CopyWithThinning (PathUtils.ResolveSymbolicLinks (Path.GetFullPath (src)), Path.GetFullPath (Destination!.ItemSpec), architectures);

			var executable = string.IsNullOrEmpty (DittoPath) ? "/usr/bin/ditto" : DittoPath!;
			var args = new List<string> ();
			args.Add (Path.GetFullPath (Source!.ItemSpec));
			args.Add (Path.GetFullPath (Destination!.ItemSpec));
#if NET
			if (!string.IsNullOrEmpty (AdditionalArguments)) {
#else
			if (AdditionalArguments is not null && !string.IsNullOrEmpty (AdditionalArguments)) {
#endif
				if (StringUtils.TryParseArguments (AdditionalArguments, out var additionalArgs, out var ex)) {
					args.AddRange (additionalArgs);
				} else {
					Log.LogError (7132, null, MSBStrings.E7132 /* Unable to parse the 'AdditionalArguments' value: {0} */, AdditionalArguments);
					return false;
				}
			}

			cancellationTokenSource = new CancellationTokenSource ();
			ExecuteAsync (executable, args, cancellationToken: cancellationTokenSource.Token).Wait ();

			// Create a list of all the files we've copied
			if (CreateOutputFiles) {
				var copiedFiles = new List<ITaskItem> ();
				var destination = Destination!.ItemSpec;
				if (Directory.Exists (destination)) {
					foreach (var file in Directory.EnumerateFiles (destination, "*", SearchOption.AllDirectories)) {
						if (TouchDestinationFiles)
							File.SetLastWriteTimeUtc (file, DateTime.UtcNow);
						copiedFiles.Add (new TaskItem (file));
					}
				} else {
					copiedFiles.Add (Destination);
				}
				CopiedFiles = copiedFiles.ToArray ();
			} else if (TouchDestinationFiles) {
				// Ditto preserves source timestamps; refresh them so downstream post-processing doesn't reuse stale stamps.
				var destination = Destination!.ItemSpec;
				if (Directory.Exists (destination)) {
					foreach (var file in Directory.EnumerateFiles (destination, "*", SearchOption.AllDirectories))
						File.SetLastWriteTimeUtc (file, DateTime.UtcNow);
				} else if (File.Exists (destination)) {
					File.SetLastWriteTimeUtc (destination, DateTime.UtcNow);
				}
			}

			return !Log.HasLoggedErrors;
		}

		// The file or directory being copied, so that errors point to it.
		string? currentEntry;

		// 'ditto --arch' is broken in macOS 27: it copies universal binaries with 64-bit fat headers
		// without removing any architectures, and still reports success (FB26010812,
		// https://github.com/dotnet/macios/issues/27860). So instead of running ditto, we do what
		// 'ditto --arch' is supposed to do: copy the directory, keep only the requested architectures
		// in Mach-O files, and preserve symlinks. Any difference from ditto's documented
		// behavior is a bug. Once Apple fixes ditto, we can go back to calling it.
		bool CopyWithThinning (string source, string destination, string architectures)
		{
			var copiedFiles = CreateOutputFiles ? new List<ITaskItem> () : null;
			var cancellation = new CancellationTokenSource ();
			cancellationTokenSource = cancellation;
			try {
				var target = (Abi) Enum.Parse (typeof (Abi), architectures.Replace (';', ','), ignoreCase: true) & Abi.ArchMask;
				CopyEntry (source, destination, target, copiedFiles, cancellation.Token);
				cancellation.Token.ThrowIfCancellationRequested ();
				if (copiedFiles is not null)
					CopiedFiles = copiedFiles.ToArray ();
				return true;
			} catch (OperationCanceledException) when (cancellation.IsCancellationRequested) {
				Log.LogError (7119, null, MSBStrings.E7119); // Task execution was cancelled.
				return false;
			} catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException or ArgumentException or OverflowException) {
				Log.LogError (7266, currentEntry ?? source, MSBStrings.E7266, ex.Message); // Could not copy files: {0}
				return false;
			} finally {
				cancellationTokenSource = null;
			}
		}

		void CopyEntry (string source, string destination, Abi target, List<ITaskItem>? copiedFiles, CancellationToken cancellationToken)
		{
			cancellationToken.ThrowIfCancellationRequested ();
			currentEntry = source;
			var attributes = File.GetAttributes (source);
			var isSymlink = (attributes & FileAttributes.ReparsePoint) != 0;
			if (!isSymlink && (attributes & FileAttributes.Directory) != 0) {
				// Don't copy children through a symlink left by an earlier build.
				var destinationAttributes = new DirectoryInfo (destination).Attributes;
				if (destinationAttributes != (FileAttributes) (-1) && (destinationAttributes & FileAttributes.ReparsePoint) != 0)
					File.Delete (destination);
				Directory.CreateDirectory (destination);
				foreach (var entry in Directory.EnumerateFileSystemEntries (source))
					CopyEntry (entry, Path.Combine (destination, Path.GetFileName (entry)), target, copiedFiles, cancellationToken);
				currentEntry = source;
				FileCopier.CopyFile (source, destination, metadataOnly: true);
				return;
			}

			var directory = Path.GetDirectoryName (destination) ?? "";
			Directory.CreateDirectory (directory);
			if (Directory.Exists (destination) && !PathUtils.IsSymlink (destination))
				File.Delete (destination); // Report the collision instead of copying into this directory.

			if (isSymlink || !CopyThinnedFile (source, destination, directory, target, cancellationToken))
				FileCopier.CopyFile (source, destination);
			// This sets the timestamp of the symlink itself, which is what MSBuild compares when the symlink is an input.
			if (TouchDestinationFiles)
				File.SetLastWriteTimeUtc (destination, DateTime.UtcNow);
			copiedFiles?.Add (new TaskItem (destination));
		}

		bool CopyThinnedFile (string source, string destination, string directory, Abi target, CancellationToken cancellationToken)
		{
			var temporary = Path.Combine (directory, $".{Guid.NewGuid ():N}.tmp");
			try {
				if (!MachO.TryCopyArchitectures (source, temporary, target, cancellationToken, out var removed, out var kept))
					return false;

				FileCopier.CopyFile (source, temporary, metadataOnly: true);
#if NET
				File.Move (temporary, destination, overwrite: true);
#else
				File.Delete (destination);
				File.Move (temporary, destination);
#endif
				Log.LogMessage (MessageImportance.Normal, MSBStrings.M7310, destination, removed.AsArchString (), kept.AsArchString ());
				return true;
			} finally {
				File.Delete (temporary);
			}
		}

		public void Cancel ()
		{
			if (ShouldExecuteRemotely ()) {
				BuildConnection.CancelAsync (BuildEngine4).Wait ();
			} else {
				cancellationTokenSource?.Cancel ();
			}
		}

		public IEnumerable<ITaskItem> GetAdditionalItemsToBeCopied ()
		{
			if (!Directory.Exists (Source!.ItemSpec))
				return Enumerable.Empty<ITaskItem> ();

			if (!CopyFromWindows)
				return Enumerable.Empty<ITaskItem> ();

			// TaskRunner doesn't know how to copy directories to Mac but `ditto` can take directories (and that's why we use ditto often).
			// If Source is a directory path, let's add each file within it as an TaskItem, as TaskRunner knows how to copy files to Mac.
			return Directory.GetFiles (Source.ItemSpec, "*", SearchOption.AllDirectories)
				.Select (f => new TaskItem (f));
		}

		public bool ShouldCopyToBuildServer (ITaskItem item) => true;

		public bool ShouldCreateOutputFile (ITaskItem item) => CreateOutputFiles;
	}
}
