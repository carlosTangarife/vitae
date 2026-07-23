# Vitae — Domain Model

This document describes the **full** Vitae domain model, grouped by the three
bounded contexts. Only the **Career** context is implemented in iteration 1;
the Resume & Matching and AI / Conversation contexts are documented here for the
whole picture but are **deferred**.

Bounded contexts mean **code and model separation**, not necessarily separate
databases. The single source of truth is preserved: the Career data is
authoritative, and the other contexts project from or reference it.

- [Career (core)](#career-core)
- [Resume & Matching (deferred)](#resume--matching-deferred)
- [AI / Conversation (deferred, infrastructure)](#ai--conversation-deferred-infrastructure)
- [Core relationship chain](#core-relationship-chain)
- [Boundary rules](#boundary-rules)

---

## Career (core)

The core domain and single source of truth for all professional data. Every
other context consumes the Career context; the Career context depends on none
of them.

### PersonalProfile

The root of the profile — the person Vitae represents.

| Field | Notes |
|---|---|
| `Id` | Identifier. |
| `FirstName` | |
| `LastName` | |
| `Headline` | Short professional tagline. |
| `Summary` | Longer professional summary / bio. |
| `Email` | |
| `Location` | |
| `LinkedIn` | Profile URL. |
| `GitHub` | Profile URL. |
| `Website` | Personal site URL. |
| `YearsOfExperience` | |
| `CurrentRole` | |
| `ProfilePicture` | Image reference. |
| `CreatedAt` | |
| `UpdatedAt` | |

### Company

An employer or client organization.

| Field | Notes |
|---|---|
| `Id` | |
| `Name` | |
| `Industry` | |
| `Country` | |
| `Website` | |
| `Logo` | Image reference. |
| `Description` | |

### Experience

A role held at a company. Belongs to a `Company`.

| Field | Notes |
|---|---|
| `Id` | |
| `CompanyId` | FK → `Company`. |
| `Title` | Role title. |
| `EmploymentType` | e.g. full-time, contract. |
| `StartDate` | |
| `EndDate` | Null while current. |
| `Current` | Whether this is an active role. |
| `Summary` | |
| `BusinessDomain` | See the [career vocabulary](#career-vocabulary-referenced) note. |
| `ArchitectureOverview` | High-level architecture of the work in this role. |
| `TeamSize` | |
| `Methodology` | e.g. Scrum, Kanban. |
| `AchievementsSummary` | Rolled-up highlights for the role. |

### Project

A concrete project delivered within an experience. Belongs to an `Experience`.

| Field | Notes |
|---|---|
| `Id` | |
| `ExperienceId` | FK → `Experience`. |
| `Name` | |
| `Description` | |
| `BusinessProblem` | The problem the project addressed. |
| `Solution` | What was built. |
| `Architecture` | See the [career vocabulary](#career-vocabulary-referenced) note. |
| `BusinessImpact` | Outcome / value delivered. |
| `StartDate` | |
| `EndDate` | |
| `Repository` | Source repo URL. |
| `Demo` | Live demo URL. |
| `Status` | |

### Responsibility

A responsibility within a project. Belongs to a `Project`.

| Field | Notes |
|---|---|
| `Id` | |
| `ProjectId` | FK → `Project`. |
| `Description` | |
| `Category` | |
| `Order` | Display ordering. |

### Achievement

A notable achievement within a project. Belongs to a `Project`.

| Field | Notes |
|---|---|
| `Id` | |
| `ProjectId` | FK → `Project`. |
| `Title` | |
| `Description` | |
| `BusinessImpact` | |
| `Metrics` | Quantified outcome(s). |

### Technology

A technology (language, framework, tool, platform).

| Field | Notes |
|---|---|
| `Id` | |
| `Name` | |
| `Category` | |
| `OfficialWebsite` | |
| `Description` | |

### ProjectTechnology

Many-to-many join between `Project` and `Technology`, **with metadata**.

| Field | Notes |
|---|---|
| `ProjectId` | FK → `Project`. |
| `TechnologyId` | FK → `Technology`. |
| `YearsUsed` | |
| `Role` | How the technology was used in the project. |
| `Level` | Proficiency in context. |
| `Notes` | |

### Skill

A professional skill (technical or otherwise).

| Field | Notes |
|---|---|
| `Id` | |
| `Name` | |
| `Category` | |
| `Description` | |

### ExperienceSkill

Many-to-many join between `Experience` and `Skill`, **with metadata**.

| Field | Notes |
|---|---|
| `ExperienceId` | FK → `Experience`. |
| `SkillId` | FK → `Skill`. |
| `Level` | Proficiency in this experience. |
| `Years` | |

### Certification

| Field | Notes |
|---|---|
| `Id` | |
| `Name` | |
| `Provider` | |
| `IssueDate` | |
| `ExpirationDate` | |
| `CredentialUrl` | |

### Education

| Field | Notes |
|---|---|
| `Id` | |
| `Institution` | |
| `Degree` | |
| `StartDate` | |
| `EndDate` | |
| `Description` | |

### Language

A spoken/written language and proficiency.

| Field | Notes |
|---|---|
| `Id` | |
| `Name` | |
| `Level` | Proficiency. |

### Article

A written article or publication.

| Field | Notes |
|---|---|
| `Id` | |
| `Title` | |
| `Summary` | |
| `Url` | |
| `PublishedDate` | |
| `Topics` | |

### Talk

A conference talk or presentation.

| Field | Notes |
|---|---|
| `Id` | |
| `Title` | |
| `Conference` | |
| `Date` | |
| `Slides` | Link to slides. |
| `Recording` | Link to recording. |

### Document

Source documents for the profile. `EmbeddingStatus` is a **bridge toward the
AI context**: in the Career context it is a plain status field; the AI /
Conversation context reads it when producing embeddings. It is a forward hint,
not a dependency (see [boundary rules](#boundary-rules)).

| Field | Notes |
|---|---|
| `Id` | |
| `Name` | |
| `Type` | |
| `Path` | Location of the source document. |
| `EmbeddingStatus` | Bridge field toward the AI context. |

### Career vocabulary (referenced)

These are referenced across the Career context. Some are clearly first-class
entities; two (`Architecture`, `BusinessDomain`) are **open questions** —
whether they are free-text fields on their owning entities (as they appear
today on `Experience.BusinessDomain` / `Experience.ArchitectureOverview` and
`Project.Architecture`) or promoted to **lookup entities** with their own
tables. This is deferred to `/plan` (see the iteration 1 proposal).

| Term | Nature |
|---|---|
| `Award` | Referenced entity — an award or recognition. |
| `JobTitle` | Referenced entity — a role title vocabulary. |
| `Architecture` | **Open question:** free-text field vs lookup entity. |
| `BusinessDomain` | **Open question:** free-text field vs lookup entity. |

---

## Resume & Matching (deferred)

Supporting context. Consumes the Career data to produce tailored CVs and to
score fit against job descriptions. **Not built in iteration 1.**

### ResumeTemplate

| Field | Notes |
|---|---|
| `Id` | |
| `Name` | |
| `Description` | |

### Resume

A generated CV.

| Field | Notes |
|---|---|
| `Id` | |
| `TemplateId` | FK → `ResumeTemplate`. |
| `GeneratedDate` | |
| `TargetRole` | |
| `JobDescriptionId` | FK → `JobDescription`. |
| `PdfUrl` | Exported document. |
| `Markdown` | Source content. |

### JobDescription

| Field | Notes |
|---|---|
| `Id` | |
| `Company` | |
| `Role` | |
| `Description` | |
| `RequiredSkills` | |
| `PreferredSkills` | |
| `CreatedAt` | |

### ResumeMatch

A fit score between a resume and a job description.

| Field | Notes |
|---|---|
| `Id` | |
| `ResumeId` | FK → `Resume`. |
| `JobDescriptionId` | FK → `JobDescription`. |
| `OverallScore` | |
| `Strengths` | |
| `Weaknesses` | |
| `MissingSkills` | |

---

## AI / Conversation (deferred, infrastructure)

Supporting infrastructure context. Powers the recruiter chat and retrieval.
Consumes the Career data (and `Document`); the Career context never references
anything here. **Not built in iteration 1.**

### Conversation

| Field | Notes |
|---|---|
| `Id` | |
| `Recruiter` | |
| `StartedAt` | |
| `EndedAt` | |

### Message

| Field | Notes |
|---|---|
| `Id` | |
| `ConversationId` | FK → `Conversation`. |
| `Role` | e.g. user / assistant / system. |
| `Content` | |
| `Tokens` | |
| `CreatedAt` | |

### PromptTemplate

| Field | Notes |
|---|---|
| `Id` | |
| `Name` | |
| `Version` | |
| `SystemPrompt` | |
| `Description` | |

### Embedding

Vector embedding of a document chunk (pgvector). References `Document` in the
Career context — a one-way dependency from AI → Career.

| Field | Notes |
|---|---|
| `Id` | |
| `DocumentId` | FK → Career `Document`. |
| `Chunk` | The text chunk embedded. |
| `Vector` | The embedding vector. |
| `Model` | Embedding model used. |
| `CreatedAt` | |

### KnowledgeNode

A node in the (later) Knowledge Graph, pointing at a Career entity.

| Field | Notes |
|---|---|
| `Id` | |
| `Type` | The kind of entity referenced. |
| `ReferenceId` | Points at a Career entity — a one-way dependency from AI → Career. |

---

## Core relationship chain

The Career context hangs off `PersonalProfile` and flows down to the concrete
work and its impact:

```
PersonalProfile
  → Experience            (roles held, each at a Company)
      → Company           (the employer/client)
      → Project           (concrete deliverables within the role)
          → Responsibility (what was owned)
          → Achievement    (notable outcomes)
          → Technology     (via ProjectTechnology, M:N + metadata)
      → Skill             (via ExperienceSkill, M:N + metadata)
  → Architecture / BusinessImpact (how it was built and the value delivered)
```

`PersonalProfile → Experience → Company/Project → Responsibility/Achievement →
Technology/Skill → Architecture/BusinessImpact`.

`Certification`, `Education`, `Language`, `Article`, and `Talk` attach to the
profile as supporting records alongside this chain.

---

## Boundary rules

These rules are the whole point of splitting the domain into contexts. They are
enforced at the **code level** (project references / module boundaries), not
merely by convention.

1. **The Career core depends on nothing downstream.** The Career context has
   **no dependency** on `Embedding`, `Vector`, `KnowledgeNode`, or
   `Conversation` — nor on any Resume & Matching entity.
2. **Dependencies point inward, toward Career.** The AI / Conversation and
   Resume & Matching contexts **consume** Career; Career never consumes them.
   `Embedding.DocumentId` and `KnowledgeNode.ReferenceId` are one-way
   references from the AI context into Career.
3. **`Document.EmbeddingStatus` is a bridge, not a dependency.** It lets the
   Career context expose *that* a document is ready to embed without knowing
   *how* embedding works or that the AI context exists. The AI context reads it;
   the Career context never calls into the AI context.
4. **Single source of truth is preserved.** Contexts separate code and models,
   not necessarily databases. The Career data remains authoritative; other
   contexts project from it and never hold a competing authoritative copy.
