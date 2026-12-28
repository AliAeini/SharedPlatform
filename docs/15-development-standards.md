# Development Standards

## 1. Purpose

This document defines coding standards, project conventions, and development practices for all Shared Platform services and shared libraries.

The goal is to maintain consistent, readable, testable, secure, and maintainable code across independently developed repositories.

## 2. Technology Standards

The initial backend technology standards are:

- Language: C#
- Framework: .NET 10
- ASP.NET Core: .NET 10
- ORM: Entity Framework Core
- Database: PostgreSQL
- Logging: Serilog
- Telemetry: OpenTelemetry
- API Documentation: OpenAPI
- Containerization: Docker

Technology versions must be managed and updated intentionally.

## 3. C# Naming Conventions

Follow standard Microsoft C# naming conventions.

### Types and Namespaces

Use PascalCase for:

- Classes
- Interfaces
- Records
- Structs
- Enums
- Methods
- Properties
- Namespaces

Examples:

    IdentityService
    IUserRepository
    UserRegistrationRequest
    AccountStatus

### Variables and Parameters

Use camelCase for:

- Local variables
- Method parameters
- Private method arguments

Examples:

    userId
    refreshToken
    connectionString

### Constants

Use PascalCase for named constants.

Examples:

    DefaultPageSize
    MaximumRetryCount

Avoid unnecessary abbreviations.

## 4. Project Structure

Services should follow Clean Architecture where it provides meaningful separation.

A typical service structure:

    src/
      Service.Api/
      Service.Domain/
      Service.Application/
      Service.Infrastructure/

    tests/
      Service.UnitTests/
      Service.IntegrationTests/
      Service.ArchitectureTests/

The exact number of projects may vary when service complexity justifies a simpler structure.

### Domain

Contains:

- Entities
- Value Objects
- Domain Events
- Business Rules
- Domain Exceptions

Domain must not depend on Infrastructure or Presentation.

### Application

Contains:

- Use Cases
- Commands and Queries
- Application Services
- Application Interfaces
- Request Validation
- Application DTOs

Application depends on Domain.

### Infrastructure

Contains:

- Database Access
- EF Core Configurations
- External Service Integrations
- Message Broker Integration
- Repository Implementations

Infrastructure implements abstractions defined by inner layers.

### API

Contains:

- HTTP Endpoints or Controllers
- Authentication Configuration
- Dependency Injection Composition
- API Middleware
- HTTP Request and Response Contracts

API must not contain business logic.

## 5. Dependency Rules

Dependencies must point inward.

The intended dependency direction is:

    API -> Application
    Infrastructure -> Application
    Application -> Domain

Domain must remain independent of external infrastructure.

Avoid circular project references.

Use interfaces at architectural boundaries when they provide meaningful decoupling.

## 6. Dependency Injection

Use the built-in .NET Dependency Injection container.

Rules:

- Register dependencies in clear extension methods.
- Prefer constructor injection.
- Avoid service locator patterns.
- Avoid unnecessary global state.
- Use appropriate service lifetimes.
- Do not inject scoped services into singletons.

Common lifetimes:

- Singleton: One instance per application container.
- Scoped: One instance per request scope.
- Transient: A new instance per resolution.

Service lifetime selection must reflect the actual dependency lifecycle.

## 7. Asynchronous Programming

Use async/await for asynchronous I/O operations.

Examples:

- Database access.
- HTTP calls.
- File operations.
- Message publishing and consumption.

Rules:

- Avoid blocking asynchronous operations with `.Result` or `.Wait()`.
- Pass CancellationToken through asynchronous application boundaries.
- Use asynchronous EF Core methods.
- Avoid unnecessary Task.Run for I/O-bound work.
- Do not introduce async methods without asynchronous operations.

## 8. Exception Handling

Use exceptions for exceptional conditions.

Rules:

- Handle exceptions at appropriate boundaries.
- Use domain-specific exceptions when they express meaningful domain failures.
- Do not silently swallow exceptions.
- Do not expose internal exception details to API consumers.
- Use consistent Problem Details responses.
- Preserve exception context when logging.

Expected validation failures should use an explicit validation mechanism rather than relying on exceptions for normal control flow.

## 9. Configuration Management

Use the Options Pattern for structured application configuration.

Rules:

- Keep configuration separate from business logic.
- Validate required configuration at startup.
- Use environment-specific settings.
- Never commit secrets.
- Avoid hardcoded connection strings.
- Document required environment variables.

Production secrets must come from an approved secret management mechanism.

## 10. Logging Standards

Use structured logging.

Rules:

- Use appropriate log levels.
- Include relevant contextual properties.
- Avoid logging sensitive information.
- Avoid excessive logging.
- Include correlation and trace identifiers where available.
- Do not use logging as a replacement for audit records.

## 11. Entity Framework Core Standards

Each service owns its own DbContext and migrations.

Rules:

- Use explicit entity configurations where appropriate.
- Avoid cross-service database references.
- Use asynchronous database operations.
- Define indexes and constraints intentionally.
- Keep migrations within the owning service.
- Avoid unnecessary lazy loading.
- Use transactions for operations requiring atomic persistence.
- Do not run production migrations automatically during application startup.

## 12. Validation Standards

Validate requests at application boundaries.

Validation should cover:

- Required values.
- Data formats.
- Length constraints.
- Allowed values.
- Business invariants.

Use a consistent validation approach across services.

Validation must not be confused with authorization or domain invariants.

## 13. API Standards

All services must follow the platform API standards.

This includes:

- Consistent URL conventions.
- HTTP status codes.
- Problem Details.
- API versioning.
- Pagination.
- OpenAPI documentation.
- Authentication and authorization.
- Rate limiting where appropriate.

## 14. Security Standards

- Apply least privilege.
- Validate access tokens correctly.
- Never store plaintext passwords.
- Never log secrets or tokens.
- Validate external input.
- Keep dependencies updated.
- Use HTTPS outside isolated local development.
- Avoid exposing internal implementation details.
- Review security-sensitive changes carefully.

## 15. Code Quality

All repositories should use:

- .editorconfig
- Nullable reference types.
- Compiler warnings.
- .NET analyzers.
- Consistent formatting.
- Automated tests.

Warnings should be reviewed rather than disabled indiscriminately.

Code should be simple and readable.

Avoid premature abstraction and unnecessary design patterns.

## 16. Comments and Documentation

Code should be self-explanatory wherever practical.

Comments should explain non-obvious decisions, constraints, or important reasoning.

Public APIs and complex components should have appropriate documentation.

Avoid comments that merely repeat what the code already expresses.

## 17. Testing Requirements

New functionality must include appropriate tests.

Depending on the change, tests may include:

- Unit tests.
- Integration tests.
- Contract tests.
- Architecture tests.

Bug fixes should include regression tests when practical.

## 18. Code Review

Pull Requests should be focused and reviewable.

Reviewers should consider:

- Correctness.
- Security.
- Maintainability.
- Architectural boundaries.
- Performance.
- Error handling.
- Test coverage.
- API and event compatibility.
- Documentation updates.

## 19. Package Management

Dependencies must be explicit and controlled.

Rules:

- Avoid floating package versions.
- Remove unused dependencies.
- Review package licenses and security advisories.
- Update dependencies intentionally.
- Centralize package version management where appropriate.

Directory.Packages.props may be used within repositories that benefit from centralized NuGet version management.

## 20. Initial Implementation Strategy

The initial implementation will establish:

- .NET 10 project templates.
- Nullable reference types.
- .editorconfig.
- Dependency injection conventions.
- Options Pattern.
- Structured logging.
- Standard API error handling.
- Automated tests.
- CI build and quality checks.

Standards should evolve based on real implementation experience.

## 21. Future Improvements

Potential improvements include:

- Shared repository templates.
- Automated code quality gates.
- Static security analysis.
- Automated architecture checks.
- Dependency update automation.
- Standardized service scaffolding.
- Internal development guidelines.
