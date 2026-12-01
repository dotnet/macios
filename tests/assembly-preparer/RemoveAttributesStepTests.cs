// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using MonoTouch.Tuner;

using Xamarin.Linker;
using Xamarin.Linker.Steps;

namespace AssemblyPreparerTests;

public class RemoveAttributesStepTests : BaseClass {
	const string Code = """
		using Foundation;

		[Register ("NativeDirectWrapper", true)]
		public class DirectWrapper : NSObject {}

		[Register ("NativeSkippedWrapper", SkipRegistration = true)]
		public class SkippedWrapper : NSObject {}

		[Register ("NativeStubWrapper", true, IsStubClass = true)]
		public class StubWrapper : NSObject {}

		[Register ("NativeWrapperAncestor", true)]
		public class WrapperAncestor : NSObject {}

		[Preserve]
		[Register ("NativeApplicationSubclass")]
		public class ApplicationSubclass : WrapperAncestor {}

		[Register ("NativeNonNSObject", true)]
		public class NonNSObject {}

		public class Container {
			[Register ("NativeNestedWrapper", true)]
			public class NestedWrapper : NSObject {}
		}
		""";

	[TestCase (RegistrarMode.TrimmableStatic, "link", false, true)]
	[TestCase (RegistrarMode.ManagedStatic, "link", false, false)]
	[TestCase (RegistrarMode.TrimmableStatic, "copy", false, false)]
	[TestCase (RegistrarMode.TrimmableStatic, "link", true, false)]
	[TestCase (RegistrarMode.TrimmableStatic, "link", false, false, "-trim-register-attributes")]
	[TestCase (RegistrarMode.ManagedStatic, "link", false, false, "+trim-register-attributes")]
	[TestCase (RegistrarMode.TrimmableStatic, "link", false, false, "-trim-register-attributes", XamarinRuntime.NativeAOT)]
	[TestCase (RegistrarMode.TrimmableStatic, "link", false, true, "+trim-register-attributes", XamarinRuntime.NativeAOT)]
	[TestCase (RegistrarMode.TrimmableStatic, "link", false, false, null, XamarinRuntime.NativeAOT, false)]
	[TestCase (RegistrarMode.TrimmableStatic, "link", false, false, "+trim-register-attributes", XamarinRuntime.CoreCLR, false)]
	[TestCase (RegistrarMode.TrimmableStatic, "link", false, true, "-trim-register-attributes", XamarinRuntime.CoreCLR, true)]
	[TestCase (RegistrarMode.TrimmableStatic, "link", true, false, null, XamarinRuntime.CoreCLR, true)]
	public void Preparation (RegistrarMode registrar, string trimMode, bool dynamicRegistrationSupported, bool expectedRemoval, string? optimization = null, XamarinRuntime runtime = XamarinRuntime.MonoVM, bool? trimRegisterAttributes = null)
	{
		var directory = Xamarin.Cache.CreateTemporaryDirectory ();
		var config = $"""
			AssemblyName=Microsoft.iOS.dll
			DynamicRegistrationSupported={dynamicRegistrationSupported}
			XamarinRuntime={runtime}
			{(optimization is null ? "" : $"Optimize={optimization}")}
			TrimRegisterAttributes={trimRegisterAttributes}
			TypeMapAssemblyName=_TypeMap
			TypeMapOutputDirectory={Path.Combine (directory, "typemaps")}
			UnmanagedCallersOnlyMapPath={Path.Combine (directory, "uco.txt")}
			""";
		using var preparer = CreatePreparer (ApplePlatform.iOS, false, p => {
			p.Registrar = registrar;
			p.TrimExportAttributes = false;
			p.Optimizations.RemoveDynamicRegistrar = !dynamicRegistrationSupported;
		}, Code, out var info, extraConfig: config, testAssemblyTrimMode: trimMode);

		AssertPrepare (preparer);
		Assert.That (((TestLogger) preparer.Configuration.Logger).Errors, Is.Empty, "Preparation errors");

		var directBinding = preparer.Configuration.DerivedLinkContext.IsDirectBindingValue;
		Assert.That (directBinding, Is.Not.Null, "Preparation-time type map");
		Assert.That (directBinding.Single (v => v.Key.Name == "DirectWrapper").Value, Is.True, "Direct wrapper");
		Assert.That (directBinding.Single (v => v.Key.Name == "SkippedWrapper").Value, Is.True, "Skipped wrapper");
		Assert.That (directBinding.Single (v => v.Key.Name == "WrapperAncestor").Value, Is.Null, "Wrapper ancestor");
		Assert.That (directBinding.Single (v => v.Key.Name == "ApplicationSubclass").Value, Is.False, "Application subclass");

		using var assembly = AssemblyDefinition.ReadAssembly (info.OutputPath);
		foreach (var name in new [] { "DirectWrapper", "SkippedWrapper", "StubWrapper", "Container/NestedWrapper" })
			AssertRegister (assembly.MainModule.GetType (name), !expectedRemoval);
		AssertRegister (assembly.MainModule.GetType ("WrapperAncestor"), true);
		AssertRegister (assembly.MainModule.GetType ("ApplicationSubclass"), true);
		Assert.That (assembly.MainModule.GetType ("ApplicationSubclass").CustomAttributes.Any (v => v.AttributeType.FullName == "Foundation.PreserveAttribute"), Is.True, "Preserve retained during preparation");
		AssertRegister (assembly.MainModule.GetType ("NonNSObject"), true);
	}

	[TestCase (XamarinRuntime.CoreCLR)]
	[TestCase (XamarinRuntime.NativeAOT)]
	public void PostprocessingRecoversRegistrationMetadata (XamarinRuntime runtime)
	{
		var directory = Xamarin.Cache.CreateTemporaryDirectory ();
		var config = $"""
			AssemblyName=Microsoft.iOS.dll
			DynamicRegistrationSupported=false
			Registrar=trimmable-static
			CacheDirectory={directory}
			XamarinRuntime={runtime}
			TypeMapAssemblyName=_TypeMap
			TypeMapOutputDirectory={Path.Combine (directory, "typemaps")}
			UnmanagedCallersOnlyMapPath={Path.Combine (directory, "uco.txt")}
			""";
		using var preparer = CreatePreparer (ApplePlatform.iOS, false, p => {
			p.Registrar = RegistrarMode.TrimmableStatic;
			p.TrimExportAttributes = false;
		}, Code, out _, extraConfig: config);
		AssertPrepare (preparer);

		var infos = preparer.Assemblies.Select (v => new AssemblyPreparerInfo (v.OutputPath, v.OutputPath, v.IsTrimmable, v.TrimMode))
			.Concat (preparer.AddedAssemblies.Select (v => new AssemblyPreparerInfo (v.Path, v.Path, true, "link")))
			.ToArray ();
		var configPath = Path.Combine (Path.GetFullPath (Path.Combine (preparer.IntermediateOutputPath, "..")), "config.txt");
		var logger = new TestLogger { Platform = ApplePlatform.iOS };
		using var postprocessor = new AssemblyPreparer (logger, infos, configPath) { Registrar = RegistrarMode.TrimmableStatic };
		var app = postprocessor.Configuration.Application;
		app.IsPostProcessingAssemblies = true;
		var resolver = new DefaultAssemblyResolver ();
		foreach (var path in preparer.Assemblies.Select (v => Path.GetDirectoryName (v.InputPath)).Distinct ()) {
			if (path is not null)
				resolver.AddSearchDirectory (path);
		}
		app.PreTrimAssemblyResolver = resolver;

		var context = postprocessor.Configuration.DerivedLinkContext;
		new LoadAssembliesStep ().Process (context);
		new CoreTypeMapStep ().Process (context);
		var directBinding = context.IsDirectBindingValue;
		Assert.That (directBinding, Is.Not.Null, "Postprocessing type map");
		Assert.That (directBinding.Single (v => v.Key.Name == "DirectWrapper").Value, Is.True, "Recovered wrapper state");
		Assert.That (directBinding.Single (v => v.Key.Name == "SkippedWrapper").Value, Is.True, "Recovered skip-registration state");

		new ManagedRegistrarStep ().Process (context);
		new RegistrarStep ().Process (context);
		Assert.That (logger.Errors, Is.Empty, "Postprocessing errors");
		Assert.That (postprocessor.Configuration.Exceptions, Is.Empty, "Postprocessing exceptions");

		var header = File.ReadAllText (Path.Combine (directory, "registrar.h"));
		var source = File.ReadAllText (Path.Combine (directory, "registrar.mm"));
		Assert.That (header, Does.Contain ("@interface NativeDirectWrapper : NSObject"), "Recovered native name and wrapper state");
		Assert.That (header, Does.Not.Contain ("NativeSkippedWrapper"), "Skipped wrapper is not registered");
		Assert.That (header, Does.Contain ("__attribute__((objc_class_stub))"), "Recovered stub declaration");
		Assert.That (source, Does.Contain ("[NativeStubWrapper class];"), "Recovered stub initialization");

		new RemoveAttributesStep ().Process (context);
		var applicationSubclass = context.GetAssemblies ().SelectMany (v => v.MainModule.Types).Single (v => v.Name == "ApplicationSubclass");
		AssertRegister (applicationSubclass, true);
		Assert.That (applicationSubclass.CustomAttributes.Any (v => v.AttributeType.FullName == "Foundation.PreserveAttribute"), Is.False, "Preserve removed during post-processing");
	}

	static void AssertRegister (TypeDefinition type, bool expected)
	{
		Assert.That (type.CustomAttributes.Any (v => v.AttributeType.FullName == "Foundation.RegisterAttribute"), Is.EqualTo (expected), type.FullName);
	}
}
