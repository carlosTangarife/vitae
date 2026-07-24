# Proposal: Career Context Foundation

## Intent

Iteration 1 builds the platform's foundation: an authoritative single source of
truth for Carlos's career, proven by rendering the public profile from it.
Career-first (not chat-first) lets later iterations build on a stable base.
**Zero AI.** See `docs/adr/0001`.

## Scope

### In Scope
- **Career domain model** — entities, relationships, invariants, boundary rules.
- **PostgreSQL schema** — Career model, **no pgvector** (AI context, later).
- **Ingestion** of Carlos's already-organized career data.
- **Profile read API** — .NET 10 Minimal APIs / OpenAPI.
- **Angular 21 SSR profile page** rendering **all** career data from the API.
- **SEO (first-class)** — SSR baseline, per-route `Meta`/`Title`, schema.org `Person`/`ProfilePage` JSON-LD, `sitemap.xml`, `robots.txt`, canonical URLs, semantic HTML.

### Out of Scope
- AI / Conversation context (chat, embeddings, vectors, knowledge graph).
- Resume & Matching context (CV generation, job matching, fit scoring).
- Vision success-metric machinery (hallucination eval, latency budgets, golden sets).

## Capabilities

### New Capabilities
- `career-domain-model`: Career entities, value objects, relationships, invariants, boundary rules.
- `career-persistence-schema`: PostgreSQL schema for the Career model (no pgvector).
- `career-data-ingestion`: Load organized career data into the schema.
- `profile-read-api`: .NET 10 Minimal-API read endpoints exposing all career data.
- `profile-ssr-page`: Angular 21 SSR page rendering all career data from the API.
- `profile-seo`: SSR SEO — meta/title, schema.org JSON-LD, sitemap, robots, canonicals, semantic HTML.

### Modified Capabilities
- None. (`openspec/specs/` is empty — no prior specs.)

## Approach

Clean Architecture + DDD + Vertical Slice + SOLID; layered Domain →
Application → Infrastructure (PostgreSQL, ingestion) → Minimal-API → Angular
SSR. **Boundary discipline:** the Career core must not reference `Embedding`,
`Vector`, `KnowledgeNode`, or `Conversation`; `Document.EmbeddingStatus` is a
plain status field, not a dependency. Read-first API; ingestion is a separate
load path.

## Affected Areas

| Area | Impact | Description |
|------|--------|-------------|
| `backend/` | New | Domain, schema, ingestion, read API. |
| `frontend/` | New | SSR profile page + SEO. |
| `infra/` | New | Subdomain-only deploy (apex untouched). |

## Risks

| Risk | Likelihood | Mitigation |
|------|------------|------------|
| Apex `carlostangarife.com` site affected | Low | Subdomain only; any change touching the apex is a hard stop. |
| Career data needs restructuring to fit the model | Med | Surface during ingestion; handle within this iteration. |

## Rollback Plan

Work lands on a subdomain with independent hosting/DNS; the apex is never
modified. Rollback = tear down the subdomain deploy and drop its isolated
database — no shared state with the apex, so rollback cannot affect it.

## Dependencies

Open decisions deferred to design / `/plan` (do **not** pre-answer):
1. Monorepo internal layout (`backend/` / `frontend/` boundaries, shared contracts).
2. Hosting — App Runner vs ECS Fargate.
3. `Architecture` / `BusinessDomain` — free-text fields vs lookup entities.
4. Final subdomain of `carlostangarife.com`.

## Success Criteria

- [ ] Profile renders **all** career data (every Career entity, profile through talks) from the DB.
- [ ] Career domain has zero dependency on infrastructure or AI entities (verifiable by project references).
- [ ] App is deployable — builds, runs, serves the profile from a real PostgreSQL DB.
- [ ] Pages are server-rendered with valid meta tags and `Person`/`ProfilePage` JSON-LD; `sitemap.xml` and `robots.txt` served.
