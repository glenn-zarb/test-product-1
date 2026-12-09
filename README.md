# test-product-1

## Weather Forecast API

This repository contains an ASP.NET Core Web API in `src/WeatherForecastApi` with a live weather endpoint:

- `GET /weatherforecast?location=<location>`

### Required configuration

Set these configuration values before running the API:

- `WeatherProvider:BaseUrl` (for example `https://api.weatherapi.com/`)
- `WeatherProvider:ApiKey`
- `WeatherProvider:TimeoutSeconds` (optional, defaults to `10`)

The application validates `WeatherProvider` settings at startup and fails fast when required values are missing.

### Run

```bash
dotnet run --project src/WeatherForecastApi/WeatherForecastApi.csproj
```

### Build and test

```bash
dotnet build WeatherForecastApi.slnx
dotnet test WeatherForecastApi.slnx
```
