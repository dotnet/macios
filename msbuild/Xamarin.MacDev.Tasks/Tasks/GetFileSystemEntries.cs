using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

using Microsoft.Build.Evaluation;
using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

using Xamarin.Localization.MSBuild;
using Xamarin.Messaging.Build.Client;
using Xamarin.Utils;

#nullable enable

namespace Xamarin.MacDev.Tasks {
	public class GetFileSystemEntries : XamarinTask, ICancelableTask, ITaskCallback {
		#region Inputs

		[Required]
		public ITaskItem [] DirectoryPath { get; set; } = Array.Empty<ITaskItem> ();

		[Required]
		public string Pattern { get; set; } = string.Empty;

		[Required]
		public bool Recursive { get; set; }

		[Required]
		public bool IncludeDirectories { get; set; }

		public bool IncludeUnixFileMode { get; set; }

		public bool IncludeRootDirectory { get; set; }

		public bool IncludeLastWriteTime { get; set; }

		public bool DoNotFollowDirectorySymlinks { get; set; }

		// If the input directory should be copied from Windows to the Mac in
		// a remote build.
		public bool CopyFromWindows { get; set; }
		#endregion

		#region Outputs

		[Output]
		public ITaskItem [] Entries { get; set; } = Array.Empty<ITaskItem> ();

		#endregion

		bool cancelled;

		public override bool Execute ()
		{
			if (DirectoryPath?.Any () != true) {
				Log.LogMessage (MessageImportance.Low, MSBStrings.M7159 /* Skipping {0} - {1} is empty. */, nameof (GetFileSystemEntries), nameof (DirectoryPath));
				return true;
			}

			if (ShouldExecuteRemotely ())
				return ExecuteRemotely ();

			var searchOption = Recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
			var entries = new List<ITaskItem> ();
			foreach (var item in DirectoryPath) {
				var path = item.ItemSpec.TrimEnd ('\\', '/');

				if (!Directory.Exists (path)) {
					Log.LogMessage (MessageImportance.Low, $"Skipping {path} because the directory does not exist.");
					continue;
				}

				var entriesFullPath = Recursive && DoNotFollowDirectorySymlinks ?
					EnumerateEntriesWithoutFollowingDirectorySymlinks (path) : IncludeDirectories ?
					Directory.EnumerateFileSystemEntries (path, Pattern, searchOption) :
					Directory.EnumerateFiles (path, Pattern, searchOption);
				if (IncludeDirectories && IncludeRootDirectory)
					entriesFullPath = new [] { path }.Concat (entriesFullPath);

				Log.LogMessage (MessageImportance.Low, $"Searching for {(IncludeDirectories ? "files and directories" : "files")} in {path} with pattern '{Pattern}' and search option {searchOption}. Current directory: {Environment.CurrentDirectory}");

				foreach (var entry in entriesFullPath) {
					if (cancelled) {
						Log.LogError (7119, null, MSBStrings.E7119 /* Task execution was cancelled. */);
						return false;
					}
					var recursiveDir = entry == path ? "" : entry.Substring (path.Length + 1);
					var newItem = new TaskItem (ProjectCollection.Escape (entry));
					item.CopyMetadataTo (newItem);
					newItem.SetMetadata ("RecursiveDir", recursiveDir);
					newItem.SetMetadata ("OriginalItemSpec", item.ItemSpec);
					if (IncludeLastWriteTime && (File.GetAttributes (entry) & FileAttributes.Directory) == 0)
						newItem.SetMetadata ("LastWriteTimeUtc", File.GetLastWriteTimeUtc (entry).Ticks.ToString (CultureInfo.InvariantCulture));
					if (IncludeUnixFileMode) {
						var mode = PathUtils.GetFileMode (entry);
						newItem.SetMetadata ("UnixFileMode", mode.ToString (CultureInfo.InvariantCulture));
						const int S_IFMT = 0xF000;
						const int S_IFLNK = 0xA000;
						if ((mode & S_IFMT) == S_IFLNK)
							newItem.SetMetadata ("SymlinkTarget", PathUtils.GetSymlinkTarget (entry));
					}
					entries.Add (newItem);
				}
			}

			Entries = entries.ToArray ();

			return !Log.HasLoggedErrors;
		}

		public void Cancel ()
		{
			if (ShouldExecuteRemotely ())
				BuildConnection.CancelAsync (BuildEngine4).Wait ();
			cancelled = true;
		}

		IEnumerable<string> EnumerateEntriesWithoutFollowingDirectorySymlinks (string path)
		{
			var entries = IncludeDirectories ?
				Directory.EnumerateFileSystemEntries (path, Pattern, SearchOption.TopDirectoryOnly) :
				Directory.EnumerateFiles (path, Pattern, SearchOption.TopDirectoryOnly);
			foreach (var entry in entries)
				yield return entry;

			foreach (var directory in Directory.EnumerateDirectories (path, "*", SearchOption.TopDirectoryOnly)) {
				if (cancelled || PathUtils.IsSymlink (directory))
					continue;
				foreach (var entry in EnumerateEntriesWithoutFollowingDirectorySymlinks (directory))
					yield return entry;
			}
		}

		public IEnumerable<ITaskItem> GetAdditionalItemsToBeCopied ()
		{
			if (!CopyFromWindows)
				return Enumerable.Empty<ITaskItem> ();

			// TaskRunner doesn't know how to copy directories to Mac, so list each file.
			var rv = new List<string> ();
			foreach (var path in DirectoryPath) {
				var spec = path.ItemSpec;
				if (!Directory.Exists (spec))
					continue;

				var files = Directory.GetFiles (spec, "*", SearchOption.AllDirectories);
				foreach (var file in files) {
					// Only copy non-empty files, so that we don't end up
					// copying an empty file that happens to be an output file
					// from a previous target (and thus overwriting that file
					// on Windows).
					var finfo = new FileInfo (file);
					if (!finfo.Exists || finfo.Length == 0)
						continue;
					rv.Add (file);
				}
			}

			return rv.Select (f => new TaskItem (f));
		}

		public bool ShouldCopyToBuildServer (ITaskItem item) => true;

		public bool ShouldCreateOutputFile (ITaskItem item) => false;
	}
}
