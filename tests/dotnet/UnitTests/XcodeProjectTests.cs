using System;
using System.Linq;
using System.Text;

using NUnit.Framework;

using Microsoft.Build.Logging.StructuredLogger;

namespace Xamarin.Tests {
	public class XcodeProjectTests : TestBaseClass {

		readonly string XCodeTestProjectDir = Path.Combine (Configuration.SourceRoot, "tests", "common", "TestProjects", "Xcode");

		const string SwiftApiDefinition = @"
using Foundation;
namespace XcProjBinding;
[BaseType (typeof(NSObject))]
interface SwiftBindTest {
	[Static,Export (""getStringWithMyString:"")]
	string GetString (string myString);
}";

		void AddXcodeProjectItem (string project, string path, Dictionary<string, string> metadata)
		{
			string xcProjItem = $@"
<ItemGroup>
  <XcodeProject Include=""{path}"">
    {string.Join ("\n", metadata.Select (v => $"<{v.Key}>{v.Value}</{v.Key}>"))}
  </XcodeProject>
</ItemGroup>
";
			var existingProjContent = File.ReadAllText (project);
			var newProjContent = existingProjContent.Replace ("</Project>", xcProjItem + "</Project>");
			File.WriteAllText (project, newProjContent);
		}

		bool UsesCompressedXcodeBindingResourcePackage (ApplePlatform platform, string mode = "auto")
		{
			if (OperatingSystem.IsWindows () && string.Equals (mode, "auto", StringComparison.OrdinalIgnoreCase))
				return false;
			return UsesCompressedBindingResourcePackage (platform, mode);
		}

		void AssertXcFrameworkOutput (ApplePlatform platform, string testDir, string xcodeProjName, string config = "Debug", string mode = "auto")
		{
			var frameworkName = $"{xcodeProjName}{platform.AsString ()}.xcframework";
			if (!UsesCompressedXcodeBindingResourcePackage (platform, mode)) {
				var expectedXcodeFxOutput = Path.Combine (testDir, "bin", config, platform.ToFramework (), $"{TestName}.resources", frameworkName + (OperatingSystem.IsWindows () ? ".zip" : ""));
				Assert.That (expectedXcodeFxOutput, Does.Exist, $"Expected xcframework output '{expectedXcodeFxOutput}' did not exist.");
			} else {
				var resourcesZip = Path.Combine (testDir, "bin", config, platform.ToFramework (), $"{TestName}.resources.zip");
				if (OperatingSystem.IsWindows ()) {
					Assert.That (ZipHelpers.ListInnerZip (resourcesZip, frameworkName + ".zip"), Does.Contain (Path.Combine (frameworkName, "Info.plist")), $"Expected zipped xcframework output was not found in '{resourcesZip}'.");
				} else {
					Assert.That (ZipHelpers.List (resourcesZip, '/'), Does.Contain ($"{frameworkName}/Info.plist"), $"Expected xcframework output was not found in '{resourcesZip}'.");
				}
			}
		}


		[Test]
		[TestCase ("Debug", "iossimulator-arm64", false)]
		[TestCase ("Release", "ios-arm64", false)]
		[TestCase ("Debug", "iossimulator-arm64", true)]
		[TestCase ("Release", "ios-arm64", true)]
		public void BuildAppiOS (string projConfig, string rid, bool useBinding)
		{
			var platform = ApplePlatform.iOS;
			Configuration.IgnoreIfIgnoredPlatform (platform);

			var testDir = Cache.CreateTemporaryDirectory (TestName);
			var proj = Path.Combine (testDir, $"{TestName}.csproj");
			DotNet.AssertNew (testDir, "ios");
			var xcodeConsumer = proj;
			if (useBinding) {
				var bindingDir = Path.Combine (testDir, "Binding");
				DotNet.AssertNew (bindingDir, "iosbinding");
				xcodeConsumer = Path.Combine (bindingDir, "Binding.csproj");
				File.WriteAllText (Path.Combine (bindingDir, "ApiDefinition.cs"), SwiftApiDefinition);
				var appDelegate = Path.Combine (testDir, "AppDelegate.cs");
				File.WriteAllText (appDelegate, File.ReadAllText (appDelegate).Replace ("return true;", @"Console.WriteLine (XcProjBinding.SwiftBindTest.GetString (""test"")); return true;"));
				var content = File.ReadAllText (proj).Replace ("</Project>", @"<ItemGroup>
  <Compile Remove=""Binding/**/*.cs"" />
  <ProjectReference Include=""Binding/Binding.csproj"" />
</ItemGroup>
</Project>");
				File.WriteAllText (proj, content);
			}

			var xcodeProjName = "TemplateFx";
			var xcodeProjDirSrc = Path.Combine (XCodeTestProjectDir, xcodeProjName);
			var xcodeProjDirDest = Cache.CreateTemporaryDirectory ($"{TestName}XcProj");
			FileHelpers.CopyDirectory (xcodeProjDirSrc, xcodeProjDirDest);
			AddXcodeProjectItem (xcodeConsumer, Path.Combine (xcodeProjDirDest, $"{xcodeProjName}.xcodeproj"),
				new Dictionary<string, string> {
					{ "SchemeName", xcodeProjName },
				});

			var projProps = GetDefaultProperties (runtimeIdentifiers: rid);
			projProps ["Configuration"] = projConfig;
			DotNet.AssertBuild (proj, properties: projProps);
			var appDir = Path.Combine (testDir, "bin", projConfig, platform.ToFramework (), rid, $"{TestName}.app");
			Assert.That (appDir, Does.Exist, $"Expected app dir '{appDir}' did not exist.");
			var appContent = Directory.GetFiles (appDir, "*", SearchOption.AllDirectories);
			foreach (var framework in new [] { xcodeProjName, "DynamicDependency" }) {
				var expectedAppOutput = Path.Combine (appDir, "Frameworks", $"{framework}.framework", "Info.plist");
				Assert.That (appContent, Does.Contain (expectedAppOutput), $"Expected framework output '{expectedAppOutput}' did not exist.");
			}

		}

		[Test]
		[TestCase ("Release", "Release", false)]
		[TestCase ("Debug", "Release", true)]
		[TestCase ("Release", "Debug", true)]
		public void BuildBindingiOS (string projConfig, string fxConfig, bool createNativeReference)
		{
			var platform = ApplePlatform.iOS;
			Configuration.IgnoreIfIgnoredPlatform (platform);

			var testDir = Cache.CreateTemporaryDirectory (TestName);
			var proj = Path.Combine (testDir, $"{TestName}.csproj");
			DotNet.AssertNew (testDir, "iosbinding");

			var xcodeProjName = "TemplateFx";
			var xcodeProjDirSrc = Path.Combine (XCodeTestProjectDir, xcodeProjName);
			var xcodeProjDirDest = Cache.CreateTemporaryDirectory ($"{TestName}XcProj");
			FileHelpers.CopyDirectory (xcodeProjDirSrc, xcodeProjDirDest);
			AddXcodeProjectItem (proj, Path.Combine (xcodeProjDirDest, $"{xcodeProjName}.xcodeproj"),
				new Dictionary<string, string> {
					{ "Configuration", fxConfig },
					{ "CreateNativeReference", createNativeReference.ToString () },
					{ "SchemeName", xcodeProjName },
				});

			var projProps = GetDefaultProperties ();
			projProps ["Configuration"] = projConfig;
			DotNet.AssertBuild (proj, properties: projProps);
			string expectedXcodeFxOutput;
			if (UsesCompressedXcodeBindingResourcePackage (platform)) {
				expectedXcodeFxOutput = Path.Combine (testDir, "bin", projConfig, platform.ToFramework (), $"{TestName}.resources.zip");
			} else {
				expectedXcodeFxOutput = Path.Combine (testDir, "bin", projConfig, platform.ToFramework (), $"{TestName}.resources", $"{xcodeProjName}{platform.AsString ()}.xcframework" + (OperatingSystem.IsWindows () ? ".zip" : ""));
			}
			Assert.That (expectedXcodeFxOutput, createNativeReference ? Does.Exist : Does.Not.Exist, $"Expected xcframework output '{expectedXcodeFxOutput}' to exist when CreateNativeReference=true.");
			if (createNativeReference)
				AssertXcFrameworkOutput (platform, testDir, "DynamicDependency", projConfig);
		}

		[Test]
		[Category ("RemoteWindows")]
		public void BuildBindingFromWindows ()
		{
			Configuration.IgnoreIfNotOnWindows ();
			Configuration.IgnoreIfIgnoredPlatform (ApplePlatform.iOS);

			var testDir = Cache.CreateTemporaryDirectory (TestName);
			var proj = Path.Combine (testDir, $"{TestName}.csproj");
			DotNet.AssertNew (testDir, "iosbinding");
			File.WriteAllText (Path.Combine (testDir, "ApiDefinition.cs"), """
				using Foundation;
				namespace RemoteXcodeBinding;
				[BaseType (typeof (NSObject))]
				interface SwiftBindTest {
					[Static, Export ("getStringWithMyString:")]
					string GetString (string myString);
				}
				""");

			var xcodeProjName = "TemplateFx";
			var xcodeProjDir = Path.Combine (testDir, "Xcode project");
			FileHelpers.CopyDirectory (Path.Combine (XCodeTestProjectDir, xcodeProjName), xcodeProjDir);
			var synchronizedDirectory = Path.Combine (xcodeProjDir, "SynchronizedSources");
			Directory.CreateDirectory (synchronizedDirectory);
			var synchronizedSource = Path.Combine (synchronizedDirectory, "Original.m");
			File.WriteAllText (synchronizedSource, "void RemoteNativeSource (void) {}\n");
			var projectFile = Path.Combine (xcodeProjDir, $"{xcodeProjName}.xcodeproj", "project.pbxproj");
			var projectContents = File.ReadAllText (projectFile)
				.Replace ("/* Begin PBXGroup section */", "ABCDEF012345678901234567 = { isa = PBXFileSystemSynchronizedRootGroup; path = SynchronizedSources; sourceTree = \"<group>\"; };\n/* Begin PBXGroup section */")
				.Replace ("D01A22F02C9CBF9C0090773D /* Products */,", "ABCDEF012345678901234567,\nD01A22F02C9CBF9C0090773D /* Products */,")
				.Replace ("buildRules = (", "fileSystemSynchronizedGroups = (ABCDEF012345678901234567);\nbuildRules = (");
			File.WriteAllText (projectFile, projectContents);
			AddXcodeProjectItem (proj, Path.Combine ("Xcode project", $"{xcodeProjName}.xcodeproj"),
				new Dictionary<string, string> {
					{ "SchemeName", xcodeProjName },
				});

			var properties = GetDefaultProperties (includeRemoteProperties: true);
			properties ["CompressBindingResourcePackage"] = "true";
			var rv = DotNet.AssertBuild (proj, properties);
			AssertTargetExecuted (BinLog.GetAllTargets (rv.BinLogPath), "_BuildXcodeProjects", "Initial Xcode build");
			AssertXcFrameworkOutput (ApplePlatform.iOS, testDir, xcodeProjName, mode: "true");
			AssertXcFrameworkOutput (ApplePlatform.iOS, testDir, "DynamicDependency", mode: "true");
			var resourcePackage = Path.Combine (testDir, "bin", "Debug", ApplePlatform.iOS.ToFramework (), $"{TestName}.resources.zip");
			using (var archive = System.IO.Compression.ZipFile.OpenRead (resourcePackage)) {
				var frameworkZip = archive.GetEntry ($"{xcodeProjName}{ApplePlatform.iOS.AsString ()}.xcframework.zip")
					?? throw new AssertionException ("Zipped XCFramework was not packaged on Windows.");
				using var frameworkStream = frameworkZip.Open ();
				using var framework = new System.IO.Compression.ZipArchive (frameworkStream, System.IO.Compression.ZipArchiveMode.Read);
				var binary = framework.GetEntry ($"{xcodeProjName}{ApplePlatform.iOS.AsString ()}.xcframework/ios-arm64/{xcodeProjName}.framework/{xcodeProjName}");
				Assert.That (binary, Is.Not.Null, "Framework binary copied back to Windows");
				Assert.That (binary?.Length, Is.GreaterThan (0), "Framework binary must not be an empty placeholder");
			}

			rv = DotNet.AssertBuild (proj, properties);
			AssertTargetNotExecuted (BinLog.GetAllTargets (rv.BinLogPath), "_BuildXcodeProjects", "Unchanged Xcode project");
			AssertXcFrameworkOutput (ApplePlatform.iOS, testDir, xcodeProjName, mode: "true");

			var copiedFramework = Directory.GetFiles (Path.Combine (testDir, "obj"), $"{xcodeProjName}{ApplePlatform.iOS.AsString ()}.xcframework.zip", SearchOption.AllDirectories).Single ();
			File.Delete (copiedFramework);
			rv = DotNet.AssertBuild (proj, properties);
			AssertTargetExecuted (BinLog.GetAllTargets (rv.BinLogPath), "_BuildXcodeProjects", "Missing copied XCFramework");
			Assert.That (copiedFramework, Does.Exist, "Copied XCFramework restored");

			File.AppendAllText (Path.Combine (testDir, "ApiDefinition.cs"), "\n");
			rv = DotNet.AssertBuild (proj, properties);
			var bindingTargets = BinLog.GetAllTargets (rv.BinLogPath);
			AssertTargetNotExecuted (bindingTargets, "_BuildXcodeProjects", "Changed binding source");
			AssertTargetExecuted (bindingTargets, "_CreateBindingResourcePackage", "Changed binding source resources");
			AssertXcFrameworkOutput (ApplePlatform.iOS, testDir, xcodeProjName, mode: "true");

			var source = Directory.GetFiles (xcodeProjDir, "*.swift", SearchOption.AllDirectories).First ();
			File.AppendAllText (source, "\n");
			rv = DotNet.AssertBuild (proj, properties);
			var targets = BinLog.GetAllTargets (rv.BinLogPath);
			AssertTargetExecuted (targets, "_BuildXcodeProjects", "Changed Xcode source");
			AssertTargetExecuted (targets, "_CreateBindingResourcePackage", "Changed binding resources");
			AssertXcFrameworkOutput (ApplePlatform.iOS, testDir, xcodeProjName, mode: "true");

			File.AppendAllText (synchronizedSource, "\n");
			rv = DotNet.AssertBuild (proj, properties);
			AssertTargetExecuted (BinLog.GetAllTargets (rv.BinLogPath), "_BuildXcodeProjects", "Changed Objective-C source");

			var renamedSource = Path.Combine (synchronizedDirectory, "Renamed.m");
			File.Move (synchronizedSource, renamedSource);
			rv = DotNet.AssertBuild (proj, properties);
			AssertTargetExecuted (BinLog.GetAllTargets (rv.BinLogPath), "_BuildXcodeProjects", "Renamed synchronized source");
			AssertXcFrameworkOutput (ApplePlatform.iOS, testDir, xcodeProjName, mode: "true");

			File.Delete (renamedSource);
			rv = DotNet.AssertBuild (proj, properties);
			AssertTargetExecuted (BinLog.GetAllTargets (rv.BinLogPath), "_BuildXcodeProjects", "Deleted synchronized source");
			AssertXcFrameworkOutput (ApplePlatform.iOS, testDir, xcodeProjName, mode: "true");

			var appParentDir = Cache.CreateTemporaryDirectory ($"{TestName}App");
			DotNet.AssertNew (appParentDir, "ios", name: "Consumer");
			var appDir = Path.Combine (appParentDir, "Consumer");
			var appProject = Path.Combine (appDir, "Consumer.csproj");
			var assembly = Path.Combine (testDir, "bin", "Debug", ApplePlatform.iOS.ToFramework (), $"{TestName}.dll");
			File.WriteAllText (appProject, File.ReadAllText (appProject).Replace ("</Project>", $"""
				<ItemGroup>
				  <Reference Include="{TestName}">
				    <HintPath>{assembly}</HintPath>
				  </Reference>
				</ItemGroup>
				<Target Name="CopyConsumerBundle" AfterTargets="Codesign" Condition="'$(IsMacEnabled)' == 'true'">
				  <Zip
				      SessionId="$(BuildSessionId)"
				      OutputFile="$(DeviceSpecificIntermediateOutputPath)AppBundle.zip"
				      Sources="$(_AppBundlePath)"
				      WorkingDirectory="$(_AppBundlePath)">
				    <Output TaskParameter="OutputFile" ItemName="FileWrites" />
				  </Zip>
				</Target>
				</Project>
				"""));
			var appProperties = GetDefaultProperties (runtimeIdentifiers: "iossimulator-arm64", includeRemoteProperties: true);
			var appDelegate = Path.Combine (appDir, "AppDelegate.cs");
			File.WriteAllText (appDelegate, File.ReadAllText (appDelegate).Replace ("return true;", """
				Console.WriteLine (RemoteXcodeBinding.SwiftBindTest.GetString ("Nested XCFramework"));
						return true;
				"""));
			DotNet.AssertBuild (appProject, appProperties);
			var appBundle = Path.Combine (GetObjDir (appProject, ApplePlatform.iOS, "iossimulator-arm64"), "AppBundle.zip");
			using (var archive = System.IO.Compression.ZipFile.OpenRead (appBundle)) {
				foreach (var frameworkName in new [] { xcodeProjName, "DynamicDependency" }) {
					var binary = archive.GetEntry ($"Frameworks/{frameworkName}.framework/{frameworkName}");
					Assert.That (binary, Is.Not.Null, $"Consumer app includes {frameworkName} from the nested binding resource ZIP");
					Assert.That (binary?.Length, Is.GreaterThan (0), $"{frameworkName} binary is not an empty placeholder");
				}
			}

			rv = DotNet.AssertBuild (proj, properties, target: "Clean");
			AssertTargetExecuted (BinLog.GetAllTargets (rv.BinLogPath), "_CleanXcodeProjects", "Clean Xcode project");
			Assert.That (resourcePackage, Does.Not.Exist, "Clean binding resources");

			DotNet.AssertBuild (proj, properties);
			AssertXcFrameworkOutput (ApplePlatform.iOS, testDir, xcodeProjName, mode: "true");
		}

		[Test]
		[Category ("RemoteWindows")]
		public void BuildAppFromWindowsWithXcodeProject ()
		{
			Configuration.IgnoreIfNotOnWindows ();
			Configuration.IgnoreIfIgnoredPlatform (ApplePlatform.iOS);

			var appParentDir = Cache.CreateTemporaryDirectory (TestName);
			DotNet.AssertNew (appParentDir, "ios", name: "RemoteXcodeApp");
			var appDir = Path.Combine (appParentDir, "RemoteXcodeApp");
			var appProject = Path.Combine (appDir, "RemoteXcodeApp.csproj");
			var xcodeProjName = "TemplateFx";
			var xcodeProjDir = Path.Combine (appDir, "Xcode project");
			FileHelpers.CopyDirectory (Path.Combine (XCodeTestProjectDir, xcodeProjName), xcodeProjDir);
			AddXcodeProjectItem (appProject, Path.Combine ("Xcode project", $"{xcodeProjName}.xcodeproj"),
				new Dictionary<string, string> {
					{ "SchemeName", xcodeProjName },
				});
			File.WriteAllText (appProject, File.ReadAllText (appProject).Replace ("</Project>", """
				<Target Name="DeleteRemoteXCFramework" DependsOnTargets="_SayHello;_CalculateXcodeProjectOutputPaths">
				  <RemoveDir
				      SessionId="$(BuildSessionId)"
				      Directories="@(XcodeProject->'%(OutputPath)xcframeworks');$(_AppBundlePath)" />
				</Target>
				<Target Name="CopyAppBundle" AfterTargets="Codesign" Condition="'$(IsMacEnabled)' == 'true'">
				  <Zip
				      SessionId="$(BuildSessionId)"
				      OutputFile="$(DeviceSpecificIntermediateOutputPath)AppBundle.zip"
				      Sources="$(_AppBundlePath)"
				      WorkingDirectory="$(_AppBundlePath)" />
				</Target>
				</Project>
				"""));

			var appProperties = GetDefaultProperties (runtimeIdentifiers: "iossimulator-arm64", includeRemoteProperties: true);
			var rv = DotNet.AssertBuild (appProject, appProperties);
			AssertTargetExecuted (BinLog.GetAllTargets (rv.BinLogPath), "_BuildXcodeProjects", "Initial app Xcode project build");

			var appBundle = Path.Combine (GetObjDir (appProject, ApplePlatform.iOS, "iossimulator-arm64"), "AppBundle.zip");
			void AssertAppContainsXcodeFramework (string context)
			{
				using var archive = System.IO.Compression.ZipFile.OpenRead (appBundle);
				foreach (var frameworkName in new [] { xcodeProjName, "DynamicDependency" }) {
					var binary = archive.GetEntry ($"Frameworks/{frameworkName}.framework/{frameworkName}");
					Assert.That (binary, Is.Not.Null, $"{context}: app bundle contains {frameworkName}");
					Assert.That (binary?.Length, Is.GreaterThan (0), $"{context}: {frameworkName} binary is not an empty placeholder");
				}
			}
			AssertAppContainsXcodeFramework ("Initial build");

			DotNet.AssertBuild (appProject, appProperties, target: "DeleteRemoteXCFramework");
			File.Delete (appBundle);

			rv = DotNet.AssertBuild (appProject, appProperties);
			AssertTargetExecuted (BinLog.GetAllTargets (rv.BinLogPath), "_BuildXcodeProjects", "Missing remote app XCFramework");
			AssertAppContainsXcodeFramework ("Build after deleting the remote XCFramework");
		}

		[Test]
		[Category ("RemoteWindows")]
		public void BuildXcodeProjectWithoutMacConnection ()
		{
			Configuration.IgnoreIfNotOnWindows ();
			Configuration.IgnoreIfIgnoredPlatform (ApplePlatform.iOS);

			var testDir = Cache.CreateTemporaryDirectory (TestName);
			var proj = Path.Combine (testDir, $"{TestName}.csproj");
			DotNet.AssertNew (testDir, "iosbinding");

			var xcodeProjName = "TemplateFx";
			var xcodeProjDir = Path.Combine (testDir, "Xcode project");
			FileHelpers.CopyDirectory (Path.Combine (XCodeTestProjectDir, xcodeProjName), xcodeProjDir);
			AddXcodeProjectItem (proj, Path.Combine ("Xcode project", $"{xcodeProjName}.xcodeproj"),
				new Dictionary<string, string> {
					{ "SchemeName", xcodeProjName },
				});

			var properties = GetDefaultProperties (includeRemoteProperties: false);
			properties ["ServerAddress"] = "";
			properties ["IsMacEnabled"] = "false";
			var rv = DotNet.AssertBuildFailure (proj, properties, target: "_PrepareXcodeProjects");
			var error = BinLog.GetBuildLogErrors (rv.BinLogPath).Single (v => v.Code == "MT7300");
			Assert.That (error.Message, Is.EqualTo ("Building XcodeProject items requires a connection to a Mac."), "Error message");
		}

		[Test]
		[TestCase (ApplePlatform.iOS)]
		[TestCase (ApplePlatform.TVOS)]
		[TestCase (ApplePlatform.MacOSX)]
		[TestCase (ApplePlatform.MacCatalyst)]
		public void BuildBinding (ApplePlatform platform)
		{
			Configuration.IgnoreIfIgnoredPlatform (platform);

			var testDir = Cache.CreateTemporaryDirectory (TestName);
			var proj = Path.Combine (testDir, $"{TestName}.csproj");
			DotNet.AssertNew (testDir, $"{platform.AsString ().ToLower ()}binding");

			var xcodeProjName = "TemplateFx";
			var xcodeProjDirSrc = Path.Combine (XCodeTestProjectDir, xcodeProjName);
			var xcodeProjDirDest = Cache.CreateTemporaryDirectory ($"{TestName}XcProj");
			FileHelpers.CopyDirectory (xcodeProjDirSrc, xcodeProjDirDest);
			AddXcodeProjectItem (proj, Path.Combine (xcodeProjDirDest, $"{xcodeProjName}.xcodeproj"),
				new Dictionary<string, string> {
					{ "SchemeName", xcodeProjName },
				});

			// Add API definition to expose the API from the xcodeproj
			File.WriteAllText (Path.Combine (testDir, "ApiDefinition.cs"), SwiftApiDefinition);

			// Add class file to ensure ensure the xcframework from our xcodeproj was built and bound
			string classContent = @"
public class Binding
{
	public void BindTest () { Console.WriteLine (XcProjBinding.SwiftBindTest.GetString(""test"")); }
}
";
			File.WriteAllText (Path.Combine (testDir, "Binding.cs"), classContent);

			var properties = GetDefaultProperties ();
			var rv = DotNet.AssertBuild (proj, properties);
			var warnings = BinLog.GetBuildLogWarnings (rv.BinLogPath).FilterWarnings (platform).Select (v => v.Message);
			Assert.That (warnings, Is.Empty, $"Build warnings:\n\t{string.Join ("\n\t", warnings)}");
			AssertXcFrameworkOutput (platform, testDir, xcodeProjName);
			AssertXcFrameworkOutput (platform, testDir, "DynamicDependency");
		}

		[Test]
		[TestCase (ApplePlatform.iOS)]
		[TestCase (ApplePlatform.TVOS)]
		[TestCase (ApplePlatform.MacOSX)]
		[TestCase (ApplePlatform.MacCatalyst)]
		public void PackBinding (ApplePlatform platform)
		{
			Configuration.IgnoreIfIgnoredPlatform (platform);

			var testDir = Cache.CreateTemporaryDirectory (TestName);
			var proj = Path.Combine (testDir, $"{TestName}.csproj");
			DotNet.AssertNew (testDir, $"{platform.AsString ().ToLower ()}binding");

			var xcodeProjName = "TemplateFx";
			var xcodeProjDirSrc = Path.Combine (XCodeTestProjectDir, xcodeProjName);
			var xcodeProjDirDest = Cache.CreateTemporaryDirectory ($"{TestName}XcProj");
			FileHelpers.CopyDirectory (xcodeProjDirSrc, xcodeProjDirDest);
			AddXcodeProjectItem (proj, Path.Combine (xcodeProjDirDest, $"{xcodeProjName}.xcodeproj"),
				new Dictionary<string, string> {
					{ "SchemeName", xcodeProjName },
				});

			var properties = GetDefaultProperties ();
			DotNet.AssertPack (proj, properties);
			var expectedNupkgOutput = Path.Combine (testDir, "bin", "Release", $"{TestName}.1.0.0.nupkg");
			Assert.That (expectedNupkgOutput, Does.Exist, $"Expected pack output '{expectedNupkgOutput}' did not exist.");

			List<string> zipContent = ZipHelpers.List (expectedNupkgOutput);
			var tfm = platform.ToFrameworkWithPlatformVersion (isExecutable: false);
			if (UsesCompressedXcodeBindingResourcePackage (platform))
				zipContent = ZipHelpers.ListInnerZip (expectedNupkgOutput, $"lib/{tfm}/{TestName}.resources.zip");
			foreach (var framework in new [] { xcodeProjName, "DynamicDependency" }) {
				var expectedFxPath = $"{framework}{platform.AsString ()}.xcframework/Info.plist";
				if (OperatingSystem.IsWindows ())
					expectedFxPath = $"{framework}{platform.AsString ()}.xcframework.zip";
				if (!UsesCompressedXcodeBindingResourcePackage (platform))
					expectedFxPath = Path.Combine ("lib", tfm, $"{TestName}.resources", expectedFxPath);
				Assert.That (zipContent, Does.Contain (expectedFxPath), $"Expected xcframework output was not found in '{expectedNupkgOutput}'.");
			}
		}

		[Test]
		[TestCase (ApplePlatform.iOS)]
		[TestCase (ApplePlatform.TVOS)]
		[TestCase (ApplePlatform.MacOSX)]
		[TestCase (ApplePlatform.MacCatalyst)]
		public void BuildIncremental (ApplePlatform platform)
		{
			Configuration.IgnoreIfIgnoredPlatform (platform);

			var testDir = Cache.CreateTemporaryDirectory (TestName);
			var proj = Path.Combine (testDir, $"{TestName}.csproj");
			DotNet.AssertNew (testDir, $"{platform.AsString ().ToLower ()}binding");

			var xcodeProjName = "TemplateFx";
			var xcodeProjDirSrc = Path.Combine (XCodeTestProjectDir, xcodeProjName);
			var xcodeProjDirDest = Cache.CreateTemporaryDirectory ($"{TestName}XcProj");
			var xcodeProjPath = Path.Combine (xcodeProjDirDest, $"{xcodeProjName}.xcodeproj");
			var xcodeOutputPath = Path.Combine (testDir, "xcode-output") + Path.DirectorySeparatorChar;
			FileHelpers.CopyDirectory (xcodeProjDirSrc, xcodeProjDirDest);
			AddXcodeProjectItem (proj, xcodeProjPath,
				new Dictionary<string, string> {
					{ "ForceLoad", "true" },
					{ "Frameworks", "Foundation" },
					{ "OutputPath", xcodeOutputPath },
					{ "SchemeName", xcodeProjName },
					{ "SmartLink", "false" },
					{ "Visible", "false" },
				});
			File.WriteAllText (proj, File.ReadAllText (proj).Replace ("</Project>", @"
<Target Name=""LogXcodeProjectItems"" AfterTargets=""_AddXcodeProjectNativeReferences"">
  <Message Text=""XcodeNativeReference: %(NativeReference.FullPath)|%(NativeReference.Kind)|%(NativeReference.ForceLoad)|%(NativeReference.Frameworks)|%(NativeReference.SmartLink)|%(NativeReference.Visible)"" />
  <Message Text=""XcodeFileWrite: %(FileWrites.FullPath)"" />
  <Message Text=""XcodeStamp: $(_BuildXcodeProjectsStamp)"" />
</Target>
</Project>"));

			// Build the first time
			var properties = GetDefaultProperties ();
			var rv = DotNet.AssertBuild (proj, properties);
			var allTargets = BinLog.GetAllTargets (rv.BinLogPath);
			AssertTargetExecuted (allTargets, "_BuildXcodeProjects", "First _BuildXcodeProjects");
			var expectedXcodeFxOutput = Path.Combine (testDir, "bin", "Debug", platform.ToFramework (), $"{TestName}.resources", $"{xcodeProjName}{platform.AsString ()}.xcframework" + (OperatingSystem.IsWindows () ? ".zip" : ""));
			if (UsesCompressedXcodeBindingResourcePackage (platform))
				expectedXcodeFxOutput = Path.Combine (testDir, "bin", "Debug", platform.ToFramework (), $"{TestName}.resources.zip");
			Assert.That (expectedXcodeFxOutput, Does.Exist, $"Expected xcframework output '{expectedXcodeFxOutput}' did not exist.");
			var outputFxFirstWriteTime = File.GetLastWriteTime (expectedXcodeFxOutput);

			// Build again, _BuildXcodeProjects should be skipped and outputs should not be updated
			rv = DotNet.AssertBuild (proj, properties);
			allTargets = BinLog.GetAllTargets (rv.BinLogPath);
			AssertTargetNotExecuted (allTargets, "_BuildXcodeProjects", "Second _BuildXcodeProjects");
			AssertTargetExecuted (allTargets, "_AddXcodeProjectNativeReferences", "Second _AddXcodeProjectNativeReferences");
			var messages = BinLog.GetBuildMessages (rv.BinLogPath).Select (v => v.Message).OfType<string> ().ToArray ();
			var nativeReferences = messages.Where (v => v.StartsWith ("XcodeNativeReference: ", StringComparison.Ordinal)).ToArray ();
			var expectedNativeReferences = new [] { xcodeProjName, "DynamicDependency" }
				.Select (v => $"XcodeNativeReference: {Path.Combine (xcodeOutputPath, "xcframeworks", $"{v}{platform.AsString ()}.xcframework")}|Framework|true|Foundation|false|false");
			Assert.That (nativeReferences, Is.EquivalentTo (expectedNativeReferences), "Second-build native references and forwarded metadata");
			foreach (var output in Directory.GetFiles (xcodeOutputPath, "*", SearchOption.AllDirectories))
				Assert.That (messages, Does.Contain ($"XcodeFileWrite: {output}"), $"Second-build FileWrites: {output}");
			var stamp = messages.Single (v => v.StartsWith ("XcodeStamp: ", StringComparison.Ordinal));
			var stampPath = Path.GetFullPath (Path.Combine (testDir, stamp.Substring ("XcodeStamp: ".Length)));
			Assert.That (messages, Does.Contain ($"XcodeFileWrite: {stampPath}"), "Second-build stamp in FileWrites");
			Assert.That (messages, Does.Contain ($"XcodeFileWrite: {stampPath}.outputs"), "Second-build output list in FileWrites");
			var expectedOutputs = new [] { xcodeProjName, "DynamicDependency" }
				.Select (v => Path.Combine (xcodeOutputPath, "xcframeworks", $"{v}{platform.AsString ()}.xcframework"));
			Assert.That (File.ReadAllLines ($"{stampPath}.outputs"), Is.EquivalentTo (expectedOutputs), "Persisted XCFramework outputs");
			Assert.That (expectedXcodeFxOutput, Does.Exist, $"Expected xcframework output '{expectedXcodeFxOutput}' did not exist.");
			var outputFxSecondWriteTime = File.GetLastWriteTime (expectedXcodeFxOutput);
			Assert.That (outputFxFirstWriteTime, Is.EqualTo (outputFxSecondWriteTime), $"Expected '{expectedXcodeFxOutput}' write time to be '{outputFxFirstWriteTime}', but was '{outputFxSecondWriteTime}'");
			AssertXcFrameworkOutput (platform, testDir, "DynamicDependency");

			// Update xcode project, _BuildXcodeProjects should run and outputs should be updated
			File.SetLastWriteTime (Path.Combine (xcodeProjPath, "project.pbxproj"), DateTime.Now);
			rv = DotNet.AssertBuild (proj, properties);
			allTargets = BinLog.GetAllTargets (rv.BinLogPath);
			AssertTargetExecuted (allTargets, "_BuildXcodeProjects", "Third _BuildXcodeProjects");
			Assert.That (expectedXcodeFxOutput, Does.Exist, $"Expected xcframework output '{expectedXcodeFxOutput}' did not exist.");
			var outputFxThirdWriteTime = File.GetLastWriteTime (expectedXcodeFxOutput);
			Assert.That (outputFxThirdWriteTime, Is.GreaterThan (outputFxFirstWriteTime), $"Expected '{expectedXcodeFxOutput}' third write time '{outputFxThirdWriteTime}' to be greater than first write '{outputFxFirstWriteTime}'");

			Directory.Delete (Path.Combine (xcodeOutputPath, "xcframeworks"), true);
			rv = DotNet.AssertBuild (proj, properties);
			allTargets = BinLog.GetAllTargets (rv.BinLogPath);
			AssertTargetExecuted (allTargets, "_BuildXcodeProjects", "Missing XCFrameworks _BuildXcodeProjects");
			foreach (var framework in new [] { xcodeProjName, "DynamicDependency" })
				Assert.That (Path.Combine (xcodeOutputPath, "xcframeworks", $"{framework}{platform.AsString ()}.xcframework", "Info.plist"), Does.Exist, $"Regenerated {framework}");

			rv = DotNet.AssertBuild (proj, properties);
			AssertTargetNotExecuted (BinLog.GetAllTargets (rv.BinLogPath), "_BuildXcodeProjects", "After regeneration _BuildXcodeProjects");

			Directory.Delete (Path.Combine (xcodeOutputPath, "xcframeworks", $"DynamicDependency{platform.AsString ()}.xcframework"), true);
			rv = DotNet.AssertBuild (proj, properties);
			AssertTargetExecuted (BinLog.GetAllTargets (rv.BinLogPath), "_BuildXcodeProjects", "Missing dependency _BuildXcodeProjects");
			Assert.That (Path.Combine (xcodeOutputPath, "xcframeworks", $"DynamicDependency{platform.AsString ()}.xcframework", "Info.plist"), Does.Exist, "Regenerated dependency");

			rv = DotNet.AssertBuild (proj, properties);
			AssertTargetNotExecuted (BinLog.GetAllTargets (rv.BinLogPath), "_BuildXcodeProjects", "After dependency regeneration _BuildXcodeProjects");
		}

		[Test]
		public void BuildMultipleSchemesiOS ()
		{
			var platform = ApplePlatform.iOS;
			Configuration.IgnoreIfIgnoredPlatform (platform);

			var testDir = Cache.CreateTemporaryDirectory (TestName);
			var proj = Path.Combine (testDir, $"{TestName}.csproj");
			DotNet.AssertNew (testDir, "iosbinding");

			var xcodeProjName = "TwoSchemeFx";
			var xcodeProjDirSrc = Path.Combine (XCodeTestProjectDir, xcodeProjName);
			var xcodeProjDirDest = Cache.CreateTemporaryDirectory ($"{TestName}XcProj");
			FileHelpers.CopyDirectory (xcodeProjDirSrc, xcodeProjDirDest);
			AddXcodeProjectItem (proj, Path.Combine (xcodeProjDirDest, $"{xcodeProjName}.xcodeproj"),
				new Dictionary<string, string> {
					{ "SchemeName", xcodeProjName },
				});

			var secondSchemeName = "iOSFx";
			AddXcodeProjectItem (proj, Path.Combine (xcodeProjDirDest, $"{xcodeProjName}.xcodeproj"),
				new Dictionary<string, string> {
					{ "SchemeName", secondSchemeName },
				});

			var properties = GetDefaultProperties ();
			DotNet.AssertBuild (proj, properties);
			AssertXcFrameworkOutput (platform, testDir, xcodeProjName);
			AssertXcFrameworkOutput (platform, testDir, secondSchemeName);
		}

		[Test]
		public void BuildMultipleProjectsiOS ()
		{
			var platform = ApplePlatform.iOS;
			Configuration.IgnoreIfIgnoredPlatform (platform);

			var testDir = Cache.CreateTemporaryDirectory (TestName);
			var proj = Path.Combine (testDir, $"{TestName}.csproj");
			DotNet.AssertNew (testDir, "iosbinding");

			var xcodeProjName = "TemplateFx";
			var xcodeProjDirSrc = Path.Combine (XCodeTestProjectDir, xcodeProjName);
			var xcodeProjDirDest = Cache.CreateTemporaryDirectory ($"{TestName}XcProj");
			FileHelpers.CopyDirectory (xcodeProjDirSrc, xcodeProjDirDest);
			AddXcodeProjectItem (proj, Path.Combine (xcodeProjDirDest, $"{xcodeProjName}.xcodeproj"),
				new Dictionary<string, string> {
					{ "SchemeName", xcodeProjName },
				});

			var xcodeProjName2 = "TwoSchemeFx";
			var xcodeProjDirSrc2 = Path.Combine (XCodeTestProjectDir, xcodeProjName2);
			var xcodeProjDirDest2 = Cache.CreateTemporaryDirectory ($"{TestName}XcProjTwo");
			FileHelpers.CopyDirectory (xcodeProjDirSrc2, xcodeProjDirDest2);
			AddXcodeProjectItem (proj, Path.Combine (xcodeProjDirDest2, $"{xcodeProjName2}.xcodeproj"),
				new Dictionary<string, string> {
					{ "SchemeName", xcodeProjName2 },
				});

			var properties = GetDefaultProperties ();
			DotNet.AssertBuild (proj, properties);
			AssertXcFrameworkOutput (platform, testDir, xcodeProjName);
			AssertXcFrameworkOutput (platform, testDir, xcodeProjName2);
		}

		[Test]
		[Category ("Multiplatform")]
		public void BuildMultiTargeting ()
		{
			var enabledPlatforms = Configuration.GetIncludedPlatforms ();
			var templatePlatform = enabledPlatforms.First ();
			var testDir = Cache.CreateTemporaryDirectory (TestName);
			var proj = Path.Combine (testDir, $"{TestName}.csproj");
			DotNet.AssertNew (testDir, $"{templatePlatform.AsString ().ToLower ()}binding");

			var tfxs = $"<TargetFrameworks>{string.Join (";", enabledPlatforms.Select (p => p.ToFramework ()))}</TargetFrameworks>";
			var existingProjContent = File.ReadAllText (proj);
			var newProjContent = existingProjContent.Replace ($"<TargetFramework>{templatePlatform.ToFramework ()}</TargetFramework>", tfxs);
			File.WriteAllText (proj, newProjContent);
			Assert.That (File.ReadAllText (proj), Does.Contain (tfxs));

			var xcodeProjName = "TemplateFx";
			var xcodeProjDirSrc = Path.Combine (XCodeTestProjectDir, xcodeProjName);
			var xcodeProjDirDest = Cache.CreateTemporaryDirectory ($"{TestName}XcProj");
			FileHelpers.CopyDirectory (xcodeProjDirSrc, xcodeProjDirDest);
			AddXcodeProjectItem (proj, Path.Combine (xcodeProjDirDest, $"{xcodeProjName}.xcodeproj"),
				new Dictionary<string, string> {
					{ "SchemeName", xcodeProjName },
				});

			var properties = GetDefaultProperties ();
			DotNet.AssertBuild (proj, properties);
			foreach (var platform in enabledPlatforms) {
				AssertXcFrameworkOutput (platform, testDir, xcodeProjName);
			}
		}

		[Test]
		public void InvalidItemErroriOS ()
		{
			var platform = ApplePlatform.iOS;
			Configuration.IgnoreIfIgnoredPlatform (platform);

			var testDir = Cache.CreateTemporaryDirectory (TestName);
			var proj = Path.Combine (testDir, $"{TestName}.csproj");
			DotNet.AssertNew (testDir, "ioslib");

			var xcodeProjName = "TemplateFx";
			var invalidXcodeProjPath = Path.Combine (testDir, "invalid", "path", $"{xcodeProjName}.xcodeproj");
			AddXcodeProjectItem (proj, invalidXcodeProjPath,
				new Dictionary<string, string> {
					{ "SchemeName", xcodeProjName },
				});

			var properties = GetDefaultProperties ();
			var rv = DotNet.AssertBuildFailure (proj, properties);
			var errors = BinLog.GetBuildLogErrors (rv.BinLogPath).ToArray ();
			var expectedError = $"The Xcode project item: '{invalidXcodeProjPath}' could not be found. Please update the 'Include' value to a path containing a valid '.xcodeproj' file.";
			AssertErrorMessages (errors, expectedError);
		}

		[Test]
		public void InvalidSchemeErroriOS ()
		{
			var platform = ApplePlatform.iOS;
			Configuration.IgnoreIfIgnoredPlatform (platform);

			var testDir = Cache.CreateTemporaryDirectory (TestName);
			var proj = Path.Combine (testDir, $"{TestName}.csproj");
			DotNet.AssertNew (testDir, "ioslib");

			var xcodeProjName = "TemplateFx";
			var invaldSchemeName = "InvalidScheme";
			var xcodeProjDirSrc = Path.Combine (XCodeTestProjectDir, xcodeProjName);
			var xcodeProjDirDest = Cache.CreateTemporaryDirectory ($"{TestName}XcProj");
			FileHelpers.CopyDirectory (xcodeProjDirSrc, xcodeProjDirDest);

			AddXcodeProjectItem (proj, Path.Combine (xcodeProjDirDest, $"{xcodeProjName}.xcodeproj"),
				new Dictionary<string, string> {
					{ "SchemeName", invaldSchemeName },
				});

			var properties = GetDefaultProperties ();
			var rv = DotNet.AssertBuildFailure (proj, properties);
			var expectedErrorContent = $"xcodebuild: error: The project named \"{xcodeProjName}\" does not contain a scheme named \"{invaldSchemeName}\".";
			var errors = BinLog.GetBuildMessages (rv.BinLogPath).ToArray ();
			var anyExpectedError = errors.Where (v => v.Message?.Contains (expectedErrorContent) == true);
			Assert.That (anyExpectedError.Any (), Is.True, "Expected error");
		}

	}
}
