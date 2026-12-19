# vGPT Navigation and Routing Design

**Status:** Information architecture and route proposal only. No application routes or code are created. Section 2 of the UI/UX specification is the navigation authority; the folder structure in Specification §5.1 / Step 2 Foundation is a proposed organization, not proof of implemented routes.

## 1. Navigation model

### Global navigation (Specification §2.1)

| Item | Scope and purpose | Access treatment |
|---|---|---|
| Dashboard | Cross-project summary for the selected tenant. | Tenant-scoped. |
| Projects | List, create and open tenant projects. | Tenant-scoped. |
| Global Activity | Cross-project runs/events. | Role-gated; show only where permitted. |
| Administration | Tenant users and platform administration. | Admin-only. |

### Project navigation (Specification §2.2)

| Group | Items | Purpose |
|---|---|---|
| Workspace | Overview, Sessions, Runs | Operate the project and monitor work. |
| Agents | Agents, Workflows | Configure agent roles/runtimes and handoffs. |
| Knowledge | Documents, Repositories | Manage RAG sources and code repositories. |
| Reusable assets | Playbooks, Skills | Manage task templates and agent capabilities. |
| Integrations | MCP Integrations, Credentials | Connect tools and manage secret references. |
| Governance | Approvals, Policies, Audit | Control and inspect sensitive execution. |
| Configuration | General, AI, Runtime settings | Manage project profile and defaults. |

Project groups appear after the user opens a project. Global Activity and Administration do not appear as project children.

The source lists 4 global items and 17 project items across 7 groups. The supplied list of 20 labels includes the 4 global items and 16 project items. Audit is the remaining source-defined project item under Governance. It is already specified in §2.2 and §3.18.

Navigation items and screen destinations have different counts. Create Project is a destination under Projects and the chat workspace is a destination under Sessions. Specification §3 contains 18 detailed definitions. The settings definition spans Policies and the three Configuration items. Global Activity and Administration have navigation descriptions without full §3 definitions.

## 2. Conceptual route hierarchy

The following route labels are **design proposals**, not confirmed routes or implementation. The proposed folder outline supports root, projects, projects/new and a project-scoped route under p/[projectId], with named project folders for specified areas. Exact URLs for Global Activity, Administration and settings subareas are not specified. All route labels remain subject to review.

```mermaid
flowchart TD
  Root["/  Dashboard"]
  Root --> Projects["/projects  Projects"]
  Projects --> NewProject["/projects/new  Create Project wizard"]
  Projects --> Project["/p/[projectId]  Project Overview"]
  Root --> Activity["Global Activity  tenant-level, proposed path"]
  Root --> Admin["Administration  tenant-level, proposed path"]
  Project --> Workspace["Workspace"]
  Project --> AgentsGroup["Agents"]
  Project --> Knowledge["Knowledge"]
  Project --> Assets["Reusable assets"]
  Project --> Integrations["Integrations"]
  Project --> Governance["Governance"]
  Project --> Config["Configuration"]
  Workspace --> Overview["/p/[projectId]"]
  Workspace --> Sessions["/p/[projectId]/sessions"]
  Workspace --> Runs["/p/[projectId]/runs"]
  AgentsGroup --> AgentList["/p/[projectId]/agents"]
  AgentsGroup --> Workflows["/p/[projectId]/workflows"]
  Knowledge --> Documents["/p/[projectId]/knowledge/documents"]
  Knowledge --> Repositories["/p/[projectId]/knowledge/repositories"]
  Assets --> Playbooks["/p/[projectId]/playbooks"]
  Assets --> Skills["/p/[projectId]/skills"]
  Integrations --> Mcp["/p/[projectId]/integrations"]
  Integrations --> Credentials["/p/[projectId]/credentials"]
  Governance --> Approvals["/p/[projectId]/approvals"]
  Governance --> Policies["Policies · route open"]
  Governance --> Audit["/p/[projectId]/audit"]
  Config --> General["General · route open"]
  Config --> AI["AI · route open"]
  Config --> Runtime["Runtime · route open"]
```

Paths shown for project features follow folder names in §5.1. The source provides a settings folder without defining URLs for Policies, General, AI or Runtime. Global Activity and Administration are named navigation items without paths in §5.1. Their paths remain open.

## 3. Route-to-area index

| Navigation label | Conceptual route target | Source status / notes |
|---|---|---|
| Dashboard | / | Root page exists as scaffold placeholder per Step 2 Foundation; no behavior implemented. |
| Projects | /projects | Folder and placeholder page in scaffold. |
| Create Project wizard (destination under Projects) | /projects/new | Folder in scaffold; wizard behavior is Specification §3.3. |
| Global Activity | Tenant-level route not chosen | Named in §2.1; no standalone §3 definition or §5.1 path. |
| Administration | Tenant-level route not chosen | Named/admin-only in §2.1; no standalone §3 definition or §5.1 path. |
| Project Overview | /p/[projectId] | Project page placeholder in scaffold. |
| Sessions | /p/[projectId]/sessions | Named project folder; list and chat workspace detail routing needs a decision. |
| Runs | /p/[projectId]/runs | Named project folder; run detail route pattern not defined. |
| Agents | /p/[projectId]/agents | Named project folder. |
| Workflows | /p/[projectId]/workflows | Named project folder. |
| Documents | /p/[projectId]/knowledge/documents | Named project folder. |
| Repositories | /p/[projectId]/knowledge/repositories | Named project folder. |
| Playbooks | /p/[projectId]/playbooks | Named project folder. |
| Skills | /p/[projectId]/skills | Source lists Skills separately; Step 2 folder tree associates skills beneath the project path. |
| MCP Integrations | /p/[projectId]/integrations | Named project folder. |
| Credentials | /p/[projectId]/credentials | Named project folder. |
| Approvals | /p/[projectId]/approvals | Named project folder. |
| Audit | /p/[projectId]/audit | Governance item in §2.2 and screen §3.18. Step 2 folder tree includes audit/. |
| Policies | Route open | Governance item in §2.2. Section 3.16 covers policies and settings. The folder outline provides settings/ without a policy URL. |
| General Settings | Route open | Configuration item in §2.2. No subroute specified. |
| AI Settings | Route open | Configuration item in §2.2. No subroute specified. |
| Runtime Settings | Route open | Configuration item in §2.2. No subroute specified. |

The index includes the Create Project destination alongside navigation items. The 20 supplied labels and the source-defined Audit item account for the navigation in §2. No further navigation item is proposed.

## 4. Breadcrumbs and context

- Global pages: Dashboard or Projects, then current page title. Tenant context remains in the header.
- Project pages: Projects, project name, then selected group/page; project switcher remains visible.
- Detail pages: parent list, selected record name/ID, detail section/tab where defined.
- Wizard: Projects, Create Project, current step label; show progression without implying draft persistence unless supported.
- Run/session/approval references link within the same selected project context.
- On project switch, clear or confirm any unsent submission/context-bound form before sending work; exact confirmation behavior requires UX review. Never silently submit to the previous project (Specification §2.2).
- Context strings use authorized names supplied by the control plane. Do not expose metadata for inaccessible tenants/projects.

## 5. Selection, visibility and authorization

- Tenant is selected from an authorized set; exact tenant selection/auth flow is not specified.
- Project navigation appears only after selecting an authorized project.
- Dashboard and Projects are tenant-scoped; Global Activity is role-gated; Administration is admin-only (§2.1).
- Project-scoped pages are restricted to the active project. Changing an ID in the browser must not bypass backend checks.
- Hide or disable actions based on capability context only when defined; exact role/action matrix is Q-04. Provide a safe denied state if access is refused.
- Frontend gating is for usability; backend authorization remains the security boundary (Specification §7).
- Do not create links to unsupported actions, API paths, MCP/runtime/database control surfaces or stored secret values.

## 6. Navigation behavior

- Maintain a clear selected item and group expansion state.
- Preserve tenant/project context when moving between pages in that scope.
- Use breadcrumbs and page title consistently.
- On small screens, collapse the sidebar to an accessible navigation drawer; preserve information hierarchy and context visibility. Breakpoint/interaction details are a proposal.
- Browser back/forward, unsaved-form prompts and deep-link authorization behavior require implementation contracts and are not asserted here.

## 7. Unresolved route decisions

- Exact routes for Global Activity and Administration.
- Whether Sessions chat uses a nested session detail route, a split-pane view, or both; source specifies three chat areas but no URL.
- Run detail and resource detail route patterns.
- General, AI, Runtime and Policies subroutes/tabs under settings.
- Exact project switcher behavior and tenant selection path.
- Role-based navigation visibility and unauthorized-route handling.
- Whether Global Activity and Administration are included in MVP (Step 4 Q-07).
- Login route appears in the proposed folder outline. Q-03 now approves Microsoft Entra ID with OIDC Authorization Code Flow + PKCE and secure HTTP-only web-session cookies; no login UX is specified in Section 3, and implementation is not authorized by that design reference.

No API route is specified by this document. API route examples in the source specification remain proposed pending OpenAPI verification.

