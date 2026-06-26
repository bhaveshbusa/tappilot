# TapPilot

TapPilot is a portfolio project that demonstrates a small-business fintech platform using .NET, microservices, event-driven architecture, Kubernetes and React micro frontends.

The product scenario is inspired by SME finance platforms:

> Business application → automated decision → virtual card → spend → rewards → support → audit trail

This project is not a real lending product and does not perform real credit decisions. It is a technical learning and portfolio project.

---

## Why I built this

I built TapPilot to refresh and demonstrate:

- C# / .NET backend engineering
- Microservice decomposition
- Event-driven workflows
- MassTransit and brokered messaging
- SQL-backed service ownership
- Fintech-style auditability and idempotency
- React + TypeScript micro frontends
- Kubernetes deployment concepts

---

## Business flow

```text
1. SME submits application
2. ApplicationSubmitted event is published
3. DecisionEngine evaluates simple underwriting rules
4. Application is approved, rejected, or sent to manual review
5. Approved customers receive a virtual card
6. Transactions can be simulated
7. RewardsService posts 1% cashback
8. AuditService stores a timeline of important events
```

---

## Architecture

```text
React Shell
  ├── Onboarding Micro Frontend
  ├── Spend & Rewards Micro Frontend
  └── Support Micro Frontend

Backend Services
  ├── ApplicationService
  ├── DecisionEngineService
  ├── CardService
  ├── RewardsService
  ├── SupportService
  └── AuditService

Infrastructure
  ├── SQL Server
  ├── RabbitMQ
  ├── Docker
  └── Kubernetes manifests
```

---

## Tech stack

| Area | Technology |
|---|---|
| Backend | C#, ASP.NET Core |
| Data | SQL Server, EF Core |
| Messaging | MassTransit, RabbitMQ |
| Frontend | React, TypeScript, Vite |
| Micro frontends | Module federation |
| Containers | Docker |
| Orchestration | Kubernetes |
| Observability | Health checks, structured logs, optional OpenTelemetry |

---

## Services

### ApplicationService

Owns SME applications.

### DecisionEngineService

Applies simple underwriting rules and emits decision events.

### CardService

Creates virtual cards and captures simulated transactions.

### RewardsService

Calculates and stores cashback rewards.

### SupportService

Handles support tickets and customer timeline features.

### AuditService

Stores audit records for important domain events.

---

## Event flow

```text
ApplicationSubmitted
  -> ApplicationApproved / ApplicationRejected / ApplicationReferredForManualReview
  -> CardCreated
  -> TransactionCaptured
  -> RewardPosted
```

---

## Important engineering concepts demonstrated

## Service boundaries

Each service owns its own data and behaviour.

## Event-driven architecture

Services communicate through events rather than direct database access.

## Idempotency

Duplicate messages should not create duplicate decisions, cards or rewards.

## Auditability

Important domain events are recorded for traceability.

## Micro frontends

The frontend is split into independently owned apps loaded by a shell.

## Kubernetes

Each service can be deployed independently using Kubernetes manifests.

---

## Running locally

Start dependencies:

```bash
docker compose up -d
```

Run backend services:

```bash
dotnet run --project src/backend/TapPilot.ApplicationService
dotnet run --project src/backend/TapPilot.DecisionEngineService
dotnet run --project src/backend/TapPilot.AuditService
```

Run frontend:

```bash
cd src/frontend/web-shell
npm install
npm run dev
```

---

## Example application request

```bash
curl -X POST http://localhost:5001/applications \
  -H "Content-Type: application/json" \
  -d '{
    "companyName": "Acme Consulting Ltd",
    "companyNumber": "12345678",
    "monthlyRevenue": 30000,
    "requestedCreditLimit": 5000,
    "companyAgeMonths": 24
  }'
```

---

## Architecture trade-offs

In a real early-stage product, I would likely begin with a modular monolith and extract services only when team boundaries, deployment independence or scaling pressures justify it.

For this project, I deliberately used microservices to practise:

- Service ownership
- Event-driven workflows
- Message idempotency
- Independent deployment
- Kubernetes service deployment

---

## Limitations

- Demo underwriting rules only
- No real credit checks
- No real payment or card issuing integration
- No production authentication
- Simplified local infrastructure
- RabbitMQ used locally instead of Azure Service Bus in the first version

---

## Future improvements

- Azure Service Bus
- Azure SQL
- AKS deployment
- Authentication and authorization
- OpenTelemetry dashboards
- Contract testing
- Rule versioning
- Blue/green deployments
- CI/CD with GitHub Actions
