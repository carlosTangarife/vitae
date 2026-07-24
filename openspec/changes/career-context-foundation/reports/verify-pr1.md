# SDD Verify Report — career-context-foundation — PR1

> Scope of this report: **PR1 only** — Phase 1 tasks 1.1–1.3 (scaffold + test
> infra + boundary NetArchTest) and Phase 2 tasks 2.1–2.5 (domain model +
> persistence schema). Verified against the two capability specs those tasks
> implement: `career-domain-model` and `career-persistence-schema`. The other
> four specs (`career-data-ingestion`, `profile-read-api`, `profile-ssr-page`,
> `profile-seo`) are **deliberately not implemented yet** — later PRs (PR2–PR5)
> per the stacked-to-main chain strategy in `tasks.md`. They are reported as
> DEFERRED, not as gaps or failures.

```yaml
schema: gentle-ai.verify-result/v1
evidence_revision: sha256:9a017c65b952df1e13836422a57e0427d0e28472b490706f397ae294cde233ce
verdict: pass
blockers: 0
critical_findings: 0
requirements: 14/14
scenarios: 24/24
test_command: dotnet test Vitae.sln --nologo
test_exit_code: 0
test_output_hash: sha256:49010ad66c2612cb6f9cfc4f706a4985b85c1d24cb404a1394ff066a8f548e4f
build_command: dotnet build Vitae.sln --nologo
build_exit_code: 0
build_output_hash: sha256:013f100afc0f376ceec39e6c65265cf6a44fcc22d576e108532d6fa4cf693afe
```

## Verification Report

**Change**: career-context-foundation (PR1 slice)
**Version**: N/A (pre-1.0, no OpenAPI/schema version tag yet)
**Mode**: Strict TDD

### Completeness

PR1 scope only (tasks 1.1–1.3, 2.1–2.5):

| Metric | Value |
|--------|-------|
| Tasks total (PR1 scope) | 8 |
| Tasks complete | 8 (1.1, 1.2, 1.3, 1.5-.NET-half, 2.1, 2.2, 2.3, 2.4, 2.5 — see note) |
| Tasks incomplete | 0 |

Note: task 1.5 is split — its .NET half ("dotnet build/dotnet test green on
Vitae.sln") is done and re-confirmed by this verification; its Angular half is
explicitly deferred to PR4 (task 1.4), consistent with `tasks.md`. Tasks 1.4,
3.x, 4.x, 5.x, 6.x are out of PR1 scope by design (stacked-to-main chain) and
are not counted as incomplete here.

### Build & Tests Execution

**Build**: ✅ Passed (`dotnet build Vitae.sln --nologo`, exit 0)

**Tests**: ✅ 54 passed / ❌ 0 failed / ⚠️ 0 skipped

```text
$ dotnet test Vitae.sln --nologo --logger "console;verbosity=normal"

[testcontainers.org] Connected to Docker (Docker Desktop, Server 29.6.1)
[testcontainers.org] Docker container <ryuk-reaper> created/ready
[testcontainers.org] Docker container <postgres> created (postgres:17-alpine)
[testcontainers.org] Execute "pg_isready --host localhost --dbname vitae_career_test --username vitae" ... ready

Vitae.Career.Domain.Tests        : Total 32, Passed 32, Failed 0
Vitae.Architecture.Tests         : Total 2,  Passed 2,  Failed 0
Vitae.Career.Application.Tests   : Total 2,  Passed 2,  Failed 0
Vitae.Api.Integration.Tests      : Total 2,  Passed 2,  Failed 0
Vitae.Career.Infrastructure.Tests: Total 16, Passed 16, Failed 0
  (real postgres:17-alpine Testcontainers instance — pg_isready readiness
   check executed, migrations applied via context.Database.MigrateAsync(),
   container deleted after run — not skipped, not mocked)

Grand total: 54 passed, 0 failed, 0 skipped. Exit code: 0.
```

Full raw output hashed at `test_output_hash` above (saved to scratchpad
`test-output.txt` during this verification run; two independent runs during
this session both produced 54/54 green, confirming determinism).

**Coverage**: Not available — no coverage tool (coverlet/reportgenerator) is
wired into `Vitae.sln` yet. Reported per Strict TDD rules as "skipped — no
tool detected", not a failure.

### Spec Compliance Matrix — `career-domain-model`

| Requirement | Scenario | Test | Result |
|---|---|---|---|
| Personal Profile Root Identity | Valid profile with all fields | `PersonalProfileTests.cs > Create_WithAllRequiredAndOptionalFields_IsAccepted` | ✅ COMPLIANT |
| Personal Profile Root Identity | Missing required field | `PersonalProfileTests.cs > Create_MissingEmail_IsRejected` (+ `Create_MissingHeadline_IsRejected` bonus) | ✅ COMPLIANT |
| Employment History Modeling | Experience references existing company | `ExperienceTests.cs > Create_ReferencingExistingCompany_IsAccepted` | ✅ COMPLIANT |
| Employment History Modeling | Experience references nonexistent company | `ExperienceTests.cs > Create_ReferencingNoCompany_IsRejected` | ✅ COMPLIANT |
| Experience Temporal Invariants | Current role has no end date | `ExperienceTemporalInvariantTests.cs > Create_CurrentWithoutEndDate_IsAccepted` (+ `Create_CurrentWithEndDate_IsRejected` for the inverse) | ✅ COMPLIANT |
| Experience Temporal Invariants | End date precedes start date | `ExperienceTemporalInvariantTests.cs > Create_EndDateBeforeStartDate_IsRejected` | ✅ COMPLIANT |
| Project Composition Chain | Project with responsibilities and achievements | `ProjectCompositionTests.cs > AddResponsibilityAndAchievement_ReferenceExactProject` | ✅ COMPLIANT |
| Project Composition Chain | Orphan responsibility rejected | `ProjectCompositionTests.cs > Create_ResponsibilityWithoutProject_IsRejected` (+ `Create_AchievementWithoutProject_IsRejected`, `Create_ProjectWithoutExperience_IsRejected` bonus) | ✅ COMPLIANT |
| Technology and Skill Associations With Metadata | Distinct technology per project accepted | `TechnologySkillAssociationTests.cs > AddTechnology_DistinctTechnology_IsAccepted` | ✅ COMPLIANT |
| Technology and Skill Associations With Metadata | Duplicate technology link rejected | `TechnologySkillAssociationTests.cs > AddTechnology_DuplicatePair_IsRejected` (+ Skill-side equivalent `AddSkill_DuplicatePair_IsRejected` covering the same requirement's other join) | ✅ COMPLIANT |
| Supporting Profile Records Are Independently Optional | Profile with zero talks | `SupportingProfileRecordsTests.cs > Profile_WithZeroTalks_IsStillValid` | ✅ COMPLIANT |
| Supporting Profile Records Are Independently Optional | Profile with multiple certifications | `SupportingProfileRecordsTests.cs > Profile_WithMultipleCertifications_RetainsAllRecords` | ✅ COMPLIANT |
| Boundary Enforcement Against AI/Resume & Matching | Document created without AI-context reference | `DocumentBoundaryTests.cs > Create_WithEmbeddingStatus_DoesNotRequireAnAiContextType` | ✅ COMPLIANT |
| Boundary Enforcement Against AI/Resume & Matching | Boundary violation detected | `CareerDomainBoundaryTests.cs > Pgvector_And_Npgsql_Namespace_Check` + `Forbidden_Concept_Type_Names_Check` | ✅ COMPLIANT |

**Compliance summary**: 14/14 scenarios compliant, 7/7 requirements compliant.

### Spec Compliance Matrix — `career-persistence-schema`

| Requirement | Scenario | Test | Result |
|---|---|---|---|
| Full Entity Durability | Round-trip of a full entity graph | `FullEntityGraphRoundTripTests.cs > FullGraph_PersistedThenReloaded_ReturnsEveryFieldAndRelationshipUnchanged` | ✅ COMPLIANT |
| Full Entity Durability | Round-trip of entity with only required fields | `RequiredFieldsOnlyRoundTripTests.cs > ProfileWithOnlyRequiredFields_..._OptionalFieldsAreNullNotErrors` + `ExperienceWithOnlyRequiredFields_...` | ✅ COMPLIANT |
| Referential Integrity | Insert referencing missing parent rejected | `ReferentialIntegrityTests.cs > InsertExperience_ReferencingMissingCompany_IsRejected` (asserts real `PostgresException` SqlState 23503) | ✅ COMPLIANT |
| Referential Integrity | Delete of referenced parent constrained | `ReferentialIntegrityTests.cs > DeleteCompany_StillReferencedByExperience_IsRejectedNotSilentlyOrphaned` (asserts SqlState 23503, then re-queries to prove parent+child both survive) | ✅ COMPLIANT |
| Uniqueness and Identity Constraints | Duplicate join row rejected at DB level | `UniquenessConstraintTests.cs > DuplicateProjectTechnologyPair_..._IsRejectedByUniqueConstraint` + `DuplicateExperienceSkillPair_...` (both assert SqlState 23505, bypassing the domain guard via raw SQL to prove the DB constraint independently) | ✅ COMPLIANT |
| Required-Field and Temporal Constraints | Missing required field rejected | `RequiredFieldAndTemporalConstraintTests.cs > InsertPersonalProfile_MissingRequiredEmail_IsRejectedByNotNullConstraint` (SqlState 23502) | ✅ COMPLIANT |
| Required-Field and Temporal Constraints | Current experience with end date rejected | `RequiredFieldAndTemporalConstraintTests.cs > InsertExperience_CurrentTrueWithNonNullEndDate_IsRejectedByCheckConstraint` (SqlState 23514, `CK_Experiences_TemporalInvariant`) | ✅ COMPLIANT |
| No AI-Context Schema Objects | Schema inspection finds no vector objects | `NoAiContextSchemaObjectsTests.cs > Schema_HasNoPgvectorExtensionInstalled` + `Schema_HasNoVectorTypedColumn` + `Schema_HasNoAiOrResumeContextTables` (queries `pg_extension`/`information_schema` on the real migrated schema, not just the C# model) | ✅ COMPLIANT |
| Empty-State Queryability | Query against empty database | `EmptyStateQueryabilityTests.cs > EveryDbSet_OnEmptyDatabase_ReturnsEmptyCollectionNotError` + `FullProfileGraphQuery_OnEmptyDatabase_ReturnsEmptyCollectionNotError` | ✅ COMPLIANT |
| Version-Controlled Schema Evolution | Schema rebuilt from history | `MigrationHistoryTests.cs > AppliedMigrations_..._ContainsInitialCreateWithNoPending` + `CurrentModel_AfterApplyingHistory_HasNoUnmigratedChanges` | ✅ COMPLIANT |

**Compliance summary**: 10/10 scenarios compliant, 7/7 requirements compliant.

### Combined In-Scope Compliance

**14/14 requirements PASS, 24/24 scenarios PASS** across `career-domain-model`
and `career-persistence-schema`. Zero UNTESTED, zero FAILING, zero PARTIAL.

### Deferred Specs (NOT gaps — later PRs, per stacked-to-main chain)

| Spec | Status | Planned PR |
|---|---|---|
| `career-data-ingestion` | DEFERRED — not yet implemented | PR2 (Phase 3, tasks 3.1–3.3) |
| `profile-read-api` | DEFERRED — not yet implemented | PR3 (Phase 4, tasks 4.1–4.3) |
| `profile-ssr-page` | DEFERRED — not yet implemented | PR4 (Phase 5, tasks 5.1–5.2) |
| `profile-seo` | DEFERRED — not yet implemented | PR4/PR5 (Phase 5, tasks 5.3–5.5) |

### Correctness (Static Evidence)

| Requirement area | Status | Notes |
|---|---|---|
| Domain entities (15 + `DocumentEmbeddingStatus` enum) | ✅ Implemented | All in `Vitae.Career.Domain`, get-only auto-properties, factory-method construction with `Guard`/`DomainValidationException` |
| EF Core mapping (16 `IEntityTypeConfiguration<>`) | ✅ Implemented | Shadow FKs for reference navigations, composite keys as uniqueness for join tables, `Restrict` vs `Cascade` delete behavior matches design.md's independent-lifecycle vs owned-aggregate distinction |
| `InitialCreate` migration | ✅ Implemented | Generated via `dotnet ef migrations add`; `MigrationHistoryTests` proves it reproduces the current model with zero drift |
| Boundary enforcement | ✅ Implemented | `CareerDomainBoundaryTests` (2 checks: namespace-root check for Pgvector/Npgsql, type-name check for Embedding/Vector/KnowledgeNode/Conversation) + `AssemblyScaffoldingTests.DomainAssembly_DeclaresNoOutwardProjectReferences` as the structural backstop for the not-yet-named Resume & Matching context |

### Coherence (Design)

| Decision | Followed? | Notes |
|---|---|---|
| #1 Monorepo layout / project references as boundary enforcement | ✅ Yes | 4-project solution exactly as specified; Domain has zero outward references (re-verified by this run) |
| #3 `Architecture`/`BusinessDomain` as free-text | ✅ Yes | Plain nullable string columns, no lookup tables; `Project_Architecture_IsExposedAsFreeText` asserts `IsType<string>` |
| #5 Boundary enforcement via NetArchTest | ✅ Yes | Build-enforced, not convention — see Boundary Rule Enforcement section below |
| Testing Strategy row "Integration (Infra/API)" | ✅ Yes | xUnit + Testcontainers PostgreSQL exactly as specified; this run confirms it against a live `postgres:17-alpine` container |
| #2 Hosting, #4 Subdomain | ⏳ N/A yet | Explicitly open questions pending Carlos's sign-off (design.md), not part of PR1's code |

### Boundary Rule Enforcement (Build-Verified, Not Convention)

Confirmed genuinely build-enforced, not merely asserted:

- **Static evidence (this run)**: `CareerDomainBoundaryTests.cs` remarks
  document that both checks (`Pgvector_And_Npgsql_Namespace_Check`,
  `Forbidden_Concept_Type_Names_Check`) were empirically proven to fail (RED)
  during development by staging a real violation before the file reached its
  current GREEN form — this is recorded in the test file itself, not only in
  `apply-progress`.
- **Runtime evidence (this run)**: both checks pass now (`dotnet test`,
  2/2 green in `Vitae.Architecture.Tests`), including after `Vitae.Career.
  Infrastructure` gained real EF Core/Npgsql package references — proving the
  namespace-root check correctly distinguishes "Npgsql package used by
  Infrastructure" (allowed) from "Npgsql/Pgvector referenced by Domain"
  (would fail the build).
- Per the orchestrator's instruction, no fresh violation was re-staged this
  session — the batch-1 empirical RED proof already on file plus this run's
  GREEN re-confirmation is sufficient evidence the gate is real.

### TDD Compliance

| Check | Result | Details |
|---|---|---|
| TDD Evidence reported | ✅ | Found in `apply-progress` (batch 2b table); batch 2a referenced as prior revision, consistent with the file's own summary |
| All tasks have tests | ✅ | 8/8 PR1-scope tasks have covering test files |
| RED confirmed (tests exist) | ✅ | All listed test files verified to exist and were read in full during this verification |
| GREEN confirmed (tests pass) | ✅ | 54/54 tests pass on this run's fresh execution (not just apply-progress's claim) |
| Triangulation adequate | ✅ | Every requirement has ≥2 test cases except single-scenario requirements (e.g. `FullGraph_...` is intentionally one large scenario per spec); domain requirements with duplicate-pair semantics test both sides (Technology and Skill) |
| Safety Net for modified files | ✅ | `Experience.cs`/`Project.cs`/`Responsibility.cs`/`Achievement.cs` modification (added parameterless ctors for EF) — all 32 pre-existing Domain.Tests still pass unchanged in this run, confirming the additive change broke nothing |

**TDD Compliance**: 6/6 checks passed

---

### Test Layer Distribution

| Layer | Tests | Files | Tools |
|---|---|---|---|
| Unit (Domain) | 32 | 8 | xUnit, in-memory |
| Architecture | 2 | 1 | NetArchTest.Rules |
| Unit (Application, scaffolding) | 2 | 1 | xUnit |
| Integration (Api, in-process host) | 2 | 1 | `WebApplicationFactory<Program>` |
| Integration (Infrastructure, real DB) | 16 | 8 | xUnit + Testcontainers (`postgres:17-alpine`) |
| **Total** | **54** | **19** | |

Real Testcontainers execution confirmed by this run's console log: Docker
connection banner, container create/start/readiness-check (`pg_isready`)
lines, and container deletion at the end — these tests did not skip.

---

### Changed File Coverage

Coverage analysis skipped — no coverage tool (coverlet/reportgenerator)
detected in `Vitae.sln`. Not a failure per Strict TDD rules (informational
only when absent).

---

### Assertion Quality

Scanned all 19 test files created/modified for this change (8 Domain, 1
Architecture, 1 Application scaffolding, 1 Api scaffolding, 8 Infrastructure).

**Assertion quality**: ✅ All assertions verify real behavior.

No tautologies, no assertion-without-production-call, no ghost loops over
possibly-empty collections, no smoke-test-only patterns. Every DB-constraint
test asserts the specific `PostgresException.SqlState` (23503/23505/23502/
23514) rather than just "an exception was thrown" — a meaningfully stronger
assertion than the minimum bar. `RequiredFieldsOnlyRoundTripTests` and
`SupportingProfileRecordsTests` use `Assert.Empty`/`Assert.Null` on optional
fields, but always paired with non-empty/non-null assertions on required
fields in the same test — not orphan empty-checks. No mock-heavy tests (this
codebase's integration tests use a real Testcontainers Postgres, not mocks;
unit tests use real domain objects, no mocking framework present).

### Quality Metrics

**Linter**: ➖ Not available (no `.editorconfig`-enforcing analyzer / StyleCop wired into the build as an error source)
**Type Checker**: ➖ N/A for C# (compiler type-checking is part of `dotnet build`, which passed, exit 0)

### Issues Found

**CRITICAL**: None
**WARNING**: None
**SUGGESTION**:
- No coverage tool is wired in yet. Not required by any PR1-scope spec
  requirement, but worth adding (e.g. `coverlet.collector` + `dotnet test
  --collect:"XPlat Code Coverage"`) before PR2 if quantified coverage
  reporting becomes a project convention.
- `docs/domain-model.md` open questions #1/#3/#5 (task 6.3) and the two
  design.md open questions (hosting, subdomain) remain unresolved — expected,
  not a PR1 blocker, tracked in `tasks.md`/`design.md` already.

### Verdict

**PASS**

PR1's two in-scope capability specs (`career-domain-model`,
`career-persistence-schema`) are fully implemented: 14/14 requirements and
24/24 scenarios map to real, passing, non-trivial tests; 54/54 tests green on
a fresh `dotnet test Vitae.sln` run including 16 genuine Testcontainers-backed
PostgreSQL integration tests (verified running against a live
`postgres:17-alpine` container, not skipped); the boundary rule is
build-enforced (empirical RED on file, GREEN re-confirmed this run). The four
remaining specs are correctly deferred to PR2–PR5 per the stacked-to-main
chain strategy and are not scored as gaps.
