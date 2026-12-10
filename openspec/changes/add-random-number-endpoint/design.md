# Design

## Context

See `proposal.md` for motivation and `specs/random-number-api/spec.md` for functional requirements.

The API is an ASP.NET Core minimal API with endpoints defined in `src/WeatherForecastApi/Program.cs`, using typed results and shared `ErrorResponse` payloads for HTTP 400 validation failures. Endpoint behavior is verified in `tests/WeatherForecastApi.Tests/WeatherForecastEndpointTests.cs` through `WebApplicationFactory<Program>` integration tests.

## Goals / Non-Goals

**Goals:**
- Add `GET /random` as an additive endpoint in `Program.cs` with optional `min`, `max`, and `count` query parameters.
- Enforce spec-defined defaults (`min=0`, `max=100`, `count=1`) and validation (`min <= max`, `1 <= count <= 100`) with HTTP 400 error responses.
- Return a consistent success payload shape using a `values` integer array for all successful requests.
- Add integration tests covering each required scenario in the delta spec.

**Non-Goals:**
- Introducing persistence, background jobs, or external service dependencies for random number generation.
- Changing existing `/weatherforecast` or `/weatherhistory` behavior.
- Adding cryptographic guarantees beyond the current product requirement.

## Decisions

1. **Implement `/random` directly in minimal API routing (`Program.cs`).**  
   This follows the existing project pattern for request validation and typed endpoint responses without introducing new controller infrastructure.  
   *Alternative considered:* adding a separate endpoint module/controller. Rejected to keep the change consistent with current architecture and minimize moving parts.

2. **Use a dedicated response record for the success payload (for example `RandomNumbersResponse(int[] Values)`).**  
   A strongly typed record keeps response serialization explicit and test assertions straightforward, matching existing response model patterns.  
   *Alternative considered:* returning anonymous objects or raw arrays. Rejected because it weakens contract clarity and discoverability.

3. **Generate values with inclusive bounds using `Random.Shared.NextInt64(min, max + 1)` and cast to `int`.**  
   This preserves inclusive semantics while safely handling `max = int.MaxValue` via `long` arithmetic.  
   *Alternative considered:* `Random.Shared.Next(min, max)` and manual adjustments. Rejected because `Next` is max-exclusive and easier to misuse for inclusive contracts.

4. **Return structured 400 errors with explicit validation codes for range/count failures.**  
   Reusing the existing `ErrorResponse` contract maintains consistency with current API error handling.  
   *Alternative considered:* framework-default validation errors. Rejected because current endpoints already use explicit domain error codes/messages.

## Risks / Trade-offs

- **[Risk] Non-cryptographic randomness (`Random.Shared`) may not satisfy future security-sensitive use cases.** → **Mitigation:** keep generation isolated to endpoint logic and response contract so implementation can be swapped to a cryptographic generator later without API shape changes.
- **[Risk] Random output can make tests flaky if tests assert exact values.** → **Mitigation:** tests assert count, type, and inclusive range constraints only.

## Migration Plan

1. Add response model and endpoint logic as an additive API change.
2. Add integration tests covering defaults, valid requests, and validation failures.
3. Run test suite for API project and validate OpenSpec artifacts with strict validation.
4. Deploy as backward-compatible; rollback is a standard redeploy of the previous version (no schema/data migration required).
