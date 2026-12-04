# RecipeBook — Agent instructions

## Scope and sources of truth

These instructions apply throughout the repository. Use English for conversations with Codex, plans, reports, code, comments, documentation, database names and commits. Localize user-facing UI text into Danish; do not hardcode it in components. RecipeBook is the technical name; the product name is configurable.

Read the relevant sections of `docs/REQUIREMENTS.md` (product behavior), `docs/ARCHITECTURE.md` (technical decisions), `docs/DESIGN.md` (UI/UX), and `docs/ROADMAP.md` (task scope and sequencing), when available. Use `README.md` for setup commands. Do not copy entire specifications here. If documents conflict, report the conflict and request a decision before implementing the affected behavior. Do not treat proposals or verification gates as approved facts. These instructions refine coding style; approved product, security and architecture constraints remain binding.

## Authority and workflow

- Inspect Git status and relevant existing code before editing. Preserve all user changes; do not stage or commit unrelated files. Stop and ask if overlapping changes cannot be safely preserved.
- Work autonomously within the approved task. Make small, reversible technical decisions; disclose consequential assumptions. Ask before changing business rules, scope, architecture, approved dependencies, or security policy.
- Provide a short plan for substantial work; no mandatory plan for trivial changes. Implement, verify, review the diff, update relevant documentation, commit and report. Do not continue to the next roadmap task automatically.
- Use approved dependencies only when required. New unapproved libraries, paid services or SKU upgrades require explicit approval. Conditional approvals (e.g. Magick.NET HEIC and QuestPDF licensing) require their verification gates first.
- Limit refactoring to what directly supports the task. Investigate and report unrelated defects; fix only those necessary for the task. Do not silently disable tests, analyzers or security checks.
- Update documentation for approved changes; never independently change requirements or architectural decisions. Mark roadmap tasks complete only after verification; do not change future scope. If verification is blocked, report partial completion instead.
- Do not modify files outside the repository without approval (ordinary authorized tooling caches and build dependencies are not permission to edit unrelated user files). Do not access production data or modify/provision production resources without explicit approval.

## Git and delivery

Use the owner's configured GitHub noreply identity for all owner-authored commits. Preserve intentional public contributor attribution and legitimate GitHub service identities under [SEC-001](docs/REQUIREMENTS.md#9-security-and-privacy).

Use GitHub Flow: short-lived branches with type prefixes and kebab-case (`feature/recipe-management`, `fix/rating-validation`, `docs/update-architecture`). Never commit directly to `main`. Local branch creation, implementation, tests and logically scoped local Conventional Commits are authorized within the task. Check staged changes before committing. Push and PR creation require explicit user approval; approval for one action is not blanket approval for another. Never independently merge a PR or deploy to production. No destructive Git commands or discarding uncommitted changes without explicit approval; no force push to main or rewriting shared history. Preserve branch protection and required checks. PR descriptions include purpose, changes, tests, relevant requirements and risks. Human squash merge and branch deletion are the standard.

Follow the documented CI/release/deployment design: Linux runners, locked restore, build/test/format/security checks, manually created SemVer releases, same verified artifact deployed through manual dispatch and protected environment. Separate approved infrastructure and migration operations; no startup migrations or automated database rollback. No production credentials for untrusted PRs. Pin external actions to full commit SHAs; use OIDC and least privilege. Serialize production deployments. Do not trigger deployment as part of ordinary coding work.

### Git command execution

Execute each Git command as a separate shell tool call.
Do not combine Git commands using semicolons, logical operators, PowerShell conditionals, or other shell control structures.
Check the exit code of each command before executing the next command.
This ensures compatibility with the local Codex execution policy.

When staging files, prefer explicit repository-relative file paths without the standalone `--` separator.

Example:
`git add global.json Directory.Packages.props README.md`
Use `--` when necessary to avoid ambiguity between options and file paths.
Do not stage unrelated changes or use `git add .` as a workaround for approval prompts.
All existing sandbox and approval rules remain in effect.


## C# and repository style

Use .NET 10 stable language features, nullable reference types, implicit usings, file-scoped namespaces, explicit access modifiers where applicable, sealed classes unless inheritance is intended. Prefer readable code rather than minimal character count. Avoid unnecessary abstractions, abbreviations, magic numbers for significant rules and duplicated business logic.

| Symbol | Convention |
| --- | --- |
| Types, methods, properties, enum members, constants | PascalCase |
| Interfaces | IPascalCase |
| Private instance and static fields (non-constant) | _camelCase |
| Parameters and locals | camelCase |
| Generic type parameters | T-prefix |
| Asynchronous methods | Async suffix, except required framework contracts |
| Test methods | MethodName_Scenario_ExpectedBehavior |

Prefer primary constructors for dependency injection without redundant explicit fields. Never reassign injected primary constructor parameters. Use ordinary constructors/factories when needed to preserve domain invariants or framework compatibility. Prefer readonly fields and immutable data where practical; immutable records for commands/DTOs/value objects, with validated creation for domain values.

Use two spaces, no tabs, LF line endings, UTF-8, final newline and no trailing whitespace. Keep lines near or below 140 characters when practical. Sort explicit using directives alphabetically outside namespaces, without placing System first as a special group. Use Allman braces. Never put a control-flow body on the same line as its controlling statement. Prefer guard clauses and early returns; no single-return restriction.

### Brace exception (intentional)

Braces are required for control statements except a simple `if` without `else` whose only body is a single return statement occupying one physical line. The return must be indented on the next line. Braces remain allowed for that guard. Use braces for multiline return expressions, multiple statements, nested control flow, and all other control structures. Do not compress any block into one line.

```csharp
if (recipe is null)
  return Result.Failure(RecipeErrors.NotFound);

if (onlyPublished)
{
  return recipes
    .Where(recipe => recipe.Status == RecipeStatus.Published)
    .Select(recipe => recipe.Id)
    .ToList();
}
```

Prefer `var` where possible; use explicit types where inference is unavailable (e.g. target-typed `new()` or collection expressions). Prefer collection expressions `[]` where suitable and target-typed `new()` where clear. Prefer `is null` / `is not null`, avoid unnecessary `this.`, use simple switch expressions for value mapping, and LINQ method syntax with descriptive lambda parameters. Put each link of a longer chain on its own line. Use block-bodied ordinary methods; simple expression-bodied properties are allowed. Use trailing commas in multiline initializers where supported. Do not use preview features without approval.

Member ordering: constants, static fields, instance fields, constructors, properties, public methods, internal methods, protected methods, private methods, nested types. Prefer one primary type per matching file, with pragmatic exceptions for closely related types. Avoid `#region`. Comments explain why, not what; XML docs only for non-obvious contracts or behavior. TODOs must reference a concrete issue or roadmap task. No commented-out code in commits.

Do not use the null-forgiving operator without justification, empty catch blocks or silent exception swallowing, unjustified analyzer suppressions, async void except necessary event handlers, or `.Result`/`.Wait()` on async operations. Use async/await for I/O; propagate cancellation and put CancellationToken last where relevant. Use TimeProvider for business time and Guid.CreateVersion7 for new IDs as specified.

`.editorconfig` configures editor and formatter rules, `.gitattributes` normalizes Git text files to LF and identifies binary assets, and `Directory.Build.props` enables built-in analyzers and build-time code style checks. The primary-constructor and brace suggestions are visible in `dotnet format style --verify-no-changes --no-restore --severity info --diagnostics IDE0290 IDE0011`.

In review, apply the full brace rule above. `when_multiline` accepts the short-return guard and can also accept a single-line non-return body, which requires braces here. Review whether a constructor needs to preserve invariants or framework compatibility, and check the line length guideline, member ordering, async suffixes and test method naming manually. Do not introduce extra analyzer packages merely to enforce these rules.

## Implementation boundaries

Follow the architecture: pragmatic Clean Architecture, vertical slices, lightweight CQRS with direct handler DI, domain-specific repositories, explicit mapping, Result for expected errors, exceptions for unexpected failures. No general mediator, generic repository or unnecessary API layer. Keep Domain/Application free of infrastructure dependencies. Enforce invariants through domain methods/factories and database constraints. Use a single Unit of Work commit per command; repositories do not independently commit.

EF Core: fluent configurations, default table naming, explicit constraints/delete behavior, no lazy loading or IQueryable leakage, AsNoTracking and projections for reads. Use short operation-specific DI scopes and a shared context for each use case, not a circuit-lifetime context. Handle rowversion conflicts including aggregate child changes; never silently overwrite. Use UTC technical timestamps and DateOnly for cooking dates. Separate migration and runtime permissions.

Blazor: Interactive Server, MudBlazor first, feature-based structure, separate form models and commands; no EF or domain entities in UI state. Keep business logic out of Razor; use localized labels/errors and centralized Nordic Kitchen design tokens, no hardcoded UI strings or colors. Respect responsive layout, both themes, accessibility, reduced motion, keyboard navigation and meaningful loading/empty/error states. Cancel stale searches, prevent duplicate submissions, preserve user input when possible and report success only after confirmed server persistence. Minimal isolated JS; no sensitive data in permanent browser storage or service-worker caches. Follow the design for Cooking Mode and Wake Lock; do not promise offline support.

## Security and privacy

The repository is public; the application and its data are private. Deny by default, enforce server-side authorization on every relevant operation and resource, including direct HTTP endpoints and exports. Exactly two pre-approved household users, no open registration, secure external identity linking, no email-based automatic linking. Private notes are owner-only; ratings may be modified only by their owner. Follow the approved authentication, cookie, antiforgery, invitation and circuit revalidation design. No production development-auth bypass.

Never commit secrets, passwords, credentials, tokens, private household information, real application user data or other private personal information, including in fixtures, screenshots, migrations, logs and artifacts. Use local user secrets and approved Azure configuration/managed identities. Keep blobs private; validate file content and size, constrain decoding resources, correct orientation then strip metadata including GPS. Follow approved image compensation and orphan cleanup. Do not expose private content through public links, caches, logs or exports. Do not log sensitive data. Use structured logging and correlation IDs where appropriate. Liveness must not query SQL; no continuous DB polling.

## Tests and verification

Use xUnit v3 with built-in assertions, Moq, AutoFixture, bUnit, Testcontainers and Playwright as approved. Use the seven project-specific test projects under `src/` listed in `docs/ARCHITECTURE.md` section 11.1. bUnit tests belong in `RecipeBook.Web.Tests`; integration tests belong in the separate Infrastructure and Web IntegrationTests projects; Playwright belongs in `RecipeBook.Web.EndToEndTests`. All production and test projects live directly under `src/`. A test project and its `.csproj` use the production project name followed by `.Tests`, `.IntegrationTests`, or `.EndToEndTests`. Mirror the relative implementation folder structure and corresponding namespaces (with the test project root namespace) for class-focused tests. For example, `src/RecipeBook.Application/Features/Recipes/CreateRecipe/CreateRecipeHandler.cs` maps to `src/RecipeBook.Application.Tests/Features/Recipes/CreateRecipe/CreateRecipeHandlerTests.cs`. Name integration test classes `<ClassName>IntegrationTests`; ordinary test classes `<ClassName>Tests`. Cross-cutting fixtures and helpers may have dedicated folders; browser scenarios may be organized by feature. Keep isolated unit/component tests independent of real SQL, storage and the running application; integration and browser projects remain separate. Test projects may reference necessary production projects, but production projects must never reference test projects. Use Theory/InlineData for relevant boundaries. Pragmatic TDD for business logic and bug fixes; add regression tests when reproducible. Test observable behavior, not trivial DTO/getters or internals. Use real domain objects and validated factories; AutoFixture must not bypass invariants. Mock external abstractions, never DbSet or IQueryable. Test SQL against SQL Server Testcontainers and storage against Azurite. Use explicit isolated cleanup, not Respawn. Share containers per collection; prevent concurrent resets of shared data. HTTP integration tests use WebApplicationFactory/TestServer; use real browser hosting for Playwright. Chromium in ordinary CI, Chromium and WebKit before release. No real cloud services or real user data in ordinary CI. No arbitrary sleeps or order-dependent tests. Use controlled TimeProvider and deterministic inputs. Test negative authorization, concurrency, transactions, critical flows and accessibility. Coverage targets 90% Domain and 80% Application are guidance, not gates. No architecture-test framework.

Every test method must include explicit `// Arrange`, `// Act`, and `// Assert` comments, in that order. Verify this during review.

Run relevant checks against the actual repository, using its pinned SDK and documented commands. Typical checks after the solution exists:

```sh
dotnet restore --locked-mode
dotnet build --configuration Release --no-restore
dotnet format --verify-no-changes --no-restore
```

Run relevant test projects using the repository's configured xUnit v3 runner and CI commands; do not assume one test invocation supports every runner. Review the diff and generated migrations. Use Central Package Management, commit lock files, audit direct/transitive packages and keep Renovate updates manually reviewed. During bootstrap, generate lock files before requiring locked restore.

## Definition of Done

- Approved requirements and acceptance criteria are met; relevant edge cases and regressions tested.
- Solution builds without warnings/errors; relevant new and existing tests and formatting checks pass.
- Authorization is enforced on the server. Repository content and artifacts meet SEC-001 and SEC-005.
- Database changes include reviewed migrations where required.
- Relevant UI works on mobile and desktop, both themes, with accessibility checks.
- Documentation reflects approved changes; no unrelated refactoring or dependencies; architecture and agent rules followed.

If a required check cannot run, explain the blocker and do not claim verified completion. Do not mark the roadmap item complete solely because code was written.

## Final report (English)

Report Summary, Changes, Verification (commands/results, failures and skipped checks), Git (branch, commit IDs, working tree status), Risks/assumptions and Remaining work, and Approval required. Be concise and factual; never invent test results. Stop after the approved task. Ask for explicit approval before remote actions.
