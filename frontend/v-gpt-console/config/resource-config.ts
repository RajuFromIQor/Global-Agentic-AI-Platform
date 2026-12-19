import type { ResourceKind, Status } from "../types/domain";
interface Field { key: string; label: string; multiline?: boolean; }
interface Config { title: string; singular: string; description: string; fields: Field[]; initial: Status; editable: boolean; }
export const resourceConfig: Record<ResourceKind,Config> = {
 agents:{title:"Agents",singular:"agent",description:"Configure project agents and inspect runtime health.",fields:[{key:"role",label:"Role"},{key:"executor",label:"Executor"},{key:"workTypes",label:"Work types"}],initial:"Draft",editable:true},
 workflows:{title:"Workflows",singular:"workflow",description:"Review versioned agent handoffs and workflow definitions.",fields:[{key:"version",label:"Version"},{key:"definition",label:"Workflow definition",multiline:true}],initial:"Draft",editable:true},
 documents:{title:"Documents",singular:"document",description:"Manage project knowledge and indexing status.",fields:[{key:"type",label:"Document type"},{key:"version",label:"Version"}],initial:"Draft",editable:true},
 repositories:{title:"Repositories",singular:"repository",description:"Manage authorized source repository references.",fields:[{key:"provider",label:"Provider"},{key:"branch",label:"Default branch"},{key:"credential",label:"Demo credential reference"}],initial:"Draft",editable:true},
 playbooks:{title:"Playbooks",singular:"playbook",description:"Manage versioned task instructions and context.",fields:[{key:"version",label:"Version"},{key:"role",label:"Role"},{key:"template",label:"Prompt template",multiline:true}],initial:"Draft",editable:true},
 skills:{title:"Skills",singular:"skill",description:"Manage reusable capability instructions.",fields:[{key:"version",label:"Version"},{key:"role",label:"Applicable role"},{key:"content",label:"Markdown content",multiline:true}],initial:"Draft",editable:true},
 integrations:{title:"MCP Integrations",singular:"integration",description:"Review tool discovery, bindings and explicit authorization.",fields:[{key:"transport",label:"Transport"},{key:"tools",label:"Permitted demo tools"}],initial:"Draft",editable:true},
 credentials:{title:"Credentials",singular:"credential reference",description:"Manage demonstration credential metadata. No secrets are stored.",fields:[{key:"type",label:"Credential type"},{key:"reference",label:"Demo reference name"}],initial:"Active",editable:true},
 approvals:{title:"Approvals",singular:"approval",description:"Review protected actions and record local demo decisions.",fields:[{key:"action",label:"Action"},{key:"target",label:"Target"},{key:"risk",label:"Risk"}],initial:"Pending",editable:false},
 audit:{title:"Audit",singular:"audit event",description:"Inspect scoped security and execution history.",fields:[{key:"actor",label:"Actor"},{key:"action",label:"Action"}],initial:"Completed",editable:false},
 runs:{title:"Runs",singular:"run",description:"Monitor execution status and inspect run details.",fields:[{key:"agent",label:"Agent"},{key:"duration",label:"Duration"}],initial:"Queued",editable:false},
 sessions:{title:"Sessions",singular:"session",description:"Open project conversations and submit simulated work.",fields:[{key:"creator",label:"Creator"}],initial:"Active",editable:false}
};
