# AGENTS.md

This repository is the codebase of **CustomTaskFlow**, an ASP.NET Core task-management API built as a learning project toward production-grade engineering. All application code is written by the repository owner; AI assistance is limited to explanations, hints, architecture review, and feedback unless explicitly requested otherwise.

## Working agreements

- Do not write or modify application code unless explicitly asked. Prefer hints, questions, and code review.
- Keep changes small, focused, and safe to commit; use a feature branch for non-trivial work.
- Follow existing conventions: thin controllers, business logic in `Services`, data access in `Repositories`, DTOs at the API boundary.
- Never commit secrets. Development secrets belong in `dotnet user-secrets` or environment variables.
- Run `dotnet build` (and `dotnet test` once tests exist) before committing.
- Use Conventional Commits (`feat:`, `fix:`, `refactor:`, `test:`, `docs:`, `chore:`).

## Learning context

Mentoring notes, roadmap, and current progress live in a separate private repository, `../CustomTaskFlow-Notes` (not part of this repository). Before starting a learning session, read `../CustomTaskFlow-Notes/PROGRESS.md` and `../CustomTaskFlow-Notes/AGENTS.md` when available.
