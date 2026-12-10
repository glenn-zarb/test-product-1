# Design

## Context

Current API behavior is implemented in a single minimal API route (`GET /weatherforecast`) in `Program.cs`, with upstream access abstracted behind `IWeatherProviderClient` and implemented by `WeatherProviderClient`. The provider client currently calls WeatherAPI `v1/current.json`, maps a compact response model, and normalizes provider failures to `WeatherProviderUnavailableException`, which the endpoint maps to HTTP 503 with a stable error payload.

This change must add `GET /weatherhistory` (see proposal/specs) without regressing existing `/weatherforecast` behavior, reuse the configured live provider integration (`WeatherProviderOptions`, typed `HttpClient`), and keep the established error-handling pattern.

## Goals / Non-Goals

**Goals:**
- Add a dedicated historical endpoint that accepts `location` and `date` (`yyyy-MM-dd`) and returns live provider-backed historical weather data.
- Preserve the existing `/weatherforecast` contract and implementation behavior.
- Keep provider failure handling consistent by reusing `WeatherProviderUnavailableException` and endpoint-level 503 mapping.
- Add focused automated tests for success, validation failures, and upstream failures for the new endpoint.

**Non-Goals:**
- Adding date-range history, hourly arrays, or broader analytics payloads.
- Changing provider configuration shape or adding a new provider.
- Altering existing `/weatherforecast` request/response schema or status codes.

## Decisions

### 1) Add a separate endpoint and response model for history
- **Decision:** Implement `GET /weatherhistory` as a new minimal API route with its own response DTO (for example `WeatherHistoryResponse`) rather than extending `/weatherforecast`.
- **Rationale:** Keeps current-weather and historical contracts explicit, avoids behavior branching on one endpoint, and aligns with the approved spec route.
- **Alternatives considered:**
  - Extend `/weatherforecast` with optional `date`: rejected due to ambiguous semantics and higher regression risk for existing consumers.
  - Reuse `WeatherForecastResponse`: rejected because history data semantics and timestamp fields are distinct and should evolve independently.

### 2) Extend provider abstraction with a history-specific method
- **Decision:** Add `GetHistoryAsync(string location, DateOnly date, CancellationToken cancellationToken)` to `IWeatherProviderClient` and implement it in `WeatherProviderClient` against WeatherAPI `v1/history.json` using query parameters `q`, `dt`, and `key`.
- **Rationale:** Keeps all upstream concerns in one integration boundary and preserves endpoint simplicity.
- **Alternatives considered:**
  - Call upstream directly from `Program.cs`: rejected because it bypasses existing abstraction and duplicates error/JSON handling.
  - Create a second provider client service: rejected as unnecessary complexity for one provider.

### 3) Validate inputs at the endpoint boundary and map to explicit 400 errors
- **Decision:** Validate `location` with existing non-empty logic and validate `date` by parsing an exact `yyyy-MM-dd` value before provider invocation; return `ErrorResponse` with distinct invalid-input codes/messages for location vs date.
- **Rationale:** Satisfies spec-required 400 behavior and prevents avoidable upstream calls.
- **Alternatives considered:**
  - Accept flexible date parsing: rejected to avoid locale/timezone ambiguity and to match the spec format requirement.
  - Defer all validation to upstream: rejected because provider failures must map to 503 only for upstream availability issues, not client input errors.

### 4) Reuse existing upstream failure normalization
- **Decision:** Follow current client behavior: any timeout, network error, non-success status, parse failure, or missing required fields throws `WeatherProviderUnavailableException`; endpoint maps to HTTP 503 with a history-specific temporary-unavailability message.
- **Rationale:** Maintains consistent reliability semantics and keeps failure modes explicit.
- **Alternatives considered:**
  - Bubble raw exceptions/statuses to clients: rejected to keep stable API contract.
  - Introduce more granular 5xx codes: rejected because spec requires explicit temporary unavailability behavior and existing API uses 503.

### 5) Extend integration tests using the existing test harness
- **Decision:** Add new test cases in `WeatherForecastEndpointTests` (or adjacent file using same factory pattern) with the delegate message handler to simulate provider responses for history.
- **Rationale:** Existing test harness already validates endpoint-to-provider behavior with deterministic upstream stubs.
- **Alternatives considered:**
  - Unit test only provider mapping: rejected because route-level validation and status code behavior are core requirements.

## Risks / Trade-offs

- **[Risk] Provider history payload shape differs from assumptions** -> **Mitigation:** Parse only required fields, treat missing required fields as provider-unavailable (503), and cover mapping in success/failure tests.
- **[Risk] Date semantics mismatch (client date vs provider-local date)** -> **Mitigation:** Document single-date `yyyy-MM-dd` semantics and pass the exact date string to upstream without timezone conversion.
- **[Trade-off] Compact first-version history payload** -> **Mitigation:** Keep a dedicated history DTO so richer fields can be added later without affecting `/weatherforecast`.

## Migration Plan

1. Add history DTO and provider abstraction method.
2. Implement WeatherAPI history call and mapping in `WeatherProviderClient`.
3. Add `/weatherhistory` route with validation and error mapping in `Program.cs`.
4. Add/extend integration tests for all required scenarios.
5. Run repository test command and `openspec validate --strict`; release as additive API change with no migration needed for existing clients.

Rollback is low risk: revert the additive endpoint/client method changes and redeploy; existing `/weatherforecast` remains unchanged.

## Open Questions

None.
