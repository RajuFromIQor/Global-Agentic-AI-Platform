"use client";
import { useEffect, useState, type FormEvent, type ReactNode } from "react";
import Link from "next/link";
import { usePathname, useRouter } from "next/navigation";
import { Building2, ChevronDown, ChevronRight, Search, Bell, Menu, FolderKanban, LogOut, PanelLeftClose } from "lucide-react";
import { globalNav, projectGroups, projectUrl, findProjectItem } from "../../config/navigation";
import { useDemo } from "../../services/demo-context";
import { Button, Modal } from "../ui/primitives";
import { Brand, BrandMark } from "./brand";
import { useAuth } from "../../services/auth-context";
import { startExternalIdFlow } from "../../services/auth-client";
import { registrationSuccessStatus } from "../../services/registration-flow";
export function Shell({ children }: { children: ReactNode }) {
  const path = usePathname(); const router = useRouter(); const demo = useDemo(); const auth = useAuth();

  const liveRoleAccess = path === "/administration";
  const [mobile, setMobile] = useState(false);
  const [searchOpen, setSearchOpen] = useState(false);
  const [search, setSearch] = useState("");
  const [popover, setPopover] = useState<"profile" | "notifications" | null>(null);
  const [logoutError, setLogoutError] = useState("");
  const parts = path.split("/").filter(Boolean);
  const project = parts[0] === "p" ? demo.projectFor(decodeURIComponent(parts[1] || "")) : undefined;
  const subpath = parts.slice(2).join("/");
  const current = project ? findProjectItem(subpath)?.label ?? findProjectItem(parts[2] || "")?.label ?? "Project workspace" : globalNav.find(n => n.path === path)?.label ?? (path === "/projects/new" ? "Create Project" : "Workspace");
  const pending = demo.data.resources.filter(r => r.companyId === demo.companyId && r.kind === "approvals" && r.status === "Pending");
  const go = (url: string) => { setMobile(false); setPopover(null); setSearchOpen(false); setSearch(""); router.push(url); };
  const selectCompany = (id: string) => { demo.setCompanyId(id); go("/"); };
  const projects = !demo.ready ? [] : demo.data.projects.filter(p => p.companyId === demo.companyId);
  const searchItems = [
    ...globalNav.map(n => ({ label: n.label, path: n.path, type: "Navigation" })),
    ...projects.map(p => ({ label: p.name, path: projectUrl(p.id), type: "Project" })),
    ...(project ? projectGroups.flatMap(g => g.items.map(n => ({ label: n.label, path: projectUrl(project.id, n.path), type: g.label }))) : []),
  ].filter(n => n.label.toLowerCase().includes(search.toLowerCase()));
  if (["/login", "/register", "/forgot-password"].includes(path)) return <>{children}</>;
  return <div className="app-shell">
    {mobile && <button className="mobile-backdrop" aria-label="Close navigation" onClick={() => setMobile(false)} />}
    <aside className={"sidebar " + (mobile ? "sidebar-open" : "")}>
      <Link href="/" className="brand-link" onClick={() => setMobile(false)}><Brand /></Link>
      <button className="mobile-close" aria-label="Close navigation" onClick={() => setMobile(false)}><PanelLeftClose size={19}/></button>
      <div className="sidebar-scroll">
        <div className="nav-caption">GLOBAL WORKSPACE</div>
        <nav aria-label="Global navigation">{globalNav.map(n => <Link key={n.path} href={n.path} onClick={() => setMobile(false)} className={"nav-link " + (path === n.path || (n.path === "/projects" && path.startsWith("/projects/")) ? "active" : "")}><n.icon size={19}/><span>{n.label}</span></Link>)}</nav>
        {!project && <><div className="side-divider"/><div className="nav-caption">PROJECT WORKSPACE</div>
          <nav aria-label="Project tools" className="workspace-tools">
            <small>{projects.length ? "Select a project to use these tools." : "Project access required"}</small>
            {projectGroups.flatMap(group => group.items).map(item =>
              <button type="button" disabled key={item.path} className="nav-link" title="Select an authorized project first">
                <item.icon size={17}/>{item.label === "Sessions" ? "AI Chat & Sessions" : item.label === "Documents" ? "Knowledge & Documents" : item.label}
              </button>)}
          </nav></>}
        {project ? <><div className="side-divider"/><div className="nav-caption">PROJECT WORKSPACE</div><div className="side-project"><FolderKanban size={17}/><span>{project.name}</span></div>
          <nav aria-label="Project navigation">{projectGroups.map(g => <div className="nav-group" key={g.label}><div className="group-caption">{g.label}</div>{g.items.map(n => <Link key={n.path} href={projectUrl(project.id,n.path)} onClick={() => setMobile(false)} className={"nav-link " + (subpath === n.path ? "active" : "")}><n.icon size={18}/><span>{n.label}</span></Link>)}</div>)}</nav>
        </> : projects.length > 0 && !liveRoleAccess && <><div className="side-divider"/><div className="nav-caption">YOUR PROJECTS</div><nav aria-label="Company projects">{projects.map(p => <Link className="nav-link project-shortcut" key={p.id} href={projectUrl(p.id)} onClick={() => setMobile(false)}><FolderKanban size={18}/><span>{p.name}</span></Link>)}</nav></>}
      </div>
      <div className="sidebar-bottom"><div className="demo-indicator"><span/> {process.env.NODE_ENV === "development" ? "Demo environment" : "vGPT Console"}</div><small>{liveRoleAccess ? "Roles and access" : "Global Agentic AI Platform"}</small></div>
    </aside>
    <div className="main-shell">
      <header className="topbar">
        <button className="icon-btn mobile-toggle" aria-label="Open navigation" onClick={() => setMobile(true)}><Menu size={21}/></button>
        <button className="search-trigger" aria-label="Search workspace" onClick={() => setSearchOpen(true)}><Search size={17}/><span>Search workspace</span></button>
        <div className="context-controls">
          <label className="context-select"><Building2 size={17}/><span className="sr-only">Company</span><select disabled={!demo.data.companies.length} value={demo.companyId} onChange={e => selectCompany(e.target.value)}>{!demo.data.companies.length && <option value="">No company access</option>}{demo.data.companies.map(c => <option key={c.id} value={c.id}>{c.name}</option>)}</select><ChevronDown size={14}/></label>
          <span className="context-separator">/</span>
          <label className="context-select project-select"><FolderKanban size={17}/><span className="sr-only">Project</span><select disabled={!projects.length} value={project?.id ?? ""} onChange={e => go(e.target.value ? projectUrl(e.target.value) : "/projects")}><option value="">{projects.length ? "All projects" : "No projects"}</option>{projects.map(p => <option key={p.id} value={p.id}>{p.name}</option>)}</select><ChevronDown size={14}/></label>
        </div>
        <div className="top-actions">

          <div className="popover-wrap"><button className="icon-btn notification-btn" aria-label="Notifications" aria-expanded={popover === "notifications"} onClick={() => setPopover(popover === "notifications" ? null : "notifications")}><Bell size={19}/>{pending.length > 0 && <i/>}</button>
            {popover === "notifications" && <div className="popover"><strong>Notifications</strong><p>{pending.length ? pending.length + " pending review request(s)" : "No project notifications"}</p>{pending.map(a => <button className="popover-item" key={a.id} onClick={() => go(projectUrl(a.projectId,"approvals"))}>{a.name}<ChevronRight size={15}/></button>)}</div>}
          </div>
          <div className="popover-wrap"><button className="profile-btn" aria-label="User menu" aria-expanded={popover === "profile"} onClick={() => setPopover(popover === "profile" ? null : "profile")}><span className="avatar">{auth.state.status === "authenticated" ? (auth.state.workspace.user.displayName ?? "U").slice(0, 2).toUpperCase() : "—"}</span><ChevronDown size={14}/></button>
            {popover === "profile" && <div className="popover"><strong>{auth.state.status === "authenticated" ? auth.state.workspace.user.displayName ?? auth.state.workspace.user.email ?? "Signed-in user" : "Account"}</strong><p>{process.env.NODE_ENV === "development" ? "Local development session" : "Secure signed-in session"}</p><button className="popover-item" onClick={async () => {if (process.env.NODE_ENV === "development") {setLogoutError("");try { await auth.logout(); setPopover(null); router.replace("/login?auth=signed-out"); } catch { setLogoutError("Sign out could not be completed. Your session may still be active. Please try again."); }} else {setPopover(null); await auth.logout();}}}><LogOut size={16}/> Sign out</button>{logoutError && <p className="login-error" role="alert">{logoutError}</p>}</div>}
          </div>
        </div>
      </header>
      <div className="breadcrumb"><Link href="/">Workspace</Link><ChevronRight size={14}/>{project && <><Link href="/projects">Projects</Link><ChevronRight size={14}/><Link href={projectUrl(project.id)}>{project.name}</Link><ChevronRight size={14}/></>}<span>{current}</span>{process.env.NODE_ENV === "development" && <span className="demo-pill">DEVELOPMENT</span>}</div>
      <main className="content">{children}</main>
    </div>
    {searchOpen && <Modal title="Search workspace" description="Search navigation and projects in the selected company." onClose={() => setSearchOpen(false)}><div className="modal-body"><div className="input-icon"><Search size={17}/><input autoFocus placeholder="Search pages or projects" value={search} onChange={e => setSearch(e.target.value)}/></div><div className="search-results">{searchItems.length ? searchItems.map(n => <button className="popover-item" key={n.path} onClick={() => go(n.path)}><span>{n.label}</span><small>{n.type}</small></button>) : <p>No matching pages or projects.</p>}</div></div></Modal>}
    {demo.notice && <div className="toast" role="status">{demo.notice}</div>}
  </div>;
}
export function Login() {
  const router = useRouter(); const auth = useAuth();
  const [username, setUsername] = useState(""); const [password, setPassword] = useState(""); const [submitting, setSubmitting] = useState(false); const [error, setError] = useState("");
  const [providerStatus, setProviderStatus] = useState("");
  useEffect(() => { if (auth.state.status === "authenticated") router.replace("/"); }, [auth.state.status, router]);
  useEffect(() => {
    const search = window.location.search;
    const registrationStatus = registrationSuccessStatus(search);
    if (registrationStatus) {
      setProviderStatus(registrationStatus);
      return;
    }
    const status = new URLSearchParams(search).get("auth");
    if (status === "cancelled") setProviderStatus("Sign-in was cancelled. You can start again whenever you are ready.");
    else if (status === "provider-error") setProviderStatus("Sign-in or email verification could not be completed. Restart the secure provider flow.");
    else if (status === "signed-out") setProviderStatus("You have been signed out.");
  }, []);
  const submit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault(); setSubmitting(true); setError("");
    const enteredPassword = password; setPassword("");
    try { await auth.login(username, enteredPassword); router.replace("/"); }
    catch (failure) { setError(failure instanceof Error ? failure.message : "Sign-in failed. Check your credentials and try again."); }
    finally { setSubmitting(false); }
  };
  const localDevelopment = process.env.NODE_ENV === "development";
  return <div className="login-page"><div className="login-card"><BrandMark/><h1>vGPT – Global Agentic AI Platform</h1><p>One Platform. Infinite Possibilities. Intelligent Agents.</p>{providerStatus && <p className="login-error" role="status">{providerStatus}</p>}{localDevelopment ? <><div className="notice">Local development sign-in</div><form onSubmit={submit} className="login-form"><label htmlFor="local-username">Username</label><input id="local-username" name="username" autoComplete="username" required value={username} onChange={event => setUsername(event.target.value)} disabled={submitting}/><label htmlFor="local-password">Password</label><input id="local-password" name="password" type="password" autoComplete="current-password" required value={password} onChange={event => setPassword(event.target.value)} disabled={submitting}/>{error && <p className="login-error" role="alert">{error}</p>}<Button type="submit" disabled={submitting}>{submitting ? "Signing in…" : "Sign in"}</Button></form></> : <Button type="button" onClick={() => startExternalIdFlow("login")}>Continue with secure sign-in</Button>}<p className="auth-links"><Link href="/register">Create Account</Link> · <Link href="/forgot-password">Forgot Password?</Link></p></div></div>;
}
