# Documentation Review (round 2) — 2026-12-18

A second full review of the DiGi.Node design documentation, made after the fix round (commits `fac7cbd`,
`37bba20`, `acbfa94`, `010255a`, `ad4a12c`; reviewed at `ad4a12c`) so that another model can implement the
remaining fixes. The first review is [2026-12-18 - Documentation Review.md](2026-12-18%20-%20Documentation%20Review.md);
its findings are **all closed** (§1) and must not be re-opened.

> **How to use this document.** Each finding has an id (`N1`, `N2` …), the evidence with line numbers **as of
> commit `ad4a12c`**, and a concrete fix. Line numbers drift: re-locate quoted text by its wording. Most
> findings are contradictions *between* documents or stale scope definitions — the fix is to make one statement
> true everywhere, not to redesign anything. §6 lists claims that were **refuted** during verification; do not
> "fix" those.

> **Portability:** all paths are relative to this folder. No machine paths.

## 1. The fix round: verified closed

| Track | Result |
|---|---|
| Round-1 security findings (C1–C9, H1–H14) | 22 of 23 FIXED; C1 replaced by a stronger control (D77) |
| Round-1 implementation findings (H15–H35, M1–M22, L1–L9, G1–G5, §7) | 57 of 57 FIXED |

Notes worth keeping as they are:

- **C1 (key rotation)** is better than the review asked for: the rotation is signed by the **old key**
  (`04:84`), which a copied session token cannot do and which an unattended tray can always produce (the
  review's fresh-session requirement would have been unmeetable there). The pending-rotation denial of service
  is gone ("a new call signed by the old key replaces the pending one", `04:86-88`) and owners are notified.
  Only cosmetic residue: the rotation event is severity Info with "Security from a new country"
  (`17:58`), not Security per rotation. **Optional, Low.**
- **C2 (consent)**: "Consent can be withdrawn without a signature, never given" (`04:158`) with the
  `digi-node-consent` purpose prefix (`04:155`) and the stored-column rule (`05:106`). One residual wording
  defect survives — see **N3**.
- **C5 (claim lock)**: `SELECT … FOR UPDATE` on `node.node` as its own statement before the others
  (`05:313`, `05:324-326`) plus the concurrency fact (`05:425`).
- **H25/M22 (artifacts)**: id is now `SHA-256 over the kind and the uncompressed content`, with
  `stored_sha256` for the compressed blob (`18:104-107`, D80) — clean resolution.
- **`14`** gained the Status column (`met`/`planned`/`deferred`) and `## 5. Not applicable` for the nine
  unlisted guidelines; G1–G5 are corrected.

## 2. Critical — authorization surface (N1–N2)

### N1 — `node.run` is defined three different ways
- **Evidence:** `10:383` and `19:167` define the scope as "`POST node/user/jobs`,
  `POST node/user/jobs/{id}/cancel`, and every `node.read` route". `18:208` says a workflow is "submitted from
  the web page, the Assistant (stage 3) or **a `node.run` token** (D61)", and `17:124` has the event "A
  workflow was started … or by a **token**".
- **Risk:** implemented per `18`, a token can expand a `map` workflow into thousands of jobs **outside** the
  AI permission rules and per-subject limits of `19` ("Each checks the rules of §4" attaches only to the
  routes in the `10:383` list).
- **Fix:** either add `POST node/user/workflows` to the `node.run` scope in `10:383` and `19` and state that
  workflow submission counts against the subject's limits (5 active, 20/hour) with its own submission cap, or
  remove workflow submission from what a token may do. Whichever is chosen, `17:124`, `18:208` and the
  route tables must agree.

### N2 — `node.read`'s route set differs between `10` and `18`
- **Evidence:** `10:382` lists exactly seven routes (`nodes`, `nodes/{id}/fit`, `packages`,
  `packages/{id}/fit`, `jobs`, `jobs/{id}`, `events`); `18:285` marks `GET node/user/workflows/definitions`,
  `GET node/user/workflows…` and `GET node/user/workflows/{id}` as "**R** = a `node.read` token may call it".
- **Risk:** a leaked `node.read` token's readable surface is ambiguous, and `node.run` "includes every
  `node.read` route", so the ambiguity doubles.
- **Fix:** one canonical scope list in `04 §6` (which already claims "its names are a contract"), referenced
  by `10:382-383` and by `18:285`; mark the workflow routes explicitly as in or out of `node.read`.

## 3. High (N3–N10)

### N3 — `@accept_shared_jobs` provenance is the wrong source
- **Evidence:** `05:106` (column) "Set to `true` only by a consent signed with the node key … the heartbeat
  can only set it to `false`" vs `05:441` (claim parameter) "`@accept_shared_jobs` and `@owner_jobs_first`
  **come from the node's last heartbeat** (its local settings, [08 §5])"; `04:200-202` states the intent.
- **Risk:** an implementer binding the parameter to the heartbeat body reopens the round-1 C2 hole (a node
  self-granting shared-job consent).
- **Fix:** one sentence: "…come from the node row, which the heartbeat may only set to `false`; never from the
  heartbeat body." Add the fact from C2's fix to the claim facts if not already there.

### N4 — `map` batch artifacts contradict themselves inside one subsection
- **Evidence:** `18:229-230` "A batch artifact is written by the server when it expands the map, so each job
  downloads only its own batch" vs `18:231-233` "…a job's input is the ordered list of its batch's element
  hashes. **There is no batch artifact**, so a different `batchSize` never changes what a memoised element is".
- **Fix:** keep the second (it is the better design and carries the memoisation invariant), delete the first
  sentence and its implication.

### N5 — A stolen session can spend the user's own-API-key money without a DiGi-side bound
- **Evidence:** `23:180` — fresh session only for "Adding, changing or deleting a model and changing the
  default"; chatting (`23:154`: "Messages per account | 60 per hour, 1 at a time per chat", each step up to
  16 tool calls) and **Test** (`23:48`: "It costs a little on the user's account") need none. `23:149`: "The
  daily **token** budget of D107 counts only DiGi's own models". The only bound is advice (`23:53`: "set a
  monthly spending limit at the service").
- **Fix:** a DiGi-side bound (messages or estimated tokens per day per account for own models), a fresh
  session or an explicit confirmation for `Test`, a rate limit on `Test`, and a T36 extension naming spending
  as an asset. Keep the provider-side advice.

### N6 — Third-party data leaves to a provider the user picked, outside the guideline's egress control
- **Evidence:** `23:188` "The chosen service gets the conversation, the results of the tools (GIS data,
  addresses, machine names) and the assistant's instructions" — while tool results also carry other people's
  data (`10:313`: "Event text includes names from machines and other users"; `10:247`: "If they use an AI
  model, the company behind it receives these details too"). The disclosure names only the provider
  (`23:52`), and `Coding - AI Assistant.md` requires "a provider allowlist in its config" for capabilities
  that send new kinds of data — void when every account has its own provider.
- **Fix:** extend the disclosure text to name what goes and whose data may be in it; record the deliberate
  deviation from the guideline rule in `14`'s AI Assistant row (status `deferred`/`deviation`, with the
  reason "per-user providers, D109"); keep D105's legal-text deferral noted next to it.

### N7 — `node.read` includes the full activity feed, Security events included
- **Evidence:** `04:524` marks `GET node/user/events` **`node.read`**; the feed carries Security events (new
  country, rotation to a software key, disputed results — `17:49-58`), while T28's residual says only "a
  leaked `node.read` token reveals the user's hardware and jobs" (`07:63`).
- **Fix:** exclude severity ≥ Security from token reads (session-only), or extend T28's residual to name
  security telemetry. The first is the safer design.

### N8 — A rate limit is cited at its enforcement point but defined nowhere
- **Evidence:** `06:251` "At most 64 KB of source per script, and a **per-user save rate limit** ([04 §8])";
  the limits table (`04:562-587`) has no save/compile row. The same table also omits T4's pairing rules
  ("10 failed approvals per account per hour, then a 1-hour lockout … A code is invalidated after 5 failed
  lookups", `07:39`) and §2.5's session limits ("challenges 30 per IP per minute; sessions 10 per node per
  minute and 60 per hour", `04:138`), and nothing bounds model traffic (`POST node/models/requests/{id}/chunks`).
- **Fix:** one complete table in `04 §8` (save/compile, pairing approvals + lockout + lookups, challenges,
  sessions, model requests/chunks), each row with its enforcement point; point T4 and `06:251` at it.

### N9 — Issue 2.1 cannot be built after its stated blockers
- **Evidence:** `12:82` (2.1: `server.gis.storesolarradiation` with "the 2 % server re-solve", and the signed
  solar workflow) is blocked by "1.14, 1.20" only, but the re-solve needs the separated engine of 2.2
  (`12:83`; D49, `13:58`: "the verifying sink in `DiGi.Node.WebAPI` calls it directly"), and the signed
  workflow maps `digi.solar.buildingradiation` (`18:386`), the package of 2.4 (`12:85`).
- **Fix:** add `2.2` and `2.4` to 2.1's blockers (or split the re-solve into its own issue after 2.2).

### N10 — "Always allow" rules outlive the model that engineered them
- **Evidence:** `19:17` "the Assistant has one set of rules, whichever model answers" (deliberate, D109);
  `19:143` "Always allow" creates a persistent rule; `23:190` "All of it is deleted with the connection or
  the account" covers only the connection row.
- **Risk:** a hostile own model social-engineers one `Always allow` and keeps unattended runs after it is
  deleted.
- **Fix:** store the creating subject/model on a rule; deleting a model offers to revoke the rules created
  with it; add the residual to T37 (`07`).

## 4. Medium

| Id | Finding | Evidence | Fix |
|---|---|---|---|
| N11 | **Re-pairing inherits grants with no threat row.** "Replace an existing machine" hands "the old row's name, history and access grants" over with no proof of the old key and no stated selector for *which* row is replaced. User approval gates it (not an unauthenticated takeover), but a tricked pairing approval (T3) escalates into inheriting the old machine's member grants | `04:96-100` | Require the user to pick the old machine explicitly on the approval page; state the selector; add a sentence to T3 |
| N12 | **`GET user/models/{id}/secret` is not closed to models and not fresh-session** — against `19:63`'s own "a route that is closed to models answers 403 `NotForModels`" rule (it excludes the Assistant header only "on the routes that change something") | `23:220` | Extend the model-closed list to this route; add fresh session |
| N13 | **Relay contradiction across three documents.** "The relay adds the `Bearer` header and renames the path, nothing else" vs "The relay … encrypts the key before it passes it on" vs rule A1 in `20`; the relay table has no `user/models` rows at all | `10:401`, `23:221-222`, `20:29`, `10:412-448` | One statement of what the relay may do (and its one exception), plus the missing rows |
| N14 | **Routes the feature needs are missing from the contracts:** the model-list fetch and the `Test` run (`23 §11` table), `POST node/user/scripts/validate` and `GET node/user/pairings?userCode=` (relay rows in `10` with no `04` entry — and `04:4` says route names are a contract), and no relay rows for the artifact routes (`18:293-296`) | `23:210-218`, `10:418`, `10:425`, `04:535`, `10:413-448` | Add the routes to `04` and the relay table, or remove the relay rows |
| N15 | **The operator-paid chat opens before the per-user turn/token budget exists** — `19:166` concedes "That budget does not exist yet; it is a condition of phase 5", yet D112 ships beside phase 1 and the guideline wants the budget before opening a host beyond an allowlist | `19:166`, `12:170`, `13:121` | Either bring the budget forward into track M, or state the accepted gap next to D112 and in `14` |
| N16 | **Way B's field allowlist keeps `tools`, `tool_choice` and `model`** — the plug-in vector it cites is not the only one: those fields are how tool definitions reach an OpenAI-compatible server, and `model` lets a possibly compromised local server pick any model on the PC | `23:124-126` | State what the tray forbids beyond fields (e.g. `tools` only from the tray's own allowlist), and that `model` is pinned to the tested model |
| N17 | **A session thief can steer the assistant without adding any model** — T36 frames the thief as one who adds a model; the real bounds are the D107 switch and per-subject limits, and this residual is stated nowhere | `07:71`, `23:180`, `19:146` | Extend T36's residual: "a thief of a session can chat and press Run within the user's own permissions" |
| N18 | **The chunk protocol is unspecified** — `POST node/models/requests/{id}/chunks` has no field list, ordering/deduplication or resume rule; "others wait up to 60 s" has no defined outcome; deletion of a machine or `user_model` mid-turn and a tray update mid-stream are untested | `23:112`, `23:131`, `04:378`, `23:231` | Define the wire shape in `04 §4` (or `23 §11`), the 60 s outcome, and the two teardown cases |
| N19 | **`05` documents none of the new user-side schema** (`user_model`, `users.assistant_access`, `users.assistant_machines`) and §1.1 has no cross-reference to the User side | `23:195-208`, `23:172`, `19:25` | Add the tables to `05 §2` (or a subsection "tables in the user database, owned by User") with their retention and audit rules |
| N20 | **D112 rollout and audit are unchecked** — "An account that uses the assistant today loses it until the operator sets its value", no fact verifies the transition, and `users.assistant_access` changes have no logging rule (unlike D99's "Every change is written to the server log") | `23:173`, `12:170`, `07:293` | A rollout fact and an audit rule for the operator's grants |
| N21 | **Way B retention wording conflicts** — "held in memory only, never in the database or a log" vs "It passes DiGi's server, which holds it as it holds every chat today" | `23:130`, `23:189` | One sentence saying which storage the streamed answer ends in |
| N22 | **Model names are treated as trusted text** — "It shows the models found" and `user_model.model` reach the picker and the Jobs badge (`created_by_model`), with no sanitisation rule, unlike machine names ("truncated, stripped of control characters") | `23:117`, `23:204`, `05:185`, `07:63` | Apply the machine-name rule to service- and machine-supplied model names |
| N23 | **Notification table misses deletion** — "An own AI model was added, changed or made the default" vs "Adding, changing or **deleting** a model … Each is a Security event"; the collection row omits "time of adding, last use and last test" | `17:109`, `23:180`, `17:170` | Add the missing words |
| N24 | **Budget wording clash inside `19`** — "With a user's own model only the message limit counts, not the tokens" vs the Budget row's unconditional "A run by the Assistant also counts against the per-user turn and token budget" | `19:32`, `19:166` | One conditional sentence |
| N25 | **Missing UI states** — Test-in-progress, the 10-model limit, an offering machine going offline mid-chat; and the Test's disclosure is weaker than chat's ("sends the assistant's real instructions" with no destination line) | `23:58-63`, `23:153`, `23:48-52` | Add the states and the disclosure |

## 5. Low

- `12:15` says questions stop at Q60; Q61–Q63 exist (`13:192-194`). — fix the count.
- `NodeJobReason` is listed out of numeric order (`OnBattery = 28 … StoppedByOperator = 27`, `05:191`); with
  "added and never renumbered" this invites a duplicate number. — reorder the list, not the values.
- The 180 s startup grace is "after the service starts, **or after the kill switch is turned on again**" in
  `16:291` but only "after the service starts" in `05:451-452`.
- `abandon`'s state text (`04:375`) omits the non-idempotent `Expired` end that `16:75-76` defines.
- Heartbeat rhythm vs load age: a full node sends "one every **5 s**" (`04:168`) but the load value may be
  "20 s" stale (`04:344`) — reconcile.
- Gzip wording "unpacks it in memory, counts, and throws the output away" (`18:131-132`) implies buffering;
  say the count is streamed and bounded per part.
- `batchSize` means the solver's batch size in `11:48` and the map's batch size in `18:386` — rename one.
- `files.read.user-picked`'s member refusal ("refused at creation", `07:83`) is not in `04:522`'s
  creation-refusal list.
- Ranking's "no score yet" case appears in `10:339` and `04:290` but not in the head-start text (`04:328`).
- Provider error mapping misses 429/5xx, a model removed mid-chat, a truncated tool call (`23:58-63`).
- "The order is the owner's decision (D114). **No issue exists yet.**" sits directly above track M's issue
  table (`12:162-173`) while `23:247` says "The issues are in [12, track M]" — delete one sentence.
- Track M's acceptance needs "both sites" but no M issue touches the `digi.` host (`12:175-176`, `12:170`).
- "The four sweeps of [05 §4]" (`17:255`) — 05 defines five (`05:458-516`).
- Artifact cache cap "default **5 GB**" (`18:137-138`) vs `MaxDataDiskGiB` **50** (`06:159`) — different
  things, same reader; qualify the sentences.
- D57's connection-speed rule ("an unmeasured connection is not held against a machine") is absent from the
  ranking definition the head start uses (`10:339`, `04:326`).
- 2.9 claims "their routes come with 1.3", but 1.3 names only three of the operator routes
  (`12:90`, `12:53`, `04:542-549`).
- 2.8 builds pilot result views ("what the sink stored … Run the missing ones again", D101) without being
  blocked by 2.1/2.4 (`12:89`).
- D114 understates its dependencies ("Cloud models need no DiGi.Node, only issues 1.13 and 1.16") against
  track M's own blockers (`13:123`, `12:168-169`).

## 6. Refuted during verification — do **not** "fix" these

Local-model and agent claims that failed against the source (kept so the next reviewer does not re-raise
them):

| Claim | Why it is wrong |
|---|---|
| "`node.job_claim` has no declared PK or uniqueness" | `05:226` declares "`id uuid` PK (the `claimId`)" in the same prose style as every table in §2 |
| "`@node_disputed` is not applied to `target = 1`" | Documented behaviour: "such a machine gets only jobs that name it" (`05:411`); `07:6` agrees |
| "Sweep 2 can strand a `target = 1` job" | Sweep 4 exists for exactly that ("the package was disabled, or the named machine is gone", `05:496`); a *paused* node is a legitimate wait state |
| "Job tokens can reach `POST node/user/scripts` and compile code" | `04:490`: "A node session token or a job token is refused on all of them" (user routes) |
| "A revoked member's job token keeps reading data" | The token is valid only "while … the job owner still has active access to the claiming node" (`04:400`), checked per call |
| "The consent handshake can loop forever" | The signed `PUT node/access/approved` **records** the consent (`04:155`, `04:380`); the loop only ever produces one request |
| "Key age is not stored, so the 30-day rule is unimplementable" | `05:89` declares `key_created_at` with exactly that rule |
| "The key list is fetched from the server it is meant to constrain" (as a new finding) | The list is signed by the offline release key and its cost is already the documented residual ("at most 90 days later", `07` §5) |
| "The pending key is an unbounded, unrevocable credential" | `05:91`: one pending key, replaced by the next old-key-signed rotation; confirm opens only `rotate/confirm` |
| "Stolen session + `Rotate` = permanent takeover" (round-1 C1) | Fixed by D77: the rotation is signed by the old key, which a session thief does not have |

## 7. Guideline alignment — delta

The round-1 rows (G1–G5) are fixed and the Status column makes `14` auditable. New in this round:

1. **`Coding - AI Assistant.md`'s provider-allowlist rule** ("a capability that sends new kinds of data has a
   provider allowlist in its config") is void for own models — per-user providers (D109). Record the
   deviation in `14`'s AI Assistant row with its reason and the disclosure that replaces it (**N6**).
2. **The per-user turn/token budget** the guideline wants "before opening a host beyond an explicit allowlist"
   is still missing while track M ships next to phase 1 (**N15**). Either bring it forward or mark the row
   `deferred` with the exit condition (as `14:28` already does for phase 5 — make it consistent for M).

Everything else in `14` checked out against the guideline text.

## 8. Suggested order of work

1. **Scope truth** — N1, N2, N7: one canonical route/scope table in `04 §6`, then `10`, `18`, `19`, `17`
   point at it. This is the only authorization-surface class in the round.
2. **One-liners with a hole behind them** — N3 (`05:441`), N4 (`18:229-230`), plus the §5 wording drift.
3. **Own-model feature** — N5, N6, N10, N12, N13, N14, N16, N17, N18, N22, N25.
4. **Limits and roadmap** — N8 (one table), N9 (blockers), N15/N20 (budget and rollout), then the §5 roadmap
   items — before any issue is created.

## 9. Gates at the time of this review

- Every internal link and anchor resolves: 1,097 links, 887 anchors across 25 files (checked with GitHub's
  slug rules: punctuation stripped, spaces to hyphens **without** collapsing, underscores kept).
- `LocalModelServer.ps1 mdcheck`: every document valid (one H1, balanced fences, clean tables and anchors).
- Six independent review agents over disjoint document sets, four local-model adversarial passes (`23`, `05`,
  `04`, `07`), and parent verification of every Critical and High claim against the source.

## 10. Outcome (added after the fixes, 2026-12-18)
All findings were checked against the source again. N1–N25 and the list of §5 are worked into the documents, except for the differences below. What was a design
choice is recorded as D115–D120 in [13](../13%20-%20Decisions%20and%20Open%20Questions.md), and the owner accepted all six on the same day.

| Finding | Done differently, and why |
|---|---|
| N1 | Workflows were added to `node.run`, because D61 and D87 already count a token's workflow. A workflow had no state to wait for an approval, so it also got `AwaitingApproval` with an approve and a deny route (D115) |
| N9 | Only adding the blockers 2.2 and 2.4 would have made a circle: the tile type came from 2.1, and 2.4 needs it. The tile type now comes with 2.2. 2.8 also waits for 2.1 |
| N12 | The route is closed to models, also to the assistant's general endpoint tool, which may otherwise send any `GET`. **No fresh session:** the web server calls the route for every message, so each chat would stop one hour after the sign-in |
| N15 | The budget was brought forward into issue M4 instead of accepting the gap (D116) |
| N16 | No list of allowed tools in the tray: each new assistant tool would need a tray release, and a function entry runs nothing on the PC. The tray accepts only tools of the type function and only models the user ticked (D119) |
| §5, D114 | Not an understatement: 1.13 and 1.16 are the only blockers from outside track M. The sentence now says so |
| §5, track M on both sites | `digi.digiproject.uk` has no assistant yet, so the acceptance covers the chat on `gis.` and the Settings card on both sites. The rest belongs to DiGi.WebAPI.UI#5 |
| §1, C1 (optional) | Left as it is |
