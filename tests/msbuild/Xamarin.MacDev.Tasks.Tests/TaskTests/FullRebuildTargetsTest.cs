// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

#nullable enable

using System;
using System.Collections.Generic;
using System.IO;

using Microsoft.Build.Construction;
using Microsoft.Build.Evaluation;
using Microsoft.Build.Framework;
using NUnit.Framework;

using Xamarin.Tests;

namespace Xamarin.MacDev.Tasks.Tests {
	[TestFixture]
	public class FullRebuildTargetsTest : TestBase {
		class ErrorLogger : Microsoft.Build.Utilities.Logger {
			public List<string> Errors { get; } = [];

			public override void Initialize (IEventSource eventSource)
			{
				eventSource.ErrorRaised += (sender, e) => Errors.Add (e.Message ?? "");
			}
		}

		[Test]
		public void ChangedNativeReferenceArchiveThrowsAwayAppBundle ()
		{
			var tmpdir = Cache.CreateTemporaryDirectory ();
			var appBundle = Path.Combine (tmpdir, "bin", "App.app");
			var intermediate = Path.Combine (tmpdir, "obj") + Path.DirectorySeparatorChar;
			var deviceIntermediate = Path.Combine (intermediate, "device") + Path.DirectorySeparatorChar;
			var packageDirectory = Path.Combine (tmpdir, "package");
			var archive = Path.Combine (packageDirectory, "Binding.resources.zip");
			Directory.CreateDirectory (packageDirectory);
			File.WriteAllText (archive, "archive");

			var root = ProjectRootElement.Create (Engine.ProjectCollection);
			var properties = root.AddPropertyGroup ();
			properties.AddProperty ("_TaskAssemblyName", typeof (Ditto).Assembly.Location);
			properties.AddProperty ("_CanOutputAppBundle", "true");
			properties.AddProperty ("IsMacEnabled", "true");
			properties.AddProperty ("IntermediateOutputPath", intermediate);
			properties.AddProperty ("DeviceSpecificIntermediateOutputPath", deviceIntermediate);
			properties.AddProperty ("DeviceSpecificOutputPath", Path.Combine (tmpdir, "bin") + Path.DirectorySeparatorChar);
			properties.AddProperty ("_AppBundlePath", appBundle);
			properties.AddProperty ("_AppBundleName", "App");
			var tasksAssembly = typeof (Microsoft.Build.Tasks.Hash).Assembly.Location;
			foreach (var task in new [] { "Hash", "MakeDir", "Message", "ReadLinesFromFile", "WriteLinesToFile" })
				root.AddUsingTask (task, tasksAssembly, "");
			root.AddImport (Path.Combine (Configuration.RootPath, "msbuild", "Xamarin.Shared", "Xamarin.Shared.targets"));
			root.AddTarget ("_GenerateBundleName");
			root.AddTarget ("ResolveReferences");
			root.AddItem ("ReferenceCopyLocalPaths", archive);

			var linkOutputDirectory = Path.Combine (intermediate, "nativelibraries");
			var linkOutput = Path.Combine (linkOutputDirectory, "App");
			var embedStamp = Path.Combine (tmpdir, "bin", "embed-ondemandresources.stamp");
			void Build (string message)
			{
				var project = new Project (root, null, null, Engine.ProjectCollection);
				var logger = new ErrorLogger ();
				Assert.That (project.Build ("ResolveReferences", [logger]), Is.True, $"{message}: {string.Join ("\n", logger.Errors)}");
				Engine.ProjectCollection.UnloadAllProjects ();
			}
			void CreateBuildOutput ()
			{
				Directory.CreateDirectory (appBundle);
				File.WriteAllText (Path.Combine (appBundle, "App"), "executable");
				Directory.CreateDirectory (linkOutputDirectory);
				File.WriteAllText (linkOutput, "executable");
				File.WriteAllText (embedStamp, "embedded resources");
			}

			CreateBuildOutput ();
			Build ("First build");
			Assert.That (appBundle, Does.Exist, "First build keeps the app bundle");

			Build ("Unchanged build");
			Assert.That (appBundle, Does.Exist, "Unchanged build keeps the app bundle");
			Assert.That (linkOutput, Does.Exist, "Unchanged build keeps the native link output");
			Assert.That (embedStamp, Does.Exist, "Unchanged build keeps the ODR stamp");

			var lastWriteTime = File.GetLastWriteTimeUtc (archive);
			File.AppendAllText (archive, "changed");
			File.SetLastWriteTimeUtc (archive, lastWriteTime);
			Build ("Changed archive");
			Assert.That (appBundle, Does.Not.Exist, "A changed archive throws away the app bundle");
			Assert.That (linkOutput, Does.Not.Exist, "A changed archive throws away the native link output");
			Assert.That (embedStamp, Does.Not.Exist, "A changed archive invalidates ODR embedding");

			CreateBuildOutput ();
			Build ("Unchanged build after a full rebuild");
			Assert.That (appBundle, Does.Exist, "The next unchanged build keeps the app bundle");
		}

		[TestCase ("_CompressedAppleFrameworks", "Library.framework.zip")]
		[TestCase ("_CompressedAppleBindingResourcePackage", "Library.resources.zip")]
		public void ChangedPublishArchiveForcesNativeRelink (string itemName, string fileName)
		{
			var tmpdir = Cache.CreateTemporaryDirectory ();
			var archive = Path.Combine (tmpdir, fileName);
			var linkOutput = Path.Combine (tmpdir, "App");
			File.WriteAllText (archive, "archive");
			var lastWriteTime = File.GetLastWriteTimeUtc (archive);

			var root = CreateNativeLinkProject (tmpdir);
			root.AddItem (itemName, archive);
			var project = new Project (root, null, null, Engine.ProjectCollection);

			BuildNativeLink (project);
			File.WriteAllText (linkOutput, "executable");
			BuildNativeLink (project);
			Assert.That (linkOutput, Does.Exist, "Unchanged archive keeps the previous executable");

			File.AppendAllText (archive, "changed");
			File.SetLastWriteTimeUtc (archive, lastWriteTime);
			BuildNativeLink (project);
			Assert.That (linkOutput, Does.Not.Exist, "Changed archive forces a relink");
		}

		[Test]
		public void ChangedNativeReferenceArchiveIdentityForcesNativeRelink ()
		{
			var tmpdir = Cache.CreateTemporaryDirectory ();
			var linkOutput = Path.Combine (tmpdir, "App");
			var root = CreateNativeLinkProject (tmpdir);
			var reference = root.AddItem ("_FrameworkNativeReference", Path.Combine (tmpdir, "Foo.framework", "Foo"));
			var identity = reference.AddMetadata ("ArchiveIdentity", "1");
			root.AddItem ("_FrameworkNativeReference", Path.Combine (tmpdir, "Bar.framework", "Bar"));
			var project = new Project (root, null, null, Engine.ProjectCollection);

			BuildNativeLink (project);
			File.WriteAllText (linkOutput, "executable");
			BuildNativeLink (project);
			Assert.That (linkOutput, Does.Exist, "Unchanged archive keeps the previous executable");

			identity.Value = "2";
			project.ReevaluateIfNecessary ();
			BuildNativeLink (project);
			Assert.That (linkOutput, Does.Not.Exist, "Changed archive forces a relink");
		}

		ProjectRootElement CreateNativeLinkProject (string tmpdir)
		{
			var root = ProjectRootElement.Create (Engine.ProjectCollection);
			var properties = root.AddPropertyGroup ();
			properties.AddProperty ("_TaskAssemblyName", typeof (GetFileIdentities).Assembly.Location);
			properties.AddProperty ("IsMacEnabled", "true");
			properties.AddProperty ("DeviceSpecificOutputPath", tmpdir + Path.DirectorySeparatorChar);
			properties.AddProperty ("_IntermediateNativeLibraryDir", tmpdir + Path.DirectorySeparatorChar);
			properties.AddProperty ("_NativeExecutableName", "App");
			properties.AddProperty ("_MtouchSymbolsList", Path.Combine (tmpdir, "symbols.txt"));
			root.AddUsingTask ("Hash", typeof (Microsoft.Build.Tasks.Hash).Assembly.Location, "");
			root.AddImport (Path.Combine (Configuration.RootPath, "msbuild", "Xamarin.Shared", "Xamarin.Shared.targets"));
			root.AddImport (Path.Combine (Configuration.RootPath, "dotnet", "targets", "Xamarin.Shared.Sdk.targets"));
			return root;
		}

		static void BuildNativeLink (Project project)
		{
			var logger = new ErrorLogger ();
			Assert.That (project.CreateProjectInstance ().Build (["_ComputeLinkNativeExecutableInputs", "_ForceLinkNativeExecutable"], [logger]), Is.True, string.Join ("\n", logger.Errors));
		}
	}
}
