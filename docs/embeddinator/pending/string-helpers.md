# Helpers for strings and memory

## Context

`[UnmanagedCallersOnly]` methods can't use `string`. The convention is UTF-8: `byte*` in, and
`Marshal.StringToCoTaskMemUTF8` out, which the caller frees with `dotnet_host_free`. The
original design also had:

* A Swift helper that turns a returned pointer into a `String` and frees it.
* A small C# helper type for the managed side (reading and returning UTF-8 strings).

Neither is implemented. On Apple platforms `CoTaskMem` uses `malloc`, so `free` works too, but
that isn't documented and may not stay true.

## Options

1. Add both helpers. The C# one needs an API review.
2. Add only the Swift helper to the overlay.
3. Document the convention and nothing else.

## Recommendation

Option 2 for the first preview, plus documenting that `dotnet_host_free` is the supported way
to free memory. Decide on the C# helper after preview feedback.
