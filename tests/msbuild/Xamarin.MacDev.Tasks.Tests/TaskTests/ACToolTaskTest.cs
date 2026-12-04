using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

using Microsoft.Build.Construction;
using Microsoft.Build.Evaluation;
using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

using NUnit.Framework;

using Xamarin.MacDev;
using Xamarin.MacDev.Tasks;
using Xamarin.Tests;
using Xamarin.Utils;

namespace Xamarin.MacDev.Tasks {
	[TestFixture]
	public class ACToolTaskTests : TestBase {
		class TestACTool : ACTool {
			public bool InvokeAppendAdditionalArguments (List<string> arguments)
			{
				return base.AppendAdditionalArguments (arguments);
			}
		}

		[Test]
		public void AdditionalArguments ()
		{
			var task = CreateTask<TestACTool> ();
			var arguments = new List<string> ();

			task.AdditionalArguments = "--foo \"quoted value\"";

			Assert.That (task.InvokeAppendAdditionalArguments (arguments), Is.True, "Append arguments");
			Assert.That (arguments, Is.EqualTo (new [] { "--foo", "quoted value" }), "Arguments");
		}

		[TestCase ("XSAppIconAssets", "Resources/Images.xcassets/Missing.appiconset", false)]
		[TestCase ("XSLaunchImageAssets", "Resources/Images.xcassets/Missing.launchimage", false)]
		[TestCase ("XSAppIconAssets", "Missing.xcassets/Icon.appiconset", false)]
		[TestCase ("XSLaunchImageAssets", "Missing.xcassets/Launch.launchimage", false)]
		[TestCase ("XSAppIconAssets", "Resources/Images.xcassets/Missing.appiconset", true)]
		[TestCase ("XSLaunchImageAssets", "Resources/Images.xcassets/Missing.launchimage", true)]
		public void MissingAssetDirectory (string key, string value, bool includeAssets)
		{
			var projectDir = Cache.CreateTemporaryDirectory ();
			var imageAssets = new List<string> ();
			if (includeAssets) {
				var directory = Path.Combine (projectDir, "Resources/Images.xcassets/Existing.imageset");
				Directory.CreateDirectory (directory);
				var file = Path.Combine (directory, "image.png");
				File.WriteAllBytes (file, []);
				imageAssets.Add (file + "|Resources/Images.xcassets/Existing.imageset/image.png");
			}
			var task = CreateValidationTask (projectDir, imageAssets.ToArray ());
			if (key == "XSAppIconAssets")
				task.XSAppIconAssets = value;
			else
				task.XSLaunchImageAssets = value;

			ExecuteTask (task);

			Assert.That (Engine.Logger.WarningsEvents.Select (v => v.Message), Is.EqualTo (new [] {
				$"The '{key}' value '{value}' in Info.plist refers to a directory that does not exist.",
			}), "Warnings");
			Assert.That (Engine.Logger.WarningsEvents.Single ().Code, Is.EqualTo ("MT7239"), "Warning code");
		}

		[TestCase (false, false)]
		[TestCase (false, true)]
		[TestCase (true, true)]
		public void ExistingAssetDirectories (bool linked, bool includeAssets)
		{
			var projectDir = Cache.CreateTemporaryDirectory ();
			var assetRoot = linked ? Cache.CreateTemporaryDirectory () : projectDir;
			var icon = "Resources/Images.xcassets/Icon.appiconset";
			var launch = "Resources/Images.xcassets/Launch.launchimage";
			var imageAssets = new List<string> ();
			foreach (var directory in new [] { icon, launch }) {
				var fullPath = Path.Combine (assetRoot, directory);
				Directory.CreateDirectory (fullPath);
				var file = Path.Combine (fullPath, "image.png");
				File.WriteAllBytes (file, []);
				if (includeAssets)
					imageAssets.Add (file + "|" + directory + "/image.png");
			}
			var task = CreateValidationTask (projectDir, imageAssets.ToArray ());
			task.XSAppIconAssets = icon;
			task.XSLaunchImageAssets = launch;

			ExecuteTask (task);

			Assert.That (Engine.Logger.WarningsEvents, Is.Empty, "Warnings");
		}

		[TestCase ("XSAppIconAssets")]
		[TestCase ("XSLaunchImageAssets")]
		public void MissingAssetDirectoryWithUnpackedAssets (string key)
		{
			var projectDir = Cache.CreateTemporaryDirectory ();
			var task = CreateValidationTask (projectDir);
			var file = Path.Combine (projectDir, "library.png");
			File.WriteAllBytes (file, []);
			var asset = new TaskItem (file);
			asset.SetMetadata ("LogicalName", "Library.xcassets/Image.imageset/image.png");
			asset.SetMetadata ("BundledInAssembly", "Library");
			task.ImageAssets = new [] { asset };
			if (key == "XSAppIconAssets")
				task.XSAppIconAssets = "Missing.xcassets/Icon.appiconset";
			else
				task.XSLaunchImageAssets = "Missing.xcassets/Launch.launchimage";

			ExecuteTask (task);

			Assert.That (Engine.Logger.WarningsEvents.Select (v => v.Code), Is.EqualTo (new [] { "MT7239" }), "Missing-directory warning");
		}

		[Test]
		public void EmptyAssetDirectories ()
		{
			var task = CreateValidationTask (Cache.CreateTemporaryDirectory ());

			ExecuteTask (task);

			Assert.That (Engine.Logger.WarningsEvents, Is.Empty, "Warnings");
		}

		[TestCase (true, true)]
		[TestCase (true, false)]
		[TestCase (false, true)]
		public void ClientAssetDirectories (bool iconExists, bool launchExists)
		{
			var projectDir = Cache.CreateTemporaryDirectory ();
			var file = Path.Combine (projectDir, "other.png");
			File.WriteAllBytes (file, []);
			var client = CreateValidationTask (projectDir, file + "|Other.xcassets/Image.imageset/image.png");
			client.XSAppIconAssets = "Resources/Images.xcassets/Icon.appiconset";
			client.XSLaunchImageAssets = "Resources/Images.xcassets/Launch.launchimage";
			if (iconExists)
				Directory.CreateDirectory (Path.Combine (projectDir, client.XSAppIconAssets));
			if (launchExists)
				Directory.CreateDirectory (Path.Combine (projectDir, client.XSLaunchImageAssets));
			var imageAssets = client.ImageAssets;

			ExecuteTask (client);

			if (iconExists && launchExists)
				Assert.That (client.ImageAssets, Is.SameAs (imageAssets), "Confirmed paths skip asset filtering");

			// Transfer the remaining inputs to a server with no copied directories.
			var server = CreateValidationTask (Cache.CreateTemporaryDirectory ());
			server.XSAppIconAssets = client.XSAppIconAssets;
			server.XSLaunchImageAssets = client.XSLaunchImageAssets;
			ExecuteTask (server);

			var missing = (iconExists ? 0 : 1) + (launchExists ? 0 : 1);
			Assert.That (Engine.Logger.WarningsEvents, Has.Count.EqualTo (2 * missing), "Only missing directories warn on either machine");
			Assert.That (client.XSAppIconAssets, Is.EqualTo (iconExists ? "" : "Resources/Images.xcassets/Icon.appiconset"), "Icon input");
			Assert.That (client.XSLaunchImageAssets, Is.EqualTo (launchExists ? "" : "Resources/Images.xcassets/Launch.launchimage"), "Launch image input");
		}

		ACTool CreateValidationTask (string projectDir, params string [] imageAssets)
		{
			var task = CreateTask<ACTool> ();
			task.ValidateOnly = true;
			task.ProjectDir = projectDir;
			task.ImageAssets = imageAssets.Select (v => {
				var parts = v.Split ('|');
				var item = new TaskItem (parts [0]);
				item.SetMetadata ("Link", parts [1]);
				return item;
			}).ToArray ();
			return task;
		}

		class AssetBuildLogger : Microsoft.Build.Utilities.Logger {
			public List<BuildWarningEventArgs> Warnings { get; } = [];
			public IEnumerable<BuildWarningEventArgs> AssetWarnings => Warnings.Where (v => v.Code == "MT7239");
			public List<BuildErrorEventArgs> Errors { get; } = [];
			public int CompileCount { get; private set; }

			public override void Initialize (IEventSource eventSource)
			{
				eventSource.WarningRaised += (sender, e) => Warnings.Add (e);
				eventSource.ErrorRaised += (sender, e) => Errors.Add (e);
				eventSource.TaskStarted += (sender, e) => {
					if (e.TaskName == "ACTool" && e.BuildEventContext?.TargetId != validationTargetId)
						CompileCount++;
				};
				eventSource.TargetStarted += (sender, e) => {
					if (e.TargetName == "_ValidateAssetCatalogPaths")
						validationTargetId = e.BuildEventContext?.TargetId ?? -1;
				};
			}

			int validationTargetId = -1;
		}

		ProjectRootElement CreateAssetProject (string projectDir)
		{
			var root = ProjectRootElement.Create ();
			root.FullPath = Path.Combine (projectDir, "AssetValidation.proj");
			var intermediate = Path.Combine (projectDir, "obj") + Path.DirectorySeparatorChar;
			var properties = root.AddPropertyGroup ();
			foreach (var pair in new Dictionary<string, string> {
				{ "_TaskAssemblyName", typeof (ACTool).Assembly.Location },
				{ "IsMacEnabled", "true" },
				{ "_MinimumOSVersion", "15.0" },
				{ "_ResourcePrefix", "Resources" },
				{ "_SdkPlatform", "iPhoneOS" },
				{ "_SdkVersion", "27.0" },
				{ "_ComputedTargetFrameworkMoniker", TargetFramework.DotNet_iOS_String },
				{ "OptimizePNGs", "false" },
				{ "DeviceSpecificOutputPath", Path.Combine (projectDir, "bin") },
				{ "DeviceSpecificIntermediateOutputPath", intermediate },
				{ "_ACTool_PartialAppManifestCache", Path.Combine (intermediate, "actool", "manifest.items") },
				{ "_ACTool_BundleResourceCache", Path.Combine (intermediate, "actool", "resources.items") },
				{ "_ACToolExtraArgsInput", Path.Combine (intermediate, "actool-extra-args.txt") },
				{ "_ProcessedImageAssetsPath", Path.Combine (projectDir, "processed.items") },
				{ "_TemporaryAppManifest", Path.Combine (projectDir, "Info.plist") },
				{ "_XSAppIconAssets", "Resources/Images.xcassets/Icon.appiconset" },
				{ "_XSLaunchImageAssets", "Resources/Images.xcassets/Launch.launchimage" },
			})
				properties.AddProperty (pair.Key, pair.Value);
			File.WriteAllText (Path.Combine (projectDir, "Info.plist"), "");
			root.AddItem ("ImageAsset", Path.Combine (projectDir, "Resources", "**", "*.png"));
			root.AddImport (Path.Combine (Configuration.RootPath, "msbuild", "Xamarin.Shared", "Xamarin.Shared.targets"));
			foreach (var target in new [] { "_DetectAppManifest", "_DetectSdkLocations", "_ComputeTargetArchitectures", "_ReadAppManifest", "_DetectSigningIdentity", "_ComputeTargetFrameworkMoniker" })
				root.AddTarget (target);
			return root;
		}

		AssetBuildLogger BuildAssets (string projectPath)
		{
			using var collection = new ProjectCollection ();
			var project = new Project (projectPath, null, null, collection);
			var logger = new AssetBuildLogger ();
			Assert.That (project.Build ("_CompileImageAssets", new [] { logger }), Is.True, string.Join ("\n", logger.Errors.Select (v => v.Message)));
			foreach (var warning in logger.Warnings)
				TestContext.Out.WriteLine ($"{warning.Code}: {warning.Message}");
			return logger;
		}

		void CreateAssetFiles (string projectDir)
		{
			foreach (var path in new [] { "Icon.appiconset", "Launch.launchimage" }) {
				var directory = Path.Combine (projectDir, "Resources", "Images.xcassets", path);
				Directory.CreateDirectory (directory);
				File.WriteAllBytes (Path.Combine (directory, "image.png"), []);
			}
		}

		[TestCase (false)]
		[TestCase (true)]
		public void DeletedAssetDirectoriesOnIncrementalBuild (bool keepOtherCatalog)
		{
			var projectDir = Cache.CreateTemporaryDirectory ();
			CreateAssetFiles (projectDir);
			if (keepOtherCatalog) {
				var otherCatalog = Path.Combine (projectDir, "Resources", "Other.xcassets");
				Directory.CreateDirectory (otherCatalog);
				File.WriteAllBytes (Path.Combine (otherCatalog, "image.png"), []);
			}
			var root = CreateAssetProject (projectDir);
			root.Save ();

			var first = BuildAssets (root.FullPath);
			Assert.That (first.AssetWarnings, Is.Empty, "Initial build");
			Assert.That (first.CompileCount, Is.EqualTo (1), "Initial asset compilation");

			var cached = BuildAssets (root.FullPath);
			Assert.That (cached.AssetWarnings, Is.Empty, "Cached build");
			Assert.That (cached.CompileCount, Is.Zero, "Compilation is cached");

			Directory.Delete (Path.Combine (projectDir, "Resources", "Images.xcassets"), true);

			var deleted = BuildAssets (root.FullPath);
			Assert.That (deleted.CompileCount, Is.Zero, "Compilation remains cached");
			var warnings = deleted.AssetWarnings.ToArray ();
			Assert.That (warnings, Has.Length.EqualTo (2), "Deleted directories");
			Assert.That (warnings [0].Message, Does.Contain ("XSAppIconAssets"), "Icon warning");
			Assert.That (warnings [1].Message, Does.Contain ("XSLaunchImageAssets"), "Launch image warning");
		}

		[Test]
		public void ProcessedLinkedAssetsWithRidSpecificCatalog ()
		{
			var projectDir = Cache.CreateTemporaryDirectory ();
			var sharedDir = Cache.CreateTemporaryDirectory ();
			CreateAssetFiles (sharedDir);
			var root = CreateAssetProject (projectDir);
			root.AddPropertyGroup ().AddProperty ("_SaveProcessedItems", "true");
			foreach (var file in Directory.GetFiles (sharedDir, "*.png", SearchOption.AllDirectories))
				root.AddItem ("ImageAsset", file).AddMetadata ("Link", file.Substring (sharedDir.Length + 1));
			root.Save ();

			var outer = BuildAssets (root.FullPath);
			Assert.That (outer.AssetWarnings, Is.Empty, "Outer build");
			Assert.That (outer.CompileCount, Is.EqualTo (1), "Shared catalogs are processed");

			var ridCatalog = Path.Combine (projectDir, "Resources", "RidSpecific.xcassets");
			Directory.CreateDirectory (ridCatalog);
			File.WriteAllBytes (Path.Combine (ridCatalog, "image.png"), []);
			root.AddPropertyGroup ().AddProperty ("_SaveProcessedItems", "false");
			root.Save ();

			var inner = BuildAssets (root.FullPath);
			Assert.That (inner.CompileCount, Is.EqualTo (1), "RID-specific catalog is processed");
			Assert.That (inner.AssetWarnings, Is.Empty, "Processed linked assets remain valid");
		}

		[Test]
		public void InvalidAdditionalArguments ()
		{
			var task = CreateTask<TestACTool> ();
			var arguments = new List<string> ();

			task.AdditionalArguments = "\"";
			task.AdditionalArgumentsPropertyName = "ACToolExtraArgs";

			Assert.That (task.InvokeAppendAdditionalArguments (arguments), Is.False, "Append arguments");
			Assert.That (task.Log.HasLoggedErrors, Is.True, "Logged error");
			Assert.That (Engine.Logger.ErrorEvents.Single ().Message, Does.Contain ("ACToolExtraArgs"), "Error message");
			Assert.That (arguments, Is.Empty, "Arguments");
		}

		ACTool CreateACToolTask (ApplePlatform platform, string projectDir, out string intermediateOutputPath, params string [] imageAssets)
		{
			Configuration.IgnoreIfIgnoredPlatform (platform);

			intermediateOutputPath = Cache.CreateTemporaryDirectory ();

			var task = CreateTask<ACTool> ();

			var version = AppleSdkVersion.UseDefault.ToString ();
			string sdkPlatform;
			var uiDeviceFamily = "";

			switch (platform) {
			case ApplePlatform.TVOS:
				sdkPlatform = "AppleTVOS";
				uiDeviceFamily = "TV";
				break;
			case ApplePlatform.iOS:
				sdkPlatform = "iPhoneOS";
				uiDeviceFamily = "IPhone, IPad";
				break;
			case ApplePlatform.MacOSX:
				sdkPlatform = "MacOSX";
				break;
			case ApplePlatform.MacCatalyst:
				sdkPlatform = "MacCatalyst";
				break;
			default:
				throw new NotImplementedException (platform.ToString ());
			}

			task.ImageAssets = imageAssets
				.Select (v => {
					var spl = v.Split ('|');
					var rv = new TaskItem (spl [0]);
					rv.SetMetadata ("Link", spl [1]);
					return rv;
				})
				.Cast<ITaskItem> ()
				.ToArray ();
			task.IntermediateOutputPath = intermediateOutputPath;
			task.MinimumOSVersion = Xamarin.SdkVersions.GetMinVersion (platform).ToString ();
			task.OutputPath = Path.Combine (intermediateOutputPath, "OutputPath");
			task.ProjectDir = projectDir;
			task.SdkDevPath = Configuration.XcodeLocation;
			task.SdkPlatform = sdkPlatform;
			task.SdkVersion = version.ToString ();
			task.TargetFrameworkMoniker = TargetFramework.GetTargetFramework (platform).ToString ();
			task.UIDeviceFamily = uiDeviceFamily;
			return task;
		}

		ACTool CreateACToolTaskWithResources (ApplePlatform platform)
		{
			var projectDir = Path.Combine (Configuration.SourceRoot, "tests", "dotnet", "AppWithXCAssets", platform.AsString ());
			var files = Directory.GetFiles (Path.Combine (projectDir, "Resources", "Images.xcassets"), "*", SearchOption.AllDirectories);
			var imageAssets = files.Select (v => v + "|" + v.Substring (projectDir.Length + 1)).ToArray ();
			return CreateACToolTask (
				platform,
				projectDir,
				out var _,
				imageAssets
			);
		}

		[Test]
		[TestCase (ApplePlatform.iOS)]
		[TestCase (ApplePlatform.TVOS)]
		[TestCase (ApplePlatform.MacCatalyst)]
		[TestCase (ApplePlatform.MacOSX)]
		public void DefaultAppIcons (ApplePlatform platform)
		{
			var actool = CreateACToolTaskWithResources (platform);
			ExecuteTask (actool);

			Assert.That (actool.PartialAppManifest, Is.Not.Null, "PartialAppManifest");
			var appIconsManifestPath = actool.PartialAppManifest?.ItemSpec ?? "";
			var appIconsManifest = PDictionary.OpenFile (appIconsManifestPath);
			Assert.That (appIconsManifest.Count, Is.EqualTo (0), $"Partial plist contents: {actool.PartialAppManifest?.ItemSpec}");
			var expectedXml =
				"""
				<?xml version="1.0" encoding="UTF-8"?>
				<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
				<plist version="1.0">
				<dict>
				</dict>
				</plist>
				""";
			PListAsserts.AreStringsEqual (expectedXml, File.ReadAllText (appIconsManifestPath), "Partial plist contents");
		}

		[Test]
		[TestCase (ApplePlatform.iOS)]
		[TestCase (ApplePlatform.TVOS)]
		[TestCase (ApplePlatform.MacCatalyst)]
		[TestCase (ApplePlatform.MacOSX)]
		public void AllAppIcons (ApplePlatform platform)
		{
			var actool = CreateACToolTaskWithResources (platform);
			actool.IncludeAllAppIcons = true;

			ExecuteTask (actool);

			Assert.That (actool.PartialAppManifest, Is.Not.Null, "PartialAppManifest");

			var appIconsManifestPath = actool.PartialAppManifest?.ItemSpec ?? "";
			string expectedXml;
			if (platform == ApplePlatform.TVOS) {
				expectedXml =
					"""
					<?xml version="1.0" encoding="UTF-8"?>
					<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
					<plist version="1.0">
					<dict>
						<key>CFBundleIcons</key>
						<dict>
							<key>CFBundleAlternateIcons</key>
							<dict>
								<key>AlternateAppIcons</key>
								<dict>
									<key>CFBundleIconName</key>
									<string>AlternateAppIcons</string>
								</dict>
							</dict>
						</dict>
					</dict>
					</plist>
					""";
			} else {
				expectedXml = "";
			}
			PListAsserts.AreStringsEqual (expectedXml, File.ReadAllText (appIconsManifestPath), "Partial plist contents");
		}

		[Test]
		[TestCase (ApplePlatform.iOS)]
		[TestCase (ApplePlatform.TVOS)]
		[TestCase (ApplePlatform.MacCatalyst)]
		[TestCase (ApplePlatform.MacOSX)]
		public void AllAppIconsWithAppIcon (ApplePlatform platform)
		{
			var actool = CreateACToolTaskWithResources (platform);
			actool.IncludeAllAppIcons = true;
			if (platform == ApplePlatform.TVOS) {
				actool.AppIcon = "AlternateBrandAssets";
			} else {
				actool.AppIcon = "AlternateAppIcons";
			}

			ExecuteTask (actool);

			Assert.That (actool.PartialAppManifest, Is.Not.Null, "PartialAppManifest");

			var appIconsManifestPath = actool.PartialAppManifest?.ItemSpec!;
			string expectedXml;
			if (platform == ApplePlatform.MacOSX || platform == ApplePlatform.MacCatalyst) {
				expectedXml =
					"""
					<?xml version="1.0" encoding="UTF-8"?>
					<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
					<plist version="1.0">
					<dict>
						<key>CFBundleIconFile</key>
						<string>AlternateAppIcons</string>
						<key>CFBundleIconName</key>
						<string>AlternateAppIcons</string>
					</dict>
					</plist>
					""";
			} else if (platform == ApplePlatform.TVOS) {
				expectedXml =
					"""
					<?xml version="1.0" encoding="UTF-8"?>
					<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
					<plist version="1.0">
					<dict>
						<key>CFBundleIcons</key>
						<dict>
							<key>CFBundleAlternateIcons</key>
							<dict>
								<key>AlternateAppIcons</key>
								<dict>
									<key>CFBundleIconName</key>
									<string>AlternateAppIcons</string>
								</dict>
							</dict>
							<key>CFBundlePrimaryIcon</key>
							<string>AppIcon</string>
						</dict>
						<key>TVTopShelfImage</key>
						<dict>
							<key>TVTopShelfPrimaryImage</key>
							<string>TopShelfImage</string>
							<key>TVTopShelfPrimaryImageWide</key>
							<string>TopShelfImageWide</string>
						</dict>
					</dict>
					</plist>
					""";
			} else {
				expectedXml =
					"""
					<?xml version="1.0" encoding="UTF-8"?>
					<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
					<plist version="1.0">
					<dict>
						<key>CFBundleIcons</key>
						<dict>
							<key>CFBundleAlternateIcons</key>
							<dict>
								<key>AppIcons</key>
								<dict>
									<key>CFBundleIconName</key>
									<string>AppIcons</string>
								</dict>
							</dict>
							<key>CFBundlePrimaryIcon</key>
							<dict>
								<key>CFBundleIconFiles</key>
								<array>
									<string>AlternateAppIcons60x60</string>
								</array>
								<key>CFBundleIconName</key>
								<string>AlternateAppIcons</string>
							</dict>
						</dict>
						<key>CFBundleIcons~ipad</key>
						<dict>
							<key>CFBundleAlternateIcons</key>
							<dict>
								<key>AppIcons</key>
								<dict>
									<key>CFBundleIconName</key>
									<string>AppIcons</string>
								</dict>
							</dict>
							<key>CFBundlePrimaryIcon</key>
							<dict>
								<key>CFBundleIconFiles</key>
								<array>
									<string>AlternateAppIcons60x60</string>
									<string>AlternateAppIcons76x76</string>
								</array>
								<key>CFBundleIconName</key>
								<string>AlternateAppIcons</string>
							</dict>
						</dict>
					</dict>
					</plist>
					""";
			}
			PListAsserts.AreStringsEqual (expectedXml, File.ReadAllText (appIconsManifestPath), "Partial plist contents");
		}

		[Test]
		[TestCase (ApplePlatform.iOS)]
		[TestCase (ApplePlatform.TVOS)]
		[TestCase (ApplePlatform.MacCatalyst)]
		[TestCase (ApplePlatform.MacOSX)]
		public void AppIcon (ApplePlatform platform)
		{
			var actool = CreateACToolTaskWithResources (platform);
			actool.AppIcon = "AppIcons";

			ExecuteTask (actool);

			Assert.That (actool.PartialAppManifest, Is.Not.Null, "PartialAppManifest");

			var appIconsManifestPath = actool.PartialAppManifest?.ItemSpec ?? "";
			string expectedXml;
			if (platform == ApplePlatform.MacOSX || platform == ApplePlatform.MacCatalyst) {
				expectedXml =
					"""
					<?xml version="1.0" encoding="UTF-8"?>
					<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
					<plist version="1.0">
					<dict>
						<key>CFBundleIconFile</key>
						<string>AppIcons</string>
						<key>CFBundleIconName</key>
						<string>AppIcons</string>
					</dict>
					</plist>
					""";
			} else if (platform == ApplePlatform.TVOS) {
				expectedXml =
					"""
					<?xml version="1.0" encoding="UTF-8"?>
					<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
					<plist version="1.0">
					<dict>
						<key>CFBundleIcons</key>
						<dict>
							<key>CFBundlePrimaryIcon</key>
							<string>AppIcons</string>
						</dict>
						<key>TVTopShelfImage</key>
						<dict>
							<key>TVTopShelfPrimaryImage</key>
							<string>TopShelfImage</string>
							<key>TVTopShelfPrimaryImageWide</key>
							<string>TopShelfImageWide</string>
						</dict>
					</dict>
					</plist>
					""";
			} else {
				expectedXml =
					"""
					<?xml version="1.0" encoding="UTF-8"?>
					<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
					<plist version="1.0">
					<dict>
						<key>CFBundleIcons</key>
						<dict>
							<key>CFBundlePrimaryIcon</key>
							<dict>
								<key>CFBundleIconFiles</key>
								<array>
									<string>AppIcons60x60</string>
								</array>
								<key>CFBundleIconName</key>
								<string>AppIcons</string>
							</dict>
						</dict>
						<key>CFBundleIcons~ipad</key>
						<dict>
							<key>CFBundlePrimaryIcon</key>
							<dict>
								<key>CFBundleIconFiles</key>
								<array>
									<string>AppIcons60x60</string>
									<string>AppIcons76x76</string>
								</array>
								<key>CFBundleIconName</key>
								<string>AppIcons</string>
							</dict>
						</dict>
					</dict>
					</plist>
					""";
			}
			PListAsserts.AreStringsEqual (expectedXml, File.ReadAllText (appIconsManifestPath), "Partial plist contents");
		}

		[Test]
		[TestCase (ApplePlatform.iOS)]
		[TestCase (ApplePlatform.TVOS)]
		[TestCase (ApplePlatform.MacCatalyst)]
		[TestCase (ApplePlatform.MacOSX)]
		public void AppIconAndAlternateIcons (ApplePlatform platform)
		{
			var actool = CreateACToolTaskWithResources (platform);
			if (platform == ApplePlatform.TVOS) {
				actool.AppIcon = "AppIcons";
				actool.AlternateAppIcons = new ITaskItem [] { new TaskItem ("AlternateAppIcons") };
			} else {
				actool.AppIcon = "AppIcons";
				actool.AlternateAppIcons = new ITaskItem [] { new TaskItem ("AlternateAppIcons") };
			}

			ExecuteTask (actool);

			Assert.That (actool.PartialAppManifest, Is.Not.Null, "PartialAppManifest");

			var appIconsManifestPath = actool.PartialAppManifest?.ItemSpec ?? "";
			string expectedXml;
			if (platform == ApplePlatform.MacOSX || platform == ApplePlatform.MacCatalyst) {
				expectedXml =
					"""
					<?xml version="1.0" encoding="UTF-8"?>
					<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
					<plist version="1.0">
					<dict>
						<key>CFBundleIconFile</key>
						<string>AppIcons</string>
						<key>CFBundleIconName</key>
						<string>AppIcons</string>
					</dict>
					</plist>
					""";
			} else if (platform == ApplePlatform.TVOS) {
				expectedXml =
					"""
					<?xml version="1.0" encoding="UTF-8"?>
					<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
					<plist version="1.0">
					<dict>
						<key>CFBundleIcons</key>
						<dict>
							<key>CFBundleAlternateIcons</key>
							<dict>
								<key>AlternateAppIcons</key>
								<dict>
									<key>CFBundleIconName</key>
									<string>AlternateAppIcons</string>
								</dict>
							</dict>
							<key>CFBundlePrimaryIcon</key>
							<string>AppIcons</string>
						</dict>
						<key>TVTopShelfImage</key>
						<dict>
							<key>TVTopShelfPrimaryImage</key>
							<string>TopShelfImage</string>
							<key>TVTopShelfPrimaryImageWide</key>
							<string>TopShelfImageWide</string>
						</dict>
					</dict>
					</plist>
					""";
			} else {
				expectedXml =
					"""
					<?xml version="1.0" encoding="UTF-8"?>
					<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
					<plist version="1.0">
					<dict>
						<key>CFBundleIcons</key>
						<dict>
							<key>CFBundleAlternateIcons</key>
							<dict>
								<key>AlternateAppIcons</key>
								<dict>
									<key>CFBundleIconName</key>
									<string>AlternateAppIcons</string>
								</dict>
							</dict>
							<key>CFBundlePrimaryIcon</key>
							<dict>
								<key>CFBundleIconFiles</key>
								<array>
									<string>AppIcons60x60</string>
								</array>
								<key>CFBundleIconName</key>
								<string>AppIcons</string>
							</dict>
						</dict>
						<key>CFBundleIcons~ipad</key>
						<dict>
							<key>CFBundleAlternateIcons</key>
							<dict>
								<key>AlternateAppIcons</key>
								<dict>
									<key>CFBundleIconName</key>
									<string>AlternateAppIcons</string>
								</dict>
							</dict>
							<key>CFBundlePrimaryIcon</key>
							<dict>
								<key>CFBundleIconFiles</key>
								<array>
									<string>AppIcons60x60</string>
									<string>AppIcons76x76</string>
								</array>
								<key>CFBundleIconName</key>
								<string>AppIcons</string>
							</dict>
						</dict>
					</dict>
					</plist>
					""";
			}
			PListAsserts.AreStringsEqual (expectedXml, File.ReadAllText (appIconsManifestPath), "Partial plist contents");
		}

		[Test]
		[TestCase (ApplePlatform.iOS)]
		[TestCase (ApplePlatform.TVOS)]
		[TestCase (ApplePlatform.MacCatalyst)]
		[TestCase (ApplePlatform.MacOSX)]
		public void AlternateIcons (ApplePlatform platform)
		{
			var actool = CreateACToolTaskWithResources (platform);
			actool.AlternateAppIcons = new ITaskItem [] { new TaskItem ("AlternateAppIcons") };

			ExecuteTask (actool);

			string expectedXml;
			switch (platform) {
			case ApplePlatform.TVOS:
				expectedXml = """
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0">
<dict>
	<key>CFBundleIcons</key>
	<dict>
		<key>CFBundleAlternateIcons</key>
		<dict>
			<key>AlternateAppIcons</key>
			<dict>
				<key>CFBundleIconName</key>
				<string>AlternateAppIcons</string>
			</dict>
		</dict>
	</dict>
</dict>
</plist>
""";
				break;
			case ApplePlatform.iOS:
			case ApplePlatform.MacOSX:
			case ApplePlatform.MacCatalyst:
				expectedXml = "";
				break;
			default:
				throw new NotImplementedException (platform.ToString ());
			}

			var appIconsManifestPath = actool.PartialAppManifest?.ItemSpec ?? "";
			PListAsserts.AreStringsEqual (expectedXml, File.ReadAllText (appIconsManifestPath), "Partial plist contents");
		}

		[Test]
		[TestCase (ApplePlatform.iOS)]
		[TestCase (ApplePlatform.TVOS)]
		[TestCase (ApplePlatform.MacCatalyst)]
		[TestCase (ApplePlatform.MacOSX)]
		public void InexistentAppIcon (ApplePlatform platform)
		{
			var actool = CreateACToolTaskWithResources (platform);
			actool.AppIcon = "InexistentAppIcons";

			ExecuteTask (actool, 1);
			string expectedErrorMessage;
			switch (platform) {
			case ApplePlatform.TVOS:
				expectedErrorMessage = "Can't find the AppIcon 'InexistentAppIcons' among the image resources. There are 2 app icons in the image resources: AlternateBrandAssets, AppIcons.";
				break;
			case ApplePlatform.iOS:
			case ApplePlatform.MacOSX:
			case ApplePlatform.MacCatalyst:
				expectedErrorMessage = "Can't find the AppIcon 'InexistentAppIcons' among the image resources. There are 2 app icons in the image resources: AlternateAppIcons, AppIcons.";
				break;
			default:
				throw new NotImplementedException (platform.ToString ());
			}
			Assert.That (Engine.Logger.ErrorEvents [0].Message, Is.EqualTo (expectedErrorMessage), "Error message");
		}

		[Test]
		[TestCase (ApplePlatform.iOS)]
		[TestCase (ApplePlatform.TVOS)]
		[TestCase (ApplePlatform.MacCatalyst)]
		[TestCase (ApplePlatform.MacOSX)]
		public void InexistentAlternateIcons (ApplePlatform platform)
		{
			var actool = CreateACToolTaskWithResources (platform);
			actool.AlternateAppIcons = new ITaskItem [] { new TaskItem ("InexistentAlternateAppIcons") };

			ExecuteTask (actool, 1);
			string expectedErrorMessage;
			switch (platform) {
			case ApplePlatform.TVOS:
				expectedErrorMessage = "Can't find the AlternateAppIcon 'InexistentAlternateAppIcons' among the image resources. There are 5 app icons in the image resources: AlternateAppIcons, AppIcon, AppIcon-AppStore, AppIcons, AppIcons-AppStore.";
				break;
			case ApplePlatform.iOS:
			case ApplePlatform.MacOSX:
			case ApplePlatform.MacCatalyst:
				expectedErrorMessage = "Can't find the AlternateAppIcon 'InexistentAlternateAppIcons' among the image resources. There are 2 app icons in the image resources: AlternateAppIcons, AppIcons.";
				break;
			default:
				throw new NotImplementedException (platform.ToString ());
			}
			Assert.That (Engine.Logger.ErrorEvents [0].Message, Is.EqualTo (expectedErrorMessage), "Error message");
		}

		[Test]
		[TestCase (ApplePlatform.iOS)]
		[TestCase (ApplePlatform.TVOS)]
		[TestCase (ApplePlatform.MacCatalyst)]
		[TestCase (ApplePlatform.MacOSX)]
		public void BothAlternateAndMainIcon (ApplePlatform platform)
		{
			var actool = CreateACToolTaskWithResources (platform);
			actool.AlternateAppIcons = new ITaskItem [] { new TaskItem ("AppIcons") };
			actool.AppIcon = "AppIcons";

			ExecuteTask (actool, 1);
			Assert.That (Engine.Logger.ErrorEvents [0].Message, Is.EqualTo ($"The image resource '{actool.AppIcon}' is specified as both 'AppIcon' and 'AlternateAppIcon'."), "Error message");
		}

		[Test]
		[TestCase (ApplePlatform.iOS)]
		[TestCase (ApplePlatform.TVOS)]
		[TestCase (ApplePlatform.MacCatalyst)]
		[TestCase (ApplePlatform.MacOSX)]
		public void XSAppIconAssetsAndAppIcon (ApplePlatform platform)
		{
			var actool = CreateACToolTaskWithResources (platform);
			actool.AppIcon = "AppIcons";
			actool.XSAppIconAssets = "Resources/Images.xcassets/AppIcons.appiconset";

			ExecuteTask (actool, 1);
			Assert.That (Engine.Logger.ErrorEvents [0].Message, Is.EqualTo ("Can't specify both 'XSAppIconAssets' in the Info.plist and 'AppIcon' in the project file. Please select one or the other."), "Error message");
		}

		[Test]
		[TestCase (ApplePlatform.iOS)]
		[TestCase (ApplePlatform.TVOS)]
		[TestCase (ApplePlatform.MacCatalyst)]
		[TestCase (ApplePlatform.MacOSX)]
		public void IconFileSupport (ApplePlatform platform)
		{
			// Test that .icon folders (Icon Composer format) are recognized as app icons
			var projectDir = Cache.CreateTemporaryDirectory ();
			var iconFolderPath = Path.Combine (projectDir, "Resources", "AppIcon.icon");
			var assetsPath = Path.Combine (iconFolderPath, "Assets");
			Directory.CreateDirectory (assetsPath);

			// Create a placeholder icon.json file (simplified structure for testing)
			var iconJsonPath = Path.Combine (iconFolderPath, "icon.json");
			File.WriteAllText (iconJsonPath, @"{""groups"":[{""layers"":[{""image-name"":""icon_512x512.png"",""name"":""icon""}]}]}");

			// Create a placeholder image file in the Assets folder
			var imagePath = Path.Combine (assetsPath, "icon_512x512.png");
			File.WriteAllText (imagePath, "placeholder image");

			var actool = CreateACToolTask (
				platform,
				projectDir,
				out var _,
				iconJsonPath + "|Resources/AppIcon.icon/icon.json",
				imagePath + "|Resources/AppIcon.icon/Assets/icon_512x512.png"
			);
			actool.AppIcon = "AppIcon";

			// actool may fail on the placeholder .icon content, but the validation phase should pass
			actool.Execute ();

			// Verify that no icon validation errors were logged
			AssertNoIconValidationErrors ();
		}

		[Test]
		[TestCase (ApplePlatform.iOS)]
		[TestCase (ApplePlatform.TVOS)]
		[TestCase (ApplePlatform.MacCatalyst)]
		[TestCase (ApplePlatform.MacOSX)]
		public void IconFileSupportWithIncludeAllAppIcons (ApplePlatform platform)
		{
			// Test that .icon folders work with IncludeAllAppIcons
			var projectDir = Cache.CreateTemporaryDirectory ();
			var iconFolderPath = Path.Combine (projectDir, "Resources", "AppIcon.icon");
			var assetsPath = Path.Combine (iconFolderPath, "Assets");
			Directory.CreateDirectory (assetsPath);

			var iconJsonPath = Path.Combine (iconFolderPath, "icon.json");
			File.WriteAllText (iconJsonPath, @"{""groups"":[{""layers"":[{""image-name"":""icon_512x512.png"",""name"":""icon""}]}]}");

			var imagePath = Path.Combine (assetsPath, "icon_512x512.png");
			File.WriteAllText (imagePath, "placeholder image");

			var actool = CreateACToolTask (
				platform,
				projectDir,
				out var _,
				iconJsonPath + "|Resources/AppIcon.icon/icon.json",
				imagePath + "|Resources/AppIcon.icon/Assets/icon_512x512.png"
			);
			actool.AppIcon = "AppIcon";
			actool.IncludeAllAppIcons = true;

			// actool may fail on the placeholder .icon content, but the validation phase should pass
			actool.Execute ();

			// Verify that no icon validation errors were logged
			AssertNoIconValidationErrors ();
		}

		[Test]
		[TestCase (ApplePlatform.iOS)]
		[TestCase (ApplePlatform.TVOS)]
		[TestCase (ApplePlatform.MacCatalyst)]
		[TestCase (ApplePlatform.MacOSX)]
		public void IconFileSupportAsAlternateIcon (ApplePlatform platform)
		{
			// Test that .icon folders work as alternate app icons
			var projectDir = Cache.CreateTemporaryDirectory ();
			var iconFolderPath = Path.Combine (projectDir, "Resources", "AlternateIcon.icon");
			var assetsPath = Path.Combine (iconFolderPath, "Assets");
			Directory.CreateDirectory (assetsPath);

			var iconJsonPath = Path.Combine (iconFolderPath, "icon.json");
			File.WriteAllText (iconJsonPath, @"{""groups"":[{""layers"":[{""image-name"":""icon_512x512.png"",""name"":""icon""}]}]}");

			var imagePath = Path.Combine (assetsPath, "icon_512x512.png");
			File.WriteAllText (imagePath, "placeholder image");

			// Also need a primary icon for the alternate icon test to make sense
			var primaryIconPath = Path.Combine (projectDir, "Resources", "AppIcon.icon");
			var primaryAssetsPath = Path.Combine (primaryIconPath, "Assets");
			Directory.CreateDirectory (primaryAssetsPath);

			var primaryIconJsonPath = Path.Combine (primaryIconPath, "icon.json");
			File.WriteAllText (primaryIconJsonPath, @"{""groups"":[{""layers"":[{""image-name"":""icon_512x512.png"",""name"":""icon""}]}]}");

			var primaryImagePath = Path.Combine (primaryAssetsPath, "icon_512x512.png");
			File.WriteAllText (primaryImagePath, "placeholder image");

			var actool = CreateACToolTask (
				platform,
				projectDir,
				out var _,
				iconJsonPath + "|Resources/AlternateIcon.icon/icon.json",
				imagePath + "|Resources/AlternateIcon.icon/Assets/icon_512x512.png",
				primaryIconJsonPath + "|Resources/AppIcon.icon/icon.json",
				primaryImagePath + "|Resources/AppIcon.icon/Assets/icon_512x512.png"
			);
			actool.AppIcon = "AppIcon";
			actool.AlternateAppIcons = new ITaskItem [] { new TaskItem ("AlternateIcon") };

			// actool may fail on the placeholder .icon content, but the validation phase should pass
			actool.Execute ();

			// Verify that no icon validation errors were logged
			AssertNoIconValidationErrors ();
		}

		[Test]
		[TestCase (ApplePlatform.iOS)]
		[TestCase (ApplePlatform.TVOS)]
		[TestCase (ApplePlatform.MacCatalyst)]
		[TestCase (ApplePlatform.MacOSX)]
		public void InexistentIconFile (ApplePlatform platform)
		{
			// Test that an inexistent .icon-based app icon is correctly reported
			var projectDir = Cache.CreateTemporaryDirectory ();
			var iconFolderPath = Path.Combine (projectDir, "Resources", "AppIcon.icon");
			var assetsPath = Path.Combine (iconFolderPath, "Assets");
			Directory.CreateDirectory (assetsPath);

			var iconJsonPath = Path.Combine (iconFolderPath, "icon.json");
			File.WriteAllText (iconJsonPath, @"{""groups"":[{""layers"":[{""image-name"":""icon_512x512.png"",""name"":""icon""}]}]}");

			var imagePath = Path.Combine (assetsPath, "icon_512x512.png");
			File.WriteAllText (imagePath, "placeholder image");

			var actool = CreateACToolTask (
				platform,
				projectDir,
				out var _,
				iconJsonPath + "|Resources/AppIcon.icon/icon.json",
				imagePath + "|Resources/AppIcon.icon/Assets/icon_512x512.png"
			);
			actool.AppIcon = "InexistentIcon";

			ExecuteTask (actool, 1);

			var errorMessages = Engine.Logger.ErrorEvents.Select (e => e.Message).ToList ();
			Assert.That (errorMessages.Any (m => m?.Contains ("Can't find the AppIcon 'InexistentIcon'") == true), Is.True, "Should report that InexistentIcon is not found among image resources");
		}

		[Test]
		[TestCase (ApplePlatform.iOS)]
		[TestCase (ApplePlatform.MacCatalyst)]
		[TestCase (ApplePlatform.MacOSX)]
		public void MixedXCAssetsAndIconFile (ApplePlatform platform)
		{
			// Test that .icon folders and .xcassets can coexist in the validation phase
			var projectDir = Path.Combine (Configuration.SourceRoot, "tests", "dotnet", "AppWithXCAssets", platform.AsString ());
			var files = Directory.GetFiles (Path.Combine (projectDir, "Resources", "Images.xcassets"), "*", SearchOption.AllDirectories);
			var imageAssets = files.Select (v => v + "|" + v.Substring (projectDir.Length + 1)).ToList ();

			// Add a .icon folder alongside the existing .xcassets
			var tmpDir = Cache.CreateTemporaryDirectory ();
			var iconFolderPath = Path.Combine (tmpDir, "ComposerIcon.icon");
			var assetsPath = Path.Combine (iconFolderPath, "Assets");
			Directory.CreateDirectory (assetsPath);

			var iconJsonPath = Path.Combine (iconFolderPath, "icon.json");
			File.WriteAllText (iconJsonPath, @"{""groups"":[{""layers"":[{""image-name"":""icon_512x512.png"",""name"":""icon""}]}]}");

			var imagePath = Path.Combine (assetsPath, "icon_512x512.png");
			File.WriteAllText (imagePath, "placeholder image");

			imageAssets.Add (iconJsonPath + "|Resources/ComposerIcon.icon/icon.json");
			imageAssets.Add (imagePath + "|Resources/ComposerIcon.icon/Assets/icon_512x512.png");

			var actool = CreateACToolTask (
				platform,
				projectDir,
				out var _,
				imageAssets.ToArray ()
			);
			actool.AppIcon = "AppIcons";

			// actool may fail on the placeholder .icon content, but the validation phase should pass
			actool.Execute ();

			// Verify that no icon validation errors were logged
			AssertNoIconValidationErrors ();
		}

		void AssertNoIconValidationErrors ()
		{
			var errorMessages = Engine.Logger.ErrorEvents.Select (e => e.Message).ToList ();
			Assert.That (errorMessages, Has.None.Contain ("Can't find the AppIcon"),
				"Should not report that AppIcon is not found among image resources");
			Assert.That (errorMessages, Has.None.Contain ("Can't find the AlternateAppIcon"),
				"Should not report that AlternateAppIcon is not found among image resources");
			Assert.That (errorMessages, Has.None.Contain ("is specified as both 'AppIcon' and 'AlternateAppIcon'"),
				"Should not report icon conflict between AppIcon and AlternateAppIcon");
			Assert.That (errorMessages, Has.None.Contain ("Can't specify both 'XSAppIconAssets'"),
				"Should not report XSAppIconAssets conflict");
		}
	}
}
