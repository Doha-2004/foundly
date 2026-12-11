// Helpers: DOM, toast/modal, icons, logo, chips, theme toggle, dropdowns

const $=s=>document.querySelector(s);

const esc=s=>String(s).replace(/[&<>"]/g,c=>({"&":"&amp;","<":"&lt;",">":"&gt;",'"':"&quot;"}[c]));

function toast(m){document.querySelectorAll(".toast").forEach(t=>t.remove());const t=document.createElement("div");t.className="toast";t.textContent=m;document.body.appendChild(t);setTimeout(()=>t.remove(),2200)}

function modal(h){closeM();const m=document.createElement("div");m.className="modal";m.id="mod";m.onclick=e=>{if(e.target===m)closeM()};m.innerHTML="<div>"+h+"</div>";document.body.appendChild(m)}

function closeM(){const m=$("#mod");if(m)m.remove()}

function ask(msg,fn){window._c=fn;modal(`<h3>Are you sure?</h3><p class="mut mt">${msg}</p><div class="row mt"><button class="btn bad" onclick="closeM();_c()">Confirm</button><button class="btn ghost" onclick="closeM()">Cancel</button></div>`)}

const go=h=>{location.hash=h};

const P={home:'M3 11l9-8 9 8M5 10v10h5v-6h4v6h5V10',shield:'M12 3l8 3v6c0 5-3.5 8-8 9-4.5-1-8-4-8-9V6z',search:'M11 4a7 7 0 100 14 7 7 0 000-14zM21 21l-5-5',mail:'M3 6h18v12H3zM3 7l9 7 9-7',user:'M12 4a4 4 0 100 8 4 4 0 000-8zM4 21c0-4 4-6 8-6s8 2 8 6',book:'M5 4h11a3 3 0 013 3v13H8a3 3 0 01-3-3zM5 17a3 3 0 013-3h11',doc:'M6 3h9l4 4v14H6zM14 3v5h5M9 13h7M9 17h7',folder:'M3 6h6l2 2h10v11H3z',users:'M9 11a3.5 3.5 0 100-7 3.5 3.5 0 000 7zM2 20c0-3.5 3-5.5 7-5.5s7 2 7 5.5M17 4.5a3.5 3.5 0 010 6.5M19 15c2 .6 3 2.2 3 4.5',check:'M5 12.5l4.5 4.5L19 7',x:'M6 6l12 12M18 6L6 18',dot:'M12 8a4 4 0 100 8 4 4 0 000-8z',bell:'M6 17V11a6 6 0 0112 0v6l2 2H4zM10 21h4',lock:'M6 11h12v10H6zM8 11V8a4 4 0 018 0v3',target:'M12 3a9 9 0 100 18 9 9 0 000-18zM12 8a4 4 0 100 8 4 4 0 000-8z',chart:'M4 20V10M10 20V4M16 20v-8M22 20H2'};

const ic=n=>`<svg class="ic" viewBox="0 0 24 24" aria-hidden="true"><path d="${P[n]}"/></svg>`;

const NI={overview:"home",skills:"shield",browse:"search",apps:"mail",search:"search",projects:"folder",team:"users",users:"user",banks:"book",audit:"doc"};

const LG=`<img class="lg" alt="Foundly" src="assets/logo.png">`;

const LGB=LG.replace('class="lg"','class="lg big"');

const chip=(t,c="")=>`<span class="chip ${c}">${t.replace(/^\u2714\uFE0F? /,ic("check")+" ").replace(/^\u2716\uFE0F? /,ic("x")+" ").replace(/^\u25CF /,ic("dot")+" ").replace(/^\u{1F6E1}\uFE0F? /u,ic("shield")+" ")}</span>`;

function vbox(r){if(r!="talent")return `<div class="card sbox vbox"><div class="ib">${ic("check")}</div><div><b>Verified account</b><span class="mut">Email confirmed</span></div></div>`;const v=S.skills.filter(k=>k.s),p=v.length?Math.round(v.reduce((a,k)=>a+k.s,0)/v.length):0;return `<div class="card sbox vbox"><div class="ring" style="--p:${p}"><i>${p}</i></div><div><b>Skill score</b><span class="mut">${v.length} of ${S.skills.length} validated</span></div></div>`}

const avBadge=a=>chip(AVI[a-1]+" "+AV[a-1],AVC[a-1]);

const initials=n=>n.split(" ").map(w=>w[0]).join("").slice(0,2);

P.moon='M21 13A9 9 0 1111 3a7 7 0 0010 10z';P.sun='M12 8a4 4 0 100 8 4 4 0 000-8zM12 2v2M12 20v2M4.9 4.9l1.4 1.4M17.7 17.7l1.4 1.4M2 12h2M20 12h2M4.9 19.1l1.4-1.4M17.7 6.3l1.4-1.4';

NAV.talent.push(["profile","","Profile"]);NAV.founder.push(["profile","","Profile"]);NI.profile="user";

function tm(){const d=document.documentElement,n=d.dataset.theme=="dark"?"light":"dark";d.dataset.theme=n;try{localStorage.setItem("fth",n)}catch(e){}R()}

const H=(t,s)=>`<div style="margin:40px 0 16px"><h2>${t}</h2>${s?`<p class="mut">${s}</p>`:""}</div>`;

const UL=a=>`<ul class="ck">${a.map(x=>`<li>${ic("check")}<span>${x}</span></li>`).join("")}</ul>`;

P.chev='M6 9l6 6 6-6';

function dd(k){const m=$("#dd-"+k),o=m.classList.contains("open");document.querySelectorAll(".ddm.open").forEach(x=>x.classList.remove("open"));if(!o)m.classList.add("open")}

document.addEventListener("click",e=>{if(!e.target.closest(".dd"))document.querySelectorAll(".ddm.open").forEach(x=>x.classList.remove("open"))});

document.addEventListener("keydown",e=>{if(e.key=="Escape")document.querySelectorAll(".ddm.open").forEach(x=>x.classList.remove("open"))});
