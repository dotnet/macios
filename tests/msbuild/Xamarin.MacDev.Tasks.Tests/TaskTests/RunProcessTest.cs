// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.IO;
using System.Linq;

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
		}
	}
}
