export const registrationSuccessMessage = "Account created successfully. Redirecting to sign in...";

/** Schedule navigation only after the account-creation request succeeds. */
export async function registerAndRedirect(
  createAccount: () => Promise<unknown>,
  showSuccess: (message: string) => void,
  navigateToLogin: () => void,
): Promise<ReturnType<typeof setTimeout>> {
  await createAccount();
  showSuccess(registrationSuccessMessage);
  return setTimeout(navigateToLogin, 2_000);
}
