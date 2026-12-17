// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using Microsoft.Build.Utilities;

using NUnit.Framework;

using Xamarin.Tests;

#nullable enable

namespace Xamarin.MacDev.Tasks.Tests {
	[TestFixture]
	public class ThinMachOFilesTaskTests : TestBase {
		[OneTimeSetUp]
		public void RequireMacOS ()
		{
			Configuration.IgnoreIfNotOnMacOS ();
		}

		static void RunProcess (string filename, IList<string> arguments)
		{
			var rv = ExecutionHelper.Execute (filename, arguments, out var output, null, TimeSpan.FromSeconds (30));
			if (rv != 0)
				Assert.Fail ($"Process '{filename} {string.Join (" ", arguments)}' failed with exit code {rv}.\nOutput: {output}");
		}

		static void CreateDylib (string path, params string [] architectures)
		{
			var source = Path.Combine (Cache.CreateTemporaryDirectory (), "test.c");
			File.WriteAllText (source, "int thin_test_func (int a, int b) { return a + b; }");
			Directory.CreateDirectory (Path.GetDirectoryName (path) ?? throw new ArgumentException ("Expected a path with a parent directory.", nameof (path)));
			var args = new List<string> { "clang", "-dynamiclib", "-o", path, source };
			foreach (var arch in architectures) {
				args.Add ("-arch");
				args.Add (arch);
			}
			RunProcess ("xcrun", args);
		}

		static string GetArchitectures (string path)
		{
			return string.Join (", ", MachO.Read (path).Select (v => v.Architecture).OrderBy (v => v).Select (v => v.ToString ()));
		}

		[Test]
		public void RemovesExtraArchitectures ()
		{
			var frameworks = Path.Combine (Cache.CreateTemporaryDirectory (), "Test.app", "Frameworks");

			// A universal framework, like the ones some NuGets ship, and that 'ditto --arch' failed to thin.
			var flat = Path.Combine (frameworks, "Flat.framework", "Flat");
			CreateDylib (flat, "x86_64", "arm64");
			RunProcess ("xcrun", new [] { "lipo", "-create", "-fat64", flat, "-output", flat });
			Assert.That (MachO.IsDynamicFramework (flat), Is.True, "The FAT_MAGIC_64 framework passes the filter before copying");

			// A versioned framework: only the real binary is processed, not the symlinks to it.
			var versionedFramework = Path.Combine (frameworks, "Versioned.framework");
			var versioned = Path.Combine (versionedFramework, "Versions", "A", "Versioned");
			CreateDylib (versioned, "x86_64", "arm64");
			Directory.CreateSymbolicLink (Path.Combine (versionedFramework, "Versions", "Current"), "A");
			File.CreateSymbolicLink (Path.Combine (versionedFramework, "Versioned"), Path.Combine ("Versions", "Current", "Versioned"));

			// Already thin: must not be touched.
			var thin = Path.Combine (frameworks, "Thin.framework", "Thin");
			CreateDylib (thin, "arm64");
			var thinTimestamp = File.GetLastWriteTimeUtc (thin);

			// None of the target architectures: nothing can be removed.
			var other = Path.Combine (frameworks, "Other.framework", "Other");
			CreateDylib (other, "x86_64");

			// Not a Mach-O file.
			var plist = Path.Combine (frameworks, "Flat.framework", "Info.plist");
			File.WriteAllText (plist, "<plist />");

			var task = CreateTask<ThinMachOFiles> ();
			task.Directories = new [] { "Flat", "Versioned", "Thin", "Other", "DoesNotExist" }
				.Select (v => new TaskItem (Path.Combine (frameworks, v + ".framework")))
				.ToArray ();
			task.TargetArchitectures = "ARM64";
			ExecuteTask (task);

			Assert.That (GetArchitectures (flat), Is.EqualTo ("ARM64"), "FAT_MAGIC_64");
			Assert.That (GetArchitectures (versioned), Is.EqualTo ("ARM64"), "Versioned");
			Assert.That (new FileInfo (Path.Combine (versionedFramework, "Versioned")).LinkTarget, Is.Not.Null, "Versioned symlink");
			Assert.That (GetArchitectures (thin), Is.EqualTo ("ARM64"), "Thin");
			Assert.That (File.GetLastWriteTimeUtc (thin), Is.EqualTo (thinTimestamp), "Thin timestamp");
			Assert.That (GetArchitectures (other), Is.EqualTo ("x86_64"), "Other");
			Assert.That (File.ReadAllText (plist), Is.EqualTo ("<plist />"), "Info.plist");
		}

		[Test]
		public void RemovesArm64eFromArm64Binary ()
		{
			var directory = Cache.CreateTemporaryDirectory ();
			var arm64 = Path.Combine (directory, "arm64.dylib");
			var arm64e = Path.Combine (directory, "arm64e.dylib");
			CreateDylib (arm64, "arm64");
			CreateDylib (arm64e, "arm64e");

			var framework = Path.Combine (directory, "Fat.framework");
			Directory.CreateDirectory (framework);
			var binary = Path.Combine (framework, "Fat");
			RunProcess ("xcrun", new [] { "lipo", "-create", arm64, arm64e, "-output", binary });

			var task = CreateTask<ThinMachOFiles> ();
			task.Directories = [new TaskItem (framework)];
			task.TargetArchitectures = "ARM64";
			ExecuteTask (task);

			Assert.That (GetArchitectures (binary), Is.EqualTo ("ARM64"));
		}

		[Test]
		public void KeepsMultipleTargetArchitectures ()
		{
			// Three architectures we can tell apart, so that two of them are kept and one is removed.
			var tmpdir = Cache.CreateTemporaryDirectory ();
			var source = Path.Combine (tmpdir, "test.c");
			File.WriteAllText (source, "int thin_test_func (int a, int b) { return a + b; }");
			var slices = new List<string> ();
			foreach (var target in new [] { "x86_64-apple-macos11", "arm64-apple-macos11", "arm64_32-apple-watchos8" }) {
				var slice = Path.Combine (tmpdir, target + ".o");
				RunProcess ("xcrun", new [] { "clang", "-c", "-target", target, "-o", slice, source });
				slices.Add (slice);
			}
			var directory = Path.Combine (tmpdir, "Test.app", "PlugIns", "Fat.bundle");
			var binary = Path.Combine (directory, "Fat");
			Directory.CreateDirectory (directory);
			var lipoArgs = new List<string> { "lipo", "-create", "-output", binary };
			lipoArgs.AddRange (slices);
			RunProcess ("xcrun", lipoArgs);
			Assert.That (GetArchitectures (binary), Is.EqualTo ("ARM64, x86_64, ARM64_32"), "Before");

			var task = CreateTask<ThinMachOFiles> ();
			task.Directories = new [] { new TaskItem (directory) };
			task.TargetArchitectures = "ARM64, ARM64_32";
			ExecuteTask (task);

			Assert.That (GetArchitectures (binary), Is.EqualTo ("ARM64, ARM64_32"), "After");
		}
	}
}
