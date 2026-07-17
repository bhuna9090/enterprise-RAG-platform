using RAGLearning.API.Chunking;
using RAGLearning.API.Configuration;
using RAGLearning.API.DocumentParsers;
using RAGLearning.API.Embedding;
using RAGLearning.API.Extraction;
using RAGLearning.API.Pipelines;
using RAGLearning.API.Processing;
using RAGLearning.API.VectorStore;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// Services
builder.Services.AddSingleton<DocumentTypeClassifier>();
builder.Services.AddSingleton<ExtractionStrategySelector>();

// Extraction Engines
builder.Services.AddSingleton<IExtractionEngine, NativeExtractionEngine>();
builder.Services.AddSingleton<IExtractionEngine, AzureDocumentIntelligenceExtractionEngine>();
builder.Services.AddSingleton<IEmbeddingService, OllamaEmbeddingService>();

// Document Parsers
builder.Services.AddSingleton<IDocumentParser, TextDocumentParser>();
builder.Services.AddSingleton<IDocumentParser, WordDocumentParser>();
builder.Services.AddSingleton<IDocumentParser, PdfDocumentParser>();

//chunking
builder.Services.AddSingleton<ChunkingStrategySelector>();
builder.Services.AddSingleton<IChunker, TextChunker>();

builder.Services.AddSingleton<IVectorStore, InMemoryVectorStore>();

builder.Services.AddHttpClient();

// Embedding service and vector store
builder.Services.AddSingleton<IEmbeddingService, OllamaEmbeddingService>();
builder.Services.AddSingleton<IVectorStore, InMemoryVectorStore>();

//pipelines
builder.Services.AddSingleton<DocumentIngestionPipeline>();

builder.Services.Configure<RagOptions>(
    builder.Configuration.GetSection("RagOptions"));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();