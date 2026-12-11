// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.IO;
using System.Linq;

using NUnit.Framework;

namespace Xamarin.MacDev.Tasks {
	[TestFixture]
	public class XcodeBuildTaskTests : TestBase {
		class ArchiveTask : CreateXcArchive {
			public static string RemotePath (string path) => GetRemotePath (path);

			public string [] Arguments () => GenerateCommandLineCommands ().ToArray ();

			public void Synchronize () => SynchronizeSourceFiles ();
		}

		[Test]
		[TestCase ("")]
		[TestCase ("Xcode project/TemplateFx.xcodeproj")]
		[TestCase ("obj/Debug/xcode")]
		public void RemotePaths (string path)
		{
			Assert.That (ArchiveTask.RemotePath (path), Is.EqualTo (path), "Relative path");
			if (path.Length > 0)
				Assert.That (ArchiveTask.RemotePath (Path.GetFullPath (path)), Is.EqualTo (path), "Absolute path");
		}

		[Test]
		public void MissingProjectWithRemoteSession ()
		{
			var directory = Cache.CreateTemporaryDirectory ();
			var task = CreateTask<CreateXcArchive> ();
			task.SessionId = "missing-xcode-project";
			task.WorkingDirectory = directory;
			task.ProjectPath = Path.Combine (directory, "Missing.xcodeproj");

			Assert.That (task.Execute (), Is.False, "Missing local project fails before remote dispatch");
			Assert.That (Engine.Logger.ErrorEvents.Single ().Message, Does.Contain (task.ProjectPath), "Error identifies the missing local project");
			Assert.That (task.CopiedSourceFiles, Is.Empty, "No sources prepared for remote dispatch");
		}

		[Test]
		public void CopiesEntireProjectDirectory ()
		{
			var directory = Cache.CreateTemporaryDirectory ();
			var files = new [] {
				Path.Combine ("TemplateFx.xcodeproj", "project.pbxproj"),
				Path.Combine ("TemplateFx.xcodeproj", "xcshareddata", "xcschemes", "TemplateFx.xcscheme"),
				Path.Combine ("TemplateFx", "Source.swift"),
				Path.Combine ("TemplateFx", "Header.h"),
				Path.Combine ("TemplateFx", "Assets.xcassets", "Contents.json"),
				Path.Combine ("object-source", "Source.swift"),
			};
			var generatedFiles = new [] {
				Path.Combine ("obj", "Debug", "DerivedData", "build.db"),
				Path.Combine ("bin", "Debug", "Binding.dll"),
			};
			foreach (var file in files.Concat (generatedFiles)) {
				var path = Path.Combine (directory, file);
				Directory.CreateDirectory (Path.GetDirectoryName (path) ?? directory);
				File.WriteAllText (path, "input");
			}

			var task = CreateTask<CreateXcArchive> ();
			task.WorkingDirectory = directory;
			task.InputExcludeDirectories = new [] { Path.Combine (directory, "obj"), Path.Combine (directory, "bin") };
			var excludedDirectory = Path.Combine (directory, "obj");
			var originalMode = OperatingSystem.IsWindows () ? default : File.GetUnixFileMode (excludedDirectory);
			try {
				if (!OperatingSystem.IsWindows ())
					File.SetUnixFileMode (excludedDirectory, UnixFileMode.None);
				var inputs = task.GetAdditionalItemsToBeCopied ().ToArray ();
				Assert.That (inputs.Select (v => v.ItemSpec), Is.EquivalentTo (files.Select (v => Path.Combine (directory, v))), "Files copied without entering excluded directories");
			} finally {
				if (!OperatingSystem.IsWindows ())
					File.SetUnixFileMode (excludedDirectory, originalMode);
			}
			task.InputExcludeDirectories = new [] { directory };
			Assert.That (task.GetAdditionalItemsToBeCopied (), Is.Empty, "Excluded source root");
		}

		[Test]
		public void RemovesStaleRemoteSources ()
		{
			var directory = Cache.CreateTemporaryDirectory ();
			var project = Path.Combine (directory, "TemplateFx.xcodeproj");
			Directory.CreateDirectory (project);
			var original = Path.Combine (directory, "Original.swift");
			var renamed = Path.Combine (directory, "Renamed.swift");
			var unrelated = Path.Combine (directory, "Unrelated.swift");
			var outside = Path.Combine (Cache.CreateTemporaryDirectory (), "Outside.swift");
			foreach (var path in new [] { original, renamed, unrelated, outside })
				File.WriteAllText (path, "source");
			var task = new ArchiveTask {
				WorkingDirectory = directory,
				ProjectPath = project,
				SourceFileList = Path.Combine (directory, "obj", "xcode-source-files", "TemplateFx.items"),
				CopiedSourceFiles = new [] { original, outside },
			};
			task.Synchronize ();
			Assert.That (Directory.GetFiles (project), Is.Empty, "Synchronization does not write into the Xcode project");
			Assert.That (File.ReadAllLines (task.SourceFileList), Is.EqualTo (task.CopiedSourceFiles), "Inventory stored in obj");
			task.CopiedSourceFiles = new [] { renamed };
			task.Synchronize ();
			Assert.That (File.Exists (original), Is.False, "Old uploaded source removed");
			Assert.That (File.Exists (renamed), Is.True, "Renamed uploaded source retained");
			Assert.That (File.Exists (unrelated), Is.True, "Untracked source retained");
			Assert.That (File.Exists (outside), Is.True, "Source outside working directory retained");
			task.Synchronize ();
			Assert.That (File.Exists (renamed), Is.True, "Repeated synchronization");
		}

		[Test]
		public void PreservesCaseRenamedRemoteSource ()
		{
			if (OperatingSystem.IsWindows ())
				Assert.Ignore ("Source synchronization runs on the Mac.");

			var directory = Cache.CreateTemporaryDirectory ();
			var project = Path.Combine (directory, "TemplateFx.xcodeproj");
			Directory.CreateDirectory (project);
			var original = Path.Combine (directory, "Original.swift");
			var renamed = Path.Combine (directory, "original.swift");
			File.WriteAllText (original, "source");
			var aliasesOriginal = File.Exists (renamed);
			var task = new ArchiveTask {
				WorkingDirectory = directory,
				ProjectPath = project,
				SourceFileList = Path.Combine (directory, "obj", "xcode-source-files", "TemplateFx.items"),
				CopiedSourceFiles = new [] { original },
			};
			task.Synchronize ();
			File.WriteAllText (renamed, "renamed source");
			task.CopiedSourceFiles = new [] { renamed };
			task.Synchronize ();
			Assert.That (File.ReadAllText (renamed), Is.EqualTo ("renamed source"), "Current source survives a case-only rename");
			Assert.That (File.Exists (original), Is.EqualTo (aliasesOriginal), "Old spelling survives only when the filesystem aliases it");
		}

		[Test]
		public void ProjectPathIsAbsolute ()
		{
			var task = new ArchiveTask {
				ProjectPath = Path.Combine ("Xcode project", "TemplateFx.xcodeproj"),
				WorkingDirectory = "Xcode project",
			};
			var args = task.Arguments ();
			Assert.That (args [0], Is.EqualTo ("-project"), "Project option");
			Assert.That (args [1], Is.EqualTo (Path.GetFullPath (task.ProjectPath)), "Project path must not be relative to the Xcode working directory");
		}
	}
}
