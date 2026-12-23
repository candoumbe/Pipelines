using System;
using AwesomeAssertions;
using Candoumbe.Pipelines.Components;
using Candoumbe.Pipelines.Components.GitHub;
using Fallout.Common.IO;
using Xunit;

namespace Candoumbe.Pipelines.Tests;

public class GitHubReleaseNotesTests
{
    [Theory]
    [InlineData("CHANGELOG.md", "3.2.1", "### Fixes\n- Exact fix")]
    [InlineData("CHANGELOG.md", "3.2.2", "### Fixes\n- Future fix")]
    [InlineData("CHANGELOG.md", "3.2.0", "")]
    [InlineData("NO-MATCH.md", "3.2.2", "")]
    [InlineData("NO-SECTIONS.md", "3.2.2", "")]
    [InlineData("FORMATTING.md", "3.2.1", "### Fixes\n- First fix")]
    [InlineData("VERSIONS.md", "3.2.1-rc.1", "- Prerelease change")]
    [InlineData("VERSIONS.md", "3.2.1", "")]
    [InlineData("VERSIONS.md", "3.3.0", "- First")]
    public void ExtractReleaseNotesFor_SelectsNotesFromFile(string fileName, string version, string expected)
    {
        // Arrange
        IHaveChangeLog build = new ChangeLogBuild();
        AbsolutePath path = build.RootDirectory / "test" / "Candoumbe.Pipelines.Tests" / "Fixtures" / fileName;

        // Act
        string actual = path.ExtractReleaseNotesFor(version);

        // Assert
        actual.Should().Be(expected);
    }

    [Fact]
    public void ExtractReleaseNotesFor_ReturnsEmptyWhenFileIsMissing()
    {
        // Arrange
        IHaveChangeLog build = new ChangeLogBuild();
        AbsolutePath path = build.RootDirectory / $"missing-changelog-{Guid.NewGuid():N}.md";

        // Act
        string actual = path.ExtractReleaseNotesFor("3.2.1");

        // Assert
        actual.Should().BeEmpty();
    }
}
