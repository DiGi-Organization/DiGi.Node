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
  limits, 503 when the database is unavailable. Never an empty 200 for a failure.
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
    N-->>T: {nodeId, nodeCredential "digi_node_…"} (exactly once)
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
   faster than `interval`, and `expired_token` after 10 minutes. It issues the credential **once**: the device code is
   deleted when it is read.
5. Credential: `digi_node_` + 32 random bytes Base64url. Only the SHA-256 is stored in `node.credential_hash`, the same
   format rules as `digi_pat_` (`Coding - WebAPI Access Tokens.md` §2). The prefix lets secret scanners and logs
   recognise it.
6. **Lifetime:** the credential does not expire on a clock, because nodes are unattended. It dies when the node is
   deleted, when the user is deleted (cascade), or when it is rotated. The tray rotates it every 30 days with
   `POST node/credential/rotate`: a new secret is returned and the old one stays valid for 5 minutes. **The server
   enforces rotation:** a credential older than 30 days is accepted only on the rotate route. A credential unused for
   90 days is revoked automatically. Proof of possession (a non-exportable key) is the phase-2 hardening
   ([07](07%20-%20Security.md) T6). (Q4 in [13](13%20-%20Decisions%20and%20Open%20Questions.md).)
7. Maximum **10 nodes per user** (configurable). Pairing beyond that answers 409.

### 2.2 Re-pairing and reinstall
A reinstall produces a new node, and the old row turns "unavailable" until the user deletes it. The tray offers
**"Replace an existing machine"** at pairing, which hands the old row's name and history over to the new node.
Identity follows the credential, never the machine name: two machines may share a name.

### 2.3 Deleting a machine
`DELETE node/user/nodes?id=` (session only) sets `revoked_at`, cancels its queued and running jobs (`cancel_requested`,
then `canceled` when the lease expires), and removes the row after the retention period ([05](05%20-%20Database.md)).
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
  "state": 1, "jobId": null, "cpuCount": 32, "memoryMiB": 65536, "gpu": "NVIDIA RTX 5090",
  "settings": { "maxCpuPercent": 75, "onlyWhenIdle": false } }
```
Response:
```json
{ "jobAvailable": true, "cancelJobIds": [], "minimumVersion": "0.1.0", "latestVersion": "0.1.4",
  "nextHeartbeatSeconds": 15, "displayName": "Studio workstation", "keyListSerial": 7 }
```

- `state` is the node's own view: `Idle`, `Busy`, `Paused` (the user paused it in the tray), `Updating`.
- The **status shown on the web is derived** by the server in `Query.NodeStatus(node, now)`. It is not stored, so a dead
  node can never stay "green":

| Status | Dot | Rule (first match wins) |
|---|---|---|
| Removed | — (hidden) | `revoked_at IS NOT NULL` |
| Pending | grey ring | Paired, never seen |
| Update required | amber | `app_version < minimumVersion` (the node gets no jobs) |
| Unavailable | **red** | `now - last_seen_at > 3 × nextHeartbeatSeconds` (45 s idle) |
| Paused | grey | `state = Paused` |
| Busy | blue (pulsing) | `state = Busy` or it holds a claimed job |
| Available | **green** | otherwise |

- `nextHeartbeatSeconds` lets the server slow every node down under load without a release.
- `keyListSerial`: when it is higher than the tray's, the tray fetches the release-key-signed server key list
  ([07 §5](07%20-%20Security.md#5-signing-and-key-management)).
- Heartbeats update `last_seen_at`, `app_version` and `display_name` with **one UPDATE per request**, never a history row.
  Load at 100 nodes is about 7 UPDATE/s, which is negligible.

### Long-poll option
`POST node/heartbeat?wait=25` holds the request open until a job is queued for this node or 25 s pass (nginx default
`proxy_read_timeout` is 60 s). That cuts job start latency from ≤ 15 s to about 1 s. It needs an in-process signal in
`DiGi.Node.WebAPI` when a job is inserted (one process hosts the extension today). Postpone it until latency matters
(Q7).

## 4. Jobs (node-facing)
| Route | Purpose | Notes |
|---|---|---|
| `POST node/jobs/claim` | Claim the next job for this node | Returns 204 when there is none. One job per node at a time (`maxConcurrentJobs = 1` in stage 1) |
| `POST node/jobs/{id}/start` | Worker started (after the package was verified) | `claimed → running` |
| `POST node/jobs/{id}/progress` | `{ current, total, message, logLines[] }` | At most 1 per 2 s, and `logLines` ≤ 20 lines × 500 characters. **Response `{ cancel: bool, leaseSeconds }`.** Renews the lease |
| `POST node/jobs/{id}/complete` | `{ resultJson }` | ≤ 1 MiB (413 above). Larger outputs go to the job's own data routes (the pilot writes through the GIS API) |
| `POST node/jobs/{id}/fail` | `{ errorType, message, details }` | Message ≤ 4 KB. No stack traces from user packages, to avoid echoing secrets from a script |
| `POST node/jobs/{id}/canceled` | Acknowledge a cancellation | `cancel_requested → canceled` |
| `GET node/packages/{sha256}` | Download a package ZIP | Only packages referenced by a job this node holds a lease on (404 otherwise). Immutable: `Cache-Control: immutable` |
| `GET node/packages/{sha256}/manifest` | Signed manifest | Verified before the ZIP is used ([06 §2](06%20-%20Script%20Execution%20and%20Packages.md#2-the-package)) |

### 4.1 Claim response
```json
{ "jobId": "5b0c…", "leaseSeconds": 120,
  "package": { "sha256": "9f2e…", "manifestSha256": "41aa…", "trust": 1, "entryPoint": "DiGi.Node.Packages.Solar.SolveTask" },
  "inputJson": "{ \"countyIds\": [1201], \"radii\": [0,50,100] }",
  "capabilities": ["gis.read", "gis.write.solarradiation"],
  "jobToken": "digi_job_…", "jobTokenExpiresAt": "2026-12-16T14:05:00Z",
  "limits": { "wallClockMinutes": 720, "memoryMiB": 16384, "maxCpuPercent": 75 } }
```

### 4.2 The job token
- `digi_job_` + 32 random bytes, hash stored on the job row. It is valid **only** while the job is `claimed` or
  `running` and its lease is alive. Lifetime is 15 minutes, renewed by the progress response.
- It authenticates the broker's calls to data routes **as the job owner**, limited to the routes of the job's
  capabilities. DiGi.GIS.WebAPI validates it through an `IJobTokenValidator`, which mirrors `IAccessTokenValidator`:
  it lives in DiGi.WebAPI so that GIS never references DiGi.Node, and resolves to `(email, capabilities)`.
- Why not the node credential: a node credential can claim jobs; a job token cannot. Why not the user's session: nodes
  run unattended for hours. The token is the "act as the user, never more" rule (`Coding - AI Assistant.md` §1) applied
  to one job.

### 4.3 Lease and retry
Claim follows `Coding - PostgreSQL Distributed Queue Processing.md`: `FOR UPDATE SKIP LOCKED`, `claimed_at`,
`attempts + 1`, ordered `(claimed_at NULLS FIRST, created_at)`. The lease (120 s) is renewed by every progress post. A
node that vanishes loses the lease. The job then returns to `queued` if `attempts < maxAttempts` (default 1 for
stage 1: **a user job is not retried silently**) or ends `expired`. Owner check: progress, complete and fail are
accepted only from the node that holds the lease (`node_id` **and** `claimed_at` match), 409 otherwise.

## 5. Cancellation
| From | Path | Latency |
|---|---|---|
| Web | `POST node/user/jobs/{id}/cancel` → `cancel_requested`. The node sees `cancel: true` on its next progress response | ≤ 5 s |
| Queued job, web | Same route → straight to `canceled` (no node involved) | immediate |
| Tray | Cancel button → the worker gets `cancel` on stdin → the tray posts `canceled` | immediate |
| Machine deleted | Revocation → 401 → the tray kills the worker | ≤ 5 s |

In the worker, `cancel` trips the `CancellationToken` passed to the entry point. After a **10 s grace period** the tray
kills the job object, whatever the code does. Only a requested cancellation ends as `canceled`: a timeout or a crash
ends as `failed`, with the reason. This matches the `CancelableBackgroundTask` rule in `Coding - Background Tasks.md` §1.

## 6. User-facing routes (session JWT only, `[Authorize]`)
These are called by the `DiGi.User.WebAPI.UI` relay ([10](10%20-%20Web%20UI.md)). A node credential, a job token or a PAT
is refused on all of them, the same way token management is session-only.

| Route | Purpose |
|---|---|
| `GET node/user/nodes` | The caller's machines, with derived status |
| `DELETE node/user/nodes?id=` | Remove a machine (§2.3) |
| `POST node/user/pairings/approve` | Approve a pairing code |
| `GET node/user/packages` | Runnable packages: system ones, plus the user's own (stage 2) |
| `POST node/user/jobs` | `{ packageId, nodeId?, inputJson }`. A null `nodeId` means "any of my available machines paired more than 24 h ago" ([07](07%20-%20Security.md) T3) |
| `GET node/user/jobs?state=&take=` | Jobs with progress |
| `GET node/user/jobs/{id}` | One job, with its last log lines and result |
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
