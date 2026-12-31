using System.Collections.Generic;
using System.Threading.Tasks;
using AwesomeAssertions;
using Candoumbe.Pipelines.Components;
using Fallout.Common.IO;
using Fallout.Solutions;
using Xunit;

namespace Candoumbe.Pipelines.Tests;

public class IUnitTestTests
{
    [Fact]
    public void Given_DefaultImplementation_When_AccessingUnitTestResultsDirectory_Then_ReturnsUnitTestsUnderTestResultDirectory()
    {
        // Arrange
        IUnitTest sut = new UnitTestBuild();

        // Act
        AbsolutePath actual = sut.UnitTestResultsDirectory;

        // Assert
        actual.Should().Be(sut.TestResultDirectory / "unit-tests");
    }

    [Fact]
    public void Given_DefaultImplementation_When_AccessingUnitTestsProjects_Then_ReturnsEmptyCollection()
    {
        // Arrange
        IUnitTest sut = new UnitTestBuild();

        // Act
        IEnumerable<Project> actual = sut.UnitTestsProjects;

        // Assert
        actual.Should().BeEmpty();
    }

    [Fact]
    public async Task Given_MtpProject_When_RunningUnitTestsTarget_Then_PassesTheFullProjectPath()
    {
        // Act
        (int ExitCode, string Output) result = await MtpTargetExecution.RunAsync("UnitTests");

        // Assert
        result.ExitCode.Should().Be(0, result.Output);
        result.Output.Should().Contain("MTP_PROJECT_ACCEPTED:");
        result.Output.Should().Contain("Mtp.UnitTests.csproj");
    }
}
