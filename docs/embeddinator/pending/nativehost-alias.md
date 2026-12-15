# A neutral `NativeHost` property

## Context

A project that targets both Android and Apple platforms (`net12.0-android;net12.0-ios`) has to
set both `AndroidNativeHost=true` and `AppleNativeHost=true`. A neutral `NativeHost=true` that
both SDKs accept was considered and deferred.

## Options

1. Keep only `AppleNativeHost`.
2. Accept `NativeHost=true` as an alias in both SDKs (and maybe a neutral `BuildNativeHost` target).

## Recommendation

Option 1 for now; decide together with the Android team (see [android-naming.md](android-naming.md)).
