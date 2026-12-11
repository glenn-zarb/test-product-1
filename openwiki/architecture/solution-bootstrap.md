---
type: architecture
title: Solution bootstrap architecture
description: Documents the initial repository architecture around a single canonical .NET solution file and the bootstrap tests that enforce that layout.
tags: [dotnet, solution, bootstrap, testing]
verified:
  - by: openwiki/0.9.0
    at: 2026-12-11T12:15:31.395Z
sources:
  - id: openwiki-source-1bbf131ac9c5f8f606a72632
    resource: repo://Mobby.Counter.sln
  - id: openwiki-source-3eb6ec659492cbdaa248b0a7
    resource: repo://tests/Mobby.Counter.Bootstrap.Tests/UnitTest1.cs
generated: { by: "copilot", at: "2026-12-11T12:15:31.395Z" }
---

## Intent

The repository bootstrap enforces one root-level solution file named `Mobby.Counter.sln` as the canonical entry point for build and test workflows.

## Current structure

`Mobby.Counter.sln` is at the repository root and currently includes a `tests` solution folder with one project, `Mobby.Counter.Bootstrap.Tests`.

This keeps the initial scaffold minimal while still providing automated validation for repository-level layout rules.

## Guardrails

`SolutionBootstrapValidationTests` validates that:

- The repository root has exactly one solution file.
- The only allowed root solution filename is `Mobby.Counter.sln`.
- A non-canonical or additional `.sln` file causes layout validation to fail.

These tests protect the bootstrap contract from accidental drift as more projects are added later.
