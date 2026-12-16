# 08 — Tray Application (DiGi.Node.UI)

## 1. Shape
- `DiGi.Node.UI.exe`: `WinExe`, `net10.0-windows`, WPF window inside
  `NodeTrayApplicationContext : DiGi.UI.Windows.Classes.TrayApplicationContext<MainWindow>`, the same pattern as
  `GISPostgreSQLTrayApplicationContext`.
- `DiGi.Node.Worker.exe`: console, `net10.0`, no UI, started per job ([06 §3](06%20-%20Script%20Execution%20and%20Packages.md#3-the-worker-process)).
- **Dependencies of the tray, kept small:** `DiGi.UI.Windows` (18 KB), `DiGi.Node` (contracts), `DiGi.Node.Runtime`,
  `Velopack`, BCL `ECDsa` (P-256) for signature checks (no native crypto dependency; Ed25519 would need NSec/libsodium, Q13), and
  `DiGi.Serilog` for the tray's own log. **No** DiGi.GIS, DiGi.Geometry or Npgsql: calculation libraries arrive as
  packages.
- Install folder: `%LOCALAPPDATA%\DiGi.Node\` (Velopack layout). Data: `%LOCALAPPDATA%\DiGi.Node\data\` (cache,
  jobs, logs, settings), which survives updates.
- Single instance: a named mutex `Local\DiGi.Node.UI` in `App.OnStartup`. A second start brings the existing window
  forward (a named pipe message) and exits. `TrayApplicationContext` has no single-instance support today. Add it to
  DiGi.UI.Windows as `TrayApplicationContextOptions.SingleInstanceName` so the GIS tray can use it too (Q14).

## 2. Tray icon and menu
| Element | Behaviour |
|---|---|
| Icon | DiGi node icon. `SetIndicator(...)` dot: green = available, blue = busy (animated icons while a job runs, `SetAnimated(true)`), grey = paused, red = disconnected or sandbox failure, amber = update available |
| Hover (`GetHoverText`) | `Studio workstation — Busy` / `Solar radiation 4,210 / 12,000 (35 %)` / `Update 0.1.4 available` |
| Menu | Open · Pause / Resume · Cancel current job · *Update and restart* (shown only when an update is downloaded) · Open in browser (`/settings/nodes`) · Exit |
| Notifications | A balloon/toast on: paired, job finished or failed (if not started from this machine's window), update ready, machine removed |

## 3. Main window
```
┌ DiGi Node ─────────────────────────────────────────────── ─ □ × ┐
│ ● Available            Studio workstation   [Rename]             │
│   Account: j…@…uk  ·  Version 0.1.3  ·  Sandbox OK               │
│ ┌ Update 0.1.4 is available ───────────────── [Update and restart]┐│
│ └────────────────────────────────────────────────────────────────┘│
│ Current job                                                        │
│   Solar radiation (digi.solar.buildingradiation 1.0.0)             │
│   ███████████░░░░░░░░░░░░░  4,210 / 12,000   35 %   01:12:40       │
│   Tile 41/118, batch 3/7                          [Cancel job]     │
│ Recent jobs                                                        │
│   ✓ Solar radiation   12,000   2 h 03 m   today 09:14              │
│   ✗ Verification      failed   0 m 12 s   yesterday  [Details]     │
│ Settings: [x] Start with Windows  [ ] Only when idle               │
│           Max CPU [75 %]  [Pause]  [Logs folder]  [Copy diagnostics]│
└────────────────────────────────────────────────────────────────────┘
```

States the window handles:
1. **Not paired:** a "Connect this machine to your DiGi account" button. It starts pairing ([04 §2](04%20-%20Node%20Protocol.md#2-pairing)),
   shows the code large, opens the browser, and polls. Also offers "Replace an existing machine".
2. **Paired:** as in the sketch.
3. **Removed:** "This machine was removed from your account" plus "Connect again".
4. **Update required (426):** a banner with the update button only. No jobs run.
5. **Sandbox failed:** a red banner, a link to the diagnostics, no jobs.
6. **Offline:** "Cannot reach DiGi". It retries with backoff (5 s → 5 min) and keeps the last state visible.

## 4. Machine name
- Default: `Environment.MachineName`.
- **Rename** sets a local `DisplayName` (1–100 characters, no control characters). It is saved in
  `data\settings.json` and sent with every heartbeat. The server stores `display_name` separately from
  `machine_name`, so the web shows "Studio workstation (JAKUB-WS)". Clearing the override returns to the Windows name.
- The tray is the authority: the web page shows the name but does not edit it (brief F3). Q15 asks whether renaming
  from the web should be allowed too, which would need a conflict rule.

## 5. Local settings
`data\settings.json`, written by the tray only. It is not a `*.conf` and holds **no secret**:

| Setting | Default | Effect |
|---|---|---|
| `DisplayName` | `null` | §4 |
| `StartWithWindows` | `true` | `HKCU\...\Run` entry (no admin). Velopack hooks keep it pointing at the current version |
| `MaxCpuPercent` | 75 | Job Object CPU rate cap; also sent to the server |
| `OnlyWhenIdle` | `false` | Claim only after 5 minutes without input (`GetLastInputInfo`). A running job is paused or cancelled when the user returns (Q16) |
| `Paused` | `false` | No claims. A running job finishes unless it is cancelled |
| `AutoApproveOwnScripts` | `false` | Skips the first-run confirmation for **user** packages written by the owner. Never for packages written by the assistant ([07](07%20-%20Security.md) T2, T14) |
| `UpdateChannel` | `stable` | `stable` / `beta` ([09](09%20-%20Installer%20and%20Updates.md)) |

The **node credential** is stored separately in `data\credential.bin`, protected with
`ProtectedData.Protect(..., DataProtectionScope.CurrentUser)` and an app-specific entropy. It is never shown, never
logged and never copied to the clipboard.

## 6. Background loops (in the tray process)
| Loop | Interval | Work |
|---|---|---|
| Heartbeat | 15 s idle / 5 s busy (the server may change it) | §3 of [04](04%20-%20Node%20Protocol.md); handles `cancelJobIds`, `jobAvailable`, `minimumVersion` |
| Job supervisor | event-driven | claim → fetch the manifest and missing files → verify → first-run confirmation if needed → start the worker → relay progress and logs (throttled) → complete, fail or canceled → clean the job folder |
| Broker | per worker request | Allowlist check → HTTP to the fixed base URI with the job token → response back to the worker ([06 §3.1](06%20-%20Script%20Execution%20and%20Packages.md#31-the-broker)) |
| Update check | at start, then every 4 h | Velopack `CheckForUpdatesAsync` → `DownloadUpdatesAsync` in the background → banner ([09](09%20-%20Installer%20and%20Updates.md)) |
| Cache sweep | daily | Delete cached files not used by any package in 30 days, keeping the cache ≤ 2 GB (configurable) |

All loops take the tray's root `CancellationToken`, rethrow only a requested cancellation, and log through
`Serilog.Modify.Log` templates (`"{Type}: …"`), as `DiGi/CLAUDE.md` requires.

## 7. Logs and diagnostics
- Tray log: `data\logs\DiGi.Node.UI-<date>.log` (Serilog file sink), kept 14 days.
- The job log goes to the server (bounded), with a local copy in `data\jobs\<id>\job.log` until the job folder is
  cleaned.
- **Copy diagnostics** collects versions, the sandbox canary result, the last 200 tray log lines and the heartbeat state,
  and **redacts** every `digi_node_`, `digi_job_`, `digi_pat_` and bearer pattern before writing it to the clipboard.

## 8. What happens on exit, sleep and shutdown
- Exit during a job asks "A job is running. Cancel it and exit?". Exiting cancels the job (cooperative, then kill) and
  posts `canceled` with reason `NodeExit`.
- Sleep or a lost network: the lease expires and the job ends `expired`, or is re-queued if the package allows retries.
  On resume the tray sees 409 on its next progress post, kills the stale worker and goes idle.
- Windows shutdown (`SessionEnding`): the worker is killed with the job object, and a best-effort `fail` is posted with
  reason `Shutdown`.
