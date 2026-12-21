# Security review: package publishing

Review date: 2026-12-21. Scope: the delivery and integration workflows, the
NuGet publishing target, and repository settings visible through GitHub.
No exploit or package publication was attempted.

| # | Severity | File | Lines | Vulnerability | Confidence |
|---|----------|------|-------|---------------|------------|
| 1 | HIGH | `.github/workflows/delivery.yml` | 25-34 | `main` is unprotected and the publishing environment requires no approval. A repository writer can change the workflow and potentially publish if the NuGet policy accepts the resulting identity. | 8/10 |
| 2 | HIGH | `.github/workflows/integration.yml` | 19-23, 49-53 | Internal branch and pull-request workflows receive the legacy `NUGET_API_KEY` if that repository secret exists. Its existence and scope could not be verified. | 8/10 |
| 3 | HIGH | `.github/workflows/delivery.yml` | 20-24 | The release ruleset restricts creation, deletion and non-fast-forward updates, but does not restrict ordinary updates to existing release branches. | 9/10 |

These scenarios require repository write access or other relevant privileges;
pull requests from forks normally do not receive repository secrets.

## Verified configuration and limitations

- The GitHub environment `nuget-publish` exists and has deployment branch
  policies for `main`, `release/**/*` and `hotfix/**/*`. It has no required
  reviewers and allows administrator bypass.
- `main` has no effective branch protection. The ruleset named "Protect
  develop branch" targets the default branch, which is `develop`.
- GitHub confirms that the release ruleset applies to `release/3.2.0`. Its
  `creation`, `deletion` and `non_fast_forward` rules do not restrict ordinary
  updates. The environment's `release/**/*` pattern should match that branch
  using Ruby `File.fnmatch` semantics, but an effective deployment decision
  for that branch was not verified.
- The GitHub API denied access to the repository and environment secret
  inventories. The presence of `NUGET_USER` and `NUGET_API_KEY` is unknown.
- NuGet.org trusted-publisher policies and package scopes could not be
  inspected. In particular, whether NuGet requires `nuget-publish` and whether
  an older policy without an environment restriction still exists are unknown.
  A branch workflow can request an OIDC token after removing its environment
  reference; whether NuGet exchanges it depends on those policies.

## Recommendations

1. Protect `main` and restrict both creation and ordinary updates of release
   branches to authorized maintainers. Require review of workflow, build and
   package-source changes, and limit bypass permissions.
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
