---
type: guide
title: Mobby.Counter quickstart
description: Shows how to build and test the initial Mobby.Counter solution scaffold and explains the repository’s current bootstrap artifacts.
tags: [quickstart, dotnet, build, test]
verified:
  - by: openwiki/0.9.0
    at: 2026-12-11T12:15:31.395Z
sources:
  - id: openwiki-source-1bbf131ac9c5f8f606a72632
    resource: repo://Mobby.Counter.sln
  - id: openwiki-source-3df8146d4ac34e2ddda52690
    resource: repo://tests/Mobby.Counter.Bootstrap.Tests/Mobby.Counter.Bootstrap.Tests.csproj
  - id: openwiki-source-3eb6ec659492cbdaa248b0a7
    resource: repo://tests/Mobby.Counter.Bootstrap.Tests/UnitTest1.cs
generated: { by: "copilot", at: "2026-12-11T12:15:31.395Z" }
---

## Prerequisites

Install a .NET SDK that can build projects targeting `net11.0`.

## Build and test

From the repository root:

```bash
dotnet restore Mobby.Counter.sln
dotnet build Mobby.Counter.sln --nologo
dotnet test Mobby.Counter.sln --nologo
```

## What is currently in the solution

- `Mobby.Counter.sln` at the repository root is the canonical solution file.
- The solution currently includes `tests/Mobby.Counter.Bootstrap.Tests/Mobby.Counter.Bootstrap.Tests.csproj`.
- The test project uses xUnit with `Microsoft.NET.Test.Sdk` and `xunit.runner.visualstudio`.

## Why the tests exist

The bootstrap tests verify repository layout invariants for this initial scaffold, especially that only `Mobby.Counter.sln` exists at the root.
