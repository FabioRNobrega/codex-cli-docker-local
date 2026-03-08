# AGENTS.md

## Project Overview
- This repository is a Docker-first .NET API demo.
- API project: `api/` (`Api.csproj`, target framework `net10.0`).
- Test project: `api.tests/` (`xUnit` integration tests using `WebApplicationFactory`).
- Solution file: `codex-local-demo.sln`.
- Main API routes:
  - `GET /`
  - `GET /health`

## Container Setup
- `api` service runs the .NET app with `dotnet watch` on port `8080`.
- `codex` service runs Codex CLI in a separate container for interactive coding.
- Source code is bind-mounted into containers from the host workspace.

## Standard Workflow
1. Build images:
   - `make docker-build`
2. Start API:
   - `make docker-run`
3. Run Codex interactive session:
   - `make codex-run`

## .NET Command Rules
- Prefer running .NET commands through Docker in this repo.
- If using hostless workflow, use the existing make target:
  - `make test`
- If running directly against the `api` service container, use:
  - `docker compose exec api dotnet --info`
  - `docker compose exec api dotnet restore /src/Api.csproj`
  - `docker compose exec api dotnet build /src/Api.csproj -c Debug`
  - `docker compose exec api dotnet test /workspace/codex-local-demo.sln` (only if solution is available in container path)

## Testing
- Preferred command:
  - `make test`
- This runs tests in `mcr.microsoft.com/dotnet/sdk:10.0` with the workspace mounted at `/workspace`.

## Notes for Agents
- Keep edits focused and minimal.
- Do not commit generated artifacts (`bin/`, `obj/`).
- If permission issues appear in bind mounts, restart containers and clean stale outputs (`api/bin`, `api/obj`).
