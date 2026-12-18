# 01 — Overview and Goals

## 1. Problem
Heavy DiGi calculations run today on the database server, either through the `DiGi.GIS.PostgreSQL.UI` tray application
or inside a Web API host. The current workflow has four limitations:

| # | Limitation today | Consequence |
|---|---|---|
| L1 | **No single source of control.** The tray is installed on two servers. A task runs where it was started, and its state lives in that process's memory and its log folder. | Nobody can see from one place what runs where, how far it is, or what failed |
| L2 | **Only predesigned background tasks.** About 50 `UI*Task` classes are compiled into the tray. | Every new calculation needs a C# change, a rebuild and a redeploy of a 579 MB folder |
| L3 | **An uncomfortable update process.** `Deploy.ps1` syncs the `bin` folder to each machine. | No installer and no in-app update, so it cannot be offered to users |
| L4 | **No AI integration.** | The AI Assistant cannot start, watch or create a calculation |

The server's CPU is shared by PostgreSQL, the Web API hosts and the tray tasks. User machines, often with many cores and
a GPU, sit idle.

## 2. Goal
Let a signed-in user attach their own Windows machines ("nodes") to their DiGi account, and run DiGi calculations on
them, controlled from one place: the account's web pages. The same work is visible and cancellable in the tray.

## 3. Requirements
### Functional
| Id | Requirement | Source |
|---|---|---|
| F1 | A tray application registers the machine with the user's account | brief |
| F2 | The Settings page lists the user's machines: name, tray version, status with a coloured dot (green available, red unavailable, …), a live load bar from 0 to 100 % that changes colour (D108) and a delete icon. Settings is split into the tabs **Account**, **Integrations** and **Nodes**; machines, runs and jobs live in **Nodes** | brief; tabs: owner decision Q1; load bar: owner request 2026-12-18 |
| F3 | The machine name defaults to the Windows machine name and can be overridden in the tray | brief |
| F4 | A job is a script plus JSON data. The brief asked for C# or Python text run through DiGi.Scripting; it became a **signed package** with an entry point (`INodeStep`, or `INodeTask` where a step does not fit): a predefined script is built by the release pipeline, a user's C# text is compiled by the server (D3, D27). Python later ([06 §8](06%20-%20Script%20Execution%20and%20Packages.md#8-python)) | brief, changed by Q2 and Q3 |
| F5 | Progress and cancellation in both the tray and the web page | brief |
| F6 | In-app update: "update available", then one click downloads, closes, applies and reopens | brief |
| F7 | A single-file installer with a proper installation process | brief |
| F8 | Stage 1: the user picks a predefined server script and runs it | brief |
| F9 | Stage 2: the user writes their own script and adds it to their list | brief |
| F10 | Stage 3: the user chats with an AI model that writes a script, adds it and runs it | brief |
| F11 | Pilot: the solar radiation background task as the first job | brief |
| F12 | Deleting a machine stops it from receiving jobs, immediately and for good | derived from F2 |
| F13 | **One machine can be used by many users:** the owner shares a node with other DiGi accounts, which then run their own jobs on it ([15](15%20-%20Shared%20Nodes.md)) | owner request (2026-12-17) |
| F14 | **A machine switched off during a calculation** does not lose the job: it resumes on that machine when it comes back, or continues elsewhere from its last checkpoint when its package allows ([16](16%20-%20Interruptions%20and%20Slow%20Networks.md)) | owner request (2026-12-17) |
| F15 | **A slow or unreliable network** does not fail a healthy job: transfers resume, the lease survives delayed renewals, and the job continues after a reconnect ([16 §7–§8](16%20-%20Interruptions%20and%20Slow%20Networks.md#7-lease-renewal-and-the-worker-during-an-outage-e6e9)) | owner request (2026-12-17) |
| F16 | The machine list shows each machine's **specification** (processor, cores, memory, graphics, free disk, a measured speed) and, per machine, which scripts it can run; the run form shows which machines fit the chosen script ([10 §2.1](10%20-%20Web%20UI.md#21-machines-brief-f2)). The same specifications and fit are available to **AI models** (the AI Assistant's tools, and external models through a `node.read` token), so a model can assign a script to a suitable machine, with the user confirming ([10 §4](10%20-%20Web%20UI.md#4-ai-models-choosing-and-using-machines)) | owner request (2026-12-17) |
| F17 | **Own AI models:** a user connects their own model in Settings, a cloud model with their own key or a model on their own computer, and uses the assistants with it, scripts included ([23](23%20-%20Own%20AI%20Models.md)) | owner request (2026-12-18) |
| F18 | **Adjustable values:** the Superuser, later an Org Admin, and the user can change agreed limits and periods within a range, without a release. The agreed values are the defaults ([24](24%20-%20Settings.md)) | owner request (2026-12-18) |
| F19 | **Runs and results:** an estimate and a trial run, an update of only what changed, results on the map, saved setups, an explanation of a failure, and a search for the best design variant ([25](25%20-%20Runs%20and%20Results.md)) | owner request (2026-12-18) |

### Non-functional
| Id | Requirement |
|---|---|
| N1 | **Slim:** DiGi.Node and DiGi.Node.UI stay small. Calculation libraries are not baked into the tray |
| N2 | **Version independence:** two jobs that need different versions of the same DiGi library both run correctly on one machine |
| N3 | **Safe by construction:** a compromised account, a malicious or AI-generated script, or a compromised server must not be able to take over a user's machine (threat model in [07](07%20-%20Security.md)) |
| N4 | **No administrator rights** for install, update or run |
| N5 | **Works behind home NAT and firewalls:** outbound HTTPS 443 only, with no inbound port |
| N6 | Follows the DiGi AI Guidelines ([14](14%20-%20Guideline%20Alignment.md)) |
| N7 | **Observable:** every job has a durable record of status, progress, timing and outcome, and a bounded log |
| N8 | **Resilient:** no single power cut, crash, sleep or network outage loses a stored result or applies a transition twice. Every node-to-server transition is idempotent; every local file that must survive is written atomically |
| N9 | **Isolated between users:** jobs of different accounts on one machine cannot see each other's data, and a member's job never acts with the node owner's permissions |
| N10 | **Transparent:** every action DiGi.Node takes for the user, on their machines or with their data, is recorded as an event and reaches them with who did it and what they can do next; every consent point says what it allows before it is given; the user can always look up what is collected and who can see it ([17](17%20-%20User%20Information%20and%20Notifications.md)) |

## 4. Scope
**In scope (stages 1–3):** Windows 11 x64 nodes (D90); one to five owners per node (co-owners, D53), who may share it with named DiGi accounts
by invitation ([15](15%20-%20Shared%20Nodes.md)); each job runs as the account that created it; C# first, Python later.

**Out of scope for now:**
- A **public** compute pool, where any account's jobs run on strangers' machines. This is BOINC-like volunteer
  computing; [07 §6](07%20-%20Security.md#6-result-integrity) explains why it changes the trust model. Sharing with
  invited accounts (F13) is in scope; a pool is not.
- **E-mail of any kind** (D68). The design is finished and kept for later ([21](21%20-%20E-mail%20System.md)); nothing in phases 1–3 needs it.
- **An Android app** for users to watch and control their machines from a phone. Planned for later, not designed or built now; the
  routes and tables are kept ready for it ([20](20%20-%20Android%20App%20%28Future%29.md), D63).
- Linux or macOS nodes.
- Nodes that hold server roles (PostgreSQL credentials).
- Replacing the server-side tasks that must stay next to the database (DDL, imports, bulk refreshes): they stay in
  DiGi.GIS.PostgreSQL.UI, and the database server does not become a node (Q11, D41). L1 is solved for user machines
  and workflow server steps only.

## 5. Stages
| Stage | User capability | What runs on the node | Gate before the next stage |
|---|---|---|---|
| 0 | — (this design) | — | Owner answers [13](13%20-%20Decisions%20and%20Open%20Questions.md) |
| 1 | In Settings → Nodes: pick a predefined script from the server list, fill its parameters, choose a machine, run, watch, cancel | **System packages**, built and signed by the release pipeline (pilot: solar radiation) | Sandbox proven by the canary facts ([07 §4](07%20-%20Security.md#4-the-sandbox)) |
| 2 | Write a C# script in the browser, validate, save to "My scripts", run | **User packages**, compiled and signed by the server from the user's source, run only in the sandbox, on the author's own machines, or on a machine shared with the author when its owner allowed members' scripts and approved the package at the machine ([15 §4](15%20-%20Shared%20Nodes.md#4-running-a-job-on-a-shared-node)) | Per-user quotas, audit records and the first-run confirmation in place |
| 3 | Ask the AI Assistant for a calculation. It writes a script, saves it to "My scripts" and runs it after the user approves | The same user packages, written by a model | The `Coding - AI Assistant.md` §6 corrections applied |

Python follows C# in stage 2 at the earliest ([06 §8](06%20-%20Script%20Execution%20and%20Packages.md#8-python)).

## 6. Glossary
| Term | Meaning |
|---|---|
| **Node** | One installed DiGi.Node.UI on one Windows user profile, paired by one DiGi account, its first owner |
| **Owner** | The account that paired a node, or a co-owner it added (1 to 5 equal owners, D53). Manages it and decides who else may use it |
| **Member** | An account the owner invited to a node, after it accepted. Runs its own jobs there ([15](15%20-%20Shared%20Nodes.md)) |
| **Access grant** | A row in `node.node_access` that lets an account (the owner or a member) have its jobs claimed by a node |
| **Interrupted** | A job whose node stopped reporting (power cut, sleep, shutdown, network). It waits for that node for the resume window ([16 §3](16%20-%20Interruptions%20and%20Slow%20Networks.md#3-job-states-with-interruptions)) |
| **Resume window** | 10 minutes after an interruption during which only the job's node can take it back. Afterwards that node can still take it back, for up to 24 hours, while no other machine has it (D59) |
| **Checkpoint** | A small JSON document, stored on the server, that tells a resumed job how far it got ([16 §4](16%20-%20Interruptions%20and%20Slow%20Networks.md#4-checkpoints)) |
| **Outbox** | The tray's durable folder of final results the server has not confirmed yet |
| **Pairing** | The one-time flow that turns an anonymous install into a node owned by an account ([04 §2](04%20-%20Node%20Protocol.md#2-pairing)) |
| **Node key** | The per-node ECDSA key, created at pairing with export disabled (in the TPM where present; a software key is refused to export, but an administrator of the PC could recover it); the server stores only its public key. It signs a challenge for each 15-minute **session token** (`digi_node_…`, stored as a hash). Revoked when the node is deleted (D37) |
| **Job** | One run of one package entry point with one JSON input, owned by the account that created it. After an interruption it may continue on the same or another node. **A step is the program, a job is one run of it:** a step mapped over 50 tiles is 50 jobs |
| **Step** | A package entry point that is a pure function: typed input artifacts in, typed output artifacts out, no network (`INodeStep`, [18 §3](18%20-%20Workflows%20and%20Artifacts.md)) |
| **Server step** | A step built into `DiGi.Node.WebAPI`. A **source** reads DiGi data into artifacts; a **sink** checks results and stores them. Only server steps touch DiGi data (D30) |
| **Workflow** | A graph of steps that the server runs: it creates the jobs, passes artifacts between them, fans out with `map` and collects with a reduce step ([18 §5](18%20-%20Workflows%20and%20Artifacts.md)) |
| **Trial** | A run of a workflow with a few elements only, to see whether it works and how long everything would take ([25 §3](25%20-%20Runs%20and%20Results.md#3-estimate-and-trial-run-d127)) |
| **Setup** | A script with its parameters and machine choice, saved under a name ([25 §6](25%20-%20Runs%20and%20Results.md#6-saved-setups-d130)) |
| **Input hash** | One SHA-256 over everything a stored result was calculated from. It shows later whether the result is out of date ([25 §4](25%20-%20Runs%20and%20Results.md#4-only-what-changed-d128)) |
| **Artifact** | An immutable piece of data between steps: DiGi objects as JSON, or a file. Named by the SHA-256 of its kind and content, stored on the server, cached on nodes ([18 §4](18%20-%20Workflows%20and%20Artifacts.md)) |
| **Package** | An immutable, content-addressed (SHA-256), signed ZIP: assemblies, a manifest and an entry point |
| **System package** | A package built and signed by the DiGi release pipeline with the offline release key. Stage-1 "predefined scripts" are these |
| **Tool package** | A system package that holds a native program, such as EnergyPlus, for a step to start inside the sandbox ([18 §6](18%20-%20Workflows%20and%20Artifacts.md#6-tool-packages)) |
| **User package** | A package that the server compiles from a user's or a model's C# source and signs with the online server key |
| **Worker** | `DiGi.Node.Worker.exe`. One process per job, sandboxed, started by the tray |
| **Broker** | The part of the tray that carries the worker's requests to the Web API and checks each one against the job's allowlist. Designed, and built only when a package needs it (D5) |
| **Capability** | A named permission in the package manifest, such as `gis.read` or `gpu`. It maps to a route allowlist |
| **Heartbeat** | A node's periodic `POST` that keeps it "available" and returns any pending commands (cancel, update) |
