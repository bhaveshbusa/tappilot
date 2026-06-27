# ADR 0003 — Micro Frontends

## Status

Accepted (partial — onboarding and spend implemented; support not implemented)

## Context

The frontend contains distinct product areas:

- Onboarding
- Spend and rewards
- Support (future)

In a larger engineering organisation, these may be owned by separate teams.

## Decision

Use a shell application that loads independent React micro frontends via Vite module federation.

**Implemented:**

- `web-shell`
- `mfe-onboarding`
- `mfe-spend`
- `shared-ui`

**Not implemented:**

- `mfe-support`

## Consequences

Positive:

- Independent product area ownership
- Independent deployment potential
- Good practice for scale-up frontend architecture
- Matches modern customer-experience engineering patterns

Negative:

- Runtime loading complexity
- Shared dependency/version management
- Design consistency requires governance
- Auth and routing become more complex (auth not implemented in this demo)

## Lesson learned: Vite federation `remoteEntry.js` build-time behaviour

`@originjs/vite-plugin-federation` generates `remoteEntry.js` during **production build**, not during plain `vite dev`.

In local development, remotes must run `vite build --watch` alongside `vite preview` so the shell can load a valid remote entry. Starting remotes with only `vite dev` does not produce `remoteEntry.js` and federation fails silently or with load errors.

This affects developer experience and CI: remotes are always built artefacts, even in dev mode.

## Lesson learned: Docker build-time frontend configuration

Frontend Dockerfiles inject API base URLs and federation remote URLs as **Vite build args** (`ARG` / `ENV` at image build time). The resulting static bundles embed those URLs.

Changing hostnames, ingress paths, or port mappings after the image is built requires **rebuilding frontend images**. There is no runtime configuration injection in the current nginx-served setup.

This is acceptable for a local demo but would need runtime config (e.g. env.js injection, reverse proxy routing) in production.

## Future (not implemented)

- `mfe-support` for customer support workflows
- Authentication integrated across shell and remotes
