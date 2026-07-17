RAG Learning (.NET 8)

Overview

This project is a step-by-step implementation of a Retrieval-Augmented Generation (RAG) application using ASP.NET Core 8. The goal is to understand the complete RAG architecture by implementing every stage incrementally instead of relying on existing frameworks.

The project currently implements the complete Document Ingestion Pipeline with real embeddings generated using Ollama and the nomic-embed-text embedding model.

⸻

Current Architecture

RAGLearning.API
│
├── Controllers
│     └── DocumentController.cs
│
├── Models
│     ├── DocumentType.cs
│     ├── UnifiedDocumentModel.cs
│     ├── Chunk.cs
│     ├── ChunkMetadata.cs
│     ├── ChunkingContext.cs
│     ├── ChunkingStrategy.cs
│     ├── DocumentIngestionResult.cs
│     ├── EmbeddingInfo.cs
│     └── EmbeddingVector.cs
│
├── DocumentParsers
│     ├── IDocumentParser.cs
│     ├── TextDocumentParser.cs
│     ├── WordDocumentParser.cs
│     └── PdfDocumentParser.cs
│
├── Extraction
│     ├── IExtractionEngine.cs
│     ├── LocalExtractionEngine.cs
│     └── AzureDocumentIntelligenceExtractionEngine.cs
│
├── Chunking
│     ├── IChunker.cs
│     └── TextChunker.cs
│
├── Embeddings
│     ├── IEmbeddingService.cs
│     ├── OllamaEmbeddingService.cs
│     └── Models
│           ├── OllamaEmbeddingRequest.cs
│           └── OllamaEmbeddingResponse.cs
│
├── Pipelines
│     └── DocumentIngestionPipeline.cs
│
├── Services
│     ├── DocumentClassifier.cs
│     ├── ExtractionStrategySelector.cs
│     └── ChunkingStrategySelector.cs
│
├── VectorStore
│     ├── IVectorStore.cs
│     └── InMemoryVectorStore.cs
│
└── Program.cs

⸻

Current Features

* Upload text documents
* Document type classification
* Text extraction
* Paragraph-aware chunking
* Real embedding generation using Ollama
* In-memory vector storage
* Dependency Injection throughout the application
* Strategy Pattern for extraction and chunking
* Pipeline Pattern for document ingestion

⸻

Document Ingestion Pipeline

Upload File
      │
      ▼
DocumentController
      │
      ▼
DocumentIngestionPipeline
      │
      ▼
Document Type Classification
      │
      ▼
Extraction Strategy Selection
      │
      ▼
Text Extraction
      │
      ▼
Chunking
      │
      ▼
Embedding Generation (Ollama)
      │
      ▼
InMemory Vector Store

⸻

Technologies

* .NET 8
* ASP.NET Core Web API
* C#
* Dependency Injection
* Ollama
* nomic-embed-text Embedding Model

⸻

Implemented Design Patterns

* Strategy Pattern
* Pipeline Pattern
* Interface-based Dependency Injection
* Repository-style Vector Store Abstraction

⸻

Sample API Response

{
  "document": {
    "id": "...",
    "fileName": "Sample.txt",
    "documentType": 0
  },
  "chunks": [
    {
      "sequenceNumber": 1,
      "text": "Hello RAG World"
    },
    {
      "sequenceNumber": 2,
      "text": "This is my first RAG ingestion pipeline."
    },
    {
      "sequenceNumber": 3,
      "text": "Azure OpenAI is awesome."
    }
  ],
  "embeddings": [
    {
      "chunkId": "...",
      "vectorDimensions": 768
    }
  ]
}

⸻

Current Status

Completed

* Project setup
* Document upload API
* Document parsing architecture
* Extraction pipeline
* Paragraph-aware chunking
* Real embedding generation using Ollama
* In-memory vector storage
* End-to-end ingestion pipeline

Planned

* Cosine similarity search
* Query pipeline
* Prompt builder
* LLM integration
* Complete RAG chat experience
* Persistent vector database (Azure AI Search / Cosmos DB Vector Search)

⸻

Local Setup

Prerequisites

* .NET 8 SDK
* Ollama installed

Pull the embedding model:

ollama pull nomic-embed-text

Verify:

ollama list

Start the Ollama service if it is not already running:

ollama serve

Run the application:

dotnet run

Open Swagger:

https://localhost:<port>/swagger

Upload a .txt document using the DocumentController endpoint.

⸻

Learning Goal

This project is intended to build a production-style understanding of Retrieval-Augmented Generation (RAG) by implementing each layer individually rather than relying on high-level frameworks. Each stage is validated before moving to the next, making the architecture easier to understand, extend, and evolve.