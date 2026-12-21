# vGPT project copy report

21 December 2026 · 11:21 UTC

**219 files copied, 1 identical file reused, 220 of 220 source comparisons passed.** All 20 files that existed before this task retained their original SHA-256 values. No copy failed. The separately supplied SQL checksum failed for all available versions. Keep database deployment on hold until the approved file or digest is confirmed.

| Location | Path |
|---|---|
| Source | `C:\Users\ashmi\Documents\Codex\2026-12-16\we-are-starting-the-vgpt-agentic\vGPT` |
| Destination | `C:\GIT\Global-Agentic-AI-Platform` |

## Copy summary

| Destination area | Selected | Copied | Reused | SHA-256 matches | Bytes copied |
|---|---:|---:|---:|---:|---:|
| Root | 2 | 1 | 1 | 2 | 3,640 |
| `backend/` | 64 | 64 | 0 | 64 | 325,358 |
| `frontend/v-gpt-console/` | 97 | 97 | 0 | 97 | 408,695 |
| `docs/` | 24 | 24 | 0 | 24 | 512,005 |
| `outputs/` | 33 | 33 | 0 | 33 | 412,082 |
| **Total** | **220** | **219** | **1** | **220** | **1,661,780** |

The final repository contains **240 files** outside Git metadata, including this report. The 219 new project files include 76 empty `.gitkeep` files that preserve the source folder layout. Counts include the 16 documents copied in the first pass once. The 11 reports from that pass were placed in their original `outputs/` paths. No pre-existing destination file was moved, overwritten or deleted.

## Review before upload

### Database deployment checksum failed

All three files are named `vgpt_complete_database_migration.sql`. The backend copy is byte-for-byte identical to the supplied source. The two original installation scripts remain unchanged.

| Check or location | Bytes | SHA-256 |
|---|---:|---|
| Expected for deployment | — | `DFF14ACFCD617682E7A09DFCE4519063A9770DD90B271D818C13356414DB9F2E` |
| `backend/vgpt_complete_database_migration.sql` | 24,032 | `ED772B884CFD170FB87D50246EC0C2004742604089F4C2BB9232CC05170C70C5` |
| `vgpt_complete_database_migration.sql` | 24,619 | `1B9AC9EA3B45CF6A056F43B0EB731C5F8B619AF3F72C41AE95AC79952B69204D` |
| `docs/database/migrations/vgpt_complete_database_migration.sql` | 24,619 | `1B9AC9EA3B45CF6A056F43B0EB731C5F8B619AF3F72C41AE95AC79952B69204D` |

The two existing copies are identical. They start with a 590-byte psql setup header that creates the database, connects and sets the search path. The remaining bytes match the source body after its three-byte UTF-8 byte order mark. This explains the difference between the available files. None matches the requested digest. No script was edited, generated or executed.

The source design companion `docs/database/vgpt-postgresql-ddl-proposal.sql` was preserved in its original documentation location. It is an unapproved design proposal and must be excluded from deployment. The existing copy in `docs/database/migrations/` was left intact.

### Preserved files and conflicts

- **One same-path content conflict.** The existing [README.md](README.md) describes an earlier project state. The current source README is available intact as [README.vGPT.md](README.vGPT.md). Its links resolve from the repository root. This is the only source path that changed.
- The original root `.gitignore` matched the source. It was reused without a write.
- The [project tracker](docs/roadmap/vGPT_Master_End_to_End_Development_Tracker.docx) is the current 200-step version. The older root tracker was retained. The task titles agree and eight statuses differ.
- The five backend migration files and five database design files match earlier copies under `docs/database/migrations/`. The project needs the backend files at their source paths. The original migration folder, including its README and installer, is unchanged.
- The older `GIT_UPLOAD_PREPARATION_REPORT.md` and three empty `New Text Document*.txt` files remain at the root. Review these extras and the older copies when deciding what to upload.

### References missing from the supplied project

All selected project files are present. Earlier documents refer to the following materials outside the supplied source tree. They were not imported from other folders.

- The project README names `vGPT_Agentic_AI_UI_UX_Development_Review_and_Approval_Specification.docx` and `vGPT_Agentic_AI_Development_Execution_Plan_Final.docx`. A historical design review references `screenshot.zip`.
- The Markdown link check found three non-portable references.
  - `outputs/phase-0-exit-package-review.md` points outside the project to `phase-0-step-1-requirements-review.md`.
  - `outputs/phase-0-exit-package-review.md` points outside the project to `phase-0-step-2-repository-assessment.md`.
  - `outputs/phase-0-technology-baseline-reconciliation.md` points outside the project to `vGPT_Agentic_AI_Development_Execution_Plan_Final.docx`.

## Verification

- **Integrity.** Every selected file passed a destination SHA-256 comparison and a second byte-for-byte comparison with the source. All 220 source files matched the pre-copy inventory. The original 20 destination hashes also matched. No additional project files were introduced outside the inventory and this report.
- **Backend.** The solution, four application projects, three test projects and all 12 project references resolve. The SDK pin, shared build properties, API settings, launch profile, environment template, tests, two EF migrations, two designers and model snapshot are present. All nine project JSON files and the project XML files parsed successfully.
- **Frontend.** App entries, dynamic routes, TypeScript declarations, middleware, components, services, tests and configuration are present. The package manifest agrees with the lockfile for all 19 direct dependencies. The six development, build, startup, lint, typecheck and test scripts are defined. All 100 relative or aliased source imports checked resolve.
- **Documents.** Both Word packages passed archive and XML checks. The source documentation and original reports were retained, including the decision register, tracker, roadmap, authentication records and final acceptance reports. Historical assessments remain as project records.
- **Scope.** Verification was static. No packages were installed, builds or test suites run, database connections made, SQL executed, or schemas or migrations edited. No Git command, initialization, history change, commit or push was performed. The source was read only.

## Exclusions and credential review

The inventory covered 37,695 source files outside Git metadata. The copy excluded 37,475 files. Counts use the outermost excluded directory for nested files.

| Exclusion | Files skipped |
|---|---:|
| `node_modules/` | 25,835 |
| `.packages/` | 4,227 |
| `bin/` | 3,793 |
| `artifacts/` | 3,237 |
| `obj/` | 150 |
| `.http-cache/` | 120 |
| `.next/` | 57 |
| `.tools/` | 25 |
| `.dotnet-home/` | 14 |
| `.vs/` | 11 |
| `.log` | 2 |
| `certificates/` | 2 |
| `.tsbuildinfo` | 1 |
| `.user` | 1 |

No excluded paths or extra data streams were found in the copied set. The copy omitted local environments, runtime secrets, private keys, certificates, database backups, dumps, caches, logs and generated build directories. It retained the source TypeScript declaration `next-env.d.ts`. Next.js regenerates the referenced `.next` route types during development or build.

The source and destination checks covered private key and certificate blocks, common token formats, credential assignments, embedded URL credentials, connection strings, package registry URLs and Word package contents. The reviewed configuration template `backend/.env.example` has empty username, password, client ID, client secret and audience fields. The tests use synthetic examples and dynamically generated values. No live credential was detected. Static scans cannot rule out every possible secret.

## SHA-256 manifest

Each row gives the final path and the matching digest measured on both sides. The source path for `README.vGPT.md` was `README.md`. The root `.gitignore` was reused. The report itself is outside the source inventory.

<details><summary>Root · 2 verified</summary>

| Destination path | Bytes | SHA-256 |
|---|---:|---|
| `.gitignore` | 456 | `4BADB8D67A7CD932DB92AC2D1221A3159BAFB4E1A845644ED682ACC48435DC6D` |
| `README.vGPT.md` | 3,640 | `559496F0A832617C95EBAC23DDF539115C7A8F4C9C2555EF8FD8F853E65AD99B` |

</details>

<details><summary>Backend · 64 verified</summary>

| Destination path | Bytes | SHA-256 |
|---|---:|---|
| `backend/.env.example` | 566 | `B1ADB3B640152CC87A6623D8293309BFBCFAC785327D0022525B037157BEE83A` |
| `backend/.gitignore` | 77 | `62F5D7A67CD99CEED8056CB876741CE9BB69D896240878DB373C34D7AAD6F4CC` |
| `backend/Directory.Build.props` | 280 | `A35189751112B452BB831DBA2291F8D553FD62C72C4B1D319C0923D5BC052002` |
| `backend/README.md` | 5,561 | `0ACCC86555F9C1A90EBAC0C218EB84AFC99B2D76214CA928209F3A61A63D033A` |
| `backend/Vgpt.sln` | 9,477 | `E0EC573834281C57F2DCDDE916612FE6BE814EFE507379AD834612C701EF5E12` |
| `backend/app/agents/orchestration/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `backend/app/agents/runtime/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `backend/app/api/routes/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `backend/app/audit/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `backend/app/auth/authentication/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `backend/app/auth/authorization/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `backend/app/background/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `backend/app/config/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `backend/app/db/models/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `backend/app/domain/entities/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `backend/app/domain/logic/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `backend/app/governance/approvals/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `backend/app/governance/policies/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `backend/app/integrations/mcp/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `backend/app/knowledge/ingestion/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `backend/app/knowledge/retrieval/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `backend/app/repositories/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `backend/app/schemas/requests/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `backend/app/schemas/responses/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `backend/app/services/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `backend/app/workflows/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `backend/global.json` | 112 | `8CCC31ED040414573546F919F2236E92275E9D74B69A46E25E0472AD7FC560AC` |
| `backend/src/Vgpt.Api/DatabaseReadinessProbe.cs` | 638 | `25CCD906CD97E174196B94E7C1CDA4DC6CCC6F32296C5FEE6F0808B1A85B60E9` |
| `backend/src/Vgpt.Api/DevelopmentTestAuthenticationHandler.cs` | 1,273 | `A4FED0AC9732C3C7235D5E53B825D8B0C760B369F8AE74928961C0AC6C609B6B` |
| `backend/src/Vgpt.Api/ExternalIdAuthEndpoints.cs` | 9,075 | `C8FEBAF58B067E70267E4374907C47804B62DCB10184701EF2F77B1A69DFC705` |
| `backend/src/Vgpt.Api/LocalDevelopmentAuth.cs` | 5,729 | `A7BBBAAF0AA17BF475DA7AEF19846B9393BEE58C33F5C7BE348F9CD346A8C031` |
| `backend/src/Vgpt.Api/LocalDevelopmentAuthEndpoints.cs` | 15,326 | `A07E35AB1DE719932A62D14D4D665BE30FE9DA0256E3A2C78E679BF1C45A6511` |
| `backend/src/Vgpt.Api/Program.cs` | 18,095 | `7B73F42F02A507BBA8734F135C27AFC1A310464F20C2DDF016269A8A21D89349` |
| `backend/src/Vgpt.Api/Properties/launchSettings.json` | 360 | `CE2FA1D9591F7C62CFC0719664C26CF35CC13C4CB9DE59A7B3AAA1078EA230B7` |
| `backend/src/Vgpt.Api/Vgpt.Api.csproj` | 924 | `FB6114F2F4940F0546658A6E262AAB1FA0FF04530567C4182A323E6B44097DA0` |
| `backend/src/Vgpt.Api/Vgpt.Api.http` | 130 | `741F2388621A6B64E97BCDEEC971571A74A9906D652C1F9167E3B6F16BE9E3FE` |
| `backend/src/Vgpt.Api/appsettings.Development.json` | 258 | `B1B80CF47639994A6521C6729EC6F035E5E4F5BDD3CFAC35C7A284FC5A43BD18` |
| `backend/src/Vgpt.Api/appsettings.json` | 169 | `9DDE3D69A76DDE48D09492AFD88665C37174C32AAD9BB18A405AEF19B500A4CF` |
| `backend/src/Vgpt.Application/IAuditWriter.cs` | 456 | `A2D5CE88942C001C78C94239100C6D0667B4D87581DF817C248631340E364CFF` |
| `backend/src/Vgpt.Application/Vgpt.Application.csproj` | 322 | `4495BB74E2AD3E5E9D06B5351020A16D77BC5422B83C6B5AB270972774C629A4` |
| `backend/src/Vgpt.Domain/Entities.cs` | 4,806 | `5C550C84EB7C7F6B665D9D5673E88F1232FCC99E5762B8CACFB9E468CC455F9F` |
| `backend/src/Vgpt.Domain/Vgpt.Domain.csproj` | 219 | `61E3F2D043E37F0DB4BE1D8083DD31BEBBFBB8FDE2CF027327DB2556C16BC385` |
| `backend/src/Vgpt.Infrastructure/AuditWriter.cs` | 2,598 | `14FDD6F9429CCDE9C4D24370688A3DFB7063BF106F050D677F8999AF4E68EF44` |
| `backend/src/Vgpt.Infrastructure/DesignTimeDbContextFactory.cs` | 3,084 | `3B2BD103326BDEBF34F14B66C9BBCA4EA245FE486C7DC56C2FB8DD0BCC924DB4` |
| `backend/src/Vgpt.Infrastructure/DevelopmentSeeder.cs` | 999 | `F416DA123A037847D58BCAE6406474D2F8AF89DABB233DF3A6B577BEFF5A3C63` |
| `backend/src/Vgpt.Infrastructure/Persistence/Migrations/20261218211807_InitialMvp.Designer.cs` | 38,368 | `D4CDD1211CC3CD6DAA7879B37A0EBBB94385431B37200FCF83BD71174C71BAF8` |
| `backend/src/Vgpt.Infrastructure/Persistence/Migrations/20261218211807_InitialMvp.cs` | 34,073 | `441100478C18ABE263E958E4439C09FBA7DFF70A2258653A8ADC4810B375C7DE` |
| `backend/src/Vgpt.Infrastructure/Persistence/Migrations/20261219081132_AddDevelopmentUserCredentials.Designer.cs` | 41,133 | `BE1BE403B0B510432D556727E11B6D0F57F52483D9E6FD4DF1F856442F38C9CF` |
| `backend/src/Vgpt.Infrastructure/Persistence/Migrations/20261219081132_AddDevelopmentUserCredentials.cs` | 2,741 | `14A3BFFD755CC5E6F0EB0FF97737995FC91B2CD0DEAD9C31845A23F4E5AC2B67` |
| `backend/src/Vgpt.Infrastructure/Persistence/Migrations/VgptDbContextModelSnapshot.cs` | 40,998 | `33A4F452CB922060F7994511209992AFA879368404B2A26CA287FB4E1A873AD8` |
| `backend/src/Vgpt.Infrastructure/Vgpt.Infrastructure.csproj` | 919 | `39CDB3258AC1F2F654CD550787FC9F82D15F9CD627484F82C96AB6E022B63F15` |
| `backend/src/Vgpt.Infrastructure/VgptDbContext.cs` | 18,056 | `2917FD46D82CFE2CC6FADDD86F8E05F6A53489C443A411295019336DB735A7A3` |
| `backend/tests/Vgpt.IntegrationTests/ApiAuthenticationTests.cs` | 5,732 | `357C6877CD585BCAE7C7BFEDBD664240C345204D37B6F81FD16C44439C06CEF5` |
| `backend/tests/Vgpt.IntegrationTests/DatabaseReadinessEndpointTests.cs` | 2,554 | `4D5BDF152AA467107EB36EB02DA3B80C6CFDC9980B4F2C8EAE53E3D2891F8FAC` |
| `backend/tests/Vgpt.IntegrationTests/LocalDevelopmentAuthenticationTests.cs` | 27,799 | `8DF6DB22834F81BC19ED2D57DDC9BE52522EF0BC25E5AF8CCE1EDAEC6476F12D` |
| `backend/tests/Vgpt.IntegrationTests/Vgpt.IntegrationTests.csproj` | 954 | `A9FF46D9566597F9B6AB78777522BBC8C623B662AD72BE6C04E21F02ADCC3D0B` |
| `backend/tests/Vgpt.SecurityTests/MultiTenantAuthorizationModelTests.cs` | 1,988 | `F32977E9456757CCA767A3F76D6D1F913254633EB0BBAD269C2C09A6C8CB83FA` |
| `backend/tests/Vgpt.SecurityTests/Vgpt.SecurityTests.csproj` | 954 | `A9FF46D9566597F9B6AB78777522BBC8C623B662AD72BE6C04E21F02ADCC3D0B` |
| `backend/tests/Vgpt.UnitTests/DatabaseModelTests.cs` | 3,597 | `F62BC0A0F164760F390F139042CF7B0A0F5373B2BBD9C6DE8E966482DB2B4C17` |
| `backend/tests/Vgpt.UnitTests/Vgpt.UnitTests.csproj` | 926 | `7A5C3520E5DE4127730596C5295B2D8F5C69293D5FCA52183C7FDB8CFD059052` |
| `backend/tests/integration/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `backend/tests/security/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `backend/tests/unit/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `backend/vgpt_complete_database_migration.sql` | 24,032 | `ED772B884CFD170FB87D50246EC0C2004742604089F4C2BB9232CC05170C70C5` |

</details>

<details><summary>Frontend · 97 verified</summary>

| Destination path | Bytes | SHA-256 |
|---|---:|---|
| `frontend/v-gpt-console/.eslintrc.json` | 59 | `0C3CBC4ED92E840BB36E304BC88BD9F8172E2C39302513AEB250DB66881869A2` |
| `frontend/v-gpt-console/.gitignore` | 64 | `5303D361062E8162B105B2FAE613E0B15D064396809FE65FA19EBEED1C4FDE21` |
| `frontend/v-gpt-console/README.md` | 1,757 | `E083BAC86D8FC57E413FA7AA0DABDA2DEF4150B4B9252D3B476A3B2EE9C2C7FA` |
| `frontend/v-gpt-console/app/[...segments]/page.tsx` | 123 | `DD23DFDA9E7286A0F4373FD2D2160EFE2025AEA4D64C7B674F7B44DE0685144E` |
| `frontend/v-gpt-console/app/globals.css` | 22,180 | `01E679D48826494B7B5B0900C5F9527C49BA1734C4EFBE11D37BF534C8865C4C` |
| `frontend/v-gpt-console/app/layout.tsx` | 438 | `27F80AC48F52D99E3A4F45A88D46E25EA65D7FE26F757C1AA9692E999FE79A87` |
| `frontend/v-gpt-console/app/login/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/app/p/[projectId]/agents/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/app/p/[projectId]/approvals/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/app/p/[projectId]/audit/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/app/p/[projectId]/credentials/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/app/p/[projectId]/integrations/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/app/p/[projectId]/knowledge/documents/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/app/p/[projectId]/knowledge/repositories/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/app/p/[projectId]/page.tsx` | 128 | `E88494DEF02699F5C8B0DE5500485818B0B8D1DB26AB5FA288DC91CDCBD4CDFE` |
| `frontend/v-gpt-console/app/p/[projectId]/playbooks/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/app/p/[projectId]/runs/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/app/p/[projectId]/sessions/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/app/p/[projectId]/settings/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/app/p/[projectId]/skills/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/app/p/[projectId]/workflows/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/app/page.tsx` | 122 | `ED8730CF9D6F3439D572914A80D860A290596BDD0766F43B125DAEFDF0472150` |
| `frontend/v-gpt-console/app/projects/new/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/app/projects/page.tsx` | 125 | `47478E9C47C91239FF5F208378684881294140D9EAB16A98DA68DA37528E27F6` |
| `frontend/v-gpt-console/components.json` | 397 | `5F54E0684BC3F2334FE2EDA1505760AE64C65A0A1EBC51D72046D58FCAEEA8E2` |
| `frontend/v-gpt-console/components/common/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/components/forms/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/components/layout/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/components/layout/brand.tsx` | 527 | `0414B60B6CDDF6F5763B1AD37B7013E7C0B57A044354862B6797912129501E4A` |
| `frontend/v-gpt-console/components/layout/console-app.tsx` | 3,601 | `F02BFFCA4EB2AF6113141E1F10C322993AFAE6D86234FB77E33964136ED04BD3` |
| `frontend/v-gpt-console/components/layout/external-auth-pages.tsx` | 6,252 | `0AA26611537B8F575057A692E5A6EEFB0248A65AEE737DFFC2F1907ED4DAE950` |
| `frontend/v-gpt-console/components/layout/providers.tsx` | 589 | `4CF7353BEED1851B901525B6F9DFB9AB372F13C9EFD548C9AA39548B18B31FDA` |
| `frontend/v-gpt-console/components/layout/shell.tsx` | 11,045 | `C46999515067EEE17D64BD2D25E3DD8140774756750493E7ADEC08CA881EB900` |
| `frontend/v-gpt-console/components/ui/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/components/ui/button.tsx` | 580 | `F67DABB7594CE70132CB1F73F9348A5B34D3E6FA070AD282791C258B3F745A1D` |
| `frontend/v-gpt-console/components/ui/data-table.tsx` | 2,813 | `EAF44F8B45BFAFE8F5580BC1536C32B5F8A1FD1F8BA1C079AE8CDDBFD8F0BF0F` |
| `frontend/v-gpt-console/components/ui/primitives.tsx` | 2,508 | `462DECAF7B6C544DABB52C908443D39F6B07726E2F5DCE1418900698506F44E5` |
| `frontend/v-gpt-console/config/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/config/navigation.ts` | 2,614 | `E853D9F2543A2E0E77E6D9729DFF1A85940B524C804E602118976A24FA1969BF` |
| `frontend/v-gpt-console/config/resource-config.ts` | 3,240 | `29F58E9FC0BC41E98812685562D1BE685E98DEC86BADA0BEDE41FE3C571470E0` |
| `frontend/v-gpt-console/features/administration/components/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/features/agents/components/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/features/approvals/components/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/features/audit/components/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/features/credentials/components/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/features/dashboard/components/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/features/dashboard/dashboard.tsx` | 5,679 | `C602DDDE8AA1F09A32A9D1E1286870FE9322EBB09EF322D5A5DAB4611B5BC1E0` |
| `frontend/v-gpt-console/features/global-activity/components/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/features/integrations/components/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/features/knowledge/documents/components/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/features/knowledge/repositories/components/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/features/playbooks/components/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/features/policies/components/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/features/projects/components/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/features/projects/project-form.tsx` | 2,108 | `057FC13C1B01F72A047A07680A74AFFC976B48FE752D89556EB604011FD22FE9` |
| `frontend/v-gpt-console/features/projects/project-overview.tsx` | 2,452 | `A72A938EE0FA617AE24F382E74B58890CAD90ABA53FB3B6E217F46FD608E77D7` |
| `frontend/v-gpt-console/features/projects/project-wizard.tsx` | 4,928 | `EF707BEB9468D2E80FE7E0C4CB265E2A325636BBEA07C95D73756CB69EB50BBE` |
| `frontend/v-gpt-console/features/projects/projects.tsx` | 4,983 | `F31CDAE9378FCE5423BDC319FDCC8280E628FA375AE91B62620DE5ED5A23F63F` |
| `frontend/v-gpt-console/features/resources/resource-form.tsx` | 2,220 | `DA2E00B8C2C482D86ABC6585860CF4F1CE6F7E482A04CEDF68793C61C887C07A` |
| `frontend/v-gpt-console/features/resources/resource-page.tsx` | 6,434 | `B6F3666DC0E9F4CD2158124C215C17126FA17A3DDCCFEE69CD220B1D88262BD1` |
| `frontend/v-gpt-console/features/runs/components/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/features/sessions/components/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/features/sessions/session-workspace.tsx` | 3,073 | `5962E4344CC56DE568C52BAA3FFD9E34CA2534A2B0752051688AB6F11DEA3554` |
| `frontend/v-gpt-console/features/settings/components/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/features/settings/settings.tsx` | 6,290 | `D0903236623908D0C0C92F6D77298A3ED50AE791318704FB5862C82B4AA23E24` |
| `frontend/v-gpt-console/features/skills/components/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/features/workflows/components/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/hooks/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/lib/constants/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/lib/utils.ts` | 126 | `66CE082B8F7D70F89335EB6F9DE86EBF1ADFB8715F244845DB88D10F98CADA06` |
| `frontend/v-gpt-console/lib/utils/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/middleware.ts` | 310 | `A0B847C0F52C0556436AA3CE379FCCD06B6441F62923CD28F4C62654E903F66A` |
| `frontend/v-gpt-console/mock/seed.ts` | 6,497 | `6C5D3EFBCE77A4ADF9DA41FFA955B6F18A26C36014FFB2F2EAA4B4B6BABFE8F8` |
| `frontend/v-gpt-console/next-env.d.ts` | 262 | `85AE5AEE75F011967CF2D25CBC342F62D69314E9D925F7F4AA3456FC2CFFCCA6` |
| `frontend/v-gpt-console/next.config.ts` | 785 | `AF49FFCCD9401E197868F20B5FBD3CF57AA54F382DD28880124671D6827010CD` |
| `frontend/v-gpt-console/package-lock.json` | 278,125 | `05CB5EA79DDD752DF2F4D0928822C372F5B912D9A8195E0B3CFAC0B4093718D8` |
| `frontend/v-gpt-console/package.json` | 944 | `2AF4353A66C1D9E7146297A93FBC690EED54542C519EC28798FC2AB4AA7D4FED` |
| `frontend/v-gpt-console/postcss.config.cjs` | 69 | `FE0D5CF3CB8C1922F71CCA2DA3796F3E63366623AD6164336655766EFE330E6A` |
| `frontend/v-gpt-console/schemas/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/schemas/forms.ts` | 628 | `3FD46F7C01212DCA6A6DFC108EE1FA0F668024F0D1D3FD631AFF3FD235E558A7` |
| `frontend/v-gpt-console/services/api/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/services/auth-client.ts` | 3,920 | `A4416293C01C1521A094368EC22CB0147CA17AB17592FB0B20A4475E4563BCB9` |
| `frontend/v-gpt-console/services/auth-context.tsx` | 2,357 | `F2F5AE8CEE9B9FF07B04AEFE6C20EEBF0370A11C07159C342821956B26C07EE0` |
| `frontend/v-gpt-console/services/demo-context.tsx` | 3,627 | `DC0358A392E0BE677B8378F47A2F2AE02686F350BA5C89BC2BD6F6765A1BB9B1` |
| `frontend/v-gpt-console/services/demo-service.ts` | 2,719 | `5008412B569484F4EAF77092902D8AA62B85AB00FC2ACFF058141B98CA0D5319` |
| `frontend/v-gpt-console/services/registration-flow.ts` | 495 | `1BD53EC8716824929A5A661E353CC3B2225AB5A2D4D76F23722EEEB556AF7DDC` |
| `frontend/v-gpt-console/tailwind.config.ts` | 261 | `6F8BEA4C2C20CD16D2971234BC9F28562F0E1016ADFDF1D41135995080906B94` |
| `frontend/v-gpt-console/tests/auth-client.test.ts` | 3,598 | `8D6DA152E53309EDF496BB8CD5AEAE5C07B0AB7AF3A7F87D08C875EEF485E106` |
| `frontend/v-gpt-console/tests/components/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/tests/demo-service.test.ts` | 2,970 | `D2CEAF75D809761DF8B5BA1E484B63A3690703BD098C9278CE316178790E879A` |
| `frontend/v-gpt-console/tests/e2e/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/tests/integration/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/tests/registration-flow.test.ts` | 1,531 | `1E8987AF9CFAB4071F19A93D1B9AEB98613D68F667AD787BD0D43CDA4D1569DD` |
| `frontend/v-gpt-console/tests/unit/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/tsconfig.json` | 563 | `F9231E4C2E6C7857D2D307424C1C1116C49347FD4D43887F7CE509DF7DCC7704` |
| `frontend/v-gpt-console/types/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `frontend/v-gpt-console/types/domain.ts` | 1,579 | `41750EBDCD9DA30C26DDDE06250494ADDA9AA18656FBBB849E9316DD1D01A92D` |

</details>

<details><summary>Documentation · 24 verified</summary>

| Destination path | Bytes | SHA-256 |
|---|---:|---|
| `docs/api-contracts/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `docs/architecture/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `docs/architecture/vgpt-architecture-decision-register.md` | 64,232 | `92ED22FA097EE6A0CFF804667AB592732E5363AE375B8502CFBCB9BF3218F328` |
| `docs/architecture/vgpt-architecture-review-closure.md` | 20,812 | `2ACD36FCA446A3FE3D7F1DB191047ABEA012325B3A8308AC7ECBFF3C8898DA87` |
| `docs/architecture/vgpt-enterprise-architecture-baseline-proposal.md` | 30,126 | `6267ACE822870F7D02167831B553C1AADB44DC2F4ADC08CF4C6C758C61D37425` |
| `docs/architecture/vgpt-product-wide-architecture-gap-analysis.md` | 23,797 | `72E0CD57AA8DE569680CFE13D8909783E2AA14C8E078AC9B591EBD785D4153FC` |
| `docs/database/vgpt-database-design-review.md` | 10,442 | `FEDDFC9FD2FD8C877AF3945B4D157877862D54EF040DBFAE4A3474C22AE8F8E4` |
| `docs/database/vgpt-database-design.md` | 27,855 | `7A1A0360CA269F14A2D18B18DA9DAAF0BFA4AB67728FE1B99460EA30EBDBB321` |
| `docs/database/vgpt-database-screen-mapping.md` | 7,590 | `646C3D60B1C0DB7A505C4193357809D70FD9808E1DDA4CB8B69874A8DB8D524D` |
| `docs/database/vgpt-entity-relationship-diagram.md` | 7,682 | `D2C5277A6EBCEB8829EA504D6AD6B5A63307DBD91FB73F155EC3B5A15B959FB5` |
| `docs/database/vgpt-postgresql-ddl-proposal.sql` | 28,359 | `A225F28D3439462197996E958437ACFB0D581D3B67CEFD46B84442CF44E49CDE` |
| `docs/deployment/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `docs/discovery/phase-0-step-2-project-foundation.md` | 6,493 | `C31CF27D5FF6EFD99F2DE43E868E75F8392D716F16AB8F2FEBBEA16C2CA63B45` |
| `docs/discovery/phase-0-step-3-api-capability-inventory.md` | 44,693 | `7F3B462D9256B25CBD0A9B5E7E228914F798DD187C2CF391362D291F46A908AE` |
| `docs/discovery/phase-0-step-4-decision-register-and-baseline.md` | 50,956 | `AD3ED365273B5C7C789295790C26FB7E0D9E34EBC7889457E37D5FA92F1B1950` |
| `docs/frontend-design/vgpt-component-inventory.md` | 7,803 | `51D3ED462E5A8BBEA4FE8C71CF5B20F05C55D101254897EDE3B13B83E5F2CB29` |
| `docs/frontend-design/vgpt-final-ui-ux-design-decisions.md` | 24,317 | `79CB81F8BE339E73A28B49684589130CDB06D73477D140EBAF33997234AFDD27` |
| `docs/frontend-design/vgpt-frontend-design-review.md` | 12,870 | `D4B8416C836060CBB989EF37F0064AF3E7063629933D61D2FBBFC0A6687E1AD7` |
| `docs/frontend-design/vgpt-frontend-design-system.md` | 8,214 | `E843DC16E601A96E3C2123D5CA15ED273A68E722F77CBD345D2FF87A0FD9DEA1` |
| `docs/frontend-design/vgpt-navigation-and-routing-design.md` | 10,034 | `13917517739FDEAA97FB473D0B36B68976485873CE09A0D4B32630267FD5036E` |
| `docs/frontend-design/vgpt-screen-design-specifications.md` | 30,943 | `4C71341431182FA98DE6C40C445368D5D9F501CC0304D4F9E3D32DE4CE2A9E57` |
| `docs/roadmap/vGPT_Master_Development_Roadmap_and_Team_Execution_Plan.docx` | 50,705 | `1A969C9EE37B16C9593C3E8CE173DBC866BD71563B1F3250720EFC7C35214284` |
| `docs/roadmap/vGPT_Master_End_to_End_Development_Tracker.docx` | 44,082 | `D39D8344025B7ECC7219D592CC0EF69765B4537D0616F25B1FDB43FA034290ED` |
| `docs/testing/.gitkeep` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |

</details>

<details><summary>Project reports · 33 verified</summary>

| Destination path | Bytes | SHA-256 |
|---|---:|---|
| `outputs/api-authentication-validation-report.md` | 8,966 | `5D386FAC155F277ACE34E07A14909C8449F47C6647F33801A28A0C4F9F801267` |
| `outputs/authentication-integration-plan.md` | 19,283 | `8D6A966C3545C794398FAA486C8539A656E56945E4675155D2989108CE9D16DD` |
| `outputs/authentication-registration-readiness-report.md` | 10,583 | `EC279B6C550E309FF5B9EBA27A2D2565A35E7F88B39CDE402CA4AC7CE02D00C8` |
| `outputs/authentication-review-report.md` | 11,913 | `A678552BA8E5AF3BF7E81199E8CC9F7E809D52E22E4735B9314D469D60331D5C` |
| `outputs/backend-foundation-assessment.md` | 19,138 | `1E8F7890A4AF94C61AECEA19D9D68F3E49D249F245A660233A2EFCC952DB0D15` |
| `outputs/backend-test-stall-diagnostic.md` | 10,779 | `F9CD15EC6EA1C667032A6F8A7E1DAE369C435D1F4C42E73B55B8556E2FE04B26` |
| `outputs/complete-registration-email-verification-password-recovery-implementation-report.md` | 11,638 | `DA65F94B9B8A88BA661B88835A289460D69D9EAF17A8E25950A52004FDE07B85` |
| `outputs/database-migration-validation-report.md` | 11,598 | `A040B35D508FC1A91666603D0EBE83C4E810EB07E169CBDADE2D3B1C86A6E9B5` |
| `outputs/development-registration-feasibility-report.md` | 6,253 | `3FBA7DAE32CE6123CFF91D9975E2A45FCB7AAA32C1EF63E50DDD5D7876055FD6` |
| `outputs/development-registration-implementation-report.md` | 6,626 | `EE2FC10D1D45C25AD3295730A160325CA7B12899B13E216168FD67DE56947C92` |
| `outputs/entra-external-id-approval-recording-report.md` | 5,032 | `9282E3D216A2189B4034ED7DE9DFDEEC68B57F33377ABB4CE92B1A8054569AFC` |
| `outputs/entra-external-id-production-authentication-decision-closure.md` | 8,198 | `8A64199D564DFA6B9FA6C48DB4B361F2729903D025C11FDAD44E294AE1812CE7` |
| `outputs/final-authentication-architecture.md` | 17,297 | `580766646988062CA41C6C2B3E3B3121502C22F6D8F73D15D5E1A9F695ED0C9D` |
| `outputs/local-authentication-implementation-report.md` | 12,251 | `129055CE1E5636A76FABEADF2999E017EA942FBBB3B9D6CC1A48781D6BF2E411` |
| `outputs/mvp-audit-schema-decision-closure.md` | 5,200 | `501F5786A7F88133C9EBCB4E9EE9531617B53B303554CFCF97655AB54A66E72E` |
| `outputs/mvp-audit-schema-decision-proposal.md` | 8,788 | `1ECAAF4BBE321D5F9C8F2A0CF210B9C7ECAFD021F691781C360D8AACA37DA6B5` |
| `outputs/mvp-database-backend-foundation-report.md` | 16,980 | `1EC36D8FA2A0B46BAC1F0A9B9CC0051A84A6BF3D4A2A49D18513CAC21DBE004E` |
| `outputs/mvp-database-implementation-assessment.md` | 24,126 | `FE05CC1CA770ABEBF459CF304FB4C922E6407FC89542A9FF46C2FB45C7CC4CE0` |
| `outputs/mvp-database-schema-approval-package.md` | 13,580 | `B59D613975EB6FB59CEF5187C1A8F50AE0C34F8ECF9A0EA6FDE6C6249BE4F674` |
| `outputs/phase-0-architecture-approval-reconciliation.md` | 12,877 | `4312EF04E3A1E44D2FFC404A6969BD75BA573F36BD6AF044CA2D4A711685FB0B` |
| `outputs/phase-0-exit-package-review.md` | 27,210 | `8E4EB4EA03E258B3C00C3B537A65CA39275DA6CE5C2879764938DF4E2814E24F` |
| `outputs/phase-0-technology-baseline-reconciliation.md` | 14,709 | `554B4090E72AE171E1C73A3B2E2B1A0A20126B25F285E4764A444A782A2F75B3` |
| `outputs/phase-1-2-acceptance-review.md` | 25,082 | `FC3235E0E770CD83AA57B7D21942EBEC48BD23265C92B9AD2AE0CBF0AA742308` |
| `outputs/phase-1-2-change-log.md` | 4,516 | `D403B6C03D2E31D306314CC37FA1547C756EBAAF041C95054FD05038EDA91160` |
| `outputs/phase-1-2-final-acceptance-audit.md` | 31,142 | `378D09451282146C54E4265BDDDA1BCEAB347D4DAAD7266A0FE9E4E51FD7A5D0` |
| `outputs/phase-1-2-final-acceptance-report.md` | 7,047 | `25F9321A07D4F8603048D0713ADF749C9A9DFD9A6C34EF4D26D92B0A9C0F9C72` |
| `outputs/phase-1-2-final-completion-report.md` | 10,979 | `FAE7B0CC7CA929F0230AAC5886DB95955236FA5FE95A00090FACF7B1F07B6520` |
| `outputs/phase-1-2-final-test-results.md` | 7,422 | `8A462CDF54B2994D9C7884814092FDD4E24B388FF27DDC722301412CA2770189` |
| `outputs/q-03-identity-decision-closure.md` | 7,107 | `0131C6739BCE3D95B97BF8A2888E813B07828CF86A1241F438AF2153FB3F251F` |
| `outputs/q-04-authorization-decision-closure.md` | 8,223 | `C7E578A6AF257D08BF8F2125DF5C87F997EADD976C15A1CCFBA7C404F8ACE297` |
| `outputs/q-12-audit-policy-decision-closure.md` | 8,475 | `FE8138131E484AE594747E6C27B4E1D8474CE5466B9159BF90E15607AD90A8AF` |
| `outputs/q-12-audit-policy-decision-proposal.md` | 17,480 | `91885B83E9F1C9141696D81B9A5EAB06A670286901EF2C44E6050C5CDAFED8EB` |
| `outputs/registration-link-visibility-fix-report.md` | 1,584 | `A37F101F198C7B492D4DB80D69099F276F595297A4618E06877D9AFA49946570` |

</details>

<details><summary>Original destination files · 20 unchanged</summary>

| Original path | Bytes | SHA-256 before and after |
|---|---:|---|
| `.gitignore` | 456 | `4BADB8D67A7CD932DB92AC2D1221A3159BAFB4E1A845644ED682ACC48435DC6D` |
| `GIT_UPLOAD_PREPARATION_REPORT.md` | 4,490 | `CE239C0ADF4B63564B65F82FB65DD30501E85B5B50EB02997BBE0F45C6BC9783` |
| `New Text Document (2).txt` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `New Text Document (3).txt` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `New Text Document.txt` | 0 | `E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855` |
| `README.md` | 2,111 | `275235C23732E80DB410B1F5BC5CE32FC416668CFB2BBC26AF5B94B3E12654CA` |
| `docs/database/migrations/20261218211807_InitialMvp.Designer.cs` | 38,368 | `D4CDD1211CC3CD6DAA7879B37A0EBBB94385431B37200FCF83BD71174C71BAF8` |
| `docs/database/migrations/20261218211807_InitialMvp.cs` | 34,073 | `441100478C18ABE263E958E4439C09FBA7DFF70A2258653A8ADC4810B375C7DE` |
| `docs/database/migrations/20261219081132_AddDevelopmentUserCredentials.Designer.cs` | 41,133 | `BE1BE403B0B510432D556727E11B6D0F57F52483D9E6FD4DF1F856442F38C9CF` |
| `docs/database/migrations/20261219081132_AddDevelopmentUserCredentials.cs` | 2,741 | `14A3BFFD755CC5E6F0EB0FF97737995FC91B2CD0DEAD9C31845A23F4E5AC2B67` |
| `docs/database/migrations/README.md` | 4,662 | `AC1968C11502FEA2B995CEA28A43ECFE39F473E5419D8C21949CEE769FF5D54F` |
| `docs/database/migrations/VgptDbContextModelSnapshot.cs` | 40,998 | `33A4F452CB922060F7994511209992AFA879368404B2A26CA287FB4E1A873AD8` |
| `docs/database/migrations/vgpt-database-design-review.md` | 10,442 | `FEDDFC9FD2FD8C877AF3945B4D157877862D54EF040DBFAE4A3474C22AE8F8E4` |
| `docs/database/migrations/vgpt-database-design.md` | 27,855 | `7A1A0360CA269F14A2D18B18DA9DAAF0BFA4AB67728FE1B99460EA30EBDBB321` |
| `docs/database/migrations/vgpt-database-screen-mapping.md` | 7,590 | `646C3D60B1C0DB7A505C4193357809D70FD9808E1DDA4CB8B69874A8DB8D524D` |
| `docs/database/migrations/vgpt-entity-relationship-diagram.md` | 7,682 | `D2C5277A6EBCEB8829EA504D6AD6B5A63307DBD91FB73F155EC3B5A15B959FB5` |
| `docs/database/migrations/vgpt-postgresql-ddl-proposal.sql` | 28,359 | `A225F28D3439462197996E958437ACFB0D581D3B67CEFD46B84442CF44E49CDE` |
| `docs/database/migrations/vgpt_complete_database_migration.sql` | 24,619 | `1B9AC9EA3B45CF6A056F43B0EB731C5F8B619AF3F72C41AE95AC79952B69204D` |
| `vGPT_Master_End_to_End_Development_Tracker.docx` | 43,811 | `245CA145A5860351329C6BA4F362E0CD011D12F719C40248D7225587FDD0E0C4` |
| `vgpt_complete_database_migration.sql` | 24,619 | `1B9AC9EA3B45CF6A056F43B0EB731C5F8B619AF3F72C41AE95AC79952B69204D` |

</details>
