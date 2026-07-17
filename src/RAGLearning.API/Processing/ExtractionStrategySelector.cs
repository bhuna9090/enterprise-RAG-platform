using RAGLearning.API.Extraction;
using RAGLearning.API.Models.Documents;

namespace RAGLearning.API.Processing;

public class ExtractionStrategySelector
{
    private readonly DocumentTypeClassifier _documentTypeClassifier;

    private readonly IReadOnlyDictionary<ExtractionStrategy, IExtractionEngine> _engines;

    public ExtractionStrategySelector(
        DocumentTypeClassifier documentTypeClassifier,
        IEnumerable<IExtractionEngine> engines)
    {
        _documentTypeClassifier = documentTypeClassifier;

        _engines = engines.ToDictionary(e => e.Strategy);
    }

    public async Task<UnifiedDocumentModel> ExtractAsync(IFormFile file)
    {
        ArgumentNullException.ThrowIfNull(file);

        var documentType = _documentTypeClassifier.Classify(file);

        var strategy = SelectStrategy(documentType);

        var context = new ExtractionContext
        {
            File = file,
            DocumentType = documentType
        };

        return await _engines[strategy]
            .ExtractAsync(context);
    }

    private static ExtractionStrategy SelectStrategy(DocumentType documentType)
    {
        return documentType switch
        {
            DocumentType.Text => ExtractionStrategy.Local,

            DocumentType.Word => ExtractionStrategy.Local,

            DocumentType.Pdf => ExtractionStrategy.Local,

            _ => throw new NotSupportedException(
                $"No extraction strategy configured for '{documentType}'.")
        };
    }
}