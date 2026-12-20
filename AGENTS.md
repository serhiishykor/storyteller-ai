# Repository Guidelines

## Project Structure & Module Organization

`StoryTeller.slnx` contains the .NET backend projects. `StoryTeller.Models` holds shared entities, requests, configuration, and enums; `StoryTeller.Database` contains persistence infrastructure; `StoryTeller.Services` contains application services; and `StoryTeller.WebAPI` contains the ASP.NET Core entry point, controllers, and settings. The React frontend is in `StoryTeller.React`: application code and styles are under `src/`, static files under `public/`, and Vite/TypeScript/ESLint configuration at the project root. No test projects are present currently.

## Build, Test, and Development Commands

Run commands from the repository root unless noted:

- `dotnet build StoryTeller.slnx` builds all backend projects.
- `dotnet run --project StoryTeller.WebAPI` starts the API locally.
- `npm ci` (from `StoryTeller.React`) installs the frontend dependencies from the lockfile.
- `npm run dev` starts the Vite development server.
- `npm run build` type-checks TypeScript and creates the production frontend bundle.
- `npm run lint` runs ESLint on the frontend.
- `npm run preview` serves the built frontend locally.

There is no configured test command yet; add and document one when introducing a test project or framework.

## Coding Style & Naming Conventions

Follow the existing language conventions: C# types and public members use `PascalCase`; locals and parameters use `camelCase`. Keep backend code organized by responsibility within the existing projects and folders. Frontend components and pages use `.tsx` files with `PascalCase` names (for example, `StoriesPage.tsx`); utilities and services use `.ts` files. Use two spaces for TypeScript indentation, keep imports explicit, and run `npm run lint` before submitting frontend changes. Preserve the existing nullable and implicit-using settings in .NET projects. Use singular names for DTOs, Service and Controller naming e.g. `UserController`, not `UsersController`. Commit messages use `<type>(<scope>): <short description>`; use `feat` for features and `fix` for bug fixes.

## Project folders guidance

- Database entities should be stored in `StoryTeller.Models\Entities\<FeatureName>\` folders, separated by features e.g. `Family`, `Story`, `LLM`.
- DTOs should be stored in `StoryTeller.Models\<FeatureName>` folders, separated by features e.g. `Family`, `Story`, `LLM`. One DTO per file.
- Enumerations and Safe-type enums should be stored in `StoryTeller.Models\Enums\<FeatureName>` folders, separated by features e.g. `Family`, `Story`, `LLM`.
- Services should be stored in the `StoryTeller.Services\<FeatureName>` folders, separated by features e.g. `Family`, `Story`, `LLM`.
- All DB and Services implementations should be added to the DI container only using the extension methods from the `Extensions\ServiceCollectionExtensions.cs` file. Keep the same behavior and folder structure for all projects.
- Add explicit folder entries to the Models and Services projects for newly created Feature folders, so the they appear in Solution Explorer after the projects refresh.
- Keep provider-neutral tool infrastructure (`ITool`, `ToolDefinition`, `ToolCall`, and `ToolsRepository`) in `StoryTeller.Llm\Tools`. Put concrete application tool implementations in `StoryTeller.Services\Tools\<FeatureName>` using the `StoryTeller.Services.Tools.<FeatureName>` namespace.
- Register concrete tools and their Services dependencies through `StoryTeller.Services\Extensions\ServiceCollectionExtensions.cs`; do not add feature-specific tools to the LLM project.

## Security & Configuration Tips

Keep credentials and machine-specific values out of committed settings. Use ASP.NET Core user secrets or environment variables for local secrets, and review `appsettings*.json` before committing configuration changes.