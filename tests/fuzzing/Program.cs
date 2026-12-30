// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using SharpFuzz;

namespace Xamarin.Fuzzing;

static class Program {
	static readonly FuzzerDescriptor [] fuzzers = [
		FuzzerDescriptor.Create<MachOFuzzer> (),
	];

	// The assemblies with the code we fuzz. The fuzzer instruments these to collect code coverage.
	static readonly string [] targetAssemblies = [
		"assembly-preparer.dll",
	];

	// Instrumentation and the libFuzzer runner come from the OneFuzz worker, so the drop must not include
	// SharpFuzz itself (or its dependencies): having two copies of SharpFuzz crashes the worker.
	static readonly string [] excludedAssemblies = [
		"SharpFuzz.dll",
		"SharpFuzz.Common.dll",
		"dnlib.dll",
	];

	const int TimeoutInSeconds = 30;

	static int Main (string [] args)
	{
		switch (args) {
		case ["--prepare", var dropDirectory, var seedsDirectory]:
			Prepare (dropDirectory, seedsDirectory);
			return 0;
		case ["--instrument"]:
			Instrument ();
			return 0;
		case [var fuzzerName, .. var rest] when rest.Length <= 1:
			var fuzzer = fuzzers.FirstOrDefault (f => string.Equals (f.Name, fuzzerName, StringComparison.OrdinalIgnoreCase));
			if (fuzzer is null) {
				Console.Error.WriteLine ($"Unknown fuzzer: '{fuzzerName}'.");
				PrintUsage ();
				return 1;
			}
			Run (fuzzer, rest.FirstOrDefault ());
			return 0;
		default:
			PrintUsage ();
			return 1;
		}
	}

	static void PrintUsage ()
	{
		Console.Error.WriteLine ("Usage:");
		Console.Error.WriteLine ("  macios-fuzzing <fuzzer> [input file or directory]");
		Console.Error.WriteLine ("      Runs the fuzzer with the given inputs (without instrumentation), or under libFuzzer if no inputs are given.");
		Console.Error.WriteLine ("  macios-fuzzing --prepare <directory> <seed directory>");
		Console.Error.WriteLine ("      Creates the drop to submit to OneFuzz.");
		Console.Error.WriteLine ("  macios-fuzzing --instrument");
		Console.Error.WriteLine ("      Creates an instrumented copy of the build output in a temporary directory.");
		Console.Error.WriteLine ();
		Console.Error.WriteLine ("Fuzzers:");
		foreach (var fuzzer in fuzzers)
			Console.Error.WriteLine ($"  {fuzzer.Name}");
	}

	static void Run (FuzzerDescriptor fuzzer, string? inputPath)
	{
		if (string.IsNullOrEmpty (inputPath)) {
			Fuzzer.LibFuzzer.Run (bytes => fuzzer.Target (bytes));
			return;
		}

		var files = Directory.Exists (inputPath) ? Directory.GetFiles (inputPath) : [inputPath];
		foreach (var file in files.Order (StringComparer.Ordinal)) {
			Console.WriteLine ($"Running {fuzzer.Name} with {file}");
			fuzzer.Target (File.ReadAllBytes (file));
		}
	}

	static void Instrument ()
	{
		var sourceDirectory = ResolvePath (AppContext.BaseDirectory);
		EnsureNoSymbolicLinks (sourceDirectory);
		var outputDirectory = Directory.CreateTempSubdirectory ("macios-fuzzing-");
		string? resolvedOutputDirectory = null;
		try {
			resolvedOutputDirectory = ResolvePath (outputDirectory.FullName);
			if (IsSameOrChildDirectory (sourceDirectory, resolvedOutputDirectory))
				throw new IOException ("The temporary directory for instrumentation is inside the build output directory.");

			CopyDirectory (sourceDirectory, resolvedOutputDirectory);
			foreach (var assembly in targetAssemblies)
				Fuzzer.Instrument (Path.Combine (resolvedOutputDirectory, assembly), _ => true, Options.Value);
			Console.WriteLine (resolvedOutputDirectory);
		} catch {
			if (resolvedOutputDirectory is null)
				outputDirectory.Delete (true);
			else
				Directory.Delete (resolvedOutputDirectory, true);
			throw;
		}
	}

	static string ResolvePath (string path)
	{
		if (!Path.IsPathRooted (path))
			path = Path.Combine (Environment.CurrentDirectory, path);
		path = Path.TrimEndingDirectorySeparator (path);
		if (OperatingSystem.IsMacOS () || OperatingSystem.IsLinux ()) {
			var isMacOS = OperatingSystem.IsMacOS ();
			var resolvedPointer = isMacOS ? RealPathMacOS (path, IntPtr.Zero) : RealPathLinux (path, IntPtr.Zero);
			if (resolvedPointer != IntPtr.Zero) {
				try {
					return Marshal.PtrToStringUTF8 (resolvedPointer) ?? throw new IOException ($"Could not resolve path '{path}'.");
				} finally {
					if (isMacOS)
						FreeMacOS (resolvedPointer);
					else
						FreeLinux (resolvedPointer);
				}
			}

			var error = Marshal.GetLastPInvokeError ();
			if (error != 2)
				throw new IOException ($"Could not resolve path '{path}'.", new Win32Exception (error));
			var parent = Path.GetDirectoryName (path);
			if (string.IsNullOrEmpty (parent) || string.Equals (parent, path, StringComparison.Ordinal))
				throw new IOException ($"Could not resolve path '{path}'.", new Win32Exception (error));
			return Path.GetFullPath (Path.Combine (ResolvePath (parent), Path.GetFileName (path)));
		}

		return ResolveWindowsPath (Path.GetFullPath (path));
	}

	static string ResolveWindowsPath (string path)
	{
		var root = Path.GetPathRoot (path) ?? throw new ArgumentException ($"The path '{path}' has no root.", nameof (path));
		var resolvedPath = root;
		foreach (var component in path [root.Length..].Split (Path.DirectorySeparatorChar, StringSplitOptions.RemoveEmptyEntries)) {
			resolvedPath = Path.Combine (resolvedPath, component);
			var directory = new DirectoryInfo (resolvedPath);
			if (directory.Exists) {
				var target = directory.ResolveLinkTarget (true);
				if (target is not null)
					resolvedPath = target.FullName;
			}
		}
		resolvedPath = Path.GetFullPath (resolvedPath);
		var comparison = OperatingSystem.IsWindows () || OperatingSystem.IsMacOS () ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
		if (!string.Equals (path, resolvedPath, comparison))
			return ResolvePath (resolvedPath);
		return resolvedPath;
	}

	static bool IsSameOrChildDirectory (string parentDirectory, string path)
	{
		var comparison = OperatingSystem.IsWindows () || OperatingSystem.IsMacOS () ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
		var parentPrefix = Path.EndsInDirectorySeparator (parentDirectory) ? parentDirectory : parentDirectory + Path.DirectorySeparatorChar;
		return string.Equals (parentDirectory, path, comparison) || path.StartsWith (parentPrefix, comparison);
	}

	static bool ContainsParentDirectoryComponent (string path)
	{
		return path.Split ([Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar], StringSplitOptions.RemoveEmptyEntries)
			.Any (component => component == "..");
	}

	static string TrimEndingDirectorySeparators (string path)
	{
		while (true) {
			var trimmedPath = Path.TrimEndingDirectorySeparator (path);
			if (string.Equals (trimmedPath, path, StringComparison.Ordinal))
				return path;
			path = trimmedPath;
		}
	}

	static void EnsureNoSymbolicLinks (string directoryPath)
	{
		var directory = new DirectoryInfo (directoryPath);
		if (directory.LinkTarget is not null)
			throw new IOException ($"The directory contains a symbolic link: '{directoryPath}'.");

		foreach (var entry in directory.EnumerateFileSystemInfos ()) {
			EnsureNoSymbolicLink (entry);
			if (entry is DirectoryInfo subdirectory)
				EnsureNoSymbolicLinks (subdirectory.FullName);
		}
	}

	static void EnsureNoSymbolicLink (FileSystemInfo entry)
	{
		if (entry.LinkTarget is not null)
			throw new IOException ($"The path contains a symbolic link: '{entry.FullName}'.");
	}

	// Creates the drop for OneFuzz. We only fuzz on Linux: the code we fuzz is platform-independent managed code.
	static void Prepare (string dropDirectory, string seedsDirectory)
	{
		dropDirectory = TrimEndingDirectorySeparators (dropDirectory);
		if (ContainsParentDirectoryComponent (dropDirectory))
			throw new ArgumentException ("The drop directory path must not contain '..'.", nameof (dropDirectory));
		if (ContainsParentDirectoryComponent (seedsDirectory))
			throw new ArgumentException ("The seed directory path must not contain '..'.", nameof (seedsDirectory));

		var buildDirectory = ResolvePath (AppContext.BaseDirectory);
		seedsDirectory = TrimEndingDirectorySeparators (seedsDirectory);
		var seedsDirectoryInfo = new DirectoryInfo (seedsDirectory);
		EnsureNoSymbolicLink (seedsDirectoryInfo);
		if (!seedsDirectoryInfo.Exists)
			throw new DirectoryNotFoundException ($"The seed directory does not exist: '{seedsDirectory}'.");
		seedsDirectory = ResolvePath (seedsDirectory);
		dropDirectory = ResolvePath (dropDirectory);
		if (IsSameOrChildDirectory (buildDirectory, dropDirectory))
			throw new ArgumentException ("The drop directory must be outside the build output directory.", nameof (dropDirectory));
		if (IsSameOrChildDirectory (seedsDirectory, dropDirectory))
			throw new ArgumentException ("The drop directory must be outside the seed directory.", nameof (dropDirectory));
		if (Directory.Exists (dropDirectory) || File.Exists (dropDirectory))
			throw new IOException ($"The drop directory already exists: '{dropDirectory}'.");
		EnsureNoSymbolicLinks (seedsDirectory);

		var parentDirectory = Path.GetDirectoryName (dropDirectory) ?? throw new ArgumentException ("The drop directory must have a parent directory.", nameof (dropDirectory));
		Directory.CreateDirectory (parentDirectory);
		var stagedDrop = Path.Combine (parentDirectory, $".{Path.GetFileName (dropDirectory)}-{Guid.NewGuid ():N}");
		Directory.CreateDirectory (stagedDrop);
		try {
			foreach (var file in Directory.GetFiles (buildDirectory, "*.dll")) {
				var name = Path.GetFileName (file);
				if (excludedAssemblies.Contains (name))
					continue;
				EnsureNoSymbolicLink (new FileInfo (file));
				File.Copy (file, Path.Combine (stagedDrop, name));
				var pdb = Path.ChangeExtension (file, ".pdb");
				EnsureNoSymbolicLink (new FileInfo (pdb));
				if (File.Exists (pdb))
					File.Copy (pdb, Path.Combine (stagedDrop, Path.GetFileName (pdb)));
			}
			CopyDirectory (seedsDirectory, Path.Combine (stagedDrop, "seeds"));

			var entries = new JsonArray ();
			foreach (var fuzzer in fuzzers)
				entries.Add (CreateOneFuzzEntry (fuzzer));

			var config = new JsonObject {
				["ConfigVersion"] = 3,
				["Entries"] = entries,
			};
			File.WriteAllText (Path.Combine (stagedDrop, "OneFuzzConfig.json"), config.ToJsonString (new JsonSerializerOptions { WriteIndented = true }));
			Directory.Move (stagedDrop, dropDirectory);
		} catch {
			Directory.Delete (stagedDrop, true);
			throw;
		}

		Console.WriteLine ($"Created the OneFuzz drop in {dropDirectory}");
	}

	static JsonObject CreateOneFuzzEntry (FuzzerDescriptor fuzzer)
	{
		return new JsonObject {
			["JobNotificationEmail"] = "dotnet-maui-eng@microsoft.com",
			["Skip"] = false,
			["Fuzzer"] = new JsonObject {
				["$type"] = "libfuzzerDotNet",
				["Dll"] = Path.GetFileName (typeof (Program).Assembly.Location),
				["Class"] = fuzzer.Type.FullName,
				["Method"] = nameof (IFuzzer.FuzzTarget),
				["FuzzingTargetBinaries"] = new JsonArray (targetAssemblies.Select (v => (JsonNode) v).ToArray ()),
			},
			["FuzzerTimeoutInSeconds"] = TimeoutInSeconds,
			["MinAvailableMemoryMB"] = 100,
			["OneFuzzJobs"] = new JsonArray (
				new JsonObject {
					["ProjectName"] = "macios",
					["TargetName"] = $"{fuzzer.Name}-linux-x64",
					["TargetOptions"] = new JsonArray ($"-timeout={TimeoutInSeconds}"),
					["FuzzingTargetOptions"] = new JsonArray ($"-timeout={TimeoutInSeconds}"),
				}),
			["JobDependencies"] = new JsonArray ("./*"),
			["PreservePathsJobDependencies"] = new JsonArray ("./seeds/**/*"),
			// https://devdiv.visualstudio.com/DevDiv/_workitems/edit/3082346
			["SdlWorkItemId"] = 3082346,
			// OneFuzz files a bug for every distinct crash. If the same crash happens again, it updates
			// the existing bug instead (and re-activates it, unless it was closed as "Won't Fix").
			["AdoTemplate"] = new JsonObject {
				["Org"] = "devdiv",
				["Project"] = "DevDiv",
				["AssignedTo"] = "rokvin@microsoft.com",
				["AreaPath"] = @"DevDiv\.NET MAUI\iOS and Mac",
				["IterationPath"] = "DevDiv",
				["AdoFields"] = new JsonObject {
					["System.Tags"] = "macios; fuzzing",
					["System.Title"] = "[{{ job.project }} {{ job.name }}]: {{ report.crash_site }}",
					// Use the full call stack to detect duplicates: the minimized stack is empty for .NET crashes.
					["Microsoft.DevDiv.Custom01"] = "{{ job.name }}-{{ report.call_stack_sha256 }}",
					["Microsoft.DevDiv.HitCount"] = "1",
				},
				["UniqueFields"] = new JsonArray ("Microsoft.DevDiv.Custom01"),
				["OnDuplicate"] = new JsonObject {
					["Increment"] = new JsonArray ("Microsoft.DevDiv.HitCount"),
					["SetState"] = new JsonObject {
						["Resolved"] = "Active",
						["Closed"] = "Active",
					},
					// This must not be empty, otherwise OneFuzz doesn't comment on duplicate bugs.
					["Unless"] = new JsonArray (
						new JsonObject {
							["System.State"] = "Closed",
							["System.Reason"] = "Wont Fix",
						}),
				},
			},
		};
	}

	static void CopyDirectory (string sourceDirectory, string destinationDirectory)
	{
		Directory.CreateDirectory (destinationDirectory);

		foreach (var file in Directory.GetFiles (sourceDirectory))
			File.Copy (file, Path.Combine (destinationDirectory, Path.GetFileName (file)), true);

		foreach (var subDirectory in Directory.GetDirectories (sourceDirectory))
			CopyDirectory (subDirectory, Path.Combine (destinationDirectory, Path.GetFileName (subDirectory)));
	}

	[DllImport ("libSystem.B.dylib", EntryPoint = "realpath", SetLastError = true)]
	static extern IntPtr RealPathMacOS ([MarshalAs (UnmanagedType.LPUTF8Str)] string path, IntPtr resolvedPath);

	[DllImport ("libSystem.B.dylib", EntryPoint = "free")]
	static extern void FreeMacOS (IntPtr pointer);

	[DllImport ("libc.so.6", EntryPoint = "realpath", SetLastError = true)]
	static extern IntPtr RealPathLinux ([MarshalAs (UnmanagedType.LPUTF8Str)] string path, IntPtr resolvedPath);

	[DllImport ("libc.so.6", EntryPoint = "free")]
	static extern void FreeLinux (IntPtr pointer);
}
