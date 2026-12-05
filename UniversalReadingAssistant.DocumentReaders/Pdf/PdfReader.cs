using System.Text;
using UglyToad.PdfPig;
using UniversalReadingAssistant.Core.Interfaces;
using UniversalReadingAssistant.Core.Models;

namespace UniversalReadingAssistant.DocumentReaders.Pdf;

public class PdfReader : IDocumentReader
{
    public Task<TextDocument> ReadAsync(string filePath)
    {
        var text = new StringBuilder();

        using var document = PdfDocument.Open(filePath);

        foreach (var page in document.GetPages())
        {
            text.AppendLine(page.Text);
        }

        return Task.FromResult(new TextDocument
        {
            Title = Path.GetFileNameWithoutExtension(filePath),
            Content = text.ToString(),
            SourcePath = filePath
        });
    }
}