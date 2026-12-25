"use client";
import { usePathname, useRouter } from "next/navigation";
import { useEffect } from "react";
import { Shell, Login } from "./shell";
import { useDemo } from "../../services/demo-context";
import { Dashboard, EmptyWorkspacePage, WelcomeDashboard } from "../../features/dashboard/dashboard";
import { Projects } from "../../features/projects/projects";

import { ProjectOverview } from "../../features/projects/project-overview";
import { ResourcePage } from "../../features/resources/resource-page";
import { SessionWorkspace } from "../../features/sessions/session-workspace";
import { SettingsPage, Administration } from "../../features/settings/settings";
import { globalNav, findProjectItem } from "../../config/navigation";
import { DeniedState, EmptyState, LoadingState } from "../ui/primitives";
import Link from "next/link";
import { useAuth } from "../../services/auth-context";
import { ExternalAuthPage } from "./external-auth-pages";
export function ConsoleApp() {
  const path = usePathname(); const router = useRouter(); const demo = useDemo(); const auth = useAuth();
  const publicAuthPath = ["/login", "/register", "/forgot-password"].includes(path);
  useEffect(() => { if (auth.state.status === "anonymous" && !publicAuthPath) router.replace("/login"); }, [auth.state.status, path, publicAuthPath, router]);
  if (path === "/login") return <Shell><Login/></Shell>;
  if (path === "/register") return <Shell><ExternalAuthPage kind="register"/></Shell>;
  if (path === "/forgot-password") return <Shell><ExternalAuthPage kind="forgot-password"/></Shell>;
  if (auth.state.status === "loading" || auth.state.status === "anonymous" || !demo.ready) return <LoadingState/>;
  if (auth.state.workspace.tenants.length === 0 && path !== "/administration") {
    if (path === "/") return <Shell><WelcomeDashboard displayName={auth.state.workspace.user.displayName}/></Shell>;
    if (path === "/projects" || path === "/activity") return <Shell><EmptyWorkspacePage activity={path === "/activity"}/></Shell>;
    return <Shell><EmptyState title="No company access" detail="Your account is signed in, but it has no active company memberships. Ask a company administrator to grant access." action={<Link className="btn btn-secondary" href="/administration">Review roles and access</Link>}/></Shell>;
  }
  const parts = path.split("/").filter(Boolean);
  let page: React.ReactNode;
  if (path === "/") page = <Dashboard/>;
  else if (path === "/projects") page = <Projects/>;
  else if (path === "/projects/new") page = <EmptyState title="Project creation unavailable" detail="The current workspace API provides project listings. Creation is not available in this application." action={<Link className="btn btn-secondary" href="/projects">Return to projects</Link>}/>;
  else if (path === "/activity") page = <ResourcePage kind="audit" global/>;
  else if (path === "/administration") page = <Administration/>;
  else if (parts[0] === "p" && parts[1]) {
    const project = demo.projectFor(decodeURIComponent(parts[1]));
    const sub = parts.slice(2).join("/");
    const item = findProjectItem(sub);
    if (!project) page = <DeniedState/>;
    else if (!sub) page = <ProjectOverview project={project}/>;
    else if (sub.startsWith("sessions/")) page = <SessionWorkspace project={project} sessionId={parts[3]}/>;
    else if (sub.startsWith("runs/")) page = <ResourcePage key={path} project={project} kind="runs" selectedId={parts[3]}/>;
    else if (sub.startsWith("settings/")) page = <SettingsPage key={path} project={project} section={parts[3] || "general"}/>;
    else if (item?.kind) page = <ResourcePage key={path} project={project} kind={item.kind}/>;
    else page = <EmptyState title="Page not found" detail="This workspace destination is unavailable." action={<Link className="btn btn-secondary" href="/">Return to dashboard</Link>}/>;
  } else page = <EmptyState title="Page not found" detail={"This destination is not part of the demo workspace. " + (globalNav.find(n => n.path === path)?.label ?? "")} action={<Link className="btn btn-secondary" href="/">Return to dashboard</Link>}/>;
  return <Shell>{path === "/administration" ? page : demo.ready ? page : <LoadingState/>}</Shell>;
}
