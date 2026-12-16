// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using MonoTouch.Tuner;

namespace AssemblyPreparerTests;

public class InlineClassGetHandleStepTests : BaseClass {
	[Test]
	public void NativeAOTKeepsSwiftBridgesWhenPlatformAssemblyIsUntrimmed ()
	{
		using var preparer = CreatePreparer (ApplePlatform.iOS, p => p.Registrar = RegistrarMode.Static,
			"", out _,
			extraConfig: "XamarinRuntime=NativeAOT\nInlineClassGetHandle=strict");
		var context = preparer.Configuration.DerivedLinkContext;
		new LoadAssembliesStep ().Process (context);
		var platformAssembly = context.GetAssemblies ().Single (v => v.Name.Name == "Microsoft.iOS");
		context.Annotations.SetAction (platformAssembly, Mono.Linker.AssemblyAction.Copy);
		preparer.Configuration.Application.ClassesReferencedByInlinedClassGetHandle = [];

		new Xamarin.Linker.Steps.ListExportedSymbols ().Process (context);

		Assert.That (preparer.Configuration.Exceptions, Is.Empty, "Postprocessing exceptions");
		Assert.Multiple (() => {
			Assert.That (context.RequiredSymbols.Find (Symbol.ObjectiveCPrefix + "XamarinWidgetKitSwiftFunctions")?.ObjectiveCName,
				Is.EqualTo ("XamarinWidgetKitSwiftFunctions"), "WidgetKit bridge root");
			Assert.That (context.RequiredSymbols.Find (Symbol.ObjectiveCPrefix + "XamarinStoreKitSwiftFunctions")?.ObjectiveCName,
				Is.EqualTo ("XamarinStoreKitSwiftFunctions"), "StoreKit bridge root");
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
