using System.Net.Http.Json;
using RAGLearning.API.Models.Chunking;
using RAGLearning.API.Models.Embedding;
using RAGLearning.API.Embedding.Models;

namespace RAGLearning.API.Embedding;

public class OllamaEmbeddingService : IEmbeddingService
{
    private readonly HttpClient _httpClient;

    public OllamaEmbeddingService(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient();
        _httpClient.BaseAddress = new Uri("http://localhost:11434");
    }

    public async Task<EmbeddingVector> GenerateEmbeddingAsync(Chunk chunk)
    {
        ArgumentNullException.ThrowIfNull(chunk);

        var request = new OllamaEmbeddingRequest
        {
            Model = "nomic-embed-text:latest",
            Input = chunk.Text
        };

        var response = await _httpClient.PostAsJsonAsync(
            "/api/embed",
            request);

        response.EnsureSuccessStatusCode();

        var embeddingResponse =
            await response.Content.ReadFromJsonAsync<OllamaEmbeddingResponse>();

        if (embeddingResponse is null ||
            embeddingResponse.Embeddings.Count == 0)
        {
            throw new InvalidOperationException(
                "No embedding returned from Ollama.");
        }

        return new EmbeddingVector
        {
            ChunkId = chunk.Id,
            Vector = embeddingResponse.Embeddings[0].ToArray()
        };
    }
}