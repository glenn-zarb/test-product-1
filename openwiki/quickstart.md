---
type: guide
title: Mobby.Counter Quickstart
description: Run the bootstrap solution from a clean checkout and extend it with new projects while keeping repository-wide defaults intact.
tags: [dotnet, onboarding, solution, bootstrap]
verified:
  - by: openwiki/0.9.0
    at: 2026-12-11T13:26:58.350Z
sources:
  - id: openwiki-source-d25e33f9734d04ce842df6be
    resource: repo://global.json
  - id: openwiki-source-91712bde19a971ac8b4866df
    resource: repo://Mobby.Counter.slnx
  - id: openwiki-source-23775c3de52f3ab95a13cb8b
    resource: repo://README.md
  - id: openwiki-source-28868da463f901577f1c05e0
    resource: repo://src/.gitkeep
  - id: openwiki-source-ea70c7347e912eddc3556924
    resource: repo://tests/.gitkeep
generated: { by: "copilot", at: "2026-12-11T13:26:58.350Z" }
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

The bootstrap solution file is `Mobby.Counter.slnx`. It starts empty by design so teams can add application and test projects incrementally.

## Repository structure

- `src/` is reserved for application and library projects.
- `tests/` is reserved for automated test projects.
- Both directories include `.gitkeep` placeholders so they remain in version control before the first project is created.

## Adding a new project

Create projects under the appropriate folder, then add them to `Mobby.Counter.slnx`:

```bash
dotnet new classlib -o src/Mobby.Counter.Core
dotnet sln Mobby.Counter.slnx add src/Mobby.Counter.Core

dotnet new xunit -o tests/Mobby.Counter.Core.Tests
dotnet sln Mobby.Counter.slnx add tests/Mobby.Counter.Core.Tests
```

When generating project files, remove explicit `<TargetFramework>` values so projects inherit repository defaults from `Directory.Build.props`.
