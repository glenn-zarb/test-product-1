# Tasks

## 1. Add the historical endpoint contract and request validation

- [x] 1.1 Add a history response model and extend `IWeatherProviderClient` with a history-fetch method, then verify the solution compiles with `dotnet test tests\\WeatherForecastApi.Tests\\WeatherForecastApi.Tests.csproj --no-build` after a build.
- [x] 1.2 Implement `GET /weatherhistory` in `Program.cs` with required `location` and exact `yyyy-MM-dd` `date` validation and 400 `ErrorResponse` codes/messages for invalid location/date, then verify with integration tests that missing/empty `location` and missing/invalid `date` each return HTTP 400.

## 2. Implement live upstream historical data retrieval

- [x] 2.1 Implement `WeatherProviderClient` history retrieval against WeatherAPI `v1/history.json` using `q`, `dt`, and configured `key`, map required provider fields into the history response DTO, and verify with an integration test that `GET /weatherhistory` returns HTTP 200 with mapped live-provider-derived values (no hard-coded payload).
- [x] 2.2 Normalize history upstream timeout, network failure, non-success status, and parse/missing-field failures to `WeatherProviderUnavailableException` and endpoint HTTP 503 temporary-unavailability error payload, then verify with integration tests covering each failure mode.

## 3. Protect existing behavior and validate OpenSpec artifacts

- [x] 3.1 Verify regression safety by running `dotnet test tests\\WeatherForecastApi.Tests\\WeatherForecastApi.Tests.csproj` and confirming existing `/weatherforecast` tests still pass alongside new history tests.
- [x] 3.2 Verify planning artifacts with `openspec validate add-historic-weather-forecast-endpoint --strict` and confirm no validation errors.
