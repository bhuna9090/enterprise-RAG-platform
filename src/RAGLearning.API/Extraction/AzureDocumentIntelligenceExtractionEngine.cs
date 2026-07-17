using RAGLearning.API.Models.Documents;

namespace RAGLearning.API.Extraction;

public class AzureDocumentIntelligenceExtractionEngine : IExtractionEngine
{
    public ExtractionStrategy Strategy
        => ExtractionStrategy.AzureDocumentIntelligence;

    public Task<UnifiedDocumentModel> ExtractAsync(ExtractionContext context)
    {
        throw new NotImplementedException();
    }
}