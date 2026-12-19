"use client";
import { useState } from "react";
import Link from "next/link";
import { useRouter } from "next/navigation";
import { Plus, FolderKanban, Search, ArrowRight, Pencil, Copy, Archive, Trash2 } from "lucide-react";
import { useDemo } from "../../services/demo-context";
import { addAudit, filterRows, makeId } from "../../services/demo-service";
import { projectUrl } from "../../config/navigation";
import { Badge, Button, EmptyState, Modal, PageHeader } from "../../components/ui/primitives";
import type { Project } from "../../types/domain";
import { ProjectForm } from "./project-form";
export function Projects() {
  const demo = useDemo(); const router = useRouter();
  const [query,setQuery] = useState(""); const [status,setStatus] = useState("All");
  const [ascending,setAscending] = useState(true);
  const [editing,setEditing] = useState<Project|null>(null);
  const [confirm,setConfirm] = useState<{ project: Project; action: "archive"|"delete"|"duplicate" }|null>(null);
  const rows=filterRows(demo.data.projects.filter(p=>p.companyId===demo.companyId && (status==="All" || p.status===status)),query,ascending);
  function execute() {
    if (!confirm) return; const {project,action}=confirm;
    demo.update(data => {
      if (action==="duplicate") {
        const copy: Project={...project,id:makeId(),name:project.name+" (copy)",status:"Draft"};
        return addAudit({...data,projects:[...data.projects,copy]},copy,"Duplicated project configuration");
      }
      if (action==="archive") return addAudit({...data,projects:data.projects.map(p=>p.id===project.id?{...p,status:"Archived"}:p)},project,"Archived project");
      const ids=new Set(data.resources.filter(r=>r.projectId===project.id).map(r=>r.id));
      return {...data,projects:data.projects.filter(p=>p.id!==project.id),resources:data.resources.filter(r=>r.projectId!==project.id),messages:data.messages.filter(m=>m.projectId!==project.id && !ids.has(m.sessionId))};
    });
    demo.notify("Demo project "+(action==="duplicate"?"duplicated":action==="archive"?"archived":"deleted"));setConfirm(null);
  }
  return <><PageHeader eyebrow="COMPANY WORKSPACE" title="Projects" subtitle={"Manage projects for "+demo.company.name+"."} actions={<Link href="/projects/new" className="btn btn-primary"><Plus size={17}/> Create project</Link>}/>
  <section className="panel"><div className="table-toolbar"><div className="input-icon"><Search size={17}/><input aria-label="Search projects" placeholder="Search projects…" value={query} onChange={e=>setQuery(e.target.value)}/></div>
  <select aria-label="Filter project status" value={status} onChange={e=>setStatus(e.target.value)}><option>All</option><option>Active</option><option>Draft</option><option>Archived</option></select>
  <button className="plain-control" onClick={()=>setAscending(!ascending)}>Name {ascending?"↑":"↓"}</button></div>
  {rows.length ? <div className="table-scroll"><table><thead><tr><th>Project</th><th>Stack</th><th>Status</th><th>Actions</th></tr></thead><tbody>{rows.map(p=><tr key={p.id}><td><Link className="table-name" href={projectUrl(p.id)}><span className="tile-icon"><FolderKanban size={19}/></span><span><strong>{p.name}</strong><small>{p.type}</small></span></Link></td><td>{p.frontend} / {p.backend}</td><td><Badge status={p.status}/></td><td><div className="inline-actions"><button aria-label={"Edit "+p.name} onClick={()=>setEditing(p)}><Pencil size={16}/></button><button aria-label={"Duplicate "+p.name} onClick={()=>setConfirm({project:p,action:"duplicate"})}><Copy size={16}/></button><button aria-label={"Archive "+p.name} onClick={()=>setConfirm({project:p,action:"archive"})}><Archive size={16}/></button><button aria-label={"Delete "+p.name} onClick={()=>setConfirm({project:p,action:"delete"})}><Trash2 size={16}/></button><button aria-label={"Open "+p.name} onClick={()=>router.push(projectUrl(p.id))}><ArrowRight size={16}/></button></div></td></tr>)}</tbody></table></div>:<EmptyState/>}</section>
  {editing && <Modal title="Edit project" description="Changes are saved to this local demo." onClose={()=>setEditing(null)}><ProjectForm initial={editing} onCancel={()=>setEditing(null)} onSave={values=>{demo.update(data=>addAudit({...data,projects:data.projects.map(p=>p.id===editing.id?{...p,...values}:p)},editing,"Updated project"));setEditing(null);demo.notify("Demo project updated");}}/></Modal>}
  {confirm && <Modal title={confirm.action[0].toUpperCase()+confirm.action.slice(1)+" project?"} description={confirm.action==="delete"?"This removes the project and its local demo records.":confirm.action==="duplicate"?"Copy the project configuration without private resources.":"Mark the project as archived in the demo."} onClose={()=>setConfirm(null)}><div className="modal-actions"><Button variant="secondary" onClick={()=>setConfirm(null)}>Cancel</Button><Button variant={confirm.action==="delete"?"danger":"primary"} onClick={execute}>Confirm</Button></div></Modal>}</>;
}
