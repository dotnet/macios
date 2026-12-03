// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.Xml.Linq;

using MonoTouch.Tuner;

namespace AssemblyPreparerTests;

public class GenerateNativeAOTResourceSubstitutionsStepTests : BaseClass {
	static void AddLinkWith (AssemblyDefinition assembly, string libraryName, string attributeNamespace = "ObjCRuntime")
	{
		var module = assembly.MainModule;
		var type = new TypeReference (attributeNamespace, "LinkWithAttribute", module, module.TypeSystem.CoreLibrary);
		var constructor = new MethodReference (".ctor", module.TypeSystem.Void, type) { HasThis = true };
		constructor.Parameters.Add (new ParameterDefinition (module.TypeSystem.String));
		var attribute = new CustomAttribute (constructor);
		attribute.ConstructorArguments.Add (new CustomAttributeArgument (module.TypeSystem.String, libraryName));
		assembly.CustomAttributes.Add (attribute);
	}

	[TestCase (ApplePlatform.iOS, "link")]
	[TestCase (ApplePlatform.iOS, "copy")]
	[TestCase (ApplePlatform.MacOSX, "link")]
	public void OnlyNativeLibraryResourcesAreExcluded (ApplePlatform platform, string trimMode)
	{
		using var preparer = CreatePreparer (platform, null, "class MyClass {}", out var testInfo, extraConfig: "XamarinRuntime=NativeAOT", testAssemblyTrimMode: trimMode);
		var context = preparer.Configuration.DerivedLinkContext;
		new LoadAssembliesStep ().Process (context);
		var assembly = context.GetAssemblies ().Single (v => v.Name.Name == "Test");
		var nativeResources = new [] { "libNative & Helpers.a", "Native.framework", "MixedCase.A" };
		var managedResources = new [] { "Strings.resources", "Unrelated.a" };
		foreach (var name in nativeResources.Concat (managedResources))
			assembly.MainModule.Resources.Add (new EmbeddedResource (name, ManifestResourceAttributes.Public, new byte [] { 1, 2, 3 }));
		foreach (var name in nativeResources)
			AddLinkWith (assembly, name.ToLowerInvariant ());
		AddLinkWith (assembly, nativeResources [0]);
		AddLinkWith (assembly, "Missing.a");
		AddLinkWith (assembly, "Unrelated.a", "Unrelated");
		var originalBytes = File.ReadAllBytes (testInfo.InputPath);

		var unpackedResources = new HashSet<(string AssemblyName, string ResourceName)> ();
		new GenerateNativeAOTResourceSubstitutionsStep (unpackedResources).Process (context);
		Assert.That (preparer.Configuration.Exceptions, Is.Empty, "Step exceptions");
		var substitutionsPath = Path.Combine (preparer.IntermediateOutputPath, "nativeaot-resource-substitutions.xml");
		var document = XDocument.Load (substitutionsPath);
		var assemblyElement = document.Descendants ("assembly").Single ();
		Assert.That ((string?) assemblyElement.Attribute ("fullname"), Is.EqualTo ("Test"), "Assembly name");
		Assert.That (assemblyElement.Elements ("resource").Select (v => (string?) v.Attribute ("name")), Is.EquivalentTo (nativeResources), "Excluded resources");
		Assert.That (assemblyElement.Elements ("resource").Select (v => (string?) v.Attribute ("action")), Is.All.EqualTo ("remove"), "Resource actions");
		Assert.That (assembly.MainModule.Resources.Select (v => v.Name), Is.EquivalentTo (nativeResources.Concat (managedResources)), "Resources must remain available for extraction");
		Assert.That (File.ReadAllBytes (testInfo.InputPath), Is.EqualTo (originalBytes), "Input assembly must remain unchanged");
		Assert.That (preparer.Configuration.ModifiedAssemblies, Is.Empty, "The step must not rewrite assemblies");

		assembly.MainModule.Resources.Clear ();
		new GenerateNativeAOTResourceSubstitutionsStep (unpackedResources).Process (context);
		Assert.That (XDocument.Load (substitutionsPath).Descendants ("assembly"), Is.Empty, "Removed resources must not leave stale exclusions");
	}

	[TestCase (ApplePlatform.iOS, false, "link")]
	[TestCase (ApplePlatform.TVOS, false, "copy")]
	[TestCase (ApplePlatform.MacCatalyst, false, "link")]
	[TestCase (ApplePlatform.MacOSX, false, "copy")]
	[TestCase (ApplePlatform.iOS, true, "link")]
	[TestCase (ApplePlatform.TVOS, true, "copy")]
	[TestCase (ApplePlatform.MacOSX, true, "link")]
	public void BundleResources (ApplePlatform platform, bool simulator, string trimMode)
	{
		using var preparer = CreatePreparer (platform, null, "class MyClass {}", out _, extraConfig: $"XamarinRuntime=NativeAOT\nIsSimulatorBuild={simulator}\nAssemblyName=Microsoft.{platform.AsString ()}.dll", testAssemblyTrimMode: trimMode);
		var context = preparer.Configuration.DerivedLinkContext;
		new LoadAssembliesStep ().Process (context);
		var assembly = context.GetAssemblies ().Single (v => v.Name.Name == "Test");
		var prefix = platform == ApplePlatform.MacOSX ? "__xammac_" : "__monotouch_";
		var otherPrefix = platform == ApplePlatform.MacOSX ? "__monotouch_" : "__xammac_";
		var bundleResources = new [] {
			prefix + "content_image.png",
			prefix + "page_index.html",
			prefix + "item_AtlasTexture_video.png",
			prefix + "item_BundleResource_video.mp4",
			prefix + "item_Collada_scene.dae",
			prefix + "item_CoreMLModel_model.mlmodel",
			prefix + "item_ImageAsset_image.png",
			prefix + "item_InterfaceDefinition_view.storyboard",
			prefix + "item_PartialAppManifest_info.plist",
			prefix + "item_SceneKitAsset_scene.scn",
			prefix + "content_settings__v2.json",
		};
		var otherResources = new [] {
			otherPrefix + "item_BundleResource_image.png",
			"Strings.resources",
			prefix + "other_file",
			prefix + "item_UnknownType_video.mp4",
			prefix.ToUpperInvariant () + "item_BundleResource_video.mp4",
			prefix + "content_settings_v2.json",
		};
		foreach (var name in bundleResources.Concat (otherResources))
			assembly.MainModule.Resources.Add (new EmbeddedResource (name, ManifestResourceAttributes.Public, new byte [] { 1 }));

		var unpackedResources = bundleResources.Select (v => ("Test", v)).ToHashSet ();
		new GenerateNativeAOTResourceSubstitutionsStep (unpackedResources).Process (context);
		Assert.That (preparer.Configuration.Exceptions, Is.Empty, "Step exceptions");
		var substitutionsPath = Path.Combine (preparer.IntermediateOutputPath, "nativeaot-resource-substitutions.xml");
		var resources = XDocument.Load (substitutionsPath).Descendants ("resource").Select (v => (string?) v.Attribute ("name"));
		Assert.That (resources, Is.EquivalentTo (simulator ? [] : bundleResources), "Excluded resources");
		Assert.That (assembly.MainModule.Resources.Select (v => v.Name), Is.EquivalentTo (bundleResources.Concat (otherResources)), "Resources must remain available for extraction");
	}

	[TestCase (ApplePlatform.iOS)]
	[TestCase (ApplePlatform.MacOSX)]
	public void ApplicationBundleResourcesAreNotExcluded (ApplePlatform platform)
	{
		using var preparer = CreatePreparer (platform, null, "class MyClass {}", out _, extraConfig: $"XamarinRuntime=NativeAOT\nAssemblyName=Test.dll");
		var context = preparer.Configuration.DerivedLinkContext;
		new LoadAssembliesStep ().Process (context);
		var assembly = context.GetAssemblies ().Single (v => v.Name.Name == "Test");
		var prefix = platform == ApplePlatform.MacOSX ? "__xammac_" : "__monotouch_";
		assembly.MainModule.Resources.Add (new EmbeddedResource (prefix + "content_image.png", ManifestResourceAttributes.Public, new byte [] { 1 }));

		new GenerateNativeAOTResourceSubstitutionsStep (new HashSet<(string AssemblyName, string ResourceName)> ()).Process (context);
		Assert.That (preparer.Configuration.Exceptions, Is.Empty, "Step exceptions");
		var substitutionsPath = Path.Combine (preparer.IntermediateOutputPath, "nativeaot-resource-substitutions.xml");
		Assert.That (XDocument.Load (substitutionsPath).Descendants ("assembly"), Is.Empty, "Resources from the application assembly are not unpacked");
	}

	[TestCase (XamarinRuntime.NativeAOT)]
	[TestCase (XamarinRuntime.CoreCLR)]
	public void AssemblyWithoutNativeResources (XamarinRuntime runtime)
	{
		using var preparer = CreatePreparer (ApplePlatform.iOS, null, "class MyClass {}", out _, extraConfig: $"XamarinRuntime={runtime}");
		var context = preparer.Configuration.DerivedLinkContext;
		new LoadAssembliesStep ().Process (context);
		var assembly = context.GetAssemblies ().Single (v => v.Name.Name == "Test");
		assembly.MainModule.Resources.Add (new EmbeddedResource ("Strings.resources", ManifestResourceAttributes.Public, new byte [] { 1 }));
		new GenerateNativeAOTResourceSubstitutionsStep (new HashSet<(string AssemblyName, string ResourceName)> ()).Process (context);
		Assert.That (preparer.Configuration.Exceptions, Is.Empty, "Step exceptions");
		var substitutionsPath = Path.Combine (preparer.IntermediateOutputPath, "nativeaot-resource-substitutions.xml");
		if (runtime == XamarinRuntime.NativeAOT) {
			Assert.That (XDocument.Load (substitutionsPath).Descendants ("assembly"), Is.Empty, "Managed resources must not be excluded");
		} else {
			Assert.That (substitutionsPath, Does.Not.Exist, "Other runtimes must not generate ILC substitutions");
		}
	}
}
