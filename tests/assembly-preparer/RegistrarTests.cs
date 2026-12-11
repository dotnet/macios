// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using MonoTouch.Tuner;
using Xamarin.Linker;

namespace AssemblyPreparerTests;

public class RegistrarTests : BaseClass {
	[TestCase ("", "", true)]
	[TestCase ("", ".0", true)]
	[TestCase ("", ".0.0", true)]
	[TestCase (".0", "", true)]
	[TestCase (".0", ".0", true)]
	[TestCase (".0", ".0.0", true)]
	[TestCase (".0.0", "", true)]
	[TestCase (".0.0", ".0", true)]
	[TestCase (".0.0", ".0.0", true)]
	[TestCase ("", ".1", false)]
	[TestCase (".0", ".1", false)]
	[TestCase (".0.0", ".0.1", false)]
	[TestCase (".1", "", true)]
	[TestCase (".1", ".0", true)]
	[TestCase (".0.1", ".0.0", true)]
	public void SdkVersionComponents (string sdkSuffix, string introducedSuffix, bool available)
	{
		var platform = ApplePlatform.MacCatalyst;
		Configuration.IgnoreIfIgnoredPlatform (platform);

		var sdk = Version.Parse (Configuration.GetSdkVersion (platform));
		var version = $"{sdk.Major}.{sdk.Minor}";
		var sdkVersion = version + sdkSuffix;
		var introducedVersion = version + introducedSuffix;
		var code = $$"""
			using Foundation;
			using System.Runtime.Versioning;

			[SupportedOSPlatform ("maccatalyst{{introducedVersion}}")]
			class IntroducedType : NSObject {
			}

			class DerivedType : IntroducedType {
			}

			class Consumer : NSObject {
				[Export ("consume:")]
				public void Consume (IntroducedType value) {}

				[Export ("produce")]
				public IntroducedType Produce () => null;

				[Export ("value")]
				public IntroducedType Value { get; set; }
			}
			""";

		using var preparer = CreatePreparer (platform, p => {
			p.Registrar = RegistrarMode.ManagedStatic;
			// Override only the registrar's version, after the native SDK has been located and mapped.
			p.Configuration.Application.SdkVersion = Version.Parse (sdkVersion);
		}, code, out _, extraConfig: $"UnmanagedCallersOnlyMapPath={Path.Combine (Xamarin.Cache.CreateTemporaryDirectory (), "uco.txt")}");
		var logger = (TestLogger) preparer.Configuration.Logger;
		if (available) {
			AssertPrepare (preparer);
			Assert.That (logger.Errors, Is.Empty, "Registrar errors");
		} else {
			preparer.Prepare (out _);
			var errors = logger.Errors.Where (v => v.Code == 4162 && v.Message.Contains ("'IntroducedType'")).ToArray ();
			foreach (var usage in new [] { "a base type of DerivedType", "a parameter in Consumer.Consume", "a return type in Consumer.Produce", "the property type of Consumer.Value" }) {
				Assert.That (errors.Select (v => v.Message), Has.Some.Contains ($"used as {usage}"), usage);
			}
			foreach (var error in errors) {
				Assert.That (error.Message, Does.Contain ($"not available in MacCatalyst {sdkVersion} (it was introduced in MacCatalyst {introducedVersion})"), "Version diagnostic");
			}
		}
	}

	[TestCase ("System.DayOfWeek", "System.DayOfWeek")]
	[TestCase ("int", "System.Int32")]
	[TestCase ("object", "System.Object")]
	[TestCase ("Wrapper<int>", "System.Int32")]
	public void NonNativeGenericArgument (string argumentType, string invalidType)
	{
		var code = $$"""
		using Foundation;

		class Wrapper<T> : NSObject {
		}

		class MyClass : NSObject {
			[Export ("value")]
			public Wrapper<{{argumentType}}> Value => null;
		}
		""";

		using var preparer = CreatePreparer (ApplePlatform.MacOSX, p => p.Registrar = RegistrarMode.ManagedStatic, code, out _,
			extraConfig: $"UnmanagedCallersOnlyMapPath={Path.Combine (Xamarin.Cache.CreateTemporaryDirectory (), "uco.txt")}");
		preparer.Prepare (out _);

		var logger = (TestLogger) preparer.Configuration.Logger;
		var exception = logger.Errors.Single (v => v.Code == 4138);
		var innerException = exception.InnerException as ProductException;
		Assert.That (innerException?.Code, Is.EqualTo (4167), "Generic argument error");
		Assert.That (innerException?.Message, Does.Contain ($"doesn't implement INativeObject ({invalidType})"), "Invalid generic argument");
	}

	[Test]
	public void SupportedGenericSignatures ()
	{
		var code = """
		using Foundation;

		class Wrapper<T> : NSObject {
		}

		class EnumWrapper : Wrapper<System.DayOfWeek> {
		}

		class MyClass : NSObject {
			[Export ("nativeObject")]
			public Wrapper<NSObject> NativeObject => null;

			[Export ("protocol")]
			public Wrapper<INSFileManagerDelegate> Protocol => null;

			[Export ("specialized")]
			public EnumWrapper Specialized => null;
		}
		""";

		using var preparer = CreatePreparer (ApplePlatform.MacOSX, p => p.Registrar = RegistrarMode.ManagedStatic, code, out _,
			extraConfig: $"UnmanagedCallersOnlyMapPath={Path.Combine (Xamarin.Cache.CreateTemporaryDirectory (), "uco.txt")}");
		AssertPrepare (preparer);
		var logger = (TestLogger) preparer.Configuration.Logger;
		Assert.That (logger.Errors, Is.Empty, "Registrar errors");
	}

	[TestCase (ApplePlatform.iOS)]
	[TestCase (ApplePlatform.MacCatalyst)]
	public void TrimmedModelProtocolConformance (ApplePlatform platform)
	{
		var code = @"
		using System;
		using Foundation;
		using ObjCRuntime;
		using UIKit;

		[Protocol (Name = ""MyProtocol"")]
		public interface IMyProtocol {
		}

		[Protocol (Name = ""MyTrimmedProtocol"", WrapperType = typeof (MyTrimmedProtocolWrapper))]
		public interface IMyTrimmedProtocol : INativeObject, IDisposable {
		}

		internal sealed class MyTrimmedProtocolWrapper : BaseWrapper, IMyTrimmedProtocol {
			public MyTrimmedProtocolWrapper (IntPtr handle, bool owns) : base (handle, owns) { }
		}

		[Protocol (Name = ""MyRetainedProtocol"", WrapperType = typeof (MyRetainedProtocolWrapper))]
		public interface IMyRetainedProtocol : INativeObject, IDisposable {
		}

		internal sealed class MyRetainedProtocolWrapper : BaseWrapper, IMyRetainedProtocol {
			public MyRetainedProtocolWrapper (IntPtr handle, bool owns) : base (handle, owns) { }
		}

		[ObjectiveCFramework (""TestFramework"")]
		[Protocol (Name = ""MyExternalProtocol"", WrapperType = typeof (MyExternalProtocolWrapper))]
		public interface IMyExternalProtocol : INativeObject, IDisposable {
		}

		internal sealed class MyExternalProtocolWrapper : BaseWrapper, IMyExternalProtocol {
			public MyExternalProtocolWrapper (IntPtr handle, bool owns) : base (handle, owns) { }
		}

		public class MyClass : UIWindowSceneDelegate, IMyProtocol, IMyTrimmedProtocol, IMyRetainedProtocol, IMyExternalProtocol {
		}
		";
		var tempDir = Xamarin.Cache.CreateTemporaryDirectory ();
		var config = $@"
		AssemblyName=Microsoft.{platform.AsString ()}.dll
		CacheDirectory={tempDir}
		TypeMapAssemblyName=_TypeMap
		TypeMapOutputDirectory={Path.Combine (tempDir, "typemaps")}
		UnmanagedCallersOnlyMapPath={Path.Combine (tempDir, "uco.txt")}
		";
		using var preparer = CreatePreparer (platform, p => p.Registrar = RegistrarMode.TrimmableStatic,
			code, out _, extraConfig: config, hotReloadCompatibleBuild: true);
		AssertPrepare (preparer);

		var postDir = Path.Combine (tempDir, "post");
		var infos = preparer.Assemblies.Select (v => new AssemblyPreparerInfo (v.OutputPath, Path.Combine (postDir, Path.GetFileName (v.OutputPath)), v.OriginalInputPath, v.IsTrimmable, v.TrimMode))
			.Concat (preparer.AddedAssemblies.Select (v => new AssemblyPreparerInfo (v.Path, Path.Combine (postDir, Path.GetFileName (v.Path)), true, "link")))
			.ToArray ();
		var configPath = Path.Combine (Path.GetFullPath (Path.Combine (preparer.IntermediateOutputPath, "..")), "config.txt");
		var logger = new TestLogger { Platform = platform };
		using var postprocessor = new AssemblyPreparer (logger, infos, configPath) { Registrar = RegistrarMode.TrimmableStatic };
		postprocessor.Configuration.Application.IsPostProcessingAssemblies = true;
		var resolver = new DefaultAssemblyResolver ();
		foreach (var directory in preparer.Assemblies.Select (v => Path.GetDirectoryName (v.InputPath) ?? throw new InvalidOperationException (v.InputPath)).Distinct ())
			resolver.AddSearchDirectory (directory);
		postprocessor.Configuration.Application.PreTrimAssemblyResolver = resolver;

		var context = postprocessor.Configuration.DerivedLinkContext;
		new LoadAssembliesStep ().Process (context);
		var platformAssembly = context.GetAssemblies ().Single (v => v.Name.Name == $"Microsoft.{platform.AsString ()}");
		platformAssembly.MainModule.GetType ("UIKit.UIWindowSceneDelegate").Interfaces.Clear ();
		platformAssembly.MainModule.Types.Remove (platformAssembly.MainModule.GetType ("UIKit.IUIWindowSceneDelegate"));
		var userAssembly = context.GetAssemblies ().Single (v => v.Name.Name == "Test");
		userAssembly.MainModule.GetType ("MyClass").Interfaces.Clear ();
		userAssembly.MainModule.Types.Remove (userAssembly.MainModule.GetType ("IMyProtocol"));
		userAssembly.MainModule.Types.Remove (userAssembly.MainModule.GetType ("IMyTrimmedProtocol"));
		userAssembly.MainModule.Types.Remove (userAssembly.MainModule.GetType ("IMyExternalProtocol"));
		new ManagedRegistrarStep ().Process (context);
		new RegistrarStep ().Process (context);

		Assert.That (logger.Errors, Is.Empty, "Postprocessing errors");
		var header = File.ReadAllLines (Path.Combine (tempDir, "registrar.h"));
		var declaration = header.Single (v => v.StartsWith ("@interface MyClass :"));
		Assert.That (declaration, Does.Contain ("UIWindowSceneDelegate"), "Native protocol conformance");
		Assert.That (declaration, Does.Not.Contain ("MyProtocol"), "Trimmed managed protocol conformance");
		Assert.That (declaration, Does.Not.Contain ("MyTrimmedProtocol"), "Trimmed protocol with wrapper");
		Assert.That (declaration, Does.Contain ("MyRetainedProtocol"), "Retained protocol with trimmed conformance");
		Assert.That (declaration, Does.Not.Contain ("MyExternalProtocol"), "Trimmed external framework protocol");
		Assert.That (header, Has.Some.StartsWith ("@protocol MyRetainedProtocol"), "Retained protocol declaration");
	}

	[TestCase (RegistrarMode.Static)]
	[TestCase (RegistrarMode.ManagedStatic)]
	public void RetainCountExport (RegistrarMode registrar)
	{
		var code = """
			using Foundation;
			using ObjCRuntime;

			class MethodExport : NSObject {
				[Export ("retainCount")]
				public nuint GetRetainCount () => 0;
			}

			class PropertyExport : NSObject {
				[Export ("retainCount")]
				public nuint Count => 0;

				[Export ("retainCount")]
				public nuint GetRetainCount () => 0;
			}

			[Category (typeof (NSObject))]
			static class RetainCountCategory {
				[Export ("retainCount")]
				public static nuint GetRetainCount (this NSObject self) => 0;
			}
			""";

		using var preparer = CreatePreparer (ApplePlatform.iOS, p => p.Registrar = registrar, code, out _,
			extraConfig: $"UnmanagedCallersOnlyMapPath={Path.Combine (Xamarin.Cache.CreateTemporaryDirectory (), "uco.txt")}");
		preparer.Prepare (out _);
		if (registrar == RegistrarMode.Static)
			new Xamarin.Linker.RegistrarStep ().Process (preparer.Configuration.DerivedLinkContext);

		var logger = (TestLogger) preparer.Configuration.Logger;
		Assert.That (logger.Errors.Where (v => v.Code == 4199).Select (v => v.Message), Is.EquivalentTo (new [] {
			"Cannot export the instance selector 'retainCount' on the member 'MethodExport.GetRetainCount()' because the garbage collector must be able to call it without running managed code.",
			"Cannot export the instance selector 'retainCount' on the member 'PropertyExport.get_Count()' because the garbage collector must be able to call it without running managed code.",
			"Cannot export the instance selector 'retainCount' on the member 'PropertyExport.GetRetainCount()' because the garbage collector must be able to call it without running managed code.",
			"Cannot export the instance selector 'retainCount' on the member 'RetainCountCategory.GetRetainCount(Foundation.NSObject)' because the garbage collector must be able to call it without running managed code.",
		}), "Error messages");
	}

	[TestCase (RegistrarMode.Static)]
	[TestCase (RegistrarMode.ManagedStatic)]
	public void RetainCountDeclaration (RegistrarMode registrar)
	{
		var code = """
			using Foundation;
			using ObjCRuntime;

			class StaticMethodExport : NSObject {
				[Export ("retainCount")]
				public static nuint GetRetainCount () => 0;
			}

			class StaticPropertyExport : NSObject {
				[Export ("retainCount")]
				public static nuint Count => 0;
			}

			[Register ("NativeRetainCount", true)]
			class NativeRetainCount : NSObject {
				[Export ("retainCount")]
				public nuint GetRetainCount () => 0;
			}

			[Protocol]
			interface IRetainCount {
				[Export ("retainCount")]
				nuint GetRetainCount ();
			}
			""";

		using var preparer = CreatePreparer (ApplePlatform.iOS, p => p.Registrar = registrar, code, out _,
			extraConfig: $"UnmanagedCallersOnlyMapPath={Path.Combine (Xamarin.Cache.CreateTemporaryDirectory (), "uco.txt")}");
		AssertPrepare (preparer);
		if (registrar == RegistrarMode.Static)
			new Xamarin.Linker.RegistrarStep ().Process (preparer.Configuration.DerivedLinkContext);

		var logger = (TestLogger) preparer.Configuration.Logger;
		Assert.That (logger.Errors, Is.Empty, "Errors");
	}

	static CustomAttribute CreateSuppression (ModuleDefinition module, string checkId, string attributeName = "UnconditionalSuppressMessageAttribute")
	{
		var attributeType = new TypeReference ("System.Diagnostics.CodeAnalysis", attributeName, module, module.TypeSystem.CoreLibrary);
		var constructor = new MethodReference (".ctor", module.TypeSystem.Void, attributeType) { HasThis = true };
		constructor.Parameters.Add (new ParameterDefinition (module.TypeSystem.String));
		constructor.Parameters.Add (new ParameterDefinition (module.TypeSystem.String));
		var attribute = new CustomAttribute (constructor);
		attribute.ConstructorArguments.Add (new CustomAttributeArgument (module.TypeSystem.String, "Registrar"));
		attribute.ConstructorArguments.Add (new CustomAttributeArgument (module.TypeSystem.String, checkId));
		return attribute;
	}

	[TestCase (ApplePlatform.iOS, "MT4179", true)]
	[TestCase (ApplePlatform.TVOS, "MT4179", true)]
	[TestCase (ApplePlatform.MacCatalyst, "MT4179", true)]
	[TestCase (ApplePlatform.MacOSX, "MM4179", true)]
	[TestCase (ApplePlatform.iOS, "MX4179", true)]
	[TestCase (ApplePlatform.TVOS, "MX4179", true)]
	[TestCase (ApplePlatform.MacCatalyst, "MX4179", true)]
	[TestCase (ApplePlatform.MacOSX, "MX4179", true)]
	[TestCase (ApplePlatform.iOS, "MT4179:Abstract native object", true)]
	[TestCase (ApplePlatform.iOS, "MM4179:Abstract native object", true)]
	[TestCase (ApplePlatform.MacOSX, "MX4179:Abstract native object", true)]
	[TestCase (ApplePlatform.iOS, "MM4179", true)]
	[TestCase (ApplePlatform.MacOSX, "MT4179", true)]
	[TestCase (ApplePlatform.iOS, "MT4178", false)]
	[TestCase (ApplePlatform.iOS, "MT41790", false)]
	[TestCase (ApplePlatform.iOS, "MX4178", false)]
	[TestCase (ApplePlatform.iOS, "MM41790", false)]
	[TestCase (ApplePlatform.iOS, "IL4179", false)]
	[TestCase (ApplePlatform.iOS, "4179", false)]
	[TestCase (ApplePlatform.iOS, "", false)]
	public void SuppressionCheckId (ApplePlatform platform, string checkId, bool expected)
	{
		using var assembly = AssemblyDefinition.CreateAssembly (new AssemblyNameDefinition ("Test", new Version (1, 0)), "Test", ModuleKind.Dll);
		var module = assembly.MainModule;
		var type = new TypeDefinition ("Test", "MyClass", TypeAttributes.Public, module.TypeSystem.Object);
		module.Types.Add (type);
		var method = new MethodDefinition ("Method", MethodAttributes.Public, module.TypeSystem.Void);
		type.Methods.Add (method);
		method.CustomAttributes.Add (CreateSuppression (module, checkId));
		var logger = new TestLogger { Platform = platform };

		Assert.That (ErrorHelper.IsWarningSuppressed (logger, 4179, method), Is.EqualTo (expected));
	}

	[TestCase ("method", true, false)]
	[TestCase ("property", false, true)]
	[TestCase ("getter", false, true)]
	[TestCase ("type", true, true)]
	[TestCase ("enclosing-type", true, true)]
	[TestCase ("assembly", true, true)]
	[TestCase ("module", true, true)]
	[TestCase ("global-method", true, false)]
	[TestCase ("global-property", false, true)]
	[TestCase ("global-type", true, true)]
	[TestCase ("other-method", false, false)]
	[TestCase ("other-global-method", false, false)]
	[TestCase ("invalid-scope", false, false)]
	[TestCase ("missing-target", false, false)]
	[TestCase ("suppress-message", false, false)]
	public void SuppressionScope (string scope, bool suppressMethod, bool suppressGetter)
	{
		using var assembly = AssemblyDefinition.CreateAssembly (new AssemblyNameDefinition ("Test", new Version (1, 0)), "Test", ModuleKind.Dll);
		var module = assembly.MainModule;
		var outer = new TypeDefinition ("Test", "Outer", TypeAttributes.Public, module.TypeSystem.Object);
		module.Types.Add (outer);
		var type = new TypeDefinition ("", "MyClass", TypeAttributes.NestedPublic, module.TypeSystem.Object);
		outer.NestedTypes.Add (type);
		var method = new MethodDefinition ("Method", MethodAttributes.Public, module.TypeSystem.Void);
		type.Methods.Add (method);
		var otherMethod = new MethodDefinition ("OtherMethod", MethodAttributes.Public, module.TypeSystem.Void);
		type.Methods.Add (otherMethod);
		var getter = new MethodDefinition ("get_Property", MethodAttributes.Public | MethodAttributes.SpecialName, module.TypeSystem.Object) {
			IsGetter = true,
		};
		type.Methods.Add (getter);
		var property = new PropertyDefinition ("Property", PropertyAttributes.None, module.TypeSystem.Object) { GetMethod = getter };
		type.Properties.Add (property);
		var attribute = CreateSuppression (module, "MT4179", scope == "suppress-message" ? "SuppressMessageAttribute" : "UnconditionalSuppressMessageAttribute");
		ICustomAttributeProvider provider = scope switch {
			"property" => property,
			"getter" => getter,
			"type" => type,
			"enclosing-type" => outer,
			"module" => module,
			"other-method" => otherMethod,
			"assembly" or "global-method" or "global-property" or "global-type" or "other-global-method" or "invalid-scope" or "missing-target" => assembly,
			_ => method,
		};
		if (scope.StartsWith ("global-", StringComparison.Ordinal) || scope == "other-global-method" || scope == "invalid-scope" || scope == "missing-target") {
			var targetScope = scope == "global-type" ? "type" : scope == "invalid-scope" ? "namespace" : "member";
			var target = scope switch {
				"global-type" => "~T:Test.Outer",
				"global-property" => "~P:Test.Outer.MyClass.Property",
				"other-global-method" => "~M:Test.Outer.MyClass.OtherMethod",
				_ => "~M:Test.Outer.MyClass.Method",
			};
			attribute.Properties.Add (new CustomAttributeNamedArgument ("Scope", new CustomAttributeArgument (module.TypeSystem.String, targetScope)));
			if (scope != "missing-target")
				attribute.Properties.Add (new CustomAttributeNamedArgument ("Target", new CustomAttributeArgument (module.TypeSystem.String, target)));
		}
		provider.CustomAttributes.Add (attribute);
		var logger = new TestLogger { Platform = ApplePlatform.iOS };

		Assert.That (ErrorHelper.IsWarningSuppressed (logger, 4179, method), Is.EqualTo (suppressMethod), "Method");
		Assert.That (ErrorHelper.IsWarningSuppressed (logger, 4179, getter), Is.EqualTo (suppressGetter), "Getter");
	}

	[TestCase (false, false)]
	[TestCase (true, false)]
	[TestCase (true, true)]
	public void SuppressRegistrarWarning (bool suppress, bool warnAsError)
	{
		var attribute = suppress ? @"[System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage (""Registrar"", ""MT4179"")]" : "";
		var code = $@"
		using Foundation;
		using ObjCRuntime;

		abstract class NativeObject : INativeObject {{
			public NativeHandle Handle => default;
			protected NativeObject (NativeHandle handle, bool owns) {{ }}
		}}

		class MyClass : NSObject {{
			{attribute}
			[Export (""method:"")]
			public void Method (NativeObject value) {{ }}
		}}
		";
		var config = $"UnmanagedCallersOnlyMapPath={Path.Combine (Xamarin.Cache.CreateTemporaryDirectory (), "uco.txt")}";
		if (warnAsError)
			config += "\nWarnAsError=4179";
		using var preparer = CreatePreparer (ApplePlatform.iOS, p => p.Registrar = RegistrarMode.ManagedStatic, code, out var testInfo, extraConfig: config);
		AssertPrepare (preparer);
		var logger = (TestLogger) preparer.Configuration.Logger;
		Assert.That (logger.Errors, Is.Empty, "Preparation errors");
		Assert.That (logger.Warnings.Count (v => v.Code == 4179), Is.EqualTo (suppress ? 0 : 1));

		var context = preparer.Configuration.DerivedLinkContext;
		var assembly = context.GetAssemblies ().Single (v => v.Name.Name == "Test");
		var method = assembly.MainModule.Types.Single (v => v.Name == "MyClass").Methods.Single (v => v.Name == "Method");
		var application = preparer.Configuration.Application;
		ErrorHelper.SetWarningLevel (application, ErrorHelper.WarningLevel.Error, 4179);
		var expectedLevel = suppress ? ErrorHelper.WarningLevel.Disable : ErrorHelper.WarningLevel.Error;
		Assert.That (ErrorHelper.CreateWarning (application, 4179, method, "Test warning").GetWarningLevel (application), Is.EqualTo (expectedLevel), "Warnings as errors");
		Assert.That (ErrorHelper.CreateError (application, 4179, method, "Test error").GetWarningLevel (application), Is.EqualTo (ErrorHelper.WarningLevel.Error), "Actual errors cannot be suppressed");

		// Simulate the trimmer removing the attribute and read the suppression from the original assembly.
		var resolver = new DefaultAssemblyResolver ();
		resolver.AddSearchDirectory (Path.GetDirectoryName (testInfo.InputPath));
		application.PreTrimAssemblyResolver = resolver;
		application.IsPostProcessingAssemblies = true;
		var suppression = method.CustomAttributes.SingleOrDefault (v => v.AttributeType.Name == "UnconditionalSuppressMessageAttribute");
		if (suppression is not null)
			method.CustomAttributes.Remove (suppression);
		var warning = ErrorHelper.CreateWarning (application, 4179, method, "Test warning after trimming");
		Assert.That (warning.GetWarningLevel (application), Is.EqualTo (expectedLevel), "Post-trim suppression");
		if (suppress) {
			ErrorHelper.Show (application, warning);
			Xamarin.Linker.LinkerConfiguration.Report (context, warning);
			Assert.That (logger.Warnings, Is.Empty, "Suppressed warnings are not logged");
			Assert.That (logger.Errors, Is.Empty, "Suppressed warnings are not promoted to errors");
		}
	}

	[TestCase ("none")]
	[TestCase ("method")]
	[TestCase ("type")]
	[TestCase ("assembly")]
	public void BlockSignatureSuppression (string scope)
	{
		var code = """
			using ObjCRuntime;

			public abstract class NativeObject : INativeObject {
				public NativeHandle Handle => default;
			}

			public delegate NativeObject Callback (NativeObject value);

			public class BlockFactory {
				[BindingImpl (BindingImplOptions.Optimizable)]
				public static void Create (Callback callback) {
					var block = new BlockLiteral ();
					block.SetupBlock (callback, callback);
				}
			}
			""";
		using var preparer = CreatePreparer (ApplePlatform.iOS, p => {
			p.Registrar = RegistrarMode.Static;
			p.Optimizations.OptimizeBlockLiteralSetupBlock = true;
		}, code, out _);
		var context = preparer.Configuration.DerivedLinkContext;
		new LoadAssembliesStep ().Process (context);
		var application = preparer.Configuration.Application;
		var assembly = context.GetAssemblies ().Single (v => v.Name.Name == "Test");
		var callback = assembly.MainModule.GetType ("Callback");
		var invoke = callback.Methods.Single (v => v.Name == "Invoke");
		ICustomAttributeProvider provider = scope switch {
			"type" => callback,
			"assembly" => assembly,
			_ => invoke,
		};
		if (scope != "none") {
			provider.CustomAttributes.Add (CreateSuppression (assembly.MainModule, "MX4179"));
			ErrorHelper.SetWarningLevel (application, ErrorHelper.WarningLevel.Error, 4179);
		}

		new Xamarin.Linker.Steps.OptimizeGeneratedCodeStep ().Process (context);
		var create = assembly.MainModule.GetType ("BlockFactory").Methods.Single (v => v.Name == "Create");
		var signatures = create.Body.Instructions.Where (v => v.OpCode == Mono.Cecil.Cil.OpCodes.Ldstr).Select (v => (string) v.Operand);
		Assert.That (signatures, Does.Contain ("@@:@"), "Block trampoline signature");
		var logger = (TestLogger) preparer.Configuration.Logger;
		Assert.That (logger.Errors, Is.Empty, "Errors");
		Assert.That (logger.Warnings.Count (v => v.Code == 4179), Is.EqualTo (scope == "none" ? 2 : 0), "Return and parameter warnings");
		if (scope == "none")
			Assert.That (logger.Warnings.Where (v => v.Code == 4179).Select (v => v.Message), Has.All.Contains ("Callback.Invoke"), "Warning method context");
	}

	[Test]
	public void SuppressionAfterTrimming ()
	{
		var registrar = RegistrarMode.Static;
		var code = @"
		using Foundation;
		using ObjCRuntime;

		[System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage (""Registrar"", ""MX4179"")]
		class MyClass : NSObject {
			[Export (""method:"")]
			public void Method (NativeObject value) { }
		}

		abstract class NativeObject : INativeObject {
			public NativeHandle Handle => default;
			protected NativeObject (NativeHandle handle, bool owns) { }
		}
		";
		var config = @"
		WarnAsError=4179
		LibMonoLinkMode=static
		LibXamarinLinkMode=static
		TargetArchitectures=ARM64
		AssemblyName=Test.dll
		";
		using var preparer = CreatePreparer (ApplePlatform.iOS, p => p.Registrar = registrar, code, out var testInfo, extraConfig: config);
		AssertPrepare (preparer);
		var directory = Path.GetDirectoryName (testInfo.InputPath) ?? throw new InvalidOperationException ("Missing test assembly directory.");
		var strippedPath = Path.Combine (directory, "stripped", "Test.dll");
		Directory.CreateDirectory (Path.GetDirectoryName (strippedPath) ?? throw new InvalidOperationException ("Missing stripped assembly directory."));
		using (var assembly = AssemblyDefinition.ReadAssembly (testInfo.OutputPath)) {
			assembly.MainModule.Types.Single (v => v.Name == "MyClass").CustomAttributes.Clear ();
			assembly.Write (strippedPath);
		}

		var infos = preparer.Assemblies.Select (v => new AssemblyPreparerInfo (
			v == testInfo ? strippedPath : v.OutputPath,
			Path.Combine (directory, "post", Path.GetFileName (v.InputPath)), v.IsTrimmable, v.TrimMode)).ToArray ();
		var logger = new TestLogger { Platform = ApplePlatform.iOS };
		var configPath = Path.Combine (Path.GetFullPath (Path.Combine (preparer.IntermediateOutputPath, "..")), "config.txt");
		using var postprocessor = new AssemblyPreparer (logger, infos, configPath) { Registrar = registrar };
		postprocessor.PreTrimAssemblies.AddRange (preparer.Assemblies.Select (v => v.InputPath));
		Assert.That (postprocessor.PostProcess (out var exceptions), Is.True, string.Join ("\n", exceptions));
		Assert.That (logger.Errors, Is.Empty, "Postprocessing errors");
		Assert.That (logger.Warnings.Where (v => v.Code == 4179), Is.Empty, "Post-trim suppression");
	}

	[TestCase (false)]
	[TestCase (true)]
	public void ModelClassAsGenericArgument (bool suppress)
	{
		var attribute = suppress ? @"[System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage (""Registrar"", ""MT4192"")]" : "";
		var code = @"
		using Foundation;
		using ObjCRuntime;

		class MyClass : NSObject {
			" + attribute + @"
			[Export (""sessionOptions"")]
			public NSDictionary<NSString, NSFileManagerDelegate> GetSessionOptions ()
			{
				throw new System.NotImplementedException ();
			}
		}
		";

		using var preparer = CreatePreparer (ApplePlatform.iOS, p => p.Registrar = RegistrarMode.ManagedStatic, code, out _);
		preparer.Prepare (out _);

		var logger = (TestLogger) preparer.Configuration.Logger;
		var exception = logger.Errors.Single (v => v.Code == 4192);
		Assert.That (exception.Message, Is.EqualTo ("The registrar cannot use the model class 'Foundation.NSFileManagerDelegate' as a generic type argument in the generic type 'Foundation.NSDictionary`2<Foundation.NSString,Foundation.NSFileManagerDelegate>'. Use the protocol interface instead of the model class."));
	}

	[Test]
	public void ProtocolInterfaceAsGenericArgument ()
	{
		var code = @"
		using Foundation;
		using ObjCRuntime;

		class MyClass : NSObject {
			[Export (""sessionOptions"")]
			public NSDictionary<NSString, INSFileManagerDelegate> GetSessionOptions ()
			{
				throw new System.NotImplementedException ();
			}
		}
		";

		AssertPrepare (ApplePlatform.iOS, RegistrarMode.ManagedStatic, code, out _);
	}
}
