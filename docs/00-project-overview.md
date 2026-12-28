# Shared Microservices Platform

## 1. Project Overview

Shared Microservices Platform is an independent collection of reusable
infrastructure and application services designed to be shared across
multiple software projects.

The platform is independent of any specific business application.

## 2. Main Goals

- Build reusable services for multiple projects.
- Avoid implementing common infrastructure repeatedly.
- Provide centralized identity and authentication.
- Standardize communication between services.
- Support independent deployment and scaling.
- Maintain security and service isolation.
- Allow projects to consume only the services they need.

## 3. Technology Stack

| Component | Technology |
|---|---|
| Backend | .NET 10 |
| Architecture | Clean Architecture |
| Database | PostgreSQL |
| ORM | Entity Framework Core |
| Identity | ASP.NET Core Identity |
| Identity Protocol | OpenIddict |
| Cache | Redis |
| Message Broker | RabbitMQ |
| API Gateway | YARP |
| Containerization | Docker |
| Logging | Serilog |
| Observability | OpenTelemetry |
| Object Storage | MinIO / S3 |
| API Documentation | OpenAPI / Swagger |

## 4. Shared Services

### 4.1 Identity Service
Centralized user identity, authentication and authorization infrastructure.

### 4.2 Notification Service
Email, SMS and push notification delivery.

### 4.3 Logging and Audit Service
Centralized application logs, security events and audit records.

### 4.4 Storage Service
Centralized file and object storage management.

### 4.5 Configuration Service
Shared application configuration and feature flags.

### 4.6 Background Jobs Service
Background processing and scheduled tasks.

### 4.7 API Gateway
Centralized API routing and traffic management.

## 5. Architecture Principles

- Each microservice owns its database.
- No direct database access between services.
- Services communicate through APIs or messaging.
- Services can be deployed independently.
- Each service owns its business logic.
- Authentication is centralized.
- Business authorization remains application-specific.
- All services must support secure communication.

## 6. Deployment Strategy

The platform supports two deployment models:

- Centralized deployment: Shared services run on a central infrastructure.
- Independent deployment: Required services can run on separate infrastructure.

## 7. Consumer Projects

Examples of applications that can use this platform:

- Marketplace
- E-commerce applications
- ERP systems
- SaaS applications
- Future software projects

## 8. Development Strategy

Development will be incremental.

Identity Service will be the first service to implement.

Other services will be developed based on actual requirements.

## 9. Important Architectural Decisions

- Shared Platform is independent of Marketplace.
- User identity is centralized.
- Each application has its own client registration.
- Each microservice owns its data.
- Application-specific roles and permissions remain within each application.
- OAuth 2.0 and OpenID Connect are used for identity integration.
