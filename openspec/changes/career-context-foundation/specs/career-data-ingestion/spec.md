# Career Data Ingestion Specification

## Purpose

Defines the load path that takes Carlos's already-organized source career
data and populates the Career persistence schema, as a path separate from
the read API.

## Requirements

### Requirement: Full Source Coverage

Ingestion MUST read the organized source career data and create a
corresponding persisted record for every Career entity type present in
that source.

#### Scenario: Full ingestion run

- GIVEN complete, well-formed source data covering every Career entity type
- WHEN ingestion is run
- THEN a persisted record exists for every source record

#### Scenario: Source data with an entity type absent

- GIVEN source data with no records for one optional entity type (e.g., `Talk`)
- WHEN ingestion is run
- THEN ingestion completes successfully with zero records of that type persisted

### Requirement: Parent-Before-Child Ordering

Ingestion MUST create parent entities before their dependent children so
that referential-integrity constraints are satisfied (`Company` before
`Experience`, `Experience` before `Project`, `Project` before
`Responsibility`/`Achievement`).

#### Scenario: Dependent entity created after its parent

- GIVEN source data listing a `Project` and its parent `Experience`
- WHEN ingestion processes the source data
- THEN the `Experience` record exists before the `Project` insert executes

### Requirement: Idempotent Re-Runs

Re-running ingestion against unchanged source data MUST NOT create
duplicate records; it MUST leave persisted state equivalent to a single
run (via update-in-place or a defined no-op skip).

#### Scenario: Re-run with unchanged source data

- GIVEN ingestion has already run once against a source data set
- WHEN ingestion is run again against the same unchanged source data
- THEN no duplicate records are created

#### Scenario: Re-run with an updated source field

- GIVEN a source record's field changed since the last ingestion
- WHEN ingestion is run again
- THEN the persisted record reflects the updated value, without a duplicate row

### Requirement: Validation Against Domain Invariants

Ingestion MUST validate each source record against the Career domain's
invariants (required fields, temporal invariants) before persisting, and
MUST surface a defined error for invalid records rather than silently
dropping them or crashing the entire run.

#### Scenario: Invalid record is reported and skipped

- GIVEN one source record violates a required-field invariant
- WHEN ingestion is run
- THEN that record is rejected with a reported error, and ingestion continues
  processing the remaining valid records

#### Scenario: Temporal invariant violation reported

- GIVEN a source `Experience` record has `StartDate` after `EndDate`
- WHEN ingestion is run
- THEN that record is rejected with a reported error

### Requirement: Optional-Field Tolerance

Ingestion MUST accept source records missing optional fields (e.g., no
`EndDate` for a current experience, no `Website` for a company) without
failing.

#### Scenario: Current experience without an end date

- GIVEN a source `Experience` record marked current with no `EndDate`
- WHEN ingestion is run
- THEN the record is accepted and persisted with `EndDate` null

### Requirement: Post-Ingestion Completeness Verification

After ingestion completes, every valid entity present in the source data
MUST be retrievable from persistence.

#### Scenario: Retrieval confirms no data loss

- GIVEN ingestion has completed against a full source data set
- WHEN each entity type is queried from persistence
- THEN the retrieved count matches the valid source record count for that type

### Requirement: Ingestion Stays Within the Career Boundary

Ingestion MUST NOT create or populate any Resume & Matching or
AI/Conversation entity.

#### Scenario: No out-of-scope entities created

- GIVEN a full ingestion run
- WHEN persisted tables are inspected afterward
- THEN no Resume & Matching or AI/Conversation record exists
