# vGPT Backend Foundation Assessment

## Executive finding

The backend directory is an empty Python-oriented placeholder. It contains no FastAPI application, API contract, database models, migrations, authentication implementation, or agent runtime. The execution plan and architecture documents record Python/FastAPI with PostgreSQL as the backend baseline. This task specifies ASP.NET Core, C#, Entity Framework Core, PostgreSQL, and Microsoft Agent Framework for the agent implementation phase. This is a material technology change that must be reconciled with the existing plan and decision record before implementation.

If approved, a single ASP.NET Core control-plane API with separate application, domain, and infrastructure projects is a suitable foundation. Agent orchestration can be isolated in a later host when its planned phase begins. Project-specific Layer C execution remains a separate security boundary. No backend implementation should begin until the baseline, Phase 0 exit gate, and affected contracts are approved.

## 1. Existing backend assessment

### Observed contents

The complete backend tree was inspected. It contains:

- backend/README.md, which identifies the backend as a placeholder and records Python, FastAPI, and PostgreSQL as the documented baseline.
- Empty directories marked with .gitkeep files for agents, api, audit, auth, background, config, db, domain, governance, integrations, knowledge, repositories, schemas, services, workflows, and unit, integration, and security tests.

There are no backend source files or project manifests. Specifically, no Python files, FastAPI entry point, router implementation, Pydantic schemas, Python dependency manifest, .sln or .csproj files, EF Core configuration, migration, connection configuration, or executable tests were found. No PostgreSQL connection or database was created. The directories describe intended subject areas only and do not demonstrate implemented functionality.

| Capability | Finding |
|---|---|
| Python/FastAPI | No implementation found. The README records it as the former documented baseline. |
| ASP.NET Core/C# | No solution or implementation exists. |
| PostgreSQL | Named in documentation only. No backend configuration, schema, or connection was found. |
| Authentication and authorization | No implementation. Q-03 and Q-04 remain unresolved. |
| API routes and DTOs | No implementation or approved API contract. Q-05 records only the narrow greenfield fact as approved. |
| EF Core and migrations | No implementation. The 43-table database design remains a proposal and no schema was applied. |
| Agents and orchestration | No implementation. Agent contracts and orchestration decisions remain proposals. |
| RAG, ingestion, MCP, streaming | No implementation. The relevant contracts and operational decisions remain open. |
| Tests | Test directories are empty placeholders. |

Evidence includes the complete file listing under backend/, backend/README.md, docs/discovery/phase-0-step-2-project-foundation.md, and docs/discovery/phase-0-step-3-api-capability-inventory.md.

## 2. Technology direction and approval status

The Development Execution Plan §2 lists Python/FastAPI and PostgreSQL. Plan §1 says the browser communicates with the FastAPI control plane only and says not to implement proposed API routes until verified against actual OpenAPI, routers, schemas, authentication dependencies, and database schema. Sections 3–8 put API inventory and decision approval before phased implementation. Sections 10–11 call for a typed service layer, approved identity and authorization, explicit DTOs, and backend enforcement of tenant and project access.

The architecture baseline proposal §12 also maps the control plane to Python/FastAPI, PostgreSQL as its relational baseline, and a central coordinator with durable state. That proposal is for review. The architecture decision register states that no architecture decision is approved. Q-03, Q-04, Q-07, and Q-13 remain Needs User Decision, while ARCH-01 through ARCH-09 remain proposed for review. Step 4 marks Q-01 and Q-05 Approved only for narrow greenfield facts. It expressly does not approve API contracts or technology choices.

Accordingly, the ASP.NET Core stack in this task is recorded here as the requested direction for assessment. It is not represented as an already approved amendment to the Development Execution Plan. Before coding, the project owner should approve the replacement backend baseline and update the controlling plan or decision record. The execution plan calls its baseline final while Step 4 records that stakeholder sign-off is not evidenced. That status discrepancy remains relevant.

## 3. Recommended ASP.NET Core structure

Subject to approval of the technology change and Phase 0 exit criteria, use one solution and one deployable control-plane API initially. Keep domain, use-case, persistence, and runtime concerns behind project references. This supports the documented control-plane boundary without introducing a microservice topology or selecting a cloud service.

    backend/
      Vgpt.sln
      Directory.Build.props
      src/
        Vgpt.Api/
        Vgpt.Application/
        Vgpt.Domain/
        Vgpt.Infrastructure/
        Vgpt.AgentRuntime/       # Add in the approved agent implementation phase
      tests/
        Vgpt.UnitTests/
        Vgpt.IntegrationTests/
        Vgpt.SecurityTests/

The proposed dependency direction is Vgpt.Api to Vgpt.Application, Vgpt.Application to Vgpt.Domain, and Vgpt.Infrastructure to Vgpt.Application and Vgpt.Domain. The API host registers approved infrastructure adapters. Vgpt.AgentRuntime should depend on approved application contracts and domain types. Test projects reference only the projects they verify.

This is a proposed code structure, not an approved architecture decision. Whether the agent runtime runs as a separate process, worker, or isolated project-scoped execution service remains open. A code project boundary does not provide runtime or tenant isolation.

## 4. Proposed project responsibilities

| Project | Responsibility |
|---|---|
| Vgpt.Api | ASP.NET Core host, HTTP request/response boundary, middleware, authentication integration point, authorization policy invocation, health endpoints, OpenAPI generation, and later streaming endpoints where their contract is approved. It should not contain business rules or expose database entities directly. |
| Vgpt.Application | Use cases invoked by the API, authorization-aware application operations, internal input/output models, validation coordination, and interfaces for persistence and external services. It should not depend on ASP.NET Core, EF Core, PostgreSQL-specific code, or Microsoft Agent Framework directly. |
| Vgpt.Domain | Approved platform concepts and rules for tenant/project ownership, workflow/run/approval state transitions, and invariants. It should remain independent of transport, database, cloud SDK, and agent framework details. Avoid defining behavior before the source decisions settle it. |
| Vgpt.Infrastructure | EF Core DbContext and mappings, PostgreSQL provider integration, persistence implementations, approved identity and secret-vault adapters, and adapters to approved repositories, knowledge stores, and MCP integrations. Database mappings must follow the separately approved logical schema. |
| Vgpt.AgentRuntime | Later-phase worker or host for Microsoft Agent Framework integration and agent orchestration. It consumes authorized, project-scoped work dispatched through the control plane. It owns neither browser-facing APIs nor unrestricted customer execution. Keep it out of the first scaffold until agent contracts, orchestration semantics, and runtime isolation are approved. |
| Vgpt.UnitTests | Fast tests for domain rules and application behavior without PostgreSQL or external services. |
| Vgpt.IntegrationTests | Tests for API-to-application and EF Core/PostgreSQL behavior against an explicitly approved test configuration. No test database is created by this assessment. |
| Vgpt.SecurityTests | Negative authorization and isolation coverage for cross-tenant, cross-project, resource, role, and workload access. The exact matrix must follow Q-04 and the approved threat model. |

The solution is initially a modular application with one API host. A separate agent worker is not presumed to be a separately deployed service. The execution model and isolation mechanism need explicit architecture approval.

## 5. Alignment with the platform architecture

### Multi-tenant and project boundaries

The current product direction is one company per tenant with multiple projects per tenant. The control plane must derive identity and membership from the approved authentication flow, then authorize each tenant, project, resource, and action on the server. It must not trust an identifier supplied by the browser or agent as proof of access. Cross-project access within one tenant also requires denial unless approved membership and permission rules allow it.

This aligns with the proposed architecture baseline §§3–4 and 10 and the closure review §3. The current project has no authorization or isolation implementation. Q-03, Q-04, ARCH-01, and ARCH-02 remain approval dependencies.

### Shared control plane and Layer C

The ASP.NET API should be the browser’s sole backend entry point. It owns identity validation, access checks, project configuration, durable run and approval records, and authorized dispatch. It must not expose database, runtime, container, or MCP credentials to the browser.

The architecture proposal §§3–4 and 10–11 separates the shared control plane from project-specific execution. Layer C execution needs an explicitly scoped tenant/project/run context, least-privilege workload identity, bounded access, and cleanup. Agent-provided claims cannot determine execution scope. No Layer C host, per-project environment, cloud resource, or network boundary is implemented or approved. ARCH-02 and ARCH-03 remain proposals.

### Agent orchestration

Microsoft Agent Framework is in the requested technology direction for the agent implementation phase. It should be introduced behind the approved orchestration and agent contracts. The central coordinator remains responsible for durable run state, version references, dependencies, handoffs, bounded retries, recovery, authorization checks, and approval checkpoints. Agent code should receive only validated inputs and permitted tools for the current project and action.

The execution plan places sessions, chat, runs, and runtime work in Phase 2. The architecture register records ARCH-05 and ARCH-06 as proposed, and Q-09, Q-11, and Q-14 remain open. Selecting Microsoft Agent Framework does not settle those contracts or establish isolation.

### PostgreSQL and EF Core

PostgreSQL is the documented relational technology baseline. EF Core is requested in this assessment. The 43-table database design is unapproved, has not been executed, and has documented logical gaps in profiles, execution lineage, and reusable asset grants. EF Core entity classes and migrations should follow the approved logical model after those decisions, rather than treating the proposal as an implemented or finalized schema.

No database, schema, migrations, connection settings, or EF Core files were found. ARCH-09 remains proposed. Database naming, tenancy enforcement, actor scope, retention, concurrency, and migration practices require review before persistence implementation.

### Azure readiness

An Azure-ready codebase can keep cloud services behind infrastructure adapters, load settings from environment-specific configuration, use secret references rather than committed secret values, and keep core application behavior independent of Azure SDKs. This supports later Azure hosting without selecting Azure services now.

Azure remains a candidate platform direction under Q-13, not an approved deployment dependency. AWS and Kubernetes support remain unapproved. The requested Azure-ready direction does not authorize resource provisioning or define a service, region, network, identity, or hosting product.

## 6. Frontend demo integration requirements

The frontend uses services/demo-service.ts and services/demo-context.tsx for seeded in-browser state and local storage. features/resources/resource-page.tsx uses TanStack Query to filter the local resource array. The services/api/ directory contains only .gitkeep. No HTTP client, base URL, generated API types, authentication client, or EventSource implementation is present. The frontend README says no backend is connected.

For a future approved API integration:

1. Replace demo read/write operations with a typed API service layer while keeping demo mode explicitly separate from API mode.
2. Use approved request/response DTOs rather than binding forms to persistence models. The execution plan §11 calls for one configured API client and consistent error handling.
3. Resolve identity and tenant/project membership from the approved authentication and authorization model. The current company selector and browser-stored company choice are demo state only and cannot authorize a request.
4. Use backend pagination, filtering, and sorting for large collections. The current table filters local arrays and does not establish query contract behavior.
5. Map authoritative backend statuses and safe errors to loading, empty, denied, validation, conflict, and failure states. Do not let UI state imply that work, indexing, approval, or provisioning succeeded.
6. Agree idempotency behavior for message submission and other operations that create work or trigger side effects.
7. Define the SSE/event contract, including event identifiers, replay, reconnect, duplicate handling, correlation, and authorization renewal before wiring chat or run streaming.
8. Keep credentials write-only and use approved vault references. Never return secrets to the browser or store privileged tokens in local storage.
9. Integrate project creation, approval, run actions, uploads, repositories, and configuration only after their endpoint, permissions, validation, and error contracts are approved.

These are integration prerequisites from the execution plan §§1, 5–7, 10–11 and the Step 3 API inventory. They do not specify or approve routes in this report. Q-03 through Q-15 identify outstanding decisions affecting these flows.

## 7. Dependencies and prerequisites

| Prerequisite | Why it blocks or shapes implementation | Evidence |
|---|---|---|
| Approve the backend technology change | The execution plan and project README record Python/FastAPI; this task requests ASP.NET Core/C#. Reconcile the controlling plan and baseline status before creating a solution. | Execution Plan §§1–2; README.md; Step 4 §§3, 5, 14. |
| Complete the Phase 0 exit gate | The plan requires reviewed repository and API inventories, confirmed database and identity understanding, resolved or owned questions, and approval of MVP, API contracts, security model, estimate, and sprint plan before Phase 1. | Execution Plan §3. |
| Approve authentication and permissions | API protection and tenant/project enforcement require an identity model and role/action/scope matrix. | Q-03, Q-04; ARCH-01, ARCH-02. |
| Approve API contracts | Routes are illustrative or undefined. DTOs, validation, status codes, errors, pagination, idempotency, concurrency, and permissions remain open. | Execution Plan §§3.3, 11; Step 3 §16; Q-05, Q-15. |
| Approve the logical data model | EF Core mappings must follow an approved model. The 43-table design is a proposal and does not cover all architecture needs. | docs/database proposals; ARCH-09; Q-12. |
| Approve agent contracts and execution boundary | The runtime framework cannot define allowed inputs, tools, retry behavior, project isolation, or approval checkpoints by itself. | ARCH-02, ARCH-05, ARCH-06; Q-09, Q-10, Q-11, Q-14. |
| Confirm cloud and operational targets | Azure-ready does not select a host, region, secret service, runtime, CI/CD system, capacity target, or budget. | Q-13, Q-14; ARCH-03. |
| Assign decision owners | Product, architecture, backend/runtime, security, QA, and release sign-off roles remain unassigned in Step 4. | Q-15; Execution Plan §§12–14. |

## 8. Recommended first backend implementation step

First obtain explicit approval to replace the Python/FastAPI backend baseline with ASP.NET Core/C# and record how EF Core, PostgreSQL, and Microsoft Agent Framework map to the staged plan. Reconcile open architecture decisions and complete the Phase 0 exit gate for the first API slice.

After that approval, start with the smallest backend foundation slice: create the solution and API, Application, Domain, Infrastructure, and test project skeletons; configure dependency boundaries and environment-safe settings; add a basic API health endpoint and its test. Do not create business routes, database tables, migrations, authentication behavior, or agent execution until their contracts and security decisions are approved. Add the Agent Runtime host in the planned agent implementation phase after ARCH-02, ARCH-05, and ARCH-06 are resolved.

## 9. Sources reviewed

- C:\Users\ashmi\Downloads\vGPT_Agentic_AI_Development_Execution_Plan_Final.docx, especially §§1–3, 5–8, and 10–15.
- README.md and backend/README.md.
- docs/discovery/phase-0-step-2-project-foundation.md.
- docs/discovery/phase-0-step-3-api-capability-inventory.md.
- docs/discovery/phase-0-step-4-decision-register-and-baseline.md.
- docs/architecture/vgpt-enterprise-architecture-baseline-proposal.md.
- docs/architecture/vgpt-product-wide-architecture-gap-analysis.md.
- docs/architecture/vgpt-architecture-review-closure.md.
- docs/architecture/vgpt-architecture-decision-register.md.
- Frontend evidence in frontend/v-gpt-console/services/demo-service.ts, services/demo-context.tsx, services/api/, features/resources/resource-page.tsx, components/layout/providers.tsx, package.json, and README.md.

The original UI/UX specification was not needed as a separate source for the backend structure assessment. The Step 3 inventory and architecture records capture the relevant screen/API dependencies and open decisions.

## 10. Validation and scope

- Inspected every file in backend/. No application source, configuration, dependency manifest, model, migration, or test implementation exists there.
- Confirmed the existing plan’s Python/FastAPI baseline conflicts with the ASP.NET Core direction in this task.
- Confirmed the architecture register labels Q architecture decisions as pending or open and ARCH decisions as proposed for review. Q-01 and Q-05 approvals are limited to greenfield facts.
- Confirmed that the frontend data services are local demo implementations without an HTTP or event-stream client.
- Created this assessment only. No backend or frontend file was changed, no package was installed, no database was created, no SQL was executed, no Git repository was initialized, and no Azure resource was provisioned.
