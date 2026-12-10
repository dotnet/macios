using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Runtime.InteropServices;

using Microsoft.Build.Utilities;

using NUnit.Framework;

using Xamarin.Tests;
using Xamarin.Utils;

namespace Xamarin.MacDev.Tasks {
	[TestFixture]
	public class MergeAppBundleTaskTest : TestBase {
		[OneTimeSetUp]
		public void SetUp ()
		{
			var env = new Dictionary<string, string?> {
				{ "MSBUILD_EXE_PATH", null }, // Comes from VSMac (when running tests from inside the IDE), and it confuses 'dotnet build', so remove it.
				{ "MSBuildSDKsPath", null }, // Comes from MSBuild, and confuses 'dotnet build'
			};

			RunMake (Path.Combine (Configuration.RootPath, "tests", "common", "TestProjects", "ComplexAssembly"), environment: env);
		}

		static void RunMake (string directory, Dictionary<string, string?>? environment = null)
		{
			var arguments = new List<string> {
				"-C",
				directory,
				"V=1",
			};
			var rv = ExecutionHelper.Execute ("make",
				arguments,
				output: out var output,
				working_directory: null,
				timeout: TimeSpan.FromSeconds (120),
				environment_variables: environment);
			if (rv != 0) {
				var failure = $"'make {StringUtils.FormatArguments (StringUtils.QuoteForProcess (arguments) ?? [])}' exited with exit code {rv}:";
				var indented = "\t" + string.Join ("\n\t", output.ToString ().Split ('\n'));
				Console.WriteLine (failure);
				Console.WriteLine (indented);
				// Only show the last 10 lines in the assert message, because otherwise the html reports can end up quite big.
				var shortIndented = indented.Split ('\n').Reverse ().Take (10).Reverse ();
				Assert.Fail (failure + "\n" + string.Join ("\n", shortIndented));
			}
		}

		MergeAppBundles CreateTask (string outputBundle, params string [] inputBundles)
		{
			var inputItems = new List<TaskItem> ();
			for (var i = 0; i < inputBundles.Length; i++) {
				var item = new TaskItem (inputBundles [i]);
				item.SetMetadata ("SpecificSubdirectory", $"SubDir{i + 1}");
				inputItems.Add (item);
			}
			var task = CreateTask<MergeAppBundles> ();
			task.InputAppBundles = inputItems.ToArray ();
			task.OutputAppBundle = outputBundle;
			task.SdkDevPath = Configuration.XcodeLocation;
			return task;
		}

		// Create two app bundles, one with fileA, and one with fileB, in the root directory
		string [] CreateAppBundles (string fileA, string fileB, string? fileName = null)
		{
			var appBundleA = Path.Combine (Cache.CreateTemporaryDirectory (), "MergeMe.app");
			var appBundleB = Path.Combine (Cache.CreateTemporaryDirectory (), "MergeMe.app");
			Directory.CreateDirectory (appBundleA);
			Directory.CreateDirectory (appBundleB);
			File.Copy (fileA, Path.Combine (appBundleA, fileName ?? Path.GetFileName (fileA)));
			File.Copy (fileB, Path.Combine (appBundleB, fileName ?? Path.GetFileName (fileB)));
			return new string [] { appBundleA, appBundleB };
		}

		string CreateAppBundle (string directory, params string [] files)
		{
			var appBundle = Path.Combine (Cache.CreateTemporaryDirectory (), "MergeMe.app");
			Directory.CreateDirectory (appBundle);
			foreach (var file in files) {
				var inputPath = Path.Combine (directory, file);
				var outputPath = Path.Combine (appBundle, file);
				Directory.CreateDirectory (Path.GetDirectoryName (outputPath) ?? "");
				File.Copy (inputPath, outputPath, true);
			}
			return appBundle;
		}

		[Test]
		public void TestLipoExecutable ()
		{
			Configuration.IgnoreIfIgnoredPlatform (ApplePlatform.MacOSX);
			var fileA = Path.Combine (Configuration.RootPath, "tests", "test-libraries", ".libs", "osx-arm64", "libframework.dylib");
			var fileB = Path.Combine (Configuration.RootPath, "tests", "test-libraries", ".libs", "osx-x64", "libframework.dylib");
			var bundles = CreateAppBundles (fileA, fileB, "libframework.dylib");

			var outputBundle = Path.Combine (Cache.CreateTemporaryDirectory (), "Merged.app");
			var task = CreateTask (outputBundle, bundles);
			ExecuteTask (task);

			// The bundle should only contain a single file.
			Assert.That (Directory.GetFileSystemEntries (outputBundle).Length, Is.EqualTo (1), "Files in bundle");

			// The resulting dylib should contain 2 architectures.
			var fatLibrary = Path.Combine (outputBundle, "libframework.dylib");
			Assert.That (fatLibrary, Does.Exist, "Existence");
			var machO = MachO.Read (fatLibrary).ToArray ();
			Assert.That (machO.Length, Is.EqualTo (2), "Architecture Count");
		}

		[Test]
		public void TestPEAssembly ()
		{
			var complexAssemblyPath = Path.Combine (Configuration.RootPath, "tests", "common", "TestProjects", "ComplexAssembly", "bin", "Debug", Configuration.DotNetTfm);
			var complexFiles = new string [] {
				"ComplexAssembly.dll",
				"ComplexAssembly.pdb",
				"ComplexAssembly.dll.config",
				"de/ComplexAssembly.resources.dll",
				"en-AU/ComplexAssembly.resources.dll",
				"es/ComplexAssembly.resources.dll",
			};
			var appA = CreateAppBundle (complexAssemblyPath, complexFiles);
			var appB = CreateAppBundle (complexAssemblyPath, complexFiles);
			var bundles = new string [] { appA, appB };

			var outputBundle = Path.Combine (Cache.CreateTemporaryDirectory (), "Merged.app");
			var task = CreateTask (outputBundle, bundles);
			ExecuteTask (task);

			// The bundle should have all the files
			Assert.That (Directory.GetFileSystemEntries (outputBundle).Length, Is.EqualTo (complexFiles.Length), "Files in bundle");

			// with the same structure
			foreach (var file in complexFiles)
				Assert.That (Path.Combine (outputBundle, file), Does.Exist, $"File existence");
		}

		[Test]
		public void TestArchitectureSpecificSatelliteAssemblies ()
		{
			var assemblyFiles = new string [] {
				Path.Combine ("Contents", "MonoBundle", "ComplexAssembly.pdb"),
				Path.Combine ("Contents", "MonoBundle", "ComplexAssembly.dll.config"),
				Path.Combine ("Contents", "MonoBundle", "de", "ComplexAssembly.resources.dll"),
				Path.Combine ("Contents", "MonoBundle", "en-AU", "ComplexAssembly.resources.dll"),
			};
			var sourceRoot = Cache.CreateTemporaryDirectory ();
			var sourceA = Path.Combine (sourceRoot, "A");
			var sourceB = Path.Combine (sourceRoot, "B");
			Directory.CreateDirectory (sourceA);
			Directory.CreateDirectory (sourceB);

			foreach (var source in new [] { sourceA, sourceB }) {
				foreach (var file in assemblyFiles) {
					var fullPath = Path.Combine (source, file);
					Directory.CreateDirectory (Path.GetDirectoryName (fullPath)!);
					File.WriteAllText (fullPath, file);
				}
			}

			File.WriteAllText (Path.Combine (sourceA, "Contents", "MonoBundle", "ComplexAssembly.dll"), "A");
			File.WriteAllText (Path.Combine (sourceB, "Contents", "MonoBundle", "ComplexAssembly.dll"), "B");

			var mainAssembly = Path.Combine ("Contents", "MonoBundle", "ComplexAssembly.dll");
			var appA = CreateAppBundle (sourceA, mainAssembly, assemblyFiles [0], assemblyFiles [1], assemblyFiles [2], assemblyFiles [3]);
			var appB = CreateAppBundle (sourceB, mainAssembly, assemblyFiles [0], assemblyFiles [1], assemblyFiles [2], assemblyFiles [3]);

			var outputBundle = Path.Combine (Cache.CreateTemporaryDirectory (), "Merged.app");
			var task = CreateTask (outputBundle, appA, appB);
			ExecuteTask (task);

			Assert.That (Path.Combine (outputBundle, "Contents", "MonoBundle", "SubDir1", "ComplexAssembly.dll"), Does.Exist, "SubDir1 assembly");
			Assert.That (Path.Combine (outputBundle, "Contents", "MonoBundle", "SubDir2", "ComplexAssembly.dll"), Does.Exist, "SubDir2 assembly");
			Assert.That (Path.Combine (outputBundle, "Contents", "MonoBundle", "SubDir1", "de", "ComplexAssembly.resources.dll"), Does.Exist, "SubDir1 de satellite");
			Assert.That (Path.Combine (outputBundle, "Contents", "MonoBundle", "SubDir2", "en-AU", "ComplexAssembly.resources.dll"), Does.Exist, "SubDir2 en-AU satellite");
			Assert.That (Path.Combine (outputBundle, "Contents", "MonoBundle", "de", "SubDir1", "ComplexAssembly.resources.dll"), Does.Not.Exist, "Incorrect de satellite path");
			Assert.That (Path.Combine (outputBundle, "Contents", "MonoBundle", "en-AU", "SubDir2", "ComplexAssembly.resources.dll"), Does.Not.Exist, "Incorrect en-AU satellite path");
		}

		[Test]
		public void TestDifferentOtherFiles ()
		{
			var tmpDir = Cache.CreateTemporaryDirectory ();
			var fileA = Path.Combine (tmpDir, "A.txt");
			var fileB = Path.Combine (tmpDir, "B.txt");
			File.WriteAllText (fileA, "A");
			File.WriteAllText (fileB, "B");
			var bundles = CreateAppBundles (fileA, fileB, "Something.txt");

			var outputBundle = Path.Combine (Cache.CreateTemporaryDirectory (), "Merged.app");
			var task = CreateTask (outputBundle, bundles);
			ExecuteTask (task, 3);
			Assert.That (Engine.Logger.ErrorEvents [0].Message, Is.EqualTo ("Unable to merge the file 'Something.txt', it's different between the input app bundles."), "Error message");
			Assert.That (Engine.Logger.ErrorEvents [1].Message, Does.Match ("App bundle file #1: .*/MergeMe.app/Something.txt"), "Error message 2");
			Assert.That (Engine.Logger.ErrorEvents [2].Message, Does.Match ("App bundle file #2: .*/MergeMe.app/Something.txt"), "Error message 3");
		}

		[Test]
		public void TestSymlinks ()
		{
			var bundleA = Path.Combine (Cache.CreateTemporaryDirectory (), "MergeMe.app");
			var bundleB = Path.Combine (Cache.CreateTemporaryDirectory (), "MergeMe.app");
			var fileA = Path.Combine (bundleA, "A.txt");
			var fileB = Path.Combine (bundleB, "A.txt");
			Directory.CreateDirectory (Path.GetDirectoryName (fileA) ?? "");
			File.WriteAllText (fileA, "A");
			Directory.CreateDirectory (Path.GetDirectoryName (fileB) ?? "");
			File.WriteAllText (fileB, "A");
			var linkA = Path.Combine (bundleA, "B.txt");
			var linkB = Path.Combine (bundleB, "B.txt");
			Assert.That (PathUtils.Symlink ("A.txt", linkA), Is.True, "Link A");
			Assert.That (PathUtils.Symlink ("A.txt", linkB), Is.True, "Link B");


			var outputBundle = Path.Combine (Cache.CreateTemporaryDirectory (), "Merged.app");
			var task = CreateTask (outputBundle, bundleA, bundleB);
			ExecuteTask (task);
			Assert.That (PathUtils.IsSymlink (Path.Combine (outputBundle, "B.txt")), Is.True, "IsSymlink");
		}

		[Test]
		public void TestSymlinksWithDifferentTargets ()
		{
			var bundleA = Path.Combine (Cache.CreateTemporaryDirectory (), "MergeMe.app");
			var bundleB = Path.Combine (Cache.CreateTemporaryDirectory (), "MergeMe.app");
			var fileA = Path.Combine (bundleA, "A.txt");
			var fileB = Path.Combine (bundleB, "A.txt");
			var fileAC = Path.Combine (bundleA, "C.txt");
			var fileBC = Path.Combine (bundleB, "C.txt");
			Directory.CreateDirectory (Path.GetDirectoryName (fileA) ?? "");
			File.WriteAllText (fileA, "A");
			File.WriteAllText (fileAC, "C");
			Directory.CreateDirectory (Path.GetDirectoryName (fileB) ?? "");
			File.WriteAllText (fileB, "A");
			File.WriteAllText (fileBC, "C");
			// There's a symlink in both apps, but they have different targets.
			var linkA = Path.Combine (bundleA, "B.txt");
			var linkB = Path.Combine (bundleB, "B.txt");
			Assert.That (PathUtils.Symlink ("A.txt", linkA), Is.True, "Link A");
			Assert.That (PathUtils.Symlink ("C.txt", linkB), Is.True, "Link B");


			var outputBundle = Path.Combine (Cache.CreateTemporaryDirectory (), "Merged.app");
			var task = CreateTask (outputBundle, bundleA, bundleB);
			ExecuteTask (task, 3);
			Assert.That (Engine.Logger.ErrorEvents [0].Message, Is.EqualTo ("Can't merge the symlink 'B.txt', it has different targets."), "Error message");
			Assert.That (Engine.Logger.ErrorEvents [1].Message, Does.Match ("App bundle file #1: .*/MergeMe.app/B.txt"), "Error message 2");
			Assert.That (Engine.Logger.ErrorEvents [2].Message, Does.Match ("App bundle file #2: .*/MergeMe.app/B.txt"), "Error message 3");
		}

		[Test]
		public void TestDirectories ()
		{
			var bundleA = Path.Combine (Cache.CreateTemporaryDirectory (), "MergeMe.app");
			var bundleB = Path.Combine (Cache.CreateTemporaryDirectory (), "MergeMe.app");
			var onlyA = "A";
			var onlyB = "B";
			var bothAB = "AB";
			var nestedOnlyA = "AA/AA";
			var nestedOnlyB = "BB/BB";
			var nestedBothAB = "ABAB/ABAB";
			var nestedSharedOnlyA = "ABS/A";
			var nestedSharedOnlyB = "ABS/B";

			Directory.CreateDirectory (Path.Combine (bundleA, onlyA));
			Directory.CreateDirectory (Path.Combine (bundleA, bothAB));
			Directory.CreateDirectory (Path.Combine (bundleA, nestedOnlyA));
			Directory.CreateDirectory (Path.Combine (bundleA, nestedBothAB));
			Directory.CreateDirectory (Path.Combine (bundleA, nestedSharedOnlyA));
			Directory.CreateDirectory (Path.Combine (bundleB, onlyB));
			Directory.CreateDirectory (Path.Combine (bundleB, nestedOnlyB));
			Directory.CreateDirectory (Path.Combine (bundleB, bothAB));
			Directory.CreateDirectory (Path.Combine (bundleB, nestedBothAB));
			Directory.CreateDirectory (Path.Combine (bundleB, nestedSharedOnlyB));

			var outputBundle = Path.Combine (Cache.CreateTemporaryDirectory (), "Merged.app");
			var task = CreateTask (outputBundle, bundleA, bundleB);
			ExecuteTask (task);
			Assert.That (Path.Combine (outputBundle, onlyA), Does.Exist, "onlyA");
			Assert.That (Path.Combine (outputBundle, onlyB), Does.Exist, "onlyB");
			Assert.That (Path.Combine (outputBundle, bothAB), Does.Exist, "bothAB");
			Assert.That (Path.Combine (outputBundle, nestedOnlyA), Does.Exist, "nestedOnlyA");
			Assert.That (Path.Combine (outputBundle, nestedOnlyB), Does.Exist, "nestedOnlyB");
			Assert.That (Path.Combine (outputBundle, nestedBothAB), Does.Exist, "nestedBothAB");
			Assert.That (Path.Combine (outputBundle, nestedSharedOnlyA), Does.Exist, "nestedSharedOnlyA");
			Assert.That (Path.Combine (outputBundle, nestedSharedOnlyB), Does.Exist, "nestedSharedOnlyB");

			// Verify that there aren't any other directories
			Assert.That (Directory.GetFileSystemEntries (outputBundle).Length, Is.EqualTo (7), "Directories in bundle");
		}

		[Test]
		public void TestCleanOutputBundle ()
		{
			var sourceFile = Path.Combine (Cache.CreateTemporaryDirectory (), "Current.txt");
			File.WriteAllText (sourceFile, "current");
			var bundles = CreateAppBundles (sourceFile, sourceFile);
			var outputBundle = Path.Combine (Cache.CreateTemporaryDirectory (), "Merged.app");
			var staleFramework = Path.Combine (outputBundle, "Frameworks", "Stale.framework");
			Directory.CreateDirectory (staleFramework);
			File.WriteAllText (Path.Combine (staleFramework, "Stale"), "stale");

			var task = CreateTask (outputBundle, bundles);
			task.CleanOutputAppBundle = true;
			task.PreserveFiles = [new TaskItem ("archived-expanded-entitlements.xcent")];
			File.WriteAllText (Path.Combine (outputBundle, "archived-expanded-entitlements.xcent"), "entitlements");
			ExecuteTask (task);

			Assert.That (Path.Combine (outputBundle, "Frameworks", "Stale.framework"), Does.Not.Exist, "Stale framework");
			Assert.That (Path.Combine (outputBundle, "Current.txt"), Does.Exist, "Current file");
			Assert.That (File.ReadAllText (Path.Combine (outputBundle, "archived-expanded-entitlements.xcent")), Is.EqualTo ("entitlements"), "Preserved file");
		}

		[Test]
		public void TestCleanOutputBundleDoesNotOverlapInput ()
		{
			var sourceFile = Path.Combine (Cache.CreateTemporaryDirectory (), "Current.txt");
			File.WriteAllText (sourceFile, "current");
			var inputBundle = Path.Combine (Path.GetDirectoryName (sourceFile)!, "MergeMe.app");
			Directory.CreateDirectory (inputBundle);
			File.Move (sourceFile, Path.Combine (inputBundle, Path.GetFileName (sourceFile)));
			var outputBundle = Path.Combine (inputBundle, "Nested.app");
			var task = CreateTask (outputBundle, inputBundle);
			task.CleanOutputAppBundle = true;

			ExecuteTask (task, 1);

			Assert.That (Path.Combine (inputBundle, "Current.txt"), Does.Exist, "Input file");
			Assert.That (Directory.Exists (outputBundle), Is.False, "Overlapping output");
			Assert.That (Engine.Logger.ErrorEvents [0].Message, Does.Contain ("cannot be cleaned because it overlaps the input"));
		}

		[Test]
		public void TestCleanOutputBundleDoesNotDeleteInputWhenPathsDifferBySeparator ()
		{
			var sourceFile = Path.Combine (Cache.CreateTemporaryDirectory (), "Current.txt");
			File.WriteAllText (sourceFile, "current");
			var inputBundle = Path.Combine (Path.GetDirectoryName (sourceFile)!, "MergeMe.app");
			Directory.CreateDirectory (inputBundle);
			File.Move (sourceFile, Path.Combine (inputBundle, Path.GetFileName (sourceFile)));
			var task = CreateTask (inputBundle + Path.DirectorySeparatorChar, inputBundle);
			task.CleanOutputAppBundle = true;

			ExecuteTask (task, 1);

			Assert.That (Path.Combine (inputBundle, "Current.txt"), Does.Exist, "Input file");
			Assert.That (Engine.Logger.ErrorEvents [0].Message, Does.Contain ("cannot be cleaned because it overlaps the input"));
		}

		[Test]
		public void TestCleanOutputBundleTouchesCopiedMachOFiles ()
		{
			Configuration.IgnoreIfIgnoredPlatform (ApplePlatform.MacOSX);
			var sourcePath = Path.Combine (Configuration.RootPath, "tests", "test-libraries", ".libs", "osx-arm64", "libframework.dylib");
			var inputBundle = CreateAppBundle (Path.GetDirectoryName (sourcePath)!, Path.GetFileName (sourcePath));
			var sourceBinary = Path.Combine (inputBundle, Path.GetFileName (sourcePath));
			var oldTimestamp = new DateTime (2000, 1, 1, 0, 0, 0, DateTimeKind.Utc);
			File.SetLastWriteTimeUtc (sourceBinary, oldTimestamp);

			var outputBundle = Path.Combine (Cache.CreateTemporaryDirectory (), "Merged.app");
			var task = CreateTask (outputBundle, inputBundle);
			task.CleanOutputAppBundle = true;
			ExecuteTask (task);

			Assert.That (File.GetLastWriteTimeUtc (Path.Combine (outputBundle, Path.GetFileName (sourcePath))), Is.GreaterThan (oldTimestamp), "Copied Mach-O timestamp");
		}

		[Test]
		public void TestSingleInput ()
		{
			Configuration.IgnoreIfIgnoredPlatform (ApplePlatform.MacOSX);
			var fileA = Path.Combine (Configuration.RootPath, "tests", "test-libraries", ".libs", "osx-arm64", "libframework.dylib");
			var bundle = CreateAppBundle (Path.GetDirectoryName (fileA) ?? "", Path.GetFileName (fileA));
			var outputBundle = Path.Combine (Cache.CreateTemporaryDirectory (), "Merged.app");
			var task = CreateTask (outputBundle, bundle);
			ExecuteTask (task);

			// The bundle should only contain a single file.
			Assert.That (Directory.GetFileSystemEntries (outputBundle).Length, Is.EqualTo (1), "Files in bundle");

			// The resulting dylib should contain 1 architecture.
			var nonFatBinary = Path.Combine (outputBundle, "libframework.dylib");
			Assert.That (nonFatBinary, Does.Exist, "Existence");
			var machO = MachO.Read (nonFatBinary).ToArray ();
			Assert.That (machO.Length, Is.EqualTo (1), "Architecture Count");

			// and the file size should be the same as the input
			Assert.That (new FileInfo (fileA).Length, Is.EqualTo (new FileInfo (nonFatBinary).Length), "File length");
		}

		[Test]
		public void TestDirectoriesAsSymlinks ()
		{
			var bundleA = Path.Combine (Cache.CreateTemporaryDirectory (), "MergeMe.app");
			var bundleB = Path.Combine (Cache.CreateTemporaryDirectory (), "MergeMe.app");
			var fileA = Path.Combine (bundleA, "A", "A.txt");
			var fileB = Path.Combine (bundleB, "A.txt");
			Directory.CreateDirectory (Path.GetDirectoryName (fileA) ?? "");
			File.WriteAllText (fileA, "A");
			Directory.CreateDirectory (Path.GetDirectoryName (fileB) ?? "");
			File.WriteAllText (fileB, "A");
			var linkA = Path.Combine (bundleA, "B");
			var linkB = Path.Combine (bundleB, "B");
			Assert.That (PathUtils.Symlink ("A", linkA), Is.True, "Link A");
			Assert.That (PathUtils.Symlink ("A", linkB), Is.True, "Link B");

			var outputBundle = Path.Combine (Cache.CreateTemporaryDirectory (), "Merged.app");
			var task = CreateTask (outputBundle, bundleA, bundleB);
			ExecuteTask (task);
			Assert.That (PathUtils.IsSymlink (Path.Combine (outputBundle, "B")), Is.True, "IsSymlink");
			Assert.That (PathUtils.IsSymlink (Path.Combine (outputBundle, "A", "A.txt")), Is.False, "IsSymlink");
			Assert.That (PathUtils.IsSymlink (Path.Combine (outputBundle, "B", "A.txt")), Is.False, "IsSymlink");
		}
	}
}
