# Remote builds from Windows

## Context

`BuildAppleNativeHost` only works on a Mac (error MT7287 when building remotely or on another
OS). The feature is for Xcode developers, who are on a Mac. The new tasks don't support remote
execution.

## Options

1. Keep the error.
2. Support remote builds: run the new tasks remotely, and copy the output back.

## Recommendation

Option 1, until there's demand.
