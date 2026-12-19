# vGPT Frontend Component Inventory

**Status:** Design inventory only. Component names are planning labels, not implemented React components. Responsibilities trace to Specification §4.2 and screen requirements in §3. No API contract is introduced.

| Component | Responsibility | Screens / areas |
|---|---|---|
| AppShell | Composes signed-in navigation, header and main page region. | All signed-in screens. |
| AppSidebar | Shows global navigation and project groups from §2, selected state and role-gated entries when authorization context is available. | All signed-in screens. |
| AppHeader | Shows tenant/project context, profile and notifications only as specified in §4.2; prevents context ambiguity. | All signed-in screens. |
| TenantContextSelector | Presents authorized tenant selection/context when available; does not claim a specific identity flow. | Dashboard, Projects, Global Activity, Administration. |
| ProjectContextSwitcher | Opens an authorized project context; selection change is explicit. | Project Overview and all project-scoped areas. |
| PageHeader | Page title, description, breadcrumb trail and primary/secondary actions. | All screens. |
| Breadcrumbs | Shows the current global/project hierarchy. | Project screens and detail pages. |
| ProjectSummaryCard | Displays project profile/status or project overview summary. | Dashboard, Projects, Project Overview. |
| MetricCard | Displays one backend-sourced summary count/status with optional link. | Dashboard, Project Overview. |
| HealthSummary | Summarizes agent/runtime and integration health using backend-provided labels. | Dashboard, Project Overview, Agents, MCP Integrations. |
| DataTable | Accessible table with headers, sorting/filtering/pagination hooks, row actions and empty state. Only applies behaviors specified for each screen. | Projects, Sessions, Runs, Agents, Documents, Repositories, Skills, Playbooks, MCP Integrations, Credentials, Approvals, Audit, Administration, Global Activity. |
| SearchInput | Labeled search field. | Projects, Sessions and other lists only where source specifies search. |
| FilterBar | Status/date/type/role filters matching each screen's specified filter set. | Projects, Sessions, Runs, Audit; other lists only if supported. |
| PaginationControls | Server-side page navigation when list contract supports it. | Projects, Sessions, Runs, Audit and other paginated lists. |
| StatusBadge | Text-first status presentation, optionally paired with icon/color. | Operational lists/details. |
| LoadingSkeleton | Reserves layout while screen data loads. This is the inventory name for the Skeleton in §4.2. | All screens. |
| EmptyState | Explains an empty result and offers only a source-supported next action. | All list and summary screens. |
| ErrorState | Shows safe failure, retry only if supported, and correlation reference when returned. | All screens. |
| AccessDeniedState | Explains unavailable access without exposing protected resource details. | Tenant/project/resource screens. |
| FormField | Label, control, helper text, required state when confirmed, validation message. | All create/edit/configuration forms. |
| FormSection | Groups related fields under a heading and description. | Project wizard, settings, Agents, Workflows, assets, MCP, Repositories, Credentials. |
| WizardStepHeader | Shows current setup step and progression without implying unsupported persistence. | Create Project wizard. |
| WizardActions | Back/Next/Create; Save Draft only if draft support is confirmed. | Create Project wizard. |
| ConfirmDialog | Confirms destructive/high-impact action and describes impact before proceeding. | Projects, Agents, Documents, Repositories, Playbooks, Skills, MCP, Credentials, Policies/settings. |
| Tabs | Switches between detail tabs named in the specification. | Runs, Documents, MCP Integrations; elsewhere only if specified. |
| DetailDrawer | Progressive disclosure for a selected record without leaving its list, if adopted in final layout. | List/detail patterns; placement requires review. |
| ExecutionTimeline | Renders backend-provided ordered run states/events; no client-inferred transitions. | Runs, Session/chat, Project Overview. |
| MessageTimeline | Displays conversation messages and supported execution updates. | Session/chat workspace. |
| MessageComposer | Text entry, attachment action and Send; idempotency is service behavior, not an invented UI state. | Session/chat workspace. |
| AttachmentPicker | Selects a file after approved type/size/scan requirements and upload mechanism exist. | Session/chat and Documents. |
| ApprovalReviewPanel | Presents request/action, risk, evidence, policy reason and decision controls when authorized. | Approvals, Runs, Session/chat. |
| DecisionForm | Approve/reject and comment where required by confirmed policy. | Approvals, Runs, Session/chat. |
| AgentCard | Displays agent role/configuration summary and health. | Agents, Dashboard, Project Overview. |
| ConfigurationEditor | Groups source-defined configuration fields and uses JsonEditor only where the final contract permits. | Agents, AI/Runtime Settings, Policies. |
| JsonEditor | Edits advanced JSON configuration only if the approved contract requires it; no arbitrary JSON fields are presumed. | Agents, project settings/policies. |
| WorkflowDefinitionEditor | Edits Mermaid or structured form after Q-09 confirms mode; includes validation/preview. No drag-and-drop designer. | Workflows. |
| WorkflowPreview | Presents workflow steps and a text alternative. | Workflows, workflow detail. |
| MarkdownEditor | Edits and previews Markdown content with safe rendering. | Skills; playbook prompt text as applicable. |
| PlaybookEditor | Edits prompt template and separate structured context schema. | Playbooks. |
| DocumentPreview | Shows original/converted content only when available and authorized. | Documents. |
| IngestionProgress | Shows backend-confirmed stage, failure stage and supported recovery action. | Documents, Project Overview. |
| RepositoryForm | Captures repository information and credential reference, never echoes secrets. | Repositories. |
| McpServerForm | Captures source-listed transport-dependent server fields and secret references. | MCP Integrations. |
| CredentialMetadataForm | Captures metadata; secret input is write-only and never rendered after save. | Credentials and repository/MCP selection forms. |
| AuditEventDetail | Shows safe event fields and related session/run references. Audit is a project Governance item. | Audit, Global Activity, Runs. |
| InlineNotice | Gives concise success or recoverable-error feedback without replacing page state. | All screens. |

## Component usage constraints

- DataTable, StatusBadge, ConfirmDialog, FormField, FormSection, SearchInput, FilterBar, MarkdownEditor, JsonEditor, ExecutionTimeline, EmptyState, ErrorState and Skeleton are named in Specification §4.2. Other inventory labels compose these responsibilities for listed screens.
- Screen descriptions use the inventory names for reusable components. Terms such as validation panel, status display and assignment controls describe sections or compositions of these components.
- Existing design-system/package dependencies must be inspected before implementation. This document does not add or upgrade packages.
- Authorization controls depend on backend-provided capabilities; hide/disable behavior and explanation need the approved role matrix (Q-04).
- Every asynchronous screen has loading, empty, error and permission-denied states. Per-screen details appear in vgpt-screen-design-specifications.md.
- No component communicates directly with a database, runtime, container or MCP server; browser uses the control plane only (Specification §§1.4, 7).

