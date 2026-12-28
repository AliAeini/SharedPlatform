# API Standards

## 1. Purpose

This document defines common API conventions for all Shared Platform microservices.

Every service must follow consistent API design principles to improve interoperability, maintainability, security, and developer experience.

## 2. API Design Principles

- APIs must be resource-oriented.
- HTTP methods must follow their standard semantics.
- Request and response formats must be consistent.
- API contracts must be documented.
- Breaking changes must be versioned.
- Authentication and authorization must be enforced where required.
- APIs must not expose internal database structures.
- Each service owns and documents its own API contract.

## 3. URL Conventions

Use lowercase, plural nouns for resource collections.

Examples:

    GET    /api/v1/users
    GET    /api/v1/users/{userId}
    POST   /api/v1/users
    PATCH  /api/v1/users/{userId}
    DELETE /api/v1/users/{userId}

Rules:

- Use lowercase paths.
- Use plural resource names.
- Separate path segments with hyphens when needed.
- Avoid verbs in resource URLs where HTTP methods express the action.
- Use nested resources only when the relationship is meaningful.
- Do not expose database table names in URLs.

## 4. HTTP Methods

| Method | Purpose |
|---|---|
| GET | Retrieve a resource |
| POST | Create a resource or execute a defined operation |
| PUT | Replace a resource |
| PATCH | Partially update a resource |
| DELETE | Delete or deactivate a resource according to its contract |

GET requests must not produce business side effects.

PUT and DELETE should be idempotent where their contracts permit.

POST is not inherently idempotent. Operations that require safe retries must define an idempotency strategy.

## 5. HTTP Status Codes

| Status | Meaning |
|---|---|
| 200 | Successful request |
| 201 | Resource created |
| 202 | Request accepted for asynchronous processing |
| 204 | Successful request with no response body |
| 400 | Invalid request |
| 401 | Authentication required or invalid |
| 403 | Authenticated but not authorized |
| 404 | Resource not found |
| 409 | Resource conflict |
| 422 | Semantically invalid request, where adopted by the API contract |
| 429 | Rate limit exceeded |
| 500 | Unexpected server error |
| 502 | Invalid response from an upstream service |
| 503 | Service temporarily unavailable |
| 504 | Upstream request timeout |

Services should use status codes consistently.

## 6. Response Format

Successful responses should return resource representations appropriate to the endpoint.

Example:

    {
      "id": "d4e1f8a0-0000-0000-0000-000000000000",
      "name": "Example",
      "createdAt": "2026-12-28T12:00:00Z"
    }

Collection endpoints may return a pagination envelope.

Example:

    {
      "items": [],
      "page": 1,
      "pageSize": 20,
      "totalCount": 0,
      "totalPages": 0
    }

Do not wrap every response in unnecessary nested objects.

## 7. Error Handling

Use RFC 9457 Problem Details for HTTP API errors.

Example:

    {
      "type": "https://example.com/problems/validation-error",
      "title": "Validation failed",
      "status": 400,
      "detail": "One or more fields are invalid.",
      "instance": "/api/v1/users",
      "traceId": "example-trace-id",
      "errors": {
        "email": [
          "A valid email address is required."
        ]
      }
    }

Rules:

- Never expose stack traces in production responses.
- Never return passwords, tokens, or secrets in error details.
- Use stable problem types for known error categories.
- Include a trace identifier for troubleshooting.
- Validation errors should identify the affected fields where appropriate.
- Error messages must not reveal sensitive internal information.

## 8. Pagination

Collection endpoints that can return large datasets must support pagination.

The initial standard uses offset-based pagination:

    GET /api/v1/users?page=1&pageSize=20

Rules:

- Page numbers start at 1.
- Default page size is 20.
- Maximum page size is 100 unless a service has a documented reason for a different limit.
- Responses include totalCount when practical.
- Results must use deterministic ordering.
- Large or rapidly changing datasets may use cursor-based pagination.

## 9. Filtering and Sorting

Collection endpoints may support filtering and sorting.

Example:

    GET /api/v1/users?status=active&sortBy=createdAt&sortDirection=desc

Rules:

- Supported filters must be documented.
- Sorting must use an explicit allowlist of fields.
- Invalid filter and sorting values must return a consistent validation error.
- User-provided values must never be inserted directly into database queries.

## 10. API Versioning

The initial API versioning strategy uses URL versioning:

    /api/v1/

Breaking contract changes require a new API version.

Backward-compatible additions may be introduced without a new version when they do not change existing behavior.

A deprecated API version must have a documented migration and retirement plan.

API versions are independent of internal application and Docker image versions.

## 11. OpenAPI and Swagger

Every HTTP API service must publish an OpenAPI specification.

Development environments should expose Swagger UI where appropriate.

API documentation must describe:

- Endpoints and HTTP methods.
- Request parameters.
- Request and response schemas.
- Authentication requirements.
- Possible status codes.
- Error response formats.
- Pagination and filtering behavior.

Production exposure of interactive Swagger UI must be controlled.

## 12. Authentication and Authorization

Protected APIs must validate access tokens issued by the Identity Service or another explicitly trusted identity provider.

Token validation must verify:

- Signature.
- Issuer.
- Audience.
- Expiration.
- Required claims.

Business authorization remains the responsibility of the consuming application or service.

Services must not assume that a valid token automatically grants access to every resource.

Public endpoints must be explicitly identified and reviewed.

## 13. Rate Limiting

Public and sensitive endpoints should have appropriate rate limits.

Rate limits may be applied by:

- Client application.
- Authenticated subject.
- IP address.
- Endpoint category.

Limits must be configurable by environment.

Rate-limited requests should receive HTTP 429 and, where appropriate, a Retry-After header.

Rate limiting must not be treated as a replacement for authentication or authorization.

## 14. Idempotency

Operations that may be retried and must not create duplicate effects should support idempotency keys.

Example:

    Idempotency-Key: 7f1c-example-key

The service must define:

- Which endpoints support idempotency.
- Key scope.
- Key expiration.
- Request fingerprinting behavior.
- Duplicate request response behavior.

Idempotency records must be stored and validated atomically with the relevant operation where possible.

## 15. Correlation and Trace Context

Services should propagate W3C Trace Context headers:

- traceparent
- tracestate

A correlation identifier may also be used for cross-system diagnostics.

These identifiers must be included in relevant logs and asynchronous message metadata.

They must not contain sensitive information.

## 16. Request Validation

Every service must validate incoming requests.

Validation includes:

- Required fields.
- Data types and formats.
- Maximum lengths.
- Allowed values.
- Business constraints.
- Payload size limits.

Validation must occur at the API boundary and must not replace domain-level invariants.

## 17. API Security

- Require HTTPS outside isolated local development.
- Validate all incoming data.
- Apply authentication and authorization consistently.
- Limit request body sizes.
- Configure CORS explicitly.
- Protect sensitive endpoints against abuse.
- Avoid exposing internal service addresses.
- Never log credentials or tokens.
- Apply security headers where appropriate.

## 18. Initial Implementation

The initial .NET implementation will use:

- ASP.NET Core Minimal APIs or Controllers according to service needs.
- OpenAPI documentation.
- Swagger UI in development.
- ASP.NET Core Problem Details support.
- FluentValidation or equivalent validation mechanisms where appropriate.
- ASP.NET Core rate limiting.
- OpenTelemetry trace propagation.
- Centralized API conventions shared through carefully versioned internal packages where useful.

Shared packages must contain reusable technical conventions, not service-specific business logic.

## 19. Future Improvements

Potential improvements include:

- Cursor-based pagination as a common library.
- API contract testing.
- Automated breaking-change detection.
- Consumer-driven contract testing.
- API gateway policy standardization.
- Advanced rate limiting.
- API lifecycle and deprecation automation.
