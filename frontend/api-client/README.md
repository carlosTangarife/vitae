# Vitae — Career API Client (generated)

Typed **Angular TypeScript client** for the Career read API, generated from the
backend's OpenAPI 3.1 document with [`ng-openapi-gen`](https://github.com/cyclosproject/ng-openapi-gen).

## Status — committed source, not yet wired

This is **generated source code committed ahead of the Angular workspace**. In
this iteration the `frontend/` directory holds only placeholders — the Angular
app is scaffolded in a later slice (PR4), which will then consume this client.

Consequently:

- The **pure-TypeScript model interfaces** under `api/models/` are verified now:
  they type-check under `tsc --strict` (they import nothing from `@angular/*`).
- The **Angular-dependent files** (`api/api.ts`, `api/api-configuration.ts`,
  `api/fn/**`, `api/request-builder.ts`, `api/strict-http-response.ts`) depend on
  `@angular/core`, `@angular/common/http`, and `rxjs`. They **cannot** be
  compiled until the Angular workspace exists, so their build/verification is
  **deferred to PR4** (accepted by the owner). No `@angular/*` packages are
  installed here — installing them is PR4's scaffolding job.

## Layout

| Path | Purpose |
| --- | --- |
| `openapi.json` | The committed OpenAPI 3.1 contract snapshot. Emitted at build time by the backend and the generator's input. **Do not edit by hand** — regenerate it (see below). |
| `ng-openapi-gen.json` | Generator configuration (input, output dir, options). |
| `api/index.ts` | Barrel re-exporting the public surface (service, config, models, operation functions). |
| `api/api.ts` | `Api` — an `@Injectable({ providedIn: 'root' })` helper that invokes the operation functions. Standalone-compatible; no NgModule. |
| `api/api-configuration.ts` | `ApiConfiguration` (holds `rootUrl`) plus `provideApiConfiguration(rootUrl)` for standalone bootstrap. |
| `api/functions.ts` | Barrel of the functional, tree-shakable operation functions. |
| `api/fn/vitae-api/get-profile.ts` | Functional operation for `GET /api/profile` → `ProfileResponse`. |
| `api/fn/vitae-api/get-health.ts` | Functional operation for `GET /health`. |
| `api/request-builder.ts` | Internal request builder used by the operation functions. |
| `api/strict-http-response.ts` | Strongly-typed `HttpResponse` wrapper. |
| `api/models.ts` | Barrel of the model interfaces. |
| `api/models/*.ts` | 13 pure-TypeScript DTO interfaces mirroring `ProfileResponse` and all sub-DTOs. |

## How PR4 will consume it (standalone, no NgModule)

The generated services are `providedIn: 'root'`, so no NgModule import is
required. Provide `HttpClient` and the API root URL at bootstrap:

```ts
// app.config.ts (PR4)
import { provideHttpClient, withFetch } from '@angular/common/http';
import { provideApiConfiguration } from './api-client/api';

export const appConfig = {
  providers: [
    provideHttpClient(withFetch()),
    provideApiConfiguration('https://vitae.carlostangarife.com'),
  ],
};
```

Then inject `Api` (or import the `getProfile` function directly) in a service or
component with `inject(Api)`.

## Regenerating

The client is fully reproducible from the backend. Two steps:

1. **Refresh the contract snapshot** — build the API; the build emits the
   OpenAPI document to `backend/src/Vitae.Api/obj/openapi/Vitae.Api.json` and
   copies it here as `openapi.json` (no database required — the connection
   string is resolved lazily):

   ```sh
   dotnet build backend/src/Vitae.Api/Vitae.Api.csproj
   ```

2. **Regenerate the client** — from this directory (`frontend/api-client/`):

   ```sh
   npx ng-openapi-gen@1.0.5 -c ng-openapi-gen.json
   ```

## Tooling used to generate this snapshot

- Node 22.19.0, npm 10.9.3
- `ng-openapi-gen` 1.0.5
- Backend OpenAPI emitter: `Microsoft.Extensions.ApiDescription.Server` 10.0.10
  (build-time, `PrivateAssets=all`); document `v1`, OpenAPI 3.1.1.
