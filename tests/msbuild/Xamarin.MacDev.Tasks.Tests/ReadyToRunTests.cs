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
			foreach (var task in new [] { "Hash", "ReadLinesFromFile", "WriteLinesToFile", "Delete", "Touch" })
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
			compileTarget.AddItemGroup ().AddItem ("_ReadyToRunCompilationFailures", "failed").Condition = "'$(FailCompilation)' == 'true'";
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
				File.SetLastWriteTimeUtc (pdbPath, System.DateTime.UtcNow.AddMinutes (1));
				instance = project.CreateProjectInstance ();
				Assert.That (instance.Build (new [] { "_SelectR2RAssemblies", "_CreateR2RImages" }, new [] { logger }), Is.True, message);
				Assert.That (File.ReadAllText (outputPath).Trim (), Is.EqualTo ("compiled"), message);
			}

			void AssertNotCompiled (string message)
			{
				File.WriteAllText (outputPath, "existing");
				instance = project.CreateProjectInstance ();
				Assert.That (instance.Build (new [] { "_SelectR2RAssemblies", "_CreateR2RImages" }, new [] { logger }), Is.True, message);
				Assert.That (File.ReadAllText (outputPath), Is.EqualTo ("existing"), message);
			}

			File.WriteAllText (pgoPath, "changed profile");
			AssertCompiledAfterStaleOutput ("Changed PGO profile");

			File.WriteAllText (runtimePackPgoPath, "changed runtime profile");
			AssertCompiledAfterStaleOutput ("Changed runtime pack PGO profile");

			project.SetProperty ("PublishReadyToRunUseRuntimePackOptimizationData", "false");
			AssertCompiledAfterStaleOutput ("Disabled runtime pack PGO profiles");

			project.SetProperty ("PublishReadyToRunCrossgen2ExtraArgs", "--instruction-set:apple-m1");
			AssertCompiledAfterStaleOutput ("Changed compiler arguments");

			// Wildcards that don't match any files must not be dropped from the hash.
			project.SetProperty ("PublishReadyToRunCrossgen2ExtraArgs", "refs/*.dll");
			AssertCompiledAfterStaleOutput ("Compiler arguments with a wildcard");
			project.SetProperty ("PublishReadyToRunCrossgen2ExtraArgs", "other/*.dll");
			AssertCompiledAfterStaleOutput ("Changed compiler arguments with a wildcard");

			project.SetProperty ("PublishReadyToRunPerfmapFormatVersion", "2");
			AssertCompiledAfterStaleOutput ("Changed perfmap format");

			project.AddItem ("PublishReadyToRunExclude", "Package.dll");
			AssertCompiledAfterStaleOutput ("Changed excluded assemblies");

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

			project.RemoveItems (project.GetItems ("PublishReadyToRunPgoFiles").ToList ());
			AssertCompiledAfterStaleOutput ("Removed all PGO profiles");
			Assert.That (hashPath, Does.Exist, "Saved hash without PGO profiles");
			File.SetLastWriteTimeUtc (pdbPath, System.DateTime.UtcNow.AddMinutes (-1));
			AssertNotCompiled ("Unchanged build without PGO profiles");
			project.AddItem ("PublishReadyToRunPgoFiles", pgoPath);
			AssertCompiledAfterStaleOutput ("Added a PGO profile");

			File.Delete (pdbPath);
			instance = project.CreateProjectInstance ();
			Assert.That (instance.Build (new [] { "_SelectR2RAssemblies", "_PrepareForReadyToRunCompilation" }, new [] { logger }), Is.True, "Interrupted build with a missing output");
			Assert.That (hashPath, Does.Not.Exist, "A missing output invalidates the saved hash");
			File.WriteAllText (pdbPath, "stale");
			instance = project.CreateProjectInstance ();
			Assert.That (instance.Build (new [] { "_SelectR2RAssemblies", "_CreateR2RImages" }, new [] { logger }), Is.True, "Retry after a missing output");
			Assert.That (File.ReadAllText (pdbPath).Trim (), Is.EqualTo ("compiled"), "A partially written output is compiled again");

			// A build that's cancelled after the selection already deleted the saved hash.
			project.SetProperty ("MauiReadyToRunNonUserAssemblies", "false");
			instance = project.CreateProjectInstance ();
			Assert.That (instance.Build ("_SelectR2RAssemblies", new [] { logger }), Is.True, "Interrupted build before switching off filtering");
			Assert.That (hashPath, Does.Not.Exist, "Interrupted build deleted the saved hash");
			project.SetProperty ("FilterReadyToRunAssemblies", "false");
			AssertCompiledAfterStaleOutput ("Build without filtering");
			Assert.That (hashPath, Does.Not.Exist, "A build without filtering deletes the saved hash");
			AssertNotCompiled ("Unchanged build without filtering");

			project.SetProperty ("FilterReadyToRunAssemblies", "true");
			AssertCompiledAfterStaleOutput ("Filtered build after a build without filtering");
			Assert.That (hashPath, Does.Exist, "A completed filtered build saves the hash");
			project.SetProperty ("FilterReadyToRunAssemblies", "false");
			AssertCompiledAfterStaleOutput ("Build without filtering after a completed filtered build");
			Assert.That (hashPath, Does.Not.Exist, "A build without filtering invalidates the hash of a completed filtered build");
			AssertNotCompiled ("Second unchanged build without filtering");

			// Older versions wrote r2r-input.hash in filtered builds, and no stamp.
			var legacyHashPath = Path.Combine (tmp, "r2r-input.hash");
			File.WriteAllText (legacyHashPath, "legacy");
			AssertCompiledAfterStaleOutput ("Build without filtering after a filtered build from an older version");
			Assert.That (legacyHashPath, Does.Not.Exist, "The legacy hash is deleted");
		}
	}
}
