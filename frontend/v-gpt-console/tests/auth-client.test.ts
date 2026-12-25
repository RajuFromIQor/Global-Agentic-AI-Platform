import { afterEach, describe, expect, it, vi } from "vitest";
import { approvalDetails, decideApprovalRequest, assignScopedRole, AuthRequestError, externalAuthPath, getCompanyMembers, getProjectMembers, getRoleManagementData, getScopedPermissionGrants, grantScopedPermission, loginLocal, registerLocal, revokeScopedPermission, revokeScopedRole } from "../services/auth-client";
import { completeDevelopmentLogout } from "../services/auth-context";

afterEach(() => vi.unstubAllGlobals());

describe("local authentication client", () => {
  it("keeps the client session state when server logout fails", async () => {
    const markAnonymous = vi.fn();
    await expect(completeDevelopmentLogout(async () => { throw new Error("Logout unavailable"); }, markAnonymous)).rejects.toThrow("Logout unavailable");
    expect(markAnonymous).not.toHaveBeenCalled();
  });

  it("clears the client session state only after server logout succeeds", async () => {
    const markAnonymous = vi.fn();
    await completeDevelopmentLogout(async () => undefined, markAnonymous);
    expect(markAnonymous).toHaveBeenCalledOnce();
  });

  it("uses same-origin cookies and returns only user and membership data", async () => {
    const responses = [
      { requestToken: "csrf-test" },
      { authenticated: true },
      { id: "user-id", displayName: "Local User", email: null, status: "active" },
      [{ id: "tenant-id", name: "Company", status: "active", membershipStatus: "active" }],
      [],
    ];
    const calls: Array<{ url: string; init?: RequestInit }> = [];
    vi.stubGlobal("fetch", vi.fn(async (url: string | URL | Request, init?: RequestInit) => {
      calls.push({ url: String(url), init });
      return new Response(JSON.stringify(responses.shift()), { status: 200, headers: { "Content-Type": "application/json" } });
    }));

    const workspace = await loginLocal("local-user", "test-only-password");

    expect(workspace.user.displayName).toBe("Local User");
    expect(workspace.tenants).toHaveLength(1);
    expect(workspace.projects).toHaveLength(0);
    expect(JSON.stringify(workspace)).not.toMatch(/access.?token|refresh.?token|test-only-password/i);
    expect(calls.map(call => call.url)).toEqual([
      "/bff/auth/csrf", "/bff/auth/local-login", "/bff/auth/me", "/bff/api/tenants", "/bff/api/projects",
    ]);
    for (const call of calls) {
      expect(call.init?.credentials).toBe("same-origin");
      expect(call.init?.cache).toBe("no-store");
      expect(new Headers(call.init?.headers).has("Authorization")).toBe(false);
    }
    expect(calls[1].init?.headers).toMatchObject({ "X-VGPT-CSRF": "csrf-test" });
  });

  it("surfaces a generic unauthorized response for invalid credentials", async () => {
    let callCount = 0;
    vi.stubGlobal("fetch", vi.fn(async () => {
      callCount++;
      return callCount === 1
        ? new Response(JSON.stringify({ requestToken: "csrf-test" }), { status: 200 })
        : new Response("", { status: 401 });
    }));
    await expect(loginLocal("user", "wrong")).rejects.toBeInstanceOf(AuthRequestError);
  });
});

describe("External ID account journeys", () => {
  it("routes sign-in, registration, and recovery to the server-side OIDC entry points", () => {
    expect(externalAuthPath("login")).toBe("/bff/auth/login");
    expect(externalAuthPath("register")).toBe("/bff/auth/register");
    expect(externalAuthPath("forgot-password")).toBe("/bff/auth/forgot-password");
  });
});

describe("authenticated role and access read model", () => {
  it("loads role definitions and only the authenticated user's scoped assignments without browser bearer tokens", async () => {
    const calls: Array<{ url: string; init?: RequestInit }> = [];
    vi.stubGlobal("fetch", vi.fn(async (url: string | URL | Request, init?: RequestInit) => {
      calls.push({ url: String(url), init });
      const body = calls.length === 1
        ? [{ id: "role-viewer", name: "Viewer", scope: "project", description: "Read-only project access", systemDefined: true }]
        : calls.length === 2
          ? { platformAssignments: [], companyAssignments: [], projectAssignments: [], permissionEvaluationAvailable: true, permissionEvaluationReason: "evaluated_current_state_default_deny", effectivePermissions: [] }
          : [{ permissionKey: "project.metadata.read", version: 1, resourceType: "project.metadata", action: "read", compatibleScopes: ["project"], enabled: true, requiresHumanApproval: false, description: "Read project metadata." }];
      return new Response(JSON.stringify(body), { status: 200, headers: { "Content-Type": "application/json" } });
    }));

    const result = await getRoleManagementData();

    expect(result.roles[0].name).toBe("Viewer");
    expect(result.access.permissionEvaluationAvailable).toBe(true);
    expect(result.permissionDefinitions[0].permissionKey).toBe("project.metadata.read");
    expect(calls.map(call => call.url)).toEqual(["/bff/api/roles", "/bff/api/access/me", "/bff/api/permission-definitions"]);
    for (const call of calls) {
      expect(call.init?.credentials).toBe("same-origin");
      expect(call.init?.cache).toBe("no-store");
      expect(new Headers(call.init?.headers).has("Authorization")).toBe(false);
    }
  });

  it("loads company and project member directories through same-origin scoped BFF routes", async () => {
    const calls: Array<{ url: string; init?: RequestInit }> = [];
    vi.stubGlobal("fetch", vi.fn(async (url: string | URL | Request, init?: RequestInit) => {
      calls.push({ url: String(url), init });
      return new Response(JSON.stringify({ members: [], page: 2, pageSize: 25, hasMore: false }), { status: 200, headers: { "Content-Type": "application/json" } });
    }));

    await getCompanyMembers("tenant-id", 2, 25);
    await getProjectMembers("tenant-id", "project-id", 2, 25);

    expect(calls.map(call => call.url)).toEqual([
      "/bff/api/tenants/tenant-id/members?page=2&pageSize=25",
      "/bff/api/tenants/tenant-id/projects/project-id/members?page=2&pageSize=25",
    ]);
    for (const call of calls) {
      expect(call.init?.credentials).toBe("same-origin");
      expect(call.init?.cache).toBe("no-store");
      expect(new Headers(call.init?.headers).has("Authorization")).toBe(false);
    }
  });

  it("sends RBAC mutations only through same-origin BFF routes with an antiforgery header", async () => {
    const calls: Array<{ url: string; init?: RequestInit }> = [];
    vi.stubGlobal("fetch", vi.fn(async (url: string | URL | Request, init?: RequestInit) => {
      calls.push({ url: String(url), init });
      const body = calls.at(-1)?.url === "/bff/auth/csrf" ? { requestToken: "csrf-rbac" } : { code: "approval_mechanism_not_available" };
      return new Response(JSON.stringify(body), { status: 200, headers: { "Content-Type": "application/json" } });
    }));
    const scope = { type: "project" as const, tenantId: "tenant-id", projectId: "project-id" };
    await assignScopedRole({ roleId: "role-id", targetUserId: "target-user-id", scope });
    await revokeScopedRole({ roleId: "role-id", targetUserId: "target-user-id", scope });
    await grantScopedPermission({ roleId: "role-id", permissionKey: "project.metadata.read", definitionVersion: 1, effect: "allow", scope });
    await revokeScopedPermission({ roleId: "role-id", permissionKey: "project.metadata.read", definitionVersion: 1, effect: "allow", scope });

    const writes = calls.filter(call => call.url !== "/bff/auth/csrf");
    expect(writes.map(call => call.url)).toEqual([
      "/bff/api/rbac/role-assignments",
      "/bff/api/rbac/role-assignments/revoke",
      "/bff/api/rbac/permission-grants",
      "/bff/api/rbac/permission-grants/revoke-at-scope",
    ]);
    for (const call of writes) {
      expect(call.init?.credentials).toBe("same-origin");
      expect(call.init?.headers).toMatchObject({ "X-VGPT-CSRF": "csrf-rbac" });
      expect(new Headers(call.init?.headers).has("Authorization")).toBe(false);
    }
  });

  it("reads only the requested permission-grant scope through the same-origin BFF", async () => {
    const calls: Array<{ url: string; init?: RequestInit }> = [];
    vi.stubGlobal("fetch", vi.fn(async (url: string | URL | Request, init?: RequestInit) => {
      calls.push({ url: String(url), init });
      return new Response(JSON.stringify([{ id: "grant-id", roleId: "role-id", roleName: "Viewer", permissionKey: "project.metadata.read", definitionVersion: 1, effect: "allow", grantedAt: "2026-12-22T00:00:00Z", grantedByUserId: "actor-id" }]), { status: 200 });
    }));

    const rows = await getScopedPermissionGrants({ type: "project", tenantId: "tenant-id", projectId: "project-id" });

    expect(rows[0].effect).toBe("allow");
    expect(calls[0].url).toBe("/bff/api/rbac/grants?scopeType=project&tenantId=tenant-id&projectId=project-id");
    expect(calls[0].init?.credentials).toBe("same-origin");
    expect(calls[0].init?.cache).toBe("no-store");
    expect(new Headers(calls[0].init?.headers).has("Authorization")).toBe(false);
  });
});

describe("Development registration client", () => {
  it("posts registration to the Development endpoint with CSRF and same-origin credentials", async () => {
    const calls: Array<{ url: string; init?: RequestInit }> = [];
    vi.stubGlobal("fetch", vi.fn(async (url: string | URL | Request, init?: RequestInit) => {
      calls.push({ url: String(url), init });
      return new Response(JSON.stringify(calls.length === 1 ? { requestToken: "csrf" } : { registered: true }), { status: 200 });
    }));
    await registerLocal({ fullName: "Example User", email: "example@test.invalid", username: "example", password: "password-123456", confirmPassword: "password-123456" });
    expect(calls.map(c => c.url)).toEqual(["/bff/auth/csrf", "/bff/auth/local-register"]);
    expect(calls[1].init?.headers).toMatchObject({ "X-VGPT-CSRF": "csrf" });
    expect(calls[1].init?.credentials).toBe("same-origin");
    expect(new Headers(calls[1].init?.headers).has("Authorization")).toBe(false);
  });
});

it("reads approval history and sends the reviewer reason with CSRF protection", async () => {
  const fetcher = vi.fn().mockResolvedValueOnce(Response.json({reviews: []}))
    .mockResolvedValueOnce(Response.json({requestToken:"fixture"}))
    .mockResolvedValueOnce(Response.json({code:"rejected"}));
  vi.stubGlobal("fetch",fetcher);
  expect((await approvalDetails("req")).reviews).toEqual([]);
  await decideApprovalRequest("req","rejected","Scope mismatch");
  expect(fetcher.mock.calls[0][0]).toBe("/bff/api/approvals/req");
  const [path, init] = fetcher.mock.calls[2];
  expect(path).toBe("/bff/api/approvals/req/decision");
  expect(init.headers["X-VGPT-CSRF"]).toBe("fixture");
  expect(JSON.parse(init.body)).toEqual({decision:"rejected",reason:"Scope mismatch"});
});

describe("Administration access failures", () => {
  it("keeps independent read-only catalogues available without inferring permissions", async () => {
    vi.stubGlobal("fetch", vi.fn(async (url: string) => {
      if (url.endsWith("/access/me")) return new Response(null, { status: 500 });
      return Response.json(url.endsWith("/roles") ? [{ name: "Viewer" }] : [{ permissionKey: "project.metadata.read" }]);
    }));
    const data = await getRoleManagementData();
    expect(data.roles[0].name).toBe("Viewer");
    expect(data.permissionDefinitions[0].permissionKey).toBe("project.metadata.read");
    expect(data.access).toMatchObject({ permissionEvaluationAvailable: false,
      effectivePermissions: [], platformAssignments: [], companyAssignments: [], projectAssignments: [] });
  });

  it.each([401,403])("preserves access rejection %i", async status => {
    vi.stubGlobal("fetch", vi.fn(async (url: string) =>
      url.endsWith("/access/me") ? new Response(null, { status }) : Response.json([])));
    await expect(getRoleManagementData()).rejects.toMatchObject({ status });
  });
});
