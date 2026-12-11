---
type: guide
title: Quickstart
description: Shows how to discover and run the Mobby.Counter solution using standard dotnet CLI commands.
tags: [quickstart, dotnet, onboarding]
verified:
  - by: openwiki/0.9.0
    at: 2026-12-11T12:31:10.199Z
sources:
  - id: openwiki-source-91712bde19a971ac8b4866df
    resource: repo://Mobby.Counter.slnx
  - id: openwiki-source-c8ccc7c0f46d8354e138dbd6
    resource: repo://openspec/changes/archive/2026-12-11-create-mobby-counter-solution/design.md
  - id: openwiki-source-301db6068d06c6f21faac6fa
    resource: repo://openspec/specs/mobby-counter-solution/spec.md
generated: { by: "copilot", at: "2026-12-11T12:31:10.199Z" }
---

# Prerequisites

- .NET SDK installed (`dotnet --version`)
- Repository checked out locally

# Find the canonical solution

From the repository root, use:

```bash
dotnet sln Mobby.Counter.slnx list
```

This confirms the solution file is readable by the CLI.

# Build and test

Run from the repository root:

```bash
dotnet build Mobby.Counter.slnx
dotnet test Mobby.Counter.slnx
```

# What to expect at this stage

`Mobby.Counter.slnx` is intentionally minimal as the baseline product solution scaffold. Because there are no projects yet, restore/build/test output can include informational warnings about no projects to restore or run, while still succeeding.
