# Repository Strategy

## 1. Purpose

This document defines the Git repository structure, branching conventions, versioning strategy, and source code management approach for Shared Platform.

The repository architecture must support independent development, testing, versioning, and deployment of microservices.

## 2. Repository Strategy

The platform uses a Multi-Repository strategy.

Each microservice owns an independent Git repository.

Shared libraries, infrastructure, and platform documentation also have separate repositories.

This approach provides:

- Independent service development.
- Independent release cycles.
- Independent CI/CD pipelines.
- Clear ownership boundaries.
- Repository-level access control.
- Reduced coupling between teams.
- Independent service versioning.

## 3. Repository List

| Repository | Responsibility |
|---|---|
| shared-platform-docs | Architecture and technical documentation |
| shared-platform-identity | Identity and authentication |
| shared-platform-notification | Email, SMS, and push notifications |
| shared-platform-audit | Audit records and security events |
| shared-platform-storage | File and object storage management |
| shared-platform-configuration | Configuration and feature flags |
| shared-platform-jobs | Background job processing |
| shared-platform-gateway | API Gateway |
| shared-platform-building-blocks | Shared technical libraries |
| shared-platform-infrastructure | Docker and infrastructure configuration |

Each repository has its own README, development instructions, and contribution guidelines.

## 4. Repository Ownership

Each service repository owns:

- Service source code.
- Domain and application logic.
- Infrastructure implementation.
- API contracts.
- Database configuration.
- Database migrations.
- Unit and integration tests.
- Dockerfile.
- CI/CD workflows.
- Service-specific documentation.

A service must not modify another service's internal source code directly.

Changes to shared packages must be made in their own repository and released as versioned packages.

## 5. Branching Strategy

The initial strategy uses a simplified Git branching model.

### main

The main branch contains stable, reviewed, and tested code.

It represents the integration baseline for releases.

Direct commits to main should be restricted.

### feature/*

Used for new functionality.

Examples:

    feature/user-registration
    feature/email-verification
    feature/token-refresh

### fix/*

Used for ordinary bug fixes.

Examples:

    fix/invalid-token-validation
    fix/database-timeout

### hotfix/*

Used for urgent production corrections.

Examples:

    hotfix/authentication-failure

### release/*

Optional branches used when a release requires a dedicated stabilization period.

The initial project does not require a permanent develop branch.

## 6. Pull Request Rules

Changes should enter main through Pull Requests.

Recommended rules:

- Require successful CI checks.
- Require code review.
- Resolve review comments before merging.
- Avoid committing secrets.
- Keep changes focused.
- Include relevant tests.
- Update documentation when public contracts change.

Branch protection should be configured in the Git hosting platform.

## 7. Commit Conventions

Use descriptive commit messages.

The initial convention follows Conventional Commits.

Examples:

    feat(identity): add user registration
    fix(identity): handle expired refresh tokens
    docs(platform): update deployment architecture
    test(notification): add email delivery tests
    refactor(storage): simplify metadata handling
    chore(infrastructure): update postgres image

Common commit types:

- feat
- fix
- docs
- test
- refactor
- perf
- chore
- build
- ci

## 8. Versioning Strategy

Each service and shared package follows Semantic Versioning.

Format:

    MAJOR.MINOR.PATCH

Examples:

    Identity: 1.2.3
    Notification: 1.0.5
    BuildingBlocks: 2.1.0

Version numbers are independent across repositories.

A release in one service must not force unrelated services to release a new version.

Breaking API or package changes require a MAJOR version increment.

Backward-compatible functionality requires a MINOR increment.

Backward-compatible fixes require a PATCH increment.

## 9. Git Tags and Releases

Each published release must have a Git tag.

Examples:

    identity-v1.0.0
    notification-v1.2.0
    building-blocks-v2.0.0

Release notes should describe:

- New features.
- Bug fixes.
- Breaking changes.
- Security changes.
- Migration requirements.
- Known limitations.

Docker images and NuGet packages must be traceable to their source repository and release.

## 10. CI/CD Ownership

Each service repository owns its CI/CD workflows.

Typical workflow files:

    .github/workflows/ci.yml
    .github/workflows/release.yml
    .github/workflows/deploy.yml

Shared library repositories have separate package publishing workflows.

Infrastructure repositories have separate validation and deployment workflows.

A change in one repository should not trigger unrelated service deployments unless an explicit dependency workflow requires it.

## 11. Shared Package Dependencies

Services consume shared libraries through versioned NuGet packages.

Rules:

- Avoid floating package versions.
- Pin package versions.
- Upgrade dependencies intentionally.
- Test compatibility before upgrading.
- Do not reference another service's internal project.
- Avoid circular dependencies.
- Document breaking package changes.

A shared package release must not automatically upgrade every consumer.

## 12. Infrastructure Repository

The infrastructure repository owns deployment-related infrastructure configuration.

Potential contents:

- Docker Compose files.
- Reverse proxy configuration.
- Local development infrastructure.
- Monitoring stack configuration.
- Environment templates.
- Infrastructure documentation.
- Deployment scripts.

Application source code remains in service repositories.

Secrets must never be committed to the infrastructure repository.

## 13. Documentation Repository

The documentation repository owns platform-wide documentation.

It contains:

- Project overview.
- Architecture decisions.
- Service boundaries.
- Security strategy.
- Database strategy.
- Communication standards.
- Infrastructure architecture.
- Deployment strategy.
- Observability strategy.
- Reliability strategy.
- API standards.
- Testing strategy.
- Shared library strategy.
- Repository strategy.

Service-specific implementation documentation remains in the corresponding service repository.

## 14. Repository Security

Repositories should use:

- Protected main branches.
- Least-privilege access.
- Pull Request reviews.
- Secret scanning.
- Dependency vulnerability scanning.
- Signed releases where appropriate.
- Automated CI validation.

Production credentials must never be stored in Git.

## 15. Initial Git Hosting

GitHub is the initial Git hosting platform.

GitHub Actions is used for CI/CD.

GitHub Container Registry may store Docker images.

GitHub Packages may store internal NuGet packages.

Repository access and package permissions must be configured explicitly.

## 16. Initial Implementation Strategy

The implementation should begin with:

1. Creating the documentation repository.
2. Creating the infrastructure repository.
3. Creating the Identity Service repository.
4. Establishing branch protection and CI workflows.
5. Creating shared libraries only when required.
6. Adding additional service repositories as implementation progresses.

All repositories should use consistent naming and contribution conventions.

## 17. Future Improvements

Potential improvements include:

- Automated release management.
- Automated dependency update pull requests.
- Repository templates.
- Organization-wide security policies.
- Automated API compatibility checks.
- Release provenance and artifact signing.
- Cross-repository dependency tracking.
