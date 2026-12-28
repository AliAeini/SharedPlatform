# Deployment Architecture

## 1. Purpose

This document defines how Shared Platform services are built, tested, released, deployed, upgraded, and rolled back independently.

The deployment strategy must preserve service independence and minimize downtime while maintaining data integrity.

## 2. Deployment Principles

- Each microservice has an independent build and deployment lifecycle.
- Each service is packaged as a Docker image.
- Services are deployed independently.
- Production deployments use immutable image versions.
- Database migrations are controlled deployment operations.
- Deployment pipelines validate artifacts before production release.
- Secrets must never be committed to source control.
- Rollback procedures must account for database schema compatibility.

## 3. Independent Service Deployment

Each service must have its own:

- Source code and project configuration.
- Dockerfile.
- Build and test pipeline.
- Docker image.
- Configuration settings.
- Database migration process.
- Deployment configuration.
- Health and readiness endpoints.

Updating the Identity Service must not require rebuilding or redeploying the Notification Service.

Shared infrastructure components may have separate deployment pipelines.

## 4. Docker Image Versioning

Production images must use immutable tags.

Recommended tags:

- Git commit SHA: `identity:8f31a2c`
- Release version: `identity:1.2.0`

The Git commit SHA provides an exact reference to the source code used to build an image.

The release version provides a human-readable release identifier.

The `latest` tag must not be used as the production deployment reference because its content can change.

Images should be stored in a private container registry.

## 5. CI/CD Pipeline

GitHub Actions is the initial CI/CD platform.

A typical service pipeline contains:

1. Source checkout.
2. Dependency restoration.
3. Code formatting and static analysis.
4. Unit tests.
5. Integration tests where applicable.
6. Security and dependency scanning.
7. Docker image build.
8. Image publishing.
9. Deployment to the target environment.
10. Health checks and smoke tests.

Each service should have an independent pipeline.

A change to one service should not automatically trigger deployment of unrelated services.

## 6. Deployment Environments

The platform uses three environments.

### Development

- Used for local development.
- Docker Compose is the primary orchestration tool.
- Test credentials and non-production data are used.
- Services may be restarted frequently.

### Staging

- Represents the production configuration as closely as practical.
- Used for integration testing and release validation.
- Database migrations and deployment procedures are tested here.
- Smoke tests run after deployment.

### Production

- Uses controlled releases.
- Requires secure secret management.
- Uses immutable Docker image references.
- Requires monitoring and health verification.
- Database backups and recovery procedures must be available.

Production deployment permissions should be restricted.

## 7. Configuration and Secrets

Application configuration must be separated from application images.

Environment-specific configuration includes:

- Database connection strings.
- Redis connection settings.
- RabbitMQ connection settings.
- External provider configuration.
- Logging and telemetry settings.

Secrets must not be stored in Git repositories or Docker images.

GitHub Actions secrets or a dedicated secret manager may be used.

Where supported, CI/CD authentication should prefer short-lived credentials through workload identity federation rather than long-lived credentials.

## 8. Database Migration Strategy

Each service owns its database schema and migrations.

Database migrations must be executed as controlled deployment operations.

Recommended deployment sequence:

1. Build and test the new service version.
2. Back up the database when required by the change.
3. Execute the migration using a dedicated migration job.
4. Verify migration success.
5. Deploy the new application image.
6. Verify readiness and application health.

Production application startup must not automatically execute database migrations.

Migrations must be reviewed and tested before production execution.

## 9. Zero-Downtime and Rolling Deployment

Deployment strategy depends on the runtime infrastructure.

In environments supporting multiple application instances, rolling deployment can gradually replace old instances with new instances.

Before removing an old instance:

- The new instance must be healthy.
- The service must be ready to accept traffic.
- Existing requests should be allowed to finish where supported.

A basic Docker Compose deployment that recreates a single container may cause temporary downtime.

Therefore, zero-downtime deployment must not be assumed when using a single application instance.

High availability requires multiple instances and an appropriate traffic-routing mechanism.

## 10. Health and Readiness Checks

Each service should expose:

- Liveness endpoint: indicates whether the process is running.
- Readiness endpoint: indicates whether the service can accept requests.

Readiness checks may validate essential dependencies such as database connectivity.

Health checks must be configured in the deployment platform.

A failed readiness check should prevent traffic from being routed to an unhealthy instance.

## 11. Rollback Strategy

Rollback should restore the previously verified application image.

A rollback procedure includes:

1. Identify the failed release.
2. Select the previous immutable image version.
3. Redeploy the previous version.
4. Verify service health.
5. Inspect logs and deployment events.
6. Confirm data integrity.

Application rollback does not necessarily mean database rollback.

Database migrations should preferably follow the Expand-and-Contract approach:

### Expand

- Add new tables or columns.
- Preserve compatibility with the currently deployed application.
- Deploy application code that supports the expanded schema.

### Migrate

- Move or transform existing data when necessary.
- Verify the new application behavior.

### Contract

- Remove obsolete columns or structures only after older application versions no longer depend on them.

Destructive migrations require special planning and a verified recovery strategy.

## 12. Deployment and Observability

Every deployment should record:

- Service name.
- Image version.
- Git commit SHA.
- Deployment environment.
- Deployment timestamp.
- Deployment result.

After deployment, monitor:

- Application errors.
- Request latency.
- Failed requests.
- Resource utilization.
- Database connectivity.
- Message processing failures.

OpenTelemetry provides the foundation for collecting distributed traces, metrics, and logs.

## 13. Container Registry

A container registry stores versioned service images.

The initial platform may use GitHub Container Registry (GHCR).

Each service publishes images under its own image name.

Only validated images should be promoted to production.

Production deployments should use immutable image tags or image digests.

## 14. Initial Deployment Strategy

The initial implementation uses:

- Docker Compose for local development.
- Independent Docker images per service.
- GitHub Actions for CI/CD.
- GHCR for image storage.
- Controlled database migration jobs.
- Health and readiness checks.
- Manual approval for production releases.

Kubernetes is not required initially.

The deployment architecture can evolve when availability, scaling, or operational requirements justify a more advanced orchestration platform.

## 15. Future Improvements

Potential improvements include:

- Blue-green deployments.
- Canary releases.
- Automated rollback.
- Kubernetes orchestration.
- Infrastructure as Code.
- Automated disaster recovery testing.
- Software supply-chain signing and provenance verification.
