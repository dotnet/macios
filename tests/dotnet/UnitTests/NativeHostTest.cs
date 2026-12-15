// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

namespace Xamarin.Tests {
	[TestFixture]
	public class NativeHostTest : TestBaseClass {
		const string ModuleName = "NativeHostLibrary";

		static readonly string [] ExpectedConsumerOutput = new string [] {
			"initialized before: 0",
			"init: 0 initialized: 1 error: (null)",
			"add: 42",
			"midpoint: 2 4",
			"color: 1",
			"sum: 6",
			"callback: 42",
			"greet: Hello, Xcode!",
			"count: 7",
			"resource: Hello from a resource",
			"second init: 0",
		};

		static string ConsumerDirectory => Path.Combine (Configuration.SourceRoot, "tests", "dotnet", ModuleName, "consumer");

		// Returns the xcframework slice (or the framework's directory) for the given runtime identifier.
		static string GetFrameworkDirectory (string outputPath, ApplePlatform platform, string runtimeIdentifier)
		{
			var xcframework = Path.Combine (outputPath, ModuleName + ".xcframework");
			if (!Directory.Exists (xcframework))
				return outputPath;
			var slice = platform switch {
				ApplePlatform.iOS => runtimeIdentifier.Contains ("simulator") ? "ios-arm64-simulator" : "ios-arm64",
				ApplePlatform.TVOS => runtimeIdentifier.Contains ("simulator") ? "tvos-arm64-simulator" : "tvos-arm64",
				ApplePlatform.MacCatalyst => "ios-arm64_x86_64-maccatalyst",
				ApplePlatform.MacOSX => "macos-arm64_x86_64",
				_ => throw new ArgumentOutOfRangeException (nameof (platform)),
			};
			return Path.Combine (xcframework, slice);
		}

		// The runtime identifiers BuildAppleNativeHost builds for by default.
		static string [] GetNativeHostRuntimeIdentifiers (ApplePlatform platform)
		{
			return platform switch {
				ApplePlatform.iOS => new [] { "ios-arm64", "iossimulator-arm64" },
				ApplePlatform.TVOS => new [] { "tvos-arm64", "tvossimulator-arm64" },
				ApplePlatform.MacCatalyst => new [] { "maccatalyst-arm64", "maccatalyst-x64" },
				ApplePlatform.MacOSX => new [] { "osx-arm64", "osx-x64" },
				_ => throw new ArgumentOutOfRangeException (nameof (platform)),
			};
		}

		static string [] GetClangArguments (ApplePlatform platform, string runtimeIdentifier)
		{
			var arch = runtimeIdentifier.EndsWith ("-x64", StringComparison.Ordinal) ? "x86_64" : "arm64";
			var sdk = platform switch {
				ApplePlatform.iOS => runtimeIdentifier.Contains ("simulator") ? "iphonesimulator" : "iphoneos",
				ApplePlatform.TVOS => runtimeIdentifier.Contains ("simulator") ? "appletvsimulator" : "appletvos",
				_ => "macosx",
			};
			var target = platform switch {
				ApplePlatform.iOS => $"{arch}-apple-ios15.0" + (runtimeIdentifier.Contains ("simulator") ? "-simulator" : ""),
				ApplePlatform.TVOS => $"{arch}-apple-tvos15.0" + (runtimeIdentifier.Contains ("simulator") ? "-simulator" : ""),
				ApplePlatform.MacCatalyst => $"{arch}-apple-ios17.0-macabi",
				ApplePlatform.MacOSX => $"{arch}-apple-macos14.0",
				_ => throw new ArgumentOutOfRangeException (nameof (platform)),
			};
			var sdkRoot = Path.Combine (Configuration.XcodeLocation, "Platforms", sdk switch {
				"iphonesimulator" => "iPhoneSimulator",
				"iphoneos" => "iPhoneOS",
				"appletvsimulator" => "AppleTVSimulator",
				"appletvos" => "AppleTVOS",
				_ => "MacOSX",
			} + ".platform", "Developer", "SDKs", sdk switch {
				"iphonesimulator" => "iPhoneSimulator.sdk",
				"iphoneos" => "iPhoneOS.sdk",
				"appletvsimulator" => "AppleTVSimulator.sdk",
				"appletvos" => "AppleTVOS.sdk",
				_ => "MacOSX.sdk",
			});
			var rv = new List<string> {
				"-target", target,
				"-isysroot", sdkRoot,
			};
			if (platform == ApplePlatform.MacCatalyst) {
				rv.Add ("-iframework");
				rv.Add (Path.Combine (sdkRoot, "System", "iOSSupport", "System", "Library", "Frameworks"));
			}
			return rv.ToArray ();
		}

		static string BuildNativeHost (ApplePlatform platform, string? runtimeIdentifiers, out string outputPath)
		{
			var projectPath = GetProjectPath (ModuleName, platform: platform);
			Clean (projectPath);
			var properties = GetDefaultProperties (runtimeIdentifiers);
			var rv = DotNet.AssertBuild (projectPath, properties, target: "BuildAppleNativeHost");

			var warnings = BinLog.GetBuildLogWarnings (rv.BinLogPath).Select (v => v.Message).ToArray ();
			Assert.That (warnings, Has.Some.Contains ("The method 'System.Int32 NativeHostLibrary.Exports::ExplicitStructValue(NativeHostLibrary.ExplicitStruct)' is exported from the native host framework, but it's not declared in the framework's header, because the type 'NativeHostLibrary.ExplicitStruct' can't be used from C."), "Unsupported type warning");

			outputPath = Path.Combine (Path.GetDirectoryName (projectPath)!, "bin", "Debug", platform.ToFramework ());
			if (runtimeIdentifiers?.Contains (';') == false)
				outputPath = Path.Combine (outputPath, runtimeIdentifiers);
			return projectPath;
		}

		static void AssertFramework (ApplePlatform platform, string frameworkDirectory)
		{
			var framework = Path.Combine (frameworkDirectory, ModuleName + ".framework");
			var isDesktop = platform == ApplePlatform.MacOSX || platform == ApplePlatform.MacCatalyst;
			var resources = isDesktop ? Path.Combine (framework, "Resources") : framework;

			Assert.That (Path.Combine (framework, ModuleName), Does.Exist, "Binary");
			Assert.That (Path.Combine (framework, "Headers", ModuleName + ".h"), Does.Exist, "Header");
			Assert.That (Path.Combine (framework, "Headers", "dotnet_host.h"), Does.Exist, "dotnet_host.h");
			Assert.That (Path.Combine (framework, "Modules", "module.modulemap"), Does.Exist, "Module map");
			Assert.That (Directory.GetFiles (Path.Combine (framework, "Modules", ModuleName + ".swiftmodule"), "*.swiftinterface"), Is.Not.Empty, "Swift interface");
			Assert.That (Path.Combine (resources, "PrivacyInfo.xcprivacy"), Does.Exist, "Privacy manifest");
			// The project's privacy manifest is merged with the default one.
			var privacyManifest = PDictionary.OpenFile (Path.Combine (resources, "PrivacyInfo.xcprivacy"));
			var accessedApiTypes = privacyManifest.Get<PArray> ("NSPrivacyAccessedAPITypes")!.OfType<PDictionary> ().ToDictionary (
				v => v.Get<PString> ("NSPrivacyAccessedAPIType")!.Value,
				v => string.Join (",", v.Get<PArray> ("NSPrivacyAccessedAPITypeReasons")!.OfType<PString> ().Select (r => r.Value)));
			Assert.That (accessedApiTypes, Is.EquivalentTo (new Dictionary<string, string> {
				{ "NSPrivacyAccessedAPICategoryUserDefaults", "CA92.1" },
				{ "NSPrivacyAccessedAPICategoryFileTimestamp", "3B52.1,C617.1" },
				{ "NSPrivacyAccessedAPICategorySystemBootTime", "35F9.1" },
				{ "NSPrivacyAccessedAPICategoryDiskSpace", "E174.1" },
			}), "Privacy manifest contents");
			Assert.That (Path.Combine (resources, "NativeHostResource.txt"), Does.Exist, "Resource");

			var plist = PDictionary.OpenFile (Path.Combine (resources, "Info.plist"));
			Assert.That (plist.Get<PString> ("CFBundlePackageType")?.Value, Is.EqualTo ("FMWK"), "CFBundlePackageType");
			Assert.That (plist.Get<PString> ("CFBundleIdentifier")?.Value, Is.EqualTo ("com.xamarin.nativehostlibrary"), "CFBundleIdentifier");
			Assert.That (plist.ContainsKey ("LSRequiresIPhoneOS"), Is.False, "LSRequiresIPhoneOS");

			var header = File.ReadAllText (Path.Combine (framework, "Headers", ModuleName + ".h"));
			Assert.That (header, Does.Contain ("/// Adds two numbers.\nint32_t nativehost_add (int32_t a, int32_t b);"), "C function");
			Assert.That (header, Does.Contain ("typedef CF_ENUM (int32_t, NativeHostLibrary_Color) {"), "Enum");
			Assert.That (header, Does.Contain ("typedef CF_OPTIONS (uint32_t, NativeHostLibrary_Options) {"), "Flags enum");
			Assert.That (header, Does.Contain ("int32_t nativehost_invoke_callback (NativeHostLibrary_InvokeCallback_callback callback, int32_t value);"), "Function pointer");
			Assert.That (header, Does.Contain ("int32_t nativehost_sum (const uint8_t * _Nullable values, int32_t count, NativeHostLibrary_Options options);"), "[In] pointer");
			Assert.That (header, Does.Contain ("NativeHostLibrary_Point nativehost_midpoint (NativeHostLibrary_Point a, NativeHostLibrary_Point b);"), "Struct function");
			Assert.That (header, Does.Contain ("void * _Nullable nativehost_get_handle (void);"), "IntPtr function");
			Assert.That (header, Does.Contain ("struct NativeHostLibrary_Node {\n\tNativeHostLibrary_Node * _Nullable Next;"), "Self-referencing struct");
			Assert.That (header, Does.Contain ("/// Greets people.\n__attribute__((objc_subclassing_restricted))\n@interface NHGreeter : NSObject"), "Class documentation");
			Assert.That (header, Does.Contain ("/// Returns a greeting.\n-(NSString *)greet:(NSString *)name;"), "Objective-C method");
			Assert.That (header, Does.Contain ("@property (nonatomic, assign) NSInteger count;"), "nint property");
			Assert.That (header, Does.Contain ("@property (nonatomic, strong) NSArray<NSString *> * names;"), "Array property");
			Assert.That (header, Does.Contain ("-(NSString * _Nullable)greetOrNull:(NSString * _Nullable)name;"), "Nullable Objective-C method");
			Assert.That (header, Does.Contain ("@property (nonatomic, nullable, strong) CLLocation * location;"), "Nullable Objective-C property");
			Assert.That (header, Does.Contain ("NS_ASSUME_NONNULL_BEGIN"), "NS_ASSUME_NONNULL_BEGIN");
			Assert.That (header, Does.Contain ("#import <CoreLocation/CoreLocation.h>"), "CoreLocation import");
			Assert.That (header.Split ('\n').Count (v => v.StartsWith ("#import ", StringComparison.Ordinal)), Is.EqualTo (2), "Only the needed imports");
			Assert.That (header, Does.Not.Contain ("xamarinGetGCHandle"), "Internal methods");
			Assert.That (header, Does.Not.Contain ("nativehost_internal"), "Internal function");
			Assert.That (header, Does.Not.Contain ("nativehost_explicit_struct"), "Unsupported function");
			Assert.That (header, Does.Not.Contain ("nativehost_inner"), "Unsupported function with structs that depend on each other");

			var symbols = ExecutionHelper.Execute ("nm", new [] { "-gUj", Path.Combine (framework, ModuleName) }, out var nmOutput);
			Assert.That (symbols, Is.EqualTo (0), $"nm: {nmOutput}");
			var exportedSymbols = nmOutput.ToString ().Split ('\n', StringSplitOptions.RemoveEmptyEntries);
			Assert.That (exportedSymbols, Does.Contain ("_dotnet_host_initialize"), "dotnet_host_initialize");
			Assert.That (exportedSymbols, Does.Contain ("_nativehost_add"), "nativehost_add");
			Assert.That (exportedSymbols, Does.Contain ("_nativehost_explicit_struct"), "nativehost_explicit_struct");
			Assert.That (exportedSymbols, Does.Contain ("_OBJC_CLASS_$_NHGreeter"), "NHGreeter");
			Assert.That (exportedSymbols, Does.Not.Contain ("_nativehost_internal"), "nativehost_internal");
			Assert.That (exportedSymbols.Where (v => v.StartsWith ("_xamarin_", StringComparison.Ordinal)), Is.Empty, "No internal symbols");
		}

		[TestCase (ApplePlatform.iOS, null)]
		[TestCase (ApplePlatform.TVOS, null)]
		[TestCase (ApplePlatform.MacCatalyst, null)]
		[TestCase (ApplePlatform.MacOSX, null)]
		[TestCase (ApplePlatform.MacOSX, "osx-arm64")]
		public void BuildAndRun (ApplePlatform platform, string? runtimeIdentifier)
		{
			Configuration.IgnoreIfIgnoredPlatform (platform);

			BuildNativeHost (platform, runtimeIdentifier, out var outputPath);

			var expectXcFramework = runtimeIdentifier is null;
			Assert.That (Path.Combine (outputPath, ModuleName + ".xcframework"), expectXcFramework ? Does.Exist : Does.Not.Exist, "xcframework");

			var runtimeIdentifiers = runtimeIdentifier is null ? GetNativeHostRuntimeIdentifiers (platform) : new [] { runtimeIdentifier };

			using var manifest = System.Text.Json.JsonDocument.Parse (File.ReadAllText (Path.Combine (outputPath, "host-manifest.json")));
			Assert.That (manifest.RootElement.GetProperty ("moduleName").GetString (), Is.EqualTo (ModuleName), "Manifest: moduleName");
			var manifestPlatform = manifest.RootElement.GetProperty ("platforms").EnumerateArray ().Single ();
			Assert.That (manifestPlatform.GetProperty ("platform").GetString (), Is.EqualTo (platform.AsString ()), "Manifest: platform");
			Assert.That (manifestPlatform.GetProperty ("runtimeIdentifiers").EnumerateArray ().Select (v => v.GetString ()), Is.EquivalentTo (runtimeIdentifiers), "Manifest: runtimeIdentifiers");
			Assert.That (manifest.RootElement.GetProperty ("filesToEmbed").EnumerateArray ().Single ().GetString (), Is.EqualTo (ModuleName + (expectXcFramework ? ".xcframework" : ".framework")), "Manifest: filesToEmbed");
			foreach (var rid in runtimeIdentifiers) {
				var frameworkDirectory = GetFrameworkDirectory (outputPath, platform, rid);
				AssertFramework (platform, frameworkDirectory);

				// Compile a consumer, and run it if we can.
				// Link it as an app extension, to verify that the framework can be used from app extensions.
				var executable = Path.Combine (Cache.CreateTemporaryDirectory (), "consumer");
				var args = new List<string> { "clang" };
				args.AddRange (GetClangArguments (platform, rid));
				args.AddRange (new [] {
					"-fobjc-arc", "-fmodules",
					"-Werror=nullability-completeness",
					"-fapplication-extension", "-Wl,-application_extension",
					Path.Combine (ConsumerDirectory, "main.m"),
					"-F", frameworkDirectory,
					"-framework", ModuleName,
					"-Wl,-rpath," + frameworkDirectory,
					"-o", executable,
				});
				var linkOutput = AssertExecute ("xcrun", args.ToArray ());
				Assert.That (linkOutput.ToString (), Does.Not.Contain ("not safe for use in application extensions"), "Application extension safe");

				// Subclassing exposed classes isn't allowed.
				args = new List<string> { "clang" };
				args.AddRange (GetClangArguments (platform, rid));
				args.AddRange (new [] { "-fmodules", "-c", Path.Combine (ConsumerDirectory, "subclass.m"), "-F", frameworkDirectory, "-o", "/dev/null" });
				var rv = ExecutionHelper.Execute ("xcrun", args, out var subclassOutput);
				Assert.That (rv, Is.Not.EqualTo (0), "Subclassing from Objective-C");
				Assert.That (subclassOutput.ToString (), Does.Contain ("cannot subclass a class that was declared with the 'objc_subclassing_restricted' attribute"), "Subclassing from Objective-C error");

				var isHostArchitecture = rid.EndsWith (RuntimeInformation.OSArchitecture == Architecture.Arm64 ? "-arm64" : "-x64", StringComparison.Ordinal);
				if ((platform == ApplePlatform.MacOSX || platform == ApplePlatform.MacCatalyst) && isHostArchitecture) {
					var output = AssertExecute (executable);
					Assert.That (output.ToString ().Split ('\n', StringSplitOptions.RemoveEmptyEntries), Is.EqualTo (ExpectedConsumerOutput), "Consumer output");
				}
			}
		}

		[TestCase (null)]
		[TestCase (ApplePlatform.MacOSX)]
		public void MultipleTargetFrameworks (ApplePlatform? targetFrameworkPlatform)
		{
			var platforms = new [] { ApplePlatform.iOS, ApplePlatform.MacOSX };
			foreach (var p in platforms)
				Configuration.IgnoreIfIgnoredPlatform (p);

			var projectPath = Path.Combine (Configuration.SourceRoot, "tests", "dotnet", ModuleName, "MultiTarget", ModuleName + ".csproj");
			Clean (projectPath);
			var properties = GetDefaultProperties ();
			if (targetFrameworkPlatform is not null)
				properties ["TargetFramework"] = targetFrameworkPlatform.Value.ToFramework ();
			DotNet.AssertBuild (projectPath, properties, target: "BuildAppleNativeHost");

			// Without a target framework, all the Apple platforms end up in the same xcframework.
			var builtPlatforms = targetFrameworkPlatform is null ? platforms : new [] { targetFrameworkPlatform.Value };
			var outputPath = Path.Combine (Path.GetDirectoryName (projectPath)!, "bin", "Debug");
			if (targetFrameworkPlatform is not null)
				outputPath = Path.Combine (outputPath, targetFrameworkPlatform.Value.ToFramework ());

			var expectedSlices = builtPlatforms
				.SelectMany (p => GetNativeHostRuntimeIdentifiers (p).Select (rid => Path.GetFileName (GetFrameworkDirectory (outputPath, p, rid))))
				.Distinct ();
			var xcframework = Path.Combine (outputPath, ModuleName + ".xcframework");
			Assert.That (Directory.GetDirectories (xcframework).Select (Path.GetFileName), Is.EquivalentTo (expectedSlices), "Slices");

			using var manifest = System.Text.Json.JsonDocument.Parse (File.ReadAllText (Path.Combine (outputPath, "host-manifest.json")));
			Assert.That (manifest.RootElement.GetProperty ("platforms").EnumerateArray ().Select (v => v.GetProperty ("platform").GetString ()), Is.EquivalentTo (builtPlatforms.Select (v => v.AsString ())), "Manifest: platforms");

			// Run a consumer against the macOS slice.
			var rid = RuntimeInformation.OSArchitecture == Architecture.Arm64 ? "osx-arm64" : "osx-x64";
			var frameworkDirectory = GetFrameworkDirectory (outputPath, ApplePlatform.MacOSX, rid);
			AssertFramework (ApplePlatform.MacOSX, frameworkDirectory);
			var executable = Path.Combine (Cache.CreateTemporaryDirectory (), "consumer");
			var args = new List<string> { "clang" };
			args.AddRange (GetClangArguments (ApplePlatform.MacOSX, rid));
			args.AddRange (new [] {
				"-fobjc-arc", "-fmodules",
				Path.Combine (ConsumerDirectory, "main.m"),
				"-F", frameworkDirectory,
				"-framework", ModuleName,
				"-Wl,-rpath," + frameworkDirectory,
				"-o", executable,
			});
			AssertExecute ("xcrun", args.ToArray ());
			var output = AssertExecute (executable);
			Assert.That (output.ToString ().Split ('\n', StringSplitOptions.RemoveEmptyEntries), Is.EqualTo (ExpectedConsumerOutput), "Consumer output");
		}

		[Test]
		public void Swift ()
		{
			var platform = ApplePlatform.MacOSX;
			var runtimeIdentifier = RuntimeInformation.OSArchitecture == Architecture.Arm64 ? "osx-arm64" : "osx-x64";
			Configuration.IgnoreIfIgnoredPlatform (platform);

			BuildNativeHost (platform, runtimeIdentifier, out var outputPath);

			var executable = Path.Combine (Cache.CreateTemporaryDirectory (), "consumer");
			AssertExecute ("xcrun", "swiftc", Path.Combine (ConsumerDirectory, "main.swift"), "-F", outputPath, "-Xlinker", "-rpath", "-Xlinker", outputPath, "-o", executable);
			var output = AssertExecute (executable);
			Assert.That (output.ToString ().Split ('\n', StringSplitOptions.RemoveEmptyEntries), Is.EqualTo (new string [] {
				"initialized: true",
				"add: 3",
				"color: red",
				"greet: Hello, Swift!",
				"greetOrNull: nil",
			}), "Swift output");

			var rv = ExecutionHelper.Execute ("xcrun", new [] { "swiftc", "-typecheck", Path.Combine (ConsumerDirectory, "subclass.swift"), "-F", outputPath }, out var subclassOutput);
			Assert.That (rv, Is.Not.EqualTo (0), "Subclassing from Swift");
			Assert.That (subclassOutput.ToString (), Does.Contain ("cannot inherit from non-open class 'NHGreeter' outside of its defining module"), "Subclassing from Swift error");
		}

		[TestCase ("AppleNativeHost", "false", "The 'BuildAppleNativeHost' target requires the 'AppleNativeHost' property to be set to 'true' in the project file.")]
		[TestCase ("OutputType", "Exe", "A native host can only be built from a library project, but the project's OutputType is 'Exe'. Set 'OutputType' to 'Library'.")]
		[TestCase ("IsAppExtension", "true", "A native host can't be built from an app extension project. Remove the 'IsAppExtension' property, and use the native host framework from an app extension created in Xcode instead.")]
		[TestCase ("Registrar", "managed-static", "A native host can only be built with the 'trimmable-static' registrar (the current registrar is 'managed-static'). Remove the 'Registrar' property, or set it to 'trimmable-static'.")]
		[TestCase ("PublishAot", "false", "A native host can only be built with NativeAOT. Don't set 'PublishAot' to 'false', and don't set 'UseMonoRuntime' to 'true'.")]
		public void InvalidConfiguration (string property, string value, string expectedError)
		{
			var platform = ApplePlatform.MacOSX;
			Configuration.IgnoreIfIgnoredPlatform (platform);

			var projectPath = GetProjectPath (ModuleName, platform: platform);
			Clean (projectPath);
			var properties = GetDefaultProperties ();
			properties [property] = value;
			var rv = DotNet.AssertBuildFailure (projectPath, properties, target: "BuildAppleNativeHost");
			var errors = BinLog.GetBuildLogErrors (rv.BinLogPath).ToArray ();
			AssertErrorMessages (errors, expectedError);
			Assert.That (errors [0].Code, Does.Match ("^MT72[0-9][0-9]$"), "Error code");
		}
	}
}
