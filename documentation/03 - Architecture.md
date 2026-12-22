# 03 — Architecture

## 1. Components
```mermaid
flowchart LR
    subgraph Browser["Browser (signed-in user)"]
        SA["Settings → Account"]
        SI["Settings → Integrations<br/>(access tokens)"]
        SP["Settings → Nodes<br/>(machines, run, jobs)"]
        AI["AI Assistant (stage 3)"]
    end
    subgraph Web["Web server (IIS)"]
        GUI["DiGi.GIS.WebAPI.UI host<br/>+ DiGi.User.WebAPI.UI relay (user/nodes...)"]
    end
    subgraph API["api.digiproject.uk (DiGi.WebAPI.WindowsService)"]
        UAPI["DiGi.User.WebAPI<br/>(sessions, PATs)"]
        NAPI["DiGi.Node.WebAPI<br/>(pairing, heartbeat, jobs, packages, compile)"]
        GAPI["DiGi.GIS.WebAPI<br/>(data routes)"]
        PG[("PostgreSQL<br/>node.* tables")]
    end
    subgraph Machine["User machine (Windows, no admin)"]
        TRAY["DiGi.Node.UI tray<br/>(package cache, updater; broker later)"]
        W1["DiGi.Node.Worker<br/>(one process per job, sandboxed)"]
    end
    SA --> GUI
    SI --> GUI
    SP --> GUI
    AI --> GUI
    GUI -- "Bearer session JWT" --> NAPI
    TRAY -- "HTTPS 443, node session token (TPM key)" --> NAPI
    TRAY -. "later (D5): job token, allowlisted routes" .-> GAPI
    NAPI --> PG
    UAPI --> PG
    TRAY -- "stdin/stdout pipe (JSON lines)" --> W1
```

Every arrow that crosses a machine boundary is HTTPS on port 443, started by the client. Nothing connects **to** a
user machine. The tray uses two connection pools to the API: a **control** channel (heartbeat, lease, transitions) and
a **data** channel (packages, broker), so a large transfer never delays a lease renewal
([16 §8.1](16%20-%20Interruptions%20and%20Slow%20Networks.md#81-two-channels)).

The browser may belong to the node's owner or to a member the owner invited; in both cases the job runs as the account
that created it ([15](15%20-%20Shared%20Nodes.md)).

## 2. Repositories and projects
The new repositories (DiGi.Node, DiGi.Node.UI and one per step package) are public under `DiGi-Organization`, GPL-3.0, like
their siblings (Q19, D35, D49).

| Repository | Project | Kind / target | Responsibility |
|---|---|---|---|
| **DiGi.Node** | `DiGi.Node` | library, `netstandard2.0` | Anemic contracts (`Classes/`), `Enums/` (`NodeStatus`, `NodeState`, `NodeJobStatus`, `NodeJobReason`, `NodeJobTarget`, `NodeAccessRole`, `PackageTrust`, `ScriptLanguage`; each starts with `Undefined`), and static `Query`/`Create`/`Modify`/`Convert`: status derivation (`Query.NodeStatus`, `Query.NodeJobStatus`), manifest validation, hash helpers |
| | `DiGi.Node.Runtime` | library, `netstandard2.0`, **BCL only** | `INodeStep`/`INodeStepContext` and `INodeTask`/`INodeJobContext`, the stable API that packages compile against. Versioned by interface, never broken ([06 §5](06%20-%20Script%20Execution%20and%20Packages.md#5-versions-and-library-reuse)) |
| | `DiGi.Node.Runtime.Testing` | library, `net10.0` | Test helpers for package repositories: a fake `INodeStepContext` and artifact fixtures (D49) |
| | `DiGi.Node.PostgreSQL` | library, `net10.0` | `Create/TableAsync_*`, the converter, the claim/acknowledge queue with access rows, the lease and resume-window sweep ([05](05%20-%20Database.md)) |
| | `DiGi.Node.WebAPI` | library, `net10.0`, Web API extension | Controllers `node/...` (node-facing), `node/user/...` (user-facing, session only, or a token where the route opts in) and `node/admin/...` (`key` header: package upload, and the operator routes of D92); the entry point `Modify.InitializeAsync(this IServiceCollection serviceCollection)` that the host finds by reflection, with every dependency registered as a singleton; each controller has exactly one public constructor and a `ControllerActivation` fact; answers are `Content(Core.Convert.ToSystem_String(x), "application/json")`, never `Ok(x)`; the workflow engine and server steps; the package store; server-side compilation of user scripts (stage 2) |
| **DiGi.Node.UI** | `DiGi.Node.UI` | `WinExe`, `net10.0-windows` | The tray: pairing, heartbeat, broker, package cache, worker supervisor, update UI. Built on `DiGi.UI.Windows.TrayApplicationContext<TWindow>` |
| | `DiGi.Node.Worker` | `Exe`, `net10.0` | Loads one package into a fresh process, runs its entry point, and speaks JSON lines on stdin/stdout. **References only `DiGi.Node.Runtime`**, plus Roslyn only if the fallback in [06 §4](06%20-%20Script%20Execution%20and%20Packages.md#4-scripts-become-packages) is chosen |
| | `DiGi.Node.Canary` | library, `net10.0` | The package of the sandbox self-check and the benchmark. The tray ships it and runs it like any other package; it references only `DiGi.Node.Runtime` |
| **DiGi.Maintenance** | `Scripts/PublishNode.ps1`, `PackNode.ps1`, `SignNodeRelease.ps1`, `NewNodeReleaseKey.ps1` | Velopack `vpk` | `Setup.exe`, full and delta packages, the signed index and key list ([09](09%20-%20Installer%20and%20Updates.md)) |
| **DiGi.User.WebAPI.UI** | existing | becomes a Razor class library | Page routes `/settings/{account,integrations,nodes}`; **the settings views** (`SettingsAccount`, `SettingsIntegrations`, `SettingsNodes`, `_SettingsTabs`) and their styles, shared by every host; the `SettingsTabs` host option; relay routes `user/nodes...`; `digiUser.setupNodes(...)` in `user.js` ([10](10%20-%20Web%20UI.md), D50) |
| **DiGi.GIS.WebAPI.UI** | existing | — | Drops its own `Settings.cshtml`; lists all three tabs in `SettingsTabs` (D50); shows the shared bell in its header (D62) |
| **DiGi.WebAPI.UI** | existing | — | Drops its own `Settings.cshtml`; lists all three tabs in `SettingsTabs` (D50); shows the shared bell in its header (D62) |
| **DiGi.WebAPI** | existing | — | New `AccessTokenScope` constants `NodeRead` and `NodeRun` ([12](12%20-%20Roadmap.md) issues 1.4 and 3.5); `IJobTokenValidator` with the broker (D5) |
| **DiGi.GIS.PostgreSQL** | existing | — | The pilot step's engine: the solar compute of `WebAPIBuildingSolarRadiationSolveTask`, separated from its HTTP calls (R2, [18 §9](18%20-%20Workflows%20and%20Artifacts.md#9-example-the-solar-pilot-as-a-workflow)) |
| **DiGi.Node.Packages.\<Name\>** (new, one per step package, D49) | `DiGi.Node.Packages.<Name>`; its tool-package recipes | `net10.0` class library | A system package ("predefined script"): a thin `INodeStep` adapter over an engine library ([06 §7](06%20-%20Script%20Execution%20and%20Packages.md#7-building-system-packages-and-the-hintpath-trap)). The version branch is the package version. References `DiGi.Node.Runtime` and its engine; nothing references it; built after both. Pilot: `DiGi.Node.Packages.Solar` |

**Why `DiGi.Node.Runtime` is separate from `DiGi.Node`:** the worker and every package load it. If it carried the
contracts and their `DiGi.Core` dependency, every package would be pinned to the node's `DiGi.Core`, which is exactly
the version conflict that N2 forbids. With only BCL references, a package can bring any `DiGi.Core` it was built
against.

## 3. Data flow of one job
The job is one step of a workflow, the normal case (D27, D30). A single package run has the same flow without the server steps. A later `kind: task` package adds requests through the
broker ([06 §3.1](06%20-%20Script%20Execution%20and%20Packages.md#31-the-broker)), which no phase-1 or phase-2 package needs (D5).
```mermaid
sequenceDiagram
    autonumber
    actor U as User (browser)
    participant R as Relay (gis host)
    participant N as DiGi.Node.WebAPI
    participant DB as PostgreSQL
    participant T as Tray (node)
    participant W as Worker
    U->>R: POST user/nodes/workflows {name, version, parameters, target, nodeId, requestId}
    R->>N: POST node/user/workflows (Bearer session)
    N->>N: server source step reads DiGi data, stores input artifacts
    N->>DB: INSERT node.job (one per step instance, status queued)
    T->>N: POST node/heartbeat?wait=10 (held open while idle)
    N-->>T: {jobAvailable: true} (at once, woken by the insert)
    T->>N: POST node/jobs/claim
    N->>DB: sweep leases, then claim through node_access ... FOR UPDATE SKIP LOCKED
    N-->>T: job + package hashes + input + artifact ids + job token
    T->>N: GET node/packages/{sha256} (only if not cached)
    T->>N: GET node/jobs/{id}/artifacts/{sha256} (job token)
    T->>W: start sandboxed process without network, pass the input files
    W->>T: progress(processed, total)
    T->>N: POST node/jobs/{id}/progress (throttled)
    N-->>T: {cancel: false}
    U->>R: GET user/nodes/jobs (poll 3 s while running)
    W->>T: result and output files
    T->>T: write them to the outbox (atomic)
    T->>N: upload the output artifacts in parts (job token)
    T->>N: POST node/jobs/{id}/complete {claimId, result}
    N->>DB: status succeeded, result, finished_at
    N->>N: server sink step validates, spot-checks and stores (D38)
```

## 4. Key architectural choices (summary; details in [13](13%20-%20Decisions%20and%20Open%20Questions.md))
| Choice | Picked | Main reason |
|---|---|---|
| Node ↔ state | HTTPS to `DiGi.Node.WebAPI`; PostgreSQL stays server-only | The database is not internet-facing (N5), and no database secret may sit on a user machine |
| Machine identity | Pairing code, then a non-exportable node key (TPM where present) that signs a challenge for each 15-minute session token (D37) | Per-machine revocation by deleting the row (F12); no secret for the user to copy, and nothing on disk that works on another machine |
| Many users on one machine | Owners (1–5, co-owners equal, D53) and invited members as access rows; the claim goes through access; local consent in the tray | The owners keep control; every job still runs as its own account ([15](15%20-%20Shared%20Nodes.md)) |
| Interruptions | Lease → `Interrupted` → resume window for the same node → re-run elsewhere only if idempotent; server-side checkpoints; a durable outbox | A power cut or a lost network does not lose a long job, and nothing is applied twice ([16](16%20-%20Interruptions%20and%20Slow%20Networks.md)) |
| Slow networks | Separate control and data channels; stall timeouts, not total timeouts; held broker requests; resumable downloads | A slow transfer never costs a healthy job its lease ([16 §8](16%20-%20Interruptions%20and%20Slow%20Networks.md#8-slow-networks-e8)) |
| Job delivery | Long-poll heartbeat, held up to 10 s, answered at once when a job is claimable (D39); plain 15 s polling when the server sets `maxWaitSeconds = 0` | A job starts in about 1 s, and every workflow stage gains the same. Works through Cloudflare, nginx and home routers (well under their idle timeouts). About 6 requests a minute per idle node |
| Unit of execution | A signed, content-addressed package | One mechanism for system and user code. DLLs are never resent; integrity is checked on the node |
| Compilation of user scripts | On the server | The node needs no Roslyn (−10 MB). Errors appear at save time. The server can analyse and sign before anything ships |
| Isolation | Process per job + AppContainer (LPAC where the package declares it, D42) + Job Object | Kill-to-cancel, no version conflicts, an OS-enforced sandbox |
| Data access from a job | None for a step: the tray passes it artifacts. A later `kind: task` package goes through the tray broker, with a short-lived job token and a route allowlist (built when first needed, D5) | The worker has no network and never sees the node key or its session token |
| Installer and updates | Velopack | Per-user, no admin, delta updates, a "restart to update" API |
| Web live updates | Polling (3 s while a job runs, 10 s while it waits), only on the Nodes tab; the bell every 60 s (D62) | No push infrastructure exists. SSE is the later upgrade |
| Web placement | Settings tabs Account · Integrations · Nodes, each its own route | Owner decision (Q1); deep links from the tray land on the right tab |

## 5. What stays on the server
DDL, bulk SQL and imports that need database credentials (the `UIPostgreSQL*` server tasks) remain in
DiGi.GIS.PostgreSQL.UI. **The database server does not become a node** (Q11, D41): a server node would need a Windows
service (T16 rules one out for the tray) and database access outside the sandbox (D32, [07 §4.4](07%20-%20Security.md#44-outside-the-sandbox-a-recorded-future-option-not-implemented)),
and the owner chose not to add one. One control plane (L1) therefore covers user machines and the workflow server
steps; the GIS tray's server tasks keep their own UI and logs.
