using System.Collections.Generic;
using System.Reflection;
using AwesomeAssertions;
using Candoumbe.Pipelines.Components;
using Fallout.Common.Tooling;
using Fallout.Common.Tools.Codecov;
using Xunit;

namespace Candoumbe.Pipelines.Tests;

public class CodecovFileArgumentsTests
{
    [Fact]
    public void RepeatFileOptions_PreservesSettingsAndExistingAdditionalArguments()
    {
        CodecovSettings settings = new CodecovSettings()
            .SetFiles("first.xml", "second report.xml")
            .SetBranch("develop")
            .SetSha("abc123")
            .SetToken("example-token")
            .AddProcessAdditionalArguments("--dryRun");

        CodecovSettings actual = CodecovFileArguments.RepeatFileOptions(settings);

        actual.Files.Should().BeNull();
        actual.ProcessAdditionalArguments.Should().Equal("--dryRun", "--file", "\"first.xml\"", "--file", "\"second report.xml\"");
        GetArguments(actual).Should().Equal("--branch", "develop", "--sha", "abc123", "--token", "example-token",
            "--dryRun", "--file", "\"first.xml\"", "--file", "\"second report.xml\"");
        actual.Branch.Should().Be("develop");
        actual.Sha.Should().Be("abc123");
        actual.Token.Should().Be("example-token");
    }

    [Fact]
    public void RepeatFileOptions_HandlesNoFiles()
    {
        CodecovSettings actual = CodecovFileArguments.RepeatFileOptions(new CodecovSettings());

        actual.Files.Should().BeNull();
        actual.ProcessAdditionalArguments.Should().BeEmpty();
        GetArguments(actual).Should().BeEmpty();
    }

    [Fact]
    public void RepeatFileOptions_QuotesSingleFileContainingBackslashAndQuote()
    {
        CodecovSettings settings = new CodecovSettings().SetFiles("report\\\".xml");

        GetArguments(CodecovFileArguments.RepeatFileOptions(settings)).Should()
            .Equal("--file", "\"report\\\\\\\".xml\"");
    }

    private static IEnumerable<string> GetArguments(CodecovSettings settings) =>
        (IEnumerable<string>)typeof(ToolOptions).GetMethod("GetArguments", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(settings, null)!;
}
