# Profile SSR Page Specification

## Purpose

Defines the Angular 21 SSR profile page's rendering behavior: it must
render all Career data returned by the read API, resiliently and
completely, on the server.

## Requirements

### Requirement: Server-Rendered Initial Response

The profile page MUST be rendered on the server such that the initial HTML
response contains full page content, independent of client-side
JavaScript execution.

#### Scenario: Initial response contains rendered content

- GIVEN a request for the profile page with JavaScript execution disabled
- WHEN the server responds
- THEN the returned HTML already contains the profile's rendered content

### Requirement: Complete Data Rendering

The page MUST render every category of Career data returned by the read
API: profile header, experiences with their companies, projects with
responsibilities/achievements/technologies, skills, certifications,
education, languages, articles, and talks.

#### Scenario: Fully populated profile renders every section

- GIVEN the read API returns a fully populated profile
- WHEN the page is rendered
- THEN every data category appears in the rendered output

#### Scenario: Section with an empty collection

- GIVEN the read API returns an empty collection for one category (e.g., talks)
- WHEN the page is rendered
- THEN that section renders a defined empty state instead of an error or
  broken markup

### Requirement: Read-API Failure Resilience

If the read API is unreachable or returns an error, the SSR page MUST
render a defined fallback/error state instead of failing the entire
server render.

#### Scenario: Read API returns an error

- GIVEN the read API responds with an error status
- WHEN the profile page is requested
- THEN the server still returns a rendered page showing a defined
  fallback/error state, not an unhandled server failure

#### Scenario: Read API times out

- GIVEN the read API does not respond within the configured time budget
- WHEN the profile page is requested
- THEN the server returns a rendered fallback state rather than hanging
  indefinitely

### Requirement: Hydration Consistency

After client-side hydration completes, the rendered DOM MUST match the
server-rendered markup for the same data, without hydration mismatch
errors.

#### Scenario: Hydration matches server output

- GIVEN a page delivered via SSR for a given profile data set
- WHEN the client hydrates the page
- THEN the hydrated DOM matches the server-rendered markup with no
  mismatch reported

### Requirement: Deep-Linkable Route Structure

The profile MUST be reachable through defined routes supporting direct
navigation to the page and to its major sections, without requiring
client-side navigation state.

#### Scenario: Direct navigation to the profile route

- GIVEN a direct request to the profile page's URL
- WHEN the request is served
- THEN the full profile page is rendered without depending on prior
  client-side navigation

#### Scenario: Direct navigation to a section anchor

- GIVEN a direct request to the profile URL with a section anchor/fragment
- WHEN the request is served
- THEN the page renders with that section reachable on load
