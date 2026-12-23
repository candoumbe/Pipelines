# Security review: package publishing

Review date: 2026-12-21. Scope: the delivery and integration workflows, the
NuGet publishing target, and repository settings visible through GitHub.
No exploit or package publication was attempted.

| # | Severity | File | Lines | Vulnerability | Confidence |
|---|----------|------|-------|---------------|------------|
| 1 | HIGH | `.github/workflows/delivery.yml` | 20-35 | A repository writer can push directly to `main` without review. The publishing environment requires no approval; publication depends on NuGet.org settings and secrets that could not be verified. | 10/10 |

This scenario requires repository write access or other relevant privileges.

## Verified configuration and limitations

- The modified delivery workflow is local and had not been deployed to the
  examined remote branches. The remote `main` workflow still used the legacy
  API key; the remote `release/3.2.0` workflow used OIDC without the protected
  environment and limited its login step to `main`.
- The GitHub environment `nuget-publish` exists and has deployment branch
  policies for `main`, `release/**/*` and `hotfix/**/*`. It has no required
  reviewers and allows administrator bypass.
- The `main` ruleset restricts deletion, non-fast-forward updates and
  non-linear history, but does not restrict ordinary updates or require pull
  requests. Administrators can bypass the ruleset.
- GitHub confirms that the release ruleset applies to `release/3.2.0` and
  restricts creation, deletion, non-fast-forward updates and ordinary updates.
  It has no bypass actors; verify how authorized maintainers can create and
  update release branches. The effect on pull-request merges was not tested.
- The ruleset named "Protect develop branch" targets the default branch,
  `develop`. It requires pull requests but specifies zero approvals.
- The environment's `release/**/*` pattern should match `release/3.2.0`
  using Ruby `File.fnmatch` semantics, but an effective deployment decision
  for that branch was not verified.
- The GitHub API denied access to the repository and environment secret
  inventories. The presence of `NUGET_USER` and `NUGET_API_KEY` is unknown.
- The integration workflow passes `NUGET_API_KEY` to builds on internal
  branches and pull requests. If this secret exists and permits publishing,
  it remains an independent publishing path; fork pull requests normally do
  not receive repository secrets.
- NuGet.org trusted-publisher policies and package scopes could not be
  inspected. In particular, whether NuGet requires `nuget-publish` and whether
  an older policy without an environment restriction still exists are unknown.
  A branch workflow can request an OIDC token after removing its environment
  reference; whether NuGet exchanges it depends on those policies.

## Recommendations

1. Require pull requests and independent approvals on `main`, including
   review of workflow, build and package-source changes. Limit bypass
   permissions and verify the intended release-branch maintenance path.
2. Require approval from trusted reviewers for `nuget-publish` and disable
   administrative bypass where appropriate. Verify that deployment branch
   patterns cover only the intended branches.
3. Configure the NuGet.org policy for `delivery.yml` to require
   `nuget-publish` and restrict its package scopes. Remove overlapping policies
   that do not require the environment.
4. Audit the legacy NuGet API key and its consumers. Migrate publishing away
   from the key and revoke it when no longer needed, without disrupting
   intended hotfix publishing.
5. Pin third-party actions to reviewed immutable commit SHAs and minimize
   `GITHUB_TOKEN` permissions.

References: [NuGet trusted publishing](https://learn.microsoft.com/en-us/nuget/nuget-org/trusted-publishing),
[GitHub ruleset rules](https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/managing-rulesets/available-rules-for-rulesets),
and [GitHub deployment environments](https://docs.github.com/en/actions/reference/workflows-and-actions/deployments-and-environments).
