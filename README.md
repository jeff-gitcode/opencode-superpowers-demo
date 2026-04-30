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
