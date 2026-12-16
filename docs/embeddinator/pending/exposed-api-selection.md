# Which API is exposed

## Context

The framework exposes the public `[UnmanagedCallersOnly]` methods and the public `NSObject`
subclasses in the project and in all referenced projects. Referenced projects can bring in more
than intended. For example, the test infrastructure's Touch.Client reference added UIKit classes
to the header, and the tests now exclude it.

[dotnet/runtime#114733](https://github.com/dotnet/runtime/issues/114733) proposes
`UnmanagedCallersOnly.Export`, which would let code say which entry points are exported.

## Options

1. Keep it as is.
2. Only expose the project's own assembly by default, with an opt-in per project reference (for
   example `<ProjectReference ... AppleNativeHostExpose="true" />`).
3. An opt-out per project reference.
4. Use `UnmanagedCallersOnly.Export` if it's added.

## Recommendation

Option 3 now (cheap, solves the Touch.Client-like case), and option 4 if the runtime API ships.
