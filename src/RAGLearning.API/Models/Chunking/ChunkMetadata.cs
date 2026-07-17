namespace RAGLearning.API.Models.Chunking;
public class ChunkMetadata
{
    public string FileName { get; init; } = string.Empty;

    public int? PageNumber { get; init; }

    public string? Heading { get; init; }

    public string? Section { get; init; }
}