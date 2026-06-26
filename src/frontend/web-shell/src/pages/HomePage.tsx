import { Card, PageHeader } from "shared-ui";

export function HomePage() {
  return (
    <div>
      <PageHeader
        title="Welcome to TapPilot"
        subtitle="A demo SME fintech platform for credit applications, virtual cards, and cashback rewards."
      />

      <Card style={{ marginBottom: "1rem" }}>
        <p style={{ margin: "0 0 1rem" }}>
          TapPilot is a portfolio learning project built with .NET microservices,
          event-driven underwriting, and React micro frontends. It does not perform
          real credit checks or payment processing.
        </p>
        <p style={{ margin: 0 }}>
          Use the navigation above to submit a credit application, check underwriting
          status, or simulate spend and view cashback rewards.
        </p>
      </Card>

      <Card>
        <h2 style={{ margin: "0 0 0.75rem", fontSize: "1.125rem" }}>
          Phase 4B scope
        </h2>
        <ul style={{ margin: 0, paddingLeft: "1.25rem" }}>
          <li>Submit SME applications via the Apply page</li>
          <li>Track underwriting status (Submitted, Approved, Rejected, ManualReview)</li>
          <li>Look up virtual cards and simulate transactions</li>
          <li>View cashback rewards ledger (1% on simulated spend)</li>
          <li>Micro frontend architecture with web-shell, mfe-onboarding, and mfe-spend</li>
        </ul>
        <p style={{ margin: "1rem 0 0", color: "var(--color-text-muted)", fontSize: "0.875rem" }}>
          Support micro frontends and Kubernetes are planned for a later phase.
        </p>
      </Card>
    </div>
  );
}
