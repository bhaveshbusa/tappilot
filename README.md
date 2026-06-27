# TapPilot

TapPilot is a public portfolio project that demonstrates a small-business fintech platform built with C# / .NET, ASP.NET Core APIs, SQL Server, RabbitMQ, and MassTransit.

This is a **demo and learning platform**, not a real credit or lending product. It does not perform real underwriting, credit checks, or payment processing.

## Phase 3 scope

Phase 3 adds virtual card creation and cashback rewards on top of event-driven underwriting:

- `TapPilot.Contracts` — shared contracts and integration events
- `TapPilot.ServiceDefaults` — shared ASP.NET Core defaults and MassTransit setup
- `TapPilot.ApplicationService` — submit applications and track status updates
- `TapPilot.DecisionEngineService` — consume submissions, apply rules, publish decisions
- `TapPilot.CardService` — create virtual cards on approval, simulate transactions
- `TapPilot.RewardsService` — calculate 1% cashback on captured transactions
- `TapPilot.AuditService` — record and query the event timeline per application

Endpoints:

| Service | Endpoint | Purpose |
|---------|----------|---------|
| ApplicationService | `POST /applications` | Submit a new SME application |
| ApplicationService | `GET /applications/{id}` | Retrieve an application by id |
| CardService | `GET /customers/{customerId}/cards` | List cards for a customer |
| CardService | `POST /cards/{cardId}/transactions/simulate` | Simulate a card transaction |
| RewardsService | `GET /customers/{customerId}/rewards` | List cashback rewards for a customer |
| AuditService | `GET /audit/applications/{applicationId}` | Audit timeline for an application |
| All APIs | `GET /health` | Service health check |

In this demo, `customerId` is the same as `applicationId` (one customer per approved application).

## Phase 4A scope

Phase 4A adds a minimal React micro-frontend setup for onboarding:

- `web-shell` — host application with layout, navigation, and routing
- `mfe-onboarding` — remote micro frontend for application submission and status lookup
- `shared-ui` — reusable UI components shared by the shell and onboarding MFE

The shell loads onboarding pages via Vite module federation. Kubernetes and authentication are not implemented yet.

## Phase 4B scope

Phase 4B adds the Spend & Rewards micro frontend:

- `mfe-spend` — remote micro frontend for card lookup, transaction simulation, and rewards ledger
- `web-shell` — loads both onboarding and spend remotes; navigation includes Spend & Rewards (`/spend`)

See [docs/micro-frontends.md](docs/micro-frontends.md) for architecture details.

## Phase 5A scope

Phase 5A dockerises all backend services and frontend apps so the full system can run from Docker Compose:

- Dockerfiles for ApplicationService, DecisionEngineService, CardService, RewardsService, and AuditService
- Dockerfiles for web-shell, mfe-onboarding, and mfe-spend (nginx-served static builds)
- `docker-compose.yml` runs SQL Server, RabbitMQ, all backend services, and all frontend apps together

Azure deployment and authentication are not implemented yet.

## Phase 5B scope

Phase 5B adds plain Kubernetes manifests under `deploy/k8s/` for running the full stack on **local Colima/k3s**:

- Namespace, ConfigMap, and secrets example for local dev credentials
- SQL Server and RabbitMQ Deployments (ClusterIP; ephemeral `emptyDir` data)
- Deployments and Services for all backend APIs, the decision worker, and frontend apps
- Traefik Ingress for optional localhost access (port-forward is recommended for frontends)

See [deploy/k8s/README.md](deploy/k8s/README.md) for build, apply, and troubleshooting steps.

Helm, Azure/AKS, and CI/CD are not implemented yet.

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
    Client->>CardService: GET /customers/{id}/cards
    Client->>RewardsService: GET /customers/{id}/rewards
    Client->>AuditService: GET /audit/applications/{id}
```

### Underwriting rules

DecisionEngineService evaluates each submission:

| Outcome | Rule |
|---------|------|
| **Approved** | Monthly revenue ≥ 20,000 **and** requested credit limit ≤ 25% of monthly revenue **and** company age ≥ 18 months |
| **Rejected** | Monthly revenue < 5,000 **or** company age < 6 months |
| **ManualReview** | Everything else |

Duplicate `ApplicationSubmitted` messages for the same application id are ignored (one decision per application).

### Card and rewards rules

- One virtual card is created per approved application (duplicate `ApplicationApproved` messages are ignored).
- Cashback is calculated at **1%** of the transaction amount.
- One reward ledger entry is created per transaction (duplicate `TransactionCaptured` messages are ignored).

## Prerequisites

- [.NET SDK 10.0](https://dotnet.microsoft.com/download) (this repo targets **.NET 10**)
- [Node.js 20+](https://nodejs.org/) and npm for the frontend
- [Docker](https://www.docker.com/) for local SQL Server and RabbitMQ

Verify your SDK:

```bash
dotnet --version
```

## Setup

Clone the repository and restore dependencies:

```bash
git clone <your-repo-url>
cd tappilot
dotnet restore src/backend/TapPilot.sln
```

## Start local infrastructure

For the **local .NET + npm dev workflow**, start only SQL Server and RabbitMQ:

```bash
docker compose up -d sqlserver rabbitmq
```

Services:

| Service    | Purpose                                      | Port(s)              |
|------------|----------------------------------------------|----------------------|
| SQL Server | Application, decision, card, reward, audit DBs | `1433`           |
| RabbitMQ   | MassTransit messaging                        | `5672`, `15672` (UI) |

RabbitMQ management UI: [http://localhost:15672](http://localhost:15672) (default credentials: `guest` / `guest`).

> **Security note:** The SQL Server SA password (`YourStrong!Passw0rd`) and RabbitMQ `guest` credentials are for **local development only**. Do not use them in production.

Wait until containers are healthy:

```bash
docker compose ps
```

## Run with Docker Compose (full stack)

To run the entire TapPilot stack in containers (backend APIs, frontend shell, and MFE remotes):

```bash
docker compose up -d --build
```

This builds and starts all services. First startup may take a few minutes while SQL Server becomes healthy and backend services run database migrations.

| Service | URL | Purpose |
|---------|-----|---------|
| web-shell | [http://localhost:5173](http://localhost:5173) | Host app with federated routes |
| mfe-onboarding | [http://localhost:5174](http://localhost:5174) | Onboarding remote (standalone) |
| mfe-spend | [http://localhost:5175](http://localhost:5175) | Spend remote (standalone) |
| ApplicationService | [http://localhost:5001](http://localhost:5001) | Applications API |
| AuditService | [http://localhost:5002](http://localhost:5002) | Audit API |
| CardService | [http://localhost:5003](http://localhost:5003) | Cards and transactions API |
| RewardsService | [http://localhost:5004](http://localhost:5004) | Rewards API |
| RabbitMQ UI | [http://localhost:15672](http://localhost:15672) | Message broker management |

Swagger UI (Development):

- ApplicationService: [http://localhost:5001/swagger](http://localhost:5001/swagger)
- AuditService: [http://localhost:5002/swagger](http://localhost:5002/swagger)
- CardService: [http://localhost:5003/swagger](http://localhost:5003/swagger)
- RewardsService: [http://localhost:5004/swagger](http://localhost:5004/swagger)

DecisionEngineService runs as a background worker (no HTTP port).

### Rebuild Docker images

Rebuild all images after code changes:

```bash
docker compose build
```

Rebuild and restart a single service:

```bash
docker compose build application-service
docker compose up -d application-service
```

Force a clean rebuild (no cache):

```bash
docker compose build --no-cache
```

### Docker debugging commands

Check container status:

```bash
docker compose ps
```

Follow logs for one service:

```bash
docker compose logs -f web-shell
docker compose logs -f application-service
docker compose logs -f decision-engine-service
```

Stop and remove containers (keeps volumes):

```bash
docker compose down
```

Stop and remove containers **and** volumes (fresh databases):

```bash
docker compose down -v
```

### Docker networking notes

- Backend services connect to SQL Server and RabbitMQ using Docker Compose service names (`sqlserver`, `rabbitmq`), not `localhost`.
- Frontend apps call backend APIs using browser-reachable URLs baked in at image build time (defaults: `http://localhost:5001`–`5004`).
- Module federation remote entry URLs are also browser-reachable (`http://localhost:5174/assets/remoteEntry.js`, `http://localhost:5175/assets/remoteEntry.js`).
- Local non-Docker dev (`npm run dev:shell`, etc.) is unchanged — use `.env` files as before.

## Run with local Kubernetes (Colima + k3s)

Phase 5B manifests deploy the same TapPilot stack to a local k3s cluster. This is a **learning setup**, not production infrastructure.

**Quick start** (details in [deploy/k8s/README.md](deploy/k8s/README.md)):

```bash
# Colima with k3s
colima start --kubernetes --cpu 4 --memory 8

# Build images (same as Docker Compose — k3s uses them directly with Colima Docker runtime)
docker compose build

# Verify images are visible inside Colima (optional)
colima ssh -- docker images | grep tappilot

# Secrets + manifests (apply secrets.yaml, not secrets.example.yaml)
cp deploy/k8s/secrets.example.yaml deploy/k8s/secrets.yaml
kubectl apply -f deploy/k8s/namespace.yaml \
  -f deploy/k8s/configmaps.yaml \
  -f deploy/k8s/secrets.yaml \
  -f deploy/k8s/sqlserver.yaml \
  -f deploy/k8s/rabbitmq.yaml \
  -f deploy/k8s/application-service.yaml \
  -f deploy/k8s/decision-engine-service.yaml \
  -f deploy/k8s/card-service.yaml \
  -f deploy/k8s/rewards-service.yaml \
  -f deploy/k8s/audit-service.yaml \
  -f deploy/k8s/web-shell.yaml \
  -f deploy/k8s/mfe-onboarding.yaml \
  -f deploy/k8s/mfe-spend.yaml \
  -f deploy/k8s/ingress.yaml

# Status
kubectl get pods -n tappilot

# Recommended access: port-forward (matches baked-in frontend URLs)
kubectl port-forward -n tappilot svc/web-shell 5173:80
kubectl port-forward -n tappilot svc/mfe-onboarding 5174:80
kubectl port-forward -n tappilot svc/mfe-spend 5175:80
kubectl port-forward -n tappilot svc/application-service 5001:8080
kubectl port-forward -n tappilot svc/audit-service 5002:8080
kubectl port-forward -n tappilot svc/card-service 5003:8080
kubectl port-forward -n tappilot svc/rewards-service 5004:8080
```

Open [http://localhost:5173](http://localhost:5173) after port-forwards are running.

Clean up: `kubectl delete namespace tappilot`

### Kubernetes limitations

- With Colima’s default **Docker runtime**, locally built images are shared with k3s automatically — no `k3s ctr import` step.
- Frontend API and module-federation URLs are still **build-time** settings — port-forward ports `5173`–`5175` and `5001`–`5004` match the default image build args.
- SQL Server and RabbitMQ use **ephemeral** `emptyDir` volumes in Kubernetes manifests.
- Ingress on `localhost` is optional; Colima/k3s Traefik may need an extra port-forward. Module federation remotes are unreliable through ingress without rebuilding frontend images.
- `DecisionEngineService` has no HTTP health probes in Kubernetes yet.

## Build and run services (local .NET)

Build the solution:

```bash
dotnet build src/backend/TapPilot.sln
```

Run all five Phase 3 services (each in its own terminal):

```bash
dotnet run --project src/backend/TapPilot.ApplicationService
dotnet run --project src/backend/TapPilot.DecisionEngineService
dotnet run --project src/backend/TapPilot.AuditService
dotnet run --project src/backend/TapPilot.CardService
dotnet run --project src/backend/TapPilot.RewardsService
```

| Service | URL |
|---------|-----|
| ApplicationService | [http://localhost:5001](http://localhost:5001) |
| AuditService | [http://localhost:5002](http://localhost:5002) |
| CardService | [http://localhost:5003](http://localhost:5003) |
| RewardsService | [http://localhost:5004](http://localhost:5004) |
| DecisionEngineService | Worker (no HTTP port) |

Swagger UI (Development):

- ApplicationService: [http://localhost:5001/swagger](http://localhost:5001/swagger)
- AuditService: [http://localhost:5002/swagger](http://localhost:5002/swagger)
- CardService: [http://localhost:5003/swagger](http://localhost:5003/swagger)
- RewardsService: [http://localhost:5004/swagger](http://localhost:5004/swagger)

On startup, each service creates or migrates its database automatically.

## Run frontend (Phase 4A / 4B)

Install frontend dependencies (from the repo root):

```bash
cd src/frontend
npm install
npm run build --workspace=shared-ui
```

Configure environment files:

```bash
cp mfe-onboarding/.env.example mfe-onboarding/.env
cp mfe-spend/.env.example mfe-spend/.env
```

Default backend URLs:

- Onboarding → ApplicationService: `http://localhost:5001`
- Spend → CardService: `http://localhost:5003`, RewardsService: `http://localhost:5004`

Start remotes and the web shell in separate terminals. Remotes must be running before shell routes load:

```bash
# Terminal 1 — onboarding remote (port 5174)
npm run dev:onboarding

# Terminal 2 — spend remote (port 5175)
npm run dev:spend

# Terminal 3 — web shell host (port 5173)
npm run dev:shell
```

Remotes use **build/watch + preview** — `@originjs/vite-plugin-federation` only generates `remoteEntry.js` at build time. Wait for each remote's first build to finish before opening shell routes. The shell can use the normal Vite dev server.

| App | URL | Purpose |
|-----|-----|---------|
| web-shell | [http://localhost:5173](http://localhost:5173) | Home, navigation, federated routes |
| web-shell | [http://localhost:5173/apply](http://localhost:5173/apply) | Submit an application |
| web-shell | [http://localhost:5173/application-status](http://localhost:5173/application-status) | Look up application status |
| web-shell | [http://localhost:5173/spend](http://localhost:5173/spend) | Cards, simulate spend, rewards ledger |
| mfe-onboarding (standalone) | [http://localhost:5174](http://localhost:5174) | Dev/preview onboarding MFE directly |
| mfe-spend (standalone) | [http://localhost:5175](http://localhost:5175) | Dev/preview spend MFE directly |

For status updates after submission, ApplicationService and DecisionEngineService must be running. For cards and rewards, CardService and RewardsService must also be running.

Build all frontend apps:

```bash
cd src/frontend
npm run build
```

### Frontend troubleshooting

| Issue | What to check |
|-------|----------------|
| Remote not loading | Use `npm run dev:onboarding` / `npm run dev:spend` (not plain `vite dev`). Wait for the initial build, then verify remote entry URLs return JavaScript, not HTML: [5174/assets/remoteEntry.js](http://localhost:5174/assets/remoteEntry.js), [5175/assets/remoteEntry.js](http://localhost:5175/assets/remoteEntry.js). Refresh the shell page. |
| Backend URL not configured | Copy each MFE's `.env.example` to `.env`. Restart the affected dev server. |
| CORS errors | ApplicationService, CardService, and RewardsService allow origins `http://localhost:5173`, `5174`, and `5175`. Restart backend services after pulling frontend changes. |
| Status stays `Submitted` | Start DecisionEngineService so underwriting events are processed. |
| No cards or rewards | Ensure the application was approved and CardService / RewardsService are running. Wait a few seconds after approval or transaction simulation for event processing. |

## Run tests

```bash
dotnet test src/backend/TapPilot.sln
```

## Example requests

### Submit an application (auto-approve)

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

Example response:

```json
{
  "applicationId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "status": "Submitted"
}
```

Save the `applicationId` from the response — it is also the `customerId` for card and rewards queries.

### Check application status

After a few seconds (DecisionEngine processes the event):

```bash
curl http://localhost:5001/applications/3fa85f64-5717-4562-b3fc-2c963f66afa6
```

Expected status: `Approved`, `Rejected`, or `ManualReview`.

### Retrieve card (after approval)

Wait a few seconds for CardService to process `ApplicationApproved`, then:

```bash
curl http://localhost:5003/customers/3fa85f64-5717-4562-b3fc-2c963f66afa6/cards
```

Save the card `id` from the response for the transaction step.

### Simulate a transaction

```bash
curl -X POST http://localhost:5003/cards/3fa85f64-5717-4562-b3fc-2c963f66afa6/transactions/simulate \
  -H "Content-Type: application/json" \
  -d '{
    "merchantName": "AWS",
    "amount": 100.00,
    "currency": "GBP"
  }'
```

### Retrieve rewards

After a few seconds (RewardsService processes `TransactionCaptured`):

```bash
curl http://localhost:5004/customers/3fa85f64-5717-4562-b3fc-2c963f66afa6/rewards
```

Expected reward amount: `1.00` GBP (1% of 100.00).

### View audit timeline

```bash
curl http://localhost:5002/audit/applications/3fa85f64-5717-4562-b3fc-2c963f66afa6
```

Returns an ordered list of events (`ApplicationSubmitted`, decision event, `CardCreated`, `TransactionCaptured`, `RewardPosted` for an approved application with a simulated transaction).

### Submit for manual review

```bash
curl -X POST http://localhost:5001/applications \
  -H "Content-Type: application/json" \
  -d '{
    "companyName": "Beta Traders Ltd",
    "companyNumber": "87654321",
    "monthlyRevenue": 10000,
    "requestedCreditLimit": 2000,
    "companyAgeMonths": 12
  }'
```

### Submit for rejection

```bash
curl -X POST http://localhost:5001/applications \
  -H "Content-Type: application/json" \
  -d '{
    "companyName": "Startup Co",
    "companyNumber": "11111111",
    "monthlyRevenue": 3000,
    "requestedCreditLimit": 500,
    "companyAgeMonths": 24
  }'
```

### Health checks

```bash
curl http://localhost:5001/health
curl http://localhost:5002/health
curl http://localhost:5003/health
curl http://localhost:5004/health
```

## Solution structure

```text
src/backend/
  TapPilot.sln
  TapPilot.Contracts/
    Events/
  TapPilot.ServiceDefaults/
  TapPilot.ApplicationService/
  TapPilot.DecisionEngineService/
  TapPilot.CardService/
  TapPilot.RewardsService/
  TapPilot.AuditService/
  TapPilot.DecisionEngineService.Tests/
  TapPilot.CardService.Tests/
  TapPilot.RewardsService.Tests/
src/frontend/
  package.json
  shared-ui/
  mfe-onboarding/
  mfe-spend/
  web-shell/
docs/
  micro-frontends.md
docker-compose.yml
.dockerignore
deploy/k8s/
src/backend/*/Dockerfile
src/frontend/*/Dockerfile
README.md
```

## Roadmap

Future phases will add:

- `mfe-support` and additional micro frontends
- Helm charts and Azure/AKS deployment


## Known limitations of the Docker setup

This Docker Compose setup is intended for local development and portfolio demonstration only.

- Frontend configuration is currently build-time configuration. API base URLs and micro-frontend remote URLs are injected during the Vite build, so changing hostnames or ports requires rebuilding the frontend images.
- Worker services such as `DecisionEngineService` do not yet expose HTTP health endpoints. Docker Compose checks infrastructure health, but deeper worker health checks would be needed for Kubernetes/production.
- The Docker stack and local development stack use the same default ports, so they should not be run at the same time.
- SQL Server and RabbitMQ credentials are local development credentials only.
- CORS is configured for local frontend origins only.
- APIs run with `ASPNETCORE_ENVIRONMENT=Development` in Docker Compose so Swagger remains available for debugging.

## License

Portfolio / learning project.
