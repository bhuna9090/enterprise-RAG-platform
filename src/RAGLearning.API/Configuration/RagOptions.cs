namespace RAGLearning.API.Configuration;

public class RagOptions
{
    // Chat Model Configuration
    public int MaxContextTokens { get; set; }

    public int ReservedSystemPromptTokens { get; set; }

    public int ReservedConversationTokens { get; set; }

    public int ReservedOutputTokens { get; set; }

    // Retrieval
    public int TopK { get; set; }

    // Chunking
    public int ChunkSize { get; set; }

    public int ChunkOverlap { get; set; }

    // Embeddings
    public string EmbeddingModel { get; set; } = string.Empty;

    public string ChatModel { get; set; } = string.Empty;
}