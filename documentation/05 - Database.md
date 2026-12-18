# 05 — Database

Owner: `DiGi.Node.PostgreSQL`. Idempotent DDL in `Create/TableAsync_*.cs`, run lazily by the converter as
DiGi.User.PostgreSQL does. Reads go in `Query/`, writes in `Modify/` (`Coding - PostgreSQL.md` §1).

## 1. Where the tables live
**Decision (Q9, D10, 2026-12-17): a separate database `node_main`, schema `node`, owned by its own role
`digi_node`.** The role has no rights in the user database at all, so node code cannot reach password hashes or access
tokens; node load (heartbeats, claims, events) cannot slow down sign-in; and `node_main` can move to another PostgreSQL
server without a rewrite.

The connection file is `user files/Node_PostgreSQL_Main.conf`, pointing at `node_main` as `digi_node`. It is deployed
with the `DiGi.WebAPI.WindowsService` extensions and never with the tray. Facts use `Node_PostgreSQL_Test.conf` against
a test `node_main`, beside a test user database created with `DiGi.User.PostgreSQL`'s own `Create.TableAsync`, never
copied from production (`Coding - PostgreSQL.md` §6). `node.node` uses `fillfactor = 70`, so heartbeat updates stay
in place.

**The price: PostgreSQL has no foreign keys across databases**, so nothing removes an account's node data when the
account is deleted, and no transaction spans both databases. Five rules replace the cascade:

### 1.1 The account key and the user directory
- **Every account column is `user_id integer`**: `users.id`, a `SERIAL` that is never reused. An `email` column beside
  it is a copy for display and mail, refreshed by the reconciliation sweep, never a key. The tables in §2 name the
  account columns `email`, `owner_email`, `recipient_email` for readability; each is stored as the `user_id` pair
  (`user_id`, `owner_user_id`, `recipient_user_id`) plus the e-mail copy, and every filter, join and unique key in the
  SQL below uses the id.
- **`IUserDirectory`** (in `DiGi.Node`, implemented by the User extension) is DiGi.Node's only way to read accounts:
  `TryGetUserAsync(email)`, `TryGetUserAsync(userId)`, `ExistingUserIdsAsync(userIds)`. DiGi.Node never holds the
  User connection file. Both extensions run in one WindowsService process, so the boundary is the code structure and
  the two database roles, not a process boundary.
- **Operations that touch both databases tolerate a missing account.** Inviting a member checks the account exists,
  then writes the grant; if the account vanishes in between, the grant is an orphan the sweep removes. No
  cross-database transaction is attempted.

### 1.2 Deleted accounts: the reconciliation sweep
- **Daily, in `NodeSweepService`:** collect every distinct `user_id` in `node.*`, ask `IUserDirectory.ExistingUserIdsAsync`
  in batches of 1,000, and mark each missing id with `orphaned_at` (table `node.orphaned_account`).
- **After 7 days of grace** (an account restored within a week keeps its machines), the sweep deletes that id's data
  in one `node_main` transaction: revoke the nodes where it is the last active owner (keys and sessions), end its queued and running jobs `Canceled` with reason
  `AccountDeleted`, revoke its grants (as owner and as member), expire its artifact references, delete its
  notification preferences. Events addressed to it are deleted; events it caused for others stay, without the e-mail.
- **A missing id that reappears** (a restore of the user database) is unmarked.
- **Claim-time and session check:** a claim, a new session and a key rotation check the job's creator and the node's
  owner through `IUserDirectory`, cached for 5 minutes. A deleted owner's node is refused (`401`, `NodeOwnerDeleted`), and
  a deleted creator's job is skipped. The worst case is about 5 minutes of a deleted account's queued jobs still
  being claimed.

### 1.3 Backup and restore
Both databases are backed up on the same schedule. After restoring either one, run the reconciliation sweep (with
the grace period) before the API accepts traffic again: a restore can leave node data for accounts the user database
no longer has, or accounts that seem to have no machines.

## 2. Tables
### `node.node`
| Column | Type | Notes |
|---|---|---|
| `id` | `uuid` PK | Generated at pairing |
| `email` | `text NOT NULL` | The account that paired the node ("Paired by"), stored as `user_id` + e-mail copy (§1.1); no FK. It grants nothing: owners are the active `Owner` rows of `node.node_access` (D53); index |
| `public_key` | `text NOT NULL UNIQUE` | The node key's public part, SPKI Base64 (P-256). The private key never leaves the machine ([04 §2.1](04%20-%20Node%20Protocol.md#21-rules) rule 5, D37) |
| `key_kind` | `smallint NOT NULL` | `NodeKeyKind`: `Undefined = 0`, `Software = 1`, `Tpm = 2`. Shown in the Nodes tab. The tray's own report, not verified without TPM attestation, so it never grants anything ([04 §2.1](04%20-%20Node%20Protocol.md#21-rules) rule 5) |
| `key_created_at` | `timestamptz NOT NULL` | Age of the current key. Sessions of a key older than 30 days are accepted only on the rotate routes. Set to the confirm time when a rotation is confirmed |
| `pending_public_key`, `pending_key_kind` | `text NULL UNIQUE`, `smallint NULL` | A rotation's new key, until confirmed |
| `pending_since` | `timestamptz NULL` | The old key stays valid until the new one is confirmed, at most 7 days ([16 §6.4](16%20-%20Interruptions%20and%20Slow%20Networks.md#64-credentials-and-pairing-survive-a-power-cut)) |
| `machine_name` | `text NOT NULL` | `Environment.MachineName`, as reported |
| `display_name` | `text NULL` | The tray's override. `NULL` means "use `machine_name`". 1–100 characters, no control characters |
| `app_version`, `worker_version`, `runtime_api` | `text` | From the heartbeat |
| `specification` | `jsonb NULL` | `NodeSpecification` from the heartbeat, replaced when its hash changes ([04 §3.1](04%20-%20Node%20Protocol.md#31-machine-specification)). Shown in the machine list and details panel |
| `specification_hash`, `specification_at` | `text NULL`, `timestamptz NULL` | `specification_at` gives "as of 3 days ago" for an unavailable machine |
| `logical_processors`, `memory_mib`, `free_disk_gib`, `gpu_memory_mib`, `benchmark_multi_thread` | `int NULL` | Copied from `specification` for the claim's requirement filter. `gpu_memory_mib` is the largest `dedicatedMemoryMiB` among GPUs with `direct3D12`, `NULL` without one |
| `max_cpu_percent`, `on_battery` | `smallint NULL`, `boolean NULL` | From the heartbeat (settings and live power state) |
| `state` | `smallint NOT NULL DEFAULT 0` | The node's own state, `NodeState`: `Undefined = 0` (never reported), `Idle = 1`, `Busy = 2`, `Paused = 3`, `Updating = 4` |
| `busy_reason` | `smallint NOT NULL DEFAULT 0` | Why a `Busy` node claims nothing, as the tray reports it: `Undefined = 0`, `BudgetFull = 1`, `OtherWindowsUser = 2`, `LowMemory = 3`, `UserActive = 4` ([04 §3](04%20-%20Node%20Protocol.md#3-heartbeat-and-status)) |
| `accept_shared_jobs` | `boolean NOT NULL DEFAULT false` | From the heartbeat: the tray's local consent ([15 §3.1](15%20-%20Shared%20Nodes.md#31-consent-at-the-machine)). Shown to members, never set by the server |
| `down_kbps`, `rtt_ms` | `int NULL` | Measured by the tray, from the heartbeat ([16 §8.3](16%20-%20Interruptions%20and%20Slow%20Networks.md#83-the-broker-on-a-slow-or-broken-link)) |
| `last_seen_at` | `timestamptz NULL` | |
| `disputed_at`, `disputed_job_id` | `timestamptz NULL`, `uuid NULL` | Set when a server spot check disagreed with this machine's results (D38); the machine is left out of "any of my machines" and "any machine I can use" until the owner clears it |
| `last_ip_country` | `text NULL` | Coarse location only; never the IP itself (privacy) |
| `created_at`, `revoked_at` | `timestamptz` | |

### `node.node_access`
One row per account that may run jobs on a node, the owner included ([15 §2](15%20-%20Shared%20Nodes.md#2-roles)).

| Column | Type | Notes |
|---|---|---|
| `id` | `uuid` PK | |
| `node_id` | `uuid NOT NULL` | FK `node.node(id) ON DELETE CASCADE` |
| `email` | `text NOT NULL` | The account, stored as `user_id` + e-mail copy (§1.1). `UNIQUE (node_id, user_id)` |
| `role` | `smallint NOT NULL` | `NodeAccessRole`: `Undefined = 0`, `Owner = 1`, `Member = 2`. **1 to 5 active `Owner` rows per node** (co-owners, D53): every statement that revokes or demotes an owner checks, in the same transaction and under `SELECT … FOR UPDATE` on the node row, that another active owner remains; accepting an `Owner` invitation and promoting a member check the cap of 5 under the same lock |
| `allow_user_packages` | `boolean NOT NULL DEFAULT false` | Set by the owner ([15 §4](15%20-%20Shared%20Nodes.md#4-running-a-job-on-a-shared-node)) |
| `allow_write` | `boolean NOT NULL DEFAULT false` | Set by the member at acceptance. `true` for the owner row |
| `approved_at_node` | `timestamptz NULL` | When the person at the machine approved this account ([15 §3.1](15%20-%20Shared%20Nodes.md#31-consent-at-the-machine)). Written only by the node's `PUT node/access/approved`, cleared on revocation and on a new acceptance. Not needed for the pairing account |
| `is_default` | `boolean NOT NULL DEFAULT false` | This account's default machine (D58), set by the account itself. Cleared when the grant is revoked |
| `max_job_minutes` | `int NULL` | Per-member wall-clock cap; `NULL` = the package limit |
| `invited_by_email` | `text NULL` | |
| `invited_at`, `invitation_expires_at`, `accepted_at`, `revoked_at` | `timestamptz` | Active = `accepted_at IS NOT NULL AND revoked_at IS NULL` |
| `last_served_at` | `timestamptz NULL` | Set at every claim of this account's job on this node; the fairness order of §4 |

Indexes: `(email) WHERE revoked_at IS NULL` for "machines shared with me"; `(node_id) WHERE revoked_at IS NULL`;
`UNIQUE (user_id) WHERE is_default AND revoked_at IS NULL`, so an account has at most one default machine.

### `node.pairing`
`device_code_hash text PK`, `user_code text UNIQUE`, `machine_name`, `os_version`, `app_version`, `request_ip_country`,
`public_key`, `key_kind`, `expires_at`, `approved_email NULL`, `approved_name NULL`, `node_id NULL`,
`token_issued_at NULL`. A row is deleted at the node's first session, 2 minutes after `token_issued_at`, or on expiry,
so a lost token answer can be repeated
([16 §6.4](16%20-%20Interruptions%20and%20Slow%20Networks.md#64-credentials-and-pairing-survive-a-power-cut)).

### `node.node_session`
`token_hash text PK` (SHA-256 hex of the `digi_node_…` session token), `node_id uuid NOT NULL` (FK `node.node(id)
ON DELETE CASCADE`), `key_public_hash text NOT NULL` (which key signed it, so a confirmed rotation can end the old
key's sessions), `created_at`, `expires_at` (15 minutes). Index `(node_id)`. The sweep deletes expired rows every
minute; a lookup also checks `expires_at` and the node's `revoked_at` ([04 §2.5](04%20-%20Node%20Protocol.md#25-session-tokens-proof-of-possession)).

### `node.package`
| Column | Type | Notes |
|---|---|---|
| `id` | `uuid` PK | |
| `sha256` | `text NOT NULL UNIQUE` | Hash of the ZIP; the content address |
| `name`, `version` | `text NOT NULL` | `UNIQUE (name, version, owner_email) NULLS NOT DISTINCT` (`Coding - PostgreSQL.md` §2) |
| `owner_email` | `text NULL` | `NULL` for a system package; stored as `owner_user_id` + e-mail copy (§1.1) |
| `trust` | `smallint NOT NULL` | `PackageTrust`: `Undefined = 0`, `System = 1`, `User = 2` |
| `manifest` | `jsonb NOT NULL` | Entry point, capabilities, parameter schema, `runtimeApi`, `execution`, dependency hashes |
| `runtime_api` | `int NOT NULL` | Copied from the manifest, so the claim filters on a column, not on a `jsonb` cast |
| `requires_write` | `boolean NOT NULL` | Any `gis.write.*` capability; the claim checks it against `node_access.allow_write`. Always `false` today: no write capability on a shared table exists (D38) |
| `min_logical_processors`, `min_memory_mib`, `min_free_disk_gib`, `min_gpu_memory_mib`, `min_benchmark_multi_thread` | `int NULL` | `requirements.minimum` from the manifest; `NULL` = no minimum ([06 §2.1](06%20-%20Script%20Execution%20and%20Packages.md#21-requirements)) |
| `requires_gpu`, `allow_on_battery` | `boolean NOT NULL` | Defaults `false` and `true` |
| `idempotent`, `max_attempts` | `boolean NOT NULL`, `int NOT NULL` | From `execution`, after the server's ceilings ([16 §5](16%20-%20Interruptions%20and%20Slow%20Networks.md#5-which-jobs-may-run-again)) |
| `signature` | `bytea NOT NULL` | ECDSA P-256 + SHA-256 over the canonical manifest bytes, IEEE P1363 encoding (64 bytes) ([06 §2](06%20-%20Script%20Execution%20and%20Packages.md#2-the-package), D43) |
| `signature_algorithm` | `smallint NOT NULL` | `NodeSignatureAlgorithm`: `Undefined = 0`, `EcdsaP256Sha256 = 1`. Sent with the signature; the tray rejects an id it does not know (D43) |
| `content` | `bytea NULL` | The ZIP, if stored in the database (≤ 50 MiB). Otherwise `content_path` |
| `content_path` | `text NULL` | A file in the package store folder on the API server |
| `source` | `text NULL` | C# source of a user package (stage 2/3), kept for audit and re-compilation |
| `created_by` | `smallint` | `Pipeline`, `User`, `Assistant` (stage 3) |
| `created_at`, `disabled_at` | `timestamptz` | A disabled package can no longer be queued. Running jobs finish |

### `node.job`
| Column | Type | Notes |
|---|---|---|
| `id` | `uuid` PK | |
| `email` | `text NOT NULL` | Owner, stored as `user_id` + e-mail copy (§1.1). **Every user-facing query filters on the id** |
| `package_id` | `uuid NOT NULL` | FK `node.package` |
| `target` | `smallint NOT NULL` | `NodeJobTarget`: `Node = 1`, `OwnNodes = 2`, `AnyAccessibleNode = 3` ([15 §4](15%20-%20Shared%20Nodes.md#4-running-a-job-on-a-shared-node)) |
| `node_id` | `uuid NULL` | The named node when `target = Node`, otherwise `NULL` |
| `preferred_node_id`, `preferred_until` | `uuid NULL`, `timestamptz NULL` | The best-ranked free machine and the end of its 3 s head start ([04 §3.4](04%20-%20Node%20Protocol.md#34-head-start-for-the-best-ranked-machine-d57)). Set once, when the job is created; `NULL` = no head start. `CHECK ((preferred_node_id IS NULL) = (preferred_until IS NULL))`, because a head start without an end would hide the job from every other machine for good |
| `request_id` | `uuid NULL` | Client-generated; `UNIQUE (email, request_id)`, so a repeated create returns the same job ([16 §8.6](16%20-%20Interruptions%20and%20Slow%20Networks.md#86-the-web-page-on-a-slow-link)) |
| `created_by` | `smallint NOT NULL` | `NodeJobCreator`: `Undefined = 0`, `User = 1` (the page), `Assistant = 2` (confirmed in the chat card), `AccessToken = 3` (a `node.run` token, D61) |
| `allowed_node_ids` | `uuid[] NULL` | For a model's job with an "any" target: the machines the rules or the answer covered (D61). `NULL` = no restriction |
| `permission` | `jsonb NULL` | For a job a model asked for: the answer (allowed or approved) and the rule behind it ([19 §7](19%20-%20AI%20Permissions.md#7-protocol-storage-and-code)) |
| `access_token_id` | `uuid NULL` | The token that created the job, for the "Created by token" badge; never the secret |
| `resume_from_job_id` | `uuid NULL` | "Run again" of an expired job: its checkpoint is the starting point |
| `claimed_node_id` | `uuid NULL` | Who holds, or last held, the lease |
| `claim_id` | `uuid NULL` | The current claim. Every node transition is checked against it ([16 §2](16%20-%20Interruptions%20and%20Slow%20Networks.md#2-principles)) |
| `input` | `jsonb NOT NULL` | ≤ 256 KiB |
| `status` | `smallint NOT NULL` | §3 |
| `reason` | `smallint NOT NULL DEFAULT 0` | `NodeJobReason` of the last interruption or the end: `Undefined = 0`, `User = 1`, `NodeOwner = 2`, `AccessRevoked = 3`, `NodeDeleted = 4`, `LeaseExpired = 5`, `Shutdown = 6`, `Sleep = 7`, `NodeExit = 8`, `Update = 9`, `CompletedElsewhere = 10`, `Timeout = 11`, `Crash = 12`, `PackageRejected = 13`, `LowMemory = 14` (the tray freed memory for the user's own work), `UserActive = 15` (a `gpu` job interrupted by `OnlyWhenIdle`, D46), `HandedBack = 16` (returned to the queue by a machine owner or at the machine, D54), `ApprovalDenied = 17`, `ApprovalExpired = 18`, `AiPaused = 19` (a model's request that never ran, D61) |
| `progress_current`, `progress_total` | `bigint NULL` | |
| `progress_message` | `text NULL` | ≤ 500 characters |
| `progress_seq` | `int NOT NULL DEFAULT 0` | A late, older progress post is ignored |
| `claimed_at` | `timestamptz NULL` | Lease start/renewal (queue guideline naming) |
| `interrupted_at` | `timestamptz NULL` | The moment of the interruption. Kept when the job returns to `Queued`, so its node can still take it back (D59); cleared by a claim |
| `handed_back_at`, `handed_back_node_id` | `timestamptz NULL`, `uuid NULL` | Last hand-back and the machine it came from (D54). That machine does not claim the job again for 15 minutes ([15 §5.1](15%20-%20Shared%20Nodes.md#51-hand-back)) |
| `attempts` | `int NOT NULL DEFAULT 0` | Claims, including restart-resumes; a hand-back takes its claim off again ([16 §3](16%20-%20Interruptions%20and%20Slow%20Networks.md#3-job-states-with-interruptions)) |
| `checkpoint` | `jsonb NULL` | ≤ 256 KiB ([16 §4](16%20-%20Interruptions%20and%20Slow%20Networks.md#4-checkpoints)) |
| `checkpoint_seq`, `checkpoint_at` | `int NOT NULL DEFAULT 0`, `timestamptz NULL` | |
| `job_token_hash` | `text NULL` | Cleared when the job ends or is interrupted |
| `delivery_token_hash`, `delivery_token_expires_at` | `text NULL`, `timestamptz NULL` | For uploading the outputs of a job that finished offline ([16 §6.1](16%20-%20Interruptions%20and%20Slow%20Networks.md#61-local-journal-and-outbox)). Cleared when the job succeeds or is cancelled |
| `result` | `jsonb NULL` | ≤ 1 MiB |
| `activity_summary` | `jsonb NULL` | What the job read and wrote through the broker, per route group: requests, bytes, write counts, refusals ([17 §4.2](17%20-%20User%20Information%20and%20Notifications.md#42-what-this-job-did-job-details)) |
| `error_type`, `error_message` | `text NULL` | |
| `created_at`, `started_at`, `finished_at` | `timestamptz` | |
| `finished_late` | `boolean NOT NULL DEFAULT false` | The result arrived after the job had expired ([16 §6.1](16%20-%20Interruptions%20and%20Slow%20Networks.md#61-local-journal-and-outbox)) |

Indexes: `(email, created_at DESC)` for the user's list; `(claimed_at ASC NULLS FIRST, created_at ASC) WHERE status = 1`
for the claim; `(interrupted_at) WHERE status = 5` for the window sweep; `idx_job_attempts` (queue guideline §2).

### `node.job_claim`
One row per claim or restart-resume: `id uuid` PK (the `claimId`), `job_id` FK cascade, `node_id`, `claimed_at`,
`ended_at`, `end_status smallint`, `reason smallint`, `resumed_from_claim_id uuid NULL` (a restart-resume: the claim before it). It answers "which machine went offline, and when" on the job's
details, and lets a late `complete` from an earlier claim of the same job be recognised
([16 §6.1](16%20-%20Interruptions%20and%20Slow%20Networks.md#61-local-journal-and-outbox)).

### `node.event`
The activity record of [17 §7.1](17%20-%20User%20Information%20and%20Notifications.md#71-the-event-record): `id uuid` PK, `recipient_email` (stored as
`recipient_user_id` + e-mail copy, §1.1), `type smallint` (`NodeEventType`), `severity smallint`, `actor smallint`, `node_id`, `job_id`, `workflow_id`, `access_id`
(`uuid NULL`, no FK, so an event outlives what it describes), `data jsonb` (message parameters only, ≤ 4 KiB),
`created_at`, `read_at`, `resolved_at`, `emailed_at`. Written by the same transaction as the change it records. Indexes:
`(recipient_email, created_at DESC)`; `(recipient_email) WHERE read_at IS NULL AND severity >= 3` for the bell;
`(created_at) WHERE emailed_at IS NULL AND severity >= 2` for the mail sender. `emailed_at` means "handed to the shared
mail queue" ([21 §4.1](21%20-%20E-mail%20System.md#41-queue)) or "no mail wanted by the preferences"; that queue knows whether it was delivered.

### `node.notification_preference`
`user_id` PK (§1.1), `preferences jsonb` (per category and channel, [17 §6](17%20-%20User%20Information%20and%20Notifications.md#6-preferences)), `updated_at`. No row
= the defaults.

### `node.ai_permission` and `node.ai_pause`
The user's AI permissions, one row per subject, and the pause switch: [19 §7](19%20-%20AI%20Permissions.md#7-protocol-storage-and-code).

### Workflow and artifact tables
`node.artifact`, `node.artifact_ref`, `node.workflow`, `node.workflow_step`, and the workflow columns of `node.job` (`workflow_id`,
`step_id`, `memo_key`, `input_artifacts`, `output_artifacts`): [18 §10](18%20-%20Workflows%20and%20Artifacts.md#10-database).

### `node.job_log`
`job_id uuid` FK cascade, `seq int`, `at timestamptz`, `level smallint`, `message text` (≤ 500). PK `(job_id, seq)`.
At most 2,000 lines per job: insert, then delete everything older than the last 2,000 in the same statement batch.

## 3. Job states
```mermaid
stateDiagram-v2
    [*] --> Queued
    [*] --> AwaitingApproval: a model's request the user must answer
    AwaitingApproval --> Queued: approved
    AwaitingApproval --> Canceled: denied, 24 h without an answer, or AI paused
    Queued --> Claimed: node claims (lease)
    Queued --> Canceled: user cancels
    Claimed --> Running: worker started
    Claimed --> Interrupted: lease expired
    Running --> Succeeded: complete
    Running --> Failed: fail / crash / timeout
    Running --> CancelRequested: user or node owner cancels, or node owner hands back on web
    Running --> Interrupted: lease expired, or abandoned (shutdown, sleep, exit, update)
    Claimed --> CancelRequested: user or node owner cancels, or node owner hands back on web
    Claimed --> Queued: handed back in the tray
    Running --> Queued: handed back in the tray
    CancelRequested --> Queued: handed back (node acknowledges, or lease expires)
    CancelRequested --> Canceled: node acknowledges, or lease expires
    Interrupted --> Running: same node resumes within the window
    Interrupted --> Queued: 10 min window passed, idempotent, attempts < max
    Queued --> Running: the interrupted node takes it back, up to 24 h
    Interrupted --> Expired: not idempotent or attempts >= max, after 24 h or when the worker is known to be gone
    Interrupted --> Succeeded: late complete from the outbox
    Expired --> Succeeded: late complete within 7 days
    Interrupted --> Canceled: user cancels
    Succeeded --> [*]
    Failed --> [*]
    Canceled --> [*]
    Expired --> [*]
```

`NodeJobStatus` values (stored as `smallint`, added and never renumbered once deployed): `Undefined = 0` (never
stored), `Queued = 1`, `Claimed = 2`, `Running = 3`, `CancelRequested = 4`, `Interrupted = 5`, `AwaitingApproval = 6` (D61, never claimable), `Succeeded = 10`,
`Failed = 11`, `Canceled = 12`, `Expired = 13`. `Undefined` comes first, as `Coding - General.md` §2 (Enums) requires;
nothing is deployed yet, so the stage-0 numbering that started at `Queued = 0` is replaced, not migrated. Terminal
states are ≥ 10, so "active" is the sargable `status < 10`. The rules for `Interrupted` are in
[16 §3](16%20-%20Interruptions%20and%20Slow%20Networks.md#3-job-states-with-interruptions).

## 4. Claim SQL (shape)
The claim goes through `node.node_access`, so the owners and the members of a node are claimed the same way, in the
fairness order of [15 §5](15%20-%20Shared%20Nodes.md#5-scheduling):

```sql
WITH access AS (
    SELECT a.email, a.role, a.allow_user_packages, a.allow_write, a.last_served_at
    FROM node.node_access a
    WHERE a.node_id = @node_id
      AND a.accepted_at IS NOT NULL AND a.revoked_at IS NULL
      AND (a.user_id = @paired_by_user_id OR (@accept_shared_jobs AND a.approved_at_node IS NOT NULL))),  -- only the pairing account skips the local consent (D18, D53)
owner_waiting AS (  -- an owner's job for this node that fits the whole budget: no new member job meanwhile (D54)
    SELECT 1
    FROM node.job j
    JOIN access a ON a.email = j.email AND a.role = 1
    JOIN node.package p ON p.id = j.package_id AND p.disabled_at IS NULL
    WHERE @owner_jobs_first AND j.status = 1 AND j.node_id = @node_id
      -- plus next's conditions from the hand-back hold to allow_on_battery, shared as one SQL fragment
      AND COALESCE(p.min_threads, 1) <= @budget_threads
      AND COALESCE(p.memory_limit_mib, 0) <= @budget_memory_mib
      AND COALESCE(p.min_free_disk_gib, 0) <= @budget_disk_gib
    LIMIT 1),
next AS (
    SELECT j.id, j.email
    FROM node.job j
    JOIN access a ON a.email = j.email
    JOIN node.package p ON p.id = j.package_id AND p.disabled_at IS NULL
    WHERE j.status = 1
      AND (j.node_id = @node_id
           OR (j.target = 2 AND a.role = 1 AND @node_older_than_24h AND NOT @node_disputed)
           OR (j.target = 3 AND (a.role = 2 OR @node_older_than_24h) AND NOT @node_disputed))
      AND (a.role = 1 OR NOT EXISTS (SELECT 1 FROM owner_waiting))
      AND (j.allowed_node_ids IS NULL OR @node_id = ANY (j.allowed_node_ids))  -- D61
      AND (j.preferred_node_id IS NULL OR j.preferred_node_id = @node_id OR j.preferred_until <= now())
      AND (j.handed_back_at IS NULL OR j.handed_back_node_id IS DISTINCT FROM @node_id
           OR j.handed_back_at < now() - (@hand_back_hold_seconds * interval '1 second'))
      AND p.runtime_api <= @runtime_api
      AND (p.trust = 1 OR a.role = 1 OR a.allow_user_packages)
      AND (NOT p.requires_write OR a.allow_write)
      AND (p.min_logical_processors IS NULL OR p.min_logical_processors <= @usable_processors)
      AND (p.min_memory_mib IS NULL OR p.min_memory_mib <= @memory_mib)
      AND (p.min_free_disk_gib IS NULL OR p.min_free_disk_gib <= @free_disk_gib)
      AND (NOT p.requires_gpu OR @gpu_memory_mib >= COALESCE(p.min_gpu_memory_mib, 0))
      AND (p.min_benchmark_multi_thread IS NULL OR p.min_benchmark_multi_thread <= @benchmark_multi_thread)
      AND (p.allow_on_battery OR NOT @on_battery)
      AND COALESCE(p.min_threads, 1) <= @free_threads
      AND COALESCE(p.memory_limit_mib, 0) <= @free_memory_mib
      AND COALESCE(p.min_free_disk_gib, 0) <= @free_disk_budget_gib
      AND (@max_concurrent_jobs = 0 OR @held_jobs < @max_concurrent_jobs)
    ORDER BY (a.role = 1 AND @owner_jobs_first) DESC, a.last_served_at ASC NULLS FIRST,
             j.claimed_at ASC NULLS FIRST, j.created_at ASC
    LIMIT 1
    FOR UPDATE OF j SKIP LOCKED),
claimed AS (
    UPDATE node.job j
    SET status = 2, claimed_node_id = @node_id, claim_id = @claim_id, claimed_at = now(),
        attempts = j.attempts + 1, job_token_hash = @job_token_hash, reason = 0, interrupted_at = NULL
    FROM next WHERE j.id = next.id
    RETURNING j.*),
history AS (
    INSERT INTO node.job_claim (id, job_id, node_id, claimed_at)
    SELECT c.claim_id, c.id, @node_id, c.claimed_at FROM claimed c)
UPDATE node.node_access a
SET last_served_at = now()
FROM claimed c
WHERE a.node_id = @node_id AND a.email = c.email
RETURNING c.*;
```

- `@node_older_than_24h` is computed from `node.created_at` by the server, not sent by the node ([07](07%20-%20Security.md) T3).
  `@node_disputed` is `disputed_at IS NOT NULL` (D38): such a machine gets only jobs that name it.
- The requirement parameters come from the claiming node's row: `@usable_processors` = `logical_processors ×
  max_cpu_percent / 100` (rounded down). A `NULL` parameter (a value the machine could not report) makes its
  comparison `NULL`, which filters the job out: **an unknown value never passes a minimum**. `@on_battery` is passed as
  `COALESCE(on_battery, false)`, because a desktop reports no battery. The same rules live in `Query.NodeFitResult`
  for the web's fit routes; a fact runs one table of cases through both ([06 §2.1](06%20-%20Script%20Execution%20and%20Packages.md#21-requirements)).
- The **free budget** ([06 §3.2](06%20-%20Script%20Execution%20and%20Packages.md#32-machine-budget-and-concurrent-jobs)) is the node's reported `budget` minus the sums of `reserved_threads`,
  `reserved_memory_mib` and `reserved_disk_gib` over the jobs it holds (`Claimed`, `Running`, `CancelRequested`), read in
  the same transaction with the node row locked (`FOR UPDATE` on `node.node`), so two concurrent claims of one node
  cannot both take the last threads. `@held_jobs` is the count of those jobs. The claim then writes the grant:
  `reserved_threads` = `LEAST(@free_threads, COALESCE(NULLIF(p.preferred_threads, 0), @free_threads))`, never below
  `min_threads`, plus the memory and disk reservations. The package row carries `min_threads`, `preferred_threads`,
  `memory_limit_mib` and `processes` from the manifest's `resources` and `limits`.
- **Waiting rule and hand-back (D54, [15 §5](15%20-%20Shared%20Nodes.md#5-scheduling)):** `@budget_*` is the node's whole reported budget, not the free
  part. An owner's waiting job that already fits the free budget is first in the order anyway, so the rule only matters
  for one that does not fit yet. `@hand_back_hold_seconds` is 900. Facts: a member's small job is not claimed while an
  owner's larger job waits; it is claimed when that job exceeds the whole budget, targets `OwnNodes`, or
  `OwnerJobsFirst` is off; a handed-back job is claimed by another node at once and by the same node after the hold.
- **Head start (D57):** `now()` is the database's clock in both places, so no machine clock matters. Facts: during the head
  start only the preferred node claims the job; after it any eligible node does; a `map` step with several jobs, a
  target `Node`, and a job created while no machine is free have no head start; an own node is preferred to an equal shared one; an
  available default machine is preferred to every other, and a busy, offline or too small one is passed over (D58).
- **One transition per hand-back:** the acknowledgement, the tray's `abandon` and the sweep each move the job to `Queued`
  only from its current state and `claim_id`, so only one of them succeeds and the attempt is taken off once. A cancel
  that arrives while a hand-back is in progress overwrites `reason`, so the job ends `Canceled`.
- `@accept_shared_jobs` and `@owner_jobs_first` come from the node's last heartbeat (its local settings, [08 §5](08%20-%20Tray%20Application.md#5-local-settings)).
- A job that came back to `Queued` after an interruption has a `claimed_at`, so it sorts after never-claimed jobs of
  the same account (the queue guideline's fairness rule, §3 there).

**Sweep**, run in three places: before every claim; before every user read of jobs, for the caller's `email` only, so
a job never shows "Running" after its node died ([16 §2](16%20-%20Interruptions%20and%20Slow%20Networks.md#2-principles));
and every 60 s from `NodeSweepService`, for everyone, so that the events telling users about interruptions are written
while nobody is looking ([17 §7.2](17%20-%20User%20Information%20and%20Notifications.md#72-timely-events-need-a-timer)).
Statements 1 and 2 are **skipped for the first 180 s after the service starts**, so a server outage never interrupts
every running job ([16 §7.1](16%20-%20Interruptions%20and%20Slow%20Networks.md#71-after-a-server-restart)):

```sql
-- 1. Lease expired: Claimed/Running become Interrupted, CancelRequested becomes Canceled, or Queued when handed back (16).
UPDATE node.job
SET status = CASE WHEN status <> 4 THEN 5 WHEN reason = 16 THEN 1 ELSE 12 END,
    reason = CASE WHEN status = 4 THEN reason ELSE 5 END,
    interrupted_at = CASE WHEN status = 4 THEN NULL ELSE now() END,
    finished_at = CASE WHEN status = 4 AND reason <> 16 THEN now() ELSE NULL END,
    handed_back_at = CASE WHEN status = 4 AND reason = 16 THEN now() ELSE handed_back_at END,
    handed_back_node_id = CASE WHEN status = 4 AND reason = 16 THEN claimed_node_id ELSE handed_back_node_id END,
    attempts = CASE WHEN status = 4 AND reason = 16 THEN GREATEST(attempts - 1, 0) ELSE attempts END,
    job_token_hash = NULL
WHERE status IN (2, 3, 4)
  AND claimed_at < now() - (@lease_seconds * interval '1 second')
RETURNING id, email, claimed_node_id, status;

-- 2. May run again: back to Queued after the 10-minute window. Otherwise: Expired after the 24-hour limit (D59).
UPDATE node.job j
SET status = CASE WHEN p.idempotent AND j.attempts < p.max_attempts THEN 1 ELSE 13 END,
    finished_at = CASE WHEN p.idempotent AND j.attempts < p.max_attempts THEN NULL ELSE now() END
FROM node.package p
WHERE p.id = j.package_id
  AND j.status = 5
  AND j.interrupted_at < now() - (interval '1 second'
      * CASE WHEN p.idempotent AND j.attempts < p.max_attempts THEN @resume_window_seconds ELSE @resume_limit_seconds END)
RETURNING j.id, j.email, j.claimed_node_id, j.status;

-- 3. A model's request nobody answered within 24 hours (D61). Pause and a revoked token cancel theirs at once.
UPDATE node.job
SET status = 12, reason = 18, finished_at = now()
WHERE status = 6
  AND created_at < now() - interval '24 hours'
RETURNING id, email;
```

Each job that ends `Expired` is logged at **Error** with its id, node and attempts (queue guideline §4: a retired row is
a defect worth a look, and the log is on the API server). A failed sweep is logged at Error and does not void the
claim, which still runs. The `job_claim` row of each interrupted or ended claim gets `ended_at`, `end_status` and
`reason` in the same transaction.

**Taking a job back** (`resume`, D59) updates the row only when `claimed_node_id` and `claim_id` are the caller's,
`interrupted_at >= now() - @resume_limit_seconds`, `status` is `Interrupted` or `Queued` (never a terminal one), and the
job's account still has an active access row for the node. A claim by another node
changes `claim_id` and clears `interrupted_at`, and both statements lock the job row, so exactly one of them wins. A
handed-back job has no `interrupted_at`, so it cannot be taken back this way (D54).

**Owner check of node transitions:** progress, checkpoint, abandon, fail and canceled are accepted only with the job's
current `claim_id` from the node that holds it (409 otherwise). `resume` and `complete` follow the wider rules of
[16 §3](16%20-%20Interruptions%20and%20Slow%20Networks.md#3-job-states-with-interruptions) and
[16 §6.1](16%20-%20Interruptions%20and%20Slow%20Networks.md#61-local-journal-and-outbox). A `claim_id` (a `uuid`) is
the queue guideline's `claimed_at` owner check with an exact key: a timestamp compared through two serialisations can
lose precision.

## 5. Retention
| Data | Kept |
|---|---|
| Finished jobs and their logs | 90 days (the result is the deliverable; the log is diagnostics). The creator is told 7 days before ([17 §3.3](17%20-%20User%20Information%20and%20Notifications.md#33-jobs)) |
| Events | 90 days; unresolved decisions are kept until resolved, and **Security events until read** (D25) |
| Revoked nodes | 30 days after `revoked_at`, then deleted (job rows keep `claimed_node_id`, without a FK) |
| Data of a deleted account | 7 days after the reconciliation sweep first misses the account, then deleted (§1.2) |
| User packages | While referenced by a job inside retention, or while not disabled |
| System packages | For good. A disabled package stays, for audit |
| Pairings | Deleted at the node's first heartbeat, 2 minutes after the token was issued, or on expiry |
| Access grants | Revoked and expired ones: 30 days, then deleted. Active ones: while the node exists |
| Claim history (`node.job_claim`) | With its job |

## 6. Volume estimate
100 users × 3 nodes × a few jobs a day gives about 1,000 job rows a day and ≤ 2 M log rows within 90 days. That is
small for PostgreSQL. Heartbeats overwrite one row per node and add no rows. Claim history adds one row per claim
(about 1.1 per job with interruptions), and access rows are bounded by 20 members per node.
