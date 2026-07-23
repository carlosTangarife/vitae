# Vitae — Frontend

Angular 21 single-page application that renders the Vitae professional profile.

**Placeholder.** No application code yet — this directory is scaffolded in
iteration 1.

## Planned (iteration 1)

- Angular 21 with standalone components, Signals, and RxJS.
- Angular Material for UI.
- Server-Side Rendering (SSR) for fast first paint and SEO.
- **SEO (first-class):**
  - SSR baseline so crawlers receive full HTML.
  - Per-route meta tags via Angular's `Meta`/`Title` services (title,
    description, Open Graph, Twitter card).
  - JSON-LD structured data using schema.org `Person` / `ProfilePage` (and
    `BreadcrumbList` where relevant) for Google rich results.
  - `sitemap.xml` and `robots.txt`.
  - Canonical URLs.
  - Semantic HTML.
- Re-architected profile page that renders the Career context from the backend
  API — the database is the single source of truth. **Zero AI in iteration 1.**

## Later

Recruiter chat UI (iteration 2) and tailored-CV views (Resume & Matching
context) build on this foundation.
