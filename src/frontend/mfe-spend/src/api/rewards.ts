export interface RewardResponse {
  id: string;
  transactionId: string;
  customerId: string;
  amount: number;
  currency: string;
  postedAt: string;
}

function getRewardsApiBaseUrl(): string {
  const baseUrl = import.meta.env.VITE_REWARDS_API_BASE_URL;
  if (!baseUrl) {
    throw new Error(
      "VITE_REWARDS_API_BASE_URL is not configured. Copy .env.example to .env and set the RewardsService URL.",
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

export async function getCustomerRewards(
  customerId: string,
): Promise<RewardResponse[]> {
  const response = await fetch(
    `${getRewardsApiBaseUrl()}/customers/${customerId}/rewards`,
  );
  return handleResponse<RewardResponse[]>(response);
}
