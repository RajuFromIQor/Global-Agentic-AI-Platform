"use client";
import { useCallback, useState } from "react";
import Link from "next/link";
import { useRouter } from "next/navigation";
import { useQuery } from "@tanstack/react-query";
import { Plus, Pencil, Trash2, Check, X, RotateCcw, Square, ArrowRight } from "lucide-react";
import type { Project, Resource, ResourceKind, Status } from "../../types/domain";
import { useDemo } from "../../services/demo-context";
import { addAudit, makeId, scopedResources, upsertResource } from "../../services/demo-service";
import { resourceConfig } from "../../config/resource-config";
import { projectUrl } from "../../config/navigation";
import { Badge, Button, EmptyState, Modal, PageHeader } from "../../components/ui/primitives";
import { ResourceTable } from "../../components/ui/data-table";
import { ResourceForm } from "./resource-form";
export function ResourcePage({project,kind,global=false,selectedId}:{project?:Project;kind:ResourceKind;global?:boolean;selectedId?:string}) {
 const demo=useDemo();const router=useRouter();const config=resourceConfig[kind];
 const [selected,setSelected]=useState<Resource|null>(null);const [editing,setEditing]=useState<Resource|"new"|null>(null);
 const [confirm,setConfirm]=useState<"delete"|"approve"|"reject"|"retry"|"cancel"|null>(null);const [comment,setComment]=useState("");
 const {data:rows=[]}=useQuery({queryKey:["resources",demo.companyId,project?.id,kind,demo.data.resources],queryFn:async()=>scopedResources(demo.data,demo.companyId,global?undefined:project?.id,kind),enabled:demo.ready});
 const open=useCallback((r:Resource)=>{
   if(project && (kind==="sessions"||kind==="runs")) router.push(projectUrl(project.id,kind+"/"+r.id));
   else setSelected(r);
 },[project,kind,router]);
 const current=selectedId?rows.find(r=>r.id===selectedId):selected?rows.find(r=>r.id===selected.id):undefined;
 const close=()=>{setSelected(null);setComment("");if(selectedId&&project)router.push(projectUrl(project.id,kind));};
 const createSession=()=>{
   if(!project)return;const id=makeId();
   demo.update(d=>addAudit({...d,resources:[{id,companyId:project.companyId,projectId:project.id,kind:"sessions",name:"New session "+(rows.length+1),description:"Local demo conversation.",status:"Active",updated:new Date().toISOString(),fields:{creator:"Demo Administrator"}},...d.resources]},project,"Created demo session"));
   router.push(projectUrl(project.id,"sessions/"+id));demo.notify("Demo session created");
 };
 function execute() {
   if(!current||!project||!confirm)return;
   const action=confirm;
   demo.update(d=>{
    if(action==="delete")return addAudit({...d,resources:d.resources.filter(r=>r.id!==current.id)},project,"Deleted "+current.name);
    const status: Status=action==="approve"?"Approved":action==="reject"?"Rejected":action==="retry"?"Queued":"Cancelled";
    const resources=d.resources.map<Resource>(r=>r.id===current.id?{...r,status,updated:new Date().toISOString(),fields:{...r.fields,...(comment?{reviewComment:comment}:{})}}:
      kind==="approvals"&&r.companyId===project.companyId&&r.projectId===project.id&&r.kind==="runs"&&r.id===current.fields.runId&&r.status==="Awaiting Approval"?{...r,status:action==="approve"?"Completed":"Failed"}:r);
    return addAudit({...d,resources},project,"Demo "+action+": "+current.name);
   });
   setConfirm(null);close();demo.notify("Local demo action recorded");
 }
 return <><PageHeader eyebrow={global?"COMPANY WORKSPACE":"PROJECT WORKSPACE"} title={global?"Global Activity":config.title} subtitle={global?"Activity across projects in the selected company.":config.description}
 actions={!global&&config.editable?<Button onClick={()=>setEditing("new")}><Plus size={17}/> Add {config.singular}</Button>:kind==="sessions"?<Button onClick={createSession}><Plus size={17}/> New session</Button>:undefined}/>
 <section className="panel"><ResourceTable rows={rows} onOpen={open}/></section>
 {selectedId&&!current&&demo.ready&&<p className="notice">This record is unavailable in the selected project.</p>}
 {current&&!confirm&&!editing&&<Modal title={current.name} description={current.description} onClose={close}>
 <div className="modal-body"><Badge status={current.status}/><div className="review-list">{Object.entries(current.fields).map(([k,v])=><div key={k}><span>{k}</span><strong>{v}</strong></div>)}</div>
 {kind==="workflows"&&<div className="workflow-preview">{current.fields.definition||"No definition provided"}</div>}
 {kind==="approvals"&&current.status==="Pending"&&<label className="field"><span>Review comment</span><textarea value={comment} onChange={e=>setComment(e.target.value)} rows={3}/></label>}
 {kind==="runs"&&<p className="muted">Execution details are simulated. No worker is connected.</p>}
 </div><div className="modal-actions">
 {config.editable&&!global&&<><Button variant="secondary" onClick={()=>{setEditing(current);setSelected(null);}}><Pencil size={15}/> Edit</Button><Button variant="danger" onClick={()=>setConfirm("delete")}><Trash2 size={15}/> Delete</Button></>}
 {kind==="approvals"&&current.status==="Pending"&&<><Button variant="danger" onClick={()=>setConfirm("reject")}><X size={15}/> Reject</Button><Button onClick={()=>setConfirm("approve")}><Check size={15}/> Approve</Button></>}
 {kind==="runs"&&current.status==="Failed"&&<Button onClick={()=>setConfirm("retry")}><RotateCcw size={15}/> Retry demo</Button>}
 {kind==="runs"&&current.status==="Running"&&<Button variant="secondary" onClick={()=>setConfirm("cancel")}><Square size={15}/> Stop demo</Button>}
 <Button variant="secondary" onClick={close}>Close</Button></div></Modal>}
 {editing&&project&&<Modal title={(editing==="new"?"Add ":"Edit ")+config.singular} description="Changes remain in this local demonstration." onClose={()=>setEditing(null)}><ResourceForm kind={kind} initial={editing==="new"?undefined:editing} onCancel={()=>setEditing(null)} onSave={v=>{demo.update(d=>upsertResource(d,project,kind,v,editing==="new"?undefined:editing.id));setEditing(null);setSelected(null);demo.notify("Demo record saved");}}/></Modal>}
 {confirm&&<Modal title={"Confirm demo "+confirm+"?"} description="This affects local demonstration data only." onClose={()=>setConfirm(null)}><div className="modal-actions"><Button variant="secondary" onClick={()=>setConfirm(null)}>Cancel</Button><Button variant={confirm==="delete"||confirm==="reject"?"danger":"primary"} onClick={execute}>Confirm</Button></div></Modal>}
 </>;
}
