# Identity Service Implementation Plan

## 1. Purpose

This document defines the implementation plan for the Shared Platform Identity Service.

Identity is the central authentication and identity provider for applications that consume Shared Platform.

It must provide secure, standards-based authentication while keeping application-specific business authorization outside the central identity system.

## 2. Technology Stack

- .NET 10
- ASP.NET Core
- ASP.NET Core Identity
- OpenIddict
- Entity Framework Core
- PostgreSQL
- Serilog
- OpenTelemetry
- Docker
- xUnit
- Testcontainers for .NET

## 3. Responsibilities

Identity Service owns:

- User identity records.
- Authentication credentials.
- Password management.
- Email and phone verification state.
- Authentication sessions and authorization grants.
- OAuth 2.0 and OpenID Connect endpoints.
- Access token issuance.
- Refresh token lifecycle.
- OAuth client registrations.
- Authentication security events.

Identity Service does not own:

- Marketplace roles.
- Seller and Buyer business roles.
- ERP permissions.
- Application-specific authorization policies.
- Business entities belonging to consuming applications.

## 4. Architecture

The service follows Clean Architecture.

    src/
      Identity.Api/
      Identity.Domain/
      Identity.Application/
      Identity.Infrastructure/

    tests/
      Identity.UnitTests/
      Identity.IntegrationTests/
      Identity.ArchitectureTests/

### Identity.Domain

Contains identity-related domain concepts and rules owned by this service.

It must not depend on ASP.NET Core, EF Core, or Infrastructure.

### Identity.Application

Contains application use cases and abstractions.

Examples:

- User registration.
- Account management.
- Password recovery workflows.
- Email verification workflows.
- Application-level identity operations.

### Identity.Infrastructure

Contains technical implementations.

Examples:

- ASP.NET Core Identity integration.
- EF Core persistence.
- OpenIddict persistence and configuration.
- Email provider integration.
- External infrastructure integrations.

### Identity.Api

Contains:

- HTTP endpoints.
- Authentication server configuration.
- Dependency injection composition.
- Middleware.
- API error handling.
- OpenAPI configuration.

## 5. Identity Model

ASP.NET Core Identity provides the foundation for user and credential management.

The initial implementation will use a custom user type derived from IdentityUser<Guid>.

Additional profile properties should be introduced only when required by identity responsibilities.

Business-specific user properties must remain in consuming applications.

User account state and security-related state must be modeled explicitly.

## 6. OAuth Client Model

Every consuming application must have its own OAuth client registration.

Examples:

- Marketplace Web.
- Marketplace Mobile.
- ERP Web.
- Internal Service Client.

Client registrations define:

- Client identifier.
- Client type.
- Allowed grant types.
- Redirect URIs.
- Post-logout redirect URIs where applicable.
- Allowed scopes.
- Client permissions.
- Client secret requirements where applicable.
- Client status.

Public clients must not contain confidential client secrets.

Production client registrations must use controlled configuration and secret management.

## 7. OAuth 2.0 and OpenID Connect

OpenIddict will provide the authorization server implementation.

Supported flows:

### Authorization Code with PKCE

Used by public applications such as browser-based and native mobile clients.

### Client Credentials

Used for authorized service-to-service communication.

### Refresh Token

Used to obtain new access tokens according to the configured token lifecycle.

The Resource Owner Password Credentials grant must not be implemented.

OpenID Connect scopes and claims must be defined deliberately.

## 8. Token Strategy

### Access Tokens

Access tokens provide short-lived authorization information.

They must:

- Have a limited lifetime.
- Identify the trusted issuer.
- Identify the intended audience.
- Be cryptographically protected.
- Contain only necessary claims.

### Refresh Tokens

Refresh tokens provide a controlled mechanism for obtaining new access tokens.

The implementation must support:

- Token rotation.
- Reuse detection where supported by the chosen OpenIddict configuration.
- Revocation.
- Expiration.
- Secure storage and transport.
- Session termination.

Token lifetime and storage policies must be explicitly configured and tested.

## 9. Token Validation

Consuming APIs must validate tokens locally where appropriate.

Validation includes:

- Signature.
- Issuer.
- Audience.
- Expiration.
- Required claims.
- Accepted signing algorithms.

Services must not trust a token merely because it was received from an application.

Signing keys and key rotation must be managed securely.

## 10. Database Strategy

Identity owns its database.

Initial database:

    identity_db

The service uses:

- PostgreSQL.
- EF Core.
- A dedicated DbContext.
- Independent migrations.
- A dedicated database user.

ASP.NET Core Identity tables and OpenIddict persistence must be configured deliberately.

Production migrations must be executed through controlled deployment operations.

The service must never query another service's database.

## 11. User Registration

The registration workflow should:

1. Validate the registration request.
2. Check account uniqueness according to the configured identity policy.
3. Create the user account.
4. Hash and securely store the password through ASP.NET Core Identity.
5. Generate an email verification token.
6. Request email delivery.
7. Return an appropriate response.

Passwords and verification tokens must never be logged.

Email delivery should be handled through the Notification Service when that service is available.

## 12. Email Verification

The email verification workflow should:

1. Receive a verification request.
2. Validate the verification token.
3. Confirm the email address.
4. Update the user's verification state.
5. Record the relevant security event.

Verification tokens must expire and must not be reusable after successful verification.

## 13. Authentication

The authentication flow should follow the selected OAuth 2.0 and OpenID Connect protocol.

For interactive applications:

1. The client redirects the user to Identity.
2. Identity authenticates the user.
3. The authorization request is validated.
4. Authorization Code is issued.
5. The client exchanges the code using PKCE.
6. OpenIddict issues the configured tokens.

The Identity Service must not expose a custom password-based token endpoint as a replacement for standard OAuth flows.

## 14. Password Recovery

The password recovery workflow should:

- Accept a recovery request.
- Generate a time-limited recovery token.
- Send a recovery link through Notification Service.
- Validate the submitted token.
- Update the password securely.
- Revoke relevant sessions or grants according to security policy.
- Record a security event.

Responses must avoid revealing whether an arbitrary email address belongs to an existing account.

## 15. Session and Grant Management

Identity must support appropriate session and authorization grant lifecycle operations.

Capabilities include:

- Session termination.
- Grant revocation.
- Refresh token revocation.
- Security-related account restrictions.

The implementation must define how account security changes affect existing sessions and tokens.

## 16. Security Requirements

- Use secure password hashing through ASP.NET Core Identity.
- Require HTTPS outside isolated local development.
- Protect signing keys.
- Persist ASP.NET Core Data Protection keys securely.
- Validate redirect URIs strictly.
- Apply rate limiting to sensitive endpoints.
- Avoid leaking account existence through authentication responses.
- Never log passwords, access tokens, refresh tokens, or client secrets.
- Use least-privilege database credentials.
- Keep security-sensitive events auditable.

## 17. Notification Integration

Identity owns authentication workflows.

Notification owns message delivery.

Identity should request notification delivery through a defined service contract or asynchronous event.

Identity must not own email provider credentials or implement its own unrelated email delivery infrastructure.

## 18. Observability

Identity must provide:

- Structured logs.
- Health checks.
- Readiness checks.
- Distributed tracing.
- Relevant operational metrics.
- Security event recording.

Sensitive credentials and tokens must be excluded from telemetry.

## 19. Testing Strategy

The service must include:

### Unit Tests

- Identity application rules.
- Registration validation.
- Account state transitions.
- Security-related application behavior.

### Integration Tests

- ASP.NET Core Identity persistence.
- OpenIddict persistence.
- PostgreSQL migrations.
- Authentication endpoints.
- Token issuance and validation.
- Refresh token lifecycle.
- Password recovery.
- Email verification.

### Security Tests

- Invalid credentials.
- Expired tokens.
- Invalid issuer and audience.
- Invalid redirect URIs.
- Unauthorized client requests.
- Refresh token reuse behavior.
- Revoked grants.
- Rate limiting.

## 20. Implementation Phases

### Phase 1: Foundation

- Create solution.
- Create projects.
- Configure project references.
- Configure dependency injection.
- Add initial tests.

### Phase 2: Persistence

- Configure PostgreSQL.
- Implement Identity DbContext.
- Configure ASP.NET Core Identity.
- Configure OpenIddict persistence.
- Create initial migrations.

### Phase 3: Authorization Server

- Configure OpenIddict.
- Configure signing and encryption credentials.
- Configure endpoints.
- Configure scopes and permissions.
- Configure OAuth clients.

### Phase 4: Account Workflows

- User registration.
- Email verification.
- Login.
- Password recovery.
- Account security management.

### Phase 5: Token Lifecycle

- Access token issuance.
- Refresh token rotation.
- Revocation.
- Session and grant management.

### Phase 6: Security and Quality

- Integration tests.
- Security tests.
- Rate limiting.
- Logging and tracing.
- Docker configuration.
- CI pipeline.

### Phase 7: Consumer Integration

- Register a test consumer application.
- Implement Authorization Code with PKCE.
- Validate access tokens in a protected API.
- Test service-to-service Client Credentials.

## 21. Future Improvements

Potential future capabilities:

- Multi-factor authentication.
- External identity providers.
- Passkeys.
- Advanced session management.
- Risk-based authentication.
- Additional identity federation capabilities.

These capabilities should be introduced after the initial authentication foundation is stable.
