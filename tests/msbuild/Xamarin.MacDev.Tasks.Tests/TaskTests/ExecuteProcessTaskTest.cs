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

			Assert.That (Engine.Logger.MessageEvents.Select (message => message.Message), Is.EqualTo (values.Select (value => $"<{value}>")));
		}
	}
}
