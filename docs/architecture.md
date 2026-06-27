# Architecture

TapPilot models a small-business fintech platform as **capability-oriented microservices**. Each backend service owns its data and communicates with others through **integration events** over RabbitMQ (MassTransit).

This document describes what is implemented today — not a target production architecture.

## System diagram

```mermaid
flowchart TB
    subgraph Clients
        Browser["Browser"]
    end

    subgraph Frontend
        Shell[web-shell]
        MFE1[mfe-onboarding]
        MFE2[mfe-spend]
        Shell --> MFE1
        Shell --> MFE2
    end

    subgraph Services
        APP[ApplicationService]
        DEC[DecisionEngineService]
        CARD[CardService]
        REW[RewardsService]
        AUD[AuditService]
    end

    subgraph Data
        DB1[(TapPilotApplications)]
        DB2[(TapPilotDecisions)]
        DB3[(TapPilotCards)]
        DB4[(TapPilotRewards)]
        DB5[(TapPilotAudit)]
    end

    RMQ[(RabbitMQ)]

    Browser --> Shell
    MFE1 --> APP
    MFE2 --> CARD
    MFE2 --> REW
    MFE2 --> APP

    APP --> DB1
    DEC --> DB2
    CARD --> DB3
    REW --> DB4
    AUD --> DB5

    APP <--> RMQ
    DEC <--> RMQ
    CARD <--> RMQ
    REW <--> RMQ
    AUD <--> RMQ
```

## Service responsibilities

| Service | Type | Database | Responsibility |
|---------|------|----------|----------------|
| ApplicationService | HTTP API | `TapPilotApplications` | Accept applications; publish `ApplicationSubmitted`; update status from decision events |
| DecisionEngineService | Worker | `TapPilotDecisions` | Consume submissions; apply underwriting rules; publish decision events |
| CardService | HTTP API | `TapPilotCards` | Create virtual card on approval; simulate transactions; publish `TransactionCaptured` |
| RewardsService | HTTP API | `TapPilotRewards` | Calculate 1% cashback; publish `RewardPosted` |
| AuditService | HTTP API | `TapPilotAudit` | Append-only audit log for all integration events |

**Shared libraries (not deployable services):**

- `TapPilot.Contracts` — request/response DTOs and integration event types
- `TapPilot.ServiceDefaults` — health checks, MassTransit/RabbitMQ registration

## Data ownership

Each service has its own SQL Server database. No service reads or writes another service's tables directly.

| Service | Key entities |
|---------|--------------|
| ApplicationService | `Application` (status, company details) |
| DecisionEngineService | `Decision` (outcome, reason, one per application) |
| CardService | `Card`, `Transaction` |
| RewardsService | `Reward` (one per transaction) |
| AuditService | `AuditEvent` (event type + JSON payload) |

EF Core migrations run on startup for ApplicationService; other services use `EnsureCreated` for simplicity in this demo.

## HTTP API surface

| Service | Endpoint | Purpose |
|---------|----------|---------|
| ApplicationService | `POST /applications` | Submit application |
| ApplicationService | `GET /applications/{id}` | Get application and status |
| CardService | `GET /customers/{customerId}/cards` | List cards |
| CardService | `POST /cards/{cardId}/transactions/simulate` | Simulate spend |
| RewardsService | `GET /customers/{customerId}/rewards` | List cashback entries |
| AuditService | `GET /audit/applications/{applicationId}` | Ordered event timeline |
| All HTTP APIs | `GET /health` | Health check (includes DB check) |

DecisionEngineService has **no HTTP port** — it is a background worker only.

Swagger UI is available in Development for all HTTP APIs.

## Cross-cutting concerns

| Concern | Implementation |
|---------|----------------|
| Messaging | MassTransit over RabbitMQ; shared setup in `TapPilot.ServiceDefaults` |
| Health | ASP.NET health checks with EF Core database checks |
| CORS | ApplicationService, CardService, RewardsService allow `localhost:5173–5175` |
| Correlation | Events carry `CorrelationId`; audit records use it |

## Solution layout

```text
src/backend/
  TapPilot.sln
  TapPilot.Contracts/
  TapPilot.ServiceDefaults/
  TapPilot.ApplicationService/
  TapPilot.DecisionEngineService/
  TapPilot.CardService/
  TapPilot.RewardsService/
  TapPilot.AuditService/
  *.Tests/
src/frontend/
  web-shell/
  mfe-onboarding/
  mfe-spend/
  shared-ui/
deploy/k8s/
docker-compose.yml
adr/
docs/
```

## Related documents

- [Event flow](event-flow.md) — integration events and underwriting rules
- [Micro frontends](micro-frontends.md) — shell + remotes composition
- [ADR 0001 — Service boundaries](../adr/0001-service-boundaries.md)
- [ADR 0002 — Event-driven architecture](../adr/0002-event-driven-architecture.md)
