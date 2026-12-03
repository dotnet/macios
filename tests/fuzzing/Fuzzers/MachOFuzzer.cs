// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.IO;
using System.Linq;
using Xamarin.Bundler;

namespace Xamarin.Fuzzing;

// Fuzzes the Mach-O, fat file and static library ('ar' archive) readers in tools/common/MachO.cs.
//
// Problems found here are reliability bugs, not security bugs:
//
// * The readers only run in the developer's own build (the PrepareAssemblies, CollectUnresolvedNativeSymbols,
//   FilterStaticFrameworks and MergeAppBundles MSBuild tasks), on native libraries and frameworks the
//   developer chose to build with, usually from NuGet packages.
// * The input therefore never crosses a trust boundary: the same NuGet packages can already run arbitrary
//   code in the build (with MSBuild targets or tasks, for instance), with the same privileges.
// * The readers are fully managed code without any 'unsafe' code, so the worst a malformed file can do
//   is to make the build hang, crash, or use too much memory.
//
// These are still bugs worth fixing, which is why we fuzz.
public sealed class MachOFuzzer : IFuzzer {
	public static string Name => "macho";

	public static void FuzzTarget (ReadOnlySpan<byte> bytes)
	{
		FuzzSeeds.EnsureInitialized (Name);

		if (!IsSupportedInput (bytes))
			return;

		// The readers take a file path, so write the input to a file first.
		var path = Path.Combine (Path.GetTempPath (), $"macios-fuzzing-macho-{Environment.ProcessId}.bin");
		try {
			File.WriteAllBytes (path, bytes);

			IgnoreInvalidInput (() => MachO.Read (path).ToArray ());
			IgnoreInvalidInput (() => MachO.IsDynamicFramework (path));
			IgnoreInvalidInput (() => MachO.IsMergeableLibrary (path));
			IgnoreInvalidInput (() => MachO.IsStaticLibraryOrObjectFile (path, false, out _));
			IgnoreInvalidInput (() => StaticLibrary.GetUnresolvedSymbols (path));
			IgnoreInvalidInput (() => StaticLibrary.GetDefinedSymbols (path));
		} finally {
			File.Delete (path);
		}
	}

	// Only fuzz the file types the build tools pass to these readers.
	static bool IsSupportedInput (ReadOnlySpan<byte> bytes)
	{
		if (bytes.Length < 8)
			return false;

		// Check the 'ar' magic first, it's 8 bytes long.
		if (bytes.StartsWith ("!<arch>\n"u8))
			return true;

		var magic = BitConverter.ToUInt32 (bytes);
		switch (magic) {
		case 0xfeedface: // MH_MAGIC
		case 0xfeedfacf: // MH_MAGIC_64
		case 0xcafebabe: // FAT_MAGIC
		case 0xbebafeca: // FAT_CIGAM
			return true;
		default:
			return false;
		}
	}

	// These are the exceptions the readers use to reject invalid input.
	// Any other exception is a bug, and the fuzzer reports it as a crash.
	static void IgnoreInvalidInput (Action parse)
	{
		try {
			parse ();
		} catch (ProductException) {
		} catch (ArgumentException) {
		} catch (EndOfStreamException) {
		} catch (FormatException) {
		} catch (OverflowException) {
		}
	}
}
