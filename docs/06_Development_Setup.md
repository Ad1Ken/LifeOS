# Development Setup

## Purpose

This document explains how to set up the Life OS development environment.

---

## Prerequisites

Install the following software:

- Git
- .NET SDK 10
- Node.js (LTS)
- PostgreSQL
- Visual Studio Code

---

## Recommended VS Code Extensions

- C#
- C# Dev Kit
- ESLint
- Prettier
- GitLens
- Error Lens

---

## Clone Repository

```bash
git clone <repository-url>
cd LifeOS
```

---

## Backend

Navigate to the backend folder.

Restore packages.

```bash
dotnet restore
```

Build the solution.

```bash
dotnet build
```

---

## Frontend

Navigate to the frontend folder.

```bash
npm install
```

Run the development server.

```bash
npm run dev
```

---

## Database

Install PostgreSQL.

Database configuration will be documented once Entity Framework Core is configured.

---

## Notes

Always use the latest stable versions unless otherwise specified.