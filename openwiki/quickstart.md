---
type: quickstart
title: Mobby.Counter quickstart
description: Check that the .NET SDK finds the empty Mobby.Counter solution and add a first project that inherits the shared build and package settings.
tags: [dotnet, solution, setup]
verified:
  - by: openwiki/0.9.0
    at: 2026-12-14T13:39:14.348Z
sources:
  - id: openwiki-source-1601dc4304e3854313f15d32
    resource: repo://Directory.Build.props
  - id: openwiki-source-ded4995a1847efcad19b2be1
    resource: repo://Directory.Packages.props
  - id: openwiki-source-d25e33f9734d04ce842df6be
    resource: repo://global.json
  - id: openwiki-source-91712bde19a971ac8b4866df
    resource: repo://Mobby.Counter.slnx
  - id: openwiki-source-23775c3de52f3ab95a13cb8b
    resource: repo://README.md
generated: { by: "copilot", at: "2026-12-14T13:39:14.348Z" }
---

# Mobby.Counter quickstart

## Check a fresh checkout

Install stable .NET SDK `11.0.100` or a later stable `11.0` SDK. From the repository root, run:

```sh
dotnet sln list
```

The command finds `Mobby.Counter.slnx` without a filename or a prior restore. An empty project list is the expected result: the solution has no application to run or tests to execute. An SDK resolution error is different: check `dotnet --list-sdks` against `global.json`, which excludes prereleases.

## Add the first project

Use `src` for libraries and applications, and `tests` for test projects. For example, create a library and register it with the root solution:

```sh
dotnet new classlib -o src/Mobby.Counter.Core
dotnet sln add src/Mobby.Counter.Core
dotnet sln list
```

The final command should now list the library. Remove the generated project's `TargetFramework` property to inherit `net11.0` from `Directory.Build.props`. The shared settings enable nullable analysis, enforce code style during builds, and treat warnings as errors.

When adding a dependency, declare its version with `PackageVersion` in `Directory.Packages.props`. Add a `PackageReference` without a version in each consuming project so they use the centrally managed version.
