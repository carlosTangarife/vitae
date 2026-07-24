# Career Domain Model Specification

## Purpose

Defines the Career bounded context — entities, value objects, relationships,
and invariants — as the single source of truth for Carlos's professional
history, independent of infrastructure or AI-context concepts.

## Requirements

### Requirement: Personal Profile Root Identity

The system MUST model exactly one `PersonalProfile` root aggregate with
required identity fields (`FirstName`, `LastName`, `Headline`, `Summary`,
`Email`) and optional contact/social fields per `docs/domain-model.md`.

#### Scenario: Valid profile with all fields

- GIVEN a profile with all required and optional fields populated
- WHEN the profile is created
- THEN it is accepted as valid

#### Scenario: Missing required field

- GIVEN a profile missing `Email`
- WHEN the profile is created
- THEN it is rejected as invalid

### Requirement: Employment History Modeling

`Experience` MUST tie to one `Company` and carry the role fields defined in
`docs/domain-model.md`.

#### Scenario: Experience references an existing company

- GIVEN a `Company` record exists
- WHEN an `Experience` is created referencing it
- THEN the association is accepted

#### Scenario: Experience references a nonexistent company

- GIVEN no matching `Company` record exists
- WHEN an `Experience` is created referencing it
- THEN the creation is rejected

### Requirement: Experience Temporal Invariants

An `Experience` MUST satisfy: `EndDate` null when `Current` is true;
`Current = false` requires `EndDate` set; when both dates are present,
`StartDate` MUST NOT be after `EndDate`.

#### Scenario: Current role has no end date

- GIVEN `Current` is true
- WHEN the experience is saved
- THEN `EndDate` MUST be null

#### Scenario: End date precedes start date

- GIVEN `StartDate` is after `EndDate`
- WHEN the experience is saved
- THEN it is rejected

### Requirement: Project Composition Chain

`Project` MUST belong to exactly one `Experience`; `Responsibility` and
`Achievement` MUST belong to exactly one `Project`. `Responsibility` carries
a display `Order`. `Project.Architecture` and `Experience.BusinessDomain`
MUST be exposed as descriptive values without prescribing free-text versus
lookup-entity representation (deferred to design).

#### Scenario: Project with responsibilities and achievements

- GIVEN a `Project` under an `Experience`
- WHEN `Responsibility` and `Achievement` records are attached
- THEN each references that exact project

#### Scenario: Orphan responsibility rejected

- GIVEN no matching `Project` exists
- WHEN a `Responsibility` is created referencing it
- THEN the creation is rejected

### Requirement: Technology and Skill Associations With Metadata

`ProjectTechnology` and `ExperienceSkill` (metadata per
`docs/domain-model.md`) MUST be many-to-many joins that MUST NOT permit a
duplicate pair.

#### Scenario: Distinct technology per project accepted

- GIVEN a project with no existing link to a technology
- WHEN a `ProjectTechnology` link is created for that pair
- THEN it is accepted

#### Scenario: Duplicate technology link rejected

- GIVEN a `ProjectTechnology` link already exists for a pair
- WHEN the same pair is linked again
- THEN it is rejected

### Requirement: Supporting Profile Records Are Independently Optional

`Certification`, `Education`, `Language`, `Article`, and `Talk` MUST attach
to the profile as standalone records. The profile MUST remain valid with
zero records of any of these types.

#### Scenario: Profile with zero talks

- GIVEN a profile with no `Talk` records
- WHEN the profile is validated
- THEN it is still valid

#### Scenario: Profile with multiple certifications

- GIVEN a profile with several `Certification` records
- WHEN validated
- THEN all records are retained on the profile

### Requirement: Boundary Enforcement Against AI and Resume & Matching Contexts

`Document.EmbeddingStatus` MUST be a plain status field. The Career domain,
including compiled references, MUST NOT depend on `Embedding`, `Vector`,
`Conversation`, `KnowledgeNode`, or any Resume & Matching type.

#### Scenario: Document created without an AI-context reference

- GIVEN a `Document` with `EmbeddingStatus` set to a status value
- WHEN the document is created
- THEN no `Embedding`/`Vector`/`Conversation`/`KnowledgeNode` type is required

#### Scenario: Boundary violation detected

- GIVEN a proposed Career type referencing `Embedding` or `Conversation`
- WHEN domain boundaries are inspected
- THEN the reference is flagged as a violation
