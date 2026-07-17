using RAGLearning.API.Models.Documents;

namespace RAGLearning.API.DocumentParsers;

public class PdfDocumentParser : IDocumentParser
{
    public DocumentType SupportedDocumentType => DocumentType.Pdf;

    public Task<UnifiedDocumentModel> ParseAsync(IFormFile file)
    {
        throw new NotImplementedException();
    }
}