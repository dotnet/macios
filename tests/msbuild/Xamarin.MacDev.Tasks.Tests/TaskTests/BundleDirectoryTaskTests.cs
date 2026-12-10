// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

#nullable enable

using System.Collections.Generic;
using System.IO;
using System.Linq;

using Microsoft.Build.Construction;
using Microsoft.Build.Evaluation;
using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;
using NUnit.Framework;

using Xamarin;
using Xamarin.MacDev.Tasks;
using Xamarin.Tests;

namespace Xamarin.MacDev.Tasks.Tests {
	[TestFixture]
	public class BundleDirectoryTaskTests : TestBase {
		class ErrorLogger : Microsoft.Build.Utilities.Logger {
			public List<string> Errors { get; } = [];

			public override void Initialize (IEventSource eventSource)
			{
				eventSource.ErrorRaised += (sender, e) => Errors.Add (e.Message ?? "");
			}
		}

		[Test]
		public void CopyMarkerIsNotInferredWhenCopyTargetIsSkipped ()
		{
			if (!File.Exists ("/usr/bin/ditto"))
				Assert.Ignore ("The Ditto task requires macOS.");

			var tmpdir = Cache.CreateTemporaryDirectory ();
			if (Directory.Exists (tmpdir))
				Directory.Delete (tmpdir, recursive: true);
			Directory.CreateDirectory (tmpdir);
			var source = Path.Combine (tmpdir, "source");
			var destination = Path.Combine (tmpdir, "destination");
			Directory.CreateDirectory (source);
			File.WriteAllText (Path.Combine (source, "Current.txt"), "current");
			var stamp = Path.Combine (tmpdir, "copy.stamp");
			var root = ProjectRootElement.Create (Engine.ProjectCollection);
			var properties = root.AddPropertyGroup ();
			properties.AddProperty ("Source", source);
			properties.AddProperty ("Destination", destination);
			properties.AddProperty ("Stamp", stamp);
			var marker = Path.Combine (tmpdir, "restored.txt");
			properties.AddProperty ("Marker", marker);
			properties.AddProperty ("_TaskAssemblyName", typeof (Ditto).Assembly.Location);
			root.AddImport (Path.Combine (Configuration.RootPath, "msbuild", "Xamarin.Shared", "Xamarin.Shared.targets"));

			var reset = root.AddTarget ("ResetCopyMarker");
			reset.AddPropertyGroup ().AddProperty ("DidCopy", "false");

			var copy = root.AddTarget ("CopyFramework");
			copy.DependsOnTargets = "ResetCopyMarker";
			copy.Inputs = "$(Source)/Current.txt";
			copy.Outputs = "$(Stamp)";
			var ditto = copy.AddTask ("Xamarin.MacDev.Tasks.Ditto");
			ditto.SetParameter ("Source", "$(Source)");
			ditto.SetParameter ("Destination", "$(Destination)");
			ditto.SetParameter ("StampFile", "$(Stamp)");
			ditto.SetParameter ("CreateOutputFiles", "false");
			ditto.AddOutputProperty ("DidCopy", "DidCopy");

			var restore = root.AddTarget ("RestoreBundleResources");
			restore.Condition = "'$(DidCopy)' == 'true'";
			var writeMarker = restore.AddTask ("Microsoft.Build.Tasks.WriteLinesToFile");
			writeMarker.SetParameter ("File", "$(Marker)");
			writeMarker.SetParameter ("Lines", "restored");
			writeMarker.SetParameter ("Overwrite", "true");

			root.AddTarget ("Build").DependsOnTargets = "CopyFramework;RestoreBundleResources";
			var project = new Project (root, null, null, Engine.ProjectCollection);
			Assert.That (project.Build ("Build"), Is.True);
			Assert.That (File.Exists (marker), Is.True, "Restoration runs after a framework copy");

			File.Delete (marker);
			Assert.That (project.Build ("Build"), Is.True);
			Assert.That (File.Exists (marker), Is.False, "A no-op build skips restoration");
		}

		[Test]
		public void CheckDirectoriesReturnsMissingOrIncompleteDirectories ()
		{
			var tmpdir = Cache.CreateTemporaryDirectory ();
			var incomplete = Directory.CreateDirectory (Path.Combine (tmpdir, "incomplete")).FullName;
			var valid = Directory.CreateDirectory (Path.Combine (tmpdir, "valid")).FullName;
			var validWithFile = Directory.CreateDirectory (Path.Combine (tmpdir, "valid-with-file")).FullName;
			var expectedFile = Path.Combine (validWithFile, "Framework.framework");
			File.WriteAllText (expectedFile, "");
			var missing = Path.Combine (tmpdir, "missing");
			var missingStamp = Path.Combine (tmpdir, "missing.stamp");
			var incompleteItem = new TaskItem (incomplete);
			incompleteItem.SetMetadata ("ExpectedFile", Path.Combine (incomplete, "Framework"));
			var validItem = new TaskItem (valid);
			var validWithFileItem = new TaskItem (validWithFile);
			validWithFileItem.SetMetadata ("ExpectedFile", expectedFile.Replace (Path.DirectorySeparatorChar, '\\'));
			var missingItem = new TaskItem (missing);
			missingItem.SetMetadata ("StampLocation", missingStamp);

			var task = CreateTask<CheckDirectories> ();
			task.Directories = [incompleteItem, validItem, validWithFileItem, missingItem];

			ExecuteTask (task);

			Assert.That (task.InvalidDirectories.Select (item => item.ItemSpec), Is.EqualTo ([incomplete, missing]));
			Assert.That (task.InvalidDirectories.Single (item => item.ItemSpec == missing).GetMetadata ("StampLocation"), Is.EqualTo (missingStamp));
		}

		[Test]
		public void CreateStampLocationRemovesFrameworksNoLongerPublished ()
		{
			var tmpdir = Cache.CreateTemporaryDirectory ();
			if (Directory.Exists (tmpdir))
				Directory.Delete (tmpdir, recursive: true);
			Directory.CreateDirectory (tmpdir);
			var intermediate = Path.Combine (tmpdir, "obj");
			Directory.CreateDirectory (intermediate);
			var oldFramework = Path.Combine (tmpdir, "Frameworks", "Old.framework");
			var currentFramework = Path.Combine (tmpdir, "Frameworks", "Current.framework");
			Directory.CreateDirectory (oldFramework);
			var publishedFrameworksFile = Path.Combine (intermediate, "PublishedFrameworkDirectories.cache");
			var oldPlugins = Path.Combine (tmpdir, "PlugIns");
			Directory.CreateDirectory (oldPlugins);
			File.WriteAllLines (publishedFrameworksFile, [oldFramework, oldPlugins]);
			var frameworkRemovedMarker = Path.Combine (tmpdir, "framework-removed.marker");

			var root = ProjectRootElement.Create (Engine.ProjectCollection);
			var properties = root.AddPropertyGroup ();
			properties.AddProperty ("_TaskAssemblyName", typeof (Ditto).Assembly.Location);
			properties.AddProperty ("IsMacEnabled", "true");
			properties.AddProperty ("DeviceSpecificIntermediateOutputPath", intermediate + Path.DirectorySeparatorChar);
			properties.AddProperty ("FrameworkRemovedMarker", frameworkRemovedMarker);
			var tasksAssembly = typeof (Microsoft.Build.Tasks.ReadLinesFromFile).Assembly.Location;
			root.AddUsingTask ("ReadLinesFromFile", tasksAssembly, "");
			root.AddImport (Path.Combine (Configuration.RootPath, "msbuild", "Xamarin.Shared", "Xamarin.Shared.targets"));
			root.AddImport (Path.Combine (Configuration.RootPath, "dotnet", "targets", "Xamarin.Shared.Sdk.targets"));
			var framework = root.AddItem ("_DirectoriesToPublish", currentFramework);
			framework.AddMetadata ("TargetDirectory", currentFramework);
			framework.AddMetadata ("SourceDirectory", currentFramework);
			framework.AddMetadata ("ReplaceDestinationDirectory", "true");
			var plugin = root.AddItem ("_DirectoriesToPublish", oldPlugins);
			plugin.AddMetadata ("TargetDirectory", oldPlugins);
			plugin.AddMetadata ("SourceDirectory", oldPlugins);
			var verifyFrameworkRemoval = root.AddTarget ("VerifyFrameworkRemoval");
			verifyFrameworkRemoval.DependsOnTargets = "_CreateStampLocationForCopyDirectoriesToBundle";
			var writeMarker = verifyFrameworkRemoval.AddTask ("Microsoft.Build.Tasks.WriteLinesToFile");
			writeMarker.Condition = "'$(_FrameworkDirectoriesRemoved)' == 'true'";
			writeMarker.SetParameter ("File", "$(FrameworkRemovedMarker)");
			writeMarker.SetParameter ("Lines", "framework removed");
			writeMarker.SetParameter ("Overwrite", "true");

			var project = new Project (root, null, null, Engine.ProjectCollection);
			var logger = new ErrorLogger ();
			Assert.That (project.Build ("VerifyFrameworkRemoval", [logger]), Is.True, string.Join ("\n", logger.Errors));

			Assert.That (Directory.Exists (oldFramework), Is.False, "Frameworks removed from the current publish set are deleted");
			Assert.That (Directory.Exists (oldPlugins), Is.True, "PlugIns directories are not removed as stale frameworks");
			var publishedDirectories = File.ReadAllLines (publishedFrameworksFile);
			Assert.That (publishedDirectories, Does.Contain (currentFramework));
			Assert.That (publishedDirectories, Does.Not.Contain (oldPlugins));
			Assert.That (File.Exists (frameworkRemovedMarker), Is.True, "The restore target sees that stale frameworks were removed");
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
