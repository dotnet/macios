// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using MonoTouch.Tuner;
using Mono.Cecil.Cil;
using Xamarin.Linker;

namespace AssemblyPreparerTests;

public class RegistrarTests : BaseClass {
	[TestCase (RegistrarMode.Static)]
	[TestCase (RegistrarMode.ManagedStatic)]
	public void ReadonlyStructOverride (RegistrarMode registrar)
	{
		var code = """
			using CoreGraphics;
			using Foundation;

			class ReadonlyBase : NSObject {
				[Export ("inspectRect:writable:")]
				public virtual void Inspect (in CGRect rectangle, ref CGRect writable) { }
			}

			class ReadonlyDerived : ReadonlyBase {
				public override void Inspect (in CGRect rectangle, ref CGRect writable) { writable = rectangle; }
			}
			""";

		using var preparer = CreatePreparer (ApplePlatform.MacOSX, p => p.Registrar = registrar, code, out _,
			extraConfig: $"UnmanagedCallersOnlyMapPath={Path.Combine (Xamarin.Cache.CreateTemporaryDirectory (), "uco.txt")}");
		AssertPrepare (preparer);
		var context = preparer.Configuration.DerivedLinkContext;
		if (registrar == RegistrarMode.Static)
			new RegistrarStep ().Process (context);

		var logger = (TestLogger) preparer.Configuration.Logger;
		Assert.That (logger.Errors, Is.Empty, "Registrar errors");
		var assembly = context.GetAssemblies ().Single (v => v.Name.Name == "Test");
		var derived = assembly.MainModule.Types.Single (v => v.Name == "ReadonlyDerived");
		var method = derived.Methods.Single (v => v.Name == "Inspect");
		Assert.That (method.Parameters [0].IsIn, Is.True, "Readonly parameter");
		Assert.That (method.Parameters [0].ParameterType, Is.TypeOf<RequiredModifierType> (), "Managed signature retains modifier");
		Assert.That (((RequiredModifierType) method.Parameters [0].ParameterType).ElementType.IsByReference, Is.True, "Managed byref signature");

		if (registrar == RegistrarMode.Static) {
			var source = File.ReadAllText (Path.Combine (preparer.Configuration.CacheDirectory, "registrar.mm"));
			Assert.That (source, Does.Match (@"inspectRect:\s*\([^)]*\*[^)]*\)\s*\w+\s+writable:\s*\([^)]*\*[^)]*\)"), "Native pointer parameters");
		} else {
			var callbacks = derived.NestedTypes.Single (v => v.Name == "__Registrar_Callbacks__");
			var callback = callbacks.Methods.Single (v => v.Name.EndsWith ("_Inspect", StringComparison.Ordinal));
			Assert.That (callback.Parameters.Count (v => v.ParameterType is PointerType pointer && pointer.ElementType.FullName == "CoreGraphics.CGRect"), Is.EqualTo (2), "Native pointer parameters");
			var asRefCalls = callback.Body.Instructions
				.Where (v => v.OpCode == OpCodes.Call && v.Operand is GenericInstanceMethod called && called.Name == "AsRef")
				.Select (v => ((GenericInstanceMethod) v.Operand).GenericArguments.Single ().FullName);
			Assert.That (asRefCalls, Is.EqualTo (new [] { "CoreGraphics.CGRect", "CoreGraphics.CGRect" }), "Native pointers converted to managed references");
		}
	}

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

	[Test]
	public void ModelClassAsGenericArgument ()
	{
		var code = @"
		using Foundation;
		using ObjCRuntime;

		class MyClass : NSObject {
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
