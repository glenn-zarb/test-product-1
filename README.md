# Mobby.Counter

`Mobby.Counter.slnx` is the product's .NET solution. It has no projects yet.
`src/` is for application and library projects; `tests/` is for test projects.
Each directory contains only a `.gitkeep` so it is present in a fresh checkout.

## Getting started

Install .NET SDK `11.0.100` or a later stable .NET 11.0 SDK, as specified in
`global.json`. Run these commands from the repository root:

```sh
dotnet sln list
dotnet restore
dotnet build
dotnet test
```

Until the first project is added, the list is empty and there is nothing to
restore, build, or test.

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
