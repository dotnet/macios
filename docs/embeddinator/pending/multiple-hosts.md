# More than one .NET host in a process

## Context

Only one native host (or a .NET app with a native host) can run in a process: each copy registers
the same Objective-C classes (libxamarin's and the platform assembly's), and Objective-C class
names are global. `dotnet_host_initialize` detects another copy and returns
`DotNetHostStatusRuntimeConflict`.

Related: the library's own `[Register]` class names can clash with the app's classes. The docs
should recommend a prefix.

## Options

1. Keep the runtime check, and add a build-time check in the Xcode integration (two
   `host-manifest.json` files in one app).
2. Support several hosts later: either unique class names per framework (hard, since the platform
   assembly's names are fixed), or a shared .NET runtime framework that several library frameworks
   use.

## Recommendation

Option 1. Option 2 is a much larger design, for later.
