// Login and register pages and validation

function authPage(reg){return topbar()+`<div class="auth"><section class="band"><h1>Validate, trust, match, then team up.</h1>${teamBoard()}</section><div class="form" onkeydown="if(event.key==='Enter'&&event.target.tagName==='INPUT')submitAuth(${reg})"><h1>${reg?"Create your account":"Welcome back"}</h1>
${reg?`<label for="nm">Full name</label><input id="nm" autocomplete="name"><div class="err" id="e_nm"></div>`:""}
<label for="em">Email</label><input id="em" type="email" autocomplete="email"><div class="err" id="e_em"></div>
<label for="pw">Password</label><input id="pw" type="password" autocomplete="${reg?"new-password":"current-password"}"><div class="err" id="e_pw"></div>
${reg?`<label for="cp">Confirm password</label><input id="cp" type="password" autocomplete="new-password"><div class="err" id="e_cp"></div>`:""}
${reg?`<label for="rl">I am a</label><select id="rl"><option value="talent">Talent</option><option value="founder">Founder</option></select>`:""}
<div class="err" id="e_form" role="alert"></div>
<button id="go" class="btn full mt" onclick="submitAuth(${reg})">${reg?"Create account":"Log in"}</button>
<button class="btn ghost full mt" onclick="toast('Google login connects to the API later')">Continue with Google</button>
<p class="mut mt">${reg?"Have an account? <a href='#login'>Log in</a>":"New here? <a href='#register'>Create an account</a>"}</p>
<div class="card mt2"><b>Quick demo</b><div class="row mt"><button class="btn sm ghost" onclick="enter('talent')">Talent</button><button class="btn sm ghost" onclick="enter('founder')">Founder</button><button class="btn sm ghost" onclick="enter('admin')">Admin</button></div></div></div>`}

// Change this if the API runs on another address (see the "Now listening on" line of dotnet run).
const API="http://localhost:5000/api/auth";

const FIELD={fullname:"nm",email:"em",password:"pw",confirmpassword:"cp"};

const showErr=(k,m)=>{const e=$("#e_"+k);if(e)e.textContent=m};

async function submitAuth(reg){const b=$("#go");if(b.disabled)return;let ok=true;const set=(k,m)=>{showErr(k,m);if(m)ok=false};
showErr("form","");
const email=$("#em").value.trim(),password=$("#pw").value;
if(reg)set("nm",$("#nm").value.trim().length>=2?"":"Enter your full name (2 characters or more)");
set("em",/^\S+@\S+\.\S+$/.test(email)?"":"Enter a valid email");
if(reg){set("pw",/(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,}/.test(password)?"":"Min 8 characters with upper, lower case and a digit");
set("cp",$("#cp").value===password?"":"Passwords do not match")}else set("pw",password?"":"Enter your password");
if(!ok)return;
const body=reg?{fullName:$("#nm").value.trim(),email,password,confirmPassword:$("#cp").value,role:$("#rl").value}:{email,password};
b.classList.add("load");b.disabled=true;
try{const res=await fetch(API+(reg?"/register":"/login"),{method:"POST",headers:{"Content-Type":"application/json"},body:JSON.stringify(body),signal:AbortSignal.timeout(15000)});
const data=await res.json().catch(()=>({}));
if(!b.isConnected)return; // the user left the page while waiting
if(res.ok&&data.role)return signIn(data);
if(res.status==409)showErr("em",data.detail||"An account with this email already exists.");
else if(data.errors)Object.entries(data.errors).forEach(([k,v])=>{const f=FIELD[k.toLowerCase()];showErr(f||"form",v[0])});
else showErr("form",data.detail||"Something went wrong. Please try again.")}
catch(e){if(b.isConnected)showErr("form","Cannot reach the server. Make sure the API is running, then try again.")}
b.classList.remove("load");b.disabled=false}

function signIn(u){const r=u.role.toLowerCase();if(S.me[r])S.me[r].name=u.fullName;enter(r)}

function enter(r){S.role=r;toast("Welcome!");go(r+"-overview")}