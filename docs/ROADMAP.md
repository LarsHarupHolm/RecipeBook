# RecipeBook — Implementation Roadmap

Status: Approved planning approach; all implementation tasks initially pending.  
Baseline: synchronized requirements, architecture and design, 3 December 2026.  
Technical name: RecipeBook. Provisional Danish product name: Opskriften.

## 1. Purpose and operating rules

This is the primary implementation backlog, not a calendar schedule. Implement one explicitly authorized task at a time. Use vertical slices where practical; create only the foundations needed for the next feature. Tests are part of each slice, not a separate deferred activity. Do not expand scope or change architecture without owner approval. Do not automatically proceed to the next task or milestone. GitHub issues are optional for specific findings or defects; this roadmap is the primary plan.

Read `../AGENTS.md` and the relevant sections of `REQUIREMENTS.md`, `ARCHITECTURE.md` and `DESIGN.md` before work. The roadmap defines sequencing, not new business rules. If sources conflict or a material business rule is open, stop the affected work and ask the owner; independent work may continue only within the authorized task. English code, documentation, commits and Codex communication; Danish localized UI. Preserve user changes, use local Conventional Commits, and obtain approval before push or PR. Never independently merge, deploy, provision or access production data. No real personal data in development, spikes, tests, CI or screenshots.

Each stable task ID is permanent; never reuse an ID or silently redefine it. New tasks receive new IDs after approval. Check a task only when its acceptance criteria, required verification and shared Definition of Done are satisfied; record evidence (commands/results, relevant commit, limitations). Unrun required checks keep the task pending; approved exceptions must be explicit, not disguised as passing tests. Owner approval is required at each milestone gate. The checkboxes record implementation, not approval of deployment. No calendar deadlines or estimates.

## 2. Sequencing and release gates

The ten milestones and original IDs are retained. The dependency list, not numerical order alone, determines readiness. In addition to explicit task dependencies, the preceding milestone gate normally applies; the early prerequisites below are intentional exceptions, approved individually before work. Foundations and POCs are not production features. Synthetic cloud spikes require explicit authorization, limited resource scope and cost review.

- **M3:** execute M3.01 and M3.03–M3.12, then M5.01 (pantry references) and M3.02 (merge) before closing M3. M5.01 is an early prerequisite with its original ID.
- **M4:** after M3, execute M6.01 and M6.03 before M4.03 (history projections for list/detail). M6.02 and the Cooking Mode UI remain in M6.
- **M5:** execute M6.10 after M5.03 and before M5.06. The history filter and sort must actually work before claiming M5 complete. M6.10 retains its original ID.
- **Optional real-data gate after M4:** a local M4 milestone completion alone does not permit real household data. Before early production use, complete M8.04–M8.09 and a scoped version of M9.01, M9.02, M9.04 and M9.09 for the exact early release. These latter production tasks remain unchecked until their full final scope passes. Run the relevant backup/restore, authorization, privacy, deployment, migration, rollback and cost checks with synthetic data first. Require explicit owner approval for the early release and actual account provisioning. If these conditions are not met, use synthetic data only. No need to deploy early if the owner elects to wait. Do not treat early production checks as permission to bypass final M9 gates.
- Complete remaining tasks in milestone order. Revalidate early tasks when their dependent features change.

### Release strategy

| Gate | Candidate version | Intended result |
|---|---|---|
| M2 | 0.1.0 | Technical preview, synthetic data |
| M4 | 0.2.0 | Recipe library; real data only after separate safety gate |
| M5 | 0.3.0 | Discovery |
| M6 | 0.4.0 | Cooking experience |
| M8 | 0.9.0 | Feature complete |
| M9 | 1.0.0 | Stable release |

Versions are planning labels, not releases already created. Owner manually creates GitHub releases using SemVer; deploy verified immutable artifacts only with manual dispatch and protected environment approval. No automatic release/deploy after milestone completion. No staging environment or paid upgrade is introduced by this plan.

### Milestone quality gate (applies to every milestone)

- All mandatory milestone tasks and early dependencies verified; no critical unresolved security problem.
- Release build and relevant formatting/audit checks pass; unit, integration, component and central E2E tests pass. Before releases, run Chromium and WebKit as applicable.
- Review acceptance criteria, documentation, data privacy, accessibility and cost effects; record actual evidence and known limitations.
- Owner reviews and approves closure before next milestone; approval does not grant push, PR, deployment or infrastructure permission.

## 3. Task catalog

All tasks inherit the shared Definition of Done from `AGENTS.md`. Acceptance criteria below are task-specific minimums, not replacements for the source requirements. Documentation references link to the authoritative documents; requirement IDs are indexed in section 5.

## M0 — Repository Foundation

**Outcome:** A reproducible solution and local development baseline.  
**Release:** 0.1.0 is not released yet.  
**Progress:** 8 planned tasks.

### M0.01 — Initialize repository structure and project documentation

- [x] Verified implementation

**Objective:** Initialize repository structure and project documentation.

**Dependencies:** None (repository baseline and owner task authorization).

**Scope:** Place approved documents and root configuration; inspect working tree; verify README bootstrap instructions and public-repo hygiene.

**Acceptance criteria:** All approved files are present without secrets; no existing user changes are lost; README does not claim unbuilt features.

**Verification:** Review tracked files and git diff.

**Documentation:** [Requirements](REQUIREMENTS.md) — SEC-001, SEC-006; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:**

- `git ls-files` confirmed the approved documents, license and root configuration already tracked in `0c046ac`. The starter and task diffs were reviewed. `git diff --cached --check` passed for the README update in `f65ca94`. The starter diff's whitespace notices were intentional Markdown hard breaks.
- The README bootstrap command `git status --short --branch` ran successfully. All 403 local Markdown file links resolved, and `Directory.Build.props` parsed as XML. The README identifies application setup, features and tests as planned.
- `git check-ignore` matched all eight sample paths for local environment files, build outputs, IDE state, certificates and publish settings. A `git grep` check for common credential and email patterns and a sensitive-filename review found no matches in the tracked files of the working tree or either baseline commit. The pre-existing `PromptTemplate.txt` edit was preserved byte for byte and left unstaged.
- `dotnet --list-sdks` found SDK `11.0.100` only. Restore, build, format, dependency audit, tests and application checks were inapplicable because this baseline contains no solution or projects.

### M0.02 — Create .NET 10 solution and production projects

- [x] Verified implementation

**Objective:** Create .NET 10 solution and production projects.

**Dependencies:** M0.01

**Scope:** Create RecipeBook.slnx and Domain, Application, Infrastructure and Web projects; enforce approved dependency directions; minimal Blazor startup.

**Acceptance criteria:** All four projects build; Domain and Application have no infrastructure dependencies; Web starts locally.

**Verification:** Release build; inspect project references.

**Documentation:** [Requirements](REQUIREMENTS.md) — NFR-005, UX-007; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Implementation commit `6ddbd25`, based on `cc5deea` after fetching `origin/main` and confirming M0.01 was verified.

- With .NET SDK `10.0.404`, `dotnet restore RecipeBook.slnx --locked-mode`, `dotnet build RecipeBook.slnx --configuration Release --no-restore --no-incremental` and `dotnet format RecipeBook.slnx --verify-no-changes --no-restore` passed. The Release build produced all four assemblies with zero warnings and errors. The first build exposed a Source Link error on this SHA-256 Git checkout. An MSBuild check confirmed the fix skips Source Link generation for the SHA-256 revision and leaves it enabled for a 40-character revision.
- `dotnet sln RecipeBook.slnx list` and `dotnet list <project> reference` confirmed the four `net10.0` projects and the reference graph from Architecture section 2. Domain has no references and Application references only Domain. NuGet's direct and transitive audit reported no vulnerable packages for the configured sources. The initial restore required network access for the Web SDK's implicit ASP.NET Core assets package. The existing build configuration generated the four committed lockfiles.
- `dotnet run --project src/RecipeBook.Web --configuration Release --no-build` started the documented Development profile. The page and Blazor script returned HTTP 200. Chromium rendered the Danish heading from an Interactive Server circuit after receiving HTML with no prerendered heading. The smoke check verified the title override, language, main accessibility landmark and heading, and no horizontal overflow at 320 px and 1280 px in both light and dark browser modes. A local Production-mode host returned HTTP 404 for the page, the framework script and the Blazor negotiation endpoint.
- `git diff --cached --check` and the staged file review passed. There are no test projects at this stage. Startup and environment isolation were verified through the local HTTP and browser smoke checks.

### M0.03 — Configure SDK, central packages and compiler settings

- [x] Verified implementation

**Objective:** Configure SDK, central packages and compiler settings.

**Dependencies:** M0.02

**Scope:** Pin installed supported .NET 10 SDK in global.json; central package versions and lockfiles; nullable, implicit usings, warnings as errors, built-in analyzers.

**Acceptance criteria:** Locked restore and Release build pass; no unapproved packages or preview dependencies.

**Verification:** dotnet restore --locked-mode; dotnet build -c Release.

**Documentation:** [Requirements](REQUIREMENTS.md) — SEC-008, NFR-006; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Implementation commit `7f69d4e`, based on `e320ee4` with M0.02 verified and a clean starting tree.

- `dotnet --version` selected the installed .NET 10 SDK `10.0.404` from `global.json`. Roll-forward and prerelease SDK selection are disabled.
- `dotnet restore --locked-mode`, `dotnet build -c Release` and `dotnet format --verify-no-changes --no-restore` passed. The Release build produced all four assemblies with zero warnings and errors. All four tracked `packages.lock.json` files remained unchanged.
- `dotnet msbuild -getProperty` confirmed that all four projects use stable C# 14, nullable reference types, implicit usings, warnings as errors, built-in .NET analyzers, build-time code style enforcement, Central Package Management, lockfile generation and `NuGetAuditMode=all`.
- `dotnet package list --include-transitive --no-restore` found only the SDK's auto-referenced `Microsoft.AspNetCore.App.Internal.Assets` version `10.0.15` in Web. Its package metadata declares MIT and the package includes `THIRD-PARTY-NOTICES.TXT`. No explicit or preview packages were introduced.
- `dotnet package list --include-transitive --vulnerable --no-restore` reported no known vulnerabilities for the configured sources. The successful restore and audit used approval for SDK cache and NuGet network access, respectively, after sandbox-restricted attempts failed.
- No test projects exist at this stage. The task changes build configuration only, so browser checks were outside its verification scope.

### M0.04 — Configure code style and Git attributes

- [x] Verified implementation

**Objective:** Configure code style and Git attributes.

**Dependencies:** M0.03

**Scope:** Adopt supplied editorconfig, gitattributes and Build.props; verify 2-space, LF, primary constructors and intentional short-return brace exception.

**Acceptance criteria:** Formatter respects enforceable rules; manual-only rules documented; no suppressions added to pass checks.

**Verification:** dotnet format --verify-no-changes; inspect sample code and line endings.

**Documentation:** [Requirements](REQUIREMENTS.md) — Engineering foundation; no direct functional requirement ID.; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Implementation commit `31e8c1e`, based on `cee38ce` with M0.03 verified and a clean starting tree.

- The supplied `.editorconfig`, `.gitattributes` and `Directory.Build.props` were already tracked. Reviewed the settings and documented the formatter command, suggestion-level diagnostics and manual style rules in the README and agent instructions. The task added no analyzer suppressions and changed no package or lockfile.
- On SDK `10.0.404`, `dotnet restore RecipeBook.slnx --locked-mode`, `dotnet build RecipeBook.slnx --configuration Release --no-restore --no-incremental`, `dotnet format --verify-no-changes` and `dotnet format style --verify-no-changes --no-restore --severity info --diagnostics IDE0290 IDE0011` passed. The Release build had zero warnings and errors. `dotnet package list --include-transitive --no-restore` showed only the Web SDK's existing implicit assets package.
- A temporary C# sample produced the expected verification failures for CRLF, indentation, Allman brace placement and using order. With `--severity info`, the formatter suggested a primary constructor (`IDE0290`) and braces around a multiline return (`IDE0011`). Applying the formatter produced LF and two-space indentation, corrected the imports and braces, converted the constructor and preserved a valid short-return guard. It also left a single-line non-return body unbraced, confirming the need for manual review. The sample was removed before the final build and format checks.
- `git ls-files --eol` confirmed LF in the index and working tree for all 31 tracked files. `git check-attr` confirmed LF for C# and binary handling for representative image, PDF and font paths. `git diff --cached --check` passed for the implementation commit. Test, browser and database checks were inapplicable to this task. No test projects exist at this stage.

### M0.05 — Create project-specific test projects under src

- [x] Verified implementation

**Objective:** Create project-specific test projects under src.

**Dependencies:** M0.04

**Scope:** Create RecipeBook.Domain.Tests, RecipeBook.Application.Tests, RecipeBook.Infrastructure.Tests, RecipeBook.Infrastructure.IntegrationTests, RecipeBook.Web.Tests, RecipeBook.Web.IntegrationTests, RecipeBook.Web.EndToEndTests directly under src; matching .csproj names, mirrored folders/namespaces for class-focused tests, separate integration and browser projects, bUnit in Web.Tests; xUnit v3, approved dependencies only; test fixtures and synthetic data.

**Acceptance criteria:** All seven projects are included in the solution and have matching directory and .csproj names, a runnable smoke test and suitable references; production projects never reference test projects; class-focused test naming and mirrored structure follow Architecture section 11.1; integration and E2E tests remain separately runnable; no real user data.

**Verification:** Run test projects; verify test discovery, project references and test naming rules for the new src paths. Verify CI filters and coverage targets use the project-specific structure.

**Documentation:** [Requirements](REQUIREMENTS.md) — NFR-007, SEC-006; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Implementation commit `09b0db5`, based on `dd55f9c` with M0.04 verified and a clean starting tree.

- On Windows with SDK `10.0.404`, `dotnet restore RecipeBook.slnx --locked-mode`, `dotnet build RecipeBook.slnx --configuration Release --no-restore --no-incremental`, `dotnet format RecipeBook.slnx --verify-no-changes --no-restore` and the suggestion-level `IDE0290` and `IDE0011` checks passed. The Release build had zero warnings and errors.
- With xUnit v3 on Microsoft Testing Platform, `dotnet test --solution RecipeBook.slnx --configuration Release --no-build --list-tests` discovered 8 cases in 7 assemblies. The solution run passed all 8 with zero skipped. Separate project runs covered the bUnit component with AutoFixture synthetic input, Development and Production HTTP status via TestServer, and the localized Interactive Server startup page in Playwright Chromium over loopback Kestrel. Four smoke cases verify assembly loading for the Domain, Application and Infrastructure projects, which are still empty.
- `dotnet sln RecipeBook.slnx list` and project-file inspection confirmed all 11 solution projects, all seven matching test directories and project names, and test references pointing to their corresponding production projects. Production projects have zero test references. The test class names, method names and mirrored paths and namespaces were reviewed. The README project globs for the planned Linux CI selected exactly the four unit and component projects and the two integration projects in a local Bash check. The browser project ran separately. The workflow and Linux runner verification are part of M0.07.
- The two README Coverlet commands passed and wrote separate Cobertura reports for the Domain and Application assembly filters. Both reports had zero measurable lines because the production projects contain no business code yet. Line coverage guidance remains 90% and 80%, respectively.
- `dotnet package list --include-transitive --vulnerable --no-restore` reported no known vulnerabilities for the configured sources. Reviewed resolved versions, package license metadata and Playwright's bundled notices. The packages are centrally pinned and locked. The four existing lockfiles changed to schema version 2 with the same production dependency graph. Moq and Testcontainers are deferred to the slices that use them. SQL Server, Azurite and WebKit were outside this smoke suite.
- `git diff --cached --check` and LF review passed for the implementation commit. The staged file and credential-pattern reviews found no browser binaries, reports, secrets or real personal data.

### M0.06 — Configure SQL Server and Azurite with Docker Compose

- [x] Verified implementation

**Objective:** Configure SQL Server and Azurite with Docker Compose.

**Dependencies:** M0.05

**Scope:** Add compose services, local configuration examples and secret setup; document start/stop/reset without production credentials.

**Acceptance criteria:** SQL Server Developer and Azurite start; local secrets stay untracked; setup reproducible from clean clone.

**Verification:** Start containers; connectivity smoke tests; inspect ignored files.

**Documentation:** [Requirements](REQUIREMENTS.md) — NFR-005, SEC-010; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Implementation commit `1a0b0d0`, based on `1c5d5c6` with M0.05 verified and a clean starting tree.

- On Windows with Docker Desktop's Linux x64 engine and Compose `5.8.1`, ran the README setup from a fresh local clone. `docker compose config --quiet` passed with a generated local password and rejected the empty template. `docker compose up --detach --wait` brought SQL Server 2022 CU28 and Azurite 3.38.0 to healthy status. `docker compose ps` showed only the two loopback port mappings, `127.0.0.1:1433` and `127.0.0.1:10000`.
- The documented `sqlcmd` smoke query returned `1`. An authenticated SQL query from the Windows host confirmed Developer Edition (64-bit). The host-side Azurite request returned HTTP `403` with `Server: Azurite-Blob/3.38.0`, confirming connectivity and rejection of an anonymous container list.
- `docker compose stop` and `docker compose down` succeeded. Docker confirmed both volumes remained after `down`. `docker compose down --volumes` removed both disposable volumes and preserved `.env`. `git check-ignore -v .env` verified the template copy stayed ignored and the clone's working tree stayed clean. The staged diff contained the empty template and the Web project User Secrets identifier.
- On .NET SDK `10.0.404`, locked restore, Release build and `dotnet format RecipeBook.slnx --verify-no-changes --no-restore` passed. The build had zero warnings and errors. The first solution test run lacked Playwright's pinned Chromium headless shell. After installing it in an ignored workspace cache, `dotnet test --solution RecipeBook.slnx --configuration Release --no-build` passed all 8 tests with zero skipped. `dotnet package list --include-transitive --vulnerable --no-restore` reported no known vulnerabilities for the configured sources. The staged diff and LF checks passed.

### M0.07 — Configure CI and security workflows

- [x] Verified implementation

**Objective:** Configure CI and security workflows.

**Dependencies:** M0.06

**Scope:** Linux CI with locked restore, build, format, audit, unit/integration/component and central Chromium E2E; separate CodeQL workflow; SHA pin actions and minimal permissions.

**Acceptance criteria:** PR workflow has no production access; required checks fail on test failure; CI artifact retention 14 days.

**Verification:** Run workflow on authorized branch or inspect configuration locally if remote approval pending.

**Documentation:** [Requirements](REQUIREMENTS.md) — NFR-006, NFR-007, SEC-005, SEC-008; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Implementation commit `ac46c8f`, based on `8cf437d` with M0.06 verified and a clean starting tree. Local inspection preceded hosted verification.

- `actionlint` 1.7.12 passed on both workflows. Reviewed the four upstream action releases and all seven full-SHA references. Both workflows target Ubuntu 24.04 and run on pull requests targeting `main` and pushes to `main`. CI grants `contents: read`. CodeQL uses C# build mode `none` and adds only `security-events: write` for results. Both disable persisted checkout credentials. The workflow review found no production environment, secrets, OIDC or deployment references.
- On Windows with SDK `10.0.404`, `dotnet restore RecipeBook.slnx --locked-mode`, `dotnet build RecipeBook.slnx --configuration Release --no-restore` and `dotnet format RecipeBook.slnx --verify-no-changes --no-restore` passed. The build had zero warnings and errors. The NuGet audit properties enabled direct and transitive auditing at low severity and above with warnings as errors. `dotnet package list --include-transitive --vulnerable --no-restore` found no known vulnerabilities for the configured sources. All 11 lockfiles were unchanged.
- Ran the three CI test commands and loops with Git Bash and Playwright's cached Chromium headless shell. All 8 tests across 7 projects passed with zero skipped. `dotnet test --solution RecipeBook.slnx --configuration Release --no-build` independently passed all 8. The artifact pattern matched both generated Cobertura reports, each with zero measurable lines. The upload step sets `retention-days: 14`.
- With GitHub's Bash error flags, both test loops stopped at the first simulated nonzero `dotnet test` exit and preserved its status. The Chromium step returned exit code `2` when an empty browser cache caused one real test failure. The suite passed again with the pinned browser cache. The local staged diff and LF checks passed.
- The Playwright installer wrapper was blocked by the local Windows PowerShell signing policy. A dry run of the bundled Playwright CLI confirmed the headless-shell selection.
- On 4 December 2026, GitHub-hosted CI and CodeQL passed for PR #7 and on `main` at `f591355`. The hosted CI job installed the Chromium headless shell and Linux dependencies, passed the Chromium end-to-end tests, and published the `coverage` artifact with a 14-day expiry. The GitHub API also confirmed CodeQL analysis publication for that `main` commit. [PR #7](https://github.com/LarsHarupHolm/RecipeBook/pull/7) · [Hosted CI and coverage](https://github.com/LarsHarupHolm/RecipeBook/actions/runs/47311113363) · [Hosted CodeQL](https://github.com/LarsHarupHolm/RecipeBook/actions/runs/47311113264)

### M0.08 — Configure Renovate, PR template and repository protection

- [x] Verified implementation

**Objective:** Configure Renovate, PR template and repository protection.

**Dependencies:** M0.07

**Scope:** Weekly grouped Renovate, security priority, no automerge; PR template; document GitHub Flow and owner-controlled protection setup.

**Acceptance criteria:** PR template covers purpose/tests/requirements/risks; main requires PR and passing checks, no force push; secret scanning/push protection configured where available.

**Verification:** Owner verifies GitHub settings; inspect config; record unavailable controls.

**Documentation:** [Requirements](REQUIREMENTS.md) — SEC-001, SEC-008, NFR-006; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Local implementation commit `473089b`, based on `69bde8d` with M0.07 verified and a clean starting tree.

- Renovate `45.14.1` passed `renovate-config-validator --strict --no-global renovate.json`. The offline `renovate --platform=local --dry-run=extract --print-config` detected central NuGet versions, the .NET SDK, GitHub Actions and Compose images. The resolved config confirmed grouped Monday UTC updates, immediate and separate `security` PRs for vulnerability alerts, disabled automerge and SHA pinning for actions. The PR template covers purpose, changes, verification, requirements and risks. The [README](../README.md#development-workflow) documents manual review and owner setup.
- With .NET SDK `10.0.404`, locked restore, Release build and format verification passed. The build had zero warnings and errors. `dotnet package list --include-transitive --vulnerable --no-restore` found no known vulnerabilities in the configured sources. The first solution test run passed seven tests and failed the browser test because Playwright looked in its default cache. With `PLAYWRIGHT_BROWSERS_PATH` set to the existing `artifacts/playwright-browsers` cache, `dotnet test --solution RecipeBook.slnx --configuration Release --no-build` passed all eight tests with zero skipped. Staged diff and LF checks passed.
- Read-only GitHub API inspection on 4 December 2026 confirmed that the active `Default` ruleset applies to `main`. It requires pull requests and resolved review threads, with zero required approving reviews. The bypass list is empty, force pushes and deletion of `main` are blocked, and both the ruleset and repository permit squash merging only. Auto-merge is disabled and merged PR head branches are automatically deleted. Secret scanning, push protection and Dependabot alerts are enabled. [Effective ruleset](https://github.com/LarsHarupHolm/RecipeBook/rules/28691207)
- The ruleset requires `Build and test` and `Analyze C#` from GitHub Actions in strict mode, so branches must be up to date before merging. Both checks passed on `main` at `f591355`. The earlier hosted runs also passed at `69bde8d`. [Build and test](https://github.com/LarsHarupHolm/RecipeBook/actions/runs/47311113363/job/144966399409) · [Analyze C#](https://github.com/LarsHarupHolm/RecipeBook/actions/runs/47311113264/job/144966399535)
- The owner enabled Renovate, and `renovate[bot]` created the Dependency Dashboard in RecipeBook. This verifies hosted repository access and issue creation. The available credentials could not read the app installation's repository selection or permission grants, including Dependabot-alert read access. [Dependency Dashboard #9](https://github.com/LarsHarupHolm/RecipeBook/issues/9)

**Outstanding verification, deferred beyond M0 by the owner**

- [ ] When the first hosted Renovate dependency update PR becomes available, verify the expected grouping, generated lockfiles, full commit SHA pins for any updated GitHub Actions, and passing required checks. Record the PR and results here.

**M0 closure review**

- With SDK `10.0.404`, locked restore, Release build and format verification passed. Build reported zero warnings and errors. The direct and transitive NuGet audit found no known vulnerabilities in the configured sources. All eight solution tests passed with zero skipped, including Chromium using the existing Playwright browser cache.
- The owner accepted the previously identified personal contributor email in historical Git metadata as a one-time legacy privacy exception. The owner chose to retain the existing history and acknowledges that the information may remain publicly accessible. Future owner-authored commits use the configured GitHub noreply identity. Intentional public contributor attribution and legitimate GitHub service identities are preserved.

**M0 gate:** [x] Owner approved on 4 December 2026. All eight M0 tasks were verified, including reproducible local setup, locked restore and Release build, format and dependency checks, eight passing automated tests, [hosted CI and CodeQL](#m007--configure-ci-and-security-workflows), and [effective `main` protections](#m008--configure-renovate-pr-template-and-repository-protection). The accepted legacy Git metadata exception and the deferred first hosted Renovate update PR verification are recorded above.

## M1 — Technical Proof of Concept

**Outcome:** Evidence for critical technical and financial assumptions, not production readiness.  
**Release:** No real data; every cloud operation requires owner approval.  
**Progress:** 9 planned tasks.

### M1.01 — Verify local Blazor, SQL Server and Azurite integration

- [x] Verified implementation

**Objective:** Verify local Blazor, SQL Server and Azurite integration.

**Dependencies:** M0.08

**Scope:** Build a disposable thin spike with interactive circuit, SQL read/write and private emulator blobs.

**Acceptance criteria:** Real SQL and emulator round-trip succeeds; spike is isolated from production code/data.

**Verification:** Integration smoke test and browser interaction.

**Documentation:** [Requirements](REQUIREMENTS.md) — NFR-005; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence (4 December 2026):** Implementation commit `65e2b88` started from a clean `main` at `95c77f7`, confirmed against the GitHub `main` ref. The baseline records owner approval of the M0 gate and verification of M0.01–M0.08. The opt-in spike is outside `RecipeBook.slnx`, publishing, ordinary CI and the application dependency graph. Its runner, reproduction steps and recovery cleanup are documented in the [spike README](../spikes/m1.01/README.md).

- On Windows x64 with .NET SDK `10.0.404`, Docker Desktop's Linux engine `29.10.1` and Compose `5.8.1`, `powershell.exe -NoProfile -File spikes/m1.01/Verify.ps1` passed with fresh volumes and the repository's SQL Server Developer `2022-CU28-ubuntu-22.04` and Azurite `3.38.0` images. Compose validated the effective configuration with `config --quiet`, and `up --detach --wait` reported both services healthy. Playwright `1.65.2` used the existing pinned Chromium headless shell cache. The sandboxed PowerShell session rejected the unsigned generated `playwright.ps1` installer under `AllSigned`. The documented Playwright .NET installer API returned `0` with the existing cache and required no policy change.
- Chromium observed the `/_blazor` WebSocket on real loopback Kestrel. Desktop keyboard activation in light mode and mobile-sized touch activation in dark mode each changed the localized status after the server completed its checks. The Danish language and title, keyboard focus, accessible control and status roles, and viewport fit were checked.
- Each browser event inserted one synthetic row through EF Core SQL Server `10.0.15` and read its exact value through a separate context. Azure Blob SDK `12.30.2` used service API `2025-11-05`, confirmed private container access and uploaded and downloaded byte-identical synthetic content. The direct credential-free GET for the same blob returned HTTP `403` with `AuthorizationFailure` in both scenarios.
- An intentional run with a missing Chromium cache exited `1`. A new run with the pinned cache and fresh volumes exited `0`. The runner used project-scoped `down --volumes` in both cases. `docker ps -a`, `docker volume ls` and `docker network ls` with the spike project name filter confirmed zero residual containers, volumes or networks. The runner generated temporary credentials in memory, and source and output review found no credentials or connection strings exposed.
- `dotnet restore <target> --locked-mode`, `dotnet build <target> --configuration Release --no-restore`, `dotnet format <target> --verify-no-changes --no-restore` and `dotnet package list --project <target> --include-transitive --vulnerable --no-restore` passed for both `RecipeBook.slnx` and `spikes/m1.01/RecipeBook.LocalIntegrationSpike.csproj`. Both builds had zero warnings and errors. The NuGet audit found no known vulnerabilities in the configured sources. The direct dependency licenses are MIT. Transitive package metadata also includes Apache 2.0 and bundled Microsoft native-component license terms. The initial spike build flagged initializer formatting, which was corrected and rechecked. `dotnet test --solution RecipeBook.slnx --configuration Release --no-build` passed all eight existing tests with zero skipped. Staged diff and LF checks passed.

**Findings and limits:** The browser-triggered path works with short-lived contexts, separate SQL readback, and private emulator storage. The disposable setup uses local SQL `sa` and local certificate trust, a shared-key Azurite account, and a schema created inside the spike volume. These are local test settings. The evidence covers the pinned local stack and Chromium emulation. Production Identity, migrations, Azure SQL and Blob Storage authorization, managed identity, networking and physical mobile devices remain outside this task.

### M1.02 — Verify HEIC decoding and WebP image processing on Linux

- [x] Verified implementation

**Objective:** Verify HEIC decoding and WebP image processing on Linux.

**Dependencies:** M1.01

**Scope:** Test approved Magick.NET candidate, native dependencies, licensing, orientation, metadata stripping, resizing and memory with synthetic fixtures.

**Acceptance criteria:** JPEG/PNG/WebP/HEIC decode and output works on Linux; GPS/EXIF removed; unsupported cases and resource use recorded.

**Verification:** Linux fixture tests and resource measurements; owner decision if blocked.

**Documentation:** [Requirements](REQUIREMENTS.md) — IMG-002, IMG-003, IMG-006; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence (4 December 2026):** Implementation commit `d881062` adds an opt-in spike under [spikes/m1.02](../spikes/m1.02/README.md), outside the solution, CI and application dependency graph. The documented `docker run` with `bash /spike/verify.sh` exited 0 on Docker Desktop's Linux engine `29.10.1`, using the pinned Ubuntu 24.04.5 x64 SDK image and .NET `10.0.404`. The offline container had a 512 MiB memory ceiling, a one-CPU quota and a read-only build mount. `ldd` resolved the native library with the base image's loader, `libc`, `libm`, `libpthread` and `libresolv`. No codec packages were installed in the verification container. Magick.NET Q8 x64 `15.1.1` reported ImageMagick `7.1.2-36` and its bundled HEIC, JPEG, PNG and WebP delegates.

- All four 12.2 MP synthetic inputs decoded and produced aspect-ratio-preserving WebP images with long edges of 1920 and 400 pixels at quality 80. The JPEG's EXIF orientation and the HEIC's 90° clockwise container rotation both produced the expected portrait dimensions and quadrant colors. Each source contained synthetic EXIF and GPS. Both output variants passed decoded-profile and raw RIFF-chunk checks for metadata removal. A 128 × 96 PNG stayed at its original size for both variants.
- The runner rejected a GIF named as JPEG, truncated PNG, empty input, an input one byte over 20,000,000 bytes, a 20 MP PNG above the trial 16 MP limit, and an 8193-pixel-wide PNG above the trial axis limit. The earlier HEIC encode probe returned `NoEncodeDelegateForThisImageFormat`. The verified workflow uses HEIC as input and WebP for output. Independent `heif-info` inspection confirmed that the synthetic source is an 8-bit 4:2:0 HEVC image with EXIF and the intended container rotation.
- The table records the final run. Each format used a fresh process and four serial conversions. Peak RSS is the process high-water mark including native allocations. CPU is process time across each conversion. Fixture generation, process startup, policy initialization and output verification are outside the timing.

| Input | First conversion (ms wall) | Next three (ms wall) | CPU range (ms) | Peak RSS (KiB) | Input / full WebP / thumbnail (bytes) |
| --- | ---: | ---: | ---: | ---: | ---: |
| JPEG | 437.3 | 375.6–382.1 | 374.0–412.0 | 143,908 | 146,262 / 5,742 / 518 |
| PNG | 426.0 | 376.2–383.3 | 374.6–410.6 | 166,032 | 10,283 / 6,010 / 528 |
| WebP | 370.3 | 326.2–330.9 | 324.6–357.4 | 155,608 | 22,858 / 5,956 / 552 |
| HEIC | 425.2 | 368.5–377.9 | 372.8–415.0 | 136,612 | 19,427 / 5,742 / 518 |

- Locked restore, Release build and format verification passed for both `RecipeBook.slnx` and `spikes/m1.02/RecipeBook.LinuxImageSpike.csproj`. Both builds had zero warnings and errors. The NuGet direct and transitive audit command `dotnet package list --project <target> --include-transitive --vulnerable --no-restore` reported no known vulnerabilities in the configured sources. The targeted style check for `IDE0290` and `IDE0011` passed for the spike. `dotnet test --solution RecipeBook.slnx --configuration Release --no-build` passed all eight existing tests with zero skipped after setting `PLAYWRIGHT_BROWSERS_PATH` to the documented repository cache. The first run failed to locate Chromium at the default path. Staged diff and LF checks passed.
- The spike README records the reviewed Apache-2.0 package manifests, upstream native notices and relevant release advisories. The bundled HEIC decoder uses libheif `1.23.7` and libde265 `1.1.3` under LGPL terms. Corresponding-source and relinking obligations for redistributed binaries and HEVC patent applicability remain for owner review before shipping artifacts that include the codec.

**Findings and limits:** The four-format conversion path is verified for the pinned Linux stack and the synthetic fixture set. Physical-device uploads, additional HEIC variants, concurrent processing, production limits, and Azure F1 behavior remain outside this run. The PNG fixture reached the largest process peak at about 162 MiB. The production workload and distribution review remain open.

### M1.03 — Verify QuestPDF generation and licensing

- [x] Verified implementation

**Objective:** Verify QuestPDF generation and licensing.

**Dependencies:** M1.01

**Scope:** Check Community eligibility and dependencies; generate Danish recipe PDF with locally available licensed fonts on Linux.

**Acceptance criteria:** Readable PDF with Danish characters; license eligibility and runtime evidence documented.

**Verification:** Render sample PDF and inspect; record license evidence.

**Documentation:** [Requirements](REQUIREMENTS.md) — EXP-001, SEC-008; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence (4 December 2026):** Implementation commit `b1b047c` adds an opt-in [Linux PDF spike](../spikes/m1.03/README.md) outside the solution, CI and application dependency graph. The documented `docker run` with `bash /spike/verify.sh` exited 0 on Docker Desktop's Linux engine `29.10.1`, using the pinned Ubuntu 24.04.5 x64 image and .NET SDK `10.0.404`. The generation container ran offline with a 512 MiB memory limit and one CPU of quota. `ldd` resolved the bundled Skia and qpdf libraries using the image's existing Linux libraries, including `libstdc++` and `libz`. The generation container needed no additional OS packages.

- QuestPDF `2026.9.2` rendered a 45,860-byte A4 PDF from synthetic data, using the local Inter and Lora fixtures. The first call took 117.0 ms wall time and 98.9 ms process CPU. The next three calls took 1.9–2.9 ms each. Peak process RSS after four serial renders was 66,200 KiB, including native allocations.
- The separate `bash /spike/inspect.sh` run with Poppler `24.02.0` exited 0. `pdfinfo` identified one A4 page, `pdffonts` reported both font families as embedded subsets with Unicode maps, and `pdftotext` recovered all ten expected lines with `ÆØÅ`, `æøå` and `1,5`. Visual inspection of the 120 dpi raster confirmed the title, ingredients and instructions were readable without clipping or missing characters. Poppler emitted bounding-box warnings for Inter's Type 3 glyphs. The exploratory static OpenType build had the same warnings.
- The shipped Community License v3.0 and License Selection Guide cover publicly distributed projects under OSI-approved licenses such as RecipeBook's MIT License. This finding uses the documented household scope and does not rely on personal revenue. The spike README records the package terms, native notices, release advisories and the Inter and Lora SIL OFL 1.1 notices and fixture hashes. QuestPDF has zero managed transitive dependencies for `net10.0`.
- `dotnet restore <target> --locked-mode`, `dotnet build <target> --configuration Release --no-restore`, `dotnet format <target> --verify-no-changes --no-restore` and `dotnet package list --project <target> --include-transitive --vulnerable --no-restore` passed for both `RecipeBook.slnx` and `spikes/m1.03/RecipeBook.LinuxPdfSpike.csproj`. Both builds had zero warnings and errors. The NuGet audit reported no known vulnerabilities in the configured sources. The targeted `IDE0290` and `IDE0011` style check passed for the spike. With `PLAYWRIGHT_BROWSERS_PATH` set to the repository cache, `dotnet test --solution RecipeBook.slnx --configuration Release --no-build` passed all eight existing tests with zero skipped. Staged diff and LF checks passed.

**Findings and limits:** The sample verifies Danish output and license eligibility for the spike. The verification covered a single untagged recipe PDF. Production export, accessibility and viewer compatibility, binary distribution review, concurrent workloads and App Service F1 behavior remain outside this run.

### M1.04 — Verify Azure availability, pricing and infrastructure plan

- [x] Verified implementation

**Objective:** Verify Azure availability, pricing and infrastructure plan.

**Dependencies:** M1.01

**Scope:** Check current regional F1/Linux, SQL free offer with pause at monthly allowance exhaustion, Hot LRS, Key Vault and budget; draft minimal Bicep, permissions and cleanup plan.

**Acceptance criteria:** Owner sees dated SKU/cost evidence, 10 DKK target not cap, risks and explicit approval request before provisioning.

**Verification:** Bicep build/validation where authorized; pricing and permission review.

**Documentation:** [Requirements](REQUIREMENTS.md) — NFR-001, NFR-002, NFR-005, NFR-009; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence (2026-12-04):** [M1.04 Azure review and draft](../spikes/m1.04/README.md). Reviewed Microsoft pricing and RBAC documentation and retrieved West Europe DKK retail rates. The owner approved pausing SQL until the next monthly reset at free-limit exhaustion. The example totals about DKK 0.75/month before tax, transfer, rotation and other operations, with SQL budgeted at DKK 0 under the free-tier configuration. The DKK 10 budget target and 50/80/100% alerts still apply. Microsoft lists Linux F1 at DKK 0 and states that production workloads on F1 are unsupported.

**Local verification:** Bicep 0.49.2 compiled both templates. Checked the updated application template for a Sweden Central default, 1-vCore Gen5 serverless SQL, `useFreeLimit: true`, monthly `AutoPause`, no idle override, local backup redundancy and the 32 GiB data maximum. Earlier bootstrap verification confirmed that it contains the resource group and subscription budget and accepts the recipient as a secure parameter.

**Approved bootstrap (2026-12-04):** Azure CLI registered Microsoft.Web, Microsoft.Sql, Microsoft.Storage and Microsoft.KeyVault on the enabled Free Trial subscription. Subscription validation, what-if and deployment succeeded for [bootstrap.bicep](../spikes/m1.04/bootstrap.bicep). Readback confirmed the empty tagged West Europe group `rg-recipebook-prod` and subscription budget `budget-recipebook-monthly` at DKK 10/month with enabled actual-cost thresholds at 50%, 80% and 100% and the intended private recipient. The caller's group permissions included wildcard management actions. No application services or role assignments were created.

**Application verification (2026-12-04):** West Europe and North Europe appeared in the Linux F1 catalog and `DOTNETCORE:10.0` was active. West Europe metadata listed StorageV2 Standard_LRS and Key Vault. Both regions reported SQL free-limit usage of 0 out of 1, and `GP_S_Gen5_1` was unavailable in both. West Europe template-level ARM validation passed. Provider-level validation and what-if returned `RequestDisallowedByAzure` because West Europe was closed to new customers. The read-only North Europe comparison returned `SubscriptionIsOverQuotaForSku` because the subscription has 0 F1 instances available and the template requires 1. [Commands and results](../spikes/m1.04/README.md#verification--2026-12-04)

**Alternative EU region review (2026-12-04):** Sweden Central was the only candidate where application provider validation and what-if passed. The preview showed 14 intended creates. Sweden listed the 1- and 2-vCore Gen5 serverless objectives and reported 0 of 1 free-limit usage. Its App Service usage endpoint returned a wildcard quota of 0 with no explicit F1 row. Germany West Central, France Central and Poland Central each failed preflight with an explicit F1 limit of 0. France listed the two SQL objectives, and Germany West Central and Poland Central listed both as unavailable. The comparable illustrative costs are DKK 0.71/month in Sweden and about DKK 0.75/month in the other three regions. The review made no Azure changes. [Comparison and evidence](../spikes/m1.04/README.md#alternative-eu-regions--2026-12-04)

**SQL alternative:** Sweden Central provider validation and what-if also passed for temporary 1- and 2-vCore inputs without an idle-delay override. Both SQL previews retained the free limit and monthly `AutoPause`. Microsoft documents a fixed 15-minute idle pause on the free tier.

**Approved Sweden Central configuration (2026-12-04):** The owner approved application resources in Sweden Central under the existing Free Trial subscription and West Europe bootstrap group. The application Bicep now omits the idle-delay override and retains 1-vCore SQL with the free limit and monthly `AutoPause`. Provider validation and what-if on the updated template passed with the documented resource names and a placeholder Entra group. What-if reported 14 expected creates.

**Final-input verification (2026-12-04):** Azure CLI resolved the approved Entra security group and verified that the signed-in owner is both a member and an owner. The final parameter file is stored outside the repository. On the existing Free Trial subscription and West Europe resource group, `az deployment group validate` and `az deployment group what-if` both passed with `ProviderNoRbac` and incremental mode. What-if reported 14 expected creates for the Sweden Central application, with the SQL free limit enabled, monthly `AutoPause` and no idle-delay override. The resource inventory remained empty. Application template commit `1965929`. [Final preflight evidence](../spikes/m1.04/README.md#approved-sweden-central-preflight--2026-12-04)

**Remaining approval:** Request explicit owner approval before any application provisioning. Live F1 capacity, runtime behavior and data-plane access remain to be tested during the separately authorized spike. The West Europe bootstrap remains in place.

### M1.05 — Verify approved Azure F1 deployment and SQL connectivity

- [ ] Verified implementation

**Objective:** Verify approved Azure F1 deployment and SQL connectivity.

**Dependencies:** M1.04

**Scope:** After explicit owner approval, provision only approved resources and deploy synthetic spike; validate HTTPS, firewall, SQL MI and idle behavior.

**Acceptance criteria:** App starts, interactive circuit works and SQL access uses intended identity; no paid SKU change; record cold start and cost signals.

**Verification:** Authorized cloud smoke test and resource inventory.

**Documentation:** [Requirements](REQUIREMENTS.md) — SEC-004, SEC-010, NFR-001, NFR-002; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M1.06 — Verify Google and Microsoft external authentication

- [ ] Verified implementation

**Objective:** Verify Google and Microsoft external authentication.

**Dependencies:** M1.05

**Scope:** Exercise provider configuration, stable external subject, invite and link flow with controlled test identities; do not persist provider tokens.

**Acceptance criteria:** Both provider callbacks work; unknown identities denied; no email auto-link; secrets remain outside repo.

**Verification:** Manual provider smoke and negative cases; document limitations.

**Documentation:** [Requirements](REQUIREMENTS.md) — AUTH-001, AUTH-002, AUTH-007; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M1.07 — Verify private blob access and Data Protection key persistence

- [ ] Verified implementation

**Objective:** Verify private blob access and Data Protection key persistence.

**Dependencies:** M1.05

**Scope:** Validate private containers, managed identity, blob key persistence and Key Vault wrapping; restart app.

**Acceptance criteria:** Authorized image read succeeds, anonymous access fails; cookies survive restart; no shared credentials leaked.

**Verification:** Authorized Azure integration smoke; restart and negative access checks.

**Documentation:** [Requirements](REQUIREMENTS.md) — IMG-005, SEC-003, SEC-010; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M1.08 — Verify OIDC deployment and migration bundle execution

- [ ] Verified implementation

**Objective:** Verify OIDC deployment and migration bundle execution.

**Dependencies:** M1.05

**Scope:** Exercise federated GitHub deployment and separate DDL identity using disposable schema; review SQL, firewall cleanup and approval boundaries.

**Acceptance criteria:** Bundle applies once safely; runtime cannot perform DDL; deployment has no permanent credential; cleanup verified.

**Verification:** Authorized workflow run, migration and permission checks.

**Documentation:** [Requirements](REQUIREMENTS.md) — NFR-006, SEC-010; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M1.09 — Evaluate resource consumption and record technical findings

- [ ] Verified implementation

**Objective:** Evaluate resource consumption and record technical findings.

**Dependencies:** M1.02, M1.03, M1.06, M1.07, M1.08

**Scope:** Measure F1 memory/CPU with two circuits and bounded image/PDF work; inspect SQL active time, storage and budget; document pass/fail and alternatives.

**Acceptance criteria:** Critical risks verified or owner-approved alternative recorded; no unapproved spend; spike cleanup/retention decided.

**Verification:** Review measured evidence and explicit owner gate; no guessed results.

**Documentation:** [Requirements](REQUIREMENTS.md) — NFR-001, NFR-002, NFR-003; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

**M1 gate:** [ ] Owner approval pending (record evidence and approval here).

## M2 — Application Foundation

**Outcome:** Secure authenticated application shell and shared technical foundations.  
**Release:** 0.1.0 technical preview; synthetic data only.  
**Progress:** 10 planned tasks.

### M2.01 — Implement domain primitives and Result pattern

- [ ] Verified implementation

**Objective:** Implement domain primitives and Result pattern.

**Dependencies:** M1.09

**Scope:** Implement UUID v7, small Result/Error types and common domain primitives; TimeProvider use; no speculative abstractions.

**Acceptance criteria:** Expected errors represented explicitly; invariant failures and timestamps deterministic; no infrastructure dependencies.

**Verification:** Unit tests for result and primitives.

**Documentation:** [Requirements](REQUIREMENTS.md) — Engineering foundation; no direct functional requirement ID.; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M2.02 — Implement EF Core context and operation-scoped Unit of Work

- [ ] Verified implementation

**Objective:** Implement EF Core context and operation-scoped Unit of Work.

**Dependencies:** M2.01

**Scope:** SQL Server context, fluent configuration, migrations, audit interceptor, operation scope and repository/query boundaries.

**Acceptance criteria:** One context per use case, one explicit commit; no tracked entities across circuit; runtime migrations disabled.

**Verification:** Real SQL integration tests for transaction rollback, scope and empty schema migration.

**Documentation:** [Requirements](REQUIREMENTS.md) — REC-005, NFR-005; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M2.03 — Implement user identity and external login persistence

- [ ] Verified implementation

**Objective:** Implement user identity and external login persistence.

**Dependencies:** M2.02

**Scope:** Separate Identity persistence and internal user profile; stable provider keys and self-chosen display name; two pre-approved users only.

**Acceptance criteria:** Unique external identity mapping, single household and no email-based auto-link; no real seeded identities.

**Verification:** SQL constraints and identity mapping integration tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — AUTH-001, AUTH-003, AUTH-004, AUTH-005, AUTH-006, AUTH-007; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M2.04 — Implement account provisioning CLI and invitation flow

- [ ] Verified implementation

**Objective:** Implement account provisioning CLI and invitation flow.

**Dependencies:** M2.03

**Scope:** CLI provisioning, hashed short-lived single-use invites, atomic enrollment, deactivation and session revocation.

**Acceptance criteria:** No public signup; third user refused; expired/reused invite rejected; concurrent redemption succeeds once.

**Verification:** Integration tests including race, expiry and deactivation.

**Documentation:** [Requirements](REQUIREMENTS.md) — AUTH-001, AUTH-006, SEC-010; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M2.05 — Implement external authentication and account linking

- [ ] Verified implementation

**Objective:** Implement external authentication and account linking.

**Dependencies:** M2.04

**Scope:** Google/Microsoft login, fresh reauthentication to link/unlink, last provider protection, secure cookie maximum 30 days and persistent DP keys.

**Acceptance criteria:** Linked providers resolve to same profile; unknown login denied; no last-provider removal or automatic email link.

**Verification:** Controlled integration and approved live provider smoke; cookie/restart tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — AUTH-002, AUTH-007, SEC-004, SEC-010; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M2.06 — Implement authorization policies and current user context

- [ ] Verified implementation

**Objective:** Implement authorization policies and current user context.

**Dependencies:** M2.05

**Scope:** Deny by default, resource authorization, circuit revalidation, operation-scoped identity, antiforgery and rate limiting.

**Acceptance criteria:** Anonymous/unknown/deactivated users cannot read data; both household users equal shared rights; identity cannot be spoofed through input.

**Verification:** Negative endpoint and circuit authorization integration tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — AUTH-001, AUTH-003, AUTH-004, AUTH-005, SEC-002, SEC-003, SEC-007; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M2.07 — Implement development-only authentication

- [ ] Verified implementation

**Objective:** Implement development-only authentication.

**Dependencies:** M2.06

**Scope:** Two fake users in local/test environments; production startup guard; no bypass of resource authorization.

**Acceptance criteria:** Production configuration rejects fake auth; tests can switch users without real OAuth credentials.

**Verification:** Startup and integration tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — SEC-006, SEC-002; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M2.08 — Implement Nordic Kitchen theme and localization

- [ ] Verified implementation

**Objective:** Implement Nordic Kitchen theme and localization.

**Dependencies:** M2.07

**Scope:** MudBlazor light/dark/system themes, central tokens, locally hosted licensed Inter/Lora, Danish resources, outlined icons.

**Acceptance criteria:** Both themes readable, system choice honored; UI strings localized and name configurable; no external font dependency.

**Verification:** Component tests and contrast review.

**Documentation:** [Requirements](REQUIREMENTS.md) — UX-002, UX-003, UX-004, UX-007, UX-013; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M2.09 — Implement responsive application shell and navigation

- [ ] Verified implementation

**Objective:** Implement responsive application shell and navigation.

**Dependencies:** M2.08

**Scope:** Mobile bottom nav with four destinations, collapsible desktop sidebar, header search, bounded content, protected routes.

**Acceptance criteria:** Navigation works at mobile/tablet/desktop sizes, keyboard and safe-area support; placeholders honestly indicate unimplemented features.

**Verification:** bUnit/Playwright navigation and responsive smoke tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — UX-001, UX-008, UX-010, UX-013; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M2.10 — Implement error handling, feedback and reconnect UI

- [ ] Verified implementation

**Objective:** Implement error handling, feedback and reconnect UI.

**Dependencies:** M2.09

**Scope:** Error boundaries, localized Result mapping, success/error/loading/empty components, reconnect and liveness-only endpoint; structured safe logs.

**Acceptance criteria:** No success before server commit; reconnect status honest; liveness does not query SQL/blob; no sensitive logs.

**Verification:** Component and endpoint tests; simulate disconnect; inspect logs.

**Documentation:** [Requirements](REQUIREMENTS.md) — UX-011, SEC-005, NFR-008; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

**M2 gate:** [ ] Owner approval pending (record evidence and approval here).

## M3 — Recipe Management

**Outcome:** Create and manage published recipes and drafts securely.  
**Release:** Local functional library; no real data yet.  
**Progress:** 12 planned tasks.

### M3.01 — Implement ingredient registry and synonym management

- [ ] Verified implementation

**Objective:** Implement ingredient registry and synonym management.

**Dependencies:** M2.10

**Scope:** Canonical registry, normalized names and synonyms, compact search/edit UI, inline creation; resolve naming normalization with owner if material.

**Acceptance criteria:** Both users create/edit; canonical and synonym names unique across registry; synonym resolves to same ID.

**Verification:** Domain, SQL uniqueness and component tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — ING-001, ING-002; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M3.02 — Implement ingredient merge and reference protection

- [ ] Verified implementation

**Objective:** Implement ingredient merge and reference protection.

**Dependencies:** M3.01, M3.06, M5.01

**Scope:** Merge canonical IDs and aliases transactionally across recipe and pantry references; preview impact, prevent deleting referenced ingredients; preserve quantity lines.

**Acceptance criteria:** References moved atomically, synonyms retained without collisions, no lost quantities; failures rollback.

**Verification:** Real SQL integration tests for duplicate references, rollback and concurrency.

**Documentation:** [Requirements](REQUIREMENTS.md) — ING-001, ING-002; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M3.03 — Implement measurement units and ingredient quantities

- [ ] Verified implementation

**Objective:** Implement measurement units and ingredient quantities.

**Dependencies:** M2.01

**Scope:** Resolve unit catalog, nonnumeric quantities, rounding and ranges before implementation; fixed unit enum and validated quantity record.

**Acceptance criteria:** Approved units localize; invalid values rejected; optional/nonnumeric semantics documented and tested.

**Verification:** Boundary unit tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — ING-003, ING-004; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M3.04 — Implement category and tag management

- [ ] Verified implementation

**Objective:** Implement category and tag management.

**Dependencies:** M2.10

**Scope:** Resolve category values/cardinality; six fixed dimensions with editable values and custom tags; compact management UI.

**Acceptance criteria:** All six dimensions and tags supported; uniqueness and referenced-value behavior tested.

**Verification:** SQL integration and component tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — CAT-001, CAT-002; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M3.05 — Implement recipe aggregate and publication rules

- [ ] Verified implementation

**Objective:** Implement recipe aggregate and publication rules.

**Dependencies:** M3.01, M3.03, M3.04

**Scope:** Recipe aggregate with title, description, times, servings, groups, ingredients, ordered steps, source and status; independent total time.

**Acceptance criteria:** Incomplete draft allowed; publish requires title, positive servings/total, ingredient and step; invalid supplied values rejected.

**Verification:** Domain tests including manual total override and draft/publication transitions.

**Documentation:** [Requirements](REQUIREMENTS.md) — REC-002, REC-003, REC-004, REC-011, REC-012, ING-005, ING-006; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M3.06 — Implement recipe persistence, auditing and concurrency

- [ ] Verified implementation

**Objective:** Implement recipe persistence, auditing and concurrency.

**Dependencies:** M3.05, M2.02

**Scope:** Fluent mappings, child collections, rowversion root updated for child changes, audit timestamps/users, query filters and recipe handlers.

**Acceptance criteria:** Round-trip works; concurrent child/root edit conflicts detected using original token; no silent overwrites; deleted records excluded.

**Verification:** SQL integration tests for mapping, rowversion, audit and transaction.

**Documentation:** [Requirements](REQUIREMENTS.md) — REC-001, REC-005, REC-009, REC-010; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M3.07 — Implement recipe creation and editing forms

- [ ] Verified implementation

**Objective:** Implement recipe creation and editing forms.

**Dependencies:** M3.06, M2.10

**Scope:** Separate mutable form model, expandable sections, fixed action bar, field errors/summary, autocomplete, source, times and manual total; unsaved-change warning.

**Acceptance criteria:** Valid edits persist; invalid publish identifies fields; incomplete valid draft retained; mobile/desktop forms usable.

**Verification:** bUnit and Playwright form tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — REC-001, REC-002, REC-003, REC-012, UX-013; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M3.08 — Implement ingredient groups and step ordering

- [ ] Verified implementation

**Objective:** Implement ingredient groups and step ordering.

**Dependencies:** M3.07

**Scope:** Optional named groups, optional lines, reorder groups/lines/steps via drag and up/down alternative.

**Acceptance criteria:** Reorder persists; keyboard alternative works; groups and optional flags retained.

**Verification:** Domain, component and E2E reorder tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — ING-005, ING-006, UX-010; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M3.09 — Implement draft management and publication

- [ ] Verified implementation

**Objective:** Implement draft management and publication.

**Dependencies:** M3.08

**Scope:** Draft list/resume, explicit publish, validation and draft save actions.

**Acceptance criteria:** Drafts absent from ordinary/discovery/random published lists; valid draft can resume and publish.

**Verification:** SQL and Playwright lifecycle tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — REC-004, MATCH-011; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M3.10 — Implement secure image processing and private storage

- [ ] Verified implementation

**Objective:** Implement secure image processing and private storage.

**Dependencies:** M3.06, M1.02, M1.07

**Scope:** Implement approved image limits, actual content validation, pixel/decode bounds, orientation, metadata strip, WebP/thumbnail, private storage adapter and compensation.

**Acceptance criteria:** Accepted formats processed within limits; spoofed/oversized files rejected; no anonymous access or retained originals unless approved.

**Verification:** Fixture and Azurite tests including failure compensation; Azure smoke only with approval.

**Documentation:** [Requirements](REQUIREMENTS.md) — IMG-002, IMG-003, IMG-005, IMG-006, SEC-003, SEC-007; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M3.11 — Implement image upload, ordering and primary image selection

- [ ] Verified implementation

**Objective:** Implement image upload, ordering and primary image selection.

**Dependencies:** M3.10, M3.07

**Scope:** Authorized HTTP endpoints, per-file progress/retry, multi-upload, max ten, primary selection/reorder/delete; preserve other form data.

**Acceptance criteria:** Eleventh upload rejected even concurrently; primary invariant enforced; failed upload does not lose edits.

**Verification:** SQL/storage integration and browser upload tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — IMG-001, IMG-004, REC-003; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M3.12 — Implement recipe deletion and immediate access restrictions

- [ ] Verified implementation

**Objective:** Implement recipe deletion and immediate access restrictions.

**Dependencies:** M3.11

**Scope:** Soft delete and 30-day deadline; hide recipe and dependent resources immediately; preserve data for restoration; no physical purge yet.

**Acceptance criteria:** Both users may trash; deleted recipe inaccessible through direct identifiers and active queries; blobs retained.

**Verification:** Authorization and SQL query filter tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — REC-001, REC-007, REC-009, SEC-003; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

**M3 gate:** [ ] Owner approval pending (record evidence and approval here).

## M4 — Recipe Experience

**Outcome:** Readable, searchable, personal recipe library.  
**Release:** 0.2.0 candidate; early real-data use only after separate safety gate.  
**Progress:** 8 planned tasks.

### M4.01 — Implement recipe collection and pagination

- [ ] Verified implementation

**Objective:** Implement recipe collection and pagination.

**Dependencies:** M3.12

**Scope:** Published collection query, stable offset pagination, default newest, card/list preference and draft/trash navigation.

**Acceptance criteria:** Stable ordering and counts; deleted/draft records excluded; list loads without N+1 queries.

**Verification:** SQL query tests and browser pagination.

**Documentation:** [Requirements](REQUIREMENTS.md) — UX-005, REC-009, MATCH-011; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M4.02 — Implement ordinary recipe search and filtering

- [ ] Verified implementation

**Objective:** Implement ordinary recipe search and filtering.

**Dependencies:** M4.01

**Scope:** Search title/description/canonical ingredients/synonyms/tags; approved collection filters and sorting, debounce and cancellation.

**Acceptance criteria:** All fields searchable; stale responses ignored; filters/paging stable; no-match distinct from error.

**Verification:** SQL integration and component tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — MATCH-012, UX-011; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M4.03 — Implement recipe cards and list items

- [ ] Verified implementation

**Objective:** Implement recipe cards and list items.

**Dependencies:** M4.02, M6.03

**Scope:** Balanced cards, compact richer list with history, image placeholders, category chips, responsive columns, rating display contract.

**Acceptance criteria:** Card/list toggle persists; history metadata correct; no invented rating; accessible links and images.

**Verification:** bUnit and responsive browser tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — UX-005, UX-013, STAT-001; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M4.04 — Implement recipe detail and responsive image gallery

- [ ] Verified implementation

**Objective:** Implement recipe detail and responsive image gallery.

**Dependencies:** M4.03

**Scope:** Single detail page, source/audit metadata, gallery swipe/thumbs/full view, ingredients and steps side by side on desktop; history and rating slots.

**Acceptance criteria:** Images authorized; no-image fallback; mobile and desktop layout works; shared recipe fields visible.

**Verification:** Browser and endpoint tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — REC-001, REC-002, REC-003, REC-005, UX-013; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M4.05 — Implement serving adjustment and quantity formatting

- [ ] Verified implementation

**Objective:** Implement serving adjustment and quantity formatting.

**Dependencies:** M4.04, M3.03

**Scope:** Plus/minus selector, scaling and Danish formatting; shared logic for Cooking Mode.

**Acceptance criteria:** Numeric quantities scale correctly without saved recipe mutation; approved rounding and nonnumeric behavior.

**Verification:** Boundary unit and component tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — ING-004, COOK-005; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M4.06 — Implement individual ratings and shared average

- [ ] Verified implementation

**Objective:** Implement individual ratings and shared average.

**Dependencies:** M4.04, M2.06

**Scope:** RatingScore, persistence, handlers, half-star UI and update/remove own rating; connect shared summary projections.

**Acceptance criteria:** 1–5 in half steps; one rating per user/recipe; partner cannot modify; average only when both rated.

**Verification:** Unit, SQL constraint/ownership, component and E2E tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — RATE-001, RATE-002, RATE-003, RATE-004, AUTH-005; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M4.07 — Implement shared and private recipe notes

- [ ] Verified implementation

**Objective:** Implement shared and private recipe notes.

**Dependencies:** M4.04, M2.06

**Scope:** Notes aggregate, owner-only private queries and mutations, shared/private tabs, clear visibility labels.

**Acceptance criteria:** Both users edit shared notes; other user's private note cannot be fetched or altered by ID; no private data in shared DTOs.

**Verification:** Negative integration and E2E two-user tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — REC-006, AUTH-005, SEC-003; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M4.08 — Implement optimistic concurrency feedback and edit recovery

- [ ] Verified implementation

**Objective:** Implement optimistic concurrency feedback and edit recovery.

**Dependencies:** M4.05, M4.06, M4.07

**Scope:** Conflict dialog, preserve unsaved input where feasible, explicit reload/reapply against latest token; no blind overwrite.

**Acceptance criteria:** Two simultaneous edits surface conflict, latest version available, input not silently discarded.

**Verification:** Real SQL concurrency and Playwright conflict/reconnect tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — REC-010, UX-011; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

**M4 gate:** [ ] Owner approval pending (record evidence and approval here).

## M5 — Recipe Discovery

**Outcome:** Ingredient-based and filter-only discovery with random inspiration.  
**Release:** 0.3.0 candidate.  
**Progress:** 9 planned tasks.

### M5.01 — Implement shared pantry staple management

- [ ] Verified implementation

**Objective:** Implement shared pantry staple management.

**Dependencies:** M3.01, M2.10

**Scope:** Shared pantry CRUD, canonical ingredient uniqueness and per-search opt-out; protect referenced ingredients.

**Acceptance criteria:** Both users edit shared list; opt-out never changes saved pantry; duplicates rejected.

**Verification:** SQL and component tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — MATCH-002; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M5.02 — Implement ingredient matching and synonym resolution

- [ ] Verified implementation

**Objective:** Implement ingredient matching and synonym resolution.

**Dependencies:** M5.01, M3.05

**Scope:** Resolve open matching rules with owner; deterministic distinct canonical required IDs, optional exclusion and available union; must-use/exclude semantics.

**Acceptance criteria:** Approved rules covered for duplicate IDs, optional-only recipes, synonyms, pantry and conflicts; presence not quantity.

**Verification:** Table-driven domain/application unit tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — MATCH-003, MATCH-004, MATCH-006, MATCH-007; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M5.03 — Implement discovery query and sorting

- [ ] Verified implementation

**Objective:** Implement discovery query and sorting.

**Dependencies:** M5.02, M3.12, M4.06

**Scope:** SQL-backed query with match %, missing count, stable order, paging and rating/time sorting; no IQueryable leaks.

**Acceptance criteria:** Published only; exact approved match and tie rules; no hidden quantity matching; query handles capacity.

**Verification:** Real SQL query tests and query-plan inspection.

**Documentation:** [Requirements](REQUIREMENTS.md) — MATCH-004, MATCH-008, MATCH-011, NFR-003; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M5.04 — Implement ingredient autocomplete and selection chips

- [ ] Verified implementation

**Objective:** Implement ingredient autocomplete and selection chips.

**Dependencies:** M5.03

**Scope:** One page, canonical autocomplete, removable chips, clear, pantry toggle, debounce/cancel and URL filters where appropriate.

**Acceptance criteria:** No permanent inventory; duplicate synonyms collapse; stale results cannot overwrite current query.

**Verification:** Component and browser tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — MATCH-001, MATCH-002, UX-013; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M5.05 — Implement match result cards and ingredient breakdown

- [ ] Verified implementation

**Objective:** Implement match result cards and ingredient breakdown.

**Dependencies:** M5.04

**Scope:** Horizontal cards, match percentage/bar/count, direct missing list, expandable matched/missing ingredients and optional distinction.

**Acceptance criteria:** Counts and displayed lists agree with approved rule; color not sole cue; no misleading score when not applicable.

**Verification:** Component and accessibility tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — MATCH-004, UX-010; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M5.06 — Implement advanced filters and active filter chips

- [ ] Verified implementation

**Objective:** Implement advanced filters and active filter chips.

**Dependencies:** M5.05, M6.10

**Scope:** Grouped filters, mobile bottom sheet/desktop panel, time, min/max match, own/partner/average ratings, six dimensions/tags, must-use/exclude and history.

**Acceptance criteria:** Filters combine correctly; active chips removable; missing ratings excluded by minimum; history criteria work; reset clears filters.

**Verification:** SQL combinatorial cases and browser filter tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — MATCH-005, MATCH-007, MATCH-010, HIST-010; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M5.07 — Implement discovery without selected ingredients

- [ ] Verified implementation

**Objective:** Implement discovery without selected ingredients.

**Dependencies:** M5.06

**Scope:** Support filter-only browsing, no pantry-only implicit restriction; resolve explicit match filter and no-score display behavior with owner.

**Acceptance criteria:** No ingredients required for category/history/time/random; no hidden match exclusion; clear empty state.

**Verification:** SQL and browser tests for empty selection and pantry toggles.

**Documentation:** [Requirements](REQUIREMENTS.md) — MATCH-013; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M5.08 — Implement random recipe selection without immediate repetition

- [ ] Verified implementation

**Objective:** Implement random recipe selection without immediate repetition.

**Dependencies:** M5.07

**Scope:** Reusable random query over all eligible filtered records, not current page; previous suggestion temporary per flow, independent home flow.

**Acceptance criteria:** No repeat when alternative exists; singleton may repeat; empty returns clear state; never excluded or deleted.

**Verification:** Deterministic random test seam; SQL eligibility and UI tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — MATCH-009, MATCH-015; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M5.09 — Verify discovery correctness and performance

- [ ] Verified implementation

**Objective:** Verify discovery correctness and performance.

**Dependencies:** M5.08, M3.02

**Scope:** Cross-check real SQL with deterministic oracle on synthetic capacity; test all filters and random across pages, query cancellation.

**Acceptance criteria:** Results agree with approved rules; no draft/trash leaks; measured latency and bottlenecks recorded.

**Verification:** Integration load/correctness and central E2E tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — NFR-003, NFR-004, MATCH-011; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

**M5 gate:** [ ] Owner approval pending (record evidence and approval here).

## M6 — Cooking Experience

**Outcome:** Complete cooking session, history and statistics.  
**Release:** 0.4.0 candidate; some tasks execute early as listed below.  
**Progress:** 12 planned tasks.

### M6.01 — Implement cooking history domain and persistence

- [ ] Verified implementation

**Objective:** Implement cooking history domain and persistence.

**Dependencies:** M3.12, M2.06

**Scope:** History aggregate, DateOnly, recording user, cooks, optional comment/duration, approved date/timezone and estimate snapshot decision; CRUD handlers.

**Acceptance criteria:** Shared access; positive cooks/duration; historical dates/default today; deleted recipes hidden; first/last/count projections available.

**Verification:** Domain and SQL CRUD/authorization tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — HIST-001, HIST-002, HIST-003, HIST-004, HIST-005, HIST-009; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M6.02 — Implement cooking history registration and editing

- [ ] Verified implementation

**Objective:** Implement cooking history registration and editing.

**Dependencies:** M6.01, M4.04

**Scope:** Reusable history form on recipe and later Cooking Mode; date, cooks, optional duration/comment; both edit/delete.

**Acceptance criteria:** Valid entries saved explicitly; invalid values rejected; no accidental duplicate submission; both users edit/delete.

**Verification:** Component and two-user integration/E2E tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — HIST-003, HIST-004, HIST-005; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M6.03 — Implement recipe history summaries and duration deviation rules

- [ ] Verified implementation

**Objective:** Implement recipe history summaries and duration deviation rules.

**Dependencies:** M6.01

**Scope:** Read projections for count/first/last and duration grouped by cooks; approved snapshot/alert rule; single cook absolute thresholds with direction.

**Acceptance criteria:** ≤10% green, >10–25% warning, >25% error; multiple cooks/no duration neutral; estimate never auto-updated; missing durations excluded.

**Verification:** Unit boundary and SQL aggregate tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — HIST-006, HIST-007, HIST-008, STAT-001, STAT-002, STAT-003; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M6.04 — Implement Cooking Mode and serving state

- [ ] Verified implementation

**Objective:** Implement Cooking Mode and serving state.

**Dependencies:** M6.02, M4.05

**Scope:** Focused protected route without normal nav, recipe-specific temporary state and shared serving selector.

**Acceptance criteria:** Enter/exit safely; serving adjustment shared with ingredient rendering; no saved recipe mutation.

**Verification:** Component/browser tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — COOK-001, COOK-005; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M6.05 — Implement ingredient and instruction checklists

- [ ] Verified implementation

**Objective:** Implement ingredient and instruction checklists.

**Dependencies:** M6.04

**Scope:** Check/uncheck ingredients and steps, preserve ordering and show progress with noncolor cues.

**Acceptance criteria:** Checklist state survives tab changes; checked rows remain visible; keyboard/touch works.

**Verification:** bUnit and E2E checks.

**Documentation:** [Requirements](REQUIREMENTS.md) — COOK-003, UX-010; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M6.06 — Implement step navigation and all-steps mode

- [ ] Verified implementation

**Objective:** Implement step navigation and all-steps mode.

**Dependencies:** M6.05

**Scope:** One step default, previous/next, all-steps toggle, next marks current complete and manual override.

**Acceptance criteria:** Correct bounds; no automatic registration; switching modes preserves progress.

**Verification:** Component and browser tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — COOK-002, COOK-003; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M6.07 — Implement responsive cooking layout and text sizing

- [ ] Verified implementation

**Objective:** Implement responsive cooking layout and text sizing.

**Dependencies:** M6.06

**Scope:** Mobile ingredients/instructions tabs; tablet/desktop side by side; large type and adjustable size; large targets.

**Acceptance criteria:** Readable at supported sizes and zoom, no clipping or inaccessible controls.

**Verification:** Responsive and keyboard E2E tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — COOK-001, COOK-006, UX-001, UX-010; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M6.08 — Implement Wake Lock and temporary session restoration

- [ ] Verified implementation

**Objective:** Implement Wake Lock and temporary session restoration.

**Dependencies:** M6.07

**Scope:** Request/release wake lock with opt-out and visibility handling; minimal session state only; no private content cached.

**Acceptance criteria:** Unsupported browser gracefully degrades; release on exit; reload/reconnect best effort without offline claims; state scoped to user/recipe.

**Verification:** Browser tests with mocked capability and real-device manual check.

**Documentation:** [Requirements](REQUIREMENTS.md) — COOK-004, COOK-006, COOK-008, SEC-009; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M6.09 — Implement optional cooking completion registration and rating shortcut

- [ ] Verified implementation

**Objective:** Implement optional cooking completion registration and rating shortcut.

**Dependencies:** M6.08, M4.06, M6.02

**Scope:** Offer reuse of history form and separate rating shortcut; skip and return; clear completed state.

**Acceptance criteria:** No write until confirmation; duration optional/manual; skip writes nothing; rating remains optional.

**Verification:** E2E completion/skip/rating tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — COOK-007; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M6.10 — Implement historical recipe filtering and oldest-cooked sorting

- [ ] Verified implementation

**Objective:** Implement historical recipe filtering and oldest-cooked sorting.

**Dependencies:** M6.03, M5.03

**Scope:** Resolve boundary, never-prepared ordering and inclusion policy; history predicates and stable oldest sort; selectable recent period.

**Acceptance criteria:** Never-prepared is zero history, not missing rating; 90-day shortcut predicate consistent; deleted history changes update results.

**Verification:** SQL boundary and sort tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — MATCH-010, MATCH-014, HIST-009, HIST-010; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M6.11 — Implement shared cooking history page

- [ ] Verified implementation

**Objective:** Implement shared cooking history page.

**Dependencies:** M6.09, M6.10

**Scope:** Reverse chronological grouped diary, date/recipe/cook filters, edit/delete and deviation indicators.

**Acceptance criteria:** Both users see shared entries; filters and editing work; direction and neutral status explicit.

**Verification:** Browser and SQL history tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — HIST-001, HIST-004, HIST-007, UX-008; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M6.12 — Implement statistics and cooking duration grouping

- [ ] Verified implementation

**Objective:** Implement statistics and cooking duration grouping.

**Dependencies:** M6.11, M4.06

**Scope:** Counts, first/last, most cooked, best rated, untried and per-cook duration summaries, accessible charts/tables.

**Acceptance criteria:** No missing durations in averages; no single-rating shared average; deleted recipes excluded; empty data handled.

**Verification:** SQL aggregate and component tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — STAT-001, STAT-002, STAT-003, REC-009; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

**M6 gate:** [ ] Owner approval pending (record evidence and approval here).

## M7 — Home & Settings

**Outcome:** Integrated inspiration, account and preference experience.  
**Release:** Optional internal release if owner requests.  
**Progress:** 8 planned tasks.

### M7.01 — Implement home page structure and discovery shortcut

- [ ] Verified implementation

**Objective:** Implement home page structure and discovery shortcut.

**Dependencies:** M6.12, M5.09

**Scope:** Approved section order, responsive home layout, primary discovery shortcut and loading states.

**Acceptance criteria:** Home accessible in both themes and routes to discovery; no empty placeholder pretending feature exists.

**Verification:** Component and browser tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — UX-009, UX-013; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M7.02 — Implement unfiltered random recipe inspiration

- [ ] Verified implementation

**Objective:** Implement unfiltered random recipe inspiration.

**Dependencies:** M7.01, M5.08

**Scope:** Home Overrask mig independent of search state, all published recipes, separate previous suggestion.

**Acceptance criteria:** No ingredients needed; no immediate repeat if alternatives; draft/trash excluded; empty handled.

**Verification:** SQL and browser random tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — UX-012, MATCH-015; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M7.03 — Implement newest and highest-rated recipe sections

- [ ] Verified implementation

**Objective:** Implement newest and highest-rated recipe sections.

**Dependencies:** M7.02, M4.06

**Scope:** Use shared cards and queries; show latest and best shared averages, links to corresponding collection views.

**Acceptance criteria:** Correct sort and eligibility; one rating not treated as average; empty section handled.

**Verification:** SQL/component tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — UX-009, RATE-004; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M7.04 — Implement untried and not-recently-cooked shortcuts

- [ ] Verified implementation

**Objective:** Implement untried and not-recently-cooked shortcuts.

**Dependencies:** M7.03, M6.10

**Scope:** Home inspiration links open discovery with no ingredients and preselected history filters; 90 days default for old recipes.

**Acceptance criteria:** Untried and 90-day links match actual history predicates; filters editable after navigation.

**Verification:** E2E navigation and boundary tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — UX-009, HIST-009, HIST-010; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M7.05 — Implement home statistics and attention section

- [ ] Verified implementation

**Objective:** Implement home statistics and attention section.

**Dependencies:** M7.04, M6.12

**Scope:** General counts, drafts and significant duration deviations; hide attention if none; link to relevant records.

**Acceptance criteria:** Correct counts and approved alert aggregation; no automatic time change; no deleted recipes.

**Verification:** SQL/component tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — UX-009, STAT-003, HIST-008; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M7.06 — Implement profile and linked login settings

- [ ] Verified implementation

**Objective:** Implement profile and linked login settings.

**Dependencies:** M7.05, M2.05

**Scope:** Display name, provider list, secure link/unlink, sign-out and session handling; group profile/login settings.

**Acceptance criteria:** Fresh auth required for linking; last provider cannot be removed; no other user's settings exposed.

**Verification:** Integration and approved provider manual smoke.

**Documentation:** [Requirements](REQUIREMENTS.md) — AUTH-005, AUTH-007, SEC-002; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M7.07 — Implement appearance and preference settings

- [ ] Verified implementation

**Objective:** Implement appearance and preference settings.

**Dependencies:** M7.06, M2.08

**Scope:** Light/dark/system preference and nonsensitive view preferences; local storage only for approved settings.

**Acceptance criteria:** Theme persisted, system follows changes; no private content or tokens in permanent storage.

**Verification:** Browser theme and storage inspection.

**Documentation:** [Requirements](REQUIREMENTS.md) — UX-003, SEC-009; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M7.08 — Implement data management and export navigation

- [ ] Verified implementation

**Objective:** Implement data management and export navigation.

**Dependencies:** M7.07

**Scope:** Grouped settings for data/export; link to trash and implemented exports; feature availability truthful until M8.

**Acceptance criteria:** Navigation reaches available authorized operations; unavailable features not presented as functional.

**Verification:** Component and browser navigation tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — UX-008, UX-013; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

**M7 gate:** [ ] Owner approval pending (record evidence and approval here).

## M8 — Export & Recovery

**Outcome:** Data portability and safe lifecycle management.  
**Release:** 0.9.0 feature-complete candidate.  
**Progress:** 9 planned tasks.

### M8.01 — Implement recipe print layout

- [ ] Verified implementation

**Objective:** Implement recipe print layout.

**Dependencies:** M4.04, M4.07

**Scope:** Print-only clean layout, servings and instructions, no app navigation; resolve note visibility policy.

**Acceptance criteria:** Print preview readable; no other user's private notes or credentials.

**Verification:** Browser print/media review and privacy tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — EXP-002, EXP-006; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M8.02 — Implement individual recipe PDF export

- [ ] Verified implementation

**Objective:** Implement individual recipe PDF export.

**Dependencies:** M8.01, M1.03

**Scope:** Authorized PDF endpoint with approved QuestPDF adapter, bounded resource usage and localized recipe data.

**Acceptance criteria:** Valid PDF with Danish text and recipe content; unauthorized requests denied; no other private notes.

**Verification:** PDF fixture and endpoint tests; Linux render inspection.

**Documentation:** [Requirements](REQUIREMENTS.md) — EXP-001, EXP-006; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M8.03 — Implement recipe sharing as text

- [ ] Verified implementation

**Objective:** Implement recipe sharing as text.

**Dependencies:** M8.01

**Scope:** Generate plain text copy/share with approved note scope; no public links or automatic external transmission.

**Acceptance criteria:** Text includes intended recipe fields, not private partner data; works with copy fallback.

**Verification:** Unit and browser copy tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — EXP-005, EXP-006; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M8.04 — Implement JSON export

- [ ] Verified implementation

**Objective:** Implement JSON export.

**Dependencies:** M4.08

**Scope:** Resolve export schema/scope for drafts, trash, notes and nonrecipe records; authorized streaming JSON with version metadata.

**Acceptance criteria:** All in-scope recipes exported validly; excludes credentials and other private notes; no full-backup claim.

**Verification:** Serialization, endpoint and two-user privacy tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — EXP-003, EXP-006, NFR-009; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M8.05 — Implement ZIP export including recipe images

- [ ] Verified implementation

**Objective:** Implement ZIP export including recipe images.

**Dependencies:** M8.04, M3.11

**Scope:** Approved JSON plus referenced private images, safe ZIP entry names, bounded streaming and error handling.

**Acceptance criteria:** All referenced exported images present; no path traversal; unauthorized access denied; resource use bounded.

**Verification:** ZIP integrity, storage failure and authorization integration tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — EXP-004, EXP-006; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M8.06 — Implement recipe trash and restoration

- [ ] Verified implementation

**Objective:** Implement recipe trash and restoration.

**Dependencies:** M3.12, M4.08, M6.01

**Scope:** Trash view and restore prior draft/published state with dependent images/history/ratings/notes; enforce deadline server-side.

**Acceptance criteria:** Restore before 30 days, deny at/after approved boundary; both users allowed; private notes remain private.

**Verification:** SQL lifecycle and two-user browser tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — REC-007, REC-009; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M8.07 — Implement permanent deletion and retention rules

- [ ] Verified implementation

**Objective:** Implement permanent deletion and retention rules.

**Dependencies:** M8.06

**Scope:** Explicit confirmed permanent delete, dependent SQL records and blob cleanup with idempotent compensation; expiry cannot restore.

**Acceptance criteria:** All active dependent records removed; retry handles partial failures; platform retention explained; no orphan exposed.

**Verification:** SQL/storage integration with injected failures and boundary tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — REC-008, NFR-011; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M8.08 — Implement opportunistic maintenance and orphan cleanup

- [ ] Verified implementation

**Objective:** Implement opportunistic maintenance and orphan cleanup.

**Dependencies:** M8.07, M2.04

**Scope:** Bounded active-app maintenance for expired trash, orphan blobs, expired invites and temporary uploads; avoid idle polling.

**Acceptance criteria:** Retry safe, concurrent execution guarded, cleanup eventually runs during activity; no SQL keepalive; restore deadline independent.

**Verification:** Fake TimeProvider and SQL/storage failure/retry tests.

**Documentation:** [Requirements](REQUIREMENTS.md) — NFR-011, REC-008, NFR-002; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M8.09 — Document backup, restore and recovery procedures

- [ ] Verified implementation

**Objective:** Document backup, restore and recovery procedures.

**Dependencies:** M8.05, M8.08, M1.09

**Scope:** Verify current platform backup retention, SQL/blob reconciliation and manual export limitations; rehearse recovery with synthetic data under approval.

**Acceptance criteria:** Document exact recovery steps, separate SQL/blob restoration, no claim of full import; evidence or blocker recorded.

**Verification:** Approved recovery rehearsal and documentation review.

**Documentation:** [Requirements](REQUIREMENTS.md) — NFR-009, NFR-010; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

**M8 gate:** [ ] Owner approval pending (record evidence and approval here).

## M9 — Production Readiness

**Outcome:** Verified and owner-approved stable release.  
**Release:** 1.0.0 only after all gates pass.  
**Progress:** 12 planned tasks.

### M9.01 — Complete production Bicep configuration and budget safeguards

- [ ] Verified implementation

**Objective:** Complete production Bicep configuration and budget safeguards.

**Dependencies:** M1.09, M8.09

**Scope:** Finalize approved Linux F1, SQL free with pause at monthly allowance exhaustion, storage/Key Vault/MI, resource locks, tags, budget 50/80/100%, minimal logging; validate/what-if.

**Acceptance criteria:** IaC idempotent; no secrets; least privilege; cost evidence reviewed; no provisioning without explicit approval.

**Verification:** Bicep validation/what-if and owner resource review.

**Documentation:** [Requirements](REQUIREMENTS.md) — NFR-001, NFR-002, NFR-005, SEC-010; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M9.02 — Complete release, infrastructure and production deployment workflows

- [ ] Verified implementation

**Objective:** Complete release, infrastructure and production deployment workflows.

**Dependencies:** M9.01, M1.08, M0.08

**Scope:** Separate release/deploy/infra workflows; build once, immutable verified artifact, migration bundle and SQL review, manual dispatch + protected environment, concurrency, SHA pins and OIDC.

**Acceptance criteria:** No untrusted PR access; no runtime migrations; failed migration blocks deploy; liveness smoke; release artifact retained separately.

**Verification:** Workflow review and approved synthetic release rehearsal.

**Documentation:** [Requirements](REQUIREMENTS.md) — NFR-006, SEC-005, SEC-010; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M9.03 — Complete PWA manifest, app icons and static asset caching

- [ ] Verified implementation

**Objective:** Complete PWA manifest, app icons and static asset caching.

**Dependencies:** M7.08, M2.09

**Scope:** Finalize cookbook icon, manifest and supported install behavior; static-only service worker, no private data offline.

**Acceptance criteria:** Install on supported devices; no authenticated pages/images/API responses cached; offline limitation clear.

**Verification:** Browser cache inspection and physical-device install checks.

**Documentation:** [Requirements](REQUIREMENTS.md) — UX-006, SEC-009; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M9.04 — Verify end-to-end authorization and privacy

- [ ] Verified implementation

**Objective:** Verify end-to-end authorization and privacy.

**Dependencies:** M9.02, M9.03

**Scope:** Review all pages/endpoints, notes, exports, blobs, uploads, identity/deactivation, CSRF, logs and public Git history.

**Acceptance criteria:** All negative access cases pass; no real user data/secrets in repo/logs/artifacts; no unresolved critical issues.

**Verification:** Security regression suite, secret scan and manual review.

**Documentation:** [Requirements](REQUIREMENTS.md) — SEC-001, SEC-002, SEC-003, SEC-004, SEC-005, SEC-006, SEC-007, SEC-009, SEC-010; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M9.05 — Verify WCAG 2.2 AA accessibility targets

- [ ] Verified implementation

**Objective:** Verify WCAG 2.2 AA accessibility targets.

**Dependencies:** M9.03, M8.02

**Scope:** Audit central flows in both themes, contrast, keyboard, labels, focus, touch targets, zoom, reduced motion and noncolor cues.

**Acceptance criteria:** Document results and remediate failures; no unsupported blanket conformance claim.

**Verification:** Automated checks plus manual keyboard/screen-reader review.

**Documentation:** [Requirements](REQUIREMENTS.md) — UX-010, UX-013; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M9.06 — Verify mobile, tablet, desktop and theme compatibility

- [ ] Verified implementation

**Objective:** Verify mobile, tablet, desktop and theme compatibility.

**Dependencies:** M9.05

**Scope:** Chromium and WebKit release suite plus physical mobile PWA, upload, Wake Lock, reconnect and layout tests.

**Acceptance criteria:** Central workflows pass supported environments; limitations recorded and accepted by owner.

**Verification:** Playwright and real-device checklist.

**Documentation:** [Requirements](REQUIREMENTS.md) — UX-001, UX-003, UX-006, COOK-004, COOK-008; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M9.07 — Verify realistic data volume and performance targets

- [ ] Verified implementation

**Objective:** Verify realistic data volume and performance targets.

**Dependencies:** M9.06, M5.09

**Scope:** Agree warm-search measurement protocol; seed synthetic 1000 recipes/3000 ingredients and up to 10 images; measure two circuits, discovery, uploads/export memory and SQL cost.

**Acceptance criteria:** Ordinary warm search meets under 2s target under approved protocol; cold startup separate; limits and bottlenecks documented.

**Verification:** Repeatable load script and approved Azure measurements.

**Documentation:** [Requirements](REQUIREMENTS.md) — NFR-003, NFR-004, NFR-001, NFR-002; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M9.08 — Complete dependency, license and security review

- [ ] Verified implementation

**Objective:** Complete dependency, license and security review.

**Dependencies:** M9.07, M9.04

**Scope:** Review lockfiles, NuGet audit, CodeQL, native dependencies, fonts, Magick.NET/QuestPDF eligibility, third-party notices and Renovate.

**Acceptance criteria:** No unapproved license or unresolved critical vulnerability; owner decides exceptions; no blanket suppressions.

**Verification:** Audit output and license inventory review.

**Documentation:** [Requirements](REQUIREMENTS.md) — SEC-008, NFR-007; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M9.09 — Verify deployment, migration and rollback procedures

- [ ] Verified implementation

**Objective:** Verify deployment, migration and rollback procedures.

**Dependencies:** M9.08, M9.02

**Scope:** Rehearse release migration, app redeploy previous compatible artifact, separate DB recovery decision; verify liveness and logs.

**Acceptance criteria:** Same artifact promoted; no automatic DB rollback; failure stops deploy; documented downtime and recovery limitations.

**Verification:** Approved synthetic rehearsal, SQL review and rollback evidence.

**Documentation:** [Requirements](REQUIREMENTS.md) — NFR-006, NFR-008, NFR-010; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M9.10 — Complete operational and user documentation

- [ ] Verified implementation

**Objective:** Complete operational and user documentation.

**Dependencies:** M9.09

**Scope:** Update README, setup, account enrollment, release/rollback, backup, cost and troubleshooting guides; align all approved docs.

**Acceptance criteria:** Clean clone instructions verified; no credentials; known limitations and requirement traceability current.

**Verification:** Independent documentation walkthrough.

**Documentation:** [Requirements](REQUIREMENTS.md) — NFR-005, NFR-010, NFR-008; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M9.11 — Create version 1.0.0 release candidate

- [ ] Verified implementation

**Objective:** Create version 1.0.0 release candidate.

**Dependencies:** M9.10

**Scope:** Owner-authorized manual SemVer release candidate; immutable publish artifact and bundle; Chromium/WebKit, full CI and release notes.

**Acceptance criteria:** All mandatory tasks verified except final acceptance; checks pass; artifact provenance recorded; no automatic production deploy.

**Verification:** Release evidence and artifact checksum review.

**Documentation:** [Requirements](REQUIREMENTS.md) — NFR-006, NFR-007; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

### M9.12 — Perform acceptance testing and approved production release

- [ ] Verified implementation

**Objective:** Perform acceptance testing and approved production release.

**Dependencies:** M9.11

**Scope:** Review every requirement, outstanding risks and budget; owner approves release and protected deployment; run post-deploy liveness and authenticated smoke with authorized users.

**Acceptance criteria:** Owner signs off; 1.0.0 deploys same verified artifact (or verified final release artifact if RC differs); no unapproved spend; rollback available.

**Verification:** Full acceptance matrix, deployment evidence and owner confirmation.

**Documentation:** [Requirements](REQUIREMENTS.md) — NFR-006, NFR-001, NFR-007; [Architecture](ARCHITECTURE.md); [Design](DESIGN.md) where UI is affected; [Agent instructions](../AGENTS.md).

**Evidence:** Pending.

**M9 gate:** [ ] Owner approval pending (record evidence and approval here).

## 4. Future scope — no implementation commitment

Deferred or excluded: automated recipe import (websites, text, documents, images or AI), ingredient substitutions, permanent pantry inventory or quantity matching, offline private data, public recipe links, multiple households, public registration, complete application backup/import, timers and stopwatch, favorites, nutrition and difficulty fields, full revision history and dedicated staging. Do not implement any of these without a separately approved scope change.

## 5. Requirement traceability

Every requirement ID in the synchronized requirements baseline is mapped below to at least one task. Mapping establishes planned coverage, not implementation evidence. At M9.12 verify the full requirement text and acceptance criteria, not merely the presence of the ID. Architecture-only and design-only rules remain binding even where no separate requirement ID exists.

| Requirement | Planned tasks |
|---|---|
| AUTH-001 | M1.06, M2.03, M2.04, M2.06 |
| AUTH-002 | M1.06, M2.05 |
| AUTH-003 | M2.03, M2.06 |
| AUTH-004 | M2.03, M2.06 |
| AUTH-005 | M2.03, M2.06, M4.06, M4.07, M7.06 |
| AUTH-006 | M2.03, M2.04 |
| AUTH-007 | M1.06, M2.03, M2.05, M7.06 |
| REC-001 | M3.06, M3.07, M3.12, M4.04 |
| REC-002 | M3.05, M3.07, M4.04 |
| REC-003 | M3.05, M3.07, M3.11, M4.04 |
| REC-004 | M3.05, M3.09 |
| REC-005 | M2.02, M3.06, M4.04 |
| REC-006 | M4.07 |
| REC-007 | M3.12, M8.06 |
| REC-008 | M8.07, M8.08 |
| REC-009 | M3.06, M3.12, M4.01, M6.12, M8.06 |
| REC-010 | M3.06, M4.08 |
| REC-011 | M3.05 |
| REC-012 | M3.05, M3.07 |
| ING-001 | M3.01, M3.02 |
| ING-002 | M3.01, M3.02 |
| ING-003 | M3.03 |
| ING-004 | M3.03, M4.05 |
| ING-005 | M3.05, M3.08 |
| ING-006 | M3.05, M3.08 |
| CAT-001 | M3.04 |
| CAT-002 | M3.04 |
| MATCH-001 | M5.04 |
| MATCH-002 | M5.01, M5.04 |
| MATCH-003 | M5.02 |
| MATCH-004 | M5.02, M5.03, M5.05 |
| MATCH-005 | M5.06 |
| MATCH-006 | M5.02 |
| MATCH-007 | M5.02, M5.06 |
| MATCH-008 | M5.03 |
| MATCH-009 | M5.08 |
| MATCH-010 | M5.06, M6.10 |
| MATCH-011 | M3.09, M4.01, M5.03, M5.09 |
| MATCH-012 | M4.02 |
| MATCH-013 | M5.07 |
| MATCH-014 | M6.10 |
| MATCH-015 | M5.08, M7.02 |
| RATE-001 | M4.06 |
| RATE-002 | M4.06 |
| RATE-003 | M4.06 |
| RATE-004 | M4.06, M7.03 |
| HIST-001 | M6.01, M6.11 |
| HIST-002 | M6.01 |
| HIST-003 | M6.01, M6.02 |
| HIST-004 | M6.01, M6.02, M6.11 |
| HIST-005 | M6.01, M6.02 |
| HIST-006 | M6.03 |
| HIST-007 | M6.03, M6.11 |
| HIST-008 | M6.03, M7.05 |
| HIST-009 | M6.01, M6.10, M7.04 |
| HIST-010 | M5.06, M6.10, M7.04 |
| STAT-001 | M4.03, M6.03, M6.12 |
| STAT-002 | M6.03, M6.12 |
| STAT-003 | M6.03, M6.12, M7.05 |
| IMG-001 | M3.11 |
| IMG-002 | M1.02, M3.10 |
| IMG-003 | M1.02, M3.10 |
| IMG-004 | M3.11 |
| IMG-005 | M1.07, M3.10 |
| IMG-006 | M1.02, M3.10 |
| EXP-001 | M1.03, M8.02 |
| EXP-002 | M8.01 |
| EXP-003 | M8.04 |
| EXP-004 | M8.05 |
| EXP-005 | M8.03 |
| EXP-006 | M8.01, M8.02, M8.03, M8.04, M8.05 |
| UX-001 | M2.09, M6.07, M9.06 |
| UX-002 | M2.08 |
| UX-003 | M2.08, M7.07, M9.06 |
| UX-004 | M2.08 |
| UX-005 | M4.01, M4.03 |
| UX-006 | M9.03, M9.06 |
| UX-007 | M0.02, M2.08 |
| UX-008 | M2.09, M6.11, M7.08 |
| UX-009 | M7.01, M7.03, M7.04, M7.05 |
| UX-010 | M2.09, M3.08, M5.05, M6.05, M6.07, M9.05 |
| UX-011 | M2.10, M4.02, M4.08 |
| UX-012 | M7.02 |
| UX-013 | M2.08, M2.09, M3.07, M4.03, M4.04, M5.04, M7.01, M7.08, M9.05 |
| COOK-001 | M6.04, M6.07 |
| COOK-002 | M6.06 |
| COOK-003 | M6.05, M6.06 |
| COOK-004 | M6.08, M9.06 |
| COOK-005 | M4.05, M6.04 |
| COOK-006 | M6.07, M6.08 |
| COOK-007 | M6.09 |
| COOK-008 | M6.08, M9.06 |
| SEC-001 | M0.01, M0.08, M9.04 |
| SEC-002 | M2.06, M2.07, M7.06, M9.04 |
| SEC-003 | M1.07, M2.06, M3.10, M3.12, M4.07, M9.04 |
| SEC-004 | M1.05, M2.05, M9.04 |
| SEC-005 | M0.07, M2.10, M9.02, M9.04 |
| SEC-006 | M0.01, M0.05, M2.07, M9.04 |
| SEC-007 | M2.06, M3.10, M9.04 |
| SEC-008 | M0.03, M0.07, M0.08, M1.03, M9.08 |
| SEC-009 | M6.08, M7.07, M9.03, M9.04 |
| SEC-010 | M0.06, M1.05, M1.07, M1.08, M2.04, M2.05, M9.01, M9.02, M9.04 |
| NFR-001 | M1.04, M1.05, M1.09, M9.01, M9.07, M9.12 |
| NFR-002 | M1.04, M1.05, M1.09, M8.08, M9.01, M9.07 |
| NFR-003 | M1.09, M5.03, M5.09, M9.07 |
| NFR-004 | M5.09, M9.07 |
| NFR-005 | M0.02, M0.06, M1.01, M1.04, M2.02, M9.01, M9.10 |
| NFR-006 | M0.03, M0.07, M0.08, M1.08, M9.02, M9.09, M9.11, M9.12 |
| NFR-007 | M0.05, M0.07, M9.08, M9.11, M9.12 |
| NFR-008 | M2.10, M9.09, M9.10 |
| NFR-009 | M1.04, M8.04, M8.09 |
| NFR-010 | M8.09, M9.09, M9.10 |
| NFR-011 | M8.07, M8.08 |

## 6. Open decisions and verification gates

The following are not resolved by assigning tasks. Confirm with the owner before implementing the affected behavior:

| Decision / risk | Resolve by |
|---|---|
| Actual Azure regional SKU availability, cost, F1 feasibility, SQL idle behavior and monthly allowance exhaustion | M1.04–M1.09 |
| HEIC native support, PDF licensing and Linux compatibility | M1.02–M1.03 |
| Unit catalog, rounding and nonnumeric quantities | M3.03 |
| Category values/cardinality and referenced category management | M3.04 |
| Ingredient normalization and merge conflict semantics | M3.01–M3.02 |
| Image upload/decode limits, formats and native resource budget | M3.10 |
| Canonical matching, optional-only recipes, must-use/exclusion precedence, rating null order | M5.02–M5.03 |
| No selected ingredients with explicit match filters; not-applicable score display | M5.07 |
| Recent-history cutoff, never-prepared ordering and inclusion | M6.10 |
| History timezone, estimate snapshot, recipe alert aggregation | M6.01–M6.03 |
| Export schema, inclusion of drafts/trash/notes and privacy | M8.01–M8.05 |
| Cleanup cadence, platform retention and restore reconciliation | M8.06–M8.09 |
| Warm search measurement protocol and supported browser/device checks | M5.09, M9.05–M9.07 |

## 7. Starting a task with Codex

```text
Read AGENTS.md and the relevant project documentation.
Implement task M0.01 from docs/ROADMAP.md only.
Check dependencies and the working tree first.
Follow the acceptance criteria and Definition of Done.
Run required verification, update the roadmap with actual evidence,
and create appropriate local Conventional Commits.
Do not push, create a pull request, merge, deploy, or provision resources
without my explicit approval. Stop after the task and report in English.
```

If M0.01 is already satisfied by the repository, verify it rather than recreating files. Never mark it complete merely because this document exists.
