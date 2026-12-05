using UniversalReadingAssistant.Core.Interfaces;
using UniversalReadingAssistant.Core.Models;

namespace UniversalReadingAssistant.DocumentReaders.Text;

public class TextFileReader : IDocumentReader
{
    public async Task<TextDocument> ReadAsync(string filePath)
    {
        var content = await File.ReadAllTextAsync(filePath);

        return new TextDocument
        {
            Title = Path.GetFileNameWithoutExtension(filePath),
            Content = content,
            SourcePath = filePath
        };
    }
}