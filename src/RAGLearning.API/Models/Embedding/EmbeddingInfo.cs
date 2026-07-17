namespace RAGLearning.API.Models.Embedding;

public class EmbeddingInfo
{
    public Guid ChunkId { get; init; }

    public int VectorDimensions { get; init; }
}