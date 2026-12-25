# 24 — Settings (who can change which value)

Other documents fix many numbers: limits, periods, percentages. This one says **which of them can be changed without a release, by whom, and within which range**. The agreed number
is always the default, so a new installation behaves exactly as the other documents describe (D121–D125).

The **defaults** are the values agreed earlier. The owner accepted the **ranges** with D121–D125 (2026-12-18); those marked *agreed* come from earlier decisions.
The four keys `trial.elements`, `setups.maxPerAccount`, `estimates.maxPerHour` and `explorer.maxVariants` belong to [25](25%20-%20Runs%20and%20Results.md) and were accepted with it (D127, D130, D132).

## 1. Three levels
| Who | Changes | Where | Stored |
|---|---|---|---|
| **Superuser** (the operator) | The value for everybody, and for some limits another value for one account | GIS tray: the page "DiGi Node", section **Settings**; the assistant limits in the accounts part, next to the switches of D99, D106, D107 and D112 | `node.setting` (§6); `assistant_setting` in the user database |
| **Org Admin** (later, track O) | The limits marked **A** for a member of their own organization, never above what the Superuser allows | Settings → Organization ([22](22%20-%20Organizations%20and%20Permissions.md)) | The same tables, with a source of their own |
| **User** | Their own preferences, and stricter limits for their own account | Settings → Nodes and Integrations (§3) | The same tables |

Beside these levels, **the person at the machine** decides what that PC gives, in DiGi Node on that PC (§4). Those values are in its `settings.json` ([08 §5](08%20-%20Tray%20Application.md#5-local-settings)).

**There is no admin below the Superuser today** (D76). Until track O is built, the Superuser sets the values that an Org Admin could set later. `users.level` = Admin (100) still grants nothing.

**Which value counts:**

```text
allowed(account) = the Superuser's value for this account, else the Superuser's value for everybody, else the default
effective        = the stricter of allowed(account) and the user's own value, if there is one
```

- **For a limit, the user's own value can only be stricter.** It is kept as typed, so it counts again if the Superuser first lowers and later raises the limit. Preferences (§3, "free choice") have a range but no level above them.
- Once Org Admins exist, their value for a member stands between the two lines: the stricter one wins there too.
- **The server never changes a setting of a machine,** and no setting here can make a machine give more than its tray allows ([07](07%20-%20Security.md)).

## 2. For the Superuser
**A** = can also be set for one account. All values are whole numbers; an unlimited value does not exist.

### 2.1 Accounts, jobs and workflows
| Key | Meaning | Default | Range | A | Defined in |
|---|---|---|---|---|---|
| `nodes.maxPerAccount` | Machines per account | 10 | 1–100 | A | [04 §2.1](04%20-%20Node%20Protocol.md#2-pairing) |
| `nodes.maxMembers` (with sharing, D103) | Members per machine | 20 | 1–100 | — | [04 §8](04%20-%20Node%20Protocol.md#8-limits-enforced-in-code-not-by-prompt) |
| `jobs.maxActive` | Queued and running jobs per account | 20 | 1–200 | A | 04 §8 |
| `jobs.maxPerHour` | New jobs per account and hour | 60 | 1–1,000 | A | 04 §8 |
| `jobs.waitingDays` | A job nobody takes ends after | 7 days | 2–30 | — | D95 |
| `jobs.resumeWindowMinutes` | A silent machine's job is kept for it alone | 10 min | 5–30 (*agreed options, Q32*) | — | D59 |
| `jobs.resumeLimitHours` | The machine can take its job back for at most | 24 h | 1–168 | — | D59 |
| `workflows.maxRunning` | Running workflows per account | 5 | 1–20 | A | D87 |
| `workflows.maxJobsPerStep` | Jobs of one mapped step | 2,000 (until P0) | 10–10,000 | — | D87 |
| `workflows.deadlineDays` | A workflow ends at the latest after | 7 days | 1–30 | — | [18 §5.5](18%20-%20Workflows%20and%20Artifacts.md#55-failure-cancellation-and-results) |
| `packages.oldVersionDays` | An old version of a system package stays usable | 30 days | 0–180 | — | D102 |
| `trial.elements` (phase 3) | Elements of a trial run | 3 | 1–10 | — | [25 §3](25%20-%20Runs%20and%20Results.md#3-estimate-and-trial-run-d127), D127 |
| `setups.maxPerAccount` (phase 3) | Saved setups per account | 50 | 1–500 | A | [25 §6](25%20-%20Runs%20and%20Results.md#6-saved-setups-d130), D130 |
| `estimates.maxPerHour` (phase 3) | Estimates per account and hour | 60 | 10–600 | — | [25 §3](25%20-%20Runs%20and%20Results.md#3-estimate-and-trial-run-d127), D127 |
| `explorer.maxVariants` (track X) | Variants of one exploration | 200 | 10–2,000 | A | [25 §8](25%20-%20Runs%20and%20Results.md#8-design-explorer-d132), D132 |
| `scripts.maxCompilesPerHour` (stage 2) | Validating and saving own scripts | 30 | 1–60 | A | 04 §8 |

### 2.2 Storage and server load
| Key | Meaning | Default | Range | A | Defined in |
|---|---|---|---|---|---|
| `artifacts.quotaGB` | Stored files per account | 20 GB | 1–1,000 | A | [18 §4.3](18%20-%20Workflows%20and%20Artifacts.md#43-ownership-access-and-retention) |
| `artifacts.totalGB` | Stored files of all accounts | 100 GB | 10–10,000 | — | D88 |
| `artifacts.floorGB`, `artifacts.floorPercent` | Free disk space that always stays; the larger one counts | 50 GB, 10 % | 20–1,000, 5–50 | — | D88 |
| `steps.cpuPercent` | Processors a server step may use | 25 % | 5–50 | — | D88 |
| `steps.maxWaiting` | Waiting server steps per account | 20 | 1–100 | — | [18 §7](18%20-%20Workflows%20and%20Artifacts.md#7-server-steps) |
| `heartbeat.maxWaitSeconds` | How long a heartbeat is held open; `0` = long-poll off | 10 s | 0–60 (*agreed*) | — | D39 |
| `heartbeat.nextSeconds` | Heartbeat without long-poll | 15 s | 5–60 | — | [04 §3](04%20-%20Node%20Protocol.md#3-heartbeat-and-status) |
| `results.spotCheckPercent`, `results.spotCheckMinimum` | Results the server calculates again, per machine; at least this many buildings | 2 %, 5 | 2–100, 5–100 | — | D81 |

The spot check can only be made stricter than agreed, because it protects data that other people use.

### 2.3 How long data is kept
| Key | Meaning | Default | Range | Defined in |
|---|---|---|---|---|
| `retention.jobDays` | Finished jobs, their results and logs | 90 days | 30–365 | [05 §5](05%20-%20Database.md#5-retention) |
| `retention.outputDays` | Final output files, unless pinned | 90 days | 14–365 | D95 |
| `retention.intermediateDays` | Intermediate files of a finished workflow | 7 days | 1–30 | D95 |
| `retention.eventDays` | Activity feed; unread Security events stay longer, as agreed | 90 days | 30–365 | 05 §5 |

### 2.4 Assistants (track M)
These live in the user database, because the assistants work without DiGi.Node and both sites count together ([23 §7](23%20-%20Own%20AI%20Models.md#7-cost-and-limits)).

| Key | Meaning | Default | Range | A |
|---|---|---|---|---|
| `assistant.messagesPerHour` | Messages per hour, whichever model answers | 60 | 1–500 | A |
| `assistant.messagesPerDay` | Messages per day with DiGi's models | **0 until the Superuser sets it** (D107, D116) | 0–5,000 | A |
| `assistant.tokensPerDay` | Tokens per day with DiGi's models | **0 until the Superuser sets it** | 0–100,000,000 | A |
| `assistant.ownMessagesPerDay` | Messages per day with own models | 200 | 0–5,000 | A |
| `assistant.maxOwnModels` | Own models per account | 10 | 1–50 | A |

Who may use the assistants at all stays the setting of D112. A limit never opens anything for an account whose assistant is Off.

## 3. For the user
| Where | Setting | Default | Range | Kind |
|---|---|---|---|---|
| Settings → Nodes, card **Limits and storage** | Keep finished jobs for (`retention.jobDays`) | as allowed (90 days) | 14 days to the allowed value | stricter only |
| | Keep output files for (`retention.outputDays`) | as allowed (90 days) | 14 days to the allowed value | stricter only |
| Settings → Nodes → **Notifications** ([17 §6](17%20-%20User%20Information%20and%20Notifications.md#6-preferences)) | A job counts as long after (`notify.longJobMinutes`); it decides about the e-mail, so it is shown once e-mail exists | 30 min | 5–720 | free choice |
| | Say that a job cannot start after (`notify.cannotStartMinutes`) | 2 min | 2–60 | free choice |
| Settings → Integrations, card **AI permissions** ([19 §6](19%20-%20AI%20Permissions.md#6-where-the-user-sets-it)) | A model's request waits for an answer for (`ai.approvalHours`) | 24 h | 1–72 | free choice |
| | Active jobs, jobs per hour and running workflows of each AI model | 5, 20, 2 | up to the account's own limit (*agreed*, D61, D115) | stored and changed as in [19 §4](19%20-%20AI%20Permissions.md#4-rules) |
| Settings → Integrations, card **AI models** ([23 §3](23%20-%20Own%20AI%20Models.md#3-what-the-user-sees)) | Messages per day with my own models (`assistant.ownMessagesPerDay`) | as allowed (200) | 1 to the allowed value | stricter only |

```
┌ Limits and storage ──────────────────────────────────────────────────┐
│ Machines          3 of 10        Jobs running or waiting   4 of 20    │
│ Workflows         1 of 5         New jobs this hour        6 of 60    │
│ Stored files      7.2 of 20 GB   [███████░░░░░░░░░░░░░]               │
│ Keep finished jobs for  [90] days  (14–90)                            │
│ Keep output files for   [90] days  (14–90)   pinned files stay        │
│ [Save]  [Reset to default]                                            │
└──────────────────────────────────────────────────────────────────────┘
```

- The card also **shows** the limits that only the Superuser can change, with the current use, so nobody meets a limit by surprise. It names no other account.
- The default machine (D58), the categories of the notifications and the AI rules stay where they are.

## 4. At the machine
The complete list is [08 §5](08%20-%20Tray%20Application.md#5-local-settings). These are its numbers, with the switch for toasts, in a window opened with **More settings…**:

| Setting | Meaning | Default | Range |
|---|---|---|---|
| `MaxCpuPercent` | Processor share for all jobs | 75 | 10–90 |
| `MaxMemoryPercent` | Memory share for all jobs | 60 | 10–80 |
| `MinFreeMemoryGiB` | Below it no new job | 4 | 2–64 |
| `MaxDataDiskGiB` | Disk space for caches and job folders | 50 | 10–2,000 |
| `MinFreeDiskGiB` (new) | Disk space DiGi Node always leaves free | 20 | 20–500 |
| `PackageCacheGiB` (new) | Part of `MaxDataDiskGiB` for scripts and tools | 2 | 1–50 |
| `ArtifactCacheGiB` (new) | Part of it for input files used again | 5 | 1–500 |
| `MaxConcurrentJobs` | Jobs at once; `0` = as many as fit | 0 | 0–64 |
| `IdleMinutes` (new) | With `OnlyWhenIdle`: the PC counts as unused after | 5 | 1–60 |
| `InUseCpuPercent` (new) | With `OnlyWhenIdle`: the share that remains while somebody uses the PC | 10 | 5–50 |
| `StopOnBatteryPercent` (new) | With `RunOnBattery` off: a running job is interrupted at this battery level | 30 | 20–80 |
| `QuietWhileWorking` (named in 17 §6) | No toasts, except Security and Decisions | off | on, off |
| `LogDays` (new) | Keep the tray's log files for | 14 | 7–90 |

- **The upper ends keep the promise that the PC never locks up** ([06 §3.2](06%20-%20Script%20Execution%20and%20Packages.md#32-machine-budget-and-concurrent-jobs)): at least 10 % of the processor and 20 % of the memory stay outside the budget.
- **Rules between values:** both caches together fit into `MaxDataDiskGiB`; `InUseCpuPercent` is not above `MaxCpuPercent`. The window refuses other combinations and says which values disagree.
- A change of the processor share counts at once, also for running jobs. After a smaller memory or disk budget, nothing new is claimed until the running jobs fit.
- Only a person at the PC changes these values. No route does.

## 5. What is not a setting, and why
| Value | Why it stays fixed |
|---|---|
| Lifetime of codes, sessions, job tokens and keys; pairing, session and sign-in limits; "signed in within the last hour"; the 24 hours before a new machine gets "any machine" jobs | Security. A setting would let one wrong entry, or a stolen operator key, open what the design closes |
| Capabilities, sandbox mode, what a model may never do, actions that can never be "Allow" | Rules, not numbers |
| Package size, wall clock, memory and attempts of a user's script; signatures per hour and day | The **signer** checks them by itself, because it must not trust the API or its database ([07 §5](07%20-%20Security.md#5-signing-and-key-management)). A system package carries its limits in its signed manifest |
| `maxFailedPercent`, `batchSize` and parameters of a script | They belong to the signed workflow or to the form of each run |
| The 2 corrected runs in a row before a model must ask (D131) | A guard against a loop nobody watches |
| Request and part sizes, checkpoint and JSON sizes, tool calls per step, size of an answer | Bound to Cloudflare, nginx and memory. Another value needs a test, so it comes with a release |
| Lease 120 s, renewal 20 s, start grace 180 s, the 5 s rhythm of a full machine, backoff, request timeouts | They depend on each other ([16 §7](16%20-%20Interruptions%20and%20Slow%20Networks.md#7-lease-renewal-and-the-worker-during-an-outage-e6e9)). A wrong combination would interrupt healthy jobs |
| Tolerances of the solar results (D100) | Approved per solver version from a measurement |
| The turn of 10 minutes between Windows profiles (D55) | One profile's choice would take the other's protection away |
| The audit record of own scripts, 1 year (D106) | A record of who did what must not be shortened by the person it may concern |
| Head start 3 s, hand-back hold 15 min, colours of the load bar (60 and 85 %) | Hardly anybody would notice a difference. A setting costs a field, a text and facts |
| `Enabled`, `OperatorUserIds`, `ProblemReportAddress`, minimum versions, folders; `UserProviders` and the models in `Harness.json` | **They stay in the files on the server** (D98). They decide whether and where the service runs, so they must work without its database and are changed by hand |

## 6. Storage and code
**`node.setting`** in `node_main`:

| Column | Type | Notes |
|---|---|---|
| `key` | `text NOT NULL` | From the list in code. Keys are added, never renamed |
| `source` | `smallint NOT NULL` | `NodeSettingSource`: `Undefined = 0`, `Platform = 1` (everybody), `Account = 2` (the Superuser for one account), `User = 3`; `Organization = 4` is added with track O |
| `user_id` | `integer NULL` | `NULL` only for `Platform`. No foreign key; removed with the account by the sweep of [05 §1.2](05%20-%20Database.md#12-deleted-accounts-the-reconciliation-sweep) |
| `value` | `bigint NULL` | In the unit of the key. `NULL` only while a reset waits for its `effective_at` |
| `previous_value`, `effective_at` | `bigint NULL`, `timestamptz NOT NULL` | For a change that starts later (§7 rule 2); `previous_value` `NULL` = there was none |
| `reason`, `updated_at` | `text NULL`, `timestamptz NOT NULL` | The reason is required for `Platform` and `Account` |

`UNIQUE NULLS NOT DISTINCT (key, source, user_id)`. **No row means no value at that level**, and "Reset to default" deletes the row. `assistant_setting` in the user database has the same columns; there `user_id` is a
foreign key with `ON DELETE CASCADE`.

**The list itself is code, not data:** `NodeSettingDefinition` (key, unit, default, minimum, maximum, who may set it) in `DiGi.Node`, created by `Create.NodeSettingDefinitions`. A definition also carries the smallest own value of a user
where it differs (`retention.jobDays`: 14), and whether the setting is a free choice. `Query.NodeSettingResult` gives the
effective value for an account and where it comes from. Claim, limits, sweep and pages all use it, so there is one rule. The pages build their fields from the list they receive, so a new setting needs no new page. Each entry of that list carries its meaning (`Query.NodeSettingDescription`), its unit and the levels it may be set at, so a page keeps no list of its own.
The assistants' list and query are twins of these in the User libraries, because the assistants must work without DiGi.Node.

| Route | Who | Does |
|---|---|---|
| `GET node/admin/settings?userId=` | Operator (`key` header) | Every setting with meaning, unit, the levels it may be set at, default, range, value for everybody and, with `userId`, the values for that account |
| `POST node/admin/settings` `{ key, userId?, value, reason }` | Operator | Sets one value; `value: null` resets it. 400 for a value outside the range, naming the range |
| `GET node/user/settings` | Session | The caller's effective values, own values, ranges and current use. A range is `Minimum` to `Maximum`; where the user may go below `Minimum`, `UserMinimum` names the user's own smallest value (`retention.jobDays`: 14, minimum 30), else it is null or equal to `Minimum` |
| `POST node/user/settings` `{ key, value }` | Fresh session | Sets or resets one of the caller's own values; a key the user may not set answers 403 |
| `GET user/assistant/settings`, `POST user/assistant/settings` | Session; the `POST` a fresh one | The same for `assistant.ownMessagesPerDay`; the `GET` also gives the web server the effective limits before a message |

- **Closed to models:** the user routes refuse a token, and with `X-DiGi-Subject: Assistant` they answer 403 `NotForModels`. Otherwise a model could loosen its own limits. The web server reads the limits itself, outside
  any tool, so its call carries no such header.
- The GIS tray writes the Superuser's rows of `assistant_setting` directly, as it does with the switches per account ([05 §2.1](05%20-%20Database.md#21-tables-and-columns-in-the-user-database)), and checks the same range.
- The server keeps the values for everybody in memory, renews them at once after a change through a route and otherwise every 60 s. A change needs no restart.

## 7. Rules for a change
1. **A lower limit stops and deletes nothing.** An account above it keeps its machines, jobs and files, and can only add nothing new until it is below. The card says so: "12 of 10 machines. Remove one before you connect another."
2. **Shorter retention starts after 7 days,** because it deletes data. Until then the old period counts and the change can be taken back. The page first shows how many jobs, files and GB will go. When the Superuser shortens it, every
   account concerned gets a Notice with the date. When it starts, the sweep recalculates the dates of unpinned files. A longer period counts at once for everything that still exists.
3. **Values that depend on each other are checked together,** and the refusal names both: `retention.outputDays` is not above `retention.jobDays`, so a file never outlives its origin (a pin keeps both, D95); `workflows.maxRunning` is
   not above `jobs.maxActive`. If two levels together break such a rule, the stricter value counts for both. A change is checked against the values as they will be once shorter
   retention periods that still wait have started, so both periods can be shortened on the same day.
4. **The limits of an AI model are cut to the account's** when they are read, so a lower account limit also holds for models.
5. **The people concerned are told.** A change for one account gives that account a Notice with the old and the new value. Of the changes for everybody, only shorter retention sends a Notice; the card shows the others.
6. **Every change is logged** through `Serilog.Modify.Log` with key, source, account id, old and new value, and the time, for the operator also the reason.
7. **Texts name the current value,** never a number typed into the page: "kept 90 days" in "What DiGi Node collects", the messages about limits, the warnings before a deletion.
8. **A stored value outside the range** (a release narrowed it) counts as the nearest end of the range and is logged at Error.
9. **A value that cannot be read never deletes and never opens:** the sweep deletes nothing in that run, and a new job, upload or message is refused with 503.

## 8. Facts and checks
- Every entry of the list: the default lies inside the range and equals the number in §2–§4; without any row every limit has its agreed value.
- A case table for `Query.NodeSettingResult`: only the default; everybody; one account above and below that; the user stricter; the user above the allowed value; an unknown key; a value outside the range.
- Each end of a range is accepted and one step beyond is refused with 400, at every level. Each pair of rule 3 is refused in both orders.
- A user cannot set a key of the Superuser, another account's value, or a looser limit. A token, a session that is not fresh (for the `POST`) and the Assistant's header are refused.
- A lowered machine limit removes nothing and refuses the next pairing with 409. A lowered `jobs.maxActive` lets running jobs finish.
- Shorter retention deletes nothing on day 6, deletes on day 8, and nothing at all if it was taken back; a reset that shortens waits too; an unreadable table deletes nothing.
- An account without a value for DiGi's models gets no answer from them (the 0 of §2.4).
- The tray: a value out of range and two caches above the disk budget are refused in the window; a new `StopOnBatteryPercent`, `IdleMinutes` and `InUseCpuPercent` each change the behaviour of [08 §5](08%20-%20Tray%20Application.md#5-local-settings).
- `ClearNodeData.ps1` keeps the settings ([05 §5.1](05%20-%20Database.md#51-starting-from-scratch-d106)).
- Browser check of the cards on desktop and phone, both sites.

## 9. When it is built
With the part it belongs to, so no limit is first written as a constant and changed later. The list, the table and the user's card come in phase 1, the Superuser's page with issue 2.9, the assistant limits with M2 to M4. Until 2.9 the
operator uses the admin route or leaves the defaults ([12](12%20-%20Roadmap.md)).

## 10. Alternatives considered
| Alternative | Why not |
|---|---|
| All values in `Node.json` | A file edit on the server for each change, no value per account, no page for the user |
| Every number a setting | Security values and values that depend on each other would be one typing error away from a fault (§5) |
| The user may raise limits as well | The limits protect the server and the other accounts. A user asks the operator, who can set a value for one account |
| An `unlimited` value | One script in a loop fills the server. The upper end of the range is generous and still an end |
| An admin role now, between Superuser and user | Two accounts exist (D76). Track O already designs that role, and the settings are ready for it |
