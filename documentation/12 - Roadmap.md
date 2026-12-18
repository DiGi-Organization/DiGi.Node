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

## Phase 1 — Foundations
| # | Repository | Scope | Labels | Blocked by |
|---|---|---|---|---|
| 1.0 | DiGi.Node | **Tracking issue** "DiGi.Node — user machines as compute nodes": summary, link to `documentation/`, sub-issue table, end-to-end acceptance (stage 1) | `type: feature`, `priority: medium`, `ai: ultra` | — |
| 1.1 | DiGi.Node | `DiGi.Node` + `DiGi.Node.Runtime` projects: contracts (`Node`, `NodeJob`, `PackageManifest`, `NodeTaskResult`), enums (each starting with `Undefined`), status derivation `Query.NodeStatus` and `Query.NodeJobStatus` (lease → `Interrupted`), manifest canonicalisation with the `execution` block, signature checks, capability → route-template table with the idempotent-write flag. `INodeJobContext` with `CheckpointJson`/`SaveCheckpointAsync`. `NodeSpecification`, `PackageRequirements` and `Query.NodeFitResult` with a case-table fact. Serialization facts; pinned enum values | `type: feature`, `priority: medium`, `ai: heavy` | 1.0 |
| 1.2 | DiGi.Node | `DiGi.Node.PostgreSQL` in its own database `node_main` (role `digi_node`, `user_id` account keys, `IUserDirectory`, the reconciliation sweep with a fact: delete a user in the test user database, run the sweep past the grace period, no row of that user is left in `node.*`; [05 §1](05%20-%20Database.md#1-where-the-tables-live)): tables (with `node_access` and its `Owner` row from the start, so sharing later needs no new claim), claim/acknowledge through access rows, per-job reservations and the free-budget predicate under a node-row lock (a fact: two concurrent claims never over-book one node), `claim_id` and `job_claim` history, `node.event` written in the same transaction as every change (a fact per transition), lease and resume-window sweep, taking a job back from `Queued` up to 24 h (D59; a fact: a claim and a resume at the same moment, exactly one wins), checkpoints, retention. Facts on `Node_PostgreSQL_Test.conf`, including every interruption transition of [16 §10](16%20-%20Interruptions%20and%20Slow%20Networks.md#10-facts-and-gate-checks) | `type: feature`, `priority: medium`, `ai: heavy` | 1.1 |
| 1.3 | DiGi.Node | `DiGi.Node.WebAPI`: pairing with the node's public key (repeatable token answer), session challenge and 15-minute session tokens, two-phase key rotation (D37, [04 §2.5](04%20-%20Node%20Protocol.md#25-session-tokens-proof-of-possession)), heartbeat, jobs (node and user routes, `abandon`, `resume`, complete from any claim, `requestId`, `rerun`), packages with `Range`/`ETag`, releases feed, fit routes with the server ranking, `node.read` opted in on the read routes, the event routes and preferences, `NodeSweepService` (sweeps and timely events, and the `INodeMailSender` seam with a sender that sends nothing, D40), the long-poll heartbeat with the per-node wake-up signal and `maxWaitSeconds` (D39; facts: a held heartbeat answers within 1 s of a job insert, `maxWaitSeconds = 0` restores polling, a held node stays Available), the head start of the best-ranked free machine (D57) and the default machine (D58), the `Node.json` kill switch (D36: open to every signed-in account; `Enabled: false` → `503 NodeServiceDisabled` on user routes, no claims; a fact for each state). Node-key facts: a wrong, reused or expired challenge, a wrong purpose prefix and a key older than 30 days are each refused. `ControllerActivation` facts, ownership 404 facts, a fact per `node.read` route and a refusal fact on every other route | `type: feature`, `priority: medium`, `ai: heavy` | 1.2 |
| 1.4 | DiGi.WebAPI | `AccessTokenScope.NodeRead` (`NodeRun` follows in issue 3.5, D61). `IJobTokenValidator` (the twin of `IAccessTokenValidator`) is deferred with the broker (D5) | `type: feature`, `priority: medium`, `ai: standard` | 1.1 |
| 1.5 | DiGi.GIS.WebAPI | **Deferred (Q3): not needed by the pilot**, whose node step has no network. Create it only when a broker-based `kind: task` package needs GIS routes: accept job tokens on those routes through `IJobTokenValidator`; every other route stays session-only | `type: feature`, `priority: low`, `ai: heavy` | 1.4 |
| 1.6 | DiGi.UI.Windows | `TrayApplicationContextOptions.SingleInstanceName` (D44): mutex `Global\<name>-<user SID>` taken before the icon exists, activation pipe with an explicit security descriptor, `IsSecondaryInstance`, the other-session answer; facts for the secondary start, `activate` and the pipe's descriptor | `type: enhancement`, `priority: low`, `ai: standard` | — |
| 1.7 | DiGi.Node.UI (new repository) | Stand up the repository (`Coding - Project Setup.md` §2), tray skeleton on `TrayApplicationContext`, pairing UI, the long-poll heartbeat (cancelled and re-sent on a local state change, D39), settings, the node key (CNG, TPM else software, export disabled; `identity.json`; the session token in memory only; two-phase key rotation with a power-cut fact; D37). Several jobs at once within the machine budget, the budget settings and the memory-pressure watch (stop claiming, interrupt the newest job). **One Windows profile at a time per PC, in fair turns** (`Global\DiGi.Node.Run` mutex and `.Waiting` event, D55; check with two Windows accounts). Control and data channels, atomic local writes, `journal.json` and the outbox, start after an unclean stop, sleep/shutdown/exit handling, `KeepAwakeWhileRunning` ([16 §6](16%20-%20Interruptions%20and%20Slow%20Networks.md#6-the-node-side)). `FaultInjectingHttpMessageHandler` facts | `type: feature`, `priority: medium`, `ai: heavy` | 1.3, 1.6 |
| 1.8 | DiGi.Node.UI | `DiGi.Node.Worker`: AppContainer (one profile per job, the package-cache capability SID) **or LPAC per the manifest's `sandbox`** (D42: `Undefined` and `gpu` + `Lpac` rejected, the mode logged and shown) + Job Object launcher, each job's Job Object nested in the node's **budget Job Object** (CPU hard cap, memory backstop) with its reservation applied (memory limit, core affinity, `DOTNET_PROCESSOR_COUNT`, process limit; [06 §3.2](06%20-%20Script%20Execution%20and%20Packages.md#32-machine-budget-and-concurrent-jobs)), package loader (`AssemblyLoadContext` from the file map), resumable package downloads, JSON-lines protocol, **no broker** (D5: built with the first `kind: task` package), checkpoints, **canary package and facts** (with the residue probe; the canary runs in both modes and checks that LPAC denies what the AppContainer allows, such as an object granted only to `ALL APPLICATION PACKAGES`), **the benchmark** in the canary package with its triggers, the budget's threads and Measure again (D60, [04 §3.2](04%20-%20Node%20Protocol.md#32-benchmark)), **a start fact per system package in its declared mode**, the self-contained worker started from the app folder under both modes (D47) | `type: feature`, `priority: high`, `ai: ultra` | 1.7 |
| 1.9 | DiGi.Node.UI | Velopack packaging, self-contained `win-x64` (D47; release checklist: latest 10.0.x runtime; measure the delta after a runtime patch), `Setup.exe`, update banner and flow, the data folder outside the install folder with checks that a repair keeps it and an uninstall cleans it (D6, [09 §7](09%20-%20Installer%20and%20Updates.md#7-uninstall)), release-index signature check; the current and the next release key created on separate media, stored in different places (D7, [07 §5](07%20-%20Security.md#5-signing-and-key-management)); no Authenticode signing (Q18, [09 §3](09%20-%20Installer%20and%20Updates.md#3-code-signing)), the install instructions show SmartScreen's Run anyway | `type: feature`, `priority: medium`, `ai: heavy` | 1.7 |
| 1.10 | DiGi.User.WebAPI.UI | Relay routes `user/nodes...` (with the fit and event routes), `digiUser.setupNodeActivity` and `setupNodeBell`, `digiUser.setupNodes` (specification line, details panel, Can run), `setupNodePairing`, the default machine (D58), `setupNodeJobs` (fit marks in the machine picker) | `type: feature`, `priority: medium`, `ai: standard` | 1.3 |
| 1.11 | DiGi.User.WebAPI.UI (one line in the layouts of DiGi.GIS.WebAPI.UI and DiGi.WebAPI.UI) | Nodes tab views and style (shared by every host, D50): Machines, pairing approval, Run, Jobs, Activity, banners, the header bell `_NodeBell.cshtml` on every page of both sites, also with a collapsed header (D62), "What DiGi Node collects". Browser check on desktop and phone | `type: feature`, `priority: medium`, `ai: standard` | 1.10, 1.13 |
| 1.13 | DiGi.User.WebAPI.UI + DiGi.GIS.WebAPI.UI + DiGi.WebAPI.UI | **Settings tabs** (independent of nodes, can start now): routes `/settings` → `/settings/account`, `/settings/integrations`, `/settings/nodes` with a 404 for a tab the host does not list; DiGi.User.WebAPI.UI becomes a Razor class library shipping the shared views (D50): the GIS `Settings.cshtml` split into `SettingsAccount` and `SettingsIntegrations` (access tokens move), `SettingsNodes`, `_SettingsTabs.cshtml` and the settings styles; the `SettingsTabs` host option; both hosts delete their `Settings.cshtml` and list all three tabs; a fact that an unlisted tab answers 404; update `Coding - WebAPI Access Tokens.md` §1/§4 in the same change ([10 §1](10%20-%20Web%20UI.md#1-settings-structure)) | `type: enhancement`, `priority: medium`, `ai: standard` | — |
| 1.12 | DiGi.Maintenance | `BuildAll.ps1` order (DiGi.Node after DiGi.Core, DiGi.WebAPI and the engines its server steps use; DiGi.Node.UI after DiGi.UI.Windows; each `DiGi.Node.Packages.<Name>` after DiGi.Node and its engine, D49); `CheckHostDependencies.ps1` entries for `DiGi.Node.UI` and the worker; `Deploy.ps1` for the extension, the signer and the releases folder; a one-time setup script for `node_main` and its role, and the backup job covering both databases; `PublishNodePackage.ps1` (build, closure check, sign, upload) | `type: maintenance`, `priority: medium`, `ai: standard` | 1.3, 1.9 |
| 1.14 | DiGi.Node | **Workflows and artifacts** ([18](18%20-%20Workflows%20and%20Artifacts.md)): `INodeStep`/`INodeStepContext` in `DiGi.Node.Runtime`, `NodeWorkflow` and the manifest's `kind`, `inputs`, `outputs`, `tools` and `deterministic`; tables `node.artifact`, `node.artifact_ref`, `node.workflow`, `node.workflow_step` and the job columns; artifact routes with `Range`, hash, size and type checks; the workflow engine (validation, expansion, `map`, reduce, failure policy, memoisation per account); the server steps' queue with `server.upload` and `server.result`; retention and quotas in `NodeSweepService`. Facts of [18 §14](18%20-%20Workflows%20and%20Artifacts.md#14-facts-and-gate-checks) | `type: feature`, `priority: medium`, `ai: ultra` | 1.2 |
| 1.15 | DiGi.Node.UI | The worker runs `kind: step`: artifact downloads and uploads on the data channel, the artifact cache with its size cap, type-allowlisted loading, declared outputs only. The tools folder and its capability SID are prepared for phase 3 | `type: feature`, `priority: medium`, `ai: heavy` | 1.8, 1.14 |

Gate to phase 2: **the sandbox canary passes on a clean Windows 11 and a clean Windows 10 machine**, the
security facts of [07 §9](07%20-%20Security.md#9-security-facts-and-checks-before-each-stage-gate) are green, and the
power-off and slow-network gate checks of [16 §10](16%20-%20Interruptions%20and%20Slow%20Networks.md#10-facts-and-gate-checks)
pass with the canary package (a long-running variant that saves checkpoints).

## Phase 2 — Pilot (stage 1 with one script)
| # | Repository | Scope | Labels | Blocked by |
|---|---|---|---|---|
| 2.1 | DiGi.Node | Server steps for the pilot: `server.gis.buildingtiles` (by county part `id`, with the context radius and `skipExisting`), `server.gis.epw`, `server.gis.storesolarradiation` (validation per element, `SharedDataWriterUserIds` with a fact per meaning, results of other accounts kept as a private output, the 2 % server re-solve with a parity fact and a planted-mismatch fact that rejects the batch, the disputed mark; D38, [07 §6](07%20-%20Security.md#6-result-integrity)) and the signed solar system workflow ([18 §9](18%20-%20Workflows%20and%20Artifacts.md#9-example-the-solar-pilot-as-a-workflow)) | `type: feature`, `priority: medium`, `ai: heavy` | 1.14 |
| 2.2 | DiGi.GIS.PostgreSQL | R2: separate the solar compute of `WebAPIBuildingSolarRadiationSolveTask` from its HTTP calls into a UI-free library without ASP.NET | `type: refactor`, `priority: medium`, `ai: heavy` | — |
| 2.3 | DiGi.GIS.PostgreSQL.UI | The tray's task calls the separated compute. No behaviour change | `type: refactor`, `priority: low`, `ai: light` | 2.2 |
| 2.4 | DiGi.Node.Packages.Solar (new repository, D49) | Stand up the repository (`Coding - Project Setup.md` §2, public, GPL-3.0) and `DiGi.Node.Runtime.Testing` in DiGi.Node (fake `INodeStepContext`, artifact fixtures); `DiGi.Node.Packages.Solar`: the `SolveStep` adapter, parameter schema, facts on tile artifacts from `DiGi.Test/files` | `type: feature`, `priority: medium`, `ai: standard` | 1.14, 2.2 |
| 2.5 | DiGi.Node | P0 measurement report (data volumes, compression, server CPU), recorded in [11 §4](11%20-%20Pilot%20-%20Solar%20Radiation.md#4-data-volumes). Includes the uplink bytes for one county part before and after `gzip` in nginx, and nginx's `client_max_body_size` and `proxy_read_timeout` against [16 §8.7](16%20-%20Interruptions%20and%20Slow%20Networks.md#87-the-proxies-cloudflare-free-plan-and-nginx) | `type: performance`, `priority: high`, `ai: standard` | — (can start now) |
| 2.6 | DiGi.Node | P3 end-to-end acceptance ([11 §6](11%20-%20Pilot%20-%20Solar%20Radiation.md#6-acceptance-criteria-pilot-done)) | `type: test`, `priority: medium`, `ai: heavy` | 1.11, 1.15, 2.1, 2.4 |
| 2.7 | DiGi.GIS.WebAPI | The direct write routes `setsolarradiation` and `setsolarradiations` check the same writer list as the sinks, instead of only the service-wide `AllowUpdateSolarRadiationData` flag (today every account writes while it is on, and the last writer wins; [07 §6](07%20-%20Security.md#6-result-integrity)). A refusal fact for an account outside the list. Independent of DiGi.Node, can start now | `type: bug`, `priority: high`, `ai: standard` | — |

## Phase 3 — Stage 1 complete
- Migrate further node-suitable tasks as system packages (verification, courtyard audit, heat demand once it has a Web
  API variant; [02 §3](02%20-%20Current%20State.md#3-digigispostgresqlui-the-tray-being-replaced)). One issue per task in the repository that owns its engine, plus one
  new `DiGi.Node.Packages.<Name>` repository per package (D49).
- Fan-out "split by county part" (P4): the workflow's `map` over tiles, spread across machines.
- **Tool packages and EnergyPlus** ([18 §6, §8](18%20-%20Workflows%20and%20Artifacts.md#6-tool-packages)): `energyplus@26.2` as a tool package (with its `LICENSE.txt`), the tools folder in the worker, `DiGi.Node.Packages.EnergyPlus` in its own repository with the tool recipe (D49) (simulate step with the IDF object allowlist, variants and compare steps) and the `energyplus.variants` system workflow; workflow views on the Nodes tab. Gate: the tool checks of [18 §14](18%20-%20Workflows%20and%20Artifacts.md#14-facts-and-gate-checks).
- (Long-poll moved to phase 1: issues 1.3 and 1.7, D39.)

### Shared nodes ([15](15%20-%20Shared%20Nodes.md))
Shipped in phase 3, after the pilot gate (Q26, D52). Gate: the facts of issue 3.1, `AcceptSharedJobs` off by default, and the
T24–T26 checks of [07](07%20-%20Security.md) (a member cannot read the owner's files or another member's job; revocation
stops new claims). Until stage 2 a member runs only release-signed system packages.

| # | Repository | Scope | Labels | Blocked by |
|---|---|---|---|---|
| 3.1 | DiGi.Node | Access routes (invite, accept, decline, revoke, update) with **co-owners** (D53: role `Owner` on invite and update, 1–5 owners, never revoke or demote the last owner, fresh session to remove an owner, the sweep removes a node only with no owner left), the owner's job list, cancel and **hand-back** for a machine, the waiting rule in the claim (D54), member-limited fields on `GET node/user/nodes`, `GET node/access`, `accessSerial`; `IJobTokenValidator` checks active access. Facts: no claim before acceptance, without `AcceptSharedJobs`, after revocation, or for a write the member did not allow; no enumeration through invite | `type: feature`, `priority: medium`, `ai: heavy` | 2.6 |
| 3.2 | DiGi.Node.UI | `AcceptSharedJobs` consent prompt, `OwnerJobsFirst`, the **Hand back** button (D54), the job owner and members in the window, per-hash approval for members' user packages | `type: feature`, `priority: medium`, `ai: heavy` | 3.1 |
| 3.3 | DiGi.User.WebAPI.UI | Relay routes `user/nodes/access…`, `user/nodes/invitations…`, `user/nodes/machinejobs…`; `digiUser.setupNodeSharing` | `type: feature`, `priority: medium`, `ai: standard` | 3.1 |
| 3.4 | DiGi.User.WebAPI.UI | Share dialog with the member/co-owner choice and the owner disclosure (shared views, D50), "Shared with me", invitations, acceptance disclosure, machine picker groups, Hand back in "Jobs on this machine" (D54). Browser check on desktop and phone | `type: feature`, `priority: medium`, `ai: standard` | 3.3 |

### AI permissions ([19](19%20-%20AI%20Permissions.md), D61)
Shipped in phase 3, after the pilot gate. Independent of the shared-node issues, except the action for shared machines.

| # | Repository | Scope | Labels | Blocked by |
|---|---|---|---|---|
| 3.5 | DiGi.WebAPI, DiGi.User.WebAPI (one sub-issue each) | `AccessTokenScope.NodeRun` (at most 30 days), the validator method that returns the token's identity (id, name, scope) and accepts several scopes; existing callers unchanged | `type: feature`, `priority: medium`, `ai: standard` | 2.6 |
| 3.6 | DiGi.Node | `Query.NodePermissionResult`, `node.ai_permission`, `node.ai_pause`, `AwaitingApproval` with approve, deny and the 24 h sweep, per-subject limits, `node.run` on its routes, the events, and the facts of [19 §8](19%20-%20AI%20Permissions.md#8-when-it-is-built) | `type: feature`, `priority: medium`, `ai: heavy` | 3.5 |
| 3.7 | DiGi.User.WebAPI.UI | The AI permissions card (modes, actions, rules, pause), the mode on the token form, the approval card in the bell and the Nodes tab, relay routes. Browser check on desktop and phone | `type: feature`, `priority: medium`, `ai: standard` | 3.6 |

## Phase 4 — Stage 2: user scripts
| Area | Work |
|---|---|
| DiGi.Scripting | Emit-to-bytes compilation, `MetadataReference`s from explicit paths, serializable `CompilationResult`, cancellation ([06 §9](06%20-%20Script%20Execution%20and%20Packages.md#9-changes-needed-in-digiscripting)) |
| DiGi.Node.WebAPI | Compile endpoint (quota-limited), analyzer pass, the signer process, user packages, the release-key-signed server key list (valid 90 days, re-issued monthly, D7) |
| DiGi.Node.UI, DiGi.WebAPI, DiGi.GIS.WebAPI | **The broker**, when the first `kind: task` package needs it (D5): route allowlist, holding requests during an outage, `IJobTokenValidator` and issue 1.5 ([06 §3.1](06%20-%20Script%20Execution%20and%20Packages.md#31-the-broker)) |
| DiGi.Node.UI | First-run confirmation, per-hash approvals, `AutoApproveOwnScripts` |
| Web | "My scripts" editor, validate and save, versions |
| Security | Nothing left from Q4 and Q6: proof of possession is in phase 1 (D37), and shared writes go only through sinks with trusted writers and spot checks (D38, phase 2) |
| Python | CPython embeddable as a library package, only if a concrete script needs it. First a start fact under LPAC; if it fails, the owner decides (D12, [06 §8](06%20-%20Script%20Execution%20and%20Packages.md#8-python)) |
| E-mail (D40) | Turn mail on **before stage 2 or before the first user the operator does not know personally, whichever comes first**: choose a provider used over HTTPS (its own question in [13](13%20-%20Decisions%20and%20Open%20Questions.md)), SPF/DKIM/DMARC in the Cloudflare DNS, the API key in `user files/`, a kill switch, an `INodeMailSender` implementation, and the provider named in "What DiGi Node collects" |

## Phase 5 — Stage 3: AI Assistant
Server tools in the GIS harness host. **First, independent of stage 2:** `list_node_packages`, `list_node_machines`,
`get_node_machine`, `run_node_job` (with the confirmation card, its machine dropdown and the rules of [19](19%20-%20AI%20Permissions.md), D61) and `get_node_job`, which let
the assistant pick a machine from specifications and server-side fit ([10 §4.1](10%20-%20Web%20UI.md#41-the-ai-assistant-stage-1-tools-and-stage-3-scripts));
they can start once phase 2 is done. **Then** `create_node_script`. A call-plan form first, scripts second. Apply `Coding - AI Assistant.md` §11 corrections first.
Hostile-prompt browser checks.

## No phase 6: the database server does not become a node (Q11, D41)
The owner decided against a server node. DiGi.GIS.PostgreSQL.UI keeps its server tasks (DDL, bulk SQL, imports,
statistics, users) and its `Server` mode. DiGi.Node solves L1 for user machines and for the workflow server steps
inside `DiGi.Node.WebAPI`; the GIS tray's server tasks stay outside that control plane.

## Timeline sketch (one developer with AI assistance)
| Phase | Size |
|---|---|
| 1 Foundations | the largest: about 60 % of the stage-1 effort (protocol, queue, sandbox, installer) |
| 2 Pilot | about 25 % |
| 3 Stage 1 complete | about 15 %, then per migrated task |
| 4–5 | each comparable to phase 1, dominated by security work |

No calendar estimate is given: the sandbox (1.8) carries the most uncertainty and should be prototyped first. A
**one-week spike** (AppContainer + Job Object + .NET 10 worker + canary on one machine) de-risks the whole design.
