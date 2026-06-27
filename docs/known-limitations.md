# Known limitations

TapPilot is a **portfolio and learning project**. This document lists gaps intentionally left out or simplified so claims stay honest.

## Product and business logic

| Limitation | Detail |
|------------|--------|
| Not a real fintech product | No real underwriting, credit checks, KYC, or regulatory compliance |
| Rule-based decisions only | Simple revenue/age/limit thresholds — no ML or external bureaus |
| Simulated payments | Card transactions are API simulations, not payment network integration |
| One customer per application | `customerId` equals `applicationId` |
| Manual review is terminal | No workflow to resolve ManualReview applications |
| No Support area | SupportService and `mfe-support` are not implemented |

## Security and identity

| Limitation | Detail |
|------------|--------|
| No authentication | All APIs are open; no user sessions or JWT |
| No authorisation | Any caller can access any application/customer ID |
| Local credentials only | SQL Server SA password and RabbitMQ `guest` are dev defaults |
| CORS restricted to localhost | Origins `5173`, `5174`, `5175` only |

## Frontend

| Limitation | Detail |
|------------|--------|
| Build-time configuration | API URLs and federation remote URLs are Vite env vars baked into bundles |
| Rebuild required for URL changes | Docker/k8s hostname or port changes need frontend image rebuild |
| Federation dev workflow | Remotes require build/watch + preview, not plain `vite dev` |
| No audit UI | Audit timeline is API/Swagger only — no frontend page |
| No error monitoring | No Sentry or similar |

## Backend and data

| Limitation | Detail |
|------------|--------|
| Eventual consistency | Status, cards, and rewards appear after async processing delays |
| Mixed migration strategy | ApplicationService uses migrations; others use `EnsureCreated` |
| No outbox pattern | Events published directly — risk of dual-write inconsistency in failure scenarios |
| No saga/compensation | No rollback if downstream steps fail mid-flow |
| DecisionEngine has no HTTP health | Worker cannot be HTTP-probed in Kubernetes |

## Infrastructure and deployment

| Limitation | Detail |
|------------|--------|
| Local/demo only | Docker Compose and k8s manifests are not production-hardened |
| Ephemeral k8s storage | SQL Server and RabbitMQ data lost on pod restart in k8s |
| Single replica | No horizontal scaling configuration |
| No CI/CD | Manual build and deploy |
| No Helm / Azure / AKS | Plain YAML only; cloud deployment not implemented |
| Development mode in Docker | `ASPNETCORE_ENVIRONMENT=Development` enables Swagger |
| Port conflicts | Docker full stack and local dev cannot share the same ports |

## Testing

| Limitation | Detail |
|------------|--------|
| Unit tests only | Underwriting rules and idempotent consumers — no end-to-end integration tests |
| No frontend tests | No Playwright/Cypress suite |
| No load testing | Throughput and latency not characterised |

## What is intentionally in scope

Despite the limitations above, TapPilot **does** demonstrate:

- Microservice boundaries with separate databases
- Event-driven workflow with MassTransit and RabbitMQ
- Idempotent consumers with tests
- React micro frontends with module federation
- Full-stack Docker Compose and local Kubernetes deployment
- Audit trail of integration events

For interview talking points, see [interview-notes.md](interview-notes.md).
