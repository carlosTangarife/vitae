# Vitae

**Vitae** is an AI-powered professional platform that turns Carlos Tangarife's
career into a **living knowledge base** — a single source of truth that renders
his professional profile, answers recruiter questions through an intelligent
chat, and auto-generates CVs tailored to each job description. The vision is
whole; execution is incremental, delivered as vertical slices that each ship
end-to-end value.

## Bounded Contexts

The domain is split into three bounded contexts. Bounded contexts mean
**code and model separation**, not necessarily separate databases — the single
source of truth is preserved.

| Context | Role | Status |
|---|---|---|
| **Career** | Core domain — the single source of truth for all professional data. | Iteration 1 (in progress) |
| **Resume & Matching** | Supporting — tailored CV generation and job-fit scoring. | Deferred |
| **AI / Conversation** | Supporting infrastructure — recruiter chat, embeddings, retrieval. | Deferred |

The Career core has **no dependency** on AI infrastructure entities
(`Embedding` / `Vector` / `KnowledgeNode` / `Conversation`). Those contexts
consume Career; Career never consumes them.

## Tech Stack (north-star)

Iteration 1 uses the non-AI subset of this stack.

- **Frontend:** Angular 21 · TypeScript · Angular Material · RxJS · Signals ·
  Standalone components · SSR · SEO (JSON-LD · per-route meta · sitemap)
- **Backend:** ASP.NET Core 10 · C# · Minimal APIs · OpenAPI
  — .NET 10 is the current LTS (Nov 2025); .NET 9 is STS with support ending
  ~May 2026, so a new project targets the LTS.
- **Architecture:** Clean Architecture · DDD · Vertical Slice · SOLID
- **Data:** PostgreSQL · pgvector (RDS) — *pgvector arrives with the AI context*
- **Cloud:** AWS App Runner · CloudFront · Route 53 · Secrets Manager · IAM ·
  CloudWatch
- **Delivery:** Docker · GitHub Actions · Serilog
- **AI (iteration 2+):** Microsoft Agent Framework · OpenAI · pgvector retrieval

## Current Status

**Iteration 1 in progress — Career context foundation: domain model + DB +
profile rendering, no AI yet.**

Iteration 1 delivers the Career bounded context only: the domain model, its
PostgreSQL schema, ingestion of Carlos's organized career data, and a
re-architected Angular SSR profile page that renders it from the database as
the single source of truth. There is **zero AI** in this iteration.

## Repository Layout

| Path | Purpose |
|---|---|
| `frontend/` | Angular 21 SSR application (iteration 1). |
| `backend/` | ASP.NET Core 10 solution (iteration 1). |
| `infra/` | Infrastructure as code and deployment (later iterations). |
| `docs/` | Vision, iteration proposals, domain model, and ADRs. |

## Documentation

Start with the [docs](./docs/) directory:

- [Vision / north-star PRD](./docs/vision.md)
- [Iteration 1 proposal — Career context](./docs/proposal-iteration-1.md)
- [Domain model](./docs/domain-model.md)
- [Architecture Decision Records](./docs/adr/)
