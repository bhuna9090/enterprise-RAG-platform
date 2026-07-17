namespace RAGLearning.API.Models.Chunking;

public class Chunk
{
    public Guid Id { get; init; }

    public Guid DocumentId { get; init; }

    public int SequenceNumber { get; init; }

    public string Text { get; init; } = string.Empty;

    public ChunkMetadata Metadata { get; init; } = new();
}