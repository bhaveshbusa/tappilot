import { FormEvent, useCallback, useEffect, useState } from "react";
import { useParams } from "react-router-dom";
import {
  Button,
  Card,
  ErrorState,
  LoadingState,
  PageHeader,
  TextInput,
} from "shared-ui";
import {
  ApplicationResponse,
  getApplication,
} from "./api/applications";

export default function ApplicationStatusPage() {
  const { id: routeId } = useParams<{ id: string }>();
  const [lookupId, setLookupId] = useState(routeId ?? "");
  const [application, setApplication] = useState<ApplicationResponse | null>(
    null,
  );
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const fetchApplication = useCallback(async (id: string) => {
    const trimmed = id.trim();
    if (!trimmed) {
      setError("Please enter an application ID.");
      setApplication(null);
      return;
    }

    setLoading(true);
    setError(null);

    try {
      const result = await getApplication(trimmed);
      setApplication(result);
    } catch (err) {
      setApplication(null);
      setError(
        err instanceof Error ? err.message : "Failed to load application",
      );
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    if (routeId) {
      setLookupId(routeId);
      void fetchApplication(routeId);
    }
  }, [routeId, fetchApplication]);

  function handleLookup(event: FormEvent) {
    event.preventDefault();
    void fetchApplication(lookupId);
  }

  return (
    <div>
      <PageHeader
        title="Application Status"
        subtitle="Look up the current underwriting status for an application."
      />

      <Card style={{ marginBottom: "1.5rem" }}>
        <form
          onSubmit={handleLookup}
          style={{ display: "flex", gap: "0.75rem", alignItems: "flex-end" }}
        >
          <div style={{ flex: 1 }}>
            <TextInput
              label="Application ID"
              name="applicationId"
              value={lookupId}
              onChange={(e) => setLookupId(e.target.value)}
              placeholder="e.g. 3fa85f64-5717-4562-b3fc-2c963f66afa6"
            />
          </div>
          <Button type="submit" disabled={loading}>
            Look up
          </Button>
        </form>
      </Card>

      {loading && <LoadingState message="Loading application…" />}

      {!loading && error && (
        <ErrorState title="Unable to load application" message={error} />
      )}

      {!loading && !error && application && (
        <Card>
          <dl style={{ margin: 0, display: "grid", gap: "0.75rem" }}>
            <div>
              <dt style={{ fontWeight: 600 }}>Application ID</dt>
              <dd style={{ margin: "0.25rem 0 0" }}>{application.id}</dd>
            </div>
            <div>
              <dt style={{ fontWeight: 600 }}>Company</dt>
              <dd style={{ margin: "0.25rem 0 0" }}>
                {application.companyName} ({application.companyNumber})
              </dd>
            </div>
            <div>
              <dt style={{ fontWeight: 600 }}>Status</dt>
              <dd style={{ margin: "0.25rem 0 0" }}>
                <strong>{application.status}</strong>
              </dd>
            </div>
            <div>
              <dt style={{ fontWeight: 600 }}>Monthly Revenue</dt>
              <dd style={{ margin: "0.25rem 0 0" }}>
                £{application.monthlyRevenue.toLocaleString()}
              </dd>
            </div>
            <div>
              <dt style={{ fontWeight: 600 }}>Requested Credit Limit</dt>
              <dd style={{ margin: "0.25rem 0 0" }}>
                £{application.requestedCreditLimit.toLocaleString()}
              </dd>
            </div>
            <div>
              <dt style={{ fontWeight: 600 }}>Company Age</dt>
              <dd style={{ margin: "0.25rem 0 0" }}>
                {application.companyAgeMonths} months
              </dd>
            </div>
            <div>
              <dt style={{ fontWeight: 600 }}>Last Updated</dt>
              <dd style={{ margin: "0.25rem 0 0" }}>
                {new Date(application.updatedAt).toLocaleString()}
              </dd>
            </div>
          </dl>
        </Card>
      )}
    </div>
  );
}
