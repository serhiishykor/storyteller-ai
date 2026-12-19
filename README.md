# StoryTeller

StoryTeller is a web application for creating and chatting about stories. The solution contains an ASP.NET Core API and a React frontend. The API uses PostgreSQL with pgvector for persistence and an Ollama-compatible service for language model and embedding requests.

## Repository layout

- `StoryTeller.WebAPI` — ASP.NET Core API, controllers, authentication, CORS, and application startup.
- `StoryTeller.Services` — application services for users, children, characters, stories, chat, and embeddings.
- `StoryTeller.Database` — Entity Framework Core database context, repositories, and database registration.
- `StoryTeller.Models` — shared entities, request/response models, configuration, and enums.
- `StoryTeller.Llm` — LLM integration project.
- `StoryTeller.Postgres` — PostgreSQL Docker Compose configuration and database initialization files.
- `StoryTeller.React` — React, TypeScript, Vite, and Tailwind frontend.

## Prerequisites

- .NET 10 SDK
- Node.js and npm (use a current LTS release)
- Docker Compose, if running PostgreSQL locally in a container
- Ollama or another compatible LLM service, if using story generation and chat

## Run locally

### 1. Start PostgreSQL

From the repository root:

```sh
docker compose -f StoryTeller.Postgres/docker-compose.yaml up -d
```

The compose file exposes PostgreSQL on port `5432` and creates the `storyteller` database. Its default local credentials are `postgres` / `postgres`; change them before using this setup outside a local development environment. Initialization scripts are mounted from `StoryTeller.Postgres/init` and `StoryTeller.Postgres/Tables` when those directories are present.

### 2. Configure and start the API

The default API configuration is in `StoryTeller.WebAPI/appsettings.json`. It expects PostgreSQL at `localhost:5432` and an Ollama-compatible service at `http://localhost:11434`. The configured chat model is `gemma4:12b`; the embedding model is `nomic-embed-text` with dimension `768`. Ensure the selected models are available to your LLM service.

Override settings locally with .NET user secrets or environment variables. For example, PowerShell environment variable names use double underscores for nested configuration keys:

```powershell
$env:ConnectionStrings__Postgres = "Host=localhost;Port=5432;Database=storyteller;Username=postgres;Password=postgres"
$env:LLM__BaseUrl = "http://localhost:11434"
$env:LLM__Embeddings__BaseUrl = "http://localhost:11434"
dotnet run --project StoryTeller.WebAPI
```

The checked-in launch profiles serve HTTP at `http://localhost:5106` and HTTPS at `https://localhost:7004`. The development OpenAPI document is available at `/openapi/v1.json` on the API host.

### 3. Start the frontend

In another terminal:

```sh
cd StoryTeller.React
npm ci
npm run dev
```

Vite serves the app at `http://localhost:5173`. Its development proxy forwards `/api` requests to `https://localhost:7004`; run the API with the HTTPS launch profile when using the frontend proxy.

## Build and lint

From the repository root, build the .NET solution:

```sh
dotnet build StoryTeller.slnx
```

From `StoryTeller.React`, build or lint the frontend:

```sh
npm run build
npm run lint
```

There is currently no test project or configured test command.

## Configuration notes

The API reads settings through ASP.NET Core configuration. Important settings include:

- `ConnectionStrings:Postgres` — PostgreSQL connection string.
- `Cors:AllowedOrigins` — browser origins allowed by the API; the default allows the Vite development server.
- `LLM:BaseUrl`, `LLM:Model`, and `LLM:ApiKey` — chat model endpoint and credentials.
- `LLM:Embeddings:BaseUrl`, `LLM:Embeddings:Model`, `LLM:Embeddings:ApiKey`, and `LLM:Embeddings:Dimension` — embeddings endpoint and settings.

Do not commit real credentials or production connection strings. Use user secrets or environment variables for local overrides and deployment configuration.
