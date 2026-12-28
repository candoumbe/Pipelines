using System.Text.Json;
using AwesomeAssertions;
using Candoumbe.Pipelines.Components;
using Fallout.Common;
using Fallout.Common.ProjectModel;
using Fallout.Common.Tools.DotNet;
using Fallout.Common.Tools.GitVersion;
using Fallout.Persistence.Solution.Model;
using Xunit;

namespace Candoumbe.Pipelines.Tests;

public class IHaveGitVersionTests
{
    [Fact]
    public void PackageVersion_UsesNuGetVersionEvenWhenMajorReleaseIsRequested()
    {
        IHaveGitVersion build = new VersionedBuild();

        build.PackageVersion.Should().Be("3.2.1-rc.1");
    }

    [Fact]
    public void CompileSettings_UseThePackageVersion()
    {
        VersionedBuild build = new();
        DotNetBuildSettings settings = ((ICompile)build).CompileSettingsBase(new DotNetBuildSettings());

        settings.Properties["Version"].ToString().Should().Be(((IHaveGitVersion)build).PackageVersion);
    }

    private sealed class VersionedBuild : FalloutBuild, IHaveGitVersion, ICompile
    {
        public GitVersion GitVersion => JsonSerializer.Deserialize<GitVersion>(
            """{"Major":3,"Minor":2,"Patch":1,"NuGetVersion":"3.2.1-rc.1","MajorMinorPatch":"3.2.1"}""");
        public bool Major => true;
        public Solution Solution => new(new SolutionModel(), RootDirectory / "Candoumbe.Pipelines.slnx");
    }
}
