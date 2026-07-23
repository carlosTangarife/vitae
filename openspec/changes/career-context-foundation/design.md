# Design: Career Context Foundation

## Technical Approach

Greenfield build. A `.NET 10` Clean Architecture solution (Domain → Application →
Infrastructure → API) persists the Career model in PostgreSQL via EF Core (no
pgvector) and exposes it read-only over Minimal APIs + OpenAPI. A separate
ingestion command loads Carlos's organized data. An Angular 21 SSR workspace
renders the full profile server-side with first-class SEO, generating its typed
API client from the OpenAPI document. The boundary rule is enforced
*structurally* — by project references plus an architecture test — not by
convention. This realizes the proposal's layering and satisfies all six specs.

*Framework-version specifics (.NET 10 / ASP.NET Core 10 Minimal APIs, Angular 21
SSR, EF Core provider) MUST be re-validated against the Microsoft Learn / Angular
MCP servers at scaffold/apply time — they were unavailable at design time.*

## Architecture Decisions

| # | Decision | Choice | Alternatives rejected | Rationale |
|---|----------|--------|-----------------------|-----------|
| 1 | Monorepo layout | **LOCKED.** `backend/` = one `Vitae.sln` with 4 projects: `Vitae.Career.Domain` (zero deps), `Vitae.Career.Application` (use cases, ports, DTOs), `Vitae.Career.Infrastructure` (EF Core, migrations, ingestion), `Vitae.Api` (Minimal-API host + composition root). `frontend/` = one Angular workspace. Contract single-sourced via OpenAPI → generated TS client. | Single .NET project (can't enforce boundary via refs); Nx unifying both stacks (overkill, dual ecosystems); hand-written TS models (drift). | Project references are the enforcement mechanism for the boundary rule; Domain declares no outward reference. OpenAPI-generated client keeps the cross-language contract from drifting. |
| 2 | Hosting | **RECOMMENDED — pending Carlos.** AWS App Runner: two services (API + SSR) from container images, fronted by CloudFront, backed by RDS PostgreSQL. | ECS Fargate (more control, more ops); single combined container (couples scaling). | App Runner gives managed TLS/scaling/deploy with the least ops for portfolio scale; Fargate's control isn't needed yet. Subdomain isolation holds either way. Owner call → also an Open Question. |
| 3 | `Architecture` / `BusinessDomain` | **LOCKED.** Free-text fields on their owning entities (`Project.Architecture`, `Experience.BusinessDomain`/`ArchitectureOverview`), as they exist today. | Lookup entities with own tables. | `domain-model.md` marks these open; no iteration-1 requirement queries/facets by them. YAGNI — promoting to lookups belongs to Resume & Matching. Reversible via a later migration. |
| 4 | Subdomain | **RECOMMENDED default — pending Carlos.** `vitae.carlostangarife.com` (the docs' example). | Any other subdomain. | Pure owner preference; do not lock. Apex untouched regardless → also an Open Question. |
| 5 | Boundary enforcement | **LOCKED.** No AI/Resume projects exist in the solution this iteration; `Document.EmbeddingStatus` is a plain enum/status field. A `NetArchTest` asserts `Vitae.Career.Domain` references no `Embedding`/`Vector`/`KnowledgeNode`/`Conversation`/Resume namespace and no pgvector. | Convention/review only. | Config `rules.design.boundary_rule` + spec require compile-verifiable isolation; the architecture test makes a violation a failing build. |

## Data Flow

    Organized source data ──▶ Ingestion (Infrastructure) ──▶ EF Core ──▶ PostgreSQL
                                                                              │
    Crawler / browser ──▶ Angular SSR (server) ──▶ HTTP ──▶ Vitae.Api ──▶ EF Core ─┘
                               │  renders full HTML + Meta/Title + JSON-LD + canonical
                               └──▶ initial HTML (SEO-complete) ──▶ hydrate on client

**SEO delivery:** SSR baseline emits full HTML; an Angular resolver fetches the
profile, then `Meta`/`Title` set per-route tags (OG/Twitter), a JSON-LD service
injects schema.org `Person` + `ProfilePage` into `<head>`, and one canonical
`<link>` is set per route. `sitemap.xml` and `robots.txt` are served by
dedicated server routes. Semantic landmarks (`header/nav/main/section/article`,
single `h1`) structure the markup. Crawler parity holds because all of this is
server-rendered, not client-injected.

## File Changes

| File | Action | Description |
|------|--------|-------------|
| `backend/Vitae.sln` | Create | Solution wiring the 4 projects + tests. |
| `backend/src/Vitae.Career.Domain/**` | Create | Entities, value objects, invariants (temporal, required-field, join uniqueness). |
| `backend/src/Vitae.Career.Application/**` | Create | Query use cases, repository ports, response DTOs. |
| `backend/src/Vitae.Career.Infrastructure/**` | Create | `DbContext`, EF configs, `Migrations/`, ingestion command. |
| `backend/src/Vitae.Api/Program.cs` + endpoints | Create | Minimal-API read routes, OpenAPI, not-found handling. |
| `backend/tests/**` | Create | Domain/Application unit, Architecture (boundary), API+ingestion integration (Testcontainers). |
| `frontend/` (Angular workspace) | Create | SSR profile feature, empty-state components, JSON-LD + Meta services, sitemap/robots routes, generated API client. |
| `frontend/**/*.spec.ts`, `e2e/**` | Create | Component/SEO unit + Playwright crawler-parity/hydration E2E. |
| `infra/**` | Create | Dockerfiles, App Runner service defs, Route 53 subdomain-only record, RDS. |

## Interfaces / Contracts

Read-only. `GET /api/profile` returns the full aggregate — profile + nested
experiences→companies/projects→responsibilities(ordered by `Order`)/achievements/
technologies/skills, plus certifications, education, languages, articles, talks.
Absent collections serialize as `[]`, never omitted; unknown id → `404`. The
OpenAPI document is the authoritative contract; the Angular client is generated
from it.

## Testing Strategy

| Layer | What to Test | Approach |
|-------|-------------|----------|
| Unit (Domain) | Temporal invariants, required fields, orphan rejection, duplicate-join rejection | xUnit, in-memory |
| Unit (Application) | DTO mapping, `Order` sorting, empty collections | xUnit + mocked ports |
| Architecture | Domain has no AI/Resume/pgvector reference | NetArchTest (fails build) |
| Integration (Infra/API) | FK integrity, unique/not-null constraints, round-trip, empty-state query, migrations apply, read-only, `404`, OpenAPI lists endpoints | xUnit + Testcontainers PostgreSQL |
| Integration (Ingestion) | Full run, idempotent re-run, invalid record reported+skipped, parent-before-child, optional-field tolerance, completeness counts | xUnit + Testcontainers |
| Unit (Frontend) | Section rendering, empty states, JSON-LD builder, per-route Meta/Title | Angular TestBed |
| E2E | No-JS crawler parity (meta+JSON-LD+canonical), hydration no-mismatch, sitemap/robots served, deep-link routes | Playwright |

## Threat Matrix

N/A — no routing, shell, subprocess, VCS/PR automation, executable-file
classification, or process-integration boundary. Ingestion is an in-process EF
Core data load, not shell/subprocess integration; the API is read-only HTTP.

## Migration / Rollout

Schema evolves via version-controlled EF Core migrations (satisfies
version-controlled evolution + rebuild-from-history). Deploy is **subdomain-only**
with isolated App Runner services, RDS, and a single Route 53 record — the apex
`carlostangarife.com` is never modified. Rollback = tear down the subdomain stack
and drop its isolated database; no shared state with the apex.

## Open Questions

- [ ] **Hosting (owner sign-off):** App Runner *recommended* — confirm vs ECS Fargate.
- [ ] **Subdomain (owner sign-off):** `vitae.carlostangarife.com` *recommended default* — confirm exact name.
- [ ] Re-validate .NET 10 / Angular 21 version specifics against the vendor MCP servers at scaffold/apply time.
