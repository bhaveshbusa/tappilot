# TapPilot local Kubernetes (Colima + k3s)

Plain Kubernetes manifests for running the full TapPilot stack on local **Colima with k3s enabled**. This is a **learning setup**, not production-ready infrastructure.

**Quick start:** see [docs/running.md](../../docs/running.md#3-kubernetes-mode). This README covers troubleshooting, image import, ingress, and rollout in detail.

## Prerequisites

- [Colima](https://github.com/abiosoft/colima) with k3s enabled
- `kubectl` configured for the Colima k3s cluster
- Docker images built locally (same images as Docker Compose Phase 5A)
- Enough memory for SQL Server (request 4 GiB+ for the Colima VM)

### Start Colima with k3s

```bash
colima start --kubernetes --cpu 4 --memory 8
kubectl cluster-info
```

If you already use Colima for Docker only, enable Kubernetes in your Colima profile or start a separate profile with `--kubernetes`.

## Build local Docker images

From the repository root:

```bash
docker compose build
```

This produces images named:

| Image | Service |
|-------|---------|
| `tappilot-application-service` | ApplicationService API |
| `tappilot-decision-engine-service` | DecisionEngine worker |
| `tappilot-card-service` | CardService API |
| `tappilot-rewards-service` | RewardsService API |
| `tappilot-audit-service` | AuditService API |
| `tappilot-web-shell` | Web shell |
| `tappilot-mfe-onboarding` | Onboarding MFE |
| `tappilot-mfe-spend` | Spend MFE |

Public images (`mcr.microsoft.com/mssql/server`, `rabbitmq:3-management`, `busybox`) are pulled by k3s on first deploy.

### Make images available to k3s

Check your Colima runtime:

```bash
colima status    # look for "runtime: docker" and "kubernetes: enabled"
kubectl get nodes
```

**Default Colima setup (`runtime: docker`):** k3s uses the same Docker daemon as `docker compose build`. **No image import step is needed.** After `docker compose build`, images are already visible inside the VM:

```bash
colima ssh -- docker images | grep tappilot
```

Manifests use `imagePullPolicy: IfNotPresent`, so pods pick up locally built tags automatically. After rebuilding an image, restart the deployment:

```bash
kubectl rollout restart -n tappilot deploy/application-service
```

**Only if you started Colima with `--runtime containerd`** (uncommon) do you need to import tarballs into the `k8s.io` namespace:

```bash
for img in \
  tappilot-application-service \
  tappilot-decision-engine-service \
  tappilot-card-service \
  tappilot-rewards-service \
  tappilot-audit-service \
  tappilot-web-shell \
  tappilot-mfe-onboarding \
  tappilot-mfe-spend
do
  docker save "${img}:latest" -o "/tmp/${img}.tar"
  colima ssh -- sudo k3s ctr -n k8s.io images import "/tmp/${img}.tar"
done
```

> **Do not use** `sudo k3s ctr images import` on the default Docker runtime — there is no `/run/k3s/containerd/containerd.sock`, which causes `containerd.sock: timeout` errors even though `kubectl get nodes` works fine.

## Apply manifests

1. Copy the example secrets file (local dev credentials only):

```bash
cp deploy/k8s/secrets.example.yaml deploy/k8s/secrets.yaml
```

2. Apply everything except the example file:

```bash
kubectl apply -f deploy/k8s/namespace.yaml
kubectl apply -f deploy/k8s/configmaps.yaml
kubectl apply -f deploy/k8s/secrets.yaml
kubectl apply -f deploy/k8s/sqlserver.yaml
kubectl apply -f deploy/k8s/rabbitmq.yaml
kubectl apply -f deploy/k8s/application-service.yaml
kubectl apply -f deploy/k8s/decision-engine-service.yaml
kubectl apply -f deploy/k8s/card-service.yaml
kubectl apply -f deploy/k8s/rewards-service.yaml
kubectl apply -f deploy/k8s/audit-service.yaml
kubectl apply -f deploy/k8s/web-shell.yaml
kubectl apply -f deploy/k8s/mfe-onboarding.yaml
kubectl apply -f deploy/k8s/mfe-spend.yaml
kubectl apply -f deploy/k8s/ingress.yaml
```

Or apply the directory after creating `secrets.yaml` (skip applying `secrets.example.yaml` if you already applied `secrets.yaml`):

```bash
kubectl apply -f deploy/k8s/ --prune -l app.kubernetes.io/part-of=tappilot
```

The one-liner above requires labels on every resource (already set). For a first install, the explicit file list is clearer.

## Check status

```bash
kubectl get pods -n tappilot
kubectl get svc -n tappilot
kubectl get ingress -n tappilot
```

Wait until SQL Server and RabbitMQ are ready (can take 1–2 minutes on first start):

```bash
kubectl wait --for=condition=ready pod -l app.kubernetes.io/name=sqlserver -n tappilot --timeout=300s
kubectl wait --for=condition=ready pod -l app.kubernetes.io/name=rabbitmq -n tappilot --timeout=120s
```

Follow logs:

```bash
kubectl logs -n tappilot deploy/application-service -f
kubectl logs -n tappilot deploy/decision-engine-service -f
kubectl logs -n tappilot deploy/web-shell -f
```

## Open the app locally

### Recommended: port-forward (matches Docker Compose URLs)

Frontend images are built with **browser URLs baked in at build time** (defaults: `localhost:5173`–`5175` and `localhost:5001`–`5004`). Port-forwarding matches those defaults without rebuilding images.

In separate terminals:

```bash
# Frontends
kubectl port-forward -n tappilot svc/web-shell 5173:80
kubectl port-forward -n tappilot svc/mfe-onboarding 5174:80
kubectl port-forward -n tappilot svc/mfe-spend 5175:80

# APIs
kubectl port-forward -n tappilot svc/application-service 5001:8080
kubectl port-forward -n tappilot svc/audit-service 5002:8080
kubectl port-forward -n tappilot svc/card-service 5003:8080
kubectl port-forward -n tappilot svc/rewards-service 5004:8080
```

Then open:

- Web shell: [http://localhost:5173](http://localhost:5173)
- Swagger (ApplicationService): [http://localhost:5001/swagger](http://localhost:5001/swagger)

RabbitMQ management UI (NodePort **31672** on the Colima VM, or port-forward):

```bash
kubectl port-forward -n tappilot svc/rabbitmq-management 15672:15672
# UI: http://localhost:15672 (guest / guest)
```

### Optional: Ingress on localhost

k3s exposes Traefik on port 80. With Colima, forward Traefik or use `colima ssh` to reach the VM.

```bash
# Example: forward k3s Traefik to local port 8080
kubectl port-forward -n kube-system svc/traefik 8080:80
```

Then:

- Web shell: [http://localhost:8080/](http://localhost:8080/)

Ingress API routes (paths match ASP.NET controllers directly):

| Ingress path | Backend |
|--------------|---------|
| `/applications` | ApplicationService |
| `/audit` | AuditService |
| `/cards` | CardService |
| `/customers` | CardService (`/customers/.../cards` only) |

**Limitations:**

- Module federation `remoteEntry.js` URLs still point at `localhost:5174` / `5175` — ingress alone does not fix the shell without rebuilding frontend images.
- Rewards API (`GET /customers/{id}/rewards`) shares the `/customers` prefix with CardService; ingress routes `/customers` to CardService only. Use port-forward to `rewards-service` for rewards calls.
- Backend CORS allows `http://localhost:5173`–`5175` only.

## Rebuild after code changes

```bash
docker compose build <service-name>
kubectl rollout restart -n tappilot deploy/<deployment-name>
```

Example:

```bash
docker compose build application-service
kubectl rollout restart -n tappilot deploy/application-service
```

If you use Colima with `--runtime containerd`, re-import the image tarball before restarting (see above).

## Clean up

Remove the whole namespace (Deployments, Services, Ingress, Secrets, ConfigMaps):

```bash
kubectl delete namespace tappilot
```

Local `deploy/k8s/secrets.yaml` (if created) remains on disk; delete manually if desired.

## Troubleshooting

### ImagePullBackOff

With the default Colima Docker runtime, confirm the image exists in the VM:

```bash
colima ssh -- docker images | grep tappilot
```

If missing, run `docker compose build` from the repo root (Colima shares the same Docker daemon).

If you see `containerd.sock: timeout` while importing, you are on the Docker runtime — **skip import entirely** and use `docker compose build` instead.

After rebuilding, restart the deployment: `kubectl rollout restart -n tappilot deploy/<name>`.

### CrashLoopBackOff

Check logs:

```bash
kubectl logs -n tappilot <pod-name> --previous
```

Common causes: SQL Server not ready yet (wait for `sqlserver` pod Ready), wrong connection string in `secrets.yaml`, or insufficient Colima memory for SQL Server.

### Service cannot connect to SQL Server

- Connection strings must use the Kubernetes service name `sqlserver`, port `1433`, not `localhost`.
- Ensure `tappilot-secrets` is applied and `MSSQL_SA_PASSWORD` matches the password embedded in connection strings.
- SQL Server data uses `emptyDir` — data is **ephemeral** and is lost when the pod is rescheduled.

### RabbitMQ connection failures

- `RabbitMQ__Host` must be `rabbitmq` (from ConfigMap), not `localhost`.
- Username/password come from `tappilot-secrets` (`guest` / `guest` for local dev).
- Wait for the RabbitMQ pod to pass readiness (`rabbitmq-diagnostics ping`).

### Frontend `remoteEntry.js` not loading

The shell loads remotes from URLs baked into the **web-shell image at build time** (default: `http://localhost:5174/assets/remoteEntry.js`). Port-forward **both** `mfe-onboarding` (5174) and `mfe-spend` (5175) in addition to `web-shell` (5173). Rebuild images if you change hostnames or ports.

### Ingress not working locally

- Confirm Traefik is running: `kubectl get pods -n kube-system -l app.kubernetes.io/name=traefik`
- Colima runs k3s inside a VM — `localhost:80` on macOS may not reach Traefik without port-forward to `kube-system/traefik`.
- Prefer port-forward for frontends and APIs during local development.

## Known limitations

- **Not production-ready** — single replica, no Helm, no CI/CD, no Azure/AKS, no auth.
- **Ephemeral SQL Server and RabbitMQ data** (`emptyDir` volumes).
- **Build-time frontend configuration** — changing URLs requires rebuilding frontend Docker images (see root README).
- **DecisionEngineService** has no HTTP health endpoint; Kubernetes does not HTTP-probe that worker.
- **Do not run Docker Compose full stack and this namespace at the same time** if both bind the same port-forward ports on your machine.
- **Local credentials only** — do not reuse `secrets.example.yaml` values outside local dev.

## Manifest overview

| File | Purpose |
|------|---------|
| `namespace.yaml` | `tappilot` namespace |
| `configmaps.yaml` | Non-secret env (RabbitMQ host, documented frontend URLs) |
| `secrets.example.yaml` | Example Secret — copy to `secrets.yaml` |
| `sqlserver.yaml` | SQL Server Deployment + ClusterIP Service |
| `rabbitmq.yaml` | RabbitMQ Deployment + ClusterIP + NodePort management UI |
| `*-service.yaml` | Backend Deployments + ClusterIP Services |
| `web-shell.yaml`, `mfe-*.yaml` | Frontend Deployments + ClusterIP Services |
| `ingress.yaml` | Traefik Ingress (web shell + optional API routes) |
