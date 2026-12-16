# Mobby.Counter

The weather API returns the current temperature estimate for a latitude and longitude.

## Getting started

Install .NET SDK `11.0.100` or a later stable .NET 11.0 SDK, as specified in
`global.json`. Run these commands from the repository root:

```sh
dotnet sln list
dotnet restore
dotnet build
dotnet test
dotnet run --project src/Mobby.Counter.Api -- --urls http://localhost:5080
```

## Current weather

```sh
curl "http://localhost:5080/weather/current?latitude=35.9&longitude=14.5"
```

Example HTTP 200 response:

```json
{"temperatureCelsius":18.5,"source":"Open-Meteo","dataTimeUtc":"2026-12-16T09:00:00Z"}
```

`dataTimeUtc` is the time the provider's estimate represents, not the time of
the request or a guarantee of a recent station measurement. Both coordinates
are required in decimal degrees: latitude from -90 to 90 and longitude from
-180 to 180, inclusive. Invalid coordinates return HTTP 400 without a lookup.
For example, omitting `latitude` produces these problem details fields:

```json
{"status":400,"errors":{"latitude":["Provide a number between -90 and 90 inclusive."]}}
```

Each valid lookup needs outbound HTTPS access to [Open-Meteo](https://open-meteo.com/).
Keep the provider attribution when displaying the data and review its
[usage terms and quotas](https://open-meteo.com/en/terms) before production
or commercial use. The API waits up to five seconds for the provider. A failed
lookup or unusable response returns HTTP 502 with these problem details fields,
never sample or cached weather:

```json
{"title":"Current weather is unavailable","status":502}
```

## Adding a project

For example, create a library and add it to the solution:

```sh
dotnet new classlib -o src/Mobby.Counter.Core
dotnet sln add src/Mobby.Counter.Core
```

Remove `<TargetFramework>` from the generated project file to inherit
`net11.0` from `Directory.Build.props`. The shared settings enable nullable
analysis and treat warnings, including build-enforced `.editorconfig` style
warnings, as errors.

## Adding a package

Declare the version once in an `<ItemGroup>` in `Directory.Packages.props`:

```xml
<PackageVersion Include="Serilog" Version="4.0.0" />
```

Then reference the package in the consuming project's `<ItemGroup>` without
repeating its version:

```xml
<PackageReference Include="Serilog" />
```
