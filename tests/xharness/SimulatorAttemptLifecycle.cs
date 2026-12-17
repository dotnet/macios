// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.DotNet.XHarness.Common.Execution;
using Microsoft.DotNet.XHarness.iOS.Shared.Listeners;

namespace Xharness {
	enum SimulatorAttemptOutcomeKind {
		Finished,
		TimedOut,
		LaunchTimedOut,
		StoppedWithResults,
		Aborted,
		StopFailed,
	}

	readonly record struct SimulatorStoppedProcess (ProcessExecutionResult Result, string? Failure);

	readonly record struct SimulatorAttemptOutcome (
		SimulatorAttemptOutcomeKind Kind,
		ProcessExecutionResult? Result = null,
		string? TestFailure = null,
		string? StopFailure = null,
		bool TimedOutWhileStopping = false);

	// Owns the launch and run deadlines until an attempt has either finished or been stopped.
	sealed class SimulatorAttemptLifecycle : IAsyncDisposable {
		enum FinishStatus {
			Finished,
			TimedOut,
			LaunchTimedOut,
		}

		readonly record struct CompletionSnapshot (bool ProcessCompleted, bool ProcessTimedOut, bool LauncherDoesNotWait, bool ListenerCompleted);

		readonly object gate = new ();
		readonly ISimpleListener listener;
		readonly CancellationToken launchTimeout;
		readonly CancellationToken reporterTimeout;
		readonly Action<Task<bool>> launchCallback;
		readonly CancellationTokenRegistration launchRegistration;
		readonly CancellationTokenRegistration reporterRegistration;
		readonly TaskCompletionSource<bool> stopLaunch = new (TaskCreationOptions.RunContinuationsAsynchronously);
		readonly TaskCompletionSource<bool> close = new (TaskCreationOptions.RunContinuationsAsynchronously);
		readonly TaskCompletionSource<bool> launchProcessed = new (TaskCreationOptions.RunContinuationsAsynchronously);
		readonly TaskCompletionSource<bool> reporterProcessed = new (TaskCreationOptions.RunContinuationsAsynchronously);
		readonly TaskCompletionSource<bool> runProcessed = new (TaskCreationOptions.RunContinuationsAsynchronously);
		readonly TaskCompletionSource<FinishStatus> finish = new (TaskCreationOptions.RunContinuationsAsynchronously);
		readonly Task connectionWatcher;
		CancellationTokenRegistration runRegistration;
		CancellationToken runTimeout;
		Task<ProcessExecutionResult>? execution;
		Func<bool>? launcherDoesNotWait;
		Task? executionWatcher;
		Task? listenerWatcher;
		CompletionSnapshot launchSnapshot;
		CompletionSnapshot reporterSnapshot;
		CompletionSnapshot runSnapshot;
		long eventOrder;
		long launchOrder;
		long runOrder;
		bool launchDeadlineProcessed;
		bool reporterDeadlineProcessed;
		bool runDeadlineProcessed;
		bool launchConnected;
		bool launchExpired;
		bool launchWatchClosed;
		bool stopping;
		bool closed;

		public SimulatorAttemptLifecycle (ISimpleListener listener, CancellationToken launchTimeout, CancellationToken reporterTimeout, Action<Task<bool>> launchCallback)
		{
			this.listener = listener;
			this.launchTimeout = launchTimeout;
			this.reporterTimeout = reporterTimeout;
			this.launchCallback = launchCallback;
			launchRegistration = launchTimeout.Register (OnLaunchTimeout);
			reporterRegistration = reporterTimeout.Register (OnReporterTimeout);
			connectionWatcher = WatchConnectionAsync ();
		}

		bool IsConnected () => listener.ConnectedTask.IsCompletedSuccessfully && listener.ConnectedTask.Result;

		CompletionSnapshot CaptureCompletion ()
		{
			var process = Volatile.Read (ref execution);
			if (process is null || !process.IsCompleted)
				return default;
			return new (
				true,
				process.IsCompletedSuccessfully && process.Result.TimedOut,
				process.IsCompletedSuccessfully && launcherDoesNotWait?.Invoke () == true,
				listener.CompletionTask.IsCompleted);
		}

		FinishStatus? GetCompletion (CompletionSnapshot snapshot)
		{
			if (!snapshot.ProcessCompleted)
				return null;
			if (snapshot.ProcessTimedOut)
				return FinishStatus.TimedOut;
			if (!snapshot.LauncherDoesNotWait)
				return FinishStatus.Finished;
			if (reporterDeadlineProcessed && (!reporterSnapshot.ProcessCompleted || !reporterSnapshot.ListenerCompleted))
				return FinishStatus.TimedOut;
			return snapshot.ListenerCompleted ? FinishStatus.Finished : null;
		}

		void ResolveLocked ()
		{
			if (closed || stopping || execution is null || finish.Task.IsCompleted)
				return;
			if ((runTimeout.IsCancellationRequested && !runDeadlineProcessed) ||
				(launchTimeout.IsCancellationRequested && !launchDeadlineProcessed && !launchConnected) ||
				(reporterTimeout.IsCancellationRequested && !reporterDeadlineProcessed))
				return;

			FinishStatus? result;
			if (runDeadlineProcessed && (!launchExpired || runOrder < launchOrder)) {
				result = GetCompletion (runSnapshot) ?? FinishStatus.TimedOut;
			} else if (launchExpired) {
				result = GetCompletion (launchSnapshot) ?? FinishStatus.LaunchTimedOut;
			} else {
				result = GetCompletion (CaptureCompletion ());
			}
			if (result is not null)
				finish.TrySetResult (result.Value);
		}

		void MarkConnectedLocked ()
		{
			if (launchConnected)
				return;
			launchConnected = true;
			try {
				launchCallback (Task.FromResult (true));
			} catch (Exception e) {
				finish.TrySetException (e);
			}
		}

		void OnLaunchTimeout ()
		{
			var order = Interlocked.Increment (ref eventOrder);
			var snapshot = CaptureCompletion ();
			var connected = IsConnected ();
			lock (gate) {
				launchDeadlineProcessed = true;
				launchOrder = order;
				launchSnapshot = snapshot;
				if (!closed) {
					if (!launchWatchClosed && connected)
						MarkConnectedLocked ();
					else if (!launchConnected && (!launchWatchClosed || stopping))
						launchExpired = true;
					ResolveLocked ();
				}
			}
			launchProcessed.TrySetResult (true);
		}

		void OnReporterTimeout ()
		{
			var snapshot = CaptureCompletion ();
			lock (gate) {
				reporterDeadlineProcessed = true;
				reporterSnapshot = snapshot;
				ResolveLocked ();
			}
			reporterProcessed.TrySetResult (true);
		}

		void OnRunTimeout ()
		{
			var order = Interlocked.Increment (ref eventOrder);
			var snapshot = CaptureCompletion ();
			lock (gate) {
				runDeadlineProcessed = true;
				runOrder = order;
				runSnapshot = snapshot;
				ResolveLocked ();
			}
			runProcessed.TrySetResult (true);
		}

		async Task WatchConnectionAsync ()
		{
			if (await Task.WhenAny (listener.ConnectedTask, stopLaunch.Task) != listener.ConnectedTask)
				return;
			lock (gate) {
				if (!closed && !launchWatchClosed && !launchTimeout.IsCancellationRequested && IsConnected ())
					MarkConnectedLocked ();
			}
		}

		async Task WatchCompletionAsync (Task task)
		{
			if (await Task.WhenAny (task, close.Task) != task)
				return;
			lock (gate)
				ResolveLocked ();
		}

		async Task StopWatchingLaunchAsync ()
		{
			while (true) {
				lock (gate) {
					if (!launchTimeout.IsCancellationRequested || launchDeadlineProcessed) {
						if (!launchExpired && !launchConnected && !launchTimeout.IsCancellationRequested && IsConnected ())
							MarkConnectedLocked ();
						launchWatchClosed = true;
						break;
					}
				}
				await launchProcessed.Task;
			}
			stopLaunch.TrySetResult (true);
			await connectionWatcher;
		}

		async Task WaitForExpiredDeadlinesAsync ()
		{
			while (true) {
				var pending = new List<Task> ();
				lock (gate) {
					if (launchTimeout.IsCancellationRequested && !launchDeadlineProcessed)
						pending.Add (launchProcessed.Task);
					if (reporterTimeout.IsCancellationRequested && !reporterDeadlineProcessed)
						pending.Add (reporterProcessed.Task);
					if (runTimeout.IsCancellationRequested && !runDeadlineProcessed)
						pending.Add (runProcessed.Task);
				}
				if (pending.Count == 0)
					return;
				await Task.WhenAll (pending);
			}
		}

		public async Task<SimulatorAttemptOutcome> RunAsync (
			Task<ProcessExecutionResult> execution,
			CancellationToken runTimeout,
			Func<bool> launcherDoesNotWait,
			Func<Task<string?>> startCrashDetection,
			Func<string?> getLogProgress,
			Func<string, Task> collectDiagnostics,
			Func<Task<SimulatorStoppedProcess>> stopApp,
			Func<(bool HasResults, string? Failure)> stopListener,
			Action<string, string> reportIgnoredCrash)
		{
			lock (gate) {
				this.launcherDoesNotWait = launcherDoesNotWait;
				Volatile.Write (ref this.execution, execution);
				this.runTimeout = runTimeout;
				runRegistration = runTimeout.Register (OnRunTimeout);
				ResolveLocked ();
			}
			executionWatcher = WatchCompletionAsync (execution);
			listenerWatcher = WatchCompletionAsync (listener.CompletionTask);
			var crash = startCrashDetection ();

			async Task<SimulatorAttemptOutcome> ReportFinishAsync ()
			{
				var status = await finish.Task;
				await StopWatchingLaunchAsync ();
				if (status == FinishStatus.LaunchTimedOut) {
					launchCallback (Task.FromResult (false));
					return new (SimulatorAttemptOutcomeKind.LaunchTimedOut);
				}
				if (status != FinishStatus.Finished)
					return new (SimulatorAttemptOutcomeKind.TimedOut);
				return new (SimulatorAttemptOutcomeKind.Finished, await execution);
			}

			string? GetProgress ()
			{
				lock (gate) {
					ResolveLocked ();
					if (finish.Task.IsCompleted || runTimeout.IsCancellationRequested ||
						(launchTimeout.IsCancellationRequested && !launchConnected) ||
						(launcherDoesNotWait () && reporterTimeout.IsCancellationRequested))
						return "finished or timed out";
					if (listener.CompletionTask.IsCompleted)
						return "completed";
				}
				return getLogProgress ();
			}

			if (await Task.WhenAny (finish.Task, crash) != crash)
				return await ReportFinishAsync ();
			var crashReport = await crash;
			if (crashReport is null)
				return await ReportFinishAsync ();

			var progress = await SimulatorAttemptController.GetProgressAfterDiagnosticsAsync (
				GetProgress, () => collectDiagnostics (crashReport));
			if (progress is null) {
				progress = GetProgress ();
				lock (gate) {
					ResolveLocked ();
					if (progress is null && (finish.Task.IsCompleted || runTimeout.IsCancellationRequested ||
						(launchTimeout.IsCancellationRequested && !launchConnected) ||
						(launcherDoesNotWait () && reporterTimeout.IsCancellationRequested) ||
						listener.CompletionTask.IsCompleted))
						progress = "finished or timed out";
					if (progress is null)
						stopping = true;
				}
			}
			if (progress is not null) {
				reportIgnoredCrash (crashReport, progress);
				return await ReportFinishAsync ();
			}

			var stopped = await stopApp ();
			await StopWatchingLaunchAsync ();
			var listenerCompletedBeforeStop = listener.CompletionTask.IsCompleted;
			var (hasResults, failure) = stopListener ();
			await WaitForExpiredDeadlinesAsync ();
			bool timedOut;
			bool launchTimedOut;
			lock (gate) {
				launchTimedOut = launchTimeout.IsCancellationRequested && !launchConnected;
				timedOut = runTimeout.IsCancellationRequested || launchTimedOut ||
					(execution.IsCompletedSuccessfully && execution.Result.TimedOut) ||
					(launcherDoesNotWait () && reporterTimeout.IsCancellationRequested &&
						(!reporterSnapshot.ProcessCompleted || !reporterSnapshot.ListenerCompleted || !listenerCompletedBeforeStop));
			}
			if (launchTimedOut)
				launchCallback (Task.FromResult (false));

			if (stopped.Failure is not null)
				return new (SimulatorAttemptOutcomeKind.StopFailed, stopped.Result, failure, stopped.Failure, timedOut);
			if (timedOut)
				return new (SimulatorAttemptOutcomeKind.TimedOut, TestFailure: failure);
			if (hasResults)
				return new (SimulatorAttemptOutcomeKind.StoppedWithResults, stopped.Result, failure);
			return new (SimulatorAttemptOutcomeKind.Aborted);
		}

		public async ValueTask DisposeAsync ()
		{
			lock (gate) {
				closed = true;
				launchWatchClosed = true;
			}
			stopLaunch.TrySetResult (true);
			close.TrySetResult (true);
			await Task.WhenAll (connectionWatcher, executionWatcher ?? Task.CompletedTask, listenerWatcher ?? Task.CompletedTask);
			launchRegistration.Dispose ();
			reporterRegistration.Dispose ();
			runRegistration.Dispose ();
		}
	}
}
