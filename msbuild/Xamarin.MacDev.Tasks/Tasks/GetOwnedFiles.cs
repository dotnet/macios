// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

using Xamarin.Localization.MSBuild;
using Xamarin.Messaging.Build.Client;

#nullable enable

namespace Xamarin.MacDev.Tasks {
	public class GetOwnedFiles : XamarinTask, ITaskCallback {
		[Required]
		public ITaskItem [] Files { get; set; } = [];

		[Required]
		public ITaskItem [] Directories { get; set; } = [];

		[Output]
		public ITaskItem [] OwnedFiles { get; set; } = [];

		public override bool Execute ()
		{
			if (ShouldExecuteRemotely ())
				return ExecuteRemotely ();

			var ownedFiles = new List<ITaskItem> ();
			foreach (var file in Files) {
				var path = Path.GetFullPath (file.ItemSpec);
				if (Directories.Any (directory => IsOwnedPath (directory.ItemSpec, path))) {
					var item = new TaskItem (file);
					item.ItemSpec = path;
					ownedFiles.Add (item);
				} else {
					Log.LogMessage (MessageImportance.Low, MSBStrings.SkippingUnownedFile, path);
				}
			}
			OwnedFiles = ownedFiles.ToArray ();
			return !Log.HasLoggedErrors;
		}

		internal static bool IsOwnedPath (string directory, string path)
		{
			var root = Path.GetFullPath (directory).TrimEnd (Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
			path = Path.GetFullPath (path).TrimEnd (Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
			var comparison = Path.DirectorySeparatorChar == '\\' ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
			if (!path.StartsWith (root, comparison))
				return false;

			var current = root;
			foreach (var component in path.Substring (root.Length).Split (Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)) {
				current = Path.Combine (current, component);
				try {
					if ((File.GetAttributes (current) & FileAttributes.ReparsePoint) != 0)
						return false;
				} catch (FileNotFoundException) {
					return true;
				} catch (DirectoryNotFoundException) {
					return true;
				}
			}
			return true;
		}

		public bool ShouldCopyToBuildServer (ITaskItem item) => false;
		public bool ShouldCreateOutputFile (ITaskItem item) => false;
		public IEnumerable<ITaskItem> GetAdditionalItemsToBeCopied () => Enumerable.Empty<ITaskItem> ();
	}
}
