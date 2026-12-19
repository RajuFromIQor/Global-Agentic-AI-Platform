# vGPT Frontend Design System Proposal

**Status:** Documentation proposal for review. No UI code or branding decision is approved by this document.

## 1. Source basis

Primary requirements: UI/UX Development Review and Approval Specification §§1–4, 7–8; Development Execution Plan §§9–11. Visual observations are from the Step 1 report and contact sheets in workspace: light enterprise interface, persistent left sidebar, compact top bar, pale content canvas, white cards/forms, thin dividers, and violet primary actions. Photographed small text is not treated as legible evidence. Screenshot associations in Appendix A are preliminary (Step 1 report §8).

The requested baseline is React 19, Next.js 15, TypeScript, Tailwind CSS, shadcn/ui and Lucide React. README records React/Next/Tailwind/shadcn; Specification §5.2 recommends Lucide. No package or implementation choice is made here. The five database artifacts remain review proposals.

## 2. Visual principles

- Use a light enterprise workspace with stable left navigation, compact header, page title/action area and predictable content width (Specification §4.1).
- Keep tenant and project context visible. Project context changes are explicit and must not carry a pending action into a different project (§2.2).
- Use cards for summaries, tables for operational lists, tabs for detail views and progressive disclosure for advanced configuration (§4.1).
- Reserve the primary accent for main actions and selected navigation. Use restrained borders/backgrounds; status cannot rely on color alone.
- Make operational state, permission limits, data scope and destructive impact clear in text.
- Do not present screenshot-specific labels or data that cannot be read reliably.

## 3. Color roles

The specification establishes a light-theme baseline but supplies no numeric tokens or approved brand palette (§4.1; Q-06). Contact sheets show a violet/purple accent but do not support exact sampled values. These **provisional token suggestions** require review and are not approved brand colors:

| Token role | Provisional value | Use |
|---|---|---|
| Accent / primary | #5B45D6 | Primary buttons, active nav marker, focus accent; validate brand and contrast. |
| Accent hover | #4935B8 | Hover/pressed primary control. |
| Canvas | #F7F8FC | Main page background. |
| Surface | #FFFFFF | Sidebar, cards, tables, forms, dialogs. |
| Surface muted | #F1F3F8 | Secondary panels and selected-row background. |
| Text primary | #202334 | Headings and body text. |
| Text secondary | #667085 | Labels, helper text and timestamps. |
| Border | #E4E7EF | Dividers, table borders and control outlines. |
| Success | #16794B | Confirmed healthy/completed states. |
| Warning | #9A6700 | Pending approval or caution. |
| Danger | #B42318 | Errors and destructive action labels. |
| Info | #175CD3 | Informational state. |

Status badges pair color with readable text and, where useful, a Lucide icon. Verify contrast before implementation. No dark theme is included; §4.1 says it may be considered separately.

## 4. Typography

No typeface, scale or token values are defined by the source. Proposed review baseline uses the system sans-serif stack (no extra font package) with a compact enterprise hierarchy:

| Use | Proposed size / weight |
|---|---|
| Page title | 24 px / 600 |
| Section title | 16–18 px / 600 |
| Body and controls | 14 px / 400–500 |
| Table/body secondary | 13–14 px / 400 |
| Helper text / metadata | 12 px / 400 |
| Metric value | 26–30 px / 600 |

Use sentence case, clear labels and readable line height. Do not truncate critical status, ownership, approval or error details. Values are provisional, pending Q-06 and accessibility review.

## 5. Spacing, sizing and layout

Exact spacing tokens are not specified. Proposed 4 px base spacing scale for review: 4, 8, 12, 16, 24, 32, 40 px. Maintain consistent page gutters and card/table spacing. Use a bounded content width for forms and detail content; let data tables use available width.

- Desktop: persistent sidebar and compact top bar, main content in remaining width.
- Tablet: collapse sidebar to a labeled drawer or compact rail; retain tenant/project context and page actions.
- Narrow/mobile: single-column forms and cards; tables use deliberate horizontal scroll or row layout without hiding action/status context; chat panes stack; dialogs fit viewport and remain keyboard operable.
- Breakpoint values are unspecified and need design review; no exact pixel breakpoints are inferred.
- Long-running jobs show in-context progress and do not block the full page (Specification §4.4).

These responsive behaviors implement the responsive-layout requirement (§4.1) as proposals; screenshots do not confirm breakpoints.

## 6. Shell and navigation

- AppSidebar / AppHeader persist across signed-in screens (§4.2).
- Sidebar groups follow §2.1–2.2 exactly: global Dashboard, Projects, Global activity, Administration; project Workspace, Agents, Knowledge, Reusable assets, Integrations, Governance, Configuration.
- Governance contains Approvals, Policies and Audit. Configuration contains General, AI and Runtime settings. The Create Project wizard and chat workspace are destinations within Projects and Sessions.
- Project navigation appears after project selection. Selected tenant and project remain visible in the header.
- PageHeader provides title, description, breadcrumbs and primary actions.
- At narrow widths, project context remains discoverable before submitting work.
- Role-gated items/actions follow authorization context if supplied. Browser visibility is UX only; backend remains authoritative (§7).

## 7. Component behavior standards

- Forms use labels, required indicators only where a source/backend contract establishes requirements, field errors and preserved input after recoverable errors (§4.4).
- Destructive/high-impact actions require confirmation with impact language (§3, §4.4).
- Lists provide loading, empty, error, pagination and permission-denied states (§4.4). Large lists use server-backed filters.
- StatusBadge always includes text. Status vocabulary is backend-authoritative; source “suggested statuses” are not final enums (§4.3).
- Dialogs manage focus, have accessible labels/descriptions and return focus to the initiating control (§4.4).
- Notifications confirm a completed UI action or report safe failure; they do not replace persisted operation state.
- Use Lucide React icons consistently, with labels/tooltips for non-obvious actions. No icon indicates authorization on its own.

## 8. Accessibility

Follow Specification §§4.1 and 4.4:

- Semantic landmarks, heading order, form labels and accessible names.
- Full keyboard operation, logical focus order, visible focus and no keyboard traps.
- Status conveyed with text as well as color.
- Dialog focus management and screen-reader labels.
- Associate and announce errors; focus an error summary when needed to recover.
- Tables expose headers and row-action names; announce sorting state and pagination.
- Respect zoom and narrow viewport reflow. Do not require color perception, drag-only input or hover-only access.
- Workflow preview has an adjacent text representation; this is an accessibility treatment for the stated workflow view, not a new authoring capability.

## 9. Status presentation

Specification §4.3 gives suggested, not final, statuses: run (Queued, Running, Awaiting Approval, Completed, Failed, Cancelled); agent runtime (Healthy, Starting, Stopped, Unhealthy, Unknown); document ingestion stages; MCP connection (Connected, Disconnected, Error, Disabled, Unknown); project (Draft, Active, Suspended, Archived; backend enum to confirm); approval (Pending, Approved, Rejected, Expired, Cancelled). Display only backend-provided states. Do not infer state from elapsed time or UI activity.

## 10. Review items

Q-06 leaves branding/design system approval open. Numeric color, font, spacing, contrast, breakpoint and responsive table choices are proposals. Screenshot mapping conflicts and low-resolution text are recorded in Step 1 report §8. The tokens do not claim to reproduce exact screenshot values.

