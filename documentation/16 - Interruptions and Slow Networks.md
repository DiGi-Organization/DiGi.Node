# 16 — Interruptions and Slow Networks

What happens when a machine is switched off during a calculation, and when the network between a node and
`api.digiproject.uk` is slow or unreliable. The first version of this design treated both as "the lease expires and the
job ends `expired`". For a 12-hour job, that loses the work. This document replaces that rule; the summaries are in
[04 §4.3](04%20-%20Node%20Protocol.md#43-lease-interruption-and-retry) and
[08 §8](08%20-%20Tray%20Application.md#8-what-happens-on-exit-sleep-shutdown-and-power-loss).

## 1. What can go wrong
| # | Event | What the node knows | What the server knows |
|---|---|---|---|
| E1 | **Power cut, hard reset, blue screen** | Nothing until it starts again | Renewals stop; the lease expires |
| E2 | Windows shutdown or restart (also a forced Windows Update restart) | `SessionEnding`, a few seconds | Whatever the node manages to post |
| E3 | Sleep or hibernate (lid closed, power plan) | `PowerModeChanged` Suspend, about 2 s; Resume later | Renewals stop; the lease expires |
| E4 | The tray crashes or is killed | Nothing (the worker dies with it: `KILL_ON_JOB_CLOSE`) | Renewals stop |
| E5 | The user exits the tray during a job | Everything | Whatever the node posts |
| E6 | Network lost for less than the lease (Wi-Fi roaming, router restart) | Requests fail | Renewals are late |
| E7 | Network lost for minutes to hours | Requests fail | The lease expires |
| E8 | **Slow link** (mobile hotspot, ADSL, a saturated uplink): low bandwidth, high latency, packet loss | Requests are slow or time out | Renewals are late, transfers long |
| E9 | The server or the proxy is down or restarting (503, 502, connection refused) | Requests fail | Nothing, it is down |
| E10 | A response is lost after the server committed the change | The request "failed" | The change happened |

E1–E5 are **interruptions** of a healthy job. They are not the job's fault. A job that crashes its own worker or
exceeds its limits is a **failure** (`Failed`), as before.

## 2. Principles
1. **An interruption is not a failure.** The job waits for its node, and moves to another node only when its package
   declares that it may be run again (§5).
2. **Detection never depends on the dead node.** The lease expires on the server. The sweep runs on every claim **and**
   on every user read of jobs, and the status shown is derived from the lease, so a job never stays "Running" on the
   web after its machine died. A 60-second timer runs the same sweep so that the user is **told** about the
   interruption even with no page open ([17 §7.2](17%20-%20User%20Information%20and%20Notifications.md#72-timely-events-need-a-timer)) ([05 §4](05%20-%20Database.md#4-claim-sql-shape)).
3. **The server is the only clock.** The node never compares its clock with a server timestamp. It works with durations
   from responses (`leaseSeconds`, `resumeWindowSeconds`) measured on a monotonic `Stopwatch`, and re-checks with the
   server after any gap (resume from sleep, reconnect).
4. **Every node-to-server transition is idempotent and claim-checked.** Each claim gets a `claimId`. A transition
   carries it, and repeating a transition that already happened answers 200 with the current state, not an error (E10).
5. **Nothing stored is lost.** A finished result goes to a durable **outbox** before it is posted (§6). A checkpoint
   records only work whose results the data routes have already stored (§4). This is the queue guideline's golden
   rule: never acknowledge before the target data is committed (`Coding - PostgreSQL Distributed Queue Processing.md` §4).
6. **Control traffic is never queued behind data traffic** (§8.1).
7. **Every local file that must survive a power cut is written atomically:** write to `<name>.tmp`,
   `FileStream.Flush(flushToDisk: true)`, then `File.Move(temporary, target, overwrite: true)`, one rename. Not `File.Replace`: it takes several steps, and a process killed between them left no file at all (measured 2026-12-22: 167 of 600 kills, against 0 with the rename). The
   reader sees the old file or the new one, never half of one. This covers `settings.json`, `identity.json`,
   `journal.json`, the outbox and every cached package file.

## 3. Job states with interruptions
`Interrupted` is a new, non-terminal status ([05 §3](05%20-%20Database.md#3-job-states) holds the full diagram):

```mermaid
stateDiagram-v2
    Running --> Interrupted: lease expired, or the node abandoned it (shutdown, sleep, exit)
    Claimed --> Interrupted: lease expired
    Interrupted --> Running: same node resumes within the window
    Interrupted --> Queued: 10 min window passed, package re-runnable, attempts left
    Queued --> Running: the same node takes it back (up to 24 h)
    Interrupted --> Expired: not re-runnable or no attempts left, after 24 h or when its worker is known to be gone
    Interrupted --> Succeeded: the node delivers its result from the outbox
    Expired --> Succeeded: a late result within 7 days
    Interrupted --> Canceled: user cancels
    Claimed --> Queued: handed back (no window)
    Running --> Queued: handed back (no window)
```

- **Resume window:** `resumeWindowSeconds`, default **600 s** (10 minutes; this and the 24-hour limit below are settings, [24 §2](24%20-%20Settings.md#2-for-the-superuser)), counted from the moment the server marked
  the job `Interrupted`. During the window only the node that held the job can take it back. That covers a reboot, a
  Wi-Fi reconnect, a short sleep and a server restart, without moving a job to a machine that has to download the
  package and start from the last checkpoint.
- **After the window the node can still take its job back** (Q32, D59), for up to `resumeLimitSeconds` = **86,400 s**
  (24 hours) after the interruption, as long as no other node has claimed it. A laptop closed for an hour then
  continues with its frozen worker. The window only decides **when others may take the job**:
  - **Re-runnable** (§5, attempts left): the job is `Queued` after 10 minutes. The first node to take it wins, its own
    included.
  - **Not re-runnable:** no other node may take it, so it stays `Interrupted` for its own node until the 24 hours end,
    and only then ends `Expired`. It ends `Expired` at once when the node reports that the worker is gone (`abandon` or
    `resume` with `workerAlive: false`), because only a live worker could continue it. The creator can cancel it and
    run it again at any time.
  - After a reconnect or a resume from sleep the tray sends `resume` **before** it claims anything, so it never claims
    its own job a second time next to the frozen worker.
- **Two ways to resume** (`POST node/jobs/{id}/resume { claimId, workerAlive }`, [04 §4](04%20-%20Node%20Protocol.md#4-jobs-node-facing)):

| `workerAlive` | When | Server | `attempts` |
|---|---|---|---|
| `true` | E3, E6, E7 within the 24 hours, if no other node has the job: the worker never stopped (it was frozen, or only the network was gone) | New lease, new job token, same `claimId`. The worker continues as if nothing happened | Unchanged |
| `false` | E1, E2, E4, E5: the process is gone | Allowed only if the package is re-runnable (§5) and `attempts < maxAttempts`. New `claimId`; the claim response carries the last checkpoint | `+ 1` |

- **Handed back by the machine's owner or at the machine** (D54): no window. The job returns to `Queued` at once, keeps
  its checkpoint, and the attempt is not counted ([15 §5.1](15%20-%20Shared%20Nodes.md#51-hand-back)).
- **A repeated resume is safe** (E10): with `workerAlive: false` the server mints a new `claimId`, and that answer can get
  lost. A repeat with the previous `claimId` from the same node, before the new claim has posted anything, answers the
  same new claim with a fresh job token and counts no second attempt (`node.job_claim` links the two).
- A resume is refused with 409 when the 24 hours have passed, another node claimed the job, the job was cancelled, the
  node lost access ([15 §9](15%20-%20Shared%20Nodes.md#9-revocation-leaving-and-deletion)) or the node was deleted. The
  tray then stops the worker, keeps any finished result in the outbox (§6) and goes idle.
- A restart-resume that counts as an attempt keeps a job that crashes its machine every time (out of memory, a driver
  fault) from looping forever: after `maxAttempts` it ends `Expired` and is logged at Error, as the queue guideline
  requires for poison rows (`Coding - PostgreSQL Distributed Queue Processing.md` §4).

The web shows `Interrupted` as **"Waiting for Laptop to reconnect (8 min)"** (for a job that is not re-runnable: "Only
Laptop can continue this job. Waiting up to 24 h", with Cancel), then "Queued (resumes from 35 %)" or
"Machine went offline" for `Expired`. An expired job has **Run again**, which creates a new job with the same input and
`resumeFromJobId`, so that it starts from the old job's last checkpoint (§4). With another package version it starts from the beginning (D102, [06 §5.1](06%20-%20Script%20Execution%20and%20Packages.md#51-how-long-old-versions-stay-usable-d102)).

## 4. Checkpoints
A checkpoint is a small JSON document from the package that says how far it got. It is stored **on the server**
(`node.job.checkpoint`), so it survives a dead disk and lets another machine continue.

```csharp
namespace DiGi.Node.Runtime.Interfaces
{
    public interface INodeJobContext
    {
        // Members of 06 §3 (InputJson, CancellationToken, Report, Log, HttpClient, ScratchDirectory) are unchanged.

        /// <summary>
        /// Gets the last checkpoint stored on the server for this job, or null when the job starts from the beginning.
        /// </summary>
        string? CheckpointJson { get; }

        /// <summary>
        /// Saves a checkpoint from which the job can continue on any machine.
        /// </summary>
        /// <param name="checkpointJson">Checkpoint JSON, at most 256 KiB.</param>
        /// <param name="cancellationToken">The cancellation token of the job.</param>
        /// <returns>
        /// True when the tray accepted the checkpoint for delivery; false when it is null, too large, or the job is ending.
        /// </returns>
        Task<bool> SaveCheckpointAsync(string? checkpointJson, CancellationToken cancellationToken = default);
    }
}
```

- Interface members stay instance members, and `CancellationToken` is last (`Coding - General.md` §1.8, §2).
  `DiGi.Node.Runtime` is not released yet, so the members belong to `runtimeApi` 1. After the first release they would
  go to `INodeJobContext2 : INodeJobContext` ([06 §5](06%20-%20Script%20Execution%20and%20Packages.md#5-versions-and-library-reuse)).
- **Semantics for a task** (`kind: task`): the package saves a checkpoint only after the writes it describes have returned success. On a resume
  it reads `CheckpointJson`, skips what is done, and repeats at most the work after the last checkpoint. That work must
  be safe to repeat, which is what `idempotent` in the manifest promises (§5).
- **Semantics for a step:** a step writes nothing until it ends, and its scratch folder and undelivered outputs do not survive a move to another
  machine. Its checkpoint must therefore be **complete in itself**: everything needed to go on, inside the 256 KiB (an iteration number, a seed, running
  sums). It never names a file in the scratch folder or an output. A step whose state does not fit declares `"checkpoints": false` and starts again; long
  work is better split with `map`, where every finished element is already stored. No step of phases 1 to 3 saves checkpoints except the canary variant of §10.
- **Delivery:** the tray keeps only the newest checkpoint and sends it with the next renewal (`POST node/jobs/{id}/progress`
  carries an optional `checkpointJson` and a monotonic `checkpointSeq`). At most one per 30 s reaches the server; one
  sent sooner is ignored, also the last one of a hand back, so a handed-back job can redo up to 30 s of work. The
  server keeps the highest `checkpointSeq` and ignores an older one that arrives late. The number belongs to the job, not to the claim: the
  claim and every `resume` answer return the stored `checkpointSeq`, and the tray counts on from there, so a restarted tray or another machine
  never starts again at 1 and gets ignored.
- **Without checkpoints** a re-run starts from the beginning. For the pilot that is acceptable: the selection `Missing` makes a
  re-run skip buildings already stored, at the cost of re-reading the references ([11 §2](11%20-%20Pilot%20-%20Solar%20Radiation.md#2-package-design)).
  A tile checkpoint (`{ "countyId": 1201, "completedTiles": [0, 1, 2] }`) is added if the P0 measurement shows that
  re-read is expensive ([11 §3](11%20-%20Pilot%20-%20Solar%20Radiation.md#3-prerequisite-refactors-outside-diginode), R5).

## 5. Which jobs may run again
The manifest gains an `execution` block, signed with the rest of the manifest:

```json
"execution": { "idempotent": true, "maxAttempts": 5, "checkpoints": true }
```

| Field | Meaning | Ceiling enforced by the server |
|---|---|---|
| `idempotent` | Running the job (or its tail after a checkpoint) twice gives the same stored state. The pilot is: it upserts on `(county_id, building_model_id, radius, solver_version)` | Default `false` |
| `maxAttempts` | Claims allowed, counting restart-resumes and re-runs on other nodes | `1` when `idempotent` is `false`; at most 5 (system) or 3 (user) |
| `checkpoints` | The package calls `SaveCheckpointAsync` | — |

- **Not idempotent:** the job is never re-run silently, as the single-user design required. It can still resume with
  its **live worker** within 24 hours (nothing is repeated). After a power cut it ends `Expired` when the machine is back
  and reports the worker gone, or after 24 hours, and the user decides
  whether to run it again.
- **Idempotent:** after the window it returns to `Queued`. Any eligible node (own or shared, by the job's target) may
  take it, and continues from the last checkpoint.
- A stage-2 user script declares `idempotent` in its header, and the user confirms it at save time, as with
  capabilities ([06 §4.1](06%20-%20Script%20Execution%20and%20Packages.md#41-what-a-user-script-looks-like-stage-2)).

## 6. The node side
### 6.1 Local journal and outbox
`DiGi.Node.Data\journal.json` (atomic, §2.7) lists the jobs the node holds (several can run at once): `jobId`, `claimId`, the
package hash, the job folder and the last renewal of each. An entry is written at claim and at every resume, and removed when
the job's final transition was accepted or the job was given up. The claim is kept in `claims\<jobId>.json`, without the job
token, so that the job can be started again. A journal that cannot be read at the moment is read again and never overwritten
meanwhile; nothing is deleted on the word of a damaged one.

`DiGi.Node.Data\outbox\<jobId>.json` holds a final transition the server has not confirmed yet: `complete` (with the result),
`fail`, `canceled` or the `abandon` of a hand back (which so survives a restart), plus the `claimId` and, for a step, the hashes of its output files, which are moved to
`DiGi.Node.Data\outbox\<jobId>\` first and deleted once the `complete` is confirmed. The worker's result is written to the outbox **before** the first `complete`
post, and before a progress request still on its way is waited for. An upload keeps its place in `outbox\<jobId>\upload.json`, so it goes on after a restart with the parts the server already has. The tray retries it with backoff (§8.2) until it gets a 200
that names the job (any other 2xx, such as the page of a captive portal, is not an answer and the entry stays), or a definitive
400/404/409/413, which it logs at Warning and keeps in `DiGi.Node.Data\outbox\rejected\` for 7 days for diagnostics (D136).

The server accepts a `complete` from any claim of the job while the job is **not terminal**: `Interrupted`, `Queued`,
or held by another node. In the last case the other node's next renewal answers `cancel: true` with reason
`CompletedElsewhere`. A repeated `complete` for a job that is already `Succeeded` through the same claim answers 200
(E10).

**Output files (D20, D158).** The job token works only while the lease is alive and changes with every progress post, so a job that
finished offline could report its result and not deliver its files. The tray therefore asks for a **delivery token** for every upload:
`POST node/jobs/{id}/deliver { claimId }`, with its session token. It is valid for 15 minutes, can be asked for again, and only
uploads the declared outputs of that claim, as the job's creator: it reads nothing, writes no shared data and cannot claim
([04 §4.2](04%20-%20Node%20Protocol.md#42-the-job-token)). Only the node that made the claim can ask for it, so no user has to be signed in, on a shared machine either. The server issues it while a `complete` of
that claim would be accepted and the job's account still has access to the node. Every output is uploaded before the
`complete` is posted, so a job never becomes `Succeeded` with a file missing.

What the tray does with the answers during an upload:

| Answer | What the tray does |
|---|---|
| No network, 5xx, 429, another unexpected status | Tries again with backoff (§8.2) for as long as it takes, and says so in the log after 10 tries |
| 401 | Asks for a new delivery token |
| 404 or 409 for the delivery token | The server takes no result of this claim any more: the entry goes to `outbox\rejected\` |
| 400, 409 or 413 for an output | Sends it again, three times at most, a refused part under the same upload, because the parts of a new one would count towards the limit too. Then the job ends `Failed` |
| 404 for an upload | The server deleted it: the output is uploaded again from its first part |
| 409 `OutputLimitExceeded` or `QuotaExceeded` | The job ends `Failed` with that reason |

- **The server may have deleted an output already sent.** It keeps the outputs of an ended job for 24 hours. When the first commit is older
  than 12 hours, the tray sends the commits again before the `complete`: the server answers 404 for what is gone, and only that is uploaded again.
- **`complete` answered with `Failed`** (`OutputMismatch`) is logged at Warning, and the files go to `outbox\rejected\`.
- **Refused outputs** are deleted before their 7 days when their disk space is needed.

**The server is short of space (D88, [18 §4.6](18%20-%20Workflows%20and%20Artifacts.md#46-limits-for-the-whole-server-d88)).** An upload answered with 503 `StorageFull` is tried again after its
`Retry-After`, and the files stay in the outbox. The tray keeps renewing the lease every 20 s during every upload, so finished work is not given to another
machine and done twice.

**A late result of an expired job is accepted for 7 days (D20).** A job may finish on Friday without a network and the PC stay off until
Monday, when a job that is not re-runnable has long been `Expired`. A `complete` for an `Expired` job within
`lateResultDays` = 7 of its end therefore moves it to `Succeeded` with `finished_late = true`; the creator is told, and the web shows
"Finished late". A workflow that has already ended is not reopened: the result is kept as that job's output, and
a new run of a `deterministic` step reuses it (memoisation). A job run again in the meantime is a job of its own and is
not affected.

`Canceled`, `Failed` and `Succeeded` through another claim still refuse a late result with 409, and so does an `Expired` job after 7 days. The tray
stops a worker it cannot report for before the server's 24-hour limit can end (§7), so only finished results arrive late, never
new work.

### 6.2 Start after an unclean stop (E1, E2, E4)
On every start, before the first claim and after the canary:
1. Deliver the outbox. A result that finished just before the power cut is posted first, so a 12-hour job is never
   re-run because its last request was lost.
2. For each job `journal.json` names: `POST node/jobs/{id}/resume { claimId, workerAlive: false }`. On 200, start a new
   worker with the returned checkpoint. On 404 or 409, clean up.
3. Delete `*.partial` files (not those in `packages\`: a package download goes on after a restart, and the cache deletes them after 7 days), `*.tmp` files below the data folder (of those in the folder itself only `journal.json.tmp`, so
   that a write of the settings or the identity is not raced), job folders that no journal names (a link inside one is
   removed, never followed), and leftover
   `DiGi.Node.Worker.*` AppContainer profiles ([15 §6](15%20-%20Shared%20Nodes.md#6-isolation-between-users-on-one-machine)).

**Limit (unattended machines):** the tray starts at Windows sign-in (`HKCU\...\Run`). After a power cut, a machine that
nobody signs in to does not come back (D56). After the resume window a re-runnable job returns to `Queued`: another
machine takes it, or, if it targets this machine only, it waits (for longer than the 24 hours too: the machine then
claims it as an ordinary queued job) and its creator is told that it cannot start
([17 §3.3](17%20-%20User%20Information%20and%20Notifications.md#33-jobs)). A job that is not re-runnable ends `Expired` after 24 hours. A task
that starts without sign-in needs the user's password or an S4U logon. A software node key is protected by the user's
DPAPI keys, which S4U cannot open; whether a TPM key opens under S4U is untested. So this is not offered (Q30).
- **Planned restarts** (Windows Update): Windows can sign the user back in and lock the screen by itself, where the
  user's sign-in options allow it ("Use my sign-in info to automatically finish setting up after an update"). The tray
  should then start as usual. Untested: the measurement in §10. It does not help after a power cut.
- **Windows automatic sign-in** is the user's own choice for unattended recovery, and DiGi Node never turns it on.
  **Risk:** anyone who can reach the PC gets into that Windows account, so it suits only a machine in a locked room.

### 6.3 Shutdown, sleep and exit (E2, E3, E5)
| Event | Tray |
|---|---|
| Shutdown or restart (`WM_QUERYENDSESSION`, then `WM_ENDSESSION`) | While a job runs, `ShutdownBlockReasonCreate("A DiGi job is running (35 %)")` names it on Windows' "apps are preventing shutdown" screen. It does not block: the tray answers the question with yes itself, because WPF would end the process at the question, also when another app then keeps Windows running (D135). On the confirmed end: `POST node/jobs/{id}/abandon { claimId, reason: Shutdown }` with a 2 s timeout, then kills the worker. After the restart, §6.2 |
| Sleep (`PowerModeChanged` Suspend) | `POST .../abandon { reason: Sleep, workerAlive: true }` with a 2 s timeout. The worker is frozen with the machine |
| The user returns with `OnlyWhenIdle` on | CPU jobs continue under the cap `InUseCpuPercent` (10 %); a `gpu` job is handed back with `abandon { reason: UserActive, workerAlive: false }` and resumes or runs again by §5 (D46) |
| On battery with `RunOnBattery` off | No new jobs. A running job goes on down to `StopOnBatteryPercent` (30 %), then `abandon { reason: OnBattery, workerAlive: false }` ([08 §5.1](08%20-%20Tray%20Application.md#51-on-battery-d94), D94) |
| Resume from sleep | `POST .../resume { workerAlive: true }` at once. On 200 the frozen worker continues. On 409 the tray kills it |
| Keeping the machine awake | While a job runs and the machine is plugged in (D94), `SetThreadExecutionState(ES_CONTINUOUS \| ES_SYSTEM_REQUIRED)` stops **idle** sleep. A closed lid or the Sleep button still sleeps. Setting `KeepAwakeWhileRunning`, default on ([08 §5](08%20-%20Tray%20Application.md#5-local-settings)) |
| Exit during a job | "A job is running. Hand it back and exit, or cancel it?" **Hand back** posts `abandon { reason: NodeExit }`: the job becomes `Interrupted`, and is resumed when the tray starts again, unless another node took it after the window (§3); a job that may not run again expires instead, and the question says so. **Cancel** ends it `Canceled`. A claim or resume still on its way starts no worker: a job canceled meanwhile is reported `Canceled` under the claim that then holds, any other is given back and stays in the journal when the server answers `Interrupted` |
| Update during a job | The update waits for the job by default ("Update when the job finishes", [09 §5](09%20-%20Installer%20and%20Updates.md#5-the-update-flow-in-the-tray)). Updating now hands the job back (`reason: Update`) and resumes after the restart |

`abandon` is a hint that saves the lease wait: the job becomes `Interrupted` at once and its window starts. If the post
never arrives, the lease expiry gets to the same state within `leaseSeconds`.

### 6.4 Credentials and pairing survive a power cut
Two existing flows lose the node's identity if power fails at the wrong moment. Both change ([04 §2](04%20-%20Node%20Protocol.md#2-pairing)):
- **Key rotation is two-phase** (D21, with the node key of D37). The tray creates the new key and writes its name to
  `identity.json` as `pendingKeyName` atomically, then calls `POST node/key/rotate`, signed by the old and by the new key
  ([04 §2.6](04%20-%20Node%20Protocol.md#26-actions-that-need-the-node-key)); the server keeps the new public key as pending and the old key valid. If the tray
  lost the pending key, it simply rotates again: the newer request replaces the pending one. The tray then opens a session with the **new** key
  and calls `POST node/key/rotate/confirm`; only then does the server drop the old key, and the tray deletes it.
  Unconfirmed, the old key stays valid for 7 days. A power cut at any point leaves the tray holding a key the server
  still accepts: before the rotate call the old one, after it both, after the confirm the new one. On start, a key
refused with 401 while `pendingKeyName` is set makes the tray try the pending key, and promote it when it works.
- **Pairing completion can be repeated.** The token endpoint may be called again with the same `deviceCode` for
  2 minutes after the first answer. It issues no secret (the answer is the `nodeId`, the key never travels), so a
  repeat answers the same. The device code is deleted at the node's first session or after the 2 minutes. Before,
  a power cut after the answer left a "Pending" node that could never connect. The node key is created and its name
  written to `identity.json` **before** the pairing request, so a power cut there only means starting the pairing again.

## 7. Lease, renewal and the worker during an outage (E6–E9)
| Parameter | Value | Why |
|---|---|---|
| `leaseSeconds` | 120 | How long a silent node keeps its job before it becomes `Interrupted` |
| Renewal | Every 20 s while a job runs: a `progress` post, a control request that never waits behind data. It is what renews; there is no route of its own | Six chances per lease: five renewals in a row can be lost before the lease ends |
| Request timeout, control | 15 s; a long-poll heartbeat gets its `wait` on top (10 s by default, D39) | A renewal that takes longer is retried, not waited on |
| Lease considered lost by the node | `leaseSeconds` after the **send time** of the last successful renewal, on the `Stopwatch` | Conservative: the server's lease can only end later |
| Worker kept alive without contact | Until the earlier of: the send time of the last successful renewal + `leaseSeconds + resumeLimitSeconds` (about 24 h), and the send time of an `abandon` + `resumeLimitSeconds` | Long enough to resume with the live worker. Both bounds fall before the server's limit can end (the server's lease ends after the renewal was sent, and the limit counts from when the `abandon` arrived), so the node never computes past the limit. Offline it cannot know that another node took the job, so it may compute in vain for a while; it cannot write, and the first finished result wins (§6.1) |

While the network is down the worker keeps computing. Its data requests go through the broker (§8.3), which **holds**
them instead of failing them. When the network returns, the tray renews; if the lease has ended in the meantime it
resumes with `workerAlive: true`, gets a new job token, and the broker sends the held requests with it. For the package
the outage was a slow request, not an error.

A job token is valid only while its claim's lease is alive ([04 §4.2](04%20-%20Node%20Protocol.md#42-the-job-token)). A
worker that has lost its lease therefore cannot write: if the job was meanwhile given to another node, the old
worker's writes fail with 401 and the tray stops it. Two nodes never write for the same job at the same time, except
for requests already in flight when the lease ended, which idempotent writes make harmless.

A machine the server refuses as removed drops its jobs and kills their workers. A node key that only cannot be opened (a TPM
that is not ready, for example) proves no removal and drops nothing.

### 7.1 After a server restart
While the server is down no node can renew, so after an outage longer than the lease every running job would look
abandoned. The first sweep would mark them all `Interrupted` and tell every creator that a machine went offline, although only
the server was away. Therefore **silence counts only from the moment the server listens** (D9, D26):
- For **`startupGraceSeconds` = 180 s** after the service starts, or after the kill switch is turned on again (D36), sweeps 1 and 2 of
  [05 §4](05%20-%20Database.md#4-claim-sql-shape) and the "went offline" events are skipped, in all three places the sweep runs.
  180 s covers the longest retry delay of a tray (60 s, §8.2) and one whole lease.
- During the grace a job keeps its stored status, also when the status is derived on read. A renewal, a progress post, a `complete` or a
  `resume { workerAlive: true }` with the current `claimId` is accepted as if the lease were alive, and renews it.
- A machine not heard from since the start shows **Checking connection** ([04 §3](04%20-%20Node%20Protocol.md#3-heartbeat-and-status)),
  not Unavailable. A machine that really died during the outage is noticed up to 3 minutes later.
- The grace is measured on the process's `Stopwatch`. Claims, new jobs and explicit `abandon` posts work normally.

## 8. Slow networks (E8)
### 8.1 Two channels
| Channel | Requests | Handler |
|---|---|---|
| **Control** | Heartbeat, renewal, claim, resume, abandon, complete, fail | Its own `SocketsHttpHandler` and connection pool, small bodies (≤ 1 MiB). Never waits behind a data transfer |
| **Data** | Package files, broker requests | A second handler with `MaxConnectionsPerServer = 4`, `AutomaticDecompression = All` (Brotli and gzip) |

A 100 MB model read on a 2 Mbit/s uplink takes minutes. On one shared pool it would delay the renewal behind it and
lose the lease of a perfectly healthy job.

### 8.2 Timeouts and retries
- **No total timeout on data transfers, a stall timeout instead:** a transfer fails when no byte arrives for 60 s, not
  after a fixed time. A 50 MB download at 1 Mbit/s (7 minutes) succeeds; a dead connection is noticed in a minute.
- **Retries:** exponential backoff with full jitter (`delay = random(0, min(60 s, 1 s × 2^attempt))`), so that 100
  nodes coming back after a server restart do not arrive in the same second. A response with `Retry-After` (429, 503)
  is obeyed.
- **What is retried:** every control request (they are idempotent and claim-checked, §2.4), GET requests, and broker
  writes to routes marked idempotent in the compiled route table (none on shared tables today, D38). Any other write
  that failed **after it was sent** is not retried: the package gets the error, because the tray cannot know whether
  the server applied it (E10).
- `nextHeartbeatSeconds` and `Retry-After` let the server slow every node down without a release ([04 §3](04%20-%20Node%20Protocol.md#3-heartbeat-and-status)).

### 8.3 The broker on a slow or broken link
This applies once the broker exists (D5). Steps use no broker; the tray's measurements below apply from phase 1.

- Requests are held, not failed, while the control channel reports the server unreachable, for as long as the worker
  is kept alive (§7). The package's `HttpClient` timeout does not apply on the tray side; the package sees a slow
  response.
- `Accept-Encoding: br, gzip` on every request, and decompression in the tray. Cloudflare already
  compresses JSON for clients, about 10 times (Q8, §8.7), so compression at the origin is an improvement for the
  server's uplink and not a pilot prerequisite.
- The tray measures throughput and round-trip time per job and reports `downKbps` and `rttMs` in the heartbeat. The
  machine row shows them. A package that moves much data states a recommended `downKbps`; a machine measured below it
  ranks lower, for the user's choice and for the head start of "any machine" jobs (D57).

### 8.4 Packages on a slow link
- Files are downloaded one by one, content-addressed ([06 §5](06%20-%20Script%20Execution%20and%20Packages.md#5-versions-and-library-reuse)),
  to `<sha256>.partial`. An interrupted download continues with an HTTP `Range` request (`If-Range` with the hash as
  the `ETag`; the route sends `Accept-Ranges: bytes`). The file is renamed into the cache only after its SHA-256 matches.
- **As built (DiGi-Organization/DiGi.Node#8):** the unit is the ZIP of a package. At most two downloads run at once, and jobs that need the same package share one. Without an
  answer the download waits for the connection; after 10 error answers in a row, or 3 packages with a wrong hash, the job fails.
- A job waits for its package with the lease renewed. Download time counts against neither the lease nor the job's
  wall clock.

### 8.5 Progress and logs on a slow link
- Progress posts are coalesced: only the newest counts are sent (at most one per 2 s, [04 §4](04%20-%20Node%20Protocol.md#4-jobs-node-facing)),
  each with a monotonic `seq`. The server ignores an older `seq` that arrives late.
- Log lines are queued in memory (at most 2,000, the server limit) and sent in batches. When the queue overflows, the
  oldest lines are dropped and one line "N log lines dropped (connection)" is inserted.

### 8.6 The web page on a slow link
- Polls never overlap: the next poll is scheduled when the previous one has finished, and each is cancelled after
  10 s with an `AbortController`.
- After two failed polls the page shows "Reconnecting…" and the time of the last update, and backs off to 30 s. It
  does not clear the list, so a slow connection never shows an empty machine list.
- Actions (Run, Cancel, Remove) disable their button until the answer arrives, so a slow response is not sent twice.
  Creating a job carries a client-generated `requestId`; a repeat with the same id returns the job it
  already created (E10), for as long as that job exists. The same id with a different script, input or target answers 409.

### 8.7 The proxies: Cloudflare (Free plan) and nginx
The request path is **client → Cloudflare → nginx (the Raspberry Pi proxy) → backend**
([02 §7](02%20-%20Current%20State.md#7-deployment-topology-coding---deployed-webapimd-5)). Every public response carries
`Server: cloudflare` and a `CF-Ray` header (measured 2026-12-17).

**Owner decision (Q8, 2026-12-17): `digiproject.uk` stays on Cloudflare's Free plan.** Its limits are part of the
design. When a node or a client fails with one of the symptoms below, check this table before the backend:

| Free-plan limit | Value | Symptom when exceeded | Design rule |
|---|---|---|---|
| Request body | **100 MB** per request | **HTTP 413** from Cloudflare (an HTML page, not JSON); the backend never sees the request | Artifact and package uploads go in **resumable parts of at most 64 MiB**; broker bodies (8 MiB) and results (1 MiB) are far below it |
| Origin response timeout | **100 s** from the request reaching the origin to the first response byte | **HTTP 524** from Cloudflare; the backend may still be working and finish unseen | **No node request may wait longer than 90 s for the first byte of its response** (a long download may go on, §8.2): long-poll ≤ 60 s (Q7), server steps run asynchronously ([18 §7](18%20-%20Workflows%20and%20Artifacts.md#7-server-steps)), compile ≤ 10 s CPU |
| Edge cache file size | 512 MB per file | Larger files are passed through uncached | A later option: cache immutable package and tool files (`Cache-Control: immutable`, addressed by hash) at the edge, under the plan's terms |
| Compression to clients | gzip and Brotli for `application/json`, on by default | — | Measured: 882 KB of Swagger JSON arrives as 93 KB; `Accept-Encoding: br, gzip` gets Brotli |
| Request rate, WAF, bot rules | the Free plan's defaults | **HTTP 429**, 403 or a challenge page instead of JSON | The tray's back-off honours `Retry-After`; a challenge page (HTML where JSON was expected) is logged as `ProxyRejected` with the `CF-Ray` id, never parsed |
| Cloudflare's own headers | A request that already carries `CF-Connecting-IP` | **HTTP 403** from Cloudflare, body `error code: 1000`; the backend never sees the request (measured 2026-12-21, [DiGi.User.WebAPI.UI#18](https://github.com/DiGi-Organization/DiGi.User.WebAPI.UI/issues/18)) | **A server-to-server call never sends a `CF-*` header.** A caller's address travels in `X-DiGi-Client-IP` (D133). Behind Cloudflare, nginx and the backend see the request with Cloudflare's own `CF-Connecting-IP` |

Values are Cloudflare's published Free-plan limits on 2026-12-17; re-check them on the plan page when a symptom
appears. Moving to a paid plan changes only the body limit (Business 200 MB, Enterprise more) and, on Enterprise, the
timeout; the rules above hold on every plan.

**Compression stops at Cloudflare unless the origin compresses too.** `DiGi.WebAPI.WindowsService` has no response
compression, so unless nginx gzips, the home uplink carries uncompressed JSON to Cloudflare. nginx should set
`gzip on; gzip_proxied any; gzip_types application/json;`, measured in P0. Artifacts are stored and served gzip
([18 §4.1](18%20-%20Workflows%20and%20Artifacts.md#41-identity-and-format)), so node data is compressed end to end
either way.

Two nginx settings decide whether large requests reach the backend, checked in P0:
- `client_max_body_size` must be at least the largest request body: **64 MiB**, one part of an artifact or package upload (broker writes take 8 MiB,
  results 1 MiB). Set it to 65 MiB for `node/` only, so that other routes keep their own limit; the Web API enforces the smaller limit of each
  node route. nginx's default is 1 MiB, which would refuse every larger part with its own 413.
- `proxy_read_timeout` (60 s by default) must exceed the long-poll wait (10 s by default, at most 60 s, D39) and the slowest single response
  of a data route. It sits under Cloudflare's 100 s: raising it above 100 s gains nothing.

## 9. Node status with an unreliable connection
[04 §3](04%20-%20Node%20Protocol.md#3-heartbeat-and-status) derives the machine status from `last_seen_at`. Two rows change:

| Status | Rule |
|---|---|
| Busy · **connection delayed** (blue, not pulsing) | The node holds a job whose lease is still alive, but its last request is older than 2 × `nextHeartbeatSeconds` |
| Unavailable · **job waiting** (red) | The node is unavailable and holds an `Interrupted` job; the row shows the time left in the window, or until the 24-hour limit for a job that only this node can continue |

## 10. Facts and gate checks
Facts follow `Coding - Automatic Tests.md`: database facts on `Node_PostgreSQL_Test.conf` as `[MediumSkippableFact]`,
anything that starts a process or waits as `[MediumFact]`. The items between semicolons below are **separate facts**, one behaviour each, so that a
failure names the rule that broke.

| Project | Fact |
|---|---|
| `DiGi.Node.xUnit` | `Query.NodeJobStatus` derives `Interrupted` from a `Running` job whose lease has ended, and `Queued` after the window or `Expired` after the limit, by `idempotent` and `attempts`. Stored enum values are pinned (`(int)NodeJobStatus.Interrupted == 5`) |
| `DiGi.Node.PostgreSQL.xUnit` | Sweep → `Interrupted`; live resume keeps `attempts`; restart resume adds one and returns the checkpoint; a repeated restart resume returns the same claim and adds none; another node's resume → 409; window end → `Queued`, or still `Interrupted` when not re-runnable; the node takes its job back from `Queued`, and gets 409 once another node claimed it; a claim and a resume at the same moment: exactly one wins; not re-runnable → `Expired` after 24 h, or at once with `workerAlive: false`; a late `complete` while `Interrupted` → `Succeeded`; a `complete` from the old claim while a new claim runs → `Succeeded` and `CompletedElsewhere` for the new claim; repeated `complete` → 200; a `complete` for an `Expired` job → `Succeeded` with `finished_late` within 7 days, 409 after them and for a `Canceled` job; after a simulated 10-minute server outage no job is `Interrupted` and no event is written, and a node that stays silent is found after the 180 s; older `checkpointSeq` ignored |
| `DiGi.Node.WebAPI.xUnit` | Status codes of `resume`, `abandon`, `deliver` (refused for a `Canceled` job, a revoked grant and another node; the token uploads only declared outputs), `rotate/confirm` and the repeated pairing token, through `ControllerActivation` |
| `DiGi.Node.UI.xUnit` | A `FaultInjectingHttpMessageHandler` (latency, bandwidth cap, dropped requests, 503, **response lost after the server committed**) drives the tray against a fake server: five lost renewals keep the lease; the broker, once built (D5), holds requests during an outage; no transition is applied twice. Atomic writes: a child process killed during `journal.json`/outbox writes leaves the old file or the new one, never a broken one |

Gate checks **before phase 2 starts**, with the canary package's long-running variant that saves checkpoints; they need no solar package. The
results are recorded in the phase-1 gate issue ([12](12%20-%20Roadmap.md), issue 1.20). The pilot repeats checks 1, 3 and 4 with a real job
([11 §6](11%20-%20Pilot%20-%20Solar%20Radiation.md#6-acceptance-criteria-pilot-done)):
1. **Hard power-off:** a Hyper-V VM running the job is turned off (`Stop-VM -TurnOff`), started again within
   5 minutes: the job resumes on it. Started after 15 minutes: the job continues on another machine from its
   checkpoint, and the results match a clean run.
2. Shutdown, sleep and resume on a laptop: the job continues after resume with the same worker, after 5 minutes and after
   one hour of sleep with no other machine available (D59).
3. Network cable out for 1 minute and for 15 minutes during a job.
4. A slow link, 1 Mbit/s with 500 ms round trip and 5 % loss, from a network emulator in front of the VM: the job
   completes, and no lease is lost while renewals are delayed.
5. The API service is restarted during a job: every node continues without losing a job.
One **measurement** is recorded with them and blocks nothing: after a Windows Update restart with nobody at the PC, whether Windows signs the
user back in, the tray starts behind the lock screen, and the job resumes (D56).

**The tray for these checks** is a trial build ([09 §7](09%20-%20Installer%20and%20Updates.md#7-uninstall)) made with `PackNode.ps1 -Trial -TrialServer <address>`: it talks to that
development server, `http://localhost:<port>/` or a private IPv4 address. A normal build always talks to the address compiled into it, and the script refuses the option for a release. In such a trial:
- The connection is not encrypted: only a test database, on a network you trust.
- The self-check still tests the real server's address, as in a release, so the computer needs the internet.
- **Connect** opens the pairing page of the real site, which does not know the code. Approve it on the development server with its command `approve`.
- Start it from Windows or a normal terminal. Started by a packaged desktop app, it inherits that app's redirected `%LOCALAPPDATA%`; a junction there cannot be read even outside the sandbox, so the
  self-check fails and the machine takes no jobs.

**The development server** is `DiGi.Node.DevelopmentServer` in the repository DiGi.Test: the real service with a database of its own. It keeps its state, so it can be ended during a job (check 5). Its README has the set-up and
the commands. For check 1 pair both machines a day ahead: a machine takes a job for any machine only 24 hours after its pairing.

**Tried on 2026-12-23** on one computer: paired with a development server, the self-check passed, and a canary job was downloaded, run and completed.

## Sources
- Microsoft Learn: *SetThreadExecutionState*, *ShutdownBlockReasonCreate*, *WM_QUERYENDSESSION*,
  *SystemEvents.PowerModeChanged*, *DeleteAppContainerProfile*, *ReplaceFile*.
- AWS Architecture Blog, *Exponential Backoff and Jitter* (full jitter).
- RFC 9110 §14 (range requests, `If-Range`); nginx `client_max_body_size` and `proxy_read_timeout` defaults.
- `Coding - PostgreSQL Distributed Queue Processing.md` §1, §3, §4 (lease, poison rows, acknowledge after store).
