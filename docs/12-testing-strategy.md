# Testing Strategy

## 1. Purpose

This document defines the testing strategy for Shared Platform microservices.

The goal is to ensure correctness, reliability, security, compatibility, and maintainability across independently developed and deployed services.

## 2. Testing Principles

- Every service must have an independent test suite.
- Tests must be repeatable and deterministic.
- Business logic should be tested without infrastructure dependencies.
- Integration tests should use realistic infrastructure where practical.
- Service contracts must be validated.
- Critical workflows must be tested across service boundaries.
- Tests must run automatically in CI pipelines.
- Production deployments must depend on successful validation.

## 3. Testing Pyramid

The testing strategy follows a layered approach.

### Unit Tests

Test individual classes, methods, and business rules.

Unit tests should be fast and isolated.

### Integration Tests

Test interactions between application components and infrastructure dependencies.

Examples include database operations, message publishing, and HTTP endpoints.

### Contract Tests

Verify that service providers and consumers agree on API and message contracts.

### End-to-End Tests

Validate complete workflows across multiple services.

### Performance Tests

Evaluate throughput, latency, resource utilization, and behavior under load.

## 4. Technology Stack

| Area | Technology | Purpose |
|---|---|---|
| Unit Testing | xUnit | .NET unit tests |
| Assertions | FluentAssertions or native assertions | Test assertions |
| Mocking | NSubstitute | Test doubles |
| Integration Testing | ASP.NET Core TestServer / WebApplicationFactory | HTTP integration tests |
| Infrastructure Testing | Testcontainers for .NET | Real dependency containers |
| Contract Testing | Pact | Consumer-provider contract validation |
| End-to-End Testing | Playwright | Browser-based workflow testing |
| Load Testing | k6 | Performance and load testing |
| Architecture Testing | NetArchTest | Architecture dependency validation |

Tool selection may evolve as implementation requirements become clearer.

## 5. Unit Testing

Each service must test its domain and application logic.

Examples:

- Identity validation rules.
- Token-related application behavior.
- Notification template selection.
- Storage metadata validation.
- Configuration validation.
- Background job execution rules.

Unit tests must not require a running PostgreSQL server, RabbitMQ, Redis, or external services.

Tests should cover:

- Normal behavior.
- Invalid input.
- Boundary conditions.
- Expected failures.
- Domain invariants.

## 6. Integration Testing

Integration tests verify interactions between application components.

Examples:

- API endpoint behavior.
- Authentication and authorization middleware.
- EF Core persistence.
- Database transactions.
- RabbitMQ message publishing.
- Message consumer behavior.
- Redis integration.
- Dependency injection configuration.

Testcontainers for .NET may be used to run real PostgreSQL, RabbitMQ, and Redis containers during integration tests.

Infrastructure dependencies should be isolated from production data.

## 7. Database Testing

Database tests should use PostgreSQL when validating PostgreSQL-specific behavior.

Tests should verify:

- Entity configurations.
- Constraints and indexes.
- Transactions.
- Migrations.
- Query behavior.
- Concurrency handling.
- Data persistence.

EF Core InMemory must not be treated as a substitute for relational database integration testing.

Each service must test its own database configuration and migrations.

## 8. API Testing

API tests should verify:

- HTTP status codes.
- Request validation.
- Response schemas.
- Problem Details responses.
- Authentication requirements.
- Authorization rules.
- Pagination and filtering.
- Rate limiting.
- API versioning.

OpenAPI contracts should be validated as part of the CI pipeline.

## 9. Contract Testing

Microservices must avoid accidental breaking changes in their communication contracts.

Contract testing should cover:

- HTTP request and response contracts.
- Event schemas.
- Required and optional fields.
- Event version compatibility.
- Consumer expectations.

Pact may be used for HTTP consumer-provider contracts.

Asynchronous message contracts should also have schema compatibility tests.

Provider verification should run before publishing a release.

## 10. Messaging Tests

RabbitMQ integration tests should verify:

- Message publishing.
- Consumer processing.
- Duplicate message handling.
- Idempotency.
- Retry behavior.
- Dead Letter Queue routing.
- Outbox publishing.
- Inbox deduplication.

Tests must not assume that message delivery occurs exactly once.

Consumers must be safe against duplicate delivery.

## 11. End-to-End Testing

End-to-end tests validate complete user or system workflows.

Examples:

- Client application authentication through Identity.
- Access token validation by a protected service.
- User registration followed by notification delivery.
- File upload and metadata processing.
- Background job execution.

Playwright may be used for browser-based tests when consumer applications are available.

Service-level API workflows may also be tested without a browser.

## 12. Performance Testing

Performance tests evaluate service behavior under realistic workloads.

k6 may be used to test:

- Request throughput.
- Response latency.
- Concurrent users.
- Error rates.
- Resource utilization.
- Recovery after temporary load spikes.

Performance targets must be defined from actual requirements.

Load testing must run against isolated non-production environments.

## 13. Architecture Testing

Architecture tests enforce structural rules.

Examples:

- Domain projects must not depend on Infrastructure.
- Domain projects must not depend on Presentation.
- Application projects must not depend on API hosts.
- Infrastructure implements application abstractions.
- Services must not reference another service's internal persistence layer.
- Shared packages must not contain business-specific logic.

NetArchTest may be used to automate dependency rule validation.

## 14. Security Testing

Security validation should include:

- Authentication tests.
- Authorization tests.
- Token validation tests.
- Input validation.
- Rate-limit tests.
- Dependency vulnerability scanning.
- Container image scanning.
- Secret detection.
- Common API security checks.

Security tests must verify that unauthorized requests cannot access protected resources.

## 15. Test Data and Isolation

Tests must use isolated data and predictable environments.

Rules:

- Never use production credentials or production data.
- Generate test data explicitly.
- Clean up resources after tests.
- Avoid dependencies between unrelated tests.
- Use unique identifiers where necessary.
- Keep tests independent of execution order.

## 16. CI Pipeline Integration

Each service pipeline should execute:

1. Restore dependencies.
2. Build the service.
3. Run formatting and static analysis.
4. Run unit tests.
5. Run integration tests.
6. Validate API and message contracts.
7. Run architecture tests.
8. Publish test results.
9. Build the Docker image after required checks pass.

Expensive performance and end-to-end tests may run in dedicated pipeline stages.

## 17. Test Environments

### Local Development

- Fast unit tests.
- Local integration tests.
- Docker-based dependencies.

### CI

- Automated isolated test environments.
- Repeatable test execution.
- Test result collection.

### Staging

- Cross-service integration.
- End-to-end workflows.
- Smoke tests.
- Release validation.
- Performance checks where appropriate.

### Production

- Health checks.
- Deployment smoke tests.
- Monitoring and alerting.

Destructive automated tests must never run against production data.

## 18. Initial Implementation Strategy

The initial implementation will prioritize:

- xUnit.
- ASP.NET Core WebApplicationFactory.
- Testcontainers for .NET.
- PostgreSQL integration tests.
- Architecture tests.
- API contract validation.
- Automated GitHub Actions pipelines.

Pact, Playwright, and k6 will be introduced when their corresponding consumer applications and workflows are available.

## 19. Future Improvements

Potential improvements include:

- Mutation testing.
- Chaos engineering.
- Automated API compatibility reports.
- Advanced security testing.
- Continuous performance regression testing.
- Test coverage quality gates.
- Automated dependency architecture reports.
