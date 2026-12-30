// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Xml.Linq;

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
		FileHelpers.CopyDirectory (Path.Combine (Configuration.SourceRoot, "tests", "dotnet", "RunIPadAppOnMac"), directory);
		var manifest = Path.Combine (directory, "Info.plist");
		var plist = XDocument.Load (manifest);
		plist.Descendants ("array").Single ().ReplaceNodes (XElement.Parse ($"<array>{deviceFamilies}</array>").Nodes ());
		plist.Save (manifest);

		var project = Path.Combine (directory, "RunIPadAppOnMac.csproj");
		var document = XDocument.Load (project);
		document.Descendants ("TargetFramework").Single ().Value = $"{Configuration.DotNetTfm}-ios";
		document.Descendants ("RuntimeIdentifier").Single ().Value = runtimeIdentifier;
		if (intermediateOutputPath.Length > 0)
			document.Root?.Add (new XElement ("PropertyGroup", new XElement ("IntermediateOutputPath", intermediateOutputPath.Replace ("$", "%24"))));
		document.Save (project);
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
		Assert.That (argumentsPassed.Where (v => v.StartsWith ("--env=")), Is.EquivalentTo (new [] {
			"--env=IPAD_TEST_VARIABLE=value with spaces",
			"--env=IPAD_INLINE_VARIABLE=inline=value with spaces",
			"--env=IPAD_EMPTY_VARIABLE=",
			$"--env=IPAD_SPECIAL_VARIABLE={specialEnvironmentValue}",
		}), "runtime environment assignments");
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
		var executable = Path.Combine (directory, "shell $HOME `printf expanded` \"quotes\" 'apostrophes'");
		File.CreateSymbolicLink (executable, "/bin/sh");
		var properties = new Dictionary<string, string> {
			{ "Device", "My Mac (Designed for iPad)" },
			{ "ReplaceLauncher", "true" },
			{ "TestRunCommand", executable.Replace ("\"", "%22") },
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
			{ "UseTestDevices", "true" },
		};
		var result = DotNet.Execute ("build", project, properties, assert_success: false, target: "Build;ComputeAvailableDevices;KeepOnlyMacDestination;_ComputeMlaunchRunArguments");
		Assert.That (File.ReadAllLines (Path.Combine (directory, "devices.txt")), Has.Length.EqualTo (1), "only the Mac destination remains");
		Assert.That (result.ExitCode, Is.Not.EqualTo (0), "must not compute physical-device arguments for the Mac");
		Assert.That (result.StandardOutput + result.StandardError, Does.Contain ("No applicable and available devices found."), "no physical device");
	}

	[TestCase ("OutputType", "Library")]
	[TestCase ("IsAppExtension", "true")]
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
		var properties = new Dictionary<string, string> ();
		// The Mac isn't listed if this machine has exactly one connected device.
		if (runtimeIdentifier == "ios-arm64")
			properties ["UseTestDevices"] = "true";
		DotNet.AssertBuild (project, properties, target: "ComputeAvailableDevices");
		var devices = File.ReadAllLines (Path.Combine (directory, "devices.txt"));
		const string mac = "My Mac (Designed for iPad)|My Mac (Designed for iPad)|Mac|My Mac (Designed for iPad)|ios-arm64";
		Assert.That (devices.Contains (mac), Is.EqualTo (expected), "Mac destination");
		if (expected)
			Assert.That (devices [0], Is.EqualTo (mac), "Mac destination must come first");
		Assert.That (File.Exists (Path.Combine (directory, "build-ran.txt")), Is.False, "discovery must not build the app");
	}

	[TestCase ("", true)]
	[TestCase ("phone", false)]
	[TestCase ("phone|tablet", true)]
	public void MacDoesNotPreventAutomaticDeviceSelection (string testDevices, bool listsMac)
	{
		var project = CreateProject (out var directory);
		var properties = new Dictionary<string, string> {
			{ "UseTestDevices", "true" },
			{ "TestDevices", testDevices },
		};
		DotNet.AssertBuild (project, properties, target: "ComputeAvailableDevices");
		var devices = File.ReadAllLines (Path.Combine (directory, "devices.txt")).Select (v => v.Split ('|') [0]);
		var expected = testDevices.Split ('|', StringSplitOptions.RemoveEmptyEntries).ToList ();
		if (listsMac)
			expected.Add ("My Mac (Designed for iPad)");
		Assert.That (devices, Is.EquivalentTo (expected), "devices");
	}

	[TestCase ("RuntimeIdentifier", "iossimulator-arm64", false)]
	[TestCase ("OutputType", "Library", false)]
	[TestCase ("IsAppExtension", "true", false)]
	[TestCase ("RunWithOpen", "false", false)]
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
			"RunWithOpen" => "Running an iPad app on a Mac requires the 'open' command.",
			"FailBuild" => "Intentional build failure.",
			"" => "RunIPadAppOnMac requires an app that supports iPad.",
			_ => "RunIPadAppOnMac requires an iOS application project.",
		};
		Assert.That (result.StandardOutput + result.StandardError, Does.Contain (expectedError), "validation error");
		var expectedCode = property switch {
			"RuntimeIdentifier" => "MT7307",
			"RunWithOpen" => "MT7311",
			"FailBuild" => "",
			"" => "MT7309",
			_ => "MT7308",
		};
		if (expectedCode.Length > 0)
			Assert.That (BinLog.GetBuildLogErrors (result.BinLogPath).Select (v => v.Code), Does.Contain (expectedCode), "diagnostic code");
		Assert.That (File.Exists (Path.Combine (directory, "build-ran.txt")), Is.EqualTo (iPhoneOnly), "only device family validation requires building");
		Assert.That (File.Exists (Path.Combine (directory, "wrapper-path.txt")), Is.False, "must not prepare or launch a wrapper");
	}
}
