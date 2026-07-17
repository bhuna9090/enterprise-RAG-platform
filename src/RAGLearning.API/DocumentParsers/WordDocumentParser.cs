using RAGLearning.API.Models.Documents;

namespace RAGLearning.API.DocumentParsers;

public class WordDocumentParser : IDocumentParser
{
    public DocumentType SupportedDocumentType => DocumentType.Word;

    public Task<UnifiedDocumentModel> ParseAsync(IFormFile file)
    {
        throw new NotImplementedException();
    }
}