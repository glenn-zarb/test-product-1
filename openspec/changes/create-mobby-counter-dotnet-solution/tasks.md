# Tasks

## 1. Bootstrap solution identity and layout

- [ ] 1.1 Create `Mobby.Counter.slnx` in the repository root and verify `dotnet sln Mobby.Counter.slnx list` succeeds from a clean checkout.
- [ ] 1.2 Create `src/.gitkeep` and `tests/.gitkeep` placeholder folders/files and verify both files exist and are the only initial contents under `src/` and `tests/`.

## 2. Establish reusable baseline configuration

- [ ] 2.1 Add root-level `.gitignore` and `.editorconfig` using standard .NET templates (or equivalent minimal fallback) and verify both files are present and do not exclude `.gitkeep`.
- [ ] 2.2 Add `Directory.Build.props` with shared .NET defaults and `Directory.Packages.props` with central package management enabled, then verify both files parse as valid XML and define the expected baseline properties.
- [ ] 2.3 Add `global.json` pinned to the selected installed SDK and verify `dotnet --version` resolves to the pinned SDK (or compatible roll-forward) when run from repository root.

## 3. Document and verify standard tooling flow

- [ ] 3.1 Add `README.md` bootstrap guidance (prerequisites, restore/build/test commands, layout, and project/package add patterns) and verify each documented command is runnable as written for this baseline scaffold.
- [ ] 3.2 Validate the final bootstrap contract by running the repository verification commands (`dotnet restore`, `dotnet build`, `dotnet test`, and `dotnet sln Mobby.Counter.slnx list`) and confirming no custom setup steps are required.
