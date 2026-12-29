using Cecil.Tests;
using Mono.Cecil;

namespace Xamarin.Tests {
	[TestFixture]
	public class PublishTrimmedTest : TestBaseClass {
		[Test]
		[TestCase (ApplePlatform.iOS, "ios-arm64")]
		[TestCase (ApplePlatform.TVOS, "tvos-arm64")]
		[TestCase (ApplePlatform.MacCatalyst, "maccatalyst-arm64")]
		[TestCase (ApplePlatform.MacCatalyst, "maccatalyst-arm64;maccatalyst-x64")]
		[TestCase (ApplePlatform.MacOSX, "osx-x64")]
		[TestCase (ApplePlatform.MacOSX, "osx-arm64;osx-x64")]
		public void PublishTrimmedFalseNotSupported (ApplePlatform platform, string runtimeIdentifiers)
		{
			var project = "MySimpleApp";
			Configuration.IgnoreIfIgnoredPlatform (platform);
			Configuration.AssertRuntimeIdentifiersAvailable (platform, runtimeIdentifiers);

			var project_path = GetProjectPath (project, platform: platform);
			Clean (project_path);
			var properties = GetDefaultProperties (runtimeIdentifiers);
			properties ["PublishTrimmed"] = "false";

			var rv = DotNet.AssertBuildFailure (project_path, properties);
			var errors = BinLog.GetBuildLogErrors (rv.BinLogPath).ToArray ();
			var linkModeName = platform == ApplePlatform.MacOSX ? "LinkMode" : "MtouchLink";
			AssertErrorMessages (errors, $"{platform.AsString ()} projects do not support setting 'PublishTrimmed' to 'false'. Set '{linkModeName}=None' instead to disable trimming for all assemblies.");
		}

		[Test]
		[TestCase (ApplePlatform.iOS, "ios-arm64")]
		[TestCase (ApplePlatform.MacOSX, "osx-arm64")]
		public void PublishTrimmedTrueDoesNotChangeFeatureSwitches (ApplePlatform platform, string runtimeIdentifiers)
		{
			// Release builds are trimmed by default, so setting PublishTrimmed=true must not change anything.
			// Ref: https://github.com/dotnet/runtime/issues/108269
			Configuration.IgnoreIfIgnoredPlatform (platform);
			Configuration.AssertRuntimeIdentifiersAvailable (platform, runtimeIdentifiers);

			var project_path = GetProjectPath ("MySimpleApp", platform: platform);
			var properties = GetDefaultProperties (runtimeIdentifiers);
			properties ["Configuration"] = "Release";
			var defaultFeatureSwitches = DotNet.GetItems (project_path, "RuntimeHostConfigurationOption", properties: properties);
			Assert.That (defaultFeatureSwitches, Does.Contain ("System.Resources.UseSystemResourceKeys"), "Default feature switches");

			properties ["PublishTrimmed"] = "true";
			var featureSwitches = DotNet.GetItems (project_path, "RuntimeHostConfigurationOption", properties: properties);
			Assert.That (featureSwitches, Is.EqualTo (defaultFeatureSwitches), "Feature switches");
		}

		[Test]
		[TestCase (ApplePlatform.iOS, "iossimulator-arm64")]
		public void SkipTrimmerWhenNotTrimming (ApplePlatform platform, string runtimeIdentifiers)
		{
			// When we're not trimming anything (the link mode is 'None') and we're not running any custom
			// trimmer steps (they run in the assembly-preparer), then there's nothing for the
			// trimmer to do, so PublishTrimmed defaults to false.
			var project = "MySimpleApp";
			Configuration.IgnoreIfIgnoredPlatform (platform);
			Configuration.AssertRuntimeIdentifiersAvailable (platform, runtimeIdentifiers);

			var project_path = GetProjectPath (project, platform: platform);
			Clean (project_path);
			var properties = GetDefaultProperties (runtimeIdentifiers);
			properties ["MtouchLink"] = "None";

			var rv = DotNet.AssertBuild (project_path, properties);

			// Verify that the trimmer didn't run: when there's nothing for the trimmer to do, the
			// 'ILLink' target isn't executed.
			var targets = BinLog.GetAllTargets (rv.BinLogPath);
			AssertTargetNotExecuted (targets, "ILLink", "The trimmer should not have executed.");
		}

		[TestCase (ApplePlatform.iOS)]
		public void RemoveFoundationMemberAttributes (ApplePlatform platform)
		{
			var project = "LinkerAttributesTestApp";
			Configuration.IgnoreIfIgnoredPlatform (platform);
			var runtimeIdentifiers = GetDefaultRuntimeIdentifier (platform);
			Configuration.AssertRuntimeIdentifiersAvailable (platform, runtimeIdentifiers);

			var projectPath = GetProjectPath (project, runtimeIdentifiers: runtimeIdentifiers, platform: platform, out var appPath);
			Clean (projectPath);
			var properties = GetDefaultProperties (runtimeIdentifiers);
			properties ["MtouchLink"] = "Full";
			properties ["ExcludeTouchUnitReference"] = "true";
			properties ["ExcludeNUnitLiteReference"] = "true";

			var rv = DotNet.AssertBuild (projectPath, properties);
			AssertThatLinkerExecuted (rv);

			var assemblyDirectory = Path.Combine (appPath, GetRelativeAssemblyDirectory (platform));
			var platformAssemblyPath = Path.Combine (assemblyDirectory, $"Microsoft.{platform.AsString ()}.dll");
			using var platformAssembly = AssemblyDefinition.ReadAssembly (platformAssemblyPath, new ReaderParameters { ReadingMode = ReadingMode.Deferred });
			var platformAttributeNames = GetCustomAttributeNames (platformAssembly);
			Assert.That (platformAttributeNames, Does.Not.Contain ("Foundation.RequiredMemberAttribute"), platformAssemblyPath);
			Assert.That (platformAttributeNames, Does.Not.Contain ("Foundation.OptionalMemberAttribute"), platformAssemblyPath);

			var appAssemblyPath = Path.Combine (assemblyDirectory, $"{project}.dll");
			using var appAssembly = AssemblyDefinition.ReadAssembly (appAssemblyPath, new ReaderParameters { ReadingMode = ReadingMode.Deferred });
			var appAttributeNames = GetCustomAttributeNames (appAssembly);
			Assert.That (appAttributeNames, Does.Not.Contain ("Foundation.RequiredMemberAttribute"), appAssemblyPath);
			Assert.That (appAttributeNames, Does.Not.Contain ("Foundation.OptionalMemberAttribute"), appAssemblyPath);
			Assert.That (appAttributeNames, Does.Contain ("System.Runtime.CompilerServices.RequiredMemberAttribute"), appAssemblyPath);
		}

		static string [] GetCustomAttributeNames (AssemblyDefinition assembly)
		{
			return assembly.EnumerateAttributeProviders ().
				SelectMany (v => v.CustomAttributes).
				Select (v => v.AttributeType.FullName).
				ToArray ();
		}
	}
}
