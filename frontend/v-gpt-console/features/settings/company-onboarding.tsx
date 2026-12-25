"use client";

import { useEffect, useState, type FormEvent } from "react";
import { EmptyState, ErrorState, LoadingState } from "../../components/ui/primitives";
import { useAuth } from "../../services/auth-context";
import { useDemo } from "../../services/demo-context";
import { WorkspaceDirectory } from "../projects/workspace-directory";
import { approvalDetails, getCompanyMembers, listApprovalRequests, type ApprovalRequestView, type ScopedMemberPage, type TenantMembership } from "../../services/auth-client";

const referenceCompanies = ["Acme Technologies", "Contoso Engineering", "Fabrikam Digital"];
const designatedAccounts = [
  { id: "92433328-78c6-4f94-b805-474cb6f6b401", name: "asmit raj" },
  { id: "28d1c901-6d17-4fb1-8e4d-4b214ce88f43", name: "newuser" },
];

type DirectoryState =
  | { kind: "blocked" | "loading" }
  | { kind: "error"; message: string }
  | { kind: "ready"; page: ScopedMemberPage; companyId: string };

export function OnboardingDirectory({ state }: { state: DirectoryState }) {
  if (state.kind === "blocked") return <EmptyState title="Company directory unavailable" detail="No company directory is available in this session. Existing membership and account status cannot be determined here." />;
  if (state.kind === "loading") return <LoadingState />;
  if (state.kind === "error") return <ErrorState message={state.message} />;
  if (state.kind !== "ready") return null;
  return <>
    <div className="table-scroll"><table><thead><tr><th>User</th><th>Account status</th><th>Membership status</th></tr></thead>
      <tbody>{state.page.members.length ? state.page.members.map(member => <tr key={member.userId}><td>{member.displayName || member.userId}</td><td>{member.userStatus}</td><td>{member.membershipStatus}</td></tr>) : <tr><td colSpan={3}>No members on this page.</td></tr>}</tbody>
    </table></div>
    <div className="profile-grid role-user-profile">{designatedAccounts.map(account => {
      const member = state.page.members.find(item => item.userId === account.id);
      return <div key={account.id}><small>Designated account</small><strong>{account.name}</strong><small>{member ? `Membership: ${member.membershipStatus}` : "Membership not established on this page"}</small></div>;
    })}</div>
  </>;
}

export function CompanyOnboarding({ companies }: { companies: TenantMembership[] }) {
  const auth = useAuth();
  const demo = useDemo();
  const [companyId, setCompanyId] = useState("");
  const [page, setPage] = useState(1);
  const [directory, setDirectory] = useState<DirectoryState>({ kind: "blocked" });
  const [requests, setRequests] = useState<ApprovalRequestView[] | null>(null);
  const [requestError, setRequestError] = useState("");
  const [selectedRequest, setSelectedRequest] = useState("");
  const [history, setHistory] = useState<Awaited<ReturnType<typeof approvalDetails>> | null>(null);
  const [historyError, setHistoryError] = useState("");
  const [draftCompany, setDraftCompany] = useState("");
  const [draftAccount, setDraftAccount] = useState("");
  const [reason, setReason] = useState("");
  const [preview, setPreview] = useState<{ company: string; account: string; reason: string } | null>(null);
  const selected = companies.find(company => company.id === companyId) ?? companies[0];
  const selectedId = selected?.id;
  const visibleDirectory: DirectoryState = directory.kind === "ready" && (directory.companyId !== selectedId || directory.page.page !== page) ? { kind: "loading" } : directory;
  const companyNames = [...new Set([...companies.map(company => company.name), ...referenceCompanies])];

  useEffect(() => {
    if (!selectedId) { setDirectory({ kind: "blocked" }); return; }
    let active = true;
    setDirectory({ kind: "loading" });
    getCompanyMembers(selectedId, page).then(result => { if (active) setDirectory({ kind: "ready", page: result, companyId: selectedId }); })
      .catch(() => { if (active) setDirectory({ kind: "error", message: "The company directory could not be loaded for this session." }); });
    return () => { active = false; };
  }, [selectedId, page]);

  useEffect(() => {
    let active = true;
    listApprovalRequests().then(rows => { if (active) setRequests(rows.filter(row => row.actionKey === "access.bootstrap.company_admin")); })
      .catch(() => { if (active) setRequestError("Onboarding approval history could not be loaded for this session."); });
    return () => { active = false; };
  }, []);

  useEffect(() => {
    if (!selectedRequest) return;
    let active = true;
    setHistory(null); setHistoryError("");
    approvalDetails(selectedRequest).then(result => { if (active) setHistory(result); })
      .catch(() => { if (active) setHistoryError("Approval history details could not be loaded."); });
    return () => { active = false; };
  }, [selectedRequest]);

  function previewDraft(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (!draftCompany || !draftAccount || reason.trim().length < 3) return;
    setPreview({ company: draftCompany, account: draftAccount, reason: reason.trim() });
  }

  return <section className="panel settings-panel" aria-labelledby="company-onboarding-heading">
    <div className="panel-title"><div><h2 id="company-onboarding-heading">Company onboarding</h2><p>Review company context and prepare a local onboarding draft.</p></div><span className="badge badge-blue">Draft only</span></div>
    <div className="role-access-boundary notice" role="note">Onboarding submission is unavailable here. Drafts are local previews and do not create memberships, approvals or administrator access.</div>
    <WorkspaceDirectory companies={companies} projects={auth.state.status === "authenticated" ? auth.state.workspace.projects : []} selectedCompanyId={demo.companyId} onSelectCompany={demo.setCompanyId} />
    <p className="role-access-footnote">Demonstration references, not a live company directory: {referenceCompanies.join(" · ")}.</p>
    <h3>Company member directory</h3>
    {companies.length > 0 && <label className="field"><span>Company</span><select value={selected?.id ?? ""} onChange={event => { setCompanyId(event.target.value); setPage(1); }}>{companies.map(company => <option key={company.id} value={company.id}>{company.name}</option>)}</select></label>}
    <OnboardingDirectory state={visibleDirectory} />
    {visibleDirectory.kind === "ready" && <div className="table-toolbar"><button type="button" className="plain-control" disabled={page <= 1} onClick={() => setPage(value => value - 1)}>Previous</button><span>Page {page}</span><button type="button" className="plain-control" disabled={!visibleDirectory.page.hasMore} onClick={() => setPage(value => value + 1)}>Next</button></div>}
    <p className="role-access-footnote">Designated demonstration accounts: {designatedAccounts.map(account => account.name).join(" · ")}. Their membership is unknown unless returned by the directory.</p>
    <h3>Prepare onboarding request</h3>
    <form onSubmit={previewDraft}>
      <div className="form-grid">
        <label className="field"><span>Company reference</span><select required value={draftCompany} onChange={event => { setDraftCompany(event.target.value); setPreview(null); }}><option value="">Select a company reference</option>{companyNames.map(name => <option key={name} value={name}>{name}{companies.some(company => company.name === name) ? "" : " · reference only"}</option>)}</select></label>
        <label className="field"><span>Designated account reference</span><select required value={draftAccount} onChange={event => { setDraftAccount(event.target.value); setPreview(null); }}><option value="">Select an account reference</option>{designatedAccounts.map(account => <option key={account.id} value={account.name}>{account.name}</option>)}</select></label>
      </div>
      <label className="field"><span>Reason</span><textarea required minLength={3} maxLength={512} value={reason} onChange={event => { setReason(event.target.value); setPreview(null); }} /></label>
      <button type="submit" className="btn btn-secondary" disabled={!draftCompany || !draftAccount || reason.trim().length < 3}>Preview draft</button>
    </form>
    {preview && <div className="notice" role="status"><strong>Local draft preview</strong><p>{preview.company} · {preview.account}</p><p>{preview.reason}</p><p>This draft has not been submitted or approved.</p></div>}
    <h3>Onboarding approval history</h3>
    {requestError ? <ErrorState message={requestError} /> : requests === null ? <LoadingState /> : requests.length ? <div className="table-scroll"><table><thead><tr><th>Request</th><th>Status</th><th>Requested</th><th>History</th></tr></thead><tbody>{requests.map(request => <tr key={request.id}><td>{request.id}</td><td>{request.status}</td><td>{new Date(request.requestedAt).toLocaleString()}</td><td><button type="button" className="plain-control" onClick={() => setSelectedRequest(request.id)}>View history</button></td></tr>)}</tbody></table></div> : <EmptyState title="No onboarding requests returned" detail="No initial Company Admin requests are available in the current approval history." />}
    {selectedRequest && <div className="panel" aria-live="polite">
      <div className="panel-title"><h4>Request history</h4><button type="button" className="plain-control" onClick={() => setSelectedRequest("")}>Close</button></div>
      {historyError ? <ErrorState message={historyError} /> : !history || history.request.id !== selectedRequest ? <LoadingState /> : history.reviews.length ?
        <div className="table-scroll"><table><thead><tr><th>Decision</th><th>Reason</th><th>Time</th></tr></thead><tbody>{history.reviews.map((review, index) => <tr key={index}><td>{review.decision}</td><td>{review.reason || "—"}</td><td>{new Date(review.decidedAt).toLocaleString()}</td></tr>)}</tbody></table></div> :
        <EmptyState title="No review decisions recorded" detail="This request has no review history in the returned response." />}
    </div>}
  </section>;
}
