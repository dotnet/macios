//
// The rule reports
//
// !duplicate-field-name!
//		if we have duplicated [Field] / code to export the same field more than once
//
// !missing-field!
//		if headers defines fields that we have not bound as [Field]
//		NOTE: we still have amnually bound fields :(
//
// !unknown-field!
//		if we have [Field] that were not found in headers
//		NOTE: introspection tests checks if those exists at runtime, i.e. they might
//			just be undocumented (or not in the headers)
//

namespace Extrospection {

	public class FieldCheck : BaseVisitor {

		Dictionary<string, MemberReference> fields = new Dictionary<string, MemberReference> ();
		HashSet<string> matchedFields = new ();

		public FieldCheck (BindingResult bindingResult)
			: base (bindingResult)
		{
		}

		public override void VisitManagedType (TypeDefinition type)
		{
			if (type.HasProperties) {
				foreach (var p in type.Properties) {
					if (!p.HasCustomAttributes)
						continue;
					var getter = p.GetMethod;
					// mostly static getters but not in the case of generated EventArgs.g.cs
					if (getter is null)
						continue;

					CheckAttributes (p.FullName, p);
				}
			}

			if (type.HasFields) {
				foreach (var f in type.Fields) {
					if (!f.HasCustomAttributes || !f.IsStatic)
						continue;
					CheckAttributes (f.FullName, f);
				}
			}
		}

		void CheckAttributes (string memberName, ICustomAttributeProvider p)
		{
			foreach (var ca in p.CustomAttributes) {
				if (ca.Constructor.DeclaringType.Name != "FieldAttribute"
					&& ca.Constructor.DeclaringType.Name != "FieldAttribute`1")
					continue;

				var name = (string) ca.ConstructorArguments [0].Value!;

				if (!fields.TryGetValue (name, out var mr))
					fields.Add (name, (MemberReference) p);
				else {
					// not critical and quite noisy with current API profile
					// Console.WriteLine ("!duplicate-field-name! {0} [Field] exists as both {1} and {2}", name, memberName, mr.FullName);
				}
			}
		}

		public override void VisitVarDecl (VarDecl decl)
		{
			if (!decl.IsExternC)
				return;

			if (!decl.IsAvailable ())
				return;

			var name = decl.Name;
			// System headers can validate existing fields without expanding the missing framework API surface.
			if (fields.ContainsKey (name)) {
				matchedFields.Add (name);
				return;
			}

			var framework = Helpers.GetFramework (decl);
			if (framework is null)
				return;

			if (!decl.IsDeprecated ())
				Log.On (framework).Add ($"!missing-field! {name} not bound");
		}

		public override void EndVisit ()
		{
			// at this stage anything else we have is not something we could find in Apple's headers
			foreach (var key in fields.Keys.Except (matchedFields)) {
				var member = fields [key];
				if (((ICustomAttributeProvider) member).IsObsolete () || member.DeclaringType.Resolve ()?.IsObsolete () == true)
					continue;
				var framework = Helpers.GetFramework (member);
				Log.On (framework).Add ($"!unknown-field! {key} bound");
			}
		}
	}
}
