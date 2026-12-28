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

using Xamarin.MacDev;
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

		[Test]
		public void NestedArchiveInBindingResourceDirectoryHasArchiveIdentity ()
		{
			var tmpdir = Cache.CreateTemporaryDirectory ();
			var plist = Path.Combine (TestContext.CurrentContext.TestDirectory, "Resources", "xcf-xcode12.2.plist");
			var resources = Directory.CreateDirectory (Path.Combine (tmpdir, "Binding.resources")).FullName;
			var archive = Path.Combine (resources, "Universal.xcframework.zip");
			File.WriteAllText (Path.Combine (resources, "manifest"), "<BindingAssembly><NativeReference Name=\"Universal.xcframework.zip\"><ArchiveIdentity>manifest</ArchiveIdentity></NativeReference></BindingAssembly>");

			CreateArchive ("old binary");
			var lastWriteTime = File.GetLastWriteTimeUtc (archive);
			var oldIdentity = Resolve ("old binary");
			CreateArchive ("longer new binary");
			File.SetLastWriteTimeUtc (archive, lastWriteTime);
			var newIdentity = Resolve ("longer new binary");

			Assert.That (oldIdentity, Does.StartWith (archive + "|"), "Archive path");
			Assert.That (newIdentity, Is.Not.EqualTo (oldIdentity), "A replaced archive changes the identity");

			void CreateArchive (string contents)
			{
				File.Delete (archive);
				using var zip = ZipFile.Open (archive, ZipArchiveMode.Create);
				zip.CreateEntry ("Universal.xcframework/");
				AddEntry ("Universal.xcframework/Info.plist", File.ReadAllText (plist));
				AddEntry ("Universal.xcframework/ios-arm64_x86_64-simulator/Universal.framework/Universal", contents);

				void AddEntry (string path, string text)
				{
					using var writer = new StreamWriter (zip.CreateEntry (path).Open ());
					writer.Write (text);
				}
			}

			string Resolve (string expected)
			{
				var task = CreateTask<ResolveNativeReferences> ();
				task.Architectures = "arm64";
				task.FrameworksDirectory = "Frameworks";
				task.IntermediateOutputPath = Path.Combine (tmpdir, "obj");
				task.References = [new TaskItem (Path.Combine (tmpdir, "Binding.dll"))];
				task.SdkIsSimulator = true;
				task.TargetFrameworkMoniker = TargetFramework.DotNet_iOS_String;

				ExecuteTask (task, expectedErrorCount: 0);

				var reference = task.NativeFrameworks?.Single () ?? throw new InvalidOperationException ("No native framework was resolved.");
				Assert.That (File.ReadAllText (reference.ItemSpec), Is.EqualTo (expected), "Extracted binary");
				return reference.GetMetadata ("ArchiveIdentity");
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
		}

		[Test]
		public void CompressedNativeReferenceRejectsExtractionOutsideIntermediateDirectory ()
		{
			var tmpdir = Cache.CreateTemporaryDirectory ();
			var archive = Path.Combine (tmpdir, "Reference.zip");
			using (var zip = ZipFile.Open (archive, ZipArchiveMode.Create)) {
				using var writer = new StreamWriter (zip.CreateEntry ("../outside.dylib").Open ());
				writer.Write ("must not be extracted");
			}

			var extractionDirectory = Path.Combine (tmpdir, "obj");
			var outsideFile = Path.Combine (tmpdir, "outside.dylib");
			var task = CreateTask<ResolveNativeReferences> ();

			var success = CompressionHelper.TryDecompress (
				task,
				archive,
				"../outside.dylib",
				extractionDirectory,
				[],
				null,
				out _,
				forNativeReference: true
			);

			Assert.That (success, Is.False, "Extraction is rejected");
			Assert.That (File.Exists (outsideFile), Is.False, "No file is written outside the extraction directory");
			Assert.That (Engine.Logger.ErrorEvents, Has.Count.EqualTo (1), "Path-containment error is logged");
		}

		[Test]
		public void CompressedBindingResourcePackageVersionChange ()
		{
			var tmpdir = Cache.CreateTemporaryDirectory ();
			var plist = Path.Combine (TestContext.CurrentContext.TestDirectory, "Resources", "xcf-xcode12.2.plist");
			const string framework = "Universal.xcframework/ios-arm64_x86_64-simulator/Universal.framework";
			var oldDate = new DateTimeOffset (2020, 1, 1, 0, 0, 0, TimeSpan.Zero);
			var newDate = oldDate.AddDays (1);
			var oldBinding = CreatePackage ("1.0", oldDate, "old binary", false);
			var newBinding = CreatePackage ("2.0", newDate, "longer new binary", true);

			Resolve (oldBinding, "old binary");
			var binary = Resolve (newBinding, "longer new binary");
			var frameworkDirectory = Path.GetDirectoryName (binary) ?? throw new InvalidOperationException ("The extracted framework binary has no directory.");
			var header = Path.Combine (frameworkDirectory, "Removed.h");
			Assert.That (File.Exists (header), Is.True, "New version's header");
			binary = Resolve (oldBinding, "old binary");
			Assert.That (File.Exists (Path.Combine (frameworkDirectory, "Removed.h")), Is.False, "Removed header is not left behind");
			Assert.That (File.GetLastWriteTimeUtc (binary), Is.GreaterThan (newDate.UtcDateTime), "Extraction time is visible to downstream build steps");

			var previousExtractionTime = newDate.AddDays (1).UtcDateTime;
			File.SetLastWriteTimeUtc (binary, previousExtractionTime);
			binary = Resolve (oldBinding, "old binary");
			Assert.That (File.GetLastWriteTimeUtc (binary), Is.EqualTo (previousExtractionTime), "Unchanged package is not re-extracted");

			string CreatePackage (string version, DateTimeOffset date, string contents, bool includeHeader)
			{
				var package = Directory.CreateDirectory (Path.Combine (tmpdir, version)).FullName;
				var archive = Path.Combine (package, "Binding.resources.zip");
				CreateArchive (archive, date, contents, includeHeader);
				return Path.Combine (package, "Binding.dll");
			}

			void CreateArchive (string archive, DateTimeOffset date, string contents, bool includeHeader)
			{
				if (File.Exists (archive))
					File.Delete (archive);
				using (var zip = ZipFile.Open (archive, ZipArchiveMode.Create)) {
					AddEntry ("manifest", "<BindingAssembly><NativeReference Name=\"Universal.xcframework\" /></BindingAssembly>");
					AddEntry ("Universal.xcframework/Info.plist", File.ReadAllText (plist));
					zip.CreateEntry (framework + "/");
					AddEntry (framework + "/Universal", contents);
					if (includeHeader)
						AddEntry (framework + "/Removed.h", "new version only");

					void AddEntry (string path, string text)
					{
						var entry = zip.CreateEntry (path);
						entry.LastWriteTime = date;
						using var writer = new StreamWriter (entry.Open ());
						writer.Write (text);
					}
				}
				File.SetLastWriteTimeUtc (archive, date.UtcDateTime);
			}

			string Resolve (string binding, string expected)
			{
				var task = CreateTask<ResolveNativeReferences> ();
				task.Architectures = "arm64";
				task.FrameworksDirectory = "Frameworks";
				task.IntermediateOutputPath = Path.Combine (tmpdir, "obj");
				task.References = [new TaskItem (binding)];
				task.SdkIsSimulator = true;
				task.TargetFrameworkMoniker = TargetFramework.DotNet_iOS_String;

				ExecuteTask (task);

				var path = task.NativeFrameworks?.Single ().ItemSpec ?? throw new InvalidOperationException ("No native framework was resolved.");
				Assert.That (File.ReadAllText (path), Is.EqualTo (expected), binding);
				return path;
			}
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
		public void BadInfoPlist ()
		{
			var plist = new PDictionary ();
			var result = ResolveNativeReferences.TryResolveXCFramework (log, plist, "N/A", TargetFramework.DotNet_iOS_String, false, "x86_64", null, out var frameworkPath);
			Assert.That (result, Is.False, "Invalid Info.plist");
		}
	}
}
