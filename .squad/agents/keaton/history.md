# Project Context

- **Owner:** Cyrille NDOUMBE
- **Project:** Pipelines
- **Stack:** C#, .NET 10/.NET 8, NUKE, xUnit, GitHub Actions
- **Created:** 2026-04-26

## Learnings

- Project is a component-based CI/CD framework using composable interfaces.
- Infrastructure interfaces use `IHave*`; action interfaces use `I{Verb}`; workflow interfaces use `IDo*Workflow`.
- Core library lives in `src/Candoumbe.Pipelines`; provider-specific extensions live in separate projects.

- For MTP test-target regressions, validate behavior through a public target execution using an existing absolute `.csproj`; keep the non-MTP `SetProjectFile(project)` path unchanged.

- 2026-12-31: Approved the issue #316 hotfix after confirming both MTP targets use `project.Path`, non-MTP behavior remains unchanged, public target-execution coverage passed 6/6, and `git diff --check` was clean.
