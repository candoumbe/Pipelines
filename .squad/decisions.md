# Squad Decisions

## Active Decisions

### 2026-12-30T22:49:48Z: User directive
**By:** Cyrille NDOUMBE (via Copilot)
**What:** « Squad tu ne dois jamais faire apparaitre de coauteur dans les messages de commit »
**Why:** User request — captured for team memory

### 2026-09-04: Align NuGet.Frameworks with .NET SDK 10
**By:** McManus
**What:** Pin `NuGet.Frameworks` centrally to `7.9.0`.
**Why:** `Fallout.Common 10.3.49` brings `NuGet.Packaging 6.14.3` and `NuGet.Frameworks 6.14.3`, while SDK `10.0.400` evaluates `net10.0` through `NuGet.Frameworks 7.9.0.0`. Central transitive pinning keeps the build process on the SDK-compatible assembly without changing generated workflows or the launcher.

### 2026-12-31: Pass project paths to MTP test runs
**By:** Fenster
**What:** For integration-test projects using Microsoft Testing Platform, pass `project.Path` as the value to `dotnet test --project`, matching the unit-test target. Keep the existing `SetProjectFile(project)` path for non-MTP projects.
**Why:** Fallout's `Project.Path` is the project-file path exposed by the public API and the unit-test target already uses it. Passing the `Project` object instead formats as its name without a file extension, which `dotnet test --project` rejects. No tests or reflection into implementation details are needed for this targeted fix.

### 2026-12-31: Exercise MTP arguments through public targets
**By:** Hockney
**What:** Cover both public `UnitTests` and `IntegrationTests` targets by running them against small MTP fixture projects. A managed local `dotnet` shim accepts only an existing absolute `.csproj` passed immediately after `--project`, and emits a marker verified by the tests; no reflection, internals, build, restore, or real test execution is used.
**Why:** Checking `Project.Path` alone would not prove what the target passes to the CLI. Executing each public target verifies the emitted arguments and gives a safe, deterministic failure for the old behavior. Both tests passed with the fix and failed when temporarily run against the previous unit project-name behavior and integration project-file behavior. Final focused command: `dotnet test test/Candoumbe.Pipelines.Tests/Candoumbe.Pipelines.Tests.csproj --no-restore --filter 'FullyQualifiedName~IUnitTestTests|FullyQualifiedName~IIntegrationTestTests'` (6 passed, 0 failed).

### 2026-12-31: Configure MTP TRX reports independently of coverage
**By:** Fenster
**What:** For MTP test projects, pass `--report-trx` and `--report-trx-filename` after the `dotnet test` argument separator, with an explicit report path under the unit- or integration-test results directory. Keep VSTest `AddLoggers` behavior for non-MTP projects.
**Why:** MTP reporting must work even when optional coverage reporting is not composed, and the explicit file path preserves the test component's output-directory convention.

### 2026-12-31: Exercise both test-platform reporting paths
**By:** Hockney
**What:** The public target-execution harness includes MTP and VSTest fixture projects for both unit and integration targets. MTP target runs use a host without `IReportCoverage`; a separate integration host with `IReportCoverage` verifies the existing VSTest logger path.
**Why:** This verifies MTP TRX options are emitted independently of coverage reporting while preserving the integration target's existing VSTest behavior when coverage is composed. The managed CLI shim validates platform-specific arguments without reflection or running fixture projects.

### 2026-12-31: Approve issue #316 MTP final review
**By:** Keaton
**What:** Approve the final issue #316 changes on `hotfix/3.3.1`.
**Why:** Both MTP test targets pass `project.Path`, non-MTP still uses `SetProjectFile(project)`, and public target-execution tests validate absolute existing `.csproj` paths without reflection or `InternalsVisibleTo`. All six focused tests pass, `git diff --check` is clean, and the changes are limited to the fix and its regression coverage.

### 2026-12-31: Reject issue #316 pending focused regression evidence
**By:** Keaton
**What:** Require focused public-API regression coverage for MTP project-path arguments in both unit and integration test targets, and verify non-MTP project-file behavior is preserved.
**Why:** The existing 92 passing tests do not exercise either target's project-selection logic, so they do not guard this hotfix.

## Governance

- All meaningful changes require team consensus
- Document architectural decisions here
- Keep history focused on work, decisions focused on direction

### 2026-12-08T11:38:10.693+00:00: User directive
**By:** Cyrille NDOUMBE (via Copilot)
**What:** "Squad tu ne dois JAMAIS utiliser l'attribut `InternalVisibleTo` pour rendre visible/accessible des membres privées."
**Why:** User request — captured for team memory.

### 2026-12-08T11:40:56.575+00:00: User directive
**By:** Cyrille NDOUMBE (via Copilot)
**What:** "Tu ne dois pas non plus utiliser de réflection car ce ne sont pas de bonnes pratiques de développement. Seul l'API publique doit être testée"
**Why:** User request — captured for team memory.

### Issue #296: Solution migration
**What:** Convert `Candoumbe.Pipelines.sln` to `Candoumbe.Pipelines.slnx` with the SDK's `dotnet sln migrate` command. Reference `Candoumbe.Pipelines.slnx` in editor, Fallout, and test configuration. Keep `.gitignore` and `.gitattributes` `.sln` patterns for compatibility with legacy Visual Studio artifacts unless they become stale in a future cleanup.

### 2026-12-28: Issue #296 solution migration ownership
**By:** McManus
**What:** Hockney owns migration implementation and regression verification. McManus will not edit the solution, tooling settings, or generated workflows.
**Why:** The migration review found only four exact filename references and three migration-sensitive ignore/attribute patterns. Hockney should update the exact list while preserving generated workflow policy.

### 2026-12-23: Keep release versions aligned and tolerate unfinalized notes
**By:** McManus
**What:** Use GitVersion's NuGet version for compile, pack and GitHub release tags. Prefer the corresponding changelog section, falling back to Unreleased or an empty release body with a warning.
**Why:** Delivery can run on main without a freshly finalized changelog; failing after package publication leaves an incomplete release, while using older release notes would be misleading.
