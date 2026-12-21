# 02 — Current State (surveyed 2026-12-16)

What exists today, with the facts the design depends on. Line numbers refer to the active version branches on the
survey date. They drift, so re-check them before quoting.

## 1. DiGi.Scripting (0.8.8)
| Fact | Where | Design consequence |
|---|---|---|
| Three `netstandard2.0` projects: `DiGi.Scripting` (17 KB), `.CSharp` (10 KB, Roslyn `Microsoft.CodeAnalysis.CSharp.Scripting` 5.3.0), `.Python` (7 KB, **IronPython 3.4.2**) | `*.csproj` | The DiGi parts are tiny. The runtimes are not: Roslyn is about 10.1 MB and IronPython about 4.8 MB |
| C# entry point `Script.Execute(Data?)` is synchronous: `RunAsync(...).GetAwaiter().GetResult()` | `DiGi.Scripting.CSharp/Classes/Script.cs:92,166` | **No timeout and no `CancellationToken`.** A running script cannot be stopped in-process |
| References and imports are strings handed to `ScriptOptions.AddReferences/AddImports` | `Script.cs:135-144` | A script can reference **any assembly path** on the machine |
| Inputs work by text substitution: `[name]` becomes `Dictionary["name"]`. Globals type `Data : Dictionary<string, dynamic?>` | `Script.cs:129,146`, `Classes/Data.cs` | Fragile, and `dynamic`. A job needs typed JSON input instead |
| Every call runs `CSharpScript.Create` plus `Compile`, with no cache and no collectible `AssemblyLoadContext` | `Script.cs` | Each run leaks one assembly into the process. **Unusable inside a long-running tray process**, fine in a short-lived worker |
| Python is IronPython, in-process, a new engine per call | `DiGi.Scripting.Python/Classes/Script.cs:60` | Python 3.4 level, no native packages (numpy, torch). DiGi.Python and the YOLO runner already use out-of-process CPython |
| `Response` holds a raw `Exception`, so it is not serializable | `Classes/Response.cs:12` | A job result needs its own serializable `*Result` type |
| `VariableType` serializes a `System.Type` | `Classes/VariableType.cs:18` | Type names resolved from network JSON are a deserialization risk ([07](07%20-%20Security.md)) |
| No sandbox, deny-list, analyzer or out-of-process worker anywhere | repository-wide grep | Isolation must be built ([06](06%20-%20Script%20Execution%20and%20Packages.md), [07](07%20-%20Security.md)) |
| Used only by `DiGi.Scripting.Rhino` and two xUnit projects. The Python fact is empty | `DiGi.Test/DiGi.Scripting.*.xUnit` | Changes are cheap: there are no production callers to break |

`Coding - AI Assistant.md` §6.1 already rules: *"In-process `DiGi.Scripting.CSharp` (full trust, no timeout) is never
offered to a model."* DiGi.Node follows the same rule for every script it did not build itself.

## 2. DiGi.UI.Windows — `TrayApplicationContext<TWindow>`
- `public abstract class TrayApplicationContext<TWindow> : ApplicationContext where TWindow : Window`
  (`DiGi.UI.Windows/Classes/TrayApplicationContext.cs:18`). It is a WinForms `ApplicationContext` that owns one WPF
  window, the `NotifyIcon` and an Open/Exit menu.
- Protected API: `SetIcon`, `SetAnimationIcons`, `SetAnimated`, `SetIndicator(Color?, TimeSpan)` (a blinking dot drawn
  on the icon), `SetIndicatorVisible`, `virtual GetHoverText()` (a live hover popup), `TooltipText`.
- Options: `ShowWindowOnStartup`, `HideOnMinimize`, `HideOnDeactivate`, `HoverRefreshInterval`.
- `net10.0-windows7.0`, WPF and WinForms, **18 KB, with no DiGi dependency**. No single-instance handling and no
  logging.
- **Verdict: reuse it.** It already provides the icon, status dot, hover text and window lifecycle that DiGi.Node.UI
  needs. A single-instance guard is the only gap; it is added to DiGi.UI.Windows as
  `TrayApplicationContextOptions.SingleInstanceName` (D44, [08](08%20-%20Tray%20Application.md)).

## 3. DiGi.GIS.PostgreSQL.UI (the tray being replaced)
- Two projects. A WPF library with about 45 DiGi `HintPath` references, Npgsql, NTS, SolarCalculator, Parquet, SQLite
  and OsmSharp. A `WinExe` with `SelfContained` and `PublishSingleFile`. `App.xaml.cs` creates
  `GISPostgreSQLTrayApplicationContext : TrayApplicationContext<MainWindow>`.
- Modes `Server`, `Client` and `ServerAndClient`. **Server** tasks use `*.conf` files that hold PostgreSQL credentials
  in plain text (`GIS_PostgreSQL_Main.conf`, `User_PostgreSQL_Main.conf`, …), copied from `user files/` into `bin`.
  **Client** tasks use the GIS Web API with a signed-in user.
- **Deployment:** `DiGi.Maintenance/Scripts/Deploy.ps1` syncs `bin` (579 MB, 614 files, self-contained runtime
  included) to the software folder. There is no installer and no updater. Nothing in the workspace uses Velopack,
  Squirrel, ClickOnce, Inno Setup, WiX or MSIX.
- Registered tasks (`Create/VisualBackgroundTasks.cs`): about 25 server tasks (terrain, orto, building data, solar,
  heat demand, open-building import and match, statistics, users) and about 18 client tasks (file and directory posts,
  verification, Year Built, YOLO training, solar via Web API).

**Candidate classification for later migration:**

| Kind | Examples | Node-suitable? |
|---|---|---|
| CPU-heavy, Web API in and out, per county part | `UIWebAPIBuildingSolarRadiationSolveTask`, `UIBuildingModelsVerificationTask`, `UIBuildingModelsCourtyardAuditTask`, heat demand (once it has a Web API variant) | **Yes, first** |
| GPU or ML on local files | `UIYearBuiltPredictionsTask`, `UIYOLOTrainingTask` | Yes, later (CPython, large models, [06 §8](06%20-%20Script%20Execution%20and%20Packages.md#8-python)) |
| Upload from the user's local files | `UI*FromFilePostTask`, `UIBuildingsFromDirectoryPostTask` | Yes, but they need a local-file capability, granted per job by the user ([07](07%20-%20Security.md)) |
| DDL, bulk SQL, imports next to the data | `UIPostgreSQL*` server tasks, `UIOpenBuildingImportTask` | **No.** They stay on the server: they need database credentials, and their bandwidth runs between the database and itself |

## 4. The solar task chain (pilot)
- Shared engine: `DiGi.GIS.PostgreSQL/DiGi.GIS.PostgreSQL.Solar/Classes/BackgroundTask/BuildingSolarRadiationSolveTask.cs`,
  an abstract `ReportableBackgroundTask<long>` with protected read and write hooks.
- Two implementations: `PostgreSQLBuildingSolarRadiationSolveTask` (server, converters) and
  **`WebAPIBuildingSolarRadiationSolveTask`** (client, Web API, bearer token renewed in a loop). The client variant
  already does exactly what a node needs ([11](11%20-%20Pilot%20-%20Solar%20Radiation.md)).
- **CPU only:** `Parallel.For` over buildings (`Query/BuildingSolarRadiationSolveOutcomes.cs:60-76`). ComputeSharp is not
  in this chain.
- Writes `building_solar_radiation`, with upsert key `(county_id, building_model_id, radius, solver_version)` and a
  `user_email` column for provenance.

## 5. Accounts, Settings page, access tokens
- **DiGi.User.WebAPI** on `api.digiproject.uk`: `users`, `user_access_tokens` (`token_hash` only, `email` foreign key
  `ON DELETE CASCADE`), a 1-hour session JWT, and token management behind `[Authorize]` (session only).
- **Personal access tokens:** `digi_pat_` plus 32 random bytes, SHA-256 stored, 1–365 days, at most 10. Exactly one
  scope exists: `AccessTokenScope.OrtoAreaRead = "gis.ortoarea.read"`. `CreateAccessTokenAsync` rejects any other scope
  today.
- **DiGi.User.WebAPI.UI** (a class library referenced by each host). The `digi_user_token` cookie is HttpOnly, Secure,
  Lax and host-only. The relay `UserController` (`user/...`) reads the cookie and sends `Bearer` upstream; every POST
  must be JSON (415 otherwise). On `user/login` it also names the browser's address in `X-DiGi-Client-IP` for the sign-in limit (D133). `wwwroot/js/user.js` exposes `digiUser.setup*` functions that bind to host markup by
  `data-role`, render with `textContent` only, and are copied into each host by `CopyUserAssets`.
- **Settings page** (`DiGi.GIS.WebAPI.UI/Views/User/Settings.cshtml`): a profile card and an access-token card
  (`<section id="gis-access-tokens">` plus `digiUser.setupAccessTokens(...)`). A machine card follows the same pattern
  ([10](10%20-%20Web%20UI.md)).

## 6. Push and job mechanisms that exist
- **SSE** exists only in the Harness chat (`HarnessChatController`, `text/event-stream`, keep-alive). The GIS host
  excludes SSE from response compression.
- **No SignalR, WebSocket or `LISTEN/NOTIFY`** in any repository.
- **`SolarJobQueue`** in DiGi.GIS.WebAPI.UI is an in-memory `Channel` with one reader. The browser polls
  `solar/jobs/{id}`, and jobs are lost on restart. It is an example of what the durable node queue replaces.
- The durable pattern to follow is the PostgreSQL claim/acknowledge queue
  (`Coding - PostgreSQL Distributed Queue Processing.md`, reference `orto_datas_building_2d_reference_update`).

## 7. Deployment topology (`Coding - Deployed WebAPI.md` §5)
| Machine | Runs | Public name |
|---|---|---|
| Database server | Production PostgreSQL; `DiGi.WebAPI.WindowsService` hosting the GIS and User Web API extensions; the GIS tray | `api.digiproject.uk` |
| Web server | IIS: DiGi.GIS.WebAPI.UI and DiGi.WebAPI.UI | `gis.`, `digi.digiproject.uk` |
| Edge proxy | **Cloudflare, Free plan** (Q8): in front of every public host; compresses responses for clients; 100 MB request body and 100 s origin-timeout limits ([16 §8.7](16%20-%20Interruptions%20and%20Slow%20Networks.md#87-the-proxies-cloudflare-free-plan-and-nginx)) | every public name |
| Reverse proxy | nginx on a Raspberry Pi; TLS termination; routes by SNI; ports 80/443 only | — |

**PostgreSQL is not published to the internet.** The proxy forwards HTTPS host names only, and no guideline exposes
5432. A node on a user's home network therefore **cannot** and **must not** reach the database. This is why the
"communicate through PostgreSQL" intent becomes: PostgreSQL holds the state, and `DiGi.Node.WebAPI` on
`api.digiproject.uk` is the only door to it ([03](03%20-%20Architecture.md)).
