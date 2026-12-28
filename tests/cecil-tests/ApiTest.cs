using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;

using NUnit.Framework;

using Mono.Cecil;
using Mono.Cecil.Cil;

using Xamarin.Tests;
using Xamarin.Utils;

#nullable enable

namespace Cecil.Tests {

	[TestFixture]
	public partial class ApiTest {
		[TestCaseSource (typeof (Helper), nameof (Helper.NetPlatformImplementationAssemblyDefinitions))]
		public void ARConfiguration_IsSupported (AssemblyInfo info)
		{
			var assembly = info.Assembly;
			if (!assembly.EnumerateTypes (type => type.Is ("ARKit", "ARConfiguration")).Any ())
				Assert.Ignore ("This assembly doesn't contain ARKit.ARConfiguration.");

			var subclasses = assembly.EnumerateTypes (type => !type.Is ("ARKit", "ARConfiguration") && type.IsSubclassOf ("ARKit", "ARConfiguration")).ToArray ();
			Assert.That (subclasses, Is.Not.Empty, "At least some subclasses");
			foreach (var type in subclasses) {
				var getter = type.Methods.SingleOrDefault (m => m.Name == "get_IsSupported" && m.IsPublic && m.IsStatic && !m.HasParameters);
				Assert.That (getter, Is.Not.Null, $"{type.FullName} must declare its own IsSupported getter.");
				if (getter is null)
					continue;

				var receivingClasses = getter.Body.Instructions
					.Where (i => i.OpCode == OpCodes.Ldsfld && i.Operand is FieldReference field && field.Name == "class_ptr")
					.Select (i => ((FieldReference) i.Operand).DeclaringType.FullName);
				Assert.That (receivingClasses, Is.EqualTo (new [] { type.FullName }), $"{type.FullName}.IsSupported must dispatch to the subclass's native class.");
			}
		}

		[Test]
		public void TypeNamesDifferingOnlyByCase ()
		{
			Configuration.IgnoreIfAnyIgnoredPlatforms ();

			var failures = Helper.NetPlatformAssemblyDefinitions
				.SelectMany (info => info.Assembly.EnumerateTypes ())
				.Select (type => type.FullName)
				.Distinct (StringComparer.Ordinal)
				.GroupBy (name => name, StringComparer.OrdinalIgnoreCase)
				.Where (group => group.Count () > 1)
				.Select (group => string.Join (", ", group.OrderBy (name => name, StringComparer.Ordinal)))
				.ToHashSet (StringComparer.Ordinal);

			Helper.AssertFailures (failures, knownFailuresTypeNamesDifferingOnlyByCase, nameof (knownFailuresTypeNamesDifferingOnlyByCase), "Type full names must not differ only by case across platforms");
		}

		[TestCaseSource (typeof (Helper), nameof (Helper.NetPlatformImplementationAssemblyDefinitions))]
		public void Vision_StaticRevisionDispatch (AssemblyInfo info)
		{
			foreach (var name in new [] { "VNGeneratePersonSegmentationRequest", "VNTrackOpticalFlowRequest" }) {
				var type = info.Assembly.MainModule.GetType ("Vision", name);
				Assert.That (type, Is.Not.Null, name);
				foreach (var propertyName in new [] { "CurrentRevision", "DefaultRevision", "WeakSupportedRevisions" }) {
					var property = type.Properties.SingleOrDefault (p => p.Name == propertyName);
					Assert.That (property, Is.Not.Null, $"{name}.{propertyName} must be declared on the subclass.");
					if (property is null)
						continue;
					var getter = property.GetMethod;
					Assert.That (getter.IsPublic && getter.IsStatic, Is.True, $"{name}.{propertyName} must be public and static.");
					var receivers = getter.Body.Instructions
						.Where (i => i.OpCode == OpCodes.Ldsfld && i.Operand is FieldReference f && f.Name == "class_ptr")
						.Select (i => ((FieldReference) i.Operand).DeclaringType.FullName);
					Assert.That (receivers, Is.EqualTo (new [] { type.FullName }), $"{name}.{propertyName} receiving class");
				}
				var wrapper = type.Properties.SingleOrDefault (p => p.Name == "SupportedRevisions");
				Assert.That (wrapper, Is.Not.Null, $"{name}.SupportedRevisions must be declared on the subclass.");
				if (wrapper is null)
					continue;
				Assert.That (wrapper.GetMethod.IsPublic && wrapper.GetMethod.IsStatic, Is.True, $"{name}.SupportedRevisions must be public and static.");
				var calls = wrapper.GetMethod.Body.Instructions
					.Where (i => i.Operand is MethodReference m && m.Name == "get_WeakSupportedRevisions")
					.Select (i => ((MethodReference) i.Operand).DeclaringType.FullName);
				Assert.That (calls, Is.EqualTo (new [] { type.FullName }), $"{name}.SupportedRevisions uses the subclass property");
			}
		}

		[TestCaseSource (typeof (Helper), nameof (Helper.NetPlatformAssemblyDefinitions))]
		[TestCaseSource (typeof (Helper), nameof (Helper.NetPlatformImplementationAssemblyDefinitions))]
		public void StrongDictionaryPropertiesHaveGettersAndSetters (AssemblyInfo info)
		{
			// https://github.com/dotnet/macios/issues/7222
			// A getter-only property doesn't stop callers from changing the underlying dictionary.
			// Require setters too, so a mistaken read-only binding doesn't prevent callers from setting a value.
			var types = info.Assembly.EnumerateTypes (type => !type.Is ("Foundation", "DictionaryContainer") && type.IsSubclassOf ("Foundation", "DictionaryContainer")).ToArray ();
			Assert.That (types, Is.Not.Empty, "Strong dictionary types");
			List<string>? failures = null;

			foreach (var type in types) {
				foreach (var property in type.Properties) {
					if (property.GetMethod?.IsPublic != true && property.SetMethod?.IsPublic != true)
						continue;
					if (property.GetMethod?.IsStatic == true || property.SetMethod?.IsStatic == true)
						continue;

					if (property.GetMethod?.IsPublic != true)
						AddFailure (ref failures, $"{property.FullName} must have a public getter.");
					if (property.SetMethod?.IsPublic != true)
						AddFailure (ref failures, $"{property.FullName} must have a public setter.");
				}
			}

			Assert.That (failures, Is.Null.Or.Empty, "Strong dictionary properties must have public getters and setters.");
		}

		[TestCaseSource (typeof (Helper), nameof (Helper.NetPlatformAssemblyDefinitions))]
		public void ARConfiguration_GetSupportedVideoFormats (AssemblyInfo info)
		{
			// all subclasses of ARConfiguration must (re)export 'GetSupportedVideoFormats'
			var assembly = info.Assembly;
			List<string>? failures = null;

			if (!assembly.EnumerateTypes ((type) => type.Is ("ARKit", "ARConfiguration")).Any ())
				Assert.Ignore (); // This assembly doesn't contain ARKit.ARConfiguration

			var subclasses = assembly.EnumerateTypes ((type) => !type.Is ("ARKit", "ARConfiguration") && type.IsSubclassOf ("ARKit", "ARConfiguration"));
			Assert.That (subclasses, Is.Not.Empty, "At least some subclasses");

			foreach (var type in subclasses) {
				var method = type.Methods.SingleOrDefault (m => m.Name == "GetSupportedVideoFormats" && m.IsPublic && m.IsStatic && !m.HasParameters);
				if (method is null)
					AddFailure (ref failures, $"The type {type.FullName} does not implement the method GetSupportedVideoFormats.");
			}

			Assert.That (failures, Is.Null.Or.Empty, "All subclasses from ARConfiguration must explicitly implement GetSupportedVideoFormats.");
		}

		[TestCaseSource (typeof (Helper), nameof (Helper.NetPlatformAssemblyDefinitions))]
		public void CNAssetPreprocessConfiguration_Constructors (AssemblyInfo info)
		{
			var type = info.Assembly.MainModule.GetType ("Cinematic.CNAssetPreprocessConfiguration");
			if (info.Platform == ApplePlatform.TVOS) {
				Assert.That (type, Is.Null, "CNAssetPreprocessConfiguration is unavailable on tvOS.");
				return;
			}

			Assert.That (type, Is.Not.Null, "CNAssetPreprocessConfiguration must be available.");
			var constructors = type.Methods.Where (m => m.IsConstructor && m.IsPublic).ToArray ();
			Assert.That (constructors, Has.Length.EqualTo (1), "Only the destination URL constructor should be public.");
			Assert.That (constructors [0].Parameters, Has.Count.EqualTo (1), "Constructor parameter count");
			Assert.That (constructors [0].Parameters [0].ParameterType.FullName, Is.EqualTo ("Foundation.NSUrl"), "Destination URL parameter");
		}

		[TestCaseSource (typeof (Helper), nameof (Helper.NetPlatformAssemblyDefinitions))]
		[TestCaseSource (typeof (Helper), nameof (Helper.NetPlatformImplementationAssemblyDefinitions))]
		public void CSSearchableIndexDelegate_GetSearchableItems (AssemblyInfo info)
		{
			string [] typeNames = [
				"CoreSpotlight.ICSSearchableIndexDelegate",
				"CoreSpotlight.CSSearchableIndexDelegate",
#if !XAMCORE_5_0
				"CoreSpotlight.CSSearchableIndexDelegate_Extensions",
#endif
				"CoreSpotlight.CSIndexExtensionRequestHandler",
			];
			string [] parameterTypes = ["System.String[]", "Foundation.NSFileProtectionType", "CoreSpotlight.CSSearchableIndexDelegateGetSearchableItemsHandler"];

			foreach (var typeName in typeNames) {
				var type = info.Assembly.MainModule.GetType (typeName);
				if (info.Platform == ApplePlatform.TVOS) {
					Assert.That (type, Is.Null, $"{typeName} is unavailable on tvOS.");
					continue;
				}

				Assert.That (type, Is.Not.Null, typeName);
				var offset = typeName.EndsWith ("_Extensions", StringComparison.Ordinal) ? 1 : 0;
				var method = type.Methods.Single (m => m.Name == "GetSearchableItems" && m.Parameters.Count == 3 + offset);
				Assert.That (method.IsPublic, Is.True, $"{typeName} visibility");
				Assert.That (method.ReturnType.FullName, Is.EqualTo ("System.Void"), $"{typeName} return type");
				Assert.That (method.Parameters.Skip (offset).Select (p => p.ParameterType.FullName), Is.EqualTo (parameterTypes), $"{typeName} parameter types");
				var olderOverload = type.Methods.Single (m => m.Name == "GetSearchableItems" && m.Parameters.Count == 2 + offset);
				Assert.That (olderOverload.IsPublic, Is.True, $"{typeName} older overload visibility");
				Assert.That (olderOverload.ReturnType.FullName, Is.EqualTo ("System.Void"), $"{typeName} older overload return type");
				Assert.That (olderOverload.Parameters.Skip (offset).Select (p => p.ParameterType.FullName), Is.EqualTo (new [] { parameterTypes [0], parameterTypes [2] }), $"{typeName} older overload parameter types");
				Assert.That (olderOverload.Parameters [1 + offset].CustomAttributes.Any (a => a.AttributeType.Is ("ObjCRuntime", "BlockProxyAttribute")), Is.True, $"{typeName} older overload block proxy");

				var bindAs = method.Parameters [1 + offset].CustomAttributes.Single (a => a.AttributeType.Is ("ObjCRuntime", "BindAsAttribute"));
				Assert.That (((TypeReference) bindAs.ConstructorArguments [0].Value).FullName, Is.EqualTo ("Foundation.NSFileProtectionType"), $"{typeName} BindAs type");
				Assert.That (((TypeReference) bindAs.Fields.Single (f => f.Name == "OriginalType").Argument.Value).FullName, Is.EqualTo ("Foundation.NSString"), $"{typeName} native type");
				Assert.That (method.Parameters [2 + offset].CustomAttributes.Any (a => a.AttributeType.Is ("ObjCRuntime", "BlockProxyAttribute")), Is.True, $"{typeName} block proxy");
			}

			if (info.Platform != ApplePlatform.TVOS) {
				var protocol = info.Assembly.MainModule.GetType ("CoreSpotlight.ICSSearchableIndexDelegate");
				var member = protocol.CustomAttributes.Single (a => a.AttributeType.Is ("Foundation", "ProtocolMemberAttribute") &&
					a.Properties.Any (p => p.Name == "Selector" && (string) p.Argument.Value == "searchableItemsForIdentifiers:protectionClass:searchableItemsHandler:"));
				Assert.That (member.Properties.Single (p => p.Name == "IsRequired").Argument.Value, Is.False, "Optional protocol method");
				var nativeTypes = (CustomAttributeArgument []) member.Properties.Single (p => p.Name == "ParameterType").Argument.Value;
				Assert.That (nativeTypes.Select (p => ((TypeReference) p.Value).FullName), Is.EqualTo (new [] { "System.String[]", "Foundation.NSString", "CoreSpotlight.CSSearchableIndexDelegateGetSearchableItemsHandler" }), "Native protocol parameter types");
				var blockProxies = (CustomAttributeArgument []) member.Properties.Single (p => p.Name == "ParameterBlockProxy").Argument.Value;
				Assert.That (blockProxies, Has.Length.EqualTo (3), "Block proxy count");
				Assert.That (blockProxies [0].Value, Is.Null, "Identifiers block proxy");
				Assert.That (blockProxies [1].Value, Is.Null, "Protection class block proxy");
				Assert.That (blockProxies [2].Value, Is.Not.Null, "Handler block proxy");
			}
		}

		static void AddFailure (ref List<string>? failures, string failure)
		{
			if (failures is null)
				failures = new List<string> ();

			failures.Add (failure);
			Console.WriteLine (failure);
		}

		// Capitalization rules:
		// * All types, methods, properties, fields, events must start with an upper-cased letter.
		// * All parameters must start with a lower-cased letter
		[Test]
		public void MustStartWithCapitalLetter ()
		{
			Configuration.IgnoreIfAnyIgnoredPlatforms ();

			var failures = new Dictionary<string, (string Message, string Location)> ();

			foreach (var info in Helper.NetPlatformImplementationAssemblyDefinitions) {
				var assembly = info.Assembly;
				foreach (var member in assembly.EnumeratePublicMembers ()) {
					// Presumably obsolete members have been obsoleted for a reason, so assume there's a correctly capitalized version.
					if (((ICustomAttributeProvider) member).IsObsolete ())
						continue;

					if (member is MethodDefinition method) {
						// Check parameter names
						foreach (var param in method.Parameters) {
							if (param.Index == 0 && method.IsExtensionMethod ())
								continue;
							if (!char.IsLower (param.Name [0])) {
								var msg = $"The parameter '{param.Name}' in the method '{method.FullName}' has incorrect capitalization: first letter is not lower case.";
								failures [msg] = new (msg, method.RenderLocation ());
							}
						}

						// skip constructors
						if (method.IsConstructor)
							continue;
						// skip property accessors
						if (method.IsPropertyAccessor ())
							continue;
						// skip event methods
						if (method.IsEventMethod ())
							continue;
						// skip operators
						if (method.IsOperator ())
							continue;
					} else if (member is FieldDefinition field) {
						if (field.Name == "value__" && !field.IsStatic && field.DeclaringType.IsEnum)
							continue;
					}

					if (!char.IsUpper (member.Name [0]) && !IsAcceptableCapitalization (member)) {
						var msg = $"The {member.GetType ().Name.Replace ("Definition", "").ToLower ()} '{member.FullName}' has incorrect capitalization: first letter is not upper case.";
						failures [msg] = new (msg, member.RenderLocation ());
					}
				}
			}

			Helper.AssertFailures (failures, knownFailuresMustStartWithCapitalizationLetter, nameof (knownFailuresMustStartWithCapitalizationLetter), "Incorrect capitalization", (v) => $"{v.Location}: {v.Message}");
		}

		// The difference between this and the known failures is that these aren't failures (that should be fixed), they're exceptions we've deemed acceptable (and shouldn't be fixed).
		bool IsAcceptableCapitalization (MemberReference mr)
		{
			if (mr is FieldDefinition field) {
				switch (field.DeclaringType.FullName) {
				case "Metal.MTLFeatureSet":
					if (field.Name.StartsWith ("iOS_", StringComparison.Ordinal))
						return true;
					if (field.Name.StartsWith ("macOS_", StringComparison.Ordinal))
						return true;
					if (field.Name.StartsWith ("tvOS_", StringComparison.Ordinal))
						return true;
					break;
				case "Metal.MTLGpuFamily":
					if (field.Name.StartsWith ("iOSMac", StringComparison.Ordinal))
						return true;
					break;
				}
			} else if (mr is PropertyDefinition property) {
				switch (property.DeclaringType.FullName) {
				case "AVFoundation.AVMetadata":
					if (property.Name.StartsWith ("iTunes", StringComparison.Ordinal))
						return true;
					break;
				}
			}
			return false;
		}

		[Test]
		public void InvalidStrings ()
		{
			Configuration.IgnoreIfAnyIgnoredPlatforms ();

			var invalidStrings = new [] {
				new { Find = "URL", Replacement = "Url" }
			};

			var failures = new Dictionary<string, (string Message, string Location)> ();

			foreach (var info in Helper.NetPlatformImplementationAssemblyDefinitions) {
				var assembly = info.Assembly;
				foreach (var member in assembly.EnumeratePublicMembers ()) {
					foreach (var term in invalidStrings) {
						if (member.Name.Contains (term.Find)) {
							var msg = $"The {member.GetType ().Name.Replace ("Definition", "").ToLower ()} '{member.FullName}' has an invalid term '{term.Find}'. Replace with: '{term.Replacement}'.";
							failures [msg] = new (msg, member.RenderLocation ());
						}
					}
				}
			}

			Helper.AssertFailures (failures, knownFailuresInvalidStrings, nameof (knownFailuresInvalidStrings), "In the file tests/cecil-tests/ApiTest.cs, read the guide carefully.", (v) => $"{v.Location}: {v.Message}");
		}

		[Test]
		public void BannedAttributes ()
		{
			Configuration.IgnoreIfAnyIgnoredPlatforms ();

			var bannedAttributeTypes = new [] {
				new { Namespace = "Foundation", Name = "PreserveAttribute" },
			};

			var failures = new Dictionary<string, (string Message, string Location, ICustomAttributeProvider Provider)> ();
			foreach (var info in Helper.NetPlatformImplementationAssemblyDefinitions) {
				foreach (var ap in info.Assembly.EnumerateAttributeProviders ()) {
					if (!ap.HasCustomAttributes)
						continue;

					foreach (var ca in ap.CustomAttributes) {
						foreach (var tp in bannedAttributeTypes) {
							if (!ca.AttributeType.Is (tp.Namespace, tp.Name))
								continue;

							var fullname = ap.AsFullName ();
							failures [fullname] = (Message: $"'{fullname}' has a [Preserve] attribute", Location: ap.RenderLocation (), Provider: ap);
							break;
						}
					}
				}
			}

			Helper.AssertFailures (failures, knownFailuresBannedAttributes, nameof (knownFailuresBannedAttributes), "APIs with [Preserve] - alternative solutions must be found!", (v) => $"{v.Location}: {v.Message}");
		}

		[Test]
		public void NoPublicStructFields ()
		{
			Configuration.IgnoreIfAnyIgnoredPlatforms ();

			var failures = new Dictionary<string, (string Message, string Location)> ();
			foreach (var info in Helper.NetPlatformImplementationAssemblyDefinitions) {
				foreach (var type in info.Assembly.EnumerateTypes (t => t.IsValueType && !t.IsEnum && t.IsPubliclyVisible ())) {
					if (!type.HasFields)
						continue;

					foreach (var field in type.Fields) {
						if (field.IsStatic)
							continue;
						if (field.IsPubliclyVisible ()) {
							var fullname = field.AsFullName ();
							failures [fullname] = (Message: $"The struct '{type.FullName}' has publicly accessible instance field '{field.Name}' ({fullname})", Location: type.RenderLocation ());
						}
					}
				}
			}

			Helper.AssertFailures (failures, knownFailuresNoPublicStructFields, nameof (knownFailuresNoPublicStructFields), "Public structs must not have publicly accessible instance fields (use private fields and public properties instead).", (v) => $"{v.Location}: {v.Message}");
		}
	}
}
