## Context

A new ASP.NET Core 8 Web API project providing weather data (current conditions and multi-day forecasts) via a clean REST interface. The project starts with mocked/static data so it runs without external dependencies, with a clear integration point for a real weather data source (e.g., Open-Meteo, a free no-auth API).

## Goals / Non-Goals

**Goals:**
- Minimal, runnable ASP.NET Core 8 Web API with two endpoints
- Clean project structure suitable for extension
- Swagger/OpenAPI UI available in development
- Query by city name or lat/lon coordinates
- Return structured JSON weather data

**Non-Goals:**
- Authentication or authorization
- Persistent storage or database
- User accounts or rate limiting
- Real-time WebSocket feeds
- Unit test suite (can be added later)

## Decisions

### 1. Minimal API vs. Controller-based
**Decision**: Use controller-based approach (`[ApiController]` + `ControllerBase`).  
**Rationale**: More familiar to .NET developers, better scaffolding support, cleaner separation when adding more endpoints later. Minimal API is slightly simpler for trivial cases but less organized as the API grows.  
**Alternative**: Minimal API (`app.MapGet(...)`) — acceptable for a demo but harder to extend.

### 2. Data source: Mock vs. live
**Decision**: Default to static mock data with an `IWeatherService` abstraction. Provide an optional `OpenMeteoWeatherService` implementation that calls Open-Meteo (free, no API key).  
**Rationale**: The mock makes the API runnable with zero configuration. The abstraction keeps real integration clean and opt-in via configuration.  
**Alternative**: Hard-code a live HTTP call — simpler but breaks offline use and tests.

### 3. Location input
**Decision**: Accept `?city=London` OR `?lat=51.5&lon=-0.1` query parameters. City names are resolved to coordinates using a simple static lookup table for mock mode; passed directly to Open-Meteo for live mode.  
**Rationale**: Both formats are common; supporting both makes the API more usable without significant added complexity.

### 4. Response shape
**Decision**: Return a flat JSON object for current weather; an array of daily objects for forecast. Use `System.Text.Json` (default in ASP.NET Core 8).  
**Rationale**: Keeps the response shape simple and easy to consume. No need for a wrapper envelope for this scope.

## Risks / Trade-offs

- **Mock data is static** → Not realistic for demos requiring dynamic data. Mitigation: easy to swap to live service via `appsettings.json` flag.
- **City name lookup is limited** → Only pre-seeded cities resolve in mock mode. Mitigation: document this clearly; live mode handles arbitrary cities.
- **No versioning** → Adding `/v2` later requires a refactor. Mitigation: acceptable for a simple demo API; note as a future concern.
- **Open-Meteo dependency** → External HTTP call can fail. Mitigation: wrap in try/catch and return a 503 with a meaningful error message.
