# Logging, Monitoring & Observability

## 1. Purpose

This document defines how Shared Platform collects, stores, analyzes, and visualizes operational telemetry and security-related events.

The observability architecture must support independent microservices while providing a centralized view of platform health.

## 2. Core Concepts

### Logging

Logging records application events, warnings, errors, and diagnostic information.

### Monitoring

Monitoring evaluates service health, resource utilization, performance, and operational conditions.

### Distributed Tracing

Distributed tracing follows a request across multiple services and identifies latency, failures, and dependencies.

### Auditing

Auditing records security-sensitive and business-relevant actions that require accountability and controlled retention.

Operational logs and audit records must have separate purposes and access policies.

## 3. Technology Stack

| Component | Technology | Responsibility |
|---|---|---|
| Structured Logging | Serilog | Application logging |
| Telemetry Standard | OpenTelemetry | Telemetry instrumentation |
| Telemetry Collector | OpenTelemetry Collector | Receiving and exporting telemetry |
| Metrics | Prometheus | Metrics collection and storage |
| Dashboards | Grafana | Visualization and alert dashboards |
| Tracing Backend | Grafana Tempo | Distributed trace storage |
| Log Storage | Loki | Centralized operational log storage |
| Audit Storage | PostgreSQL initially | Durable audit records |

## 4. Structured Logging

All .NET services should use structured logging.

Logs should include relevant properties:

- Timestamp
- Log level
- Service name
- Service version
- Environment
- Trace ID
- Span ID
- Correlation ID
- Event name
- Exception details where appropriate

Example:

    {
      "timestamp": "2026-12-28T12:00:00Z",
      "level": "Error",
      "service": "identity",
      "environment": "production",
      "traceId": "example-trace-id",
      "message": "Database operation failed"
    }

Logs must be machine-readable and searchable.

## 5. Logging Rules

- Use structured properties instead of string interpolation for searchable fields.
- Use appropriate log levels.
- Avoid excessive logging in high-volume paths.
- Never log passwords, access tokens, refresh tokens, API secrets, or credentials.
- Avoid logging unnecessary personal information.
- Include exception details when they are useful for diagnosis.
- Use consistent event names across services.
- Keep log retention policies configurable.

## 6. Distributed Tracing

OpenTelemetry instrumentation should be added to each service.

Trace context must propagate across:

- HTTP requests
- API Gateway requests
- Internal service calls
- RabbitMQ message processing

Trace context should include trace and span identifiers.

Asynchronous message processing should preserve correlation and trace context where supported.

This allows a request to be followed across service boundaries.

## 7. Metrics

Prometheus collects operational metrics from instrumented services.

Recommended metrics include:

### Application Metrics

- Request count
- Request duration
- HTTP error rate
- Active requests
- Dependency call duration

### Infrastructure Metrics

- CPU utilization
- Memory utilization
- Container health
- Disk utilization
- Network utilization

### Messaging Metrics

- Queue depth
- Message processing duration
- Consumer failures
- Dead-letter queue size
- Retry count

### Database Metrics

- Connection pool utilization
- Query duration
- Connection failures
- Database availability

Metrics should use bounded labels. Avoid user IDs, request IDs, and other high-cardinality values as metric labels.

## 8. Dashboards

Grafana provides centralized dashboards.

Initial dashboards should include:

- Platform Overview
- Service Health
- HTTP Performance
- Database Health
- RabbitMQ Monitoring
- Infrastructure Resources
- Distributed Tracing Overview

Dashboards should make it possible to identify unhealthy services and performance bottlenecks quickly.

## 9. Alerting

Alerts should identify actionable operational problems.

Initial alert conditions may include:

- Service unavailable
- High HTTP error rate
- Excessive request latency
- Database connection failures
- High RabbitMQ queue depth
- Growing dead-letter queues
- High CPU or memory utilization
- Disk capacity approaching its limit

Alerts should include service identity, environment, severity, and relevant diagnostic context.

Alert thresholds must be tuned using actual service behavior.

## 10. Correlation IDs

Requests should carry a correlation identifier across service boundaries.

For HTTP communication, standard trace context headers should be propagated.

For RabbitMQ messages, correlation and trace context should be included in message metadata.

Correlation identifiers must not contain sensitive information.

## 11. Audit Trail

Audit records are separate from ordinary application logs.

Examples:

- User registration
- Successful and failed authentication events
- Password changes
- Account security changes
- Administrative actions
- Client registration or configuration changes
- Permission-related changes within consuming applications

An audit record may contain:

- Event ID
- Event type
- Actor identifier
- Target resource
- Timestamp
- Source service
- Correlation ID
- Relevant outcome
- Approved metadata

Audit records must not contain passwords, access tokens, refresh tokens, or secrets.

Audit access must be restricted and retention must follow applicable legal and organizational requirements.

## 12. Audit Data Ownership

The service responsible for an action is responsible for producing the corresponding audit event.

Services must not query another service's database to construct audit records.

Audit events may be delivered asynchronously through RabbitMQ.

Reliable event publishing should use the Transactional Outbox pattern where required.

The Audit Service must handle duplicate delivery and support idempotent processing.

## 13. Data Retention and Security

Retention periods must be configurable according to data classification and operational requirements.

- Operational logs should have a defined retention period.
- Metrics retention should account for storage and diagnostic requirements.
- Trace retention may be shorter than audit retention.
- Audit records require controlled access and tamper-resistant operational procedures.

Telemetry storage must be protected by authentication, authorization, and network isolation.

## 14. Initial Implementation

The initial implementation will use:

- Serilog in .NET services.
- OpenTelemetry instrumentation.
- OpenTelemetry Collector.
- Prometheus for metrics.
- Grafana for dashboards.
- Loki for centralized operational logs.
- Tempo for distributed traces.
- PostgreSQL for the initial Audit Service.

The observability stack will run through Docker Compose during development.

## 15. Future Improvements

Potential improvements include:

- Centralized alert notification channels.
- Long-term metrics storage.
- Advanced anomaly detection.
- Audit integrity verification.
- Automated service-level objective reporting.
- Retention automation.
- Production-grade telemetry scaling.
