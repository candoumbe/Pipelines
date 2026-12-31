# Candoumbe.Pipelines

[![GitHub Workflow Status (main)](https://img.shields.io/github/actions/workflow/status/candoumbe/pipelines/delivery.yml?branch=main&label=main)](https://github.com/candoumbe/Pipelines/actions/workflows/delivery.yml?query=branch%3Amain)
[![GitHub Workflow Status (develop)](https://img.shields.io/github/actions/workflow/status/candoumbe/pipelines/integration.yml?branch=develop&label=develop)](https://github.com/candoumbe/Pipelines/actions/workflows/integration.yml?query=branch%3Adevelop)
[![GitHub raw issues](https://img.shields.io/github/issues-raw/candoumbe/pipelines)](https://github.com/candoumbe/pipelines/issues)
[![Nuget](https://img.shields.io/nuget/vpre/candoumbe.pipelines)](https://nuget.org/packages/candoumbe.pipelines)

A starter development kit to script your CI/CD using [Fallout].

## Give a star

⭐ If you like or are using this project please give it a star. Thanks! ⭐

## The problem

Most of the time, to set up a CI/CD for your .NET project, you have two options :

### 1. **Going through your repository and use its embedded GUI to create the pipeline**

This approach is nice and helpful to get started. But most of the time, the history of changes made to the pipeline
is separated from the history of the code base.

### 2. **Writing a pipeline file of some sort**

Most of the time in YAML, the file that describes the steps required to build a project is provider specific.
So even though you can write YAML, knowing how to write an Azure DevOps pipeline does not really help when it comes to writing a pipeline for GitHub Actions.

## The solution

[Fallout] is a library written by [Chrimston] that helps to create builds.

This project offers an opinionated way at writing pipelines by giving a set of components
(more on that later) with the following benefits :

1. no need to go your code management tool to set up your project CI/CD.
2. no more YAML file : yeah YAML is great but the tooling is not great and the structure itself is error-prone.
3. it's just a C# project that every team member can contribute to !
4. it sits right with your source code so that each change to the pipeline is just a commit into your
codebase.

### Try it out

To get started you'll have to :

1. install [Fallout.GlobalTool] dotnet tool (locally or globally)
2. run `dotnet fallout :setup` to set up your Fallout build project
3. add [Candoumbe.Pipelines] to your build project

From this point, you should be able to customize your pipeline by adding [components] \o/.

### How does it work ?

This library is built on top of [Fallout], an open source library (inspired by [Nuke] started by [Matthias Koch]).
It provides a set of components that, when added to a pipeline, bring clever default features.

Components are C# interfaces that come with a default / opinionated implementation.
They are grouped in namespaces which correspond to their main task.

- `Candoumbe.Pipelines.Components` : contains the core components needed for general required tasks.

Let's say you have the following `Build.cs` class as your starting pipeline

```csharp
class Build : FalloutBuild
{
    public static void Main() => Execute<Build>(x => x.Compile());

    Target Compile => _ => _
        .Executes(() => {

            // Code omitted for brievity

        });
}
```

you can get rid of the `Compile` property and use the [ICompile] component instead.

```csharp
class Build : FalloutBuild, ICompile
{
    public static void Main() => Execute<Build>(x => ((ICompile)x).Compile());

}
```

In the example above, the build pipeline benefits from the [ICompile] component which comes with a default implementation of the `Compile` target.

#### Unit tests and coverage

`IUnitTest` detects Microsoft Testing Platform and VSTest projects individually, so a pipeline can run both kinds of projects. Its `IMicrosoftTestingPlatformUnitTestSettings` and `IVSTestUnitTestSettings` components configure each runner's project selection, TRX output, and coverage collection. Their methods can be overridden on the build when runner-specific customization is needed; the existing `UnitTestSettings` and `ProjectUnitTestSettings` hooks remain available.

Coverage collection is enabled when the build implements `IReportCoverage`. `IReportUnitTestCoverage` remains shared by both runners and generates reports from the collected XML files, optionally publishing them to Codecov.

#### `Candoumbe.Pipelines.Components.Workflows`

This workspace contains components related to branching strategies and providing tools that can help normalize how teams works.

[IGitFlow] and [IGitHubFlow] are two main components that helps handle branching strategy locally.

Some components are used to set the workflow to use throughout a repository and streamline the work of a developer and a team.

#### working on a feature / hotfix

```mermaid
%%{init: {"flowchart": {"htmlLabels": false}} }%%
flowchart
    A((start)) --> B[["./build feature"]]
    A -->O[["./build hotfix"]]
    O --> P{is on 'hotfix' branch ?}
    P -- yes --> finish-hotfix
    P -- no --> Q{{computes semver}}
    Q --> R{{creates 'hotfix/<semver>' branch}}
    R --> S[work on your hotfix]
    S --> T{Are you done}
    T -- yes --> O
    T -- not yet --> S
    B --> C{is on 'feature/*' branch ?}
    C -- yes --> finish-feature
    C -- no --> D[Creates a new feature/* branch]
    D --> E[Work on your feature]
    E --> F{Are you done ?}
    F --yes --> B
    F -- not yet --> E

    subgraph finish-feature[Finish feature]
      N{{Merges changes to develop branch}}
    end
    
    subgraph finish-hotfix[Finish hotfix]
       Y{{Merges changes to main branch}}
    end

    finish-hotfix --> Z
    finish-feature --> Z((end))
```

using [IGitFlowWithPullRequest] or [IGitHubFlowWithPullRequest] components, the library can automagically create
a pull request once you're done working on your feature / hotfix.

```csharp
class Build : FalloutBuild, IGitFlowWithPullRequest
{
    public static void Main() => Execute<Build>(x => x.Compile());

    Target Compile => _ => _
        .Executes(() => {

            // Code omitted for brievity

        });
}
```

or

```csharp
class Build : FalloutBuild, IGitHubFlowWithPullRequest
{
    public static void Main() => Execute<Build>(x => x.Compile());

    Target Compile => _ => _
        .Executes(() => {

            // Code omitted for brievity

        });
}
```

depending on the workflow that better suits you.

#### working on a release

To start working on a release, simply call `./build.cmd release` and your pipeline will trigger the appropriate commands to get you started.

Calling `./build.cmd release` from the release branch created will trigger
the appropriate command to finish your release.

```mermaid
%%{init: {"flowchart": {"htmlLabels": false}} }%%
flowchart
    A((start)) --> B["./build release"]
    B --> C{is on 'release/*' branch ?}
    C -- no --> create-branch
    subgraph create-branch[Create a release branch]
        G{{computes semver version}} --> H{{create release/version branch}}
    end
    create-branch --> D[Work on your release]
    C -- yes --> finish-release
    D --> E{Are you done ?}
    E --yes --> B
    E -- not yet --> D

    subgraph finish-release[Finish release]
      J[Update changelog] --> K{{validate changelog modifications}}
      K --> M{{create tag}}
      M --> N{{Merges changes to main branch}}
      N --> O{{Merges changes to develop branch}}
    end

    finish-release --> Z((end))
```

#### `Candoumbe.Pipelines.Components.NuGet`

Contains classes required to push nuget packages to repositories.

#### `Candoumbe.Pipelines.Components.GitHub`

Contains classes and components needed to interact with GitHub repositories (creating pull requests).

#### `Candoumbe.Pipelines.Components.Docker`

Contains classes and components needed to build and push docker images.

⚠️ **Some components may require additional packages and/or tools to be installed in order to be fully functional.**
**For example, the default implementation of the [IMutationTest] component uses [`Stryker`](https://nuget.org/packages/stryker) to run mutation tests**.

You can refer to [Nuke's documentation](https://www.nuke.build/docs/common/cli-tools/) to see how to reference required tools.

## Getting started

### Using the devcontainer (recommended)

The easiest way to get a fully configured development environment is to use the provided [devcontainer](.devcontainer/devcontainer.json).

**Prerequisites :**

- [Visual Studio Code](https://code.visualstudio.com/)
- [Dev Containers extension](https://marketplace.visualstudio.com/items?itemName=ms-vscode-remote.remote-containers)
- [Podman](https://podman.io/) (recommended) or [Docker](https://www.docker.com/)

**Using Podman (default) :**

The devcontainer is configured to work with Podman out of the box. Make sure your VS Code settings include :

```json
"dev.containers.dockerPath": "podman"
```

**Using Docker :**

Override the setting in your VS Code user settings :

```json
"dev.containers.dockerPath": "docker"
```

**Steps :**

1. Clone the repository
2. Open the folder in VS Code
3. When prompted, click **"Reopen in Container"** (or run `Dev Containers: Reopen in Container` from the command palette)
4. Wait for the container to build — the .NET SDK, dependencies, and tools (Fallout, GitVersion, dotnet-format) are automatically restored via `./build.sh restore`
5. Run `./build.sh compile` to verify the setup

### Without devcontainer

If you prefer to work without a devcontainer, install the following manually :

- [.NET SDK 11.0.101](https://dotnet.microsoft.com/download) (the version pinned in `global.json`; the library targets .NET 10)
- [Git](https://git-scm.com/)
- native CLI depending on your operating system.

Then run :

```bash
./build.sh restore
```

### Want to contribute ?

You can contribute by opening an [issue](https://github.com/candoumbe/Pipelines/issues/new/choose) or submitting a [feature request](https://github.com/candoumbe/Pipelines/issues/new/choose).

PRs are welcome, check out the [contribution guidelines] if you want to contribute to this project !

## Special thanks

- [Matthias Koch] for the marvelous [Nuke] library. This project would never exist without its work.

[Nuke]: https://github.com/nuke-build/nuke
[Fallout]: https://github.com/fallout-build/fallout
[Nuke.GlobalTool]: https://nuget.org/packages/Nuke.GlobalTool
[Fallout.GlobalTool]: https://nuget.org/packages/Fallout.GlobalTool
[Matthias Koch]: https://github.com/matkoch
[Candoumbe.Pipelines]: https://nuget.org/packages/Candoumbe.Pipelines
[contribution guidelines]: CONTRIBUTING.md
[semantic versioning]: https://semver.org/spec/v2.0.0.html
[ICompile]: ./src/Candoumbe.Pipelines/Components/ICompile.cs
[IMutationTest]: ./src/Candoumbe.Pipelines/Components/IMutationTest.cs
[IGitFlow]: ./src/Candoumbe.Pipelines/Components/Workflows/IGitFlow.cs
[IGitHubFlow]: ./src/Candoumbe.Pipelines/Components/Workflows/IGitHubFlow.cs
[IGitFlowWithPullRequest]: ./src/Candoumbe.Pipelines/Components/GitHub/IGitFlowWithPullRequest.cs
[IGitHubFlowWithPullRequest]: ./src/Candoumbe.Pipelines/Components/GitHub/IGitHubFlowWithPullRequest.cs