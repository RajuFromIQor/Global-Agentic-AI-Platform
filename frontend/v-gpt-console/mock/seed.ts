import type { Company, DemoState, Project, Resource, ResourceKind, Status } from "../types/domain";
const companies: Company[] = [
  { id: "acme", name: "Acme Insurance", initials: "AI", defaultFrontend: "React", defaultBackend: ".NET" },
  { id: "nova", name: "Nova Commerce", initials: "NC", defaultFrontend: "Next.js", defaultBackend: "Node.js" },
  { id: "medcore", name: "MedCore Healthcare", initials: "MH", defaultFrontend: "Angular", defaultBackend: "Java" },
  { id: "finedge", name: "FinEdge Banking", initials: "FB", defaultFrontend: "React", defaultBackend: "Java" },
];
const projects: Project[] = [
  { id: "claims", companyId: "acme", name: "Insurance Claims Platform", description: "Claims processing and policy operations workspace.", type: "Insurance", frontend: "React", backend: ".NET", database: "PostgreSQL", cloud: "Azure", runtime: "Container", status: "Active" },
  { id: "commerce", companyId: "nova", name: "E-commerce Platform", description: "Commerce storefront and order operations.", type: "E-commerce", frontend: "Next.js", backend: "Node.js", database: "PostgreSQL", cloud: "AWS", runtime: "Container", status: "Active" },
  { id: "patients", companyId: "medcore", name: "Patient Management System", description: "Patient administration and care coordination.", type: "Healthcare", frontend: "Angular", backend: "Java", database: "PostgreSQL", cloud: "Azure", runtime: "Container", status: "Active" },
  { id: "banking", companyId: "finedge", name: "Digital Banking Platform", description: "Digital banking service workspace.", type: "Banking", frontend: "React", backend: "Java", database: "PostgreSQL", cloud: "Unselected", runtime: "Kubernetes", status: "Active" },
];
type SeedItem = [ResourceKind, string, Status, string, Record<string, string>];
const items: SeedItem[] = [
  ["agents", "Requirements Analyst", "Healthy", "Analyzes requirements and prepares structured acceptance criteria.", { role: "Requirements", executor: "Demo runtime", workTypes: "Analysis" }],
  ["agents", "Architecture Agent", "Healthy", "Reviews architecture and records design decisions.", { role: "Architecture", executor: "Demo runtime", workTypes: "Design" }],
  ["agents", "Frontend Engineer", "Healthy", "Prepares user interface change suggestions.", { role: "Frontend", executor: "Demo runtime", workTypes: "UI review" }],
  ["agents", "Quality Reviewer", "Healthy", "Reviews test evidence and acceptance criteria.", { role: "Testing", executor: "Demo runtime", workTypes: "Verification" }],
  ["workflows", "Requirements review", "Published", "Review requirements with a human approval checkpoint.", { version: "1.2", definition: "Start → Requirements Analyst → Human approval → End" }],
  ["workflows", "Change assessment", "Draft", "Evaluate a proposed change and its impact.", { version: "1.0", definition: "Start → Architecture Agent → Quality Reviewer → End" }],
  ["documents", "Project requirements", "Indexed", "Functional scope and acceptance criteria.", { type: "Specification", version: "1.0" }],
  ["documents", "Architecture overview", "Indexed", "Project architecture and component boundaries.", { type: "Architecture", version: "1.1" }],
  ["documents", "Operating procedures", "Indexed", "Operational guidance for project reviews.", { type: "Guide", version: "1.0" }],
  ["repositories", "platform-service", "Connected", "Demonstration source repository.", { provider: "Git repository", branch: "main", credential: "Demo repository reference" }],
  ["playbooks", "Requirements assessment", "Published", "Structured requirements review instructions.", { version: "1.0", role: "Requirements" }],
  ["skills", "Acceptance criteria", "Published", "Write verifiable acceptance criteria.", { version: "1.0", role: "Requirements" }],
  ["integrations", "Project tools", "Connected", "Demonstration MCP tool catalog.", { transport: "Demo", tools: "Read project context" }],
  ["credentials", "Demo repository reference", "Active", "Metadata only. No secret is stored.", { type: "Repository", reference: "demo-reference" }],
  ["sessions", "Requirements walkthrough", "Active", "Review the current project requirements.", { creator: "Demo Engineer" }],
  ["runs", "Requirements review run", "Completed", "Requirements review completed in the demonstration.", { agent: "Requirements Analyst", duration: "42s" }],
  ["runs", "Architecture assessment", "Running", "Architecture review is in progress in the demonstration.", { agent: "Architecture Agent", duration: "18s" }],
  ["runs", "Interface change review", "Awaiting Approval", "Review a proposed interface change.", { agent: "Frontend Engineer", duration: "—" }],
  ["approvals", "Review proposed interface change", "Pending", "A proposed change requires a reviewer decision.", { action: "Apply change", target: "Demo workspace", risk: "Review required" }],
  ["audit", "Requirements review completed", "Completed", "Demonstration run completed.", { actor: "Demo Engineer", action: "Run completed" }],
  ["audit", "Project configuration viewed", "Completed", "Demonstration configuration access.", { actor: "Demo Administrator", action: "Profile viewed" }],
];
export function createSeed(): DemoState {
  const resources: Resource[] = projects.flatMap(p => items.map(([kind, name, status, description, fields], i) => ({
    id: p.id + "-" + kind + "-" + i, companyId: p.companyId, projectId: p.id, kind, name, status, description, fields: { ...fields, ...(kind === "approvals" ? { runId: p.id + "-runs-17" } : {}) },
    updated: "2026-12-16T10:30:00.000Z",
  })));
  const users = companies.flatMap(c => [
    { id: c.id + "-admin", companyId: c.id, name: "Demo Administrator", role: "Tenant Administrator" },
    { id: c.id + "-engineer", companyId: c.id, name: "Demo Engineer", role: "Developer / Engineer" },
    { id: c.id + "-reviewer", companyId: c.id, name: "Demo Reviewer", role: "Reviewer / Approver" },
  ]);
  const messages = projects.flatMap(p => [
    { id: p.id + "-m1", projectId: p.id, sessionId: p.id + "-sessions-14", author: "user" as const, text: "Review the current project requirements." },
    { id: p.id + "-m2", projectId: p.id, sessionId: p.id + "-sessions-14", author: "agent" as const, text: "The demonstration review identifies the documented scope and acceptance criteria. Open the related run to inspect its status." },
  ]);
  return { version: 1, companies: companies.map(c => ({ ...c })), projects: projects.map(p => ({ ...p })), users, resources, messages };
}
