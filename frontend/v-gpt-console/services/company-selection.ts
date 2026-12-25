/** Resolve a UI preference only against the companies returned for this user. */
export function resolveCompanySelection(
  companyIds: readonly string[],
  preferred: string | null | undefined,
): string {
  return preferred && companyIds.includes(preferred) ? preferred : (companyIds[0] ?? "");
}

export function companySelectionStorageKey(userId: string): string {
  return "vgpt-company-selection-v1:" + userId;
}
