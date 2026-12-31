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
- 2026-12-30: Per-project MTP status logging is emitted only while the unit/integration test targets run, immediately before `DotNetTest`; existing tests assert settings/defaults and provide no target/log-capture harness. Testing it would require running a real test project through the target, so avoid a brittle unit test and validate with a focused target execution that captures its log output.

- 2026-12-31: Added public target-execution regression coverage for issue #316, proving both `UnitTests` and `IntegrationTests` pass existing absolute `.csproj` paths to MTP `--project` handling through a managed `dotnet` shim. The focused suite passed 6/6 with no reflection or internals access.
- 2026-12-31: Extended the public target-execution harness for issue #318 to verify MTP TRX options without coverage reporting and VSTest logger arguments for both unit and integration targets. The VSTest integration case uses a separate host with `IReportCoverage`, as its existing logger configuration is composed with coverage reporting. Focused tests passed 8/8 without reflection.
