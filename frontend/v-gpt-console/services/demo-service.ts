import { createSeed } from "../mock/seed";
import type { DemoState, Project, Resource, ResourceKind, Status } from "../types/domain";
const KEY = "vgpt-demo-v1";
export const makeId = () => globalThis.crypto.randomUUID();
export function shouldPersistDemoSnapshot(authStatus: "loading" | "anonymous" | "authenticated", ready: boolean, snapshotHydrated: boolean): boolean {
  return authStatus === "anonymous" && ready && snapshotHydrated;
}
export function readDemo(): DemoState {
  if (typeof window === "undefined") return createSeed();
  try {
    const raw = localStorage.getItem(KEY);
    if (raw) {
      const data = JSON.parse(raw) as DemoState;
      if (data.version === 1 && Array.isArray(data.companies) && Array.isArray(data.projects) && Array.isArray(data.resources) && Array.isArray(data.messages) && Array.isArray(data.users)) return data;
    }
  } catch { /* Start with the demo seed if storage is unavailable or invalid. */ }
  return createSeed();
}
export function saveDemo(data: DemoState): void {
  try { localStorage.setItem(KEY, JSON.stringify(data)); } catch { /* Demo remains usable in memory. */ }
}
export function scopedResources(data: DemoState, companyId: string, projectId: string | undefined, kind: ResourceKind): Resource[] {
  return data.resources.filter(r => r.companyId === companyId && (!projectId || r.projectId === projectId) && r.kind === kind);
}
export function addAudit(data: DemoState, project: Project, action: string): DemoState {
  const event: Resource = { id: makeId(), companyId: project.companyId, projectId: project.id, kind: "audit", name: action, description: "Local demonstration action.", status: "Completed", updated: new Date().toISOString(), fields: { actor: "Demo Administrator", action } };
  return { ...data, resources: [event, ...data.resources] };
}
export function upsertResource(data: DemoState, project: Project, kind: ResourceKind, values: { name: string; description: string; status: Status; fields: Record<string, string> }, id?: string): DemoState {
  const existing = id ? data.resources.find(r => r.id === id && r.companyId === project.companyId && r.projectId === project.id && r.kind === kind) : undefined;
  if (id && !existing) return data;
  const row: Resource = { ...values, id: existing?.id ?? makeId(), companyId: project.companyId, projectId: project.id, kind, updated: new Date().toISOString() };
  const resources = existing ? data.resources.map(r => r.id === id ? row : r) : [row, ...data.resources];
  return addAudit({ ...data, resources }, project, (existing ? "Updated " : "Created ") + row.name);
}
export function filterRows<T extends { name: string; description: string }>(rows: T[], query: string, ascending: boolean): T[] {
  const q = query.trim().toLowerCase();
  return rows.filter(r => (r.name + " " + r.description).toLowerCase().includes(q)).sort((a, b) => ascending ? a.name.localeCompare(b.name) : b.name.localeCompare(a.name));
}
