#Requires -Version 7.2
[CmdletBinding()]
param(
 [string]$CertificateDirectory = "$env:USERPROFILE\Documents\Codex\2026-12-16\we-are-starting-the-vgpt-agentic\vGPT\frontend\v-gpt-console\certificates",
 [string]$Browser = "C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe",
 [string]$Psql = 'C:\Program Files\PostgreSQL\19\bin\psql.exe'
)
$ErrorActionPreference='Stop'
$db='vgpt_q04_test_1a377f93'
$root=(Resolve-Path "$PSScriptRoot\..\..").Path
$front="$root\frontend\v-gpt-console"
$dest=Join-Path $root ("outputs\q04-browser-acceptance\"+(Get-Date -Format 'yyyyMMdd-HHmmss-fff'))
[void](New-Item -ItemType Directory -Path $dest -Force)
$results=[ordered]@{}
foreach($label in 'HTTPS','Database','Accounts','API','Frontend','Edge','Privileged decisions','Privilege changes','Isolation and replay','Visual review'){
 $results[$label]='Not Run'
}
$checks='Login','Cookie','Refresh','User management','Role catalogue','Company access','Project access','Permission matrix','Inbox','Details','CSRF','Logout'
foreach($who in 'Requester','Reviewer'){foreach($c in $checks){$results["$who $c"]='Not Run'}}
$stage='HTTPS'
$rc=2
$server=$web=$runner=$null
try {
if($env:VGPT_DB_NAME -and $env:VGPT_DB_NAME -ne $db){throw 'Unexpected VGPT_DB_NAME'}
if($env:ConnectionStrings__Vgpt){throw 'Clear the inherited connection override in this shell before acceptance.'}

$api=(Resolve-Path "$front\..\..\backend\src\Vgpt.Api").Path
$cert="$CertificateDirectory\localhost.pem"
$key="$CertificateDirectory\localhost-key.pem"
$ring="$env:USERPROFILE\AppData\Local\ASP.NET\DataProtection-Keys"
foreach($file in @($Browser,$Psql,$cert,$key,$ring,"$front\tests\q04-browser.cjs","$front\node_modules\next\dist\bin\next","$api\bin\Debug\net10.0\Vgpt.Api.dll")){
 if(!(Test-Path -LiteralPath $file)){throw "Missing prerequisite $file"}
}
if($env:NODE_TLS_REJECT_UNAUTHORIZED -eq '0'){throw 'Restore normal Node TLS validation first.'}
$leaf=[Security.Cryptography.X509Certificates.X509Certificate2]::new($cert)
$ca=[Security.Cryptography.X509Certificates.X509Certificate2]::new("$env:USERPROFILE\AppData\Local\mkcert\rootCA.pem")
$chain=[Security.Cryptography.X509Certificates.X509Chain]::new()
if(!$chain.Build($leaf)){throw ("Windows certificate chain failed "+($chain.ChainStatus.Status -join ','))}
if($chain.ChainElements[-1].Certificate.Thumbprint -ne $ca.Thumbprint -or $ca.Thumbprint -ne 'BE21AF77CCFB836B8D801F60F725A6E1E5C21D9C'){throw 'Unexpected issuer for localhost'}
if(!$leaf.Verify()){throw 'Windows does not trust this localhost certificate. Verify the issuing local CA under the current Windows account.'}
$node=(Get-Command node.exe).Source
$dotnet=(Get-Command dotnet.exe).Source
if([int](& $node -p 'process.versions.node.split(".")[0]') -lt 24){throw 'Use Node 24 or later.'}
& $node -e "const x=new (require('crypto').X509Certificate)(require('fs').readFileSync(process.argv[1]));if(!x.checkHost('localhost'))process.exit(1)" $cert
if($LASTEXITCODE){throw 'Missing localhost certificate name'}
$results.HTTPS='Passed'
$stage='Database'
$secretId=([xml](Get-Content "$api\Vgpt.Api.csproj" -Raw)).Project.PropertyGroup.UserSecretsId
$secrets=Get-Content "$env:APPDATA\Microsoft\UserSecrets\$secretId\secrets.json" -Raw | ConvertFrom-Json
if(!$secrets.VGPT_DB_USER -or !$secrets.VGPT_DB_PASSWORD){throw 'Missing VGPT_DB_USER or VGPT_DB_PASSWORD in Vgpt.Api User Secrets.'}
function Start-IsolatedProcess($exe,$directory,$arguments,$settings){
 $info=[Diagnostics.ProcessStartInfo]::new($exe)
 $info.WorkingDirectory=$directory
 $info.UseShellExecute=$false
 $info.CreateNoWindow=$true
 if($arguments -contains '-'){ $info.RedirectStandardInput=$true; $info.RedirectStandardOutput=$true }
 foreach($argValue in $arguments){$info.ArgumentList.Add($argValue)}
 foreach($name in @($info.Environment.Keys)){
  if($name -match '^(VGPT_|Q04|Q11|PG|ConnectionStrings|Kestrel|ASPNETCORE_|DOTNET_ENVIRONMENT|NODE_OPTIONS|NODE_ENV|NODE_EXTRA_CA_CERTS)'){[void]$info.Environment.Remove($name)}
 }
 foreach($item in $settings.GetEnumerator()){$info.Environment[$item.Key]=[string]$item.Value}
 return [Diagnostics.Process]::Start($info)
}
function Wait-LocalHttps($process,$url){
 for($i=0;$i -lt 60;$i++){
  if($process.HasExited){throw "Service exited before $url became ready"}
  try{
   $response=Invoke-WebRequest -Uri $url -TimeoutSec 3 -MaximumRedirection 0 -NoProxy
   if($response.StatusCode -eq 200){Write-Host "200 $url";return}
  }catch{if($_.Exception.ToString() -match 'certificate|SSL connection'){throw "TLS failed for $url"}}
  Start-Sleep -Seconds 1
 }
 throw "Timeout waiting for $url"
}
$results.Database='Not Run'
$names=@('q04-requester','q04-reviewer')


if($names[0] -eq $names[1]){throw 'Two independent accounts required.'}
foreach($n in $names){if($n -notmatch '^[a-zA-Z0-9_.-]{3,64}$' -or $n -eq $secrets.VGPT_LOCAL_AUTH_USERNAME){throw 'Use registered isolated usernames only.'}}
$sql=@'
WITH actors AS (
 SELECT u.id,c.username_normalized FROM users u JOIN development_user_credentials c ON c.user_id=u.id
 WHERE u.status='active' AND u.identity_issuer='https://vgpt.local-development.invalid/'
 AND c.username_normalized IN (upper(:'req'),upper(:'rev'))
), authority AS (
 SELECT a.id,p.tenant_id,p.id AS project_id,g.permission_key
 FROM actors a JOIN tenant_memberships t ON t.user_id=a.id AND t.status='active'
 JOIN tenants org ON org.id=t.tenant_id AND org.status='active'
 JOIN project_memberships m ON m.tenant_id=t.tenant_id AND m.user_id=a.id AND m.status='active'
 JOIN projects p ON p.tenant_id=m.tenant_id AND p.id=m.project_id AND p.status='active' AND p.archived_at IS NULL
 JOIN project_membership_roles r ON r.membership_id=m.id AND r.project_id=p.id AND r.tenant_id=p.tenant_id
 JOIN role_permission_grants g ON g.role_id=r.role_id AND g.tenant_id=p.tenant_id AND g.project_id=p.id
 WHERE g.scope_type='project' AND g.revoked_at IS NULL AND g.permission_key IN ('rbac.role.assign','rbac.permission.grant')
 GROUP BY a.id,p.tenant_id,p.id,g.permission_key HAVING bool_and(g.effect='allow')
)
SELECT current_database(),(SELECT count(*) FROM actors),
 (SELECT count(*) FROM "__EFMigrationsHistory" WHERE "MigrationId" IN ('20261218211807_InitialMvp','20261219081132_AddDevelopmentUserCredentials','20261221213405_AddQ04PermissionDefinitionsAndGrantScoping','20261222001507_Q04PersistedApprovalWorkflow','20261222005253_Q04ApprovalReviewerAssignments')),
 EXISTS(SELECT 1 FROM authority GROUP BY tenant_id,project_id,permission_key HAVING count(distinct id)=2);
'@
$oldPassword=$env:PGPASSWORD
$oldOptions=$env:PGOPTIONS
try{
 $env:PGPASSWORD=$secrets.VGPT_DB_PASSWORD
 $env:PGOPTIONS='-c default_transaction_read_only=on -c search_path=public'
 $check=$sql | & $Psql -X -w -At -v ON_ERROR_STOP=1 -v "req=$($names[0])" -v "rev=$($names[1])" -h 127.0.0.1 -p 5432 -U $secrets.VGPT_DB_USER -d $db
 if($LASTEXITCODE -ne 0 -or "$check" -notmatch "^vgpt_q04_test_1a377f93\|[012]\|5\|[tf]$"){throw 'Unexpected database or migration history'}
 $results.Database='Passed'
 $stage='Accounts'
 if($check -notlike '*|2|*'){throw 'Missing active dedicated Development usernames q04-requester and q04-reviewer. Provision through approved isolated setup only.'}
 $results.Accounts='Passed'
 $results['Privileged decisions']='Blocked - Q-11 reviewer authority and controlled pending request required'
 $results['Privilege changes']='Blocked - no live execution authority enabled'
 $results['Isolation and replay']='Blocked - requires approved scoped scenarios'
 if($check -notlike '*|t'){$results['Privileged decisions']='Blocked - no shared exact project authority'}
}finally{$env:PGPASSWORD=$oldPassword;$env:PGOPTIONS=$oldOptions}

$stage='API'
$ports=[Net.NetworkInformation.IPGlobalProperties]::GetIPGlobalProperties().GetActiveTcpListeners().Port
if(7443 -in $ports -or 3443 -in $ports -or 3000 -in $ports){throw 'Existing local server on 7443, 3443 or 3000. Cannot prove its database binding.'}
$server=Start-IsolatedProcess $dotnet $api @('bin/Debug/net10.0/Vgpt.Api.dll','--urls','https://localhost:7443') @{
 ASPNETCORE_ENVIRONMENT='Development'
 DOTNET_ENVIRONMENT='Development'
 VGPT_DB_NAME=$db
 VGPT_DB_HOST='127.0.0.1'
 VGPT_DB_PORT='5432'
 VGPT_DB_USER=$secrets.VGPT_DB_USER
 VGPT_DB_PASSWORD=$secrets.VGPT_DB_PASSWORD
 ConnectionStrings__Vgpt="Host=127.0.0.1;Port=5432;Database=$db"
 Kestrel__Certificates__Default__Path=$cert
 Kestrel__Certificates__Default__KeyPath=$key
 DataProtection__KeyRingPath=$ring
 Authentication__DevelopmentTestMode='false'
 Q04__PrivilegedExecutionEnabled='false'
 Q11__AuthorityConfigurationEstablished='false'
 VGPT_LOCAL_AUTH_SIGNING_KEY=[Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(64))
 Logging__LogLevel__Default='Warning'
}
Wait-LocalHttps $server 'https://localhost:7443/health'
Wait-LocalHttps $server 'https://localhost:7443/health/ready'
$results.API='Passed'
$stage='Frontend'
$web=Start-IsolatedProcess $node $front @('--use-system-ca','node_modules/next/dist/bin/next','dev','--hostname','localhost','--port','3443','--experimental-https','--experimental-https-cert',$cert,'--experimental-https-key',$key) @{
 VGPT_BACKEND_ORIGIN='https://localhost:7443'
 NODE_EXTRA_CA_CERTS="$env:USERPROFILE\AppData\Local\mkcert\rootCA.pem"
}
Wait-LocalHttps $web 'https://localhost:3443/login'
$unauth=Invoke-WebRequest 'https://localhost:3443/bff/auth/me' -SkipHttpErrorCheck -MaximumRedirection 0 -NoProxy
if($unauth.StatusCode -ne 401){throw 'Anonymous session was not rejected'}
$results.Frontend='Passed'
$stage='Edge'
# Extend the repository runner in memory, keeping passwords out of child environments and disk.
$source=Get-Content -Raw "$front\tests\q04-browser.cjs"
$helpers=@'
  let id=0;
  const record = label=>console.log("PASS "+label);
  const cdp=(method,params={})=>new Promise((resolve,reject)=>{
    const n=++id;
    const timeout=setTimeout(()=>reject(Error("CDP timeout")),15000);
    socket.onmessage=e=>{
      const m=JSON.parse(e.data); if(m.id!==n)return;
      clearTimeout(timeout); if(m.error)reject(Error("CDP failed"));else resolve(m.result);
    };
    socket.send(JSON.stringify({id:n,method,params}));
  });
  async function capture(name){
    await delay(700);
    if(!await evaluate('location.origin==="https://localhost:3443"&&location.pathname==="/administration"&&!document.querySelector("input[type=password]")'))throw Error("Unexpected page");
    const shot=await cdp("Page.captureScreenshot",{format:"png",captureBeyondViewport:true});
    fs.writeFileSync(require("path").join(process.env.Q04_RESULTS,process.env.Q04_ROLE+"-"+name+".png"),Buffer.from(shot.data,"base64"));
    record(name);
  }
'@
$session=@'
  if(!await evaluate('fetch("/bff/auth/me").then(r=>r.ok)'))throw Error("Login failed");
  record("Login");
  const cookies=(await cdp("Network.getCookies",{urls:["https://localhost:3443/"]})).cookies;
  if(!cookies.some(c=>c.name==="__Host-vgpt.session"&&c.secure&&c.httpOnly))throw Error("Cookie failed");
  record("Cookie");
'@
$finish=@'
  await capture("Inbox");
  if(await evaluate('[...document.querySelectorAll("button")].some(b=>b.innerText==="Details")')){
    await evaluate('[...document.querySelectorAll("button")].find(b=>b.innerText==="Details").click()');
    await wait('document.body.innerText.includes("Decision history")');
    await capture("Details");
  }
  const csrf=await evaluate('fetch("/bff/auth/logout",{method:"POST",headers:{"Content-Type":"application/json"},body:"{}"}).then(r=>r.status)');
  if(csrf!==400||!await evaluate('fetch("/bff/auth/me").then(r=>r.ok)'))throw Error("CSRF failed");
  record("CSRF");
  const logout=await evaluate('(async()=>{const t=await (await fetch("/bff/auth/csrf")).json();return (await fetch("/bff/auth/logout",{method:"POST",headers:{"Content-Type":"application/json","X-VGPT-CSRF":t.requestToken},body:"{}"})).ok && (await fetch("/bff/auth/me")).status===401})()');
  if(!logout)throw Error("Logout failed");
  record("Logout");
  socket.close();
'@
$nav='await evaluate(''location.href="/administration"'');'
foreach($marker in $nav,'let id=0;','console.log(name,"selected");','socket.close();','run().catch','for(const name of ['){
 if(!$source.Contains($marker)){throw 'Browser runner changed. Review instrumentation.'}
}
$source=$source.Replace('let id=0;',$helpers).Replace($nav,$session+[Environment]::NewLine+$nav)
$source=$source.Replace('for(const name of [','record("Refresh"); for(const name of [').Replace('console.log(name,"selected");','await capture(name);').Replace('socket.close();',$finish)
$source=$source.Replace('console.error(e.message);process.exitCode=1','process.exit(1)')
$source=$source.Replace('process.env.Q04_TEST_PASSWORD','pass').Replace('async function run(){','async function run(pass){').Replace('run().catch','require("readline").createInterface({input:process.stdin}).once("line",line=>run(JSON.parse(line)).catch')
$source=$source.TrimEnd().TrimEnd(';')+');'
foreach($i in 0,1){
 $who=@('Requester','Reviewer')[$i]
 $stage="$who Login"
 if($server.HasExited -or $web.HasExited){throw 'Isolated server stopped'}
 $pw=Read-Host "Password for $($names[$i])" -AsSecureString
 try{
  $runner=Start-IsolatedProcess $node $front @('-e',$source,'-') @{
   Q04_BROWSER=$Browser
   Q04_TEST_USER=$names[$i]
   Q04_ISOLATED_DATABASE=$db
   Q04_RESULTS=$dest
   Q04_ROLE=$who
  }
  $runner.StandardInput.WriteLine((ConvertTo-Json -Compress -InputObject ([Net.NetworkCredential]::new('',$pw).Password)))
  $runner.StandardInput.Close()
 }finally{$pw.Dispose()}
 $read=$runner.StandardOutput.ReadToEndAsync()
 if(!$runner.WaitForExit(150000)){throw 'Edge verification timeout'}
 foreach($line in ($read.Result -split '\r?\n')){
  if($line -match '^PASS (.+)$' -and $Matches[1] -in $checks){$results["$who $($Matches[1])"]='Passed'; $results.Edge='Passed'}
 }
 if($runner.ExitCode -ne 0 -or $results["$who Logout"] -ne 'Passed'){
  $results["$who journey"]='Failed - browser checkpoint failed or browser startup unavailable'
  $rc=1
 }
}
}catch{
 $results[$stage]='Blocked - '+$_.Exception.Message.Split([Environment]::NewLine)[0]
}finally{
 foreach($proc in $runner,$web,$server){if($proc -and !$proc.HasExited){$proc.Kill($true)}}
 $results | ConvertTo-Json | Set-Content "$dest\results.json"
 @("Q-04 acceptance remains Blocked. Exit $rc. Test target $db.","Tabs indicate navigation only. Inspect screenshots and verify search, details, filtering, accessibility, status and scope manually. No privileged writes attempted.") + @($results.GetEnumerator() | ForEach-Object {"$($_.Key) - $($_.Value)"}) | Set-Content "$dest\summary.txt"
 Get-Content "$dest\summary.txt"
 Write-Host "Evidence $dest"
}
exit $rc

