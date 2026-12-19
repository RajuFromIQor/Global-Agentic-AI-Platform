"use client";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import type { z } from "zod";
import { resourceSchema as schema } from "../../schemas/forms";
import type { Resource, ResourceKind, Status } from "../../types/domain";
import { resourceConfig } from "../../config/resource-config";
import { Button } from "../../components/ui/primitives";
type Values=z.infer<typeof schema>;
export function ResourceForm({kind,initial,onSave,onCancel}:{kind:ResourceKind;initial?:Resource;onSave:(v:{name:string;description:string;status:Status;fields:Record<string,string>})=>void;onCancel:()=>void}) {
 const config=resourceConfig[kind];
 const form=useForm<Values>({resolver:zodResolver(schema),defaultValues:{name:initial?.name??"",description:initial?.description??"",status:initial?.status??config.initial,fields:initial?.fields??Object.fromEntries(config.fields.map(f=>[f.key,""]))}});
 return <form onSubmit={form.handleSubmit(v=>onSave({...v,status:v.status as Status}))}><div className="modal-body form-grid">
 <label className="field full-field"><span>Name</span><input {...form.register("name")}/><small className="field-error">{form.formState.errors.name?.message}</small></label>
 <label className="field full-field"><span>Description</span><textarea rows={3} {...form.register("description")}/><small className="field-error">{form.formState.errors.description?.message}</small></label>
 {config.fields.map(f=><label className={"field "+(f.multiline?"full-field":"")} key={f.key}><span>{f.label}</span>{f.multiline?<textarea rows={4} {...form.register(`fields.${f.key}`)}/>:<input {...form.register(`fields.${f.key}`)}/>}</label>)}
 <label className="field"><span>Status</span><select {...form.register("status")}>{Array.from(new Set([initial?.status??config.initial,config.initial,"Draft","Active","Disabled"])).map(s=><option key={s}>{s}</option>)}</select></label>
 {kind==="credentials" && <p className="notice full-field">Enter a fictional reference name only. Never enter a real secret.</p>}
 </div><div className="modal-actions"><Button variant="secondary" onClick={onCancel}>Cancel</Button><Button type="submit">Save demo record</Button></div></form>;
}
