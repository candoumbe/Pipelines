using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Candoumbe.Pipelines.Components.Formatting;

/// <summary>
/// Converts formatter names to and from JSON strings.
/// </summary>
public sealed class DotNetFormatterJsonConverter : JsonConverter<DotNetFormatter>
{
    /// <inheritdoc />
    public override DotNetFormatter Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType is not JsonTokenType.String)
        {
            throw new JsonException("A formatter must be specified as a string.");
        }

        string name = reader.GetString();
        return name switch
        {
            string value when string.Equals(value, DotNetFormatter.Analyzers, StringComparison.OrdinalIgnoreCase) => DotNetFormatter.Analyzers,
            string value when string.Equals(value, DotNetFormatter.Style, StringComparison.OrdinalIgnoreCase) => DotNetFormatter.Style,
            string value when string.Equals(value, DotNetFormatter.Whitespace, StringComparison.OrdinalIgnoreCase) => DotNetFormatter.Whitespace,
            _ => throw new JsonException($"Unknown formatter '{name}'.")
        };
    }

    /// <inheritdoc />
    public override void Write(Utf8JsonWriter writer, DotNetFormatter value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value);
    }
}
