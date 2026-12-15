# C# projects that are app extensions

## Context

A native host project can't be an app extension (`IsAppExtension=true` gives error MT7282). The
framework itself works from Xcode app extensions. There's no known need for a C# app extension
project that's also a native host.

## Options

1. Keep the error.
2. Support it: the C# extension project would produce a framework that an Xcode extension target
   embeds, which is what a library project already does.

## Recommendation

Option 1, until someone shows a scenario a library project doesn't cover.
