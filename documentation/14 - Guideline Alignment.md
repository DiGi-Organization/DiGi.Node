# 14 — Guideline Alignment

How the design meets every AI Guideline that applies (`DiGi.Maintenance/documentation/AI Guidelines/`). If a guideline
changes, re-check the row. If this design and a guideline disagree, the guideline wins: fix this document.

**No code exists yet, so a rule about code cannot be met, only planned.** The Status column says which it is:
- **met**: already true of this repository or its documents;
- **planned**: written into the design, and checked when the named issue ([12](12%20-%20Roadmap.md)) is closed;
- **deferred**: deliberately not in the planned work yet; the row says until when.

Guidelines that do not concern DiGi.Node are listed in §5, so that every entry of the index is accounted for.

## 1. Per guideline
| Guideline | Rule that applies | How the design meets it | Where | Status |
|---|---|---|---|---|
| `Coding - General.md` | English, no `var`, block namespaces, `netstandard2.0` core libraries; anemic `/Classes`, static `Query`/`Modify`/`Create`/`Convert`, one public method per file; cheap constructors with nullable `Create` factories; `CancellationToken` last; `Serilog.Modify.Log` templates; rethrow only a requested cancellation; `TODO [Marker]` for temporary code | `DiGi.Node` and `DiGi.Node.Runtime` target `netstandard2.0`. Contracts are anemic, and behaviour lives in `Query.NodeStatus`, `Create.PackageManifest`, `Modify.Verify…`. Every loop takes the root token. Logs use ids, sizes and hashes only. No temporary code is planned; a shortcut that becomes necessary carries a `TODO [MarkerName]` with its removal condition. **Every enum starts with `Undefined`** (D16: `NodeJobStatus` renumbered from `Queued = 0`). `INodeJobContext.SaveCheckpointAsync` is an interface member (instance), async-suffixed, with the token last; null input returns `false`. `Query.NodeFitResult` is null-tolerant (a null specification yields `DoesNotFit` with a reason) and returns an `IResult` ending in `Result` | [03 §2](03%20-%20Architecture.md#2-repositories-and-projects), [05 §3](05%20-%20Database.md#3-job-states), [08 §6](08%20-%20Tray%20Application.md#6-background-loops-in-the-tray-process), [16 §4](16%20-%20Interruptions%20and%20Slow%20Networks.md#4-checkpoints) | planned (1.1) |
| `Coding - Serialization.md` | Three constructors, `[JsonInclude]` readonly fields, `DateTimeOffset`, `SerializationCheck` + a copy assertion; `*Options` mutable | `Node`, `NodeJob`, `PackageManifest`, `NodeTaskResult`, `NodeStepResult` and `NodeJobProgress` are `SerializableObject`s; each gets a `SerializationCheck` **and** a direct `new T(source)` copy assertion. Pilot inputs reuse `PostgreSQLBuildingSolarRadiationSolveOptions` (a `SerializableOptions`). Wire timestamps are `DateTimeOffset` | [04](04%20-%20Node%20Protocol.md), [11 §2](11%20-%20Pilot%20-%20Solar%20Radiation.md#2-package-design) | planned (1.1) |
| `Coding - Host Dependencies.md` | `HintPath` drops transitive NuGet packages (partial result, no error); stale `deps.json` | Packages are built with `dotnet publish` (closure + `deps.json`) and a closure check, never by copying `bin` | [06 §7](06%20-%20Script%20Execution%20and%20Packages.md#7-building-system-packages-and-the-hintpath-trap) | planned (1.12) |
| `Coding - Project Setup.md` | Scaffold from `templates/` at the workspace root; replace `.gitignore` and prove `git check-ignore -v "user files/x"`; the eight setup steps; build settings only in `Directory.Build.props` | DiGi.Node was scaffolded from `templates/DiGi.Template` (`.gitignore`, `.editorconfig`, `Directory.Build.props` 0.1.0, `LICENSE`), and the ignore rule was proven before any commit. Steps 2–8 are listed in §2 below | this repository | met for what §2 marks Done, the rest planned |
| `Coding - Automatic Tests.md` | Facts in `DiGi.Test`; build the library before `dotnet test`; Short/Medium/Long; `*_Test.conf`; a guard shown to fail | `DiGi.Test/DiGi.Node.xUnit`, `DiGi.Node.PostgreSQL.xUnit` (on `Node_PostgreSQL_Test.conf`, `[MediumSkippableFact]`), `DiGi.Node.WebAPI.xUnit`, `DiGi.Node.UI.xUnit` (sandbox canary, fault-injecting handler, atomic-write kill tests, `[MediumFact]`, Windows host). Each interruption rule has a fact that fails without it (a lost response applied twice, a lease lost to five late renewals). One behaviour per fact | [07 §9](07%20-%20Security.md#9-security-facts-and-checks-before-each-stage-gate), [16 §10](16%20-%20Interruptions%20and%20Slow%20Networks.md#10-facts-and-gate-checks) | planned (each issue) |
| `Coding - Performance.md` | Benchmarks measured alone, with a warm-up, three runs and a range; a parity check bounds a percentile plus an invariant per item, never a maximum; no cache in an optimisation without permission | The benchmark package is measured alone on a quiet machine, best of three (D60). The spot check and the pilot's comparison with a server run bound a percentile and check every building's reference; their tolerance is set from a measured distribution. The artifact and package caches are parts of the design (D3, D28), not an optimisation added later | [04 §3.2](04%20-%20Node%20Protocol.md#32-benchmark), [07 §6](07%20-%20Security.md#6-result-integrity), [11 §5](11%20-%20Pilot%20-%20Solar%20Radiation.md#5-phases) | planned (1.8, 2.1, 2.5) |
| `Coding - Background Tasks.md` | `CancelableBackgroundTask` reports Canceled only when its own source was cancelled; Error log before `return false`; a timeout is a failure | A node job is not a background task, but it follows the same rule: only a requested cancel ends as `canceled`; a timeout or crash is `failed` with a reason. The pilot is a step (`INodeStep`) over the separated solar compute (R2). The GIS tray's own task stays a `ReportableBackgroundTask<long>` and calls the same compute (2.3) | [04 §5](04%20-%20Node%20Protocol.md#5-cancellation), [11](11%20-%20Pilot%20-%20Solar%20Radiation.md) | planned (1.8, 2.2, 2.3) |
| `Coding - WPF Deferred Loading.md` | Open windows at once, load in the background, cancel on Closed; `null` = unknown; STA facts; layout without the host | The tray window renders from local state immediately; server state arrives with the next heartbeat or a background read that `Closed` cancels. STA facts for each way a read can end, and an off-screen render | [08 §3](08%20-%20Tray%20Application.md#3-main-window) | planned (1.7) |
| `Coding - GIS Administrative Data.md` | A county code is not a key; key by part `id` | The pilot's `countyIds` are part ids; fan-out is per part | [11 §2](11%20-%20Pilot%20-%20Solar%20Radiation.md#2-package-design) | planned (2.1) |
| `Coding - WebAPI Contracts.md` | Silent renames; omitted parameters; `Content(...)` not `Ok(x)`; failure statuses; `Modify.InitializeAsync`; one public constructor; `ControllerActivation` facts; client base URI from a constant | The route table is the contract. The extension registers through `Modify.InitializeAsync(this IServiceCollection serviceCollection)`; every controller has one public constructor and an activation fact; answers are written with `Content(...)`. Statuses are specified per case (409 for a stale claim, 202 for an invitation whatever the address). Node transitions are idempotent; `requestId` makes job creation repeatable. Additive evolution, or `node/v2`. Base URI constant in `DiGi.Node` | [04 §1](04%20-%20Node%20Protocol.md#1-conventions), [04 §7](04%20-%20Node%20Protocol.md#7-versioning-and-compatibility), [03 §2](03%20-%20Architecture.md#2-repositories-and-projects) | planned (1.3) |
| `Coding - WebAPI Simple Authorization.md` | Deny by default; `key` header, never the query; constant-time compare; a factory that fails closed, registered once; a committed conf that denies; a fact per denial | The routes under `node/admin/` use it: package upload and the operator routes ([04](04%20-%20Node%20Protocol.md#operator-routes-d92), D92), with `NodeAdminConfiguration`, `FixedTimeEquals`, `files/NodeAdmin.json` (`Enabled = false`, empty key) and a fact per denial. Releases are copied by `Deploy.ps1`, not published through a route. Everything else uses user or node credentials | [06 §7](06%20-%20Script%20Execution%20and%20Packages.md#7-building-system-packages-and-the-hintpath-trap) | planned (1.3) |
| `Coding - WebAPI Access Tokens.md` | Opt-in per route and scope; hash-only storage; management session-only; never print or create a token | Node session tokens and job tokens copy the PAT format (prefix + 32 bytes, SHA-256 stored); the node itself proves possession of a non-exportable key for each session (D37). User routes are session-only. A PAT cannot connect a machine (D2); `node.read` opts in only the read routes of machines, fit, packages and jobs, and `node.run` (a write) follows the user's own allow, ask and deny rules (D61, [19](19%20-%20AI%20Permissions.md)). `IJobTokenValidator`, which will mirror `IAccessTokenValidator` for GIS routes (DiGi.WebAPI owns the interface), comes with the broker (D5); until then only `DiGi.Node.WebAPI` checks job tokens, on its own routes | [04 §2](04%20-%20Node%20Protocol.md#2-pairing), [04 §4.2](04%20-%20Node%20Protocol.md#42-the-job-token) | planned (1.3, 1.4, 3.5); `IJobTokenValidator` deferred (D5) |
| `Coding - AI Assistant.md` | Signed-in users only; a new capability opens to everyone only by decision; the model is no boundary; act as the user, never more; deny-by-default allowlists with their own key; generated code out of process in an OS sandbox with a startup canary; protocol hygiene; `_type` allowlist; bounded everything, with a turn and token budget per user | Every **user** route needs a signed-in account; pairing, session challenges, the release feed and `node/releases/current` are anonymous by design and limited per address. Stage 1 is open to every signed-in account by the owner's decision (D36), with the `Node.json` kill switch (`Enabled`, committed `false`); the Assistant's machine tools need a switch per account, off by default (D107). Applied to every non-system package, not only model output: AppContainer + Job Object, canary, UTF-8 without BOM and `InvariantCulture` on the pipe, no Serilog in the worker, `_type` allowlist, limits table. The machine tools act with the user's session, return compact summaries (≤ 20 machines), keep capability text in their descriptions, treat machine and GPU names as possibly injected, and `run_node_job` needs the user's Run; fit and rank are computed by the server. The general endpoint tool cannot reach a node route (checked by the host and by the API). Stage 3 adds `create_node_script`. **Missing today in every host:** the per-user turn and token budget (§8 of the guideline); it is an exit condition of phase 5. Own models of users (D109, [23](23%20-%20Own%20AI%20Models.md)) change §1, §3, §8 and §9 of the guideline with issue M7 | [06 §3](06%20-%20Script%20Execution%20and%20Packages.md#3-the-worker-process), [07](07%20-%20Security.md), [10 §4](10%20-%20Web%20UI.md#4-ai-models-choosing-and-using-machines), [19](19%20-%20AI%20Permissions.md) | planned (1.8, phase 5); the budget deferred to phase 5 |
| `Coding - Deployed WebAPI.md` | Which server runs what; manual checks only through `api.digiproject.uk` | `DiGi.Node.WebAPI` is an extension of `DiGi.WebAPI.WindowsService` on the database server. P0 measures through the public API. §5 of that guideline gets a row when deployed | [02 §7](02%20-%20Current%20State.md#7-deployment-topology-coding---deployed-webapimd-5), [11 §5](11%20-%20Pilot%20-%20Solar%20Radiation.md#5-phases) | planned (1.12, 2.5) |
| `Coding - Browser Testing.md` | Verify rendered behaviour in a real browser, phone layouts | The three Settings tabs, the pairing and download pages, the Nodes tab, the bell, banners and Activity feed, the Share dialog and the "Reconnecting…" state (with a throttled connection) are checked on desktop and phone before each stage gate | [10 §5](10%20-%20Web%20UI.md#5-rendering-and-security-rules-for-the-pages) | planned (1.11, 1.13, 2.8, 3.4, 3.7) |
| `Coding - PostgreSQL.md` | Converters, idempotent DDL, `NULLS NOT DISTINCT`, batching, tokens and timeouts to every command, same-database statements, `*_Test.conf` | Separate `node_main` database with no cross-database statement (accounts read through `IUserDirectory`, D10); `NULLS NOT DISTINCT` on the package key; every statement takes the token and a `commandTimeout`, disposes with `await using`, works in batches of 1,000 and treats a missing table as an answer; facts on a test database | [05 §1.4](05%20-%20Database.md#14-rules-for-every-statement) | planned (1.2) |
| `Coding - PostgreSQL Distributed Queue Processing.md` | Claim/acknowledge, `SKIP LOCKED`, `claimed_at`, `attempts`, never-claimed first, parenthesised lease condition and native intervals, a retirement sweep logged at Error that does not void the claim, acknowledge only after the target is stored, owner-checked acknowledge, idempotent processing where a lease can be lost | A claim/acknowledge queue with a lease renewed every 20 s. The owner check uses `claim_id` (an exact key for the guideline's `claimed_at` check). `Interrupted` adds a resume window before the expiry sweep; restart-resumes count as attempts, so poison jobs still retire and are logged at Error. Checkpoints and the outbox follow "acknowledge only after store"; only idempotent packages are re-run elsewhere | [05 §4](05%20-%20Database.md#4-claim-sql-shape), [04 §4.3](04%20-%20Node%20Protocol.md#43-lease-interruption-and-retry), [16 §2](16%20-%20Interruptions%20and%20Slow%20Networks.md#2-principles) | planned (1.2) |
| `XML Documentation.md` | Every public member, params in order, one `<summary>` | All public contracts and routes are documented. The `xmldoc` drafts go to the local model (§3) | — | planned (each issue) |
| `GitHub Wiki.md` | API pages are generated, never edited by hand; `Home.md` is written in the wiki clone; `sync-wiki.yml` on `main` | The wiki is on (D35). The workflow and `DefaultDocumentation.json` come with the first project (§2, step 2); until then there are no API pages to publish | §2 | planned (1.1) |
| `GitHub - Branches and Commits.md` | Commit on the active version branch; no branch or PR unless asked; push and release only on request; no plan files in commits | The repository version is `0.1.0`. The design lives in `documentation/` (permanent artefacts, not plan files). Nothing is pushed or released without an explicit request | — | met |
| `GitHub - Issues.md`, `GitHub - Labels.md`, `GitHub - Sub-Issues.md` | Tracking issue + one per repository; `type:`/`priority:`/`ai:` labels; assignee; `blocked_by` dependencies | The roadmap lists them in that shape, with labels and blockers. They are created only on approval | [12](12%20-%20Roadmap.md) | planned (no issue exists yet) |
| `Maintenance - Scripts.md` | Context scripts first; `*AllRepos` sweeps and the `-NoCommit` trap; `BuildAll.ps1` order; line endings | Setup steps that sweep every repository (`UpdateAgents.ps1`, `UpdateReadmes.ps1`) are **not** run in stage 0, because they commit in every repository. They run on request | §2 | met for stage 0, the rest planned (1.12) |
| `Maintenance - Local Model Server.md` | Local model for `ai: light`/`standard`; design stays with the cloud; `draft` behind a gate; a verdict in the ledger | Used in stage 0 for an independent review of the threat model (its 15 findings were triaged and merged into [07](07%20-%20Security.md)). Routing for implementation is in §3 | §3 | met for stage 0, the rest planned |
| `Maintenance - AI Guidelines Propagation.md` | New guideline via `Guidelines.json` + `UpdateAgents.ps1` | A `Coding - Node.md` guideline is proposed for **after** phase 2, when there is code to point at (§4) | §4 | planned (after phase 2) |

## 2. Remaining new-repository steps (`Coding - Project Setup.md` §2)
Done: step 1 (root files from the template), the `user files/` ignore proof, steps 7 and 8, and the public switch
(Q19, D35: 2026-12-17, after a history scan; wiki, secret scanning, push protection and Dependabot are on). To do:

| Step | Action | Note |
|---|---|---|
| 2 | `Directory.Build.targets`, `DefaultDocumentation.json`, `.github/workflows/sync-wiki.yml` from a sibling | When the first project exists (no code, so no API docs yet) |
| 3 | `.agents/` (`UpdateAgents.ps1`) and the README guidelines block (`UpdateReadmes.ps1`) | Both sweep and commit **every** repository. Run deliberately, on request |
| 4 | `SyncLabelsAllRepos.ps1 -Repo DiGi.Node` | Before the first issue |
| 5 | `BuildAll.ps1` `$solutionOrder` | After DiGi.Core, DiGi.WebAPI, DiGi.User.* |
| 6 | `CheckHostDependencies.ps1` | Only for DiGi.Node.UI (tray, worker) and the WindowsService deployment unit |
| 7 | Version branch `0.1.0` off `main`, `git push -u origin 0.1.0` | Done (pushed 2026-12-17) |
| 8 | `gh repo edit DiGi-Organization/DiGi.Node --description "..."` | Done |
| 9 | `DiGi.Node.UI`: create it **public** from `templates/`, then steps 1–8 and the security settings of D35 (wiki, secret scanning, push protection, Dependabot) | At stage 1 (03 §2) |

## 3. Local model routing for the implementation
Per `Maintenance - Local Model Server.md` §1 and §8. The cloud model reviews every draft and records a verdict.

| Work | Route | `draft -Kind` |
|---|---|---|
| Contracts (`Node`, `NodeJob`, `PackageManifest`, …): serializable classes with three constructors | Local | `code` with `-Guideline "Coding - Serialization.md"` and a sibling `-Style` |
| `SerializationCheck` facts per contract | Local | `test` |
| `Query`/`Create` one-method files (status derivation, hash helpers, manifest canonicalisation) | Local | `code`, plus `test` for its facts |
| XML docs of finished files | Local | `xmldoc` |
| Relay routes in DiGi.User.WebAPI.UI (copies of the token relay) | Local | `code` |
| Commit messages and issue comments from a saved diff | Local | `text` |
| Pairing flow, queue SQL, broker, sandbox launcher, signature checks, `user.js` rendering | **Cloud** | Security-critical, spans files, concurrency, Win32 interop |
| Threat-model updates, design changes | **Cloud**, local second opinion through `chat` | — |

## 4. Proposed guideline (after phase 2)
`Coding - Node.md`, with a `## Checklist` that condenses the rules a future change must not break:
- No job code in the tray process.
- Every package is verified (signature → hashes → `runtimeApi` → capability ceiling) before loading.
- No network in the worker; HTTP, once a package needs it (D5), through the broker on compiled-in route templates.
- Capability ceilings live in the tray, never on the server.
- Only a requested cancel ends as `canceled`.
- A new capability needs a tray release.
- Status is derived, never stored.
- Job tokens never logged; diagnostics redacted.
- The canary must pass after every update.
- One AppContainer profile per job; nothing a job writes outlives it.
- A job runs as its creator, never as the node owner; sharing needs the local consent.
- Every node transition carries a `claimId` and is idempotent; a final result goes to the outbox first.
- An interruption is not a failure; only idempotent packages run again elsewhere.
- Files that must survive a power cut are written atomically.
- Control requests never share a connection pool with data transfers.
- What changes a machine's identity or consent is signed by the node key; a session token is never enough.

Added through `Guidelines.json` and `UpdateAgents.ps1` (`Maintenance - AI Guidelines Propagation.md`), with its
evidence file collecting the incidents found during phases 1–2.

## 5. Not applicable
Every other entry of the guideline index, checked on 2026-12-18. If the work reaches one of these areas, it gets a row in §1.

| Guideline | Why it does not apply |
|---|---|
| `Coding - References.md` | Nodes, jobs and packages are keyed by `uuid` and SHA-256, not by `IReference`. Building references are compared inside the engine and the sink, whose repositories follow it (2.1, 2.2) |
| `Coding - Geometry.md` | DiGi.Node computes no geometry. The solar engine does, in its own repository |
| `Coding - ComputeSharp.md` | No shader is written here. A `gpu` package brings its own, in its own repository |
| `Coding - Grasshopper.md` | No Grasshopper components |
| `Coding - Task Prompts and Settings.md` | It covers the `*OptionsWindow` prompts of the GIS tray. The node's run form is generated on the web page from a parameter schema |
| `Coding - WebAPI GLTF.md` | No 3D view |
| `Coding - YOLO.md`, `Coding - Laya.md` | No model is trained or shipped. A later Year Built package would follow the first in its own repository |
| `GitHub - Workspace Setup.md` | DiGi.Node is cloned next to its siblings like any repository; nothing in the design depends on more |
