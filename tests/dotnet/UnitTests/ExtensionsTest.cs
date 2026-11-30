using System.Collections.Generic;
using System.Text.Json;
using System.Xml.Linq;

using Microsoft.Build.Logging.StructuredLogger;

#nullable enable

namespace Xamarin.Tests {
	[TestFixture]
	public class ExtensionsTest : TestBaseClass {
		[TestCase ("ExtensionProject", false)]
		[TestCase ("ExtensionProject", true)]
		[TestCase ("My.ExtensionProject", false)]
		[TestCase ("My.ExtensionProject", true)]
		public void ExistingExtensionTrimmerRoot (string assemblyName, bool useAssemblyPath)
		{
			var directory = Cache.CreateTemporaryDirectory ();
			var targets = XDocument.Load (Path.Combine (Configuration.SourceRoot, "dotnet", "targets", "Xamarin.Shared.Sdk.targets"));
			var root = targets.Root ?? throw new InvalidOperationException ("Missing SDK targets root.");
			var ns = root.Name.Namespace;
			var fixup = root.Elements (ns + "Target").Single (v => (string?) v.Attribute ("Name") == "_PostPrepareForILLinkFixups");
			var assemblyPath = Path.Combine (directory, "obj", assemblyName + ".dll");
			var rootIdentity = useAssemblyPath ? assemblyPath : assemblyName;
			var project = new XDocument (new XElement (ns + "Project",
				new XElement (ns + "PropertyGroup", new XElement (ns + "IsAppExtension", "true")),
				new XElement (ns + "ItemGroup",
					new XElement (ns + "IntermediateAssembly", new XAttribute ("Include", assemblyPath)),
					new XElement (ns + "TrimmerRootAssembly", new XAttribute ("Include", rootIdentity),
						new XAttribute ("RootMode", "All"), new XAttribute ("TestMetadata", "preserved"))),
				new XElement (ns + "Target", new XAttribute ("Name", "Restore")),
				new XElement (fixup)));
			var projectPath = Path.Combine (directory, "ExtensionRoots.proj");
			project.Save (projectPath);

			using var result = JsonDocument.Parse (DotNet.GetItems (projectPath, "TrimmerRootAssembly", target: "_PostPrepareForILLinkFixups"));
			var roots = result.RootElement.GetProperty ("Items").GetProperty ("TrimmerRootAssembly").EnumerateArray ().ToArray ();
			Assert.That (roots, Has.Length.EqualTo (1), "Extension must not be rooted twice");
			Assert.That (roots [0].GetProperty ("Identity").GetString (), Is.EqualTo (rootIdentity), "Existing root identity");
			Assert.That (roots [0].GetProperty ("RootMode").GetString (), Is.EqualTo ("All"), "Existing root mode");
			Assert.That (roots [0].GetProperty ("TestMetadata").GetString (), Is.EqualTo ("preserved"), "Existing root metadata");
		}

		[TestCase (ApplePlatform.iOS, "ios-arm64", null)]
		[TestCase (ApplePlatform.MacOSX, "osx-x64", null)]
		[TestCase (ApplePlatform.TVOS, "tvos-arm64", null)]
		[TestCase (ApplePlatform.iOS, "ios-arm64", "/does/not/exist")]
		public void AdditionalAppExtensionTest (ApplePlatform platform, string runtimeIdentifiers, string entitlements)
		{
			var project = "AdditionalAppExtensionConsumer";
			var extensionProject = "NativeIntentsExtension";
			var configuration = "Debug";
			Configuration.IgnoreIfIgnoredPlatform (platform);

			var project_path = GetProjectPath (project, runtimeIdentifiers, platform, out var appPath);

			// Manually build the native extension project first using xcodebuild
			var xcodeProjectFolder = Path.Combine (Path.GetDirectoryName (Path.GetDirectoryName (project_path))!, "nativeextension", platform.AsString ());
			var xcodeBuildArgs = new [] {
				"-configuration", configuration,
				"-target", "NativeIntentsExtension",
				"-project", Path.Combine (xcodeProjectFolder, "NativeContainer.xcodeproj"),
			};
			var env = new Dictionary<string, string?> {
				{ "DEVELOPER_DIR", Configuration.XcodeLocation },
			};
			foreach (var action in new string [] { "clean", "build" })
				ExecutionHelper.Execute ("/usr/bin/xcodebuild", xcodeBuildArgs.Concat (new [] { action }).ToArray (), environmentVariables: env, timeout: TimeSpan.FromMinutes (1), throwOnError: true, hide_output: true);

			string buildPlatform;
			switch (platform) {
			case ApplePlatform.iOS:
				buildPlatform = "-iphoneos";
				break;
			case ApplePlatform.TVOS:
				buildPlatform = "-appletvos";
				break;
			default:
				buildPlatform = string.Empty;
				break;
			}

			// Now build the containing project
			var properties = GetDefaultProperties (runtimeIdentifiers);
			properties.Add ("AdditionalAppExtensionPath", xcodeProjectFolder);
			properties.Add ("AdditionalAppExtensionBuildOutput", $"build/{configuration}{buildPlatform}");
			if (!string.IsNullOrEmpty (entitlements)) {
				properties.Add ("AdditionalAppExtensionEntitlements", entitlements);
				var rv = DotNet.AssertBuildFailure (project_path, properties);
				var errors = BinLog.GetBuildLogErrors (rv.BinLogPath).ToArray ();
				AssertErrorMessages (errors, "Entitlements.plist template '/does/not/exist' not found.");
				return;
			} else {
				var rv = DotNet.AssertBuild (project_path, properties);
				var warnings = BinLog.GetBuildLogWarnings (rv.BinLogPath)
					.FilterWarnings (platform)
					.ToArray ();
				var extensionPath = Path.Combine (appPath, GetPlugInsRelativePath (platform), $"{extensionProject}.appex");
				AssertWarningMessages (warnings, [
					$"No entitlements set for {extensionPath}."
				]);
			}

			var expectedDirectories = new List<string> ();
			expectedDirectories.Add (Path.Combine (appPath, GetRelativeCodesignDirectory (platform), "_CodeSignature"));
			expectedDirectories.Add (Path.Combine (appPath, GetPlugInsRelativePath (platform), extensionProject + ".appex", GetRelativeCodesignDirectory (platform), "_CodeSignature"));

			foreach (var dir in expectedDirectories)
				Assert.That (dir, Does.Exist, "Directory should exist.");
		}
	}
}
