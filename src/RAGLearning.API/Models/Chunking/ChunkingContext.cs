namespace RAGLearning.API.Models.Chunking;

public class ChunkingContext
{
    public required UnifiedDocumentModel Document { get; init; }

    public required ChunkingStrategy Strategy { get; init; }

    public int ChunkSize { get; init; } = 500;

    public int ChunkOverlap { get; init; } = 50;
}