# Mobby.Counter

Bootstrap .NET solution scaffold for the Mobby.Counter product.

## Prerequisites

- .NET SDK 11.0.100 or a later feature band of the same version (see `global.json`)

## Getting started

```bash
dotnet restore
dotnet build
dotnet test
```

## Repository layout

| Path | Purpose |
|---|---|
| `src/` | Application and library projects |
| `tests/` | Test projects |
| `src/Mobby.Counter.Domain/` | Domain-layer project; home for counter business concepts and rules |
| `Mobby.Counter.slnx` | Solution file (XML format) |
| `Directory.Build.props` | Shared MSBuild settings for all projects (target framework `net11.0`, nullable, analyzers) |
| `Directory.Packages.props` | Central package management: all NuGet versions are set here |
| `global.json` | Pins the .NET SDK version |
| `.editorconfig` | Code style rules, enforced at build time |
| `.gitignore` | Files Git should ignore (build output, IDE files) |

`src/` and `tests/` each contain a `.gitkeep` file so Git keeps the folders while they are empty. It can be deleted once a folder holds a project.

`Directory.Build.props` enables `TreatWarningsAsErrors` and `EnforceCodeStyleInBuild`, so `.editorconfig` rules configured as warnings are enforced during `dotnet build`.

## Domain layer baseline

`Mobby.Counter.Domain` is the canonical domain layer baseline for this solution. Counter business concepts and business rules belong in this project, while persistence and transport concerns must stay outside it.

```bash
dotnet sln Mobby.Counter.slnx list
```

## Adding a project

```bash
dotnet new classlib -o src/Mobby.Counter.Core
dotnet sln Mobby.Counter.slnx add src/Mobby.Counter.Core

dotnet new xunit -o tests/Mobby.Counter.Core.Tests
dotnet sln Mobby.Counter.slnx add tests/Mobby.Counter.Core.Tests
```

Remove any `<TargetFramework>` from the new `.csproj`. It is inherited from `Directory.Build.props`.

## Adding a NuGet package

Add the version once to `Directory.Packages.props`:

```xml
<PackageVersion Include="Serilog" Version="4.0.0" />
```

Then reference the package without a version in the project:

```xml
<PackageReference Include="Serilog" />
```

Or run `dotnet add package Serilog`, which updates both files.
