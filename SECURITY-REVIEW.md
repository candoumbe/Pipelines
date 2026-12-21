# Security review: package publishing

Review date: 2026-12-21. Scope: the delivery and integration workflows, the
NuGet publishing target, and the repository rules visible through GitHub.
No exploit or package publication was attempted.

| # | Severity | File | Lines | Vulnerability | Confidence |
|---|----------|------|-------|---------------|------------|
| 1 | HIGH | `.github/workflows/delivery.yml` | 23, 30-33, 66-72 | Internal pull requests run build code with elevated workflow permissions. A contributor with repository write access can also change the workflow on a branch; its `if` condition is not an independent authorization boundary. If the NuGet trusted-publisher policy does not require a protected environment, this can permit unauthorized NuGet publishing. | 8/10 |

Pull requests from forks normally receive a read-only token and no repository
secrets; the finding specifically concerns actors able to push to the
repository. The NuGet policy and its package scopes could not be verified, so
the NuGet publishing impact is conditional.

## Additional observations

- The integration workflow passes `NUGET_API_KEY` to a target that permits
  publishing from release and hotfix branches. If that long-lived secret still
  exists and is authorized to publish, it provides another publishing path.
  Access to the repository secret inventory was denied, so its existence and
  scope were not verified.
- The active release ruleset targets `refs/heads/release/**/*` and restricts
  creation, deletion and non-fast-forward updates. It does not restrict
  ordinary updates to an existing release branch. Its bypass list is empty;
  check whether the intended maintainer can create release branches.
- No effective rules were returned for `main`. The only configured GitHub
  environment visible during the review was `copilot`; no protected
  publishing environment was found.

## Recommendations

1. Split pull-request validation from publishing. Give validation jobs
   read-only permissions, and grant publishing permissions only to the
   publishing job.
2. Create and configure a protected GitHub environment before using it:
   restrict deployment branches, require a trusted reviewer where available,
   and limit administrative bypass. Configure the NuGet trusted-publisher
   policy to require that exact environment and remove any overlapping policy
   that does not require it. An environment named only in a workflow is not a
   security boundary if it is unprotected or NuGet does not require it.
3. Restrict both creation and updates of release branches to authorized
   maintainers, and protect `main`. Verify the patterns cover every permitted
   branch name, and protect workflow and build changes with appropriate review.
4. Audit existing NuGet API keys and secrets; revoke the legacy key if no
   longer needed, or reduce its scope and isolate its use. Limit trusted
   publishing policy scopes to the required packages.
5. Pin third-party actions to reviewed immutable commit SHAs and minimize
   `GITHUB_TOKEN` permissions.

References: [NuGet trusted publishing](https://learn.microsoft.com/en-us/nuget/nuget-org/trusted-publishing),
[GitHub ruleset rules](https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/managing-rulesets/available-rules-for-rulesets),
and [GitHub deployment environments](https://docs.github.com/en/actions/reference/workflows-and-actions/deployments-and-environments).
