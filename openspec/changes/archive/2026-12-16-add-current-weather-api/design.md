# Design

## Context

`Mobby.Counter.slnx` has no projects. The root build files already select `net11.0`, enforce warnings as errors and manage package versions centrally. See `proposal.md` for motivation and the `current-weather` delta spec for the public contract.

## Goals / Non-Goals

**Goals:** Keep the HTTP contract independent of the provider's JSON format. Exercise the full request path in tests without internet access.

**Non-Goals:** No database, domain entity library, cache or provider failover. This lookup needs no persistent state.

## Decisions

1. **Use a minimal API and a typed HTTP client.** Put the route and the Open-Meteo client in `src/Mobby.Counter.Api`. A single route does not need a controller layer; the client owns the upstream URL, payload and failure handling. Under `tests/Mobby.Counter.Api.Tests`, use xUnit and `WebApplicationFactory` with a recording `HttpMessageHandler` in place of the client's network transport. Unlike mocking the client itself, this tests the actual query and response mapping.
2. **Validate before making an outbound request.** Read `latitude` and `longitude` from the query rather than relying on required numeric binding, so missing and malformed values get the same useful error format. Parse with invariant culture, without thousands separators. Require finite values within inclusive ranges `[-90, 90]` and `[-180, 180]` respectively. Return HTTP 400 validation problem details keyed by each offending parameter.
3. **Fetch the current provider estimate once per valid request.** Issue an HTTPS GET to `api.open-meteo.com/v1/forecast` with the supplied coordinates formatted invariantly, `current=temperature_2m`, `temperature_unit=celsius`, `timezone=GMT` and `timeformat=unixtime`. Use `current`, not the first hourly forecast. Read a finite `current.temperature_2m` with Celsius units and convert `current.time` from Unix seconds to UTC. Unix time avoids interpreting an offset-free string in the server's timezone. Return HTTP 200 with a numeric `temperatureCelsius`, `source` set to `Open-Meteo`, and ISO 8601 `dataTimeUtc` serialized in UTC. Never substitute the server clock or impose a maximum age.
4. **Separate provider failure from caller cancellation.** Give the typed client a five-second request timeout and pass the request cancellation token through the lookup. Map upstream transport failures, timeout, non-success status, malformed JSON and unusable fields to HTTP 502 problem details titled `Current weather is unavailable`, without weather fields. Propagate caller cancellation instead of treating it as a provider outage. Log the failure category internally rather than exposing upstream response bodies.

## Risks / Trade-offs

- **Provider outage or rate limit** -> Return 502 rather than stale or generated weather. The bounded timeout and absence of retries limit how long a lookup holds the request open.
- **An estimate can be older than the request** -> Preserve the provider timestamp and attribution so callers can judge freshness; do not describe the value as a station measurement.
- **Public provider access has usage terms and quotas** -> Assume the public endpoint is appropriate for development; verify intended usage and licensing before production deployment.

## Migration Plan

Deploy the API as a new service with outbound HTTPS access to Open-Meteo. There is no existing route or data to migrate; rollback consists of removing the new service.
