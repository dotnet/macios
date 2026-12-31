<!-- Copyright (c) Microsoft Corporation. Licensed under the MIT License. -->

## Issue

A linker step failed while processing the application. The full error names the step, may name an assembly, and includes the underlying error. A step can report its base code or a variant computed with `code | 1` or `code | 2`.

## Solution

Read the preceding errors and the underlying exception first; they may identify a binding, assembly or build configuration that needs correction. If there is no actionable cause, report the failure with a reproducible project, the named assembly and a diagnostic build log (`dotnet build -v:diag`).
