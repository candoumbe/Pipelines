# Project Context

- **Owner:** Cyrille NDOUMBE
- **Project:** Pipelines
- **Stack:** C#, .NET 10/.NET 8, NUKE, xUnit, GitHub Actions
- **Created:** 2026-04-26

## Learnings

- Build orchestration is centered on NUKE in `build/Pipeline.cs`.
- GitHub workflows are generated; do not manually edit workflow YAML files.
- Packaging and version strategy follow GitVersion and central package management conventions.
- `Fallout.Common 10.3.49` brings `NuGet.Frameworks 6.14.3`; pinning it centrally to `7.9.0` aligns the runtime assembly with SDK `10.0.400` during `net10.0` evaluation.

- 2026-09-04: The `feature/add-delete-package-target` release was split into three commits: dependency/configuration, GitHub container deletion component, and changelog. The solution passed build and 74 tests; publishing the branch worked, but PR creation requires GitHub CLI authentication.
- 2026-12-23: Delivery publishes NuGet before triggering GitHub release creation. Compilation previously used GitVersion.NuGetVersion, packing used SemVer, and release used MajorMinorPatchVersion; all now share PackageVersion, with versioned changelog notes falling back to Unreleased or an empty body. The checkout requests SDK 11.0.101 but only SDK 10.0.401 is installed, so focused tests were run through its MSBuild with an explicit SDK path.
- 2026-12-28: Reviewed issue #296 migration-sensitive solution references. The exact `.sln` filename appears in `.vscode/settings.json:2`, `.devcontainer/devcontainer.json:44`, `.fallout/parameters.json:3`, and `test/Candoumbe.Pipelines.Tests/IHaveGitVersionTests.cs:37`; `.gitignore:11`, `.gitignore:445`, and `.gitattributes:25` contain migration-related `.sln` patterns. Build launchers and generated CI workflows have no solution filename dependency. Coordinated the line list to Hockney and kept this review anticipatory/read-only.
- 2026-12-28: For issue #296, `.slnx` verification succeeded with SDK 10.0.401: `dotnet sln /workspaces/Pipelines/Candoumbe.Pipelines.slnx list` returned all four projects and `dotnet build /workspaces/Pipelines/Candoumbe.Pipelines.slnx` completed successfully outside the repository's `global.json` SDK 11.0.101 scope. The devcontainer update and legacy `.sln` deletion require an additional authorized effect and remained blocked by the assisted-permission policy.
