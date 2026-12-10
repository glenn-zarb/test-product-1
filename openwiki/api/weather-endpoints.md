---
type: api
title: Weather Endpoints
description: Minimal API contracts for current weather, weather history, and random number generation, including validation and failure behavior.
tags: [api, weather, integration]
verified:
  - by: openwiki/0.9.0
    at: 2026-12-10T16:54:22.277Z
sources:
  - id: openwiki-source-e46c8c1f24f81bbc64a812f5
    resource: repo://src/WeatherForecastApi/Models/RandomNumbersResponse.cs
  - id: openwiki-source-30d103e0c0283b19298a81be
    resource: repo://src/WeatherForecastApi/Models/WeatherHistoryResponse.cs
  - id: openwiki-source-4acb3b8c8581d4c423aee58c
    resource: repo://src/WeatherForecastApi/Program.cs
  - id: openwiki-source-85fef017549c4e55960898e0
    resource: repo://src/WeatherForecastApi/Services/IWeatherProviderClient.cs
  - id: openwiki-source-7ebbc847b7143e06bf3cf49c
    resource: repo://src/WeatherForecastApi/Services/WeatherProviderClient.cs
  - id: openwiki-source-b9fe502d443f4c5c4e8f1b8b
    resource: repo://tests/WeatherForecastApi.Tests/WeatherForecastEndpointTests.cs
generated: { by: "copilot", at: "2026-12-10T16:54:22.277Z" }
---

# Weather endpoints

The API exposes three additive GET endpoints:

- `/weatherforecast` for current conditions by `location`.
- `/weatherhistory` for historical daily conditions by `location` and `date` (`yyyy-MM-dd`).
- `/random` for generated integer values with optional `min`, `max`, and `count` query parameters.

All endpoints are implemented in the minimal API host and return typed success/error responses.

## Request validation and error contract

`location` is required and must be non-empty for both routes.  
`/weatherhistory` also requires `date` in `yyyy-MM-dd`; invalid or missing values return HTTP 400 with `invalid_date`.

`/random` applies defaults of `min=0`, `max=100`, and `count=1` when omitted, and returns HTTP 400 for invalid inputs:

- `invalid_range` when `min > max`.
- `invalid_count` when `count < 1` or `count > 100`.

When the upstream weather provider cannot be reached, times out, returns non-success status, or returns malformed/missing required data, weather handlers map this to HTTP 503 with error code `weather_data_unavailable`.

## Upstream integration flow

The weather client abstraction defines separate operations for current and historical data:

- `GetForecastAsync(location, cancellationToken)` requests `v1/current.json`.
- `GetHistoryAsync(location, date, cancellationToken)` requests `v1/history.json` with `dt=<yyyy-MM-dd>`.

The history mapping produces a `WeatherHistoryResponse` containing:

- `Location`
- `Date`
- `AverageTemperatureC`
- `MaxWindKph`
- `TotalPrecipitationMm`
- `Summary`

The provider response is treated as unavailable unless all required fields for this contract are present and parse correctly.

## Random number generation contract

`/random` returns `200 OK` with `RandomNumbersResponse`, shaped as `{ "values": [ ... ] }`.  
Generation uses an inclusive range (`min` and `max` can both appear in output), and the returned array length equals `count`.

Integration tests cover default behavior, explicit bounds/count, and validation failures for invalid ranges and counts.
