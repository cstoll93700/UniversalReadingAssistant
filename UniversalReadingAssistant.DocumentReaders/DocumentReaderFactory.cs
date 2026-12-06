using UniversalReadingAssistant.Core.Interfaces;
using UniversalReadingAssistant.DocumentReaders.Pdf;
using UniversalReadingAssistant.DocumentReaders.Text;
using UniversalReadingAssistant.DocumentReaders.Epub;

namespace UniversalReadingAssistant.DocumentReaders;

public static class DocumentReaderFactory
{
    public static IDocumentReader Create(string filePath)
    {
        string extension =
            Path.GetExtension(filePath).ToLowerInvariant();

        return extension switch
        {
            ".pdf" => new PdfReader(),
            ".txt" => new TextFileReader(),
            ".epub" => new EpubDocumentReader(),

            _ => throw new NotSupportedException(
                $"Unsupported file type: {extension}")
        };
    }
}