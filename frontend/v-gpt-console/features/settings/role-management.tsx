"use client";

import { Fragment, useEffect, useMemo, useState } from "react";
import { Search, ShieldCheck } from "lucide-react";
import { useAuth } from "../../services/auth-context";
import { approvalDetails, assignScopedRole, cancelApprovalRequest, createApprovalRequest, decideApprovalRequest, executeApprovedRequest, getAccessAudit, getCompanyMembers, getProjectMembers, getRoleManagementData, getScopedPermissionGrants, grantScopedPermission, listApprovalRequests, revokeScopedPermission, revokeScopedRole, type AccessAuditPage, type ApprovalRequestView, type PermissionScopeInput, type RoleManagementData, type ScopedPermissionGrant, type ScopedRoleAssignment } from "../../services/auth-client";
import { EmptyState, ErrorState, LoadingState, PageHeader } from "../../components/ui/primitives";
import { CompanyOnboarding } from "./company-onboarding";

type AccessTab = "approvals" | "history" | "audit" | "users" | "roles" | "permissions" | "effective" | "company" | "project";
const scopeLabels = { platform: "Platform", tenant: "Company", project: "Project" } as const;

function assignmentNames(assignments: ScopedRoleAssignment[]) {
  return assignments.length ? assignments.map(item => item.roleName).join(", ") : "No role assignment recorded";
}

type MemberScopeOption = { key: string; label: string; tenantId: string; projectId?: string };

type ManagementScope = { key: string; label: string; scope: PermissionScopeInput };

function AccessAuditHistory({ scopes }: { scopes: ManagementScope[] }) {
  const [selected, setSelected] = useState(scopes[0]?.key ?? "");
  const [page, setPage] = useState(1);
  const [data, setData] = useState<AccessAuditPage | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");
  const [query, setQuery] = useState("");
  const scope = scopes.find(item => item.key === selected);
  const visibleEvents = data?.items.filter(item => `${item.action} ${item.actorUserId ?? ""} ${item.resourceType} ${item.resourceId ?? ""} ${item.outcome ?? ""} ${item.correlationId ?? ""}`.toLowerCase().includes(query.trim().toLowerCase())) ?? [];
  useEffect(() => {
    if (!scope) { setData(null); return; }
    let active = true;
    setLoading(true); setError("");
    getAccessAudit(scope.scope, page).then(result => { if (active) setData(result); })
      .catch(failure => { if (active) { setData(null); setError(failure instanceof Error ? failure.message : "Audit history is unavailable."); } })
      .finally(() => { if (active) setLoading(false); });
    return () => { active = false; };
  }, [scope, page]);
  return <section className="panel" aria-label="Access audit history"><div className="panel-title"><div><h2>Access audit history</h2><p>Persisted events in an exact authorized scope</p></div></div>
    {!scopes.length ? <EmptyState title="No authorized audit scope" detail="Audit records require an exact active platform, company or project permission." /> : <>
      <label className="field"><span>Audit scope</span><select value={selected} onChange={event => { setSelected(event.target.value); setPage(1); }}>{scopes.map(item => <option key={item.key} value={item.key}>{item.label}</option>)}</select></label>
      <label className="field"><span>Search this page</span><input type="search" value={query} onChange={event => setQuery(event.target.value)} placeholder="Action, actor, target, outcome or correlation" /></label>
      {loading ? <LoadingState /> : error ? <ErrorState message={error} /> : !visibleEvents.length ? <EmptyState title="No matching audit events" detail="No records match this page and scope." /> : <div className="table-scroll"><table><thead><tr><th>Time</th><th>Action</th><th>Actor</th><th>Target</th><th>Outcome</th><th>Correlation</th></tr></thead><tbody>{visibleEvents.map(item => <tr key={item.id}><td>{new Date(item.occurredAt).toLocaleString()}</td><td>{item.action}</td><td>{item.actorUserId ?? "System"}</td><td>{item.resourceType} {item.resourceId ?? ""}</td><td>{item.outcome ?? item.decision ?? "—"}</td><td>{item.correlationId ?? "—"}</td></tr>)}</tbody></table></div>}
      <div className="table-toolbar"><button type="button" className="plain-control" disabled={page === 1 || loading} onClick={() => setPage(value => value - 1)}>Previous</button><span>Page {page}</span><button type="button" className="plain-control" disabled={!data?.hasMore || loading} onClick={() => setPage(value => value + 1)}>Next</button></div>
    </>}
  </section>;
}

function RoleChangePanel({ data, scopes, onChanged }: { data: RoleManagementData; scopes: ManagementScope[]; onChanged: () => void }) {
  const [scopeKey, setScopeKey] = useState(scopes[0]?.key ?? "");
  const [roleId, setRoleId] = useState(data.roles[0]?.id ?? "");
  const [permissionKey, setPermissionKey] = useState(data.permissionDefinitions[0]?.permissionKey ?? "");
  const [effect, setEffect] = useState<"allow" | "deny">("allow");
  const [targetUserId, setTargetUserId] = useState("");
  const [reason, setReason] = useState("");
  const [message, setMessage] = useState("");
  const [busy, setBusy] = useState(false);
  const [matrix, setMatrix] = useState<ScopedPermissionGrant[] | null>(null);
  const [matrixError, setMatrixError] = useState("");
  const [matrixLoading, setMatrixLoading] = useState(false);
  const [refresh, setRefresh] = useState(0);
  const scope = scopes.find(option => option.key === scopeKey);
  const roleAssignDefinition = data.permissionDefinitions.find(item => item.permissionKey === "rbac.role.assign");
  const permissionGrantDefinition = data.permissionDefinitions.find(item => item.permissionKey === "rbac.permission.grant");
  const canAssign = Boolean(roleAssignDefinition?.enabled && !roleAssignDefinition.requiresHumanApproval && scope && data.access.effectivePermissions.some(item => item.permissionKey === "rbac.role.assign" && item.scope === scope.scope.type && item.tenantId === (scope.scope.tenantId ?? null) && item.projectId === (scope.scope.projectId ?? null)));
  const canGrant = Boolean(permissionGrantDefinition?.enabled && !permissionGrantDefinition.requiresHumanApproval && scope && data.access.effectivePermissions.some(item => item.permissionKey === "rbac.permission.grant" && item.scope === scope.scope.type && item.tenantId === (scope.scope.tenantId ?? null) && item.projectId === (scope.scope.projectId ?? null)));
  const role = data.roles.find(item => item.id === roleId);
  const definition = data.permissionDefinitions.find(item => item.permissionKey === permissionKey);
  const grant = !matrixLoading && matrix?.find(g => g.roleId === roleId && g.permissionKey === permissionKey && g.effect === effect && g.definitionVersion === definition?.version);
  const scopeRoleMatches = Boolean(scope && role && role.scope === (scope.scope.type === "platform" ? "platform" : scope.scope.type === "tenant" ? "tenant" : "project"));
  const scopePermissionMatches = Boolean(scope && definition?.compatibleScopes.includes(scope.scope.type));

  useEffect(() => { if (!scopes.some(item => item.key === scopeKey)) setScopeKey(scopes[0]?.key ?? ""); }, [scopeKey, scopes]);
  useEffect(() => {
    if (!scope) { setMatrix(null); setMatrixError(""); return; }
    let active = true;
    setMatrix(null); setTargetUserId(""); setReason("");
    setMatrixLoading(true); setMatrixError("");
    getScopedPermissionGrants(scope.scope)
      .then(rows => { if (active) setMatrix(rows); })
      .catch(failure => { if (active) { setMatrix(null); setMatrixError(failure instanceof Error ? failure.message : "The permission matrix is unavailable."); } })
      .finally(() => { if (active) setMatrixLoading(false); });
    return () => { active = false; };
  }, [refresh, scope]);
  useEffect(() => {
    const first = data.roles.find(item => item.scope === (scope?.scope.type === "platform" ? "platform" : scope?.scope.type === "tenant" ? "tenant" : "project"));
    if (first && !data.roles.some(item => item.id === roleId && item.scope === first.scope)) setRoleId(first.id);
  }, [data.roles, roleId, scope]);
  useEffect(() => {
    const first = data.permissionDefinitions.find(item => item.compatibleScopes.includes(scope?.scope.type ?? "platform"));
    if (first && !data.permissionDefinitions.some(item => item.permissionKey === permissionKey && item.compatibleScopes.includes(scope?.scope.type ?? "platform"))) setPermissionKey(first.permissionKey);
  }, [data.permissionDefinitions, permissionKey, scope]);

  async function run(action: () => Promise<unknown>) {
    setBusy(true); setMessage("");
    try { await action(); setMessage("Request submitted. Review its status in Approval requests."); setRefresh(value => value + 1); onChanged(); }
    catch (failure) { setMessage(failure instanceof Error ? failure.message : "The access change could not be completed."); }
    finally { setBusy(false); }
  }

  return <section className="panel settings-panel role-mutation-panel" aria-labelledby="role-mutation-heading">
    <div className="panel-title"><div><h2 id="role-mutation-heading">Role and permission changes</h2><p>Scope-bound requests use current server-side authority and are audited.</p></div></div>
    <div className="role-access-boundary notice" role="note"><ShieldCheck size={18} aria-hidden="true"/><span>Protected write operations stay unavailable while their approval safeguards are disabled. No role or permission is granted automatically.</span></div>
    {!scopes.length ? <EmptyState title="No administrative scope available" detail="An exact active role assignment is required before a company or project can be selected." /> : <>
      <label className="field"><span>Authorized scope</span><select aria-label="Role management scope" value={scopeKey} onChange={event => setScopeKey(event.target.value)}>{scopes.map(item => <option key={item.key} value={item.key}>{item.label}</option>)}</select></label>
      <label className="field"><span>Reason for approval request</span><input value={reason} maxLength={512} onChange={event => setReason(event.target.value)} placeholder="Explain the access change" /></label>
      <div className="form-grid">
        <fieldset disabled={!scopeRoleMatches || busy}>
          <legend>Assign or revoke a role</legend>
          <label className="field"><span>System role</span><select value={roleId} onChange={event => setRoleId(event.target.value)}>{data.roles.filter(item => item.scope === (scope?.scope.type === "platform" ? "platform" : scope?.scope.type === "tenant" ? "tenant" : "project")).map(item => <option key={item.id} value={item.id}>{item.name}</option>)}</select></label>
          <label className="field"><span>Existing active member user ID</span><input value={targetUserId} onChange={event => setTargetUserId(event.target.value)} placeholder="User ID" /></label>
          <div className="inline-actions"><button type="button" disabled={!canAssign || !targetUserId} onClick={() => scope && role && run(() => assignScopedRole({ roleId, targetUserId, scope: scope.scope }))}>Assign role</button><button type="button" disabled={!canAssign || !targetUserId} onClick={() => scope && role && run(() => revokeScopedRole({ roleId, targetUserId, scope: scope.scope }))}>Revoke role</button></div>
          <div className="inline-actions"><button type="button" disabled={!targetUserId || reason.trim().length < 3} onClick={() => scope && role && run(() => createApprovalRequest({ actionKey: role.name === "Company Admin" ? "access.bootstrap.company_admin" : "rbac.role.assign", targetUserId, roleId, scope: scope.scope, reason: reason.trim() }))}>{role?.name === "Company Admin" ? "Request first administrator review" : "Request role assignment approval"}</button><button type="button" disabled={!targetUserId || reason.trim().length < 3} onClick={() => scope && role && run(() => createApprovalRequest({ actionKey: "rbac.role.revoke", targetUserId, roleId, scope: scope.scope, reason: reason.trim() }))}>Request role revocation approval</button></div>
        </fieldset>
        <fieldset disabled={!scopePermissionMatches || busy}>
          <legend>Grant or revoke a permission</legend>
          <label className="field"><span>Permission</span><select value={permissionKey} onChange={event => setPermissionKey(event.target.value)}>{data.permissionDefinitions.filter(item => item.compatibleScopes.includes(scope?.scope.type ?? "platform")).map(item => <option key={`${item.permissionKey}:${item.version}`} value={item.permissionKey}>{item.permissionKey} · v{item.version}{item.requiresHumanApproval ? " · protected" : ""}</option>)}</select></label>
          <label className="field"><span>Effect</span><select value={effect} onChange={event => setEffect(event.target.value as "allow" | "deny")}><option value="allow">Allow</option><option value="deny">Deny</option></select></label>
          <div className="inline-actions"><button type="button" disabled={!canGrant || !roleId || !definition} onClick={() => scope && definition && run(() => grantScopedPermission({ roleId, permissionKey, definitionVersion: definition.version, effect, scope: scope.scope }))}>Grant permission</button><button type="button" disabled={!canGrant || !roleId || !definition} onClick={() => scope && definition && run(() => revokeScopedPermission({ roleId, permissionKey, definitionVersion: definition.version, effect, scope: scope.scope }))}>Revoke permission</button></div>
          <div className="inline-actions"><button type="button" disabled={!definition?.enabled || !roleId || reason.trim().length < 3} onClick={() => scope && definition && run(() => createApprovalRequest({ actionKey: "rbac.permission.grant", roleId, permissionKey, definitionVersion: definition.version, effect, scope: scope.scope, reason: reason.trim() }))}>Request permission grant approval</button><button type="button" disabled={!grant || reason.trim().length < 3} onClick={() => scope && definition && run(() => createApprovalRequest({ actionKey: "rbac.permission.revoke", grantId: grant ? grant.id : undefined, roleId, permissionKey, definitionVersion: definition.version, effect, scope: scope.scope, reason: reason.trim() }))}>Request permission revocation approval</button></div>
        </fieldset>
      </div>
      <div className="panel role-permission-matrix" aria-live="polite">
        <div className="panel-title"><div><h3>Scoped permission matrix</h3><p>Only active grants for the selected scope are shown.</p></div></div>
        {matrixLoading ? <LoadingState /> : matrixError ? <ErrorState message={matrixError} /> : matrix && scope ? <div className="table-scroll"><table><thead><tr><th>Role</th><th>Permission</th><th>Version</th><th>Effect</th><th>Granted</th></tr></thead><tbody>
          {data.roles.filter(item => item.scope === (scope!.scope.type === "platform" ? "platform" : scope!.scope.type === "tenant" ? "tenant" : "project")).flatMap(item => data.permissionDefinitions.filter(entry => entry.compatibleScopes.includes(scope!.scope.type)).map(entry => {
            const grant = matrix.find(row => row.roleId === item.id && row.permissionKey === entry.permissionKey && row.definitionVersion === entry.version);
            return <tr key={`${item.id}:${entry.permissionKey}:${entry.version}`}><td>{item.name}</td><td>{entry.permissionKey}</td><td>{entry.version}</td><td>{grant ? <span className={grant.effect === "allow" ? "badge badge-green" : "badge badge-red"}>{grant.effect === "allow" ? "Allow" : "Deny"}</span> : <span className="badge badge-gray">No grant</span>}</td><td>{grant ? new Date(grant.grantedAt).toLocaleString() : "—"}</td></tr>;
          }))}
        </tbody></table></div> : <EmptyState title="No matrix available" detail="The matrix requires the scoped catalogue-read permission." />}
      </div>
    </>}
    {message && <p role="status" className="role-access-footnote">{message}</p>}
    <p className="role-access-footnote">Company Admin bootstrap and Q-11 protected actions remain fail-closed. The API independently validates target membership, actor authority ceiling, exact scope, and self-elevation rules.</p>
  </section>;
}

function ApprovalInbox({ changed, readOnly, initialPending = true }: { changed: () => void; readOnly: boolean; initialPending?: boolean }) {
  const [items, setItems] = useState<ApprovalRequestView[]>([]);
  const [details, show] = useState<Awaited<ReturnType<typeof approvalDetails>>>();
  const [reason, setReason] = useState("");
  const [busy, setBusy] = useState(true);
  const [error, fail] = useState("");
  const [notice, notify] = useState("");
  const [pending, filter] = useState(initialPending);
  const [query, setQuery] = useState("");
  async function load(id?: string, operation?: () => Promise<{code:string}>) {
    setBusy(true); fail(""); notify(""); show(undefined);
    try {
      if (operation) {
        const result = await operation();
        notify(result.code === "pending" ? "Review saved. Another reviewer is required." : "Recorded · " + result.code);
        if (result.code === "executed") changed();
      }
      setItems(await listApprovalRequests());
      if (id) show(await approvalDetails(id));
      setReason("");
    } catch (e) { setItems([]); fail(e instanceof Error ? e.message : "Unable to load approvals."); }
    finally { setBusy(false); }
  }
  useEffect(() => {
    let active = true;
    listApprovalRequests().then(result => { if (active) setItems(result); })
      .catch(e => { if (active) { setItems([]); fail(e instanceof Error ? e.message : "Unable to load approvals."); } })
      .finally(() => { if (active) setBusy(false); });
    return () => { active = false; };
  }, []);
  const r = details?.request;
  const rows = items.filter(i => (!pending || (i.status === "pending" && Date.parse(i.expiresAt) > Date.now())) && `${i.actionKey} ${i.scopeType} ${i.tenantId ?? ""} ${i.projectId ?? ""} ${i.requesterUserId} ${i.targetUserId ?? ""} ${i.roleId ?? ""} ${i.status}`.toLowerCase().includes(query.trim().toLowerCase()));
  return <section className="panel role-permission-matrix">
    <div className="panel-title"><h3>{pending ? "Approval inbox" : "Approval history"}</h3><div className="inline-actions">
      <button disabled={busy} onClick={() => { filter(!pending); show(undefined); }}>{pending ? "View history" : "Pending requests"}</button>
      <button disabled={busy} onClick={() => void load()}>Refresh</button></div></div>
    <p role="status">{busy ? "Loading approvals…" : notice}</p>{error && <p role="alert">Approval requests unavailable. {error}</p>}
    <label className="field"><span>Search visible requests</span><input type="search" value={query} onChange={event => setQuery(event.target.value)} placeholder="Action, requester, role, scope or status" /></label>
    {rows.length ? <div className="table-scroll"><table><thead><tr><th>Action</th><th>Scope</th><th>Status</th><th>Expires</th><th>Review</th></tr></thead><tbody>
    {rows.map(i => <tr key={i.id}><td>{i.actionKey}</td><td>{i.projectId || i.tenantId || i.scopeType}</td>
      <td><span className="badge badge-blue">{i.executedAt ? "Executed" : ["pending","approved"].includes(i.status) && Date.parse(i.expiresAt)<=Date.now() ? "Expired" : i.status}</span></td>
      <td>{new Date(i.expiresAt).toLocaleString()}</td><td><button disabled={busy} onClick={() => void load(i.id)}>Details</button></td></tr>)}
    </tbody></table></div> : !busy && !error && <EmptyState title="No requests" detail="Only requests visible to your account appear here."/>}
    {details && r && <section className="panel settings-panel" style={{overflowWrap:"anywhere"}}>
      <h3>Request details · {r.actionKey}</h3><p>{r.requestReason}</p>
      <p>Requester · {r.requesterUserId}</p><p>Scope · {[r.scopeType,r.tenantId,r.projectId].filter(Boolean).join(" / ")}</p>
      <p>Target · {[r.targetUserId,r.roleId,r.permissionKey,r.definitionVersion,r.effect,r.grantId].filter(Boolean).join(" · ")}</p>
      <p>Requested {new Date(r.requestedAt).toLocaleString()} · Expires {new Date(r.expiresAt).toLocaleString()}</p>
      <p>Correlation ID · {r.correlationId}</p><h4>Decision history</h4>
      {details.reviews.map(v => <p key={v.reviewerUserId}>{new Date(v.decidedAt).toLocaleString()} · {v.reviewerUserId} · {v.decision} {v.reason}</p>)}
      <p>{r.status} {r.decisionReason} {r.executedAt && "Executed " + new Date(r.executedAt).toLocaleString()}</p>
      {!readOnly && (details.canReview || details.canCancel) && <label className="field"><span>Reason required for rejection or cancellation</span><input maxLength={512} value={reason} onChange={e=>setReason(e.target.value)}/></label>}
      <div className="inline-actions">
      {!readOnly && details.canReview && <><button disabled={busy} onClick={()=>void load(r.id,()=>decideApprovalRequest(r.id,"approved",reason.trim()))}>Approve</button>
      <button disabled={busy || !reason.trim()} onClick={()=>void load(r.id,()=>decideApprovalRequest(r.id,"rejected",reason.trim()))}>Reject</button></>}
      {!readOnly && details.canCancel && <button disabled={busy || !reason.trim()} onClick={()=>void load(r.id,()=>cancelApprovalRequest(r.id,reason.trim()))}>Cancel request</button>}
      {!readOnly && details.canExecute && <button disabled={busy} onClick={()=>void load(r.id,()=>executeApprovedRequest(r.id))}>Execute approved operation</button>}
      <button onClick={()=>show(undefined)}>Close</button></div>
    </section>}
  </section>;
}

function MemberDirectory({ title, description, options, roleName }: { title: string; description: string; options: MemberScopeOption[]; roleName?: string }) {
  const [selected, setSelected] = useState("");
  const [query, setQuery] = useState("");
  const [page, setPage] = useState(1);
  const [members, setMembers] = useState<Awaited<ReturnType<typeof getCompanyMembers>> | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");

  useEffect(() => {
    if (!options.some(option => option.key === selected)) {
      setSelected(options[0]?.key ?? "");
      setPage(1);
    }
  }, [options, selected]);

  useEffect(() => {
    const scope = options.find(option => option.key === selected);
    if (!scope) { setMembers(null); setError(""); return; }
    let active = true;
    setLoading(true);
    setError("");
    setQuery("");
    const request = scope.projectId
      ? getProjectMembers(scope.tenantId, scope.projectId, page)
      : getCompanyMembers(scope.tenantId, page);
    request.then(result => { if (active) setMembers(result); })
      .catch(failure => { if (active) { setMembers(null); setError(failure instanceof Error ? failure.message : "Membership information is unavailable."); } })
      .finally(() => { if (active) setLoading(false); });
    return () => { active = false; };
  }, [options, page, selected]);

  const matches = members?.members.filter(member => (!roleName || member.roles.includes(roleName)) &&
    [member.displayName, member.email, member.userStatus, member.membershipStatus, ...member.roles]
      .some(value => value?.toLowerCase().includes(query.trim().toLowerCase()))) ?? [];

  return <section className="panel role-member-directory" aria-label={title}>
    <div className="panel-title"><div><h3>{title}</h3><p>{description}</p></div></div>
    {!options.length ? <EmptyState title="No authorized scope available" detail="Membership details appear only for a company or project where your current permissions allow this read." /> : <>
      <label className="field"><span>Access scope</span><select aria-label={`${title} scope`} value={selected} onChange={event => { setSelected(event.target.value); setPage(1); }}>
        {options.map(option => <option key={option.key} value={option.key}>{option.label}</option>)}
      </select></label>
      {loading ? <LoadingState /> : error ? <ErrorState message={error} /> : members?.members.length ? <>
        <div className="table-toolbar"><label className="input-icon role-search">
          <Search size={16} aria-hidden="true" />
          <input type="search" aria-label={title + " search this page"} placeholder="Search this page by name, email, status or role" value={query} onChange={e => setQuery(e.target.value)} />
        </label></div>
        <div className="table-scroll"><table><thead><tr><th>User</th><th>Email</th><th>Account</th><th>Membership</th><th>Roles</th></tr></thead><tbody>{!matches.length && <tr><td colSpan={5}>No matches on this page.</td></tr>}{matches.map(member => <tr key={member.userId}><td><strong>{member.displayName || "Name not provided"}</strong></td><td>{member.email || "Email not provided"}</td><td>{member.userStatus}</td><td>{member.membershipStatus}</td><td>{member.roles.length ? member.roles.join(", ") : "No role assignment"}</td></tr>)}</tbody></table></div>
        <div className="table-toolbar"><span className="role-access-footnote">Page {members.page} · up to {members.pageSize} users</span><div><button type="button" className="plain-control" disabled={page <= 1} onClick={() => setPage(value => Math.max(1, value - 1))}>Previous</button> <button type="button" className="plain-control" disabled={!members.hasMore} onClick={() => setPage(value => value + 1)}>Next</button></div></div>
      </> : !loading && !error ? <EmptyState title="No memberships found" detail="There are no membership records in this authorized scope." /> : null}
    </>}
    <p className="role-access-footnote">This view is read-only. Membership and role changes remain unavailable until the required authorization and approval safeguards are enabled.</p>
  </section>;
}

function RoleDetails({ role, scopes, onClose }: { role: RoleManagementData["roles"][number]; scopes: ManagementScope[]; onClose: () => void }) {
  const matching = scopes.filter(item => item.scope.type === role.scope);
  const [scopeKey, setScopeKey] = useState(matching[0]?.key ?? "");
  const [grants, setGrants] = useState<ScopedPermissionGrant[] | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");
  const scope = matching.find(item => item.key === scopeKey);
  useEffect(() => {
    if (!scope) { setGrants(null); return; }
    let active = true;
    setLoading(true); setError(""); setGrants(null);
    getScopedPermissionGrants(scope.scope).then(rows => { if (active) setGrants(rows.filter(row => row.roleId === role.id)); })
      .catch(failure => { if (active) setError(failure instanceof Error ? failure.message : "Role permissions are unavailable."); })
      .finally(() => { if (active) setLoading(false); });
    return () => { active = false; };
  }, [scope, role.id]);
  const memberOptions = useMemo(() => scope?.scope.tenantId ? [{ key: scope.key, label: scope.label, tenantId: scope.scope.tenantId, projectId: scope.scope.projectId ?? undefined }] : [], [scope?.key, scope?.label, scope?.scope.tenantId, scope?.scope.projectId]);
  return <section className="panel role-platform-panel" aria-label="Role details"><div className="panel-title"><div><h3>{role.name}</h3><p>{role.description || "No description recorded"}</p></div><button type="button" className="plain-control" onClick={onClose}>Close details</button></div>
    <div className="profile-grid role-user-profile"><div><small>Scope</small><strong>{scopeLabels[role.scope]}</strong></div><div><small>Role type</small><strong>{role.systemDefined ? "Protected system role" : "Custom role"}</strong></div></div>
    {!matching.length ? <EmptyState title="No authorized scope" detail="Role permissions and assigned users require an exact scope you may read." /> : <>
      <label className="field"><span>Authorization scope</span><select value={scopeKey} onChange={event => setScopeKey(event.target.value)}>{matching.map(item => <option key={item.key} value={item.key}>{item.label}</option>)}</select></label>
      {loading ? <LoadingState /> : error ? <ErrorState message={error} /> : !grants?.length ? <EmptyState title="No visible permission grants" detail="No active grants for this role are available in the selected scope." /> : <div className="table-scroll"><table><thead><tr><th>Permission</th><th>Effect</th><th>Version</th><th>Granted</th></tr></thead><tbody>{grants.map(grant => <tr key={grant.id}><td>{grant.permissionKey}</td><td>{grant.effect}</td><td>{grant.definitionVersion}</td><td>{new Date(grant.grantedAt).toLocaleString()}</td></tr>)}</tbody></table></div>}
      {role.scope !== "platform" && <MemberDirectory title={`Users with ${role.name}`} description="Current assignments visible in this exact scope and page." options={memberOptions} roleName={role.name} />}
    </>}
  </section>;
}

export function RoleManagement() {
  const auth = useAuth();
  const [tab, setTab] = useState<AccessTab>("roles");
  const [data, setData] = useState<RoleManagementData | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [search, setSearch] = useState("");
  const [permissionSearch, setPermissionSearch] = useState("");
  const [roleScopeFilter, setRoleScopeFilter] = useState("all");
  const [roleTypeFilter, setRoleTypeFilter] = useState("all");
  const [selectedRoleId, setSelectedRoleId] = useState<string | null>(null);
  const [refresh, setRefresh] = useState(0);

  useEffect(() => {
    let active = true;
    setError("");
    setLoading(true);
    getRoleManagementData().then(result => { if (active) setData(result); })
      .catch(failure => { if (active) setError(failure instanceof Error ? failure.message : "Role information is unavailable."); })
      .finally(() => { if (active) setLoading(false); });
    return () => { active = false; };
  }, [refresh]);

  const filteredRoles = useMemo(() => (data?.roles ?? []).filter(role =>
    `${role.name} ${role.description ?? ""} ${scopeLabels[role.scope]}`.toLowerCase().includes(search.trim().toLowerCase()) &&
    (roleScopeFilter === "all" || role.scope === roleScopeFilter) &&
    (roleTypeFilter === "all" || (role.systemDefined ? "system" : "custom") === roleTypeFilter)), [data, search, roleScopeFilter, roleTypeFilter]);
  const selectedRole = data?.roles.find(role => role.id === selectedRoleId);
  const memberCompanyOptions = useMemo(() => {
    const names = new Map<string, string>();
    if (auth.state.status === "authenticated") for (const tenant of auth.state.workspace.tenants) names.set(tenant.id, tenant.name);
    for (const assignment of data?.access.companyAssignments ?? []) if (assignment.tenantId) names.set(assignment.tenantId, assignment.tenantName || "Authorized company");
    return [...names].map(([tenantId, label]) => ({ key: tenantId, tenantId, label }));
  }, [auth.state, data]);
  const memberProjectOptions = useMemo(() => {
    const projects = new Map<string, MemberScopeOption>();
    if (auth.state.status === "authenticated") for (const project of auth.state.workspace.projects) projects.set(`${project.tenantId}:${project.id}`, { key: `${project.tenantId}:${project.id}`, tenantId: project.tenantId, projectId: project.id, label: project.name });
    for (const assignment of data?.access.projectAssignments ?? []) if (assignment.tenantId && assignment.projectId) projects.set(`${assignment.tenantId}:${assignment.projectId}`, { key: `${assignment.tenantId}:${assignment.projectId}`, tenantId: assignment.tenantId, projectId: assignment.projectId, label: assignment.projectName || "Authorized project" });
    return [...projects.values()];
  }, [auth.state, data]);
  const managementScopes = useMemo<ManagementScope[]>(() => {
    const scopes: ManagementScope[] = [];
    if (data?.access.platformAssignments.length) scopes.push({ key: "platform", label: "Platform", scope: { type: "platform" } });
    for (const assignment of data?.access.companyAssignments ?? []) if (assignment.tenantId) scopes.push({ key: `tenant:${assignment.tenantId}`, label: assignment.tenantName || "Company", scope: { type: "tenant", tenantId: assignment.tenantId } });
    for (const assignment of data?.access.projectAssignments ?? []) if (assignment.tenantId && assignment.projectId) scopes.push({ key: `project:${assignment.tenantId}:${assignment.projectId}`, label: assignment.projectName || "Project", scope: { type: "project", tenantId: assignment.tenantId, projectId: assignment.projectId } });
    return [...new Map(scopes.map(item => [item.key, item])).values()];
  }, [data]);

  const tabButton = (value: AccessTab, label: string) => <button key={value} type="button" role="tab" aria-selected={tab === value} className={tab === value ? "selected" : ""} onClick={() => setTab(value)}>{label}</button>;
  const assignmentsForCompany = (tenantId: string) => (data?.access.companyAssignments ?? []).filter(item => item.tenantId === tenantId);
  const assignmentsForProject = (projectId: string, tenantId: string) => (data?.access.projectAssignments ?? []).filter(item => item.projectId === projectId && item.tenantId === tenantId);

  return <>
    <PageHeader eyebrow="ACCESS GOVERNANCE" title="Roles & access" subtitle="Review the approved role catalogue and your current company and project assignments." />
    <div className="settings-tabs role-access-tabs" role="tablist" aria-label="Roles and access sections">
      {tabButton("users", "User management")}{tabButton("roles", "Role catalogue")}{tabButton("permissions", "Permission matrix")}{tabButton("effective", "Effective permissions")}{tabButton("company", "Company access")}{tabButton("project", "Project access")}{tabButton("approvals", "Approval inbox")}{tabButton("history", "Approval history")}{tabButton("audit", "Access audit")}
    </div>

    <div className="role-access-boundary notice" role="note">
      <ShieldCheck size={18} aria-hidden="true" />
      <span>Changes require independent review. Approval alone does not change access.</span>
    </div>

    {loading ? <LoadingState /> : error ? <ErrorState message={error} /> : !data ? <ErrorState message="Role information is unavailable." /> : <>
      {!data.access.permissionEvaluationAvailable && <div role="alert" className="notice">
        Role assignments and effective permissions are unavailable. Access changes are disabled.
        <button type="button" className="plain-control" onClick={() => setRefresh(value => value + 1)}>Retry</button>
      </div>}
      {tab === "approvals" && <ApprovalInbox readOnly={!data.access.permissionEvaluationAvailable} key={refresh} changed={() => setRefresh(value => value + 1)} />}
      {tab === "history" && <ApprovalInbox initialPending={false} readOnly={!data.access.permissionEvaluationAvailable} key={refresh} changed={() => setRefresh(value => value + 1)} />}
      {tab === "audit" && <AccessAuditHistory scopes={managementScopes} />}
      {tab === "users" && <section className="panel settings-panel" aria-labelledby="user-management-heading">
        <div className="panel-title"><div><h2 id="user-management-heading">User management</h2><p>Authenticated account and access context</p></div></div>
        {auth.state.status === "authenticated" ? <div className="profile-grid role-user-profile"><div><small>Name</small><strong>{auth.state.workspace.user.displayName || "Name not provided"}</strong></div><div><small>Email</small><strong>{auth.state.workspace.user.email || "Email not provided"}</strong></div><div><small>Account status</small><strong>{auth.state.workspace.user.status}</strong></div><div><small>Active company memberships</small><strong>{auth.state.workspace.tenants.length}</strong></div><div><small>Active project memberships</small><strong>{auth.state.workspace.projects.length}</strong></div></div> : <EmptyState title="User profile unavailable" detail="The authenticated profile could not be loaded." />}
        <p className="role-access-footnote">Listing or managing other users and changing memberships require approved administrator permissions. No users or access grants are created by this screen.</p>
        <MemberDirectory title="Company users" description="Read-only membership directory for a company scope you can access." options={memberCompanyOptions} />
      </section>}
      {tab === "roles" && <section className="panel" aria-labelledby="role-catalogue-heading">
        <div className="panel-title"><div><h2 id="role-catalogue-heading">Role catalogue</h2><p>Roles currently defined in the platform database</p></div><span className="badge badge-blue">{data.roles.length} roles</span></div>
        <div className="table-toolbar"><label className="input-icon role-search"><Search size={16} aria-hidden="true"/><span className="sr-only">Search roles</span><input aria-label="Search roles" placeholder="Search roles or scope" value={search} onChange={event => setSearch(event.target.value)} /></label><label>Scope <select aria-label="Filter roles by scope" value={roleScopeFilter} onChange={event => setRoleScopeFilter(event.target.value)}><option value="all">All scopes</option><option value="platform">Platform</option><option value="tenant">Company</option><option value="project">Project</option></select></label><label>Type <select aria-label="Filter roles by type" value={roleTypeFilter} onChange={event => setRoleTypeFilter(event.target.value)}><option value="all">All types</option><option value="system">System-defined</option><option value="custom">Custom</option></select></label></div>
        {filteredRoles.length ? <div className="table-scroll"><table><thead><tr><th>Role</th><th>Scope</th><th>Definition</th><th>Type</th><th>Details</th></tr></thead><tbody>{filteredRoles.map(role => <tr key={role.id}><td><strong>{role.name}</strong></td><td>{scopeLabels[role.scope]}</td><td>{role.description || "No description recorded"}</td><td><span className={role.systemDefined ? "badge badge-blue" : "badge badge-gray"}>{role.systemDefined ? "System-defined" : "Custom"}</span></td><td><button type="button" className="plain-control" onClick={() => setSelectedRoleId(role.id)}>View details</button></td></tr>)}</tbody></table></div> : <EmptyState title="No matching roles" detail="Try another role name, scope or type." />}
        {selectedRole && <RoleDetails key={selectedRole.id} role={selectedRole} scopes={managementScopes} onClose={() => setSelectedRoleId(null)} />}
        <div className="role-access-footnote">System-defined roles are read-only. Custom role creation and editing are unavailable pending approved permission-management rules.</div>
      </section>}

      {tab === "permissions" && <section className="panel settings-panel" aria-labelledby="permission-matrix-heading">
        <div className="panel-title"><div><h2 id="permission-matrix-heading">Permission matrix</h2><p>Versioned action definitions and current effective access</p></div><span className="badge badge-blue">{data.permissionDefinitions.length} definitions</span></div>
        <label className="input-icon role-search"><Search size={16} aria-hidden="true"/><input type="search" aria-label="Search permissions" placeholder="Search permission, action or module" value={permissionSearch} onChange={event => setPermissionSearch(event.target.value)} /></label>
        <div className="role-access-boundary notice" role="note"><ShieldCheck size={18} aria-hidden="true"/><span>Effective access is evaluated from current scoped assignments and grants on each request. No grant rows are created by this screen; disabled and protected actions remain unavailable.</span></div>
        <div className="profile-grid role-user-profile"><div><small>Permission evaluation</small><strong>{data.access.permissionEvaluationAvailable ? "Active · default deny" : "Unavailable"}</strong></div><div><small>Effective permissions for this account</small><strong>{data.access.permissionEvaluationAvailable ? data.access.effectivePermissions.length : "Unavailable"}</strong></div><div><small>Role grants</small><strong>{!data.access.permissionEvaluationAvailable ? "Unavailable" : data.access.effectivePermissions.length ? "Scoped grants evaluated" : "No effective grants"}</strong></div></div>
        <div className="table-scroll"><table><thead><tr><th>Permission</th><th>Resource · action</th><th>Compatible scope</th><th>Status</th></tr></thead><tbody>{Object.entries(Object.groupBy(data.permissionDefinitions.filter(definition => `${definition.permissionKey} ${definition.resourceType} ${definition.action} ${definition.description}`.toLowerCase().includes(permissionSearch.trim().toLowerCase())), definition => definition.permissionKey.split(".")[0])).map(([module, definitions]) => <Fragment key={module}><tr><th colSpan={4} scope="rowgroup">{module.toUpperCase()}</th></tr>{definitions?.map(definition => <tr key={`${definition.permissionKey}:${definition.version}`}><td><strong>{definition.permissionKey}</strong><small className="table-secondary">{definition.description}</small><small className="table-secondary">Version {definition.version}</small></td><td>{definition.resourceType} · {definition.action}</td><td>{definition.compatibleScopes.join(", ")}</td><td><span className={definition.enabled ? "badge badge-green" : "badge badge-amber"}>{definition.enabled ? "Defined" : definition.requiresHumanApproval ? "Blocked · approval required" : "Disabled"}</span></td></tr>)}</Fragment>)}</tbody></table></div>
        <div className="role-access-footnote">System roles remain unchanged and grants are not seeded. Select a scope to review current grants.</div>
        {data.access.permissionEvaluationAvailable && <RoleChangePanel data={data} scopes={managementScopes} onChanged={() => setRefresh(value => value + 1)} />}
        <ApprovalInbox readOnly={!data.access.permissionEvaluationAvailable} key={refresh} changed={() => setRefresh(value => value + 1)} />
      </section>}

      {tab === "effective" && <section className="panel" aria-labelledby="effective-permissions-heading">
        <div className="panel-title"><div><h2 id="effective-permissions-heading">Your effective permissions</h2><p>Current backend authorization results for your signed-in account</p></div></div>
        {!data.access.permissionEvaluationAvailable ? <ErrorState message="Permission evaluation is unavailable. No access is assumed." /> : data.access.effectivePermissions.length ? <div className="table-scroll"><table><thead><tr><th>Permission</th><th>Scope</th><th>Company ID</th><th>Project ID</th></tr></thead><tbody>{data.access.effectivePermissions.map((permission, index) => <tr key={`${permission.permissionKey}:${permission.scope}:${index}`}><td>{permission.permissionKey}</td><td>{permission.scope}</td><td>{permission.tenantId ?? "—"}</td><td>{permission.projectId ?? "—"}</td></tr>)}</tbody></table></div> : <EmptyState title="No effective permissions" detail="Your account has no active scoped permissions. Membership and role grants require authorized administration." />}
        <p className="role-access-footnote">This view reflects the server response for your account. It does not grant access or calculate permissions in the browser.</p>
      </section>}
      {tab === "company" && <section className="panel" aria-labelledby="company-access-heading">
        <div className="panel-title"><div><h2 id="company-access-heading">Your company access</h2><p>Active company memberships and any recorded company-scoped role assignments</p></div></div>
        {auth.state.status === "authenticated" && auth.state.workspace.tenants.length ? <div className="table-scroll"><table><thead><tr><th>Company</th><th>Membership</th><th>Your roles</th></tr></thead><tbody>{auth.state.workspace.tenants.map(tenant => <tr key={tenant.id}><td><strong>{tenant.name}</strong></td><td><span className="badge badge-green">{tenant.membershipStatus}</span></td><td>{data.access.permissionEvaluationAvailable ? assignmentNames(assignmentsForCompany(tenant.id)) : "Unavailable"}</td></tr>)}</tbody></table></div> : <EmptyState title="No active company access" detail="No company membership is currently available for this account. Registration and sign-in do not grant membership." />}
        <MemberDirectory title="Company members" description="Current members in an exact company scope you are authorized to read." options={memberCompanyOptions} />
        <CompanyOnboarding companies={auth.state.status === "authenticated" ? auth.state.workspace.tenants : []} />
      </section>}

      {tab === "project" && <section className="panel" aria-labelledby="project-access-heading">
        <div className="panel-title"><div><h2 id="project-access-heading">Your project access</h2><p>Active project memberships and any recorded project-scoped role assignments</p></div></div>
        {auth.state.status === "authenticated" && auth.state.workspace.projects.length ? <div className="table-scroll"><table><thead><tr><th>Project</th><th>Company</th><th>Membership</th><th>Your roles</th></tr></thead><tbody>{auth.state.workspace.projects.map(project => <tr key={`${project.tenantId}:${project.id}`}><td><strong>{project.name}</strong></td><td>{auth.state.status === "authenticated" ? auth.state.workspace.tenants.find(tenant => tenant.id === project.tenantId)?.name ?? "Authorized company" : ""}</td><td><span className="badge badge-green">{project.membershipStatus}</span></td><td>{data.access.permissionEvaluationAvailable ? assignmentNames(assignmentsForProject(project.id, project.tenantId)) : "Unavailable"}</td></tr>)}</tbody></table></div> : <EmptyState title="No active project access" detail="Project access requires an active project membership within an active company membership." />}
        <MemberDirectory title="Project users" description="Read-only membership directory for a project scope you can access." options={memberProjectOptions} />
      </section>}

      {data.access.platformAssignments.length > 0 && tab === "roles" && <section className="panel role-platform-panel"><div className="panel-title"><div><h2>Your platform-scoped assignments</h2><p>Platform assignments do not grant automatic access to customer project data.</p></div></div><div className="role-platform-list">{data.access.platformAssignments.map(item => <span className="badge badge-blue" key={item.roleId}>{item.roleName}</span>)}</div></section>}
    </>}
  </>;
}
