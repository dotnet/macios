// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Mono.Cecil.Cil;
using MonoTouch.Tuner;

namespace AssemblyPreparerTests;

[TestFixture]
public class WarningConfigurationTests {
	[TestCase ("", false, "", "", ErrorHelper.WarningLevel.Warning)]
	[TestCase ("MT1234", false, "", "", ErrorHelper.WarningLevel.Disable)]
	[TestCase ("CS1234;IL1234,MT1234", true, "MT1234", "", ErrorHelper.WarningLevel.Disable)]
	[TestCase ("mt1234", false, "", "", ErrorHelper.WarningLevel.Disable)]
	[TestCase ("MM1234;CS1234;1234", false, "", "", ErrorHelper.WarningLevel.Warning)]
	[TestCase ("", true, "", "", ErrorHelper.WarningLevel.Error)]
	[TestCase ("", false, "IL1234; MT1234", "", ErrorHelper.WarningLevel.Error)]
	[TestCase ("", true, "", "MT1234", ErrorHelper.WarningLevel.Warning)]
	[TestCase ("", true, "MT1234", "MT1234", ErrorHelper.WarningLevel.Warning)]
	[TestCase ("", false, "MT1234", "MT1234", ErrorHelper.WarningLevel.Error)]
	[TestCase ("", false, "", "MT1234", ErrorHelper.WarningLevel.Warning)]
	public void WarningProperties (string noWarn, bool treatWarningsAsErrors, string warningsAsErrors, string warningsNotAsErrors, ErrorHelper.WarningLevel expected)
	{
		var log = new TestLogger { Platform = ApplePlatform.iOS };
		ErrorHelper.ConfigureMSBuildWarnings (log, "MT", noWarn, treatWarningsAsErrors, warningsAsErrors, warningsNotAsErrors);
		var warning = new ProductException (1234, false, "Test warning");
		Assert.That (warning.GetWarningLevel (log), Is.EqualTo (expected), "Warning severity");
		var error = new ProductException (1234, true, "Test error");
		Assert.That (error.GetWarningLevel (log), Is.EqualTo (ErrorHelper.WarningLevel.Error), "Errors cannot be suppressed or demoted");
	}

	[TestCase ("MM1234", ErrorHelper.WarningLevel.Disable)]
	[TestCase ("MT1234", ErrorHelper.WarningLevel.Warning)]
	public void MacWarningPrefix (string noWarn, ErrorHelper.WarningLevel expected)
	{
		var log = new TestLogger { Platform = ApplePlatform.MacOSX };
		ErrorHelper.ConfigureMSBuildWarnings (log, "MM", noWarn, false, "", "");
		Assert.That (ErrorHelper.GetWarningLevel (log, 1234), Is.EqualTo (expected));
	}

	[TestCase (ErrorHelper.WarningLevel.Disable, "", true, ErrorHelper.WarningLevel.Disable)]
	[TestCase (ErrorHelper.WarningLevel.Error, "", false, ErrorHelper.WarningLevel.Error)]
	[TestCase (ErrorHelper.WarningLevel.Error, "MT1234", true, ErrorHelper.WarningLevel.Disable)]
	[TestCase (ErrorHelper.WarningLevel.Warning, "", true, ErrorHelper.WarningLevel.Error)]
	public void BundlerOptions (ErrorHelper.WarningLevel legacyLevel, string noWarn, bool treatWarningsAsErrors, ErrorHelper.WarningLevel expected)
	{
		var log = new TestLogger { Platform = ApplePlatform.iOS };
		ErrorHelper.SetWarningLevel (log, legacyLevel, 1234);
		ErrorHelper.ConfigureMSBuildWarnings (log, "MT", noWarn, treatWarningsAsErrors, "", "");
		Assert.That (ErrorHelper.GetWarningLevel (log, 1234), Is.EqualTo (expected));
	}

	[Test]
	public void LoggerIsolation ()
	{
		var first = new TestLogger { Platform = ApplePlatform.iOS };
		var second = new TestLogger { Platform = ApplePlatform.iOS };
		ErrorHelper.ConfigureMSBuildWarnings (first, "MT", "", true, "", "");
		Assert.That (ErrorHelper.GetWarningLevel (first, 1234), Is.EqualTo (ErrorHelper.WarningLevel.Error));
		Assert.That (ErrorHelper.GetWarningLevel (second, 1234), Is.EqualTo (ErrorHelper.WarningLevel.Warning));
	}

	[TestCase ("unknown-optimization", 132)]
	[TestCase ("dead-code-elimination", 2003)]
	public void PromotedInitializationWarning (string optimization, int code)
	{
		const ApplePlatform platform = ApplePlatform.MacOSX;
		Configuration.IgnoreIfIgnoredPlatform (platform);
		var logger = new TestLogger { Platform = platform };
		var lines = new List<string> {
			"AreAnyAssembliesTrimmed=false",
			$"Platform={platform.AsString ()}",
			$"TargetFramework={TargetFramework.GetTargetFramework (platform)}",
			$"SdkDevPath={Configuration.XcodeLocation}",
			$"SdkVersion={Configuration.GetSdkVersion (platform)}",
			"Registrar=dynamic",
			$"Optimize={optimization}",
			$"MSBuildWarningsAsErrors=MM{code:0000}",
		};
		var exception = Assert.Throws<AggregateException> (() => new Xamarin.Linker.LinkerConfiguration (logger, lines, "warnings.txt") { AssemblyInfos = [] });
		var errors = exception.Flatten ().InnerExceptions;
		Assert.That (errors, Has.Count.EqualTo (1), "Initialization errors");
		Assert.That (errors [0], Is.InstanceOf<ProductException> ());
		Assert.That (((ProductException) errors [0]).Code, Is.EqualTo (code), "Promoted diagnostic");
	}

	[Test]
	public void PromotedStepWarning ()
	{
		var logger = new TestLogger { Platform = ApplePlatform.MacOSX };
		var configuration = CreateConfiguration (logger, 2387);
		configuration.Application.Optimizations.RemoveDynamicRegistrar = true;
		var directory = Xamarin.Cache.CreateTemporaryDirectory ();
		var assemblyPath = Path.Combine (directory, "Test.dll");
		using (var assembly = AssemblyDefinition.CreateAssembly (new AssemblyNameDefinition ("Test", new Version (1, 0)), "Test", ModuleKind.Dll)) {
			var module = assembly.MainModule;
			var platformReference = new AssemblyNameReference ("Microsoft.macOS", new Version (1, 0));
			module.AssemblyReferences.Add (platformReference);
			var runtime = new TypeReference ("ObjCRuntime", "Runtime", module, platformReference);
			var connectMethod = new MethodReference ("ConnectMethod", module.TypeSystem.Void, runtime);
			var type = new TypeDefinition ("", "Test", TypeAttributes.Public, module.TypeSystem.Object);
			module.Types.Add (type);
			var method = new MethodDefinition ("M", MethodAttributes.Public | MethodAttributes.Static, module.TypeSystem.Void);
			type.Methods.Add (method);
			method.Body.Instructions.Add (Instruction.Create (OpCodes.Call, connectMethod));
			method.Body.Instructions.Add (Instruction.Create (OpCodes.Ret));
			assembly.Write (assemblyPath);
		}
		using var loaded = AssemblyDefinition.ReadAssembly (assemblyPath);
		configuration.Assemblies.Add (loaded);

		new DetectApiUsageStep ().Process (configuration.DerivedLinkContext);

		Assert.That (logger.Errors.Select (v => v.Code), Does.Contain (2387), "Promoted step diagnostic");
	}

	[Test]
	public void PromotedResolverWarning ()
	{
		var logger = new TestLogger { Platform = ApplePlatform.MacOSX };
		var configuration = CreateConfiguration (logger, 129);
		var directory = Xamarin.Cache.CreateTemporaryDirectory ();
		var assemblyPath = Path.Combine (directory, "Test.dll");
		var symbolsPath = Path.Combine (directory, "Other.dll");
		WriteAssembly (assemblyPath);
		WriteAssembly (symbolsPath);
		File.Copy (Path.ChangeExtension (symbolsPath, ".pdb"), Path.ChangeExtension (assemblyPath, ".pdb"), true);

		var exception = Assert.Throws<AggregateException> (() => configuration.AssemblyResolver.Load (configuration.Application, assemblyPath));
		Assert.That (exception.InnerExceptions, Has.Count.EqualTo (1), "Resolver errors");
		Assert.That (exception.InnerExceptions [0], Is.InstanceOf<ProductException> ());
		Assert.That (((ProductException) exception.InnerExceptions [0]).Code, Is.EqualTo (129), "Promoted resolver diagnostic");

		static void WriteAssembly (string path)
		{
			using var assembly = AssemblyDefinition.CreateAssembly (new AssemblyNameDefinition (Path.GetFileNameWithoutExtension (path), new Version (1, 0)), Path.GetFileName (path), ModuleKind.Dll);
			var type = new TypeDefinition ("", "Test", TypeAttributes.Public, assembly.MainModule.TypeSystem.Object);
			assembly.MainModule.Types.Add (type);
			var method = new MethodDefinition ("M", MethodAttributes.Public | MethodAttributes.Static, assembly.MainModule.TypeSystem.Void);
			type.Methods.Add (method);
			var instruction = Instruction.Create (OpCodes.Ret);
			method.Body.Instructions.Add (instruction);
			method.DebugInformation.SequencePoints.Add (new SequencePoint (instruction, new Document (path + ".cs")) { StartLine = 1, StartColumn = 1, EndLine = 1, EndColumn = 2 });
			assembly.Write (path, new WriterParameters { WriteSymbols = true, SymbolWriterProvider = new PortablePdbWriterProvider () });
		}
	}

	static Xamarin.Linker.LinkerConfiguration CreateConfiguration (TestLogger logger, int warningCode)
	{
		const ApplePlatform platform = ApplePlatform.MacOSX;
		Configuration.IgnoreIfIgnoredPlatform (platform);
		var lines = new List<string> {
			"AreAnyAssembliesTrimmed=true",
			$"Platform={platform.AsString ()}",
			"PlatformAssembly=Microsoft.macOS.dll",
			$"TargetFramework={TargetFramework.GetTargetFramework (platform)}",
			$"SdkDevPath={Configuration.XcodeLocation}",
			$"SdkVersion={Configuration.GetSdkVersion (platform)}",
			"Registrar=dynamic",
			$"MSBuildWarningsAsErrors=MM{warningCode:0000}",
		};
		return new Xamarin.Linker.LinkerConfiguration (logger, lines, "warnings.txt") { AssemblyInfos = [] };
	}

	[TestCase (ApplePlatform.iOS, "MT")]
	[TestCase (ApplePlatform.MacOSX, "MM")]
	public void ConfigurationRoundTrip (ApplePlatform platform, string prefix)
	{
		Configuration.IgnoreIfIgnoredPlatform (platform);
		var logger = new TestLogger { Platform = platform };
		var lines = new List<string> {
			"AreAnyAssembliesTrimmed=false",
			$"Platform={platform.AsString ()}",
			$"TargetFramework={TargetFramework.GetTargetFramework (platform)}",
			$"SdkDevPath={Configuration.XcodeLocation}",
			$"SdkVersion={Configuration.GetSdkVersion (platform)}",
			"Registrar=dynamic",
			$"MSBuildNoWarn=CS1234,{prefix}1234",
			"MSBuildTreatWarningsAsErrors=true",
			$"MSBuildWarningsAsErrors={prefix}1235",
			$"MSBuildWarningsNotAsErrors={prefix}1236",
		};
		var configuration = new Xamarin.Linker.LinkerConfiguration (logger, lines, "warnings.txt") { AssemblyInfos = [] };
		AssertLevels (configuration.Application);
		AssertLevels (logger);

		var saved = new List<string> ();
		configuration.Save (saved);
		foreach (var line in lines.Where (v => v.StartsWith ("MSBuild", StringComparison.Ordinal)))
			Assert.That (saved, Does.Contain (line), "Saved warning property");

		var replay = new Xamarin.Linker.LinkerConfiguration (ConsoleLog.Instance, saved, "warnings.txt") { AssemblyInfos = [] };
		AssertLevels (replay.Application);

		var previousError = Console.Error;
		var previousOutput = Console.Out;
		using var errorOutput = new StringWriter ();
		using var warningOutput = new StringWriter ();
		try {
			Console.SetError (errorOutput);
			Console.SetOut (warningOutput);
			replay.Application.LogError (new ProductException (1235, false, "Test warning"));
			replay.Logger.LogError (new ProductException (1235, false, "Direct warning"));
			replay.Application.LogWarning (new ProductException (1236, false, "Exempt warning"));
			replay.Logger.LogWarning (new ProductException (1236, false, "Direct exempt warning"));
			replay.Application.LogWarning (new ProductException (1234, false, "Suppressed warning"));
			replay.Logger.LogWarning (new ProductException (1234, false, "Direct suppressed warning"));
			replay.Application.LogError (new ProductException (1234, false, "Suppressed promoted warning"));
			replay.Logger.LogError (new ProductException (1234, false, "Direct suppressed promoted warning"));
			Xamarin.Linker.LinkerConfiguration.Report (replay.Context, new ProductException (1234, false, "Suppressed replay warning"));
		} finally {
			Console.SetError (previousError);
			Console.SetOut (previousOutput);
		}
		Assert.That (errorOutput.ToString ().Split (Environment.NewLine, StringSplitOptions.RemoveEmptyEntries), Is.EqualTo (new [] {
			$"error {prefix}1235: Test warning",
			$"error {prefix}1235: Direct warning",
		}), "Promoted console diagnostics");
		Assert.That (warningOutput.ToString ().Split (Environment.NewLine, StringSplitOptions.RemoveEmptyEntries), Is.EqualTo (new [] {
			$"warning {prefix}1236: Exempt warning",
			$"warning {prefix}1236: Direct exempt warning",
		}), "Exempt console diagnostics");

		void AssertLevels (IToolLog log)
		{
			Assert.That (ErrorHelper.GetWarningLevel (log, 1234), Is.EqualTo (ErrorHelper.WarningLevel.Disable), "Suppressed warning");
			Assert.That (ErrorHelper.GetWarningLevel (log, 1235), Is.EqualTo (ErrorHelper.WarningLevel.Error), "Explicit promotion");
			Assert.That (ErrorHelper.GetWarningLevel (log, 1236), Is.EqualTo (ErrorHelper.WarningLevel.Warning), "Exempt warning");
			Assert.That (ErrorHelper.GetWarningLevel (log, 1237), Is.EqualTo (ErrorHelper.WarningLevel.Error), "Global promotion");
			Assert.That (ErrorHelper.GetWarningLevel (log, 4178), Is.EqualTo (ErrorHelper.WarningLevel.Disable), "Default suppression");
		}
	}
}
