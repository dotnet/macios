// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.IO;
using System.Linq;

using Microsoft.Build.Utilities;

using NUnit.Framework;

using Xamarin.Tests;
using Xamarin.Utils;

namespace Xamarin.MacDev.Tasks {
	[TestFixture]
	public class ParallelNativeToolTaskTests : TestBase {
		const int MaxDegreeOfParallelism = 2;
		const int WorkItemCount = 8;

		static string CreateSlowTool (string directory, string events, string delay = "0.1", bool outputIsDirectory = false)
		{
			var tool = Path.Combine (directory, "custom native tool");
			var quotedEvents = "'" + events.Replace ("'", "'\\''") + "'";
			var outputSetup = $"""
				while [ "$#" -gt 0 ]; do
					if [ "$1" = "-o" ]; then
						output="$2"
						shift 2
					else
						shift
					fi
				done
				if [ "{(outputIsDirectory ? "true" : "false")}" = "true" ]; then
					mkdir -p "$output"
					printf 'output' > "$output/output"
				else
					mkdir -p "$(dirname "$output")"
					printf 'output' > "$output"
				fi
				""";
			File.WriteAllText (tool, $"""
				#!/bin/sh
				{outputSetup}
				printf 'start\n' >> {quotedEvents}
				/bin/sleep {delay}
				printf 'end\n' >> {quotedEvents}
				""");
			if (OperatingSystem.IsWindows ())
				return tool;
			File.SetUnixFileMode (tool, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
			return tool;
		}

		static string CreateBlockingTool (string directory, string events, string releaseFile, bool createOutput = false, bool outputIsDirectory = false)
		{
			var tool = Path.Combine (directory, "blocking native tool");
			var quotedEvents = "'" + events.Replace ("'", "'\\''") + "'";
			var quotedReleaseFile = "'" + releaseFile.Replace ("'", "'\\''") + "'";
			var outputSetup = createOutput ? $"""
				while [ "$#" -gt 0 ]; do
					if [ "$1" = "-o" ]; then
						output="$2"
						shift 2
					else
						shift
					fi
				done
				if [ "{(outputIsDirectory ? "true" : "false")}" = "true" ]; then
					mkdir -p "$output"
					printf 'partial' > "$output/partial"
				else
					mkdir -p "$(dirname "$output")"
					printf 'partial' > "$output"
				fi
				printf 'output:%s\n' "$output" >> {quotedEvents}
				""" : "";
			File.WriteAllText (tool, $"""
				#!/bin/sh
				{outputSetup}
				printf 'start\n' >> {quotedEvents}
				while [ ! -f {quotedReleaseFile} ]; do
					/bin/sleep 0.05
				done
				printf 'end\n' >> {quotedEvents}
				""");
			if (OperatingSystem.IsWindows ())
				return tool;
			File.SetUnixFileMode (tool, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
			return tool;
		}

		static string CreateSceneKitCopyTool (string directory, string events)
		{
			var tool = Path.Combine (directory, "copy SceneKit assets");
			var quotedEvents = "'" + events.Replace ("'", "'\\''") + "'";
			File.WriteAllText (tool, $"""
				#!/bin/sh
				source="$1"
				shift
				while [ "$#" -gt 0 ]; do
					if [ "$1" = "-o" ]; then
						output="$2"
						shift 2
					else
						shift
					fi
				done
				mkdir -p "$output"
				cp -R "$source"/. "$output"/
				printf 'start\n' >> {quotedEvents}
				printf 'end\n' >> {quotedEvents}
				""");
			if (OperatingSystem.IsWindows ())
				return tool;
			File.SetUnixFileMode (tool, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
			return tool;
		}

		static void AssertConcurrencyLimit (string events, bool allProcessesCompleted = true)
		{
			var active = 0;
			var peak = 0;
			foreach (var line in File.ReadAllLines (events)) {
				if (line == "start")
					peak = Math.Max (peak, ++active);
				else if (line == "end")
					active--;
			}
			if (allProcessesCompleted)
				Assert.That (active, Is.Zero, "all processes completed");
			Assert.That (peak, Is.LessThanOrEqualTo (MaxDegreeOfParallelism), "concurrent processes");
		}

		static void AssertCancellationStopsQueuedWork (Func<bool> execute, Action cancel, string events, string releaseFile)
		{
			var execution = System.Threading.Tasks.Task.Run (execute);
			var timeout = DateTime.UtcNow.AddSeconds (5);
			while (!execution.IsCompleted && DateTime.UtcNow < timeout) {
				if (File.Exists (events) && File.ReadAllLines (events).Count (line => line == "start") >= MaxDegreeOfParallelism)
					break;
				System.Threading.Thread.Sleep (10);
			}

			cancel ();
			bool stoppedBeforeRelease;
			try {
				stoppedBeforeRelease = execution.Wait (TimeSpan.FromSeconds (2));
			} finally {
				File.WriteAllText (releaseFile, "");
			}
			Assert.That (stoppedBeforeRelease, Is.True, "active tools stopped before release");
			Assert.That (execution.Wait (TimeSpan.FromSeconds (5)), Is.True, "task completed");
			Assert.That (execution.Result, Is.False, "cancelled task result");
			var lines = File.ReadAllLines (events);
			Assert.That (lines.Count (line => line == "start"), Is.EqualTo (MaxDegreeOfParallelism), "no queued processes started");
			Assert.That (lines.Count (line => line == "end"), Is.Zero, "active tools were killed");
			AssertConcurrencyLimit (events, allProcessesCompleted: false);
		}

		[Test]
		[NonParallelizable]
		public void CompileNativeCodeLimitsConcurrentProcesses ()
		{
			if (OperatingSystem.IsWindows ()) {
				Assert.Ignore ("This test requires a Unix shell.");
				return;
			}

			var directory = Cache.CreateTemporaryDirectory ();
			var events = Path.Combine (directory, "events");
			var task = CreateTask<CompileNativeCode> ();
			task.ClangPath = CreateSlowTool (directory, events);
			task.MaxDegreeOfParallelism = MaxDegreeOfParallelism.ToString ();
			task.MinimumOSVersion = "15.0";
			task.SdkIsSimulator = true;
			task.SdkRoot = directory;
			task.TargetFrameworkMoniker = TargetFramework.GetTargetFramework (ApplePlatform.iOS).ToString ();
			task.CompileInfo = Enumerable.Range (0, WorkItemCount).Select (i => {
				var source = Path.Combine (directory, $"source{i}.mm");
				File.WriteAllText (source, "");
				var item = new TaskItem (source);
				item.SetMetadata ("Arch", "arm64");
				return (Microsoft.Build.Framework.ITaskItem) item;
			}).ToArray ();

			ExecuteTask (task);

			Assert.That (File.ReadAllLines (events).Count (line => line == "start"), Is.EqualTo (WorkItemCount), "process count");
			AssertConcurrencyLimit (events);
			Assert.That (task.CompiledOutputFiles, Has.Length.EqualTo (WorkItemCount), "compiled output count");
			Assert.That (task.CompiledOutputFiles.All (file => File.Exists (file.ItemSpec)), Is.True, "compiler outputs were published");
		}

		[Test]
		[NonParallelizable]
		public void CompileSceneKitAssetsLimitsConcurrentProcesses ()
		{
			if (OperatingSystem.IsWindows ()) {
				Assert.Ignore ("This test requires a Unix shell.");
				return;
			}

			var directory = Cache.CreateTemporaryDirectory ();
			var events = Path.Combine (directory, "events");
			var task = CreateTask<CompileSceneKitAssets> ();
			task.CopySceneKitAssetsPath = CreateSlowTool (directory, events, outputIsDirectory: true);
			task.MaxDegreeOfParallelism = MaxDegreeOfParallelism.ToString ();
			task.AppBundleName = "Test.app";
			task.IntermediateOutputPath = Path.Combine (directory, "obj");
			task.ProjectDir = directory;
			task.ResourcePrefix = "";
			task.SdkPlatform = "iPhoneSimulator";
			task.SdkRoot = directory;
			task.SdkVersion = "18.0";
			task.TargetFrameworkMoniker = TargetFramework.DotNet_iOS_String;
			task.SceneKitAssets = Enumerable.Range (0, WorkItemCount).Select (i => {
				var scnassets = Path.Combine (directory, $"scene{i}.scnassets");
				Directory.CreateDirectory (scnassets);
				var scene = Path.Combine (scnassets, "scene.scn");
				File.WriteAllText (scene, "");
				var item = new TaskItem (scene);
				item.SetMetadata ("LogicalName", $"scene{i}.scnassets/scene.scn");
				return (Microsoft.Build.Framework.ITaskItem) item;
			}).ToArray ();

			ExecuteTask (task);

			Assert.That (File.ReadAllLines (events).Count (line => line == "start"), Is.EqualTo (WorkItemCount), "process count");
			AssertConcurrencyLimit (events);
			Assert.That (task.BundleResources, Has.Length.EqualTo (WorkItemCount), "bundle resource count");
		}

		[TestCase ("0")]
		[TestCase ("-2")]
		[NonParallelizable]
		public void CompileNativeCodeFallsBackForInvalidParallelism (string maxDegreeOfParallelism)
		{
			if (OperatingSystem.IsWindows ()) {
				Assert.Ignore ("This test requires a Unix shell.");
				return;
			}

			var directory = Cache.CreateTemporaryDirectory ();
			var events = Path.Combine (directory, "events");
			var source = Path.Combine (directory, "source.mm");
			File.WriteAllText (source, "");
			var item = new TaskItem (source);
			item.SetMetadata ("Arch", "arm64");
			var task = CreateTask<CompileNativeCode> ();
			task.ClangPath = CreateSlowTool (directory, events);
			task.CompileInfo = [item];
			task.MaxDegreeOfParallelism = maxDegreeOfParallelism;
			task.MinimumOSVersion = "15.0";
			task.SdkIsSimulator = true;
			task.SdkRoot = directory;
			task.TargetFrameworkMoniker = TargetFramework.GetTargetFramework (ApplePlatform.iOS).ToString ();

			ExecuteTask (task);

			Assert.That (Engine.Logger.WarningsEvents, Has.Count.EqualTo (1), "invalid setting warning");
			Assert.That (Engine.Logger.WarningsEvents [0].Message, Does.Contain ("must be -1 or a positive integer"), "warning explains valid values");
			Assert.That (Engine.Logger.WarningsEvents [0].Message, Does.Contain ("ClangMaxDegreeOfParallelism"), "warning names the project property");
		}

		[Test]
		[NonParallelizable]
		public void CompileNativeCodeCancellationStopsQueuedProcesses ()
		{
			if (OperatingSystem.IsWindows ()) {
				Assert.Ignore ("This test requires a Unix shell.");
				return;
			}

			var directory = Cache.CreateTemporaryDirectory ();
			var events = Path.Combine (directory, "events");
			var releaseFile = Path.Combine (directory, "release");
			var task = CreateTask<CompileNativeCode> ();
			task.ClangPath = CreateBlockingTool (directory, events, releaseFile, createOutput: true);
			task.MaxDegreeOfParallelism = MaxDegreeOfParallelism.ToString ();
			task.MinimumOSVersion = "15.0";
			task.SdkIsSimulator = true;
			task.SdkRoot = directory;
			task.TargetFrameworkMoniker = TargetFramework.GetTargetFramework (ApplePlatform.iOS).ToString ();
			task.CompileInfo = Enumerable.Range (0, WorkItemCount).Select (i => {
				var source = Path.Combine (directory, $"source{i}.mm");
				File.WriteAllText (source, "");
				var item = new TaskItem (source);
				item.SetMetadata ("Arch", "arm64");
				return (Microsoft.Build.Framework.ITaskItem) item;
			}).ToArray ();

			AssertCancellationStopsQueuedWork (task.Execute, task.Cancel, events, releaseFile);
			Assert.That (Engine.Logger.ErrorEvents, Is.Empty, "cancellation does not log tool errors");
			var partiallyWrittenOutputs = File.ReadAllLines (events)
				.Where (line => line.StartsWith ("output:", StringComparison.Ordinal))
				.Select (line => line.Substring ("output:".Length));
			Assert.That (partiallyWrittenOutputs, Is.Not.Empty, "fake compiler created partial outputs");
			Assert.That (partiallyWrittenOutputs.Any (File.Exists), Is.False, "cancelled compiler outputs are removed");
		}

		[Test]
		[NonParallelizable]
		public void CompileSceneKitAssetsCancellationStopsQueuedProcesses ()
		{
			if (OperatingSystem.IsWindows ()) {
				Assert.Ignore ("This test requires a Unix shell.");
				return;
			}

			var directory = Cache.CreateTemporaryDirectory ();
			var events = Path.Combine (directory, "events");
			var releaseFile = Path.Combine (directory, "release");
			var task = CreateTask<CompileSceneKitAssets> ();
			task.CopySceneKitAssetsPath = CreateBlockingTool (directory, events, releaseFile, createOutput: true, outputIsDirectory: true);
			task.MaxDegreeOfParallelism = MaxDegreeOfParallelism.ToString ();
			task.AppBundleName = "Test.app";
			task.IntermediateOutputPath = Path.Combine (directory, "obj");
			task.ProjectDir = directory;
			task.ResourcePrefix = "";
			task.SdkPlatform = "iPhoneSimulator";
			task.SdkRoot = directory;
			task.SdkVersion = "18.0";
			task.TargetFrameworkMoniker = TargetFramework.DotNet_iOS_String;
			task.SceneKitAssets = Enumerable.Range (0, WorkItemCount).Select (i => {
				var scnassets = Path.Combine (directory, $"scene{i}.scnassets");
				Directory.CreateDirectory (scnassets);
				var scene = Path.Combine (scnassets, "scene.scn");
				File.WriteAllText (scene, "");
				var item = new TaskItem (scene);
				item.SetMetadata ("LogicalName", $"scene{i}.scnassets/scene.scn");
				return (Microsoft.Build.Framework.ITaskItem) item;
			}).ToArray ();

			AssertCancellationStopsQueuedWork (task.Execute, task.Cancel, events, releaseFile);
			Assert.That (Engine.Logger.ErrorEvents, Is.Empty, "cancellation does not log tool errors");
			var partiallyWrittenOutputs = File.ReadAllLines (events)
				.Where (line => line.StartsWith ("output:", StringComparison.Ordinal))
				.Select (line => line.Substring ("output:".Length));
			Assert.That (partiallyWrittenOutputs, Is.Not.Empty, "fake tool created partial outputs");
			Assert.That (partiallyWrittenOutputs.Any (Directory.Exists), Is.False, "cancelled SceneKit outputs are removed");
		}

		[Test]
		[NonParallelizable]
		public void CompileSceneKitAssetsRejectsLogicalNameOutsideIntermediateOutput ()
		{
			if (OperatingSystem.IsWindows ()) {
				Assert.Ignore ("This test requires local task execution.");
				return;
			}

			var directory = Cache.CreateTemporaryDirectory ();
			var events = Path.Combine (directory, "events");
			var task = CreateTask<CompileSceneKitAssets> ();
			task.CopySceneKitAssetsPath = CreateSlowTool (directory, events, outputIsDirectory: true);
			task.AppBundleName = "Test.app";
			task.IntermediateOutputPath = Path.Combine (directory, "obj");
			task.ProjectDir = directory;
			task.ResourcePrefix = "";
			task.SdkPlatform = "iPhoneSimulator";
			task.SdkRoot = directory;
			task.SdkVersion = "18.0";
			task.TargetFrameworkMoniker = TargetFramework.DotNet_iOS_String;
			var scnassets = Path.Combine (directory, "scene.scnassets");
			Directory.CreateDirectory (scnassets);
			var scene = Path.Combine (scnassets, "scene.scn");
			File.WriteAllText (scene, "");
			var item = new TaskItem (scene);
			item.SetMetadata ("LogicalName", "../../../../outside.scnassets/scene.scn");
			var secondScnassets = Path.Combine (directory, "second.scnassets");
			Directory.CreateDirectory (secondScnassets);
			var secondScene = Path.Combine (secondScnassets, "scene.scn");
			File.WriteAllText (secondScene, "");
			var secondItem = new TaskItem (secondScene);
			secondItem.SetMetadata ("LogicalName", "safe.scnassets/../../../../outside.scn");
			task.SceneKitAssets = [item, secondItem];

			Assert.That (task.Execute (), Is.False, "invalid logical name result");
			Assert.That (Engine.Logger.ErrorEvents, Has.Count.EqualTo (2), "both catalog and resource paths are validated");
			Assert.That (Engine.Logger.ErrorEvents.All (error => error.Message?.Contains ("outside the intermediate output directory", StringComparison.Ordinal) == true), Is.True, "errors explain invalid output paths");
			Assert.That (File.Exists (events), Is.False, "invalid output was rejected before launching the tool");
		}

		[Test]
		[NonParallelizable]
		public void CompileSceneKitAssetsPreservesOtherCatalogsWhenRebuildingOne ()
		{
			if (OperatingSystem.IsWindows ()) {
				Assert.Ignore ("This test requires a Unix shell.");
				return;
			}

			var directory = Cache.CreateTemporaryDirectory ();
			var events = Path.Combine (directory, "events");
			var task = CreateTask<CompileSceneKitAssets> ();
			task.CopySceneKitAssetsPath = CreateSceneKitCopyTool (directory, events);
			task.AppBundleName = "Test.app";
			task.IntermediateOutputPath = Path.Combine (directory, "obj");
			task.ProjectDir = directory;
			task.ResourcePrefix = "";
			task.SdkPlatform = "iPhoneSimulator";
			task.SdkRoot = directory;
			task.SdkVersion = "18.0";
			task.TargetFrameworkMoniker = TargetFramework.DotNet_iOS_String;

			TaskItem CreateAsset (string catalogName, string fileName)
			{
				var catalog = Path.Combine (directory, catalogName + ".scnassets");
				Directory.CreateDirectory (catalog);
				var source = Path.Combine (catalog, fileName);
				File.WriteAllText (source, catalogName);
				var item = new TaskItem (source);
				item.SetMetadata ("LogicalName", $"shared.scnassets/{fileName}");
				return item;
			}

			var firstSource = Path.Combine (directory, "first.scnassets", "first.scn");
			task.SceneKitAssets = [CreateAsset ("first", "first.scn"), CreateAsset ("second", "second.scn")];
			Assert.That (task.Execute (), Is.True, "initial build");

			var output = Path.Combine (task.IntermediateOutputPath, "copySceneKitAssets", task.AppBundleName, "shared.scnassets");
			Assert.That (File.Exists (Path.Combine (output, "first.scn")), Is.True, "first catalog output");
			Assert.That (File.Exists (Path.Combine (output, "second.scn")), Is.True, "second catalog output");

			File.SetLastWriteTimeUtc (firstSource, DateTime.UtcNow.AddMinutes (2));
			var incrementalTask = CreateTask<CompileSceneKitAssets> ();
			incrementalTask.CopySceneKitAssetsPath = CreateSceneKitCopyTool (directory, events);
			incrementalTask.AppBundleName = task.AppBundleName;
			incrementalTask.IntermediateOutputPath = task.IntermediateOutputPath;
			incrementalTask.ProjectDir = task.ProjectDir;
			incrementalTask.ResourcePrefix = task.ResourcePrefix;
			incrementalTask.SdkPlatform = task.SdkPlatform;
			incrementalTask.SdkRoot = task.SdkRoot;
			incrementalTask.SdkVersion = task.SdkVersion;
			incrementalTask.TargetFrameworkMoniker = task.TargetFrameworkMoniker;
			incrementalTask.SceneKitAssets = [CreateExistingAsset (firstSource, "shared.scnassets/first.scn"), CreateExistingAsset (Path.Combine (directory, "second.scnassets", "second.scn"), "shared.scnassets/second.scn")];

			Assert.That (incrementalTask.Execute (), Is.True, "incremental rebuild");
			Assert.That (File.ReadAllLines (events).Count (line => line == "start"), Is.EqualTo (3), "only one catalog rebuilt");
			Assert.That (File.Exists (Path.Combine (output, "first.scn")), Is.True, "rebuilt catalog output");
			Assert.That (File.Exists (Path.Combine (output, "second.scn")), Is.True, "other catalog output preserved");

			TaskItem CreateExistingAsset (string source, string logicalName)
			{
				var item = new TaskItem (source);
				item.SetMetadata ("LogicalName", logicalName);
				return item;
			}
		}

		[Test]
		[NonParallelizable]
		public void CompileNativeCodeRespectsCancellationBeforeExecute ()
		{
			if (OperatingSystem.IsWindows ()) {
				Assert.Ignore ("This test requires local task execution.");
				return;
			}

			var task = CreateTask<CompileNativeCode> ();
			task.Cancel ();
			Assert.That (task.Execute (), Is.False, "cancelled task result");
		}

		[Test]
		[NonParallelizable]
		public void CompileSceneKitAssetsRespectsCancellationBeforeExecute ()
		{
			if (OperatingSystem.IsWindows ()) {
				Assert.Ignore ("This test requires local task execution.");
				return;
			}

			var task = CreateTask<CompileSceneKitAssets> ();
			task.Cancel ();
			Assert.That (task.Execute (), Is.False, "cancelled task result");
		}
	}
}
