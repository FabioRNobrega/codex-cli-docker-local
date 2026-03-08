SHELL := /bin/bash

.PHONY: docker-run docker-down docker-build logs api-logs api-restart test codex-run codex-yolo

## Start API service in detached mode
docker-run:
	docker compose up -d --build
	@echo "API is starting at http://localhost:8080"

## Stop services and remove volumes
docker-down:
	docker compose down -v

## Rebuild images from scratch
docker-build:
	docker compose build --no-cache

## Tail logs for all compose services
logs:
	docker compose logs -f

## Tail logs for API only
api-logs:
	docker compose logs -f api

## Restart API service
api-restart:
	docker compose restart api

## Run unit/integration tests in .NET SDK container
test:
	docker run --rm -v "$$(pwd):/workspace" -w /workspace mcr.microsoft.com/dotnet/sdk:10.0 dotnet test codex-local-demo.sln

## Run interactive Codex session in Docker for this repo
codex-run:
	docker compose run --rm codex