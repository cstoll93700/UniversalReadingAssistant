using System.Text;
using System.Text.RegularExpressions;

namespace UniversalReadingAssistant.Core.Services;

public static class TextFormatter
{
    public static string Clean(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        text = text.Replace("\r\n", "\n");

        // Remove extra spaces
        text = Regex.Replace(text, @"[ \t]+", " ");

        // Split into lines
        var lines = text.Split('\n');

        var result = new StringBuilder();

        foreach (var line in lines)
        {
            var trimmed = line.Trim();

            if (string.IsNullOrWhiteSpace(trimmed))
            {
                result.AppendLine();
                continue;
            }

            // Detect end of sentence
            bool endsParagraph =
                trimmed.EndsWith(".") ||
                trimmed.EndsWith("!") ||
                trimmed.EndsWith("?") ||
                trimmed.EndsWith(":");

            result.Append(trimmed);

            if (endsParagraph)
            {
                result.AppendLine();
                result.AppendLine();
            }
            else
            {
                result.Append(' ');
            }
        }

        return result.ToString();
    }
}