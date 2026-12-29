using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

using NUnit.Framework;

using Xamarin.Utils;

namespace Xamarin.MacDev.Tasks {
	[TestFixture]
	public class CreateBindingResourceTaskTests : TestBase {
		CreateBindingResourcePackage ExecuteTask (string compress, bool symlinks, out string tmpdir, bool includeSystemFramework = false)
		{
			tmpdir = Cache.CreateTemporaryDirectory ();
			var task = CreateTask<CreateBindingResourcePackage> ();
			task.Compress = compress;
			task.BindingResourcePath = Path.Combine (tmpdir, "CreateBindingResourceTaskTest");
			task.IntermediateOutputPath = Path.Combine (tmpdir, "IntermediateOutputPath");
			task.NativeReferences = CreateNativeReferences (tmpdir, symlinks);
			if (includeSystemFramework)
				task.NativeReferences = task.NativeReferences.Concat (new [] { CreateSystemFramework () }).ToArray ();

			var currentDir = Environment.CurrentDirectory;
			try {
				Environment.CurrentDirectory = tmpdir;
				ExecuteTask (task);
			} finally {
				Environment.CurrentDirectory = currentDir;
			}

			return task;
		}

		static TaskItem CreateSystemFramework ()
		{
			var framework = new TaskItem ("/System/Library/Frameworks/ScriptingBridge.framework");
			framework.SetMetadata ("Kind", "Framework");
			return framework;
		}

		[TestCase ("true")]
		[TestCase ("false")]
		[TestCase ("auto")]
		public void SystemFrameworkOnly (string compress)
		{
			var tmpdir = Cache.CreateTemporaryDirectory ();
			var framework = CreateSystemFramework ();
			var task = CreateTask<CreateBindingResourcePackage> ();
			task.Compress = compress;
			task.BindingResourcePath = Path.Combine (tmpdir, "Binding.resources");
			task.IntermediateOutputPath = Path.Combine (tmpdir, "obj");
			task.NativeReferences = new [] { framework };

			ExecuteTask (task);

			Assert.That (task.PackagedFiles, Is.Empty, "Packaged files");
			Assert.That (Directory.Exists (task.BindingResourcePath), Is.False, "No sidecar directory");
			Assert.That (File.Exists (task.BindingResourcePath + ".zip"), Is.False, "No sidecar zip");
			Assert.That (task.ShouldCopyToBuildServer (framework), Is.False, "Copy to Mac");
			Assert.That (task.GetAdditionalItemsToBeCopied (), Is.Empty, "Additional files to copy");
		}

		[TestCase ("true")]
		[TestCase ("false")]
		[TestCase ("auto")]
		public void MixedSystemAndCustomReferences (string compress)
		{
			var task = ExecuteTask (compress, false, out var tmpdir, includeSystemFramework: true);
			var directory = task.BindingResourcePath;
			if (compress != "false") {
				directory = Path.Combine (tmpdir, "Extracted");
				Extract (task.BindingResourcePath + ".zip", directory);
			}
			AssertResourceDirectory (directory, false);
		}

		[TestCase ("true")]
		[TestCase ("false")]
		public void RebuildWithSystemFrameworkOnly (string compress)
		{
			var original = ExecuteTask (compress, false, out _);
			Assert.That (original.PackagedFiles, Is.Not.Empty, "Original package");

			var task = CreateTask<CreateBindingResourcePackage> ();
			task.Compress = compress;
			task.BindingResourcePath = original.BindingResourcePath;
			task.IntermediateOutputPath = original.IntermediateOutputPath;
			task.NativeReferences = new [] { CreateSystemFramework () };

			ExecuteTask (task);

			Assert.That (task.PackagedFiles, Is.Empty, "Rebuilt package");
			Assert.That (Directory.Exists (task.BindingResourcePath), Is.False, "Stale package directory");
			Assert.That (File.Exists (task.BindingResourcePath + ".zip"), Is.False, "Stale package zip");
		}

		[Test]
		[TestCase (true, false)]
		[TestCase (false, true)]
		[TestCase (false, false)]
		public void Compressed (bool symlinks, bool useSystemIOCompression)
		{
			var usedSystemIOCompression = Environment.GetEnvironmentVariable ("XAMARIN_USE_SYSTEM_IO_COMPRESSION");
			try {
				Environment.SetEnvironmentVariable ("XAMARIN_USE_SYSTEM_IO_COMPRESSION", useSystemIOCompression ? "1" : null);

				var task = ExecuteTask ("true", symlinks, out var tmpdir);

				var zipFile = task.BindingResourcePath + ".zip";
				Assert.That (zipFile, Does.Exist, "Zip existence");

				var extracted = Path.Combine (tmpdir, "Extracted");
				Extract (zipFile, extracted);
				AssertResourceDirectory (extracted, symlinks);
			} finally {
				Environment.SetEnvironmentVariable ("XAMARIN_USE_SYSTEM_IO_COMPRESSION", usedSystemIOCompression);
			}
		}

		[Test]
		[TestCase (true)]
		[TestCase (false)]
		public void Uncompressed (bool symlinks)
		{
			var task = ExecuteTask ("false", symlinks, out var tmpdir);

			AssertResourceDirectory (task.BindingResourcePath, symlinks);
		}

		[TestCase (null)]
		[TestCase ("Statci")]
		public void InvalidNativeReferenceKind (string kind)
		{
			var tmpdir = Cache.CreateTemporaryDirectory ();
			var library = Path.Combine (tmpdir, "library.a");
			File.WriteAllText (library, "");
			var nativeReference = new TaskItem (library);
			if (kind is not null)
				nativeReference.SetMetadata ("Kind", kind);
			var task = CreateTask<CreateBindingResourcePackage> ();
			task.Compress = "false";
			task.BindingResourcePath = Path.Combine (tmpdir, "Binding.resources");
			task.IntermediateOutputPath = Path.Combine (tmpdir, "obj");
			task.NativeReferences = new ITaskItem [] { nativeReference };

			ExecuteTask (task, expectedErrorCount: 1);

			Assert.That (Engine.Logger.ErrorEvents.Single ().Message, Is.EqualTo ($"Unknown native reference type for '{kind}'."), "Error message");
			Assert.That (Engine.Logger.ErrorEvents.Single ().Code, Is.EqualTo ("MT0051"), "Error code");
			Assert.That (Engine.Logger.ErrorEvents.Single ().File, Is.EqualTo (library), "Error file");
			Assert.That (Directory.Exists (task.BindingResourcePath), Is.False, "No invalid package");
		}

		[Test]
		public void NonexistentNativeReference ()
		{
			var tmpdir = Cache.CreateTemporaryDirectory ();
			var missing = Path.Combine (tmpdir, "Inexistent.framework");
			var nativeReference = new TaskItem (missing);
			nativeReference.SetMetadata ("Kind", "Framework");
			var task = CreateTask<CreateBindingResourcePackage> ();
			task.Compress = "false";
			task.BindingResourcePath = Path.Combine (tmpdir, "Binding.resources");
			task.IntermediateOutputPath = Path.Combine (tmpdir, "obj");
			task.NativeReferences = new ITaskItem [] { nativeReference };

			ExecuteTask (task, expectedErrorCount: 1);

			Assert.That (Engine.Logger.ErrorEvents.Single ().Message, Is.EqualTo ($"The NativeReference item '{missing}' does not exist."), "Error message");
			Assert.That (Engine.Logger.ErrorEvents.Single ().Code, Is.EqualTo ("MT0190"), "Error code");
		}

		[Test]
		[TestCase (true)]
		[TestCase (false)]
		public void Auto (bool symlinks)
		{
			var task = ExecuteTask ("auto", symlinks, out var tmpdir);

			var compressed = true;
			string extracted;
			if (compressed) {
				var zipFile = task.BindingResourcePath + ".zip";
				Assert.That (zipFile, Does.Exist, "Zip existence");

				extracted = Path.Combine (tmpdir, "Extracted");
				Extract (zipFile, extracted);
			} else {
				extracted = task.BindingResourcePath;
			}
			AssertResourceDirectory (extracted, symlinks);
		}

		void Extract (string zipArchive, string targetDirectory)
		{
			var unzipArguments = new List<string> ();
			unzipArguments.Add ("-d");
			unzipArguments.Add (targetDirectory);
			unzipArguments.Add (zipArchive);
			var rv = Execution.RunAsync ("unzip", unzipArguments).Result;
			Assert.That (rv.ExitCode, Is.EqualTo (0), "ExitCode\n" + rv.Output.MergedOutput);
		}

		void AssertResourceDirectory (string directory, bool symlinks)
		{
			var allFiles = Directory.GetFileSystemEntries (directory, "*", SearchOption.AllDirectories).OrderBy (v => v).Select (v => v.Substring (directory.Length + 1)).ToArray ();
			foreach (var file in allFiles)
				Console.WriteLine (file);
			if (symlinks) {
				Assert.That (allFiles.Length, Is.EqualTo (7), "Length");
			} else {
				Assert.That (allFiles.Length, Is.EqualTo (5), "Length");
			}
			Assert.That (File.ReadAllText (Path.Combine (directory, "A.txt")), Is.EqualTo ("ABCDEFGHIJKLMAAA"), "A.txt");
			Assert.That (File.ReadAllText (Path.Combine (directory, "B.txt")), Is.EqualTo ("ABCDEFGHIJKLMBBB"), "B.txt");
			Assert.That (File.ReadAllText (Path.Combine (directory, "C.framework/C.txt")), Is.EqualTo ("ABCDEFGHIJKLMCCC"), "C.txt");
			if (symlinks) {
				var linkToCPath = Path.Combine (directory, "C.framework/LinkToC.txt");
				Assert.That (File.ReadAllText (linkToCPath), Is.EqualTo ("ABCDEFGHIJKLMCCC"), "LinkToC.txt");
				Assert.That (PathUtils.IsSymlink (linkToCPath), Is.True, "LinkToC.txt - IsSymlink");
				Assert.That (PathUtils.GetSymlinkTarget (linkToCPath), Is.EqualTo ("C.txt"), "LinkToC.txt - IsSymlink target");

				var linkToNowherePath = Path.Combine (directory, "C.framework/LinkToNowhere.txt");
				Assert.Throws<FileNotFoundException> (() => File.ReadAllText (linkToNowherePath), "LinkToNowhere.txt");
				Assert.That (PathUtils.GetSymlinkTarget (linkToNowherePath), Is.EqualTo ("Nowhere.txt"), "LinkToNowhere.txt - IsSymlink target");
			}

			var manifest = @"<BindingAssembly>
	<NativeReference Name=""A.txt"">
		<ForceLoad></ForceLoad>
		<Frameworks></Frameworks>
		<IsCxx></IsCxx>
		<Kind>Static</Kind>
		<LinkerFlags></LinkerFlags>
		<LinkWithSwiftSystemLibraries></LinkWithSwiftSystemLibraries>
		<NeedsGccExceptionHandling></NeedsGccExceptionHandling>
		<SmartLink></SmartLink>
		<WeakFrameworks></WeakFrameworks>
	</NativeReference>
	<NativeReference Name=""B.txt"">
		<ForceLoad></ForceLoad>
		<Frameworks></Frameworks>
		<IsCxx></IsCxx>
		<Kind>Dynamic</Kind>
		<LinkerFlags></LinkerFlags>
		<LinkWithSwiftSystemLibraries></LinkWithSwiftSystemLibraries>
		<NeedsGccExceptionHandling></NeedsGccExceptionHandling>
		<SmartLink></SmartLink>
		<WeakFrameworks></WeakFrameworks>
	</NativeReference>
	<NativeReference Name=""C.framework"">
		<ForceLoad></ForceLoad>
		<Frameworks></Frameworks>
		<IsCxx></IsCxx>
		<Kind>Framework</Kind>
		<LinkerFlags></LinkerFlags>
		<LinkWithSwiftSystemLibraries></LinkWithSwiftSystemLibraries>
		<NeedsGccExceptionHandling></NeedsGccExceptionHandling>
		<SmartLink></SmartLink>
		<WeakFrameworks></WeakFrameworks>
	</NativeReference>
</BindingAssembly>";
			Assert.That (File.ReadAllText (Path.Combine (directory, "manifest")), Is.EqualTo (manifest), "Manifest");
		}

		ITaskItem [] CreateNativeReferences (string tmpdir, bool symlinks)
		{
			var rv = new List<ITaskItem> ();

			// Full path
			var fn = Path.Combine (tmpdir, "A.txt");
			File.WriteAllText (fn, "ABCDEFGHIJKLMAAA");
			var item = new TaskItem (fn);
			item.SetMetadata ("Kind", "Static");
			rv.Add (item);

			// Relative path
			fn = Path.Combine (tmpdir, "B.txt");
			File.WriteAllText (fn, "ABCDEFGHIJKLMBBB");
			item = new TaskItem (Path.GetFileName (fn));
			item.SetMetadata ("Kind", "Dynamic");
			rv.Add (item);

			// Directory with symlink
			var dir = Path.Combine (tmpdir, "C.framework");
			Directory.CreateDirectory (dir);
			item = new TaskItem (dir);
			item.SetMetadata ("Kind", "Framework");
			rv.Add (item);
			File.WriteAllText (Path.Combine (dir, "C.txt"), "ABCDEFGHIJKLMCCC");
			if (symlinks) {
				PathUtils.CreateSymlink (Path.Combine (dir, "LinkToC.txt"), "C.txt");
				PathUtils.CreateSymlink (Path.Combine (dir, "LinkToNowhere.txt"), "Nowhere.txt");
			}

			return rv.ToArray ();
		}

	}
}
