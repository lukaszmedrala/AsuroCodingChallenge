# Asuro Coding Challenge

Two .NET 8 microservices that communicate asynchronously via **RabbitMQ**:
- **SubmissionService**: tracks required document *types* and publishes a `SubmissionCompleted` event when all are present.
- **NotificationService**: consumes that event, stores a simple record in memory, and exposes it via HTTP. Also logs a “sent” email with a status link.


## Quick Start
```bash
docker compose up --build
```
- SubmissionService Swagger: http://localhost:8080/swagger
- NotificationService Swagger: http://localhost:8090/swagger
- RabbitMQ UI: http://localhost:15672 (guest/guest)
