# Design

## Context

See `proposal.md` for motivation. The API currently exposes only `GET /weatherforecast`, backed by `IWeatherProviderClient.GetForecastAsync` and a `WeatherProviderClient` implementation that calls the upstream provider, maps provider JSON into `WeatherForecastResponse`, and converts upstream failures into `WeatherProviderUnavailableException`. Endpoint-level validation and error payloads are implemented in `Program.cs` using minimal APIs and `ErrorResponse`.

This change adds a second endpoint for historical data while preserving the existing current-forecast behavior and reuse of the existing provider abstraction pattern.

## Goals / Non-Goals

**Goals:**
- Add `GET /weatherforecast/history` with required `location` and `date` query parameters.
- Enforce request validation for missing/invalid `location` and `date` (`YYYY-MM-DD`, not future).
- Fetch live historical data from the configured weather provider for accepted requests.
- Preserve existing upstream failure behavior by returning HTTP 503 with `weather_data_unavailable`.
- Keep `GET /weatherforecast` behavior unchanged.

**Non-Goals:**
- Adding date-range history retrieval.
- Changing the existing `/weatherforecast` request or response contract.
- Introducing caching, persistence, or new provider configuration keys.

## Decisions

1. **Add a dedicated minimal API route for history**
   - Implement `MapGet("/weatherforecast/history", ...)` in `Program.cs` alongside the current route.
   - Keep endpoint ownership in the same file to match current project structure and avoid introducing controller abstractions for one incremental route.
   - **Alternative considered:** Overloading `/weatherforecast` with an optional `date` query was rejected to avoid mixing current and historical semantics in one route.

2. **Extend provider abstraction with an explicit history method**
   - Add `GetHistoricalForecastAsync(string location, DateOnly date, CancellationToken cancellationToken)` to `IWeatherProviderClient` and implement it in `WeatherProviderClient`.
   - Use provider endpoint `v1/history.json` with query keys `q`, `dt`, and `key`, then map provider response fields into the existing `WeatherForecastResponse`.
   - **Alternative considered:** Calling `HttpClient` directly from the new endpoint was rejected to preserve testability and encapsulated provider mapping/error handling.

3. **Reuse existing response and error models**
   - Return `WeatherForecastResponse` for history to keep client payload shape consistent (`location`, `temperatureC`, `summary`, `observedAtUtc`).
   - Reuse `ErrorResponse` with `invalid_location` for location validation failures and introduce `invalid_date` for date validation failures.
   - Reuse `weather_data_unavailable` + HTTP 503 for upstream failures by throwing `WeatherProviderUnavailableException` from provider-client history calls.
   - **Alternative considered:** Defining a dedicated history response DTO was rejected because the approved spec requires historical weather data but does not require richer history-only fields.

4. **Validate date input at endpoint boundary with strict parsing**
   - Accept a `string? date` query value and parse via `DateOnly.TryParseExact("yyyy-MM-dd", ...)`.
   - Reject missing/unparseable dates and dates not strictly earlier than the current UTC date with HTTP 400 `invalid_date`.
   - **Alternative considered:** Accepting `DateTime` query binding was rejected to avoid timezone ambiguity and non-spec date formats.

## Risks / Trade-offs

- **[Provider history payload differs from current payload]** Mapping assumptions may fail for missing/nested fields in history responses → **Mitigation:** Add focused endpoint tests using representative history JSON and keep provider parsing strict with explicit required-field checks.
- **[UTC date boundary may differ from client expectation]** A date near midnight can be interpreted differently by client locale → **Mitigation:** Document and test UTC-based “future date” validation behavior.
- **[Single-shape response limits extensibility]** Reusing `WeatherForecastResponse` may omit richer historical metadata (daily min/max) → **Mitigation:** Keep abstraction extensible so a later spec can add a dedicated history DTO without breaking this incremental change.

## Migration Plan

1. Extend the provider interface and implementation with historical retrieval and mapping logic.
2. Add `/weatherforecast/history` endpoint with validation and error handling consistent with existing patterns.
3. Add/extend integration tests covering history success, invalid location/date handling, and upstream failure mapping.
4. Update API documentation (`README.md`) with the new endpoint contract and date rules.
5. Rollback strategy: remove the new history route and provider history method while keeping existing `/weatherforecast` path intact.
