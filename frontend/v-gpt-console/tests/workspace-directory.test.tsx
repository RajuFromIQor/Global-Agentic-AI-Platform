import React from "react";
import { renderToStaticMarkup } from "react-dom/server";
import { afterEach, expect, it, vi } from "vitest";
import { groupWorkspaceProjects, WorkspaceDirectory } from "../features/projects/workspace-directory";
import { projectSchema } from "../schemas/forms";
import type { ProjectMembership, TenantMembership } from "../services/auth-client";

const companies: TenantMembership[] = [
  { id: "a", name: "Company A", status: "active", membershipStatus: "active" },
  { id: "b", name: "Company B", status: "active", membershipStatus: "active" },
];
const projects: ProjectMembership[] = [
  { id: "p1", tenantId: "a", name: "Design", description: "Review", status: "active", membershipStatus: "active" },
  { id: "p2", tenantId: "b", name: "Service", description: null, status: "draft", membershipStatus: "active" },
  { id: "p3", tenantId: "unknown", name: "Unlisted", description: null, status: "active", membershipStatus: "active" },
];

afterEach(() => vi.unstubAllGlobals());

it("groups only projects belonging to returned companies", () => {
  expect(groupWorkspaceProjects(companies, projects).map(group => [group.company.id, group.projects.map(project => project.id)]))
    .toEqual([["a", ["p1"]], ["b", ["p2"]]]);
});
it("filters by name and status without mixing companies", () => {
  expect(groupWorkspaceProjects(companies, projects, "service", "draft").map(group => group.company.id)).toEqual(["b"]);
  expect(groupWorkspaceProjects(companies, projects, "design", "draft")).toEqual([]);
  expect(groupWorkspaceProjects(companies, projects, "company a").map(group => group.projects[0].id)).toEqual(["p1"]);
});
it("renders empty and populated workspace states", () => {
  vi.stubGlobal("React", React);
  const empty = renderToStaticMarkup(<WorkspaceDirectory companies={[]} projects={[]} onSelectCompany={() => {}} />);
  expect(empty).toContain("No companies in this session");
  const populated = renderToStaticMarkup(<WorkspaceDirectory companies={companies} projects={projects} onSelectCompany={() => {}} />);
  expect(populated).toContain("Company A");
  expect(populated).toContain("Design");
  expect(populated).not.toContain("Unlisted");
});
it("validates project form values without persisting data", () => {
  expect(projectSchema.safeParse({ name: " ", description: "x" }).success).toBe(false);
  expect(projectSchema.safeParse({ name: "Design", description: "Design reviews", type: "Other", frontend: "Other", backend: "Other", database: "PostgreSQL", cloud: "Unselected", runtime: "Container" }).success).toBe(true);
});
