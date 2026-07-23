# Vitae — Infrastructure

Infrastructure as code and deployment configuration.

**Placeholder.** Empty for now — infrastructure is defined in a later iteration.

## Planned (later)

- AWS App Runner (or ECS Fargate — see the iteration 1 open questions) for the
  API and SSR frontend.
- CloudFront + Route 53 for delivery and DNS (Vitae ships on a **subdomain**;
  the existing `carlostangarife.com` apex site must not be touched).
- RDS PostgreSQL (with pgvector once the AI context lands).
- Secrets Manager + IAM for configuration and access.
- CloudWatch for observability.
- Docker images built and deployed via GitHub Actions.
