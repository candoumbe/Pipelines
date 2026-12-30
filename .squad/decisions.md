# Squad Decisions

## Active Decisions

### 2026-09-04: Align NuGet.Frameworks with .NET SDK 10
**By:** McManus
**What:** Pin `NuGet.Frameworks` centrally to `7.9.0`.
**Why:** `Fallout.Common 10.3.49` brings `NuGet.Packaging 6.14.3` and `NuGet.Frameworks 6.14.3`, while SDK `10.0.400` evaluates `net10.0` through `NuGet.Frameworks 7.9.0.0`. Central transitive pinning keeps the build process on the SDK-compatible assembly without changing generated workflows or the launcher.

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
