"use client";
import Link from "next/link";
import { Bot, Activity, FileText, GitBranch, MessageSquare, Settings2, ArrowRight } from "lucide-react";
import type { Project, ResourceKind } from "../../types/domain";
import { useDemo } from "../../services/demo-context";
import { projectUrl } from "../../config/navigation";
import { Badge, PageHeader } from "../../components/ui/primitives";
export function ProjectOverview({project}:{project:Project}) {
 const {data}=useDemo();const count=(kind:ResourceKind)=>data.resources.filter(r=>r.projectId===project.id && r.kind===kind).length;
 const cards=[{label:"Agents",kind:"agents" as const,icon:Bot,path:"agents"},{label:"Runs",kind:"runs" as const,icon:Activity,path:"runs"},{label:"Documents",kind:"documents" as const,icon:FileText,path:"knowledge/documents"},{label:"Repositories",kind:"repositories" as const,icon:GitBranch,path:"knowledge/repositories"}];
 return <><PageHeader eyebrow="PROJECT WORKSPACE" title={project.name} subtitle={project.description} actions={<Link className="btn btn-primary" href={projectUrl(project.id,"sessions")}><MessageSquare size={16}/> Open sessions</Link>}/>
 <section className="panel profile-panel"><div className="panel-title"><div><h2>Project profile</h2><p>Configuration and environment</p></div><Badge status={project.status}/></div>
 <div className="profile-grid">{[["Project type",project.type],["Frontend",project.frontend],["Backend",project.backend],["Database",project.database],["Cloud",project.cloud],["Runtime",project.runtime]].map(([k,v])=><div key={k}><small>{k}</small><strong>{v}</strong></div>)}</div>
 <Link className="text-link" href={projectUrl(project.id,"settings/general")}><Settings2 size={15}/> Edit settings</Link></section>
 <div className="metrics-grid">{cards.map(c=><Link className="metric-card" href={projectUrl(project.id,c.path)} key={c.kind}><div className="metric-icon violet"><c.icon size={20}/></div><div className="metric-label">{c.label}</div><div className="metric-value">{count(c.kind)}</div><span className="text-link">View <ArrowRight size={14}/></span></Link>)}</div>
 <section className="panel"><div className="panel-title"><div><h2>Workspace shortcuts</h2><p>Continue in the selected project</p></div></div><div className="shortcut-grid">{cards.map(c=><Link className="shortcut" href={projectUrl(project.id,c.path)} key={c.kind}><c.icon size={18}/>{c.label}<ArrowRight size={15}/></Link>)}</div></section></>;
}
