# RecipeBook

A shared recipe collection for everyday cooking.

![Target framework: .NET 10](https://img.shields.io/badge/target-.NET%2010-512BD4) ![License: MIT](https://img.shields.io/badge/license-MIT-42634C)

## Overview

RecipeBook is a personal open-source project for private recipe management. The planned application combines a shared digital cookbook with practical tools for discovering meals and cooking together. The initial application targets a single household with two approved user accounts, a Danish user interface, and a mobile-first experience. The source code is public; application data is private. The product display name is configurable.

## Project status

The .NET 10 solution contains four production projects and a minimal Blazor startup page for local development. The roadmap tracks implementation of the planned features and technologies below. [Roadmap](docs/ROADMAP.md)

## Planned features

- Shared recipes with ingredients, steps, categories, tags, drafts and private image galleries.
- Ingredient-based discovery, pantry staples, advanced filters and random meal inspiration with or without ingredient selection.
- Individual ratings, shared averages and shared or private notes.
- Serving adjustment, interactive cooking mode and ingredient/step checklists.
- Cooking history, untried and not-recently-cooked recipes, and statistics.
- Recipe printing, PDF and data exports, and recipe trash/restoration.
- Responsive online PWA with light, dark and system themes.

## Planned technology stack

| Area | Technology |
|---|---|
| Application | C#, .NET 10, ASP.NET Core |
| UI | Blazor Interactive Server, MudBlazor |
| Data | EF Core, SQL Server, Azure SQL |
| Identity | ASP.NET Core Identity, Google and Microsoft external login |
| Hosting | Azure App Service, private Blob Storage, Key Vault, Bicep |
| Local development | Docker Compose, SQL Server Developer, Azurite |
| Tests | xUnit v3, Moq, AutoFixture, bUnit, Testcontainers, Playwright |
| Automation | GitHub Actions, Renovate, Codex CLI |

Conditional image/PDF dependencies and cloud assumptions require early verification; see the architecture and M1 in the roadmap.

## Architecture

A pragmatic Clean Architecture modular monolith with vertical slices. Domain contains business rules; Application owns use cases and ports; Infrastructure provides persistence and external adapters; Web contains the UI and composition root. See [ARCHITECTURE.md](docs/ARCHITECTURE.md) for boundaries, security, and technical decisions.

## Planned repository structure

```text
RecipeBook/
├── src/
│   ├── RecipeBook.Domain/
│   ├── RecipeBook.Domain.Tests/
│   ├── RecipeBook.Application/
│   ├── RecipeBook.Application.Tests/
│   ├── RecipeBook.Infrastructure/
│   ├── RecipeBook.Infrastructure.Tests/
│   ├── RecipeBook.Infrastructure.IntegrationTests/
│   ├── RecipeBook.Web/
│   ├── RecipeBook.Web.Tests/
│   ├── RecipeBook.Web.IntegrationTests/
│   └── RecipeBook.Web.EndToEndTests/
├── docs/
│   ├── REQUIREMENTS.md
│   ├── ARCHITECTURE.md
│   ├── DESIGN.md
│   └── ROADMAP.md
├── infra/
├── scripts/
├── .github/workflows/
├── .editorconfig
├── .gitattributes
├── AGENTS.md
├── Directory.Build.props
├── Directory.Build.targets
├── Directory.Packages.props
├── global.json
├── compose.yaml
├── RecipeBook.slnx
├── LICENSE
└── README.md
```

The tree is a target, not a statement that all files or projects exist. Test projects are placed alongside production projects under `src/`. The project and `.csproj` names use `.Tests`, `.IntegrationTests` or `.EndToEndTests` suffixes. Class-focused tests mirror implementation folders and namespaces and use matching class names with test suffixes. Isolated bUnit tests are in Web.Tests; integration and browser suites are separate.

## Getting started

Install the exact .NET SDK version specified in `global.json` (`10.0.404`).
SDK roll-forward is disabled and prerelease SDKs are excluded.
From the repository root, confirm the selected version with `dotnet --version` before running these commands.

```sh
dotnet restore RecipeBook.slnx --locked-mode
dotnet build RecipeBook.slnx --configuration Release --no-restore
dotnet run --project src/RecipeBook.Web --configuration Release --no-build
```

Open `http://127.0.0.1:5130` to see the Danish startup page. The launch profile uses `Development` and binds to loopback. The page defaults to the name Opskriften. Set the `ProductName` configuration key to change the title and heading. The startup page is available only in `Development` and runs without local services.

Declare explicit NuGet package versions in `Directory.Packages.props` and commit each project's `packages.lock.json`.
The pinned SDK supplies the version of the Web project's implicit `Microsoft.AspNetCore.App.Internal.Assets` package.
When updating dependencies or the SDK, regenerate any affected lockfiles with `dotnet restore RecipeBook.slnx --force-evaluate`
and verify the result with a locked restore.

Read the repository instructions and check the roadmap before starting an approved task. [Agent instructions](AGENTS.md) · [Roadmap](docs/ROADMAP.md)

## Tests and code quality

After the locked restore, check formatting with `dotnet format RecipeBook.slnx --verify-no-changes --no-restore`. Review the manual style rules alongside the formatter result. [Agent instructions](AGENTS.md)

The solution includes seven xUnit v3 test projects and uses Microsoft Testing Platform. After a Release build, list the discovered cases with `dotnet test --solution RecipeBook.slnx --configuration Release --no-build --list-tests`.

Run the unit, component and integration projects without installing a browser. These two project path patterns also select the suites for the planned Linux CI job.

```sh
for project in src/RecipeBook.*.Tests/*.csproj src/RecipeBook.*.IntegrationTests/*.csproj; do
  dotnet test --project "$project" --configuration Release --no-build || exit $?
done
```

Run the browser suite separately. Install Playwright's pinned Chromium headless shell after building or updating Playwright. The test starts its own loopback Kestrel host on a dynamic port.

```sh
pwsh src/RecipeBook.Web.EndToEndTests/bin/Release/net10.0/playwright.ps1 install chromium --only-shell
dotnet test --project src/RecipeBook.Web.EndToEndTests/RecipeBook.Web.EndToEndTests.csproj --configuration Release --no-build
```

See the Playwright documentation for Linux system dependencies and the .NET installer API. The restored Playwright package includes licenses and notices for its bundled driver and Node.js under `.playwright/`. [Playwright browser setup](https://playwright.dev/dotnet/docs/browsers)

Collect Cobertura line coverage separately for Domain and Application. The respective guidance is 90% and 80% once there is business code to measure. The percentages are reporting targets.

```sh
dotnet test --project src/RecipeBook.Domain.Tests/RecipeBook.Domain.Tests.csproj --configuration Release --no-build \
  --results-directory artifacts/coverage/domain -- --coverlet --coverlet-output-format cobertura --coverlet-include '[RecipeBook.Domain]*'
dotnet test --project src/RecipeBook.Application.Tests/RecipeBook.Application.Tests.csproj --configuration Release --no-build \
  --results-directory artifacts/coverage/application -- --coverlet --coverlet-output-format cobertura --coverlet-include '[RecipeBook.Application]*'
```

The Domain, Application and Infrastructure smoke tests verify assembly loading until those projects expose behavior. Web smoke tests cover the configurable heading, Development and Production HTTP status, and browser rendering of the Danish startup page. All current test inputs are synthetic. Database, storage and feature-specific workflows will be tested as their implementations land. [Architecture](docs/ARCHITECTURE.md)

## Working with Codex

Use one explicitly approved roadmap task at a time. Codex may implement, test, document and create local commits within that scope. Example prompt:

```text
Read AGENTS.md and the relevant project documentation.
Implement task <task-id> from docs/ROADMAP.md only.
Check dependencies and the working tree first.
Follow the acceptance criteria and Definition of Done.
Run required verification, update the roadmap with actual evidence,
and create appropriate local Conventional Commits.
Do not push, create a pull request, merge, deploy, or provision
resources without my explicit approval.
Stop after the task and report in English.
```

## Development workflow

This is a personally maintained project, not an actively solicited community project. Development follows GitHub Flow with short-lived branches, Conventional Commits, passing checks and squash merges. Push, pull requests, releases and infrastructure changes follow the owner approval rules in AGENTS.md. Do not change project scope or architecture without approval.

## Documentation

| Document | Purpose |
|---|---|
| [Requirements](docs/REQUIREMENTS.md) | Product scope and business rules |
| [Architecture](docs/ARCHITECTURE.md) | Technical decisions and constraints |
| [Design](docs/DESIGN.md) | Nordic Kitchen design and UX |
| [Agent instructions](AGENTS.md) | Development rules, code style and verification |
| [Roadmap](docs/ROADMAP.md) | Implementation tasks, dependencies and progress |

## Security and privacy

The repository must never contain real user data, private recipes, credentials, production URLs or concrete production configuration. The application is intended for pre-approved accounts only, with server-side authorization, private storage and owner-only private notes. Local development and automated tests use synthetic data. See the requirements and architecture for the complete security model.

## License

RecipeBook project code is licensed under the [MIT License](LICENSE). Third-party libraries and assets remain subject to their own licenses. The license does not grant access to private application data.
