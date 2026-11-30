using System;
using System.IO;
using System.Linq;

using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

using NUnit.Framework;

#nullable enable

namespace Xamarin.MacDev.Tasks {

	// Tests for the InstallNameTool task: a reidentified native library must never be written outside the
	// intended intermediate output directory, even if the 'ReidentifiedPath' was influenced by metadata
	// that originates from a (passive) binding resource package manifest.
	[TestFixture]
	public class InstallNameToolTaskTest : TestBase {

		[TestCase ("traversal")]
		[TestCase ("absolute")]
		[TestCase ("mixedseparators")]
		public void RefusesToWriteOutOfRoot (string kind)
		{
			var tmp = Cache.CreateTemporaryDirectory ();
			var root = Path.Combine (tmp, "obj", "nativelibraries");
			Directory.CreateDirectory (root);
			var src = Path.Combine (tmp, "libpayload.dylib");
			File.WriteAllText (src, "fake dylib");
			var escapeTarget = Path.Combine (tmp, "ESCAPED", "libpayload.dylib");

			string reidentifiedPath;
			switch (kind) {
			case "traversal":
				reidentifiedPath = Path.Combine (root, "..", "..", "ESCAPED", "libpayload.dylib");
				break;
			case "absolute":
				reidentifiedPath = escapeTarget;
				break;
			case "mixedseparators":
				reidentifiedPath = root + @"\..\..\ESCAPED\libpayload.dylib";
				break;
			default:
				throw new System.NotImplementedException (kind);
			}

			var task = CreateTask<InstallNameTool> ();
			task.IntermediateNativeLibraryDir = root;
			var item = new TaskItem (src);
			item.SetMetadata ("ReidentifiedPath", reidentifiedPath);
			item.SetMetadata ("DynamicLibraryId", "@executable_path/libpayload.dylib");
			task.DynamicLibrary = new ITaskItem [] { item };

			ExecuteTask (task, 1);

			// Nothing was created outside the intended directory (not even the temporary file).
			Assert.That (Path.Combine (tmp, "ESCAPED"), Does.Not.Exist, "no escaped directory");
			Assert.That (escapeTarget, Does.Not.Exist, "no escaped file");
			Assert.That (escapeTarget + ".tmp", Does.Not.Exist, "no escaped temp file");
		}

		[Test]
		public void CleansUpTemporaryFileWhenInstallNameToolFails ()
		{
			// When install_name_tool fails (here: the input isn't a valid Mach-O file) the temporary copy
			// must not be left behind.
			var tmp = Cache.CreateTemporaryDirectory ();
			var root = Path.Combine (tmp, "obj", "nativelibraries");
			Directory.CreateDirectory (root);
			var src = Path.Combine (tmp, "libpayload.dylib");
			File.WriteAllText (src, "this is not a valid Mach-O file");
			var target = Path.Combine (root, "Contents", "MonoBundle", "libpayload.dylib");

			var task = CreateTask<InstallNameTool> ();
			task.IntermediateNativeLibraryDir = root;
			var item = new TaskItem (src);
			item.SetMetadata ("ReidentifiedPath", target);
			item.SetMetadata ("DynamicLibraryId", "@executable_path/libpayload.dylib");
			task.DynamicLibrary = new ITaskItem [] { item };

			ExecuteTask (task, 1);

			Assert.That (target + ".tmp", Does.Not.Exist, "temporary file cleaned up");
			Assert.That (target, Does.Not.Exist, "target not created on failure");
		}

		[Test]
		[NonParallelizable]
		public void LimitsConcurrentToolProcesses ()
		{
			if (OperatingSystem.IsWindows ()) {
				Assert.Ignore ("This test requires a Unix shell.");
				return;
			}

			var tmp = Cache.CreateTemporaryDirectory ();
			var root = Path.Combine (tmp, "output");
			var events = Path.Combine (tmp, "events");
			var xcrun = Path.Combine (tmp, "xcrun");
			var quotedEvents = "'" + events.Replace ("'", "'\\''") + "'";
			File.WriteAllText (xcrun, $"""
				#!/bin/sh
				if [ "$1" = "--find" ]; then
					printf 'find\n' >> {quotedEvents}
					printf '%s\n' "$0"
				else
					printf 'start\n' >> {quotedEvents}
					/bin/sleep 0.2
					printf 'end\n' >> {quotedEvents}
				fi
				""");
			File.SetUnixFileMode (xcrun, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);

			var task = CreateTask<InstallNameTool> ();
			task.IntermediateNativeLibraryDir = root;
			task.DynamicLibrary = Enumerable.Range (0, 20).Select (i => {
				var source = Path.Combine (tmp, $"lib{i}.dylib");
				File.WriteAllText (source, "library");
				var item = new TaskItem (source);
				item.SetMetadata ("ReidentifiedPath", Path.Combine (root, $"lib{i}.dylib"));
				item.SetMetadata ("UpdatedId", $"@rpath/lib{i}.dylib");
				item.SetMetadata ("StampFile", Path.Combine (root, $"lib{i}.stamp"));
				return (ITaskItem) item;
			}).ToArray ();

			var path = Environment.GetEnvironmentVariable ("PATH");
			try {
				Environment.SetEnvironmentVariable ("PATH", tmp + Path.PathSeparator + path);
				ExecuteTask (task);
				ExecuteTask (task);
			} finally {
				Environment.SetEnvironmentVariable ("PATH", path);
			}

			var lines = File.ReadAllLines (events);
			Assert.That (lines.Count (line => line == "find"), Is.EqualTo (1), "tool lookup");
			Assert.That (lines.Count (line => line == "start"), Is.EqualTo (20), "tool invocations");
			Assert.That (lines.Count (line => line == "end"), Is.EqualTo (20), "completed invocations");
			var active = 0;
			var peak = 0;
			foreach (var line in lines) {
				if (line == "start")
					peak = Math.Max (peak, ++active);
				else if (line == "end")
					active--;
			}
			Assert.That (peak, Is.LessThanOrEqualTo (Math.Min (Environment.ProcessorCount, 4)), "concurrent invocations");
			Assert.That (active, Is.Zero, "all invocations completed");
			foreach (var item in task.DynamicLibrary) {
				Assert.That (item.GetMetadata ("ReidentifiedPath"), Does.Exist, "output");
				Assert.That (item.GetMetadata ("StampFile"), Does.Exist, "stamp");
			}
		}

		[Test]
		public void DoesNotCopyWhenToolLookupFails ()
		{
			if (!OperatingSystem.IsMacOS ()) {
				Assert.Ignore ("This test requires xcrun.");
				return;
			}

			var tmp = Cache.CreateTemporaryDirectory ();
			var source = Path.Combine (tmp, "lib.dylib");
			var target = Path.Combine (tmp, "output", "lib.dylib");
			File.WriteAllText (source, "library");
			var item = new TaskItem (source);
			item.SetMetadata ("ReidentifiedPath", target);
			item.SetMetadata ("UpdatedId", "@rpath/lib.dylib");

			var task = CreateTask<InstallNameTool> ();
			task.SdkDevPath = Path.Combine (tmp, "missing-xcode");
			task.IntermediateNativeLibraryDir = Path.Combine (tmp, "output");
			task.DynamicLibrary = [item];

			ExecuteTask (task, 1);

			Assert.That (Engine.Logger.ErrorEvents [0].Message, Does.Contain ("xcrun"), "error identifies the failing tool");
			Assert.That (target, Does.Not.Exist, "target");
			Assert.That (target + ".tmp", Does.Not.Exist, "temporary file");
		}
	}
}
