## ADDED Requirements

### Requirement: Get weather forecast by city name
The system SHALL return a multi-day weather forecast when queried with a city name via the `GET /weather/forecast` endpoint.

#### Scenario: Valid city name returns forecast data
- **WHEN** client sends `GET /weather/forecast?city=Paris`
- **THEN** system responds with HTTP 200 and a JSON body containing a `city` field and a `days` array with at least one daily forecast entry

#### Scenario: Unknown city name returns 404
- **WHEN** client sends `GET /weather/forecast?city=UnknownPlace`
- **THEN** system responds with HTTP 404 and a JSON error body with a `message` field

### Requirement: Get weather forecast by coordinates
The system SHALL return a multi-day weather forecast when queried with latitude and longitude coordinates.

#### Scenario: Valid coordinates return forecast data
- **WHEN** client sends `GET /weather/forecast?lat=48.85&lon=2.35`
- **THEN** system responds with HTTP 200 and a JSON body with a `days` array of daily forecast entries

#### Scenario: Missing both city and coordinates returns 400
- **WHEN** client sends `GET /weather/forecast` with neither `city` nor (`lat` and `lon`) parameters
- **THEN** system responds with HTTP 400 and a JSON error body describing the required parameters

### Requirement: Forecast day count is configurable
The system SHALL allow the caller to specify how many days of forecast to return.

#### Scenario: Default forecast length
- **WHEN** client requests forecast without a `days` parameter
- **THEN** system returns 7 days of forecast data

#### Scenario: Custom forecast length
- **WHEN** client sends `GET /weather/forecast?city=Tokyo&days=3`
- **THEN** system returns exactly 3 days of forecast data

#### Scenario: Days parameter out of range returns 400
- **WHEN** client sends a `days` value less than 1 or greater than 14
- **THEN** system responds with HTTP 400 and a JSON error body indicating the valid range

### Requirement: Forecast response structure
The system SHALL return forecast data in a consistent JSON structure.

#### Scenario: Each forecast day includes required fields
- **WHEN** a valid forecast request is made
- **THEN** each entry in the `days` array SHALL include: `date` (ISO 8601 date string), `condition` (string), `highTempC` (number), `lowTempC` (number), `precipitationMm` (number), `windSpeedKph` (number)
