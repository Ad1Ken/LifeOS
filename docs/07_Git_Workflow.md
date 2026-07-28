# Git Workflow

## Purpose

This document defines the Git workflow used for the Life OS project.

---

## Branch Strategy

The project uses the following branches:

- main
- feature/*

Examples:

- feature/database
- feature/authentication
- feature/frontend

---

## Commit Messages

Follow the Conventional Commits specification.

Examples:

docs: add project overview

feat: implement user authentication

fix: resolve login validation issue

refactor: simplify repository implementation

---

## Workflow

1. Create a feature branch.
2. Implement the feature.
3. Commit changes.
4. Push the branch.
5. Create a Pull Request.
6. Merge into main.

---

## Best Practices

- Keep commits small.
- Commit frequently.
- Write descriptive commit messages.
- Never commit secrets.