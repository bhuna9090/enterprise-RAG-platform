using System.Text.Json.Serialization;

namespace RAGLearning.API.Embedding.Models;

public class OllamaEmbeddingResponse
{
    [JsonPropertyName("embeddings")]
    public List<List<float>> Embeddings { get; set; } = [];
}