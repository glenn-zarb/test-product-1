---
type: architecture
title: Build and Package Baseline
description: Repository-wide .NET defaults ensure new projects share one target framework, strict compiler settings, and centrally managed package versions.
tags: [dotnet, msbuild, packages, standards]
verified:
  - by: openwiki/0.9.0
    at: 2026-12-11T13:26:58.350Z
sources:
  - id: openwiki-source-ea70eb6c045047448e446296
    resource: repo://.gitignore
  - id: openwiki-source-1601dc4304e3854313f15d32
    resource: repo://Directory.Build.props
  - id: openwiki-source-ded4995a1847efcad19b2be1
    resource: repo://Directory.Packages.props
generated: { by: "copilot", at: "2026-12-11T13:26:58.350Z" }
---

# Build and Package Baseline

## Repository-wide build defaults

`Directory.Build.props` applies to all SDK-style projects under the repository root. New projects inherit:

- `net11.0` as the default target framework
- Nullable reference types and implicit usings enabled
- `TreatWarningsAsErrors` and `EnforceCodeStyleInBuild` enabled so build warnings and code-style warnings fail CI early
- Latest language and analyzer levels

Because these settings are centralized, individual project files should only override them when a project has a documented, intentional exception.

## Central package version management

`Directory.Packages.props` turns on central package management (`ManagePackageVersionsCentrally`) and transitive pinning (`CentralPackageTransitivePinningEnabled`). Package versions are declared once in this file and consumed from project files without per-project version duplication.

This keeps dependency versions consistent across `src/` and `tests/` projects and reduces version drift as the solution grows.

## Style and repository hygiene

`.editorconfig` defines default indentation and language style expectations for .NET files, while `.gitignore` excludes generated artifacts such as `bin/`, `obj/`, and `.vs/` directories.

Combined with warning-as-error settings, this baseline gives contributors immediate feedback and keeps commits focused on source changes instead of local tooling output.
