# `_Static_assert` checks for struct layouts

## Context

The generated header declares a C struct for every C# struct used by an exported function. If the
C declaration doesn't have the same layout as the managed struct (for instance because of packing
or a field type we map wrongly), calls pass garbage, and nothing reports it. The original design
proposed a `_Static_assert (sizeof (...) == N)` per struct. It isn't implemented.

## Options

1. Emit `_Static_assert (sizeof (Module_Struct) == N, "...")` (and maybe `_Alignof`) per struct,
   with the size computed from the managed layout (per architecture, since the header is shared
   between slices).
2. Check the layout at build time instead: compile a small C file with the header for each
   architecture and compare `sizeof` with the managed size.
3. Don't check, and rely on tests.

## Recommendation

Option 1, if the size can be computed reliably from Cecil for sequential structs of primitive
fields (the only structs we emit). Sizes that depend on the architecture would need `#if
__LP64__`, which we don't need today since we only support 64-bit architectures.
