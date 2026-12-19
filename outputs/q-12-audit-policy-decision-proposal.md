# vGPT Q-12 Audit Policy Decision Proposal

**Status: Historical proposal. The owner has since approved the Q-12 policy baseline; see `outputs/q-12-audit-policy-decision-closure.md`. This does not approve Q-04 grant values, Q-11 protected-action rules, schema creation or implementation validation.**

## 1. Documents reviewed

- `docs/architecture/vgpt-architecture-decision-register.md` — Q-12 status and Q-03/Q-04/Q-11 dependencies.
- `docs/database/vgpt-database-design.md` — audit entity fields, tenant/project isolation, lifecycle and open questions (§§3–9).
- `docs/database/vgpt-database-design-review.md` — proposed schema scope, risk and integrity limitations.
- `docs/database/vgpt-postgresql-ddl-proposal.sql` — `audit_events` and `platform_audit_events` definitions and indexes; read as text only.
- `outputs/mvp-database-schema-approval-package.md` — 46-table proposal, 12/4/30 classification and remaining schema risks.
- `outputs/mvp-database-implementation-assessment.md` — MVP classification and audit limitations.
- `outputs/mvp-audit-schema-decision-closure.md` — owner-approved removal of only the two audit FKs to deferred run/session tables; run/session IDs remain without database-level FK validation.
- Related records: `docs/discovery/phase-0-step-4-decision-register-and-baseline.md` (Q-12 row; Specification §3.18/§7 evidence), `outputs/q-04-authorization-decision-closure.md` (approved access boundaries), and Q-11 in the Architecture Decision Register (protected-action inventory and approval rules remain open).

No source file or existing decision record was changed for this proposal.

## 2. Current state

- At proposal time, Q-12 was **Needs User Decision**; the owner has since approved the policy baseline recorded in the closure report. The Step 4 register says Specification §3.18 requires append-only auditing according to a retention policy and makes export conditional (“if approved”); Specification §7 requires approved retention/deletion rules, but values and policy are absent (`docs/discovery/phase-0-step-4-decision-register-and-baseline.md`, Q-12 row).
- The proposed 12-table core contains separate `audit_events` and `platform_audit_events`. The overall 46-table schema and database creation are not thereby approved (`outputs/mvp-database-schema-approval-package.md`, Approval state and MVP table scope).
- `audit_events` contains tenant/project context, actor, action, resource type/id, decision/outcome, correlation ID, nullable `run_id`/`session_id`, safe payload, and timestamp. It retains tenant and tenant-bound project FKs. Under the approved audit-schema adjustment, `run_id` and `session_id` have no database-level FK validation in this phase (`docs/database/vgpt-postgresql-ddl-proposal.sql`; `outputs/mvp-audit-schema-decision-closure.md`).
- `platform_audit_events` is separate and may identify a target tenant; it does not contain project/run/session columns (`docs/database/vgpt-postgresql-ddl-proposal.sql`).
- The DDL does not enforce append-only writes, event completeness, redaction, retention, deletion, access filtering, or export authorization (`docs/database/vgpt-database-design-review.md`, Security and isolation review; `outputs/mvp-database-schema-approval-package.md`, §4–5).
- Q-04 approves role boundaries and scoped least-privilege authorization, but concrete grants remain open. Platform Admin does not automatically receive customer project-data access (`outputs/q-04-authorization-decision-closure.md`). Q-11 protected-action list, approver eligibility, expiry and decision semantics remain open (Architecture Decision Register, Q-11).

## 3. Policy recommendations adopted in the owner baseline

### 3.1 Audit coverage

Adopt a documented event catalog with a named event category, required context, outcome, sensitivity classification and retention category for each event. The proposed minimum coverage is:

- Authentication and authorization outcomes handled or observed by the platform, including denied access. Never record credentials or token material.
- Tenant/company and project creation, status, configuration and administrative changes.
- User membership, project membership, role assignment, and permission grant/revocation changes, including actor and target scope.
- Security-sensitive configuration changes.
- Protected-action request, human decision, and execution result **only when the corresponding protected action and approval workflow are enabled under Q-11**.
- Platform administration and other administrative operations, written to the appropriate platform or tenant/project audit stream.

For the MVP, prioritize identity/profile, tenant/company, membership, project, role/grant and administrative events that the 12-table scope can identify. The event catalog and exact coverage remain owner decisions; no claim is made that the proposed schema or application currently emits these events.

### 3.2 Integrity and write control

Recommend append-only application behavior: a controlled backend audit-writing service is the sole normal writer; application-facing database credentials may insert and read records but may not update/delete them. Restrict privileged maintenance access, record its use, and periodically verify integrity. Separate operational maintenance from application runtime access.

The existing table definition does not itself guarantee append-only behavior or provide hash-chain fields. The owner selected restricted normal DB update/delete permissions, protected backups and monitoring as the MVP integrity baseline, and deferred cryptographic hash chaining. DDL alone does not enforce these controls.

### 3.3 Sensitive data protection

- Prohibit passwords, access tokens, refresh tokens, API keys, secret values and credential-bearing request/response bodies in audit fields.
- Use an allowlist of event fields and redact sensitive values before persistence; do not rely on `safe_payload` naming alone to guarantee safety.
- Record only personal/business data needed to identify the action and its outcome. Prefer stable IDs and categories over copying full object contents.
- Review any free-text reason/comment or payload field for sensitive information before writing or exporting.

### 3.4 Retention and archival

Recommend configurable retention by audit stream and event/data category, with separate platform and tenant/project policies. Define the retention period, archive treatment, deletion method and legal/regulatory exception for each category before implementation. The owner set a configurable 365-day provisional default, subject to applicable legal, regulatory and contractual requirements. Category-specific schedules and legal review remain deployment prerequisites.

Enforce expiry through a controlled scheduled process with a documented evidence trail; use protected archival storage only if separately approved. Record policy version/effective date and execution outcome. Do not retain indefinitely by default. If a legal hold or preservation obligation applies, suspend destruction only for its approved scope and duration, record the authority and review date, and resume deletion when it ends.

The 12-table schema has no retention-policy table. Therefore, the owner must decide whether MVP policy values are controlled deployment configuration or whether schema support is required in a later approved change. No table is added in this proposal.

### 3.5 Access control

- Platform audit reads and exports require an explicit authorized platform capability; assignment of Platform Admin alone must not imply customer project-data access.
- Tenant/project audit reads and exports require explicit tenant/project/resource authorization and must be filtered to that scope on the server.
- Apply least privilege and deny by default when the required scope or permission is absent. Do not treat UI hiding as enforcement.
- Agents and MCP tools cannot grant themselves audit access or alter audit records.
- Exact role/action/grant mapping remains open under Q-04. The recommendation does not create permission keys or grant values.

### 3.6 Export

Audit export is deferred from MVP by the owner. Any future export requires a separate decision, explicit scope authorization, field redaction and audit of the export action.

The MVP schema does not define an export job or file table. Export route, format details, maximum size, synchronous/asynchronous behavior, download lifetime, storage and notification are unresolved; do not assume an export workflow or add tables under this proposal.

### 3.7 Deletion

Define deletion as retention expiry plus any approved legal preservation exception. Specify whether expired rows are hard-deleted or moved to an approved archive, which actor/service may perform the operation, how completion is verified, and what minimal deletion evidence is retained. Deletion evidence must not reproduce the data being deleted. Record exceptions and deletion operations in the applicable audit stream without creating an infinite-retention loop. Exact policy and lawful basis remain for owner/security/legal review.

### 3.8 Traceability

Recommend a minimum event context of actor type and actor identifier when available, tenant, optional project, action, timestamp, outcome, correlation ID, and generic resource type/identifier where relevant. Define allowed actor types and treatment of unauthenticated/system/workload events before implementation; `actor_user_id` is nullable and the current schema does not establish a separate system-principal registry.

Keep platform and tenant/project events in their existing separate tables. Preserve `correlation_id` for cross-event grouping and `resource_type`/`resource_id` as generic references. Nullable `run_id` and `session_id` may carry future trace identifiers, but they have no FK validation in this phase; the retained check only requires project scope when either value is present. Later run/session table adoption can prompt a separately approved FK/schema review. Do not add deferred tables now.

## 4. Alternatives and trade-offs

| Area | Recommended direction | Alternative | Trade-off |
|---|---|---|---|
| Integrity | Append-only normal writes with constrained DB privileges, controlled writer and periodic verification. | Add hash chaining/signatures or externally protected immutable storage. | Stronger tamper evidence, with additional schema, operational, key-management or service decisions. |
| Retention | Category-based configurable periods, separate by platform vs tenant/project stream, with recorded archival/deletion. | One fixed period for all audit records. | Simpler to operate, but may over-retain some data or delete other records too early. |
| Export | Enable only after explicit authorization and owner approval; CSV/JSON candidates, with export itself audited. | No MVP export. | Reduces data-exfiltration and implementation risk, but limits audit portability. |
| Deletion | Expire by approved policy; archive only if approved; narrowly scoped legal hold with review and evidence. | Retain indefinitely. | Avoids deletion scheduling but increases privacy, cost and breach impact. |
| Coverage | Start with identity, tenancy, membership, project, authorization and administrative events; add protected-action events when Q-11 closes. | Defer all audit capture to a later phase. | Less MVP work but loses early security and accountability evidence. |

These are alternatives for decision review, not approved implementation choices.

## 5. Security implications

The recommended controls support accountability and least-privilege access but do not eliminate risks from privileged database operators, compromised backend credentials, unsafe payload construction, excessive retention, export leakage or incorrect tenant/project filtering. Controls must be tested at the backend boundary. A generic resource identifier is not an FK and cannot prove existence or ownership. A correlation ID is a grouping value, not an authorization token. No audit record should itself grant access.

Q-04 access boundaries remain binding. Q-11 approval requirements apply before protected actions execute; this proposal does not implement or authorize such actions. Q-03 identity approval remains unchanged; no token/session contents are to be stored in audit rows.

## 6. MVP versus future-phase scope

**MVP proposal (within the 12 approved tables):** use the existing `audit_events` and `platform_audit_events` structures; record the approved owner-selected event catalog; apply redaction, server-side scope checks, controlled writes and approved retention/deletion operations. Do not add tables. The current schema does not independently enforce immutability, retention, access policy, or event completeness.

**Conditional within MVP:** protected-action request/decision/execution events only if Q-11 closes and the relevant approval capability is included. The approval tables are currently optional/conditional, not among the required 12.

**Future phase:** FK-validated references to sessions/runs after those deferred tables are approved; any tamper-evident schema fields or external immutable archive; richer export job handling; new retention-policy storage. Each requires separate review and approval.

The existing classification remains 12 required, 4 optional/conditional, and 30 deferred (schema approval package and MVP implementation assessment). This proposal does not alter that classification.

## 7. Remaining operational and legal review items

1. Which event types are mandatory for the MVP and which actor/outcome details are required for each?
2. What is the approved append-only baseline, and is privilege separation plus monitoring sufficient, or is tamper-evident cryptographic/immutable storage required?
3. Which sensitive fields/categories must always be redacted or excluded, and who approves the event payload allowlist?
4. What retention periods apply by event/data category and separately to platform versus tenant/project audit?
5. What archival destination, if any, is permitted; when must records be permanently deleted; and what legal-hold exceptions and review controls apply?
6. Which explicit Q-04 capabilities may read or export platform audit, tenant audit and project audit? Does any separate just-in-time customer-data access exception exist for Platform Admin? No such access is assumed.
7. Is audit export in MVP approved? If yes, approve CSV/JSON support, scope, size, serialization/escaping, delivery/storage and expiry behavior.
8. Which actor types are valid for human, unauthenticated, service and workload events, and how are non-user actors represented and attributed?
9. Are nullable `run_id` and `session_id` sufficient traceability fields until deferred tables are approved, knowing that they are not FK-validated?
10. Who owns Q-12 policy approval, operations, security review and legal/privacy review? Existing records list owner as Unassigned (Step 4 Q-12).

The Q-12 policy baseline is approved. Remaining items above concern operational details and applicable legal review; they do not reopen the approved baseline or approve unlisted schema changes and grants.

## 8. Proposed acceptance criteria

The following are measurable criteria for review; they have not been implemented or tested:

1. An approved event matrix lists each MVP event with source, actor, tenant/project scope, required fields, outcome, sensitivity class and retention category; each event is assigned to exactly one audit stream.
2. Automated authorization checks deny cross-tenant/project audit reads and exports, deny access without an explicit approved capability, and confirm Platform Admin receives no automatic customer project audit access.
3. Automated write-path checks confirm the normal application principal can append audit events but cannot update or delete existing events; privileged maintenance access is separately restricted and attributable.
4. A payload test suite proves passwords, access/refresh tokens, API keys and configured sensitive fields are rejected or redacted before persistence and export.
5. Every approved write records the required actor/scope/action/time/outcome fields and a correlation ID where one exists; resource references are documented as generic and are not treated as FK-validated.
6. Retention tests using approved policy values show records are archived/deleted at the approved boundary, legal holds prevent deletion only for their recorded scope, and expiry resumes after hold release.
7. If export is approved, tests verify only authorized scope is exported, CSV/JSON serialization is safe, sensitive fields are redacted, and the export attempt/result is itself audited.
8. Integrity verification detects a controlled alteration in a test fixture or approved integrity mechanism and reports the result without exposing payload secrets.
9. Run/session traceability tests demonstrate that identifiers may be recorded only with a project context, while clearly confirming no database FK validation exists in the MVP.
10. Documentation and tests make clear that Q-12 approval is separate from schema creation approval and that protected-action logging depends on Q-11 scope.

## 9. Stop point

This document began as a policy proposal. The owner approval and its limits are recorded in `outputs/q-12-audit-policy-decision-closure.md`. This documentation update does not change DDL or create database objects.

