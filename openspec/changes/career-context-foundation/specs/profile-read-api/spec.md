# Profile Read API Specification

## Purpose

Defines the .NET 10 Minimal-API read surface exposing all persisted Career
data so the SSR frontend (and future consumers) can render the complete
profile. Read-only in this iteration.

## Requirements

### Requirement: Complete Data Exposure

The API MUST expose every category of persisted Career data — profile,
experiences with companies, projects with responsibilities, achievements,
technologies, and skills, plus certifications, education, languages,
articles, and talks — reachable through documented read endpoints.

#### Scenario: Full profile retrieval

- GIVEN a fully populated Career data set
- WHEN the profile read endpoint(s) are called
- THEN the response includes every entity category with its persisted data

#### Scenario: Partially populated data set

- GIVEN a Career data set with some optional entity types empty (e.g., no articles)
- WHEN the profile is retrieved
- THEN the response includes the populated categories and an empty
  collection for the unpopulated ones

### Requirement: OpenAPI Documentation

The API MUST publish OpenAPI documentation describing every read endpoint,
its parameters, and its response schema.

#### Scenario: OpenAPI document is available

- GIVEN the API is running
- WHEN the OpenAPI document is requested
- THEN it lists every read endpoint with a matching response schema

### Requirement: Read-Only Guarantee

Endpoints exposed under this capability MUST NOT create, modify, or delete
persisted state.

#### Scenario: Repeated identical requests produce no side effects

- GIVEN the same read endpoint is called multiple times
- WHEN the underlying data is inspected afterward
- THEN it is unchanged by the requests

### Requirement: Empty Collection, Not Ambiguity

When a supporting record type has no data, the API MUST return an empty
collection for that type rather than omitting the field or returning an
error.

#### Scenario: Zero talks recorded

- GIVEN a profile with zero `Talk` records
- WHEN the profile is retrieved
- THEN the `Talk` collection in the response is present and empty

### Requirement: Defined Not-Found Response

Requesting a resource that does not exist MUST return a defined
not-found response rather than an unhandled server error.

#### Scenario: Nonexistent profile identifier requested

- GIVEN no profile exists for the supplied identifier
- WHEN the profile endpoint is called with that identifier
- THEN a not-found response is returned

### Requirement: Deterministic Ordering

Collections with an explicit domain ordering (e.g., `Responsibility.Order`)
MUST be returned in that defined order, suitable for direct rendering
without client-side re-sorting.

#### Scenario: Responsibilities returned in defined order

- GIVEN a project with responsibilities carrying explicit `Order` values
- WHEN the project's responsibilities are retrieved
- THEN they are returned sorted by `Order`

### Requirement: Career-Only Response Boundary

Read endpoints MUST return structured JSON built solely from Career data;
no response MAY require or trigger a call into the AI/Conversation or
Resume & Matching contexts.

#### Scenario: Response construction has no AI-context dependency

- GIVEN a profile read request
- WHEN the response is constructed
- THEN no embedding, vector, or conversation lookup is performed
