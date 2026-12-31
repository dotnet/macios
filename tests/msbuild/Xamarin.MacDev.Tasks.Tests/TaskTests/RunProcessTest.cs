// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Threading;

using Microsoft.Build.Utilities;

using NUnit.Framework;

using Xamarin.Tests;
using Xamarin.Utils;

namespace Xamarin.MacDev.Tasks {
	[TestFixture]
	public class RunProcessTest : TestBase {
		[TestCase (true)]
		[TestCase (false)]
		public void PreservesExecutableAndArguments (bool argumentList)
		{
			if (OperatingSystem.IsWindows ())
				Assert.Ignore ("Requires /bin/sh.");
			var directory = Cache.CreateTemporaryDirectory ();
			var executable = Path.Combine (directory, "shell $HOME `echo expanded` \"quotes\" 'apostrophes'");
			File.CreateSymbolicLink (executable, "/bin/sh");
			var script = Path.Combine (directory, "arguments.sh");
			File.WriteAllText (script, "printf '%s\\n' \"$@\" > arguments.txt\n");
			var arguments = new [] { script, "", "with spaces", "$HOME", "`echo expanded`", "\"quotes\"", "'apostrophes'", argumentList ? "plain" : "\\backslash", "" };
			var task = CreateTask<RunProcess> ();
			task.Executable = executable;
			task.WorkingDirectory = directory;
			if (argumentList)
				task.ArgumentList = arguments.Select (v => new TaskItem (v)).ToArray ();
			else
				task.Arguments = StringUtils.QuoteForProcess (script) + """ "" "with spaces" $HOME "`echo expanded`" "\"quotes\"" "'apostrophes'" \backslash "" """;

			ExecuteTask (task);

			Assert.That (File.ReadAllLines (Path.Combine (directory, "arguments.txt")), Is.EqualTo (arguments.Skip (1)), "literal arguments and empty values");
		}

		[Test]
		public void ReportsFailure ()
		{
			if (OperatingSystem.IsWindows ())
				Assert.Ignore ("Requires /bin/sh.");
			var task = CreateTask<RunProcess> ();
			task.Executable = "/bin/sh";
			task.Arguments = "-c \"exit 42\"";

			ExecuteTask (task, expectedErrorCount: 1);

			Assert.That (task.ExitCode, Is.EqualTo (42), "process exit code");
			Assert.That (Engine.Logger.ErrorEvents [0].Code, Is.EqualTo ("MT0117"), "diagnostic code");
		}

		[Test]
		public void RejectsConflictingArguments ()
		{
			var task = CreateTask<RunProcess> ();
			task.Executable = "/must-not-run";
			task.Arguments = "one";
			task.ArgumentList = [new TaskItem ("two")];

			ExecuteTask (task, expectedErrorCount: 1);

			Assert.That (Engine.Logger.ErrorEvents [0].Message, Does.Contain ("either Arguments or ArgumentList"), "argument validation");
			Assert.That (Engine.Logger.ErrorEvents [0].Code, Is.EqualTo ("MT7301"), "diagnostic code");
		}

		[Test]
		public void CancelsBeforeExecution ()
		{
			var task = CreateTask<RunProcess> ();
			task.Executable = "/must-not-run";
			task.Cancel ();
			var execution = System.Threading.Tasks.Task.Run (task.Execute);
			Assert.That (execution.Wait (TimeSpan.FromSeconds (10)), Is.True, "bounded cancellation");
			Assert.That (execution.Result, Is.False, "cancelled task");
			Assert.That (Engine.Logger.ErrorEvents.Single ().Message, Does.Contain ("was cancelled"), "cancellation error");
			Assert.That (Engine.Logger.ErrorEvents.Single ().Code, Is.EqualTo ("MT7302"), "diagnostic code");
		}

		[TestCase (false)]
		[TestCase (true)]
		public void CancelsWithInheritedOutput (bool exitRoot)
		{
			if (OperatingSystem.IsWindows ())
				Assert.Ignore ("Requires /bin/sh.");
			var directory = Cache.CreateTemporaryDirectory ();
			var script = Path.Combine (directory, "child.sh");
			File.WriteAllText (script, "echo $$ > root.pid\n/bin/sleep 120 &\necho $! > child.pid\n" + (exitRoot ? "exit 0\n" : "wait\n"));
			var task = CreateTask<RunProcess> ();
			task.Executable = "/bin/sh";
			task.ArgumentList = [new TaskItem (script)];
			task.WorkingDirectory = directory;
			var execution = System.Threading.Tasks.Task.Run (task.Execute);
			try {
				Assert.That (SpinWait.SpinUntil (() => File.Exists (Path.Combine (directory, "child.pid")) && File.ReadAllText (Path.Combine (directory, "child.pid")).Trim ().Length > 0, TimeSpan.FromSeconds (10)), Is.True, "child startup");
				if (exitRoot) {
					var rootPid = int.Parse (File.ReadAllText (Path.Combine (directory, "root.pid")).Trim ());
					Assert.That (SpinWait.SpinUntil (() => HasExited (rootPid), TimeSpan.FromSeconds (10)), Is.True, "root exit");
				}
				Assert.That (execution.IsCompleted, Is.False, "output pipes must remain open before cancellation");
				task.Cancel ();
				Assert.That (execution.Wait (TimeSpan.FromSeconds (10)), Is.True, "cancellation must not wait for inherited output pipes");
				Assert.That (execution.Result, Is.False, "cancelled task");
				Assert.That (Engine.Logger.ErrorEvents.Any (v => v.Message?.Contains ("was cancelled") == true), Is.True, "cancellation error");
			} finally {
				task.Cancel ();
				foreach (var name in new [] { "child.pid", "root.pid" }) {
					var path = Path.Combine (directory, name);
					if (File.Exists (path) && int.TryParse (File.ReadAllText (path).Trim (), out var pid) && !HasExited (pid)) {
						using var process = Process.GetProcessById (pid);
						process.Kill (entireProcessTree: true);
						Assert.That (process.WaitForExit (10000), Is.True, "test process cleanup");
					}
				}
				Assert.That (execution.Wait (TimeSpan.FromSeconds (10)), Is.True, "task cleanup");
			}
		}

		static bool HasExited (int pid)
		{
			try {
				using var process = Process.GetProcessById (pid);
				return process.HasExited;
			} catch (ArgumentException) {
				return true;
			}
		}
	}
}
