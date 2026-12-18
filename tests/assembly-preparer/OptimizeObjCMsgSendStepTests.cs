// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Mono.Cecil.Cil;
using Xamarin.Linker.Steps;

namespace AssemblyPreparerTests;

public class OptimizeObjCMsgSendStepTests : BaseClass {
	const string ActivationCode = """
		using System;
		using System.Runtime.InteropServices;
		using Foundation;

		public static class Imports {
			[DllImport ("/usr/lib/libobjc.dylib", EntryPoint = "objc_msgSend")]
			public static extern IntPtr Optimized (IntPtr receiver, IntPtr selector);

			[DllImport ("/usr/lib/libobjc.dylib", EntryPoint = "objc_msgSend")]
			[Preserve]
			public static extern IntPtr Canonical (IntPtr receiver, IntPtr selector);
		}
		""";

	[TestCase (XamarinRuntime.CoreCLR, Abi.ARM64, "link", null, true)]
	[TestCase (XamarinRuntime.NativeAOT, Abi.ARM64, "link", null, true)]
	[TestCase (XamarinRuntime.CoreCLR, Abi.ARM64, "link", "-fixed-frame-objc-msgsend", false)]
	[TestCase (XamarinRuntime.CoreCLR, Abi.ARM64, "copy", null, false)]
	[TestCase (XamarinRuntime.CoreCLR, Abi.x86_64, "link", null, false)]
	[TestCase (XamarinRuntime.MonoVM, Abi.ARM64, "link", null, false)]
	[TestCase (XamarinRuntime.CoreCLR, Abi.ARM64, "link", null, false, RegistrarMode.PartialStatic)]
	public void Activation (XamarinRuntime runtime, Abi abi, string trimMode, string? optimization, bool expectRewrite, RegistrarMode registrar = RegistrarMode.Dynamic)
	{
		var config = $"""
			XamarinRuntime={runtime}
			TargetArchitectures={abi}
			{(optimization is null ? "" : $"Optimize={optimization}")}
			""";
		using var preparer = CreatePreparer (ApplePlatform.iOS, p => p.Registrar = registrar, ActivationCode, out var info, extraConfig: config, testAssemblyTrimMode: trimMode);
		AssertPrepare (preparer);

		using var assembly = AssemblyDefinition.ReadAssembly (info.OutputPath);
		var type = assembly.MainModule.GetType ("Imports");
		Assert.That (type.Methods.Single (v => v.Name == "Optimized").IsPInvokeImpl, Is.EqualTo (!expectRewrite), "Optimized import");
		Assert.That (type.Methods.Single (v => v.Name == "Canonical").PInvokeInfo.Module.Name, Is.EqualTo (OptimizeObjCMsgSendStep.Library), "Canonical import");
		Assert.That (type.Methods.Count (v => v.PInvokeInfo?.EntryPoint == "xamarin_fixed_objc_msgSend"), Is.EqualTo (expectRewrite ? 1 : 0), "Shared trampoline imports");
	}

	static MethodDefinition CreateMethod (ModuleDefinition module, params TypeReference [] arguments)
	{
		var type = module.Types.FirstOrDefault (v => v.Name == "Messaging");
		if (type is null) {
			type = new TypeDefinition ("Test", "Messaging", TypeAttributes.Public | TypeAttributes.Abstract | TypeAttributes.Sealed);
			module.Types.Add (type);
		}
		var method = new MethodDefinition ("Send", MethodAttributes.Public | MethodAttributes.Static | MethodAttributes.PInvokeImpl, module.TypeSystem.Void) {
			ImplAttributes = MethodImplAttributes.PreserveSig,
			PInvokeInfo = new PInvokeInfo (PInvokeAttributes.CallConvCdecl, "objc_msgSend", new ModuleReference (OptimizeObjCMsgSendStep.Library)),
		};
		type.Methods.Add (method);
		method.Parameters.Add (new ParameterDefinition (module.TypeSystem.IntPtr));
		method.Parameters.Add (new ParameterDefinition (module.TypeSystem.IntPtr));
		foreach (var argument in arguments)
			method.Parameters.Add (new ParameterDefinition (argument));
		return method;
	}

	static TypeDefinition CreateStruct (ModuleDefinition module, string name, TypeReference fieldType, int count)
	{
		var type = new TypeDefinition ("Test", name, TypeAttributes.Public | TypeAttributes.SequentialLayout | TypeAttributes.Sealed, module.ImportReference (typeof (ValueType)));
		for (var i = 0; i < count; i++)
			type.Fields.Add (new FieldDefinition ("f" + i, FieldAttributes.Public, fieldType));
		module.Types.Add (type);
		return type;
	}

	static void AssertFrame (MethodDefinition method, int expected)
	{
		Assert.That (OptimizeObjCMsgSendStep.TryComputeFrameLength (method, out var length), Is.True, method.FullName);
		Assert.That (length, Is.EqualTo (expected), method.FullName);
	}

	static CustomAttribute CreateMarker (ModuleDefinition module, int options)
	{
		var type = new TypeReference ("ObjCRuntime", "BindingImplAttribute", module, module);
		var ctor = new MethodReference (".ctor", module.TypeSystem.Void, type) { HasThis = true };
		ctor.Parameters.Add (new ParameterDefinition (module.TypeSystem.Int32));
		var attribute = new CustomAttribute (ctor);
		attribute.ConstructorArguments.Add (new CustomAttributeArgument (module.TypeSystem.Int32, options));
		return attribute;
	}

	[Test]
	public void ImportsDoNotRequireGeneratedMarkersOrMessagingTypes ()
	{
		using var module = ModuleDefinition.CreateModule ("Test", ModuleKind.Dll);
		var generated = CreateMethod (module);
		generated.CustomAttributes.Add (CreateMarker (module, 3));
		var manual = CreateMethod (module);
		manual.DeclaringType.CustomAttributes.Add (CreateMarker (module, 3));
		Assert.That (OptimizeObjCMsgSendStep.CanRewrite (generated, out _), Is.True, "Generated method");
		Assert.That (OptimizeObjCMsgSendStep.CanRewrite (manual, out _), Is.True, "Manual member of generated partial class");
		manual.DeclaringType.Name = "NativeImports";
		Assert.That (OptimizeObjCMsgSendStep.CanRewrite (manual, out _), Is.True, "Other declaring type");
		generated.Name = "Send_variadic";
		Assert.That (OptimizeObjCMsgSendStep.CanRewrite (generated, out _), Is.True, "Fixed-signature variadic helper");
		manual.DeclaringType.GenericParameters.Add (new GenericParameter ("T", manual.DeclaringType));
		Assert.That (OptimizeObjCMsgSendStep.CanRewrite (manual, out _), Is.False, "Generic declaring type");
	}

	[Test]
	public void GeneralRegistersAndStack ()
	{
		using var module = ModuleDefinition.CreateModule ("Test", ModuleKind.Dll);
		for (var count = 0; count <= 17; count++) {
			var method = CreateMethod (module, Enumerable.Repeat<TypeReference> (module.TypeSystem.IntPtr, count).ToArray ());
			var expected = ((Math.Max (count - 6, 0) * 8 + 15) / 16) * 16;
			AssertFrame (method, expected);
			method.PInvokeInfo.EntryPoint = "objc_msgSendSuper";
			AssertFrame (method, expected);
		}
	}

	[Test]
	public void FloatingPointRegistersAreIndependent ()
	{
		using var module = ModuleDefinition.CreateModule ("Test", ModuleKind.Dll);
		AssertFrame (CreateMethod (module, Enumerable.Repeat<TypeReference> (module.TypeSystem.Double, 8).ToArray ()), 0);
		AssertFrame (CreateMethod (module, Enumerable.Repeat<TypeReference> (module.TypeSystem.Double, 9).ToArray ()), 16);
		var args = Enumerable.Repeat<TypeReference> (module.TypeSystem.Int64, 6)
			.Concat (Enumerable.Repeat<TypeReference> (module.TypeSystem.Double, 8)).ToArray ();
		AssertFrame (CreateMethod (module, args), 0);
		AssertFrame (CreateMethod (module, args.Concat (new [] { module.TypeSystem.Int64, module.TypeSystem.Double }).ToArray ()), 16);
	}

	[Test]
	public void DarwinStackPacking ()
	{
		using var module = ModuleDefinition.CreateModule ("Test", ModuleKind.Dll);
		var args = Enumerable.Repeat<TypeReference> (module.TypeSystem.Int64, 6)
			.Concat (Enumerable.Repeat<TypeReference> (module.TypeSystem.Byte, 17)).ToArray ();
		AssertFrame (CreateMethod (module, args), 32);
	}

	[Test]
	public void FramesAreNotLimitedToEightyBytes ()
	{
		using var module = ModuleDefinition.CreateModule ("Test", ModuleKind.Dll);
		var method = CreateMethod (module, Enumerable.Repeat<TypeReference> (module.TypeSystem.IntPtr, 64).ToArray ());
		Assert.That (OptimizeObjCMsgSendStep.CanRewrite (method, out var length), Is.True);
		Assert.That (length, Is.EqualTo (464));
	}

	[Test]
	public void SpilledAggregatesUseAbiLoweredStackSlots ()
	{
		using var module = ModuleDefinition.CreateModule ("Test", ModuleKind.Dll);
		var tiny = CreateStruct (module, "Tiny", module.TypeSystem.Byte, 3);
		var hfa = CreateStruct (module, "Hfa", module.TypeSystem.Single, 3);
		var general = Enumerable.Repeat<TypeReference> (module.TypeSystem.Int64, 6);
		var vector = Enumerable.Repeat<TypeReference> (module.TypeSystem.Double, 8);
		AssertFrame (CreateMethod (module, general.Concat (new [] { tiny })
			.Concat (Enumerable.Repeat<TypeReference> (module.TypeSystem.Byte, 9)).ToArray ()), 32);
		AssertFrame (CreateMethod (module, general.Concat (new [] { module.TypeSystem.Byte, tiny, module.TypeSystem.Byte }).ToArray ()), 32);
		AssertFrame (CreateMethod (module, general.Concat (vector).Concat (new [] { hfa })
			.Concat (Enumerable.Repeat<TypeReference> (module.TypeSystem.Byte, 4)).ToArray ()), 16);
		AssertFrame (CreateMethod (module, general.Concat (vector).Concat (new [] { module.TypeSystem.Byte, hfa, module.TypeSystem.Byte }).ToArray ()), 32);
	}

	[Test]
	public void AggregatesAndIndirectArguments ()
	{
		using var module = ModuleDefinition.CreateModule ("Test", ModuleKind.Dll);
		var pair = CreateStruct (module, "Pair", module.TypeSystem.Int64, 2);
		var large = CreateStruct (module, "Large", module.TypeSystem.Int64, 3);
		var fourDoubles = CreateStruct (module, "FourDoubles", module.TypeSystem.Double, 4);
		AssertFrame (CreateMethod (module, pair, pair, pair), 0);
		AssertFrame (CreateMethod (module, pair, pair, pair, pair), 16);
		AssertFrame (CreateMethod (module, Enumerable.Repeat<TypeReference> (large, 6).ToArray ()), 0);
		AssertFrame (CreateMethod (module, Enumerable.Repeat<TypeReference> (large, 7).ToArray ()), 16);
		AssertFrame (CreateMethod (module, fourDoubles, fourDoubles), 0);
		AssertFrame (CreateMethod (module, fourDoubles, fourDoubles, fourDoubles), 32);
		var args = Enumerable.Repeat<TypeReference> (module.TypeSystem.Int64, 5).Concat (new [] { pair, module.TypeSystem.Int64 }).ToArray ();
		AssertFrame (CreateMethod (module, args), 32);
	}

	[Test]
	public void NFloatAggregatesAndEnums ()
	{
		using var module = ModuleDefinition.CreateModule ("Test", ModuleKind.Dll);
		var nfloat = new TypeReference ("System.Runtime.InteropServices", "NFloat", module, module.TypeSystem.CoreLibrary, true);
		// Four NFloats is an HFA: two use all eight floating-point registers, the third goes on the stack.
		var four = CreateStruct (module, "FourNFloats", nfloat, 4);
		AssertFrame (CreateMethod (module, four, four), 0);
		AssertFrame (CreateMethod (module, four, four, four), 32);
		// Six NFloats is too big for an HFA, so each is passed as a pointer in a general-purpose register.
		var six = CreateStruct (module, "SixNFloats", nfloat, 6);
		AssertFrame (CreateMethod (module, Enumerable.Repeat<TypeReference> (six, 6).ToArray ()), 0);
		AssertFrame (CreateMethod (module, Enumerable.Repeat<TypeReference> (six, 7).ToArray ()), 16);
		var longEnum = CreateEnum (module, "LongEnum", module.TypeSystem.Int64);
		var sbyteEnum = CreateEnum (module, "SByteEnum", module.TypeSystem.SByte);
		var general = Enumerable.Repeat<TypeReference> (module.TypeSystem.Int64, 6);
		AssertFrame (CreateMethod (module, general.Concat (new TypeReference [] { longEnum, sbyteEnum, sbyteEnum }).ToArray ()), 16);
		AssertFrame (CreateMethod (module, general.Concat (new TypeReference [] { sbyteEnum, longEnum }).ToArray ()), 16);
		AssertFrame (CreateMethod (module, general.Concat (new TypeReference [] { sbyteEnum, longEnum, sbyteEnum }).ToArray ()), 32);
	}

	static TypeDefinition CreateEnum (ModuleDefinition module, string name, TypeReference underlyingType)
	{
		var type = new TypeDefinition ("Test", name, TypeAttributes.Public | TypeAttributes.Sealed, module.ImportReference (typeof (Enum)));
		type.Fields.Add (new FieldDefinition ("value__", FieldAttributes.Public | FieldAttributes.SpecialName | FieldAttributes.RTSpecialName, underlyingType));
		module.Types.Add (type);
		return type;
	}

	[Test]
	public void ByReferencesRequireBlittableElements ()
	{
		using var module = ModuleDefinition.CreateModule ("Test", ModuleKind.Dll);
		var managed = CreateStruct (module, "Managed", module.TypeSystem.String, 1);
		var boolean = CreateStruct (module, "Boolean", module.TypeSystem.Boolean, 1);
		var custom = CreateStruct (module, "Custom", module.TypeSystem.Int32, 1);
		var attribute = new TypeReference ("System.Runtime.InteropServices.Marshalling", "NativeMarshallingAttribute", module, module);
		custom.CustomAttributes.Add (new CustomAttribute (new MethodReference (".ctor", module.TypeSystem.Void, attribute) { HasThis = true }));
		foreach (var type in new [] { module.TypeSystem.Boolean, module.TypeSystem.Char, module.TypeSystem.String, module.TypeSystem.Object,
			new ArrayType (module.TypeSystem.IntPtr), managed, boolean, custom }) {
			var method = CreateMethod (module, new ByReferenceType (type));
			method.CustomAttributes.Add (CreateMarker (module, 3));
			Assert.That (OptimizeObjCMsgSendStep.CanRewrite (method, out _), Is.False, type.FullName);
			AssertFrame (CreateMethod (module, new PointerType (type)), 0);
		}
		var blittable = CreateStruct (module, "Blittable", module.TypeSystem.IntPtr, 2);
		AssertFrame (CreateMethod (module, new ByReferenceType (blittable)), 0);
		AssertFrame (CreateMethod (module, new ByReferenceType (module.TypeSystem.Byte)), 0);
		AssertFrame (CreateMethod (module, new ByReferenceType (module.TypeSystem.Int64)), 0);
		var super = CreateMethod (module);
		super.Parameters [0].ParameterType = new ByReferenceType (blittable);
		super.PInvokeInfo.EntryPoint = "objc_msgSendSuper";
		Assert.That (OptimizeObjCMsgSendStep.CanRewrite (super, out _), Is.False, "Preserve managed receiver pinning");
		super.Parameters [0].ParameterType = new PointerType (blittable);
		AssertFrame (super, 0);
	}

	[Test]
	public void UnsupportedSignatures ()
	{
		using var module = ModuleDefinition.CreateModule ("Test", ModuleKind.Dll);
		foreach (var type in new [] { module.TypeSystem.Boolean, module.TypeSystem.Char, module.TypeSystem.String, new ArrayType (module.TypeSystem.IntPtr) })
			Assert.That (OptimizeObjCMsgSendStep.TryComputeFrameLength (CreateMethod (module, type), out _), Is.False, type.FullName);
		var packed = CreateStruct (module, "Packed", module.TypeSystem.Int32, 2);
		packed.PackingSize = 1;
		Assert.That (OptimizeObjCMsgSendStep.TryComputeFrameLength (CreateMethod (module, packed), out _), Is.False, "Packed struct");
		var method = CreateMethod (module);
		method.Name = "objc_msgSend_variadic";
		AssertFrame (method, 0);
		method.Name = "Send";
		method.CallingConvention = MethodCallingConvention.VarArg;
		Assert.That (OptimizeObjCMsgSendStep.TryComputeFrameLength (method, out _), Is.False, "Vararg calling convention");
		method.CallingConvention = MethodCallingConvention.Default;
		method.ImplAttributes |= MethodImplAttributes.Synchronized;
		Assert.That (OptimizeObjCMsgSendStep.TryComputeFrameLength (method, out _), Is.False, "Synchronized");
		method.ImplAttributes = MethodImplAttributes.PreserveSig;
		method.PInvokeInfo.Module.Name = "__Internal";
		Assert.That (OptimizeObjCMsgSendStep.TryComputeFrameLength (method, out _), Is.False, "Other library");
	}

	[Test]
	public void ExplicitlySizedAggregatesKeepTheOriginalPath ()
	{
		using var module = ModuleDefinition.CreateModule ("Test", ModuleKind.Dll);
		// CoreCLR passes this as an HFA with four floats, using all eight floating-point registers
		// for the first two arguments, so the third one goes on the stack.
		var padded = CreateStruct (module, "PaddedHfa", module.TypeSystem.Single, 3);
		padded.PackingSize = 0;
		padded.ClassSize = 16;
		Assert.That (OptimizeObjCMsgSendStep.TryComputeFrameLength (CreateMethod (module, padded, padded, padded), out _), Is.False, "Padded HFA");
		var outer = CreateStruct (module, "Outer", padded, 1);
		Assert.That (OptimizeObjCMsgSendStep.TryComputeFrameLength (CreateMethod (module, outer), out _), Is.False, "Nested padded HFA");
		var integers = CreateStruct (module, "PaddedIntegers", module.TypeSystem.Int32, 1);
		integers.PackingSize = 0;
		integers.ClassSize = 8;
		Assert.That (OptimizeObjCMsgSendStep.TryComputeFrameLength (CreateMethod (module, integers), out _), Is.False, "Padded integers");
	}

	static (MethodDefinition Direct, MethodDefinition Super) CreateArgumentsConstructors (ModuleDefinition module)
	{
		var arguments = CreateStruct (module, "ObjCMessageSendArguments", module.TypeSystem.IntPtr, 3);
		var direct = new MethodDefinition (".ctor", MethodAttributes.Public | MethodAttributes.SpecialName | MethodAttributes.RTSpecialName, module.TypeSystem.Void) { HasThis = true };
		direct.Parameters.Add (new ParameterDefinition (module.TypeSystem.IntPtr));
		direct.Parameters.Add (new ParameterDefinition (module.TypeSystem.IntPtr));
		var super = new MethodDefinition (".ctor", MethodAttributes.Public | MethodAttributes.SpecialName | MethodAttributes.RTSpecialName, module.TypeSystem.Void) { HasThis = true };
		super.Parameters.Add (new ParameterDefinition (new PointerType (module.TypeSystem.IntPtr)));
		super.Parameters.Add (new ParameterDefinition (module.TypeSystem.IntPtr));
		arguments.Methods.Add (direct);
		arguments.Methods.Add (super);
		return (direct, super);
	}

	[TestCase (false, false)]
	[TestCase (false, true)]
	[TestCase (true, false)]
	[TestCase (true, true)]
	public void WrapperChecksImmediatelyAfterNativeCall (bool super, bool structReturn)
	{
		using var module = ModuleDefinition.CreateModule ("Test", ModuleKind.Dll);
		var method = CreateMethod (module);
		if (super)
			method.PInvokeInfo.EntryPoint = "objc_msgSendSuper";
		method.ReturnType = structReturn ? CreateStruct (module, "Result", module.TypeSystem.Int64, 3) : module.TypeSystem.IntPtr;
		var check = new MethodDefinition ("ThrowPendingException", MethodAttributes.Public | MethodAttributes.Static, module.TypeSystem.Void);
		method.DeclaringType.Methods.Add (check);
		var (direct, superConstructor) = CreateArgumentsConstructors (module);
		OptimizeObjCMsgSendStep.Rewrite (method, 32, check, direct, superConstructor);
		Assert.That (method.IsPInvokeImpl, Is.False, "Managed wrapper");
		var instructions = method.Body.Instructions;
		var native = (MethodDefinition) instructions [instructions.Count - 3].Operand;
		Assert.That (native.PInvokeInfo.Module.Name, Is.EqualTo ("__Internal"));
		Assert.That (native.PInvokeInfo.EntryPoint, Is.EqualTo ("xamarin_fixed_objc_msgSend"));
		Assert.That (native.IsPrivate, Is.True);
		Assert.That (native.IsPreserveSig, Is.True);
		Assert.That (native.ReturnType, Is.SameAs (method.ReturnType));
		Assert.That (native.Parameters [0].ParameterType.IsPointer, Is.True, "Descriptor pointer");
		Assert.That (method.Body.Variables.Single ().VariableType.Resolve (), Is.SameAs (direct.DeclaringType), "Descriptor local");
		Assert.That (instructions.Select (v => v.OpCode).Take (5), Is.EqualTo (new [] { OpCodes.Ldloca, OpCodes.Ldarg, OpCodes.Ldc_I4, OpCodes.Conv_I, OpCodes.Call }), "Descriptor construction");
		Assert.That (instructions [2].Operand, Is.EqualTo (32), "Frame length");
		Assert.That (((MethodReference) instructions [4].Operand).Resolve (), Is.SameAs (super ? superConstructor : direct), "Constructor");
		Assert.That (instructions.TakeLast (3).Select (v => v.OpCode), Is.EqualTo (new [] { OpCodes.Call, OpCodes.Call, OpCodes.Ret }));
		Assert.That (instructions [instructions.Count - 2].Operand, Is.SameAs (check));
	}

	[Test]
	public void NativeHandleReceiverUsesItsPointerConversion ()
	{
		using var module = ModuleDefinition.CreateModule ("Test", ModuleKind.Dll);
		var handle = CreateStruct (module, "NativeHandle", module.TypeSystem.IntPtr, 1);
		handle.Namespace = "ObjCRuntime";
		var conversion = new MethodDefinition ("op_Implicit", MethodAttributes.Public | MethodAttributes.Static, module.TypeSystem.IntPtr);
		conversion.Parameters.Add (new ParameterDefinition (handle));
		handle.Methods.Add (conversion);
		var method = CreateMethod (module);
		method.Parameters [0].ParameterType = handle;
		var check = new MethodDefinition ("ThrowPendingException", MethodAttributes.Public | MethodAttributes.Static, module.TypeSystem.Void);
		method.DeclaringType.Methods.Add (check);
		var (direct, super) = CreateArgumentsConstructors (module);
		OptimizeObjCMsgSendStep.Rewrite (method, 0, check, direct, super);
		Assert.That (method.Body.Instructions [2].OpCode, Is.EqualTo (OpCodes.Call));
		Assert.That (((MethodReference) method.Body.Instructions [2].Operand).Resolve (), Is.SameAs (conversion));
	}
}
