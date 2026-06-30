# TapPilot

**A portfolio microservices fintech demo** — SME credit applications, event-driven underwriting, virtual cards, cashback rewards, and an audit trail, built with .NET, React micro frontends, RabbitMQ, and Docker.

This is a **demo and learning platform**, not a real credit or lending product. It does not perform real underwriting, credit checks, or payment processing.

## Why I built this

I wanted a public project that demonstrates how I would structure a small-business fintech platform as a **Lead Software Engineer** candidate: bounded microservices, asynchronous workflows, idempotent consumers, separate data stores, and a frontend that can scale by product area — without pretending to be production-ready.

TapPilot is intentionally scoped to what I can run locally, explain in an interview, and evolve incrementally.

## What the system does

1. A business submits a **credit application** (company details, revenue, requested limit).
2. **DecisionEngineService** evaluates rule-based underwriting and publishes Approved, Rejected, or ManualReview.
3. On approval, **CardService** creates a **virtual card** (one per application).
4. The user can **simulate a card transaction**; **RewardsService** posts **1% cashback**.
5. **AuditService** records every integration event for a queryable timeline.

In this demo, `customerId` equals `applicationId` (one customer per approved application).

## Architecture overview

```mermaid
flowchart TB
    subgraph Frontend["Frontend (Module Federation)"]
        Shell["web-shell<br/>host + routing"]
        Onboarding["mfe-onboarding<br/>apply + status"]
        Spend["mfe-spend<br/>cards + rewards"]
        SharedUI["shared-ui<br/>components"]
        Shell --> Onboarding
        Shell --> Spend
        Onboarding --> SharedUI
        Spend --> SharedUI
    end

    subgraph Backend["Backend (.NET microservices)"]
        AppSvc["ApplicationService<br/>POST/GET applications"]
        Decision["DecisionEngineService<br/>underwriting worker"]
        CardSvc["CardService<br/>cards + transactions"]
        RewardsSvc["RewardsService<br/>cashback ledger"]
        AuditSvc["AuditService<br/>event timeline"]
    end

    subgraph Infra["Infrastructure"]
        SQL[(SQL Server<br/>one DB per service)]
        RMQ[(RabbitMQ<br/>MassTransit)]
    end

    Onboarding -->|HTTP| AppSvc
    Spend -->|HTTP| CardSvc
    Spend -->|HTTP| RewardsSvc
    Spend -->|HTTP| AppSvc

    AppSvc --> SQL
    Decision --> SQL
    CardSvc --> SQL
    RewardsSvc --> SQL
    AuditSvc --> SQL

    AppSvc <-->|events| RMQ
    Decision <-->|events| RMQ
    CardSvc <-->|events| RMQ
    RewardsSvc <-->|events| RMQ
    AuditSvc <-->|events| RMQ
```

See [docs/architecture.md](docs/architecture.md) for service boundaries, data ownership, and API reference.

## Tech stack

| Layer | Technologies |
|-------|--------------|
| Backend | C# / .NET 10, ASP.NET Core, EF Core, MassTransit |
| Messaging | RabbitMQ |
| Data | SQL Server (separate database per service) |
| Frontend | React, TypeScript, Vite, `@originjs/vite-plugin-federation` |
| Containers | Docker, Docker Compose, nginx (frontend static assets) |
| Orchestration | Plain Kubernetes manifests (local Colima/k3s) |
| Testing | xUnit (underwriting rules, idempotent consumers) |

## Current implemented scope

**Backend services**

| Service | Role |
|---------|------|
| `TapPilot.Contracts` | Shared DTOs and integration events |
| `TapPilot.ServiceDefaults` | Shared ASP.NET defaults and MassTransit setup |
| `TapPilot.ApplicationService` | Submit applications; consume decision events |
| `TapPilot.DecisionEngineService` | Rule-based underwriting worker |
| `TapPilot.CardService` | Virtual cards on approval; simulate transactions |
| `TapPilot.RewardsService` | 1% cashback on captured transactions |
| `TapPilot.AuditService` | Append-only audit timeline per application |

**Frontend**

| App | Role |
|-----|------|
| `web-shell` | Host layout, navigation, federated routing |
| `mfe-onboarding` | Application submission and status lookup |
| `mfe-spend` | Card lookup, transaction simulation, rewards ledger |
| `shared-ui` | Shared React components |

**Deployment**

- `docker-compose.yml` — full local stack
- `deploy/k8s/` — local Kubernetes manifests (Colima/k3s)

**Not implemented:** authentication, SupportService, `mfe-support`, Azure/AKS, Helm, CI/CD.

## How to demo

Fastest path: `docker compose up -d --build`, then open [http://localhost:5173](http://localhost:5173).

| Step | Where | What to do |
|------|-------|------------|
| 1. Apply for credit | **Apply** (`/apply`) | Submit with values that auto-approve: monthly revenue **30,000**, credit limit **5,000**, company age **24** months |
| 2. Wait for approval | **Application Status** (`/application-status`) | Paste the returned application ID; refresh after a few seconds — status should become **Approved** |
| 3. View card | **Spend & Rewards** (`/spend`) | Enter the application ID as customer ID → **Look up cards** |
| 4. Simulate transaction | Same page | Merchant **AWS**, amount **100.00**, currency **GBP** → **Simulate transaction** |
| 5. View cashback | Rewards ledger on same page | **Load rewards** — expect **1.00 GBP** (1% of 100) after a few seconds |
| 6. View audit timeline | AuditService API | No UI yet — use Swagger at [http://localhost:5002/swagger](http://localhost:5002/swagger) or `GET /audit/applications/{applicationId}` |

Underwriting rules and curl examples: [docs/event-flow.md](docs/event-flow.md).

## Quick start

Full runbook for all three modes: **[docs/running.md](docs/running.md)** (local dev, Docker Compose, Kubernetes).

### Docker Compose (recommended)

```bash
docker compose up -d --build
```

First startup may take a few minutes while SQL Server becomes healthy and services run migrations.

| Service | URL |
|---------|-----|
| Web shell | [http://localhost:5173](http://localhost:5173) |
| ApplicationService | [http://localhost:5001](http://localhost:5001) |
| AuditService | [http://localhost:5002](http://localhost:5002) |
| CardService | [http://localhost:5003](http://localhost:5003) |
| RewardsService | [http://localhost:5004](http://localhost:5004) |
| RabbitMQ UI | [http://localhost:15672](http://localhost:15672) (`guest` / `guest`) |

Details: [docs/running.md](docs/running.md#2-docker-compose-mode) · [docs/docker.md](docs/docker.md)

### Local development (.NET + npm)

**Prerequisites:** [.NET SDK 10](https://dotnet.microsoft.com/download), [Node.js 20+](https://nodejs.org/), Docker (for SQL Server and RabbitMQ).

```bash
# Infrastructure only
docker compose up -d sqlserver rabbitmq

# Backend (one terminal per service)
dotnet restore src/backend/TapPilot.sln
dotnet run --project src/backend/TapPilot.ApplicationService
dotnet run --project src/backend/TapPilot.DecisionEngineService
dotnet run --project src/backend/TapPilot.AuditService
dotnet run --project src/backend/TapPilot.CardService
dotnet run --project src/backend/TapPilot.RewardsService

# Frontend
cd src/frontend && npm install && npm run build --workspace=shared-ui
cp mfe-onboarding/.env.example mfe-onboarding/.env
cp mfe-spend/.env.example mfe-spend/.env
npm run dev:onboarding   # terminal 1 — wait for first build
npm run dev:spend        # terminal 2 — wait for first build
npm run dev:shell        # terminal 3
```

Details: [docs/running.md](docs/running.md#1-local-dev-mode) · [docs/micro-frontends.md](docs/micro-frontends.md)

### Local Kubernetes (Colima + k3s)

```bash
colima start --kubernetes --cpu 4 --memory 8
docker compose build
cp deploy/k8s/secrets.example.yaml deploy/k8s/secrets.yaml
kubectl apply -f deploy/k8s/namespace.yaml -f deploy/k8s/configmaps.yaml \
  -f deploy/k8s/secrets.yaml -f deploy/k8s/sqlserver.yaml -f deploy/k8s/rabbitmq.yaml \
  -f deploy/k8s/application-service.yaml -f deploy/k8s/decision-engine-service.yaml \
  -f deploy/k8s/card-service.yaml -f deploy/k8s/rewards-service.yaml \
  -f deploy/k8s/audit-service.yaml -f deploy/k8s/web-shell.yaml \
  -f deploy/k8s/mfe-onboarding.yaml -f deploy/k8s/mfe-spend.yaml -f deploy/k8s/ingress.yaml
kubectl port-forward -n tappilot svc/web-shell 5173:80
# Also port-forward MFE remotes and APIs — see docs/kubernetes.md
```

Details: [docs/running.md](docs/running.md#3-kubernetes-mode) · [docs/kubernetes.md](docs/kubernetes.md) · [deploy/k8s/README.md](deploy/k8s/README.md)

## Event flow

```mermaid
sequenceDiagram
    participant Client
    participant ApplicationService
    participant RabbitMQ
    participant DecisionEngine
    participant CardService
    participant RewardsService
    participant AuditService

    Client->>ApplicationService: POST /applications
    ApplicationService->>ApplicationService: Save (Submitted)
    ApplicationService->>RabbitMQ: ApplicationSubmitted
    RabbitMQ->>DecisionEngine: ApplicationSubmitted
    RabbitMQ->>AuditService: ApplicationSubmitted
    DecisionEngine->>DecisionEngine: Apply rules, save decision
    DecisionEngine->>RabbitMQ: ApplicationApproved / Rejected / ManualReview
    RabbitMQ->>ApplicationService: Decision event
    RabbitMQ->>AuditService: Decision event
    RabbitMQ->>CardService: ApplicationApproved
    ApplicationService->>ApplicationService: Update status
    CardService->>CardService: Create virtual card
    CardService->>RabbitMQ: CardCreated
    RabbitMQ->>AuditService: CardCreated
    Client->>CardService: POST /cards/{id}/transactions/simulate
    CardService->>RabbitMQ: TransactionCaptured
    RabbitMQ->>RewardsService: TransactionCaptured
    RabbitMQ->>AuditService: TransactionCaptured
    RewardsService->>RewardsService: Calculate 1% cashback
    RewardsService->>RabbitMQ: RewardPosted
    RabbitMQ->>AuditService: RewardPosted
```

Full event catalogue and rules: [docs/event-flow.md](docs/event-flow.md)

## Micro frontend overview

```mermaid
flowchart LR
    subgraph Browser
        Shell["web-shell :5173"]
    end

    subgraph Remotes["Federated remotes"]
        OB["mfe-onboarding :5174<br/>remoteEntry.js"]
        SP["mfe-spend :5175<br/>remoteEntry.js"]
    end

    Shell -->|"import onboarding/*"| OB
    Shell -->|"import spend/*"| SP

    OB --> AppAPI["ApplicationService :5001"]
    SP --> CardAPI["CardService :5003"]
    SP --> RewardsAPI["RewardsService :5004"]
```

| Route | Remote | Page |
|-------|--------|------|
| `/apply` | onboarding | Submit application |
| `/application-status` | onboarding | Look up status |
| `/spend` | spend | Cards, simulate spend, rewards |

Details: [docs/micro-frontends.md](docs/micro-frontends.md)

## Tests

```bash
dotnet test src/backend/TapPilot.sln
```

## Documentation

| Document | Contents |
|----------|----------|
| [docs/running.md](docs/running.md) | How to run: local dev, Docker Compose, Kubernetes |
| [docs/architecture.md](docs/architecture.md) | Service boundaries, databases, APIs |
| [docs/event-flow.md](docs/event-flow.md) | Events, underwriting rules, idempotency |
| [docs/micro-frontends.md](docs/micro-frontends.md) | Module federation setup and dev workflow |
| [docs/docker.md](docs/docker.md) | Docker Compose usage and troubleshooting |
| [docs/kubernetes.md](docs/kubernetes.md) | Local k8s deployment summary |
| [docs/interview-notes.md](docs/interview-notes.md) | Concise talking points for interviews |
| [docs/known-limitations.md](docs/known-limitations.md) | Honest scope and gaps |
| [adr/](adr/) | Architecture decision records |

## Known limitations

TapPilot is a portfolio demo, not production infrastructure. Highlights:

- No authentication or authorisation
- Rule-based underwriting only (no external credit bureaus)
- Simulated card transactions (no payment network)
- Frontend API and remote URLs are **build-time** configuration
- Audit timeline is API-only (no frontend page)
- Local dev credentials only; `ASPNETCORE_ENVIRONMENT=Development` in Docker Compose

Full list: [docs/known-limitations.md](docs/known-limitations.md)

## What I learned

- **MassTransit endpoint naming:** when multiple services consume the same event, each needs a distinct receive endpoint/queue — otherwise consumers compete for messages instead of each getting a copy.
- **Vite module federation:** `@originjs/vite-plugin-federation` emits `remoteEntry.js` at build time, so remotes need build/watch + preview in dev, not plain `vite dev`.
- **Docker frontend images:** API base URLs and federation remote URLs are baked in at image build — changing hostnames or ports requires rebuilding frontend images.
- **Eventual consistency:** the UI must tolerate short delays between submission, approval, card creation, and rewards.
- **Idempotency at the database:** check-before-insert plus unique constraints and handling `DbUpdateException` on concurrent retries.

## Future improvements

- Authentication and authorisation (OIDC)
- Support micro frontend and SupportService
- Runtime frontend configuration (env injection at container start)
- Outbox pattern and dead-letter monitoring
- Observability (OpenTelemetry, structured correlation IDs in logs)
- Helm charts and cloud deployment (if needed beyond local demo)
- CI/CD pipeline and automated integration tests

## License

Portfolio / learning project.
