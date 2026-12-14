# Design

## Context

The repository contains OpenSpec artifacts but no solution, projects, or tests. The fresh-checkout scenario in `specs/product-solution/spec.md` relies on the .NET CLI finding the solution without a filename.

## Goals / Non-Goals

**Goals:** Make the root the .NET workspace and establish shared defaults for future projects.

**Non-Goals:** Do not choose an application type, add a domain or test project, install product packages, or implement counter behavior.

## Decisions

- Generate `Mobby.Counter.slnx` directly in the repository root. A nested solution would not be discovered there; a second, legacy `.sln` would make discovery ambiguous. Leave the project list empty and track `src` and `tests` with zero-byte `.gitkeep` files rather than placeholder projects.
- Select the latest installed compatible SDK at implementation time rather than guessing a version. Derive `net{major}.{minor}` from it and record the SDK in `global.json` with `latestFeature` roll-forward. This allows later feature bands of the same major/minor without silently adopting a new target framework.
- Put compiler and analyzer defaults in `Directory.Build.props` and enable central package versions and transitive pinning in `Directory.Packages.props`. Future projects can inherit these settings rather than duplicating them. Use the SDK's ignore and editor configuration templates, and document the toolchain and project conventions in the root README.
- Use a CLI smoke test rather than a unit test: run `dotnet sln list` from a fresh checkout, before restore or build. Unlike listing an explicitly named file alone, this tests both discovery and parsing.

## Risks / Trade-offs

- Older SDKs may not read `.slnx`. Require an SDK with `.slnx` support (9.0.200 or later) and document the selected version. If the newest candidate is a prerelease, confirm the choice rather than silently requiring preview tooling.
- A build of an empty solution cannot demonstrate that a future project inherits the defaults. Verify the workspace files and empty project list now; project builds belong to the change that introduces the first project.
