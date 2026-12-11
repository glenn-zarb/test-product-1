# Tasks

## 1. Add the domain layer as a first-class baseline component

- [x] 1.1 Create `src/Mobby.Counter.Domain/Mobby.Counter.Domain.csproj` as a class library and verify `dotnet sln Mobby.Counter.slnx list` includes `src\\Mobby.Counter.Domain\\Mobby.Counter.Domain.csproj`.
- [x] 1.2 Add the baseline domain folders (`Base`, `Helpers`, `Interfaces`, `Entities`, `Lookups`) with placeholder `.gitkeep` files where appropriate, and verify the expected folder/file tree exists under `src\\Mobby.Counter.Domain`.
- [x] 1.3 Keep the existing solution identity unchanged while extending bootstrap by verifying `Mobby.Counter.slnx` remains the solution file and still opens via `dotnet sln Mobby.Counter.slnx list`.

## 2. Seed domain-owned abstractions for future counter rules

- [x] 2.1 Add baseline domain interfaces/entities/helpers (auditing interfaces, base entities, lookup helper utilities) and verify `dotnet build` succeeds with the new domain project.
- [x] 2.2 Add focused unit tests for baseline domain helper/entity behavior (for example lookup resolution/equality semantics) and verify those tests pass via `dotnet test` on the domain test project.
- [x] 2.3 Update bootstrap documentation to state that counter business rules belong in `Mobby.Counter.Domain` and verify the documented solution/project commands run as written.

## 3. Enforce domain boundary independence from persistence and transport

- [x] 3.1 Keep `Mobby.Counter.Domain` free of persistence and transport dependencies (no EF Core package references and no infrastructure project references) and verify with `dotnet list src\\Mobby.Counter.Domain package --include-transitive` plus `.csproj` inspection.
- [x] 3.2 Ensure persistence/transport-specific concerns remain outside the domain layer by verifying no EF Core namespaces/attributes or transport DTO contracts are introduced under `src\\Mobby.Counter.Domain`.
- [x] 3.3 Run final baseline verification (`dotnet restore`, `dotnet build`, `dotnet test`) and verify the solution stays extendable from the same `Mobby.Counter` identity with the domain layer present.
