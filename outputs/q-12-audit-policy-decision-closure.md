# vGPT Q-12 Audit Policy Decision Closure

**Status: Owner-approved Q-12 policy baseline.** This closes Q-12 at the policy-baseline level only. It does not approve the overall database schema, PostgreSQL DDL implementation, database creation, or application security validation.

## 1. Owner-approved decisions

The owner approved the following MVP policy:

1. **Mandatory coverage:** authentication and authorization; tenant and project administration; membership and role changes; permission grant and revocation; security-sensitive configuration changes; and administrative operations. Protected-action approval/execution audit events are disabled until the Q-11 protected-action inventory and rules are approved.
2. **Write path and integrity:** application audit writes are append-only through a controlled backend service. Normal application database permissions must prohibit audit updates and deletes. Use protected backups and monitoring. Cryptographic hash chaining is deferred from MVP.
3. **Data protection:** never store passwords, access/refresh tokens, API keys or secret values. Apply field allowlisting and sensitive-data redaction.
4. **Retention:** configure retention by audit category and stream. Use 365 days as a provisional default baseline, subject to applicable legal, regulatory and contractual requirements. It is not a final legal determination or an instruction to override shorter/longer applicable requirements.
5. **Access:** keep platform audit access separate from tenant/project audit access. Require explicit authorization and deny by default. Platform Admin does not automatically access customer project audit data. No Q-04 permission grants or role/action mappings are created by this decision.
6. **Export:** defer audit export from MVP.
7. **Deletion:** use controlled expiry and deletion, with documented legal-hold exceptions.
8. **Actors and traceability:** support human, system, service and workload actor categories. Retain nullable `run_id`/`session_id`, generic resource references and correlation IDs without adding deferred tables.

## 2. Compatibility with approved decisions and schema

- **Q-03:** audit actor attribution may refer to the resolved user or a non-user actor category; audit data must never contain token/password material. The separate user and workload identity direction remains intact. Entra capability/licence verification remains a deployment prerequisite.
- **Q-04:** audit reads remain scope-authorized. Company membership does not imply all-project access; project membership does not imply all-resource access; Platform Admin does not gain automatic customer project-data access. Exact permission values and grant-resolution semantics remain open and are not invented here.
- **Q-11:** the human-approval principle is approved, but the exact protected-action inventory, approver eligibility and lifecycle rules remain unresolved. This baseline therefore keeps protected-action audit events disabled until the detailed Q-11 policy is approved; no bypass is implied.
- **Approved audit FK adjustment:** retain `run_id` and `session_id` as nullable traceability identifiers without database-level FK validation in this phase. Keep tenant/project constraints, generic resource fields, correlation IDs, and separate `audit_events`/`platform_audit_events`. No `sessions` or `agent_runs` table is added.
- **MVP schema scope:** unchanged at 12 required, 4 optional/conditional and 30 deferred. No table or DDL change is required for this policy approval.

## 3. Retention and legal-review limitation

The 365-day value is a **provisional configurable default baseline**. Before production use, the owner/operator must validate applicable laws, regulations, contracts, data categories, jurisdiction, legal-hold authority and deletion obligations with qualified legal/privacy reviewers. The default must be configurable so the applicable schedule can be applied. No legal conclusion or universal retention period is asserted here.

The current 12-table schema does not store a retention-policy matrix or legal-hold case record. Their technical representation and operational ownership remain implementation decisions; this closure does not add schema or tables. Retention enforcement must not be described as implemented until expiry, holds, deletion and evidence handling are implemented and tested.

## 4. Approval scope versus implementation

- Q-12 is **Approved for the policy baseline** listed in §1.
- Q-12 does **not** approve the 46-table proposal as a whole, any migration, database creation, a permission matrix, audit export, hash chaining, or protected-action behavior.
- Overall schema/database creation approval remains separate and is still not recorded.
- The policy baseline does not establish that audit event emitters, redaction, database privileges, backup protection, monitoring or deletion controls have been implemented or tested.

## 5. Acceptance criteria for implementation validation

These criteria are not claimed as tested:

1. An event catalog maps each approved mandatory category to event name, actor category, tenant/project scope, action, time, outcome, resource references and correlation ID where available.
2. Backend authorization denies audit access across tenant/project boundaries and denies access without explicit approved capability; Platform Admin has no automatic customer audit access.
3. The normal application DB identity cannot update/delete audit records; only the controlled writer performs normal appends, with privileged maintenance access separately controlled and attributed.
4. Automated payload checks confirm passwords, tokens, API keys and secret values are rejected or redacted before persistence.
5. Retention is configurable by stream/category; tests verify the provisional 365-day default and approved category overrides, expiry, deletion evidence and legal-hold behavior against the applicable reviewed policy.
6. Export endpoints are absent/disabled in MVP. Protected-action audit events are absent/disabled until Q-11 detailed approval.
7. Run/session IDs do not require `sessions` or `agent_runs`; tests and documentation clearly state they are not FK-validated by the database in this phase.
8. Protected backups and monitoring are verified through documented operational checks. Cryptographic hash chaining is not part of MVP acceptance.

## 6. Records updated

- `docs/architecture/vgpt-architecture-decision-register.md` — Q-12 baseline status and outcome recorded; unrelated statuses preserved.
- `docs/discovery/phase-0-step-4-decision-register-and-baseline.md` — Q-12 row and approval totals reconciled.
- `outputs/mvp-database-schema-approval-package.md` — policy approval recorded separately from schema/database approval.
- `outputs/mvp-database-implementation-assessment.md` — Q-12 policy baseline distinguished from technical enforcement and remaining schema gaps.
- `outputs/phase-0-architecture-approval-reconciliation.md` — later Q-12 approval added; pending decision list corrected.
- `docs/database/vgpt-database-design.md` and `docs/database/vgpt-database-design-review.md` — audit policy status and remaining implementation limits reconciled.
- `outputs/q-12-audit-policy-decision-proposal.md` — marked as historical and superseded by this closure for owner decisions.
- `outputs/q-12-audit-policy-decision-closure.md` — this closure.

## 7. Validation and stop point

- Q-12 baseline decisions are recorded consistently in the Architecture Decision Register, Step 4 register, Phase 0 approval reconciliation, database approval package, implementation assessment and database design/review records.
- Q-04 permission values are not added or implied. Platform Admin’s no-automatic-customer-data rule is preserved.
- Q-11 remains approved at the human-approval principle level only; the protected-action list/rules remain open, and protected-action audit stays disabled pending their approval.
- No table was added and the classification remains 12 required, 4 optional/conditional and 30 deferred.
- PostgreSQL DDL is unchanged. No migration, application code, database object, frontend file, package or cloud resource was created or modified for this decision closure.
- Overall schema/database creation remains not approved. Legal/regulatory/contractual validation of the provisional 365-day baseline, detailed event mapping, operational ownership and implementation/testing remain outstanding.
