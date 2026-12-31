using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;

using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

using Xamarin.Localization.MSBuild;
using Xamarin.Messaging.Build.Client;
using Xamarin.Utils;

namespace Xamarin.MacDev.Tasks {
	public class CreateXcArchive : XcodeBuildTask, ITaskCallback {

		// Task input parameters
		public string ProjectPath { get; set; } = string.Empty;

		public string SchemeName { get; set; } = string.Empty;

		public string Configuration { get; set; } = string.Empty;

		public string ArchivePlatform { get; set; } = string.Empty;

		public string DerivedDataPath { get; set; } = string.Empty;

		public string PackageCachePath { get; set; } = string.Empty;

		public string [] InputExcludeDirectories { get; set; } = [];

		public string [] CopiedSourceFiles { get; set; } = [];

		public string SourceFileList { get; set; } = "";


		readonly string [] archive_args = new string [] {
			"BUILD_LIBRARY_FOR_DISTRIBUTION=YES", "ENABLE_BITCODE=NO", "OBJC_CFLAGS=\"-fno-objc-msgsend-selector-stubs -ObjC\"",
			"OTHER_LDFLAGS=-Xlinker -ObjC", "OTHER_SWIFT_FLAGS=\"-no-verify-emitted-module-interface\"",
			"SKIP_INSTALL=NO", "SWIFT_INSTALL_OBJC_HEADER=YES",
		};

		protected override string Command { get; set; } = "archive";

		protected override IList<string> GenerateCommandLineCommands ()
		{
			var args = new List<string> ();

			if (!string.IsNullOrEmpty (ProjectPath)) {
				args.Add ("-project");
				args.Add (Path.GetFullPath (ProjectPath));
			}

			if (!string.IsNullOrEmpty (SchemeName)) {
				args.Add ("-scheme");
				args.Add (SchemeName);
			}

			if (!string.IsNullOrEmpty (Configuration)) {
				args.Add ("-configuration");
				args.Add (Configuration);
			}

			if (!string.IsNullOrEmpty (ArchivePlatform)) {
				args.Add ("-destination");
				args.Add (ArchivePlatform);
			}

			if (!string.IsNullOrEmpty (OutputPath)) {
				args.Add ("-archivePath");
				args.Add (Path.GetFullPath (OutputPath));
			}

			if (!string.IsNullOrEmpty (DerivedDataPath)) {
				args.Add ("-derivedDataPath");
				args.Add (Path.GetFullPath (DerivedDataPath));
			}

			if (!string.IsNullOrEmpty (PackageCachePath)) {
				args.Add ("-packageCachePath");
				args.Add (Path.GetFullPath (PackageCachePath));
			}

			args.AddRange (archive_args);

			return args;
		}

		public override bool Execute ()
		{
			if (!Directory.Exists (ProjectPath)) {
				Log.LogError (7254, null, MSBStrings.E7254, ProjectPath); // The Xcode project item: '{0}' could not be found. Please update the 'Include' value to a path containing a valid '.xcodeproj' file.
				return false;
			}

			if (ShouldExecuteRemotely ()) {
				CopiedSourceFiles = GetAdditionalItemsToBeCopied ().Select (item => GetRemotePath (item.ItemSpec)).ToArray ();
				ProjectPath = GetRemotePath (ProjectPath);
				DerivedDataPath = GetRemotePath (DerivedDataPath);
				PackageCachePath = GetRemotePath (PackageCachePath);
				SourceFileList = GetRemotePath (SourceFileList);
				return base.Execute ();
			}

			if (CopiedSourceFiles.Length > 0)
				SynchronizeSourceFiles ();

			return base.Execute ();
		}

		protected void SynchronizeSourceFiles ()
		{
			var currentFiles = new HashSet<string> (CopiedSourceFiles.Select (path => PathUtils.ResolveSymbolicLinks (Path.GetFullPath (path))), StringComparer.Ordinal);
			if (File.Exists (SourceFileList)) {
				foreach (var previousFile in File.ReadAllLines (SourceFileList)) {
					var resolvedPath = PathUtils.ResolveSymbolicLinks (Path.GetFullPath (previousFile));
					if (!currentFiles.Contains (resolvedPath) && PathUtils.IsPathContained (WorkingDirectory, previousFile))
						File.Delete (previousFile);
				}
			}
			Directory.CreateDirectory (Path.GetDirectoryName (Path.GetFullPath (SourceFileList)));
			File.WriteAllLines (SourceFileList, CopiedSourceFiles);
		}

		public IEnumerable<ITaskItem> GetAdditionalItemsToBeCopied ()
		{
			if (!Directory.Exists (WorkingDirectory))
				yield break;

			foreach (var item in GetSourceFiles (WorkingDirectory))
				yield return item;
		}

		IEnumerable<ITaskItem> GetSourceFiles (string directory)
		{
			var fullPath = Path.GetFullPath (directory).TrimEnd (Path.DirectorySeparatorChar);
			var comparison = Path.DirectorySeparatorChar == '\\' ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
			if (InputExcludeDirectories.Any (excluded => !string.IsNullOrEmpty (excluded) &&
				(string.Equals (Path.GetFullPath (excluded).TrimEnd (Path.DirectorySeparatorChar), fullPath, comparison) ||
				PathUtils.IsPathContained (excluded, directory))))
				yield break;

			foreach (var file in Directory.EnumerateFiles (directory))
				yield return new TaskItem (file);

			foreach (var subdirectory in Directory.EnumerateDirectories (directory)) {
				foreach (var item in GetSourceFiles (subdirectory))
					yield return item;
			}
		}

		public bool ShouldCopyToBuildServer (ITaskItem item) => true;

		public bool ShouldCreateOutputFile (ITaskItem item) => false;

	}
}
