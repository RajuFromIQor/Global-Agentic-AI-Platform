const internalHttpsOrigin = "https://localhost:7005";

function copyResponseHeaders(source: Headers): Headers {
  const headers = new Headers();
  const getSetCookie = (source as Headers & { getSetCookie?: () => string[] }).getSetCookie;
  const cookies = getSetCookie?.call(source);

  source.forEach((value, name) => {
    if (name.toLowerCase() !== "set-cookie") headers.append(name, value);
  });
  for (const cookie of cookies ?? (source.get("set-cookie") ? [source.get("set-cookie")!] : [])) {
    headers.append("set-cookie", cookie);
  }
  return headers;
}

export async function proxyDevelopmentBffRequest(
  request: Request,
  backendOrigin = process.env.VGPT_BACKEND_ORIGIN ?? "http://localhost:5119",
  fetcher: typeof fetch = fetch,
): Promise<Response> {
  const incomingUrl = new URL(request.url);
  const backendUrl = new URL(`${incomingUrl.pathname}${incomingUrl.search}`, backendOrigin);
  const requestHeaders = new Headers(request.headers);
  for (const name of ["host", "connection", "content-length", "accept-encoding"]) requestHeaders.delete(name);

  const method = request.method.toUpperCase();
  const body = method === "GET" || method === "HEAD" ? undefined : await request.arrayBuffer();
  const init: RequestInit = { method, headers: requestHeaders, body, redirect: "manual", cache: "no-store" };
  let upstream = await fetcher(backendUrl, init);

  // ASP.NET Core redirects HTTP requests to the trusted local HTTPS API. Complete only
  // that known local redirect here; leave identity-provider redirects for the browser.
  if (upstream.status >= 300 && upstream.status < 400) {
    const location = upstream.headers.get("location");
    if (location) {
      const redirectUrl = new URL(location, backendUrl);
      if (redirectUrl.origin === internalHttpsOrigin) {
        const redirectedHeaders = new Headers(requestHeaders);
        redirectedHeaders.delete("host");
        upstream = await fetcher(redirectUrl, { ...init, headers: redirectedHeaders, redirect: "manual" });
      }
    }
  }

  const bodyless = method === "HEAD" || [204, 205, 304].includes(upstream.status);
  return new Response(bodyless ? null : await upstream.arrayBuffer(), {
    status: upstream.status,
    statusText: upstream.statusText,
    headers: copyResponseHeaders(upstream.headers),
  });
}
