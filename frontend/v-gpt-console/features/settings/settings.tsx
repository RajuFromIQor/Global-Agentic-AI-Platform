"use client";

import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { z } from "zod";
import Link from "next/link";
import type { Project } from "../../types/domain";
import { useDemo } from "../../services/demo-context";
import { addAudit } from "../../services/demo-service";
import { projectUrl } from "../../config/navigation";
import { Button, PageHeader } from "../../components/ui/primitives";


import { RoleManagement } from "./role-management";
const settingsSchema=z.object({value:z.string().min(1,"A value is required"),secondary:z.string(),budget:z.string(),timeout:z.string()});
type SettingsValues=z.infer<typeof settingsSchema>;
export function SettingsPage({project,section}:{project:Project;section:string}) {
 const demo=useDemo();
 const labels:Record<string,string>={general:"General Settings",ai:"AI Settings",runtime:"Runtime Settings",policies:"Policies"};

 const settings=project.settings??{};
 const form=useForm<SettingsValues>({resolver:zodResolver(settingsSchema),defaultValues:{
  value:settings[section+"-value"]??(section==="policies"?"Suggest":section==="ai"?"Not configured":"Default"),
  secondary:settings[section+"-secondary"]??"",budget:settings[section+"-budget"]??"",timeout:settings[section+"-timeout"]??""
 }});
 const save=(v:SettingsValues)=>{demo.update(d=>addAudit({...d,projects:d.projects.map(p=>p.id===project.id?{...p,settings:{...p.settings,[section+"-value"]:v.value,[section+"-secondary"]:v.secondary,[section+"-budget"]:v.budget,[section+"-timeout"]:v.timeout}}:p)},project,"Updated demo "+section+" settings"));form.reset(v);demo.notify("Demo settings saved");};
 if(!labels[section])return <p className="notice error">Settings section unavailable.</p>;
 return <><PageHeader eyebrow="PROJECT CONFIGURATION" title={labels[section]} subtitle={"Manage the local configuration for "+project.name+"."}/>
 <div className="settings-tabs">{Object.entries(labels).map(([k,v])=><Link key={k} className={section===k?"selected":""} href={projectUrl(project.id,"settings/"+k)}>{v}</Link>)}</div>
 {section==="general"?<section className="panel profile-panel"><div className="panel-title"><div><h2>Project profile</h2><p>Stack and execution environment</p></div><button type="button" className="btn btn-secondary" disabled title="Project editing is unavailable in the current API">Edit profile</button></div><div className="profile-grid">{[["Name",project.name],["Type",project.type],["Frontend",project.frontend],["Backend",project.backend],["Database",project.database],["Cloud",project.cloud],["Runtime",project.runtime]].map(([k,v])=><div key={k}><small>{k}</small><strong>{v}</strong></div>)}</div></section>:
 <section className="panel settings-panel"><h2>{labels[section]}</h2><p className="muted">Local demonstration settings. Changes do not affect real infrastructure.</p>
 <form onSubmit={form.handleSubmit(save)}><div className="form-grid">
 <label className="field"><span>{section==="policies"?"Execution mode":section==="ai"?"Model reference":"Runtime profile"}</span>{section==="policies"?<select {...form.register("value")}><option>Read</option><option>Suggest</option><option>Apply</option></select>:<input {...form.register("value")}/>}<small className="field-error">{form.formState.errors.value?.message}</small></label>
 <label className="field"><span>{section==="policies"?"Allowed work types":"Configuration reference"}</span><input {...form.register("secondary")}/></label>
 <label className="field"><span>Budget reference</span><input {...form.register("budget")}/></label>
 <label className="field"><span>Timeout reference</span><input {...form.register("timeout")}/></label>
 </div><p className="notice">Apply remains subject to authorization and approval. No real model or runtime is connected.</p><div className="wizard-actions"><Button variant="secondary" onClick={()=>form.reset()}>Reset</Button><Button type="submit">Save demo settings</Button></div></form></section>}
</>;
}
export function Administration() {
 return <RoleManagement/>;
}
