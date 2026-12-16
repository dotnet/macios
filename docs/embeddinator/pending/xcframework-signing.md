# Signing the xcframework

## Context

Each framework is signed (with `CodesignKey`, or ad hoc). The `.xcframework` itself isn't. Since
Xcode 15, Xcode records the signature of an xcframework from a third party and warns when it
changes, so SDK vendors usually sign the xcframework with their distribution identity.

## Options

1. Sign the xcframework when `CodesignKey` is set.
2. Add a separate property for the xcframework's signing identity.
3. Leave it to the vendor's release process.

## Recommendation

Option 1, since the vendor already chose an identity for the frameworks.
