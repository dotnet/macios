// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

using NUnit.Framework;

using Xamarin.Tests;

namespace Xamarin.MacDev.Tasks {
	[TestFixture]
	public class GetCachedFileHashTaskTests : TestBase {
		[Test]
		public void HashesOnlyChangedFiles ()
		{
			var directory = Cache.CreateTemporaryDirectory ();
			var first = Path.Combine (directory, "first.dll");
			var second = Path.Combine (directory, "second.dll");
			var replacement = Path.Combine (directory, "replacement.dll");
			var cache = Path.Combine (directory, "r2r-input-hashes.json");
			File.WriteAllText (first, "first");
			File.WriteAllText (second, "second");

			var initial = Hash (cache, first, second);
			Assert.That (initial.FilesHashed, Is.EqualTo (2), "Initial build");
			var firstHash = initial.Items [0].GetMetadata ("FileHash");
			var secondHash = initial.Items [1].GetMetadata ("FileHash");
			Assert.That (initial.Items [0].GetMetadata ("FileHashAlgorithm"), Is.EqualTo ("SHA256"), "Hash algorithm");
			Assert.That (firstHash, Is.EqualTo ("A7937B64B8CAA58F03721BB6BACF5C78CB235FEBE0E70B1B84CD99541461A08E"), "SHA256 of 'first'");

			var unchanged = Hash (cache, second, first);
			Assert.That (unchanged.FilesHashed, Is.Zero, "Unchanged build");
			Assert.That (unchanged.Items.Select (item => item.GetMetadata ("FileHash")), Is.EqualTo (new [] { secondHash, firstHash }), "Input order");
			Assert.That (unchanged.Items [0].GetMetadata ("FileHashAlgorithm"), Is.EqualTo ("SHA256"), "Cached hash algorithm");

			var timestamp = File.GetLastWriteTimeUtc (first).AddSeconds (3);
			File.SetLastWriteTimeUtc (first, timestamp);
			var touched = Hash (cache, first, second);
			Assert.That (touched.FilesHashed, Is.EqualTo (1), "Timestamp-only change");
			Assert.That (touched.Items [0].GetMetadata ("FileHash"), Is.EqualTo (firstHash), "Unchanged contents");

			File.WriteAllText (first, "changed");
			File.SetLastWriteTimeUtc (first, timestamp.AddSeconds (3));
			var changed = Hash (cache, first, second);
			Assert.That (changed.FilesHashed, Is.EqualTo (1), "Content change");
			Assert.That (changed.Items [0].GetMetadata ("FileHash"), Is.Not.EqualTo (firstHash), "Changed contents");
			Assert.That (changed.Items [1].GetMetadata ("FileHash"), Is.EqualTo (secondHash), "Unchanged input");

			File.WriteAllText (replacement, "second");
			File.SetLastWriteTimeUtc (replacement, File.GetLastWriteTimeUtc (second));
			var replaced = Hash (cache, first, replacement);
			Assert.That (replaced.FilesHashed, Is.EqualTo (1), "Added input path");
			Assert.That (replaced.Items [1].GetMetadata ("FileHash"), Is.EqualTo (secondHash), "Same content at new path");
			Assert.That (Hash (cache, first, second).FilesHashed, Is.EqualTo (1), "Removed input not retained in cache");

			var secondTimestamp = File.GetLastWriteTimeUtc (second);
			File.WriteAllText (second, "longer contents");
			File.SetLastWriteTimeUtc (second, secondTimestamp);
			Assert.That (Hash (cache, first, second).FilesHashed, Is.EqualTo (1), "Size change without a timestamp change");
		}

		[Test]
		public void InvalidCacheIsRecomputed ()
		{
			var directory = Cache.CreateTemporaryDirectory ();
			var file = Path.Combine (directory, "input.dll");
			var cache = Path.Combine (directory, "r2r-input-hashes.json");
			File.WriteAllText (file, "contents");
			File.WriteAllText (cache, "invalid json");

			Assert.That (Hash (cache, file).FilesHashed, Is.EqualTo (1), "Invalid cache");
			Assert.That (Engine.Logger.WarningsEvents.Count, Is.EqualTo (1), "Cache warning");
			Assert.That (Engine.Logger.WarningsEvents [0].Code, Is.EqualTo ("MT7194"), "Cache warning code");
			Assert.That (Hash (cache, file).FilesHashed, Is.Zero, "Rewritten cache");
		}

		[Test]
		public void InvalidCachedHashIsRecomputed ()
		{
			var directory = Cache.CreateTemporaryDirectory ();
			var file = Path.Combine (directory, "input.dll");
			var cache = Path.Combine (directory, "r2r-input-hashes.json");
			File.WriteAllText (file, "contents");
			var expectedHash = Hash (cache, file).Items [0].GetMetadata ("FileHash");
			File.WriteAllText (cache, File.ReadAllText (cache).Replace (expectedHash, "invalid"));

			var task = Hash (cache, file);
			Assert.That (task.FilesHashed, Is.EqualTo (1), "Invalid cached hash");
			Assert.That (Engine.Logger.WarningsEvents.Count, Is.EqualTo (1), "Cache warning");
			Assert.That (Engine.Logger.WarningsEvents [0].Code, Is.EqualTo ("MT7196"), "Cache warning code");
			Assert.That (task.Items [0].GetMetadata ("FileHash"), Is.EqualTo (expectedHash), "Recomputed hash");
		}

		[Test]
		public void MultithreadedBuildResolvesRelativePathsAgainstEachProject ()
		{
			// Build two projects with the same relative paths in parallel, with -mt, from a different directory.
			// The task runs in-process, so relative paths must be resolved against each project's directory.
			var root = Cache.CreateTemporaryDirectory ();
			var taskAssembly = typeof (GetCachedFileHash).Assembly.Location;
			var projects = new [] { "A", "B" };
			foreach (var name in projects) {
				var directory = Path.Combine (root, name);
				Directory.CreateDirectory (Path.Combine (directory, "in"));
				File.WriteAllText (Path.Combine (directory, "in", "input.dll"), name);
				File.WriteAllText (Path.Combine (directory, "project.proj"), $$"""
					<Project>
						<UsingTask TaskName="Xamarin.MacDev.Tasks.GetCachedFileHash" AssemblyFile="{{taskAssembly}}" />
						<Target Name="Build">
							<GetCachedFileHash CacheFile="obj/hashes.json" Files="in/input.dll">
								<Output TaskParameter="Items" ItemName="HashedFile" />
							</GetCachedFileHash>
							<WriteLinesToFile File="obj/result.txt" Lines="@(HashedFile->'%(Identity)=%(FileHash)')" Overwrite="true" />
						</Target>
					</Project>
					""");
			}
			var allProjects = Path.Combine (root, "all.proj");
			File.WriteAllText (allProjects, """
				<Project>
					<Target Name="Build">
						<MSBuild Projects="A/project.proj;B/project.proj" BuildInParallel="true" />
					</Target>
				</Project>
				""");
			var workingDirectory = Path.Combine (root, "elsewhere");
			Directory.CreateDirectory (workingDirectory);

			var rv = ExecutionHelper.Execute (DotNet.Executable, new [] { "build", allProjects, "-mt", "-nodeReuse:false", "-verbosity:diag" }, out var output, workingDirectory, TimeSpan.FromMinutes (5));
			Assert.That (rv, Is.EqualTo (0), $"Build failed:\n{output}");
			Assert.That (output.ToString (), Does.Not.Contain ("Task \"GetCachedFileHash\" ran in TaskHost"), "Task ran in a TaskHost");

			foreach (var name in projects) {
				var directory = Path.Combine (root, name);
				var expectedHash = Convert.ToHexString (SHA256.HashData (Encoding.UTF8.GetBytes (name)));
				Assert.That (File.ReadAllText (Path.Combine (directory, "obj", "result.txt")).Trim (), Is.EqualTo ($"in/input.dll={expectedHash}"), $"Result for {name}");
				Assert.That (File.Exists (Path.Combine (directory, "obj", "hashes.json")), Is.True, $"Cache file for {name}");
			}
			Assert.That (Directory.GetFileSystemEntries (workingDirectory), Is.Empty, "Files written to the working directory");
		}

		GetCachedFileHash Hash (string cache, params string [] paths)
		{
			var task = CreateTask<GetCachedFileHash> ();
			task.Files = paths.Select (path => (ITaskItem) new TaskItem (path)).ToArray ();
			task.CacheFile = cache;
			ExecuteTask (task);
			return task;
		}
	}
}
