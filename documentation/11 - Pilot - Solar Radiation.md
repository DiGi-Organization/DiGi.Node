# 11 — Pilot: Building Solar Radiation

The first system package, `digi.solar.buildingradiation`. It is the existing solar solve, moved from the GIS tray onto
nodes.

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
└── Classes/SolveTask.cs    : INodeTask        // the adapter, about 100 lines
      ExecuteAsync(context):
        options  = Create.BuildingSolarRadiationSolveOptions(context.InputJson)   // validated
        task     = new WebAPIBuildingSolarRadiationSolveTask(context.HttpClient, options)
        progress = new Progress<long>(n => context.Report(n, total, message))
        await task.ExecuteAsync(progress, context.CancellationToken)
        return NodeTaskResult.Json({ solved, skipped, failed, failedSamples[], durationSeconds })
```

**Input schema** (the subset of `PostgreSQLBuildingSolarRadiationSolveOptions` that makes sense remotely):

| Parameter | Type | Default | Bounds |
|---|---|---|---|
| `countyIds` | integer[] (`format: digi-county-id`) | required | 1–50 county **part** ids (`Coding - GIS Administrative Data.md`: key by `id`, not by code) |
| `radii` | integer[] | `[0, 50, 100]` | each 0–500 |
| `skipExisting` | boolean | `true` | |
| `buildingCountMax` | integer? | `null` | ≥ 1 |
| `tileSize` | integer | 250 | 50–1000 |
| `batchSize` | integer | 100 | 10–1000 |
| `receiverCountMax` | integer | 400 | |
| `casterTriangleCountMax` | integer | 32000 | |
| `maxDegreeOfParallelism` | integer | 0 (the node decides, from `maxCpuPercent`) | 0–the node's cores |

`CommandTimeout` and other server-only fields are not exposed.

**Requirements** ([06 §2.1](06%20-%20Script%20Execution%20and%20Packages.md#21-requirements)): minimum 2 usable threads,
4 GB memory and 2 GB free disk; recommended 16 threads, 16 GB memory and 20 Mbit/s down. No GPU. The minimums are
deliberately low so that a laptop can take a small county part; the recommendation and the speed score in the machine
list tell the user where a large one belongs. P0 replaces these figures with measured peaks.

**Capabilities:** `gis.read`; `gis.write.solarradiation` (the one route `setsolarradiations`, which also requires the
owner's `AllowUpdateSolarRadiationData` on the server side, unchanged).

**Progress:** the engine reports a running building count (`ProcessedBuildingCount`). The total is the number of
references to solve, known after the references read. The message is `Tile t/T, batch b/B`.

**Interruptions:** in P2 the package saves no checkpoint (`"checkpoints": false`). A resumed or re-run job starts again,
and `skipExisting` skips what is stored. If P0 shows that re-reading the references of a large county part is
expensive, R5 adds a tile checkpoint ([16 §4](16%20-%20Interruptions%20and%20Slow%20Networks.md#4-checkpoints)).

## 3. Prerequisite refactors (outside DiGi.Node)
The survey found that the client engine cannot ship as it is ([06 §7](06%20-%20Script%20Execution%20and%20Packages.md#7-building-system-packages-and-the-hintpath-trap)):

| # | Change | Repository | Why |
|---|---|---|---|
| R1 | Split `DiGi.GIS.WebAPI.Client` (no ASP.NET): route constants plus the `Query.*Async` HTTP helpers | DiGi.GIS.WebAPI | `DiGi.GIS.WebAPI` carries `Microsoft.AspNetCore.App`, Swashbuckle and JwtBearer, which a node does not have |
| R2 | Move `WebAPIBuildingSolarRadiationSolveTask` out of the WPF library `DiGi.GIS.PostgreSQL.UI` into a UI-free library on R1 | DiGi.GIS.PostgreSQL (or a new DiGi.GIS.Solar.WebAPI) | The WPF library needs `Microsoft.WindowsDesktop.App` and the ASP.NET framework |
| R3 | Optional: split the engine base `BuildingSolarRadiationSolveTask` from `DiGi.GIS.PostgreSQL.Solar`'s Npgsql dependency | DiGi.GIS.PostgreSQL | Removes about 3.8 MB (`DiGi.GIS.PostgreSQL` 2.35 MB + Npgsql 1.4 MB) from the closure. Not required: unused types still load lazily |
| R4 | Make the token-renewal loop optional (an `HttpClient` that already authenticates) | wherever R2 lands | The broker owns the job token. The engine's own renewal is unnecessary in a node |
| R5 | Optional: report "tile done" after a tile's writes have been stored, and accept a set of completed tiles to skip | wherever R2 lands | A checkpoint that saves the references re-read on resume. Only if P0 shows the need |

The GIS tray keeps working: `UIWebAPIBuildingSolarRadiationSolveTask` references the moved class.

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
   Compression on the JSON routes is a **pilot prerequisite** to verify (Q8).
2. The server still serialises every model. The pilot shifts the **solve** off the server, not the reads. Measure
   server CPU per building read against per building solved (phase P0 below). If reads dominate, a later
   optimisation is a cached, compressed tile bundle (`gis/buildingmodel/tile?…`), shaped to the solver's access
   pattern.
3. The package itself (≈ 3 MB compressed, once per machine) is irrelevant next to the data.

## 5. Phases
| Phase | Work | Exit criterion |
|---|---|---|
| **P0 — measure today, no new code** | Run the existing client task `UIWebAPIBuildingSolarRadiationSolveTask` from a workstation against `api.digiproject.uk` for one mid-size county part. Record bytes in and out (a proxy log or `HttpClient` handler counters), wall time, workstation CPU, server CPU during the run, whether responses are compressed, the proxy's `client_max_body_size` and `proxy_read_timeout`, and the time to re-read the references of the county part (decides R5) | A table of real figures replacing the §4 estimate |
| P1 — refactors | R1, R2, R4 (and R3 if cheap) | GIS tray unchanged in behaviour; facts green |
| P2 — package | `DiGi.Node.Packages.Solar`, publish, closure check, sign, upload | The package passes the closure check, and the canary node runs it |
| P3 — end to end | Run from Settings → Nodes on one machine, cancel mid-run, re-run with `skipExisting`, compare results with a server run on the same county | Results match within the solver's tolerance (bound a percentile, not the maximum). Cancellation ≤ 15 s. Progress visible in both UIs |
| P4 — fan-out | "Split by county part" on the run form: one job per part, spread across available machines | Two machines finish one region in about half the time |

## 6. Acceptance criteria (pilot done)
- A user installs DiGi Node from Settings → Nodes, pairs it, and sees it green within 15 s.
- They run "Solar radiation" for a county part on that machine from Settings → Nodes, see live progress in the browser and the
  tray, and cancel it from either side.
- Results land in `building_solar_radiation` with `user_email` set to the owner and match a server run.
- Deleting the machine stops a running job within 5 s and the machine disappears from the list.
- An update published during the pilot is offered in the tray, applied with one click, and the machine reappears with
  the new version.
- **Power off:** the machine is switched off mid-run (a VM turned off). Back within 5 minutes, the job resumes on it;
  back after 15 minutes, the job continues on a second machine. The stored results match a clean run
  ([16 §10](16%20-%20Interruptions%20and%20Slow%20Networks.md#10-facts-and-gate-checks)).
- **Slow network:** the job completes over a 1 Mbit/s link with 500 ms round trip and 5 % loss, and over a 1-minute
  and a 15-minute cable pull, without a lost lease while renewals were only delayed.
- **Shared machine:** a second account, invited and accepted, with shared jobs allowed in the tray, runs the pilot on
  the owner's machine; the results carry the member's `user_email`; the owner sees the job without its input or result;
  removing the member stops its running job.
