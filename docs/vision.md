# Vitae — Vision (North-Star PRD)

> **Vision whole, execution incremental.** This document describes the full
> ambition for Vitae. It is deliberately larger than any single iteration. Each
> iteration is a vertical slice that ships real, end-to-end value while moving
> toward the whole. Nothing here is a commitment to build everything at once —
> it is the destination the increments are steering toward.

## The one-sentence vision

Vitae turns Carlos Tangarife's professional experience into a **living
knowledge base** — a single source of truth that renders his profile, answers
recruiter questions through an intelligent chat, and generates CVs tailored to
each job description.

## Why

A traditional CV is a frozen snapshot: one document, manually rewritten for
every application, always slightly out of date. Vitae inverts that. The career
data lives once, structured and authoritative, and every surface — the public
profile, the recruiter chat, a tailored PDF — is a **projection** of that
single source. Update the data once; every surface updates with it.

## The whole (full ambition)

The finished platform does five things on top of one knowledge base:

1. **Profile rendering** — a fast, SSR-rendered professional profile driven
   entirely by the structured career data. No hand-maintained HTML.
2. **Recruiter chat** — an intelligent conversation that answers questions
   about Carlos's experience ("Has he led a migration to microservices?",
   "What's his depth with Angular?") grounded in the knowledge base.
3. **Tailored CV generation** — given a job description, generate a CV
   emphasizing the most relevant experience, skills, and achievements, exported
   as a formatted document.
4. **Job-fit matching** — score a job description against the career data:
   strengths, weaknesses, and missing skills.
5. **Trustworthy answers** — retrieval grounded in the actual data, with
   guardrails, source citations, and evaluation so the chat does not invent
   experience Carlos does not have.

## Roadmap (iterations)

Each iteration builds on the one before. Bounded contexts (see
[domain-model.md](./domain-model.md)) are introduced only when their iteration
arrives.

| Iteration | Theme | Delivers |
|---|---|---|
| **1 — Foundation** | Career context, **zero AI** | Domain model, PostgreSQL schema, ingestion of Carlos's organized career data, and a re-architected Angular SSR profile page that renders it from the DB as the single source of truth. See [proposal-iteration-1.md](./proposal-iteration-1.md). |
| **2 — Recruiter chat** | AI / Conversation context | Retrieval-augmented (RAG) chat grounded in the Career data, built on the iteration 1 foundation. |
| **3 — Resume & Matching** | Resume & Matching context | Tailored CV generation and job-description fit scoring. |
| **Later** | Depth & trust | Knowledge Graph, hybrid retrieval, guardrails, response caching, observability, and golden-case evaluation. |

### Hybrid RAG and the Knowledge Graph (later)

The chat starts as straightforward vector retrieval over the career documents.
Over later iterations it grows into **hybrid retrieval** — combining semantic
(vector) search with a **Knowledge Graph** that models the explicit
relationships between experiences, projects, technologies, and skills. The
graph lets the system answer relational questions ("which technologies did he
use across roles that involved team leadership?") that pure vector search
handles poorly.

### Guardrails, caching, and observability (later)

- **Guardrails** — keep answers grounded in the data and refuse to fabricate.
- **Response caching** — reuse answers for repeated recruiter questions.
- **Observability** — structured logging and tracing across the request path,
  including the multi-agent chain.

## Future chat behaviors

Two behaviors are part of the chat vision but land in a later iteration:

- **WhatsApp handoff** — when a conversation reaches a point better handled by
  a human, the chat offers to hand the recruiter off to Carlos directly via
  WhatsApp, rather than stalling or guessing.
- **Citations with source links** — every substantive answer cites the
  underlying source (a specific experience, project, or document) with a link,
  so recruiters can verify claims against the actual record.

## Success metrics (with honest caveats)

Metrics matter, but several commonly-quoted AI product targets do not survive
scrutiny for this project. The caveats are part of the spec:

- **Hallucination "< 2% via Critic" — circular as stated.** Measuring
  hallucination by asking a Critic model whether an answer is grounded only
  tells us whether one model agrees with another. A real hallucination rate
  needs a **human-labeled golden set** of questions with known-correct answers
  to grade against. Until that golden set exists, "< 2%" is a target without a
  trustworthy measurement.
- **Latency "< 3s" — fragile with sequential multi-agent chains.** A chain that
  runs retrieval, generation, and a critic pass sequentially adds each stage's
  latency. Sub-3-second responses are aspirational, not guaranteed, once the
  chain has multiple sequential LLM calls. Treat it as a direction, not a
  contract.
- **Cost "< USD 0.02 per interaction" — dropped as a constraint.** This is a
  portfolio project with portfolio-level traffic. A hard per-interaction cost
  ceiling would distort architecture decisions for volume that will not
  materialize. Cost is monitored, not constrained.
- **Availability "99.9%" — dropped as a constraint.** Same reasoning: for
  portfolio traffic a three-nines SLO is not worth the architectural cost. The
  site should be reliable; it is not held to a formal availability target.

## Non-negotiables

- **Single source of truth.** Every surface projects from the Career data. No
  surface holds its own authoritative copy.
- **The apex site is off-limits.** The existing `carlostangarife.com` apex site
  must not be touched. Vitae ships on a **subdomain**.
- **Foundation before intelligence.** The Career context is built and rendering
  before any AI is added. See [adr/0001](./adr/0001-bounded-contexts-and-foundation-first.md).
