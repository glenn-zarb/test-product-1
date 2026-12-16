# Tasks

## 1. Add the projects to the existing solution

- [ ] 1.1 Create `src/Mobby.Counter.Api` with the ASP.NET Core minimal API template. Verify it uses the Web SDK and contains no sample weather route, generated forecast or unused template package.
- [ ] 1.2 Create `tests/Mobby.Counter.Api.Tests` with xUnit and a project reference to the API. Remove the placeholder test and confirm the reference resolves to the new API project.
- [ ] 1.3 Remove project-local settings supplied by `Directory.Build.props`; verify both projects inherit `net11.0`, nullable analysis and implicit usings.
- [ ] 1.4 Declare test dependencies, including `Microsoft.AspNetCore.Mvc.Testing`, in `Directory.Packages.props`; verify project package references omit versions.
- [ ] 1.5 Add both projects to `Mobby.Counter.slnx` with the .NET CLI. Verify `dotnet sln list` lists both projects and `dotnet build` succeeds.

## 2. Serve and validate current weather

- [ ] 2.1 Register the typed Open-Meteo client and map `GET /weather/current`. For a valid lookup, verify the route returns the provider temperature in Celsius, `Open-Meteo` attribution and the UTC instant converted from `current.time`.
- [ ] 2.2 Validate both query parameters before calling the client. Verify invalid input returns a 400 validation problem naming the offending latitude or longitude.
- [ ] 2.3 Exercise the route through `WebApplicationFactory` with a recording HTTP handler. For `35.9, 14.5`, assert one upstream request with those coordinates and the designed current-field, unit and time settings. Supply an estimate of 18.5 at `2026-12-16T09:00:00Z`; assert HTTP 200 and the exact values and JSON types for `temperatureCelsius`, `source` and `dataTimeUtc`.
- [ ] 2.4 Add parameterized endpoint tests for each coordinate missing, blank, nonnumeric, nonfinite and just outside either bound; assert HTTP 400, the parameter name and zero upstream calls. Verify `(-90, 180)` and `(90, -180)` both return the stubbed conditions with HTTP 200.
- [ ] 2.5 Update `README.md` to replace the empty-solution instructions with the API run command, an example coordinate request and its success and validation responses. Check that the documented field names match the endpoint tests and explain that the timestamp belongs to the provider estimate.

## 3. Handle unavailable weather

- [ ] 3.1 Apply the five-second provider timeout, propagate caller cancellation and handle transport errors, non-success status and invalid payloads. Verify upstream failures produce a 502 problem indicating current weather is unavailable, without weather values; log the cause without returning the raw provider response.
- [ ] 3.2 Simulate a timeout, connection failure and non-success HTTP status in the recording handler. Assert the 502 status and unavailable-weather error for each; separately verify cancellation of the incoming request cancels the outbound call rather than producing a provider error.
- [ ] 3.3 Test malformed JSON, missing or invalid temperature, non-Celsius units and missing or unusable data time. Assert HTTP 502 with no temperature or invented timestamp for each fixture.
- [ ] 3.4 Document the provider dependency, attribution, usage terms and unavailable-weather response in `README.md`. Check that the documented outage example matches the tested 502 response.

## 4. Verify solution integration

- [ ] 4.1 From the repository root run `dotnet restore`, `dotnet build` and `dotnet test`; verify the build is warning-free and all weather scenarios pass without contacting a live provider.
