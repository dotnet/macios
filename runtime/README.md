Native runtime
==============

This directory contains the native runtime for .NET for iOS, tvOS, Mac Catalyst and macOS.

Generated code
==============

A few files are generated automatically:

delegates.h|inc, Delegates.cs
-----------------------------

These files contain the code required to glue the native
runtime and the managed runtime.

xamarin/mono-runtime.h
----------------------

This header provides Mono-named compatibility types and function declarations
used by the CoreCLR and NativeAOT native bridges. It is generated from
mono-runtime.h.t4 and exports.t4; it does not load or embed MonoVM.

If a bridge needs another compatibility function, add it to exports.t4.
If it needs another compatibility type or constant, add it to mono-runtime.h.t4.

Shipped headers
===============

These headers ship with the native runtime packages. They are not public APIs,
but are needed to build generated application startup and registrar code.

xamarin/runtime.h
xamarin/trampolines.h
xamarin/main.h
xamarin/xamarin.h

Native diagnostics
==================

Use `PRINT`/`LOG` for normal runtime logging. For diagnostics that must preserve
stdout/stderr output or cannot enter the Objective-C runtime, use
`xamarin_write_formatted` from the internal `native-support.h` header. It uses
libc formatting and descriptor writes, checks failures, and handles interrupted
and partial writes without calling Cocoa. Pass trusted format strings and supply
external text as arguments, not as the format.

The low-level writer still allocates and uses standard-stream locks; it is not
an async-signal-safe logger. Do not replace weak-reference/finalizer diagnostics
with `NSLog`, `os_log`, or `PRINT`, which can re-enter Objective-C while its
internal locks are held.

Runtime failures
================

When managed code is available, report failures as managed exceptions rather
than assertions. Trampolines must release their temporary storage before passing
the exception to the existing exception-marshaling path. Diagnostic helpers should
return whatever information is available instead of terminating the process.

The registration map, command-line arguments, environment snapshots, assembly
locations, and host runtime contract are also used before the managed runtime
is initialized. Their fatal validation and allocation failures cannot rely on
managed exceptions.

One-shot debugger configuration
===============================

Debug builds on iOS and tvOS can read `MonoTouchDebugConfiguration.txt` from
the `Documents` directory in the running process's data container
(`NSHomeDirectory ()`).
This also applies to app extensions: use the extension's own data container,
not the containing application's container.

A valid override replaces the bundled `MonoTouchDebugConfiguration.txt`.
Explicit debugger settings supplied through command-line arguments or
environment variables still take precedence. Without an override, the bundled
configuration is used as before. The override does not enable debugging in
Release builds, launch an extension, or set up debugger port forwarding.

The file uses the same format as the bundled configuration, for example:

```text
IP: 192.0.2.1
Port: 10000
USB Debugging: 0
Connect Timeout: 30
```

Replace the example IP address and port with the debugger listener's address
and port. For USB debugging, set `USB Debugging: 1` and arrange port forwarding
before the app or extension starts. `Connect Timeout` is the existing debugger
connection setting, not the override file's lifetime.

The runtime accepts only regular files modified within the last five minutes.
It deletes the file immediately after opening it, before parsing or connecting,
so a crash or automatic extension restart does not reuse the configuration.
Expired files and files dated in the future are also deleted and ignored.
The runtime logs file use, expiry, and access errors to stdout and flushes each
message. If the file cannot be deleted, it is ignored. If the debugger connection
mode is explicitly set to `none`, the runtime leaves the file in place.

Refresh the local file's modification time immediately before copying it,
because file transfer tools can preserve timestamps. The clocks on the Mac and
the device must be in sync. To write the file on a physical device:

```sh
touch MonoTouchDebugConfiguration.txt
xcrun devicectl device copy to \
  --device "$DEVICE" \
  --domain-type appDataContainer \
  --domain-identifier "$BUNDLE_ID" \
  --source MonoTouchDebugConfiguration.txt \
  --destination Documents/MonoTouchDebugConfiguration.txt
```

`BUNDLE_ID` must be the bundle identifier of the process being debugged. For an
extension, use the extension's own bundle identifier, not the containing app's.
The file goes in `Documents` because `devicectl` cannot create files directly
in the container root. Do not use `--domain-type temporary`: that directory
belongs to `devicectl`, not the process's `NSTemporaryDirectory ()`, and the
runtime does not search it.

On a simulator, use `simctl get_app_container` for an application:

```sh
container=$(xcrun simctl get_app_container "$SIMULATOR" "$BUNDLE_ID" data)
```

`simctl get_app_container` does not resolve an extension's data container.
For an installed extension, find its container by the bundle identifier in the
simulator's container metadata:

```sh
data_root=$(xcrun simctl getenv "$SIMULATOR" HOME)
container=""
for metadata in "$data_root"/Containers/Data/PluginKitPlugin/*/.com.apple.mobile_container_manager.metadata.plist; do
  identifier=$(/usr/libexec/PlistBuddy -c 'Print MCMMetadataIdentifier' "$metadata" 2>/dev/null) || continue
  if [ "$identifier" = "$BUNDLE_ID" ]; then
    container=$(dirname "$metadata")
    break
  fi
done
```

After resolving the application's or extension's container, copy the file:

```sh
test -n "$container" && test -d "$container" &&
cp MonoTouchDebugConfiguration.txt "$container/Documents/MonoTouchDebugConfiguration.txt"
```

Plain `cp` gives the copied file a fresh modification time;
do not use `cp -p`. The extension-container lookup relies on the simulator's
current on-disk layout and may need updating for future Xcode versions.

Finish writing the file before launching the app or triggering the extension.
Write a new file for each debugging session or relaunch that needs the override.
