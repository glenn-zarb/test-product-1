# Tasks

## 1. Project scaffolding and configuration

- [x] 1.1 Create a new ASP.NET Core Web API project in the repository and verify `dotnet build` succeeds for the new solution/project.
- [x] 1.2 Add typed weather provider configuration (including required base endpoint and API credential values) with startup validation and verify application startup fails when required settings are missing.

## 2. Weather forecast endpoint and provider integration

- [x] 2.1 Implement the `GET /weatherforecast` endpoint with `location` input and verify an integration test confirms HTTP 200 with JSON forecast output when provider data is available.
- [x] 2.2 Implement an internal weather provider client abstraction backed by outbound HTTP calls to a live provider and verify tests confirm endpoint responses are mapped from provider responses rather than static sample data.
- [x] 2.3 Implement upstream failure handling that returns HTTP 503 with a clear unavailability payload and verify tests for timeout/network/non-success upstream responses.

## 3. Quality checks and documentation

- [x] 3.1 Add unit/integration tests covering success, startup misconfiguration, and upstream failure scenarios and verify the test suite passes.
- [x] 3.2 Document required runtime configuration and endpoint usage in repository documentation and verify the documented run/test commands execute successfully.
