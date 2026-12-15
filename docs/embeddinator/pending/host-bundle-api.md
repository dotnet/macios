# Finding the framework's bundle

## Context

In a native host, `NSBundle.MainBundle` is the app's (or app extension's) bundle, not the
framework's. Library code has to use `NSBundle.FromClass (new Class (typeof (SomeExposedClass)))`
to find its own resources, which is easy to get wrong, and code in NuGet packages that uses
`NSBundle.MainBundle` breaks.

The native runtime also still uses `[NSBundle mainBundle]` in a few places
(`xamarin_get_bundle_path`, `xamarin_get_app_bundle_path`, the native library search paths in
`runtime/runtime.m`). With NativeAOT there are no assemblies to load, so this hasn't caused
problems in the tests, but it's not correct in host mode.

## Options

1. Add a managed API, for example `ObjCRuntime.Runtime.HostBundle` (the framework's bundle in a
   native host, `NSBundle.MainBundle` otherwise), and make the native runtime use the framework's
   bundle in host mode.
2. Only fix the native runtime, and document `NSBundle.FromClass`.
3. Leave it and document it.

## Recommendation

Option 1. The API name needs an API review.
