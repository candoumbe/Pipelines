# Project Context

- **Owner:** Cyrille NDOUMBE
- **Project:** Pipelines
- **Stack:** C#, .NET 10/.NET 8, NUKE, xUnit, GitHub Actions
- **Created:** 2026-04-26

## Learnings

- Project is a component-based CI/CD framework using composable interfaces.
- New components belong under `src/Candoumbe.Pipelines/Components` in matching subfolders.
- Keep composability and default interface implementations as first-class constraints.
- **2026-12-30:** Log MTP support status once per project in both unit and integration test targets; keep the status check out of framework-level configuration so logs do not repeat per target framework.

- **2026-12-31:** Fixed issue #316 by passing `project.Path` to `dotnet test --project` for MTP integration-test projects, matching the existing unit-test target while preserving `SetProjectFile(project)` for non-MTP projects.

- **2026-12-31:** Fixed issue #318 by using MTP's `--report-trx` and `--report-trx-filename` options for detected MTP projects in both test targets, writing the report to the component-specific results directory while retaining VSTest loggers for VSTest projects. Regression tests exercise the public targets and verify the forwarded TRX options.
