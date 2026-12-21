import { afterEach, describe, expect, it, vi } from "vitest";
import { registerAndRedirect, registrationSuccessMessage } from "../services/registration-flow";

afterEach(() => vi.useRealTimers());

describe("Development registration navigation", () => {
  it("shows success and redirects to login after two seconds only after account creation succeeds", async () => {
    vi.useFakeTimers();
    const showSuccess = vi.fn();
    const navigateToLogin = vi.fn();

    await registerAndRedirect(async () => undefined, showSuccess, navigateToLogin);

    expect(showSuccess).toHaveBeenCalledWith("Account created successfully. Redirecting to sign in...");
    expect(navigateToLogin).not.toHaveBeenCalled();
    await vi.advanceTimersByTimeAsync(1_999);
    expect(navigateToLogin).not.toHaveBeenCalled();
    await vi.advanceTimersByTimeAsync(1);
    expect(navigateToLogin).toHaveBeenCalledOnce();
    expect(registrationSuccessMessage).toBe("Account created successfully. Redirecting to sign in...");
  });

  it("does not show success or schedule navigation when account creation fails", async () => {
    vi.useFakeTimers();
    const showSuccess = vi.fn();
    const navigateToLogin = vi.fn();

    await expect(registerAndRedirect(async () => { throw new Error("Registration rejected"); }, showSuccess, navigateToLogin))
      .rejects.toThrow("Registration rejected");

    await vi.advanceTimersByTimeAsync(2_000);
    expect(showSuccess).not.toHaveBeenCalled();
    expect(navigateToLogin).not.toHaveBeenCalled();
  });
});
