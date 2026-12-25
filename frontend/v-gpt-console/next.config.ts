import type { NextConfig } from "next";
const config: NextConfig = {
  reactStrictMode: true,
  async rewrites() {
    const backend = process.env.VGPT_BACKEND_ORIGIN ?? "http://localhost:5119";
    const routes = [
      { source: "/signin-oidc", destination: `${backend}/signin-oidc` },
      { source: "/signout-callback-oidc", destination: `${backend}/signout-callback-oidc` },
    ];
    // Development uses the server-side route handler so the API's local HTTP-to-HTTPS
    // redirect is completed server-side instead of being exposed to browser JavaScript.
    if (process.env.NODE_ENV !== "development") {
      return [{ source: "/bff/:path*", destination: `${backend}/bff/:path*` }, ...routes];
    }
    return routes;
  },
};
export default config;
