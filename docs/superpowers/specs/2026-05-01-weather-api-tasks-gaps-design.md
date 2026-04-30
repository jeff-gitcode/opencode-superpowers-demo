# Design: Closing Gaps in simple-weather-api tasks.md

**Date:** 2026-05-01  
**Change:** `openspec/changes/simple-weather-api`  
**Scope:** Patch missing tasks in `tasks.md` — no changes to proposal, design, or specs

---

## Context

The `tasks.md` for `simple-weather-api` was generated from the proposal, design, and specs artifacts. After review, six tasks were found to be missing or under-specified. This design records what gaps were identified, why they matter, and exactly how `tasks.md` will be updated.

The API is a standalone ASP.NET Core 8 demo (no browser frontend, no CORS needed). It uses controller-based routing, `IWeatherService` abstraction with a null-return contract for not-found, and mock data by default.

---

## Gaps Identified

### 1. No folder structure task
The project setup group (§1) creates the project but never explicitly creates `Controllers/`, `Services/`, and `Models/` subdirectories. Without this, files tend to land in the project root in a flat layout, which is inconsistent with .NET conventions.

### 2. No camelCase JSON configuration task
ASP.NET Core 8 defaults to PascalCase JSON serialization. The specs define camelCase field names (`temperature`, `feelsLike`, etc.). Without an explicit configuration task, the produced JSON will not match the spec.

### 3. `IWeatherService` null-return contract not documented in tasks
Task 3.1 defines the interface signature but does not specify the not-found contract. Controllers need to know to check for `null` and return 404. This decision (null over exception) must be captured in the task so the implementer makes the right choice.

### 4. No `[ProducesResponseType]` tasks for either endpoint
Tasks 4.7 and 5.7 add XML doc comments, but without `[ProducesResponseType]` attributes Swagger only shows the 200 response schema. The 400 and 404 schemas are invisible in the Swagger UI.

### 5. Partial coordinate validation missing from forecast endpoint
Task 4.4 covers `lat`-without-`lon` returning 400 for `/weather/current`. The equivalent task is absent for `/weather/forecast`, despite the spec requiring the same behavior.

### 6. No `dotnet build` step in verification
All verification tasks (§7) are manual smoke tests via Swagger/curl. Without a compile check first, a build failure would surface mid-verification rather than immediately.

---

## Decisions

### Null return contract (not exception, not Result type)
`IWeatherService` methods return `null` when a city or coordinate set is not found. The controller checks for null and returns `NotFound(new ErrorResponse { Message = "..." })`. This is the simplest approach for a demo API with no cross-cutting error handling infrastructure.

### camelCase via `JsonNamingPolicy.CamelCase`
Configure in `Program.cs`:
```csharp
builder.Services.AddControllers()
    .AddJsonOptions(opts =>
        opts.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase);
```
This matches `System.Text.Json` defaults in newer minimal API templates, but must be set explicitly for controller-based APIs.

### `[ProducesResponseType]` with typed responses
Use typed overloads so Swagger generates schemas for error responses:
```csharp
[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CurrentWeatherResponse))]
[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
[ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ErrorResponse))]
```

---

## Changes to tasks.md

### Group 1 — Project Setup (add 2 tasks)

```
- [ ] 1.4 Create project folder structure: Controllers/, Services/, Models/ subdirectories
- [ ] 1.5 Configure camelCase JSON serialization in Program.cs via JsonNamingPolicy.CamelCase
```

### Group 3 — Service Abstraction (update task 3.1 description)

```
- [ ] 3.1 Define IWeatherService interface with methods GetCurrentAsync and GetForecastAsync;
        both return null (not an exception) when the requested city or coordinates are not found
```

### Group 4 — Current Weather Endpoint (add 1 task)

```
- [ ] 4.8 Add [ProducesResponseType] attributes for 200 (CurrentWeatherResponse),
        400 (ErrorResponse), and 404 (ErrorResponse) on the GET /weather/current action
```

### Group 5 — Forecast Endpoint (add 2 tasks, renumber existing)

```
- [ ] 5.5 Return HTTP 400 when only one of lat/lon is provided on GET /weather/forecast
        (existing 5.5–5.7 become 5.6–5.8)
- [ ] 5.9 Add [ProducesResponseType] attributes for 200 (WeatherForecastResponse),
        400 (ErrorResponse), and 404 (ErrorResponse) on the GET /weather/forecast action
```

### Group 7 — Verification (prepend 1 task)

```
- [ ] 7.0 Run dotnet build and confirm zero errors before proceeding with manual tests
```

---

## What is NOT changing

- `proposal.md` — motivation and capabilities are unchanged
- `design.md` — architecture decisions are unchanged
- `specs/` — requirements and scenarios are unchanged
- Task groups 2 (Data Models), 6 (Live Integration) — no gaps found
- Task count before: 27. After: 33.
