//
// The rule reports
//
// !missing-pinvoke!
//		if headers defines functions that we have not bound with [DllImport]
//
// !unknown-pinvoke!
//		if we have [DllImport] that were not found in headers
//		NOTE: introspection tests checks if those exists at runtime, i.e. they might
//			just be undocumented (or not in the headers)
//
// !wrong-pinvoke-signature!
//		if an import doesn't match the native parameter count or a known ABI type
//

using System.Text.RegularExpressions;

namespace Extrospection {

	// track all [DllImport]
	class DllImportCheck : BaseVisitor {
		public DllImportCheck (BindingResult bindingResult)
			: base (bindingResult)
		{
		}

		Dictionary<string, List<MethodDefinition>> dllimports = new ();
		HashSet<string> found = new HashSet<string> ();

		public override void VisitManagedMethod (MethodDefinition method)
		{
			if (!method.IsPInvokeImpl || !method.HasPInvokeInfo)
				return;

			var info = method.PInvokeInfo;
			if (info.Module.Name == "__Internal")
				return;

			var name = info.EntryPoint ?? method.Name;
			if (!dllimports.TryGetValue (name, out var methods))
				dllimports.Add (name, methods = new ());
			methods.Add (method);
		}

		public override void VisitFunctionDecl (FunctionDecl decl)
		{
			CheckSignatures (decl);

			// skip macros : we generally implement them but their name is lost (so no matching is possible)
			if (!decl.IsExternC)
				return;

			var name = decl.Name;
			// do not consider _* or __* as public API that should be bound
			if (name [0] == '_')
				return;

			var framework = Helpers.GetFramework (decl);
			if (framework is null)
				return;

			// check availability macros to see if the API is available on the OS and not deprecated
			if (!decl.IsAvailable ())
				return;

			if (!dllimports.ContainsKey (name)) {
				// if we find functions without matching DllImport then we report them
				// but don't report deprecated functions
				if (!decl.IsDeprecated ())
					Log.On (framework).Add ($"!missing-pinvoke! {name} is not bound");
				return;
			}

			found.Add (name);
		}

		void CheckSignatures (FunctionDecl decl)
		{
			// Check imports from system headers too, without changing the existing presence diagnostics.
			if (!decl.IsExternC || !decl.IsAvailable ())
				return;

			using var mangling = decl.Handle.Mangling;
			var entryPoint = mangling.ToString ();
			if (entryPoint.Length == 0)
				entryPoint = decl.Name;
			else if (entryPoint [0] == '_')
				entryPoint = entryPoint.Substring (1);

			// The Objective-C runtime dispatches these calls according to the selector's signature.
			if (entryPoint.StartsWith ("objc_msgSend", StringComparison.Ordinal))
				return;

			if (dllimports.TryGetValue (entryPoint, out var methods)) {
				foreach (var method in methods)
					CheckSignature (decl, entryPoint, method);
			}
		}

		static void CheckSignature (FunctionDecl decl, string entryPoint, MethodDefinition method)
		{
			void Report (string mismatch)
			{
				Log.On (Helpers.GetFramework (method)).Add ($"!wrong-pinvoke-signature! {entryPoint} ({method.FullName}): {mismatch}");
			}

			void CompareType (string position, ClangSharp.Type nativeType, TypeReference managedType, IMarshalInfoProvider marshalInfo)
			{
				var native = GetNativeAbiType (nativeType);
				var managed = GetManagedAbiType (managedType, marshalInfo);
				if (native != managed && (native == AbiType.Void || managed == AbiType.Void ||
					(native != AbiType.Unknown && managed != AbiType.Unknown))) {
					var nativeName = Regex.Replace (nativeType.ToString (), @"\s+_(?:Nonnull|Nullable(?:_result)?|Null_unspecified)\b", "");
					Report ($"{position}: native {nativeName}, managed {managedType.FullName}");
				}
			}

			CompareType ("return type", decl.ReturnType, method.ReturnType, method.MethodReturnType);
			if (decl.Type.CanonicalType is not FunctionProtoType prototype)
				return;

			var nativeCount = prototype.ParamTypes.Count;
			var managedCount = method.Parameters.Count;
			if (managedCount < nativeCount || (!prototype.IsVariadic && managedCount != nativeCount))
				Report ($"parameter count: native {(prototype.IsVariadic ? "at least " : "")}{nativeCount}, managed {managedCount}");

			for (var i = 0; i < Math.Min (nativeCount, managedCount); i++) {
				var parameter = method.Parameters [i];
				CompareType ($"parameter {i + 1}", prototype.ParamTypes [i], parameter.ParameterType, parameter);
			}
		}

		enum AbiType {
			Unknown,
			Void,
			Integer8,
			Integer16,
			Integer32,
			Integer64,
			Float32,
			Float64,
		}

		// Xtro parses Apple SDKs for arm64. Pointers and same-width integers use the same ABI class.
		static AbiType GetNativeAbiType (ClangSharp.Type type)
		{
			type = type.CanonicalType;
			if (type is EnumType enumType)
				type = enumType.Decl.IntegerType.CanonicalType;

			return type.Kind switch {
				CXTypeKind.CXType_Void => AbiType.Void,
				CXTypeKind.CXType_Bool or CXTypeKind.CXType_Char_S or CXTypeKind.CXType_Char_U or CXTypeKind.CXType_SChar or CXTypeKind.CXType_UChar => AbiType.Integer8,
				CXTypeKind.CXType_Short or CXTypeKind.CXType_UShort => AbiType.Integer16,
				CXTypeKind.CXType_Int or CXTypeKind.CXType_UInt => AbiType.Integer32,
				CXTypeKind.CXType_Long or CXTypeKind.CXType_ULong or CXTypeKind.CXType_LongLong or CXTypeKind.CXType_ULongLong or
					CXTypeKind.CXType_Pointer or CXTypeKind.CXType_BlockPointer or CXTypeKind.CXType_ObjCObjectPointer or
					CXTypeKind.CXType_ObjCId or CXTypeKind.CXType_ObjCClass or CXTypeKind.CXType_ObjCSel => AbiType.Integer64,
				CXTypeKind.CXType_Float => AbiType.Float32,
				CXTypeKind.CXType_Double => AbiType.Float64,
				_ => AbiType.Unknown,
			};
		}

		static AbiType GetManagedAbiType (TypeReference type, IMarshalInfoProvider marshalInfo)
		{
			if (marshalInfo.HasMarshalInfo)
				return AbiType.Unknown;

			if (type.IsPointer || type.IsByReference || type.IsFunctionPointer || type.FullName == "ObjCRuntime.NativeHandle")
				return AbiType.Integer64;
			if (type.FullName == "System.Runtime.InteropServices.NFloat")
				return AbiType.Float64;
			if (type.MetadataType == MetadataType.ValueType && type.Resolve () is { IsEnum: true } enumType)
				type = EnumCheck.GetEnumUnderlyingType (enumType);

			return type.MetadataType switch {
				MetadataType.Void => AbiType.Void,
				MetadataType.SByte or MetadataType.Byte => AbiType.Integer8,
				MetadataType.Int16 or MetadataType.UInt16 => AbiType.Integer16,
				MetadataType.Int32 or MetadataType.UInt32 => AbiType.Integer32,
				MetadataType.Int64 or MetadataType.UInt64 or MetadataType.IntPtr or MetadataType.UIntPtr => AbiType.Integer64,
				MetadataType.Single => AbiType.Float32,
				MetadataType.Double => AbiType.Float64,
				_ => AbiType.Unknown,
			};
		}

		public override void EndVisit ()
		{
			// at this stage anything else we have is not something we could find in Apple's headers
			// e.g. a typo in the name
			foreach (var kvp in dllimports.Where (v => !found.Contains (v.Key))) {
				var extra = kvp.Key;
				var framework = Helpers.GetFramework (kvp.Value [0]);
				Log.On (framework).Add ($"!unknown-pinvoke! {extra} bound");
			}
		}
	}
}
