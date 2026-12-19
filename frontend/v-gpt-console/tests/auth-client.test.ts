import { afterEach, describe, expect, it, vi } from "vitest";
import { AuthRequestError, externalAuthPath, loginLocal, registerLocal } from "../services/auth-client";

afterEach(() => vi.unstubAllGlobals());

describe("local authentication client", () => {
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
