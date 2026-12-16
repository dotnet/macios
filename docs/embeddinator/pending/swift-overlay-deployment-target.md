# The deployment target for the Swift overlay

## Context

Apple's OS versions jumped from macOS 15 and iOS/tvOS 18 to 26. If `SupportedOSPlatformVersion`
is a version in between (for example macOS 16.0), clang and ld treat it as 26.0: the binary's
`minos` is 26.0, and clang warns "overriding deployment version from '16.0' to '26.0'". swiftc
also compiles for 26.0, but writes the version we pass (16.0) into the `.swiftinterface`
(`-target arm64-apple-macos16.0`), so the Swift module and the binary disagree.

The SDK doesn't handle these versions anywhere else: `Info.plist` and the native link get 16.0,
and the toolchain maps it.

Commit e40b6ad12c added a rule for the Swift overlay only: macOS 16-25 and iOS/tvOS/Mac Catalyst
19-25 become 26.0 in swiftc's `-target`.

## Options

1. Keep the rule, only for the Swift overlay.
2. Remove the rule, and leave the mismatch in the `.swiftinterface` (it compiles, and Xcode doesn't complain).
3. Reject these versions for the whole SDK (an error for `SupportedOSPlatformVersion` between the
   last real version and 26), so nothing needs mapping.
4. Map them for the whole SDK (`Info.plist`, the link, and the Swift overlay).

## Recommendation

Option 1 for now, since it's small and makes the Swift module match the binary. Options 3 and 4
affect apps too, so they should be decided separately from this feature.
