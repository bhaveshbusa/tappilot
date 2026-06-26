export interface CreateApplicationRequest {
  companyName: string;
  companyNumber: string;
  monthlyRevenue: number;
  requestedCreditLimit: number;
  companyAgeMonths: number;
}

export interface CreateApplicationResponse {
  applicationId: string;
  status: string;
}

export interface ApplicationResponse {
  id: string;
  companyName: string;
  companyNumber: string;
  monthlyRevenue: number;
  requestedCreditLimit: number;
  companyAgeMonths: number;
  status: ApplicationStatus;
  createdAt: string;
  updatedAt: string;
}

export type ApplicationStatus =
  | "Submitted"
  | "Approved"
  | "Rejected"
  | "ManualReview";

function getApiBaseUrl(): string {
  const baseUrl = import.meta.env.VITE_API_BASE_URL;
  if (!baseUrl) {
    throw new Error(
      "VITE_API_BASE_URL is not configured. Copy .env.example to .env and set the backend URL.",
    );
  }
  return baseUrl.replace(/\/$/, "");
}

async function handleResponse<T>(response: Response): Promise<T> {
  if (!response.ok) {
    const text = await response.text();
    throw new Error(text || `Request failed with status ${response.status}`);
  }
  return response.json() as Promise<T>;
}

export async function createApplication(
  request: CreateApplicationRequest,
): Promise<CreateApplicationResponse> {
  const response = await fetch(`${getApiBaseUrl()}/applications`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(request),
  });
  return handleResponse<CreateApplicationResponse>(response);
}

export async function getApplication(
  id: string,
): Promise<ApplicationResponse> {
  const response = await fetch(`${getApiBaseUrl()}/applications/${id}`);
  return handleResponse<ApplicationResponse>(response);
}
