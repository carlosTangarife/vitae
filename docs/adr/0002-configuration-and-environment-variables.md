# 0002 — Configuration via the Options pattern, values from environment variables

- **Status:** Accepted
- **Date:** 2026-07-23

## Context

Vitae needs configuration values that differ per environment and, in some cases,
are sensitive. The first such value is the **Career database connection string**;
later iterations add more (AI model configuration for the recruiter chat, for
example).

These values share three requirements:

1. **They must not be committed.** A connection string or an API key in version
   control is a leak the moment the repo is cloned or made public.
2. **They must be overridable per environment.** Production, local development,
   and CI each need their own values without code changes.
3. **They must be testable.** Configuration should be readable as strongly-typed
   objects that a test can construct and assert against.

A naive approach — reading raw environment variables ad hoc with
`Environment.GetEnvironmentVariable(...)` scattered through the code — satisfies
none of these well: it is untyped, untestable, and invites environment-specific
values to drift into committed files.

## Decision

### (a) Values are delivered by environment variables

- **Production:** AWS **App Runner** injects environment variables (sourced from
  AWS) into the running container.
- **Local development:** `dotnet user-secrets`, or the git-ignored
  `appsettings.Development.json`.

### (b) Base `appsettings.json` stays committed and clean

`appsettings.json` is committed as the base configuration and MUST remain free
of environment-specific or sensitive values. It holds only safe, invariant
defaults.

### (c) Consume via `IConfiguration` + the Options pattern

Environment variables flow into `IConfiguration` automatically (the hierarchy
uses `__` in the variable name, converted to `:` when read). Application code
reads them as strongly-typed options:

```csharp
builder.Services.Configure<CareerOptions>(
    builder.Configuration.GetSection("Career"));
// inject IOptions<CareerOptions> / IOptionsSnapshot<CareerOptions> where needed
```

Connection strings are read via `builder.Configuration.GetConnectionString("...")`
— e.g. the environment variable `ConnectionStrings__Career` is read by
`GetConnectionString("Career")` with zero glue code.

### (d) No raw environment reads in application code

`Environment.GetEnvironmentVariable(...)` is **not** used in application code. It
is reserved only for pre-configuration bootstrap — the narrow window before
`IConfiguration` has been built.

### (e) `appsettings.Development.json` is git-ignored

Local development overrides live in `appsettings.Development.json`, which is
git-ignored. It never enters version control.

## Consequences

**Positive**

- Configuration is **strongly-typed and testable** — options objects can be
  constructed and asserted in unit tests.
- **Layered precedence** falls out of the standard .NET configuration provider
  order (base file → environment-specific file → user-secrets → environment
  variables), so each environment overrides only what it needs.
- Options can be **validated** at startup (`ValidateDataAnnotations` /
  `ValidateOnStart`), failing fast on misconfiguration.
- **No environment-specific or sensitive values in version control.**

**Negative / costs**

- A **fresh clone or CI run has no local overrides** — it must supply the
  required environment variables (or user-secrets) before the app will start.
  The required keys must be documented near the implementation that reads them.
- The Options wiring is **implemented in a later iteration (PR2+)**; until then
  this ADR is the standing rule that implementation must follow, not a
  description of code that already exists.

## Alternatives considered

- **Raw `Environment.GetEnvironmentVariable` reads (rejected).** Simple, but
  untyped, untestable, and scattered — it couples call sites directly to
  variable names and gives no validation or precedence layering.
- **Committing per-environment `appsettings.{Env}.json` with real values
  (rejected).** Convenient, but it puts environment-specific and sensitive
  values in version control — exactly the leak this decision exists to prevent.
- **A dedicated secrets service (e.g. AWS Secrets Manager) read directly in code
  (not chosen for now).** Stronger for secret rotation at scale, but heavier
  than a portfolio-scale project needs today. App Runner injecting environment
  variables from AWS achieves the isolation that matters without that overhead;
  this can be revisited if secret rotation becomes a requirement.
