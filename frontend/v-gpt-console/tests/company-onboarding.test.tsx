import React from "react";
import { renderToStaticMarkup } from "react-dom/server";
import { afterEach, expect, it, vi } from "vitest";
import { OnboardingDirectory } from "../features/settings/company-onboarding";

afterEach(() => vi.unstubAllGlobals());

function render(state: React.ComponentProps<typeof OnboardingDirectory>["state"]) {
  vi.stubGlobal("React", React);
  return renderToStaticMarkup(<OnboardingDirectory state={state} />);
}

it("shows the blocked directory without inventing membership", () => {
  expect(render({ kind: "blocked" })).toContain("Company directory unavailable");
});
it("shows loading and error states", () => {
  expect(render({ kind: "loading" })).toContain("Loading your workspace");
  expect(render({ kind: "error", message: "Directory unavailable" })).toContain("Directory unavailable");
});
it("shows an empty directory", () => {
  expect(render({ kind: "ready", companyId: "company", page: { members: [], page: 1, pageSize: 50, hasMore: false } })).toContain("No members on this page");
});
it("renders persisted directory data and only matched account membership", () => {
  const html = render({ kind: "ready", companyId: "company", page: { page: 1, pageSize: 50, hasMore: false, members: [
    { userId: "92433328-78c6-4f94-b805-474cb6f6b401", displayName: "asmit raj", email: null, userStatus: "active", membershipStatus: "active", memberSince: "2026-01-01", roles: [] }
  ] } });
  expect(html).toContain("Membership: active");
  expect(html).toContain("Membership not established on this page");
});
