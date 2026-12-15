// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using MonoTouch.Tuner;

namespace AssemblyPreparerTests;

public class InlineClassGetHandleStepTests : BaseClass {
	[Test]
	public void NativeAOTKeepsSwiftBridgesWhenPlatformAssemblyIsUntrimmed ()
	{
		using var preparer = CreatePreparer (ApplePlatform.iOS, isCoreCLR: true, p => p.Registrar = RegistrarMode.Static,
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
}
