# Vitae — SDD Artifact Store (openspec/)

This directory is the **versioned, file-backed** half of Vitae's hybrid
Spec-Driven Development (SDD) setup. It is tracked in git — every change
proposal, spec delta, design decision, and task list that ever went through
the SDD cycle lives here as part of this repo's history, alongside
[`../docs/`](../docs/) (the canonical vision/proposal/domain-model/ADR set).

- `config.yaml` — project context, Strict TDD mode, detected testing
  capabilities, and per-phase rules consumed by the SDD skills.
- `specs/` — the accumulated, current specification set (capability specs),
  updated by `archive` each time a change lands.
- `changes/` — in-flight change proposals (`proposal.md`, delta `specs/`,
  `design.md`, `tasks.md`); moved to `changes/archive/YYYY-MM-DD-{name}/` once
  archived.

**Not the same as `.atl/`.** `.atl/` holds local, machine-specific runtime
state (e.g. the skill registry indexing skill paths on this developer's
machine) and is git-ignored on purpose. `openspec/` holds the durable,
shareable record of *why* and *what* was built — safe and intended to be
public as part of this open-source project.

Cross-session working memory for the same artifacts is also mirrored/indexed
in Engram (topic keys under `sdd/vitae/...`); these files remain the
source of truth.

## SDD cycle

```
explore → propose → spec → design → tasks → apply → verify → archive
```

See the project's foundational docs first: [`../docs/vision.md`](../docs/vision.md),
[`../docs/proposal-iteration-1.md`](../docs/proposal-iteration-1.md),
[`../docs/domain-model.md`](../docs/domain-model.md), and
[`../docs/adr/`](../docs/adr/).
