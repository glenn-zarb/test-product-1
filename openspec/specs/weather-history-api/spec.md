# weather-history-api Specification

## Purpose

Provide a stable API contract for retrieving single-date historical weather observations from a configured live upstream provider.

## Requirements

### Requirement: API SHALL expose historical weather endpoint
The system SHALL expose an HTTP GET endpoint at `/weatherhistory` that accepts `location` and `date` query parameters and returns historical weather data in JSON.

#### Scenario: Historical weather request is accepted
- **WHEN** a client sends `GET /weatherhistory` with non-empty `location` and `date` in `yyyy-MM-dd` format
- **THEN** the API responds with HTTP 200 and a JSON historical weather payload for that location and date

### Requirement: API SHALL validate historical weather query parameters
The system SHALL reject historical weather requests with missing or invalid query parameter values.

#### Scenario: Location query is missing or empty
- **WHEN** a client sends `GET /weatherhistory` without a non-empty `location` query value
- **THEN** the API responds with HTTP 400 and an error payload indicating invalid location input

#### Scenario: Date query is missing or invalid
- **WHEN** a client sends `GET /weatherhistory` without a valid `date` in `yyyy-MM-dd` format
- **THEN** the API responds with HTTP 400 and an error payload indicating invalid date input

### Requirement: API SHALL retrieve live historical data from upstream provider
The system SHALL fetch historical weather data from the configured external weather provider for each historical weather request and SHALL not return hard-coded sample values.

#### Scenario: Upstream historical data is successfully retrieved
- **WHEN** the external weather provider returns a successful historical response for the requested location and date
- **THEN** the API returns historical weather values mapped from that live provider response

### Requirement: API SHALL return explicit upstream failure response for history requests
When live historical weather data cannot be retrieved from the configured provider, the system SHALL return an error response that indicates temporary data unavailability.

#### Scenario: Upstream provider is unavailable for historical request
- **WHEN** the external weather provider historical request fails due to timeout, network error, parse failure, or non-success status
- **THEN** the API responds with HTTP 503 and an error payload describing temporary historical weather data unavailability
