# Tasks

## 1. Implement random endpoint contract

- [x] 1.1 Add a `RandomNumbersResponse` model under `src/WeatherForecastApi/Models` with a `values` array contract and verify `dotnet build` succeeds for `src/WeatherForecastApi/WeatherForecastApi.csproj`.
- [x] 1.2 Add `GET /random` in `src/WeatherForecastApi/Program.cs` with optional `min`, `max`, and `count` query parameters, defaults (`0`, `100`, `1`), and HTTP 200 typed response using `RandomNumbersResponse`; verify by requesting `/random` in tests and asserting a single integer value is returned in `values`.
- [x] 1.3 Implement validation for `min > max`, `count < 1`, and `count > 100` returning HTTP 400 `ErrorResponse` codes/messages; verify with endpoint tests that invalid range and invalid count requests return 400 and the expected error codes.

## 2. Cover spec scenarios with endpoint tests

- [x] 2.1 Add integration tests in `tests/WeatherForecastApi.Tests/WeatherForecastEndpointTests.cs` for omitted query parameters and omitted `count`, verifying defaults are applied and `values` contains exactly one integer in inclusive range `0..100`.
- [x] 2.2 Add integration tests for explicit bounds/count (for example `min=5&max=9&count=3`) verifying HTTP 200, exactly `count` integers, and each value is within inclusive bounds.
- [x] 2.3 Add integration tests for invalid requests (`min=10&max=5`, `count=0`, and `count=101`) verifying HTTP 400 with deterministic `ErrorResponse` codes for range/count validation.
- [x] 2.4 Run `dotnet test tests/WeatherForecastApi.Tests/WeatherForecastApi.Tests.csproj` and verify all tests pass.
