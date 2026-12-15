# Key-value observing and `objc_subclassing_restricted`

## Context

The exposed classes have `__attribute__((objc_subclassing_restricted))` in the public header,
so Swift and Objective-C code can't subclass them. That's a compile-time check only.
Key-value observing (KVO) creates subclasses at runtime (`NSKVONotifying_...`), which the
attribute shouldn't affect, but it hasn't been tested.

## Options

1. Add a test that observes a property of an exposed class with KVO from Objective-C and Swift.
2. Assume it works.

## Recommendation

Option 1.
