namespace RAGLearning.API.Models.Embedding;

public class EmbeddingVector
{
    public Guid ChunkId { get; init; }

    public float[] Vector { get; init; } = Array.Empty<float>();
}