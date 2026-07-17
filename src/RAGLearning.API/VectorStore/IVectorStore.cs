using RAGLearning.API.Models.Chunking;
using RAGLearning.API.Models.Embedding;

namespace RAGLearning.API.VectorStore;

public interface IVectorStore
{
    Task StoreAsync(
        Chunk chunk,
        EmbeddingVector embedding);
}