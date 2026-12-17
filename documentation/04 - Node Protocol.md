# 04 — Node Protocol

The HTTP contract between DiGi.Node.UI and `DiGi.Node.WebAPI` on `api.digiproject.uk`, plus the user-facing routes that
the relay calls. Route and parameter names below are the proposal. Once a route is deployed its names are a contract
(`Coding - WebAPI Contracts.md` §1).

## 1. Conventions
- Base URI is a constant in `DiGi.Node` (`Constants.Default.NodeWebAPIUri = "https://api.digiproject.uk"`). Paths are
  `/Query` helpers, never literals scattered in code.
- Bodies are JSON. DiGi objects are written with `Content(Core.Convert.ToSystem_String(x), "application/json")`, never
  `Ok(x)`. Every POST checks `HasJsonContentType()`, because `[Consumes]` alone lets a request with no `Content-Type`
  through (`Coding - AI Assistant.md` §3).
- Statuses: 400 for invalid input, 401 for a missing, unknown or revoked credential, 404 for an unknown resource or one
  owned by someone else (never 403, which would confirm it exists), 409 for a state conflict (a job already finished,
  a lease lost), 413 when a body is over its limit, 426 when the node is below the minimum version, 429 for rate
  limits, 503 when the database is unavailable or `NodeServiceDisabled` when the `Node.json` kill switch is off (D36;
  the heartbeat is then answered with that reason and nothing is claimed). Never an empty 200 for a failure.
- **Access:** every signed-in account may use the node routes (D36); there is no allowlist. Anonymous calls get 401.
- **Every node transition is idempotent and claim-checked:** it carries the `claimId` of the claim it belongs to.
  Repeating a transition that already happened answers 200 with the current state, because a response can be lost
  after the server committed ([16 §2](16%20-%20Interruptions%20and%20Slow%20Networks.md#2-principles)).
- Every request from a node carries `Authorization: Bearer digi_node_…`, plus `X-DiGi-Node-Version: <app version>`.
- `CancellationToken` last in every action and passed through to the converter.
- Enums travel as integers (`Coding - WebAPI Contracts.md`, client checklist).

## 2. Pairing
Modelled on the OAuth 2.0 Device Authorization Grant (RFC 8628): the device never handles the user's password or
session.

```mermaid
sequenceDiagram
    autonumber
    participant T as Tray (unpaired)
    participant N as DiGi.Node.WebAPI
    actor U as User (signed in on gis.digiproject.uk)
    T->>N: POST node/pairings {machineName, osVersion, appVersion, hardware}
    N-->>T: {deviceCode (secret), userCode "K7Q-4MZ", verificationUri, expiresIn 600, interval 5}
    T->>U: shows userCode and opens verificationUri?code=K7Q-4MZ in the default browser
    U->>N: (via relay) POST node/user/pairings/approve {userCode, name}
    loop every 5 s until approved or expired
        T->>N: POST node/pairings/token {deviceCode}
    end
    N-->>T: {nodeId, nodeCredential "digi_node_…"} (a repeat within 2 min re-issues and revokes the first)
    T->>T: store the credential with DPAPI (CurrentUser)
```

### 2.1 Rules
1. `deviceCode`: 32 random bytes, Base64url. Only its SHA-256 is stored. `userCode`: 8 characters from an unambiguous
   alphabet (no `0/O/1/I`), shown as `XXXX-XXXX`, single use, valid for **10 minutes**.
2. The approval page shows the **machine name, OS and the requesting IP's country** from the pairing request, and asks
   "Is this your machine?". It defends against a phishing link that carries an attacker's code ("approve to get
   access"): the user sees a machine they do not recognise.
3. Approval needs a fresh session (signed in within the last hour, which matches the existing 1-hour JWT). It is a
   POST through the relay, so it inherits the JSON-only CSRF defence.
4. The token endpoint answers `authorization_pending` (400, as RFC 8628 does) while waiting, `slow_down` if polled
   faster than `interval`, and `expired_token` after 10 minutes. **Only one credential is ever valid:** a repeat call
   within 2 minutes of the first answer (the answer was lost, or the power failed before the tray stored it) issues a
   new credential and revokes the previous one. The device code is deleted at the node's first heartbeat, or 2 minutes
   after the first answer ([16 §6.4](16%20-%20Interruptions%20and%20Slow%20Networks.md#64-credentials-and-pairing-survive-a-power-cut)).
5. Credential: `digi_node_` + 32 random bytes Base64url. Only the SHA-256 is stored in `node.credential_hash`, the same
   format rules as `digi_pat_` (`Coding - WebAPI Access Tokens.md` §2). The prefix lets secret scanners and logs
   recognise it.
6. **Lifetime:** the credential does not expire on a clock, because nodes are unattended. It dies when the node is
   deleted, when the owner's account is deleted (the reconciliation sweep, [05 §1.2](05%20-%20Database.md#12-deleted-accounts-the-reconciliation-sweep)), or when it is
   rotated. The tray rotates it every 30 days, in **two
   phases**: `POST node/credential/rotate` returns a new secret, the tray stores it atomically, and
   `POST node/credential/rotate/confirm` (sent with the new secret) ends the old one. Unconfirmed, the old secret stays
   valid for 7 days, so a power cut between the two steps never locks the node out
   ([16 §6.4](16%20-%20Interruptions%20and%20Slow%20Networks.md#64-credentials-and-pairing-survive-a-power-cut)). **The server
   enforces rotation:** a credential older than 30 days is accepted only on the rotate route. A credential unused for
   90 days is revoked automatically. Proof of possession (a non-exportable key) is the phase-2 hardening
   ([07](07%20-%20Security.md) T6). (Q4 in [13](13%20-%20Decisions%20and%20Open%20Questions.md).)
7. Maximum **10 nodes per user** (configurable). Pairing beyond that answers 409.

### 2.2 Re-pairing and reinstall
A reinstall produces a new node, and the old row turns "unavailable" until the user deletes it. The tray offers
**"Replace an existing machine"** at pairing, which hands the old row's name, history and access grants
([15 §2](15%20-%20Shared%20Nodes.md#2-roles)) over to the new node.
Identity follows the credential, never the machine name: two machines may share a name.

### 2.3 Deleting a machine
`DELETE node/user/nodes?id=` (session only, owner only) sets `revoked_at`, ends every access grant on the node,
cancels the queued and running jobs that target it, its owner's and its members' (`CancelRequested`, then `Canceled`
when the lease expires; reason `NodeDeleted`), and removes the row after the retention period ([05](05%20-%20Database.md)).
Jobs with a wider target (`OwnNodes`, `AnyAccessibleNode`) stay queued for other nodes.
The node's next request gets 401. The tray then stops its worker, deletes the stored credential and shows "This
machine was removed from your account".

### 2.4 Fallback: a personal access token
For headless or scripted installs (a server node, CI), the tray also accepts a PAT with a new scope
`AccessTokenScope.NodeRegister = "node.register"`. It is used **once**, to call `POST node/nodes/register`, which returns
a normal node credential. The PAT is never stored by the tray. This keeps the rule that a PAT opens only routes that opt
in for its scope (`Coding - WebAPI Access Tokens.md` §3) and keeps day-to-day node traffic on per-node credentials.

## 3. Heartbeat and status
`POST node/heartbeat` every **15 s** while idle and every **5 s** while a job runs (the job's progress posts count as
heartbeats).

Request:
```json
{ "appVersion": "0.1.3", "workerVersion": "0.1.3", "runtimeVersion": "10.0.1",
  "machineName": "JAKUB-WS", "displayName": "Studio workstation",
  "state": 1, "busyReason": 0, "jobs": [ { "jobId": "5b0c…", "claimId": "e91d…" } ],
  "budget": { "threads": 24, "memoryMiB": 39321, "diskGiB": 50, "maxConcurrentJobs": 0 }, "availableMemoryMiB": 30210,
  "specificationHash": "6c1f…", "specification": null, "onBattery": false, "downKbps": 48000, "rttMs": 31,
  "settings": { "maxCpuPercent": 75, "maxMemoryPercent": 60, "onlyWhenIdle": false, "acceptSharedJobs": false, "ownerJobsFirst": true } }
```
Response:
```json
{ "jobAvailable": true, "cancelJobIds": [], "minimumVersion": "0.1.0", "latestVersion": "0.1.4",
  "nextHeartbeatSeconds": 15, "displayName": "Studio workstation", "keyListSerial": 7, "accessSerial": 4, "eventSerial": 112,
  "leaseSeconds": 120, "resumeWindowSeconds": 600, "specificationRequested": false }
```

- `state` is the node's own view, `NodeState`: `Undefined = 0` (never sent), `Idle = 1`, `Busy = 2`, `Paused = 3` (the
  user paused it in the tray), `Updating = 4`. `Busy` means the node claims nothing more right now; `busyReason` says
  why: `BudgetFull = 1` (its reservations or `maxConcurrentJobs` leave no room for any job), `OtherWindowsUser = 2`
  when another Windows profile on the same PC runs jobs ([15 §10](15%20-%20Shared%20Nodes.md#10-case-b-several-windows-accounts-on-one-pc)),
  `LowMemory = 3` (available memory below `MinFreeMemoryGiB`). A node running jobs with room left stays `Idle` and keeps claiming.
- `jobs` lists every job the node holds; `budget` is its machine budget from the tray settings and `availableMemoryMiB`
  the measured free physical memory ([06 §3.2](06%20-%20Script%20Execution%20and%20Packages.md#32-machine-budget-and-concurrent-jobs)). The server stores both and subtracts its own record of the
  reservations, never the node's, when it claims.
- `acceptSharedJobs` and `ownerJobsFirst` are the tray's local settings. The server uses them in the claim and shows
  the first to members; it never changes them ([15 §3.1](15%20-%20Shared%20Nodes.md#31-consent-at-the-machine)).
- `eventSerial`: when it is higher than the tray's, the tray fetches `GET node/events?after=`, the events about this
  machine for its toasts and Activity list ([17 §7.3](17%20-%20User%20Information%20and%20Notifications.md#73-delivery)).
- `accessSerial`: when it is higher than the tray's, the tray fetches `GET node/access` (the node's members, for its
  window and the first-member consent prompt).
- `downKbps` and `rttMs` are the tray's measurements ([16 §8.3](16%20-%20Interruptions%20and%20Slow%20Networks.md#83-the-broker-on-a-slow-or-broken-link)).
- `specificationHash`, `specification` and `onBattery`: the machine specification (§3.1). The full `specification` is
  sent only when its hash changed or the server asks for it (`specificationRequested: true`); `onBattery` is live.
- The **status shown on the web is derived** by the server in `Query.NodeStatus(node, now)`. It is not stored, so a dead
  node can never stay "green":

| Status | Dot | Rule (first match wins) |
|---|---|---|
| Removed | — (hidden) | `revoked_at IS NOT NULL` |
| Pending | grey ring | Paired, never seen |
| Update required | amber | `app_version < minimumVersion` (the node gets no jobs) |
| Unavailable · job waiting | **red** | Unavailable (next row) and it holds an `Interrupted` job; shows the time left in the resume window |
| Unavailable | **red** | `now - last_seen_at > 3 × nextHeartbeatSeconds` (45 s idle) |
| Paused | grey | `state = Paused` |
| Busy · connection delayed | blue (not pulsing) | It holds a job with a live lease, but `now - last_seen_at > 2 × nextHeartbeatSeconds` ([16 §9](16%20-%20Interruptions%20and%20Slow%20Networks.md#9-node-status-with-an-unreliable-connection)) |
| Busy | blue (pulsing) | `state = Busy` or it holds a claimed job. A member sees "Busy" without whose job ([15 §7](15%20-%20Shared%20Nodes.md#7-who-sees-what)) |
| Available | **green** | otherwise |

- `nextHeartbeatSeconds` lets the server slow every node down under load without a release.
- `keyListSerial`: when it is higher than the tray's, the tray fetches the release-key-signed server key list
  ([07 §5](07%20-%20Security.md#5-signing-and-key-management)).
- Heartbeats update `last_seen_at`, `app_version` and `display_name` with **one UPDATE per request**, never a history row.
  Load at 100 nodes is about 7 UPDATE/s, which is negligible.

### 3.1 Machine specification
The tray describes the machine so that the user can decide which scripts to run where ([10 §2.1](10%20-%20Web%20UI.md#21-machines-brief-f2)),
and so that the claim never gives a machine a job it cannot run (§4, [06 §2.1](06%20-%20Script%20Execution%20and%20Packages.md#21-requirements)).

```json
"specification": {
  "cpu": { "model": "AMD Ryzen 9 7950X 16-Core Processor", "physicalCores": 16, "logicalProcessors": 32, "baseClockMHz": 4500 },
  "memoryMiB": 65536,
  "gpus": [ { "name": "NVIDIA GeForce RTX 5090", "vendor": "NVIDIA", "dedicatedMemoryMiB": 32768, "direct3D12": true } ],
  "freeDiskGiB": 812, "osVersion": "Windows 11 Pro 24H2 (26100)", "dotNetRuntime": "10.0.1", "hasBattery": false,
  "benchmark": { "singleThread": 1480, "multiThread": 31200, "measuredAt": "2026-12-17T08:12:00+01:00" } }
```

| Field | Source (no administrator rights, no WMI) | Shown as |
|---|---|---|
| `cpu.model`, `baseClockMHz` | `HKLM\HARDWARE\DESCRIPTION\System\CentralProcessor\0`: `ProcessorNameString`, `~MHz` (readable by every user) | "Ryzen 9 7950X, 4.5 GHz" |
| `physicalCores`, `logicalProcessors` | `GetLogicalProcessorInformationEx` (`RelationProcessorCore`) | "16 cores / 32 threads" |
| `memoryMiB` | `GlobalMemoryStatusEx` (`ullTotalPhys`) | "64 GB" |
| `gpus[]` | DXGI `EnumAdapters1` (software adapters skipped): `Description`, `VendorId`, `DedicatedVideoMemory`; `direct3D12` = `D3D12CreateDevice` on the adapter at feature level 11_0 with no output device succeeds | "RTX 5090, 32 GB, DirectX 12" |
| `freeDiskGiB` | `DriveInfo.AvailableFreeSpace` of the volume holding `data\` (cache and job folders), rounded down to whole GiB | "812 GB free" |
| `osVersion`, `dotNetRuntime` | `RuntimeInformation`, the registry `CurrentVersion` key | "Windows 11 Pro 24H2" |
| `hasBattery`; live `onBattery` | `GetSystemPowerStatus` | "Laptop", "on battery" |
| `benchmark` | The canary package times a fixed CPU workload (§3.2) | "Speed 31,200 (single 1,480)" |

- **Collected** at start, after resume from sleep, and every 10 minutes; **sent** only when the hash changes (free
  disk is rounded to GiB, so it does not change the hash on every heartbeat). The specification is one `jsonb`
  column plus the few columns the claim filters on ([05 §2](05%20-%20Database.md#2-tables)).
- **Never collected:** serial numbers, MAC addresses, disk or volume ids, user names, installed software, the IP
  address. The specification describes capacity, not identity ([07 §7](07%20-%20Security.md#7-privacy)).
- A value the tray cannot read is `null` (for example a GPU whose driver hides its memory), and the page shows "—".
  An unknown value never passes a requirement: a script that needs 8 GB of GPU memory does not run on a GPU of
  unknown memory.
- The contract is `NodeSpecification` (with `CpuSpecification`, `GpuSpecification`, `BenchmarkSpecification`), a
  `SerializableObject` in `DiGi.Node` with a `SerializationCheck` fact (`Coding - Serialization.md`).

### 3.2 Benchmark
Core counts do not say how fast a machine is: a 2019 laptop with 8 threads and a current desktop with 8 threads can
differ threefold. The canary package already runs at every start ([07 §4.3](07%20-%20Security.md#43-the-canary-every-tray-start-and-after-every-update));
**after every update and once a week** it also times a fixed, deterministic CPU workload in the sandbox (a solar
shading kernel on a bundled building, single-threaded and on every logical processor, best of three, about 5 s in
all, skipped while a job runs or on battery). The score is relative work per second, comparable across machines
because the workload and its package hash are fixed. A new benchmark package version starts a new scale, and the page
then compares only scores of the same version (Q33).

### Long-poll option
`POST node/heartbeat?wait=25` holds the request open until a job is queued for this node or 25 s pass (nginx default
`proxy_read_timeout` is 60 s). That cuts job start latency from ≤ 15 s to about 1 s. It needs an in-process signal in
`DiGi.Node.WebAPI` when a job is inserted (one process hosts the extension today). Postpone it until latency matters
(Q7).

## 4. Jobs (node-facing)
| Route | Purpose | Notes |
|---|---|---|
| `POST node/jobs/claim` | Claim the next job for this node | Returns 204 when there is none or none fits the node's free budget. Several jobs per node, as the budget allows ([06 §3.2](06%20-%20Script%20Execution%20and%20Packages.md#32-machine-budget-and-concurrent-jobs)); the tray claims again while it has room |
| `POST node/jobs/{id}/start` | Worker started (after the package was verified) | `claimed → running` |
| `POST node/jobs/{id}/progress` | `{ claimId, seq, current, total, message, logLines[], checkpointJson?, checkpointSeq? }` | At most 1 per 2 s, and `logLines` ≤ 20 lines × 500 characters. **Response `{ cancel: bool, reason, leaseSeconds, jobToken? }`.** Renews the lease. The tray also sends one every 20 s with no new data, as the renewal. An older `seq` or `checkpointSeq` is ignored ([16 §4](16%20-%20Interruptions%20and%20Slow%20Networks.md#4-checkpoints)) |
| `POST node/jobs/{id}/complete` | `{ claimId, resultJson, activity }` | ≤ 1 MiB (413 above). Larger outputs go to the job's own data routes (the pilot writes through the GIS API). Accepted from **any** claim of the job while it is not terminal; a repeat answers 200 ([16 §6.1](16%20-%20Interruptions%20and%20Slow%20Networks.md#61-local-journal-and-outbox)) |
| `POST node/jobs/{id}/fail` | `{ claimId, errorType, message, details, activity }` | Message ≤ 4 KB. No stack traces from user packages, to avoid echoing secrets from a script |
| `POST node/jobs/{id}/canceled` | `{ claimId, activity }`: acknowledge a cancellation. `activity` (also on `complete` and `fail`) is the broker's summary of what the job read and wrote, per route group, with counts, bytes and refusals ([17 §4.2](17%20-%20User%20Information%20and%20Notifications.md#42-what-this-job-did-job-details)) | `CancelRequested → Canceled` |
| `POST node/jobs/{id}/abandon` | `{ claimId, reason, workerAlive }` | The node hands the job back (shutdown, sleep, exit, update): `→ Interrupted` at once, so nobody waits for the lease ([16 §6.3](16%20-%20Interruptions%20and%20Slow%20Networks.md#63-shutdown-sleep-and-exit-e2-e3-e5)) |
| `POST node/jobs/{id}/resume` | `{ claimId, workerAlive }` | Only the node that held the job, within the resume window. Answers a new lease and job token; with `workerAlive: false` also a new `claimId` and the checkpoint, and counts an attempt. 409 when the job went elsewhere, was cancelled, or the window passed ([16 §3](16%20-%20Interruptions%20and%20Slow%20Networks.md#3-job-states-with-interruptions)) |
| `GET node/events?after=` | Events about this machine, as the tray may show them | No other machine's events, no job input or result ([17 §7.3](17%20-%20User%20Information%20and%20Notifications.md#73-delivery)) |
| `GET node/access` | The node's members (masked e-mails) and grant options | For the tray's window and its consent prompt ([15 §3.1](15%20-%20Shared%20Nodes.md#31-consent-at-the-machine)) |
| `GET node/packages/{sha256}` | Download a package ZIP | Only packages referenced by a job this node holds a lease on (404 otherwise). Immutable: `Cache-Control: immutable`, `ETag` = the hash, `Accept-Ranges: bytes`, so an interrupted download continues ([16 §8.4](16%20-%20Interruptions%20and%20Slow%20Networks.md#84-packages-on-a-slow-link)) |
| `GET node/packages/{sha256}/manifest` | Signed manifest | Verified before the ZIP is used ([06 §2](06%20-%20Script%20Execution%20and%20Packages.md#2-the-package)) |

### 4.1 Claim response
```json
{ "jobId": "5b0c…", "claimId": "e91d…", "leaseSeconds": 120, "resumeWindowSeconds": 600,
  "jobOwner": { "isNodeOwner": false, "maskedEmail": "a…@…pl" },
  "checkpointJson": null, "checkpointSeq": 0, "attempt": 1,
  "package": { "sha256": "9f2e…", "manifestSha256": "41aa…", "trust": 1, "entryPoint": "DiGi.Node.Packages.Solar.SolveTask" },
  "inputJson": "{ \"countyIds\": [1201], \"radii\": [0,50,100] }",
  "capabilities": ["gis.read", "gis.write.solarradiation"],
  "jobToken": "digi_job_…", "jobTokenExpiresAt": "2026-12-16T14:05:00Z",
  "execution": { "idempotent": true, "maxAttempts": 5, "checkpoints": false },
  "limits": { "wallClockMinutes": 720, "memoryMiB": 16384, "maxCpuPercent": 75 },
  "reservation": { "threads": 16, "memoryMiB": 16384, "diskGiB": 2, "processes": 1 } }
```

### 4.2 The job token
- `digi_job_` + 32 random bytes, hash stored on the job row. It is valid **only** while the job is `Claimed` or
  `Running`, its lease is alive, and the job owner still has active access to the claiming node
  ([15 §8](15%20-%20Shared%20Nodes.md#8-trust-what-a-member-accepts)). Lifetime is 15 minutes, renewed by the progress
  response. An interruption clears it; a resume issues a new one ([16 §7](16%20-%20Interruptions%20and%20Slow%20Networks.md#7-lease-renewal-and-the-worker-during-an-outage-e6e9)).
- It authenticates the broker's calls to data routes **as the job owner**, limited to the routes of the job's
  capabilities. DiGi.GIS.WebAPI validates it through an `IJobTokenValidator`, which mirrors `IAccessTokenValidator`:
  it lives in DiGi.WebAPI so that GIS never references DiGi.Node, and resolves to `(email, capabilities)`.
- Why not the node credential: a node credential can claim jobs; a job token cannot. Why not the user's session: nodes
  run unattended for hours. The token is the "act as the user, never more" rule (`Coding - AI Assistant.md` §1) applied
  to one job. On a shared node it acts as the **job owner** (the member), never as the node owner.

### 4.3 Lease, interruption and retry
Claim follows `Coding - PostgreSQL Distributed Queue Processing.md`: `FOR UPDATE SKIP LOCKED`, `claimed_at`,
`attempts + 1`, ordered `(claimed_at NULLS FIRST, created_at)`, through the node's access rows
([05 §4](05%20-%20Database.md#4-claim-sql-shape)). The lease (120 s) is renewed every 20 s and by every progress post.
A node that goes silent loses the lease, and the job becomes **`Interrupted`**, not `Expired`: for the resume window
(10 minutes) only the same node can take it back, with its live worker or from the last checkpoint. After the window
the job returns to `Queued` if its package is idempotent and attempts are left (default `maxAttempts` 1 for a package
that is not idempotent: **a user job is still never re-run silently**), otherwise it ends `Expired`. The full rules,
the outbox and the node side are in [16](16%20-%20Interruptions%20and%20Slow%20Networks.md). Owner check: node
transitions are accepted only with the job's current `claimId` from the node that holds it, 409 otherwise; `resume` and
`complete` have the wider rules of [16 §3](16%20-%20Interruptions%20and%20Slow%20Networks.md#3-job-states-with-interruptions).

## 5. Cancellation
| From | Path | Latency |
|---|---|---|
| Web | `POST node/user/jobs/{id}/cancel` → `cancel_requested`. The node sees `cancel: true` on its next progress response | ≤ 5 s |
| Queued or `Interrupted` job, web | Same route → straight to `Canceled` (no node involved). A node that comes back gets 409 on `resume` | immediate |
| Node owner, web, a member's job on their machine | `POST node/user/nodes/{nodeId}/jobs/{id}/cancel` → as above, reason `NodeOwner` ([15 §7](15%20-%20Shared%20Nodes.md#7-who-sees-what)) | ≤ 5 s |
| Tray | Cancel button (any job on the machine, also a member's) → the worker gets `cancel` on stdin → the tray posts `canceled` | immediate |
| Machine deleted | Revocation → 401 → the tray kills the worker | ≤ 5 s |

In the worker, `cancel` trips the `CancellationToken` passed to the entry point. After a **10 s grace period** the tray
kills the job object, whatever the code does. Only a requested cancellation ends as `canceled`: a timeout or a crash
ends as `failed`, with the reason. This matches the `CancelableBackgroundTask` rule in `Coding - Background Tasks.md` §1.

## 6. User-facing routes (session JWT; some read routes also accept a token)
These are called by the `DiGi.User.WebAPI.UI` relay ([10](10%20-%20Web%20UI.md)) and by the AI Assistant's tools with the
user's own session ([10 §4](10%20-%20Web%20UI.md#4-ai-models-choosing-and-using-machines)). A node credential or a job
token is refused on all of them. A personal access token is refused too, **except** on the read routes marked
**`node.read`** below, which opt in for that one scope, so that an external AI model can see the user's machines, their
specifications and fit (`Coding - WebAPI Access Tokens.md` §3: opt in per route, read routes by default). Running a
job with a token is a separate scope, `node.run`, and is not opted in until Q34 is answered.

| Route | Purpose |
|---|---|
| `GET node/user/nodes` | **`node.read`**. The caller's machines, with derived status, and the machines shared with the caller (fields limited by [15 §7](15%20-%20Shared%20Nodes.md#7-who-sees-what)) |
| `DELETE node/user/nodes?id=` | Remove a machine (§2.3). Owner only |
| `GET node/user/nodes/{id}/access` | Members and invitations of a machine. Owner only |
| `POST node/user/nodes/{id}/access` | `{ email, allowUserPackages, maxJobMinutes }`: invite. Always 202, whether or not the address has an account ([15 §3](15%20-%20Shared%20Nodes.md#3-granting-access)) |
| `POST node/user/nodes/{id}/access/{accessId}/update` | Change a member's options. Owner only |
| `POST node/user/nodes/{id}/access/{accessId}/revoke` | Remove a member (owner) or leave (the member) |
| `GET node/user/access/invitations` | Invitations to the caller |
| `POST node/user/access/{accessId}/accept` | `{ allowWrite }`. Fresh session, as for pairing approval |
| `POST node/user/access/{accessId}/decline` | |
| `GET node/user/nodes/{id}/jobs` | The node owner's view of every job on the machine: metadata only, no input, result or log ([15 §7](15%20-%20Shared%20Nodes.md#7-who-sees-what)) |
| `POST node/user/nodes/{nodeId}/jobs/{id}/cancel` | The node owner cancels any job on the machine (§5) |
| `POST node/user/pairings/approve` | Approve a pairing code |
| `GET node/user/packages` | **`node.read`**. Runnable packages: system ones, plus the user's own (stage 2), with their parameter schema and requirements |
| `GET node/user/packages/{id}/fit` | **`node.read`**. For one package, every machine the caller can use with a fit verdict: `NodeFit` (`Undefined = 0`, `Fits = 1`, `BelowRecommended = 2`, `DoesNotFit = 3`) and the reasons ("needs 16 GB memory, has 8 GB"). Computed on the server by `Query.NodeFitResult` ([06 §2.1](06%20-%20Script%20Execution%20and%20Packages.md#21-requirements)), so neither the browser nor a model re-implements it. Ordered by the server's ranking ([10 §4.1](10%20-%20Web%20UI.md#41-the-ai-assistant-stage-1-tools-and-stage-3-scripts)) |
| `GET node/user/nodes/{id}/fit` | **`node.read`**. For one machine, every runnable package with its verdict: the machine's "Can run" list ([10 §2.1](10%20-%20Web%20UI.md#21-machines-brief-f2)) |
| `POST node/user/jobs` | `{ packageId, target, nodeId?, inputJson, requestId }`. `target` is `NodeJobTarget` ([15 §4](15%20-%20Shared%20Nodes.md#4-running-a-job-on-a-shared-node)); `OwnNodes` means "any of my available machines paired more than 24 h ago" ([07](07%20-%20Security.md) T3). A repeated `requestId` returns the job it already created ([16 §8.6](16%20-%20Interruptions%20and%20Slow%20Networks.md#86-the-web-page-on-a-slow-link)) |
| `GET node/user/events?after=&take=&nodeId=&jobId=` | **`node.read`**. The caller's activity feed ([17](17%20-%20User%20Information%20and%20Notifications.md)) |
| `POST node/user/events/read` | `{ ids[] }` or `{ upTo }`: mark as read. A decision stays in the banner until it is resolved |
| `GET node/user/notifications/preferences`, `POST node/user/notifications/preferences` | Where each category also goes; security cannot be muted ([17 §6](17%20-%20User%20Information%20and%20Notifications.md#6-preferences)) |
| `POST node/user/jobs/{id}/rerun` | "Run again" for an `Expired` or `Failed` job: a new job with the same input and `resumeFromJobId` |
| `GET node/user/jobs?state=&take=` | **`node.read`**. Jobs with progress |
| `GET node/user/jobs/{id}` | **`node.read`**. One job, with its last log lines and result |
| `POST node/user/jobs/{id}/cancel` | Cancel |
| `POST node/user/scripts` (stage 2) | Save C# source. The server compiles, analyses and signs it, and answers with diagnostics or a package id |

## 7. Versioning and compatibility
- The tray sends `X-DiGi-Node-Version`. The server answers **426** with `minimumVersion` when the node is too old. The
  tray shows "Update required" and keeps heartbeating, so the web still sees it.
- New response fields are additive, and the tray ignores unknown fields. A breaking change gets a new route
  (`node/v2/...`), never a silent rename.
- A package's manifest declares `runtimeApi` (the `DiGi.Node.Runtime` interface version, [06 §5](06%20-%20Script%20Execution%20and%20Packages.md#5-versions-and-library-reuse)). A node
  never claims a job whose package needs a newer runtime API than it has: the claim filters on it.

## 8. Limits (enforced in code, not by prompt)
| Limit | Default |
|---|---|
| Nodes per user | 10 |
| Queued + running jobs per user | 20 |
| Jobs created per user per hour | 60 |
| Input JSON | 256 KiB (larger data is fetched by the job through data routes) |
| Result JSON | 1 MiB |
| Log lines kept per job | 2,000 (oldest dropped) |
| Package size | 50 MiB (system), 5 MiB (user) |
| Wall clock per job | 12 h (system), 1 h (user) |
| Pairing attempts per IP | 10 per hour |
| Members per node | 20 |
| Invitations per owner per day | 20 |
| Nodes shared with one account | 50 |
| Checkpoint JSON | 256 KiB, at most 1 accepted per 30 s |
| Lease / renewal / resume window | 120 s / 20 s / 600 s (server constants, sent in the heartbeat and claim) |
| `maxAttempts` | 1 when not idempotent; at most 5 (system) or 3 (user) |
