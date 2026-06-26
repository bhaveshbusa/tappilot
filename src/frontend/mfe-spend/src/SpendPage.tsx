import { FormEvent, useCallback, useState } from "react";
import {
  Button,
  Card,
  ErrorState,
  LoadingState,
  PageHeader,
  TextInput,
} from "shared-ui";
import {
  CardResponse,
  getApplicationCreditLimit,
  getCustomerCards,
  maskCardNumber,
  simulateTransaction,
  SimulateTransactionResponse,
} from "./api/cards";
import { getCustomerRewards, RewardResponse } from "./api/rewards";

interface CardDisplay extends CardResponse {
  maskedNumber: string;
  creditLimit: number | null;
  status: string;
}

export default function SpendPage() {
  const [customerId, setCustomerId] = useState("");
  const [cards, setCards] = useState<CardDisplay[]>([]);
  const [cardsLoading, setCardsLoading] = useState(false);
  const [cardsError, setCardsError] = useState<string | null>(null);

  const [selectedCardId, setSelectedCardId] = useState("");
  const [merchantName, setMerchantName] = useState("");
  const [amount, setAmount] = useState("");
  const [currency, setCurrency] = useState("GBP");
  const [simulating, setSimulating] = useState(false);
  const [simulateError, setSimulateError] = useState<string | null>(null);
  const [transactionResult, setTransactionResult] =
    useState<SimulateTransactionResponse | null>(null);

  const [rewardsCustomerId, setRewardsCustomerId] = useState("");
  const [rewards, setRewards] = useState<RewardResponse[]>([]);
  const [rewardsLoading, setRewardsLoading] = useState(false);
  const [rewardsError, setRewardsError] = useState<string | null>(null);

  const loadCards = useCallback(async (id: string) => {
    const trimmed = id.trim();
    if (!trimmed) {
      setCardsError("Please enter a customer ID.");
      setCards([]);
      return;
    }

    setCardsLoading(true);
    setCardsError(null);

    try {
      const result = await getCustomerCards(trimmed);
      const enriched = await Promise.all(
        result.map(async (card) => {
          const creditLimit = await getApplicationCreditLimit(card.applicationId);
          return {
            ...card,
            maskedNumber: maskCardNumber(card.id),
            creditLimit,
            status: "Active",
          };
        }),
      );
      setCards(enriched);
      if (enriched.length === 1) {
        setSelectedCardId(enriched[0].id);
      }
    } catch (err) {
      setCards([]);
      setCardsError(
        err instanceof Error ? err.message : "Failed to load customer cards",
      );
    } finally {
      setCardsLoading(false);
    }
  }, []);

  const loadRewards = useCallback(async (id: string) => {
    const trimmed = id.trim();
    if (!trimmed) {
      setRewardsError("Please enter a customer ID.");
      setRewards([]);
      return;
    }

    setRewardsLoading(true);
    setRewardsError(null);

    try {
      const result = await getCustomerRewards(trimmed);
      setRewards(result);
    } catch (err) {
      setRewards([]);
      setRewardsError(
        err instanceof Error ? err.message : "Failed to load rewards",
      );
    } finally {
      setRewardsLoading(false);
    }
  }, []);

  function handleLookupCards(event: FormEvent) {
    event.preventDefault();
    setRewardsCustomerId(customerId);
    void loadCards(customerId);
  }

  async function handleSimulate(event: FormEvent) {
    event.preventDefault();
    setSimulating(true);
    setSimulateError(null);
    setTransactionResult(null);

    try {
      const result = await simulateTransaction(selectedCardId.trim(), {
        merchantName: merchantName.trim(),
        amount: Number(amount),
        currency: currency.trim().toUpperCase(),
      });
      setTransactionResult(result);
      if (customerId.trim()) {
        void loadRewards(customerId);
      }
    } catch (err) {
      setSimulateError(
        err instanceof Error ? err.message : "Failed to simulate transaction",
      );
    } finally {
      setSimulating(false);
    }
  }

  function handleLoadRewards(event: FormEvent) {
    event.preventDefault();
    void loadRewards(rewardsCustomerId);
  }

  return (
    <div>
      <PageHeader
        title="Spend & Rewards"
        subtitle="View virtual cards, simulate spend, and track cashback rewards."
      />

      <Card style={{ marginBottom: "1.5rem", background: "var(--color-surface-muted, #f8fafc)" }}>
        <p style={{ margin: 0, fontSize: "0.9375rem", lineHeight: 1.5 }}>
          Submit an application in Onboarding first. If approved, a customer/card
          will be created. Use that customer ID here to view cards and simulate
          spend.
        </p>
      </Card>

      <Card style={{ marginBottom: "1.5rem" }}>
        <h2 style={{ margin: "0 0 1rem", fontSize: "1.125rem" }}>
          Customer / card lookup
        </h2>
        <form
          onSubmit={handleLookupCards}
          style={{ display: "flex", gap: "0.75rem", alignItems: "flex-end", marginBottom: "1rem" }}
        >
          <div style={{ flex: 1 }}>
            <TextInput
              label="Customer ID"
              name="customerId"
              value={customerId}
              onChange={(e) => setCustomerId(e.target.value)}
              placeholder="Same as application ID after approval"
            />
          </div>
          <Button type="submit" disabled={cardsLoading}>
            Look up cards
          </Button>
        </form>

        {cardsLoading && <LoadingState message="Loading cards…" />}

        {!cardsLoading && cardsError && (
          <ErrorState title="Unable to load cards" message={cardsError} />
        )}

        {!cardsLoading && !cardsError && cards.length === 0 && customerId && (
          <p style={{ margin: 0, color: "var(--color-text-muted)" }}>
            No cards found for this customer. Ensure the application was approved
            and CardService is running.
          </p>
        )}

        {!cardsLoading && !cardsError && cards.length > 0 && (
          <div style={{ display: "grid", gap: "1rem" }}>
            {cards.map((card) => (
              <div
                key={card.id}
                style={{
                  border: "1px solid var(--color-border)",
                  borderRadius: "0.5rem",
                  padding: "1rem",
                }}
              >
                <dl style={{ margin: 0, display: "grid", gap: "0.5rem" }}>
                  <div>
                    <dt style={{ fontWeight: 600 }}>Card ID</dt>
                    <dd style={{ margin: "0.25rem 0 0" }}>
                      <code>{card.id}</code>
                    </dd>
                  </div>
                  <div>
                    <dt style={{ fontWeight: 600 }}>Application ID</dt>
                    <dd style={{ margin: "0.25rem 0 0" }}>{card.applicationId}</dd>
                  </div>
                  <div>
                    <dt style={{ fontWeight: 600 }}>Masked card number</dt>
                    <dd style={{ margin: "0.25rem 0 0" }}>{card.maskedNumber}</dd>
                  </div>
                  <div>
                    <dt style={{ fontWeight: 600 }}>Credit limit</dt>
                    <dd style={{ margin: "0.25rem 0 0" }}>
                      {card.creditLimit != null
                        ? `£${card.creditLimit.toLocaleString()}`
                        : "—"}
                    </dd>
                  </div>
                  <div>
                    <dt style={{ fontWeight: 600 }}>Status</dt>
                    <dd style={{ margin: "0.25rem 0 0" }}>{card.status}</dd>
                  </div>
                </dl>
                <div style={{ marginTop: "0.75rem" }}>
                  <Button
                    type="button"
                    onClick={() => setSelectedCardId(card.id)}
                  >
                    Use for simulation
                  </Button>
                </div>
              </div>
            ))}
          </div>
        )}
      </Card>

      <Card style={{ marginBottom: "1.5rem" }}>
        <h2 style={{ margin: "0 0 1rem", fontSize: "1.125rem" }}>
          Simulate transaction
        </h2>
        <form onSubmit={handleSimulate}>
          <div style={{ display: "grid", gap: "1rem" }}>
            <TextInput
              label="Card ID"
              name="cardId"
              value={selectedCardId}
              onChange={(e) => setSelectedCardId(e.target.value)}
              placeholder="Select a card above or paste a card ID"
              required
            />
            <TextInput
              label="Merchant name"
              name="merchantName"
              value={merchantName}
              onChange={(e) => setMerchantName(e.target.value)}
              required
              maxLength={200}
            />
            <TextInput
              label="Amount"
              name="amount"
              type="number"
              min="0.01"
              step="0.01"
              value={amount}
              onChange={(e) => setAmount(e.target.value)}
              required
            />
            <TextInput
              label="Currency"
              name="currency"
              value={currency}
              onChange={(e) => setCurrency(e.target.value)}
              maxLength={3}
              required
            />
            <div>
              <Button type="submit" disabled={simulating}>
                {simulating ? "Simulating…" : "Simulate transaction"}
              </Button>
            </div>
          </div>
        </form>

        {simulateError && (
          <div style={{ marginTop: "1rem" }}>
            <ErrorState title="Simulation failed" message={simulateError} />
          </div>
        )}

        {transactionResult && (
          <div
            style={{
              marginTop: "1rem",
              borderTop: "1px solid var(--color-border)",
              paddingTop: "1rem",
            }}
          >
            <p style={{ margin: "0 0 0.75rem" }}>
              <strong>Transaction created</strong>
            </p>
            <dl style={{ margin: 0, display: "grid", gap: "0.5rem" }}>
              <div>
                <dt style={{ fontWeight: 600 }}>Transaction ID</dt>
                <dd style={{ margin: "0.25rem 0 0" }}>
                  <code>{transactionResult.transactionId}</code>
                </dd>
              </div>
              <div>
                <dt style={{ fontWeight: 600 }}>Card ID</dt>
                <dd style={{ margin: "0.25rem 0 0" }}>{transactionResult.cardId}</dd>
              </div>
              <div>
                <dt style={{ fontWeight: 600 }}>Merchant</dt>
                <dd style={{ margin: "0.25rem 0 0" }}>{transactionResult.merchantName}</dd>
              </div>
              <div>
                <dt style={{ fontWeight: 600 }}>Amount</dt>
                <dd style={{ margin: "0.25rem 0 0" }}>
                  {transactionResult.amount} {transactionResult.currency}
                </dd>
              </div>
              <div>
                <dt style={{ fontWeight: 600 }}>Captured at</dt>
                <dd style={{ margin: "0.25rem 0 0" }}>
                  {new Date(transactionResult.capturedAt).toLocaleString()}
                </dd>
              </div>
            </dl>
          </div>
        )}
      </Card>

      <Card>
        <h2 style={{ margin: "0 0 1rem", fontSize: "1.125rem" }}>Rewards ledger</h2>
        <form
          onSubmit={handleLoadRewards}
          style={{ display: "flex", gap: "0.75rem", alignItems: "flex-end", marginBottom: "1rem" }}
        >
          <div style={{ flex: 1 }}>
            <TextInput
              label="Customer ID"
              name="rewardsCustomerId"
              value={rewardsCustomerId}
              onChange={(e) => setRewardsCustomerId(e.target.value)}
              placeholder="Reuse customer ID from lookup"
            />
          </div>
          <Button type="submit" disabled={rewardsLoading}>
            Load rewards
          </Button>
        </form>

        {rewardsLoading && <LoadingState message="Loading rewards…" />}

        {!rewardsLoading && rewardsError && (
          <ErrorState title="Unable to load rewards" message={rewardsError} />
        )}

        {!rewardsLoading && !rewardsError && rewards.length === 0 && rewardsCustomerId && (
          <p style={{ margin: 0, color: "var(--color-text-muted)" }}>
            No rewards yet. Simulate a transaction and wait a few seconds for
            RewardsService to process the event.
          </p>
        )}

        {!rewardsLoading && !rewardsError && rewards.length > 0 && (
          <div style={{ display: "grid", gap: "1rem" }}>
            {rewards.map((reward) => (
              <div
                key={reward.id}
                style={{
                  border: "1px solid var(--color-border)",
                  borderRadius: "0.5rem",
                  padding: "1rem",
                }}
              >
                <dl style={{ margin: 0, display: "grid", gap: "0.5rem" }}>
                  <div>
                    <dt style={{ fontWeight: 600 }}>Transaction ID</dt>
                    <dd style={{ margin: "0.25rem 0 0" }}>
                      <code>{reward.transactionId}</code>
                    </dd>
                  </div>
                  <div>
                    <dt style={{ fontWeight: 600 }}>Cashback amount</dt>
                    <dd style={{ margin: "0.25rem 0 0" }}>
                      {reward.amount} {reward.currency}
                    </dd>
                  </div>
                  <div>
                    <dt style={{ fontWeight: 600 }}>Posted at</dt>
                    <dd style={{ margin: "0.25rem 0 0" }}>
                      {new Date(reward.postedAt).toLocaleString()}
                    </dd>
                  </div>
                </dl>
              </div>
            ))}
          </div>
        )}
      </Card>
    </div>
  );
}
