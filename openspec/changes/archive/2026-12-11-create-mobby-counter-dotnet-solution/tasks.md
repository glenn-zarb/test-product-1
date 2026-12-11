# Tasks

## 1. Bootstrap the root solution artifact

- [x] 1.1 Run `dotnet new sln --name Mobby.Counter` from repository root and verify `Mobby.Counter.sln` is created at the root.
- [x] 1.2 Confirm the generated solution opens via `dotnet sln Mobby.Counter.sln list` without errors to verify the scaffolded artifact is valid.

## 2. Verify spec compliance for naming and root-level uniqueness

- [x] 2.1 Add or update automated verification to assert the canonical solution filename is exactly `Mobby.Counter.sln`, and verify it fails if the name differs.
- [x] 2.2 Add or update automated verification to assert there is exactly one root-level `.sln` file after bootstrap, and verify it fails when an extra root-level `.sln` file exists.

