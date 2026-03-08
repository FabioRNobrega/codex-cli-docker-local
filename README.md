# Codex Local Demo | Fábio R. Nóbrega

This project is a local Docker-first ASP.NET Core MVC playground built with [.NET 10](https://learn.microsoft.com/en-us/aspnet/core/mvc/overview?view=aspnetcore-10.0).

It provides a simple MVC web app (`/` and `/health`) styled with DaisyUI + Tailwind CDN, plus a containerized Codex CLI environment for development workflows in the same repository.

We use:

- .NET SDK 10.0
- ASP.NET Core MVC (Razor Views)
- xUnit + Microsoft.AspNetCore.Mvc.Testing
- Docker + Docker Compose
- Makefile-driven local workflows
- Codex CLI container (`codex` service)

## Table of Contents

- [Install](#install)
- [Usage](#usage)
- [Architecture](#architecture)
- [Troubleshooting](#troubleshooting)
- [Git Guideline](#git-guideline)

## Install

Clone the repo and enter the project folder:

```bash
git clone <repo-url>
cd codex-local-demo
```

Make sure Docker Desktop (or Docker Engine) is installed and running.

Build images:

```bash
make docker-build
```

Start the stack:

```bash
make docker-run
```

This starts:

- `api` -> ASP.NET Core MVC app (port `8080`)
- `codex` -> Codex CLI container (run on demand with `make codex-run`)

## Usage

Once running, open:

```bash
http://localhost:8080/
```

Routes:

- `/` -> Home page (MVC view)
- `/health` -> Health page (MVC view)

Useful commands:

```bash
make api-logs      # tail API logs
make logs          # tail all compose logs
make api-restart   # restart API container
make test          # run xUnit tests in .NET SDK container
make codex-run     # open interactive Codex session
make docker-down   # stop stack and remove volumes
```

You can also enter the API container shell:

```bash
docker compose exec api bash
```

## Architecture

### Service Overview

```mermaid
flowchart LR
    user([Browser])
    api([API<br/>ASP.NET Core MVC])
    codex([Codex CLI<br/>Dev Container])

    user --> api
    codex --> api
```

## Troubleshooting

### View 'Index' was not found

Confirm view paths exist:

- `api/Views/Home/Index.cshtml`
- `api/Views/Health/Index.cshtml`
- `api/Views/Shared/_Layout.cshtml`

Then restart:

```bash
make api-restart
```

### Razor error with Tailwind CDN (`@tailwindcss`)

In `.cshtml`, escape `@` as `@@`:

```html
<script src="https://cdn.jsdelivr.net/npm/@@tailwindcss/browser@4"></script>
```

### Clean rebuild

```bash
make docker-down
make docker-build
make docker-run
```

## Git Guideline

Follow clear naming and commit conventions.

### Branches

- Feature: `feat/branch-name`
- Hotfix: `hotfix/branch-name`
- POC: `poc/branch-name`

### Commit prefixes

- Chore: `chore(context): message`
- Feat: `feat(context): message`
- Fix: `fix(context): message`
- Refactor: `refactor(context): message`
- Tests: `tests(context): message`
- Docs: `docs(context): message`
