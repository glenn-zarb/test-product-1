# random-number-api Specification

## Purpose

Provide a stable API contract for generating random integer values so clients can request one or more bounded numbers through a consistent endpoint.

## Requirements

### Requirement: API SHALL expose random number endpoint
The system SHALL expose an HTTP GET endpoint at `/random` that accepts optional `min`, `max`, and `count` query parameters and returns generated random integers in JSON.

#### Scenario: Random number request is accepted
- **WHEN** a client sends `GET /random` with valid query values
- **THEN** the API responds with HTTP 200 and a JSON payload containing generated integer values

### Requirement: API SHALL return a consistent response shape
The system SHALL return generated values using a `values` array property for every successful `/random` response, including single-value requests.

#### Scenario: Single random value request
- **WHEN** a client sends `GET /random` without `count`
- **THEN** the API responds with HTTP 200 and a `values` array containing exactly one integer

### Requirement: API SHALL apply default random query values
When query parameters are omitted, the system SHALL default `min` to `0`, `max` to `100`, and `count` to `1`.

#### Scenario: All query parameters omitted
- **WHEN** a client sends `GET /random` without `min`, `max`, or `count`
- **THEN** the API returns one integer in the inclusive range from 0 to 100

### Requirement: API SHALL enforce range and count validation
The system SHALL reject `/random` requests when `min` is greater than `max`, when `count` is less than 1, or when `count` is greater than 100.

#### Scenario: Invalid range
- **WHEN** a client sends `GET /random?min=10&max=5`
- **THEN** the API responds with HTTP 400 and an error payload indicating invalid range input

#### Scenario: Invalid count
- **WHEN** a client sends `GET /random?count=0`
- **THEN** the API responds with HTTP 400 and an error payload indicating invalid count input

### Requirement: API SHALL honor requested bounds and count
For valid requests, the system SHALL return exactly `count` integers, and every generated value SHALL be within the inclusive bounds defined by `min` and `max`.

#### Scenario: Multiple values with explicit bounds
- **WHEN** a client sends `GET /random?min=5&max=9&count=3`
- **THEN** the API responds with HTTP 200 and exactly three integers, each between 5 and 9 inclusive
