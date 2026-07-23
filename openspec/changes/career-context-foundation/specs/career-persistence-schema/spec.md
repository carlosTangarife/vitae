# Career Persistence Schema Specification

## Purpose

Defines the durable-storage requirements for the Career domain model in
PostgreSQL: every Career entity must round-trip without loss, relationships
must hold referential integrity, and no AI-context (pgvector) objects may
appear in this iteration.

## Requirements

### Requirement: Full Entity Durability

The schema MUST durably persist every Career entity defined in
`career-domain-model` such that a stored instance can be retrieved later
with all its fields intact.

#### Scenario: Round-trip of a full entity graph

- GIVEN a `PersonalProfile` with associated experiences, companies, projects,
  responsibilities, achievements, technologies, and skills is persisted
- WHEN the data is subsequently queried
- THEN every field and relationship is returned unchanged

#### Scenario: Round-trip of an entity with only required fields

- GIVEN an entity persisted with only its required fields set
- WHEN it is queried back
- THEN optional fields are returned as absent/null, not as errors

### Requirement: Referential Integrity

The schema MUST enforce foreign-key relationships between dependent
entities (`Experience`→`Company`, `Project`→`Experience`,
`Responsibility`/`Achievement`→`Project`, and both join tables to their
respective sides), preventing orphaned rows.

#### Scenario: Insert referencing missing parent rejected

- GIVEN no matching `Company` row exists
- WHEN an `Experience` row is inserted referencing that company id
- THEN the insert is rejected

#### Scenario: Delete of a referenced parent is constrained

- GIVEN a `Company` row has one or more `Experience` rows referencing it
- WHEN deletion of that `Company` row is attempted
- THEN the schema either blocks the delete or requires an explicit,
  defined cascade behavior — it MUST NOT silently orphan the child rows

### Requirement: Uniqueness and Identity Constraints

Every entity MUST have a stable unique identifier, and join tables
(`ProjectTechnology`, `ExperienceSkill`) MUST enforce uniqueness on their
composite key to prevent duplicate associations.

#### Scenario: Duplicate join row rejected at the database level

- GIVEN a `ProjectTechnology` row already exists for a project/technology pair
- WHEN a second row is inserted for the same pair
- THEN the insert is rejected by a uniqueness constraint

### Requirement: Required-Field and Temporal Constraints

The schema MUST enforce required fields as non-nullable and enforce the
`Experience` temporal invariants (`EndDate` nullable, `Current` consistency)
at the storage layer.

#### Scenario: Missing required field rejected

- GIVEN an insert omitting a required field (e.g., `PersonalProfile.Email`)
- WHEN the insert is executed
- THEN it is rejected by a not-null constraint

#### Scenario: Current experience with an end date rejected or corrected

- GIVEN an `Experience` insert has `Current = true` and a non-null `EndDate`
- WHEN the insert is executed
- THEN the schema enforces the defined invariant (reject or normalize),
  not silent acceptance of the contradictory state

### Requirement: No AI-Context Schema Objects

The schema MUST NOT include `pgvector` extensions, vector-typed columns, or
any table belonging to the AI/Conversation or Resume & Matching contexts in
this iteration.

#### Scenario: Schema inspection finds no vector objects

- GIVEN the full set of tables and extensions in the schema
- WHEN inspected
- THEN no vector column, embedding table, or AI-context table is present

### Requirement: Empty-State Queryability

A freshly created, empty schema MUST be queryable end-to-end, returning
empty collections rather than errors when no data has been ingested yet.

#### Scenario: Query against an empty database

- GIVEN a schema with no rows in any Career table
- WHEN the full profile is queried
- THEN the query succeeds and returns empty collections, not an error

### Requirement: Version-Controlled Schema Evolution

Schema changes MUST be applied through a repeatable, version-controlled
mechanism that can reproduce the current schema state from a clean
database.

#### Scenario: Schema rebuilt from history

- GIVEN a clean database and the versioned schema-change history
- WHEN that history is applied in order
- THEN the resulting schema matches the current schema exactly
