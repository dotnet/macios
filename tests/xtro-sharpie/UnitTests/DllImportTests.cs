// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using ClangSharp;
using ClangSharp.Interop;
using Extrospection;
using Mono.Cecil;
using Sharpie.Bind;

namespace Xamarin.Tests;

[TestFixture]
[NonParallelizable]
public class DllImportTests {
	const string Library = "DllImportTests";

	[Test]
	public void ChecksEveryImportOfTheSameEntryPoint ()
	{
		using var module = ModuleDefinition.CreateModule (Library, ModuleKind.Dll);
		var types = module.TypeSystem;
		var check = new DllImportCheck (new BindingResult ());
		AddImport (check, module, "Correct", "native", types.Void, types.IntPtr, types.UInt32, types.Single);
		AddImport (check, module, "Mismatch", "native", types.IntPtr, types.IntPtr, types.Int64, types.Int32);
		AddImport (check, module, "TooFew", "native", types.Void, types.IntPtr, types.UInt32);
		AddImport (check, module, "Send", "objc_msgSend", types.Int32, types.IntPtr, types.IntPtr);

		var messages = Check (check, """
			typedef const void *handle_t;
			void native(handle_t handle, unsigned int count, float value);
			id objc_msgSend(id self, SEL op, ...);
			""");
		Assert.That (messages, Is.EquivalentTo (new [] {
			"!wrong-pinvoke-signature! native (System.IntPtr DllImportTests.Imports::Mismatch(System.IntPtr,System.Int64,System.Int32)): return type: native void, managed System.IntPtr",
			"!wrong-pinvoke-signature! native (System.IntPtr DllImportTests.Imports::Mismatch(System.IntPtr,System.Int64,System.Int32)): parameter 2: native unsigned int, managed System.Int64",
			"!wrong-pinvoke-signature! native (System.IntPtr DllImportTests.Imports::Mismatch(System.IntPtr,System.Int64,System.Int32)): parameter 3: native float, managed System.Int32",
			"!wrong-pinvoke-signature! native (System.Void DllImportTests.Imports::TooFew(System.IntPtr,System.UInt32)): parameter count: native 3, managed 2",
		}));
	}

	[Test]
	public void ChecksFixedParametersOfAliasedVariadicFunction ()
	{
		using var module = ModuleDefinition.CreateModule (Library, ModuleKind.Dll);
		var types = module.TypeSystem;
		var check = new DllImportCheck (new BindingResult ());
		AddImport (check, module, "FixedAndOptional", "alias", types.Int32, types.IntPtr, types.Double);
		AddImport (check, module, "NoFixed", "alias", types.Int32);

		var messages = Check (check, """int native(const char *format, ...) __asm("_alias");""");
		Assert.That (messages, Is.EqualTo (new [] {
			"!wrong-pinvoke-signature! alias (System.Int32 DllImportTests.Imports::NoFixed()): parameter count: native at least 1, managed 0",
		}));
	}

	static void AddImport (DllImportCheck check, ModuleDefinition module, string name, string entryPoint, TypeReference returnType, params TypeReference [] parameterTypes)
	{
		var type = module.GetType ("DllImportTests.Imports");
		if (type is null) {
			type = new TypeDefinition (Library, "Imports", TypeAttributes.NotPublic);
			module.Types.Add (type);
		}
		var method = new MethodDefinition (name, MethodAttributes.Static | MethodAttributes.PInvokeImpl, returnType) {
			PInvokeInfo = new PInvokeInfo (PInvokeAttributes.CallConvCdecl, entryPoint, new ModuleReference (Library)),
		};
		type.Methods.Add (method);
		foreach (var parameter in parameterTypes)
			method.Parameters.Add (new ParameterDefinition (parameter));
		check.VisitManagedMethod (method);
	}

	static string [] Check (DllImportCheck check, string declarations)
	{
		var directory = Cache.CreateTemporaryDirectory ();
		var header = Path.Combine (directory, "functions.h");
		var previousPlatform = Helpers.Platform;
		Helpers.Platform = Platforms.macOS;
		Log.On (Library).Clear ();
		try {
			File.WriteAllText (header, declarations);
			using var index = CXIndex.Create ();
			var result = CXTranslationUnit.TryParse (index, header, ["-x", "objective-c", "-target", "arm64-apple-macos"], [],
				CXTranslationUnit_Flags.CXTranslationUnit_None, out var handle);
			Assert.That (result, Is.EqualTo (CXErrorCode.CXError_Success), "Parsing synthetic header");
			using var unit = TranslationUnit.GetOrCreate (handle);
			Assert.That (unit, Is.Not.Null, "Translation unit");
			Assert.That (unit.Handle.NumDiagnostics, Is.Zero, "Synthetic header diagnostics");
			check.Visit (unit.TranslationUnitDecl);
			return Log.On (Library).Distinct ().ToArray ();
		} finally {
			Log.On (Library).Clear ();
			Helpers.Platform = previousPlatform;
			Directory.Delete (directory, true);
		}
	}
}
