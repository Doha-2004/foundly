// Talent dashboard, skills, assessments, browsing and applications

function applyTo(n,pos){if(S.avail!=1)return toast("Set your status to Available first");if(S.apps.some(a=>a.n==n))return toast("You already applied here");S.apps.push({n,pos,st:"Pending"});toast("Application sent to "+n)}

function talentView(v){if(v=="profile")return profilePg("talent");if(v=="edit")return editPg("talent");
if(v=="overview")return `<div class="row sp"><div><h1 style="font-size:32px">Welcome back, Hager</h1><p class="mut">Your verified skills drive founder interest.</p></div><div class="card row"><button class="sw ${S.avail==1?"on":""}" aria-label="Toggle availability" onclick="toggleAv()"></button><div><b>${AV[S.avail-1]}</b><div class="mut">Tap to change</div></div></div></div>
<div class="row sp mt2"><h2>My validated skills</h2><button class="btn sm" onclick="go('talent-skills')">Take new assessment</button></div><div class="grid mt">${skillCards()}</div>
<h2 class="mt2">Founder invites</h2>${invList()}<h2 class="mt2">Recommended projects</h2><div class="mt">${PROJ.slice(0,3).map(projCard).join("")}</div>`;
if(v=="skills")return `<h1 style="font-size:28px">My Skills</h1><p class="mut">Only validated skills are used for matching.</p><div class="grid mt">${skillCards()}</div><button class="btn ghost mt" onclick="addSkill()">+ Add a skill</button>`;
if(v=="browse")return `<h1 style="font-size:28px">Browse projects</h1><p class="mut">Open projects with your match score. Private details stay hidden until you join.</p><div class="cols mt"><aside class="card"><b>Filters</b><label for="q">Keyword</label><input id="q" oninput="filt()" placeholder="Name or role"><label for="fc">Category</label><select id="fc" onchange="filt()"><option value="">All categories</option>${["EdTech","SaaS","Climate"].map(c=>`<option>${c}</option>`).join("")}</select><label for="fs">Max required score: <b id="fv">100</b>%</label><input id="fs" type="range" min="0" max="100" value="100" oninput="filt()" style="min-height:30px;padding:0"><p class="mut mt">Only projects with status Open are shown.</p></aside><div id="pl">${PROJ.map(projCard).join("")}</div></div>`;
return `<h1 style="font-size:28px">Invites & Applications</h1><h2 class="mt">Invitations</h2>${invList()}<h2 class="mt2">My applications</h2>${S.apps.length?S.apps.map((a,i)=>`<div class="card mt row sp"><div><b>${a.n}</b><div class="mut">${a.pos}</div></div><div class="row">${chip(a.st=="Pending"?"● Pending":"✖ Withdrawn",a.st=="Pending"?"warn":"bad")}${a.st=="Pending"?`<button class="btn sm ghost" onclick="S.apps[${i}].st='Withdrawn';R()">Withdraw</button>`:""}</div></div>`).join(""):`<div class="card mt mut">No applications yet. Browse projects and apply.</div>`}`}

function respond(i,a){const x=S.invites.splice(i,1)[0];if(a){S.avail=2;S.team.push(x.p)}toast(a?"Joined "+x.p+" – status updated":"Invitation declined");R()}

function toggleAv(){if(S.avail==2)return toast("You are in a team. Leave it to change status");S.avail=S.avail==1?3:1;R()}

function filt(){const q=$("#q").value.toLowerCase(),c=$("#fc").value,m=+$("#fs").value;$("#fv").textContent=m;$("#pl").innerHTML=PROJ.filter(p=>(p.n+p.pos+p.d).toLowerCase().includes(q)&&(!c||p.c==c)&&+p.min.match(/\d+/)[0]<=m).map(projCard).join("")||`<div class="card mut">No projects match. Clear a filter.</div>`}

function addSkill(){modal(`<h3>Add a skill</h3>${["Node.js","Figma","SQL","Marketing"].map(n=>`<button class="opt" onclick="S.skills.push({n:'${n}',s:0});closeM();toast('Skill added');R()">${n}</button>`).join("")}`)}

function startAssess(i){window._i=i;modal(`<h3>${S.skills[i].n} assessment</h3><p class="mut mt">3 questions · 2 minutes · camera and fullscreen are required in the live version. Tab switches count as violations.</p><p class="mt"><b>The assessment does not guarantee real-world expertise. It provides a standardized validation signal.</b></p><button class="btn full mt" onclick="qn(0,0)">Start assessment</button>`)}

function qn(n,sc){if(n>=QS.length){const p=Math.round(sc/QS.length*100),k=S.skills[_i];if(p>=60){k.s=p;k.l=p>=85?"Advanced":p>=70?"Intermediate":"Basic";k.e="Nov 2027"}return modal(`<h2>${p}% ${p>=60?"Validated":"Not passed"}</h2><p class="mut mt">${p>=60?"Level: "+k.l+" · Expires Nov 2027":"You can retake after 24 hours."}</p><button class="btn full mt" onclick="closeM();R()">Done</button>`)}
const q=QS[n];window._n=(o)=>qn(n+1,sc+(o==q[2]?1:0));modal(`<div class="mut">Question ${n+1} of ${QS.length}</div><h3 class="mt">${q[0]}</h3>${q[1].map((o,j)=>`<button class="opt" onclick="_n(${j})">${o}</button>`).join("")}`)}
