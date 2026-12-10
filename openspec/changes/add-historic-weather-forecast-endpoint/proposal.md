# Proposal

## Why

The API currently only provides current weather, but consumers now need historical weather for specific past dates from a live provider feed. Defining this behavior now prevents ad-hoc endpoint and error handling differences as history support is added.

## What Changes

- Add a dedicated HTTP GET history endpoint at `/weatherforecast/history` that requires `location` and `date` query parameters.
- Require the history endpoint to fetch real historical weather data from the configured upstream provider for the requested date, rather than static or generated values.
- Define validation behavior for missing or invalid `location` and `date` query values.
- Reuse the existing upstream-unavailable failure contract with HTTP 503 and `weather_data_unavailable` for history retrieval failures.
- Keep the existing `/weatherforecast` current-weather endpoint behavior unchanged.

## Capabilities

### New Capabilities
- _None_

### Modified Capabilities
- `weather-forecast-api`: Extend the API contract to include historical weather retrieval behavior and its request/response/error requirements.

## Impact

- API surface: new endpoint `GET /weatherforecast/history`.
- Upstream integration: additional historical-data request path against the existing weather provider configuration.
- Client behavior: consumers can request historical weather for a specific date while existing current-weather clients remain unaffected.
