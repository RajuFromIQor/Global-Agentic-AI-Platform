# vGPT product-wide architecture gap analysis

## Assessment status

This is a separate discovery assessment for review. It does not approve or change the existing specification, baseline or database proposal. The product-wide expectations below come from the additional review request. Where they extend beyond the documented vGPT scope, they remain decisions for approval.

**Conclusion** — The proposed design provides a useful tenant/project foundation and records for project-scoped agents, workflows, execution and governance. This review evaluates software development as one use case of vGPT – Global Agentic AI Platform. The design does not yet demonstrate complete, reusable support for that use case across independent companies. In particular, organization semantics, enforceable isolation, reusable asset distribution, orchestration execution semantics and end-to-end software lifecycle coverage remain unproven. The 43-table proposal has not been executed or validated against a running system.

## Evidence and boundaries

| Reference | Material | Use |
|---|---|---|
| S | vGPT_Agentic_AI_UI_UX_Development_Review_and_Approval_Specification.docx, §§1, 2, 3, 7–8, 12 | Product scope, navigation, screen behavior, lifecycle controls and open questions |
| P | vGPT_Agentic_AI_Development_Execution_Plan_Final.docx, §§2–8 | Documented technology baseline and platform delivery phases |
| D | docs/database/vgpt-database-design.md and vgpt-postgresql-ddl-proposal.sql | Proposed entities, columns and constraints |
| R | docs/database/vgpt-database-design-review.md, vgpt-entity-relationship-diagram.md and vgpt-database-screen-mapping.md | Proposal limitations and screen mapping |
| B | docs/discovery/phase-0-step-3-api-capability-inventory.md and phase-0-step-4-decision-register-and-baseline.md | Greenfield status and unresolved decisions |
| F | README.md and docs/discovery/phase-0-step-2-project-foundation.md | Existing scaffold and baseline context |

Paths are relative to vGPT/. The named DOCX sources were supplied in Downloads and their text was available in the workspace review extracts. This is a static document assessment. No database was connected, SQL executed or runtime behavior tested. The scaffold is not evidence of implemented services, agents, authorization or deployment. Table and field names below refer to the proposal.

## Coverage against the requested product expectations

| # | Expectation | Assessment | Evidence and limits |
|---|---|---|---|
| 1 | Independent companies with tenant, organization and project boundaries | Partial in proposal | D: tenants, users, tenant_memberships, projects and scoped foreign keys support tenant separation structurally. No distinct organization entity or hierarchy is defined. Whether a tenant represents a company or contains multiple organizations is unresolved. Backend enforcement is unimplemented. |
| 2 | Multiple software projects per company | Supported structurally | D: projects.tenant_id references tenants; project identity and name uniqueness are tenant-scoped. Memberships link users to projects within a tenant. Creation authorization and operational behavior are not demonstrated. |
| 3 | Different stacks, architectures and lifecycles per project | Partial in proposal | D: projects has technology_stack, project_type and environment, with project_settings and workflow_versions for configuration. No explicit architecture or lifecycle definition and version binding establishes how distinct lifecycles execute. S §§3.4, 3.9, 3.16. |
| 4 | Independent specialized agents across development disciplines | Partial in proposal | D: agents.role_name, agent_versions, supported_work_types, runtime configuration and assignments allow differentiated definitions. S §3.8 describes configuration. No approved catalog or demonstrated implementations establish requirements, architecture, UI/UX, frontend, backend, database, testing, security, DevOps and documentation specialists. |
| 5 | Central orchestration of dependencies, handoffs, retries and approvals | Partial in specification and proposal | S §§3.6–3.9, 3.17 describe decisions, handoffs, run details and approvals. D: workflow_versions, agent_runs, run_steps, run_events and approval_requests capture parts of execution. No explicit persisted workflow-version/run relationship, step dependency or handoff edges, retry lineage or approval-to-step resume binding is established. |
| 6 | Greenfield development through deployment and maintenance | Partial coverage | S §§3.6–3.18 cover work requests, repositories, knowledge, workflows and governance. D includes run artifacts and project configuration. P §8 describes platform release activities. Neither that release plan nor generic run records establish user-project deployment, release tracking or ongoing maintenance workflows. |
| 7 | Reuse across projects without unauthorized data sharing | Partial within a tenant | D: tenant-scoped MCP servers and tools can be bound and allowlisted per project. Agents, workflows, skills and playbooks are project-scoped. No shared asset catalog, distribution grant or source-version provenance is defined for them. No cross-tenant sharing is established or assumed. Authorization must be enforced at access and execution time. |
| 8 | Support from the proposed 43-table database design | Partial, proposal only | D contains 43 CREATE TABLE declarations. R records scope constraints and unresolved security and lifecycle decisions. The schema represents many platform records, but cannot by itself prove runtime isolation, specialization, orchestration or full lifecycle support. |

## Architecture gaps and decisions

The priorities below are assessment recommendations for review, not approved changes. References to Step 4 questions use the existing decision register. New questions have no assigned register number.

### High priority — company boundaries and authorization

- Decide whether tenant and organization are synonymous or whether multiple organizations can exist within a tenant. No separate organization table appears in D. Define ownership, membership and administrative visibility before treating the boundary as confirmed.
- D uses tenant/project foreign keys on most owned records, but several actor references point only to users. Role assignments do not enforce that roles match tenant or project scope. Nullable project scope on audit events can bypass composite references when scope is absent. Decide how these invariants are enforced and verified. R, Security and isolation review; Step 4 Q-03 and Q-04.
- Acceptance evidence would include independent-company access denial, cross-project denial within one company, role-scope tests and actor/audit scope checks. No such runtime evidence exists in the scaffold.

### High priority — orchestration and approvals

- Decide how a run identifies the exact workflow and agent versions used, how dependencies and handoffs are represented, and how retries, cancellation and recovery are recorded. Sequence numbers in run_steps do not establish a dependency graph. Workflow definitions may contain structured data, but their execution semantics are unresolved. D: workflow_versions, agent_runs, run_steps, run_events. S §§3.7, 3.9. Step 4 Q-09 and Q-14.
- Decide the binding between a protected action, its approval and the precise step that may resume. D links approvals to a run and policy version but does not explicitly bind a step or action version. Resolve decision authority, concurrency, expiry and replay behavior. S §§3.16–3.17; Step 4 Q-11.
- Acceptance evidence would trace a multi-agent run through dependency ordering, a failed attempt, a retry and a human decision without executing an unapproved action.

### High priority — reusable assets and isolation

- Decide which assets may be shared, at what scope, by whom and with what version and revocation rules. Project-owned agents, workflows, playbooks and skills have no explicit shared catalog or distribution relationship. Tenant MCP binding and tool authorization offer a narrower reuse pattern. D: agents, workflows, playbooks, skills, mcp_servers, project_mcp_bindings and project_mcp_tool_authorizations.
- D: agent_skill_assignments and agent_playbook_assignments constrain versions to the project but do not ensure that the selected version belongs to the selected skill or playbook. Decide how to enforce that invariant.
- Keep project credentials, documents and execution data outside any shared definition unless access is explicitly authorized. Decide whether any cross-company sharing is in scope at all. Acceptance evidence would show authorized reuse of a definition, denied access to another project's data and revocation behavior. Step 4 Q-04, Q-10 and Q-12.

### High priority — end-to-end lifecycle scope

- Decide whether vGPT is expected to manage user-project deployment and maintenance, and define the boundary between orchestrating external actions and owning their lifecycle. D has no explicit release, deployment or maintenance records. Project settings and artifacts can hold information but do not establish lifecycle transitions or traceability.
- Decide what evidence connects requirements, design, code, tests, security review, deployment and subsequent maintenance. P §8 concerns releasing vGPT itself. S §1.4 excludes unapproved integrations and automatic production changes. Any expansion requires product and security approval. Step 4 Q-07, Q-11, Q-13 and Q-15.
- Acceptance evidence would trace one greenfield project from an approved requirement through release and a maintenance change, with policy and approval boundaries visible. This is a proposed validation scenario.

### Further decisions — project variation and specialists

- Decide which project-specific architecture and lifecycle information must be structured, versioned and enforced. D's technology_stack and JSON configuration allow variation in stored values but do not establish a lifecycle contract. S §§3.9 and 3.16; Step 4 Q-07 and Q-09.
- Determine which of the ten requested specialties are required, their inputs, outputs, tool permissions and handoff expectations. Generic role_name and configuration fields can describe agents but do not demonstrate independent specialist behavior. Do not treat the requested specialty list as an approved agent catalog. S §3.8; D: agents, agent_versions, agent_runtime_configs.
- Acceptance evidence would show two projects with different approved stack/lifecycle configurations and demonstrate each required specialist's bounded responsibilities. The required scenarios and release scope remain open.

## Database proposal assessment

The 43-table proposal spans identity and membership, project settings and policy versions, agent and workflow versions, playbooks and skills, credentials and MCP, repositories, sessions, runs, knowledge, approvals and audit. The count is a proposal inventory, not proof of completeness. D and R describe the proposed relationships and limits.

| Area | What is represented | What remains unverified |
|---|---|---|
| Company and project | Tenants, memberships, projects and role assignments | Organization semantics, permission matrix and enforced isolation |
| Project variation | Stack array, project settings, policy and workflow definitions | Architecture/lifecycle contracts, validation and execution |
| Specialists | Agent versions, role labels, runtime configuration and assignments | Approved specialists, independent execution and boundaries |
| Coordination | Runs, ordered steps, events, artifacts, approvals and decisions | Workflow binding, dependency edges, handoffs, retry/resume semantics |
| Software lifecycle | Repositories, sync jobs, documents and run artifacts | Release/deployment/maintenance ownership and artifact traceability |
| Reuse | Tenant MCP catalog with project bindings and allowlists | Shared definitions for other assets, provenance and revocation |
| Governance | Policy versions, approval decisions and audit events | Authorization, immutable audit behavior, redaction, retention and decision concurrency |

The DDL proposes relational constraints only. RLS is not enabled, roles lack a permission matrix, and JSON fields do not define approved contracts. No schema changes are proposed for execution here. The existing design review explicitly marks the database design as not approved.

## Layer C — project-specific execution environment

### Requirement and assessment

The additional Layer C request defines each company as a tenant and requires multiple independent projects per tenant. Each project needs a configurable, isolated execution context with its own stack, runtime configuration and access boundaries. The request is for analysis and approval review only. Whether separate organizations can exist inside a tenant remains open if that distinction is needed later.

The examples illustrate variation across projects and companies. React, Next.js and Angular describe frontend choices, .NET, Node.js and Java describe backend choices, Azure and AWS describe cloud providers, and Kubernetes describes a runtime/orchestration option that may operate on different infrastructure. No database engine or deployment target is specified in the examples. The examples do not establish an approved catalog or compatibility matrix.

**Assessment** — The current specification already includes tenant selection, project listing and creation, stack and environment fields, project settings and project-scoped agents, repositories, knowledge and integrations. The proposal has useful scope keys. Neither establishes a complete isolated execution environment, stack validation, inherited defaults or build/test/deployment execution. The existing scaffold does not implement these controls.

### UI gaps and changes for review

| Requested UI | Existing coverage | Change to evaluate |
|---|---|---|
| Company selection | S §§2.1, 3.1 and 3.3 describe tenant context and selection. | Make company/tenant terminology consistent. Show only authorized choices and clear the active project when switching companies. |
| Project list and creation | S §§3.2–3.3 cover listing and wizard. | Show projects for the active company and scope creation to it. Confirm the creation and environment-readiness boundary before showing provisioning status. |
| Project type | S §3.3 includes project type. | Determine whether types are free text or controlled choices and whether they affect defaults. No type catalog is approved here. |
| Frontend, backend and database | S §§3.3, 3.4, 3.16 show stack information. | Evaluate separate structured selections and validation for each category, including versions if required. A single stack list does not distinguish the categories. Decide whether multiple selections per category are needed. |
| Cloud and runtime | S §§3.3, 3.16 include environment and AI/runtime settings. | Distinguish cloud provider, deployment target and execution runtime. Decide allowed combinations and whether a project can use multiple targets. No provider or runtime is selected by this report. |
| Project environments | S §3.16 includes project settings. | Evaluate a view of project-specific configuration and readiness. Define environment names, sensitive fields and whether build/test/deployment settings belong in the existing views before proposing additional screens. |
| View and update stack | S §§3.4, 3.16 and docs/frontend-design/vgpt-screen-design-specifications.md §§2.4, 3.3 describe display and editing. | Evaluate permission-aware updates, validation, pending changes and the effect on active runs. Decide approval and versioning rules for changes. |
| Active company and project | S §2 requires visible context and safe switching. | Preserve both labels throughout project views. Clear stale data and prevent a submission from using a previously selected context. |

These are design change candidates for the existing views. The frontend design files and specification remain unchanged. Existing loading, empty, error and permission-denied states need validation against the new selection and configuration flows.

### Architecture changes for review

- **Execution boundary:** Define what isolation means for each project’s files, processes, network, runtime identities and resource limits. Distinguish the shared vGPT control plane from project workloads. Decide whether isolation is logical, runtime-level or both, and how environments are created, checked and retired. The request does not authorize provisioning.
- **Configuration:** Define a versioned project execution profile covering the stack, runtime/deployment target and build/test/deployment settings. Decide which settings are required and how compatibility is validated. Record the effective profile used by a run so later edits do not silently change in-flight work.
- **Defaults and overrides:** Define company defaults, project override permissions, precedence and effective-value visibility. Decide whether a default change propagates to existing projects and how protected settings are locked. No inheritance behavior is currently approved.
- **Scoped execution:** Bind agent configuration, workflows, repositories, knowledge, integrations and credential references to the authorized project context throughout orchestration and tool execution. Determine how project-specific agents and workflows reference reusable definitions without inheriting private data.
- **Build, test and deployment:** Define whether vGPT records, requests or executes each operation, how target environments are selected, and how approvals and results relate to a run. Separate deployment of user projects from deployment of the vGPT platform described in P §8. Existing S §§3.7, 3.9, 3.11, 3.16–3.17 do not establish these execution contracts.
- **Validation:** Proposed evidence includes two projects in the same tenant using different stacks, two independent tenants, concurrent runs with different profiles, and a profile change while a run is active. Verify that neither runtime data nor credentials cross project boundaries.

### Database proposal changes for review

| Current proposal in D | Gap | Candidate data requirement |
|---|---|---|
| projects.technology_stack, project_type, environment | Free-form stack and a single environment do not express component roles, compatibility or multiple targets. | Represent structured stack components and environment/target configuration if approved. Decide versioning and uniqueness rules. |
| project_settings.config and policy_versions | JSON can hold settings but does not establish a validated profile, inheritance or effective values. | Represent company defaults, project overrides and the effective configuration with provenance and versions. Decide which data needs explicit constraints. |
| agent_runtime_configs and workflow_versions | Project scope exists, but no explicit execution-profile version is bound to a run. | Record the configuration/version used by each run and its relationship to workflow and agent versions. |
| repositories, documents, ingestion_jobs, mcp_servers and project_mcp_bindings | Project-scoped data and tenant MCP bindings are present. | Confirm scope constraints for environment associations and explicit project access to shared resources. |
| credential_metadata and agent_credential_assignments | Project-scoped credential references exist. | Define environment-specific reference scope and authorized use without storing raw secret values. Determine rotation and revocation behavior. |
| agent_runs, run_steps, run_artifacts and approval_requests | Execution history exists without an explicit build/test/deployment target or profile binding. | Determine what operation results, target identity and approval lineage must be retained. |

These are logical data needs for review. They do not prescribe new tables or changes to the 43-table proposal. No DDL was changed or executed.

### Security changes for review

- Enforce tenant and project authorization on every read, write, run, retrieval, repository operation and tool invocation. Verify ownership server-side even when the UI supplies a selected context. Apply least privilege to users and workload identities.
- Isolate project execution storage, credentials and network access. Determine resource limits and cleanup for untrusted builds and tools. Evaluate whether shared infrastructure can meet the approved threat model.
- Resolve secrets only for authorized workload identities and specific project/environment uses. Keep values out of UI responses, logs, events, shared definitions and reports. Define rotation, revocation and audit evidence.
- Distinguish company defaults from grants. A default must not grant access to another project's resources. Require explicit authorization for shared tools and constrain retrieval and repository access to approved scope.
- Determine which profile changes and deployment actions require approval, who may approve, and how approval is bound to the specific target and action. Audit changes and denied access with redacted context.
- Validate cross-tenant and cross-project denial, credential misuse prevention, stale-context submission, unauthorized tool use and access after revocation. These checks are proposed acceptance evidence.

### Layer C open decisions

1. What level of project isolation is required for compute, network, storage and identities, and what may be shared?
2. Which stack components, versions and cloud/runtime combinations are supported? Who maintains the compatibility rules?
3. Which project environments and deployment targets are required, and who owns their lifecycle?
4. Which company defaults may projects override, how do changes propagate, and which settings are locked?
5. Does vGPT execute build, test and deployment operations or only coordinate and record them? What production actions require approval?
6. How should configuration changes affect running work, historical runs and rollback?
7. How are project-specific credentials issued, scoped, rotated and revoked?
8. What data retention, cost limits and capacity expectations apply to project environments?

Related existing decisions include Step 4 Q-04, Q-07, Q-09 through Q-14. Layer C decisions remain unapproved and have no assigned register numbers. The earlier company-boundary question is narrowed by the new requirement that a company is a tenant.

## Approval questions

1. Is a tenant a company, or must it contain separately managed organizations?
2. Which isolation and permission rules must apply to users, agents, service identities and audit records?
3. Which project architecture and lifecycle variations must be executable in the first release?
4. Which specialist agents and reusable assets are in scope, and who may publish or consume them?
5. What orchestration, retry, recovery and approval semantics are required?
6. Does deployment and maintenance mean tracking external work, executing it, or both?
7. Is cross-company reuse permitted for any asset, and what data must remain private?
8. Which of these requirements warrant changes to the 43-table proposal after review?

Existing related decisions remain open in Step 4 Q-03, Q-04, Q-07, Q-09 through Q-15. The questions above have no assigned owners or approval status beyond this review request.

## Review outcome

The proposal supports a multi-tenant, multi-project foundation in structure. Product-wide readiness remains unverified until the open boundaries, lifecycle scope and execution semantics are approved and demonstrated. No existing designs or application source files were changed for this assessment. No SQL was executed. Awaiting review and approval.
