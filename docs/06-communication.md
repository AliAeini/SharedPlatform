# Communication Architecture

## 1. Overview

The platform supports synchronous and asynchronous communication.

Services must use the communication method appropriate for each operation.

## 2. Synchronous Communication

HTTP REST APIs are used when an immediate response is required.

Examples:
- Authentication.
- Token issuance.
- Configuration retrieval.
- File upload authorization.
- User information retrieval when required.

Internal HTTP communication must use authenticated service identities.

## 3. Asynchronous Communication

RabbitMQ is the initial message broker.

It is used for:
- Domain events.
- Integration events.
- Background processing.
- Cross-service notifications.
- Event-driven workflows.

## 4. Event Architecture

Events represent facts that have already occurred.

Initial events include:

- UserRegistered
- EmailVerificationRequested
- PasswordChanged
- AccountLocked
- FileUploaded
- ConfigurationChanged

## 5. Event Envelope

Every integration event must include:

- EventId
- EventType
- EventVersion
- OccurredAt
- Producer
- CorrelationId
- Data

Sensitive credentials and authentication tokens must never be included in events.

## 6. RabbitMQ Standards

- Use durable exchanges where required.
- Use durable queues for important messages.
- Use persistent messages for reliable delivery.
- Define explicit routing keys.
- Configure dead-letter queues.
- Configure retry policies.
- Monitor queue depth and consumer health.

## 7. Transactional Outbox

Services that publish important integration events must use the Transactional Outbox pattern.

Business data changes and outgoing event records must be committed in the same database transaction.

A background publisher delivers pending events to RabbitMQ.

## 8. Consumer Reliability

Consumers must:

- Be idempotent.
- Handle duplicate messages.
- Validate message contracts.
- Support controlled retries.
- Avoid acknowledging messages before successful processing.
- Handle permanently failed messages through dead-letter queues.

## 9. Event Versioning

- Every event has an explicit version.
- Breaking changes require a new version.
- Consumers must validate supported versions.
- Event contracts must remain backward compatible whenever possible.

## 10. Synchronous Communication Reliability

HTTP clients must implement:

- Timeouts.
- Controlled retries for transient failures.
- Circuit breakers where appropriate.
- Correlation IDs.
- Structured error handling.

Retries must not blindly repeat non-idempotent operations.

## 11. Service Discovery

Development environments may use Docker Compose service names.

Production environments may use DNS-based service discovery or an orchestration platform.

## 12. Security

- Authenticate service-to-service requests.
- Protect RabbitMQ connections.
- Use separate credentials and permissions.
- Encrypt communication in production.
- Never expose RabbitMQ publicly without a specific security design.

## 13. Monitoring

Monitor:

- Message publishing failures.
- Consumer failures.
- Queue depth.
- Dead-letter queue size.
- Processing latency.
- Retry counts.

## 14. Architectural Rules

- Avoid synchronous call chains across multiple services.
- Prefer asynchronous events for independent workflows.
- Never share databases to exchange data.
- Treat message delivery as potentially duplicated.
- Design for eventual consistency.
