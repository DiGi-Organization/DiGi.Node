# Documentation Review — 2026-12-18

A full review of the DiGi.Node design documentation (this folder, commit `8ceb13b`), made so that another
model can implement the fixes. Every finding below was **verified against the source text**; findings that
did not survive verification are listed in §6 so that nobody "fixes" a non-issue.

> **How to use this document.** Work top-down: §2 and §3 first (they block implementation), then §5 in the
> given order. Each finding has an id (`C1`, `H3`, `M7` …), the evidence with line numbers **as of the review
> commit**, and a concrete fix. Line numbers drift: re-locate the quoted text by its wording, not its number.
> Do not change the design decisions themselves unless a finding says so — most findings are *contradictions
> between documents*, and the fix is to make one statement true everywhere.

> **Portability:** all paths are relative to this folder or to the workspace root. No machine paths.

## 1. Method and coverage

| Track | Method |
|---|---|
| `04` Node Protocol, `07` Security, `03` Architecture | one review agent (read-only) + one local-model adversarial pass |
| `05` Database, `06` Script Execution, `16` Interruptions | one review agent + one local-model adversarial pass |
| `14` Guideline Alignment vs. the real AI Guidelines | one review agent, rule-by-rule against `DiGi.Maintenance/documentation/AI Guidelines/` |
| `08`, `09`, `10`, `15`, `19` (tray, installer, web, sharing, AI permissions) | one review agent |
| `12`, `16`, `17`, `18` (roadmap, notifications, workflows) | one review agent |
| `01`, `02`, `11`, `13`, `README`, `20`–`22` | one review agent |
| Mechanical gates | every README link and anchor resolves (40/40); `LocalModelServer.ps1 mdcheck` clean on all 23 files |
| Verification | the parent reviewer re-checked every Critical and every High against the source, and checked two code-level claims against the real `json-tree.js` in the workspace |

About 225 candidate findings were produced; ~60 survived verification unchanged, ~14 were downgraded, 4 were
rejected outright (§6). Severity in this document is **after** verification.

Legend for evidence: `07:41` means `07 - Security.md` line 41. Quoted text is verbatim.

---

## 2. Critical — security

### C1 — Key rotation needs no fresh session (permanent node identity takeover)
- **Evidence:** `04:81-83` — `POST node/key/rotate {newPublicKey, newKeyKind, challenge, newKeySignature}`,
  "sent with a session of the old key"; `POST node/key/rotate/confirm`, "sent with a session obtained by the
  **new** key". Compare: pairing approval needs "a **fresh session**" (`04:56`) and deletion needs "a fresh
  session, D53" (`04:99`).
- **Contradiction:** `07:41` (T6) states "A session can only claim jobs: it cannot read the user's data, create
  jobs or pair." A session can evidently rotate the machine's identity.
- **Attack:** a copied 15-minute session token → the attacker registers their own key, confirms it with their
  own session, and owns the node until an owner deletes it. `04:82` adds a denial of service: "a different key
  while one is pending answers 409", and "Unconfirmed, the old key stays valid for 7 days" (`04:84`), so an
  attacker's pending rotation blocks the legitimate tray's rotation for a week.
- **Fix:** require a fresh session (signed in within the last hour, like deletion) for `node/key/rotate`;
  raise a Security event for every owner on rotation; add a route to cancel a pending rotation; correct T6's
  wording to list exactly what a session may do.

### C2 — A leaked node session can self-grant the machine's local consent
- **Evidence:** `05:73` — `accept_shared_jobs` "From the heartbeat: the tray's local consent"; `05:91` —
  `approved_at_node` "Written only by the node's `PUT node/access/approved`". Both routes are authenticated by
  the node session token (`04:131`).
- **Contradiction:** `07:41` again ("A session can only claim jobs"), and the rationale in `15:87-92`: the
  local consent exists precisely so that a stolen owner session cannot add an attacker's account.
- **Attack:** a copied session token sets `acceptSharedJobs` and approves an access row in the heartbeat —
  with nobody at the machine. Combined with C1 this is a second path from one stolen token to full control.
- **Fix:** decide and state the model. Options: (a) consent writes require a value only the tray can produce
  (e.g. a locally held counter signed with the node key in a distinct purpose prefix, `digi-node-consent`),
  (b) the server never accepts consent changes from a session older than the last consent state it stored
  (two-way sync with an explicit handshake), or (c) consent is asserted by the machine but *confirmed* by an
  owner event with a delay. Whatever is chosen, T25 and `15 §3.1` must describe the enforced mechanism.

### C3 — The tenant key is specified three incompatible ways
- **Evidence:** `07:48` (T13) "Every query filters on `email`." · `05:140` "Every user-facing query filters on
  the id." · `05:25-26` "every filter, join and unique key in the SQL below uses the id" — yet the claim SQL
  joins `JOIN access a ON a.email = j.email` (`05:260`, `05:271`), updates fairness
  `WHERE a.node_id = @node_id AND a.email = c.email` (`05:311`), and `node.job_request` declares
  `UNIQUE (email, request_id)` (`05:145`). The `email` columns are defined as display copies refreshed by the
  reconciliation sweep (`05:22-24`).
- **Consequences:** after an address refresh the sweep leaves queued jobs matching no access row (permanently
  unclaimable), and `UPDATE … RETURNING c.*` returns zero rows on mismatch, so a committed claim reports
  failure to the caller. This is the headline control of T13.
- **Fix:** the id wins (it is the documented rule and the guideline's own premise): rewrite every join and
  unique key in `05 §4` to `user_id` pairs, correct T13's sentence, and keep `email` strictly as display.
  Add a fact: change a user's e-mail, run the sweep, the claim still works.

### C4 — Claim SQL references columns that do not exist
- **Evidence:** the claim filters on `COALESCE(p.min_threads, 1)`, `p.memory_limit_mib`,
  `p.min_free_disk_gib` (`05:264-266`, `05:291-293`) and the grant writes `reserved_threads`,
  `reserved_memory_mib`, `reserved_disk_gib` (`05:322-328`). The `node.package` table declares
  `min_logical_processors`, `min_memory_mib`, `min_free_disk_gib`, `min_gpu_memory_mib`,
  `min_benchmark_multi_thread` instead (`05:125`), `node.job` declares no `reserved_*` columns, and the shown
  claim `UPDATE` (`05:300-304`) never writes the reservations at all.
- **Contradiction:** `05:327-328` "The package row carries `min_threads`, `preferred_threads`,
  `memory_limit_mib` and `processes`" — against the column table in the same document. `06:167-171` and
  `06:137-138` depend on this mechanism.
- **Fix:** add the four package columns (from the manifest's `resources`/`limits`, `06:33-39`) and the three
  `node.job` reservation columns to `05 §2`, and extend the claim `UPDATE` to write the grant as `05:326`
  describes. Or drop the reservation mechanism and say the budget is enforced only in the tray — but then
  `06 §3.2` must stop claiming the server subtracts reservations.

### C5 — The concurrency lock exists only in prose
- **Evidence:** `05:322-325` "read in the same transaction with the node row locked (`FOR UPDATE` on
  `node.node`), so two concurrent claims of one node cannot both take the last threads" — the SQL
  (`05:250-313`) locks only `FOR UPDATE OF j SKIP LOCKED` (`05:298`).
- **Consequence:** two concurrent claims of one node both compute a full free budget and double-book the
  machine, violating "the machine must never lock up for lack of resources" (`06:137-138`).
- **Fix:** add `SELECT … FROM node.node WHERE id = @node_id FOR UPDATE` (or an equivalent advisory lock) at
  the start of the claim statement, and add the promised fact: "two concurrent claims never over-book one
  node" (already listed in roadmap issue 1.2 — make the SQL match it).
- **Note (rejected sub-claim):** the local model's objection that "PostgreSQL does not allow `FOR UPDATE` in
  an inlined CTE" is wrong; the skip-locked CTE pattern is valid. Do not "fix" that.

### C6 — Server-side artifact typing is undefined where user input enters
- **Evidence:** `18:148` (rule 1) "On **upload** the server streams the JSON and refuses the artifact unless
  each top-level element's `_type` is in the producing step's declared output types" — but server steps are
  "code in a server release, not packages" (`18:244-245`) and no server step is stated to declare output
  types. `server.upload` "Turns a file or a DiGi object the user uploads into an artifact" (`18:249`).
- **Consequence:** a user-supplied `_type` payload enters the artifact store governed by a rule that does not
  exist for its producer, and the server's own parse is never told it must not instantiate types (T9's
  surface, server-side).
- **Fix:** give every server step declared input/output types in `18 §7` (a table column), state that the
  upload scan reads `_type` names as text and **never constructs an object**, and state that `server.upload`
  validates against a fixed allowlist of DiGi types the server itself knows. Mirror the worker rule
  (`18:150-153`) on the server side.

---

## 3. Critical — data integrity

### C7 — The gzip-bomb guarantee is unimplementable with the part scheme
- **Evidence:** `18:106-108` "The server enforces them while it streams an upload, before the blob is stored,
  so a gzip bomb never reaches the disk or a worker" — against `18:117-119`: "Uploads go in parts of at most
  64 MiB … A part that fails is sent again; parts already stored are kept."
- **Consequence:** parts are on disk before the whole-hash commit, so a compressed part (64 MiB → gigabytes
  decompressed) is stored before any decompressed-size check can span the stream; pending parts have no
  stated quota or expiry.
- **Fix:** state that decompressed bytes are counted **incrementally per part** against the 1 GiB limit and
  the upload aborts when exceeded; add a per-account cap and an expiry (e.g. 24 h) for uncommitted parts;
  or make the guarantee's wording honest ("a gzip bomb never reaches a worker; part storage is bounded by …").

---

## 4. Critical — the roadmap cannot be executed as written

### C8 — Pilot acceptance requires behaviour D52 defers to phase 3
- **Evidence:** `11:134-136` "**Shared machine:** a second account, invited and accepted, with shared jobs
  allowed in the tray, runs the pilot on the owner's machine; … removing the member stops its running job" —
  listed as pilot acceptance, i.e. issue 2.6 (`12:52`). `13:60` (D52): "**Shared nodes ship in phase 3, after
  the pilot gate** (issues 3.1–3.4)."
- **Fix:** move the shared-machine acceptance line to the phase-3 gate, or move its issues into phase 2. The
  decision (D52) is accepted and sensible; only the acceptance table contradicts it.

### C9 — Gate circularity and dependency defects
- **Evidence:** `12:39-42` gate to phase 2 requires "the power-off and slow-network gate checks of
  [16 §10] pass"; `16:395` says those gate checks are "recorded in the P3 acceptance ([11 §6])" — an issue of
  phase 2. Issue `1.12` ("a one-time setup script for `node_main` and its role") is "Blocked by: 1.3, 1.9"
  (`12:32`), while `1.3` is blocked by `1.2` (`12:22`), which needs `node_main` to exist — a cycle.
  Issue `1.14` adds artifact routes that need job tokens but lists only "1.2" as blocker (`12:33`).
- **Fix:** record the gate checks in a phase-1 artefact (or make 11 §6's section a phase-1 document);
  move the `node_main` setup script out of 1.12 into an unblocked issue (or drop its blocker to "—");
  add `1.3` to 1.14's blockers.

---

## 5. High findings

### 5.1 Security (H1–H14)

| Id | Finding | Evidence | Fix |
|---|---|---|---|
| H1 | `sandboxOk` is required by the security doc but absent from the heartbeat contract — a failed sandbox is invisible to the web | `07:151` "reports `sandboxOk: false` in the heartbeat (the web shows it on the machine row)" vs the request/response at `04:148-160` | Add `sandboxOk` to the heartbeat request (and a derived machine state in `05 §2`), and say what the web shows |
| H2 | Confused deputy on AI routes: privileged routes "accept only the user's session" and are guarded by the *tool's* POST allowlist, while the rules are "checked by the server, never by the model or the prompt" and tools "act with the user's own session" | `19:40-41`, `19:8`, `10:282` | State which component enforces the allowlist (host code, per `Coding - AI Assistant.md`), or give the server a way to distinguish tool traffic (a subject header, see M13) |
| H3 | The shared package cache leaks user-package source across accounts; justified only by integrity ("content-addressed and signed"), and `15:159` covers only running jobs | `15:165`, `07:93-96`, `15:159` | Decide: per-account cache subfolders, or an explicit disclosure that any job on a shared machine may read every cached package (extend T24/T26) |
| H4 | The delivery token is undescribed: no stated identity, scope, or which account's session obtains it on a shared node | `04:312`, `04:339`, `07:62` | Specify: who may call `deliver`, what the token authenticates as, its routes (declared outputs only), and its binding to the claim; align T27's wording |
| H5 | Invitation acceptance has no ownership check; only the listing is scoped ("Invitations to the caller") | `04:397-398` | Add "the grant must belong to the caller" to `accept` and `decline`, plus a fact |
| H6 | The update flow omits both anti-hijack controls: no monotonic-version rule, no signed key list, no serial watermark | `09:72-88` vs `07:45`, `07:193-200` | Add both checks to `09 §5`'s flow, with the "refuse a rollback key list" rule |
| H7 | The SHA-256 download page and the SmartScreen "Run anyway" text that T32 and `09:39` rely on do not exist in doc 10 | `07:67`, `09:38-39`; no download page in `10` | Add a download page (route + view + hash display + SmartScreen text) to `10`, or delete the dependency from `07`/`09` |
| H8 | T5's mitigation text is false: "Job Object limits; no child processes" — §3 grants `process.spawn` | `07:40` vs `07:82` | Correct T5 to "child processes inherit the container token and the Job Object; the manifest's `resources.processes` caps them" |
| H9 | The signer is an unvalidated signing oracle: nothing says it checks owner account, trust level or capabilities before signing `trust 2` | `07:174`, `07:28` | State the signer's validation rules (owner id from the request, `trust = 2` only, capability ceiling per trust level) and that it fails closed |
| H10 | A leaked release key cannot be revoked; the stated remedy is "every user has to install DiGi Node again" | `07:173`, `07:191` | Record it as an accepted residual in the threat model (with the reasoning), or design a revocation path (e.g. a shorter key-list validity for the release keys) |
| H11 | Result integrity is gameable: batch splitting defeats the 2 % re-solve (no batch-size cap), and the `disputed` mark is a free reputation-DoS | `07:232-240` | Cap batch size (or sample per machine per time window, not per batch); define how a `disputed` mark is cleared and what evidence is shown; rate-limit disputes |
| H12 | `files.read.user-picked` on a shared node is unspecified — whose files a member's job may read | `07:80`, `15 §6` | State that the user picking a folder is always the **job owner's** account and that the tray asks at the machine; add to T25 |
| H13 | The key-list serial watermark's persistence is unspecified (restart → rollback), and the `Global\` mutex can be pre-created by another session | `07:195`, `07:57` | State where the highest serial is stored (atomically, in the data folder) and that the mutex name/ACL is taken with `PIPE_REJECT_REMOTE_CLIENTS`-style exclusivity; add the pre-creation case to the canary facts |
| H14 | T3's 24-hour gate is documented only for `OwnNodes`; `AnyAccessibleNode` has no prose gate and the SQL has no age gate for member rows | `04:407`, `05:276` | Document the gate for `AnyAccessibleNode` in `04`, and decide the `a.role = 2` age rule in `05 §4` |

### 5.2 Contract and SQL (H15–H22)

| Id | Finding | Evidence | Fix |
|---|---|---|---|
| H15 | nginx `client_max_body_size` "must be at least the largest request body: 8 MiB for a broker write, 1 MiB for a result" omits the 64 MiB upload parts and the 50 MiB in-DB package — every large upload 413s as written | `16:371` vs `16:354`, `05:130` | State the real maximum (64 MiB) with per-route limits elsewhere |
| H16 | `AccountDeleted` is not in `NodeJobReason` (0–19 enumerated) | `05:40` vs `05:155` | Add `AccountDeleted = 20` (after `Undefined`) or reuse `User` with a distinct column |
| H17 | Queued jobs of a disabled package (or a deleted target node) are a silent poison state: sweeps touch only statuses 2/3/4, 5, 6; the claim filters `p.disabled_at IS NULL` | `05:134`, `05:261`, `05:352-383` | Add a sweep (or a claim-time move) that fails or cancels queued jobs whose package is disabled or whose fixed target node is gone, with an event |
| H18 | Grant `LEAST(@free_threads, preferred…)` has no `GREATEST(p.min_threads, …)`, breaking "never below `min`" | `05:326-327` vs `06:169-170` | Add the `GREATEST` floor (and only claim when the floor fits the free budget) |
| H19 | `UNIQUE (email, request_id)` is permanent while the contract says "a repeat with the same id within 10 minutes returns the job it already created" | `05:145` vs `16:341` | Decide: a 10-minute window (partial unique index or an expiry column) or a permanent idempotency key — and fix the other document |
| H20 | The account-deletion sweep deletes nodes, grants, refs, preferences and events but never `node.package` (user C# source, stored ZIPs) nor finished job results, contradicting the retention table | `05:38-41` vs `05:410` | Extend the sweep to packages and job rows of the deleted id (or state the retention and add a user-facing deletion path) |
| H21 | No index serves sweep 1 (`status IN (2,3,4)`) or sweep 3 (`status = 6`); `node.job_claim` has only a PK; `node.event` indexes are keyed on `recipient_email` though the id is stored; sweep 1 is an unbounded single-statement UPDATE on every claim and every user read | `05:173-174`, `05:177`, `05:186-187`, `05:345-365` | Add the missing indexes (including on the `user_id` columns), batch the sweep, and state `lock_timeout`/`statement_timeout` per `Coding - PostgreSQL.md` |
| H22 | `owner_waiting` omits most fit predicates (GPU, `allowed_node_ids`, hand-back hold, trust, `requires_write`, memory minimum), so an owner job that can never run blocks every member job indefinitely | `05:257-267` vs `05:273-294` | Share the full condition between `owner_waiting` and `next` (as the comment in `05:263` already promises) |

### 5.3 Workflow and interruptions (H23–H27)

| Id | Finding | Evidence | Fix |
|---|---|---|---|
| H23 | `SaveCheckpointAsync` semantics don't apply to steps: "saves a checkpoint only after the writes it describes have returned success", but a step has no network and uploads outputs only at completion | `16:136` vs `18:62-66` | Define what a step may checkpoint (in-progress work in its scratch folder) and when, or remove the member from `INodeStepContext` |
| H24 | Quota reservation uses "the step's declared output limit", a manifest field that does not exist | `18:142` vs `18:77-80` | Add `limits.outputBytes` (or similar) to the manifest schema and the quota rule |
| H25 | Artifact identity is ambiguous: "Id: SHA-256 of the stored bytes" where stored bytes are gzip — recompression breaks "the same bytes are one artifact" and memoisation keys; a File-kind upload colliding with an Object upload on one hash leaves the kind/`type_names` undefined | `18:101-105`, `18:325` | Hash the **uncompressed** content (or canonical gzip with fixed settings), and state that a hash's kind is fixed by its first upload and checked on every later one |
| H26 | "No node request may take longer than 90 s" contradicts "a 50 MB download at 1 Mbit/s (7 minutes) succeeds" | `16:355` vs `16:298` | Reword to "no node request may wait longer than 90 s **for the first response byte**" |
| H27 | Notifications contradict themselves: workflow jobs "write no events of their own, neither from §3.3 nor the started and ended rows of §3.2", yet the sweep writes "machine went offline holding a job" and "job cannot start" per job with no workflow exclusion — 50 Warnings for a 50-job map | `17:125` vs `17:52`, `17:228-231` | Exclude workflow jobs in the sweep's per-job rows (they have the workflow-level "stuck" event, `17:121`), or aggregate one event per machine/workflow |

### 5.4 Web, tray, installer (H28–H32)

| Id | Finding | Evidence | Fix |
|---|---|---|---|
| H28 | The Share dialog and its relay body omit `role` (`{ nodeId, email, allowUserPackages, maxJobMinutes }`) though upstream takes `{ email, role, … }` — co-owner invitations (D53) are unimplementable | `10:215-216`, `10:401` vs `04:394`, `15:59` | Add `role` to the dialog and the relay body; add promote/demote controls to the member list |
| H29 | `Leave` cannot obtain its `accessId`: the access list is Owners-only and the member's field list (`15 §7`) has no `accessId` | `10:86`, `10:126` vs `04:393`, `15:176-183` | Return the caller's own `accessId` in `GET node/user/nodes` for shared machines (or add a route) |
| H30 | "Pause the machine for everyone" is an owner capability with no route, and it contradicts "the local switches stay at the machine; they belong to the machine, not to an owner" | `15:18` vs `15:28`, `10:386-418` | Either drop the capability from `15:18` or add the route and restate the local-switch rule |
| H31 | Activity promises a `category` filter no route carries | `10:253` vs `04:409` | Add `category` to the events route (relay and upstream) or remove the promise |
| H32 | `Update when idle` is promised by the installer but exists in no settings row; `UpdateChannel: beta` has no beta production process | `09:91`, `08:88-103`, `09:28-29` | Add the setting to `08 §5` and its window, and either document a beta channel or remove it from the tray |

### 5.5 Cross-document and summary (H33–H35)

| Id | Finding | Evidence | Fix |
|---|---|---|---|
| H33 | README's one-page summary overstates posture: "a key that cannot be copied off it (TPM where present)" is false for software-key machines; the broker, sharing and checkpoint machinery are presented as current design though they are deferred or pilot-absent | `README:45`, `README:53-54`, `README:57-59`, `README:62` vs `13:45`, `07:41`, `18:97`, `13:60`, `16:142` | Add phase qualifiers ("shipped in phase 3", "built when the first `kind: task` package needs it") and soften the key claim to "TPM-backed where present; a software key is export-refused but recoverable by an administrator" |
| H34 | The decision log an implementer is told to read first contains superseded names (D15/D50 "AI Integration", `SettingsAI`, `/settings/ai` vs D51's rename), and the Q1/Q24 answers repeat them | `13:23`, `13:58-59`, `13:91`, `13:114` vs `DiGi.Node/README.md:21` | Mark superseded text inline (as D51 already does) and fix the two answers; or restate the tab names only in D51 |
| H35 | Requirements (`01`) still describe the pre-decision model: F4 has "a C# or Python script (as text) … run through DiGi.Scripting", and the glossary has no `step`, `workflow`, `artifact`, `tool package` entries | `01:28`, `01:83-103` vs `13:11`, `13:35-38` | Update F4 to packages/`INodeStep`, and extend the glossary; state the `Job`-vs-`step` relationship |

---

## 6. Rejected and downgraded — do **not** "fix" these

| Claim | Verdict | Why |
|---|---|---|
| `json-tree.js` is an XSS sink for result JSON | **Rejected** | The real library states "Values are always written with textContent: the data is never parsed as HTML"; its single `innerHTML` builds a static SVG icon from a fixed map. Verified in the workspace. |
| "PostgreSQL does not allow `FOR UPDATE` in an inlined CTE" | **Rejected** | The skip-locked CTE → `UPDATE` pattern is valid and standard. The real defect is the missing *node-row* lock (C5). |
| "The resume window is unreachable" | **Rejected** | It conflates the 10-minute `Interrupted` window with the 24-hour `Queued` take-back; `05:367-376` handles both in one `CASE`. |
| "Gate check 1 needs checkpoints the pilot doesn't have" | **Rejected** | The gate runs "with the canary package (a long-running variant that saves checkpoints)" (`12:42`); `16:142` explicitly accepts no-checkpoint re-runs for the pilot. |
| `complete` from a stale claim is a design hole | **Downgraded** | Deliberate and tested: "a `complete` from the old claim while a new claim runs → `Succeeded` and `CompletedElsewhere` for the new claim" (`16:391`). Only T27's absolute wording is wrong — fix `07:62`, not the protocol. |
| A node lying about its hardware | **Downgraded → Medium** | A node only receives jobs it is entitled to; harm is bounded by T24/T28. Worth a sentence in T28, not a redesign. |
| Job token "no absolute cap" | **Downgraded → Medium** | Bounded by lease + owner access + wall clock (`04:336-338`). |
| Log lines "retained indefinitely" | **Downgraded → Low** | Count cap exists (2,000, `04:437`); only a time-based TTL is unstated. |
| Server key's public half unspecified | **Downgraded → Medium** | `07:194` specifies a release-key-signed key list; the gap is that `06:53` never mentions it (and fail-closed on an unknown key id is unstated). |
| `beta` channel with no feed | **Downgraded → Low** | `09:68` serves `releases.<channel>.json`; only the beta production process is missing. |
| Job creation has no `subject` field | **Downgraded → Medium** | The subject is derivable from the credential type (`19:137`), but that derivation is nowhere stated. |

### 6.1 Medium and Low (verified, compressed) — fix in batches

- **M1** CSRF enforcement location self-contradictory: "the relay … nothing else: no check … lives only here"
  vs "every state change keeps the JSON-only CSRF defence" — no component validates `Content-Type`/SameSite.
  `10:383`, `10:119`
- **M2** `returnUrl` has no validation rule (open redirect). `10:33`, `10:375`
- **M3** Tray toasts are XML payloads with no encoding rule for event text containing other users' names.
  `08:30`
- **M4** `settings.json` holds the security-relevant consent (`ApprovedAccess`, `AcceptSharedJobs`) with no
  integrity protection; state whether same-user tampering is in scope. `08:86`, `15:78-80`
- **M5** Manifest `files[].path` is extracted with no traversal/absolute-path rule. `06:33`, `06:270`
- **M6** The broker's route matching is specified only as a security fact ("path traversal, encoded slashes,
  absolute URIs", `07:277`), not in the broker's own design section. `06:117`
- **M7** `resume` counts an attempt but `maxAttempts = 1` for non-idempotent packages — a single power cut
  expires a job the user expects to resume. `04:314`, `04:355`
- **M8** State diagram has no `CancelRequested → Succeeded`/`Claimed → Succeeded` edge though `16 §3` accepts
  completes in those states. `05:219-225`, `16:181-183`
- **M9** Hand-back attempt bookkeeping is half-specified (only the sweep decrements; the direct edges don't).
  `05:338-339`, `05:361`
- **M10** `checkpointSeq` restart behaviour unstated: how does a restarted tray learn the current sequence?
  `16:140-141`
- **M11** Uninstall's `DELETE node/nodes/self` cannot authenticate after the tray is killed (session is
  memory-only). `09:112-114`, `08:111`
- **M12** A tray cancel by a non-owner at the PC is reported to the member as "Cancelled by the machine's
  owner". `08:73`, `15:188-189`
- **M13** Per-subject AI rules rely on a subject the tool "sends", but the job-creation contract has no such
  field and the credential→subject derivation is undocumented. `19:14`, `04:407`, `19:137`
- **M14** "Ask" for cancel actions has no waiting-request state (only job creation has `AwaitingApproval`).
  `19:27-28`, `19:99-107`
- **M15** "Pause all AI models" and later tightening don't stop jobs already created (rules are re-checked
  only on approval). `19:54-55`, `19:103-105`
- **M16** Consents and "What this job did" still describe the broker write model that stage 1 removed.
  `17:154-158`, `17:173`
- **M17** Long-poll `wait` has two documented defaults (25 s and 10 s). `16:260`, `16:373`
- **M18** The stage-2 sample script uses `context.Input` and `context.Gis.…Async`, which `INodeJobContext`
  does not have. `06:248-250`
- **M19** `NodeStepResult`/output-count behaviour unstated (declared output never added; `count: "one"`
  mismatch). `18:59-62`, `18:275-279`
- **M20** 18 §13 vs the roadmap disagree on when the pilot's server steps are built; no issue builds the
  pilot's run UI. `18:428`, `12:33`, `12:47`, `11:118-124`
- **M21** Delivery of offline outputs on shared machines is cross-account or impossible (which session?).
  `16:188`
- **M22** File artifact names are unvalidated (path traversal on `SingleFileAsync` materialization). `18:105`, `18:276`
- **L1** `digi_node_`/`digi_job_`/`digi_pat_` redaction misses `deviceCode`, `userCode`, `challenge`,
  `signature`. `07:54`, `04:51`
- **L2** `userCode` and the pairing `code` travel in URL query strings (history, `Referer`). `04:40`, `10:47`
- **L3** `GET node/user/events` has no `take` cap; `events/read` has no stated ownership filter. `04:409-410`
- **L4** Control-character stripping is specified only for model-facing output, not for web/tray/log text.
  `07:63`, `04:150`
- **L5** One `[MediumSkippableFact]` row packs ~20 interruption assertions. `16:391`
- **L6** Gate check 6 ("whether Windows signs the user back in … recorded either way") is a measurement, not
  a gate. `16:405-406`
- **L7** D63 says "eight rules" but lists five. `13:71` vs `20:27-36`
- **L8** Phases 3–5 carry no acceptance criteria though the README's reading order promises them.
  `documentation/README.md:26`, `12:55-66`, `12:84-101`
- **L9** `@node_older_than_24h` is computed from `node.created_at`, so a rotated key does not restart the
  clock (and a long-paired machine keeps its age). `05:315`

---

## 7. Guideline alignment (`14`) — findings and fixes

**Correctly covered (verified rule-by-rule):** Host Dependencies · Project Setup · GIS Administrative Data ·
Access Tokens (modulo a stated deferral) · PostgreSQL Distributed Queue Processing (core rules) · General
(except the stale example) · AI Assistant (except H2) · Automatic Tests (layout, duration classes,
`*_Test.conf`) · XML Documentation · GitHub issue/label/sub-issue/branch rules · Scripts · Guidelines
Propagation · Browser Testing · Deployed WebAPI (with its stated §5 deferral).

**Overstated or wrong:**

| Id | Row | Problem | Fix |
|---|---|---|---|
| G1 | `14:18` Simple Authorization | Claims "constant-time compare; fail closed" — neither `FixedTimeEquals`, the fail-closed factory, the deny-by-default conf nor denial facts appear anywhere; and "release publishing (`node/admin/...`)" does not exist (only `POST node/admin/packages`, `06:334`) | Add the four rules to the design (or mark the row `planned`), delete "release publishing" |
| G2 | `14:20` AI Assistant | "Every node route needs a signed-in account" — pairing/session/challenge routes are anonymous by design | Reword to "every *user* route needs a signed-in account; pairing and session routes are anonymous and rate-limited" |
| G3 | `14:17` WebAPI Contracts | Lists `InitializeAsync`, one public constructor, `ControllerActivation` facts as met; the design never mentions `InitializeAsync` | Add `Modify.InitializeAsync(this IServiceCollection)` and the activation fact to the design (issue 1.3), or mark `planned` |
| G4 | `14:14` Background Tasks | Stale after Q3: the pilot is `SolveStep : INodeStep`; conflates `ReportableBackgroundTask` with `CancelableBackgroundTask` | Rewrite the row around `CancelableBackgroundTask` and the cancel rules `04:374` already cites |
| G5 | `14:9` Coding - General | `TODO [NodeAspNetFallback]` for "the ASP.NET fallback of Q3" — Q3 answered "neither" (`13:93`) and no such marker exists | Replace with a real example or drop it |

**Missing rows:** `Coding - Performance.md` (the benchmark package, P0 report and parity fact are performance
work) and `GitHub Wiki.md` (wiki on, sync workflow planned). Nine index entries have neither a row nor an
exclusion (Geometry, ComputeSharp, Grasshopper, YOLO, Laya, WebAPI GLTF, References, Task Prompts and
Settings, Workspace Setup) — add a `## 5. Not applicable` section so `14:3`'s "every AI Guideline that
applies" can be audited.

**Presented as met but deferred:** `IJobTokenValidator` (`12:23` defers it) · the Serialization **copy
assertion** (only `SerializationCheck` is scheduled) · PostgreSQL timeouts/token-forwarding/`await using`/
missing-table rules (3 of 6 listed addressed) · WPF cancel-on-Closed/STA/off-screen facts · the AI per-user
turn/token budget (`Coding - AI Assistant.md` §budget rule).

**Structural fix:** add a **Status column** to every row of §1 (`met` / `planned` / `deferred` /
`not applicable`) so future reviews can audit it mechanically.

---

## 8. Recommended order of work

1. **`05` SQL/schema reconciliation** — C3, C4, C5, H15–H22. Nothing can be built until the claim statement
   is true and the schema supports it. Add the promised facts at the same time (concurrent claims, e-mail
   change, disabled package).
2. **Session authority** — C1, C2, H4, H5, M11, M13: one pass over every route a `digi_node_` token can call,
   then restate `07:41` as an explicit list.
3. **Artifact typing and upload limits** — C6, C7, H24, H25, M22.
4. **`14` re-audit** — G1–G5 plus the Status column.
5. **Roadmap repair** — C8, C9, M20, L8 — before any issue is created (`12:9-11`: they are still proposals).
6. **Security-document corrections** — H1, H8–H13, plus T27's wording (§6 row 5).
7. **Self-contained batches:** web UI (H28–H31, M1–M2), installer/tray (H32, M3, M4, M11), notifications
   (H27, M16), README and decisions (H33–H35, L7).

## 9. Where the numbers came from

- Six independent read-only review agents over disjoint document sets, plus three local-model adversarial
  passes (`07`, `04`, `05`) run one section at a time with the thinking budget on and bounded output.
- Two independent methods agreeing on a finding (the claim SQL and the schema mismatch were found by both the
  agent and the local model) was treated as strong evidence; disagreements were resolved by the parent
  reviewer reading the source.
- Mechanical gates: all 40 README links/anchors resolve; `mdcheck` reports every document valid (one H1,
  balanced fences, clean tables and anchors).
