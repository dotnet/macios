// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using MonoTouch.Tuner;

namespace AssemblyPreparerTests;

public class InlineClassGetHandleStepTests : BaseClass {
	[TestCase ("link", true, false, false)]
	[TestCase ("copy", true, true, false)]
	[TestCase ("link", false, true, true)]
	public void NativeAOTBridgeRoots (string callerTrimMode, bool trimPlatform, bool expectWidgetKit, bool expectStoreKit)
	{
		var code = @"
		using ObjCRuntime;

		public class Lookup {
			public static NativeHandle GetHandle () => Class.GetHandle (""XamarinWidgetKitSwiftFunctions"");
		}
		";
		using var preparer = CreatePreparer (ApplePlatform.iOS, p => p.Registrar = RegistrarMode.Static,
			code, out _, testAssemblyTrimMode: callerTrimMode,
			extraConfig: "XamarinRuntime=NativeAOT\nInlineClassGetHandle=strict");
		var context = preparer.Configuration.DerivedLinkContext;
		new LoadAssembliesStep ().Process (context);
		var platformAssembly = context.GetAssemblies ().Single (v => v.Name.Name == "Microsoft.iOS");
		context.Annotations.SetAction (platformAssembly, trimPlatform ? Mono.Linker.AssemblyAction.Link : Mono.Linker.AssemblyAction.Copy);
		preparer.Configuration.Application.ClassesReferencedByInlinedClassGetHandle = [];

		new Xamarin.Linker.Steps.ListExportedSymbols ().Process (context);

		Assert.That (preparer.Configuration.Exceptions, Is.Empty, "Postprocessing exceptions");
		Assert.Multiple (() => {
			Assert.That (context.RequiredSymbols.Find (Symbol.ObjectiveCPrefix + "XamarinWidgetKitSwiftFunctions")?.ObjectiveCName,
				Is.EqualTo (expectWidgetKit ? "XamarinWidgetKitSwiftFunctions" : null), "WidgetKit bridge root");
			Assert.That (context.RequiredSymbols.Find (Symbol.ObjectiveCPrefix + "XamarinStoreKitSwiftFunctions")?.ObjectiveCName,
				Is.EqualTo (expectStoreKit ? "XamarinStoreKitSwiftFunctions" : null), "StoreKit bridge root");
		});
	}

	[TestCase (ApplePlatform.MacCatalyst)]
	[TestCase (ApplePlatform.iOS)]
	[TestCase (ApplePlatform.TVOS)]
	[TestCase (ApplePlatform.MacOSX)]
	public void StaticRegistrarIncludesSwiftStubMetadata (ApplePlatform platform)
	{
		var code = @"
		using Foundation;
		using ObjCRuntime;

		[Register (""SwiftStub"", true, IsStubClass = true)]
		public class SwiftStub : NSObject {
			public static NativeHandle Lookup () => Class.GetHandle (""SwiftStub"");
		}
		";

		var typeMapPath = Path.Combine (Xamarin.Cache.CreateTemporaryDirectory (), "type-map.txt");
		AssertPrepare (platform, RegistrarMode.Static, code, out var assembly,
			extraConfig: $"InlineClassGetHandle=strict\nTypeMapFilePath={typeMapPath}");
		using (assembly) {
			Assert.That (File.ReadAllText (typeMapPath), Does.Match (@"(?m)^Class=SwiftStub\|.*\|IsWrapper=True\|IsStubClass=True\r?$"), "Swift stub metadata for native code generation");
			var methods = assembly.MainModule.GetType ("ObjCRuntime.Class").Methods;
			Assert.That (methods.Select (v => v.PInvokeInfo?.EntryPoint), Does.Contain ("xamarin_Class_GetHandle_SwiftStub_Native"), "Inlined class lookup");
		}
	}
}
