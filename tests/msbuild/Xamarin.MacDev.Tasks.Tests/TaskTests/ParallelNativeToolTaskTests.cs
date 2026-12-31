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

		static string CreateSlowTool (string directory, string events, string delay = "0.1")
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
				mkdir -p "$(dirname "$output")"
				printf 'output' > "$output"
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

		static string CreateOutputTool (string directory, string writtenOutputs, string content, int exitCode)
		{
			var tool = Path.Combine (directory, "output native tool");
			var quotedWrittenOutputs = "'" + writtenOutputs.Replace ("'", "'\\''") + "'";
			var quotedContent = "'" + content.Replace ("'", "'\\''") + "'";
			File.WriteAllText (tool, $"""
				#!/bin/sh
				while [ "$#" -gt 0 ]; do
					if [ "$1" = "-o" ]; then
						output="$2"
						shift 2
					else
						shift
					fi
				done
				printf '%s' {quotedContent} > "$output" || exit 2
				printf '%s\n' "$output" >> {quotedWrittenOutputs}
				exit {exitCode}
				""");
			if (OperatingSystem.IsWindows ())
				return tool;
			File.SetUnixFileMode (tool, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
			return tool;
		}

		CompileNativeCode CreateCompileNativeCodeTask (string directory, string clangPath, out string outputFile)
		{
			var source = Path.Combine (directory, "source.mm");
			File.WriteAllText (source, "");
			outputFile = Path.Combine (directory, "source.o");
			File.WriteAllText (outputFile, "old");
			var item = new TaskItem (source);
			item.SetMetadata ("Arch", "arm64");
			var task = CreateTask<CompileNativeCode> ();
			task.ClangPath = clangPath;
			task.CompileInfo = [item];
			task.MinimumOSVersion = "15.0";
			task.SdkIsSimulator = true;
			task.SdkRoot = directory;
			task.TargetFrameworkMoniker = TargetFramework.GetTargetFramework (ApplePlatform.iOS).ToString ();
			return task;
		}

		static void AssertNoTemporaryFiles (string directory)
		{
			Assert.That (Directory.GetFiles (directory, "*.tmp"), Is.Empty, "temporary output files");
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
			Assert.That (Engine.Logger.WarningsEvents [0].Code, Is.EqualTo ("MT7281"), "warning code");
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
		public void CompileNativeCodeReplacesExistingOutput ()
		{
			if (OperatingSystem.IsWindows ()) {
				Assert.Ignore ("This test requires a Unix shell.");
				return;
			}

			var directory = Cache.CreateTemporaryDirectory ();
			var writtenOutputs = Path.Combine (directory, "written-outputs");
			var task = CreateCompileNativeCodeTask (directory, CreateOutputTool (directory, writtenOutputs, "new", 0), out var outputFile);

			ExecuteTask (task);

			Assert.That (File.ReadAllText (outputFile), Is.EqualTo ("new"), "output content");
			var writtenOutput = File.ReadAllLines (writtenOutputs);
			Assert.That (writtenOutput, Has.Length.EqualTo (1), "fake compiler wrote output");
			Assert.That (writtenOutput [0], Is.Not.EqualTo (outputFile), "output was written to a temporary file");
			AssertNoTemporaryFiles (directory);
		}

		[Test]
		[NonParallelizable]
		public void CompileNativeCodeKeepsExistingOutputOnFailure ()
		{
			if (OperatingSystem.IsWindows ()) {
				Assert.Ignore ("This test requires a Unix shell.");
				return;
			}

			var directory = Cache.CreateTemporaryDirectory ();
			var writtenOutputs = Path.Combine (directory, "written-outputs");
			var task = CreateCompileNativeCodeTask (directory, CreateOutputTool (directory, writtenOutputs, "partial", 1), out var outputFile);

			ExecuteTask (task, expectedErrorCount: 1);

			Assert.That (File.ReadAllText (outputFile), Is.EqualTo ("old"), "output content");
			var partialOutputs = File.ReadAllLines (writtenOutputs);
			Assert.That (partialOutputs, Has.Length.EqualTo (1), "fake compiler wrote partial output");
			Assert.That (partialOutputs [0], Is.Not.EqualTo (outputFile), "partial output was written to a temporary file");
			Assert.That (File.Exists (partialOutputs [0]), Is.False, "partial output was removed");
			AssertNoTemporaryFiles (directory);
		}
	}
}
