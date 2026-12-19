"use client";
import { useState } from "react";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { useRouter } from "next/navigation";
import { ArrowLeft, ArrowRight, Check } from "lucide-react";
import { useDemo } from "../../services/demo-context";
import { addAudit, makeId } from "../../services/demo-service";
import { projectUrl } from "../../config/navigation";
import { Button, PageHeader } from "../../components/ui/primitives";
import { ProjectFields, projectSchema, type ProjectValues } from "./project-form";
import type { Project, Resource } from "../../types/domain";
const steps=["Identity","Seed","Repositories & knowledge","Initial agents","Review"];
export function ProjectWizard() {
 const demo=useDemo();const router=useRouter();const [step,setStep]=useState(0);
 const [seed,setSeed]=useState("Empty Project");const [sources,setSources]=useState(false);const [repository,setRepository]=useState(false);const [agents,setAgents]=useState<string[]>([]);
 const form=useForm<ProjectValues>({resolver:zodResolver(projectSchema),defaultValues:{name:"",description:"",type:"Other",frontend:demo.company.defaultFrontend,backend:demo.company.defaultBackend,database:"PostgreSQL",cloud:"Unselected",runtime:"Container"}});
 const next=async()=>{if(step===0 && !(await form.trigger()))return;setStep(s=>Math.min(s+1,4));};
 const create=(values:ProjectValues)=>{
  const p:Project={...values,id:makeId(),companyId:demo.companyId,status:"Active"};
  demo.update(data=>{
   const templates=data.resources.filter(r=>r.companyId===demo.companyId && r.kind==="agents" && agents.includes(r.name));
   const copied:Resource[]=templates.map(r=>({...r,id:makeId(),projectId:p.id,updated:new Date().toISOString()}));
   if(sources) copied.push({id:makeId(),companyId:p.companyId,projectId:p.id,kind:"documents",name:"Project requirements",description:"Demo seed source",status:"Indexed",updated:new Date().toISOString(),fields:{type:"Specification"}});
   if(repository) copied.push({id:makeId(),companyId:p.companyId,projectId:p.id,kind:"repositories",name:"Demo project repository",description:"Local demonstration reference only.",status:"Connected",updated:new Date().toISOString(),fields:{provider:"Demo repository",branch:"main",credential:"Demo reference"}});
   return addAudit({...data,projects:[...data.projects,p],resources:[...copied,...data.resources]},p,"Created demo project · "+seed);
  });
  demo.notify("Demo project created");router.push(projectUrl(p.id));
 };
 return <><PageHeader eyebrow="PROJECT ONBOARDING" title="Create project" subtitle={"Set up a project in "+demo.company.name+"."}/>
 <section className="panel wizard"><div className="stepper">{steps.map((s,i)=><div key={s} className={"step "+(i===step?"current":i<step?"done":"")}><span>{i<step?<Check size={15}/>:i+1}</span><small>{s}</small></div>)}</div>
 <form onSubmit={form.handleSubmit(create)}><div className="wizard-content"><h2>{steps[step]}</h2><p className="muted">Step {step+1} of {steps.length} · Local demonstration</p>
 {step===0 && <ProjectFields form={form} keys={["name","description","type","frontend","backend","database","cloud","runtime"]}/>}
 {step===1 && <div className="field"><span>Baseline selection</span><select value={seed} onChange={e=>setSeed(e.target.value)}>{["Empty Project","Baseline Engineering","Base Image Seed V1"].map(s=><option key={s}>{s}</option>)}</select><small>Seed selection is recorded as demo metadata only.</small></div>}
 {step===2 && <><label className="check-row"><input type="checkbox" checked={repository} onChange={e=>setRepository(e.target.checked)}/> Add demonstration repository reference</label><label className="check-row"><input type="checkbox" checked={sources} onChange={e=>setSources(e.target.checked)}/> Add demonstration requirements document</label></>}
 {step===3 && ["Requirements Analyst","Architecture Agent","Frontend Engineer","Quality Reviewer"].map(a=><label className="check-row" key={a}><input type="checkbox" checked={agents.includes(a)} onChange={e=>setAgents(e.target.checked?[...agents,a]:agents.filter(x=>x!==a))}/> {a}</label>)}
 {step===4 && <div className="review-list">{Object.entries(form.getValues()).map(([k,v])=><div key={k}><span>{k}</span><strong>{v}</strong></div>)}<div><span>Seed</span><strong>{seed}</strong></div><div><span>Agents</span><strong>{agents.join(", ")||"None"}</strong></div><div><span>Repository</span><strong>{repository?"Demo reference":"None"}</strong></div><div><span>Knowledge</span><strong>{sources?"Demo requirements":"None"}</strong></div></div>}
 </div><div className="wizard-actions"><Button variant="secondary" disabled={step===0} onClick={()=>setStep(s=>s-1)}><ArrowLeft size={16}/> Back</Button>{step<4?<Button onClick={next}>Next <ArrowRight size={16}/></Button>:<Button type="submit">Create demo project <Check size={16}/></Button>}</div></form></section></>;
}
