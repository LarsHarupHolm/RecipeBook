# RecipeBook

A shared recipe collection for everyday cooking.

![Target framework: .NET 10](https://img.shields.io/badge/target-.NET%2010-512BD4) ![License: MIT](https://img.shields.io/badge/license-MIT-42634C)

## Overview

RecipeBook is a personal open-source project for private recipe management. It combines a shared digital cookbook with practical tools for discovering meals and cooking together. The initial application targets a single household with two approved user accounts, a Danish user interface, and a mobile-first experience. The source code is public; application data is private. The product display name is configurable.

## Project status

The project is in its initial development phase. The specifications and implementation plan are available, but this starter package does not contain a runnable application. [ROADMAP.md](docs/ROADMAP.md) is the authoritative source of implementation progress. The features and technologies below describe the intended scope, not a claim that they are already implemented.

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
├── Directory.Packages.props
├── global.json
├── compose.yaml
├── RecipeBook.slnx
├── LICENSE
└── README.md
```

The tree is a target, not a statement that all files or projects exist. Test projects are placed alongside production projects under `src/`. The project and `.csproj` names use `.Tests`, `.IntegrationTests` or `.EndToEndTests` suffixes. Class-focused tests mirror implementation folders and namespaces and use matching class names with test suffixes. Isolated bUnit tests are in Web.Tests; integration and browser suites are separate.

## Getting started

The first step is to review [AGENTS.md](AGENTS.md), then start task M0.01 in the [roadmap](docs/ROADMAP.md). The starter package contains documentation and baseline code-style/build configuration only. There are no verified application startup, migration or test commands yet.

Planned prerequisites are Git, a supported .NET 10 SDK, Docker with Compose, and Codex CLI if using the agent-assisted workflow. Visual Studio or another compatible editor may be used. The required SDK version, dependency restore, local services, secrets, migrations, development authentication and verified commands will be documented as their implementation tasks are completed. Do not configure production credentials for local development.

## Testing and code quality

Tests are part of each vertical slice. Domain and Application tests cover business behavior; isolated Infrastructure and Web tests cover local logic and UI components. Dedicated Infrastructure and Web integration tests use actual local test services where appropriate, and Web end-to-end tests exercise browser workflows. CI will run the required suites, formatting, build and dependency audit checks. See [AGENTS.md](AGENTS.md) and [ARCHITECTURE.md](docs/ARCHITECTURE.md) for conventions and the Definition of Done. Commands will be added only after verification in the repository.

## Working with Codex

Use one explicitly approved roadmap task at a time. Codex may implement, test, document and create local commits within that scope. Example prompt:

```text
Read AGENTS.md and the relevant project documentation.
Implement task M0.01 from docs/ROADMAP.md only.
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
