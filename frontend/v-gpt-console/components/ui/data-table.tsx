"use client";
import { useMemo, useState } from "react";
import { flexRender, getCoreRowModel, getSortedRowModel, useReactTable, type ColumnDef, type SortingState } from "@tanstack/react-table";
import { Search, ArrowUpDown } from "lucide-react";
import type { Resource } from "../../types/domain";
import { filterRows } from "../../services/demo-service";
import { Badge, EmptyState } from "./primitives";
export function ResourceTable({rows,onOpen}:{rows:Resource[];onOpen:(row:Resource)=>void}) {
 const [query,setQuery]=useState(""); const [status,setStatus]=useState("All"); const [sorting,setSorting]=useState<SortingState>([{id:"name",desc:false}]);
 const filtered=useMemo(()=>filterRows(rows,query,true).filter(r=>status==="All"||r.status===status),[rows,query,status]);
 const columns=useMemo<ColumnDef<Resource>[]>(()=>[
  {accessorKey:"name",header:"Name",cell:({row})=><button className="table-title-button" onClick={()=>onOpen(row.original)}><strong>{row.original.name}</strong><small>{row.original.description}</small></button>},
  {accessorKey:"status",header:"Status",cell:({row})=><Badge status={row.original.status}/>},
  {accessorKey:"updated",header:"Last updated",cell:({row})=><span className="muted">{row.original.updated.slice(0,10)}</span>},
  {id:"action",header:"",enableSorting:false,cell:({row})=><button className="text-link" onClick={()=>onOpen(row.original)}>View</button>}
 ],[onOpen]);
 const table=useReactTable({data:filtered,columns,state:{sorting},onSortingChange:setSorting,getCoreRowModel:getCoreRowModel(),getSortedRowModel:getSortedRowModel()});
 return <><div className="table-toolbar"><div className="input-icon"><Search size={17}/><input aria-label="Search records" placeholder="Search records…" value={query} onChange={e=>setQuery(e.target.value)}/></div>
 <select aria-label="Filter status" value={status} onChange={e=>setStatus(e.target.value)}><option>All</option>{Array.from(new Set(rows.map(r=>r.status))).map(s=><option key={s}>{s}</option>)}</select></div>
 {filtered.length ? <div className="table-scroll"><table><thead>{table.getHeaderGroups().map(g=><tr key={g.id}>{g.headers.map(h=><th key={h.id} scope="col">{h.column.getCanSort()?<button className="sort-btn" onClick={h.column.getToggleSortingHandler()}>{flexRender(h.column.columnDef.header,h.getContext())}<ArrowUpDown size={13}/></button>:flexRender(h.column.columnDef.header,h.getContext())}</th>)}</tr>)}</thead><tbody>{table.getRowModel().rows.map(row=><tr key={row.id}>{row.getVisibleCells().map(c=><td key={c.id}>{flexRender(c.column.columnDef.cell,c.getContext())}</td>)}</tr>)}</tbody></table></div>:<EmptyState title={rows.length?"No matching records":"No records yet"} detail={rows.length?"Change your search or status filter.":"This demo workspace has no records in this area."}/>}</>;
}
