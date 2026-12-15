# Unused system frameworks are linked

## Context

A native host for a library that only uses Foundation links about 30 system frameworks
(WidgetKit, StoreKit, WebKit, CoreImage, ...), which `otool -L` shows. That's not specific to
native hosts: a NativeAOT app built from `tests/dotnet/MySimpleApp` (macOS, Release) links the same
list. The cause hasn't been investigated, but the list of frameworks to link is probably computed
before ILC trims the code, not from what ILC keeps. Each linked framework adds a little to the
launch time, and links to frameworks the developer didn't expect may raise questions.

The expected native dependencies in `tests/dotnet/UnitTests/expected/*-NativeAOT-native-dependencies.txt`
(for `SizeTestApp`) are shorter, so it's worth checking why the two differ.

## Options

1. Compute the frameworks after ILC, from the native symbols ILC actually references (we already
   have `ComputeNativeAOTSurvivingNativeSymbols`).
2. Link with `-dead_strip_dylibs`. Risky: frameworks only used through `objc_getClass` or
   `dlsym` at runtime would be dropped.
3. Leave it.

## Recommendation

Option 1, as a general SDK fix in a separate issue and PR, since apps benefit too.
