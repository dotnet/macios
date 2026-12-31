using Cecil.Tests;
using Mono.Cecil;

namespace Xamarin.Tests {
	[TestFixture]
	public class PublishTrimmedTest : TestBaseClass {
		[Test]
		[TestCase (ApplePlatform.iOS, "ios-arm64")]
		[TestCase (ApplePlatform.MacCatalyst, "maccatalyst-arm64")]
		[TestCase (ApplePlatform.MacOSX, "osx-arm64")]
		public void PublishTrimmedFalse (ApplePlatform platform, string runtimeIdentifiers)
		{
			// Release builds are trimmed by default, so check that PublishTrimmed=false turns that off, and that the app still works.
			var configuration = "Release";
			Configuration.IgnoreIfIgnoredPlatform (platform);
			Configuration.AssertRuntimeIdentifiersAvailable (platform, runtimeIdentifiers);

			var project_path = GetProjectPath ("MySimpleApp", runtimeIdentifiers: runtimeIdentifiers, platform: platform, out var appPath, configuration: configuration);
			Clean (project_path);
			var properties = GetDefaultProperties (runtimeIdentifiers);
			properties ["Configuration"] = configuration;
			properties ["PublishTrimmed"] = "false";

			var rv = DotNet.AssertBuild (project_path, properties);
			AssertTargetNotExecuted (BinLog.GetAllTargets (rv.BinLogPath), "ILLink", "The trimmer should not have executed.");
			ExecuteWithMagicWordAndAssert (platform, runtimeIdentifiers, GetNativeExecutable (platform, appPath));
		}

		[Test]
		[TestCase (ApplePlatform.iOS, "ios-arm64")]
		public void PublishTrimmedFalseNotSupportedWithNativeAot (ApplePlatform platform, string runtimeIdentifiers)
		{
			Configuration.IgnoreIfIgnoredPlatform (platform);
			Configuration.AssertRuntimeIdentifiersAvailable (platform, runtimeIdentifiers);

			var project_path = GetProjectPath ("MySimpleApp", platform: platform);
			Clean (project_path);
			var properties = GetDefaultProperties (runtimeIdentifiers);
			properties ["PublishAot"] = "true";
			properties ["_IsPublishing"] = "true"; // quack like "dotnet publish"
			properties ["PublishTrimmed"] = "false";

			var rv = DotNet.AssertBuildFailure (project_path, properties);
			var errors = BinLog.GetBuildLogErrors (rv.BinLogPath).ToArray ();
			AssertErrorMessages (errors, "'PublishTrimmed' can't be set to 'false' when using NativeAOT, because NativeAOT always trims the app.");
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
		[TestCase (ApplePlatform.MacOSX, "osx-arm64", null)]
		[TestCase (ApplePlatform.MacOSX, "osx-arm64", "true")]
		public void BindInitOnlyProperty (ApplePlatform platform, string runtimeIdentifiers, string? publishTrimmed)
		{
			// If PublishTrimmed=true, .NET enables a source generator that ignores init-only properties when binding
			// configuration to an existing object. Check that we don't.
			var configuration = "Release";
			Configuration.IgnoreIfIgnoredPlatform (platform);
			Configuration.AssertRuntimeIdentifiersAvailable (platform, runtimeIdentifiers);

			var project_path = GetProjectPath ("ApiTestApp", runtimeIdentifiers: runtimeIdentifiers, platform: platform, out var appPath, configuration: configuration);
			Clean (project_path);
			var properties = GetDefaultProperties (runtimeIdentifiers);
			properties ["Configuration"] = configuration;
			properties ["AdditionalDefineConstants"] = "BIND_INIT_ONLY_PROPERTY";
			if (publishTrimmed is not null)
				properties ["PublishTrimmed"] = publishTrimmed;

			var rv = DotNet.AssertBuild (project_path, properties);
			AssertTargetExecuted (BinLog.GetAllTargets (rv.BinLogPath), "_RunILLink", "The trimmer should have executed.");
			ExecuteWithMagicWordAndAssert (platform, runtimeIdentifiers, GetNativeExecutable (platform, appPath));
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

		[TestCase (false)]
		[TestCase (true)]
		public void UncaughtObjectiveCExceptionEvent (bool subscribe)
		{
			var platform = ApplePlatform.MacOSX;
			Configuration.IgnoreIfIgnoredPlatform (platform);
			var runtimeIdentifiers = GetDefaultRuntimeIdentifier (platform);
			Configuration.AssertRuntimeIdentifiersAvailable (platform, runtimeIdentifiers);

			var projectPath = GetProjectPath ("ApiTestApp", runtimeIdentifiers: runtimeIdentifiers, platform: platform, out var appPath, configuration: "Release");
			Clean (projectPath);
			var properties = GetDefaultProperties (runtimeIdentifiers);
			properties ["Configuration"] = "Release";
			properties ["TrimMode"] = "partial";
			properties ["UseMonoRuntime"] = "false";
			if (subscribe)
				properties ["AdditionalDefineConstants"] = "USE_UNCAUGHT_OBJECTIVEC_EXCEPTION_EVENT";
			DotNet.AssertBuild (projectPath, properties);

			var assemblyDirectory = Path.Combine (appPath, GetRelativeAssemblyDirectory (platform));
			var assemblyPath = Directory.GetFiles (assemblyDirectory, "Microsoft.macOS.dll", SearchOption.AllDirectories).Single ();
			using var assembly = AssemblyDefinition.ReadAssembly (assemblyPath);
			foreach (var name in new [] { "UncaughtObjectiveCExceptionHandler", "UncaughtObjectiveCExceptionEventArgs", "Runtime/UncaughtObjectiveCExceptionEvent" })
				Assert.That (assembly.MainModule.GetType ($"ObjCRuntime.{name}") is not null, Is.EqualTo (subscribe), name);
		}
	}
}
