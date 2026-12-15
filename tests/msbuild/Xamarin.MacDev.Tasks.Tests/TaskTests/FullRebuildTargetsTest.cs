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
			var archive = Path.Combine (tmpdir, "package", "Binding.resources.zip");
			Directory.CreateDirectory (Path.GetDirectoryName (archive)!);
			File.WriteAllText (archive, "archive");

			var root = ProjectRootElement.Create (Engine.ProjectCollection);
			var properties = root.AddPropertyGroup ();
			properties.AddProperty ("_TaskAssemblyName", typeof (Ditto).Assembly.Location);
			properties.AddProperty ("_CanOutputAppBundle", "true");
			properties.AddProperty ("IsMacEnabled", "true");
			properties.AddProperty ("DeviceSpecificIntermediateOutputPath", intermediate);
			properties.AddProperty ("_AppBundlePath", appBundle);
			properties.AddProperty ("_AppBundleName", "App");
			var tasksAssembly = typeof (Microsoft.Build.Tasks.Hash).Assembly.Location;
			foreach (var task in new [] { "Hash", "MakeDir", "Message", "ReadLinesFromFile", "WriteLinesToFile" })
				root.AddUsingTask (task, tasksAssembly, "");
			root.AddImport (Path.Combine (Configuration.RootPath, "msbuild", "Xamarin.Shared", "Xamarin.Shared.targets"));
			root.AddTarget ("_GenerateBundleName");
			root.AddTarget ("ResolveReferences");
			root.AddItem ("ReferenceCopyLocalPaths", archive);

			var linkOutput = Path.Combine (intermediate, "nativelibraries", "App");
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
				Directory.CreateDirectory (Path.GetDirectoryName (linkOutput)!);
				File.WriteAllText (linkOutput, "executable");
			}

			CreateBuildOutput ();
			Build ("First build");
			Assert.That (appBundle, Does.Exist, "First build keeps the app bundle");

			Build ("Unchanged build");
			Assert.That (appBundle, Does.Exist, "Unchanged build keeps the app bundle");
			Assert.That (linkOutput, Does.Exist, "Unchanged build keeps the native link output");

			File.SetLastWriteTimeUtc (archive, File.GetLastWriteTimeUtc (archive).AddDays (-1));
			Build ("Changed archive");
			Assert.That (appBundle, Does.Not.Exist, "A changed archive throws away the app bundle");
			Assert.That (linkOutput, Does.Not.Exist, "A changed archive throws away the native link output");

			CreateBuildOutput ();
			Build ("Unchanged build after a full rebuild");
			Assert.That (appBundle, Does.Exist, "The next unchanged build keeps the app bundle");
		}
	}
}
