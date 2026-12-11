# Foundly – Frontend

Frontend prototype for **Foundly** (Validate → Trust → Match → Team), built from the SRS.
Plain HTML, CSS and JavaScript. No build step and no dependencies. All data is mock data for now.

## Run it in VS Code

1. Open this folder in VS Code (`File > Open Folder`).
2. Install the **Live Server** extension (VS Code will suggest it automatically).
3. Right-click `index.html` and choose **Open with Live Server**.

Without VS Code extensions you can also:

- double-click `index.html`, or
- run `npx serve . -l 5500` (or `npm start`) and open http://localhost:5500

An internet connection is needed only for the Cairo font from Google Fonts. The site falls back to system fonts without it.

## Folder structure

```
foundly-frontend/
├─ index.html            Page shell, loads CSS and scripts
├─ css/styles.css        All styles, light and night themes, responsive rules
├─ assets/               logo.png, favicon.png
├─ js/
│  ├─ data.js            Mock data and app state (replace with API calls later)
│  ├─ utils.js           Helpers, icons, logo, chips, theme toggle, dropdowns
│  ├─ components.js      Top bar, tab shell, cards, footer
│  ├─ views-public.js    Landing page and public pages
│  ├─ views-auth.js      Login and register
│  ├─ views-profile.js   Profile and edit profile pages
│  ├─ views-talent.js    Talent area and the skill assessment
│  ├─ views-founder.js   Founder area: search, compare, invite, confirm team
│  ├─ views-admin.js     Admin area
│  └─ app.js             Router and startup (must load last)
└─ README.md
```

Scripts are classic scripts, not ES modules, so the project also works from `file://`.
They share globals, so **the load order in `index.html` matters**.

## Routes (hash based)

Public: `#home`, `#login`, `#register`, `#talents`, `#projects`, `#how`, `#rules`
Talent: `#talent-overview | skills | browse | apps | profile | edit`
Founder: `#founder-overview | search | projects | team | profile | edit`
Admin: `#admin-overview | users | banks | audit`

On the landing page use **Quick demo** to enter as Talent, Founder or Admin.

## Where to connect the backend

- Replace the arrays and the `S` state in `js/data.js` with API calls (ASP.NET Core Web API + SQL Server per the SRS).
- Actions such as `applyTo`, `respond`, `invite`, `confirmTeam`, `saveMe` and `submitAuth` are the places to call the API.
- Role checks in the UI are for display only. The server must enforce permissions.

## Next steps

- SQL Server script and ASP.NET Core MVC models generated from the ERD.
- Real authentication (JWT and refresh tokens), the assessment engine and notifications.
