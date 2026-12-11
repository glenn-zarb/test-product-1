---
type: architecture
title: Build and Package Baseline
description: Repository-wide .NET defaults and central package versioning keep all current and future projects aligned on framework, analyzers, and dependency versions.
tags: [dotnet, msbuild, packages, standards]
verified:
  - by: openwiki/0.9.0
    at: 2026-12-11T16:01:01.185Z
sources:
  - id: openwiki-source-22d03a54ca65a8e3305dad24
    resource: repo://.editorconfig
  - id: openwiki-source-ea70eb6c045047448e446296
    resource: repo://.gitignore
  - id: openwiki-source-1601dc4304e3854313f15d32
    resource: repo://Directory.Build.props
  - id: openwiki-source-ded4995a1847efcad19b2be1
    resource: repo://Directory.Packages.props
generated: { by: "copilot", at: "2026-12-11T16:01:01.185Z" }
---

# Build and Package Baseline

## Repository-wide build defaults

`Directory.Build.props` applies to all SDK-style projects in the repository. Projects in both `src/` and `tests/` inherit:

- `net11.0` as the default target framework
- Nullable reference types and implicit usings enabled
- `TreatWarningsAsErrors` and `EnforceCodeStyleInBuild` enabled so build warnings and code-style warnings fail CI early
- Latest language version and analyzer level

The new domain and domain-test projects rely on this baseline and keep their `.csproj` files minimal, so solution-wide defaults stay authoritative.

## Central package version management

`Directory.Packages.props` turns on central package management (`ManagePackageVersionsCentrally`) and transitive pinning (`CentralPackageTransitivePinningEnabled`). Package versions are declared once in this file and consumed from project files without per-project version duplication.

Current test dependencies (`Microsoft.NET.Test.Sdk`, `xunit`, `xunit.runner.visualstudio`, and `coverlet.collector`) are pinned here, which keeps test package versions consistent as more projects are added.

## Style and repository hygiene

`.editorconfig` defines default indentation and language style expectations for .NET files, while `.gitignore` excludes generated artifacts such as `bin/`, `obj/`, and `.vs/` directories.

Combined with warning-as-error settings, this baseline gives contributors immediate feedback and keeps commits focused on source changes instead of local tooling output.
