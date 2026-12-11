# Design

## Context

The repository currently contains only OpenSpec artifacts and no .NET source or solution files. The change must establish a deterministic bootstrap outcome that satisfies the approved delta spec: one root-level solution file named `Mobby.Counter.sln` and no additional root-level `.sln` files. See `proposal.md` for motivation and `specs/dotnet-solution-bootstrap/spec.md` for normative requirements.

## Goals / Non-Goals

**Goals:**
- Define a repeatable bootstrap approach that creates `Mobby.Counter.sln` at repository root.
- Ensure verification covers both canonical naming and root-level uniqueness of `.sln` output.
- Keep implementation minimal so it can serve as the baseline for later project additions.

**Non-Goals:**
- Creating projects (`.csproj`) or adding them to the solution.
- Introducing CI workflows, packaging, or runtime application code.
- Supporting alternate solution names in this bootstrap flow.

## Decisions

1. **Use .NET CLI solution scaffolding (`dotnet new sln`) from repository root.**  
   This is the canonical and cross-platform way to create a solution file while preserving standard .NET toolchain behavior.  
   **Alternative considered:** hand-authoring `.sln` content. Rejected because it is brittle and bypasses CLI validation.

2. **Pin the solution name to `Mobby.Counter` via command argument.**  
   Explicit naming guarantees the resulting file is `Mobby.Counter.sln` and avoids environment-dependent defaults.  
   **Alternative considered:** infer name from directory. Rejected because repository folder names may differ from product naming.

3. **Verify root-level solution uniqueness in tests/validation tasks.**  
   The change requires not only existence of `Mobby.Counter.sln` but also no additional root-level `.sln` files from bootstrap.  
   **Alternative considered:** verify only expected file existence. Rejected because it does not fully cover the spec scenario.

## Risks / Trade-offs

- **[Risk] Existing root-level `.sln` file in a non-empty repository could violate uniqueness checks.** → **Mitigation:** Scope bootstrap assumptions to initial repository scaffolding and validate against the current empty baseline before implementation.
- **[Trade-off] Minimal bootstrap creates only a solution shell, not runnable product code.** → **Mitigation:** Keep this as an intentional foundation change; follow-up changes can add projects incrementally.

## Migration Plan

1. Run bootstrap command from repository root to generate `Mobby.Counter.sln`.
2. Validate that root contains exactly one `.sln` file and that its name is `Mobby.Counter.sln`.
3. If rollback is needed, remove the created solution file and any bootstrap-specific automation artifacts added by this change.

