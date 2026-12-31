// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Mono.Cecil.Cil;
using Mono.Cecil.Rocks;

namespace AssemblyPreparerTests;

public class OptimizeGeneratedCodeHandlerTests : BaseClass {
	[TestCase ("CoreText.CTLine", "EnumerateCaretOffsets", "v@?dqB^B")]
	[TestCase ("ImageIO.CGImageAnimation", "AnimateImage", "v@?Q@^B")]
	[TestCase ("MetalPerformanceShaders.MPSImageBatch", "Iterate", "q@?@Q")]
	[TestCase ("Network.NWFramer", "set_InputHandler", "Q@?@")]
	public void NativeIntegerBlockSignatures (string typeName, string methodName, string expectedSignature)
	{
		using var preparer = CreatePreparer (ApplePlatform.iOS, p => {
			p.Registrar = RegistrarMode.Static;
			p.Optimizations.OptimizeBlockLiteralSetupBlock = true;
		}, "class Test { }", out _);
		var context = preparer.Configuration.DerivedLinkContext;
		new MonoTouch.Tuner.LoadAssembliesStep ().Process (context);
		new Xamarin.Linker.Steps.OptimizeGeneratedCodeStep ().Process (context);
		var assembly = context.GetAssemblies ().Single (v => v.Name.Name == "Microsoft.iOS");
		var methods = assembly.MainModule.GetType (typeName).Methods.Where (v => v.Name == methodName).ToArray ();
		Assert.That (methods, Is.Not.Empty, "Block constructors");
		foreach (var method in methods) {
			var signatures = method.Body.Instructions.Where (v => v.OpCode == OpCodes.Ldstr).Select (v => (string) v.Operand);
			Assert.That (signatures, Does.Contain (expectedSignature), method.FullName);
		}
	}

	[Test]
	[TestCase (ApplePlatform.MacCatalyst)]
	[TestCase (ApplePlatform.iOS)]
	[TestCase (ApplePlatform.TVOS)]
	[TestCase (ApplePlatform.MacOSX)]
	public void OptimizeProtocolInterfaceStaticConstructor (ApplePlatform platform)
	{
		var code = @"
		using System;
		using Foundation;
		using ObjCRuntime;

		[Protocol]
		interface IMyProtocol {
			[BindingImpl (BindingImplOptions.Optimizable)]
			static IMyProtocol () {
				GC.KeepAlive (null);
			}
		}

		class MyClass : NSObject, IMyProtocol {
		}";

		AssertPrepareCode (platform, preparer => {
			preparer.Registrar = RegistrarMode.Dynamic;
			preparer.Optimizations.RegisterProtocols = true;
		}, code, out var outputPath);

		using var assemblyDefinition = AssemblyDefinition.ReadAssembly (outputPath);
		var type = assemblyDefinition.MainModule.Types.Single (v => v.Name == "IMyProtocol");
		var cctor = type.GetStaticConstructor ();

		Assert.That (cctor, Is.Not.Null, "Static constructor should still exist");
		Assert.That (cctor.Body.Instructions.Count, Is.EqualTo (1), "Static constructor should have only a ret instruction");
		Assert.That (cctor.Body.Instructions [0].OpCode.Code, Is.EqualTo (Code.Ret), "Static constructor should only contain ret");
	}

	[TestCase ("link", true)]
	[TestCase ("copy", false)]
	public void SetBeforeFieldInitForTrimmedProtocolInterfaces (string trimMode, bool expectedBeforeFieldInit)
	{
		var code = @"
		using System;
		using Foundation;
		using ObjCRuntime;

		[Protocol]
		interface IMyProtocol {
			[BindingImpl (BindingImplOptions.Optimizable)]
			static IMyProtocol () {
				GC.KeepAlive (null);
			}
		}

		class MyClass : NSObject, IMyProtocol {
		}";

		AssertPrepareCode (ApplePlatform.MacOSX, preparer => {
			preparer.Registrar = RegistrarMode.Dynamic;
			preparer.Optimizations.RegisterProtocols = true;
		}, code, out var outputPath, testAssemblyTrimMode: trimMode);

		using var assemblyDefinition = AssemblyDefinition.ReadAssembly (outputPath);
		var type = assemblyDefinition.MainModule.Types.Single (v => v.Name == "IMyProtocol");
		Assert.That (type.IsBeforeFieldInit, Is.EqualTo (expectedBeforeFieldInit), "BeforeFieldInit");
	}

	[Test]
	[TestCase (ApplePlatform.MacCatalyst)]
	[TestCase (ApplePlatform.iOS)]
	[TestCase (ApplePlatform.TVOS)]
	[TestCase (ApplePlatform.MacOSX)]
	public void KeepProtocolStaticConstructorWhenOptimizationDisabled (ApplePlatform platform)
	{
		var code = @"
		using System;
		using Foundation;
		using ObjCRuntime;

		[Protocol]
		interface IMyProtocol {
			[BindingImpl (BindingImplOptions.Optimizable)]
			static IMyProtocol () {
				GC.KeepAlive (null);
			}
		}

		class MyClass : NSObject, IMyProtocol {
		}";

		AssertPrepareCode (platform, preparer => {
			preparer.Registrar = RegistrarMode.Dynamic;
			preparer.Optimizations.RegisterProtocols = false;
		}, code, out var outputPath);

		using var assemblyDefinition = AssemblyDefinition.ReadAssembly (outputPath);
		var type = assemblyDefinition.MainModule.Types.Single (v => v.Name == "IMyProtocol");
		var cctor = type.GetStaticConstructor ();

		Assert.That (cctor, Is.Not.Null, "Static constructor should still exist");
		Assert.That (cctor.Body.Instructions.Count, Is.GreaterThan (1), "Static constructor should not be optimized");
	}

	[Test]
	[TestCase (ApplePlatform.MacCatalyst)]
	[TestCase (ApplePlatform.iOS)]
	[TestCase (ApplePlatform.TVOS)]
	[TestCase (ApplePlatform.MacOSX)]
	public void NoOptimizationWithoutBindingAttributes (ApplePlatform platform)
	{
		// The method deliberately has no [BindingImpl (BindingImplOptions.Optimizable)] attribute, so
		// the optimizer must leave it untouched: the IsDirectBinding condition must not be inlined
		// and the dead 'return 2' must not be eliminated.
		var code = @"
		using System;
		using Foundation;
		using ObjCRuntime;

		class MyClass : NSObject {
			[Export (""myMethod"")]
			public int MyMethod () {
				if (!IsDirectBinding) {
					return 1;
				}
				return 2;
			}
		}";

		AssertPrepareCode (platform, preparer => {
			preparer.Registrar = RegistrarMode.Dynamic;
			preparer.Optimizations.DeadCodeElimination = true;
			preparer.Optimizations.InlineIsDirectBinding = true;
		}, code, out var outputPath, extraCsproj: "<PropertyGroup><Optimize>true</Optimize></PropertyGroup>");

		using var assemblyDefinition = AssemblyDefinition.ReadAssembly (outputPath);
		var type = assemblyDefinition.MainModule.Types.Single (v => v.Name == "MyClass");
		var method = type.Methods.Single (v => v.Name == "MyMethod");

		var hasDeadCode = method.Body.Instructions.Any (i =>
			i.OpCode.Code == Code.Ldc_I4_2);
		Assert.That (hasDeadCode, Is.True, "Dead code (return 2) should be preserved without [BindingImpl(Optimizable)]");
	}

	[Test]
	[TestCase (ApplePlatform.MacCatalyst)]
	[TestCase (ApplePlatform.iOS)]
	[TestCase (ApplePlatform.TVOS)]
	[TestCase (ApplePlatform.MacOSX)]
	public void DeadCodeElimination (ApplePlatform platform)
	{
		// MyClass is a user type, so IsDirectBinding is inlined to a constant (false), after which the
		// unreachable 'return 2' branch is eliminated (the method is optimizable via [BindingImpl]).
		var code = @"
		using System;
		using Foundation;
		using ObjCRuntime;

		class MyClass : NSObject {
			[BindingImpl (BindingImplOptions.Optimizable)]
			[Export (""myMethod"")]
			public int MyMethod () {
				if (!IsDirectBinding) {
					return 1;
				}
				return 2;
			}
		}";

		AssertPrepareCode (platform, preparer => {
			preparer.Registrar = RegistrarMode.Dynamic;
			preparer.Optimizations.DeadCodeElimination = true;
			preparer.Optimizations.InlineIsDirectBinding = true;
		}, code, out var outputPath, extraCsproj: "<PropertyGroup><Optimize>true</Optimize></PropertyGroup>");

		using var assemblyDefinition = AssemblyDefinition.ReadAssembly (outputPath);
		var type = assemblyDefinition.MainModule.Types.Single (v => v.Name == "MyClass");
		var method = type.Methods.Single (v => v.Name == "MyMethod");

		// After dead code elimination, there should be no ldc.i4.2 (the unreachable return 2)
		var hasDeadCode = method.Body.Instructions.Any (i =>
			i.OpCode.Code == Code.Ldc_I4_2);
		Assert.That (hasDeadCode, Is.False, "Dead code (return 2) should be eliminated");
	}

	[Test]
	[TestCase (ApplePlatform.MacCatalyst)]
	[TestCase (ApplePlatform.iOS)]
	[TestCase (ApplePlatform.TVOS)]
	[TestCase (ApplePlatform.MacOSX)]
	public void UnifiedMessageSend (ApplePlatform platform)
	{
		// Bindings send messages with 'new ObjCSuper (this, IsDirectBinding)' and objc_msgSendSuper. Nothing subclasses
		// NSDate, so IsDirectBinding is known to be true for NSDate, and the optimizer turns this into a plain objc_msgSend
		// call. MyUuid subclasses NSUuid, so IsDirectBinding isn't known for NSUuid, and the code must stay the same.
		// IsDirectBinding is known to be true for MyWrapper too: MyWrapper.Copied must be changed like NSDate (even though
		// the C# compiler creates the struct differently there), but the other methods use the address of the struct twice,
		// branch into the code that would be changed, load a static field between creating the struct and using it, or call a
		// P/Invoke whose objc_msgSend version is private, so they must stay the same.
		var code = @"
		using System;
		using System.Runtime.InteropServices;
		using Foundation;
		using ObjCRuntime;

		class MyUuid : NSUuid {
		}

		[Register (""MyWrapper"", true)]
		class MyWrapper : NSObject {
			[DllImport (""/usr/lib/libobjc.dylib"", EntryPoint = ""objc_msgSend"")]
			static extern IntPtr IntPtr_objc_msgSend (IntPtr receiver, IntPtr selector);

			[DllImport (""/usr/lib/libobjc.dylib"", EntryPoint = ""objc_msgSendSuper"")]
			static extern unsafe IntPtr IntPtr_objc_msgSendSuper (ObjCSuper* receiver, IntPtr selector);

			[BindingImpl (BindingImplOptions.Optimizable)]
			public unsafe IntPtr ReusedAddress ()
			{
				var objcSuper = new ObjCSuper (this, IsDirectBinding);
				var address = &objcSuper;
				return IntPtr_objc_msgSendSuper (address, Selector.GetHandle (""a"")) + IntPtr_objc_msgSendSuper (address, Selector.GetHandle (""b""));
			}

			[BindingImpl (BindingImplOptions.Optimizable)]
			public unsafe IntPtr Loop (int count)
			{
				var objcSuper = new ObjCSuper (this, IsDirectBinding);
				IntPtr rv;
				do {
					rv = IntPtr_objc_msgSendSuper (&objcSuper, Selector.GetHandle (""a""));
				} while (--count > 0);
				return rv;
			}

			// The C# compiler creates the struct with 'newobj' and copies it into the variable here (because of the 'using' variable).
			[BindingImpl (BindingImplOptions.Optimizable)]
			public unsafe IntPtr Copied ()
			{
				using var disposable = new NSObject ();
				var objcSuper = new ObjCSuper (this, IsDirectBinding);
				return IntPtr_objc_msgSendSuper (&objcSuper, Selector.GetHandle (""a""));
			}

			// Loading a static field can run a static constructor, which could change the handle.
			[BindingImpl (BindingImplOptions.Optimizable)]
			public unsafe IntPtr StaticFieldInBetween ()
			{
				var objcSuper = new ObjCSuper (this, IsDirectBinding);
				return Add (Holder.Value, IntPtr_objc_msgSendSuper (&objcSuper, Selector.GetHandle (""a"")));
			}

			static IntPtr Add (IntPtr a, IntPtr b) => a + b;

			[BindingImpl (BindingImplOptions.Optimizable)]
			public unsafe IntPtr PrivateDirect ()
			{
				var objcSuper = new ObjCSuper (this, IsDirectBinding);
				return OtherMessaging.IntPtr_objc_msgSendSuper (&objcSuper, Selector.GetHandle (""a""));
			}
		}

		static class OtherMessaging {
			[DllImport (""/usr/lib/libobjc.dylib"", EntryPoint = ""objc_msgSend"")]
			static extern IntPtr IntPtr_objc_msgSend (IntPtr receiver, IntPtr selector);

			[DllImport (""/usr/lib/libobjc.dylib"", EntryPoint = ""objc_msgSendSuper"")]
			public static extern unsafe IntPtr IntPtr_objc_msgSendSuper (ObjCSuper* receiver, IntPtr selector);
		}

		static class Holder {
			public static IntPtr Value;
		}";

		using var preparer = CreatePreparer (platform, p => {
			p.Registrar = RegistrarMode.Dynamic;
			p.Optimizations.InlineIsDirectBinding = true;
		}, code, out _, extraCsproj: "<PropertyGroup><AllowUnsafeBlocks>true</AllowUnsafeBlocks></PropertyGroup>");
		AssertPrepare (preparer);

		var assemblies = preparer.Configuration.DerivedLinkContext.GetAssemblies ();
		string [] GetCalls (string assemblyName, string typeName, string methodName)
		{
			var method = assemblies.Single (v => v.Name.Name == assemblyName).MainModule.GetType (typeName).Methods.Single (v => v.Name == methodName);
			return method.Body.Instructions.Where (v => v.OpCode == OpCodes.Call).Select (v => ((MethodReference) v.Operand).Name).ToArray ();
		}

		var platformAssemblyName = $"Microsoft.{platform.AsString ()}";
		var dateCalls = GetCalls (platformAssemblyName, "Foundation.NSDate", "get_SecondsSinceReferenceDate");
		Assert.That (dateCalls, Does.Contain ("Double_objc_msgSend"), "NSDate");
		Assert.That (dateCalls, Does.Not.Contain ("Double_objc_msgSendSuper"), "NSDate");

		var uuidCalls = GetCalls (platformAssemblyName, "Foundation.NSUuid", "AsString");
		Assert.That (uuidCalls, Does.Contain ("NativeHandle_objc_msgSendSuper"), "NSUuid");
		Assert.That (uuidCalls, Does.Not.Contain ("NativeHandle_objc_msgSend"), "NSUuid");

		foreach (var methodName in new [] { "ReusedAddress", "Loop", "StaticFieldInBetween", "PrivateDirect" }) {
			var wrapperCalls = GetCalls ("Test", "MyWrapper", methodName);
			Assert.That (wrapperCalls, Does.Not.Contain ("get_IsDirectBinding"), $"MyWrapper.{methodName}: IsDirectBinding inlined");
			Assert.That (wrapperCalls, Does.Contain (".ctor"), $"MyWrapper.{methodName}: ObjCSuper");
			Assert.That (wrapperCalls, Does.Not.Contain ("IntPtr_objc_msgSend"), $"MyWrapper.{methodName}");
		}

		var copiedCalls = GetCalls ("Test", "MyWrapper", "Copied");
		Assert.That (copiedCalls, Does.Contain ("IntPtr_objc_msgSend"), "MyWrapper.Copied");
		Assert.That (copiedCalls, Does.Not.Contain ("IntPtr_objc_msgSendSuper"), "MyWrapper.Copied");
	}
}
