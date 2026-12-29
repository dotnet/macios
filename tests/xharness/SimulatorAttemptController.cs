// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.DotNet.XHarness.Common.Logging;

namespace Xharness {
	enum SimulatorRetryReason {
		None,
		SpringBoardCrash,
		UnresponsiveSimulatorService,
	}

	// Decides whether a simulator test run should be launched again after a launch-time failure.
	// There's at most one relaunch, and only if the first attempt hasn't reported any test results.
	public static class SimulatorAttemptController {
		public const int MaxAttempts = 2;

		// Checks whether any of the logs (the test log, or the app's stdout/stderr) shows a failed test or the final summary.
		// An attempt with such results is never ended early. This doesn't protect results the app hasn't written yet:
		// with wrapped XML output (used on CI) the test log only gets results at the end of the run, so only the
		// app's console output (written to stderr through NSLog) shows failures while the tests are running.
		public static bool HasTestResults (ILog log, out string? failure, params string? [] logPaths)
		{
			failure = null;
			var hasResults = false;
			foreach (var path in logPaths) {
				if (path is null || !File.Exists (path))
					continue;

				try {
					using var stream = new FileStream (path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
					using var reader = new StreamReader (stream);
					string? line;
					while ((line = reader.ReadLine ()) is not null) {
						if (line.Contains ("[FAIL]", StringComparison.Ordinal)) {
							failure = line;
							return true;
						}
						if (line.Contains ("Tests run:", StringComparison.Ordinal) || line.Contains ("<test-run ", StringComparison.Ordinal))
							hasResults = true;
					}
				} catch (Exception e) when (e is IOException || e is UnauthorizedAccessException) {
					log.WriteLine ($"Could not check test results in '{path}': {e.Message}");
					hasResults = true;
				}
			}
			return hasResults;
		}

		public static async Task<string?> GetProgressAfterDiagnosticsAsync (Func<string?> getProgress, Func<Task> collectDiagnostics)
		{
			var progress = getProgress ();
			if (progress is not null)
				return progress;
			await collectDiagnostics ();
			return getProgress ();
		}

		internal static async Task<(TState Final, SimulatorRetryReason Reason, int Attempts)> RunAsync<TState> (
			Func<int, Task<(TState State, SimulatorRetryReason Reason)>> runAttempt,
			Func<int, TState, SimulatorRetryReason, Task> discardAttempt,
			ILog log)
		{
			for (var attempt = 1; ; attempt++) {
				var (state, reason) = await runAttempt (attempt);
				if (reason == SimulatorRetryReason.None || attempt == MaxAttempts)
					return (state, reason, attempt);

				log.WriteLine ($"Launching the app again after {Describe (reason)} (attempt {attempt + 1} of {MaxAttempts}).");
				await discardAttempt (attempt, state, reason);
			}
		}

		internal static string Describe (SimulatorRetryReason reason)
			=> reason == SimulatorRetryReason.SpringBoardCrash ? "a launch-time SpringBoard crash" : "CoreSimulatorService stopped responding";
	}
}
