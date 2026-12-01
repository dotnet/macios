using System;
using System.IO;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Task = System.Threading.Tasks.Task;

using Microsoft.Build.Framework;
using TaskItem = Microsoft.Build.Utilities.TaskItem;

using Xamarin.MacDev;
using Xamarin.Utils;
using Xamarin.Localization.MSBuild;
using Xamarin.Messaging.Build.Client;

#nullable enable

namespace Xamarin.MacDev.Tasks {
	public class CompileSceneKitAssets : XamarinParallelTask, ICancelableTask, IHasProjectDir, IHasResourcePrefix {
		readonly CancellationTokenSource cancellationTokenSource = new ();

		protected override string MaxDegreeOfParallelismPropertyName => "SceneKitMaxDegreeOfParallelism";

		#region Inputs

		[Required]
		public string AppBundleName { get; set; } = "";

		public string CopySceneKitAssetsPath { get; set; } = "";

		[Required]
		public string IntermediateOutputPath { get; set; } = "";

		public bool IsWatchApp { get; set; }

		[Required]
		public string ProjectDir { get; set; } = "";

		[Required]
		public string ResourcePrefix { get; set; } = "";

		[Required]
		public ITaskItem [] SceneKitAssets { get; set; } = Array.Empty<ITaskItem> ();

		[Required]
		public string SdkPlatform { get; set; } = "";

		[Required]
		public string SdkRoot { get; set; } = "";

		[Required]
		public string SdkVersion { get; set; } = "";

		#endregion

		#region Outputs

		[Output]
		public ITaskItem [] BundleResources { get; set; } = [];

		#endregion

		const string ToolName = "copySceneKitAssets";

		protected virtual string OperatingSystem {
			get {
				return PlatformFrameworkHelper.GetOperatingSystem (TargetFrameworkMoniker);
			}
		}

		System.Threading.Tasks.Task<Execution> CopySceneKitAssets (string scnassets, string output, string intermediate, CancellationToken cancellationToken)
		{
			var environment = new Dictionary<string, string?> ();
			var args = new List<string> ();

			args.Add (Path.GetFullPath (scnassets));
			args.Add ("-o");
			args.Add (Path.GetFullPath (output));
			args.Add ($"--sdk-root={SdkRoot}");

			var platform = PlatformUtils.GetTargetPlatform (SdkPlatform, IsWatchApp);
			if (platform is not null)
				args.Add ($"--target-platform={platform}");

			args.Add ($"--target-version={SdkVersion}");

			args.Add ($"--target-build-dir={Path.GetFullPath (intermediate)}");
			args.Add ($"--resources-folder-path={AppBundleName}");

			var executable = GetExecutable (args, ToolName, CopySceneKitAssetsPath);
			return ExecuteAsync (executable, args, environment: environment, showErrorIfFailure: true, cancellationToken: cancellationToken, suppressErrorIfCancelled: true);
		}

		static bool TryGetScnAssetsPath (string file, out string scnassets)
		{
			scnassets = file;
			while (scnassets.Length > 0 && Path.GetExtension (scnassets).ToLowerInvariant () != ".scnassets")
				scnassets = Path.GetDirectoryName (scnassets)!;
			return scnassets.Length > 0;
		}

		public override bool Execute ()
		{
			if (ShouldExecuteRemotely ()) {
				return ExecuteRemotely (out var _, (taskRunner) => {
					taskRunner.FixReferencedItems (this, SceneKitAssets);
					FixUpRootedPaths (SceneKitAssets);
				});
			}

			var cancellationToken = cancellationTokenSource.Token;
			if (cancellationToken.IsCancellationRequested)
				return false;

			var intermediateRoot = Path.GetFullPath (Path.Combine (IntermediateOutputPath, ToolName));
			var intermediate = Path.GetFullPath (Path.Combine (intermediateRoot, AppBundleName));
			if (Path.IsPathRooted (AppBundleName) || !PathUtils.IsPathContained (intermediateRoot, intermediate)) {
				Log.LogError (MSBStrings.E7197 /* The SceneKit asset '{0}' would be written to '{1}', which is outside the intermediate output directory '{2}'. */, AppBundleName, intermediate, intermediateRoot);
				return false;
			}
			var bundleResources = new List<ITaskItem> ();
			var modified = new HashSet<string> ();
			var modifiedTriggerOutputs = new Dictionary<string, string> ();
			var catalogItems = new Dictionary<string, ITaskItem> ();
			var catalogOutputs = new Dictionary<string, string> ();
			var selectedOutputOwners = new Dictionary<string, string> (StringComparer.OrdinalIgnoreCase);
			var ignoredOutputOwners = new Dictionary<string, HashSet<string>> (StringComparer.OrdinalIgnoreCase);
			var expectedOutputs = new List<(string Source, string Output)> ();
			var sceneKitAssets = CollectBundleResources.ComputeLogicalNameAndDetectDuplicates (this, SceneKitAssets, ProjectDir, ResourcePrefix, "SceneKitAsset");
			var selectedAssetKeys = new HashSet<string> (sceneKitAssets.Select (asset => asset.ItemSpec + "\0" + asset.GetMetadata ("LogicalName")), StringComparer.Ordinal);

			foreach (var asset in SceneKitAssets) {
				if (selectedAssetKeys.Contains (asset.ItemSpec + "\0" + asset.GetMetadata ("LogicalName")) || !File.Exists (asset.ItemSpec))
					continue;
				if (!TryGetScnAssetsPath (asset.ItemSpec, out var sourceCatalog))
					continue;

				var logicalName = asset.GetMetadata ("LogicalName").Replace ('\\', Path.DirectorySeparatorChar);
				if (Path.IsPathRooted (logicalName) || !TryGetScnAssetsPath (logicalName, out _))
					continue;
				var outputPath = Path.GetFullPath (Path.Combine (intermediate, logicalName));
				if (!IsLexicallyContainedOrEqual (intermediate, outputPath))
					continue;

				outputPath = Path.GetFullPath (outputPath);
				sourceCatalog = Path.GetFullPath (sourceCatalog);
				if (!ignoredOutputOwners.TryGetValue (outputPath, out var owners))
					ignoredOutputOwners.Add (outputPath, owners = new HashSet<string> (StringComparer.OrdinalIgnoreCase));
				owners.Add (sourceCatalog);
			}

			foreach (var asset in sceneKitAssets) {
				if (!File.Exists (asset.ItemSpec))
					continue;

				// get the .scnassets directory path
				if (!TryGetScnAssetsPath (asset.ItemSpec, out var scnassets))
					continue;

				var logicalName = asset.GetMetadata ("LogicalName");
				var normalizedLogicalName = logicalName.Replace ('\\', Path.DirectorySeparatorChar);
				if (Path.IsPathRooted (normalizedLogicalName)) {
					var rootedOutputPath = Path.GetFullPath (Path.Combine (intermediate, normalizedLogicalName));
					Log.LogError (MSBStrings.E7197 /* The SceneKit asset '{0}' would be written to '{1}', which is outside the intermediate output directory '{2}'. */, asset.ItemSpec, rootedOutputPath, intermediate);
					continue;
				}
				if (!TryGetScnAssetsPath (normalizedLogicalName, out var logicalScnAssetsPath)) {
					Log.LogError (null, null, null, asset.ItemSpec, MSBStrings.E7136 /* Unable to compute the path of the *.scnassets path from the item's LogicalName '{0}'. */ , logicalName);
					continue;
				}

				scnassets = Path.GetFullPath (scnassets);
				var catalogOutput = Path.GetFullPath (Path.Combine (intermediate, logicalScnAssetsPath));
				if (!PathUtils.IsPathContained (intermediate, catalogOutput)) {
					Log.LogError (MSBStrings.E7197 /* The SceneKit asset '{0}' would be written to '{1}', which is outside the intermediate output directory '{2}'. */, asset.ItemSpec, catalogOutput, intermediate);
					continue;
				}
				if (catalogOutputs.TryGetValue (scnassets, out var existingCatalogOutput) && !string.Equals (existingCatalogOutput, catalogOutput, StringComparison.OrdinalIgnoreCase)) {
					Log.LogError (MSBStrings.E7204 /* The SceneKit catalog '{0}' has inconsistent output paths '{1}' and '{2}'. */, scnassets, existingCatalogOutput, catalogOutput);
					continue;
				}
				catalogOutputs [scnassets] = catalogOutput;

				var outputPath = Path.GetFullPath (Path.Combine (intermediate, normalizedLogicalName));
				var outputPathDirectory = Path.GetDirectoryName (outputPath)!;
				if (!IsLexicallyContainedOrEqual (intermediate, outputPathDirectory)) {
					Log.LogError (MSBStrings.E7197 /* The SceneKit asset '{0}' would be written to '{1}', which is outside the intermediate output directory '{2}'. */, asset.ItemSpec, outputPath, intermediate);
					continue;
				}
				if (!IsLexicallyContainedOrEqual (catalogOutput, outputPathDirectory)) {
					Log.LogError (MSBStrings.E7197 /* The SceneKit asset '{0}' would be written to '{1}', which is outside the intermediate output directory '{2}'. */, asset.ItemSpec, outputPath, catalogOutput);
					continue;
				}
				var outputItemSpec = Path.Combine (IntermediateOutputPath, ToolName, AppBundleName, normalizedLogicalName);
				var output = new TaskItem (outputItemSpec);
				if (selectedOutputOwners.TryGetValue (outputPath, out var existingOwner)) {
					Log.LogError (MSBStrings.E7203 /* SceneKit asset files from catalogs '{0}' and '{1}' both map to output path '{2}'. */, existingOwner, scnassets, outputPath);
				} else {
					selectedOutputOwners.Add (outputPath, scnassets);
				}

				if (!catalogItems.ContainsKey (scnassets)) {
					// Base the new item on @asset, to get the `DefiningProject*` metadata too
					var scnassetsItem = new TaskItem (asset);

					// .. but we really want it to be for @scnassets, so set ItemSpec accordingly
					scnassetsItem.ItemSpec = scnassets;

					// .. and set LogicalName, the original one is for @asset
					scnassetsItem.SetMetadata ("LogicalName", logicalScnAssetsPath);

					// .. and remove the @OriginalItemSpec which is for @asset
					scnassetsItem.RemoveMetadata ("OriginalItemSpec");

					// The Link metadata is for the asset, but 'scnassetsItem' is the containing *.scnasset directory,
					// so we need to update the Link metadata accordingly (if it exists).
					var link = scnassetsItem.GetMetadata ("Link");
					if (!string.IsNullOrEmpty (link)) {
						var newLinkLength = link.Length - (asset.ItemSpec.Length - scnassets.Length);
						if (newLinkLength > 0 && newLinkLength < link.Length) {
							link = link.Substring (0, newLinkLength);
							scnassetsItem.SetMetadata ("Link", link);
						}
					}

					var assetMetadata = asset.GetMetadata ("DefiningProjectFullPath");
					if (assetMetadata != scnassetsItem.GetMetadata ("DefiningProjectFullPath")) {
						// xbuild doesn't set this, so we'll do it
						//
						// `DefiningProjectFullPath` is a reserved metadata for msbuild, so
						// setting this is not allowed anyway
						scnassetsItem.SetMetadata ("DefiningProjectFullPath", assetMetadata);
					}

					catalogItems.Add (scnassets, scnassetsItem);
				}

				if (!modified.Contains (scnassets) && (!File.Exists (outputPath) || File.GetLastWriteTimeUtc (asset.ItemSpec) > File.GetLastWriteTimeUtc (outputPath))) {
					modified.Add (scnassets);
					modifiedTriggerOutputs.Add (scnassets, outputPath);
				}

				output.SetMetadata ("LogicalName", logicalName);
				output.SetMetadata ("Optimize", "false");
				bundleResources.Add (output);
				var outputFileName = Path.GetFileName (outputPath);
				if (!outputFileName.StartsWith (".", StringComparison.Ordinal) && !string.Equals (outputFileName, "Settings.json", StringComparison.OrdinalIgnoreCase))
					expectedOutputs.Add ((scnassets, outputPath));
			}

			if (Log.HasLoggedErrors) {
				BundleResources = bundleResources.ToArray ();
				return false;
			}

			if (modified.Count == 0) {
				BundleResources = bundleResources.ToArray ();
				return !cancellationToken.IsCancellationRequested && !Log.HasLoggedErrors;
			}

			if (!Directory.Exists (intermediate))
				Directory.CreateDirectory (intermediate);

			var modifiedOutputDirectories = new HashSet<string> (modified.Select (source => catalogOutputs [source]), StringComparer.OrdinalIgnoreCase);
			var work = new List<(string Source, string Output, string RelativeOutput, string TriggerOutput)> ();
			foreach (var catalog in catalogItems) {
				var output = catalogOutputs [catalog.Key];
				if (!modifiedOutputDirectories.Contains (output))
					continue;

				if (!PathUtils.IsPathContained (intermediate, output)) {
					Log.LogError (MSBStrings.E7197 /* The SceneKit asset '{0}' would be written to '{1}', which is outside the intermediate output directory '{2}'. */, catalog.Key, output, intermediate);
					continue;
				}

				var relativeOutput = PathUtils.AbsoluteToRelative (intermediate, output);
				if (Path.IsPathRooted (relativeOutput)) {
					Log.LogError (MSBStrings.E7197 /* The SceneKit asset '{0}' would be written to '{1}', which is outside the intermediate output directory '{2}'. */, catalog.Key, output, intermediate);
					continue;
				}

				var triggerOutput = modifiedTriggerOutputs.TryGetValue (catalog.Key, out var modifiedOutput) ? modifiedOutput : "";
				work.Add ((catalog.Key, output, relativeOutput, triggerOutput));
			}
			BundleResources = bundleResources.ToArray ();
			if (Log.HasLoggedErrors)
				return false;

			var stagingRoots = new List<string> ();
			var stagedWork = new List<(string Source, string Output, string TemporaryOutput, string TriggerOutput)> ();
			var stagingLock = new object ();
			try {
				ForEach (work.GroupBy (item => item.Output, StringComparer.OrdinalIgnoreCase), (group) => {
					foreach (var item in group) {
						if (cancellationToken.IsCancellationRequested)
							return;

						var stagingRoot = Path.Combine (intermediateRoot, ".tmp-" + Guid.NewGuid ().ToString ("N"));
						var stagingIntermediate = Path.GetFullPath (Path.Combine (stagingRoot, AppBundleName));
						var temporaryOutput = Path.Combine (stagingIntermediate, item.RelativeOutput);
						lock (stagingLock)
							stagingRoots.Add (stagingRoot);

						try {
							if (!PathUtils.IsPathContained (stagingRoot, stagingIntermediate)) {
								Log.LogError (MSBStrings.E7197 /* The SceneKit asset '{0}' would be written to '{1}', which is outside the intermediate output directory '{2}'. */, item.Source, stagingIntermediate, stagingRoot);
								return;
							}

							Directory.CreateDirectory (Path.GetDirectoryName (temporaryOutput)!);
							var result = CopySceneKitAssets (item.Source, temporaryOutput, stagingIntermediate, cancellationToken).GetAwaiter ().GetResult ();
							if (result.ExitCode == 0 && !cancellationToken.IsCancellationRequested) {
								if (!Directory.Exists (temporaryOutput)) {
									Log.LogError (MSBStrings.E7205 /* The SceneKit asset tool did not create its expected output directory '{0}' for catalog '{1}'. */, temporaryOutput, item.Source);
								} else {
									lock (stagingLock)
										stagedWork.Add ((item.Source, item.Output, temporaryOutput, item.TriggerOutput));
								}
							}
						} catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) {
							// Cancellation is requested by MSBuild; don't report it as a tool failure.
						} catch (AggregateException e) when (e.InnerException is OperationCanceledException && cancellationToken.IsCancellationRequested) {
							// Cancellation is requested by MSBuild; don't report it as a tool failure.
						}
					}
				});

				if (cancellationToken.IsCancellationRequested || Log.HasLoggedErrors || stagedWork.Count != work.Count)
					return false;

				foreach (var expectedOutput in expectedOutputs) {
					if (!modifiedOutputDirectories.Contains (catalogOutputs [expectedOutput.Source]))
						continue;

					var stagedCatalog = stagedWork.First (item => string.Equals (item.Source, expectedOutput.Source, StringComparison.Ordinal));
					var relativeOutput = PathUtils.AbsoluteToRelative (stagedCatalog.Output, expectedOutput.Output);
					var stagedOutput = Path.Combine (stagedCatalog.TemporaryOutput, relativeOutput);
					if (!ExistsOrIsSymlink (stagedCatalog.TemporaryOutput, stagedOutput))
						Log.LogError (MSBStrings.E7206 /* The SceneKit asset tool did not produce the expected output '{0}' for catalog '{1}'. */, expectedOutput.Output, expectedOutput.Source);
				}

				if (Log.HasLoggedErrors)
					return false;

				var filesToPublish = new List<(string Source, string Catalog, string OutputDirectory, string OutputFile, bool IsSymlink, bool IsDirectory)> ();
				var outputOwners = new Dictionary<string, string> (StringComparer.OrdinalIgnoreCase);
				var outputDirectoryOwners = new Dictionary<string, string> (StringComparer.OrdinalIgnoreCase);
				foreach (var item in stagedWork) {
					foreach (var (temporaryFile, isSymlink, isDirectory) in EnumerateSceneKitAssets (item.TemporaryOutput)) {
						var temporaryFileDirectory = Path.GetDirectoryName (temporaryFile)!;
						var temporaryOutputPath = Path.GetFullPath (item.TemporaryOutput).TrimEnd (Path.DirectorySeparatorChar);
						var temporaryFileDirectoryPath = Path.GetFullPath (temporaryFileDirectory).TrimEnd (Path.DirectorySeparatorChar);
						if (!string.Equals (temporaryOutputPath, temporaryFileDirectoryPath, StringComparison.OrdinalIgnoreCase) && !PathUtils.IsPathContained (item.TemporaryOutput, temporaryFileDirectory)) {
							Log.LogError (MSBStrings.E7197 /* The SceneKit asset '{0}' would be written to '{1}', which is outside the intermediate output directory '{2}'. */, item.Source, temporaryFile, item.TemporaryOutput);
							continue;
						}
						if (!isSymlink && !PathUtils.IsPathContained (item.TemporaryOutput, temporaryFile)) {
							Log.LogError (MSBStrings.E7197 /* The SceneKit asset '{0}' would be written to '{1}', which is outside the intermediate output directory '{2}'. */, item.Source, temporaryFile, item.TemporaryOutput);
							continue;
						}

						var relativePath = PathUtils.AbsoluteToRelative (item.TemporaryOutput, temporaryFile);
						var outputFile = Path.GetFullPath (Path.Combine (item.Output, relativePath));
						var hasSelectedOwner = selectedOutputOwners.TryGetValue (outputFile, out var selectedCatalog);
						if (ignoredOutputOwners.TryGetValue (outputFile, out var ignoredCatalogs) && ignoredCatalogs.Contains (item.Source) && (!hasSelectedOwner || !string.Equals (selectedCatalog, item.Source, StringComparison.OrdinalIgnoreCase)))
							continue;

						var outputFileDirectory = Path.GetDirectoryName (outputFile)!;
						if (!IsLexicallyContainedOrEqual (item.Output, outputFileDirectory)) {
							Log.LogError (MSBStrings.E7197 /* The SceneKit asset '{0}' would be written to '{1}', which is outside the intermediate output directory '{2}'. */, item.Source, outputFile, item.Output);
							continue;
						}

						string? conflictingCatalog = null;
						var ancestorDirectory = outputFileDirectory;
						while (true) {
							if (outputOwners.TryGetValue (ancestorDirectory, out conflictingCatalog))
								break;
							if (string.Equals (ancestorDirectory, intermediate, StringComparison.OrdinalIgnoreCase))
								break;
							ancestorDirectory = Path.GetDirectoryName (ancestorDirectory)!;
						}
						if (conflictingCatalog is null && outputDirectoryOwners.TryGetValue (outputFile, out var descendantCatalog))
							conflictingCatalog = descendantCatalog;
						if (conflictingCatalog is not null) {
							Log.LogError (MSBStrings.E7203 /* SceneKit asset files from catalogs '{0}' and '{1}' both map to output path '{2}'. */, conflictingCatalog, item.Source, outputFile);
							continue;
						}

						if (outputOwners.TryGetValue (outputFile, out var otherCatalog) && !string.Equals (otherCatalog, item.Source, StringComparison.OrdinalIgnoreCase)) {
							Log.LogError (MSBStrings.E7203 /* SceneKit asset files from catalogs '{0}' and '{1}' both map to output path '{2}'. */, otherCatalog, item.Source, outputFile);
							continue;
						}

						outputOwners [outputFile] = item.Source;
						ancestorDirectory = outputFileDirectory;
						while (true) {
							if (!outputDirectoryOwners.ContainsKey (ancestorDirectory))
								outputDirectoryOwners.Add (ancestorDirectory, item.Source);
							if (string.Equals (ancestorDirectory, intermediate, StringComparison.OrdinalIgnoreCase))
								break;
							ancestorDirectory = Path.GetDirectoryName (ancestorDirectory)!;
						}
						filesToPublish.Add ((temporaryFile, item.Source, item.Output, outputFile, isSymlink, isDirectory));
					}
				}

				if (Log.HasLoggedErrors)
					return false;

				foreach (var group in stagedWork.GroupBy (item => item.Output, StringComparer.OrdinalIgnoreCase)) {
					try {
						foreach (var file in filesToPublish.Where (file => string.Equals (file.OutputDirectory, group.Key, StringComparison.OrdinalIgnoreCase))) {
							if (cancellationToken.IsCancellationRequested)
								throw new OperationCanceledException (cancellationToken);

							EnsurePublishDirectory (file.OutputDirectory, Path.GetDirectoryName (file.OutputFile)!);
							PublishAsset (file.Source, file.OutputFile, file.IsSymlink, file.IsDirectory);
							if (cancellationToken.IsCancellationRequested)
								throw new OperationCanceledException (cancellationToken);
						}
					} catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) {
						InvalidateTriggerOutputs (group);
						return false;
					} catch {
						InvalidateTriggerOutputs (group);
						throw;
					}
				}
			} finally {
				foreach (var stagingRoot in stagingRoots) {
					if (Directory.Exists (stagingRoot))
						Directory.Delete (stagingRoot, recursive: true);
				}
			}

			BundleResources = bundleResources.Where (resource => {
				var fileName = Path.GetFileName (resource.ItemSpec);
				return (!fileName.StartsWith (".", StringComparison.Ordinal) && !string.Equals (fileName, "Settings.json", StringComparison.OrdinalIgnoreCase)) || ExistsOrIsSymlink (intermediate, resource.ItemSpec);
			}).ToArray ();
			return !cancellationToken.IsCancellationRequested && !Log.HasLoggedErrors;
		}

		void EnsurePublishDirectory (string root, string directory)
		{
			var fullRoot = Path.GetFullPath (root);
			var fullDirectory = Path.GetFullPath (directory);
			if (!IsLexicallyContainedOrEqual (fullRoot, fullDirectory))
				throw new IOException (string.Format (MSBStrings.E7197, fullDirectory, fullDirectory, fullRoot));

			var current = fullRoot;
			EnsureDirectory (current);
			var relativeDirectory = PathUtils.AbsoluteToRelative (fullRoot, fullDirectory);
			foreach (var component in relativeDirectory.Split (Path.DirectorySeparatorChar)) {
				if (string.IsNullOrEmpty (component) || component == ".")
					continue;
				current = Path.Combine (current, component);
				EnsureDirectory (current);
			}
		}

		static void EnsureDirectory (string path)
		{
			if (PathUtils.TryIsSymlink (path, out var isSymlink) && isSymlink) {
				PathUtils.FileDelete (path);
				if (PathUtils.TryIsSymlink (path, out isSymlink) && isSymlink)
					throw new IOException (string.Format (MSBStrings.E7207, path));
			}

			if (File.Exists (path))
				File.Delete (path);

			Directory.CreateDirectory (path);
		}

		void InvalidateTriggerOutputs (IEnumerable<(string Source, string Output, string TemporaryOutput, string TriggerOutput)> work)
		{
			foreach (var item in work.Where (item => !string.IsNullOrEmpty (item.TriggerOutput))) {
				try {
					var directory = item.Output;
					if (PathUtils.TryIsSymlink (directory, out var isSymlink) && isSymlink) {
						PathUtils.FileDelete (directory);
						if (PathUtils.TryIsSymlink (directory, out isSymlink) && isSymlink)
							Log.LogError (MSBStrings.E7207, directory);
						continue;
					}

					var relativeDirectory = PathUtils.AbsoluteToRelative (directory, Path.GetDirectoryName (item.TriggerOutput)!);
					var containsSymlink = false;
					foreach (var component in relativeDirectory.Split (Path.DirectorySeparatorChar)) {
						if (string.IsNullOrEmpty (component) || component == ".")
							continue;
						directory = Path.Combine (directory, component);
						if (PathUtils.TryIsSymlink (directory, out isSymlink) && isSymlink) {
							PathUtils.FileDelete (directory);
							if (PathUtils.TryIsSymlink (directory, out isSymlink) && isSymlink)
								Log.LogError (MSBStrings.E7207, directory);
							containsSymlink = true;
							break;
						}
					}

					if (containsSymlink)
						continue;

					if (PathUtils.TryIsSymlink (item.TriggerOutput, out isSymlink) && isSymlink) {
						PathUtils.FileDelete (item.TriggerOutput);
						if (PathUtils.TryIsSymlink (item.TriggerOutput, out isSymlink) && isSymlink)
							Log.LogError (MSBStrings.E7207, item.TriggerOutput);
					} else if (File.Exists (item.TriggerOutput)) {
						File.Delete (item.TriggerOutput);
					}
				} catch (IOException e) {
					Log.LogError (MSBStrings.E7208, item.TriggerOutput, e.Message);
				} catch (UnauthorizedAccessException e) {
					Log.LogError (MSBStrings.E7208, item.TriggerOutput, e.Message);
				}
			}
		}

		static bool IsLexicallyContainedOrEqual (string root, string target)
		{
			var fullRoot = Path.GetFullPath (root).TrimEnd (Path.DirectorySeparatorChar);
			var fullTarget = Path.GetFullPath (target).TrimEnd (Path.DirectorySeparatorChar);
			return string.Equals (fullRoot, fullTarget, StringComparison.OrdinalIgnoreCase) || fullTarget.StartsWith (fullRoot + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
		}

		static bool ExistsOrIsSymlink (string root, string path)
		{
			var fullRoot = Path.GetFullPath (root);
			var fullPath = Path.GetFullPath (path);
			if (!IsLexicallyContainedOrEqual (fullRoot, fullPath))
				return false;

			var current = fullRoot;
			if (PathUtils.TryIsSymlink (current, out var isSymlink) && isSymlink)
				return true;

			var relativePath = PathUtils.AbsoluteToRelative (fullRoot, fullPath);
			foreach (var component in relativePath.Split (Path.DirectorySeparatorChar)) {
				if (string.IsNullOrEmpty (component) || component == ".")
					continue;
				current = Path.Combine (current, component);
				if (PathUtils.TryIsSymlink (current, out isSymlink) && isSymlink)
					return true;
			}

			return File.Exists (fullPath) || Directory.Exists (fullPath);
		}

		static IEnumerable<(string Path, bool IsSymlink, bool IsDirectory)> EnumerateSceneKitAssets (string root)
		{
			var directories = new Stack<string> ();
			directories.Push (root);
			while (directories.Count > 0) {
				var directory = directories.Pop ();
				foreach (var entry in Directory.EnumerateFileSystemEntries (directory)) {
					var isSymlink = PathUtils.IsSymlink (entry);
					var isDirectory = Directory.Exists (entry);
					if (isDirectory && !isSymlink)
						directories.Push (entry);
					else
						yield return (entry, isSymlink, isDirectory);
				}
			}
		}

		protected virtual void PublishAsset (string source, string outputFile, bool isSymlink, bool isDirectory)
		{
			Directory.CreateDirectory (Path.GetDirectoryName (outputFile)!);
			var temporaryFileCopy = Path.Combine (Path.GetDirectoryName (outputFile)!, Guid.NewGuid ().ToString ("N") + ".tmp");
			try {
				if (isSymlink)
					PathUtils.CreateSymlink (temporaryFileCopy, PathUtils.GetSymlinkTarget (source));
				else
					File.Copy (source, temporaryFileCopy);

				if (isSymlink) {
					if (Directory.Exists (outputFile) && !PathUtils.IsSymlink (outputFile))
						Directory.Delete (outputFile, recursive: true);
					else
						PathUtils.FileDelete (outputFile);
					if (isDirectory)
						Directory.Move (temporaryFileCopy, outputFile);
					else
						File.Move (temporaryFileCopy, outputFile);
				} else {
					if (!File.Exists (outputFile) && !Directory.Exists (outputFile))
						PathUtils.FileDelete (outputFile);
					else if (PathUtils.IsSymlink (outputFile))
						PathUtils.FileDelete (outputFile);
					else if (Directory.Exists (outputFile))
						Directory.Delete (outputFile, recursive: true);

					if (File.Exists (outputFile))
						File.Replace (temporaryFileCopy, outputFile, null);
					else
						File.Move (temporaryFileCopy, outputFile);
				}
			} finally {
				if (isSymlink)
					PathUtils.FileDelete (temporaryFileCopy);
				else if (File.Exists (temporaryFileCopy))
					File.Delete (temporaryFileCopy);
			}
		}

		public void Cancel ()
		{
			if (ShouldExecuteRemotely ()) {
				BuildConnection.CancelAsync (BuildEngine4).Wait ();
			} else {
				cancellationTokenSource.Cancel ();
			}
		}

		void FixUpRootedPaths (ITaskItem [] sceneKitAssets)
		{
			foreach (var item in sceneKitAssets) {
				item.ItemSpec = item.ItemSpec.Replace (":", "");
			}
		}
	}
}
