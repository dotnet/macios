using Microsoft.Build.Logging.StructuredLogger;

#nullable enable

namespace Xamarin.Tests {
	public class IncrementalBuildTest : TestBaseClass {
		[Test]
		[TestCase (ApplePlatform.MacOSX, "osx-arm64", "osx-x64")]
		[TestCase (ApplePlatform.MacCatalyst, "maccatalyst-arm64", "maccatalyst-x64")]
		public void UniversalAfterSingleArchitectureBuilds (ApplePlatform platform, string arm64, string x64)
		{
			Configuration.IgnoreIfNotOnMacOS ();
			Configuration.IgnoreIfIgnoredPlatform (platform);
			var runtimeIdentifiers = $"{arm64};{x64}";
			Configuration.AssertRuntimeIdentifiersAvailable (platform, runtimeIdentifiers);

			var projectPath = GenerateProject (platform, TestName, runtimeIdentifiers, out _);
			var projectDirectory = Path.GetDirectoryName (projectPath) ?? throw new InvalidOperationException ("Project path has no directory.");
			var projectContents = File.ReadAllText (projectPath).Replace ("</Project>", "\t<ItemGroup>\n\t\t<BundleResource Include=\"resource.txt\" />\n\t</ItemGroup>\n</Project>");
			File.WriteAllText (projectPath, projectContents);
			File.WriteAllText (Path.Combine (projectDirectory, "Main.cs"), "class MainClass { static int Main () => 0; }");
			var resourcePath = Path.Combine (projectDirectory, "resource.txt");

			foreach (var rid in new [] { arm64, x64 }) {
				File.WriteAllText (resourcePath, rid);
				var properties = GetDefaultProperties (rid);
				properties ["_IsAppSigned"] = "true";
				DotNet.AssertBuild (projectPath, properties);
			}

			var signaturePath = Path.Combine ("Contents", "_CodeSignature", "CodeResources");
			var arm64Signature = File.ReadAllText (Path.Combine (GetAppPath (projectPath, platform, arm64), signaturePath));
			var x64Signature = File.ReadAllText (Path.Combine (GetAppPath (projectPath, platform, x64), signaturePath));
			Assert.That (arm64Signature, Is.Not.EqualTo (x64Signature), "The single-architecture signatures differ");

			// Make the resources match without updating the old signatures.
			File.Copy (resourcePath, Path.Combine (GetAppPath (projectPath, platform, arm64), "Contents", "Resources", "resource.txt"), true);

			var universalProperties = GetDefaultProperties (runtimeIdentifiers);
			universalProperties ["_IsAppSigned"] = "true";
			DotNet.AssertBuild (projectPath, universalProperties);

			var appPath = GetAppPath (projectPath, platform, runtimeIdentifiers);
			var result = ExecutionHelper.Execute ("codesign", new [] { "--verify", "--deep", "--strict", appPath }, out var output, TimeSpan.FromSeconds (15));
			Assert.That (result, Is.EqualTo (0), output);
		}

		[Test]
		// this test is fairly slow, so execute on one arch only
		[TestCase (ApplePlatform.MacCatalyst, "maccatalyst-arm64")]
		public void Link (ApplePlatform platform, string runtimeIdentifiers)
		{
			LinkImpl (platform, runtimeIdentifiers);
		}

		void LinkImpl (ApplePlatform platform, string runtimeIdentifiers)
		{
			var project = "IncrementalTestApp";
			Configuration.IgnoreIfIgnoredPlatform (platform);
			Configuration.AssertRuntimeIdentifiersAvailable (platform, runtimeIdentifiers);

			var project_path = GetProjectPath (project, runtimeIdentifiers: runtimeIdentifiers, platform: platform, out var appPath);
			Clean (project_path);
			var properties = GetDefaultProperties (runtimeIdentifiers);

			properties ["UseMonoRuntime"] = "false";

			// Build the first time
			var rv = DotNet.AssertBuild (project_path, properties);
			var allTargets = BinLog.GetAllTargets (rv.BinLogPath);
			AssertTargetExecuted (allTargets, "_LinkNativeExecutable", "A");

			// Make sure it runs successfully (if on desktop)
			var appExecutable = GetNativeExecutable (platform, appPath);
			ExecuteWithMagicWordAndAssert (platform, runtimeIdentifiers, appExecutable);

			// Must not link with the frameworks from the nuget
			var lc_load_dylib = GetLoadCommands (appExecutable).ToArray ();
			Assert.That (lc_load_dylib, Does.Not.Contain ("@rpath/FrameworksInRuntimesNativeDirectory1.framework/FrameworksInRuntimesNativeDirectory1"), "A: Should not link with @rpath/FrameworksInRuntimesNativeDirectory1.framework/FrameworksInRuntimesNativeDirectory1");
			Assert.That (lc_load_dylib, Does.Not.Contain ("@rpath/FrameworksInRuntimesNativeDirectory2.framework/FrameworksInRuntimesNativeDirectory2"), "A: Should not link with @rpath/FrameworksInRuntimesNativeDirectory2.framework/FrameworksInRuntimesNativeDirectory2");

			// Capture when executable was created
			var appExecutableTimestamp = File.GetLastWriteTimeUtc (appExecutable);

			// Build again, adding a package with frameworks
			properties ["IncludeFwInRuntimesNativeDirectory"] = "true";
			rv = DotNet.AssertBuild (project_path, properties);
			allTargets = BinLog.GetAllTargets (rv.BinLogPath);
			AssertTargetExecuted (allTargets, "_LinkNativeExecutable", "B");

			// Executing should work just fine
			ExecuteWithMagicWordAndAssert (platform, runtimeIdentifiers, appExecutable);

			// Must link with the frameworks from the nuget
			lc_load_dylib = GetLoadCommands (appExecutable).ToArray ();
			Assert.That (lc_load_dylib, Does.Contain ("@rpath/FrameworksInRuntimesNativeDirectory1.framework/FrameworksInRuntimesNativeDirectory1"), "B: Should link with @rpath/FrameworksInRuntimesNativeDirectory1.framework/FrameworksInRuntimesNativeDirectory1");
			Assert.That (lc_load_dylib, Does.Contain ("@rpath/FrameworksInRuntimesNativeDirectory2.framework/FrameworksInRuntimesNativeDirectory2"), "B: Should link with @rpath/FrameworksInRuntimesNativeDirectory2.framework/FrameworksInRuntimesNativeDirectory2");

			// The main executable must be modified
			Assert.That (File.GetLastWriteTimeUtc (appExecutable), Is.GreaterThan (appExecutableTimestamp), "Modified B");

			// Capture when executable was rebuilt
			appExecutableTimestamp = File.GetLastWriteTimeUtc (appExecutable);

			// Build again, not doing anything
			rv = DotNet.AssertBuild (project_path, properties);
			allTargets = BinLog.GetAllTargets (rv.BinLogPath);
			// With CoreCLR, the app executable is re-linked because the generated R2R
			// framework participates in the native link inputs and is refreshed each build.
			AssertTargetExecuted (allTargets, "_LinkNativeExecutable", "C");

			// Executing should work just fine
			ExecuteWithMagicWordAndAssert (platform, runtimeIdentifiers, appExecutable);

			// Must still link with the frameworks from the nuget
			lc_load_dylib = GetLoadCommands (appExecutable).ToArray ();
			Assert.That (lc_load_dylib, Does.Contain ("@rpath/FrameworksInRuntimesNativeDirectory1.framework/FrameworksInRuntimesNativeDirectory1"), "C: Should link with @rpath/FrameworksInRuntimesNativeDirectory1.framework/FrameworksInRuntimesNativeDirectory1");
			Assert.That (lc_load_dylib, Does.Contain ("@rpath/FrameworksInRuntimesNativeDirectory2.framework/FrameworksInRuntimesNativeDirectory2"), "C: Should link with @rpath/FrameworksInRuntimesNativeDirectory2.framework/FrameworksInRuntimesNativeDirectory2");

			Assert.That (File.GetLastWriteTimeUtc (appExecutable), Is.GreaterThan (appExecutableTimestamp), "Modified C");
			appExecutableTimestamp = File.GetLastWriteTimeUtc (appExecutable);

			// Build yet again, now removing the package
			properties.Remove ("IncludeFwInRuntimesNativeDirectory");
			rv = DotNet.AssertBuild (project_path, properties);
			allTargets = BinLog.GetAllTargets (rv.BinLogPath);
			AssertTargetExecuted (allTargets, "_LinkNativeExecutable", "D");

			// Executing should work just fine
			ExecuteWithMagicWordAndAssert (platform, runtimeIdentifiers, appExecutable);

			// Must not link with the frameworks from the nuget anymore
			lc_load_dylib = GetLoadCommands (appExecutable).ToArray ();
			Assert.That (lc_load_dylib, Does.Not.Contain ("@rpath/FrameworksInRuntimesNativeDirectory1.framework/FrameworksInRuntimesNativeDirectory1"), "D: Should not link with @rpath/FrameworksInRuntimesNativeDirectory1.framework/FrameworksInRuntimesNativeDirectory1");
			Assert.That (lc_load_dylib, Does.Not.Contain ("@rpath/FrameworksInRuntimesNativeDirectory2.framework/FrameworksInRuntimesNativeDirectory2"), "D: Should not link with @rpath/FrameworksInRuntimesNativeDirectory2.framework/FrameworksInRuntimesNativeDirectory2");

			// The main executable must be modified
			Assert.That (File.GetLastWriteTimeUtc (appExecutable), Is.GreaterThan (appExecutableTimestamp), "Modified D");
		}

		static IEnumerable<string> GetLoadCommands (string dylib)
		{
			var file = MachO.Read (dylib).Single ();
			foreach (var lc in file.load_commands) {
				if (lc is DylibLoadCommand dlc)
					yield return dlc.name;
			}
		}

		[TestCase (ApplePlatform.MacOSX, "osx-arm64", false)]
		[TestCase (ApplePlatform.MacOSX, "osx-arm64", true)]
		[TestCase (ApplePlatform.MacCatalyst, "maccatalyst-arm64", false)]
		[TestCase (ApplePlatform.MacCatalyst, "maccatalyst-arm64", true)]
		public void InstallerPackage (ApplePlatform platform, string runtimeIdentifiers, bool customPackagePath)
		{
			Configuration.IgnoreIfIgnoredPlatform (platform);
			Configuration.AssertRuntimeIdentifiersAvailable (platform, runtimeIdentifiers);

			var projectPath = GenerateProject (platform, TestName, runtimeIdentifiers, out var appPath);
			var projectDirectory = Path.GetDirectoryName (projectPath);
			ArgumentNullException.ThrowIfNull (projectDirectory);
			ArgumentNullException.ThrowIfNull (appPath);
			var appDirectory = Path.GetDirectoryName (appPath);
			ArgumentNullException.ThrowIfNull (appDirectory);
			if (customPackagePath) {
				File.WriteAllText (projectPath, File.ReadAllText (projectPath).Replace ("</Project>", "<ItemGroup><BundleResource Include=\"Package$(Configuration).txt\" LogicalName=\"BuildConfiguration.txt\" /></ItemGroup></Project>"));
				File.WriteAllText (Path.Combine (projectDirectory, "PackageDebug.txt"), "Debug");
				File.WriteAllText (Path.Combine (projectDirectory, "PackageRelease.txt"), "Release");
			}
			File.WriteAllText (Path.Combine (projectDirectory, "Main.cs"), platform == ApplePlatform.MacCatalyst ?
				"class MainClass { static void Main () => UIKit.UIApplication.Main ([]); }" :
				"class MainClass { static int Main () => 0; }");
			var properties = GetDefaultProperties (runtimeIdentifiers);
			properties ["CreatePackage"] = "true";
			// ReadyToRun refreshes the Mac Catalyst app bundle on incremental builds, which correctly requires repackaging.
			properties ["PublishReadyToRun"] = "false";
			properties ["ApplicationDisplayVersion"] = "1.0";
			properties ["ProductDefinition"] = Path.Combine (projectDirectory, "Product.plist");
			var packagePath = customPackagePath ?
				Path.Combine (projectDirectory, "packages", "Custom.pkg") :
				Path.Combine (appDirectory, $"{TestName}-1.0.pkg");
			if (customPackagePath)
				properties ["PkgPackagePath"] = packagePath;
			var packageOnly = false;

			void AssertPackageFile (string name, string contents)
			{
				var expandedPackage = Path.Combine (Cache.CreateTemporaryDirectory (), "ExpandedPackage");
				var exitCode = ExecutionHelper.Execute ("pkgutil", new [] { "--expand-full", packagePath, expandedPackage }, out var output, TimeSpan.FromMinutes (1));
				Assert.That (exitCode, Is.EqualTo (0), output);
				var files = Directory.GetFiles (expandedPackage, name, SearchOption.AllDirectories);
				Assert.That (files, Has.Length.EqualTo (1), name);
				Assert.That (File.ReadAllText (files [0]), Is.EqualTo (contents), name);
			}

			void BuildAndAssertPackage (bool expectedExecution, string message)
			{
				var result = DotNet.AssertBuild (projectPath, properties, target: packageOnly ? "_CreateInstaller" : null);
				Assert.That (BinLog.ReadBuildEvents (result.BinLogPath).OfType<Microsoft.Build.Framework.TaskStartedEventArgs> ().Any (v => v.TaskName == "CreateInstallerPackage"), Is.EqualTo (expectedExecution), message);
				Assert.That (packagePath, Does.Exist, message);
				if (!expectedExecution && !packageOnly)
					PostBuildTest.AssertApplicationArtifact (result.BinLogPath, packagePath, platform, "pkg", isDirectory: false);
			}

			BuildAndAssertPackage (true, "Initial build");
			var packageTimestamp = File.GetLastWriteTimeUtc (packagePath);
			BuildAndAssertPackage (false, "Unchanged build");
			Assert.That (File.GetLastWriteTimeUtc (packagePath), Is.EqualTo (packageTimestamp), "Unchanged package");

			if (customPackagePath) {
				AssertPackageFile ("BuildConfiguration.txt", "Debug");
				properties ["Configuration"] = "Release";
				BuildAndAssertPackage (true, "Release overwrites shared package");
				AssertPackageFile ("BuildConfiguration.txt", "Release");
				properties ["Configuration"] = "Debug";
				BuildAndAssertPackage (true, "Debug replaces Release package");
				AssertPackageFile ("BuildConfiguration.txt", "Debug");
				BuildAndAssertPackage (false, "Unchanged Debug package");
			}

			properties ["PackagingExtraArgs"] = "--quiet";
			BuildAndAssertPackage (true, "Changed packaging arguments");
			File.SetLastWriteTimeUtc (packagePath, DateTime.UtcNow.AddDays (1));
			BuildAndAssertPackage (true, "Untracked packaging arguments");
			properties.Remove ("PackagingExtraArgs");
			BuildAndAssertPackage (true, "Removed packaging arguments");

			var product = new PDictionary {
				{ "os", new PArray { new PString ("15.0") } },
			};
			product.Save (properties ["ProductDefinition"]);
			BuildAndAssertPackage (true, "Changed product definition");
			BuildAndAssertPackage (false, "Unchanged product definition");

			File.Delete (packagePath);
			BuildAndAssertPackage (true, "Deleted package");

			properties ["ApplicationDisplayVersion"] = "2.0";
			if (!customPackagePath)
				packagePath = Path.Combine (appDirectory, $"{TestName}-2.0.pkg");
			BuildAndAssertPackage (true, "Changed application version");
			BuildAndAssertPackage (false, "Unchanged application version");

			// Isolate packaging from the bundle build so additions and removals in the finished bundle are preserved.
			packageOnly = true;
			properties ["_CreateInstallerDependsOn"] = "_GenerateBundleName;_CompileProductDefinition;_WriteAppManifest";
			var resourcesDirectory = GetResourcesDirectory (platform, appPath);
			Directory.CreateDirectory (resourcesDirectory);
			var resourcePath = Path.Combine (resourcesDirectory, "InstallerResource.txt");
			File.WriteAllText (resourcePath, "Initial");
			BuildAndAssertPackage (true, "Added bundle resource");
			File.WriteAllText (resourcePath, "Updated");
			BuildAndAssertPackage (true, "Changed bundle resource");
			var resourceTimestamp = File.GetLastWriteTimeUtc (resourcePath);
			var olderTimestamp = resourceTimestamp.AddDays (-1);
			File.WriteAllText (resourcePath, "Older replacement");
			File.SetLastWriteTimeUtc (resourcePath, olderTimestamp);
			Assert.That (File.GetLastWriteTimeUtc (resourcePath), Is.LessThan (File.GetLastWriteTimeUtc (packagePath)), "Replacement predates package");
			BuildAndAssertPackage (true, "Replaced resource with older timestamp");
			BuildAndAssertPackage (false, "Unchanged resource with older timestamp");
			resourceTimestamp = File.GetLastWriteTimeUtc (resourcePath);
			if (!OperatingSystem.IsWindows ()) {
				var resourceMode = File.GetUnixFileMode (resourcePath);
				File.SetUnixFileMode (resourcePath, resourceMode ^ UnixFileMode.UserExecute);
				Assert.That (File.GetLastWriteTimeUtc (resourcePath), Is.EqualTo (resourceTimestamp), "chmod preserves resource timestamp");
				BuildAndAssertPackage (true, "Changed bundle resource permissions");
				BuildAndAssertPackage (false, "Unchanged bundle resource permissions");
			}
			File.Delete (resourcePath);
			Directory.CreateDirectory (resourcePath);
			BuildAndAssertPackage (true, "Replaced bundle file with empty directory");
			BuildAndAssertPackage (false, "Unchanged replacement directory");
			Directory.Delete (resourcePath);
			File.WriteAllText (resourcePath, "Replacement");
			File.SetLastWriteTimeUtc (resourcePath, resourceTimestamp);
			BuildAndAssertPackage (true, "Replaced bundle directory with older file");
			BuildAndAssertPackage (false, "Unchanged replacement file");
			File.Delete (resourcePath);
			BuildAndAssertPackage (true, "Removed bundle resource");
			BuildAndAssertPackage (false, "Unchanged bundle after removing resource");

			var emptyDirectory = Path.Combine (resourcesDirectory, "EmptyDirectory");
			Directory.CreateDirectory (emptyDirectory);
			BuildAndAssertPackage (true, "Added empty bundle directory");
			BuildAndAssertPackage (false, "Unchanged bundle after adding empty directory");
			if (!OperatingSystem.IsWindows ()) {
				var directoryMode = File.GetUnixFileMode (emptyDirectory);
				File.SetUnixFileMode (emptyDirectory, directoryMode ^ UnixFileMode.OtherExecute);
				BuildAndAssertPackage (true, "Changed empty directory permissions");
				BuildAndAssertPackage (false, "Unchanged empty directory permissions");
			}
			Directory.Delete (emptyDirectory);
			BuildAndAssertPackage (true, "Removed empty bundle directory");
			BuildAndAssertPackage (false, "Unchanged bundle after removing empty directory");
			if (!OperatingSystem.IsWindows ()) {
				var bundleMode = File.GetUnixFileMode (appPath);
				File.SetUnixFileMode (appPath, bundleMode ^ UnixFileMode.OtherWrite);
				BuildAndAssertPackage (true, "Changed bundle root permissions");
				BuildAndAssertPackage (false, "Unchanged bundle root permissions");

				var firstTarget = Path.Combine (resourcesDirectory, "FirstTarget");
				var secondTarget = Path.Combine (resourcesDirectory, "SecondTarget");
				var directoryLink = Path.Combine (resourcesDirectory, "DirectoryLink");
				Directory.CreateDirectory (firstTarget);
				Directory.CreateDirectory (secondTarget);
				Directory.CreateSymbolicLink (directoryLink, "FirstTarget");
				BuildAndAssertPackage (true, "Added directory symlink");
				BuildAndAssertPackage (false, "Unchanged directory symlink");
				Directory.Delete (directoryLink);
				Directory.CreateSymbolicLink (directoryLink, "SecondTarget");
				BuildAndAssertPackage (true, "Retargeted directory symlink");
				BuildAndAssertPackage (false, "Unchanged retargeted directory symlink");
				Directory.Delete (directoryLink);
				Directory.CreateSymbolicLink (directoryLink, "..");
				BuildAndAssertPackage (true, "Directory symlink to ancestor");
				BuildAndAssertPackage (false, "Unchanged ancestor symlink");
				Directory.Delete (directoryLink);

				var externalDirectory = Path.Combine (projectDirectory, "ExternalDirectory");
				Directory.CreateDirectory (externalDirectory);
				var externalResource = Path.Combine (externalDirectory, "ExternalResource.txt");
				File.WriteAllText (externalResource, "Initial");
				Directory.CreateSymbolicLink (directoryLink, externalDirectory);
				BuildAndAssertPackage (true, "Directory symlink to external directory");
				File.WriteAllText (externalResource, "Updated");
				BuildAndAssertPackage (false, "Changed external symlink target contents");
			}

			var externalComponent = Path.Combine (projectDirectory, "Extra.app");
			var copyExitCode = ExecutionHelper.Execute ("ditto", new [] { appPath, externalComponent }, out var copyOutput, TimeSpan.FromMinutes (1));
			Assert.That (copyExitCode, Is.EqualTo (0), copyOutput);
			var componentManifestPath = GetInfoPListPath (platform, externalComponent);
			var componentManifest = PDictionary.FromFile (componentManifestPath);
			ArgumentNullException.ThrowIfNull (componentManifest);
			componentManifest ["CFBundleIdentifier"] = new PString ("com.xamarin.extra");
			componentManifest.Save (componentManifestPath);
			var componentResource = Path.Combine (GetResourcesDirectory (platform, externalComponent), "ExternalComponent.txt");
			File.WriteAllText (componentResource, "Initial");
			properties ["PackagingExtraArgs"] = $"--component \"{externalComponent}\" /Applications";
			BuildAndAssertPackage (true, "External component");
			AssertPackageFile ("ExternalComponent.txt", "Initial");
			File.WriteAllText (componentResource, "Updated");
			BuildAndAssertPackage (true, "Changed external component");
			AssertPackageFile ("ExternalComponent.txt", "Updated");

			properties.Remove ("PackagingExtraArgs");
			BuildAndAssertPackage (true, "Removed external component");
			properties ["PackageSigningKey"] = "Unavailable installer identity for incremental packaging test";
			foreach (var signing in new [] { "true", "on", "yes" }) {
				properties ["EnablePackageSigning"] = signing;
				for (var attempt = 0; attempt < 2; attempt++) {
					File.SetLastWriteTimeUtc (packagePath, DateTime.UtcNow.AddDays (1));
					var result = DotNet.AssertBuildFailure (projectPath, properties, target: "_CreateInstaller");
					var errors = BinLog.GetBuildLogErrors (result.BinLogPath).ToArray ();
					Assert.That (errors.Select (v => v.Message), Has.Some.Contains (properties ["PackageSigningKey"]), $"Missing installer identity ({signing})");
				}
			}

			if (!OperatingSystem.IsWindows ()) {
				properties ["EnablePackageSigning"] = "false";
				File.SetLastWriteTimeUtc (packagePath, DateTime.UtcNow.AddDays (-1));
				BuildAndAssertPackage (true, "Unsigned package after signing failure");
				var failingPackager = Path.Combine (projectDirectory, "FailingProductBuild");
				File.WriteAllText (failingPackager, "#!/bin/sh\nfor destination do :; done\nprintf 'Failed package' > \"$destination\"\nexit 1\n");
				File.SetUnixFileMode (failingPackager, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
				properties ["ProductBuildPath"] = failingPackager;
				for (var attempt = 0; attempt < 2; attempt++) {
					var result = DotNet.AssertBuildFailure (projectPath, properties, target: "_CreateInstaller");
					Assert.That (BinLog.ReadBuildEvents (result.BinLogPath).OfType<Microsoft.Build.Framework.TaskStartedEventArgs> ().Any (v => v.TaskName == "CreateInstallerPackage"), Is.True, "Retry failed packaging");
					Assert.That (File.ReadAllText (packagePath), Is.EqualTo ("Failed package"), "Failed packager wrote output");
					File.SetLastWriteTimeUtc (packagePath, DateTime.UtcNow.AddDays (1));
				}
				properties.Remove ("ProductBuildPath");
				BuildAndAssertPackage (true, "Successful retry after failed packaging");
				BuildAndAssertPackage (false, "Unchanged successful package after retry");
			}
		}

		[Test]
		[TestCase (ApplePlatform.iOS, "iossimulator-arm64")]
		public void AppManifest (ApplePlatform platform, string runtimeIdentifiers)
		{
			Configuration.IgnoreIfIgnoredPlatform (platform);
			Configuration.AssertRuntimeIdentifiersAvailable (platform, runtimeIdentifiers);

			var projectPath = GenerateProject (platform, nameof (AppManifest), runtimeIdentifiers, out var appPath);
			var projectDirectory = Path.GetDirectoryName (projectPath)!;
			var appManifestPath = Path.Combine (projectDirectory, "Info.plist");
			var mainFile = Path.Combine (projectDirectory, "Main.cs");
			var properties = GetDefaultProperties (runtimeIdentifiers);

			File.WriteAllText (mainFile, "class MainClass { static int Main () => 0; }");
			WriteAppManifest (appManifestPath, "Initial");

			DotNet.AssertBuild (projectPath, properties);
			var bundledAppManifestPath = GetInfoPListPath (platform, appPath!);
			var appManifest = PDictionary.OpenFile (bundledAppManifestPath);
			Assert.That (appManifest.GetString ("IncrementalBuildValue").Value, Is.EqualTo ("Initial"), "Initial value");

			WriteAppManifest (appManifestPath, "Updated");
			var rv = DotNet.AssertBuild (projectPath, properties);
			var allTargets = BinLog.GetAllTargets (rv.BinLogPath);
			AssertTargetExecuted (allTargets, "_CompileAppManifest", "Updated manifest");

			appManifest = PDictionary.OpenFile (bundledAppManifestPath);
			Assert.That (appManifest.GetString ("IncrementalBuildValue").Value, Is.EqualTo ("Updated"), "Updated value");

			rv = DotNet.AssertBuild (projectPath, properties);
			allTargets = BinLog.GetAllTargets (rv.BinLogPath);
			AssertTargetNotExecuted (allTargets, "_CompileAppManifest", "Unchanged manifest");
		}

		[Test]
		[TestCase (ApplePlatform.iOS, "iossimulator-arm64")]
		public void CompiledEntitlementsTriggerNativeLink (ApplePlatform platform, string runtimeIdentifiers)
		{
			CompiledEntitlementsTriggerNativeLinkImpl (platform, runtimeIdentifiers);
		}

		[Test]
		[Category ("RemoteWindows")]
		[TestCase (ApplePlatform.iOS, "iossimulator-arm64")]
		public void CompiledEntitlementsTriggerNativeLinkOnRemoteWindows (ApplePlatform platform, string runtimeIdentifiers)
		{
			Configuration.IgnoreIfNotOnWindows ();
			CompiledEntitlementsTriggerNativeLinkImpl (platform, runtimeIdentifiers);
		}

		void CompiledEntitlementsTriggerNativeLinkImpl (ApplePlatform platform, string runtimeIdentifiers)
		{
			Configuration.IgnoreIfIgnoredPlatform (platform);
			Configuration.AssertRuntimeIdentifiersAvailable (platform, runtimeIdentifiers);

			var projectPath = GenerateProject (platform, TestName, runtimeIdentifiers, out _);
			var projectDirectory = Path.GetDirectoryName (projectPath)!;
			var mainFile = Path.Combine (projectDirectory, "Main.cs");
			var entitlementsPath = Path.Combine (projectDirectory, "Entitlements.plist");
			var projectContents = File.ReadAllText (projectPath);

			projectContents = projectContents.Replace (
				"	</PropertyGroup>",
				"		<CodesignEntitlements>Entitlements.plist</CodesignEntitlements>\n" +
				"		<CodesignRequireProvisioningProfile>false</CodesignRequireProvisioningProfile>\n" +
				"	</PropertyGroup>");
			File.WriteAllText (projectPath, projectContents);
			File.WriteAllText (mainFile, "class MainClass { static int Main () => 0; }");
			WriteEntitlements (entitlementsPath, "example.com");

			var properties = GetDefaultProperties (runtimeIdentifiers);
			DotNet.AssertBuild (projectPath, properties);

			var rv = DotNet.AssertBuild (projectPath, properties);
			var allTargets = BinLog.GetAllTargets (rv.BinLogPath);
			AssertTargetNotExecuted (allTargets, "_ForceLinkNativeExecutable", "Unchanged entitlements");

			WriteEntitlements (entitlementsPath, "example.org");
			rv = DotNet.AssertBuild (projectPath, properties);
			allTargets = BinLog.GetAllTargets (rv.BinLogPath);
			AssertTargetExecuted (allTargets, "_ForceLinkNativeExecutable", "Updated entitlements");
			AssertTargetExecuted (allTargets, "_LinkNativeExecutable", "Updated entitlements");

			rv = DotNet.AssertBuild (projectPath, properties);
			allTargets = BinLog.GetAllTargets (rv.BinLogPath);
			AssertTargetNotExecuted (allTargets, "_ForceLinkNativeExecutable", "Unchanged entitlements after update");
		}

		[TestCase (ApplePlatform.MacOSX, "osx-arm64")]
		public void NativeLibraryManifestTriggersNativeLink (ApplePlatform platform, string runtimeIdentifiers)
		{
			Configuration.IgnoreIfIgnoredPlatform (platform);
			Configuration.AssertRuntimeIdentifiersAvailable (platform, runtimeIdentifiers);

			var projectPath = GenerateProject (platform, nameof (NativeLibraryManifestTriggersNativeLink), runtimeIdentifiers, out _);
			var projectDirectory = Path.GetDirectoryName (projectPath) ?? throw new InvalidOperationException ("Missing project directory.");
			var library = Path.Combine (projectDirectory, "libtest.a");
			var manifest = Path.ChangeExtension (library, ".manifest");
			var source = Path.Combine (projectDirectory, "library.c");
			var objectFile = Path.Combine (projectDirectory, "library.o");
			File.WriteAllText (source, "void manifest_test (void) {}");
			AssertExecute ("xcrun", "clang", "-arch", "arm64", "-c", source, "-o", objectFile);
			AssertExecute ("xcrun", "ar", "-rcs", library, objectFile);
			var libraryTimestamp = File.GetLastWriteTimeUtc (library);
			File.WriteAllText (Path.Combine (projectDirectory, "Main.cs"), "class MainClass { static int Main () => 0; }");
			var contents = File.ReadAllText (projectPath).Replace ("</Project>", """
				<ItemGroup>
					<None Update="libtest.a;libtest.manifest" CopyToPublishDirectory="PreserveNewest" />
				</ItemGroup>
				</Project>
				""");
			File.WriteAllText (projectPath, contents);
			var properties = GetDefaultProperties (runtimeIdentifiers);

			File.WriteAllText (manifest, "<BindingAssembly><NativeReference Name=\"libtest.a\"><LinkerFlags>-lz</LinkerFlags></NativeReference></BindingAssembly>");
			var rv = DotNet.AssertBuild (projectPath, properties);
			AssertTargetExecuted (BinLog.GetAllTargets (rv.BinLogPath), "_LinkNativeExecutable", "Initial manifest");

			rv = DotNet.AssertBuild (projectPath, properties);
			var targets = BinLog.GetAllTargets (rv.BinLogPath);
			AssertTargetNotExecuted (targets, "_ForceLinkNativeExecutable", "Unchanged manifest");
			AssertTargetNotExecuted (targets, "_LinkNativeExecutable", "Unchanged manifest");

			File.WriteAllText (manifest, "<BindingAssembly><NativeReference Name=\"libtest.a\"><LinkerFlags>-liconv</LinkerFlags></NativeReference></BindingAssembly>");
			rv = DotNet.AssertBuild (projectPath, properties);
			targets = BinLog.GetAllTargets (rv.BinLogPath);
			AssertTargetExecuted (targets, "_ForceLinkNativeExecutable", "Updated manifest");
			AssertTargetExecuted (targets, "_LinkNativeExecutable", "Updated manifest");
			Assert.That (File.GetLastWriteTimeUtc (library), Is.EqualTo (libraryTimestamp), "Native library was not changed");

			rv = DotNet.AssertBuild (projectPath, properties);
			targets = BinLog.GetAllTargets (rv.BinLogPath);
			AssertTargetNotExecuted (targets, "_ForceLinkNativeExecutable", "Unchanged manifest after update");
			AssertTargetNotExecuted (targets, "_LinkNativeExecutable", "Unchanged manifest after update");
		}

		static void WriteEntitlements (string path, string domain)
		{
			File.WriteAllText (path, $"""
				<?xml version="1.0" encoding="UTF-8"?>
				<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
				<plist version="1.0">
				<dict>
					<key>com.apple.developer.associated-domains</key>
					<array>
						<string>applinks:{domain}</string>
					</array>
				</dict>
				</plist>
				""");
		}

		static void WriteAppManifest (string path, string value)
		{
			File.WriteAllText (path, $"""
				<?xml version="1.0" encoding="UTF-8"?>
				<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
				<plist version="1.0">
				<dict>
					<key>IncrementalBuildValue</key>
					<string>{value}</string>
				</dict>
				</plist>
				""");
		}

		[Test]
		[TestCase (ApplePlatform.iOS, "iossimulator-arm64")]
		public void CodeChangeSkipsTargets (ApplePlatform platform, string runtimeIdentifiers)
		{
			CodeChangeSkipsTargetsImpl (platform, runtimeIdentifiers);
		}

		[Test]
		[Category ("RemoteWindows")]
		[TestCase (ApplePlatform.iOS, "iossimulator-arm64")]
		public void CodeChangeSkipsTargetsOnRemoteWindows (ApplePlatform platform, string runtimeIdentifiers)
		{
			Configuration.IgnoreIfNotOnWindows ();
			CodeChangeSkipsTargetsImpl (platform, runtimeIdentifiers);
		}

		[Test]
		[TestCase (ApplePlatform.iOS, "iossimulator-arm64")]
		[TestCase (ApplePlatform.MacCatalyst, "maccatalyst-arm64")]
		public void MetalShadersNotRecompiled (ApplePlatform platform, string runtimeIdentifiers)
		{
			Configuration.IgnoreIfIgnoredPlatform (platform);
			Configuration.AssertRuntimeIdentifiersAvailable (platform, runtimeIdentifiers);

			var project_path = GenerateProject (platform, name: nameof (MetalShadersNotRecompiled), runtimeIdentifiers: runtimeIdentifiers, out var appPath);
			var properties = GetDefaultProperties (runtimeIdentifiers);

			var projectDir = Path.GetDirectoryName (project_path)!;

			// Add a Main.cs so the project compiles
			File.WriteAllText (Path.Combine (projectDir, "Main.cs"), @"
class MainClass {
	static int Main ()
	{
		return 0;
	}
}
");

			// Add a Metal shader file to the project
			File.WriteAllText (Path.Combine (projectDir, "Shaders.metal"), @"
#include <metal_stdlib>
using namespace metal;

kernel void myKernel (texture2d<half, access::read> inTexture [[texture(0)]],
                      texture2d<half, access::write> outTexture [[texture(1)]],
                      uint2 gid [[thread_position_in_grid]])
{
}
");

			// Build the first time
			var rv = DotNet.AssertBuild (project_path, properties);
			var allTargets = BinLog.GetAllTargets (rv.BinLogPath);
			AssertTargetExecuted (allTargets, "_SmeltMetal", "First build");
			AssertTargetExecuted (allTargets, "_TemperMetal", "First build");

			// Build again without any changes
			rv = DotNet.AssertBuild (project_path, properties);
			allTargets = BinLog.GetAllTargets (rv.BinLogPath);

			// _SmeltMetal should NOT execute on the second build since nothing changed
			AssertTargetNotExecuted (allTargets, "_SmeltMetal", "Second build");
			AssertTargetNotExecuted (allTargets, "_TemperMetal", "Second build");
		}

		[Test]
		[TestCase (ApplePlatform.iOS, "iossimulator-arm64")]
		[TestCase (ApplePlatform.MacCatalyst, "maccatalyst-arm64")]
		public void UserCodeChangeSkipsR2RCompilation_CoreCLR (ApplePlatform platform, string runtimeIdentifiers)
		{
			var project = "IncrementalTestApp";
			Configuration.IgnoreIfIgnoredPlatform (platform);
			Configuration.AssertRuntimeIdentifiersAvailable (platform, runtimeIdentifiers);

			var project_path = GetProjectPath (project, runtimeIdentifiers: runtimeIdentifiers, platform: platform, out var appPath);
			Clean (project_path);
			var properties = GetDefaultProperties (runtimeIdentifiers);

			var rv = DotNet.AssertBuild (project_path, properties);
			var allTargets = BinLog.GetAllTargets (rv.BinLogPath);
			AssertTargetExecuted (allTargets, "_SelectR2RAssemblies", "First build");
			AssertTargetExecuted (allTargets, "_CreateR2RImages", "First build");
			var r2rInputHashesCachePath = Path.Combine (GetObjDir (project_path, platform, runtimeIdentifiers), "r2r-input-hashes.json");
			Assert.That (r2rInputHashesCachePath, Does.Exist, "R2R input hash cache");
			// Microsoft.Sdk.R2R.targets reads the compiler arguments hash from this .NET SDK file, so make sure the SDK still writes it there.
			var compilerArgumentsCachePath = Path.Combine (GetObjDir (project_path, platform, runtimeIdentifiers), $"{project}.ReadyToRunCompilerArguments.cache");
			Assert.That (compilerArgumentsCachePath, Does.Exist, "R2R compiler arguments cache");
			var savedR2RHash = File.ReadAllText (Path.Combine (GetObjDir (project_path, platform, runtimeIdentifiers), "r2r-compiled-input.hash")).Trim ();
			Assert.That (savedR2RHash, Does.EndWith ("|" + File.ReadAllText (compilerArgumentsCachePath).Trim ()), "Saved R2R hash includes the compiler arguments hash");
			Assert.That (BinLog.TryFindPropertyValue (rv.BinLogPath, "_R2RInputFilesHashed", out var initialFilesHashed), Is.True, "Initial hash count");
			Assert.That (int.TryParse (initialFilesHashed, out var initialHashCount), Is.True, "Initial hash count value");
			Assert.That (initialHashCount, Is.GreaterThan (0), "Initial input files hashed");

			rv = DotNet.AssertBuild (project_path, properties);
			allTargets = BinLog.GetAllTargets (rv.BinLogPath);
			AssertTargetNotExecuted (allTargets, "_CreateR2RImages", "Unchanged build");
			Assert.That (BinLog.TryFindPropertyValue (rv.BinLogPath, "_R2RInputFilesHashed", out var unchangedFilesHashed), Is.True, "Unchanged hash count");
			Assert.That (int.TryParse (unchangedFilesHashed, out var unchangedHashCount), Is.True, "Unchanged hash count value");
			Assert.That (unchangedHashCount, Is.LessThan (initialHashCount), "Unchanged build rehashes fewer files");

			var coreLibPath = Path.Combine (GetObjDir (project_path, platform, runtimeIdentifiers), "postprocessed-assemblies", "System.Private.CoreLib.dll");
			Assert.That (coreLibPath, Does.Exist, "R2R input assembly");
			File.SetLastWriteTimeUtc (coreLibPath, DateTime.UtcNow.AddSeconds (-2));

			rv = DotNet.AssertBuild (project_path, properties);
			allTargets = BinLog.GetAllTargets (rv.BinLogPath);
			AssertTargetExecuted (allTargets, "_TouchR2ROutputs", "Timestamp-only input change");
			AssertTargetNotExecuted (allTargets, "_CreateR2RImages", "Timestamp-only input change");
			Assert.That (BinLog.TryFindPropertyValue (rv.BinLogPath, "_R2RInputFilesHashed", out var touchedFilesHashed), Is.True, "Timestamp-only hash count");
			Assert.That (touchedFilesHashed, Is.EqualTo ("1"), "Only the touched input was rehashed");

			var r2rInputHashPath = Path.Combine (GetObjDir (project_path, platform, runtimeIdentifiers), "r2r-compiled-input.hash");
			Assert.That (r2rInputHashPath, Does.Exist, "R2R input hash");
			File.SetLastWriteTimeUtc (r2rInputHashPath, DateTime.UtcNow.AddMinutes (1));

			properties ["AdditionalDefineConstants"] = "INCLUDED_ADDITIONAL_CODE";

			rv = DotNet.AssertBuild (project_path, properties);
			allTargets = BinLog.GetAllTargets (rv.BinLogPath);
			AssertTargetExecuted (allTargets, "_TouchR2ROutputs", "User code change");
			AssertTargetNotExecuted (allTargets, "_CreateR2RImages", "User code change");

			File.WriteAllText (r2rInputHashPath, "changed");
			properties.Remove ("AdditionalDefineConstants");

			rv = DotNet.AssertBuild (project_path, properties);
			allTargets = BinLog.GetAllTargets (rv.BinLogPath);
			AssertTargetExecuted (allTargets, "_CreateR2RImages", "R2R input change");

			properties ["MauiReadyToRunNonUserAssemblies"] = "true";

			rv = DotNet.AssertBuild (project_path, properties);
			allTargets = BinLog.GetAllTargets (rv.BinLogPath);
			AssertTargetExecuted (allTargets, "_CreateR2RImages", "Enabled non-user assemblies");

			properties ["AdditionalDefineConstants"] = "INCLUDED_ADDITIONAL_CODE";

			rv = DotNet.AssertBuild (project_path, properties);
			allTargets = BinLog.GetAllTargets (rv.BinLogPath);
			AssertTargetExecuted (allTargets, "_TouchR2ROutputs", "User code change with non-user assemblies");
			AssertTargetNotExecuted (allTargets, "_CreateR2RImages", "User code change with non-user assemblies");

			properties.Remove ("MauiReadyToRunNonUserAssemblies");

			rv = DotNet.AssertBuild (project_path, properties);
			allTargets = BinLog.GetAllTargets (rv.BinLogPath);
			AssertTargetExecuted (allTargets, "_CreateR2RImages", "Disabled non-user assemblies");
		}

		void CodeChangeSkipsTargetsImpl (ApplePlatform platform, string runtimeIdentifiers)
		{
			var project = "IncrementalTestApp";
			Configuration.IgnoreIfIgnoredPlatform (platform);
			Configuration.AssertRuntimeIdentifiersAvailable (platform, runtimeIdentifiers);

			var project_path = GetProjectPath (project, runtimeIdentifiers: runtimeIdentifiers, platform: platform, out var appPath);
			Clean (project_path);
			var properties = GetDefaultProperties (runtimeIdentifiers);

			properties ["UseMonoRuntime"] = "false";
			properties ["MtouchLink"] = "None";

			// Build the first time
			var rv = DotNet.AssertBuild (project_path, properties);
			var allTargets = BinLog.GetAllTargets (rv.BinLogPath);

			// Verify these targets executed on first build
			AssertTargetExecuted (allTargets, "_CreatePkgInfo", "A");
			AssertTargetExecuted (allTargets, "_CompileNativeExecutable", "A");
			AssertTargetExecuted (allTargets, "_LinkNativeExecutable", "A");

			// Make a code change
			properties ["AdditionalDefineConstants"] = "INCLUDED_ADDITIONAL_CODE";

			// Build again after modifying the helper C# file
			rv = DotNet.AssertBuild (project_path, properties);
			allTargets = BinLog.GetAllTargets (rv.BinLogPath);

			// Verify these targets did NOT execute on incremental build after C# change
			AssertTargetNotExecuted (allTargets, "_CreatePkgInfo", "B");
			AssertTargetNotExecuted (allTargets, "_CompileNativeExecutable", "B");
			// With the partial static registrar on CoreCLR, _LinkNativeExecutable should be skipped.
			AssertTargetNotExecuted (allTargets, "_LinkNativeExecutable", "B");
		}
	}
}
