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
		Project CreateProject (string tmp, string readyToRunNonUserAssemblies, string filterAssemblies, bool debug, bool importCommonTargets = false)
		{
			var root = ProjectRootElement.Create (Engine.ProjectCollection);
			// IncrementalClean needs a project file name (for its list of written files) and an output directory.
			if (importCommonTargets)
				root.FullPath = Path.Combine (tmp, "App.csproj");
			var properties = root.AddPropertyGroup ();
			properties.AddProperty ("_TaskAssemblyName", typeof (GetCachedFileHash).Assembly.Location);
			properties.AddProperty ("IntermediateOutputPath", tmp + Path.DirectorySeparatorChar);
			if (importCommonTargets) {
				properties.AddProperty ("OutputPath", Path.Combine (tmp, "bin") + Path.DirectorySeparatorChar);
				properties.AddProperty ("TargetFrameworkIdentifier", ".NETCoreApp");
			}
			properties.AddProperty ("PublishReadyToRun", "true");
			properties.AddProperty ("PublishReadyToRunContainerFormat", "macho");
			properties.AddProperty ("UseMonoRuntime", "false");
			properties.AddProperty ("_BundlerDebug", debug.ToString ());
			properties.AddProperty ("MauiReadyToRunNonUserAssemblies", readyToRunNonUserAssemblies);
			properties.AddProperty ("FilterReadyToRunAssemblies", filterAssemblies);
			root.AddUsingTask ("Xamarin.MacDev.Tasks.GetCachedFileHash", typeof (GetCachedFileHash).Assembly.Location, "");
			foreach (var task in new [] { "Hash", "ReadLinesFromFile", "WriteLinesToFile", "Delete", "Touch", "Error", "ConvertToAbsolutePath", "FindUnderPath", "RemoveDuplicates" })
				root.AddUsingTask (task, "", "Microsoft.Build.Tasks.Core");
			foreach (var name in new [] { "System.Private.CoreLib", "System.Collections", "Package", "App" }) {
				var path = Path.Combine (tmp, name + ".dll");
				File.WriteAllText (path, name);
				var item = root.AddItem ("ResolvedFileToPublish", path);
				if (name != "App")
					item.AddMetadata ("NuGetPackageId", name);
			}
			// Placeholders for the .NET SDK's targets, which are imported before ours.
			var prepareTarget = root.AddTarget ("_PrepareForReadyToRunCompilation");
			prepareTarget.BeforeTargets = "_CreateR2RImages";
			var pgoPath = Path.Combine (tmp, "profile.mibc");
			File.WriteAllText (pgoPath, "profile");
			root.AddItem ("PublishReadyToRunPgoFiles", pgoPath);
			var runtimePackPgoPath = Path.Combine (tmp, "runtime.mibc");
			File.WriteAllText (runtimePackPgoPath, "runtime profile");
			// The .NET SDK computes the final list of PGO files, including the ones from the runtime pack, before compiling.
			var pgoFiles = prepareTarget.AddItemGroup ();
			pgoFiles.AddItem ("_ReadyToRunPgoFiles", "@(PublishReadyToRunPgoFiles)");
			pgoFiles.AddItem ("_ReadyToRunPgoFiles", runtimePackPgoPath).Condition = "'$(PublishReadyToRunUseRuntimePackOptimizationData)' != 'false'";
			var compileItem = root.AddItem ("_ReadyToRunCompileList", Path.Combine (tmp, "Package.dll"));
			compileItem.AddMetadata ("OutputR2RImage", Path.Combine (tmp, "compiled.r2r"));
			compileItem.AddMetadata ("OutputPDBImage", Path.Combine (tmp, "compiled.pdb"));
			// Like the .NET 11 SDK, only use timestamps to decide whether to compile.
			var compileTarget = root.AddTarget ("_CreateR2RImages");
			compileTarget.Inputs = "@(_ReadyToRunCompileList);@(_ReadyToRunPgoFiles);" + Path.Combine (tmp, "App.dll");
			compileTarget.Outputs = "%(_ReadyToRunCompileList.OutputR2RImage);%(_ReadyToRunCompileList.OutputPDBImage)";
			var compile = compileTarget.AddTask ("WriteLinesToFile");
			compile.SetParameter ("File", "%(_ReadyToRunCompileList.OutputR2RImage)");
			compile.SetParameter ("Lines", "compiled");
			compile.SetParameter ("Overwrite", "true");
			var compilePdb = compileTarget.AddTask ("WriteLinesToFile");
			compilePdb.SetParameter ("File", "%(_ReadyToRunCompileList.OutputPDBImage)");
			compilePdb.SetParameter ("Lines", "compiled");
			compilePdb.SetParameter ("Overwrite", "true");
			var interrupt = compileTarget.AddTask ("Error");
			interrupt.Condition = "'$(InterruptCompilation)' == 'true'";
			interrupt.SetParameter ("Text", "Simulated interruption after writing compiler outputs.");
			compileTarget.AddItemGroup ().AddItem ("_ReadyToRunCompilationFailures", "failed").Condition = "'$(FailCompilation)' == 'true'";
			if (importCommonTargets) {
				// The in-process MSBuild doesn't ship the common targets, so use the ones from the .NET SDK we build with.
				var sdkDirectory = Directory.GetDirectories (Path.Combine (Configuration.DOTNET_DIR, "sdk")).Single ();
				root.AddImport (Path.Combine (sdkDirectory, "Microsoft.Common.CurrentVersion.targets"));
			}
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

			instance = project.CreateProjectInstance ();
			Assert.That (instance.Build ("_SelectR2RAssemblies", new [] { logger }), Is.True, "Retry after interrupted build");
			Assert.That (instance.GetPropertyValue ("_R2RInputHashChanged"), Is.EqualTo ("true"), "Interrupted build still requires recompilation");
			var outputPath = Path.Combine (tmp, "compiled.r2r");
			var pdbPath = Path.Combine (tmp, "compiled.pdb");
			File.WriteAllText (outputPath, "stale");
			File.SetLastWriteTimeUtc (outputPath, System.DateTime.UtcNow.AddMinutes (1));
			Assert.That (instance.Build ("_CreateR2RImages", new [] { logger }), Is.True, "Retried compilation");
			Assert.That (File.ReadAllText (outputPath).Trim (), Is.EqualTo ("compiled"), "Missing hash forces compilation of existing outputs");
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
				Assert.That (File.ReadAllText (outputPath).Trim (), Is.EqualTo ("compiled"), message);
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
			Assert.That (File.ReadAllText (outputPath).Trim (), Is.EqualTo ("compiled"), "A PGO profile regenerated after selection forces compilation");

			var generatedPgoPath = Path.Combine (tmp, "generated.mibc");
			project.AddItem ("PublishReadyToRunPgoFiles", generatedPgoPath);
			instance = project.CreateProjectInstance ();
			Assert.That (instance.Build ("_SelectR2RAssemblies", new [] { logger }), Is.True, "PGO profile that doesn't exist yet");
			File.WriteAllText (generatedPgoPath, "generated profile");
			File.WriteAllText (outputPath, "stale");
			File.SetLastWriteTimeUtc (outputPath, System.DateTime.UtcNow.AddMinutes (1));
			Assert.That (instance.Build ("_CreateR2RImages", new [] { logger }), Is.True, "Build after generating the PGO profile");
			Assert.That (File.ReadAllText (outputPath).Trim (), Is.EqualTo ("compiled"), "A PGO profile generated after selection forces compilation");

			instance = project.CreateProjectInstance ();
			Assert.That (instance.Build (new [] { "_SelectR2RAssemblies", "_CreateR2RImages" }, new [] { logger }), Is.True, "Build with the generated PGO profile");
			Assert.That (hashPath, Does.Exist, "Saved hash with the generated PGO profile");

			File.Delete (pdbPath);
			instance = project.CreateProjectInstance ();
			Assert.That (instance.Build (new [] { "_SelectR2RAssemblies", "_PrepareForReadyToRunCompilation" }, new [] { logger }), Is.True, "Interrupted build with a missing output");
			Assert.That (hashPath, Does.Not.Exist, "A missing output invalidates the saved hash");
			File.WriteAllText (pdbPath, "stale");
			instance = project.CreateProjectInstance ();
			Assert.That (instance.Build (new [] { "_SelectR2RAssemblies", "_CreateR2RImages" }, new [] { logger }), Is.True, "Retry after a missing output");
			Assert.That (File.ReadAllText (pdbPath).Trim (), Is.EqualTo ("compiled"), "A partially written output is compiled again");

			project.SetProperty ("FilterReadyToRunAssemblies", "false");
			instance = project.CreateProjectInstance ();
			Assert.That (instance.Build (new [] { "_SelectR2RAssemblies", "_CreateR2RImages" }, new [] { logger }), Is.True, "Build without filtering");
			Assert.That (hashPath, Does.Not.Exist, "A build without filtering deletes the saved hash");
		}

		[TestCase (true, false)]
		[TestCase (false, false)]
		[TestCase (true, true)]
		[TestCase (false, true)]
		public void RetryAfterInterruptedCompilation (bool filterAssemblies, bool incrementalClean)
		{
			var tmp = Cache.CreateTemporaryDirectory ();
			var project = CreateProject (tmp, "true", filterAssemblies.ToString (), true, incrementalClean);
			var logger = new Microsoft.Build.Logging.ConsoleLogger { Verbosity = LoggerVerbosity.Minimal };
			// Like a real build, run IncrementalClean after compiling, so that it records the files each successful build writes.
			var targets = incrementalClean
				? new [] { "_SelectR2RAssemblies", "_CreateR2RImages", "IncrementalClean" }
				: new [] { "_SelectR2RAssemblies", "_CreateR2RImages" };
			var outputPath = Path.Combine (tmp, "compiled.r2r");
			var pdbPath = Path.Combine (tmp, "compiled.pdb");
			var pgoPath = Path.Combine (tmp, "profile.mibc");
			Assert.That (project.CreateProjectInstance ().Build (targets, new [] { logger }), Is.True, "Initial compilation");

			// A future timestamp forces compilation even when the profile contents are unchanged.
			File.SetLastWriteTimeUtc (pgoPath, DateTime.UtcNow.AddMinutes (1));
			project.SetProperty ("InterruptCompilation", "true");
			Assert.That (project.CreateProjectInstance ().Build (targets, new [] { logger }), Is.False, "Interrupted compilation");
			if (incrementalClean) {
				// IncrementalClean deletes files that earlier builds recorded in FileWrites, unless the current build records them too.
				// A build without ReadyToRun records neither the marker nor the compiler outputs.
				project.SetProperty ("PublishReadyToRun", "false");
				Assert.That (project.CreateProjectInstance ().Build ("IncrementalClean", new [] { logger }), Is.True, "Build without ReadyToRun");
				Assert.That (Path.Combine (tmp, "r2r-compilation-in-progress"), Does.Exist, "The build without ReadyToRun keeps the in-progress marker");
				project.SetProperty ("PublishReadyToRun", "true");
			}
			File.WriteAllText (outputPath, "incomplete");
			File.SetLastWriteTimeUtc (pgoPath, DateTime.UtcNow.AddMinutes (-1));
			// Leave both outputs newer than every input, as they could be after an interruption.
			File.SetLastWriteTimeUtc (outputPath, DateTime.UtcNow.AddMinutes (1));
			File.SetLastWriteTimeUtc (pdbPath, DateTime.UtcNow.AddMinutes (1));
			project.SetProperty ("InterruptCompilation", "false");
			Assert.That (project.CreateProjectInstance ().Build (targets, new [] { logger }), Is.True, "Retried compilation");
			Assert.That (File.ReadAllText (outputPath).Trim (), Is.EqualTo ("compiled"), "Retry replaces the incomplete output");
			project.SetProperty ("InterruptCompilation", "true");
			Assert.That (project.CreateProjectInstance ().Build (targets, new [] { logger }), Is.True, "An unchanged build skips compilation after a successful retry");
		}
	}
}
