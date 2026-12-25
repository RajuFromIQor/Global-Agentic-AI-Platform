export interface SessionUser { id: string; displayName: string | null; email: string | null; status: string; }
export interface TenantMembership { id: string; name: string; status: string; membershipStatus: string; }
export interface ProjectMembership { id: string; tenantId: string; name: string; description: string | null; status: string; membershipStatus: string; }
export interface AuthenticatedWorkspace { user: SessionUser; tenants: TenantMembership[]; projects: ProjectMembership[]; }
export interface RoleDefinition { id: string; name: string; scope: "platform" | "tenant" | "project"; description: string | null; systemDefined: boolean; }
export interface PermissionDefinition { permissionKey: string; version: number; resourceType: string; action: string; compatibleScopes: Array<"platform" | "tenant" | "project" | "resource">; enabled: boolean; requiresHumanApproval: boolean; description: string; }
export interface ScopedRoleAssignment { scope: "platform" | "tenant" | "project"; roleId: string; roleName: string; roleDescription: string | null; tenantId: string | null; tenantName: string | null; projectId: string | null; projectName: string | null; assignedAt: string; }
export interface EffectivePermission { permissionKey: string; scope: "platform" | "tenant" | "project"; tenantId: string | null; projectId: string | null; }
export interface CurrentRoleAccess { platformAssignments: ScopedRoleAssignment[]; companyAssignments: ScopedRoleAssignment[]; projectAssignments: ScopedRoleAssignment[]; permissionEvaluationAvailable: boolean; permissionEvaluationReason: string; effectivePermissions: EffectivePermission[]; }
export interface ScopedMember { userId: string; displayName: string | null; email: string | null; userStatus: string; membershipStatus: string; memberSince: string; roles: string[]; }
export interface ScopedMemberPage { members: ScopedMember[]; page: number; pageSize: number; hasMore: boolean; }
export interface ScopedPermissionGrant { id: string; roleId: string; roleName: string; permissionKey: string; definitionVersion: number; effect: "allow" | "deny"; grantedAt: string; grantedByUserId: string | null; }
export interface PermissionScopeInput { type: "platform" | "tenant" | "project"; tenantId?: string | null; projectId?: string | null; }
export interface RolePermissionGrantInput { roleId: string; permissionKey: string; definitionVersion: number; effect: "allow" | "deny"; scope: PermissionScopeInput; }
export interface RoleAssignmentInput { roleId: string; targetUserId: string; scope: PermissionScopeInput; }
export interface RoleManagementData { roles: RoleDefinition[]; access: CurrentRoleAccess; permissionDefinitions: PermissionDefinition[]; }
export interface ApprovalRequestView { executedAt?: string; id: string; requesterUserId: string; targetUserId: string | null; actionKey: string; scopeType: "platform" | "tenant" | "project"; tenantId: string | null; projectId: string | null; roleId: string | null; permissionKey: string | null; status: "pending" | "approved" | "rejected" | "expired" | "cancelled"; requestReason: string; requestedAt: string; expiresAt: string; correlationId: string; }
export interface AccessAuditEvent { id: string; actorUserId: string | null; tenantId?: string; projectId?: string | null; action: string; resourceType: string; resourceId: string | null; decision: string | null; outcome: string | null; correlationId: string | null; occurredAt: string; }
export interface AccessAuditPage { items: AccessAuditEvent[]; page: number; hasMore: boolean; }
export function getAccessAudit(scope: PermissionScopeInput, page = 1): Promise<AccessAuditPage> {
  const query = new URLSearchParams({ scopeType: scope.type, page: String(page) });
  if (scope.tenantId) query.set("tenantId", scope.tenantId);
  if (scope.projectId) query.set("projectId", scope.projectId);
  return jsonRequest<AccessAuditPage>(`/bff/api/rbac/audit?${query}`);
}

async function jsonRequest<T>(url: string, init?: RequestInit): Promise<T> {
  const response = await fetch(url, { ...init, credentials: "same-origin", cache: "no-store", headers: { "Content-Type": "application/json", ...init?.headers } });
  if (!response.ok) {
    const body = await response.json().catch(() => ({})) as { error?: string };
    const message = response.status === 401 ? "Your session has expired or the credentials are invalid." : response.status === 403 ? "You do not have permission to view this access scope." : response.status === 409 && body.error ? body.error : response.status === 400 && body.error ? body.error : body.error === "Local development authentication is not configured." ? body.error : "The authentication service is unavailable.";
    throw new AuthRequestError(response.status, message);
  }
  return response.status === 204 ? undefined as T : response.json() as Promise<T>;
}

export class AuthRequestError extends Error {
  constructor(public readonly status: number, message: string) { super(message); this.name = "AuthRequestError"; }
}

async function csrfToken(): Promise<string> {
  const result = await jsonRequest<{ requestToken: string }>("/bff/auth/csrf");
  return result.requestToken;
}

export type ExternalAuthIntent = "login" | "register" | "forgot-password";

export function externalAuthPath(intent: ExternalAuthIntent): string {
  switch (intent) {
    case "register": return "/bff/auth/register";
    case "forgot-password": return "/bff/auth/forgot-password";
    default: return "/bff/auth/login";
  }
}

export function startExternalIdFlow(intent: ExternalAuthIntent, returnUrl = "/"): void {
  const path = externalAuthPath(intent);
  const query = new URLSearchParams({ returnUrl });
  window.location.assign(`${path}?${query.toString()}`);
}

export async function getWorkspace(): Promise<AuthenticatedWorkspace> {
  const user = await jsonRequest<SessionUser>("/bff/auth/me");
  const [tenants, projects] = await Promise.all([
    jsonRequest<TenantMembership[]>("/bff/api/tenants"),
    jsonRequest<ProjectMembership[]>("/bff/api/projects"),
  ]);
  return { user, tenants, projects };
}

export async function getRoleManagementData(): Promise<RoleManagementData> {
  const [roles, access, permissionDefinitions] = await Promise.all([
    jsonRequest<RoleDefinition[]>("/bff/api/roles"),
    jsonRequest<CurrentRoleAccess>("/bff/api/access/me").catch((error): CurrentRoleAccess => {
      // Retain independent catalogue reads, but never infer access from a failed request.
      if (!(error instanceof AuthRequestError) || error.status < 500) throw error;
      return {
        permissionEvaluationAvailable: false, permissionEvaluationReason: "access_lookup_failed",
        platformAssignments: [], companyAssignments: [], projectAssignments: [], effectivePermissions: [],
      };
    }),
    jsonRequest<PermissionDefinition[]>("/bff/api/permission-definitions"),
  ]);
  return { roles, access, permissionDefinitions };
}

export async function getCompanyMembers(tenantId: string, page = 1, pageSize = 50): Promise<ScopedMemberPage> {
  const query = new URLSearchParams({ page: String(page), pageSize: String(pageSize) });
  return jsonRequest<ScopedMemberPage>(`/bff/api/tenants/${encodeURIComponent(tenantId)}/members?${query}`);
}

export async function getProjectMembers(tenantId: string, projectId: string, page = 1, pageSize = 50): Promise<ScopedMemberPage> {
  const query = new URLSearchParams({ page: String(page), pageSize: String(pageSize) });
  return jsonRequest<ScopedMemberPage>(`/bff/api/tenants/${encodeURIComponent(tenantId)}/projects/${encodeURIComponent(projectId)}/members?${query}`);
}

export async function getScopedPermissionGrants(scope: PermissionScopeInput): Promise<ScopedPermissionGrant[]> {
  const query = new URLSearchParams({ scopeType: scope.type });
  if (scope.tenantId) query.set("tenantId", scope.tenantId);
  if (scope.projectId) query.set("projectId", scope.projectId);
  return jsonRequest<ScopedPermissionGrant[]>(`/bff/api/rbac/grants?${query}`);
}

async function csrfPost<T>(url: string, input: unknown): Promise<T> {
  const token = await csrfToken();
  return jsonRequest<T>(url, { method: "POST", headers: { "X-VGPT-CSRF": token }, body: JSON.stringify(input) });
}

export function assignScopedRole(input: RoleAssignmentInput): Promise<{ id?: string; code: string }> {
  return csrfPost("/bff/api/rbac/role-assignments", input);
}

export function revokeScopedRole(input: RoleAssignmentInput): Promise<void> {
  return csrfPost("/bff/api/rbac/role-assignments/revoke", input);
}

export function grantScopedPermission(input: RolePermissionGrantInput): Promise<{ id?: string; code: string }> {
  return csrfPost("/bff/api/rbac/permission-grants", input);
}

export function revokeScopedPermission(input: RolePermissionGrantInput): Promise<void> {
  return csrfPost("/bff/api/rbac/permission-grants/revoke-at-scope", input);
}

export function createApprovalRequest(input: { actionKey: string; scope: PermissionScopeInput; reason: string; targetUserId?: string; roleId?: string; permissionKey?: string; definitionVersion?: number; effect?: "allow" | "deny"; grantId?: string }): Promise<{ id: string; code: string }> {
  return csrfPost("/bff/api/approvals", input);
}

export function approvalDetails(id: string) {
  return jsonRequest<{
    request: ApprovalRequestView & { executedAt?: string; decisionReason?: string; effect?: string; definitionVersion?: number; grantId?: string };
    reviews: Array<{ reviewerUserId: string; decision: string; reason?: string; decidedAt: string }>;
    canReview: boolean; canCancel: boolean; canExecute: boolean;
  }>("/bff/api/approvals/" + encodeURIComponent(id));
}

export function listApprovalRequests(): Promise<ApprovalRequestView[]> {
  return jsonRequest<ApprovalRequestView[]>("/bff/api/approvals");
}

export function decideApprovalRequest(id: string, decision: "approved" | "rejected", reason?: string): Promise<{ id?: string; code: string }> {
  return csrfPost(`/bff/api/approvals/${encodeURIComponent(id)}/decision`, { decision, reason });
}

export function cancelApprovalRequest(id: string, reason: string): Promise<{ id?: string; code: string }> {
  return csrfPost(`/bff/api/approvals/${encodeURIComponent(id)}/cancel`, { reason });
}

export function executeApprovedRequest(id: string): Promise<{ id?: string; code: string }> {
  return csrfPost(`/bff/api/approvals/${encodeURIComponent(id)}/execute`, {});
}

export async function loginLocal(username: string, password: string): Promise<AuthenticatedWorkspace> {
  const token = await csrfToken();
  await jsonRequest<{ authenticated: boolean }>("/bff/auth/local-login", {
    method: "POST",
    headers: { "X-VGPT-CSRF": token },
    body: JSON.stringify({ username, password }),
  });
  return getWorkspace();
}

export async function registerLocal(input: { fullName: string; email: string; username: string; password: string; confirmPassword: string }): Promise<void> {
  const token = await csrfToken();
  await jsonRequest<{ registered: boolean }>("/bff/auth/local-register", { method: "POST", headers: { "X-VGPT-CSRF": token }, body: JSON.stringify(input) });
}

export async function logoutLocal(): Promise<void> {
  const token = await csrfToken();
  await jsonRequest<void>("/bff/auth/logout", { method: "POST", headers: { "X-VGPT-CSRF": token } });
}

export async function logoutExternalId(): Promise<void> {
  const token = await csrfToken();
  const form = document.createElement("form");
  form.method = "post";
  form.action = "/bff/auth/logout";
  const requestToken = document.createElement("input");
  requestToken.type = "hidden";
  requestToken.name = "__RequestVerificationToken";
  requestToken.value = token;
  form.append(requestToken);
  document.body.append(form);
  form.submit();
}
