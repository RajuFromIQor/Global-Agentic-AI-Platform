"use client";
import Link from "next/link";
import { ArrowRight, Bot, FolderKanban, Activity, ClipboardCheck, FileText, Plus, Sparkles, Workflow, ShieldCheck, Clock3, ChevronRight } from "lucide-react";
import { useDemo } from "../../services/demo-context";
import { projectUrl } from "../../config/navigation";
import { Badge, EmptyState, PageHeader } from "../../components/ui/primitives";
export function Dashboard() {
  const { data, company, companyId } = useDemo();
  const projects = data.projects.filter(p => p.companyId === companyId);
  const resources = data.resources.filter(r => r.companyId === companyId);
  const runs = resources.filter(r => r.kind === "runs");
  const approvals = resources.filter(r => r.kind === "approvals" && r.status === "Pending");
  const metrics = [
    { label: "Projects", value: projects.length, icon: FolderKanban, tone: "violet", note: "Company workspace" },
    { label: "Active agents", value: resources.filter(r => r.kind === "agents" && r.status === "Healthy").length, icon: Bot, tone: "blue", note: "Healthy runtimes" },
    { label: "Active runs", value: runs.filter(r => ["Running","Queued","Awaiting Approval"].includes(r.status)).length, icon: Activity, tone: "cyan", note: "Current execution" },
    { label: "Pending approvals", value: approvals.length, icon: ClipboardCheck, tone: "amber", note: "Awaiting review" },
  ];
  return <>
    <PageHeader eyebrow="COMPANY WORKSPACE" title="Dashboard" subtitle="A unified view of your projects and agent activity." actions={<Link className="btn btn-primary" href="/projects/new"><Plus size={17}/> Create project</Link>}/>
    <section className="welcome-banner">
      <div className="welcome-copy"><span className="banner-label"><Sparkles size={14}/> WORKSPACE OVERVIEW</span><h2>{company.name}</h2><p>Manage your projects, intelligent agents and governed workflows from one workspace.</p>
      <Link href="/projects" className="banner-link">Explore projects <ArrowRight size={16}/></Link></div>
      <div className="banner-art" aria-hidden="true"><svg viewBox="0 0 260 140" fill="none"><defs><linearGradient id="artline" x1="0" y1="0" x2="1" y2="1"><stop stopColor="#9b85f7"/><stop offset="1" stopColor="#5a77ef"/></linearGradient></defs><g stroke="url(#artline)" strokeWidth="1.6"><path d="M130 70L65 35 30 75 86 112 130 70 186 111 232 64 190 26 130 70 86 112M65 35L105 16 190 26M186 111L232 64"/></g><g fill="#fff" stroke="#9480ed" strokeWidth="2"><circle cx="65" cy="35" r="8"/><circle cx="30" cy="75" r="5"/><circle cx="86" cy="112" r="7"/><circle cx="186" cy="111" r="7"/><circle cx="232" cy="64" r="6"/><circle cx="190" cy="26" r="8"/><circle cx="105" cy="16" r="5"/></g><path d="M130 38l29 17v33l-29 17-29-17V55z" fill="#7358df" stroke="#fff" strokeWidth="3"/><path d="M130 48l20 12v23l-20 12-20-12V60z" fill="#a99af5"/><path d="M120 59h8l4 14 5-14h8l-10 23h-7z" fill="white"/></svg></div>
    </section>
    <div className="metrics-grid">{metrics.map(m => <div className="metric-card" key={m.label}><div className={"metric-icon " + m.tone}><m.icon size={20}/></div><div className="metric-label">{m.label}</div><div className="metric-value">{m.value}</div><div className="metric-note">{m.note}</div></div>)}</div>
    <div className="dashboard-grid">
      <section className="panel"><div className="panel-title"><div><h2>Recent projects</h2><p>Projects in the selected company</p></div><Link className="text-link" href="/projects">View all <ArrowRight size={15}/></Link></div>
      {projects.length ? projects.map(p => <Link className="project-list-row" href={projectUrl(p.id)} key={p.id}><span className="tile-icon"><FolderKanban size={20}/></span><div className="row-grow"><strong>{p.name}</strong><p>{p.frontend} · {p.backend} · {p.cloud}</p></div><Badge status={p.status}/><ChevronRight size={16}/></Link>) : <EmptyState title="No projects yet" detail="Create a project to begin."/>}
      <div className="panel-title sub-title"><div><h2>Recent runs</h2><p>Latest execution activity</p></div><Clock3 size={18}/></div>
      {runs.length ? runs.slice(0,4).map(r => <Link key={r.id} className="simple-row" href={projectUrl(r.projectId,"runs/"+r.id)}><span className="small-icon"><Workflow size={17}/></span><div className="row-grow"><strong>{r.name}</strong><p>{r.fields.agent || "Demo agent"}</p></div><Badge status={r.status}/></Link>) : <EmptyState title="No runs" detail="Runs will appear after demo work is submitted."/>}
      </section>
      <div className="dashboard-side"><section className="panel"><div className="panel-title"><div><h2>Approval queue</h2><p>Protected actions awaiting review</p></div><ShieldCheck size={19}/></div>
      {approvals.length ? approvals.map(a => <Link className="approval-row" key={a.id} href={projectUrl(a.projectId,"approvals")}><span className="approval-icon"><ClipboardCheck size={17}/></span><div className="row-grow"><strong>{a.name}</strong><p>{a.fields.action}</p></div><ChevronRight size={16}/></Link>) : <EmptyState title="No pending reviews" detail="All demo approvals have been reviewed."/>}</section>
      <section className="panel"><div className="panel-title"><div><h2>Workspace health</h2><p>Demonstration indicators</p></div></div>
      <div className="health-row"><span className="small-icon"><Bot size={16}/></span><span className="row-grow">Agent runtimes</span><Badge status={resources.some(r=>r.kind==="agents")?"Healthy":"Unknown"}/></div>
      <div className="health-row"><span className="small-icon"><FileText size={16}/></span><span className="row-grow">Knowledge</span><Badge status={resources.some(r=>r.kind==="documents")?"Indexed":"Unknown"}/></div></section></div>
    </div>
  </>;
}
