import { FormEvent, useState } from "react";
import { Link } from "react-router-dom";
import {
  Button,
  Card,
  ErrorState,
  PageHeader,
  TextInput,
} from "shared-ui";
import { createApplication } from "./api/applications";

interface FormState {
  companyName: string;
  companyNumber: string;
  monthlyRevenue: string;
  requestedCreditLimit: string;
  companyAgeMonths: string;
}

const initialForm: FormState = {
  companyName: "",
  companyNumber: "",
  monthlyRevenue: "",
  requestedCreditLimit: "",
  companyAgeMonths: "",
};

export default function ApplyPage() {
  const [form, setForm] = useState<FormState>(initialForm);
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [result, setResult] = useState<{
    applicationId: string;
    status: string;
  } | null>(null);

  function updateField(field: keyof FormState, value: string) {
    setForm((prev) => ({ ...prev, [field]: value }));
  }

  async function handleSubmit(event: FormEvent) {
    event.preventDefault();
    setSubmitting(true);
    setError(null);

    try {
      const response = await createApplication({
        companyName: form.companyName.trim(),
        companyNumber: form.companyNumber.trim(),
        monthlyRevenue: Number(form.monthlyRevenue),
        requestedCreditLimit: Number(form.requestedCreditLimit),
        companyAgeMonths: Number(form.companyAgeMonths),
      });
      setResult({
        applicationId: response.applicationId,
        status: response.status,
      });
      setForm(initialForm);
    } catch (err) {
      setError(err instanceof Error ? err.message : "Failed to submit application");
    } finally {
      setSubmitting(false);
    }
  }

  return (
    <div>
      <PageHeader
        title="Apply for TapPilot Credit"
        subtitle="Submit your SME application for automated underwriting."
      />

      {error && (
        <div style={{ marginBottom: "1rem" }}>
          <ErrorState message={error} />
        </div>
      )}

      {result && (
        <Card style={{ marginBottom: "1.5rem" }}>
          <p style={{ margin: "0 0 0.5rem" }}>
            <strong>Application submitted</strong>
          </p>
          <p style={{ margin: "0 0 0.25rem" }}>
            Application ID: <code>{result.applicationId}</code>
          </p>
          <p style={{ margin: "0 0 1rem" }}>Status: {result.status}</p>
          <Link to={`/application-status/${result.applicationId}`}>
            Check application status
          </Link>
        </Card>
      )}

      <Card>
        <form onSubmit={handleSubmit}>
          <div style={{ display: "grid", gap: "1rem" }}>
            <TextInput
              label="Company Name"
              name="companyName"
              value={form.companyName}
              onChange={(e) => updateField("companyName", e.target.value)}
              required
              maxLength={200}
            />
            <TextInput
              label="Company Number"
              name="companyNumber"
              value={form.companyNumber}
              onChange={(e) => updateField("companyNumber", e.target.value)}
              required
              maxLength={20}
            />
            <TextInput
              label="Monthly Revenue (£)"
              name="monthlyRevenue"
              type="number"
              min="0"
              step="0.01"
              value={form.monthlyRevenue}
              onChange={(e) => updateField("monthlyRevenue", e.target.value)}
              required
            />
            <TextInput
              label="Requested Credit Limit (£)"
              name="requestedCreditLimit"
              type="number"
              min="0"
              step="0.01"
              value={form.requestedCreditLimit}
              onChange={(e) =>
                updateField("requestedCreditLimit", e.target.value)
              }
              required
            />
            <TextInput
              label="Company Age (months)"
              name="companyAgeMonths"
              type="number"
              min="0"
              step="1"
              value={form.companyAgeMonths}
              onChange={(e) => updateField("companyAgeMonths", e.target.value)}
              required
            />
            <div>
              <Button type="submit" disabled={submitting}>
                {submitting ? "Submitting…" : "Submit Application"}
              </Button>
            </div>
          </div>
        </form>
      </Card>
    </div>
  );
}
