// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

#nullable enable

using System.IO;
using System.Linq;

using Microsoft.Build.Utilities;
using NUnit.Framework;

using Xamarin;
using Xamarin.MacDev.Tasks;

namespace Xamarin.MacDev.Tasks.Tests {
	[TestFixture]
	public class BundleDirectoryTaskTests : TestBase {
		[Test]
		public void CheckDirectoriesReturnsMissingDirectories ()
		{
			var tmpdir = Cache.CreateTemporaryDirectory ();
			var existing = Directory.CreateDirectory (Path.Combine (tmpdir, "existing")).FullName;
			var missing = Path.Combine (tmpdir, "missing");
			var missingStamp = Path.Combine (tmpdir, "missing.stamp");
			var existingItem = new TaskItem (existing);
			var missingItem = new TaskItem (missing);
			missingItem.SetMetadata ("StampLocation", missingStamp);

			var task = CreateTask<CheckDirectories> ();
			task.Directories = [existingItem, missingItem];

			ExecuteTask (task);

			Assert.That (task.MissingDirectories.Select (item => item.ItemSpec), Is.EqualTo ([missing]));
			Assert.That (task.MissingDirectories.Single ().GetMetadata ("StampLocation"), Is.EqualTo (missingStamp));
		}

		[Test]
		public void FilterFilesInDirectoriesMatchesReplacedFrameworksOnly ()
		{
			var tmpdir = Cache.CreateTemporaryDirectory ();
			var app = Path.Combine (tmpdir, "Company.framework.Sample.app");
			var framework = Path.Combine (app, "Frameworks", "Example.framework");
			Directory.CreateDirectory (framework);
			var resource = new TaskItem (Path.Combine (tmpdir, "resource.dat"));
			resource.SetMetadata ("DestinationPath", Path.Combine (framework, "resource.dat"));
			var content = new TaskItem (Path.Combine (tmpdir, "PrivacyInfo.xcprivacy"));
			content.SetMetadata ("DestinationPath", Path.Combine (framework, "PrivacyInfo.xcprivacy"));
			var settings = new TaskItem (Path.Combine (tmpdir, "Root.plist"));
			settings.SetMetadata ("DestinationPath", Path.Combine (app, "Settings.bundle", "Root.plist"));
			var frameworkDirectory = new TaskItem (framework);
			frameworkDirectory.SetMetadata ("TargetDirectory", framework);
			frameworkDirectory.SetMetadata ("ReplaceDestinationDirectory", "true");
			var nonReplacingFrameworkDirectory = new TaskItem (Path.Combine (app, "PlugIns", "Example.framework"));
			nonReplacingFrameworkDirectory.SetMetadata ("TargetDirectory", nonReplacingFrameworkDirectory.ItemSpec);

			var task = CreateTask<FilterFilesInDirectories> ();
			task.Directories = [frameworkDirectory, nonReplacingFrameworkDirectory];
			task.Files = [resource, content, settings];

			ExecuteTask (task);

			Assert.That (
				task.FilteredFiles.Select (item => item.GetMetadata ("DestinationPath")),
				Is.EquivalentTo ([resource.GetMetadata ("DestinationPath"), content.GetMetadata ("DestinationPath")])
			);
		}
	}
}
