# Mobby.Counter

`Mobby.Counter.slnx` includes `src/Mobby.Counter.Domain`, a class library
reserved for domain rules. It has no package or project references and does
not yet define counter operations. `tests/` is reserved for future test projects.

## Getting started

Install .NET SDK `11.0.100` or a later stable .NET 11.0 SDK, as specified in
`global.json`. Run these commands from the repository root:

```sh
dotnet sln list
dotnet restore
dotnet build
dotnet test
```

`dotnet sln list` lists `Mobby.Counter.Domain.csproj`. `dotnet build` produces
`src/Mobby.Counter.Domain/bin/Debug/net11.0/Mobby.Counter.Domain.dll` without
an application host or database. There are no tests to run yet.

## Adding a project

For example, create a library and add it to the solution:

```sh
dotnet new classlib -o src/Mobby.Counter.Core
dotnet sln add src/Mobby.Counter.Core
```

Remove `<TargetFramework>` from the generated project file to inherit
`net11.0` from `Directory.Build.props`. The shared settings enable nullable
analysis and treat warnings, including build-enforced `.editorconfig` style
warnings, as errors.

## Adding a package

Declare the version once in an `<ItemGroup>` in `Directory.Packages.props`:

```xml
<PackageVersion Include="Serilog" Version="4.0.0" />
```

Then reference the package in the consuming project's `<ItemGroup>` without
repeating its version:

```xml
<PackageReference Include="Serilog" />
```
