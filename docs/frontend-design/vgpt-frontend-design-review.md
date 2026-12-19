# vGPT Frontend Design Review

**Status:** Design documentation submitted for review. No application implementation has started in this task. The design follows the supplied UI/UX specification for requirements, while recording that its document-control page says “Draft – submitted for technical review and approval,” and its sign-off checklist is pending. The Execution Plan calls itself a final baseline, but Step 4 does not show Phase 0 sign-off complete. This status discrepancy is not resolved here.

## 1. Deliverable inventory

1. vgpt-frontend-design-system.md — visual tokens, shell, responsive and accessibility proposal.
2. vgpt-screen-design-specifications.md — 18 detailed screen definitions plus supplemental layouts for navigation areas without independent Section 3 specifications.
3. vgpt-component-inventory.md — reusable UI responsibilities and screen usage.
4. vgpt-navigation-and-routing-design.md — Section 2 navigation and conceptual route hierarchy.
5. vgpt-frontend-design-review.md — coverage, assumptions, unresolved decisions and validation.

## 2. Sources reviewed

### Primary sources

- vGPT_Agentic_AI_UI_UX_Development_Review_and_Approval_Specification.docx, especially §§1–8, 12–13 and Appendix A.
- vGPT_Agentic_AI_Development_Execution_Plan_Final.docx, especially §§1–3, 9–12 and 15.
- vGPT/README.md.
- All available discovery reports: parent-workspace Step 1 requirements/visual review, parent-workspace Step 2 repository assessment, vGPT Step 2 foundation, Step 3 API/capability inventory, and Step 4 decision register.
- All five vGPT/docs/database artifacts. They are explicitly treated as unapproved design proposals, not requirements or contracts.

### Visual references and limitations

Step 1 report states that screenshot.zip contains IMG_6355.jpeg through IMG_6380.jpeg, 26 images, and records its review and preliminary mapping. Three contact sheets available in workspace work/ were visually reviewed for this task. The underlying screenshot archive is in Downloads, not inside the vGPT repository. No separate design file, approved brand palette, token sheet or annotated original was found in the reviewed project materials. The report's source-to-screen conflicts remain visible in the screen design document; no illegible screenshot text has been guessed.

## 3. Requirements coverage

- **Detailed screens:** all 18 specifications in UI/UX Specification §3 are documented with purpose, layout, header/actions, sections/components, data, interactions, loading, empty, error and permission states.
- **Navigation:** all 20 supplied labels are covered. Specification §2 lists 4 global items and 17 project items. The supplied list omits Audit, which §2.2 places under Governance and §3.18 defines. No additional item was inferred.
- **Destinations:** Create Project and chat sit under Projects and Sessions. Section 3 has 18 detailed definitions. Five supplemental descriptions cover Global Activity, Administration and the three Configuration views. The 23 descriptions do not establish 23 routes.
- **Project context:** tenant and project context is visible across the shell; navigation follows Specification §2; cross-project activity/admin access is distinguished.
- **Components:** named shared components in Specification §4.2 are in the inventory and related to screens. Other labels are compositions of those roles, not implemented controls.
- **Responsive/accessibility:** light theme, responsive layouts, keyboard use, visible focus, semantic labels, focus management and text-based status follow Specification §§4.1 and 4.4. Numeric responsive/token details are marked proposals because sources do not define them.
- **States:** every detailed and supplemental screen records loading, empty, error and denied behavior; success is shown only after confirmation where a mutation is specified.
- **Permission-sensitive actions:** marked conditional or permission-gated; no role/action matrix is invented.
- **API/backend/database:** no API contract, DB schema dependency, identity flow or runtime behavior is asserted. Source routes remain proposed; backend remains a placeholder according to Step 2/Step 3. Database proposal details are not treated as approved.
- **Implementation restrictions:** no React pages/components/routes, API clients, models, migrations or package changes were made.

## 4. Design assumptions and recommendations kept provisional

- Violet accent, colors, type sizes, spacing scale and system font stack are suggested from the visible screenshot family and general requirements; exact brand values were not supplied. Q-06 remains unresolved.
- Sidebar collapse and mobile stacking behavior are responsive design proposals; no source-defined breakpoints exist.
- Conceptual URL paths are based on the proposed Next.js folder outline. Global Activity, Administration, settings subpaths, detail routes and session/chat URL patterns are not established routes.
- A split-pane Sessions/chat layout reflects §3.6's three areas. Responsive pane switching is proposed.
- Whether actions are hidden or disabled based on permissions needs Q-04 and the final capability contract.
- The design does not decide MVP inclusion or priority of screens.

## 5. Screenshot references requiring UX confirmation

As recorded in Step 1 §8, Appendix A's mapping is preliminary. Notable conflicts/uncertainties:

- IMG_6357 appears to show a wizard/seed step rather than project overview.
- IMG_6359 appears to show a wizard/agent step rather than chat.
- IMG_6360 appears to show wizard review/create rather than the sessions list.
- IMG_6361 is clipped; IMG_6366's exact purpose and IMG_6368's active asset type are unclear.
- IMG_6375 looks like repositories rather than documents; IMG_6379 looks like MCP rather than Agents.
- IMG_6380 appears to be a database/schema interface and is not mapped to a product screen.
- Dashboard, Credentials, Approvals, Audit, Global Activity and Administration have no clear dedicated screenshot references in the Step 1 mapping.

These references guide broad visual hierarchy only; they do not redefine the approved screen requirements.

## 6. Open questions and unresolved decisions

Step 4 decision register records Q-01 and Q-05 as Approved only narrowly as greenfield facts. Q-02–Q-04 and Q-06–Q-14 need user decisions; Q-15 is Open. Frontend design dependencies:

| Ref | Unresolved decision | Design impact |
|---|---|---|
| Q-01 | Whether/where an authoritative implementation exists. | Reuse and route/component integration remain unverified. |
| Q-02 | Whether React 19 and Next.js 15 are fixed for implementation. | This task uses the user's stated baseline; implementation compatibility approval remains open in the register. |
| Q-03 | Identity provider/session flow. | No login, session-expiry or identity-specific UX is designed. |
| Q-04 | Exact tenant/project/resource role matrix. | Navigation/action visibility, denied states and administration actions. |
| Q-05 | Step 4 resolves the narrow greenfield fact that no existing vGPT backend/API contract is present; future routes and contracts still need review. | Data states, retries, pagination, upload and streaming cannot be finalized from proposed examples. |
| Q-06 | Design system and branding approval. | Numeric colors, typography, spacing and theme remain proposed. |
| Q-07 | MVP screens/capability selection. | Screen inclusion, role-gated areas and Approvals priority. |
| Q-08 | File types, limits and scanning. | Upload form rules and error behavior. |
| Q-09 | Mermaid-only or structured workflow authoring. | Workflow editor mode and validation UI. |
| Q-10 | Initial MCP servers/tools. | Catalog content and integration setup fields. |
| Q-11 | Protected actions and approval rules. | Which actions pause, approver rights, comment conditions and expiry. |
| Q-12 | Retention, deletion, audit and export. | Destructive-action impact, audit filters and export visibility. |
| Q-13 | Approved environments/services/regions. | Provider-specific credential/deployment references remain excluded. |
| Q-14 | Concurrency, performance and streaming targets. | Pagination/loading/progress/reconnect behavior details. |
| Q-15 | Named decision owners/signatories. | No approval owner can be shown or assumed. |

Further source ambiguities from Step 1 include draft-save support, seed-pack availability, retry/cancel/stop support, citations, connection tests, credential rotate/revoke/test operations, audit export, status enums, screenshot association, and the existence/behavior of a separate underlying user requirement document. They remain conditional rather than asserted features.

## 7. Corrections and remaining decisions

- Separated global items, project groups and screen destinations in the navigation and screen documents. Audit appears under Governance throughout the navigation map and coverage index.
- Linked each of the 18 detailed definitions and all 20 supplied labels to the screen descriptions. Kept Audit in the source-defined navigation alongside the supplied labels.
- Aligned reusable component names with the inventory and clarified that the settings definition spans Policies and the Configuration views.
- Kept route patterns conceptual. Global Activity, Administration, settings subpaths and detail routes remain open. Screenshot associations remain preliminary, including the conflicts in §5.

### Design risks and approval items

- **Brand mismatch:** approximate screenshot color could differ from approved brand; approve Q-06 before implementation.
- **Navigation counts:** the supplied list contains 20 labels. The source also lists Audit under project Governance, giving 21 navigation items in total.
- **Route assumptions:** conceptual paths need review; none should be treated as existing routes.
- **Access-control UX:** exact roles and action matrix must be supplied before visibility rules are implemented.
- **Screen mapping:** reconcile preliminary screenshot labels with product owners/UX; avoid moving requirements to match a screenshot.
- **Backend states/contracts:** run/approval/ingestion and operation states must match the verified control-plane contract.
- **Unapproved database proposal:** mapping to database entities is contextual only; no UI state, route or data field depends on proposed schema approval.
- **Source-document status:** requirements document says draft/pending sign-off; resolve its governance status before implementation.
- **Scope discipline:** a UI element mentioned in a screenshot but absent from the approved specification is not added by this design.

## 8. Validation record

| Check | Result |
|---|---|
| Section 3 definitions | 18/18 detailed definitions covered. |
| Named navigation labels | 20/20 supplied labels covered, plus source-defined Audit under Governance. |
| Loading/empty/error/access denied | Explicitly documented for each detailed screen and each supplemental navigation-area view. |
| Reusable component inventory | Created, including Specification §4.2 shared components and their screens. |
| Navigation/context | Global and project groups match Specification §2.1–2.2; context and role-gating rules recorded. |
| Permission-sensitive actions | Identified as conditional; Q-04 unresolved. |
| Unapproved backend/database assumptions | Routes are proposals; database design is unapproved; no contracts invented. |
| Visual references | Contact sheets viewed; Step 1 mapping and conflicts used; illegible text not asserted. |
| Files changed | Five existing Markdown design files updated under vGPT/docs/frontend-design. New scaffold files consist of empty .gitkeep placeholders. |
| Application source | No application source code, route, component, dependency, API, auth flow or database design was changed. |
| Application development | Not started. |

## 9. Folder scaffold and boundaries

The existing frontend structure was extended with shared UI, feature components, client services, utilities, configuration and test directories. Global Activity and Administration have feature folders while their route decisions remain open. Audit remains under the project Governance grouping.

The backend scaffold separates API routes, application services, domain, repositories, database access and models, schemas, configuration, authentication and authorization, agent coordination, workflows, knowledge, integrations, governance, audit and background processing. The runtime area is reserved for control-plane interaction with isolated runtimes. Browser access goes through the FastAPI control plane.

Architecture, API contracts, deployment and testing documentation directories are available for the corresponding work. Their contents remain pending. The scaffold introduces no routes, contracts, database objects or application behavior.

