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

Frontend and Kubernetes are **not implemented yet**.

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

Start SQL Server and RabbitMQ:

```bash
docker compose up -d
```

Services:

| Service    | Purpose                                      | Port(s)              |
|------------|----------------------------------------------|----------------------|
| SQL Server | Application, decision, card, reward, audit DBs | `1433`           |
| RabbitMQ   | MassTransit messaging                        | `5672`, `15672` (UI) |

RabbitMQ management UI: [http://localhost:15672](http://localhost:15672) (default credentials: `guest` / `guest`).

Wait until containers are healthy:

```bash
docker compose ps
```

## Build and run services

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
docker-compose.yml
README.md
```

## Roadmap

Future phases will add:

- React micro frontends
- Kubernetes deployment manifests

## License

Portfolio / learning project.
