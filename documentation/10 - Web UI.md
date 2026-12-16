# 10 — Web UI (Machines, Scripts, Jobs)

Owners follow the access-token precedent (`Coding - WebAPI Access Tokens.md` §1, §4):

| Part | Owner |
|---|---|
| Relay routes `user/nodes...` (cookie → `Bearer` upstream, JSON-only POST) | `DiGi.User.WebAPI.UI/…/UserController.cs` (or a sibling `NodeController` in the same library) |
| Script `digiUser.setupNodes(sectionId)`, `digiUser.setupNodeJobs(sectionId)`, `digiUser.setupNodePairing(sectionId)` | `DiGi.User.WebAPI.UI/wwwroot/js/user.js`, copied to hosts by `CopyUserAssets`. **Never forked** |
| Markup and style | The host: `DiGi.GIS.WebAPI.UI/Views/User/Settings.cshtml`, a new `Views/User/Nodes.cshtml`, `gis-theme.css` |
| Upstream routes | `DiGi.Node.WebAPI` `node/user/...` ([04 §6](04%20-%20Node%20Protocol.md#6-user-facing-routes-session-jwt-only-authorize)) |

## 1. Machines card on Settings (brief F2)
```
┌ Machines ─────────────────────────────────────── [Download DiGi Node] ┐
│ Run DiGi calculations on your own computers.                           │
│ ● Studio workstation (JAKUB-WS)   0.1.3   Available        2 s ago  🗑 │
│ ● Laptop (JAKUB-XPS)              0.1.3   Busy · Solar 35 % 4 s ago  🗑 │
│ ● Office PC (DESK-02)             0.1.1   Unavailable      3 d ago  🗑 │
│ ● Render box (RB-1)               0.0.9   Update required  1 m ago  🗑 │
│ [Connect a machine…]  (shows the code field for pairing approval)      │
└────────────────────────────────────────────────────────────────────────┘
```
- Columns: **name** (display name, with the Windows name in brackets when they differ), **tray version**, **status**
  with a coloured dot ([04 §3](04%20-%20Node%20Protocol.md#3-heartbeat-and-status)), **last seen** (relative), and a
  **delete** icon.
- Hover or expand a row: OS, CPU count, memory, GPU, sandbox check, paired date, last country.
- Delete asks "Remove 'Laptop'? It will stop running jobs immediately and must be connected again to come back.", then
  `POST user/nodes/remove` → upstream `DELETE node/user/nodes?id=`. The relay uses POST for removal, as it does for
  `user/accesstokens/revoke`, so every state change keeps the JSON-only CSRF defence.
- Refresh: the list polls `GET user/nodes` every **10 s** while the tab is visible (`document.visibilityState`), and
  stops when hidden.
- **Pairing approval:** `/settings/nodes/pair?code=XXXX-XXXX` (opened by the tray) or the "Connect a machine…" field.
  It shows the requesting machine name, OS and country, plus "Is this your machine?" [Connect] [Cancel]
  ([04 §2.1](04%20-%20Node%20Protocol.md#21-rules)).
- Empty state: "No machines yet. Download DiGi Node, install it, and click Connect." with the Download button.

## 2. `/nodes` page: Scripts and Jobs (stage 1)
The machine list belongs on Settings, as the brief asks. Running and watching work is an activity, not a setting, and a
job list grows. **Recommendation: a separate `/nodes` page** (navigation entry "Compute"), linked from the Machines card
(Q1).

```
┌ Run a calculation ──────────────────────────────────────────────────┐
│ Script   [Solar radiation — buildings (1.0.0)        ▼]             │
│          Computes surface solar radiation for buildings in counties. │
│ County   [1201 Kraków ×] [+]        Radii [0, 50, 100]               │
│ Skip existing [x]                                                    │
│ Machine  [Any available ▼]                          [Run]            │
├ Jobs ───────────────────────────────────────────────────────────────┤
│ Solar radiation   Laptop     ██████░░░░ 35 %  4,210/12,000  [Cancel] │
│ Verification      Studio     ✓ Succeeded   12 min   [Result] [Log]   │
│ Solar radiation   Office PC  ✗ Expired (machine went offline) [Log]  │
└──────────────────────────────────────────────────────────────────────┘
```
- The **run form is generated from the package's parameter schema** (integer, number, string, boolean, enum,
  array-of-integer; a county picker when the schema says `"format": "digi-county-id"`). It is validated in the browser,
  on the server and in the package.
- **Machine:** "Any available" (the server picks among machines paired more than 24 h ago) or one named machine.
  Unavailable machines are greyed out.
- **Jobs list:** polls `GET user/nodes/jobs` every **3 s while any job is active**, and every 30 s otherwise. Progress is
  `current/total` with a bar, plus the last progress message. **Cancel** → `POST user/nodes/jobs/cancel`.
- **Details:** result JSON (in a collapsed tree, using the existing `json-tree.js` from the shared web assets), the last
  200 log lines (rendered with `textContent` only), timings, the machine, and the package name, version and hash.

## 3. Stage 2 additions: "My scripts"
- An editor (a plain `<textarea>` with monospace font at first; Monaco later if it earns its weight). Header fields:
  name, library packages (pick list), capabilities (checkboxes, each with a plain-language explanation).
- **Validate:** `POST user/nodes/scripts/validate` compiles on the server and returns diagnostics with line and column.
  **Save** compiles, analyses and signs, then creates a user package.
- The list shows the user's scripts with version history (each save is a new immutable package; the newest is the
  default).
- A first-run reminder: "The first time this script runs on a machine, DiGi Node will ask on that machine to allow it,
  unless you turned on auto-approve there."

## 4. Stage 3: from the AI Assistant
- The assistant gets server tools: `list_node_packages`, `create_node_script` (validate and save, returning
  diagnostics), `run_node_job` (create a job; **the user must press Run** in a confirmation card, because a job is an
  effect beyond reading), `get_node_job` (status, progress, result). They follow `Coding - AI Assistant.md` §4. They act
  with the user's own session. `create_node_script` is allowlisted per user (`AllowedNodeScriptUserIds`, its own key,
  deny by default, §3.2 there).
- Model-written packages are marked `created_by = Assistant` and are **never auto-approved** on a node.
- Preferred first output form: a **call plan** (a JSON list of allowlisted package invocations). A full script is used
  only when no plan fits ([07 §8](07%20-%20Security.md#8-alternatives-considered)).

## 5. Rendering and security rules for the pages
- Everything from the server is rendered with `textContent`, never `innerHTML`: machine names, script names, log lines
  and results (the same rule `setupAccessTokens` follows). A machine named `<img src=x onerror=…>` renders as text.
- No URL from job output becomes a link automatically.
- 401 → re-login. 404 on a route means "not deployed yet" (as `user.js` does for tokens). 503 → "service unavailable,
  try again". Each card degrades on its own (`Coding - WebAPI Contracts.md`, client checklist).
- Phone layout: the Machines card collapses to name + dot + menu; Jobs collapse to name + bar. Checked in a real
  browser on desktop and phone sizes (`Coding - Browser Testing.md`).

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

The relay passes a 200 body through and mirrors other statuses without a body, as its existing private `Relay()` does.
