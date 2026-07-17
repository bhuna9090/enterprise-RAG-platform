using RAGLearning.API.Chunking;
using RAGLearning.API.Models.Chunking;

namespace RAGLearning.API.Processing;

public class ChunkingStrategySelector
{
    private readonly IReadOnlyDictionary<ChunkingStrategy, IChunker> _chunkers;

    public ChunkingStrategySelector(IEnumerable<IChunker> chunkers)
    {
        _chunkers = chunkers.ToDictionary(c => c.Strategy);
    }

    public async Task<IReadOnlyList<Chunk>> ChunkAsync(
        UnifiedDocumentModel document)
    {
        ArgumentNullException.ThrowIfNull(document);

        var strategy = SelectStrategy(document);

        var context = new ChunkingContext
        {
            Document = document,
            Strategy = strategy
        };

        return await _chunkers[strategy]
            .ChunkAsync(context);
    }

    private static ChunkingStrategy SelectStrategy(
        UnifiedDocumentModel document)
    {
        // Version 1:
        // Every document uses the Text chunker.
        // We'll add intelligent strategy selection later.

        return ChunkingStrategy.Text;
    }
}