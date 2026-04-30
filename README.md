# OpenCode + Superpowers + OpenSpec Demo

This repository demonstrates using [OpenCode](https://opencode.ai) with two complementary AI enhancement layers:

- **[Superpowers](https://github.com/obra/superpowers)** — a skill system that gives OpenCode structured workflows for common engineering tasks
- **[OpenSpec](https://github.com/Fission-AI/OpenSpec)** — a spec-driven development system that integrates directly into OpenCode via skills and slash commands

## How This Was Built

This repo was created in a single OpenCode session. Here is the full workflow that was followed — every step was driven by skills or slash commands, not ad-hoc prompting.

### 1. Propose the change (`/opsx:propose`)

The session started with:

```
/opsx:propose "simple weather REST API in ASP.NET Core"
```

OpenSpec generated four artifacts before any code was written:

- `openspec/changes/simple-weather-api/proposal.md` — what to build and why
- `openspec/changes/simple-weather-api/design.md` — architecture decisions (controller-based, camelCase JSON, mock-first with live opt-in)
- `openspec/changes/simple-weather-api/specs/weather-current/spec.md` — requirements for `GET /weather/current`
- `openspec/changes/simple-weather-api/specs/weather-forecast/spec.md` — requirements for `GET /weather/forecast`
- `openspec/changes/simple-weather-api/tasks.md` — 42-item implementation checklist

### 2. Brainstorm gaps (`brainstorming` skill)

Before writing code, the `brainstorming` skill was invoked to review the generated tasks for gaps. It found 6 missing concerns:

- No `.gitignore`
- No `bin`/`obj` exclusion
- No `[ProducesResponseType]` attributes for Swagger schema visibility
- No `dotnet build` verification step in the task list
- Partial-coordinates validation not specified (`lat` without `lon`)
- `days` range validation not specified for the forecast endpoint

A gap-patch plan was written to `docs/superpowers/plans/` and a design doc to `docs/superpowers/specs/`, then 7 new tasks were added to `tasks.md` before implementation began.

### 3. Implement with subagents (`subagent-driven-development` skill)

The `subagent-driven-development` skill broke the 42-task checklist into 7 independent groups and dispatched each as a parallel subagent:

| Group | Tasks | What was built |
|---|---|---|
| 1 | 1.1–1.5 | `dotnet new webapi`, folder structure, `Program.cs`, `.gitignore` |
| 2 | 2.1–2.4 | `CurrentWeatherResponse`, `ForecastDayResponse`, `WeatherForecastResponse`, `ErrorResponse` models |
| 3 | 3.1–3.4 | `IWeatherService` interface, `MockWeatherService`, DI registration |
| 4 | 4.1–4.8 | `GET /weather/current` with full validation and `[ProducesResponseType]` |
| 5 | 5.1–5.9 | `GET /weather/forecast` with `days` range check and `[ProducesResponseType]` |
| 6 | 6.1–6.4 | `OpenMeteoWeatherService` (live data), `Weather:UseLiveData` config flag |
| 7 | 7.1–7.8 | End-to-end smoke tests: all 8 HTTP scenarios verified |

Each group was followed by an independent spec review subagent that read the actual files and confirmed compliance before the next group began.

### 4. Verify before claiming done (`verification-before-completion` skill)

Group 7 ran 8 curl requests against the running API and confirmed every status code and response body matched the spec exactly. Tasks were only marked `[x]` after verification passed.

### 5. Finish the branch (`finishing-a-development-branch` skill)

The `finishing-a-development-branch` skill presented structured options (merge / PR / keep / discard). Since all work was committed directly to `master`, the branch was already integrated — no merge step needed.

---

## What Was Built

### Simple Weather API

A complete ASP.NET Core 8 REST API with mock and live data modes.

**Endpoints:**

| Method | Path | Description |
|---|---|---|
| `GET` | `/weather/current` | Current conditions for a city or coordinates |
| `GET` | `/weather/forecast` | Multi-day forecast (1–14 days, default 7) |

**Query parameters (both endpoints):**

| Parameter | Type | Notes |
|---|---|---|
| `city` | string | e.g. `London`, `Tokyo` |
| `lat` + `lon` | double | Required together; mutually exclusive with `city` |
| `days` | int | Forecast only; 1–14, defaults to 7 |

**Running the API:**

```bash
export PATH="$HOME/.dotnet:$PATH"
dotnet run --project WeatherApi
# Swagger UI at http://localhost:5000/swagger
```

**Live data (optional):**

By default the API returns mock data. To switch to real Open-Meteo data (no API key required):

```json
// WeatherApi/appsettings.json
"Weather": {
  "UseLiveData": true
}
```

**Supported cities:** London, Paris, Tokyo, New York, Sydney

**Project layout:**

```
WeatherApi/
  Controllers/WeatherController.cs    # GET /weather/current + /weather/forecast
  Models/                             # Response model classes
  Services/IWeatherService.cs         # Service abstraction
  Services/MockWeatherService.cs      # Static/random mock data
  Services/OpenMeteoWeatherService.cs # Live Open-Meteo integration
  Program.cs                          # DI, camelCase JSON, Swagger
openspec/changes/simple-weather-api/  # Proposal, design, specs, tasks (42 tasks)
docs/superpowers/                     # Brainstorming design doc + gap-patch plan
```

---

## Setup

### Superpowers Skills

Superpowers injects skills into OpenCode's context. Skills are loaded on demand and override default behavior with disciplined workflows. Skills used in this session:

| Skill | When it was used |
|---|---|
| `brainstorming` | Gap analysis of generated tasks before implementation |
| `writing-plans` | Gap-patch plan before adding new tasks |
| `subagent-driven-development` | Parallel execution of 7 independent task groups |
| `verification-before-completion` | Smoke-test verification before marking Group 7 done |
| `finishing-a-development-branch` | Structured branch completion options |
| `using-superpowers` | Active throughout — enforces skill invocation discipline |

### OpenSpec

OpenSpec was initialized with `openspec init --tools opencode`, which installed 4 skills and 4 slash commands into `.opencode/`.

**Slash commands:**

| Command | Description |
|---|---|
| `/opsx:propose` | Propose a new change — creates `proposal.md`, `design.md`, specs, and `tasks.md` |
| `/opsx:apply` | Begin implementing an approved change |
| `/opsx:archive` | Archive a completed change and update main specs |
| `/opsx:explore` | Explore existing specs and changes |

**Directory structure:**

```
openspec/
  changes/   # Active change proposals (one directory per change)
  specs/     # Living specifications for the project
.opencode/
  command/   # OpenCode slash command definitions
  skills/    # OpenSpec skill files loaded by OpenCode
```

---

## Learn More

- OpenCode docs: https://opencode.ai/docs
- Superpowers: https://github.com/obra/superpowers
- OpenSpec: https://github.com/Fission-AI/OpenSpec
