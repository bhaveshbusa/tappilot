# ADR 0004 — Kubernetes Deployment

## Status

Proposed

## Context

TapPilot has multiple services and frontends.

Kubernetes is useful for practising container orchestration, service exposure and health management.

## Decision

Add Kubernetes manifests for each service and frontend:

- Namespace
- Deployments
- Services
- ConfigMaps
- Secrets examples
- Ingress
- Liveness/readiness probes
- Resource requests/limits

## Consequences

Positive:

- Demonstrates cloud-native deployment knowledge
- Supports independent service deployment
- Useful interview discussion material

Negative:

- More operational complexity
- Local setup can be heavier
- Requires clear documentation
