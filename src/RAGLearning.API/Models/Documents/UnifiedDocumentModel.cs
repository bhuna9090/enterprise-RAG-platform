using RAGLearning.API.Models.Documents;
public class UnifiedDocumentModel
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public string FileName { get; init; } = string.Empty;

    public DocumentType DocumentType { get; init; }

    public string PlainText { get; init; } = string.Empty;
}