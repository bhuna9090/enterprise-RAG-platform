using RAGLearning.API.DocumentParsers;
using RAGLearning.API.Models.Documents;

namespace RAGLearning.API.Extraction;

public class NativeExtractionEngine : IExtractionEngine
{
    private readonly IReadOnlyDictionary<DocumentType, IDocumentParser> _parsers;

    public ExtractionStrategy Strategy => ExtractionStrategy.Local;

    public NativeExtractionEngine(IEnumerable<IDocumentParser> parsers)
    {
        _parsers = parsers.ToDictionary(p => p.SupportedDocumentType);
    }

    public async Task<UnifiedDocumentModel> ExtractAsync(ExtractionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        if (!_parsers.TryGetValue(context.DocumentType, out var parser))
        {
            throw new NotSupportedException(
                $"No parser registered for '{context.DocumentType}'.");
        }

        return await parser.ParseAsync(context.File);
    }
}