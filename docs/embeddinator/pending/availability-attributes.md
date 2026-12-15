# Availability attributes in the header

## Context

The original design proposed `API_AVAILABLE` / `API_UNAVAILABLE` attributes in the Objective-C
declarations (and maybe the C prototypes), based on `[SupportedOSPlatform]` /
`[UnsupportedOSPlatform]` in the C# code. That's not implemented: everything in the header is
declared as available on every OS version the framework supports.

## Options

1. Map `[SupportedOSPlatform ("ios17.0")]` etc. to `API_AVAILABLE (ios (17.0))` on classes,
   methods, properties and functions; `[UnsupportedOSPlatform]` to `API_UNAVAILABLE`.
2. Only do it for Objective-C members (Swift uses it to require `if #available`).
3. Don't do it: the framework's minimum OS version applies to everything.

## Recommendation

Option 1, as a follow-up. It's only useful when library authors annotate APIs above the
framework's minimum OS version, which is probably rare, so it isn't needed for the first preview.
