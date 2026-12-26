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
- Statuses: 400 for invalid input, 401 for a missing, expired, unknown or revoked session token or node key, 404 for an unknown resource or one
  owned by someone else (never 403, which would confirm it exists), 409 for a state conflict (a job already finished,
  a lease lost), 413 when a body is over its limit, 426 when the node is below the minimum version, 429 for rate
  limits, 503 when the database is unavailable or `NodeServiceDisabled` when the `Node.json` kill switch is off (D36;
  the heartbeat is then answered with that reason and nothing is claimed) or `StorageFull` when the server is short of space (D88,
  [18 §4.6](18%20-%20Workflows%20and%20Artifacts.md#46-limits-for-the-whole-server-d88)). Never an empty 200 for a failure.
- **Access:** every signed-in account may use the node routes (D36); there is no allowlist. Anonymous calls get 401.
- **Every node transition is idempotent and claim-checked:** it carries the `claimId` of the claim it belongs to.
  Repeating a transition that already happened answers 200 with the current state, because a response can be lost
  after the server committed ([16 §2](16%20-%20Interruptions%20and%20Slow%20Networks.md#2-principles)).
- Every request from a node carries `Authorization: Bearer digi_node_…`, a **15-minute session token** obtained by
  signing a server challenge with the node key (§2.5, D37), plus `X-DiGi-Node-Version: <app version>`.
- `CancellationToken` last in every action and passed through to the converter.
- Enums travel as integers (`Coding - WebAPI Contracts.md`, client checklist).

### 1.1 As built in `DiGi.Node.WebAPI` ([DiGi.Node#6](https://github.com/DiGi-Organization/DiGi.Node/issues/6))
The classes of `DiGi.Node` (`Classes/Request`, `Classes/Result`) are the contract: a client references them and never writes the names by
hand. Where this document and the classes differ, the classes are right.

- **Names are PascalCase,** in bodies and in the answers. The braces in the tables and diagrams below name the fields, not their spelling.
  An answer carries `_type`. A request needs none: the server rebuilds the body against the contract of the route, keeps only its members and
  refuses a value of another kind or a control character.
- **One request and one answer class per route:** `NodeHeartbeatRequest` → `NodeHeartbeatResult`, `NodeJobCompleteRequest` → `NodeJobStateResult`, and so on. A refusal is
  `NodeErrorResult { Code, Message }` with a code of `Constants.NodeErrorCode`; 426 is `NodeUpdateRequiredResult { MinimumVersion }`.
- **Heartbeat:** the answer names each cancel with its reason in `NodeJobCancellations`, and `Code` says why nothing is handed out. The request also carries `RuntimeApi`,
  which the claim compares with the manifest (§7).
- **`fail`, `canceled`, `abandon`:** the reason is a `NodeJobReason` number. The broker's summary is `ActivityJson`, JSON text, on `complete`, `fail` and `canceled`.
- **Notification preferences:** `NodeNotificationPreferenceSet`, one entry per category the account is shown (the `Operator` category only for an account in `OperatorUserIds`, [17 §6](17%20-%20User%20Information%20and%20Notifications.md#6-preferences)) with its channels, read and written whole.
- **Publish** (`POST node/admin/packages`): `{ Signature, Content }`, `Content` being the ZIP in Base64. The signed manifest is inside the ZIP.
  `GET node/packages/{sha256}/manifest` answers `{ Manifest, Signature }`.
- **Run again** (`rerun`): `{ PackageId?, RequestId? }`. A repeated `RequestId` returns the job it already made.
- **Operator routes:** every route of the table [Operator routes](#operator-routes-d92) exists. The key is checked before the body is read, so a request without it costs no memory (`NodeAdminKeyAttribute`). The step that stores solar results marks a machine as disputed
  ([07 §6](07%20-%20Security.md#6-result-integrity)).
- **Counters of §8 per hour or minute,** the code lookups and the pairing lockout live in the memory of the one host process, so a restart starts them again.
- **Publishing and releases:** the release public key is configuration, committed empty, so publishing is refused until the owner sets it. Without
  `release.json` in `ReleasesDirectory`, `GET node/releases/current` answers 404.
- **Not built yet:** sharing (access, invitations, hand back from the web), the models on a user's own computer and the script routes. Workflows, `node/user/ai/…`, approve and deny exist.
- **Known limits:** a `canceled` that arrives after the job has returned to `Queued` answers 409 and its activity is not stored; the kill switch does not refuse `resume` of a job the
  machine already holds; the event feed pages forward only (`after`).

## 2. Pairing
Modelled on the OAuth 2.0 Device Authorization Grant (RFC 8628): the device never handles the user's password or
session.

```mermaid
sequenceDiagram
    autonumber
    participant T as Tray (unpaired)
    participant N as DiGi.Node.WebAPI
    actor U as User (signed in on gis.digiproject.uk)
    T->>T: create a non-exportable P-256 node key (TPM, else software key storage)
    T->>N: POST node/pairings {machineName, osVersion, appVersion, hardware, publicKey, keyKind}
    N-->>T: {deviceCode (secret), userCode "K7Q-4MZ", verificationUri, expiresIn 600, interval 5}
    T->>U: shows userCode and opens verificationUri?code=K7Q-4MZ in the default browser
    U->>N: (via relay) POST node/user/pairings/approve {userCode, name}
    loop every 5 s until approved or expired
        T->>N: POST node/pairings/token {deviceCode, signature by the node key}
    end
    N-->>T: {nodeId} (no secret: a repeat within 2 min answers the same)
    T->>N: POST node/session/challenge, then POST node/session (§2.5)
    N-->>T: {sessionToken "digi_node_…", expiresIn 900}
```

### 2.1 Rules
1. `deviceCode`: 32 random bytes, Base64url. Only its SHA-256 is stored. `userCode`: 8 characters from an unambiguous
   alphabet (no `0/O/1/I`), shown as `XXXX-XXXX`, single use, valid for **10 minutes**.
2. The approval page shows the **machine name, OS and the requesting IP's country** from the pairing request, and asks
   "Is this your machine?". It defends against a phishing link that carries an attacker's code ("approve to get
   access"): the user sees a machine they do not recognise.
3. Approval needs a **fresh session**: the user signed in with their password within the last hour. The server reads that from the
   token's `auth_time` claim, set at login and copied unchanged by `user/session/refresh`. The age of the token proves nothing:
   today a refresh issues a new 1-hour token without a password. A token without `auth_time` is not fresh (issue 1.16). It is a
   POST through the relay, so it inherits the JSON-only CSRF defence.
4. The token endpoint answers `authorization_pending` (400, as RFC 8628 does) while waiting, `slow_down` if polled
   faster than `interval`, and `expired_token` after 10 minutes. The token call must carry a valid signature of the
   device code by the key registered in the pairing request. This proves the tray holds that key, so nobody can
   register a public key they do not own (for example another node's, which the `UNIQUE` index on `public_key` also
   refuses).
   **No secret is issued:** the answer is only the `nodeId`, so a repeat within 2 minutes of the first answer (the
   answer was lost, or the power failed before the tray stored it) simply answers the same. The device code is deleted
   at the node's first session, or 2 minutes after the first answer
   ([16 §6.4](16%20-%20Interruptions%20and%20Slow%20Networks.md#64-credentials-and-pairing-survive-a-power-cut)).
5. **Node key (proof of possession, D37):** an ECDSA P-256 key created by the tray at pairing with export disabled.
   The tray uses the TPM (`Microsoft Platform Crypto Provider`) when one is present, else the software key storage
   (`Microsoft Software Key Storage Provider`), and reports which as `keyKind` (`NodeKeyKind`: `Undefined = 0`,
   `Software = 1`, `Tpm = 2`). The server stores only the public key (`node.public_key`, SPKI Base64) and the kind; the
   Nodes tab shows it. **The kind is the tray's own report:** without TPM key attestation the server cannot verify
   it, so no server rule may grant more to a `Tpm` node; it is information for the owner. A rotation that moves a
   node from `Tpm` to `Software` raises an event for the owner. Measured on 2026-12-17 (a Windows 11 machine): TPM key
   creation 106 ms and **13.8 ms per signature**, software 7 ms and 0.2 ms, and both refused a private-key
   export. Because a TPM signature is slow and shared with Windows Hello, the key signs **one challenge per session**, never every request.
6. **Lifetime:** the node key does not expire on a clock, because nodes are unattended. It dies when the node is
   deleted, when its last owner's account is deleted (the reconciliation sweep, [05 §1.2](05%20-%20Database.md#12-deleted-accounts-the-reconciliation-sweep)), or when it is
   rotated. The tray rotates it every 30 days, in **two phases**: it creates a new key, and
   `POST node/key/rotate {newPublicKey, newKeyKind, challenge, oldKeySignature, newKeySignature}`
   registers it as pending; `POST node/key/rotate/confirm`, sent with a session obtained by the **new** key, ends the
   old one, and the tray then deletes the old key. **The old key itself signs the rotation** (§2.6), so a copied session token
   cannot replace the machine's key. A user's fresh session cannot be asked for here: the tray has none, and it rotates with nobody
   at the machine. Repeating the call with the same key answers 200, and a new call signed by the old key replaces the
   pending one, so a pending rotation never blocks the next. A session obtained by the pending key opens only `rotate/confirm`.
   Every owner sees a confirmed rotation in the activity feed ([17 §3](17%20-%20User%20Information%20and%20Notifications.md#3-event-catalogue)). Unconfirmed, the old key stays valid for 7 days, so a power cut
   between the two steps never locks the node out
   ([16 §6.4](16%20-%20Interruptions%20and%20Slow%20Networks.md#64-credentials-and-pairing-survive-a-power-cut)). **The server
   enforces rotation:** a session of a key older than 30 days is accepted only on the rotate routes. A key unused for
   90 days is revoked automatically. Losing the key (the TPM cleared, a motherboard swap, a Windows reinstall) means
   pairing again with "Replace an existing machine" (§2.2). (Q4 and D37 in [13](13%20-%20Decisions%20and%20Open%20Questions.md).)
7. Maximum **10 nodes per user** (the setting `nodes.maxPerAccount`, [24 §2](24%20-%20Settings.md#2-for-the-superuser)). Pairing beyond that answers 409.

### 2.2 Re-pairing and reinstall
A reinstall produces a new node, and the old row turns "unavailable" until the user deletes it. The approval page offers
**"Replace an existing machine"**, which hands the old row's name, history and access grants
([15 §2](15%20-%20Shared%20Nodes.md#2-roles)) over to the new node. The old key is usually lost, so it cannot prove anything here, and the user decides (D118):

- **The user picks the old machine from a list** of the machines they own. Nothing is chosen beforehand, and the pairing request cannot suggest one, because an
  attacker may have written that request. The server refuses a `replaceNodeId` the caller does not own (404).
- **The page says what goes over before the user confirms:** "The new machine takes the place of 'Laptop', last seen 3 days ago. Anna and Marek can use it." A machine
  that is online now gets an extra warning: "This machine is connected at the moment. Is it really being replaced?"
- **The old machine is revoked in the same transaction,** and the jobs that name it are cancelled as in §2.3.
- **Consents are not handed over.** Shared jobs are off, every account must be approved again at the new machine, and the 24-hour rule for "any machine" starts again (T3).
- Every owner gets a Security event ([17 §3.1](17%20-%20User%20Information%20and%20Notifications.md#31-machines)).

Facts: a machine of another account answers 404; without `replaceNodeId` nothing is handed over; after a replacement the old key opens no session, and no member's job is
claimed before a new approval.

Identity follows the credential, never the machine name: two machines may share a name.

### 2.3 Deleting a machine
`DELETE node/user/nodes?id=` (session only, any owner, a fresh session, D53) sets `revoked_at`, ends every access grant on the node,
cancels the queued and running jobs that target it, its owners' and its members' (`CancelRequested`, then `Canceled`
when the lease expires; reason `NodeDeleted`), and removes the row after the retention period ([05](05%20-%20Database.md)).
Jobs with a wider target (`OwnNodes`, `AnyAccessibleNode`) stay queued for other nodes.
The node's next request gets 401, and so does its next session request. After **three refused sessions in a row**,
each with a fresh challenge (while a job is held after 1 s and 2 s, otherwise after 5 s and 10 s), the tray stops its worker and shows "This machine was removed from your account". It
**keeps** the node key and `identity.json` (D134), because a 401 can also come from a fault or a wrong setting of the
server. It then tries once an hour, so such a fault ends by itself; a removed machine is never accepted again. The keys
are deleted by the next successful pairing, by "Remove this machine" and by uninstalling ([08 §5](08%20-%20Tray%20Application.md)).

### 2.4 Pairing is the only way to connect a machine
There is no registration with a personal access token (D2, 2026-12-18). An earlier draft had one, with a scope of its
own, for machines nobody signs in to. DiGi Node runs only after a Windows sign-in (D56), so someone is always there to
open the pairing page, and one scope and one route fewer need protecting.

### 2.5 Session tokens (proof of possession)
The node key never leaves the machine; what travels is a short-lived bearer token obtained by signing a challenge.

1. `POST node/session/challenge {nodeId}` → `{challenge, expiresIn 60}`: 32 random bytes, held in server memory for
   60 s. Each call makes a new challenge, and several may be outstanding, so a stranger who asks for challenges with a
   known `nodeId` takes nothing from the tray. A challenge is **removed at its first use, whether the signature is
   valid or not**, so it can never be tried twice. A server restart only makes the tray ask again. A server
   challenge instead of a timestamp means a wrong machine clock never locks a node out.
2. `POST node/session {nodeId, challenge, signature}` → `{sessionToken "digi_node_…", expiresIn 900}`. The signature
   covers the UTF-8 bytes of `digi-node-session\n{nodeId}\n{challenge}`, so it cannot be replayed on another route or
   node. Every signature is ECDSA P-256 + SHA-256 in IEEE P1363 encoding (64 bytes, D43); every other purpose has its own prefix (§2.6),
   and pairing signs `digi-node-pairing\n{deviceCode}`. The server checks it against `public_key` (or the
   pending key during a rotation), the owner check of
   [05 §1.2](05%20-%20Database.md#12-deleted-accounts-the-reconciliation-sweep), `revoked_at` and the 90-day rule.
3. The session token is `digi_node_` + 32 random bytes Base64url, the format of `digi_pat_`
   (`Coding - WebAPI Access Tokens.md` §2). Only its SHA-256 is stored (`node.node_session`), with `expires_at`. It is
   kept **in memory only** by the tray, never on disk, so a backup or a copied data folder holds nothing usable.
   Every request checks the session's node for `revoked_at`, so deleting a machine ends its sessions at once. Deleting
   an owner's account ends none: an open session lasts until it expires. When no owner account is left, the next
   `POST node/session` is refused and a claim gives the node no job
   ([05 §1.2](05%20-%20Database.md#12-deleted-accounts-the-reconciliation-sweep)).
4. The tray asks for a new session after 12 minutes, or at once after a 401. Both the control and the data channel
   ([16 §8.1](16%20-%20Interruptions%20and%20Slow%20Networks.md#81-two-channels)) use the same token. A session request is two
   small round trips every 15 minutes, well inside the Cloudflare limits (D33).
5. Limits: challenges 30 per IP per minute; sessions 10 per node per minute and 60 per hour. A failed signature never
   locks the node (that would let a stranger lock it out), but repeated failures raise an event for the owner
   ([17](17%20-%20User%20Information%20and%20Notifications.md)).
6. **What a thief gets:** a copied session token works for at most 15 minutes, only on the node routes of §4, and never for
   the actions of §2.6. Malware
   running as the user on the machine can still ask the key for signatures while it is there (out of scope,
   [07 §1](07%20-%20Security.md#1-assets-and-actors)), but cannot take the key away, so removing it ends its access within
   15 minutes. A software key can be extracted by malware with administrator rights; a TPM key cannot.

### 2.6 Actions that need the node key
A session token is enough to do a job. It is not enough to change who the machine is or whose jobs it runs. These requests
carry their own signature by the node key over a fresh challenge of `POST node/session/challenge`, so a copied token cannot
make them:

| Route | Signed text (UTF-8, lines joined with `\n`) | Effect |
|---|---|---|
| `POST node/key/rotate` | `digi-node-rotate`, `nodeId`, `challenge`, `newPublicKey`: by the **old** key and by the new one | Registers the new key as pending (§2.1 rule 6) |
| `PUT node/access/approved` | `digi-node-consent`, `nodeId`, `challenge`, SHA-256 (hex) of the `consent` string as sent | Replaces the machine's consent: `acceptSharedJobs` and the list of approved accounts ([15 §3.1](15%20-%20Shared%20Nodes.md#31-consent-at-the-machine)) |
| `POST node/nodes/self/remove` | `digi-node-remove`, `nodeId`, `challenge` | Removes this machine, as §2.3. Needs no session, so the uninstaller can call it after the tray has ended ([09](09%20-%20Installer%20and%20Updates.md)) |

- **Consent can be withdrawn without a signature, never given.** A heartbeat with `acceptSharedJobs: false` turns sharing off at
  once. With `true` it changes nothing: if the server has `false`, it answers `consentRequested: true`, and the tray sends
  its local consent again, signed.
- The server cannot prove that a person clicked "Allow". The signature proves that the request came from this machine's
  key, which is what a thief of a token or of an owner's web session does not have. Malware on the machine is out of scope ([07 §1](07%20-%20Security.md#1-assets-and-actors)).
- Facts: each route refuses a session token without a signature, a signature with another purpose's prefix, a used challenge, and a
  body changed after signing.

## 3. Heartbeat and status
`POST node/heartbeat`. A node with room for another job **long-polls** (`?wait=10`, §3.3, D39); a node whose budget is
full sends one whenever **5 s** have passed without a progress post, because those posts count as heartbeats. With
`maxWaitSeconds = 0` every node falls back to a plain heartbeat every **15 s** while idle.

Request:
```json
{ "AppVersion": "0.1.3", "WorkerVersion": "0.1.3", "RuntimeVersion": "10.0.1",
  "MachineName": "JAKUB-WS", "DisplayName": "Studio workstation",
  "State": 1, "BusyReason": 0, "SandboxOk": true, "NodeHeldJobs": [ { "JobId": "5b0c…", "ClaimId": "e91d…" } ],
  "Budget": { "Threads": 24, "MemoryMiB": 39321, "DiskGiB": 50, "MaxConcurrentJobs": 0 }, "AvailableMemoryMiB": 30210, "CpuPercent": 62,
  "SpecificationHash": "6c1f…", "Specification": null, "OnBattery": false, "DownKbps": 48000, "RttMs": 31,
  "Settings": { "MaxCpuPercent": 75, "MaxMemoryPercent": 60, "OnlyWhenIdle": false, "RunOnBattery": false, "AcceptSharedJobs": false, "OwnerJobsFirst": true } }
```
Response:
```json
{ "JobAvailable": true, "NodeJobCancellations": [], "MinimumVersion": "0.1.0", "LatestVersion": "0.1.4", "MinimumWindowsBuild": 26100,
  "NextMinimumVersion": null, "NextMinimumVersionAt": null, "ProblemReportAddress": null,
  "NextHeartbeatSeconds": 15, "MaxWaitSeconds": 10, "DisplayName": "Studio workstation", "KeyListSerial": 7, "AccessSerial": 4, "EventSerial": 112,
  "LeaseSeconds": 120, "ResumeWindowSeconds": 600, "ResumeLimitSeconds": 86400, "SpecificationRequested": false, "ConsentRequested": false }
```

- `sandboxOk` is the result of the last canary ([07 §4.3](07%20-%20Security.md#43-the-canary-every-tray-start-and-after-every-update)). A node that reports anything but `true` gets no jobs:
  the tray does not claim, and the server refuses the claim as well.
- `state` is the node's own view, `NodeState`: `Undefined = 0` (never sent), `Idle = 1`, `Busy = 2`, `Paused = 3` (the
  user paused it in the tray), `Updating = 4`. `Busy` means the node claims nothing more right now; `busyReason` says
  why: `BudgetFull = 1` (its reservations or `maxConcurrentJobs` leave no room for any job), `OtherWindowsUser = 2`
  when another Windows profile on the same PC runs jobs or is due its turn (D55; `jobAvailable` is answered as usual, [15 §10](15%20-%20Shared%20Nodes.md#10-case-b-several-windows-accounts-on-one-pc)),
  `LowMemory = 3` (available memory below `MinFreeMemoryGiB`), `UserActive = 4` (`OnlyWhenIdle` is on and the user
  used the PC within `IdleMinutes`, 5 by default, D46), `OnBattery = 5` (on battery, and `RunOnBattery` is off, [08 §5.1](08%20-%20Tray%20Application.md#51-on-battery-d94)). A node running jobs with room left stays `Idle` and keeps claiming.
- `jobs` lists every job the node holds; `budget` is its machine budget from the tray settings and `availableMemoryMiB`
  the measured free physical memory ([06 §3.2](06%20-%20Script%20Execution%20and%20Packages.md#32-machine-budget-and-concurrent-jobs)). The server stores both and subtracts its own record of the
  reservations, never the node's, when it claims.
- `cpuPercent` is the processor use of the whole machine, for the load bar (§3.5, D108).
- `acceptSharedJobs` and `ownerJobsFirst` are the tray's local settings. The server uses them in the claim and shows
  the first to members; it never changes them ([15 §3.1](15%20-%20Shared%20Nodes.md#31-consent-at-the-machine)). In the heartbeat
  `acceptSharedJobs` can only switch sharing off; switching it on needs the node key (§2.6).
- `eventSerial`: when it is higher than the tray's, the tray fetches `GET node/events?after=`, the events about this
  machine for its toasts and Activity list ([17 §7.3](17%20-%20User%20Information%20and%20Notifications.md#73-delivery)).
- `accessSerial`: when it is higher than the tray's, the tray fetches `GET node/access` (the node's members, for its
  window and the approval prompt for each new account).
- `downKbps` and `rttMs` are the tray's measurements ([16 §8.3](16%20-%20Interruptions%20and%20Slow%20Networks.md#83-the-broker-on-a-slow-or-broken-link)).
- `specificationHash`, `specification` and `onBattery`: the machine specification (§3.1). The full `specification` is
  sent only when its hash changed or the server asks for it (`specificationRequested: true`); `onBattery` is live.
- The **status shown on the web is derived** by the server in `Query.NodeStatus(node, nodeJobs, nodeStatusOptions, heartbeatHeld, now)`. It is not stored, so a dead
  node can never stay "green":

| Status | Dot | Rule (first match wins) |
|---|---|---|
| Removed | — (hidden) | `revoked_at IS NOT NULL` |
| Pending | grey ring | Paired, never seen |
| Update required | amber | `app_version < minimumVersion` (the node gets no jobs) |
| Windows too old | amber | `os_build` is below `minimumWindowsBuild` or unknown (the node gets no jobs, [09 §6.1](09%20-%20Installer%20and%20Updates.md#61-supported-windows-d90)) |
| Sandbox check failed | amber | `sandbox_ok` is anything but `true`, `NULL` included, because such a machine gets no jobs. The details say "This machine failed its security check and runs no jobs. Restart DiGi Node, or reinstall it" |
| Checking connection | grey | The server started less than 180 s ago and has not heard from the node since ([16 §7.1](16%20-%20Interruptions%20and%20Slow%20Networks.md#71-after-a-server-restart)) |
| Unavailable · job waiting | **red** | Unavailable (next row) and it holds an `Interrupted` job; shows the time left in the resume window, or until the 24-hour limit for a job no other machine may run |
| Unavailable | **red** | No heartbeat held open now, and `now - last_seen_at > maxWaitSeconds + 3 × nextHeartbeatSeconds` (55 s with the defaults; 45 s with long-poll off) |
| Paused | grey | `state = Paused` |
| Busy · connection delayed | blue (not pulsing) | It holds a job with a live lease, but `now - last_seen_at > 2 × nextHeartbeatSeconds` ([16 §9](16%20-%20Interruptions%20and%20Slow%20Networks.md#9-node-status-with-an-unreliable-connection)) |
| Busy | blue (pulsing) | `state = Busy` or `Updating`: the node takes nothing more right now. A claimed job alone does not make it `Busy`. A member sees "Busy" without whose job ([15 §7](15%20-%20Shared%20Nodes.md#7-who-sees-what)) |
| Available | **green** | otherwise, also while it runs jobs and has room left |

- A heartbeat held open now counts as hearing from the node now, for "connection delayed" as well.
- `nextHeartbeatSeconds` lets the server slow every node down under load without a release.
- `keyListSerial`: when it is higher than the tray's, the tray fetches the release-key-signed server key list
  ([07 §5](07%20-%20Security.md#5-signing-and-key-management)).
- Heartbeats update `last_seen_at`, `app_version` and `display_name` with **one UPDATE per request**, never a history row.
  Load at 100 idle nodes is about 10 UPDATE/s with the 10 s long-poll (7 with plain 15 s polling), which is negligible.

### 3.1 Machine specification
The tray describes the machine so that the user can decide which scripts to run where ([10 §2.1](10%20-%20Web%20UI.md#21-machines-brief-f2)),
and so that the claim never gives a machine a job it cannot run (§4, [06 §2.1](06%20-%20Script%20Execution%20and%20Packages.md#21-requirements)).

```json
"Specification": {
  "Cpu": { "Model": "AMD Ryzen 9 7950X 16-Core Processor", "PhysicalCores": 16, "LogicalProcessors": 32, "BaseClockMHz": 4500 },
  "MemoryMiB": 65536,
  "Gpus": [ { "Name": "NVIDIA GeForce RTX 5090", "Vendor": "NVIDIA", "DedicatedMemoryMiB": 32768, "Direct3D12": true } ],
  "FreeDiskGiB": 812, "OsVersion": "Windows 11 Pro 24H2 (26100)", "OsBuild": 26100, "OsUpdatedAt": "2026-12-09",
  "DotNetRuntime": "10.0.1", "HasBattery": false,
  "Benchmark": { "SingleThread": 1480, "MultiThread": 31200, "Threads": 24, "Version": 1, "MeasuredAt": "2026-12-17T08:12:00+01:00" } }
```

| Field | Source (no administrator rights, no WMI) | Shown as |
|---|---|---|
| `cpu.model`, `baseClockMHz` | `HKLM\HARDWARE\DESCRIPTION\System\CentralProcessor\0`: `ProcessorNameString`, `~MHz` (readable by every user) | "Ryzen 9 7950X, 4.5 GHz" |
| `physicalCores`, `logicalProcessors` | `GetLogicalProcessorInformationEx` (`RelationProcessorCore`) | "16 cores / 32 threads" |
| `memoryMiB` | `GlobalMemoryStatusEx` (`ullTotalPhys`) | "64 GB" |
| `gpus[]` | DXGI `EnumAdapters1` (software adapters skipped): `Description`, `VendorId`, `DedicatedVideoMemory`; `direct3D12` = `D3D12CreateDevice` on the adapter at feature level 11_0 with no output device succeeds | "RTX 5090, 32 GB, DirectX 12" |
| `freeDiskGiB` | `DriveInfo.AvailableFreeSpace` of the volume holding `DiGi.Node.Data\` (cache and job folders), rounded down to whole GiB | "812 GB free" |
| `osVersion`, `osBuild`, `dotNetRuntime` | `RuntimeInformation`, the registry `CurrentVersion` key | "Windows 11 Pro 24H2" |
| `osUpdatedAt` | The day of the last Windows quality update, from the installed cumulative update packages in the registry ([09 §6.1](09%20-%20Installer%20and%20Updates.md#61-supported-windows-d90)) | "Windows updated 9 days ago"; a warning after 60 days |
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
at the times below it also times a fixed, deterministic CPU workload in the sandbox (a solar shading kernel on a
bundled building, single-threaded and on as many threads as jobs may use, best of three, about 5 s in all). The score
is relative work per second, comparable across machines because the workload is fixed: a small kernel of its own that uses only the base library and no engine (D140). A new
benchmark package version starts a new scale (`version`), and the page and the ranking compare only scores of the same
version.

**When (Q33, D60):** at the first start; when the processor, the memory or `MaxCpuPercent` changes; when the benchmark
version changes; otherwise every 30 days, which also corrects a bad measurement; and when the user clicks **Measure
again** in the tray. A DiGi Node update alone does not trigger it, because it does not make the machine faster.

**Within the user's limit:** the benchmark runs in the budget Job Object like a job ([06 §3.2](06%20-%20Script%20Execution%20and%20Packages.md#32-machine-budget-and-concurrent-jobs)), on the budget's threads
(`threads`, 24 of 32 with the default 75 %). The score is what jobs can really get from the machine, and the user's limit
is never broken.

**It waits** while a job runs, on battery, while `OnlyWhenIdle` keeps the node from claiming, while another Windows profile has the turn (D55), and while other programs
use more than 20 % of the CPU (`GetSystemTimes`, quiet for 10 s); **Measure again** skips only the last check. It does not queue for the turn, it looks again after a minute.
A claimable job always goes first: a running measurement is ended, its processors are free before the claim, and it comes back later. Until a
machine has a score it ranks after otherwise equal machines that have one, and it fails a `benchmarkMultiThread` minimum.

**The kernel (version 1):** is the sun hidden, for 40 points and 16 directions, by the 192 triangles of a building and its neighbors. The score is
rounds per second. It uses only operations that every processor rounds the same way, so every round has one right result; a wrong one gives no
score. Any change of it raises `version`. It runs in LPAC, six runs of 0.8 s. Measured on 2026-12-22 on a machine with 32 threads (24 for jobs), Release
build, three times: 3,505–3,952 on one thread, 50,349–50,784 on 24.

**Kept** in `benchmark.json` beside the settings, with the processor, the memory and `MaxCpuPercent` it was measured with. A score of another processor is not
sent. A failed measurement is tried again after an hour. Every job records the single-thread score of its start (`speed_single`, [25 §1](25%20-%20Runs%20and%20Results.md#1-what-every-job-records-d126)).

### 3.3 Long-poll (D39)
A plain 15 s poll makes a job wait 7.5 s on average (15 s at worst) before it starts, and every node stage of a
workflow ([18](18%20-%20Workflows%20and%20Artifacts.md)) waits again. So a node with room long-polls from phase 1 (Q7):

1. **When:** the tray sends `POST node/heartbeat?wait=<maxWaitSeconds>` while it has room for another job (state
   `Idle`). A node whose budget is full does not long-poll: it keeps the 5 s rhythm, and its progress posts carry cancels.
2. **The server answers at once** when there is something to say: a claimable job or workflow step, a cancel, a higher
   `keyListSerial`, `accessSerial` or `eventSerial`, a new `minimumVersion`. Otherwise it answers when `wait` runs out,
   and the tray calls again at once. The node then claims as usual; if several nodes wake for one job, `SKIP LOCKED`
   lets exactly one win (§4.3).
3. **Wake-up:** `DiGi.Node.WebAPI` keeps an in-process signal per node. Inserting a job, or a workflow step becoming
   claimable, signals every held heartbeat of a node that could claim it: the creator's own nodes and the shared nodes
   that accept the creator's jobs (the best-ranked one first, §3.4). One process hosts the extension today; if it ever runs as several, the signal moves
   to PostgreSQL `LISTEN/NOTIFY`.
4. **Hold length:** the server sends `maxWaitSeconds`, **10 s by default**. The owner chose 10 s over 25 s
   (2026-12-17): job start is about 1 s either way, and 10 s stays well under the idle drop of home routers and mobile
   hotspots (about 30 s) and makes a dead node turn Unavailable sooner, for about 6 heartbeats a minute per idle node
   instead of 2.4 (about 10 UPDATE/s at 100 nodes, still negligible). The ceiling is 60 s, below Cloudflare's 100 s
   origin limit and nginx's 60 s `proxy_read_timeout` (D33, [16 §8.7](16%20-%20Interruptions%20and%20Slow%20Networks.md#87-the-proxies-cloudflare-free-plan-and-nginx)).
   `maxWaitSeconds = 0` turns long-poll off for every node without a release.
5. **Seen while held:** a heartbeat updates `last_seen_at` when it arrives, and a node with a heartbeat held open counts
   as seen (the status rule above adds the wait).
6. **Fresh state:** when the tray's local state changes (paused, settings, a job finished, the specification), it
   cancels the held request and sends a new heartbeat at once, so the server never acts on stale state for 10 s.

### 3.4 Head start for the best-ranked machine (D57)
Machines ask for jobs, so without a rule the first one to answer takes a job that several could run, even a slow laptop
or a colleague's shared PC while a faster own machine is idle.

1. **When:** a job with the target `OwnNodes` or `AnyAccessibleNode` becomes claimable for the first time (created, or
   created by a workflow step with **one** job). A `map` step with several jobs gets none: its jobs should spread over
   every machine at once. Neither does a job that returns to `Queued` after an interruption or a hand-back.
2. **Who:** the server takes the machines that could claim the job **right now** (status Available, every condition of the
   claim including the free budget, from the same SQL fragment, in the
   transaction that inserts the job) and orders them by the server's ranking, own before shared, a machine without a score yet last among equals ([10 §4.1](10%20-%20Web%20UI.md#41-the-ai-assistant-stage-1-tools-and-stage-3-scripts)).
   The creator's **default machine** (D58) comes before all others if it is among them, even when it is slower or below the
   script's recommendations. The first one is stored on the job as `preferred_node_id`, with `preferred_until` = now + **3 s** (a server constant).
   With no such machine both stay `NULL`, and the first machine to become free takes the job.
3. **Effect:** the server wakes the preferred machine at once and the others when the head start ends. Until then the
   claim, and `jobAvailable`, skip the job for every other machine ([05 §4](05%20-%20Database.md#4-claim-sql-shape)).
4. **Cost:** none when the preferred machine answers (about 1 s, as before). If it does not (it just went offline, or
   took another job), the job starts up to 3 s later. The wake-up after 3 s is in memory; if a server restart
   loses it, the next heartbeat finds the job, within 10 s (15 s with long-poll off).

### 3.5 Live load (D108)
The machine list shows how busy each machine is right now, as a bar from 0 to 100 % ([10 §2.1](10%20-%20Web%20UI.md#21-machines-brief-f2)).

- **What it measures:** the processor use of the **whole machine**, all programs together, not only DiGi jobs. 100 % means
  every thread is busy. The tray reads `GetSystemTimes` (no administrator rights) and sends the average since its last
  report, over at least 5 s, as a whole number `cpuPercent`. A value it cannot read is `null`.
- **When it is sent:** with every heartbeat and, because they replace heartbeats on a full node, with the progress posts. A
  changed load alone never cancels a held long-poll (§3.3 point 6), so the value is at most about 10 s old while
  the machine is connected (5 s on a full node, 15 s with long-poll off).
- **Level:** the server derives `NodeLoadLevel` in `Query.NodeLoadLevel` and sends it with the number, so no client has its
  own limits ([20 §2](20%20-%20Android%20App%20%28Future%29.md#2-rules-the-current-work-follows), A2):

| `NodeLoadLevel` | Processor use | Colour |
|---|---|---|
| `Undefined = 0` | No current value | Empty bar, "—" |
| `Low = 1` | below 60 % | green |
| `Elevated = 2` | 60 % to below 85 % | amber |
| `High = 3` | 85 % and more | red |

- **No old value is shown as current:** the answer holds no load while the status is Pending, Checking connection,
  Unavailable or "connection delayed". Each report replaces the stored value, also with `null`, and there is no history.
- **Display only:** the load decides neither a claim nor the ranking. Those use the reservations and the free memory (§4), because a
  processor busy for ten seconds says nothing about the next hours.
- **Who sees it:** the owners and, through `node.read` and the Assistant, their own AI models. Members of a shared machine do not, because the load tells when somebody
  uses the PC ([15 §7](15%20-%20Shared%20Nodes.md#7-who-sees-what)).
- **Memory:** the details panel also shows the memory in use, derived from `availableMemoryMiB` and the specification's `memoryMiB`.
- Facts: the level at 0, 59, 60, 84, 85 and 100 %; a value outside 0–100 is stored as `null`; no load in the answer for each status
  above; a member's answer holds no load.

## 4. Jobs (node-facing)
| Route | Purpose | Notes |
|---|---|---|
| `POST node/jobs/claim` | Claim the next job for this node | Returns 204 when there is none or none fits the node's free budget. Several jobs per node, as the budget allows ([06 §3.2](06%20-%20Script%20Execution%20and%20Packages.md#32-machine-budget-and-concurrent-jobs)); the tray claims again while it has room |
| `POST node/jobs/{id}/start` | Worker started (after the package was verified) | `claimed → running` |
| `POST node/jobs/{id}/progress` | `{ claimId, seq, current, total, message, logLines[], checkpointJson?, checkpointSeq?, cpuPercent?, availableMemoryMiB? }` | At most 1 per 2 s, and `logLines` ≤ 20 lines × 500 characters. **Response `{ cancel: bool, reason, leaseSeconds, jobToken? }`.** Renews the lease. The tray also sends one every 20 s with no new data, as the renewal. An older `seq` or `checkpointSeq` is ignored ([16 §4](16%20-%20Interruptions%20and%20Slow%20Networks.md#4-checkpoints)) |
| `POST node/jobs/{id}/complete` | `{ claimId, resultJson, activity, measures }` | ≤ 1 MiB (413 above). Larger outputs are artifacts (a step's declared outputs), uploaded before the `complete`. Accepted from **any** claim of the job while it is not terminal, and for 7 days after it `Expired` ("finished late"); a repeat answers 200 ([16 §6.1](16%20-%20Interruptions%20and%20Slow%20Networks.md#61-local-journal-and-outbox)) |
| `POST node/jobs/{id}/fail` | `{ claimId, errorType, message, details, activity, measures }` | Message ≤ 4 KB. No stack traces from user packages, to avoid echoing secrets from a script |
| `POST node/jobs/{id}/canceled` | `{ claimId, reason?, activity }`: acknowledge a cancellation, or report one made in the tray (`reason: AtMachine`). `activity` (also on `complete` and `fail`) is the broker's summary of what the job read and wrote, per route group, with counts, bytes and refusals ([17 §4.2](17%20-%20User%20Information%20and%20Notifications.md#42-what-this-job-did-job-details)) | `CancelRequested → Canceled`, or `→ Queued` when the reason is `HandedBack` (D54) |
| `POST node/jobs/{id}/deliver` | `{ claimId }` | Only the node that made that claim, with its session token. Answers `{ deliveryToken, expiresIn: 900 }`, which uploads the declared outputs of a step that finished after its lease had ended (§4.2, [16 §6.1](16%20-%20Interruptions%20and%20Slow%20Networks.md#61-local-journal-and-outbox)) |
| `POST node/jobs/{id}/abandon` | `{ claimId, reason, workerAlive }` | The node hands the job back (shutdown, sleep, exit, update): `→ Interrupted` at once, so nobody waits for the lease ([16 §6.3](16%20-%20Interruptions%20and%20Slow%20Networks.md#63-shutdown-sleep-and-exit-e2-e3-e5)). With `workerAlive: false` a job that may not run again ends `Expired` at once ([16 §3](16%20-%20Interruptions%20and%20Slow%20Networks.md#3-job-states-with-interruptions)). With reason `HandedBack`: `→ Queued`, or 409 when the package is not idempotent ([15 §5.1](15%20-%20Shared%20Nodes.md#51-hand-back)) |
| `POST node/jobs/{id}/resume` | `{ claimId, workerAlive }` | Only the node that held the job, while no other node has claimed it, up to `resumeLimitSeconds` (24 h) after the interruption (D59). Answers a new lease and job token; with `workerAlive: false` also a new `claimId` and the checkpoint, and counts an attempt. For a package that is not idempotent, `workerAlive: false` ends the job `Expired` at once, because it may never be run twice; the page then offers **Run again**. 409 when the job went elsewhere, was cancelled, or the limit passed ([16 §3](16%20-%20Interruptions%20and%20Slow%20Networks.md#3-job-states-with-interruptions)) |
| `GET node/events?after=` | Events about this machine, as the tray may show them | No other machine's events, no job input or result ([17 §7.3](17%20-%20User%20Information%20and%20Notifications.md#73-delivery)) |
| `GET node/models/requests?wait=`, `POST node/models/requests/{id}/chunks` (track M) | The tray fetches a model call of its own account and returns the answer, only while its setting `OfferModel` is on | Held in memory only; one at a time; 4 MiB and 10 minutes. Fields, order and repeats: [23 §5.1](23%20-%20Own%20AI%20Models.md#51-the-chunk-protocol-d119) |
| `GET node/access` | The node's owners and members (`accessId`, `acceptedAt`, role, masked e-mail) and grant options | For the tray's window and its approval prompt ([15 §3.1](15%20-%20Shared%20Nodes.md#31-consent-at-the-machine)). An account that waits for approval comes with its full address |
| `PUT node/access/approved` | `{ consent, challenge, signature }`; `consent` is a JSON string `{ acceptSharedJobs, approved: [ { accessId, acceptedAt } ] }` with the whole local list | Signed with the node key (§2.6). Sent when the list, the setting or the grants change, and when a heartbeat answers `consentRequested`. An entry whose `acceptedAt` is not the grant's current one is ignored |
| `GET node/packages/{sha256}` | Download a package ZIP | Only packages referenced by a job this node holds a lease on (404 otherwise). Immutable: `Cache-Control: private, immutable`, `ETag` = the hash, `Accept-Ranges: bytes`, so an interrupted download continues ([16 §8.4](16%20-%20Interruptions%20and%20Slow%20Networks.md#84-packages-on-a-slow-link)) |
| `GET node/packages/{sha256}/manifest` | Signed manifest | Verified before the ZIP is used ([06 §2](06%20-%20Script%20Execution%20and%20Packages.md#2-the-package)) |

`complete`, `fail`, `canceled` and `abandon` also carry `measures`: what the job really used ([25 §1](25%20-%20Runs%20and%20Results.md#1-what-every-job-records-d126), D126). A missing or unreadable value is stored as `NULL` and never refuses the call.

### 4.1 Claim response
```json
{ "JobId": "5b0c…", "ClaimId": "e91d…", "LeaseSeconds": 120, "ResumeWindowSeconds": 600, "ResumeLimitSeconds": 86400,
  "JobOwner": { "IsNodeOwner": false, "MaskedEmail": "a…@…pl", "AccessId": "c210…", "AcceptedAt": "2026-12-16T09:12:00Z" },
  "CheckpointJson": null, "CheckpointSeq": 0, "Attempt": 1,
  "Package": { "Sha256": "9f2e…", "ManifestSha256": "41aa…", "Trust": 1, "EntryPoint": "DiGi.Node.Packages.Solar.SolveTask" },
  "InputJson": "{ \"countyIds\": [1201], \"radii\": [0,50,100] }",
  "Capabilities": ["gis.read"],
  "JobToken": "digi_job_…", "JobTokenExpiresAt": "2026-12-16T14:05:00Z",
  "Execution": { "Idempotent": true, "MaxAttempts": 5, "Checkpoints": false },
  "Limits": { "WallClockMinutes": 720, "MemoryMiB": 16384, "MaxCpuPercent": 75 },
  "Reservation": { "Threads": 16, "MemoryMiB": 16384, "DiskGiB": 2, "Processes": 1 } }
```

### 4.2 The job token
- `digi_job_` + 32 random bytes, hash stored on the job row. It is valid **only** while the job is `Claimed` or
  `Running`, its lease is alive, and the job owner still has active access to the claiming node
  ([15 §8](15%20-%20Shared%20Nodes.md#8-trust-what-a-member-accepts)). Lifetime is 15 minutes, renewed by the progress
  response.
  An interruption clears it; a resume issues a new one ([16 §7](16%20-%20Interruptions%20and%20Slow%20Networks.md#7-lease-renewal-and-the-worker-during-an-outage-e6e9)).
- It authenticates the broker's calls to data routes **as the job owner**, limited to the routes of the job's
  capabilities. DiGi.GIS.WebAPI validates it through an `IJobTokenValidator`, which mirrors `IAccessTokenValidator`:
  it lives in DiGi.WebAPI so that GIS never references DiGi.Node, and resolves to `(userId, email, capabilities)`. It is built with
  the broker (D5): until then no data route accepts a job token, only the artifact routes of DiGi.Node.WebAPI do.
- Why not the node's session token: a session token can claim jobs; a job token cannot. Why not the user's session: nodes
  run unattended for hours. The token is the "act as the user, never more" rule (`Coding - AI Assistant.md` §1) applied
  to one job. On a shared node it acts as the **job owner** (the member), never as the node owner.
- **The delivery token** (D20, D158) uploads the outputs of a finished job, whether its lease is alive or gone. `POST node/jobs/{id}/deliver`
  is called by the tray with its **node session**, never with a user's session, so it works the same on a shared machine.
  The token is `digi_job_` + 32 random bytes of its own, its hash on the job row, bound to the claim that asked, valid 15 minutes, and a
  new one replaces the old. It acts as the job's creator and does one thing: it uploads and commits the output artifacts that the package's manifest
  declares, for that claim. It reads nothing, starts nothing and reports nothing; the `complete` that follows is sent with the node session. It is refused
  when a `complete` of that claim would be refused, and when the creator has no active access to the node any more.

### 4.3 Lease, interruption and retry
Claim follows `Coding - PostgreSQL Distributed Queue Processing.md`: `FOR UPDATE SKIP LOCKED`, `claimed_at`,
`attempts + 1`, ordered `(claimed_at NULLS FIRST, created_at)`, through the node's access rows
([05 §4](05%20-%20Database.md#4-claim-sql-shape)). The lease (120 s) is renewed every 20 s and by every progress post.
A node that goes silent loses the lease, and the job becomes **`Interrupted`**, not `Expired`: for the resume window
(10 minutes) only the same node can take it back, with its live worker or from the last checkpoint. After the window
the job returns to `Queued` if its package is idempotent and attempts are left, and its own node can still take it back
until another one claims it. Otherwise (default `maxAttempts` 1 for a package that is not idempotent: **a user job is
still never re-run silently**) it waits for its node alone, and ends `Expired` after 24 hours (D59). The full rules,
the outbox and the node side are in [16](16%20-%20Interruptions%20and%20Slow%20Networks.md). Owner check: node
transitions are accepted only with the job's current `claimId` from the node that holds it, 409 otherwise; `resume` and
`complete` have the wider rules of [16 §3](16%20-%20Interruptions%20and%20Slow%20Networks.md#3-job-states-with-interruptions).

## 5. Cancellation
| From | Path | Latency |
|---|---|---|
| Web | `POST node/user/jobs/{id}/cancel` → `cancel_requested`. The node sees `cancel: true` on its next progress response | ≤ 5 s |
| Queued or `Interrupted` job, web | Same route → straight to `Canceled` (no node involved). A node that comes back gets 409 on `resume` | immediate |
| Node owner, web, a member's job on their machine | `POST node/user/nodes/{nodeId}/jobs/{id}/cancel` → as above, reason `NodeOwner` ([15 §7](15%20-%20Shared%20Nodes.md#7-who-sees-what)) | ≤ 5 s |
| Node owner, web, **Hand back** (D54) | `POST node/user/nodes/{nodeId}/jobs/{id}/handback` → `CancelRequested` with reason `HandedBack`. The node sees `cancel: true, reason: HandedBack`, stops the worker, sends its newest checkpoint with a last `progress`, and posts `canceled`: the job becomes `Queued`, not `Canceled` ([15 §5.1](15%20-%20Shared%20Nodes.md#51-hand-back)) | ≤ 5 s, plus the grace period |
| Tray, **Hand back** | The worker gets `cancel` on stdin → a last `progress` with the newest checkpoint → `abandon { reason: HandedBack, workerAlive: false }` → `Queued` | immediate |
| Tray | Cancel button (any job on the machine, also a member's) → the worker gets `cancel` on stdin → the tray posts `canceled` with reason `AtMachine`, because the person at the machine need not be an owner. A member sees "Cancelled at the machine" | immediate |
| Machine deleted | Revocation → 401 → three refused sessions within about 3 s → the tray kills the worker (§2.3) | ≤ 5 s after the first 401. The next request comes at once from a machine with room, whose held heartbeat the removal ends, and within 5 s from a full one |

In the worker, `cancel` trips the `CancellationToken` passed to the entry point. After a **10 s grace period** the tray
kills the job object, whatever the code does. Only "Stop now" skips the grace period (§5.1). Only a requested cancellation ends as `canceled`: a timeout or a crash
ends as `failed`, with the reason. This matches the `CancelableBackgroundTask` rule in `Coding - Background Tasks.md` §1.

### 5.1 Stop now (D93)
Withdrawing a package and the kill switch let running jobs finish, which is right for an old version but not for a harmful one. The operator therefore has
a separate **Stop now**:

| Action | New and queued jobs | Running jobs |
|---|---|---|
| Withdraw a package | No new ones; queued ones are cancelled | Finish |
| **Stop now, one package** | The same; the package is withdrawn as well | Stopped on every machine that is online, ≤ 5 s |
| Kill switch (D36) | Nothing is handed out; queued jobs wait | Finish |
| **Stop now, everything** | As the kill switch; queued jobs wait | Stopped on every machine that is online, ≤ 5 s, and running server steps too |

- **The server ends the jobs first.** `Claimed`, `Running`, `CancelRequested` and `Interrupted` jobs become `Canceled` with reason `StoppedByOperator` in one
  step, not through `CancelRequested`, so a result that arrives a second later is refused (409). A workflow that has such a job, or still needs the stopped
  package, is cancelled as a whole.
- **Then the machines stop the work.** A held heartbeat is answered at once. The next heartbeat or progress of a machine that still lists such a job gets its
  cancel with `reason: StoppedByOperator`, and the tray ends the worker **without the 10 s grace period**: a harmful script must not get that time.
- **A machine that is offline** cannot be reached. Its script runs on inside the sandbox, without network, and is stopped when the machine reconnects. Its
  result is refused.
- **Everything stopped** is stored in the database (`node.service_stop`), so it survives a restart of the server. Node features are on only when `Enabled` in
  `Node.json` is `true` **and** no stop is active. Heartbeats are answered as with the kill switch, with the cancels. The operator ends the stop with a route of its own.
- Results that were stored earlier stay. The operator decides what to do with them.

Facts: a running canary job ends within 5 s without a grace period; its `complete` is refused; the jobs of other packages run on; a stop of everything survives a
restart and is lifted only by its route; a machine that was offline stops the worker at its first contact.

**Built (server side, DiGi.Node#5):** `StopNodeServiceAsync`, `StopNodePackageAsync` and `ResumeNodeServiceAsync`; a stopped job ends `Canceled` with `StoppedByOperator`, and a later `complete`
of its claim is refused. The routes are DiGi.Node#6. The workflows hit by a stop end with it (`StopNodeWorkflowsAsync`, DiGi.Node#10).

### 5.2 Stopping one account (D104)
A new password ends the sessions and access tokens of an account (issue 1.18), but not its machines, which have keys of their own. **Disconnect all machines of this account** closes that gap:

- Its waiting and running jobs and workflows become `Canceled` with reason `StoppedByOperator`, and the machines stop the work as in §5.1.
- Its machines are removed as in §2.3: their sessions end at once, and each must be paired again. A machine that has another owner (later, D53) only loses this account as an owner.
- Nothing else is deleted: results, scripts, job history and settings stay. The account gets one Security event with the number of machines and jobs.
- It works for the operator's own account too, for the case that this is the stolen one.

**To stop an account:** first set a new password in the GIS tray, with the access tokens ended, and then disconnect its machines. In the other order, somebody who is still signed
in could pair a machine again. A running host sees the new password within 60 s, so the tray page offers the second step after that time.

**Later, before a third account:** one switch **"Block account"** does both and refuses every sign-in and pairing until the operator lifts it ([12](12%20-%20Roadmap.md#later-block-an-account-d104)).

Facts: a running job of the account ends within 5 s and one of another account runs on; a machine of the account gets 401 at its next request; results and scripts are
still there; after a new password an old session can pair nothing.

## 6. User-facing routes (session JWT; some read routes also accept a token)
These are called by the `DiGi.User.WebAPI.UI` relay ([10](10%20-%20Web%20UI.md)) and by the AI Assistant's tools with the
user's own session ([10 §4](10%20-%20Web%20UI.md#4-ai-models-choosing-and-using-machines)). A node session token or a
job token is refused on all of them. A personal access token is refused too, **except** on the read routes marked
**`node.read`** below, which opt in for that one scope, so that an external AI model can see the user's machines, their
specifications and fit (`Coding - WebAPI Access Tokens.md` §3: opt in per route, read routes by default). Running a
job or a workflow with a token is a separate scope, `node.run`, which includes `node.read` and follows the user's AI permissions
(§6.1, [19](19%20-%20AI%20Permissions.md), D61); it is not opted in before phase 3.

Every route with an id checks that the thing belongs to the caller (the creator of a job, the recipient of an event, the invited account of a
grant, an owner of a machine) and answers 404 otherwise.

These routes are complete without the relay: everything a user can do is possible with a `Bearer` session alone, so another
client, such as a later Android app, can use them ([20 §2](20%20-%20Android%20App%20%28Future%29.md#2-rules-the-current-work-follows), D63).

| Route | Purpose |
|---|---|
| `GET node/user/nodes` | **`node.read`**. The caller's machines, with derived status and, for an owner, the live load (§3.5), and the machines shared with the caller (fields limited by [15 §7](15%20-%20Shared%20Nodes.md#7-who-sees-what)). Each row carries `RunningJobCount` (claimed, running or being cancelled; an interrupted job is not counted) and `ReservedThreads`, `ReservedMemoryMiB`, the part of the budget those jobs hold ([06 §3.2](06%20-%20Script%20Execution%20and%20Packages.md#32-machine-budget-and-concurrent-jobs)), for owners and members alike |
| `GET node/user/models`, `POST node/user/models/{nodeId}/complete` (track M) | Session only. The caller's machines that offer a model for the assistants, and one call of such a model ([23 §5](23%20-%20Own%20AI%20Models.md#5-a-model-on-the-users-own-computer), D109) |
| `DELETE node/user/nodes?id=` | Remove a machine (§2.3). Any owner, fresh session |
| `POST node/user/nodes/{id}/default` | `{ isDefault }`: make this the caller's default machine, or stop (D58). Any account with active access to the machine, for itself only; setting one clears the previous one in the same transaction |
| `POST node/user/nodes/{id}/dispute/clear` `{}` | Clear the dispute mark of the machine ([07 §6](07%20-%20Security.md#6-result-integrity)). Any owner, fresh session. 200 also without a mark; 409 `Conflict` for the third mark within 30 days, which only the operator clears |
| `GET node/user/nodes/{id}/access` | Owners, members and invitations of a machine. Owners only. This and the six access and invitation routes below come with sharing, later (D103, [12](12%20-%20Roadmap.md#later-shared-machines-d103)) |
| `POST node/user/nodes/{id}/access` | `{ email, role, allowUserPackages, maxJobMinutes }`: invite a member or a co-owner (`role`: `Member` or `Owner`, D53). Owners only. Always 202, whether or not the address has an account ([15 §3](15%20-%20Shared%20Nodes.md#3-granting-access)) |
| `POST node/user/nodes/{id}/access/{accessId}/update` | Change a member's options, or its `role` (promote to co-owner, demote an owner; a fresh session; never the last owner). Owners only |
| `POST node/user/nodes/{id}/access/{accessId}/revoke` | Remove a member or another owner (an owner; removing an owner needs a fresh session), or leave (the account itself). Refused for the last owner |
| `GET node/user/access/invitations` | Invitations to the caller |
| `POST node/user/access/{accessId}/accept` | `{ allowWrite }`. Only the invited account itself (404 otherwise, also for an owner of the machine). Fresh session, as for pairing approval. Accepting an `Owner` invitation (and promoting a member) checks the 5-owner cap under the node-row lock, like revoke and demote (D53) |
| `POST node/user/access/{accessId}/decline` | Only the invited account itself (404 otherwise) |
| `GET node/user/nodes/{id}/jobs` | The node owner's view of every job on the machine: metadata only, no input, result or log ([15 §7](15%20-%20Shared%20Nodes.md#7-who-sees-what)) |
| `POST node/user/nodes/{nodeId}/jobs/{id}/cancel` | The node owner cancels any job on the machine (§5) |
| `POST node/user/nodes/{nodeId}/jobs/{id}/handback` | The node owner returns a `Claimed` or `Running` job to the queue ([15 §5.1](15%20-%20Shared%20Nodes.md#51-hand-back)). 409 when the package is not idempotent or the job is in another state |
| `GET node/user/pairings?userCode=` | Session only. The waiting pairing request for the approval page: machine name, OS, country (§2.1 rule 2). 404 for an unknown or expired code; failed lookups are limited (§8) |
| `POST node/user/pairings/approve` | `{ userCode, name?, replaceNodeId? }`. Approve a pairing code; `replaceNodeId` is the machine the user chose to replace (§2.2). Fresh session |
| `GET node/user/packages` | **`node.read`**. Runnable packages: system ones, plus the user's own (stage 2), with their parameter schema and requirements |
| `GET node/user/packages/{id}/fit` | **`node.read`**. For one package, every machine the caller can use with a fit verdict: `NodeFit` (`Undefined = 0`, `Fits = 1`, `BelowRecommended = 2`, `DoesNotFit = 3`) and the reasons ("needs 16 GB memory, has 8 GB"). Computed on the server by `Query.NodeFitResult` ([06 §2.1](06%20-%20Script%20Execution%20and%20Packages.md#21-requirements)), so neither the browser nor a model re-implements it. Ordered by the server's ranking ([10 §4.1](10%20-%20Web%20UI.md#41-the-ai-assistant-stage-1-tools-and-stage-3-scripts)) |
| `GET node/user/nodes/{id}/fit` | **`node.read`**. For one machine, every runnable package with its verdict: the machine's "Can run" list ([10 §2.1](10%20-%20Web%20UI.md#21-machines-brief-f2)) |
| `POST node/user/jobs` | **`node.run`** (phase 3). `{ packageId, target, nodeId?, inputJson, requestId }`. `target` is `NodeJobTarget` ([15 §4](15%20-%20Shared%20Nodes.md#4-running-a-job-on-a-shared-node)); `OwnNodes` means "any of my available machines paired more than 24 h ago", and `AnyAccessibleNode` adds machines shared with the caller, whose grant must be older than 24 h too ([07](07%20-%20Security.md) T3). The body has no field for who asks: the server derives it from the credential ([19 §7](19%20-%20AI%20Permissions.md#7-protocol-storage-and-code)). A package with `files.read.user-picked` is refused with 400 unless the caller owns every machine the job could go to ([07 §3](07%20-%20Security.md#3-trust-levels-and-capabilities)). A repeated `requestId` returns the job it already created ([16 §8.6](16%20-%20Interruptions%20and%20Slow%20Networks.md#86-the-web-page-on-a-slow-link)) |
| `GET node/user/events/summary` | Session only. `{ unread, pinned, poll }` for the bell: the count of unread Warning, Decision and Security events, whether a Decision or Security event is among them, and whether the page should keep polling (D62, [10 §2.5](10%20-%20Web%20UI.md#25-activity-and-notifications)) |
| `GET node/user/events?after=&take=&nodeId=&jobId=&category=&before=` | **`node.read`**, without Security events (§6.1). `take` at most 200 (50 by default). The caller's activity feed, newest first ([17](17%20-%20User%20Information%20and%20Notifications.md)). The answer carries `Cursor`, to ask for newer events with `after`, and `OlderCursor`, to ask for older ones with `before`; it is null on the last page. `OlderCursor` is opaque (serial and event id, because events of one transaction share their time) and is passed back as it came, with the same filters; 400 for any other text |
| `POST node/user/events/read` | `{ ids[] }` or `{ upTo }`: mark the caller's own events as read; other ids are ignored. A decision stays in the banner until it is resolved |
| `GET node/user/notifications/preferences`, `POST node/user/notifications/preferences` | Where each category also goes; security cannot be muted ([17 §6](17%20-%20User%20Information%20and%20Notifications.md#6-preferences)) |
| `POST node/user/jobs/{id}/rerun` | "Run again" for an `Expired`, `Failed` or `Canceled` job: a new job with the same input and `resumeFromJobId`. If its package version is disabled, the answer is 409 with the newest one; sending that as `packageId` starts it from the beginning, without a checkpoint (D102, [06 §5.1](06%20-%20Script%20Execution%20and%20Packages.md#51-how-long-old-versions-stay-usable-d102)). `memoryLimitMiB` runs it with more memory, between the package's limit and its signed upper end, else 400; `{id}` says what can be offered in `memoryRerun` ([25 §2](25%20-%20Runs%20and%20Results.md#2-run-again-with-more-memory-d126)) |
| `POST node/user/estimates` `{ packageId?, workflow?, version?, parametersJson, target, nodeId? }` | **`node.run`**. What a run would need: amount of work, a time range from the caller's own finished jobs, the free machines counted and the expected transfer. It creates nothing; 429 over `estimates.maxPerHour` ([25 §3.2](25%20-%20Runs%20and%20Results.md#32-the-estimate)) |
| `GET node/user/jobs?state=&take=&standalone=` | **`node.read`**. Jobs with progress, without their input, checkpoint and result, which `{id}` carries. `take` at most 200 (50 by default). `standalone=true` leaves out the jobs of workflows |
| `GET node/user/jobs/{id}` | **`node.read`**. One job, with its last log lines and result |
| `POST node/user/jobs/{id}/cancel` | **`node.run`** (phase 3). Cancel |
| `DELETE node/user/jobs?id=`, `DELETE node/user/workflows?id=` | Delete an ended job or workflow with its log, result and files (phase 3, D95, [05 §5](05%20-%20Database.md#5-retention)). Session only, closed to models |
| `POST node/user/jobs/{id}/approve`, `POST node/user/jobs/{id}/deny`, and the same two under `node/user/workflows/{id}/` | Answer a model's request that waits in `AwaitingApproval` ([19 §5](19%20-%20AI%20Permissions.md#5-asking)). Session only, closed to models; `always` needs a fresh session |
| `GET node/user/settings`, `POST node/user/settings` | The caller's limits, current use and own values ([24 §6](24%20-%20Settings.md#6-storage-and-code)). Session only, closed to models; the `POST` needs a fresh session |
| `GET node/user/ai/permissions`, `POST node/user/ai/permissions`, `POST node/user/ai/pause` | The user's AI permissions ([19 §7](19%20-%20AI%20Permissions.md#7-protocol-storage-and-code)). Session only; loosening needs a fresh session |
| `GET node/releases/current` | Anonymous: version, date, size and SHA-256 of the current `Setup.exe`, from `release.json`, for the download page ([10 §7](10%20-%20Web%20UI.md#7-download-page)) |
| `GET node/releases/{fileName}`, `GET node/releases/keys` | Anonymous: the files of a release and the signed list of server keys ([09 §4](09%20-%20Installer%20and%20Updates.md#4-release-feed-where-updates-come-from)) |
| `node/user/workflows…`, `node/user/artifacts…` | Workflows and artifacts: [18 §5.6](18%20-%20Workflows%20and%20Artifacts.md#56-routes), with the routes a step's job token uses for its inputs and outputs. Which of them a token may call: §6.1 |
| `GET node/user/workflows/{id}/map?value=&after=` | The map values of a workflow's tiles ([25 §9.2](25%20-%20Runs%20and%20Results.md#92-routes), DiGi.Node#24). Session only |
| `GET node/user/setups` | **`node.read`**. The caller's saved setups, each with what differs from the last time and the last run ([25 §6](25%20-%20Runs%20and%20Results.md#6-saved-setups-d130), D130) |
| `POST node/user/setups`, `POST node/user/setups/{id}/update`, `DELETE node/user/setups?id=` | Save, change and delete a setup. Session only, closed to models. A setup is run with `setupId` of `POST node/user/jobs` or `node/user/workflows` |
| `GET node/user/results/overview?workflow=&countyId=&parameters=&version=` | How the stored results of one county part compare with what a run would calculate them from today, or 202 while the server step waits ([25 §4.3](25%20-%20Runs%20and%20Results.md#43-the-overview-and-the-update), DiGi.Node#23). Session only |
| `node/user/workflows/{id}/stop` (phase 3 and later, D129, D132) | "Stop and keep the best": [25 §9.2](25%20-%20Runs%20and%20Results.md#92-routes) |
| `POST node/user/scripts/validate` (stage 2) | Compiles and analyses C# source and answers with the diagnostics, with line and column. Stores and signs nothing |
| `POST node/user/scripts` (stage 2) | Save C# source. The server compiles, analyses and signs it, and answers with diagnostics or a package id. Shares the limit of §8 with `validate` |

### 6.1 What a token may call
**This table is the only list of the two scopes.** Other documents point here. A route that is not in it refuses every personal access token.

| Scope | Routes | Opted in |
|---|---|---|
| **`node.read`** | `GET node/user/nodes`, `GET node/user/nodes/{id}/fit`, `GET node/user/packages`, `GET node/user/packages/{id}/fit`, `GET node/user/jobs`, `GET node/user/jobs/{id}`, `GET node/user/events` | Phase 1 (1.3, 1.4) |
| **`node.read`** | `GET node/user/workflows/definitions`, `GET node/user/workflows`, `GET node/user/workflows/{id}` | With the workflow routes (1.14) |
| **`node.run`** | Every `node.read` route, and `POST node/user/jobs`, `POST node/user/jobs/{id}/cancel`, `POST node/user/workflows`, `POST node/user/workflows/{id}/cancel` | Phase 3 (3.5, 3.6) |
| **`node.read`** | `GET node/user/setups` (D130) | Phase 3 (3.10) |
| **`node.run`** | `POST node/user/estimates` (D127), `POST node/user/workflows/{id}/stop` (D132), and the field `trial` of `POST node/user/workflows` | Phase 3 (3.8), track X |

- **Every `node.run` write goes through the rules and limits of [19 §4](19%20-%20AI%20Permissions.md#4-rules),** a workflow like a job. A workflow is one request with one
  answer, and a subject has a limit of its own for running workflows (§8), because one `map` can become thousands of jobs (D115).
- **A token never gets an event of severity `Security`** (D115): the feed, and the events inside a job or a workflow, leave them out. They tell about new countries, keys and
  tokens, which helps a thief and no calculation. They need the user's session.
- **A write of a model may answer 202:** the job or the workflow waits for the user's answer ([19 §5](19%20-%20AI%20Permissions.md#5-asking)). A model is a `node.run` token, or a session with `X-DiGi-Subject: Assistant`;
  its reads are refused while the account's AI models are paused or "See" is denied.
- **Artifacts stay session only,** their download included. A token sees a job's result JSON, not its files.
- **Session only, too:** the map values, the overview of changed results, and every change of a setup (D128–D130). Changing a setup is also closed to the Assistant.

Facts: one fact calls every `node/user/...` route with a token of each scope and compares the outcome with this table, so a new route cannot open unnoticed; a token's feed
holds no Security event, and the same request with a session does.

### Operator routes (D92)
Used by the page "DiGi Node" in the GIS tray. They need the admin `key` header under the rules of [06 §7](06%20-%20Script%20Execution%20and%20Packages.md#7-building-system-packages-and-the-hintpath-trap), never a user session, a token or a node session.

| Route | Does |
|---|---|
| `GET node/admin/nodes` | Every machine: name, owners, status, version, last seen, dispute mark with its evidence |
| `GET node/admin/jobs?state=&nodeId=&take=` | Jobs and workflows: account, script, machine, state, times, error type. **No input, result, log or error message**, because a message can quote data |
| `GET node/admin/alarms` | The open alarms and those of the last 90 days ([17 §3.6](17%20-%20User%20Information%20and%20Notifications.md#36-operator-alarms-d92)) |
| `GET node/admin/settings?userId=`, `POST node/admin/settings` `{ key, userId?, value, reason }` | Reads and sets the values for everybody or for one account ([24 §6](24%20-%20Settings.md#6-storage-and-code), D122) |
| `POST node/admin/nodes/{id}/dispute/clear` `{ reason }` | Clears a dispute mark, the third one included; the owners are told |
| `GET node/admin/packages` | Every package, the withdrawn ones included: id, name, version, SHA-256, trust, owner, time of publishing, `disabled_at`, `stopped_at`, and the memory limit of the manifest; for a system package also the 95th percentile of the peak memory of its runs, over all accounts, and how many runs it is from ([25 §2](25%20-%20Runs%20and%20Results.md#2-run-again-with-more-memory-d126)). **No content, manifest, signature or source** |
| `POST node/admin/packages/{id}/disable` `{ reason }` | Withdraws a package ([05 §2](05%20-%20Database.md#nodepackage)) |
| `POST node/admin/packages/{id}/stop` `{ reason }` | Stop now, one package (§5.1) |
| `POST node/admin/stop`, `POST node/admin/resume` `{ reason }` | Stop now, everything (§5.1), and its end |
| `POST node/admin/accounts/{userId}/disconnect` `{ reason }` | Disconnects all machines of one account and ends its jobs (§5.2) |

Every action is logged with its reason. Facts: a denial per route and per cause; the job list holds none of the excluded fields.

- `nodes` lists the machines that were not removed. The evidence is the JSON the check of the server stored.
- `jobs` answers two lists, jobs and workflows, each at most `take` long. `state` is a job state number; the workflow states share the numbers, so a state
  only a job has gives no workflow.
- `packages` is the list the page takes the id of a package from: system packages and those of accounts, ordered by name and then the newest first. A stopped package has both
  times; a withdrawn one only `disabled_at`.
- `clear` and `disable` repeat with 200. Only a cleared mark tells the owners. After `disable` the running jobs finish and the waiting ones are cancelled by the
  next pass of the sweep.

## 7. Versioning and compatibility
- The tray sends `X-DiGi-Node-Version`. The server answers **426** with `minimumVersion` when the node is too old. The
  tray shows "Update required" and keeps heartbeating, so the web still sees it. The routes of a job the node already holds are
  not refused, so running work finishes. When the minimum may be raised: [09 §5.1](09%20-%20Installer%20and%20Updates.md#51-security-releases-and-forced-updates-d91) (D91).
- New response fields are additive, and the tray ignores unknown fields. A breaking change gets a new route
  (`node/v2/...`), never a silent rename. The same holds for `node/user/...` (D63).
- A package's manifest declares `runtimeApi` (the `DiGi.Node.Runtime` interface version, [06 §5](06%20-%20Script%20Execution%20and%20Packages.md#5-versions-and-library-reuse)). A node
  never claims a job whose package needs a newer runtime API than it has: the claim filters on it.

## 8. Limits (enforced in code, not by prompt)
The complete list for the routes of DiGi.Node. Another document that names one of these limits points here. **Some of them are settings:**
the Superuser can change them for everybody or for one account within a range, and the number here is the default ([24 §2](24%20-%20Settings.md#2-for-the-superuser)).
Which ones stay fixed, and why, is in [24 §5](24%20-%20Settings.md#5-what-is-not-a-setting-and-why).

A limit **per IP** counts the address `Query.ClientAddress` resolves (issue 1.22, D133), never `Connection.RemoteIpAddress` directly. Every public caller reaches the API through nginx, so that address is the same for everybody ([07](07%20-%20Security.md) T42).

| Limit | Default |
|---|---|
| Nodes per user | 10 |
| Queued + running jobs per user | 20; an unfinished workflow counts as one, its own jobs do not count (D87, [18 §5.3](18%20-%20Workflows%20and%20Artifacts.md#53-expansion-and-scheduling)) |
| Jobs created per user per hour | 60; a workflow counts as one when it is submitted (D87) |
| Workflows running per user | 5 |
| Saved setups per user | 50 (D130) |
| Estimates per user per hour | 60 (D127). One creates nothing, but counts elements in the database |
| Corrected runs in a row without the user's click | 2 ([25 §7](25%20-%20Runs%20and%20Results.md#7-explain-this-failure-d131), D131) |
| Variants of one exploration | 200 ([25 §8](25%20-%20Runs%20and%20Results.md#8-design-explorer-d132), D132) |
| Artifacts of all accounts together; free space kept on that disk | 100 GB; 50 GB or 10 %, whichever is larger (D88, [18 §4.6](18%20-%20Workflows%20and%20Artifacts.md#46-limits-for-the-whole-server-d88)) |
| Server steps running | 1 on the whole server, on at most 25 % of its processors (D88, [18 §7](18%20-%20Workflows%20and%20Artifacts.md#7-server-steps)) |
| Jobs of one mapped workflow step | 2,000 (provisional, set again from the P0 figures; D87) |
| Per AI subject (the Assistant, or one `node.run` token) | 5 active and 20 per hour by default, changeable by the user up to the account's 20 and 60 above; a workflow counts as one here too (D87), and at most 2 of them run at a time, changeable up to the account's 5 (D115); 20 waiting requests (D61) |
| Input JSON | 256 KiB (larger data travels as artifacts) |
| Upload part; unfinished uploads per account | 64 MiB; 2 GiB and 20 uploads, kept 24 h ([18 §4.2](18%20-%20Workflows%20and%20Artifacts.md#42-storage-and-transfer)) |
| Result JSON | 1 MiB |
| Log lines kept per job | 2,000 (oldest dropped) |
| Package size | 50 MiB (system), 5 MiB (user) |
| Wall clock per job | 12 h (system), 1 h (user) |
| Pairing starts per IP | 10 per hour (`POST node/pairings`) |
| Pairing starts from all addresses together | A server constant set in issue 1.3; beyond it 429 and an operator alarm ([17 §3.6](17%20-%20User%20Information%20and%20Notifications.md#36-operator-alarms-d92)) |
| Pairing approvals per account | 10 failed per hour, then a 1-hour lockout with a Security event (`pairings/approve`; [07](07%20-%20Security.md) T4) |
| Failed lookups of one pairing code | 5, then the code is invalid (`GET node/user/pairings`, `pairings/approve`) |
| Session challenges per IP; sessions per node | 30 per minute; 10 per minute and 60 per hour (`node/session…`, §2.5) |
| Validating and saving own scripts, per account (stage 2) | 30 per hour together, one at a time, 64 KB of source (`scripts/validate`, `scripts`; [06 §4.0](06%20-%20Script%20Execution%20and%20Packages.md#40-the-compile-service)) |
| Signatures for own scripts | 60 per hour per account, and 1,000 per day for all accounts (the signer, [07 §5](07%20-%20Security.md#5-signing-and-key-management)) |
| Owners per node | 5 (D53) |
| Members per node | 20 |
| Invitations per owner per day | 20 |
| Nodes shared with one account | 50 |
| Checkpoint JSON | 256 KiB, at most 1 accepted per 30 s |
| Assistant with an own model | 10 models per account, 60 messages per hour and 200 per day, 10 tests per hour, 16 tool calls per step, 2 MiB per answer (the web server; [23 §7](23%20-%20Own%20AI%20Models.md#7-cost-and-limits)) |
| Model on an own computer (track M) | One request at a time per machine, 4 MiB, 10 minutes; `chunks` posts of at most 256 KiB, 5 per second ([23 §5.1](23%20-%20Own%20AI%20Models.md#51-the-chunk-protocol-d119)) |
| Lease / renewal / resume window / resume limit | 120 s / 20 s / 600 s / 86,400 s (sent in the heartbeat and claim). The first two are server constants, the last two settings ([24 §2](24%20-%20Settings.md#2-for-the-superuser)) |
| `maxAttempts` | 1 when not idempotent; at most 5 (system) or 3 (user) |
