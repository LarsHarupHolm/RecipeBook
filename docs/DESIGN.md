# RecipeBook — Design specification

**Status:** Approved design direction and interaction decisions from five design rounds, with explicitly marked proposals and implementation verification gates.  
**Product name:** Opskriften (provisional, configurable; technical name RecipeBook).  
**Language:** English documentation and identifiers; Danish UI through localization.  
**Companion documents:** [Requirements](REQUIREMENTS.md), [Architecture](ARCHITECTURE.md).

## 1. Design goals and scope

Create a personal, modern Scandinavian cookbook for two approved household members, not an administrative dashboard. Prioritize discovering a meal, reading a recipe and cooking over maintenance. Use natural food photography, calm surfaces, readable typography, restrained decoration and predictable interactions. Mobile-first; support desktop and tablet without maintaining separate applications. Support light, dark and system theme; default to system on first visit. Target WCAG 2.2 AA. The app requires connectivity; PWA installation does not imply offline recipe access. No public registration, favorites, recipe import, timer or stopwatch in current scope.

This document specifies UX, not a new domain model. Requirements and architecture remain authoritative for security, validation and persistence. Approved functional refinements from design are listed in section 14 for reconciliation. Illustrative values and component names do not imply existing implementations.

## 2. Nordic Kitchen design system

Use MudBlazor theme, CSS variables and CSS isolation. Prefer standard components before custom implementations. Define semantic tokens centrally; no arbitrary colors or spacing in individual feature components. Use Material Icons Outlined consistently; visible text or accessible names for actions. The app icon is an open cookbook, with final artwork pending. Keep product name configurable and do not embed it in business identifiers. Host Inter and Lora locally with applicable license notices; avoid external font requests. Use Inter for navigation, body, forms, buttons and cooking instructions; Lora for selected page headings and recipe titles.

### 2.1 Color tokens

| Token | Light | Dark | Purpose |
|---|---|---|---|
| Primary | #42634C | #A4C3A6 | Main action, links, selected state |
| On primary | #FFFFFF | #19241C | Text on primary |
| Background | #F6F5EF | #171D19 | Page canvas |
| Surface | #FFFFFF | #242D26 | Cards, fields, dialogs |
| Text primary | #263B2C | #EDF1E9 | Main text |
| Text secondary | #65736A | #ACB9AD | Metadata and supporting text |
| Accent surface | #DCE3D8 | #344538 | Selected items and chips |
| Border | #D2D9CF | #46564A | Decorative separators |
| Warm accent | #D8CBB7 | #C5B49C | Restrained decorative accent |
| Rating | #946A1A | #E0B963 | Stars and rating indicators |
| Success | #34634B | #A4C3A6 | Saved, full match, within estimate |
| Warning | #94610C | #F0CB83 | Missing ingredients, moderate deviation |
| Error | #B3423D | #F3A29C | Errors, destructive actions, significant deviation |
| Information | #365F85 | #9DBDDA | Guidance, connection status |
| Neutral | #65736A | #ACB9AD | No measurement or not comparable |

These approved starting colors may be adjusted for accessibility. Decorative borders are not necessarily sufficient for identifying form controls. Define separate accessible control-border, focus-ring, on-error and disabled tokens as needed; verify actual foreground/background pairs, hover, pressed and selected states in both themes. Do not rely on color alone. Rating stars always have numeric/text equivalents. Match progress always has a percentage and counts.

### 2.2 Typography and geometry

| Role | Target |
|---|---|
| Recipe title | Lora, 32–36 px (28 px on narrow screens if needed) |
| Page heading | Lora, 28–32 px |
| Section heading | Inter semibold, 22–24 px |
| Body and form text | Inter, 16 px |
| Metadata | Inter, 14 px |
| Cooking instructions | Inter, 24–28 px; enlarged 32–36 px |
| Spacing scale | 4, 8, 12, 16, 24, 32, 48, 64 px |
| Button and field radius | 8 px |
| Card radius | 12 px |
| Dialog radius | 16 px |
| Chips | Fully rounded |
| Border | Typically 1 px |
| Shadows | Subtle, limited |
| Touch target | At least 44 × 44 px |
| Cooking primary controls | At least 56 px high |
| Cooking ingredient rows | At least 48 px high |
| Motion | 120–200 ms, respect prefers-reduced-motion |

Use rem-based sizing where practical, allow browser zoom and text resizing, avoid clipping Danish labels. These sizes are starting targets rather than immutable pixel constraints. Maintain visible keyboard focus and sufficient contrast. Avoid excessive uppercase, decorative animation or elevation.

## 3. Responsive shell and navigation

Proposed layout breakpoints: mobile below 600 px, tablet 600–959 px, desktop from 960 px; adjust after testing available content width, not device names. Content max width 1440 px, desktop sidebar about 240 px, mobile horizontal padding 16 px, desktop 24–32 px. Mobile bottom bar about 64–72 px plus safe area. Prevent fixed bars from covering content or focused fields.

Mobile: persistent four-item bottom navigation, **Hjem / Opskrifter / Find / Mere**. Header contains book icon/product name, global search icon and profile/settings access where appropriate. Search opens ordinary recipe collection search, distinct from ingredient discovery. Active destination indicated by icon treatment and text. Desktop: collapsible left sidebar with direct links for history and statistics and grouped maintenance links. One responsive shell. Cooking Mode hides ordinary navigation and provides explicit exit/back to recipe. Login pages use minimal shell.

```mermaid
flowchart TD
  Home[Hjem] --> Discovery[Find opskrifter]
  Home --> Collection[Opskrifter]
  Home --> Random[Overrask mig]
  Random --> Detail[Opskriftsdetaljer]
  Collection --> Detail
  Collection --> Editor[Ny opskrift / Rediger]
  Collection --> Drafts[Kladder]
  Collection --> Trash[Papirkurv]
  Discovery --> Detail
  Detail --> Cooking[Cooking Mode]
  Cooking --> HistoryForm[Optional history registration]
  HistoryForm --> Detail
  More[Mere] --> History[Madhistorik]
  More --> Stats[Statistik]
  More --> Ingredients[Ingrediensregister]
  More --> Pantry[Basisvarer]
  More --> Categories[Kategorier og tags]
  More --> Settings[Indstillinger og eksport]
```

Keep back navigation meaningful: preserve applicable collection/discovery search state, sorting and pagination when returning from a detail page. Use query parameters only for non-sensitive values where appropriate; do not expose private content or secrets in URLs. Local storage only for non-sensitive preferences, e.g. theme and view mode. Do not persist recipe contents or notes in browser storage.

## 4. Home page

Approved order, with no user-customizable rearrangement in current scope:

1. Primary ingredient discovery shortcut: “Hvad har I i køkkenet?” / “Find opskrifter”.
2. “Overrask mig” action, no ingredient selection or filters required.
3. “Senest tilføjet” recipe cards.
4. “Bedst bedømte” recipes (both users have rated).
5. “Noget nyt at prøve” / untried recipes, link to filtered view.
6. General cookbook statistics.
7. “Kræver opmærksomhed”: unfinished drafts and significant duration deviations; hide the section if neither exists.

Desktop may arrange sections side by side while preserving logical reading order. Home random action draws from all published, non-deleted recipes, independently of discovery state; show a proposal with link to details and ability to draw again. Empty collection: explain and offer creation. Avoid immediate repeat if alternatives exist (approved). No automatic rating or cooking record.

**Approved:** add a “Det er længe siden” shortcut alongside untried recipes, opening discovery with a 90-day history filter and no ingredient constraint. A representative long-unprepared recipe remains optional and unapproved.

## 5. Recipe collection

Default card view; allow list view and remember the non-sensitive preference. Header: “Opskrifter”, visible “+ Ny opskrift” action, search field, filter button, sort selector, card/list switch, result count and links to drafts/trash. Search title, description, ingredients and tags; debounce approximately 300 ms, cancel obsolete requests. Default newest added, also support applicable alternate sort choices. Filters in mobile bottom sheet and desktop panel, with accessible apply/reset and active filter chips. Server-side pagination (initial proposed size 24), stable sort; do not load all recipes. Show skeleton, no-results and empty-collection states separately.

Cards: two columns on normal mobile width, one on very narrow screens, three to four on desktop as space permits. Primary photo 4:3 crop without distortion, title, total time, shared average only if both ratings exist, limited relevant category chips. No favorites. List view: compact image and more information including history (times cooked, last cooked), with description/servings where space permits. Entire card has clear accessible detail navigation; avoid nested interactive controls in a single link. Preserve natural food colors; no artificial tint overlays. Missing photo: neutral cookbook or cooking icon placeholder, never unrelated stock image. Lazy-load thumbnails; reserve image dimensions to prevent layout shift.

## 6. Recipe detail

One continuous page, not tabs for the whole recipe. Mobile section order:

- Back navigation, visible edit action, secondary actions menu.
- Primary photo/gallery, title, short description, rating summary, cook count and categories/tags.
- Prep/cook/total times, prominent “Start madlavning” action near the top.
- Ingredients, portion selector, named groups and optional ingredient markers.
- Numbered instructions.
- Individual ratings and shared average.
- Shared/private notes tabs.
- Cooking history summary and recent entries, “Vis mere”, registration action.
- Source name/link and created/modified/creator metadata as applicable.

Desktop: image beside recipe heading; ingredients left and instructions right, secondary content below. Mobile gallery uses swipe with accessible previous/next controls and position indicator; desktop thumbnails; full-size accessible viewer with escape/close and focus restoration. Up to ten photos; primary first, then configured order. Detail photo target aspect ratio 16:10 on mobile, preserve full image in expanded view. No automatic external images.

Ingredient name left, quantity/unit right aligned; keep wrapping legible. Plus/minus beside heading scales quantities from stored base servings; never changes the recipe itself. Decimal formatting uses Danish conventions; do not invent quantities for unspecified amounts. Clearly mark optional ingredients and preserve groups/order. Instructions are numbered and readable, without automatic quantity extraction from prose.

Ratings: interactive half-step stars, 1–5, accessible keyboard control and numeric value; explicit remove action. Each user may change only own rating. Show both individual ratings; shared average exists only when both rated. Never display one rating as shared average. Quarter-step average can be displayed numerically; exact rating value used for filtering. No rating is not zero.

Notes: “Fælles noter” and “Mine noter” tabs, visible shared/private label and lock icon. Private content must never be fetched or rendered for another user; hiding a tab is not authorization. Notes edited independently from recipe form. History summary shows count, first/last date where relevant, duration by cook count; expand or link to history. Both users can register/edit/delete shared entries.

Secondary menu: register cooking, download PDF, print, share text, move to trash. Keep edit visible; confirm destructive actions. Export and print respect privacy; print black text on white, no navigation. Do not include another user's private notes. Sharing is text, not public recipe link. Exact private-note export inclusion follows requirements/security policy.

## 7. Ingredient-based discovery

Single page with ingredient input, selected removable chips, pantry toggle, filter/sort controls and results. Autocomplete canonical ingredient names and synonyms, prevent duplicate selections, support keyboard and touch, cancel stale requests; debounce approximately 250–300 ms. Shared pantry staples included by default; may be disabled for current search only. Presence-based matching, not quantities or inventory. Do not persist a household inventory. Allow clear-all and show pantry contribution.

Results update automatically after applied changes. Filter panel groups: ingredient match (max missing, min match), maximum total time, must-use/excluded ingredients, own/partner/shared ratings, six category dimensions (meal type, cuisine, dish type, diet, primary ingredient, cooking method), custom tags, cooking history (untried, not recently cooked). Show removable active chips, reset filters, and apply/close action on mobile. No silent default time or missing-count constraint unless explicitly specified. Default sort highest match percentage; also support fewest missing, time and rating. Also support oldest-cooked sorting (approved).

**Approved refinement:** allow search with no selected ingredients, and random selection from filtered results without ingredients. When no explicit ingredient selections exist, default to browsing by non-match filters rather than silently excluding recipes based only on pantry staples. Proposed precise handling: present match as not evaluated and use a stable fallback sort (newest added) until ingredients are selected; disable/clear match thresholds in this mode with explanation. Explicit must-use/exclusions still apply. Confirm semantics in architecture before implementation.

When matching is active, use canonical distinct required IDs, including selected pantry staples; optional-only ingredients do not affect percentage; repeated IDs count once. See architecture for pending edge cases (zero required, exact must-use/exclusion rules). Show percentage, progress bar, matched/required count, missing count and missing names directly on horizontal recipe cards. Expand to see matched/missing ingredients. Do not round internally for filtering or sorting. Include time, image, rating summary; use textual states alongside semantic colors. Empty result: suggest relaxing filters, never silently ignore them.

Random action above results chooses among the entire filtered result set, not just current page, excludes drafts and deleted recipes, disabled when none. Offer another result and navigation to detail. Home action is unfiltered and independent. Both actions avoid immediately repeating the last suggestion in their own flow when another eligible recipe exists.

History filters: untried means zero cooking history entries, not zero ratings. Not recently cooked uses user-selected period (e.g. 7/14/30/90 days) and last recorded cooking date. Pending proposals: distinguish previously cooked but outside period from never cooked, add optional inclusion of untried, additional 60/180/365-day presets, show last-cooked metadata on results. Exact boundary and null ordering to be agreed; do not silently implement optional features as mandatory.

## 8. Cooking Mode

Focused layout without normal navigation. Explicit back/exit, recipe title, portion selector, Wake Lock status and control. Automatically request screen wake lock where supported, allow disabling; report actual browser status, not assumed success. Reacquire on visibility change when appropriate and release on exit. Unsupported/denied state is non-blocking. No timer, stopwatch or per-step ingredient quantity feature.

Mobile starts with one step at a time; tabs “Ingredienser” and “Fremgangsmåde”; toggle all steps. Tablet/desktop use ingredient list and instruction area side by side if width permits. Large instruction text with enlargement control. Ingredient checkbox marks row with strikethrough, preserve order/group and readable contrast. Step indicator shows current position and completed count; previous/next buttons, explicit manual completion toggle; Next marks current step completed. Navigating backward does not erase completion. Provide accessible step navigation and avoid tiny progress controls as sole means of access. Long steps must scroll without hiding controls or trapping focus.

Temporary state: current step, checkmarks, portions, view/text size as appropriate; minimal non-sensitive session storage scoped to user and recipe, clear on logout/identity change/finished session; no recipe text or private data. Reconnect restoration best effort, not offline support. Validate restored state against current recipe version; discard incompatible state safely. Explicit exit warning when losing meaningful progress, with option to return; exact resume UX to verify.

```mermaid
flowchart TD
  A[Start madlavning] --> B[Ingredients / Instructions]
  B --> C[Next or manual completion]
  C --> B
  C --> D[Afslut madlavning]
  D --> E{Register history?}
  E -->|Yes| F[Date, cook count, optional duration and comment]
  F --> G[Server confirms save]
  E -->|No| H[Return to recipe]
  G --> H
  H --> I[Optional rating shortcut]
```

Finish offers optional cooking history registration, never automatic. Date defaults to today in household calendar; actual time manually entered and optional, positive when supplied; cook count is number of people cooking, not servings; optional shared comment. Reuse history form. Allow skip and return to recipe, optional rating shortcut, no forced rating. Show success only after server confirms. Release wake lock and clear completed session state. If save fails preserve input and offer retry without duplicate entry.

## 9. Recipe creation and editing

Use one continuous form with collapsible sections and section shortcuts; no mandatory wizard. Header shows creation/editing context and draft/published state. Persistent action bar: “Gem kladde” and “Publicér” for drafts/new recipes; “Gem ændringer” for existing published recipes. Provide cancel/back and unsaved-change warning. Respect mobile safe areas, navigation and virtual keyboard; avoid overlap with fields. Keep form inputs in mutable form models and use EditForm/EditContext; no domain entities bound directly.

| Section | Contents |
|---|---|
| Grundoplysninger | Title and short description |
| Portioner og tid | Base servings, preparation, cooking and total duration |
| Ingredienser | Canonical ingredient, quantity, unit, optional flag, group and order |
| Fremgangsmåde | Ordered instruction steps |
| Billeder | Multi-file upload, progress, ordering, primary image |
| Kategorier og tags | Six category dimensions and custom tags |
| Kilde | Source name and optional link |

Suggest total duration as sum of preparation and cooking but permit manual override (overlapping activities or waiting can change total); do not silently overwrite a manual total. Ratings, notes and history remain separate detail-page operations.

Draft saving allows incomplete content but not invalid persisted values. Publication requires valid title, positive servings and total duration, at least one ingredient and one instruction step, plus all applicable domain rules. Explicitly label required fields and distinguish required-for-publication fields. Publish validates the entire form; show per-field errors and an accessible summary linking to offending fields, expand affected sections, preserve all entered values. Validate server-side as well as in UI. Prevent double submit, show pending status and acknowledge success only after confirmed persistence. Warn on navigation with unsaved edits; no permanent browser-storage autosave of private recipe content.

Ingredient editor: autocomplete against registry including synonyms. Offer explicit creation inline if no matching ingredient exists, validate duplicate names/synonyms on server, select newly created canonical entry and retain surrounding form state. Allow ungrouped ingredients and optional named groups; reorder groups and rows, move between groups, add/remove rows. Quantity can be unspecified; use fixed localized unit choices. Drag-and-drop for groups, ingredients, steps and images with accessible move up/down alternatives; never require drag gestures. Stable item identity during reorder; numbered steps update automatically. Confirm deletion of substantial unsaved content where warranted.

Concurrency: detect row version conflicts; explain that another edit has been saved, preserve unsaved input while possible, allow viewing latest version and deliberately reapplying edits. No silent overwrite, no blind force-save button. Independent rating/history/note operations should not require opening the main edit form.

### 9.1 Image management

Upload multiple JPEG, PNG, WebP or HEIC files (subject to verified server support), maximum ten images per recipe. Mobile camera/gallery access where platform supports it; desktop file picker and optional drop zone. Show image count, thumbnails, primary marker, actions to reorder, choose primary and remove. Upload status per file: queued, uploading, processing, complete or failed. Use determinate progress only for measurable transfer; processing may be indeterminate. Provide individual retry/remove and preserve other successful uploads and form inputs when one fails. Prevent duplicate submission and enforce limits on server. Coordinate upload staging, draft/recipe association and cleanup with architecture; abandoned files are not public. Do not promise that a browser always exposes camera choice. Originals are not retained permanently; orientation, metadata stripping, resizing and compression handled server-side. Actual limits/codecs verified before release.

## 10. Maintenance and settings

Compact searchable lists with action menus; avoid image-card style for administrative data. Use mobile bottom sheet and desktop dialog for small edits, full pages for complex operations. Keep labels and validation accessible; restore focus when dismissed.

- Ingredient registry: alphabetical default, canonical name, synonyms, usage count; create/edit, inspect usage, merge duplicates, delete only if permitted. Merge preview names source and target, affected recipes and synonym handling; confirm explicitly. Preserve ingredient quantities and references according to domain rules. Avoid automatic destructive deduplication.
- Pantry staples: shared searchable list with add/remove, using registry autocomplete. Explain automatic inclusion in discovery and current-search opt-out. Removing a staple does not delete the ingredient.
- Categories and tags: compact grouped lists by category dimension, search and create/edit where permitted; explain usage and deletion constraints. Fixed dimensions, editable values as specified in architecture.
- Trash: deleted recipes with deletion date, recovery deadline, restore and permanent delete actions. Restoration unavailable after 30 days even if physical cleanup is pending. Explicit confirmation for permanent deletion; explain provider recovery retention separately where relevant.
- Settings: group Profile (display name), Login (linked Google/Microsoft identities, secure reauthentication, logout), Appearance (light/dark/system), Data and Export (authorized JSON/images export, scope explanation). Cannot remove last working login. No public account management or admin provisioning UI. No external identities or secrets displayed unnecessarily.

## 11. Cooking history and statistics

History is a shared chronological diary, latest first, grouped by date/month. Entry shows recipe name/link, cooking date, cook count, actual duration when provided, shared comment when present, recorded-by metadata where relevant, edit/delete menu. Filter by date, recipe and cook count (design refinement). Reuse compact registration form for detail page, history page and Cooking Mode finish; date defaults to today, actual duration and comment optional, positive cook count. Past dates allowed. Both approved users may edit/delete entries. Confirm deletion. Pagination and empty states appropriate to data volume.

Duration indicators use actual versus estimated total duration, with signed difference shown and absolute percentage for classification. For one cook: within estimate <=10%; moderate >10% and <=25%; significant >25%. For multiple cooks, missing actual time or otherwise incomparable values use neutral state with explanation. No automatic changes to recipe estimates. Historical estimate snapshot is an architecture proposal, not a new final rule. Show text/icon alongside color, including shorter versus longer. Group duration statistics by number of cooks; never mix groups into a misleading average.

Statistics: readable key figures and simple charts, not a complex analytics dashboard. Show recipe count, cooking count, untried count, shared ratings where valid, most cooked and best rated lists, first/last cook dates where useful, actual time summaries by cook count. Include sample counts for time averages, label units and scope; define denominators clearly. Do not display missing values as zero or calculate a recipe average from only one rating. Provide textual/tabular alternatives to charts; ensure small screens and dark theme work. Keep links to underlying recipes where appropriate. No external analytics/tracking dependency implied.

## 12. UI states, feedback and accessibility

| Situation | Pattern |
|---|---|
| Successful confirmed write | Brief snackbar, e.g. “Opskriften er gemt” |
| Field validation | Inline field error, visible label, accessible description |
| Failed publish | Persistent error summary and field errors |
| Unexpected failure | Persistent actionable message, retry if safe, no sensitive exception details |
| Concurrency conflict | Persistent conflict explanation, preserve edits, inspect latest |
| Destructive action | Confirmation naming affected object and consequences |
| Loading | Skeleton matching content layout or progress indication |
| Empty collection | Explain and offer create action |
| No search results | Explain and offer filter reset/adjustment |
| Connection lost | Custom reconnect status; disable unsafe writes; show recovery/failure clearly |

Outlined form fields with permanent visible labels, placeholders only as examples. Primary filled button, secondary outlined button, tertiary text action; one visually dominant action per logical section. Destructive button uses error semantics; disabled state distinct. Dialogs and bottom sheets trap focus appropriately, dismiss by explicit controls and keyboard where safe, return focus to trigger. Warn if dismissal loses edits. Do not rely on icons alone for unfamiliar actions. Use semantic headings, landmarks, accessible names, keyboard navigation, screen-reader status announcements, visible focus, meaningful image alternatives and sufficiently large touch targets. Verify normal text contrast >=4.5:1, large text >=3:1 and required non-text UI contrast >=3:1; handle WCAG exceptions appropriately. Support zoom/reflow, reduced motion and both themes. Avoid announcing every transient keystroke or progress tick.

Blazor reconnect: attempt to retain active circuit/form state, distinguish reconnecting from unrecoverable session, explain reload may lose unsaved changes; do not claim recovery is guaranteed. Never show save success without server confirmation. No offline writes or private service worker cache. Use non-sensitive temporary cooking state only as defined in architecture.

## 13. Reusable components and implementation conventions

Candidate component names (English); implement as needed by features, not as a speculative framework. Reuse MudBlazor controls and theme where suitable. Components accept presentation models/parameters and callbacks; application handlers called through operation-specific scopes; no direct EF Core/repository access. Separate complex code-behind as agreed. Localize Danish labels and errors via .resx/IStringLocalizer.

| Component | Responsibility |
|---|---|
| RecipeCard / RecipeListItem | Shared collection and home summaries |
| RecipeMatchCard | Match indicator and expandable missing/available ingredients |
| RecipeImageGallery / RecipeImagePlaceholder | Accessible gallery and neutral fallback |
| RatingInput / RatingDisplay | Half-step input, numeric read-only summary |
| ServingSelector | Accessible portion scaling controls |
| IngredientAutocomplete | Registry search, canonical selection, optional create action |
| IngredientEditor | Quantity/unit, optional flag, grouping and reorder |
| IngredientChecklist | Cooking checkmarks, preserved order |
| InstructionStepEditor | Ordered step text and accessible reorder |
| CookingHistoryForm | Shared registration/edit UX |
| DurationDeviationIndicator | Consistent signed difference and status |
| FilterPanel | Responsive grouped filters and apply/reset |
| EmptyState / LoadingSkeleton | Consistent loading and empty feedback |
| ConfirmDialog | Explicit destructive-action confirmation |
| PageHeader | Common heading/actions hierarchy |
| ConnectionStatus | Truthful reconnect/connection state |

Use theme tokens for states, not scattered hex values. CSS isolation for feature-specific styling, minimal ES modules through IJSRuntime where browser interaction requires it. Avoid implementing custom controls when standard accessible equivalents suffice. Keep JS listeners and browser resources disposable. Respect architecture's private-data and authorization boundaries, including file endpoints and exports.

## 14. Decision reconciliation and verification

### 14.1 Approved refinements to reconcile with requirements and architecture

The companion requirements and architecture have been synchronized with the following approved design refinements:

- Home random inspiration among all published, non-deleted recipes, no ingredients required; discovery random among all filtered results, also with no ingredient selection.
- Shared pantry staples enabled by default with a temporary per-search opt-out.
- Cooking Mode automatic Wake Lock request with opt-out, adjustable instruction text size, optional history registration and rating shortcut on completion.
- Suggested sum for total duration with manual override.
- Responsive editing, history filtering, gallery, rating and other UI behavior described above.
- Home “Det er længe siden” shortcut, default 90 days; oldest-cooked sort; no immediate random repeat when alternatives exist.

### 14.2 Pending decisions (not approved requirements)

- Optional representative long-unprepared recipe on home; see section 4.
- Last-cooked result metadata, extra period presets and optional inclusion of untried in the not-recently-cooked filter; see section 7. Existing untried and not-recently-cooked filters remain approved.
- Exact date cutoff inclusivity, zero-required matching and no-ingredient match threshold/fallback sort semantics, must-use/exclusion edge cases; resolve consistently with architecture.
- Precise resume/exit UX and final app icon artwork.

### 14.3 Implementation verification gates

Before considering each feature done, validate its behavior on mobile and desktop, both themes, keyboard and relevant assistive technology; run relevant unit/component/integration/E2E tests. Verify actual MudBlazor theme compatibility and contrast, including controls and focus; adjust tokens rather than compromising WCAG target. Test long Danish labels, small screens, 200% zoom and narrow reflow, touch reorder and keyboard alternative, gallery interaction, physical-device upload (including HEIC), PWA safe areas and installation, Wake Lock behavior and reconnect recovery. Check memory/performance on Azure F1 and cold-start feedback. Test form conflicts and upload failures without losing unrelated input. No prototype constitutes implementation or test evidence.

Design review is complete for the five agreed rounds. Remaining proposals and technical verification gates are deliberately separate from approved choices. Follow the project Definition of Done and update documentation when implementation changes an agreed decision.
