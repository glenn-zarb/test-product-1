# Counter domain spec delta

## Purpose

Give contributors a shared library for Mobby.Counter domain rules that does not require an application host or a database.

## ADDED Requirements

### Requirement: Domain library in the solution

The Mobby.Counter solution SHALL include a library named `Mobby.Counter.Domain`.

#### Scenario: Discover the domain project

- **WHEN** a contributor runs `dotnet sln list` from the repository root with a compatible SDK
- **THEN** the project list includes `Mobby.Counter.Domain`.

#### Scenario: Build the domain library from a fresh checkout

- **GIVEN** a fresh checkout with the repository's supported SDK and no application host or database configured
- **WHEN** a contributor runs `dotnet build` from the repository root
- **THEN** the build succeeds and produces `Mobby.Counter.Domain.dll` for other .NET projects to reference.
