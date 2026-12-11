// Router, global listeners and app start. Loaded last.

function R(){const h=location.hash.slice(1)||"home",[a,b]=h.split("-");let html;
if(h=="home")html=home();else if(Object.hasOwn(PUB,h))html=PUB[h]();else if(h=="login"||h=="register")html=authPage(h=="register");
else if(NAV[a]){if(S.role!=a)html=topbar()+`<div class="wrap" style="max-width:460px"><div class="card"><h2>403 – Not allowed</h2><p class="mut mt">This page is for another role.</p><button class="btn full mt" onclick="go('${S.role?S.role+"-overview":"login"}')">Back to dashboard</button></div></div>`;
else html=shell(a,b||"overview",(a=="talent"?talentView:a=="founder"?founderView:adminView)(b||"overview"))}
else html=home();
$("#app").innerHTML=html;window.scrollTo(0,0)}

try{document.documentElement.dataset.theme=localStorage.getItem("fth")||"light"}catch(e){document.documentElement.dataset.theme="light"}

addEventListener("hashchange",R);R();