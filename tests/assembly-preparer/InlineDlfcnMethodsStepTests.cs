// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Mono.Cecil.Cil;
using Mono.Cecil.Rocks;

namespace AssemblyPreparerTests;

public class InlineDlfcnMethodsStepTests : BaseClass {
	[Test]
	[TestCase (ApplePlatform.MacCatalyst)]
	[TestCase (ApplePlatform.iOS)]
	[TestCase (ApplePlatform.TVOS)]
	[TestCase (ApplePlatform.MacOSX)]
	public void MarkedTest (ApplePlatform platform)
	{
		var code = @"
		using System;
		using CoreAnimation;
		using Foundation;
		using ObjCRuntime;

		class MyClass : NSObject {
			void GetIntPtr ()
			{
				Console.WriteLine (Dlfcn.GetIntPtr (0, ""NativeSymbol""));
			}
		}";

		AssertPrepare (platform, code, out var assemblyDefinition);

		var type = assemblyDefinition.MainModule.Types.Single (v => v.Name == "MyClass");
		var platformReference = assemblyDefinition.MainModule.AssemblyReferences.Single (v => v.Name == $"Microsoft.{platform.AsString ()}");
		var platformAssembly = assemblyDefinition.MainModule.AssemblyResolver.Resolve (platformReference);
		var dlfcn = platformAssembly.MainModule.Types.Single (v => v.Name == "Dlfcn");

		var cctor = type.GetStaticConstructor ();
		Assert.That (cctor, Is.Null, "No static constructor should be needed.");

		void AssertHasDlfcnPInvokeCall (MethodDefinition method)
		{
			var instructions = method.Body.Instructions;
			var call = instructions.FirstOrDefault (v => v.OpCode == OpCodes.Call && v.Operand is MethodReference mr && mr.DeclaringType.FullName == dlfcn.FullName);
			Assert.That (call, Is.Not.Null, $"Expected a call to Dlfcn in {method}");
			var resolvedMethod = ((MethodReference) call.Operand).Resolve ();
			Assert.That (resolvedMethod, Is.Not.Null, $"Expected the call to resolve to a method in Dlfcn for {method}");
			Assert.That (resolvedMethod.PInvokeInfo, Is.Null, $"Expected the method to not be a PInvoke method for {method}");
		}

		Assert.Multiple (() => {
			AssertHasDlfcnPInvokeCall (type.Methods.Single (v => v.Name == "GetIntPtr"));
		});
	}

	[TestCase (false)]
	[TestCase (true)]
	public void CacheStructGetterIsReplaced (bool optimize)
	{
		// This is the code the generator creates for smart enums with a value type backing field (several getters sharing one cache array).
		var code = @"
		using System;
		using System.Runtime.InteropServices;
		using Foundation;
		using ObjCRuntime;

		static class MyClass {
			static readonly IntPtr Handle = IntPtr.Zero;
			static IntPtr[] values = new IntPtr [2];

			[Field (""NativeSymbol"", ""__Internal"")]
			internal unsafe static NFloat MyField {
				get {
					fixed (IntPtr *storage = &values [0])
						return Dlfcn.CacheStruct<NFloat> (Handle, ""NativeSymbol"", storage);
				}
			}

			[Field (""OtherSymbol"", ""__Internal"")]
			internal unsafe static NFloat OtherField {
				get {
					fixed (IntPtr *storage = &values [1])
						return Dlfcn.CacheStruct<NFloat> (Handle, ""OtherSymbol"", storage);
				}
			}
		}";

		AssertPrepareCode (ApplePlatform.iOS, p => p.Registrar = RegistrarMode.Dynamic, code, out var outputPath, inlineDlfcnMethods: "compatibility", extraCsproj: $"<PropertyGroup><AllowUnsafeBlocks>true</AllowUnsafeBlocks><Optimize>{optimize}</Optimize></PropertyGroup>");

		using var assemblyDefinition = AssemblyDefinition.ReadAssembly (outputPath);
		var type = assemblyDefinition.MainModule.Types.Single (v => v.Name == "MyClass");
		Assert.That (GetInstructions (type.Properties.Single (v => v.Name == "MyField").GetMethod), Is.EqualTo (new [] { "ldsfld Handle", "pop", "call Get__NativeSymbol<NFloat>", "ret" }), "MyField");
		Assert.That (GetInstructions (type.Properties.Single (v => v.Name == "OtherField").GetMethod), Is.EqualTo (new [] { "ldsfld Handle", "pop", "call Get__OtherSymbol<NFloat>", "ret" }), "OtherField");
	}

	[Test]
	public void CacheStructNotReplaced ()
	{
		var code = @"
		using System;
		using System.Runtime.InteropServices;
		using Foundation;
		using ObjCRuntime;

		static class MyClass {
			static readonly IntPtr Handle = IntPtr.Zero;
			static IntPtr[] values = new IntPtr [1];

			// Not the generated pattern: this should be reported.
			[Field (""NativeSymbol"", ""__Internal"")]
			internal unsafe static NFloat UnknownPattern {
				get {
					var storage = stackalloc IntPtr [1];
					return Dlfcn.CacheStruct<NFloat> (Handle, ""NativeSymbol"", storage);
				}
			}

			// Not a [Field] getter: this should be left alone.
			internal unsafe static NFloat NotAField ()
			{
				fixed (IntPtr *storage = &values [0])
					return Dlfcn.CacheStruct<NFloat> (Handle, ""NativeSymbol"", storage);
			}

			// The storage is owned by another type: this should be left alone.
			[Field (""NativeSymbol"", ""__Internal"")]
			internal unsafe static NFloat ExternalStorage {
				get {
					fixed (IntPtr *storage = &Holder.Slots [0])
						return Dlfcn.CacheStruct<NFloat> (Handle, ""NativeSymbol"", storage);
				}
			}
		}

		static class Holder {
			internal static IntPtr[] Slots;
			static Holder ()
			{
				Console.WriteLine (""Holder initialized"");
				Slots = new IntPtr [1];
			}
		}

		static class ObservedClass {
			static readonly IntPtr Handle = IntPtr.Zero;
			static IntPtr[] values = new IntPtr [1];

			// Other code in the same type uses the cache: this should be left alone.
			[Field (""NativeSymbol"", ""__Internal"")]
			internal unsafe static NFloat ObservedStorage {
				get {
					fixed (IntPtr *storage = &values [0])
						return Dlfcn.CacheStruct<NFloat> (Handle, ""NativeSymbol"", storage);
				}
			}

			internal static bool HasCachedValue => values [0] != IntPtr.Zero;
		}";

		using var preparer = CreatePreparer (ApplePlatform.iOS, p => p.Registrar = RegistrarMode.Dynamic, code, out var testInfo, inlineDlfcnMethods: "strict", extraCsproj: "<PropertyGroup><AllowUnsafeBlocks>true</AllowUnsafeBlocks></PropertyGroup>");
		AssertPrepare (preparer);

		var warnings = ((TestLogger) preparer.Configuration.Logger).Warnings.Where (v => v.Code == 2257).Select (v => v.Message).ToArray ();
		Assert.That (warnings, Has.Length.EqualTo (1), "MX2257 count");
		Assert.That (warnings [0], Does.Contain ("MyClass::get_UnknownPattern"), "MX2257");

		using var assemblyDefinition = AssemblyDefinition.ReadAssembly (testInfo.OutputPath);
		var type = assemblyDefinition.MainModule.Types.Single (v => v.Name == "MyClass");
		Assert.That (GetInstructions (type.Properties.Single (v => v.Name == "UnknownPattern").GetMethod), Does.Contain ("call CacheStruct"), "UnknownPattern");
		Assert.That (GetInstructions (type.Methods.Single (v => v.Name == "NotAField")), Does.Contain ("call CacheStruct"), "NotAField");
		Assert.That (GetInstructions (type.Properties.Single (v => v.Name == "ExternalStorage").GetMethod), Does.Contain ("ldsfld Slots").And.Contain ("call CacheStruct"), "ExternalStorage");
		var observedType = assemblyDefinition.MainModule.Types.Single (v => v.Name == "ObservedClass");
		Assert.That (GetInstructions (observedType.Properties.Single (v => v.Name == "ObservedStorage").GetMethod), Does.Contain ("ldsfld values").And.Contain ("call CacheStruct"), "ObservedStorage");
	}

	static IEnumerable<string> GetInstructions (MethodDefinition method)
	{
		return method.Body.Instructions.Select (v => v.Operand is MemberReference mr ? $"{v.OpCode} {mr.Name}" : v.OpCode.ToString ());
	}

	[Test]
	public void HelperNamesDoNotCollide ()
	{
		// The value getter for 'Foo' and the address getter for 'Foo_IntPtr' must be different methods.
		var code = @"
		using System;
		using Foundation;
		using ObjCRuntime;

		class MyClass : NSObject {
			IntPtr GetValue () => Dlfcn.GetIntPtr (IntPtr.Zero, ""Foo"");
			IntPtr GetAddress () => Dlfcn.dlsym (IntPtr.Zero, ""Foo_IntPtr"");
		}";

		AssertPrepare (ApplePlatform.iOS, RegistrarMode.Dynamic, code, out var assemblyDefinition, inlineDlfcnMethods: "strict");

		var type = assemblyDefinition.MainModule.Types.Single (v => v.Name == "MyClass");

		static MethodDefinition GetCalledDlfcnMethod (MethodDefinition method)
		{
			var call = method.Body.Instructions.Single (v => v.OpCode == OpCodes.Call && v.Operand is MethodReference mr && mr.DeclaringType.Name == "Dlfcn");
			return ((MethodReference) call.Operand).Resolve ();
		}

		static string GetPInvokeName (MethodDefinition method)
		{
			var pinvoke = GetCalledDlfcnMethod (method);
			Assert.That (pinvoke.IsPInvokeImpl, Is.True, $"Expected {method} to call a P/Invoke, but it calls {pinvoke}");
			return pinvoke.Name;
		}

		var valueHelper = GetCalledDlfcnMethod (type.Methods.Single (v => v.Name == "GetValue"));
		var addressHelper = GetCalledDlfcnMethod (type.Methods.Single (v => v.Name == "GetAddress"));

		Assert.Multiple (() => {
			Assert.That (GetPInvokeName (GetCalledDlfcnMethod (valueHelper)), Is.EqualTo ("xamarin_Dlfcn_Foo_Native"), "Value helper");
			Assert.That (GetPInvokeName (addressHelper), Is.EqualTo ("xamarin_Dlfcn_Foo_IntPtr_Native"), "Address helper");
		});
	}

	[Test]
	[TestCase (ApplePlatform.MacCatalyst)]
	[TestCase (ApplePlatform.iOS)]
	[TestCase (ApplePlatform.TVOS)]
	[TestCase (ApplePlatform.MacOSX)]
	public void HotReloadCompatibleBuildLeavesReloadableAssemblyUnmodified (ApplePlatform platform)
	{
		// A [Field] symbol referenced via Dlfcn, exactly the shape that compatibility-mode inlining
		// (the default for Debug builds) would normally collect as a native symbol.
		var code = @"
		using System;
		using CoreAnimation;
		using Foundation;
		using ObjCRuntime;

		class MyClass : NSObject {
			[Field (""NativeSymbol"", ""__Internal"")]
			static IntPtr MyField {
				get { return Dlfcn.GetIntPtr (0, ""NativeSymbol""); }
			}
		}";

		// The test assembly is a reloadable (Copy) assembly, and we're building for Hot Reload compatibility,
		// so the assembly must be left byte-unmodified: no inlining, no generated P/Invokes or helper members.
		// Use compatibility mode (the Debug default) so the referenced [Field] symbol is eligible for collection.
		var modified = AssertPrepare (platform, RegistrarMode.Dynamic, code, out var assemblyDefinition, out var preparer, hotReloadCompatibleBuild: true, testAssemblyTrimMode: "copy", inlineDlfcnMethods: "compatibility");
		Assert.That (modified, Is.False, "The reloadable assembly must not be modified.");

		var type = assemblyDefinition.MainModule.Types.Single (v => v.Name == "MyClass");

		// The Dlfcn call must remain an ordinary call into the platform assembly's Dlfcn type (not inlined into a
		// generated P/Invoke in the user assembly).
		var call = type.Methods
			.Where (m => m.HasBody)
			.SelectMany (m => m.Body.Instructions)
			.FirstOrDefault (v => v.OpCode == OpCodes.Call && v.Operand is MethodReference mr && mr.DeclaringType.Name == "Dlfcn" && mr.Name == "GetIntPtr");
		Assert.That (call, Is.Not.Null, "Expected the original call to Dlfcn.GetIntPtr to be preserved.");

		// No generated Dlfcn helper type should have been added to the user assembly.
		var generatedDlfcn = assemblyDefinition.MainModule.GetTypes ().FirstOrDefault (v => v.Name == "Dlfcn");
		Assert.That (generatedDlfcn, Is.Null, "No Dlfcn helper type should have been generated in the reloadable assembly.");

		// Even though we didn't inline the call, the referenced native symbol must still be collected so the
		// native linker keeps it alive (GenerateReferencesStep turns RequiredSymbols into native references).
		var requiredSymbol = preparer.Configuration.DerivedLinkContext.RequiredSymbols.Find ("NativeSymbol");
		Assert.That (requiredSymbol, Is.Not.Null, "The referenced native symbol must still be collected for native linking.");
	}

	[Test]
	public void HotReloadCompatibleBuildSkipsUntrimmedPlatformAssembly ()
	{
		var code = @"
		using System;
		using Foundation;
		using ObjCRuntime;

		class MyClass : NSObject {
			[Field (""NativeSymbol"", ""__Internal"")]
			static IntPtr MyField => Dlfcn.GetIntPtr (0, ""NativeSymbol"");
		}";

		// Strict mode ensures the platform's Dlfcn calls would collect symbols if it were scanned.
		var modified = AssertPrepare (ApplePlatform.iOS, RegistrarMode.Dynamic, code, out _, out var preparer,
			hotReloadCompatibleBuild: true, testAssemblyTrimMode: "copy", inlineDlfcnMethods: "strict",
			extraConfig: "AreAnyAssembliesTrimmed=false\nPublishTrimmed=false");

		Assert.That (modified, Is.False, "The user assembly should remain unmodified.");
		var fieldSymbols = preparer.Configuration.DerivedLinkContext.RequiredSymbols
			.Where (v => v.Type == SymbolType.Field)
			.Select (v => v.Name);
		Assert.That (fieldSymbols, Is.EquivalentTo (new [] { "NativeSymbol" }), "Only the user assembly's Dlfcn symbol should be collected.");
	}

	[Test]
	public void HotReloadCompatibleBuildStillInlinesTrimmedPlatformAssembly ()
	{
		AssertPrepare (ApplePlatform.iOS, RegistrarMode.Dynamic, "class MyClass {}", out _, out var preparer,
			hotReloadCompatibleBuild: true, testAssemblyTrimMode: "copy", inlineDlfcnMethods: "strict");

		Assert.That (preparer.Configuration.InlinedDlfcnFields.TryGetValue ("Microsoft.iOS", out var inlinedFields), Is.True);
		Assert.That (inlinedFields, Is.Not.Empty, "The linked platform assembly should still be inlined.");
	}

	[Test]
	public void NonHotReloadBuildStillInlinesUntrimmedPlatformAssembly ()
	{
		AssertPrepare (ApplePlatform.iOS, RegistrarMode.Dynamic, "class MyClass {}", out _, out var preparer,
			testAssemblyTrimMode: "copy", inlineDlfcnMethods: "strict",
			extraConfig: "AreAnyAssembliesTrimmed=false\nPublishTrimmed=false");

		Assert.That (preparer.Configuration.InlinedDlfcnFields.TryGetValue ("Microsoft.iOS", out var inlinedFields), Is.True);
		Assert.That (inlinedFields, Is.Not.Empty, "The platform assembly should still be inlined when Hot Reload compatibility is disabled.");
	}
}
