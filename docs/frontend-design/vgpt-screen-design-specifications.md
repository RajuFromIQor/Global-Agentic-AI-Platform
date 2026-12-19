# vGPT Screen Design Specifications

**Status:** Design proposal only. The approved UI/UX specification is the primary source. All API routes in that source are proposed/illustrative or need confirmation; the database documents are unapproved proposals and are used only to understand possible data groupings. No routes, API contract, backend behavior or extra capability is established here.

This document covers all 18 Section 3 definitions and the 20 supplied navigation labels. Section 2 also names Audit under project Governance. The full navigation has 4 global items and 17 project items. The supplied list omits Audit.

The Create Project wizard and session/chat workspace are individual destinations under Projects and Sessions. Global Activity, Administration, and the separate General, AI and Runtime views have supplemental descriptions because they lack full standalone Section 3 definitions. The 18 detailed definitions and 5 supplemental descriptions do not establish 23 routes.

Screenshot associations throughout this document are preliminary. The Step 1 review records conflicts and unreadable regions. The specification governs screen requirements.

## 1. Shared shell and states

### Shell wireframe

```mermaid
flowchart LR
  subgraph Shell[Signed-in application shell]
    Side[AppSidebar: global items and project groups including Governance and Audit]
    Main[Main content region]
    Head[AppHeader: tenant and selected project context]
    Page[PageHeader: title, breadcrumbs, actions]
    Body[Screen sections, tables, forms, panels]
    Side --> Main
    Main --> Head
    Main --> Page
    Main --> Body
  end
```

Global navigation is Dashboard, Projects, Global activity, Administration (Specification §2.1). Project navigation follows the seven groups in §2.2. Tenant and project context remain visible; changing project must not submit against the prior project. Signed-out/login behavior, identity provider and route protection are not specified by this design task.

### State conventions

Every screen below defines its loading, empty, error and access-denied presentation. On screens where “empty” means no eligible content, explain that condition and offer only source-supported next actions. Recoverable forms preserve input after errors. Long operations show in-context progress. Use backend status, text labels and safe error details; do not infer backend state. A completed create/update/decision can show a confirmation notice only after the operation is confirmed. These cross-screen rules follow Specification §4.4.

### General wireframe

```mermaid
flowchart TB
  Header[PageHeader: title, description, actions]
  Filters[Search and filters when specified]
  Content[Table, cards, form, or detail sections]
  State[Loading, empty, error, or permission state]
  Header --> Filters --> Content
  Header --> State
```

## 2. Section 3 screen specifications

### 2.1 Dashboard (Specification §3.1; P0)

- **Purpose:** Summarize selected-tenant project and operational activity.
- **Layout:** Header and six summary cards; recent projects and recent runs; pending approvals; agent/runtime and integration health summaries.
- **Header/actions:** Dashboard title; Create Project, View All Projects, View All Runs, Review Pending Approvals.
- **Sections/components:** MetricCard, ProjectSummaryCard, StatusBadge, HealthSummary, recent-activity tables/lists.
- **Data:** Total projects, active agents/runs, pending approvals, failed executions, indexed documents; project name/status/activity; run status; approval requester/work item/action/age; health.
- **Interactions:** Cards link to filtered detail pages; open projects/runs/approval queue. No source-defined dashboard customization.
- **States:** Loading skeleton per card/section; empty tenant shows no-project state and Create Project; empty activity/approval sections say no recent items/pending requests; error or partial failure appears per affected widget with retry only if supported; access-denied state for unavailable tenant data.
- **Permissions:** Tenant-scoped. Show actions only when capability is supplied; exact role matrix Q-04.

### 2.2 Projects listing (Specification §3.2; P0; IMG_6355)

- **Purpose:** List and manage projects for the selected tenant.
- **Layout:** Header, search/status/type filters, cards or data table; specification permits either.
- **Header/actions:** Create Project. Row actions Open, Edit, Duplicate, Archive, Delete subject to permission.
- **Sections/components:** SearchInput, FilterBar, DataTable or project cards, StatusBadge, ConfirmDialog.
- **Data:** Name, description, technology stack, status, agent count, last activity; search name/ID, filter status/type.
- **Interactions:** Search/filter, paginate server-side, open/edit/duplicate/archive/delete. Delete requires confirmation and impact warning.
- **States:** Loading skeleton; empty tenant prompts Create Project; no-match state preserves filters and allows clearing; error identifies safe failure and supported retry; denied state does not reveal unauthorized projects.
- **Permissions:** Only authorized tenant projects returned. Destructive actions confirmed and audited.

### 2.3 Create Project wizard (Specification §3.3; P0; IMG_6356–6360 association preliminary)

- **Purpose:** Configure a controlled project baseline.
- **Layout:** Step header and one focused form section at a time; final review and validation summary.
- **Header/actions:** Create Project; Back, Next, Save Draft only if draft support is confirmed, Create Project at final step.
- **Components:** WizardStepHeader, WizardActions, FormField, FormSection.
- **Sections/components:** 1 Identity: tenant, name, description, type, stack, environment. 2 Seed: Base Image Seed V1, Baseline Engineering or Empty Project only if supported. 3 Repositories/knowledge: provider, organization, repository, branch and initial sources. 4 Initial agents: roles and configuration templates. 5 Review: choices and validation.
- **Data:** Only listed setup inputs and validation results. Never include plaintext secrets in project profile.
- **Interactions:** Field/step validation; move back/forward; create. Creation is separate from runtime provisioning. Display recovery guidance after partial failure. Save/resume only if product requires.
- **States:** Initial loading for tenant/seed choices; empty seed list explains choices unavailable without inventing alternatives; field validation and recoverable submit errors preserve input; provisioning/partial failure status reflects backend confirmation; access denied for tenant/project creation. Success follows confirmed project creation.
- **Permissions:** Tenant selection and creation require authorization. Seed availability, draft behavior, and confirm/provision boundary remain unresolved.

### 2.4 Project Overview (Specification §3.4; P0; IMG_6357/setup reference is conflicted)

- **Purpose:** Show operational and configuration summary for the selected project.
- **Layout:** Project profile header; agent/runtime and active work summaries; recent sessions/runs; knowledge/indexing; repository connection health.
- **Header/actions:** Start Session, Add Document, Configure Agent, View Runs, Edit Settings.
- **Sections/components:** ProjectSummaryCard, HealthSummary, MetricCard, recent activity lists, IngestionProgress.
- **Data:** Name, status, description, stack, environment, agent/runtime, queue, sessions/runs, documents/indexing, repository health.
- **Interactions:** Quick links open corresponding project area. All widgets retain same project context; a failed widget does not blank unrelated widgets where possible.
- **States:** Loading per widget; empty project sections show only relevant next actions; per-widget error with supported retry; access denied for project scope.
- **Permissions:** Project-scoped. Each linked action requires its own capability.

### 2.5 Sessions list (Specification §3.5; P0; IMG_6360–6362 mapping conflicted)

- **Purpose:** List/resume conversations in a project.
- **Layout:** Header, search/filters, session table/list.
- **Header/actions:** New Session; row actions Open, Rename, Close only where supported.
- **Sections/components:** DataTable, SearchInput, status/date/creator FilterBar, StatusBadge, ConfirmDialog when closing is destructive/high impact.
- **Data:** Session ID, title, creator, created/last activity, status, active work count; filter by status/date/creator.
- **Interactions:** Search/filter, open/create, rename/close only if supported by backend contract.
- **States:** Loading skeleton; empty sessions list with New Session if permitted; no-match state; error/retry if supported; denied state without exposing other users' sessions.
- **Permissions:** Project-scoped; access checked for every read and mutation. Exact rename/close support is unconfirmed.

### 2.6 Session/chat workspace (Specification §3.6; P0; IMG_6362 visual match)

- **Purpose:** Submit work and observe orchestrator/execution activity.
- **Layout:** Three columns/areas: session list, conversation timeline/composer, optional work-context panel. At narrow widths, stack or switch panes without losing project context.
- **Header/actions:** Session title/context; Send, Attach, Stop generation if supported, Open Run, Approve/Reject only when authorized.
- **Sections/components:** MessageTimeline, MessageComposer, AttachmentPicker, StatusBadge, ExecutionTimeline, optional citations and context.
- **Data:** Messages; intent/work type, orchestration decision, assigned role, execution mode, run ID/status when available; approval and artifact links; citations when supported.
- **Interactions:** Send with idempotency context if supported; attach; stream response; reconnect safely; avoid duplicate submissions; stop only if supported; navigate to linked run/approval/artifact.
- **States:** Loading prior messages; empty conversation offers composer; send/stream error preserves draft and gives safe retry guidance; reconnect state never duplicates events; access-denied session; clear queued/running/awaiting approval/completed/failed labels only from backend.
- **Permissions:** Verify project/session authorization. Model output does not authorize an action. Attachment policy and SSE/replay contract unresolved.

### 2.7 Runs and work queue (Specification §3.7; P0; IMG_6363)

- **Purpose:** Monitor asynchronous jobs and inspect one run.
- **Layout:** List with filters; detail uses Overview, Timeline, Agent output, Tool calls, Logs, Artifacts, Audit tabs as available.
- **Header/actions:** Open, View Session; Retry/Cancel only when backend state and policy permit; Download Artifact; Approve/Reject where authorized.
- **Sections/components:** DataTable, FilterBar for status/work type/agent/requester/date, StatusBadge, ExecutionTimeline, artifact list and safe error panel.
- **Data:** Run ID/type/agent/requester/created time/duration/status; detail content for named tabs.
- **Interactions:** Filter/open; access controlled logs/artifacts; retry creates a controlled/new attempt and is idempotent; cancel only when permitted.
- **States:** Loading list/detail; empty queue and no-match states; safe run error/failure and supported recovery action; failed log/artifact fetch isolated to that area; denied state; status always backend-sourced.
- **Permissions:** Project scoped; role/action matrix, retry/cancel state contract and log/artifact access remain open.

### 2.8 Agents and runtime configuration (Specification §3.8; P0; IMG_6364)

- **Purpose:** Configure project agent roles/runtime properties and inspect health.
- **Layout:** Agent list/cards with health summary; selected agent detail/config form, assignment sections and runtime details.
- **Header/actions:** Add, Edit, Enable/Disable, Start, Stop, Restart, Health, Delete.
- **Sections/components:** AgentCard, DataTable, StatusBadge, FormSection, ConfigurationEditor, assignment selectors, ConfirmDialog.
- **Data:** Name, role, description, executor, image, supported work types, health; timeout/resource/budget/workspace only if exposed; skills/playbooks/MCP/credential references; last execution/health.
- **Interactions:** Save config; assignment; runtime actions; confirm delete. Display action pending/success/failure only from backend result.
- **States:** Loading list/detail; empty project agent list with Add only if permitted; per-agent health unknown state is explicit; error state and safe diagnostics; denied state; long lifecycle actions show progress.
- **Permissions:** Only allowed roles/executors configurable; runtime actions server-authorized and audited; never expose container credentials. Exact roles/executors unresolved.

### 2.9 Workflows (Specification §3.9; P1; IMG_6365/6373, IMG_6366 unclear)

- **Purpose:** Define agent handoffs/task flow configuration.
- **Layout:** Workflow list and selected detail/editor. Preview shows start, agent, condition, approval and end nodes. No full drag-and-drop designer.
- **Header/actions:** Create, Edit, Validate, Save Draft, Publish, Disable, Delete.
- **Sections/components:** DataTable, FormField, WorkflowDefinitionEditor, validation panel, WorkflowPreview, StatusBadge. The editor mode remains open under Q-09.
- **Data:** Name, description, type, version, status, step count, triggers, work types, agent assignments, conditions and approval rules.
- **Interactions:** Edit source-supported definition, validate before publish, compare/view version changes; Mermaid-only versus structured mode is Q-09.
- **States:** Loading list/detail; empty workflow list with Create if permitted; invalid definition shows actionable validation messages; save/publish errors preserve draft; denied for modification; publishing progress and confirmed result.
- **Permissions:** Project permission and policy enforcement; published workflow cannot bypass policy. No drag-and-drop capability.

### 2.10 Knowledge documents (Specification §3.10; P0; IMG_6367; IMG_6375 appears repository view)

- **Purpose:** Manage project documents used for knowledge retrieval.
- **Layout:** Document list; upload metadata form; detail tabs for overview, original file, converted content, indexing status and version history.
- **Header/actions:** Upload and Index, View, Retry Index if supported, Delete.
- **Sections/components:** DataTable, FormField, AttachmentPicker, DocumentPreview, IngestionProgress, version history, ConfirmDialog.
- **Data:** Name, artifact/file type, version, uploader, upload date, indexing status; title/description/tags/artifact type/version; processing stages uploaded, stored, converted, chunked, embedded, indexed, failed stage/reason.
- **Interactions:** Upload only after file types/size/scanning/mechanism are approved; display each processing stage only after backend confirms; retry only if supported.
- **States:** Loading documents/status; empty project library with Upload if permitted; invalid file/processing errors show safe stage/reason; partial content failure does not fabricate indexed state; denied state.
- **Permissions:** Tenant/project-scoped access and RAG isolation. Q-08 file policy and storage/scan rules unresolved.

### 2.11 Repositories (Specification §3.11; P1; IMG_6374/6375)

- **Purpose:** Configure source-code repositories for agent work.
- **Layout:** Repository table/list plus Add/Edit form or detail panel.
- **Header/actions:** Add, Edit, Test Connection, Remove.
- **Sections/components:** DataTable, RepositoryForm, StatusBadge, safe diagnostic panel, ConfirmDialog.
- **Data:** Provider, organization/project, repository, default branch, credential reference, connection status, last sync.
- **Interactions:** Configure or test connection; show safe diagnostics; remove after confirmation if impact warrants.
- **States:** Loading repositories; empty list with Add; connection error/failure shows safe diagnostic; list/API error and retry if supported; denied state.
- **Permissions:** Project scope; least-privilege access; credentials selected by reference and never echoed. Test endpoint remains to confirm.

### 2.12 Playbooks (Specification §3.12; P0; IMG_6369/6377 family, IMG_6376 add form)

- **Purpose:** Manage reusable task instructions/templates.
- **Layout:** Catalog/list with detail/editor; separate prompt template and structured context schema.
- **Header/actions:** Create, Edit, Duplicate, Preview, Validate, Publish, Delete.
- **Sections/components:** DataTable or cards, PlaybookEditor, FormField/FormSection, preview/validation, version/status labels.
- **Data:** Name, work type, description, version, assigned roles, status, updated time, prompt template and context schema.
- **Interactions:** Draft/edit, preview, validate, publish; version and publication state visible.
- **States:** Loading catalog/editor; empty catalog with Create if permitted; validation errors preserve content; save/publish error with safe reason; denied state.
- **Permissions:** Project access; prompt content is untrusted configuration and must be validated. Role-to-action mapping unresolved.

### 2.13 Skills (Specification §3.13; P1; IMG_6378; IMG_6368 association unclear)

- **Purpose:** Manage reusable agent capability instructions.
- **Layout:** Skill list/catalog and selected Markdown editor/preview.
- **Header/actions:** Create, Edit, Preview, Publish, Delete.
- **Sections/components:** DataTable/cards, FormField/FormSection, MarkdownEditor, StatusBadge, ConfirmDialog.
- **Data:** Name, description, category, version, Markdown content, applicable roles, status.
- **Interactions:** Edit metadata/content, preview Markdown, validate metadata, publish/delete where supported.
- **States:** Loading catalog/detail; empty list with Create if allowed; metadata/content validation errors; save/publish failures preserve draft; denied state.
- **Permissions:** Only approved skills assignable to production agents; approval workflow for that condition is unspecified.

### 2.14 MCP Integrations (Specification §3.14; P1; IMG_6370/6379)

- **Purpose:** Register MCP servers, discover tools and assign explicitly permitted tools to agents.
- **Layout:** Server catalog cards/list; detail tabs Overview, Tools, Configuration, Project bindings, Agent assignments, Logs.
- **Header/actions:** Add MCP, Test Connection, Discover Tools, Bind to Project, Assign to Agent, Disable, Remove.
- **Sections/components:** DataTable/cards, connection StatusBadge, McpServerForm, tool list/allowlist, binding/assignment controls, redacted diagnostics.
- **Data:** Name, description, transport, connection state, tool count, scope; endpoint/command, arguments and environment secret references according to transport.
- **Interactions:** Test/discover, bind, authorize and assign as separate steps. Discovery never grants execution authorization.
- **States:** Loading catalog/tools; empty catalog/tools; connection/discovery failure with safe redacted diagnostics; mutation errors; denied state.
- **Permissions:** Backend enforces project/agent allowlists. Initial server/tool scope Q-10; transports, credentials and exact assignment behavior unresolved.

### 2.15 Credentials (Specification §3.15; P1; new screen)

- **Purpose:** Manage secure credential references and non-secret metadata.
- **Layout:** Credential metadata list and add/rotate/revoke/reference-test form/dialog where supported.
- **Header/actions:** Add, Rotate, Revoke, Test Reference if available.
- **Sections/components:** DataTable, CredentialMetadataForm, StatusBadge, ConfirmDialog.
- **Data:** Name, type, integration, vault reference, status, created date, last rotation date. Secret is write-only.
- **Interactions:** Enter secret only in write-only control if approved; after save show masked metadata/reference, never secret. Rotation/revocation/test only if supported.
- **States:** Loading metadata; empty list with Add when permitted; save/reference test errors show safe message without echoing input; denied state; success confirms metadata change only.
- **Permissions:** Least-privilege vault access; no secret in response, logs, analytics or browser storage. Provider and lifecycle Q-13 unresolved.

### 2.16 Project settings and policies (Specification §3.16; P0; IMG_6371/6372 subsection unclear)

- **Purpose:** Manage project profile, execution modes and guardrails.
- **Layout:** Grouped settings sections/tabs or anchored sections; General, Execution modes, Policies, AI configuration, Advanced.
- **Header/actions:** Save, Reset, Confirm Profile.
- **Sections/components:** FormSection, FormField, ConfigurationEditor for supported policy fields, ConfirmDialog for material confirmation. Read, Suggest and Apply are explained in the mode selection.
- **Navigation:** Policies belongs under Governance. General, AI and Runtime belong under Configuration. These views share the Section 3.16 requirements. Their URL and tab arrangements remain open.
- **Data:** General name/description/stack/environment; allowed work types/roles/MCP tools/protected operations/approval requirements/timeouts/budgets; AI provider/deployment reference/token budget/timeout/fallback; advanced retention/event/runtime defaults.
- **Interactions:** Edit/save/reset/confirm. UI settings never override server policy. Apply remains constrained by permissions and approval.
- **States:** Loading values; empty state only for optional unset settings, with defaults shown only if backend supplies them; field and save errors preserve edits; denied state; confirmed save notice after server success.
- **Permissions:** Policy changes authorized/audited. Role matrix and policy schema unresolved. Do not assume any configured value or provider.

### 2.17 Approvals (Specification §3.17; P0/P1 confirmation open; new screen)

- **Purpose:** Durable queue for human decisions on protected work.
- **Layout:** Queue table and request detail/review panel; evidence and policy reason visible before decision.
- **Header/actions:** View Details, Approve, Reject.
- **Sections/components:** DataTable, StatusBadge, ApprovalReviewPanel, DecisionForm, ConfirmDialog where action impact warrants.
- **Data:** Request/run/work ID, requester, requested action, target, risk summary, created/expiry time, status, proposed diff/action evidence and policy reason.
- **Interactions:** Inspect evidence; approve/reject with comment where required. A decision is recorded only on confirmed server response; do not offer repeated decisions on expired/superseded request.
- **States:** Loading queue/detail; empty queue says no pending decisions; expired/superseded states remain explicit; decision error keeps request context and comment; denied state; success shows durable decision/time when returned.
- **Permissions:** Only authorized approvers. Q-11 protected actions/approval rights and Q-07 priority remain open.

### 2.18 Audit logs (Specification §3.18; P1; new screen)

- **Purpose:** Search and inspect security/execution events.
- **Layout:** Filter bar, event table, safe event detail panel.
- **Header/actions:** Search, Filter, View Details, Export only if approved.
- **Sections/components:** DataTable, FilterBar, AuditEventDetail, StatusBadge.
- **Data:** Timestamp, actor, tenant/project, action, resource, decision, outcome, correlation ID, work ID; filters by date, actor, agent, action, outcome and correlation ID.
- **Interactions:** Search/filter/detail; export only if approved.
- **States:** Loading results; empty/no-match state; safe read error with retry if supported; denied state without cross-project leakage.
- **Permissions:** Read is role/scope-controlled; append-only according to approved retention; redact secrets/sensitive payload. Export and retention Q-12 unresolved.

## 3. Additional navigation-area specifications

These areas are in Section 2 and the supplied 20-label list but lack full independent Section 3 screen definitions. Layouts stay within the stated purpose and Section 3.16 where applicable.

### 3.1 Global Activity (Specification §2.1; role-gated)

- **Purpose/layout:** Cross-project runs/events list with tenant context and project association.
- **Header/actions:** Global Activity; filters only to the extent the verified event/run query supports them; open permitted run.
- **Components/data:** DataTable, StatusBadge, safe event/run summary and project label.
- **Interactions:** Read/filter/open where permitted; no new mutation action.
- **States:** Loading; empty tenant activity; query error; role-denied/partial visibility state.
- **Permissions:** Role-gated and cross-project scoped; Q-04 defines no exact visibility matrix. Never expose unauthorized project details.

### 3.2 Administration (Specification §2.1; admin-only)

- **Purpose/layout:** Tenant users and platform-level administration landing/list view.
- **Header/actions:** Administration title; no unverified invite/edit/delete action is prescribed.
- **Components/data:** User/membership table and status/role labels only where supplied by an approved contract.
- **Interactions:** Read and open existing supported administration detail; management mutations are not designed until requirements identify them.
- **States:** Loading; empty tenant user list; safe error; admin-denied state.
- **Permissions:** Admin-only per §2.1. Exact role definitions/actions remain Q-04.

### 3.3 General Settings (Specification §§2.2, 3.16)

- **Purpose/layout:** Project profile form for name, description, technology stack and environment.
- **Header/actions:** General Settings; Save, Reset, Confirm Profile as supported by §3.16.
- **Components/data:** FormSection/FormField; current project profile.
- **Interactions:** Edit and submit profile; confirmation follows backend result.
- **States:** Loading; empty/unset profile only if backend confirms it; validation/save error preserves edits; denied state; success confirmation.
- **Permissions:** Project-level permission; server authorization and audit required for policy-affecting changes.

### 3.4 AI Settings (Specification §3.16)

- **Purpose/layout:** Project AI configuration section.
- **Header/actions:** AI Settings; Save/Reset within approved profile behavior.
- **Components/data:** Fields only for provider/deployment reference, token budget, timeout and fallback policy when exposed by contract.
- **Interactions:** Edit/submit; do not offer provider selection or fallback choices not returned/supported by approved contract.
- **States:** Loading; empty/unset only as backend-confirmed; validation/save error; denied state; confirmed success.
- **Permissions:** Project authorization; future API contract and provider decisions remain unresolved (Q-13 for environment/provider choices).

### 3.5 Runtime Settings (Specification §§2.2, 3.8, 3.16)

- **Purpose/layout:** Project runtime defaults and exposed agent runtime properties.
- **Header/actions:** Runtime Settings; Save/Reset if supported. Agent lifecycle operations remain under Agents.
- **Components/data:** Settings fields for timeout/resource limits/budget/workspace only when exposed; runtime health summary.
- **Interactions:** Edit supported values; long runtime operation status remains backend sourced.
- **States:** Loading; empty/unset or unknown runtime shown distinctly; safe save/health error; denied state; success only after confirmation.
- **Permissions:** Project scope; runtime actions server-authorized/audited. Executor and control-plane contract unverified.

## 4. Cross-screen visual wireframes

### Listing page

```mermaid
flowchart TB
  H[Page title and primary action]
  F[Search and specified filters]
  T[Data table or cards with text status]
  P[Pagination when supported]
  H --> F --> T --> P
```

Used by Projects, Sessions, Runs, Agents, Documents, Repositories, Playbooks, Skills, MCP, Credentials, Approvals and Audit where the source calls for lists. Columns/actions remain screen-specific.

### Form/detail page

```mermaid
flowchart TB
  H[Page title, context and actions]
  S1[Source-defined field group]
  S2[Advanced or related section if specified]
  V[Validation, safe errors and confirmation state]
  H --> S1 --> S2 --> V
```

Used by Project wizard, Agents, Workflows, settings, documents, repositories, reusable assets, MCP and Credentials.

### Chat workspace

```mermaid
flowchart LR
  L[Session list] --> C[Conversation timeline and composer]
  C --> R[Optional run/work context]
```

Three-area concept follows Specification §3.6. At smaller widths areas stack or switch; exact interaction requires design approval.

### Approval and execution detail

```mermaid
flowchart LR
  Run[Run status and timeline] --> Evidence[Action, risk and evidence]
  Evidence --> Decision[Approve or reject when authorized]
  Decision --> Result[Persisted decision and audit reference]
```

Decision is always backend-confirmed and cannot be inferred from the display state.

## 5. Reference mapping and conflicts

Use the mapping in Step 1 report §8 and its caution that Appendix A associations are preliminary. Strong visible matches include Projects IMG_6355, wizard IMG_6356, chat IMG_6362, runs IMG_6363, agents IMG_6364, workflows IMG_6365/6373, knowledge detail IMG_6367, integration IMG_6370, settings IMG_6371/6372, repository form IMG_6374, playbook forms/catalog IMG_6376/6377 and skill form IMG_6378. Unclear/conflicting references remain unresolved: IMG_6357 appears wizard rather than overview; IMG_6359 wizard rather than chat; IMG_6360 wizard review rather than session list; IMG_6361 clipped; IMG_6366 unclear; IMG_6368 asset type unclear; IMG_6375 appears repositories rather than documents; IMG_6379 MCP rather than Agents; IMG_6380 database/schema interface unclear. IMG_6358 appears an onboarding step. No exact text is inferred from unreadable image regions.

## 6. Navigation and destination coverage

| Scope | Navigation group | Items and screen descriptions |
|---|---|---|
| Global | Global navigation | Dashboard §2.1, Projects §§2.2–2.3, Global Activity §3.1, Administration §3.2 |
| Project | Workspace | Overview §2.4, Sessions §§2.5–2.6, Runs §2.7 |
| Project | Agents | Agents §2.8, Workflows §2.9 |
| Project | Knowledge | Documents §2.10, Repositories §2.11 |
| Project | Reusable assets | Playbooks §2.12, Skills §2.13 |
| Project | Integrations | MCP Integrations §2.14, Credentials §2.15 |
| Project | Governance | Approvals §2.17, Policies §2.16, Audit §2.18 |
| Project | Configuration | General §3.3, AI §3.4, Runtime §3.5, with shared requirements in §2.16 |

All 20 supplied labels appear above. Audit is also required by Specification §2.2 and is covered by §2.18. Create Project and chat are destinations under Projects and Sessions. The detailed Section 3 definitions are covered in §§2.1–2.18.

The navigation design records conceptual paths and open route decisions. This document does not define final URLs.

