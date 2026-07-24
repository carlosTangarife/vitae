# Tasks: Career Context Foundation

## Review Workload Forecast

| Field | Value |
|---|---|
| Estimated changed lines | High |
| 400-line budget risk | High |
| Chained PRs recommended | Yes |
| Suggested split | PR1→PR2→PR3→PR4→PR5→PR6 |
| Delivery strategy | ask-on-risk |
| Chain strategy | stacked-to-main |

Decision needed before apply: No — resolved to stacked-to-main.
Chained PRs recommended: Yes
Chain strategy: stacked-to-main
400-line budget risk: High

### Suggested Work Units

| Unit | Goal | PR | Focused test | Harness | Rollback |
|---|---|---|---|---|---|
| 1 | Scaffold+Domain+Schema | PR1 | `dotnet test Domain.Tests` | Testcontainers PG | Revert `backend/**` |
| 2 | Ingestion | PR2 | `dotnet test --filter Ingestion` | Testcontainers PG+CLI | Revert ingestion cmd |
| 3 | Read API | PR3 | `dotnet test --filter Profile` | Kestrel+Testcontainers | Revert `Vitae.Api` |
| 4 | SSR Page | PR4 | `ng test profile` | `ng serve ssr` | Revert profile feature |
| 5 | SEO | PR5 | `playwright test seo` | Playwright+ssr | Revert SEO services |
| 6 | Infra | PR6 | N/A(no-unit-test) | `docker build` | Tear down stack |

## Phase 1: Scaffolding

- [x] 1.1 Scaffold `Vitae.sln` + 4 projects (Microsoft Learn MCP, .NET 10). — PR1 batch 1, done.
- [x] 1.2 Scaffold `backend/tests/` (xUnit+Testcontainers): Domain/Application/Architecture/Api.Integration. — PR1 batch 1, done (Testcontainers wiring itself is batch 2, per suggested-work-units table).
- [x] 1.3 RED→GREEN: NetArchTest — Domain excludes Embedding/Vector/Conversation/KnowledgeNode/pgvector. — PR1 batch 1, done. RED proven empirically for both checks (namespace-dependency + type-name) before landing the GREEN baseline; see `CareerDomainBoundaryTests.cs` remarks.
- [ ] 1.4 Scaffold Angular 21 SSR workspace (standalone/signals) + unit/Playwright-e2e (`npx @angular/cli mcp`). — Deferred to PR4 per batch scope.
- [ ] 1.5 Verify both test runners green — resolves null `test_command`. — .NET half done this batch (`dotnet build`/`dotnet test` green on `Vitae.sln`); Angular half pending 1.4/PR4.

## Phase 2: Domain + Schema

- [x] 2.1 RED: invariants — required-fields, temporal-rules, FK-refs, orphan/duplicate rejected, zero-optional, `EmbeddingStatus` boundary. — PR1 batch 2a, done. 7 test classes / 30 tests, one per spec Requirement; confirmed compile-fail (CS0246) before any production type existed.
- [x] 2.2 GREEN: implement domain model (`PersonalProfile`…`Document`); re-run NetArchTest. — PR1 batch 2a, done. All 15 entities + `DocumentEmbeddingStatus` enum + shared `Guard`/`DomainValidationException` in `Vitae.Career.Domain`; zero outward project/package references preserved. NetArchTest (`Vitae.Architecture.Tests`) re-run GREEN against the real domain types.
- [x] 2.3 RED (Testcontainers): round-trip; FK-integrity; duplicate-join; not-null/temporal; empty-schema; migration-replay. — PR1 batch 2b, done. 8 test classes / 16 tests, one per spec Requirement scenario, against a real `postgres:17-alpine` Testcontainers instance.
- [x] 2.4 GREEN: EF-Core `DbContext`+migrations — FK + unique/check constraints. — PR1 batch 2b, done. `CareerDbContext` + 16 `IEntityTypeConfiguration<>` classes in `Vitae.Career.Infrastructure/Persistence`; `InitialCreate` migration generated via `dotnet ef migrations add` (Npgsql.EntityFrameworkCore.PostgreSQL 10.0.3, Microsoft.EntityFrameworkCore.Design 10.0.10). Required a minimal, additive fix to `Vitae.Career.Domain` (private parameterless ctors on `Experience`/`Project`/`Responsibility`/`Achievement` — EF Core cannot bind a constructor parameter to a navigation property; confirmed empirically via `dotnet ef migrations add` RED before the fix).
- [x] 2.5 GREEN: empty-collection verified; schema-inspection (no pgvector/AI). — PR1 batch 2b, done. `EmptyStateQueryabilityTests` + `NoAiContextSchemaObjectsTests`, both green against the real migrated schema.

## Phase 3: Ingestion

- [x] 3.1 RED: full/absent-optional coverage; parent-before-child; idempotent-re-run; invalid/temporal reported-skipped; optional-field-tolerance; completeness. — PR2, done. 7 integration test classes (one per ingestion spec Requirement) + 6 synthetic JSON fixtures under `Vitae.Career.Infrastructure.Tests/Ingestion/`, reusing the PR1 Testcontainers `postgres:17-alpine` fixture. Compile-fail RED (CS0234/CS0246 on the absent `Vitae.Career.Infrastructure.Ingestion` API) verified before GREEN.
- [x] 3.2 GREEN: ingestion command — parent-before-child, upsert-by-natural-key, error collection. — PR2, done. `CareerIngestionService` (+ `CanonicalDataset` DTOs, System.Text.Json reader, `IngestionResult`/`IngestionError`) under `Vitae.Career.Infrastructure/Ingestion/`: DB-query upsert by natural key, parent-before-child order, validate-before-`Add` with error collection + skip/continue, never creates a `Document` (Career boundary). Additive, invariant-revalidating domain `UpdateDetails` methods added for in-place updates; NetArchTest still green. 64/64 solution tests green.
- [x] 3.3 GREEN: run against real data; verify counts + no out-of-scope entities. — PR2, done. Real dataset committed at `backend/data/career-data.json` (normalized from Carlos's LinkedIn export + portfolio `src/data/*.ts`); `RealDatasetIngestionTests` ingests it via Testcontainers with ZERO validation errors and asserts exact per-type counts + Career boundary (0 Documents). Runnable ingestion command added: `backend/src/Vitae.Ingestion` (.NET 10 Generic Host; connection string via `IConfiguration.GetConnectionString("Career")` + Options pattern per `docs/conventions.md` §6 — config convention debut).

## Phase 4: Read API

- [x] 4.1 RED: full/partial retrieval; OpenAPI; read-only; not-found; `Order` sort; Career-boundary. — PR3, done (commit 3761386). 7 integration test classes (one per profile-read-api Requirement) via Kestrel `WebApplicationFactory<Program>` + `postgres:17-alpine` Testcontainers; compile-fail RED (CS0246) on the absent `Vitae.Career.Application.ProfileResponse` DTO before any production code.
- [x] 4.2 GREEN: `GET /api/profile` use case+DTO; wire-OpenAPI; 404; apply-sort. — PR3, done (commit 3761386). Singleton endpoint → composite `ProfileResponse` (all collections always present; `DateOnly` as `yyyy-MM-dd`). `IProfileReader` port + `GetProfileQuery` use case (Application, previously empty); EF `ProfileReader` (`AsNoTracking`+`AsSplitQuery`+full Include graph + in-memory Technology/Skill name join) + `AddCareerInfrastructure` DI ext (Infrastructure). Connection string via `IOptions<CareerDatabaseOptions>` bound from the `ConnectionStrings` section, lazy (no `ValidateOnStart` — keeps `/health` DB-independent). Read-only (never migrates). Ordering: responsibilities by `Order` ASC; experiences + projects by `StartDate` DESC. 73/73 solution tests green.
- [x] 4.3 GREEN: generate Angular TS client from OpenAPI doc. — PR3, done (commit 692b588). Build-time OpenAPI emission (`Microsoft.Extensions.ApiDescription.Server`, PrivateAssets) → `frontend/api-client/openapi.json` (OpenAPI 3.1.1, `/api/profile` + `ProfileResponse`). Typed client generated with `ng-openapi-gen` 1.0.5 (Node, no Java): 13 DTO models + `providedIn:'root'` operations (`getProfile`, `getHealth`), standalone-friendly (no NgModule) + regeneration README. Committed as SOURCE per owner decision; the Angular workspace (task 1.4) lands in PR4, which compiles + wires + verifies the client. Pure-TS models type-check clean (`tsc --strict`).

## Phase 5: SSR + SEO

- [ ] 5.1 RED: full-section-rendering + empty-collection-state; API error/timeout resilience.
- [ ] 5.2 GREEN: profile-feature + empty-state components; resolver error/timeout fallback.
- [ ] 5.3 RED: Meta/Title, JSON-LD (Person/ProfilePage), canonical-once, sitemap/robots; crawler-parity, hydration, deep-link (Playwright).
- [ ] 5.4 GREEN: Meta/Title+JSON-LD+canonical services; sitemap/robots routes.
- [ ] 5.5 GREEN: fix-e2e gaps; semantic-HTML pass.

## Phase 6: Infra & Cleanup (subdomain-only)

- [ ] 6.1 Create Dockerfiles for `Vitae.Api` + Angular-SSR server.
- [ ] 6.2 **BLOCKED** pending Carlos: hosting (App Runner vs. ECS Fargate), subdomain (default `vitae.carlostangarife.com`), RDS — apex untouched.
- [ ] 6.3 Resolve `docs/domain-model.md` open questions (#1, #3, #5); re-validate .NET 10/Angular 21 vs. MCP.
