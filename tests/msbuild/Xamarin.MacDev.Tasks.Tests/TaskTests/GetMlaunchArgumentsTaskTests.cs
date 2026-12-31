// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.IO;
using System.Linq;
using System.Text;

using Microsoft.Build.Utilities;

using NUnit.Framework;

using Xamarin.Tests;
using Xamarin.Utils;

#nullable enable

namespace Xamarin.MacDev.Tasks {
	[TestFixture]
	public class GetMlaunchArgumentsTaskTests : TestBase {

		[Test]
		public void SelectSimulatorDeviceUsesFirstAvailableSimulator ()
		{
			var task = CreateTask<GetMlaunchArguments> ();
			task.TargetFrameworkMoniker = TargetFramework.GetTargetFramework (ApplePlatform.iOS).ToString ();
			task.AppManifestPath = CreateAppManifest (1, 2);
			task.Devices = CreateDevices (
				("DEVICE-1", "Connected iPhone", "Device"),
				("SIM-2", "Preferred Simulator", "Simulator"),
				("SIM-1", "Another Simulator", "Simulator")
			);
			task.LaunchApp = "MySimpleApp.app";
			task.MlaunchPath = "/usr/bin/false";
			task.SdkIsSimulator = true;
			task.SdkVersion = "26.2";
			task.WaitForExit = true;

			ExecuteTask (task);

			Assert.That (task.MlaunchArguments, Does.Contain ("--device :v2:udid=SIM-2"));
		}

		[Test]
		public void ExplicitDeviceDoesNotRequireDeviceDiscovery ()
		{
			var task = CreateTask<GetMlaunchArguments> ();
			task.TargetFrameworkMoniker = TargetFramework.GetTargetFramework (ApplePlatform.iOS).ToString ();
			task.AppManifestPath = CreateAppManifest (1, 2);
			task.DeviceName = "explicit-device";
			task.InstallApp = "MySimpleApp.app";
			task.MlaunchPath = "/usr/bin/false";

			ExecuteTask (task);

			Assert.That (task.MlaunchArguments, Does.Contain ("--devname explicit-device"));
		}

		[Test]
		public void RunTargetAndScriptPassLiteralBundlePath ()
		{
			var projectDirectoryName = "Parent's $HOME [draft]; notes";
			var directory = CreateRunProject (projectDirectoryName, out var project, out var script);

			var expectedArguments = GetExpectedArguments (directory, projectDirectoryName);
			var exitCode = ExecutionHelper.Execute (DotNet.Executable, ["msbuild", project, "-t:Run", "-nodeReuse:false"], out StringBuilder output, directory, TimeSpan.FromMinutes (5));
			Assert.That (exitCode, Is.EqualTo (0), output.ToString ());
			Assert.That (File.ReadAllLines (Path.Combine (directory, "arguments.txt")), Is.EqualTo (expectedArguments.Append ("--")), "Run arguments");

			File.Delete (Path.Combine (directory, "arguments.txt"));
			exitCode = ExecutionHelper.Execute ("/bin/sh", [script], out output, directory, TimeSpan.FromMinutes (1));
			Assert.That (exitCode, Is.EqualTo (0), output.ToString ());
			Assert.That (File.ReadAllLines (Path.Combine (directory, "arguments.txt")), Is.EqualTo (expectedArguments), "Script arguments");
		}

		[Test]
		public void RunTargetAndScriptPassBackslashes ()
		{
			var environmentVariable = """
				<ItemGroup>
					<RuntimeEnvironmentVariable Include="TEST_VALUE" Value="a\b" />
				</ItemGroup>
				""";
			var directory = CreateRunProject ("Project", out var project, out var script, environmentVariable);

			var exitCode = ExecutionHelper.Execute (DotNet.Executable, ["msbuild", project, "-t:Run", "-nodeReuse:false"], out StringBuilder output, directory, TimeSpan.FromMinutes (5));
			Assert.That (exitCode, Is.EqualTo (0), output.ToString ());
			Assert.That (File.ReadAllLines (Path.Combine (directory, "arguments.txt")), Does.Contain ("--setenv=TEST_VALUE=a\\b"), "Run arguments");

			File.Delete (Path.Combine (directory, "arguments.txt"));
			exitCode = ExecutionHelper.Execute ("/bin/sh", [script], out output, directory, TimeSpan.FromMinutes (1));
			Assert.That (exitCode, Is.EqualTo (0), output.ToString ());
			Assert.That (File.ReadAllLines (Path.Combine (directory, "arguments.txt")), Does.Contain ("--setenv=TEST_VALUE=a\\b"), "Script arguments");
		}

		[Test]
		public void RunTargetHonorsRunCommandOverride ()
		{
			var overrideTarget = """
				<Target Name="OverrideRunCommand" AfterTargets="ComputeRunArguments">
					<PropertyGroup>
						<RunCommand>$(RunWorkingDirectory)/other-launcher</RunCommand>
					</PropertyGroup>
				</Target>
				""";
			var directory = CreateRunProject ("Project", out var project, out _, overrideTarget);
			CreateLauncher (directory, "other-launcher", "other-arguments.txt");

			var exitCode = ExecutionHelper.Execute (DotNet.Executable, ["msbuild", project, "-t:Run", "-nodeReuse:false"], out StringBuilder output, directory, TimeSpan.FromMinutes (5));
			Assert.That (exitCode, Is.EqualTo (0), output.ToString ());
			Assert.That (File.ReadAllLines (Path.Combine (directory, "other-arguments.txt")), Is.EqualTo (GetExpectedArguments (directory, "Project").Append ("--")), "Run arguments");
			Assert.That (Path.Combine (directory, "arguments.txt"), Does.Not.Exist, "Default launcher");
		}

		static string [] GetExpectedArguments (string directory, string projectDirectoryName)
		{
			return ["--launchdev", Path.Combine (directory, projectDirectoryName, "App.app") + "/", "--devname", "explicit-device", "--wait-for-exit:true"];
		}

		static string CreateLauncher (string directory, string name, string outputFile)
		{
			if (!OperatingSystem.IsMacOS ())
				throw new PlatformNotSupportedException ();

			var launcher = Path.Combine (directory, name);
			File.WriteAllText (launcher, $"#!/bin/sh\nprintf '%s\\n' \"$@\" > {outputFile}\n");
			File.SetUnixFileMode (launcher, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
			return launcher;
		}

		// Creates a project that runs the mobile Run target with a launcher that writes its arguments to 'arguments.txt'.
		static string CreateRunProject (string projectDirectoryName, out string project, out string script, string extraTargets = "")
		{
			if (!OperatingSystem.IsMacOS ())
				Assert.Ignore ("The mobile Run target requires macOS.");

			var directory = Cache.CreateTemporaryDirectory ();
			var projectDirectory = Path.Combine (directory, projectDirectoryName);
			Directory.CreateDirectory (projectDirectory);
			project = Path.Combine (projectDirectory, "run.proj");
			script = Path.Combine (directory, "launch.sh");
			var launcher = CreateLauncher (directory, "test-launcher", "arguments.txt");

			var targets = Path.Combine (Configuration.RootPath, "dotnet", "targets", "Microsoft.Sdk.Mobile.targets");
			File.WriteAllText (project, $$"""
				<Project>
					<UsingTask TaskName="Xamarin.MacDev.Tasks.GetMlaunchArguments" AssemblyFile="{{typeof (GetMlaunchArguments).Assembly.Location}}" />
					<PropertyGroup>
						<Device>explicit-device</Device>
						<MlaunchPath>{{launcher}}</MlaunchPath>
						<MlaunchRunScript>{{script}}</MlaunchRunScript>
						<RunWorkingDirectory>{{directory}}</RunWorkingDirectory>
						<_AppBundleManifestPath>$(MSBuildProjectFullPath)</_AppBundleManifestPath>
						<_AppBundlePath>App.app</_AppBundlePath>
						<_ComputedTargetFrameworkMoniker>{{TargetFramework.GetTargetFramework (ApplePlatform.iOS)}}</_ComputedTargetFrameworkMoniker>
						<_MlaunchCaptureOutput>false</_MlaunchCaptureOutput>
						<_SdkIsSimulator>false</_SdkIsSimulator>
						<_SdkVersion>26.2</_SdkVersion>
					</PropertyGroup>
					<Import Project="{{targets}}" />
					<Target Name="DeployToDevice" />
					<Target Name="_PrepareRunMobile" />
					<Target Name="ComputeRunArguments" DependsOnTargets="_ComputeMlaunchRunArguments" />
					{{extraTargets}}
				</Project>
				""");
			return directory;
		}

		[Test]
		public void ErrorsIfDevicesItemGroupIsEmpty ()
		{
			var task = CreateTask<GetMlaunchArguments> ();
			task.TargetFrameworkMoniker = TargetFramework.GetTargetFramework (ApplePlatform.iOS).ToString ();
			task.AppManifestPath = CreateAppManifest (1, 2);
			task.Devices = CreateDevices (
				("DEVICE-2", "Connected iPhone", "Device")
			);
			task.DiscardedDevices = CreateDiscardedDevices (
				("SIM-1", "Unsupported Simulator", "Simulator", "Device is not an iPad, but the app only supports iPads"),
				("DEVICE-1", "Old Phone", "Device", "Device OS version '17.0' is lower than the app's minimum OS version '18.0'")
			);
			task.LaunchApp = "MySimpleApp.app";
			task.MlaunchPath = "/usr/bin/false";
			task.SdkIsSimulator = true;
			task.SdkVersion = "26.2";
			task.WaitForExit = true;

			ExecuteTask (task, expectedErrorCount: 1);

			Assert.That (Engine.Logger.ErrorEvents [0].Message, Does.Contain ("No applicable and available devices found."));
			Assert.That (Engine.Logger.ErrorEvents [0].Code, Is.EqualTo ("MT7258"), "Code");
			Assert.That (Engine.Logger.ErrorEvents [0].Message, Does.Contain ("Unsupported Simulator (SIM-1): Device is not an iPad, but the app only supports iPads"));
			Assert.That (Engine.Logger.ErrorEvents [0].Message, Does.Not.Contain ("Connected iPhone"));
			Assert.That (Engine.Logger.ErrorEvents [0].Message, Does.Not.Contain ("Old Phone"));
		}

		[Test]
		public void HelpListsDiscardedDevicesWhenNoDevicesAreAvailable ()
		{
			var task = CreateTask<GetMlaunchArguments> ();
			task.TargetFrameworkMoniker = TargetFramework.GetTargetFramework (ApplePlatform.iOS).ToString ();
			task.AppManifestPath = CreateAppManifest (1, 2);
			task.Devices = CreateDevices (
				("DEVICE-2", "Connected iPhone", "Device")
			);
			task.DiscardedDevices = CreateDiscardedDevices (
				("SIM-1", "Unsupported Simulator", "Simulator", "Device is not an iPad, but the app only supports iPads"),
				("DEVICE-1", "Old Phone", "Device", "Device OS version '17.0' is lower than the app's minimum OS version '18.0'")
			);
			task.Help = "true";
			task.MlaunchPath = "/usr/bin/false";
			task.SdkIsSimulator = true;
			task.SdkVersion = "26.2";

			ExecuteTask (task);

			Assert.That (Engine.Logger.WarningsEvents [0].Message, Does.Contain ("The following devices were discarded:"));
			Assert.That (Engine.Logger.WarningsEvents [0].Code, Is.EqualTo ("MT7259"), "Code");
			Assert.That (Engine.Logger.WarningsEvents [0].Message, Does.Contain ("Unsupported Simulator (SIM-1): Device is not an iPad, but the app only supports iPads"));
			Assert.That (Engine.Logger.WarningsEvents [0].Message, Does.Contain ("Connected iPhone"));
			Assert.That (Engine.Logger.WarningsEvents [0].Message, Does.Contain ("Old Phone (DEVICE-1): Device OS version '17.0' is lower than the app's minimum OS version '18.0'"));
		}

		static TaskItem [] CreateDevices (params (string Udid, string Name, string Type) [] devices)
		{
			return devices.Select (v => {
				return CreateDevice (v.Udid, v.Name, v.Type);
			}).ToArray ();
		}

		static TaskItem [] CreateDiscardedDevices (params (string Udid, string Name, string Type, string DiscardedReason) [] devices)
		{
			return devices.Select (v => CreateDevice (v.Udid, v.Name, v.Type, v.DiscardedReason)).ToArray ();
		}

		static TaskItem CreateDevice (string udid, string name, string type, string? discardedReason = null)
		{
			var item = new TaskItem (udid);
			item.SetMetadata ("Description", name);
			item.SetMetadata ("Name", name);
			item.SetMetadata ("Type", type);
			item.SetMetadata ("UDID", udid);
			if (!string.IsNullOrEmpty (discardedReason))
				item.SetMetadata ("DiscardedReason", discardedReason);
			return item;
		}

		static string CreateAppManifest (params int [] deviceFamilies)
		{
			var appManifestPath = Path.Combine (Cache.CreateTemporaryDirectory ("msbuild-tests"), "Info.plist");
			var plist = new StringBuilder ();
			plist.AppendLine (@"<?xml version=""1.0"" encoding=""UTF-8""?>");
			plist.AppendLine (@"<!DOCTYPE plist PUBLIC ""-//Apple//DTD PLIST 1.0//EN"" ""http://www.apple.com/DTDs/PropertyList-1.0.dtd"">");
			plist.AppendLine (@"<plist version=""1.0"">");
			plist.AppendLine ("<dict>");
			plist.AppendLine ("\t<key>UIDeviceFamily</key>");
			plist.AppendLine ("\t<array>");
			foreach (var family in deviceFamilies)
				plist.AppendLine ($"\t\t<integer>{family}</integer>");
			plist.AppendLine ("\t</array>");
			plist.AppendLine ("</dict>");
			plist.AppendLine ("</plist>");
			File.WriteAllText (appManifestPath, plist.ToString ());
			return appManifestPath;
		}
	}
}
