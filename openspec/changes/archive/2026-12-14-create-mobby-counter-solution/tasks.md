# Tasks

## 1. Establish the workspace

- [x] 1.1 Confirm `Mobby.Counter` and the repository root as the template inputs. Check all planned output paths for conflicts; do not overwrite existing files or disturb populated directories.
- [x] 1.2 Run `dotnet --list-sdks` and select the highest compatible installed version by numeric version, preferring stable on a tie. If it is a prerelease, report the stable alternative if available and confirm the choice. Record the exact SDK and its corresponding `net{major}.{minor}` target. Selected: `11.0.100` (`net11.0`).
- [x] 1.3 Create `global.json` with `dotnet new globaljson` using the selected version and `--roll-forward latestFeature`. Set `allowPrerelease` according to the selection and verify `dotnet --version` resolves as intended at the root.
- [x] 1.4 Run `dotnet new sln --name Mobby.Counter --format slnx` at the root. Verify `Mobby.Counter.slnx` is the only root solution and `dotnet sln Mobby.Counter.slnx list` succeeds with no projects.
- [x] 1.5 Create `src` and `tests` at the root; verify each contains only a zero-byte `.gitkeep`.

## 2. Configure and document future projects

- [x] 2.1 Generate `.gitignore` and `.editorconfig` with `dotnet new gitignore` and `dotnet new editorconfig` (use minimal .NET defaults if a template is unavailable). Verify both files exist and neither placeholder is ignored by Git.
- [x] 2.2 Create `Directory.Build.props`; verify it sets the selected TFM, latest language and analysis levels, nullable and implicit usings enabled, warnings as errors, code style enforced during builds, and documentation file generation disabled.
- [x] 2.3 Create `Directory.Packages.props`; verify `ManagePackageVersionsCentrally` and `CentralPackageTransitivePinningEnabled` are true and no package is added.
- [x] 2.4 Write the root `README.md` with the product name, SDK prerequisite, empty workspace layout, and commands to list, restore, build, and test. Include examples for adding a future project with an inherited TFM and a centrally versioned package. Check the documented SDK and TFM against the configuration and note that build-enforced style warnings are errors.

## 3. Verify fresh-checkout discovery

- [x] 3.1 From the root of a fresh checkout of the resulting files, verify the scaffold and both placeholders are present. Before any restore or build, run `dotnet sln list` without a filename; require exit code zero and an empty project list.
