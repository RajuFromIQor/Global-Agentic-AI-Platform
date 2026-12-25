import { describe, expect, it } from "vitest";
import { companySelectionStorageKey, resolveCompanySelection } from "../services/company-selection";

describe("organization selection", () => {
  it("restores a company returned for the current user", () => {
    expect(resolveCompanySelection(["company-a", "company-b"], "company-b")).toBe("company-b");
  });

  it("falls back when the saved company is no longer available", () => {
    expect(resolveCompanySelection(["company-a"], "company-b")).toBe("company-a");
    expect(resolveCompanySelection(["company-a"], null)).toBe("company-a");
  });

  it("has no selection when the user has no companies", () => {
    expect(resolveCompanySelection([], "company-b")).toBe("");
  });

  it("keeps preferences separate between users", () => {
    expect(companySelectionStorageKey("user-a")).not.toBe(companySelectionStorageKey("user-b"));
  });
});
