"use client";
import { useForm } from "react-hook-form";
import type { z } from "zod";
import { projectSchema as schema } from "../../schemas/forms";
import { zodResolver } from "@hookform/resolvers/zod";
import { Button } from "../../components/ui/primitives";
import type { Project } from "../../types/domain";
export type ProjectValues=z.infer<typeof schema>;
export const projectSchema=schema;
export const choices:Record<string,string[]>={type:["Insurance","E-commerce","Healthcare","Banking","Other"],frontend:["React","Next.js","Angular","Other"],backend:[".NET","Node.js","Java","Other"],database:["PostgreSQL","SQL Server","MySQL","Other"],cloud:["Azure","AWS","Unselected"],runtime:["Container","Kubernetes","Other"]};
export function ProjectFields({form,keys}:{form:ReturnType<typeof useForm<ProjectValues>>;keys:(keyof ProjectValues)[]}) {
 const labels:Record<keyof ProjectValues,string>={name:"Project name",description:"Description",type:"Project type",frontend:"Frontend",backend:"Backend",database:"Database",cloud:"Cloud provider",runtime:"Runtime"};
 return <div className="form-grid">{keys.map(key=><label className={"field "+(key==="description"||key==="name"?"full-field":"")} key={key}><span>{labels[key]}</span>{choices[key]?<select {...form.register(key)}>{choices[key].map(v=><option key={v}>{v}</option>)}</select>:key==="description"?<textarea rows={3} {...form.register(key)}/>:<input {...form.register(key)}/>}<small className="field-error">{form.formState.errors[key]?.message}</small></label>)}</div>;
}
export function ProjectForm({initial,onSave,onCancel}:{initial:Project;onSave:(values:ProjectValues)=>void;onCancel:()=>void}) {
 const form=useForm<ProjectValues>({resolver:zodResolver(schema),defaultValues:initial});
 return <form onSubmit={form.handleSubmit(onSave)}><div className="modal-body"><ProjectFields form={form} keys={["name","description","type","frontend","backend","database","cloud","runtime"]}/></div><div className="modal-actions"><Button variant="secondary" onClick={onCancel}>Cancel</Button><Button type="submit">Save changes</Button></div></form>;
}
