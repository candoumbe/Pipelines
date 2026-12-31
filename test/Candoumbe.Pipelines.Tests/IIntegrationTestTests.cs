using System.Collections.Generic;
using System.Threading.Tasks;
using AwesomeAssertions;
using Candoumbe.Pipelines.Components;
using Fallout.Common.IO;
using Fallout.Solutions;
using Xunit;

namespace Candoumbe.Pipelines.Tests;

public class IIntegrationTestTests
{
    [Fact]
    public void Given_DefaultImplementation_When_AccessingIntegrationTestResultsDirectory_Then_ReturnsIntegrationTestsUnderTestResultDirectory()
    {
        // Arrange
        IIntegrationTest sut = new IntegrationTestBuild();

        // Act
        AbsolutePath actual = sut.IntegrationTestResultsDirectory;

        // Assert
        actual.Should().Be(sut.TestResultDirectory / "integration-tests");
    }

    [Fact]
    public void Given_DefaultImplementation_When_AccessingIntegrationTestsProjects_Then_ReturnsEmptyCollection()
    {
        // Arrange
        IIntegrationTest sut = new IntegrationTestBuild();

        // Act
        IEnumerable<Project> actual = sut.IntegrationTestsProjects;

        // Assert
        actual.Should().BeEmpty();
    }

    [Fact]
    public async Task Given_MtpProject_When_RunningIntegrationTestsTarget_Then_PassesTheFullProjectPath()
    {
        // Act
        (int ExitCode, string Output) result = await MtpTargetExecution.RunAsync("IntegrationTests");

        // Assert
        result.ExitCode.Should().Be(0, result.Output);
        result.Output.Should().Contain("MTP_PROJECT_ACCEPTED:");
        result.Output.Should().Contain("Mtp.IntegrationTests.csproj");
    }
}
