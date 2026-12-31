// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

#nullable enable

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;

using Microsoft.Build.Evaluation;
using Microsoft.Build.Execution;
using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;
using NUnit.Framework;

using Xamarin.Utils;
using Xamarin.Tests;

namespace Xamarin.MacDev.Tasks {
	[TestFixture]
	public class ResolveAppExtensionReferencesTests : TestBase {
		[Test]
		public void CollectPostProcessingItems (
			[Values (ApplePlatform.iOS, ApplePlatform.TVOS, ApplePlatform.MacOSX, ApplePlatform.MacCatalyst)] ApplePlatform platform)
		{
			var directory = Cache.CreateTemporaryDirectory ();
			var desktop = platform == ApplePlatform.MacOSX || platform == ApplePlatform.MacCatalyst;
			var contents = desktop ? "Contents" : "";
			var executableRelativePath = desktop ? "Contents/MacOS/executable" : "executable";
			var extensions = new [] {
				CreateExtension (Path.Combine (directory, "Legacy"), "Legacy", contents, "NSExtension"),
				CreateExtension (Path.Combine (directory, "Modern"), "Modern", contents, "EXAppExtensionAttributes"),
				new TaskItem (Path.Combine (directory, "Service", "Service.xpc")),
			};
			foreach (var extension in extensions) {
				Directory.CreateDirectory (extension.ItemSpec);
				var executable = new TaskItem (Path.Combine (Path.GetFileName (extension.ItemSpec), executableRelativePath));
				executable.SetMetadata ("IsAppExtension", "true");
				executable.SetMetadata ("IsXPCService", extension.ItemSpec.EndsWith (".xpc", StringComparison.Ordinal).ToString ());
				executable.SetMetadata ("NoSymbolStrip", "false");
				executable.SetMetadata ("NoDSymUtil", "false");
				executable.SetMetadata ("DSymName", Path.GetFileName (extension.ItemSpec) + ".dSYM");
				var writer = CreateTask<WriteItemsToFile> ();
				writer.File = new TaskItem (Path.Combine (Path.GetDirectoryName (extension.ItemSpec) ?? throw new InvalidOperationException (), "postprocessing.items"));
				writer.Items = new [] { executable };
				writer.ItemName = "Executable";
				writer.IncludeMetadata = true;
				writer.Overwrite = true;
				ExecuteTask (writer);
			}
			var projectPath = Path.Combine (directory, "Parent.proj");
			new XDocument (new XElement ("Project",
				new XElement ("UsingTask", new XAttribute ("TaskName", "RemoveDuplicates"), new XAttribute ("AssemblyFile", typeof (Microsoft.Build.Tasks.RemoveDuplicates).Assembly.Location)),
				new XElement ("PropertyGroup",
					new XElement ("_TaskAssemblyName", typeof (ResolveAppExtensionReferences).Assembly.Location),
					new XElement ("_ComputedTargetFrameworkMoniker", TargetFramework.GetTargetFramework (platform).ToString ()),
					new XElement ("_PlatformName", platform == ApplePlatform.MacOSX ? "macOS" : platform.ToString ()),
					new XElement ("IsMacEnabled", "true"),
					new XElement ("_AppBundlePath", Path.Combine (directory, "Parent.app")),
					new XElement ("AppBundleDir", Path.Combine (directory, "Parent.app")),
					new XElement ("_AppBundleName", "Parent"),
					new XElement ("AppBundleExtension", ".app"),
					new XElement ("_MtouchSymbolsList", Path.Combine (directory, "symbols")),
					new XElement ("DeviceSpecificIntermediateOutputPath", Path.Combine (directory, "obj") + "/")),
				new XElement ("ItemGroup", extensions.Select (v => new XElement ("_ResolvedAppExtensionReferences", new XAttribute ("Include", v.ItemSpec)))),
				new XElement ("Import", new XAttribute ("Project", Path.Combine (Configuration.SourceRoot, "msbuild/Xamarin.Shared/Xamarin.Shared.targets"))),
				new [] { "_ResolveAppExtensionReferences", "_ResolveWatchAppReferences", "_CompileToNative", "_ParseBundlerArguments", "_ExpandNativeReferences" }
					.Select (v => new XElement ("Target", new XAttribute ("Name", v)))
			)).Save (projectPath);
			using var collection = new ProjectCollection ();
			var project = new ProjectInstance (projectPath, null, null, collection);
			var success = project.Build ("_CollectItemsForPostProcessing", new ILogger [] { Engine.Logger });
			Assert.That (success, Is.True, string.Join (Environment.NewLine, Engine.Logger.ErrorEvents.Select (v => v.Message)));
			var items = project.GetItems ("_PostProcessingItem").Where (v => v.GetMetadataValue ("IsAppExtension") == "true").ToArray ();
			var containers = new [] { "PlugIns", "Extensions", "XPCServices" };
			Assert.That (items.Length, Is.EqualTo (extensions.Length), "Collected extensions");
			for (var i = 0; i < extensions.Length; i++) {
				var bundle = Path.GetFileName (extensions [i].ItemSpec);
				var item = items.Single (v => v.GetMetadataValue ("DSymName") == bundle + ".dSYM");
				Assert.That (item.EvaluatedInclude.Replace ('\\', '/'), Is.EqualTo (Path.Combine ("Parent.app", contents, containers [i], bundle, executableRelativePath)), bundle);
				Assert.That (item.GetMetadataValue ("NoSymbolStrip"), Is.EqualTo ("false"), "Strip " + bundle);
				Assert.That (item.GetMetadataValue ("NoDSymUtil"), Is.EqualTo ("false"), "dSYM " + bundle);
			}
		}

		[Test]
		public void MixedExtensions (
			[Values (ApplePlatform.iOS, ApplePlatform.TVOS, ApplePlatform.MacOSX, ApplePlatform.MacCatalyst)] ApplePlatform platform)
		{
			var directory = Cache.CreateTemporaryDirectory ();
			var contents = platform == ApplePlatform.MacOSX || platform == ApplePlatform.MacCatalyst ? "Contents" : "";
			var task = CreateTask<ResolveAppExtensionReferences> ();
			task.AppBundlePath = Path.Combine (directory, "Container.app");
			task.CopyStampDirectory = Path.Combine (directory, "obj");
			task.TargetFrameworkMoniker = TargetFramework.GetTargetFramework (platform).ToString ();
			task.AppExtensionReferences = new [] {
				CreateExtension (directory, "Legacy", contents, "NSExtension"),
				CreateExtension (directory, "Modern", contents, "EXAppExtensionAttributes"),
				new TaskItem (Path.Combine (directory, "Service.xpc")),
			};
			task.AppExtensionReferences [1].SetMetadata ("IsAdditionalAppExtension", "true");
			Assert.That (task.GetAdditionalItemsToBeCopied ().Select (v => v.ItemSpec),
				Is.EqualTo (new [] { Path.Combine (task.AppExtensionReferences [1].ItemSpec, contents, "Info.plist") }), "Upload only native extension files");

			ExecuteTask (task);
			Assert.That (task.ResolvedAppExtensionReferences.Select (v => v.GetMetadata ("ContainerName")), Is.EqualTo (new [] { "PlugIns", "Extensions", "XPCServices" }));
			for (var i = 0; i < task.AppExtensionReferences.Length; i++) {
				var item = task.ResolvedAppExtensionReferences [i];
				Assert.That (item.ItemSpec, Is.EqualTo (task.AppExtensionReferences [i].ItemSpec), "Source path");
				Assert.That (item.GetMetadata ("BundleRelativePath"), Is.EqualTo (Path.Combine (contents, item.GetMetadata ("ContainerName")) + Path.DirectorySeparatorChar), "Bundle relative path");
				if (i < 2) {
					Assert.That (item.GetMetadata ("CodesignEntitlements"), Is.EqualTo ("custom.entitlements"), "Preserved metadata");
					Assert.That (item.GetMetadata ("ManifestPath"), Is.EqualTo (Path.Combine (item.ItemSpec, contents, "Info.plist")), "Manifest path");
					Assert.That (item.GetMetadata ("OutputFiles"), Is.EqualTo (Path.Combine (task.AppBundlePath, contents, item.GetMetadata ("ContainerName"), Path.GetFileName (item.ItemSpec), contents, "Info.plist")), "Output files");
				}
			}
		}

		[TestCase ("missing")]
		[TestCase ("unreadable")]
		[TestCase ("neither")]
		[TestCase ("both")]
		[TestCase ("wrong-type")]
		public void InvalidManifest (string kind)
		{
			var directory = Cache.CreateTemporaryDirectory ();
			var item = CreateExtension (directory, "Invalid", "", "NSExtension");
			var path = Path.Combine (item.ItemSpec, "Info.plist");
			var plist = new PDictionary ();
			switch (kind) {
			case "missing":
				File.Delete (path);
				break;
			case "unreadable":
				File.WriteAllText (path, "not a plist");
				break;
			case "both":
				plist ["NSExtension"] = new PDictionary ();
				plist ["EXAppExtensionAttributes"] = new PDictionary ();
				plist.Save (path);
				break;
			case "wrong-type":
				plist ["NSExtension"] = "not a dictionary";
				plist.Save (path);
				break;
			default:
				plist.Save (path);
				break;
			}

			var task = CreateTask<ResolveAppExtensionReferences> ();
			task.TargetFrameworkMoniker = TargetFramework.GetTargetFramework (ApplePlatform.iOS).ToString ();
			task.CopyStampDirectory = Path.Combine (directory, "obj");
			task.AppExtensionReferences = new [] { item };
			ExecuteTask (task, expectedErrorCount: 1);
			Assert.That (task.ResolvedAppExtensionReferences, Is.Empty);
			Assert.That (Engine.Logger.ErrorEvents [0].Message, Does.Contain (path), "Error identifies the manifest");
			if (kind != "missing" && kind != "unreadable")
				Assert.That (Engine.Logger.ErrorEvents [0].Code, Is.EqualTo ("MT7236"), "Error code");
		}

		[TestCase (ApplePlatform.iOS, false)]
		[TestCase (ApplePlatform.MacOSX, false)]
		[TestCase (ApplePlatform.MacOSX, true)]
		public void CopyAndSignTargets (ApplePlatform platform, bool merged)
		{
			if (!OperatingSystem.IsMacOS ())
				Assert.Ignore ("Copying app extensions requires ditto on macOS.");

			var directory = Cache.CreateTemporaryDirectory ();
			var contents = platform == ApplePlatform.MacOSX ? "Contents" : "";
			var legacy = CreateExtension (Path.Combine (directory, "Legacy", "build"), "Legacy", contents, "NSExtension");
			var modern = CreateExtension (Path.Combine (directory, "Modern", "build"), "Modern", contents, "NSExtension");
			if (platform == ApplePlatform.MacOSX) {
				CreateExecutable (legacy.ItemSpec, "Legacy", "XPC!");
				CreateExecutable (modern.ItemSpec, "Modern", "XPC!");
			}
			var headers = Path.Combine (modern.ItemSpec, contents, "Frameworks", "Native.framework", "Headers");
			Directory.CreateDirectory (headers);
			File.WriteAllText (Path.Combine (headers, "Native.h"), "header");
			var project = Path.Combine (directory, "Placement.proj");
			var projectXml = XElement.Parse ("""
				<Project>
				  <PropertyGroup>
				    <_ComputedTargetFrameworkMoniker>.NETCoreApp,Version=v11.0,Profile=$(TestPlatform)</_ComputedTargetFrameworkMoniker>
				  </PropertyGroup>
				  <Import Project="$(Repo)/msbuild/Xamarin.Shared/Xamarin.Shared.targets" />
				  <UsingTask Runtime="$(_TaskRuntime)" TaskName="Xamarin.MacDev.Tasks.MergeAppBundles" AssemblyFile="$(_TaskAssemblyName)" />
				  <ItemGroup>
				    <AdditionalAppExtensions Include="$(MSBuildThisFileDirectory)Legacy" Condition="'$(RemoveLegacy)' != 'true'">
				      <Name>Legacy</Name>
				      <BuildOutput>build</BuildOutput>
				      <CodesignEntitlements>legacy.entitlements</CodesignEntitlements>
				    </AdditionalAppExtensions>
				    <AdditionalAppExtensions Include="$(MSBuildThisFileDirectory)Modern" Condition="'$(RemoveModern)' != 'true'">
				      <Name>Modern</Name>
				      <BuildOutput>build</BuildOutput>
				      <CodesignEntitlements>modern.entitlements</CodesignEntitlements>
				    </AdditionalAppExtensions>
				  </ItemGroup>
				  <Target Name="_ResolveAppExtensionReferences" />
				  <Target Name="_DetectSigningIdentity" />
				  <Target Name="_GenerateBundleName" />
				  <Target Name="Restore" />
				  <Target Name="_PostProcessAppBundle" DependsOnTargets="_NativeStripFiles" />
				  <Target Name="_PreparePostProcessing">
				    <ItemGroup Condition="'$(_PostProcess)' == 'true'">
				      <_NativeStripItems Include="Container.app/Contents/Extensions/Modern.appex/Contents/MacOS/strip-me" Condition="Exists('$(_AppContainerDir)Container.app/Contents/Extensions/Modern.appex/Contents/MacOS/strip-me')">
				        <StripStampFile>$(DeviceSpecificIntermediateOutputPath)strip/Container.app/Contents/Extensions/Modern.appex/Contents/MacOS/strip-me</StripStampFile>
				      </_NativeStripItems>
				    </ItemGroup>
				  </Target>
				  <Target Name="_RunRidSpecificBuild">
				    <ItemGroup>
				      <_AssemblyPublishDirectories Include="$(MergeInput)" />
				      <_AssemblyPublishDirectories>
				        <SpecificSubDirectory>%(Filename)</SpecificSubDirectory>
				      </_AssemblyPublishDirectories>
				      <_AssemblyPublishInputs Include="%(_AssemblyPublishDirectories.Identity)/**/*" />
				    </ItemGroup>
				  </Target>
				  <Target Name="Check" DependsOnTargets="$(CreateAppBundleDependsOn);_CollectAdditionalAppExtensionCodesigningData;_StripFrameworkHeaders;_RegisterEmbeddedAppExtensionFileWrites">
				    <WriteItemsToFile File="$(MSBuildThisFileDirectory)signing.items" ItemName="Bundle" Items="@(_CodesignBundle)" IncludeMetadata="true" Overwrite="true" />
				    <WriteItemsToFile File="$(MSBuildThisFileDirectory)writes.items" ItemName="File" Items="@(FileWrites)" Overwrite="true" />
				  </Target>
				  <Target Name="CheckLibrary" DependsOnTargets="_RegisterEmbeddedAppExtensionFileWrites">
				    <WriteItemsToFile File="$(MSBuildThisFileDirectory)writes.items" ItemName="File" Items="@(FileWrites)" Overwrite="true" />
				  </Target>
				</Project>
				""");
			var sdkTargets = XElement.Load (Path.Combine (Configuration.SourceRoot, "dotnet", "targets", "Xamarin.Shared.Sdk.targets"));
			var sdkNs = sdkTargets.Name.Namespace;
			var mergeTarget = new XElement (sdkTargets.Elements (sdkNs + "Target").Single (v => (string?) v.Attribute ("Name") == "_CreateMergedAppBundle"));
			foreach (var element in mergeTarget.DescendantsAndSelf ())
				element.Name = element.Name.LocalName;
			projectXml.Add (mergeTarget);
			var mergeDependencies = sdkTargets.Descendants (sdkNs + "CreateAppBundleDependsOn").Single (v => (string?) v.Attribute ("Condition") == "'$(RuntimeIdentifiers)' != ''").Value;
			projectXml.Add (new XElement ("PropertyGroup",
				new XElement ("CreateAppBundleDependsOn", new XAttribute ("Condition", "'$(MergeInput)' == ''"), "_CopyAppExtensionsToBundle"),
				new XElement ("CreateAppBundleDependsOn", new XAttribute ("Condition", "'$(MergeInput)' != ''"), mergeDependencies)));
			projectXml.Save (project);
			var app = Path.Combine (directory, "Container.app");
			var properties = new Dictionary<string, string> {
				{ "Repo", Configuration.SourceRoot },
				{ "_TaskAssemblyName", typeof (ResolveAppExtensionReferences).Assembly.Location },
				{ "_TaskRuntime", "NET" },
				{ "IsMacEnabled", "true" },
				{ "_CanOutputAppBundle", "true" },
				{ "TestPlatform", platform == ApplePlatform.MacOSX ? "macos" : "ios" },
				{ "_AppBundleName", "Container" },
				{ "AppBundleExtension", ".app" },
				{ "_AppBundlePath", app + Path.DirectorySeparatorChar },
				{ "AppBundleDir", app },
				{ "StripFrameworkHeaders", "true" },
				{ "_SdkDevPath", Configuration.XcodeLocation },
				{ "_AppContainerDir", directory + Path.DirectorySeparatorChar },
				{ "StripPath", Path.Combine (Configuration.XcodeLocation, "Toolchains", "XcodeDefault.xctoolchain", "usr", "bin", "strip") },
				{ "_AppExtensionRoot", Path.Combine (app, contents) + Path.DirectorySeparatorChar },
				{ "_AppCodeSignatureRelativePath", string.IsNullOrEmpty (contents) ? "" : contents + Path.DirectorySeparatorChar },
				{ "DeviceSpecificIntermediateOutputPath", Path.Combine (directory, "obj") + Path.DirectorySeparatorChar },
			};
			void Build ()
			{
				if (merged) {
					var inputs = new List<string> ();
					foreach (var architecture in new [] { "arm64e", "x86_64" }) {
						var innerApp = Path.Combine (directory, $"Inner-{architecture}.app");
						var innerProperties = new Dictionary<string, string> (properties) {
							["AppBundleDir"] = innerApp,
							["_AppBundlePath"] = innerApp + Path.DirectorySeparatorChar,
							["_AppExtensionRoot"] = Path.Combine (innerApp, contents) + Path.DirectorySeparatorChar,
							["DeviceSpecificIntermediateOutputPath"] = Path.Combine (directory, "obj", architecture) + Path.DirectorySeparatorChar,
						};
						innerProperties.Remove ("MergeInput");
						innerProperties.Remove ("_PostProcess");
						DotNet.AssertBuild (project, innerProperties, target: "Check");
						foreach (var executable in Directory.GetFiles (innerApp, "*", SearchOption.AllDirectories).Where (v => Path.GetFileName (Path.GetDirectoryName (v)) == "MacOS")) {
							if (MachO.Read (executable).Count () > 1)
								Assert.That (ExecutionHelper.Execute ("/usr/bin/lipo", new [] { "/usr/bin/true", "-thin", architecture, "-output", executable }, out var output), Is.EqualTo (0), output.ToString ());
						}
						inputs.Add (innerApp);
					}
					properties ["MergeInput"] = string.Join (";", inputs);
				}
				DotNet.AssertBuild (project, properties, target: "Check");
				if (merged && !properties.ContainsKey ("RemoveModern")) {
					var container = PDictionary.OpenFile (Path.Combine (modern.ItemSpec, contents, "Info.plist")).ContainsKey ("NSExtension") ? "PlugIns" : "Extensions";
					var executable = Path.Combine (app, contents, container, "Modern.appex", contents, "MacOS", "Modern");
					Assert.That (executable, Does.Exist, "Merged extension executable");
					Assert.That (MachO.Read (executable).Count (), Is.EqualTo (2), "Merged extension architecture count");
					Assert.That (ExecutionHelper.Execute ("/usr/bin/lipo", new [] { "-archs", executable }, out var output), Is.EqualTo (0), output.ToString ());
					Assert.That (output.ToString ().Trim ().Split (' '), Is.EquivalentTo (new [] { "arm64e", "x86_64" }), "Merged extension architectures");
				}
			}
			Build ();
			var legacyCopy = Path.Combine (app, contents, "PlugIns", "Legacy.appex");
			var modernCopy = Path.Combine (app, contents, "PlugIns", "Modern.appex");
			Assert.That (legacyCopy, Does.Exist, "Legacy copy");
			Assert.That (modernCopy, Does.Exist, "Initial modern copy");

			var manifest = PDictionary.OpenFile (Path.Combine (modern.ItemSpec, contents, "Info.plist"));
			manifest.Remove ("NSExtension");
			manifest ["EXAppExtensionAttributes"] = new PDictionary ();
			manifest.Save (Path.Combine (modern.ItemSpec, contents, "Info.plist"));
			Build ();
			Assert.That (modernCopy, Does.Not.Exist, "Old container cleaned");
			modernCopy = Path.Combine (app, contents, "Extensions", "Modern.appex");
			var copiedManifest = Path.Combine (modernCopy, contents, "Info.plist");
			Assert.That (copiedManifest, Does.Exist, "New container");
			var timestamp = File.GetLastWriteTimeUtc (copiedManifest);
			Build ();
			Assert.That (File.GetLastWriteTimeUtc (copiedManifest), Is.EqualTo (timestamp), "No-op build must not copy again");
			Assert.That (Path.Combine (modernCopy, contents, "Frameworks", "Native.framework", "Headers"), Does.Not.Exist, "Framework headers stripped");
			var oldModernCopy = Path.Combine (app, contents, "PlugIns", "Modern.appex");
			Directory.CreateDirectory (oldModernCopy);
			File.Copy (copiedManifest, Path.Combine (oldModernCopy, "Info.plist"));
			File.Delete (Path.Combine (directory, "obj", "embedded-app-extensions.items"));
			Build ();
			Assert.That (oldModernCopy, Does.Not.Exist, "Wrong placement from an older SDK cleaned without a tracking file");

			var reader = CreateTask<ReadItemsFromFile> ();
			reader.File = new [] { new TaskItem (Path.Combine (directory, "signing.items")) };
			ExecuteTask (reader);
			Assert.That (reader.Items.Select (v => v.ItemSpec.Replace ('\\', '/')), Is.EqualTo (new [] {
				Path.Combine ("Container.app", contents, "PlugIns", "Legacy.appex"),
				Path.Combine ("Container.app", contents, "Extensions", "Modern.appex"),
			}), "Signing paths match placement");
			Assert.That (reader.Items.Select (v => v.GetMetadata ("CodesignEntitlements")), Is.EqualTo (new [] { "legacy.entitlements", "modern.entitlements" }));
			Assert.That (reader.Items.Select (v => v.GetMetadata ("InputFiles")), Is.All.Empty, "Signing data excludes copy inputs");
			reader.File = new [] { new TaskItem (Path.Combine (directory, "writes.items")) };
			reader.Items = [];
			ExecuteTask (reader);
			Assert.That (reader.Items.Select (v => v.ItemSpec), Does.Contain (copiedManifest), "FileWrites contains concrete copied paths");
			Assert.That (reader.Items.Select (v => v.ItemSpec), Has.None.Contains ("*"), "FileWrites expands wildcards");

			if (!merged) {
				File.Delete (copiedManifest);
				Build ();
				Assert.That (copiedManifest, Does.Exist, "Missing output restored");
			}

			var sourcePayload = Path.Combine (modern.ItemSpec, contents, "payload");
			File.WriteAllText (sourcePayload, "initial");
			Build ();
			var copiedPayload = Path.Combine (modernCopy, contents, "payload");
			File.WriteAllText (sourcePayload, "updated");
			Configuration.Touch (sourcePayload);
			Build ();
			Assert.That (File.ReadAllText (copiedPayload), Is.EqualTo ("updated"), "Changed source recopied");
			File.Delete (sourcePayload);
			Build ();
			Assert.That (copiedPayload, Does.Not.Exist, "Removed source file cleaned");
			timestamp = File.GetLastWriteTimeUtc (copiedManifest);
			Build ();
			Assert.That (File.GetLastWriteTimeUtc (copiedManifest), Is.EqualTo (timestamp), "No-op build after removal must not merge again");

			if (!merged) {
				var resources = Path.Combine (modern.ItemSpec, contents, "ResourceVersions");
				foreach (var version in new [] { "first", "second" }) {
					Directory.CreateDirectory (Path.Combine (resources, version));
					var resource = Path.Combine (resources, version, "value");
					File.WriteAllText (resource, version);
					File.SetLastWriteTimeUtc (resource, DateTime.UtcNow.AddDays (-1));
				}
				var resourceLink = Path.Combine (modern.ItemSpec, contents, "CurrentResources");
				Directory.CreateSymbolicLink (resourceLink, "ResourceVersions/first");
				Build ();
				var copiedLink = Path.Combine (modernCopy, contents, "CurrentResources");
				Assert.That (File.ReadAllText (Path.Combine (copiedLink, "value")), Is.EqualTo ("first"));
				Directory.Delete (resourceLink);
				Directory.CreateSymbolicLink (resourceLink, "ResourceVersions/second");
				Build ();
				Assert.That (new DirectoryInfo (copiedLink).LinkTarget, Is.EqualTo ("ResourceVersions/second"), "Retargeted directory link recopied");
				Assert.That (File.ReadAllText (Path.Combine (copiedLink, "value")), Is.EqualTo ("second"), "Retargeted resources copied");
				timestamp = File.GetLastWriteTimeUtc (copiedManifest);
				Build ();
				Assert.That (File.GetLastWriteTimeUtc (copiedManifest), Is.EqualTo (timestamp), "Unchanged directory link does not recopy");
				Directory.Delete (resourceLink);
				Directory.Delete (resources, true);
				Build ();
			}

			var signingStamp = Path.Combine (directory, "obj", "codesign", "Container.app", ".stampfile");
			var sourceLibrary = Path.Combine (modern.ItemSpec, contents, "identical.dylib");
			var copiedLibrary = Path.Combine (modernCopy, contents, "identical.dylib");
			var libraryStamp = Path.Combine (directory, "obj", "codesign", "Container.app", contents, "Extensions", "Modern.appex", contents, "identical.dylib");
			void Sign ()
			{
				if (merged && File.Exists (copiedLibrary)) {
					var libraryTask = CreateTask<Codesign> ();
					libraryTask.CodesignAllocate = Path.Combine (Configuration.XcodeLocation, "Toolchains", "XcodeDefault.xctoolchain", "usr", "bin", "codesign_allocate");
					libraryTask.SigningKey = "-";
					libraryTask.DisableTimestamp = true;
					libraryTask.ExtraArgs = "--identifier=com.example.resigned";
					libraryTask.StampFile = libraryStamp;
					libraryTask.Resources = new [] { new TaskItem (copiedLibrary) };
					ExecuteTask (libraryTask);
					Assert.That (ExecutionHelper.Execute ("/usr/bin/codesign", new [] { "-dvv", copiedLibrary }, out var signature), Is.EqualTo (0), signature.ToString ());
					Assert.That (signature.ToString (), Does.Contain ("Identifier=com.example.resigned"), "Restored dylib is signed with the containing app's settings");
				}
				var task = CreateTask<Codesign> ();
				task.TargetFrameworkMoniker = TargetFramework.GetTargetFramework (platform).ToString ();
				task.CodesignAllocate = Path.Combine (Configuration.XcodeLocation, "Toolchains", "XcodeDefault.xctoolchain", "usr", "bin", "codesign_allocate");
				task.SigningKey = "-";
				task.DisableTimestamp = true;
				task.StampFile = signingStamp;
				task.Resources = new [] { new TaskItem (app, new Dictionary<string, string> { { "CodesignDeep", "true" } }) };
				ExecuteTask (task);
				Assert.That (ExecutionHelper.Execute ("/usr/bin/codesign", new [] { "--verify", "--deep", "--strict", app }, out var output), Is.EqualTo (0), output.ToString ());
			}
			if (platform == ApplePlatform.MacOSX) {
				Directory.Delete (Path.Combine (modern.ItemSpec, contents, "Frameworks"), true);
				var copiedStripExecutable = Path.Combine (modernCopy, contents, "MacOS", "strip-me");
				void AssertStripped ()
				{
					Assert.That (ExecutionHelper.Execute ("/usr/bin/nm", new [] { copiedStripExecutable }, out var symbols), Is.EqualTo (0), symbols.ToString ());
					Assert.That (symbols.ToString (), Does.Not.Contain ("extension_strip_regression_probe"), "Restored executable is stripped");
				}
				if (merged) {
					File.Copy ("/usr/bin/true", sourceLibrary);
					var cSource = Path.Combine (directory, "strip-me.c");
					File.WriteAllText (cSource, "int extension_strip_regression_probe (void) { return 0; }\nint main (void) { return extension_strip_regression_probe (); }\n");
					var sourceExecutable = Path.Combine (modern.ItemSpec, contents, "MacOS", "strip-me");
					Assert.That (ExecutionHelper.Execute ("/usr/bin/xcrun", new [] { "clang", "-g", "-O0", "-arch", "arm64", cSource, "-o", sourceExecutable }, out var output), Is.EqualTo (0), output.ToString ());
					Assert.That (ExecutionHelper.Execute ("/usr/bin/nm", new [] { sourceExecutable }, out var symbols), Is.EqualTo (0), symbols.ToString ());
					Assert.That (symbols.ToString (), Does.Contain ("extension_strip_regression_probe"), "Source executable has symbols");
					properties ["_PostProcess"] = "true";
				}
				Build ();
				if (merged)
					AssertStripped ();
				CreateExecutable (app, "Container", "APPL");
				Sign ();
				var signedTime = File.GetLastWriteTimeUtc (signingStamp);
				Build ();
				Assert.That (File.GetLastWriteTimeUtc (signingStamp), Is.EqualTo (signedTime), "No-op build keeps signing stamp");
				if (merged) {
					var librarySignedTime = File.GetLastWriteTimeUtc (libraryStamp);
					var appOnlyInput = Path.Combine (directory, "Inner-arm64e.app", contents, "Resources", "app-only");
					Directory.CreateDirectory (Path.GetDirectoryName (appOnlyInput) ?? "");
					File.WriteAllText (appOnlyInput, "changed");
					Build ();
					AssertStripped ();
					Sign ();
					Assert.That (File.GetLastWriteTimeUtc (libraryStamp), Is.GreaterThan (librarySignedTime), "Restored identical dylib is signed again");
					librarySignedTime = File.GetLastWriteTimeUtc (libraryStamp);
					var stripStamp = Path.Combine (directory, "obj", "strip", "Container.app", contents, "Extensions", "Modern.appex", "Contents", "MacOS", "strip-me");
					Assert.That (stripStamp, Does.Exist, "Executable strip stamp");
					var strippedTime = File.GetLastWriteTimeUtc (stripStamp);
					Build ();
					Assert.That (File.GetLastWriteTimeUtc (libraryStamp), Is.EqualTo (librarySignedTime), "No-op build keeps per-item signing stamp");
					Assert.That (File.GetLastWriteTimeUtc (stripStamp), Is.EqualTo (strippedTime), "No-op build keeps strip stamp");
				}
			}
			properties ["RemoveLegacy"] = "true";
			Build ();
			Assert.That (legacyCopy, Does.Not.Exist, "Removed reference cleaned");
			if (platform == ApplePlatform.MacOSX) {
				Assert.That (signingStamp, Does.Not.Exist, "Removing an extension invalidates the signed app");
				Sign ();
			}
			properties ["RemoveModern"] = "true";
			Build ();
			Assert.That (modernCopy, Does.Not.Exist, "Last reference cleaned");
			Assert.That (Path.Combine (directory, ".inputs"), Does.Not.Exist, "No input list without extensions");
			if (platform == ApplePlatform.MacOSX) {
				Assert.That (signingStamp, Does.Not.Exist, "Removing the last extension invalidates the signed app");
				Sign ();
			}
			var sourceDirectory = Path.Combine (directory, "Extensions");
			Directory.CreateDirectory (sourceDirectory);
			var source = Path.Combine (sourceDirectory, "Helper.cs");
			File.WriteAllText (source, "// Source file, not a build output.\n");
			properties ["_CanOutputAppBundle"] = "false";
			properties ["_AppExtensionRoot"] = "";
			DotNet.AssertBuild (project, properties, target: "CheckLibrary");
			reader.Items = [];
			ExecuteTask (reader);
			Assert.That (reader.Items, Is.Empty, "Library projects must not register extension file writes");
			Assert.That (source, Does.Exist, "Library source preserved");
		}

		static ITaskItem CreateExtension (string directory, string name, string contents, string key)
		{
			var path = Path.Combine (directory, name + ".appex");
			Directory.CreateDirectory (Path.Combine (path, contents));
			var plist = new PDictionary ();
			plist [key] = new PDictionary ();
			plist.Save (Path.Combine (path, contents, "Info.plist"));
			var item = new TaskItem (path);
			item.SetMetadata ("CodesignEntitlements", "custom.entitlements");
			return item;
		}

		static void CreateExecutable (string bundle, string name, string packageType)
		{
			var path = Path.Combine (bundle, "Contents", "Info.plist");
			var plist = File.Exists (path) ? PDictionary.OpenFile (path) : new PDictionary ();
			plist ["CFBundleIdentifier"] = "com.example." + name;
			plist ["CFBundleExecutable"] = name;
			plist ["CFBundlePackageType"] = packageType;
			plist.Save (path);
			var executables = Path.Combine (bundle, "Contents", "MacOS");
			Directory.CreateDirectory (executables);
			File.Copy ("/usr/bin/true", Path.Combine (executables, name), true);
		}
	}
}
