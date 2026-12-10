# Tasks

## 1. History endpoint contract and input validation

- [ ] 1.1 Add `GET /weatherforecast/history` in `Program.cs` with required `location` and `date` query inputs, and verify with an integration test that a valid past-date request returns HTTP 200 with JSON weather payload.
- [ ] 1.2 Implement location validation for the history route (missing/empty `location` returns HTTP 400 with `invalid_location`), and verify with an integration test for missing location.
- [ ] 1.3 Implement date validation for the history route (missing date, non-`YYYY-MM-DD` date, and future date return HTTP 400 with `invalid_date`), and verify with integration tests that cover each invalid-date case.

## 2. Historical provider integration and upstream failure handling

- [ ] 2.1 Extend `IWeatherProviderClient` and `WeatherProviderClient` with a history retrieval method that calls the upstream historical endpoint and maps provider fields into `WeatherForecastResponse`, and verify with a test asserting mapped history values come from provider response content.
- [ ] 2.2 Ensure history requests use live upstream calls (not static/generated values) with provider query parameters for location/date, and verify with a test that inspects the outbound request URI path/query for the history call.
- [ ] 2.3 Map upstream timeout, network, and non-success status failures during history retrieval to HTTP 503 with `weather_data_unavailable`, and verify with integration tests for each failure mode.

## 3. Regression coverage and documentation

- [ ] 3.1 Preserve existing `/weatherforecast` behavior while adding history support, and verify by running the existing current-forecast endpoint tests unchanged.
- [ ] 3.2 Update `README.md` with `/weatherforecast/history` usage and date rules (`YYYY-MM-DD`, past date only), and verify the documented endpoint contract matches implemented route and validation behavior.
