using RAGLearning.API.Models.Chunking;

namespace RAGLearning.API.Chunking;

public interface IChunker
{
    ChunkingStrategy Strategy { get; }

    Task<IReadOnlyList<Chunk>> ChunkAsync(
        ChunkingContext context);
}