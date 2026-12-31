using System.Text.Json;

#nullable enable

namespace Xamarin.Tests {
	public enum TemplateLanguage {
		CSharp,
		FSharp,
		VisualBasic,
	}

	public static class TemplateLanguageExtensions {
		public static string AsString (this TemplateLanguage @this)
		{
			return @this switch {
				TemplateLanguage.CSharp => "csharp",
				TemplateLanguage.FSharp => "fsharp",
				TemplateLanguage.VisualBasic => "visualbasic",
				_ => throw new NotImplementedException ($"'{@this} is not implemented.'")
			};
		}

		public static string AsFileExtension (this TemplateLanguage @this)
		{
			return @this switch {
				TemplateLanguage.CSharp => "csproj",
				TemplateLanguage.FSharp => "fsproj",
				TemplateLanguage.VisualBasic => "vbproj",
				_ => throw new NotImplementedException ($"'{@this} is not implemented.'")
			};
		}

		public static string AsLanguageIdentifier (this TemplateLanguage @this)
		{
			return @this switch {
				TemplateLanguage.CSharp => "C#",
				TemplateLanguage.FSharp => "F#",
				TemplateLanguage.VisualBasic => "VB",
				_ => throw new NotImplementedException ($"'{@this} is not implemented.'")
			};
		}
	}

	[TestFixture]
	public class TemplateTest : TestBaseClass {
		public struct TemplateInfo {
			public readonly ApplePlatform Platform;
			public readonly TemplateLanguage? Language;
			public readonly string Template;
			public readonly bool Execute;
			public readonly TemplateType TemplateType;

			public TemplateInfo (ApplePlatform platform, string template, TemplateLanguage? language = null, bool execute = false)
			{
				Platform = platform;
				Language = language;
				Template = template;
				Execute = execute;
				TemplateType = ParseConfig (platform, language, template);
			}

			static TemplateType ParseConfig (ApplePlatform platform, TemplateLanguage? language, string template)
			{
				var languageDir = language?.AsString () ?? "";
				var jsonPath = Path.Combine (Configuration.SourceRoot, "dotnet", "Templates", $"Microsoft.{platform.AsString ()}.Templates", template, languageDir, ".template.config", "template.json");

				var options = new JsonSerializerOptions {
					PropertyNameCaseInsensitive = true,
					IncludeFields = true,
					AllowTrailingCommas = false, // for max compat
				};
				try {
					var json = JsonSerializer.Deserialize<TemplateConfig> (File.ReadAllText (jsonPath), options);
					var type = json?.Tags?.Type;
					return Enum.Parse<TemplateType> (type!, true);
				} catch (Exception e) {
					throw new Exception ($"Failed to parse {jsonPath}", e);
				}
			}

			public override string ToString ()
			{
				return TemplateWithLanguage;
			}

			public string TemplateWithLanguage {
				get => Language.HasValue ? $"{Template}-{Language.Value.AsString ()}" : Template;
			}
		}

		public enum TemplateType {
			Project,
			Item,
		}

		public static TemplateInfo [] Templates = {
			/* project templates */
			new TemplateInfo (ApplePlatform.iOS, "ios", TemplateLanguage.CSharp),
			new TemplateInfo (ApplePlatform.iOS, "ios", TemplateLanguage.FSharp),
			new TemplateInfo (ApplePlatform.iOS, "ios", TemplateLanguage.VisualBasic),
			new TemplateInfo (ApplePlatform.iOS, "ios-tabbed"),
			new TemplateInfo (ApplePlatform.iOS, "ioslib", TemplateLanguage.CSharp),
			new TemplateInfo (ApplePlatform.iOS, "ioslib", TemplateLanguage.VisualBasic),
			new TemplateInfo (ApplePlatform.iOS, "iosbinding", TemplateLanguage.CSharp),
			new TemplateInfo (ApplePlatform.iOS, "ios-notification-content-extension", TemplateLanguage.CSharp),
			new TemplateInfo (ApplePlatform.iOS, "ios-notification-service-extension", TemplateLanguage.CSharp),
			new TemplateInfo (ApplePlatform.iOS, "iostest", TemplateLanguage.CSharp),

			new TemplateInfo (ApplePlatform.TVOS, "tvos", TemplateLanguage.CSharp),
			new TemplateInfo (ApplePlatform.TVOS, "tvos", TemplateLanguage.VisualBasic),
			new TemplateInfo (ApplePlatform.TVOS, "tvoslib", TemplateLanguage.CSharp),
			new TemplateInfo (ApplePlatform.TVOS, "tvoslib", TemplateLanguage.VisualBasic),
			new TemplateInfo (ApplePlatform.TVOS, "tvosbinding", TemplateLanguage.CSharp),
			new TemplateInfo (ApplePlatform.TVOS, "tvostest", TemplateLanguage.CSharp),

			new TemplateInfo (ApplePlatform.MacCatalyst, "maccatalyst", TemplateLanguage.CSharp, execute: true),
			new TemplateInfo (ApplePlatform.MacCatalyst, "maccatalyst", TemplateLanguage.VisualBasic, execute: true),
			new TemplateInfo (ApplePlatform.MacCatalyst, "maccatalystlib", TemplateLanguage.CSharp),
			new TemplateInfo (ApplePlatform.MacCatalyst, "maccatalystlib", TemplateLanguage.VisualBasic),
			new TemplateInfo (ApplePlatform.MacCatalyst, "maccatalystbinding", TemplateLanguage.CSharp),
			new TemplateInfo (ApplePlatform.MacCatalyst, "maccatalysttest", TemplateLanguage.CSharp),

			new TemplateInfo (ApplePlatform.MacOSX, "macos", TemplateLanguage.CSharp, execute: true),
			new TemplateInfo (ApplePlatform.MacOSX, "macos", TemplateLanguage.VisualBasic, execute: true),
			new TemplateInfo (ApplePlatform.MacOSX, "macoslib", TemplateLanguage.CSharp),
			new TemplateInfo (ApplePlatform.MacOSX, "macoslib", TemplateLanguage.VisualBasic),
			new TemplateInfo (ApplePlatform.MacOSX, "macosbinding", TemplateLanguage.CSharp),
			new TemplateInfo (ApplePlatform.MacOSX, "macostest", TemplateLanguage.CSharp),
			new TemplateInfo (ApplePlatform.MacOSX, "macos-xpc-service", TemplateLanguage.CSharp),

			/* item templates */
			new TemplateInfo (ApplePlatform.iOS, "ios-controller"),
			new TemplateInfo (ApplePlatform.iOS, "ios-storyboard"),
			new TemplateInfo (ApplePlatform.iOS, "ios-view"),
			new TemplateInfo (ApplePlatform.iOS, "ios-viewcontroller"),

			new TemplateInfo (ApplePlatform.TVOS, "tvos-controller"),
			new TemplateInfo (ApplePlatform.TVOS, "tvos-storyboard"),
			new TemplateInfo (ApplePlatform.TVOS, "tvos-view"),
			new TemplateInfo (ApplePlatform.TVOS, "tvos-viewcontroller"),

			new TemplateInfo (ApplePlatform.MacCatalyst, "maccatalyst-controller"),
			new TemplateInfo (ApplePlatform.MacCatalyst, "maccatalyst-storyboard"),
			new TemplateInfo (ApplePlatform.MacCatalyst, "maccatalyst-view"),
			new TemplateInfo (ApplePlatform.MacCatalyst, "maccatalyst-viewcontroller"),

			new TemplateInfo (ApplePlatform.MacOSX, "macos-controller"),
			new TemplateInfo (ApplePlatform.MacOSX, "macos-storyboard"),
			new TemplateInfo (ApplePlatform.MacOSX, "macos-view"),
			new TemplateInfo (ApplePlatform.MacOSX, "macos-viewcontroller"),
		};

		public static TemplateInfo [] GetProjectTemplates ()
		{
			return Templates.Where (v => v.TemplateType == TemplateType.Project).ToArray ();
		}

		public static IEnumerable<TestCaseData> GetProjectTemplateFrameworks ()
		{
			foreach (var info in GetProjectTemplates ()) {
				var configPath = Path.Combine (Configuration.SourceRoot, "dotnet", "Templates", $"Microsoft.{info.Platform.AsString ()}.Templates", info.Template, info.Language?.AsString () ?? "", ".template.config", "template.json");
				using var config = JsonDocument.Parse (File.ReadAllText (configPath));
				var framework = config.RootElement.GetProperty ("symbols").GetProperty ("Framework");
				yield return new TestCaseData (info, null, framework.GetProperty ("defaultValue").GetString ());
				foreach (var choice in framework.GetProperty ("choices").EnumerateArray ()) {
					var targetFramework = choice.GetProperty ("choice").GetString ();
					yield return new TestCaseData (info, "--framework", targetFramework);
					yield return new TestCaseData (info, "-f", targetFramework);
				}
			}
		}

		public class TemplateConfig {
			public string? Name;
			public string? ShortName;
			public TemplateConfigTag? Tags;
		}

		public class TemplateConfigTag {
			public string? Language;
			public string? Type;
		}

		[Test]
		public void AreAllTemplatesListed ()
		{
			var allListedTemplates = Templates.Select (v => v.TemplateWithLanguage).ToArray ();
			var allTemplates = new List<string> ();

			foreach (var platform in Enum.GetValues<ApplePlatform> ()) {
				var dir = Path.Combine (Configuration.SourceRoot, "dotnet", "Templates", $"Microsoft.{platform.AsString ()}.Templates");
				if (!Directory.Exists (dir))
					continue;

				var templateDirectories = Directory.GetDirectories (dir);

				// read the template's configuration to figure out if it's a project template, and if not, skip it
				foreach (var template in templateDirectories) {
					var templateDir = Path.Combine (dir, template);
					var hasFoundLangTemplate = false;

					foreach (var language in Enum.GetValues<TemplateLanguage> ()) {
						var langDir = Path.Combine (templateDir, language.AsString ());
						if (!Directory.Exists (langDir))
							continue;

						var jsonPath = Path.Combine (langDir, ".template.config", "template.json");
						Assert.That (jsonPath, Does.Exist, "Config file must exist");
						if (!File.Exists (jsonPath))
							continue;

						allTemplates.Add ($"{Path.GetFileName (template)}-{language.AsString ()}");
						hasFoundLangTemplate = true;
					}

					if (!hasFoundLangTemplate) {
						var rootJsonPath = Path.Combine (templateDir, ".template.config", "template.json");
						Assert.That (rootJsonPath, Does.Exist, "Config file must exist");
						if (!File.Exists (rootJsonPath))
							continue;

						allTemplates.Add (Path.GetFileName (template));
					}
				}
			}
			Assert.That (allListedTemplates, Is.EquivalentTo (allTemplates), "The listed templates here and the templates on disk don't match");
		}

		[Test]
		[TestCaseSource (nameof (GetProjectTemplates))]
		public void CreateAndBuildProjectTemplate (TemplateInfo info)
		{
			Configuration.IgnoreIfIgnoredPlatform (info.Platform);

			var language = info.Language ?? TemplateLanguage.CSharp;

			var tmpDir = Cache.CreateTemporaryDirectory ();
			var outputDir = Path.Combine (tmpDir, info.Template);
			DotNet.AssertNew (outputDir, info.Template, language: language.AsLanguageIdentifier ());
			var proj = Path.Combine (outputDir, $"{info.Template}.{language.AsFileExtension ()}");
			AssertCurrentTargetFramework (proj, info.Platform);
			var properties = GetDefaultProperties ();
			var rv = DotNet.AssertBuild (proj, properties);
			var warnings = BinLog.GetBuildLogWarnings (rv.BinLogPath).FilterWarnings (info.Platform).Select (v => v.Message);
			Assert.That (warnings, Is.Empty, $"Build warnings:\n\t{string.Join ("\n\t", warnings)}");

			if (info.Template == "macos-xpc-service")
				ExecuteXpcServiceTemplate (tmpDir, outputDir, properties);

			if (info.Execute) {
				var platform = info.Platform;
				var runtimeIdentifiers = GetDefaultRuntimeIdentifier (platform);

				Assert.That (CanExecute (info.Platform, runtimeIdentifiers), Is.True, "Must be executable to execute!");

				// First add some code to exit the template if it launches successfully.
				InsertCodeToExitAppAfterLaunch (language, outputDir);

				// Build the sample
				rv = DotNet.AssertBuild (proj, properties);

				// There should still not be any warnings
				warnings = BinLog.GetBuildLogWarnings (rv.BinLogPath).FilterWarnings (info.Platform).Select (v => v.Message);
				Assert.That (warnings, Is.Empty, $"Build warnings (2):\n\t{string.Join ("\n\t", warnings)}");

				var appPath = GetAppPath (proj, platform, runtimeIdentifiers);
				var appExecutable = GetNativeExecutable (platform, appPath);
				ExecuteWithMagicWordAndAssert (appExecutable);
			}
		}

		[TestCase (false)]
		[TestCase (true)]
		public void ExecuteTrimmedXpcServiceTemplate (bool publishAot)
		{
			Configuration.IgnoreIfIgnoredPlatform (ApplePlatform.MacOSX);

			var directory = Cache.CreateTemporaryDirectory ();
			var serviceDirectory = Path.Combine (directory, "macos-xpc-service");
			DotNet.AssertNew (serviceDirectory, "macos-xpc-service", language: "C#");
			var properties = GetDefaultProperties (GetDefaultRuntimeIdentifier (ApplePlatform.MacOSX));
			properties ["Configuration"] = "Release";
			if (!publishAot)
				properties ["TrimMode"] = "full";
			properties ["PublishAot"] = publishAot.ToString ();
			ExecuteXpcServiceTemplate (directory, serviceDirectory, properties, publishAot);
		}

		void ExecuteXpcServiceTemplate (string directory, string serviceDirectory, Dictionary<string, string> properties, bool publish = false)
		{
			var hostDirectory = Path.Combine (directory, "Host");
			Directory.CreateDirectory (hostDirectory);
			var project = Path.Combine (hostDirectory, "Host.csproj");
			File.WriteAllText (project, """
				<Project Sdk="Microsoft.NET.Sdk">
				  <PropertyGroup>
				    <TargetFramework>net$(BundledNETCoreAppTargetFrameworkVersion)-macos</TargetFramework>
				    <OutputType>Exe</OutputType>
				    <ApplicationId>com.companyname.macOSApp1</ApplicationId>
				    <Registrar>trimmable-static</Registrar>
				    <ImplicitUsings>true</ImplicitUsings>
				  </PropertyGroup>
				  <ItemGroup>
				    <ProjectReference Include="../macos-xpc-service/Contracts/Contracts.csproj" />
				    <ProjectReference Include="../macos-xpc-service/macos-xpc-service.csproj" IsAppExtension="true" />
				  </ItemGroup>
				</Project>
				""");
			File.WriteAllText (Path.Combine (hostDirectory, "Main.cs"), """
				using Foundation;
				using macos_xpc_service;

				for (var kind = 0; kind < 3; kind++) {
					using var pool = new NSAutoreleasePool ();
					using var connection = new NSXpcConnection ("com.companyname.macOSApp1.xpcservice");
					var completion = new TaskCompletionSource<string> (TaskCreationOptions.RunContinuationsAsynchronously);
					connection.RemoteInterface = NSXpcInterface.Create (typeof (IServiceProtocol));
					connection.InterruptionHandler = () => completion.TrySetException (new IOException ("Service interrupted."));
					connection.InvalidationHandler = () => completion.TrySetException (new IOException ("Connection invalidated."));
					connection.Activate ();
					try {
						using var proxy = kind switch {
							0 => connection.CreateRemoteObjectProxy<IServiceProtocol> (),
							1 => connection.CreateRemoteObjectProxy<IServiceProtocol> (error => completion.TrySetException (new NSErrorException (error))),
							_ => connection.CreateSynchronousRemoteObjectProxy<IServiceProtocol> (error => completion.TrySetException (new NSErrorException (error))),
						};
						proxy.Echo ("XPC reply", reply => completion.TrySetResult (reply));
						var response = completion.Task.WaitAsync (TimeSpan.FromSeconds (10)).GetAwaiter ().GetResult ();
						if (response != "XPC reply")
							throw new InvalidDataException ($"Unexpected reply: {response}");
					} finally {
						connection.Invalidate ();
					}
				}
				Console.WriteLine ("All XPC proxies replied and were disposed.");
				""");
			if (publish)
				DotNet.AssertPublish (project, properties);
			else
				DotNet.AssertBuild (project, properties);
			var linkItems = Directory.GetFiles (serviceDirectory, "_MainLinkWith.items", SearchOption.AllDirectories);
			Assert.That (linkItems, Is.Not.Empty, "Native link inputs");
			foreach (var file in linkItems)
				Assert.That (File.ReadAllText (file), Does.Not.Contain ("libextension"), "XPC services must not link NSExtensionMain");
			var runtimeIdentifiers = GetDefaultRuntimeIdentifier (ApplePlatform.MacOSX);
			if (CanExecute (ApplePlatform.MacOSX, runtimeIdentifiers)) {
				var configuration = properties.TryGetValue ("Configuration", out var value) ? value : "Debug";
				var executable = GetNativeExecutable (ApplePlatform.MacOSX, GetAppPath (project, ApplePlatform.MacOSX, runtimeIdentifiers, configuration));
				var exitCode = ExecutionHelper.Execute (executable, [], out string? output, TimeSpan.FromSeconds (45));
				Assert.That (exitCode, Is.Zero, output);
				Assert.That (output, Does.Contain ("All XPC proxies replied and were disposed."));
			}
		}

		[TestCase (ApplePlatform.iOS, "iossimulator-arm64", "static")]
		[TestCase (ApplePlatform.iOS, "iossimulator-arm64", "dylib")]
		[TestCase (ApplePlatform.TVOS, "tvossimulator-arm64", "static")]
		[TestCase (ApplePlatform.TVOS, "tvossimulator-arm64", "dylib")]
		[TestCase (ApplePlatform.MacCatalyst, "maccatalyst-arm64", "static")]
		[TestCase (ApplePlatform.MacCatalyst, "maccatalyst-arm64", "dylib")]
		[TestCase (ApplePlatform.MacOSX, "osx-arm64", "static")]
		[TestCase (ApplePlatform.MacOSX, "osx-arm64", "dylib")]
		public void CoreCLRNativeLinkerWarnings (ApplePlatform platform, string runtimeIdentifier, string linkMode)
		{
			Configuration.IgnoreIfIgnoredPlatform (platform);
			Configuration.AssertRuntimeIdentifiersAvailable (platform, runtimeIdentifier);

			var outputDir = Path.Combine (Cache.CreateTemporaryDirectory (), "NativeLinkerWarnings");
			var template = platform.AsString ().ToLowerInvariant ();
			DotNet.AssertNew (outputDir, template);
			var project = Path.Combine (outputDir, "NativeLinkerWarnings.csproj");
			var properties = GetDefaultProperties (runtimeIdentifier);
			properties ["UseMonoRuntime"] = "false";
			properties ["_UseClassicLinker"] = "false";
			properties ["_LibXamarinLinkMode"] = linkMode;
			properties ["_LibMonoLinkMode"] = linkMode;
			properties ["SelfContained"] = "true";
			var result = DotNet.AssertBuild (project, properties);

			Assert.That (BinLog.GetAllTargets (result.BinLogPath), Has.Some.Matches<TargetExecutionResult> (v => v.TargetName == "_LinkNativeExecutable" && !v.Skipped), "Native linker ran");
			var warnings = BinLog.PrintToLines (result.BinLogPath)
				.Where (v => v.Contains ("ignoring duplicate libraries", StringComparison.Ordinal) || v.Contains ("mixed ObjC ABI", StringComparison.Ordinal))
				.ToArray ();
			Assert.That (warnings, Is.Empty, "Native linker warnings");
		}

		[TestCaseSource (nameof (GetProjectTemplateFrameworks))]
		public void CreateProjectTemplateWithFramework (TemplateInfo info, string? option, string targetFramework)
		{
			Configuration.IgnoreIfIgnoredPlatform (info.Platform);

			var language = info.Language ?? TemplateLanguage.CSharp;
			var outputDir = Path.Combine (Cache.CreateTemporaryDirectory (), info.Template);
			DotNet.AssertNew (outputDir, info.Template, language: language.AsLanguageIdentifier (), extraArguments: option is null ? [] : [option, targetFramework]);
			var projectPath = Path.Combine (outputDir, $"{info.Template}.{language.AsFileExtension ()}");
			var project = File.ReadAllText (projectPath);
			Assert.That (project, Does.Contain ($"<TargetFramework>{targetFramework}</TargetFramework>"), "The generated project must target the selected framework.");
			var packageReference = $"<PackageReference Include=\"Microsoft.{info.Platform.AsString ()}\"";
			if (targetFramework.StartsWith ("net12.0-", StringComparison.Ordinal)) {
				Assert.That (project, Does.Contain (packageReference), "PackageReference");
				Assert.That (project, Does.Not.Contain ("MICROSOFT_APPLE_PACKAGE_VERSION"), "Package version must be replaced when packing templates.");
			} else {
				Assert.That (project, Does.Not.Contain (packageReference), "Earlier frameworks still use workloads.");
			}
		}

		[TestCase ("ios", "F#", "fsproj")]
		[TestCase ("ios-notification-service-extension", "C#", "csproj")]
		public void CreateProjectTemplateWithParameters (string template, string language, string extension)
		{
			Configuration.IgnoreIfIgnoredPlatform (ApplePlatform.iOS);

			var outputDir = Path.Combine (Cache.CreateTemporaryDirectory (), template);
			var arguments = new List<string> { "--framework", "net11.0-ios", "--minOSVersion", "16.0" };
			if (template == "ios-notification-service-extension")
				arguments.AddRange (["--extensionClassName", "CustomNotificationService"]);
			DotNet.AssertNew (outputDir, template, language: language, extraArguments: arguments.ToArray ());

			var project = File.ReadAllText (Path.Combine (outputDir, $"{template}.{extension}"));
			Assert.That (project, Does.Contain ("<TargetFramework>net11.0-ios</TargetFramework>"), "TargetFramework");
			Assert.That (project, Does.Contain ("<SupportedOSPlatformVersion>16.0</SupportedOSPlatformVersion>"), "SupportedOSPlatformVersion");
			if (template == "ios-notification-service-extension") {
				var source = File.ReadAllText (Path.Combine (outputDir, "NotificationServiceClass.cs"));
				Assert.That (source, Does.Contain ("class CustomNotificationService"), "Extension class name");
			}
		}

		[TestCase (ApplePlatform.iOS, "ios-controller")]
		[TestCase (ApplePlatform.TVOS, "tvos-controller")]
		[TestCase (ApplePlatform.MacCatalyst, "maccatalyst-controller")]
		[TestCase (ApplePlatform.MacOSX, "macos-controller")]
		public void CreateItemTemplateWithNamespace (ApplePlatform platform, string template)
		{
			Configuration.IgnoreIfIgnoredPlatform (platform);

			var outputDir = Cache.CreateTemporaryDirectory ();
			DotNet.AssertNew (outputDir, template, name: "CustomController", extraArguments: ["--namespace", "CustomNamespace"]);
			var source = File.ReadAllText (Path.Combine (outputDir, "CustomController.cs"));
			Assert.That (source, Does.Contain ("namespace CustomNamespace"), "Namespace");
		}

		[Test]
		[TestCase (ApplePlatform.iOS, TemplateLanguage.CSharp)]
		[TestCase (ApplePlatform.iOS, TemplateLanguage.FSharp)]
		[TestCase (ApplePlatform.TVOS, TemplateLanguage.CSharp)]
		[TestCase (ApplePlatform.MacCatalyst, TemplateLanguage.CSharp)]
		[TestCase (ApplePlatform.MacOSX, TemplateLanguage.CSharp)]
		public void CreateAndBuildItemTemplates (ApplePlatform platform, TemplateLanguage language)
		{
			Configuration.IgnoreIfIgnoredPlatform (platform);

			// We create a new project from the basic project template, and then we add all the
			// item templates for the given platforms. This is faster than testing the item templates
			// one-by-one.

			bool IsMatching (TemplateLanguage lang, TemplateLanguage? value)
			{
				if (lang == TemplateLanguage.CSharp)
					return value is null or TemplateLanguage.CSharp;

				return lang == value;
			}

			var info = Templates.Single (v => string.Equals (v.Template, platform.AsString (), StringComparison.OrdinalIgnoreCase) && IsMatching (language, v.Language));
			var itemTemplates = Templates.Where (v => v.TemplateType == TemplateType.Item && v.Platform == platform && IsMatching (language, v.Language));

			var tmpDir = Cache.CreateTemporaryDirectory ();
			var outputDir = Path.Combine (tmpDir, info.Template);
			DotNet.AssertNew (outputDir, info.Template, language: language.AsLanguageIdentifier ());
			var proj = Path.Combine (outputDir, $"{info.Template}.{language.AsFileExtension ()}");
			AssertCurrentTargetFramework (proj, platform);

			foreach (var item in itemTemplates)
				DotNet.AssertNew (outputDir, item.Template, "item_" + item.Template, language: language.AsLanguageIdentifier ());

			var properties = GetDefaultProperties ();
			var rv = DotNet.AssertBuild (proj, properties);
			var warnings = BinLog.GetBuildLogWarnings (rv.BinLogPath).FilterWarnings (platform).Select (v => v.Message);
			Assert.That (warnings, Is.Empty, $"Build warnings:\n\t{string.Join ("\n\t", warnings)}");

			if (info.Execute) {
				var runtimeIdentifiers = GetDefaultRuntimeIdentifier (platform);

				Assert.That (CanExecute (info.Platform, runtimeIdentifiers), Is.True, "Must be executable to execute!");

				// First add some code to exit the template if it launches successfully.
				InsertCodeToExitAppAfterLaunch (language, outputDir);

				// Build the sample
				rv = DotNet.AssertBuild (proj, properties);

				// There should still not be any warnings
				warnings = BinLog.GetBuildLogWarnings (rv.BinLogPath).FilterWarnings (platform).Select (v => v.Message);
				Assert.That (warnings, Is.Empty, $"Build warnings (2):\n\t{string.Join ("\n\t", warnings)}");

				var appPath = GetAppPath (proj, platform, runtimeIdentifiers);
				var appExecutable = GetNativeExecutable (platform, appPath);
				ExecuteWithMagicWordAndAssert (appExecutable);
			}
		}

		static void AssertCurrentTargetFramework (string projectPath, ApplePlatform platform)
		{
			var expectedTargetFramework = $"<TargetFramework>{platform.ToFramework (Configuration.DotNetTfm)}</TargetFramework>";
			Assert.That (File.ReadAllText (projectPath), Does.Contain (expectedTargetFramework), $"The generated project must target the current .NET TFM.");
		}

		static void InsertCodeToExitAppAfterLaunch (TemplateLanguage language, string outputDir)
		{
			switch (language) {
			case TemplateLanguage.CSharp:
				InsertCSharpCodeToExitAppAfterLaunch (outputDir);
				break;
			case TemplateLanguage.FSharp:
				InsertFSharpCodeToExitAppAfterLaunch (outputDir);
				break;
			case TemplateLanguage.VisualBasic:
				InsertVBCodeToExitAppAfterLaunch (outputDir);
				break;
			default:
				throw new NotImplementedException ($"'Inserting {language} code is not implemented.'");
			}
		}

		static void InsertCSharpCodeToExitAppAfterLaunch (string outputDir)
		{
			var mainFile = Path.Combine (outputDir, "Main.cs");
			var mainContents = File.ReadAllText (mainFile);
			var exitSampleWithSuccess = @"NSTimer.CreateScheduledTimer (1, (v) => {
Console.WriteLine (Environment.GetEnvironmentVariable (""MAGIC_WORD""));
Environment.Exit (0);
		});
		";
			var modifiedMainContents =
				mainContents.Replace ("// This is the main entry point of the application.",
					exitSampleWithSuccess);
			Assert.That (mainContents, Is.Not.EqualTo (modifiedMainContents), "Failed to modify the main content");
			File.WriteAllText (mainFile, modifiedMainContents);
		}

		static void InsertFSharpCodeToExitAppAfterLaunch (string outputDir)
		{
			var mainFile = Path.Combine (outputDir, "Main.fs");
			var mainContents = File.ReadAllText (mainFile);

			// Attention: The indentation is important in F#, so to avoid having to deal with that, put everything on a single line.
			var exitSampleWithSuccess =
				@"Foundation.NSTimer.CreateScheduledTimer(1, fun _ -> System.Console.WriteLine(System.Environment.GetEnvironmentVariable(""MAGIC_WORD"")); System.Environment.Exit(0)) |> ignore";

			var modifiedMainContents =
				mainContents.Replace ("// This is the main entry point of the application.",
					exitSampleWithSuccess);
			Assert.That (mainContents, Is.Not.EqualTo (modifiedMainContents), "Failed to modify the main content");
			File.WriteAllText (mainFile, modifiedMainContents);
		}

		static void InsertVBCodeToExitAppAfterLaunch (string outputDir)
		{
			var mainFile = Path.Combine (outputDir, "Main.vb");
			var mainContents = File.ReadAllText (mainFile);
			var exitSampleWithSuccess = @"Foundation.NSTimer.CreateScheduledTimer (1,
Sub (ByVal v)
	Console.WriteLine (Environment.GetEnvironmentVariable (""MAGIC_WORD""))
	Environment.Exit (0)
End Sub
	)
		";
			var modifiedMainContents =
				mainContents.Replace ("' This is the main entry point of the application.",
					exitSampleWithSuccess);
			Assert.That (mainContents, Is.Not.EqualTo (modifiedMainContents), "Failed to modify the main content");
			File.WriteAllText (mainFile, modifiedMainContents);
		}
	}
}
