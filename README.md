# TapPilot

TapPilot is a public portfolio project that demonstrates a small-business fintech platform built with C# / .NET, ASP.NET Core APIs, SQL Server, and (in later phases) microservices, event-driven messaging, React micro frontends, and Kubernetes.

This is a **demo and learning platform**, not a real credit or lending product. It does not perform real underwriting, credit checks, or payment processing.

## Phase 1 scope

Phase 1 implements the initial backend foundation:

- `TapPilot.Contracts` — shared request/response contracts
- `TapPilot.ServiceDefaults` — shared ASP.NET Core defaults (health checks)
- `TapPilot.ApplicationService` — ASP.NET Core API with EF Core and SQL Server

Endpoints:

- `POST /applications` — submit a new SME application
- `GET /applications/{id}` — retrieve an application by id
- `GET /health` — service health check

Messaging, additional microservices, frontend, and Kubernetes are planned for later phases and are **not implemented yet**. RabbitMQ is included in `docker-compose.yml` so it is ready for Phase 2.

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

| Service    | Purpose                          | Port(s)              |
|------------|----------------------------------|----------------------|
| SQL Server | ApplicationService database      | `1433`               |
| RabbitMQ   | Reserved for Phase 2 messaging   | `5672`, `15672` (UI) |

RabbitMQ management UI: [http://localhost:15672](http://localhost:15672) (default credentials: `guest` / `guest`).

Wait until SQL Server is healthy before running the API:

```bash
docker compose ps
```

## Build and run the API

Build the solution:

```bash
dotnet build src/backend/TapPilot.sln
```

Run ApplicationService:

```bash
dotnet run --project src/backend/TapPilot.ApplicationService
```

The API listens on [http://localhost:5001](http://localhost:5001).

Swagger UI (Development): [http://localhost:5001/swagger](http://localhost:5001/swagger)

On startup, EF Core applies database migrations automatically.

## Example requests

Submit an application:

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

Get an application by id:

```bash
curl http://localhost:5001/applications/3fa85f64-5717-4562-b3fc-2c963f66afa6
```

Health check:

```bash
curl http://localhost:5001/health
```

## Solution structure

```text
src/backend/
  TapPilot.sln
  TapPilot.Contracts/
  TapPilot.ServiceDefaults/
  TapPilot.ApplicationService/
docker-compose.yml
README.md
```

## Roadmap

Future phases will add:

- MassTransit / RabbitMQ event publishing
- DecisionEngine, Card, Rewards, Support, and Audit services
- React micro frontends
- Kubernetes deployment manifests

## License

Portfolio / learning project.
