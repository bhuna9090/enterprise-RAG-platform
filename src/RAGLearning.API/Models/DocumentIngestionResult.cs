using RAGLearning.API.Models.Chunking;
using RAGLearning.API.Models.Embedding;

namespace RAGLearning.API.Models.Documents;

public class DocumentIngestionResult
{
    public required UnifiedDocumentModel Document { get; init; }

    public required IReadOnlyList<Chunk> Chunks { get; init; }

    public required IReadOnlyList<EmbeddingInfo> Embeddings { get; init; }
}