# OpenCode + Superpowers + OpenSpec Demo

This repository demonstrates using [OpenCode](https://opencode.ai) with two complementary AI enhancement layers:

- **[Superpowers](https://github.com/obra/superpowers)** — a skill system that gives OpenCode structured workflows for common engineering tasks
- **[OpenSpec](https://github.com/Fission-AI/OpenSpec)** — a spec-driven development system that integrates directly into OpenCode via skills and slash commands

## What Was Set Up

### Superpowers Skills

Superpowers injects skills into OpenCode's context. Skills are loaded on demand and override default behavior with disciplined workflows. Skills active in this session include:

| Skill | Purpose |
|---|---|
| `brainstorming` | Explore intent and design before any implementation |
| `test-driven-development` | Write tests before writing code |
| `systematic-debugging` | Structured approach to bugs and failures |
| `verification-before-completion` | Verify work actually passes before claiming done |
| `writing-plans` | Break multi-step tasks into written plans |
| `requesting-code-review` | Structured review before merging |
| `using-git-worktrees` | Isolated workspaces for feature branches |
| `subagent-driven-development` | Parallel execution of independent tasks |

### OpenSpec

OpenSpec was initialized with `openspec init --tools opencode`, which installed 4 skills and 4 slash commands into `.opencode/`.

**Slash commands:**

| Command | Description |
|---|---|
| `/opsx:propose` | Propose a new change — creates `proposal.md`, `design.md`, and `tasks.md` |
| `/opsx:apply` | Begin implementing an approved change |
| `/opsx:archive` | Archive a completed change and update main specs |
| `/opsx:explore` | Explore existing specs and changes |

**Project structure:**

```
openspec/
  changes/   # Active change proposals (one directory per change)
  specs/     # Living specifications for the project
.opencode/
  command/   # OpenCode slash command definitions
  skills/    # OpenSpec skill files loaded by OpenCode
```

## What Was Built

### Simple Weather API

A complete ASP.NET Core 8 REST API built end-to-end using OpenSpec + Superpowers workflows.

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
# Swagger UI available at http://localhost:5000/swagger
```

**Live data (optional):**

By default the API returns mock data. To switch to real Open-Meteo data (no API key required), set in `WeatherApi/appsettings.json`:

```json
"Weather": {
  "UseLiveData": true
}
```

**Supported cities (mock + live):** London, Paris, Tokyo, New York, Sydney

**Project layout:**

```
WeatherApi/
  Controllers/WeatherController.cs   # GET /weather/current + /weather/forecast
  Models/                            # Response model classes
  Services/IWeatherService.cs        # Service abstraction
  Services/MockWeatherService.cs     # Static/random mock data
  Services/OpenMeteoWeatherService.cs # Live Open-Meteo integration
  Program.cs                         # DI, camelCase JSON, Swagger
openspec/changes/simple-weather-api/ # Proposal, design, specs, tasks
```

## Getting Started

### Propose a change

```
/opsx:propose "describe what you want to build"
```

OpenSpec will create a scaffolded change with a proposal, design, and task breakdown — all before a single line of code is written.

### Implement it

```
/opsx:apply
```

### Archive when done

```
/opsx:archive
```

## Learn More

- OpenCode docs: https://opencode.ai/docs
- Superpowers: https://github.com/obra/superpowers
- OpenSpec: https://github.com/Fission-AI/OpenSpec
