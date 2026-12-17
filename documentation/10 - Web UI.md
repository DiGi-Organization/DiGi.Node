# 10 — Web UI (Settings tabs: Account, AI Integration, Nodes)

**Owner decision (Q1, 2026-12-16):** Settings is split into tabs: **Account**, **AI Integration** and **Nodes**. The
machine list, running a script and the job list live in the **Nodes** tab. There is no separate `/nodes` page.

Owners follow the access-token precedent (`Coding - WebAPI Access Tokens.md` §1, §4):

| Part | Owner |
|---|---|
| Page routes `/settings/{tab}` (sign-in redirect, tab whitelist) | `DiGi.User.WebAPI.UI/…/Classes/Controller/UserController.cs`, which already serves `/settings` |
| Relay routes `user/nodes...` (cookie → `Bearer` upstream, JSON-only POST) | the same controller library (`UserController` or a sibling `NodeController`) |
| Script `digiUser.setupNodes(sectionId)`, `digiUser.setupNodeJobs(sectionId)`, `digiUser.setupNodePairing(sectionId)`, `digiUser.setupNodeSharing(sectionId)` | `DiGi.User.WebAPI.UI/wwwroot/js/user.js`, copied to hosts by `CopyUserAssets`. **Never forked** |
| Markup and style: one view per tab plus the tab bar partial | The host: `DiGi.GIS.WebAPI.UI/Views/User/Settings*.cshtml`, `_SettingsTabs.cshtml`, `gis-theme.css` |
| Upstream routes | `DiGi.Node.WebAPI` `node/user/...` ([04 §6](04%20-%20Node%20Protocol.md#6-user-facing-routes-session-jwt-only-authorize)) |

## 1. Settings structure
### 1.1 Tabs and their content
| Tab | URL | Content | Today |
|---|---|---|---|
| **Account** | `/settings/account` | Profile (first and last name), later password, sessions and account deletion | The hero card of today's `Settings.cshtml` |
| **AI Integration** | `/settings/ai` | **Personal access tokens** (moved here: they exist so that scripts and AI models can call the API as the user); later the AI Assistant preferences (provider disclosure, history) and, in stage 3, the per-user switch "Let the assistant create node scripts" (shown only to users in its allowlist) | The access-token card of today's `Settings.cshtml` |
| **Nodes** | `/settings/nodes` | Machines, Run a calculation, Jobs; stage 2 adds My scripts (§2) | New |

`/settings` itself answers **302 → `/settings/account`**, so the existing navigation link (`~/settings` in the GIS
layout) and any bookmark keep working.

### 1.2 Tabs are pages, not client-side switching
Each tab is its own server route and its own view; the tab bar is a row of links (`<nav>` with
`aria-current="page"` on the active one), styled as tabs. Reasons:
- **Deep links:** the tray opens `/settings/nodes/pair?code=…` straight into the right tab; a job link in a
  notification opens `/settings/nodes?job=<id>`.
- **Sign-in round trip:** an expired session redirects to `/login?returnUrl=/settings/nodes`, and the user lands back
  on the same tab. Today's `Settings()` action builds `returnUrl` from the fixed `~/settings`; the new actions pass
  their own path.
- **Only what is visible runs:** each page calls only its own `digiUser.setup*` functions, so the Nodes polling
  (§2) never runs on the Account tab.
- Refresh, back button and middle-click behave as users expect, with no JavaScript tab state.

### 1.3 Routes (DiGi.User.WebAPI.UI)
| Route | Action | View (resolved by the host) |
|---|---|---|
| `GET /settings` | 302 → `/settings/account` | — |
| `GET /settings/account` | sign-in check → view | `Views/User/SettingsAccount.cshtml` |
| `GET /settings/ai` | sign-in check → view | `Views/User/SettingsAI.cshtml` |
| `GET /settings/nodes` | sign-in check → view | `Views/User/SettingsNodes.cshtml` |
| `GET /settings/nodes/pair?code=` | sign-in check → the Nodes view in pairing mode | `Views/User/SettingsNodes.cshtml` (model flag) |

- One public action per route, each with a unique route name (`UserController_SettingsAccount`, …), as
  `Coding - WebAPI Contracts.md` requires.
- **A host that does not offer a tab:** the action checks the view exists (`ICompositeViewEngine.FindView`) and answers
  **404**, never a 500 from a missing view. DiGi.WebAPI.UI (`digi.digiproject.uk`) offers only **Account** for now: its
  current `Settings.cshtml` becomes `SettingsAccount.cshtml`, and its tab bar shows a single tab (or none; host choice).
  Whether `digi.digiproject.uk` gets AI Integration and Nodes too is Q24 in [13](13%20-%20Decisions%20and%20Open%20Questions.md).
- The tab bar partial `_SettingsTabs.cshtml` is **host markup** (it lists the tabs the host has), not part of the
  library.

### 1.4 Guideline impact
`Coding - WebAPI Access Tokens.md` §1 and §4 name the GIS host's `Views/User/Settings.cshtml` as the page of the token
card. When the split lands, that guideline is updated in the same change (through the `digi-guideline-change`
workflow): the card moves to `SettingsAI.cshtml`, and the `data-role` hooks and `digiUser.setupAccessTokens('<section
id>')` stay as they are.

## 2. Nodes tab
```
┌ Settings ─────────────────────────────────────────────────────────────┐
│  Account │ AI Integration │ [Nodes]                                    │
├ Machines ─────────────────────────────────────── [Download DiGi Node] ┤
│ Run DiGi calculations on your own computers.                           │
│ ● Studio workstation (JAKUB-WS)   0.1.3   Available        2 s ago  🗑 │
│ ● Laptop (JAKUB-XPS)              0.1.3   Busy · Solar 35 % 4 s ago  🗑 │
│ ● Office PC (DESK-02)             0.1.1   Unavailable      3 d ago  🗑 │
│ ● Render box (RB-1)               0.0.9   Update required  1 m ago  🗑 │
│   Shared with 2 people  [Share…]                                       │
│ [Connect a machine…]                                                   │
├ Shared with me ────────────────────────────────────────────────────────┤
│ ● GPU rig — shared by Anna K.     0.1.3   Available              [Leave]│
│ Invitation: Marek W. shares 'Office server'          [Accept] [Decline]│
├ Run a calculation ─────────────────────────────────────────────────────┤
│ Script   [Solar radiation — buildings (1.0.0)        ▼]               │
│          Computes surface solar radiation for buildings in counties.   │
│ County   [1201 Kraków ×] [+]        Radii [0, 50, 100]                 │
│ Skip existing [x]                                                      │
│ Machine  [Any of my machines ▼]                     [Run]              │
├ Jobs ──────────────────────────────────────────────────────────────────┤
│ Solar radiation   Laptop     ██████░░░░ 35 %  4,210/12,000  [Cancel]   │
│ Verification      Studio     ✓ Succeeded   12 min   [Result] [Log]     │
│ Solar radiation   Office PC  ⏸ Waiting for Office PC to reconnect (8 min)│
│ Solar radiation   Desk       ✗ Expired (machine went offline) [Run again]│
└────────────────────────────────────────────────────────────────────────┘
```

### 2.1 Machines (brief F2)
- Columns: **name** (display name, with the Windows name in brackets when they differ), **tray version**, **status**
  with a coloured dot ([04 §3](04%20-%20Node%20Protocol.md#3-heartbeat-and-status)), **last seen** (relative), and a
  **delete** icon.
- Hover or expand a row: OS, CPU count, memory, GPU, sandbox check, paired date, last country.
- Delete asks "Remove 'Laptop'? It will stop running jobs immediately and must be connected again to come back.", then
  `POST user/nodes/remove` → upstream `DELETE node/user/nodes?id=`. The relay uses POST for removal, as it does for
  `user/accesstokens/revoke`, so every state change keeps the JSON-only CSRF defence.
- **Pairing approval:** `/settings/nodes/pair?code=XXXX-XXXX` (opened by the tray) or the "Connect a machine…" field.
  It shows the requesting machine name, OS and country, plus "Is this your machine?" [Connect] [Cancel]
  ([04 §2.1](04%20-%20Node%20Protocol.md#21-rules)).
- Empty state: "No machines yet. Download DiGi Node, install it, and click Connect." with the Download button.
- Under each own machine: "Shared with N people" and **Share…** (§2.4). Below the own machines, **Shared with me**
  lists machines other accounts shared with the caller (display name, owner's name, status, version, CPU and memory,
  **Leave**), and pending invitations with **Accept** and **Decline**. A shared machine whose owner has not allowed
  shared jobs in the tray shows "Waiting for the owner to allow shared jobs" ([15 §3.1](15%20-%20Shared%20Nodes.md#31-consent-at-the-machine)).
- Status texts include the two connection states of [16 §9](16%20-%20Interruptions%20and%20Slow%20Networks.md#9-node-status-with-an-unreliable-connection):
  "Busy · connection delayed" and "Unavailable · job waiting (8 min)".

### 2.2 Run a calculation (stage 1)
- The **run form is generated from the package's parameter schema** (integer, number, string, boolean, enum,
  array-of-integer; a county picker when the schema says `"format": "digi-county-id"`). It is validated in the browser,
  on the server and in the package.
- **Machine:** "Any of my machines" (target `OwnNodes`: the server picks among the caller's machines paired more than
  24 h ago), "Any machine I can use" (`AnyAccessibleNode`: also machines shared with the caller), or one named machine,
  grouped under **My machines** and **Shared with me**. Unavailable machines are greyed out. A shared machine is greyed
  out for a script that writes data when the caller did not allow writes on that grant, with the reason on hover
  ([15 §4](15%20-%20Shared%20Nodes.md#4-running-a-job-on-a-shared-node)).
- **Run** sends a client-generated `requestId` and stays disabled until the answer arrives, so a slow connection never
  creates the job twice ([16 §8.6](16%20-%20Interruptions%20and%20Slow%20Networks.md#86-the-web-page-on-a-slow-link)).
- The section is hidden while the user has no machine, with a one-line pointer to Machines above.

### 2.3 Jobs
- Polls `GET user/nodes/jobs` every **3 s while any job is active**, and every 30 s otherwise. Progress is
  `current/total` with a bar, plus the last progress message. **Cancel** → `POST user/nodes/jobs/cancel`.
- The machine list polls `GET user/nodes` every **10 s**. Both stop while the tab is hidden
  (`document.visibilityState`).
- **Slow or broken connection:** polls never overlap (the next one is scheduled when the previous one finished), each
  is aborted after 10 s, and after two failures the section shows "Reconnecting… (updated 40 s ago)" and backs off to
  30 s. The last data stays on screen ([16 §8.6](16%20-%20Interruptions%20and%20Slow%20Networks.md#86-the-web-page-on-a-slow-link)).
- **Interrupted jobs:** "Waiting for <machine> to reconnect (8 min)", then "Queued (resumes from 35 %)" or "Expired
  (machine went offline)" with **Run again**, which starts from the last checkpoint ([16 §3](16%20-%20Interruptions%20and%20Slow%20Networks.md#3-job-states-with-interruptions)).
  Details list the claim history: which machine ran the job, when it went offline, and how it resumed.
- A member's job cancelled by the machine's owner shows "Cancelled by the machine's owner".
- **Details** (expanding row, or `/settings/nodes?job=<id>`): result JSON (in a collapsed tree, using the existing
  `json-tree.js` from the shared web assets), the last 200 log lines (rendered with `textContent` only), timings, the
  machine, and the package name, version and hash.
- The list shows the newest 20 jobs, with "Show more" (`take`), because a jobs list inside Settings must stay short.

### 2.4 Sharing a machine
Owner side, the **Share…** dialog of an own machine ([15 §3](15%20-%20Shared%20Nodes.md#3-granting-access)):
- An e-mail field and the grant options: "Allow their own scripts (stage 2)" (`allowUserPackages`, off) and "Longest
  job" (`maxJobMinutes`, empty = the script's limit). **Invite** always answers "Invitation sent. If this address has a
  DiGi account, they will see it in Settings → Nodes", whether or not it does.
- The member list: each member's e-mail, options and last served time, pending invitations with their expiry, and
  **Remove** on each.
- "Jobs on this machine": every job on the machine, the members' included, with package, account, status, progress and
  times; **Cancel** on each. No input, result or log of a member's job ([15 §7](15%20-%20Shared%20Nodes.md#7-who-sees-what)).
- A note when the tray has not allowed shared jobs yet: "Members' jobs will run once you allow shared jobs in DiGi Node
  on this machine."

Member side, **Accept** opens the disclosure of [15 §8](15%20-%20Shared%20Nodes.md#8-trust-what-a-member-accepts) with
the "Allow jobs on this machine to change data as me" checkbox (off). Accepting needs a fresh session, like pairing
approval.

All of it renders with `textContent` (§5). E-mail addresses of members are shown only to the machine's owner.

## 3. Stage 2 additions: "My scripts" (Nodes tab)
A fourth section in the Nodes tab, below Jobs (or a sub-tab row Machines · Run · Jobs · My scripts if the page grows
too long; decided at stage 2 with real content).
- An editor (a plain `<textarea>` with monospace font at first; Monaco later if it earns its weight). Header fields:
  name, library packages (pick list), capabilities (checkboxes, each with a plain-language explanation).
- **Validate:** `POST user/nodes/scripts/validate` compiles on the server and returns diagnostics with line and column.
  **Save** compiles, analyses and signs, then creates a user package.
- The list shows the user's scripts with version history (each save is a new immutable package; the newest is the
  default). Saved scripts appear in the Run form's Script list under "My scripts".
- A first-run reminder: "The first time this script runs on a machine, DiGi Node will ask on that machine to allow it,
  unless you turned on auto-approve there."

## 4. Stage 3: from the AI Assistant
- The assistant gets server tools: `list_node_packages`, `create_node_script` (validate and save, returning
  diagnostics), `run_node_job` (create a job; **the user must press Run** in a confirmation card, because a job is an
  effect beyond reading), `get_node_job` (status, progress, result). They follow `Coding - AI Assistant.md` §4. They act
  with the user's own session. `create_node_script` is allowlisted per user (`AllowedNodeScriptUserIds`, its own key,
  deny by default, §3.2 there), and the user's own switch lives in the **AI Integration** tab (§1.1).
- Model-written packages are marked `created_by = Assistant` and are **never auto-approved** on a node. They appear in
  My scripts with an "AI" badge.
- Preferred first output form: a **call plan** (a JSON list of allowlisted package invocations). A full script is used
  only when no plan fits ([07 §8](07%20-%20Security.md#8-alternatives-considered)).

## 5. Rendering and security rules for the pages
- Everything from the server is rendered with `textContent`, never `innerHTML`: machine names, script names, log lines
  and results (the same rule `setupAccessTokens` follows). A machine named `<img src=x onerror=…>` renders as text.
- No URL from job output becomes a link automatically.
- 401 → re-login with `returnUrl` set to the current tab. 404 on a relay route means "not deployed yet" (as `user.js`
  does for tokens). 503 → "service unavailable, try again". Each section degrades on its own
  (`Coding - WebAPI Contracts.md`, client checklist).
- Phone layout: the tab bar becomes a horizontally scrollable row (no wrapping, the active tab scrolled into view);
  Machines collapse to name + dot + menu; Jobs collapse to name + bar. Checked in a real browser on desktop and phone
  sizes (`Coding - Browser Testing.md`).

## 6. Relay routes (DiGi.User.WebAPI.UI)
| Relay (browser → host) | Upstream (`api.digiproject.uk`) |
|---|---|
| `GET user/nodes` | `GET node/user/nodes` |
| `POST user/nodes/remove` `{ id }` | `DELETE node/user/nodes?id=` |
| `GET user/nodes/pairing?code=` | `GET node/user/pairings?userCode=` (shows the machine details before approval) |
| `POST user/nodes/pairing/approve` `{ userCode }` | `POST node/user/pairings/approve` |
| `GET user/nodes/packages` | `GET node/user/packages` |
| `POST user/nodes/jobs` | `POST node/user/jobs` |
| `GET user/nodes/jobs?state=&take=` | `GET node/user/jobs` |
| `GET user/nodes/jobs/item?id=` | `GET node/user/jobs/{id}` |
| `POST user/nodes/jobs/cancel` `{ id }` | `POST node/user/jobs/{id}/cancel` |
| `POST user/nodes/scripts/validate`, `POST user/nodes/scripts` (stage 2) | `POST node/user/scripts/validate`, `POST node/user/scripts` |
| `GET user/nodes/download` | 302 to `https://api.digiproject.uk/node/releases/DiGi.Node-win-Setup.exe` |
| `GET user/nodes/access?nodeId=` | `GET node/user/nodes/{id}/access` |
| `POST user/nodes/access` `{ nodeId, email, allowUserPackages, maxJobMinutes }` | `POST node/user/nodes/{id}/access` |
| `POST user/nodes/access/update` `{ nodeId, accessId, … }` | `POST node/user/nodes/{id}/access/{accessId}/update` |
| `POST user/nodes/access/revoke` `{ nodeId, accessId }` | `POST node/user/nodes/{id}/access/{accessId}/revoke` |
| `GET user/nodes/invitations` | `GET node/user/access/invitations` |
| `POST user/nodes/invitations/accept` `{ accessId, allowWrite }` | `POST node/user/access/{accessId}/accept` |
| `POST user/nodes/invitations/decline` `{ accessId }` | `POST node/user/access/{accessId}/decline` |
| `GET user/nodes/machinejobs?nodeId=` | `GET node/user/nodes/{id}/jobs` |
| `POST user/nodes/machinejobs/cancel` `{ nodeId, id }` | `POST node/user/nodes/{nodeId}/jobs/{id}/cancel` |
| `POST user/nodes/jobs/rerun` `{ id }` | `POST node/user/jobs/{id}/rerun` |

The relay passes a 200 body through and mirrors other statuses without a body, as its existing private `Relay()` does.
