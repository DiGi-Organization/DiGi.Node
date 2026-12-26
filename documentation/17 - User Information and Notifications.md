# 17 — User Information and Notifications

How the user learns about everything DiGi.Node does for them, on their machines and with their data. It covers what
happened, who or what did it, what they can do about it, and what information is collected and who can see it. It
pulls together what the other documents say in passing, and replaces their individual notification lists with one
event model.

## 1. Principles
1. **Nothing happens silently.** Every action that changes state, starts work, uses a machine, shares data, grants
   access or needs a decision produces an **event**. The event is written in the same database transaction as the
   change, so the record and the change cannot drift apart.
2. **Every message answers four questions:**
   - **What** happened ("Solar radiation was interrupted").
   - **Who or what** did it: you, the AI Assistant, a token, the machine's owner, a member, the machine, or DiGi itself.
   - **Where** it happened (machine, job, script).
   - **What you can do now**, as buttons: Cancel, Run again, Approve on the machine, Remove, "This wasn't me".
3. **The user is told before, not only after.** Every point where their consent is needed shows what will happen and
   what it allows before they confirm (§5).
4. **Security events cannot be muted.** They always reach the web feed, the bell and the tray, and stay pinned in the
   bell until read. E-mail joins them once it is turned on ([21](21%20-%20E-mail%20System.md), D64). Other
   categories can be tuned per channel (§6).
5. **Nobody learns more than they could see on the page.** A notification carries no secret, no job input or result,
   and for shared machines only the fields of [15 §7](15%20-%20Shared%20Nodes.md#7-who-sees-what). E-mails carry a
   summary and a link, never data.
6. **Informed, not flooded.** Repeated and flapping events are combined (§7.2). Progress is shown on the page, never
   sent as a notification.

## 2. Channels
| Channel | What it shows | When the user sees it |
|---|---|---|
| **Activity feed** (Settings → Nodes, [10 §2.5](10%20-%20Web%20UI.md#25-activity-and-notifications)) | Every event for the user, newest first, filterable by machine, job and category. The full record, kept 90 days | Whenever they open the page |
| **Bell** in the site header, and the count on the **Nodes** tab | Unread events of severity Warning and above, plus decisions waiting for the user | On any page of both sites (`gis.` and `digi.`), while signed in; a Decision or Security event also with a collapsed header (D62) |
| **Inline banners** on the Nodes tab | Open decisions: an invitation to answer, an approval waiting at a machine, an update that is required, a sandbox failure | On the Nodes tab, until resolved |
| **Tray** (toasts, the window's banner and its **Activity** list, [08 §2](08%20-%20Tray%20Application.md#2-tray-icon-and-menu)) | Events about *this* machine: jobs starting and ending on it (a member's included), approvals needed at it, updates, sandbox, removal, lost connection | At the machine, also when the browser is closed |
| **E-mail** (out of scope now, D68; [21](21%20-%20E-mail%20System.md)) | Once turned on: security events (always), plus the user's chosen categories, for example "long job finished". Until then the Notifications page shows the column greyed out, "E-mail is not available yet" | Away from the site |
| **AI Assistant chat** | For jobs it started: the confirmation card, then the outcome when the user next asks, through `get_node_job` and `list_node_events` ([10 §4.1](10%20-%20Web%20UI.md#41-the-ai-assistant-stage-1-tools-and-stage-3-scripts)) | In the conversation |

## 3. Event catalogue
Severity: **Info** goes to the feed only. **Notice** also goes to the tray and to e-mail when chosen. **Warning**
raises the bell and the tray. **Security** raises the bell and the tray, stays pinned in the bell until read, sends e-mail once e-mail is on (D40),
and cannot be muted.
**Decision** means the user must act; it shows a banner until resolved. A request of an AI model is resolved at once by the user's answer, and within a minute when it ended another way:
its time ran out, it was cancelled, or the operator stopped it. A resolved decision is not mailed and is deleted with the other events.

**Not built yet:** the catalogue is the design, and these events are never written: a pairing from a new country, a machine renamed, an update available or required, a machine
updated, the sandbox check failed, the specification changed, and the key list not refreshed. The page and the tray still show the state of the machine itself. No event compares countries: a renewed key and the
first use of a token from a new country are not told apart either. A renewed key is a Notice, and a key that moved from the TPM to software storage a Warning.

"Who is told": **C** the job's creator, **O** every owner of the machine (co-owners included, D53), **M** the member concerned, **I** an invitee.

### 3.1 Machines
| Event | Who is told | Severity | Actions offered |
|---|---|---|---|
| A machine was paired to your account (name, OS, country) | O | **Security** | Open machine · **This wasn't me** (removes it at once, [07](07%20-%20Security.md) T3) |
| A new machine **took the place of an old one**, with its name, history and access grants (D118, [04 §2.2](04%20-%20Node%20Protocol.md#22-re-pairing-and-reinstall)) | O; members learn that they must be approved again | **Security**; members: Notice | This wasn't me (removes the new machine) |
| Your account was used to approve a pairing from a new country | O | **Security** | This wasn't me |
| A machine was renamed in its tray | O; members see the new name | Info | — |
| A machine went offline while holding a job | O, C | Warning | Open job |
| A machine has been offline for 24 h, or came back after more than 24 h | O | Notice | Remove machine |
| A machine has been unused for 83 days and will be **disconnected in 7 days** (90-day rule, [04 §2.1](04%20-%20Node%20Protocol.md#21-rules)) | O | Warning | Keep it: start the tray · Remove now |
| A machine was disconnected after 90 days unused | O | Notice | Connect again |
| A machine's key moved from TPM to software storage at a rotation ([04 §2.1](04%20-%20Node%20Protocol.md#21-rules) rule 5) | O | **Security** | This wasn't me (removes the machine) |
| Repeated failed session signatures for a machine ([04 §2.5](04%20-%20Node%20Protocol.md#25-session-tokens-proof-of-possession)) | O | **Security** | Remove the machine |
| A machine's key was **renewed** by the 30-day rotation ([04 §2.1](04%20-%20Node%20Protocol.md#21-rules) rule 6) | O | Info; **Security** from a new country | This wasn't me (removes the machine) |
| A machine's results were **disputed**: a server spot check disagreed, the batch was rejected; with the buildings, both values and the tolerance (D38, [07 §6](07%20-%20Security.md#6-result-integrity)) | O, C | Warning | Clear the mark (owner, fresh session); Run again elsewhere |
| **An owner cleared the dispute mark** of a machine ([07 §6](07%20-%20Security.md#6-result-integrity)) | O | Info | Open machine |
| The operator **cleared the dispute mark** of a machine ([04](04%20-%20Node%20Protocol.md#operator-routes-d92)) | O | Notice | Open machine |
| An update is available / **required** (the machine takes no jobs) | O; tray at the machine | Notice / **Decision** | Update on the machine |
| A machine was updated to a new version | O | Info | — |
| The **sandbox check failed** on a machine (it takes no jobs) | O; tray | **Decision** | Show diagnostics · Report problem |
| The machine's specification changed: memory, processor, GPU or disk crossed a requirement boundary of a script the user ran recently | O | Notice | Open machine |
| A machine was removed (by you, by "This wasn't me", by the operator for the whole account (D104, [04 §5.2](04%20-%20Node%20Protocol.md#52-stopping-one-account-d104)), or because your account was deleted) | O; members lose access | Notice / Security | — |
| The trusted key list could not be refreshed; user scripts will stop on this machine in N days ([07 §5](07%20-%20Security.md#5-signing-and-key-management)) | O | Warning | Show diagnostics |

### 3.2 Sharing ([15](15%20-%20Shared%20Nodes.md))
Built later, together with sharing (D103, [12](12%20-%20Roadmap.md#later-shared-machines-d103)).

| Event | Who is told | Severity | Actions offered |
|---|---|---|---|
| You invited someone to a machine | O | Info | Withdraw |
| You were invited to a machine | I | **Decision** | Accept (with the disclosure of [15 §8](15%20-%20Shared%20Nodes.md#8-trust-what-a-member-accepts)) · Decline |
| An invitation was accepted, declined or expired | O | Notice | Remove member |
| An account that accepted an invitation **waits for approval at the machine** (D18) | O; tray at the machine; M | **Decision** (M: Info) | Allow or refuse in the tray |
| An account was approved or its approval withdrawn at the machine, or shared jobs were turned on or off (`AcceptSharedJobs`) | O, the members concerned | Notice | — |
| A member's job started or ended on your machine | O (tray at the machine; web feed) | Info | Cancel it |
| A member's own script **waits for approval** at your machine | O; tray at the machine | **Decision** | Approve or refuse in the tray |
| You were removed from a machine, or a member left | M / O | Notice | — |
| An owner was added, removed or demoted, or an owner left (D53) | O, the account concerned | **Security** | Open machine |
| A machine was deleted by another owner | O | **Security** | — |
| Your job on a shared machine was cancelled by its owner, or **at the machine** (the tray cannot tell who sits there) | C | Warning | Run again elsewhere |
| A member's grant options changed (writes, user scripts, longest job) | M | Notice | Leave |

### 3.3 Jobs
| Event | Who is told | Severity | Actions offered |
|---|---|---|---|
| A job was created, by you, by the **AI Assistant** after your confirmation, or by a **token** (its name) | C | Info; **Notice** when created by a token | Open job · Cancel |
| A job **cannot start**: no machine that fits is available, or every one is paused, offline or below the minimum (checked 2 minutes after queueing, then hourly) | C | Warning | Choose another machine · Cancel |
| A job has **waited 6 days** for a machine and will end tomorrow (D95) | C | Warning | Choose another machine · Cancel |
| A job waits for **approval at the machine** (first run of a user script) | C; O at the tray | **Decision** | — on the web ("Approve it on Studio workstation"); Approve in the tray |
| A job started on a machine | C | Info | — |
| A job was **interrupted** (the machine went offline, slept or shut down) and waits for it | C | Warning | Cancel · Open job |
| A job **resumed** on the same machine, or **moved** to another machine from its checkpoint | C | Notice | Open job |
| A job **finished**, with the summary from its result (for example "12,000 buildings, 3 failed") and what it wrote (§4.2) | C | Notice | Result · Log |
| A job **failed**, with the reason in plain words and what to try | C | Warning | Log · Run again |
| A job of a workflow **needed more memory** and is run again once with its upper limit ([25 §2](25%20-%20Runs%20and%20Results.md#2-run-again-with-more-memory-d126), D126) | C, in the workflow's details only | Info | — |
| A job was **cancelled**: by you, by the machine's owner, at the machine, because access was revoked, because its machine was removed, because its script was withdrawn (`PackageDisabled`), or because the operator stopped it (`StoppedByOperator`, D93) | C | Notice; Warning if not by you | Run again |
| A job was **handed back** to the queue by the machine's owner or at the machine (D54, [15 §5.1](15%20-%20Shared%20Nodes.md#51-hand-back)) | C | Notice | Open job · Cancel |
| A job **expired** (its machine did not come back in time, came back without the running job, or no machine took it within 7 days, D95) | C | Warning | Run again (from its last checkpoint, if it has one) |
| An expired job **finished late**: its result arrived within 7 days and was kept (D20) | C | Notice | Result · Log |
| A result arrived after the job was cancelled or had finished elsewhere, and was not used | C | Notice | Log |
| Results kept private: the account is not a shared-data writer, so the sink stored them as a workflow output instead of the shared table (D38) | C | Info | Download result |
| A job's results and log will be deleted in 7 days (90-day retention, [05 §5](05%20-%20Database.md#5-retention)) | C | Info | Download result |

### 3.4 Account, tokens and the Assistant
| Event | Who is told | Severity | Actions offered |
|---|---|---|---|
| A personal access token with a `node.*` scope was created (written by the 60-second sweep, so up to a minute later) | owner of the token | **Security** | Revoke |
| An own AI model was **added, changed, deleted or made the default** ([23 §9](23%20-%20Own%20AI%20Models.md#9-security), track M) | the account | **Security** | Open AI models · Remove it |
| An AI model **asks to run a job** (its name, the script, the machine; [19 §5](19%20-%20AI%20Permissions.md#5-asking)) | C | **Decision** | Run once · Always allow · Deny |
| A token **wanted to cancel** a job it may not cancel without asking ([19 §5](19%20-%20AI%20Permissions.md#5-asking)) | C | Notice | Cancel the job |
| An AI model's permissions were **loosened**, or a rule "Always allow" was added | the account | **Security** | Open permissions · Pause all AI models |
| A token was first used from a new country | owner of the token | **Security** | Revoke |
| A token is about to expire (7 days) | owner of the token | Notice | Create a new one |
| A job limit was reached (queued, per hour, members per node) | C / O | Warning | — |
| The operator **changed a limit of the account**, with the old and the new value ([24 §7](24%20-%20Settings.md#7-rules-for-a-change), D122) | the account | Notice | Open Limits and storage |
| Data will be **kept for a shorter time** from a date 7 days ahead, because the operator shortened a period (D125) | every account with data it concerns | Notice | Open Jobs · Pin outputs |
| A pairing code was locked after repeated failures ([07](07%20-%20Security.md) T4) | the account | **Security** | This wasn't me |

### 3.5 Workflows
A workflow is told about **as a whole** (D25, 2026-12-18). One that compares 50 variants would otherwise send 50 "finished"
messages and none that says it is done.

| Event | Who is told | Severity | Actions offered |
|---|---|---|---|
| A workflow was started, by you, by the **AI Assistant** after your confirmation, or by a **token** (its name) | C | Info; **Notice** when started by a token | Open workflow · Cancel |
| A workflow **finished**, with the elements that failed within its limit ("48 of 50 elements succeeded, 2 failed"; D101) | C | Notice; Warning when elements failed | Result · Open workflow · Run the missing ones again |
| A workflow **failed**, with the step, the reason in plain words, what to try, and the results kept as outputs when too many elements failed (D101) | C | Warning | Open workflow · Run again |
| A workflow is **stuck**: for 10 minutes none of its jobs has been running and none could start (no machine that fits is available, or every one left waits for its machine). Once, until it moves again | C | Warning | Choose another machine · Cancel |
| A **trial** finished, with the estimate for the whole run ([25 §3](25%20-%20Runs%20and%20Results.md#3-estimate-and-trial-run-d127), D127) | C | Notice; Warning when an element failed | Run everything · Open workflow |
| An **exploration** finished, with the number of variants and the best one ([25 §8](25%20-%20Runs%20and%20Results.md#8-design-explorer-d132), D132) | C | Notice | Open the variants |
| A workflow was **cancelled**, not by you: the operator stopped one of its jobs, a script it needs or the account ([04 §5.1](04%20-%20Node%20Protocol.md#51-stop-now-d93)) | C | Notice | Run again |
| A member's workflow first used your machine | O (tray at the machine; web feed) | Info | Open "Jobs on this machine" |

**Its jobs write no events of their own**, neither from §3.3 nor the started and ended rows of §3.2. Their starts, interruptions, moves and ends are
in the claim history (`node.job_claim`) and shown in the workflow's details. Three things are still told per job, because
somebody has to act on them or know about them: an approval that is waiting (at a machine, or for an AI model), a security event, and a disputed
result. A run of a single script that the server executes as a one-step workflow counts as a job and follows §3.3.

**Built (DiGi.Node#10):** started, finished, failed, stuck and cancelled (`NodeEventType` 40 to 44), each with the name and version of the workflow in `data`, and the feed carries `WorkflowId`.
- **Finished** tells the counts and not the summary of the final step: that summary is a result, and an event never holds one (§7.1). It is in the workflow's details.
- **Failed** names the step, how many of its elements failed and of what most of them did, or how many jobs it would have made and how many are allowed.
- **Stuck** is measured by the timer (§7.2), which keeps in `node.workflow.stuck_since` since when no job is on a machine and none could start. The time starts anew when a machine that could take a job is there. After the
  warning the workflow "moved" only when a machine took one of its jobs, so a machine that comes and goes does not repeat it.
- Your own cancellation, and the end of the workflows of a deleted account, write no event.

### 3.6 Operator alarms (D92)
What is wrong with the service itself is told to the operator in the normal bell, under a category of its own, "Operator". The receivers are the accounts in
`OperatorUserIds` (`Node.json`, by account id, **empty = nobody**, then only the server log has it). No other account sees these events.

| Event | Severity |
|---|---|
| The free space is below the floor, or the artifacts are over their total ([18 §4.6](18%20-%20Workflows%20and%20Artifacts.md#46-limits-for-the-whole-server-d88)); again below half the floor | Warning |
| The same server step failed three times in a row; over when it succeeds | Warning |
| `NodeSweepService` has not finished a run for 15 minutes | Warning |
| Unusually many pairing attempts: the global budget is used up ([07 §2](07%20-%20Security.md#2-threats-and-mitigations) T4) | Security |
| A machine got its third dispute within 30 days; only the operator can clear it ([07 §6](07%20-%20Security.md#6-result-integrity)) | Decision |
| `minimumVersion` is above the newest release and was ignored ([09 §5.1](09%20-%20Installer%20and%20Updates.md#51-security-releases-and-forced-updates-d91)) | Warning |

- An alarm is raised once and again only after it was over. It names the machine or step, never a job's input, result or log.
- The operator acts on the page "DiGi Node" in the GIS tray, through the operator routes ([04](04%20-%20Node%20Protocol.md#operator-routes-d92)).
- A sweep that hangs cannot report itself, so the request that reads the events checks the time of its last run.
- **Not covered yet:** whether the server runs at all. Until the check from outside exists (due before the official release), the operator's own tray turns red
  when it cannot reach the server.

The catalogue is the contract: a new action in DiGi.Node adds its event row here in the same change.

## 4. What the user can always look up
### 4.1 "What DiGi Node collects" panel
A panel in Settings → Nodes, plus "About this machine's data" in the tray. It renders the same table everywhere, with the periods that are
set at the moment; the numbers here are the defaults ([24 §2.3](24%20-%20Settings.md#23-how-long-data-is-kept)):

| Information | Collected from | Who can see it | Kept |
|---|---|---|---|
| Machine name and display name | The tray | You; members see the display name | While paired, then 30 days |
| Specification (processor, memory, graphics, free disk, battery, speed) | The tray, [04 §3.1](04%20-%20Node%20Protocol.md#31-machine-specification) | You; members, without OS and country, and the AI models you or they use | While paired |
| Current processor use and free memory | The tray, [04 §3.5](04%20-%20Node%20Protocol.md#35-live-load-d108) | You, and the AI models you use | Only the last value |
| Country of the machine's IP address (never the address itself) | The server | You only | While paired |
| Job inputs, results and logs | Your jobs | You. On a shared machine its owner *could* read them at the machine ([15 §8](15%20-%20Shared%20Nodes.md#8-trust-what-a-member-accepts)) | 90 days |
| What each job used: memory, processor time, running time, data sent and received ([25 §1](25%20-%20Runs%20and%20Results.md#1-what-every-job-records-d126)) | The tray | You; the operator only as a percentile per script, without names | With the job |
| Your saved setups: name, script, parameters, machine ([25 §6](25%20-%20Runs%20and%20Results.md#6-saved-setups-d130)) | You | You, and the AI models you use | Until you delete them |
| What each job read, produced and stored (§4.2) | The server; the tray's broker once it exists | You | With the job |
| The activity feed | The server | You | 90 days |
| Your own AI models: service, model name, the encrypted key and its last four characters, the time of adding, the last use and the last test (track M, [23 §10](23%20-%20Own%20AI%20Models.md#10-privacy)) | You | You, without the key | Until you remove the model or the account |
| How many messages and tokens you used with the assistants per day (track M) | The web server | You; the operator | 90 days |
| The record of your own scripts: when one was saved or run, its name and hashes, and the machine, never the source (stage 2, [06 §4.3](06%20-%20Script%20Execution%20and%20Packages.md#43-who-may-write-scripts-and-the-record-d106)) | The server | You; the operator | 1 year |
| Machine names, owners, states, job times and error types | The server | The operator too, on the page of D92. It shows no inputs, results or logs, but whoever runs the database *could* read them there | As above |
| Your e-mail address, name and the text of a message, once mail is on ([21 §10](21%20-%20E-mail%20System.md#10-privacy)) | Your account | You; the e-mail provider | The record of a message 90 days, without its text |
| Never collected | — | Serial numbers, MAC addresses, disk ids, user names, installed software, files outside the job folder | — |

This table is also the basis of the privacy notice, which is written before the official release with external users (D105, [12](12%20-%20Roadmap.md#later-privacy-notice-and-terms-d105)).

### 4.2 "What this job did" (job details)
Every job's details show, beyond status and result:
- **Who started it** (you, the Assistant with the time you confirmed, or a token by name) and **why this machine**
  (picked by you, picked by the Assistant with its stated reason, or picked by the server for "Any of my machines").
- **Where it ran:** the claim history, with each machine, start, interruption, resume and end
  ([05 `node.job_claim`](05%20-%20Database.md#nodejob_claim)).
- **What it was allowed to do:** its capabilities in plain words. For a step: "No network. Works only on the data the server gave it."
- **What it actually did:** for a step, the artifacts it read and produced, with their size and number of elements. For a workflow also what its
  server steps did: what a source read, and what a sink **stored as you** or kept private ("stored 11,997 buildings; 3 refused"), because only sinks
  write shared data (D38). Once the broker exists (D5), a `kind: task` job also shows the broker's summary of its requests, per route group with
  counts, MB and refusals, posted with `complete`, `fail` or `canceled` ([07](07%20-%20Security.md) T15).
- The package name, version and hash, and whether it is a system script, your script, or a script the Assistant wrote.

### 4.3 What you can do in each state
Each machine and job shows its available actions next to its status, and greyed-out actions explain why they are
unavailable ("Run is unavailable: this machine is below the script's minimum memory"). The page never offers an
action that the server would refuse without saying why.

## 5. Informed-consent points
Each of these shows, before the user confirms, what will happen and what it allows. Each is recorded as an event.

| Point | Where | What the user is told before confirming |
|---|---|---|
| Pairing approval | Web | The machine's name, OS and country; "Is this your machine?" ([04 §2.1](04%20-%20Node%20Protocol.md#21-rules)) |
| Running a script | Web, chat card | Script, input, machine with its fit, capabilities in plain words, **shared machine** owner, and what the workflow's server steps will do with the results ("stores solar radiation for county 1201 as you", or "your results stay private to you") |
| First run of a user script | Tray | Script, author (you, a member, the Assistant), capabilities ([07](07%20-%20Security.md) T2) |
| Sharing a machine | Web (owner) | What members can and cannot do, that each person must be approved at the machine, and that a member's AI model, and the company behind it, can see the machine's details (D24) ([15 §3](15%20-%20Shared%20Nodes.md#3-granting-access)) |
| Accepting an invitation | Web (member) | The trust disclosure and the write option ([15 §8](15%20-%20Shared%20Nodes.md#8-trust-what-a-member-accepts)) |
| Allowing shared jobs | Tray | Who the members are and what their jobs can do on this computer ([15 §3.1](15%20-%20Shared%20Nodes.md#31-consent-at-the-machine)) |
| Adding an own AI model (track M) | Web, Integrations | Which service gets the conversation and the tool results, and that they can hold other people's data ([23 §10](23%20-%20Own%20AI%20Models.md#10-privacy)) |
| Replacing a machine | Web, approval page | Which machine is replaced, when it was last seen, and who can use it ([04 §2.2](04%20-%20Node%20Protocol.md#22-re-pairing-and-reinstall)) |
| Creating a `node.*` token | Web, Integrations | What a model with this token can read, or run ([10 §4.2](10%20-%20Web%20UI.md#42-external-ai-models-with-a-personal-access-token)) |
| Exiting the tray during a job | Tray | Hand back or cancel, and what each means ([16 §6.3](16%20-%20Interruptions%20and%20Slow%20Networks.md#63-shutdown-sleep-and-exit-e2-e3-e5)) |
| Updating during a job | Tray | Wait for the job, or hand it back and resume after the restart |
| Removing a machine | Web | Its running and queued jobs, members losing access, the need to pair again |

## 6. Preferences
`Settings → Nodes → Notifications` (per account), stored on the server:

| Category | Feed | Bell | Tray | E-mail (default) |
|---|---|---|---|---|
| Security | always | always | always | **always** |
| Decisions | always | always | always | on |
| Job or workflow finished / failed / expired / stuck | always | on | on | **only for jobs longer than 30 min** |
| Job interrupted / resumed / moved (not for a workflow's jobs) | always | on | on | off |
| Machine offline, updates | always | on | on | off |
| Sharing | always | on | on | on |
| Info | always | — | off | — |
| Operator (only accounts in `OperatorUserIds`, D92) | always | always | — | on |

- The **feed always keeps everything**: preferences choose where an event *also* goes, never whether it is recorded.
- The **E-mail** column is greyed out with "E-mail is not available yet" until e-mail is turned on (D40); the chosen
  defaults are stored already, so turning it on needs no user action.
- A channel can be added later, for example a phone app (D63): a stored preference for a channel the server does not know is
  kept, not dropped.
- Two times can be changed on the same page ([24 §3](24%20-%20Settings.md#3-for-the-user)): when a job counts as long (30 min), and when "cannot start" is reported (2 min).
- The tray has its own local toggle for toasts ("Quiet while I work", `QuietWhileWorking`; Security and Decisions still show); its window's Activity list is not affected.

## 7. Implementation
### 7.1 The event record
Table `node.event` ([05 §2](05%20-%20Database.md#2-tables)): `id`, `recipient_user_id` (with the e-mail copy), `type` (`NodeEventType`, starting
with `Undefined = 0`; values are added, never renumbered), `severity` (`NodeEventSeverity`: `Undefined = 0`, `Info = 1`,
`Notice = 2`, `Warning = 3`, `Decision = 4`, `Security = 5`), `actor` (`NodeEventActor`: `Undefined = 0`, `User = 1`,
`Assistant = 2`, `AccessToken = 3`, `NodeOwner = 4`, `Member = 5`, `Node = 6`, `System = 7`), `node_id`, `job_id`,
`workflow_id`, `access_id`, `data jsonb` (the message parameters: names, counts, reasons; never a secret, an input or a result),
`created_at`, `read_at`, `resolved_at` (for decisions), `emailed_at`.

- **One row per recipient**, so a shared machine's event for its owner and for a member can carry different fields
  (masked e-mails for members, [15 §7](15%20-%20Shared%20Nodes.md#7-who-sees-what)).
- **Written in the same transaction as the change** by the `Modify` method that makes it (claim, sweep, transition,
  grant). A change without its event is a defect, and a fact per transition checks it. A transition of a workflow's
  job writes its claim history instead (§3.5).
- The text is rendered from `type` + `data` by `Query.NodeEventText` (English, `InvariantCulture` numbers), in one
  place for the feed, the tray, e-mail and the Assistant. Data fields are rendered with `textContent`
  ([10 §5](10%20-%20Web%20UI.md#5-rendering-and-security-rules-for-the-pages)).

### 7.2 Timely events need a timer
The status and lease sweeps were lazy: they ran on claims and on page reads ([05 §4](05%20-%20Database.md#4-claim-sql-shape)).
That is enough to *show* the right state, but not to *tell* a user who is not looking that their machine died. So
`DiGi.Node.WebAPI` runs a small hosted timer (`NodeSweepService`, every 60 s, one statement batch) that:
1. runs the five sweeps of [05 §4](05%20-%20Database.md#4-claim-sql-shape) for all users, writing
   the Interrupted, Queued, Expired and Cancelled events. The lease and window sweeps and point 2 are skipped for 180 s after a server start or after the kill switch is turned on again, so an
   outage of the server never warns every user about their machine ([16 §7.1](16%20-%20Interruptions%20and%20Slow%20Networks.md#71-after-a-server-restart));
2. detects machines that went offline holding a job, or crossed the 24-hour, 83-day and 90-day marks, and writes their
   events: one per machine, not one per job it held. A machine that held only workflow jobs warns its owners, and not the
   workflow's creator, who gets the "stuck" event if it comes to that (§3.5);
3. writes the "job cannot start" events for jobs queued more than 2 minutes (or the longer time the creator chose, §6) with no available machine that fits, at
   most once an hour per job and **never for a job of a workflow**, and the "stuck" events of workflows (§3.5);
4. passes pending e-mails to `INodeMailSender`, which puts them into the shared mail queue ([21 §4.1](21%20-%20E-mail%20System.md#41-queue)); combining,
   limits and retries happen there. **Until that service runs, a sender that sends nothing is registered** (D40), so `emailed_at`
   stays `NULL`. Turning mail on skips events older than 24 hours, so nobody gets a pile of old messages.

The lazy sweeps stay, so the page is correct even if the timer is late. Status is still **derived on read**
([13](13%20-%20Decisions%20and%20Open%20Questions.md) D9); the timer only adds events. It takes the cancellation token
of the host, rethrows only a requested cancellation, and logs failures at Error through `Serilog.Modify.Log`
templates. One host runs the extension today. If there are ever more, the batch takes a PostgreSQL advisory lock
(`pg_try_advisory_xact_lock`) so that only one host sweeps at a time.

**Combining:** an offline/online flap within 10 minutes is one event; ten jobs failing for the same reason within a
minute are one event with a count; one job's events coalesce in the bell ("Solar radiation: interrupted, resumed").

### 7.3 Delivery
| Channel | Mechanism |
|---|---|
| Web feed, bell, tab count | `GET node/user/events?after=&take=&category=&before=` (the categories of §6; `before` pages back to older events) and `POST node/user/events/read`, polled with the machine list (10 s on the Nodes tab, paused when the tab is hidden). The bell polls only `GET node/user/events/summary`, every 60 s, and not at all for an account with nothing to report (D62). `node.read` tokens may read events, except Security ones ([04 §6](04%20-%20Node%20Protocol.md#6-user-facing-routes-session-jwt-some-read-routes-also-accept-a-token)) |
| Tray | The heartbeat answers `eventSerial`; when it is higher, the tray fetches `GET node/events?after=` for events about **its** machine (no other machine's events, no job inputs) |
| E-mail | Out of scope now (D68); off until issue E8 of the later mail track ([21](21%20-%20E-mail%20System.md)). Then the timer hands pending rows to the shared queue by the recipient's preferences. A summary and a link, no data. A "This wasn't me" link opens the signed-in page; it never acts from the e-mail itself |
| Assistant | `list_node_events` (read, recent events about the user's machines and jobs) and `get_node_job` (with its events). Event text is data from machines and other users, so it is treated as possibly injected ([07](07%20-%20Security.md) T28) |

## 8. Facts and checks
- Every state change of a job outside a workflow ([05 §3](05%20-%20Database.md#3-job-states)), every workflow event of §3.5, every grant change and every pairing writes exactly
  one event per recipient, in the same transaction (a fact per transition on `Node_PostgreSQL_Test.conf`).
- A member's event never contains the owner's private fields, and the owner's never contains a member's input or
  result.
- A workflow with 50 mapped jobs writes one started and one finished event, and one `stuck` event while no machine is available; when the machine
  that holds 10 of them goes offline, its owners get one event and the creator none.
- Security events ignore every mute preference, and an unread one survives the 90-day clean-up.
- The timer writes "interrupted" within 2 minutes of a machine going silent, with no page open, and writes none when only the server was down.
- Browser check ([`Coding - Browser Testing.md`](../../DiGi.Maintenance/documentation/AI%20Guidelines/Coding%20-%20Browser%20Testing.md)):
  the bell, feed, banners and preferences on desktop and phone, including a hostile machine name rendered as text.

## 9. Changes by document
| Document | Change |
|---|---|
| [01](01%20-%20Overview%20and%20Goals.md) | N10 Transparent |
| [04](04%20-%20Node%20Protocol.md) | Event routes, `eventSerial`, the broker summary in final transitions |
| [05](05%20-%20Database.md) | `node.event`, `node.notification_preference`, `node.job.activity_summary`, retention |
| [07](07%20-%20Security.md) | Privacy section points to §4.1 |
| [08](08%20-%20Tray%20Application.md) | Toasts and the Activity list driven by events; "About this machine's data" |
| [10](10%20-%20Web%20UI.md) | §2.5 Activity and notifications; job details "What this job did"; the Assistant's `list_node_events` |
| [12](12%20-%20Roadmap.md) | Events in phase 1 issues; the `INodeMailSender` seam in phase 1, e-mail in track E (D64) |
| [13](13%20-%20Decisions%20and%20Open%20Questions.md) | D25, D26, D62; Q35 |
