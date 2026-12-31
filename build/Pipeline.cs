using System;
using System.Collections.Generic;
using System.Linq;
using Candoumbe.Pipelines.Components;
using Candoumbe.Pipelines.Components.Formatting;
using Candoumbe.Pipelines.Components.GitHub;
using Candoumbe.Pipelines.Components.NuGet;
using Candoumbe.Pipelines.Components.Workflows;
using Fallout.Common;
using Fallout.Common.CI.GitHubActions;
using Fallout.Common.CI.GitHubActions.Configuration;
using Fallout.Common.IO;
using Fallout.Common.ProjectModel;
using Fallout.Common.Tools.DotNet;
using Fallout.Common.Tools.GitHub;
using Project = Fallout.Solutions.Project;

[GitHubActions("integration",
    GitHubActionsImage.UbuntuLatest,
    AutoGenerate = false,
    OnPushBranchesIgnore = [IHaveMainBranch.MainBranchName, "release/*", "hotfix/*"],
    FetchDepth = 0,
    InvokedTargets = [nameof(ICompile.Compile), nameof(IPack.Pack), nameof(IPushNugetPackages.Publish)],
    CacheKeyFiles = ["global.json", "src/**/*.csproj"],
    EnableGitHubToken = true,
    ImportSecrets =
    [
        nameof(IPushNugetPackages.NuGetApiKey)
    ],
    PublishArtifacts = true,
    OnPullRequestExcludePaths =
        [
            "docs/*",
            "README.md",
            "CHANGELOG.md",
            "LICENSE"
        ])]
[GitHubActions("delivery",
    GitHubActionsImage.UbuntuLatest,
    AutoGenerate = false,
    OnPushBranches = [IHaveMainBranch.MainBranchName, "release/*", "hotfix/*"],
    EnvironmentName = "nuget-publish",
    FetchDepth = 0,
    InvokedTargets = [nameof(ICompile.Compile), nameof(IPack.Pack), nameof(IPushNugetPackages.Publish)],
    CacheKeyFiles = ["global.json", "src/**/*.csproj"],
    EnableGitHubToken = true,
    WritePermissions = [GitHubActionsPermissions.Contents, GitHubActionsPermissions.Packages, GitHubActionsPermissions.IdToken],
    PublishArtifacts = true)]
[DotNetVerbosityMapping]
public class Pipeline : EnhancedBuild,
    IHaveSourceDirectory,
    IHaveTestDirectory,
    ICanRegenerateGitHubWorkflows,
    IClean,
    IRestore,
    IDotnetFormat,
    ICompile,
    IPushNugetPackages,
    ICreateGithubRelease,
    IUnitTest,
    IDoChoreWorkflow,
    IGitFlowWithPullRequest,
    IConfigureGitHubActions
{
    ///<inheritdoc/>
    IEnumerable<AbsolutePath> IClean.DirectoriesToDelete => this.Get<IHaveSourceDirectory>().SourceDirectory.GlobDirectories("**/*/bin", "**/*/obj");

    ///<inheritdoc/>
    IEnumerable<AbsolutePath> IClean.DirectoriesToEnsureExistence =>
    [
        this.Get<IHaveArtifacts>().OutputDirectory,
        this.Get<IHaveArtifacts>().ArtifactsDirectory
    ];

    [Required]
    [Solution]
    public Solution Solution;

    ///<inheritdoc/>
    Solution IHaveSolution.Solution => Solution;

    string IGitFlow.ReleaseBranchPrefix => "releases";

    ///<inheritdoc/>
    IEnumerable<Project> IUnitTest.UnitTestsProjects => Solution.AllProjects.Where(project => project.Name.EndsWith(".Tests", StringComparison.OrdinalIgnoreCase));


    /// Support plugins are available for:
    ///   - JetBrains ReSharper        https://nuke.build/resharper
    ///   - JetBrains Rider            https://nuke.build/rider
    ///   - Microsoft VisualStudio     https://nuke.build/visualstudio
    ///   - Microsoft VSCode           https://nuke.build/vscode
    public static int Main() => Execute<Pipeline>(x => ((ICompile)x).Compile);

    ///<inheritdoc/>
    IEnumerable<AbsolutePath> IPack.PackableProjects => this.Get<IHaveSourceDirectory>().SourceDirectory.GlobFiles("**/*.csproj");

    ///<inheritdoc/>
    IEnumerable<AbsolutePath> ICreateGithubRelease.Assets => this.Get<IPack>().OutputDirectory.GlobFiles("**/*.nupkg;**/*.snupkg");

    ///<inheritdoc/>
    IEnumerable<PushNugetPackageConfiguration> IPushNugetPackages.PublishConfigurations =>
    [
        new NugetPushConfiguration(
            apiKey: this.As<IPushNugetPackages>()?.NuGetApiKey,
            source: new Uri("https://api.nuget.org/v3/index.json"),
            canBeUsed: () => this.As<IPushNugetPackages>()?.NuGetApiKey is not null
        ),
        new GitHubPushNugetConfiguration(
            githubToken: this.Get<ICreateGithubRelease>()?.GitHubToken,
            source: new Uri($"https://nuget.pkg.github.com/{this.Get<IHaveGitHubRepository>().GitRepository.GetGitHubOwner()}/index.json"),
            canBeUsed: () => this is ICreateGithubRelease { GitHubToken: not null })
    ];

    /// <inheritdoc/>
    void IConfigureGitHubActions.ConfigureSteps(GitHubActionsStepPipeline pipeline)
    {
        if (pipeline.WorkflowName != "delivery")
        {
            return;
        }

        string hotfixBranchPrefix = this.As<IDoHotfixWorkflow>().HotfixBranchPrefix;
        string releaseBranchPrefix = this.As<IGitFlow>().ReleaseBranchPrefix;
        const string mainBranchName = IHaveMainBranch.MainBranchName;
        string publishCondition = $"github.event_name == 'push' && (github.ref == 'refs/heads/{mainBranchName}' || startsWith(github.ref, 'refs/heads/{releaseBranchPrefix}/') || startsWith(github.ref, 'refs/heads/{hotfixBranchPrefix}/'))";

        pipeline.Insert(GitHubActionsStepPosition.PreRun, new GitHubActionsCustomStep
        {
            Name = "NuGet login (trusted publishing)",
            Id = "nuget-login",
            Uses = "NuGet/login@v1",
            If = publishCondition,
            With = new Dictionary<string, string> { ["user"] = "${{ secrets.NUGET_USER }}" }
        });

        // Exported through GITHUB_ENV: a step-level env would take precedence over the value.
        pipeline.Insert(GitHubActionsStepPosition.PreRun, new GitHubActionsCustomStep
        {
            Name = "Export NuGet API key",
            If = publishCondition,
            Env = new Dictionary<string, string> { ["NUGET_API_KEY"] = "${{ steps.nuget-login.outputs.NUGET_API_KEY }}" },
            Shell = "bash",
            Run = ["echo \"NuGetApiKey=$NUGET_API_KEY\" >> \"$GITHUB_ENV\""]
        });
    }

    ///<inheritdoc/>
    bool IDotnetFormat.VerifyNoChanges => IsLocalBuild;
}