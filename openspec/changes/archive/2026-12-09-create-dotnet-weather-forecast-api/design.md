# Design

## Context

See `proposal.md` for motivation. The repository currently has no .NET solution or service code, so this change will introduce a new Web API project and its initial endpoint. The endpoint must provide live forecast data through an external weather provider, which introduces outbound HTTP dependency, configuration requirements, and failure-path handling.

## Goals / Non-Goals

**Goals:**
- Create a .NET Web API with a `GET /weatherforecast` endpoint contract defined in the spec delta.
- Retrieve forecast data from a configurable external weather provider on each request.
- Return consistent API responses for success and upstream failure conditions.
- Keep provider details encapsulated behind an internal abstraction to support future provider replacement.

**Non-Goals:**
- Supporting multiple upstream providers in the initial implementation.
- Adding persistence, caching, authentication, or rate-limiting.
- Building a UI client or non-HTTP integration interfaces.

## Decisions

1. **Use ASP.NET Core Web API template and minimal hosting model**
   - **Rationale:** This is the standard modern .NET API setup and minimizes startup complexity for a new repository.
   - **Alternatives considered:** MVC controller-heavy template was rejected because minimal hosting is simpler for a single-endpoint service.

2. **Isolate upstream integration behind a weather provider client interface**
   - **Rationale:** Keeps endpoint logic focused on HTTP contract and enables future provider swaps or test doubles without changing endpoint behavior.
   - **Alternatives considered:** Calling `HttpClient` directly in the endpoint was rejected because it couples transport and business mapping logic.

3. **Use typed options for provider configuration validated at startup**
   - **Rationale:** Satisfies the requirement to fail fast when configuration is missing and avoids runtime null/missing key errors.
   - **Alternatives considered:** Lazy runtime checks per request were rejected because they defer misconfiguration detection and produce unstable runtime behavior.

4. **Map upstream errors to explicit service-unavailable response**
   - **Rationale:** A single clear response path (HTTP 503) communicates temporary upstream dependency failure to callers.
   - **Alternatives considered:** Returning generic HTTP 500 was rejected because it does not clearly represent dependency unavailability.

## Risks / Trade-offs

- **[External API variability]** Upstream schema changes could break mapping logic → **Mitigation:** Encapsulate mapping in one client component and add focused integration/unit tests around response parsing.
- **[Latency and reliability]** Live provider calls can increase response time and fail intermittently → **Mitigation:** Use request timeout and explicit error handling that returns stable 503 behavior.
- **[Secret management]** Provider credentials are required configuration → **Mitigation:** Use environment/user-secret configuration flows and avoid hard-coded credentials in source control.

## Migration Plan

1. Add new .NET Web API project and baseline configuration files.
2. Implement weather provider options, client abstraction, and endpoint wiring.
3. Add tests for success path, startup misconfiguration, and upstream failure mapping.
4. Validate build/tests and document required runtime configuration keys.
5. Rollback plan: revert the introduced project files and deployment configuration in one release if integration issues occur.
