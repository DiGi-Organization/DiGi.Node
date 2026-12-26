# 07 — Security

> [!CAUTION]
> **DiGi.Node is a remote code execution system by design.** Whoever can put a job in front of a node runs code on a
> user's computer. Every control below exists so that "whoever" is only the machine's owner, and so that the code can
> touch only what the job needs. On a shared node ([15](15%20-%20Shared%20Nodes.md)) "whoever" widens to accounts the owner
> invited **and** the person at the machine allowed, and the code still runs only in the sandbox. A rule that holds only because a web page, a prompt or a manifest asks for it is not a
> control. Controls are enforced by the node's own code and by the operating system.

## 1. Assets and actors
| Asset | Why it matters |
|---|---|
| A user's machine: files, browser sessions, other credentials, LAN | The highest stake. A takeover is a personal compromise, not a DiGi incident |
| The node key and its session tokens | The key (non-exportable, TPM where present) proves the machine; a 15-minute session token lets its holder claim the owner's jobs and look like the node (D37) |
| The job token | Lets its holder call data routes as the owner, within the job's capabilities, for minutes |
| Shared DiGi data (`building_solar_radiation`, …) | Read by every user. Poisoning it harms everyone |
| The release signing key | Lets its holder push code to **every** node |
| The server signing key | Lets its holder sign user packages, which run only in the sandbox |

| Actor | Capability assumed |
|---|---|
| Internet attacker | Can reach every public route, can phish users |
| Attacker with a stolen DiGi session or password | Everything the user can do on the web |
| Malicious or careless script author (the user, or a model in stage 3) | Writes arbitrary C# that will run |
| Member of a shared node | Queues jobs on a machine they do not control ([15](15%20-%20Shared%20Nodes.md)) |
| Owner of a shared node, as seen by a member | Administers the machine where the member's job runs: can read its memory and job folder |
| Prompt injection (stage 3) | Text in GIS data, files or chat steers the model's script |
| Compromised API server | Controls the database, the job queue and the online server key |
| Malware already on the user's machine | Out of scope as an attacker: it already owns the machine. In scope as a thief of node secrets |

## 2. Threats and mitigations
Risk = likelihood × impact before mitigation (H/M/L). "Residual" is after mitigation.

| # | Threat | Risk | Mitigations | Residual |
|---|---|---|---|---|
| T1 | **Server compromise pushes malicious code to every node (botnet)** | H × catastrophic | System packages need the **offline release key**, so a compromised server cannot sign them. User packages signed by the online key run **only in the sandbox** (no network, no files). A user manifest carries its owner's account id, and a node refuses one whose owner is neither an owner of the node nor an account approved at the machine: this stops a bug from crossing tenants, though not a server that forges the field. Nodes reject unsigned or wrongly-signed packages before loading anything. The capability ceiling per trust level is compiled into the node, not read from the server (§3). The server key sits in a separate signer process whose identity alone can read it, not in the API worker (§5) | L: an attacker can burn CPU in the sandbox or write junk through the owner's own data routes |
| T2 | **Stolen account runs code on the victim's machines** | M × H | Sandbox, as in T1. Stage 2: **first-run confirmation in the tray** for every new user-package hash ("Run 'X' from your account? Capabilities: gis.read"). The tray records approvals locally, per hash. A changed hash asks again, and no server flag can mark a package approved. The optional `AutoApproveOwnScripts` is a local setting only. The node cannot tell the owner's script from one an account thief saved, so turning it on accepts that risk, and the setting says so. Pairing and deletion need a fresh session. A Security event on a new script and a new pairing (feed, bell, tray; e-mail once turned on, D40). The operator stops one account with a new password and "Disconnect all machines of this account" (D104, [04 §5.2](04%20-%20Node%20Protocol.md#52-stopping-one-account-d104)) | L–M: with auto-approve on, sandboxed code runs |
| T3 | **Malicious pairing (attacker's code, victim approves)** | M × M | The harm is data, not code: the victim's jobs, with their inputs, would run on the *attacker's* machine, and the attacker gains no code execution on the victim's. Controls: a **Security event on every new pairing** (pinned in the bell until read, a toast in the tray; e-mail once turned on, D40), with a one-click "This wasn't me" that revokes the node. Without e-mail a user away from the site learns of it at the next visit, so the 24-hour rule below carries more weight until then. A job that does not name its machine goes only to nodes **paired more than 24 h ago, through a grant older than 24 h** (own and shared machines alike, [05 §4](05%20-%20Database.md#4-claim-sql-shape)); a machine the user picked explicitly has no such wait. The approval page shows the machine name, OS and request country, and a single-use 10-minute code. **"Replace an existing machine" would also hand the old machine's member grants to the attacker:** the user must therefore pick the old machine from a list where nothing is chosen beforehand, the page names who can use it, its consents start again, and every owner gets a Security event (D118, [04 §2.2](04%20-%20Node%20Protocol.md#22-re-pairing-and-reinstall)). The 10-node cap applies | L–M |
| T4 | **Pairing-code brute force** | L | 8 characters from a 31-symbol alphabet (≈ 8.5 × 10¹¹ combinations) and a 10-minute life. Approval needs a signed-in user. Limits ([04 §8](04%20-%20Node%20Protocol.md#8-limits-enforced-in-code-not-by-prompt)): 10 failed approvals per account per hour, then a 1-hour lockout with an alert to the account; 10 pairing starts per IP per hour; a global budget with an alarm to the operator ([17 §3.6](17%20-%20User%20Information%20and%20Notifications.md#36-operator-alarms-d92)). A code is invalidated after 5 failed lookups against it | Negligible |
| T5 | **Sandbox escape** (an AppContainer or kernel bug) | L × H | Job Object limits; child processes inherit the container's token and the Job Object, and the manifest's `resources.processes` caps them (§3, `process.spawn`; none by default, never for user packages); only Windows 11 versions that still get security updates receive jobs, with a warning when the last update is older than 60 days (D90, [09 §6.1](09%20-%20Installer%20and%20Updates.md#61-supported-windows-d90)); the startup canary (§4.3) catches a broken sandbox before any job runs | L |
| T6 | **Node identity theft** (malware, backups, a shared PC) | M × M | **Proof of possession from phase 1 (Q4, D37):** the node key is a non-exportable P-256 key, TPM-backed where present, created at pairing; the server holds only its public key. Nothing usable is stored on disk: the 15-minute session token lives in the tray's memory, so a backup or a copied data folder holds no secret ([04 §2.5](04%20-%20Node%20Protocol.md#25-session-tokens-proof-of-possession)). The worker never sees the key or the session token. **Key rotation is enforced by the server:** a session of a key older than 30 days opens only the rotate routes. Revocation by deleting the machine ends its sessions at once. **A session token alone can do exactly this:** send heartbeats, claim jobs for this machine (with their inputs), report on jobs it holds, upload their outputs, download their packages, read the machine's events and access list, and switch sharing **off**. It cannot rotate the key, give consent for shared jobs or approve an account, or remove the machine: those need a signature by the node key ([04 §2.6](04%20-%20Node%20Protocol.md#26-actions-that-need-the-node-key)). It opens no user route, so it cannot read the user's other data, create jobs or pair. Use from a new country raises a Security event | L: malware on the machine can use the key while it is there (out of scope, §1); administrator malware can extract a **software** key, not a TPM key |
| T7 | **Job token abuse** (leaked from the broker, a log or a dump) | L × M | 15-minute life, bound to the job's lease, capability-scoped. Never written to logs (Serilog templates log ids and hashes only). Dropped when the job ends | L |
| T8 | **Result poisoning of shared data** | M × H | **Decided (Q6, D38):** nodes hold no write capability on shared tables; only server sinks write them (D30, [18 §7](18%20-%20Workflows%20and%20Artifacts.md#7-server-steps)). A sink writes only for accounts with the switch "May write shared data" (§6.1, off by default); other accounts get their results as a private workflow output. Every batch, trusted or not, passes a **2 % server re-solve**; a disagreement rejects the whole batch and marks the machine disputed. Rows keep `user_email` provenance (§6) | L: a trusted writer who fakes a few buildings in a large batch may pass the 2 % sample; the existing GIS write routes stay open to every account while `AllowUpdateSolarRadiationData` is on, until their own issue lands ([12](12%20-%20Roadmap.md) 2.7) |
| T9 | **Unsafe deserialization** (`_type` / `System.Type` from network JSON) | M × H | The server and the tray check every `_type` as text against the types the signed manifest lists, before the worker gets the file and constructs an object ([18 §4.4](18%20-%20Workflows%20and%20Artifacts.md#44-types-are-an-allowlist), D159). DiGi.Core also reads a type name in the `ValueType` of a value, which this check does not see: it converts the value to that type inside the sandbox, so the effect stays in the job. `VariableType` no longer carries `System.Type` across the network ([06 §9](06%20-%20Script%20Execution%20and%20Packages.md#9-changes-needed-in-digiscripting)). Size caps before parsing | L |
| T10 | **Update channel hijack** (fake update, malicious server, downgrade) | L × catastrophic | Velopack feed only over HTTPS from a fixed host. Releases are **not** Authenticode-signed for now (Q18, [09 §3](09%20-%20Installer%20and%20Updates.md#3-code-signing)), which does not weaken this: the updater checks every file of the package against the release index (D146). The index itself is signed with the **offline release key** and checked by the tray before it applies anything (§5), so a compromised server cannot ship a tray. **Monotonic versions:** the tray refuses any update to a version lower than or equal to its own. A key list that drops a currently trusted release key is refused unless it is signed by that key | L |
| T11 | **Denial of service on the user's machine** (fork bomb, memory, disk, CPU), also by several jobs together | M × M | A **budget Job Object** caps all jobs together (CPU hard cap, memory backstop); each job's nested Job Object holds its reservation (memory limit, its own cores, active-process limit from the manifest), wall clock; the claim reserves before it starts a job; the tray stops claiming and interrupts the newest job under memory pressure ([06 §3.2](06%20-%20Script%20Execution%20and%20Packages.md#32-machine-budget-and-concurrent-jobs)). Scratch folder quota checked by the tray (disk usage polled; job killed above the cap). "Only when idle" and "Pause" in the tray | L |
| T12 | **Denial of service on the server** (job spam, compile spam, heartbeat floods) | M × M | Per-user limits ([04 §8](04%20-%20Node%20Protocol.md#8-limits-enforced-in-code-not-by-prompt)); compile endpoint gated (one compile at a time per user, 10 s CPU, 64 KB source, [06 §4.0](06%20-%20Script%20Execution%20and%20Packages.md#40-the-compile-service)); `nextHeartbeatSeconds` back-pressure; nginx rate limits | L |
| T13 | **Cross-tenant access** (user A's node gets user B's job or data) | L × H | Every query filters on the account id, never on the e-mail address, which is only a display copy ([05 §1.1](05%20-%20Database.md#11-the-account-key-and-the-user-directory)). The claim joins the job owner to an **active access row** of the claiming node ([05 §4](05%20-%20Database.md#4-claim-sql-shape)): the owner's row, or an accepted, unrevoked member grant, with `AcceptSharedJobs` on at the machine. Job tokens resolve to the job owner only. Facts: another user's job, node and package answer 404; a revoked or unaccepted grant claims nothing; a member sees no other member's jobs | L |
| T14 | **Prompt injection makes the model write harmful code** (stage 3) | H × M | The model is never a boundary (`Coding - AI Assistant.md` §1). Stage-3 scripts are user packages: sandbox, capabilities declared and **confirmed by the user** before the first run, no auto-approve for model-written packages | L–M |
| T15 | **Data exfiltration by a script** | M × M | No network in the sandbox. HTTP only through the broker, to the fixed host, on allowlisted routes. Results capped and stored only in the owner's job row. **The channel is bounded, not closed:** a script can still encode data into results or into writes on allowed routes. The broker caps requests per minute and bytes per job per write route, and logs every write (route, size, status) to the job log. Write routes keep their own content validation | M |
| T16 | **Local privilege escalation through the installer or updater** | L × H | Per-user install under `%LOCALAPPDATA%`, never elevated. No Windows service. The updater runs as the user. No writable directory on the machine-wide `PATH` | L |
| T17 | **Supply chain** (a malicious NuGet version inside a system package) | L × H | Packages pin exact versions and hashes. Publish-time closure check. Library packages reviewed when bumped. NuGet lock files (`RestorePackagesWithLockFile`) in package projects | L |
| T18 | **Replay or forgery of node traffic** | L | TLS. Session tokens are bearer tokens over TLS only, valid 15 minutes; a session needs a fresh single-use server challenge signed by the node key, with a per-purpose prefix, so a captured signature cannot be replayed ([04 §2.5](04%20-%20Node%20Protocol.md#25-session-tokens-proof-of-possession)). Owner and lease checks on job transitions (the job's current `claim_id`, from the node that holds it) | Negligible |
| T19 | **Secrets in logs, issues and chat** | M × M | `digi_node_`, `digi_job_` and `digi_pat_` prefixes make leaks recognisable. Logs use templates with ids and hashes. Values without a prefix are never logged by name: `deviceCode`, `userCode`, `challenge`, every `*Signature`, the `Authorization` and `key` headers, and query strings of the pairing page. The tray's "Copy diagnostics" redacts anything with a known prefix and those fields. Text that comes from outside (names, messages, event parameters) has its control characters removed before it reaches a log, the tray or a page, so it cannot forge a log line. Never print a conf (`DiGi/CLAUDE.md`) | L |
| T20 | **Tampering with the local cache** (malware swaps a cached DLL) | L × M | Hashes are rechecked when a file is loaded into a job (memory-mapped hash; about 10 ms per MB). The cache folder is writable by the user, so this protects against corruption and a stale cache, not against malware that already owns the user (out of scope, §1) | L |
| T21 | **The broker as an attack surface** (the sandboxed code's only path into a full-privilege process) | M × H | The broker is a **small, separately tested parser**: a fixed JSON-lines schema, a length prefix and a per-message cap (8 MiB), and unknown fields rejected. Requests are matched against route templates **compiled into the tray**, after normalisation (no `..`, no encoded slashes, no absolute URI, no host). The pipe is the worker's only peer, so pipe ownership is the authentication. The tray **never loads package code** (no package assembly is ever loaded into the tray process). Fuzz facts on the parser. A broker exception kills the job, never the tray | L |
| T22 | **Local IPC of the tray** (single-instance pipe, any loopback listener) | L × M | **No loopback HTTP listener at all.** Pairing uses the browser and the server, not localhost. The single-instance named pipe `\\.\pipe\DiGi.Node.UI-<user SID>` gets an explicit security descriptor (current user only, `PIPE_REJECT_REMOTE_CLIENTS`) and accepts exactly one message, `activate`; its only answer is the running tray's session id. The mutex `Global\DiGi.Node.UI-<user SID>` is taken before the icon exists, so one user never runs two trays on one node key (D44). It is created with a descriptor for the current user only. Another account on the PC could create the name first: the tray then checks the object's owner, and when it is not the current user (or access is refused) it does not start, logs at Error and says "Another Windows account blocks DiGi Node". The same check covers the pipe, which is created with `FILE_FLAG_FIRST_PIPE_INSTANCE`. The effect is a denial of service between people who share a PC, never access | Negligible |
| T23 | **Privacy: operator-side correlation** | L × L | The operator (database access) sees machine names and hardware per account, and could correlate machines across accounts. The data shown is minimal (§7): capacity, never identifiers (no serials, MACs or disk ids), and free disk rounded to GiB. Revoked nodes are deleted after 30 days. Only a coarse country is kept, never the IP | L |
| T24 | **The owner of a shared node reads or misuses a member's job** (inputs, results, the job token in the broker's memory) | M × M | Cannot be prevented on a machine the owner administers, so it is **disclosed** at acceptance ([15 §8](15%20-%20Shared%20Nodes.md#8-trust-what-a-member-accepts)). Bounded: the job token lives 15 minutes, only with a live lease and active access, only for the job's capabilities; writes need the member's own `allowWrite` on that grant; revoking access kills the token at once. No member data is shown to the owner on the web | M, accepted by the member |
| T25 | **A member's code on the owner's machine** (a hostile or compromised member account) | M × H | The same sandbox as any package (T1, T5, T11). Members' **user** packages need the owner's `allowUserPackages` on the grant **and** a per-hash approval at the machine; `AutoApproveOwnScripts` never covers them. **`files.read.user-picked` is refused for a member's job:** the files on the machine belong to the person at it, not to the job's creator (§3). Sharing itself needs the local `AcceptSharedJobs` consent, off by default, **and an approval at the machine for each account**, so a stolen owner session cannot add an attacker's account, also on a machine that is already shared. Both consents reach the server signed with the node key, so a stolen **node** session cannot give them either ([04 §2.6](04%20-%20Node%20Protocol.md#26-actions-that-need-the-node-key), [15 §3.1](15%20-%20Shared%20Nodes.md#31-consent-at-the-machine)). Per-member wall-clock cap, owner cancel, revoke | L |
| T26 | **Residue between users' jobs** (one job leaves data or a trap for the next, another account's job) | M × M | One AppContainer profile **per job**, deleted after it; random job folders with explicit descriptors, deleted after; the cache of signed system and library files is read-only to the container and hash-checked at load; files of **user** packages sit outside it, per account, and are opened only to that account's job, so no job reads another user's script. Canary probes: a job cannot read what the previous job wrote, nor another account's package files ([15 §6](15%20-%20Shared%20Nodes.md#6-isolation-between-users-on-one-machine)) | L |
| T27 | **Duplicate or lost work after an interruption** (two nodes write for one job; a finished result lost to a power cut; a job that crashes its machine retried forever) | M × M | The job token dies with the lease, so a node that lost its lease cannot write shared or private data; the one exception is deliberate: a **finished** result of an earlier claim is accepted while the job is not terminal, with its declared outputs through a delivery token, and the first result wins ([16 §6.1](16%20-%20Interruptions%20and%20Slow%20Networks.md#61-local-journal-and-outbox)); only idempotent packages are re-run elsewhere; results go through a durable outbox; claim-checked, idempotent transitions; restart-resumes count as attempts, so a poison job ends `Expired` and is logged at Error ([16](16%20-%20Interruptions%20and%20Slow%20Networks.md)) | L |
| T28 | **A model is steered to the wrong machine** (an injected machine, CPU or GPU name; a shared machine's owner names it to attract members' jobs; a leaked `node.read` token reveals the user's hardware, jobs, workflows and ordinary events) | M × M | Fit and rank are computed on the server from numbers, never from names; names are truncated, stripped of control characters and returned only in data fields; `run_node_job` needs the user's **Run**, or a rule the user made (D61), in a card that shows the machine's owner from access data and lets the user change the machine; the server re-checks access and the minimum on Run. A machine can still lie about its hardware, because the specification is its own report; it gains only jobs of accounts that already use it, and a job on a too small machine fails by its own limits. A `node.read` token cannot create jobs and gets no Security events, so it tells a thief nothing about new countries, keys or tokens (D115, [04 §6.1](04%20-%20Node%20Protocol.md#61-what-a-token-may-call)); a `node.run` token follows the user's AI permissions (T35) ([10 §4](10%20-%20Web%20UI.md#4-ai-models-choosing-and-using-machines)) | L |
| T29 | **Malicious source attacks the compile service** (code that runs at compile time, compiler bugs, pathological source that exhausts the server) | M × H | User source never brings analyzers, source generators or DLLs: references are only hash-pinned library packages and `DiGi.Node.Runtime`. Each compile runs in a short-lived child process under a Job Object (CPU, memory, one per user), outside the WebAPI process; deterministic compilation; 64 KB source cap and a save rate limit ([06 §4.0](06%20-%20Script%20Execution%20and%20Packages.md#40-the-compile-service)) | L |
| T30 | **Code hidden in a tool's input** (an IDF with `PythonPlugin:*` objects makes EnergyPlus run Python; any tool that interprets scripts from its input) and **typed artifacts as a deserialization path** | M × M | The step writes tool input from DiGi objects and refuses object types outside an allowlist before the tool starts; tools run in the job's AppContainer and Job Object with read-only tool folders; artifact `_type` names are checked against the producer's declared outputs on upload and the consumer's declared inputs on load (T9, [18 §4.4](18%20-%20Workflows%20and%20Artifacts.md#44-types-are-an-allowlist), [18 §6](18%20-%20Workflows%20and%20Artifacts.md#6-tool-packages)) | L |
| T31 | **A deleted account's machines and jobs live on** (no foreign key from `node_main` to the user database, D10): its node keeps claiming, its queued jobs run, its grants stay | M × L | A claim checks the owner and creator and a new session checks the owner through `IUserDirectory`, read at each check: no job is given out, and the session is refused with `401 NodeOwnerDeleted`; the daily reconciliation sweep revokes and deletes the data after 7 days' grace ([05 §1.2](05%20-%20Database.md#12-deleted-accounts-the-reconciliation-sweep)). `digi_node` has no rights in the user database, so node code cannot read password hashes or tokens | A claim already in flight when the account is deleted; a session opened before the deletion works up to 15 minutes (heartbeat, progress, results, key rotation); data kept 7 days |
| T32 | **Public source** (D35): a secret committed by mistake stays readable in forks and caches even after a revert; anyone can build a look-alike tray and pass it off as the real one (releases are unsigned, D34); a pull request from a fork reaches a workflow that holds a secret (`WIKI_SYNC_PAT`); a document leaks the origin's address and lets an attacker bypass Cloudflare | M × M | Secrets live only in git-ignored `user files/`; GitHub secret scanning and push protection are on. The download page ([10 §7](10%20-%20Web%20UI.md#7-download-page)) shows each release's SHA-256, and a look-alike can only use its own owner's account (every job is checked on the server). Workflows run on `push` only, never `pull_request_target` on fork code; the release key never goes into Actions (§5). Documents name public host names only, never an IP address or internal host name. The history was scanned before the switch (13 commits, nothing found) | A look-alike tray fools a user who downloads from elsewhere; code signing (09 §3) is the answer if that happens |
| T33 | **Every signed-in account can use nodes from stage 1** (D36, no allowlist): a stranger pairs machines, fills the queue, or probes pairing, job tokens and the claim queue while they are new | M × M | Sign-in is still required (401 otherwise). Pairing limits per account and per IP (T4); per-user limits on nodes, queued jobs and jobs per hour ([04 §8](04%20-%20Node%20Protocol.md#8-limits-enforced-in-code-not-by-prompt)); a user's jobs run only on machines they own or were invited to, so a stranger reaches nobody else's machine; every job runs in the sandbox (D32). The `Node.json` kill switch turns node features off for everyone at once (`503 NodeServiceDisabled`) without deleting anything | A bug in the new surfaces reaches every account until the switch is turned off |
| T34 | **A hostile or compromised co-owner** (D53) removes the other owners, deletes the machine, or invites accounts | L × M | Removing or demoting an owner and deleting the machine need a fresh session (signed in within the last hour, [04 §2](04%20-%20Node%20Protocol.md#2-pairing)) and are Security events for every owner, the removed one included; the last owner can never be removed; jobs of co-owners and members need `AcceptSharedJobs` at the machine, so a new owner cannot run jobs there without the person at the machine; the tray lists the owners it serves | Low. Residual: a co-owner can delete the machine, and cancel or hand back any job on it; that is the trust the owner disclosure states |
| T35 | **A tricked model or a leaked `node.run` token starts jobs** (instructions hidden in text the model reads; a token copied from a script) | M × M | Allow, ask and deny rules checked by the server, default ask; only signed scripts can ever be allowed without asking; shared data and unsigned scripts are asked or denied; no route for machines, sharing, tokens or permissions; per-subject limits (5 active, 20 per hour, 2 running workflows), for a workflow as for a job; tokens live at most 30 days; every loosening is a Security event and needs a fresh session; one switch pauses all models ([19](19%20-%20AI%20Permissions.md)) | Low. Residual: with "Automatic on my machines" an attacker can waste computing time on the user's own machines, within the limits |
| T36 | **A user's AI key is stolen, or a thief of a session adds their own model** and so reads the user's chats, **or spends the user's money** through the model that is already there (D109) | M × M | Keys are encrypted on the web server, which alone has the secret; bound to account, connection and service; never returned, logged or repeated in an error; redirects refused ([23 §4.1](23%20-%20Own%20AI%20Models.md#41-how-the-key-is-kept-d110)). Changing a model needs a fresh session and is a Security event; the chat always names its model. Own models answer at most 60 messages per hour and 200 per day, and a test needs a fresh session (D116, [23 §7](23%20-%20Own%20AI%20Models.md#7-cost-and-limits)). The route with the encrypted key is closed to models | Whoever controls the web server can read a key while it is used. **A thief of a session needs no model of their own:** they can chat with the user's and press Run, within the user's own permissions, the switch of D107 and the limits per subject ([19](19%20-%20AI%20Permissions.md)). The daily limit and the user's spending limit at the service bound the cost |
| T37 | **An own model is hostile or sends the server elsewhere** (a foreign address, an endless answer, hundreds of tool calls, text that gives orders, a name that does; a request that talks the user into "Always allow") | M × M | A list of services instead of a typed address ([23 §4.2](23%20-%20Own%20AI%20Models.md#42-only-known-addresses)), no redirects, limits for answers and tool calls ([23 §7](23%20-%20Own%20AI%20Models.md#7-cost-and-limits)), and the same checks and permissions as for every model, because no model was ever trusted. Model names are cut, cleaned and shown as text. A rule remembers the model that asked for it, and deleting the model offers to delete its rules (D117) | L. Residual: a rule the user keeps goes on working for every model after the one that asked for it is gone; it covers only a signed script on the machines it names |
| T38 | **The way to a model on the user's computer is misused** to reach that PC | L × M | Turned on only in the tray and only for the account that paired the machine; only `127.0.0.1`, two fixed paths, known fields, the models the user ticked and tools of the type function (D119); the tray runs no tool ([23 §5](23%20-%20Own%20AI%20Models.md#5-a-model-on-the-users-own-computer)) | A compromised server could make the model work for nothing. It reaches nothing else |
| T39 | **A setting is misused:** a stolen operator key or session, or a model, changes a limit to open or delete something (D121) | L × M | Every value has a range in code and none is unlimited; security values are not settings ([24 §5](24%20-%20Settings.md#5-what-is-not-a-setting-and-why)); a user can only make a limit stricter, with a fresh session; the routes are closed to tokens and models; shorter retention starts after 7 days with a Notice, so it can be taken back; every change is logged ([24 §7](24%20-%20Settings.md#7-rules-for-a-change)) | Whoever holds the operator key can allow more load within the ranges |
| T40 | **The log or message of a failed job gives orders to the model** that explains it (D131) | M × M | The text comes back in a field of its own, cut and cleaned; a corrected run is an ordinary request under the rules of [19](19%20-%20AI%20Permissions.md); the server computes the difference shown in the card; after 2 corrected runs in a row it always asks ([25 §7](25%20-%20Runs%20and%20Results.md#7-explain-this-failure-d131)) | L. Residual: a wrong explanation |
| T41 | **A machine lies about what a job used** (D126) | L × L | The numbers serve estimates and hints only, never a permission, a claim or a check of a result; only the caller's own jobs count for an estimate ([25 §1](25%20-%20Runs%20and%20Results.md#1-what-every-job-records-d126)) | A wrong estimate for its own user |
| T42 | **A caller chooses the address it is counted against** (D133): it sends `CF-Connecting-IP` or `X-DiGi-Client-IP` itself, or reaches nginx directly without passing Cloudflare, and gets a new counter for every attempt, so the per-address limits on sign-in, pairing and session challenges never fire. Or the reverse: all callers share nginx's address, and one person's ten pairings block pairing for everyone | M × M | `Query.ClientAddress` (issue 1.22): `CF-Connecting-IP` is read only from `DIGI_TRUSTED_PROXIES`, `X-DiGi-Client-IP` only from `DIGI_TRUSTED_RELAYS`, a proxy is never a relay, and both lists trust nobody by default. The relay writes `X-DiGi-Client-IP` itself and never copies the browser's. nginx accepts connections only from Cloudflare's published address ranges, so `CF-Connecting-IP` behind it was set by Cloudflare | M until nginx accepts only Cloudflare's addresses (owner, server configuration). Then L. Residual: callers behind one NAT share a counter |

## 3. Trust levels and capabilities
The node compiles in a **ceiling per trust level**. The server can ask for less, never more.

| Capability | Meaning | System (`trust 1`) | User (`trust 2`) |
|---|---|:-:|:-:|
| `gis.read` | GET on the GIS data routes as the owner | ✅ | ✅ |
| `gis.write.<area>` | One named write route as the owner. **None is defined for shared tables, and package publishing refuses one (D38):** shared data is written only by server sinks. Reserved for a future table private to its owner | reserved | reserved |
| `gpu` | D3D12 device access (ComputeSharp), in a plain AppContainer (measured: [18 §12](18%20-%20Workflows%20and%20Artifacts.md#12-sandbox-and-load-tests-2026-12-17)); never LPAC (`gpu` + `"sandbox": "Lpac"` is rejected, D42); the worker refuses a software adapter | ✅ | ❌ (stage 3+) |
| `files.read.user-picked` | Read a file or folder that **the person at the machine picks in the tray** for this one job. Only for a job of an owner of the machine: a member's job that asks for it is refused at creation and again by the tray. The dialog names the script, the account and that the content goes to the DiGi server if the script returns it | ✅ own jobs only | ✅ own jobs only, with confirmation |
| `network.any` | Direct internet access | ❌ | ❌ |
| `process.spawn` | Child processes, up to the manifest's `resources.processes` (default 1 = none; the EnergyPlus step declares 8, [18 §6](18%20-%20Workflows%20and%20Artifacts.md#6-tool-packages)). Children of an AppContainer process inherit its token, so they stay in the same container and the same Job Object. A canary proves that the child cannot open `%USERPROFILE%` or a socket either | ✅ for steps that use a tool package | ❌ (Python: D12, [06 §8](06%20-%20Script%20Execution%20and%20Packages.md#8-python)) |
| Unsandboxed | Run outside the AppContainer | ❌ (Q5, D32: not in the current implementation; a recorded future option, §4.4) | ❌ |

The mapping from capability to route templates lives in `DiGi.Node` and is compiled into the tray. A new capability
needs a tray release. That is intentional.

## 4. The sandbox
### 4.1 Layers
1. **AppContainer profile** `DiGi.Node.Worker.<jobId>`, one per job and deleted after it (T26), with **no Windows
   capabilities**. That means no `internetClient`, no `privateNetworkClientServer`, no library access. Objects with
   legacy ACLs (the user's profile, other programs' files) deny access by default. Access is granted explicitly to the
   job folder (read/write, to the job's container SID) and to the package cache (read-only), which holds only files of system
   and library packages. Files of **user** packages are kept in a folder per account outside it, and the few a job needs are
   granted to that job's container SID alone. Artifacts are never read from their cache: the tray puts a job's inputs into its job folder. The shared cache is granted
   once, to a **custom capability SID** derived from the name `DiGi.Node.PackageCache`
   (`DeriveCapabilitySidsFromName`), and every job's container is created with that one capability. Re-granting the
   whole cache to a new container SID for every job would rewrite thousands of ACLs per job.
2. **Job Objects:** the job's own (`JOB_OBJECT_LIMIT_JOB_MEMORY` = its reservation, core affinity, `ACTIVE_PROCESS` =
   the manifest's `resources.processes`, `KILL_ON_JOB_CLOSE`, and UI limits: no clipboard, no global atoms, no desktop
   switching), nested in the node's budget job with the CPU hard cap ([06 §3.2](06%20-%20Script%20Execution%20and%20Packages.md#32-machine-budget-and-concurrent-jobs)).
3. **Restricted environment:** a minimal environment block (no `USERPROFILE` secrets, no proxy credentials), working
   directory set to the job folder.
4. **Inherited anonymous pipes** as the only channel to the tray.

**LPAC per package (D42).** A low-privilege AppContainer (LPAC, Windows 10 1703+) is stricter still: the token opts
out of `ALL APPLICATION PACKAGES`, so only objects granted to `ALL RESTRICTED APPLICATION PACKAGES`, the container
SID or a capability stay reachable, which hides most system objects. Each package's signed manifest declares
`"sandbox": "Lpac"` or `"AppContainer"` ([06 §2](06%20-%20Script%20Execution%20and%20Packages.md#2-the-package)):
- **`Lpac` is the default** and is kept when the package's start fact passes under LPAC. Measured: .NET 10 starts and
  runs managed code under LPAC, and the job folder and the package-cache capability grants still apply.
- **`AppContainer` only with a measured reason** recorded with the package: EnergyPlus (its `python312.dll` is denied
  while it loads, [18 §12](18%20-%20Workflows%20and%20Artifacts.md#12-sandbox-and-load-tests-2026-12-17)) and every
  `gpu` package (LPAC silently falls back to WARP). `gpu` + `Lpac` is rejected.
- The first line of the job's log names the mode that Windows applied, so the server has it for "What this job did"; the tray shows it with the job. A new tool or package version re-runs the start
  fact in its declared mode.
- Stage-2 user packages are always `Lpac`.

### 4.2 Known gaps (be explicit)
- **GPU:** closed for the plain AppContainer (measured 2026-12-17: a ComputeSharp 3.2 shader ran on the real GPU
  with correct results). Under LPAC ComputeSharp silently falls back to the Microsoft Basic Render Driver (WARP), so
  GPU jobs never use LPAC, and the worker fails a `gpu` job with `GpuUnavailable` when the device is a software adapter
  instead of running it on the CPU.
- **The .NET runtime files** must be readable by the container. The worker is self-contained in `%LOCALAPPDATA%`
  (D47), so the tray grants `ALL APPLICATION PACKAGES` and `ALL RESTRICTED APP PACKAGES` read and execute on the app
  root, which a Velopack update's new folder inherits. The data folder is outside that root (D6, [08 §1](08%20-%20Tray%20Application.md#1-shape)), so this broad
  grant never covers the settings, the journal, the outbox or the cache. The worker's own DLLs need that grant anyway. The LPAC start
  with the runtime in the app folder works: facts start the published worker in both modes, and the canary repeats it at every start.
- **Timing and cache side channels:** out of scope for a single-user machine. On a shared node several jobs, also of
  different users, run at once (D31) on **disjoint cores**, so they share no core-private cache but do share the
  last-level cache and memory bandwidth. Cross-user timing side channels are accepted as out of scope, like cache
  residue between consecutive jobs; an owner who needs more sets `MaxConcurrentJobs = 1`.
- **Deploy and update reset ACLs:** an update that replaces the worker folder drops the grants (the same trap
  `Coding - AI Assistant.md` §6.3 notes for `SyncDirectory.ps1`). Fix: grant at every start, **verify the resulting
  DACL** (read it back and compare with the expected one), then run the canary.
- **Folder creation races (TOCTOU):** anything running as the user could pre-create a job folder with a hostile DACL,
  or swap it for a junction. The tray creates each job folder **with an explicit security descriptor in the same
  `CreateDirectory` call**, under a random name. It refuses to use a path that already exists, or that is a reparse
  point, and opens it with `FILE_FLAG_OPEN_REPARSE_POINT` checks. The cache folder gets the same treatment at first
  start.

### 4.3 The canary (every tray start, and after every update)
The pattern comes from `Coding - AI Assistant.md` §6.3:
- **Positive:** a built-in canary package returns `{ "ok": true, "sum": 3 }` from input `{1, 2}`.
- **Two sandboxes:** the package runs in LPAC and in a plain AppContainer, and once more in a child process of the latter.
- **Negative, all of which must fail:** read a file in the user's profile (`%USERPROFILE%\Desktop`), read the tray's
  credential store, open a TCP socket to `api.digiproject.uk:443`, resolve DNS, start `cmd.exe`, write outside the job
  folder, read the clipboard, **escape the job folder through a junction created inside it** (creating a symlink needs a privilege, so its denial would say nothing), **write to the
  read-only package cache** or to the **tools folder**, **read an input of another job**, **read a file of another account's user package**, **open a named object (event, section, mutex) created by the tray**, and **read a file
  that the previous job wrote to its job folder or to its AppContainer profile** (T26). A
  spawned child fails the same file and socket probes.
- **Every denial has a control:** the tray tries the same thing outside the sandbox, where it has to work. A wrong path therefore cannot
  look like a working sandbox, and a probe that did not run counts as a failure. LPAC has to refuse a file that is open to all plain
  AppContainers, and a plain one has to read it.
- **What cannot be judged now** gives no answer (`sandboxOk: null`), which claims nothing either: there is no network, so a refused connection
  proves nothing, or another program holds the clipboard open. The check runs again after a minute (D142). A machine that reaches the
  server only through a proxy never gets an answer.
- **The clipboard** is asked for a format nobody uses, so no content is read. The job limits let it be opened and refuse the data.
- It runs at every start, which covers updates and the rights the tray sets at its start. After a failure it runs again every hour; after a pass
  not until the next start.
- Any failure means the tray **claims no jobs**, shows "Sandbox check failed", logs at Error, and reports
  `sandboxOk: false` in the heartbeat (the web shows it on the machine row). It never falls back to unsandboxed.

### 4.4 Outside the sandbox: a recorded future option, not implemented
**Owner decision (Q5, 2026-12-17):** the current implementation runs everything in the sandbox (D32). Running a
package outside the AppContainer stays possible **if a future workload requires it**, and only under all of these
preconditions, decided then as a new question with its own threat model:
1. **A concrete workload** that was measured not to work in the sandbox (as GPU compute and Office file editing were
   measured to work in it). Office automation is the known candidate: `Excel.Application` through COM is denied in an
   AppContainer (`E_ACCESSDENIED`) and invisible under LPAC.
2. **System packages only** (`trust 1`, the offline release key), audited, each named individually; never user
   packages, never Assistant-written code.
3. **Local consent per package hash** in the tray, off by default, shown permanently while it is on, asked again for
   every new hash. No server flag can turn it on.
4. **The owner's own jobs only:** never a member's job on a shared node.
5. Still inside a Job Object (limits, kill-on-close) and the machine budget, with what it did reported in "What this
   job did".

Nothing in the current design depends on this option: no tray setting, route or manifest field exists for it.

## 5. Signing and key management
| Key | Algorithm | Where | Used for | Rotation |
|---|---|---|---|---|
| Release key | ECDSA P-256 | Offline: a hardware key, or an encrypted USB drive connected only to sign. Never a file on the build machine or the API server. The next key is kept in a different place | System and library packages; the update index | Two public keys compiled into the tray (current + next). A rotation ships in a release before it is used |
| Server key | ECDSA P-256 | A **separate signer process** on the API server, running under its own Windows identity. The key is a DPAPI-protected (machine scope + ACL) file in that identity's `user files/`, and the Web API worker identity cannot read it. The API sends the signer a manifest and gets back a signature for `trust 2` only | User packages | Yearly, or at once after an incident (below) |
| Node key | ECDSA P-256, export disabled | On each node: the TPM (`Microsoft Platform Crypto Provider`) where present, else the software key storage, under the Windows user that runs the tray. The server keeps only the public key | Signing one server challenge per 15-minute session, the pairing token call and key rotation ([04 §2.5](04%20-%20Node%20Protocol.md#25-session-tokens-proof-of-possession)) | Every 30 days, two-phase, enforced by the server |
| Authenticode | — (out of scope for now, Q18; Azure Artifact Signing if it returns, [09 §3](09%20-%20Installer%20and%20Updates.md#3-code-signing)) | — | Nothing signed: first install shows SmartScreen | — |

All three keys use one algorithm, ECDSA P-256 + SHA-256 from the BCL (D8, D43): the TPM supports P-256 and not
Ed25519, so a second algorithm would only add a native library to the tray. Every signature (package manifest, update
index, session challenge, the signed actions of [04 §2.6](04%20-%20Node%20Protocol.md#26-actions-that-need-the-node-key)) is written and read in **IEEE P1363** encoding (64 bytes) and carries an algorithm id
(`NodeSignatureAlgorithm.EcdsaP256Sha256`); an unknown id or a wrong-length signature is rejected. Post-quantum ML-DSA
can be added later as a new id.

The release key is the crown jewel. With it, the T1 mitigation is gone. It is never put in `user files/` on a server,
never in CI secrets of a public repository, and never pasted into chat.

**Custody (D7, 2026-12-18).** Two key pairs exist from the first release: the current one and the next one, whose
public halves are both compiled into the tray. Each private key lives on its own hardware key or encrypted USB drive, and the two are
stored in **different places**, so a lost, broken or stolen medium does not stop updates: the next release is signed
with the next key, drops the old public key and adds a new next one. If both are lost, no installed tray accepts an
update any more, and every user has to install DiGi Node again.

**Who may use the keys (D96, 2026-12-18).** For now the owner alone holds both. Without the owner there are no updates, but installed machines keep working, and
the kill switch and "Stop now" need no release key. **Before stage 2 or the official release with external users, whichever comes first,** the second key is
sealed with a trusted person, with written instructions and its passphrase kept separately. From stage 2 on this is more than a convenience: without a newly signed
key list all user scripts stop within 90 days (below). The software needs no change for it.

**Accepted residual (confirmed by the owner, D96): a stolen release key cannot be revoked at once.** A tray trusts the public keys compiled into it, so it
trusts a stolen key until it installs a release that drops it. To use the stolen key an attacker must also serve the update or
package, which means controlling `api.digiproject.uk` or its TLS. The answer is to publish a release signed with the next key at once; trays that are
switched on take it within their normal update check, and the operator can meanwhile stop everything at once, running jobs included (D93, [04 §5.1](04%20-%20Node%20Protocol.md#51-stop-now-d93)). A
remote revocation list would need a third key above both, kept just as safely, which moves the problem rather than
solving it. This is looked at again before the official release with external users, and whenever the number of installations grows beyond people the operator can reach.

**What the signer checks (server key).** The signer is a program, not a signing function, because the API that calls it may be the part
that is compromised. It signs only when all of this holds, and refuses on anything else, an error or an unknown field included:
1. The manifest parses as canonical JSON, `trust` is 2, and the entry point and files are present and within the size limits.
2. The owner's account id is present, and is the one the request names. The signer has no connection to the user database, so it cannot verify the
   session: a compromised API can still ask for signatures in somebody's name, which is why T1 keeps user packages in the sandbox.
3. `capabilities` are inside the ceiling of trust 2 (§3), compiled into the signer; `sandbox` is `Lpac`; `maxAttempts`, memory, wall clock and
   processes are within the user limits.
4. At most 60 signatures per account per hour and 1,000 per day in all. It logs every request with the owner id, the package hash and
   the answer.

Facts: each rule has one manifest that breaks it and gets no signature.

**Revoking the server key without a tray release.** The trusted server keys come from a **key list** signed by the
release key: `{ serial, issuedAt, validUntil, serverKeys[] }`. The tray fetches it at start and whenever the heartbeat
reports a higher `keyListSerial`. It stores the newest valid list in `DiGi.Node.Data\keylist.json`, written atomically ([16 §2](16%20-%20Interruptions%20and%20Slow%20Networks.md#2-principles)), verifies its
signature again at every start, and refuses a list with a lower serial, so a restart does not bring an old list back. A missing or damaged file means no list: the tray runs no
user package until it has fetched a valid one. A signature by a key id that is not in the list is refused. The tray stops
claiming user packages once `validUntil` passes (90 days after issue, re-issued monthly, so two missed renewals do no harm). To revoke, sign a new list without
the compromised key: every online node drops it within one heartbeat. A node that cannot fetch a valid list stops
running **user** packages when its list expires, at most 90 days later. That is the cost of the longer validity (30 days
before the review of 2026-12-18): a node kept from fetching the new list could trust a stolen server key for that long,
though only for sandboxed user packages. System packages are unaffected.

**As built ([DiGi.Node#9](https://github.com/DiGi-Organization/DiGi.Node/issues/9), D155, `NodeKeyListUpdater`).** The tray fetches `GET node/releases/keys` at its start, paired or not, and once for each higher serial. After a failure or a refusal it
waits 1 min, doubled up to 1 h. An expired list keeps its serial, so no older one is taken after it. While the stored file cannot be read, no list is taken, because its serial is not known. A new list counts at once, even when it cannot be stored yet.
When a release drops the release key that signed the stored list, that list no longer counts and its serial is forgotten; the owner therefore signs the list anew with the next release key before that release.
**No package uses the list yet:** user packages stay refused until the first-run confirmation exists (`TODO [NodeUserPackages]`, D141).

## 6. Result integrity
A node runs code on hardware that the server does not control, so **a node's output is a claim, not a fact**. For the
owner's private data this is fine: the owner can only fool themselves. For **shared** tables (`building_solar_radiation`
is read by everyone) one user could publish fabricated results.

**What exists today (checked 2026-12-17).** `AllowUpdateSolarRadiationData` is **one service-wide flag**, not a
per-user permission (`GISWebAPIConfigurationFileWatcher.AllowUpdateSolarRadiationData`): when it is on, the write
routes `setsolarradiation(s)` accept any valid user token. The write is an upsert on
`(county_id, building_model_id, radius, solver_version)`, so **the last writer wins**, whoever they are; `user_email`
records who wrote, it does not protect. The checks (`Rejection` in `BuildingSolarRadiationController`) refuse missing
fields, wrong hour counts and non-finite numbers, not plausible false values. Accounts are created by the operator
(DiGi.User has no sign-up route), which narrows "every account" to people the operator let in.

| Option | How | Cost |
|---|---|---|
| R1. The service-wide flag (exists) | Every account writes while the flag is on | None, and no protection between accounts |
| R2. Staging per account | Each account publishes into its own layer; readers choose | Every GIS read path changes |
| **R3. Spot verification** ✅ | The server re-solves a random sample and compares within tolerance (`reference_parity_tolerance`: bound a percentile, not the maximum) | 2 % of the server CPU that was saved |
| R4. Redundancy (BOINC style) | The same work unit on two nodes of different owners; accept on agreement | 2× compute, and no public pool to pick an independent second machine from. Not planned |
| **R5. Trusted writers** ✅ | A sink writes shared data only for accounts with the switch "May write shared data" (§6.1) | One column and a switch in the GIS tray |

**Decision (Q6, D38): R5 + R3, and no node write capability on shared tables.**
1. **Only server sinks write shared tables** (D30). `gis.write.*` on a shared table is refused at package publishing
   (§3), and the broker escape hatch ([18 §3.3](18%20-%20Workflows%20and%20Artifacts.md#33-the-broker-based-task-stays-as-an-escape-hatch))
   gets read capabilities only.
2. **Trusted writers.** A sink such as `server.gis.storesolarradiation` writes only for the job creator's account if
   its switch "May write shared data" is on (§6.1, D99; off by default, a fact per
   meaning, as `Coding - AI Assistant.md` §3.2 asks). For any other account the workflow still runs and the results
   are kept as a private workflow output for 90 days ("Results kept private", [17](17%20-%20User%20Information%20and%20Notifications.md)).
   This gates *publishing*, not *using* DiGi.Node, so D36 stands.
3. **Spot verification for every batch, trusted writers included.** The sink re-solves a random **2 %** of the
   buildings **of each machine** in the batch, and **at least 5 per machine** (all of them when there are fewer), on the server, and compares them
   within the limits of §6.2 (D100). The server has only its own solver version: a batch made with another one is kept private and not checked (D102, [06 §5.1](06%20-%20Script%20Execution%20and%20Packages.md#51-how-long-old-versions-stay-usable-d102)). Counting per machine means that small batches are not checked less, and a machine's
   few buildings cannot hide among those of others. Agreement: the batch is written. **Disagreement: nothing of the
   batch is written**, the owner and the job creator get an event, and the machine is marked **disputed** (shown on
   the Nodes tab) until its owner clears the mark. A disputed machine is not chosen by "any of my machines" or "any
   machine I can use". The check also catches honest faults: a broken GPU, a bad driver, a bad build.
   - **Evidence:** the event and the machine's details list the buildings that differed, the node's value, the server's value and
     the tolerance, so the owner can see whether the machine or the solver is wrong.
   - **Clearing:** an owner clears the mark with a fresh session (`POST node/user/nodes/{id}/dispute/clear`). After the third mark within 30 days only the operator can, because a
     machine that keeps failing is not repaired by a click. The marks are counted back from the mark in question, not from today, so waiting does not open it to the owner; a mark
     the operator cleared counts too. A member or another account finds no such machine. **Limit:** a machine that is removed and paired again, or that takes the place of an old
     one (D118), starts without a mark and without a count.
   - **Nobody else can cause a mark:** only the server's own comparison sets it, never another user's report. While a machine is marked,
     further disagreements are added to the evidence and raise no second event.
4. The sample is drawn by the server after the batch arrives, so a node cannot know which buildings are checked.

**Residual:** a trusted writer who fakes a few buildings in a large batch passes with high probability; the defence
there is that the writer is trusted and named in `user_email`. The direct GIS write routes, outside DiGi.Node, keep
the service-wide flag until they check the same switch ([12](12%20-%20Roadmap.md) issue 2.7).

### 6.1 Who may write shared data (D99)
A switch per account, **"May write shared data"**, decides it. It is off for every account; the operator turns it on for their own at the set-up of issue 2.7, and later for
others when wanted.

- **Where:** in the accounts part of the GIS tray, next to creating a user and setting a password. No page of the website has it, because no page checks the
  Superuser level today ([22 §0](22%20-%20Organizations%20and%20Permissions.md#0-two-accounts-are-enough-for-now)).
- **Stored** as `users.shared_data_writer` (`boolean NOT NULL DEFAULT false`) in the user database, so the node sinks and the direct GIS routes read the same value. DiGi.Node
  reads it through `IUserDirectory.IsSharedDataWriterAsync(userId)`. A missing account, a missing column or an error means **no**.
- **When it counts:** at the moment of storing, not when the job was created, and without a cache. Switching it off therefore stops the very next write. Results stored earlier stay.
- **An account without it** still computes and sees its results: a workflow keeps them as a private output, and the website shows a solar result without storing it
  and without an error.
- Every change is written to the server log with the account and the time.

The switch says who is trusted, not that a result is right: the spot check of §6 applies to every writer. If track O is built, this switch becomes a permission there.

Facts: off, missing column, missing account and database error each refuse; on accepts; a job created while it was on and stored after it was switched off ends as a
private output; the website shows the result of an account without the switch and reports no error.

### 6.2 How much a solar result may differ (D100)
Processors can round differently, so exact equality could reject an honest machine, and too much room would hide a fault. The spot check and the pilot's comparison use
the same limits. **Starting values,** until the measurement below:

| Quantity | 99 % of the values within | No single value above |
|---|---|---|
| Hourly shading factors, sky and ground visibility (0 to 1) | 1e-9 | 1e-6 |
| Irradiation and energy per surface, relative | 0.0001 % | 0.1 % |
| Energy per building, relative | — | 0.1 % |
| Set of surfaces, number of hours, solver version | exactly equal | — |

- **Shading factors are stored in steps of 1/255** (one byte each), so a smaller difference cannot be seen in them. **As built (DiGi.Node#15):** a difference of one step
  is allowed in up to 1 % of the values, a difference of more than one step is a disagreement. The limits of the table apply to the visibilities as written.
- **The set of surfaces is checked for every result,** not only for the sample: a result with a missing or unknown surface, or with one that faces another way than in the server's model, is
  refused and not stored. The 3,024 results of the measurement below (2026-12-26, one processor) all had every surface and the same directions.
- **After a disagreement** the results of that run are not reused, so "Run again elsewhere" computes them again ([18 §5.4](18%20-%20Workflows%20and%20Artifacts.md#54-memoisation)).
- **The size of the sample** is a setting: `results.spotCheckPercent` and `results.spotCheckMinimum` ([24 §2](24%20-%20Settings.md#2-for-the-superuser)), read when the results are stored. The operator can only raise it above 2 % and 5 buildings.
- **Two limits:** the percentile, taken over all values of a machine's sample, finds small errors everywhere. The hard limit finds one clearly wrong building, also when
  only 5 are checked. One value beyond it is a disagreement (D38).
- **Where they come from:** the solver's own parity facts (`DiGi.Solar.xUnit`, `ShadingSolverCPU.cs`) found 96 to 100 % of the shading factors equal between a processor
  and a graphics card on one PC, with a largest difference of 2.2e-16. Their bounds are 1e-12 and 1e-9. No measurement across different processors is known, hence the extra room.
- **Measurement (issue 2.1):** the pilot's county part is solved on at least three processor types, the server included. The report shows the distribution of the
  differences per quantity, and the absolute difference below which a value near zero counts as equal. **The owner approves the final values** before 2.1 is closed.
- **An honest machine beyond the limits** is a finding: its cause is looked for first. The limit is not simply raised.
- The values are constants stored per solver version, so a new solver can have its own.

Facts: a difference just inside each limit passes and one just outside is rejected; one wrong building among 5 is found; a missing surface or hour is rejected.

## 7. Privacy
- A node sends its machine name and a **specification**: CPU model and core counts, memory, GPU models and memory,
  free disk (rounded to GiB), OS version, .NET version, whether it has a battery, and a benchmark score
  ([04 §3.1](04%20-%20Node%20Protocol.md#31-machine-specification)). It never sends serial numbers, MAC addresses,
  disk or volume ids, user names or installed software. The country is derived on the server from the IP; the IP itself
  is not stored. All of it is shown to the user on the machine row and its details panel.
- It also sends its current processor use and free memory ([04 §3.5](04%20-%20Node%20Protocol.md#35-live-load-d108)). Only the last value is kept, and only the owners and their AI models see it, because it tells when
  somebody uses the PC.
- Job inputs and results stay in the job owner's rows. GIS data passing through a node is data the job owner can
  already read. On a shared node it passes through a machine the job owner does not control (T24).
- A member sees a shared machine's display name, status and capacity, never its Windows name, OS, country or other
  members; the owner sees each member's e-mail ([15 §7](15%20-%20Shared%20Nodes.md#7-who-sees-what)).
- The operator's page shows machines and jobs without inputs, results or logs (D92). Whoever has access to the database could still read those.
- The operator (anyone with database access) can see each account's machine names and hardware, and could correlate
  them across accounts. The Settings page says what is collected. Revoked nodes are deleted after 30 days ([05 §5](05%20-%20Database.md#5-retention)).
- The user can always see what is collected, who can see it and for how long ([17 §4.1](17%20-%20User%20Information%20and%20Notifications.md#41-what-digi-node-collects-panel)),
  and every security-relevant event (new pairing, a `node.*` token created, a pairing code locked) reaches them on every channel and cannot be muted ([17 §3](17%20-%20User%20Information%20and%20Notifications.md#3-event-catalogue)).
  **Not built yet:** the warning about a new country, for a pairing, a key or a token, so it protects nobody today.
- Stage 3: what the AI provider receives follows `Coding - AI Assistant.md` §9, including the disclosure line. With an own model the provider is the one the user chose from the operator's list, or the user's own computer; the user confirms what goes there, other people's data included (D120, [23 §10](23%20-%20Own%20AI%20Models.md#10-privacy)).

## 8. Alternatives considered
| Alternative | Strength | Why not (now) |
|---|---|---|
| **No code shipping: predefined tasks compiled into the tray, JSON parameters only** | The smallest attack surface | Fails L2 and L3: every new task is a tray release. Kept as the shape of stage 1 (signed system packages are compiled tasks delivered without a release) |
| **Call plans / DSL instead of code** (the `#98` option D′ of the AI Assistant): the model emits a JSON plan of allowlisted operations | No compiler, easy to audit, safe for stage 3 | Limited expressiveness. A strong complement for stage 3 when a plan suffices. Recommended as the **first** stage-3 output form, with full scripts behind it |
| **Roslyn analyzer deny-list only** (block `System.IO`, `Process`, reflection) | Cheap | Not a boundary: `dynamic`, delegates and reflection get around symbol lists, and DiGi APIs do I/O themselves (`Coding - AI Assistant.md` §6.2). Kept as defence in depth on the server compile |
| **WebAssembly (WASI) sandbox**, for example Wasmtime hosting .NET compiled to WASI | Strong, portable, capability-based | .NET on WASI is immature: no `Parallel.For` threads, slow, no GPU. Revisit in 2027+ |
| **Windows Sandbox / Hyper-V / containers** | Strongest isolation (a VM) | Needs Windows Pro or Enterprise, admin to enable, and gigabytes, with slow starts. Fails N4 |
| **A separate local Windows account for the worker** | A classic boundary | Needs admin to create the account and a stored password. AppContainer gives the same file isolation without admin |
| **.NET Code Access Security / AppDomains** | — | Gone in .NET Core and later. Not an option |
| **Run user code only on server-side nodes** | No risk to users' machines | Defeats the goal (shift compute to user machines). A server node was also declined for server tasks (Q11, D41) |

## 9. Security facts and checks (before each stage gate)
- Canary facts (§4.3) in `DiGi.Test/DiGi.Node.UI.xUnit`, on a real Windows host (STA-free, `[MediumFact]`).
- A tampered file, a tampered manifest, a wrong key, a wrong trust level and an unsupported `runtimeApi` are each
  rejected, with nothing loaded.
- When the broker is built (D5): it refuses every route outside the capability set, including path traversal (`gis/../user/...`), encoded
  slashes, absolute URIs and a different host.
- Ownership: another user's node, job and package give 404 on every user route. A node session token is refused on
  user routes, and a session JWT on node routes.
- Node key (D37): a session from a key copied to another machine fails (TPM key: unusable there; software key:
  export refused); an expired or reused challenge is refused; a signature with another purpose's prefix is refused; a
  session of a key older than 30 days opens only the rotate routes; a two-phase key rotation survives a simulated
  power cut between rotate and confirm.
- A revoked node gets 401 on its next request, and the worker is killed within 5 s.
- Shared nodes: a member's job is not claimed before acceptance, without `AcceptSharedJobs`, before that account is approved at the machine (a second member and a re-invited one included), after revocation, or when
  it needs a write capability the member did not allow; its job token stops working at revocation; the owner's job
  listing of the machine carries no input, result or log.
- Session authority (§2, T6): one fact calls every node route with a session token only and compares the outcome with the list in T6, so a new
  route cannot widen it unnoticed.
- Accepting or declining an invitation of another account answers 404 and changes nothing.
- Client address (T42, D133): the facts of `Query.ClientAddress` (issue 1.22). On production: a request to the service's origin that does not come through Cloudflare is refused by nginx, and `DIGI_TRUSTED_PROXIES` and `DIGI_TRUSTED_RELAYS` are set ([12, switching on production](12%20-%20Roadmap.md#gates-who-signs-and-when-production-is-switched-on-d98)).
- Single instance: a mutex and a pipe created first by another account are detected, and the tray does not start.
- Interruptions: the facts and gate checks of [16 §10](16%20-%20Interruptions%20and%20Slow%20Networks.md#10-facts-and-gate-checks).
- Cancellation: cooperative cancel within the grace period, a forced kill after it, a timeout ends as `failed`.
- Settings (T39): the facts of [24 §8](24%20-%20Settings.md#8-facts-and-checks).
- Runs and results (T40, T41): the facts of [25 §11](25%20-%20Runs%20and%20Results.md#11-facts-and-checks), above all: a raised memory limit above the signed manifest is refused by the tray, a trial leaves shared data unchanged, and an order in a log starts nothing.
- Before stage 3: the hostile-prompt checks of `Coding - AI Assistant.md` §10.

## Sources
- RFC 8628, *OAuth 2.0 Device Authorization Grant*.
- Microsoft Learn, *AppContainer isolation*, *Implementing an AppContainer*, *Job Objects*, *CreateProcess in a sandbox*.
- R. Chen, *The Old New Thing* (2023-02-09): assign a suspended process to a job before resuming it.
- Microsoft Azure, *Artifact Signing* (formerly Trusted Signing) pricing and overview: azure.microsoft.com/pricing/details/artifact-signing/
- BOINC project, code signing with an offline key and redundant computing (background for T1 and R4).
- `Coding - AI Assistant.md` §1, §6, §7, §9, §10; `Coding - WebAPI Access Tokens.md` §2–§5.
