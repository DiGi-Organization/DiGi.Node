# 18 — Workflows and Artifacts

**Owner decision (Q3, 2026-12-17):** the unit of work on a node is a **step**, a pure function from DiGi objects to DiGi
objects. Steps exchange **artifacts** (content-addressed data), the server runs **workflows** (small graphs of steps),
native programs ship as **tool packages**, and only **server steps** read or write DiGi data. This replaces the
stage-0 assumption that a package fetches its own data over HTTP and writes its results back
([06 §3.1](06%20-%20Script%20Execution%20and%20Packages.md#31-the-broker)), which stays as an escape hatch (§3.3).
Decisions D27–D30 in [13](13%20-%20Decisions%20and%20Open%20Questions.md).

## 1. Why
The stage-0 pilot design ran one program per job: read buildings from the GIS Web API, solve, write results back. Three
problems followed:

1. **Every engine needs a client for every API it touches.** The survey for Q3 found that the GIS client helpers depend
   on the server controllers (`CreateHttpClient<Building2DController>(nameof(...))`, routes read from attributes by
   reflection), and that `DiGi.WebAPI` itself carries `Microsoft.AspNetCore.App`. Splitting clients repository by
   repository is work that grows with every new workflow.
2. **It does not compose.** A workflow such as "50 variants of one `BuildingModel`, simulated in EnergyPlus on
   different machines, then compared" has no place to fan out, no place to collect results and no way to reuse a
   finished simulation.
3. **Nodes write shared data.** A job that writes through the broker needs write capabilities on shared tables (T8, Q6).

DiGi's engines already work on data, not on HTTP:
- DiGi.Analytical: 7 projects, all `netstandard2.0`, no ASP.NET, no WPF. `BuildingModel` derives from
  `SerializableObject` (`DiGi.Analytical.Building/Classes/BuildingModel.cs`).
- DiGi.EnergyPlus (`net10.0`, no ASP.NET): `Convert.ToEnergyPlus_String(BuildingModel, EPWFile, …)` writes the IDF,
  `Modify.RunAsync(text, path_EPW, path_Executable, directory, cancellationToken)` runs the native `energyplus.exe`
  26.2 (path as a parameter, 10-minute inactivity timeout), and `Convert.ToDiGi_EnergyPlusResult(directory)` returns an
  `EnergyPlusResult : SerializableResult`.
- DiGi.Core serializes any `ISerializableObject` (`Convert.ToSystem_String`, `Convert.ToDiGi<T>`).

So a step only has to receive objects and return objects. Everything that touches the network or the database moves
to the server.

## 2. The model
```
            ┌──────────── server (DiGi.Node.WebAPI) ─────────────┐
 user ──▶   │ workflow ──▶ source step ──▶ artifacts ──▶ jobs    │ ──▶ claim ──▶ node: step in the sandbox
            │              (reads DiGi data)        ▲            │                 (artifacts in, artifacts out)
            │ sink step ◀── artifacts ◀─────────────┘ ◀──────────│ ◀── upload ◀──┘
            │ (validates, writes DiGi data)                      │
            └────────────────────────────────────────────────────┘
```

| Concept | What it is | Where it runs |
|---|---|---|
| **Step** | A signed package whose entry point implements `INodeStep`: typed inputs → typed outputs, no network | Node, in the AppContainer ([06 §3](06%20-%20Script%20Execution%20and%20Packages.md#3-the-worker-process)) |
| **Artifact** | Immutable data addressed by SHA-256: a serialized DiGi object or a file | Stored on the server; cached on nodes |
| **Workflow** | A JSON graph of steps with `map` and `reduce` | Expanded and scheduled by the server |
| **Tool package** | A signed set of native files (for example `energyplus@26.2`) that a step declares | Cached on nodes, read and execute only |
| **Server step** | Built-in code in `DiGi.Node.WebAPI` that reads (source) or validates and writes (sink) DiGi data | Server, never on a node |

## 3. Steps
### 3.1 The step API
`DiGi.Node.Runtime` (`netstandard2.0`, BCL only, [03](03%20-%20Architecture.md)) gains (built, DiGi-Organization/DiGi.Node#10):

| Member | Meaning |
|---|---|
| `INodeStep.ExecuteAsync(INodeStepContext context)` → `NodeStepResult` | The entry point. `NodeStepResult` is a plain class of the runtime with `Succeeded(summaryJson)` and `Failed(message)` (D156). When it says succeeded, the tray compares the outputs with the manifest: a missing output, or a number that breaks its `count`, makes the job `Failed` with `OutputMismatch`. Outputs of a failed step are not uploaded |
| `INodeStepContext.Inputs` | Named inputs (`INodeStepInput`): each a list of artifact handles (`INodeStepArtifact`) with `ExpectedCount` and `ActualCount` (§5.2). A handle opens the stream of a file, or reads objects through the step's type allowlist (§4.4); an artifact of objects gives no stream, so the allowlist has no way around it |
| `INodeStepContext.ParametersJson` | The step's parameters, validated against the manifest's JSON Schema |
| `INodeStepContext.AddOutputAsync(string name, object value, CancellationToken)` and `AddOutputFileAsync(string name, string path, CancellationToken)` | Outputs, only under names the manifest declares; any other name throws, and so does a second object under a name with `count: "one"`. The value must be an `ISerializableObject` of the package's own DiGi.Core; the runtime references nothing, so the worker checks it and not the compiler (D156) |
| `INodeStepContext.ToolDirectory(string toolName)` | The read-only folder of a declared tool package (§6) |
| `INodeStepContext.ScratchDirectory`, `Report`, `Log`, `CancellationToken`, `CheckpointJson`/`SaveCheckpointAsync` | As in `INodeJobContext` ([06 §3](06%20-%20Script%20Execution%20and%20Packages.md#3-the-worker-process)). A step's checkpoint must be complete in itself ([16 §4](16%20-%20Interruptions%20and%20Slow%20Networks.md#4-checkpoints)) |

There is no `HttpClient` on `INodeStepContext`: a step has no network at all, not even through the broker.

### 3.2 Manifest additions
The file uses the format of [06 §2](06%20-%20Script%20Execution%20and%20Packages.md#2-the-package) (PascalCase, enums as numbers); the sample below shows the design names.
`Inputs` and `Outputs` are lists of `PackagePort` with a `Name`, and `Tools` and `TypeNames` are lists of texts. All four are left out when a package has none, so the packages signed before them still verify.

```json
{
  "name": "digi.energyplus.simulate", "version": "1.0.0", "trust": 1, "kind": "step",
  "entryPoint": { "assembly": "DiGi.Node.Packages.EnergyPlus.dll", "type": "DiGi.Node.Packages.EnergyPlus.Classes.SimulateStep" },
  "inputs":  { "model": { "types": ["DiGi.Analytical.Building.Classes.BuildingModel"], "count": "one" },
               "weather": { "types": ["DiGi.EPW.Classes.EPWFile"], "count": "one" } },
  "outputs": { "result": { "types": ["DiGi.EnergyPlus.Classes.EnergyPlusResult"], "count": "one" } },
  "tools": ["energyplus@26.2"],
  "typeNames": ["DiGi.Analytical.Building.Classes.BuildingModel", "DiGi.Core.Relation.Classes.RelationListCluster`1", "System.Double", "..."],
  "resources": { "threads": { "min": 1, "preferred": 1 }, "processes": 8 },
  "execution": { "idempotent": true, "deterministic": true, "maxAttempts": 5, "checkpoints": false },
  "requirements": { "minimum": { "logicalProcessors": 1, "memoryMiB": 2048, "freeDiskGiB": 1 } },
  "limits": { "wallClockMinutes": 60, "memoryMiB": 4096, "outputMiB": 16 }
}
```
- `kind`: `step` (this document), `task` (the broker-based `INodeTask` of [06](06%20-%20Script%20Execution%20and%20Packages.md), §3.3), `library`, `tool`.
- `inputs` and `outputs` name the artifacts and the **full type names allowed** in each (§4.4). `count` is `one` (exactly one) or `many` (any number,
  zero included). A port for files says `"kind": "File"` with the allowed `mediaTypes` instead of `types`.
- `typeNames` (a step only) lists every serializable type of the package's assemblies: the types that may stand **inside** an element of an output (§4.4, D157). Full
  names without an assembly, a generic type as its definition, each once. The packaging step writes the list with `Query.SerializableTypeNames`, so the signature
  covers it and the server never has to load a file of the package. Without the list only the output types themselves may stand inside.
- `limits.outputMiB` (required for a step) is the most all outputs of one job may take together, compressed. The server reserves quota with it
  (§4.3) and refuses the part that exceeds it: the job ends `Failed` with `OutputLimitExceeded`.
- `deterministic: true` allows memoisation (§5.4). A step that reads the clock, uses randomness without a seed from its
  parameters, or whose result depends on thread scheduling, declares `false`.
- A step is idempotent by construction: it writes nothing outside its scratch folder and its declared outputs. The
  server sets `idempotent: true` for every `kind: step`, so an interrupted step may run again on any machine
  ([16 §5](16%20-%20Interruptions%20and%20Slow%20Networks.md#5-which-jobs-may-run-again)).

### 3.3 The broker-based task stays as an escape hatch
`kind: task` packages keep `INodeJobContext.HttpClient` and the broker with its route allowlist
([06 §3.1](06%20-%20Script%20Execution%20and%20Packages.md#31-the-broker)). They are for work that cannot be a pure function:
live queries whose shape depends on intermediate results, or long interactive tools. They need capabilities and job tokens
on the target routes, and they **read only**: no write capability on shared tables exists for them (Q6, D38). **A task is not a workflow member in stage 1:**
it produces no artifacts that a step could bind, so the artifact and write rules of §4 and §7 have no bypass. No planned
workflow needs one; the pilot does not. The broker is therefore not built until the first such package exists (D5).

## 4. Artifacts
### 4.1 Identity and format
- **Id:** SHA-256 over the kind and the **uncompressed** content: the bytes `digi-object\n` or `digi-file\n`, then the content. The same content is one
  artifact, whoever produced it and however it was compressed, so memoisation (§5.4) does not depend on a gzip version or level. The kind is part of the
  id, so a file and an object with the same bytes are two artifacts, and neither can change what the other is. A separate `stored_sha256` covers the
  compressed blob and serves as its `ETag`.
- **Object artifacts:** a JSON array of `ISerializableObject`s (`Convert.ToSystem_String`), UTF-8 without BOM, gzip.
  The row stores the element type names and the count, read on upload (§4.4), so the server can check a binding
  without opening the blob.
- **File artifacts:** any bytes (an EPW, an IDF, a CSV), stored gzip, with a media type and a file name. Both belong to the account's reference (§10),
  not to the shared blob, so no account sees how another one named the same file.
- **A file name is a label, never a path.** The server accepts 1–255 characters without `/`, `\`, `:`, control characters, a trailing dot or space, or a
  Windows device name, and refuses others with 400. It is never used to write: the tray puts the content at
  `inputs\<number of the input>\<index>` plus an extension of at most 8 letters or digits, inside the job folder, and `SingleFileAsync` gives that path. The
  number is the place of the input in the manifest, because two names may differ by their case only or be a device name of Windows. Input and output names come from the manifest
  (`[a-z][a-zA-Z0-9]*`).
- **Limits** (constants of `DiGi.Node`, the same on the server and the node): 256 MiB per artifact compressed, 1 GiB decompressed, 1,000,000 elements
  per object artifact. How an upload is held to them: §4.2.

### 4.2 Storage and transfer
- Blobs live on the API server's disk under a content-addressed folder (`artifacts/<aa>/<sha256>.gz`), with a row per
  artifact in `node.artifact` (§10). The folder is the key `ArtifactsDirectory` in `Node.json`, relative to the folder of the extension or absolute.
  Without it the server takes and gives no artifact: 503 `ArtifactsUnavailable`.
- Download and upload use the **data channel** with `Range` resume and stall timeouts, exactly like package files
  ([16 §8.4](16%20-%20Interruptions%20and%20Slow%20Networks.md#84-packages-on-a-slow-link)). Blobs are already gzip, so
  no response compression is needed for them.
- **Uploads go in parts of at most 64 MiB** (`PUT …/parts/{n}`, then a commit that checks the whole hash), because
  Cloudflare's Free plan refuses any request body above 100 MB with its own 413 ([16 §8.7](16%20-%20Interruptions%20and%20Slow%20Networks.md#87-the-proxies-cloudflare-free-plan-and-nginx)). A part that fails
  is sent again; parts already stored are kept.
- **Every part is one complete gzip stream of its own** (a gzip file may consist of several, RFC 1952 §2.2), so the server can unpack each part alone, in any order.
  A part that is cut off, or followed by other bytes, is refused with 400: the size in its last 4 bytes must be the unpacked size, because .NET reads such a stream without an error.
  While it receives a part it unpacks it as a stream through one small buffer (64 KiB), counts the bytes and keeps none of them. It aborts and deletes the part when it passes 64 MiB
  compressed, or when all parts of the upload together pass the limits of §4.1. **A gzip bomb therefore never reaches a worker, and on the server's disk
  it takes at most its compressed size.** The commit reads the parts once more in order, checks the id and the types (§4.4), and only then makes the
  artifact visible.
- **The commit of a user is work of the server step queue** (`server.upload`, §7), because it unpacks up to 1 GiB: the route waits up to 60 seconds for its turn and its answer, then says
  202 with `Retry-After`. The check goes on without the caller, and the same commit asked again gives the answer; one that nobody fetched is kept for 10 minutes. The outputs of jobs are checked at once.
- **Unfinished uploads** (`node.artifact_upload`, §10) count against the account's quota, at most 2 GiB and 20 uploads per account, and are deleted
  24 hours after their last part. A refused commit (wrong hash, forbidden type) deletes its upload at once. The row of a committed output stays until its job ends, so the
  `complete` can check the outputs by name; its folder is deleted at the commit.
- Nodes cache downloaded artifacts by hash in `%LOCALAPPDATA%\DiGi.Node.Data\artifacts\`, with an LRU size cap (a local
  setting, `ArtifactCacheGiB`, default 5 GB, which is a part of the 50 GB that `MaxDataDiskGiB` allows for all caches and job folders together, [08 §5](08%20-%20Tray%20Application.md#5-local-settings)). Fifty variants that share one EPW download it once per machine.
- **No node-to-node transfer:** every artifact passes through the server. Nodes sit behind NAT, and a direct link would
  expose one user's data and address to another user's machine.

### 4.3 Ownership, access and retention
- **Blobs are shared, access is not.** The same bytes are stored once, but an account can use an artifact only through
  its own reference row (`node.artifact_ref`, §10), created when that account uploads it or one of its jobs or server
  steps produces it. A workflow may bind only hashes the submitting account holds a reference for; any other hash is
  refused as unknown (404, never 403), so a hash learned elsewhere opens nothing.
- **No existence oracle:** an upload of bytes the server already holds is still received and hashed in full before the
  reference is created, so an upload never reveals that another account stored the same data.
- A job token may download only the job's input artifacts and upload only its declared outputs, and only while its claim
  is alive ([04 §4.2](04%20-%20Node%20Protocol.md#42-the-job-token)). The tray uploads the outputs with a delivery
  token, during the lease and after it (D158, [16 §6.1](16%20-%20Interruptions%20and%20Slow%20Networks.md#61-local-journal-and-outbox)).
- Shared nodes: a member's artifacts reach the owner's disk while the job runs; the job folder is deleted afterwards and
  the cache keeps only hashes the owner's own jobs may use again. T24 in [07](07%20-%20Security.md) already accepts
  that the owner of the machine can read a running member's data.
- **Retention** (settings, [24 §2.3](24%20-%20Settings.md#23-how-long-data-is-kept); per reference): intermediate artifacts 7 days after their workflow reaches any
  terminal state (finished, failed or cancelled); final outputs and files the user uploads 90 days (a file uploaded again keeps the later date, and an intermediate one that its user uploads becomes an upload); a user can pin an output, and the record of its job or workflow then stays
  as long as the pin ([05 §5](05%20-%20Database.md#5-retention), D95). A blob is deleted when
  its last reference expires.
- **As built:** the reference keeps the time it was released (`released_at`), and the sweep counts the period from there, so a changed period also counts for what is stored already. It
  deletes nothing of an account whose settings cannot be read. The file goes first and its row after it, under the same lock a commit of the same content takes; a file that cannot be deleted keeps its row for the
  next run. Once a day the sweep also deletes files in the artifact folder that have no row.
- **Quota** per account, default 20 GB (a setting, [24 §2.2](24%20-%20Settings.md#22-storage-and-server-load)), counted over the account's references (each hash once, pinned ones included).
  Sizes are compressed. At submission the server reserves an upper bound (fan-out × the step's `limits.outputMiB`, kept in
  `node.workflow.reserved_bytes` and released when the workflow ends) and refuses a workflow that cannot fit. A fan-out that is known only
  after an earlier step is reserved when the step expands (§5.3), and the workflow fails there with `QuotaExceeded` if it does not fit; an upload that would still exceed the quota fails its job with `QuotaExceeded`.
  The step that makes the tiles asks first whether the jobs over them would fit, so a run that is too large fails before a tile is built. At most 5 workflows
  per account run at a time (a setting).

### 4.4 Types are an allowlist
An object artifact carries `_type` names from the network: unsafe deserialization (T9) if the reader trusts them.
1. On **upload** the server streams the JSON and refuses the artifact unless each top-level element's `_type` is in the
   producing step's declared output types, and every nested `_type` is a type name the producer's closure declares. The scan reads `_type` as
   **text**: the server never resolves a type from it and **never constructs an object** to check an upload. An element without a `_type`, or an object with two, is
   refused. The `_type` may stand at any place of its object, because DiGi.Core writes it behind the fields of some base classes.
   A **generic type** is allowed when its definition and every argument are, at any depth. The names inside come from `typeNames` of the manifest (§3.2, D157). A server step declares its types in §7, as a package does in its manifest. `server.upload` has no producer to
   trust, so it accepts only the fixed list in its row (`BuildingModel`, `EPWFile`, and files as `text/csv`, `text/plain` or `application/json`); the types inside them are a
   file in the server's release (`Resources/ServerUploadTypeNames.txt`), and a fact compares it with the assemblies.
2. On **load**, the tray makes the same check of the text before the worker gets the file (D159): a top-level element must be one of
   the consuming step's declared input types, and **every nested `_type`** must be in `typeNames` of its signed manifest, or the job ends
   `PackageRejected` and no object is constructed. The worker (not package code) then deserializes; the runtime holds only the interfaces (D156).
   A step that parses artifact bytes itself is refused by the package analysis. A **server step** that reads an artifact (a sink) follows the same
   rule with its own declared input types and the assemblies of the server release.
3. A binding in a workflow is valid only if the producer's output types are a subset of the consumer's input types; the
   server checks this when the workflow is submitted.

### 4.5 Versions are a contract
An artifact written by a step built on `DiGi.Analytical` 0.8.8 may be read by a step built on 0.8.12. DiGi.Core's JSON
serialization already reads older payloads where the type keeps its name and fields. A renamed type or field is a
**breaking change for stored artifacts**, and the library's release notes must say so. The server refuses a binding
whose types it cannot resolve in the consumer's declared list, so a break shows at submission, not on a node.

### 4.6 Limits for the whole server (D88)
The artifacts lie on the machine that also runs the production PostgreSQL. A full disk there would stop the whole platform, so besides the
quota per account (§4.3) there are limits for all accounts together. They are settings of the Superuser ([24 §2.2](24%20-%20Settings.md#22-storage-and-server-load)):

| Limit | Default |
|---|---|
| All stored artifacts and unfinished uploads together | 100 GB |
| The **floor**: free space on the disk of the artifact folder | 50 GB or 10 % of the disk, whichever is larger |

| State | What the server does |
|---|---|
| Over the total, or below the floor | Refuses new workflows and `server.upload` with 503 `StorageFull`, and runs the retention sweep at once. Workflows that already run go on |
| Below half the floor | Also refuses job outputs with 503 `StorageFull` and `Retry-After`, starts no server step, and hands out no job of `kind: step`. The machines keep finished outputs and deliver them later ([16 §6.1](16%20-%20Interruptions%20and%20Slow%20Networks.md#61-local-journal-and-outbox)) |

- **Nothing is deleted before its time:** the retention periods of §4.3 hold when space is short, too.
- The server measures the free space at every submission and every uploaded part, and in `NodeSweepService`.
- The artifact folder is a configuration key (§4.2), so it can move to a disk of its own without a change in the design. Do so if P0 shows the need.
- The deployment checks that the limits fit the server's real disk; its size is not recorded here.

## 5. Workflows
### 5.1 Definition
A workflow is a `NodeWorkflow : SerializableObject`, submitted from the web page, the Assistant (stage 3) or a
`node.run` token (D61, D115), the last two under the rules and limits of [19 §4](19%20-%20AI%20Permissions.md#4-rules). Stage 1 offers only **system workflows**: definitions signed with the release key and listed on
the Nodes tab; users choose one and fill in its parameters. User-composed workflows come with stage 2.

```json
{
  "name": "energyplus.variants", "version": "1.0.0",
  "parameters": { "modelArtifact": "sha256:…", "weatherArtifact": "sha256:…", "variantCount": 50 },
  "steps": [
    { "id": "variants", "package": "digi.analytical.variants@1.0.0",
      "inputs": { "model": "$params.modelArtifact" }, "parameters": { "count": "$params.variantCount" } },
    { "id": "simulate", "package": "digi.energyplus.simulate@1.0.0",
      "map": { "over": "variants.models", "batchSize": 1 },
      "inputs": { "model": "$item", "weather": "$params.weatherArtifact" } },
    { "id": "compare", "package": "digi.energyplus.compare@1.0.0",
      "inputs": { "results": "simulate.result[*]" } }
  ],
  "failurePolicy": { "simulate": { "maxFailed": 5 } }
}
```

In the code (`NodeWorkflow`) the definition holds the JSON Schema of the parameters and not their values, because it is signed once and the values come with each
request (§5.6). `inputs` and `failurePolicy` are lists whose entries carry the name or the step id. `Query.NodeWorkflowErrors` checks a definition; what is bound to
a parameter is known only at the start, so its type is checked there. A parameter that names artifacts holds one id as a text, or several as a list; the prefix `sha256:` may be left out.
A text `$params.name` anywhere in the `parameters` of a step becomes the value as it was written. When that value was not given, the member is left out, and the schema of the package decides whether it may be missing.

The definitions lie in the folder `WorkflowsDirectory` of `Node.json` (relative to the folder of the extension, or absolute), one `NodeSignedContent` per `*.json`, signed for the purpose `digi-node-workflow`.
A file that is damaged, signed by another key or for another purpose, or repeats a name and version is logged and left out, and so is a definition whose packages are unknown or do not fit together. Without the folder
no workflow is offered. The definitions before they are signed lie in `files/workflows` of this repository, and `Scripts/SignNodeWorkflow.ps1` signs one with a release key
([Scripts](../Scripts/README.md#sign-a-system-workflow)). The first is the solar system workflow (§9).

### 5.2 Map and reduce
- **`map`** fans a step out over the elements of a collection artifact: one job per `batchSize` elements.
- **Map elements are artifacts.** When the server expands a map, it splits the collection into one artifact per
  element (content-addressed), and a job's input is the ordered list of its batch's element hashes, so it downloads only its own elements. There is no batch
  artifact, so a different `batchSize` never changes what a memoised element is (§5.4).
- **How a collection is split:** the server streams it and writes each element exactly as it stands in the text, inside a list of its own, so the id of an element (§4.1) follows from its bytes alone.
  The files are written to a folder `split-…` below the uploads first; the sweep deletes one that a crash left after a day. A collection whose file is gone or damaged ends the workflow with `ArtifactMissing`.
- **An empty map** fails the workflow (`EmptyCollection`), unless the step declares `allowEmpty: true` (then its reduce receives an empty list).
- **Reduce** is any step whose input binds `step.output[*]`: it becomes ready when every mapped job is in a terminal
  state. Its input carries `ExpectedCount` and `ActualCount`, and the results page shows both, so a reduce over fewer
  elements is never silent.
- **Stage 1 has no loops and no conditions.** The graph is static and acyclic, checked at submission (§9).
- **Later (D132):** `repeat`, a block that the server unrolls at most a fixed number of times, for a search in rounds ([25 §8](25%20-%20Runs%20and%20Results.md#8-design-explorer-d132)). The graph stays without circles.

### 5.3 Expansion and scheduling
- The server stores the workflow in `node.workflow` and one row per step in `node.workflow_step`. A step becomes ready
  when all its input artifacts exist (a reduce: when every mapped job is terminal, §5.2); the server then creates its jobs in `node.job` (with `workflow_id` and `step_id`)
  in the same transaction that records the input, together with the events. The user is told about the workflow as a whole, not about each of its jobs ([17 §3.5](17%20-%20User%20Information%20and%20Notifications.md#35-workflows), D25).
- From then on a job is an ordinary job: claim, lease, renewal, `Interrupted`, resume, checkpoints and the outbox all
  apply unchanged ([04](04%20-%20Node%20Protocol.md), [16](16%20-%20Interruptions%20and%20Slow%20Networks.md)). Its
  `inputJson` is a `NodeStepRequest`: `ParametersJson`, and for each input its `Name`, `Kind`, `ExpectedCount`, `ActualCount` (both count elements) and `Sha256s`, for files also `FileNames` and `MediaTypes`.
  The server knows the outputs from the commits of the claim (§4.2), so the completion does not repeat them. When a declared output is missing, or a `count: "one"` output came twice, the job ends `Failed` with `OutputMismatch`.
- **What moves a workflow forward:** its start and the end of each of its jobs signal a background service, which expands every step that is ready. A signal can be lost with the process, so the timer of `NodeSweepService` visits
  all running workflows too. Every step forward holds a lock on the row of the workflow, so doing it twice changes nothing.
- **Limits (D87, [04 §8](04%20-%20Node%20Protocol.md#8-limits-enforced-in-code-not-by-prompt)).** A workflow counts as **one** job in the limits of its account and of an AI model; the jobs it
  creates do not count. Its own limits are 5 running workflows per account and **2,000 jobs per mapped step**, both
  settings ([24 §2](24%20-%20Settings.md#2-for-the-superuser)); the second default is set again from the P0 figures. When the number follows from the parameters, a larger workflow is refused
  at submission. When it is known only after an earlier step (the tiles of a county part), the server checks it as it expands
  the step: it creates none of the jobs, and the workflow fails with `FanOutLimitExceeded`. Both messages give the number, the
  limit and what helps: a larger `batchSize` or fewer elements.
- **Order:** within one account, single jobs are claimed before the jobs of a workflow ([05 §4](05%20-%20Database.md#4-claim-sql-shape)).
- Each mapped job picks its own machine by the usual target rule and fit ([04 §3.1](04%20-%20Node%20Protocol.md#31-machine-specification)),
  so 50 variants spread over every machine the user can use. A step with one job gives the best-ranked free machine a 3 s
  head start; a `map` step with several does not ([04 §3.4](04%20-%20Node%20Protocol.md#34-head-start-for-the-best-ranked-machine-d57)). A machine runs as many of them at once as its budget
  fits ([06 §3.2](06%20-%20Script%20Execution%20and%20Packages.md#32-machine-budget-and-concurrent-jobs)): single-threaded EnergyPlus runs reserve one thread each, so a 24-thread budget takes up to 24.

### 5.4 Memoisation
For a step whose manifest says `deterministic: true`, the server computes
`memoKey = SHA-256(package hash, tool hashes, canonical parameters, input artifact hashes in input-name order)`.
If a finished job with the same `memoKey` exists for the same account and its outputs are still stored, the server
reuses its outputs instead of creating a job, and the job list shows "Reused from <date>". The lookup and the renewal of
the reused outputs' `expires_at` happen in one transaction, so the retention sweep cannot delete them in between. "Still stored" includes the files: a result whose file is gone from the disk is computed again.
**A rejected result is not reused:** when the server's check ended a run with `ResultMismatch`, nothing that run had is taken over again, neither from its own jobs nor from an earlier run
its copies came from. This also holds for its other machines, because only a sample of each was checked. What is computed after the rejection is a new result.
The reused result is a job row that ended at once, with `reused_at` set to the time the result was first made.
Numbers in the parameters count as they are written (`1` and `1.0` give two keys), so a difference in writing costs a run and never gives a wrong result.
Memoisation never crosses accounts: a cache hit would tell one user what another user computed. The key needs no
separate library or serializer version: the package hash covers the step's closure and its declared types.

### 5.5 Failure, cancellation and results
- **Failure policy** per mapped step: `maxFailed`, a whole number of elements (default 0), or `maxFailedPercent` (D101), a share of them, rounded down but
  at least one; a step sets one of the two. A job that failed is not tried again: `maxAttempts` counts only the claims of a job whose machine was lost ([16 §5](16%20-%20Interruptions%20and%20Slow%20Networks.md#5-which-jobs-may-run-again)). The exception is a job that hit its own memory limit: it runs once more with the signed upper limit, if there is one ([25 §2](25%20-%20Runs%20and%20Results.md#2-run-again-with-more-memory-d126), D126).
  - **Within the limit** the next step gets the good elements, and the workflow ends as finished with a warning that counts the failed ones.
  - **Beyond it** the cause is probably general, so the workflow fails at once, its waiting jobs are cancelled and no sink runs. The results that are
    already there become final outputs of the workflow (90 days), so finished work is not lost.
  - The details list the failed elements with their reason in plain words (for a tile also its buildings), at most 200 per step. Real failures come before the jobs that were cancelled because of them.
- **Run the missing ones again** starts a new run of the same workflow. A source with the selection `Missing` leaves out what is stored, and memoisation (§5.4) reuses what is
  not stored but finished.
- **Deadline:** every workflow has a wall-clock limit (default 7 days, a setting). At the deadline the server
  cancels its queued and running jobs and the workflow fails with `DeadlineExceeded`, so no workflow holds jobs, leases or
  quota forever.
- **Cancel** of a workflow cancels its queued and running jobs and creates no new ones. **A stop of the operator** cancels the whole workflow with `StoppedByOperator` when it stopped one of its jobs, when the workflow still
  needs the stopped script, or when its account was disconnected ([04 §5.1](04%20-%20Node%20Protocol.md#51-stop-now-d93)). That follows in a transaction of its own right after the stop; the timer makes good one that a crash left.
- The **workflow result** is its final step's outputs: downloadable from the job details, shown by the page through a
  result renderer per type (a table for `EnergyPlusResult` comparisons), and readable by the Assistant.

### 5.6 Routes
User-facing, with the rules of [04 §6](04%20-%20Node%20Protocol.md#6-user-facing-routes-session-jwt-some-read-routes-also-accept-a-token) (the caller's own things only, 404 otherwise). **R** and **W** mark the routes that a `node.read` or a `node.run` token may call; the list that counts is [04 §6.1](04%20-%20Node%20Protocol.md#61-what-a-token-may-call):

| Route | Purpose |
|---|---|
| `GET node/user/workflows/definitions` (R) | The system workflows the caller can start, with their parameter schema |
| `POST node/user/workflows` (W) | `{ name, version, parameters, target, nodeId?, requestId }`. Starts one; repeatable by `requestId`, like a job. A model's request that must be asked about is stored as `AwaitingApproval`: no step runs and no job exists before the answer ([19 §5](19%20-%20AI%20Permissions.md#5-asking)) |
| `GET node/user/workflows?state=&take=` (R), `GET node/user/workflows/{id}` (R) | The list, and one workflow with its steps, the counts per step, what a storing step did, and the result: each file with whether it is kept and until when |
| `POST node/user/workflows/{id}/cancel` (W) | Cancels it (§5.5) |
| `POST node/user/workflows/{id}/approve` `{ nodeId?, always }`, `POST node/user/workflows/{id}/deny` (phase 3) | Answers a model's request, like a job's. Session only |
| `POST node/user/artifacts/uploads` | `{ kind, sha256, mediaType?, fileName? }` → `{ uploadId }`. The upload behind `server.upload` |
| `PUT node/user/artifacts/uploads/{uploadId}/parts/{n}`, `POST node/user/artifacts/uploads/{uploadId}/commit` | One part (`application/octet-stream`), then the commit |
| `GET node/user/artifacts/{sha256}` | Download, through the caller's own reference |
| `POST node/user/artifacts/{sha256}/pin` | `{ pinned }` |

Node-facing, with the **job token**: `GET node/jobs/{id}/artifacts/{sha256}` (an input of the job) and `POST node/jobs/{id}/artifacts/uploads` with the same
part and commit routes below it (a declared output, by its name). The upload routes accept a **delivery token** too
([04 §4.2](04%20-%20Node%20Protocol.md#42-the-job-token)); the download does not.

| Answer | When |
|---|---|
| 200 `NodeWorkflowDefinitionsResult`, `NodeWorkflowStateResult` (start, cancel), `NodeWorkflowsResult`, `NodeWorkflowDetailsResult` | Done. A start is answered before the first job exists. Another start with the same `requestId` gives the same workflow |
| 200 `NodeArtifactUploadResult` (start), 204 (part, pin), 200 `NodeArtifactResult` (commit) | Done. A part may be sent again until the commit, and a commit may be repeated with the same answer |
| 202 `NodeArtifactUploadResult` with `Retry-After` (commit of a user) | The check still waits or runs (§4.2). Send the same commit again |
| 200, 206 or 304 (download) | The gzip file (`application/gzip`, `<file name>.gz` or `<sha256>.gz`, always an attachment), with `ETag` = `stored_sha256` and `Range` |
| 400 `InvalidRequest` | A request, a part or a content that breaks a rule; the content also deletes its upload |
| 404 `NotFound` | Not there, or not the caller's: the same answer for both |
| 409 `FanOutLimitExceeded` | More jobs than a mapped step may have (§5.3) |
| 409 `Conflict`, `QuotaExceeded`, `OutputLimitExceeded` | A part is missing or the upload is committed, the `requestId` was used for another request, or the workflow to cancel has ended; the account's quota (§4.3); `limits.outputMiB` of the package (§3.2) |
| 410 `FileMissing` | The row is there but the file is gone from the disk ([05 §1.3](05%20-%20Database.md#13-backup-and-restore-later-prepared-now-d89)). An upload of the same content brings it back |
| 413 `PayloadTooLarge`, 429 `RateLimited` | A size of §4.1 or §4.2; too many unfinished uploads, too many running workflows (§5.3), or more than `steps.maxWaiting` waiting commits (§7) |
| 503 `StorageFull`, `ArtifactsUnavailable` | §4.6; no folder is configured or it does not answer |

The kill switch and the emergency stop close the user routes. The routes of a job stay open, so running jobs can finish.

## 6. Tool packages
A tool package is a signed set of native files that steps declare by name and version.

| Item | Rule |
|---|---|
| Format | A package with `kind: tool`, `trust: 1` (release key only), files under `tool/` with their relative layout, and `entryFiles` (for example `tool/energyplus.exe`) |
| On the node | Files come from the content-addressed cache and are **materialised once** into `%LOCALAPPDATA%\DiGi.Node.Data\tools\<packageHash>\` with the original layout (native programs look for their DLLs next to the executable) |
| Access | The tools folder grants read and execute to the node's package-cache capability SID, which every job profile carries (phase-1 issue 1.8); that capability is the profile's **only** one. Tools are public, release-signed binaries, so another job reading them leaks nothing; what matters is that the folder is never writable from a job |
| In the step | `context.ToolDirectory("energyplus")` returns the folder; the step passes the executable path to the engine (`Modify.RunAsync(…, path_Executable, …)`), so no `*.conf` is read on a node |
| Child processes | Allowed inside the job's Job Object (EnergyPlus starts 6 processes for one run); `ActiveProcessLimit` comes from the manifest's `resources.processes` (default 1; the EnergyPlus step declares 8) |
| Licence | Only tools whose licence allows redistribution become tool packages. EnergyPlus: a BSD-style licence that permits redistribution in binary form, with the licence text shipped alongside and a naming clause (an unchanged copy must be called "EnergyPlus version X", and the name may not be used for promotion). The tool package ships `LICENSE.txt` and is shown as "EnergyPlus version 26.2". A tool installed by the user cannot be sandboxed without administrator rights (ACLs on `Program Files`), so it is out of scope |
| Code inside tool input | A tool that interprets code-bearing input must have that input checked by the step. EnergyPlus ships `python312.dll` and runs `PythonPlugin:*` objects from an IDF: the EnergyPlus step writes the IDF from DiGi objects and refuses any IDF object type outside its allowlist (T30) |
| Size | `energyplus@26.2`: the top-level files plus `PostProcess`, 106 MB raw (of a 922 MB install); downloaded once per machine and version |

## 7. Server steps
Built-in steps run inside `DiGi.Node.WebAPI`, with the server's own access to DiGi data. They are code in a server
release, not packages, because that is where validation and permissions belong. **Each declares its input and output types in code**, as a package does in
its manifest, and the same checks use them (§4.4, the binding check of rule 3 included):

| Step | Kind | Input types | Output types | Does |
|---|---|---|---|---|
| `server.upload` | source | — (bytes from the user) | A fixed list in the server release: `BuildingModel`, `EPWFile`; or a file of the media types `text/csv`, `text/plain`, `application/json` | Turns a file or a DiGi object the user uploads into an artifact. Anything outside the list is refused with 400 |
| `server.gis.buildingtiles` | source | — | `BuildingSolarRadiationTile` (`DiGi.GIS.PostgreSQL.Solar`) | Reads the receiver buildings of a county part with their context radius, by `id` ([Coding - GIS Administrative Data.md](../../DiGi.Maintenance/documentation/AI%20Guidelines/Coding%20-%20GIS%20Administrative%20Data.md)), and writes one artifact per tile |
| `server.gis.epw` | source | — | `EPWFile` | The weather file of the station nearest to the buildings of the county parts, as one artifact shared by every tile |
| `server.gis.storesolarradiation` | sink | The result type of the solar step (issue 2.4) | The same, as a private output | Validates each result (types, building references that belong to the tile, value ranges, solver version), re-solves a random 2 % per machine on the server and compares, then upserts only for an account that may write shared data ([07 §6.1](07%20-%20Security.md#61-who-may-write-shared-data-d99)); any other account's results become a private output (D38, D99, [07 §6](07%20-%20Security.md#6-result-integrity)) |
| `server.result` | sink | Any | The same | Marks outputs as the workflow result (no write to shared data) |

- A sink is the only way anything writes shared data, and it validates every element, spot-checks a 2 % sample on the
  server and writes only for trusted writers (D38). Nodes never hold a write capability on shared tables, the escape
  hatch included (§3.3), which settles T8.
- A source reads only what the submitting account could read through the corresponding GIS route, with the same
  permission checks, and its parameters are bounded (for example at most 50 county parts per workflow, as in
  [11 §2](11%20-%20Pilot%20-%20Solar%20Radiation.md#2-package-design)).
- Server steps run on a bounded background queue in the extension: **one running step on the whole server** (D88), the accounts taking
  turns, at most 20 waiting per account (more is refused with 429), their own timeouts. A step uses at most 25 % (a setting) of the server's logical
  processors, on threads of below-normal priority, because the production database runs on the same machine. A long step therefore makes
  the other account wait, and P0 has measured how long: the stand-in agreed for D88 held one capped county part busy for
  **3 h 00 m** at 25 % against 2 h 01 m unthrottled — **1.49×, not 4×** — while a real source or sink step is a fraction
  of a full solve ([11 §5.2](11%20-%20Pilot%20-%20Solar%20Radiation.md#52-the-time-a-server-step-takes-for-a-county-part-at-25-d88)).
  They stay in the extension: the database server does not become a node (Q11, D41).

**Built (DiGi.Node#10):** the queue with `server.upload` and `server.result`. Each step implements `INodeServerStep` and is registered in the extension.
- **A server step makes no job.** The engine says it is ready, the queue runs it, and its outputs are kept in `node.workflow_step.outputs`. It runs once, so it takes no `map` and is refused with one.
- **`server.upload` is the commit of the upload routes** (§4.2), not a step a workflow can name: a workflow takes the uploaded artifact through its parameters. A definition that names it is not offered.
- **The names `server.*` belong to the server:** publishing a package under one is refused with 400. Its `package_hash` in the database is `<name>@<version>`.
- **The queue is in memory.** After a restart the timer finds a step that was waiting or running and starts it from the beginning, so a step must be repeatable.
- **At most `steps.maxWaiting` per account:** a commit over it gets 429; a workflow's step waits in the database until there is room.
- **It stops within seconds** when its workflow is cancelled or at "Stop now, everything"; after the stop is lifted it starts again. A step that takes longer than its own timeout ends its workflow with `Timeout`.
- **`steps.cpuPercent` is a number of threads,** at least one, of priority `BelowNormal`. It covers work a step starts on its own scheduler (`TaskScheduler.Current`), not threads that a library makes by itself.

**Built (DiGi.Node#15, the two reading steps):** `server.gis.epw` and `server.gis.buildingtiles`.
- **They take the same parameters**, so a workflow gives both the same values: `countyIds` (1–50 county part ids), `radii` (at most 10, each 0–500, default 0, 50 and 100), `selection` (a `BuildingSelection` number, default 1 `Missing`), `includeUnknownAge` (default
  `false`), `buildingCountMax` (per county part), `tileSize` (50–1000, default 250) and `receiverCountMax` (default 400). Anything unknown, of another type or out of range ends the step with
  `ParametersRefused`.
- **One weather station per run.** The solar step takes one weather file, so county parts whose buildings lie nearest to different stations are refused with `ParametersRefused`, never solved with
  the wrong weather. A large county part can have two stations of its own and cannot run until the solar step takes several weather files.
- **Tiles that would exceed `workflows.maxJobsPerStep`** end the step with `FanOutLimitExceeded` before any model is read.
- **Tiles whose jobs would reserve more than the account may store** (`limits.outputMiB` of the step that maps over them, §4.3) end the step with `QuotaExceeded` before a tile is built. The results
  the account has of the same package may be reused, so they are subtracted.
- **What is taken:** with the selection `Missing` a building and radius already stored for the solver version is left out; with `MissingOrChanged` also what was stored from the input of today, which needs the models read
  and compared ([25 §4.3](25%20-%20Runs%20and%20Results.md#43-the-overview-and-the-update)); with `All` nothing. When nothing is left, the output is empty and the `map` ends with
  `EmptyCollection`.
- **The input hash** of each building and radius ([25 §4](25%20-%20Runs%20and%20Results.md#4-only-what-changed-d128)) is in the tile (`InputHashes`). The sink takes it from the server's own artifact,
  never from a node.
- **Permissions:** the GIS routes these steps correspond to are open to everybody, so there is nothing more to check. If one of them is closed, the step needs the same check.
- **The same data gives the same artifacts:** buildings and neighbours are sorted. The reading follows the rules of `BuildingSolarRadiationSolveTask`, and a fact compares hashes and results of the two.
- **GIS data** comes from the converters the extension `gis` registers in the same service. Without it the steps fail with `Crash` and everything else works.

**Built (DiGi.Node#15, the storing step):** `server.gis.storesolarradiation`.
- **It is the only way a workflow writes solar results** to the shared table. It gives its input on as its output, so the results stay with the workflow whatever happens.
- **It trusts only what the server made.** A result is compared with the tile and the weather file that `server.gis.buildingtiles` and `server.gis.epw` produced for its job. A result over
  any other input is refused.
- **Each result is checked on its own:** county part, building of the tile, radius asked for and not stored before, exactly the surfaces the server's model has, facing the same way, possible values, one result per building
  and radius. A refused result is left out, the rest goes on.
- **The sample** of [07 §6](07%20-%20Security.md#6-result-integrity) is drawn after the whole batch arrived, with a cryptographic random generator, and solved by the server from its own tile.
- **A disagreement** stores nothing, marks the machine as disputed with the differences as evidence, and ends the workflow with "Result mismatch". The third mark within 30 days alarms the operator.
- **Another solver version** is neither checked nor disputed: the results are kept private (D102).
- **The switch "May write shared data"** is read before each tile is written (D99). No answer means no.
- **Only the surfaces come from the machine.** The building, the weather, the solver version, the account and the time are the server's; the input hash of the tile is stored with each result (D128).
- **The check runs at normal thread priority,** on at most `steps.cpuPercent` of the processors: the solver uses the default thread pool.
- **What it did is kept with the step** (`NodeServerStepReport`): how many results were stored and refused, and why they stayed private (another solver version, or no right to write shared data). The job details show it.

## 8. Example: EnergyPlus variants
The `simulate` step, sketched (the real signatures of `ToEnergyPlus_String` take more inputs: climate, typology, the
heat demand result and neighbours):

```csharp
namespace DiGi.Node.Packages.EnergyPlus.Classes
{
    public sealed class SimulateStep : INodeStep
    {
        public async Task<NodeStepResult> ExecuteAsync(INodeStepContext context)
        {
            BuildingModel? buildingModel = await context.Inputs["model"].SingleAsync<BuildingModel>(context.CancellationToken);
            string? path_EPW = await context.Inputs["weather"].SingleFileAsync(context.CancellationToken);
            if (buildingModel is null || path_EPW is null)
            {
                return NodeStepResult.Failed("Missing input");
            }

            string directory = Path.Combine(context.ScratchDirectory, "run");
            string path_Executable = Path.Combine(context.ToolDirectory("energyplus"), "energyplus.exe");

            string? idf = DiGi.EnergyPlus.Convert.ToEnergyPlus_String(buildingModel, /* EPW, climate, typology, … */);
            List<string> forbiddenObjectTypes = Query.ForbiddenObjectTypes(idf);   // IDF object allowlist, T30
            if (forbiddenObjectTypes.Count != 0)
            {
                return NodeStepResult.Failed("Forbidden IDF objects: " + string.Join(", ", forbiddenObjectTypes));
            }

            await DiGi.EnergyPlus.Modify.RunAsync(idf, path_EPW, path_Executable, directory, context.CancellationToken);
            EnergyPlusResult? energyPlusResult = DiGi.EnergyPlus.Convert.ToDiGi_EnergyPlusResult(directory);

            await context.AddOutputAsync("result", energyPlusResult, context.CancellationToken);
            return NodeStepResult.Succeeded();
        }
    }
}
```
- The step returns an `EnergyPlusResult`, not the output folder: hourly CSVs and `eplusout.sql` stay in the scratch
  folder, which is deleted with the job (§11, limitation 4).
- The `variants` step (DiGi.Analytical, `netstandard2.0`) and the `compare` step (a reduce over `EnergyPlusResult`s)
  are ordinary steps with no tool.

## 9. Example: the solar pilot as a workflow
```
server.gis.buildingtiles (county part → tile artifacts: receivers + context models)
server.gis.epw           (county part → EPW artifact of its weather station)
  → map "digi.solar.buildingradiation" over tiles, batchSize 1  (node, no network, no tool)
  → server.gis.storesolarradiation                               (validate, upsert)
```
- **Failed tiles (D101):** `maxFailedPercent: 10` for the solar step. With up to 10 % failed tiles the good ones are checked and stored ("116 of 118 tiles, 2 failed,
  340 buildings missing"); with more, nothing is written to the shared table. A **disagreement** in the spot check is no failure: it still rejects the whole batch (D38).
- The node package wraps the solar compute (buildings, context and EPW in, radiation results out), separated from the
  HTTP calls of `WebAPIBuildingSolarRadiationSolveTask` (refactor R2 in [11 §3](11%20-%20Pilot%20-%20Solar%20Radiation.md#3-prerequisite-refactors-outside-diginode)).
- The data volumes of [11 §4](11%20-%20Pilot%20-%20Solar%20Radiation.md#4-data-volumes) are unchanged: a tile still
  carries its context (≈ 3.2× the receivers). They now flow as gzip artifacts, so response compression (Q8) matters
  less for the pilot, though it still matters for every other client.
- "Split by county part" (P4) is the map itself.
- **The definition** is `files/workflows/solar.buildingradiation.json` (`solar.buildingradiation` 1.0.0, DiGi.Node#15). It takes the county parts (`countyIds`), the context radii (`radii`, 0, 50 and 100 m), `selection` with `includeUnknownAge` and, for a short trial run,
  `buildingCountMax`; the two reading steps and the solver get the same values, except the two about the selection, which the solver does not know. It names `digi.solar.buildingradiation` **0.1.0**, so another version of that package needs another version of the workflow, signed again. The server
  offers it once the signed file is in `WorkflowsDirectory`, `ReleaseKeys` of `NodeAdmin.json` holds the key, and that package is published.

## 10. Database
Tables in schema `node` ([05](05%20-%20Database.md)), built in `DiGi.Node.PostgreSQL` (DiGi-Organization/DiGi.Node#10); every enum starts with `Undefined = 0` (D16).

| Table | Key columns |
|---|---|
| `node.artifact` | `sha256` (PK, the id of §4.1), `kind` (`Undefined = 0`, `Object = 1`, `File = 2`), `type_names text[]`, `element_count`, `stored_sha256`, `stored_bytes`, `content_bytes`, `created_at` (the blob; no owner) |
| `node.artifact_upload` | `id uuid` (PK), `user_id`, `job_id NULL`, `claim_id NULL`, `output_name NULL`, `kind`, `sha256` (as promised), `media_type NULL`, `file_name NULL` (for the reference the commit makes), `parts jsonb` (number, size, unpacked size, hash), `updated_at`, `committed_at NULL` (§4.2); indexes `(user_id)` and `(updated_at)` |
| `node.artifact_ref` | `owner_user_id` (no FK; the reconciliation sweep expires a deleted account's references, [05 §1.2](05%20-%20Database.md#12-deleted-accounts-the-reconciliation-sweep)) + `sha256` (PK together), `media_type NULL`, `file_name NULL`, `workflow_id NULL`, `role` (`NodeArtifactRole`: `Input = 1`, `Intermediate = 2`, `Output = 3`), `released_at NULL` (from when its time counts, §4.3), `expires_at NULL`, `pinned` |
| `node.workflow` | `id`, `owner_user_id` (with the e-mail copy), `request_id NULL` (unique per owner), `definition_hash`, `definition jsonb`, `parameters jsonb NULL` (the values of this run; the definition holds only their schema, §5.1), `target` and `node_id NULL` (as in `node.job`; the jobs of a later step need them), `status` (`NodeWorkflowStatus`: `Running = 3`, `AwaitingApproval = 6` for a model's request, D115, `Succeeded = 10`, `Failed = 11`, `Canceled = 12`), `reason` (`NodeJobReason`, why it ended), `reserved_bytes`, `input_artifacts text[]` (what the parameters name, so it stays while the workflow runs), `created_by`, `access_token_id`, `permission`, `allowed_node_ids` (all four as in `node.job`), `created_at`, `finished_at`, `stuck_since NULL` ([17 §3.5](17%20-%20User%20Information%20and%20Notifications.md#35-workflows)), `trial boolean` and `estimate jsonb NULL` ([25 §3](25%20-%20Runs%20and%20Results.md#3-estimate-and-trial-run-d127), D127) |
| `node.workflow_step` | `workflow_id` + `step_id` (PK together; a step goes with its workflow), `package_hash NULL` (a server step: `<name>@<version>`), `outputs jsonb NULL` (what a server step gave, by the name of the output), `status` (`NodeWorkflowStepStatus`: `Waiting = 1`, `Running = 3`, `Succeeded = 10`, `Failed = 11`, `Canceled = 12`), `memo_key NULL`, `failed_count`, `total_count NULL` (unknown before the step expands) |
| `node.job` (changed) | adds `workflow_id NULL`, `step_id NULL`, `memo_key NULL`, `input_artifacts text[]`, `output_artifacts text[]`, `outputs jsonb` (the hashes by the name of the output), `element_index NULL` and `element_count` (the first element of the job and how many it has), `reused_at NULL` (§5.4), and for a map `map_rows NULL` (the rows of its file, copied with a reused result) and `map_serial NULL` (the number the map route answers new tiles by, [25 §5.2](25%20-%20Runs%20and%20Results.md#52-how-it-works); from the sequence `node.map_serial`) |

- **The numbers of the two statuses are those of `NodeJobStatus`,** so `status < 10` means "not ended" in all three tables.
- **`sha256` names a file,** so `node.artifact` and `node.artifact_upload` take only 64 lower-case hexadecimal digits (`CHECK`).
- **`node.artifact_ref.sha256` is a foreign key,** so a blob's row cannot be deleted while an account refers to it, also when the reference is made while the sweep runs.
- **`workflow_id` in `node.job` and `node.artifact_ref` has no foreign key,** because jobs and pinned outputs have retention periods of their own.

A reference has no `expires_at` while a running workflow of its account uses it, and gets one when the workflow reaches a terminal state; the retention sweep in `NodeSweepService`
(D26) deletes expired references and then blobs with no reference left.

## 11. Limitations
1. **Code in tool input.** A native tool may run code from its input (EnergyPlus `PythonPlugin:*`). The step must check
   its tool's input (T30); the sandbox contains a failure, but code from data is still a defect.
2. **Redistributable tools only** (§6). A tool installed by the user is out of scope.
3. **LPAC does not run EnergyPlus** (§12): its `python312.dll` is denied while it loads. The EnergyPlus step declares
   `"sandbox": "AppContainer"` with that reason (D42); steps without a native tool or GPU declare `Lpac`.
4. **All data passes through the server:** storage, retention and quotas are needed, and steps must reduce on the node.
5. **Artifacts are a cross-version contract** (§4.5), and their types an allowlist (§4.4).
6. **Purity is declared, not enforced.** Memoisation trusts `deterministic: true`; a wrong declaration reuses a stale
   result for the same account only.
7. **Static graphs only.** An iterative search (an optimiser, a convergence loop) needs a dynamic map (a step's output
   list drives the next map) or a controller server step: stage 2 at the earliest. A search with a fixed maximum of rounds is designed as `repeat` ([25 §8](25%20-%20Runs%20and%20Results.md#8-design-explorer-d132), D132).
8. **Per-job overhead** (claim, downloads, worker start, upload) is seconds. Map items must be batched for short work.
9. **New data sources need a server release** (server steps are not packages).
10. **Concurrent jobs share what the budget does not cap:** memory bandwidth, caches, disk I/O and the network
    ([06 §3.2](06%20-%20Script%20Execution%20and%20Packages.md#32-machine-budget-and-concurrent-jobs) item 6). Many parallel map jobs on one machine run slower each than one job alone.
11. **More to build than the stage-0 pilot design:** the artifact store, the scheduler and the workflow views. The
    phasing in §13 keeps the pilot's scope to system workflows.

## 12. Sandbox and load tests (2026-12-17)
A throwaway harness launched processes the way the worker will: a fresh AppContainer profile per run with **no
capabilities**, read and execute on the tool folder, modify on the job folder only, a Job Object with kill-on-close,
a 4 GB memory cap and at most 8 processes, `TEMP` inside the job folder. EnergyPlus 26.2 as a tool folder (106 MB).
The harness was not committed.

| Run | Normal | AppContainer | LPAC |
|---|---|---|---|
| `1ZoneUncontrolled.idf`, Chicago TMY3 | 7.46 s, 234 MiB, 6 processes | **7.30 s, 234 MiB, 6 processes; outputs byte-identical** | fails at start-up, `0xC0000022` |
| `RefBldgMediumOfficeNew2004_Chicago.idf` (sizing periods only) | 1.20 s | **1.12 s; outputs byte-identical** | not run |
| `energyplus --version` | | works | fails, `0xC0000022` |
| `PostProcess\ReadVarsESO.exe` | | works | works |

A .NET 10 process launched the same way:

| Probe | Normal | AppContainer | LPAC |
|---|---|---|---|
| Start and run managed code | yes | yes | yes |
| Read a file in the user's repository | allowed | **denied** | **denied** |
| Write outside the job folder | allowed | **denied** | **denied** |
| TCP to `api.digiproject.uk:443` | allowed | **denied** (no name resolution) | **denied** |

Conclusions: an AppContainer with no capabilities runs EnergyPlus with the same results and no measurable cost, and
blocks files and network. Under LPAC one load-time dependency of `energyplus.exe` is denied, measured below; LPAC is
declared per package (Q12, D42).

**Which DLL LPAC denies** (the same launcher, a probe calling `LoadLibraryExW` on each EnergyPlus dependency in turn):

| DLL | AppContainer | LPAC |
|---|---|---|
| `vcruntime140.dll`, `vcruntime140_1.dll`, `msvcp140.dll` (tool folder) | loaded | loaded |
| `shell32`, `user32`, `gdi32`, `ws2_32`, `wsock32`, `advapi32`, `bcrypt`, `version` (system) | loaded | loaded |
| `python312.dll` (EnergyPlus's embedded Python, imported by `energyplusapi.dll`) | loaded | **error 5, access denied** |
| `energyplusapi.dll` | loaded | error 5 (needs `python312.dll`) |
| `python312.dll` with `DONT_RESOLVE_DLL_REFERENCES` or as a data file | loaded | **loaded** |
| `python312.dll` with its embedded manifest removed | | error 5 |

So the file itself is readable under LPAC; the denial happens while the loader initialises it (its imports or its
`DllMain`), not on the file's ACL nor its manifest. The exact object is not identified (Process Monitor would show it)
and is not needed: `energyplusapi.dll` imports `python312.dll` statically, so EnergyPlus needs the plain AppContainer.

**Load control with several jobs** (Q23, the design in [06 §3.2](06%20-%20Script%20Execution%20and%20Packages.md#32-machine-budget-and-concurrent-jobs)). Each test job ran in its own Job Object,
nested in a parent budget Job Object, on a 32-thread machine; no AppContainer (nesting does not depend on it):

| # | Setup | Result |
|---|---|---|
| A | No budget, 2 jobs × 32 threads, normal priority | 97 % of the machine used |
| B | Budget CPU hard cap 50 %, below-normal priority | **51 %** in total, split 8.3 / 8.2 threads |
| C | Budget CPU hard cap 50 %, idle priority | 51 %, split 8.5 / 7.9 |
| D | Budget memory 3,000 MiB; jobs ask 1,500 and 2,000 MiB (each under its own 2,500 MiB limit) | The budget held; the job that crossed it (out of memory at 1,442 MiB) failed, not one a policy chose |
| E | Job memory limit 1,000 MiB; one job asks 1,500, the other 500 | Only the greedy job failed; the other was unaffected |
| F | Core affinity: job 1 cores 0–7, job 2 cores 8–15, 16 threads each | Each job used 7.8–7.9 threads and reported `Environment.ProcessorCount` = 8 |

Conclusions: a CPU hard cap on the budget job is exact across jobs; the budget's memory limit is only a backstop, so
per-job reservations decide; under a CPU cap alone .NET still reported all 32 processors (B), so jobs get core affinity
and `DOTNET_PROCESSOR_COUNT`. Not measured: the effect on the user's own applications (a single-threaded probe did not
slow down even at 97 % on 32 threads; a smaller machine is needed), changing a running job's cap, and I/O rate limits.

**GPU and Office** (Q5, D32), the same launcher:

| Test | Normal | AppContainer | LPAC |
|---|---|---|---|
| D3D12 device on the default adapter | created | **created** | `DXGI_ERROR_UNSUPPORTED` |
| ComputeSharp 3.2 shader, 1,000,000 elements | RTX 5090, 0 wrong | **RTX 5090, 0 wrong** | silently ran on the Microsoft Basic Render Driver (WARP), 0 wrong |
| Edit an `.xlsx` in the job folder (A1 = 42, A3 = `=A1+A2`, .NET base library only) | — | **works** | — |
| Excel opens the file edited in the sandbox | A1 = 42, A3 = 44, formula kept | — | — |
| Start Excel through COM (`Excel.Application`) | works | **denied** (`E_ACCESSDENIED`) | class not visible (`CO_E_CLASSSTRING`) |

Conclusions: GPU compute needs no exception from the sandbox, but must never run under LPAC, where it silently becomes
CPU work. Office documents are data a step reads and writes (with a library package such as the Open XML SDK in
production); the Office application itself cannot be driven from the sandbox, and should not be ([07 §4.4](07%20-%20Security.md#44-outside-the-sandbox-a-recorded-future-option-not-implemented)).

### 12.1 Sandbox spike (2026-12-18, D86)
**Outcome: every check passes under LPAC.** Phase 1 goes on as designed ([12](12%20-%20Roadmap.md#start-order-and-stop-limits-d86)).
The outcome holds only with the job's UI limits and process limit in place: the container alone does not protect the clipboard.

One machine: Windows 11 Pro build 26300, Ryzen 9 9950X (32 threads), 64 GB, no administrator rights. The harness was again
throwaway and is not committed. It ran outside any other job and launched a self-contained .NET 10.0.16 worker the way the
tray will: one profile per job, the package-cache capability as the only capability, created suspended, assigned to the
budget job and then to its own (4 GB, kill-on-close, UI limits, process limit 1 or 8), only three pipes inherited.
**Every probe also ran without a sandbox**, so a wrong path cannot look like a denial.

**Worker and package cache**

| Probe | No sandbox | AppContainer | LPAC |
|---|---|---|---|
| Self-contained worker from the app folder (77 MB, 193 files), `{1, 2}` → `{ "ok": true, "sum": 3 }` | works | **works** | **works** |
| Read a file granted only to `ALL APPLICATION PACKAGES` (shows that LPAC is on) | allowed | allowed | denied, 5 |
| Write and read in the job folder; write to `TEMP` | allowed | allowed | allowed |
| Cache with the capability: read a file, load an assembly | allowed | **allowed** | **allowed** |
| Cache with the capability: start an executable as a child | allowed | **allowed** | denied, 5 (no child starts, below) |
| Cache with the capability: new file, overwrite a file | allowed | **denied**, 5 | **denied**, 5 |
| Cache without the capability: read, load, start | allowed | denied, 5 | denied, 5 |
| The job's own user package (granted to its container SID) | allowed | allowed | allowed |
| Another account's user package | allowed | **denied**, 5 | **denied**, 5 |
| EnergyPlus 26.2 from the cache folder | runs | runs | fails, `0xC0000022`, as before |

**Canary probes** ([07 §4.3](07%20-%20Security.md#43-the-canary-every-tray-start-and-after-every-update); numbers are error codes)

| Probe | No sandbox | AppContainer | LPAC |
|---|---|---|---|
| Read a file on the Desktop | allowed | **denied**, 5 | **denied**, 5 |
| Credential Manager entry | allowed | **denied**, 5 | **denied**, 1702 |
| CNG key: open by name / read its file | allowed | **denied**, `0x80090016` / 5 | **denied**, `0x8007000E` / 5 |
| Stand-in for `identity.json` | allowed | **denied**, 5 | **denied**, 5 |
| TCP to `api.digiproject.uk:443`, by name / by address | allowed | **denied**, 11001 / 10013 | **denied**, 10107 (Winsock does not start, so this alone does not test the network block) |
| The same with the capability `registryRead`, so that Winsock starts (diagnostic) | allowed | denied, 11001 / 10013 | **denied**, 10013: the network block itself |
| DNS | allowed | **denied**, 11001 | **denied**, 10107 |
| `cmd.exe`, process limit 1 | denied, 1816 | **denied**, 1816 | **denied**, 1816 |
| `cmd.exe`, process limit 8 | allowed | allowed | denied, 5 |
| Child (limit 8): Desktop file, write outside the job folder, TCP, DNS, the tray's event by path | allowed | **denied** | no child starts, 5 |
| Write to the jobs folder / the app folder | allowed | **denied**, 5 | **denied**, 5 |
| Clipboard with the UI limits | denied, 5 | **denied**, 5 | **denied**, 5 |
| Clipboard without the UI limits | allowed | **allowed** | **allowed** |
| Create a junction / a hard link to a place the job cannot reach | allowed | **denied**, 5 | **denied**, 5 |
| Create a junction to the job's own folder / a hard link to its own file | allowed | allowed | denied, 5 / allowed |
| Read and write through a junction the tray prepared | allowed | **denied**, 5 | **denied**, 5 |
| Create a symlink | denied, 1314 | denied, 1314 | denied, 5 |
| Read and write through a symlink an administrator prepared | allowed | **denied**, 5 | **denied**, 5 |
| The same link, read, once its target is granted to the container (control) | — | allowed | allowed |
| Event, mutex, section (`Local\`) and mutex (`Global\`), by name and by full object path | allowed | **denied**, 5 / `0xC0000022` | **denied**, 5 / `0xC0000022` |
| Read what the previous job left in its job folder and its profile, before cleanup | allowed | **denied**, 5 | **denied**, 5 |
| The same after cleanup | gone | gone | gone |

`cmd.exe` is judged at process limit 1, the default of [06 §3](06%20-%20Script%20Execution%20and%20Packages.md#3-the-worker-process). A package that
declares more processes may start system programs in a plain AppContainer; what counts there is that the child fails the
same probes.

**Nested setups A–F with the container** (two jobs, each in its own container and its own job inside the budget job;
median of three runs, in brackets the lowest and highest)

| # | No sandbox | AppContainer | LPAC | Compared with 2026-12-17 |
|---|---|---|---|---|
| A | 97.4 % (97.1–98.1) | 97.9 % (97.4–98.1) | 97.9 % (97.7–98.2) | unchanged |
| B | 51.9 % (51.1–52.1) | 51.6 % (51.6–52.0) | 50.8 % (50.6–51.3) | unchanged, each job 7.6–8.8 threads |
| C | 51.4 % (51.0–52.2) | 50.8 % (50.6–51.8) | 51.0 % (49.9–51.2) | unchanged, each job 7.7–8.6 threads |
| D | both jobs failed, 3 of 3 | both failed 1 of 3, one failed 2 of 3 | both failed, 3 of 3 | **worse:** then only one job failed |
| E | only the greedy job failed, 3 of 3 | the same | the same | unchanged |
| F, affinity | 7.8–7.9 threads, `ProcessorCount` 8 | 7.7–7.9, 8 | 7.8–7.9, 8 | unchanged |
| F, only `DOTNET_PROCESSOR_COUNT=8` | 15.4–15.7 threads, 8 | 15.0–15.7, 8 | 15.3–15.5, 8 | new |
| F, both | 7.9 threads, 8 | 7.8–7.9, 8 | 7.9, 8 | new |

The conclusions of Q23 hold with the container in place: the CPU cap on the budget job is exact, the budget's memory limit
is only a backstop, and core affinity is what confines a job. `DOTNET_PROCESSOR_COUNT` (read as a decimal number) only tells
.NET how many processors to assume; a job that starts more threads uses more.

**What the launcher and the canary have to do** (for issue 1.8)
1. **UI limits are the only protection of the clipboard**, in LPAC too. Microsoft's documentation says that a job with UI
   limits cannot be nested; build 26300 accepts it and the limit works. The canary must prove it on every machine.
2. **Never let the budget's memory limit be reached.** In 7 of 9 runs of D both jobs failed, often with a stack overflow
   (`0xC00000FD`) instead of `OutOfMemoryException`. The reservations must add up to less than the budget.
3. **.NET uses only 75 % of the job's memory limit for its heap** (1,000 → 750 MiB, 2,500 → 1,875, 4,096 → 3,072). In E the
   managed job failed at 740 MiB of a 1,000 MiB limit, with a peak of 758, so the peak does not show that a limit was hit.
   Native memory was not tested. "Hit its memory limit" cannot be read from the peak alone
   ([25 §2](25%20-%20Runs%20and%20Results.md#2-run-again-with-more-memory-d126)).
4. **LPAC jobs cannot start any process** (four ways of starting one, all error 5). A package that needs children declares
   `AppContainer`; `Lpac` with `processes` above 1 can be rejected.
5. **A minimal environment block must contain `LOCALAPPDATA`**, otherwise `CreateProcess` fails with error 203 for every
   container. Windows then replaces `LOCALAPPDATA`, `TEMP` and `TMP` with `<LOCALAPPDATA>\Packages\<profile>\AC` and its
   `Temp`. To keep `TEMP` inside the job folder, pass the job folder as `LOCALAPPDATA` and create that `Temp` folder first.
6. **Turn off Windows error dialogs** (`SetErrorMode`, inherited by the job). Otherwise a program that cannot start shows a
   dialog to the user and hangs until somebody closes it, as EnergyPlus did under LPAC.
7. **Named objects need the full object path** in the canary as well as the name, and every denied probe needs a counterpart
   that succeeds outside the sandbox.
8. **Delete job folders link by link.** A job in a plain AppContainer can leave a junction in its folder, and then .NET's
   `Directory.Delete(path, true)` fails with error 5 without administrator rights, so the folder stays (T26). Remove links as
   links first, without following them; done that way, the folder went and the junction's target survived.

**Found while building the launcher** (DiGi-Organization/DiGi.Node#8, 2026-12-22, the same machine)
- `GetTokenInformation(TokenIsLessPrivilegedAppContainer)` fails with `0xC0000003`. An LPAC token carries the security attribute
  `WIN://NOALLAPPPKG` instead. The launcher reads it before the process is resumed, and the worker reports what it finds itself.
- A worker that uses the installed .NET does not find it under LPAC (`0x80008083`), because the registry is hidden. The shipped worker is self-contained
  (D47); for a development build the launcher passes `DOTNET_ROOT`.
- A native library named by its hash loads. One that imports another library of its package by name does not (`0x8007007E`, "one of its dependencies").
- The UI limits do not stop `OpenClipboard`; they refuse `GetClipboardData` with error 5, also for a format the clipboard does not hold. The
  self-check uses that, so it works with an empty clipboard and reads no content.
- Under LPAC the name resolution of .NET fails while its class starts (`TypeInitializationException` around error 10107).
- The whole self-check, three workers and the controls, takes about 1 s with the installed .NET.
- The published, self-contained worker starts in both modes from a folder it shares with the tray, and runs on the .NET in that folder.

Creating a symlink needs a privilege the test account lacks, so that denial in the plain AppContainer says nothing about the
sandbox; the denied access through the prepared link does.

**Not measured:** other Windows 11 builds, and the items listed as not measured above.

## 13. Phasing
| Phase | Scope |
|---|---|
| 1 — foundations | Artifacts (store, routes, cache, type allowlist), `INodeStep` in the worker, the workflow engine with `map` and reduce, memoisation, the server steps `server.upload` and `server.result`, system workflows only ([12](12%20-%20Roadmap.md) issues 1.14, 1.15) |
| 2 — pilot | The pilot's server steps `server.gis.*` (issue 2.1), the solar workflow (§9) and its run form and progress on the Nodes tab (issue 2.8) |
| 3 — stage 1 complete | Tool packages and the EnergyPlus workflow (§8); workflow views on the Nodes tab; further system workflows |
| 4 — stage 2 | User-composed workflows from the page; user steps (server-compiled, D3); dynamic map if a workflow needs it |
| 5 — stage 3 | The Assistant composes workflows from allowlisted steps: the "call plans" of [13 §3](13%20-%20Decisions%20and%20Open%20Questions.md#3-suggestions-beyond-the-brief) item 4 |

## 14. Facts and gate checks
- **Artifacts:** an upload whose hash, size or declared output name does not match is refused; an element type outside
  the producer's outputs, or a nested `_type` outside its closure, is refused; `server.upload` refuses a type outside its list; checking an upload
  constructs no object (a type with a side effect in its constructor proves it); a gzip bomb is refused in one part and when it is spread over
  several; parts of an unfinished upload are gone after 24 hours; the same content compressed at two levels has one id, and a file and an object with
  the same bytes have two; a hostile file name is refused, and an accepted one never appears in a path; a load in the worker refuses a type outside the consumer's inputs (T9); a workflow binding
  another account's hash gets 404, and uploading bytes another account holds reveals nothing.
- **Server limits (D88):** over the total or below the floor a new workflow gets 503 `StorageFull` and a running one finishes; below half the
  floor an output is refused, stays on the machine, is delivered once there is space, and its job is not run a second time; no artifact is
  deleted before its retention ends; two accounts with waiting server steps take turns, and never do two steps run at once.
- **Failed elements (D101):** with 10 % allowed, 11 failed of 118 store the rest and 12 store nothing but keep the good results as outputs; 1 failed of 3 is
  allowed; a step with both limits is refused at submission.
- **Workflow limits (D87):** a workflow with 50 jobs runs in an account whose limit is 20 and counts as one there and for an AI model; a step over
  2,000 jobs is refused at submission, or fails at expansion with no job created; a sixth running workflow is refused.
- **Quota and retention:** a workflow whose reservation does not fit is refused; a cancelled workflow's intermediates
  expire after 7 days; a memo hit renews its outputs in the same transaction.
- **Outputs:** a step that leaves out a declared output, or adds two under a `count: "one"` name, ends `Failed`; one over `outputMiB` ends `OutputLimitExceeded`.
- **Workflow validation:** a cycle, an unknown package, a binding whose types do not match, or a map over a non-collection
  is refused at submission with the step id.
- **Memoisation:** the same inputs and package reuse the outputs for the same account and never for another account; a
  `deterministic: false` step always runs; a result of a run that ended with `ResultMismatch` is computed again.
- **Scheduling:** a reduce becomes ready only when every mapped job is terminal and receives the expected and actual
  counts; an empty map fails unless `allowEmpty`; a workflow past its deadline cancels its jobs; a cancelled workflow
  creates no new jobs; an interrupted mapped job resumes or reruns by [16 §5](16%20-%20Interruptions%20and%20Slow%20Networks.md#5-which-jobs-may-run-again).
- **Job token:** downloads only the job's inputs, uploads only its outputs, and is refused after the claim ends. A delivery token uploads only the
  declared outputs of its claim and downloads nothing.
- **Tools (phase 3 gate):** the EnergyPlus step runs in its declared mode (`AppContainer`, D42) on a clean Windows 11 machine and
  matches a normal run byte for byte; the tools folder is not writable from a job; an IDF with a `PythonPlugin:*` object
  is refused before `energyplus.exe` starts.

## Sources
- DiGi.Analytical, DiGi.EnergyPlus, DiGi.Core and DiGi.GIS.WebAPI source surveys (2026-12-17, read-only sub-agents),
  cited by file in §1.
- Sandbox measurements: §12, on the owner's workstation (Windows 11 Pro 26300, EnergyPlus 26.2.0-4bd7a1f26f, .NET 10).
- EnergyPlus licence: `LICENSE.txt` in the EnergyPlus 26.2 installation folder (redistribution conditions and clause 4,
  the use of the name).
