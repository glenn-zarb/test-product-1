# Proposal

## Why

The API currently serves only current weather conditions, so clients cannot retrieve verified historical weather observations from the same service. This change adds that missing use case while keeping live provider-backed data and existing error behavior consistent.

## What Changes

- Add a new HTTP GET historical weather endpoint that requires `location` and `date` query parameters.
- Define request validation behavior for missing/invalid `location` and `date` inputs.
- Define successful response behavior for historical weather data returned from the configured live provider feed.
- Define failure behavior so upstream provider unavailability for historical requests returns the same explicit temporary-unavailability error pattern used by current-weather requests.
- Keep the existing `/weatherforecast` current-weather endpoint behavior unchanged.

## Capabilities

### New Capabilities
- `weather-history-api`: Serve single-date historical weather data from the configured live provider through a stable API contract.

### Modified Capabilities
- None.

## Impact

- API surface: adds one new read endpoint for historical weather.
- Provider integration behavior: extends live provider usage to historical queries.
- Error contract: adds historical-endpoint validation and applies existing upstream-unavailable semantics to the new endpoint.
- Tests/spec coverage: requires endpoint, validation, and upstream-failure scenarios for historical weather behavior.
