# vGPT – Global Agentic AI Platform

**One Platform. Infinite Possibilities. Intelligent Agents.**

vGPT is a global, multi-tenant AI platform that enables individuals and organizations to create, configure, orchestrate and manage intelligent AI agents to automate workflows across business, technology and everyday operations.

Software development is one supported use case. The current project documentation focuses on the project-scoped agent workspace, sessions, runs, knowledge, integrations and governance described in the UI/UX specification and execution plan. The broader product vision does not add implementation scope.

## Delivery sequence

The owner approved the [200-step master tracker](docs/roadmap/vGPT_Master_End_to_End_Development_Tracker.docx) as the authoritative sequence on 21 December 2026. Use this project copy for all future planning, implementation and progress reporting. The original tracker in Downloads is preserved. The [team execution roadmap](docs/roadmap/vGPT_Master_Development_Roadmap_and_Team_Execution_Plan.docx) is supporting material only. Its earlier phase labels do not supersede the tracker. The specification and approved decisions still define the product and technical boundaries.

| Tracker range | Outcome |
|---|---|
| Phase 1, Steps 1–10 | Product and architecture foundation. Step 10 is Completed. Formal phase sign-off remains open. |
| Phase 2, Steps 11–26 | Platform foundation and authentication. Step 24 is **Deferred — not completed**. Formal phase sign-off remains open. |
| Phase 3, Steps 27–38 | Outside this review. Do not begin organization or authorization management. |

See the [decision register](docs/architecture/vgpt-architecture-decision-register.md) and [acceptance evidence by step](outputs/phase-1-2-acceptance-review.md). Preserve previous statuses unless verification evidence or an explicit owner decision supports a change.

## Confirmed technology direction

- **Frontend:** Next.js, React, TypeScript. Exact major versions and UI package choices remain subject to the existing baseline record.
- **Backend:** ASP.NET Core Web API on .NET 10, C#, Entity Framework Core, PostgreSQL.
- **Agent framework:** Microsoft Agent Framework in the planned agent implementation phase.
- **Execution:** Isolated project-specific execution environments. Runtime implementation and provisioning decisions remain open.

The project owner confirmed these directions on 2026-12-18. This confirmation replaces the earlier Python/FastAPI backend direction. It does not approve API contracts, identity or permissions, database schema or migrations, specific cloud services, runtime implementation, or the remaining architecture decisions.

## Project structure

- `frontend/v-gpt-console/` — approved frontend folder structure from Specification §5.1.
- `backend/` — ASP.NET Core API, application, domain and infrastructure projects with unit, integration and security tests.
- `docs/discovery/` — discovery and foundation reports.

## Source documents

- `vGPT_Agentic_AI_UI_UX_Development_Review_and_Approval_Specification.docx`
- `vGPT_Agentic_AI_Development_Execution_Plan_Final.docx`

Keep these approved source documents as the scope authority for subsequent work.

## Current status

Development supports local registration and login by username or email. A local account receives no automatic access grants. Local email verification is deferred. Do not add a local mail provider, mock verification or simulated verification flow. Microsoft Entra External ID owns Production email verification. Its configuration and functional verification are pending.
