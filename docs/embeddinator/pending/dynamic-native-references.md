# Dynamic native references

## Context

Dynamic frameworks and libraries that the project references (directly, or through NuGet packages
and binding projects) aren't copied into the native host, because iOS and tvOS don't support
nested frameworks. The framework links against them, and the app must embed them. The build
prints message M7291 with the list, but `host-manifest.json` doesn't include them, so an Xcode
integration can't install them automatically.

The framework's load command for such a library is the library's own install name (for instance
`@rpath/libfoo.dylib`, or `@executable_path/...`), so the app must embed it where that name
points to.

## Options

1. Add them to `host-manifest.json` (a new `dependencies` list, or in `filesToEmbed` with the
   files copied next to the output).
2. Copy them next to the output, so the developer has everything in one place.
3. Leave it as a build message.

## Recommendation

Options 1 and 2 together, as part of the Xcode integration work.
