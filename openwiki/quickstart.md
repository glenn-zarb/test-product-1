---
type: guide
title: Mobby.Counter Quickstart
description: Build and test the current Mobby.Counter baseline, then extend it with additional projects while preserving shared .NET conventions.
tags: [dotnet, onboarding, solution, bootstrap]
verified:
  - by: openwiki/0.9.0
    at: 2026-12-11T16:01:01.185Z
sources:
  - id: openwiki-source-d25e33f9734d04ce842df6be
    resource: repo://global.json
  - id: openwiki-source-91712bde19a971ac8b4866df
    resource: repo://Mobby.Counter.slnx
  - id: openwiki-source-23775c3de52f3ab95a13cb8b
    resource: repo://README.md
  - id: openwiki-source-28868da463f901577f1c05e0
    resource: repo://src/.gitkeep
  - id: openwiki-source-60d88779571d7ac81171b43e
    resource: repo://src/Mobby.Counter.Domain/Mobby.Counter.Domain.csproj
  - id: openwiki-source-ea70c7347e912eddc3556924
    resource: repo://tests/.gitkeep
  - id: openwiki-source-003c104475e137e709c7d4f2
    resource: repo://tests/Mobby.Counter.Domain.Tests/Mobby.Counter.Domain.Tests.csproj
generated: { by: "copilot", at: "2026-12-11T16:01:01.185Z" }
---

# Mobby.Counter Quickstart

## Prerequisites

Install the .NET SDK version pinned in `global.json` (`11.0.100`, with feature-band roll forward enabled).

## First run from a clean checkout

From the repository root, run:

```bash
dotnet restore
dotnet build
dotnet test
```

The solution file is `Mobby.Counter.slnx` and already includes a domain baseline project and a matching domain test project.

## Repository structure

- `src/` is reserved for application and library projects.
- `tests/` is reserved for automated test projects.
- `src/Mobby.Counter.Domain/` contains shared domain-layer abstractions for entity identity, auditing, and lookup behavior.
- `tests/Mobby.Counter.Domain.Tests/` verifies those domain abstractions.

## Adding a new project

Create projects under the appropriate folder, then add them to `Mobby.Counter.slnx`:

```bash
dotnet new classlib -o src/Mobby.Counter.Core
dotnet sln Mobby.Counter.slnx add src/Mobby.Counter.Core

dotnet new xunit -o tests/Mobby.Counter.Core.Tests
dotnet sln Mobby.Counter.slnx add tests/Mobby.Counter.Core.Tests
```

When generating project files, remove explicit `<TargetFramework>` values so projects inherit repository defaults from `Directory.Build.props`.
