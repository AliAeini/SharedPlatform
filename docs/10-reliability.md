# Reliability and Resilience

## 1. Purpose

This document defines reliability principles and resilience patterns for Shared Platform.

The platform must tolerate temporary failures, isolate unhealthy dependencies, and prevent failures in one service from cascading into unrelated services.

## 2. Reliability Principles

- Each service must handle dependency failures gracefully.
- Temporary failures must not cause uncontrolled retry storms.
- Services must use explicit timeouts for remote calls.
- Asynchronous operations must support reliable message processing.
- Critical operations must be designed for idempotency.
- Failure isolation must be considered at service boundaries.
- Recovery procedures must be documented and tested.

## 3. Timeouts

Every remote operation must have a defined timeout.

Timeouts should be configured for:

- HTTP requests
- Database operations
- Redis operations
- RabbitMQ operations
- External provider calls

Timeout values must reflect the expected behavior of each dependency.

A timeout should prevent a service from waiting indefinitely for an unavailable dependency.

## 4. Retry Policies

Retry may be used for temporary failures such as:

- Network interruptions
- Temporary service unavailability
- Transient database errors
- Temporary external provider failures

Retry policies must:

- Use bounded retry attempts.
- Apply exponential backoff where appropriate.
- Add jitter to reduce synchronized retry behavior.
- Respect operation deadlines.
- Avoid retrying permanent failures.
- Avoid retrying non-idempotent operations unless protected against duplicate effects.

Retries should not multiply across multiple service layers without an explicit strategy.

## 5. Circuit Breaker

Circuit Breaker protects a service from repeatedly calling an unhealthy dependency.

It has three common states:

### Closed

Requests are allowed normally.

### Open

Requests are rejected or fail fast because the dependency is considered unhealthy.

### Half-Open

A limited number of test requests are allowed to determine whether the dependency has recovered.

Circuit Breakers should be configured according to the dependency's expected behavior.

## 6. Bulkhead Isolation

Bulkhead isolation prevents one failing dependency or workload from consuming all available resources.

Examples:

- Separate concurrency limits for external provider calls.
- Independent worker concurrency limits.
- Bounded message-processing concurrency.
- Dedicated connection pools where justified.

Resource limits should be based on actual workload and capacity testing.

## 7. Idempotency

An operation is idempotent when repeating it does not create additional unintended effects.

Idempotency is important for:

- Payment-related workflows in consuming applications.
- Registration workflows.
- Notification processing.
- File processing.
- Message consumers.
- Retried HTTP operations.

Where necessary, clients should provide an idempotency key.

The receiving service should persist and validate idempotency information using an appropriate scope and retention policy.

Duplicate requests must not create duplicate business effects.

## 8. RabbitMQ Reliability

Asynchronous messaging must account for delivery failures and duplicate messages.

Consumers should:

- Acknowledge messages only after successful processing.
- Handle duplicate delivery safely.
- Use bounded retry policies.
- Route repeatedly failing messages to a Dead Letter Queue.
- Monitor queue depth and consumer health.
- Preserve relevant correlation and trace context.

Messages should be durable where required, and queues should use appropriate durability and replication settings for the deployment environment.

Publisher confirms should be used where reliable publishing is required.

## 9. Transactional Outbox and Inbox

The Transactional Outbox pattern helps prevent a database update from succeeding while its corresponding event is lost.

The service writes business data and an outgoing event record in the same local database transaction.

A background publisher delivers pending events to RabbitMQ.

The receiving service may use an Inbox or equivalent deduplication mechanism to prevent duplicate processing.

Outbox and Inbox data must have cleanup and retention policies.

## 10. Graceful Degradation

When a non-critical dependency is unavailable, a service should preserve essential functionality where possible.

Examples:

- A temporary notification failure should not necessarily prevent user registration.
- A telemetry backend failure should not normally stop business request processing.
- An unavailable optional external provider should not make unrelated API operations unavailable.

Graceful degradation must never bypass security controls or compromise data integrity.

## 11. Health Checks

Each service should expose:

- Liveness status.
- Readiness status.
- Dependency health where appropriate.

Health checks must distinguish between a process that is running and a service that can safely accept traffic.

A dependency failure should only make the service unready when that dependency is essential for the service's current operation.

## 12. Resource Limits and Capacity

Services and workers should use appropriate limits for:

- CPU
- Memory
- Concurrent requests
- Database connections
- Message processing
- Background jobs

Capacity limits should be measured and adjusted through load testing and production monitoring.

## 13. Failure Isolation

Services must not share databases or depend on another service's internal implementation.

A service failure should not automatically cause unrelated services to stop.

Avoid long synchronous chains of service-to-service calls.

Prefer asynchronous events for workflows that do not require an immediate response.

## 14. Recovery and Disaster Preparedness

Each stateful component must have an appropriate backup and recovery strategy.

Recovery planning should cover:

- PostgreSQL databases.
- RabbitMQ persistent data where required.
- Object storage.
- Configuration and secrets.
- Service deployment artifacts.

Recovery objectives should be defined for each critical service:

- Recovery Time Objective (RTO).
- Recovery Point Objective (RPO).

Backup success alone is insufficient; restore procedures must be tested.

## 15. Initial Implementation

The initial implementation will use:

- Polly resilience strategies for .NET HTTP communication where appropriate.
- Explicit HTTP and database timeouts.
- Bounded retries with exponential backoff and jitter.
- Circuit Breaker for selected remote dependencies.
- Idempotent RabbitMQ consumers.
- Transactional Outbox for reliable event publishing.
- Dead Letter Queues for repeatedly failing messages.
- Health and readiness checks.
- Docker health checks for local infrastructure.

## 16. Future Improvements

Potential improvements include:

- Automated failover strategies.
- Chaos engineering.
- Load and stress testing.
- Multi-zone deployment.
- Advanced queue recovery.
- Service-level objectives and error budgets.
- Automated recovery verification.
