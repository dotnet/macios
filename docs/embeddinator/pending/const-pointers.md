# `const` for pointer parameters

## Context

Pointer parameters in exported functions are declared as non-const (`uint8_t * _Nullable`), unless
the parameter has `[In]` (then `const uint8_t * _Nullable`). A common case is a UTF-8 string
passed in as `byte*`: the C declaration is `uint8_t *`, so C callers passing a `const char *` get
a warning, and Swift sees `UnsafeMutablePointer<UInt8>` instead of `UnsafePointer<UInt8>`.

There's no other reliable signal in the IL that managed code doesn't write through a pointer.

## Options

1. Keep it: `const` only with `[In]`, and document `[In]` for read-only pointers.
2. Make all pointer parameters `const` (wrong for out-parameters and buffers the function fills).
3. Add an attribute for this (in the platform assembly), or recognize a naming convention.
4. Map `byte*` with `[In]` to `const char *` (a C string) instead of `const uint8_t *`.

## Recommendation

Option 1, plus document it. Option 4 is worth considering, since UTF-8 strings are the most
common case.
