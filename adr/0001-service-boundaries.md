# ADR 0001 — Service Boundaries

## Status

Accepted

## Context

TapPilot models an SME fintech platform with multiple business capabilities:

- Application intake
- Decisioning
- Cards
- Rewards
- Audit

For a real early-stage product, a modular monolith might be simpler and faster.

For this portfolio project, microservices are used deliberately to practise distributed system patterns.

## Decision

Split the backend into capability-oriented services:

- ApplicationService
- DecisionEngineService
- CardService
- RewardsService
- AuditService

Each service owns its own data and does not directly access another service's database.

**Out of scope (future):** SupportService was considered in early planning but is not implemented.

## Consequences

Positive:

- Clear ownership boundaries
- Independent deployment model
- Useful for practising messaging and Kubernetes
- Good interview discussion material

Negative:

- More operational complexity
- Eventual consistency
- More local development setup
- More boilerplate than a modular monolith

## Implementation notes

All five services listed above are implemented with separate SQL Server databases. Shared code lives in `TapPilot.Contracts` and `TapPilot.ServiceDefaults` only — not as deployable services.
