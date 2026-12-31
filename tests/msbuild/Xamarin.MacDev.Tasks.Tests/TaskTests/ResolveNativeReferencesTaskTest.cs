using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading;

using Microsoft.Build.Construction;
using Microsoft.Build.Evaluation;
using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;
using NUnit.Framework;

using Xamarin.Utils;
using Xamarin.Tests;

#nullable enable

namespace Xamarin.MacDev.Tasks.Tests {

	[TestFixture]
	public class ResolveNativeReferencesTaskTest : TestBase {

		TaskLoggingHelper log = new TaskLoggingHelper (new TestEngine (), "ResolveNativeReferences");

		class NativeReferenceLogger : Microsoft.Build.Utilities.Logger {
			public List<BuildWarningEventArgs> Warnings { get; } = [];
			public List<BuildErrorEventArgs> Errors { get; } = [];

			public override void Initialize (IEventSource eventSource)
			{
				eventSource.WarningRaised += (sender, e) => Warnings.Add (e);
				eventSource.ErrorRaised += (sender, e) => Errors.Add (e);
			}
		}

		[TestCase ("XTest.framework", false)]
		[TestCase ("XTest.Framework", true)]
		[TestCase ("XTest.FRAMEWORK", true)]
		[TestCase ("XTest.fRaMeWoRk", true)]
		[TestCase ("XTest.framework/XTest", false)]
		[TestCase ("XTest.Framework/XTest", true)]
		[TestCase ("XTest.FRAMEWORK/XTest", true)]
		[TestCase ("XTest.Framework/.", true)]
		[TestCase ("Foo.zip.Framework/Foo.zip", true)]
		[TestCase ("Foo.zip.framework/Foo.zip", false)]
		[TestCase ("Uppercase.Framework.Name.framework", false)]
		[TestCase ("libtest.a", false)]
		[TestCase ("libtest.dylib", false)]
		public void FrameworkExtension (string reference, bool expectWarning)
		{
			var task = CreateTask<ResolveNativeReferences> ();
			task.TargetFrameworkMoniker = TargetFramework.DotNet_macOS_String;
			task.FrameworksDirectory = "Frameworks";
			task.NativeReferences = new ITaskItem [] { new TaskItem (reference) };

			ExecuteTask (task);

			var warnings = Engine.Logger.WarningsEvents.ToArray ();
			Assert.That (warnings.Length, Is.EqualTo (expectWarning ? 1 : 0), "Warning count");
			if (expectWarning) {
				Assert.That (warnings [0].Message, Does.Contain ("lowercase '.framework'"), "Warning message");
				Assert.That (warnings [0].Code, Does.EndWith ("7200"), "Warning code");
			}
			Assert.That (task.NativeFrameworks, Has.Length.EqualTo (1), "Reference is still processed");
		}

		[TestCase ("XTest.framework/XTest", false, false)]
		[TestCase ("XTest.Framework/XTest", true, false)]
		[TestCase ("XTest.Framework/.", true, false)]
		[TestCase ("XTest.framework/.", false, false)]
		[TestCase ("Foo.zip.Framework/.", true, false)]
		[TestCase ("Foo.zip.framework/.", false, false)]
		[TestCase ("Foo.zip.Framework/Foo.zip", true, false)]
		[TestCase ("Foo.zip.framework/Foo.zip", false, false)]
		[TestCase ("XTest.Framework", true, true)]
		[TestCase ("Foo.zip.Framework", true, true)]
		[TestCase ("Foo.zip.framework", false, true)]
		[TestCase ("libtest.a", false, false)]
		[TestCase ("libtest.dylib", false, false)]
		public void ExpandNativeReferencesFrameworkExtension (string reference, bool expectWarning, bool isDirectory)
		{
			var tmpdir = Cache.CreateTemporaryDirectory ();
			var referencePath = Path.Combine (tmpdir, reference);
			var root = ProjectRootElement.Create (Engine.ProjectCollection);
			var properties = root.AddPropertyGroup ();
			properties.AddProperty ("_TaskAssemblyName", typeof (ResolveNativeReferences).Assembly.Location);
			properties.AddProperty ("IsMacEnabled", "true");
			properties.AddProperty ("TargetArchitectures", "arm64");
			properties.AddProperty ("_AppFrameworksRelativePath", "Frameworks");
			properties.AddProperty ("DeviceSpecificIntermediateOutputPath", Path.Combine (tmpdir, "obj"));
			properties.AddProperty ("_ComputedTargetFrameworkMoniker", TargetFramework.DotNet_macOS_String);
			properties.AddProperty ("_SdkIsSimulator", "false");
			root.AddItem ("NativeReference", referencePath).AddMetadata ("Kind", "Framework");
			root.AddImport (Path.Combine (Configuration.RootPath, "msbuild", "Xamarin.Shared", "Xamarin.Shared.targets"));
			root.AddTarget ("_DetectSdkLocations");
			root.AddTarget ("_ComputeTargetArchitectures");
			root.AddTarget ("_GenerateBundleName");
			var capture = root.AddTarget ("CaptureNativeReferences");
			capture.DependsOnTargets = "_ExpandNativeReferences";
			var write = capture.AddTask ("WriteLinesToFile");
			var output = Path.Combine (tmpdir, "references.txt");
			write.SetParameter ("File", output);
			write.SetParameter ("Lines", "@(_FileNativeReference);@(_FrameworkNativeReference)");
			var project = new Project (root, null, null, Engine.ProjectCollection);
			var logger = new NativeReferenceLogger ();

			Assert.That (project.Build ("CaptureNativeReferences", new [] { logger }), Is.True, string.Join ("\n", logger.Errors.Select (v => v.Message)));

			var warnings = logger.Warnings.Where (v => v.Code == "MT7200").ToArray ();
			Assert.That (warnings.Length, Is.EqualTo (expectWarning ? 1 : 0), "Framework extension warning count");
			if (expectWarning)
				Assert.That (warnings [0].Message, Does.Contain (isDirectory ? referencePath : Path.GetDirectoryName (referencePath)), "Warning identifies the framework");
			var resolved = File.ReadAllLines (output);
			if (isDirectory) {
				var binary = Path.Combine (referencePath, Path.GetFileNameWithoutExtension (referencePath));
				Assert.That (resolved, Is.EqualTo (new [] { binary, binary }), "Directory reference expansion is unchanged");
			} else if (Path.GetExtension (referencePath) == ".zip") {
				Assert.That (resolved, Is.Empty, "Zip-suffixed file classification is unchanged");
			} else {
				Assert.That (resolved, Is.EqualTo (new [] { referencePath }), "File reference is unchanged");
			}
		}

		[TestCase (".framework", false)]
		[TestCase (".Framework", true)]
		[TestCase (".FRAMEWORK", true)]
		public void CompressedFrameworkExtension (string extension, bool expectWarning)
		{
			var tmpdir = Cache.CreateTemporaryDirectory ();
			var name = "XTest" + extension;
			var archive = Path.Combine (tmpdir, name + ".zip");
			using (var zip = ZipFile.Open (archive, ZipArchiveMode.Create)) {
				zip.CreateEntry (name + "/");
				using var writer = new StreamWriter (zip.CreateEntry (name + "/XTest").Open ());
				writer.Write ("fake framework");
			}

			var task = CreateTask<ResolveNativeReferences> ();
			task.TargetFrameworkMoniker = TargetFramework.DotNet_macOS_String;
			task.FrameworksDirectory = "Frameworks";
			task.IntermediateOutputPath = Path.Combine (tmpdir, "obj");
			task.NativeReferences = new ITaskItem [] { new TaskItem (archive) };

			ExecuteTask (task);

			Assert.That (Engine.Logger.WarningsEvents.Count, Is.EqualTo (expectWarning ? 1 : 0), "Warning count");
			Assert.That (task.NativeFrameworks?.Select (v => v.ItemSpec), Is.EqualTo (new [] { Path.Combine (tmpdir, "obj", name + ".zip", name, "XTest") }), "Resolved framework");
			var extractedFile = Path.Combine (tmpdir, "obj", name + ".zip", name, "XTest");
			var stampFile = Path.Combine (tmpdir, "obj", name + ".zip", name + ".stamp");
			Assert.That (task.TouchedFiles.Select (v => v.ItemSpec), Is.EquivalentTo (new [] { stampFile, extractedFile }), "Extracted files and stamp");
			File.SetLastWriteTimeUtc (stampFile, DateTime.UtcNow.AddMinutes (1));
			var stampTime = File.GetLastWriteTimeUtc (stampFile);
			ExecuteTask (task);
			Assert.That (task.TouchedFiles.Select (v => v.ItemSpec), Is.EquivalentTo (new [] { stampFile, extractedFile }), "Cached files and stamp");
			Assert.That (File.GetLastWriteTimeUtc (stampFile), Is.EqualTo (stampTime), "Cached extraction preserves stamp");
		}

		[TestCase (".framework", false)]
		[TestCase (".Framework", true)]
		[TestCase (".FRAMEWORK", true)]
		public void XCFrameworkExtension (string extension, bool expectWarning)
		{
			var engine = new TestEngine ();
			var logger = new TaskLoggingHelper (engine, "ResolveNativeReferences");
			var directory = Path.GetDirectoryName (GetType ().Assembly.Location) ?? throw new InvalidOperationException ("The test assembly has no directory.");
			var path = Path.Combine (directory, "Resources", "xcf-xcode12.2.plist");
			var plist = PDictionary.OpenFile (path);
			var libraries = plist.GetArray ("AvailableLibraries") ?? throw new InvalidOperationException ("The test xcframework has no libraries.");
			foreach (PDictionary library in libraries)
				library ["LibraryPath"] = new PString ("Universal" + extension);

			var result = ResolveNativeReferences.TryResolveXCFramework (logger, plist, "Test.xcframework", TargetFramework.DotNet_macOS_String, false, "arm64", null, out var frameworkPath);

			Assert.That (result, Is.True, "Resolved");
			Assert.That (frameworkPath, Is.EqualTo ($"macos-arm64_x86_64/Universal{extension}/Universal"), "Framework path");
			Assert.That (engine.Logger.WarningsEvents.Count, Is.EqualTo (expectWarning ? 1 : 0), "Warning count");
		}

		[TestCase (false, "Test.framework", false)]
		[TestCase (true, "Test.framework", false)]
		[TestCase (false, "", false)]
		[TestCase (false, "Test.framework", true)]
		public void ExtractedFilesDoNotFollowSymlinks (bool absoluteLink, string resource, bool relativeExtractionPath)
		{
			if (OperatingSystem.IsWindows ())
				Assert.Ignore ("Archive symlinks require unzip.");

			var tmpdir = Cache.CreateTemporaryDirectory ();
			var external = Path.Combine (tmpdir, "external");
			Directory.CreateDirectory (external);
			var sentinel = Path.Combine (external, "sentinel");
			File.WriteAllText (sentinel, "preserve");
			var archive = Path.Combine (tmpdir, "framework.zip");
			using (var zip = ZipFile.Open (archive, ZipArchiveMode.Create)) {
				zip.CreateEntry ("Test.framework/");
				using (var writer = new StreamWriter (zip.CreateEntry ("Test.framework/Versions/A/Test").Open ()))
					writer.Write ("owned");
				foreach (var link in new [] { "Versions/Current", "Test", "Cycle" }) {
					var entry = zip.CreateEntry ("Test.framework/" + link);
					entry.ExternalAttributes = unchecked((int) 0xa1ff0000);
					using var writer = new StreamWriter (entry.Open ());
					writer.Write (link switch {
						"Versions/Current" => "A",
						"Test" => "Versions/Current/Test",
						_ => ".",
					});
				}
			}

			var task = CreateTask<Unzip> ();
			task.ZipFilePath = new TaskItem (archive);
			task.ExtractionPath = relativeExtractionPath ? Path.GetRelativePath (Environment.CurrentDirectory, Path.Combine (tmpdir, "obj")) : Path.Combine (tmpdir, "obj");
			task.Resource = resource;
			var framework = Path.Combine (task.ExtractionPath, "Test.framework");
			Directory.CreateDirectory (framework);
			Directory.CreateSymbolicLink (Path.Combine (framework, "External"), absoluteLink ? external : "../../external");
			var stamp = resource.Length == 0 ? task.ExtractionPath + ".stamp" : Path.Combine (task.ExtractionPath, "Test.framework.stamp");
			var binary = Path.Combine (task.ExtractionPath, "Test.framework/Versions/A/Test");
			var binaryLink = Path.Combine (task.ExtractionPath, "Test.framework/Test");
			for (var i = 0; i < 2; i++) {
				ExecuteTask (task);
				Assert.That (task.TouchedFiles.Select (v => v.ItemSpec), Is.EquivalentTo (new [] { stamp, binary, binaryLink }), $"Files from extraction {i}");
				File.SetLastWriteTimeUtc (stamp, DateTime.UtcNow.AddMinutes (1));
			}
			foreach (var file in task.TouchedFiles)
				File.Delete (file.ItemSpec);
			Assert.That (File.ReadAllText (sentinel), Is.EqualTo ("preserve"), "External file survives per-file cleanup");
		}

		[TestCase ("Alias.framework")]
		[TestCase ("Alias.framework/")]
		[TestCase ("Alias.framework/Inner")]
		[TestCase ("Alias.framework/Inner/")]
		[TestCase ("")]
		public void CachedExtractedResourceThroughSymlinkIsNotTracked (string resource)
		{
			if (OperatingSystem.IsWindows ())
				Assert.Ignore ("Creating directory symlinks requires privileges on Windows.");

			var tmpdir = Cache.CreateTemporaryDirectory ();
			var external = Path.Combine (tmpdir, "external");
			Directory.CreateDirectory (Path.Combine (external, "Inner"));
			var sentinel = Path.Combine (external, "Inner", "sentinel");
			File.WriteAllText (sentinel, "preserve");
			var archive = Path.Combine (tmpdir, "framework.zip");
			using (ZipFile.Open (archive, ZipArchiveMode.Create)) { }
			var extraction = Path.Combine (tmpdir, "obj");
			if (resource.Length == 0) {
				Directory.CreateSymbolicLink (extraction, external);
			} else {
				Directory.CreateDirectory (extraction);
				Directory.CreateSymbolicLink (Path.Combine (extraction, "Alias.framework"), external);
			}
			var stamp = resource.Length == 0 ? extraction + ".stamp" : Path.Combine (extraction, resource.TrimEnd ('/') + ".stamp");
			File.WriteAllText (stamp, "");
			File.SetLastWriteTimeUtc (stamp, DateTime.UtcNow.AddMinutes (1));

			var task = CreateTask<Unzip> ();
			task.ZipFilePath = new TaskItem (archive);
			task.ExtractionPath = extraction;
			task.Resource = resource;
			ExecuteTask (task);

			string [] expected = resource.Length == 0 || resource.TrimEnd ('/') == "Alias.framework" ? new [] { stamp } : [];
			Assert.That (task.TouchedFiles.Select (v => v.ItemSpec), Is.EquivalentTo (expected), "No paths through the symlink are owned");
			Assert.That (File.ReadAllText (sentinel), Is.EqualTo ("preserve"), "External resource remains intact");
		}

		[TestCase (false)]
		[TestCase (true)]
		public void PersistedCleanFilesDoNotFollowSymlinks (bool managedList)
		{
			if (OperatingSystem.IsWindows ())
				Assert.Ignore ("Creating directory symlinks requires privileges on Windows.");

			var tmpdir = Cache.CreateTemporaryDirectory ();
			var obj = Path.Combine (tmpdir, "obj") + Path.DirectorySeparatorChar;
			var output = Path.Combine (tmpdir, "bin") + Path.DirectorySeparatorChar;
			var outputPath = Path.Combine (tmpdir, "output") + Path.DirectorySeparatorChar;
			var external = Path.Combine (tmpdir, "external");
			Directory.CreateDirectory (obj);
			Directory.CreateDirectory (output);
			Directory.CreateDirectory (outputPath);
			Directory.CreateDirectory (external);
			var sentinel = Path.Combine (external, "sentinel");
			File.WriteAllText (sentinel, "preserve");
			Directory.CreateSymbolicLink (Path.Combine (obj, "Alias"), external);
			var ownedFile = Path.Combine (managedList ? obj : outputPath, "owned");
			File.WriteAllText (ownedFile, "owned");
			var ownedLink = Path.Combine (obj, "sentinel-link");
			File.CreateSymbolicLink (ownedLink, sentinel);
			var cleanFile = managedList ? "Test.FileListAbsolute.txt" : "Test.proj.AppleFileListAbsolute.txt";
			File.WriteAllLines (Path.Combine (obj, cleanFile), new [] { ownedFile, ownedLink, Path.Combine (obj, "Alias", "sentinel"), sentinel });

			Engine.ProjectCollection.AddToolset (new Toolset ("Current", Configuration.EvaluateVariable ("DOTNET_SDK_DIR"), Engine.ProjectCollection, null));
			var root = ProjectRootElement.Create (Engine.ProjectCollection);
			root.FullPath = Path.Combine (tmpdir, "Test.proj");
			var properties = root.AddPropertyGroup ();
			properties.AddProperty ("_TaskAssemblyName", typeof (GetOwnedFiles).Assembly.Location);
			properties.AddProperty ("IntermediateOutputPath", obj);
			properties.AddProperty ("OutDir", output);
			properties.AddProperty ("OutputPath", outputPath);
			properties.AddProperty ("CleanFile", "Test.FileListAbsolute.txt");
			root.AddImport ("$(MSBuildToolsPath)/Microsoft.Common.CurrentVersion.targets");
			root.AddImport (Path.Combine (Configuration.RootPath, "msbuild", "Xamarin.Shared", "Xamarin.Shared.targets"));
			var clean = root.AddTarget ("TestClean");
			clean.DependsOnTargets = "CoreClean;_CleanAppleFileWrites";
			var project = new Project (root, null, null, Engine.ProjectCollection);
			var logger = new NativeReferenceLogger ();

			Assert.That (project.Build ("TestClean", new [] { logger }), Is.True, string.Join ("\n", logger.Errors.Select (v => v.Message)));
			Assert.That (File.Exists (ownedFile), Is.False, "Owned output is cleaned");
			Assert.That (new FileInfo (ownedLink).LinkTarget, Is.Null, "Cleanup removes the link, not its target");
			Assert.That (File.ReadAllText (sentinel), Is.EqualTo ("preserve"), "Persisted entries cannot delete external files");
			if (managedList)
				Assert.That (File.ReadAllLines (Path.Combine (obj, cleanFile)), Is.EqualTo (new [] { sentinel }), "Other output directories retain their bookkeeping");
		}

		[TestCase (false)]
		[TestCase (true)]
		public void OwnedFilesRejectLinkedRoots (bool linkedAncestor)
		{
			if (OperatingSystem.IsWindows ())
				Assert.Ignore ("Creating directory symlinks requires privileges on Windows.");

			var tmpdir = Cache.CreateTemporaryDirectory ();
			var external = Path.Combine (tmpdir, "external");
			Directory.CreateDirectory (Path.Combine (external, "nested"));
			var alias = Path.Combine (tmpdir, "alias");
			Directory.CreateSymbolicLink (alias, external);
			var root = linkedAncestor ? Path.Combine (alias, "nested") : alias;
			var file = Path.Combine (root, "sentinel");
			File.WriteAllText (file, "preserve");
			var task = CreateTask<GetOwnedFiles> ();
			task.Directories = [new TaskItem (root)];
			task.Files = [new TaskItem (file)];

			ExecuteTask (task);

			Assert.That (task.OwnedFiles, Is.Empty, "Output roots and their parents cannot redirect cleanup");
			Assert.That (File.ReadAllText (file), Is.EqualTo ("preserve"), "External file remains intact");
		}

		[Test]
		public void OwnedFilesUseProjectDirectoryAndPreserveEscaping ()
		{
			var tmpdir = Cache.CreateTemporaryDirectory ();
			var directory = Path.Combine (tmpdir, "obj", "%2e%2e");
			Directory.CreateDirectory (directory);
			var owned = Path.Combine (directory, "sentinel");
			var sentinel = Path.Combine (tmpdir, "sentinel");
			File.WriteAllText (owned, "owned");
			File.WriteAllText (sentinel, "preserve");
			var root = ProjectRootElement.Create (Engine.ProjectCollection);
			root.FullPath = Path.Combine (tmpdir, "Test.proj");
			root.AddUsingTask ("GetOwnedFiles", typeof (GetOwnedFiles).Assembly.Location, null);
			root.AddUsingTask ("DeleteOwnedFiles", typeof (DeleteOwnedFiles).Assembly.Location, null);
			root.AddItem ("Input", ProjectCollection.Escape (owned));
			var target = root.AddTarget ("TestClean");
			var filter = target.AddTask ("GetOwnedFiles");
			filter.SetParameter ("Directories", "obj");
			filter.SetParameter ("Files", "@(Input)");
			filter.AddOutputItem ("OwnedFiles", "Owned");
			var delete = target.AddTask ("DeleteOwnedFiles");
			delete.SetParameter ("Directories", "obj");
			delete.SetParameter ("Files", "@(Owned)");
			var instance = new Project (root, null, null, Engine.ProjectCollection).CreateProjectInstance ();
			var logger = new NativeReferenceLogger ();

			Assert.That (instance.Build ("TestClean", new [] { logger }), Is.True, string.Join ("\n", logger.Errors.Select (v => v.Message)));
			Assert.That (instance.GetItems ("Owned").Select (v => v.EvaluatedInclude), Is.EqualTo (new [] { owned }), "Filtering preserves the literal item path");
			Assert.That (File.Exists (owned), Is.False, "Output under the project-relative root is cleaned");
			Assert.That (File.ReadAllText (sentinel), Is.EqualTo ("preserve"), "Percent escapes cannot redirect deletion");
		}

		[Test]
		public void OwnedFilesSkipUnreadableParents ()
		{
			if (OperatingSystem.IsWindows ()) {
				Assert.Ignore ("This fixture uses Unix permissions.");
				return;
			}

			var tmpdir = Cache.CreateTemporaryDirectory ();
			var restricted = Path.Combine (tmpdir, "obj", "restricted");
			var directory = Path.Combine (restricted, "nested");
			Directory.CreateDirectory (directory);
			var file = Path.Combine (directory, "sentinel");
			File.WriteAllText (file, "preserve");
			var mode = File.GetUnixFileMode (restricted);
			try {
				File.SetUnixFileMode (restricted, UnixFileMode.None);
				var task = CreateTask<GetOwnedFiles> ();
				task.Directories = [new TaskItem (Path.Combine (tmpdir, "obj"))];
				task.Files = [new TaskItem (file)];
				ExecuteTask (task);
				Assert.That (task.OwnedFiles, Is.Empty, "Unverifiable paths are not owned");
				Assert.That (Engine.Logger.MessageEvents.Select (v => v.Message), Has.Some.Contains ("Could not verify cleanup ownership"), "Inspection failure is reported");
			} finally {
				File.SetUnixFileMode (restricted, mode);
			}
			Assert.That (File.ReadAllText (file), Is.EqualTo ("preserve"), "Unreadable output remains intact");
		}

		// single arch request (subset are fine)
		[TestCase (TargetFramework.DotNet_iOS_String, false, "arm64", "ios-arm64/Universal.framework/Universal")]
		[TestCase (TargetFramework.DotNet_iOS_String, true, "arm64", "ios-arm64_x86_64-simulator/Universal.framework/Universal")]
		[TestCase (TargetFramework.DotNet_iOS_String, true, "x86_64", "ios-arm64_x86_64-simulator/Universal.framework/Universal")] // subset
		[TestCase (TargetFramework.DotNet_MacCatalyst_String, false, "x86_64", "ios-arm64_x86_64-maccatalyst/Universal.framework/Universal")] // subset
		[TestCase (TargetFramework.DotNet_tvOS_String, false, "arm64", "tvos-arm64/Universal.framework/Universal")]
		[TestCase (TargetFramework.DotNet_tvOS_String, true, "arm64", "tvos-arm64_x86_64-simulator/Universal.framework/Universal")]
		[TestCase (TargetFramework.DotNet_tvOS_String, true, "x86_64", "tvos-arm64_x86_64-simulator/Universal.framework/Universal")] // subset
		[TestCase (TargetFramework.DotNet_macOS_String, false, "x86_64", "macos-arm64_x86_64/Universal.framework/Universal")] // subset

		// multiple arch request (all must be present)
		[TestCase (TargetFramework.DotNet_macOS_String, false, "x86_64, arm64", "macos-arm64_x86_64/Universal.framework/Universal")]

		// failure to resolve requested architecture
		[TestCase (TargetFramework.DotNet_iOS_String, true, "i386, x86_64", null)] // i386 not available

		// failure to resolve mismatched variant
		[TestCase (TargetFramework.DotNet_macOS_String, true, "x86_64", null)] // simulator not available on macOS
		public void Xcode12_x (string targetFrameworkMoniker, bool isSimulator, string architecture, string expected)
		{
			// on Xcode 12.2+ you get arm64 for all (iOS, tvOS) simulators
			var path = Path.Combine (Path.GetDirectoryName (GetType ().Assembly.Location)!, "Resources", "xcf-xcode12.2.plist");
			var plist = PDictionary.OpenFile (path);
			var result = ResolveNativeReferences.TryResolveXCFramework (log, plist, "N/A", targetFrameworkMoniker, isSimulator, architecture, null, out var frameworkPath);
			Assert.That (!string.IsNullOrEmpty (expected), Is.EqualTo (result), "result");
			Assert.That (frameworkPath, Is.EqualTo (expected), "frameworkPath");
		}

		[TestCase (TargetFramework.DotNet_iOS_String, false, "ARMv7", "ios-arm64_armv7_armv7s/XTest.framework/XTest")]
		[TestCase (TargetFramework.DotNet_iOS_String, false, "arm64", "ios-arm64_armv7_armv7s/XTest.framework/XTest")]
		[TestCase (TargetFramework.DotNet_iOS_String, true, "x86_64", "ios-i386_x86_64-simulator/XTest.framework/XTest")]
		public void PreXcode12 (string targetFrameworkMoniker, bool isSimulator, string architecture, string expected)
		{
			var path = Path.Combine (Path.GetDirectoryName (GetType ().Assembly.Location)!, "Resources", "xcf-prexcode12.plist");
			var plist = PDictionary.OpenFile (path);
			var result = ResolveNativeReferences.TryResolveXCFramework (log, plist, "N/A", targetFrameworkMoniker, isSimulator, architecture, null, out var frameworkPath);
			Assert.That (!string.IsNullOrEmpty (expected), Is.EqualTo (result), "result");
			Assert.That (frameworkPath, Is.EqualTo (expected), "frameworkPath");
		}

		[TestCase ("xcf-prexcode12.plist", TargetFramework.DotNet_iOS_String, true, "arm64", "ios", "simulator", "i386, x86_64")]
		[TestCase ("xcf-prexcode12.plist", TargetFramework.DotNet_tvOS_String, true, "arm64", "tvos", "simulator", "x86_64")]
		[TestCase ("xcf-prexcode12.plist", TargetFramework.DotNet_iOS_String, false, "x86_64", "ios", "", "arm64, armv7, armv7s")]
		[TestCase ("xcf-prexcode12.plist", TargetFramework.DotNet_macOS_String, false, "arm64", "macos", "", "x86_64")]
		[TestCase ("xcf-xcode12.2.plist", TargetFramework.DotNet_MacCatalyst_String, false, "i386", "ios", "maccatalyst", "arm64, x86_64")]
		[TestCase ("xcf-prexcode12.plist", TargetFramework.DotNet_iOS_String, true, "x86_64, arm64", "ios", "simulator", "i386, x86_64")]
		[SetUICulture ("en-US")]
		public void UnsupportedArchitecture (string plistName, string targetFrameworkMoniker, bool isSimulator, string architectures, string platform, string variant, string supportedArchitectures)
		{
			var path = Path.Combine (AppContext.BaseDirectory, "Resources", plistName);
			var plist = PDictionary.OpenFile (path);
			var engine = new TestEngine ();
			var testLog = new TaskLoggingHelper (engine, "ResolveNativeReferences");
			var xcframeworkPath = "Vendor.xcframework";

			var result = ResolveNativeReferences.TryResolveXCFramework (testLog, plist, xcframeworkPath, targetFrameworkMoniker, isSimulator, architectures, null, out var frameworkPath);

			Assert.That (result, Is.False, "result");
			Assert.That (frameworkPath, Is.Null, "frameworkPath");
			Assert.That (engine.Logger.ErrorEvents, Has.Count.EqualTo (1), "errors");
			Assert.That (engine.Logger.ErrorEvents [0].Message, Is.EqualTo ($"The xcframework '{xcframeworkPath}' does not support the requested architectures '{architectures}' for platform '{platform}' and platform variant '{variant}'. Supported architectures: '{supportedArchitectures}'. Contact the vendor of the xcframework to obtain a version that supports these architectures."), "error message");
		}

		[Test]
		public void NestedCompressedXCFramework ()
		{
			var tmpdir = Cache.CreateTemporaryDirectory ();
			var zipPath = Path.Combine (tmpdir, "Universal.xcframework.zip");
			var plist = Path.Combine (Path.GetDirectoryName (GetType ().Assembly.Location)!, "Resources", "xcf-xcode12.2.plist");
			var binaryPath = "macos-arm64_x86_64/Universal.framework/Universal";
			using (var zip = ZipFile.Open (zipPath, ZipArchiveMode.Create)) {
				zip.CreateEntryFromFile (plist, "Universal.xcframework/Info.plist");
				zip.CreateEntry ("Universal.xcframework/macos-arm64_x86_64/Universal.framework/");
				using var writer = new StreamWriter (zip.CreateEntry ("Universal.xcframework/" + binaryPath).Open ());
				writer.Write ("native framework");
			}
			var package = CreateTask<CreateBindingResourcePackage> ();
			package.BindingResourcePath = Path.Combine (tmpdir, "Binding.resources");
			package.Compress = "true";
			package.IntermediateOutputPath = Path.Combine (tmpdir, "package-obj");
			var nativeReference = new TaskItem (zipPath);
			nativeReference.SetMetadata ("Kind", "Framework");
			package.NativeReferences = new ITaskItem [] { nativeReference };
			ExecuteTask (package);

			var task = CreateTask<ResolveNativeReferences> ();
			task.TargetFrameworkMoniker = TargetFramework.DotNet_macOS_String;
			task.Architectures = "arm64";
			task.FrameworksDirectory = "Frameworks";
			task.IntermediateOutputPath = Path.Combine (tmpdir, "obj");
			task.References = new ITaskItem [] { new TaskItem (Path.Combine (tmpdir, "Binding.dll")) };
			ExecuteTask (task);

			var framework = task.NativeFrameworks?.Single () ?? throw new AssertionException ("No native framework was resolved.");
			Assert.That (File.ReadAllText (framework.ItemSpec), Is.EqualTo ("native framework"), "Framework resolved from nested ZIP");
			Assert.That (task.TouchedFiles.Select (v => v.ItemSpec), Does.Contain (framework.ItemSpec), "Extracted framework tracked for clean");
		}

		[Test]
		public void BadInfoPlist ()
		{
			var plist = new PDictionary ();
			var result = ResolveNativeReferences.TryResolveXCFramework (log, plist, "N/A", TargetFramework.DotNet_iOS_String, false, "x86_64", null, out var frameworkPath);
			Assert.That (result, Is.False, "Invalid Info.plist");
		}
	}
}
