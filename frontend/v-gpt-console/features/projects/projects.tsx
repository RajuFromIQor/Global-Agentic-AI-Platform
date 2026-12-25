"use client";

import { useAuth } from "../../services/auth-context";
import { useDemo } from "../../services/demo-context";
import { PageHeader, LoadingState, ErrorState } from "../../components/ui/primitives";
import { WorkspaceDirectory } from "./workspace-directory";

export function Projects() {
  const auth = useAuth();
  const demo = useDemo();
  if (auth.state.status === "loading") return <LoadingState />;
  if (auth.state.status !== "authenticated") return <ErrorState message="Workspace data is unavailable." />;
  return <>
    <PageHeader eyebrow="COMPANY WORKSPACE" title="Projects" subtitle="Browse projects grouped by their company." />
    <WorkspaceDirectory companies={auth.state.workspace.tenants} projects={auth.state.workspace.projects} selectedCompanyId={demo.companyId} onSelectCompany={demo.setCompanyId} />
  </>;
}
