import type { NextConfig } from "next";
const config: NextConfig = {
  reactStrictMode: true,
  async rewrites() {
    const backend = process.env.VGPT_BACKEND_ORIGIN ?? "http://localhost:5119";
    return [
      { source: "/bff/:path*", destination: `${backend}/bff/:path*` },
      { source: "/signin-oidc", destination: `${backend}/signin-oidc` },
      { source: "/signout-callback-oidc", destination: `${backend}/signout-callback-oidc` },
    ];
  },
};
export default config;
