// Mock data and application state (replace with API calls when the backend is ready)

const S={avail:1,skills:[{n:"React.js",s:91,l:"Advanced",e:"Oct 2027"},{n:"TypeScript",s:88,l:"Advanced",e:"Sep 2027"},{n:"UI Systems",s:82,l:"Intermediate",e:"Aug 2027"},{n:"Next.js",s:0}],
invites:[{id:1,p:"HealthPulse",pos:"Frontend Core",by:"Marcus Vance"}],apps:[],sent:[],blocked:{},team:[],cmp:[],role:null};

const PROJ=[{n:"EduConnect",d:"Adaptive collaborative learning engine",pos:"Frontend Lead",m:88,min:"React ≥ 80%",c:"EdTech"},{n:"KineticOS",d:"Collaborative workspace for async teams",pos:"Design Technologist",m:93,min:"UI Systems ≥ 75%",c:"SaaS"},{n:"Canopy Climate",d:"B2B carbon accounting",pos:"Senior Frontend Architect",m:81,min:"React ≥ 85%",c:"Climate"},{n:"Arborist OS",d:"Sustainable forestry mapping",pos:"UI/UX Lead",m:76,min:"Design ≥ 80%",c:"Climate"}];

const TAL=[{id:1,n:"Sarah K.",r:"Senior Frontend Engineer",x:"Advanced",sk:"React 85%, TypeScript 88%",m:88,a:1},{id:2,n:"Omar T.",r:"Frontend Systems Specialist",x:"Advanced",sk:"React 82%, Tailwind 90%",m:82,a:1},{id:3,n:"Lina M.",r:"Backend Developer",x:"Intermediate",sk:"ASP.NET 79%, SQL 84%",m:74,a:1},{id:4,n:"Karim A.",r:"UI/UX Designer",x:"Intermediate",sk:"Figma 90%, UI Systems 86%",m:69,a:2}];

const USERS=[["Hager Ali","Talent"],["Alex Lin","Founder"],["Sarah K.","Talent"],["Omar T.","Talent"]];

const LOG=["Login – Alex Lin","Match weights updated – Admin","Attempt flagged – Omar T.","Team formed – EduConnect","Role change – Karim A."];

const AV=["Available","Currently in a Team","Not Available"],AVC=["ok","warn","bad"],AVI=["✔","●","✖"];

const NAV={talent:[["overview","🏠","Overview"],["skills","🛡️","My Skills"],["browse","🔎","Projects"],["apps","✉️","Invites & Apps"]],
founder:[["overview","🏠","Overview"],["search","🔎","Find Talent"],["projects","📁","My Projects"],["team","👥","Team"]],
admin:[["overview","📊","Overview"],["users","👤","Users"],["banks","📚","Question Banks"],["audit","🧾","Audit Logs"]]};

const PX=[[4,2],[6,3],[5,2],[4,1]];

Object.assign(S,{me:{talent:{name:"Hager Ali",role:"Frontend Developer",exp:"Advanced",bio:"Frontend developer focused on React and design systems. Looking for an early-stage team."},founder:{name:"Alex Lin",role:"Founder, EduConnect",bio:"Building an adaptive learning platform. Looking for validated frontend and backend talent."}},hist:[{n:"KineticOS",pos:"Design Technologist",st:"Team Formed"}],myProj:[{n:"EduConnect",st:"Open",req:2,apps:3},{n:"NovaFin Ledger",st:"Team Formed",req:3,apps:0}]});

const CAT=[["React.js",312,"Technical"],["JavaScript",287,"Technical"],["ASP.NET Core",164,"Technical"],["SQL",141,"Technical"],["UI/UX",203,"Non-technical"],["Marketing",98,"Non-technical"],["Product",76,"Non-technical"],["DevOps",58,"Technical"]];

const STEPS=[["Validate","Prove each skill with a standardized assessment.",["Pick skills from the admin-managed catalog","Timed exam, randomized questions and options","Fullscreen, camera and tab monitoring","3 attempts per 30 days, 24 hours apart"]],["Trust","A passed attempt becomes a validation on your profile.",["Pass score 60 or higher","Basic 60–69, Intermediate 70–84, Advanced 85–100","Valid for 12 months, reminder 30 days before","Expired skills never count in matching"]],["Match","Founders define positions and the system ranks talent.",["Minimum score, experience and availability per position","Ranked by a weighted match score","Strong, Good and Partial labels","The score recommends, the Founder decides"]],["Team","Invite or apply, accept, then confirm the team.",["Invitations expire after 7 days","Accepted members join the pending list","Confirming the team runs as one transaction","Members switch to Currently in a Team"]]];

const W=[["Skills",40],["Validation",30],["Experience",20],["Availability",10]];

const RULES=[["Pass score","60 out of 100"],["Attempts","3 in any 30 days"],["Wait between attempts","24 hours"],["Validity period","12 months"],["Violation limit","3, then auto-submit and admin review"],["Monitoring","Fullscreen, camera, tab switching"]];

const QS=[["Which hook runs after every render?",["useEffect","useMemo","useRef"],0],["What does a key prop help React do?",["Style lists","Track list items","Fetch data"],1],["State updates in React are…",["Always sync","Batched","Forbidden"],1]];
