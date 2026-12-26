# DiGi.Node — Design Documentation

Design of the DiGi.Node system: user machines that run DiGi calculations on behalf of their owner's account. The folder
began as the design of stage 0: requirements, research, the threat model, alternatives and the open questions. Most of it is
built now; a passage "As built" says where the code differs, and "Not built yet" what is missing. The state of the
project is in the [README of the repository](../README.md), the open work in the [Roadmap](12%20-%20Roadmap.md).

> [!NOTE]
> Paths in these documents are workspace-relative (`DiGi.Scripting/...` means `<workspace>/DiGi.Scripting/...`).
> Paths starting with `../../` are written relative to this folder. `documentation/API/` holds the
> generated API reference (`DefaultDocumentation`); it is never edited by hand.

## Reading order
| # | Document | What it answers |
|---|---|---|
| 01 | [Overview and Goals](01%20-%20Overview%20and%20Goals.md) | Why, what is in scope, the three stages, glossary |
| 02 | [Current State](02%20-%20Current%20State.md) | What exists today: DiGi.Scripting, the GIS tray, `TrayApplicationContext`, Settings page, topology |
| 03 | [Architecture](03%20-%20Architecture.md) | Components, repositories, responsibilities, data flow |
| 04 | [Node Protocol](04%20-%20Node%20Protocol.md) | Pairing, heartbeat, job claim, progress, cancellation, results (HTTP contract) |
| 05 | [Database](05%20-%20Database.md) | Tables, statuses, queue semantics, retention |
| 06 | [Script Execution and Packages](06%20-%20Script%20Execution%20and%20Packages.md) | Worker process, scripts vs packages, sending DLLs with a job, sizes, transfer, versioning |
| 07 | [Security](07%20-%20Security.md) | Threat model, risks, mitigations, alternatives considered |
| 08 | [Tray Application](08%20-%20Tray%20Application.md) | DiGi.Node.UI: windows, menu, machine name, local settings |
| 09 | [Installer and Updates](09%20-%20Installer%20and%20Updates.md) | Single-file installer, in-app update, signing, release feed |
| 10 | [Web UI](10%20-%20Web%20UI.md) | Settings tabs (Account, Integrations, Nodes); machines, runs and jobs in Nodes; relay routes |
| 11 | [Pilot - Solar Radiation](11%20-%20Pilot%20-%20Solar%20Radiation.md) | The first job end to end, with data volumes |
| 12 | [Roadmap](12%20-%20Roadmap.md) | Phases, issues per repository, acceptance criteria |
| 13 | [Decisions and Open Questions](13%20-%20Decisions%20and%20Open%20Questions.md) | Decision log with alternatives; questions for the owner with recommended answers |
| 14 | [Guideline Alignment](14%20-%20Guideline%20Alignment.md) | How the design meets every relevant AI Guideline, and the guideline to add later |
| 15 | [Shared Nodes](15%20-%20Shared%20Nodes.md) | One machine, many users: owner and members, invitations, local consent, scheduling, isolation, who sees what |
| 16 | [Interruptions and Slow Networks](16%20-%20Interruptions%20and%20Slow%20Networks.md) | A machine switched off mid-job, sleep, shutdown, lost and slow networks: resume, checkpoints, outbox, timeouts |
| 17 | [User Information and Notifications](17%20-%20User%20Information%20and%20Notifications.md) | Every action and decision reaches the user: event catalogue, channels, consent points, "What this job did", what is collected |
| 18 | [Workflows and Artifacts](18%20-%20Workflows%20and%20Artifacts.md) | Steps as pure functions, artifacts, map/reduce workflows, tool packages (EnergyPlus), server source and sink steps, the sandbox test |
| 19 | [AI Permissions](19%20-%20AI%20Permissions.md) | What an AI model may do with the user's machines: allow, ask or deny, modes, rules, approvals (D61) |
| 20 | [Android App (Future)](20%20-%20Android%20App%20%28Future%29.md) | Out of scope now: what a phone app would do, and the rules that keep the design ready for it (D63) |
| 21 | [E-mail System](21%20-%20E-mail%20System.md) | Out of scope now (D68): the finished design of one e-mail service for accounts, security and notifications, and why it can wait |
| 22 | [Organizations and Permissions](22%20-%20Organizations%20and%20Permissions.md) | Out of scope now (D76): organizations with seats, Superuser and Org Admin, which functions an account may use, registration, the Settings pages |
| 23 | [Own AI Models](23%20-%20Own%20AI%20Models.md) | The user connects their own cloud model (own key) or the model on their own computer to the assistants: settings, safe keys, the way to the computer, limits (D109–D114, D116, D117, D119, D120) |
| 24 | [Settings](24%20-%20Settings.md) | Which agreed values can be changed without a release, by the Superuser, an Org Admin (later), the user or the person at the machine, with default and range (D121–D125) |
| 25 | [Runs and Results](25%20-%20Runs%20and%20Results.md) | What a job records, estimate and trial run, only what changed, results on the map, saved setups, "Explain this failure", the design explorer (D126–D132) |
| 26 | [Future Ideas](26%20-%20Future%20Ideas.md) | Ideas that are not designed or planned: schedules, comparing runs, Grasshopper and Revit, result passport, workflow builder, contribution page |

The guides for releasing DiGi Node and for its release keys are in [AI Guidelines](AI%20Guidelines/README.md).

## The design in one page
1. **One source of control:** every node, job, script and package is a row in PostgreSQL, owned by DiGi.Node.PostgreSQL.
   The Settings page and the tray both read that state. Nodes never connect to PostgreSQL directly: production
   PostgreSQL is not reachable from the internet, and a database password on every user machine is unacceptable. A node
   talks HTTPS to a `DiGi.Node.WebAPI` extension on `api.digiproject.uk`, and that extension owns the SQL
   ([03](03%20-%20Architecture.md), [04](04%20-%20Node%20Protocol.md)).
2. **A machine joins by pairing, not by pasting a key:** the tray shows a short code, and the signed-in user confirms it
   on the web. The machine keeps a private key and signs a challenge with it for each 15-minute session; the server stores only
   the public key. In a TPM the key cannot leave the machine. Without one, Windows refuses to export it, but an administrator of that PC
   could still recover it. Deleting the machine from the list revokes it ([04 §2](04%20-%20Node%20Protocol.md#2-pairing)). Pairing is the only way to connect a machine ([04 §2.4](04%20-%20Node%20Protocol.md#24-pairing-is-the-only-way-to-connect-a-machine)).
3. **Everything that runs is a signed, content-addressed package.** A stage-1 "predefined script" is a package built
   and signed by the release pipeline. A stage-2/3 user script is C# source that the **server** compiles into a package
   and signs. The node caches packages by SHA-256. A job sends only hashes and JSON input, never DLLs, and the node
   downloads a package once ([06](06%20-%20Script%20Execution%20and%20Packages.md)).
4. **Each job runs in its own worker process:** a fresh process per job, never in the tray process. Version conflicts
   disappear, Cancel can always kill, and the worker can be sandboxed: an AppContainer with no network, plus a Job
   Object with CPU, memory and time caps. A step gets its data as files from the tray and needs no connection at all. A **broker**
   in the tray that passes on allowlisted requests is designed, and built only when a package needs it (D5; none of phases 1 to 3 does) ([06 §3](06%20-%20Script%20Execution%20and%20Packages.md#3-the-worker-process), [07](07%20-%20Security.md)).
5. **Installer and updates: Velopack.** One `Setup.exe`, per-user install, no administrator rights. The tray shows
   "Update available"; one click downloads the delta, closes, applies and restarts ([09](09%20-%20Installer%20and%20Updates.md)).
6. **One machine, many users (later, D103: with a third account or a concrete need).** The owner can share a node with invited DiGi accounts. Each job runs as the account
   that created it; each person is approved at the machine, jobs run in fair order within the machine's budget, and each
   job gets its own AppContainer profile ([15](15%20-%20Shared%20Nodes.md)).
7. **A switched-off machine or a bad network does not lose a job.** A silent node's job becomes `Interrupted` and
   waits 10 minutes for that node, which resumes it with the same worker or from a server-side checkpoint (the pilot's step saves none: its jobs are short and start again); after that
   another machine may take it only if its package is idempotent, and its own machine can still take it back for up to
   24 hours while nobody else has (D59). Results go through a durable outbox, every transition is
   idempotent, and a slow transfer never delays a lease renewal ([16](16%20-%20Interruptions%20and%20Slow%20Networks.md)).
8. **Nothing happens silently.** Every action is an event, written with the change it records, shown in the activity
   feed, the bell, the tray and, in a later version ([21](21%20-%20E-mail%20System.md)), e-mail for security and chosen categories, with who did it and what the user can do
   next. The user can always see what is collected and what each job did ([17](17%20-%20User%20Information%20and%20Notifications.md)).
9. **Nodes run steps, the server runs workflows.** A step is a pure function from DiGi objects to DiGi objects with
   no network; steps exchange content-addressed artifacts through the server, which fans work out with `map`, collects
   it with reduce, and alone reads and writes DiGi data. Native programs such as EnergyPlus ship as tool packages and
   run in the same sandbox (measured: [18](18%20-%20Workflows%20and%20Artifacts.md)).
10. **Pilot: building solar radiation.** The existing solar compute, separated from its HTTP calls, runs as a mapped
    step between a server source (building tiles) and a server sink (validated results)
    ([11](11%20-%20Pilot%20-%20Solar%20Radiation.md), phase 2; [18 §9](18%20-%20Workflows%20and%20Artifacts.md#9-example-the-solar-pilot-as-a-workflow)).
11. **Ready for a phone app, which is not built now.** Everything a user can do is a plain web API route, so an Android app can
    be added later without changing the design ([20](20%20-%20Android%20App%20%28Future%29.md)).
12. **Bring your own AI model.** The assistants can answer with the user's own cloud model (their key, stored encrypted) or with a model on their own
    computer, reached through DiGi Node. Tools and permission rules stay the same ([23](23%20-%20Own%20AI%20Models.md)).
13. **Know before, understand after.** An estimate and a small trial before a large run, an update of only what changed, results on the map, saved setups, an
    explanation when something fails, and a search for the best variant ([25](25%20-%20Runs%20and%20Results.md)).

## Research method
- Source surveys of DiGi.Scripting, DiGi.UI.Windows, DiGi.GIS.PostgreSQL.UI (with the Solar task chain),
  DiGi.User.WebAPI(.UI), DiGi.GIS.WebAPI.UI and the AI Guidelines. Three parallel read-only sub-agents did these
  surveys; their findings were checked against the cited files.
- Measured, not estimated: DLL sizes from the built `bin` folders and the NuGet cache, and compression ratios of real
  fixtures from `DiGi.Test/files` ([06 §6](06%20-%20Script%20Execution%20and%20Packages.md#6-sizes-and-data-transfer)).
- External research covered Velopack, Azure Artifact Signing, and AppContainer plus Job Object sandboxing. Sources are
  listed at the end of each document.
- The local model (LM Studio, `Maintenance - Local Model Server.md`) produced a second-opinion review of the threat
  model, which was merged into [07](07%20-%20Security.md), and the markdown check (`LocalModelServer.ps1 mdcheck`).
  Design itself stays with the cloud model (§1 of that guideline).
