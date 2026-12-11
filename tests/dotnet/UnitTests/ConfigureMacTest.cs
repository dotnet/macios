// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

#nullable enable

using System.Security.AccessControl;
using System.Security.Principal;
using System.Text.RegularExpressions;

using Microsoft.Build.Framework;

namespace Xamarin.Tests {
	[TestFixture]
	public class ConfigureMacTest : TestBaseClass {
		// Secret files must be accessible only by their owner, otherwise the tasks fail with RMAC1006.
		static void MakeFilePrivate (string path)
		{
			if (OperatingSystem.IsWindows ()) {
				using var identity = WindowsIdentity.GetCurrent ();
				var user = identity.User ?? throw new InvalidOperationException ("Unable to get the current user's SID.");
				var security = new FileSecurity ();
				security.SetAccessRuleProtection (true, false);
				security.AddAccessRule (new FileSystemAccessRule (user, FileSystemRights.FullControl, AccessControlType.Allow));
				new FileInfo (path).SetAccessControl (security);
			} else {
				File.SetUnixFileMode (path, UnixFileMode.UserRead | UnixFileMode.UserWrite);
			}
		}

		[Test]
		[Category ("WindowsInclusive")]
		public void RejectInvalidPort ()
		{
			Configuration.IgnoreIfIgnoredPlatform (ApplePlatform.iOS);

			var project = GetProjectPath ("MySimpleApp", "iossimulator-arm64", ApplePlatform.iOS, out _);
			var properties = GetDefaultProperties (includeRemoteProperties: false);
			properties ["ServerAddress"] = "127.0.0.1";
			properties ["ServerUser"] = "placeholder";
			properties ["ServerSshPort"] = "0";

			var result = DotNet.AssertBuildFailure (project, properties, target: "ConfigureMac");
			var errors = BinLog.GetBuildLogErrors (result.BinLogPath).ToArray ();
			Assert.That (errors.Select (v => v.Code), Does.Contain ("RMAC1001"), "Invalid SSH port");
		}

		[Test]
		[Category ("WindowsInclusive")]
		[TestCase ("SubscribeToDeviceUpdates", "The 'DeviceUpdatesPipeName' property must be set to the name of a named pipe created by the caller.")]
		[TestCase ("StreamDeviceLog", "The 'DeviceLogPipeName' property must be set to the name of a named pipe created by the caller.")]
		public void RequirePipeName (string target, string expectedError)
		{
			Configuration.IgnoreIfIgnoredPlatform (ApplePlatform.iOS);

			var project = GetProjectPath ("MySimpleApp", "iossimulator-arm64", ApplePlatform.iOS, out _);
			var properties = GetDefaultProperties (includeRemoteProperties: false);
			properties ["Device"] = "placeholder";

			var result = DotNet.AssertBuildFailure (project, properties, target: target);
			var errors = BinLog.GetBuildLogErrors (result.BinLogPath).Select (v => v.Message).ToArray ();
			Assert.That (errors, Does.Contain (expectedError), "Missing pipe name");
		}

		[Test]
		[Category ("WindowsInclusive")]
		public void ConfigureSigningRequiresOutputDirectoryForFiles ()
		{
			Configuration.IgnoreIfIgnoredPlatform (ApplePlatform.iOS);

			var project = GetProjectPath ("MySimpleApp", "iossimulator-arm64", ApplePlatform.iOS, out _);
			var keyFile = Path.Combine (Cache.CreateTemporaryDirectory (), "AuthKey.p8");
			File.WriteAllText (keyFile, "placeholder");
			MakeFilePrivate (keyFile);
			var properties = GetDefaultProperties (includeRemoteProperties: false);
			properties ["AppStoreConnectIssuerId"] = "placeholder-issuer";
			properties ["AppStoreConnectKeyId"] = "placeholder-key";
			properties ["AppStoreConnectKeyFile"] = keyFile;
			properties ["TeamId"] = "placeholder-team";
			properties ["SaveSigningToFiles"] = "true";
			properties ["ConfigureSigningDevices"] = "placeholder-udid-1;placeholder-udid-2";

			// The request (including the bundle identifier from ApplicationId) is validated first, so this
			// error shows that the target passed the inputs to the task. Nothing is sent to Apple.
			var result = DotNet.AssertBuildFailure (project, properties, target: "ConfigureSigning");
			var errors = BinLog.GetBuildLogErrors (result.BinLogPath).Select (v => v.Message).ToArray ();
			Assert.That (errors, Is.EqualTo (new [] { "The 'SigningOutputDirectory' property is required when the signing identity is saved to files." }), "Errors");

			var devices = BinLog.ReadBuildEvents (result.BinLogPath)
				.OfType<TaskParameterEventArgs> ()
				.Where (v => v.Kind == TaskParameterMessageKind.TaskInput && v.ItemType == "Devices")
				.SelectMany (v => v.Items.Cast<ITaskItem> ())
				.Select (v => v.ItemSpec);
			Assert.That (devices, Is.EqualTo (new [] { "placeholder-udid-1", "placeholder-udid-2" }), "Devices");
		}

		[Test]
		public void ComputeRemoteRunArguments ()
		{
			Configuration.IgnoreIfIgnoredPlatform (ApplePlatform.iOS);

			var project = GetProjectPath ("MySimpleApp", "iossimulator-arm64", ApplePlatform.iOS, out _);
			Clean (project);
			// The proxy isn't run here, any existing file will do.
			var proxyPath = project;
			var properties = GetDefaultProperties (includeRemoteProperties: false);
			properties ["ServerAddress"] = "127.0.0.1";
			properties ["ServerUser"] = "placeholder";
			properties ["RemoteDotNetRoot"] = "/placeholder/dotnet";
			properties ["Device"] = "placeholder-udid";
			properties ["XamarinDebugPort"] = "10000";
			properties ["IOSDebuggerPort"] = "10001";
			properties ["_RemoteRunProxyPath"] = proxyPath;

			var rv = DotNet.AssertBuild (project, properties, target: "ComputeRunArguments");

			var targets = BinLog.GetAllTargets (rv.BinLogPath).Where (v => !v.Skipped).Select (v => v.TargetName).ToArray ();
			Assert.That (targets, Does.Not.Contain ("ComputeAvailableDevices"), "No device enumeration when Device is set");
			Assert.That (targets, Does.Not.Contain ("_ComputeMlaunchRunArguments"), "No local mlaunch arguments");

			Assert.That (BinLog.TryFindPropertyValue (rv.BinLogPath, "RunArguments", out var runArguments), Is.True, "RunArguments");
			runArguments ??= "";
			var match = Regex.Match (runArguments, "^\"(?<proxy>[^\"]+)\" \"@(?<rsp>[^\"]+remote-run\\.rsp)\"$");
			Assert.That (match.Success, Is.True, $"RunArguments: {runArguments}");
			Assert.That (match.Groups ["proxy"].Value, Is.EqualTo (proxyPath), "Proxy path");
			var responseFile = match.Groups ["rsp"].Value;

			var lines = File.ReadAllLines (responseFile);
			Assert.That (lines, Does.Contain ("ServerAddress=127.0.0.1"), "ServerAddress");
			Assert.That (lines, Does.Contain ("ServerSshPort=22"), "ServerSshPort");
			Assert.That (lines, Does.Contain ("RemoteDotNetRoot=/placeholder/dotnet"), "RemoteDotNetRoot");
			Assert.That (lines, Does.Contain ("Device=placeholder-udid"), "Device");
			Assert.That (lines, Does.Contain ("SdkIsSimulator=true"), "SdkIsSimulator");
			Assert.That (lines, Does.Contain ("WaitForExit=true"), "WaitForExit");
			Assert.That (lines, Does.Contain ("DebugPort=10000"), "DebugPort");
			Assert.That (lines, Has.None.StartsWith ("HotReloadPort="), "No HotReloadPort");
			Assert.That (lines, Has.None.Contains ("__XAMARIN_DEBUG_"), "No Mono debug settings");
			Assert.That (lines, Has.Some.StartsWith ("AppBundleRelativePath=bin/Debug/"), "AppBundleRelativePath");
			Assert.That (lines, Has.None.StartsWith ("ServerPasswordFile="), "No empty values");
		}

		[Test]
		public void ComputeRemoteRunArgumentsRequiresDevice ()
		{
			Configuration.IgnoreIfIgnoredPlatform (ApplePlatform.iOS);

			var project = GetProjectPath ("MySimpleApp", "iossimulator-arm64", ApplePlatform.iOS, out _);
			var properties = GetDefaultProperties (includeRemoteProperties: false);
			properties ["ServerAddress"] = "127.0.0.1";
			properties ["ServerUser"] = "placeholder";
			properties ["RemoteDotNetRoot"] = "/placeholder/dotnet";

			var rv = DotNet.AssertBuildFailure (project, properties, target: "ComputeRunArguments");
			var errors = BinLog.GetBuildLogErrors (rv.BinLogPath).Select (v => v.Message).ToArray ();
			Assert.That (errors, Does.Contain ("The 'Device' property must be set to the UDID or name of the device or simulator to run the app on when running the app on a remote Mac."), "Missing device");
		}
	}
}
