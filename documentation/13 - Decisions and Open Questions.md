# 13 — Decisions and Open Questions

## 1. Decision log (proposed, pending owner confirmation)
Each decision names the alternatives it beat. "Proposed" becomes "Accepted" when the owner confirms.

| Id | Decision | Alternatives rejected | Why | Status |
|---|---|---|---|---|
| D1 | Nodes talk HTTPS to `DiGi.Node.WebAPI`. PostgreSQL holds the state and is never reached from a node | Nodes connect to PostgreSQL directly, with `LISTEN/NOTIFY` | The database is not internet-facing; a database password on user machines; no per-user authorisation inside SQL | Proposed |
| D2 | Pairing (device-code flow) issues a per-node credential | A user pastes a PAT into the tray; a username and password in the tray | Per-machine revocation by deleting the row; nothing to copy; the tray never sees the password | Proposed |
| D3 | Everything that runs is a signed, content-addressed package; user scripts are compiled by the server into packages | Compile on the node (Roslyn in every node); DLLs inline in every job; a fat node with all libraries | Slim node; errors at save time; analysis and signing out of the user's reach; dedupe; version independence | Proposed (Q2) |
| D4 | One worker process per job, in AppContainer + Job Object | In-process `DiGi.Scripting` in the tray; a collectible `AssemblyLoadContext` in the tray | Kill-to-cancel; no assembly leak; no version conflicts; an OS-enforced sandbox | Proposed |
| D5 | The worker has no network; HTTP goes through the tray broker with a job token and a route allowlist | The worker calls the API directly with the node credential or a user token | The credential never reaches job code; the host is fixed; routes are allowlisted; exfiltration is bounded | Proposed |
| D6 | Velopack for the installer and updates; feed on `api.digiproject.uk/node/releases` | MSIX, ClickOnce, Inno/WiX + a custom updater; GitHub Releases feed | Per-user, no admin, delta, a restart-to-update API; one trusted domain | Proposed |
| D7 | Two signing keys: an offline release key (system packages, update index, server key list) and an online server key in a separate signer (user packages, sandbox-only) | One online key | A compromised server cannot push privileged code or trays | Proposed |
| D8 | ECDSA P-256 (BCL) for package signatures | Ed25519 (NSec/libsodium native dependency); RSA | No native dependency in a slim tray; supported everywhere in .NET | Proposed (Q13) |
| D9 | Status derived from `last_seen_at` on read, never stored | A stored status column updated by a timer | A dead node can never stay green; no background job | Proposed |
| D10 | Tables in schema `node` in the `user_main` database | A new database | The `email → users ON DELETE CASCADE` foreign key; no cross-database statements | Proposed (Q9) |
| D11 | Polling for the web pages (3 s while active, 10–30 s otherwise) | SSE or SignalR now | No push infrastructure exists; the volume is tiny. SSE later, reusing the Harness helpers | Proposed |
| D12 | Python via embeddable CPython from stage 2; no IronPython offered to nodes | IronPython in the worker | IronPython cannot run numpy or torch, the workloads that justify Python | Proposed |
| D13 | The pilot uses the existing client engine `WebAPIBuildingSolarRadiationSolveTask` after the R1/R2 refactors | A new solar script written from scratch | Proven code; identical results to the server path; small adapter | Proposed (Q3) |
| D14 | Reuse `TrayApplicationContext<TWindow>` from DiGi.UI.Windows | A new tray base | It already has the icon, dot indicator, hover text and window lifecycle; 18 KB, no DiGi dependency | Proposed |
| D15 | Settings is split into tabs **Account**, **AI Integration**, **Nodes**, each its own route (`/settings/account`, `/settings/ai`, `/settings/nodes`). Machines, runs and jobs live in Nodes; access tokens move to AI Integration | A separate `/nodes` page; one long Settings page; client-side tabs | Owner decision. Page routes give deep links (tray pairing, job links), a working sign-in `returnUrl`, and polling only on the visible tab | **Accepted** (2026-12-16) |
| D16 | Every stored or sent enum starts with `Undefined = 0` (`NodeJobStatus`, `NodeState`, `NodeJobReason`, `NodeJobTarget`, `NodeAccessRole`, `PackageTrust`); the stage-0 numbering (`Queued = 0`) is replaced, not migrated | Keep `Queued = 0`; `Undefined = -1` | `Coding - General.md` §2 (Enums). Nothing is deployed, so renumbering costs nothing now and is forbidden later | Proposed |
| D17 | A node can be **shared**: one owner, invited members stored as access rows next to the owner's own row; the claim goes through access; each job runs as its creator ([15](15%20-%20Shared%20Nodes.md)) | Co-owners; organisation-wide pools; a public pool; one shared node credential per user | The owner keeps control and responsibility; the claim stays one query; no member gains the owner's permissions, and the owner gains none of the members' | Proposed (owner request 2026-12-17) |
| D18 | Sharing needs a **local consent** in the tray (`AcceptSharedJobs`, off by default), and jobs are isolated by **one AppContainer profile per job** | A server-side flag only; one profile for all jobs | A stolen owner session cannot open a machine to strangers; a shared profile's `AC` folder would carry data from one user's job to the next | Proposed |
| D19 | An interrupted job becomes **`Interrupted`**: the same node may resume it for 10 minutes (with its live worker, or from a checkpoint); afterwards it is re-run elsewhere only if its package is idempotent ([16 §3](16%20-%20Interruptions%20and%20Slow%20Networks.md#3-job-states-with-interruptions)) | Expire at once (stage-0 rule); always re-run elsewhere | A reboot or a Wi-Fi drop no longer loses a 12-hour job; a non-idempotent job is still never repeated silently | Proposed (owner request 2026-12-17) |
| D20 | Checkpoints stored **on the server**; results through a durable **outbox**; every transition carries a `claimId` and is idempotent | Local checkpoints only; fire-and-forget completion; `claimed_at` as the owner check | Survives a dead disk and lets another node continue; a finished result is never lost to a power cut; a lost response never applies a transition twice | Proposed |
| D21 | Two-phase credential rotation; a pairing token answer that can be repeated once within 2 minutes | Old secret valid 5 minutes; token issued exactly once | Both stage-0 flows lost the node's identity to a power cut at the wrong moment | Proposed |
| D22 | Separate **control** and **data** channels; stall timeouts instead of total timeouts; the broker holds requests during an outage; resumable package downloads ([16 §8](16%20-%20Interruptions%20and%20Slow%20Networks.md#8-slow-networks-e8)) | One `HttpClient` with a fixed timeout | A slow transfer never costs a healthy job its lease, and a long download on a slow link still finishes | Proposed |

## 2. Open questions for the owner
**Blocking** questions must be answered before phase 1 starts. Each has a recommendation.

| Id | Question | Options | Recommendation | Blocking |
|---|---|---|---|---|
| Q1 | Where do scripts and jobs live in the web UI? | (a) everything on Settings; (b) the machine list on Settings, Scripts and Jobs on a new `/nodes` page | **Answered (2026-12-16):** Settings split into tabs Account, AI Integration and Nodes (D15, [10 §1](10%20-%20Web%20UI.md#1-settings-structure)) | ~~yes~~ answered |
| Q2 | Compile user scripts on the server (D3), or on the node as the brief literally says? | (a) server compile → packages; (b) node compile inside the sandbox, with signed source | **(a)**. If (b), the worker gains about 10 MB of Roslyn and errors appear only at run time | yes (stage 2 design) |
| Q3 | How do packages get the GIS client without ASP.NET? | (a) split `DiGi.GIS.WebAPI.Client` (R1) and move the solar client task (R2); (b) install the ASP.NET Core runtime on every node | **(a)**. It is the YOLO runner's lesson again; (b) only as a short-term pilot hack | yes |
| Q4 | Node credential lifetime and hardening | (a) no clock expiry, server-enforced 30-day rotation, revoked after 90 days unused; (b) also proof of possession (a non-exportable CNG/TPM key signing every request) | **(a) in phase 1, (b) before stage 2** | no |
| Q5 | May any system package run **unsandboxed** (GPU/ComputeSharp, local file imports)? | (a) never; (b) only audited system packages, with a per-package switch shown in the tray | **(a)** for now. Revisit when a GPU package exists and D3D12 in an AppContainer has been tested (Q12) | yes (security posture) |
| Q6 | Result integrity for shared tables | R1 permission gate; R2 staging; R3 spot verification ([07 §6](07%20-%20Security.md#6-result-integrity)) | **R1 for the pilot** (operator's machines only); **R3 before** any other user gets `gis.write.*` | no (before stage 2) |
| Q7 | Job start latency: is ≤ 15 s acceptable? | (a) heartbeat poll; (b) long-poll | **(a)** first; long-poll when someone notices | no |
| Q8 | Is response compression enabled on `api.digiproject.uk` for JSON? | measure | Measure in P0. If off, enable Brotli/gzip for `application/json` on the WindowsService host (a pilot prerequisite) | yes (pilot) |
| Q9 | Where do the `node.*` tables live? | (a) schema `node` in `user_main`; (b) a new `node_main` database | **(a)** (D10) | yes |
| Q10 | E-mail notifications (new pairing, new script, new country) — is outbound mail available on the server? | yes / no / later | Needed for the T3 "This wasn't me" control. If there is no mail, show the alert in the web UI at the next sign-in instead | no |
| Q11 | Should the database server itself become a node (replacing DiGi.GIS.PostgreSQL.UI's server tasks)? | yes, later / no | **Yes, as phase 6.** One control plane (L1) | no |
| Q12 | Sandbox depth: AppContainer or LPAC? GPU inside it? | test | Decide in the phase-1 spike with facts: start with an AppContainer; try LPAC; test D3D12 | no |
| Q13 | Signature algorithm | ECDSA P-256 (BCL) / Ed25519 (NSec) | **ECDSA P-256** (D8) | no |
| Q14 | Single-instance support: in DiGi.UI.Windows (shared) or only in DiGi.Node.UI? | shared / local | **Shared** (issue 1.6), so the GIS tray gains it too | no |
| Q15 | May the machine be renamed from the web too? | tray only (brief) / both | **Tray only** (brief F3). Both would need a last-writer-wins rule and a notice in the tray | no |
| Q16 | `OnlyWhenIdle`: when the user returns during a job — pause, cancel or continue at low priority? | | **Continue at the lowest CPU priority** (Job Object rate cap 10 %), restoring it when idle again. Jobs are not paused (no suspend in .NET) | no |
| Q17 | Framework-dependent (with the .NET 10 Desktop Runtime prerequisite) or self-contained? | | **Framework-dependent**: a smaller package, and the OS patches the runtime. Self-contained if users hit prerequisite failures | no |
| Q18 | Code signing: an Azure Artifact Signing account in which legal entity, and the monthly cost? | | Owner to check eligibility and price. Without it, SmartScreen warns on every new release | yes (before public download) |
| Q19 | Repository visibility and owner: `DiGi-Organization/DiGi.Node` and `DiGi.Node.UI`, public or private? | | **`DiGi-Organization`, private** like its siblings; the update feed on `api.digiproject.uk` does not depend on visibility | yes (GitHub creation) |
| Q20 | Names: `DiGi.Node` / `DiGi.Node.UI`? | alternatives: `DiGi.Compute`, `DiGi.Agent`, `DiGi.Worker` | **Keep `DiGi.Node`**. "Agent" collides with AI agents; "Worker" names the per-job process; "Node" matches cluster vocabulary (a machine that runs jobs) | no |
| Q21 | Who gets access in stage 1? | everyone signed in / an allowlist | **An allowlist** (`AllowedNodeUserIds`, empty = nobody, its own key), as `Coding - AI Assistant.md` §3.2 recommends for new capabilities. Widen after the pilot | yes |
| Q22 | Where do system package projects live? | (a) `DiGi.Node.Packages` repository; (b) next to each engine (for example `DiGi.GIS.PostgreSQL/DiGi.Node.Packages.Solar`) | **(b)**. The adapter changes with its engine, and one repository per package is overkill. Build order already places the engine first | no |
| Q23 | How many concurrent jobs per node? | 1 / configurable | **1** in stage 1. Solar already uses all cores through `Parallel.For` | no |
| Q24 | Does `digi.digiproject.uk` (DiGi.WebAPI.UI) get the AI Integration and Nodes tabs too, or only Account? | Account only / all three | **Account only** until a non-GIS package exists; the tab routes 404 there by design | no |
| Q25 | Assumed by D15: access tokens belong in **AI Integration**, and runs and jobs (not only machines) in **Nodes**. Correct? | confirm / adjust | Confirm | no |
| Q26 | When do shared nodes ship? | (a) with the pilot; (b) phase 3, after the pilot; (c) stage 2 | **(b)**. The data model (access rows with the owner's row) lands in phase 1, so sharing adds routes and UI, not a new claim. The pilot proves the single-owner path first | no |
| Q27 | Co-owners, or transferring a node to another account? | none / co-owners / transfer | **None** for now. "Replace an existing machine" and re-pairing cover the common case (a colleague takes over a PC) | no |
| Q28 | Should an owner's job pre-empt a running member's job? | no / yes, with checkpoints | **No** in stage 1: the owner can cancel. Revisit once packages save checkpoints, which makes pre-emption cheap | no |
| Q29 | One running job per PC across Windows profiles: a setting, or always? | always / setting (default on) | **Setting, default on** (`ShareMachineWithOtherWindowsUsers`): a large workstation may want two | no |
| Q30 | Recovery after a power cut on a machine nobody signs in to | (a) accept: the job resumes elsewhere or expires; (b) a start-up task without sign-in | **(a)**. (b) needs the user's password or S4U, and DPAPI `CurrentUser` cannot open the credential under S4U | no |
| Q31 | Should "Any of my machines" and "Any machine I can use" prefer faster connections for data-heavy packages? | no / prefer by `downKbps` | **Prefer**, as a tie-breaker only: availability and the target rule come first | no |
| Q32 | Resume window length | 5 / 10 / 30 minutes | **10 minutes**: covers a reboot, a Windows Update restart and a router restart, and keeps a dead machine from holding a job for long. A server constant, sent to nodes, so it can change without a release | no |

## 3. Suggestions beyond the brief
1. **Do P0 now.** The existing `UIWebAPIBuildingSolarRadiationSolveTask` already runs the solve on a client against the
   live API. One run from a workstation measures the real data volume, compression and server load before any node code
   exists ([11 §5](11%20-%20Pilot%20-%20Solar%20Radiation.md#5-phases)).
2. **Spike the sandbox first** (one week). AppContainer + Job Object + a .NET 10 worker + the canary is the one piece
   that could force a design change (to "system packages only", or to a weaker isolation story). Everything else is
   conventional engineering.
3. **Treat stage-1 "predefined scripts" as compiled packages, not script text.** This gives the full benefit of
   stage 1 (no tray release per task) with the smallest attack surface, and it builds exactly the machinery stage 2
   needs.
4. **For stage 3, prefer call plans over free-form code.** A model that composes allowlisted packages with JSON
   parameters covers most requests ("run solar for these counties, then the heat demand") and needs no compiler.
5. **Fix the DiGi.Scripting gaps independently** (cancellation, typed globals, explicit references, serializable
   results). They are useful in Rhino and the Harness regardless of DiGi.Node.
6. **Split `DiGi.GIS.WebAPI.Client`** even if DiGi.Node were dropped. Every console runner and future client pays for
   the ASP.NET coupling today.
7. **Response compression on `api.digiproject.uk`** is probably the cheapest large win for every existing client, not
   only nodes.
