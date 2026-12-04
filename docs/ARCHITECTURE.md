# RecipeBook — Architecture

**Status:** Owner-selected architecture baseline, 3 December 2026  
**Scope:** All nine architecture review rounds  
**Companion:** [REQUIREMENTS.md](REQUIREMENTS.md)

This document defines the technical design of RecipeBook, a private recipe application for two approved users of one household, developed in a public GitHub repository. The product requirements remain the authority for user-visible behavior. Architecture decisions made after the initial requirements baseline refine its previously open technical choices. Changes to agreed scope or budget require owner approval. Proposed implementation details and verification gates are identified explicitly; they are not claims of completed implementation.

## 1. Architectural drivers and decisions

| ID | Decision |
|---|---|
| ARC-001 | .NET 10 LTS, C#, Blazor Web App; English code, comments, documentation and commits; Danish initial UI. |
| ARC-002 | Pragmatic Clean Architecture with Vertical Slices, deployed as one modular monolith. |
| ARC-003 | Four production projects: Domain, Application, Infrastructure and Web. |
| ARC-004 | Lightweight CQRS with direct injection of handlers; one database, no mediator or separate read database. |
| ARC-005 | Aggregate-specific repositories for writes, query interfaces for reads, one Unit of Work per command. |
| ARC-006 | Pragmatic rich domain model, immutable record value objects and explicit invariants. |
| ARC-007 | Small internal Result pattern for expected failures; exceptions for unexpected failures. |
| ARC-008 | Built-in and explicit manual validation; explicit mapping and LINQ projections. |
| ARC-009 | No general REST API, event bus, domain event infrastructure, event sourcing, microservices or generic repository framework. Introduce abstractions only for concrete needs. |
| ARC-010 | EF Core 10 and SQL Server locally; Azure SQL in production. |
| ARC-011 | Interactive Server, MudBlazor, responsive online PWA. |
| ARC-012 | ASP.NET Core Identity with Google and Microsoft external login, two pre-approved profiles. |
| ARC-013 | Linux Azure App Service F1, Azure SQL serverless, private Blob Storage, Key Vault and Bicep. |
| ARC-014 | Automated build and tests; explicitly approved production releases and infrastructure changes. |
| ARC-015 | Cost target DKK 0/month, acceptable planned cost DKK 10/month; cold starts accepted. SQL pauses at monthly free-limit exhaustion. Paid SKU upgrades require approval. |

## 2. Solution and dependency boundaries

```mermaid
flowchart TD
  Web[RecipeBook.Web] --> Application[RecipeBook.Application]
  Web --> Infrastructure[RecipeBook.Infrastructure]
  Infrastructure --> Application
  Infrastructure --> Domain[RecipeBook.Domain]
  Application --> Domain
```

Arrows indicate allowed production project references. Web uses Infrastructure for composition and registration, not for direct persistence calls from components. Domain has no references to other solution projects. Application does not depend on EF Core, ASP.NET Core, Azure SDKs or Infrastructure. Infrastructure implements Application ports. Keep Domain and Application free of unnecessary external packages.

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
│   ├── main.bicep
│   ├── modules/
│   └── environments/
├── scripts/
├── .github/workflows/
├── compose.yaml
├── RecipeBook.slnx
├── Directory.Build.props
├── Directory.Packages.props
├── global.json
├── .editorconfig
├── renovate.json
├── THIRD-PARTY-NOTICES.md
├── AGENTS.md
├── README.md
├── LICENSE
└── .gitignore
```

Layout is a target, not a requirement to create empty folders or premature projects. The repository uses the MIT License; third-party dependencies and assets retain their own licenses. Product display name is configurable (provisional Danish name: Opskriften), not embedded in technical identifiers.

| Project | Responsibilities |
|---|---|
| Domain | Entities, aggregate roots, value objects, pure business rules, shared domain error/result primitives. |
| Application | Feature-specific commands, queries, handlers, DTOs, use-case validation, authorization checks and ports. |
| Infrastructure | EF Core mappings, migrations, repositories, query implementations, Identity persistence, Blob Storage, image processing, PDF and other external adapters. |
| Web | Razor components, forms, localization, authentication endpoints, authorization policies, HTTP file endpoints, operation scopes and composition root. |

Organize Application and Web by feature: Recipes, Ingredients, RecipeDiscovery, Ratings, CookingHistory, PantryStaples, Statistics, Exports, Home, CookingMode and Settings as relevant to each layer. Within Application, group a use case such as `Features/Recipes/CreateRecipe/` with its command, handler, validation and result where needed. Do not require a separate file for every trivial type. Shared abstractions belong in narrowly scoped folders; avoid a large miscellaneous shared kernel.

## 3. Application execution model

Commands express changes; queries return read models. Handlers are resolved directly through built-in DI, without MediatR or a generic dispatcher. A use case owns its transaction boundary. No HTTP loopback from Blazor to its own server. Dedicated HTTP endpoints are allowed for login, file transfers, exports and liveness.

```mermaid
sequenceDiagram
  participant UI as Component or HTTP endpoint
  participant Scope as Operation scope
  participant H as Command handler
  participant R as Aggregate repositories
  participant U as Unit of Work
  UI->>Scope: Open scope with trusted current user
  Scope->>H: Resolve and invoke handler
  H->>H: Authorize and validate
  H->>R: Load and modify aggregates
  H->>U: SaveChangesAsync
  U-->>H: Commit or failure
  H-->>UI: Result / DTO
  Note over Scope,U: Dispose scope and DbContext after operation
```

Repositories load and persist aggregate roots, not individual child entities. They do not commit independently. Application defines a minimal `IUnitOfWork.SaveChangesAsync(CancellationToken)` port, implemented using EF Core's existing transaction and change tracking. Repositories in one command share a DbContext. A single SaveChanges transaction is sufficient for ordinary atomic writes; operations requiring multiple database statements/commits must explicitly coordinate transactions and retry semantics. A failed operation must not leave a reusable dirty context. Queries use dedicated interfaces, no tracked entities or IQueryable returned across boundaries.

Example contracts (illustrative, not final signatures):

```csharp
public interface IRecipeRepository
{
    Task<Recipe?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    void Add(Recipe recipe);
    void Remove(Recipe recipe);
}

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
```

Ingredient merge is a concrete justification for shared commit: transfer references in recipes and pantry staples, reconcile names and synonyms, remove the source ingredient and commit atomically. No separate generic repository, homemade change tracker or transaction engine.

### 3.1 Results, validation and mapping

Implement small `Result` and `Result<T>` types with structured errors, stable English error codes and multiple validation errors when needed. Distinguish validation, not found, conflict, unauthorized, forbidden and business-rule failures; unexpected exceptions remain exceptions. Translate errors in Web into localized user messages. Do not expose exception details to users. No functional programming framework required.

- Web: EditForm, EditContext, DataAnnotations where useful, ValidationMessageStore for application errors.
- Application: explicit validation of inputs, authorization and cross-aggregate requirements; must never rely on UI validation.
- Domain: constructors/factories and domain methods enforce invariants; expected invalid input can produce Result failures.
- Database: constraints provide a final integrity boundary.

No FluentValidation, AutoMapper or external Result package. Use explicit mapping and server-side LINQ projections. Form models, application commands/DTOs and domain entities remain distinct. Avoid experimental validation APIs as a baseline dependency.

## 4. Domain model

### 4.1 Aggregate boundaries

```mermaid
classDiagram
  class Recipe
  class IngredientGroup
  class RecipeIngredient
  class RecipeStep
  class RecipeImage
  class Ingredient
  class IngredientSynonym
  class CategoryValue
  class Tag
  class RecipeRating
  class RecipeNote
  class CookingHistoryEntry
  class PantryStaple
  class User
  Recipe "1" *-- "0..*" IngredientGroup
  IngredientGroup "1" *-- "0..*" RecipeIngredient
  Recipe "1" *-- "0..*" RecipeStep
  Recipe "1" *-- "0..10" RecipeImage
  RecipeIngredient --> Ingredient
  Ingredient "1" *-- "0..*" IngredientSynonym
  Recipe --> CategoryValue
  Recipe --> Tag
  RecipeRating --> Recipe
  RecipeRating --> User
  RecipeNote --> Recipe
  RecipeNote --> User
  CookingHistoryEntry --> Recipe
  CookingHistoryEntry --> User
  PantryStaple --> Ingredient
```

Diagram is logical, not physical schema; category cardinalities and note multiplicity remain to be refined. Drafts may have no ingredients or steps. Ratings, notes, history, pantry staples, ingredients, tags and users are independent aggregates rather than children loaded with Recipe. Category values are shared reference entities; their exact aggregate implementation is an implementation detail. External login entities are Infrastructure concerns and resolve to an internal User ID.

| Aggregate | Responsibility |
|---|---|
| Recipe | Title, description, serving count, durations, source, ingredient groups and quantities, ordered steps, image metadata/order/primary selection, category and tag references, lifecycle and audit. |
| Ingredient | Canonical name and synonyms, normalization and uniqueness. |
| RecipeRating | One user's score on one recipe. |
| RecipeNote | Shared or owner-private note and ownership rules. |
| CookingHistoryEntry | Preparation date, recording user, number of cooks, optional actual duration and comment. |
| PantryStaple | Shared canonical ingredient reference. |
| Tag | Shared reusable custom tag. |
| User | Internal identity, display name and approval/activation state. |

### 4.2 Entity conventions and value objects

Use `Guid.CreateVersion7()` for new entity identifiers. Do not assume UUID v7 ordering is identical to SQL Server uniqueidentifier ordering; explicitly sort by the required field and stable tie-breaker. Use a simple Entity base class; add AggregateRoot only when useful. Private setters, explicit domain methods and constructors/factories. Expose private backing collections through read-only views (do not leak mutable backing lists). Audit fields only on relevant entities.

Value objects are immutable C# records, normally `sealed record` classes with validated construction and read-only state. Avoid public init setters that allow `with` to bypass invariants; avoid defaultable structs where default violates invariants.

| Value object | Rule |
|---|---|
| RatingScore | Decimal, 1–5 inclusive in 0.5 increments. |
| IngredientQuantity | Nullable decimal, fixed measurement unit, supports nonnumeric amounts; numeric quantities scale proportionally. |
| RecipeDuration | Preparation, cooking and independent total duration; total defaults to suggested sum, not a mandatory equality. |
| IngredientName | Validated name, normalization and comparison. |

Other values such as serving count and number of cooks use primitives with explicit invariants initially. Fixed measurement units use enums with stable persisted values and localized labels; do not reorder persisted numeric values. Category dimensions are fixed (meal type, cuisine, dish type, diet type, main ingredient, cooking method); values are database-backed and users may add them. Custom tags are separate.

### 4.3 Recipe lifecycle and integrity

```mermaid
stateDiagram-v2
  [*] --> Draft
  Draft --> Published: Publish
  Draft --> Trash: Delete
  Published --> Trash: Delete
  Trash --> Draft: Restore original draft
  Trash --> Published: Restore original published recipe
  Trash --> Purged: Explicit purge or expiry cleanup
  Purged --> [*]
```

Implement Draft/Published status independently of `DeletedAtUtc` and `DeletedByUserId`. Publication requires title, positive servings, valid total duration, at least one ingredient and at least one instruction step. Incomplete drafts can be saved but do not participate in discovery. Preserve previous status upon restore. Trash retention is 30 days: deny restoration at expiry even if physical cleanup has not yet run. Remove dependent records and blobs during purge, subject to provider recovery retention. No full revision history. Record creator, creation date, last editor and modification date. A rating or history update does not change Recipe's edit version merely because it references that recipe.

Block deletion of ingredients referenced by existing recipes or other dependent records, including trash where references are retained. Merge ingredients transactionally; reconcile duplicate pantry references and name/synonym collisions. Preserve recipe quantities and groups rather than silently combining quantities. Exact collision rules are to be refined before implementation.

### 4.4 Business rules and proposed refinements

Implement the requirements for search, ratings, history, notes and exports. The following algorithm defaults are proposed where requirements did not fully settle edge cases; confirm before affected implementation.

- Match by distinct canonical required ingredient IDs against selected ingredients union enabled pantry staples; optional-only ingredients do not affect percentage; repeated required IDs count once. Missing count is distinct missing required IDs. Proposed zero-required convention: 100% match, zero missing; must-use/exclusion rules still apply. Proposed must-use requires all specified IDs to occur; exclusion wins and includes optional ingredients. Filter before random selection and pagination. User chooses sort, with a stable tie-breaker. Rating filters exclude missing scores; proposed nulls last for rating sorts.
- Approved discovery refinements: pantry staples are enabled by default with a temporary per-search opt-out. No ingredient selection is required; browse using non-match filters, including explicit must-use/exclusions, without pantry-only match restrictions. Proposed UI semantics: match not evaluated, match thresholds disabled/cleared with explanation, stable newest-added fallback if match sort is selected; confirm precise behavior before implementation. Default active-match sort is highest match percentage. Support longest time since last preparation using the latest history date, with deterministic tie-breaker; null ordering and exact date boundaries remain open.
- Home random selection uses all published, non-deleted recipes independently of discovery state. Discovery random selection uses the entire filtered eligible set before pagination. Each flow avoids immediately repeating its previous suggestion when alternatives exist; empty sets return no suggestion, singleton sets may repeat. Keep previous suggestion as transient UI state and validate eligibility server-side; no persistent recommendation history required. Home “Det er længe siden” opens discovery with a 90-day history filter and no selected ingredients.
- Ratings: one per user and recipe; only owner modifies/removes; average only when both users rated. No favorites.
- Scale amounts from original serving count without persisting changes. Preserve nonnumeric amounts. Define exact unit catalog, display rounding and representation of nonnumeric amounts before implementation.
- History: DateOnly in the household's local calendar, default today; allow past dates. Proposed household timezone Europe/Copenhagen, configurable. Untried means no history entries. Define inclusive recent-period boundaries before implementation.
- Actual total duration deviation for single cook: absolute difference divided by estimated total, preserving signed faster/slower direction; green ≤10%, yellow >10% and ≤25%, red >25%; missing duration, nonpositive estimate or multiple cooks are not comparable. Group duration statistics by number of cooks; never update estimates automatically. Proposed snapshot of estimate per entry preserves historical meaning; recipe-level alert aggregation still open.
- Shared notes accessible to both approved users; private notes only to owner, including projections, exports and endpoints. No public links.

## 5. Persistence and local development

Use SQL Server Developer and Azurite via Docker Compose on Windows. Run .NET on the host. Local configuration uses .NET User Secrets/environment variables; no real user data. Production uses Azure SQL with the same EF Core provider and private Blob Storage. No SQLite substitute for SQL Server integration tests.

```text
RecipeBook.Infrastructure/
  Persistence/
    RecipeBookDbContext.cs
    Configurations/
    Repositories/
    Queries/
    Interceptors/
    Migrations/
    SeedData/
  Storage/
  Identity/
  Exports/
  DependencyInjection.cs
```

### 5.1 Mapping and conventions

Use EF Core Fluent API via `IEntityTypeConfiguration<T>` in Infrastructure; no EF attributes in Domain. Use default EF Core table/column naming conventions (DbSet name where applicable, otherwise entity name). Do not override every table to enforce singular/plural names. Use one `dbo` schema. Explicit configuration only where meaningful: value object mappings, backing fields, precision, relationships, delete behavior, indexes, constraints and concurrency.

Use AsNoTracking for read-only queries and LINQ Select projections directly to DTOs. No lazy loading; no IQueryable exposure from repositories or query interfaces. Server-side offset pagination with Skip/Take and stable sorting. Standard EF LINQ/SQL search, not full-text or separate search engine. Define collation and normalized comparison to support Danish ingredient names without ambiguous collisions. Query performance and generated SQL must be tested at target capacity.

### 5.2 DbContext lifetime and concurrency

Blazor circuit scopes are too long for DbContext. Create an operation-specific DI scope for each command/query, with one shared DbContext for participating repositories and Unit of Work. Dispose after completion. Never retain tracked entities or contexts in component state. Transfer trusted current-user context explicitly into the operation scope; do not rely on IHttpContextAccessor in an interactive circuit. Do not share contexts across concurrent tasks.

Use SQL Server `rowversion` on Recipe aggregate root. Include the original concurrency token in edit DTO/form and command; compare against original edit version, not freshly loaded current version alone. Ensure changes to child entities cause a root UPDATE and enforce the original token in the same transaction. Map concurrency exceptions to Conflict results, preserve unsaved user input, allow reload/reconciliation; no silent last-write-wins. Consider concurrency for other shared editable aggregates where integrity requires it.

Use global query filters for soft-deleted recipes, with explicit scoped access to trash. Related data (ratings, notes, images, history) must also be hidden from ordinary access; query filters alone are not authorization. Explicitly audit any IgnoreQueryFilters use. Retain associated data until purge. Expired entries cannot be restored.

### 5.3 Constraints, auditing and seeding

| Constraint | Design |
|---|---|
| Rating | Unique RecipeId + UserId; valid decimal half-star range. |
| Ingredient name/synonym | Globally unambiguous normalized names, including collisions across primary names and synonyms. |
| Tags | Unique normalized name. |
| Pantry staple | Unique IngredientId. |
| Recipe image | At most ten per recipe, at most one primary; enforce concurrent uploads safely. |
| Recipe | Positive servings when supplied; valid status and durations. |
| Cooking history | Positive number of cooks and positive actual duration if supplied. |
| External login | Unique provider identity key (issuer/subject or validated provider-specific stable identifier). |

Use explicit delete behaviors, foreign keys, appropriate unique/check constraints, indexes on foreign keys and search fields, explicit decimal precision. A cross-table unique constraint cannot be assumed: a unified normalized ingredient-name registry is a candidate design, or use another concurrency-safe database-backed mechanism. Max image count also needs transactional enforcement, not a simple row-level check. These details require integration tests.

Use SaveChangesInterceptor with TimeProvider and trusted current-user abstraction to populate relevant audit fields. Do not overwrite creation metadata. Maintenance uses an explicit system actor convention to be defined, not impersonation. UTC for technical timestamps; DateOnly for preparation dates. CancellationToken on database I/O. Disable sensitive data logging in production.

Migrations live in Infrastructure. Reference data initialized idempotently and separately from synthetic development data. Production initialization must run through approved provisioning/migration path, not runtime schema modifications. Test migration from empty database and representative upgrade paths. No real identities in seed data.

## 6. Web and frontend architecture

Interactive Server is the default render mode, Static SSR for authentication and other appropriate noninteractive pages. Disable prerendering for interactive pages by default. No WebAssembly/client project or general REST layer. MudBlazor is the component library, augmented by custom Razor components. Mobile-first responsive Danish UI, light/dark/system themes, WCAG 2.2 AA target.

```text
RecipeBook.Web/
  Components/          # App, Routes, Layout, Shared
  Features/            # Pages, feature-specific components and form models
  Authentication/
  Endpoints/
  Services/
  Resources/           # .resx files
  wwwroot/             # css, js modules, icons, manifest, service worker
  Program.cs
  DependencyInjection.cs
```

Use feature folders for pages, components and models; `.razor.cs` for complex logic and inline `@code` for simple logic. Shared components only when reusable. Mutable form models + EditForm/EditContext map explicitly to immutable commands; no domain entities in forms or component state. Use MudBlazor-compatible validation with EditContext as authority. Application handlers invoked via operation-specific scope; no direct persistence calls.

Use local component state and small feature-specific state services. Blazor Router and URL query parameters for non-sensitive filters/pagination where appropriate. Avoid private notes, sensitive search content or credentials in URLs. Store non-sensitive preferences (theme, card/list view) in local storage. Cooking mode stores only minimal temporary progress in session storage, scoped to current user/recipe and cleared on logout or identity change; no recipe text or private data. Database is authoritative for persisted recipes and drafts. No global Flux/Redux framework.

Use `IStringLocalizer` and `.resx` resources, Danish initial culture; English technical names and error codes. Use MudBlazor theme, CSS variables and CSS isolation. Centralize design tokens; avoid hardcoded component colors and unnecessary JavaScript. Isolated ES modules through IJSRuntime for browser functionality, disposed appropriately. Screen Wake Lock when supported; reacquire on visibility change where appropriate. Cooking mode reuses domain scaling logic, supports step/all-steps display and ingredient/step checklists. Automatically request Wake Lock with opt-out and offer adjustable instruction size. On completion, offer optional history registration via existing application handler and optional rating shortcut; neither saves automatically. Follow DESIGN.md for responsive layouts, editing and feedback.

PWA manifest, icons and service worker with versioned caching of explicitly allowed public static assets only. Never cache authenticated HTML, private API responses, photos, exports, login redirects or tokens. Online data access required. Provide reconnect UI with clear status; reconnect is best effort, not guaranteed state recovery. Warn on navigation with unsaved edits; no automatic draft persistence unless separately agreed.

Debounce search/autocomplete, cancel obsolete requests and prevent stale results replacing newer results. Prevent double submissions. Provide loading/empty/error states, localized Result failures and ErrorBoundary for unexpected failures. Lazy-load images and paginate on server. Keyboard navigation, accessible labels, focus management and non-color status cues. Test mobile/desktop and light/dark. Dedicated authorized HTTP upload/download endpoints, not large file payloads over SignalR.

## 7. Authentication and authorization

ASP.NET Core Identity with EF Core persistence and Google/Microsoft authentication providers. No local passwords, password reset, public registration or public profile discovery. No separate Entra External ID tenant. Two approved internal profiles only, same shared-resource permissions. Identity entities in Infrastructure, separate domain User linked by stable internal ID. Do not require or persist email/profile photo unless a later concrete need is approved; retain only necessary provider keys and self-chosen display name.

```mermaid
flowchart TD
  A[Google or Microsoft login] --> B[Validate provider callback and correlation]
  B --> C{Linked active approved user?}
  C -->|Yes| D[Issue application cookie]
  C -->|No| E{Valid unused pre-provisioned invitation?}
  E -->|Yes| F[Atomically link identity and consume invitation]
  F --> D
  E -->|No| G[Deny access]
```

Administrative CLI (simple argument handling, no external CLI package) provisions approved profiles and short-lived cryptographically random one-time invitations, and deactivates users/revokes sessions. No general admin UI. Store invitation token hash only; expiration and atomic single-use consumption enforced in database. Never log invitation URL/token. Secure delivery is an operator responsibility. Restrict active/pending approved profiles to two. CLI execution and production access require owner approval; exact execution mechanism and recovery process are verification gates.

Link or unlink Google/Microsoft from authenticated settings after fresh authentication; validate external callback and bind it to the initiating internal user/action. Never auto-link by email equality. Prevent removal of last functioning login and linking a provider identity already assigned elsewhere. No provider access/refresh token storage without concrete need. MFA delegated to providers, not claimed enforced by RecipeBook.

Persistent Secure, HttpOnly cookie with appropriate SameSite settings and absolute maximum 30-day session, no indefinite sliding renewal. Use framework antiforgery protection for applicable state-changing endpoints, OAuth correlation/state protections and safe local return URLs. Rate-limit relevant authentication/upload endpoints. HTTPS only in production.

Deny by default: authenticated and approved-active-user policy at Web boundaries, server-side authorization in use cases, ownership checks for private resources. `ICurrentUser` is an Application abstraction carrying trusted internal user ID/authentication state, never client-supplied identity. Validate active approval for protected operations; periodically revalidate circuits and invalidate sessions after revocation. Cookie expiration/revocation must not be bypassed by an existing circuit. Deactivated users denied even if an old cookie remains. No role hierarchy needed.

| Resource/action | Access |
|---|---|
| Shared recipes, tags, ingredients, pantry, history | Both approved users. |
| Ratings | Both read; only owner writes/removes their rating. |
| Shared notes | Both read/write. |
| Private notes | Only owner reads/writes; enforce in query and export paths. |
| Images/exports | Approved users with resource access; no public links. |
| Provisioning and deactivation | Administrative CLI outside ordinary UI. |

Development-only authentication with two fictional users, no real external accounts needed for ordinary CI. Production refuses startup if test authentication enabled; additionally exclude or strongly isolate test-only endpoints from production. Test authorization, invitations, linking, deactivation and direct endpoint access. Real OAuth setup and provider behavior require separate smoke tests.

Secrets: local User Secrets; production App Service configuration, Key Vault for Data Protection and additional secrets only if needed. Keep secrets, credentials, provider tokens, private household information, real application user identities and other private personal information out of source, Git history, logs, screenshots, the issue tracker and CI artifacts. Persist Data Protection key ring in private Blob Storage and protect keys using Key Vault; stable application discriminator, least privilege and retention of keys needed to decrypt existing cookies. Verify restart/redeployment and key rotation behavior. Use built-in cryptography/security mechanisms.

## 8. Azure infrastructure and operational design

```mermaid
flowchart TD
  Browser[Browser or installed PWA] -->|HTTPS and SignalR| App[Linux App Service F1]
  App -->|Managed Identity| SQL[Azure SQL serverless]
  App -->|Managed Identity| Blob[Private Blob Storage]
  App -->|Managed Identity| KV[Key Vault Standard]
  GH[GitHub Actions] -->|OIDC deployment identity| App
  GH -->|Approved migrations| SQL
  GH -->|Approved Bicep provisioning| Azure[Azure resource group]
  Monitor[Azure metrics and Cost Management] -.-> App
  Monitor -.-> SQL
  Monitor -.-> Blob
```

### 8.1 Resources

Use the existing Free Trial subscription and West Europe bootstrap resource group. Co-locate application resources in Sweden Central. Local development and production only. No staging slots or guaranteed uptime SLA. Use the free default azurewebsites.net domain and HTTPS. App Service F1 on Linux hosts a framework-dependent .NET 10 publish if the runtime is supported. Verify the actual runtime before provisioning. No production container registry required. Cold starts are accepted.

| Resource | Configuration | Illustrative name |
|---|---|---|
| Resource group | Production | rg-recipebook-prod |
| App Service plan | Linux F1 | asp-recipebook-prod |
| Web app | System-assigned Managed Identity | app-recipebook-prod |
| SQL logical server | Public endpoint, restricted access | sql-recipebook-prod |
| SQL database | Serverless free offer, pause at monthly free-limit exhaustion | sqldb-recipebook-prod |
| Storage account | StorageV2, Standard Hot LRS | strecipebookprod |
| Key Vault | Standard, key protection | kv-recipebook-prod |
| Cost Management budget | Subscription scope, DKK 10/month with actual-cost alerts | budget-recipebook-monthly |

Resource names are illustrative unless specified by the approved bootstrap. Check global uniqueness, naming limits and regional SKU availability. Apply documented naming conventions and tags for application, environment and cost management. Use CanNotDelete locks on critical data resources. Infrastructure as Code uses independent Bicep templates for the subscription bootstrap (resource group and budget) and the resource-group application infrastructure. Use validation and what-if before applying either template in a separately approved operation. Register providers with Azure CLI. Supply identities, the budget notification address and secrets through private inputs. Paid SKU upgrades and new paid services require explicit approval.

### 8.2 Network and identities

Public service endpoints with TLS, authentication and appropriate firewall restrictions, not anonymous access. Disable public blob access and production storage shared key access; private containers refer to access controls, not private network endpoints. Use system-assigned Managed Identity for runtime SQL, Blob and Key Vault access; grant only required SQL DML and data-plane roles. No runtime DDL. Separate GitHub OIDC federated deployment identity with minimal deployment and migration permissions; separate provisioning privilege where necessary. Federation restricted to protected environment and trusted repository. Avoid long-lived deployment credentials and broadly opening SQL to all Azure services. Verify feasible App Service outbound firewall rules, including changing outbound addresses on F1; temporary narrowly scoped runner firewall access must be removed even on failure. No paid private endpoints or VNet integration by default.

### 8.3 SQL, cost and availability

Use the Azure SQL serverless free offer with a maximum of 1 vCore. The owner selected **pause until next month** when the free allowance is exhausted. Set `useFreeLimit: true` and `freeLimitExhaustionBehavior: 'AutoPause'`. Database-backed features become unavailable until the monthly allowance resets. The free tier separately pauses the database after a fixed 15 minutes of inactivity. Let Azure manage that setting. Free-offer planning assumes 100,000 vCore-seconds per month, 32 GB of database storage, 32 GB of backup storage and seven-day point-in-time recovery. Verify the actual offer, subscription eligibility, regional prices and recovery terms before deployment. At a hypothetical billed 0.5 vCore, the allowance covers about 55.6 unpaused hours. Actual CPU and memory billing and idle time before auto-pause affect consumption. [Azure SQL free-tier limits](https://learn.microsoft.com/en-us/azure/azure-sql/database/free-tier#considerations-and-limitations)

Target DKK 0 recurring, acceptable planned DKK 10/month. Configure budget alerts at 50%, 80%, 100% (DKK 5/8/10 or equivalent billing currency); monitor actual SQL consumption and all resource charges. Budgets are alerts, not hard spending limits. Storage, vault operations and applicable transfer can incur charges. The owner decides remediation if projected costs exceed the target. Avoid periodic database polling, always-on services and health checks that wake SQL. Dispose connections promptly, investigate pooling and blockers to auto-pause, measure realistic usage. Do not promise cost-free operation.

### 8.4 Storage, image processing and consistency

One Storage Account, separate private containers `recipe-images`, `recipe-thumbnails`, `data-protection`. Standard Hot LRS, TLS 1.2 or newer, blob/container soft delete seven days, no versioning initially. No public CDN/caching of private data. Use opaque generated blob keys, no filenames or personal data in paths. Store optimized images and thumbnails, not originals. Export files generated on demand, not permanently persisted.

Owner-selected image library candidate: Magick.NET Q8 x64, subject to successful HEIC and Linux tests and license review. Validate actual format, file length, dimensions and decode resource limits; reject unsupported or malformed content and decompression bombs. Bound memory, disk, CPU and concurrent processing, including native codec limits. Correct orientation before stripping EXIF/GPS and other identifying metadata. Generate WebP full-size and thumbnail with preserved aspect ratio. Proposed tunable defaults: max upload 20 MB, 1920 px long edge, thumbnail 400 px long edge, WebP quality 80; verify performance before finalizing. Ten images maximum per recipe; one primary where images exist. Reorder, delete and select primary through authorized use cases. Do not let an uploaded filename select storage paths. HTTP endpoints enforce resource authorization, request size, content type and antiforgery where applicable; private responses not cached publicly.

SQL and Blob Storage do not share an ordinary transaction. Use explicit compensation, idempotent operations and orphan cleanup; no persistent outbox/worker infrastructure by default. Proposed strategy: upload under unique keys, commit metadata transaction only after successful storage writes, attempt cleanup on failure; deletion commits inaccessible metadata before best-effort blob removal. Handle ambiguous commit outcomes conservatively: reconcile before removing potentially referenced blobs. Use a grace period and recheck references for orphan cleanup, avoid race with active uploads; cleanup retries must be safe. Preserve blobs while recipe is restorable. No claim that a compensation succeeds if the process crashes; maintenance must reconcile eventual leftovers.

### 8.5 Maintenance and backup

Opportunistic maintenance while application is active: purge expired trash, orphaned blobs, expired invitations and temporary uploads. Throttle and coordinate maintenance, use bounded batches, idempotency and cancellation, avoid frequent independent polling or keeping SQL awake. No Hangfire, Quartz, separate Azure Function or always-on worker initially. Ensure expired trash is logically inaccessible and cannot be restored after 30 days even if physical cleanup is delayed until next active maintenance. This is an owner-selected trade-off against exact wall-clock physical deletion; update requirement clarification before release if needed. Provider backups/soft delete may retain purged data longer. Document behavior to users.

Rely on Azure SQL automated backups, Blob LRS and soft delete, and manual exports. Redundancy is not a separate backup. Recovery may require restoring SQL to a new paid database, reconciling blobs and references, and verifying authorization; test documented recovery procedure with explicit cost approval. No custom automatic backup, separate paid backup service or full application restore/import in current scope.

### 8.6 Data Protection

Persist key ring in private Blob container and protect keys using Key Vault Standard. Use `PersistKeysToAzureBlobStorage` and `ProtectKeysWithAzureKeyVault` with Managed Identity; use stable application name, appropriate access and key rotation/retention. Avoid deletion of old key versions still required. Test session persistence over restarts and deployments. Key Vault transactions/storage may incur charges; confirm cost. OAuth client secrets remain in App Service configuration unless a need to move them arises.

## 9. Exports and external adapters

Application defines narrow ports for image processing, blob storage and PDF generation; Infrastructure implements them. QuestPDF Community License is selected conditionally on verified eligibility and Linux/F1 viability. Print-friendly view remains independent of PDF generation. JSON uses System.Text.Json, ZIP uses System.IO.Compression. Generate export from explicitly authorized DTO projections, not raw database entities. Proposed ZIP structure: versioned JSON manifest plus image files keyed by safe relative paths. Stream or otherwise bound memory for large exports; do not expose credentials, Identity records or the other user's private notes. Proposed privacy default: omit all private notes from sharing and recipe exports unless an explicit owner-only export option is agreed. Draft/trash scope and inclusion of history/ratings remain to be decided; not a full application backup. Plain-text recipe sharing without a public access link. No automated import.

## 10. Libraries and dependency management

Standard .NET functionality first. Stable supported releases, centrally pinned; no previews in production without concrete justification. Introduce dependencies only when required. Domain/Application remain free of unnecessary packages. No paid packages or new external API services without explicit approval. Prefer MIT, Apache 2.0 and BSD; conditional free licenses require explicit review. Check transitive and native dependencies, Linux support and license obligations; record third-party notices. Avoid System.Drawing.Common for cross-platform image processing.

| Package / technology | Purpose |
|---|---|
| Microsoft.EntityFrameworkCore.SqlServer | Persistence |
| Microsoft.EntityFrameworkCore.Design | Migrations tooling (development only as appropriate) |
| Microsoft.AspNetCore.Identity.EntityFrameworkCore | Identity persistence |
| Microsoft.AspNetCore.Authentication.Google | External Google login |
| Microsoft.AspNetCore.Authentication.MicrosoftAccount | External Microsoft login |
| Azure.Identity | Managed Identity and approved local credentials |
| Azure.Storage.Blobs | Blob access |
| Azure.Extensions.AspNetCore.DataProtection.Blobs | Persist key ring |
| Azure.Extensions.AspNetCore.DataProtection.Keys | Key encryption |
| MudBlazor | UI components |
| Magick.NET-Q8-x64 | Image processing, conditional |
| QuestPDF | PDF generation, conditional Community License |
| xUnit v3 | Automated tests and built-in assertions |
| Moq | Mock external interfaces in tests |
| AutoFixture | Synthetic test data |
| bUnit | Complex/reusable Blazor components |
| Testcontainers SQL Server and Azurite modules | Integration infrastructure |
| Microsoft.AspNetCore.Mvc.Testing | WebApplicationFactory / TestServer |
| Microsoft.Playwright | Browser E2E tests |

Package names are intended choices, not a verified lockfile. Resolve stable compatible versions during implementation, including test runner, coverage collector and native packages. Verify xUnit v3 interoperability with AutoFixture (do not assume existing xUnit v2 AutoData adapter works; use Fixture directly if needed), bUnit and chosen runner. Verify Magick.NET HEIC decoding/encoding capabilities and all codec licensing; QuestPDF Community eligibility and fonts; MudBlazor compatibility. No Respawn, architecture-test library, MediatR, FluentValidation, AutoMapper, Newtonsoft.Json, Serilog, Hangfire or generic repository framework as baseline. Built-in ILogger, DI, configuration/Options, DataAnnotations, rate limiting, cryptography, TimeProvider and JSON/ZIP suffice. CLI uses simple argument handling.

Central Package Management in Directory.Packages.props; SDK pinned by global.json with documented roll-forward policy; Directory.Build.props and .editorconfig for common settings. Commit packages.lock.json; CI restores in locked mode. Pin tool versions (e.g. local dotnet-ef tool manifest) where reproducibility requires. Renovate weekly grouped updates, prioritized security fixes, manual review, no automerge. Automatically audit NuGet direct and transitive vulnerabilities in CI; no blanket suppression of security warnings. Review and document exceptions individually.

## 11. Testing and code quality

### 11.1 Test projects and execution

| Project | Coverage focus |
|---|---|
| RecipeBook.Domain.Tests | Domain invariants, value objects and pure business algorithms |
| RecipeBook.Application.Tests | Application handlers, use cases and validation |
| RecipeBook.Infrastructure.Tests | Isolated infrastructure logic without real services |
| RecipeBook.Infrastructure.IntegrationTests | Actual SQL, migrations, constraints, repositories and Blob adapter |
| RecipeBook.Web.Tests | Isolated Web logic and bUnit component tests |
| RecipeBook.Web.IntegrationTests | HTTP endpoints, authentication and authorization against the test host |
| RecipeBook.Web.EndToEndTests | Central Playwright browser workflows with a running application |

All production and test projects live directly under `src/`. A test project and its `.csproj` use the production project name followed by `.Tests`, `.IntegrationTests`, or `.EndToEndTests`. Mirror the relative implementation folder structure and corresponding namespaces (with the test project root namespace) for class-focused tests. For example, `src/RecipeBook.Application/Features/Recipes/CreateRecipe/CreateRecipeHandler.cs` maps to `src/RecipeBook.Application.Tests/Features/Recipes/CreateRecipe/CreateRecipeHandlerTests.cs`. Name integration test classes `<ClassName>IntegrationTests`; ordinary test classes `<ClassName>Tests`. Cross-cutting fixtures and helpers may have dedicated folders; browser scenarios may be organized by feature. Keep isolated unit/component tests independent of real SQL, storage and the running application; integration and browser projects remain separate. Test projects may reference necessary production projects, but production projects must never reference test projects.

All unit, integration and component tests on PR; central E2E flows in normal CI using Chromium. Before release, Chromium and WebKit. WebKit is not a complete substitute for physical iPhone/PWA checks. WebApplicationFactory/TestServer for HTTP integration; Playwright uses actual reachable host (not in-memory TestServer alone). Development-only authentication with fictional users for automated tests; real external provider smoke tests separately. No dependency on real Azure services in ordinary CI.

SQL Server Developer via Testcontainers, Azurite via Testcontainers. Share containers per test collection with isolated data. Implement explicit deterministic database reset fixture (no Respawn): remove data in dependency-safe order, restore reference baseline, protect migration history, prevent concurrent resets of same database. Separate databases/containers or collections for parallel isolation where needed. Clean storage data similarly. Verify fresh schema and representative migration upgrades. Azurite does not validate real Azure Managed Identity/RBAC/firewall behavior.

### 11.2 Test conventions

- Use xUnit v3 built-in assertions and name test methods `MethodName_Scenario_ExpectedBehavior`.
- Every test method must include explicit `// Arrange`, `// Act`, and `// Assert` comments, in that order. Verify this during review.
- Pragmatic TDD for business logic and bug fixes; add regression tests whenever automatically reproducible.
- Test observable behavior, not implementation details; no tests just for trivial getters/setters/DTOs.
- Moq for external abstractions; real domain entities and value objects. No mocking DbSet or IQueryable; real SQL queries through integration tests.
- AutoFixture for synthetic commands/DTOs and primitives, with explicit domain factories/customizations for valid entities; never bypass invariants. Use explicit invalid inputs and boundary values. Theory/InlineData for relevant cases.
- Deterministic TimeProvider and controlled data; no Thread.Sleep or arbitrary delays, no test execution ordering dependencies. Use condition-based async waits.
- No real personal data, secrets or production records in tests, fixtures, logs or screenshots.
- Test negative authorization, concurrency and transactions against actual SQL, and accessibility in central flows.
- Coverage guidance: Domain 90%, Application 80% (line coverage); no hard CI thresholds or meaningless tests to raise metrics. No separate architecture tests.

### 11.3 Priority scenarios

| Area | Verification |
|---|---|
| Domain | Rating increments, scaling, nonnumeric quantities, duration boundaries, publication rules, lifecycle |
| Discovery | Canonical synonyms, staples and opt-out, optional/duplicate ingredients, must-use/exclusion, ingredient-free filters, oldest-cooked sorting, 90-day shortcut, random selection across pages and no immediate repeat |
| Persistence | Constraints, transactional ingredient merge, rollback, rowversion including child edits, soft delete and expiry |
| Security | Unknown/deactivated identities, invitation races, linking, own/other private notes and ratings, direct endpoint authorization |
| Storage | Supported/invalid formats, max images, metadata removal, compensation and orphan cleanup |
| E2E | Create draft and publish, edit, search/discover, two-user rating, privacy, cooking mode, history/stats, trash/restore, PDF/ZIP downloads |
| UX | Keyboard navigation, contrast, accessible errors, mobile/desktop, themes, reconnect and PWA installation |

### 11.4 Code conventions

Nullable reference types, implicit usings, file-scoped namespaces, async/await for I/O, CancellationToken for relevant async operations, TreatWarningsAsErrors, central packages, primary constructor injection without redundant explicit fields (ordinary constructors where required by invariants or frameworks), sealed classes where inheritance is not intended, immutable record DTOs/commands, TimeProvider instead of direct DateTime.UtcNow in business logic. Avoid unnecessary interfaces, factories and abstractions. Use built-in .NET analyzers and .editorconfig; enforce `dotnet format` verification in CI. No StyleCop/SonarCloud baseline. AGENTS.md defines the approved detailed coding style, including two-space indentation, LF, 140-character guideline, alphabetical usings, and the short-return brace exception.

### 11.5 Definition of Done

- Applicable requirements and acceptance criteria satisfied; architecture and AGENTS.md respected.
- Solution builds without warnings/errors; relevant new and existing tests pass, including critical rules and edge cases.
- Server-side authorization enforced. Repository content and artifacts meet SEC-001 and SEC-005.
- Database changes have migrations; destructive changes identified and reviewed.
- Relevant UI works on mobile/desktop, light/dark, keyboard and accessibility considerations addressed.
- Documentation updated when behavior/architecture changes; no unrelated refactoring or unjustified dependencies.

## 12. Git, CI/CD and release management

### 12.1 Git and Codex permissions

GitHub Flow: main plus short-lived feature branches, type-prefix and kebab-case (`feature/recipe-management`, `fix/rating-validation`, `refactor/...`, `docs/...`, `infra/...`, `chore/...`). Conventional Commits in English (`feat(recipes): add recipe creation`). Squash merge and delete branch. Protect main: PR and successful required checks, no mandatory additional reviewer for solo project; no direct commits or force push. Owner controls merging.

Preserve intentional public contributor attribution and legitimate GitHub service identities in Git. Use the owner's configured GitHub noreply identity for all owner-authored commits. [SEC-001](REQUIREMENTS.md#9-security-and-privacy)

Codex may create local branches, modify code, run tests and commit locally within assigned scope. **Push and PR creation require owner approval. Codex never merges PRs on its own or deploys/provisions production without explicit approval.** Do not bypass these restrictions through alternative tools, workflows or credentials. PR template: purpose, changes, tests, applicable requirement IDs and risks. Do not include production data or secrets.

### 12.2 Workflows

GitHub-hosted Linux runners. Separate workflows for CI, release, production deployment, infrastructure and security (`ci.yml`, `release.yml`, `deploy-production.yml`, `provision-infrastructure.yml`, `codeql.yml` are suggested names).

```mermaid
flowchart TD
  PR[Pull request] --> CI[Locked restore, build, format, audit and tests]
  CI --> Review[Owner review and squash merge]
  Review --> Rel[Manual versioned release]
  Rel --> Verify[Build and verify release artifact plus migration bundle]
  Verify --> Approval[Manual dispatch and production environment approval]
  Approval --> Migrate[Approved database migration]
  Migrate --> Deploy[Deploy same verified artifact]
  Deploy --> Live[Liveness verification and deployment record]
```

CI: locked NuGet restore, Release build with warnings as errors, format verification, vulnerability auditing, unit/integration/component tests and central Chromium E2E. Release: Semantic Versioning, manually created GitHub Releases; build and verify publish artifact and migration bundle for same commit, Chromium/WebKit before deployment, preserve version/commit/hash provenance. Build once, deploy the same verified release artifact; no rebuild during deployment. Ordinary CI artifacts retained 14 days; release artifacts retained separately for manual rollback. Release storage limits and integrity mechanism to be finalized.

Production: manually triggered workflow_dispatch targeting verified release and protected production environment. Explicit approval before migration and deployment; configure reviewer/self-approval settings compatible with solo ownership, verify actual GitHub availability and never silently bypass approval. Only one production deployment at a time; serialize infrastructure mutations with deployment where relevant, do not cancel active migration midway. No deployments from pull requests. OIDC federated credentials with least privilege; trusted environment only. Migration failure stops application deployment. Verify liveness and record deployment result. Separate manually approved infrastructure workflow runs Bicep validation and what-if before applying; review paid resources and destructive changes. Short deployment interruption acceptable; no zero-downtime guarantee.

### 12.3 Database migrations and recovery

Migration bundle built from Infrastructure migrations and Web startup project, appropriate Linux runtime; approved production migration step runs with separate migration identity and narrowly scoped temporary firewall access if required. Remove temporary firewall access in success/failure paths. Runtime has no schema-change permissions; no Database.Migrate at startup. Generate SQL scripts for review of relevant schema/data changes; explicitly review destructive migrations and verify backup/recovery. Test upgrade paths and prefer backward-compatible expand/contract changes when feasible.

Rollback manually redeploys a previous verified artifact only if compatible with current schema. Database rollback is a separate manual decision: corrective migration or restore after assessing data loss and cost. No automatic database rollback. Document release, migration, rollback and backup/recovery procedures. Initial provisioning must establish database principals and reference data through authorized operator/deployment process.

### 12.4 Supply-chain security

Pin third-party GitHub Actions to full commit SHAs; minimal GITHUB_TOKEN permissions per job, OIDC permission only in trusted jobs. Untrusted PRs/forks get no production secrets or identities; do not execute untrusted code with elevated credentials. CodeQL, NuGet auditing, secret scanning and push protection where available. Renovate weekly grouped PRs, prioritize security, no automerge. No personal data/secrets in public logs/artifacts; sanitize diagnostic output and screenshots. Review dependency and workflow changes like application code.

## 13. Observability and performance

Built-in ILogger<T> and Microsoft logging providers; structured message templates, correlation IDs where relevant, Information default production level with adjustable noisy categories and limited retention. No sensitive data logging, tokens, invitation links, personal content or connection credentials. Log identifiers only when necessary and protect access. Handle expected Result failures without unnecessary exception noise; unexpected errors logged with sanitized context and localized generic UI error.

Only simple `/health/live` endpoint; no readiness endpoint. Liveness does not access SQL, storage or other paid dependencies and reveals no sensitive diagnostics. Post-deployment dependency smoke tests may be performed explicitly where needed, never periodic SQL polling. Built-in Azure metrics and limited App Service logging; no Application Insights/Log Analytics baseline. Monitor CPU, memory, HTTP errors, SQL compute, storage and costs. No always-on monitoring jobs or paid monitoring without review.

Design capacity: at least 1,000 recipes, 3,000 unique ingredients, two users and up to ten images per recipe. Target ordinary warm search response under two seconds; cold starts excluded, distinguish app warm vs database resumed. Proposed measurement: representative synthetic dataset, realistic filters, both-user workload and end-to-end response timings, document environment and percentile before acceptance. Use projections, indexes, pagination, bounded image processing and streaming exports. No performance guarantee until measured on actual F1 and SQL offer.

## 14. Verification gates and remaining design decisions

The architecture is approved as a planning baseline, not a tested deployment. Resolve these before implementing the affected feature or incurring costs. Record material changes in this document and relevant requirements; do not silently substitute technologies or change scope.

| Gate | Required verification / decision |
|---|---|
| Hosting feasibility | .NET 10 Linux F1 runtime, SignalR/WebSockets, memory/CPU quotas, restart and reconnect behavior, native processing and export load. |
| Cost and region | SKU/free-offer eligibility, actual regional pricing, Key Vault and storage operations, serverless idle auto-pause and monthly allowance exhaustion, budget configuration. |
| Authentication | Real Google/Microsoft account configuration, redirect URLs, provider identity keys, secure CLI bootstrap and recovery, account linking, session expiry/revocation. |
| Infrastructure access | OIDC and production approval, SQL principals/firewall rules, Managed Identity permissions, Bicep what-if and key protection. |
| Images | HEIC decoding on chosen Linux runtime, native licenses, resource limits, metadata removal and optimized image settings. |
| PDF | QuestPDF eligibility and notices, fonts (including Danish characters) and runtime/memory performance. |
| Packages | Stable .NET 10-compatible versions, xUnit v3 and AutoFixture compatibility, test runner/coverage and lockfile. |
| Domain refinements | Unit catalog, rounding, quantity text representation, category cardinality and seed values, normalized name collisions, merge behavior, match edge cases, recent-history boundaries and duration snapshot/alert semantics. |
| Exports | Exact schema and inclusion of drafts/trash/notes/history/ratings; privacy-safe defaults; no full restore promise. |
| Cleanup | Opportunistic maintenance interval, batch/concurrency strategy, expiry semantics and reconciliation; document delayed physical deletion. |
| Recovery | SQL restore limitations/costs, Blob recovery and reconciliation; actual recovery runbook. |
| UI | DESIGN.md for navigation, design tokens, component behavior, accessibility and PWA device verification. |
| Performance | Warm search measurement protocol and F1 proof of concept at expected workload. |
| GitHub | Actual branch rules, environment approval for solo owner, release artifact integrity/retention, action permissions and security features. |

Prioritize a small vertical proof of concept (deploy, login, SQL, Blob, HEIC/PDF and restart) early in ROADMAP.md, before substantial feature implementation. All paid provisioning and production changes require owner approval. If F1 cannot meet technical needs, present alternatives and costs rather than silently upgrading.

## 15. Requirement alignment and scope boundaries

| Requirement area | Architecture coverage |
|---|---|
| AUTH, SEC | Sections 3, 5, 6, 7, 8, 12 |
| REC, ING, CAT | Sections 4, 5 |
| MATCH, RATE, HIST, STAT | Sections 4, 5, 11 |
| IMG, EXP | Sections 6, 8, 9 |
| UX, COOK | Section 6 and DESIGN.md |
| NFR | Sections 8, 10–14 |

This architecture resolves previous requirements placeholders for project boundaries, UI/authentication choices, publish minimum, independent total duration, nonnumeric quantity support, user-addable category values, ingredient merge, cloud resources, SQL monthly free-limit pause, and maintenance approach. The companion requirements and design are synchronized with approved design refinements, including random selection, history discovery, Cooking Mode and total-time override. The 30-day logical expiry differs from delayed physical purge and provider retention. Remaining business-rule proposals above are not owner-approved requirements. No favorites, public sharing links, open registration, multi-household support, persistent inventory, substitutions, automated recipe import, offline private data, nutrition/difficulty, timers, full revision history or full backup/import implementation in current scope.

## 16. Reference documentation for implementation

These are starting points for verifying current behavior and licensing at implementation time, not evidence that the planned configuration has been tested.

- EF Core: https://learn.microsoft.com/en-us/ef/core/
- Blazor: https://learn.microsoft.com/en-us/aspnet/core/blazor/
- ASP.NET Core security: https://learn.microsoft.com/en-us/aspnet/core/security/
- Azure SQL free offer: https://learn.microsoft.com/en-us/azure/azure-sql/database/free-offer
- Azure SQL free offer FAQ: https://learn.microsoft.com/en-us/azure/azure-sql/database/free-offer-faq
- Azure Storage data protection: https://learn.microsoft.com/en-us/azure/storage/blobs/data-protection-overview
- GitHub Actions: https://docs.github.com/en/actions
- MudBlazor: https://mudblazor.com/
- Magick.NET: https://github.com/dlemstra/Magick.NET
- QuestPDF: https://www.questpdf.com/license/
- Renovate: https://docs.renovatebot.com/
