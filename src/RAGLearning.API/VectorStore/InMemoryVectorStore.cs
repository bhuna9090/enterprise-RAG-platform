using RAGLearning.API.Models.Chunking;
using RAGLearning.API.Models.Embedding;

namespace RAGLearning.API.VectorStore;

public class InMemoryVectorStore : IVectorStore
{
    private readonly Dictionary<Guid, (Chunk Chunk, EmbeddingVector Embedding)> _store = [];

    public Task StoreAsync(
        Chunk chunk,
        EmbeddingVector embedding)
    {
        _store[chunk.Id] = (chunk, embedding);

        return Task.CompletedTask;
    }

    public IReadOnlyDictionary<Guid, (Chunk Chunk, EmbeddingVector Embedding)> GetAll()
    {
        return _store;
    }

    public int Count()
    {
        return _store.Count;
    }
}