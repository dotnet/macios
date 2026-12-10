// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.IO;
using System.Linq;

using Microsoft.Build.Construction;
using Microsoft.Build.Evaluation;
using Microsoft.Build.Framework;
using NUnit.Framework;

using Xamarin.Tests;

namespace Xamarin.MacDev.Tasks.Tests {
	[TestFixture]
	public class ReadyToRunTests : TestBase {
		[TestCase ("", "", true, 1)]
		[TestCase ("false", "", true, 1)]
		[TestCase ("true", "", true, 3)]
		[TestCase ("true", "false", true, 0)]
		[TestCase ("true", "", false, 0)]
		public void AssemblySelection (string readyToRunNonUserAssemblies, string filterAssemblies, bool debug, int expectedRootCount)
		{
			var tmp = Cache.CreateTemporaryDirectory ();
			var root = ProjectRootElement.Create (Engine.ProjectCollection);
			var properties = root.AddPropertyGroup ();
			properties.AddProperty ("_TaskAssemblyName", typeof (GetCachedFileHash).Assembly.Location);
			properties.AddProperty ("IntermediateOutputPath", tmp + Path.DirectorySeparatorChar);
			properties.AddProperty ("PublishReadyToRun", "true");
			properties.AddProperty ("PublishReadyToRunContainerFormat", "macho");
			properties.AddProperty ("UseMonoRuntime", "false");
			properties.AddProperty ("_BundlerDebug", debug.ToString ());
			properties.AddProperty ("MauiReadyToRunNonUserAssemblies", readyToRunNonUserAssemblies);
			properties.AddProperty ("FilterReadyToRunAssemblies", filterAssemblies);
			root.AddUsingTask ("Xamarin.MacDev.Tasks.GetCachedFileHash", typeof (GetCachedFileHash).Assembly.Location, "");
			foreach (var task in new [] { "Hash", "ReadLinesFromFile", "WriteLinesToFile" })
				root.AddUsingTask (task, "", "Microsoft.Build.Tasks.Core");
			foreach (var name in new [] { "System.Private.CoreLib", "System.Collections", "Package", "App" }) {
				var path = Path.Combine (tmp, name + ".dll");
				File.WriteAllText (path, name);
				var item = root.AddItem ("ResolvedFileToPublish", path);
				if (name != "App")
					item.AddMetadata ("NuGetPackageId", name);
			}
			root.AddImport (Path.Combine (Configuration.RootPath, "dotnet", "targets", "Microsoft.Sdk.R2R.targets"));
			var project = new Project (root, null, null, Engine.ProjectCollection);
			var instance = project.CreateProjectInstance ();
			var logger = new Microsoft.Build.Logging.ConsoleLogger { Verbosity = LoggerVerbosity.Minimal };

			Assert.That (instance.Build ("_SelectR2RAssemblies", new [] { logger }), Is.True, "Assembly selection");
			var roots = instance.GetItems ("PublishReadyToRunCompositeRoots").Select (v => v.EvaluatedInclude).ToArray ();
			Assert.That (roots, Has.Length.EqualTo (expectedRootCount), "Composite roots");
			if (expectedRootCount == 3)
				Assert.That (roots, Is.EquivalentTo (new [] { "System.Private.CoreLib.dll", "System.Collections.dll", "Package.dll" }), "Non-user composite roots");
			else if (expectedRootCount == 1)
				Assert.That (roots, Is.EqualTo (new [] { "System.Private.CoreLib.dll" }), "Default composite root");
			var excluded = instance.GetItems ("PublishReadyToRunExclude").Select (v => v.EvaluatedInclude);
			if (expectedRootCount == 0)
				Assert.That (excluded, Is.Empty, "No user assemblies excluded");
			else
				Assert.That (excluded, Is.EqualTo (new [] { "App.dll" }), "Excluded user assemblies");
			if (expectedRootCount != 3)
				return;

			var hashPath = Path.Combine (tmp, "r2r-input.hash");
			var fullHash = File.ReadAllText (hashPath);
			project.SetProperty ("MauiReadyToRunNonUserAssemblies", "false");
			instance = project.CreateProjectInstance ();
			Assert.That (instance.Build ("_SelectR2RAssemblies", new [] { logger }), Is.True, "Changed composite roots");
			Assert.That (File.ReadAllText (hashPath), Is.Not.EqualTo (fullHash), "Composite roots invalidate the input hash");
			Assert.That (instance.GetPropertyValue ("_R2RInputHashChanged"), Is.EqualTo ("true"), "ReadyToRun recompilation required");
			Assert.That (instance.GetItems ("_ReadyToRunCompilerInputs").Select (v => v.EvaluatedInclude), Does.Contain (hashPath), "Changed hash is a compiler input");

			project.SetProperty ("MauiReadyToRunNonUserAssemblies", "true");
			instance = project.CreateProjectInstance ();
			Assert.That (instance.Build ("_SelectR2RAssemblies", new [] { logger }), Is.True, "Restored composite roots");
			Assert.That (File.ReadAllText (hashPath), Is.EqualTo (fullHash), "Restored non-user composite roots");
			Assert.That (instance.GetPropertyValue ("_R2RInputHashChanged"), Is.EqualTo ("true"), "Enabling the option requires recompilation");

			File.WriteAllText (Path.Combine (tmp, "App.dll"), "Changed user code");
			instance = project.CreateProjectInstance ();
			Assert.That (instance.Build ("_SelectR2RAssemblies", new [] { logger }), Is.True, "Changed user assembly");
			Assert.That (instance.GetPropertyValue ("_R2RInputHashChanged"), Is.EqualTo ("false"), "User-only changes skip recompilation");
		}
	}
}
