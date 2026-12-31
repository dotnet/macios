// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.IO;
using System.Linq;

using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

using NUnit.Framework;

namespace Xamarin.MacDev.Tasks {
	[TestFixture]
	public class ExecuteProcessTaskTest : TestBase {
		[Test]
		public void PassesLiteralArguments ()
		{
			if (!OperatingSystem.IsMacOS ())
				Assert.Ignore ("This test uses /usr/bin/printf.");

			var executable = CreateTempFile ("print '\"$; args");
			File.Delete (executable);
			File.CreateSymbolicLink (executable, "/usr/bin/printf");

			string [] values = ["space and\ttab", "'\"$HOME;*%3b", @"back\slash\", @"back\slash\""quote", ""];
			var task = CreateTask<ExecuteProcess> ();
			task.FileName = executable;
			task.Arguments = values.Prepend ("<%s>\n").Select (value => {
				var item = new TaskItem ("Argument");
				((ITaskItem2) item).SetMetadataValueLiteral ("Value", value);
				return item;
			}).ToArray ();

			ExecuteTask (task);

			var output = Engine.Logger.MessageEvents.Where (message => message.Importance == MessageImportance.High).Select (message => message.Message);
			Assert.That (output, Is.EqualTo (values.Select (value => $"<{value}>")));
		}

		[Test]
		public void SetsEnvironmentVariables ()
		{
			if (!OperatingSystem.IsMacOS ())
				Assert.Ignore ("This test uses /bin/sh.");

			var task = CreateTask<ExecuteProcess> ();
			task.FileName = "/bin/sh";
			task.Arguments = [new TaskItem ("-c"), new TaskItem ("printf '<%s><%s><%s>' \"$EXECUTE_PROCESS_A\" \"$EXECUTE_PROCESS_B\" \"${HOME-unset}\"")];
			task.EnvironmentVariables = [new TaskItem ("EXECUTE_PROCESS_A=value"), new TaskItem ("EXECUTE_PROCESS_B=x=y"), new TaskItem ("HOME")];
			task.ConsoleToMSBuild = true;

			ExecuteTask (task);

			Assert.That (task.ConsoleOutput.Select (item => item.ItemSpec), Is.EqualTo (new [] { "<value><x=y><unset>" }));
		}

		[TestCase (false)]
		[TestCase (true)]
		public void NonZeroExitCode (bool ignoreExitCode)
		{
			if (!OperatingSystem.IsMacOS ())
				Assert.Ignore ("This test uses /usr/bin/false.");

			var task = CreateTask<ExecuteProcess> ();
			task.FileName = "/usr/bin/false";
			task.IgnoreExitCode = ignoreExitCode;

			ExecuteTask (task, ignoreExitCode ? 0 : 1);
			if (!ignoreExitCode)
				Assert.That (Engine.Logger.ErrorEvents [0].Code, Is.EqualTo ("MT0117"));
		}

		[Test]
		public void Cancel ()
		{
			if (!OperatingSystem.IsMacOS ())
				Assert.Ignore ("This test uses /bin/sleep.");

			var task = CreateTask<ExecuteProcess> ();
			task.FileName = "/bin/sleep";
			task.Arguments = [new TaskItem ("60")];

			var execution = System.Threading.Tasks.Task.Run (task.Execute);
			task.Cancel ();

			Assert.That (execution.Wait (TimeSpan.FromSeconds (30)), Is.True, "Completed");
			Assert.That (execution.Result, Is.False, "Result");
		}
	}
}
