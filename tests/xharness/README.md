# HTML reports

Static HTML reports omit ignored tests and test variations. They still include
logs and failure details for selected tests. In web server mode
(`--jenkins:server`), ignored tests stay visible so you can select and run them.

# Hung test diagnostics

The timeout covers the whole test run. It is not an inactivity timeout.
When a test app times out (iOS or tvOS simulator, macOS, or Mac Catalyst),
xharness collects diagnostics before stopping the app. The run still fails
as a timeout. Simulator launch timeouts also trigger collection before mlaunch
is cancelled.

The test's report includes:

- `hang-diagnostics-<pid>.log`: the app's PID, parent PID, process state,
  elapsed time, and diagnostic command results.
- `native-stacks-<pid>.txt`: a three-second macOS `sample` call graph.
- `managed-stacks-<pid>.txt`: `dotnet-stack report` output when the tool is on
  `PATH`. This requires a CoreCLR app with diagnostics enabled. Host apps
  (macOS and Mac Catalyst) use host diagnostic sockets. Simulator containers
  may use separate sockets that the host tool cannot find. NativeAOT cannot
  use this tool.
- `simulator-lifecycle.log`: SpringBoard messages from that simulator, and
  RunningBoard messages that mention the app's bundle identifier, for the
  length of the test timeout.
- New crash reports, including SpringBoard crash reports. The execution log
  lists any SpringBoard crash reports it found.

Each diagnostic command can run for up to 15 seconds. After the timeout,
xharness allows three more minutes for diagnostics and cleanup; the test itself
does not get more time. Missing tools, permission failures, and failed commands
are logged.

For simulator runs, xharness records the app's PID and start time when its
launch output arrives. For macOS and Mac Catalyst, it uses the process it
started. It checks the executable name and exact start time before collection,
then checks the same process again before sending signals. It does not search
for or kill processes by name. After collection,
it sends `SIGABRT`, then `SIGCONT` so a stopped app can handle the abort.
If the app does not exit within five seconds, it sends `SIGKILL`.

Crash reports depend on the OS and the app's signal handling. If the app does
not exit after `SIGABRT` (CoreCLR apps may not), xharness sends `SIGKILL`, which
does not produce a crash report. If the app exits, xharness polls for up to
30 seconds for a readable report with that PID before collecting crash reports.
This prevents an earlier, unrelated crash from ending the wait too soon.
Native samples do not guarantee managed method names. On physical devices,
xharness collects crash reports, but these tools cannot inspect the app process.

# Recovering from a simulator hang

Xharness enables verbose logging on the first run for each simulator and leaves
it on for later runs. If simulator preparation erases the device, xharness enables
logging again on the next run. When enabling verbose logging, xharness waits for
`simctl` to report `Shutdown` so the next boot picks up the change. If a setup
command times out or the simulator doesn't finish shutting down, xharness
collects three-second `sample` call graphs in `simulator-stacks-*.txt`.
These include CoreSimulatorService and any hung `simctl` or `mlaunch` process
that xharness can still inspect. On CI, it stops the service and retries setup
once. The next simulator command starts the service again.

If a test times out and `mlaunch` is still running without any sign that
the app started, xharness checks whether `simctl` responds. If that
check times out, it collects the same diagnostics and, on CI, restarts the
service and retries the launch once. This shares the retry limit with the
SpringBoard recovery below. A timeout after the app starts isn't retried.

If a sample shows that CoreSimulator is stuck in the GPU driver, xharness
skips the restart and fails the remaining simulator tasks immediately. On CI
it also attempts one system-wide `spindump` per xharness run, using
passwordless `sudo`, to capture kernel stacks in `simulator-spindump-*.txt`.

# Relaunching after a SpringBoard crash

Sometimes SpringBoard crashes in the simulator right after xharness launches
the test app. The app then stops making progress, and the test run eventually
times out. The crash is a `SIGABRT` from `NSAssertionHandler` in
`-[RBSAssertion dealloc]`, called while PosterUIFoundation (or PaperBoardUI)
takes a wallpaper snapshot.

While a simulator test app runs, xharness checks
`~/Library/Logs/DiagnosticReports` every five seconds for new SpringBoard
crash reports. A report triggers a relaunch only if all of these are true:

- Its `coalitionName` is `com.apple.CoreSimulator.SimDevice.<UDID>` for the
  simulator running the test.
- Its `captureTime` is no earlier than the start of the launch (with two
  seconds of tolerance), and no later than 60 seconds after it. On CI,
  this crash happened 17-24 seconds after mlaunch started. The header's
  `timestamp` isn't used, because it can be much later than the crash.
- The crashed thread has the frames listed above, in that order.
- The test run hasn't finished or timed out, and none of the test log, the
  app's standard output, or its standard error has a `[FAIL]`, `Tests run:`,
  or XML result yet.

The result check runs again after collecting diagnostics and after stopping
the app. If results arrive while stopping the app, xharness reports that
attempt instead of relaunching. A complete result in the test log is reported
as-is. If the run did not finish and a failure was printed, xharness reports
that failure and notes that the run was interrupted. A timeout while collecting
diagnostics or stopping the app also prevents a relaunch. If mlaunch exits
before the app (`MT1111`), xharness keeps looking for the crash until the
listener finishes or the run times out.

xharness stops looking for crash reports two minutes after the launch (the
60-second window, plus up to 60 seconds for the report to be written; on CI,
reports were written up to 39 seconds after the crash). Diagnostic collection
and stopping the app can take longer.

In the wrapped XML mode used on CI, the app sends its results to the test
log only at the end of the run. The app's console output goes to standard
error (through `NSLog`) and shows each failed test as it finishes, so a
failure that was already printed stops the relaunch. The tests that the first
attempt ran before it was stopped run again in the second attempt, and only
the second attempt's results are reported. So a test that fails every time
is still reported, but an intermittent failure in the first attempt that
hadn't been printed yet can be hidden.

When a relaunch is triggered, xharness saves the SpringBoard and app
lifecycle messages to `simulator-lifecycle-springboard.log`, stops the app,
and launches it once more on the same (still booted) simulator, with a new
listener and new logs. The first attempt's test log, standard output and
standard error stay in the test's report, along with its `simulator-run` log,
with "(attempt 1, ended after a launch-time SpringBoard crash)" added to their descriptions.
Its crash reports are also kept. Each attempt's launch output is written to
its own `simulator-run` log and mirrored to the execution log. The relaunch is
noted in the execution log and test summary. The second attempt's result is
reported as usual. These early stops collect lifecycle messages and crash
reports, not app stacks; stack collection still runs on normal timeouts as
described above.

If stopping the launch process or terminating the app fails, xharness does
not relaunch it. It keeps the diagnostics and reports a harness failure.
If the app is already gone, xharness only relaunches it when the launch
process reported its PID; otherwise the launch may still be in progress.

If the same crash happens in the second attempt, the test is stopped as soon
as the crash is detected (instead of waiting for the timeout) and reported as
crashed, with a `springboard-crash` failure in the test results. A matching
crash outside the 60-second window is only logged.
