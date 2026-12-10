# weather-forecast-api Specification

## Purpose

Provide a stable API contract for serving weather forecasts from a live upstream weather provider so clients receive current weather data through a consistent response format.

## Requirements

### Requirement: API SHALL expose weather forecast endpoint
The system SHALL expose an HTTP GET endpoint at `/weatherforecast` that accepts a location query and returns weather forecast data in JSON.

#### Scenario: Forecast request is accepted
- **WHEN** a client sends `GET /weatherforecast` with a non-empty `location` query value
- **THEN** the API responds with HTTP 200 and a JSON forecast payload for that location

### Requirement: API SHALL retrieve live data from upstream provider
The system SHALL fetch forecast data from a configured external weather provider for each forecast request and SHALL not return hard-coded sample forecast values.

#### Scenario: Upstream data is successfully retrieved
- **WHEN** the external weather provider returns a successful response for the requested location
- **THEN** the API returns forecast values mapped from that live provider response

### Requirement: API SHALL return explicit upstream failure response
When live weather data cannot be retrieved from the configured provider, the system SHALL return an error response that indicates live forecast data is temporarily unavailable.

#### Scenario: Upstream provider is unavailable
- **WHEN** the external weather provider request fails due to timeout, network error, or non-success status
- **THEN** the API responds with HTTP 503 and an error payload describing temporary weather data unavailability

### Requirement: API SHALL require provider configuration
The system SHALL require provider configuration values for base endpoint and API credentials at startup before accepting forecast requests.

#### Scenario: Required provider configuration is missing
- **WHEN** the application starts without required weather provider configuration values
- **THEN** the application fails startup with a configuration error and does not serve the forecast endpoint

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
