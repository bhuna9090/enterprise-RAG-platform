# Enterprise RAG Learning

A production-inspired Retrieval-Augmented Generation (RAG) platform built using ASP.NET Core and modern AI architecture patterns.

This project is being built incrementally to understand how enterprise-grade AI systems are designed, implemented, and deployed.

---

## Current Status

### Phase 1 – Document Ingestion ✅

Implemented:

- Document upload API
- Document type classification
- Extraction strategy selection
- Native extraction engine
- Unified Document Model
- Chunking strategy
- Text chunker
- Ollama embedding generation
- In-memory vector store
- End-to-end ingestion pipeline

Current Flow:

```
Upload
   │
   ▼
Document Classification
   │
   ▼
Extraction Engine
   │
   ▼
Unified Document Model
   │
   ▼
Chunking
   │
   ▼
Embedding Generation
   │
   ▼
Vector Store
```

---

## Technology Stack

- ASP.NET Core 8
- C#
- Ollama
- Azure OpenAI (planned)
- Strategy Pattern
- Dependency Injection
- Enterprise Pipeline Architecture

---

## Project Structure

```
src/
 └── RAGLearning.API

docs/
samples/
```

---

## Upcoming Phases

- Vector Similarity Search
- Query Pipeline
- Prompt Builder
- LLM Response Generation
- Azure AI Search Integration
- Azure Document Intelligence
- Production Observability
- Multi-Agent Architecture

---

## Purpose

This repository documents my journey toward building enterprise-grade AI applications using modern software architecture and Azure AI technologies.
