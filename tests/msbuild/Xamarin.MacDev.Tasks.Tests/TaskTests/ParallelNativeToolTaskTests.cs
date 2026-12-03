// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.Globalization;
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

		sealed class CancelAfterDirectorySymlinkPublication : CompileSceneKitAssets {
			public string OutputSymlinkToCancelAfter { get; set; } = "";
			public bool PublishedSymlink { get; private set; }

			protected override void PublishAsset (string source, string outputFile, bool isSymlink, bool isDirectory)
			{
				base.PublishAsset (source, outputFile, isSymlink, isDirectory);
				if (isSymlink && isDirectory && string.Equals (outputFile, OutputSymlinkToCancelAfter, StringComparison.OrdinalIgnoreCase)) {
					PublishedSymlink = true;
					Cancel ();
				}
			}
		}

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

		static string CreateBlockingTool (string directory, string events, string releaseFile, bool createOutput = false, bool outputIsDirectory = false, string outputName = "partial")
		{
			var tool = Path.Combine (directory, "blocking native tool");
			var quotedEvents = "'" + events.Replace ("'", "'\\''") + "'";
			var quotedReleaseFile = "'" + releaseFile.Replace ("'", "'\\''") + "'";
			var quotedOutputName = "'" + outputName.Replace ("'", "'\\''") + "'";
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
					printf 'partial' > "$output"/{quotedOutputName}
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
				targetBuildDir=""
				while [ "$#" -gt 0 ]; do
					if [ "$1" = "-o" ]; then
						output="$2"
						shift 2
					elif [ "$(printf '%s\n' "$1" | cut -d= -f1)" = "--target-build-dir" ]; then
						targetBuildDir="$(printf '%s\n' "$1" | cut -d= -f2-)"
						shift
					else
						shift
					fi
				done
				case "$output" in
					"$targetBuildDir"/*) printf 'mirrored\n' >> {quotedEvents} ;;
					*) printf 'not-mirrored\n' >> {quotedEvents} ;;
				esac
				mkdir -p "$output"
				cp -R "$source"/. "$output"/
				find "$output" -name .DS_Store -type f -delete
				printf 'start\n' >> {quotedEvents}
				printf 'end\n' >> {quotedEvents}
				""");
			if (OperatingSystem.IsWindows ())
				return tool;
			File.SetUnixFileMode (tool, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
			return tool;
		}

		static void AssertConcurrencyLimit (string events, int expectedLimit, bool allProcessesCompleted = true)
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
			Assert.That (peak, Is.EqualTo (expectedLimit), "configured parallelism is used");
		}

		static void AssertConfiguredConcurrency (Func<bool> execute, string events, string releaseFile, int expectedLimit)
		{
			var execution = System.Threading.Tasks.Task.Run (execute);
			var timeout = DateTime.UtcNow.AddSeconds (5);
			while (!execution.IsCompleted && DateTime.UtcNow < timeout) {
				if (File.Exists (events) && File.ReadAllLines (events).Count (line => line == "start") >= expectedLimit)
					break;
				System.Threading.Thread.Sleep (10);
			}

			var startedBeforeRelease = File.Exists (events) ? File.ReadAllLines (events).Count (line => line == "start") : 0;
			if (startedBeforeRelease >= expectedLimit)
				System.Threading.Thread.Sleep (100);
			File.WriteAllText (releaseFile, "");

			Assert.That (execution.Wait (TimeSpan.FromSeconds (10)), Is.True, "task completed");
			Assert.That (execution.Result, Is.True, "task result");
			Assert.That (startedBeforeRelease, Is.GreaterThanOrEqualTo (expectedLimit), "configured workers reached the barrier before release");
			AssertConcurrencyLimit (events, expectedLimit);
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

			var startedBeforeCancel = File.Exists (events) ? File.ReadAllLines (events).Count (line => line == "start") : 0;
			cancel ();
			var stoppedBeforeRelease = execution.Wait (TimeSpan.FromSeconds (5));
			if (!stoppedBeforeRelease)
				File.WriteAllText (releaseFile, "");
			Assert.That (execution.Wait (TimeSpan.FromSeconds (10)), Is.True, "task completed");
			Assert.That (stoppedBeforeRelease, Is.True, "active tools stopped before release");
			Assert.That (execution.Result, Is.False, "cancelled task result");
			Assert.That (startedBeforeCancel, Is.EqualTo (MaxDegreeOfParallelism), "active workers reached the cancellation barrier");
			var lines = File.ReadAllLines (events);
			Assert.That (lines.Count (line => line == "start"), Is.EqualTo (MaxDegreeOfParallelism), "no queued processes started");
			if (stoppedBeforeRelease)
				Assert.That (lines.Count (line => line == "end"), Is.Zero, "active tools were killed");
			AssertConcurrencyLimit (events, MaxDegreeOfParallelism, allProcessesCompleted: false);
		}

		[TestCase (1)]
		[TestCase (2)]
		[NonParallelizable]
		public void CompileNativeCodeLimitsConcurrentProcesses (int maxDegreeOfParallelism)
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
			task.MaxDegreeOfParallelism = maxDegreeOfParallelism.ToString ();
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

			AssertConfiguredConcurrency (task.Execute, events, releaseFile, maxDegreeOfParallelism);

			Assert.That (File.ReadAllLines (events).Count (line => line == "start"), Is.EqualTo (WorkItemCount), "process count");
			Assert.That (task.CompiledOutputFiles, Has.Length.EqualTo (WorkItemCount), "compiled output count");
			Assert.That (task.CompiledOutputFiles.All (file => File.Exists (file.ItemSpec)), Is.True, "compiler outputs were published");
		}

		[TestCase (1)]
		[TestCase (2)]
		[NonParallelizable]
		public void CompileSceneKitAssetsLimitsConcurrentProcesses (int maxDegreeOfParallelism)
		{
			if (OperatingSystem.IsWindows ()) {
				Assert.Ignore ("This test requires a Unix shell.");
				return;
			}

			var directory = Cache.CreateTemporaryDirectory ();
			var events = Path.Combine (directory, "events");
			var releaseFile = Path.Combine (directory, "release");
			var task = CreateTask<CompileSceneKitAssets> ();
			task.CopySceneKitAssetsPath = CreateBlockingTool (directory, events, releaseFile, createOutput: true, outputIsDirectory: true, outputName: "scene.scn");
			task.MaxDegreeOfParallelism = maxDegreeOfParallelism.ToString ();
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

			AssertConfiguredConcurrency (task.Execute, events, releaseFile, maxDegreeOfParallelism);

			Assert.That (File.ReadAllLines (events).Count (line => line == "start"), Is.EqualTo (WorkItemCount), "process count");
			Assert.That (task.BundleResources, Has.Length.EqualTo (WorkItemCount), "bundle resource count");
			Assert.That (task.BundleResources.All (file => File.Exists (file.ItemSpec)), Is.True, "all expected resources were published");
		}

		[Test]
		[NonParallelizable]
		public void CompileSceneKitAssetsRejectsMissingExpectedOutput ()
		{
			if (OperatingSystem.IsWindows ()) {
				Assert.Ignore ("This test requires a Unix shell.");
				return;
			}

			var directory = Cache.CreateTemporaryDirectory ();
			var events = Path.Combine (directory, "events");
			var scnassets = Path.Combine (directory, "scene.scnassets");
			Directory.CreateDirectory (scnassets);
			var scene = Path.Combine (scnassets, "scene.scn");
			File.WriteAllText (scene, "");
			var item = new TaskItem (scene);
			item.SetMetadata ("LogicalName", "scene.scnassets/scene.scn");
			var task = CreateTask<CompileSceneKitAssets> ();
			task.CopySceneKitAssetsPath = CreateSlowTool (directory, events, outputIsDirectory: true);
			task.AppBundleName = "Test.app";
			task.IntermediateOutputPath = Path.Combine (directory, "obj");
			task.ProjectDir = directory;
			task.ResourcePrefix = "";
			task.SceneKitAssets = [item];
			task.SdkPlatform = "iPhoneSimulator";
			task.SdkRoot = directory;
			task.SdkVersion = "18.0";
			task.TargetFrameworkMoniker = TargetFramework.DotNet_iOS_String;

			Assert.That (task.Execute (), Is.False, "missing expected output result");
			Assert.That (Engine.Logger.ErrorEvents, Has.Count.EqualTo (1), "missing expected output error");
			Assert.That (Engine.Logger.ErrorEvents [0].Message, Does.Contain ("did not produce the expected output"), "error explains missing tool output");
		}

		[TestCase (false)]
		[TestCase (true)]
		[NonParallelizable]
		public void CompileSceneKitAssetsAllowsOmittedMetadataFiles (bool emitMetadata)
		{
			if (OperatingSystem.IsWindows ()) {
				Assert.Ignore ("This test requires a Unix shell.");
				return;
			}

			var directory = Cache.CreateTemporaryDirectory ();
			var events = Path.Combine (directory, "events");
			var releaseFile = Path.Combine (directory, "release");
			File.WriteAllText (releaseFile, "");
			var scnassets = Path.Combine (directory, "scene.scnassets");
			Directory.CreateDirectory (scnassets);
			var scene = Path.Combine (scnassets, "scene.scn");
			var settings = Path.Combine (scnassets, "Settings.json");
			var hidden = Path.Combine (scnassets, ".hidden");
			File.WriteAllText (scene, "");
			File.WriteAllText (settings, "{}");
			File.WriteAllText (hidden, "");

			TaskItem CreateAsset (string path)
			{
				var item = new TaskItem (path);
				item.SetMetadata ("LogicalName", $"scene.scnassets/{Path.GetFileName (path)}");
				return item;
			}

			var task = CreateTask<CompileSceneKitAssets> ();
			task.CopySceneKitAssetsPath = emitMetadata ? CreateSceneKitCopyTool (directory, events) : CreateBlockingTool (directory, events, releaseFile, createOutput: true, outputIsDirectory: true, outputName: "scene.scn");
			task.AppBundleName = "Test.app";
			task.IntermediateOutputPath = Path.Combine (directory, "obj");
			task.ProjectDir = directory;
			task.ResourcePrefix = "";
			task.SceneKitAssets = [CreateAsset (scene), CreateAsset (settings), CreateAsset (hidden)];
			task.SdkPlatform = "iPhoneSimulator";
			task.SdkRoot = directory;
			task.SdkVersion = "18.0";
			task.TargetFrameworkMoniker = TargetFramework.DotNet_iOS_String;

			Assert.That (task.Execute (), Is.True, "metadata files omitted by the tool are not required outputs: " + string.Join ("\n", Engine.Logger.ErrorEvents.Select (error => error.Message)));
			var output = Path.Combine (task.IntermediateOutputPath, "copySceneKitAssets", task.AppBundleName, "scene.scnassets");
			Assert.That (File.Exists (Path.Combine (output, "scene.scn")), Is.True, "expected scene output");
			Assert.That (File.Exists (Path.Combine (output, "Settings.json")), Is.EqualTo (emitMetadata), "settings metadata");
			Assert.That (File.Exists (Path.Combine (output, ".hidden")), Is.EqualTo (emitMetadata), "hidden metadata");
			var expectedResources = emitMetadata ? new [] { "scene.scn", "Settings.json", ".hidden" } : new [] { "scene.scn" };
			Assert.That (task.BundleResources.Select (resource => Path.GetFileName (resource.ItemSpec)), Is.EquivalentTo (expectedResources), "only emitted assets are returned for bundle copying");

			if (emitMetadata) {
				task.CopySceneKitAssetsPath = CreateBlockingTool (directory, events, releaseFile, createOutput: true, outputIsDirectory: true, outputName: "scene.scn");
				File.SetLastWriteTimeUtc (scene, DateTime.UtcNow.AddMinutes (2));
				Assert.That (task.Execute (), Is.True, "incremental build without metadata");
				Assert.That (task.BundleResources.Select (resource => Path.GetFileName (resource.ItemSpec)), Is.EquivalentTo (new [] { "scene.scn" }), "previously emitted metadata is omitted");
				Assert.That (File.Exists (Path.Combine (output, "Settings.json")), Is.False, "stale settings removed");
				Assert.That (File.Exists (Path.Combine (output, ".hidden")), Is.False, "stale hidden metadata removed");
			}
		}

		[Test]
		[NonParallelizable]
		public void CompileSceneKitAssetsDoesNotDeleteOmittedMetadataThroughOldSymlink ()
		{
			if (OperatingSystem.IsWindows ()) {
				Assert.Ignore ("This test requires a Unix shell.");
				return;
			}

			var directory = Cache.CreateTemporaryDirectory ();
			var catalog = Path.Combine (directory, "scene.scnassets");
			var external = Path.Combine (directory, "external");
			Directory.CreateDirectory (catalog);
			Directory.CreateDirectory (external);
			var scene = Path.Combine (catalog, "scene.scn");
			var metadata = Path.Combine (external, ".hidden");
			File.WriteAllText (scene, "scene");
			File.WriteAllText (metadata, "external metadata");
			Directory.CreateSymbolicLink (Path.Combine (catalog, "link"), external);

			var task = CreateTask<CompileSceneKitAssets> ();
			task.CopySceneKitAssetsPath = CreateSceneKitCopyTool (directory, Path.Combine (directory, "events"));
			task.AppBundleName = "Test.app";
			task.IntermediateOutputPath = Path.Combine (directory, "obj");
			task.ProjectDir = directory;
			task.ResourcePrefix = "";
			task.SdkPlatform = "iPhoneSimulator";
			task.SdkRoot = directory;
			task.SdkVersion = "18.0";
			task.TargetFrameworkMoniker = TargetFramework.DotNet_iOS_String;
			var sceneItem = new TaskItem (scene);
			sceneItem.SetMetadata ("LogicalName", "shared.scnassets/scene.scn");
			var metadataItem = new TaskItem (Path.Combine (catalog, "link", ".hidden"));
			metadataItem.SetMetadata ("LogicalName", "shared.scnassets/link/.hidden");
			task.SceneKitAssets = [sceneItem, metadataItem];

			Assert.That (task.Execute (), Is.True, "initial build");
			Assert.That (task.BundleResources, Has.Length.EqualTo (2), "metadata is initially emitted");

			var releaseFile = Path.Combine (directory, "release");
			File.WriteAllText (releaseFile, "");
			task.CopySceneKitAssetsPath = CreateBlockingTool (directory, Path.Combine (directory, "events"), releaseFile, createOutput: true, outputIsDirectory: true, outputName: "scene.scn");
			File.SetLastWriteTimeUtc (scene, DateTime.UtcNow.AddMinutes (2));
			Assert.That (task.Execute (), Is.True, "incremental build without metadata");
			Assert.That (task.BundleResources.Select (resource => Path.GetFileName (resource.ItemSpec)), Is.EquivalentTo (new [] { "scene.scn" }), "omitted metadata is excluded");
			Assert.That (File.ReadAllText (metadata), Is.EqualTo ("external metadata"), "old symlink target is not modified");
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
		public void CompileNativeCodeParsesUnlimitedParallelismWithInvariantCulture ()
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
			task.MaxDegreeOfParallelism = "-1";
			task.MinimumOSVersion = "15.0";
			task.SdkIsSimulator = true;
			task.SdkRoot = directory;
			task.TargetFrameworkMoniker = TargetFramework.GetTargetFramework (ApplePlatform.iOS).ToString ();

			var originalCulture = CultureInfo.CurrentCulture;
			try {
				var culture = (CultureInfo) originalCulture.Clone ();
				culture.NumberFormat = (NumberFormatInfo) culture.NumberFormat.Clone ();
				culture.NumberFormat.NegativeSign = "−";
				CultureInfo.CurrentCulture = culture;
				ExecuteTask (task);
			} finally {
				CultureInfo.CurrentCulture = originalCulture;
			}

			Assert.That (Engine.Logger.WarningsEvents, Is.Empty, "invariant -1 is accepted regardless of current culture");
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
			Assert.That (task.CompiledOutputFiles.All (file => !File.Exists (file.ItemSpec)), Is.True, "cancelled outputs were not published");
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
			Assert.That (task.BundleResources.All (resource => !File.Exists (resource.ItemSpec)), Is.True, "cancelled catalog files were not published");
		}

		[TestCase ("../../../../outside.scnassets/scene.scn")]
		[TestCase ("safe.scnassets/../../../../../../../../../../../../../../..")]
		[NonParallelizable]
		public void CompileSceneKitAssetsRejectsLogicalNameOutsideIntermediateOutput (string logicalName)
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
			item.SetMetadata ("LogicalName", logicalName);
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
		public void CompileSceneKitAssetsRejectsAppBundleNameOutsideIntermediateOutput ()
		{
			var task = CreateTask<CompileSceneKitAssets> ();
			task.AppBundleName = "../outside.app";
			task.IntermediateOutputPath = Path.Combine (Cache.CreateTemporaryDirectory (), "obj");

			Assert.That (task.Execute (), Is.False, "invalid bundle path result");
			Assert.That (Engine.Logger.ErrorEvents, Has.Count.EqualTo (1), "bundle path error");
			Assert.That (Engine.Logger.ErrorEvents [0].Message, Does.Contain ("outside the intermediate output directory"), "error explains invalid output path");
		}

		[TestCase (false)]
		[TestCase (true)]
		[NonParallelizable]
		public void CompileSceneKitAssetsRebuildsCatalogsSharingOutputDirectoryTogether (bool alternateSourceCasing)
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
			var linkedResource = Path.Combine (directory, "linked-resource.png");
			File.WriteAllText (linkedResource, "linked resource");
			var linkedDirectory = Path.Combine (directory, "linked-assets");
			Directory.CreateDirectory (linkedDirectory);
			File.WriteAllText (Path.Combine (linkedDirectory, "asset.png"), "linked directory asset");

			TaskItem CreateAsset (string catalogName, string fileName)
			{
				var catalog = Path.Combine (directory, catalogName + ".scnassets");
				Directory.CreateDirectory (catalog);
				File.WriteAllText (Path.Combine (catalog, ".DS_Store"), "");
				File.CreateSymbolicLink (Path.Combine (catalog, $"{catalogName}-linked.png"), linkedResource);
				Directory.CreateSymbolicLink (Path.Combine (catalog, $"{catalogName}-linked-assets"), linkedDirectory);
				var source = Path.Combine (catalog, fileName);
				File.WriteAllText (source, catalogName);
				var item = new TaskItem (source);
				item.SetMetadata ("LogicalName", $"shared.scnassets/{fileName}");
				return item;
			}

			var firstSource = Path.Combine (directory, "first.scnassets", "first.scn");
			var secondSource = Path.Combine (directory, "second.scnassets", "second.scn");
			var firstAsset = CreateAsset ("first", "first.scn");
			var secondAsset = CreateAsset ("second", "second.scn");
			var firstLinkedAsset = CreateExistingAsset (Path.Combine (directory, alternateSourceCasing ? "FIRST.scnassets" : "first.scnassets", "first-linked.png"), "shared.scnassets/first-linked.png");
			if (alternateSourceCasing && !File.Exists (firstLinkedAsset.ItemSpec)) {
				Assert.Ignore ("This case requires a case-insensitive file system.");
				return;
			}
			var secondLinkedAsset = CreateExistingAsset (Path.Combine (directory, "second.scnassets", "second-linked.png"), "shared.scnassets/second-linked.png");
			var linkedDirectoryAssetPath = Path.Combine (directory, "first.scnassets", "first-linked-assets", "asset.png");
			var linkedDirectoryAsset = CreateExistingAsset (linkedDirectoryAssetPath, "shared.scnassets/first-linked-assets/asset.png");
			task.SceneKitAssets = [firstAsset, secondAsset, firstLinkedAsset, secondLinkedAsset, linkedDirectoryAsset];
			Assert.That (task.Execute (), Is.True, "initial build");
			Assert.That (File.ReadAllLines (events).Count (line => line == "mirrored"), Is.EqualTo (2), "staged output preserves its path relative to the build directory");
			Assert.That (File.ReadAllLines (events).Contains ("not-mirrored"), Is.False, "staged output remains under the staged build directory");

			var output = Path.Combine (task.IntermediateOutputPath, "copySceneKitAssets", task.AppBundleName, "shared.scnassets");
			Assert.That (File.Exists (Path.Combine (output, "first.scn")), Is.True, "first catalog output");
			Assert.That (File.Exists (Path.Combine (output, "second.scn")), Is.True, "second catalog output");
			var linkedOutput = Path.Combine (output, "first-linked.png");
			Assert.That (PathUtils.IsSymlink (linkedOutput), Is.True, "symlinked asset is preserved");
			Assert.That (PathUtils.GetSymlinkTarget (linkedOutput), Is.EqualTo (linkedResource), "symlink target is preserved");
			var linkedDirectoryOutput = Path.Combine (output, "first-linked-assets");
			Assert.That (PathUtils.IsSymlink (linkedDirectoryOutput), Is.True, "symlinked directory is preserved");
			Assert.That (PathUtils.GetSymlinkTarget (linkedDirectoryOutput), Is.EqualTo (linkedDirectory), "symlinked directory target is preserved");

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
			incrementalTask.SceneKitAssets = [
				CreateExistingAsset (firstSource, "shared.scnassets/first.scn"),
				CreateExistingAsset (secondSource, "shared.scnassets/second.scn"),
				CreateExistingAsset (Path.Combine (directory, "first.scnassets", "first-linked.png"), "shared.scnassets/first-linked.png"),
				CreateExistingAsset (Path.Combine (directory, "second.scnassets", "second-linked.png"), "shared.scnassets/second-linked.png"),
				CreateExistingAsset (linkedDirectoryAssetPath, "shared.scnassets/first-linked-assets/asset.png")
			];

			Assert.That (incrementalTask.Execute (), Is.True, "incremental rebuild");
			Assert.That (File.ReadAllLines (events).Count (line => line == "start"), Is.EqualTo (4), "both catalogs sharing the output directory rebuilt");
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
		public void CompileSceneKitAssetsUsesResolvedResourceWhenCatalogsShareAnOutputPath ()
		{
			if (OperatingSystem.IsWindows ()) {
				Assert.Ignore ("This test requires a Unix shell.");
				return;
			}

			var directory = Cache.CreateTemporaryDirectory ();
			var events = Path.Combine (directory, "events");
			var appCatalog = Path.Combine (directory, "app.scnassets");
			var libraryCatalog = Path.Combine (directory, "library.scnassets");
			Directory.CreateDirectory (appCatalog);
			Directory.CreateDirectory (libraryCatalog);

			var appOverride = Path.Combine (appCatalog, "override.scn");
			File.WriteAllText (appOverride, "app override");
			var libraryOverride = Path.Combine (libraryCatalog, "override.scn");
			File.WriteAllText (libraryOverride, "library override");
			var libraryRetained = Path.Combine (libraryCatalog, "retained.png");
			File.WriteAllText (libraryRetained, "library resource");

			TaskItem CreateAsset (string path, string logicalName, bool fromLibrary = false)
			{
				var item = new TaskItem (path);
				item.SetMetadata ("LogicalName", logicalName);
				if (fromLibrary)
					item.SetMetadata ("BundledInAssembly", "Library.dll");
				return item;
			}

			var task = CreateTask<CompileSceneKitAssets> ();
			task.CopySceneKitAssetsPath = CreateSceneKitCopyTool (directory, events);
			task.AppBundleName = "Test.app";
			task.IntermediateOutputPath = Path.Combine (directory, "obj");
			task.ProjectDir = directory;
			task.ResourcePrefix = "";
			task.SceneKitAssets = [
				CreateAsset (appOverride, "shared.scnassets/override.scn"),
				CreateAsset (libraryOverride, "shared.scnassets/override.scn", fromLibrary: true),
				CreateAsset (libraryRetained, "shared.scnassets/retained.png", fromLibrary: true)
			];
			task.SdkPlatform = "iPhoneSimulator";
			task.SdkRoot = directory;
			task.SdkVersion = "18.0";
			task.TargetFrameworkMoniker = TargetFramework.DotNet_iOS_String;

			Assert.That (task.Execute (), Is.True, "catalogs with an overridden resource build successfully");
			var output = Path.Combine (task.IntermediateOutputPath, "copySceneKitAssets", task.AppBundleName, "shared.scnassets");
			Assert.That (File.ReadAllText (Path.Combine (output, "override.scn")), Is.EqualTo ("app override"), "project resource wins");
			Assert.That (File.ReadAllText (Path.Combine (output, "retained.png")), Is.EqualTo ("library resource"), "non-overridden library resource is retained");
		}

		[TestCase (false, false)]
		[TestCase (false, true)]
		[TestCase (true, false)]
		[TestCase (true, true)]
		[NonParallelizable]
		public void CompileSceneKitAssetsUsesResolvedResourceBelowDirectorySymlink (bool relativeLink, bool libraryFirst)
		{
			if (OperatingSystem.IsWindows ()) {
				Assert.Ignore ("This test requires a Unix shell.");
				return;
			}

			var directory = Cache.CreateTemporaryDirectory ();
			var appCatalog = Path.Combine (directory, "app.scnassets");
			var libraryCatalog = Path.Combine (directory, "library.scnassets");
			var appTextures = Path.Combine (appCatalog, "textures", "nested");
			var libraryTextures = Path.Combine (directory, "shared-textures");
			var libraryNested = Path.Combine (directory, "nested-textures");
			Directory.CreateDirectory (appTextures);
			Directory.CreateDirectory (libraryCatalog);
			Directory.CreateDirectory (libraryTextures);
			Directory.CreateDirectory (libraryNested);
			var appOverride = Path.Combine (appTextures, "override.png");
			File.WriteAllText (appOverride, "app override");
			File.WriteAllText (Path.Combine (libraryNested, "override.png"), "library override");
			File.WriteAllText (Path.Combine (libraryNested, "retained.png"), "library resource");
			File.WriteAllText (Path.Combine (libraryNested, "link-target.png"), "library link target");
			File.CreateSymbolicLink (Path.Combine (libraryNested, "retained-link.png"), "link-target.png");
			Directory.CreateSymbolicLink (Path.Combine (libraryTextures, "nested"), "../nested-textures");
			Directory.CreateSymbolicLink (Path.Combine (libraryCatalog, "textures"), relativeLink ? "../shared-textures" : libraryTextures);

			var task = CreateTask<CompileSceneKitAssets> ();
			task.CopySceneKitAssetsPath = CreateSceneKitCopyTool (directory, Path.Combine (directory, "events"));
			task.AppBundleName = "Test.app";
			task.IntermediateOutputPath = Path.Combine (directory, "obj");
			task.ProjectDir = directory;
			task.ResourcePrefix = "";
			task.SdkPlatform = "iPhoneSimulator";
			task.SdkRoot = directory;
			task.SdkVersion = "18.0";
			task.TargetFrameworkMoniker = TargetFramework.DotNet_iOS_String;

			TaskItem CreateAsset (string path, string name, bool fromLibrary)
			{
				var item = new TaskItem (path);
				item.SetMetadata ("LogicalName", $"shared.scnassets/textures/{name}");
				if (fromLibrary)
					item.SetMetadata ("BundledInAssembly", "Library.dll");
				return item;
			}

			var appAsset = CreateAsset (appOverride, "nested/override.png", false);
			var libraryAssets = new [] {
				CreateAsset (Path.Combine (libraryCatalog, "textures", "nested", "override.png"), "nested/override.png", true),
				CreateAsset (Path.Combine (libraryCatalog, "textures", "nested", "retained.png"), "nested/retained.png", true),
				CreateAsset (Path.Combine (libraryCatalog, "textures", "nested", "retained-link.png"), "nested/retained-link.png", true)
			};
			task.SceneKitAssets = libraryFirst ? libraryAssets.Concat ([appAsset]).ToArray () : new [] { appAsset }.Concat (libraryAssets).ToArray ();

			if (relativeLink) {
				var finalTarget = Path.Combine (task.IntermediateOutputPath, "copySceneKitAssets", task.AppBundleName, "shared-textures");
				var finalNested = Path.Combine (task.IntermediateOutputPath, "copySceneKitAssets", task.AppBundleName, "nested-textures");
				Directory.CreateDirectory (finalTarget);
				Directory.CreateDirectory (finalNested);
				Directory.CreateSymbolicLink (Path.Combine (finalTarget, "nested"), "../nested-textures");
				File.WriteAllText (Path.Combine (finalNested, "override.png"), "published library override");
				File.WriteAllText (Path.Combine (finalNested, "retained.png"), "published library resource");
				File.WriteAllText (Path.Combine (finalNested, "link-target.png"), "published link target");
				File.CreateSymbolicLink (Path.Combine (finalNested, "retained-link.png"), "link-target.png");
			}

			Assert.That (task.Execute (), Is.True, "project override below a directory symlink");
			var textures = Path.Combine (task.IntermediateOutputPath, "copySceneKitAssets", task.AppBundleName, "shared.scnassets", "textures");
			var output = Path.Combine (textures, "nested");
			Assert.That (PathUtils.IsSymlink (textures), Is.False, "overridden directory is materialized");
			Assert.That (PathUtils.IsSymlink (output), Is.False, "nested overridden directory is materialized");
			Assert.That (File.ReadAllText (Path.Combine (output, "override.png")), Is.EqualTo ("app override"), "project resource wins");
			Assert.That (File.ReadAllText (Path.Combine (output, "retained.png")), Is.EqualTo (relativeLink ? "published library resource" : "library resource"), "non-overridden resource is retained");
			var retainedLink = Path.Combine (output, "retained-link.png");
			Assert.That (PathUtils.IsSymlink (retainedLink), Is.True, "retained child symlink is preserved");
			Assert.That (File.ReadAllText (retainedLink), Is.EqualTo (relativeLink ? "published link target" : "library link target"), "retained child symlink resolves");
			Assert.That (File.ReadAllText (Path.Combine (libraryNested, "override.png")), Is.EqualTo ("library override"), "symlink target is not modified");

			File.WriteAllText (appOverride, "updated app override");
			File.SetLastWriteTimeUtc (appOverride, DateTime.UtcNow.AddMinutes (2));
			Assert.That (task.Execute (), Is.True, "incremental project override");
			Assert.That (File.ReadAllText (Path.Combine (output, "override.png")), Is.EqualTo ("updated app override"), "updated project resource wins");
			Assert.That (File.ReadAllText (retainedLink), Is.EqualTo (relativeLink ? "published link target" : "library link target"), "retained link still resolves");
			Assert.That (File.ReadAllText (Path.Combine (libraryNested, "override.png")), Is.EqualTo ("library override"), "incremental build does not modify the symlink target");
		}

		[Test]
		[NonParallelizable]
		public void CompileSceneKitAssetsOmitsResourcesDroppedAsLibraryDuplicates ()
		{
			if (OperatingSystem.IsWindows ()) {
				Assert.Ignore ("This test requires a Unix shell.");
				return;
			}

			var directory = Cache.CreateTemporaryDirectory ();
			var task = CreateTask<CompileSceneKitAssets> ();
			task.CopySceneKitAssetsPath = CreateSceneKitCopyTool (directory, Path.Combine (directory, "events"));
			task.AppBundleName = "Test.app";
			task.IntermediateOutputPath = Path.Combine (directory, "obj");
			task.ProjectDir = directory;
			task.ResourcePrefix = "";
			task.SdkPlatform = "iPhoneSimulator";
			task.SdkRoot = directory;
			task.SdkVersion = "18.0";
			task.TargetFrameworkMoniker = TargetFramework.DotNet_iOS_String;

			TaskItem CreateLibraryAsset (string catalogName, string fileName, string logicalName, string assembly)
			{
				var catalog = Path.Combine (directory, catalogName + ".scnassets");
				Directory.CreateDirectory (catalog);
				var path = Path.Combine (catalog, fileName);
				File.WriteAllText (path, fileName);
				var item = new TaskItem (path);
				item.SetMetadata ("LogicalName", logicalName);
				item.SetMetadata ("BundledInAssembly", assembly);
				return item;
			}

			task.SceneKitAssets = [
				CreateLibraryAsset ("first", "duplicate.png", "shared.scnassets/duplicate.png", "First.dll"),
				CreateLibraryAsset ("first", "first.png", "shared.scnassets/first.png", "First.dll"),
				CreateLibraryAsset ("second", "duplicate.png", "shared.scnassets/duplicate.png", "Second.dll"),
				CreateLibraryAsset ("second", "second.png", "shared.scnassets/second.png", "Second.dll")
			];

			Assert.That (task.Execute (), Is.True, "catalogs with a duplicate library resource build successfully");
			var output = Path.Combine (task.IntermediateOutputPath, "copySceneKitAssets", task.AppBundleName, "shared.scnassets");
			Assert.That (File.Exists (Path.Combine (output, "duplicate.png")), Is.False, "resource dropped from both libraries is not published");
			Assert.That (File.ReadAllText (Path.Combine (output, "first.png")), Is.EqualTo ("first.png"), "first library's unique resource is published");
			Assert.That (File.ReadAllText (Path.Combine (output, "second.png")), Is.EqualTo ("second.png"), "second library's unique resource is published");
		}

		[TestCase ("Test.app")]
		[TestCase ("Test.app/")]
		[NonParallelizable]
		public void CompileSceneKitAssetsPreservesRelativeBundleResourcePaths (string appBundleName)
		{
			if (OperatingSystem.IsWindows ()) {
				Assert.Ignore ("This test requires a Unix shell.");
				return;
			}

			var directory = Cache.CreateTemporaryDirectory ();
			var originalCurrentDirectory = Environment.CurrentDirectory;
			try {
				Environment.CurrentDirectory = directory;
				var task = CreateTask<CompileSceneKitAssets> ();
				task.CopySceneKitAssetsPath = CreateSceneKitCopyTool (directory, Path.Combine (directory, "events"));
				task.AppBundleName = appBundleName;
				task.IntermediateOutputPath = "obj";
				task.ProjectDir = directory;
				task.ResourcePrefix = "";
				task.SdkPlatform = "iPhoneSimulator";
				task.SdkRoot = directory;
				task.SdkVersion = "18.0";
				task.TargetFrameworkMoniker = TargetFramework.DotNet_iOS_String;

				var catalog = Path.Combine (directory, "scene.scnassets");
				Directory.CreateDirectory (catalog);
				var source = Path.Combine (catalog, "scene.scn");
				File.WriteAllText (source, "scene contents");
				var asset = new TaskItem (source);
				asset.SetMetadata ("LogicalName", "shared.scnassets/scene.scn");
				task.SceneKitAssets = [asset];

				Assert.That (task.Execute (), Is.True, "catalog with a relative intermediate path builds successfully");
				var expectedItemSpec = Path.Combine ("obj", "copySceneKitAssets", task.AppBundleName, "shared.scnassets", "scene.scn");
				Assert.That (task.BundleResources.Single ().ItemSpec, Is.EqualTo (expectedItemSpec), "bundle resource path remains relative");
				Assert.That (File.ReadAllText (Path.GetFullPath (task.BundleResources.Single ().ItemSpec)), Is.EqualTo ("scene contents"), "output was published");
			} finally {
				Environment.CurrentDirectory = originalCurrentDirectory;
			}
		}

		[Test]
		[NonParallelizable]
		public void CompileSceneKitAssetsRejectsFileAndDirectoryOutputCollisions ()
		{
			if (OperatingSystem.IsWindows ()) {
				Assert.Ignore ("This test requires a Unix shell.");
				return;
			}

			var directory = Cache.CreateTemporaryDirectory ();
			var events = Path.Combine (directory, "events");
			var firstCatalog = Path.Combine (directory, "first.scnassets");
			var secondCatalog = Path.Combine (directory, "second.scnassets");
			Directory.CreateDirectory (firstCatalog);
			Directory.CreateDirectory (Path.Combine (secondCatalog, "collision"));
			var firstAsset = Path.Combine (firstCatalog, "collision");
			File.WriteAllText (firstAsset, "file");
			var secondAsset = Path.Combine (secondCatalog, "collision", "asset.png");
			File.WriteAllText (secondAsset, "nested resource");

			TaskItem CreateAsset (string path, string logicalName)
			{
				var item = new TaskItem (path);
				item.SetMetadata ("LogicalName", logicalName);
				return item;
			}

			var task = CreateTask<CompileSceneKitAssets> ();
			task.CopySceneKitAssetsPath = CreateSceneKitCopyTool (directory, events);
			task.AppBundleName = "Test.app";
			task.IntermediateOutputPath = Path.Combine (directory, "obj");
			task.ProjectDir = directory;
			task.ResourcePrefix = "";
			task.SceneKitAssets = [
				CreateAsset (firstAsset, "shared.scnassets/collision"),
				CreateAsset (secondAsset, "shared.scnassets/collision/asset.png")
			];
			task.SdkPlatform = "iPhoneSimulator";
			task.SdkRoot = directory;
			task.SdkVersion = "18.0";
			task.TargetFrameworkMoniker = TargetFramework.DotNet_iOS_String;

			Assert.That (task.Execute (), Is.False, "file and nested directory collision is rejected");
			Assert.That (Engine.Logger.ErrorEvents, Has.Count.EqualTo (1), "one path collision error");
			Assert.That (Engine.Logger.ErrorEvents [0].Message, Does.Contain ("both map to output path"), "error explains the collision");
			Assert.That (Directory.Exists (Path.Combine (task.IntermediateOutputPath, "copySceneKitAssets", task.AppBundleName, "shared.scnassets")), Is.False, "conflicting output was not published");
		}

		[Test]
		[NonParallelizable]
		public void CompileSceneKitAssetsReplacesStaleDirectorySymlinkBeforePublishing ()
		{
			if (OperatingSystem.IsWindows ()) {
				Assert.Ignore ("This test requires a Unix shell.");
				return;
			}

			var directory = Cache.CreateTemporaryDirectory ();
			var task = CreateTask<CompileSceneKitAssets> ();
			task.CopySceneKitAssetsPath = CreateSceneKitCopyTool (directory, Path.Combine (directory, "events"));
			task.AppBundleName = "Test.app";
			task.IntermediateOutputPath = Path.Combine (directory, "obj");
			task.ProjectDir = directory;
			task.ResourcePrefix = "";
			task.SdkPlatform = "iPhoneSimulator";
			task.SdkRoot = directory;
			task.SdkVersion = "18.0";
			task.TargetFrameworkMoniker = TargetFramework.DotNet_iOS_String;

			var catalog = Path.Combine (directory, "scene.scnassets");
			var sourceDirectory = Path.Combine (catalog, "linked-assets");
			Directory.CreateDirectory (sourceDirectory);
			var source = Path.Combine (sourceDirectory, "scene.scn");
			File.WriteAllText (source, "scene contents");
			var asset = new TaskItem (source);
			asset.SetMetadata ("LogicalName", "shared.scnassets/linked-assets/scene.scn");
			task.SceneKitAssets = [asset];

			var outputRoot = Path.Combine (task.IntermediateOutputPath, "copySceneKitAssets", task.AppBundleName, "shared.scnassets");
			var externalDirectory = Path.Combine (directory, "external");
			Directory.CreateDirectory (outputRoot);
			Directory.CreateDirectory (externalDirectory);
			var externalFile = Path.Combine (externalDirectory, "keep.txt");
			File.WriteAllText (externalFile, "preserve");
			var linkedOutput = Path.Combine (outputRoot, "linked-assets");
			Directory.CreateSymbolicLink (linkedOutput, externalDirectory);

			Assert.That (task.Execute (), Is.True, "catalog with a stale output symlink builds successfully");
			Assert.That (Directory.Exists (linkedOutput), Is.True, "the output parent is now a directory");
			Assert.That (PathUtils.IsSymlink (linkedOutput), Is.False, "the stale symlink was replaced");
			Assert.That (File.ReadAllText (Path.Combine (linkedOutput, "scene.scn")), Is.EqualTo ("scene contents"), "SceneKit asset was published");
			Assert.That (File.ReadAllText (externalFile), Is.EqualTo ("preserve"), "external symlink target was not modified");
		}

		[TestCase (true, false)]
		[TestCase (false, false)]
		[TestCase (true, true)]
		[TestCase (false, true)]
		[NonParallelizable]
		public void CompileSceneKitAssetsRejectsNestedCatalogBelowDirectorySymlink (bool outerCatalogFirst, bool incremental)
		{
			if (OperatingSystem.IsWindows ()) {
				Assert.Ignore ("This test requires a Unix shell.");
				return;
			}

			var directory = Cache.CreateTemporaryDirectory ();
			var task = CreateTask<CompileSceneKitAssets> ();
			task.CopySceneKitAssetsPath = CreateSceneKitCopyTool (directory, Path.Combine (directory, "events"));
			task.AppBundleName = "Test.app";
			task.IntermediateOutputPath = Path.Combine (directory, "obj");
			task.MaxDegreeOfParallelism = "1";
			task.ProjectDir = directory;
			task.ResourcePrefix = "";
			task.SdkPlatform = "iPhoneSimulator";
			task.SdkRoot = directory;
			task.SdkVersion = "18.0";
			task.TargetFrameworkMoniker = TargetFramework.DotNet_iOS_String;

			var externalDirectory = Path.Combine (directory, "external");
			Directory.CreateDirectory (externalDirectory);
			var outerCatalog = Path.Combine (directory, "outer.scnassets");
			Directory.CreateDirectory (outerCatalog);
			var outerScene = Path.Combine (outerCatalog, "outer.scn");
			File.WriteAllText (outerScene, "outer");
			var innerCatalog = Path.Combine (directory, "inner.scnassets");
			Directory.CreateDirectory (innerCatalog);
			var innerScene = Path.Combine (innerCatalog, "inner.scn");
			File.WriteAllText (innerScene, "inner");

			var outerItem = new TaskItem (outerScene);
			outerItem.SetMetadata ("LogicalName", "outer.scnassets/outer.scn");
			var innerItem = new TaskItem (innerScene);
			innerItem.SetMetadata ("LogicalName", "outer.scnassets/link/inner.scnassets/inner.scn");
			task.SceneKitAssets = outerCatalogFirst ? [outerItem, innerItem] : [innerItem, outerItem];

			var output = Path.Combine (task.IntermediateOutputPath, "copySceneKitAssets", task.AppBundleName, "outer.scnassets");
			if (incremental) {
				Assert.That (task.Execute (), Is.True, "initial build without a symlink");
				File.SetLastWriteTimeUtc (outerScene, DateTime.UtcNow.AddMinutes (2));
			}
			Directory.CreateSymbolicLink (Path.Combine (outerCatalog, "link"), externalDirectory);

			Assert.That (task.Execute (), Is.False, "nested catalog below a directory symlink is rejected");
			Assert.That (Engine.Logger.ErrorEvents, Has.Count.EqualTo (1), "one path collision error");
			Assert.That (Engine.Logger.ErrorEvents [0].Message, Does.Contain ("both map to output path"), "error explains the collision");
			Assert.That (Directory.EnumerateFileSystemEntries (externalDirectory), Is.Empty, "nothing was written through the symlink");
			Assert.That (Directory.Exists (output), Is.EqualTo (incremental), "conflicting catalogs were not published");
			if (incremental)
				Assert.That (File.ReadAllText (Path.Combine (output, "link", "inner.scnassets", "inner.scn")), Is.EqualTo ("inner"), "unchanged nested output is preserved");
		}

		[Test]
		[NonParallelizable]
		public void CompileSceneKitAssetsAcceptsRelativeSymlinksWhoseTargetIsOutsideStagingDirectory ()
		{
			if (OperatingSystem.IsWindows ()) {
				Assert.Ignore ("This test requires a Unix shell.");
				return;
			}

			var directory = Cache.CreateTemporaryDirectory ();
			var task = CreateTask<CompileSceneKitAssets> ();
			task.CopySceneKitAssetsPath = CreateSceneKitCopyTool (directory, Path.Combine (directory, "events"));
			task.AppBundleName = "Test.app";
			task.IntermediateOutputPath = Path.Combine (directory, "obj");
			task.ProjectDir = directory;
			task.ResourcePrefix = "";
			task.SdkPlatform = "iPhoneSimulator";
			task.SdkRoot = directory;
			task.SdkVersion = "18.0";
			task.TargetFrameworkMoniker = TargetFramework.DotNet_iOS_String;

			var catalog = Path.Combine (directory, "scene.scnassets");
			Directory.CreateDirectory (catalog);
			var sharedDirectory = Path.Combine (directory, "shared");
			Directory.CreateDirectory (sharedDirectory);
			var sharedAsset = Path.Combine (sharedDirectory, "texture.png");
			File.WriteAllText (sharedAsset, "texture");
			var sourceSymlink = Path.Combine (catalog, "texture.png");
			File.CreateSymbolicLink (sourceSymlink, Path.Combine ("..", "shared", "texture.png"));
			var asset = new TaskItem (sourceSymlink);
			asset.SetMetadata ("LogicalName", "shared.scnassets/texture.png");
			task.SceneKitAssets = [asset];

			var appBundle = Path.Combine (task.IntermediateOutputPath, "copySceneKitAssets", task.AppBundleName);
			var outputTarget = Path.Combine (appBundle, "shared", "texture.png");
			Directory.CreateDirectory (Path.Combine (appBundle, "shared"));
			File.WriteAllText (outputTarget, "published target");

			Assert.That (task.Execute (), Is.True, "catalog with a relative symlink builds successfully");
			var outputSymlink = Path.Combine (appBundle, "shared.scnassets", "texture.png");
			Assert.That (PathUtils.IsSymlink (outputSymlink), Is.True, "relative symlink is preserved");
			Assert.That (PathUtils.GetSymlinkTarget (outputSymlink), Is.EqualTo (Path.Combine ("..", "shared", "texture.png")), "symlink target remains relative");
			Assert.That (File.ReadAllText (outputSymlink), Is.EqualTo ("published target"), "published relative link resolves");
		}

		[TestCase ("absolute", false)]
		[TestCase ("absolute", true)]
		[TestCase ("relative-external", false)]
		[TestCase ("relative-external", true)]
		[TestCase ("relative-internal", false)]
		[TestCase ("relative-internal", true)]
		[TestCase ("relative-through-link", false)]
		[TestCase ("relative-through-link", true)]
		[NonParallelizable]
		public void CompileSceneKitAssetsValidatesOutputBelowDirectorySymlink (string linkKind, bool emitChild)
		{
			if (OperatingSystem.IsWindows ()) {
				Assert.Ignore ("This test requires a Unix shell.");
				return;
			}

			var directory = Cache.CreateTemporaryDirectory ();
			var catalog = Path.Combine (directory, "scene.scnassets");
			Directory.CreateDirectory (catalog);
			var source = Path.Combine (catalog, "scene.scn");
			File.WriteAllText (source, "source");

			var task = CreateTask<CompileSceneKitAssets> ();
			task.CopySceneKitAssetsPath = CreateSceneKitCopyTool (directory, Path.Combine (directory, "events"));
			task.AppBundleName = "Test.app";
			task.IntermediateOutputPath = Path.Combine (directory, "obj");
			task.ProjectDir = directory;
			task.ResourcePrefix = "";
			task.SdkPlatform = "iPhoneSimulator";
			task.SdkRoot = directory;
			task.SdkVersion = "18.0";
			task.TargetFrameworkMoniker = TargetFramework.DotNet_iOS_String;

			var target = linkKind switch {
				"relative-external" => Path.Combine (task.IntermediateOutputPath, "copySceneKitAssets", task.AppBundleName, "shared"),
				"relative-internal" => Path.Combine (catalog, "shared"),
				"relative-through-link" => Path.Combine (task.IntermediateOutputPath, "copySceneKitAssets", task.AppBundleName, "shared", "assets"),
				_ => Path.Combine (directory, "shared"),
			};
			Directory.CreateDirectory (target);
			if (emitChild)
				File.WriteAllText (Path.Combine (target, "scene.scn"), "linked resource");
			if (linkKind == "relative-through-link") {
				Directory.CreateDirectory (Path.Combine (task.IntermediateOutputPath, "copySceneKitAssets", task.AppBundleName, "shared", "deeper"));
				Directory.CreateSymbolicLink (Path.Combine (catalog, "folder-link"), "../shared/deeper");
			}
			var linkTarget = linkKind switch {
				"relative-external" => "../shared",
				"relative-internal" => "shared",
				"relative-through-link" => "folder-link/../assets",
				_ => target,
			};
			Directory.CreateSymbolicLink (Path.Combine (catalog, "link"), linkTarget);
			var asset = new TaskItem (source);
			asset.SetMetadata ("LogicalName", "shared.scnassets/link/scene.scn");
			task.SceneKitAssets = [asset];

			Assert.That (task.Execute (), Is.EqualTo (emitChild), "the linked child must exist at publication");
			if (emitChild) {
				Assert.That (File.ReadAllText (task.BundleResources.Single ().ItemSpec), Is.EqualTo ("linked resource"), "linked child is included");
			} else {
				Assert.That (Engine.Logger.ErrorEvents, Has.Count.EqualTo (1), "missing output error");
				Assert.That (Engine.Logger.ErrorEvents [0].Message, Does.Contain ("did not produce the expected output"), "missing output is reported");
			}
		}

		[TestCase (false)]
		[TestCase (true)]
		[NonParallelizable]
		public void CompileSceneKitAssetsResolvesDirectorySymlinkToAnotherStagedCatalog (bool targetFirst)
		{
			if (OperatingSystem.IsWindows ()) {
				Assert.Ignore ("This test requires a Unix shell.");
				return;
			}

			var directory = Cache.CreateTemporaryDirectory ();
			var linkCatalog = Path.Combine (directory, "link.scnassets");
			var targetCatalog = Path.Combine (directory, "target.scnassets");
			var targetDirectory = Path.Combine (targetCatalog, "target");
			Directory.CreateDirectory (linkCatalog);
			Directory.CreateDirectory (targetDirectory);
			var linkSource = Path.Combine (linkCatalog, "scene.scn");
			var targetSource = Path.Combine (targetDirectory, "scene.scn");
			File.WriteAllText (linkSource, "link catalog");
			File.WriteAllText (targetSource, "linked resource");
			Directory.CreateSymbolicLink (Path.Combine (linkCatalog, "link"), "target");

			var task = CreateTask<CompileSceneKitAssets> ();
			task.CopySceneKitAssetsPath = CreateSceneKitCopyTool (directory, Path.Combine (directory, "events"));
			task.AppBundleName = "Test.app";
			task.IntermediateOutputPath = Path.Combine (directory, "obj");
			task.ProjectDir = directory;
			task.ResourcePrefix = "";
			task.SdkPlatform = "iPhoneSimulator";
			task.SdkRoot = directory;
			task.SdkVersion = "18.0";
			task.TargetFrameworkMoniker = TargetFramework.DotNet_iOS_String;
			var linkItem = new TaskItem (linkSource);
			linkItem.SetMetadata ("LogicalName", "shared.scnassets/link/scene.scn");
			var targetItem = new TaskItem (targetSource);
			targetItem.SetMetadata ("LogicalName", "shared.scnassets/target/scene.scn");
			task.SceneKitAssets = targetFirst ? [targetItem, linkItem] : [linkItem, targetItem];

			Assert.That (task.Execute (), Is.True, "directory link to a staged catalog");
			var link = Path.Combine (task.IntermediateOutputPath, "copySceneKitAssets", task.AppBundleName, "shared.scnassets", "link");
			Assert.That (PathUtils.IsSymlink (link), Is.True, "directory link is preserved");
			Assert.That (File.ReadAllText (Path.Combine (link, "scene.scn")), Is.EqualTo ("linked resource"), "directory link resolves after publication");
		}

		[Test]
		[NonParallelizable]
		public void CompileSceneKitAssetsRejectsExpandingDirectorySymlinkCycle ()
		{
			if (OperatingSystem.IsWindows ()) {
				Assert.Ignore ("This test requires a Unix shell.");
				return;
			}

			var directory = Cache.CreateTemporaryDirectory ();
			var catalog = Path.Combine (directory, "scene.scnassets");
			Directory.CreateDirectory (catalog);
			var source = Path.Combine (catalog, "scene.scn");
			File.WriteAllText (source, "scene");
			Directory.CreateSymbolicLink (Path.Combine (catalog, "link"), "link/nested");

			var task = CreateTask<CompileSceneKitAssets> ();
			task.CopySceneKitAssetsPath = CreateSceneKitCopyTool (directory, Path.Combine (directory, "events"));
			task.AppBundleName = "Test.app";
			task.IntermediateOutputPath = Path.Combine (directory, "obj");
			task.ProjectDir = directory;
			task.ResourcePrefix = "";
			task.SdkPlatform = "iPhoneSimulator";
			task.SdkRoot = directory;
			task.SdkVersion = "18.0";
			task.TargetFrameworkMoniker = TargetFramework.DotNet_iOS_String;
			var asset = new TaskItem (source);
			asset.SetMetadata ("LogicalName", "shared.scnassets/link/scene.scn");
			task.SceneKitAssets = [asset];

			Assert.That (task.Execute (), Is.False, "expanding symlink cycle is rejected");
			Assert.That (Engine.Logger.ErrorEvents, Has.Count.EqualTo (1), "missing output error");
			Assert.That (Engine.Logger.ErrorEvents [0].Message, Does.Contain ("did not produce the expected output"), "cycle is reported as a missing output");
		}

		[Test]
		[NonParallelizable]
		public void CompileSceneKitAssetsCancellationDoesNotDeleteThroughPublishedDirectorySymlink ()
		{
			if (OperatingSystem.IsWindows ()) {
				Assert.Ignore ("This test requires a Unix shell.");
				return;
			}

			var directory = Cache.CreateTemporaryDirectory ();
			var task = CreateTask<CancelAfterDirectorySymlinkPublication> ();
			task.CopySceneKitAssetsPath = CreateSceneKitCopyTool (directory, Path.Combine (directory, "events"));
			task.AppBundleName = "Test.app";
			task.IntermediateOutputPath = Path.Combine (directory, "obj");
			task.ProjectDir = directory;
			task.ResourcePrefix = "";
			task.SdkPlatform = "iPhoneSimulator";
			task.SdkRoot = directory;
			task.SdkVersion = "18.0";
			task.TargetFrameworkMoniker = TargetFramework.DotNet_iOS_String;

			var catalog = Path.Combine (directory, "scene.scnassets");
			Directory.CreateDirectory (catalog);
			var linkedAssets = Path.Combine (directory, "linked-assets");
			Directory.CreateDirectory (linkedAssets);
			var externalAssets = Path.Combine (directory, "external-assets");
			Directory.CreateDirectory (externalAssets);
			var externalScene = Path.Combine (externalAssets, "external-scene.scn");
			File.WriteAllText (externalScene, "original scene");
			var nestedLink = Path.Combine (linkedAssets, "nested-link");
			Directory.CreateSymbolicLink (nestedLink, externalAssets);
			Directory.CreateSymbolicLink (Path.Combine (catalog, "linked-assets"), linkedAssets);
			var trigger = Path.Combine (catalog, "trigger.scn");
			File.WriteAllText (trigger, "updated scene");
			File.SetLastWriteTimeUtc (trigger, DateTime.UtcNow.AddMinutes (2));

			var item = new TaskItem (trigger);
			item.SetMetadata ("LogicalName", "shared.scnassets/linked-assets/nested-link/external-scene.scn");
			task.SceneKitAssets = [item];

			var linkedOutput = Path.Combine (task.IntermediateOutputPath, "copySceneKitAssets", task.AppBundleName, "shared.scnassets", "linked-assets");
			task.OutputSymlinkToCancelAfter = linkedOutput;
			Assert.That (task.Execute (), Is.False, "cancelled task result");
			Assert.That (task.PublishedSymlink, Is.True, "directory symlink was published before cancellation");
			Assert.That (Directory.Exists (linkedOutput), Is.False, "published directory symlink was unlinked");
			Assert.That (PathUtils.IsSymlink (nestedLink), Is.True, "nested external symlink remains intact");
			Assert.That (File.ReadAllText (externalScene), Is.EqualTo ("original scene"), "linked source asset remains intact");
		}

		[Test]
		[NonParallelizable]
		public void CompileSceneKitAssetsRejectsOverlappingCatalogOutputs ()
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

			TaskItem CreateAsset (string catalogName, string sceneName)
			{
				var catalog = Path.Combine (directory, catalogName + ".scnassets");
				Directory.CreateDirectory (catalog);
				File.WriteAllText (Path.Combine (catalog, sceneName), "");
				File.WriteAllText (Path.Combine (catalog, "shared.png"), "");
				var item = new TaskItem (Path.Combine (catalog, sceneName));
				item.SetMetadata ("LogicalName", $"shared.scnassets/{sceneName}");
				return item;
			}

			task.SceneKitAssets = [CreateAsset ("first", "first.scn"), CreateAsset ("second", "second.scn")];

			Assert.That (task.Execute (), Is.False, "overlapping catalog output result");
			Assert.That (Engine.Logger.ErrorEvents, Has.Count.EqualTo (1), "one conflicting resource path");
			Assert.That (Engine.Logger.ErrorEvents [0].Message, Does.Contain ("both map to output path"), "error explains the collision");
			Assert.That (Engine.Logger.ErrorEvents [0].Message, Does.Contain ("shared.scnassets/shared.png"), "error identifies the conflicting output");
			Assert.That (File.ReadAllLines (events).Count (line => line == "start"), Is.EqualTo (2), "both catalog outputs were staged before collision detection");
			Assert.That (Directory.Exists (Path.Combine (task.IntermediateOutputPath, "copySceneKitAssets", task.AppBundleName, "shared.scnassets")), Is.False, "conflicting catalogs were not published");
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
