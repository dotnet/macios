// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

#nullable enable

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

using Xamarin.Localization.MSBuild;
using Xamarin.Messaging.Build.Client;
using Xamarin.Utils;

namespace Xamarin.MacDev.Tasks {
	// Chooses each app extension's destination from its manifest and determines whether it needs copying.
	// For remote builds, the copy checks run on the Mac, where the source bundles and outputs reside.
	public class ResolveAppExtensionReferences : XamarinTask, ITaskCallback {
		[Required]
		public string AppBundlePath { get; set; } = "";

		[Required]
		public string CopyStampDirectory { get; set; } = "";

		public ITaskItem [] AppExtensionReferences { get; set; } = [];

		[Output]
		public ITaskItem [] ResolvedAppExtensionReferences { get; set; } = [];

		public override bool Execute ()
		{
			if (ShouldExecuteRemotely ()) {
				var references = AppExtensionReferences.Select (v => new TaskItem (v)).ToArray ();
				if (!ExecuteRemotely (out var _, runner => runner.FixReferencedItems (this, AppExtensionReferences)))
					return false;

				for (var i = 0; i < references.Length; i++) {
					// Keep the Mac's freshness result, but signing imports still need the Windows paths.
					references [i].SetMetadata ("ContainerName", ResolvedAppExtensionReferences [i].GetMetadata ("ContainerName"));
					references [i].SetMetadata ("BundleRelativePath", ResolvedAppExtensionReferences [i].GetMetadata ("BundleRelativePath"));
					references [i].SetMetadata ("CopyRequired", ResolvedAppExtensionReferences [i].GetMetadata ("CopyRequired"));
					references [i].SetMetadata ("CopyStampFile", Path.Combine (CopyStampDirectory, references [i].GetMetadata ("ContainerName"), Path.GetFileName (references [i].ItemSpec) + ".stamp"));
				}
				ResolvedAppExtensionReferences = references;
				return true;
			}

			var resolved = new List<ITaskItem> ();
			foreach (var reference in AppExtensionReferences) {
				var item = new TaskItem (reference);
				var container = "XPCServices";
				if (Path.GetExtension (item.ItemSpec) != ".xpc") {
					var manifestPath = PlatformFrameworkHelper.GetAppManifestPath (Platform, item.ItemSpec);
					PDictionary plist;
					try {
						plist = PDictionary.OpenFile (manifestPath);
					} catch (Exception ex) {
						Log.LogError (10, manifestPath, MSBStrings.E0010, manifestPath, ex.Message); // Error loading '{0}': {1}
						continue;
					}

					var legacy = plist.Get<PDictionary> ("NSExtension");
					var extensionKit = plist.Get<PDictionary> ("EXAppExtensionAttributes");
					if ((legacy is null) == (extensionKit is null)) {
						Log.LogError (7236, manifestPath, MSBStrings.E7236, manifestPath); // The app extension manifest '{0}' must contain exactly one of the NSExtension and EXAppExtensionAttributes dictionaries.
						continue;
					}

					container = extensionKit is null ? "PlugIns" : "Extensions";
					item.SetMetadata ("ManifestPath", manifestPath);
				}

				item.SetMetadata ("ContainerName", container);
				var relativePath = Platform == ApplePlatform.MacOSX || Platform == ApplePlatform.MacCatalyst
					? Path.Combine ("Contents", container)
					: container;
				item.SetMetadata ("BundleRelativePath", relativePath + Path.DirectorySeparatorChar);
				var stampFile = Path.Combine (CopyStampDirectory, container, Path.GetFileName (item.ItemSpec) + ".stamp");
				item.SetMetadata ("CopyStampFile", stampFile);
				item.SetMetadata ("CopyRequired", "true");
				if (Directory.Exists (item.ItemSpec)) {
					var files = Directory.GetFiles (item.ItemSpec, "*", SearchOption.AllDirectories);
					Array.Sort (files, StringComparer.Ordinal);
					item.SetMetadata ("InputFiles", string.Join (";", files));
					var destination = Path.Combine (AppBundlePath, relativePath, Path.GetFileName (item.ItemSpec));
					var sourcePrefix = item.ItemSpec.TrimEnd (Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
					var outputs = files.Select (v => v.Substring (sourcePrefix.Length))
						.Where (v => !IsRemovedAfterCopy (v))
						.Select (v => Path.Combine (destination, v)).ToArray ();
					item.SetMetadata ("OutputFiles", string.Join (";", outputs));
					var inputs = files.Concat (Directory.GetDirectories (item.ItemSpec, "*", SearchOption.AllDirectories)
						.Where (v => PathUtils.IsSymlink (v))
						.Select (v => v + " -> " + PathUtils.GetSymlinkTarget (v)))
						.OrderBy (v => v, StringComparer.Ordinal).ToArray ();
					var inputList = stampFile + ".inputs";
					var inputsChanged = !File.Exists (inputList) || !File.ReadAllLines (inputList).SequenceEqual (inputs);
					var stampTime = File.GetLastWriteTimeUtc (stampFile);
					// Windows only has placeholders for remote outputs, so decide freshness here on the Mac.
					var copyRequired = inputsChanged || !File.Exists (stampFile)
						|| File.GetLastWriteTimeUtc (inputList) > stampTime
						|| files.Any (v => File.GetLastWriteTimeUtc (v) > stampTime)
						|| outputs.Any (v => !File.Exists (v));
					item.SetMetadata ("CopyRequired", copyRequired ? "true" : "false");
					if (inputsChanged) {
						Directory.CreateDirectory (Path.Combine (CopyStampDirectory, container));
						File.WriteAllLines (inputList, inputs);
					}
				}
				resolved.Add (item);
			}

			ResolvedAppExtensionReferences = resolved.ToArray ();
			return !Log.HasLoggedErrors;
		}

		public bool ShouldCopyToBuildServer (ITaskItem item) => false;

		public bool ShouldCreateOutputFile (ITaskItem item) => false;

		static bool IsRemovedAfterCopy (string relativePath)
		{
			var components = relativePath.Split (Path.DirectorySeparatorChar);
			for (var i = 0; i < components.Length; i++) {
				if (components [i] == "_CodeSignature")
					return true;
				if (!components [i].EndsWith (".framework", StringComparison.OrdinalIgnoreCase))
					continue;
				var directory = i + 1;
				if (directory + 2 < components.Length && components [directory] == "Versions")
					directory += 2;
				if (directory < components.Length && (components [directory] == "Headers" || components [directory] == "Modules" || components [directory] == "PrivateHeaders"))
					return true;
			}
			return false;
		}

		public IEnumerable<ITaskItem> GetAdditionalItemsToBeCopied ()
		{
			return AppExtensionReferences
				.Where (v => v.GetMetadata ("IsAdditionalAppExtension") == "true" && Directory.Exists (v.ItemSpec))
				.SelectMany (v => Directory.GetFiles (v.ItemSpec, "*", SearchOption.AllDirectories))
				.Select (v => new TaskItem (v));
		}
	}
}
