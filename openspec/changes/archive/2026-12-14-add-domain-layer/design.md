# Design

## Context

`Mobby.Counter.slnx` is the only solution. `src` and `tests` contain only placeholders. The root `Directory.Build.props` already targets `net11.0` and configures nullable analysis, implicit usings and warnings as errors. See `proposal.md` for the scope of the first project.

## Goals / Non-Goals

**Goal:** A downstream project can reference `src\Mobby.Counter.Domain\Mobby.Counter.Domain.csproj` without bringing in a host, persistence library or other product project.

**Non-goals:** Define a counter, choose an identity type, or introduce auditing, lookups or persistence contracts.

## Decisions

1. Use `Microsoft.NET.Sdk` with the default class-library output and assembly name derived from the project filename. Register the project in the existing solution rather than relying on contributors to build it by path. Inherit the shared build properties rather than copying them into the project.
2. Remove `Class1.cs` without replacing it. The SDK can produce a referenceable assembly without a public type. Reserve the domain layout (`Base`, `Helpers`, `Interfaces`, `Entities`, `Lookups`) with empty directory markers. Defer the full entity scaffold: `BaseEntity.Id` would publish an identity choice, and auditing interfaces and lookup helpers would expose contracts beyond the approved boundary. Without the helpers there is no use for `Ardalis.GuardClauses`; add no package or project references.
3. Use the two contributor commands in the delta spec as acceptance tests, rather than introducing a unit-test project for a library with no behavior. Check the actual DLL as well as the exit status: a successful command alone does not establish that the solution built the intended project.

## Risks / Trade-offs

- **Stale build output could mask missing solution registration.** Check both discovery and assembly output in a fresh checkout with an SDK accepted by `global.json`.
- **The README currently describes an empty solution.** Update its layout and getting-started text alongside the solution entry; distinguish the buildable library from the still-empty test directory.
