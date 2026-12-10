---
type: api
title: Weather Endpoints
description: Minimal API contracts for current and historical weather retrieval, including validation and upstream failure behavior.
tags: [api, weather, integration]
verified:
  - by: openwiki/0.9.0
    at: 2026-12-10T14:44:59.200Z
sources:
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
generated: { by: "copilot", at: "2026-12-10T14:44:59.200Z" }
---

# Weather endpoints

The API exposes two additive GET endpoints:

- `/weatherforecast` for current conditions by `location`.
- `/weatherhistory` for historical daily conditions by `location` and `date` (`yyyy-MM-dd`).

Both endpoints are implemented in the minimal API host and return typed success/error responses.

## Request validation and error contract

`location` is required and must be non-empty for both routes.  
`/weatherhistory` also requires `date` in `yyyy-MM-dd`; invalid or missing values return HTTP 400 with `invalid_date`.

When the upstream weather provider cannot be reached, times out, returns non-success status, or returns malformed/missing required data, handlers map this to HTTP 503 with error code `weather_data_unavailable`.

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
