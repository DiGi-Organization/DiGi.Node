# 06 — Script Execution and Packages

How code reaches a node and runs there: the unit of execution, the worker process, sending DLLs with a job, library
versions, measured sizes and data volumes, and the changes DiGi.Scripting needs.

## 1. What has to be true
1. The tray never runs job code in its own process (the leak, no cancel and full trust from [02 §1](02%20-%20Current%20State.md#1-digiscripting-088)).
2. Cancel always works: a process can be killed, a thread cannot.
3. Two jobs that need different versions of `DiGi.Core` both run on one machine (N2).
4. The node verifies **what** it runs (hash) and **who** produced it (signature) before running anything.
5. DLLs travel once per machine, not once per job.

## 2. The package
A package is an immutable ZIP, addressed by its SHA-256:

```
package.zip
├── manifest.json          # canonical JSON: sorted keys, no whitespace, UTF-8 without BOM
├── lib/                   # managed assemblies, flat
│   ├── DiGi.Node.Packages.Solar.dll
│   ├── DiGi.Core.dll ...
└── runtimes/win-x64/native/   # native libraries, if any
```

```json
{
  "_type": "DiGi.Node.Classes.PackageManifest,DiGi.Node",
  "Name": "digi.solar.buildingradiation", "Version": "1.0.0", "Trust": 1, "Kind": 2,
  "RuntimeApi": 1, "TargetFramework": "net10.0", "Frameworks": ["Microsoft.NETCore.App"],
  "EntryPoint": { "Assembly": "DiGi.Node.Packages.Solar.dll", "Type": "DiGi.Node.Packages.Solar.Classes.SolveTask" },
  "Capabilities": ["gis.read"],
  "Sandbox": 2,
  "ParametersJson": "{\"$schema\":\"https://json-schema.org/draft/2020-12/schema\",\"type\":\"object\",\"properties\":{\"countyIds\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}}}}",
  "Files": [ { "Path": "lib/DiGi.Node.Packages.Solar.dll", "Sha256": "…", "Size": 252928 } ],
  "Execution": { "Idempotent": true, "Deterministic": false, "MaxAttempts": 5, "Checkpoints": false },
  "Requirements": {
    "Minimum": { "LogicalProcessors": 2, "MemoryMiB": 4096, "FreeDiskGiB": 2 },
    "Recommended": { "LogicalProcessors": 16, "MemoryMiB": 16384, "DownKbps": 20000 } },
  "Resources": { "MinThreads": 2, "PreferredThreads": 0, "Processes": 1 },
  "Limits": { "WallClockMinutes": 720, "MemoryMiB": 16384 }
}
```
The sample is spaced and ordered for reading, and leaves out the `_type` every nested object carries too.

- **Format (decided 2026-12-20, DiGi.Node#4):** the file is the canonical form of the class `PackageManifest`, written by `Convert.ToSystem_Bytes`: the house format with
  PascalCase names, `_type` and enums as numbers. Other documents write the fields in camelCase (`limits.memoryMiB`); the names in the file are these. The schema of the
  parameters is **text** (`ParametersJson`), because a JSON object member is lost when a DiGi object is read back.
- **Canonical:** keys in ordinal order at every level, no whitespace outside strings, whole numbers only, members without a value left out. Only `"`, `\` and control
  characters (`\u00xx`) are escaped. The verifier writes the manifest it read again and compares the bytes, so a field it does not know is **refused, not ignored**. A field
  added later must therefore be nullable and needs a tray release before a package uses it.

- **Signature (D43):** ECDSA P-256 with SHA-256 (`System.Security.Cryptography.ECDsa`, in the BCL, no native dependency) over the canonical `manifest.json` bytes. The manifest lists the SHA-256 of every file, so
  signing the manifest signs the whole package. The signature is stored next to the package
  (`node.package.signature`, `node.package.signature_algorithm`) and sent with the manifest as an algorithm id
  (`EcdsaP256Sha256`) plus the signature in **IEEE P1363** encoding (`r‖s`, 64 bytes; this is what `SignData` and `VerifyData` of .NET use by default.
  `DSASignatureFormat` does not exist in the `netstandard2.0` library that verifies, so it checks the length itself). An unknown or `Undefined` id, or a signature that is not
  64 bytes (DER included), fails as `PackageRejected`. A later algorithm (ML-DSA) is a new id, not a format change.
- **Two keys, two trust levels:**
  - **Release key** (offline, on a hardware key or an encrypted USB drive, [07 §5](07%20-%20Security.md#5-signing-and-key-management)): signs system packages.
    Its public half is compiled into DiGi.Node.UI.
  - **Server key** (online, held by a separate signer process on the API server): signs user packages, and only with `trust = 2`.
    Its public half is **not** compiled in: the tray takes it from the key list signed by the release key
    ([07 §5](07%20-%20Security.md#5-signing-and-key-management)). Each signature names its key id, and an id that is not in a valid list fails as `PackageRejected`.
  - The node checks, in `Query.PackageVerificationResult`: signature valid for the stated trust level → file hashes match → `runtimeApi` supported →
    capabilities allowed for that trust level ([07 §3](07%20-%20Security.md#3-trust-levels-and-capabilities)). Nothing of the manifest is read before its signature is valid.
    Any failure means the job fails as `PackageRejected` and nothing is loaded.
- **File paths:** every `files[].path` is relative, uses `/`, stays inside `lib/`, `runtimes/` or `tool/`, and has no `..`, `.`, empty segment, drive,
  colon, control character, trailing dot or space, or Windows device name (`con`, `nul`, `com1` …); two paths that differ only in case are refused.
  The publishing route and the tray both check it, before anything is extracted or written, and fail as `PackageRejected`. A ZIP entry that the manifest does not list is refused too.
- **Execution:** whether the job may run again after an interruption (`idempotent`), how many claims it may take
  (`maxAttempts`) and whether it saves checkpoints. The server caps both by trust level
  ([16 §5](16%20-%20Interruptions%20and%20Slow%20Networks.md#5-which-jobs-may-run-again)).
- **Sandbox** (D42): `Lpac` or `AppContainer` (`NodeSandboxMode`: `Undefined = 0`, `AppContainer = 1`, `Lpac = 2`),
  part of the signed manifest, so no server flag can lower it. **`Lpac` is the default for a new package** and is kept
  when the package's start fact passes under LPAC; `AppContainer` is chosen per package only with a recorded reason
  (the denied DLL or object, measured). A missing or `Undefined` value, or `Lpac` together with the `gpu` capability,
  fails as `PackageRejected` (under LPAC a GPU silently becomes the software adapter). So does `Lpac` with more than one
  process, because no process can start another one there ([18 §12.1](18%20-%20Workflows%20and%20Artifacts.md#121-sandbox-spike-2026-12-18-d86)). Stage-2 user packages are always
  `Lpac`: the compile service sets it and the user cannot choose.
- **Limits and resources:** `limits.memoryMiB` and `limits.wallClockMinutes` are required; a step also needs `limits.outputMiB`, the most its outputs may
  take together, compressed ([18 §3.2](18%20-%20Workflows%20and%20Artifacts.md#32-manifest-additions)). Missing `resources` mean one thread minimum, as many as are free, and one process.
- **Type names (a step only):** `typeNames` lists the serializable types of the package's assemblies. The packaging step writes it; the server checks the outputs with it ([18 §4.4](18%20-%20Workflows%20and%20Artifacts.md#44-types-are-an-allowlist), D157).
- **More memory (optional):** `limits.memoryMaxMiB` in a system package is how far one job may be raised above `memoryMiB` when it ran out. The tray checks it against the signed manifest; a user's package has no such value ([25 §2](25%20-%20Runs%20and%20Results.md#2-run-again-with-more-memory-d126), D126).
- **Map (optional):** `map` names an output file with values per building and their label, unit and colour scale ([25 §5](25%20-%20Runs%20and%20Results.md#5-results-on-the-map-d129), D129).
- **Requirements:** what the machine must have (`minimum`) and what makes the job run well (`recommended`), §2.1.
- **Parameters:** a JSON Schema subset (types, ranges, enums, required). The web page renders the run form from it
  ([10](10%20-%20Web%20UI.md)). The server validates `inputJson` against it before queueing, and the package validates again.

### 2.1 Requirements
| Field (in `minimum` and `recommended`) | Compared with ([04 §3.1](04%20-%20Node%20Protocol.md#31-machine-specification)) |
|---|---|
| `logicalProcessors` | `cpu.logicalProcessors` × the node's `MaxCpuPercent` (the budget in threads, §3.2). Whether the job can start **now** also depends on the threads other jobs have reserved |
| `memoryMiB` | `memoryMiB` |
| `freeDiskGiB` | `freeDiskGiB` |
| `gpu` (`true`), `gpuMemoryMiB` | a GPU with `direct3D12` and `dedicatedMemoryMiB`. Needs the `gpu` capability too ([07 §3](07%20-%20Security.md#3-trust-levels-and-capabilities)) |
| `benchmarkMultiThread` | `benchmark.multiThread` |
| `downKbps` | the measured `downKbps` (recommended only: a network speed is never a hard minimum). Not measured yet = not compared |
| `allowOnBattery` (`minimum` only, default `true`) | `onBattery`. A 12-hour job may set `false`: a laptop on battery then claims nothing for it. It can only forbid: on battery a job runs only if the machine's setting `RunOnBattery` allows it too ([08 §5.1](08%20-%20Tray%20Application.md#51-on-battery-d94), D94) |

- **`minimum` is enforced:** the claim never hands the job to a machine below it (the package row carries the minimums
  as columns, [05 §4](05%20-%20Database.md#4-claim-sql-shape)), the run form greys out such machines, and an explicit
  `nodeId` below the minimum answers 400 with the reasons. An unknown machine value fails a minimum.
- **`recommended` is advice:** the machine stays selectable with a warning ("Below recommended: 8 of 16 cores, the job
  will take longer").
- The verdict comes from one function, `Query.NodeFitResult(NodeSpecification? nodeSpecification, PackageRequirements?
  packageRequirements, int maxCpuPercent, bool? onBattery, bool? runOnBattery, int? downKbps)` (the last three are live values and optional), returning a `NodeFitResult` (`IResult`, ends in `Result`) with the
  `NodeFit` value and the unmet items. Null-tolerant: a null specification yields `DoesNotFit` with "Machine has not
  reported its specification yet"; null requirements yield `Fits`. The server uses it for the fit routes and for the
  400 on an explicit `nodeId`; the claim uses the equivalent SQL predicate. Both run the same cases, `DiGi.Test/files/Node_FitCases.json`.
  A `gpuMemoryMiB` minimum implies a GPU, so `requires_gpu` must be set for it too.
- Stage-2 user scripts declare requirements in their header next to the capabilities
  ([§4.1](#41-what-a-user-script-looks-like-stage-2)); the server caps them at sensible ceilings (no `minimum` above
  256 GB memory or 128 processors).

## 3. The worker process
`DiGi.Node.Worker.exe` (in DiGi.Node.UI): one process per job, started by the tray, killed when the job ends.

| Aspect | Design |
|---|---|
| Start | The tray creates the process **suspended** inside a Job Object, applies limits, then resumes it, so no code runs outside the limits (Microsoft's recommended order, see Sources) |
| Sandbox | AppContainer, one profile per job, with no Windows capabilities, **LPAC when the manifest says `Lpac`** (D42): no network, no access to user files or the registry outside its own folder ([07 §4](07%20-%20Security.md#4-the-sandbox)) |
| Limits | The job's own Job Object, nested in the node's budget Job Object (§3.2): memory = the job's reservation, core affinity = its granted threads, `BELOW_NORMAL` priority, active processes = `resources.processes` (default 1), kill-on-close, UI restrictions (no clipboard, no desktop switching). The CPU cap sits on the budget job |
| Folder | `%LOCALAPPDATA%\DiGi.Node.Data\jobs\<jobId>\`: the part of the tray, with the local `job.log`; the job cannot reach it. Each start gets a new folder with a random name inside: a scratch folder, the only writable path, ACL-granted to the container SID and deleted after the job |
| Local time | **UTC in every job** (`System.TimeZoneInfo.Invariant`). The time zone of the machine is in the registry, which LPAC hides, so `DateTime.Now` would throw there (measured with the solar step, DiGi.Node#14), and a result must not depend on the machine |
| Loading | A custom `AssemblyLoadContext` resolves each assembly name to its file in the package cache, using the manifest's file map. Native libraries resolve through `LoadUnmanagedDll`. Nothing is copied. **Limit (measured):** a native library that imports another library **of its package** by name does not load, because the cache names files by hash. Such a package needs a solution first (DiGi-Organization/DiGi.Node#14) |
| Protocol | JSON lines on stdin/stdout, UTF-8 **without BOM**, `InvariantCulture`, `en-US` UI culture (`Coding - AI Assistant.md` §6.4). Stderr is for diagnostics only. The first line of the log names the sandbox: `Sandbox: LPAC` or `Sandbox: AppContainer`. The worker never initialises `DiGi.Serilog`: its file sink is not writable in the sandbox |
| API to the job | `INodeJobContext` (in `DiGi.Node.Runtime`): `InputJson`, `CancellationToken`, `Report(long current, long? total, string? message)`, `Log(level, template, args)`, `HttpClient` (backed by the broker handler, §3.1), `ScratchDirectory`, `CheckpointJson` and `SaveCheckpointAsync` ([16 §4](16%20-%20Interruptions%20and%20Slow%20Networks.md#4-checkpoints)) |
| Entry point | `INodeTask.ExecuteAsync(INodeJobContext nodeJobContext)` → `Task<string?>`: the result as JSON text; an exception means that the job failed (D139) |

### 3.1 The broker
> [!NOTE]
> **Not built in phases 1 to 3 (D5, 2026-12-18).** Every planned package is a step, which has no network and makes no
> requests ([18 §3](18%20-%20Workflows%20and%20Artifacts.md#3-steps)). The broker is built with the first `kind: task` package that needs a
> DiGi route, at the earliest with user scripts (phase 4). Until then a job asking for a data route is `PackageRejected`.

The worker has no network. Its `HttpClient` uses a `BrokerHttpMessageHandler`, which serialises each request
(`method`, relative path, query, headers from an allowlist, body ≤ 8 MiB) onto stdout. The tray:
1. Parses the path before it matches anything: relative only, no scheme, host, user or port; no `..` or `.` segment, no backslash, no encoded
   slash, backslash or dot (`%2F`, `%5C`, `%2E`), no second decoding. Query names are limited to those of the matched route. What does not parse is refused, never repaired
   ([07 §9](07%20-%20Security.md#9-security-facts-and-checks-before-each-stage-gate) tests it). Then matches the path template against the job's capability allowlist (for example `gis.read` → `GET gis/buildingmodel/*`,
   `GET gis/epwfile/*`). No write capability on a shared table exists: shared data is written only by server sinks (D38).
2. Refuses anything else with a synthetic 403 and logs it to the job log.
3. Sends it to the **fixed** base URI (`api.digiproject.uk`) with `Authorization: Bearer digi_job_…`, so a script cannot
   choose a host.
4. Streams the response back, with the size capped.
5. On a slow or broken link ([16 §8](16%20-%20Interruptions%20and%20Slow%20Networks.md#8-slow-networks-e8)): sends
   `Accept-Encoding: br, gzip` and decompresses; uses the data channel, never the control channel; fails a transfer only
   after 60 s without a byte; **holds** requests while the server is unreachable instead of failing them; retries GETs
   and writes to routes marked idempotent in the compiled route table, and never retries any other write that was
   already sent.

Existing engines keep working unchanged: `WebAPIBuildingSolarRadiationSolveTask` takes an `HttpClient`, and the package
hands it `context.HttpClient`. The token-renewal loop that the engine runs today becomes a no-op, because the broker owns
the token.

**Cost:** two extra local hops (pipe in and out) per request. With batch requests of tens of KB to a few MB, the pipe
adds well under 1 ms per MB and does not matter compared with the network.

### 3.2 Machine budget and concurrent jobs
**Owner decision (Q23, 2026-12-17):** a node runs **several jobs at once**, as many as its machine budget allows, and
the machine must never lock up for lack of resources. Two layers do this: a **budget** that Windows enforces for all
jobs together, and a **reservation** per job, made at the claim, that keeps the sum of jobs inside the budget. The
measurements behind this design are in [18 §12](18%20-%20Workflows%20and%20Artifacts.md#12-sandbox-and-load-tests-2026-12-17).

**1. The budget (tray settings, local authority, [08 §5](08%20-%20Tray%20Application.md#5-local-settings)).** The server
cannot raise it.

| Setting | Default | Enforced by |
|---|---|---|
| `MaxCpuPercent` | 75 | A hard CPU rate cap on the **budget Job Object** that every job's Job Object is nested in. Measured exact: two jobs of 32 threads each used 51 % of the machine under a 50 % cap |
| `MaxMemoryPercent` | 60 % of physical memory | `JOB_OBJECT_LIMIT_JOB_MEMORY` on the budget Job Object: a **backstop only** (see 3), set to the reservations of the running jobs + 512 MiB, so that the limit of a job always acts first |
| `MinFreeMemoryGiB` | 4 | The pressure watch (5) |
| `MaxDataDiskGiB` | 50, and `MinFreeDiskGiB` (20) of the disk always stay free (D94) | Package and artifact caches and job folders; the tray's disk check |
| `MaxConcurrentJobs` | `0` = automatic (as many as fit) | The claim; `1` restores the single-job behaviour |

Their ranges are in [24 §4](24%20-%20Settings.md#4-at-the-machine).

The budget in threads is `logicalProcessors × MaxCpuPercent / 100`, rounded down; in memory `physical × MaxMemoryPercent / 100`.

**2. Reservations.** A package declares what one job takes:

```json
"resources": { "threads": { "min": 2, "preferred": 0 }, "processes": 1 },
"limits": { "wallClockMinutes": 720, "memoryMiB": 16384 },
"requirements": { "minimum": { "freeDiskGiB": 2 } }
```
- `threads.min` and `threads.preferred` (`0` = as many as are free): an elastic engine such as the solar `Parallel.For`
  asks for `{ min: 2, preferred: 0 }`, a single-threaded tool run such as EnergyPlus for `{ min: 1, preferred: 1 }`.
- The **memory reservation** is `limits.memoryMiB` and the **disk reservation** is `minimum.freeDiskGiB`.
- `processes` is the Job Object's active-process limit (default 1; the EnergyPlus step declares 8, because one run
  starts 6 processes).
- The server keeps the reservations of every job a node holds (`Claimed`, `Running`, `CancelRequested`) and claims a
  new job only if its reservation fits the node's budget minus those reservations, and `MaxConcurrentJobs` is not
  reached ([05 §4](05%20-%20Database.md#4-claim-sql-shape)). It grants `threads` = the preferred count, capped by the free
  threads, never below `min`, and returns the grant in the claim response. The server's sum is the authority, so a lost
  response never double-books the machine.
- A grant is fixed for the job's life in stage 1. Resizing a running job (giving an elastic job the cores another job
  freed) is a later optimisation.

**3. Each job's own Job Object**, nested inside the budget job (created suspended, assigned to the budget job, then to
its own, then resumed):
- `JOB_OBJECT_LIMIT_JOB_MEMORY` = the memory reservation. Measured: a job that exceeds its own limit fails alone, and the
  other job runs on. The budget's memory limit alone would fail **whichever** job crosses it (measured too), which is
  why reservations, not the budget limit, decide.
- **Core affinity** = the granted threads, disjoint from other jobs' cores. Measured: each job then reports
  `Environment.ProcessorCount` = its grant, so `Parallel.For` sizes itself correctly. A CPU rate cap alone does not:
  under a 50 % cap .NET still reported all 32 processors. The worker also gets `DOTNET_PROCESSOR_COUNT` = the grant.
  The affinity is set per processor group (64 logical processors): on a machine with several groups a job stays inside one
  and gets at most its size. **Not verified** on such a machine.
- Priority class `BELOW_NORMAL`, `ActiveProcessLimit` = `resources.processes`, kill-on-close, the UI limits of
  [07 §4.1](07%20-%20Security.md#41-layers).

**4. Why the machine cannot lock up.** A fixed share of the CPU always stays free (the budget cap); memory is reserved
before a claim and backed by a hard limit; disk is reserved per job and the scratch quota is checked; a runaway job fails
alone; Exit or a crash kills every job at once (kill-on-close on the budget job).

**5. Pressure from the user's own work.** The tray watches available physical memory (`GlobalMemoryStatusEx`, every
5 s) and user input (`GetLastInputInfo`):
- Available memory below `MinFreeMemoryGiB`: the node claims nothing (`state = Busy`, `busyReason = LowMemory`).
- Below half of `MinFreeMemoryGiB` for 60 s: the tray interrupts the **most recently started** job (`abandon`,
  reason `LowMemory`), which
  becomes `Interrupted` and resumes or runs again by the rules of
  [16 §5](16%20-%20Interruptions%20and%20Slow%20Networks.md#5-which-jobs-may-run-again). Long-running jobs keep their progress.
- `OnlyWhenIdle` and the user returns (D46): the tray lowers the budget's hard CPU cap to `InUseCpuPercent` (10 %) while jobs keep running,
  claims nothing (`busyReason = UserActive`), and restores `MaxCpuPercent` after `IdleMinutes` (5) without input. The worker is
  not told. Measured: changing the cap of a running Job Object takes effect at once (32 busy processes on 32 threads:
  78.2 % of the machine at 75 %, 10.7 % after lowering to 10 %, 71.3 % after restoring; none died). A running `gpu` job
  is interrupted instead (`abandon`, reason `UserActive`), because a GPU cannot be capped.

**6. What the budget does not cap:** memory bandwidth and cache contention between jobs, disk I/O (a Job Object I/O
rate limit exists since Windows 10 and is untested here), the network (the tray runs at most two large downloads at a
time on the data channel), and GPUs: a `gpu` job reserves a whole GPU (one job per GPU), runs in a plain AppContainer
(`"sandbox": "AppContainer"`, a `gpu` package declaring `Lpac` is rejected), and fails with `GpuUnavailable` if its device is a software adapter (D32).

**7. Visibility.** The heartbeat reports the budget and the running jobs ([04 §3](04%20-%20Node%20Protocol.md#3-heartbeat-and-status));
the Nodes tab shows a reserved line such as "Reserved 18 of 24 threads · 29 of 38 GB" next to the live load bar
([10 §2](10%20-%20Web%20UI.md#2-nodes-tab), D108), and the fit (D23) distinguishes "can run now" from "can run when the
machine is free".

## 4. Scripts become packages
The brief asks for scripts sent as strings, and asks to consider sending the DLLs with the script. Four ways to get from
"script text" to "running code":

| Option | How | Node size | Pros | Cons |
|---|---|---|---|---|
| **A. Compile on the node** | Job carries C# text; the worker compiles with Roslyn (DiGi.Scripting.CSharp) | +10.1 MB Roslyn (+4.8 MB IronPython) | Closest to the brief; no server compile step | Compile errors surface only when the job runs, on someone's machine. Every node needs Roslyn. Any analysis of what the script does must run on the node, where the user (or malware) can alter it. Every run recompiles (≈ 1–3 s cold) |
| **B. Compile on the server, ship IL** ✅ | The user saves C# text; `DiGi.Node.WebAPI` compiles it with Roslyn against the declared package set, runs the analyzers, and signs the result as a **user package** | +0 MB | Errors at save time, in the browser. Analysis and signing happen where the user cannot tamper with them. The node runs one kind of thing (packages). Cached by hash: compile once, run many times. The node needs no Roslyn | Roslyn on the API server (it is there already for the Harness plans); a compile endpoint to protect (CPU, size, rate) |
| C. Ship DLLs inline with every job | Base64 DLLs inside the job payload | +0 MB | No cache logic | Megabytes per job, for nothing. No dedupe. The signature has to cover every payload. Rejected |
| D. Fat node | Install every DiGi library with the tray | +13 MB raw (DiGi + Npgsql + NTS + MathNet), growing | Simple | Ties every library change to a tray release. Only one version per library per machine (fails N2). Ships code most users never run. Rejected |

**Recommendation: B, with file-level content addressing.** Stage-1 "predefined scripts" are system packages, normal C#
projects built and signed by the pipeline. Stage-2/3 user scripts are C# source that the server turns into user
packages. To the node, both are packages. **Owner decision (Q2, 2026-12-17): B.**

A script and its results belong to the user who wrote or ran it. DiGi may only store, compile and run it for them (D105, [12](12%20-%20Roadmap.md#later-privacy-notice-and-terms-d105)).

### 4.0 The compile service
Server-side compilation turns user source into code that runs on the API server's CPU, so the compile step is an attack
surface of its own ([07](07%20-%20Security.md) T12, T29). `DiGi.Node.WebAPI` compiles under four rules:
1. **Out of process.** Each compile runs in a short-lived child process under a Job Object (10 s CPU, a memory cap,
   one compile at a time per user), never inside the WebAPI process. A timeout or crash is a compile error, not a
   server fault.
2. **Pinned references only.** The references are the library packages the script declares, resolved to exact hashes,
   plus `DiGi.Node.Runtime`. A user cannot supply analyzers, source generators or DLLs of their own, because those run
   code at compile time. The server's own analyzers run and are part of the server, not of the request.
3. **Deterministic.** `Deterministic = true` and fixed compile options, so the same source and reference hashes always
   produce the same IL and the same package hash. A re-save of unchanged source reuses the existing package.
4. **Bounded input.** At most 64 KB of source per script, and a per-user save rate limit ([04 §8](04%20-%20Node%20Protocol.md#8-limits-enforced-in-code-not-by-prompt)).

### 4.1 What a user script looks like (stage 2)
The user writes the body of an `INodeTask`. The server wraps it in a class with fixed usings, so the user sees a
script-like surface:

```csharp
// Packages: digi.gis.client@0.8, digi.solar@0.8     Capabilities: gis.read     Requires: memory 8 GB
JsonNode? jsonNode = JsonNode.Parse(context.InputJson);
int countyId = (int)jsonNode!["countyId"]!;
List<BuildingModel> buildingModels = await BuildingModelsByCountyIdAsync(context.HttpClient, countyId, cancellationToken: context.CancellationToken);
context.Report(buildingModels.Count, buildingModels.Count, "Loaded");
return new JsonObject { ["count"] = buildingModels.Count }.ToJsonString();
```

The script uses only the members of `INodeJobContext` (§3). Reading helpers such as `BuildingModelsByCountyIdAsync` (an illustrative name) come from the library package
`digi.gis.client` and take the context's `HttpClient`; the context itself knows nothing about GIS. A script whose data is all artifacts is written as a step instead
(phase 4, [18 §13](18%20-%20Workflows%20and%20Artifacts.md#13-phasing)).

The "packages" line selects **library packages** (§5), which become compile references and runtime files. The
"capabilities" line becomes the manifest's capabilities, which the user confirms at save time.

### 4.2 Rejected alternative: compile on the node
Option A was rejected (Q2, 2026-12-17) and is kept here as the record. The worker would carry Roslyn and
DiGi.Scripting.CSharp and compile inside the sandbox from text whose hash and signature the server provides. The server
would still sign the **source**, so the node would still verify what it runs. The leak and the missing cancellation
would not matter, because the process dies after one job.

### 4.3 Who may write scripts, and the record (D106)
**A switch per account, "May write own scripts",** in the accounts part of the GIS tray, next to "May write shared data" ([07 §6.1](07%20-%20Security.md#61-who-may-write-shared-data-d99)) and stored and read by the same rules:
`users.script_author`, `boolean NOT NULL DEFAULT false`; a missing account, a missing column or an error means **no**. The operator turns it on for their own account first. Signed system
scripts do not need it.

**Switched off later:** no new script and no new run, and waiting jobs of own scripts are cancelled. Running jobs finish, unless the operator uses "Stop now" ([04 §5.1](04%20-%20Node%20Protocol.md#51-stop-now-d93)). The scripts
stay and can be read and copied.

**The audit record** (`node.script_record`, one row per saved version and per run) is kept **1 year**, also after the script or the job was deleted:

| Entry | Holds |
|---|---|
| A script was saved | Account, time, script name, package hash, hash of the source, capabilities |
| A script was run | Account, time, package hash, machine, how it ended |

- **Never in it:** the source, inputs, results and logs. The source is kept only as long as the script exists, so a hash proves later which script it was, not what it did.
- **Who sees it:** the operator on the page of D92, and each user their own entries. The panel of [17 §4.1](17%20-%20User%20Information%20and%20Notifications.md#41-what-digi-node-collects-panel) names it.
- It goes with the account when that is deleted, and with a fresh start ([05 §5.1](05%20-%20Database.md#51-starting-from-scratch-d106)).

Facts: off, missing column and database error each refuse saving and running; a system script still runs; a deleted script leaves its record without the source; an
entry older than a year is gone; another account cannot read the entries.

## 5. Versions and library reuse
The problem: package X was built against `DiGi.Core` 0.8.8 and package Y against 0.8.12. One machine must run both,
and should not download `DiGi.Core` twice when both use the same build.

1. **Process per job** settles conflicts: each worker loads exactly one consistent closure. No two versions ever share
   a process.
2. **File-level content addressing** settles reuse: the node's cache is `%LOCALAPPDATA%\DiGi.Node.Data\files\<sha256>.<extension>`. The extension stays because Windows loads no library without one (measured in DiGi-Organization/DiGi.Node#8).
   The server serves a package as **one ZIP**, so equal files save disk space, not download. The ZIP is downloaded to
   `packages\<sha256>.partial`, continued with an HTTP `Range` request after an interruption, and renamed only after its hash matches,
   so a power cut never leaves a broken file in the cache. The ZIP and its signed manifest stay in `packages\`, which no sandbox can open. **Before
   every start** the tray checks the ZIP, the signature and every listed file again, and unpacks what is missing or damaged. The answer of the
   server does not name the signing key, so the tray tries each key it trusts
   ([16 §8.4](16%20-%20Interruptions%20and%20Slow%20Networks.md#84-packages-on-a-slow-link)). Two packages built against the same
   `DiGi.Core` build share one file. A different build is a different hash and is kept side by side. This shared cache holds system and
   library files only. The compiled files of a **user** package are kept per account, outside it, and only that account's jobs can open them
   ([15 §6](15%20-%20Shared%20Nodes.md#6-isolation-between-users-on-one-machine)).
3. **Library packages** (`trust = 1`, no entry point) are named, versioned, signed sets of files: `digi.core@0.8.8`,
   `digi.gis.client@0.8.3`. System packages and user scripts depend on them by exact hash. "Updating a library" means
   publishing a new library package. Old packages keep their old hashes and keep working until they are disabled (§5.1).
4. **`DiGi.Node.Runtime` is the only shared surface.** It is BCL-only and loaded by the worker, never shipped inside a
   package. Its interfaces only grow: `INodeJobContext2 : INodeJobContext`, never a changed signature. The manifest
   states the `runtimeApi` integer it needs.
5. **The shared framework is the node's,** the one the worker brings along (D47). Packages target `net10.0` and may use only `Microsoft.NETCore.App`. A
   package that needs `Microsoft.AspNetCore.App` or `Microsoft.WindowsDesktop.App` is refused at publish time unless the
   node installs that framework (Q3). This is a real constraint for the pilot, see §7.
6. **Assembly version unification:** DiGi assemblies set `AssemblyVersion = Major.Minor.Build` (`Directory.Build.props`).
   Inside one closure the pipeline guarantees one file per name, so no binding redirects are needed.

### 5.1 How long old versions stay usable (D102)
These rules are for system packages that run as jobs. A user's own script versions stay until the user disables them. A library or tool package stays as long as an enabled package uses it.

| Case | What happens |
|---|---|
| A new version, same solver version | New runs use the newest. The old one can still be chosen for **30 days** after the new one was published, then the sweep disables it ([05 §4](05%20-%20Database.md#4-claim-sql-shape)) |
| **The solver version changes** | The server checks results with its own solver and has only the current one ([07 §6](07%20-%20Security.md#6-result-integrity)). It therefore disables, when it starts with the new solver, every package made for another solver version. Waiting jobs are cancelled with the reason `PackageDisabled` |
| Jobs already running then | They finish, and their results stay a private output. They are not stored and not spot-checked, and the machine is **not** marked as disputed |
| A faulty or unsafe version | The operator disables it at once, with "Stop now" if needed ([04 §5.1](04%20-%20Node%20Protocol.md#51-stop-now-d93)) |

- The manifest of a package whose results a server step checks states its `solverVersion`. The sink compares it with the server's own before it solves anything again. A batch that contains another version is kept private as a whole.
- **As built (DiGi.Node#6, #15):** the server's version is the one of the solver it was built with, unless `SolverVersion` in `Node.json` names another. The manifest's is the optional
  `SolverVersion` of `PackageManifest`; for a manifest without it this rule does not apply, the 30-day rule still does.
- **Release order:** the package for the new solver is published right after the server is updated. Until then the script shows "A new version is being prepared" and cannot be started.
- **Run again** uses the original version while it is enabled. Otherwise it offers the newest and says that results may differ. The new job then starts from the beginning, because a checkpoint of another version may not fit.
- A disabled version is kept for good, so every stored result can be traced to the version that made it.

Facts: an old version is disabled after 30 days and not before, and the newest one never; a changed solver version disables at the start, cancels a waiting job and keeps a
running job's result private without a disputed mark; a re-run of a disabled version without a chosen replacement is refused, and with one carries no checkpoint.

## 6. Sizes and data transfer
Measured on 2026-12-16 from the built `bin` folders and the NuGet cache. Compression is `gzip -6`.

### 6.1 Runtimes and libraries
| Item | Raw | Compressed | Where it lives |
|---|---:|---:|---|
| .NET 10 runtime with WPF, self-contained (D47) | 132 MB, 244 files (minimal WPF app, English resources only) | **56.9 MB** | In the app folder, shipped with every full package; deltas only after a runtime patch |
| Current GIS tray `bin` (self-contained, everything) | **579 MB**, 614 files | — | What DiGi.Node.UI replaces |
| All DLLs in that `bin` | 205 MB, 478 files | — | of which 174 MB is the .NET/WPF/ASP.NET runtime |
| All 53 `DiGi.*.dll` | 8.6 MB | — | |
| DiGi + Npgsql + NTS + MathNet + Serilog | 12.6 MB | **4.2 MB** | Upper bound of what any package closure needs today |
| Pure-compute DiGi closure of the solar engine (Core, Geometry, GIS, Analytical, Solar, EPW, Math, Unit, …) | ≈ 1.4 MB | ≈ 0.5 MB | |
| Solar closure as it stands (with `DiGi.GIS.PostgreSQL` 2.35 MB, Npgsql 1.4 MB, NTS 0.9 MB, MathNet 1.6 MB) | ≈ 7–8 MB | ≈ 2.5–3 MB | One download per machine, then cached |
| Roslyn (`Microsoft.CodeAnalysis` + `.CSharp` + scripting) | 10.1 MB | ≈ 3.5 MB | **Server** with option B; node with option A |
| IronPython (5 assemblies) | 4.8 MB | ≈ 1.8 MB | Node, only if IronPython is offered (§8) |
| `DiGi.UI.Windows` | 18 KB | — | Tray |
| `DiGi.Node.UI` + worker + runtime, estimated | 1–2 MB | < 1 MB | Velopack full package. Deltas are typically tens of KB |

### 6.2 Payload data (real fixtures from `DiGi.Test/files`)
| Item | Raw | gzip | Ratio |
|---|---:|---:|---:|
| `buildingmodel_5072294.json` (a typical single building) | 16 KB | 2 KB | 7.5× |
| `BuildingModel_ValidGeometry.json` | 67 KB | 4 KB | 14.9× |
| `BuildingModel_Envelope.json` (large) | 872 KB | 60 KB | 14.4× |
| EPW weather file (Warsaw) | 1,581 KB | 226 KB | 7.0× |

DiGi JSON compresses 7–15×. **Data dominates packages by orders of magnitude after the first run**: a node that solves
10,000 buildings moves hundreds of MB of models (see [11 §4](11%20-%20Pilot%20-%20Solar%20Radiation.md#4-data-volumes)) against a one-off 3 MB package.
Two consequences:
1. **Response compression on `api.digiproject.uk`** for `application/json` (Brotli/gzip) is worth more than any package
   optimisation. Measured (Q8): Cloudflare compresses JSON for clients; the origin may not, see
   [16 §8.7](16%20-%20Interruptions%20and%20Slow%20Networks.md#87-the-proxies-cloudflare-free-plan-and-nginx). The broker sends
   `Accept-Encoding: br, gzip` and decompresses.
2. Script text (KBs) and input JSON (≤ 256 KiB) are negligible.

## 7. Building system packages (and the `HintPath` trap)
DiGi projects reference each other through `HintPath`, which **drops transitive NuGet packages**
(`Coding - Host Dependencies.md`). A package assembled by copying `bin/*.dll` would miss a dependency and fail with a
*partial result*, not an error. Rules for the pipeline:
1. Each system package is a `net10.0` class library project (`DiGi.Node.Packages.<Name>`) in **its own repository
   of the same name** (D49; the version branch is the package version), published with `dotnet publish`. The publish output **plus its `.deps.json`** is the closure. Only
   a computation that runs on a node gets a repository: the engine libraries ride in its closure, and library packages
   (§5) are made from a library's own build without a project.
2. A publish-time check loads the closure in a fresh `AssemblyLoadContext`, resolves every reference of every assembly,
   and fails on anything unresolved or on a forbidden framework (§5.5).
3. The pipeline hashes the files, writes `manifest.json`, signs it with the release key (connected only for the signing), and
   uploads with `POST node/admin/packages` (`key` header, `Coding - WebAPI Simple Authorization.md`).

**As built, points 1 and 2 ([DiGi.Maintenance#24](https://github.com/DiGi-Organization/DiGi.Maintenance/issues/24)):** `PublishNodePackage.ps1` and `CheckNodePackage.ps1` in `DiGi.Node/Scripts`.
- `NodePackage.json` beside the project holds the manifest without the version (the project's), the files and their hashes (the build's). An unknown field is refused.
- A step also has `Inputs`, `Outputs` and `Tools` there ([DiGi.Maintenance#28](https://github.com/DiGi-Organization/DiGi.Maintenance/issues/28)). The script writes the `TypeNames` from the DiGi assemblies of the package, loaded in a context of their own, and refuses an output type that is not one of them ([18 §3.2](18%20-%20Workflows%20and%20Artifacts.md#32-manifest-additions)).
- The `.deps.json` is compared with the output and not shipped, because the worker does not read it. Debug and documentation files are left out too.
- A file that is no library is refused: the worker hands a package only its libraries. Data is an embedded resource or an input.
- A reference counts as resolved by .NET only when the installed `Microsoft.NETCore.App` 10.0.x has it in that version or a higher one.
- The same commit with the same libraries gives the same ZIP, so publishing it again is the same package.

**As built, point 3:** `SignNodePackage.ps1` and `UploadNodePackage.ps1`, two steps, so the drive with the release key is removed before anything is sent. The signature lies beside the ZIP as `<package>.signature.json`. Both run `Query.PackageVerificationResult`, so what a node would refuse is never uploaded.

**`POST node/admin/packages`** was the first route under `node/admin/`; the operator routes ([04](04%20-%20Node%20Protocol.md#operator-routes-d92), D92) share its key and its configuration. All of them follow that guideline in full:
- **Deny by default.** The key comes from `[FromHeader(Name = "key")]`, never the query. A missing or unreadable configuration, `Enabled = false`, a blank configured
  key and a blank or wrong supplied key each answer **401**, and one fact covers each, next to the one that accepts.
- `NodeAdminConfiguration` (`Key`, `Enabled`) is built by a factory that fails closed and is registered once as a singleton. The committed
  `files/NodeAdmin.json` has `Enabled = false` and an empty key; the real one is in `user files/`. Keys are compared with `CryptographicOperations.FixedTimeEquals`.
- **The key is not what makes a package trusted.** The route also checks the release-key signature, every file hash and the file paths (§2), so a stolen admin key can upload
  nothing new that a node would run. Releases of the tray are not published through a route: `Deploy.ps1 -NodeRelease` and, on the server, `PublishNodeRelease.ps1` copy the signed files to the releases folder.

> [!NOTE]
> **Superseded for the pilot (Q3, 2026-12-17).** Packages no longer call DiGi APIs: they are steps over artifacts, and
> server steps read and write DiGi data ([18](18%20-%20Workflows%20and%20Artifacts.md)). The finding below is kept because it
> still applies to any broker-based `kind: task` package, and a deeper survey found the coupling larger than stated:
> the client helpers resolve routes through the controller types, and `DiGi.WebAPI` itself references
> `Microsoft.AspNetCore.App`.

**Pilot constraint found during the survey.** `WebAPIBuildingSolarRadiationSolveTask` lives in the WPF library
`DiGi.GIS.PostgreSQL.UI` (`net10.0-windows7.0`, `UseWPF`, ASP.NET framework reference). The client helpers it uses
(`DiGi.GIS.WebAPI.Query.*`) live in `DiGi.GIS.WebAPI`, which carries `FrameworkReference Microsoft.AspNetCore.App`,
Swashbuckle and JwtBearer, because the same assembly holds the server controllers. A package built on it would need the
ASP.NET Core runtime on every node. Options, in order of preference (Q3):
1. Split a **`DiGi.GIS.WebAPI.Client`** (`netstandard2.0` or `net10.0`, no ASP.NET) out of `DiGi.GIS.WebAPI`, holding the
   route constants and the `Query.*Async` HTTP helpers. Move `WebAPIBuildingSolarRadiationSolveTask` into a UI-free
   library (for example `DiGi.GIS.PostgreSQL.Solar` or a new `DiGi.GIS.Solar.WebAPI`). The YOLO runner hit the same
   problem and solved it the same way (`DiGi.GIS.YOLO.UI/README.md`, "Why the pipeline lives here").
2. Install the ASP.NET Core runtime with the node (≈ +20 MB) and allow `Microsoft.AspNetCore.App` in packages. This is
   faster for the pilot, but every node then carries a web-server framework it never uses.

## 8. Python
| Option | Size | Capability | Isolation |
|---|---|---|---|
| IronPython 3.4 in the worker (DiGi.Scripting.Python today) | 4.8 MB | Pure Python 3.4 only; no numpy, no torch | Same worker sandbox |
| **CPython embeddable distribution** (`python-3.x-embed-amd64.zip`) as a library package, run as a child of the worker | ≈ 10–15 MB + wheels | Real Python, wheels (numpy ≈ 15 MB, torch ≈ 200 MB+) | Same AppContainer. The Job Object must then allow one child process |
| A user's own Python | 0 | Anything installed | None (their environment). Not acceptable for code the user did not write |

**Decision (D12, 2026-12-18):** Python only when a concrete script needs it, from stage 2 at the earliest, as CPython embeddable. The interpreter and wheels are content-addressed
library packages, so numpy downloads once. IronPython is not worth offering: it cannot run the workloads that make
Python attractive (ML, Year Built, YOLO), and DiGi already runs real Python out of process (`DiGi.Python`,
`DiGi.GIS.YOLO.UI`). The entry contract stays the same: JSON in, JSON out, a progress and log protocol on stdout, and
the broker for HTTP.

**Test first.** Two rules stand against Python in user scripts today: they always run under LPAC (D42), and they may not
start a child process ([07 §3](07%20-%20Security.md#3-trust-levels-and-capabilities)). EnergyPlus's `python312.dll` is denied while it loads under LPAC
([18 §12](18%20-%20Workflows%20and%20Artifacts.md#12-sandbox-and-load-tests-2026-12-17)); the standard embeddable CPython has not been tested. The Python
work therefore starts with a start fact for the embeddable distribution (with numpy) under LPAC, as a child process and loaded into
the worker. If it fails, whether Python may run in the plain AppContainer is a new question for the owner, not an
implementation choice.

## 9. Changes needed in DiGi.Scripting
Needed only for option A (node-side compile) and for the server compile path of option B. Track them as DiGi.Scripting
issues:
1. `ExecuteAsync(..., CancellationToken cancellationToken)`, with the token last; pass it to `RunAsync`.
2. Typed inputs: a `globalsType` supplied by the caller (`INodeJobContext`), in place of `[name]` text substitution.
3. `References` as `MetadataReference`s from explicit file paths (the closure). Never names resolved from the host's
   probing paths.
4. Compile and emit to a byte array (`Compilation.Emit`) for option B, separate from running.
5. A serializable `ScriptResult`/`CompilationResult` (diagnostics with line and column), so `Response` with its raw
   `Exception` stays local.
6. Drop `System.Type` from serialized `VariableType` for anything that crosses the network, or check it against an
   allowlist (deserialization hardening, [07](07%20-%20Security.md)).

## Sources
- Microsoft, *Implementing an AppContainer* and *CreateProcess in a sandbox*: learn.microsoft.com/windows/win32/secauthz/implementing-an-appcontainer
- R. Chen, *The Old New Thing*, 2023-02-09: create the process suspended, assign it to the job, then resume.
- Velopack package and docs: nuget.org/packages/Velopack, velopack.io
- Measurements: `DiGi.GIS.PostgreSQL.UI/bin`, `DiGi.Scripting/bin`, `DiGi.Solar/bin`, `DiGi.ComputeSharp/bin`, `%USERPROFILE%/.nuget/packages`, `DiGi.Test/files`.
