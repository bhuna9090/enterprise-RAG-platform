namespace RAGLearning.API.Models.Documents;

public sealed class ExtractionContext
{
    public required IFormFile File { get; init; }

    public required DocumentType DocumentType { get; init; }
}