# Project Context

- **Owner:** Cyrille NDOUMBE
- **Project:** Pipelines
- **Stack:** C#, .NET 10/.NET 8, NUKE, xUnit, GitHub Actions
- **Created:** 2026-04-26

## Learnings

- Test project is `test/Candoumbe.Pipelines.Tests` with xUnit test suites by component.
- Changes should preserve behavior and add targeted regression tests for new component behavior.
- Naming and conventions must align with existing component taxonomy.

- 2026-12-28: Migrated the repository solution in issue #296 using SDK `dotnet sln migrate`; the generated `.slnx` retains projects, solution folders, solution items, platforms, and build configuration mappings. The migrated solution lists all four projects and builds successfully under the installed .NET 10 SDK. The test suite passed 86/86 tests. Awaiting approval to delete the legacy `.sln` and update the devcontainer default due assisted-permission controls.
