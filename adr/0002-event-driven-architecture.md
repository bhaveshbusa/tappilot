# ADR 0002 — Event-Driven Architecture

## Status

Accepted

## Context

The core workflow is asynchronous:

Application submitted → decision made → card created → transaction captured → reward posted.

A synchronous chain of HTTP calls would tightly couple services.

## Decision

Use events and a message broker.

Local development uses **RabbitMQ with MassTransit**.

Shared registration lives in `TapPilot.ServiceDefaults` (`AddTapPilotMassTransit`).

## Consequences

Positive:

- Services are loosely coupled
- Retries are possible
- The system can tolerate temporary downstream outages
- Event flow resembles real fintech workflows

Negative:

- Eventual consistency
- Need idempotency
- Harder debugging
- Need audit/correlation IDs

## Implementation notes

Integration events are defined in `TapPilot.Contracts/Events/`. Consumers use check-before-insert idempotency with unique business keys. AuditService records all events for traceability.

## Lesson learned: consumer endpoint naming

When multiple services consume the same published event, each service must use a **distinct receive endpoint/queue name**.

Using the same endpoint name causes the services to compete for messages on the same queue. That is correct for scaling multiple instances of the **same** consumer, but incorrect when **different** services each need their own copy of an event.

Example implemented in code: `ApplicationApproved` is consumed by both ApplicationService and CardService, each with an explicit endpoint name:

- `application-service-application-approved`
- `card-service-application-approved`

Without this, only one service would receive each approval message.

## Future (not implemented)

Cloud deployment could later use Azure Service Bus or another managed broker. That migration is not part of the current scope.
