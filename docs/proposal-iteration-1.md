# Proposal — Iteration 1: Career Context Foundation

**Status:** Proposed
**Scope:** The **Career** bounded context only. **Zero AI.**

> Iteration 1 builds the foundation the whole platform stands on: the career
> knowledge base and a profile page that renders it. Everything else in the
> [vision](./vision.md) — the recruiter chat, tailored CVs, matching — is
> explicitly out of scope here and arrives in later iterations.

## Intent / Why

The entire Vitae vision depends on one thing existing first: a structured,
authoritative **single source of truth** for Carlos's career. Without it there
is nothing for a chat to retrieve, nothing for a CV generator to tailor, and
nothing for a matcher to score. Iteration 1 creates that source of truth and
proves it end-to-end by rendering the public profile directly from it.

Building the Career context first (rather than starting with the flashy chat)
means every later iteration plugs into a stable, well-modeled foundation
instead of racing to reshape the data under a half-built chat. See
[adr/0001](./adr/0001-bounded-contexts-and-foundation-first.md) for the
sequencing decision.

## In Scope

- **Domain model** for the Career context — entities, relationships, and
  boundary rules (see [domain-model.md](./domain-model.md)).
- **PostgreSQL schema** implementing the Career model. No pgvector yet — vector
  storage belongs to the AI / Conversation context in a later iteration.
- **Ingestion** of Carlos's organized career data into the database. The source
  data is already written and organized; iteration 1 loads it into the schema.
- **Angular SSR profile page** — a re-architected profile that renders **all**
  the career data from the backend API, with the database as the single source
  of truth.
- **SEO (first-class)** — a professional profile only earns its keep if search
  engines can find and richly represent it, so SEO is an explicit iteration-1
  deliverable, not a follow-up:
  - **Server-Side Rendering** as the baseline — crawlers receive full HTML, not
    an empty shell hydrated by client JavaScript.
  - **Per-route meta tags** via Angular's `Meta`/`Title` services — title,
    description, Open Graph, and Twitter card tags set per route.
  - **JSON-LD structured data** using schema.org `Person` / `ProfilePage` (and
    `BreadcrumbList` where relevant) — the key to Google rich results for a
    professional profile.
  - **`sitemap.xml` and `robots.txt`** served by the app.
  - **Canonical URLs** on every route.
  - **Semantic HTML** throughout.

  Note: the per-section anchors this requires also enable future citation
  deep-links (iteration 2 chat).

## Out of Scope (deferred)

- **AI / Conversation context** — the recruiter chat, embeddings, vector
  retrieval, prompt templates, and the Knowledge Graph. None of it in
  iteration 1.
- **Resume & Matching context** — tailored CV generation, resume templates, job
  descriptions, and fit scoring.
- Any success-metric machinery from the vision (hallucination eval, latency
  budgets, golden sets) — those attach to the AI context.

## Approach

- **Clean Architecture + DDD + Vertical Slice + SOLID.** The Career context is
  modeled as the **core domain**. Domain and application logic have no
  dependency on infrastructure or on the (future) AI entities.
- **Layering.** Domain (entities, value objects, invariants) → Application
  (use cases / vertical slices) → Infrastructure (PostgreSQL persistence,
  ingestion) → API (Minimal APIs, OpenAPI) → Frontend (Angular SSR).
- **Boundary discipline.** The Career core must not reference `Embedding`,
  `Vector`, `KnowledgeNode`, or `Conversation`. Those contexts will consume
  Career, never the reverse. `Document.EmbeddingStatus` is the only forward
  hint toward the AI context, and it is a plain status field — not a dependency.
- **Read-first API.** Iteration 1 primarily needs read endpoints to serve the
  profile; ingestion can be a separate load path.

## Success Criteria

Iteration 1 is done when:

1. The profile site renders **all** career data — profile, experiences,
   companies, projects, responsibilities, achievements, technologies, skills,
   certifications, education, languages, articles, talks — from the database as
   the single source of truth.
2. The layering is clean: the Career domain has zero dependency on
   infrastructure or AI entities, verifiable by inspection of project
   references.
3. The application is **deployable** — it builds, runs, and serves the profile
   from a real PostgreSQL database, ready to ship to a subdomain.
4. Profile pages are server-rendered with valid per-route meta tags and
   `Person`/`ProfilePage` JSON-LD; `sitemap.xml` and `robots.txt` are served.

## Risks & Assumptions

**Risks**

- **The apex site must not be touched.** The existing `carlostangarife.com`
  apex site is live and out of bounds. Vitae ships on a **subdomain only**. Any
  DNS or hosting change that could affect the apex is a hard stop.

**Assumptions**

- **Data is ingest-ready.** Carlos's career data is already written and
  organized; iteration 1 assumes it can be loaded without a separate authoring
  effort. If the data needs restructuring to fit the model, that surfaces
  during ingestion and is handled within this iteration.

## Open Questions for `/plan`

These are deliberately deferred to the planning phase:

1. **Monorepo internal layout** — how to structure `backend/` and `frontend/`
   projects within the monorepo (solution/project boundaries, shared contracts).
2. **Hosting — App Runner vs ECS Fargate** — which AWS compute target for the
   API + SSR frontend.
3. **`Architecture` and `BusinessDomain` — free-text vs lookup entities** —
   whether these are free-text fields on the owning entities or first-class
   lookup entities with their own tables. See the note in
   [domain-model.md](./domain-model.md).
4. **Final subdomain choice** — the exact subdomain of `carlostangarife.com`
   Vitae will ship on.
