# Kubernetes (local)

TapPilot includes plain Kubernetes manifests under `deploy/k8s/` for running the full stack on **local Colima with k3s**.

This is a **learning setup**, not production infrastructure. No Helm, Azure/AKS, or CI/CD is included.

## Prerequisites

- [Colima](https://github.com/abiosoft/colima) with k3s enabled
- `kubectl` configured for the Colima cluster
- Docker images built locally (same as Docker Compose)
- 4+ GiB RAM for the Colima VM (SQL Server is memory-hungry)

```bash
colima start --kubernetes --cpu 4 --memory 8
kubectl cluster-info
```

## Build images

```bash
docker compose build
```

With Colima's default **Docker runtime**, k3s shares the same Docker daemon — locally built images are visible without import:

```bash
colima ssh -- docker images | grep tappilot
```

If Colima uses **containerd** runtime, see [deploy/k8s/README.md](../deploy/k8s/README.md) for image import steps.

## Deploy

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

## Access (recommended: port-forward)

Frontend images bake in `localhost` URLs. Port-forward to match those defaults:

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

## What the manifests include

| Resource | Purpose |
|----------|---------|
| Namespace | `tappilot` isolation |
| ConfigMap | Non-secret configuration |
| Secret (example) | Local dev connection strings and passwords |
| Deployments + Services | All backend APIs, decision worker, frontends |
| Ingress | Optional Traefik route on `localhost` |
| Probes | HTTP readiness/liveness on APIs and frontends |
| Resource requests/limits | Basic sizing for local cluster |

## Limitations

| Topic | Detail |
|-------|--------|
| Data persistence | SQL Server and RabbitMQ use ephemeral `emptyDir` volumes |
| DecisionEngineService | No HTTP port — Kubernetes cannot HTTP-probe this worker |
| Frontend URLs | Build-time configuration — port-forward ports must match image build args |
| Ingress + federation | Module federation remotes are unreliable through ingress without rebuilding images |
| Scale | Single replica per deployment |
| Secrets | Example passwords only — copy `secrets.example.yaml` to `secrets.yaml` locally |

## Clean up

```bash
kubectl delete namespace tappilot
```

## Full guide

Step-by-step troubleshooting, image rebuild rollout, and ingress notes: [deploy/k8s/README.md](../deploy/k8s/README.md)

## Related

- [Running TapPilot](running.md) — all three run modes in one place
- [ADR 0004 — Kubernetes deployment](../adr/0004-kubernetes-deployment.md)
- [Docker](docker.md) — building the same images
