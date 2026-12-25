import { describe, expect, it, vi } from "vitest";
import { proxyDevelopmentBffRequest } from "../lib/bff-proxy";

describe("Development BFF proxy", () => {
  it("forwards cookies, CSRF header and body to localhost:5119 and relays response cookies after the local HTTPS redirect", async () => {
    const fetcher = vi.fn()
      .mockResolvedValueOnce(new Response(null, { status: 307, headers: { Location: "https://localhost:7005/bff/auth/local-register" } }))
      .mockResolvedValueOnce(new Response(JSON.stringify({ registered: true }), {
        status: 201,
        headers: { "Content-Type": "application/json", "Set-Cookie": "session=opaque; Path=/; HttpOnly; Secure; SameSite=Lax" },
      }));
    const request = new Request("http://localhost:3000/bff/auth/local-register?mode=dev", {
      method: "POST",
      headers: { Cookie: "__Host-vgpt.csrf=cookie-value", "X-VGPT-CSRF": "request-token", "Content-Type": "application/json" },
      body: JSON.stringify({ username: "sample" }),
    });

    const response = await proxyDevelopmentBffRequest(request, "http://localhost:5119", fetcher as typeof fetch);

    expect(fetcher).toHaveBeenCalledTimes(2);
    const firstCall = fetcher.mock.calls[0];
    expect(String(firstCall[0])).toBe("http://localhost:5119/bff/auth/local-register?mode=dev");
    const firstInit = firstCall[1] as RequestInit;
    expect(new Headers(firstInit.headers).get("cookie")).toContain("__Host-vgpt.csrf");
    expect(new Headers(firstInit.headers).get("x-vgpt-csrf")).toBe("request-token");
    expect(firstInit.body).toBeInstanceOf(ArrayBuffer);
    expect(String(fetcher.mock.calls[1][0])).toBe("https://localhost:7005/bff/auth/local-register");
    expect(response.status).toBe(201);
    expect(response.headers.get("set-cookie")).toContain("HttpOnly; Secure");
    await expect(response.json()).resolves.toEqual({ registered: true });
  });

  it("keeps external identity-provider redirects available to the browser", async () => {
    const fetcher = vi.fn().mockResolvedValue(new Response(null, {
      status: 302,
      headers: { Location: "https://identity.example.test/authorize" },
    }));
    const response = await proxyDevelopmentBffRequest(
      new Request("http://localhost:3000/bff/auth/login"), "http://localhost:5119", fetcher as typeof fetch,
    );
    expect(response.status).toBe(302);
    expect(response.headers.get("location")).toBe("https://identity.example.test/authorize");
    expect(fetcher).toHaveBeenCalledTimes(1);
  });
});

it.each([204, 205, 304])("relays bodyless status %i and cookie headers without constructing an invalid response", async status => {
  const cleared = "session=; Max-Age=0; Path=/; Secure; HttpOnly";
  const response = await proxyDevelopmentBffRequest(
    new Request("http://localhost:3000/bff/auth/logout", { method: "POST" }),
    "https://localhost:7005",
    async () => new Response(null, { status, headers: { "Set-Cookie": cleared } }),
  );
  expect(response.status).toBe(status);
  expect(response.body).toBeNull();
  expect(response.headers.get("set-cookie")).toBe(cleared);
});
