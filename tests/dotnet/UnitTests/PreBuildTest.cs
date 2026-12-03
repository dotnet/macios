using System;

using NUnit.Framework;

using Microsoft.Build.Logging.StructuredLogger;

namespace Xamarin.Tests {
	public class PreBuildTest : TestBaseClass {

		[Test]
		[TestCase (ApplePlatform.iOS)]
		[TestCase (ApplePlatform.TVOS)]
		[TestCase (ApplePlatform.MacOSX)]
		[TestCase (ApplePlatform.MacCatalyst)]
		public void PrepareTarget (ApplePlatform platform)
		{
			Configuration.IgnoreIfIgnoredPlatform (platform);
			var testDir = Cache.CreateTemporaryDirectory (TestName);
			DotNet.AssertNew (testDir, $"{platform.AsString ().ToLower ()}", TestName);
			testDir = Path.Combine (testDir, TestName);
			var proj = Path.Combine (testDir, $"{TestName}.csproj");
			var prepareTargetContent = @"
  <PropertyGroup>
    <MaciOSPrepareForBuildDependsOn>MyPrepareTarget</MaciOSPrepareForBuildDependsOn>
  </PropertyGroup>
  <Target Name=""MyPrepareTarget"" >
    <Message Text=""Running target: 'MyPrepareTarget'"" Importance=""high"" />
  </Target>
";
			var existingProjContent = File.ReadAllText (proj);
			var newProjContent = existingProjContent.Replace ("</Project>", prepareTargetContent + "</Project>");
			File.WriteAllText (proj, newProjContent);

			var rv = DotNet.AssertBuild (proj);
			var allTargets = BinLog.GetAllTargets (rv.BinLogPath);
			AssertTargetExecuted (allTargets, "MyPrepareTarget", "MyPrepareTarget");
		}

		[Test]
		public void PrepareTargetAfterBuildSettings ()
		{
			Configuration.IgnoreIfIgnoredPlatform (ApplePlatform.iOS);
			Configuration.AssertRuntimeIdentifiersAvailable (ApplePlatform.iOS, "iossimulator-arm64");

			var testDir = Cache.CreateTemporaryDirectory (TestName);
			DotNet.AssertNew (testDir, "ios", TestName);
			var projectPath = Path.Combine (testDir, TestName, $"{TestName}.csproj");
			var prepareTargetContent = """
			  <PropertyGroup>
			    <MaciOSPrepareForBuildDependsOn>$(MaciOSPrepareForBuildDependsOn);CheckBuildSettings</MaciOSPrepareForBuildDependsOn>
			  </PropertyGroup>
			  <Target Name="_MarkBuildSettingsReady" AfterTargets="BuildOnlySettings">
			    <PropertyGroup>
			      <_BuildSettingsReady>true</_BuildSettingsReady>
			    </PropertyGroup>
			  </Target>
			  <Target Name="CheckBuildSettings">
			    <Error Text="Preparation ran before BuildOnlySettings" Condition="'$(_BuildSettingsReady)' != 'true'" />
			    <Error Text="Preparation ran before PublishTrimmed was computed" Condition="'$(PublishTrimmed)' != 'true'" />
			  </Target>
			""";
			File.WriteAllText (projectPath, File.ReadAllText (projectPath).Replace ("</Project>", prepareTargetContent + "\n</Project>"));

			var properties = GetDefaultProperties ("iossimulator-arm64");
			properties ["MtouchLink"] = "SdkOnly";
			DotNet.AssertBuild (projectPath, properties);
		}

		[TestCase ("ioslib", ApplePlatform.iOS, "", true, false)]
		[TestCase ("ioslib", ApplePlatform.iOS, "", false, false)]
		[TestCase ("ios", ApplePlatform.iOS, "iossimulator-arm64", false, false)]
		[TestCase ("ios", ApplePlatform.iOS, "iossimulator-arm64", false, true)]
		[TestCase ("maccatalyst", ApplePlatform.MacCatalyst, "maccatalyst-x64;maccatalyst-arm64", false, false)]
		public void AssemblyILStrippingFromPrepareTarget (string template, ApplePlatform platform, string runtimeIdentifiers, bool useProperty, bool rebuild)
		{
			Configuration.IgnoreIfIgnoredPlatform (platform);
			if (!string.IsNullOrEmpty (runtimeIdentifiers))
				Configuration.AssertRuntimeIdentifiersAvailable (platform, runtimeIdentifiers);

			var testDir = Cache.CreateTemporaryDirectory (TestName);
			DotNet.AssertNew (testDir, template, TestName);
			var projectPath = Path.Combine (testDir, TestName, $"{TestName}.csproj");
			var setting = useProperty ? "<EnableAssemblyILStripping>true</EnableAssemblyILStripping>" : "<AppBundleExtraOptions>--nostrip:false</AppBundleExtraOptions>";
			var prepareTargetContent = $"""
			  <PropertyGroup>
			    <MaciOSPrepareForBuildDependsOn>$(MaciOSPrepareForBuildDependsOn);SetAssemblyILStripping</MaciOSPrepareForBuildDependsOn>
			  </PropertyGroup>
			  <Target Name="SetAssemblyILStripping">
			    <PropertyGroup>
			      {setting}
			    </PropertyGroup>
			  </Target>
			""";
			File.WriteAllText (projectPath, File.ReadAllText (projectPath).Replace ("</Project>", prepareTargetContent + "\n</Project>"));

			var properties = GetDefaultProperties (runtimeIdentifiers);
			var result = DotNet.AssertBuildFailure (projectPath, properties, target: rebuild ? "Rebuild" : "Build");
			var expectedError = useProperty
				? "EnableAssemblyILStripping=true is not supported because assembly IL stripping has been removed."
				: "--nostrip:false is not supported because assembly IL stripping has been removed.";
			AssertErrorMessages (BinLog.GetBuildLogErrors (result.BinLogPath).ToArray (), expectedError);
		}

		[Test]
		public void PrepareTargetAfterRebuildClean ()
		{
			Configuration.IgnoreIfIgnoredPlatform (ApplePlatform.iOS);
			Configuration.AssertRuntimeIdentifiersAvailable (ApplePlatform.iOS, "iossimulator-arm64");

			var testDir = Cache.CreateTemporaryDirectory (TestName);
			DotNet.AssertNew (testDir, "ios", TestName);
			var projectPath = Path.Combine (testDir, TestName, $"{TestName}.csproj");
			var preparedFile = Path.Combine (GetObjDir (projectPath, ApplePlatform.iOS, "iossimulator-arm64"), "prepared.txt");
			var prepareTargetContent = """
			  <PropertyGroup>
			    <MaciOSPrepareForBuildDependsOn>$(MaciOSPrepareForBuildDependsOn);GeneratePreparedFile</MaciOSPrepareForBuildDependsOn>
			  </PropertyGroup>
			  <Target Name="GeneratePreparedFile">
			    <MakeDir Directories="$(IntermediateOutputPath)" />
			    <WriteLinesToFile File="$(IntermediateOutputPath)prepared.txt" Lines="prepared" Overwrite="true" />
			    <ItemGroup>
			      <FileWrites Include="$(IntermediateOutputPath)prepared.txt" />
			    </ItemGroup>
			  </Target>
			""";
			File.WriteAllText (projectPath, File.ReadAllText (projectPath).Replace ("</Project>", prepareTargetContent + "\n</Project>"));

			DotNet.AssertBuild (projectPath, GetDefaultProperties ("iossimulator-arm64"), target: "Rebuild");
			Assert.That (preparedFile, Does.Exist, "Preparation output after Rebuild");
		}

	}
}
