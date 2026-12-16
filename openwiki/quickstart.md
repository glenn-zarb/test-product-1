---
type: quickstart
title: Mobby.Counter quickstart
description: Run the .NET weather API locally, request a current temperature by coordinates, and interpret its timestamp and error responses.
tags: [dotnet, solution, setup, weather, api]
verified:
  - by: openwiki/0.9.0
    at: 2026-12-16T10:38:55.047Z
sources:
  - id: openwiki-source-1601dc4304e3854313f15d32
    resource: repo://Directory.Build.props
  - id: openwiki-source-ded4995a1847efcad19b2be1
    resource: repo://Directory.Packages.props
  - id: openwiki-source-d25e33f9734d04ce842df6be
    resource: repo://global.json
  - id: openwiki-source-91712bde19a971ac8b4866df
    resource: repo://Mobby.Counter.slnx
  - id: openwiki-source-23775c3de52f3ab95a13cb8b
    resource: repo://README.md
  - id: openwiki-source-00e3f6af9e7fcae1a54d8934
    resource: repo://src/Mobby.Counter.Api/OpenMeteoClient.cs
  - id: openwiki-source-e1b97d5f61bb4e19c658607d
    resource: repo://src/Mobby.Counter.Api/Program.cs
  - id: openwiki-source-afe3d85c75dba4f33dac1ede
    resource: repo://tests/Mobby.Counter.Api.Tests/CurrentWeatherTests.cs
  - id: openwiki-source-fdf7ac92b0218aadd41ea19a
    resource: repo://tests/Mobby.Counter.Api.Tests/Mobby.Counter.Api.Tests.csproj
generated: { by: "copilot", at: "2026-12-16T10:38:55.047Z" }
---

# Mobby.Counter quickstart

## Run the API

Install stable .NET SDK `11.0.100` or a later stable `11.0` SDK. If SDK resolution fails, compare `dotnet --list-sdks` with `global.json`, which excludes prereleases. From the repository root, run:

```sh
dotnet sln list
dotnet restore
dotnet build
dotnet test
dotnet run --project src/Mobby.Counter.Api -- --urls http://localhost:5080
```

`dotnet sln list` finds `Mobby.Counter.slnx` and lists the API and its test project. The endpoint tests replace the outbound HTTP handler: they exercise the API without contacting Open-Meteo. A live request needs outbound HTTPS access to `api.open-meteo.com`.

## Request current weather

With the API running, use a second terminal:

```sh
curl "http://localhost:5080/weather/current?latitude=35.9&longitude=14.5"
```

A valid request makes one lookup for Open-Meteo's current temperature at two metres. Example HTTP 200 response:

```json
{"temperatureCelsius":18.5,"source":"Open-Meteo","dataTimeUtc":"2026-12-16T09:00:00Z"}
```

`dataTimeUtc` is the UTC time the provider's estimate represents, not the time you sent the request. The API does not promise a station measurement or enforce a maximum data age.

| Status | What it means |
| --- | --- |
| 400 | Check the `errors` entries for `latitude` and `longitude`. Both must be finite numbers in decimal degrees: latitude from -90 to 90 and longitude from -180 to 180, inclusive. Invalid input never reaches the provider. |
| 502 | `Current weather is unavailable`: the upstream lookup failed, exceeded the five-second timeout, or returned unusable data such as a missing timestamp or incorrect temperature unit. No cached or sample temperature is substituted. |

## Add a project or dependency

Use `src` for libraries and applications and `tests` for test projects. To add a library, for example:

```sh
dotnet new classlib -o src/Mobby.Counter.Core
dotnet sln add src/Mobby.Counter.Core
```

Remove the generated project's `TargetFramework` property to inherit `net11.0` from `Directory.Build.props`. The shared settings enable nullable analysis, enforce code style during builds, and treat warnings as errors.

Declare dependency versions with `PackageVersion` in `Directory.Packages.props`. Use a `PackageReference` without a version in each consuming project.
