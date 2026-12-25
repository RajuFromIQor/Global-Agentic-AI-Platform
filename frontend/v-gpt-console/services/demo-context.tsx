"use client";
import { createContext, useContext, useEffect, useState, useCallback, useRef, type ReactNode } from "react";
import { createSeed } from "../mock/seed";
import { readDemo, saveDemo, shouldPersistDemoSnapshot } from "./demo-service";
import type { DemoState, Company, Project } from "../types/domain";
import { useAuth } from "./auth-context";
import { companySelectionStorageKey, resolveCompanySelection } from "./company-selection";
interface DemoContextValue {
  data: DemoState; ready: boolean; companyId: string; company: Company; setCompanyId: (id: string) => void;
  update: (fn: (data: DemoState) => DemoState) => void; reset: () => void;
  notice: string; notify: (message: string) => void;
  projectFor: (id: string) => Project | undefined;
}
const DemoContext = createContext<DemoContextValue | null>(null);
const COMPANY_KEY = "vgpt-demo-company-v1";
export function DemoProvider({ children }: { children: ReactNode }) {
  const auth = useAuth();
  const [data, setData] = useState<DemoState>(createSeed);
  const [companyId, setCompany] = useState("acme");
  const [hydratedState, setHydratedState] = useState<typeof auth.state>();
  const ready = hydratedState === auth.state;
  const [notice, setNotice] = useState("");
  const pendingAnonymousData = useRef<DemoState | null>(null);
  useEffect(() => {
    if (auth.state.status === "authenticated") {
      pendingAnonymousData.current = null;
      const workspace = auth.state.workspace;
      const companies: Company[] = workspace.tenants.map(tenant => ({ id: tenant.id, name: tenant.name, initials: tenant.name.slice(0, 2).toUpperCase(), defaultFrontend: "Not configured", defaultBackend: "Not configured" }));
      const projects: Project[] = workspace.projects.map(project => ({ id: project.id, companyId: project.tenantId, name: project.name, description: project.description ?? "", type: "Not configured", frontend: "Not configured", backend: "Not configured", database: "Not configured", cloud: "Not configured", runtime: "Not configured", status: project.status === "active" ? "Active" : "Disabled" }));
      const next: DemoState = { version: 1, companies, projects, users: [], resources: [], messages: [] };
      setData(next);
      let preferredCompany: string | null = null;
      try { preferredCompany = window.sessionStorage.getItem(companySelectionStorageKey(workspace.user.id)); } catch { /* Storage may be unavailable. */ }
      setCompany(resolveCompanySelection(companies.map(company => company.id), preferredCompany));
      setHydratedState(auth.state);
      return;
    }
    if (auth.state.status === "anonymous") {
      const anonymousData = readDemo();
      pendingAnonymousData.current = anonymousData;
      setData(anonymousData);
      setCompany("acme");
      setHydratedState(auth.state);
    }
  }, [auth.state]);
  useEffect(() => {
    const pending = pendingAnonymousData.current;
    const snapshotHydrated = pending === null || pending === data;
    if (!shouldPersistDemoSnapshot(auth.state.status, ready, snapshotHydrated)) return;
    if (pending === data) pendingAnonymousData.current = null;
    saveDemo(data);
  }, [data, ready, auth.state.status]);
  useEffect(() => { if (!notice) return; const timer = window.setTimeout(() => setNotice(""), 3500); return () => window.clearTimeout(timer); }, [notice]);
  const setCompanyId = useCallback((id: string) => {
    if (!data.companies.some(c => c.id === id)) return;
    setCompany(id);
    if (auth.state.status === "authenticated") {
      try { window.sessionStorage.setItem(companySelectionStorageKey(auth.state.workspace.user.id), id); } catch { /* Selection remains in memory. */ }
    } else {
      try { localStorage.setItem(COMPANY_KEY, id); } catch { /* Company selection remains in memory. */ }
    }
  }, [data.companies, auth.state]);
  const update = useCallback((fn: (data: DemoState) => DemoState) => setData(fn), []);
  const company = data.companies.find(c => c.id === companyId) ?? data.companies[0] ?? { id: "", name: "No company access", initials: "—", defaultFrontend: "Not configured", defaultBackend: "Not configured" };
  return <DemoContext.Provider value={{ data, ready, companyId, company, setCompanyId, update, reset: () => { setData(createSeed()); setCompany("acme"); try { localStorage.removeItem(COMPANY_KEY); } catch { /* Reset in memory when storage is unavailable. */ } setNotice("Demo data reset"); }, notice, notify: setNotice, projectFor: id => data.projects.find(p => p.id === id && p.companyId === companyId) }}>{children}</DemoContext.Provider>;
}
export function useDemo() { const context = useContext(DemoContext); if (!context) throw new Error("DemoProvider required"); return context; }
