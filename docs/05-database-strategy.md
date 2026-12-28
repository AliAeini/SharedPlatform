# Database Strategy

## 1. Database Architecture

The platform follows the Database per Service pattern.

Each microservice owns and manages its database independently.

PostgreSQL is the initial relational database technology.

## 2. Initial Database Allocation

| Microservice | Database |
|---|---|
| Identity | identity_db |
| Notification | notification_db |
| Logging and Audit | audit_db |
| Storage | storage_db |
| Configuration | configuration_db |
| Background Jobs | jobs_db |

## 3. PostgreSQL Deployment

Initially, multiple service databases may run on one PostgreSQL server.

This approach reduces infrastructure complexity while preserving logical database isolation.

Each service must have:
- A dedicated database.
- A dedicated database user.
- Minimum required database privileges.
- Independent connection configuration.

## 4. Data Ownership

- Each service owns its database schema.
- Only the owning service may modify its data.
- No cross-service database queries are allowed.
- No cross-service foreign keys are allowed.
- Data sharing must use APIs or events.

## 5. Entity Framework Core

Each .NET microservice manages its own EF Core DbContext.

Each service must maintain independent migrations.

Migration execution must be controlled during deployment.

Applications must not automatically apply production migrations on every startup.

## 6. Database Security

- Dedicated database credentials per service.
- Least-privilege permissions.
- No public database exposure.
- Encrypted connections where applicable.
- Secure connection string management.
- Regular credential rotation.

## 7. Backup and Recovery

Each database must support:

- Scheduled backups.
- Point-in-time recovery where supported.
- Restore testing.
- Retention policies.
- Backup encryption.
- Independent recovery procedures.

## 8. Data Consistency

Cross-service consistency must not rely on distributed database transactions.

Use:
- Transactional Outbox.
- Idempotent consumers.
- Event-driven integration.
- Saga pattern when multi-service business workflows require it.

## 9. Database Scaling

The platform initially uses a shared PostgreSQL infrastructure.

As requirements grow, databases can move to independent PostgreSQL servers or clusters.

Service ownership and API contracts must remain unchanged.

## 10. Development and Testing

Each service must support:

- Local development database.
- Independent integration tests.
- Test database isolation.
- Automated migration validation.

## 11. Data Retention

Each service must define its own data retention and deletion policies.

Audit records and security events require special retention policies.

## 12. Architectural Rules

Database independence is mandatory.

Sharing a PostgreSQL server is allowed.

Sharing database ownership is not allowed.
