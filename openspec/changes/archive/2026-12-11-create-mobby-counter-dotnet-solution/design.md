# Design

## Context

The repository currently contains only OpenSpec artifacts and no .NET solution or project files. See `proposal.md` for motivation and `specs/mobby-counter-solution-bootstrap/spec.md` for requirement-level behavior.

The implementation should follow the established bootstrap shape for a new .NET solution so future increments can add projects without renaming or re-scaffolding. From repository guidance, that baseline includes a `Mobby.Counter.slnx` solution file, `src/` and `tests/` roots (with `.gitkeep` while empty), and shared root-level .NET configuration (`Directory.Build.props`, `Directory.Packages.props`, `global.json`, `.gitignore`, `.editorconfig`, `README.md`).

## Goals / Non-Goals

**Goals:**
- Create a first-class .NET solution scaffold named `Mobby.Counter`.
- Ensure the scaffold is discoverable and openable with standard `dotnet` tooling from a clean checkout.
- Provide a reusable baseline structure so later components can be added under the same solution identity.

**Non-Goals:**
- Creating product code projects or tests in this change.
- Defining business/domain behavior for Mobby.Counter.
- Adding CI/CD or release automation.

## Decisions

1. **Use `.slnx` as the canonical solution artifact (`Mobby.Counter.slnx`).**  
   - **Rationale:** `.slnx` is the modern XML solution format and aligns with the bootstrap standard defined for new .NET solutions. It is tooling-compatible and explicit in name/identity.  
   - **Alternative considered:** classic `.sln`; rejected to avoid starting with a legacy format when a standard `.slnx` baseline is expected.

2. **Keep the initial solution project-less with `src/` and `tests/` placeholders.**  
   - **Rationale:** Requirements only demand a reusable, openable baseline. Empty `src/` and `tests/` plus `.gitkeep` preserve intended layout without inventing product scope prematurely.  
   - **Alternative considered:** adding starter class library and xUnit project; rejected as unnecessary scope expansion for the approved requirements.

3. **Set repository-wide defaults at root with shared props and SDK pinning.**  
   - **Rationale:** `Directory.Build.props`, `Directory.Packages.props`, and `global.json` make future project additions consistent and reduce per-project duplication.  
   - **Alternative considered:** delaying shared configuration until first real project exists; rejected because it weakens baseline reusability and can introduce inconsistent defaults later.

4. **Validate bootstrap through CLI open/discovery checks rather than IDE-specific checks.**  
   - **Rationale:** `dotnet sln Mobby.Counter.slnx list` is a portable, deterministic proof that the solution is discoverable and openable via standard tooling.  
   - **Alternative considered:** requiring Visual Studio or Rider open verification; rejected due to environment-specific variability.

## Risks / Trade-offs

- **[Risk] SDK pinning in `global.json` may select a preview or uncommon local version** → **Mitigation:** choose the latest installed SDK intentionally and document the chosen version in `README.md`.
- **[Risk] An empty solution can be mistaken as incomplete implementation** → **Mitigation:** explicitly document that this is a bootstrap-only baseline and include clear “how to add projects” guidance.
- **[Trade-off] Strict shared defaults (warnings-as-errors/code-style enforcement) may increase first-project setup friction** → **Mitigation:** accept this for consistency; teams can adjust centrally in later changes if needed.

## Migration Plan

1. Scaffold the baseline files and folders in repository root using the agreed naming (`Mobby.Counter`).
2. Verify solution tooling flow from a clean state (`dotnet --version`, `dotnet sln Mobby.Counter.slnx list`).
3. Keep rollout atomic in one change; rollback is deleting the newly added scaffold files if the bootstrap needs redesign.

## Open Questions

None.
