---
type: architecture
title: Domain Layer Foundation
description: Mobby.Counter.Domain defines the first reusable domain baseline with identity, auditing, lookup abstractions, and helper behavior for future counter business rules.
tags: [domain, ddd, architecture, counter]
verified:
  - by: openwiki/0.9.0
    at: 2026-12-11T16:01:01.185Z
sources:
  - id: openwiki-source-23775c3de52f3ab95a13cb8b
    resource: repo://README.md
  - id: openwiki-source-1202ac746f678f4dc74e585f
    resource: repo://src/Mobby.Counter.Domain/Base/AuditableEntity.cs
  - id: openwiki-source-f5ad8e939dbbd11af2ebebd0
    resource: repo://src/Mobby.Counter.Domain/Base/Entity.cs
  - id: openwiki-source-4a287b6082678f61ad56b2b3
    resource: repo://src/Mobby.Counter.Domain/Helpers/LookupResolver.cs
  - id: openwiki-source-e3c1dea794755d523e9a5a42
    resource: repo://src/Mobby.Counter.Domain/Interfaces/IAuditableEntity.cs
  - id: openwiki-source-1f92b101b28bf1a8e889ce87
    resource: repo://src/Mobby.Counter.Domain/Lookups/Lookup.cs
  - id: openwiki-source-60d88779571d7ac81171b43e
    resource: repo://src/Mobby.Counter.Domain/Mobby.Counter.Domain.csproj
  - id: openwiki-source-8b27afa7ee7f5255d99537c3
    resource: repo://tests/Mobby.Counter.Domain.Tests/Base/EntityTests.cs
  - id: openwiki-source-7ae9061b9d8ee665c1c78a38
    resource: repo://tests/Mobby.Counter.Domain.Tests/Helpers/LookupResolverTests.cs
generated: { by: "copilot", at: "2026-12-11T16:01:01.185Z" }
---

# Domain Layer Foundation

## Role in the solution

`src/Mobby.Counter.Domain/` is the canonical home for counter business concepts and business rules. The current baseline introduces foundational abstractions so future domain objects can share identity, auditing, and lookup behavior without mixing in persistence or transport concerns.

## Core abstractions

- `Entity<TKey>` defines equality by runtime type plus `Id`, and provides matching `==` / `!=` operators.
- `AuditableEntity<TKey>` extends `Entity<TKey>` and implements `IAuditableEntity` with UTC-normalized `CreatedAtUtc` and `LastModifiedAtUtc` setters.
- `Lookup<TKey>` models named reference data with constructor-time and rename-time validation that rejects null, empty, or whitespace names.

These primitives live under `Base/`, `Interfaces/`, and `Lookups/` so future aggregates and value objects can compose them consistently.

## Shared lookup resolution helper

`LookupResolver` provides:

- `TryResolveById` for non-throwing lookup retrieval
- `ResolveById` for strict retrieval that throws `KeyNotFoundException` when an id is absent

This keeps lookup-resolution behavior centralized rather than duplicated across domain types.

## Guard rails and expected evolution

The existing domain tests validate the foundational behavior:

- Entity equality succeeds for the same type and id, and fails across different types with the same id.
- Lookup resolution returns matching items, reports missing ids with `TryResolveById`, and throws for missing ids with `ResolveById`.

As concrete counter rules are introduced, they should build on these abstractions inside `Mobby.Counter.Domain` while keeping infrastructure-specific dependencies outside the domain project.
