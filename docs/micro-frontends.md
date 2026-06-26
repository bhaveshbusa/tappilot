# Micro frontends

TapPilot's frontend uses a **shell + remotes** architecture with [Vite module federation](https://github.com/originjs/vite-plugin-federation) (`@originjs/vite-plugin-federation`).

## Applications

| Package | Role | Dev port |
|---------|------|----------|
| `web-shell` | Host: layout, navigation, routing, lazy-loads remotes | 5173 |
| `mfe-onboarding` | Remote: application submission and status lookup | 5174 |
| `mfe-spend` | Remote: card lookup, transaction simulation, rewards ledger | 5175 |
| `shared-ui` | Shared React components (Button, Card, PageHeader, etc.) | — |

`mfe-support` is planned for a later phase and is not implemented yet.

## How federation works

1. Each remote MFE builds a `remoteEntry.js` bundle that exposes page components.
2. `web-shell` declares remotes in `vite.config.ts` and imports them at runtime, for example `import("onboarding/ApplyPage")` and `import("spend/SpendPage")`.
3. React, React DOM, and React Router are shared singletons across shell and remotes.

## Remotes loaded by the shell

The shell currently loads **two remotes**:

- **onboarding** — exposes `ApplyPage` and `ApplicationStatusPage` (routes `/apply`, `/application-status`)
- **spend** — exposes `SpendPage` (route `/spend`)

Each federated route is wrapped in a `RemoteErrorBoundary` and React `Suspense`. If a remote fails to load (for example the preview server is not running), the shell stays up and shows an error message instead of crashing.

## Development workflow

Remotes do **not** use plain `vite dev`. The federation plugin only emits `remoteEntry.js` at build time. Each remote uses:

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

## Standalone mode

Each remote can also run standalone for focused development:

- Onboarding: [http://localhost:5174](http://localhost:5174)
- Spend & Rewards: [http://localhost:5175](http://localhost:5175)

Standalone mode includes its own minimal layout; federated mode renders inside the shell chrome.
