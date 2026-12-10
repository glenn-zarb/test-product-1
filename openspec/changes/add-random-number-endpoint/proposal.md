# Proposal

## Why

The API currently exposes weather endpoints only, but the request requires a dedicated random number generator endpoint. Defining this behavior now provides a stable contract for callers and avoids ad-hoc randomness behavior in downstream clients.

## What Changes

- Add a new HTTP GET endpoint at `/random` for generating random integers.
- Support optional query parameters `min`, `max`, and `count` to control bounds and number of generated values.
- Define validation behavior for invalid bounds and invalid count values with explicit HTTP 400 error responses.
- Define a deterministic response shape containing generated values.

## Capabilities

### New Capabilities
- `random-number-api`: Generating bounded random integer values through a public API endpoint with query validation and explicit error handling.

### Modified Capabilities
- None.

## Impact

This change introduces a new public API surface (`GET /random`) and corresponding request/response contract requirements. It will affect API endpoint behavior and integration tests that verify parameter validation and response payloads.
