using RAGLearning.API.Models.Documents;

namespace RAGLearning.API.Extraction;

public interface IExtractionEngine
{
    ExtractionStrategy Strategy { get; }

    Task<UnifiedDocumentModel> ExtractAsync(ExtractionContext context);
}