## ADDED Requirements

### Requirement: Get current weather by city name
The system SHALL return current weather conditions when queried with a city name via the `GET /weather/current` endpoint.

#### Scenario: Valid city name returns weather data
- **WHEN** client sends `GET /weather/current?city=London`
- **THEN** system responds with HTTP 200 and a JSON body containing `temperature`, `feelsLike`, `condition`, `humidity`, `windSpeedKph`, `city`, and `retrievedAt` fields

#### Scenario: Unknown city name returns 404
- **WHEN** client sends `GET /weather/current?city=UnknownPlace`
- **THEN** system responds with HTTP 404 and a JSON error body with a `message` field

### Requirement: Get current weather by coordinates
The system SHALL return current weather conditions when queried with latitude and longitude coordinates.

#### Scenario: Valid coordinates return weather data
- **WHEN** client sends `GET /weather/current?lat=51.5&lon=-0.1`
- **THEN** system responds with HTTP 200 and a JSON body containing current weather fields including `latitude` and `longitude`

#### Scenario: Missing both city and coordinates returns 400
- **WHEN** client sends `GET /weather/current` with neither `city` nor (`lat` and `lon`) parameters
- **THEN** system responds with HTTP 400 and a JSON error body describing the required parameters

#### Scenario: Partial coordinates (lat without lon) returns 400
- **WHEN** client sends `GET /weather/current?lat=51.5` without `lon`
- **THEN** system responds with HTTP 400 and a JSON error body indicating both `lat` and `lon` are required together

### Requirement: Current weather response structure
The system SHALL return current weather in a consistent JSON structure.

#### Scenario: Response includes all required fields
- **WHEN** a valid current weather request is made
- **THEN** the response JSON SHALL include: `city` (string), `temperature` (number, Celsius), `feelsLike` (number, Celsius), `condition` (string, e.g. "Sunny"), `humidity` (integer, percent 0–100), `windSpeedKph` (number), `retrievedAt` (ISO 8601 UTC timestamp)
