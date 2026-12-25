import { describe, expect, it } from "vitest";
import { createSeed } from "../mock/seed";
import { addAudit, filterRows, scopedResources, shouldPersistDemoSnapshot, upsertResource } from "../services/demo-service";
import { globalNav, projectGroups, projectUrl, findProjectItem } from "../config/navigation";

describe("demo data boundaries", () => {
  it("does not persist until the anonymous snapshot has replaced authenticated workspace data", () => {
    expect(shouldPersistDemoSnapshot("anonymous", true, false)).toBe(false);
    expect(shouldPersistDemoSnapshot("anonymous", true, true)).toBe(true);
    expect(shouldPersistDemoSnapshot("authenticated", true, true)).toBe(false);
  });
  it("has four companies with correctly scoped projects and resources", () => {
    const data = createSeed();
    expect(data.companies).toHaveLength(4);
    for (const project of data.projects) {
      expect(data.companies.some(c => c.id === project.companyId)).toBe(true);
      const rows = scopedResources(data, project.companyId, project.id, "agents");
      expect(rows.length).toBeGreaterThan(0);
      expect(rows.every(r => r.companyId === project.companyId && r.projectId === project.id)).toBe(true);
      expect(scopedResources(data, "other-company", project.id, "agents")).toHaveLength(0);
    }
  });

  it("rejects edits to resources outside the selected project", () => {
    const data = createSeed();
    const project = data.projects[0];
    const other = scopedResources(data, data.projects[1].companyId, data.projects[1].id, "agents")[0];
    const result = upsertResource(data, project, "agents", { name: "Changed", description: "Demo", status: "Active", fields: {} }, other.id);
    expect(result).toBe(data);
  });

  it("records local audit events for changes", () => {
    const data = createSeed();
    const project = data.projects[0];
    const result = addAudit(data, project, "Viewed demo");
    expect(result.resources[0]).toMatchObject({ companyId: project.companyId, projectId: project.id, kind: "audit", name: "Viewed demo" });
    expect(data.resources).toHaveLength(result.resources.length - 1);
  });

  it("links each approval to a run within its own project", () => {
    const data = createSeed();
    for (const approval of data.resources.filter(r => r.kind === "approvals")) {
      expect(data.resources.find(r => r.id === approval.fields.runId && r.kind === "runs" && r.companyId === approval.companyId && r.projectId === approval.projectId)).toBeDefined();
    }
  });
});

describe("navigation and table helpers", () => {
  it("has unique routes and resolves project navigation", () => {
    const items = projectGroups.flatMap(g => g.items);
    expect(new Set(items.map(i => i.path)).size).toBe(items.length);
    expect(new Set(globalNav.map(i => i.path)).size).toBe(globalNav.length);
    expect(findProjectItem("knowledge/documents")?.kind).toBe("documents");
    expect(projectUrl("claims", "runs")).toBe("/p/claims/runs");
  });
  it("filters without mutating the original list", () => {
    const rows = [{ name: "Beta", description: "Review" }, { name: "Alpha", description: "Review" }];
    expect(filterRows(rows, "review", true).map(r => r.name)).toEqual(["Alpha", "Beta"]);
    expect(filterRows(rows, "beta", false)).toHaveLength(1);
    expect(rows[0].name).toBe("Beta");
  });
});
