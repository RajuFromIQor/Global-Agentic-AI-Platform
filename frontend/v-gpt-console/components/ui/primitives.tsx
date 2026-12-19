"use client";
import { useEffect, useRef, type ReactNode } from "react";
import { X, AlertCircle, Inbox, LoaderCircle } from "lucide-react";
import type { Status } from "../../types/domain";
import { Button } from "./button";
export { Button } from "./button";
export function Badge({ status }: { status: Status | string }) {
  const tone = ["Healthy","Active","Completed","Published","Indexed","Connected","Approved"].includes(status) ? "green" : ["Failed","Rejected","Disabled","Cancelled"].includes(status) ? "red" : ["Pending","Awaiting Approval","Queued"].includes(status) ? "amber" : status === "Running" ? "blue" : "gray";
  return <span className={"badge badge-" + tone}><span className="badge-dot" />{status}</span>;
}
export function Modal({ title, description, onClose, children }: { title: string; description?: string; onClose: () => void; children: ReactNode }) {
  const ref = useRef<HTMLDialogElement>(null);
  useEffect(() => { const dialog = ref.current; dialog?.showModal(); return () => { dialog?.close(); }; }, []);
  return <dialog ref={ref} className="modal" onCancel={onClose} aria-label={title} onClick={e => { if (e.target === e.currentTarget) onClose(); }}>
    <div className="modal-head"><div><h2>{title}</h2>{description && <p>{description}</p>}</div><Button variant="ghost" aria-label="Close dialog" onClick={onClose}><X size={18} /></Button></div>
    {children}
  </dialog>;
}
export function PageHeader({ title, subtitle, actions, eyebrow }: { title: string; subtitle: string; actions?: ReactNode; eyebrow?: string }) {
  return <div className="page-heading"><div>{eyebrow && <div className="eyebrow">{eyebrow}</div>}<h1>{title}</h1><p>{subtitle}</p></div>{actions && <div className="heading-actions">{actions}</div>}</div>;
}
export function EmptyState({ title = "No results found", detail = "Try changing your search or filters.", action }: { title?: string; detail?: string; action?: ReactNode }) {
  return <div className="empty-state"><Inbox size={28} /><h3>{title}</h3><p>{detail}</p>{action}</div>;
}
export function ErrorState({ message }: { message: string }) { return <div className="notice error" role="alert"><AlertCircle size={18} />{message}</div>; }
export function LoadingState() { return <div className="empty-state" role="status"><LoaderCircle className="spin" />Loading your workspace…</div>; }
export function DeniedState() { return <ErrorState message="This project is unavailable in the selected company. Switch company or return to Projects." />; }
