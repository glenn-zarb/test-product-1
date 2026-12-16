# Proposal

## Why

The solution has no weather endpoint. Callers need the current temperature at a known location and enough information to tell where the value came from and how old it is.

## What Changes

- Add a .NET web API project to the solution with `GET /weather/current` accepting latitude and longitude.
- Return the provider's latest current temperature in Celsius, its source, and the UTC time the value represents. A provider estimate is acceptable; a station measurement and a maximum data age are not required.
- Distinguish invalid coordinates from unavailable weather. Never substitute generated sample data.

## Capabilities

### New Capabilities

- `current-weather`: Look up the current temperature by coordinates and report when the lookup cannot be fulfilled.

### Modified Capabilities

## Impact

This is the solution's first HTTP endpoint. Successful lookups depend on an external weather provider. Forecasts and place-name lookup are outside this change.
