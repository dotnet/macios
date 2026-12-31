// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.Diagnostics.CodeAnalysis;

using Mono.Cecil.Cil;
using MonoTouch.Tuner;

using Xamarin.Linker;

namespace AssemblyPreparerTests;

public class ManagedRegistrarStepTests : BaseClass {
	[TestCase (RegistrarMode.ManagedStatic)]
	[TestCase (RegistrarMode.TrimmableStatic)]
	public void GenericBlockFactories (RegistrarMode registrar)
	{
		var code = @"
		using System;
		using Foundation;
		using UIKit;

		public class MyHandlers : UICollectionViewDiffableDataSourceSectionSnapshotHandlers<NSString> {
			public override Func<NSString, bool> ShouldExpandItemHandler { get; set; }
			public override Func<NSString, NSDiffableDataSourceSectionSnapshot<NSString>, NSDiffableDataSourceSectionSnapshot<NSString>> SnapshotForExpandingParentItemHandler { get; set; }
		}

		public class MyReorderingHandlers : UICollectionViewDiffableDataSourceReorderingHandlers<NSNumber, NSString> {
			public override Func<NSString, bool> CanReorderItemHandler { get; set; }
			public override Action<NSDiffableDataSourceTransaction<NSNumber, NSString>> WillReorderHandler { get; set; }
		}
		";
		using var preparer = CreatePreparer (ApplePlatform.iOS, p => p.Registrar = registrar, code, out _);
		var context = preparer.Configuration.DerivedLinkContext;
		new LoadAssembliesStep ().Process (context);
		new ManagedRegistrarStep ().Process (context);
		var assembly = context.GetAssemblies ().Single (v => v.Name.Name == "Test");
		var calls = assembly.MainModule.Types.SelectMany (v => v.NestedTypes)
			.SelectMany (v => v.Methods).Where (v => v.HasBody)
			.SelectMany (v => v.Body.Instructions)
			.Where (v => v.OpCode == OpCodes.Call)
			.Select (v => v.Operand).OfType<MethodReference> ()
			.Where (v => v.DeclaringType.DeclaringType?.FullName == "ObjCRuntime.Trampolines")
			.ToArray ();
		foreach (var factoryName in new [] { "Create", "CreateBlock" }) {
			var factories = calls.Where (v => v.Name == factoryName).ToArray ();
			Assert.That (factories, Has.Length.EqualTo (4), factoryName);
			foreach (var factory in factories) {
				Assert.That (factory.DeclaringType, Is.TypeOf<GenericInstanceType> (), factory.FullName);
				var declaringType = (GenericInstanceType) factory.DeclaringType;
				var expected = declaringType.GenericArguments.Count == 2 ? new [] { "Foundation.NSNumber", "Foundation.NSString" } : new [] { "Foundation.NSString" };
				Assert.That (declaringType.GenericArguments.Select (v => v.FullName), Is.EqualTo (expected), factory.FullName);
			}
			Assert.That (factories.Count (v => ((GenericInstanceType) v.DeclaringType).GenericArguments.Count == 2), Is.EqualTo (1), $"{factoryName}: nested generic arguments");
		}
	}

	[TestCase (false, false)]
	[TestCase (false, true)]
	[TestCase (true, true)]
	public void NativeAotEntryPointAssemblies (bool relocate, bool hasCallbacks)
	{
		var itemsDirectory = Xamarin.Cache.CreateTemporaryDirectory ();
		var configurationPath = Path.Combine (itemsDirectory, "config.txt");
		File.WriteAllText (configurationPath, $@"
		AreAnyAssembliesTrimmed=true
		Platform=iOS
		TargetFramework={TargetFramework.GetTargetFramework (ApplePlatform.iOS)}
		ItemsDirectory={itemsDirectory}
		UnmanagedCallersOnlyMapPath={Path.Combine (itemsDirectory, "uco.txt")}
		");
		var logger = new TestLogger { Platform = ApplePlatform.iOS };
		using var preparer = new AssemblyPreparer (logger, [], configurationPath) { Registrar = RegistrarMode.TrimmableStatic };
		preparer.Configuration.Application.XamarinRuntime = XamarinRuntime.NativeAOT;

		using var assembly = AssemblyDefinition.CreateAssembly (new AssemblyNameDefinition ("Test", new Version (1, 0)), "Test.dll", ModuleKind.Dll);
		using var companion = AssemblyDefinition.CreateAssembly (new AssemblyNameDefinition ("_Test.TypeMap", new Version (1, 0)), "_Test.TypeMap.dll", ModuleKind.Dll);
		using var userLibrary = AssemblyDefinition.CreateAssembly (new AssemblyNameDefinition ("UserLibrary", new Version (1, 0)), "UserLibrary.dll", ModuleKind.Dll);
		using var framework = AssemblyDefinition.CreateAssembly (new AssemblyNameDefinition ("System.Runtime", new Version (1, 0)), "System.Runtime.dll", ModuleKind.Dll);
		using var coreLibrary = AssemblyDefinition.CreateAssembly (new AssemblyNameDefinition ("System.Private.CoreLib", new Version (1, 0)), "System.Private.CoreLib.dll", ModuleKind.Dll);
		using var deletedLibrary = AssemblyDefinition.CreateAssembly (new AssemblyNameDefinition ("DeletedLibrary", new Version (1, 0)), "DeletedLibrary.dll", ModuleKind.Dll);
		preparer.Configuration.Assemblies.AddRange ([assembly, userLibrary, framework, coreLibrary, deletedLibrary]);
		preparer.Configuration.FrameworkAssemblies.UnionWith (["System.Runtime", "System.Private.CoreLib"]);
		foreach (var input in preparer.Configuration.Assemblies)
			preparer.Configuration.DerivedLinkContext.Annotations.SetAction (input, input == deletedLibrary ? Mono.Linker.AssemblyAction.Delete : Mono.Linker.AssemblyAction.Copy);
		var callbacks = new AssemblyTrampolineInfo ();
		preparer.Configuration.AssemblyTrampolineInfos.Add (assembly, callbacks);
		if (hasCallbacks) {
			var callbackAssembly = relocate ? companion : assembly;
			var type = new TypeDefinition ("", "Callbacks", TypeAttributes.Public);
			callbackAssembly.MainModule.Types.Add (type);
			for (var i = 0; i < 2; i++) {
				var method = new MethodDefinition ("Callback" + i, MethodAttributes.Public | MethodAttributes.Static, callbackAssembly.MainModule.TypeSystem.Void);
				type.Methods.Add (method);
				callbacks.Add (new TrampolineInfo (method, method, method.Name));
			}
		}
		var context = preparer.Configuration.DerivedLinkContext;
		new ManagedRegistrarStep ().Process (context);
		preparer.Configuration.FlushOutputForMSBuild ();
		Assert.That (logger.Errors, Is.Empty, "Registrar errors");

		var outputPath = Path.Combine (itemsDirectory, "_RegistrarUnmanagedEntryPointsAssembly.items");
		Assert.That (File.Exists (outputPath), Is.True, "Persisted entry-point assemblies");
		var document = System.Xml.Linq.XDocument.Load (outputPath);
		var assemblies = document.Descendants ()
			.Where (v => v.Name.LocalName == "_RegistrarUnmanagedEntryPointsAssembly")
			.Select (v => (string?) v.Attribute ("Include"))
			.ToArray ();
		var expected = relocate && hasCallbacks ? new [] { "Test.dll", "UserLibrary.dll", "_Test.TypeMap.dll" } : new [] { "Test.dll", "UserLibrary.dll" };
		Assert.That (assemblies, Is.EquivalentTo (expected), "User assemblies and registrar callback assemblies, without duplicates or unrelated framework assemblies");
	}

	[TestCase (RegistrarMode.TrimmableStatic, false, "link")]
	[TestCase (RegistrarMode.TrimmableStatic, false, "copy")]
	[TestCase (RegistrarMode.TrimmableStatic, true, "copy")]
	public void ConstructorAllocation (RegistrarMode registrar, bool hotReloadCompatibleBuild, string trimMode)
	{
		var code = @"
		using Foundation;

		public class MyClass : NSObject {
			[Export (""initWithValue:"")]
			public MyClass (int value) { }

			[Export (""initWithOtherValue:"")]
			public MyClass (long value) { }

			private MyClass (string unused) { }
			public MyClass (double unused) { }
		}
		";
		var tempDir = Xamarin.Cache.CreateTemporaryDirectory ();
		var config = $@"
		AssemblyName=Microsoft.macOS.dll
		TypeMapAssemblyName=_TypeMap
		TypeMapOutputDirectory={Path.Combine (tempDir, "typemaps")}
		UnmanagedCallersOnlyMapPath={Path.Combine (tempDir, "uco.txt")}
		";
		using var preparer = CreatePreparer (ApplePlatform.MacOSX, p => p.Registrar = registrar, code, out _,
			extraConfig: config, hotReloadCompatibleBuild: hotReloadCompatibleBuild, testAssemblyTrimMode: trimMode);
		AssertPrepare (preparer);

		var assembly = preparer.Configuration.DerivedLinkContext.GetAssemblies ().Single (v => v.Name.Name == "Test");
		var type = assembly.MainModule.Types.Single (v => v.Name == "MyClass");
		var allocationCtors = type.Methods.Where (v => v.IsConstructor && v.Parameters.Count == 2 &&
			v.Parameters [1].ParameterType.FullName == "ObjCRuntime.IManagedRegistrar").ToArray ();
		var constructors = preparer.Configuration.AssemblyTrampolineInfos [assembly]
			.Where (v => v.Target.DeclaringType == type && v.Target.IsConstructor).ToArray ();
		Assert.That (constructors, Has.Length.EqualTo (2), "Exported constructors");
		Assert.That (allocationCtors, Has.Length.EqualTo (hotReloadCompatibleBuild ? 0 : 1), "Shared allocation constructor");

		foreach (var info in constructors) {
			var trampoline = info.Trampoline;
			var calls = trampoline.Body.Instructions.Where (v => v.OpCode == OpCodes.Call).Select (v => (MethodReference) v.Operand).ToArray ();
			Assert.That (calls.Select (v => v.FullName), Does.Contain (info.Target.FullName), "Direct constructor call");
			Assert.That (trampoline.CustomAttributes.Where (v => v.AttributeType.Name == "DynamicDependencyAttribute"), Is.Empty, "No reflection preservation");
			var allocations = trampoline.Body.Instructions.Where (v => v.OpCode == OpCodes.Newobj).Select (v => (MethodReference) v.Operand).ToArray ();
			if (hotReloadCompatibleBuild) {
				Assert.That (allocations, Is.Empty, "No allocation constructor in companion");
				Assert.That (calls.Select (v => v.Name), Does.Contain ("GetOrCreateNSObjectForConstructor"), "Unmodified-assembly fallback");
			} else {
				Assert.That (allocations.Select (v => v.FullName), Is.EqualTo (allocationCtors.Select (v => v.FullName)), "newobj allocation");
				Assert.That (calls.Select (v => v.Name), Does.Contain ("TryGetNSObjectForConstructor"), "Wrapper reuse");
				Assert.That (calls.Select (v => v.Name), Does.Not.Contain ("GetOrCreateNSObjectForConstructor"), "No reflective allocation");
				var allocation = trampoline.Body.Instructions.Single (v => v.OpCode == OpCodes.Newobj);
				Assert.That (trampoline.Body.Instructions.Where (v => v.OpCode == OpCodes.Brtrue || v.OpCode == OpCodes.Brtrue_S).Select (v => v.Operand),
					Does.Contain (allocation.Next), "Reuse bypasses allocation");
			}
		}

		if (hotReloadCompatibleBuild) {
			Assert.That (preparer.Configuration.ModifiedAssemblies, Does.Not.Contain (assembly), "Unmodified user assembly");
			Assert.That (constructors.Select (v => v.Trampoline.Module.Assembly), Has.None.SameAs (assembly), "Companion trampolines");
		} else {
			var allocationCtor = allocationCtors.Single ();
			Assert.That (allocationCtor.Parameters [0].ParameterType.FullName, Is.EqualTo ("System.IntPtr"), "Native handle");
			Assert.That (allocationCtor.Body.Instructions.Where (v => v.OpCode == OpCodes.Call).Select (v => ((MethodReference) v.Operand).Name),
				Is.EqualTo (new [] { "op_Implicit", "set_handle", "set_flags" }), "Only initialize native handle and flags");
			Assert.That (allocationCtor.CustomAttributes, Is.Empty, "No allocator reflection dependencies");
		}
	}

	[TestCase (false, false)]
	[TestCase (true, false)]
	[TestCase (false, true)]
	[TestCase (true, true)]
	public void StaticRegistrarFindsTrimmedBaseMethodExport (bool removeBaseMethod, bool devirtualizeOverride)
	{
		var code = @"
		using System;
		using System.Runtime.InteropServices;
		using Foundation;
		using ObjCRuntime;

		public class BaseClass : NSObject {
			[Export (""func:"")]
			public virtual IntPtr Func ([In, Out] ref NSObject value) { value = null; return IntPtr.Zero; }
		}

		public class DerivedClass : BaseClass {
			public override IntPtr Func (ref NSObject value) { value = null; return IntPtr.Zero; }
		}
		";

		using var preparer = CreatePreparer (ApplePlatform.iOS, p => p.Registrar = RegistrarMode.Static,
			code, out _);
		var context = preparer.Configuration.DerivedLinkContext;
		new LoadAssembliesStep ().Process (context);
		var resolver = new PreTrimTestResolver ();
		resolver.AddPaths (preparer.Assemblies.Select (v => v.InputPath));
		preparer.Configuration.Application.PreTrimAssemblyResolver = resolver;
		preparer.Configuration.Application.IsPostProcessingAssemblies = true;

		var assembly = context.GetAssemblies ().Single (v => v.Name.Name == "Test");
		var baseType = assembly.MainModule.Types.Single (v => v.Name == "BaseClass");
		var baseMethod = baseType.Methods.Single (v => v.Name == "Func");
		if (devirtualizeOverride)
			assembly.MainModule.Types.Single (v => v.Name == "DerivedClass").Methods.Single (v => v.Name == "Func").IsVirtual = false;
		if (removeBaseMethod)
			baseType.Methods.Remove (baseMethod);
		else
			baseMethod.CustomAttributes.Clear ();
		new RegistrarStep ().Process (context);
		var registrarPath = Path.Combine (preparer.Configuration.CacheDirectory, "registrar.mm");
		Assert.That (File.ReadAllText (registrarPath), Does.Match (@"(?s)@implementation DerivedClass\b(?:(?!@end).)*\bfunc:"), "Inherited selector on derived class");
	}

	[TestCase (false, false)]
	[TestCase (true, false)]
	[TestCase (false, true)]
	[TestCase (true, true)]
	public void StaticRegistrarFindsTrimmedBasePropertyExport (bool removeBaseProperty, bool devirtualizeOverride)
	{
		var code = @"
		using Foundation;

		public class BaseClass : NSObject {
			[Export (""value"")]
			public virtual string Value { get; set; }
		}

		public class DerivedClass : BaseClass {
			public override string Value { get; set; }
		}
		";

		using var preparer = CreatePreparer (ApplePlatform.iOS, p => p.Registrar = RegistrarMode.Static,
			code, out _);
		var context = preparer.Configuration.DerivedLinkContext;
		new LoadAssembliesStep ().Process (context);
		var resolver = new PreTrimTestResolver ();
		resolver.AddPaths (preparer.Assemblies.Select (v => v.InputPath));
		preparer.Configuration.Application.PreTrimAssemblyResolver = resolver;
		preparer.Configuration.Application.IsPostProcessingAssemblies = true;

		var assembly = context.GetAssemblies ().Single (v => v.Name.Name == "Test");
		var baseType = assembly.MainModule.Types.Single (v => v.Name == "BaseClass");
		var baseProperty = baseType.Properties.Single (v => v.Name == "Value");
		if (devirtualizeOverride) {
			var derivedProperty = assembly.MainModule.Types.Single (v => v.Name == "DerivedClass").Properties.Single (v => v.Name == "Value");
			derivedProperty.GetMethod.IsVirtual = false;
			derivedProperty.SetMethod.IsVirtual = false;
		}
		if (removeBaseProperty)
			baseType.Properties.Remove (baseProperty);
		else
			baseProperty.CustomAttributes.Clear ();
		new RegistrarStep ().Process (context);
		var registrarPath = Path.Combine (preparer.Configuration.CacheDirectory, "registrar.mm");
		Assert.That (File.ReadAllText (registrarPath), Does.Match (@"(?s)@implementation DerivedClass\b(?:(?!@end).)*\bvalue\b"), "Inherited getter on derived class");
		Assert.That (File.ReadAllText (registrarPath), Does.Match (@"(?s)@implementation DerivedClass\b(?:(?!@end).)*\bsetValue:"), "Inherited setter on derived class");
	}

	[Test]
	public void StaticRegistrarUsesPreTrimSupportedOSPlatformAttribute ()
	{
		var code = @"
		using Foundation;
		using ObjCRuntime;
		using System.Runtime.Versioning;

		[SupportedOSPlatform (""macos99.0"")]
		[Register (IsWrapper = true)]
		class FutureType : NSObject {
		}

		class CurrentType : NSObject {
			[Export (""future"")]
			public FutureType Future () => null;
		}
		";

		using var preparer = CreatePreparer (ApplePlatform.MacOSX, p => p.Registrar = RegistrarMode.Static,
			code, out _);
		var context = preparer.Configuration.DerivedLinkContext;
		new LoadAssembliesStep ().Process (context);
		var resolver = new PreTrimTestResolver ();
		resolver.AddPaths (preparer.Assemblies.Select (v => v.InputPath));
		preparer.Configuration.Application.PreTrimAssemblyResolver = resolver;
		preparer.Configuration.Application.IsPostProcessingAssemblies = true;

		var assembly = context.GetAssemblies ().Single (v => v.Name.Name == "Test");
		var futureType = assembly.MainModule.Types.Single (v => v.Name == "FutureType");
		futureType.CustomAttributes.Remove (futureType.CustomAttributes.Single (v => v.AttributeType.Name == "SupportedOSPlatformAttribute"));

		new RegistrarStep ().Process (context);

		var logger = (TestLogger) preparer.Configuration.Logger;
		Assert.That (logger.Errors.Any (v => v.Code == 4162), Is.True, "SDK-introduction validation");
		Assert.That (resolver.TestResolveCount, Is.GreaterThan (0), "Pre-trim assembly lookup");
	}

	[Test]
	public void StaticRegistrarUsesPostTrimBlockAndDelegateProxyTokens ()
	{
		var code = @"
		using System;
		using Foundation;
		using ObjCRuntime;

		class RemovedType {
		}

		class BlockProxy {
			public static void RemovedMethod () { }
			public static Action Create (IntPtr block) => null;
		}

		class DelegateProxy {
		}

		class BaseClass : NSObject {
			[Export (""setCallback:"")]
			public virtual void SetCallback ([BlockProxy (typeof (BlockProxy))] Action callback) { }

			[return: DelegateProxy (typeof (DelegateProxy))]
			[Export (""callback"")]
			public virtual Action GetCallback () => null;
		}

		class DerivedClass : BaseClass {
			public override void SetCallback (Action callback) { }
			public override Action GetCallback () => null;
		}
		";

		using var preparer = CreatePreparer (ApplePlatform.MacOSX, p => {
			p.Registrar = RegistrarMode.Static;
			p.Optimizations.StaticBlockToDelegateLookup = true;
			p.Optimizations.OptimizeBlockLiteralSetupBlock = true;
		}, code, out var testInfo, testAssemblyHasOriginalInputPath: true);

		using var preTrimAssembly = Mono.Cecil.AssemblyDefinition.ReadAssembly (testInfo.InputPath);
		var preTrimBlockMethod = preTrimAssembly.MainModule.Types.Single (v => v.Name == "BlockProxy").Methods.Single (v => v.Name == "Create");
		var preTrimDelegateType = preTrimAssembly.MainModule.Types.Single (v => v.Name == "DelegateProxy");
		var postTrimPath = Path.Combine (Path.GetDirectoryName (testInfo.InputPath)!, "post-trim.dll");
		using (var postTrimAssembly = Mono.Cecil.AssemblyDefinition.ReadAssembly (testInfo.InputPath)) {
			postTrimAssembly.MainModule.Types.Remove (postTrimAssembly.MainModule.Types.Single (v => v.Name == "RemovedType"));
			postTrimAssembly.MainModule.Types.Single (v => v.Name == "BlockProxy").Methods.Remove (
				postTrimAssembly.MainModule.Types.Single (v => v.Name == "BlockProxy").Methods.Single (v => v.Name == "RemovedMethod"));
			postTrimAssembly.Write (postTrimPath);
		}

		using var verifiedPostTrimAssembly = Mono.Cecil.AssemblyDefinition.ReadAssembly (postTrimPath);
		var postTrimBlockMethod = verifiedPostTrimAssembly.MainModule.Types.Single (v => v.Name == "BlockProxy").Methods.Single (v => v.Name == "Create");
		var postTrimDelegateType = verifiedPostTrimAssembly.MainModule.Types.Single (v => v.Name == "DelegateProxy");
		Assert.That (postTrimBlockMethod.MetadataToken, Is.Not.EqualTo (preTrimBlockMethod.MetadataToken), "Block proxy method token changed");
		Assert.That (postTrimDelegateType.MetadataToken, Is.Not.EqualTo (preTrimDelegateType.MetadataToken), "Delegate proxy type token changed");

		var tempDir = Path.GetDirectoryName (postTrimPath)!;
		var postDir = Path.Combine (tempDir, "post");
		var infos = preparer.Assemblies.Select (v => new AssemblyPreparerInfo (
			v.InputPath == testInfo.InputPath ? postTrimPath : v.InputPath,
			Path.Combine (postDir, Path.GetFileName (v.OutputPath)),
			v.InputPath == testInfo.InputPath ? testInfo.InputPath : v.OriginalInputPath,
			v.IsTrimmable,
			v.TrimMode)).ToArray ();
		var configPath = Path.Combine (Path.GetFullPath (Path.Combine (preparer.IntermediateOutputPath, "..")), "config.txt");
		var logger = new TestLogger { Platform = ApplePlatform.MacOSX };
		using var postprocessor = new AssemblyPreparer (logger, infos, configPath) { Registrar = RegistrarMode.Static };
		postprocessor.Optimizations.StaticBlockToDelegateLookup = true;
		postprocessor.Optimizations.OptimizeBlockLiteralSetupBlock = true;
		postprocessor.Configuration.Application.IsPostProcessingAssemblies = true;
		var resolver = new PreTrimTestResolver ();
		resolver.AddPaths (preparer.Assemblies.Select (v => v.InputPath));
		postprocessor.Configuration.Application.PreTrimAssemblyResolver = resolver;

		var context = postprocessor.Configuration.DerivedLinkContext;
		new LoadAssembliesStep ().Process (context);
		new RegistrarStep ().Process (context);

		var registrar = File.ReadAllText (Path.Combine (postprocessor.Configuration.CacheDirectory, "registrar.mm"));
		Assert.That (registrar, Does.Contain ($"0x{postTrimBlockMethod.MetadataToken.ToUInt32 ():X} /* {postTrimBlockMethod.FullName} */"), "Post-trim block proxy method token");
		Assert.That (registrar, Does.Contain ($"0x{postTrimDelegateType.MetadataToken.ToUInt32 ():X} /* {postTrimDelegateType.FullName} */"), "Post-trim delegate proxy type token");
		Assert.That (registrar, Does.Not.Contain ($"0x{preTrimBlockMethod.MetadataToken.ToUInt32 ():X} /* {preTrimBlockMethod.FullName} */"), "Pre-trim block proxy method token");
		Assert.That (registrar, Does.Not.Contain ($"0x{preTrimDelegateType.MetadataToken.ToUInt32 ():X} /* {preTrimDelegateType.FullName} */"), "Pre-trim delegate proxy type token");
	}

	[Test]
	public void FactoryMethodsNotAddedToReloadableAssemblies ()
	{
		var code = @"
		using Foundation;
		using ObjCRuntime;

		class MyClass : NSObject {
			protected MyClass (NativeHandle handle)
				: base (handle)
			{
			}
		}
		";

		using var preparer = CreatePreparer (ApplePlatform.iOS, p => p.Registrar = RegistrarMode.TrimmableStatic, code, out _, hotReloadCompatibleBuild: true, testAssemblyTrimMode: "copy");
		var context = preparer.Configuration.DerivedLinkContext;
		new LoadAssembliesStep ().Process (context);
		new ManagedRegistrarStep ().Process (context);
		var assembly = context.GetAssemblies ().Single (v => v.Name.Name == "Test");
		var type = assembly.MainModule.Types.Single (v => v.Name == "MyClass");

		Assert.That (type.Methods.Select (v => v.Name), Does.Not.Contain ("_Xamarin_ConstructNSObject"), "NSObject factory");
		Assert.That (type.Methods.Select (v => v.Name), Does.Not.Contain ("_Xamarin_ConstructINativeObject"), "INativeObject factory");
		Assert.That (preparer.Configuration.ModifiedAssemblies, Does.Not.Contain (assembly), "Modified assemblies");
	}

	[Test]
	public void TypeMapOutputsOnlyChangeWithRegistration ()
	{
		static string Code (int value, string extraMethod = "") => $@"
		using Foundation;
		using ObjCRuntime;

		public class MyClass : NSObject {{
			[Export (""answer"")]
			public int Answer () => {value};
			{extraMethod}
		}}
		";

		var tempDir = Xamarin.Cache.CreateTemporaryDirectory ();
		var typeMapDir = Path.Combine (tempDir, "typemaps");
		var config = $@"
		AssemblyName=Microsoft.iOS.dll
		TypeMapAssemblyName=_TypeMap
		TypeMapOutputDirectory={typeMapDir}
		UnmanagedCallersOnlyMapPath={Path.Combine (tempDir, "uco.txt")}
		";
		var rootPath = Path.Combine (typeMapDir, "_TypeMap.dll");
		var companionPath = Path.Combine (typeMapDir, "_Test.TypeMap.dll");
		void AssertTypeMapMvids (AssemblyPreparer preparer)
		{
			foreach (var added in preparer.AddedAssemblies.Where (v => v.Path == rootPath || v.Path == companionPath)) {
				using var onDisk = AssemblyDefinition.ReadAssembly (added.Path);
				Assert.That (added.Assembly.MainModule.Mvid, Is.EqualTo (onDisk.MainModule.Mvid), $"MVID of {added.Path}");
			}
		}

		AssemblyPreparerInfo [] infos;
		string projectDir;
		string userAssemblyPath;

		using (var preparer = CreatePreparer (ApplePlatform.iOS, p => p.Registrar = RegistrarMode.TrimmableStatic,
			Code (1), out var testInfo, extraConfig: config, hotReloadCompatibleBuild: true, testAssemblyTrimMode: "copy")) {
			infos = preparer.Assemblies.Select (v => new AssemblyPreparerInfo (v.InputPath, v.OutputPath, v.OriginalInputPath, v.IsTrimmable, v.TrimMode)).ToArray ();
			projectDir = Path.GetFullPath (Path.Combine (preparer.IntermediateOutputPath, ".."));
			userAssemblyPath = testInfo.InputPath;
			AssertPrepare (preparer);
			AssertTypeMapMvids (preparer);
		}

		Assert.That (File.Exists (rootPath), Is.True, "Root type map exists");
		Assert.That (File.Exists (companionPath), Is.True, "Companion type map exists");
		var originalRoot = File.ReadAllBytes (rootPath);
		var originalCompanion = File.ReadAllBytes (companionPath);
		var originalUserAssembly = File.ReadAllBytes (userAssemblyPath);
		var timestamp = new DateTime (2020, 1, 1, 0, 0, 0, DateTimeKind.Utc);
		File.SetLastWriteTimeUtc (rootPath, timestamp);
		File.SetLastWriteTimeUtc (companionPath, timestamp);

		void Reprepare (string code)
		{
			File.WriteAllText (Path.Combine (projectDir, "Test.cs"), code);
			DotNet.AssertBuild (Path.Combine (projectDir, "Test.csproj"), new Dictionary<string, string> { ["TreatWarningsAsErrors"] = "false" });
			var logger = new TestLogger { Platform = ApplePlatform.iOS };
			var inputInfos = infos.Select (v => new AssemblyPreparerInfo (v.InputPath, v.OutputPath, v.OriginalInputPath, v.IsTrimmable, v.TrimMode)).ToArray ();
			using var preparer = new AssemblyPreparer (logger, inputInfos, Path.Combine (projectDir, "config.txt")) { Registrar = RegistrarMode.TrimmableStatic };
			AssertPrepare (preparer);
			AssertTypeMapMvids (preparer);
		}

		Reprepare (Code (2));
		Assert.That (File.ReadAllBytes (userAssemblyPath), Is.Not.EqualTo (originalUserAssembly), "User assembly changed");
		Assert.That (File.ReadAllBytes (rootPath), Is.EqualTo (originalRoot), "Root type map contents after a body edit");
		Assert.That (File.ReadAllBytes (companionPath), Is.EqualTo (originalCompanion), "Companion contents after a body edit");
		Assert.That (File.GetLastWriteTimeUtc (rootPath), Is.EqualTo (timestamp), "Root type map timestamp after a body edit");
		Assert.That (File.GetLastWriteTimeUtc (companionPath), Is.EqualTo (timestamp), "Companion timestamp after a body edit");

		Reprepare (Code (2, @"[Export (""other"")] public void Other () { }"));
		Assert.That (File.ReadAllBytes (companionPath), Is.Not.EqualTo (originalCompanion), "Companion contents after a new export");
		Assert.That (File.GetLastWriteTimeUtc (companionPath), Is.GreaterThan (timestamp), "Companion timestamp after a new export");
	}

	[Test]
	public void CollectsRelocatedProtocolCallbacksAfterPreparation ()
	{
		var code = @"
		using Foundation;
		using ObjCRuntime;

		[Protocol]
		public interface IMyProtocol {
			[Export (""first"")]
			void First ();

			[Export (""second"")]
			void Second ();
		}

		public class MyClass : NSObject, IMyProtocol {
			public void First () { }
			public virtual void Second () { }
		}
		";
		var tempDir = Xamarin.Cache.CreateTemporaryDirectory ();
		var config = $@"
		AssemblyName=Microsoft.iOS.dll
		TypeMapAssemblyName=_TypeMap
		TypeMapOutputDirectory={Path.Combine (tempDir, "typemaps")}
		UnmanagedCallersOnlyMapPath={Path.Combine (tempDir, "uco.txt")}
		";

		using var preparer = CreatePreparer (ApplePlatform.iOS, p => p.Registrar = RegistrarMode.TrimmableStatic,
			code, out _, extraConfig: config, hotReloadCompatibleBuild: true, testAssemblyTrimMode: "copy");
		AssertPrepare (preparer);

		var postDir = Path.Combine (tempDir, "post");
		var infos = preparer.Assemblies.Select (v => new AssemblyPreparerInfo (v.OutputPath, Path.Combine (postDir, Path.GetFileName (v.OutputPath)), v.OriginalInputPath, v.IsTrimmable, v.TrimMode))
			.Concat (preparer.AddedAssemblies.Select (v => new AssemblyPreparerInfo (v.Path, Path.Combine (postDir, Path.GetFileName (v.Path)), true, "link")))
			.ToArray ();
		var configPath = Path.Combine (Path.GetFullPath (Path.Combine (preparer.IntermediateOutputPath, "..")), "config.txt");
		var logger = new TestLogger { Platform = ApplePlatform.iOS };
		using var postprocessor = new AssemblyPreparer (logger, infos, configPath) { Registrar = RegistrarMode.TrimmableStatic };
		postprocessor.Configuration.Application.IsPostProcessingAssemblies = true;
		var resolver = new PreTrimTestResolver ();
		resolver.AddPaths (preparer.Assemblies.Select (v => v.InputPath));
		postprocessor.Configuration.Application.PreTrimAssemblyResolver = resolver;

		var context = postprocessor.Configuration.DerivedLinkContext;
		new LoadAssembliesStep ().Process (context);
		var assembly = context.GetAssemblies ().Single (v => v.Name.Name == "Test");
		var protocol = assembly.MainModule.Types.Single (v => v.Name == "IMyProtocol");
		// The pre-trim resolver still exposes this method after it is removed from the loaded assembly.
		protocol.Methods.Remove (protocol.Methods.Single (v => v.Name == "Second"));
		new ManagedRegistrarStep ().Process (context);

		var callbacks = postprocessor.Configuration.AssemblyTrampolineInfos [assembly];
		Assert.That (callbacks.Count (v => v.Target.Name == "First"), Is.EqualTo (1), "First callback (present in both protocol snapshots)");
		Assert.That (callbacks.Count (v => v.Target.Name == "Second"), Is.EqualTo (1), "Second callback (removed from the post-trim protocol)");
		Assert.That (resolver.TestResolveCount, Is.GreaterThan (0), "Pre-trim protocol lookup");
		Assert.That (logger.Errors, Is.Empty, "Postprocessing errors");
	}

	[Test]
	public void GenericNSObjectTypeMapProxy ()
	{
		var code = @"
		using Foundation;
		using ObjCRuntime;

		[Register]
		public class GenericClass<T> : NSObject {
			protected GenericClass (NativeHandle handle)
				: base (handle)
			{
			}
		}
		";
		var tempDir = Xamarin.Cache.CreateTemporaryDirectory ();
		var typeMapDir = Path.Combine (tempDir, "typemaps");
		var config = $@"
		AssemblyName=Microsoft.iOS.dll
		TypeMapAssemblyName=_TypeMap
		TypeMapOutputDirectory={typeMapDir}
		UnmanagedCallersOnlyMapPath={Path.Combine (tempDir, "uco.txt")}
		";

		using var preparer = CreatePreparer (ApplePlatform.iOS, p => p.Registrar = RegistrarMode.TrimmableStatic,
			code, out _, extraConfig: config, hotReloadCompatibleBuild: true, testAssemblyTrimMode: "copy");
		AssertPrepare (preparer);

		var typeMap = preparer.AddedAssemblies.Single (v => v.Path == Path.Combine (typeMapDir, "_Test.TypeMap.dll")).Assembly;
		var proxy = typeMap.MainModule.Types.Single (v => v.Name == "GenericClass`1_Proxy");
		var createObject = proxy.Methods.Single (v => v.Name == "CreateObject");
		Assert.That (createObject.Body.Instructions.Any (v => v.OpCode == OpCodes.Newobj), Is.False, "CreateObject newobj");
		Assert.That (createObject.Body.Instructions.Last ().OpCode, Is.EqualTo (OpCodes.Throw), "CreateObject final instruction");
	}

	[Test]
	public void NSObjectFactory ()
	{
		var code = @"
		using Foundation;
		using ObjCRuntime;

		class NonGenericClass : NSObject {
			protected NonGenericClass (NativeHandle handle)
				: base (handle)
			{
			}
		}

		class GenericClass<T> : NSObject {
			protected GenericClass (NativeHandle handle)
				: base (handle)
			{
			}
		}
		";

		using var preparer = CreatePreparer (ApplePlatform.MacCatalyst, p => p.Registrar = RegistrarMode.TrimmableStatic, code, out _);
		var context = preparer.Configuration.DerivedLinkContext;
		new LoadAssembliesStep ().Process (context);
		new ManagedRegistrarStep ().Process (context);
		var assemblyDefinition = context.GetAssemblies ().Single (v => v.Name.Name == "Test");

		var nonGenericType = assemblyDefinition.MainModule.Types.Single (v => v.Name == "NonGenericClass");
		Assert.That (nonGenericType.Interfaces.Select (v => v.InterfaceType.FullName), Does.Not.Contain ("Foundation.INSObjectFactory"), "Non-generic interfaces");
		Assert.That (nonGenericType.Methods.Select (v => v.Name), Does.Not.Contain ("_Xamarin_ConstructNSObject"), "Non-generic methods");
		Assert.That (nonGenericType.Interfaces.Select (v => v.InterfaceType.FullName), Does.Contain ("ObjCRuntime.INativeObject"), "Non-generic INativeObject interface");
		Assert.That (nonGenericType.Methods.Select (v => v.Name), Does.Contain ("_Xamarin_ConstructINativeObject"), "Non-generic INativeObject methods");

		var genericType = assemblyDefinition.MainModule.Types.Single (v => v.Name == "GenericClass`1");
		Assert.That (genericType.Interfaces.Select (v => v.InterfaceType.FullName), Does.Contain ("Foundation.INSObjectFactory"), "Generic interfaces");
		var factoryMethod = genericType.Methods.Single (v => v.Name == "_Xamarin_ConstructNSObject");
		Assert.That (factoryMethod.Overrides.Select (v => v.DeclaringType.FullName), Does.Contain ("Foundation.INSObjectFactory"), "Generic method overrides");

		Assert.That (GetInterfaceDependencies (nonGenericType), Is.Empty, "Non-generic interface dependencies");
		Assert.That (GetInterfaceDependencies (genericType), Is.Empty, "Generic interface dependencies");

		static IEnumerable<CustomAttribute> GetInterfaceDependencies (TypeDefinition type)
		{
			var cctor = type.Methods.SingleOrDefault (v => v.IsConstructor && v.IsStatic);
			if (cctor is null)
				return [];

			return cctor.CustomAttributes.Where (v =>
				v.AttributeType.FullName == "System.Diagnostics.CodeAnalysis.DynamicDependencyAttribute"
					&& v.ConstructorArguments.Count == 2
					&& v.ConstructorArguments [0].Type.FullName == "System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes"
					&& (int) v.ConstructorArguments [0].Value == (int) DynamicallyAccessedMemberTypes.Interfaces);
		}
	}

	[TestCase (XamarinRuntime.CoreCLR, false)]
	[TestCase (XamarinRuntime.NativeAOT, true)]
	public void UnmanagedCallersOnlyEntryPoint (XamarinRuntime runtime, bool expectedEntryPoint)
	{
		var code = @"
		using Foundation;
		using ObjCRuntime;

		class MyClass : NSObject {
			[Export (""myMethod"")]
			public void MyMethod ()
			{
			}
		}
		";

		// The runtime is configured independently of the reference assembly set used to compile the test code.
		AssertPrepare (ApplePlatform.iOS, RegistrarMode.ManagedStatic, code, out var assemblyDefinition, extraConfig: $"XamarinRuntime={runtime}");

		var type = assemblyDefinition.MainModule.Types.Single (v => v.Name == "MyClass");
		var callbackType = type.NestedTypes.Single (v => v.Name == "__Registrar_Callbacks__");
		var callback = callbackType.Methods.Single (v => v.Name.EndsWith ("_MyMethod", StringComparison.Ordinal));
		var attribute = callback.CustomAttributes.Single (v => v.AttributeType.FullName == "System.Runtime.InteropServices.UnmanagedCallersOnlyAttribute");
		var entryPointFields = attribute.Fields.Where (v => v.Name == "EntryPoint").ToArray ();

		if (expectedEntryPoint) {
			Assert.That (entryPointFields, Has.Exactly (1).Items, "EntryPoint fields");
			Assert.That (entryPointFields [0].Argument.Value, Is.EqualTo (callback.Name), "EntryPoint");
		} else {
			Assert.That (entryPointFields, Is.Empty, "EntryPoint fields");
		}
	}

	sealed class PreTrimTestResolver : CoreResolver {
		readonly Dictionary<string, string> paths = new (StringComparer.OrdinalIgnoreCase);

		public int TestResolveCount { get; private set; }

		public void AddPaths (IEnumerable<string> assemblies)
		{
			foreach (var path in assemblies)
				paths [Path.GetFileNameWithoutExtension (path)] = path;
		}

		public override AssemblyDefinition Resolve (AssemblyNameReference name, ReaderParameters parameters)
		{
			if (name.Name == "Test")
				TestResolveCount++;
			if (ResolverCache.TryGetValue (name.Name, out var assembly))
				return assembly;
			if (paths.TryGetValue (name.Name, out var path))
				return CacheAssembly (AssemblyDefinition.ReadAssembly (path, parameters));
			throw new AssemblyResolutionException (name);
		}
	}
}
