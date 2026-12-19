# StoryTeller

StoryTeller is a web application for creating children's stories. The solution contains an ASP.NET Core API and a React frontend. The API stores data and vector embeddings in PostgreSQL with pgvector, uses the Anthropic SDK for streamed chat generation, and uses Ollama's embedding API for vector generation.

## Repository layout

- `StoryTeller.WebAPI` — ASP.NET Core API, controllers, authentication, CORS, and application startup.
- `StoryTeller.Services` — application services for users, children, characters, stories, chat, and embeddings.
- `StoryTeller.Database` — Entity Framework Core database context, repositories, and database registration.
- `StoryTeller.Models` — shared entities, request/response models, configuration, and enums.
- `StoryTeller.Postgres` — PostgreSQL Docker Compose configuration and SQL initialization scripts.
- `StoryTeller.React` — React, TypeScript, Vite, and Tailwind frontend.

The .NET solution file currently includes the API, services, database, and models projects. The PostgreSQL setup is managed separately through Docker Compose.

## Prerequisites

- .NET 10 SDK
- Node.js and npm (use a current LTS release)
- Docker Compose, if running PostgreSQL locally in a container
- An Anthropic API key and a compatible chat model, if using story generation and chat
- Ollama with the configured embedding model, if using semantic search and embedding features

## Run locally

### 1. Start PostgreSQL

From the repository root:

```sh
docker compose -f StoryTeller.Postgres/docker-compose.yaml up -d
```

The compose file runs `pgvector/pgvector:pg17`, exposes PostgreSQL on port `5432`, and creates the `storyteller` database. Its default local credentials are `postgres` / `postgres`; change them before using this setup outside a local development environment. On first initialization, `StoryTeller.Postgres/init/01-init.sql` enables the `vector` extension and applies the scripts in `StoryTeller.Postgres/Tables` to create and update the schema. These scripts are run by the PostgreSQL image only when the data volume is first created.

### 2. Configure and start the API

The API reads configuration from `StoryTeller.WebAPI/appsettings.json`. It expects PostgreSQL at `localhost:5432`. Chat generation is implemented through the Anthropic SDK; `LLM:BaseUrl`, `LLM:ApiKey`, `LLM:Model`, and `LLM:MaxTokens` configure that client. Embeddings are generated through Ollama's `/api/embed` endpoint using `LLM:Embeddings:BaseUrl`, `LLM:Embeddings:Model`, and `LLM:Embeddings:Dimension`.

The checked-in settings currently name `gemma4:12b` as the chat model and point both chat and embeddings at `http://localhost:11434`. Configure `LLM:BaseUrl` and `LLM:ApiKey` for the Anthropic-compatible chat endpoint and credentials you intend to use. For embeddings, run Ollama locally and make sure the configured model (currently `nomic-embed-text`) returns vectors of the configured 768 dimensions.

Override settings locally with .NET user secrets or environment variables. For example, PowerShell environment variable names use double underscores for nested configuration keys:

```powershell
$env:ConnectionStrings__Postgres = "Host=localhost;Port=5432;Database=storyteller;Username=postgres;Password=postgres"
$env:LLM__BaseUrl = "https://api.anthropic.com"
$env:LLM__ApiKey = "your-anthropic-api-key"
$env:LLM__Model = "your-chat-model"
$env:LLM__Embeddings__BaseUrl = "http://localhost:11434"
dotnet run --project StoryTeller.WebAPI
```

Keep API keys in user secrets or environment variables. Do not place real keys in committed settings files.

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
