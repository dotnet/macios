using System.IO;
using System.Text;

using Xamarin.Tests;

namespace GeneratorTests {
	[TestFixture ()]
	[Parallelizable (ParallelScope.All)]
	public class ErrorTests {
		[Test]
		[NonParallelizable]
		public void ApiDefinitionSourceIsNotSupported ()
		{
			var output = new StringBuilder ();
			ThreadStaticTextWriter.ReplaceConsole (output);
			try {
				Assert.That (BindingTouch.Main (new [] { "api.cs" }), Is.EqualTo (1));
			} finally {
				ThreadStaticTextWriter.RestoreConsole ();
			}

			Assert.That (output.ToString (), Does.Contain ("API definition source files are no longer supported"));
		}

		[Test]
		[NonParallelizable]
		public void CompileCommandIsNotSupported ()
		{
			var output = new StringBuilder ();
			ThreadStaticTextWriter.ReplaceConsole (output);
			try {
				Assert.That (BindingTouch.Main (new [] { "--compile-command=csc" }), Is.EqualTo (1));
			} finally {
				ThreadStaticTextWriter.RestoreConsole ();
			}

			Assert.That (output.ToString (), Does.Contain ("Unknown option"));
		}

		[Test]
		[NonParallelizable]
		public void GeneratedSourceFileListIsRequired ()
		{
			var output = new StringBuilder ();
			ThreadStaticTextWriter.ReplaceConsole (output);
			try {
				Assert.That (BindingTouch.Main (new [] { "--compiled-api-definition-assembly=api.dll", "--tmpdir=generated" }), Is.EqualTo (1));
			} finally {
				ThreadStaticTextWriter.RestoreConsole ();
			}

			Assert.That (output.ToString (), Does.Contain ("no generated source file list provided"));
		}

		[Test]
		[NonParallelizable]
		public void PersistentGeneratedSourceDirectoryIsRequired ()
		{
			var output = new StringBuilder ();
			ThreadStaticTextWriter.ReplaceConsole (output);
			try {
				Assert.That (BindingTouch.Main (new [] { "--compiled-api-definition-assembly=api.dll", "--sourceonly=generated-sources.txt" }), Is.EqualTo (1));
			} finally {
				ThreadStaticTextWriter.RestoreConsole ();
			}

			Assert.That (output.ToString (), Does.Contain ("no persistent generated source output directory provided"));
		}

		[Test]
		public void BI0086 ()
		{
			var bgen = new BGenTool ();
			bgen.CreateTemporaryBinding ("");
			bgen.AssertExecuteError ("build");
			bgen.AssertError (86, "A target framework (--target-framework) must be specified.");
		}

		[TestCase (Profile.iOS, "warning")]
		[TestCase (Profile.iOS, "error")]
		[TestCase (Profile.iOS, "disabled")]
		[TestCase (Profile.macOSMobile, "warning")]
		[TestCase (Profile.macOSMobile, "error")]
		[TestCase (Profile.macOSMobile, "disabled")]
		public void BI1140 (Profile profile, string warningLevel)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool {
				Profile = profile,
				WarnAsError = warningLevel == "error" ? "1140" : null,
				NoWarn = warningLevel == "disabled" ? "1140" : null,
			};
			bgen.CreateTemporaryBinding (@"
using Foundation;
using ObjCRuntime;

namespace UnusedInterfaces {
	[Protocol]
	interface Parent {}

	interface Unused : Parent {
		[Export (""value"")]
		string Value { get; }
	}

	[System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage (""other-tool"", ""BI1140"")]
	[System.Runtime.Versioning.SupportedOSPlatform (""windows"")]
	[System.Runtime.Versioning.SupportedOSPlatform (""ios14.0"")]
	[System.Runtime.Versioning.UnsupportedOSPlatform (""ios"")]
	[System.Runtime.Versioning.SupportedOSPlatform (""macos12.0"")]
	[System.Runtime.Versioning.UnsupportedOSPlatform (""macos"")]
	[System.Runtime.Versioning.UnsupportedOSPlatform (""windows"")]
	interface Standalone {
		[Export (""value"")]
		string Value { get; }
	}

	[System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage (""bgen"", ""BI1129"")]
	interface IStandalone {
		[Export (""value"")]
		string Value { get; }
	}
}");
			const string message = "The interface 'UnusedInterfaces.{0}' is being ignored because it does not have a [BaseType], [Protocol], [Static], [Partial] or [StrongDictionary] attribute.";
			if (warningLevel == "error") {
				bgen.AssertExecuteError ("unused interfaces treated as errors");
				bgen.AssertError (1140, string.Format (message, "Unused"));
				// Warnings promoted to errors stop at the first ignored interface.
				bgen.AssertErrorCount (1);
			} else {
				bgen.AssertExecute ("unused interfaces");
				bgen.AssertErrorCount (0);
				if (warningLevel == "disabled") {
					bgen.AssertNoWarnings ();
				} else {
					bgen.AssertWarning (1140, string.Format (message, "Unused"));
					bgen.AssertWarning (1140, string.Format (message, "Standalone"));
					bgen.AssertWarning (1140, string.Format (message, "IStandalone"));
					bgen.AssertWarningCount (3);
				}
			}
		}

		[TestCase (Profile.iOS)]
		[TestCase (Profile.macOSMobile)]
		public void BI1140_RecognizedInterfaces (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool {
				Profile = profile,
				WarnAsError = "1140",
				NoWarn = "1103",
			};
			bgen.CreateTemporaryBinding (@"
using Foundation;
using ObjCRuntime;

interface IGlobalProtocol {
	void Method ();
}

[Protocol]
interface GlobalProtocol {}

namespace RecognizedInterfaces {
	interface Empty {}

	interface IEmpty {}

	interface EmptyGeneric<T> {}

	interface EmptyDerived : Empty {}

	[BaseType (typeof (NSObject))]
	interface BoundClass : NotificationContainer, SharedMembers<NSObject> {}

	interface SharedMembers<T> {
		[Export (""sharedValue"")]
		string SharedValue { get; }
	}

	interface IBoundProtocol {}

	[Protocol]
	interface BoundProtocol {}

	interface IBoundModel {}

	[Protocol, Model]
	[BaseType (typeof (NSObject))]
	interface BoundModel {}

	class Outer {
		public interface INestedProtocol {
			void Method ();
		}

		[Protocol]
		public interface NestedProtocol {}
	}

	interface NotificationArguments {
		[Export (""value"")]
		string Value { get; }
	}

	[NoiOS, NoMac]
	[System.Runtime.Versioning.UnsupportedOSPlatform (""windows"")]
	interface UnavailableArgumentsDefinition {
		string Value { get; }
	}

	[System.Runtime.Versioning.UnsupportedOSPlatform (""ios"")]
	[System.Runtime.Versioning.UnsupportedOSPlatform (""macos"")]
	[System.Runtime.Versioning.SupportedOSPlatform (""windows"")]
	[System.Runtime.Versioning.UnsupportedOSPlatform (""windows"")]
	interface UnavailableManagedInterface {
		string Value { get; }
	}

	interface NotificationContainer {
		[Notification (typeof (NotificationArguments))]
		[Field (""ChangedNotification"", LibraryName = ""__Internal"")]
		NSString ChangedNotification { get; }
	}

	[Static]
	interface Keys {}

	[Partial]
	interface PartialClass {}

	[StrongDictionary (""Keys"")]
	interface Dictionary {}

	class Helper {}

	enum Values { None }

	delegate void Callback ();
}");
			bgen.AssertExecute ("recognized interfaces and non-interface types");
			bgen.AssertNoWarnings ();
		}

		[TestCase (Profile.iOS, false)]
		[TestCase (Profile.iOS, true)]
		[TestCase (Profile.macOSMobile, false)]
		[TestCase (Profile.macOSMobile, true)]
		public void BI1140_CoreSourceInterface (Profile profile, bool disableWarning)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool {
				Profile = profile,
				WarnAsError = "1140",
				NoWarn = disableWarning ? "1140" : null,
			};
			bgen.CreateTemporaryBinding (@"
using Foundation;

namespace CoreSourceInterfaces {
	[BaseType (typeof (NSObject))]
	interface BoundClass {
		[Wrap (""(IManaged) this"")]
		IManaged AsManaged { get; }
	}
}");
			var coreSource = Path.Combine (Xamarin.Cache.CreateTemporaryDirectory (), "CoreSource.cs");
			var suppression = disableWarning ? "" : "[UnconditionalSuppressMessage (\"bgen\", \"BI1140\", Justification = \"Compiled into the binding as managed code.\")]";
			File.WriteAllText (coreSource, $@"
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Versioning;

namespace CoreSourceInterfaces {{
	public static class Helpers {{
		public sealed class MarkerAttribute : System.Attribute {{}}
	}}

	public class ManagedHelper {{
		[Helpers.Marker]
		public string Value {{ get; }} = """";
	}}

	{suppression}
	[SupportedOSPlatform (""windows"")]
	[UnsupportedOSPlatform (""ios"")]
	[UnsupportedOSPlatform (""macos"")]
	[UnsupportedOSPlatform (""windows"")]
	[UnsupportedOSPlatform (""watchos"")]
	public interface IManaged {{
		void Method ();
	}}
}}
");
			bgen.Sources.Add (coreSource);
			bgen.AssertExecute ("managed core-source interface");
			bgen.AssertNoWarnings ();
			bgen.AssertType ("CoreSourceInterfaces.IManaged");
		}

		[TestCase (Profile.iOS)]
		[TestCase (Profile.macOSMobile)]
		public void BI1140_ReferencedInterfaces (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool {
				Profile = profile,
				WarnAsError = "1140",
			};
			bgen.CreateTemporaryBinding (@"
using Foundation;
using ObjCRuntime;

namespace UnusedNotifications {
	interface BaseHelper {
		string Value { get; }
	}

	[System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage (""bgen"", ""BI1140"")]
	interface UnusedDerivedHelper : BaseHelper {}

	class ManagedHelper {
		[System.Runtime.Versioning.UnsupportedOSPlatform (""windows"")]
		public string Value { get; }
	}

	[System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage (""bgen"", ""BI1140"")]
	interface UnusedHelper {
		[System.Runtime.Versioning.UnsupportedOSPlatform (""windows"")]
		[Notification (typeof (UnusedArguments))]
		[Field (""UnusedNotification"", LibraryName = ""__Internal"")]
		NSString UnusedNotification { get; }
	}

	[BaseType (typeof (NSObject))]
	interface BoundClass {
		[Notification (typeof (NonFieldArguments))]
		[Export (""value"")]
		NSString Value { get; }

		[NoiOS, NoMac]
		[Notification (typeof (UnavailableArguments))]
		[Field (""UnavailableNotification"", LibraryName = ""__Internal"")]
		NSString UnavailableNotification { get; }
	}

	[NoiOS, NoMac]
	[BaseType (typeof (NSObject))]
	interface UnavailableClass {
		[Notification (typeof (UnavailableTypeArguments))]
		[Field (""UnavailableTypeNotification"", LibraryName = ""__Internal"")]
		NSString UnavailableTypeNotification { get; }
	}

	interface UnusedArguments {
		[Export (""value"")]
		string Value { get; }
	}
	interface NonFieldArguments {
		[Export (""value"")]
		string Value { get; }
	}
	interface UnavailableArguments {
		[Export (""value"")]
		string Value { get; }
	}
	interface UnavailableTypeArguments {
		[Export (""value"")]
		string Value { get; }
	}
}");
			bgen.AssertExecute ("base interfaces and notification arguments referenced by unused or unavailable definitions");
			bgen.AssertNoWarnings ();
		}

		[TestCase ("iOS (14, 0)", "NoiOS", "iOS")]
		[TestCase ("TV (14, 0)", "NoTV", "TvOS")]
		[TestCase ("Mac (14, 0)", "NoMac", "MacOSX")]
		[TestCase ("MacCatalyst (14, 0)", "NoMacCatalyst", "MacCatalyst")]
		[TestCase ("Watch (7, 0)", "NoWatch", "WatchOS")]
		[TestCase ("Introduced (PlatformName.iOS, 14, 0)", "Unavailable (PlatformName.iOS)", "iOS")]
		[TestCase ("Introduced (PlatformName.TvOS, 14, 0)", "Unavailable (PlatformName.TvOS)", "TvOS")]
		[TestCase ("Introduced (PlatformName.MacOSX, 14, 0)", "Unavailable (PlatformName.MacOSX)", "MacOSX")]
		[TestCase ("Introduced (PlatformName.MacCatalyst, 14, 0)", "Unavailable (PlatformName.MacCatalyst)", "MacCatalyst")]
		[TestCase ("Introduced (PlatformName.WatchOS, 7, 0)", "Unavailable (PlatformName.WatchOS)", "WatchOS")]
		[TestCase ("iOS (14, 0)", "Unavailable (PlatformName.iOS)", "iOS")]
		[TestCase ("Introduced (PlatformName.TvOS, 14, 0)", "NoTV", "TvOS")]
		[TestCase ("SupportedOSPlatform (\"ios14.0\")", "NoiOS", "iOS")]
		[TestCase ("iOS (14, 0)", "UnsupportedOSPlatform (\"ios\")", "iOS")]
		public void ConflictingAvailability (string introduced, string unavailable, string platform)
		{
			foreach (var attributes in new [] { $"[{introduced}] [{unavailable}]", $"[{unavailable}] [{introduced}]" })
				AssertConflictingAvailability (attributes, "ATTRIBUTES [Native] public enum Conflict : long { Value }", platform, "Conflict");
		}

		[TestCase ("ATTRIBUTES [BaseType (typeof (NSObject))] interface Conflict {}", "Conflict")]
		[TestCase ("[BaseType (typeof (NSObject))] interface Conflict { ATTRIBUTES [Export (\"method\")] void Method (); }", "Conflict.Method")]
		[TestCase ("[BaseType (typeof (NSObject))] interface Conflict { ATTRIBUTES [Export (\"value\")] int Value { get; set; } }", "Conflict.Value")]
		[TestCase ("[BaseType (typeof (NSObject))] interface Conflict { [Export (\"value\")] int Value { ATTRIBUTES get; set; } }", "Conflict.get_Value")]
		[TestCase ("[BaseType (typeof (NSObject))] interface Conflict { [Export (\"value\")] int Value { get; ATTRIBUTES set; } }", "Conflict.set_Value")]
		[TestCase ("[Native] public enum Conflict : long { ATTRIBUTES Value }", "Conflict.Value")]
		[TestCase ("[NoiOS] [BaseType (typeof (NSObject))] interface Conflict { ATTRIBUTES [Export (\"method\")] void Method (); }", "Conflict.Method")]
		[TestCase ("[NoiOS] [BaseType (typeof (NSObject))] interface Conflict { ATTRIBUTES [Export (\"value\")] int Value { get; set; } }", "Conflict.Value")]
		[TestCase ("[NoiOS] [BaseType (typeof (NSObject))] interface Conflict { [Export (\"value\")] int Value { ATTRIBUTES get; set; } }", "Conflict.get_Value")]
		[TestCase ("[BaseType (typeof (NSObject))] interface Conflict { [NoiOS] [Export (\"value\")] int Value { ATTRIBUTES get; set; } }", "Conflict.get_Value")]
		[TestCase ("[BaseType (typeof (NSObject))] interface Conflict { [NoiOS] [Export (\"value\")] int Value { get; ATTRIBUTES set; } }", "Conflict.set_Value")]
		[TestCase ("[NoiOS] [Native] public enum Conflict : long { ATTRIBUTES Value }", "Conflict.Value")]
		public void ConflictingAvailabilityOnMembers (string declaration, string member)
		{
			AssertConflictingAvailability ("[NoTV] [TV (14, 0)]", declaration, "TvOS", member);
		}

		static void AssertConflictingAvailability (string attributes, string declaration, string platform, string member)
		{
			Configuration.IgnoreIfIgnoredPlatform (Profile.iOS.AsPlatform ());
			var bgen = new BGenTool {
				Profile = Profile.iOS,
				ProcessEnums = true,
			};
			bgen.CreateTemporaryBinding ("using Foundation; using ObjCRuntime; using System.Runtime.Versioning;\nnamespace NS { " + declaration.Replace ("ATTRIBUTES", attributes) + " }");
			bgen.AssertExecuteError ("conflicting availability");
			bgen.AssertError (1135, $"The availability attributes on 'NS.{member}' are contradictory: it is both introduced and unavailable on '{platform}'. Remove one of the conflicting attributes.");
		}

		[TestCase ("[iOS (14, 0)] [NoTV]")]
		[TestCase ("[NoiOS] [TV (14, 0)]")]
		[TestCase ("[SupportedOSPlatform (\"ios13.0\")] [UnsupportedOSPlatform (\"ios14.0\")]")]
		[TestCase ("[UnsupportedOSPlatform (\"ios14.0\")] [SupportedOSPlatform (\"ios15.0\")]")]
		[TestCase ("[iOS (14, 0)] [Deprecated (PlatformName.iOS, 15, 0)] [Obsoleted (PlatformName.iOS, 16, 0)]")]
		public void NonConflictingAvailability (string attributes)
		{
			Configuration.IgnoreIfIgnoredPlatform (Profile.iOS.AsPlatform ());
			var bgen = new BGenTool {
				Profile = Profile.iOS,
				ProcessEnums = true,
			};
			bgen.CreateTemporaryBinding ($"using ObjCRuntime; using System.Runtime.Versioning;\nnamespace NS {{ {attributes} [Native] public enum Valid : long {{ Value }} }}");
			bgen.AssertExecute ("non-conflicting availability");
			bgen.AssertNoWarnings ();
		}

		[TestCase ("ios", "ios")]
		[TestCase ("ios14.0", "ios")]
		[TestCase ("tvos14.0", "tvos")]
		[TestCase ("macos14.0", "macos")]
		[TestCase ("maccatalyst14.0", "maccatalyst")]
		[TestCase ("watchos7.0", "watchos")]
		public void NonConflictingPlatformRanges (string supported, string unsupported)
		{
			Configuration.IgnoreIfIgnoredPlatform (Profile.iOS.AsPlatform ());
			foreach (var attributes in new [] {
				$"[SupportedOSPlatform (\"{supported}\")] [UnsupportedOSPlatform (\"{unsupported}\")]",
				$"[UnsupportedOSPlatform (\"{unsupported}\")] [SupportedOSPlatform (\"{supported}\")]",
			}) {
				var bgen = new BGenTool {
					Profile = Profile.iOS,
					ProcessEnums = true,
				};
				bgen.CreateTemporaryBinding ($"using Foundation; using ObjCRuntime; using System.Runtime.Versioning;\nnamespace NS {{ {attributes} [Native] public enum Valid : long {{ Value }} [BaseType (typeof (NSObject))] interface ValidMethods {{ {attributes} [Export (\"method\")] void Method (); }} }}");
				bgen.AssertExecute ("platform support range");
				bgen.AssertNoWarnings ();
				Assert.That (bgen.ApiAssembly.MainModule.GetType ("NS.Valid"), Is.Not.Null, "Range must not exclude the type");
				Assert.That (bgen.ApiAssembly.MainModule.GetType ("NS.ValidMethods").Methods, Has.Some.Property ("Name").EqualTo ("Method"), "Range must not exclude the method");
			}
		}

		[TestCase ("[TV (14, 0)]", "[NoTV]")]
		[TestCase ("[NoTV]", "[TV (14, 0)]")]
		public void NonConflictingInheritedAvailability (string typeAttributes, string memberAttributes)
		{
			Configuration.IgnoreIfIgnoredPlatform (Profile.iOS.AsPlatform ());
			var bgen = new BGenTool {
				Profile = Profile.iOS,
			};
			bgen.CreateTemporaryBinding ($"using Foundation; using ObjCRuntime;\nnamespace NS {{ {typeAttributes} [BaseType (typeof (NSObject))] interface Valid {{ {memberAttributes} [Export (\"method\")] void Method (); }} }}");
			bgen.AssertExecute ("inherited availability");
			bgen.AssertNoWarnings ();
		}

		[Test]
		[TestCase (Profile.iOS)]
		public void InvalidSelectorDoesNotExitProcess (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool {
				Profile = profile,
			};
			bgen.AddTestApiDefinition ("invalid-selector.cs");

			bgen.AssertExecuteError ("invalid selector");
			bgen.AssertError (1129, "The selector 'invalid(selector' on 'InvalidSelector.InvalidSelectorType.InvalidSelector' contains invalid characters.");
		}

		[Test]
		[TestCase ("INVALID_RETURN_TYPE")]
		[TestCase ("VOID_RETURN_TYPE")]
		[TestCase ("ABSTRACT_RETURN_TYPE")]
		[TestCase ("DICTIONARY_RETURN_TYPE")]
		[TestCase ("BINDAS_RETURN_TYPE")]
		public void AlwaysReturnNewInstanceInvalidReturn (string define)
		{
			Configuration.IgnoreIfIgnoredPlatform (Profile.iOS.AsPlatform ());
			var bgen = new BGenTool {
				Profile = Profile.iOS,
				Defines = new [] { define },
			};
			bgen.AddTestApiDefinition ("always-return-new-instance.cs");
			bgen.AssertExecuteError ("invalid fresh-wrapper return type");
			bgen.AssertError (1132, "The return value of 'NewInstances.Font.Invalid' uses [AlwaysReturnNewInstance], but is not a concrete NSObject binding type.");
		}

		[Test]
		[TestCase ("""[Export ("consume:")] void Consume (ReadOnlySpan<char> value);""", "Consume")]
		[TestCase ("""[Export ("value")] ReadOnlySpan<char> Value { set; }""", "set_Value")]
		public void ExportedReadOnlySpanParameter (string member, string memberName)
		{
			var profile = Profile.iOS;
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool {
				Profile = profile,
			};
			bgen.CreateTemporaryBinding ($$"""
				using System;
				using Foundation;

				namespace SpanTests {
					[BaseType (typeof (NSObject))]
					interface SpanConsumer {
						{{member}}
					}
				}
				""");

			bgen.AssertExecuteError ("exported span parameter");
			bgen.AssertError (1133, $"The member 'SpanTests.SpanConsumer.{memberName}' has a ReadOnlySpan<char> parameter and cannot be exported to Objective-C. Use [Bind] instead of [Export] for managed-only span overloads.");
		}

		[Test]
		[TestCase (Profile.iOS)]
		public void BI1036 (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool ();
			bgen.Profile = profile;
			bgen.Defines = BGenTool.GetDefaultDefines (profile);
			bgen.ApiDefinitions.Add (Path.Combine (Configuration.SourceRoot, "tests", "bgen", "tests", "bi1036.cs"));
			bgen.CreateTemporaryBinding ();
			bgen.AssertExecuteError ("build");
			bgen.AssertError (1036, "The last parameter in the method 'NS.Foo.Method' must be a delegate (it's 'System.String').");
		}

		[Test]
		[TestCase (Profile.macOSMobile)]
		public void BI1037 (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool ();
			bgen.Profile = profile;
			bgen.Defines = BGenTool.GetDefaultDefines (profile);
			bgen.CreateTemporaryBinding (File.ReadAllText (Path.Combine (Configuration.SourceRoot, "tests", "bgen", "tests", "protocol-duplicate-abstract-error.cs")));
			bgen.AssertExecuteError ("build");
			bgen.AssertError (1037, "The selector Identifier on type Derived is found multiple times with both read only and write only versions, with no read/write version.");
		}

		[Test]
		[TestCase (Profile.macOSMobile)]
		public void BI1038 (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool ();
			bgen.Profile = profile;
			bgen.Defines = BGenTool.GetDefaultDefines (profile);
			bgen.CreateTemporaryBinding (File.ReadAllText (Path.Combine (Configuration.SourceRoot, "tests", "bgen", "tests", "protocol-duplicate-method-diff-return.cs")));
			bgen.AssertExecuteError ("build");
			bgen.AssertError (1038, "The selector DoIt on type Derived is found multiple times with different return types.");
		}

		[Test]
		[TestCase (Profile.macOSMobile)]
		public void BI1039 (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool ();
			bgen.Profile = profile;
			bgen.Defines = BGenTool.GetDefaultDefines (profile);
			bgen.CreateTemporaryBinding (File.ReadAllText (Path.Combine (Configuration.SourceRoot, "tests", "bgen", "tests", "protocol-duplicate-method-diff-length.cs")));
			bgen.AssertExecuteError ("build");
			bgen.AssertError (1039, "The selector doit:itwith:more: on type Derived is found multiple times with different argument length 3 : 4.");
		}

		[Test]
		[TestCase (Profile.macOSMobile)]
		public void BI1040 (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool ();
			bgen.Profile = profile;
			bgen.Defines = BGenTool.GetDefaultDefines (profile);
			bgen.CreateTemporaryBinding (File.ReadAllText (Path.Combine (Configuration.SourceRoot, "tests", "bgen", "tests", "protocol-duplicate-method-diff-out.cs")));
			bgen.AssertExecuteError ("build");
			bgen.AssertError (1040, "The selector doit:withmore on type Derived is found multiple times with different argument out states on argument 1.");
		}

		[Test]
		[TestCase (Profile.macOSMobile)]
		public void BI1041 (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool ();
			bgen.Profile = profile;
			bgen.Defines = BGenTool.GetDefaultDefines (profile);
			bgen.CreateTemporaryBinding (File.ReadAllText (Path.Combine (Configuration.SourceRoot, "tests", "bgen", "tests", "protocol-duplicate-method-diff-type.cs")));
			bgen.AssertExecuteError ("build");
			bgen.AssertErrorPattern (1041, "The selector doit:with:more: on type Derived is found multiple times with different argument types on argument 2 - System.Int32 : .*Foundation.NSObject.");
		}

		[Test]
		[TestCase (Profile.iOS)]
		public void BI1042 (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool ();
			bgen.Profile = profile;
			bgen.AddTestApiDefinition ("bi1042.cs");
			bgen.CreateTemporaryBinding ();
			bgen.ProcessEnums = true;
			bgen.AssertExecuteError ("build");
			bgen.AssertError (1042, "Missing '[Field (LibraryName=value)]' for BindingTests.Tools.DoorOpener (e.g.\"__Internal\")");
		}

		[Test]
		[TestCase (Profile.iOS)]
		public void BI1046 (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool ();
			bgen.Profile = profile;
			bgen.AddTestApiDefinition ("bi1046.cs");
			bgen.CreateTemporaryBinding ();
			bgen.ProcessEnums = true;
			bgen.AssertExecuteError ("build");
			bgen.AssertError (1046, "The [Field] constant HMAccessoryCategoryTypeGarageDoorOpener cannot only be used once inside enum HMAccessoryCategoryType.");
		}

		[Test]
		[TestCase (Profile.iOS)]
		public void BI1048 (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool ();
			bgen.Profile = profile;
			bgen.CreateTemporaryBinding (File.ReadAllText (Path.Combine (Configuration.SourceRoot, "tests", "bgen", "tests", "bindas1048error.cs")));
			bgen.AssertExecuteError ("build");
			bgen.AssertError (1048, "Unsupported type String decorated with [BindAs]");
		}

		[Test]
		[TestCase (Profile.iOS)]
		public void BI1049 (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool ();
			bgen.Profile = profile;
			bgen.CreateTemporaryBinding (File.ReadAllText (Path.Combine (Configuration.SourceRoot, "tests", "bgen", "tests", "bindas1049error.cs")));
			bgen.AssertExecuteError ("build");
			bgen.AssertError (1049, "Could not unbox type String from NSNumber container used on member BindAs1049ErrorTests.MyFooClass.StringMethod decorated with [BindAs].");
		}

		[Test]
		[TestCase (Profile.iOS)]
		public void GH6863_property (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool ();
			bgen.Profile = profile;
			bgen.CreateTemporaryBinding (File.ReadAllText (Path.Combine (Configuration.SourceRoot, "tests", "bgen", "tests", "ghissue6863_property.cs")));
			bgen.AssertExecuteError ("build");
			bgen.AssertError (1071, "The BindAs type for the member \"GH6863_property.MyFooClass.StringProp\" must be an array when the member's type is an array.");
		}


		[Test]
		[TestCase (Profile.iOS)]
		public void GH6863_method (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool ();
			bgen.Profile = profile;
			bgen.CreateTemporaryBinding (File.ReadAllText (Path.Combine (Configuration.SourceRoot, "tests", "bgen", "tests", "ghissue6863_method.cs")));
			bgen.AssertExecuteError ("build");
			bgen.AssertError (1072, "The BindAs type for the parameter \"id_test\" in the method \"GH6863_method.MyFooClass.StringMethod\" must be an array when the parameter's type is an array.");
		}


		[Test]
		[TestCase (Profile.iOS)]
		public void BI1050_model (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool ();
			bgen.Profile = profile;
			bgen.CreateTemporaryBinding (File.ReadAllText (Path.Combine (Configuration.SourceRoot, "tests", "bgen", "tests", "bindas1050modelerror.cs")));
			bgen.AssertExecuteError ("build");
			bgen.AssertError (1050, "[BindAs] cannot be used on properties or return values inside Protocol or Model types. Type: MyFooClass");
		}

		[Test]
		[TestCase (Profile.iOS)]
		public void BI1050_protocol (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool ();
			bgen.Profile = profile;
			bgen.CreateTemporaryBinding (File.ReadAllText (Path.Combine (Configuration.SourceRoot, "tests", "bgen", "tests", "bindas1050protocolerror.cs")));
			bgen.AssertExecuteError ("build");
			bgen.AssertError (1050, "[BindAs] cannot be used on properties or return values inside Protocol or Model types. Type: MyFooClass");
		}

		[TestCase ("int", "NSNumber", "System.Int32", true)]
		[TestCase ("int?", "NSNumber", null, false)]
		[TestCase ("CGRect", "NSValue", "CoreGraphics.CGRect", true)]
		[TestCase ("CGRect?", "NSValue", null, false)]
		[TestCase ("CAScroll", "NSNumber", "CoreAnimation.CAScroll", true)]
		[TestCase ("CAScroll", "NSString", null, false)]
		[TestCase ("CAScroll?", "NSString", null, false)]
		[TestCase ("int []", "NSNumber []", null, false)]
		public void BI1136 (string bindAsType, string nativeType, string diagnosticType, bool expectWarning)
		{
			Configuration.IgnoreIfIgnoredPlatform (Profile.iOS.AsPlatform ());
			foreach (var memberKind in new [] { "Property", "ReadOnlyProperty", "Getter", "Setter", "PropertyAndGetter", "PropertyAndSetter", "Return", "Parameter" }) {
				var member = memberKind switch {
					"Property" => $"[NullAllowed, BindAs (typeof ({bindAsType})), Export (\"value\")] {nativeType} Value {{ get; set; }}",
					"ReadOnlyProperty" => $"[NullAllowed, BindAs (typeof ({bindAsType})), Export (\"value\")] {nativeType} Value {{ get; }}",
					"Getter" => $"[BindAs (typeof ({bindAsType})), Export (\"value\")] {nativeType} Value {{ [return: NullAllowed] get; set; }}",
					"Setter" => $"[BindAs (typeof ({bindAsType})), Export (\"value\")] {nativeType} Value {{ get; [param: NullAllowed] set; }}",
					"PropertyAndGetter" => $"[NullAllowed, BindAs (typeof ({bindAsType})), Export (\"value\")] {nativeType} Value {{ [return: NullAllowed] get; set; }}",
					"PropertyAndSetter" => $"[NullAllowed, BindAs (typeof ({bindAsType})), Export (\"value\")] {nativeType} Value {{ get; [param: NullAllowed] set; }}",
					"Return" => $"[return: NullAllowed, BindAs (typeof ({bindAsType}))] [Export (\"value\")] {nativeType} Value ();",
					"Parameter" => $"[Export (\"setValue:\")] void Value ([NullAllowed, BindAs (typeof ({bindAsType}))] {nativeType} value);",
					_ => throw new ArgumentException (nameof (memberKind)),
				};
				var bgen = new BGenTool { Profile = Profile.iOS };
				bgen.CreateTemporaryBinding ($@"
using Foundation;
using ObjCRuntime;
using CoreGraphics;
using CoreAnimation;

namespace BindAsNullability {{
	[BaseType (typeof (NSObject))]
	interface TestClass {{
		{member}
	}}
}}");
				bgen.AssertExecute (memberKind);
				if (expectWarning) {
					var target = "BindAsNullability.TestClass.Value";
					if (memberKind == "Parameter")
						target += " (parameter 'value')";
					bgen.AssertWarning (1136, $"The nullable binding '{target}' uses the non-nullable [BindAs] type '{diagnosticType}'. Use a nullable type in [BindAs] to preserve null values.");
					bgen.AssertWarningCount (1);
				} else {
					bgen.AssertNoWarnings ();
				}
			}
		}

		[TestCase ("NSNumber", "int", "System.Int32", false)]
		[TestCase ("NSNumber", "int", "System.Int32", true)]
		[TestCase ("NSValue", "CoreGraphics.CGRect", "CoreGraphics.CGRect", false)]
		[TestCase ("NSValue", "CoreGraphics.CGRect", "CoreGraphics.CGRect", true)]
		public void BI1136_NullableContext (string nativeType, string bindAsType, string diagnosticType, bool includeNonNullableMembers)
		{
			Configuration.IgnoreIfIgnoredPlatform (Profile.iOS.AsPlatform ());
			var bgen = new BGenTool { Profile = Profile.iOS };
			var nonNullableMembers = includeNonNullableMembers ? $@"
		[BindAs (typeof ({bindAsType})), Export (""requiredValue"")]
		{nativeType} RequiredValue {{ get; set; }}

		[return: BindAs (typeof ({bindAsType}))]
		[Export (""getRequiredValue"")]
		{nativeType} GetRequiredValue ();

		[Export (""setRequiredValue:"")]
		void SetRequiredValue ([BindAs (typeof ({bindAsType}))] {nativeType} value);
" : "";
			bgen.CreateTemporaryBinding ($@"
#nullable enable
using Foundation;
using ObjCRuntime;

namespace BindAsNullability {{
	[BaseType (typeof (NSObject))]
	interface TestClass {{
		[BindAs (typeof ({bindAsType})), Export (""value"")]
		{nativeType}? Value {{ get; set; }}

		[return: BindAs (typeof ({bindAsType}))]
		[Export (""getValue"")]
		{nativeType}? GetValue ();

		[Export (""setValue:"")]
		void SetValue ([BindAs (typeof ({bindAsType}))] {nativeType}? value);
		{nonNullableMembers}
	}}
}}");
			bgen.AssertExecute ("nullable context");
			foreach (var member in new [] { "Value", "GetValue", "SetValue (parameter 'value')" })
				bgen.AssertWarning (1136, $"The nullable binding 'BindAsNullability.TestClass.{member}' uses the non-nullable [BindAs] type '{diagnosticType}'. Use a nullable type in [BindAs] to preserve null values.");
			bgen.AssertWarningCount (3);
		}

		[TestCase (true)]
		[TestCase (false)]
		public void BI1136_WarningLevel (bool suppress)
		{
			Configuration.IgnoreIfIgnoredPlatform (Profile.iOS.AsPlatform ());
			if (!suppress && !Configuration.XcodeIsStable)
				Assert.Ignore ("This case requires global -nowarn, which the preview Xcode warning opt-in replaces.");
			var bgen = new BGenTool {
				Profile = Profile.iOS,
				NoWarn = suppress ? "1136" : "",
				WarnAsError = suppress ? "" : "1136",
			};
			if (!suppress)
				bgen.AddTestApiDefinition ("warnaserror.cs");
			bgen.CreateTemporaryBinding (@"
using Foundation;
using ObjCRuntime;

namespace BindAsNullability {
	[BaseType (typeof (NSObject))]
	interface TestClass {
		[NullAllowed, BindAs (typeof (int)), Export (""value"")]
		NSNumber Value { get; set; }
	}
}");
			if (suppress) {
				bgen.AssertExecute ("suppressed warning");
				bgen.AssertNoWarnings ();
			} else {
				bgen.AssertExecuteError ("warning as error");
				bgen.AssertError (1136, "The nullable binding 'BindAsNullability.TestClass.Value' uses the non-nullable [BindAs] type 'System.Int32'. Use a nullable type in [BindAs] to preserve null values.");
				bgen.AssertErrorCount (1);
				bgen.AssertNoWarnings ();
			}
		}

		[Test]
		[TestCase (Profile.iOS)]
		public void BI1059 (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool ();
			bgen.Profile = profile;
			bgen.CreateTemporaryBinding (File.ReadAllText (Path.Combine (Configuration.SourceRoot, "tests", "bgen", "tests", "bi1059.cs")));
			bgen.AssertExecuteError ("build");
			bgen.AssertError (1084, "Found 2 Foundation.PreserveAttribute attributes on the type BI1059. At most one was expected.");
		}

		[Test]
		[TestCase (Profile.iOS)]
		public void BI1060 (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool ();
			bgen.Profile = profile;
			bgen.CreateTemporaryBinding (File.ReadAllText (Path.Combine (Configuration.SourceRoot, "tests", "bgen", "tests", "bug42855.cs")));
			bgen.AssertExecute ("build");
			bgen.AssertWarning (1060, "The Bug42855Tests.MyFooClass protocol is decorated with [Model], but not [BaseType]. Please verify that [Model] is relevant for this protocol; if so, add [BaseType] as well, otherwise remove [Model].");
		}

		// https://github.com/dotnet/macios/issues/10015
		[Test]
		[TestCase (Profile.iOS)]
		public void Issue10015 (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool ();
			bgen.Profile = profile;
			bgen.CreateTemporaryBinding (File.ReadAllText (Path.Combine (Configuration.SourceRoot, "tests", "bgen", "tests", "issue10015.cs")));
			bgen.AssertExecute ("build");
		}

		[Test]
		[TestCase (Profile.iOS)]
		public void BI1077 (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool ();
			bgen.Profile = profile;
			bgen.CreateTemporaryBinding (File.ReadAllText (Path.Combine (Configuration.SourceRoot, "tests", "bgen", "tests", "bi1077.cs")));
			bgen.AssertExecuteError ("build");
			bgen.AssertError (1077, "Async method System.Void A(BI1077.ADelegate) with more than one result parameter in the callback by neither ResultTypeName or ResultType");
			bgen.AssertError (1077, "Async method System.Void B(BI1077.BDelegate) with more than one result parameter in the callback by neither ResultTypeName or ResultType");
			bgen.AssertErrorCount (2);
		}

		[Test]
		[TestCase (Profile.iOS)]
		public void BI1112_Bug37527_WrongProperty (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool ();
			bgen.Profile = profile;
			bgen.AddTestApiDefinition ("bug37527-wrong-property.cs");
			bgen.CreateTemporaryBinding ();
			bgen.AssertExecuteError ("build");
			bgen.AssertError (1112, "Property 'TestProperty' should be renamed to 'Delegate' for BaseType.Events and BaseType.Delegates to work.");
		}

		[Test]
		[TestCase (Profile.iOS)]
		public void BI1113_Bug37527_MissingProperty (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool ();
			bgen.Profile = profile;
			bgen.AddTestApiDefinition ("bug37527-missing-property.cs");
			bgen.CreateTemporaryBinding ();
			bgen.AssertExecuteError ("build");
			bgen.AssertError (1113, "BaseType.Delegates were set but no properties could be found. Do ensure that the WrapAttribute is used on the right properties.");
		}

		[Test]
		[TestCase (Profile.iOS)]
		public void BI1117 (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool ();
			bgen.Profile = profile;
			bgen.CreateTemporaryBinding (@"using System;
using Foundation;

namespace Bug52570Tests {

	[Category]
	[BaseType (typeof (FooObject))]
	interface FooObject_Extensions {

		[Static]
		[Export (""someMethod:"")]
		bool SomeMethod (NSRange range);
	}

	[BaseType (typeof (NSObject))]
	interface FooObject {
	
	}
}");
			bgen.AssertExecute ("build");
			bgen.AssertWarning (1117, "The member 'SomeMethod' is decorated with [Static] and its container class Bug52570Tests.FooObject_Extensions is decorated with [Category] this leads to hard to use code. Please inline SomeMethod into Bug52570Tests.FooObject class.");
		}

		[Test]
		[TestCase (Profile.iOS)]
		public void BI1117_classinternal (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool ();
			bgen.Profile = profile;
			bgen.CreateTemporaryBinding (File.ReadAllText (Path.Combine (Configuration.SourceRoot, "tests", "bgen", "tests", "bug52570classinternal.cs")));
			bgen.AssertExecute ("build");
			bgen.AssertNoWarnings ();
		}

		[Test]
		[TestCase (Profile.iOS)]
		public void BI1117_methodinternal (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool ();
			bgen.Profile = profile;
			bgen.CreateTemporaryBinding (File.ReadAllText (Path.Combine (Configuration.SourceRoot, "tests", "bgen", "tests", "bug52570methodinternal.cs")));
			bgen.AssertExecute ("build");
			bgen.AssertNoWarnings ();
		}

		[Test]
		[TestCase (Profile.iOS)]
		public void BindAsNoMultidimensionalArrays (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool ();
			bgen.Profile = profile;
			bgen.CreateTemporaryBinding (@"
using System;
using Foundation;
using AVFoundation;
using ObjCRuntime;

namespace Bug57795Tests {

	[BaseType (typeof (NSObject))]
	interface FooObject {

		[BindAs (typeof (AVMediaTypes [,]))]
		[Export (""strongAVMediaTypesPropertiesMulti:"")]
		NSString [,] StrongAVMediaTypesPropertiesMulti { get; set; }
	}
}");
			bgen.AssertExecuteError ("build");
			bgen.AssertError (1048, "Unsupported type AVMediaTypes[,] decorated with [BindAs]");
		}

		[Test]
		[TestCase (Profile.iOS)]
		public void BindAsNullableNSStringArrayError (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			// https://bugzilla.xamarin.com/show_bug.cgi?id=57797

			var bgen = new BGenTool {
				Profile = profile,
			};
			bgen.CreateTemporaryBinding (@"
using System;
using Foundation;
using ObjCRuntime;
using AVFoundation;
using CoreAnimation;

namespace Bug57797Tests {

	[BaseType (typeof (NSObject))]
	interface FooObject {

		[BindAs (typeof (AVMediaTypes? []))]
		[Export (""strongNullableAVMediaTypesProperties"")]
		NSString [] StrongNullableAVMediaTypesProperties { get; set; }
	}
}");
			bgen.AssertExecuteError ("build");
			bgen.AssertError (1048, "Unsupported type AVMediaTypes?[] decorated with [BindAs]");
		}

		[Test]
		[TestCase (Profile.iOS)]
		public void BindAsNullableNSValueArrayError (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			// https://bugzilla.xamarin.com/show_bug.cgi?id=57797

			var bgen = new BGenTool {
				Profile = profile,
			};
			bgen.CreateTemporaryBinding (@"
using System;
using Foundation;
using ObjCRuntime;
using AVFoundation;
using CoreAnimation;

namespace Bug57797Tests {

	[BaseType (typeof (NSObject))]
	interface FooObject {

		[BindAs (typeof (CATransform3D? []))]
		[Export (""PCATransform3DNullableArray"")]
		NSValue [] PCATransform3DNullableArrayValue { get; set; }
	}
}");
			bgen.AssertExecuteError ("build");
			bgen.AssertError (1048, "Unsupported type CATransform3D?[] decorated with [BindAs]");
		}

		[Test]
		[TestCase (Profile.iOS)]
		public void BindAsNullableNSNumberArrayError (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			// https://bugzilla.xamarin.com/show_bug.cgi?id=57797

			var bgen = new BGenTool {
				Profile = profile,
				ProcessEnums = true
			};
			bgen.CreateTemporaryBinding (@"
using System;
using Foundation;
using ObjCRuntime;
using AVFoundation;
using CoreAnimation;

namespace Bug57797Tests {

	[Native]
	enum Foo : long {
		One,
		Two
	}

	[BaseType (typeof (NSObject))]
	interface FooObject {

		[BindAs (typeof (Foo? []))]
		[Export (""strongNullableAVMediaTypesProperties"")]
		NSNumber[] StrongNullableFoo { get; set; }
	}
}");
			bgen.AssertExecuteError ("build");
			bgen.AssertError (1048, "Unsupported type Foo?[] decorated with [BindAs]");
		}

		[Test]
		[TestCase (Profile.iOS)]
		public void BindAsNoRefParam (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool ();
			bgen.Profile = profile;
			bgen.CreateTemporaryBinding (@"
using System;
using Foundation;
using CoreGraphics;
using ObjCRuntime;

namespace Bug57804TestsRef {

	[BaseType (typeof (NSObject))]
	interface FooObject {

		[Export (""setCGAffineTransformValueRefNonNullable:"")]
		void SetCGAffineTransformValueRefNonNullable ([BindAs (typeof (CGAffineTransform))] ref NSValue value);
	}
}");
			bgen.AssertExecuteError ("build");
			bgen.AssertError (1080, "Unsupported type 'ref/out NSValue' decorated with [BindAs]");
		}

		[Test]
		[TestCase (Profile.iOS)]
		public void BindAsNoOutParam (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool ();
			bgen.Profile = profile;
			bgen.CreateTemporaryBinding (@"
using System;
using Foundation;
using CoreGraphics;
using ObjCRuntime;

namespace Bug57804TestsRef {

	[BaseType (typeof (NSObject))]
	interface FooObject {

		[Export (""setCGAffineTransformValueOutNonNullable:"")]
		void SetCGAffineTransformValueOutNonNullable ([BindAs (typeof (CGAffineTransform))] out NSValue value);
	}
}");
			bgen.AssertExecuteError ("build");
			bgen.AssertError (1080, "Unsupported type 'ref/out NSValue' decorated with [BindAs]");
		}

		[Test]
		[TestCase (Profile.iOS)]
		public void Bug57094Test (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			// https://bugzilla.xamarin.com/show_bug.cgi?id=57094
			var bgen = new BGenTool ();
			bgen.Profile = profile;
			bgen.CreateTemporaryBinding (@"
using System;
using Foundation;
using ObjCRuntime;

namespace Bug57094 {

	[BaseType (typeof (NSObject))]
	interface FooObject {

		[Field (""SomeField"", ""__Internal"")]
		byte [] SomeField { get; }
	}
}");
			bgen.AssertExecuteError ("build");
			bgen.AssertError (1014, "Unsupported type for Fields: byte[] for 'Bug57094.FooObject SomeField'.");
		}

		[Test]
		[TestCase (Profile.iOS)]
		public void BI1128 (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool ();
			bgen.Profile = profile;
			bgen.CreateTemporaryBinding (@"
using Foundation;

namespace BI1128Tests {

	[Static]
	interface FieldConstants {
		[Field (""InvalidSymbolAddress"", ""__Internal"", SymbolAddress = true)]
		int InvalidSymbolAddress { get; }
	}
}");
			bgen.AssertExecuteError ("build");
			bgen.AssertError (1128, "The [Field] member 'BI1128Tests.FieldConstants.InvalidSymbolAddress' sets SymbolAddress, but its type is 'System.Int32'; only System.IntPtr is supported.");
		}

		[Test]
		[TestCase (Profile.iOS)]
		public void BI1062_NoAsyncMethodRefHandlerTest (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool ();
			bgen.Profile = profile;
			bgen.CreateTemporaryBinding (@"
using System;
using Foundation;

namespace BI1062Tests {

	delegate void MyHandler (ref bool staaph, NSError error);

	[BaseType (typeof (NSObject))]
	interface FooObject {

		[Async]
		[Export (""fooMethod:"")]
		void FooMethod (MyHandler handler);
	}
}");
			bgen.AssertExecuteError ("build");
			bgen.AssertError (1062, "The member 'FooObject.FooMethod' contains ref/out parameters and must not be decorated with [Async].");
		}

		[Test]
		[TestCase (Profile.iOS)]
		public void BI1062_NoAsyncMethodOutHandlerTest (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool ();
			bgen.Profile = profile;
			bgen.CreateTemporaryBinding (@"
using System;
using Foundation;

namespace BI1062Tests {

	delegate void MyHandler (out bool staaph, NSError error);

	[BaseType (typeof (NSObject))]
	interface FooObject {

		[Async]
		[Export (""fooMethod:"")]
		void FooMethod (MyHandler handler);
	}
}");
			bgen.AssertExecuteError ("build");
			bgen.AssertError (1062, "The member 'FooObject.FooMethod' contains ref/out parameters and must not be decorated with [Async].");
		}

		[Test]
		[TestCase (Profile.iOS)]
		public void BI1062_NoAsyncMethodOutParameterTest (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool ();
			bgen.Profile = profile;
			bgen.CreateTemporaryBinding (@"
using System;
using Foundation;

namespace BI1062Tests {

	delegate void MyHandler (bool staaph, NSError error);

	[BaseType (typeof (NSObject))]
	interface FooObject {

		[Async]
		[Export (""fooMethod:completion:"")]
		void FooMethod (out NSObject obj, MyHandler handler);
	}
}");
			bgen.AssertExecuteError ("build");
			bgen.AssertError (1062, "The member 'FooObject.FooMethod' contains ref/out parameters and must not be decorated with [Async].");
		}

		[Test]
		[TestCase (Profile.iOS)]
		public void BI1062_NoAsyncMethodRefParameterTest (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool ();
			bgen.Profile = profile;
			bgen.CreateTemporaryBinding (@"
using System;
using Foundation;

namespace BI1062Tests {

	delegate void MyHandler (bool staaph, NSError error);

	[BaseType (typeof (NSObject))]
	interface FooObject {

		[Async]
		[Export (""fooMethod:completion:"")]
		void FooMethod (ref NSObject obj, Action<bool, NSError> handler);
	}
}");
			bgen.AssertExecuteError ("build");
			bgen.AssertError (1062, "The member 'FooObject.FooMethod' contains ref/out parameters and must not be decorated with [Async].");
		}

		[Test]
		[TestCase (Profile.iOS)]
		public void BI1063_NoDoubleWrapTest (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool {
				Profile = profile,
				ProcessEnums = true
			};
			bgen.CreateTemporaryBinding (@"
using System;
using Foundation;

namespace BI1063Tests {

	enum PersonRelationship {
		[Field (null)]
		None,

		[Field (""INPersonRelationshipFather"", ""__Internal"")]
		Father,

		[Field (""INPersonRelationshipMother"", ""__Internal"")]
		Mother
	}

	[BaseType (typeof (NSObject))]
	interface Wrappers {

		// SmartEnum -- Normal Wrap getter Property

		[Export (""presenceType"")]
		NSString _PresenceType { get; }

		[Wrap (""PersonRelationshipExtensions.GetValue (_PresenceType)"")]
		PersonRelationship PresenceType {
			[Wrap (""PersonRelationshipExtensions.GetValue (_PresenceType)"")]
			get;
		}
	}
}");
			bgen.AssertExecuteError ("build");
			bgen.AssertError (1063, "The 'WrapAttribute' can only be used at the property or at getter/setter level at a given time. Property: 'BI1063Tests.Wrappers.PresenceType'");
		}

		[Test]
		[TestCase (Profile.iOS)]
		public void BI1064 (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool {
				Profile = profile,
				ProcessEnums = true
			};
			bgen.CreateTemporaryBinding (@"
using System;
using ObjCRuntime;
using Foundation;

namespace BI1064Errors
{
	[BaseType (typeof (NSObject))]
	interface C
	{
		[Export (""testINativeObjectArray:a:b:"")]
		void TestINativeObjectArray (int action, ref INativeObject[] refValues, out INativeObject[] outValues);

		[Export (""invalid1:a:"")]
		void TestInvalid1 (ref DateTime[] refInvalid, out DateTime[] outInvalid);

		[Export (""invalid2:a:"")]
		void TestInvalid2 (ref object[] refInvalid, out object[] outInvalid);

		[Export (""invalid3:a:"")]
		void TestInvalid3 (ref int[] refInvalid, out int[] outInvalid);

		[Export (""invalid4:a:"")]
		void TestInvalid4 (ref object refInvalid, out object outInvalid);

		[Export (""testINativeObject:a:b:"")]
		void TestINativeObject (int action, ref INativeObject refValue, out INativeObject outValue);

		[Export (""testSelectorArray:a:b:"")] // Can't put SEL into NSArray (SEL isn't an NSObject)
		void TestSelectorArray (int action, ref Selector[] refValues, out Selector[] outValues);
	}
}");
			bgen.AssertExecuteError ("build");
			bgen.AssertError (1064, "Unsupported ref/out parameter type 'ObjCRuntime.INativeObject' for the parameter 'refValue' in BI1064Errors.C.TestINativeObject.");
			bgen.AssertError (1064, "Unsupported ref/out parameter type 'ObjCRuntime.INativeObject' for the parameter 'outValue' in BI1064Errors.C.TestINativeObject.");
			bgen.AssertError (1064, "Unsupported ref/out parameter type 'ObjCRuntime.INativeObject[]' for the parameter 'refValues' in BI1064Errors.C.TestINativeObjectArray.");
			bgen.AssertError (1064, "Unsupported ref/out parameter type 'ObjCRuntime.INativeObject[]' for the parameter 'outValues' in BI1064Errors.C.TestINativeObjectArray.");
			bgen.AssertError (1064, "Unsupported ref/out parameter type 'System.DateTime[]' for the parameter 'refInvalid' in BI1064Errors.C.TestInvalid1.");
			bgen.AssertError (1064, "Unsupported ref/out parameter type 'System.DateTime[]' for the parameter 'outInvalid' in BI1064Errors.C.TestInvalid1.");
			bgen.AssertError (1064, "Unsupported ref/out parameter type 'System.Object[]' for the parameter 'refInvalid' in BI1064Errors.C.TestInvalid2.");
			bgen.AssertError (1064, "Unsupported ref/out parameter type 'System.Object[]' for the parameter 'refInvalid' in BI1064Errors.C.TestInvalid2.");
			bgen.AssertError (1064, "Unsupported ref/out parameter type 'System.Int32[]' for the parameter 'outInvalid' in BI1064Errors.C.TestInvalid3.");
			bgen.AssertError (1064, "Unsupported ref/out parameter type 'System.Int32[]' for the parameter 'outInvalid' in BI1064Errors.C.TestInvalid3.");
			bgen.AssertError (1064, "Unsupported ref/out parameter type 'System.Object' for the parameter 'refInvalid' in BI1064Errors.C.TestInvalid4.");
			bgen.AssertError (1064, "Unsupported ref/out parameter type 'System.Object' for the parameter 'refInvalid' in BI1064Errors.C.TestInvalid4.");
			bgen.AssertError (1064, "Unsupported ref/out parameter type 'ObjCRuntime.Selector[]' for the parameter 'refValues' in BI1064Errors.C.TestSelectorArray.");
			bgen.AssertError (1064, "Unsupported ref/out parameter type 'ObjCRuntime.Selector[]' for the parameter 'outValues' in BI1064Errors.C.TestSelectorArray.");
			bgen.AssertErrorCount (14);
		}

		[Test]
		[TestCase (Profile.iOS)]
		public void BI1065 (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool {
				Profile = profile,
				ProcessEnums = true
			};
			bgen.CreateTemporaryBinding (@"
using System;
using ObjCRuntime;
using Foundation;

namespace BI1065Errors
{
	[BaseType (typeof (NSObject))]
	interface C
	{
		// Can't put SEL into NSArray (SEL isn't an NSObject), so a Selector[] parameter/return value doesn't make sense
		[Export (""testSelectorArray:"")]
		void TestSelectorArray (Selector[] values);
	}
}");
			bgen.AssertExecuteError ("build");
			bgen.AssertError (1065, "Unsupported parameter type 'ObjCRuntime.Selector[]' for the parameter 'values' in BI1065Errors.C.TestSelectorArray.");
			bgen.AssertErrorCount (1);
		}

		[Test]
		[TestCase (Profile.iOS)]
		public void BI1066 (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool {
				Profile = profile,
				ProcessEnums = true
			};
			bgen.CreateTemporaryBinding (@"
using System;
using ObjCRuntime;
using Foundation;

namespace BI1066Errors
{
	[BaseType (typeof (NSObject))]
	interface C
	{
		// Can't put SEL into NSArray (SEL isn't an NSObject), so a Selector[] parameter/return value doesn't make sense
		[Export (""testSelectorArrayReturnValue"")]
		Selector[] TestSelectorArrayReturnValue ();
	}
}");
			bgen.AssertExecuteError ("build");
			bgen.AssertError (1066, "Unsupported return type 'ObjCRuntime.Selector[]' in BI1066Errors.C.TestSelectorArrayReturnValue.");
			bgen.AssertErrorCount (2); // We show the same error twice.
		}

		[Test]
		[TestCase (Profile.iOS)]
		public void BI1067_1070 (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			BGenTool bgen = new BGenTool {
				Profile = profile,
			};
			bgen.CreateTemporaryBinding (File.ReadAllText (Path.Combine (Configuration.SourceRoot, "tests", "bgen", "tests", "diamond-protocol-errors.cs")));
			bgen.AssertExecuteError ("build");
			bgen.AssertError (1067, "The type 'DiamondProtocol.A.C' is trying to inline the property 'P1' from the protocols 'DiamondProtocol.A.P1' and 'DiamondProtocol.A.P2', but the inlined properties don't share the same accessors ('DiamondProtocol.A.P1 P1' is read-only, while '$DiamondProtocol.A.P2 P1' is write-only).");
			bgen.AssertWarning (1068, "The type 'DiamondProtocol.D.C' is trying to inline the property 'P1' from the protocols 'DiamondProtocol.D.P1' and 'DiamondProtocol.D.P2', and the inlined properties use different selectors (P1.P1 uses 'pA', and P2.P1 uses 'pB'.");
			bgen.AssertError (1069, "The type 'DiamondProtocol.Y.C' is trying to inline the methods binding the selector 'm1:' from the protocols 'DiamondProtocol.Y.P1' and 'DiamondProtocol.Y.P2', using methods with different signatures ('System.Void M1(System.Int32)' vs 'System.Int32 M1(System.Boolean)').");
			bgen.AssertError (1070, "The type 'DiamondProtocol.C.C' is trying to inline the property 'P1' from the protocols 'DiamondProtocol.C.P1' and 'DiamondProtocol.C.P2', but the inlined properties are of different types ('DiamondProtocol.C.P1 P1' is int, while 'DiamondProtocol.C.P2 P1' is int).");
			bgen.AssertErrorCount (3);
			bgen.AssertWarningCount (1);
		}

		[Test]
		[TestCase (Profile.iOS)]
		[TestCase (Profile.macOSMobile)]
		public void WarnAsError (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			const string message = "The member 'SomeMethod' is decorated with [Static] and its container class warnaserrorTests.FooObject_Extensions is decorated with [Category] this leads to hard to use code. Please inline SomeMethod into warnaserrorTests.FooObject class.";
			{
				// Enabled
				var bgen = new BGenTool ();
				bgen.Profile = profile;
				bgen.Defines = BGenTool.GetDefaultDefines (profile);
				bgen.WarnAsError = string.Empty;
				bgen.CreateTemporaryBinding (File.ReadAllText (Path.Combine (Configuration.SourceRoot, "tests", "bgen", "tests", "warnaserror.cs")));
				bgen.AssertExecuteError ("build");
				bgen.AssertError (1117, message);
			}

			{
				// Disabled
				var bgen = new BGenTool ();
				bgen.Profile = profile;
				bgen.Defines = BGenTool.GetDefaultDefines (profile);
				bgen.CreateTemporaryBinding (File.ReadAllText (Path.Combine (Configuration.SourceRoot, "tests", "bgen", "tests", "warnaserror.cs")));
				bgen.AssertExecute ("build");
				bgen.AssertWarning (1117, message);
			}

			{
				// Only 1116
				var bgen = new BGenTool ();
				bgen.Profile = profile;
				bgen.Defines = BGenTool.GetDefaultDefines (profile);
				bgen.WarnAsError = "1116";
				bgen.CreateTemporaryBinding (File.ReadAllText (Path.Combine (Configuration.SourceRoot, "tests", "bgen", "tests", "warnaserror.cs")));
				bgen.AssertExecute ("build");
				bgen.AssertWarning (1117, message);
			}

			{
				// Only 1117
				var bgen = new BGenTool ();
				bgen.Profile = profile;
				bgen.Defines = BGenTool.GetDefaultDefines (profile);
				bgen.WarnAsError = "1117";
				bgen.CreateTemporaryBinding (File.ReadAllText (Path.Combine (Configuration.SourceRoot, "tests", "bgen", "tests", "warnaserror.cs")));
				bgen.AssertExecuteError ("build");
				bgen.AssertError (1117, message);
			}
		}

		[Test]
		[TestCase (Profile.iOS)]
		[TestCase (Profile.macOSMobile)]
		public void NoWarn (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			if (!Configuration.XcodeIsStable)
				Assert.Ignore ("This test doesn't work when using a preview Xcode, because we have to pass -nowarn to enable preview builds, which interferes with the test.");

			const string message = "The member 'SomeMethod' is decorated with [Static] and its container class nowarnTests.FooObject_Extensions is decorated with [Category] this leads to hard to use code. Please inline SomeMethod into nowarnTests.FooObject class.";
			{
				// Enabled
				var bgen = new BGenTool ();
				bgen.Profile = profile;
				bgen.Defines = BGenTool.GetDefaultDefines (profile);
				bgen.NoWarn = string.Empty;
				bgen.CreateTemporaryBinding (File.ReadAllText (Path.Combine (Configuration.SourceRoot, "tests", "bgen", "tests", "nowarn.cs")));
				bgen.AssertExecute ("build");
				bgen.AssertNoWarnings ();
			}

			{
				// Disabled
				var bgen = new BGenTool ();
				bgen.Profile = profile;
				bgen.Defines = BGenTool.GetDefaultDefines (profile);
				bgen.CreateTemporaryBinding (File.ReadAllText (Path.Combine (Configuration.SourceRoot, "tests", "bgen", "tests", "nowarn.cs")));
				bgen.AssertExecute ("build");
				bgen.AssertWarning (1117, message);
			}

			{
				// Only 1116
				var bgen = new BGenTool ();
				bgen.Profile = profile;
				bgen.Defines = BGenTool.GetDefaultDefines (profile);
				bgen.NoWarn = "1116";
				bgen.CreateTemporaryBinding (File.ReadAllText (Path.Combine (Configuration.SourceRoot, "tests", "bgen", "tests", "nowarn.cs")));
				bgen.AssertExecute ("build");
				bgen.AssertWarning (1117, message);
			}

			{
				// Only 1117
				var bgen = new BGenTool ();
				bgen.Profile = profile;
				bgen.Defines = BGenTool.GetDefaultDefines (profile);
				bgen.NoWarn = "1117";
				bgen.CreateTemporaryBinding (File.ReadAllText (Path.Combine (Configuration.SourceRoot, "tests", "bgen", "tests", "nowarn.cs")));
				bgen.AssertExecute ("build");
				bgen.AssertNoWarnings ();
			}
		}

		[Test]
		[TestCase (Profile.iOS)]
		[TestCase (Profile.macOSMobile)]
		public void MissingExportOnProperty (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool ();
			bgen.Profile = profile;
			bgen.Defines = BGenTool.GetDefaultDefines (profile);
			bgen.CreateTemporaryBinding (File.ReadAllText (Path.Combine (Configuration.SourceRoot, "tests", "bgen", "tests", "missing-export-property.cs")));
			bgen.AssertExecuteError ("build");
			bgen.AssertError (1018, "No [Export] attribute on property Test.NSTextInputClient.SelectedRange");
		}

		[Test]
		[TestCase (Profile.iOS)]
		public void ErrorDomain_NoLibraryName (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool ();
			bgen.Profile = profile;
			bgen.ProcessEnums = true;
			bgen.Defines = BGenTool.GetDefaultDefines (profile);
			bgen.CreateTemporaryBinding (File.ReadAllText (Path.Combine (Configuration.SourceRoot, "tests", "bgen", "tests", "errordomain-nolibraryname.cs")));
			bgen.AssertExecuteError ("build");
			bgen.AssertError (1087, "Missing value for the 'LibraryName' property for the '[ErrorDomain]' attribute for ErrorDomainNS.EWithDomain (e.g. '[ErrorDomain (\"MyDomain\", LibraryName = \"__Internal\")]')");
		}

		[Test]
		[TestCase (Profile.MacCatalyst)]
		public void StrongDictionaryErrors (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());

			var bgen = new BGenTool ();
			bgen.Profile = profile;
			bgen.ProcessEnums = true;
			bgen.Defines = BGenTool.GetDefaultDefines (profile);
			bgen.CreateTemporaryBinding (File.ReadAllText (Path.Combine (Configuration.SourceRoot, "tests", "bgen", "tests", "strongdictionary-errors.cs")));
			bgen.AssertExecuteError ("build");

			var errorMessages = new string []
			{
				"The strong enum 'NSIntegerFieldType' is not a valid strong dictionary field for the property 'BackingField.StrongDictionary.NSIntegerValue', because its backing type is 'System.IntPtr'. Only enums with backing type 'NSString', 'NSNumber' or 'System.Int32' are supported in strong dictionaries.",
				"The strong enum 'NSUIntegerFieldType' is not a valid strong dictionary field for the property 'BackingField.StrongDictionary.NSUIntegerValue', because its backing type is 'System.UIntPtr'. Only enums with backing type 'NSString', 'NSNumber' or 'System.Int32' are supported in strong dictionaries.",
				"The strong enum 'Int64FieldType' is not a valid strong dictionary field for the property 'BackingField.StrongDictionary.Int64Value', because its backing type is 'System.Int64'. Only enums with backing type 'NSString', 'NSNumber' or 'System.Int32' are supported in strong dictionaries.",
				"The strong enum 'UInt32FieldType' is not a valid strong dictionary field for the property 'BackingField.StrongDictionary.UInt32Value', because its backing type is 'System.UInt32'. Only enums with backing type 'NSString', 'NSNumber' or 'System.Int32' are supported in strong dictionaries.",
				"The strong enum 'UInt64FieldType' is not a valid strong dictionary field for the property 'BackingField.StrongDictionary.UInt64Value', because its backing type is 'System.UInt64'. Only enums with backing type 'NSString', 'NSNumber' or 'System.Int32' are supported in strong dictionaries.",

				"The strong enum 'NSIntegerFieldType[]' is not a valid strong dictionary field for the property 'BackingField.StrongDictionary.ArrayOfNSIntegerValue', because its backing type is 'System.IntPtr'. Only enums with backing type 'NSString', 'NSNumber' or 'System.Int32' are supported in strong dictionaries.",
				"The strong enum 'NSUIntegerFieldType[]' is not a valid strong dictionary field for the property 'BackingField.StrongDictionary.ArrayOfNSUIntegerValue', because its backing type is 'System.UIntPtr'. Only enums with backing type 'NSString', 'NSNumber' or 'System.Int32' are supported in strong dictionaries.",
				"The strong enum 'Int64FieldType[]' is not a valid strong dictionary field for the property 'BackingField.StrongDictionary.ArrayOfInt64Value', because its backing type is 'System.Int64'. Only enums with backing type 'NSString', 'NSNumber' or 'System.Int32' are supported in strong dictionaries.",
				"The strong enum 'UInt32FieldType[]' is not a valid strong dictionary field for the property 'BackingField.StrongDictionary.ArrayOfUInt32Value', because its backing type is 'System.UInt32'. Only enums with backing type 'NSString', 'NSNumber' or 'System.Int32' are supported in strong dictionaries.",
				"The strong enum 'UInt64FieldType[]' is not a valid strong dictionary field for the property 'BackingField.StrongDictionary.ArrayOfUInt64Value', because its backing type is 'System.UInt64'. Only enums with backing type 'NSString', 'NSNumber' or 'System.Int32' are supported in strong dictionaries.",
			};

			foreach (var msg in errorMessages)
				bgen.AssertError (1121, msg);

			bgen.AssertErrorCount (errorMessages.Length);
		}

		[Test]
		[TestCase (Profile.iOS)]
		public void BI1126 (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool ();
			bgen.Profile = profile;
			bgen.Defines = BGenTool.GetDefaultDefines (profile);
			bgen.CreateTemporaryBinding (File.ReadAllText (Path.Combine (Configuration.SourceRoot, "tests", "bgen", "tests", "factory-method-noninit.cs")));
			bgen.AssertExecuteError ("build");
			bgen.AssertError (1126, "The [FactoryMethod] attribute on 'FactoryMethodNonInitTest.BadWidget.CreateWithFoo' can only be used with an Objective-C 'init' selector (the selector must be 'init' or start with 'init' followed by an uppercase letter), but the selector is 'createWithFoo:'.");
		}

		[Test]
		[TestCase (Profile.iOS)]
		public void BI1127 (Profile profile)
		{
			Configuration.IgnoreIfIgnoredPlatform (profile.AsPlatform ());
			var bgen = new BGenTool ();
			bgen.Profile = profile;
			bgen.Defines = BGenTool.GetDefaultDefines (profile);
			bgen.CreateTemporaryBinding (File.ReadAllText (Path.Combine (Configuration.SourceRoot, "tests", "bgen", "tests", "factory-method-named-error.cs")));
			bgen.AssertExecuteError ("build");
			bgen.AssertError (1127, "The [FactoryMethod] attribute on 'FactoryMethodNamedError.BadWidget.CreateWithFoo' can't specify a method name when applied to a method that isn't a constructor. Remove the method name from the [FactoryMethod] attribute; the name of the binding method is used instead.");
		}
	}
}
