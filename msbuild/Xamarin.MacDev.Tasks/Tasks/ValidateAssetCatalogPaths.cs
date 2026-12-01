// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using Microsoft.Build.Framework;

using Xamarin.Localization.MSBuild;
using Xamarin.Messaging.Build.Client;

namespace Xamarin.MacDev.Tasks {
	public class ValidateAssetCatalogPaths : XamarinTask, IHasProjectDir, ITaskCallback {
		[Required]
		public string ProjectDir { get; set; } = "";

		public ITaskItem [] ImageAssets { get; set; } = [];

		public string XSAppIconAssets { get; set; } = "";

		public string XSLaunchImageAssets { get; set; } = "";

		public override bool Execute ()
		{
			// Empty directories aren't copied to the build server.
			if (DirectoryExists (XSAppIconAssets))
				XSAppIconAssets = "";
			if (DirectoryExists (XSLaunchImageAssets))
				XSLaunchImageAssets = "";

			if (ShouldExecuteRemotely ())
				return ExecuteRemotely ();

			ValidateDirectory (XSAppIconAssets, "XSAppIconAssets");
			ValidateDirectory (XSLaunchImageAssets, "XSLaunchImageAssets");
			return !Log.HasLoggedErrors;
		}

		bool DirectoryExists (string value)
			=> !string.IsNullOrEmpty (value) && Directory.Exists (Path.Combine (ProjectDir, value.Replace ('\\', '/')));

		void ValidateDirectory (string value, string key)
		{
			if (string.IsNullOrEmpty (value))
				return;

			var directory = Path.GetFullPath (Path.Combine (ProjectDir, value.Replace ('\\', '/')));
			var prefix = directory.TrimEnd (Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
			foreach (var asset in ImageAssets) {
				var path = Path.GetFullPath (Path.Combine (ProjectDir, BundleResource.GetVirtualProjectPath (this, asset)));
				if (path.StartsWith (prefix, StringComparison.Ordinal) && File.Exists (asset.GetMetadata ("FullPath")))
					return;
			}

			Log.LogWarning (7239, null, MSBStrings.W7239, key, value);
		}

		public bool ShouldCopyToBuildServer (ITaskItem item) => File.Exists (item.ItemSpec);

		public bool ShouldCreateOutputFile (ITaskItem item) => false;

		public IEnumerable<ITaskItem> GetAdditionalItemsToBeCopied () => Enumerable.Empty<ITaskItem> ();
	}
}
