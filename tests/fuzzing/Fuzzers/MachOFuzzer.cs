// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.IO;
using System.Linq;
using Xamarin.Bundler;

namespace Xamarin.Fuzzing;

// Fuzzes the Mach-O, fat file and static library ('ar' archive) readers in tools/common/MachO.cs.
//
// The current build-task callers parse native files selected as project inputs. Findings are normally
// build reliability bugs, but triage each one against its caller and input source:
//
// * These readers are used during a developer's build by tasks such as PrepareAssemblies,
//   CollectUnresolvedNativeSymbols, FilterStaticFrameworks and MergeAppBundles.
// * They do not currently process network input or cross a privilege boundary. If a caller changes to
//   process lower-trust input, reassess the security impact.
// * The readers are fully managed code without any 'unsafe' code, so malformed files can make the build
//   hang, crash, or use too much memory.
//
// These are still bugs worth fixing, which is why we fuzz.
public sealed class MachOFuzzer : IFuzzer {
	public static string Name => "macho";

	public static void FuzzTarget (ReadOnlySpan<byte> bytes)
	{
		FuzzSeeds.EnsureInitialized (Name);

		if (!IsSupportedInput (bytes, out var symbolReadersOnly))
			return;

		// The readers take a file path, so write the input to a file first.
		var path = Path.Combine (Path.GetTempPath (), $"macios-fuzzing-macho-{Guid.NewGuid ():N}.bin");
		var inputFileCreated = false;
		try {
			using (var stream = new FileStream (path, FileMode.CreateNew, FileAccess.Write, FileShare.None)) {
				inputFileCreated = true;
				stream.Write (bytes);
			}

			if (!symbolReadersOnly) {
				IgnoreInvalidInput (() => MachO.Read (path).ToArray ());
				IgnoreInvalidInput (() => MachO.IsDynamicFramework (path));
				IgnoreInvalidInput (() => MachO.IsMergeableLibrary (path));
				IgnoreInvalidInput (() => MachO.IsStaticLibraryOrObjectFile (path, false, out _));
			}
			IgnoreInvalidInput (() => StaticLibrary.GetUnresolvedSymbols (path));
			IgnoreInvalidInput (() => StaticLibrary.GetDefinedSymbols (path));
		} finally {
			if (inputFileCreated)
				File.Delete (path);
		}
	}

	// Only fuzz the file types the build tools pass to these readers.
	static bool IsSupportedInput (ReadOnlySpan<byte> bytes, out bool symbolReadersOnly)
	{
		symbolReadersOnly = false;
		if (bytes.Length < 8)
			return false;

		// Check the 'ar' magic first, it's 8 bytes long.
		if (bytes.StartsWith ("!<arch>\n"u8))
			return true;

		var magic = BitConverter.ToUInt32 (bytes);
		switch (magic) {
		case 0xcefaedfe: // MH_CIGAM
		case 0xcffaedfe: // MH_CIGAM_64
			symbolReadersOnly = true;
			return true;
		case 0xfeedface: // MH_MAGIC
		case 0xfeedfacf: // MH_MAGIC_64
		case 0xcafebabe: // FAT_MAGIC
		case 0xbebafeca: // FAT_CIGAM
		case 0xcafebabf: // FAT_MAGIC_64
		case 0xbfbafeca: // FAT_CIGAM_64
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
		} catch (InvalidDataException) {
		} catch (FormatException) {
		} catch (OverflowException) {
		}
	}
}
