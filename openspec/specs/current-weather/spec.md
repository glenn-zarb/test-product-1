# current-weather Specification

## Purpose

Let callers retrieve the current temperature at known coordinates and judge its freshness from the source and data timestamp.

## Requirements

### Requirement: Current temperature at coordinates

The .NET web API SHALL serve `GET /weather/current` with `latitude` and `longitude` query parameters. On success it SHALL return HTTP 200 and a JSON object containing `temperatureCelsius` (number), `source` (provider name), and `dataTimeUtc` (ISO 8601 UTC timestamp) from the provider's latest current conditions for those coordinates.

#### Scenario: Provider reports a current estimate

- **WHEN** a caller requests `/weather/current?latitude=35.9&longitude=14.5` and the provider reports a current estimate of 18.5 Celsius for that location as of `2026-12-16T09:00:00Z`
- **THEN** the response is HTTP 200 with `temperatureCelsius` equal to `18.5`, `source` naming that provider, and `dataTimeUtc` representing `2026-12-16T09:00:00Z`, not the request time.

### Requirement: Coordinate validation

The endpoint SHALL require two finite numeric coordinates in decimal degrees, accepting latitude from -90 through 90 and longitude from -180 through 180, inclusive. Invalid input SHALL return HTTP 400 and identify the invalid or missing parameter without querying the provider.

#### Scenario: Missing or invalid coordinate

- **WHEN** either parameter is absent, blank, nonnumeric, nonfinite, or outside its allowed range
- **THEN** the response is HTTP 400 and identifies the offending parameter without making a weather lookup.

#### Scenario: Coordinates at the limits

- **WHEN** a caller requests latitude -90 and longitude 180 and the provider supplies current conditions there
- **THEN** the endpoint returns HTTP 200 with those conditions.

### Requirement: Unavailable current conditions

If the provider is unreachable, times out, or does not supply usable current conditions, the endpoint SHALL return HTTP 502 with an error indicating that current weather is unavailable. It SHALL NOT return fabricated weather values.

#### Scenario: Provider does not respond

- **WHEN** a caller supplies valid coordinates but the weather provider times out
- **THEN** the response is HTTP 502 and reports that current weather is unavailable rather than returning a temperature.

#### Scenario: Provider omits the data time

- **WHEN** the provider returns a temperature without a usable data timestamp
- **THEN** the response is HTTP 502 rather than a success with an invented timestamp.
