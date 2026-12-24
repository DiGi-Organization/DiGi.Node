# 08 — Tray Application (DiGi.Node.UI)

## 1. Shape
- `DiGi.Node.UI.exe`: `WinExe`, `net10.0-windows10.0.19041.0` (Windows notifications need it; it adds about 25 MB of Windows SDK
  assemblies), WPF window inside
  `NodeTrayApplicationContext : DiGi.UI.Windows.Classes.TrayApplicationContext<MainWindow>`, the same pattern as
  `GISPostgreSQLTrayApplicationContext`.
- `DiGi.Node.Worker.exe`: console, `net10.0`, no UI, started per job ([06 §3](06%20-%20Script%20Execution%20and%20Packages.md#3-the-worker-process)).
- **Dependencies of the tray, kept small:** `DiGi.UI.Windows` (18 KB), `DiGi.Node` (contracts), `DiGi.Node.Runtime`,
  `Velopack`, BCL `ECDsa` (P-256, IEEE P1363 encoding) for signature checks (no native crypto dependency; D43), and
  `DiGi.Serilog` for the tray's own log. **No** DiGi.GIS, DiGi.Geometry or Npgsql: calculation libraries arrive as
  packages.
- Install folder: `%LOCALAPPDATA%\DiGi.Node\` (Velopack layout). Data: a **separate folder next to it**,
  `%LOCALAPPDATA%\DiGi.Node.Data\` (settings, identity, journal, outbox, cache, tools, jobs, logs), because running
  `Setup.exe` again to repair the app, and uninstalling, delete the whole install folder (D6, checked in Velopack's source
  on 2026-12-18). The data survives updates and repairs; uninstalling removes it as described in [09 §7](09%20-%20Installer%20and%20Updates.md#7-uninstall).
- Single instance (D44): `TrayApplicationContextOptions.SingleInstanceName = "DiGi.Node.UI"`, a shared option in
  DiGi.UI.Windows (issue 1.6). The context takes the mutex `Global\DiGi.Node.UI-<user SID>` before it creates the icon,
  so one Windows user runs one tray across all sessions, and one node key never has two claim loops. A second start
  sends `activate` over `\\.\pipe\DiGi.Node.UI-<user SID>`, which brings the existing window forward, and exits
  (`IsSecondaryInstance` → `Shutdown()`). If the running tray is in another Windows session, the second start shows
  "DiGi Node is already running in another Windows session" instead. After a crash the abandoned mutex counts as
  acquired; a Velopack restart waits for the old process to exit. Another Windows account could create the mutex or the pipe
  first: the tray checks the owner of an existing object, and when it is not the current user it does not start and says so ([07](07%20-%20Security.md) T22).

## 2. Tray icon and menu
| Element | Behaviour |
|---|---|
| Icon | DiGi node icon. `SetIndicator(...)` dot: green = available, blue = busy (animated icons while a job runs, `SetAnimated(true)`), grey = paused, red = disconnected or sandbox failure, amber = update available |
| Hover (`GetHoverText`) | `Studio workstation — Busy` / `Solar radiation 4,210 / 12,000 (35 %)` / `Solar radiation for a…@…pl (35 %)` / `Offline — job waiting (8 min)` / `Update 0.1.4 available` |
| Menu | Open · Pause / Resume · Cancel current job · *Update and restart* (shown only when an update is downloaded) · Open in browser (`/settings/nodes`) · Exit |
| Notifications | Toasts for the events about this machine of severity Notice and above ([17 §3](17%20-%20User%20Information%20and%20Notifications.md#3-event-catalogue)): paired, jobs starting and ending on it (a member's included), approvals and consents needed at the machine, updates, sandbox failures, removal, lost and restored connection, a job resumed after an interruption. "Quiet while I work" mutes toasts, never decisions or security events. A toast is an XML document, and its text holds names chosen by others (a script, a member's address), so it is built with an XML writer that escapes them, never by joining strings; a fact shows a name with `<`, `&` and `"` as text. The toast's buttons carry only an event id, never a link from the text. One read of events shows at most five toasts, decisions and security events first, then one "N more events" (D137); what exists at a machine's first read is history and shows none. The tray registers its application id under `HKCU\Software\Classes\AppUserModelId`; a click on a toast after the tray has exited does nothing |
| Activity | The window's **Activity** list: the same events, newest first, kept locally 30 days and refreshed through `eventSerial` ([04 §3](04%20-%20Node%20Protocol.md#3-heartbeat-and-status)) |

## 3. Main window
```
┌ DiGi Node ──────────────────────────────────────────────────────── ─ × ┐
│ ┌────────────────────────────────────────────────────────────────────┐ │
│ │ (PC)  Studio workstation                         ✎ Rename  [Pause] │ │
│ │       ● Busy                                                       │ │
│ │ ────────────────────────────────────────────────────────────────── │ │
│ │ Version 0.1.3 · Sandbox OK                                         │ │
│ │ Ryzen 9 7950X · 16C/32T · 64 GB · RTX 5090 32 GB · speed 31,200    │ │
│ │ ◔ Measure again                                                    │ │
│ └────────────────────────────────────────────────────────────────────┘ │
│ ┌────────────────────────────────────────────────────────────────────┐ │
│ │ Update 0.1.4 is available                     [Update and restart] │ │
│ └────────────────────────────────────────────────────────────────────┘ │
│ ┌────────────────────────────────────────────────────────────────────┐ │
│ │ Solar radiation (digi.solar.buildingradiation 1.0.0)               │ │
│ │ for a…@…pl (shared)   Sandbox: AppContainer                        │ │
│ │ ███████████████████████░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░ │ │
│ │ 4,210 / 12,000 (35 %)                                              │ │
│ │ Tile 41/118, batch 3/7                    [Hand back] [Cancel job] │ │
│ └────────────────────────────────────────────────────────────────────┘ │
│ ┌────────────────────────────────────────────────────────────────────┐ │
│ │ Activity                                                           │ │
│ │ ● Job “Solar radiation” started.                                   │ │
│ │   today 09:14                                                      │ │
│ │ ● The computer was offline for 14 minutes.                         │ │
│ │   yesterday 11:20                                                  │ │
│ └────────────────────────────────────────────────────────────────────┘ │
│ ┌────────────────────────────────────────────────────────────────────┐ │
│ │ Settings                                          [More settings…] │ │
│ │ [x] Start with Windows                                             │ │
│ │ [ ] Only when idle                                                 │ │
│ │ Max CPU                                                     [75] % │ │
│ └────────────────────────────────────────────────────────────────────┘ │
│    Diagnostics ▾   About this machine's data   Remove this machine…    │
└────────────────────────────────────────────────────────────────────────┘
```

The windows have the look of the DiGi web pages: `Themes/DiGi.xaml` of DiGi.Node.UI holds the colours of `digi-web.css` and the cards, banners and buttons of the settings pages and
the GIS Assistant. Each part is a card; the machine and the settings are always there, the others only when they have something to say. What needs attention is a banner: amber for an update, a lost connection or an old Windows,
red for an error or a failed sandbox check, blue for a notice, green for a resumed job. While a contrast theme of Windows is on, `HighContrast.xaml` replaces the palette; the main window takes a change of it at the next start.

**More settings…** opens a window with every setting of §5, each with its range, its default and an icon that resets it to the default; the icon is active only while the value differs. **Diagnostics** holds the logs folder,
Copy diagnostics and Report problem (§7). A setting whose effect is not built yet (`AutoApproveOwnScripts`, `AcceptSharedJobs`)
says so in that window.

**Not in the window yet, so not in the sketch:** the account this machine belongs to (masked), the members it is shared with, each with **Allow**, beside the switch **Allow shared jobs**, and
the recent jobs with their result, items, duration, time and **Details**. A machine's session has no route that gives them; the **Activity** list shows how jobs ended.

**As built (DiGi-Organization/DiGi.Node#8):** under the line of the computer is a button that measures the speed (**Measure again** once there is one). It is shown only when the
sandbox check passed, and says when it waits or measures. A job shows its sandbox under its name. While it is offline, the window and the hover text say how long it goes on; that is
the time until the server can no longer take it back ([16 §7](16%20-%20Interruptions%20and%20Slow%20Networks.md#7-lease-renewal-and-the-worker-during-an-outage-e6e9)), usually about 24 hours, not a few minutes.

**Remove this machine…** is a button of the window, shown once the machine was paired. After a question it ends the jobs,
tells the server (`POST node/nodes/self/remove`, signed by the node key, a best effort as at uninstall), then deletes
`identity.json`, the node keys and what was held for jobs; unconfirmed results go to `outbox\rejected`. When the server
cannot be told, it says so: the machine then has to be deleted on the web page as well.

**Loading** (`Coding - WPF Deferred Loading.md`): the window opens at once with what the tray already knows. Whatever comes from the server
(members, recent events, the account of a job) is read in the background through a `Func<CancellationToken, Task<T?>>` with a progress bar at the bottom left;
a failed read says "unknown", never an empty list; `Closed` cancels the read. STA facts cover no read, pending, completed, failed, and closed before the data arrives; the
layout is checked in an off-screen render.

The window also has **About this machine's data**: what this machine sends, who can see it, and how long it is kept
([17 §4.1](17%20-%20User%20Information%20and%20Notifications.md#41-what-digi-node-collects-panel)).

States the window handles:
1. **Not paired:** a "Connect this machine to your DiGi account" button. It starts pairing ([04 §2](04%20-%20Node%20Protocol.md#2-pairing)),
   shows the code large, opens the browser, and polls. A hint says that the page can also replace an existing machine, for example after a reinstall; the
   choice is made there ([04 §2.2](04%20-%20Node%20Protocol.md#22-re-pairing-and-reinstall)).
2. **Paired:** as in the sketch. The first time, one line says what the machine gives: "DiGi Node may use up to 24 of 32 threads, 38 GB of memory and 50 GB of disk.
   [Change]". It asks nothing and disappears once it is closed (D94).
3. **Removed:** "This machine was removed from your account" plus "Connect again", after three refused sessions in a
   row. The node key stays until the next successful pairing ([04 §2.3](04%20-%20Node%20Protocol.md#23-deleting-a-machine), D134).
4. **Update required (426):** a banner with the update button only. No jobs run.
5. **Sandbox failed:** a red banner, a link to the diagnostics, no jobs.
6. **Offline:** "Cannot reach DiGi". It retries with backoff and jitter (1 s → 60 s for a held job, 5 s → 5 min when
   idle) and keeps the last state visible. A running job keeps running: "Offline — the job continues and reports when
   the connection is back (8 min left)" ([16 §7](16%20-%20Interruptions%20and%20Slow%20Networks.md#7-lease-renewal-and-the-worker-during-an-outage-e6e9)).
7. **Resumed:** after a restart or a reconnect, "Resumed 'Solar radiation' from 35 %" for a few seconds.
8. **Waiting for another Windows user:** "Another Windows user on this computer is running a DiGi job. Yours starts when
   theirs finishes" (D55, [15 §10](15%20-%20Shared%20Nodes.md#10-case-b-several-windows-accounts-on-one-pc)).

The window shows the account a running job belongs to (masked e-mail, "(shared)" for a member's job) and the members
of the machine, but never a member's job input, result or log ([15 §7](15%20-%20Shared%20Nodes.md#7-who-sees-what)).
**Cancel job** works for any job on the machine, a member's included. The tray does not know who sits at the PC, so the job's creator reads "Cancelled at the machine",
not "by the owner" (`AtMachine`). **Hand back** next to it returns the job to the
queue instead, after a confirmation; it is disabled for a script that cannot be restarted (D54, [15 §5.1](15%20-%20Shared%20Nodes.md#51-hand-back)).

## 4. Machine name
- Default: `Environment.MachineName`.
- **Rename** sets a local `DisplayName` (1–100 characters, no control characters). It is saved in
  `DiGi.Node.Data\settings.json` and sent with every heartbeat. The server stores `display_name` separately from
  `machine_name`, so the web shows "Studio workstation (JAKUB-WS)". Clearing the override returns to the Windows name.
- The tray is the only place to rename (brief F3, D45): the web page shows the name read-only with the hint "Rename it
  in DiGi Node on that machine", and no route changes it. Renaming from the web as well was rejected: the next heartbeat
  would overwrite it unless a second synced setting with a conflict rule were added, for a cosmetic field.

## 5. Local settings
`DiGi.Node.Data\settings.json`, written by the tray only. It is not a `*.conf` and holds **no secret**. The range of each number is in [24 §4](24%20-%20Settings.md#4-at-the-machine):

| Setting | Default | Effect |
|---|---|---|
| `DisplayName` | `null` | §4 |
| `StartWithWindows` | `true` | `HKCU\...\Run` entry (no admin). Velopack hooks keep it pointing at the current version |
| `MaxCpuPercent` | 75 | CPU hard cap on the budget Job Object, for all jobs together; the budget in threads ([06 §3.2](06%20-%20Script%20Execution%20and%20Packages.md#32-machine-budget-and-concurrent-jobs)). Sent to the server |
| `MaxMemoryPercent` | 60 | The budget in memory; a hard backstop limit on the budget Job Object. Sent to the server |
| `MinFreeMemoryGiB` | 4 | Below it the node claims nothing; below half of it for 60 s the newest job is interrupted |
| `MaxDataDiskGiB` | 50 | Caches and job folders together. Whatever the value, the tray keeps `MinFreeDiskGiB` of the disk free (D94): it reports a smaller disk budget and empties its caches first |
| `MinFreeDiskGiB` | 20 | The free space of the line above. It can be raised, not lowered |
| `PackageCacheGiB`, `ArtifactCacheGiB` | 2, 5 | The parts of `MaxDataDiskGiB` for packages and tools, and for input files used again ([18 §4.2](18%20-%20Workflows%20and%20Artifacts.md#42-storage-and-transfer)) |
| `MaxConcurrentJobs` | `0` (automatic) | At most this many jobs at once; `0` = as many as the budget fits, `1` = one at a time. Sent to the server |
| `OnlyWhenIdle` | `false` | Claim only after `IdleMinutes` without input (`GetLastInputInfo`). When the user returns, running jobs continue under a CPU cap of `InUseCpuPercent` until `IdleMinutes` without input, and a `gpu` job is handed back (D46). The tooltip says "Running slowly while you use this PC" |
| `IdleMinutes`, `InUseCpuPercent` | 5, 10 | The two numbers of `OnlyWhenIdle`. Shown only while it is on |
| `Paused` | `false` | No claims. A running job finishes unless it is cancelled |
| `AutoApproveOwnScripts` | `false` | Skips the first-run confirmation for **user** packages written by the owner. Never for packages written by the assistant, never for a member's packages, and never for one that uses `files.read.user-picked`, whose file the user picks at the machine each time ([07](07%20-%20Security.md) T2, T14, T25) |
| `AcceptSharedJobs` | `false` | Claim jobs of other accounts (co-owners and members), not only those of the account that paired the machine (D53), and only of the accounts approved one by one in `ApprovedAccess` (D18). The local consent that a web grant alone cannot give ([15 §3.1](15%20-%20Shared%20Nodes.md#31-consent-at-the-machine)). The heartbeat can only switch it off at the server; switching it on needs the consent request signed by the node key ([04 §2.6](04%20-%20Node%20Protocol.md#26-actions-that-need-the-node-key)) |
| `OwnerJobsFirst` | `true` | The owners' queued jobs (co-owners included, D53) are claimed before members', and no new member job starts while an owner's job for this machine waits for room (D54, [15 §5](15%20-%20Shared%20Nodes.md#5-scheduling)). Sent in the heartbeat |
| `RunOnBattery` | `false` | Off: no new jobs on battery (§5.1, D94). On: jobs run on battery, except those of a package with `allowOnBattery: false`. Shown only on a machine with a battery. Sent in the heartbeat |
| `StopOnBatteryPercent` | 30 | The battery level at which a running job is interrupted (§5.1). Shown only on a machine with a battery |
| `KeepAwakeWhileRunning` | `true` | `SetThreadExecutionState` stops idle sleep while a job runs or its outputs are being uploaded **and the machine is plugged in** ([16 §6.3](16%20-%20Interruptions%20and%20Slow%20Networks.md#63-shutdown-sleep-and-exit-e2-e3-e5)) |
| `UpdateWhenIdle` | `false` | Install a downloaded update by itself as soon as no job runs, no result waits, nothing is measured or paired and every window of DiGi Node is closed ([09 §5](09%20-%20Installer%20and%20Updates.md#5-the-update-flow-in-the-tray)). Off: the user clicks "Update and restart" |
| `QuietWhileWorking` | `false` | "Quiet while I work": no toasts except Security and Decisions ([17 §6](17%20-%20User%20Information%20and%20Notifications.md#6-preferences)) |
| `LogDays` | 14 | How long the tray keeps its log files (§7) |
| `OfferModel`, `ModelPort`, `OfferedModels` (track M) | `false`, found automatically, none | "Use the model on this computer in my DiGi assistants": LM Studio or Ollama on `127.0.0.1`, only the models the user ticked (D119), only for the account that paired the machine ([23 §5](23%20-%20Own%20AI%20Models.md#5-a-model-on-the-users-own-computer), D109). A token of the local program is kept apart, encrypted with Windows DPAPI |

`settings.json`, `identity.json`, `journal.json`, `claims\<jobId>.json` (the claim of each held job, without its job token) and the outbox are written atomically (temp file, flush to disk,
one rename over the old file), so a power cut leaves the old file or the new one ([16 §2](16%20-%20Interruptions%20and%20Slow%20Networks.md#2-principles)).

**Who can change these files.** They are protected from other Windows accounts by the profile's permissions and from jobs by the sandbox. A program that already runs
as the same Windows user can change them, and it can use the node key as well, so it could also give the consent for shared jobs: a checksum
would not stop it. That program is **out of scope** ([07 §1](07%20-%20Security.md#1-assets-and-actors)), because it already has everything the user has. What the design does guarantee: nobody
can turn sharing on **from elsewhere**. A file that is damaged or has values out of range is replaced by the defaults, which share nothing, with an Error in the log.

The **node key** (D37) is held by Windows, not in a file of the tray: a persisted CNG key with export disabled, in
the TPM (`Microsoft Platform Crypto Provider`) when one is present, else in the software key storage, created under
the Windows user that runs the tray. `DiGi.Node.Data\identity.json` holds no secret, only `{ nodeId, keyName, keyKind,
pendingKeyName, keyCreatedAt, pairingKeyName }` (the key names are `DiGi.Node-<nodeId>-<n>`; `keyCreatedAt` says when the rotation is due;
`pairingKeyName` is the key of a pairing that is not approved yet, while the earlier identity is kept (D138)). A file another
program holds for a moment, such as a backup or an antivirus scan, is waited for and not taken as damaged. What the tray only remembers,
and the user does not set, is in `DiGi.Node.Data\state.json`: that the line about the budget was closed, the problem report address, and the update that waits for the jobs or was tried last. The signed list of server keys is in `keylist.json` ([07 §5](07%20-%20Security.md#5-signing-and-key-management)). The events of the Activity list (30 days) are in
`DiGi.Node.Data\events.json`. The **session token** lives in memory only. Neither is
ever shown, logged or copied to the clipboard. Uninstalling and "Remove this machine" delete the keys, and so
does the next successful pairing. A machine removed on the server keeps them (D134).

### 5.1 On battery (D94)
The user decides whether a laptop works on battery, not only the package. With `RunOnBattery` off:

| Situation | What the tray does |
|---|---|
| The laptop is on battery | Claims nothing (`state = Busy`, `busyReason = OnBattery`). The tray and the Nodes tab show "On battery" |
| It is unplugged during a job | The job goes on until the battery falls to `StopOnBatteryPercent`, **30 %** by default. Then the tray interrupts every job (`abandon`, reason `OnBattery`, `workerAlive: false`) |
| It is plugged in again | Claims again at once. It resumes an interrupted job by the usual rules, unless another machine has taken it meanwhile ([16 §3](16%20-%20Interruptions%20and%20Slow%20Networks.md#3-job-states-with-interruptions)) |

- With `RunOnBattery` on, a job of a package that forbids battery is treated as above. The tray reads that from the signed manifest, not from the claim. The interrupted job waits for mains power.
- The tray asks for no wake lock on battery, so an unplugged laptop goes to sleep as usual.
- A battery level that cannot be read counts as below that level.

Facts: no claim on battery with the setting off; a job goes on at 31 % and is interrupted at 30 %; a package that forbids battery is never claimed on battery; a desktop is
never "on battery".

## 6. Background loops (in the tray process)
| Loop | Interval | Work |
|---|---|---|
| Heartbeat | long-poll held up to `maxWaitSeconds` (10 s) while there is room for a job, 5 s while the budget is full, 15 s if the server turns long-poll off ([04 §3.3](04%20-%20Node%20Protocol.md#33-long-poll-d39)); a local state change cancels the held request and sends a fresh one | §3 of [04](04%20-%20Node%20Protocol.md); handles `cancelJobIds`, `jobAvailable`, `minimumVersion`, `accessSerial`. Control channel |
| Job supervisor | event-driven | outbox and journal first (§8) → claim → fetch the manifest and missing files → verify → first-run confirmation if needed → create the job's AppContainer profile → start the worker → relay progress, checkpoints and logs (throttled) → result to the outbox → complete, fail or canceled → delete the profile and the job folder |
| Session | after 12 min, or at once after a 401 | Challenge → sign with the node key → new 15-minute session token ([04 §2.5](04%20-%20Node%20Protocol.md#25-session-tokens-proof-of-possession)); every 30 days the two-phase key rotation, signed by the old and the new key (04 §2.1 rule 6, [04 §2.6](04%20-%20Node%20Protocol.md#26-actions-that-need-the-node-key)). Control channel |
| Lease renewal | every 20 s while a job runs | Control channel, never behind a data transfer; resume after a gap ([16 §7](16%20-%20Interruptions%20and%20Slow%20Networks.md#7-lease-renewal-and-the-worker-during-an-outage-e6e9)) |
| Outbox | on start, on reconnect, then with backoff | Delivers final transitions the server has not confirmed, and before a `complete` the outputs of its step, two requests at a time. The activity says "Sending results to DiGi." While the waiting outputs fill `MaxDataDiskGiB`, the tray takes no job. An upload goes on after a restart, so it does not hold back an update ([16 §6.1](16%20-%20Interruptions%20and%20Slow%20Networks.md#61-local-journal-and-outbox)) |
| Broker (not built until a package needs it, D5) | per worker request | Allowlist check → HTTP to the fixed base URI with the job token → response back to the worker ([06 §3.1](06%20-%20Script%20Execution%20and%20Packages.md#31-the-broker)) |
| Specification | at start, after resume from sleep, every 10 min | Collect the machine specification without WMI or admin rights; send it with the next heartbeat only when its hash changed ([04 §3.1](04%20-%20Node%20Protocol.md#31-machine-specification)). Benchmark on a relevant change and every 30 days, within the machine budget, never during a job or on battery; **Measure again** next to the speed in the window (D60, [04 §3.2](04%20-%20Node%20Protocol.md#32-benchmark)) |
| Update check | at start, then every 4 h | Velopack `CheckForUpdatesAsync` → `DownloadUpdatesAsync` in the background → signature, hash and version checks → banner ([09 §5](09%20-%20Installer%20and%20Updates.md#5-the-update-flow-in-the-tray)) |
| Cache sweep | daily, and before each package download | Delete cached files not used in 30 days and unfinished downloads after 7, then the oldest until the cache is ≤ `PackageCacheGiB` (2) and `MinFreeDiskGiB` stays free. A file used in the last 24 hours stays, because a running job may hold it |

All loops take the tray's root `CancellationToken`, rethrow only a requested cancellation, and log through
`Serilog.Modify.Log` templates (`"{Type}: …"`), as `DiGi/CLAUDE.md` requires.

## 7. Logs and diagnostics
- Tray log: the shared Serilog file sink writes the current day to `DiGi.Node.Data\logs\log-<yyyyMMdd>.txt`. At start, daily and
  after a settings change the tray renames older days to `DiGi.Node.UI-<date>.log` and deletes those older than `LogDays` (14).
- The job log goes to the server (bounded), with a local copy in `DiGi.Node.Data\jobs\<id>\job.log` until the job folder is
  cleaned. The copy is outside the folder the job can write to, because a job could replace it with a link there. It stops at 10 MiB.
- **Copy diagnostics** collects versions, the sandbox canary result, the last 200 tray log lines and the heartbeat state,
  and **redacts** every `digi_node_`, `digi_job_`, `digi_pat_` and bearer pattern before writing it to the clipboard.

### 7.1 Reporting a problem (D97)
**Report problem** shows the diagnostics in a window first. The user can read them and remove lines, then the tray copies the text and opens the user's own e-mail
program with the operator's address and a subject. The user pastes the text and sends it; a mail link is too short to carry it.

- The address is `ProblemReportAddress` in `Node.json`, sent with the heartbeat and remembered by the tray, so it is **not in the public source code**. Without one the
  button only copies the diagnostics and says so.
- Nothing is sent automatically, and the server stores no reports.
- Diagnostics can show machine and script names even without keys. They never go into a public issue, and the window says so.

**Security holes** are reported elsewhere: every public DiGi Node repository has a short `SECURITY.md` that points to GitHub's private vulnerability reporting, so only
the owner sees a report before the fix is released ([09 §5.1](09%20-%20Installer%20and%20Updates.md#51-security-releases-and-forced-updates-d91)). Switching that on is a GitHub setting the owner changes or approves.

Facts: the text shown is the text copied; a line the user removed is not copied; no key or token pattern is in it; without an address no mail program opens.

## 8. What happens on exit, sleep, shutdown and power loss
The full rules are in [16](16%20-%20Interruptions%20and%20Slow%20Networks.md). In short:
- **Exit during a job** asks "A job is running. Hand it back and exit, or cancel it?". Hand back posts `abandon`
  (reason `NodeExit`): the job becomes `Interrupted` and resumes when the tray starts again, unless
  another machine took it after 10 minutes, which only an idempotent package allows (D59). A job that may not run again
  expires at a hand back, and the question says so. Cancel ends it `Canceled`.
- **Sleep:** `abandon` with `workerAlive: true` before the machine sleeps; on resume, `resume` with the same frozen
  worker, which simply continues. Idle sleep is prevented while a job runs or an upload moves on (`KeepAwakeWhileRunning`); an upload without progress for 10 minutes no longer counts.
- **Windows shutdown:** `ShutdownBlockReasonCreate` names the running job on Windows' shutdown screen without blocking.
  Once Windows confirms the end: `abandon` (reason `Shutdown`), then the worker is killed with the Job Object. A shutdown
  that another application cancels leaves the tray and its jobs running (D135).
- **Power loss, crash, kill:** nothing is posted. The lease expires on the server and the job becomes `Interrupted`.
  At the next start the tray delivers its outbox, deletes what no journal names and the leftover sandbox
  profiles (before any worker starts), then resumes the job named in `journal.json` from the last
  checkpoint, if no other machine has taken it ([16 §6.2](16%20-%20Interruptions%20and%20Slow%20Networks.md#62-start-after-an-unclean-stop-e1-e2-e4)).
- **Lost network:** the job keeps running; the broker holds its requests; on reconnect the tray renews or resumes and
  the job continues. If the job meanwhile went to another node, the tray gets 409 and stops the worker.

## 9. Not built yet (DiGi-Organization/DiGi.Node#7)
The worker, its sandbox, the benchmark and the local log are built (DiGi-Organization/DiGi.Node#8), and so are steps with their inputs and outputs (DiGi-Organization/DiGi.Node#11). The two public release keys are compiled in since
2026-12-23. **No package runs yet all the same:** none is signed with a release key, and the tray refuses every other one ([07 §5](07%20-%20Security.md#5-signing-and-key-management)).
These parts of this document wait for another issue.

| Part | Waits for |
|---|---|
| The first-run confirmation, with the server key list ([07 §5](07%20-%20Security.md#5-signing-and-key-management)). Until then every user package is `PackageRejected` (D141) | stage 2, user scripts |
| The check of taking turns with two Windows accounts | by hand, with the first package that runs |
| Tool packages: a step that names one is `PackageRejected`; only the folder `tools\` is there | phase 3 ([18 §6](18%20-%20Workflows%20and%20Artifacts.md#6-tool-packages)) |
| `AcceptSharedJobs`, `AutoApproveOwnScripts`, the list of members | DiGi-Organization/DiGi.Node#19 |
| The broker | when a package first needs it (D5) |

