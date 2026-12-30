using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;

using Microsoft.Build.Construction;
using Microsoft.Build.Evaluation;
using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

using NUnit.Framework;

using Xamarin.Tests;
using Xamarin.Utils;

namespace Xamarin.MacDev.Tasks {
	[TestFixture]
	public class CreateBindingResourceTaskTests : TestBase {
		CreateBindingResourcePackage ExecuteTask (string compress, bool symlinks, out string tmpdir)
		{
			tmpdir = Cache.CreateTemporaryDirectory ();
			var task = CreateTask<CreateBindingResourcePackage> ();
			task.Compress = compress;
			task.BindingResourcePath = Path.Combine (tmpdir, "CreateBindingResourceTaskTest");
			task.IntermediateOutputPath = Path.Combine (tmpdir, "IntermediateOutputPath");
			task.NativeReferences = CreateNativeReferences (tmpdir, symlinks);

			var currentDir = Environment.CurrentDirectory;
			try {
				Environment.CurrentDirectory = tmpdir;
				ExecuteTask (task);
			} finally {
				Environment.CurrentDirectory = currentDir;
			}

			return task;
		}

		[Test]
		[TestCase (true, false)]
		[TestCase (false, true)]
		[TestCase (false, false)]
		public void Compressed (bool symlinks, bool useSystemIOCompression)
		{
			var usedSystemIOCompression = Environment.GetEnvironmentVariable ("XAMARIN_USE_SYSTEM_IO_COMPRESSION");
			try {
				Environment.SetEnvironmentVariable ("XAMARIN_USE_SYSTEM_IO_COMPRESSION", useSystemIOCompression ? "1" : null);

				var task = ExecuteTask ("true", symlinks, out var tmpdir);

				var zipFile = task.BindingResourcePath + ".zip";
				Assert.That (zipFile, Does.Exist, "Zip existence");

				var extracted = Path.Combine (tmpdir, "Extracted");
				Extract (zipFile, extracted);
				AssertResourceDirectory (extracted, symlinks);
			} finally {
				Environment.SetEnvironmentVariable ("XAMARIN_USE_SYSTEM_IO_COMPRESSION", usedSystemIOCompression);
			}
		}

		[Test]
		[TestCase (true)]
		[TestCase (false)]
		public void Uncompressed (bool symlinks)
		{
			var task = ExecuteTask ("false", symlinks, out var tmpdir);

			AssertResourceDirectory (task.BindingResourcePath, symlinks);
		}

		[TestCase (null)]
		[TestCase ("Statci")]
		public void InvalidNativeReferenceKind (string kind)
		{
			var tmpdir = Cache.CreateTemporaryDirectory ();
			var library = Path.Combine (tmpdir, "library.a");
			File.WriteAllText (library, "");
			var nativeReference = new TaskItem (library);
			if (kind is not null)
				nativeReference.SetMetadata ("Kind", kind);
			var task = CreateTask<CreateBindingResourcePackage> ();
			task.Compress = "false";
			task.BindingResourcePath = Path.Combine (tmpdir, "Binding.resources");
			task.IntermediateOutputPath = Path.Combine (tmpdir, "obj");
			task.NativeReferences = new ITaskItem [] { nativeReference };

			ExecuteTask (task, expectedErrorCount: 1);

			Assert.That (Engine.Logger.ErrorEvents.Single ().Message, Is.EqualTo ($"Unknown native reference type for '{kind}'."), "Error message");
			Assert.That (Engine.Logger.ErrorEvents.Single ().Code, Is.EqualTo ("MT0051"), "Error code");
			Assert.That (Engine.Logger.ErrorEvents.Single ().File, Is.EqualTo (library), "Error file");
			Assert.That (Directory.Exists (task.BindingResourcePath), Is.False, "No invalid package");
		}

		[Test]
		public void NonexistentNativeReference ()
		{
			var tmpdir = Cache.CreateTemporaryDirectory ();
			var missing = Path.Combine (tmpdir, "Inexistent.framework");
			var nativeReference = new TaskItem (missing);
			nativeReference.SetMetadata ("Kind", "Framework");
			var task = CreateTask<CreateBindingResourcePackage> ();
			task.Compress = "false";
			task.BindingResourcePath = Path.Combine (tmpdir, "Binding.resources");
			task.IntermediateOutputPath = Path.Combine (tmpdir, "obj");
			task.NativeReferences = new ITaskItem [] { nativeReference };

			ExecuteTask (task, expectedErrorCount: 1);

			Assert.That (Engine.Logger.ErrorEvents.Single ().Message, Is.EqualTo ($"The NativeReference item '{missing}' does not exist."), "Error message");
			Assert.That (Engine.Logger.ErrorEvents.Single ().Code, Is.EqualTo ("MT0190"), "Error code");
		}

		[Test]
		[TestCase (true)]
		[TestCase (false)]
		public void Auto (bool symlinks)
		{
			var task = ExecuteTask ("auto", symlinks, out var tmpdir);

			var compressed = true;
			string extracted;
			if (compressed) {
				var zipFile = task.BindingResourcePath + ".zip";
				Assert.That (zipFile, Does.Exist, "Zip existence");

				extracted = Path.Combine (tmpdir, "Extracted");
				Extract (zipFile, extracted);
			} else {
				extracted = task.BindingResourcePath;
			}
			AssertResourceDirectory (extracted, symlinks);
		}

		void Extract (string zipArchive, string targetDirectory)
		{
			var unzipArguments = new List<string> ();
			unzipArguments.Add ("-d");
			unzipArguments.Add (targetDirectory);
			unzipArguments.Add (zipArchive);
			var rv = Execution.RunAsync ("unzip", unzipArguments).Result;
			Assert.That (rv.ExitCode, Is.EqualTo (0), "ExitCode\n" + rv.Output.MergedOutput);
		}

		[Test]
		public void ManagedExtraction ()
		{
			var tmpdir = Cache.CreateTemporaryDirectory ();
			var zip = Path.Combine (tmpdir, "symbols.zip");
			using (var archive = ZipFile.Open (zip, ZipArchiveMode.Create)) {
				foreach (var name in new [] { "Test.dSYM/symbols", "../outside", "../extracted-sibling/outside" }) {
					using var writer = new StreamWriter (archive.CreateEntry (name).Open ());
					writer.Write ("vendor debug symbols");
				}
			}
			var output = Path.Combine (tmpdir, "extracted");
			var previous = Environment.GetEnvironmentVariable ("XAMARIN_USE_SYSTEM_IO_COMPRESSION");
			try {
				Environment.SetEnvironmentVariable ("XAMARIN_USE_SYSTEM_IO_COMPRESSION", "1");
				var task = CreateTask<ResolveNativeReferences> ();
				Assert.That (CompressionHelper.TryDecompress (task, zip, "", output, new List<string> (), null, out var _), Is.True, "Managed extraction");
				Assert.That (File.ReadAllText (Path.Combine (output, "Test.dSYM", "symbols")), Is.EqualTo ("vendor debug symbols"), "Absolute Unix output");
				Assert.That (Path.Combine (tmpdir, "outside"), Does.Not.Exist, "Parent traversal rejected");
				Assert.That (Path.Combine (tmpdir, "extracted-sibling", "outside"), Does.Not.Exist, "Sibling-prefix traversal rejected");
			} finally {
				Environment.SetEnvironmentVariable ("XAMARIN_USE_SYSTEM_IO_COMPRESSION", previous);
			}
		}

		[TestCase (true, false, false, false, false, false, false)]
		[TestCase (true, true, false, false, false, false, false)]
		[TestCase (false, false, false, false, false, false, false)]
		[TestCase (false, true, false, false, false, false, false)]
		[TestCase (false, true, true, false, false, false, false)]
		[TestCase (false, true, false, true, false, false, false)]
		[TestCase (false, true, false, true, true, false, false)]
		[TestCase (false, true, false, true, false, true, false)]
		[TestCase (true, false, false, false, false, false, true)]
		[TestCase (false, false, false, false, false, false, true)]
		public void CopiesDebugSymbols (bool xcframework, bool dynamicLibrary, bool relativePath, bool subdirectory, bool renamed, bool sharedObject, bool extensionOnly)
		{
			var tmpdir = Cache.CreateTemporaryDirectory ();
			var slice = Path.Combine (tmpdir, "Test.xcframework", "ios-arm64");
			var nativeName = dynamicLibrary ? (sharedObject ? "libTest.so" : "libTest.dylib") : "Test.framework";
			var symbolName = nativeName + ".dSYM";
			var framework = Path.Combine (xcframework ? slice : tmpdir, nativeName);
			var symbols = xcframework ? Path.Combine (slice, "dSYMs", symbolName) : framework + ".dSYM";
			var dwarfDirectory = Path.Combine (symbols, "Contents", "Resources", "DWARF");
			Directory.CreateDirectory (dwarfDirectory);
			File.WriteAllText (Path.Combine (symbols, "Contents", "Info.plist"), "vendor plist");
			var dwarf = Path.Combine (dwarfDirectory, "Test");
			File.WriteAllText (dwarf, "vendor debug symbols");
			var outputDirectory = Path.Combine (tmpdir, "output");
			var outputSymbol = Path.Combine (outputDirectory, symbolName, "Contents", "Resources", "DWARF", "Test");

			var root = ProjectRootElement.Create (Engine.ProjectCollection);
			root.AddUsingTask ("Error", "", "Microsoft.Build.Tasks.Core");
			root.AddUsingTask ("RemoveDuplicates", "", "Microsoft.Build.Tasks.Core");
			root.AddProperty ("_TaskAssemblyName", typeof (Ditto).Assembly.Location);
			root.AddProperty ("_PostProcess", "true");
			root.AddProperty ("IsMacEnabled", "true");
			root.AddProperty ("_OutputDsymLocation", outputDirectory + Path.DirectorySeparatorChar);
			root.AddImport (Path.Combine (Configuration.RootPath, "msbuild", "Xamarin.Shared", "Xamarin.Shared.targets"));
			var prepare = root.AddTarget ("_PreparePostProcessing");
			if (!extensionOnly)
				root.AddItem ("NativeReference", framework);
			var bundledLibraryPath = (subdirectory ? "subdir/" : "") + (renamed ? "libRenamed.dylib" : nativeName);
			var nativePath = dynamicLibrary ? "App.app/" + bundledLibraryPath : "App.app/Frameworks/Test.framework/Test";
			if (dynamicLibrary) {
				var sdkTargets = ProjectRootElement.Open (Path.Combine (Configuration.RootPath, "dotnet", "targets", "Xamarin.Shared.Sdk.targets"), Engine.ProjectCollection);
				foreach (var target in sdkTargets.Targets.Where (v => v.Name == "_ComputeDynamicLibrariesToReidentify" || v.Name == "_UpdateWithReidentifiedDynamicLibraries"))
					root.AddTarget (target.Name).DeepCopyFrom (target);
				var properties = root.CreatePropertyGroupElement ();
				root.AppendChild (properties);
				properties.AddProperty ("SdkIsMobile", "true");
				properties.AddProperty ("_IntermediateNativeLibraryDir", Path.Combine (tmpdir, "reidentified"));
				properties.AddProperty ("_MtouchSymbolsList", Path.Combine (tmpdir, "symbols.list"));
				properties.AddProperty ("_CollectItemsForPostProcessingDependsOn", "");
				properties.AddProperty ("_AppBundleName", "App");
				properties.AddProperty ("AppBundleExtension", ".app");
				properties.AddProperty ("IsWatchApp", "true");
				properties.AddProperty ("NoDSymUtil", "true");
				var nativeReference = root.AddItem ("_FileNativeReference", relativePath ? nativeName : framework);
				nativeReference.AddMetadata ("Kind", "Dynamic");
				if (subdirectory)
					nativeReference.AddMetadata ("RelativePath", bundledLibraryPath);
				prepare.DependsOnTargets = "_ComputeDynamicLibrariesToReidentify;_UpdateWithReidentifiedDynamicLibraries;_CollectItemsForPostProcessing";
			} else if (extensionOnly) {
				root.AddItem ("_FrameworksFromAppExtensions", Path.Combine (framework, "Test"));
			} else {
				var item = root.AddItem ("_PostProcessingItem", nativePath);
				item.AddMetadata ("ItemSourcePath", Path.Combine (framework, "Test"));
				item.AddMetadata ("dSYMSourcePath", framework + ".dSYM");
				item.AddMetadata ("NoDSymUtil", "true");
			}
			var generated = root.AddItem ("_GenerateDSymItems", nativePath);
			generated.AddMetadata ("DSymName", dynamicLibrary ? "libTest.dSYM" : symbolName);
			generated.AddMetadata ("dSYMSourcePath", framework + ".dSYM");
			generated.AddMetadata ("ItemSourcePath", dynamicLibrary ? Path.Combine (tmpdir, "reidentified") + "/" + bundledLibraryPath : Path.Combine (framework, "Test"));
			var verify = root.AddTarget ("VerifySymbols");
			verify.DependsOnTargets = "_CollectBindingResourceDebugSymbols;_CopyXCFrameworkDSyms";
			var error = verify.AddTask ("Error");
			error.Condition = $"'@(_BindingResourceDebugSymbols->Count())' != '{(xcframework || extensionOnly ? 0 : 2)}'";
			error.SetParameter ("Text", "Binding resource inputs must include all adjacent debug symbol files.");
			error = verify.AddTask ("Error");
			error.Condition = "'@(_GenerateDSymItems)' != ''";
			error.SetParameter ("Text", "Vendor symbols must not be regenerated.");
			error = verify.AddTask ("Error");
			error.Condition = "'@(FileWrites)' == ''";
			error.SetParameter ("Text", "Copied symbols must be tracked in FileWrites.");
			var writesPath = Path.Combine (tmpdir, "file-writes.txt");
			var writes = verify.AddTask ("WriteLinesToFile");
			writes.SetParameter ("File", writesPath);
			writes.SetParameter ("Lines", "@(FileWrites)");
			writes.SetParameter ("Overwrite", "true");
			var symbolsPath = Path.Combine (tmpdir, "debug-symbols.txt");
			var symbolWrites = verify.AddTask ("WriteLinesToFile");
			symbolWrites.SetParameter ("File", symbolsPath);
			var sharedTargets = ProjectRootElement.Open (Path.Combine (Configuration.RootPath, "msbuild", "Xamarin.Shared", "Xamarin.Shared.targets"), Engine.ProjectCollection);
			var archiveTask = sharedTargets.Targets.Single (v => v.Name == "_CoreArchive").Tasks.Single (v => v.Name == "Archive");
			symbolWrites.SetParameter ("Lines", archiveTask.GetParameter ("DebugSymbols"));
			symbolWrites.SetParameter ("Overwrite", "true");
			root.Save (Path.Combine (tmpdir, "symbols.proj"));
			var project = new Project (root);
			var logger = new Microsoft.Build.Logging.ConsoleLogger (LoggerVerbosity.Minimal);

			Assert.That (project.Build ("VerifySymbols", new [] { logger }), Is.True, "Copy vendor symbols");
			Assert.That (File.ReadAllText (outputSymbol), Is.EqualTo ("vendor debug symbols"), "Copied vendor symbols with NoDSymUtil=true");
			Assert.That (File.ReadAllText (Path.Combine (outputDirectory, symbolName, "Contents", "Info.plist")), Is.EqualTo ("vendor plist"), "Copied vendor plist");

			var lastWrite = File.GetLastWriteTimeUtc (outputSymbol);
			Assert.That (project.Build ("VerifySymbols", new [] { logger }), Is.True, "Unchanged copy");
			Assert.That (File.GetLastWriteTimeUtc (outputSymbol), Is.EqualTo (lastWrite), "Unchanged symbols aren't copied again");
			Assert.That (File.ReadAllLines (writesPath), Does.Contain (outputSymbol), "Unchanged DWARF FileWrites");
			Assert.That (File.ReadAllLines (writesPath), Does.Contain (Path.Combine (outputDirectory, symbolName, "Contents", "Info.plist")), "Unchanged plist FileWrites");

			File.WriteAllText (dwarf, "updated vendor debug symbols");
			File.SetLastWriteTimeUtc (dwarf, File.GetLastWriteTimeUtc (outputSymbol).AddSeconds (2));
			Assert.That (project.Build ("_CopyXCFrameworkDSyms", new [] { logger }), Is.True, "Incremental copy");
			Assert.That (File.ReadAllText (outputSymbol), Is.EqualTo ("updated vendor debug symbols"), "Changed DWARF with unchanged Info.plist");

			File.Delete (outputSymbol);
			Assert.That (project.Build ("_CopyXCFrameworkDSyms", new [] { logger }), Is.True, "Missing output");
			Assert.That (File.ReadAllText (outputSymbol), Is.EqualTo ("updated vendor debug symbols"), "Restore missing DWARF");

			var app = Path.Combine (outputDirectory, "App.app");
			Directory.CreateDirectory (Path.Combine (app, "Frameworks", "Test.framework"));
			if (dynamicLibrary) {
				if (subdirectory)
					Directory.CreateDirectory (Path.Combine (app, "subdir"));
				File.WriteAllText (Path.Combine (app, bundledLibraryPath), "native binary");
			}
			File.WriteAllText (Path.Combine (app, "Info.plist"), @"<plist version=""1.0""><dict>
	<key>CFBundleIdentifier</key><string>com.example.test</string>
	<key>CFBundleName</key><string>App</string>
	<key>CFBundleShortVersionString</key><string>1.0</string>
	<key>CFBundleVersion</key><string>1</string>
</dict></plist>");
			var archive = CreateTask<Archive> ();
			archive.TargetFrameworkMoniker = TargetFramework.DotNet_iOS_String;
			archive.AppBundleDir = new TaskItem (app);
			archive.OutputPath = outputDirectory;
			archive.ProjectName = "App";
			archive.ArchiveDir = Path.Combine (tmpdir, "App.xcarchive");
			archive.DebugSymbols = File.ReadAllLines (symbolsPath).Select (v => new TaskItem (v)).ToArray ();
			ExecuteTask (archive);
			var archivedSymbol = Path.Combine (archive.ArchiveDir, "dSYMs", symbolName, "Contents", "Resources", "DWARF", "Test");
			Assert.That (File.ReadAllText (archivedSymbol), Is.EqualTo ("updated vendor debug symbols"), "Archived vendor symbols");
			var archivedBundle = Path.Combine (archive.ArchiveDir, "dSYMs", symbolName);
			Assert.That (Engine.Logger.MessageEvents.Count (v => v.Message is not null && v.Message.Contains ("/usr/bin/ditto") && v.Message.Contains (archivedBundle)), Is.EqualTo (1), "Archive each symbol bundle once");
		}

		[TestCase (false, false, false, false)]
		[TestCase (true, false, false, false)]
		[TestCase (false, true, false, false)]
		[TestCase (false, false, true, false)]
		[TestCase (true, false, true, false)]
		[TestCase (false, true, true, false)]
		[TestCase (true, true, true, false)]
		[TestCase (true, false, false, true)]
		[TestCase (true, true, false, true)]
		public void MultiRuntimeNativeSymbols (bool xcframework, bool missingSymbols, bool framework, bool extensionlessSymbols)
		{
			var tmpdir = Cache.CreateTemporaryDirectory ();
			var source = Path.Combine (tmpdir, "vendor.c");
			File.WriteAllText (source, "int vendor (void) { return 1; }\n");
			var output = Path.Combine (tmpdir, "output");
			var app = Path.Combine (output, "App.app");
			Directory.CreateDirectory (app);
			var binaryRelativePath = framework ? "Frameworks/Vendor.framework/Vendor" : "libVendor.dylib";
			var appDylib = Path.Combine (app, binaryRelativePath);
			Directory.CreateDirectory (Path.GetDirectoryName (appDylib)!);
			var symbolName = framework ? "Vendor.framework.dSYM" : extensionlessSymbols ? "libVendor.dSYM" : "libVendor.dylib.dSYM";
			var outputSymbolName = missingSymbols && framework ? "Vendor.framework.vendor.dSYM" : missingSymbols && extensionlessSymbols ? "libVendor.dylib.dSYM" : symbolName;
			var libraries = new List<string> ();
			var uuids = new List<string> ();
			var root = ProjectRootElement.Create (Engine.ProjectCollection);
			root.AddUsingTask ("RemoveDuplicates", "", "Microsoft.Build.Tasks.Core");
			root.AddUsingTask ("MergeAppBundles", typeof (MergeAppBundles).Assembly.Location, "");
			root.AddProperty ("_TaskAssemblyName", typeof (Ditto).Assembly.Location);
			root.AddImport (Path.Combine (Configuration.RootPath, "msbuild", "Xamarin.Shared", "Xamarin.Shared.targets"));
			var properties = root.CreatePropertyGroupElement ();
			root.AppendChild (properties);
			properties.AddProperty ("IsMacEnabled", "true");
			properties.AddProperty ("IsWatchApp", "true");
			properties.AddProperty ("_PostProcess", "true");
			properties.AddProperty ("OutputType", "Exe");
			properties.AddProperty ("RuntimeIdentifiers", "osx-arm64;osx-x64");
			properties.AddProperty ("_AppBundleName", "App");
			properties.AddProperty ("AppBundleExtension", ".app");
			properties.AddProperty ("AppBundleDir", app);
			properties.AddProperty ("_AppContainerDir", output + "/");
			properties.AddProperty ("_AppFrameworksRelativePath", "Frameworks/");
			properties.AddProperty ("_SdkDevPath", Configuration.XcodeLocation);
			properties.AddProperty ("_MtouchSymbolsList", "symbols.list");
			properties.AddProperty ("_PrepareForPostProcessingDependsOn", "");
			properties.AddProperty ("_CollectItemsForPostProcessingDependsOn", "_PrepareForPostProcessing");

			string Run (params string [] arguments)
			{
				var result = Execution.RunAsync ("xcrun", arguments).Result;
				Assert.That (result.ExitCode, Is.EqualTo (0), string.Join (" ", arguments) + "\n" + result.Output.MergedOutput);
				return result.Output.MergedOutput;
			}

			string [] Uuids (string file) => Run ("dwarfdump", "--uuid", file).Split ('\n', StringSplitOptions.RemoveEmptyEntries).Select (v => v.Split (' ') [1]).ToArray ();

			foreach (var arch in new [] { "arm64", "x86_64" }) {
				var directory = Path.Combine (tmpdir, arch);
				Directory.CreateDirectory (directory);
				var dylib = Path.Combine (directory, framework ? "Vendor.framework/Vendor" : "libVendor.dylib");
				Directory.CreateDirectory (Path.GetDirectoryName (dylib)!);
				var adjacentSymbols = framework ? Path.GetDirectoryName (dylib) + ".dSYM" : dylib + ".dSYM";
				var symbols = xcframework ? Path.Combine (directory, "dSYMs", symbolName) : adjacentSymbols;
				Run ("clang", "-arch", arch, "-g", "-c", source, "-o", dylib + ".o");
				Run ("clang", "-arch", arch, "-dynamiclib", dylib + ".o", "-o", dylib);
				libraries.Add (dylib);
				if (!missingSymbols || arch == "arm64") {
					Directory.CreateDirectory (Path.GetDirectoryName (symbols)!);
					Run ("dsymutil", dylib, "-o", symbols);
					uuids.AddRange (Uuids (symbols));
				}
				var item = new TaskItem ("App.app/" + binaryRelativePath);
				item.SetMetadata ("Kind", framework ? "Framework" : "Dynamic");
				item.SetMetadata ("ItemSourcePath", dylib);
				item.SetMetadata ("dSYMSourcePath", adjacentSymbols);
				item.SetMetadata ("DSymName", framework ? "Vendor.framework.dSYM" : "libVendor.dSYM");
				var writer = CreateTask<WriteItemsToFile> ();
				writer.File = new TaskItem (Path.Combine (directory, "postprocessing.items"));
				writer.Items = new [] { item };
				writer.ItemName = "_PostProcessingItem";
				writer.IncludeMetadata = true;
				ExecuteTask (writer);
				root.AddItem ("_AssemblyPublishDirectories", directory).AddMetadata ("PostProcessingItemsPath", writer.File.ItemSpec);
			}
			Run ("lipo", "-create", libraries [0], libraries [1], "-output", appDylib);

			var verify = root.AddTarget ("VerifySymbols");
			verify.DependsOnTargets = "_GenerateDSym;_CopyXCFrameworkDSyms";
			var generatedPath = Path.Combine (tmpdir, "generated.txt");
			var generated = verify.AddTask ("WriteLinesToFile");
			generated.SetParameter ("File", generatedPath);
			generated.SetParameter ("Lines", "@(_GenerateDSymItems)");
			generated.SetParameter ("Overwrite", "true");
			var writesPath = Path.Combine (tmpdir, "file-writes.txt");
			var writes = verify.AddTask ("WriteLinesToFile");
			writes.SetParameter ("File", writesPath);
			writes.SetParameter ("Lines", "@(FileWrites)");
			writes.SetParameter ("Overwrite", "true");
			root.Save (Path.Combine (tmpdir, "symbols.proj"));
			var project = new Project (root);
			var logger = new Microsoft.Build.Logging.ConsoleLogger (LoggerVerbosity.Minimal);
			Assert.That (project.Build ("VerifySymbols", new [] { logger }), Is.True, "Copy multi-runtime symbols");
			Assert.That (File.ReadAllLines (generatedPath), Is.EquivalentTo (missingSymbols ? new [] { "App.app/" + binaryRelativePath } : []), "Generate only when vendor coverage is incomplete");
			var outputSymbols = Path.Combine (output, outputSymbolName);
			Assert.That (Uuids (outputSymbols), Is.EquivalentTo (uuids), "Keep every supplied architecture");
			var dwarf = Path.Combine (outputSymbols, "Contents", "Resources", "DWARF", framework ? "Vendor" : "libVendor.dylib");
			var generatedSymbolName = framework ? "Vendor.framework.dSYM" : "libVendor.dSYM";
			var generatedSymbols = Path.Combine (output, generatedSymbolName);
			var mergedUuids = Uuids (appDylib);
			if (missingSymbols)
				Assert.That (Uuids (generatedSymbols), Is.EquivalentTo (mergedUuids), "Preserve generated symbols for uncovered architectures");
			Assert.That (File.ReadAllLines (writesPath), Does.Contain (dwarf), "Merged DWARF FileWrites");
			var lastWrite = File.GetLastWriteTimeUtc (dwarf);
			Assert.That (project.Build ("VerifySymbols", new [] { logger }), Is.True, "Unchanged merge");
			Assert.That (File.GetLastWriteTimeUtc (dwarf), Is.EqualTo (lastWrite), "Unchanged symbols aren't merged again");
			File.Delete (dwarf);
			Assert.That (project.Build ("VerifySymbols", new [] { logger }), Is.True, "Restore missing merged DWARF");
			Assert.That (Uuids (outputSymbols), Is.EquivalentTo (uuids), "Restore every supplied architecture");

			File.WriteAllText (Path.Combine (app, "Info.plist"), @"<plist version=""1.0""><dict>
	<key>CFBundleIdentifier</key><string>com.example.test</string>
	<key>CFBundleName</key><string>App</string>
	<key>CFBundleShortVersionString</key><string>1.0</string>
	<key>CFBundleVersion</key><string>1</string>
</dict></plist>");
			var archive = CreateTask<Archive> ();
			archive.TargetFrameworkMoniker = TargetFramework.DotNet_iOS_String;
			archive.AppBundleDir = new TaskItem (app);
			archive.OutputPath = output;
			archive.ProjectName = "App";
			archive.ArchiveDir = Path.Combine (tmpdir, "App.xcarchive");
			archive.DebugSymbols = (missingSymbols ? new [] { outputSymbols, generatedSymbols } : new [] { outputSymbols }).Select (v => new TaskItem (v)).ToArray ();
			ExecuteTask (archive);
			Assert.That (Uuids (Path.Combine (archive.ArchiveDir, "dSYMs", outputSymbolName)), Is.EquivalentTo (uuids), "Archive every supplied architecture");
			if (missingSymbols)
				Assert.That (Uuids (Path.Combine (archive.ArchiveDir, "dSYMs", generatedSymbolName)), Is.EquivalentTo (mergedUuids), "Archive generated symbols for uncovered architectures");
		}

		[Test]
		public void ExtensionDylibSymbolPaths ()
		{
			var tmpdir = Cache.CreateTemporaryDirectory ();
			var extensionDirectory = Path.Combine (tmpdir, "Extension");
			var symbols = Path.Combine (extensionDirectory, "Native", "libVendor.dylib.dSYM");
			Directory.CreateDirectory (symbols);
			File.WriteAllText (Path.Combine (symbols, "symbols"), "extension vendor symbols");
			var itemsPath = Path.Combine (extensionDirectory, "postprocessing.items");
			var targets = Path.Combine (Configuration.RootPath, "msbuild", "Xamarin.Shared", "Xamarin.Shared.targets");
			var root = ProjectRootElement.Create (Engine.ProjectCollection);
			root.AddUsingTask ("RemoveDuplicates", "", "Microsoft.Build.Tasks.Core");
			root.AddProperty ("_TaskAssemblyName", typeof (GetFullPaths).Assembly.Location);
			root.AddImport (targets);
			var sdkTargets = ProjectRootElement.Open (Path.Combine (Configuration.RootPath, "dotnet", "targets", "Xamarin.Shared.Sdk.targets"), Engine.ProjectCollection);
			foreach (var target in sdkTargets.Targets.Where (v => v.Name == "_ComputeDynamicLibrariesToReidentify" || v.Name == "_UpdateWithReidentifiedDynamicLibraries"))
				root.AddTarget (target.Name).DeepCopyFrom (target);
			var properties = root.CreatePropertyGroupElement ();
			root.AppendChild (properties);
			properties.AddProperty ("IsMacEnabled", "true");
			properties.AddProperty ("IsAppExtension", "true");
			properties.AddProperty ("SdkIsMobile", "true");
			properties.AddProperty ("_AppBundleName", "Extension");
			properties.AddProperty ("AppBundleExtension", ".appex");
			properties.AddProperty ("_IntermediateNativeLibraryDir", Path.Combine (extensionDirectory, "obj"));
			properties.AddProperty ("_MtouchSymbolsList", "symbols.list");
			properties.AddProperty ("_PostProcessingItemPath", itemsPath);
			properties.AddProperty ("_CollectItemsForPostProcessingDependsOn", "_ComputeDynamicLibrariesToReidentify;_UpdateWithReidentifiedDynamicLibraries");
			root.AddItem ("_FileNativeReference", "Native/libVendor.dylib").AddMetadata ("Kind", "Dynamic");
			root.Save (Path.Combine (extensionDirectory, "extension.proj"));
			var extension = new Project (root);
			var currentDirectory = Environment.CurrentDirectory;
			try {
				Environment.CurrentDirectory = extensionDirectory;
				Assert.That (extension.Build ("_StoreCollectedItemsForPostProcessing"), Is.True, "Store extension items");
			} finally {
				Environment.CurrentDirectory = currentDirectory;
			}

			var appDirectory = Path.Combine (tmpdir, "App");
			Directory.CreateDirectory (appDirectory);
			var output = Path.Combine (appDirectory, "output");
			var app = ProjectRootElement.Create (Engine.ProjectCollection);
			app.AddUsingTask ("RemoveDuplicates", "", "Microsoft.Build.Tasks.Core");
			app.AddProperty ("_TaskAssemblyName", typeof (GetFullPaths).Assembly.Location);
			app.AddProperty ("IsMacEnabled", "true");
			app.AddProperty ("_PostProcess", "true");
			app.AddProperty ("_OutputDsymLocation", output + Path.DirectorySeparatorChar);
			app.AddImport (targets);
			var appProperties = app.CreatePropertyGroupElement ();
			app.AppendChild (appProperties);
			appProperties.AddProperty ("_CollectItemsForPostProcessingDependsOn", "");
			appProperties.AddProperty ("_AppBundleName", "App");
			appProperties.AddProperty ("AppBundleExtension", ".app");
			appProperties.AddProperty ("_AppPlugInsRelativePath", "PlugIns/");
			appProperties.AddProperty ("_MtouchSymbolsList", "symbols.list");
			app.AddItem ("_AppExtensionPostProcessingItemsPath", itemsPath);
			var prepare = app.AddTarget ("_PreparePostProcessing");
			prepare.DependsOnTargets = "_CollectItemsForPostProcessing";
			app.Save (Path.Combine (appDirectory, "app.proj"));
			var project = new Project (app);
			try {
				Environment.CurrentDirectory = appDirectory;
				Assert.That (project.Build ("_CopyXCFrameworkDSyms"), Is.True, "Copy extension symbols from the containing project");
			} finally {
				Environment.CurrentDirectory = currentDirectory;
			}
			Assert.That (File.ReadAllText (Path.Combine (output, "libVendor.dylib.dSYM", "symbols")), Is.EqualTo ("extension vendor symbols"), "Original extension symbols");
		}

		[Test]
		public void RelativeDylibWithoutDebugSymbols ()
		{
			var tmpdir = Cache.CreateTemporaryDirectory ();
			var root = ProjectRootElement.Create (Engine.ProjectCollection);
			root.AddProperty ("_TaskAssemblyName", typeof (Ditto).Assembly.Location);
			root.AddProperty ("_PostProcess", "true");
			root.AddProperty ("IsMacEnabled", "true");
			root.AddImport (Path.Combine (Configuration.RootPath, "msbuild", "Xamarin.Shared", "Xamarin.Shared.targets"));
			root.AddTarget ("_PreparePostProcessing");
			root.AddItem ("_PostProcessingItem", "App.app/libTest.dylib").AddMetadata ("dSYMSourcePath", "libTest.dylib.dSYM");
			root.Save (Path.Combine (tmpdir, "symbols.proj"));
			var project = new Project (root);
			var logger = new Microsoft.Build.Logging.ConsoleLogger (LoggerVerbosity.Minimal);
			Assert.That (project.Build ("_CopyXCFrameworkDSyms", new [] { logger }), Is.True, "Optional project-root dylib symbols");
		}

		[TestCase ("Test.framework")]
		[TestCase ("Test.framework/Test")]
		[TestCase ("Test.framework/.")]
		[TestCase ("libTest.dylib")]
		public void DirectDebugSymbolRemoteInputs (string nativeReference)
		{
			var tmpdir = Cache.CreateTemporaryDirectory ();
			var isDylib = nativeReference.EndsWith (".dylib", StringComparison.Ordinal);
			var native = Path.Combine (tmpdir, nativeReference);
			var symbols = Path.Combine (tmpdir, isDylib ? "libTest.dylib.dSYM" : "Test.framework.dSYM");
			var dwarfDirectory = Path.Combine (symbols, "Contents", "Resources", "DWARF");
			Directory.CreateDirectory (dwarfDirectory);
			var dwarf = Path.Combine (dwarfDirectory, "Test");
			File.WriteAllText (dwarf, "vendor debug symbols");
			var plist = Path.Combine (symbols, "Contents", "Info.plist");
			File.WriteAllText (plist, "vendor plist");
			var task = CreateTask<ResolveNativeReferences> ();
			if (isDylib)
				task.NativeReferencesToValidate = new ITaskItem [] { new TaskItem (native) };
			else
				task.NativeReferences = new ITaskItem [] { new TaskItem (native) };
			Assert.That (task.GetAdditionalItemsToBeCopied ().Select (v => v.ItemSpec), Is.SupersetOf (new [] { dwarf, plist }), "Upload adjacent symbols before resolution");
			Directory.Delete (symbols, true);
			Assert.That (task.GetAdditionalItemsToBeCopied (), Is.Empty, "No symbol upload when adjacent symbols are absent");
		}

		[Test]
		public void CompressedFrameworkDebugSymbols ([Values] bool hasSymbols, [Values ("direct", "true", "false")] string compressPackage, [Values] bool directoryEntries)
		{
			var tmpdir = Cache.CreateTemporaryDirectory ();
			var framework = Path.Combine (tmpdir, "Test.framework");
			Directory.CreateDirectory (framework);
			File.WriteAllText (Path.Combine (framework, "Test"), "native binary");
			var inputs = new List<string> { framework };
			if (hasSymbols) {
				var symbols = framework + ".dSYM";
				Directory.CreateDirectory (symbols);
				File.WriteAllText (Path.Combine (symbols, "symbols"), "vendor debug symbols");
				inputs.Add (symbols);
			}
			var resolve = CreateTask<ResolveNativeReferences> ();
			var zip = framework + ".zip";
			Assert.That (CompressionHelper.TryCompress (resolve, zip, inputs, false, tmpdir), Is.True, "Compress framework");
			if (!directoryEntries)
				RemoveZipDirectoryEntries (zip);
			resolve.Architectures = "arm64";
			resolve.FrameworksDirectory = "Frameworks";
			resolve.IntermediateOutputPath = Path.Combine (tmpdir, "resolved");
			resolve.TargetFrameworkMoniker = TargetFramework.DotNet_iOS_String;
			if (compressPackage == "direct") {
				resolve.NativeReferences = new ITaskItem [] { new TaskItem (zip) };
			} else {
				var package = CreateTask<CreateBindingResourcePackage> ();
				package.Compress = compressPackage;
				package.BindingResourcePath = Path.Combine (tmpdir, "Binding.resources");
				package.IntermediateOutputPath = Path.Combine (tmpdir, "obj");
				package.NativeReferences = new ITaskItem [] { new TaskItem (zip) };
				package.NativeReferences [0].SetMetadata ("Kind", "Framework");
				ExecuteTask (package);
				resolve.References = new ITaskItem [] { new TaskItem (Path.Combine (tmpdir, "Binding.dll")) };
			}
			ExecuteTask (resolve);
			Assert.That (resolve.NativeFrameworks, Has.Length.EqualTo (1), "Resolved framework");
			var nativeFrameworks = resolve.NativeFrameworks ?? throw new InvalidOperationException ("No native references were resolved.");
			var extractedSymbols = Path.Combine (Path.GetDirectoryName (nativeFrameworks [0].ItemSpec) + ".dSYM", "symbols");
			if (hasSymbols)
				Assert.That (File.ReadAllText (extractedSymbols), Is.EqualTo ("vendor debug symbols"), "Extracted symbols");
			else
				Assert.That (extractedSymbols, Does.Not.Exist, "Optional symbols");
		}

		[Test]
		public void DebugSymbols ([Values ("true", "false", "auto")] string compress, [Values ("Test.framework", "libTest.dylib", "libTest.a")] string nativeReference)
		{
			var tmpdir = Cache.CreateTemporaryDirectory ();
			var nativePath = Path.Combine (tmpdir, nativeReference);
			if (nativeReference.EndsWith (".framework", StringComparison.Ordinal)) {
				Directory.CreateDirectory (nativePath);
				File.WriteAllText (Path.Combine (nativePath, "Test"), "native binary");
			} else {
				File.WriteAllText (nativePath, "native binary");
			}
			var symbolDirectory = Path.Combine (nativePath + ".dSYM", "Contents", "Resources", "DWARF");
			Directory.CreateDirectory (symbolDirectory);
			var symbolPath = Path.Combine (symbolDirectory, "Test");
			File.WriteAllText (symbolPath, "vendor debug symbols");

			var task = CreateTask<CreateBindingResourcePackage> ();
			task.Compress = compress;
			task.BindingResourcePath = Path.Combine (tmpdir, "Binding.resources");
			task.IntermediateOutputPath = Path.Combine (tmpdir, "obj");
			task.NativeReferences = new ITaskItem [] { new TaskItem (nativePath) };
			task.NativeReferences [0].SetMetadata ("Kind", nativeReference.EndsWith (".framework", StringComparison.Ordinal) ? "Framework" : nativeReference.EndsWith (".dylib", StringComparison.Ordinal) ? "Dynamic" : "Static");
			Assert.That (task.GetAdditionalItemsToBeCopied ().Select (v => v.ItemSpec), Does.Contain (symbolPath), "Remote inputs");
			ExecuteTask (task);

			var resources = task.BindingResourcePath;
			if (compress != "false") {
				resources = Path.Combine (tmpdir, "extracted");
				Extract (task.BindingResourcePath + ".zip", resources);
			}
			var packagedSymbol = Path.Combine (resources, nativeReference + ".dSYM", "Contents", "Resources", "DWARF", "Test");
			Assert.That (File.ReadAllText (packagedSymbol), Is.EqualTo ("vendor debug symbols"), "Packaged symbols");
			Assert.That (File.ReadAllText (Path.Combine (resources, "manifest")), Does.Not.Contain (".dSYM"), "Symbols aren't native references");
			if (compress == "false")
				Assert.That (task.PackagedFiles.Select (v => v.ItemSpec), Does.Contain (packagedSymbol), "FileWrites");

			var resolve = CreateTask<ResolveNativeReferences> ();
			resolve.Architectures = "arm64";
			resolve.FrameworksDirectory = "Frameworks";
			resolve.IntermediateOutputPath = Path.Combine (tmpdir, "resolved");
			resolve.TargetFrameworkMoniker = TargetFramework.DotNet_iOS_String;
			resolve.References = new ITaskItem [] { new TaskItem (Path.Combine (tmpdir, "Binding.dll")) };
			ExecuteTask (resolve);

			Assert.That (resolve.NativeFrameworks, Has.Length.EqualTo (1), "Resolved native references");
			var nativeFrameworks = resolve.NativeFrameworks ?? throw new InvalidOperationException ("No native references were resolved.");
			var library = nativeFrameworks [0].ItemSpec;
			var resolvedSymbols = (nativeReference.EndsWith (".framework", StringComparison.Ordinal) ? Path.GetDirectoryName (library) : library) + ".dSYM";
			var resolvedSymbol = Path.Combine (resolvedSymbols, "Contents", "Resources", "DWARF", "Test");
			Assert.That (File.ReadAllText (resolvedSymbol), Is.EqualTo ("vendor debug symbols"), "Resolved symbols");
			if (compress != "false")
				Assert.That (resolve.TouchedFiles.Select (v => v.ItemSpec), Does.Contain (resolvedSymbol), "Extracted FileWrites");
		}

		[Test]
		public void XCFrameworkDebugSymbols ([Values] bool compressPackage, [Values] bool compressXCFramework, [Values] bool simulator, [Values] bool directoryEntries)
		{
			var tmpdir = Cache.CreateTemporaryDirectory ();
			var xcframework = Path.Combine (tmpdir, "Test.xcframework");
			Directory.CreateDirectory (xcframework);
			File.WriteAllText (Path.Combine (xcframework, "Info.plist"), @"<plist version=""1.0""><dict>
	<key>CFBundlePackageType</key><string>XFWK</string>
	<key>AvailableLibraries</key><array>
		<dict>
			<key>LibraryIdentifier</key><string>ios-arm64</string>
			<key>LibraryPath</key><string>Test.framework</string>
			<key>SupportedPlatform</key><string>ios</string>
			<key>SupportedArchitectures</key><array><string>arm64</string></array>
			<key>DebugSymbolsPath</key><string>dSYMs</string>
		</dict>
		<dict>
			<key>LibraryIdentifier</key><string>ios-arm64-simulator</string>
			<key>LibraryPath</key><string>Test.framework</string>
			<key>SupportedPlatform</key><string>ios</string>
			<key>SupportedPlatformVariant</key><string>simulator</string>
			<key>SupportedArchitectures</key><array><string>arm64</string></array>
			<key>DebugSymbolsPath</key><string>dSYMs</string>
		</dict>
	</array>
</dict></plist>");
			var symbolRelativePath = Path.Combine ("dSYMs", "Test.framework.dSYM", "Contents", "Resources", "DWARF", "Test");
			foreach (var slice in new [] { "ios-arm64", "ios-arm64-simulator" }) {
				var framework = Path.Combine (xcframework, slice, "Test.framework");
				Directory.CreateDirectory (framework);
				File.WriteAllText (Path.Combine (framework, "Test"), slice);
				var symbolDirectory = Path.Combine (xcframework, slice, "dSYMs", "Test.framework.dSYM", "Contents", "Resources", "DWARF");
				Directory.CreateDirectory (symbolDirectory);
				var symbol = Path.Combine (symbolDirectory, "Test");
				File.WriteAllText (symbol, slice + " symbols");
			}

			var package = CreateTask<CreateBindingResourcePackage> ();
			package.Compress = compressPackage ? "true" : "false";
			package.BindingResourcePath = Path.Combine (tmpdir, "Binding.resources");
			package.IntermediateOutputPath = Path.Combine (tmpdir, "obj");
			if (compressXCFramework) {
				Assert.That (CompressionHelper.TryCompress (package, xcframework + ".zip", new [] { xcframework }, false, tmpdir), Is.True, "Compress XCFramework");
				xcframework += ".zip";
				if (!directoryEntries)
					RemoveZipDirectoryEntries (xcframework);
			}
			package.NativeReferences = new ITaskItem [] { new TaskItem (xcframework) };
			package.NativeReferences [0].SetMetadata ("Kind", "Framework");
			ExecuteTask (package);
			if (compressPackage && !directoryEntries)
				RemoveZipDirectoryEntries (package.BindingResourcePath + ".zip");

			var resolve = CreateTask<ResolveNativeReferences> ();
			resolve.Architectures = "arm64";
			resolve.FrameworksDirectory = "Frameworks";
			resolve.IntermediateOutputPath = Path.Combine (tmpdir, "resolved");
			resolve.TargetFrameworkMoniker = TargetFramework.DotNet_iOS_String;
			resolve.SdkIsSimulator = simulator;
			resolve.References = new ITaskItem [] { new TaskItem (Path.Combine (tmpdir, "Binding.dll")) };
			ExecuteTask (resolve);

			Assert.That (resolve.NativeFrameworks, Has.Length.EqualTo (1), "Resolved native references");
			var nativeFrameworks = resolve.NativeFrameworks ?? throw new InvalidOperationException ("No native references were resolved.");
			var sliceDirectory = Path.GetDirectoryName (Path.GetDirectoryName (nativeFrameworks [0].ItemSpec)) ?? throw new InvalidOperationException ("No slice directory.");
			var expectedSlice = simulator ? "ios-arm64-simulator" : "ios-arm64";
			Assert.That (File.ReadAllText (Path.Combine (sliceDirectory, symbolRelativePath)), Is.EqualTo (expectedSlice + " symbols"), "Selected slice symbols");
			if (compressPackage && !compressXCFramework) {
				var otherSlice = simulator ? "ios-arm64" : "ios-arm64-simulator";
				Assert.That (Path.Combine (sliceDirectory, "..", otherSlice), Does.Not.Exist, "Don't extract other slices");
			}
		}

		static void RemoveZipDirectoryEntries (string path)
		{
			using var archive = ZipFile.Open (path, ZipArchiveMode.Update);
			foreach (var entry in archive.Entries.Where (v => v.FullName.EndsWith ("/", StringComparison.Ordinal)).ToArray ())
				entry.Delete ();
		}

		[TestCase ("true", false, false)]
		[TestCase ("false", false, false)]
		[TestCase ("true", true, false)]
		[TestCase ("false", true, false)]
		[TestCase ("true", true, true)]
		[TestCase ("false", true, true)]
		public void PackageFileWrites (string compress, bool xcframework, bool compressedNative)
		{
			var tmpdir = Cache.CreateTemporaryDirectory ();
			var native = Path.Combine (tmpdir, xcframework ? "Test.xcframework" : "libTest.dylib");
			var nativeBinary = xcframework ? Path.Combine (native, "ios-arm64", "Test.framework", "Test") : native;
			if (xcframework)
				Directory.CreateDirectory (Path.Combine (native, "ios-arm64", "Test.framework"));
			File.WriteAllText (nativeBinary, "native binary");
			var symbols = xcframework ? Path.Combine (native, "ios-arm64", "dSYMs", "Test.framework.dSYM", "Contents", "Resources", "DWARF") : native + ".dSYM";
			Directory.CreateDirectory (symbols);
			var symbol = Path.Combine (symbols, "symbols");
			File.WriteAllText (symbol, "vendor debug symbols");
			var nativeArchive = native + ".zip";
			void UpdateNativeArchive ()
			{
				if (File.Exists (nativeArchive))
					File.Delete (nativeArchive);
				using var archive = ZipFile.Open (nativeArchive, ZipArchiveMode.Create);
				foreach (var file in Directory.GetFiles (native, "*", SearchOption.AllDirectories))
					archive.CreateEntryFromFile (file, Path.GetRelativePath (tmpdir, file));
			}
			if (compressedNative)
				UpdateNativeArchive ();
			var resources = Path.Combine (tmpdir, "output", "Binding.resources");
			var writesPath = Path.Combine (tmpdir, "file-writes.txt");
			var root = ProjectRootElement.Create (Engine.ProjectCollection);
			root.AddProperty ("_TaskAssemblyName", typeof (CreateBindingResourcePackage).Assembly.Location);
			root.AddImport (Path.Combine (Configuration.RootPath, "msbuild", "Xamarin.Shared", "Xamarin.Shared.targets"));
			var properties = root.CreatePropertyGroupElement ();
			root.AppendChild (properties);
			properties.AddProperty ("BindingResourcePath", resources);
			properties.AddProperty ("DeviceSpecificIntermediateOutputPath", Path.Combine (tmpdir, "obj"));
			properties.AddProperty ("CompressBindingResourcePackage", compress);
			root.AddItem ("NativeReference", compressedNative ? nativeArchive : native).AddMetadata ("Kind", xcframework ? "Framework" : "Dynamic");
			if (xcframework && !compressedNative)
				root.AddItem ("_FrameworkNativeReference", nativeBinary);
			var sharedTargets = ProjectRootElement.Open (Path.Combine (Configuration.RootPath, "msbuild", "Xamarin.Shared", "Xamarin.Shared.targets"), Engine.ProjectCollection);
			root.AddTarget ("_ExpandNativeReferences").AddItemGroup ().DeepCopyFrom (sharedTargets.Targets.Single (v => v.Name == "_ExpandNativeReferences").ItemGroups.First ());
			var verify = root.AddTarget ("VerifyPackage");
			verify.DependsOnTargets = "_CreateBindingResourcePackage";
			var writes = verify.AddTask ("WriteLinesToFile");
			writes.SetParameter ("File", writesPath);
			writes.SetParameter ("Lines", "@(FileWrites)");
			writes.SetParameter ("Overwrite", "true");
			root.Save (Path.Combine (tmpdir, "package.proj"));
			var project = new Project (root);
			var logger = new Microsoft.Build.Logging.ConsoleLogger (LoggerVerbosity.Minimal);
			Assert.That (project.Build ("VerifyPackage", new [] { logger }), Is.True, "Create package");
			var stamp = File.GetLastWriteTimeUtc (resources + ".stamp");
			Assert.That (project.Build ("VerifyPackage", new [] { logger }), Is.True, "Unchanged package");
			Assert.That (File.GetLastWriteTimeUtc (resources + ".stamp"), Is.EqualTo (stamp), "Package target is up to date");
			var expectedWrites = compress == "true" ? new [] { resources + ".zip" } : Directory.GetFiles (resources, "*", SearchOption.AllDirectories);
			Assert.That (File.ReadAllLines (writesPath), Is.SupersetOf (expectedWrites), "Unchanged package FileWrites");

			File.WriteAllText (symbol, "updated vendor debug symbols");
			if (compressedNative) {
				UpdateNativeArchive ();
				File.SetLastWriteTimeUtc (nativeArchive, stamp.AddSeconds (2));
			} else {
				File.SetLastWriteTimeUtc (symbol, stamp.AddSeconds (2));
			}
			Assert.That (project.Build ("VerifyPackage", new [] { logger }), Is.True, "Changed vendor symbols");
			var packagedDirectory = resources;
			if (compress == "true") {
				packagedDirectory = Path.Combine (tmpdir, "extracted");
				Extract (resources + ".zip", packagedDirectory);
			}
			if (compressedNative) {
				var packagedArchive = Path.Combine (packagedDirectory, Path.GetFileName (nativeArchive));
				packagedDirectory = Path.Combine (tmpdir, "extracted-native");
				Extract (packagedArchive, packagedDirectory);
			}
			var packagedSymbol = Path.Combine (packagedDirectory, Path.GetRelativePath (tmpdir, symbol));
			Assert.That (File.ReadAllText (packagedSymbol), Is.EqualTo ("updated vendor debug symbols"), "Repackaged vendor symbols");
		}

		void AssertResourceDirectory (string directory, bool symlinks)
		{
			var allFiles = Directory.GetFileSystemEntries (directory, "*", SearchOption.AllDirectories).OrderBy (v => v).Select (v => v.Substring (directory.Length + 1)).ToArray ();
			foreach (var file in allFiles)
				Console.WriteLine (file);
			if (symlinks) {
				Assert.That (allFiles.Length, Is.EqualTo (7), "Length");
			} else {
				Assert.That (allFiles.Length, Is.EqualTo (5), "Length");
			}
			Assert.That (File.ReadAllText (Path.Combine (directory, "A.txt")), Is.EqualTo ("ABCDEFGHIJKLMAAA"), "A.txt");
			Assert.That (File.ReadAllText (Path.Combine (directory, "B.txt")), Is.EqualTo ("ABCDEFGHIJKLMBBB"), "B.txt");
			Assert.That (File.ReadAllText (Path.Combine (directory, "C.framework/C.txt")), Is.EqualTo ("ABCDEFGHIJKLMCCC"), "C.txt");
			if (symlinks) {
				var linkToCPath = Path.Combine (directory, "C.framework/LinkToC.txt");
				Assert.That (File.ReadAllText (linkToCPath), Is.EqualTo ("ABCDEFGHIJKLMCCC"), "LinkToC.txt");
				Assert.That (PathUtils.IsSymlink (linkToCPath), Is.True, "LinkToC.txt - IsSymlink");
				Assert.That (PathUtils.GetSymlinkTarget (linkToCPath), Is.EqualTo ("C.txt"), "LinkToC.txt - IsSymlink target");

				var linkToNowherePath = Path.Combine (directory, "C.framework/LinkToNowhere.txt");
				Assert.Throws<FileNotFoundException> (() => File.ReadAllText (linkToNowherePath), "LinkToNowhere.txt");
				Assert.That (PathUtils.GetSymlinkTarget (linkToNowherePath), Is.EqualTo ("Nowhere.txt"), "LinkToNowhere.txt - IsSymlink target");
			}

			var manifest = @"<BindingAssembly>
	<NativeReference Name=""A.txt"">
		<ForceLoad></ForceLoad>
		<Frameworks></Frameworks>
		<IsCxx></IsCxx>
		<Kind>Static</Kind>
		<LinkerFlags></LinkerFlags>
		<LinkWithSwiftSystemLibraries></LinkWithSwiftSystemLibraries>
		<NeedsGccExceptionHandling></NeedsGccExceptionHandling>
		<SmartLink></SmartLink>
		<WeakFrameworks></WeakFrameworks>
	</NativeReference>
	<NativeReference Name=""B.txt"">
		<ForceLoad></ForceLoad>
		<Frameworks></Frameworks>
		<IsCxx></IsCxx>
		<Kind>Dynamic</Kind>
		<LinkerFlags></LinkerFlags>
		<LinkWithSwiftSystemLibraries></LinkWithSwiftSystemLibraries>
		<NeedsGccExceptionHandling></NeedsGccExceptionHandling>
		<SmartLink></SmartLink>
		<WeakFrameworks></WeakFrameworks>
	</NativeReference>
	<NativeReference Name=""C.framework"">
		<ForceLoad></ForceLoad>
		<Frameworks></Frameworks>
		<IsCxx></IsCxx>
		<Kind>Framework</Kind>
		<LinkerFlags></LinkerFlags>
		<LinkWithSwiftSystemLibraries></LinkWithSwiftSystemLibraries>
		<NeedsGccExceptionHandling></NeedsGccExceptionHandling>
		<SmartLink></SmartLink>
		<WeakFrameworks></WeakFrameworks>
	</NativeReference>
</BindingAssembly>";
			Assert.That (File.ReadAllText (Path.Combine (directory, "manifest")), Is.EqualTo (manifest), "Manifest");
		}

		ITaskItem [] CreateNativeReferences (string tmpdir, bool symlinks)
		{
			var rv = new List<ITaskItem> ();

			// Full path
			var fn = Path.Combine (tmpdir, "A.txt");
			File.WriteAllText (fn, "ABCDEFGHIJKLMAAA");
			var item = new TaskItem (fn);
			item.SetMetadata ("Kind", "Static");
			rv.Add (item);

			// Relative path
			fn = Path.Combine (tmpdir, "B.txt");
			File.WriteAllText (fn, "ABCDEFGHIJKLMBBB");
			item = new TaskItem (Path.GetFileName (fn));
			item.SetMetadata ("Kind", "Dynamic");
			rv.Add (item);

			// Directory with symlink
			var dir = Path.Combine (tmpdir, "C.framework");
			Directory.CreateDirectory (dir);
			item = new TaskItem (dir);
			item.SetMetadata ("Kind", "Framework");
			rv.Add (item);
			File.WriteAllText (Path.Combine (dir, "C.txt"), "ABCDEFGHIJKLMCCC");
			if (symlinks) {
				PathUtils.CreateSymlink (Path.Combine (dir, "LinkToC.txt"), "C.txt");
				PathUtils.CreateSymlink (Path.Combine (dir, "LinkToNowhere.txt"), "Nowhere.txt");
			}

			return rv.ToArray ();
		}

	}
}
