import React from "react";
import { renderToStaticMarkup } from "react-dom/server";
import { afterEach, expect, it, vi } from "vitest";
import { WelcomeDashboard, EmptyWorkspacePage } from "../features/dashboard/dashboard";

afterEach(() => vi.unstubAllGlobals());

it("keeps dashboard panels visible without granting workspace actions", () => {
  vi.stubGlobal("React", React);
  const html = renderToStaticMarkup(<WelcomeDashboard displayName={null}/>);
  for (const panel of ["My Projects", "Execution Overview", "Recent Activity", "Quick Actions", "System Health"]) {
    expect(html).toContain(panel);
  }
  expect(html).toContain('href="/administration"');
  expect(html).toContain('href="/projects"');
  expect(html).toContain('href="/activity"');
  expect(html).not.toContain('href="/projects/new"');
  expect(html.match(/<button[^>]*disabled/g)).toHaveLength(6);
});

it.each([true, false])("shows empty scoped tables for activity=%s", activity => {
  vi.stubGlobal("React", React);
  const html = renderToStaticMarkup(<EmptyWorkspacePage activity={activity}/>);
  expect(html).toContain("<table");
  expect(html).toContain("No company access");
  expect(html).toContain('href="/administration"');
});
