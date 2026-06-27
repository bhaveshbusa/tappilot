# Event flow

TapPilot's core workflow is **asynchronous and event-driven**. HTTP calls initiate work; downstream services react to integration events published through RabbitMQ via MassTransit.

## End-to-end sequence

```mermaid
sequenceDiagram
    participant Client
    participant ApplicationService
    participant RabbitMQ
    participant DecisionEngine
    participant CardService
    participant RewardsService
    participant AuditService

    Client->>ApplicationService: POST /applications
    ApplicationService->>ApplicationService: Persist (Submitted)
    ApplicationService->>RabbitMQ: ApplicationSubmitted
    RabbitMQ->>DecisionEngine: ApplicationSubmitted
    RabbitMQ->>AuditService: ApplicationSubmitted

    DecisionEngine->>DecisionEngine: Evaluate rules
    DecisionEngine->>RabbitMQ: ApplicationApproved | Rejected | ManualReview
    RabbitMQ->>ApplicationService: Decision event
    RabbitMQ->>AuditService: Decision event

    alt Approved
        RabbitMQ->>CardService: ApplicationApproved
        CardService->>CardService: Create card
        CardService->>RabbitMQ: CardCreated
        RabbitMQ->>AuditService: CardCreated
    end

    Client->>CardService: POST .../transactions/simulate
    CardService->>RabbitMQ: TransactionCaptured
    RabbitMQ->>RewardsService: TransactionCaptured
    RabbitMQ->>AuditService: TransactionCaptured
    RewardsService->>RewardsService: 1% cashback
    RewardsService->>RabbitMQ: RewardPosted
    RabbitMQ->>AuditService: RewardPosted
```

## Integration events

| Event | Published by | Consumed by |
|-------|--------------|-------------|
| `ApplicationSubmitted` | ApplicationService | DecisionEngineService, AuditService |
| `ApplicationApproved` | DecisionEngineService | ApplicationService, CardService, AuditService |
| `ApplicationRejected` | DecisionEngineService | ApplicationService, AuditService |
| `ApplicationReferredForManualReview` | DecisionEngineService | ApplicationService, AuditService |
| `CardCreated` | CardService | AuditService |
| `TransactionCaptured` | CardService | RewardsService, AuditService |
| `RewardPosted` | RewardsService | AuditService |

Event types live in `TapPilot.Contracts/Events/`.

## Underwriting rules

DecisionEngineService evaluates each `ApplicationSubmitted` message:

| Outcome | Rule |
|---------|------|
| **Approved** | Monthly revenue ≥ 20,000 **and** requested credit limit ≤ 25% of monthly revenue **and** company age ≥ 18 months |
| **Rejected** | Monthly revenue < 5,000 **or** company age < 6 months |
| **ManualReview** | Everything else |

These are deterministic demo rules — not real credit decisions.

## Idempotency

Consumers that create side effects check for existing records before processing, and handle concurrent duplicate inserts:

| Consumer | Idempotency key | Behaviour |
|----------|-----------------|-----------|
| DecisionEngine (`ApplicationSubmitted`) | `ApplicationId` | Skip if decision already exists |
| CardService (`ApplicationApproved`) | `ApplicationId` | Skip if card already exists |
| RewardsService (`TransactionCaptured`) | `TransactionId` | Skip if reward already exists |
| ApplicationService (decision events) | `ApplicationId` | Update status if application exists |

Duplicate messages are safe to retry — at most one decision, card, or reward is created per key.

## MassTransit endpoint naming

When **multiple services** consume the **same event type**, each service must register a **distinct receive endpoint name**. Otherwise MassTransit/RabbitMQ treats them as competing consumers on one queue — only one service receives each message.

Example: `ApplicationApproved` is consumed by ApplicationService and CardService. Each registers an explicit endpoint name:

- `application-service-application-approved`
- `card-service-application-approved`

Audit consumers use separate consumer types with default endpoint names (one queue per consumer class).

See [ADR 0002](../adr/0002-event-driven-architecture.md) for the full lesson learned.

## Example curl walkthrough

### Auto-approve

```bash
curl -X POST http://localhost:5001/applications \
  -H "Content-Type: application/json" \
  -d '{
    "companyName": "Acme Consulting Ltd",
    "companyNumber": "12345678",
    "monthlyRevenue": 30000,
    "requestedCreditLimit": 5000,
    "companyAgeMonths": 24
  }'
```

Save the returned `applicationId`. After a few seconds:

```bash
curl http://localhost:5001/applications/{applicationId}
curl http://localhost:5003/customers/{applicationId}/cards
curl -X POST http://localhost:5003/cards/{cardId}/transactions/simulate \
  -H "Content-Type: application/json" \
  -d '{"merchantName": "AWS", "amount": 100.00, "currency": "GBP"}'
curl http://localhost:5004/customers/{applicationId}/rewards
curl http://localhost:5002/audit/applications/{applicationId}
```

### Manual review

Monthly revenue 10,000, credit limit 2,000, company age 12 months → **ManualReview**.

### Rejection

Monthly revenue 3,000 or company age under 6 months → **Rejected**.

## Eventual consistency

There is no synchronous "submit and get approved" response. The UI and API clients should:

- Poll application status, or refresh after a short delay
- Wait a few seconds after approval before expecting cards
- Wait a few seconds after transaction simulation before expecting rewards

This mirrors real fintech workflows where downstream processing is asynchronous.
