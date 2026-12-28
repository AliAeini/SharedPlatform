# Identity Service Architecture

## 1. Overview

Identity Service is the centralized identity provider of Shared Platform.

It provides authentication and identity management capabilities to multiple independent applications.

## 2. Responsibilities

- User registration.
- User authentication.
- Password management.
- Email verification.
- Phone verification.
- Multi-factor authentication.
- OAuth 2.0.
- OpenID Connect.
- Access token issuance.
- Refresh token management.
- External identity providers.
- Session management.
- Account security.

## 3. Technology Stack

- .NET 10
- ASP.NET Core Identity
- OpenIddict
- Entity Framework Core
- PostgreSQL
- Redis (when required)

## 4. Supported OAuth Flows

### Authorization Code Flow with PKCE

Used by:
- Web applications.
- Mobile applications.
- Public clients.

### Client Credentials Flow

Used by:
- Trusted backend services.
- Machine-to-machine communication.

Password Grant must not be implemented.

## 5. Centralized Identity Model

A user has one central identity across connected applications.

Each application has its own registered OAuth client.

Applications must not share their application-specific business databases.

## 6. User Management

The service manages:

- User identifiers.
- Email addresses.
- Phone numbers.
- Password hashes.
- Account status.
- Email verification status.
- Phone verification status.
- Multi-factor authentication settings.

## 7. Application Registration

Each connected application must have:

- Unique Client ID.
- Approved redirect URIs.
- Allowed grant types.
- Allowed scopes.
- Appropriate client authentication settings.

Public clients must use PKCE.

Client secrets must never be embedded in browser or mobile applications.

## 8. Token Security

- Short-lived access tokens.
- Secure refresh token rotation.
- Signing key management.
- Issuer validation.
- Audience validation.
- Token revocation.
- Secure token storage.

## 9. Database Ownership

Identity Service owns its database.

Other services and consumer applications must never access its database directly.

## 10. Application Authorization

Identity Service handles authentication and central identity.

Consumer applications own their business-specific roles and permissions.

Applications must validate token claims and apply their own authorization policies.

## 11. External Identity Providers

The service may support:

- Google
- Microsoft
- Apple

External providers are integrated through standard authentication protocols.

## 12. Security Requirements

- HTTPS only in production.
- Secure password hashing.
- Protection against brute-force attacks.
- Rate limiting.
- Account lockout policies.
- Secure recovery workflows.
- Audit logging.
- Signing key rotation.
- Secure secret management.

## 13. Initial Implementation Scope

Version 1 includes:

- User registration.
- User login.
- Email verification.
- Password recovery.
- Access token issuance.
- Refresh token rotation.
- OAuth 2.0 and OpenID Connect.
- Application client registration.

MFA and external identity providers can be introduced in subsequent implementation phases.
