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
- **Every account column is `user_id integer`** (`user_id`, `owner_user_id`, `recipient_user_id`): `users.id`, a `SERIAL`
  that is never reused. **Every filter, join, index and unique key uses the id.** An `email` column beside it is a copy for
  display and mail, refreshed by the reconciliation sweep; no statement compares it. A fact changes a user's
  e-mail address, runs the sweep, and checks that the user's queued job is still claimed and listed.
- **`IUserDirectory`** (in `DiGi.Node`, implemented by the User extension) is DiGi.Node's only way to read accounts:
  `TryGetUserAsync(email)`, `TryGetUserAsync(userId)`, `ExistingUserIdsAsync(userIds)`, `IsSharedDataWriterAsync(userId)` (D99, [07 §6.1](07%20-%20Security.md#61-who-may-write-shared-data-d99)). DiGi.Node never holds the
  User connection file. Both extensions run in one WindowsService process, so the boundary is the code structure and
  the two database roles, not a process boundary.
- **A failed read is never a missing account.** `TryGetUserAsync` answers `null` when the accounts cannot be read, and a
  `NodeUserResult` with no `NodeUser` when there is no such account. `ExistingUserIdsAsync` does the same with `null` and
  an empty list. A `node/user/` route answers `503` `DatabaseUnavailable` for the first - a missing directory included -
  and `401` for the second, so a database fault is not taken for a spent session.
- **Operations that touch both databases tolerate a missing account.** Inviting a member checks the account exists,
  then writes the grant; if the account vanishes in between, the grant is an orphan the sweep removes. No
  cross-database transaction is attempted.

### 1.2 Deleted accounts: the reconciliation sweep
- **Daily, in `NodeSweepService`:** collect every distinct account id in `node.*`, ask `IUserDirectory.ExistingUserIdsAsync`
  in batches of 1,000, and mark each missing id with `orphaned_at` (table `node.orphaned_account`).
- **After 7 days of grace** (an account restored within a week keeps its machines), the sweep deletes that id's data
  in one `node_main` transaction: revoke the nodes where it is the last active owner (keys and sessions), end its queued and running jobs `Canceled` with reason
  `AccountDeleted`, revoke its grants (as owner and as member), expire its artifact references, delete its
  notification preferences, settings and AI permissions. Events addressed to it are deleted; events it caused for others stay, without the e-mail.
- **Its jobs and packages go in the next daily run**, so that a machine still working for it receives the cancel first: the
  account's job rows (with input, result, checkpoint, log lines and claim history), its workflows, and its user packages with
  their C# source and stored ZIP (`content` and the file at `content_path`). A fact checks that no row in `node.*` carries the id afterwards.
- **A missing id that reappears** (a restore of the user database) is unmarked.
- **Claim-time and session check:** a claim and a new session check accounts through `IUserDirectory`, without a
  cache. A claim checks the node's owners and the job's creator, a new session the node's owners. A node whose owner
  accounts are all gone is refused a session (`401`, `NodeOwnerDeleted`) and is given no job, and a deleted creator's
  job is skipped. No other route checks, key rotation included: a session opened before the deletion stays usable
  until it expires (15 minutes, [04 §2.5](04%20-%20Node%20Protocol.md#25-session-tokens-proof-of-possession)). For new work the worst case
  is a claim already in flight when the account is deleted.

### 1.3 Backup and restore: later, prepared now (D89)
Backups are **not part of the current work**. They are a future task, due before the official release with external users ([12](12%20-%20Roadmap.md#later-backups-d89)).
Until then a broken disk or a wrong deletion on the server can lose the accounts, the machines, the job history and the stored results, and
every machine has to be paired again. The current implementation keeps the later backup possible without a redesign:

1. **Everything worth keeping lies in known places:** the user database, `node_main`, and the folders for packages, releases and artifacts. Each folder
   is a configuration key. No other file on the server holds state that cannot be made again.
2. **Package and artifact files are named by their hash and never change** after they are written, so a later backup copies only new files.
3. **What is worth keeping can be told apart:** `node.artifact_ref` marks intermediate results, final outputs and pinned ones
   ([18 §10](18%20-%20Workflows%20and%20Artifacts.md#10-database)).
4. **A row whose file is missing is an answer, not a crash:** the download says that the file is no longer available, a job that needs it fails with that
   reason, and memoisation does not reuse it.
5. **No private key lies in these places.** The server key stays with the signer, the release key offline ([07 §5](07%20-%20Security.md#5-signing-and-key-management)).
6. **The two databases may come from different moments.** After restoring either one, run the reconciliation sweep (with the grace period) before the API
   accepts traffic again: a restore can leave node data for accounts the user database no longer has, or accounts that seem to have no machines.

Facts: an artifact and a package whose file was deleted behave as in point 4; the sweep handles an account that is missing in either database.

### 1.4 Rules for every statement
From `Coding - PostgreSQL.md` and `Coding - PostgreSQL Distributed Queue Processing.md`; they hold for every method of
`DiGi.Node.PostgreSQL`:
- `int commandTimeout = 30` and then `CancellationToken cancellationToken = default` are the last parameters, and both reach
  every `NpgsqlCommand` and `ReadAsync`. The claim, the heartbeat and the lease renewal should pass 10 s, because their caller gives
  up after 15 s ([16 §7](16%20-%20Interruptions%20and%20Slow%20Networks.md#7-lease-renewal-and-the-worker-during-an-outage-e6e9)). **Not built yet:** they use the 30 s of the default.
- `await using` for every command, reader and transaction; one open reader per connection.
- Values are parameters, lists are `= ANY(@array)` in batches of 1,000.
- The idempotent DDL runs before every method that creates, claims or finishes a job. A **read** of a table that does not exist yet
  (`42P01`) answers `null` or an empty list, not an error.
- **Lock order:** a transaction that needs both locks the `node.node` row first and `node.job` rows after it. Sweeps take job
  rows with `SKIP LOCKED` and never a node row, so a sweep cannot wait for a claim or deadlock with one.

### 1.5 As built in `DiGi.Node.PostgreSQL` ([DiGi.Node#5](https://github.com/DiGi-Organization/DiGi.Node/issues/5))
Choices made while building where this document left room or two of its rules met:

- **A machine without a specification claims nothing,** like one without a budget, a passed sandbox check or a supported Windows build.
- **Claim against "Stop now":** a transaction advisory lock, shared in claim, resume and complete and exclusive in a stop, so a stop never misses a job that is being taken.
- **A stopped job stays stopped:** the stop writes `StoppedByOperator` on its claim row, so a late `complete` of that claim is refused.
- **A stop of one package** is `package.disabled_at` and `package.stopped_at` plus its cancelled jobs; `node.service_stop` holds "everything" only.
- **`resume`** also accepts a job still `Claimed` or `Running` with the matching claim id: a machine can restart inside its lease.
- **The DDL** checks the catalog before `CREATE INDEX` and `ADD COLUMN`, as both lock the table even when they change nothing.
- **`node.job.workflow_id`** exists already (nullable), because the claim order and the sweep read it; its other workflow columns and the workflow tables came with #10. An existing
  database gets them the next time the server checks the schema: that check names the added columns too.
- **A deleted account's workflows and artifacts** (§1.2): with its jobs, its unfinished workflows and their steps end `Canceled` and its references lose their pin and expire;
  the next run deletes the rows. The retention sweep then deletes the files without a reference.
- **An unreadable user database is not "no accounts":** `IUserDirectory.ExistingUserIdsAsync` answers `null`, and nothing is marked or deleted.
- **E-mail copies** are refreshed by the account id only, never compared.

### 1.6 `NodeSweepService`, as built in `DiGi.Node.WebAPI` ([DiGi.Node#6](https://github.com/DiGi-Organization/DiGi.Node/issues/6))
- **One pass every 60 s,** by one process only: a transaction advisory lock taken with `pg_try_advisory_xact_lock`, and a host that does not get it skips the pass.
- **Every pass, while `Enabled` is `true`:** disable old system packages ([06 §5.1](06%20-%20Script%20Execution%20and%20Packages.md#51-how-long-old-versions-stay-usable-d102)), move the jobs (§4), let unconfirmed keys lapse,
  write the events about a silent or returning machine (not during the grace after a start), then the events about waiting jobs (not while a "Stop now" is active), then e-mail.
- **Once a day, also while the kill switch is off:** the reconciliation (§1.2), keys unused for 90 days, and retention (§5), alarms over for more than 90 days included.
- **Artifacts:** expired references and the files nobody holds go in every pass, whatever the kill switch says. Once a day the dates are worked out again from the periods
  as they are now, and files without a row are deleted ([18 §4.3](18%20-%20Workflows%20and%20Artifacts.md#43-ownership-access-and-retention)). The pass gives a waiting server step back to the queue after a restart ([18 §7](18%20-%20Workflows%20and%20Artifacts.md#7-server-steps)).
- **Records:** a workflow is deleted as a whole with its jobs, and the notice 7 days before is only about single jobs. Nothing is announced for a job kept by a pinned output.
- **E-mail goes through `INodeMailSender`,** and only a sender that sends nothing is registered: no mail leaves until a host registers a real one.
- **A stalled sweep** (no pass for 15 minutes) raises the alarm `sweep.stalled` from the event routes a page asks, because a stopped service cannot report itself.
- **A busy machine counts as able to start** a job, so "cannot start" is said only when no machine could take it even when free.

## 2. Tables
### `node.node`
| Column | Type | Notes |
|---|---|---|
| `id` | `uuid` PK | Generated at pairing |
| `user_id`, `email` | `integer NOT NULL`, `text NOT NULL` | The account that paired the node ("Paired by") and its display copy (§1.1); no FK. It grants nothing: owners are the active `Owner` rows of `node.node_access` (D53). Index on `user_id` |
| `public_key` | `text NOT NULL UNIQUE` | The node key's public part, SPKI Base64 (P-256). The private key never leaves the machine ([04 §2.1](04%20-%20Node%20Protocol.md#21-rules) rule 5, D37) |
| `key_kind` | `smallint NOT NULL` | `NodeKeyKind`: `Undefined = 0`, `Software = 1`, `Tpm = 2`. Shown in the Nodes tab. The tray's own report, not verified without TPM attestation, so it never grants anything ([04 §2.1](04%20-%20Node%20Protocol.md#21-rules) rule 5) |
| `key_created_at` | `timestamptz NOT NULL` | Age of the current key. Sessions of a key older than 30 days are accepted only on the rotate routes. Set to the confirm time when a rotation is confirmed |
| `pending_public_key`, `pending_key_kind` | `text NULL UNIQUE`, `smallint NULL` | A rotation's new key, until confirmed |
| `pending_since` | `timestamptz NULL` | A later rotation signed by the old key replaces the pending one. The old key stays valid until the new one is confirmed, at most 7 days ([16 §6.4](16%20-%20Interruptions%20and%20Slow%20Networks.md#64-credentials-and-pairing-survive-a-power-cut)) |
| `machine_name` | `text NOT NULL` | `Environment.MachineName`, as reported |
| `display_name` | `text NULL` | The tray's override. `NULL` means "use `machine_name`". 1–100 characters, no control characters |
| `app_version`, `worker_version` | `text` | From the heartbeat |
| `runtime_api` | `int` | From the heartbeat; the claim compares it with the package's |
| `specification` | `jsonb NULL` | `NodeSpecification` from the heartbeat, replaced when its hash changes ([04 §3.1](04%20-%20Node%20Protocol.md#31-machine-specification)). Shown in the machine list and details panel |
| `specification_hash`, `specification_at` | `text NULL`, `timestamptz NULL` | `specification_at` gives "as of 3 days ago" for an unavailable machine |
| `logical_processors`, `memory_mib`, `free_disk_gib`, `gpu_memory_mib`, `benchmark_multi_thread` | `int NULL` | Copied from `specification` for the claim's requirement filter. `gpu_memory_mib` is the largest `dedicatedMemoryMiB` among GPUs with `direct3D12`, `NULL` without one |
| `max_cpu_percent`, `on_battery`, `run_on_battery` | `smallint NULL`, `boolean NULL` (both) | From the heartbeat (settings and live power state) |
| `budget_threads`, `budget_memory_mib`, `budget_disk_gib`, `max_concurrent_jobs` | `int NULL` | The machine budget from the heartbeat's `budget` ([04 §3](04%20-%20Node%20Protocol.md#3-heartbeat-and-status)). `NULL` (never reported) claims nothing. `max_concurrent_jobs = 0` means as many as fit |
| `cpu_percent`, `available_memory_mib` | `smallint NULL`, `int NULL` | The live load and the free memory from the last heartbeat or progress post, replaced each time, never a history ([04 §3.5](04%20-%20Node%20Protocol.md#35-live-load-d108), D108). `CHECK (cpu_percent BETWEEN 0 AND 100)` |
| `owner_jobs_first` | `boolean NOT NULL DEFAULT true` | From the heartbeat: the tray's setting `OwnerJobsFirst` (D54) |
| `os_build` | `int NULL` | Copied from `specification`. Below `minimumWindowsBuild` or `NULL` claims nothing ([09 §6.1](09%20-%20Installer%20and%20Updates.md#61-supported-windows-d90), D90) |
| `sandbox_ok` | `boolean NULL` | From the heartbeat: the result of the last canary ([07 §4.1](07%20-%20Security.md#41-layers)). Anything but `true` claims nothing, and the web shows it on the machine row |
| `state` | `smallint NOT NULL DEFAULT 0` | The node's own state, `NodeState`: `Undefined = 0` (never reported), `Idle = 1`, `Busy = 2`, `Paused = 3`, `Updating = 4` |
| `busy_reason` | `smallint NOT NULL DEFAULT 0` | Why a `Busy` node claims nothing, as the tray reports it: `Undefined = 0`, `BudgetFull = 1`, `OtherWindowsUser = 2`, `LowMemory = 3`, `UserActive = 4`, `OnBattery = 5` ([04 §3](04%20-%20Node%20Protocol.md#3-heartbeat-and-status)) |
| `accept_shared_jobs` | `boolean NOT NULL DEFAULT false` | The tray's local consent ([15 §3.1](15%20-%20Shared%20Nodes.md#31-consent-at-the-machine)). **Set to `true` only by a consent signed with the node key** ([04 §2.6](04%20-%20Node%20Protocol.md#26-actions-that-need-the-node-key)); the heartbeat can only set it to `false`. Shown to members, never set by the server on its own |
| `down_kbps`, `rtt_ms` | `int NULL` | Measured by the tray, from the heartbeat ([16 §8.3](16%20-%20Interruptions%20and%20Slow%20Networks.md#83-the-broker-on-a-slow-or-broken-link)) |
| `last_seen_at` | `timestamptz NULL` | |
| `disputed_at`, `disputed_job_id` | `timestamptz NULL`, `uuid NULL` | Set when a server spot check disagreed with this machine's results (D38); the machine is left out of "any of my machines" and "any machine I can use" until the owner or the operator clears it |
| `disputed_evidence` | `jsonb NULL` | The buildings that differed, the machine's value, the server's value and the tolerance ([07 §6](07%20-%20Security.md#6-result-integrity)); cleared with the mark |
| `disputed_history` | `timestamptz[] NULL` | When the earlier marks were set, added by whoever clears a mark; the check that sets a mark writes only `disputed_at`. An owner cannot clear a mark with two or more of these within 30 days before it ([07 §6](07%20-%20Security.md#6-result-integrity)); older times are dropped at the next clearing |
| `last_ip_country` | `text NULL` | Coarse location only; never the IP itself (privacy) |
| `created_at`, `revoked_at` | `timestamptz` | |

### `node.node_access`
One row per account that may run jobs on a node, the owner included ([15 §2](15%20-%20Shared%20Nodes.md#2-roles)).

| Column | Type | Notes |
|---|---|---|
| `id` | `uuid` PK | |
| `node_id` | `uuid NOT NULL` | FK `node.node(id) ON DELETE CASCADE` |
| `user_id`, `email` | `integer NOT NULL`, `text NOT NULL` | The account and its display copy (§1.1). `UNIQUE (node_id, user_id)` |
| `role` | `smallint NOT NULL` | `NodeAccessRole`: `Undefined = 0`, `Owner = 1`, `Member = 2`. **1 to 5 active `Owner` rows per node** (co-owners, D53): every statement that revokes or demotes an owner checks, in the same transaction and under `SELECT … FOR UPDATE` on the node row, that another active owner remains; accepting an `Owner` invitation and promoting a member check the cap of 5 under the same lock |
| `allow_user_packages` | `boolean NOT NULL DEFAULT false` | Set by the owner ([15 §4](15%20-%20Shared%20Nodes.md#4-running-a-job-on-a-shared-node)) |
| `allow_write` | `boolean NOT NULL DEFAULT false` | Set by the member at acceptance. `true` for the owner row |
| `approved_at_node` | `timestamptz NULL` | When the person at the machine approved this account ([15 §3.1](15%20-%20Shared%20Nodes.md#31-consent-at-the-machine)). Written only by the node's `PUT node/access/approved`, whose body is signed with the node key ([04 §2.6](04%20-%20Node%20Protocol.md#26-actions-that-need-the-node-key)); cleared on revocation and on a new acceptance. Not needed for the pairing account |
| `is_default` | `boolean NOT NULL DEFAULT false` | This account's default machine (D58), set by the account itself. Cleared when the grant is revoked |
| `max_job_minutes` | `int NULL` | Per-member wall-clock cap; `NULL` = the package limit |
| `invited_by_user_id`, `invited_by_email` | `integer NULL`, `text NULL` | Who invited, and the display copy |
| `invited_at`, `invitation_expires_at`, `accepted_at`, `revoked_at` | `timestamptz` | Active = `accepted_at IS NOT NULL AND revoked_at IS NULL`. `accepted_at` is also the age of the grant: "any machine" jobs need 24 hours (§4). The pairing account's row is accepted at pairing |
| `last_served_at` | `timestamptz NULL` | Set at every claim of this account's job on this node; the fairness order of §4 |

Indexes: `(user_id) WHERE revoked_at IS NULL` for "machines shared with me"; `(node_id) WHERE revoked_at IS NULL`;
`UNIQUE (user_id) WHERE is_default AND revoked_at IS NULL`, so an account has at most one default machine.

### `node.pairing`
`device_code_hash text PK`, `user_code text UNIQUE`, `machine_name`, `os_version`, `app_version`, `request_ip_country`,
`public_key`, `key_kind`, `hardware jsonb` (handed to the machine at approval), `expires_at`, `approved_user_id NULL`, `approved_email NULL`, `approved_name NULL`, `node_id NULL`,
`token_issued_at NULL`. A row is deleted at the node's first session, 2 minutes after `token_issued_at`, or on expiry,
so a lost token answer can be repeated
([16 §6.4](16%20-%20Interruptions%20and%20Slow%20Networks.md#64-credentials-and-pairing-survive-a-power-cut)).

### `node.node_session`
`token_hash text PK` (SHA-256 hex of the `digi_node_…` session token), `node_id uuid NOT NULL` (FK `node.node(id)
ON DELETE CASCADE`), `key_public_hash text NOT NULL` (which key signed it, so a confirmed rotation can end the old
key's sessions), `created_at`, `expires_at` (15 minutes). Index `(node_id)`. The daily sweep deletes expired
rows; a lookup also checks `expires_at` and the node's `revoked_at` ([04 §2.5](04%20-%20Node%20Protocol.md#25-session-tokens-proof-of-possession)).

### `node.package`
| Column | Type | Notes |
|---|---|---|
| `id` | `uuid` PK | |
| `sha256` | `text NOT NULL UNIQUE` | Hash of the ZIP; the content address |
| `manifest_bytes` | `bytea` | The signed bytes of the manifest, served as they are: `jsonb` writes a document back differently |
| `name`, `version` | `text NOT NULL` | `UNIQUE (name, version, owner_user_id) NULLS NOT DISTINCT` (`Coding - PostgreSQL.md` §2) |
| `owner_user_id`, `owner_email` | `integer NULL`, `text NULL` | The account and its display copy (§1.1); `NULL` for a system package |
| `trust` | `smallint NOT NULL` | `PackageTrust`: `Undefined = 0`, `System = 1`, `User = 2` |
| `manifest` | `jsonb NOT NULL` | Entry point, capabilities, parameter schema, `runtimeApi`, `execution`, dependency hashes, `solverVersion` (D102) |
| `runtime_api` | `int NOT NULL` | Copied from the manifest, so the claim filters on a column, not on a `jsonb` cast |
| `requires_write` | `boolean NOT NULL` | Any `gis.write.*` capability; the claim checks it against `node_access.allow_write`. Always `false` today: no write capability on a shared table exists (D38) |
| `min_logical_processors`, `min_memory_mib`, `min_free_disk_gib`, `min_gpu_memory_mib`, `min_benchmark_multi_thread` | `int NULL` | `requirements.minimum` from the manifest; `NULL` = no minimum ([06 §2.1](06%20-%20Script%20Execution%20and%20Packages.md#21-requirements)) |
| `min_threads`, `preferred_threads`, `processes` | `int NOT NULL` | `resources` from the manifest, the defaults applied: `1`, `0` (as many as are free) and `1` ([06 §3.2](06%20-%20Script%20Execution%20and%20Packages.md#32-machine-budget-and-concurrent-jobs)) |
| `memory_limit_mib` | `int NOT NULL` | `limits.memoryMiB`, required in the manifest. It is the job's memory reservation and its hard limit |
| `memory_max_mib` | `int NULL` | `limits.memoryMaxMiB` from the manifest: how far one job may be raised. `NULL` = not at all ([25 §2](25%20-%20Runs%20and%20Results.md#2-run-again-with-more-memory-d126), D126) |
| `requires_gpu`, `allow_on_battery` | `boolean NOT NULL` | Defaults `false` and `true` |
| `idempotent`, `max_attempts` | `boolean NOT NULL`, `int NOT NULL` | From `execution`, after the server's ceilings ([16 §5](16%20-%20Interruptions%20and%20Slow%20Networks.md#5-which-jobs-may-run-again)) |
| `signature` | `bytea NOT NULL` | ECDSA P-256 + SHA-256 over the canonical manifest bytes, IEEE P1363 encoding (64 bytes) ([06 §2](06%20-%20Script%20Execution%20and%20Packages.md#2-the-package), D43) |
| `signature_algorithm` | `smallint NOT NULL` | `NodeSignatureAlgorithm`: `Undefined = 0`, `EcdsaP256Sha256 = 1`. Sent with the signature; the tray rejects an id it does not know (D43) |
| `content` | `bytea NULL` | The ZIP, if stored in the database (≤ 50 MiB). Otherwise `content_path` |
| `content_path` | `text NULL` | A file in the package store folder on the API server |
| `source` | `text NULL` | C# source of a user package (stage 2/3), kept for audit and re-compilation |
| `created_by` | `smallint` | `Pipeline`, `User`, `Assistant` (stage 3) |
| `created_at`, `disabled_at` | `timestamptz` | A disabled package can no longer be queued. Old system versions are disabled by the rules of [06 §5.1](06%20-%20Script%20Execution%20and%20Packages.md#51-how-long-old-versions-stay-usable-d102) (D102). Running jobs finish, unless the operator chooses "Stop now" (D93, [04 §5.1](04%20-%20Node%20Protocol.md#51-stop-now-d93)); queued ones are cancelled by the sweep (§4) |
| `stopped_at` | `timestamptz NULL` | When the operator first used "Stop now" on this package (D93). The package is withdrawn with it; without this column a stopped package could not be told from a withdrawn one |

### `node.job`
| Column | Type | Notes |
|---|---|---|
| `id` | `uuid` PK | |
| `user_id`, `email` | `integer NOT NULL`, `text NOT NULL` | The creator and its display copy (§1.1). **Every user-facing query filters on `user_id`** |
| `package_id` | `uuid NOT NULL` | FK `node.package` |
| `target` | `smallint NOT NULL` | `NodeJobTarget`: `Undefined = 0` (refused), `Node = 1`, `OwnNodes = 2`, `AnyAccessibleNode = 3` ([15 §4](15%20-%20Shared%20Nodes.md#4-running-a-job-on-a-shared-node)) |
| `node_id` | `uuid NULL` | The named node when `target = Node`, otherwise `NULL` |
| `preferred_node_id`, `preferred_until` | `uuid NULL`, `timestamptz NULL` | The best-ranked free machine and the end of its 3 s head start ([04 §3.4](04%20-%20Node%20Protocol.md#34-head-start-for-the-best-ranked-machine-d57)). Set once, when the job is created; `NULL` = no head start. `CHECK ((preferred_node_id IS NULL) = (preferred_until IS NULL))`, because a head start without an end would hide the job from every other machine for good |
| `request_id` | `uuid NULL` | Client-generated; unique per account for as long as the job row exists, so a repeated create returns the same job ([16 §8.6](16%20-%20Interruptions%20and%20Slow%20Networks.md#86-the-web-page-on-a-slow-link)) |
| `created_by` | `smallint NOT NULL` | `NodeJobCreator`: `Undefined = 0`, `User = 1` (the page), `Assistant = 2` (confirmed in the chat card), `AccessToken = 3` (a `node.run` token, D61) |
| `allowed_node_ids` | `uuid[] NULL` | For a model's job with an "any" target: the machines the rules or the answer covered (D61). `NULL` = no restriction |
| `permission` | `jsonb NULL` | For a job a model asked for: the answer (allowed or approved) and the rule behind it ([19 §7](19%20-%20AI%20Permissions.md#7-protocol-storage-and-code)) |
| `access_token_id` | `uuid NULL` | The token that created the job, for the "Created by token" badge; never the secret |
| `created_by_model`, `created_by_model_id` | `text NULL`, `uuid NULL` | The model that asked for the job, as the user named it, at most 100 characters without control characters, and the `user_model.id` of an own model. Set by the assistant's host, for the badge and the origin of a rule (D117), never for a permission check ([23 §6](23%20-%20Own%20AI%20Models.md#6-machines-and-scripts-the-same-rules-for-every-model), track M) |
| `resume_from_job_id` | `uuid NULL` | "Run again" of an expired job: its checkpoint is the starting point |
| `claimed_node_id` | `uuid NULL` | Who holds, or last held, the lease |
| `claim_id` | `uuid NULL` | The current claim. Every node transition is checked against it ([16 §2](16%20-%20Interruptions%20and%20Slow%20Networks.md#2-principles)) |
| `input` | `jsonb NOT NULL` | ≤ 256 KiB |
| `status` | `smallint NOT NULL` | §3 |
| `reason` | `smallint NOT NULL DEFAULT 0` | `NodeJobReason` of the last interruption or the end: `Undefined = 0`, `User = 1`, `NodeOwner = 2`, `AccessRevoked = 3`, `NodeDeleted = 4`, `LeaseExpired = 5`, `Shutdown = 6`, `Sleep = 7`, `NodeExit = 8`, `Update = 9`, `CompletedElsewhere = 10`, `Timeout = 11`, `Crash = 12`, `PackageRejected = 13`, `LowMemory = 14` (the tray freed memory for the user's own work), `UserActive = 15` (a `gpu` job interrupted by `OnlyWhenIdle`, D46), `HandedBack = 16` (returned to the queue by a machine owner or at the machine, D54), `ApprovalDenied = 17`, `ApprovalExpired = 18`, `AiPaused = 19` (a model's request that never ran, D61), `AccountDeleted = 20` (§1.2), `PackageDisabled = 21` (queued when its package was disabled), `AtMachine = 22` (cancelled in the tray by the person at the machine), `GpuUnavailable = 23` (D32), `OutputMismatch = 24`, `OutputLimitExceeded = 25` ([18 §3.2](18%20-%20Workflows%20and%20Artifacts.md#32-manifest-additions)), `QuotaExceeded = 26` (the account's artifact quota, [18 §4.3](18%20-%20Workflows%20and%20Artifacts.md#43-ownership-access-and-retention)), `StoppedByOperator = 27` ([04 §5.1](04%20-%20Node%20Protocol.md#51-stop-now-d93)), `OnBattery = 28` (D94), `NeverStarted = 29` (waited 7 days for a machine, D95), `MemoryLimit = 30` (needed more than its own memory limit, [25 §2](25%20-%20Runs%20and%20Results.md#2-run-again-with-more-memory-d126), D126), and for a workflow ([18 §5](18%20-%20Workflows%20and%20Artifacts.md#5-workflows)) `FanOutLimitExceeded = 31`, `DeadlineExceeded = 32`, `StepFailed = 33`, `EmptyCollection = 34`, `ArtifactMissing = 35`, `ParametersRefused = 36` (a server step cannot run with the values it was given, [18 §7](18%20-%20Workflows%20and%20Artifacts.md#7-server-steps)) |
| `memory_limit_mib` | `int NULL` | A raised limit for this job, at most the package's `memory_max_mib`; `NULL` = the package's limit. The fit and the reservation use `COALESCE(job, package)` ([25 §2](25%20-%20Runs%20and%20Results.md#2-run-again-with-more-memory-d126), D126) |
| `estimate`, `corrected_from_job_id` | `jsonb NULL`, `uuid NULL` | What was estimated before the start (D127), and the job this one corrects (D131) |
| `progress_current`, `progress_total` | `bigint NULL` | |
| `progress_message` | `text NULL` | ≤ 500 characters |
| `progress_seq` | `int NOT NULL DEFAULT 0` | A late, older progress post is ignored |
| `claimed_at` | `timestamptz NULL` | Lease start/renewal (queue guideline naming) |
| `interrupted_at` | `timestamptz NULL` | The moment of the interruption. Kept when the job returns to `Queued`, so its node can still take it back (D59); cleared by a claim |
| `handed_back_at`, `handed_back_node_id` | `timestamptz NULL`, `uuid NULL` | Last hand-back and the machine it came from (D54). That machine does not claim the job again for 15 minutes ([15 §5.1](15%20-%20Shared%20Nodes.md#51-hand-back)) |
| `reserved_threads`, `reserved_memory_mib`, `reserved_disk_gib` | `int NOT NULL DEFAULT 0` | The grant, written by the claim (§4). Counted against the node's budget while the status is `Claimed`, `Running` or `CancelRequested` |
| `attempts` | `int NOT NULL DEFAULT 0` | Claims, including restart-resumes; a hand-back takes its claim off again ([16 §3](16%20-%20Interruptions%20and%20Slow%20Networks.md#3-job-states-with-interruptions)) |
| `checkpoint` | `jsonb NULL` | ≤ 256 KiB ([16 §4](16%20-%20Interruptions%20and%20Slow%20Networks.md#4-checkpoints)) |
| `checkpoint_seq`, `checkpoint_at` | `int NOT NULL DEFAULT 0`, `timestamptz NULL` | |
| `job_token_hash` | `text NULL` | Cleared when the job ends or is interrupted |
| `delivery_token_hash`, `delivery_token_claim_id`, `delivery_token_expires_at` | `text NULL`, `uuid NULL`, `timestamptz NULL` | For uploading the outputs of a job that finished offline, bound to the claim that asked ([16 §6.1](16%20-%20Interruptions%20and%20Slow%20Networks.md#61-local-journal-and-outbox)). Cleared when the job succeeds or is cancelled |
| `result` | `jsonb NULL` | ≤ 1 MiB |
| `activity_summary` | `jsonb NULL` | What the job read and wrote through the broker, per route group: requests, bytes, write counts, refusals ([17 §4.2](17%20-%20User%20Information%20and%20Notifications.md#42-what-this-job-did-job-details)) |
| `error_type`, `error_message` | `text NULL` | |
| `created_at`, `started_at`, `finished_at` | `timestamptz` | |
| `finished_late` | `boolean NOT NULL DEFAULT false` | The result arrived after the job had expired ([16 §6.1](16%20-%20Interruptions%20and%20Slow%20Networks.md#61-local-journal-and-outbox)) |

Indexes:

| Index | Serves |
|---|---|
| `(user_id, created_at DESC)` | The user's list |
| `UNIQUE (user_id, request_id) WHERE request_id IS NOT NULL` | A repeated create |
| `(claimed_at ASC NULLS FIRST, created_at ASC) WHERE status = 1` | The claim |
| `(claimed_at) WHERE status IN (2, 3, 4)` | Sweep 1, expired leases |
| `(claimed_node_id) WHERE status IN (2, 3, 4)` | The reservations a node holds |
| `(interrupted_at) WHERE status = 5` | Sweep 2, the resume window |
| `(created_at) WHERE status = 6` | Sweep 3, unanswered requests |
| `(package_id)` | Sweep 4 and the retention of packages |
| `UNIQUE (job_token_hash) WHERE job_token_hash IS NOT NULL`, the same for `delivery_token_hash` | Token checks |
| `idx_job_attempts (attempts)` | Queue guideline §2 |

### `node.job_claim`
One row per claim or restart-resume: `id uuid` PK (the `claimId`), `job_id` FK cascade, `node_id`, `claimed_at`,
`ended_at`, `end_status smallint`, `reason smallint`, `resumed_from_claim_id uuid NULL` (a restart-resume: the claim before it). It answers "which machine went offline, and when" on the job's
details, and lets a late `complete` from an earlier claim of the same job be recognised
([16 §6.1](16%20-%20Interruptions%20and%20Slow%20Networks.md#61-local-journal-and-outbox)). Indexes: `(job_id, claimed_at)`, also for the cascade, and `(node_id, claimed_at DESC)`.
It also holds what the claim really used, all `NULL` when unknown: `peak_memory_mib`, `cpu_seconds`, `run_seconds`, `input_bytes`, `output_bytes`, `granted_threads`, `speed_single`, `units` ([25 §1](25%20-%20Runs%20and%20Results.md#1-what-every-job-records-d126), D126).

### `node.event`
The activity record of [17 §7.1](17%20-%20User%20Information%20and%20Notifications.md#71-the-event-record): `id uuid` PK, `recipient_user_id` and its
display copy `recipient_email` (§1.1), `type smallint` (`NodeEventType`), `severity smallint`, `actor smallint`, `node_id`, `job_id`, `workflow_id`, `access_id`
(`uuid NULL`, no FK, so an event outlives what it describes), `data jsonb` (message parameters only, ≤ 4 KiB),
`created_at`, `read_at`, `resolved_at`, `emailed_at`. Written by the same transaction as the change it records. Indexes:
`(recipient_user_id, created_at DESC)`; `(recipient_user_id) WHERE read_at IS NULL AND severity >= 3` for the bell;
`(created_at) WHERE emailed_at IS NULL AND severity >= 2` for the mail sender; `(node_id, created_at DESC) WHERE node_id IS NOT NULL` for the heartbeat, which asks for the
newest event of its machine; `(recipient_user_id) WHERE severity = 4 AND resolved_at IS NULL` for the open decisions. `emailed_at` means "handed to the shared
mail queue" ([21 §4.1](21%20-%20E-mail%20System.md#41-queue)) or "no mail wanted by the preferences"; that queue knows whether it was delivered.

### `node.notification_preference`
`user_id` PK (§1.1), `preferences jsonb` (per category and channel, [17 §6](17%20-%20User%20Information%20and%20Notifications.md#6-preferences)), `updated_at`. No row
= the defaults.

### `node.setting`
Changed values for everybody, for one account and by the user: [24 §6](24%20-%20Settings.md#6-storage-and-code). No row = the default.

### `node.run_setup`
Saved setups: [25 §9.1](25%20-%20Runs%20and%20Results.md#91-tables) (D130). Removed with the account by the reconciliation sweep; a setup of a deleted script goes with the script.

### `node.ai_permission` and `node.ai_pause`
The user's AI permissions, one row per subject, and the pause switch: [19 §7](19%20-%20AI%20Permissions.md#7-protocol-storage-and-code).

### `node.access_token_notice`
`access_token_id uuid` PK, `user_id integer`, `announced_at timestamptz`. The `node.*` tokens whose owner has been told that they were created
([17 §3.4](17%20-%20User%20Information%20and%20Notifications.md#34-account-tokens-and-the-assistant)). The row goes with the token, by the sweep, and with the account, by the reconciliation.

### Workflow and artifact tables
`node.artifact`, `node.artifact_ref`, `node.artifact_upload`, `node.workflow`, `node.workflow_step`, and the workflow columns of `node.job` (`workflow_id`,
`step_id`, `memo_key`, `input_artifacts`, `output_artifacts`, `outputs`, `element_index`, `element_count`, `reused_at`, `map_rows`, `map_serial`): [18 §10](18%20-%20Workflows%20and%20Artifacts.md#10-database).

### `node.service_stop`
`id uuid` PK, `stopped_at`, `stop_reason text`, `resumed_at NULL`, `resume_reason text NULL`. One row per "Stop now, everything" ([04 §5.1](04%20-%20Node%20Protocol.md#51-stop-now-d93)); a unique index allows one row
without `resumed_at`, and while it exists nothing is claimed and user routes answer `503 NodeServiceDisabled`. The rows are kept as a record.

### `node.alarm`
The operator alarms ([17 §3.6](17%20-%20User%20Information%20and%20Notifications.md#36-operator-alarms-d92)): `id uuid` PK, `key text` (what is wrong), `severity`, `raised_at`, `over_at NULL`, `data jsonb`. A unique index on `key`
where `over_at IS NULL` keeps one open alarm per cause. Each account of `OperatorUserIds` also gets an event. An alarm over for more than 90 days is deleted.

### `node.job_log`
`job_id uuid` FK cascade, `seq int`, `at timestamptz`, `level smallint`, `message text` (≤ 500). PK `(job_id, seq)`.
At most 2,000 lines per job: insert, then delete everything older than the last 2,000 in the same statement batch.

### 2.1 Tables and columns in the user database
Some settings of this design belong to the account, not to a machine. They are in the **user database**, owned by `DiGi.User.PostgreSQL`. DiGi.Node never reads them
by SQL, only through `IUserDirectory` (§1.1).

| Table or column | Holds | Defined in | Built in |
|---|---|---|---|
| `users.shared_data_writer` `boolean NOT NULL DEFAULT false` | "May write shared data" | [07 §6.1](07%20-%20Security.md#61-who-may-write-shared-data-d99) (D99) | 2.7 |
| `users.script_author` `boolean NOT NULL DEFAULT false` | "May write own scripts" | [06 §4.3](06%20-%20Script%20Execution%20and%20Packages.md#43-who-may-write-scripts-and-the-record-d106) (D106) | Phase 4 |
| `users.assistant_machines` `boolean NOT NULL DEFAULT false` | "Assistant may use machines" | [19 §1.1](19%20-%20AI%20Permissions.md#11-who-may-let-the-assistant-use-machines-d107) (D107) | Phase 5 |
| `users.assistant_access` `smallint NOT NULL DEFAULT 0` | `AssistantAccess`: who may chat, and with which models. `0` = never set, counts as Off | [23 §8](23%20-%20Own%20AI%20Models.md#8-who-may-use-an-own-model-d112) (D112) | M2 |
| `users.sessions_valid_from` `timestamptz NULL` | When the account's sessions became valid: a session signed in before it is refused. `NULL` = no session ended, so a database that gains the column keeps the sessions it has. Moved by a password change, in the same transaction as the password | [21 §7](21%20-%20E-mail%20System.md#7-changes-in-existing-flows) | 1.18 |
| `user_model` | The account's own AI models, with the encrypted key | [23 §11](23%20-%20Own%20AI%20Models.md#11-data-routes-and-code) (D109) | M2 |
| `assistant_usage` | Messages and tokens per account and day | [23 §11](23%20-%20Own%20AI%20Models.md#11-data-routes-and-code) (D116) | M2 |
| `assistant_setting` | The limits of the assistants, for everybody and per account | [24 §6](24%20-%20Settings.md#6-storage-and-code) (D124) | M2 |

- **They go with the account:** the three tables have a foreign key with `ON DELETE CASCADE`. A user can delete a `user_model` row at any time; `assistant_usage` rows are kept 90 days.
- **Every change of one of the four switches is logged** through `Serilog.Modify.Log` with the account id, the old and the new value and the time. Adding, changing or
  deleting a model is logged with its id and service, never with the key or a part of it.
- A missing column, a missing row or an error counts as the most restrictive value.

## 3. Job states
```mermaid
stateDiagram-v2
    [*] --> Queued
    [*] --> AwaitingApproval: a model's request the user must answer
    AwaitingApproval --> Queued: approved
    Queued --> Canceled: package disabled, machine removed, or account deleted
    Queued --> Succeeded: late complete of an earlier claim
    Claimed --> Succeeded: late complete of an earlier claim
    CancelRequested --> Succeeded: complete arrived before the cancel took effect
    CancelRequested --> Failed: fail arrived before the cancel took effect
    AwaitingApproval --> Canceled: denied, 24 h without an answer, or AI paused
    Queued --> Claimed: node claims (lease)
    Queued --> Canceled: user cancels
    Queued --> Expired: waited 7 days for a machine
    Claimed --> Running: worker started
    Claimed --> Interrupted: lease expired
    Running --> Succeeded: complete
    Running --> Failed: fail / crash / timeout
    Running --> CancelRequested: user or node owner cancels, or node owner hands back on web
    Claimed --> Canceled: stopped by the operator
    Running --> Canceled: stopped by the operator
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
nothing was deployed when this was decided, so the stage-0 numbering that started at `Queued = 0` was replaced, not migrated. Terminal
states are ≥ 10, so "active" is the sargable `status < 10`. The rules for `Interrupted` are in
[16 §3](16%20-%20Interruptions%20and%20Slow%20Networks.md#3-job-states-with-interruptions).

## 4. Claim SQL (shape)
The claim goes through `node.node_access`, so the owners and the members of a node are claimed the same way, in the
fairness order of [15 §5](15%20-%20Shared%20Nodes.md#5-scheduling). One transaction, three statements:

```sql
-- 1. One claim per node at a time. Every @node value below comes from this row.
SELECT * FROM node.node WHERE id = @node_id AND revoked_at IS NULL FOR UPDATE;

-- 2. What the node already holds.
SELECT count(*) AS held_jobs,
       COALESCE(sum(reserved_threads), 0) AS threads,
       COALESCE(sum(reserved_memory_mib), 0) AS memory_mib,
       COALESCE(sum(reserved_disk_gib), 0) AS disk_gib
FROM node.job
WHERE claimed_node_id = @node_id AND status IN (2, 3, 4);
```

**The lock must be its own statement, before the other two.** In `READ COMMITTED` a statement reads the rows as they were when
it started. A claim that waited for the lock inside one big statement would still add up the reservations from before the
other claim, and book the same threads twice.

The conditions that decide whether a job may run on this node are **one C# constant**, used by both places that need them, so
they cannot differ. It is written `{fit(threads, memory, disk)}` below and stands for:

```sql
    (j.allowed_node_ids IS NULL OR @node_id = ANY (j.allowed_node_ids))  -- D61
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
AND (NOT @on_battery OR (@run_on_battery AND p.allow_on_battery))  -- D94
AND p.min_threads <= {threads}
AND p.memory_limit_mib <= {memory}
AND COALESCE(p.min_free_disk_gib, 0) <= {disk}
```

```sql
-- 3. The claim.
WITH access AS (
    SELECT a.user_id, a.role, a.allow_user_packages, a.allow_write, a.last_served_at,
           @node_older_than_24h AND a.accepted_at < now() - interval '24 hours' AS any_machine
    FROM node.node_access a
    WHERE a.node_id = @node_id
      AND a.accepted_at IS NOT NULL AND a.revoked_at IS NULL
      AND (a.user_id = @paired_by_user_id OR (@accept_shared_jobs AND a.approved_at_node IS NOT NULL))),  -- only the pairing account skips the local consent (D18, D53)
owner_waiting AS (  -- an owner's job for this node that could run on it when it is empty: no new member job meanwhile (D54)
    SELECT 1
    FROM node.job j
    JOIN access a ON a.user_id = j.user_id AND a.role = 1
    JOIN node.package p ON p.id = j.package_id AND p.disabled_at IS NULL
    WHERE @owner_jobs_first AND j.status = 1 AND j.node_id = @node_id
      AND {fit(@budget_threads, @budget_memory_mib, @budget_disk_gib)}
    LIMIT 1),
next AS (
    SELECT j.id, p.min_threads, p.preferred_threads, p.memory_limit_mib, p.min_free_disk_gib
    FROM node.job j
    JOIN access a ON a.user_id = j.user_id
    JOIN node.package p ON p.id = j.package_id AND p.disabled_at IS NULL
    WHERE j.status = 1
      AND (j.node_id = @node_id
           OR (j.target = 2 AND a.role = 1 AND a.any_machine AND NOT @node_disputed)
           OR (j.target = 3 AND a.any_machine AND NOT @node_disputed))
      AND (a.role = 1 OR NOT EXISTS (SELECT 1 FROM owner_waiting))
      AND (j.preferred_node_id IS NULL OR j.preferred_node_id = @node_id OR j.preferred_until <= now())
      AND {fit(@free_threads, @free_memory_mib, @free_disk_budget_gib)}
      AND (@max_concurrent_jobs = 0 OR @held_jobs < @max_concurrent_jobs)
    ORDER BY (a.role = 1 AND @owner_jobs_first) DESC, a.last_served_at ASC NULLS FIRST,
             (j.workflow_id IS NOT NULL) ASC,  -- within an account, single jobs before workflow jobs (D87)
             j.claimed_at ASC NULLS FIRST, j.created_at ASC
    LIMIT 1
    FOR UPDATE OF j SKIP LOCKED),
claimed AS (
    UPDATE node.job j
    SET status = 2, claimed_node_id = @node_id, claim_id = @claim_id, claimed_at = now(),
        attempts = j.attempts + 1, job_token_hash = @job_token_hash, reason = 0, interrupted_at = NULL,
        reserved_threads = GREATEST(next.min_threads,
            LEAST(@free_threads, COALESCE(NULLIF(next.preferred_threads, 0), @free_threads))),
        reserved_memory_mib = next.memory_limit_mib,
        reserved_disk_gib = COALESCE(next.min_free_disk_gib, 0)
    FROM next WHERE j.id = next.id
    RETURNING j.*),
history AS (
    INSERT INTO node.job_claim (id, job_id, node_id, claimed_at)
    SELECT c.claim_id, c.id, @node_id, c.claimed_at FROM claimed c),
served AS (
    UPDATE node.node_access a
    SET last_served_at = now()
    FROM claimed c
    WHERE a.node_id = @node_id AND a.user_id = c.user_id)
SELECT * FROM claimed;
```

The last line reads `claimed` itself, not the fairness update, so a claim that was made is always returned.

- **24-hour rule for "any machine" ([07](07%20-%20Security.md) T3):** a job that does not name its machine (`OwnNodes`, `AnyAccessibleNode`) is
  claimed only by a node paired more than 24 hours ago, for an account whose grant on it is more than 24 hours old. It holds
  for owners and members alike, so neither a newly paired nor a newly shared machine can draw jobs at once. `@node_older_than_24h` is computed from `node.created_at` by the server, not sent by the
  node. A rotated key does not restart the 24 hours: the rotation is signed by the old key, so it is still the same machine.
  `@node_disputed` is `disputed_at IS NOT NULL` (D38): such a machine gets only jobs that name it.
- The requirement parameters come from the claiming node's row: `@usable_processors` = `logical_processors ×
  max_cpu_percent / 100` (rounded down). A `NULL` parameter (a value the machine could not report) makes its
  comparison `NULL`, which filters the job out: **an unknown value never passes a minimum**. `@on_battery` is passed as
  `COALESCE(on_battery, false)`, because a desktop reports no battery, and `@run_on_battery` as `COALESCE(run_on_battery, false)`. The same rules live in `Query.NodeFitResult`
  for the web's fit routes; a fact runs one table of cases through both ([06 §2.1](06%20-%20Script%20Execution%20and%20Packages.md#21-requirements)).
- The **free budget** ([06 §3.2](06%20-%20Script%20Execution%20and%20Packages.md#32-machine-budget-and-concurrent-jobs)) is the node's reported `budget` minus the sums of `reserved_threads`,
  `reserved_memory_mib` and `reserved_disk_gib` over the jobs it holds (`Claimed`, `Running`, `CancelRequested`), read by statement 2
  under the node row's lock, so two concurrent claims of one node cannot both take the last threads. `@held_jobs` is the count
  of those jobs. The claim writes the grant: the preferred threads capped by the free ones, never below `min_threads`, which the
  condition has already checked against the free budget.
- **`resume` takes the same node lock first** and keeps the reservation of the claim. The tray resumes or gives up its journalled jobs before it
  claims ([16 §6.2](16%20-%20Interruptions%20and%20Slow%20Networks.md#62-start-after-an-unclean-stop-e1-e2-e4)), so nothing else has taken their place. Should the sum exceed the
  budget all the same (the user lowered it), the free budget is negative and the node claims nothing until a job ends.
- Facts: two concurrent claims never over-book one node; a grant is never below `min_threads`; an owner's job that this node can never
  run (GPU, hand-back hold, minimum) does not stop member jobs; every package in the fit table gives the same verdict in both
  uses of `{fit}`; a grant or a node younger than 24 hours gets no "any machine" job.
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
  only from its current state and `claim_id`, so only one of them succeeds. Whichever it is takes the attempt off
  (`attempts = GREATEST(attempts - 1, 0)`) and sets `handed_back_at` and `handed_back_node_id` in the same statement, so a hand-back never counts as an attempt and is never taken off twice. A cancel
  that arrives while a hand-back is in progress overwrites `reason`, so the job ends `Canceled`.
- `@accept_shared_jobs` and `@owner_jobs_first` come from the **node row** read by statement 1, never from a heartbeat body. The heartbeat writes `owner_jobs_first` as
  reported ([08 §5](08%20-%20Tray%20Application.md#5-local-settings)), but may only set `accept_shared_jobs` to `false`; `true` needs the signed consent of
  [04 §2.6](04%20-%20Node%20Protocol.md#26-actions-that-need-the-node-key). Fact: after a heartbeat with `acceptSharedJobs: true` on a row that says `false`, no shared job is claimed.
- Within one account, single jobs come before the jobs of a workflow (D87). Fact: a single job created after a workflow with
  100 queued jobs is claimed next.
- A job that came back to `Queued` after an interruption has a `claimed_at`, so it sorts after never-claimed jobs of
  the same account and the same kind (the queue guideline's fairness rule, §3 there).

**Sweep**, run in three places: before every claim; before every user read of jobs, for the caller's `user_id` only, so
a job never shows "Running" after its node died ([16 §2](16%20-%20Interruptions%20and%20Slow%20Networks.md#2-principles));
and every 60 s from `NodeSweepService`, for everyone, so that the events telling users about interruptions are written
while nobody is looking ([17 §7.2](17%20-%20User%20Information%20and%20Notifications.md#72-timely-events-need-a-timer)).
Statements 1 and 2 are **skipped for the first 180 s after the service starts, or after the kill switch is turned on again**, so a server outage never interrupts
every running job ([16 §7.1](16%20-%20Interruptions%20and%20Slow%20Networks.md#71-after-a-server-restart)).

Each statement takes **at most 1,000 rows** and skips rows another transaction holds; the timer repeats it until it finds fewer, and
the other two places run it once. Before a claim the sweep is limited to the jobs of the accounts with access to that node:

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
WHERE id IN (SELECT id FROM node.job
             WHERE status IN (2, 3, 4)
               AND claimed_at < now() - (@lease_seconds * interval '1 second')
               AND (@user_ids IS NULL OR user_id = ANY (@user_ids))
             ORDER BY claimed_at LIMIT @batch_size
             FOR UPDATE SKIP LOCKED)
RETURNING id, user_id, claimed_node_id, status;

-- Statements 2 to 5 pick their rows through the same sub-select (batch, account filter, SKIP LOCKED); it is left out here.

-- 2. May run again: back to Queued after the 10-minute window. Otherwise: Expired after the 24-hour limit (D59).
UPDATE node.job j
SET status = CASE WHEN p.idempotent AND j.attempts < p.max_attempts THEN 1 ELSE 13 END,
    finished_at = CASE WHEN p.idempotent AND j.attempts < p.max_attempts THEN NULL ELSE now() END
FROM node.package p
WHERE p.id = j.package_id
  AND j.status = 5
  AND j.interrupted_at < now() - (interval '1 second'
      * CASE WHEN p.idempotent AND j.attempts < p.max_attempts THEN @resume_window_seconds ELSE @resume_limit_seconds END)
RETURNING j.id, j.user_id, j.claimed_node_id, j.status;

-- 3. A model's request nobody answered within 24 hours (D61). Pause and a revoked token cancel theirs at once.
--    The same statement runs on node.workflow for a waiting workflow (D115).
UPDATE node.job
SET status = 12, reason = 18, finished_at = now()
WHERE status = 6
  AND created_at < now() - interval '24 hours'
RETURNING id, user_id;

-- 4. Waiting for something that will not come: the package was disabled, or the named machine is gone.
--    A job its own machine may still take back (D59) waits for that first.
UPDATE node.job j
SET status = 12, finished_at = now(),
    reason = CASE WHEN p.disabled_at IS NOT NULL THEN 21 ELSE 4 END
FROM node.package p
WHERE p.id = j.package_id
  AND j.status IN (1, 6)
  AND (j.interrupted_at IS NULL OR j.interrupted_at < now() - (@resume_limit_seconds * interval '1 second'))
  AND (p.disabled_at IS NOT NULL
       OR (j.target = 1 AND NOT EXISTS (SELECT 1 FROM node.node n WHERE n.id = j.node_id AND n.revoked_at IS NULL)))
RETURNING j.id, j.user_id, j.node_id, j.reason;

-- 5. A single job that has waited 7 days for a machine (D95). Jobs of a workflow end with its deadline.
UPDATE node.job j
SET status = 13, reason = 29, finished_at = now()
WHERE j.status = 1
  AND j.workflow_id IS NULL
  AND GREATEST(j.created_at, j.interrupted_at, j.handed_back_at) < now() - interval '7 days'
RETURNING j.id, j.user_id, j.node_id, j.reason;
```

Statement 5 counts from the moment the job last began to wait (`GREATEST` ignores `NULL`), and does not run while node features are switched off (D36, D93).
The creator is told one day before. Facts: a job that waited 7 days ends `Expired` with one event; one handed back yesterday does not; a workflow's job does not.

Before statement 4 the sweep disables the system packages that run as jobs and whose newer version was published more than 30 days ago (D102, [06 §5.1](06%20-%20Script%20Execution%20and%20Packages.md#51-how-long-old-versions-stay-usable-d102)).
Statement 4 writes the event "job cancelled" with its reason to the creator
([17 §3.3](17%20-%20User%20Information%20and%20Notifications.md#33-jobs)). Facts: a queued job of a disabled package and one for a removed machine end `Canceled` with their reason
and one event; a running job of a disabled package finishes; 2,500 expired leases are handled in three batches.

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
The periods were decided on 2026-12-18 (D95). Those for jobs, output files, intermediate files, events and waiting jobs are defaults that the Superuser can change
([24 §2](24%20-%20Settings.md#2-for-the-superuser)), and a user can keep their own jobs and files for a shorter time ([24 §3](24%20-%20Settings.md#3-for-the-user)). A shorter period starts after 7 days, and a value that cannot be
read deletes nothing ([24 §7](24%20-%20Settings.md#7-rules-for-a-change)).

| Data | Kept |
|---|---|
| Finished jobs and their logs | 90 days (the result is the deliverable; the log is diagnostics). The creator is told 7 days before ([17 §3.3](17%20-%20User%20Information%20and%20Notifications.md#33-jobs)) |
| A job or workflow with a **pinned output** | Its record (script, version, parameters, machine, times) stays as long as the pin, so the origin of the file stays known. Its log goes after 90 days (D95) |
| A single job that waits for a machine | Ends `Expired` after **7 days** without a start (§4, statement 5, D95). A workflow has its own deadline ([18 §5.5](18%20-%20Workflows%20and%20Artifacts.md#55-failure-cancellation-and-results)) |
| Events | 90 days; unresolved decisions are kept until resolved, and **Security events until read** (D25) |
| Revoked nodes | 30 days after `revoked_at`, then deleted (job rows keep `claimed_node_id`, without a FK) |
| Data of a deleted account, its jobs and user packages included | 7 days after the reconciliation sweep first misses the account, then deleted; jobs and packages one day later (§1.2) |
| User packages | While referenced by a job inside retention, or while not disabled, and the account exists |
| System packages | For good. A disabled package stays, for audit |
| Pairings | Deleted at the node's first session, 2 minutes after the token was issued, or on expiry |
| Access grants | Revoked and expired ones: 30 days, then deleted. Active ones: while the node exists |
| Claim history (`node.job_claim`) | With its job |
| Saved setups (`node.run_setup`) | Until the user deletes them, or with the account (D130) |
| Audit record of own scripts (`node.script_record`, stage 2) | 1 year, or until the account is deleted or a fresh start (§5.1) (D106, [06 §4.3](06%20-%20Script%20Execution%20and%20Packages.md#43-who-may-write-scripts-and-the-record-d106)) |

**Deleting sooner (phase 3, D95).** A user may delete a finished job or workflow of their own: the record, the log, the result and the output references go at
once, and a file goes with its last reference. It cannot be undone, and the page says so before. Data that a sink has stored in a shared table stays.

As built (DiGi.Node#39):
- `DELETE node/user/jobs?id=` and `DELETE node/user/workflows?id=`: session only, closed to models. 404 for a run that is not the caller's; 409 for one that has not ended, for a job of a workflow (the workflow is deleted) and for a workflow one of whose jobs a machine is still stopping.
- The references to the files the run made or took go, pinned ones too. A file stays when another run of the account has or takes it or is just uploading it, and when the user uploaded it. A file that nothing refers to leaves the disk with the next daily sweep.
- The caller's notices about the run go. The notice that a machine is disputed stays, without its link to the workflow, and so do the notices of other accounts.
- A saved setup stays; its last run is emptied.

### 5.1 Starting from scratch (D106)
After stage 2 the owner may want to clear the data and scripts of the first tries. This is a script in DiGi.Maintenance (`ClearNodeData.ps1`, phase 4), **run only when the
owner asks for it**. No page, route or scheduled task can start it.

| Cleared | Kept |
|---|---|
| Jobs, workflows, logs, checkpoints, claim history | Accounts, their switches and all settings |
| Artifacts of every kind with their files, pinned ones too | Paired machines, access rows, preferences, and saved setups of system scripts |
| Users' own scripts, with source and all versions, and the setups that use them | Signed system, library and tool packages |
| Events and the audit record of §5 | Releases of the tray, the configuration, the server log files |

- **Not touched: the shared tables** such as the stored solar results. They are in the GIS database, and clearing them is a separate decision.
- **Everybody or one account:** the script takes an optional account id.
- **It shows first, then asks.** Without `-Apply` it only lists the number of rows, files and GB per kind. With it, it repeats the list and asks for the database name to be typed.
- **Order:** node features are switched off first ("Stop now, everything", or the account's jobs), then the rows go in one transaction, then the files. An interrupted run can be
  started again. The owner switches the features on again.
- **It cannot be undone,** and there are no backups yet (D89). The script therefore offers to write the users' script sources to a folder before it deletes them.
- **Machines stay paired.** A late result of a cleared job gets 404 and is dropped from the outbox. Files of cleared scripts leave the machine's cache by its size limit, and an old
  approval fits only the same hash, so it opens nothing new.

Facts, on the test database: without `-Apply` nothing changes; every table is listed as cleared or kept, so a new table without a place in the list fails the fact; one account leaves the
others unchanged; a run interrupted between rows and files is completed by the next one; a paired machine runs the canary package afterwards.

## 6. Volume estimate
100 users × 3 nodes × a few jobs a day gives about 1,000 job rows a day and ≤ 2 M log rows within 90 days. That is
small for PostgreSQL. Heartbeats overwrite one row per node and add no rows. Claim history adds one row per claim
(about 1.1 per job with interruptions), and access rows are bounded by 20 members per node.
