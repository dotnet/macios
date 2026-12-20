// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.Collections.Generic;
using System.IO;
using System.Linq;

using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

using NUnit.Framework;

using Xamarin.Tests;

namespace Xamarin.MacDev.Tasks {
	[TestFixture]
	public class CompareBuildInputsTaskTests : TestBase {
		[Test]
		public void OrderDoesNotMatter ()
		{
			var task = Compare (new [] { "A=1", "B=2" }, ("B", "2"), ("A", "1"));
			Assert.That (task.BuildInputsChanged, Is.False);
		}

		[Test]
		public void AddedAndRemovedInputs ()
		{
			var task = Compare (new [] { "A=1", "Removed=" }, ("A", "1"), ("Added", ""));
			Assert.That (task.BuildInputsChanged, Is.True, "Changed");
			var messages = string.Join ("\n", Engine.Logger.MessageEvents.Select (v => v.Message));
			Assert.That (messages, Does.Contain ("Added ('' -> ''), Removed ('' -> '')"), "Message");
		}

		[Test]
		public void MultiLineValue ()
		{
			Assert.That (Compare (new [] { "A=", " a;", " b" }, ("A", "\n a;\n b")).BuildInputsChanged, Is.False, "Unchanged");

			var task = Compare (new [] { "A=", " a;", " b" }, ("A", "\n a;"));
			Assert.That (task.BuildInputsChanged, Is.True, "Changed");
			var messages = string.Join ("\n", Engine.Logger.MessageEvents.Select (v => v.Message));
			Assert.That (messages, Does.Contain ("A ('"), "Message");
		}

		CompareBuildInputs Compare (string [] savedInputs, params (string Name, string Value) [] currentInputs)
		{
			var file = Path.Combine (Cache.CreateTemporaryDirectory (), "build-inputs.txt");
			File.WriteAllLines (file, savedInputs);
			var task = CreateTask<CompareBuildInputs> ();
			task.BuildInputs = currentInputs.Select (v => (ITaskItem) new TaskItem (v.Name, new Dictionary<string, string> { { "Value", v.Value } })).ToArray ();
			task.BuildInputsFile = file;
			ExecuteTask (task);
			return task;
		}
	}
}
