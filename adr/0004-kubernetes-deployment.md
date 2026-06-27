# ADR 0004 — Kubernetes Deployment

## Status

Accepted (local learning scope — not production cloud deployment)

## Context

TapPilot has multiple services and frontends.

Kubernetes is useful for practising container orchestration, service exposure, and health management.

## Decision

Add plain Kubernetes manifests under `deploy/k8s/` for **local Colima/k3s** deployment:

- Namespace
- Deployments and Services for all backend APIs, decision worker, and frontends
- ConfigMaps
- Secrets example (copy to `secrets.yaml` locally)
- Ingress (optional Traefik on localhost)
- HTTP liveness/readiness probes on API and frontend Deployments
- Resource requests/limits
- Ephemeral storage for SQL Server and RabbitMQ (demo only)

Images are the same Docker images built by Docker Compose.

## Consequences

Positive:

- Demonstrates cloud-native deployment knowledge
- Supports independent service deployment conceptually
- Useful interview discussion material

Negative:

- More operational complexity
- Local setup can be heavier (Colima memory, port-forwards)
- Requires clear documentation

## Implementation notes

**Implemented:**

- Full manifest set for local k3s
- HTTP probes on ApplicationService, CardService, RewardsService, AuditService, and frontend Deployments
- Documented port-forward workflow matching build-time frontend URLs

**Not implemented:**

- DecisionEngineService HTTP health probes (worker has no HTTP port)
- Helm charts
- Azure/AKS deployment
- CI/CD pipeline
- Persistent volumes for production-grade data retention

## Lesson learned: frontend URLs and port-forwarding

Because frontend images bake in `localhost` URLs at build time (see ADR 0003), Kubernetes access relies on port-forwards to specific host ports (`5173`–`5175`, `5001`–`5004`). Ingress alone is insufficient for module federation remotes without rebuilding images with different remote entry URLs.

## Future (not implemented)

- Helm chart packaging
- Azure/AKS deployment with managed SQL and Service Bus
- PersistentVolumeClaims for stateful services
- CI/CD (build, test, deploy pipeline)
