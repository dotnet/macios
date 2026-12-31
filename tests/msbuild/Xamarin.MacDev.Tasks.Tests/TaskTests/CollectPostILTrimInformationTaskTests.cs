// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

#nullable enable

using System;
using System.IO;
using System.Linq;

using Microsoft.Build.Utilities;

using Mono.Cecil;

using NUnit.Framework;

namespace Xamarin.MacDev.Tasks {
	[TestFixture]
	public class CollectPostILTrimInformationTaskTests : TestBase {
		static void WriteAssemblyWithInternalPInvoke (string path, string symbolName, DateTime lastWriteTimeUtc, int extraPaddingBytes = 0)
		{
			using (var assembly = AssemblyDefinition.CreateAssembly (
				new AssemblyNameDefinition (Path.GetFileNameWithoutExtension (path), new Version (1, 0, 0, 0)),
				Path.GetFileNameWithoutExtension (path),
				ModuleKind.Dll)) {
				var moduleRef = new ModuleReference ("__Internal");
				assembly.MainModule.ModuleReferences.Add (moduleRef);

				var type = new TypeDefinition ("TestNamespace", "TestType", TypeAttributes.Public | TypeAttributes.Abstract | TypeAttributes.Sealed, assembly.MainModule.TypeSystem.Object);
				var method = new MethodDefinition (
					symbolName,
					MethodAttributes.Public | MethodAttributes.Static | MethodAttributes.PInvokeImpl | MethodAttributes.HideBySig,
					assembly.MainModule.TypeSystem.IntPtr) {
					PInvokeInfo = new PInvokeInfo (PInvokeAttributes.CallConvWinapi, symbolName, moduleRef),
				};
				type.Methods.Add (method);
				assembly.MainModule.Types.Add (type);
				if (extraPaddingBytes > 0)
					assembly.MainModule.Resources.Add (new EmbeddedResource ("padding", ManifestResourceAttributes.Private, new byte [extraPaddingBytes]));
				assembly.Write (path);
			}
			File.SetLastWriteTimeUtc (path, lastWriteTimeUtc);
		}

		[Test]
		public void DowngradedAssemblyWithOlderTimestampInvalidatesCache ()
		{
			var directory = Cache.CreateTemporaryDirectory ();
			var assemblyPath = Path.Combine (directory, "Dep.dll");
			var cacheDir = Path.Combine (directory, "cache");
			var nativeSymbolsFile = Path.Combine (directory, "surviving-native-symbols.txt");
			var classesFile = Path.Combine (directory, "surviving-classes.txt");

			var newerTimestamp = new DateTime (2026, 9, 16, 0, 0, 0, DateTimeKind.Utc);
			var olderTimestamp = new DateTime (2021, 3, 17, 0, 0, 0, DateTimeKind.Utc);

			// First build with a newer package version
			WriteAssemblyWithInternalPInvoke (assemblyPath, "xamarin_Dlfcn_V2Symbol_Native", newerTimestamp);
			var initialLength = new FileInfo (assemblyPath).Length;
			RunTask (assemblyPath, cacheDir, nativeSymbolsFile, classesFile);
			Assert.That (File.ReadAllLines (nativeSymbolsFile), Is.EqualTo (new [] { "V2Symbol" }), "First build symbols");

			// Second build with an unchanged assembly should hit the cache
			Engine.Logger.Clear ();
			RunTask (assemblyPath, cacheDir, nativeSymbolsFile, classesFile);
			Assert.That (File.ReadAllLines (nativeSymbolsFile), Is.EqualTo (new [] { "V2Symbol" }), "Cached build symbols");
			Assert.That (Engine.Logger.MessageEvents.Select (e => e.Message), Does.Contain ("Using cached internal symbols for Dep"), "Cache hit logged");

			// Downgrade the assembly to an older version with the same length and an older timestamp (older than the cache file)
			Engine.Logger.Clear ();
			WriteAssemblyWithInternalPInvoke (assemblyPath, "xamarin_Dlfcn_V1Symbol_Native", olderTimestamp);
			Assert.That (new FileInfo (assemblyPath).Length, Is.EqualTo (initialLength), "Same assembly length");
			RunTask (assemblyPath, cacheDir, nativeSymbolsFile, classesFile);
			Assert.That (File.ReadAllLines (nativeSymbolsFile), Is.EqualTo (new [] { "V1Symbol" }), "Same-length older-timestamp build symbols");
			Assert.That (Engine.Logger.MessageEvents.Select (e => e.Message), Does.Not.Contain ("Using cached internal symbols for Dep"), "Cache invalidated on older timestamp with same length");

			// Replace the assembly with a different-length version that has the same timestamp
			Engine.Logger.Clear ();
			WriteAssemblyWithInternalPInvoke (assemblyPath, "xamarin_Dlfcn_V1SymbolWithDifferentLength_Native", olderTimestamp, extraPaddingBytes: 1024);
			Assert.That (new FileInfo (assemblyPath).Length, Is.Not.EqualTo (initialLength), "Different assembly length");
			RunTask (assemblyPath, cacheDir, nativeSymbolsFile, classesFile);
			Assert.That (File.ReadAllLines (nativeSymbolsFile), Is.EqualTo (new [] { "V1SymbolWithDifferentLength" }), "Different-length same-timestamp build symbols");
			Assert.That (Engine.Logger.MessageEvents.Select (e => e.Message), Does.Not.Contain ("Using cached internal symbols for Dep"), "Cache invalidated on different length with same timestamp");
		}

		void RunTask (string assemblyPath, string cacheDir, string nativeSymbolsFile, string classesFile)
		{
			var task = CreateTask<CollectPostILTrimInformation> ();
			task.TrimmedAssemblies = [new TaskItem (assemblyPath)];
			task.CacheDirectory = cacheDir;
			task.SurvivingNativeSymbolsFile = nativeSymbolsFile;
			task.SurvivingClassesFile = classesFile;
			ExecuteTask (task);
		}
	}
}
