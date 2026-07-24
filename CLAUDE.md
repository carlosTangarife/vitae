# Vitae — Project Guide

> An AI-powered platform that turns Carlos Tangarife's professional experience
> into a **living knowledge base**: a single source of truth that renders his
> profile, answers recruiter questions through an intelligent chat, and
> generates CVs tailored to each opportunity.

The full product vision is kept whole as the north star; delivery happens in
**iterative vertical slices**. See [`docs/vision.md`](docs/vision.md) for the
complete vision and [`docs/proposal-iteration-1.md`](docs/proposal-iteration-1.md)
for the current slice.

## Architecture

- **Clean Architecture + DDD + Vertical Slice + SOLID.**
- The domain is split into **three bounded contexts**:
  - **Career** — the core domain and single source of truth (profile,
    experience, projects, technologies, skills, ...).
  - **Resume & Matching** — supporting context (CV generation, job matching).
  - **AI / Conversation** — supporting infrastructure (chat, embeddings,
    knowledge graph).
- **Boundary rule:** the Career core must never depend on infrastructure
  entities (embeddings, vectors, conversations, knowledge-graph nodes). Those
  contexts consume Career, never the reverse. Contexts are separated in code;
  a shared database is fine — one source of truth. See
  [`docs/domain-model.md`](docs/domain-model.md) and
  [`docs/adr/0001-bounded-contexts-and-foundation-first.md`](docs/adr/0001-bounded-contexts-and-foundation-first.md).

## Tech stack

- **Frontend:** Angular 21 — Server-Side Rendering (SSR), Standalone Components,
  Signals, RxJS, Angular Material.
- **Backend:** ASP.NET Core 10 / .NET 10 (LTS) — Minimal APIs, OpenAPI.
- **Data:** PostgreSQL + pgvector (Amazon RDS).
- **Infrastructure:** AWS — App Runner, CloudFront, Route 53, Secrets Manager,
  IAM, CloudWatch. Docker. GitHub Actions.
- **Observability:** Serilog (OpenTelemetry added later).

## Iterations (vision whole, execution incremental)

1. **Iteration 1 (current) — Career context.** Domain model + PostgreSQL schema
   + ingestion of the organized career data + a re-architected Angular SSR
   profile page that renders it. **SEO is first-class. Zero AI.**
2. **Iteration 2 — Recruiter chat (RAG)** on the Career foundation.
3. **Later** — Resume & Matching, Knowledge Graph, guardrails, semantic cache,
   full observability, golden-case evaluation.

## SEO (first-class)

The profile must rank and be crawlable: SSR (crawlers receive full HTML) +
per-route meta tags (Angular `Meta`/`Title`) + JSON-LD structured data
(schema.org `Person` / `ProfilePage`) + `sitemap.xml` + `robots.txt` +
canonical URLs + semantic HTML.

## Conventions (non-negotiable)

Detailed, living engineering conventions: [`docs/conventions.md`](docs/conventions.md).

- **Language:** every artifact — code, comments, identifiers, docs, commit
  messages, UI copy, tests — is written in **English**. (Conversation with the
  author may be in Spanish; artifacts are always English.)
- **Commits:** Conventional Commits. **Never** add `Co-Authored-By` or any AI
  attribution.
- **TDD is mandatory:** write the failing test first, watch it fail, implement
  the minimum to pass, then refactor. No implementation code before a test.
- **Modern code only — use the vendor MCP servers so nothing is written blind:**
  - **Angular:** run the official Angular CLI MCP server (`npx @angular/cli mcp`)
    and wire it into the AI host — the CLI MCP reached **stable** status in
    Angular v21, so targeting v21 aligns with the stable MCP. It grounds
    generation in the current Angular
    best-practices guide (`@if`/`@for` control flow, `inject()`, standalone,
    signals) — never legacy patterns (`*ngIf`, `CommonModule`, constructor
    injection). Docs: https://angular.dev/ai/mcp
  - **.NET:** use the **Microsoft Learn MCP** server for authoritative, current
    .NET 10 / ASP.NET Core guidance before writing backend code.
- **Configuration:** values come from **environment variables** (prod: App
  Runner from AWS; dev: `dotnet user-secrets` or the git-ignored
  `appsettings.Development.json`). Consume via `IConfiguration` + the **Options
  pattern** / `GetConnectionString` — never `Environment.GetEnvironmentVariable`
  in application code. Base `appsettings.json` stays committed and free of
  environment-specific values.

## Deployment

Deployed to a **subdomain** of `carlostangarife.com` via Route 53 (e.g.
`vitae.carlostangarife.com`). The existing apex site (profile + CV downloads)
**must not be touched** — subdomain only.

## Repository layout

| Path        | Purpose                                                       |
| ----------- | ------------------------------------------------------------- |
| `frontend/` | Angular application.                                          |
| `backend/`  | ASP.NET Core solution.                                        |
| `docs/`     | Canonical documentation (vision, proposal, domain model, ADRs) — the source of truth. |
| `infra/`    | Infrastructure-as-code / deployment configuration.            |
