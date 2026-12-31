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
	public class DittoTaskTests : TestBase {
		[OneTimeSetUp]
		public void RequireMacOS ()
		{
			Configuration.IgnoreIfNotOnMacOS ();
		}

		static string RunProcess (string filename, IList<string> arguments)
		{
			var rv = ExecutionHelper.Execute (filename, arguments, out var output, null, TimeSpan.FromSeconds (30));
			if (rv != 0)
				Assert.Fail ($"Process '{filename} {string.Join (" ", arguments)}' failed with exit code {rv}.\nOutput: {output}");
			return output.ToString ().Trim ();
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

		void Copy (string source, string destination, string architectures, bool touchDestinationFiles = false)
		{
			var task = CreateTask<Ditto> ();
			task.Source = new TaskItem (source);
			task.Destination = new TaskItem (destination);
			task.TargetArchitectures = architectures;
			task.TouchDestinationFiles = touchDestinationFiles;
			task.DittoPath = Path.Combine (source, "should-not-run");
			ExecuteTask (task);
		}

		[Test]
		public void RemovesExtraArchitectures ()
		{
			var temporary = Cache.CreateTemporaryDirectory ();
			var frameworks = Path.Combine (temporary, "Frameworks");
			var destination = Path.Combine (temporary, "Test.app", "Frameworks");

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
			File.CreateSymbolicLink (Path.Combine (versionedFramework, "Dangling"), "does-not-exist");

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

			// Too short to be a universal binary, despite the magic number.
			var resource = Path.Combine (frameworks, "Flat.framework", "Resource.bin");
			File.WriteAllBytes (resource, new byte [] { 0xCA, 0xFE, 0xBA, 0xBE });

			Copy (frameworks, destination, "ARM64");

			Assert.That (GetArchitectures (flat), Is.EqualTo ("ARM64, x86_64"), "Source is unchanged");
			var copiedFlat = Path.Combine (destination, "Flat.framework", "Flat");
			Assert.That (GetArchitectures (copiedFlat), Is.EqualTo ("ARM64"), "FAT_MAGIC_64");
			if (OperatingSystem.IsMacOS ())
				Assert.That (File.GetUnixFileMode (copiedFlat), Is.EqualTo (File.GetUnixFileMode (flat)), "Executable mode");
			var copiedVersioned = Path.Combine (destination, "Versioned.framework");
			Assert.That (GetArchitectures (Path.Combine (copiedVersioned, "Versions", "A", "Versioned")), Is.EqualTo ("ARM64"), "Versioned");
			Assert.That (new FileInfo (Path.Combine (copiedVersioned, "Versioned")).LinkTarget, Is.EqualTo (Path.Combine ("Versions", "Current", "Versioned")), "Versioned symlink");
			Assert.That (new DirectoryInfo (Path.Combine (copiedVersioned, "Versions", "Current")).LinkTarget, Is.EqualTo ("A"), "Directory symlink");
			Assert.That (new FileInfo (Path.Combine (copiedVersioned, "Dangling")).LinkTarget, Is.EqualTo ("does-not-exist"), "Dangling symlink");
			var copiedThin = Path.Combine (destination, "Thin.framework", "Thin");
			Assert.That (File.ReadAllBytes (copiedThin), Is.EqualTo (File.ReadAllBytes (thin)), "Thin binary");
			Assert.That (File.GetLastWriteTimeUtc (copiedThin), Is.EqualTo (thinTimestamp), "Thin timestamp");
			Assert.That (GetArchitectures (Path.Combine (destination, "Other.framework", "Other")), Is.EqualTo ("x86_64"), "Other");
			Assert.That (File.ReadAllText (Path.Combine (destination, "Flat.framework", "Info.plist")), Is.EqualTo ("<plist />"), "Info.plist");
			Assert.That (File.ReadAllBytes (Path.Combine (destination, "Flat.framework", "Resource.bin")), Is.EqualTo (File.ReadAllBytes (resource)), "Short resource");
		}

		[Test]
		public void FollowsSourceSymlinkButNotDestinationSymlinks ()
		{
			var temporary = Cache.CreateTemporaryDirectory ();
			var original = Path.Combine (temporary, "Original.bundle");
			var binary = Path.Combine (original, "Contents", "MacOS", "Plugin");
			CreateDylib (binary, "x86_64", "arm64");
			var source = Path.Combine (temporary, "Plugin.bundle");
			Directory.CreateSymbolicLink (source, "Original.bundle");

			// A symlink left in the destination must be replaced, not written through.
			var external = Path.Combine (temporary, "External");
			Directory.CreateDirectory (Path.Combine (external, "MacOS"));
			var externalFile = Path.Combine (external, "MacOS", "Plugin");
			File.WriteAllText (externalFile, "external");
			var destination = Path.Combine (temporary, "Test.app", "Contents", "PlugIns", "Plugin.bundle");
			Directory.CreateDirectory (destination);
			Directory.CreateSymbolicLink (Path.Combine (destination, "Contents"), external);

			Copy (source, destination, "ARM64");

			Assert.That (new DirectoryInfo (destination).LinkTarget, Is.Null, "Destination bundle");
			Assert.That (new DirectoryInfo (Path.Combine (destination, "Contents")).LinkTarget, Is.Null, "Destination child");
			Assert.That (GetArchitectures (Path.Combine (destination, "Contents", "MacOS", "Plugin")), Is.EqualTo ("ARM64"), "Thinned");
			Assert.That (File.ReadAllText (externalFile), Is.EqualTo ("external"), "External file");
		}

		[Test]
		public void TouchesSymlinks ()
		{
			// Post-processing targets use the framework's top-level symlink as an input, so it must look new after a copy.
			var temporary = Cache.CreateTemporaryDirectory ();
			var framework = Path.Combine (temporary, "Versioned.framework");
			Directory.CreateDirectory (framework);
			File.WriteAllText (Path.Combine (framework, "Binary"), "binary");
			var link = Path.Combine (framework, "Versioned");
			File.CreateSymbolicLink (link, "Binary");
			var old = new DateTime (2020, 1, 1, 0, 0, 0, DateTimeKind.Utc);
			File.SetLastWriteTimeUtc (link, old);

			var destination = Path.Combine (temporary, "Copy.framework");
			Copy (framework, destination, "ARM64", touchDestinationFiles: true);
			Assert.That (File.GetLastWriteTimeUtc (Path.Combine (destination, "Versioned")), Is.GreaterThan (old));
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

			var destination = Path.Combine (directory, "Copy.framework");
			Copy (framework, destination, "ARM64");
			Assert.That (GetArchitectures (Path.Combine (destination, "Fat")), Is.EqualTo ("ARM64"));
		}

		[TestCase (false)]
		[TestCase (true)]
		public void KeepsMultipleTargetArchitectures (bool fat64)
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
			var lipoArgs = new List<string> { "lipo", "-create" };
			if (fat64)
				lipoArgs.Add ("-fat64");
			lipoArgs.AddRange (new [] { "-output", binary });
			lipoArgs.AddRange (slices);
			RunProcess ("xcrun", lipoArgs);
			Assert.That (GetArchitectures (binary), Is.EqualTo ("ARM64, x86_64, ARM64_32"), "Before");

			var destination = Path.Combine (tmpdir, "Copy.bundle");
			Copy (directory, destination, "ARM64, ARM64_32");
			var copied = Path.Combine (destination, "Fat");
			var architectures = RunProcess ("xcrun", new [] { "lipo", "-archs", copied });
			Assert.That (architectures.Split (' ', StringSplitOptions.RemoveEmptyEntries), Is.EquivalentTo (new [] { "arm64", "arm64_32" }), "After");
		}
	}
}
