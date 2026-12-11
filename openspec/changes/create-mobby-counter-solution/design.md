# Design

## Context

See `proposal.md` for motivation. The repository currently contains only OpenSpec artifacts and no .NET solution or project files, so this change defines the first canonical solution entry point. The design must satisfy the delta spec by ensuring a solution named `Mobby.Counter` exists and is recognized by standard `dotnet` solution commands.

## Goals / Non-Goals

**Goals:**
- Create a canonical solution artifact whose identity is `Mobby.Counter`.
- Make the solution immediately loadable by .NET CLI solution commands without repair steps.
- Keep the bootstrap minimal so future implementation changes can build on a clean baseline.

**Non-Goals:**
- Defining product runtime features, domain models, or service behavior.
- Introducing non-essential scaffolding beyond what is required for a valid loadable solution.
- Adding external dependencies.

## Decisions

### Use a single repository-root solution artifact named `Mobby.Counter.slnx`

**Rationale:** A root-level solution keeps discovery straightforward and aligns with the spec requirement for a canonical repository solution identity of `Mobby.Counter`.

**Alternatives considered:**
- Place solution under `src/`: rejected because it weakens repository-level discoverability for the canonical entry point.
- Use a different solution identity and map it in documentation: rejected because the spec requires direct identity `Mobby.Counter`.

### Use standard `dotnet` solution creation and validation commands

**Rationale:** Generating and validating through the .NET CLI avoids manual file shaping and directly proves compatibility with the required command workflow.

**Alternatives considered:**
- Manually author solution file content: rejected due to higher risk of invalid format and avoidable drift from CLI expectations.
- Defer CLI validation until later implementation: rejected because the requirement is explicitly about immediate CLI loadability.

### Keep initial solution content minimal (no extra projects unless required for CLI validity)

**Rationale:** The spec only requires canonical identity and CLI loadability; minimizing scaffold reduces maintenance and avoids introducing implied architecture too early.

**Alternatives considered:**
- Seed placeholder app/library/test projects now: rejected because it expands scope beyond the approved requirement baseline.

## Risks / Trade-offs

- **[Risk]** A fully empty solution may have CLI edge cases on some command variants. **→ Mitigation:** Validate with representative `dotnet sln` command(s) during apply and add at least one placeholder project only if validation proves it is necessary.
- **[Trade-off]** Minimal bootstrap accelerates setup but postpones decisions about solution folder layout and project boundaries. **→ Mitigation:** Capture those choices in future spec changes when functional work begins.

## Migration Plan

1. Generate the canonical solution artifact with .NET CLI at repository root using identity `Mobby.Counter`.
2. Run strict validation commands that exercise standard `dotnet` solution loading behavior.
3. If generation or validation requires minimal supporting artifacts, add only what is necessary to satisfy CLI loadability while preserving canonical identity.

Rollback: remove newly added scaffold artifacts and return the repository to its pre-change state.
