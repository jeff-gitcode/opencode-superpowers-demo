## Why

This project needs a simple, self-contained Weather API built in ASP.NET Core to demonstrate REST API patterns, serve as a learning reference, or act as a backend for a weather-related frontend. A minimal but well-structured API provides a foundation that can be extended with real data sources later.

## What Changes

- New ASP.NET Core Web API project (`WeatherApi`) with .NET 8 minimal API or controller-based approach
- `GET /weather/current` endpoint returning current weather data for a given location (mocked or from a free provider)
- `GET /weather/forecast` endpoint returning a multi-day forecast for a given location
- Weather data model (temperature, conditions, humidity, wind speed)
- Swagger/OpenAPI documentation enabled by default

## Capabilities

### New Capabilities
- `weather-current`: Retrieve current weather conditions for a specified location (city name or coordinates)
- `weather-forecast`: Retrieve a multi-day weather forecast for a specified location

### Modified Capabilities

## Impact

- New ASP.NET Core project; no existing code is modified
- Requires .NET 8 SDK
- Optional: external HTTP dependency on a free weather API (e.g., Open-Meteo) or static mock data
