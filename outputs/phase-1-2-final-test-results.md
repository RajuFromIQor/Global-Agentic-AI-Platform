# vGPT Phase 1–2 Final Test Results

**Evidence date:** 21 December 2026  
**Scope:** Phase 1–2 tracker Steps 1–26  
**Disposition:** Automated checks passed where reported below; browser E2E and live Entra tests remain unverified.

## Results

| Check | Result | Evidence boundary |
|---|---|---|
| Backend full solution test run | **32 passed, 0 failed, 0 skipped** | Previously completed run: 6 unit, 23 integration, 3 security tests. Includes a PostgreSQL-backed authentication integration test. Not repeated in this follow-up. |
| Backend solution build after adding focused registration test | **Passed; 0 warnings, 0 errors** | `dotnet build .\Vgpt.sln --no-restore -m:1 -p:MSBuildEnableWorkloadResolver=false -p:NuGetAudit=false -p:OutDir="<project>\backend\artifacts\final-build\"` |
| Focused newly added registration integration test | **Not executed; no test total** | VSTest data collector failed to connect to the console process after 90 seconds before test discovery. A second attempt emitted no test discovery/results and was interrupted. This is an infrastructure result, not a test failure or pass. |
| Frontend unit tests | **12 passed** | `npm.cmd test`; 3 test files. |
| Frontend typecheck | **Passed** | `npm.cmd run typecheck`. |
| Frontend production build | **Passed** | `npm.cmd run build`; Next optimized compilation, type/lint checks and static generation completed. |
| API readiness and liveness | **HTTP 200** | `https://localhost:7005/health/ready` returned `ready`; `/health` returned `Healthy` in the verified run. |
| Frontend login route | **HTTP 200** | `https://localhost:3000/login` returned HTTP 200 in the verified request. This is not browser interaction acceptance. |
| PostgreSQL connectivity | **Previously verified; current recheck blocked** | Prior readiness and PostgreSQL-backed test passed. A later read-only `dotnet ef migrations list` could not connect to `127.0.0.1:5432` from this execution context; migration applied status was therefore not freshly confirmed. No SQL or migration was run. |
| Browser end-to-end | **Not run** | No browser automation package is installed and Computer Use is explicitly out of scope for this continuation. No browser acceptance is claimed. |
| TLS certificate trust | **Blocked** | The development leaf is signed by the local mkcert CA, but the current-user Root store did not contain that issuer. Sandbox certificate-store write returned Access Denied. Certificate validation was not bypassed. |
| Entra External ID | **Not available for live test** | Tenant and application configuration are unavailable; no live registration, verification, recovery, or sign-in is claimed. |

## Commands and diagnostics

The full backend suite command reported in the prior successful run was:

```powershell
dotnet test .\Vgpt.sln --no-restore -m:1 --logger "console;verbosity=minimal" -p:MSBuildEnableWorkloadResolver=false -p:NuGetAudit=false -p:OutDir="<project>\backend\artifacts\solution\" --blame-hang-timeout 3m
```

The focused run with `--blame-hang-timeout 1m` failed before test discovery with a VSTest data-collector connection timeout. Do not interpret that as a test assertion failure. The earlier diagnostic recorded `SocketException 10013` at VSTest loopback IPC.

Frontend commands run:

```powershell
npm.cmd test
npm.cmd run typecheck
npm.cmd run build
```

Health checks run:

```powershell
Invoke-RestMethod https://localhost:7005/health/ready
Invoke-WebRequest https://localhost:7005/health
Invoke-WebRequest https://localhost:3000/login
```

## Required next checks

1. In a normal, non-sandbox PowerShell session for the Windows user, install/trust the local development CA using the existing mkcert installation (`mkcert -install`) and trust the ASP.NET Core development certificate (`dotnet dev-certs https --trust`). Then verify with `dotnet dev-certs https --check --trust` and open the app in a browser without ignoring certificate warnings. If the owner does not want to trust the project-local CA, stop and choose an approved certificate setup; do not bypass validation.
2. Run a real browser journey against the trusted HTTPS frontend/API: registration, successful login, invalid credentials, dashboard, refresh/session persistence, logout, and protected-route denial after logout. Capture observed results.
3. Re-run the focused registration test in a Windows execution environment where VSTest IPC is permitted, and separately verify PostgreSQL connectivity there.
4. Recheck migration history read-only once PostgreSQL is reachable from the test environment.
5. Configure and test Entra External ID in its intended tenant before marking production authentication work accepted.

No browser journey, live Entra flow, migration application, database mutation, or user-data mutation was performed in this follow-up.

## Owner-provided certificate trust update (21 December 2026)

The owner supplied PowerShell output showing `dotnet dev-certs https --check --trust` found localhost certificate thumbprint `EE2BA25B9EE3887E2D9DAA3416C4FCAB71012B29`, valid 2026-10-02 through 2027-10-02, and `dotnet dev-certs https --trust` completed successfully. This is recorded as owner-provided host evidence; it was not independently confirmed from this restricted execution environment.

A follow-up request from this environment to `https://localhost:7005/health/ready`, `https://localhost:7005/health`, and `https://localhost:3000/login` could not reach the loopback sockets (HttpRequestException: socket access denied). Therefore certificate trust is no longer the owner-reported blocker, but the services' current state and browser acceptance are still not verified here. No TLS validation was disabled. The owner should now open `https://localhost:3000/login` in a normal browser and complete the defined E2E journey, then share observed outcomes or run the existing host-side browser automation if available.

### Certificate scope clarification

The owner's successful `dotnet dev-certs https --trust` output verifies the ASP.NET Core development certificate only. The Next.js frontend was configured with its own mkcert-generated localhost certificate. Earlier inspection found its issuing mkcert CA absent from the Windows current-user Root store; trusting the ASP.NET certificate does not establish trust for the frontend's separate mkcert certificate. Therefore TLS trust for the frontend remains unverified. In a normal PowerShell session under the same Windows account, run `mkcert -install` if that existing mkcert executable is available, then verify the mkcert root certificate is in `Cert:\CurrentUser\Root` and open `https://localhost:3000/login` without bypassing warnings. If the root is already trusted, inspect the served certificate issuer and SANs before taking further action. Do not weaken browser TLS validation.

## Owner verification: frontend mkcert CA trusted (21 December 2026)

The owner ran the cached Next.js mkcert executable by absolute path. It reported that the local CA was already installed. The owner then found thumbprint `BE21AF77CCFB836B8D801F60F725A6E1E5C21D9C` in `Cert:\CurrentUser\Root`, matching the existing frontend certificate issuer CA. Record the frontend CA trust prerequisite as verified from owner-provided Windows output. This does not constitute a browser certificate/HTTP check or E2E acceptance; those remain pending. No browser warning was bypassed.
