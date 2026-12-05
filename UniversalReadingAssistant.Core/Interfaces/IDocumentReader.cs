using UniversalReadingAssistant.Core.Models;

namespace UniversalReadingAssistant.Core.Interfaces;

public interface IDocumentReader
{
    Task<TextDocument> ReadAsync(string filePath);
}