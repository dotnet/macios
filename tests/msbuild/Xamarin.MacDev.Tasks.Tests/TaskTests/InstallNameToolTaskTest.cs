using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

using NUnit.Framework;

using Xamarin.Utils;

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

			Assert.That (Directory.EnumerateFileSystemEntries (Path.GetDirectoryName (target)!, "*.tmp"), Is.Empty, "temporary file cleaned up");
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
			var arguments = Path.Combine (tmp, "arguments");
			var releaseFile = Path.Combine (tmp, "release");
			var xcrun = Path.Combine (tmp, "xcrun");
			var customTool = Path.Combine (tmp, "custom install name tool");
			var quotedEvents = "'" + events.Replace ("'", "'\\''") + "'";
			var quotedArguments = "'" + arguments.Replace ("'", "'\\''") + "'";
			var quotedReleaseFile = "'" + releaseFile.Replace ("'", "'\\''") + "'";
			File.WriteAllText (xcrun, $"""
				#!/bin/sh
				printf '%s\n' "$1" >> {quotedArguments}
				printf 'start\n' >> {quotedEvents}
				while [ ! -f {quotedReleaseFile} ]; do
					/bin/sleep 0.05
				done
				printf 'end\n' >> {quotedEvents}
				""");
			File.SetUnixFileMode (xcrun, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
			File.Copy (xcrun, customTool);
			File.SetUnixFileMode (customTool, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);

			var task = CreateTask<InstallNameTool> ();
			task.IntermediateNativeLibraryDir = root;
			task.MaxDegreeOfParallelism = "2";
			task.DynamicLibrary = Enumerable.Range (0, 20).Select (i => {
				var source = Path.Combine (tmp, $"lib{i}.dylib");
				File.WriteAllText (source, "library");
				var item = new TaskItem (source);
				item.SetMetadata ("ReidentifiedPath", Path.Combine (root, $"lib{i}.dylib"));
				item.SetMetadata ("UpdatedId", $"@rpath/lib{i}.dylib");
				item.SetMetadata ("StampFile", Path.Combine (root, $"lib{i}.stamp"));
				return (ITaskItem) item;
			}).ToArray ();
			var libraries = task.DynamicLibrary;

			var path = Environment.GetEnvironmentVariable ("PATH");
			try {
				Environment.SetEnvironmentVariable ("PATH", tmp + Path.PathSeparator + path);
				var execution = System.Threading.Tasks.Task.Run (() => ExecuteTask (task));
				var timeout = DateTime.UtcNow.AddSeconds (5);
				while (!execution.IsCompleted && DateTime.UtcNow < timeout) {
					if (File.Exists (events) && File.ReadAllLines (events).Count (line => line == "start") >= 2)
						break;
					System.Threading.Thread.Sleep (10);
				}
				var startedBeforeRelease = File.Exists (events) ? File.ReadAllLines (events).Count (line => line == "start") : 0;
				if (startedBeforeRelease >= 2)
					System.Threading.Thread.Sleep (100);
				File.WriteAllText (releaseFile, "");
				try {
					Assert.That (execution.Wait (TimeSpan.FromSeconds (10)), Is.True, "initial task completed");
				} finally {
					if (!execution.IsCompleted) {
						task.Cancel ();
						execution.Wait ();
					}
				}
				Assert.That (startedBeforeRelease, Is.GreaterThanOrEqualTo (2), "configured workers reached the barrier before release");

				ExecuteTask (task);

				var item = task.DynamicLibrary [0];
				var target = item.GetMetadata ("ReidentifiedPath");
				var stamp = item.GetMetadata ("StampFile");
				Assert.That (File.ReadAllText (stamp), Is.EqualTo ($"install_name_tool\n-id\n@rpath/lib0.dylib\n{target}.tmp"), "default stamp");
				task.DynamicLibrary = [item];
				task.InstallNameToolPath = customTool;
				ExecuteTask (task);
				ExecuteTask (task);
				Assert.That (File.ReadAllText (stamp), Is.EqualTo ($"tool-path: {customTool}\n-id\n@rpath/lib0.dylib\n{target}.tmp"), "override stamp");
				task.InstallNameToolPath = "";
				ExecuteTask (task);
			} finally {
				Environment.SetEnvironmentVariable ("PATH", path);
			}

			var lines = File.ReadAllLines (events);
			Assert.That (lines.Count (line => line == "start"), Is.EqualTo (22), "tool invocations");
			Assert.That (lines.Count (line => line == "end"), Is.EqualTo (22), "completed invocations");
			Assert.That (File.ReadAllLines (arguments).Count (arg => arg == "install_name_tool"), Is.EqualTo (21), "xcrun invocations");
			Assert.That (File.ReadAllLines (arguments).Count (arg => arg == "-id"), Is.EqualTo (1), "direct invocation");
			var active = 0;
			var peak = 0;
			foreach (var line in lines) {
				if (line == "start")
					peak = Math.Max (peak, ++active);
				else if (line == "end")
					active--;
			}
			Assert.That (peak, Is.EqualTo (2), "configured parallelism is used");
			Assert.That (active, Is.Zero, "all invocations completed");
			foreach (var item in libraries) {
				Assert.That (item.GetMetadata ("ReidentifiedPath"), Does.Exist, "output");
				Assert.That (item.GetMetadata ("StampFile"), Does.Exist, "stamp");
			}
		}

		[Test]
		public void CleansUpTemporaryFileWhenOverrideFails ()
		{
			if (OperatingSystem.IsWindows ()) {
				Assert.Ignore ("This test requires /usr/bin/false.");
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
			task.InstallNameToolPath = "/usr/bin/false";
			task.IntermediateNativeLibraryDir = Path.Combine (tmp, "output");
			task.DynamicLibrary = [item];

			ExecuteTask (task, 1);

			Assert.That (Engine.Logger.ErrorEvents [0].Message, Does.Contain (task.InstallNameToolPath), "error identifies the failing tool");
			Assert.That (target, Does.Not.Exist, "target");
			Assert.That (Directory.EnumerateFileSystemEntries (Path.GetDirectoryName (target)!, "*.tmp"), Is.Empty, "temporary file");
		}

		[Test]
		[NonParallelizable]
		public void CancellationStopsQueuedInstallNameToolProcesses ()
		{
			if (OperatingSystem.IsWindows ()) {
				Assert.Ignore ("This test requires a Unix shell.");
				return;
			}

			var tmp = Cache.CreateTemporaryDirectory ();
			var root = Path.Combine (tmp, "output");
			Directory.CreateDirectory (root);
			var events = Path.Combine (tmp, "events");
			var releaseFile = Path.Combine (tmp, "release");
			var tool = Path.Combine (tmp, "blocking install name tool");
			var quotedEvents = "'" + events.Replace ("'", "'\\''") + "'";
			var quotedReleaseFile = "'" + releaseFile.Replace ("'", "'\\''") + "'";
			File.WriteAllText (tool, $"""
				#!/bin/sh
				printf 'start\n' >> {quotedEvents}
				while [ ! -f {quotedReleaseFile} ]; do
					/bin/sleep 0.05
				done
				printf 'end\n' >> {quotedEvents}
				""");
			File.SetUnixFileMode (tool, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);

			var task = CreateTask<InstallNameTool> ();
			task.InstallNameToolPath = tool;
			task.IntermediateNativeLibraryDir = root;
			task.MaxDegreeOfParallelism = "2";
			task.DynamicLibrary = Enumerable.Range (0, 8).Select (i => {
				var source = Path.Combine (tmp, $"lib{i}.dylib");
				File.WriteAllText (source, "library");
				var item = new TaskItem (source);
				item.SetMetadata ("ReidentifiedPath", Path.Combine (root, $"lib{i}.dylib"));
				item.SetMetadata ("UpdatedId", $"@rpath/lib{i}.dylib");
				return (ITaskItem) item;
			}).ToArray ();

			var execution = System.Threading.Tasks.Task.Run (task.Execute);
			var timeout = DateTime.UtcNow.AddSeconds (5);
			while (!execution.IsCompleted && DateTime.UtcNow < timeout) {
				if (File.Exists (events) && File.ReadAllLines (events).Count (line => line == "start") >= 2)
					break;
				System.Threading.Thread.Sleep (10);
			}

			var startedBeforeCancel = File.Exists (events) ? File.ReadAllLines (events).Count (line => line == "start") : 0;
			task.Cancel ();
			var stoppedBeforeRelease = execution.Wait (TimeSpan.FromSeconds (5));
			if (!stoppedBeforeRelease)
				File.WriteAllText (releaseFile, "");
			Assert.That (execution.Wait (TimeSpan.FromSeconds (10)), Is.True, "task completed");
			Assert.That (stoppedBeforeRelease, Is.True, "active tools stopped before release");
			Assert.That (execution.Result, Is.False, "cancelled task result");
			var lines = File.ReadAllLines (events);
			Assert.That (startedBeforeCancel, Is.EqualTo (2), "configured workers started");
			Assert.That (lines.Count (line => line == "start"), Is.EqualTo (2), "no queued processes started");
			Assert.That (lines.Count (line => line == "end"), Is.Zero, "active tools were killed");
			Assert.That (Engine.Logger.ErrorEvents, Is.Empty, "cancellation does not log tool errors");
			Assert.That (Directory.EnumerateFileSystemEntries (root, "*.tmp", SearchOption.AllDirectories), Is.Empty, "temporary files cleaned up");
		}

		[Test]
		public void RunsToolOnCopyWithTargetName ()
		{
			if (OperatingSystem.IsWindows ()) {
				Assert.Ignore ("This test requires a Unix shell.");
				return;
			}

			// The ad-hoc signature identifier comes from the name of the file install_name_tool edits,
			// so it must be the target's name, not a random one (https://github.com/dotnet/macios/issues/27999).
			var tmp = Cache.CreateTemporaryDirectory ();
			var root = Path.Combine (tmp, "output");
			var names = Path.Combine (tmp, "names");
			var tool = Path.Combine (tmp, "recording install name tool");
			var quotedNames = "'" + names.Replace ("'", "'\\''") + "'";
			File.WriteAllText (tool, $"""
				#!/bin/sh
				for last; do :; done
				basename "$last" >> {quotedNames}
				""");
			File.SetUnixFileMode (tool, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
			var source = Path.Combine (tmp, "libsource.dylib");
			File.WriteAllText (source, "library");
			var target = Path.Combine (root, "Contents", "MonoBundle", "libfoo.dylib");
			var item = new TaskItem (source);
			item.SetMetadata ("ReidentifiedPath", target);
			item.SetMetadata ("UpdatedId", "@rpath/libfoo.dylib");

			var task = CreateTask<InstallNameTool> ();
			task.InstallNameToolPath = tool;
			task.IntermediateNativeLibraryDir = root;
			task.DynamicLibrary = [item];
			ExecuteTask (task);
			ExecuteTask (task);

			Assert.That (File.ReadAllLines (names), Is.EqualTo (new [] { "libfoo.dylib", "libfoo.dylib" }), "edited file names");
			Assert.That (target, Does.Exist, "target");
			Assert.That (Directory.EnumerateFileSystemEntries (Path.GetDirectoryName (target)!, "*.tmp"), Is.Empty, "temporary directory");
		}

		[Test]
		public void ReidentifyingLinkerSignedLibraryIsReproducible ()
		{
			if (!OperatingSystem.IsMacOS ()) {
				Assert.Ignore ("This test requires clang and install_name_tool.");
				return;
			}

			// ld ad-hoc signs ("linker-signed") arm64 libraries, and install_name_tool re-signs them.
			// Reidentifying the same library twice must give the same bytes, or lipo refuses to merge
			// the slices of a universal app (https://github.com/dotnet/macios/issues/27999).
			var tmp = Cache.CreateTemporaryDirectory ();
			var code = Path.Combine (tmp, "foo.c");
			File.WriteAllText (code, "int foo (void) { return 42; }\n");
			var source = Path.Combine (tmp, "libfoo.dylib");
			var rv = Execution.RunAsync ("xcrun", new List<string> { "clang", "-arch", "arm64", "-dynamiclib", "-o", source, code }).Result;
			Assert.That (rv.ExitCode, Is.EqualTo (0), "clang\n" + rv.Output.MergedOutput);

			var outputs = new List<string> ();
			foreach (var dir in new [] { "first", "second" }) {
				var root = Path.Combine (tmp, dir);
				var target = Path.Combine (root, "libfoo.dylib");
				var item = new TaskItem (source);
				item.SetMetadata ("ReidentifiedPath", target);
				item.SetMetadata ("UpdatedId", "@rpath/libfoo.dylib");

				var task = CreateTask<InstallNameTool> ();
				task.IntermediateNativeLibraryDir = root;
				task.DynamicLibrary = [item];
				ExecuteTask (task);
				outputs.Add (target);
			}

			Assert.That (File.ReadAllBytes (outputs [1]), Is.EqualTo (File.ReadAllBytes (outputs [0])), "identical output");
		}
	}
}
