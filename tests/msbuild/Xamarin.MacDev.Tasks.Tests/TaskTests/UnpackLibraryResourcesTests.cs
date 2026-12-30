// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;

using Microsoft.Build.Construction;
using Microsoft.Build.Evaluation;
using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

using Mono.Cecil;

using NUnit.Framework;

using Xamarin;
using Xamarin.Tests;
using Xamarin.Utils;

namespace Xamarin.MacDev.Tasks {
	[TestFixture]
	public class UnpackLibraryResourcesTests : TestBase {

		class ResourceLogger : Microsoft.Build.Utilities.Logger {
			public int UnpackExecutions { get; private set; }
			public string Errors { get; private set; } = "";

			public override void Initialize (IEventSource eventSource)
			{
				eventSource.ErrorRaised += (sender, e) => Errors += e.Message + "\n";
				eventSource.TaskStarted += (sender, e) => {
					if (e.TaskName == "UnpackLibraryResources")
						UnpackExecutions++;
				};
			}
		}

		static string CreateAssemblyWithResource (string directory, string assemblyName, string resourceName, byte [] content)
		{
			var asmPath = Path.Combine (directory, assemblyName + ".dll");
			var assemblyDef = AssemblyDefinition.CreateAssembly (
				new AssemblyNameDefinition (assemblyName, new Version (1, 0, 0, 0)),
				assemblyName,
				ModuleKind.Dll);

			var resource = new EmbeddedResource (resourceName, ManifestResourceAttributes.Public, content);
			assemblyDef.MainModule.Resources.Add (resource);
			assemblyDef.Write (asmPath);

			return asmPath;
		}

		[Test]
		public void PathTraversal_IsRejected ()
		{
			var tmpdir = Cache.CreateTemporaryDirectory ();
			// Resource name "__monotouch_content_.._sEvil.txt" unmangles to "../Evil.txt" (path traversal)
			var assemblyPath = CreateAssemblyWithResource (tmpdir, "TestTraversal", "__monotouch_content_.._sEvil.txt", new byte [] { 0x41 });

			var task = CreateTask<UnpackLibraryResources> ();
			task.Prefix = "monotouch";
			task.IntermediateOutputPath = Path.Combine (tmpdir, "intermediate");
			task.ReferencedLibraries = new [] { new TaskItem (assemblyPath) };
			task.TargetFrameworkDirectory = Array.Empty<TaskItem> ();

			ExecuteTask (task, expectedErrorCount: 1);

			Assert.That (Engine.Logger.ErrorEvents [0].Message, Does.Contain ("would extract to"));
			Assert.That (Engine.Logger.ErrorEvents [0].Message, Does.Contain ("outside"));

			// Verify the file was NOT written outside the target directory
			var escapedPath = Path.Combine (tmpdir, "intermediate", "unpack", "TestTraversal", "Evil.txt");
			Assert.That (File.Exists (escapedPath), Is.False, "File should not have been extracted outside target directory");
		}

		[Test]
		public void ValidResource_IsExtracted ()
		{
			var tmpdir = Cache.CreateTemporaryDirectory ();
			// Resource name "__monotouch_content_sub_sfile.txt" unmangles to "sub/file.txt" (valid path)
			var assemblyPath = CreateAssemblyWithResource (tmpdir, "TestValid", "__monotouch_content_sub_sfile.txt", new byte [] { 0x41 });
			var renamedPath = Path.Combine (tmpdir, "Renamed.dll");
			File.Move (assemblyPath, renamedPath);
			assemblyPath = renamedPath;
			using var assembly = AssemblyDefinition.ReadAssembly (assemblyPath);

			var task = CreateTask<UnpackLibraryResources> ();
			task.Prefix = "monotouch";
			task.IntermediateOutputPath = Path.Combine (tmpdir, "intermediate");
			task.ReferencedLibraries = new [] { new TaskItem (assemblyPath) };
			task.TargetFrameworkDirectory = Array.Empty<TaskItem> ();

			ExecuteTask (task, expectedErrorCount: 0);

			var extractedPath = Path.Combine (tmpdir, "intermediate", "unpack", "Renamed", "content", "sub", "file.txt");
			Assert.That (File.Exists (extractedPath), Is.True, $"File should have been extracted to {extractedPath}");
			Assert.That (task.UnpackedResources, Has.Length.EqualTo (1), "Unpacked resource count");
			Assert.That (task.UnpackedResources [0].GetMetadata ("EmbeddedResourceName"), Is.EqualTo ("__monotouch_content_sub_sfile.txt"), "Embedded resource name");
			Assert.That (task.UnpackedResources [0].GetMetadata ("BundledInAssembly"), Is.EqualTo (assemblyPath), "Source assembly");
			Assert.That (task.UnpackedResources [0].GetMetadata ("BundledInModule"), Is.EqualTo (assembly.MainModule.Mvid.ToString ()), "Source module identity");
		}

		[Test]
		public void OriginalBundleResource_IsMarkedForProcessing ()
		{
			var tmpdir = Cache.CreateTemporaryDirectory ();
			var assemblyPath = CreateAssemblyWithResource (tmpdir, "TestOriginal", "__monotouch_item_BundleResource_image.png", new byte [] { 0x41 });

			var task = CreateTask<UnpackLibraryResources> ();
			task.Prefix = "monotouch";
			task.IntermediateOutputPath = Path.Combine (tmpdir, "intermediate");
			task.ReferencedLibraries = new [] { new TaskItem (assemblyPath) };
			task.TargetFrameworkDirectory = [];

			ExecuteTask (task, expectedErrorCount: 0);

			Assert.That (task.BundleResourcesWithLogicalNames, Has.Length.EqualTo (1), "Bundle resource count");
			Assert.That (task.BundleResourcesWithLogicalNames? [0].GetMetadata ("IsOriginalResource"), Is.EqualTo ("true"), "IsOriginalResource");
		}

		[TestCase (false)]
		[TestCase (true)]
		public void BundleResources_AreCached (bool original)
		{
			var tmpdir = Cache.CreateTemporaryDirectory ();
			var resourceName = original ? "__monotouch_item_BundleResource_sub_sfile.txt" : "__monotouch_content_sub_sfile.txt";
			var assemblyPath = CreateAssemblyWithResource (tmpdir, "TestCache", resourceName, new byte [] { 0x41 });
			var itemsFile = Path.Combine (tmpdir, "resourcestamps", "TestCache.items");
			var assembly = new TaskItem (assemblyPath);
			assembly.SetMetadata ("ItemsFile", itemsFile);

			var task = CreateTask<UnpackLibraryResources> ();
			task.Prefix = "monotouch";
			task.IntermediateOutputPath = Path.Combine (tmpdir, "intermediate");
			task.ReferencedLibraries = [assembly];
			task.TargetFrameworkDirectory = [];
			ExecuteTask (task, expectedErrorCount: 0);

			Assert.That (task.ItemsFiles, Has.Length.EqualTo (1), "Cache file count");
			Assert.That (task.ItemsFiles [0].ItemSpec, Is.EqualTo (itemsFile), "Cache file");

			var read = CreateTask<ReadItemsFromFile> ();
			read.File = [new TaskItem (itemsFile)];
			ExecuteTask (read, expectedErrorCount: 0);

			Assert.That (read.Items, Has.Length.EqualTo (1), "Cached resource count");
			Assert.That (read.Items [0].ItemSpec, Is.EqualTo (task.BundleResourcesWithLogicalNames? [0].ItemSpec), "Resource path");
			Assert.That (read.Items [0].GetMetadata ("LogicalName"), Is.EqualTo (Path.Combine ("sub", "file.txt")), "LogicalName");
			Assert.That (read.Items [0].GetMetadata ("BundledInAssembly"), Is.EqualTo (assemblyPath), "BundledInAssembly");
			Assert.That (read.Items [0].GetMetadata ("EmbeddedResourceName"), Is.EqualTo (resourceName), "EmbeddedResourceName");
			Assert.That (read.Items [0].GetMetadata ("BundledInModule"), Is.EqualTo (task.UnpackedResources [0].GetMetadata ("BundledInModule")), "BundledInModule");
			Assert.That (read.Items [0].GetMetadata ("IsOriginalResource"), Is.EqualTo (original ? "true" : ""), "IsOriginalResource");
		}

		[TestCase (false)]
		[TestCase (true)]
		public void DifferentCompileAndRuntimeModules (bool renameCompileAssembly)
		{
			var platform = ApplePlatform.MacOSX;
			Configuration.IgnoreIfIgnoredPlatform (platform);
			var tmpdir = Cache.CreateTemporaryDirectory ();
			var compileDir = Path.Combine (tmpdir, "compile");
			var runtimeDir = Path.Combine (tmpdir, "runtime");
			var outputDir = Path.Combine (tmpdir, "output");
			var intermediate = Path.Combine (tmpdir, "intermediate");
			Directory.CreateDirectory (compileDir);
			Directory.CreateDirectory (runtimeDir);
			Directory.CreateDirectory (outputDir);
			const string resourceName = "__xammac_item_BundleResource_image.png";
			var compileAssembly = CreateAssemblyWithResource (compileDir, "Library", resourceName, new byte [] { 1 });
			if (renameCompileAssembly) {
				var renamedCompileAssembly = Path.Combine (compileDir, "Renamed.dll");
				File.Move (compileAssembly, renamedCompileAssembly);
				compileAssembly = renamedCompileAssembly;
			}
			var runtimeAssembly = CreateAssemblyWithResource (runtimeDir, "Library", resourceName, new byte [] { 2 });
			var renamedRuntimeAssembly = Path.Combine (runtimeDir, "Renamed.dll");
			File.Copy (runtimeAssembly, renamedRuntimeAssembly);
			var options = Path.Combine (tmpdir, "options.txt");
			var targetFramework = TargetFramework.GetTargetFramework (platform);
			File.WriteAllText (options, $@"AreAnyAssembliesTrimmed=false
PublishTrimmed=false
AssemblyName=Microsoft.macOS.dll
Registrar=dynamic
IntermediateOutputPath={intermediate}
Platform={platform.AsString ()}
PlatformAssembly=Microsoft.macOS.dll
SdkDevPath={Configuration.XcodeLocation}
SdkVersion={Configuration.GetSdkVersion (platform)}
TargetFramework={targetFramework}
XamarinRuntime=NativeAOT
");

			var unpack = CreateTask<UnpackLibraryResources> ();
			unpack.Prefix = "xammac";
			unpack.IntermediateOutputPath = intermediate;
			unpack.ReferencedLibraries = [new TaskItem (compileAssembly)];
			unpack.TargetFrameworkDirectory = [];
			ExecuteTask (unpack);

			var prepare = CreateTask<PrepareAssemblies> ();
			prepare.InputAssemblies = Configuration.GetImplementationAssemblies (platform).Append (runtimeAssembly).Select (v => (ITaskItem) new TaskItem (v)).ToArray ();
			prepare.OptionsFile = new TaskItem (options);
			prepare.OutputDirectory = outputDir;
			prepare.TargetFrameworkMoniker = targetFramework.ToString ();
			prepare.UnpackedResources = unpack.UnpackedResources;
			ExecuteTask (prepare);

			var substitutions = Path.Combine (intermediate, "nativeaot-resource-substitutions.xml");
			Assert.That (XDocument.Load (substitutions).Descendants ("assembly").Where (v => (string?) v.Attribute ("fullname") == "Library"), Is.Empty, "A different runtime module must keep its resource");

			unpack = CreateTask<UnpackLibraryResources> ();
			unpack.Prefix = "xammac";
			unpack.IntermediateOutputPath = intermediate;
			unpack.ReferencedLibraries = [new TaskItem (renamedRuntimeAssembly)];
			unpack.TargetFrameworkDirectory = [];
			ExecuteTask (unpack);
			prepare.UnpackedResources = unpack.UnpackedResources;
			ExecuteTask (prepare);
			Assert.That (XDocument.Load (substitutions).Descendants ("assembly").Single (v => (string?) v.Attribute ("fullname") == "Library").Elements ("resource").Select (v => (string?) v.Attribute ("name")), Is.EquivalentTo (new [] { resourceName }), "The extracted runtime module's resource must be excluded");
		}

		[TestCase (false)]
		[TestCase (true)]
		public void EmptyBundleResourceCache_IsWritten (bool frameworkAssembly)
		{
			var tmpdir = Cache.CreateTemporaryDirectory ();
			var assemblyPath = CreateAssemblyWithResource (tmpdir, "TestEmptyCache", "__monotouch_item_ImageAsset_Images.xcassets_sContents.json", new byte [] { 0x41 });
			var itemsFile = Path.Combine (tmpdir, "resourcestamps", "TestEmptyCache.items");
			var assembly = new TaskItem (assemblyPath);
			assembly.SetMetadata ("ItemsFile", itemsFile);

			var task = CreateTask<UnpackLibraryResources> ();
			task.Prefix = "monotouch";
			task.IntermediateOutputPath = Path.Combine (tmpdir, "intermediate");
			task.ReferencedLibraries = [assembly];
			task.TargetFrameworkDirectory = frameworkAssembly ? [new TaskItem (tmpdir)] : [];
			ExecuteTask (task, expectedErrorCount: 0);

			Assert.That (task.ItemsFiles, Has.Length.EqualTo (1), "Cache file count");
			Assert.That (task.ImageAssets, Has.Length.EqualTo (frameworkAssembly ? 0 : 1), "Image asset count");

			var read = CreateTask<ReadItemsFromFile> ();
			read.File = [new TaskItem (itemsFile)];
			ExecuteTask (read, expectedErrorCount: 0);
			Assert.That (read.Items, Is.Empty, "No bundle resources should be cached");
		}

		[Test]
		public void MissingCache_PreservesOtherLibrariesResources ()
		{
			var tmpdir = Cache.CreateTemporaryDirectory ();
			var intermediate = Path.Combine (tmpdir, "obj") + Path.DirectorySeparatorChar;
			var appBundle = Path.Combine (tmpdir, "Test.app");
			var root = ProjectRootElement.Create (Engine.ProjectCollection);
			var properties = root.AddPropertyGroup ();
			properties.AddProperty ("_TaskAssemblyName", typeof (UnpackLibraryResources).Assembly.Location);
			properties.AddProperty ("DeviceSpecificIntermediateOutputPath", intermediate);
			properties.AddProperty ("_CanOutputAppBundle", "true");
			properties.AddProperty ("IsMacEnabled", "true");
			properties.AddProperty ("_EmbeddedResourcePrefix", "monotouch");
			foreach (var type in new [] { "PartialAppManifest", "AtlasTexture", "ImageAsset", "InterfaceDefinition", "Collada", "CoreMLModel", "SceneKitAsset" })
				properties.AddProperty ($"_Unpacked{type}Cache", Path.Combine (intermediate, type + ".items"));

			var tasksAssembly = typeof (Microsoft.Build.Tasks.Hash).Assembly.Location;
			root.AddUsingTask ("Hash", tasksAssembly, "");
			root.AddUsingTask ("ReadLinesFromFile", tasksAssembly, "");

			foreach (var name in new [] { "A", "B" }) {
				var path = Path.Combine (tmpdir, name + ".dll");
				using var assembly = AssemblyDefinition.CreateAssembly (new AssemblyNameDefinition (name, new Version (1, 0)), name, ModuleKind.Dll);
				foreach (var resource in new [] { $"BundleResource_{name}.txt", $"ImageAsset_{name}.xcassets_sContents.json", $"PartialAppManifest_{name}.plist" })
					assembly.MainModule.Resources.Add (new EmbeddedResource ("__monotouch_item_" + resource, ManifestResourceAttributes.Public, new byte [] { 0x41 }));
				assembly.Write (path);
				root.AddItem ("ReferencePath", path);
			}

			root.AddImport (Path.Combine (Configuration.RootPath, "msbuild", "Xamarin.Shared", "Xamarin.Shared.targets"));
			root.AddTarget ("BuildOnlySettings");
			root.AddTarget ("ResolveReferences");
			root.AddTarget ("_DetectBuildType");
			var capture = root.AddTarget ("CaptureResources");
			capture.DependsOnTargets = "_UnpackLibraryResources;_LoadUnpackedLibraryResources;_LoadUnpackedPartialAppManifests";
			var copy = capture.AddTask ("Copy");
			copy.SetParameter ("SourceFiles", "@(_UnpackedBundleResourceWithLogicalName)");
			copy.SetParameter ("DestinationFolder", appBundle);
			var project = new Project (root, null, null, Engine.ProjectCollection);

			BuildAndAssertResources (true);

			var stamp = Path.Combine (intermediate, "resourcestamps", "A.stamp");
			Assert.That (stamp, Does.Exist, "Stamp retained when deleting its cache");
			File.Delete (Path.Combine (intermediate, "resourcestamps", "A.items"));
			Directory.Delete (appBundle, true);
			BuildAndAssertResources (true);
			Assert.That (Path.Combine (intermediate, "resourcestamps", "A.items"), Does.Exist, "Missing cache regenerated");

			Directory.Delete (appBundle, true);
			BuildAndAssertResources (false);

			void BuildAndAssertResources (bool unpackExpected)
			{
				var instance = project.CreateProjectInstance ();
				var logger = new ResourceLogger ();
				Assert.That (instance.Build ("CaptureResources", new [] { logger }), Is.True, logger.Errors);
				Assert.That (logger.UnpackExecutions, Is.EqualTo (unpackExpected ? 1 : 0), "Unpacking only runs when a cache is missing");
				Assert.That (instance.GetItems ("ImageAsset").Select (v => v.GetMetadataValue ("LogicalName")), Is.EquivalentTo (new [] { Path.Combine ("A.xcassets", "Contents.json"), Path.Combine ("B.xcassets", "Contents.json") }), "Both libraries' image assets");
				Assert.That (instance.GetItems ("PartialAppManifest").Select (v => v.GetMetadataValue ("LogicalName")), Is.EquivalentTo (new [] { "A.plist", "B.plist" }), "Both libraries' partial manifests");
				Assert.That (instance.GetItems ("_UnpackedResources").Select (v => v.GetMetadataValue ("EmbeddedResourceName")), Is.EquivalentTo (new [] {
					"__monotouch_item_BundleResource_A.txt",
					"__monotouch_item_ImageAsset_A.xcassets_sContents.json",
					"__monotouch_item_PartialAppManifest_A.plist",
					"__monotouch_item_BundleResource_B.txt",
					"__monotouch_item_ImageAsset_B.xcassets_sContents.json",
					"__monotouch_item_PartialAppManifest_B.plist",
				}), "Embedded resource names from both libraries");
				Assert.That (File.ReadAllBytes (Path.Combine (appBundle, "A.txt")), Is.EqualTo (new byte [] { 0x41 }), "Library A bundle resource");
				Assert.That (File.ReadAllBytes (Path.Combine (appBundle, "B.txt")), Is.EqualTo (new byte [] { 0x41 }), "Library B bundle resource");
			}
		}
	}
}
