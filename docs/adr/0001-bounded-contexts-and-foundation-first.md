# 0001 — Bounded contexts and foundation-first sequencing

- **Status:** Accepted
- **Date:** 2026-07-22

## Context

Vitae's [vision](../vision.md) is broad: a living professional knowledge base
that renders a profile, answers recruiter questions through an AI chat, and
generates CVs tailored to each job. It is tempting to start with the most
visible, differentiating feature — the AI chat — as a "walking skeleton" that
proves the whole idea end to end.

But every one of those features is a projection of the same underlying data:
Carlos's structured career. If that data is not modeled well and treated as a
single source of truth, each feature ends up reshaping the data under itself,
and the "single source of truth" quietly fractures into several
feature-specific copies.

Two decisions need to be made up front, because they shape everything after:

1. **How is the domain divided?** A single undifferentiated model would let
   AI-infrastructure concerns (embeddings, vectors, graph nodes, conversations)
   leak into the core career model.
2. **What do we build first?** The chat, or the foundation the chat needs?

## Decision

### (a) Split the domain into three bounded contexts

- **Career** — the **core domain** and single source of truth for all
  professional data.
- **Resume & Matching** — a **supporting** context for tailored CV generation
  and job-fit scoring. Deferred.
- **AI / Conversation** — **supporting infrastructure** for the recruiter chat,
  embeddings, and retrieval. Deferred.

Bounded contexts here mean **separation of code and model**, not necessarily
separate databases. The Career data stays authoritative in one place; the other
contexts consume it. Dependencies point **inward toward Career** — the Career
core must not depend on `Embedding`, `Vector`, `KnowledgeNode`, or
`Conversation`. See [domain-model.md](../domain-model.md#boundary-rules).

### (b) Build the foundation first (Career before the chat)

Iteration 1 builds the **Career context only**: the domain model, its
PostgreSQL schema, ingestion of Carlos's organized career data, and an Angular
SSR profile page that renders it from the database. **Zero AI.** The recruiter
chat (AI / Conversation) is iteration 2, built on this foundation. Resume &
Matching follows.

### (c) Preserve the single source of truth via a shared DB with code-level context separation

The contexts share a database, but the code enforces the boundaries: separate
models and module/project references keep the Career core free of downstream
dependencies. This preserves one authoritative store while still preventing
infrastructure concerns from contaminating the core model.

## Consequences

**Positive**

- Every later iteration plugs into a stable, well-modeled foundation instead of
  reshaping the data under a half-built chat.
- The Career core stays clean and testable — no AI or persistence-vendor types
  in the domain.
- The single source of truth is real and enforced, not aspirational.
- Iteration 1 ships genuine, visible value (a live profile) with no AI risk,
  cost, or latency in the critical path.

**Negative / costs**

- The most differentiating feature (the chat) is deliberately **not** first, so
  the "wow" is delayed by one iteration.
- Sharing a database across contexts requires ongoing discipline: the code-level
  boundaries must be actively maintained (project references, reviews) or they
  will erode.
- Some forward-looking accommodations appear in iteration 1 before they are
  used — e.g. `Document.EmbeddingStatus` exists as a bridge field for the future
  AI context.

## Alternatives considered

- **Chat-first walking skeleton (rejected).** Build a thin end-to-end recruiter
  chat first to prove the concept, then backfill the data model. Rejected
  because the chat is only as good as the data it retrieves; starting there
  would force an under-modeled data layer, invite AI-infrastructure concerns
  into the core, and put the single source of truth at risk from day one.
  Foundation-first trades a delayed demo for a durable base — the better
  six-month trade.
- **One undifferentiated domain model (rejected).** Simpler up front, but it
  offers no barrier against embeddings, vectors, and conversation state leaking
  into the core career model, which is exactly the coupling the context split
  exists to prevent.
- **Fully separate databases per context (not chosen for now).** Stronger
  isolation, but it would fragment the single source of truth and add
  operational overhead disproportionate to a portfolio-scale project. Code-level
  separation over a shared database achieves the isolation that matters
  (the model boundaries) without that cost.
