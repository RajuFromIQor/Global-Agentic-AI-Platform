"use client";
import { useState } from "react";
import Link from "next/link";
import { Send, Bot, UserRound, MessageSquare, Activity } from "lucide-react";
import type { Project } from "../../types/domain";
import { useDemo } from "../../services/demo-context";
import { addAudit, makeId } from "../../services/demo-service";
import { projectUrl } from "../../config/navigation";
import { Button, EmptyState, PageHeader } from "../../components/ui/primitives";
export function SessionWorkspace({project,sessionId}:{project:Project;sessionId?:string}) {
 const demo=useDemo();const [draft,setDraft]=useState("");
 const sessions=demo.data.resources.filter(r=>r.projectId===project.id&&r.companyId===project.companyId&&r.kind==="sessions");
 const session=sessions.find(s=>s.id===sessionId);
 const messages=demo.data.messages.filter(m=>m.projectId===project.id&&m.sessionId===session?.id);
 function send() {
  const text=draft.trim(); if(!text||!session)return;
  demo.update(d=>addAudit({...d,messages:[...d.messages,
   {id:makeId(),projectId:project.id,sessionId:session.id,author:"user",text},
   {id:makeId(),projectId:project.id,sessionId:session.id,author:"agent",text:"Demo response: Your request has been recorded locally. No AI model or workflow was invoked."}
  ]},project,"Submitted demo session message"));
  setDraft("");demo.notify("Demo response added");
 }
 return <><PageHeader eyebrow="PROJECT WORKSPACE" title="Session workspace" subtitle={project.name+" · Simulated conversation"} />
 <div className="chat-layout"><section className="panel chat-list"><h2>Sessions</h2>{sessions.map(s=><Link key={s.id} className={"session-link "+(s.id===sessionId?"selected":"")} href={projectUrl(project.id,"sessions/"+s.id)}><MessageSquare size={17}/>{s.name}</Link>)}<Link className="text-link" href={projectUrl(project.id,"sessions")}>All sessions</Link></section>
 <section className="panel chat-panel">{session?<><div className="panel-title"><div><h2>{session.name}</h2><p>Local demo chat</p></div><Link className="text-link" href={projectUrl(project.id,"runs")}><Activity size={15}/> Runs</Link></div>
 <div className="message-list" aria-live="polite">{messages.length?messages.map(m=><div className="message" key={m.id}><span className={"message-avatar "+(m.author==="agent"?"agent":"")}>{m.author==="agent"?<Bot size={18}/>:<UserRound size={18}/>}</span><div><strong>{m.author==="agent"?"Demo agent":"You"}</strong><p>{m.text}</p></div></div>):<EmptyState title="Start a conversation" detail="Send a local demonstration message."/>}</div>
 <form className="composer" onSubmit={e=>{e.preventDefault();send();}}><label className="sr-only" htmlFor="message">Message</label><textarea id="message" rows={3} value={draft} onChange={e=>setDraft(e.target.value)} placeholder="Describe the work you want to review…"/><div><small>Simulated responses only</small><Button type="submit" disabled={!draft.trim()}><Send size={16}/> Send</Button></div></form></>:<EmptyState title="Session unavailable" detail="Choose a session from this project."/>}</section></div></>;
}
