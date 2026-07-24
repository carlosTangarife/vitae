# Vitae — Engineering Conventions

This is the durable, in-repo **source of truth** for how we build Vitae. It
lives with the code so it travels with every clone — anyone who checks out the
repository gets the conventions, with or without the author's personal memory
tooling. It is a **living document**: it grows as new conventions are
established. Engram (persistent memory) only **mirrors** this for recall; when
the two ever disagree, this document wins.

---

## 1. Language & artifacts

- Every **artifact** — code, comments, identifiers, docs, commit messages,
  UI copy, tests, fixtures — is written in **English**.
- Conversation with the author may be in Spanish; the artifacts are always
  English regardless of the conversation language.

## 2. Commits

- **Conventional Commits** (`feat:`, `fix:`, `docs:`, `chore:`, `refactor:`,
  `test:`, ...).
- **Never** add `Co-Authored-By` or any AI attribution to a commit.

## 3. TDD (mandatory)

No implementation code before a failing test exists. The cycle is
non-negotiable:

| Step | Action |
|---|---|
| **RED** | Write the failing test first, then watch it fail (confirms the test is real). |
| **GREEN** | Write the minimum implementation to make it pass. |
| **REFACTOR** | Clean up while the tests stay green. |

## 4. Modern code only

Write nothing blind — ground every generation in the current vendor guidance
via the official MCP servers.

- **Angular 21** — standalone components, **signals**, `@if` / `@for` control
  flow, and `inject()`. **Never** the legacy patterns: no `*ngIf` / `*ngFor`,
  no `CommonModule`, no constructor injection. Ground generation with the
  official **Angular CLI MCP** (`npx @angular/cli mcp`), which reached stable
  status in v21. Docs: https://angular.dev/ai/mcp
- **.NET 10 / ASP.NET Core** — current .NET 10 idioms. Ground generation with
  the **Microsoft Learn MCP** for authoritative, up-to-date .NET, ASP.NET Core,
  EF Core, and AWS guidance before writing backend code.

## 5. Architecture

- **Clean Architecture + DDD + Vertical Slice + SOLID.**
- Three **bounded contexts**: **Career** (core domain, the single source of
  truth), **Resume & Matching** (supporting), and **AI / Conversation**
  (supporting infrastructure). Dependencies point **inward toward Career**.
- **Boundary rule (build-enforced).** The Career domain must never depend on
  infrastructure concepts. This is not a review convention only — it is a
  **NetArchTest** in the test suite: the Career **Domain** assembly must not
  reference `Embedding`, `Vector`, `KnowledgeNode`, `Conversation`, or `Resume`
  types, nor pgvector. A violation fails the build.
- **EF Core lives only in Infrastructure** — never in Domain or Application.
- See [`domain-model.md`](./domain-model.md) and
  [`adr/0001-bounded-contexts-and-foundation-first.md`](./adr/0001-bounded-contexts-and-foundation-first.md).

## 6. Configuration & environment variables

Configuration **values** are delivered by **environment variables** — never
committed, never hard-coded. This is the standing rule; see
[`adr/0002-configuration-and-environment-variables.md`](./adr/0002-configuration-and-environment-variables.md).

**Where values come from:**

| Environment | Source of values |
|---|---|
| **Production** | AWS **App Runner** injects environment variables (sourced from AWS). |
| **Local development** | `dotnet user-secrets`, or the git-ignored `appsettings.Development.json`. |

- `appsettings.json` (base) **is committed** and MUST stay free of
  environment-specific or sensitive values.
- `appsettings.Development.json` is **git-ignored** (local only). A fresh clone
  or CI therefore has no local overrides — it **must** supply values via
  environment variables / user-secrets.

**How to consume configuration — the idiomatic .NET way:**

- Environment variables flow into `IConfiguration` automatically. The
  configuration hierarchy uses `__` (double underscore) in an environment
  variable name, converted to `:` when read (e.g. `ConnectionStrings__Career`
  → `ConnectionStrings:Career`).
- Read strongly-typed values via the **Options pattern**:
  `builder.Services.Configure<T>(builder.Configuration.GetSection("..."))`, then
  inject `IOptions<T>` / `IOptionsSnapshot<T>` where you need them.
- Read connection strings via
  `builder.Configuration.GetConnectionString("...")`.
- **Do NOT** call `Environment.GetEnvironmentVariable(...)` in application code.
  Reserve it only for pre-configuration bootstrap (before `IConfiguration`
  exists).

**Connection string example.** The environment variable
`ConnectionStrings__Career` is read with zero glue code by:

```csharp
var careerConnection = builder.Configuration.GetConnectionString("Career");
```

App-specific settings MAY additionally be namespaced under a `VITAE_`
environment-variable prefix provider if readable, prefixed names are preferred.

> The Options wiring is **implemented in a later iteration (PR2+)**. This
> section is the standing rule that implementation must follow.

## 7. Testing

- **xUnit** is the test framework.
- **Testcontainers** (a real PostgreSQL container) for integration tests — no
  in-memory substitutes for the database.
- **NetArchTest** enforces the Career architecture boundary (see §5).
- Assertions must verify **real behavior** — assert specific, observable
  outcomes, never that "something happened".

## 8. Backend (.NET)

- **Clean Architecture layering:** Domain → Application → Infrastructure → Api.
- **Domain is pure** — zero outward dependencies (no EF Core, no vendor SDKs,
  no infrastructure types).
- **Nullable reference types enabled.**
- **File-scoped namespaces.**
- The API contract is **single-sourced via OpenAPI** and used to generate the
  TypeScript client for the frontend.

## 9. API — *(to be filled in PR3)*

- Read-first **Minimal APIs**.
- **OpenAPI** as the contract source.
- Request/response **DTOs** (no domain entities on the wire).

## 10. Frontend (Angular) — *(to be filled in PR4)*

- **Standalone components** and **signals**.
- **Container / presentational** separation and **atomic design**.
- **SSR** with **first-class SEO** (per-route meta tags, JSON-LD, canonical
  URLs, semantic HTML).

---

*This document is living. When a PR establishes a new convention, that PR must
update this file in the same change.*
