using RAGLearning.API.Models.Documents;

namespace RAGLearning.API.Processing;

public class DocumentTypeClassifier
{
    public DocumentType Classify(IFormFile file)
    {
        ArgumentNullException.ThrowIfNull(file);

        var extension = Path.GetExtension(file.FileName)
                            .ToLowerInvariant();

        return extension switch
        {
            ".txt" => DocumentType.Text,
            ".docx" => DocumentType.Word,
            ".pdf" => DocumentType.Pdf,

            _ => DocumentType.Unknown
        };
    }
}