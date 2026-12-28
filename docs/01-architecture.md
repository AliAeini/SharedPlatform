# Shared Platform – Architecture

## 1. Architectural Style

The platform follows a Microservices Architecture combined with Clean Architecture principles.

Each microservice is an independently deployable application with its own responsibilities, data ownership, API contracts and infrastructure requirements.

## 2. High-Level Architecture

The platform consists of three main layers:

### 2.1 Consumer Applications
Applications that consume shared platform services.

Examples:
- Marketplace
- E-commerce
- ERP
- SaaS Applications

### 2.2 Shared Microservices

- Identity Service
- Notification Service
- Logging and Audit Service
- Storage Service
- Configuration Service
- Background Jobs Service
- API Gateway

### 2.3 Infrastructure

- PostgreSQL
- Redis
- RabbitMQ
- MinIO
- Docker
- OpenTelemetry

## 3. Microservice Independence

Every microservice must:

- Own its business logic.
- Own its database.
- Expose independent APIs.
- Have independent deployment capabilities.
- Maintain its own configuration.
- Avoid direct database access to other services.
- Communicate through documented contracts.

## 4. Communication Architecture

Two communication patterns are supported.

### 4.1 Synchronous Communication

HTTP REST APIs are used when an immediate response is required.

Examples:
- User authentication.
- Token validation through local cryptographic verification.
- File upload authorization.
- Configuration retrieval.

### 4.2 Asynchronous Communication

RabbitMQ is used for event-driven communication and background processing.

Examples:
- UserRegistered
- EmailVerificationRequested
- NotificationRequested
- FileProcessingRequested
- AuditEventCreated

Consumers must support idempotent processing and retry handling.

## 5. Identity Architecture

Identity Service is the central identity provider.

Responsibilities:

- User registration and authentication.
- Credential management.
- OAuth 2.0.
- OpenID Connect.
- Access token issuance.
- Refresh token management.
- Multi-factor authentication.
- External identity providers.

Each consumer application has an independent client registration.

Applications retain ownership of their business-specific roles and permissions.

## 6. Database Architecture

Each microservice owns its database.

Initial database allocation:

| Service | Database |
|---|---|
| Identity | identity_db |
| Notification | notification_db |
| Logging & Audit | audit_db |
| Storage | storage_db |
| Configuration | configuration_db |
| Background Jobs | jobs_db |

A shared PostgreSQL server may host multiple isolated databases initially.

No service may query another service's database directly.

## 7. Security Architecture

Security requirements:

- HTTPS for external communication.
- OAuth 2.0 and OpenID Connect.
- Short-lived access tokens.
- Secure refresh token rotation.
- Client credentials for service-to-service authentication.
- Least-privilege access.
- Secret management outside source code.
- Input validation.
- Rate limiting.
- Audit logging for sensitive operations.

Consumer applications validate access tokens using trusted signing keys and token metadata.

## 8. API Gateway

YARP will be used as the API Gateway.

Responsibilities:

- Request routing.
- Rate limiting integration.
- Centralized external entry point.
- Request forwarding.
- Basic traffic management.

Internal service communication must not depend unnecessarily on the API Gateway.

## 9. Observability

OpenTelemetry will provide standardized telemetry collection.

The platform will support:

- Distributed tracing.
- Metrics.
- Structured logging.
- Health checks.
- Correlation IDs.

Operational logs and security audit records are treated as separate concerns.

## 10. Deployment Architecture

The platform supports:

### Centralized Deployment
Multiple services run on shared infrastructure.

### Independent Deployment
Services can run on separate servers or environments.

Each service must support independent Docker-based deployment.

## 11. Reliability Principles

- Health checks.
- Retry policies.
- Timeout management.
- Circuit breakers where appropriate.
- Idempotent message processing.
- Dead-letter queues.
- Transactional Outbox for reliable event publishing.

## 12. Architecture Evolution

The architecture must remain extensible.

New services should be added without requiring changes to unrelated services.

Shared contracts must be versioned and backward compatibility must be considered.

## 13. Initial Implementation Priority

1. Identity Service
2. Notification Service
3. Logging and Audit Service
4. Storage Service
5. Configuration Service
6. API Gateway
7. Background Jobs Service