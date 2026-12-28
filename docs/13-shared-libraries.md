# Shared Libraries Strategy

## 1. Purpose

This document defines how reusable technical libraries are designed, developed, versioned, and distributed across Shared Platform microservices.

The goal is to reduce duplicated infrastructure code without creating tight coupling between independently deployable services.

## 2. Core Principles

- Shared libraries must contain reusable technical capabilities.
- Business logic belongs to the service that owns it.
- Services must remain independently buildable and deployable.
- Shared libraries must have explicit ownership.
- Dependencies must be minimal and intentional.
- Shared library releases must be versioned.
- Breaking changes must be managed carefully.
- A shared library must not become a central dependency for unrelated business capabilities.

## 3. Shared Library Categories

### SharedKernel

Contains only fundamental abstractions that are genuinely common across services.

Potential contents:

- Strongly typed identifiers where justified.
- Minimal domain primitives.
- Common result abstractions where useful.

SharedKernel must remain small.

It must not contain service-specific entities or business rules.

### BuildingBlocks

Contains reusable technical infrastructure components.

Potential contents:

- Dependency injection extensions.
- Common configuration helpers.
- Resilience abstractions.
- Messaging abstractions.
- Common infrastructure integration patterns.

### Observability

Contains reusable observability configuration.

Potential contents:

- OpenTelemetry registration.
- Logging configuration.
- Trace context propagation.
- Common telemetry enrichment.

### Messaging

Contains reusable messaging infrastructure.

Potential contents:

- RabbitMQ integration.
- Message serialization.
- Event envelope contracts.
- Outbox and Inbox infrastructure abstractions.
- Consumer registration helpers.

It must not contain business-specific event handlers.

### ApiConventions

Contains reusable HTTP API conventions.

Potential contents:

- Problem Details configuration.
- Common API response conventions.
- OpenAPI configuration helpers.
- API versioning conventions.
- Consistent exception handling.

### Security

Contains reusable technical security integrations.

Potential contents:

- Token validation configuration.
- Authentication registration helpers.
- Authorization integration abstractions.
- Security-related middleware.

It must not contain application-specific role or permission definitions.

### Testing

Contains reusable testing utilities.

Potential contents:

- Test fixtures.
- Testcontainers configuration helpers.
- Shared test data builders.
- Common integration testing utilities.

Production services must not depend on test-only libraries.

## 4. What Must Not Be Shared

The following items belong to individual services:

- Domain entities.
- Aggregate roots.
- Business rules.
- Service-specific repositories.
- DbContext implementations.
- Database migrations.
- Internal application commands and queries.
- Internal DTOs.
- Business-specific validation rules.
- Business-specific authorization policies.

For example, Identity's user entity must not become a shared domain entity used by Notification or Storage.

## 5. Service Contracts

Services communicate through explicit contracts.

HTTP APIs and asynchronous event contracts are the integration boundaries.

Shared contract packages may be introduced when multiple consumers need stable, explicitly versioned contracts.

A shared contract package must not expose internal domain models or database entities.

Event contracts should evolve with compatibility in mind.

## 6. Package Distribution

.NET shared libraries should be distributed as NuGet packages when reuse across independent repositories is required.

The initial package registry may be GitHub Packages.

Package naming should follow a consistent convention:

    SharedPlatform.BuildingBlocks
    SharedPlatform.Observability
    SharedPlatform.Messaging
    SharedPlatform.ApiConventions
    SharedPlatform.Security
    SharedPlatform.Testing

Packages must have explicit versions.

Production builds must use controlled package versions rather than floating versions.

## 7. Versioning Strategy

Shared packages should follow Semantic Versioning.

- MAJOR: Breaking changes.
- MINOR: Backward-compatible functionality.
- PATCH: Backward-compatible bug fixes.

A service should upgrade shared packages intentionally.

A package release must not automatically force all services to upgrade immediately.

Compatibility should be documented for breaking changes.

## 8. Dependency Management

Shared libraries must follow strict dependency rules.

- Avoid unnecessary third-party dependencies.
- Avoid circular references.
- Avoid references to service-specific projects.
- Keep framework-specific integrations isolated where practical.
- Do not force every service to use every shared package.
- Avoid creating a single package that contains unrelated capabilities.

A service should reference only the packages it actually needs.

## 9. Architecture Boundaries

Shared libraries must not violate Clean Architecture boundaries.

Examples:

- Domain libraries must not depend on Infrastructure.
- Infrastructure integrations should be isolated from domain abstractions.
- API conventions must not depend on service-specific business logic.
- Testing libraries must not be production dependencies.

Services must remain independent of one another's internal implementation.

## 10. Repository Strategy

The initial repository strategy is:

- SharedPlatform: platform architecture and shared documentation.
- SharedPlatform.BuildingBlocks: reusable technical packages.
- SharedPlatform.Identity: Identity Service.
- SharedPlatform.Notification: Notification Service.
- SharedPlatform.Audit: Audit Service.
- SharedPlatform.Storage: Storage Service.
- SharedPlatform.Configuration: Configuration Service.
- SharedPlatform.Jobs: Background Jobs Service.

Each service repository owns its implementation and release lifecycle.

Shared libraries have their own release lifecycle.

## 11. Change Management

Changes to shared libraries should follow this process:

1. Identify the reusable technical requirement.
2. Verify that multiple services genuinely need it.
3. Define the public API.
4. Add unit and integration tests.
5. Check compatibility with existing consumers.
6. Publish a versioned package.
7. Upgrade consuming services independently.

A shared library must not be created merely to avoid a small amount of duplicated code.

## 12. Initial Implementation Strategy

The initial implementation should remain intentionally small.

Start with only the abstractions and packages needed by the first service.

Identity Service should be implemented without waiting for every planned shared library.

Additional packages should be extracted when a real reuse requirement appears.

## 13. Future Improvements

Potential improvements include:

- Automated NuGet package publishing.
- Package vulnerability scanning.
- API compatibility checks.
- Package provenance and signing.
- Automated dependency update reports.
- Internal package documentation.
- Shared package adoption monitoring.
