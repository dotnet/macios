// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.IO;

using Microsoft.Build.Utilities;

using NUnit.Framework;

using Xamarin.Tests;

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
	}
}
