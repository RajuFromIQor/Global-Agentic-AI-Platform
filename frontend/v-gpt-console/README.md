# vGPT Console

Frontend demonstration for vGPT – Global Agentic AI Platform.

## Run locally

From PowerShell with Node.js 20 or newer and npm available

```powershell
Set-Location "C:\Users\ashmi\Documents\Codex\2026-12-16\we-are-starting-the-vgpt-agentic\vGPT\frontend\v-gpt-console"
npm.cmd ci
npm.cmd run dev
```

Open http://localhost:3000. Select a demonstration company and project to explore the workspace. The login is a simulation.

## Validation

```powershell
npm.cmd run typecheck
npm.cmd run lint
npm.cmd run test
npm.cmd run build
npm.cmd run start
```

## Structure

- `app/` contains Next.js entry points and route boundaries.
- `components/` contains the application shell and reusable interface primitives.
- `features/` contains workspace screens and forms.
- `config/` contains navigation and resource descriptions.
- `types/`, `mock/` and `services/` contain typed demo data and local operations.
- `tests/` contains unit tests for local data and navigation.

## Demo boundaries

Company and project data, chat responses, approvals and changes are simulated in the browser. Changes persist in local storage under `vgpt-demo-v1`. Clear that key in browser developer tools to restore the initial seed. No real identity provider, AI model, MCP server, repository, deployment or backend is connected. Credential entries contain demonstration metadata only. Do not enter real secrets. The client-side context checks provide no production security boundary.
