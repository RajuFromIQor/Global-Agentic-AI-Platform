# vGPT – Global Agentic AI Platform

**One Platform. Infinite Possibilities. Intelligent Agents.**

vGPT is a global, multi-tenant AI platform that enables individuals and organizations to create, configure, orchestrate and manage intelligent AI agents to automate workflows across business, technology and everyday operations.

Software development is one supported use case. The current project documentation focuses on the project-scoped agent workspace, sessions, runs, knowledge, integrations and governance described in the UI/UX specification and execution plan. The broader product vision does not add implementation scope.

## Confirmed technology direction

- **Frontend:** Next.js, React, TypeScript. Exact major versions and UI package choices remain subject to the existing baseline record.
- **Backend:** ASP.NET Core Web API, C#, Entity Framework Core, PostgreSQL.
- **Agent framework:** Microsoft Agent Framework in the planned agent implementation phase.
- **Execution:** Isolated project-specific execution environments. Runtime implementation and provisioning decisions remain open.

The project owner confirmed these directions on 2026-12-18. This confirmation replaces the earlier Python/FastAPI backend direction. It does not approve API contracts, identity or permissions, database schema or migrations, specific cloud services, runtime implementation, or the remaining architecture decisions.

## Project structure

- `frontend/v-gpt-console/` — approved frontend folder structure from Specification §5.1.
- `backend/` — placeholder only; backend package and module structure are deferred to the approved development sequence.
- `docs/discovery/` — discovery and foundation reports.

## Source documents

- `vGPT_Agentic_AI_UI_UX_Development_Review_and_Approval_Specification.docx`
- `vGPT_Agentic_AI_Development_Execution_Plan_Final.docx`

Keep these approved source documents as the scope authority for subsequent work.

## Current status

- **Phase:** 0 – Discovery and Architecture
- **Current task:** Greenfield project foundation
- **Feature development:** Not started
