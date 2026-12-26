# 11 — Pilot: Building Solar Radiation

The first system package, `digi.solar.buildingradiation`. It is the existing solar solve, moved from the GIS tray onto
nodes.

> [!NOTE]
> **Owner decision (Q3, 2026-12-17):** the pilot is a **system workflow**, not one package that reads and writes over
> HTTP. A server source step reads building tiles and the EPW, the package is a step mapped over the tiles (no network
> on the node), and a server sink step validates and stores the results
> ([18 §9](18%20-%20Workflows%20and%20Artifacts.md#9-example-the-solar-pilot-as-a-workflow)). The parameters, requirements,
> data volumes and acceptance criteria below still apply; the package design, capabilities and refactors are updated.

## 1. Why this task
- **CPU-heavy, data-light per building:** `Parallel.For` over buildings, each solved against its shading context.
- **It already runs from a client:** `WebAPIBuildingSolarRadiationSolveTask` reads and writes only through the GIS Web
  API (`gis/building2d/centroidsbycountyid`, `gis/buildingsolarradiation/referencesbycountyid`,
  `gis/buildingmodel/itemsbyreferences`, `itemsbycircle`, `gis/epwfile/locations`, `itembyid`,
  `gis/buildingsolarradiation/setsolarradiations`). No database credential is needed.
- **Idempotent writes:** upsert on `(county_id, building_model_id, radius, solver_version)`, plus `SkipExisting`. A
  cancelled or expired job can simply be run again, and an interrupted one can continue on another machine: its
  manifest declares `"execution": { "idempotent": true, "maxAttempts": 5 }`
  ([16 §5](16%20-%20Interruptions%20and%20Slow%20Networks.md#5-which-jobs-may-run-again)).
- **Partitionable:** by county part. Several machines can share one region.
- No GPU (ComputeSharp is not in the chain), so the sandbox open question about D3D12 does not block it.

## 2. Package design
```
DiGi.Node.Packages.Solar (net10.0 class library)
└── Classes/SolveStep.cs    : INodeStep        // the adapter, about 100 lines
      ExecuteAsync(context):
        options  = Create.BuildingSolarRadiationSolveOptions(context.ParametersJson)   // validated
        tile     = context.Inputs["tile"]       // receivers + context models (server.gis.buildingtiles)
        epw      = context.Inputs["weather"]    // server.gis.epw
        results  = <solar compute, separated from HTTP by R2>(tile, epw, options, progress, cancellationToken)
        await context.AddOutputAsync("results", results)   // stored by server.gis.storesolarradiation
        return NodeStepResult.Succeeded({ solved, skipped, failed, failedSamples[], durationSeconds })
```

**Input schema** (the subset of `PostgreSQLBuildingSolarRadiationSolveOptions` that makes sense remotely):

| Parameter | Type | Default | Bounds |
|---|---|---|---|
| `countyIds` | integer[] (`format: digi-county-id`) | required | 1–50 county **part** ids (`Coding - GIS Administrative Data.md`: key by `id`, not by code) |
| `radii` | integer[] | `[0, 50, 100]` | each 0–500 |
| `selection` | integer (`BuildingSelection`) | 1 (`Missing`) | 1 `Missing`, 2 `MissingOrChanged`, 3 `All` ([25 §4.3](25%20-%20Runs%20and%20Results.md#43-the-overview-and-the-update)) |
| `includeUnknownAge` | boolean | `false` | only with `selection` 2 |
| `buildingCountMax` | integer? | `null` | ≥ 1 |
| `tileSize` | integer | 250 | 50–1000 |
| `buildingBatchSize` | integer | 100 | 10–1000. Buildings the solver takes at once (the engine's `BatchSize`), not the `batchSize` of a workflow's `map` ([18 §5.2](18%20-%20Workflows%20and%20Artifacts.md#52-map-and-reduce)) |
| `receiverCountMax` | integer | 400 | |
| `casterTriangleCountMax` | integer | 32000 | |
| `maxDegreeOfParallelism` | integer | 0 (the node decides, from `maxCpuPercent`) | 0–the node's cores |

`CommandTimeout` and other server-only fields are not exposed.

**As built** (DiGi.Node#14)
- `countyIds` and `tileSize` are checked by the step and used by the source, which makes the tiles. `selection` and `includeUnknownAge` go to the source only (DiGi.Node#23); the package still takes `skipExisting` of its old parameters and does nothing with it.
- A job has one tile, so its progress reads `Tile 1/1, batch b/B`.
- **The map has one line per building:** the energy of all receiving surfaces over their area, in kWh/m² per year, at the largest radius solved, where the shading is most complete.
- `failed` counts every building and radius without a result: failed, not solvable, or over the ceiling of caster triangles.
- `deterministic` is `true`: the clock is read only for `durationSeconds`, which is no output.

**Requirements** ([06 §2.1](06%20-%20Script%20Execution%20and%20Packages.md#21-requirements)): minimum 2 usable threads,
4 GB memory and 2 GB free disk; recommended 16 threads, 16 GB memory and 20 Mbit/s down. No GPU. The minimums are
deliberately low so that a laptop can take a small county part; the recommendation and the speed score in the machine
list tell the user where a large one belongs. P0 replaces these figures with measured peaks.

**Sandbox:** `"sandbox": "Lpac"` (D42): managed code only, no native tool, no GPU; the package's start fact runs it under
LPAC. **Capabilities:** none on the node. The server source reads the tiles, and the server sink spot-checks 2 % of each batch and
writes the results only for an account that may write shared data (D38, D99, [07 §6.1](07%20-%20Security.md#61-who-may-write-shared-data-d99)); other accounts get them as a private output ([18 §7](18%20-%20Workflows%20and%20Artifacts.md#7-server-steps)).
`selection` is applied by the source, which leaves out of the tiles what it does not take. `Missing` asks only whether a result exists; `MissingOrChanged` also compares the input hash stored with each result with that of today ([25 §4](25%20-%20Runs%20and%20Results.md#4-only-what-changed-d128), D128).

**Progress:** the engine reports a running building count (`ProcessedBuildingCount`). The total is the number of
references to solve, known after the references read. The message is `Tile t/T, batch b/B`.

**Interruptions:** in P2 the package saves no checkpoint (`"checkpoints": false`). A resumed or re-run job starts again,
and the selection `Missing` skips what is stored. If P0 shows that re-reading the references of a large county part is
expensive, R5 adds a tile checkpoint ([16 §4](16%20-%20Interruptions%20and%20Slow%20Networks.md#4-checkpoints)).

## 3. Prerequisite refactors (outside DiGi.Node)
The survey found that the client engine cannot ship as it is ([06 §7](06%20-%20Script%20Execution%20and%20Packages.md#7-building-system-packages-and-the-hintpath-trap)):

| # | Change | Repository | Why |
|---|---|---|---|
| R1 | **Not needed for the pilot (Q3).** Optional hygiene: split `DiGi.WebAPI.Client` and `DiGi.GIS.WebAPI.Client` (no ASP.NET) with route constants shared by client and controllers | DiGi.WebAPI, DiGi.GIS.WebAPI | The client helpers resolve routes through controller types, and `DiGi.WebAPI` itself references `Microsoft.AspNetCore.App`. Only a broker-based `kind: task` package would need it |
| R2 | Separate the solar compute of `WebAPIBuildingSolarRadiationSolveTask` (tile models, context and EPW in; radiation results out) from its HTTP calls, in a UI-free library with no ASP.NET. The GIS tray's task keeps its HTTP calls and calls the compute | DiGi.GIS.PostgreSQL (or a new DiGi.GIS.Solar) | The WPF library needs `Microsoft.WindowsDesktop.App` and the ASP.NET framework; the step needs neither and no network |
| R3 | Optional: split the engine base `BuildingSolarRadiationSolveTask` from `DiGi.GIS.PostgreSQL.Solar`'s Npgsql dependency | DiGi.GIS.PostgreSQL | Removes about 3.8 MB (`DiGi.GIS.PostgreSQL` 2.35 MB + Npgsql 1.4 MB) from the closure. Not required: unused types still load lazily |
| R4 | **Dropped (Q3).** A step has no HTTP client, so there is no token to renew | — | — |
| R5 | **Not needed (P0).** Optional: report "tile done" after a tile's writes have been stored, and accept a set of completed tiles to skip | wherever R2 lands | A checkpoint that saves the references re-read on resume — which P0 measured at **39 KB in 0.06–0.15 s** for a whole part (§4), so the checkpoint would save nothing |

The GIS tray keeps working: `UIWebAPIBuildingSolarRadiationSolveTask` keeps its HTTP calls and calls the separated compute.

## 4. Data volumes

**The estimate P0 replaced** (kept for comparison): a typical building model is 16 KB of JSON (a larger one 67 KB),
compressing 7.5–15×. The EPW file is 1.6 MB (226 KB gzip) and is read once per location. For **1,000 receiver
buildings**, assuming a 25 KB average model, a 250 m tile and a 100 m maximum radius, the context area per tile is
(250 + 2 × 100)² / 250² ≈ **3.2×** the tile, so ≈ 3,200 models are read per 1,000 receivers: **80 MB raw, ≈ 8 MB**
with gzip or Brotli (≈ 10×). Results were not measured: assumed **≤ 5 KB** per building and radius, so ≈ 15 MB raw for
three radii, about 2 MB compressed.

**Measured — P0, 2026-12-19:** county part **78249**, radii **0 / 50 / 100 m**, `buildingCountMax` 1,000, tile 250 m,
batch 100, solver v1, `skipExisting` on; `UIWebAPIBuildingSolarRadiationSolveTask` from the workstation
(**AMD Ryzen 9 9950X**, 16C/32T) against `api.digiproject.uk` (server **AMD Ryzen 7 5825U**, 8C/16T). **1,000
buildings, 2,998 results** (2 failed on a geometry defect, logged per building), **wall 42.1 min**
(10:39:38–11:22:13 UTC), solve 30,426 s summed / 20,762 s process CPU, server **17.31 CPU s** for the reads and the
storing.

**Size of the results — measured 2026-12-26** ([DiGi.Node#15](https://github.com/DiGi-Organization/DiGi.Node/issues/15)): 1,008 buildings of the same county part in 54 tiles, three radii, gave
**13.0 MB** compressed, 4.3 KB per building and radius; the largest tile (67 buildings) gave **0.92 MB**. The package therefore allows **16 MiB** per job (`limits.outputMiB`), so the default quota of
20 GB holds the reservation of about 1,280 tiles; the whole county part has about 305.

| Scale | Raw down | Compressed down | Download at 100 Mbit/s (compressed) |
|---|---:|---:|---:|
| 1,000 buildings (**measured**) | **140.5 MB** | **16–32 MB** | 1.3–2.6 s |
| 100,000 buildings (a large county, extrapolated ×100) | ≈ 14 GB | ≈ 1.6–3.2 GB | ≈ 2–4 min |
| 1,000,000 buildings (extrapolated ×1,000) | ≈ 140 GB | ≈ 16–32 GB | ≈ 21–43 min |

- "Raw down" is the run's response bodies as logged by the nginx api vhost (342 requests, all 200); the rows below
  scale it per receiver — the 8.4 MB EPW read is once per location and does not scale.
- "Compressed down" is what a client sending `Accept-Encoding` gets: nginx gzip at the origin (configured 2026-12-19:
  `gzip_proxied any; gzip_types application/json;` beside the deployed `gzip on`) measures **4.4–6.9×**, Cloudflare's
  edge **5.4–8.9×**. **The tray client sends no `Accept-Encoding` anywhere in `DiGi.WebAPI`, so for the pilot
  compressed = raw: 140.5 MB, 11.2 s at 100 Mbit/s.** The gzip before/after on the same route is byte-identical for
  such a client (measured: 8,319 B either way) and compressed for a header-sending one (8,319 → 1,781 B).

**Where the bytes go** (nginx `api_access.log`, run window):

| Read | Requests | Bytes |
|---|---:|---:|
| `buildingmodel/itemsbycircle` — neighbour context | 67 (one per batch) | 103.6 MB |
| `buildingmodel/itemsbyreferences` — receivers | 69 | 27.9 MB |
| `epwfile/itembyid` — once per location | 1 | 8.4 MB (the estimate said 1.6 MB) |
| centroids, county path lookups, write responses | 205 | 0.55 MB |
| **total down** | **342** | **140.5 MB** |

- The context is fetched **per batch**, not once per tile: ≈ 4,800 model fetches (67 × ~57 + 69 × ~15 at the measured
  ≈ 27 KB a model) against the estimated 3,200, with the same neighbourhood models re-fetched across batches. The
  context re-read, not the model size, is what carried the run from the estimated 80 MB to 140.5 MB.
- **Up ≈ 403 MB per 1,000 buildings** (derived: 543.3 MB interface net after removing a measured 4.1–4.2 MB/min
  background, minus the 140.5 MB down) — **2.9× the down side**, and the side the estimate got wrong: the hourly
  shading factors (8,760 B per surface, base64 in DiGi JSON) put **≈ 134 KB per building and radius** on the wire, so
  2,998 results ≈ 403 MB rather than the assumed ≤ 5 KB → 15 MB (**~27× low**). The bare result reads at **6.7 KB**
  mean (45 GETs over 15 buildings × 3 radii: min 3.3, max 20.1 KB; the radius adds ~1.7 %), and the stored row is
  **9.5 KB** (partition 28,524,544 B ÷ 2,998, shading factors packed into their own column).
- Re-reading the part's references — the input that decides R5 — is **39 KB in 0.06–0.15 s** (998 / 1,000 / 1,000
  refs at radius 0 / 50 / 100; `[]` before the run).

**Conclusions:**
1. **Q8 (2026-12-17), measured:** the uplink carries **raw** bytes for the pilot client — it never sends
   `Accept-Encoding`, so neither nginx gzip nor Cloudflare can fire; both work for clients that do (origin gzip added
   2026-12-19, 4.4–6.9×; Cloudflare 5.4–8.9× measured). Compression for the pilot needs a client header, which is out
   of P0's scope ([16 §8.7](16%20-%20Interruptions%20and%20Slow%20Networks.md#87-the-proxies-cloudflare-free-plan-and-nginx)).
2. The server still serialises every model, but it is **cheap**: 17.31 CPU s for the whole run's reads and storing —
   **17.3 ms per building solved** (upper bound, background included) and **0.083 %** of the solve (§5.1). Reads do not
   dominate, so the cached, compressed tile bundle (`gis/buildingmodel/tile?…`) is a **bandwidth** optimisation for the
   140.5 MB down and the 403 MB up, not a CPU prerequisite; §5.1's first row says go on as designed.
3. The package itself (≈ 3 MB compressed, once per machine) is irrelevant next to the data.

## 5. Phases
| Phase | Work | Exit criterion |
|---|---|---|
| **P0 — measure today, no new code** | Run the existing client task `UIWebAPIBuildingSolarRadiationSolveTask` from a workstation against `api.digiproject.uk` for one mid-size county part. Record bytes in and out (a proxy log or `HttpClient` handler counters), wall time, workstation CPU, server CPU during the run, whether responses are compressed, the proxy's `client_max_body_size` and `proxy_read_timeout`, and the time to re-read the references of the county part (decides R5) | A table of real figures replacing the §4 estimate, and the row of §5.1 that applies — **both delivered 2026-12-19** |
| P1 — refactors | R2 (and R3 if cheap), with the types of a tile and of its result | GIS tray unchanged in behaviour; facts green |
| P2 — package, server steps and workflow | `DiGi.Node.Packages.Solar` (a step), publish, closure check, sign, upload; then the server steps `server.gis.buildingtiles`, `server.gis.epw` (both built, one weather station per run, [18 §7](18%20-%20Workflows%20and%20Artifacts.md#7-server-steps)) and `server.gis.storesolarradiation`, whose spot check uses the compute of R2; the signed system workflow definition | The package passes the closure check, and the canary node runs it on a tile artifact; the sink refuses a result for a building outside its tile |
| P3 — end to end | Run from Settings → Nodes on one machine, cancel mid-run, re-run with `selection` `Missing`, compare results with a server run on the same county | Results match within the limits of [07 §6.2](07%20-%20Security.md#62-how-much-a-solar-result-may-differ-d100) (D100). Cancellation ≤ 15 s. A job queued for an idle machine starts within 2 s (long-poll, D39). Progress visible in both UIs |
| P4 — fan-out | "Split by county part" on the run form: one job per part, spread across available machines | Two machines finish one region in about half the time |

### 5.1 Limits that decide what follows P0 (D86)
P0 runs before the rest of phase 1. The limits were fixed before the measurement. The share is **the server's CPU time for the reads, the storing and the
2 % spot check, divided by the CPU time of the solve itself**, for the same buildings. The spot check is calculated from the solve (P0 has none yet), and the
report names both processors, because the two times come from different machines.

| Share | What follows |
|---|---|
| Up to 25 % | Go on as designed |
| Over 25 %, up to 50 % | The cached, compressed tile bundle (§4, conclusion 2) is built before the pilot |
| Over 50 % | Phase 2 does not start with this task; the owner chooses another pilot task |

**P0 (2026-12-19): the row that applies is "Up to 25 % — Go on as designed."** Measured: server CPU for the reads and
the storing **17.31 s** (Ryzen 7 5825U; an upper bound, it includes unrelated background load) against the solve's
**20,762 s** of process CPU (Ryzen 9 9950X; the solver's summed job time, 30,426 s, would give 0.057 %) = **0.083 %**.
The 2 % spot check, calculated from the solve because P0 has none (0.02 × the solve: 415 s at equal speed, ≈ 830 s
allowing for the slower server CPU), lifts the share to **≈ 4 %** at the outside — still far inside the first row. The
pilot proceeds as designed; the tile bundle of §4 conclusion 2 is a bandwidth optimisation, not a prerequisite.

### 5.2 The time a server step takes for a county part at 25% (D88)
No server step exists before P2 (§5, P2), so the stand-in agreed with the owner
([DiGi.Node#29](https://github.com/DiGi-Organization/DiGi.Node/issues/29)) is the tray's own solve **on the server**:
`UIPostgreSQLBuildingSolarRadiationSolveTask` on ALIWAVA (AMD Ryzen 7 5825U, 8C/16T, Windows 11), twice over the
same county part **78249** — radii 0/50/100 m, `buildingCountMax` **1,000**, tile 250 m, batch 100, `skipExisting`
**off** (on, and the part would have skipped the 1,000 buildings P0 already stored and measured nothing). Both runs'
start lines in the tray log read `skip existing false`, and the wall times below are the log's own timestamps, not
the wrapper's (which spans the gap around a run).

| | Throttled — 25 %, below normal | Unthrottled — all 16, normal |
|---|---|---|
| Wall time (2026-12-21) | **3 h 00 m 26 s** (08:35:02.828 → 11:35:28.714) | **2 h 01 m 01 s** (14:49:39.450 → 16:50:40.098) |
| Process CPU | 36,640 s (the capture also spans ~25 idle minutes — an upper bound) | 37,780 s |
| Effective cores (CPU ÷ wall) | **3.38**, inside the 4 allowed | 5.20 of 16 |
| Throttle at the end; process | `0xF`, BelowNormal, held to the end, not restarted | `0xFFFF`, Normal |
| Output | 1,000 buildings, 2,998 stored, 0 already stored, 2 failed, 67 batches | identical — the same two buildings failed at radius 0 (§4's defect) |

**The throttle costs 1.49×, not 4×.** The solver runs 8 threads and saturates at ≈5.2 effective cores even with all 16
available (it waits on reads and on its own queueing), so 4 processors at below-normal priority give up about a third
of the throughput, not three quarters. The CPU seconds agree within 3 % — the same work was done both times. For the
machine contrast: the same capped run took **42.1 min** unthrottled on the Ryzen 9 9950X workstation (§4), so the
server laptop is ≈2.9× slower even unthrottled.

The output match is at the count level — same totals, same two per-building failures, same 67 batches. A value-level
diff needs the database and was not done (the stated limit of the check in [#29](https://github.com/DiGi-Organization/DiGi.Node/issues/29)).

**Answer to D88:** a throttled step for a county part takes **3 h 00 m for the capped 1,000 buildings — 1.49× the
unthrottled 2 h 01 m — and that is usable for the pilot**: one step at a time is an hour-scale wait for the next
account, and the real P2 source and sink steps (read, validate, spot-check 2 %, write — §5.1) are a fraction of a
full solve. The part holds 5,792 pending buildings, so uncapped this same stand-in would extrapolate to ≈17 h
throttled (linear, unverified) — it is the cap, not the throttle, that keeps a step short.

Caveats: the two runs ran different builds of the tray (a redeploy sat between them), but no source in the solve path
changed — a rebuild, not a code change. .NET saw 16 logical processors in both runs (the environment's processor
count ignores affinity) and sized itself for 8 threads; the operating system still enforced the cap, which the 3.38
effective cores show. A sign-in attempt inside run 1's window failed while the solve ran — the API reported healthy
and the solve's own read waits total ~2 s, so causation is not established, and it was not retested afterwards.
D88's disk half, from P0's environment capture of 2026-12-19: C: 100.7 of 150.0 GB free, D: 705.4 of 779.5 GB,
E: 5,849.5 of 9,314.0 GB — every volume above D88's floor of 50 GB or 10 % (the larger), which on C: binds before
the 100 GB artifact cap. Evidence: `d88-throttled-20261221-115818` and `d88-unthrottled-20261221-165150`, each a JSON
plus its tray-log tail, written by `Measure-D88ServerStep.ps1` into the synced data folder.

## 6. Acceptance criteria (pilot done)
- A user installs DiGi Node from Settings → Nodes, pairs it, and sees it green within 15 s.
- They run "Solar radiation" for a county part on that machine from Settings → Nodes, see live progress in the browser and the
  tray, and cancel it from either side.
- Results land in `building_solar_radiation` with `user_email` set to the owner and match a server run, reached in the two steps of §6.1.
- Deleting the machine stops a running job within 5 s and the machine disappears from the list.
- An update published during the pilot is offered in the tray, applied with one click, and the machine reappears with
  the new version.
- **Power off:** the gate checks of phase 1 repeated with the real job: the machine is switched off mid-run (a VM turned off). Back within 5 minutes, the job resumes on it;
  back after 15 minutes, the job continues on a second machine. The stored results match a clean run
  ([16 §10](16%20-%20Interruptions%20and%20Slow%20Networks.md#10-facts-and-gate-checks)).
- **Slow network:** the job completes over a 1 Mbit/s link with 500 ms round trip and 5 % loss, and over a 1-minute
  and a 15-minute cable pull, without a lost lease while renewals were only delayed.
- **Not part of the pilot:** running it on a shared machine. Shared machines come later (D103), and that check is in their own gate ([12](12%20-%20Roadmap.md#later-shared-machines-d103)).

### 6.1 Writing to production in two steps (D99)
A node result and a server result share one key (`SolarSolverVersion` is the constant 1), so a new one overwrites the old one and nothing would be left to compare. Therefore:

1. **Compare first.** The workflow runs with `selection` `All`, so that buildings with a stored result are solved too, and with the owner's switch "May write shared data" off, so its results stay a private output. They are compared with a server run of the same buildings.
2. **Then store.** When they match, the existing rows of that county part are exported to a file, because there are no backups yet (D89). The switch is turned on, and the same
   county part runs again with `selection` `All` and is stored in the production table. If anything looks wrong, the file puts the old rows back.

It is **one mid-size county part** (by `id`) with the default radii 0, 50 and 100 m. P0 uses the same one, and the owner names it when P0 starts.
