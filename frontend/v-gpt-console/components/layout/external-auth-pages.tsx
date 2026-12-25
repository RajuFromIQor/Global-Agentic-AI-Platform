"use client";

import Link from "next/link";
import { useRouter } from "next/navigation";
import { useEffect, useState } from "react";
import { startExternalIdFlow, type ExternalAuthIntent } from "../../services/auth-client";
import { registerAndRedirect } from "../../services/registration-flow";
import { Button } from "../ui/primitives";
import { BrandMark } from "./brand";
import { registerLocal } from "../../services/auth-client";

type AuthPageKind = "register" | "forgot-password";

function flowStatus(search: string): string {
  const status = new URLSearchParams(search).get("auth");
  switch (status) {
    case "cancelled": return "The identity-provider flow was cancelled. You can restart it when ready.";
    case "provider-error": return "The identity provider could not complete sign-in or verification. Restart the flow; if an email code expired, request another code on the provider page.";
    case "profile-unavailable": return "Your identity was verified, but vGPT could not prepare your profile. Please try again later.";
    case "signed-out": return "You have been signed out.";
    default: return "";
  }
}

export function ExternalAuthPage({ kind }: { kind: AuthPageKind }) {
  const router = useRouter();
  const [status, setStatus] = useState("");
  const [starting, setStarting] = useState(false);
  const [fullName, setFullName] = useState(""); const [email, setEmail] = useState(""); const [username, setUsername] = useState(""); const [password, setPassword] = useState(""); const [confirmPassword, setConfirmPassword] = useState(""); const [error, setError] = useState(""); const [success, setSuccess] = useState("");
  const [showPassword, setShowPassword] = useState(false); const [showConfirmation, setShowConfirmation] = useState(false);
  useEffect(() => setStatus(flowStatus(window.location.search)), []);

  const registration = kind === "register";
  const intent: ExternalAuthIntent = registration ? "register" : "forgot-password";
  return <div className="login-page"><div className="login-card">
    <BrandMark />
    <h1>{registration ? "Create your vGPT account" : "Reset your password"}</h1>
    <p>{registration
      ? "Microsoft Entra External ID securely collects your name and email, verifies your email address, and handles password creation."
      : "Continue to the Microsoft Entra External ID sign-in page and choose Forgot password. The provider verifies your identity and manages recovery; vGPT never receives or stores your password."}</p>
    {status && <p className="login-error" role="status">{status}</p>}
    {process.env.NODE_ENV === "development"
      ? registration ? <form className="login-form" onSubmit={async event => { event.preventDefault(); setError(""); setSuccess(""); if (password !== confirmPassword) { setError("Passwords do not match."); return; } setStarting(true); try { await registerAndRedirect(() => registerLocal({ fullName, email, username, password, confirmPassword }), setSuccess, destination => router.push(destination)); } catch (e) { setError(e instanceof Error ? e.message : "Registration failed."); } finally { setStarting(false); } }}>
          <label htmlFor="register-name">Full name</label><input id="register-name" autoComplete="name" required maxLength={200} value={fullName} onChange={e=>setFullName(e.target.value)}/>
          <label htmlFor="register-email">Email</label><input id="register-email" type="email" autoComplete="email" required maxLength={320} value={email} onChange={e=>setEmail(e.target.value)}/>
          <label htmlFor="register-username">Username</label><input id="register-username" autoComplete="username" required minLength={3} maxLength={64} pattern="[A-Za-z0-9._-]+" value={username} onChange={e=>setUsername(e.target.value)}/>
          <label htmlFor="register-password">Password (12–128 characters, with letters and numbers)</label><input id="register-password" type={showPassword ? "text" : "password"} autoComplete="new-password" required minLength={12} maxLength={128} value={password} onChange={e=>setPassword(e.target.value)}/><button type="button" className="btn btn-secondary" onClick={()=>setShowPassword(v=>!v)} aria-label={showPassword ? "Hide password" : "Show password"}>{showPassword ? "Hide" : "Show"}</button>
          <label htmlFor="register-confirm">Confirm password</label><input id="register-confirm" type={showConfirmation ? "text" : "password"} autoComplete="new-password" required value={confirmPassword} onChange={e=>setConfirmPassword(e.target.value)}/><button type="button" className="btn btn-secondary" onClick={()=>setShowConfirmation(v=>!v)} aria-label={showConfirmation ? "Hide confirmation" : "Show confirmation"}>{showConfirmation ? "Hide" : "Show"}</button>
          {error && <p className="login-error" role="alert">{error}</p>}{success && <p role="status">{success}</p>}<Button type="submit" disabled={starting || Boolean(success)}>{starting ? "Creating account…" : "Create account"}</Button>
        </form> : <div className="notice" role="status">Production account registration and recovery use Microsoft Entra External ID and are unavailable in this Development screen.</div>
      : <>
        {registration && <p className="notice">Email verification is handled on the identity-provider page. If a verification code expires, request another there when the configured flow supports resend.</p>}
        <Button type="button" disabled={starting} onClick={() => {
          setStarting(true);
          startExternalIdFlow(intent);
        }}>{starting ? "Opening secure account flow…" : registration ? "Continue to create account" : "Continue to sign-in and choose Forgot password"}</Button>
      </>}
    <p className="auth-links"><Link href="/login">Back to sign in</Link>{registration && <> · <Link href="/forgot-password">Forgot password?</Link></>}</p>
  </div></div>;
}
