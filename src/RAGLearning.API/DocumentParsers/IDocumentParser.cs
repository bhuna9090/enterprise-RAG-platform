using RAGLearning.API.Models.Documents;

namespace RAGLearning.API.DocumentParsers;

public interface IDocumentParser
{
    DocumentType SupportedDocumentType { get; }

    Task<UnifiedDocumentModel> ParseAsync(IFormFile file);
}