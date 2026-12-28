# Microservices Boundaries

## 1. Identity Service

Responsibilities:
- User registration and authentication.
- Password management.
- OAuth 2.0 and OpenID Connect.
- Access and refresh tokens.
- MFA.
- Email and phone verification workflows.
- External identity providers.
- User account status.
- Application client registration.

Does Not Own:
- Business-specific roles.
- Marketplace seller permissions.
- Orders or customer profiles.
- Notification delivery infrastructure.

## 2. Notification Service

Responsibilities:
- Email delivery.
- SMS delivery.
- Push notifications.
- Message templates.
- Delivery tracking.
- Retry and failure handling.
- Provider integrations.

Does Not Own:
- User authentication.
- User credentials.
- Business workflows.

## 3. Logging and Audit Service

Responsibilities:
- Centralized application logs.
- Security event collection.
- Audit trail storage.
- Log search and filtering.
- Correlation and trace identifiers.

Does Not Own:
- Business database records.
- Authentication decisions.
- Application-specific business logic.

## 4. Storage Service

Responsibilities:
- File upload and download.
- Object metadata.
- File access policies.
- Image processing.
- Thumbnail generation.
- Temporary download links.

Does Not Own:
- Business-specific product or document ownership rules.
- User credentials.

## 5. Configuration Service

Responsibilities:
- Application configuration.
- Environment-specific settings.
- Feature flags.
- Configuration versioning.
- Configuration change history.

Does Not Own:
- Secret storage without a dedicated secure secret manager.
- Business data.

## 6. API Gateway

Responsibilities:
- External request routing.
- Request forwarding.
- Rate limiting integration.
- Gateway-level security policies.
- Traffic management.

Does Not Own:
- Business logic.
- User credential storage.
- Microservice databases.

## 7. Background Jobs Service

Responsibilities:
- Scheduled task execution.
- Background task orchestration.
- Job status tracking.
- Retry handling.
- Failed job management.

Does Not Own:
- Business data owned by other services.
- Direct access to other service databases.

## 8. Service Ownership Rules

- Each service owns its database.
- No direct database sharing between services.
- Services expose versioned APIs and event contracts.
- Cross-service operations use APIs or messaging.
- Each service can be deployed independently.
- Shared libraries must not contain business logic from consumer applications.

## 9. Cross-Service Integration Examples

### User Registration

1. Identity Service creates the user.
2. Identity Service publishes UserRegistered.
3. Notification Service consumes the event.
4. Notification Service sends the verification email.

### File Upload

1. Consumer application requests an upload authorization.
2. Storage Service validates the request.
3. Storage Service stores the file.
4. Storage Service returns the file identifier.

### Audit Event

1. A consumer application generates an audit event.
2. The event is sent to the Logging and Audit Service.
3. The service stores the event independently.

## 10. Service Evolution

New services must have clearly defined ownership.

Existing services must not become general-purpose containers for unrelated functionality.
