# Running TapPilot

TapPilot can run in three ways. Pick one mode — they share the same default ports, so **do not run two full stacks at the same time**.

| Mode | Best for | Infra | App processes |
|------|----------|-------|---------------|
| [Local dev](#1-local-dev-mode) | Backend or frontend work with hot reload | Docker Compose (SQL + RabbitMQ only) | `dotnet run` + `npm run dev` on the host |
| [Docker Compose](#2-docker-compose-mode) | Fastest full-stack demo | Docker Compose (everything) | Containers |
| [Kubernetes](#3-kubernetes-mode) | Local k8s learning (Colima + k3s) | Cluster manifests | Pods |

## Service URLs (all modes)

These ports are the same across modes when configured with defaults:

| Service | URL | Notes |
|---------|-----|-------|
| web-shell | [http://localhost:5173](http://localhost:5173) | Host app — start here |
| mfe-onboarding | [http://localhost:5174](http://localhost:5174) | Federated remote (standalone OK) |
| mfe-spend | [http://localhost:5175](http://localhost:5175) | Federated remote (standalone OK) |
| ApplicationService | [http://localhost:5001](http://localhost:5001) | Swagger in Development |
| AuditService | [http://localhost:5002](http://localhost:5002) | Swagger in Development |
| CardService | [http://localhost:5003](http://localhost:5003) | Swagger in Development |
| RewardsService | [http://localhost:5004](http://localhost:5004) | Swagger in Development |
| RabbitMQ UI | [http://localhost:15672](http://localhost:15672) | `guest` / `guest` |

DecisionEngineService is a background worker with no HTTP port.

---

## 1. Local dev mode

Run backend and frontend on the host; use Docker only for SQL Server and RabbitMQ.

### Prerequisites

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- [Node.js 20+](https://nodejs.org/)
- Docker (for infrastructure containers)

### Infrastructure

From the repository root:

```bash
docker compose up -d sqlserver rabbitmq
docker compose ps   # wait until both are healthy
```

### Backend

One terminal per service:

```bash
dotnet restore src/backend/TapPilot.sln

dotnet run --project src/backend/TapPilot.ApplicationService
dotnet run --project src/backend/TapPilot.DecisionEngineService
dotnet run --project src/backend/TapPilot.AuditService
dotnet run --project src/backend/TapPilot.CardService
dotnet run --project src/backend/TapPilot.RewardsService
```

Default HTTP ports come from each project's `launchSettings.json` (`5001`–`5004`). DecisionEngineService has no HTTP endpoint.

### Frontend

From `src/frontend`:

```bash
npm install
npm run build --workspace=shared-ui

cp mfe-onboarding/.env.example mfe-onboarding/.env
cp mfe-spend/.env.example mfe-spend/.env
```

Start remotes first, wait for each initial build, then start the shell (three terminals):

```bash
npm run dev:onboarding   # :5174
npm run dev:spend        # :5175
npm run dev:shell        # :5173
```

Open [http://localhost:5173](http://localhost:5173).

Remotes use `vite build --watch` + `vite preview` — not plain `vite dev` — because module federation emits `remoteEntry.js` at build time. Verify remotes load:

- [http://localhost:5174/assets/remoteEntry.js](http://localhost:5174/assets/remoteEntry.js)
- [http://localhost:5175/assets/remoteEntry.js](http://localhost:5175/assets/remoteEntry.js)

More detail: [micro-frontends.md](micro-frontends.md)

### Local dev troubleshooting

| Issue | What to check |
|-------|---------------|
| Remote not loading | Use `npm run dev:onboarding` / `npm run dev:spend`. Wait for initial build. |
| Backend URL not configured | Copy `.env.example` to `.env` in each MFE. Restart dev servers. |
| CORS errors | Backends allow origins `5173`, `5174`, `5175`. |
| Status stays Submitted | DecisionEngineService must be running. |
| No cards or rewards | Application must be approved; CardService and RewardsService must be running. |
| Port already in use | Stop Docker Compose full stack or other local processes on the same ports. |

---

## 2. Docker Compose mode

Recommended for a quick full-stack demo. Everything runs in containers.

### Start

From the repository root:

```bash
docker compose up -d --build
```

First startup may take a few minutes while SQL Server becomes healthy and backend services run database migrations.

Open [http://localhost:5173](http://localhost:5173).

### Common commands

```bash
docker compose ps
docker compose logs -f application-service
docker compose build application-service && docker compose up -d application-service
docker compose down          # stop, keep volumes
docker compose down -v       # stop and wipe databases
```

Frontend API and federation URLs are **baked in at image build time**. Changing hostnames or ports requires rebuilding frontend images.

More detail: [docker.md](docker.md)

---

## 3. Kubernetes mode

Run the same container images on **local Colima with k3s**. Plain manifests under `deploy/k8s/` — no Helm or cloud deployment.

### Prerequisites

```bash
colima start --kubernetes --cpu 4 --memory 8
kubectl cluster-info
```

Allocate at least 4 GiB RAM to Colima (SQL Server is memory-hungry).

### Build images

```bash
docker compose build
```

With Colima's default **Docker runtime**, k3s shares the same Docker daemon — no image import step:

```bash
colima ssh -- docker images | grep tappilot
```

If Colima uses **containerd** runtime, see [deploy/k8s/README.md](../deploy/k8s/README.md) for image import.

### Deploy

```bash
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

kubectl get pods -n tappilot
```

### Access (port-forward)

Frontend images bake in `localhost` URLs. Port-forward to match Docker Compose ports (one terminal each, or run in background):

```bash
kubectl port-forward -n tappilot svc/web-shell 5173:80
kubectl port-forward -n tappilot svc/mfe-onboarding 5174:80
kubectl port-forward -n tappilot svc/mfe-spend 5175:80
kubectl port-forward -n tappilot svc/application-service 5001:8080
kubectl port-forward -n tappilot svc/audit-service 5002:8080
kubectl port-forward -n tappilot svc/card-service 5003:8080
kubectl port-forward -n tappilot svc/rewards-service 5004:8080
```

Open [http://localhost:5173](http://localhost:5173).

RabbitMQ management UI:

```bash
kubectl port-forward -n tappilot svc/rabbitmq-management 15672:15672
```

### Ingress (optional)

Manifests include a Traefik ingress on `localhost`, but **module federation remotes are unreliable through ingress alone** without rebuilding frontend images with different remote entry URLs. Prefer port-forward for local development.

### Clean up

```bash
kubectl delete namespace tappilot
```

More detail: [kubernetes.md](kubernetes.md), [deploy/k8s/README.md](../deploy/k8s/README.md)

---

## Quick demo flow

After any mode is up, walk through the happy path:

1. **Apply** (`/apply`) — monthly revenue **30,000**, credit limit **5,000**, company age **24** months (auto-approves).
2. **Application Status** (`/application-status`) — paste the application ID; refresh until **Approved**.
3. **Spend & Rewards** (`/spend`) — use application ID as customer ID → look up cards.
4. Simulate a transaction (e.g. merchant **AWS**, **100.00 GBP**).
5. **Load rewards** — expect **1.00 GBP** cashback after a few seconds.

Underwriting rules and curl examples: [event-flow.md](event-flow.md)

## Tests

```bash
dotnet test src/backend/TapPilot.sln
```

## Related

| Document | Contents |
|----------|----------|
| [docker.md](docker.md) | Compose rebuild, networking, build args |
| [kubernetes.md](kubernetes.md) | k8s manifest overview and limitations |
| [micro-frontends.md](micro-frontends.md) | Module federation dev workflow |
| [known-limitations.md](known-limitations.md) | Honest scope and gaps |
