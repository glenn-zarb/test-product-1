# Tasks

## 1. Create the referenceable project

- [ ] 1.1 Confirm the target directory and solution entry do not already exist, then run `dotnet new classlib -n Mobby.Counter.Domain -o src\Mobby.Counter.Domain`. Verify it creates `Mobby.Counter.Domain.csproj` under that directory.
- [ ] 1.2 Remove the generated `Class1.cs`. Confirm the project contains no authored C# types or application entry point.
- [ ] 1.3 Remove the template's local target framework, nullable and implicit-usings settings. Build `src\Mobby.Counter.Domain\Mobby.Counter.Domain.csproj` and verify the inherited `net11.0` build succeeds without warnings. Verify the project has no project references and `dotnet list src\Mobby.Counter.Domain package --include-transitive` lists no packages, including EF Core.
- [ ] 1.4 Create `Base`, `Helpers`, `Interfaces`, `Entities` and `Lookups` under the project. Verify each contains only a zero-byte `.gitkeep`.

## 2. Integrate the library into the contributor workflow

- [ ] 2.1 Run `dotnet sln Mobby.Counter.slnx add src\Mobby.Counter.Domain\Mobby.Counter.Domain.csproj`. From the repository root, run `dotnet sln list` and verify the project path appears exactly once.
- [ ] 2.2 Update `README.md` to identify the project and explain what the root list and build commands produce. Verify the text no longer calls the solution or `src` empty and does not claim there are tests.
- [ ] 2.3 From the root of a fresh checkout with the supported SDK and no host or database configured, run `dotnet build`. Verify it succeeds and creates `src\Mobby.Counter.Domain\bin\Debug\net11.0\Mobby.Counter.Domain.dll`.
