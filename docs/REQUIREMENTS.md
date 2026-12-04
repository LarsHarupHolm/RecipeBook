# RecipeBook — Requirements Specification

Status: Approved requirements baseline, synchronized with architecture and design decisions, 3 December 2026

## 1. Vision and scope

RecipeBook is a private, shared recipe management application for two members of a single household. It enables recipe collection, ingredient-based discovery, individual ratings and shared cooking history. The source repository is public; application data and access are private. The provisional Danish product name is Opskriften; the technical name is RecipeBook. Source code, identifiers, comments and documentation are English. The initial UI is Danish.

The requirements describe the intended product, not the first implementation milestone. Architecture and delivery sequencing are separate decisions. The terms **shall** and **should** denote requirements and recommendations respectively. IDs are stable within this baseline; the earlier conversational IDs are superseded where needed.

## 2. Authentication and authorization

| ID | Requirement |
|---|---|
| AUTH-001 | Only two pre-approved users shall be authorized to access household data. Public self-registration shall not grant access. |
| AUTH-002 | Support multiple authentication providers; specific providers and account provisioning are architecture decisions. |
| AUTH-003 | Both users shall have equal permissions for shared resources. |
| AUTH-004 | All recipes shall belong to the single shared household. Multi-household support is out of scope. |
| AUTH-005 | Ratings and private notes shall belong to individual internal user profiles. |
| AUTH-006 | Authorized user identities shall be provisioned outside source control. |
| AUTH-007 | Multiple linked login identities shall resolve to the same internal profile when configured; account linking shall not rely on unverified email equality. |

Acceptance: An unknown authenticated user and an anonymous visitor cannot access household data or images. Both approved users can manage shared recipes, but neither can read or edit the other's private notes or change the other's ratings. Linked identities preserve the same user data.

## 3. Recipe management

| ID | Requirement |
|---|---|
| REC-001 | Users shall be able to manually create, view, edit and delete recipes. |
| REC-002 | A recipe shall support a title, short description, ingredient list, ordered instructions, serving count, preparation time, cooking time and total time. |
| REC-003 | A recipe shall support multiple images and optional source name and original URL, entered manually. |
| REC-004 | Recipes shall support incomplete drafts and explicit completion. Drafts shall not appear in recipe discovery. |
| REC-005 | Recipes shall record creation and modification timestamps, creator and last modifying user. |
| REC-006 | Both users shall be able to add shared notes and individual private notes. |
| REC-007 | Recipe deletion shall initially move a recipe to a recoverable trash area for 30 days. Both users can restore or explicitly permanently delete it. |
| REC-008 | Expired trash entries shall become permanently deleted, including dependent application records and images, subject to provider backup retention. |
| REC-009 | Deleted recipes shall not appear in ordinary lists, discovery or active-recipe statistics. |
| REC-010 | Concurrent edits shall use optimistic concurrency and warn users of conflicts rather than silently overwrite changes. |
| REC-011 | Full recipe revision history is not required. |
| REC-012 | Suggest preparation plus cooking time as total time, allowing manual override. Publication requires a title, positive servings and total duration, at least one ingredient and one instruction step. |

Acceptance: A draft can be saved incomplete, resumed and completed. A deleted recipe can be restored within the trash period with its associated data. An expired or explicitly permanently deleted recipe cannot be restored through the app. Simultaneous conflicting edits produce a clear conflict message. Publication minimum and independent total time are defined in REC-012.

## 4. Ingredients, units and categories

| ID | Requirement |
|---|---|
| ING-001 | Maintain a shared ingredient registry; both users can create ingredients. |
| ING-002 | Support multiple synonyms per canonical ingredient. Searches resolve synonyms to the canonical ingredient. |
| ING-003 | Recipe ingredient entries shall support quantities and predefined measurement units, not arbitrary unit text. |
| ING-004 | Ingredient quantities shall scale automatically with selected serving count, without changing the saved recipe. |
| ING-005 | Ingredients may be marked optional. |
| ING-006 | Recipes shall support named ingredient groups, such as sauce and marinade. |
| CAT-001 | Support predefined category dimensions: meal type, cuisine, dish type, diet type, main ingredient and cooking method. |
| CAT-002 | Support user-defined tags. |

Acceptance: Searching a synonym finds the same recipes as searching the canonical ingredient. Scaling a four-serving recipe to two halves numeric quantities. Optional ingredients and named groups remain visible. Exact unit catalog, category values/cardinality, rounding, quantity ranges and handling of nonnumeric amounts are to be defined; support for amounts such as “to taste” is recommended, not yet approved.

## 5. Recipe discovery

| ID | Requirement |
|---|---|
| MATCH-001 | Users shall select available ingredients for each search; no permanent inventory is required. |
| MATCH-002 | Maintain a shared editable pantry-staples list, automatically included in available ingredients, with a temporary per-search opt-out. |
| MATCH-003 | Match on presence of canonical ingredients, not available quantities. |
| MATCH-004 | Display matching and missing ingredients and match percentage. |
| MATCH-005 | Allow a maximum missing-ingredient count and minimum match percentage. |
| MATCH-006 | Optional ingredients shall not affect match percentage. |
| MATCH-007 | Support mandatory must-use ingredients and excluded ingredients. |
| MATCH-008 | Users shall choose sorting criteria. |
| MATCH-009 | Support random selection from the filtered result set. |
| MATCH-010 | Support combinable filters for maximum total time, own rating, other user's rating, average rating, all six category dimensions, custom tags, never prepared and not prepared recently. |
| MATCH-011 | Exclude drafts and deleted recipes. |
| MATCH-012 | Ordinary recipe search shall cover title, description, ingredients (including synonyms) and tags. |
| MATCH-013 | Discovery shall work without selected ingredients, using non-match filters without silently restricting results by pantry-only matching. |
| MATCH-014 | Support sorting by longest time since last preparation; exact ordering of never-prepared recipes remains open. |
| MATCH-015 | Both random-selection flows shall avoid immediately repeating their previous suggestion when another eligible recipe exists. Discovery draws from all filtered results, not just the current page. |

Proposed deterministic matching rule: available ingredients = selected ingredients union enabled pantry staples; required ingredients = distinct canonical IDs of nonoptional recipe ingredients. Match percentage = 100 × available required count / required count. Missing count = distinct required IDs not available. A repeated ingredient counts once; if required in any group, it is required overall. Proposed defaults: match percentage descending, then missing count ascending, then stable tie-breaker. Proposed must-use rule: all selected must-use IDs occur in the recipe; exclusion wins and applies even to optional ingredients. These details, zero-required-ingredient handling and rating-sort null placement require confirmation in architecture/business-rule refinement.

Acceptance: With seven of eight distinct required ingredients available (including staples), match is 87.5%; an absent optional ingredient does not change it. Filters operate together; random selection never returns an excluded recipe. With no selected ingredients, category/history/time filters and random selection remain usable. A singleton eligible set may repeat; an empty set yields no suggestion. Empty results show a useful message. A minimum rating filter excludes recipes lacking that rating; average rating exists only when both users rated it.

## 6. Ratings and cooking history

| ID | Requirement |
|---|---|
| RATE-001 | Ratings shall range from 1 to 5 stars in 0.5-star increments. |
| RATE-002 | Each user may have at most one rating per recipe and can update or remove their own rating. |
| RATE-003 | Both individual ratings shall be visible to both users. |
| RATE-004 | Display and use an arithmetic average only when both users have rated a recipe. |
| HIST-001 | Maintain shared cooking history with individual entries per preparation. |
| HIST-002 | Each entry shall record recipe, preparation date, recording user and number of people involved in cooking. |
| HIST-003 | Default preparation date to today and permit historical dates. |
| HIST-004 | Both users shall be able to edit and delete cooking entries. |
| HIST-005 | Support an optional shared comment and optional actual elapsed preparation duration. |
| HIST-006 | For single-person preparations with recorded duration, visually classify deviation from the recipe's estimated total duration. |
| HIST-007 | Preserve the direction of deviation (faster/slower), not only its magnitude. |
| HIST-008 | Never automatically alter the recipe estimate based on cooking history. |
| HIST-009 | Never-prepared means no cooking history entries exist. |
| HIST-010 | Support a user-selected recent-history period, such as 7, 14, 30 or 90 days. |
| STAT-001 | Show preparation count, first and last preparation dates, most prepared recipes, highest rated recipes and count of never-prepared recipes. |
| STAT-002 | Show actual-duration statistics grouped by number of cooks. Missing durations shall not contribute to duration averages. |
| STAT-003 | Highlight recipes with significant single-person duration deviations. |

### Duration classification

Compare actual elapsed total minutes with estimated total minutes, not active cooking minutes. Absolute percentage deviation = 100 × abs(actual − estimated) / estimated. Green: 0–10% inclusive; yellow: greater than 10% through 25% inclusive; red: greater than 25%. Multiple cooks or missing actual time are neutral/not comparable. A missing or nonpositive estimate cannot be compared. Color shall be accompanied by text or an icon. Preserve signed deviation for display. Recommended: snapshot estimated duration at recording time so later recipe edits do not rewrite historical comparisons; confirm in architecture. Number of cooks is not serving count.

Acceptance: Estimate 30 minutes and actual 45 minutes with one cook yields +50%, red. Two cooks with the same duration yield a neutral classification. Missing duration is valid. Ratings of 4.5 and 5 produce 4.75; a single rating produces no average. Favorites are explicitly excluded, including filters and statistics. The precise recent-period boundary and inclusion of never-prepared recipes in that filter are open decisions.

## 7. Images and export

| ID | Requirement |
|---|---|
| IMG-001 | Support up to 10 images per recipe, including a designated primary image. |
| IMG-002 | Accept JPEG, PNG, WebP and HEIC uploads. |
| IMG-003 | Automatically resize and compress images. |
| IMG-004 | Support upload, deletion, ordering and primary-image selection. |
| IMG-005 | Store images privately in Azure Blob Storage in production. |
| IMG-006 | Validate file content, type and size; strip GPS and EXIF metadata after applying orientation if necessary. |
| EXP-001 | Export an individual recipe as PDF. |
| EXP-002 | Provide a print-friendly recipe view. |
| EXP-003 | Export all recipes as JSON. |
| EXP-004 | Export all recipes including images. |
| EXP-005 | Allow an individual recipe to be shared as plain text, without a public access link. |
| EXP-006 | Exports and sharing shall enforce authorization and never expose the other user's private notes or credentials. |

Acceptance: Supported phone images can be uploaded, optimized, reordered and displayed only to authorized users. An eleventh image is rejected with a helpful message. Invalid uploads are rejected. Exported JSON is valid and an image-inclusive export contains the referenced image files. Recommended format: ZIP with JSON and images. Proposed image settings (not final): 20 MB input, 1920 px maximum edge, WebP output, quality setting 80, 400 px thumbnail, no original retention. Confirm HEIC decoder support and licensing. Export scope for drafts, trash, notes and nonrecipe records remains open; a complete disaster-recovery export/import is not required.

## 8. User experience

| ID | Requirement |
|---|---|
| UX-001 | Mobile-first responsive layout, including desktop support. |
| UX-002 | Combine Scandinavian minimalism with modern functional UI design. |
| UX-003 | Support light, dark and automatic system theme. |
| UX-004 | Danish UI by default with infrastructure for future localization. |
| UX-005 | Recipe collection supports card and list views. |
| UX-006 | Installable Progressive Web App on supported browsers/devices; internet connection required for data access. |
| UX-007 | Combine a suitable component library with custom components. |
| UX-008 | Provide navigation to home, recipe collection, discovery, cooking history, ingredient registry, pantry staples, statistics and settings; dedicated menu items are not required for every area. |
| UX-009 | Home page provides discovery shortcut, newest recipes, highest rated recipes, random inspiration, never-prepared recipes, unfinished drafts, significant time deviations and general statistics. Include a “Det er længe siden” shortcut opening discovery with a 90-day history filter and no ingredient selection. |
| UX-010 | Target WCAG 2.2 AA accessibility, including keyboard navigation, accessible labels, contrast and non-color status cues. |
| UX-011 | Provide meaningful loading, empty, validation and error states. |
| UX-012 | Home “Overrask mig” shall draw from all published, non-deleted recipes, independently of discovery filters and without ingredient selection. |
| UX-013 | Follow DESIGN.md for approved navigation, themes, layouts, interaction and editing behavior. |

### Cooking mode

| ID | Requirement |
|---|---|
| COOK-001 | Provide a dedicated cooking mode with large readable instructions. |
| COOK-002 | Support both step-by-step and all-steps views. |
| COOK-003 | Allow checking off ingredients and completed steps. |
| COOK-004 | Keep screen awake where supported by the browser. |
| COOK-005 | Allow serving-size adjustment within cooking mode. |
| COOK-006 | Request Wake Lock automatically where supported, with user opt-out; offer adjustable instruction text size. |
| COOK-007 | On completion, offer optional cooking-history registration and a separate optional rating shortcut; no automatic registration or timer. |
| COOK-008 | Preserve minimal temporary progress in session storage, subject to browser/session limitations and architecture privacy rules. |

Acceptance: Primary workflows are usable on mobile and desktop. Theme follows system preference when selected. The app can be installed where the platform supports installation and does not promise offline data access. Cooking mode preserves checklist state during normal navigation within the mode; temporary progress may survive reload/reconnect within the same browser session; no guarantee across sessions. No built-in timers or stopwatch are required.

## 9. Security and privacy

| ID | Requirement |
|---|---|
| SEC-001 | No secrets, credentials, private household information or real application user data shall be committed to the public repository, including Git history, configuration, test fixtures and seed data. Intentional public contributor attribution, including contributor names, GitHub usernames, GitHub noreply email addresses and copyright notices, is permitted. Personal email addresses should not be included in new commits. |
| SEC-002 | All household data and application operations shall enforce authorization server-side, deny by default and validate resource access. |
| SEC-003 | Images and private notes shall not be publicly accessible. Private notes shall only be accessible to their owner through the app. |
| SEC-004 | Production shall use HTTPS. |
| SEC-005 | Logs, CI output, issues and diagnostic artifacts shall not disclose secrets, tokens or personal data. |
| SEC-006 | Use synthetic development and test data. |
| SEC-007 | Validate untrusted input and uploads on the server. |
| SEC-008 | Check dependencies for known vulnerabilities and review third-party licenses. |
| SEC-009 | PWA caching shall not expose private data to unauthorized users; offline caching of private recipe data is not required. |
| SEC-010 | Secrets and approved identities shall be provisioned outside source control; prefer managed identities where supported. |

Acceptance: Anonymous and unauthorized requests to pages, data and image endpoints fail. Direct requests cannot bypass UI controls. User A cannot access user B's private note by changing an identifier. No real credentials or application user identifiers are present in tracked files or history. Test invalid uploads and authorization boundaries.

## 10. Non-functional and operational requirements

| ID | Requirement |
|---|---|
| NFR-001 | Target zero recurring Azure cost; acceptable planned monthly cost up to DKK 10. Paid resource changes require owner review. Budget alerts do not cap charges. Azure SQL must pause until the next month when the free allowance is exhausted. |
| NFR-002 | Cold starts and free-tier limitations are acceptable. No paid always-on availability is required. |
| NFR-003 | Design for at least 1,000 recipes and 3,000 unique ingredients, two users and at most 10 images per recipe. |
| NFR-004 | Target ordinary recipe search response under two seconds on a warm application at the stated design capacity. Measurement protocol to be defined. |
| NFR-005 | Use separate local development and Azure production environments; no staging environment required. |
| NFR-006 | Automatically build and test changes in CI; production deployment requires explicit manual approval. |
| NFR-007 | Provide unit, integration and end-to-end tests for central workflows. |
| NFR-008 | Use structured logging and limited cloud monitoring within budget. |
| NFR-009 | Use available platform backup and redundancy capabilities and manual recipe export. No custom automated backup system required. |
| NFR-010 | Document recovery procedures and platform retention limitations. |
| NFR-011 | Expired trash cleanup shall be reliable despite accepted cold starts; opportunistic maintenance while the application is active; restoration expires after 30 days even if physical purge is delayed. |

Test coverage priorities: ingredient matching and scaling, rating rules, time deviation boundaries, authorization and private notes, concurrency, recipe lifecycle and cleanup, image handling, export, and central mobile-friendly user flows. Performance measurement shall distinguish warm operation from startup; no formal availability SLA is specified.

## 11. Technical constraints and proposed decisions

Confirmed direction: Windows development, C#/.NET 10 LTS, Blazor, Azure SQL, Azure Blob Storage, Azure hosting, public GitHub repository with MIT-licensed project code, Codex CLI-assisted implementation. Approved architecture choices are documented in ARCHITECTURE.md: GitHub Actions, Interactive Server, EF Core, modular monolith, ASP.NET Core Identity with Google and Microsoft, MudBlazor, Linux App Service F1, and conditional Magick.NET/QuestPDF candidates. Keep costs and license compatibility in view.

### Platform recovery baseline (verified 3 December 2026)

Azure SQL free tier provides automated backups, up to seven days of point-in-time restore, locally redundant backup storage and 32 GB free backup storage per database; long-term retention is unavailable. Approved Blob protection: Hot LRS, seven-day blob and container soft delete, no initial versioning, storage account deletion lock. Retained blobs may incur storage costs. Redundancy is not a separate backup. Recipe trash retains associated blobs until purge; platform backups may retain deleted data beyond application deletion. SQL restoration and blob recovery are separate and may require reconciliation. Manual recipe exports are not guaranteed complete application backups. No separate paid backup service is planned.

References:
- https://learn.microsoft.com/en-us/azure/azure-sql/database/free-offer-faq
- https://learn.microsoft.com/en-us/azure/azure-sql/database/free-offer
- https://learn.microsoft.com/en-us/azure/storage/common/storage-redundancy
- https://learn.microsoft.com/en-us/azure/storage/blobs/data-protection-overview

## 12. Out of scope and future enhancements

Deferred: automated recipe import from websites, text, documents or images; imported ingredient mapping and duplicate detection; ingredient substitutions. Potential future enhancement: complete application backup/export and restore/import. Not currently required: favorites, multiple households, public registration or sharing links, persistent pantry inventory or quantity matching, offline data access, full revision history, nutrition and difficulty fields, cooking timers or stopwatch, dedicated staging. Do not implement these without a scope decision.

## 13. Open decisions and acceptance gate

Resolve before implementing affected features: unit catalog and scaling precision; category values and management; matching edge cases, null sort ordering and recent-history boundaries; provider enrollment implementation verification; duration snapshot and recipe-level alert aggregation; image processing limits and library support; exact export scope and privacy; cleanup intervals; performance test protocol and UI verification. Budget alerts are set at 50/80/100% of DKK 10 or the equivalent in the billing currency. The proposed decisions above are not owner-approved requirements unless explicitly marked confirmed.

A feature is accepted when its applicable requirements and business rules are met, central success and failure cases are tested, accessibility and privacy are considered, and the change does not introduce unapproved recurring costs. MVP sequencing is defined separately; approved architecture and design are in the companion documents.
