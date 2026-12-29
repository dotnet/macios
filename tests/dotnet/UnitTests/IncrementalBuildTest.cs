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

			var executable = GetNativeExecutable (platform, appPath);
			File.Delete (executable);
			DotNet.AssertBuild (projectPath, universalProperties);
			Assert.That (executable, Does.Exist, "Rebuild restores deleted merged executable");
			Directory.Delete (appPath, true);
			DotNet.AssertBuild (projectPath, universalProperties);
			Assert.That (executable, Does.Exist, "Rebuild restores deleted merged bundle");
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
			AssertTargetNotExecuted (allTargets, "_ResetAppleBuild", "B");
		}

		[TestCase (ApplePlatform.iOS, "iossimulator-arm64")]
		[TestCase (ApplePlatform.TVOS, "tvossimulator-arm64")]
		[TestCase (ApplePlatform.MacCatalyst, "maccatalyst-arm64")]
		[TestCase (ApplePlatform.MacOSX, "osx-arm64")]
		[TestCase (ApplePlatform.MacOSX, "osx-arm64;osx-x64")]
		public void BuildInputChanges (ApplePlatform platform, string runtimeIdentifiers)
		{
			Configuration.IgnoreIfIgnoredPlatform (platform);
			Configuration.AssertRuntimeIdentifiersAvailable (platform, runtimeIdentifiers);

			var projectPath = GenerateProject (platform, TestName, runtimeIdentifiers, out var appPath);
			File.WriteAllText (Path.Combine (Path.GetDirectoryName (projectPath)!, "Main.cs"), "class MainClass { static int Main () => 0; }");
			File.WriteAllText (projectPath, File.ReadAllText (projectPath).Replace ("</Project>", """
					<ItemGroup>
						<PackageReference Include="Xamarin.Tests.FrameworksInRuntimesNativeDirectory" Version="1.0.0" Condition="'$(ReferenceFrameworkPackage)' == 'true'" />
					</ItemGroup>
				</Project>
				"""));
			var properties = GetDefaultProperties (runtimeIdentifiers);
			var linkModeProperty = platform == ApplePlatform.MacOSX ? "LinkMode" : "MtouchLink";
			properties [linkModeProperty] = "None";
			properties ["ReferenceFrameworkPackage"] = "true";
			DotNet.AssertBuild (projectPath, properties);

			var rv = DotNet.AssertBuild (projectPath, properties);
			AssertTargetNotExecuted (BinLog.GetAllTargets (rv.BinLogPath), "_ResetAppleBuild", "Unchanged build");

			var markerPath = Path.Combine (GetResourcesDirectory (platform, appPath!), "marker.txt");
			File.WriteAllText (markerPath, "Deleted when a build input changes");
			properties [linkModeProperty] = "SdkOnly";
			rv = DotNet.AssertBuild (projectPath, properties);
			AssertTargetExecuted (BinLog.GetAllTargets (rv.BinLogPath), "_ResetAppleBuild", "Link mode change");
			Assert.That (markerPath, Does.Not.Exist, "Link mode change");

			properties.Remove ("ReferenceFrameworkPackage");
			rv = DotNet.AssertBuild (projectPath, properties);
			AssertTargetExecuted (BinLog.GetAllTargets (rv.BinLogPath), "_ResetAppleBuild", "Removed package");
			Assert.That (Path.Combine (appPath!, GetFrameworksRelativePath (platform), "FrameworksInRuntimesNativeDirectory1.framework"), Does.Not.Exist, "Framework from the removed package");
			var incrementalFiles = GetAppFiles ();

			Clean (projectPath);
			DotNet.AssertBuild (projectPath, properties);
			Assert.That (GetAppFiles (), Is.EquivalentTo (incrementalFiles), "Same files as a clean build");

			string [] GetAppFiles ()
			{
				return Directory.GetFiles (appPath!, "*", SearchOption.AllDirectories).Select (v => Path.GetRelativePath (appPath!, v)).ToArray ();
			}
		}

		[TestCase (ApplePlatform.iOS, "iossimulator-arm64")]
		[TestCase (ApplePlatform.MacOSX, "osx-arm64")]
		public void PackageVersionChange (ApplePlatform platform, string runtimeIdentifiers)
		{
			Configuration.IgnoreIfIgnoredPlatform (platform);
			Configuration.AssertRuntimeIdentifiersAvailable (platform, runtimeIdentifiers);

			var projectPath = GenerateProject (platform, TestName, runtimeIdentifiers, out var appPath);
			File.WriteAllText (Path.Combine (Path.GetDirectoryName (projectPath)!, "Main.cs"), "class MainClass { static int Main () { System.Console.WriteLine (Newtonsoft.Json.JsonConvert.True); return 0; } }");
			File.WriteAllText (projectPath, File.ReadAllText (projectPath).Replace ("</Project>", """
					<ItemGroup>
						<PackageReference Include="Newtonsoft.Json" Version="$(NewtonsoftJsonVersion)" />
					</ItemGroup>
				</Project>
				"""));
			var properties = GetDefaultProperties (runtimeIdentifiers);
			var assemblyPath = Path.Combine (appPath!, GetRelativeAssemblyDirectory (platform), "Newtonsoft.Json.dll");

			foreach (var version in new [] { "13.0.1", "13.0.4", "13.0.1" }) {
				properties ["NewtonsoftJsonVersion"] = version;
				DotNet.AssertBuild (projectPath, properties);
				Assert.That (System.Diagnostics.FileVersionInfo.GetVersionInfo (assemblyPath).FileVersion, Does.StartWith (version + "."), version);
				// Make the assembly in the app bundle newer than the one in the next package, like after the package downgrade in https://github.com/dotnet/macios/issues/27044.
				File.SetLastWriteTimeUtc (assemblyPath, DateTime.UtcNow);
			}
		}

		[TestCase (ApplePlatform.iOS, "iossimulator-arm64")]
		public void FailedBuildAfterBuildInputChange (ApplePlatform platform, string runtimeIdentifiers)
		{
			Configuration.IgnoreIfIgnoredPlatform (platform);
			Configuration.AssertRuntimeIdentifiersAvailable (platform, runtimeIdentifiers);

			var projectPath = GenerateProject (platform, TestName, runtimeIdentifiers, out _);
			File.WriteAllText (Path.Combine (Path.GetDirectoryName (projectPath)!, "Main.cs"), "class MainClass { static int Main () => 0; }");
			File.WriteAllText (projectPath, File.ReadAllText (projectPath).Replace ("</Project>", """
					<Target Name="FailBuild" BeforeTargets="_CreateAppBundle" Condition="'$(FailBuild)' == 'true'">
						<Error Text="Intentional failure." />
					</Target>
					<Target Name="FailReset" BeforeTargets="_CleanAppleFileWrites" Condition="'$(FailReset)' == 'true'">
						<Error Text="Intentional failure while resetting the build." />
					</Target>
				</Project>
				"""));
			var properties = GetDefaultProperties (runtimeIdentifiers);
			properties ["MtouchLink"] = "None";
			properties ["FailBuild"] = "true";
			DotNet.AssertBuildFailure (projectPath, properties);

			// A failed build doesn't make the next build start over, unless the inputs change.
			var rv = DotNet.AssertBuildFailure (projectPath, properties);
			AssertTargetNotExecuted (BinLog.GetAllTargets (rv.BinLogPath), "_ResetAppleBuild", "After a failed first build");

			// A reset that doesn't finish makes the next build start over, even if the inputs changed back.
			properties ["MtouchLink"] = "SdkOnly";
			properties ["FailReset"] = "true";
			DotNet.AssertBuildFailure (projectPath, properties);
			properties ["MtouchLink"] = "None";
			properties.Remove ("FailReset");
			rv = DotNet.AssertBuildFailure (projectPath, properties);
			AssertTargetExecuted (BinLog.GetAllTargets (rv.BinLogPath), "_ResetAppleBuild", "After an unfinished reset");

			rv = DotNet.AssertBuildFailure (projectPath, properties);
			AssertTargetNotExecuted (BinLog.GetAllTargets (rv.BinLogPath), "_ResetAppleBuild", "After a failed build that started over");

			properties ["MtouchLink"] = "SdkOnly";
			properties.Remove ("FailBuild");
			rv = DotNet.AssertBuild (projectPath, properties);
			AssertTargetExecuted (BinLog.GetAllTargets (rv.BinLogPath), "_ResetAppleBuild", "Link mode change");
		}

		[TestCase (ApplePlatform.iOS, "iossimulator-arm64")]
		public void ResetTurnedOffAndOn (ApplePlatform platform, string runtimeIdentifiers)
		{
			Configuration.IgnoreIfIgnoredPlatform (platform);
			Configuration.AssertRuntimeIdentifiersAvailable (platform, runtimeIdentifiers);

			var projectPath = GenerateProject (platform, TestName, runtimeIdentifiers, out _);
			File.WriteAllText (Path.Combine (Path.GetDirectoryName (projectPath)!, "Main.cs"), "class MainClass { static int Main () => 0; }");
			var properties = GetDefaultProperties (runtimeIdentifiers);
			properties ["MtouchLink"] = "None";
			DotNet.AssertBuild (projectPath, properties);

			// The output can stop matching the saved inputs while resets are turned off.
			properties ["ResetBuildOnInputChange"] = "false";
			DotNet.AssertBuild (projectPath, properties);

			properties.Remove ("ResetBuildOnInputChange");
			var rv = DotNet.AssertBuild (projectPath, properties);
			AssertTargetExecuted (BinLog.GetAllTargets (rv.BinLogPath), "_ResetAppleBuild", "Turned back on");
		}

		[TestCase (ApplePlatform.iOS, "iossimulator-arm64")]
		public void KilledBuild (ApplePlatform platform, string runtimeIdentifiers)
		{
			Configuration.IgnoreIfIgnoredPlatform (platform);
			Configuration.AssertRuntimeIdentifiersAvailable (platform, runtimeIdentifiers);

			var projectPath = GenerateProject (platform, TestName, runtimeIdentifiers, out _);
			File.WriteAllText (Path.Combine (Path.GetDirectoryName (projectPath)!, "Main.cs"), "class MainClass { static int Main () => 0; }");
			File.WriteAllText (projectPath, File.ReadAllText (projectPath).Replace ("</Project>", """
					<Target Name="FailReset" BeforeTargets="_CleanAppleFileWrites" Condition="'$(KillReset)' == 'true'">
						<Error Text="Intentional failure while resetting the build." />
					</Target>
					<Target Name="SkipRecordingFileWrites" BeforeTargets="_RecordAppleFileWrites" Condition="'$(KillReset)' == 'true'">
						<Error Text="Intentional failure, so that the list of written files isn't recorded, like when a build is killed." />
					</Target>
				</Project>
				"""));
			var properties = GetDefaultProperties (runtimeIdentifiers);
			properties ["MtouchLink"] = "None";
			DotNet.AssertBuild (projectPath, properties);

			// A build that's killed doesn't save the list of the files it created.
			var fileListPath = Path.Combine (GetObjDir (projectPath, platform, runtimeIdentifiers), Path.GetFileName (projectPath) + ".AppleFileListAbsolute.txt");
			Assert.That (fileListPath, Does.Exist, "File list");
			File.Delete (fileListPath);

			// A reset that's killed makes the next build start over, even if the inputs changed back.
			properties ["MtouchLink"] = "SdkOnly";
			properties ["KillReset"] = "true";
			DotNet.AssertBuildFailure (projectPath, properties);
			properties ["MtouchLink"] = "None";
			properties.Remove ("KillReset");
			var rv = DotNet.AssertBuild (projectPath, properties);
			var allTargets = BinLog.GetAllTargets (rv.BinLogPath);
			AssertTargetExecuted (allTargets, "_ResetAppleBuild", "After a killed reset");
			// The reset deletes the files in the managed build's list too.
			AssertTargetExecuted (allTargets, "CoreCompile", "After a killed reset");
		}

		[TestCase (ApplePlatform.iOS, "iossimulator-arm64")]
		public void XcodeChange (ApplePlatform platform, string runtimeIdentifiers)
		{
			Configuration.IgnoreIfIgnoredPlatform (platform);
			Configuration.AssertRuntimeIdentifiersAvailable (platform, runtimeIdentifiers);

			var projectPath = GetProjectPath ("AppWithResources", runtimeIdentifiers: runtimeIdentifiers, platform: platform, out _);
			Clean (projectPath);
			var properties = GetDefaultProperties (runtimeIdentifiers);
			DotNet.AssertBuild (projectPath, properties);

			// Pretend that the previous build used a different Xcode.
			var buildInputsPath = Path.Combine (GetObjDir (projectPath, platform, runtimeIdentifiers), "build-inputs.txt");
			File.WriteAllLines (buildInputsPath, File.ReadAllLines (buildInputsPath).Select (v => v.StartsWith ("XcodeVersion=", StringComparison.Ordinal) ? "XcodeVersion=1.0" : v));

			var rv = DotNet.AssertBuild (projectPath, properties);
			var allTargets = BinLog.GetAllTargets (rv.BinLogPath);
			AssertTargetExecuted (allTargets, "_CoreCompileImageAssets", "Asset catalogs");
			AssertTargetExecuted (allTargets, "_CoreCompileInterfaceDefinitions", "Storyboards");
		}
	}
}
