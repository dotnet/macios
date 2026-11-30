// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.Diagnostics;
using System.Runtime.InteropServices;

using Xamarin.Utils;

namespace Xamarin.Tests;

[TestFixture]
public class RunIPadAppOnMacTest {
	const string specialEnvironmentValue = """literal $HOME $(echo expanded) `echo expanded` "quotes" 'apostrophes' \backslash;second""";
	const string standardOutputFileName = """stdout $HOME `echo expanded` "quotes" 'apostrophes'.txt""";
	[SetUp]
	public void SetUp ()
	{
		if (!OperatingSystem.IsMacOS () || RuntimeInformation.OSArchitecture != Architecture.Arm64)
			Assert.Ignore ("Requires an Apple silicon Mac.");
		Configuration.IgnoreIfIgnoredPlatform (ApplePlatform.iOS);
	}

	string CreateProject (out string directory, string deviceFamilies = "<integer>2</integer>", string runtimeIdentifier = "ios-arm64", string intermediateOutputPath = "")
	{
		directory = Cache.CreateTemporaryDirectory ();
		var project = Path.Combine (directory, "Test.csproj");
		File.WriteAllText (Path.Combine (directory, "Info.plist"), $"""
			<?xml version="1.0" encoding="UTF-8"?>
			<plist version="1.0">
			<dict>
				<key>CFBundleIdentifier</key><string>com.xamarin.ipadonmac</string>
				<key>CFBundleExecutable</key><string>Test App</string>
				<key>MinimumOSVersion</key><string>15.0</string>
				<key>UIDeviceFamily</key><array>{deviceFamilies}</array>
			</dict>
			</plist>
			""");
		File.WriteAllText (project, $$"""
			<Project>
				<Import Project="Sdk.props" Sdk="Microsoft.NET.Sdk" />
				<PropertyGroup>
					<TargetFramework>{{Configuration.DotNetTfm}}-ios</TargetFramework>
					<UseFloatingTargetPlatformVersion>true</UseFloatingTargetPlatformVersion>
					<SupportedOSPlatformVersion>15.0</SupportedOSPlatformVersion>
					<OutputType>Exe</OutputType>
					<ValidateSceneManifest>false</ValidateSceneManifest>
					<RuntimeIdentifier>{{runtimeIdentifier}}</RuntimeIdentifier>
					<StandardOutputPath>$(MSBuildProjectDirectory)/{{System.Security.SecurityElement.Escape (standardOutputFileName.Replace ("$", "%24"))}}</StandardOutputPath>
					<StandardErrorPath>$(MSBuildProjectDirectory)/stderr.txt</StandardErrorPath>
				</PropertyGroup>
				<ItemGroup>
					<RuntimeEnvironmentVariable Include="IPAD_TEST_VARIABLE" Value="value with spaces" />
					<RuntimeEnvironmentVariable Include="IPAD_SPECIAL_VARIABLE" Value="{{System.Security.SecurityElement.Escape (specialEnvironmentValue.Replace (";", "%3B").Replace ("$", "%24"))}}" />
				</ItemGroup>
				<Import Project="Sdk.targets" Sdk="Microsoft.NET.Sdk" />
				<PropertyGroup>
					<IntermediateOutputPath Condition="{{(intermediateOutputPath.Length > 0 ? "true" : "false")}}">{{System.Security.SecurityElement.Escape (intermediateOutputPath.Replace ("$", "%24"))}}</IntermediateOutputPath>
				</PropertyGroup>
				<Target Name="SetFixtureBundlePaths" AfterTargets="_GenerateBundleName">
					<PropertyGroup>
						<_AppBundleName>Test App</_AppBundleName>
						<_AppBundlePath>$(MSBuildProjectDirectory)/input/Test App.app/</_AppBundlePath>
						<_AppBundleManifestPath>$(_AppBundlePath)Info.plist</_AppBundleManifestPath>
					</PropertyGroup>
				</Target>
				<!-- Create an unsigned fixture bundle instead of compiling an app or requiring signing credentials. -->
				<Target Name="Build" DependsOnTargets="_ComputeTargetFrameworkMoniker;_GenerateBundleName">
					<Error Condition="'$(FailBuild)' == 'true'" Text="Intentional build failure." />
					<MakeDir Directories="$(_AppBundlePath)" />
					<Copy SourceFiles="Info.plist" DestinationFiles="$(_AppBundleManifestPath)" />
					<WriteLinesToFile File="$(_AppBundlePath)Test App" Lines="fixture executable" Overwrite="true" />
					<WriteLinesToFile File="build-ran.txt" Lines="Build" />
				</Target>
				<Target Name="RecordWrapper" AfterTargets="_PrepareIPadAppOnMac;_PrepareRunIPadAppOnMac">
					<WriteLinesToFile File="wrapper-path.txt" Lines="$(_IPadAppOnMacBundle)" Overwrite="true" />
					<WriteLinesToFile File="wrapper-files.txt" Lines="@(FileWrites->'%(FullPath)')" Overwrite="true" />
					<WriteLinesToFile File="run-command.txt" Lines="$(RunCommand)" Overwrite="true" />
					<WriteLinesToFile File="run-arguments.txt" Lines="$(RunArguments)" Overwrite="true" />
					<WriteLinesToFile File="run-directory.txt" Lines="$(RunWorkingDirectory)" Overwrite="true" />
				</Target>
				<Target Name="KeepOnlyMacDestination">
					<ItemGroup>
						<Devices Remove="@(Devices)" Condition="'%(Identity)' != '$(_IPadAppOnMacDeviceName)'" />
					</ItemGroup>
				</Target>
				<Target Name="ReplaceLauncher" BeforeTargets="Run;RunIPadAppOnMac" Condition="'$(ReplaceLauncher)' == 'true'">
					<WriteLinesToFile File="$(_IPadAppOnMacLaunchDirectory)launch.sh" Lines="echo launched &gt; launch-ran.txt" Overwrite="true" />
				</Target>
				<Target Name="RecordDevices" AfterTargets="ComputeAvailableDevices;KeepOnlyMacDestination">
					<WriteLinesToFile File="devices.txt" Lines="@(Devices->'%(Identity)|%(Description)|%(Type)|%(UDID)|%(RuntimeIdentifier)')" Overwrite="true" />
				</Target>
			</Project>
			""");
		return project;
	}

	[TestCase ("<integer>2</integer>")]
	[TestCase ("<integer>1</integer><integer>2</integer>")]
	public void BuildsAndWrapsApp (string deviceFamilies)
	{
		var project = CreateProject (out var directory, deviceFamilies);
		DotNet.AssertBuild (project, target: "_PrepareIPadAppOnMac");
		Assert.That (Path.Combine (directory, "build-ran.txt"), Does.Exist, "Build must run before wrapping");

		var wrapper = Path.Combine (directory, File.ReadAllText (Path.Combine (directory, "wrapper-path.txt")).Trim ());
		var wrappedApp = Path.Combine (wrapper, "Wrapper", "Test App.app");
		Assert.That (new DirectoryInfo (Path.Combine (wrapper, "WrappedBundle")).LinkTarget, Is.EqualTo ("Wrapper/Test App.app"), "relative bundle symlink");
		foreach (var name in new [] { "Info.plist", "Test App" }) {
			var original = Path.Combine (directory, "input", "Test App.app", name);
			var copy = Path.Combine (wrappedApp, name);
			Assert.That (File.ReadAllBytes (copy), Is.EqualTo (File.ReadAllBytes (original)), name);
			Assert.That (File.ReadAllLines (Path.Combine (directory, "wrapper-files.txt")), Does.Contain (copy), $"{name} FileWrites");
		}
		Assert.That (File.ReadAllLines (Path.Combine (directory, "wrapper-files.txt")), Does.Contain (Path.Combine (wrapper, "WrappedBundle")), "symlink FileWrites");

		DotNet.AssertBuild (project, target: "_PrepareIPadAppOnMac");
		var secondWrapper = Path.Combine (directory, File.ReadAllText (Path.Combine (directory, "wrapper-path.txt")).Trim ());
		Assert.That (secondWrapper, Is.Not.EqualTo (wrapper), "each invocation must create a fresh wrapper");
		Assert.That (Directory.Exists (wrapper), Is.True, "previous wrapper must not be modified");

		DotNet.AssertBuild (project, target: "Clean");
		Assert.That (Directory.Exists (wrapper), Is.False, "first wrapper cleaned");
		Assert.That (Directory.Exists (secondWrapper), Is.False, "second wrapper cleaned");
	}

	[TestCase ("ios-arm64")]
	[TestCase ("")]
	public void ComputesRunArgumentsWithoutBuildingOrDeploying (string runtimeIdentifier)
	{
		var project = CreateProject (out var directory, runtimeIdentifier: runtimeIdentifier);
		DotNet.AssertBuild (project);
		var properties = new Dictionary<string, string> {
			{ "Device", "My Mac (Designed for iPad)" },
			{ "FailBuild", "true" },
			{ "MlaunchPath", "/must-not-launch-a-device" },
			{ "StandardInputPath", Path.Combine (directory, "input.txt") },
		};
		DotNet.AssertBuild (project, properties, target: "DeployToDevice;ComputeRunArguments");

		Assert.That (File.ReadAllLines (Path.Combine (directory, "build-ran.txt")), Has.Length.EqualTo (1), "must reuse the existing build");
		Assert.That (File.ReadAllText (Path.Combine (directory, "run-command.txt")).Trim (), Is.EqualTo ("/bin/sh"), "launcher");
		Assert.That (File.ReadAllText (Path.Combine (directory, "run-directory.txt")).Trim (), Is.EqualTo (directory), "working directory");
		var arguments = File.ReadAllText (Path.Combine (directory, "run-arguments.txt")).Trim ();
		Assert.That (arguments, Does.EndWith ("launch.sh"), "launcher arguments");
		var launcher = Path.Combine (directory, arguments.Trim ('"'));
		Assert.That (File.ReadAllLines (Path.Combine (directory, "wrapper-files.txt")), Does.Contain (launcher), "launcher FileWrites");
		var script = File.ReadAllText (launcher);
		Assert.That (script, Does.Contain ("--app-arg \"$arg\""), "forward managed application arguments");
		Assert.That (script, Does.Contain ("exec /usr/bin/open '-n' '-W'"), "wait for exit by default");
		Assert.That (script, Does.Contain ($"'--stderr' '{directory}/stderr.txt'"), "stderr override");
		Assert.That (script, Does.Contain ($"'--stdin' '{directory}/input.txt'"), "stdin override");
		Assert.That (script, Does.Contain ("'--env=IPAD_TEST_VARIABLE=value with spaces'"), "runtime environment");

		var argumentProbe = Path.Combine (directory, "arguments.sh");
		File.WriteAllText (argumentProbe, "set -- '' \"$@\" ''\n" + script.Replace ("exec /usr/bin/open", "exec /usr/bin/printf '%s\\n'"));
		var result = Execution.RunAsync ("/bin/sh", [argumentProbe, "argument with spaces", "$literal;argument"], null, Console.Out, workingDirectory: directory).Result;
		Assert.That (result.ExitCode, Is.EqualTo (0), "generated script");
		var argumentsPassed = result.Output.StandardOutput.Split ('\n');
		Assert.That (argumentsPassed, Does.Contain (Path.Combine (directory, standardOutputFileName)), "shell metacharacters in stream paths");
		Assert.That (argumentsPassed, Does.Contain ($"--env=IPAD_SPECIAL_VARIABLE={specialEnvironmentValue}"), "shell metacharacters must be preserved literally");
		var appArguments = argumentsPassed.SkipWhile (v => v != "--args").Skip (1).SkipLast (1).ToArray ();
		Assert.That (appArguments, Is.EqualTo (new [] { "--app-arg", "", "--app-arg", "argument with spaces", "--app-arg", "$literal;argument", "--app-arg", "" }), "native argument/value pairs, including leading and trailing empty arguments");
	}

	[TestCase ("RunIPadAppOnMac")]
	[TestCase ("Run")]
	public void DirectRunPreservesLiteralIntermediatePath (string target)
	{
		var project = CreateProject (out var directory, intermediateOutputPath: "obj/literal $HOME `printf expanded`/");
		var properties = new Dictionary<string, string> {
			{ "Device", "My Mac (Designed for iPad)" },
			{ "ReplaceLauncher", "true" },
		};
		DotNet.AssertBuild (project, properties, target: target == "Run" ? "Build;Run" : target);
		Assert.That (Path.Combine (directory, "launch-ran.txt"), Does.Exist, "direct target must execute the literal launcher path");
	}

	[Test]
	public void ProcessRunPreservesQuotesInIntermediatePath ()
	{
		var project = CreateProject (out var directory, intermediateOutputPath: "obj/\"quoted\"/");
		var arguments = DotNet.GetProperty (project, "RunArguments", target: "_PrepareIPadAppOnMac");
		var wrapper = File.ReadAllText (Path.Combine (directory, "wrapper-path.txt")).Trim ();
		var launcher = Path.Combine (directory, Path.GetDirectoryName (wrapper) ?? throw new InvalidOperationException ("Missing wrapper directory."), "launch.sh");
		File.WriteAllText (launcher, "echo launched > launch-ran.txt\n");
		var startInfo = new ProcessStartInfo ("/bin/sh", arguments) {
			UseShellExecute = false,
			WorkingDirectory = directory,
		};
		using var process = Process.Start (startInfo) ?? throw new InvalidOperationException ("Could not start launcher process.");
		Assert.That (process.WaitForExit (30000), Is.True, "launcher completion");
		Assert.That (process.ExitCode, Is.EqualTo (0), "launcher exit code");
		Assert.That (Path.Combine (directory, "launch-ran.txt"), Does.Exist, "process arguments must preserve quotes in the launcher path");
	}

	[TestCase (true, "")]
	[TestCase (true, "stdout")]
	[TestCase (true, "stderr")]
	[TestCase (false, "")]
	[TestCase (false, "stdout")]
	[TestCase (false, "stderr")]
	public void DefaultsToOutputTerminals (bool terminal, string overriddenStream)
	{
		var project = CreateProject (out var directory);
		var stdout = overriddenStream == "stdout" ? Path.Combine (directory, "custom-stdout.txt") : "";
		var stderr = overriddenStream == "stderr" ? Path.Combine (directory, "custom-stderr.txt") : "";
		var terminalPath = "";
		if (terminal) {
			var runner = Path.Combine (directory, "terminal.sh");
			File.WriteAllText (runner, $"""
				/usr/bin/tty > terminal-path.txt
				exec "{Configuration.DotNetExecutable}" build "{project}" -t:_PrepareIPadAppOnMac -nr:false "-p:StandardOutputPath={stdout}" "-p:StandardErrorPath={stderr}" </dev/null

				""");
			var execution = new Execution {
				FileName = "/usr/bin/script",
				Arguments = ["-q", Path.Combine (directory, "terminal.log"), "/bin/sh", runner],
				WorkingDirectory = directory,
				CloseStandardInput = true,
				Timeout = TimeSpan.FromMinutes (1),
			};
			var result = execution.RunAsync ().Result;
			Assert.That (result.ExitCode, Is.EqualTo (0), result.Output.MergedOutput);
			terminalPath = File.ReadAllText (Path.Combine (directory, "terminal-path.txt")).Trim ();
			Assert.That (terminalPath, Does.StartWith ("/dev/"), "pseudo-terminal");
		} else {
			DotNet.AssertBuild (project, new Dictionary<string, string> {
				{ "StandardOutputPath", stdout },
				{ "StandardErrorPath", stderr },
			}, target: "_PrepareIPadAppOnMac");
		}
		var wrapper = File.ReadAllText (Path.Combine (directory, "wrapper-path.txt")).Trim ();
		var script = File.ReadAllText (Path.Combine (directory, Path.GetDirectoryName (wrapper) ?? throw new InvalidOperationException ("Missing wrapper directory."), "launch.sh"));
		foreach (var (option, path) in new [] { ("stdout", stdout), ("stderr", stderr) }) {
			var expected = path.Length > 0 ? path : terminalPath;
			if (expected.Length > 0)
				Assert.That (script, Does.Contain ($"'--{option}' '{expected}'"), option);
			else
				Assert.That (script, Does.Not.Contain ($"'--{option}'"), option);
		}
	}

	[Test]
	public void MlaunchDoesNotSelectMacAsPhysicalDevice ()
	{
		var project = CreateProject (out var directory);
		var properties = new Dictionary<string, string> {
			{ "MlaunchPath", "/must-not-launch-a-device" },
		};
		var result = DotNet.Execute ("build", project, properties, assert_success: false, target: "Build;ComputeAvailableDevices;KeepOnlyMacDestination;_ComputeMlaunchRunArguments");
		Assert.That (File.ReadAllLines (Path.Combine (directory, "devices.txt")), Has.Length.EqualTo (1), "only the Mac destination remains");
		Assert.That (result.ExitCode, Is.Not.EqualTo (0), "must not compute physical-device arguments for the Mac");
		Assert.That (result.StandardOutput + result.StandardError, Does.Contain ("No applicable and available devices found."), "no physical device");
	}

	[TestCase ("OutputType", "Library")]
	[TestCase ("IsAppExtension", "true")]
	[TestCase ("IsWatchApp", "true")]
	public void DoesNotDiscoverMacForUnsupportedProjects (string property, string value)
	{
		var project = CreateProject (out var directory);
		var properties = new Dictionary<string, string> {
			{ property, value },
		};
		DotNet.AssertBuild (project, properties, target: "ComputeAvailableDevices");
		Assert.That (File.ReadAllText (Path.Combine (directory, "devices.txt")), Does.Not.Contain ("My Mac (Designed for iPad)"), "unsupported project");
	}

	[TestCase ("<integer>2</integer>", "ios-arm64", true)]
	[TestCase ("<integer>1</integer><integer>2</integer>", "ios-arm64", true)]
	[TestCase ("<integer>1</integer>", "ios-arm64", false)]
	[TestCase ("<integer>2</integer>", "iossimulator-arm64", false)]
	[TestCase ("<integer>2</integer>", "", true)]
	public void DiscoversMacDestination (string deviceFamilies, string runtimeIdentifier, bool expected)
	{
		var project = CreateProject (out var directory, deviceFamilies, runtimeIdentifier);
		DotNet.AssertBuild (project, target: "ComputeAvailableDevices");
		var devices = File.ReadAllLines (Path.Combine (directory, "devices.txt"));
		const string mac = "My Mac (Designed for iPad)|My Mac (Designed for iPad)|Mac|My Mac (Designed for iPad)|ios-arm64";
		Assert.That (devices.Contains (mac), Is.EqualTo (expected), "Mac destination");
		Assert.That (File.Exists (Path.Combine (directory, "build-ran.txt")), Is.False, "discovery must not build the app");
	}

	[TestCase ("RuntimeIdentifier", "iossimulator-arm64", false)]
	[TestCase ("OutputType", "Library", false)]
	[TestCase ("IsAppExtension", "true", false)]
	[TestCase ("IsWatchApp", "true", false)]
	[TestCase ("FailBuild", "true", false)]
	[TestCase ("", "", true)]
	public void RejectsInvalidApp (string property, string value, bool iPhoneOnly)
	{
		var project = CreateProject (out var directory, iPhoneOnly ? "<integer>1</integer>" : "<integer>2</integer>");
		var properties = new Dictionary<string, string> ();
		if (property.Length > 0)
			properties [property] = value;
		var result = DotNet.Execute ("build", project, properties, assert_success: false, target: "RunIPadAppOnMac");
		Assert.That (result.ExitCode, Is.Not.EqualTo (0), "invalid invocation must fail");
		var expectedError = property switch {
			"RuntimeIdentifier" => "RunIPadAppOnMac requires an iOS device build.",
			"FailBuild" => "Intentional build failure.",
			"" => "RunIPadAppOnMac requires an app that supports iPad.",
			_ => "RunIPadAppOnMac requires an iOS application project.",
		};
		Assert.That (result.StandardOutput + result.StandardError, Does.Contain (expectedError), "validation error");
		Assert.That (File.Exists (Path.Combine (directory, "build-ran.txt")), Is.EqualTo (iPhoneOnly), "only device family validation requires building");
		Assert.That (File.Exists (Path.Combine (directory, "wrapper-path.txt")), Is.False, "must not prepare or launch a wrapper");
	}
}
