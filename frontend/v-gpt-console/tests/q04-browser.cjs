// Read-only browser smoke check. Supply a dedicated isolated member account.
const {spawn} = require("node:child_process");
const fs = require("node:fs");
const profile = fs.mkdtempSync(require("node:path").join(require("node:os").tmpdir(),"q04-"));
const delay = ms => new Promise(resolve=>setTimeout(resolve,ms));
async function run(){
 const child = spawn(process.env.Q04_BROWSER || "C:/Program Files/Google/Chrome/Application/chrome.exe",
  ["--headless","--remote-debugging-port=0","--user-data-dir="+profile,"about:blank"],{stdio:"ignore"});
 try {
  const file=profile+"/DevToolsActivePort";
  for(let i=0;i<80&&!fs.existsSync(file);i++) await delay(100);
  if(!fs.existsSync(file)) throw Error("No DevToolsActivePort. Browser exit "+child.exitCode);
  const port=fs.readFileSync(file,"utf8").split("\n")[0].trim();
  const pages=await (await fetch("http://127.0.0.1:"+port+"/json/list")).json();
  const socket=new WebSocket(pages.find(p=>p.type==="page").webSocketDebuggerUrl);
  await new Promise(resolve=>socket.onopen=resolve);
  let id=0;
  const evaluate=expression=>new Promise((resolve,reject)=>{
   socket.onmessage=e=>{const msg=JSON.parse(e.data);if(msg.id===id)resolve(msg.result?.result?.value)};
   socket.send(JSON.stringify({id:++id,method:"Runtime.evaluate",params:{expression,awaitPromise:true,returnByValue:true}}));
   setTimeout(()=>reject(Error("Browser timeout")),8000).unref();
  });
  const wait=async test=>{for(let i=0;i<80;i++){if(await evaluate(test))return;await delay(150)}throw Error("Browser checkpoint failed")};
  if(process.env.Q04_ISOLATED_DATABASE!=="vgpt_q04_test_1a377f93"||!process.env.Q04_TEST_USER||!process.env.Q04_TEST_PASSWORD)throw Error("Isolated host and member credentials required");
  await evaluate('location.href="https://localhost:3443/login"');
  await wait('location.origin==="https://localhost:3443" && !!document.querySelector("#local-username")');
  await evaluate('(()=>{const fields=[document.querySelector("#local-username"),document.querySelector("input[type=password]")];const values='+JSON.stringify([process.env.Q04_TEST_USER,process.env.Q04_TEST_PASSWORD])+';fields.forEach((el,i)=>{Object.getOwnPropertyDescriptor(HTMLInputElement.prototype,"value").set.call(el,values[i]);el.dispatchEvent(new Event("input",{bubbles:true}))});fields[0].form.requestSubmit()})()');
  await wait('location.pathname==="/"');
  await evaluate('location.href="/administration"');
  await wait('document.querySelectorAll("[role=tab]").length>=5');
  await evaluate("location.reload()");
  await delay(1000);
  await wait('document.querySelectorAll("[role=tab]").length>=5 && fetch("/bff/auth/me").then(r=>r.ok)');
  for(const name of ["User management","Company access","Project access","Role catalogue","Permission matrix"]){
   await evaluate('[...document.querySelectorAll("[role=tab]")].find(b=>b.innerText==='+JSON.stringify(name)+').click()');
   await wait('document.querySelector("[role=tab][aria-selected=true]")?.innerText==='+JSON.stringify(name));
   console.log(name,"selected");
  }
  await wait('!!document.querySelector(".role-permission-matrix h3") && fetch("/bff/api/approvals").then(r=>r.ok)');
  socket.close();
 } finally { child.kill(); }
}
run().catch(e=>{console.error(e.message);process.exitCode=1});
