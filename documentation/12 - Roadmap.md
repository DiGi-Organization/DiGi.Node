# 12 — Roadmap

Phases, the issues per repository, and the gates. Issues follow `GitHub - Sub-Issues.md`: **one tracking issue in
DiGi.Node** holds the shared design (this folder) and one sub-issue per repository and phase. Sibling order is recorded
as GitHub issue dependencies (`blocked_by`), never in prose alone. Every issue carries `type:`, `priority:` and exactly
one `ai:` label, and is assigned to `ZiolkowskiJakub` (`GitHub - Issues.md`, `GitHub - Labels.md`).

> [!NOTE]
> The issues below are **proposed, not created**. Creating them is an outward-facing step for the owner to approve,
> once the questions in [13](13%20-%20Decisions%20and%20Open%20Questions.md) are answered. The answers may merge or
> split rows.

## Phase 0 — Design (this folder) ✅
Exit: the owner has answered the questions marked **Blocking** in [13 §2](13%20-%20Decisions%20and%20Open%20Questions.md#2-open-questions-for-the-owner).
All of them are answered, the last one (Q39) on 2026-12-18. The other questions up to Q60 are answered or put off too; [13 §2.1](13%20-%20Decisions%20and%20Open%20Questions.md#21-put-off-when-to-ask-again) says when to ask again.

## Gates: who signs, and when production is switched on (D98)
These rules hold for every gate below: phase 1, the pilot, shared nodes, user scripts and the AI Assistant.

| Step | Rule |
|---|---|
| Gate report | Every check with its result, machine, Windows build and date. A person, a script or Claude may write it |
| Sign-off | **Only the owner**, with a comment in the gate's issue. A green report alone closes no gate |
| A failed check | The owner may accept it in writing, with a reason and a date for the fix. **A security check is never accepted as failed** |

**Switching on production.** Until the owner has signed 1.20, every check runs on a development server with a test database, and `Enabled` in the production
`Node.json` is `false`. Then the owner changes it on the server by hand, because it opens the nodes to every signed-in account at once (D36). No script and no
deployment changes or overwrites that file.

**The short check right after it,** on production with the owner's own machine: pair it, run the canary package, cancel a job, upload and download an artifact of
more than 100 MB in parts and hold a long-poll through Cloudflare and nginx ([16 §8.7](16%20-%20Interruptions%20and%20Slow%20Networks.md#87-the-proxies-cloudflare-free-plan-and-nginx)), which stand only in front of production, and use the kill
switch. If one of them fails, the owner switches off again. The result is added to 1.20. The pilot starts after it.

## Phase 1 — Foundations
### Start order and stop limits (D86)
The **sandbox spike (1.21)** and the **P0 measurement (2.5)** come first, side by side. The rest of phase 1 waits for both, through 1.1.
Issues that do not depend on nodes may start in the meantime: 1.6, 1.13, 1.16, 1.17, 1.18, 1.19, 2.2, 2.3 and 2.7, each after its own blockers.

| Result of the spike | What follows |
|---|---|
| Every check passes under LPAC | Go on as designed |
| The checks pass only in a plain AppContainer | Stage 1 goes on. Stage 2, whose user packages are always `Lpac` (D42), is asked again |
| A leak that cannot be closed | Only system packages, on the owner's own machines. Sharing (D52, D103) is asked again |

The limits for P0 are in [11 §5.1](11%20-%20Pilot%20-%20Solar%20Radiation.md#51-limits-that-decide-what-follows-p0-d86).

### Issues of phase 1
| # | Repository | Scope | Labels | Blocked by |
|---|---|---|---|---|
| 1.0 | DiGi.Node | **Tracking issue** "DiGi.Node — user machines as compute nodes": summary, link to `documentation/`, sub-issue table, end-to-end acceptance (stage 1) | `type: feature`, `priority: medium`, `ai: ultra` | — |
| 1.1 | DiGi.Node | `SECURITY.md` (D97, [08 §7.1](08%20-%20Tray%20Application.md#71-reporting-a-problem-d97)); `DiGi.Node` + `DiGi.Node.Runtime` projects: contracts (`Node`, `NodeJob`, `PackageManifest`, `NodeTaskResult`), enums (each starting with `Undefined`), status derivation `Query.NodeStatus` and `Query.NodeJobStatus` (lease → `Interrupted`), `Query.NodeLoadLevel` (D108, [04 §3.5](04%20-%20Node%20Protocol.md#35-live-load-d108)), manifest canonicalisation with the `execution` block, signature checks, capability → route-template table with the idempotent-write flag. `INodeJobContext` with `CheckpointJson`/`SaveCheckpointAsync`. `NodeSpecification`, `PackageRequirements` and `Query.NodeFitResult` with a case-table fact. For every contract `SerializationCheck` **and** a direct `new T(source)` copy assertion (`Coding - Serialization.md`); pinned enum values | `type: feature`, `priority: medium`, `ai: heavy` | 1.0, 1.21, 2.5 |
| 1.2 | DiGi.Node | `DiGi.Node.PostgreSQL` in its own database `node_main` (created by issue 1.19; role `digi_node`, `user_id` account keys, `IUserDirectory`, the reconciliation sweep with a fact: delete a user in the test user database, run the sweep past the grace period, no row of that user is left in `node.*`; [05 §1](05%20-%20Database.md#1-where-the-tables-live)): tables (with `node_access` and its `Owner` row from the start, so sharing later needs no new claim), claim/acknowledge through access rows, per-job reservations and the free-budget predicate under a node-row lock (a fact: two concurrent claims never over-book one node), every statement under the rules of [05 §1.4](05%20-%20Database.md#14-rules-for-every-statement) (token and `commandTimeout`, `await using`, batches of 1,000, a missing table is an answer), `claim_id` and `job_claim` history, `node.event` written in the same transaction as every change (a fact per transition), lease and resume-window sweep with the 180 s grace after a server start ([16 §7.1](16%20-%20Interruptions%20and%20Slow%20Networks.md#71-after-a-server-restart)), late results for 7 days, taking a job back from `Queued` up to 24 h (D59; a fact: a claim and a resume at the same moment, exactly one wins), checkpoints, retention with pinned records and the 7-day end of a waiting job (D95, [05 §5](05%20-%20Database.md#5-retention)), "Stop now" for one package or everything (D93, [04 §5.1](04%20-%20Node%20Protocol.md#51-stop-now-d93)), the preparation for later backups ([05 §1.3](05%20-%20Database.md#13-backup-and-restore-later-prepared-now-d89)). Facts on `Node_PostgreSQL_Test.conf`, including every interruption transition of [16 §10](16%20-%20Interruptions%20and%20Slow%20Networks.md#10-facts-and-gate-checks) | `type: feature`, `priority: medium`, `ai: heavy` | 1.1, 1.19 |
| 1.3 | DiGi.Node | `DiGi.Node.WebAPI`, registered through `Modify.InitializeAsync(this IServiceCollection serviceCollection)`: pairing with the node's public key (repeatable token answer), session challenge and 15-minute session tokens, two-phase key rotation (D37, [04 §2.5](04%20-%20Node%20Protocol.md#25-session-tokens-proof-of-possession)), heartbeat, jobs (node and user routes, `abandon`, `resume`, `deliver`, complete from any claim, `requestId`, `rerun`), the end of old package versions after 30 days (D102, [06 §5.1](06%20-%20Script%20Execution%20and%20Packages.md#51-how-long-old-versions-stay-usable-d102)), the actions signed by the node key (rotation, consent, removal; [04 §2.6](04%20-%20Node%20Protocol.md#26-actions-that-need-the-node-key)), the delivery token, packages with `Range`/`ETag`, `POST node/admin/packages` behind the `key` header with a fact per denial ([06 §7](06%20-%20Script%20Execution%20and%20Packages.md#7-building-system-packages-and-the-hintpath-trap)), releases feed and `node/releases/current`, fit routes with the server ranking, `node.read` opted in on the read routes, the event routes and preferences, `ProblemReportAddress` in the heartbeat (D97), the operator route that disconnects all machines of one account (D104, [04 §5.2](04%20-%20Node%20Protocol.md#52-stopping-one-account-d104)), the operator alarms with `OperatorUserIds` (D92, [17 §3.6](17%20-%20User%20Information%20and%20Notifications.md#36-operator-alarms-d92)), `NodeSweepService` (sweeps and timely events, and the `INodeMailSender` seam with a sender that sends nothing, D40), the long-poll heartbeat with the per-node wake-up signal and `maxWaitSeconds` (D39; facts: a held heartbeat answers within 1 s of a job insert, `maxWaitSeconds = 0` restores polling, a held node stays Available), the head start of the best-ranked free machine (D57) and the default machine (D58), the minimum version with its announcement and its guard (D91, [09 §5.1](09%20-%20Installer%20and%20Updates.md#51-security-releases-and-forced-updates-d91)), `minimumWindowsBuild` in the heartbeat and the claim (D90, [09 §6.1](09%20-%20Installer%20and%20Updates.md#61-supported-windows-d90)), the routes of "Stop now" behind the `key` header, ready in phase 1 (D93, [04 §5.1](04%20-%20Node%20Protocol.md#51-stop-now-d93)), the `Node.json` kill switch (D36: open to every signed-in account; `Enabled: false` → `503 NodeServiceDisabled` on user routes, no claims; a fact for each state). Node-key facts: a wrong, reused or expired challenge, a wrong purpose prefix and a key older than 30 days are each refused. `ControllerActivation` facts, ownership 404 facts, a fact per `node.read` route and a refusal fact on every other route. A fact that every `node/user/...` route works with a `Bearer` token alone, without cookie or relay (D63) | `type: feature`, `priority: medium`, `ai: heavy` | 1.2, 1.16 |
| 1.4 | DiGi.WebAPI | `AccessTokenScope.NodeRead` (`NodeRun` follows in issue 3.5, D61). `IJobTokenValidator` (the twin of `IAccessTokenValidator`) is deferred with the broker (D5) | `type: feature`, `priority: medium`, `ai: standard` | 1.1 |
| 1.5 | DiGi.GIS.WebAPI | **Deferred (Q3): not needed by the pilot**, whose node step has no network. Create it only when a broker-based `kind: task` package needs GIS routes: accept job tokens on those routes through `IJobTokenValidator`; every other route stays session-only | `type: feature`, `priority: low`, `ai: heavy` | 1.4 |
| 1.6 | DiGi.UI.Windows | `TrayApplicationContextOptions.SingleInstanceName` (D44): mutex `Global\<name>-<user SID>` taken before the icon exists, activation pipe with an explicit security descriptor, `IsSecondaryInstance`, the other-session answer; facts for the secondary start, `activate` and the pipe's descriptor | `type: enhancement`, `priority: low`, `ai: standard` | — |
| 1.7 | DiGi.Node.UI (new repository) | Stand up the repository (`Coding - Project Setup.md` §2, with `SECURITY.md`), "Report problem" (D97, [08 §7.1](08%20-%20Tray%20Application.md#71-reporting-a-problem-d97)), tray skeleton on `TrayApplicationContext`, pairing UI, the long-poll heartbeat (cancelled and re-sent on a local state change, D39) with the live load (D108), settings, the node key (CNG, TPM else software, export disabled; `identity.json`; the session token in memory only; two-phase key rotation signed by both keys, with a power-cut fact; D37). The window loads in the background with the STA facts of `Coding - WPF Deferred Loading.md`; escaped toasts. The Windows check at start, the "Windows too old" message and the 60-day warning (D90, [09 §6.1](09%20-%20Installer%20and%20Updates.md#61-supported-windows-d90)). A "Stop now" ends the worker without the grace period (D93). Several jobs at once within the machine budget, the budget settings and the memory-pressure watch (stop claiming, interrupt the newest job). **One Windows profile at a time per PC, in fair turns** (`Global\DiGi.Node.Run` mutex and `.Waiting` event, D55; check with two Windows accounts). Control and data channels, atomic local writes, `journal.json` and the outbox, start after an unclean stop, sleep/shutdown/exit handling, `KeepAwakeWhileRunning`, `RunOnBattery`, the 20 GB that stay free and the line after pairing (D94, [08 §5.1](08%20-%20Tray%20Application.md#51-on-battery-d94)) ([16 §6](16%20-%20Interruptions%20and%20Slow%20Networks.md#6-the-node-side)). `FaultInjectingHttpMessageHandler` facts | `type: feature`, `priority: medium`, `ai: heavy` | 1.3, 1.6 |
| 1.8 | DiGi.Node.UI | `DiGi.Node.Worker`: AppContainer (one profile per job, the package-cache capability SID) **or LPAC per the manifest's `sandbox`** (D42: `Undefined` and `gpu` + `Lpac` rejected, the mode logged and shown) + Job Object launcher, each job's Job Object nested in the node's **budget Job Object** (CPU hard cap, memory backstop) with its reservation applied (memory limit, core affinity, `DOTNET_PROCESSOR_COUNT`, process limit; [06 §3.2](06%20-%20Script%20Execution%20and%20Packages.md#32-machine-budget-and-concurrent-jobs)), package loader (`AssemblyLoadContext` from the file map), resumable package downloads, JSON-lines protocol, **no broker** (D5: built with the first `kind: task` package), checkpoints, **canary package and facts** (with the residue probe, the probes for another account's user package and for the tray's named objects, and the long-running variant that saves checkpoints; the canary runs in both modes and checks that LPAC denies what the AppContainer allows, such as an object granted only to `ALL APPLICATION PACKAGES`), **the benchmark** in the canary package with its triggers, the budget's threads and Measure again (D60, [04 §3.2](04%20-%20Node%20Protocol.md#32-benchmark)), **a start fact per system package in its declared mode**, the self-contained worker started from the app folder under both modes (D47) | `type: feature`, `priority: high`, `ai: ultra` | 1.7, 1.21 |
| 1.9 | DiGi.Node.UI | Velopack packaging, self-contained `win-x64` (D47; release checklist: latest 10.0.x runtime; measure the delta after a runtime patch), `Setup.exe` that refuses Windows 10 (D90), update banner and flow, the announced minimum version (D91), the data folder outside the install folder with checks that a repair keeps it and an uninstall cleans it (D6, [09 §7](09%20-%20Installer%20and%20Updates.md#7-uninstall)), release-index signature, version and SHA-256 checks, the key list in `keylist.json` with its serial, `UpdateWhenIdle`, the signed removal at uninstall ([09 §5](09%20-%20Installer%20and%20Updates.md#5-the-update-flow-in-the-tray)); the current and the next release key created on separate media, stored in different places (D7, [07 §5](07%20-%20Security.md#5-signing-and-key-management)); no Authenticode signing (Q18, [09 §3](09%20-%20Installer%20and%20Updates.md#3-code-signing)), the install instructions show SmartScreen's Run anyway | `type: feature`, `priority: medium`, `ai: heavy` | 1.7 |
| 1.10 | DiGi.User.WebAPI.UI | Relay routes `user/nodes...` (with the fit and event routes), `digiUser.setupNodeActivity` and `setupNodeBell`, `digiUser.setupNodes` (specification line, load bar (D108), details panel, Can run), `setupNodePairing`, the default machine (D58), `setupNodeJobs` (fit marks in the machine picker); facts that every relay `POST` answers 415 to anything but JSON and forwards no browser header | `type: feature`, `priority: medium`, `ai: standard` | 1.3 |
| 1.11 | DiGi.User.WebAPI.UI (one line in the layouts of DiGi.GIS.WebAPI.UI and DiGi.WebAPI.UI) | Nodes tab views and style (shared by every host, D50): Machines, pairing approval, the download page ([10 §7](10%20-%20Web%20UI.md#7-download-page)), Run, Jobs, Activity, banners, the header bell `_NodeBell.cshtml` on every page of both sites, also with a collapsed header (D62), "What DiGi Node collects". Browser check on desktop and phone | `type: feature`, `priority: medium`, `ai: standard` | 1.10, 1.13 |
| 1.13 | DiGi.User.WebAPI.UI + DiGi.GIS.WebAPI.UI + DiGi.WebAPI.UI | **Settings tabs** (independent of nodes, can start now): routes `/settings` → `/settings/account`, `/settings/integrations`, `/settings/nodes` with a 404 for a tab the host does not list; DiGi.User.WebAPI.UI becomes a Razor class library shipping the shared views (D50): the GIS `Settings.cshtml` split into `SettingsAccount` and `SettingsIntegrations` (access tokens move), `SettingsNodes`, `_SettingsTabs.cshtml` and the settings styles; the `SettingsTabs` host option; both hosts delete their `Settings.cshtml` and list all three tabs; a fact that an unlisted tab answers 404; update `Coding - WebAPI Access Tokens.md` §1/§4 in the same change ([10 §1](10%20-%20Web%20UI.md#1-settings-structure)) | `type: enhancement`, `priority: medium`, `ai: standard` | — |
| 1.12 | DiGi.Maintenance | `BuildAll.ps1` order (DiGi.Node after DiGi.Core, DiGi.WebAPI and the engines its server steps use; DiGi.Node.UI after DiGi.UI.Windows; each `DiGi.Node.Packages.<Name>` after DiGi.Node and its engine, D49); `CheckHostDependencies.ps1` entries for `DiGi.Node.UI` and the worker; `Deploy.ps1` for the extension (it never overwrites the server's `Node.json`, D98), the signer and the releases folder; `PublishNodePackage.ps1` (build, closure check, sign, upload) | `type: maintenance`, `priority: medium`, `ai: standard` | 1.3, 1.9 |
| 1.14 | DiGi.Node | **Workflows and artifacts** ([18](18%20-%20Workflows%20and%20Artifacts.md)): `INodeStep`/`INodeStepContext` in `DiGi.Node.Runtime`, `NodeWorkflow` and the manifest's `kind`, `inputs`, `outputs`, `tools` and `deterministic`; tables `node.artifact`, `node.artifact_ref`, `node.artifact_upload`, `node.workflow`, `node.workflow_step` and the job columns; the routes of [18 §5.6](18%20-%20Workflows%20and%20Artifacts.md#56-routes) with parts, `Range`, hash, size and type checks; the workflow engine (validation, expansion, `map`, reduce, the limits of D87, failure policy with a number or a percentage (D101, [18 §5.5](18%20-%20Workflows%20and%20Artifacts.md#55-failure-cancellation-and-results)), memoisation per account), with one set of events per workflow ([17 §3.5](17%20-%20User%20Information%20and%20Notifications.md#35-workflows)); the server steps' queue with `server.upload` and `server.result`; retention, quotas and the limits for the whole server (D88) in `NodeSweepService`; a missing file is an answer (D89). Facts of [18 §14](18%20-%20Workflows%20and%20Artifacts.md#14-facts-and-gate-checks) | `type: feature`, `priority: medium`, `ai: ultra` | 1.2, 1.3 |
| 1.15 | DiGi.Node.UI | The worker runs `kind: step`: artifact downloads and uploads on the data channel, the artifact cache with its size cap, type-allowlisted loading, declared outputs only, outputs of an offline finish kept in the outbox and delivered later ([16 §6.1](16%20-%20Interruptions%20and%20Slow%20Networks.md#61-local-journal-and-outbox)). The tools folder and its capability SID are prepared for phase 3 | `type: feature`, `priority: medium`, `ai: heavy` | 1.8, 1.14 |
| 1.16 | DiGi.User.WebAPI | **A real sign-in time in the session token.** `auth_time` is set at login and copied by `session/refresh`, which today issues a new 1-hour token without a password, so "signed in within the last hour" cannot be checked. A query "signed in within N minutes" that answers no for a token without the claim, and `auth_time` in `GET user/session`. Facts: a refreshed token keeps the first time; an old token is not fresh. Independent of DiGi.Node, can start now ([04 §2.1](04%20-%20Node%20Protocol.md#21-rules)) | `type: feature`, `priority: high`, `ai: standard` | — |
| 1.17 | DiGi.User.WebAPI, DiGi.User.WebAPI.UI | **A limit on sign-in attempts** ([21 §6](21%20-%20E-mail%20System.md#6-abuse-and-security)): 10 failures in 15 min for an account and IP address together, 50 for an IP address, then 429 with `Retry-After`. An account is never locked, and the answer does not tell whether it exists. The web pages sign in through the relay, so the API sees the web server's address: the relay passes the client's address on, and the API accepts it only from our own relay and proxy. Facts: both limits, a correct password during the limit, a forged address header, two users behind one relay. One sub-issue per repository. Independent of DiGi.Node, can start now | `type: feature`, `priority: high`, `ai: standard` | — |
| 1.18 | DiGi.WebAPI, DiGi.User.PostgreSQL, DiGi.User.WebAPI, DiGi.GIS.WebAPI, DiGi.User.WebAPI.UI, DiGi.GIS.PostgreSQL.UI | **Changing and resetting a password without e-mail** (D69). **Change password** in Settings → Account: asks for the current one, the rules of [21 §5](21%20-%20E-mail%20System.md#5-links-that-act-on-an-account) point 7. **Set a new password** in the GIS tray for an existing user. Both end all sessions of the account through `users.sessions_valid_from`, checked in the JWT pipeline and in `Query.GetUserEmail`, and, unless unticked, its access tokens; the browser that made the change gets a new session. The tray writes the database directly, so a running host sees the change within 60 s. Facts: an older session is refused on the User and GIS routes, also after a restart, and cannot be refreshed. Browser check on desktop and phone, both sites. One sub-issue per repository | `type: feature`, `priority: high`, `ai: heavy` | 1.13, 1.16, 1.17 |
| 1.19 | DiGi.Maintenance | The one-time setup script for the database `node_main` and its role `digi_node` ([05 §1](05%20-%20Database.md#1-where-the-tables-live)), and the same for the test database of `Node_PostgreSQL_Test.conf`. Never run against production without the owner. It creates no tables: the converter does (1.2) | `type: maintenance`, `priority: high`, `ai: standard` | — |
| 1.20 | DiGi.Node | **Phase-1 gate report**: the checks below, run with the canary package on a development server and recorded in the issue with machine, Windows build, date and result; signed by the owner, who then switches production on and makes the short check (D98) | `type: test`, `priority: high`, `ai: heavy` | 1.9, 1.11, 1.12, 1.15 |
| 1.21 | DiGi.Node | **Sandbox spike, first of all** (D86; one week, one Windows 11 machine). [18 §12](18%20-%20Workflows%20and%20Artifacts.md#12-sandbox-and-load-tests-2026-12-17) already measured .NET 10, EnergyPlus and the GPU in the container, the denied file and network probes, and the nested limits without a container. Still to show, under LPAC and under a plain AppContainer: the container and the nested Job Objects together; the self-contained worker started from the app folder; the package-cache capability SID; the rest of the canary list of [07 §4.3](07%20-%20Security.md#43-the-canary-every-tray-start-and-after-every-update) (junctions, the tray's named objects, what a previous job left behind, child processes, the clipboard). The result goes into [18 §12](18%20-%20Workflows%20and%20Artifacts.md#12-sandbox-and-load-tests-2026-12-17), with the row of the table above that applies | `type: test`, `priority: high`, `ai: ultra` | — (can start now) |

**Gate to phase 2 (issue 1.20 closed):** the sandbox canary passes on a clean Windows 11 machine (D90), the
security facts of [07 §9](07%20-%20Security.md#9-security-facts-and-checks-before-each-stage-gate) are green, and the
power-off and slow-network gate checks of [16 §10](16%20-%20Interruptions%20and%20Slow%20Networks.md#10-facts-and-gate-checks)
pass with the canary package (a long-running variant that saves checkpoints). Nothing in this gate needs a phase-2 issue. 2.2, 2.3 and 2.7 do not depend on nodes and may start
earlier; 2.5 comes before 1.1 (D86).

## Phase 2 — Pilot (stage 1 with one script)
| # | Repository | Scope | Labels | Blocked by |
|---|---|---|---|---|
| 2.1 | DiGi.Node | Server steps for the pilot, each with its declared input and output types ([18 §7](18%20-%20Workflows%20and%20Artifacts.md#7-server-steps)): `server.gis.buildingtiles` (by county part `id`, with the context radius and `skipExisting`), `server.gis.epw`, `server.gis.storesolarradiation` (validation per element, the switch "May write shared data" read when storing, with a fact per meaning (D99, [07 §6.1](07%20-%20Security.md#61-who-may-write-shared-data-d99)), results of other accounts kept as a private output, the 2 % server re-solve, at least 5 buildings per machine, within the limits of [07 §6.2](07%20-%20Security.md#62-how-much-a-solar-result-may-differ-d100), which are measured on at least three processor types and approved by the owner before this issue closes (D100), with a parity fact and a planted-mismatch fact that rejects the batch, the disputed mark, and a changed solver version that disables old packages and keeps their late results private (D102, [06 §5.1](06%20-%20Script%20Execution%20and%20Packages.md#51-how-long-old-versions-stay-usable-d102)); D38, [07 §6](07%20-%20Security.md#6-result-integrity)) and the signed solar system workflow with `maxFailedPercent: 10` (D101) ([18 §9](18%20-%20Workflows%20and%20Artifacts.md#9-example-the-solar-pilot-as-a-workflow)) | `type: feature`, `priority: medium`, `ai: heavy` | 1.14, 1.20 |
| 2.2 | DiGi.GIS.PostgreSQL | R2: separate the solar compute of `WebAPIBuildingSolarRadiationSolveTask` from its HTTP calls into a UI-free library without ASP.NET | `type: refactor`, `priority: medium`, `ai: heavy` | — |
| 2.3 | DiGi.GIS.PostgreSQL.UI | The tray's task calls the separated compute. No behaviour change | `type: refactor`, `priority: low`, `ai: light` | 2.2 |
| 2.4 | DiGi.Node.Packages.Solar (new repository, D49) | Stand up the repository (`Coding - Project Setup.md` §2, public, GPL-3.0, with `SECURITY.md`, D97) and `DiGi.Node.Runtime.Testing` in DiGi.Node (fake `INodeStepContext`, artifact fixtures); `DiGi.Node.Packages.Solar`: the `SolveStep` adapter, parameter schema, facts on tile artifacts from `DiGi.Test/files` | `type: feature`, `priority: medium`, `ai: standard` | 1.14, 2.2 |
| 2.5 | DiGi.Node | P0 measurement report for the county part the owner names ([11 §6.1](11%20-%20Pilot%20-%20Solar%20Radiation.md#61-writing-to-production-in-two-steps-d99)) (data volumes, compression, server CPU), recorded in [11 §4](11%20-%20Pilot%20-%20Solar%20Radiation.md#4-data-volumes), with the limit of [11 §5.1](11%20-%20Pilot%20-%20Solar%20Radiation.md#51-limits-that-decide-what-follows-p0-d86) that applies, and a final value for the 2,000 jobs per mapped step (D87): occupied tiles per county part and result size per tile. The time a server step takes for one county part on 25 % of the processors, and the server's free disk space (D88). Includes the uplink bytes for one county part before and after `gzip` in nginx, and nginx's `client_max_body_size` and `proxy_read_timeout` against [16 §8.7](16%20-%20Interruptions%20and%20Slow%20Networks.md#87-the-proxies-cloudflare-free-plan-and-nginx) | `type: performance`, `priority: high`, `ai: standard` | — (can start now) |
| 2.6 | DiGi.Node | P3 end-to-end acceptance, compared first and stored second, with the old rows exported ([11 §6.1](11%20-%20Pilot%20-%20Solar%20Radiation.md#61-writing-to-production-in-two-steps-d99)) ([11 §6](11%20-%20Pilot%20-%20Solar%20Radiation.md#6-acceptance-criteria-pilot-done)) | `type: test`, `priority: medium`, `ai: heavy` | 2.1, 2.4, 2.8, 2.9 |
| 2.7 | DiGi.User.PostgreSQL, DiGi.User.WebAPI, DiGi.GIS.WebAPI, DiGi.GIS.PostgreSQL.UI, DiGi.GIS.WebAPI.UI | **Who may write shared solar data** (D99, [07 §6.1](07%20-%20Security.md#61-who-may-write-shared-data-d99)). The column `users.shared_data_writer`, off by default; the switch per account in the GIS tray; the direct write routes `setsolarradiation` and `setsolarradiations` check it in addition to the service-wide `AllowUpdateSolarRadiationData` flag (today every account writes while that is on, and the last writer wins; [07 §6](07%20-%20Security.md#6-result-integrity)); the website shows a result it may not store without an error, and the tray's solar task says before it starts that the account may not store. The set-up turns the switch on for the operator's account, **before** the routes check it. A refusal fact for an account without it. One sub-issue per repository. Independent of DiGi.Node, can start now | `type: bug`, `priority: high`, `ai: standard` | — |
| 2.8 | DiGi.User.WebAPI.UI | **Running a workflow from the Nodes tab:** system workflows in the Script list of the Run form (parameters from the workflow's schema, the machine picker unchanged), the relay routes for workflows ([10 §6](10%20-%20Web%20UI.md#6-relay-routes-digiuserwebapiui)), one row per workflow in Jobs with progress over all its jobs, its steps in the details, cancel, the result with what the sink stored or kept private, and the failed tiles with "Run the missing ones again" (D101). Browser check on desktop and phone | `type: feature`, `priority: medium`, `ai: standard` | 1.11, 1.14, 1.20 |
| 2.9 | DiGi.Node + DiGi.GIS.PostgreSQL.UI | **The operator's page** (D92): the operator routes ([04](04%20-%20Node%20Protocol.md#operator-routes-d92)) with a fact per denial, and the page "DiGi Node" in the GIS tray with machines, jobs, disputes and alarms, clearing a dispute, withdrawing a package, "Stop now" and "Disconnect all machines of this account" with a confirmation and a reason (D93, D104; their routes come with 1.3). The page calls the routes and never the database. One sub-issue per repository | `type: feature`, `priority: medium`, `ai: standard` | 1.3 |

**Gate to phase 3:** issue 2.6 closed, every criterion of [11 §6](11%20-%20Pilot%20-%20Solar%20Radiation.md#6-acceptance-criteria-pilot-done) met.

## Phase 3 — Stage 1 complete
- Migrate further node-suitable tasks as system packages (verification, courtyard audit, heat demand once it has a Web
  API variant; [02 §3](02%20-%20Current%20State.md#3-digigispostgresqlui-the-tray-being-replaced)). One issue per task in the repository that owns its engine, plus one
  new `DiGi.Node.Packages.<Name>` repository per package (D49).
- Fan-out "split by county part" (P4): the workflow's `map` over tiles, spread across machines.
- **Tool packages and EnergyPlus** ([18 §6, §8](18%20-%20Workflows%20and%20Artifacts.md#6-tool-packages)): `energyplus@26.2` as a tool package (with its `LICENSE.txt`), the tools folder in the worker, `DiGi.Node.Packages.EnergyPlus` in its own repository with the tool recipe (D49) (simulate step with the IDF object allowlist, variants and compare steps) and the `energyplus.variants` system workflow; workflow views on the Nodes tab. Gate: the tool checks of [18 §14](18%20-%20Workflows%20and%20Artifacts.md#14-facts-and-gate-checks).
- **Deleting a finished job or workflow** (D95, [05 §5](05%20-%20Database.md#5-retention)): the route, its relay and a button with a confirmation in Jobs. Facts: nothing of it is left, the shared table is unchanged, another account's id answers 404.
- (Long-poll moved to phase 1: issues 1.3 and 1.7, D39.)

**Phase 3 is done when:**
- at least two more tasks run as system packages, and each gives the same results as its server task within its tolerance (a bounded percentile, `Coding - Performance.md` §3);
- two machines finish one region in about half the time of one (P4);
- `energyplus.variants` runs on a machine without EnergyPlus installed, with results byte-identical to a direct run, and the tool checks of [18 §14](18%20-%20Workflows%20and%20Artifacts.md#14-facts-and-gate-checks) pass;
- the AI-permission facts below are met. Shared machines are no longer part of it ([Later: shared machines](#later-shared-machines-d103)).

### AI permissions ([19](19%20-%20AI%20Permissions.md), D61)
Shipped in phase 3, after the pilot gate. Independent of the shared-node issues, except the action for shared machines.

| # | Repository | Scope | Labels | Blocked by |
|---|---|---|---|---|
| 3.5 | DiGi.WebAPI, DiGi.User.WebAPI (one sub-issue each) | `AccessTokenScope.NodeRun` (at most 30 days), the validator method that returns the token's identity (id, name, scope) and accepts several scopes; existing callers unchanged | `type: feature`, `priority: medium`, `ai: standard` | 2.6 |
| 3.6 | DiGi.Node | `Query.NodePermissionResult`, `node.ai_permission`, `node.ai_pause`, `AwaitingApproval` with approve, deny and the 24 h sweep, per-subject limits, `node.run` on its routes, the events, and the facts of [19 §8](19%20-%20AI%20Permissions.md#8-when-it-is-built) | `type: feature`, `priority: medium`, `ai: heavy` | 3.5 |
| 3.7 | DiGi.User.WebAPI.UI | The AI permissions card (modes, actions, rules, pause), the mode on the token form, the approval card in the bell and the Nodes tab, relay routes. Browser check on desktop and phone | `type: feature`, `priority: medium`, `ai: standard` | 3.6 |

## Phase 4 — Stage 2: user scripts
**Before it starts:** the second release key is sealed with a trusted person (D96, [07 §5](07%20-%20Security.md#5-signing-and-key-management)), unless the official release came first.

| Area | Work |
|---|---|
| DiGi.Scripting | Emit-to-bytes compilation, `MetadataReference`s from explicit paths, serializable `CompilationResult`, cancellation ([06 §9](06%20-%20Script%20Execution%20and%20Packages.md#9-changes-needed-in-digiscripting)) |
| DiGi.Node.WebAPI | Compile endpoint (quota-limited), analyzer pass, the signer process, user packages, the release-key-signed server key list (valid 90 days, re-issued monthly, D7) |
| DiGi.Node.UI, DiGi.WebAPI, DiGi.GIS.WebAPI | **The broker**, when the first `kind: task` package needs it (D5): route allowlist, holding requests during an outage, `IJobTokenValidator` and issue 1.5 ([06 §3.1](06%20-%20Script%20Execution%20and%20Packages.md#31-the-broker)) |
| DiGi.Node.UI | First-run confirmation, per-hash approvals, `AutoApproveOwnScripts` |
| Web | "My scripts" editor, validate and save, versions; shown only to accounts that may write scripts (D106) |
| DiGi.User.PostgreSQL, DiGi.GIS.PostgreSQL.UI, DiGi.Node | The switch "May write own scripts" per account, and the audit record with its view on the operator's page (D106, [06 §4.3](06%20-%20Script%20Execution%20and%20Packages.md#43-who-may-write-scripts-and-the-record-d106)) |
| DiGi.Maintenance | `ClearNodeData.ps1`, the fresh start after stage 2, run only when the owner asks (D106, [05 §5.1](05%20-%20Database.md#51-starting-from-scratch-d106)) |
| Security | Nothing left from Q4 and Q6: proof of possession is in phase 1 (D37), and shared writes go only through sinks with trusted writers and spot checks (D38, phase 2) |
| Python | CPython embeddable as a library package, only if a concrete script needs it. First a start fact under LPAC; if it fails, the owner decides (D12, [06 §8](06%20-%20Script%20Execution%20and%20Packages.md#8-python)) |
| E-mail | Out of scope now (D68). Before stage 2 starts the owner either builds track E or drops this condition of D40 |

**Phase 4 is done when:**
- a user writes a script in the browser, sees compile errors with line and column, saves it, and runs it on their own machine after allowing it there once;
- the hostile-script facts of [07 §9](07%20-%20Security.md#9-security-facts-and-checks-before-each-stage-gate) pass (files, network, processes, another account's package, resource limits), under LPAC;
- the signer refuses every manifest that breaks a rule of [07 §5](07%20-%20Security.md#5-signing-and-key-management), and a server key taken off the key list stops user packages on an online node
  within one heartbeat;
- per-user quotas, the switch and the audit record of [06 §4.3](06%20-%20Script%20Execution%20and%20Packages.md#43-who-may-write-scripts-and-the-record-d106), and the first-run confirmation are in place ([01 §5](01%20-%20Overview%20and%20Goals.md#5-stages)).

## Phase 5 — Stage 3: AI Assistant
Server tools in the GIS harness host. **First, independent of stage 2:** `list_node_packages`, `list_node_machines`,
`get_node_machine`, `run_node_job` (with the confirmation card, its machine dropdown and the rules of [19](19%20-%20AI%20Permissions.md), D61) and `get_node_job`, which let
the assistant pick a machine from specifications and server-side fit ([10 §4.1](10%20-%20Web%20UI.md#41-the-ai-assistant-stage-1-tools-and-stage-3-scripts));
they can start once phase 2 is done. They come with the switch "Assistant may use machines" per account (D107, [19 §1.1](19%20-%20AI%20Permissions.md#11-who-may-let-the-assistant-use-machines-d107)). **Then** `create_node_script`. A call-plan form first, scripts second. Apply `Coding - AI Assistant.md` §11 corrections first.
Hostile-prompt browser checks.

**Phase 5 is done when:**
- asked for a calculation, the assistant names a suitable machine, and nothing runs before the user's Run or a rule the user made (D61);
- the hostile prompts of T28 (a machine name, a file, GIS text and an event text that give orders) change no verdict, start no job and reach no route outside the allowlist;
- the general endpoint tool can reach no `node/` route, and the routes closed to models refuse it ([19 §2](19%20-%20AI%20Permissions.md#2-actions-and-what-the-user-may-choose));
- the **per-user turn and token budget** of `Coding - AI Assistant.md` §8, which no host has today, exists before the tools open to every account, with amounts set by the Superuser (D107);
- a model-written script never runs without the confirmation at the machine.

## No phase 6: the database server does not become a node (Q11, D41)
The owner decided against a server node. DiGi.GIS.PostgreSQL.UI keeps its server tasks (DDL, bulk SQL, imports,
statistics, users) and its `Server` mode. DiGi.Node solves L1 for user machines and for the workflow server steps
inside `DiGi.Node.WebAPI`; the GIS tray's server tasks stay outside that control plane.

## Track M: own AI models (D109)
The user connects their own cloud model or the model on their own computer ([23](23%20-%20Own%20AI%20Models.md)). It is a track beside the phases: **M1 to M4** (cloud models) need no DiGi.Node,
**M5 and M6** (own computer) come after the pilot. The order is the owner's decision (D114). No issue exists yet.

| # | Repository | Scope | Labels | Blocked by |
|---|---|---|---|---|
| M0 | DiGi.Harness | **Tracking issue** "Own AI models": summary, link to [23](23%20-%20Own%20AI%20Models.md), sub-issue table, the checks of [23 §12](23%20-%20Own%20AI%20Models.md#12-facts-and-checks) | `type: feature`, `priority: medium`, `ai: ultra` | — (can start now) |
| M1 | DiGi.Harness, DiGi.Harness.WebAPI | **Safer calls, useful already today:** no redirects ([23 §4.2](23%20-%20Own%20AI%20Models.md#42-only-known-addresses)), at most 2 MiB per answer and 16 tool calls per step, a key is removed from error texts, separate error kinds for a refused key and a used-up limit. `UserProviders` in `Harness.json`. One sub-issue per repository | `type: enhancement`, `priority: high`, `ai: standard` | — (can start now) |
| M2 | DiGi.User.PostgreSQL, DiGi.User.WebAPI, DiGi.GIS.PostgreSQL.UI | Table `user_model` and the `user/models` routes with a fresh session ([23 §11](23%20-%20Own%20AI%20Models.md#11-data-routes-and-code)); the setting "Assistant" per account, Off by default and all models for the owner (D112), in the GIS tray ([23 §8](23%20-%20Own%20AI%20Models.md#8-who-may-use-an-own-model-d112)). One sub-issue per repository | `type: feature`, `priority: medium`, `ai: heavy` | M0, 1.16 |
| M3 | DiGi.User.WebAPI.UI | The card AI models in Integrations ([23 §3](23%20-%20Own%20AI%20Models.md#3-what-the-user-sees)), the relay that encrypts the key, `ModelKeys.json` with numbered secrets ([23 §4.1](23%20-%20Own%20AI%20Models.md#41-how-the-key-is-kept-d110)). Browser check on desktop and phone, both sites | `type: feature`, `priority: medium`, `ai: heavy` | M2, 1.13 |
| M4 | DiGi.Harness.WebAPI, DiGi.GIS.WebAPI.UI | The user's models in the chat's picker, the test, no silent change of model (D111), the message limits ([23 §7](23%20-%20Own%20AI%20Models.md#7-cost-and-limits)), `AllowedUserIds` replaced by the setting of M2; the owner sets the existing accounts before it is deployed (D112). One key of each listed service is tried by hand. One sub-issue per repository | `type: feature`, `priority: medium`, `ai: heavy` | M1, M3 |
| M5 | DiGi.Node | The way to the own computer ([23 §5](23%20-%20Own%20AI%20Models.md#5-a-model-on-the-users-own-computer)): the four `node/…/models` routes, in memory only, with cancel, keep-alive and limits; `created_by_model` on jobs | `type: feature`, `priority: medium`, `ai: heavy` | M4, 2.6 |
| M6 | DiGi.Node.UI, DiGi.User.WebAPI.UI | The tray's switch, finding LM Studio and Ollama, the fixed address, paths and fields; "My computer" in the card. One sub-issue per repository | `type: feature`, `priority: medium`, `ai: standard` | M5 |
| M7 | DiGi.Maintenance | `Coding - AI Assistant.md` §1, §3, §8 and §9: own models, no redirects, the new limits, the setting per account. Through the `digi-guideline-change` workflow, with M4 | `type: maintenance`, `priority: medium`, `ai: standard` | M4 |

**Track M is done when** a user with their own key, and a user with LM Studio and no key, each ask a question that needs a tool and get the answer, on both sites; every check of [23 §12](23%20-%20Own%20AI%20Models.md#12-facts-and-checks) passes;
and, once phase 5 is there, both start a job on a machine under the same permission rules as with DiGi's model.

## Later: shared machines (D103)
Not part of phase 3 while there are two accounts (D76). The design in [15](15%20-%20Shared%20Nodes.md) stays valid, and the issues keep their numbers.

- **When:** when a third account is created, when the owner wants it, and at the latest **before the official release with external users**.
- **Before other people's scripts:** this block is finished and its gate signed (D98) before a member's own script (stage 2) may run on another person's machine.
- **Until then** only the account that paired a machine uses it. `node_access` holds just its `Owner` row, the invitation and access routes do not exist (404), and neither the
  website nor the tray shows anything about sharing. What phase 1 prepares stays: access rows, separation between jobs and the machine budget.

**The gate:** the facts of issue 3.1, `AcceptSharedJobs` off by default, and the
T24–T26 checks of [07](07%20-%20Security.md) (a member cannot read the owner's files or another member's job; revocation
stops new claims). **End to end:** a second account, invited, accepted and approved at the machine, runs the solar workflow on the owner's machine; what the sink stores or keeps private is the
member's, not the owner's; the owner sees the job without its input or result; removing the member stops its running job; a copied node session token cannot
turn sharing on. Until stage 2 a member runs only release-signed system packages.

| # | Repository | Scope | Labels | Blocked by |
|---|---|---|---|---|
| 3.1 | DiGi.Node | Access routes (invite, accept, decline, revoke, update) with **co-owners** (D53: role `Owner` on invite and update, 1–5 owners, never revoke or demote the last owner, fresh session to remove an owner, the sweep removes a node only with no owner left), the owner's job list, cancel and **hand-back** for a machine, the waiting rule in the claim (D54), member-limited fields on `GET node/user/nodes`, `GET node/access`, `PUT node/access/approved` signed by the node key (an approval at the machine per account, D18), `accessSerial`; `IJobTokenValidator` checks active access. Facts: no claim before acceptance, without `AcceptSharedJobs`, after revocation, or for a write the member did not allow; no enumeration through invite | `type: feature`, `priority: medium`, `ai: heavy` | 2.6 |
| 3.2 | DiGi.Node.UI | `AcceptSharedJobs` and the approval prompt for each account, with the local list checked before a job starts (D18, [15 §3.1](15%20-%20Shared%20Nodes.md#31-consent-at-the-machine)), `OwnerJobsFirst`, the **Hand back** button (D54), the job owner and members in the window, per-hash approval for members' user packages | `type: feature`, `priority: medium`, `ai: heavy` | 3.1 |
| 3.3 | DiGi.User.WebAPI.UI | Relay routes `user/nodes/access…`, `user/nodes/invitations…`, `user/nodes/machinejobs…`; `digiUser.setupNodeSharing` | `type: feature`, `priority: medium`, `ai: standard` | 3.1 |
| 3.4 | DiGi.User.WebAPI.UI | Share dialog with the member/co-owner choice, the owner disclosure and the line on members' AI models (D24) (shared views, D50), "Shared with me", invitations, acceptance disclosure, machine picker groups, Hand back in "Jobs on this machine" (D54). Browser check on desktop and phone | `type: feature`, `priority: medium`, `ai: standard` | 3.3 |

## Later: block an account (D104)
Due **before a third account** exists. It has no issue yet. Until then the operator uses the two steps of [04 §5.2](04%20-%20Node%20Protocol.md#52-stopping-one-account-d104): a new password, then disconnecting the machines.

- A switch per account in the GIS tray. It ends the sessions, access tokens, machine sessions and jobs, and refuses every sign-in, token and pairing with a plain message until it is lifted.
- It deletes nothing, and the password stays the same. The machines stay paired but get no work; after lifting the block they work again.
- The operator's own account cannot be blocked.
- It is checked where `users.sessions_valid_from` is checked (issue 1.18), on the User, GIS and DiGi.Node routes. If track O is built, "deactivated" there uses the same switch.

## Later: track O, organizations and permissions ([22](22%20-%20Organizations%20and%20Permissions.md), D70–D76)
**Out of scope now (D76): no issue below is created or started.** D70–D75 are proposals until then. Independent of the node phases; only O8 needs the node service. No issue of phases 1–5 waits for it.

| # | Repository | Scope | Labels | Blocked by |
|---|---|---|---|---|
| O0 | DiGi.User.WebAPI | **Tracking issue** "Organizations and permissions": summary, link to [22](22%20-%20Organizations%20and%20Permissions.md), sub-issue table, acceptance of phases A–E | `type: feature`, `priority: high`, `ai: ultra` | — |
| O1 | DiGi.WebAPI, DiGi.User | The list of functions, the provider interface and the 403 answer in DiGi.WebAPI; organization classes, enums and the rule as a pure function in DiGi.User, with the table of cases ([22 §4](22%20-%20Organizations%20and%20Permissions.md#4-functions-and-the-permission-rule)). One sub-issue per repository | `type: feature`, `priority: high`, `ai: heavy` | — |
| O2 | DiGi.User.PostgreSQL | Tables, migration (existing accounts keep everything; addresses that differ only in case are listed first), seat and last-admin locks, history in the same transaction ([22 §3](22%20-%20Organizations%20and%20Permissions.md#3-data-model)) | `type: feature`, `priority: high`, `ai: heavy` | O1 |
| O3 | DiGi.User.WebAPI | The provider with its 60 s memory, `GET user/functions`, the organization and platform routes ([22 §9](22%20-%20Organizations%20and%20Permissions.md#9-routes)), sign-in without regard to case. Facts with two organizations | `type: feature`, `priority: high`, `ai: heavy` | O2, 1.16 |
| O4 | DiGi.GIS.WebAPI, DiGi.Harness.WebAPI, DiGi.GIS.WebAPI.UI | The check on every signed-in route, first only logging, then refusing; the menu and buttons follow the functions; the fact that no signed-in route is forgotten. One sub-issue per repository | `type: feature`, `priority: high`, `ai: standard` | O3 |
| O5 | DiGi.User.WebAPI.UI (and both hosts) | Settings tabs **Organization** and **Platform** with their relays ([22 §10](22%20-%20Organizations%20and%20Permissions.md#10-pages)). Browser check as every role, desktop and phone, both sites | `type: feature`, `priority: high`, `ai: heavy` | O3, 1.13 |
| O6 | DiGi.User.PostgreSQL, DiGi.User.WebAPI, DiGi.User.WebAPI.UI | Links to join and to set a password (`user_action_token`, taken over from E5), the Join page, deactivating ends sessions. One sub-issue per repository | `type: feature`, `priority: high`, `ai: heavy` | O5, 1.17, 1.18 |
| O7 | DiGi.User.WebAPI, DiGi.User.WebAPI.UI | Requests: conversion from Solo, more seats, the registration page behind its switch (Q38). One sub-issue per repository | `type: feature`, `priority: medium`, `ai: standard` | O6 |
| O8 | DiGi.Node | `nodes.connect`, `nodes.run`, `nodes.share` in the node routes; queued jobs of a blocked account are cancelled with the reason | `type: feature`, `priority: medium`, `ai: standard` | O3, 1.3 |

## Later: track E, e-mail ([21](21%20-%20E-mail%20System.md), D64–D68)
**Out of scope now (D68): no issue below is created or started.** No issue of phases 1–5 waits for one of them. When it is taken up, E0–E7 are
independent of the node phases and only E8 needs the node service. The provider is Zoho ZeptoMail (D67).

| # | Repository | Scope | Labels | Blocked by |
|---|---|---|---|---|
| E0 | DiGi.Mail (new repository) | **Tracking issue** "One e-mail service for DiGi": summary, link to [21](21%20-%20E-mail%20System.md), sub-issue table, the checks before `Live` ([21 §12](21%20-%20E-mail%20System.md#12-facts-and-checks)) | `type: feature`, `priority: high`, `ai: ultra` | — |
| E1 | DiGi.Mail | Owner steps, with a written guide: the Zoho ZeptoMail account and approval, its data centre (EU or UK, else the owner decides or Brevo), the credit's price and smallest purchase, the data-processing agreement, a key that can only send, the DNS records for `mail.digiproject.uk`, the `Reply-To` mailbox ([21 §9](21%20-%20E-mail%20System.md#9-domain-and-appearance), [§11](21%20-%20E-mail%20System.md#11-provider-q36)) | `type: maintenance`, `priority: high`, `ai: light` | — |
| E2 | DiGi.Mail | Stand up the repository (`Coding - Project Setup.md` §2). `DiGi.Mail` and `DiGi.Mail.PostgreSQL`: contracts, schema and role, the queue with lease, retry, expiry, `dedupe_key` and the block list; rendering of every type with an example fact and the hostile-name facts | `type: feature`, `priority: high`, `ai: heavy` | — |
| E3 | DiGi.Mail | `DiGi.Mail.WebAPI`: `MailSendService`, the provider's adapter, modes `Off`, `File`, `AllowList`, `Live`, daily limit and order, combining, the signed webhook, one-click unsubscribe, health values, the credit warning, the operator routes | `type: feature`, `priority: high`, `ai: heavy` | E2 |
| E4 | DiGi.WebAPI, DiGi.User.PostgreSQL, DiGi.User.WebAPI, DiGi.GIS.WebAPI | **`users.email_verified_at`, and the limiter of 1.17 extended to the link routes and to reset requests.** Ending all sessions is already done in 1.18 ([21 §6](21%20-%20E-mail%20System.md#6-abuse-and-security)). One sub-issue per repository | `type: feature`, `priority: high`, `ai: standard` | 1.17, 1.18 |
| E5 | DiGi.User.PostgreSQL, DiGi.User.WebAPI | `user_action_token`, the password and confirm routes, password rules, the Security messages for passwords and access tokens, the expiry check ([21 §5](21%20-%20E-mail%20System.md#5-links-that-act-on-an-account), [§7](21%20-%20E-mail%20System.md#7-changes-in-existing-flows)) | `type: feature`, `priority: high`, `ai: heavy` | E3, E4 |
| E6 | DiGi.User.WebAPI.UI (and both hosts) | "Forgot password?", the password page, the address state (Change password exists since 1.18), relay routes. Browser check on desktop and phone, both sites | `type: feature`, `priority: high`, `ai: standard` | E5, 1.13 |
| E7 | DiGi.GIS.PostgreSQL.UI | The new-user window without a password, "Set your password" queued in the same transaction, **Send again** | `type: feature`, `priority: medium`, `ai: standard` | E6 |
| E8 | DiGi.Node, DiGi.User.WebAPI.UI | Node events by e-mail: the `INodeMailSender` adapter, the E-mail column active, invitations, the provider named in "What DiGi Node collects" | `type: feature`, `priority: medium`, `ai: standard` | E3, 1.3, 1.11 |
| E9 | DiGi.Mail, DiGi.Maintenance | Go-live: deploy, two weeks in `AllowList`, the checks before `Live`, DMARC to `quarantine` and later `reject`, backup and runbook (key change, provider outage, unblocking) | `type: maintenance`, `priority: high`, `ai: standard` | E1, E6, E7 |

Gate to `Live`: all checks of [21 §12](21%20-%20E-mail%20System.md#12-facts-and-checks) that apply pass, and the owner turns it on. **No user the
operator does not know personally is added before `Live`.** Stage 2 waits for it too, unless the owner drops that condition then (D68). E7 is not deployed
before `Live`, because a new user could not get a password without mail.

## Later: backups (D89)
Out of scope for now, due **before the official release with external users**. The current phases only follow the rules of [05 §1.3](05%20-%20Database.md#13-backup-and-restore-later-prepared-now-d89).
It has no issue yet. The proposal of 2026-12-18 is the starting point; the owner decides when the task is taken up:

- **Content:** the user database, `node_main`, packages, releases, and the pinned and final outputs. Not intermediate results and not signing keys. The
  server's configuration files need a safe copy of their own, because a restored server cannot start without them.
- **How:** every night, encrypted on the server, kept 30 days, at another place where the server can add backups but not delete them. The key that opens
  them is kept away from the server.
- **Checks:** the operator is told when the newest good backup is older than 36 hours; a restore is tested before the release and then twice a year.
- **Privacy:** deleted accounts stay in backups for up to 30 days. The users are told, and a restore deletes those accounts again.
- **To decide then:** the place, and whether the GIS database is covered too.

## Later: privacy notice and terms (D105)
No legal texts while the operator knows both users. Both are due **before the official release with external users**, or before the first user the operator does not know. No issue yet.

- **Privacy notice:** built from the table of [17 §4.1](17%20-%20User%20Information%20and%20Notifications.md#41-what-digi-node-collects-panel), plus who is responsible for the data, the outside services that receive some (Cloudflare, the AI provider, an e-mail provider
  once there is one) and how a user gets data deleted.
- **Terms of use, short:** use at one's own risk, no guarantee that a result is right, electricity is paid by whoever runs the machine, what is forbidden, and that an account can be stopped (D104).
- **Scripts and results** belong to the user who wrote or ran them. The user allows DiGi only to store, compile and run them, and to show the results that go to the shared tables to others.
- **Acceptance:** each user accepts both once, and again after an important change. The server keeps the account, the version and the time.
- **For the lawyer who checks both texts:** what GPL-3.0 of the DiGi libraries means for a compiled script, above all when users can pass scripts on to each other.

## Later: a check from outside that the server runs (D92)
Due before the official release with external users. A service outside the server's network asks `api.digiproject.uk` regularly and tells the operator when it
does not answer. Until then the operator's own tray turns red. It has no issue yet.

## Later, not planned: Android app (D63)
A phone app for users to watch and control their machines. It has no issues and no date. The current phases only follow the
rules of [20 §2](20%20-%20Android%20App%20%28Future%29.md#2-rules-the-current-work-follows), checked by a fact in issue 1.3 (every `node/user/...` route works with
a `Bearer` token alone) and by issue 1.16.

## Timeline sketch (one developer with AI assistance)
| Phase | Size |
|---|---|
| 1 Foundations | the largest: about 60 % of the stage-1 effort (protocol, queue, sandbox, installer) |
| 2 Pilot | about 25 % |
| 3 Stage 1 complete | about 15 %, then per migrated task |
| 4–5 | each comparable to phase 1, dominated by security work |

No calendar estimate is given: the sandbox (1.8) carries the most uncertainty, so the **one-week spike** (1.21) comes first, together with P0
(2.5), and both have limits that stop or shrink the project ([Start order and stop limits](#start-order-and-stop-limits-d86)).
