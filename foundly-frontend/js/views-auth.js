// Login and register pages and validation

function authPage(reg){return topbar()+`<div class="auth"><section class="band"><h1>Validate, trust, match, then team up.</h1>${teamBoard()}</section><div class="form" onkeydown="if(event.key==='Enter'&&event.target.tagName==='INPUT')submitAuth(${reg})"><h1>${reg?"Create your account":"Welcome back"}</h1>
${reg?`<label for="nm">Full name</label><input id="nm" autocomplete="name"><div class="err" id="e_nm"></div>`:""}
<label for="em">Email</label><input id="em" type="email" autocomplete="email"><div class="err" id="e_em"></div>
<label for="pw">Password</label><input id="pw" type="password" autocomplete="${reg?"new-password":"current-password"}"><div class="err" id="e_pw"></div>
${reg?`<label for="rl">I am a</label><select id="rl"><option value="talent">Talent</option><option value="founder">Founder</option></select>`:""}
<button id="go" class="btn full mt" onclick="submitAuth(${reg})">${reg?"Create account":"Log in"}</button>
<button class="btn ghost full mt" onclick="toast('Google login connects to the API later')">Continue with Google</button>
<p class="mut mt">${reg?"Have an account? <a href='#login'>Log in</a>":"New here? <a href='#register'>Create an account</a>"}</p>
<div class="card mt2"><b>Quick demo</b><div class="row mt"><button class="btn sm ghost" onclick="enter('talent')">Talent</button><button class="btn sm ghost" onclick="enter('founder')">Founder</button><button class="btn sm ghost" onclick="enter('admin')">Admin</button></div></div></div>`}

function submitAuth(reg){let ok=true;const set=(k,m)=>{$("#e_"+k).textContent=m;if(m)ok=false};
if(reg)set("nm",$("#nm").value.trim()?"":"Name is required");
set("em",/^\S+@\S+\.\S+$/.test($("#em").value)?"":"Enter a valid email");
const p=$("#pw").value;set("pw",(!reg||/(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,}/.test(p))&&p?"":"Min 8 characters with upper, lower case and a digit");
if(!ok)return;const r=reg?$("#rl").value:"talent",b=$("#go");b.classList.add("load");b.disabled=true;setTimeout(()=>{if(b.isConnected)enter(r)},500)}

function enter(r){S.role=r;toast("Welcome!");go(r+"-overview")}