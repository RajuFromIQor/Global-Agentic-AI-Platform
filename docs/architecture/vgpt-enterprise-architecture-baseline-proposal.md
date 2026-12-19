# vGPT enterprise architecture baseline proposal

## 1. Status and scope

**Proposal for review. No architecture decision is approved by this document.** The requested principles are the basis for this proposal. The detailed component boundaries, precedence rules, execution contracts and deployment mappings below require review. This document does not revise the UI specification, frontend designs or 43-table database proposal.

vGPT – Global Agentic AI Platform enables individuals and organizations to create, configure, orchestrate and manage intelligent AI agents for workflows across business, technology and everyday operations. Its tagline is “One Platform. Infinite Possibilities. Intelligent Agents.” Software development is one use case. This proposal examines the project-scoped execution and software-delivery use case within that vision.

One company is one tenant. A tenant may own multiple projects, each with its own stack, execution configuration, resources and access rules. A project is not a tenant. Platform hosting and the hosting targets of a customer's projects are separate decisions.

The proposal covers the platform control plane, project execution plane (Layer C), software-delivery lifecycle coordination, security, data and operations. It does not authorize infrastructure creation or implementation. Automatic production changes remain subject to explicit policy and human approval.

## 2. Evidence and decision status

| Source | Basis for this proposal |
|---|---|
| UI/UX Development Review and Approval Specification v1.0, §§1–3, 5–8, 12–13 | Project-oriented workspace, control-plane boundary, screen requirements, security and open questions. Document control says draft/pending sign-off despite its use as the requirements source. |
| Development Execution Plan v1.0, §§2–8, 9, 11 | Technology baseline, delivery phases, acceptance checks and release process for vGPT. The plan describes a final baseline, while sign-off evidence remains pending. |
| docs/discovery/phase-0-step-2-project-foundation.md and parent workspace Step 1 and repository assessment | Greenfield scaffold and review limitations. An unrelated order-management candidate is not evidence of a vGPT implementation. |
| docs/discovery/phase-0-step-3-api-capability-inventory.md | No implemented vGPT API contract, OpenAPI or runtime verified. Source routes are illustrative. |
| docs/discovery/phase-0-step-4-decision-register-and-baseline.md | Q-01 and Q-05 narrowly record greenfield facts. Other decisions and the Phase 0 exit gate remain open. Azure and additional tools are proposals. |
| docs/frontend-design/ | Five design documents cover the specified views and conditional interactions. Routes, branding and permission details remain proposals. |
| docs/database/ | Design, screen mapping, ER diagrams, review and unexecuted PostgreSQL DDL proposal describe 43 tables. The review marks the design not approved. |
| docs/architecture/vgpt-product-wide-architecture-gap-analysis.md | Product-wide gaps and Layer C analysis, including the distinction between project execution and platform deployment. |
| Current user requirements | Company equals tenant, independent project environments and explicit company-default/project-override precedence are required for this proposal. Broader lifecycle and reuse details are proposed for review. |

Paths are relative to vGPT/ unless identified as parent workspace material. This is a static review of documents and scaffold, with no running environment, tested API or database behavior. Source screen requirements remain authoritative for existing UI scope. Any additions to screen scope need separate approval.

## 3. Enterprise overview and logical components

The proposed control plane manages identities, configuration, authorization, policy, orchestration and evidence. Layer C performs bounded project work using only the project context and scoped resources granted to that work. The browser talks to the control plane only.

```mermaid
flowchart TB
  U[Authorized users] --> UI[vGPT console]
  UI --> CP[Shared control plane]
  subgraph Control[Control plane]
    CP --> IAM[Identity and authorization]
    CP --> CFG[Tenant and project configuration]
    CP --> ORCH[Orchestrator and run state]
    ORCH --> POL[Policy and approvals]
    ORCH --> DIS[Scoped dispatch]
    CP --> DATA[Platform metadata and audit]
    ORCH --> DATA
    POL --> DATA
  end
  subgraph C[Layer C — isolated project execution]
    A[Project A workers and agents]
    B[Project B workers and agents]
  end
  DIS --> A
  DIS --> B
  A --> RA[Project A resources]
  B --> RB[Project B resources]
  A --> EV[Scoped results and events]
  B --> EV
  EV --> ORCH
```

The two projects may belong to the same company or different companies. The diagram denotes logical boundaries and authorized communication, with no assumption that each project requires a dedicated cluster or physical database. Shared infrastructure must satisfy the approved isolation threat model.

| Component | Proposed responsibility |
|---|---|
| Console | Tenant/project selection, configuration and review of runs, approvals and audit. Displays backend-confirmed state. |
| Identity and access | Validate identity, resolve active memberships and evaluate resource-level permissions. |
| Configuration | Manage project profiles, company defaults, overrides, versioned policies and effective configuration. |
| Orchestrator | Classify requests, select an allowed workflow, schedule dependent steps, persist progress and coordinate approvals and recovery. |
| Policy and approvals | Evaluate protected actions and record authorized human decisions before dispatch or resumption. |
| Scoped dispatch | Select an approved project execution context and issue narrowly scoped work and resource access. |
| Layer C workers | Execute authorized agent/tool work against the selected project workspace, return bounded results and report health. |
| Data and evidence | Persist scoped metadata, versions, run events, artifact references, decisions and audit records. |
| Integration boundary | Mediate repository, knowledge, MCP and secret-reference access with project and operation checks. |
| Operations | Observe health, capacity, cost and failures without exposing sensitive project content. |

These are logical responsibilities. Process boundaries, service count and transport are not selected by this diagram.

## 4. Company and project isolation

### Ownership and access

- The tenant is the company boundary. Every project belongs to exactly one tenant. A company can create and manage multiple projects subject to permissions.
- Users may have memberships in multiple tenants. Project membership and resource permissions are checked in the selected tenant. A tenant role alone does not imply access to all project data unless the approved permission matrix explicitly grants it.
- Tenant-owned catalogs may be reused within that tenant through explicit project grants. Project-owned repositories, knowledge, credentials, artifacts and execution history remain project scoped. Cross-tenant asset sharing is outside the proposed default and requires a separate decision.
- Platform operators receive only explicitly authorized operational access. Privileged access is recorded and cannot bypass protected-action policy.
- The backend validates tenant, project, resource ownership and action permission on every operation. IDs, UI visibility and identity claims alone do not establish authorization. Deny missing, mismatched or suspended context.

### Isolation layers

| Layer | Proposed enforcement |
|---|---|
| API | Resolve authenticated identity and current memberships server-side; validate nested resources against the selected tenant and project. |
| Relational data | Scope project records by tenant and project, use matching parent references and verify actor/role scope. Evaluate database-level isolation as defense in depth. |
| Execution | Bind each run to a validated project and effective configuration. Separate workspaces, process identities, network access and resource limits according to the approved threat model. |
| Knowledge and artifacts | Enforce scope during ingestion, storage access, search and retrieval. Never rely on model instructions or a client-supplied filter. |
| Integration | Resolve only granted repositories, tools and secret references for that project and action. Recheck at execution time. |
| Observability | Restrict run logs, events, metrics and audit queries by scope. Redact secrets and sensitive content before export. |

Isolation strength, network topology, shared worker reuse and cleanup require threat-model approval. No current runtime or database enforcement has been demonstrated.

## 5. Layer C and project profiles

Each project has a configurable execution context independent of the platform stack. The frontend, backend, database, cloud provider, deployment target and runtime describe different dimensions. A deployment runtime such as Kubernetes is not itself a cloud provider. The user examples demonstrate potential variation and do not establish a certified support matrix.

| Configuration area | Proposed content |
|---|---|
| Project identity | Tenant, project, type, lifecycle state and authorized owners |
| Technology profile | Frontend, backend, database and relevant versions; supported combinations subject to validation |
| Environment | Named target, cloud/provider and runtime where applicable, workspace and resource limits |
| Delivery | Build, test and deployment configuration and authorized repository/target references |
| Agent context | Allowed agents, workflows, skills, playbooks, MCP tools and project-specific configuration |
| Access | Project-scoped secret references, data access, allowed operations and approval policy |
| History | Version, author, effective time and the configuration snapshot or reference used for each run |

For example, a tenant could configure one project with React and .NET on an approved Azure target and another with Next.js and Node.js on an approved AWS target. The example is conceptual. No cloud, runtime or database combination is selected or provisioned here.

### Configuration precedence

The following precedence is proposed for approval.

1. Platform security constraints and mandatory controls are non-overridable.
2. Tenant policy sets allowed choices, limits and protected actions. Project settings cannot relax these restrictions.
3. Tenant defaults provide values where no permitted project override exists.
4. Authorized project overrides replace only settings explicitly marked overridable, within tenant and platform constraints.
5. Environment-specific values apply only to fields explicitly permitted at that scope. They cannot change mandatory policy or grant access.

Resolve and validate the effective configuration on the server. Reject invalid or conflicting overrides rather than silently weakening policy. Record value provenance and version identifiers without secret values. Pin the effective configuration for a run, while rechecking current authorization and revocation before sensitive actions. Define how default changes affect existing projects and in-flight runs before implementation.

### UI impact for review

Retain the specified tenant selector, Projects list, Create Project wizard, Project Overview and General/AI/Runtime settings. Evaluate structured stack and target selection in the existing wizard and settings, an effective-value view showing inherited versus overridden values, and permission-aware validation and confirmation. Keep active company and project visible and clear stale context on switch. Show configuration readiness only from confirmed backend state. Dedicated new screens and catalog contents require product approval.

## 6. Agents and reusable assets

Specialized agents are proposed for requirements, architecture, UI/UX, frontend, backend, database, testing, security, DevOps and documentation work. These are candidate responsibilities from the product-wide request, not an approved set of deployed agents. Each definition should identify supported work types, input/output contracts, version, runtime constraints, permitted tools and resource scope.

Project agent configurations bind an approved definition to project-specific context. Agent execution receives only authorized inputs and capabilities. An agent cannot grant itself permissions, select arbitrary credentials or approve its own protected action. Model output is untrusted until validated.

Workflows, skills and playbooks can be versioned and assigned within a project. For cross-project reuse, evaluate tenant-scoped published definitions with explicit project bindings, pinned versions and revocation. Existing project-owned records do not establish this shared catalog. Decide whether reuse means copying or referencing definitions and how updates affect consumers. Never include private project data or secret values in reusable content. MCP discovery remains separate from tool authorization.

## 7. Central orchestration

```mermaid
flowchart LR
  R[Authorized request] --> V[Validate context and policy]
  V --> W[Select versioned workflow]
  W --> S[Schedule ready step]
  S --> G{Protected action}
  G -->|No| D[Dispatch scoped work]
  G -->|Yes| H[Wait for human decision]
  H -->|Approved and revalidated| D
  H -->|Rejected or expired| X[Stop protected action]
  D --> E[Persist result and events]
  E --> N{More ready steps}
  N -->|Yes| S
  N -->|No| F[Finalize run]
```

1. Authenticate the request and verify project/resource permissions. Resolve the effective profile and allowed work type.
2. Select a published workflow and compatible agent versions. Validate dependencies, conditions, handoffs and execution limits before dispatch.
3. Persist run and step state, dependencies, attempt identifiers and correlation IDs. Dispatch only ready steps with scoped inputs.
4. Evaluate policy before side effects. Persist a protected-action checkpoint with target, action evidence, policy version and expiry. Resume only after an authorized decision and fresh permission checks.
5. Record outputs, artifacts and events with provenance. Retries use bounded attempts and idempotency controls. Distinguish repeatable work from side effects that require reconciliation or new approval.
6. Support cancellation, timeout and recovery with durable state. Define replay and reconnect behavior for the UI without duplicating work. Record final outcomes and audit links.

Scheduling model, parallelism, failure propagation, retry limits, cancellation and approval supersession remain decisions. The specification describes handoffs and run views. The existing proposal does not yet prove these execution semantics.

## 8. Project lifecycle architecture

| Lifecycle stage | Proposed coordinated work | Evidence and boundary |
|---|---|---|
| Requirements | Capture approved requirements and acceptance criteria | Versioned source and review decision |
| Architecture | Evaluate project constraints and document decisions | Architecture record linked to requirements |
| UI/UX | Prepare designs against approved scope | Design artifacts and review status |
| Development | Coordinate frontend, backend and database work | Authorized repository changes and run artifacts |
| Verification | Coordinate tests, security review and documentation | Test results, findings and traceability to changes |
| Release | Prepare build and deployment evidence; request required approvals | Target identity, release decision and result |
| Maintenance | Coordinate fixes, updates and operational follow-up | Linked issue/change history and new run evidence |

This is a proposed lifecycle coverage model. The original plan’s Phase 5 describes releasing vGPT itself. Whether vGPT executes external project deployments, tracks them, or coordinates them through approved integrations remains open. Release and maintenance workflows, artifact traceability and specialist contracts require approval before being treated as implemented scope. Production actions remain gated.

## 9. Data architecture

PostgreSQL is the documented relational baseline. The 43-table proposal is unapproved and provides tenant/project membership, settings, policy versions, agents, workflows, assets, sessions, runs, knowledge, repositories, MCP, credential metadata, approvals and audit records. Most project-owned tables use composite scope references. These constraints support integrity and cannot replace authorization.

| Domain | Existing proposal | Baseline decision or gap |
|---|---|---|
| Tenancy | tenants, users, memberships, roles, projects | Enforce role scope and actor membership; define permission matrix and service identities. |
| Configuration | projects, project_settings, policy_versions | Represent validated company defaults, project overrides and effective profile versions. Decide relational versus structured fields. |
| Execution | agent_runs, run_steps, run_events, run_artifacts | Bind workflow, agent and profile versions; record dependencies, attempts and resumable checkpoints. |
| Assets | agents, workflows, playbooks, skills and versions | Decide tenant catalog and project grants, version pinning and revocation. Enforce parent/version consistency. |
| Integration | repositories, MCP bindings and allowlists, credential_metadata | Preserve project scope, tool authorization and secret references. Decide environment-level access. |
| Knowledge | documents, document_versions, ingestion_jobs | Enforce scoped retrieval and retention. Select storage and retrieval implementation separately. |
| Governance | approval_requests, approval_decisions, audit_events | Bind approvals to exact actions and targets. Enforce durable decisions, redaction, append-only audit and retention. |
| Delivery | run artifacts and repository sync records | Determine required release, deployment and maintenance lineage before schema changes. |

The proposal has no explicit organization level beyond tenant, which matches the current company/tenant principle. It has no explicit project environment/profile version, general shared asset distribution, workflow execution graph or deployment lifecycle records. Flexible JSON fields may hold values but do not establish validated contracts. The existing design also needs review of nullable audit scope, role scope and selected asset/version consistency. Database-level access controls, transaction boundaries, concurrency, backup/restore and deletion policy require decisions. No table count or migration is approved here.

## 10. Security and governance

- Authenticate through an approved identity provider and secure session flow. Enforce server-side tenant, project, resource and action permissions for users and workload identities.
- Give each execution a short-lived, scoped authorization context. Do not trust an agent-provided tenant ID, role or tool claim. Revalidate grants at the point of use.
- Separate project workspaces and restrict network egress, filesystem access and resource consumption. Validate untrusted code, dependencies, documents and tool outputs within the approved threat model.
- Store only secure credential references and non-secret metadata in platform records. Secret entry is write-only. Resolve values only for authorized workload use, and exclude them from browser responses, prompts, logs and shared assets.
- Register and discover MCP tools separately from granting access. Require explicit project and agent authorization and validate arguments, target and allowed action at invocation. Restrict transport and endpoint/command configuration.
- Apply Read, Suggest and Apply policies on the backend. Apply does not bypass approval. Persist protected-action evidence, approver identity, decision, timestamp, target, expiry and policy reference. Prevent unauthorized approval, replay and conflicting decisions.
- Audit configuration changes, access decisions, tool actions, approvals, run transitions and deployment operations with correlation IDs. Enforce redaction and tamper-resistant retention according to approved rules.
- Treat retrieved content and agent instructions as untrusted. Prevent them from changing policy, accessing another project or granting tool privileges.

Q-03's Entra/OIDC identity direction and linked AUTH-01 production Entra External ID selection are approved. External ID tenant/app settings, supported flows, stable claim mapping, secret/configuration handling, permission matrix, approval rules, audit retention and workload-isolation strength remain open or unverified. The source’s security requirements are obligations for design validation, not evidence of current enforcement.

## 11. Cloud deployment architecture

The platform control plane has its own deployment lifecycle and environment configuration. Layer C may use approved customer project targets across different providers. The control plane must mediate authorized dispatch and record outcomes; it must not assume connectivity or privileges to any customer environment.

```mermaid
flowchart LR
  B[Browser] --> P[vGPT platform environment]
  P --> M[Platform metadata and evidence]
  P --> G[Authorized project dispatch]
  G --> T1[Approved project target A]
  G --> T2[Approved project target B]
  T1 --> P
  T2 --> P
```

For each target, decide identity federation, private connectivity, network boundaries, region/data residency, resource quotas, failure handling and ownership. Keep development, test and production access distinct. Release promotion and rollback require an approved process and evidence. No provider access, subscription, cluster or deployment is assumed.

Step 4 discusses Azure as a candidate platform direction. Azure Container Apps, managed PostgreSQL, Azure Blob Storage, Key Vault, Monitor/Application Insights, ACR, Azure DevOps, Bicep and conditional Service Bus are candidates only. Confirm necessity, region, access, network, security, availability and cost before selection. AWS and Kubernetes are examples of project target variation, not selected platform hosting. No free tier, quota or price is assumed.

## 12. Proposed technology mapping

| Capability | Documented baseline or candidate | Decision state |
|---|---|---|
| Console | React 19, Next.js 15, TypeScript, Tailwind CSS, shadcn/ui, Lucide React | Documented baseline; compatibility and final approval tracked in Q-02/Q-06 |
| Server state and forms | TanStack Query, React Hook Form, Zod, TanStack Table | Plan baseline; contract-dependent |
| Control plane | ASP.NET Core Web API, C# | Technology direction confirmed by the project owner on 2026-12-18; service and API contracts remain unapproved |
| Data access | Entity Framework Core | Technology direction confirmed by the project owner on 2026-12-18; version and model mapping remain unapproved |
| Relational metadata | PostgreSQL | Technology direction confirmed by the project owner on 2026-12-18; version, hosting, extensions and schema remain unapproved |
| Orchestration | Central coordinator with durable state; Microsoft Agent Framework in the planned agent implementation phase | Framework direction confirmed; agent contracts and execution semantics remain proposed |
| Workflow definitions | Validated Mermaid or structured definitions | Q-09 open |
| Execution | Isolated project-specific execution environments and scoped dispatch | High-level requirement confirmed; Layer C trust boundary, runtime, worker model, provisioning and transport remain open |
| Knowledge | Scoped ingestion and retrieval; PostgreSQL with pgvector candidate | Vector technology and storage open |
| Model access | Provider/deployment references; optional local Ollama, Azure OpenAI through Azure AI Foundry candidate | No model or cloud endpoint selected |
| Identity and secrets | Production identity via Microsoft Entra External ID (AUTH-01 linked to Q-03); Development-only environment-variable local credentials; secrets remain external configuration | Identity provider direction approved; External ID tenant/app/flow/claims, licensing and cost unverified; secret provider remains open under Q-13 |
| Integrations | MCP with explicit bindings and tool allowlists | Q-10 open |
| Hosting and operations | Azure candidate services listed in §11; containerization and CI/CD subject to review | Q-13/Q-14 open |
| Events | Backend events and SSE for authorized UI updates | Event IDs, replay and reconnect contract open |

Technology names in customer projects are independent of the vGPT platform baseline. No packages, services or cloud resources are selected by this proposal.

## 13. Monitoring, scalability and cost

- Correlate request, tenant, project, run, step, agent, tool and approval identifiers in redacted telemetry. Monitor service health, queue age, run duration, failure rates, approval wait, streaming reconnect and integration health.
- Monitor project-level worker utilization, concurrency, token consumption, storage and external tool usage. Attribute costs to tenant/project and operation where supported. Set budgets and alerts through approved policy.
- Use bounded concurrency and resource limits per tenant and project. Evaluate backpressure, fair scheduling, worker recovery and idempotent dispatch under load. Scaling must preserve isolation.
- Define service objectives, capacity targets, cost allocation, retention and alert ownership before selecting sizing or scaling rules. No quantitative SLA or cost estimate is established.
- Validate backup and restore, incident response, audit access, failover and recovery objectives in the approved environments. Avoid recording raw secrets or sensitive prompts in telemetry.

## 14. Architecture decisions and unresolved questions

All entries below are **proposed or open**. Existing Step 4 references remain open unless the register explicitly states otherwise.

| Decision | Proposed direction | Approval needed |
|---|---|---|
| Company boundary | One company per tenant, multiple projects | Confirm membership, administration and cross-company identity behavior |
| Control/execution split | Shared control plane with scoped Layer C dispatch | Approve trust boundaries, runtime isolation and network model |
| Configuration | Mandatory constraints, tenant defaults, permitted project and environment overrides | Approve precedence, locks, versioning, propagation and active-run behavior |
| Identity and permissions | Server-enforced resource checks | Q-03/Q-04, identity provider, role/action matrix and workload identities |
| Agent specialization | Versioned definitions with project bindings | Approve required disciplines, contracts, privileges and release scope |
| Workflow and recovery | Durable runs, checkpoints and bounded retries | Q-09/Q-14, dependency semantics, idempotency and failure handling |
| Reuse | Tenant-scoped publication and explicit project bindings | Approve copy/reference, version pinning, revocation and cross-tenant prohibition or exceptions |
| Governance | Target-bound approval and audit | Q-11/Q-12, approver eligibility, expiry, retention and export |
| Lifecycle | Coordinate work across delivery stages | Q-07/Q-13, distinguish tracking, execution and production authority |
| Data | PostgreSQL baseline with scoped records | Approve logical gaps before any separate schema redesign; evaluate database-level controls |
| Cloud | Provider-independent project targets; Azure candidate for platform | Q-13, targets, region, access, data residency and ownership |
| Operations | Scoped metrics and budgets | Q-14/Q-15, capacity, SLA, cost limits and named owners |

Q-08 upload policy, Q-10 initial MCP tools and Q-06 branding also remain relevant to downstream design. Q-02 baseline compatibility and Q-07 release scope must be resolved before implementation. No new approval is recorded here.

## 15. Risks and recommendations

| Risk | Recommended review action |
|---|---|
| Cross-tenant or cross-project data leakage | Threat-model each data path and validate negative access tests for APIs, workers, retrieval, storage and tools. |
| Configuration drift or unsafe overrides | Review precedence and effective snapshots with locked-policy and concurrent-update scenarios. |
| Agent actions exceed authority | Validate scoped dispatch, tool allowlists, secret access and action-bound approval before side effects. |
| Partial failure duplicates work | Review durable state, idempotency, retry and reconciliation scenarios with external side effects. |
| Reuse exposes private data | Separate shared definitions from project data and test access after revocation. |
| Cloud variation increases operational burden | Approve a target capability matrix and ownership model before adding provider integrations. |
| Uncontrolled cost | Agree budget enforcement, quotas, attribution and cost alerts before sizing. |
| Scope expands beyond the original specification | Review lifecycle and Layer C changes explicitly with Product, Architecture, Security and QA. |

## 16. Validation and review gate

The proposal addresses all 14 requested architecture areas. It preserves the source’s control-plane-only browser boundary, project scope, approval controls and documented technology baseline. It separates the 43-table proposal from the logical gaps and does not change its DDL.

Proposed acceptance evidence for a later authorized validation step includes two tenants with multiple projects, differing stacks within one tenant, denied cross-scope access, constrained overrides, version-pinned runs, approval pause/resume, retry without duplicate effects, scoped MCP use and traceability through a release and maintenance change. These scenarios have not been executed.

Only this proposal document was created for this task. No existing specification, design, SQL, application code or deployment configuration was modified. No SQL was created or executed, no dependencies installed and no cloud resources provisioned. Awaiting review and approval before database redesign or application development.
