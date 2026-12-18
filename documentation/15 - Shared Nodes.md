# 15 — Shared Nodes (one machine, many users)

How one node serves several DiGi accounts: who may run what on someone else's machine, how the jobs of different users
are scheduled and isolated, and what each side can see. The protocol changes are in [04](04%20-%20Node%20Protocol.md),
the tables in [05](05%20-%20Database.md), the threats in [07](07%20-%20Security.md) (T24–T27).

> [!NOTE]
> **Built later (D103):** case A waits for a third account or a concrete need, and comes at the latest before the official release with external users ([12](12%20-%20Roadmap.md#later-shared-machines-d103)). Until then only the
> account that paired a machine can use it. The rules below, and the sharing parts of the other documents, apply from then on. Case B works from phase 1.

## 1. Two meanings of "many users"
| Case | Example | Design |
|---|---|---|
| **A. One node, several DiGi accounts** | A studio workstation paired by its owner; three colleagues run their own calculations on it | **Access grants** (this document, §2–§9). The node has 1 to 5 owners (D53); other accounts become members |
| **B. One PC, several Windows accounts** | A shared office PC; two people each sign in to Windows with their own account | Each Windows profile installs its own tray and pairs its own node (per-user install, [09](09%20-%20Installer%20and%20Updates.md)). The only new rule is that one profile runs jobs at a time per PC, in fair turns (§10) |

Case A is the request. Case B already works, apart from CPU contention.

## 2. Roles
| Role | Who | Can |
|---|---|---|
| **Owner** | The account that paired the node, and every account an owner added as a **co-owner** (D53), up to 5 per node. All owners have equal rights | Everything in the single-user design; grant and revoke access; set per-member limits; see every job on the machine as metadata (§7); cancel any job on the machine or hand it back (§5.1). Pausing a machine is done at the machine, in the tray |
| **Member** | An account an owner invited, after it accepted | Run its own jobs on the node; see the node's name, status and capacity; cancel its own jobs; leave |

- **Co-owners (Q27, D53).** An owner adds a co-owner by inviting an account with role `Owner`, or by promoting an
  accepted member. The invitee accepts with a fresh session and a disclosure of what an owner can do (delete the
  machine, share it, remove other owners, see every job's metadata). All owners are equal: any owner can share, change
  grants, cancel or hand back any job, delete the machine, and remove or demote another owner. Removing or demoting an owner needs a
  fresh session and is a **Security** event for every owner, the removed one included ([17](17%20-%20User%20Information%20and%20Notifications.md) §3.2).
  An owner may leave unless it is the **last** one; the last owner deletes the machine instead. There is no transfer
  as such: add the new owner, then leave.
- Rename stays in the tray (D45) and the local switches stay at the machine; they belong to the machine, not to an
  owner. Only the person at the machine pairs it. "Replace an existing machine" ([04 §2.2](04%20-%20Node%20Protocol.md#22-re-pairing-and-reinstall))
  can be chosen by any owner on the approval page, where they pick the old machine. It carries every grant, owners' and members', over to the new node, but no approval given at the machine (§3.1).
- A machine with a single owner whose account stays active but who is gone cannot be taken over from the web; a
  team adds a second owner while both are present.
- Each owner is stored as a row in `node.node_access` with role `Owner`; the first is written at pairing. The claim then treats every
  account the same way: a job is claimable when its owner has an active access row for the node ([05 §2](05%20-%20Database.md#2-tables)).
- The node row keeps the account that paired it (`user_id`, shown as "Paired by"); it grants nothing. When an owner's
  account is deleted, the reconciliation sweep revokes its owner row after 7 days' grace, and removes the node and every
  grant on it only when **no owner** remains ([05 §1.2](05%20-%20Database.md#12-deleted-accounts-the-reconciliation-sweep)).

## 3. Granting access
```mermaid
sequenceDiagram
    autonumber
    actor O as Owner (browser)
    participant N as DiGi.Node.WebAPI
    actor M as Member (browser)
    participant T as Tray (owner's machine)
    O->>N: POST node/user/nodes/{id}/access {email, role, allowUserPackages, maxJobMinutes}
    N-->>O: 202 (the same answer whether or not the address has an account)
    M->>N: GET node/user/access/invitations
    N-->>M: "Jakub Z. shares 'Render box' with you" + the disclosure (§8)
    M->>N: POST node/user/access/{id}/accept {allowWrite}
    T->>N: POST node/heartbeat
    N-->>T: {accessSerial: 4}
    T->>N: GET node/access
    T->>T: for each new account: ask the person at the machine (§3.1)
    T->>N: PUT node/access/approved (signed with the node key)
```

1. **Invitation:** an owner enters an e-mail address and a role (member, or co-owner) in the machine's **Share** dialog (Settings → Nodes,
   [10 §2.4](10%20-%20Web%20UI.md#24-sharing-a-machine)). The answer never reveals whether the address has a DiGi account
   (no account enumeration). An invitation to an unknown address is stored but can never be accepted, and expires.
2. **Acceptance:** the invitee sees the invitation in their own Nodes tab (and in an e-mail once mail is on, [21](21%20-%20E-mail%20System.md)). Accepting
   needs a fresh session, like pairing approval, and shows the disclosure of §8. The member chooses there whether their
   jobs on this machine may **write** data (`allowWrite`, default off, §8).
3. **Expiry:** 7 days. A declined or expired invitation leaves no access.
4. **Revocation:** the owner removes a member, or the member leaves, at any time (§9).
5. **Limits:** 5 owners and 20 members per node, 20 invitations per owner per day, 50 shared nodes per member
   ([04 §8](04%20-%20Node%20Protocol.md#8-limits-enforced-in-code-not-by-prompt)).

### 3.1 Consent at the machine
A grant made on the web is not enough to run other people's jobs. The tray has a local setting `AcceptSharedJobs`,
**off by default** ([08 §5](08%20-%20Tray%20Application.md#5-local-settings)), and its own list of **approved accounts** (D18,
2026-12-18). When an accepted grant of another account appears, the tray asks the person at the machine **for that
account**: "Allow DiGi jobs from anna@example.com (member) on this computer?" with the full address, because a masked one cannot be
recognised. The first "Allow" also turns the setting on. Until an account is approved the node claims none of its jobs, and
the web shows that member "Waiting for approval at the machine".

- **The list is local** (`ApprovedAccess` in `settings.json`: the grant's `accessId` and `acceptedAt`). The tray reports it with
  `PUT node/access/approved`, so the claim skips jobs of other accounts. It also checks every claimed job against its own
  list before it starts a worker, and hands back unstarted, with an Error in the log, a job whose account is not on it.
- **What proves the consent:** the request carries a signature by the node key over the whole list and the setting
  ([04 §2.6](04%20-%20Node%20Protocol.md#26-actions-that-need-the-node-key)). The server stores `accept_shared_jobs = true` and `approved_at_node` only from such a request. A stolen owner
  session cannot produce it, and neither can a copied node session token: that one can only switch sharing off.
- **An approval belongs to one acceptance.** It ends when the grant is revoked. A new invitation of the same account
  is asked about again, and so is everybody after "Replace an existing machine". Promoting a member to co-owner or the reverse
  keeps it.
- The person at the machine can withdraw one approval at any time, or turn everything off with `AcceptSharedJobs`, which keeps the list.
- **Cost:** a new member of an unattended machine waits until somebody is at it.

**Why a local switch:** the design rule is that controls live in the node, not on the server ([07](07%20-%20Security.md)).
Without it, a stolen owner session could share every machine of the owner with the attacker's own account in one click.
A single switch for everybody would close that only until the first member was allowed: after that a stolen session could
add accounts unseen. With an approval per account, every new person needs somebody at the machine. It covers **co-owners** too: a co-owner is an
account other than the one at the machine, and a stolen session could add one as easily as a member. The tray shows
the owners and members it serves.

## 4. Running a job on a shared node
- **Target** (`NodeJobTarget`, stored on the job):

| Value | Meaning |
|---|---|
| `Undefined = 0` | Never stored; the server refuses it |
| `Node = 1` | One named node (the member's own or one shared with them) |
| `OwnNodes = 2` | Any of the caller's **own** nodes paired more than 24 h ago, with an owner grant older than 24 h ([07](07%20-%20Security.md) T3). The default |
| `AnyAccessibleNode = 3` | Own nodes as above, plus nodes shared with the caller, under the same two 24-hour rules. Chosen explicitly in the run form. A newly shared machine can be used at once by naming it |

- **Identity:** the job belongs to its creator (`node.job.user_id`), wherever it runs. The job token resolves to the job
  owner, so a member's job reads and writes as the **member**, with the member's permissions, and its results land in
  the member's rows. The node owner gains no data permission from running it.
- **Capabilities:** the claim refuses a member's job when the package needs a `gis.write.*` capability and the member
  did not set `allowWrite` on this grant. None exists today: shared tables are written only by server sinks (D38), so
  the rule is for a future table private to its owner. The job token carries exactly the package's capabilities, never more
  ([04 §4.2](04%20-%20Node%20Protocol.md#42-the-job-token)).
- **User packages (stage 2):** a member's own scripts run on a shared node only when the owner allowed it on that
  grant (`allowUserPackages`, default off) **and** the person at the machine approved that package hash in the tray.
  `AutoApproveOwnScripts` never covers a member's package ([08 §5](08%20-%20Tray%20Application.md#5-local-settings)).
  System packages run without a prompt, as they do for the owner.
- **Local files:** a member's job never gets `files.read.user-picked`. The files belong to the person at the machine, so the capability exists only
  for jobs of the machine's owners, who pick the file in the tray themselves ([07 §3](07%20-%20Security.md#3-trust-levels-and-capabilities)).
- **Wall clock:** the effective limit is the smallest of the package limit, the member's `maxJobMinutes` on the grant
  and the trust-level limit.

## 5. Scheduling
A node runs as many jobs as its machine budget fits ([06 §3.2](06%20-%20Script%20Execution%20and%20Packages.md#32-machine-budget-and-concurrent-jobs), Q23). Each claim picks, among the jobs that fit the free budget, the next one in this order:
1. The owners' jobs first, if the tray setting `OwnerJobsFirst` is on (default on).
2. Then the account **served least recently on this node** (`node.node_access.last_served_at`, set at every claim),
   so one member's queue of 20 jobs cannot starve the others.
3. Within one account: single jobs before the jobs of a workflow (D87), so that a small job does not wait behind a large
   workflow. Then never-claimed jobs first, then by `created_at` (the queue guideline's fairness rule,
   `Coding - PostgreSQL Distributed Queue Processing.md` §3).

There is **no pre-emption** (D54): a running member's job is never stopped automatically because an owner queued one.
Two rules keep the machine useful to its owners:
- **Waiting rule.** Order alone is not enough: an owner's job that needs 16 GB does not fit while 10 GB is free, but
  members' small jobs do, so they could keep it waiting without end. Therefore, with `OwnerJobsFirst` on, the node claims
  no new member job while an owner's queued job (a) targets **this** node (`Node`), so that one "any of my machines" job
  does not hold back several machines, (b) passes every other condition of the claim, and (c) fits the machine's
  **whole** budget, so that a job that can never run here holds nobody back. Running jobs finish; owners' other jobs
  are still claimed.
- **Hand back** (§5.1), when the owner cannot wait. `maxJobMinutes` on the grant limits the wait in advance.

Automatic pre-emption is looked at again once packages save checkpoints ([16 §4](16%20-%20Interruptions%20and%20Slow%20Networks.md#4-checkpoints)).

### 5.1 Hand back
An owner on the web, or the person at the machine in the tray, can **return a running job to the queue** instead of
cancelling it. It works for any job on the machine.

| Rule | Why |
|---|---|
| Only when the package is `idempotent` ([16 §5](16%20-%20Interruptions%20and%20Slow%20Networks.md#5-which-jobs-may-run-again)). Otherwise the button is disabled ("This script cannot be restarted. Cancel it instead") and the server answers 409 | Such a job is never re-run silently |
| Only in `Claimed` or `Running`; 409 otherwise | A queued or interrupted job holds no part of the budget |
| The worker stops as for a cancel (10 s grace, the job token stops at once). The tray sends the newest checkpoint it holds before it confirms | At most the work since the last checkpoint is repeated. Without checkpoints the job starts from the beginning |
| The job goes straight to `Queued`, with reason `HandedBack`, without the 10-minute resume window | The window reserves the job for this machine, which is the opposite of what the owner wants |
| This machine does not claim it again for **15 minutes** (a server constant) | Otherwise the freed machine would take the same job back at once |
| The attempt is not counted | The job did nothing wrong; five hand-backs must not expire it |
| A cancel, a revoked access or a deleted machine wins over a hand-back that is still in progress | The job then ends `Canceled` with that reason |

A job with the target `AnyAccessibleNode` or `OwnNodes` may start on another machine at once. A job that targets this
machine waits for it; the member can cancel it and choose another. The confirmation says so: "Give this job back to
the queue? It may have to start again from the beginning." The member sees "Handed back by the machine's owner or at the machine. Queued
again".

## 6. Isolation between users on one machine
Jobs of different accounts run after one another and, within the machine budget, at the same time (D31). No job may
read another running job's data, and nothing a job leaves behind may reach the next one, whoever owns it:

| Path | Rule |
|---|---|
| Job folder | Random name per job, created with an explicit security descriptor, deleted after the job ([07 §4.2](07%20-%20Security.md#42-known-gaps-be-explicit)) |
| AppContainer profile | **One profile per job**, `DiGi.Node.Worker.<jobId>`, created before the worker starts and deleted (`DeleteAppContainerProfile`) after it ends. A shared profile would keep its own writable `AC` folder between jobs, which is a channel from one user's job to the next. The tray deletes leftover `DiGi.Node.Worker.*` profiles at start |
| Package cache (system and library files) | Shared by every account, because these files are the same for everyone, content-addressed and signed with the release key. The container gets read-only access through one custom capability SID, so per-job profiles need no new grants ([07 §4.1](07%20-%20Security.md#41-layers)); hashes are rechecked when a file is loaded ([07](07%20-%20Security.md) T20). A member cannot place a file in the cache: only the tray writes it, after the signature and hash checks |
| Files of user packages | **Not in the shared cache.** They are compiled from one person's script, so they are stored per account (`DiGi.Node.Data\user-files\<userId>\<sha256>`) and granted read-only to the container of that account's job alone. Deleted when the account's access ends |
| Artifacts | The tray keeps downloaded inputs in its own cache, which no container can open, and puts a job's inputs into its job folder |
| Tray process | Never loads package code ([07](07%20-%20Security.md) T21). The broker keeps one job token in memory, dropped when the job ends |
| Local job log copy | In the job folder, deleted with it |

The canary gains two probes: a job cannot read a file that the previous job wrote to its own folder or to its container
profile, and cannot read a file of another account's user package ([07 §4.3](07%20-%20Security.md#43-the-canary-every-tray-start-and-after-every-update)).

## 7. Who sees what
Every row a member sees also carries the member's **own** `accessId` and role, so that **Leave** and the grant's options work without the
owners-only access list.

| Data | Owners (web and tray) | Member (web) | Other members |
|---|---|---|---|
| Node display name, status, tray version | ✅ | ✅ | ✅ |
| Specification: CPU model and cores, memory, GPUs and their memory, free disk, battery, benchmark, connection speed, the owner's Max CPU ([10 §2.1.1](10%20-%20Web%20UI.md#211-machine-details-panel)) | ✅ | ✅ (to choose a machine) | ✅ |
| Live load: processor and memory in use ([04 §3.5](04%20-%20Node%20Protocol.md#35-live-load-d108), D108) | ✅ | — (it tells when somebody uses the PC) | — |
| Whether the machine is an account's default (D58) | Only their own choice | Only their own choice | — |
| Fit of each script on the machine ("Can run") | ✅ | ✅ for the scripts the member can run | — |
| Windows machine name, OS version, last country, pairing date, sandbox check | ✅ | — | — |
| Owners and members of the node | ✅ (e-mail, role, grant options, last served) | Only the owners' names, e-mails masked (`j…@…uk`) | — |
| A member's job: package name, status, progress, start and end time, the member's masked e-mail | ✅ (the tray shows the running one; the web lists them under the machine) | ✅ own jobs, in full | — |
| A member's job input, result and log | — on the web. The tray does not show them either, but see §8 | ✅ own jobs | — |
| "Busy" | ✅ with the job | ✅ "Busy", without whose job | ✅ "Busy" |

A member's AI model (the Assistant, or an external one with a `node.read` token) sees exactly the member column, and so does its
provider. The Share dialog says so before the owner invites anyone (D24, [10 §2.4](10%20-%20Web%20UI.md#24-sharing-a-machine)).

Any owner can cancel any job on the machine from the web: the job ends `Canceled` with reason
`NodeOwner`, and the member sees "Cancelled by the machine's owner". A cancel in the tray has the reason `AtMachine` and reads "Cancelled at the machine",
because whoever sits there need not be an owner. **Hand back** (§5.1) returns the job to the queue
instead.

## 8. Trust: what a member accepts
A machine's owner controls the hardware and the operating system, so **a member must trust the owner**. The software
cannot stop an administrator of the machine from reading the worker's memory or its job folder. The acceptance dialog
says so plainly:

> Jobs you run on 'Render box' run on a computer that Jakub Z. controls. Jakub Z. can see the inputs and results of
> those jobs, and while a job runs could use its access to DiGi data on your behalf, limited to that job's permissions.
> [ ] Allow jobs on this machine to change data as me (writes). [Accept] [Decline]

Controls that keep the exposure small:
- A job token lives 15 minutes, only while the job's lease is alive, only for the job's capabilities
  ([04 §4.2](04%20-%20Node%20Protocol.md#42-the-job-token)). It never authorises the member's session routes.
- Writes are off unless the member allowed them on this grant (§4). A read-only grant exposes only data the member can
  read for the job's routes.
- Revoking the grant (either side) invalidates the job token at once: `IJobTokenValidator` checks that the job's
  claim is live **and** that its owner still has active access to the claiming node.

The reverse direction is the single-user threat model unchanged: a member's code reaches the owner's machine only as a
signed package in the sandbox, and a member's user package needs the owner's approval at the machine (§4).

## 9. Revocation, leaving and deletion
| Event | Effect |
|---|---|
| An owner removes a member, or the member leaves | `revoked_at` set on the grant. The member's queued jobs that target this node (`Node`) end `Canceled` with reason `AccessRevoked`; jobs with `AnyAccessibleNode` stay queued for other nodes. A running job of the member becomes `CancelRequested` and its job token stops working at once |
| An owner removes or demotes another owner, or an owner leaves | The owner row is revoked, or becomes `Member`. Refused for the **last** owner. The removed owner's jobs on this node are treated like a removed member's. Security event for every owner (D53) |
| An owner's account is deleted | The sweep revokes its owner row after 7 days' grace; the node is removed only if no owner remains |
| An owner deletes the node | Every grant ends with the node, every owner's included; every other owner gets a Security event ([04 §2.3](04%20-%20Node%20Protocol.md#23-deleting-a-machine)) |
| A member's account is deleted | The reconciliation sweep revokes its grants and cancels its jobs after 7 days' grace ([05 §1.2](05%20-%20Database.md#12-deleted-accounts-the-reconciliation-sweep)); until then a claim skips its jobs |
| The person at the machine withdraws an account's approval, or turns `AcceptSharedJobs` off in the tray | No new jobs of that account, or of any other account, are claimed. A running member job finishes, unless the person at the machine cancels it |

## 10. Case B: several Windows accounts on one PC
Each Windows profile runs its own tray, owns its own node and sees nothing of the other. Two nodes on one PC would each
use up to its own budget of the same cores and memory: 150 % of the CPU and 120 % of the memory with the defaults.
Rule (D55): **one Windows profile runs jobs at a time per PC, always**; that profile may run several jobs within its
budget. There is no setting, because one profile's opt-out would remove the other's protection. Two people who want
to run in parallel share **one** node (case A), which has one budget.
- Before its first claim (a resume after a restart included), the tray takes a machine-wide named mutex `Global\DiGi.Node.Run`, created with an explicit security
  descriptor that grants `SYNCHRONIZE | MUTEX_MODIFY_STATE` to Authenticated Users. Creating a named mutex in `Global\`
  needs no administrator rights (only file mappings and symbolic links there need `SeCreateGlobalPrivilege`).
- A mutex belongs to the thread that took it, so one dedicated tray thread takes it before the first claim and releases
  it when the profile's last job ends, or when its turn is over (below). If the process dies (crash, kill), Windows marks the mutex **abandoned** and the next waiter gets
  it (`AbandonedMutexException` in .NET, treated as acquired). A semaphore would be wrong here: its count is not given
  back when the holder dies, so a crashed tray would block the other profile until every handle closed.
- If it cannot take it, the tray claims nothing and reports `state = Busy` with `busyReason = OtherWindowsUser`. Its
  window says "Another Windows user on this computer is running a DiGi job".
- **Fair turns.** Without them a profile that always has a next job would never release the mutex:
  1. A profile that has a job to run (`jobAvailable`) but not the mutex sets the manual-reset event
     `Global\DiGi.Node.Run.Waiting`, sets it again every 30 s, and waits for the mutex on the dedicated thread. It stops
     waiting when its job is gone.
  2. The profile that has the mutex checks the event before each claim. Once its turn is **10 minutes** old and the event
     is set, it claims nothing new, reports `busyReason = OtherWindowsUser`, finishes its running jobs, and releases
     the mutex. It queues up again if it has more work. The 10 minutes keep many short jobs (a workflow's `map`) from
     changing profile after every job.
  3. Windows gives a released mutex to a thread that already waits for it. The new holder resets the event first.

  A long job still makes the other profile wait until it ends. Nothing is interrupted.
- **Opening the objects:** the event has the same security descriptor idea (`SYNCHRONIZE | EVENT_MODIFY_STATE` for
  Authenticated Users). A profile opens an existing object with exactly those rights (`MutexAcl.TryOpenExisting`,
  `EventWaitHandleAcl.TryOpenExisting`) and creates it only if it is missing; the plain `new Mutex(name)` asks for full
  access, which another account's object refuses.
- **Measured** (2026-12-18, standard rights, two processes of one user): both objects were created in `Global\`, and 10
  turns alternated, each handed over within about 1 ms. Two different Windows accounts are still to be checked (issue 1.7).
- Risk: another local account can hold the mutex, or keep setting the event, and block this node or shorten its turns. That is a denial of service between people
  who share one PC, which the PC's administrator settles. It cannot run code in the other profile.

## 11. Changes by document
| Document | Change |
|---|---|
| [01](01%20-%20Overview%20and%20Goals.md) | F13–F15, the scope line on sharing, glossary (Owner, Member, Access grant) |
| [04](04%20-%20Node%20Protocol.md) | Access routes (user and node side), `accessSerial` in the heartbeat, owner cancel and hand-back, limits |
| [05](05%20-%20Database.md) | `node.node_access`, `node.job.target`, the claim through access rows with the fairness order and the waiting rule, `handed_back_at`, `handed_back_node_id` |
| [07](07%20-%20Security.md) | T13 updated; T24 (owner reads a member's job), T25 (a member's code on the owner's machine), T26 (residue between users) |
| [08](08%20-%20Tray%20Application.md) | `AcceptSharedJobs`, `OwnerJobsFirst`, the turn between Windows profiles (D55); the job owner in the window |
| [10](10%20-%20Web%20UI.md) | Share dialog, "Shared with me", invitations, owner's view of member jobs, machine picker groups |
| [12](12%20-%20Roadmap.md) | "Later: shared machines", issues 3.1–3.4 (D103) |
| [13](13%20-%20Decisions%20and%20Open%20Questions.md) | D16–D18; Q26–Q29 |
