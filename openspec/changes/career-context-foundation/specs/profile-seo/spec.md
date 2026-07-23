# Profile SEO Specification

## Purpose

Defines the discoverability layer for the profile: per-route metadata,
structured data, sitemap/robots, canonical URLs, and semantic markup, so
search engines can find and richly represent the profile.

## Requirements

### Requirement: Per-Route Meta Tags

Every public route MUST set a title, description, Open Graph, and Twitter
card meta value reflecting that route's content.

#### Scenario: Profile route sets distinct meta values

- GIVEN the profile page route is requested
- WHEN the response is rendered
- THEN it includes a title, description, Open Graph, and Twitter card
  value derived from the profile's own data

#### Scenario: Minimal profile still produces valid meta values

- GIVEN a profile with only required fields populated
- WHEN the page is rendered
- THEN the title and description are non-empty and derived from available data

### Requirement: Structured Data (JSON-LD)

The profile page MUST embed valid schema.org `Person` and `ProfilePage`
JSON-LD in the server-rendered HTML, reflecting current persisted career
data.

#### Scenario: Valid JSON-LD present in server response

- GIVEN the profile page is server-rendered
- WHEN the HTML response is inspected
- THEN it contains a JSON-LD block with valid `Person` and `ProfilePage`
  schema.org types populated from the profile's data

#### Scenario: Optional field absent from JSON-LD source data

- GIVEN the profile has no `ProfilePicture` set
- WHEN the JSON-LD is generated
- THEN it omits the corresponding optional property and remains valid

### Requirement: Sitemap

The application MUST serve a `sitemap.xml` enumerating every public route.

#### Scenario: Sitemap lists public routes

- GIVEN the application's set of public routes
- WHEN `sitemap.xml` is requested
- THEN it lists every public route with a valid URL entry

### Requirement: Robots Directives

The application MUST serve a `robots.txt` permitting crawler access to
public routes.

#### Scenario: Robots file allows crawling of public routes

- GIVEN the application's public routes
- WHEN `robots.txt` is requested
- THEN it does not disallow crawling of any public route

### Requirement: Canonical URLs

Every public route MUST include exactly one canonical link tag pointing to
its authoritative URL.

#### Scenario: Canonical tag present once

- GIVEN the profile page is rendered
- WHEN the HTML head is inspected
- THEN exactly one canonical link tag is present, pointing to that route's
  authoritative URL

### Requirement: Semantic HTML Structure

Rendered markup MUST use semantic elements (e.g., header, nav, main,
section, article) and a coherent heading hierarchy reflecting the content
structure.

#### Scenario: Semantic landmarks present

- GIVEN the profile page is rendered
- WHEN the markup is inspected
- THEN semantic landmark elements and a single top-level heading are present

### Requirement: Crawler Parity

A request that does not execute JavaScript (simulating a crawler) MUST
receive the same meta tags, JSON-LD, canonical tag, and semantic content
as a browser-rendered request for the same route.

#### Scenario: No-JS request matches browser-rendered SEO content

- GIVEN the same profile route is requested with and without JavaScript
  execution
- WHEN both responses are compared for meta tags, JSON-LD, and canonical tag
- THEN they are equivalent

### Requirement: SEO Content Freshness

Meta tags and JSON-LD MUST reflect current persisted Career data rather
than stale or hardcoded values.

#### Scenario: Updated profile data reflected on next render

- GIVEN the persisted profile data changes (e.g., updated headline)
- WHEN the profile page is next rendered
- THEN the meta tags and JSON-LD reflect the updated value
