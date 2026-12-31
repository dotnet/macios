using Microsoft.Build.Logging.StructuredLogger;

#nullable enable

namespace Xamarin.Tests {
	public class IncrementalBuildTest : TestBaseClass {
		[TestCase (ApplePlatform.iOS, "iossimulator-arm64", false)]
		[TestCase (ApplePlatform.TVOS, "tvossimulator-arm64", false)]
		[TestCase (ApplePlatform.MacCatalyst, "maccatalyst-arm64", false)]
		[TestCase (ApplePlatform.MacOSX, "osx-arm64", false)]
		[TestCase (ApplePlatform.MacOSX, "osx-arm64", true)]
		[TestCase (ApplePlatform.MacOSX, "osx-arm64;osx-x64", false)]
		public void LinkModeChanges (ApplePlatform platform, string runtimeIdentifiers, bool customPublishDir)
		{
			Configuration.IgnoreIfIgnoredPlatform (platform);
			Configuration.AssertRuntimeIdentifiersAvailable (platform, runtimeIdentifiers);

			var projectPath = GenerateProject (platform, nameof (LinkModeChanges), runtimeIdentifiers, out var appPath);
			var projectDirectory = Path.GetDirectoryName (projectPath)!;
			File.WriteAllText (Path.Combine (projectDirectory, "Main.cs"), "class MainClass { static int Main () => 0; }");
			var resourcesProject = GetProjectPath ("AppWithResources", subdir: null, platform: platform);
			File.Copy (Path.Combine (Path.GetDirectoryName (resourcesProject)!, "Main.storyboard"), Path.Combine (projectDirectory, "Main.storyboard"));
			File.WriteAllText (Path.Combine (projectDirectory, "resource.txt"), "Bundle resource");
			File.WriteAllText (projectPath, File.ReadAllText (projectPath).Replace ("</Project>", """
					<ItemGroup>
						<BundleResource Include="resource.txt" />
						<PackageReference Include="Xamarin.Tests.FrameworksInRuntimesNativeDirectory" Version="1.0.0" />
					</ItemGroup>
				</Project>
				"""));
			var properties = GetDefaultProperties (runtimeIdentifiers);
			var checkStripping = platform == ApplePlatform.MacOSX && customPublishDir;
			if (checkStripping)
				properties ["NoSymbolStrip"] = "false";
			var linkModeProperty = platform == ApplePlatform.MacOSX ? "LinkMode" : "MtouchLink";
			if (customPublishDir) {
				properties ["PublishDir"] = Path.Combine (projectDirectory, "bin") + Path.DirectorySeparatorChar;
				linkModeProperty = "TrimMode";
			}
			if (runtimeIdentifiers.Contains (';')) {
				File.WriteAllText (projectPath, File.ReadAllText (projectPath).Replace ("</Project>", """
						<PropertyGroup Condition="'$(RuntimeIdentifier)' != ''">
							<LinkMode>$(TestLinkMode)</LinkMode>
						</PropertyGroup>
					</Project>
					"""));
				linkModeProperty = "TestLinkMode";
			}
			var unlinkedMode = customPublishDir ? "copy" : "None";
			var linkedMode = customPublishDir ? "full" : "SdkOnly";
			var markerPath = Path.Combine (GetResourcesDirectory (platform, appPath!), "bundle-marker.txt");

			properties [linkModeProperty] = unlinkedMode;
			DotNet.AssertBuild (projectPath, properties);
			var unlinkedFiles = GetManagedBundleFiles ();
			string? stripStamp = null;
			DateTime stripTime = default;
			if (checkStripping) {
				var stripStamps = Directory.GetFiles (Path.Combine (projectDirectory, "obj"), "libSystem.Native.dylib", SearchOption.AllDirectories)
					.Where (v => v.Contains ($"{Path.DirectorySeparatorChar}strip{Path.DirectorySeparatorChar}"))
					.ToArray ();
				Assert.That (stripStamps, Has.Length.EqualTo (1), "Native library strip stamp");
				stripStamp = stripStamps.Single ();
				stripTime = File.GetLastWriteTimeUtc (stripStamp);
			}
			File.WriteAllText (markerPath, "Removed when build properties change");

			properties [linkModeProperty] = linkedMode;
			DotNet.AssertBuild (projectPath, properties);
			Assert.That (markerPath, Does.Not.Exist, "Changed properties recreate the bundle");
			var incrementalFiles = GetManagedBundleFiles ();
			if (stripStamp is not null) {
				Assert.That (stripStamp, Does.Exist, "Recopied native library is stripped");
				Assert.That (File.GetLastWriteTimeUtc (stripStamp), Is.GreaterThan (stripTime), "Property change reruns native library stripping");
				stripTime = File.GetLastWriteTimeUtc (stripStamp);
			}
			File.WriteAllText (markerPath, "Preserved when build properties do not change");

			DotNet.AssertBuild (projectPath, properties);
			Assert.That (markerPath, Does.Exist, "Unchanged properties preserve the bundle");
			Assert.That (GetManagedBundleFiles (), Is.EquivalentTo (incrementalFiles), "Unchanged linked build");
			if (stripStamp is not null)
				Assert.That (File.GetLastWriteTimeUtc (stripStamp), Is.EqualTo (stripTime), "Unchanged build skips native library stripping");

			properties [linkModeProperty] = unlinkedMode;
			DotNet.AssertBuild (projectPath, properties);
			Assert.That (markerPath, Does.Not.Exist, "Restoring unlinked mode recreates the bundle");
			Assert.That (GetManagedBundleFiles ().Keys.Select (Path.GetFileName).Distinct (), Is.EquivalentTo (unlinkedFiles.Keys.Select (Path.GetFileName).Distinct ()), "Restored unlinked assemblies");

			properties [linkModeProperty] = linkedMode;
			DotNet.AssertBuild (projectPath, properties);
			Assert.That (GetManagedBundleFiles (), Is.EquivalentTo (incrementalFiles), "Repeated link mode change");

			Clean (projectPath);
			DotNet.AssertBuild (projectPath, properties);
			var cleanFiles = GetManagedBundleFiles ();
			Assert.That (cleanFiles.Count, Is.LessThan (unlinkedFiles.Count), "Linking removes managed files");
			Assert.That (incrementalFiles, Is.EquivalentTo (cleanFiles), "Incremental and clean linked file names and sizes");

			Dictionary<string, long> GetManagedBundleFiles ()
			{
				var resourcesDirectory = GetResourcesDirectory (platform, appPath!);
				Assert.That (File.ReadAllText (Path.Combine (resourcesDirectory, "resource.txt")), Is.EqualTo ("Bundle resource"), "Bundle resource");
				Assert.That (Path.Combine (resourcesDirectory, "Main.storyboardc"), Does.Exist, "Compiled storyboard");
				Assert.That (GetInfoPListPath (platform, appPath!), Does.Exist, "App manifest");
				var frameworksDirectory = Path.Combine (appPath!, GetFrameworksRelativePath (platform));
				Assert.That (Path.Combine (frameworksDirectory, "FrameworksInRuntimesNativeDirectory1.framework"), Does.Exist, "Native framework");
				var assemblyDirectory = Path.Combine (appPath!, GetRelativeAssemblyDirectory (platform));
				return Directory.GetFiles (assemblyDirectory, "*", SearchOption.AllDirectories)
					.Where (v => Path.GetExtension (v) == ".dll" || Path.GetExtension (v) == ".pdb")
					.ToDictionary (v => Path.GetRelativePath (assemblyDirectory, v), v => new FileInfo (v).Length);
			}
		}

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
