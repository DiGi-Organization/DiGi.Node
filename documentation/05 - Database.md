# 05 — Database

Owner: `DiGi.Node.PostgreSQL`. Idempotent DDL in `Create/TableAsync_*.cs`, run lazily by the converter as
DiGi.User.PostgreSQL does. Reads go in `Query/`, writes in `Modify/` (`Coding - PostgreSQL.md` §1).

## 1. Where the tables live
**Recommendation: schema `node` inside the existing `user_main` database.** Every node row belongs to a user, and
`user_access_tokens` already shows the pattern of a foreign key `email → users(email) ON DELETE CASCADE`. A separate
database could not hold that foreign key, because PostgreSQL has no cross-database foreign keys
(`Coding - PostgreSQL.md` §6: every table in a statement on the same database). Deleting a user then removes their
nodes, jobs and scripts with no cleanup task.

The connection file is `user files/Node_PostgreSQL_Main.conf`, pointing at the same database. It is deployed with the
`DiGi.WebAPI.WindowsService` extensions and never with the tray (Q9 in [13](13%20-%20Decisions%20and%20Open%20Questions.md)).
Facts use `Node_PostgreSQL_Test.conf` against a test database (`Coding - PostgreSQL.md` §6).

## 2. Tables
### `node.node`
| Column | Type | Notes |
|---|---|---|
| `id` | `uuid` PK | Generated at pairing |
| `email` | `text NOT NULL` | FK `users(email) ON DELETE CASCADE`; index |
| `credential_hash` | `text NOT NULL UNIQUE` | SHA-256 hex of `digi_node_…` |
| `previous_credential_hash` | `text NULL` | Valid until `previous_valid_until` (rotation overlap) |
| `previous_valid_until` | `timestamptz NULL` | |
| `machine_name` | `text NOT NULL` | `Environment.MachineName`, as reported |
| `display_name` | `text NULL` | The tray's override. `NULL` means "use `machine_name`". 1–100 characters, no control characters |
| `app_version`, `worker_version`, `runtime_api` | `text` | From the heartbeat |
| `os_version`, `cpu_count`, `memory_mib`, `gpu` | | From the heartbeat. Shown on hover |
| `state` | `smallint NOT NULL DEFAULT 0` | The node's own state (`Idle`, `Busy`, `Paused`, `Updating`) |
| `last_seen_at` | `timestamptz NULL` | |
| `last_ip_country` | `text NULL` | Coarse location only; never the IP itself (privacy) |
| `created_at`, `revoked_at` | `timestamptz` | |

### `node.pairing`
`device_code_hash text PK`, `user_code text UNIQUE`, `machine_name`, `os_version`, `app_version`, `request_ip_country`,
`expires_at`, `approved_email NULL`, `approved_name NULL`, `node_id NULL`. Rows are deleted on read or on expiry.

### `node.package`
| Column | Type | Notes |
|---|---|---|
| `id` | `uuid` PK | |
| `sha256` | `text NOT NULL UNIQUE` | Hash of the ZIP; the content address |
| `name`, `version` | `text NOT NULL` | `UNIQUE (name, version, owner_email) NULLS NOT DISTINCT` (`Coding - PostgreSQL.md` §2) |
| `owner_email` | `text NULL` | `NULL` for a system package |
| `trust` | `smallint NOT NULL` | `System = 1`, `User = 2` |
| `manifest` | `jsonb NOT NULL` | Entry point, capabilities, parameter schema, `runtimeApi`, dependency hashes |
| `signature` | `bytea NOT NULL` | ECDSA P-256 + SHA-256 over the canonical manifest bytes ([06 §2](06%20-%20Script%20Execution%20and%20Packages.md#2-the-package)) |
| `content` | `bytea NULL` | The ZIP, if stored in the database (≤ 50 MiB). Otherwise `content_path` |
| `content_path` | `text NULL` | A file in the package store folder on the API server |
| `source` | `text NULL` | C# source of a user package (stage 2/3), kept for audit and re-compilation |
| `created_by` | `smallint` | `Pipeline`, `User`, `Assistant` (stage 3) |
| `created_at`, `disabled_at` | `timestamptz` | A disabled package can no longer be queued. Running jobs finish |

### `node.job`
| Column | Type | Notes |
|---|---|---|
| `id` | `uuid` PK | |
| `email` | `text NOT NULL` | Owner. FK cascade. **Every user-facing query filters on it** |
| `package_id` | `uuid NOT NULL` | FK `node.package` |
| `node_id` | `uuid NULL` | Target node. `NULL` = any available node of the owner |
| `claimed_node_id` | `uuid NULL` | Who holds the lease |
| `input` | `jsonb NOT NULL` | ≤ 256 KiB |
| `status` | `smallint NOT NULL` | §3 |
| `progress_current`, `progress_total` | `bigint NULL` | |
| `progress_message` | `text NULL` | ≤ 500 characters |
| `claimed_at` | `timestamptz NULL` | Lease start/renewal (queue guideline naming) |
| `attempts` | `int NOT NULL DEFAULT 0` | |
| `job_token_hash` | `text NULL` | Cleared when the job ends |
| `result` | `jsonb NULL` | ≤ 1 MiB |
| `error_type`, `error_message` | `text NULL` | |
| `created_at`, `started_at`, `finished_at` | `timestamptz` | |

Indexes: `(email, created_at DESC)` for the user's list; `(claimed_at ASC NULLS FIRST, created_at ASC) WHERE status = 0`
for the claim; `idx_job_attempts` (queue guideline §2).

### `node.job_log`
`job_id uuid` FK cascade, `seq int`, `at timestamptz`, `level smallint`, `message text` (≤ 500). PK `(job_id, seq)`.
At most 2,000 lines per job: insert, then delete everything older than the last 2,000 in the same statement batch.

## 3. Job states
```mermaid
stateDiagram-v2
    [*] --> Queued
    Queued --> Claimed: node claims (lease)
    Queued --> Canceled: user cancels
    Claimed --> Running: worker started
    Claimed --> Queued: lease expired, attempts < max
    Running --> Succeeded: complete
    Running --> Failed: fail / crash / timeout
    Running --> CancelRequested: user cancels on web
    CancelRequested --> Canceled: node acknowledges, or lease expires
    Running --> Expired: lease expired, attempts >= max
    Claimed --> Expired: lease expired, attempts >= max
    Succeeded --> [*]
    Failed --> [*]
    Canceled --> [*]
    Expired --> [*]
```

`NodeJobStatus` values (stored as `smallint`, added and never renumbered): `Queued = 0`, `Claimed = 1`, `Running = 2`,
`CancelRequested = 3`, `Succeeded = 10`, `Failed = 11`, `Canceled = 12`, `Expired = 13`. Terminal states are ≥ 10, so
"active" is the sargable `status < 10`.

## 4. Claim SQL (shape)
```sql
WITH next AS (
    SELECT j.id
    FROM node.job j
    JOIN node.package p ON p.id = j.package_id AND p.disabled_at IS NULL
    WHERE j.status = 0
      AND j.email = @email
      AND (j.node_id IS NULL OR j.node_id = @node_id)
      AND (p.manifest->>'runtimeApi')::int <= @runtime_api
    ORDER BY j.claimed_at ASC NULLS FIRST, j.created_at ASC
    LIMIT 1
    FOR UPDATE OF j SKIP LOCKED)
UPDATE node.job j
SET status = 1, claimed_node_id = @node_id, claimed_at = now(), attempts = j.attempts + 1,
    job_token_hash = @job_token_hash
FROM next WHERE j.id = next.id
RETURNING j.*;
```
Before the claim, an expired-lease sweep moves `Claimed`/`Running` rows whose `claimed_at + lease < now()` back to
`Queued`, or to `Expired` when `attempts >= @max_attempts`, and logs each expired job at Error (queue guideline §4).
`CancelRequested` rows with an expired lease become `Canceled`.

## 5. Retention
| Data | Kept |
|---|---|
| Finished jobs and their logs | 90 days (the result is the deliverable; the log is diagnostics) |
| Revoked nodes | 30 days after `revoked_at`, then deleted (job rows keep `claimed_node_id`, without a FK) |
| User packages | While referenced by a job inside retention, or while not disabled |
| System packages | For good. A disabled package stays, for audit |
| Pairings | Deleted on read or expiry |

## 6. Volume estimate
100 users × 3 nodes × a few jobs a day gives about 1,000 job rows a day and ≤ 2 M log rows within 90 days. That is
small for PostgreSQL. Heartbeats overwrite one row per node and add no rows.
