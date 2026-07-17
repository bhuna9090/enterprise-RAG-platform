using RAGLearning.API.Models.Chunking;
using RAGLearning.API.Models.Embedding;

namespace RAGLearning.API.Embedding;

public interface IEmbeddingService
{
    Task<EmbeddingVector> GenerateEmbeddingAsync(Chunk chunk);
}