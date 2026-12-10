---
type: "Reference"
title: "Weather Forecast Endpoints"
openwiki_generated: true
---

---
sources:
  - README.md
  - src/WeatherForecastApi/Program.cs
  - src/WeatherForecastApi/Models/WeatherForecastResponse.cs
  - src/WeatherForecastApi/Models/ErrorResponse.cs
  - src/WeatherForecastApi/Services/WeatherProviderClient.cs
---

# Weather Forecast Endpoints

## `GET /weatherforecast`

Returns the current weather forecast for a requested location.

**Query parameters**

- `location` (required): non-empty location text.

**Success response**

- `200 OK` with JSON matching:
  - `location` (`string`)
  - `temperatureC` (`number`)
  - `summary` (`string`)
  - `observedAtUtc` (`string`, ISO-8601 datetime)

**Error responses**

- `400 Bad Request` with `{"code":"invalid_location","message":"A non-empty 'location' query value is required."}` when `location` is missing or blank.
- `503 Service Unavailable` with `{"code":"weather_data_unavailable","message":"Live weather forecast data is temporarily unavailable."}` when the upstream provider times out, fails, or returns a non-success result.

## `GET /weatherforecast/history`

Returns a historical forecast for one location on one date using the live upstream history feed.

**Query parameters**

- `location` (required): non-empty location text.
- `date` (required): `YYYY-MM-DD` and must be a **past UTC date** (today and future dates are rejected).

**Success response**

- `200 OK` with the same payload shape as `/weatherforecast`:
  - `location`
  - `temperatureC`
  - `summary`
  - `observedAtUtc`

For historical responses, `temperatureC` is mapped from the provider's daily average temperature and `observedAtUtc` is mapped from the provider day epoch.

**Error responses**

- `400 Bad Request` with `invalid_location` for missing/blank location.
- `400 Bad Request` with `invalid_date` when `date` is missing, not `YYYY-MM-DD`, or not in the past (UTC).
- `503 Service Unavailable` with `weather_data_unavailable` for upstream timeout/network/non-success/provider payload failures.

