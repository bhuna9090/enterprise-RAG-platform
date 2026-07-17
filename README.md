# Enterprise RAG Learning

A production-inspired Retrieval-Augmented Generation (RAG) platform built using ASP.NET Core 8 and modern AI architecture patterns.

This project is being built incrementally to understand how enterprise-grade RAG systems are designed, implemented, and deployed without relying on high-level frameworks. Every layer is implemented from scratch to understand the architecture, design patterns, and engineering decisions behind production AI systems.

---

# Current Status

## ✅ Phase 1 – Document Ingestion Complete

Implemented:

- Document Upload API
- Document Type Classification
- Extraction Strategy Selection
- Native Extraction Engine
- Unified Document Model
- Paragraph-aware Chunking
- Ollama Embedding Generation
- In-memory Vector Store
- End-to-End Document Ingestion Pipeline

---

# Architecture

```
RAG App
│
├── src
│   └── RAGLearning.API
│       ├── Controllers
│       ├── Processing
│       ├── Extraction
│       ├── DocumentParsers
│       ├── Chunking
│       ├── Embedding
│       ├── VectorStore
│       ├── Pipelines
│       ├── Models
│       │     ├── Documents
│       │     ├── Chunking
│       │     └── Embedding
│       └── Configuration
│
├── docs
│
└── samples
```

---

# Document Ingestion Pipeline

```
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
Native Extraction Engine
      │
      ▼
Unified Document Model
      │
      ▼
Chunking Strategy
      │
      ▼
Text Chunker
      │
      ▼
Embedding Generation (Ollama)
      │
      ▼
In-memory Vector Store
```

---

# Current Features

- Upload text documents
- Document type classification
- Native extraction engine
- Unified document model
- Paragraph-aware chunking
- Real embedding generation using Ollama
- In-memory vector storage
- Strategy-based architecture
- Pipeline-based ingestion workflow
- Dependency Injection throughout the application

---

# Technology Stack

- ASP.NET Core 8
- C#
- .NET 8
- Ollama
- nomic-embed-text
- Azure OpenAI (planned)
- Dependency Injection

---

# Design Patterns

- Strategy Pattern
- Pipeline Pattern
- Interface-based Dependency Injection
- Repository-style Vector Store Abstraction

---

# Sample Response

```json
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
```

---

# Roadmap

## ✅ Completed

- Project setup
- Document upload API
- Document parsing architecture
- Extraction pipeline
- Paragraph-aware chunking
- Real embedding generation using Ollama
- In-memory vector store
- End-to-end ingestion pipeline

## 🚧 Next Phases

- Cosine Similarity Search
- Query Pipeline
- Top-K Retrieval
- Prompt Builder
- LLM Integration
- Complete RAG Chat Experience
- Azure AI Search Integration
- Azure Document Intelligence
- Cosmos DB Vector Search
- Production Observability
- Multi-Agent Architecture

---

# Local Setup

## Prerequisites

- .NET 8 SDK
- Ollama

Install the embedding model:

```bash
ollama pull nomic-embed-text
```

Verify installation:

```bash
ollama list
```

Start Ollama:

```bash
ollama serve
```

Run the application:

```bash
dotnet run
```

Open Swagger:

```
https://localhost:<port>/swagger
```

Upload a `.txt` document using the `DocumentController` endpoint.

---

# Learning Goal

The purpose of this repository is to build a production-style understanding of Retrieval-Augmented Generation by implementing every layer individually rather than relying on high-level frameworks. The project evolves incrementally, with each stage validated before moving to the next, making the architecture easier to understand, extend, and evolve.