// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Xamarin.Utils;

namespace Xamarin.Tests {
	[TestFixture]
	public class WarningPropertiesTest : TestBaseClass {
		[TestCase ("", false, "", "", false, 1)]
		[TestCase ("MT7172", false, "", "", false, 0)]
		[TestCase ("CS1234,MT7172", true, "", "", false, 0)]
		[TestCase ("", true, "", "", true, 0)]
		[TestCase ("", false, "MT7172", "", true, 0)]
		[TestCase ("", true, "", "MT7172", false, 1)]
		[TestCase ("", true, "MT7172", "MT7172", false, 1)]
		[TestCase ("", false, "MT7172", "MT7172", true, 0)]
		public void MSBuildTasks (string noWarn, bool treatWarningsAsErrors, string warningsAsErrors, string warningsNotAsErrors, bool fails, int warningCount)
		{
			var directory = Cache.CreateTemporaryDirectory ();
			var projectPath = Path.Combine (directory, "Warnings.proj");
			var targetsPath = Path.Combine (Configuration.RootPath, "msbuild", "Xamarin.Shared", "Xamarin.Shared.targets");
			File.WriteAllText (projectPath, $"""
				<Project DefaultTargets="Build">
					<PropertyGroup>
						<_TaskAssemblyName>$(MSBuildToolsPath)/Microsoft.Build.Tasks.Core.dll</_TaskAssemblyName>
						<NoWarn>{noWarn}</NoWarn>
						<TreatWarningsAsErrors>{treatWarningsAsErrors}</TreatWarningsAsErrors>
						<WarningsAsErrors>{warningsAsErrors}</WarningsAsErrors>
						<WarningsNotAsErrors>{warningsNotAsErrors}</WarningsNotAsErrors>
						<MSBuildWarningsAsMessages>MT9001</MSBuildWarningsAsMessages>
						<MSBuildWarningsAsErrors>MT9002</MSBuildWarningsAsErrors>
						<MSBuildWarningsNotAsErrors>MT9003</MSBuildWarningsNotAsErrors>
					</PropertyGroup>
					<Import Project="{targetsPath}" />
					<Target Name="Restore" />
					<Target Name="Build">
						<Error Condition="'$(_AppleMSBuildWarningsAsMessages)' != '{noWarn.Replace (',', ';')}'" Text="Incorrect private warning suppression property" />
						<Error Condition="'$(_AppleMSBuildWarningsAsErrors)' != '{warningsAsErrors.Replace (',', ';')}'" Text="Incorrect private warning promotion property" />
						<Error Condition="'$(_AppleMSBuildWarningsNotAsErrors)' != '{warningsNotAsErrors.Replace (',', ';')}'" Text="Incorrect private warning exemption property" />
						<Error Condition="'$(_AppleMSBuildTreatWarningsAsErrors)' != '{treatWarningsAsErrors}'" Text="Incorrect private global warning property" />
						<Warning Code="MT9001" Text="Previously suppressed warning" />
						<Warning Code="MT7172" Text="Test warning" />
					</Target>
				</Project>
				""");
			var result = fails ? DotNet.AssertBuildFailure (projectPath) : DotNet.AssertBuild (projectPath);
			var warnings = BinLog.GetBuildLogWarnings (result.BinLogPath).ToArray ();
			Assert.That (warnings.Length, Is.EqualTo (warningCount), "Warning count");
			var errors = BinLog.GetBuildLogErrors (result.BinLogPath).ToArray ();
			Assert.That (errors.Length, Is.EqualTo (fails ? 1 : 0), "Error count");
			if (fails)
				Assert.That (errors [0].Code, Is.EqualTo ("MT7172"), "Promoted warning code");
		}

		[Test]
		[TestCase ("cs", "0168", "CS0168", "class C { void M () { int unused; } }")]
		[TestCase ("cs", "168", "CS0168", "class C { void M () { int unused; } }")]
		[TestCase ("cs", "CS0168", "CS0168", "class C { void M () { int unused; } }")]
		[TestCase ("cs", "nullable", "CS8603", "class C { string M () => null; }")]
		[TestCase ("fs", "25", "FS0025", "module Test\nlet f x = match x with | 0 -> 0")]
		public void CompilerWarningExemptions (string language, string exemption, string diagnosticCode, string source)
		{
			var directory = Cache.CreateTemporaryDirectory ();
			var projectPath = Path.Combine (directory, $"Warnings.{language}proj");
			var targetsPath = Path.Combine (Configuration.RootPath, "msbuild", "Xamarin.Shared", "Xamarin.Shared.targets");
			File.WriteAllText (Path.Combine (directory, $"Test.{language}"), source);
			File.WriteAllText (projectPath, $"""
				<Project Sdk="Microsoft.NET.Sdk">
					<PropertyGroup>
						<TargetFramework>{Configuration.DotNetTfm}</TargetFramework>
						<_TaskAssemblyName>$(MSBuildToolsPath)/Microsoft.Build.Tasks.Core.dll</_TaskAssemblyName>
						<Nullable>enable</Nullable>
						<EnableDefaultCompileItems>false</EnableDefaultCompileItems>
						<TreatWarningsAsErrors>true</TreatWarningsAsErrors>
						<WarningsNotAsErrors>{exemption};MT7172</WarningsNotAsErrors>
					</PropertyGroup>
					<ItemGroup>
						<Compile Include="Test.{language}" />
					</ItemGroup>
					<Import Project="{targetsPath}" />
					<Target Name="AppleWarning" BeforeTargets="CoreCompile">
						<Warning Code="MT7172" Text="Exempt Apple warning" />
					</Target>
				</Project>
				""");
			var result = DotNet.AssertBuild (projectPath);
			var warnings = BinLog.GetBuildLogWarnings (result.BinLogPath).ToArray ();
			Assert.That (warnings.Select (v => v.Code), Is.EquivalentTo (new [] { diagnosticCode, "MT7172" }), "Exempt warnings");
		}

		[Test]
		public void TrimmerWarningExemption ()
		{
			var directory = Cache.CreateTemporaryDirectory ();
			var projectPath = Path.Combine (directory, "Warnings.csproj");
			var targetsPath = Path.Combine (Configuration.RootPath, "msbuild", "Xamarin.Shared", "Xamarin.Shared.targets");
			File.WriteAllText (Path.Combine (directory, "Test.cs"), """
				using System.Diagnostics.CodeAnalysis;
				class Test {
					static void Main () => TrimUnsafe ();
					[RequiresUnreferencedCode ("Test trimmer warning")]
					static void TrimUnsafe () { }
				}
				""");
			File.WriteAllText (projectPath, $"""
				<Project Sdk="Microsoft.NET.Sdk">
					<PropertyGroup>
						<TargetFramework>{Configuration.DotNetTfm}</TargetFramework>
						<OutputType>Exe</OutputType>
						<RuntimeIdentifier>osx-arm64</RuntimeIdentifier>
						<PublishTrimmed>true</PublishTrimmed>
						<EnableTrimAnalyzer>false</EnableTrimAnalyzer>
						<TreatWarningsAsErrors>true</TreatWarningsAsErrors>
						<ILLinkTreatWarningsAsErrors>false</ILLinkTreatWarningsAsErrors>
						<_TaskAssemblyName>$(MSBuildToolsPath)/Microsoft.Build.Tasks.Core.dll</_TaskAssemblyName>
					</PropertyGroup>
					<Import Project="{targetsPath}" />
				</Project>
				""");
			var result = DotNet.AssertPublish (projectPath);
			Assert.That (BinLog.GetBuildLogWarnings (result.BinLogPath).Select (v => v.Code), Does.Contain ("IL2026"), "Trimmer opt-out");
		}

		[TestCase ("", "", true, 0)]
		[TestCase ("MT7172", "", false, 0)]
		[TestCase ("", "MT7172", false, 1)]
		public void SdkLocationWarning (string noWarn, string warningsNotAsErrors, bool fails, int warningCount)
		{
			const ApplePlatform platform = ApplePlatform.MacOSX;
			Configuration.IgnoreIfIgnoredPlatform (platform);
			var directory = Cache.CreateTemporaryDirectory ();
			var projectPath = Path.Combine (directory, "Warnings.proj");
			var targetsPath = Path.Combine (Configuration.RootPath, "msbuild", "Xamarin.Shared", "Xamarin.Shared.targets");
			var sdkRoot = Configuration.GetSdkRoot (platform);
			var taskAssembly = Path.Combine (sdkRoot, "msbuild", Configuration.DotNetTfm, "Xamarin.MacDev.Tasks.dll");
			File.WriteAllText (projectPath, $"""
				<Project DefaultTargets="Build">
					<PropertyGroup>
						<_TaskAssemblyName>{taskAssembly}</_TaskAssemblyName>
						<TreatWarningsAsErrors>true</TreatWarningsAsErrors>
						<NoWarn>MT7173;MT7174;{noWarn}</NoWarn>
						<WarningsNotAsErrors>{warningsNotAsErrors}</WarningsNotAsErrors>
					</PropertyGroup>
					<Import Project="{targetsPath}" />
					<Target Name="Restore" />
					<Target Name="Build">
						<DetectSdkLocations
							SdkDevPath="{Configuration.XcodeLocation}"
							SdkIsSimulator="false"
							TargetFrameworkMoniker="{TargetFramework.GetTargetFramework (platform)}"
							XamarinSdkRoot="{sdkRoot}"
						/>
					</Target>
				</Project>
				""");
			var result = DotNet.Execute ("build", projectPath, null, assert_success: !fails, environmentVariables: new Dictionary<string, string?> {
				{ "MD_APPLE_SDK_ROOT", Configuration.XcodeLocation },
			});
			if (fails)
				Assert.That (result.ExitCode, Is.Not.EqualTo (0), "Build result");
			Assert.That (BinLog.GetBuildLogWarnings (result.BinLogPath).Count (), Is.EqualTo (warningCount), "Warning count");
			Assert.That (BinLog.GetBuildLogErrors (result.BinLogPath).Select (v => v.Code), Is.EqualTo (fails ? new [] { "MT7172" } : []), "Promoted warning");
		}

		[Test]
		public void MultilineAssemblyPreparerOptions ()
		{
			var directory = Cache.CreateTemporaryDirectory ();
			var targetsPath = Path.Combine (Configuration.RootPath, "dotnet", "targets", "Xamarin.Shared.Sdk.targets");
			var warningKeys = new [] { "MSBuildNoWarn=", "MSBuildTreatWarningsAsErrors=", "MSBuildWarningsAsErrors=", "MSBuildWarningsNotAsErrors=" };
			var warningOptions = string.Join (";", File.ReadAllLines (targetsPath).Select (v => v.Trim ()).Where (v => warningKeys.Any (key => v.StartsWith (key, StringComparison.Ordinal))));
			var projectPath = Path.Combine (directory, "Warnings.proj");
			var optionsPath = Path.Combine (directory, "options.txt");
			File.WriteAllText (projectPath, $"""
				<Project DefaultTargets="Build">
					<PropertyGroup>
						<NoWarn>CS1234;MT1234&#xD;&#xA;MT1235</NoWarn>
						<TreatWarningsAsErrors>true</TreatWarningsAsErrors>
						<WarningsAsErrors>MT1236;&#xA;MT1237</WarningsAsErrors>
						<WarningsNotAsErrors>MT1238&#xD;MT1239</WarningsNotAsErrors>
					</PropertyGroup>
					<Target Name="Restore" />
					<Target Name="Build">
						<WriteLinesToFile File="{optionsPath}" Lines="{warningOptions}" Overwrite="true" />
					</Target>
				</Project>
				""");
			DotNet.AssertBuild (projectPath);
			Assert.That (File.ReadAllLines (optionsPath), Is.EqualTo (new [] {
				"MSBuildNoWarn=CS1234,MT1234,,MT1235",
				"MSBuildTreatWarningsAsErrors=true",
				"MSBuildWarningsAsErrors=MT1236,,MT1237",
				"MSBuildWarningsNotAsErrors=MT1238,MT1239",
			}), "Each warning option must remain on one configuration line");
		}
	}
}
