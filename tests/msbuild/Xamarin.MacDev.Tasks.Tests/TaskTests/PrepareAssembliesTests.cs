// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.IO;
using System.Linq;

using Microsoft.Build.Utilities;

using NUnit.Framework;

using Xamarin.Tests;
using Xamarin.Utils;

namespace Xamarin.MacDev.Tasks {
	[TestFixture]
	public class PrepareAssembliesTests : TestBase {
		[TestCase ("MSBuildWarningsAsErrors=MT0132")]
		[TestCase ("MSBuildTreatWarningsAsErrors=true")]
		public void PromotedInitializationWarning (string warningOption)
		{
			var optionsPath = CreateTempFile ("warnings.txt");
			File.WriteAllLines (optionsPath, new [] {
				"Platform=iOS",
				$"TargetFramework=.NETCoreApp,Version=v{Configuration.DotNetVersion},Profile=ios",
				"Optimize=unknown-optimization",
				warningOption,
			});
			var task = CreateTask<PrepareAssemblies> ();
			task.OptionsFile = new TaskItem (optionsPath);

			ExecuteTask (task, expectedErrorCount: 1);

			Assert.That (Engine.Logger.ErrorEvents [0].Code, Is.EqualTo ("MT0132"), "Promoted diagnostic");
			Assert.That (Engine.Logger.WarningsEvents, Is.Empty, "No warning or unexpected exception");
		}

		[Test]
		public void ExemptMacInitializationWarning ()
		{
			const ApplePlatform platform = ApplePlatform.MacOSX;
			Configuration.IgnoreIfIgnoredPlatform (platform);
			var optionsPath = CreateTempFile ("warnings.txt");
			File.WriteAllLines (optionsPath, new [] {
				"AreAnyAssembliesTrimmed=false",
				"Platform=macOS",
				"PlatformAssembly=Microsoft.macOS.dll",
				$"TargetFramework={TargetFramework.GetTargetFramework (platform)}",
				$"SdkDevPath={Configuration.XcodeLocation}",
				$"SdkVersion={Configuration.GetSdkVersion (platform)}",
				"Registrar=dynamic",
				"Optimize=unknown-optimization",
				"MSBuildTreatWarningsAsErrors=true",
				"MSBuildWarningsNotAsErrors=MM0132",
			});
			var task = CreateTask<PrepareAssemblies> ();
			task.TargetFrameworkMoniker = TargetFramework.GetTargetFramework (platform).ToString ();
			task.OptionsFile = new TaskItem (optionsPath);
			task.InputAssemblies = Configuration.GetImplementationAssemblies (platform).Select (v => new TaskItem (v)).ToArray ();
			task.OutputDirectory = optionsPath + ".out";

			ExecuteTask (task);

			Assert.That (Engine.Logger.WarningsEvents, Has.Count.EqualTo (1), "Exempt warning");
			Assert.That (Engine.Logger.WarningsEvents [0].Code, Is.EqualTo ("MM0132"), "macOS diagnostic prefix");
		}
	}
}
