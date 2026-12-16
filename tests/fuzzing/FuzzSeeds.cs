// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.IO;
using System.Threading;

namespace Xamarin.Fuzzing;

// Copies the seeds in this repository (seeds/<fuzzer name>/) into the corpus directory OneFuzz
// watches (task_inputs_0), so that new seeds reach the cloud corpus without any manual steps.
//
// This must be called from FuzzTarget, not from a module initializer: running it while the
// OneFuzz worker loads the assembly crashes the worker.
static class FuzzSeeds {
	static int initialized;

	public static void EnsureInitialized (string fuzzerName)
	{
		if (Interlocked.Exchange (ref initialized, 1) != 0)
			return;

		var inputsDirectory = Path.Combine (Environment.CurrentDirectory, "task_inputs_0");
		if (!Directory.Exists (inputsDirectory))
			return;

		// OneFuzz loads this assembly into its own host, so AppContext.BaseDirectory isn't the drop directory.
		var assemblyDirectory = Path.GetDirectoryName (typeof (FuzzSeeds).Assembly.Location);
		if (string.IsNullOrEmpty (assemblyDirectory))
			return;

		var seedsDirectory = Path.Combine (assemblyDirectory, "seeds", fuzzerName);
		if (!Directory.Exists (seedsDirectory))
			return;

		foreach (var seedFile in Directory.GetFiles (seedsDirectory)) {
			// Copy to a temporary file first, so that the fuzzer never sees a partially written seed.
			var tempFile = Path.Combine (Environment.CurrentDirectory, $".seed-{Guid.NewGuid ():N}.tmp");
			var tempFileCreated = false;
			try {
				using (var source = File.OpenRead (seedFile))
				using (var destination = new FileStream (tempFile, FileMode.CreateNew, FileAccess.Write, FileShare.None)) {
					tempFileCreated = true;
					source.CopyTo (destination);
				}
				File.Move (tempFile, Path.Combine (inputsDirectory, Path.GetFileName (seedFile)), true);
			} finally {
				if (tempFileCreated)
					File.Delete (tempFile);
			}
		}
	}
}
