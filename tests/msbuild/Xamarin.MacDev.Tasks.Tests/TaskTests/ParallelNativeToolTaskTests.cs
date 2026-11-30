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

		static string CreateSlowTool (string directory, string events, string delay = "0.1")
		{
			var tool = Path.Combine (directory, "custom native tool");
			var quotedEvents = "'" + events.Replace ("'", "'\\''") + "'";
			File.WriteAllText (tool, $"""
				#!/bin/sh
				printf 'start\n' >> {quotedEvents}
				/bin/sleep {delay}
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

		static void AssertCancellationStopsQueuedWork (Func<bool> execute, Action cancel, string events)
		{
			var execution = System.Threading.Tasks.Task.Run (execute);
			var timeout = DateTime.UtcNow.AddSeconds (5);
			while (!execution.IsCompleted && DateTime.UtcNow < timeout) {
				if (File.Exists (events) && File.ReadAllLines (events).Count (line => line == "start") >= MaxDegreeOfParallelism)
					break;
				System.Threading.Thread.Sleep (10);
			}

			cancel ();
			Assert.That (execution.Wait (TimeSpan.FromSeconds (10)), Is.True, "task stopped after cancellation");
			Assert.That (execution.Result, Is.False, "cancelled task result");
			var lines = File.ReadAllLines (events);
			Assert.That (lines.Count (line => line == "start"), Is.EqualTo (MaxDegreeOfParallelism), "no queued processes started");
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
			task.CopySceneKitAssetsPath = CreateSlowTool (directory, events);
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
			var task = CreateTask<CompileNativeCode> ();
			task.ClangPath = CreateSlowTool (directory, events, "10");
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

			AssertCancellationStopsQueuedWork (task.Execute, task.Cancel, events);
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
			var task = CreateTask<CompileSceneKitAssets> ();
			task.CopySceneKitAssetsPath = CreateSlowTool (directory, events, "10");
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

			AssertCancellationStopsQueuedWork (task.Execute, task.Cancel, events);
		}
	}
}
