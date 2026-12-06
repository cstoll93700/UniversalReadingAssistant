using System.Text;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using UniversalReadingAssistant.Core.Interfaces;
using UniversalReadingAssistant.Core.Models;

namespace UniversalReadingAssistant.DocumentReaders.Docx;

public class DocxReader : IDocumentReader
{
    public Task<TextDocument> ReadAsync(string filePath)
    {
        var content = new StringBuilder();

        using var document =
            WordprocessingDocument.Open(filePath, false);

        var body =
            document.MainDocumentPart?.Document.Body;

        if (body != null)
        {
            foreach (var paragraph in body.Elements<Paragraph>())
            {
                content.AppendLine(paragraph.InnerText);
                content.AppendLine();
            }
        }

        return Task.FromResult(
            new TextDocument
            {
                Title = Path.GetFileNameWithoutExtension(filePath),
                Content = content.ToString(),
                SourcePath = filePath
            });
    }
}