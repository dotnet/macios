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
		public void CopyTargetsRestoreBundleResourcesOnlyWhenFrameworkIsCopied ()
		{
			if (!File.Exists ("/usr/bin/ditto"))
				Assert.Ignore ("The Ditto task requires macOS.");

			var tmpdir = Cache.CreateTemporaryDirectory ();
			var source = Path.Combine (tmpdir, "source");
			var appBundle = Path.Combine (tmpdir, "app");
			var destination = Path.Combine (appBundle, "Frameworks", "Example.framework");
			var sourceBinary = Path.Combine (source, "Example.Binary");
			Directory.CreateDirectory (source);
			Directory.CreateDirectory (destination);
			var sourceResources = Path.Combine (source, "Resources");
			Directory.CreateDirectory (sourceResources);
			File.WriteAllText (sourceBinary, "native binary");
			var sourceResource = Path.Combine (sourceResources, "PrivacyInfo.xcprivacy");
			File.WriteAllText (sourceResource, "framework");
			var bundleResource = Path.Combine (tmpdir, "PrivacyInfo.xcprivacy");
			File.WriteAllText (bundleResource, "overlay!");
			var destinationResource = Path.Combine (destination, "Resources", "PrivacyInfo.xcprivacy");
			var intermediate = Path.Combine (tmpdir, "obj");
			Directory.CreateDirectory (intermediate);
			var nativeReferenceIdentity = Path.Combine (intermediate, "NativeReferenceIdentity.cache");
			File.WriteAllText (nativeReferenceIdentity, "reference identity");
			var root = ProjectRootElement.Create (Engine.ProjectCollection);
			var properties = root.AddPropertyGroup ();
			properties.AddProperty ("_TaskAssemblyName", typeof (Ditto).Assembly.Location);
			properties.AddProperty ("AppBundleDir", appBundle);
			properties.AddProperty ("DeviceSpecificIntermediateOutputPath", intermediate + Path.DirectorySeparatorChar);
			properties.AddProperty ("IsMacEnabled", "true");
			properties.AddProperty ("_CanOutputAppBundle", "true");
			properties.AddProperty ("_RelativePublishDir", appBundle + Path.DirectorySeparatorChar);
			properties.AddProperty ("_NativeReferenceIdentityFile", nativeReferenceIdentity);
			var tasksAssembly = typeof (Microsoft.Build.Tasks.ReadLinesFromFile).Assembly.Location;
			root.AddUsingTask ("ReadLinesFromFile", tasksAssembly, "");
			root.AddImport (Path.Combine (Configuration.RootPath, "msbuild", "Xamarin.Shared", "Xamarin.Shared.targets"));
			root.AddImport (Path.Combine (Configuration.RootPath, "dotnet", "targets", "Xamarin.Shared.Sdk.targets"));
			root.AddTarget ("_CollectDecompressedPlugins");
			root.AddTarget ("_ComputeFrameworkFilesToPublish");
			root.AddTarget ("_CollectDecompressedXpcServices");
			root.AddTarget ("_ComputeBundleResourceOutputPaths");
			root.AddTarget ("BuildFrameworkAndRestore").DependsOnTargets = "_CopyDirectoriesToBundle;_RestoreBundleResourcesToBundle";
			var framework = root.AddItem ("_DirectoriesToPublish", sourceBinary);
			framework.AddMetadata ("SourceDirectory", source);
			framework.AddMetadata ("TargetDirectory", destination);
			framework.AddMetadata ("ReplaceDestinationDirectory", "true");
			var resource = root.AddItem ("_ResolvedFileToPublishAlways", bundleResource);
			resource.AddMetadata ("RelativePath", Path.GetRelativePath (appBundle, destinationResource));
			var bundleResourceWithOutputPath = root.AddItem ("_BundleResourceWithOutputPath", sourceBinary);
			bundleResourceWithOutputPath.AddMetadata ("OutputPath", Path.Combine (appBundle, "Example.Binary"));

			var project = new Project (root, null, null, Engine.ProjectCollection);
			var logger = new ErrorLogger ();
			Assert.That (project.Build ("BuildFrameworkAndRestore", [logger]), Is.True, string.Join ("\n", logger.Errors));
			Assert.That (File.ReadAllText (destinationResource), Is.EqualTo ("overlay!"), "The overlay replaces the copied framework resource");

			Assert.That (project.Build ("BuildFrameworkAndRestore", [logger]), Is.True, string.Join ("\n", logger.Errors));
			Assert.That (File.ReadAllText (destinationResource), Is.EqualTo ("overlay!"), "An ordinary no-op build leaves the overlay unchanged");

			File.Delete (destinationResource);
			Assert.That (project.Build ("BuildFrameworkAndRestore", [logger]), Is.True, string.Join ("\n", logger.Errors));
			Assert.That (File.Exists (destinationResource), Is.False, "A no-op build skips restoration");

			File.Delete (Path.Combine (destination, "Example.Binary"));
			Assert.That (project.Build ("BuildFrameworkAndRestore", [logger]), Is.True, string.Join ("\n", logger.Errors));
			Assert.That (File.Exists (Path.Combine (destination, "Example.Binary")), Is.True, "The framework binary is recopied after its stamp is invalidated");
			Assert.That (File.ReadAllText (destinationResource), Is.EqualTo ("overlay!"), "Resources are restored after framework replacement");
		}

		[Test]
		public void CheckDirectoriesReturnsMissingOrIncompleteDirectories ()
		{
			var tmpdir = Cache.CreateTemporaryDirectory ();
			var incomplete = Directory.CreateDirectory (Path.Combine (tmpdir, "incomplete")).FullName;
			var valid = Directory.CreateDirectory (Path.Combine (tmpdir, "valid")).FullName;
			var validWithFile = Directory.CreateDirectory (Path.Combine (tmpdir, "valid-with-file")).FullName;
			var expectedFile = Path.Combine (validWithFile, "Framework.Bar");
			File.WriteAllText (expectedFile, "");
			var missing = Path.Combine (tmpdir, "missing");
			var missingStamp = Path.Combine (tmpdir, "missing.stamp");
			var incompleteItem = new TaskItem (incomplete);
			incompleteItem.SetMetadata ("ExpectedFile", "Framework.Bar");
			var validItem = new TaskItem (valid);
			var validWithFileItem = new TaskItem (validWithFile);
			validWithFileItem.SetMetadata ("ExpectedFile", "Framework.Bar");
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
			var intermediate = Path.Combine (tmpdir, "obj");
			Directory.CreateDirectory (intermediate);
			var firstApp = Path.Combine (tmpdir, "first.app");
			var secondApp = Path.Combine (tmpdir, "second.app");
			var oldFramework = Path.Combine (firstApp, "Frameworks", "Old.framework");
			var currentFramework = Path.Combine (firstApp, "Frameworks", "Current.framework");
			var otherAppFramework = Path.Combine (secondApp, "Frameworks", "Other.framework");
			var oldPlugins = Path.Combine (firstApp, "PlugIns");
			Directory.CreateDirectory (oldFramework);
			Directory.CreateDirectory (oldPlugins);
			Directory.CreateDirectory (currentFramework);
			Directory.CreateDirectory (otherAppFramework);

			Project CreateProject (string appBundle, string framework, string? plugin = null)
			{
				var root = ProjectRootElement.Create (Engine.ProjectCollection);
				var properties = root.AddPropertyGroup ();
				properties.AddProperty ("_TaskAssemblyName", typeof (Ditto).Assembly.Location);
				properties.AddProperty ("AppBundleDir", appBundle);
				properties.AddProperty ("IsMacEnabled", "true");
				properties.AddProperty ("DeviceSpecificIntermediateOutputPath", intermediate + Path.DirectorySeparatorChar);
				root.AddUsingTask ("ReadLinesFromFile", typeof (Microsoft.Build.Tasks.ReadLinesFromFile).Assembly.Location, "");
				root.AddImport (Path.Combine (Configuration.RootPath, "msbuild", "Xamarin.Shared", "Xamarin.Shared.targets"));
				root.AddImport (Path.Combine (Configuration.RootPath, "dotnet", "targets", "Xamarin.Shared.Sdk.targets"));
				var frameworkItem = root.AddItem ("_DirectoriesToPublish", Path.Combine (tmpdir, "native", Path.GetFileNameWithoutExtension (framework)));
				frameworkItem.AddMetadata ("TargetDirectory", framework);
				frameworkItem.AddMetadata ("SourceDirectory", Path.Combine (tmpdir, "native"));
				frameworkItem.AddMetadata ("ReplaceDestinationDirectory", "true");
				if (plugin is not null) {
					var pluginItem = root.AddItem ("_DirectoriesToPublish", plugin);
					pluginItem.AddMetadata ("TargetDirectory", plugin);
					pluginItem.AddMetadata ("SourceDirectory", plugin);
				}
				return new Project (root, null, null, Engine.ProjectCollection);
			}

			void BuildStampTarget (Project project, string target = "_CreateStampLocationForCopyDirectoriesToBundle")
			{
				var logger = new ErrorLogger ();
				Assert.That (project.Build (target, [logger]), Is.True, string.Join ("\n", logger.Errors));
			}

			var firstProject = CreateProject (firstApp, oldFramework);
			BuildStampTarget (firstProject);
			var publishedFrameworksFile = Directory.GetFiles (intermediate, "PublishedFrameworkDirectories.*.cache").Single ();
			File.AppendAllLines (publishedFrameworksFile, [oldPlugins]);

			var updatedProject = CreateProject (firstApp, currentFramework, oldPlugins);
			BuildStampTarget (updatedProject);
			Assert.That (Directory.Exists (oldFramework), Is.False, "Frameworks removed from the current publish set are deleted");
			Assert.That (Directory.Exists (oldPlugins), Is.True, "PlugIns directories are not removed as stale frameworks");
			var publishedDirectories = File.ReadAllLines (publishedFrameworksFile);
			Assert.That (publishedDirectories, Is.EqualTo ([currentFramework]));
			Assert.That (publishedDirectories, Does.Not.Contain (oldPlugins));

			BuildStampTarget (CreateProject (secondApp, otherAppFramework));
			Assert.That (Directory.Exists (currentFramework), Is.True, "Building to another app bundle does not delete the first app's frameworks");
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
			var nonReplacingResource = new TaskItem (Path.Combine (tmpdir, "non-replacing-resource.dat"));
			nonReplacingResource.SetMetadata ("DestinationPath", Path.Combine (nonReplacingFrameworkDirectory.ItemSpec, "resource.dat"));

			var task = CreateTask<FilterFilesInDirectories> ();
			task.Directories = [frameworkDirectory, nonReplacingFrameworkDirectory];
			task.Files = [resource, content, settings, nonReplacingResource];

			ExecuteTask (task);

			Assert.That (
				task.FilteredFiles.Select (item => item.GetMetadata ("DestinationPath")),
				Is.EquivalentTo ([resource.GetMetadata ("DestinationPath"), content.GetMetadata ("DestinationPath")])
			);
		}
	}
}
