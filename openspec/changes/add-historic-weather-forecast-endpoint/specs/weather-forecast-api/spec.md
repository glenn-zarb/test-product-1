# Spec Delta

## ADDED Requirements

### Requirement: API SHALL expose historical weather endpoint
The system SHALL expose an HTTP GET endpoint at `/weatherforecast/history` that accepts `location` and `date` query values and returns weather data for that historical date.

#### Scenario: Historical forecast request is accepted
- **WHEN** a client sends `GET /weatherforecast/history` with a non-empty `location` and a valid past `date` in `YYYY-MM-DD` format
- **THEN** the API responds with HTTP 200 and a JSON weather payload for that location and date

### Requirement: API SHALL retrieve historical live data from upstream provider
The system SHALL fetch historical weather data from the configured external weather provider for each accepted history request and SHALL not return hard-coded or generated placeholder values.

#### Scenario: Upstream historical data is successfully retrieved
- **WHEN** the external weather provider returns a successful response for the requested location and date
- **THEN** the API returns weather values mapped from that live provider response

### Requirement: API SHALL validate historical request parameters
The system SHALL reject history requests when required query values are missing, malformed, or outside supported history scope.

#### Scenario: Location is missing
- **WHEN** a client sends `GET /weatherforecast/history` without a non-empty `location` query value
- **THEN** the API responds with HTTP 400 and an error payload indicating an invalid location value

#### Scenario: Date is invalid
- **WHEN** a client sends `GET /weatherforecast/history` with a `date` that is missing, not in `YYYY-MM-DD` format, or is in the future
- **THEN** the API responds with HTTP 400 and an error payload indicating an invalid date value

### Requirement: API SHALL return explicit upstream failure response for history requests
When historical weather data cannot be retrieved from the configured provider, the system SHALL return an error response that indicates weather data is temporarily unavailable.

#### Scenario: Upstream provider is unavailable for historical request
- **WHEN** the external weather provider history request fails due to timeout, network error, or non-success status
- **THEN** the API responds with HTTP 503 and an error payload with code `weather_data_unavailable`
