export const registrationSuccessMessage = "Account created. Sign in with your username or email and password.";

export function registrationSuccessStatus(search: string): string {
  return new URLSearchParams(search).get("registration") === "success" ? registrationSuccessMessage : "";
}

/** Schedule navigation only after the account-creation request succeeds. */
export async function registerAndRedirect(
  createAccount: () => Promise<unknown>,
  showSuccess: (message: string) => void,
  navigateToLogin: (destination: string) => void,
): Promise<ReturnType<typeof setTimeout>> {
  await createAccount();
  showSuccess(registrationSuccessMessage);
  return setTimeout(() => navigateToLogin("/login?registration=success"), 2_000);
}
