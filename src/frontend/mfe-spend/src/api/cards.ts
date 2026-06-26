export interface CardResponse {
  id: string;
  applicationId: string;
  customerId: string;
  createdAt: string;
}

export interface SimulateTransactionRequest {
  merchantName: string;
  amount: number;
  currency: string;
}

export interface SimulateTransactionResponse {
  transactionId: string;
  cardId: string;
  merchantName: string;
  amount: number;
  currency: string;
  capturedAt: string;
}

export interface ApplicationCreditInfo {
  requestedCreditLimit: number;
}

function getCardApiBaseUrl(): string {
  const baseUrl = import.meta.env.VITE_CARD_API_BASE_URL;
  if (!baseUrl) {
    throw new Error(
      "VITE_CARD_API_BASE_URL is not configured. Copy .env.example to .env and set the CardService URL.",
    );
  }
  return baseUrl.replace(/\/$/, "");
}

function getApplicationApiBaseUrl(): string | null {
  const baseUrl = import.meta.env.VITE_APPLICATION_API_BASE_URL;
  if (!baseUrl) {
    return null;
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

export async function getCustomerCards(
  customerId: string,
): Promise<CardResponse[]> {
  const response = await fetch(
    `${getCardApiBaseUrl()}/customers/${customerId}/cards`,
  );
  return handleResponse<CardResponse[]>(response);
}

export async function simulateTransaction(
  cardId: string,
  request: SimulateTransactionRequest,
): Promise<SimulateTransactionResponse> {
  const response = await fetch(
    `${getCardApiBaseUrl()}/cards/${cardId}/transactions/simulate`,
    {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(request),
    },
  );
  return handleResponse<SimulateTransactionResponse>(response);
}

export async function getApplicationCreditLimit(
  applicationId: string,
): Promise<number | null> {
  const baseUrl = getApplicationApiBaseUrl();
  if (!baseUrl) {
    return null;
  }

  try {
    const response = await fetch(`${baseUrl}/applications/${applicationId}`);
    if (!response.ok) {
      return null;
    }
    const data = (await response.json()) as ApplicationCreditInfo;
    return data.requestedCreditLimit;
  } catch {
    return null;
  }
}

export function maskCardNumber(cardId: string): string {
  const digits = cardId.replace(/\D/g, "");
  const lastFour = (digits.slice(-4) || cardId.slice(-4)).padStart(4, "0");
  return `**** **** **** ${lastFour}`;
}
