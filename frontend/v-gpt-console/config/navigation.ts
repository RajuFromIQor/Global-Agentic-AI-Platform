import { LayoutDashboard, FolderKanban, Activity, Building2, PanelsTopLeft, MessagesSquare, Workflow, Bot, FileText, GitBranch, BookOpen, Sparkles, Plug, KeyRound, ShieldCheck, ClipboardCheck, ScrollText, Settings2, Cpu, SlidersHorizontal } from "lucide-react";
import type { LucideIcon } from "lucide-react";
import type { ResourceKind } from "../types/domain";
export interface NavItem { label: string; path: string; icon: LucideIcon; kind?: ResourceKind; }
export const globalNav: NavItem[] = [
  { label: "Dashboard", path: "/", icon: LayoutDashboard },
  { label: "Projects", path: "/projects", icon: FolderKanban },
  { label: "Global Activity", path: "/activity", icon: Activity },
  { label: "Administration", path: "/administration", icon: Building2 },
];
export const projectGroups: { label: string; items: NavItem[] }[] = [
  { label: "Workspace", items: [{ label: "Overview", path: "", icon: PanelsTopLeft }, { label: "Sessions", path: "sessions", icon: MessagesSquare, kind: "sessions" }, { label: "Runs", path: "runs", icon: Activity, kind: "runs" }] },
  { label: "Agents", items: [{ label: "Agents", path: "agents", icon: Bot, kind: "agents" }, { label: "Workflows", path: "workflows", icon: Workflow, kind: "workflows" }] },
  { label: "Knowledge", items: [{ label: "Documents", path: "knowledge/documents", icon: FileText, kind: "documents" }, { label: "Repositories", path: "knowledge/repositories", icon: GitBranch, kind: "repositories" }] },
  { label: "Reusable assets", items: [{ label: "Playbooks", path: "playbooks", icon: BookOpen, kind: "playbooks" }, { label: "Skills", path: "skills", icon: Sparkles, kind: "skills" }] },
  { label: "Integrations", items: [{ label: "MCP Integrations", path: "integrations", icon: Plug, kind: "integrations" }, { label: "Credentials", path: "credentials", icon: KeyRound, kind: "credentials" }] },
  { label: "Governance", items: [{ label: "Approvals", path: "approvals", icon: ClipboardCheck, kind: "approvals" }, { label: "Policies", path: "settings/policies", icon: ShieldCheck }, { label: "Audit", path: "audit", icon: ScrollText, kind: "audit" }] },
  { label: "Configuration", items: [{ label: "General Settings", path: "settings/general", icon: Settings2 }, { label: "AI Settings", path: "settings/ai", icon: Cpu }, { label: "Runtime Settings", path: "settings/runtime", icon: SlidersHorizontal }] },
];
export function projectUrl(id: string, path = "") { return "/p/" + encodeURIComponent(id) + (path ? "/" + path : ""); }
export function findProjectItem(path: string) { return projectGroups.flatMap(g => g.items).find(i => i.path === path); }
