# Vitae — Backend

ASP.NET Core 10 solution exposing the Vitae API.

**Placeholder.** No application code yet — this directory is scaffolded in
iteration 1.

## Planned (iteration 1)

- ASP.NET Core 10 with Minimal APIs and OpenAPI.
- Clean Architecture + DDD + Vertical Slice layering.
- The **Career** bounded context only: domain model, PostgreSQL persistence,
  ingestion of Carlos's organized career data, and read endpoints that serve
  the profile page.
- Serilog for structured logging. **Zero AI in iteration 1.**

## Boundary rule

The Career core must not depend on AI-infrastructure entities
(`Embedding` / `Vector` / `KnowledgeNode` / `Conversation`). See
[../docs/domain-model.md](../docs/domain-model.md).

## Later

AI / Conversation context (recruiter chat, embeddings, pgvector retrieval —
iteration 2) and the Resume & Matching context are added as separate contexts
consuming Career.
