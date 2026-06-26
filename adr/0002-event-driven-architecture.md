# ADR 0002 — Event-Driven Architecture

## Status

Accepted

## Context

The core workflow is asynchronous:

Application submitted → decision made → card created → transaction captured → reward posted.

A synchronous chain of HTTP calls would tightly couple services.

## Decision

Use events and a message broker.

Local development uses RabbitMQ with MassTransit.

Cloud deployment can later use Azure Service Bus.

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
