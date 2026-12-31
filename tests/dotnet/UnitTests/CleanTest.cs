// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.IO.Enumeration;
using System.Xml.Linq;

namespace Xamarin.Tests {
	[TestFixture]
	public class CleanTest : TestBaseClass {
		[TestCase (ApplePlatform.iOS, "iossimulator-arm64")]
		[TestCase (ApplePlatform.TVOS, "tvossimulator-arm64")]
		[TestCase (ApplePlatform.MacOSX, "osx-arm64")]
		[TestCase (ApplePlatform.MacCatalyst, "maccatalyst-arm64")]
		[TestCase (ApplePlatform.MacOSX, "osx-x64;osx-arm64")]
		[TestCase (ApplePlatform.MacCatalyst, "maccatalyst-x64;maccatalyst-arm64")]
		public void App (ApplePlatform platform, string runtimeIdentifiers)
		{
			Configuration.IgnoreIfIgnoredPlatform (platform);
			Configuration.AssertRuntimeIdentifiersAvailable (platform, runtimeIdentifiers);

			var projectPath = GenerateProject (platform, TestName, runtimeIdentifiers, out var appPath);
			var projectDirectory = Path.GetDirectoryName (projectPath) ?? throw new InvalidOperationException (projectPath);
			File.WriteAllText (Path.Combine (projectDirectory, "Main.cs"), "class MainClass { static int Main () => 0; }\n");
			File.WriteAllText (projectPath, File.ReadAllText (projectPath).Replace ("</Project>", """
				<Target Name="WriteLateCleanFile" AfterTargets="_CreateAppBundle;_CreateMergedAppBundle">
					<WriteLinesToFile File="$(OutputPath)late-clean.cache" Lines="Native output" Overwrite="true" WriteOnlyWhenDifferent="true" />
					<ItemGroup>
						<FileWrites Include="$(OutputPath)late-clean.cache" />
					</ItemGroup>
				</Target>
				<ItemGroup>
					<CleanHookFile Include="$(CleanHookFiles)" />
				</ItemGroup>
				<Target Name="CheckBeforeClean" BeforeTargets="BeforeClean" Condition="'$(CleanHookFiles)' != ''">
					<Error Condition="!Exists('%(CleanHookFile.Identity)')" Text="Cleanup ran before BeforeClean: %(CleanHookFile.Identity)." />
				</Target>
				<Target Name="CheckAfterClean" AfterTargets="AfterClean" Condition="'$(CleanHookFiles)' != ''">
					<Error Condition="Exists('%(CleanHookFile.Identity)')" Text="AfterClean ran before cleanup finished: %(CleanHookFile.Identity)." />
				</Target>
				<Target Name="FailNativeBuild" BeforeTargets="_CreateAppBundle" Condition="'$(FailNativeBuild)' == 'true'">
					<Error Text="Intentional native build failure." />
				</Target>
				</Project>
				""") + "\n");
			var properties = GetDefaultProperties (runtimeIdentifiers);
			properties ["Configuration"] = "Debug";
			properties ["EnableCodeSigning"] = "false";
			properties ["NoNFloatUsing"] = "true";
			if (platform == ApplePlatform.MacOSX) {
				properties ["CreatePackage"] = "true";
				properties ["EnablePackageSigning"] = "false";
			}

			DotNet.AssertBuild (projectPath, properties);
			Assert.That (appPath, Does.Exist, "App bundle before clean");

			var binDirectory = GetBinDir (projectPath, platform, runtimeIdentifiers);
			var objDirectory = GetObjDir (projectPath, platform, runtimeIdentifiers);
			AssertRecordedFileWrites (projectPath, binDirectory, objDirectory);
			if (platform == ApplePlatform.MacOSX)
				Assert.That (Directory.GetFiles (binDirectory, "*.pkg"), Is.Not.Empty, "Installer package before clean");
			var nativeCache = Path.Combine (binDirectory, runtimeIdentifiers.Contains (';') ? runtimeIdentifiers.Split (';') [0] : "", "NativeLink.cache");
			Assert.That (nativeCache, Does.Exist, "Native link cache");
			var lateCleanFile = Path.Combine (binDirectory, "late-clean.cache");
			Assert.That (lateCleanFile, Does.Exist, "Late native output");
			var cacheTimestamp = new DateTime (2000, 1, 1, 0, 0, 0, DateTimeKind.Utc);
			File.SetLastWriteTimeUtc (lateCleanFile, cacheTimestamp);
			for (var i = 0; i < 2; i++)
				DotNet.AssertBuild (projectPath, properties);
			Assert.That (File.GetLastWriteTimeUtc (lateCleanFile), Is.EqualTo (cacheTimestamp), "Incremental build preserves late FileWrites");
			AssertRecordedFileWrites (projectPath, binDirectory, objDirectory);
			var cleanFile = Path.Combine (objDirectory, Path.GetFileName (projectPath) + ".AppleFileListAbsolute.txt");
			Assert.That (File.ReadAllLines (cleanFile), Does.Contain (lateCleanFile), "Late FileWrites are recorded for clean");
			if (platform == ApplePlatform.MacOSX) {
				var publishDirectory = Path.Combine (binDirectory, "publish");
				properties ["PublishDir"] = publishDirectory + Path.DirectorySeparatorChar;
				DotNet.Execute ("publish", projectPath, properties);
				var publishedPackages = Directory.GetFiles (publishDirectory, "*.pkg");
				Assert.That (publishedPackages, Is.Not.Empty, "Published installer");
				properties.Remove ("PublishDir");
				properties.Remove ("CreatePackage");
				DotNet.AssertBuild (projectPath, properties);
				foreach (var package in publishedPackages)
					Assert.That (package, Does.Exist, "Ordinary build preserves published installer");
				AssertRecordedFileWrites (projectPath, binDirectory, objDirectory);
			}

			var preservedFiles = new [] {
				Path.Combine (projectDirectory, "obj", "project.assets.json"),
				Path.Combine (projectDirectory, "bin", "Release", platform.ToFramework (), "preserve.txt"),
				Path.Combine (projectDirectory, "obj", "Release", platform.ToFramework (), "preserve.txt"),
				Path.Combine (projectDirectory, "bin", "Debug", "net10.0", "preserve.txt"),
				Path.Combine (projectDirectory, "obj", "Debug", "net10.0", "preserve.txt"),
			};
			foreach (var file in preservedFiles.Skip (1)) {
				Directory.CreateDirectory (Path.GetDirectoryName (file) ?? throw new InvalidOperationException (file));
				File.WriteAllText (file, "Preserve other configurations and target frameworks.\n");
			}

			var cleanHookFiles = new List<string> { lateCleanFile };
			if (runtimeIdentifiers.Contains (';')) {
				foreach (var runtimeIdentifier in runtimeIdentifiers.Split (';'))
					cleanHookFiles.Add (Path.Combine (binDirectory, runtimeIdentifier, "late-clean.cache"));
			}
			properties ["CleanHookFiles"] = string.Join (";", cleanHookFiles);
			DotNet.Execute ("clean", projectPath, properties);
			properties.Remove ("CleanHookFiles");
			AssertCleanDirectory (binDirectory);
			AssertCleanDirectory (objDirectory);
			foreach (var file in preservedFiles)
				Assert.That (file, Does.Exist, "Clean preserves " + file);

			DotNet.Execute ("clean", projectPath, properties);
			AssertCleanDirectory (binDirectory);
			AssertCleanDirectory (objDirectory);
			properties ["FailNativeBuild"] = "true";
			var failure = DotNet.AssertBuildFailure (projectPath, properties);
			Assert.That (BinLog.GetBuildLogErrors (failure.BinLogPath).Select (v => v.Message), Does.Contain ("Intentional native build failure."));
			properties.Remove ("FailNativeBuild");
			DotNet.Execute ("clean", projectPath, properties);
			AssertCleanDirectory (binDirectory);
			AssertCleanDirectory (objDirectory);
			DotNet.AssertBuild (projectPath, properties);
			Assert.That (appPath, Does.Exist, "Build after clean");
			if (runtimeIdentifiers == GetDefaultRuntimeIdentifier (platform))
				properties.Remove ("RuntimeIdentifier");
			DotNet.Execute ("clean", projectPath, properties);
			AssertCleanDirectory (binDirectory);
			AssertCleanDirectory (objDirectory);
		}

		[TestCase (ApplePlatform.iOS, false)]
		[TestCase (ApplePlatform.iOS, true)]
		[TestCase (ApplePlatform.TVOS, false)]
		[TestCase (ApplePlatform.TVOS, true)]
		[TestCase (ApplePlatform.MacOSX, false)]
		[TestCase (ApplePlatform.MacOSX, true)]
		[TestCase (ApplePlatform.MacCatalyst, false)]
		[TestCase (ApplePlatform.MacCatalyst, true)]
		public void BindingResourcePackage (ApplePlatform platform, bool compressed)
		{
			Configuration.IgnoreIfIgnoredPlatform (platform);
			var projectPath = GetProjectPath ("BindingWithCompressedXCFramework", platform: platform);
			Clean (projectPath);
			var properties = GetDefaultProperties ();
			properties ["CompressBindingResourcePackage"] = compressed ? "true" : "false";
			properties ["RuntimeIdentifiers"] = GetDefaultRuntimeIdentifier (platform);
			DotNet.AssertBuild (projectPath, properties);
			var binDirectory = GetBinDir (projectPath, platform, "");
			var objDirectory = GetObjDir (projectPath, platform, "");
			var resourcePath = Path.Combine (binDirectory, "BindingWithCompressedXCFramework.resources");
			Assert.That (compressed ? resourcePath + ".zip" : resourcePath, Does.Exist, "Binding resources before clean");
			DotNet.Execute ("clean", projectPath, properties);
			AssertCleanDirectory (binDirectory);
			AssertCleanDirectory (objDirectory);
		}

		[TestCase (ApplePlatform.iOS, "ios-arm64", false)]
		[TestCase (ApplePlatform.iOS, "ios-arm64", true)]
		[TestCase (ApplePlatform.TVOS, "tvos-arm64", false)]
		[TestCase (ApplePlatform.TVOS, "tvos-arm64", true)]
		[TestCase (ApplePlatform.MacOSX, "osx-x64", false)]
		[TestCase (ApplePlatform.MacOSX, "osx-x64", true)]
		[TestCase (ApplePlatform.MacCatalyst, "maccatalyst-x64", false)]
		[TestCase (ApplePlatform.MacCatalyst, "maccatalyst-x64", true)]
		public void DefaultRuntimeIdentifier (ApplePlatform platform, string runtimeIdentifier, bool buildingInsideVisualStudio)
		{
			Configuration.IgnoreIfIgnoredPlatform (platform);
			if (runtimeIdentifier == GetDefaultRuntimeIdentifier (platform))
				runtimeIdentifier = runtimeIdentifier.Replace ("-x64", "-arm64");
			Configuration.AssertRuntimeIdentifiersAvailable (platform, runtimeIdentifier);

			var projectPath = GenerateProject (platform, TestName, runtimeIdentifier, out _);
			var properties = GetDefaultProperties (runtimeIdentifier);
			var binDirectory = GetBinDir (projectPath, platform, runtimeIdentifier);
			var objDirectory = GetObjDir (projectPath, platform, runtimeIdentifier);
			Directory.CreateDirectory (binDirectory);
			Directory.CreateDirectory (objDirectory);
			var outputFile = Path.Combine (binDirectory, "native-output.cache");
			var intermediateFile = Path.Combine (objDirectory, "native-object.o");
			File.WriteAllText (outputFile, "Native output\n");
			File.WriteAllText (intermediateFile, "Native intermediate\n");
			File.WriteAllText (Path.Combine (objDirectory, Path.GetFileName (projectPath) + ".FileListAbsolute.txt"), outputFile + "\n" + intermediateFile + "\n");

			properties ["RuntimeIdentifier"] = GetDefaultRuntimeIdentifier (platform);
			DotNet.AssertRestore (projectPath, GetDefaultProperties (runtimeIdentifier + ";" + GetDefaultRuntimeIdentifier (platform)));
			DotNet.Execute ("clean", projectPath, properties);
			Assert.That (outputFile, Does.Exist, "Explicit RID clean preserves other runtime outputs");
			Assert.That (intermediateFile, Does.Exist, "Explicit RID clean preserves other runtime intermediates");

			properties.Remove ("RuntimeIdentifier");
			properties ["BuildingInsideVisualStudio"] = buildingInsideVisualStudio ? "true" : "false";
			if (buildingInsideVisualStudio) {
				var platformName = platform switch {
					ApplePlatform.iOS => "iOS",
					ApplePlatform.TVOS => "tvOS",
					ApplePlatform.MacOSX => "macOS",
					ApplePlatform.MacCatalyst => "MacCatalyst",
					_ => throw new ArgumentOutOfRangeException (nameof (platform)),
				};
				properties [$"_{platformName}RuntimeIdentifier"] = GetDefaultRuntimeIdentifier (platform);
			}
			DotNet.Execute ("clean", projectPath, properties);
			Assert.That (outputFile, Does.Exist, "Default RID clean preserves other runtime outputs");
			Assert.That (intermediateFile, Does.Exist, "Default RID clean preserves other runtime intermediates");
			properties ["RuntimeIdentifiers"] = GetDefaultRuntimeIdentifier (platform);
			DotNet.Execute ("clean", projectPath, properties);
			Assert.That (outputFile, Does.Exist, "RuntimeIdentifiers clean preserves unselected outputs");
			Assert.That (intermediateFile, Does.Exist, "RuntimeIdentifiers clean preserves unselected intermediates");
			properties.Remove ("RuntimeIdentifiers");
			properties ["RuntimeIdentifier"] = runtimeIdentifier;
			properties ["IsMacEnabled"] = "false";
			var lateOutputFile = Path.Combine (binDirectory, "late-output.cache");
			File.WriteAllText (lateOutputFile, "Late native output\n");
			File.WriteAllText (Path.Combine (objDirectory, Path.GetFileName (projectPath) + ".AppleFileListAbsolute.txt"), lateOutputFile + "\n");
			DotNet.Execute ("clean", projectPath, properties);
			AssertCleanDirectory (binDirectory);
			AssertCleanDirectory (GetObjDir (projectPath, platform, runtimeIdentifier));
		}

		[TestCase (false)]
		[TestCase (true)]
		public void RetryFailedDeletions (bool offline)
		{
			Configuration.IgnoreIfNotOnMacOS ();
			var platform = ApplePlatform.iOS;
			Configuration.IgnoreIfIgnoredPlatform (platform);
			var runtimeIdentifier = GetDefaultRuntimeIdentifier (platform);
			var projectPath = GenerateProject (platform, TestName, runtimeIdentifier, out _);
			var projectDirectory = Path.GetDirectoryName (projectPath) ?? throw new InvalidOperationException (projectPath);
			File.WriteAllText (Path.Combine (projectDirectory, "Main.cs"), "class MainClass { static int Main () => 0; }\n");
			File.WriteAllText (projectPath, File.ReadAllText (projectPath).Replace ("</Project>", """
				<Target Name="AddCleanRetryFile" BeforeTargets="_CleanAppleFileWrites">
					<ItemGroup>
						<FileWrites Include="$(CleanRetryFile)" />
					</ItemGroup>
				</Target>
				</Project>
				""") + "\n");
			var properties = GetDefaultProperties (runtimeIdentifier);
			properties ["EnableCodeSigning"] = "false";
			properties ["NoNFloatUsing"] = "true";
			DotNet.AssertBuild (projectPath, properties);
			var binDirectory = GetBinDir (projectPath, platform, runtimeIdentifier);
			var objDirectory = GetObjDir (projectPath, platform, runtimeIdentifier);
			var managedFile = Path.Combine (binDirectory, "locked-managed.dll");
			var nativeFile = Path.Combine (binDirectory, "locked-native.cache");
			var currentFile = Path.Combine (binDirectory, "locked-current.cache");
			var lockedFiles = new [] { managedFile, nativeFile, currentFile };
			foreach (var file in lockedFiles)
				File.WriteAllText (file, "Retry after unlocking.\n");
			var managedList = Path.Combine (objDirectory, Path.GetFileName (projectPath) + ".FileListAbsolute.txt");
			var appleList = Path.Combine (objDirectory, Path.GetFileName (projectPath) + ".AppleFileListAbsolute.txt");
			File.AppendAllLines (managedList, new [] { managedFile });
			File.AppendAllLines (appleList, new [] { nativeFile });
			properties ["CleanRetryFile"] = currentFile;
			if (offline)
				properties ["IsMacEnabled"] = "false";
			try {
				var result = ExecutionHelper.Execute ("/usr/bin/chflags", new [] { "uchg" }.Concat (lockedFiles).ToArray (), out var output);
				Assert.That (result, Is.EqualTo (0), output.ToString ());
				DotNet.Execute ("clean", projectPath, properties);
				Assert.That (File.ReadAllLines (managedList), Does.Contain (managedFile), "Managed retry list");
				Assert.That (File.ReadAllLines (appleList), Is.EquivalentTo (new [] { nativeFile, currentFile }), "Apple retry list");
			} finally {
				var result = ExecutionHelper.Execute ("/usr/bin/chflags", new [] { "nouchg" }.Concat (lockedFiles).ToArray (), out var output);
				Assert.That (result, Is.EqualTo (0), output.ToString ());
			}
			DotNet.Execute ("clean", projectPath, properties);
			foreach (var file in lockedFiles)
				Assert.That (file, Does.Not.Exist, "Clean retries " + file);
			Assert.That (managedList, Does.Not.Exist, "Empty managed retry list");
			Assert.That (appleList, Does.Not.Exist, "Empty Apple retry list");
			properties.Remove ("IsMacEnabled");
			DotNet.Execute ("clean", projectPath, properties);
			AssertCleanDirectory (binDirectory);
			AssertCleanDirectory (objDirectory);
		}

		[Category ("RemoteWindows")]
		[TestCase (ApplePlatform.iOS, "iossimulator-arm64", "ios-arm64", false)]
		[TestCase (ApplePlatform.iOS, "iossimulator-arm64", "ios-arm64", true)]
		public void SelectedRuntimeOnRemoteWindows (ApplePlatform platform, string selectedRuntime, string otherRuntime, bool outerBuild)
		{
			Configuration.IgnoreIfNotOnWindows ();
			Configuration.IgnoreIfIgnoredPlatform (platform);
			Configuration.AssertRuntimeIdentifiersAvailable (platform, selectedRuntime);
			var projectPath = GenerateProject (platform, TestName, selectedRuntime, out _);
			var projectDirectory = Path.GetDirectoryName (projectPath) ?? throw new InvalidOperationException (projectPath);
			File.WriteAllText (Path.Combine (projectDirectory, "Main.cs"), "class MainClass { static int Main () => 0; }\n");
			File.WriteAllText (projectPath, File.ReadAllText (projectPath).Replace ("</Project>", """
				<ItemGroup>
					<OtherRuntimeDirectory Include="$(OtherRuntimeDirectories)" />
				</ItemGroup>
				<Target Name="SeedOtherRuntime" BeforeTargets="BeforeDisconnect">
					<MakeDir SessionId="$(BuildSessionId)" Directories="@(OtherRuntimeDirectory)" />
					<Touch SessionId="$(BuildSessionId)" AlwaysCreate="true" Files="@(OtherRuntimeDirectory -> '%(Identity)/preserve.cache')" />
				</Target>
				<Target Name="CheckRemoteClean" AfterTargets="_CleanMacBuild" Condition="'$(_CleaningRidSpecificBuild)' == 'true'">
					<Error Condition="'$(IsMacEnabled)' != 'true'" Text="The internal RID clean did not connect to the Mac." />
					<GetFileSystemEntries SessionId="$(BuildSessionId)"
						DirectoryPath="$(OutputPath);$(IntermediateOutputPath)" IncludeDirectories="false" Pattern="*" Recursive="true">
						<Output TaskParameter="Entries" ItemName="RemainingRemoteOutput" />
					</GetFileSystemEntries>
					<Error Condition="'@(RemainingRemoteOutput)' != ''" Text="Selected RID outputs remain on the Mac: @(RemainingRemoteOutput)." />
					<GetFileSystemEntries SessionId="$(BuildSessionId)"
						DirectoryPath="@(OtherRuntimeDirectory)" IncludeDirectories="false" Pattern="preserve.cache" Recursive="false">
						<Output TaskParameter="Entries" ItemName="PreservedRemoteOutput" />
					</GetFileSystemEntries>
					<Error Condition="'@(PreservedRemoteOutput -> Count())' != '2'" Text="The clean removed unselected RID outputs on the Mac." />
				</Target>
				<Target Name="CheckSharedRemoteClean" AfterTargets="_CleanMacBuild" Condition="'$(RuntimeIdentifiers)' != ''">
					<GetFileSystemEntries SessionId="$(BuildSessionId)"
						DirectoryPath="$(DeviceSpecificOutputPath)AppBundle" IncludeDirectories="false" Pattern="*" Recursive="true">
						<Output TaskParameter="Entries" ItemName="RemainingSharedBundleOutput" />
					</GetFileSystemEntries>
					<GetFileSystemEntries SessionId="$(BuildSessionId)"
						DirectoryPath="$(IntermediateOutputPath)" IncludeDirectories="false" Pattern="$(LocalOutputReportFileName)" Recursive="false">
						<Output TaskParameter="Entries" ItemName="RemainingSharedReport" />
					</GetFileSystemEntries>
					<Error Condition="'@(RemainingSharedBundleOutput)' != '' Or '@(RemainingSharedReport)' != ''" Text="Shared paired outputs remain on the Mac." />
				</Target>
				</Project>
				""") + "\n");
			var properties = GetDefaultProperties (selectedRuntime);
			properties ["Configuration"] = "Debug";
			properties ["EnableCodeSigning"] = "false";
			properties ["NoNFloatUsing"] = "true";
			properties ["CopyAppBundle"] = "true";
			properties ["KeepLocalOutputUpToDate"] = "true";
			if (outerBuild) {
				properties.Remove ("RuntimeIdentifier");
				properties ["RuntimeIdentifiers"] = selectedRuntime;
			}
			var otherDirectories = new [] {
				GetBinDir (projectPath, platform, otherRuntime),
				GetObjDir (projectPath, platform, otherRuntime),
			};
			properties ["OtherRuntimeDirectories"] = string.Join (";", otherDirectories.Select (v => Path.GetRelativePath (projectDirectory, v)));
			DotNet.AssertBuild (projectPath, properties);
			var outputRuntime = outerBuild ? "" : selectedRuntime;
			var copiedBundle = Path.Combine (GetBinDir (projectPath, platform, outputRuntime), "AppBundle");
			var outputReport = Path.Combine (GetObjDir (projectPath, platform, outputRuntime), "OutputAssembliesReport.txt");
			Assert.That (Directory.GetFiles (copiedBundle, "*", SearchOption.AllDirectories), Is.Not.Empty, "Copied app before clean");
			Assert.That (outputReport, Does.Exist, "Output report before clean");
			foreach (var directory in otherDirectories)
				Assert.That (Path.Combine (directory, "preserve.cache"), Does.Exist, "Unselected RID output before clean");
			properties.Remove ("RuntimeIdentifier");
			properties ["RuntimeIdentifiers"] = selectedRuntime;
			var clean = DotNet.Execute ("clean", projectPath, properties);
			AssertTargetExecuted (BinLog.GetAllTargets (clean.BinLogPath), "CheckRemoteClean", "Paired RID cleanup assertions");
			AssertTargetExecuted (BinLog.GetAllTargets (clean.BinLogPath), "CheckSharedRemoteClean", "Shared paired cleanup assertions");
			Assert.That (copiedBundle, Does.Not.Exist, "Copied app after clean");
			Assert.That (outputReport, Does.Not.Exist, "Output report after clean");
			AssertCleanDirectory (GetBinDir (projectPath, platform, selectedRuntime));
			AssertCleanDirectory (GetObjDir (projectPath, platform, selectedRuntime));
			foreach (var directory in otherDirectories)
				Assert.That (Path.Combine (directory, "preserve.cache"), Does.Exist, "Unselected RID output on Windows");
			if (!outerBuild) {
				properties.Remove ("RuntimeIdentifiers");
				properties ["RuntimeIdentifier"] = selectedRuntime;
			}
			DotNet.AssertBuild (projectPath, properties);
		}

		[TestCase (ApplePlatform.iOS, "iossimulator-arm64")]
		[TestCase (ApplePlatform.iOS, "ios-arm64")]
		[TestCase (ApplePlatform.MacOSX, "osx-arm64")]
		public void ResourceFileWrites (ApplePlatform platform, string runtimeIdentifier)
		{
			Configuration.IgnoreIfIgnoredPlatform (platform);
			Configuration.AssertRuntimeIdentifiersAvailable (platform, runtimeIdentifier);
			var projectPath = GenerateProject (platform, TestName, runtimeIdentifier, out _);
			var projectDirectory = Path.GetDirectoryName (projectPath) ?? throw new InvalidOperationException (projectPath);
			File.WriteAllText (Path.Combine (projectDirectory, "Main.cs"), "class MainClass { static int Main () => 0; }\n");
			var project = XDocument.Load (projectPath);
			var root = project.Root ?? throw new InvalidOperationException (projectPath);
			root.Add (new XElement ("ItemGroup",
				new XElement ("ProjectReference", new XAttribute ("Include", GetProjectPath ("LibraryWithResources", platform: platform))),
				new XElement ("NativeReference",
					new XAttribute ("Include", Path.Combine (Configuration.SourceRoot, "tests", "test-libraries", ".libs", "XTest.xcframework.zip")),
					new XAttribute ("Kind", "Framework"))));
			if (platform == ApplePlatform.iOS) {
				File.WriteAllText (Path.Combine (projectDirectory, "odr.txt"), "On-demand resource\n");
				root.Add (new XElement ("ItemGroup",
					new XElement ("BundleResource", new XAttribute ("Include", "odr.txt"), new XAttribute ("ResourceTags", "CleanTest"))));
			}
			project.Save (projectPath);
			var properties = GetDefaultProperties (runtimeIdentifier);
			properties ["Configuration"] = "Release";
			properties ["EnableCodeSigning"] = "false";
			properties ["NoNFloatUsing"] = "true";
			if (runtimeIdentifier == "ios-arm64")
				properties ["BuildIpa"] = "true";
			var entitlements = Path.Combine (projectDirectory, "Entitlements.plist");
			File.WriteAllText (entitlements, "<plist version=\"1.0\"><dict /></plist>\n");
			properties ["CodesignEntitlements"] = entitlements;
			var binDirectory = GetBinDir (projectPath, platform, runtimeIdentifier, "Release");
			var objDirectory = GetObjDir (projectPath, platform, runtimeIdentifier, "Release");
			DotNet.AssertBuild (projectPath, properties);
			if (platform == ApplePlatform.iOS)
				Assert.That (Directory.GetFiles (Path.Combine (objDirectory, "assetpacks"), "*.plist"), Is.Not.Empty, "Asset-pack manifests before audit");
			if (runtimeIdentifier == "ios-arm64") {
				Assert.That (Directory.GetFiles (binDirectory, "*.ipa"), Is.Not.Empty, "IPA package before audit");
				Assert.That (Directory.GetFiles (Path.Combine (objDirectory, "strip"), "*", SearchOption.AllDirectories), Is.Not.Empty, "Native strip stamps before audit");
			}
			AssertRecordedFileWrites (projectPath, binDirectory, objDirectory);
			DotNet.AssertBuild (projectPath, properties);
			AssertRecordedFileWrites (projectPath, binDirectory, objDirectory);
			DotNet.Execute ("clean", projectPath, properties);
			AssertCleanDirectory (binDirectory);
			AssertCleanDirectory (objDirectory);
		}

		static void AssertRecordedFileWrites (string projectPath, string binDirectory, string objDirectory)
		{
			var projectDirectory = Path.GetDirectoryName (projectPath) ?? throw new InvalidOperationException (projectPath);
			var cleanFiles = Directory.GetFiles (objDirectory, "*FileListAbsolute.txt", SearchOption.AllDirectories);
			var recorded = cleanFiles
				.SelectMany (File.ReadAllLines)
				.Select (v => Path.GetFullPath (v, projectDirectory))
				.ToHashSet (OperatingSystem.IsWindows () ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal);
			recorded.UnionWith (cleanFiles);
			// MSBuild tracks this generated source in Clean rather than FileWrites.
			recorded.UnionWith (Directory.GetFiles (objDirectory, ".NETCoreApp,Version=*.AssemblyAttributes.cs", SearchOption.AllDirectories));
			var cleanedDirectories = new [] { "actool", "ibtool", "ibtool-link", "ibtool-manifests", "coremlc", "metal", "optimized", "scntool", "TextureAtlas" };
			var cleanedFiles = new [] { "codesign.items", "codesign-bundle.items", "postprocessing.items" };
			var unrecorded = new List<string> ();
			var enumerationOptions = new EnumerationOptions {
				AttributesToSkip = 0,
				IgnoreInaccessible = false,
				RecurseSubdirectories = true,
			};
			foreach (var directory in new [] { binDirectory, objDirectory }) {
				var files = new FileSystemEnumerable<string> (directory, (ref FileSystemEntry entry) => entry.ToFullPath (), enumerationOptions) {
					ShouldIncludePredicate = (ref FileSystemEntry entry) => !entry.IsDirectory,
					ShouldRecursePredicate = (ref FileSystemEntry entry) => (entry.Attributes & FileAttributes.ReparsePoint) == 0,
				};
				foreach (var file in files) {
					var relativePath = Path.GetRelativePath (directory, file);
					var parts = relativePath.Split (Path.DirectorySeparatorChar);
					if (directory == binDirectory && parts.Any (v => v.EndsWith (".app", StringComparison.Ordinal)))
						continue;
					if (parts.Any (v => v.EndsWith (".dSYM", StringComparison.Ordinal) || cleanedDirectories.Contains (v)))
						continue;
					if (cleanedFiles.Contains (Path.GetFileName (file)) || Path.GetFileName (file) == Path.GetFileNameWithoutExtension (projectPath) + ".nfloat.g.cs")
						continue;
					if (!recorded.Contains (Path.GetFullPath (file)))
						unrecorded.Add (file);
				}
			}
			Assert.That (unrecorded, Is.Empty, "Build outputs missing from FileWrites:" + Environment.NewLine + string.Join (Environment.NewLine, unrecorded));
		}

		static void AssertCleanDirectory (string directory)
		{
			if (Directory.Exists (directory))
				Assert.That (Directory.GetFileSystemEntries (directory, "*", SearchOption.AllDirectories).Where (File.Exists), Is.Empty, directory);
		}
	}
}
