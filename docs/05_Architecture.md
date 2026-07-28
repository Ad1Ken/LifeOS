# Architecture

## Purpose

This document describes the high-level architecture of Life OS, the responsibilities of each layer, and how data flows through the application.

---

## Architectural Style

Life OS follows the principles of **Clean Architecture** to keep the application maintainable, testable, and scalable.

The application is divided into independent layers where dependencies always point inward toward the domain.

---

## Architecture Layers

### Domain

The Domain layer contains the core business entities and business rules.

Examples:

- User
- Task
- Goal
- Habit

This layer has no dependencies on any other project.

---

### Application

The Application layer contains the business use cases.

Responsibilities include:

- Commands
- Queries
- DTOs
- Interfaces
- Validation

---

### Infrastructure

The Infrastructure layer provides implementations for external services.

Examples:

- PostgreSQL
- Entity Framework Core
- Authentication
- File Storage
- Notification Services

---

### API

The API layer is the application's entry point.

Responsibilities:

- HTTP Endpoints
- Authentication
- Dependency Injection
- Swagger
- Request/Response Handling

---

## Dependency Flow

API
↓
Application
↓
Domain

Infrastructure implements interfaces defined in the Application layer.

---

## Future Improvements

As the platform grows, the architecture may include:

- Background workers
- Event-driven messaging
- Caching
- Search engine
- AI services