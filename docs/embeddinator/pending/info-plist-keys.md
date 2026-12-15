# Info.plist keys the app must declare

## Context

Some `Info.plist` keys only work in the app's `Info.plist`: usage descriptions
(`NSCameraUsageDescription`, ...), `UIBackgroundModes`, App Transport Security settings, and so on.
A framework can't provide them.

Today the project's `Info.plist` (and `PartialAppManifest` items) are merged into the framework's
`Info.plist`, so app-only keys end up there, where they have no effect. Nothing tells the
developer that the app needs them.

The original design proposed:

* A `<Module>-HostInfo.plist` fragment next to the output, with the keys the app needs.
* A build message that lists those keys.
* The keys in `host-manifest.json`, so an Xcode integration can merge them.

## Options

1. Implement all three: move app-only keys out of the framework's `Info.plist` into the fragment,
   print a message, and add them to `host-manifest.json`.
2. Only print a warning when the project's `Info.plist` has app-only keys.
3. Leave it to the documentation.

## Recommendation

Option 1. It needs a list of app-only keys; start with the usage descriptions, background modes
and ATS, and extend it as needed.
