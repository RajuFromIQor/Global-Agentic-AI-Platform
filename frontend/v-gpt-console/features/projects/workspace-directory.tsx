"use client";

import { useState } from "react";
import Link from "next/link";
import { ArrowRight, Building2, FolderKanban, Search } from "lucide-react";
import { EmptyState } from "../../components/ui/primitives";
import { projectUrl } from "../../config/navigation";
import type { ProjectMembership, TenantMembership } from "../../services/auth-client";

export function groupWorkspaceProjects(companies: TenantMembership[], projects: ProjectMembership[], search = "", status = "all") {
  const query = search.trim().toLowerCase();
  return companies.flatMap(company => {
    const companyMatches = company.name.toLowerCase().includes(query);
    const matches = projects.filter(project => project.tenantId === company.id &&
      (status === "all" || project.status.toLowerCase() === status.toLowerCase()) &&
      (companyMatches || `${project.name} ${project.description ?? ""}`.toLowerCase().includes(query)));
    return (companyMatches || matches.length > 0) && (status === "all" || matches.length > 0)
      ? [{ company, projects: matches }] : [];
  });
}

export function WorkspaceDirectory({ companies, projects, selectedCompanyId, onSelectCompany }: {
  companies: TenantMembership[];
  projects: ProjectMembership[];
  selectedCompanyId?: string;
  onSelectCompany: (id: string) => void;
}) {
  const [search, setSearch] = useState("");
  const [status, setStatus] = useState("all");
  const groups = groupWorkspaceProjects(companies, projects, search, status);
  const statuses = [...new Set(projects.filter(project => companies.some(company => company.id === project.tenantId)).map(project => project.status))].sort();
  return <section className="panel settings-panel" aria-label="Company and project directory">
    <div className="panel-title"><div><h2>Company and project directory</h2><p>Companies and projects returned for your current workspace.</p></div></div>
    {!companies.length ? <EmptyState title="No companies in this session" detail="Company and project details will appear when available to your account." /> : <>
      <div className="table-toolbar">
        <label className="input-icon role-search"><Search size={16} aria-hidden="true"/><input type="search" aria-label="Search companies and projects" placeholder="Search companies or projects" value={search} onChange={event => setSearch(event.target.value)} /></label>
        <label>Project status <select aria-label="Filter project status" value={status} onChange={event => setStatus(event.target.value)}><option value="all">All statuses</option>{statuses.map(value => <option key={value} value={value}>{value}</option>)}</select></label>
      </div>
      {!groups.length ? <EmptyState title="No matching companies or projects" detail="Try a different search or status." /> : groups.map(({ company, projects: rows }) =>
        <section key={company.id} className="panel role-platform-panel" aria-label={company.name}>
          <div className="panel-title"><div><h3><Building2 size={17} aria-hidden="true"/> {company.name}</h3><p>Company status: {company.status} · Membership: {company.membershipStatus}</p></div>
            <button type="button" className="plain-control" disabled={selectedCompanyId === company.id} onClick={() => onSelectCompany(company.id)}>{selectedCompanyId === company.id ? "Selected company" : "Select company"}</button>
          </div>
          {rows.length ? rows.map(project => <Link key={project.id} className="project-list-row" href={projectUrl(project.id)} onClick={() => onSelectCompany(company.id)}>
            <span className="tile-icon"><FolderKanban size={19}/></span><span className="row-grow"><strong>{project.name}</strong><small>{project.description || "No description recorded"}</small></span><span className="badge badge-blue">{project.status}</span><ArrowRight size={15}/>
          </Link>) : <EmptyState title="No projects available" detail="No projects were returned for this company and filter." />}
        </section>)}
    </>}
    <p className="role-access-footnote">Company and project editing and creation are unavailable until a supported management API is provided.</p>
  </section>;
}
