namespace Extrospection {
	public class DeprecatedCheck : BaseVisitor {
		Dictionary<(string Name, bool IsCategory), VersionTuple> ObjCDeprecatedItems = new Dictionary<(string Name, bool IsCategory), VersionTuple> ();
		Dictionary<string, VersionTuple> ObjCDeprecatedSelectors = new Dictionary<string, VersionTuple> ();
		Dictionary<string, VersionTuple> PlainCDeprecatedFunctions = new Dictionary<string, VersionTuple> ();
		static readonly IEqualityComparer<(string Framework, string Name)> EnumNamesComparer = EqualityComparer<(string Framework, string Name)>.Create (
			(x, y) => StringComparer.OrdinalIgnoreCase.Equals (x.Framework, y.Framework) && StringComparer.OrdinalIgnoreCase.Equals (x.Name, y.Name),
			x => HashCode.Combine (StringComparer.OrdinalIgnoreCase.GetHashCode (x.Framework), StringComparer.OrdinalIgnoreCase.GetHashCode (x.Name)));
		Dictionary<(string Framework, string Name), VersionTuple?> DeprecatedEnums = new Dictionary<(string Framework, string Name), VersionTuple?> (EnumNamesComparer);
		HashSet<(string Framework, string Name)> UnavailableEnums = new HashSet<(string Framework, string Name)> (EnumNamesComparer);

		List<TypeDefinition> ManagedTypes = new List<TypeDefinition> ();
		Dictionary<string, MethodDefinition> dllimports = new Dictionary<string, MethodDefinition> ();

		public DeprecatedCheck (BindingResult bindingResult)
			: base (bindingResult)
		{
		}

		public override void VisitManagedMethod (MethodDefinition method)
		{
			if (!method.IsPInvokeImpl || !method.HasPInvokeInfo)
				return;

			// we don't decorate OpenTK types with availability
			var dt = method.DeclaringType;
			var ns = dt.IsNested ? dt.DeclaringType.Namespace : dt.Namespace;
			if (ns.StartsWith ("OpenTK.", StringComparison.Ordinal))
				return;

			var info = method.PInvokeInfo;
			if (info.Module.Name == "__Internal")
				return;

			// there are duplicated declarations, only the last will be reported
			dllimports [info.EntryPoint] = method;
		}

		public override void EndVisit ()
		{
			foreach (var objcEntry in ObjCDeprecatedItems)
				ProcessObjcEntry (objcEntry.Key.Name, objcEntry.Key.IsCategory, objcEntry.Value);

			foreach (var objcEntry in ObjCDeprecatedSelectors)
				ProcessObjcSelector (objcEntry.Key, objcEntry.Value);

			foreach (var cEntry in PlainCDeprecatedFunctions)
				ProcessCFunction (cEntry.Key, cEntry.Value);

			foreach (var type in ManagedTypes) {
				if (!type.IsEnum || !type.IsPublic)
					continue;
				var framework = Helpers.GetFramework (type);
				var name = type.GetName () ?? type.Name;
				if (!UnavailableEnums.Contains ((framework, name)) && DeprecatedEnums.TryGetValue ((framework, name), out var version))
					ProcessItem (type, name, version, framework);
			}
		}

		void ProcessObjcEntry (string objcClassName, bool isCategory, VersionTuple objcVersion)
		{
			// Category names can collide with unrelated Objective-C class names.
			var managedType = ManagedTypes.FirstOrDefault (x => Helpers.GetName (x) == objcClassName && x.IsPublic && (x.IsSealed && x.IsAbstract) == isCategory);
			if (managedType is not null) {
				var framework = Helpers.GetFramework (managedType);
				if (framework is not null)
					ProcessItem (managedType, Helpers.GetName (managedType), objcVersion, framework);
			}
		}

		void ProcessObjcSelector (string fullname, VersionTuple objcVersion)
		{
			var class_method = fullname [0] == '+';
			var n = fullname.IndexOf ("::");
			string objcClassName = fullname.Substring (class_method ? 1 : 0, n);
			string selector = fullname.Substring (n + 2);

			var managedType = ManagedTypes.FirstOrDefault (x => Helpers.GetName (x) == objcClassName);
			if (managedType is not null) {
				var framework = Helpers.GetFramework (managedType);
				if (framework is null)
					return;

				// If the entire type is deprecated, call it good enough
				if (AttributeHelpers.HasAnyDeprecationForCurrentPlatform (managedType))
					return;

				var matchingMethod = managedType.Methods.FirstOrDefault (x => x.GetSelector () == selector && x.IsPublic && x.IsStatic == class_method);
				if (matchingMethod is not null)
					ProcessItem (matchingMethod, fullname, objcVersion, framework);
			}
		}

		void ProcessCFunction (string fullname, VersionTuple objcVersion)
		{
			if (dllimports.TryGetValue (fullname, out var method)) {
				var dt = method.DeclaringType;
				var framework = Helpers.GetFramework (dt);
				if (framework is null)
					return;

				// If the entire type is deprecated, call it good enough
				if (AttributeHelpers.HasAnyDeprecationForCurrentPlatform (dt))
					return;

				ProcessItem (method, fullname, objcVersion, framework);
			}
		}

		public void ProcessItem (ICustomAttributeProvider item, string? itemName, VersionTuple? objcVersion, string framework)
		{
			// Our bindings do not need have [Deprecated] for ancient versions we don't support anymore
			if (objcVersion.HasValue && VersionHelpers.VersionTooOldToCare (objcVersion.Value))
				return;

			// In some cases we've used [Advice] when entire types are deprecated
			// TODO - This is a hack, we shouldn't be doing ^
			if (AttributeHelpers.HasAnyAdvice (item))
				return;

			// Don't version check us when Apple does __attribute__((availability(macos, introduced=10.0, deprecated=100000)));
			// #define __API_TO_BE_DEPRECATED 100000
			if (objcVersion.HasValue && objcVersion.Value.Major == 100000)
				return;

			if (!AttributeHelpers.HasAnyDeprecationForCurrentPlatform (item)) {
				Log.On (framework).Add ($"!deprecated-attribute-missing! {itemName} missing a [Deprecated] attribute");
				return;
			}

			if (!objcVersion.HasValue)
				return;

			// Some APIs have both a [Deprecated] and [Obsoleted]. Bias towards [Obsoleted].
			bool foundObsoleted = AttributeHelpers.FindObsolete (item, out var managedVersion);
			if (foundObsoleted) {
				if (managedVersion is not null && !ManagedBeforeOrEqualToObjcVersion (objcVersion.Value, managedVersion))
					Log.On (framework).Add ($"!deprecated-attribute-wrong! {itemName} has {managedVersion} not {objcVersion} on [Obsoleted] attribute");
				return;
			}

			bool foundDeprecated = AttributeHelpers.FindDeprecated (item, out managedVersion);
			if (foundDeprecated && managedVersion is not null && !ManagedBeforeOrEqualToObjcVersion (objcVersion.Value, managedVersion))
				Log.On (framework).Add ($"!deprecated-attribute-wrong! {itemName} has {managedVersion} not {objcVersion} on [Deprecated] attribute");
		}

		public static bool ManagedBeforeOrEqualToObjcVersion (VersionTuple objcVersionTuple, Version managedVersion)
		{
			// Often header files will soft deprecate APIs versions before a formal deprecation (10.7 soft vs 10.10 formal). Accept older deprecation values
			return managedVersion <= VersionHelpers.Convert (objcVersionTuple);
		}

		public override void VisitManagedType (TypeDefinition type)
		{
			ManagedTypes.Add (type);
		}

		public override void VisitObjCCategoryDecl (ObjCCategoryDecl decl) => VisitItem (decl);
		public override void VisitObjCInterfaceDecl (ObjCInterfaceDecl decl) => VisitItem (decl);

		public override void VisitEnumDecl (EnumDecl decl)
		{
			VisitEnum (decl, decl);
		}

		public override void VisitTypedefDecl (TypedefDecl decl)
		{
			var enumType = decl.UnderlyingType.UnqualifiedDesugaredType as EnumType;
			if (!decl.IsAvailable () || (enumType is not null && !enumType.Decl.IsAvailable ())) {
				var framework = Helpers.GetFramework (decl);
				if (framework is not null)
					UnavailableEnums.Add ((framework, decl.Name));
				return;
			}

			VisitEnum (decl, decl);
			if (enumType is not null)
				VisitEnum (enumType.Decl, decl);
		}

		void VisitEnum (NamedDecl decl, NamedDecl namedDecl)
		{
			var name = namedDecl.Name;
			if (string.IsNullOrEmpty (name) || !decl.IsAvailable () || !decl.IsDeprecated ())
				return;

			var framework = Helpers.GetFramework (namedDecl);
			if (framework is null)
				return;

			var key = (framework, name);
			if (decl.Attrs.Any (attr => attr.Kind == CX_AttrKind.CX_AttrKind_Deprecated)) {
				DeprecatedEnums [key] = null;
				return;
			}

			// Match IsDeprecated's platform selection, including iOS inheritance, without changing
			// the platform selection used by the existing Objective-C and C function checks.
			var platforms = new [] { Helpers.Platform.AsPlatformAttributeString (), "anyappleos" };
			if (Helpers.Platform == Platforms.MacCatalyst || Helpers.Platform == Platforms.tvOS)
				platforms = platforms.Concat (new [] { "ios" }).ToArray ();
			foreach (var platform in platforms) {
				if (!AttributeHelpers.FindObjcDeprecated (decl.Attrs, out var version, platform))
					continue;
				if (!DeprecatedEnums.TryGetValue (key, out var previous) || (previous.HasValue && VersionHelpers.Convert (version) < VersionHelpers.Convert (previous.Value)))
					DeprecatedEnums [key] = version;
				break;
			}
		}

		void VisitItem (NamedDecl decl)
		{
			if (AttributeHelpers.FindObjcDeprecated (decl.Attrs, out VersionTuple version)) {
				// `(anonymous)` has a null name
				var name = decl.Name;
				if (name is not null)
					ObjCDeprecatedItems [(name, decl is ObjCCategoryDecl)] = version;
			}
		}

		public override void VisitObjCMethodDecl (ObjCMethodDecl decl)
		{
			if (AttributeHelpers.FindObjcDeprecated (decl.Attrs, out VersionTuple version)) {
				var qn = decl.QualifiedName;
				if (decl.IsClassMethod)
					qn = "+" + qn;
				ObjCDeprecatedSelectors [qn] = version;
			}
		}

		public override void VisitFunctionDecl (FunctionDecl decl)
		{
			if (AttributeHelpers.FindObjcDeprecated (decl.Attrs, out VersionTuple version))
				PlainCDeprecatedFunctions [decl.QualifiedName] = version;
		}
	}
}
