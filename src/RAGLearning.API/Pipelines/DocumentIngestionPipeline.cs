using Microsoft.AspNetCore.Http;
using RAGLearning.API.Embedding;
using RAGLearning.API.Models;
using RAGLearning.API.Models.Documents;
using RAGLearning.API.Models.Embedding;
using RAGLearning.API.Processing;
using RAGLearning.API.VectorStore;

namespace RAGLearning.API.Pipelines;

public class DocumentIngestionPipeline
{
    private readonly ExtractionStrategySelector _extractionStrategySelector;
    private readonly ChunkingStrategySelector _chunkingStrategySelector;
    private readonly IEmbeddingService _embeddingService;
    private readonly IVectorStore _vectorStore;

    public DocumentIngestionPipeline(
        ExtractionStrategySelector extractionStrategySelector,
        ChunkingStrategySelector chunkingStrategySelector,
        IEmbeddingService embeddingService,
        IVectorStore vectorStore)
    {
        _extractionStrategySelector = extractionStrategySelector;
        _chunkingStrategySelector = chunkingStrategySelector;
        _embeddingService = embeddingService;
        _vectorStore = vectorStore;
    }

    public async Task<DocumentIngestionResult> ProcessAsync(IFormFile file)
    {
        // Step 1 - Extract document
        var document = await _extractionStrategySelector.ExtractAsync(file);

        // Step 2 - Chunk document
        var chunks = await _chunkingStrategySelector.ChunkAsync(document);

        // Step 3 - Generate embeddings and store them
        var embeddingInfos = new List<EmbeddingInfo>();

        foreach (var chunk in chunks)
        {
            var embedding = await _embeddingService.GenerateEmbeddingAsync(chunk);

            await _vectorStore.StoreAsync(chunk, embedding);

            embeddingInfos.Add(new EmbeddingInfo
            {
                ChunkId = chunk.Id,
                VectorDimensions = embedding.Vector.Length
            });
        }

        // Step 4 - Return ingestion result
        return new DocumentIngestionResult
        {
            Document = document,
            Chunks = chunks,
            Embeddings = embeddingInfos
        };
    }
}