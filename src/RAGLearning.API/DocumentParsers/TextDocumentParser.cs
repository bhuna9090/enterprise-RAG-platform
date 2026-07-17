using RAGLearning.API.Models.Documents;

namespace RAGLearning.API.DocumentParsers;

public class TextDocumentParser : IDocumentParser
{
    public DocumentType SupportedDocumentType => DocumentType.Text;

    public async Task<UnifiedDocumentModel> ParseAsync(IFormFile file)
    {
        ArgumentNullException.ThrowIfNull(file);

        await using var stream = file.OpenReadStream();
        using var reader = new StreamReader(stream);

        var plainText = await reader.ReadToEndAsync();

        return new UnifiedDocumentModel
        {
            FileName = file.FileName,
            DocumentType = DocumentType.Text,
            PlainText = plainText
        };
    }
}