# Architecture Decision Records

This directory records the significant architectural decisions for Vitae.

An ADR captures a single decision: its context, the decision itself, the
consequences, and the alternatives considered. ADRs are immutable once
accepted — a later decision that changes course is a new ADR that supersedes
the earlier one, rather than an edit.

## Convention

- Files are numbered sequentially: `NNNN-short-kebab-title.md`
  (e.g. `0001-bounded-contexts-and-foundation-first.md`).
- Each ADR has a **Status** (`Proposed` / `Accepted` / `Superseded by NNNN`).

## Records

| ADR | Title | Status |
|---|---|---|
| [0001](./0001-bounded-contexts-and-foundation-first.md) | Bounded contexts and foundation-first sequencing | Accepted |
| [0002](./0002-configuration-and-environment-variables.md) | Configuration via the Options pattern, values from environment variables | Accepted |
