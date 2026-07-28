# Technology Stack

## Purpose

This document explains the technologies used in Life OS and the reasoning behind each technology choice.

---

## Frontend

- React
- TypeScript
- Vite
- Tailwind CSS
- shadcn/ui
- React Router
- TanStack Query
- React Hook Form
- Zod

Reason:

React provides a mature ecosystem, excellent community support, and valuable industry experience while enabling a modern, component-based architecture.

---

## Backend

- ASP.NET Core (.NET 10)
- Entity Framework Core
- FluentValidation
- Serilog
- Swagger

Reason:

ASP.NET Core offers excellent performance, scalability, and a clean architecture that aligns well with enterprise application development.

---

## Database

- PostgreSQL

Reason:

PostgreSQL is a powerful open-source relational database with excellent support for complex queries, scalability, and reliability.

---

## Authentication

- JWT Authentication

---

## Version Control

- Git
- GitHub

---

## Technologies Not Used

### Docker

Not required during the initial development phase to keep the development environment simple.

### .NET MAUI

React was chosen to gain frontend experience while maintaining flexibility for future web development.

### Bruno

Swagger is sufficient for API development during the early stages of the project.

---

## Future Technologies

Potential additions include:

- Redis
- RabbitMQ
- Elasticsearch
- Firebase Notifications
- AI APIs