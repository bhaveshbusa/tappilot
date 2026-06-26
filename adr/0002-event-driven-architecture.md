# ADR 0002 — Event-Driven Architecture

## Status

Proposed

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


## Additional note: consumer endpoint naming

When multiple services consume the same published event, each service must use a distinct receive endpoint/queue name.

Using the same endpoint name causes the services to compete for messages on the same queue. That is useful for scaling multiple instances of the same consumer, but incorrect when different services each need their own copy of an event.