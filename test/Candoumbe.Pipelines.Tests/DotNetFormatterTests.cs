using System;
using System.Text.Json;
using AwesomeAssertions;
using Candoumbe.Pipelines.Components.Formatting;
using Xunit;

namespace Candoumbe.Pipelines.Tests;

public class DotNetFormatterTests
{
    [Theory]
    [InlineData("[\"Analyzers\", \"Style\", \"Whitespace\"]")]
    [InlineData("[\"analyzers\", \"STYLE\", \"whiteSPACE\"]")]
    public void Given_FormatterNames_When_Deserializing_Then_ReturnsMatchingFormatters(string json)
    {
        DotNetFormatter[] actual = JsonSerializer.Deserialize<DotNetFormatter[]>(json);

        actual.Should().Equal(DotNetFormatter.Analyzers, DotNetFormatter.Style, DotNetFormatter.Whitespace);
    }

    [Theory]
    [InlineData("[\"unknown\"]")]
    [InlineData("[42]")]
    public void Given_InvalidFormatter_When_Deserializing_Then_ThrowsJsonException(string json)
    {
        Action act = () => JsonSerializer.Deserialize<DotNetFormatter[]>(json);

        act.Should().Throw<JsonException>();
    }

    [Fact]
    public void Given_Formatters_When_SerializingAndDeserializing_Then_PreservesNames()
    {
        DotNetFormatter[] formatters = [DotNetFormatter.Analyzers, DotNetFormatter.Style, DotNetFormatter.Whitespace];

        string json = JsonSerializer.Serialize(formatters);
        DotNetFormatter[] actual = JsonSerializer.Deserialize<DotNetFormatter[]>(json);

        json.Should().Be("[\"Analyzers\",\"Style\",\"Whitespace\"]");
        actual.Should().Equal(formatters);
    }

    [Fact]
    public void Given_AnalyzersFormatter_When_ConvertingToString_Then_ReturnsAnalyzers()
    {
        // Arrange
        DotNetFormatter formatter = DotNetFormatter.Analyzers;

        // Act
        string actual = formatter;

        // Assert
        actual.Should().Be("Analyzers");
    }

    [Fact]
    public void Given_StyleFormatter_When_ConvertingToString_Then_ReturnsStyle()
    {
        // Arrange
        DotNetFormatter formatter = DotNetFormatter.Style;

        // Act
        string actual = formatter;

        // Assert
        actual.Should().Be("Style");
    }

    [Fact]
    public void Given_WhitespaceFormatter_When_ConvertingToString_Then_ReturnsWhitespace()
    {
        // Arrange
        DotNetFormatter formatter = DotNetFormatter.Whitespace;

        // Act
        string actual = formatter;

        // Assert
        actual.Should().Be("Whitespace");
    }
}
