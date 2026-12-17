// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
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
		Project CreateProject (string tmp, string readyToRunNonUserAssemblies, string filterAssemblies, bool debug)
		{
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
			foreach (var task in new [] { "Hash", "ReadLinesFromFile", "WriteLinesToFile", "Delete", "Touch", "Error" })
				root.AddUsingTask (task, "", "Microsoft.Build.Tasks.Core");
			foreach (var name in new [] { "System.Private.CoreLib", "System.Collections", "Package", "App" }) {
				var path = Path.Combine (tmp, name + ".dll");
				File.WriteAllText (path, name);
				var item = root.AddItem ("ResolvedFileToPublish", path);
				if (name != "App")
					item.AddMetadata ("NuGetPackageId", name);
			}
			properties.AddProperty ("CompilerArguments", "initial");
			// Placeholders for the .NET SDK's targets, which are imported before ours: the compiler arguments cache file is an input to the compilation.
			var argumentsCachePath = "$(IntermediateOutputPath)$(MSBuildProjectName).ReadyToRunCompilerArguments.cache";
			var argumentsTarget = root.AddTarget ("_CreateReadyToRunCompilerArgumentsCacheFile");
			argumentsTarget.BeforeTargets = "_CreateR2RImages";
			argumentsTarget.AddPropertyGroup ().AddProperty ("_ReadyToRunCompilerArgumentsHash", "$(CompilerArguments)");
			var writeArguments = argumentsTarget.AddTask ("WriteLinesToFile");
			writeArguments.SetParameter ("File", argumentsCachePath);
			writeArguments.SetParameter ("Lines", "$(_ReadyToRunCompilerArgumentsHash)");
			writeArguments.SetParameter ("Overwrite", "true");
			writeArguments.SetParameter ("WriteOnlyWhenDifferent", "true");
			var pgoPath = Path.Combine (tmp, "profile.mibc");
			File.WriteAllText (pgoPath, "profile");
			root.AddItem ("PublishReadyToRunPgoFiles", pgoPath);
			var runtimePackPgoPath = Path.Combine (tmp, "runtime.mibc");
			File.WriteAllText (runtimePackPgoPath, "runtime profile");
			// The .NET SDK computes the final list of PGO files, including the ones from the runtime pack, before compiling.
			var pgoFiles = argumentsTarget.AddItemGroup ();
			pgoFiles.AddItem ("_ReadyToRunPgoFiles", "@(PublishReadyToRunPgoFiles)");
			pgoFiles.AddItem ("_ReadyToRunPgoFiles", runtimePackPgoPath).Condition = "'$(PublishReadyToRunUseRuntimePackOptimizationData)' != 'false'";
			var compileItem = root.AddItem ("_ReadyToRunCompileList", "App.dll");
			compileItem.AddMetadata ("OutputR2RImage", Path.Combine (tmp, "compiled.r2r"));
			compileItem.AddMetadata ("AdditionalOutputs", Path.Combine (tmp, "component.dll"));
			var compileTarget = root.AddTarget ("_CreateR2RImages");
			compileTarget.Inputs = "@(_ReadyToRunCompilerInputs);" + argumentsCachePath + ";@(_ReadyToRunPgoFiles);" + Path.Combine (tmp, "App.dll");
			compileTarget.Outputs = "$(IntermediateOutputPath)compiled.r2r;$(IntermediateOutputPath)component.dll";
			var compile = compileTarget.AddTask ("WriteLinesToFile");
			compile.SetParameter ("File", "$(IntermediateOutputPath)compiled.r2r");
			compile.SetParameter ("Lines", "$(CompilerArguments)");
			compile.SetParameter ("Overwrite", "true");
			var compileComponent = compileTarget.AddTask ("WriteLinesToFile");
			compileComponent.SetParameter ("File", "$(IntermediateOutputPath)component.dll");
			compileComponent.SetParameter ("Lines", "$(CompilerArguments)");
			compileComponent.SetParameter ("Overwrite", "true");
			var interrupt = compileTarget.AddTask ("Error");
			interrupt.Condition = "'$(InterruptCompilation)' == 'true'";
			interrupt.SetParameter ("Text", "Simulated interruption after writing compiler outputs.");
			compileTarget.AddItemGroup ().AddItem ("_ReadyToRunCompilationFailures", "failed").Condition = "'$(FailCompilation)' == 'true'";
			root.AddImport (Path.Combine (Configuration.RootPath, "dotnet", "targets", "Microsoft.Sdk.R2R.targets"));
			return new Project (root, null, null, Engine.ProjectCollection);
		}

		[TestCase ("", "", true, 1)]
		[TestCase ("false", "", true, 1)]
		[TestCase ("true", "", true, 3)]
		[TestCase ("true", "false", true, 0)]
		[TestCase ("true", "", false, 0)]
		public void AssemblySelection (string readyToRunNonUserAssemblies, string filterAssemblies, bool debug, int expectedRootCount)
		{
			var tmp = Cache.CreateTemporaryDirectory ();
			var project = CreateProject (tmp, readyToRunNonUserAssemblies, filterAssemblies, debug);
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

			var hashPath = Path.Combine (tmp, "r2r-compiled-input.hash");
			Assert.That (hashPath, Does.Not.Exist, "Selection does not save the hash");
			Assert.That (instance.Build ("_CreateR2RImages", new [] { logger }), Is.True, "Initial compilation");
			var fullHash = File.ReadAllText (hashPath);
			project.SetProperty ("MauiReadyToRunNonUserAssemblies", "false");
			instance = project.CreateProjectInstance ();
			Assert.That (instance.Build ("_SelectR2RAssemblies", new [] { logger }), Is.True, "Changed composite roots");
			Assert.That (hashPath, Does.Not.Exist, "Composite roots invalidate the saved hash");
			Assert.That (instance.GetPropertyValue ("_R2RInputHashChanged"), Is.EqualTo ("true"), "ReadyToRun recompilation required");
			Assert.That (instance.GetItems ("_ReadyToRunCompilerInputs").Select (v => v.EvaluatedInclude), Does.Contain (hashPath), "Changed hash is a compiler input");

			instance = project.CreateProjectInstance ();
			Assert.That (instance.Build ("_SelectR2RAssemblies", new [] { logger }), Is.True, "Retry after interrupted build");
			Assert.That (instance.GetPropertyValue ("_R2RInputHashChanged"), Is.EqualTo ("true"), "Interrupted build still requires recompilation");
			var outputPath = Path.Combine (tmp, "compiled.r2r");
			var componentPath = Path.Combine (tmp, "component.dll");
			File.WriteAllText (outputPath, "stale");
			File.SetLastWriteTimeUtc (outputPath, System.DateTime.UtcNow.AddMinutes (1));
			Assert.That (instance.Build ("_CreateR2RImages", new [] { logger }), Is.True, "Retried compilation");
			Assert.That (File.ReadAllText (outputPath).Trim (), Is.EqualTo ("initial"), "Missing hash forces compilation of existing outputs");
			Assert.That (File.ReadAllText (hashPath), Is.Not.EqualTo (fullHash), "Successful compilation saves the changed hash");

			project.SetProperty ("MauiReadyToRunNonUserAssemblies", "true");
			project.SetProperty ("FailCompilation", "true");
			instance = project.CreateProjectInstance ();
			Assert.That (instance.Build (new [] { "_SelectR2RAssemblies", "_CreateR2RImages" }, new [] { logger }), Is.True, "Reported compilation failure");
			Assert.That (hashPath, Does.Not.Exist, "Failed compilation does not save the hash");

			project.SetProperty ("FailCompilation", "false");
			instance = project.CreateProjectInstance ();
			Assert.That (instance.Build ("_SelectR2RAssemblies", new [] { logger }), Is.True, "Restored composite roots");
			Assert.That (instance.GetPropertyValue ("_R2RInputHashChanged"), Is.EqualTo ("true"), "Enabling the option requires recompilation");
			Assert.That (instance.Build ("_CreateR2RImages", new [] { logger }), Is.True, "Restored compilation");
			Assert.That (File.ReadAllText (hashPath), Is.EqualTo (fullHash), "Restored non-user composite roots");

			File.WriteAllText (Path.Combine (tmp, "App.dll"), "Changed user code");
			instance = project.CreateProjectInstance ();
			Assert.That (instance.Build ("_SelectR2RAssemblies", new [] { logger }), Is.True, "Changed user assembly");
			Assert.That (instance.GetPropertyValue ("_R2RInputHashChanged"), Is.EqualTo ("false"), "User-only changes skip recompilation");
			File.WriteAllText (outputPath, "existing");
			File.SetLastWriteTimeUtc (outputPath, System.DateTime.UtcNow.AddMinutes (-1));
			Assert.That (instance.Build ("_CreateR2RImages", new [] { logger }), Is.True, "Build after user-only change");
			Assert.That (File.ReadAllText (outputPath), Is.EqualTo ("existing"), "User-only changes don't compile");
			Assert.That (hashPath, Does.Exist, "User-only changes keep the saved hash");

			void AssertCompiledAfterStaleOutput (string message)
			{
				File.WriteAllText (outputPath, "stale");
				File.SetLastWriteTimeUtc (outputPath, System.DateTime.UtcNow.AddMinutes (1));
				instance = project.CreateProjectInstance ();
				Assert.That (instance.Build (new [] { "_SelectR2RAssemblies", "_CreateR2RImages" }, new [] { logger }), Is.True, message);
				Assert.That (File.ReadAllText (outputPath).Trim (), Is.EqualTo ("initial"), message);
			}

			var pgoPath = Path.Combine (tmp, "profile.mibc");
			File.WriteAllText (pgoPath, "changed profile");
			AssertCompiledAfterStaleOutput ("Changed PGO profile");

			File.WriteAllText (Path.Combine (tmp, "runtime.mibc"), "changed runtime profile");
			AssertCompiledAfterStaleOutput ("Changed runtime pack PGO profile");

			project.SetProperty ("PublishReadyToRunUseRuntimePackOptimizationData", "false");
			AssertCompiledAfterStaleOutput ("Disabled runtime pack PGO profiles");

			instance = project.CreateProjectInstance ();
			Assert.That (instance.Build ("_SelectR2RAssemblies", new [] { logger }), Is.True, "Selection before regenerating a PGO profile");
			File.WriteAllText (outputPath, "stale");
			File.SetLastWriteTimeUtc (outputPath, System.DateTime.UtcNow.AddMinutes (-1));
			File.WriteAllText (pgoPath, "regenerated profile");
			Assert.That (instance.Build ("_CreateR2RImages", new [] { logger }), Is.True, "Build after regenerating a PGO profile");
			Assert.That (File.ReadAllText (outputPath).Trim (), Is.EqualTo ("initial"), "A PGO profile regenerated after selection forces compilation");

			var generatedPgoPath = Path.Combine (tmp, "generated.mibc");
			project.AddItem ("PublishReadyToRunPgoFiles", generatedPgoPath);
			instance = project.CreateProjectInstance ();
			Assert.That (instance.Build ("_SelectR2RAssemblies", new [] { logger }), Is.True, "PGO profile that doesn't exist yet");
			File.WriteAllText (generatedPgoPath, "generated profile");
			File.WriteAllText (outputPath, "stale");
			File.SetLastWriteTimeUtc (outputPath, System.DateTime.UtcNow.AddMinutes (1));
			Assert.That (instance.Build ("_CreateR2RImages", new [] { logger }), Is.True, "Build after generating the PGO profile");
			Assert.That (File.ReadAllText (outputPath).Trim (), Is.EqualTo ("initial"), "A PGO profile generated after selection forces compilation");

			instance = project.CreateProjectInstance ();
			Assert.That (instance.Build (new [] { "_SelectR2RAssemblies", "_CreateR2RImages" }, new [] { logger }), Is.True, "Build with the generated PGO profile");
			Assert.That (hashPath, Does.Exist, "Saved hash with the generated PGO profile");

			File.Delete (componentPath);
			instance = project.CreateProjectInstance ();
			Assert.That (instance.Build (new [] { "_SelectR2RAssemblies", "_CreateReadyToRunCompilerArgumentsCacheFile" }, new [] { logger }), Is.True, "Interrupted build with a missing output");
			Assert.That (hashPath, Does.Not.Exist, "A missing output invalidates the saved hash");
			File.WriteAllText (componentPath, "stale");
			instance = project.CreateProjectInstance ();
			Assert.That (instance.Build (new [] { "_SelectR2RAssemblies", "_CreateR2RImages" }, new [] { logger }), Is.True, "Retry after a missing output");
			Assert.That (File.ReadAllText (componentPath).Trim (), Is.EqualTo ("initial"), "A partially written output is compiled again");

			project.SetProperty ("CompilerArguments", "changed");
			instance = project.CreateProjectInstance ();
			Assert.That (instance.Build ("_CreateReadyToRunCompilerArgumentsCacheFile", new [] { logger }), Is.True, "Interrupted build with changed compiler arguments");
			// The interrupted build may have written some outputs, so they can be newer than the compiler arguments.
			File.WriteAllText (outputPath, "stale");
			File.SetLastWriteTimeUtc (outputPath, System.DateTime.UtcNow.AddMinutes (1));
			instance = project.CreateProjectInstance ();
			Assert.That (instance.Build (new [] { "_SelectR2RAssemblies", "_CreateR2RImages" }, new [] { logger }), Is.True, "Retry after changing compiler arguments");
			Assert.That (File.ReadAllText (outputPath).Trim (), Is.EqualTo ("changed"), "Changed compiler arguments force compilation");

			project.SetProperty ("CompilerArguments", "interrupted");
			instance = project.CreateProjectInstance ();
			Assert.That (instance.Build ("_CreateReadyToRunCompilerArgumentsCacheFile", new [] { logger }), Is.True, "Interrupted build with other compiler arguments");
			File.WriteAllText (outputPath, "stale");
			File.SetLastWriteTimeUtc (outputPath, System.DateTime.UtcNow.AddMinutes (1));
			project.SetProperty ("CompilerArguments", "changed");
			instance = project.CreateProjectInstance ();
			Assert.That (instance.Build (new [] { "_SelectR2RAssemblies", "_CreateR2RImages" }, new [] { logger }), Is.True, "Retry with the previous compiler arguments");
			Assert.That (File.ReadAllText (outputPath).Trim (), Is.EqualTo ("changed"), "Restored compiler arguments force compilation");

			project.SetProperty ("FilterReadyToRunAssemblies", "false");
			instance = project.CreateProjectInstance ();
			Assert.That (instance.Build (new [] { "_SelectR2RAssemblies", "_CreateR2RImages" }, new [] { logger }), Is.True, "Build without filtering");
			Assert.That (hashPath, Does.Not.Exist, "A build without filtering deletes the saved hash");
		}

		[TestCase (true)]
		[TestCase (false)]
		public void RetryAfterInterruptedCompilation (bool filterAssemblies)
		{
			var tmp = Cache.CreateTemporaryDirectory ();
			var project = CreateProject (tmp, "true", filterAssemblies.ToString (), true);
			var logger = new Microsoft.Build.Logging.ConsoleLogger { Verbosity = LoggerVerbosity.Minimal };
			var targets = new [] { "_SelectR2RAssemblies", "_CreateR2RImages" };
			var outputPath = Path.Combine (tmp, "compiled.r2r");
			var componentPath = Path.Combine (tmp, "component.dll");
			var pgoPath = Path.Combine (tmp, "profile.mibc");
			Assert.That (project.CreateProjectInstance ().Build (targets, new [] { logger }), Is.True, "Initial compilation");

			// A future timestamp forces compilation even when the profile contents are unchanged.
			File.SetLastWriteTimeUtc (pgoPath, DateTime.UtcNow.AddMinutes (1));
			project.SetProperty ("InterruptCompilation", "true");
			Assert.That (project.CreateProjectInstance ().Build (targets, new [] { logger }), Is.False, "Interrupted compilation");
			File.WriteAllText (outputPath, "incomplete");
			File.SetLastWriteTimeUtc (pgoPath, DateTime.UtcNow.AddMinutes (-1));
			// Leave both outputs newer than every input, as they could be after an interruption.
			File.SetLastWriteTimeUtc (outputPath, DateTime.UtcNow.AddMinutes (1));
			File.SetLastWriteTimeUtc (componentPath, DateTime.UtcNow.AddMinutes (1));
			project.SetProperty ("InterruptCompilation", "false");
			Assert.That (project.CreateProjectInstance ().Build (targets, new [] { logger }), Is.True, "Retried compilation");
			Assert.That (File.ReadAllText (outputPath).Trim (), Is.EqualTo ("initial"), "Retry replaces the incomplete output");
			project.SetProperty ("InterruptCompilation", "true");
			Assert.That (project.CreateProjectInstance ().Build (targets, new [] { logger }), Is.True, "An unchanged build skips compilation after a successful retry");
		}
	}
}
