export interface SessionUser { id: string; displayName: string | null; email: string | null; status: string; }
export interface TenantMembership { id: string; name: string; status: string; membershipStatus: string; }
export interface ProjectMembership { id: string; tenantId: string; name: string; description: string | null; status: string; membershipStatus: string; }
export interface AuthenticatedWorkspace { user: SessionUser; tenants: TenantMembership[]; projects: ProjectMembership[]; }

async function jsonRequest<T>(url: string, init?: RequestInit): Promise<T> {
  const response = await fetch(url, { ...init, credentials: "same-origin", cache: "no-store", headers: { "Content-Type": "application/json", ...init?.headers } });
  if (!response.ok) {
    const body = await response.json().catch(() => ({})) as { error?: string };
    const message = response.status === 401 ? "Your session has expired or the credentials are invalid." : response.status === 409 && body.error ? body.error : response.status === 400 && body.error ? body.error : body.error === "Local development authentication is not configured." ? body.error : "The authentication service is unavailable.";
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
