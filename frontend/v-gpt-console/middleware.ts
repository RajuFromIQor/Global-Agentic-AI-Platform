import { NextResponse } from "next/server";

// Backend session and authorization checks are authoritative; this middleware does not grant access.
export function middleware() {
  return NextResponse.next();
}

export const config = {
  matcher: ["/((?!_next/static|_next/image|favicon.ico).*)"],
};
