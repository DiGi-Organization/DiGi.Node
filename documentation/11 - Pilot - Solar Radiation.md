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
| `skipExisting` | boolean | `true` | |
| `buildingCountMax` | integer? | `null` | ≥ 1 |
| `tileSize` | integer | 250 | 50–1000 |
| `buildingBatchSize` | integer | 100 | 10–1000. Buildings the solver takes at once (the engine's `BatchSize`), not the `batchSize` of a workflow's `map` ([18 §5.2](18%20-%20Workflows%20and%20Artifacts.md#52-map-and-reduce)) |
| `receiverCountMax` | integer | 400 | |
| `casterTriangleCountMax` | integer | 32000 | |
| `maxDegreeOfParallelism` | integer | 0 (the node decides, from `maxCpuPercent`) | 0–the node's cores |

`CommandTimeout` and other server-only fields are not exposed.

**Requirements** ([06 §2.1](06%20-%20Script%20Execution%20and%20Packages.md#21-requirements)): minimum 2 usable threads,
4 GB memory and 2 GB free disk; recommended 16 threads, 16 GB memory and 20 Mbit/s down. No GPU. The minimums are
deliberately low so that a laptop can take a small county part; the recommendation and the speed score in the machine
list tell the user where a large one belongs. P0 replaces these figures with measured peaks.

**Sandbox:** `"sandbox": "Lpac"` (D42): managed code only, no native tool, no GPU; the package's start fact runs it under
LPAC. **Capabilities:** none on the node. The server source reads the tiles, and the server sink spot-checks 2 % of each batch and
writes the results only for an account that may write shared data (D38, D99, [07 §6.1](07%20-%20Security.md#61-who-may-write-shared-data-d99)); other accounts get them as a private output ([18 §7](18%20-%20Workflows%20and%20Artifacts.md#7-server-steps)).
`skipExisting` is applied by the source, which leaves solved buildings out of the tiles.
It asks only whether a result exists, not whether the building or its neighbours changed since. Finding that needs an input hash stored with each result from the first pilot result on ([25 §4](25%20-%20Runs%20and%20Results.md#4-only-what-changed-d128), D128, issue 2.10).

**Progress:** the engine reports a running building count (`ProcessedBuildingCount`). The total is the number of
references to solve, known after the references read. The message is `Tile t/T, batch b/B`.

**Interruptions:** in P2 the package saves no checkpoint (`"checkpoints": false`). A resumed or re-run job starts again,
and `skipExisting` skips what is stored. If P0 shows that re-reading the references of a large county part is
expensive, R5 adds a tile checkpoint ([16 §4](16%20-%20Interruptions%20and%20Slow%20Networks.md#4-checkpoints)).

## 3. Prerequisite refactors (outside DiGi.Node)
The survey found that the client engine cannot ship as it is ([06 §7](06%20-%20Script%20Execution%20and%20Packages.md#7-building-system-packages-and-the-hintpath-trap)):

| # | Change | Repository | Why |
|---|---|---|---|
| R1 | **Not needed for the pilot (Q3).** Optional hygiene: split `DiGi.WebAPI.Client` and `DiGi.GIS.WebAPI.Client` (no ASP.NET) with route constants shared by client and controllers | DiGi.WebAPI, DiGi.GIS.WebAPI | The client helpers resolve routes through controller types, and `DiGi.WebAPI` itself references `Microsoft.AspNetCore.App`. Only a broker-based `kind: task` package would need it |
| R2 | Separate the solar compute of `WebAPIBuildingSolarRadiationSolveTask` (tile models, context and EPW in; radiation results out) from its HTTP calls, in a UI-free library with no ASP.NET. The GIS tray's task keeps its HTTP calls and calls the compute | DiGi.GIS.PostgreSQL (or a new DiGi.GIS.Solar) | The WPF library needs `Microsoft.WindowsDesktop.App` and the ASP.NET framework; the step needs neither and no network |
| R3 | Optional: split the engine base `BuildingSolarRadiationSolveTask` from `DiGi.GIS.PostgreSQL.Solar`'s Npgsql dependency | DiGi.GIS.PostgreSQL | Removes about 3.8 MB (`DiGi.GIS.PostgreSQL` 2.35 MB + Npgsql 1.4 MB) from the closure. Not required: unused types still load lazily |
| R4 | **Dropped (Q3).** A step has no HTTP client, so there is no token to renew | — | — |
| R5 | Optional: report "tile done" after a tile's writes have been stored, and accept a set of completed tiles to skip | wherever R2 lands | A checkpoint that saves the references re-read on resume. Only if P0 shows the need |

The GIS tray keeps working: `UIWebAPIBuildingSolarRadiationSolveTask` keeps its HTTP calls and calls the separated compute.

## 4. Data volumes
Measured inputs: a typical building model is 16 KB of JSON (a larger one 67 KB), compressing 7.5–15×. The EPW file is
1.6 MB (226 KB gzip) and is read once per location. Estimate for **1,000 receiver buildings**, assuming a 25 KB
average model, a 250 m tile and a 100 m maximum radius:

- The context area per tile is (250 + 2 × 100)² / 250² ≈ **3.2×** the tile, so ≈ 3,200 models are read per 1,000 receivers.
- Raw: 3,200 × 25 KB ≈ **80 MB**. With gzip or Brotli (≈ 10×): **≈ 8 MB**.
- Results (per-surface radiation and shading factors): not yet measured. Assumed ≤ 5 KB per building and radius, so
  ≈ 15 MB raw for three radii, about 2 MB compressed.

| Scale | Raw down | Compressed down | Download at 100 Mbit/s (compressed) |
|---|---:|---:|---:|
| 1,000 buildings | 80 MB | 8 MB | < 1 s |
| 100,000 buildings (a large county) | 8 GB | 0.8 GB | ≈ 1 min |
| 1,000,000 buildings | 80 GB | 8 GB | ≈ 11 min |

**Conclusions:**
1. Without response compression, the 100k case moves 8 GB through the Raspberry Pi proxy and the server's uplink.
   **Q8 (2026-12-17):** Cloudflare compresses JSON for clients, and the pilot's tiles travel as gzip artifacts, so this
   is no longer a pilot prerequisite. Whether the uplink carries compressed bytes depends on gzip in nginx; P0 measures
   it ([16 §8.7](16%20-%20Interruptions%20and%20Slow%20Networks.md#87-the-proxies-cloudflare-free-plan-and-nginx)).
2. The server still serialises every model. The pilot shifts the **solve** off the server, not the reads. Measure
   server CPU per building read against per building solved (phase P0 below). If reads dominate, a later
   optimisation is a cached, compressed tile bundle (`gis/buildingmodel/tile?…`), shaped to the solver's access
   pattern.
3. The package itself (≈ 3 MB compressed, once per machine) is irrelevant next to the data.

## 5. Phases
| Phase | Work | Exit criterion |
|---|---|---|
| **P0 — measure today, no new code** | Run the existing client task `UIWebAPIBuildingSolarRadiationSolveTask` from a workstation against `api.digiproject.uk` for one mid-size county part. Record bytes in and out (a proxy log or `HttpClient` handler counters), wall time, workstation CPU, server CPU during the run, whether responses are compressed, the proxy's `client_max_body_size` and `proxy_read_timeout`, and the time to re-read the references of the county part (decides R5) | A table of real figures replacing the §4 estimate, and the row of §5.1 that applies |
| P1 — refactors | R2 (and R3 if cheap), with the types of a tile and of its result | GIS tray unchanged in behaviour; facts green |
| P2 — package, server steps and workflow | `DiGi.Node.Packages.Solar` (a step), publish, closure check, sign, upload; then the server steps `server.gis.buildingtiles`, `server.gis.epw` and `server.gis.storesolarradiation`, whose spot check uses the compute of R2; the signed system workflow definition | The package passes the closure check, and the canary node runs it on a tile artifact; the sink refuses a result for a building outside its tile |
| P3 — end to end | Run from Settings → Nodes on one machine, cancel mid-run, re-run with `skipExisting`, compare results with a server run on the same county | Results match within the limits of [07 §6.2](07%20-%20Security.md#62-how-much-a-solar-result-may-differ-d100) (D100). Cancellation ≤ 15 s. A job queued for an idle machine starts within 2 s (long-poll, D39). Progress visible in both UIs |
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

1. **Compare first.** The workflow runs with `skipExisting` off, so that buildings with a stored result are solved too, and with the owner's switch "May write shared data" off, so its results stay a private output. They are compared with a server run of the same buildings.
2. **Then store.** When they match, the existing rows of that county part are exported to a file, because there are no backups yet (D89). The switch is turned on, and the same
   county part runs again with `skipExisting` off and is stored in the production table. If anything looks wrong, the file puts the old rows back.

It is **one mid-size county part** (by `id`) with the default radii 0, 50 and 100 m. P0 uses the same one, and the owner names it when P0 starts.
