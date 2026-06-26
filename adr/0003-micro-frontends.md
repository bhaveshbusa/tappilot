# ADR 0003 — Micro Frontends

## Status

Proposed

## Context

The frontend contains distinct product areas:

- Onboarding
- Spend and rewards
- Support

In a larger engineering organisation, these may be owned by separate teams.

## Decision

Use a shell application that loads independent React micro frontends.

- `web-shell`
- `mfe-onboarding`
- `mfe-spend`
- `mfe-support`
- `shared-ui`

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
- Auth and routing become more complex
