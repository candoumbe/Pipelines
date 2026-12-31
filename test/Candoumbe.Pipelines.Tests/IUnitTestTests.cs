using System.Collections.Generic;
using System.IO;
using System.Linq;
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
    public async Task Given_MtpProject_When_RunningUnitTestsTarget_Then_UsesMtpTrxReportingOptions()
    {
        // Act
        (int ExitCode, string Output) result = await MtpTargetExecution.RunAsync("UnitTests");

        // Assert
        result.ExitCode.Should().Be(0, result.Output);
        result.Output.Should().Contain("MTP_PROJECT_ACCEPTED:");
        result.Output.Should().Contain("Mtp.UnitTests.csproj");
        result.Output.Should().Contain("MTP_TRX_REPORT_ENABLED");
        result.Output.Should().Contain("unit-tests");
        result.Output.Should().Contain("Mtp.UnitTests.net10.0.trx");
        result.Output.Should().Contain("Mtp.UnitTests.net8.0.trx");
        result.Output.Should().NotContain("TEST_ARGUMENT:Mtp.UnitTests.csproj:--coverage");
        result.Output.Should().NotContain("TEST_ARGUMENT:VSTest.UnitTests.csproj:--coverage");
        result.Output.Should().NotContain("CollectCoverage=true");
    }

    [Fact]
    public async Task Given_VSTestProject_When_RunningUnitTestsTarget_Then_UsesVSTestLogger()
    {
        // Act
        (int ExitCode, string Output) result = await MtpTargetExecution.RunAsync("UnitTests");

        // Assert
        result.ExitCode.Should().Be(0, result.Output);
        result.Output.Should().Contain(
            "VSTEST_LOGGER_ACCEPTED:VSTest.UnitTests.csproj:trx;LogFileName=VSTest.UnitTests.net10.0.trx");
        result.Output.Should().Contain("TEST_ARGUMENT:VSTest.UnitTests.csproj:--results-directory");
        result.Output.Split('\n').Select(line => line.TrimEnd('\r')).Should().Contain(line =>
            line.Contains("TEST_ARGUMENT:VSTest.UnitTests.csproj:")
            && line.EndsWith(Path.Combine("tests-results", "unit-tests")));
    }

    [Fact]
    public async Task Given_MtpProjectPathContainingSpaces_When_RunningUnitTests_Then_PassesEntireProjectPath()
    {
        (int ExitCode, string Output) result = await MtpTargetExecution.RunAsync("UnitTests", useFixturePathWithSpaces: true);

        result.ExitCode.Should().Be(0, result.Output);
        result.Output.Should().Contain("MTP_PROJECT_ACCEPTED:");
        result.Output.Should().Contain("pipelines fixtures ");
        result.Output.Should().Contain("Mtp.UnitTests.csproj");
    }

    [Fact]
    public async Task Given_MixedProjectsAndCoverage_When_RunningUnitTests_Then_UsesRunnerSpecificCoverageAndOverrides()
    {
        (int ExitCode, string Output) result = await MtpTargetExecution.RunAsync("UnitTests", useCoverageHost: true);

        result.ExitCode.Should().Be(0, result.Output);
        result.Output.Should().Contain("CUSTOM_MTP_PROJECT:Mtp.UnitTests");
        result.Output.Should().Contain("CUSTOM_VSTEST_PROJECT:VSTest.UnitTests");
        result.Output.Should().Contain("CUSTOM_PROJECT_SETTINGS:Mtp.UnitTests:net10.0");
        result.Output.Should().Contain("CUSTOM_PROJECT_SETTINGS:Mtp.UnitTests:net8.0");
        result.Output.Should().Contain("CUSTOM_PROJECT_SETTINGS:VSTest.UnitTests:net10.0");
        result.Output.Should().Contain("MTP_TRX_REPORT_ENABLED:");
        result.Output.Should().Contain("Mtp.UnitTests.net10.0.trx");
        result.Output.Should().Contain("Mtp.UnitTests.net8.0.trx");
        result.Output.Should().Contain("VSTEST_LOGGER_ACCEPTED:VSTest.UnitTests.csproj:trx;LogFileName=VSTest.UnitTests.net10.0.trx");
        result.Output.Should().Contain("TEST_ARGUMENT:Mtp.UnitTests.csproj:--coverage");
        result.Output.Should().Contain("TEST_ARGUMENT:Mtp.UnitTests.csproj:cobertura");
        result.Output.Should().NotContain("TEST_ARGUMENT:Mtp.UnitTests.csproj:'cobertura'");
        string[] lines = result.Output.Split('\n').Select(line => line.TrimEnd('\r')).ToArray();
        lines.Should().Contain(line => line.Contains("TEST_ARGUMENT:Mtp.UnitTests.csproj:")
            && line.EndsWith(Path.Combine("unit test results", "Mtp.UnitTests.net10.0.trx")));
        lines.Should().Contain(line => line.Contains("TEST_ARGUMENT:Mtp.UnitTests.csproj:")
            && line.EndsWith(Path.Combine("unit test results", "Mtp.UnitTests.net10.0.xml")));
        lines.Should().Contain(line => line.Contains("TEST_ARGUMENT:Mtp.UnitTests.csproj:")
            && line.EndsWith(Path.Combine("unit test results", "Mtp.UnitTests.net8.0.xml")));
        lines.Should().Contain(line => line.Contains("TEST_ARGUMENT:VSTest.UnitTests.csproj:/property:CoverletOutput=")
            && line.EndsWith(Path.Combine("unit test results", "VSTest.UnitTests.net10.0.xml")));
        result.Output.Should().Contain("TEST_ARGUMENT:VSTest.UnitTests.csproj:--results-directory");
        lines.Should().Contain(line => line.Contains("TEST_ARGUMENT:VSTest.UnitTests.csproj:")
            && line.EndsWith("unit test results"));
        result.Output.Should().Contain("TEST_ARGUMENT:VSTest.UnitTests.csproj:/property:CollectCoverage=true");
        result.Output.Should().NotContain("TEST_ARGUMENT:VSTest.UnitTests.csproj:--coverage");
        result.Output.Should().NotContain("TEST_ARGUMENT:Mtp.UnitTests.csproj:--logger");
    }
}
