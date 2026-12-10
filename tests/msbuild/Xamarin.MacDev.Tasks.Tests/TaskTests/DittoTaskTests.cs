// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

#nullable enable

using System.IO;

using Microsoft.Build.Utilities;
using NUnit.Framework;

using Xamarin;
using Xamarin.MacDev.Tasks;

namespace Xamarin.MacDev.Tasks.Tests {
	[TestFixture]
	public class DittoTaskTests : TestBase {
		[Test]
		public void ReplaceDestinationDirectoryRemovesFilesNotInSource ()
		{
			if (!File.Exists ("/usr/bin/ditto"))
				Assert.Ignore ("The Ditto task requires macOS.");

			var tmpdir = Cache.CreateTemporaryDirectory ();
			var source = Path.Combine (tmpdir, "source");
			var destination = Path.Combine (tmpdir, "destination");
			Directory.CreateDirectory (source);
			Directory.CreateDirectory (destination);
			File.WriteAllText (Path.Combine (source, "Current.txt"), "current");
			File.WriteAllText (Path.Combine (destination, "Removed.txt"), "stale");

			var task = CreateTask<Ditto> ();
			task.Source = new TaskItem (source);
			task.Destination = new TaskItem (destination);
			task.ReplaceDestinationDirectory = true;
			task.CreateOutputFiles = false;

			ExecuteTask (task);

			Assert.That (File.Exists (Path.Combine (destination, "Current.txt")), Is.True, "Current file was copied");
			Assert.That (File.Exists (Path.Combine (destination, "Removed.txt")), Is.False, "Stale file was removed");
		}
	}
}
