# Docker

TapPilot can run entirely in Docker Compose — SQL Server, RabbitMQ, all backend services, and all frontend apps.

This setup is for **local development and portfolio demonstration only**.

## Quick start

From the repository root:

```bash
docker compose up -d --build
```

First startup may take a few minutes while SQL Server becomes healthy and backend services run database migrations.

## Service URLs

| Service | URL | Notes |
|---------|-----|-------|
| web-shell | [http://localhost:5173](http://localhost:5173) | Host app |
| mfe-onboarding | [http://localhost:5174](http://localhost:5174) | Standalone remote |
| mfe-spend | [http://localhost:5175](http://localhost:5175) | Standalone remote |
| ApplicationService | [http://localhost:5001](http://localhost:5001) | Swagger in Development |
| AuditService | [http://localhost:5002](http://localhost:5002) | Swagger in Development |
| CardService | [http://localhost:5003](http://localhost:5003) | Swagger in Development |
| RewardsService | [http://localhost:5004](http://localhost:5004) | Swagger in Development |
| RabbitMQ UI | [http://localhost:15672](http://localhost:15672) | `guest` / `guest` |

DecisionEngineService runs as a background worker with no HTTP port.

## Infrastructure only

For the local .NET + npm dev workflow, start only SQL Server and RabbitMQ:

```bash
docker compose up -d sqlserver rabbitmq
```

Wait until healthy:

```bash
docker compose ps
```

## Build and rebuild

Rebuild all images:

```bash
docker compose build
```

Rebuild one service:

```bash
docker compose build application-service
docker compose up -d application-service
```

Clean rebuild:

```bash
docker compose build --no-cache
```

## Debugging

```bash
docker compose ps
docker compose logs -f web-shell
docker compose logs -f application-service
docker compose logs -f decision-engine-service
```

Stop containers (keep volumes):

```bash
docker compose down
```

Stop and wipe databases:

```bash
docker compose down -v
```

## Networking

- Backend services connect to `sqlserver` and `rabbitmq` using Docker Compose **service names**, not `localhost`.
- The browser connects to published host ports (`5173`, `5001`, etc.).
- Frontend images bake in browser-reachable URLs at **build time** (see below).

## Build-time frontend configuration

Frontend Dockerfiles accept build args for API and federation URLs:

| Image | Build args |
|-------|------------|
| `web-shell` | `VITE_ONBOARDING_REMOTE`, `VITE_SPEND_REMOTE` |
| `mfe-onboarding` | `VITE_API_BASE_URL` |
| `mfe-spend` | `VITE_CARD_API_BASE_URL`, `VITE_REWARDS_API_BASE_URL`, `VITE_APPLICATION_API_BASE_URL` |

Defaults target `localhost` ports matching Docker Compose port mappings. Changing hostnames or ports requires **rebuilding** frontend images — there is no runtime env injection for Vite bundles in this demo.

## Security note

SQL Server SA password (`YourStrong!Passw0rd`) and RabbitMQ `guest` credentials are **local development only**. Docker Compose sets `ASPNETCORE_ENVIRONMENT=Development` so Swagger remains available.

## Port conflict

Docker Compose and local dev mode use the same default ports. Do not run both full stacks simultaneously.

## Related

- [Running TapPilot](running.md) — all three run modes in one place
- [Kubernetes](kubernetes.md) — same images deployed to local k3s
- [Known limitations](known-limitations.md) — full gap list
