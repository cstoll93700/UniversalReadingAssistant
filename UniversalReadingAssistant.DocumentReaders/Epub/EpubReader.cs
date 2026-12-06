using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using UniversalReadingAssistant.Core.Interfaces;
using UniversalReadingAssistant.Core.Models;
using VersOne.Epub;

namespace UniversalReadingAssistant.DocumentReaders.Epub;

public class EpubDocumentReader : IDocumentReader
{
    public async Task<TextDocument> ReadAsync(string filePath)
    {
        var book =
            await VersOne.Epub.EpubReader.ReadBookAsync(filePath);

        var content = new StringBuilder();

        foreach (var item in book.ReadingOrder)
        {
            string text = item.Content;

            // Decode HTML entities first
            text = WebUtility.HtmlDecode(text);

            // Remove scripts/styles
            text = Regex.Replace(
                text,
                @"<script.*?</script>",
                "",
                RegexOptions.Singleline | RegexOptions.IgnoreCase);

            text = Regex.Replace(
                text,
                @"<style.*?</style>",
                "",
                RegexOptions.Singleline | RegexOptions.IgnoreCase);

            // Convert paragraph tags to line breaks
            text = Regex.Replace(
                text,
                @"</p>",
                "\n\n",
                RegexOptions.IgnoreCase);

            text = Regex.Replace(
                text,
                @"<br\s*/?>",
                "\n",
                RegexOptions.IgnoreCase);

            // Remove remaining tags
            text = Regex.Replace(
                text,
                @"<.*?>",
                string.Empty);

            // Decode again just in case
            text = WebUtility.HtmlDecode(text);

            content.AppendLine(text);
            content.AppendLine();
        }

        return new TextDocument
        {
            Title = book.Title ??
                    Path.GetFileNameWithoutExtension(filePath),

            Content = content.ToString(),

            SourcePath = filePath
        };
    }
}