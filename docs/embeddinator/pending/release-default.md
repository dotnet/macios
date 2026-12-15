# Release as the default configuration

## Context

`BuildAppleNativeHost` uses the project's configuration, which is `Debug` by default. A native
host is almost always meant to be shipped, and a Debug NativeAOT build isn't optimized. Making
Release the default was decided and then deferred, because the SDK sets `Configuration=Debug`
early during evaluation, so our targets can't tell whether the developer chose Debug or got the
default. The docs and samples pass `-c Release`.

## Options

1. Keep the current behavior and document `-c Release`.
2. Set `Configuration=Release` before the SDK does, when `AppleNativeHost=true` (in our props,
   if they're imported early enough). This also changes `dotnet build` (without the target) for the
   project.
3. Have `BuildAppleNativeHost` run its inner builds with `Configuration=Release` unless a
   new property (for example `AppleNativeHostConfiguration`) says otherwise. The output
   directory would then not match `-c`.
4. Warn when building a native host in Debug.

## Recommendation

Option 1 for the first preview. Revisit with the Xcode integration, which always passes Xcode's
configuration, so the default only matters on the command line.
