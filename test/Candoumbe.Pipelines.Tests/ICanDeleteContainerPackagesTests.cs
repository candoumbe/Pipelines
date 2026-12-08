using System;
using AwesomeAssertions;
using Candoumbe.Pipelines.Components.GitHub;
using Fallout.Common;
using Candoumbe.Pipelines.Components.GitHub;
using Xunit;

namespace Candoumbe.Pipelines.Tests;

public class ICanDeleteContainerPackagesTests
{
    [Fact]
    public void Given_Component_When_AccessingDeleteContainerImages_Then_ReturnsTarget()
    {
        ICanDeleteContainerPackages sut = new ContainerPackageBuild();
        sut.DeleteContainerImages.Should().NotBeNull();
    }
}

internal sealed class ContainerPackageBuild : FalloutBuild, ICanDeleteContainerPackages;
