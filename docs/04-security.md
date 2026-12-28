# Security Architecture

## 1. Security Objectives

The platform must provide secure authentication, authorization, communication and data isolation across all connected applications.

## 2. Authentication

- Identity Service is the central identity provider.
- OAuth 2.0 and OpenID Connect are the standard protocols.
- Authorization Code Flow with PKCE is required for public clients.
- Client Credentials Flow is used for machine-to-machine authentication.
- Password Grant must not be used.

## 3. Authorization

- Authentication and business authorization are separate concerns.
- Identity Service manages central identity.
- Each consumer application owns its business roles and permissions.
- APIs must validate issuer, audience, signature and token lifetime.
- Access must follow the least-privilege principle.

## 4. Application Isolation

- Every application has a unique Client ID.
- Redirect URIs must be explicitly registered.
- Clients must only receive approved scopes.
- Public clients must not contain client secrets.
- Application-specific business data must remain isolated.

## 5. Service-to-Service Security

- Internal APIs must require authenticated service identities.
- Client Credentials Flow is used where appropriate.
- Service permissions must be explicitly defined.
- Internal network access alone is not considered authentication.
- TLS should protect service communication.

## 6. Token Security

- Access tokens must have limited lifetimes.
- Refresh tokens must be securely stored.
- Refresh token rotation must be enabled.
- Token revocation must be supported.
- Signing keys must be protected.
- Signing key rotation must be supported.
- Issuer and audience validation are mandatory.

## 7. Password Security

- Passwords must never be stored in plaintext.
- ASP.NET Core Identity password hashing is used.
- Account lockout policies must be implemented.
- Password recovery must use secure, time-limited tokens.
- Password reset operations must be audited.

## 8. Secret Management

- Secrets must never be committed to Git.
- Production secrets must use a dedicated secret manager.
- Development secrets must be separated from production secrets.
- Database passwords and signing keys must be protected.
- Secret rotation must be supported.

## 9. Network Security

- External production endpoints must use HTTPS.
- Internal service communication must use protected channels.
- Only required ports should be exposed.
- Databases and message brokers must not be publicly accessible.
- Network segmentation should be implemented.

## 10. API Protection

- Rate limiting.
- Request validation.
- Input sanitization.
- Secure CORS policies.
- Request size limits.
- Protection against brute-force attacks.
- Secure error responses.

## 11. Audit and Security Monitoring

The platform must record important security events:

- Successful authentication.
- Failed authentication.
- Password changes.
- Password recovery.
- Account lockouts.
- MFA changes.
- Client registration changes.
- Token revocation.
- Privileged administrative operations.

Sensitive credentials, passwords and raw access tokens must never be written to logs.

## 12. Data Protection

- Each service owns its data.
- Data access follows least privilege.
- Sensitive data must be encrypted in transit.
- Appropriate encryption at rest must be configured.
- Personal data must not be exposed unnecessarily.

## 13. Security Testing

Security validation must include:

- Authentication tests.
- Authorization tests.
- Cross-application isolation tests.
- Token validation tests.
- Rate limiting tests.
- Dependency vulnerability scanning.
- Secret leakage checks.

## 14. Security Principles

- Zero Trust.
- Least Privilege.
- Defense in Depth.
- Secure by Default.
- Fail Securely.
