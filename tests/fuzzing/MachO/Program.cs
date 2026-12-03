// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using SharpFuzz;
using Xamarin;
using Xamarin.Bundler;

static class Program {
	const int MaximumInputSize = 1 << 20;
	const uint MhMagic = 0xfeedface;
	const uint MhMagic64 = 0xfeedfacf;
	const uint FatMagic = 0xcafebabe;
	const uint FatCigam = 0xbebafeca;

	static int Main (string [] args)
	{
		if (args.Length == 2 && args [0] == "--write-seeds") {
			WriteSeeds (args [1]);
			return 0;
		}

		if (args.Length == 2 && args [0] == "--smoke") {
			Smoke (args [1]);
			return 0;
		}

		if (args.Length == 2 && args [0] == "--replay") {
			using var input = File.OpenRead (args [1]);
			Fuzz (input);
			return 0;
		}

		if (args.Length != 0) {
			Console.Error.WriteLine ("Usage: MachO.Fuzz [--write-seeds directory | --smoke directory | --replay file]");
			return 2;
		}

		Fuzzer.OutOfProcess.Run (Fuzz);
		return 0;
	}

	static void Fuzz (Stream input)
	{
		var tempDirectory = Environment.GetEnvironmentVariable ("MACIOS_MACHO_FUZZ_TEMP_DIR");
		if (string.IsNullOrEmpty (tempDirectory))
			tempDirectory = Path.GetTempPath ();
		Directory.CreateDirectory (tempDirectory);
		var inputPath = Path.Combine (tempDirectory, $"macios-macho-fuzz-{Environment.ProcessId}.bin");

		try {
			if (!WriteInput (input, inputPath))
				return;

			if (!IsSupportedInput (inputPath))
				return;

			IgnoreInvalidInput (() => MachO.Read (inputPath).ToArray ());
			IgnoreInvalidInput (() => MachO.IsDynamicFramework (inputPath));
			IgnoreInvalidInput (() => MachO.IsMergeableLibrary (inputPath));
			IgnoreInvalidInput (() => MachO.IsStaticLibraryOrObjectFile (inputPath, false, out _));
			IgnoreInvalidInput (() => StaticLibrary.GetUnresolvedSymbols (inputPath));
			IgnoreInvalidInput (() => StaticLibrary.GetDefinedSymbols (inputPath));
		} finally {
			if (File.Exists (inputPath))
				File.Delete (inputPath);
		}
	}

	static bool WriteInput (Stream input, string path)
	{
		var buffer = new byte [8192];
		var size = 0;
		var oversized = false;

		using var output = File.Create (path);
		int read;
		while ((read = input.Read (buffer, 0, buffer.Length)) > 0) {
			if (size + read > MaximumInputSize) {
				oversized = true;
				continue;
			}

			output.Write (buffer, 0, read);
			size += read;
		}

		return !oversized;
	}

	static bool IsSupportedInput (string path)
	{
		using var stream = File.OpenRead (path);
		if (stream.Length < 4)
			return false;

		using var reader = new BinaryReader (stream);
		var magic = reader.ReadUInt32 ();
		if (magic == MhMagic || magic == MhMagic64 || magic == FatMagic || magic == FatCigam)
			return true;

		stream.Position = 0;
		return StaticLibrary.IsStaticLibrary (reader);
	}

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

	static void WriteSeeds (string directory)
	{
		Directory.CreateDirectory (directory);
		var thin32 = CreateMachO32 ();
		var thin64 = CreateMachO64 ();

		File.WriteAllBytes (Path.Combine (directory, "thin-32-bit.bin"), thin32);
		File.WriteAllBytes (Path.Combine (directory, "thin-64-bit.bin"), thin64);
		File.WriteAllBytes (Path.Combine (directory, "fat-little-endian.bin"), CreateFatFile (thin64, bigEndian: false));
		File.WriteAllBytes (Path.Combine (directory, "fat-big-endian.bin"), CreateFatFile (thin64, bigEndian: true));
		File.WriteAllBytes (Path.Combine (directory, "archive-with-object.bin"), CreateArchive (thin64));
	}

	static void Smoke (string directory)
	{
		var seeds = Directory.GetFiles (directory).OrderBy (v => v, StringComparer.Ordinal).ToArray ();
		if (seeds.Length == 0)
			throw new InvalidOperationException ($"No seed files found in '{directory}'.");

		foreach (var seed in seeds) {
			var files = MachO.Read (seed).ToArray ();
			if (files.Length != 1)
				throw new InvalidOperationException ($"Expected one parsed Mach-O file in '{seed}', found {files.Length}.");

			_ = MachO.IsDynamicFramework (seed);
			_ = MachO.IsMergeableLibrary (seed);
			_ = MachO.IsStaticLibraryOrObjectFile (seed, false, out _);

			if (!IsFatFile (seed)) {
				_ = StaticLibrary.GetUnresolvedSymbols (seed);
				_ = StaticLibrary.GetDefinedSymbols (seed);
			}
		}

		Console.WriteLine ($"Parsed {seeds.Length} Mach-O/archive seed files successfully.");
	}

	static bool IsFatFile (string path)
	{
		using var reader = new BinaryReader (File.OpenRead (path));
		var magic = reader.ReadUInt32 ();
		return magic == FatMagic || magic == FatCigam;
	}

	static byte [] CreateMachO32 ()
	{
		using var stream = new MemoryStream ();
		using var writer = new BinaryWriter (stream);
		writer.Write (MhMagic);
		writer.Write (7);
		writer.Write (3);
		writer.Write (1);
		writer.Write (0);
		writer.Write (0);
		writer.Write (0);
		return stream.ToArray ();
	}

	static byte [] CreateMachO64 ()
	{
		using var stream = new MemoryStream ();
		using var writer = new BinaryWriter (stream);
		writer.Write (MhMagic64);
		writer.Write (0x01000007);
		writer.Write (3);
		writer.Write (6);
		writer.Write (0);
		writer.Write (0);
		writer.Write (0);
		writer.Write (0);
		return stream.ToArray ();
	}

	static byte [] CreateFatFile (byte [] machO, bool bigEndian)
	{
		using var stream = new MemoryStream ();
		using var writer = new BinaryWriter (stream);

		if (bigEndian) {
			WriteBigEndian (writer, FatMagic);
			WriteBigEndian (writer, 1);
			WriteBigEndian (writer, 0x01000007);
			WriteBigEndian (writer, 3);
			WriteBigEndian (writer, 28);
			WriteBigEndian (writer, (uint) machO.Length);
			WriteBigEndian (writer, 0);
		} else {
			writer.Write (FatMagic);
			writer.Write (1);
			writer.Write (0x01000007);
			writer.Write (3);
			writer.Write (28);
			writer.Write ((uint) machO.Length);
			writer.Write (0);
		}

		writer.Write (machO);
		return stream.ToArray ();
	}

	static void WriteBigEndian (BinaryWriter writer, uint value)
	{
		writer.Write ((byte) (value >> 24));
		writer.Write ((byte) (value >> 16));
		writer.Write ((byte) (value >> 8));
		writer.Write ((byte) value);
	}

	static byte [] CreateArchive (byte [] machO)
	{
		using var stream = new MemoryStream ();
		using var writer = new BinaryWriter (stream);
		writer.Write (Encoding.ASCII.GetBytes ("!<arch>\n"));
		WriteArchiveField (writer, "object.o/", 16);
		WriteArchiveField (writer, "0", 12);
		WriteArchiveField (writer, "0", 6);
		WriteArchiveField (writer, "0", 6);
		WriteArchiveField (writer, "100644", 8);
		WriteArchiveField (writer, machO.Length.ToString (CultureInfo.InvariantCulture), 10);
		writer.Write ((byte) 0x60);
		writer.Write ((byte) 0x0a);
		writer.Write (machO);
		if (machO.Length % 2 != 0)
			writer.Write ((byte) '\n');
		return stream.ToArray ();
	}

	static void WriteArchiveField (BinaryWriter writer, string value, int width)
	{
		var bytes = Encoding.ASCII.GetBytes (value);
		if (bytes.Length > width)
			throw new ArgumentException ($"Archive field '{value}' is too long.", nameof (value));

		writer.Write (bytes);
		for (var i = bytes.Length; i < width; i++)
			writer.Write ((byte) ' ');
	}
}
