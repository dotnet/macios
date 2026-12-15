# Hand-written headers

## Context

The original design had two more properties:

* `AppleNativeHostGenerateHeader` (default `true`): turn off the generated header, to ship a
  hand-written one instead.
* An item (for example `AppleNativeHostHeaderFile`) for extra hand-written headers, copied into
  `Headers/` and included from the umbrella header.

Neither is implemented. Library authors who want nicer C APIs (for example inline helpers) or
declarations for functions the generator can't describe (warning MT2581) can't add them today.

## Options

1. Implement both.
2. Implement only the extra headers item, since the generated header can be ignored but not
   extended.
3. Neither, until someone asks.

## Recommendation

Option 2, when there's a request.
