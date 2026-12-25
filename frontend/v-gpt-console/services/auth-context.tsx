"use client";
import { createContext, useCallback, useContext, useEffect, useMemo, useState, type ReactNode } from "react";
import { getWorkspace, loginLocal, logoutLocal, logoutExternalId, type AuthenticatedWorkspace } from "./auth-client";

type AuthState = { status: "loading" } | { status: "anonymous"; error?: string } | { status: "authenticated"; workspace: AuthenticatedWorkspace };
interface AuthContextValue { state: AuthState; login: (username: string, password: string) => Promise<void>; logout: () => Promise<void>; refresh: () => Promise<void>; }
const AuthContext = createContext<AuthContextValue | null>(null);

export async function completeDevelopmentLogout(logoutRequest: () => Promise<void>, markAnonymous: () => void): Promise<void> {
  await logoutRequest();
  markAnonymous();
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [state, setState] = useState<AuthState>({ status: "loading" });
  const refresh = useCallback(async () => {
    try { setState({ status: "authenticated", workspace: await getWorkspace() }); }
    catch { setState({ status: "anonymous" }); }
  }, []);
  useEffect(() => { void refresh(); }, [refresh]);
  useEffect(() => {
    const revalidate = () => { if (document.visibilityState === "visible") void refresh(); };
    const timer = window.setInterval(revalidate, 5 * 60 * 1000);
    window.addEventListener("focus", revalidate);
    document.addEventListener("visibilitychange", revalidate);
    return () => { window.clearInterval(timer); window.removeEventListener("focus", revalidate); document.removeEventListener("visibilitychange", revalidate); };
  }, [refresh]);
  const login = useCallback(async (username: string, password: string) => {
    try { setState({ status: "authenticated", workspace: await loginLocal(username, password) }); }
    catch (error) { setState({ status: "anonymous", error: error instanceof Error ? error.message : "Sign-in failed." }); throw error; }
  }, []);
  const logout = useCallback(async () => {
    if (process.env.NODE_ENV !== "development") {
      await logoutExternalId();
      return;
    }
    await completeDevelopmentLogout(logoutLocal, () => setState({ status: "anonymous" }));
  }, []);
  const value = useMemo(() => ({ state, login, logout, refresh }), [state, login, logout, refresh]);
  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth() { const value = useContext(AuthContext); if (!value) throw new Error("AuthProvider required"); return value; }
