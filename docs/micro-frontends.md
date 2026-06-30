# Micro frontends

TapPilot's frontend uses a **shell + remotes** architecture with [Vite module federation](https://github.com/originjs/vite-plugin-federation) (`@originjs/vite-plugin-federation`).

## Composition diagram

```mermaid
flowchart TB
    subgraph Shell["web-shell (host) :5173"]
        Layout["ShellLayout<br/>nav + outlet"]
        Router["React Router"]
        Layout --> Router
    end

    subgraph Remotes["Federated remotes"]
        OB["mfe-onboarding :5174"]
        SP["mfe-spend :5175"]
    end

    subgraph Shared["shared-ui"]
        UI["Button, Card, PageHeader, TextInput, …"]
    end

    Router -->|"lazy import onboarding/ApplyPage"| OB
    Router -->|"lazy import onboarding/ApplicationStatusPage"| OB
    Router -->|"lazy import spend/SpendPage"| SP

    OB --> UI
    SP --> UI

    OB --> AppAPI["ApplicationService"]
    SP --> CardAPI["CardService"]
    SP --> RewardsAPI["RewardsService"]
    SP --> AppAPI
```

## Applications

| Package | Role | Dev port |
|---------|------|----------|
| `web-shell` | Host: layout, navigation, routing, lazy-loads remotes | 5173 |
| `mfe-onboarding` | Remote: application submission and status lookup | 5174 |
| `mfe-spend` | Remote: card lookup, transaction simulation, rewards ledger | 5175 |
| `shared-ui` | Shared React components | — |

`mfe-support` is **not implemented**.

## Routes

| Shell route | Remote module | Component |
|-------------|---------------|-----------|
| `/apply` | `onboarding/ApplyPage` | Credit application form |
| `/application-status` | `onboarding/ApplicationStatusPage` | Status lookup by ID |
| `/spend` | `spend/SpendPage` | Cards, simulate spend, rewards |

Each federated route is wrapped in `RemoteErrorBoundary` and React `Suspense`. If a remote fails to load, the shell stays up and shows an error message.

## How federation works

1. Each remote builds a `remoteEntry.js` bundle that exposes page components.
2. `web-shell` declares remotes in `vite.config.ts` and imports them at runtime, e.g. `import("onboarding/ApplyPage")`.
3. React, React DOM, and React Router are shared singletons across shell and remotes.

## Development workflow

Remotes do **not** use plain `vite dev`. The federation plugin only emits `remoteEntry.js` at **build time**:

```bash
vite build && concurrently "vite build --watch" "vite preview"
```

The shell can run with the normal Vite dev server (`npm run dev:shell`).

Recommended startup order:

1. Build `shared-ui` once: `npm run build --workspace=shared-ui`
2. Start remotes: `npm run dev:onboarding` and `npm run dev:spend`
3. Wait for each remote's initial build to finish
4. Start the shell: `npm run dev:shell`
5. Open [http://localhost:5173](http://localhost:5173)

Verify remote entry URLs return JavaScript (not HTML):

- [http://localhost:5174/assets/remoteEntry.js](http://localhost:5174/assets/remoteEntry.js)
- [http://localhost:5175/assets/remoteEntry.js](http://localhost:5175/assets/remoteEntry.js)

## Environment configuration

| App | Variables |
|-----|-----------|
| `mfe-onboarding` | `VITE_API_BASE_URL` → ApplicationService |
| `mfe-spend` | `VITE_CARD_API_BASE_URL`, `VITE_REWARDS_API_BASE_URL`, optional `VITE_APPLICATION_API_BASE_URL` |
| `web-shell` | Optional `VITE_ONBOARDING_REMOTE`, `VITE_SPEND_REMOTE` to override remote entry URLs |

Copy each app's `.env.example` to `.env` before running locally.

In Docker and Kubernetes, these values are **build args** on the frontend Dockerfiles — changing URLs requires rebuilding images.

## Standalone mode

Each remote can run standalone for focused development:

- Onboarding: [http://localhost:5174](http://localhost:5174)
- Spend & Rewards: [http://localhost:5175](http://localhost:5175)

Standalone mode includes its own minimal layout; federated mode renders inside the shell chrome.

## Troubleshooting

| Issue | What to check |
|-------|---------------|
| Remote not loading | Use `npm run dev:onboarding` / `npm run dev:spend` (not plain `vite dev`). Wait for initial build. Verify `remoteEntry.js` URLs. |
| Backend URL not configured | Copy `.env.example` to `.env`. Restart dev server. |
| CORS errors | Backend allows origins `5173`, `5174`, `5175`. Restart backend after changes. |
| Status stays Submitted | DecisionEngineService must be running. |
| No cards or rewards | Application must be approved; CardService and RewardsService must be running. |

## Related

- [Running TapPilot](running.md) — local dev, Docker Compose, and Kubernetes
- [ADR 0003 — Micro frontends](../adr/0003-micro-frontends.md)
- [Docker](docker.md) — frontend image build args
- [Known limitations](known-limitations.md) — build-time config constraint
