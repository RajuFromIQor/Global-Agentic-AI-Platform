"use client";
import Link from "next/link";
import { Play, CheckCircle2, Box, MessagesSquare, Rocket, Settings, ArrowRight, Bot, FolderKanban, Activity, ClipboardCheck, FileText, Plus, Sparkles, Workflow, ShieldCheck, Clock3, ChevronRight } from "lucide-react";
import { useDemo } from "../../services/demo-context";
import { projectUrl } from "../../config/navigation";
import { Badge, EmptyState, PageHeader } from "../../components/ui/primitives";
export function Dashboard() {
  const { data, company, companyId, setCompanyId } = useDemo();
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
    <PageHeader eyebrow="COMPANY WORKSPACE" title="Dashboard" subtitle="A unified view of your projects and agent activity." actions={<button type="button" className="btn btn-secondary" disabled title="Project creation is unavailable in the current API"><Plus size={17}/> Create project</button>}/>
    <section className="welcome-banner">
      <div className="welcome-copy"><span className="banner-label"><Sparkles size={14}/> WORKSPACE OVERVIEW</span><h2>{company.name}</h2><p>Manage your projects, intelligent agents and governed workflows from one workspace.</p>
      <Link href="/projects" className="banner-link">Explore projects <ArrowRight size={16}/></Link></div>
      <div className="banner-art" aria-hidden="true"><svg viewBox="0 0 260 140" fill="none"><defs><linearGradient id="artline" x1="0" y1="0" x2="1" y2="1"><stop stopColor="#9b85f7"/><stop offset="1" stopColor="#5a77ef"/></linearGradient></defs><g stroke="url(#artline)" strokeWidth="1.6"><path d="M130 70L65 35 30 75 86 112 130 70 186 111 232 64 190 26 130 70 86 112M65 35L105 16 190 26M186 111L232 64"/></g><g fill="#fff" stroke="#9480ed" strokeWidth="2"><circle cx="65" cy="35" r="8"/><circle cx="30" cy="75" r="5"/><circle cx="86" cy="112" r="7"/><circle cx="186" cy="111" r="7"/><circle cx="232" cy="64" r="6"/><circle cx="190" cy="26" r="8"/><circle cx="105" cy="16" r="5"/></g><path d="M130 38l29 17v33l-29 17-29-17V55z" fill="#7358df" stroke="#fff" strokeWidth="3"/><path d="M130 48l20 12v23l-20 12-20-12V60z" fill="#a99af5"/><path d="M120 59h8l4 14 5-14h8l-10 23h-7z" fill="white"/></svg></div>
    </section>
    <section className="panel" aria-label="Company workspaces">
      <div className="panel-title"><div><h2>Company workspaces</h2><p>Companies available to your account</p></div><Link className="text-link" href="/projects">Browse directory <ArrowRight size={15}/></Link></div>
      {data.companies.length ? data.companies.map(item => <div className="simple-row" key={item.id}><div className="row-grow"><strong>{item.name}</strong><p>{data.projects.filter(project => project.companyId === item.id).length} projects</p></div><button type="button" className="plain-control" disabled={companyId === item.id} onClick={() => setCompanyId(item.id)}>{companyId === item.id ? "Selected" : "Select"}</button></div>) : <EmptyState title="No company workspaces" detail="Company access is required to view projects." />}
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

function NetworkGlobe() {
  const nodes = [[90,117], [158,60], [209,129], [265,75], [344,103], [389,48], [471,84], [514,22], [425,157], [297,180], [173,189]];
  return <svg aria-hidden="true" className="welcome-orbit" viewBox="0 0 540 210" fill="none">
    <defs>
      <radialGradient id="world-light" cx=".36" cy=".12" r=".88">
        <stop stopColor="#399eff"/><stop offset=".49" stopColor="#1446a4"/><stop offset="1" stopColor="#131f68"/>
      </radialGradient>
      <pattern id="world-dots" width="6" height="6" patternUnits="userSpaceOnUse"><circle cx="2" cy="2" r="1" fill="#b7eeff" opacity=".6"/></pattern>
      <clipPath id="world-edge"><circle cx="352" cy="170" r="143"/></clipPath>
    </defs>
    <circle cx="352" cy="170" r="143" fill="url(#world-light)" stroke="#89eaff" strokeWidth="2" style={{filter:"drop-shadow(0 0 12px #24caff)"}}/>
    <g clipPath="url(#world-edge)">
      <g stroke="#a8e8ff" strokeOpacity=".35" transform="rotate(-20 352 170)">
        {[32,69,102,130].map(r => <ellipse key={r} cx="352" cy="170" rx={r} ry="143"/>)}
        {[-120,-92,-58,-20,20,58,92].map(y => <path key={y} d={`M190 ${170+y} q162 ${y*-.35} 324 0`}/>)}
      </g>
      <path fill="url(#world-dots)" d="M210 99l43-41 39 2 11 24 36-16 3 18-26 17-11 33-32 8 2 19 27 17 27 7 35 23-44 51-35-61-30-20-21-38zM307 36l49-8 24 11-30 28-27-5zM353 97l28-32 71-18 51 54-25 31-11 43-17-16-9-28-24-5-5-22-25 10-6-12zM361 123l36-10 17 27 30 11-18 22-13 43-23-7-5-38-32-6-9-19z"/>
    </g>
    <g stroke="#8fddff">
      <path opacity=".45" d="M0 172L90 117 158 60 209 129 265 75 344 103 389 48 471 84 514 22 540 35M90 117l83 72 36-60 88 51 47-77 81 54 46-73 69 36M158 60l107 15 32 105 128-23 89-135M173 189l124-9"/>
      <path d="M40 205Q252 -57 425 157M173 189Q265 3 471 84M265 75Q384 7 540 116" opacity=".8"/>
    </g>
    {nodes.map(([x,y]) => <g key={x}><circle cx={x} cy={y} r="8" fill="#57eaff" opacity=".24"/><circle cx={x} cy={y} r="3" fill="white"/></g>)}
  </svg>;
}

const metrics = [
  { name: "Total Projects", icon: Box, tone: "blue" },
  { name: "Total Executions", icon: Play, tone: "violet" },
  { name: "Successful Runs", icon: CheckCircle2, tone: "green" },
  { name: "Avg. Execution Time", icon: Clock3, tone: "orange" },
];

const shortcuts = [
  { name: "Create Project", icon: Rocket, tone: "blue" },
  { name: "Start Chat", icon: MessagesSquare, tone: "violet" },
  { name: "Build Workflow", icon: Workflow, tone: "blue" },
  { name: "Upload Document", icon: FileText, tone: "violet" },
  { name: "Manage Agents", icon: Bot, tone: "green" },
  { name: "Configure Settings", icon: Settings, tone: "blue" },
];

export function WorkspaceTable({ activity = false }: { activity?: boolean }) {
  const headers = activity ? ["Time","Event","Company","Status"] : ["Project Name","Company","Environment","Status","Last Run"];
  return <div className="table-scroll"><table aria-label={activity ? "Global Activity" : "My Projects"}>
    <thead><tr>{headers.map(h => <th key={h} scope="col">{h}</th>)}</tr></thead>
    <tbody><tr><td colSpan={headers.length}>
      <div className="workspace-placeholder">
        {activity ? <Activity size={26}/> : <FolderKanban size={26}/>}
        <strong>{activity ? "No activity to display" : "No projects available"}</strong>
        <span>{activity ? "Activity appears here for companies you can access." : "Your projects will appear here once you have access."}</span>
      </div>
    </td></tr></tbody>
  </table></div>;
}

export function EmptyWorkspacePage({ activity }: { activity: boolean }) {
  return <>
    <PageHeader title={activity ? "Global Activity" : "My Projects"} subtitle="No company access. Ask a company administrator to add you as a member." actions={<Link className="btn btn-primary" href="/administration">Review roles and access <ArrowRight size={16}/></Link>}/>
    <section className="panel">
      <div className="panel-title"><h2>{activity ? "Activity log" : "Projects"}</h2>
        <button className="btn btn-secondary" disabled title="Company membership required">{activity ? "Filter activity" : "Create Project"}</button>
      </div>
      <WorkspaceTable activity={activity}/>
    </section>
  </>;
}

export function WelcomeDashboard({ displayName }: { displayName: string | null }) {
  const name = displayName?.trim();
  return <div className="welcome-home">
    <section className="welcome-hero" aria-labelledby="welcome-title">
      <NetworkGlobe/>
      <div>
        <h1 id="welcome-title">Welcome back{name ? ", " + name : ""}!</h1>
        <p>Signed in · No company access</p>
        <p>Ask a company administrator to add you to access projects.</p>
        <Link className="btn btn-primary" href="/administration">Review roles and access <ArrowRight size={16} aria-hidden="true"/></Link>
      </div>
    </section>
    <section className="home-stats" aria-label="Workspace metrics">
      {metrics.map(({ name: label, icon: Icon, tone }) => <div className="panel" key={label}>
        <span className={"welcome-icon " + tone}><Icon size={21}/></span>
        <div><h3>{label}</h3><strong aria-label="Unavailable">—</strong></div>
      </div>)}
    </section>
    <div className="home-main">
      <section className="panel">
        <div className="panel-title"><h2>My Projects</h2><Link className="text-link" href="/projects">View All Projects <ArrowRight size={15}/></Link></div>
        <WorkspaceTable/>
      </section>
      <section className="panel">
        <div className="panel-title"><h2>Execution Overview</h2><span>Last 30 days</span></div>
        <div className="execution-empty">
          <div className="run-ring"><strong>—</strong>Total Runs</div>
          <ul>{["Successful","Failed","Cancelled"].map(label => <li key={label}>{label}<span>—</span></li>)}</ul>
        </div>
      </section>
    </div>
    <div className="home-lower">
      <section className="panel">
        <div className="panel-title"><h2>Recent Activity</h2><Link className="text-link" href="/activity">View All <ArrowRight size={15}/></Link></div>
        <div className="workspace-placeholder"><Activity size={26}/><strong>No recent activity</strong><span>Project runs and approvals will appear here.</span></div>
      </section>
      <section className="panel">
        <div className="panel-title"><h2>Quick Actions</h2></div>
        <div className="home-actions">{shortcuts.map(({ name: label, icon: Icon, tone }) =>
          <button type="button" className={"welcome-icon " + tone} disabled title="Company and project access required" key={label}><Icon size={19}/>{label}</button>)}</div>
        <p>Company access is required. Project tools also need a selected project.</p>
      </section>
      <section className="panel">
        <div className="panel-title"><h2>System Health</h2></div>
        <ul className="home-health">{["Platform Services","AI Agents Runtime","Database Services","External Integrations"].map(label =>
          <li key={label}>{label}<span>Unavailable</span></li>)}</ul>
      </section>
    </div>
  </div>;
}
