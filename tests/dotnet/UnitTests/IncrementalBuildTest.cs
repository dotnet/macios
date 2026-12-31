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

		[Test]
		[TestCase (ApplePlatform.iOS, "iossimulator-arm64", "SdkOnly", "Debug", false)]
		[TestCase (ApplePlatform.iOS, "iossimulator-arm64", "None", "Debug", false)]
		[TestCase (ApplePlatform.MacCatalyst, "maccatalyst-arm64", "SdkOnly", "Debug", false)]
		[TestCase (ApplePlatform.MacCatalyst, "maccatalyst-arm64", "None", "Debug", false)]
		[TestCase (ApplePlatform.MacCatalyst, "maccatalyst-arm64", "None", "Debug", false, false)]
		[TestCase (ApplePlatform.MacCatalyst, "maccatalyst-arm64", "Full", "Release", false)]
		[TestCase (ApplePlatform.MacCatalyst, "maccatalyst-arm64", "Full", "Release", true)]
		public void PackageVersionDowngradeAndUpgrade (ApplePlatform platform, string runtimeIdentifiers, string linkMode, string configuration, bool publishAot, bool publishReadyToRun = true)
		{
			PackageVersionDowngradeAndUpgradeImpl (platform, runtimeIdentifiers, linkMode, configuration, publishAot, publishReadyToRun: publishReadyToRun);
		}

		[Test]
		[Category ("RemoteWindows")]
		[TestCase (ApplePlatform.iOS, "iossimulator-arm64", "None", "Debug", false)]
		public void PackageVersionDowngradeAndUpgradeOnRemoteWindows (ApplePlatform platform, string runtimeIdentifiers, string linkMode, string configuration, bool publishAot)
		{
			Configuration.IgnoreIfNotOnWindows ();
			PackageVersionDowngradeAndUpgradeImpl (platform, runtimeIdentifiers, linkMode, configuration, publishAot, isRemoteWindows: true);
		}

		void PackageVersionDowngradeAndUpgradeImpl (ApplePlatform platform, string runtimeIdentifiers, string linkMode, string configuration, bool publishAot, bool isRemoteWindows = false, bool publishReadyToRun = true)
		{
			Configuration.IgnoreIfIgnoredPlatform (platform);
			Configuration.AssertRuntimeIdentifiersAvailable (platform, runtimeIdentifiers);

			var projectPath = GenerateProject (platform, TestName, runtimeIdentifiers, out _);
			var appPath = GetAppPath (projectPath, platform, runtimeIdentifiers, configuration);
			if (isRemoteWindows) {
				var binDir = GetBinDir (projectPath, platform, runtimeIdentifiers, configuration);
				appPath = Path.Combine (binDir, "AppBundle", Path.GetFileName (appPath));
			}
			var projectDir = Path.GetDirectoryName (projectPath) ?? throw new InvalidOperationException ($"Could not get directory name for '{projectPath}'.");
			var mainFile = Path.Combine (projectDir, "Main.cs");
			var appConfigFile = Path.Combine (projectDir, "app.config");
			var linkModeProperty = platform == ApplePlatform.MacOSX ? "LinkMode" : "MtouchLink";

			var projectContents = File.ReadAllText (projectPath);
			projectContents = projectContents.Replace (
				"</Project>",
				"""
					<ItemGroup Condition="'$(NewtonsoftVersion)' != ''">
						<PackageReference Include="Newtonsoft.Json" Version="$(NewtonsoftVersion)" />
					</ItemGroup>
				</Project>
				""");
			File.WriteAllText (projectPath, projectContents);
			File.WriteAllText (appConfigFile, "<configuration><appSettings><add key=\"version\" value=\"13.0.4\" /></appSettings></configuration>");

			File.WriteAllText (mainFile, """
				using System;
				using System.Reflection;
				using Foundation;

				class MainClass {
					static int Main (string [] args)
					{
						GC.KeepAlive (typeof (NSObject));
						var version = typeof (Newtonsoft.Json.JsonConvert)
							.Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute> ()?
							.InformationalVersion ?? "unknown";
						Console.WriteLine ($"Newtonsoft.Json={version}");
						Console.WriteLine (Environment.GetEnvironmentVariable ("MAGIC_WORD"));
						return args.Length;
					}
				}
				""");

			var properties = GetDefaultProperties (runtimeIdentifiers);
			properties ["Configuration"] = configuration;
			properties ["SuppressTrimAnalysisWarnings"] = "true";
			properties ["SuppressAotAnalysisWarnings"] = "true";
			if (isRemoteWindows)
				properties ["CopyAppBundle"] = "true";
			if (!publishReadyToRun)
				properties ["PublishReadyToRun"] = "false";
			if (publishAot) {
				properties ["PublishAot"] = "true";
				properties ["CreatePackage"] = "false";
			} else {
				properties [linkModeProperty] = linkMode;
			}

			ExecutionResult BuildOrPublish () => publishAot
				? DotNet.AssertPublish (projectPath, properties)
				: DotNet.AssertBuild (projectPath, properties);

			var expectCompilerTarget = publishAot || publishReadyToRun;
			var compilerTarget = publishAot ? "IlcCompile" : "_CreateR2RImages";
			var checkCodesignStamp = !isRemoteWindows && !publishReadyToRun;
			var bundledAssemblyPath = Path.Combine (appPath, GetRelativeAssemblyDirectory (platform), "Newtonsoft.Json.dll");
			var appExecutable = GetNativeExecutable (platform, appPath);
			var codesignStampPath = Path.Combine (GetObjDir (projectPath, platform, runtimeIdentifiers, configuration), "codesign", Path.GetFileName (appPath), ".stampfile");
			var codesignStampTime = DateTime.MinValue;

			// 1. Build/publish with newer package version (13.0.4)
			properties ["NewtonsoftVersion"] = "13.0.4";
			var rv = BuildOrPublish ();
			var allTargets = BinLog.GetAllTargets (rv.BinLogPath);
			if (expectCompilerTarget)
				AssertTargetExecuted (allTargets, compilerTarget, "Initial 13.0.4 compilation");
			else
				AssertTargetNotExecuted (allTargets, compilerTarget, "Initial 13.0.4 compilation");
			if (!publishAot)
				Assert.That (GetAssemblyFileVersion (bundledAssemblyPath), Does.StartWith ("13.0.4"), "Initial 13.0.4 bundle version");
			if (checkCodesignStamp) {
				Assert.That (codesignStampPath, Does.Exist, "Initial 13.0.4 codesign stamp");
				codesignStampTime = File.GetLastWriteTimeUtc (codesignStampPath);
			}
			if (CanExecute (platform, runtimeIdentifiers)) {
				var output = ExecuteWithMagicWordAndAssert (platform, runtimeIdentifiers, appExecutable);
				Assert.That (output, Does.Contain ("Newtonsoft.Json=13.0.4"), "Initial 13.0.4 runtime version");
			}

			// 2. Downgrade to older package version (13.0.1) without cleaning
			properties ["NewtonsoftVersion"] = "13.0.1";
			rv = BuildOrPublish ();
			allTargets = BinLog.GetAllTargets (rv.BinLogPath);
			if (expectCompilerTarget)
				AssertTargetExecuted (allTargets, compilerTarget, "Downgraded 13.0.1 compilation");
			else
				AssertTargetNotExecuted (allTargets, compilerTarget, "Downgraded 13.0.1 compilation");
			if (!publishAot)
				Assert.That (GetAssemblyFileVersion (bundledAssemblyPath), Does.StartWith ("13.0.1"), "Downgraded 13.0.1 bundle version");
			if (checkCodesignStamp) {
				var downgradedStampTime = File.GetLastWriteTimeUtc (codesignStampPath);
				Assert.That (downgradedStampTime, Is.GreaterThan (codesignStampTime), "Downgraded 13.0.1 re-signed bundle");
				codesignStampTime = downgradedStampTime;
			}
			if (CanExecute (platform, runtimeIdentifiers)) {
				var output = ExecuteWithMagicWordAndAssert (platform, runtimeIdentifiers, appExecutable);
				Assert.That (output, Does.Contain ("Newtonsoft.Json=13.0.1"), "Downgraded 13.0.1 runtime version");
			}

			// 3. Upgrade back to newer package version (13.0.4) without cleaning
			properties ["NewtonsoftVersion"] = "13.0.4";
			rv = BuildOrPublish ();
			allTargets = BinLog.GetAllTargets (rv.BinLogPath);
			if (expectCompilerTarget)
				AssertTargetExecuted (allTargets, compilerTarget, "Upgraded 13.0.4 compilation");
			else
				AssertTargetNotExecuted (allTargets, compilerTarget, "Upgraded 13.0.4 compilation");
			if (!publishAot)
				Assert.That (GetAssemblyFileVersion (bundledAssemblyPath), Does.StartWith ("13.0.4"), "Upgraded 13.0.4 bundle version");
			if (checkCodesignStamp) {
				var upgradedStampTime = File.GetLastWriteTimeUtc (codesignStampPath);
				Assert.That (upgradedStampTime, Is.GreaterThan (codesignStampTime), "Upgraded 13.0.4 re-signed bundle");
				codesignStampTime = upgradedStampTime;
			}
			if (CanExecute (platform, runtimeIdentifiers)) {
				var output = ExecuteWithMagicWordAndAssert (platform, runtimeIdentifiers, appExecutable);
				Assert.That (output, Does.Contain ("Newtonsoft.Json=13.0.4"), "Upgraded 13.0.4 runtime version");
			}

			// 4. Rebuild/republish without changing anything and verify compilation and codesigning are skipped
			rv = BuildOrPublish ();
			allTargets = BinLog.GetAllTargets (rv.BinLogPath);
			AssertTargetNotExecuted (allTargets, compilerTarget, "Unchanged 13.0.4 compilation");
			if (checkCodesignStamp)
				Assert.That (File.GetLastWriteTimeUtc (codesignStampPath), Is.EqualTo (codesignStampTime), "Unchanged 13.0.4 build skips codesigning");

			// 5. Replace app.config with an older-timestamp file and verify IfDifferent invalidates the codesign stamp even when no other target runs
			if (checkCodesignStamp && !publishAot && platform == ApplePlatform.MacCatalyst && linkMode == "None") {
				File.WriteAllText (appConfigFile, "<configuration/>");
				File.SetLastWriteTimeUtc (appConfigFile, new DateTime (2021, 3, 17, 0, 0, 0, DateTimeKind.Utc));
				rv = BuildOrPublish ();
				allTargets = BinLog.GetAllTargets (rv.BinLogPath);
				AssertTargetNotExecuted (allTargets, compilerTarget, "Older-timestamp config replacement skips compilation");
				var configStampTime = File.GetLastWriteTimeUtc (codesignStampPath);
				Assert.That (configStampTime, Is.GreaterThan (codesignStampTime), "Older-timestamp config replacement re-signs bundle");
			}
		}

		static string GetAssemblyFileVersion (string assemblyPath)
		{
			Assert.That (assemblyPath, Does.Exist, "Bundled assembly exists");
			using var ad = Mono.Cecil.AssemblyDefinition.ReadAssembly (assemblyPath);
			var attr = ad.CustomAttributes.FirstOrDefault (a => a.AttributeType.FullName == "System.Reflection.AssemblyInformationalVersionAttribute");
			return attr?.ConstructorArguments [0].Value as string ?? "";
		}
	}
}
