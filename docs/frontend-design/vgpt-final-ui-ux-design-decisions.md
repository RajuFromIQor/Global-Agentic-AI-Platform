# vGPT – Global Agentic AI Platform

**One Platform. Infinite Possibilities. Intelligent Agents.**

## 1. Design finalization and approval boundary

This document consolidates the UI/UX design for human review. It records the selected design direction for the existing specification’s screens and navigation. It does not record stakeholder approval, implement a screen or establish an API contract.

vGPT is a global, multi-tenant AI platform for creating, configuring, orchestrating and managing intelligent agents. Software development is one supported use case. The current UI specification describes a project-scoped agent workspace. The broader vision does not add screens or workflows to this design.

### Source basis and approval evidence

| Source | Use |
|---|---|
| vGPT_Agentic_AI_UI_UX_Development_Review_and_Approval_Specification.docx v1.0 | §§1–4, 5–8 and Appendix A define scope, roles, navigation, screens, interactions, security and preliminary visual references. |
| vgpt-frontend-design-system.md | Visual tokens, responsive behavior and accessibility proposals. |
| vgpt-screen-design-specifications.md | Screen layouts, actions, state handling and screenshot conflicts. |
| vgpt-component-inventory.md | Reusable component responsibilities. |
| vgpt-navigation-and-routing-design.md | Navigation hierarchy and conceptual route labels. |
| vgpt-frontend-design-review.md | Coverage, unresolved items and prior validation limits. |
| docs/architecture/vgpt-architecture-decision-register.md | ARCH-01, ARCH-02, Q-03, Q-04 and related decisions. |

The project owner has explicitly approved ARCH-01, ARCH-02, Q-03, Q-04 and Group 2 (ARCH-03 through ARCH-06, Q-09 through Q-11). Q-03's exact identity direction is recorded in the Architecture Decision Register and its closure report. Q-04's approved five-role baseline and mandatory authorization boundaries are recorded in the Architecture Decision Register and `outputs/q-04-authorization-decision-closure.md`; configurable resource-level permission grants remain unresolved. The other supported approval scope remains company = tenant and multiple projects; project-specific execution isolation; company defaults with permitted project overrides; central orchestration; coordination of dependencies, handoffs, retries and approvals; and human approval for protected actions. ARCH-03 lifecycle, Q-09 authoring mode and Q-10 server/tool inventory remain unresolved. Detailed execution contracts, precedence and security controls remain open as noted in the register. Approval does not authorize implementation.

## 2. Product UI identity and design principles

- Use the full product name and tagline on product-identification surfaces where space permits. Use vGPT in the compact shell. The tagline is not repeated on operational pages.
- Use a light enterprise workspace with a stable sidebar, compact header, clear page title and primary action. Keep company and project context visible.
- Make the current scope, permissions, execution status and next available action understandable in text. Backend-confirmed state is authoritative.
- Prefer cards for summaries, tables for lists, forms for configuration and progressive disclosure for advanced settings. Avoid adding views to compensate for missing contracts.
- Keep sensitive content out of normal responses, notifications, browser storage and logs. Secret entry is write-only where supported.

### Visual design tokens

The following values adopt the existing proposal as a consistent design reference. Brand approval Q-06 and contrast verification remain outstanding.

| Role | Design value |
|---|---|
| Primary / hover | #5B45D6 / #4935B8 |
| Canvas / surface / muted surface | #F7F8FC / #FFFFFF / #F1F3F8 |
| Primary / secondary text | #202334 / #667085 |
| Border | #E4E7EF |
| Success / warning / danger / information | #16794B / #9A6700 / #B42318 / #175CD3 |
| Type | System sans-serif. Page title 24 px, section title 18 px, body and controls 16 px, table text 14 px, metadata 12–14 px. Use weight 600 for headings. |
| Spacing | 4 px base with 8, 12, 16, 24, 32 and 40 px increments. Use 16–24 px panel padding. |
| Icons | Lucide-style outline icons with consistent size and stroke. Pair unfamiliar or consequential actions with text. |

Use the documented React 19, Next.js 15, TypeScript, Tailwind CSS and shadcn/ui baseline for design mapping only. Lucide React and the other libraries in Specification §5.2 remain documented recommendations subject to the relevant decisions. No dependencies or versions are selected here.

## 3. Application layout

The signed-in shell has a sidebar, header and main content region. The header identifies the active company and, when a project is open, the active project. The main region begins with breadcrumbs, title and available actions. The sidebar shows global navigation and, after project selection, the project groups.

The browser communicates through the control plane. It does not connect directly to databases, runtimes, containers or MCP servers. Identity-specific login and session-expiry flows depend on Q-03.

## 4. Navigation structure

| Scope | Group | Items |
|---|---|---|
| Company | Global | Dashboard, Projects, Global Activity, Administration |
| Project | Workspace | Overview, Sessions, Runs |
| Project | Agents | Agents, Workflows |
| Project | Knowledge | Documents, Repositories |
| Project | Reusable assets | Playbooks, Skills |
| Project | Integrations | MCP Integrations, Credentials |
| Project | Governance | Approvals, Policies, Audit |
| Project | Configuration | General Settings, AI Settings, Runtime Settings |

Create Project is a destination under Projects. The chat workspace is a destination under Sessions. Run and resource details belong to their parent areas. The 20 supplied navigation labels are covered above. Audit is also present because Specification §2.2 explicitly includes it. The 18 detailed screen definitions include Audit and combine settings/policies in §3.16. Global Activity and Administration have navigation definitions without independent detailed §3 screens.

Breadcrumbs follow the current scope. Project pages show Projects, the selected project and the current area. Global Activity and Administration remain company-scoped. URL patterns and settings tab/subroute arrangements remain conceptual pending routing review.

## 5. Screen-by-screen decisions

The references below use the original specification’s §3 numbering. All actions remain subject to confirmed backend capability and authorization. The shared state rules in §11 apply to every screen.

| Screen | Layout, content and interaction |
|---|---|
| 3.1 Dashboard | Company summary cards for projects, agents, runs, approvals, failures and indexed documents. Recent projects/runs, pending approvals and health summaries link to permitted detail views. Create Project and overview actions follow permissions. |
| 3.2 Projects | Search and status/type filters above cards or a table showing name, description, stack, status, agent count and activity. Open, edit, duplicate, archive and delete where permitted. Confirm destructive impact. |
| 3.3 Create Project | Five-step wizard for identity/type/stack/environment, supported seed, repository/knowledge, initial agents and review. Validate each step. Back/Next/Create are explicit. Save/resume only if supported. Separate creation from authorized provisioning and show partial-failure recovery. |
| 3.4 Project Overview | Profile header and independent summaries for agent/runtime health, work, sessions/runs, knowledge and repositories. Link to Start Session, Add Document, Configure Agent, View Runs and Edit Settings when permitted. Show confirmed environment readiness only. |
| 3.5 Sessions | Searchable, filterable project session list with creator, times, status and active work count. New/Open and conditional Rename/Close actions. |
| 3.6 Session/chat | Session list, conversation/composer and optional work-context pane. Send/attach, stream updates and link to runs, approvals, artifacts and supported citations. Show intent, role and execution mode when supplied. Stop only if supported. Model text grants no permissions. |
| 3.7 Runs | Filterable queue and detail views for overview, timeline, output, tool activity, logs, artifacts and audit where authorized. Retry/cancel only when state and policy permit. Distinguish attempts and use backend status. |
| 3.8 Agents | Role cards or table with executor, supported work types, health, last execution and permitted assignments. Group configuration and resource settings in detail. Enable/disable and runtime lifecycle actions require explicit authorization and confirmed support. |
| 3.9 Workflows | List with version/status and definition editor plus preview. Show start, agent, condition, human approval and end nodes with a text alternative. Validate before publish. Mermaid/structured authoring mode remains Q-09. No drag-and-drop designer. |
| 3.10 Documents | Project list and upload metadata form. Detail shows authorized original/converted content, version history and backend-confirmed ingestion stage. Retry only if supported. Show safe failure stage and never mark indexed before confirmation. |
| 3.11 Repositories | List provider, organization/project, repository, branch, credential reference, connection and last sync. Add/edit/test/remove where supported. Never echo secret values. |
| 3.12 Playbooks | Catalog and detail editor for work type, version, roles, prompt template and separate context schema. Preview/validate before publish. Display publication state and confirm deletion. Treat content as untrusted. |
| 3.13 Skills | Catalog and Markdown editor with safe preview, category, roles, version and status. Create/edit/publish/delete as authorized. Only approved skills may be assigned to production agents. |
| 3.14 MCP Integrations | Server catalog and detail sections for tools, configuration, bindings, assignments and safe logs. Test/discover, bind and assign as distinct actions. Discovery does not authorize a tool. Show project/agent allowlists. |
| 3.15 Credentials | Metadata list and write-only entry when permitted. Show reference metadata, status and rotation time where available. Rotate/revoke/test only where supported. Never return a stored secret. |
| 3.16 Project settings/policies | Policies under Governance; General, AI and Runtime under Configuration. General shows profile, stack and environment. AI shows authorized provider/deployment reference, budget, timeout and fallback. Runtime shows supported workspace/resource settings. Policies show Read/Suggest/Apply and allowed actions. Save/Reset/Confirm Profile remain server-authorized. |
| 3.17 Approvals | Queue and detail panel with requester, action, target, risk, evidence, policy reason, expiry and status. Approve/reject only with permission and comment where required. Do not reuse expired or superseded decisions. |
| 3.18 Audit | Search/filter event table and safe detail with actor, scope, action, resource, decision, outcome and correlation/work ID. Link to authorized runs/sessions. Export only if approved. |

Global Activity lists permitted cross-project runs/events in the selected company. Administration contains authorized tenant users and settings within the source’s administrative scope. Keep company administration separate from project settings. No new administration mutations or screens are defined.

### Layer C settings in existing destinations

Use the wizard, Overview and existing settings sections for project configuration and readiness. Show frontend/backend/database stack, cloud provider, runtime and environment as distinct concepts when the approved contract exposes them. Show company defaults and permitted project overrides with their origin when supported. Platform constraints and tenant policy cannot be relaxed by project values. No provider catalog, provisioning button or environment-management screen is established by this design. ARCH-03 and ARCH-04 details remain dependencies.

## 6. User journeys

1. **Company and project selection** — Authenticate through the approved flow, choose an authorized company, view Dashboard or Projects, then open an authorized project. Switching company clears the old project and its data.
2. **Project onboarding** — Start Create Project, enter identity and stack, select only supported seed/resources/agents, review validation and confirm. Show separate provisioning status where applicable. Preserve recoverable input without assuming draft resume.
3. **Agent-assisted work** — Open Sessions, submit a request, follow streamed activity and inspect Runs. Show a protected action in Approvals when required. Return to the run after the recorded decision. A reconnect must not resubmit work.
4. **Knowledge and integrations** — Upload an allowed document and follow confirmed ingestion stages. Configure an authorized repository or MCP binding using credential references. Discovery and assignment remain separate.
5. **Configuration and governance** — Edit only permitted project settings, review impact, save or confirm, and inspect authorized audit events. Company defaults are visible separately from project overrides where supported.

## 7. Reusable component standards

| Component family | Standard |
|---|---|
| AppShell, AppSidebar, AppHeader, context selectors | Consistent scope labels, selected navigation, keyboard access and explicit switching. |
| PageHeader, Breadcrumbs, summary cards | One page title and clear primary action. Cards link only to authorized destinations. |
| DataTable, SearchInput, FilterBar, PaginationControls | Semantic headers, labeled filters and row actions. Server-backed filtering/pagination where supported. |
| FormField, FormSection, WizardStepHeader, WizardActions | Visible labels, source-defined requirements, field errors and preserved input. |
| ConfirmDialog, DecisionForm, ApprovalReviewPanel | Describe impact, target and evidence. Focus stays in the dialog and returns to the initiating control. |
| StatusBadge, ExecutionTimeline, IngestionProgress | Text plus color, using confirmed backend states. Distinguish unknown, pending and failed. |
| MarkdownEditor, WorkflowPreview, ConfigurationEditor | Safe rendering and validation. Use structured editing only for approved fields and expose a text workflow alternative. |
| CredentialMetadataForm, RepositoryForm, McpServerForm | Reference-only selection after write-only entry. Redact diagnostics and restrict configuration fields. |
| LoadingSkeleton, EmptyState, ErrorState, AccessDeniedState, InlineNotice | Consistent safe feedback without exposing protected details. |

Component names describe reusable design responsibilities. They do not establish implemented components or library choices.

## 8. Responsive standards

Use the following layout rules as design targets. Exact breakpoints require viewport testing and UX review.

- **Desktop** — Persistent sidebar and header. Use multi-column summaries and the three-area chat layout where space permits.
- **Tablet** — Collapse navigation into a labeled drawer or compact rail. Keep company/project context visible. Reflow cards and forms to available width.
- **Mobile** — Use one-column forms and stacked summaries. Keep navigation and context reachable from the header. Stack chat areas or switch between them without losing the draft.
- Tables may scroll horizontally with labeled regions when necessary. Keep status and actions discoverable. Dialogs fit the viewport and support keyboard dismissal.
- At 320 CSS px and at 200% zoom, essential controls and text remain usable without page-level horizontal overflow. Verify separately from intentionally scrollable data tables.

## 9. Roles and permission visibility

The project owner has approved these five baseline roles. Specific action and resource-level grants remain configurable and unresolved; role membership alone must not imply broader access than the approved boundaries.

| Role | UI visibility guidance |
|---|---|
| Platform Admin | Global platform administration. No automatic customer project data access. |
| Company Admin | Company and tenant administration; company membership does not automatically grant access to every project. |
| Project Admin | Administration of explicitly accessible projects; project membership does not automatically grant access to every resource. |
| Project Member | Authorized operations within explicitly granted project and resource scope. |
| Viewer | Read-only access to explicitly granted scope. |

Use backend-supplied capabilities for action visibility. Hide inaccessible navigation and avoid revealing inaccessible resource names. Disable an available action with a safe reason when state prevents use. A denied request displays a safe denied state. These are UX rules and do not grant access.

## 10. Company and project context

- A user may select among authorized companies. Each company may have multiple independent projects.
- Selecting a company clears project selection, project-scoped caches and pending submissions. Warn before discarding unsaved work where supported.
- Selecting a project updates breadcrumbs and all content together. Never send a draft against a previously selected context.
- Company defaults belong to company administration. Project settings show only permitted overrides and effective values where supplied. A default cannot grant resource access.
- Project execution, repository, knowledge, MCP and credential references remain scoped to the active project. Show safe health and status information. Do not display raw secrets, privileged tokens or sensitive runtime diagnostics.

## 11. Shared states and accessibility

| State | Behavior |
|---|---|
| Loading | Reserve layout with a skeleton. Load independent widgets separately. |
| Empty | Explain no data or no matching results. Offer only an authorized, supported next action. |
| Error | Show a safe message and correlation reference if available. Preserve form input and offer retry only where safe. |
| Success | Confirm only after backend acknowledgment. Long operations keep a visible progress state. |
| Permission denied | Explain access is unavailable without exposing protected resources. |
| Approval required | Show the action, target, risk, expiry and permitted review action. Wait for a durable decision. |
| Disconnected | Identify stale streaming data and reconnect safely without duplicating work or events. |

Use semantic landmarks and heading order, labeled controls, visible focus, keyboard navigation and logical focus return. Associate errors with fields and announce status changes. Provide table headers, accessible action names and a text alternative for workflow diagrams. Status cannot depend on color alone. Respect zoom and verify text/control contrast against WCAG AA targets. Display timestamps in the user’s locale while retaining server UTC values.

## 12. Conflicts, dependencies and unresolved decisions

| Reference | Open item |
|---|---|
| ARCH-01, ARCH-02 | Owner-approved direction is one company per tenant, multiple projects, and isolated project-specific execution. Membership enforcement, sharing, trust boundary and isolation mechanism remain open. |
| Q-03 | Owner-approved direction is Microsoft Entra ID with OIDC Authorization Code Flow + PKCE, secure HTTP-only web-session cookies, ASP.NET Core API token validation/authorization, provider-neutral OIDC integration and separate user/project workload identities. Verify Entra licensing and tenant capabilities before deployment; no licence is assumed. |
| Q-04 | Approved baseline: Platform Admin, Company Admin, Project Admin, Project Member, Viewer, with the mandatory company/project/resource boundaries and API enforcement rules. Configurable resource-level grant values and role/action/scope mappings remain unresolved; do not infer permissions. |
| Q-06 | Branding, numeric tokens and responsive details need review. The visual values here are design targets. |
| Q-07 | MVP priority, including Approvals, Global Activity and Administration, remains unrecorded. P0/P1 labels do not establish final inclusion. |
| Q-08 | File types, limits, scanning, storage and failure rules remain conditional. |
| ARCH-03 | Owner states approval, but the selected provisioning and lifecycle outcome is not recorded. |
| ARCH-04 | Company defaults and permitted project overrides are approved in principle; exact precedence, locking and propagation remain open. |
| ARCH-05, ARCH-06 | Central orchestration and coordination of dependencies, handoffs, retries and approvals are approved directions. Agent contracts, scheduling, retries, recovery and resume semantics remain open. |
| Q-09 | Owner states approval, but Mermaid vs structured workflow authoring is not selected in the available record. |
| Q-10 | Owner states approval, but first-release MCP servers/tools and transport are not listed. |
| Q-11 | Human approval for protected actions is approved in principle; action inventory, approvers, expiry and checkpoint policy remain open. |
| Q-12 | Retention, deletion, audit and export require policy decisions. |
| Q-13, Q-14 | Provider/runtime support, deployment environments, performance and event replay targets remain open. |
| ARCH-07 | AI model strategy affects displayed provider/deployment choices; this decision remains proposed for review. |
| ARCH-08, ARCH-09 | Delivery authority and data model remain proposal-level. UI must not imply production deployment or schema approval. |
| Q-02, Q-05 | Frontend version compatibility and future API contracts require separate verification. No proposed URL is an implemented route. |

The specification calls draft save/resume conditional in §3.3 while §8.1 describes a draft project and confirmation. A draft record does not establish resumable wizard behavior. The plan’s phase priorities do not settle MVP scope. The original screenshot associations are preliminary. IMG_6357, IMG_6359, IMG_6360, IMG_6361, IMG_6366, IMG_6368, IMG_6375, IMG_6379 and IMG_6380 have mapping or legibility questions recorded in Step 1. Source text governs the design.

## 13. UI approval acceptance criteria

These are proposed review and test criteria. No application or runtime test was performed.

- Review all 18 §3 definitions and all 20 supplied navigation labels. Confirm the additional source-defined Audit item remains under Governance.
- Walk through two companies and multiple projects per company. Switching context clears stale data and prevents a submission to the old project.
- Review the wizard, project overview and settings with inherited, overridden, locked and invalid values. Confirm readiness and permission states use backend evidence.
- Review all six source roles against the approved action matrix once available. Deny unauthorized reads and mutations and prevent secret disclosure in responses, logs and browser storage.
- Review loading, empty, error, success, denied and approval-required states across all screens. Confirm no unconfirmed operation is shown as complete.
- Review desktop, tablet and mobile layouts, keyboard-only flows, focus return, labels, status text, contrast and reflow.
- Verify workflow preview has a text alternative, discovered MCP tools remain ungranted, and protected actions cannot be resumed using an expired or altered decision.
- Obtain Product, UX, Architecture, Security and QA review of the unresolved items and record outcomes separately before implementation.

## 14. Validation summary

Coverage is **18/18 detailed screen definitions** and **20/20 supplied navigation labels**, plus the source-defined Audit item. Global Activity, Administration and the three Configuration views are described through their navigation and shared settings requirements. No additional screen is introduced.

The design consolidates existing proposals. Branding tokens, role/action visibility, route paths, provider choices and runtime contracts remain subject to the decisions above. Only this documentation file is created. No architecture approval status, database design, API contract, source specification, application code or infrastructure is changed. Awaiting review before frontend development.
