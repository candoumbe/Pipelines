using System.Linq;
using System.Text;
using Fallout.Common.Tooling;
using Fallout.Common.Tools.Codecov;

namespace Candoumbe.Pipelines.Components;

internal static class CodecovFileArguments
{
    internal static CodecovSettings RepeatFileOptions(CodecovSettings settings)
    {
        // Fallout 10.3.49 serializes Files with one --file for the entire list.
        string[] arguments = (settings.Files ?? [])
            .SelectMany(file => new[] { "--file", QuoteArgument(file) })
            .ToArray();

        return settings.Modify(options => options.Remove(() => settings.Files))
            .AddProcessAdditionalArguments(arguments);
    }

    private static string QuoteArgument(string value)
    {
        // Escape for ProcessStartInfo's argument-string parsing, including backslashes before quotes.
        StringBuilder result = new("\"");
        int backslashes = 0;
        foreach (char character in value)
        {
            if (character == '\\')
            {
                backslashes++;
                continue;
            }

            result.Append('\\', character == '"' ? (backslashes * 2) + 1 : backslashes);
            result.Append(character);
            backslashes = 0;
        }

        return result.Append('\\', backslashes * 2).Append('"').ToString();
    }
}
