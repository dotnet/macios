# Structs that C can't describe

## Context

Exported functions that use a struct with explicit layout (`[StructLayout (LayoutKind.Explicit)]`)
or another type the generator can't map are exported, but left out of the header, with warning
MT2581. The original design suggested declaring such structs as an opaque byte array of the right
size.

## Options

1. Keep the warning.
2. Emit an opaque struct (`struct Module_Name { uint8_t data [N]; }`) with the right size and
   alignment, so the function can be declared.
3. Map explicit layouts with only non-overlapping fields to a normal struct, and overlapping ones
   to unions where possible.

## Recommendation

Option 1 until someone needs it. Option 2 is simple if it's needed.
