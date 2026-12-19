# Phase 0 – Step 3: API and Capability Inventory (Greenfield)

**Status:** Documentation/discovery only. The new `vGPT/` scaffold has no backend implementation or API contract. No routes, DTOs, database objects, or authentication were created or tested.

## 1. Purpose and scope

Inventory the global and project-level capabilities in Specification §§2–3 and identify source-stated API operations, proposed routes, undefined contracts, required DTO information, permissions/scope, list and side-effect requirements, and unresolved questions. This report does not design a replacement contract.

Sources read for this inventory:

- `vGPT/README.md`.
- `vGPT/docs/discovery/phase-0-step-2-project-foundation.md`.
- `docs/discovery/phase-0-step-1-requirements-review.md` and `docs/discovery/phase-0-step-2-repository-assessment.md` in the parent task workspace.
- `vGPT_Agentic_AI_UI_UX_Development_Review_and_Approval_Specification.docx` (Sections 1–3, 4, 6–8, 12–14; exact citations below).
- `vGPT_Agentic_AI_Development_Execution_Plan_Final.docx` (Sections 1–3, 5–7, 9, 11, 15).

## 2. Greenfield baseline and status rules

### Facts from current project files

- Root README records the approved baseline: React 19, Next.js 15, TypeScript, Tailwind CSS, shadcn/ui; Python, FastAPI, PostgreSQL.
- Phase 0 Step 2 created only the folder scaffold, comment-only frontend placeholders, README files, and `.gitignore`. No backend source, APIs, models, migrations, package manifests, or installed dependencies exist in this new project.
- The earlier repository assessment could not confirm an authoritative vGPT implementation repository. Its unrelated Enterprise Order Management candidate is not counted as a vGPT implementation here.

### Classification (Execution Plan §3.3)

Use exactly these status labels:

- **Existing** — implemented and usable, supported by endpoint, schema, authorization behavior, and successful test evidence.
- **Partial** — some implementation exists, with behavior/gap/change documented.
- **Missing** — a required capability has no implementation in this new project.
- **Proposed** — suggested/illustrated only; requires contract review/approval before implementation.

No vGPT capability below is Existing or Partial. Required but unimplemented capabilities are **Missing**. A source-listed illustrative/proposed route is separately marked **Proposed – Not Implemented / Not Approved**. Where the specification gives no route, the route field is **Contract Not Defined**. A listed route is not an approved API contract. Specification §§3, 6, Appendix C and Execution Plan §§3.3, 11 explicitly require verification and contract review.

### Source limitations

The specification itself calls its routes “proposed; verify against existing OpenAPI”; its sample payloads and error JSON are illustrative. The current vGPT scaffold contains no OpenAPI, backend implementation, database schema, successful endpoint test, or authorization implementation. No API has been tested, and no success status codes or final DTO schemas are established by these materials.

## 3. Screen-to-API inventory

### Reading the inventory

- Request/response field lists below are **UI-level information requirements**, not DTO definitions. Field names, wire formats, nullability, validation rules, status enums, and response envelopes are not specified unless explicitly noted.
- **Success HTTP status:** Not specified in the source for all rows.
- **Error behavior:** General UI states include validation, denied, not found/error, partial failure, and safe recovery; exact status codes/schema are not defined. Specification §6.3 shows only an illustrative error example.
- **Permission:** Protected operations must be enforced server-side. The exact role-to-action matrix is unresolved under Q-04. No route is treated as public based on its UI presence.
- **Pagination/filter/search:** Where specified per-screen, implement server-side as stated. Sorting, total-count/continuation format and default limits are generally not settled.

| Screen / capability; source | Purpose and operations required by specification | Source route/method and status | Request/response information required (not DTO contracts) | Scope, access and list/side-effect notes |
|---|---|---|---|---|
| **Dashboard** — §3.1 | Summarize projects, active agents/runs, pending approvals, failed executions, indexed docs; recent projects/runs; approval queue; health. Create project; navigate to projects/runs/approvals. | Proposed GET `/v1/tenants`, `/v1/projects`, `/v1/runs`; proposed GET `/v1/agents/health`, `/v1/approvals`. All **Proposed**. | Request: tenant context/filtering not fully specified. Response needs card metrics and recent project/run/approval/health fields named in §3.1; exact aggregation response undefined. | Tenant-scoped. Role visibility for linked capabilities not finalized (Q-04). Dashboard links to filtered detail pages; filter parameter contract undefined. |
| **Projects listing** — §3.2 | List/search/filter projects; create/open/edit/duplicate/archive/delete subject to permission; confirm delete and impact. | Proposed GET/POST `/v1/projects`; GET/PUT/DELETE `/v1/projects/{projectId}`. Duplicate/archive operation routes **Contract Not Defined**. | Request input requirements: name/ID search, status/type filters; create/update fields are not screen-defined here beyond project properties (see wizard/settings). Response fields: name, description, technology stack, status, agent count, last activity. Exact list/create/update DTOs undefined. | Current tenant; authorized tenant projects only. Server-side pagination/filtering required. Search is specified; sorting and total/continuation scheme undefined. Destructive actions confirmed/audited. |
| **Project creation/onboarding** — §3.3; §8.1 | Five steps: identity; seed; repositories/knowledge; initial agents; review. Save draft/resume only if product requires. Create project, then explicit confirmation; provisioning is distinct. | Proposed GET `/v1/tenants`; GET `/v1/seed-packs` (availability confirm); POST `/v1/projects`; PUT `/v1/projects/{projectId}/profile`; proposed POST `/v1/projects/{projectId}/confirm`. Draft save/resume route **Contract Not Defined**. | UI input requirements: tenant, name, description, project type, stack, environment; seed; provider/org/repository/branch/initial sources; initial roles/templates; review choices/validation. Response needs created/draft project and validation/provisioning state, exact shape undefined. | Tenant/project authorization required. Required fields validated per step. No plaintext secret in profile. Creation and provisioning separate. Partial failure recovery needed. Seed availability and confirmation boundary remain dependencies. |
| **Project overview** — §3.4 | Read selected project summary: profile, agent/runtime, active work queue, sessions/runs, knowledge/indexing, repository health. Start session, add document, configure agent, view runs, edit settings via links/actions. | Proposed GET `/v1/projects/{projectId}` and `/v1/projects/{projectId}/profile`; related session/run/agent/knowledge read APIs listed without routes: **Contract Not Defined**. | Response requires project name/status/description/stack/environment and summaries named above. Related widget DTOs and aggregation contract undefined. No distinct request DTO beyond project identifier/context stated. | Project-scoped, same project context across widgets. Backend checks project under tenant. Widget failures should be independent where possible. |
| **Sessions list** — §3.5 | List/resume project sessions; create/open/rename/close where supported. | Proposed GET/POST `/v1/sessions`; GET `/v1/sessions/{sessionId}`. Update/close endpoints “to confirm” → **Contract Not Defined**. | Request/filter needs status/date/creator search; create and rename inputs not defined. Response fields: session ID, title, creator, created/last activity, status, active work count. Exact DTOs undefined. | Project-scoped; access check each read/mutation. Search/filter required; pagination/sorting and status/date encoding unspecified. Mutations only where supported. |
| **Session/chat workspace and event submission** — §3.6, §8.2 | Send request/attachment; observe timeline/stream; display intent/work type, orchestrator decision, assigned role, execution mode, run ID/status; approval and artifact links; citations when supported; stop generation if supported. | `POST /v1/events` is stated as a requirement capability, but route is not identified as existing/approved; treat route as **Contract Not Defined**. Proposed `POST /v1/sessions/{sessionId}/messages`; `GET /v1/sessions/{sessionId}/events`; existing streaming/SSE endpoint “to confirm” → **Contract Not Defined**. | Request needs project/session context, user work text and idempotency context if supported; exact event/message payload undefined. Response/event fields needed for timeline, identified work metadata, run/status, approvals, artifacts and citations where supported; schema undefined. | Project/session authorization on every request. Idempotency key if supported; reconnect and duplicate submission safe; model text never authorizes. State labels shown are desired UX; backend enum/source contract must be confirmed. |
| **Runs/work queue and run detail** — §3.7 | List/filter runs; detail tabs: overview, timeline, agent output, tool calls, logs, artifacts, audit; open session; supported retry/cancel/download/approve/reject. | Proposed GET `/v1/runs`, GET `/v1/runs/{runId}`; proposed POST `/v1/runs/{runId}/retry`, POST `/v1/runs/{runId}/cancel`, proposed GET `/v1/runs/{runId}/logs`. Artifact download and run-audit routes **Contract Not Defined**. | Request filter: status/work type/agent/requester/date range. Response fields: run ID/type/agent/requester/created time/duration/status and detail-tab content. Exact DTOs, artifact contract, timeline schema undefined. | Project-scoped; logs/artifacts access-controlled. Server-side filters required for large lists; pagination required generally; sort/count details undefined. Retry creates controlled/new attempt and is idempotent; retry/cancel only if backend state and policy permit. |
| **Agents/runtime** — §3.8 | List/configure agents and runtime; assign skills/playbooks/MCP/credential references; health and last execution; add/edit/enable/disable/start/stop/restart/health/delete; dispatch jobs where supported. | Proposed GET/POST `/v1/projects/{projectId}/runtimes`; proposed PUT `/v1/projects/{projectId}/runtimes/{role}`; `POST .../{role}/jobs` shown as dispatch capability but full route not specified → **Contract Not Defined**. Lifecycle/health endpoints to confirm → **Contract Not Defined**. | Request/UI fields: agent name/role/description/executor/image/work types; optional timeout/resource/budget/workspace; assigned assets/references. Response fields include health and last execution. Exact DTOs and executor/role/status enums undefined. | Project-scoped; only permitted roles/executors; server authorization and audit for runtime actions; no container credentials in browser. Runtime start/stop side-effect/idempotency/concurrency behavior undefined. |
| **Workflows** — §3.9 | List/create/edit/validate/save draft/publish/disable/delete workflow. Initial definition is validated Mermaid or structured form; show version/status/steps, triggers, work types, agents, conditions, approvals. | Proposed GET/POST `/v1/projects/{projectId}/workflows`; proposed PUT/DELETE `/v1/projects/{projectId}/workflows/{workflowId}`. Separate validate/publish/disable routes are **Contract Not Defined**. | Request/UI fields: workflow name/description/type/definition, trigger, work types, assignments, conditions and approval rules. Response: version/status/step count and validation result are needed; DTO/schema unspecified. | Project-scoped and authorized. List pagination/filtering not screen-specified; general list guidance applies. Validate before publish; policy enforcement cannot be bypassed. Version/concurrency behavior undefined. Mermaid-only acceptability remains Q-09. |
| **Knowledge documents** — §3.10; §8.3 | List/upload/view/delete; show original, converted content, indexing state, versions; supported retry. Lifecycle: uploaded, stored, converted, chunked, embedded, indexed or failed with stage/reason. | Proposed GET/POST `/v1/projects/{projectId}/documents`; proposed GET `/v1/documents/{documentId}`, GET `/v1/documents/{documentId}/status`, DELETE `/v1/documents/{documentId}`. Retry-index route not specified → **Contract Not Defined**. | Upload UI metadata: title, description, tags, artifact type, version plus file. Response/detail needs name, artifact/file type, version, uploader/time, indexing stage/status/reason, original/converted/version-history data. Exact DTO and upload body/response undefined. | Strict tenant/project scope for document access and RAG. File type/size limits must be validated but values are open (Q-08); upload mechanism, scanning, storage, status contract and retryability undefined. Indexed only after backend confirmation. |
| **Repositories** — §3.11 | List/add/edit/test connection/remove; show provider/org/project/repository/default branch/credential reference/status/last sync and safe diagnostics; assign only permitted project/agent roles. | Proposed GET/POST `/v1/projects/{projectId}/repositories`; proposed PUT/DELETE `/v1/projects/{projectId}/repositories/{repositoryId}`. Test endpoint “to confirm” → **Contract Not Defined**. | Request/UI fields: provider, organization, project, repository, default branch, credential reference; response status/last sync/safe diagnostics. Exact DTOs and test result contract undefined. | Project-scoped; least-privilege access and authorization. Pagination/filtering generally applies to large lists; per-screen parameters unspecified. Credential selected by reference and never echoed. |
| **Playbooks** — §3.12 | List/create/edit/duplicate/preview/validate/publish/delete reusable task instructions. | Proposed GET/POST `/v1/projects/{projectId}/playbooks`; proposed PUT/DELETE `/v1/projects/{projectId}/playbooks/{playbookId}`. Separate duplicate/preview/validate/publish routes **Contract Not Defined**. | UI input: name, work type, description, prompt template, structured context schema, assigned roles. Response: version/status/updated time/publication/validation details. Exact DTO and schema undefined. | Project-scoped; permitted role assignment. List pagination/search/filter parameters unspecified. Prompt config is untrusted and must be validated; version/concurrency behavior undefined. |
| **Skills** — §3.13 | List/create/edit/preview/publish/delete; Markdown preview and metadata validation. | Proposed GET/POST `/v1/projects/{projectId}/skills`; proposed PUT/DELETE `/v1/projects/{projectId}/skills/{skillId}`. Separate preview/publish routes **Contract Not Defined**. | UI input: name, description, category, version, Markdown content, applicable roles, status. Response/version/audit details required by screen; DTO undefined. | Project scope. Only approved skills assignable to production agents; authorization matrix Q-04. List pagination/filter criteria not defined. Version/audit behavior needs contract. |
| **MCP integrations** — §3.14 | Catalog/list/register/test/discover tools/bind to project/assign to agent/disable/remove; show tools, config, bindings, assignments, logs and allowlists. | Proposed GET `/v1/mcps` only “if global catalog exists”; proposed POST `/v1/mcps`; proposed GET/POST `/v1/projects/{projectId}/mcps`; proposed PUT/DELETE `/v1/projects/{projectId}/mcps/{mcpId}`. Discovery/test/bind/agent assignment routes **Contract Not Defined**. | UI input depends on transport: endpoint or command, arguments, environment secret refs. Response needs server name/description/transport/connection/tool count/scope, discovered tools, bindings/assignments and safe logs. Exact schemas/transport enum undefined. | Global catalog visibility vs project binding not decided. Backend-enforced explicit tool allowlists; discovered tools are not automatically authorized. Diagnostics redact tokens/secrets. Server/tool scope and MVP list open (Q-10). |
| **Credentials** — §3.15 | List/add; write-only secret entry; rotate/revoke/test reference where available; show metadata only. | Proposed GET/POST `/v1/projects/{projectId}/credentials`; proposed POST `/v1/projects/{projectId}/credentials/{credentialId}/rotate`; DELETE `/v1/projects/{projectId}/credentials/{credentialId}`. Separate revoke/test routes/semantics **Contract Not Defined**. | Request fields: name/type/integration, vault reference and one-time secret input. Response metadata: status/created/last rotation and masked/reference metadata only. Exact DTO/vault reference shape undefined; secret value must never be returned. | Project-scoped, least-privilege vault service identity. Never expose secret in list/detail/API/logs/analytics/browser storage. Rotation/revocation/test support and ownership open. |
| **General project settings** — §3.16, §2.2 | Read/edit name, description, stack, environment; save/reset/confirm profile. | Proposed GET/PUT `/v1/projects/{projectId}/profile`; proposed POST `/v1/projects/{projectId}/confirm`. | Request fields above; response needs current profile and confirmation state. Exact DTO, validation, reset semantics, and confirmation/provisioning response undefined. | Project scope, authorized update, audited. Reset contract and update concurrency undefined. |
| **AI settings** — §3.16, §2.2 | Configure provider/deployment reference, token budget, timeout, fallback policy as exposed by approved backend contracts. | Same proposed profile GET/PUT route; no separate AI route stated. Separate route **Contract Not Defined**. | Request/response fields limited to listed settings; provider/reference enums and validation/defaults undefined. | Project-scoped, permission and audit required; exact role policy Q-04. Secret values not exposed; credential handling must follow write-only/reference rule. |
| **Runtime settings** — §3.16, §3.8, §2.2 | Configure advanced runtime defaults and exposed runtime limits; distinguish project defaults from role-specific configuration. | Proposed profile GET/PUT and proposed runtime routes in §3.8; no distinct runtime-settings path specified. Separate route **Contract Not Defined**. | Fields only as listed (timeout, resource limits, budget, workspace where exposed; advanced runtime defaults); exact DTO and precedence undefined. | Project-scoped and server-authorized/audited. Resource/value ranges and concurrency behavior undefined. |
| **Policies and execution modes** — §3.16, §2.2 | Read/Suggest/Apply; configure allowed work types, roles, MCP tools, protected operations, approval requirements, timeouts, budgets. | Proposed GET/PUT project profile; no dedicated policy route in §3.16. **Contract Not Defined** for a separate policy API. | Request/UI policy fields above; response needs effective settings and perhaps validation, but exact policy evaluation/response DTO not specified. | Authorization/audit required. UI cannot override backend policy; Apply remains subject to permissions/approval. Exact permission/action rules Q-04/Q-11. |
| **Approvals** — §3.17; §2.2 | Queue/details, review evidence and decide approve/reject with comment where required. | Proposed GET `/v1/approvals`; proposed GET `/v1/approvals/{approvalId}`; proposed POST `/v1/approvals/{approvalId}/decision`. | Request decision, action, target, risk, evidence/payload, policy reason and optional/required comment. Response needs durable decision, identity, timestamp, state/expiry. Exact DTO/status codes/comment condition undefined. | Project queue or global dashboard scope must be reconciled; only authorized approvers. Durable checkpoint, no reuse if expired/superseded; exact approver role and protected actions open Q-04/Q-11. |
| **Audit** — §3.18; §2.2 | Search/filter/list, view safe details, export only if approved. | Proposed GET `/v1/projects/{projectId}/audit`; proposed GET `/v1/audit/{eventId}`. Export route **Contract Not Defined**. | Fields: timestamp, actor, tenant/project, action, resource, decision, outcome, correlation ID, work ID; filters date/actor/agent/action/outcome/correlation; safe payload and related run/session. Exact DTO/export schema undefined. | Project scope; role visibility (Auditor read-only is typical role capability, but exact assignment not approved). Append-only per retention; redact secrets. Pagination required for large lists; retention/export open Q-12. |
| **Global activity** — §2.1; Plan §9 | Cross-project runs/events where permitted. | No route stated → **Contract Not Defined**. | Request filters/response fields are not separately specified; potential run/event fields elsewhere in §3 are not a defined global activity DTO. | Cross-project only “where permitted”; role gate is stated, actual roles and tenant boundary Q-04. Pagination/filter/sort contract undefined. |
| **Administration** — §2.1; Plan §9 | Tenant users and platform-level administration; admin-only visibility. | No route stated → **Contract Not Defined**. | User/admin operation inventory and request/response fields not defined in §3. | Admin-only visibility is stated; exact roles, tenant/platform boundary, actions and permissions Q-04. Scope and contract approval blocked pending requirements. |

### Route classification summary

- Every route reproduced above comes from Specification §3 and is **Proposed – Not Implemented / Not Approved**, except operations explicitly stated only as “to confirm,” “if supported,” “if global catalog exists,” or unnamed capability, which are **Contract Not Defined**.
- Specification §6.2 also shows illustrative examples `POST /v1/projects`, `POST /v1/events`, and `POST /v1/projects/{projectId}/runtimes/{role}/jobs`. They are examples only, not approved contracts. The project/event examples do not supply a complete DTO; the illustrative JSON must not be treated as normative.
- API status for this project: **no Existing APIs; no Partial APIs; no tested APIs**. Business capabilities remain required even when their route is not defined.

## 4. API capability classification

| Capability family | Capability status in new project | Route/contract status |
|---|---|---|
| Dashboard, project list/create/overview | Missing | Some proposed route examples; remaining operations Contract Not Defined. |
| Sessions, chat, work submission, stream | Missing | Proposed routes/capability references; stream contract and some routes Contract Not Defined. |
| Runs, artifacts, logs, retry/cancel | Missing | Proposed list/detail/retry/cancel/log routes; artifact route Contract Not Defined. |
| Agents/runtime and health | Missing | Proposed runtime list/create/update; lifecycle/health route Contract Not Defined. |
| Workflows, playbooks, skills | Missing | CRUD route proposals; action-specific validate/publish/preview routes Contract Not Defined. |
| Documents/repositories | Missing | CRUD/status route proposals; upload/test/retry details Contract Not Defined. |
| MCP/credentials | Missing | Some route proposals; discovery/binding/assignment and secret operation details Contract Not Defined. |
| Settings, AI/runtime defaults, policies | Missing | Profile/runtime route proposals; separate policy and subsection contracts undefined. |
| Approvals/audit | Missing | Proposed approval/audit routes; contract and permissions unapproved. |
| Global activity/Administration | Missing | Contract Not Defined. |

## 5. Standard API contract requirements

Specification §6.1 and Execution Plan §11 require these considerations before implementation; they are requirements for contract work, not finalized values:

- One configured API client with base URL, authentication, correlation ID, consistent error normalization.
- Explicit request/response DTOs; UI must not bind to database models. Generate TypeScript types only if backend OpenAPI is stable (Specification §5.3).
- Document validation, response status codes, error codes, retryability, and concurrency behavior.
- Backend authorization for every protected resource. Every project-scoped request must verify tenant ownership; frontend checks are not the security boundary (Specification §7; Plan §1/11).
- Do not treat model text, planner suggestions, or UI controls as permission. Control plane owns tenant/project authorization and policy decisions.
- Safe error details and correlation through UI/API/orchestration/runtime/MCP; secrets and privileged tokens must not enter browser code/storage, API responses, logs, or analytics.
- Specification §6.3 provides an illustrative error envelope with code/message/correlation/retryable/details; its shape and status mapping remain Proposed, not approved.
- Success status codes, exact error statuses, media types, correlation header name/format, authentication transport, token renewal strategy, and validation error payload are not specified as final contracts.

## 6. Pagination, filtering and sorting requirements

- **Required by source:** use pagination and server-side filtering for large collections (Specification §6.1; Plan §11); Projects requires pagination/server filtering (§3.2). Session, run, audit, and other screens specify their filter/search fields in §3. These exact filter fields are recorded in §3 above.
- **Sorting:** DataTable shared component includes sorting (Specification §4.2), but API sort keys/direction, stability, and server-side sorting are not specified.
- **Counts/continuation:** total count, cursor/page token, page numbering, page size limits, and consistency during concurrent list updates are not specified.
- **Search:** Projects search name/ID; sessions status/date/creator; run status/type/agent/requester/date; audit date/actor/agent/action/outcome/correlation ID. Search semantics (partial/exact/case sensitivity) are not specified.
- **Required decision:** document a consistent list contract and per-resource filter/sort capabilities without assuming values; Q-05/Q-14 and API contract approval.

## 7. Idempotency, concurrency and retry requirements

- Use idempotency keys for operations that create work or trigger side effects **where supported** (Specification §6.1; §3.6; Plan §11). The illustrative event example shows an `idempotency_key` JSON property, while §3.6 calls for an idempotency key if supported. Whether header or body is authoritative is undecided; do not conflate this example with an approved contract.
- Chat acceptance requires reconnect/duplicate submission safety. Run retry must create a new/controlled attempt and be idempotent (§3.7). Exact key scope, retention, duplicate response, and replay behavior are undefined.
- API integration rules require documenting concurrency behavior (§6.1); no version token, optimistic concurrency rule, conflict response, or serialization guarantee is specified.
- Retry is only exposed where supported by backend state and policy. Approval, document-index, runtime, and repository retries are conditional or unspecified. Retryable error classes and backoff are undefined.
- Cancellation is only permitted where supported and allowed by backend state/policy. Which operations are cancellable, terminal states, cancellation race behavior, and response are undefined.
- Protected actions must pause at durable human approval checkpoints (Specification §7/§8.2; Plan §7). A retry or cancellation must not bypass policy/approval; transaction semantics are not detailed.

## 8. Session and event-streaming requirements

Specification §3.6, §6.1, §8.2 and Plan §§3.3, 5.1 require a confirmed event/SSE contract. UI needs session timeline and (when available) intent/work type, orchestrator decision, assigned role, execution mode, run ID/status, approval requests, artifacts, and source citations.

**Not defined and must not be invented:** event names/types; event payload schema; event ID format; sequence/order guarantees; event persistence; replay cursor; reconnect/resume algorithm; duplicate-event identity/deduplication; backpressure/heartbeat; stream termination; authorization renewal/expiry; correlation between session, work event and run; error frame/status semantics; idempotency key placement and lifetime.

Acceptance requires safe reconnect and no duplicate submission/events; status is backend-authoritative. Requirements do not establish that an SSE route currently exists. Q-05 (API coverage), Q-03 (identity/auth), Q-14 (scale/performance) block stream contract approval.

## 9. Document upload and ingestion requirements

Specification §3.10, §6.1, §7 and §8.3 require upload of supported documents with metadata, backend-confirmed processing progress, tenant/project isolation, and safe failure/retry behavior. Screen fields include title, description, tags, artifact type and version; detail includes original/converted content, index status and version history. Lifecycle labels in the specification: uploaded, stored, converted, chunked, embedded, indexed; failed stage/reason.

**Unresolved:** supported extensions/MIME types; maximum bytes/count; upload method (multipart/presigned/chunked/etc. not selected); validation rules; malware scanning; storage location/retention; conversion/chunk/embedding status schema; processing job ID; stage ordering/retry; retry authorization/idempotency; deletion semantics while processing; safe failure detail; version conflict behavior; tenant/project metadata enforcement. No upload values or mechanisms are supplied. Q-08 and Q-12 are central; Q-03/Q-04/Q-05 also affect authorization/contract.

## 10. MCP and credential requirements

From Specification §§1.3, 3.14–3.15, 6.1, 7 and Plan §6:

- MCP server registration has transport-dependent configuration (endpoint or command, args, environment secret references); catalog may be global only if one exists. Discover tools, bind servers to projects, assign tools to agents, expose tool allowlists and safe connection status/logs.
- Discovery never grants authorization. Backend must enforce explicit tool allowlists. Diagnostic output must redact tokens/secrets. No browser-to-MCP communication.
- Credentials expose metadata/reference only; secret input is write-only. Normal list/detail responses must never return secret value. Secret references use approved vault/service identity and least privilege.
- Rotation, revocation, and test-reference behavior are only “where available”; exact operations, caller permissions, audit behavior, vault provider, reference format, versioning, and failure semantics are unapproved/undefined.
- Q-10 (first-release MCP servers/tools), Q-11 (protected actions/approval), Q-03/Q-04 (identity/permissions), and Q-05 (route/schema coverage) block contract approval. Do not add integrations outside approved scope.

## 11. Approvals, policies and audit requirements

- **Approvals:** durable queue; request/run/work ID, requester, requested action, target, risk summary, created/expiry/status, evidence/diff/payload, policy reason. Authorized approve/reject; comment where required; persist decision identity/time; expired/superseded approval cannot be reused (§3.17). Protected operation pauses at durable checkpoint and resumes/terminates based on decision (§7/§8.2; Plan §7). Exact roles, decision payload, comment condition, expiry, state machine and checkpoint semantics unresolved.
- **Policies:** allowed work types, roles, MCP tools, protected operations, approval requirements, timeouts, budgets; Read/Suggest/Apply. Server is authoritative; UI settings do not grant permission (§3.16; §7). Evaluation inputs/output, denial reason schema, policy versioning, precedence, and update concurrency undefined.
- **Audit:** append-only according to retention; actor/action/resource/decision/outcome/correlation and work IDs; include tenant/project, timestamp, safe event details; redact secrets/sensitive payload; link user→request/session→run→agent→tool (§3.18; §7; §8.2). Retention, export, immutable-storage mechanism, filters, field schema, access matrix, and relation IDs remain open.
- Q-04, Q-11, Q-12, and Q-15 block approval of these contracts. The screen priority for Approvals is explicitly P0/P1 “confirm.”

## 12. Role and tenant-isolation considerations

Specification §1.2 names six roles. This is **not** a permission matrix; no action grants are inferred. Backend must enforce tenant/project/resource authorization on each protected call (Specification §7; Plan §1/11). The selected tenant/project context must stay visible and switching projects must not submit to the previous project (§2.2).

| Role | Source-stated consideration | API mapping implication; exact grant unresolved under Q-04 |
|---|---|---|
| Tenant Administrator | Manage tenant users, projects, tenant settings; cannot bypass platform security. | Tenant-level administration/project operations are potential scope; exact API actions and boundary need approval. |
| Project Administrator | Configure project profile, agents, integrations, policies, knowledge; assigned-project scope. | Project mutations must check assigned project and tenant ownership; exact grants unresolved. |
| Developer / Engineer | Create sessions, submit work, view runs/artifacts; Apply depends on policy/approval. | Session/work/run read/submission considered; Apply cannot be authorized by UI or model. |
| Reviewer / Approver | Review proposed actions and approve/reject protected work; audited identity/decision. | Approval read/decision only when authorized; exact role binding and allowed actions unresolved. |
| Auditor | Read audit trails, execution history, policy decisions; read-only; secrets never exposed. | Read-only scope and redaction; tenant/project breadth and export permission unresolved. |
| Platform Operator | Monitor platform health/operational status; privileged actions controlled/audited. | Global health/admin scope must be role-gated; which privileged routes/actions remain unresolved. |

**Scope rules:** dashboard/tenant selection is tenant-scoped; projects listing is current-tenant; project resources must be authorized against owning tenant; sessions, runs, documents, repositories, assets, integrations, credentials, approvals, policies, and audit are project-scoped unless a specifically defined global catalog/queue is approved. Cross-project Global activity is “where permitted,” and Administration is admin-only, but exact roles and filtering rules remain undecided. No global/project bypass is inferred.

## 13. Q-01 to Q-15 impact assessment

All owners are listed as **Unassigned** because the specification’s Owner/decision values are TBD; no actual owner was supplied. “Blocks contract approval” asks whether API inventory can be baselined without resolving the question, not whether unrelated discovery may continue.

| Ref | Open question (Specification §12) | API/capability impact | Decision required / owner | Blocks contract approval? |
|---|---|---|---|---|
| Q-01 | Is the current repository partial or frontend greenfield? | Determines authoritative implementation, reuse, endpoint/schema discovery. New vGPT scaffold states greenfield; source question remains recorded. | Confirm authoritative repo/status; **Unassigned**. | **Yes** for any “existing” claim; greenfield proposed inventory can be documented. |
| Q-02 | Are React 19 and Next.js 15 fixed? | Affects client integration/type generation but not individual API semantics. Baseline is recorded in README. | Confirm version lock; **Unassigned**. | No for route contracts; yes for final frontend integration baseline. |
| Q-03 | Which identity provider/auth flow is approved? | Token/session/API authentication, renewal, SSE auth and service identity. | Choose approved identity/auth flow; **Unassigned**. | **Yes** for protected API and streaming contract. |
| Q-04 | What exact roles and permissions are required? | Every protected route, tenant/project scopes, global activity, admin, approval, export/runtime action. | Approve role/action/scope matrix; **Unassigned**. | **Yes**. |
| Q-05 | Which endpoints and schemas already exist? | Core route, DTO, status/error and ownership inventory. No API implementation in new `vGPT/`; authoritative repo question remains. | Confirm backend/API ownership and any source contracts; **Unassigned**. | **Yes** for contract verification; proposed inventory can remain proposed. |
| Q-06 | What design system/branding is approved? | May affect screen composition and payload needs only indirectly. | Confirm design system; **Unassigned**. | No for API contract generally. |
| Q-07 | Which screens are mandatory MVP? | Determines API scope/order and which P0/P1 capabilities are baselined; Approvals priority unresolved. | Approve MVP screens/boundary; **Unassigned**. | **Yes** for scope baseline; not for documenting all source-stated proposals. |
| Q-08 | Which file types/upload limits are supported? | Upload DTO, validation, transport, errors, storage and scanning behavior. | Approve types, size limits and handling; **Unassigned**. | **Yes** for document upload contract. |
| Q-09 | Is Mermaid-only workflow authoring acceptable for MVP? | Determines workflow definition representation/validation/version API scope. | Approve initial authoring scope; **Unassigned**. | **Yes** for workflow contract. |
| Q-10 | Which MCP servers/tools are first release? | Catalog, transport/config schema, discovery, bindings, tool allowlists. | Approve integration/tool inventory; **Unassigned**. | **Yes** for MCP contract. |
| Q-11 | Which actions require human approval? | Protected operation API flow, approval queue/decision, checkpoint/resume. | Define protected-action set and approval rules; **Unassigned**. | **Yes** for approval/policy contracts. |
| Q-12 | What retention, audit and export requirements? | Audit fields/immutability, event/document/session retention, deletion/export routes. | Approve retention, audit, export; **Unassigned**. | **Yes** for audit/retention contract; export scope especially. |
| Q-13 | Target environments/deployment targets? | API base URLs, auth callback/SSE connectivity, upload limits/networking/health. | Confirm target environments; **Unassigned**. | No for DTO design; yes for deployment/integration configuration. |
| Q-14 | Expected concurrency and performance SLAs? | Pagination limits, long-running jobs, SSE scale/reconnect, timeout/rate limits. | Approve concurrency/performance targets; **Unassigned**. | **Yes** for operational/API behavior and streaming. |
| Q-15 | Who owns product, UX, security and release sign-off? | Needed to approve contracts, roles, integrations, audit and baseline decisions. | Assign decision owners; **Unassigned**. | **Yes** for formal contract approval. |

## 14. Missing decisions and dependencies

| Gap | Impact | Decision required | Owner | Blocks |
|---|---|---|---|---|
| No final API contract, DTO/schema, success/error code list | Cannot safely implement typed clients or assert compatible behavior. | Review each Proposed route and define request/response, validation, errors, status codes, auth. | Unassigned (Q-05/Q-15) | All API implementation. |
| No approved permission matrix | Risk of wrong access to projects, runtime, tools, approvals or audit. | Map six roles to actions/scopes and enforce server-side. | Unassigned (Q-04/Q-15) | Protected APIs. |
| No confirmed identity provider/renewal | Login, API and streaming auth unresolved. | Approve identity/session and auth renewal contract. | Unassigned (Q-03/Q-15) | Protected APIs/SSE. |
| MVP scope undecided | Feature/API inventory priority uncertain; Approvals P0/P1 unresolved. | Confirm Q-07 and approval priority. | Unassigned (Q-07/Q-15) | Baseline scope. |
| SSE contract undefined | No named events/IDs/order/replay/reconnect contract. | Agree schema, replay, reconnect, authorization renewal, run/session correlation. | Unassigned (Q-05/Q-14/Q-15) | Live session/run UX. |
| Upload policy undefined | Type/size/transport/scan/storage/failure DTOs cannot be finalized. | Decide Q-08 and ingestion contract. | Unassigned (Q-08/Q-12/Q-15) | Document API. |
| MCP/credential details undecided | Tool server catalog, allowlist and vault reference contracts unknown. | Approve Q-10, vault mechanism, credential lifecycle and access. | Unassigned (Q-03/Q-04/Q-10/Q-15) | MCP/credential APIs. |
| Workflow authoring scope unresolved | Workflow DTO/validation operations depend on Mermaid vs structured scope. | Decide Q-09; no graph-editor expansion assumed. | Unassigned (Q-07/Q-09/Q-15) | Workflow API. |
| Approval/policy semantics undefined | Protected actions and decision lifecycle not concrete. | Resolve Q-11, Q-04 and checkpoint state transitions. | Unassigned (Q-04/Q-11/Q-15) | Approval/policy APIs. |
| Audit retention/export undefined | Data fields, lifecycle, export and deletion boundaries unclear. | Resolve Q-12 and define auditable events/retention. | Unassigned (Q-12/Q-15) | Audit APIs. |
| List/query conventions not specified | Clients cannot rely on ordering, paging envelope or total count. | Define route-specific filters/sorts/pagination/continuation. | Unassigned (Q-05/Q-14/Q-15) | Collection APIs. |

## 15. API contract approval checklist

No item below is marked approved by this inventory. Use it for later contract review:

- [ ] Scope and routes trace to approved screen/capability; every route has Proposed, Contract Not Defined, or approved status clearly distinguished.
- [ ] Request/response DTOs, validation, success status codes, errors, retryability, and concurrency are documented.
- [ ] Auth identity/session, permission matrix, tenant/project checks, and resource ownership are approved.
- [ ] Correlation ID and safe error normalization are defined; secrets are redacted and never returned.
- [ ] List pagination, server filters, search semantics, sorting, count/continuation, and maximum limits are defined.
- [ ] Idempotency key placement/scope/lifetime, duplicate behavior, retry and cancel semantics are defined for side effects.
- [ ] Session/event stream specifies event schema/names/IDs/order/replay/reconnect/dedup/auth renewal and session/run correlation.
- [ ] File types/size/upload mechanism/validation/scanning/storage/index lifecycle/failure/retry/retention are approved.
- [ ] MCP catalog and transport, discovery, project binding, agent assignment, explicit tool allowlists, and safe diagnostics are approved.
- [ ] Credential metadata and write-only secret handling, vault reference, rotation/revocation, and least privilege are approved.
- [ ] Approval actions, approvers, durable checkpoint, decision identity/timestamp, expiry/comment/state, and audit are approved.
- [ ] Policy evaluation and effective Read/Suggest/Apply constraints are documented; UI/model never grants permission.
- [ ] Audit event fields, trace relations, immutability, retention, redaction, access, and export are approved.
- [ ] API contract owner(s) and Product/Architecture/Backend/Security/QA sign-off are assigned (Q-15).

## 16. Final findings and blockers

- The new `vGPT/` project is greenfield and contains no backend, API, OpenAPI, DTOs, database schema, authentication implementation, or successful endpoint tests. Therefore no API is Existing or Partial; no route is claimed implemented or tested.
- The specification’s Section 3 contains 18 defined screens. This inventory covers all 18, plus Global activity, Administration, and General/AI/Runtime settings named in Section 2 and the execution plan. Policies are separately called out even though Section 3 groups them with project settings.
- Routes in the screen definitions are source proposals, not approved contracts. The report reproduces route strings only where the source supplies them and marks other operations Contract Not Defined.
- Request/response requirements are limited to fields/operations named by source. Exact DTOs, success codes, error semantics, permissions, list conventions, SSE details, upload limits, MCP scope, approval rules, and retention are unresolved.
- Q-01 through Q-15 are included with API impact, unassigned owners, and blocking status. Q-03/Q-04/Q-05/Q-07/Q-08/Q-09/Q-10/Q-11/Q-12/Q-14/Q-15 materially block approval of affected API contracts.
- No application source code or prior discovery report was modified. No backend implementation or Phase 1 work was started.
