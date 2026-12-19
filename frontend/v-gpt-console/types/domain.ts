export type ResourceKind = "agents" | "workflows" | "documents" | "repositories" | "playbooks" | "skills" | "integrations" | "credentials" | "approvals" | "audit" | "runs" | "sessions";
export type Status = "Active" | "Draft" | "Archived" | "Healthy" | "Running" | "Completed" | "Pending" | "Failed" | "Published" | "Indexed" | "Connected" | "Disabled" | "Approved" | "Rejected" | "Awaiting Approval" | "Queued" | "Cancelled";
export interface Company { id: string; name: string; initials: string; defaultFrontend: string; defaultBackend: string; }
export interface Project { id: string; companyId: string; name: string; description: string; type: string; frontend: string; backend: string; database: string; cloud: string; runtime: string; status: Status; settings?: Record<string, string>; }
export interface DemoUser { id: string; companyId: string; name: string; role: string; }
export interface Resource { id: string; companyId: string; projectId: string; kind: ResourceKind; name: string; description: string; status: Status; updated: string; fields: Record<string, string>; }
export interface Message { id: string; sessionId: string; projectId: string; author: "user" | "agent"; text: string; }
export interface DemoState { version: 1; companies: Company[]; projects: Project[]; users: DemoUser[]; resources: Resource[]; messages: Message[]; }
export const statuses: Status[] = ["Active", "Draft", "Healthy", "Running", "Completed", "Pending", "Failed", "Published", "Indexed", "Connected", "Disabled", "Approved", "Rejected", "Awaiting Approval", "Queued", "Cancelled"];
