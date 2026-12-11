// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

#nullable enable

using System;
using System.IO;

using Microsoft.Build.Utilities;
using NUnit.Framework;

using Xamarin;
using Xamarin.MacDev.Tasks;

namespace Xamarin.MacDev.Tasks.Tests {
	[TestFixture]
	public class DittoTaskTests : TestBase {
		[Test]
		public void ReplaceDestinationDirectoryDefaultsToFalse ()
		{
			if (!File.Exists ("/usr/bin/ditto"))
				Assert.Ignore ("The Ditto task requires macOS.");

			var tmpdir = Cache.CreateTemporaryDirectory ();
			var source = Path.Combine (tmpdir, "source");
			var destination = Path.Combine (tmpdir, "destination");
			Directory.CreateDirectory (source);
			Directory.CreateDirectory (destination);
			File.WriteAllText (Path.Combine (source, "Current.txt"), "current");
			var staleFile = Path.Combine (destination, "Stale.txt");
			File.WriteAllText (staleFile, "stale");

			var task = CreateTask<Ditto> ();
			task.Source = new TaskItem (source);
			task.Destination = new TaskItem (destination);
			task.CreateOutputFiles = false;

			ExecuteTask (task);

			Assert.That (File.Exists (Path.Combine (destination, "Current.txt")), Is.True, "Current file was copied");
			Assert.That (File.Exists (staleFile), Is.True, "Existing destination files are preserved by default");
		}

		[Test]
		public void ReplaceDestinationDirectoryRemovesFilesNotInSource ()
		{
			if (!File.Exists ("/usr/bin/ditto"))
				Assert.Ignore ("The Ditto task requires macOS.");

			var tmpdir = Cache.CreateTemporaryDirectory ();
			var source = Path.Combine (tmpdir, "source");
			var destination = Path.Combine (tmpdir, "destination");
			var resource = Path.Combine (tmpdir, "Extra.dat");
			var content = Path.Combine (tmpdir, "PrivacyInfo.xcprivacy");
			Directory.CreateDirectory (source);
			Directory.CreateDirectory (destination);
			File.WriteAllText (Path.Combine (source, "Current.txt"), "current");
			File.WriteAllText (Path.Combine (destination, "Removed.txt"), "stale");
			File.WriteAllText (resource, "resource");
			File.WriteAllText (content, "content");

			var task = CreateTask<Ditto> ();
			task.Source = new TaskItem (source);
			task.Destination = new TaskItem (destination);
			task.ReplaceDestinationDirectory = true;
			task.CreateOutputFiles = false;

			ExecuteTask (task);
			var frameworkResource = Path.Combine (destination, "Current.txt");
			File.SetLastWriteTimeUtc (frameworkResource, DateTime.UtcNow.AddMinutes (1));
			File.WriteAllText (resource, "overlay");

			var smartCopy = CreateTask<SmartCopy> ();
			smartCopy.AlwaysCopy = true;
			smartCopy.SourceFiles = [new TaskItem (resource), new TaskItem (content)];
			smartCopy.DestinationFiles = [new TaskItem (frameworkResource), new TaskItem (Path.Combine (destination, "PrivacyInfo.xcprivacy"))];
			ExecuteTask (smartCopy);

			Assert.That (File.Exists (Path.Combine (destination, "Current.txt")), Is.True, "Current file was copied");
			Assert.That (File.Exists (Path.Combine (destination, "Removed.txt")), Is.False, "Stale file was removed");
			Assert.That (File.ReadAllText (frameworkResource), Is.EqualTo ("overlay"), "Bundle resource replaced framework file content");
			Assert.That (File.ReadAllText (Path.Combine (destination, "PrivacyInfo.xcprivacy")), Is.EqualTo ("content"), "Separately published content was restored");
		}

		[Test]
		public void ReplaceDestinationDirectoryDoesNotDeleteOverlappingSource ()
		{
			var destination = Path.Combine (Cache.CreateTemporaryDirectory (), "bundle");
			var source = Path.Combine (destination, "Frameworks", "Example.framework");
			Directory.CreateDirectory (source);
			var sourceFile = Path.Combine (source, "Example");
			File.WriteAllText (sourceFile, "framework");

			var task = CreateTask<Ditto> ();
			task.Source = new TaskItem (source);
			task.Destination = new TaskItem (destination);
			task.ReplaceDestinationDirectory = true;

			ExecuteTask (task, 1);

			Assert.That (File.ReadAllText (sourceFile), Is.EqualTo ("framework"), "Source framework is preserved");
		}
	}
}
