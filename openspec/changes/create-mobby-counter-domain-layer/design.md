# Design

## Context

The repository already has the bootstrap baseline (`Mobby.Counter.slnx`, root build/package settings, and empty `src/` + `tests/`) but no projects and no domain implementation. See `proposal.md` for motivation and the delta specs for required behavior.

This change must add a durable domain-layer foundation that is part of the solution baseline, remains independent from persistence/transport concerns, and can host future counter business rules without creating a second domain baseline.

## Goals / Non-Goals

**Goals:**
- Add a first-class domain project to the existing `Mobby.Counter` solution baseline.
- Establish a reusable domain structure for entities, lookups, base abstractions, and shared domain helpers/interfaces.
- Enforce domain boundary independence from persistence and transport concerns.

**Non-Goals:**
- Implement concrete counter aggregate rules in this change.
- Add infrastructure/data access, EF Core mapping, API contracts, or transport DTO logic.
- Introduce additional bounded-context projects beyond the single domain baseline.

## Decisions

1. **Use one canonical domain project: `src/Mobby.Counter.Domain`.**  
   This satisfies the requirement for a dedicated domain layer and keeps extension work under the existing solution identity.  
   **Alternative considered:** multiple domain/shared-kernel projects now. Rejected as premature for the current scaffold-first scope.

2. **Adopt a fixed baseline layout inside the domain project (`Base`, `Helpers`, `Interfaces`, `Entities`, `Lookups`).**  
   This gives predictable ownership boundaries for future rule additions and aligns with the stage-attached domain-project conventions.  
   **Alternative considered:** flat single-folder domain project. Rejected because it weakens long-term clarity as domain logic grows.

3. **Seed domain abstractions that enable future rule work without framework coupling.**  
   Include base entity types and auditing interfaces/helpers now so future increments add business rules in-place rather than reworking the baseline.  
   **Alternative considered:** placeholders only, no abstractions. Rejected because follow-on work would still require structural churn before rule implementation.

4. **Keep persistence/transport out of the domain project by contract.**  
   No EF Core package references, no infrastructure project references, and no transport-oriented types in `Mobby.Counter.Domain`.  
   **Alternative considered:** allow EF Core abstractions for convenience. Rejected because it violates the new boundary requirement.

5. **Treat `Mobby.Counter.Domain` as part of solution bootstrap extension path.**  
   The project is added to `Mobby.Counter.slnx` so future components extend the same solution/baseline rather than replacing bootstrap artifacts.  
   **Alternative considered:** create project without adding to solution. Rejected because it weakens discoverability and first-class baseline status.

## Risks / Trade-offs

- **[Risk] Over-prescribing early abstractions can constrain later model evolution** → **Mitigation:** keep abstractions minimal and framework-agnostic; defer concrete business rules.
- **[Risk] Boundary drift (persistence/transport logic creeping into domain)** → **Mitigation:** enforce via package/reference checks and explicit task-level verification gates.
- **[Trade-off] Initial extra structure increases upfront scaffolding effort** → **Mitigation:** accept small upfront cost to avoid repeated structural rework in later increments.

## Migration Plan

1. Add `Mobby.Counter.Domain` project and baseline folders/files.
2. Add the domain project to `Mobby.Counter.slnx`.
3. Verify boundary constraints (no EF/persistence/transport coupling) and baseline toolability (`dotnet` restore/build/test flow remains valid).
4. Keep rollback simple: remove the project and solution entry if the baseline needs redesign before apply approval.

## Open Questions

None.
