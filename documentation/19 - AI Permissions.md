# 19 — AI Permissions (allow, ask, deny)

The user decides what an AI model may do with their machines, the way coding agents such as Claude Code and OpenCode
ask for permission: each action is **allowed**, **asked** about, or **denied**, and the user can turn an answer into a
rule. Decision D61 (Q34). The tools and tokens are in [10 §4](10%20-%20Web%20UI.md#4-ai-models-choosing-and-using-machines),
the threats in [07](07%20-%20Security.md) (T28, T35).

**The rules are checked by the server, never by the model or the prompt** (`Coding - AI Assistant.md` §1). A model that
ignores them, or that was tricked by text it read, gets a refusal.

## 1. Who the rules apply to
| Subject | Rules | Identified by |
|---|---|---|
| **The AI Assistant** on the site | One set per account | The host's tool code adds the header `X-DiGi-Subject: Assistant` to every node call; the model cannot set or remove it (§7) |
| **Each access token** with the scope `node.run` (an external model or a script) | One set per token | The token itself (§7) |

**An own model changes nothing here** (D109, [23 §6](23%20-%20Own%20AI%20Models.md#6-machines-and-scripts-the-same-rules-for-every-model)): the Assistant has one set of rules, whichever model answers.

The user's own clicks on the page are not limited by these rules. A token with the scope `node.read` can only read,
whatever the rules say: **the scope is the outer limit, the rules work inside it**. `node.run` includes everything
`node.read` allows, so a model needs one token.

### 1.1 Who may let the Assistant use machines (D107)
The machine tools of the AI Assistant need a switch per account, **"Assistant may use machines"**, in the accounts part of the GIS tray. It is stored and read by the rules of
[07 §6.1](07%20-%20Security.md#61-who-may-write-shared-data-d99) (`users.assistant_machines`, off by default; a missing account, a missing column or an error means **no**).

- **Who decides:** the **Superuser** for every account. Once organizations exist (track O, out of scope for now, D76), an **Org Admin** decides for the members of their own
  organization, if the Superuser allowed the function there ([22 §4](22%20-%20Organizations%20and%20Permissions.md#4-functions-and-the-permission-rule)). Today there is no admin role below the Superuser, so only the Superuser decides. It is on for their own account first.
- **Also needed:** the account may use the Assistant at all: the setting "Assistant" per account ([23 §8](23%20-%20Own%20AI%20Models.md#8-who-may-use-an-own-model-d112), D112, issue M2). It says who may chat, not who may use machines, so it alone does not protect the
  machine tools. Without the switch the tools are not offered to the model, and a call is refused.
- **`create_node_script`** needs this switch and "May write own scripts" ([06 §4.3](06%20-%20Script%20Execution%20and%20Packages.md#43-who-may-write-scripts-and-the-record-d106)).
- **The budget** is a limit per account and day for messages and for tokens with DiGi's models. It covers the whole Assistant, because normal chat costs money too. A user's own model has a daily limit of messages instead, and its tokens are not counted against the budget ([23 §7](23%20-%20Own%20AI%20Models.md#7-cost-and-limits)).
  It is built in issue M4, before DiGi's models open to more accounts (D116). The Superuser sets the amounts, for everybody or for one account ([24 §2.4](24%20-%20Settings.md#24-assistants-track-m)), before M4 is deployed, and again when phase 5 starts, from measured use. When it is used up, the Assistant says so and when it continues; running jobs go on.
- **Opening the tools to every account** is the Superuser's decision, and only once the budget works.
- What the Assistant may then do is unchanged: the rules below, with "Ask me" as the default (D61).

Facts: without the switch no machine tool is offered and each refuses a direct call, also with an empty `AllowedUserIds`; a used-up budget stops the next message and no running job.

## 2. Actions and what the user may choose
| Action | Deny | Ask | Allow | Default |
|---|---|---|---|---|
| See machines, scripts, jobs and events | yes | — | yes | Allow |
| Run a signed DiGi script on the user's **own** machines | yes | yes | yes | Ask |
| Run a signed DiGi script on a machine **shared** with the user, or on "any machine I can use" | yes | yes | yes | Ask |
| Cancel a job this subject created | yes | yes | yes | Allow |
| Cancel any other job of the user | yes | yes | yes | Ask |
| Let a job change **shared data** (only an account on the trusted-writer list can, D38) | yes | yes | **no** | Deny |
| Run a script the user or a model wrote (stages 2 and 3) | yes | yes | **no** | Deny |

- **Denied shared data does not block the job:** it runs and its results stay private to the user, as for an account
  that is not a trusted writer (D38). A rule about one script counts here too; with several scripts in a workflow the strictest answer wins.
- The last two actions can never be allowed without asking: the first changes data other people use, the second runs
  code DiGi has not signed. A script also still needs the approval at the machine
  ([08 §5](08%20-%20Tray%20Application.md#5-local-settings)).

**Never possible for a model, with any rule:** pair, rename, share or delete a machine, change the default machine,
clear a machine's dispute mark, delete a job or a workflow, create or use access tokens, change these permissions or a setting of [24](24%20-%20Settings.md), approve its own requests, or change tray settings. Those routes
accept only the user's session. The Assistant acts **with** that session, so the session alone does not keep it out. Two checks in code do, and
neither asks the model:
1. **In the host:** the general endpoint tool (`CallEndpointTool`) may POST only to the path templates in `files/Harness_GIS.json`, compared by the host before
   a request is sent (`Coding - AI Assistant.md` §4). No `node/...` template is listed there, `node/user/jobs` and `node/user/ai/...` included; only the node
   tools of [10 §4.1](10%20-%20Web%20UI.md#41-the-ai-assistant-stage-1-tools-and-stage-3-scripts) call node routes, each a fixed one. The same tool reads other routes freely, so it also refuses **every**
   path, `GET` included, under `node/`, `user/models` and `user/assistant`: otherwise a model could read the user's encrypted key ([23 §4.1](23%20-%20Own%20AI%20Models.md#41-how-the-key-is-kept-d110)).
2. **In the API:** every call a tool makes, to a node route or another one, carries the subject header, and a route that is closed to models answers **403 `NotForModels`** when it sees it.

Facts: the allowlist has no `node/` entry; the general endpoint tool refuses a `GET` on each of the three paths; each closed route refuses a session with the header and accepts the same one without it.

## 3. Modes
A mode sets all defaults at once, so most users never open the table:

| Mode | Meaning |
|---|---|
| **Read only** | The model sees and recommends. It runs nothing |
| **Ask me** (default) | The defaults of §2: every run waits for the user's answer |
| **Automatic on my machines** | Signed scripts run on the user's own machines without asking; everything else as in "Ask me" |
| **Custom** | The user's own choice per action |

**Pause all AI models** is one switch above the modes. While it is on, every subject is limited to nothing, waiting
requests of every subject end `Canceled` (`AiPaused`), and a new request answers 403 `AiPaused`. **Jobs that already exist go on**, because the user may
have wanted them: the switch says how many there are ("2 queued and 1 running job were started by AI models") and offers **Also cancel them**
(`cancelJobs`). The same holds when the rules become stricter: they apply to new requests and to answers still open, and the page offers to cancel the
subject's queued and running jobs.

A paused account also refuses the **reads** of the Assistant and of `node.run` tokens (403 `AiPaused`), and "See" set to **Deny** refuses them with 403
`AiDenied`. A `node.read` token has no permissions of its own: its scope lets it change nothing.

## 4. Rules
A rule narrows an action to a script, a machine, or both:

| Action | Script | Machine | Answer |
|---|---|---|---|
| Run on own machines | Solar radiation | Studio workstation | Allow |
| Run on own machines | any | Laptop | Deny |

- **Order: deny, then ask, then allow.** If several rules match, the strictest one wins, whatever their order in the
  list. If none matches, the mode decides. `Query.NodePermissionResult` is the one function for the page, the Assistant
  and the tokens.
- A rule matches a script by its package **name and trust level**, so it covers later versions signed with the release key
  and never a user's or a model's script that carries the same name.
- A rule matches a machine by its **id**. The name is only a label: the owner of a shared machine can rename it.
- The target counts, not only the machine that ends up running the job. "Any of my machines" matches a machine rule only
  if **every** machine the job could go to is allowed; otherwise the strictest of them applies. "Any machine I can use"
  is always the *shared* action.
- **The allowed machines are fixed with the answer.** For both "any" targets the job stores the machines the rules or
  the user's answer covered (`node.job.allowed_node_ids`), and the claim refuses every other one, so a machine paired or
  shared later never gets the job.
- A workflow is one request. It needs the strictest answer among its steps, and is not asked about again per job. While it waits, the workflow itself is
  `AwaitingApproval` and none of its steps has started.
- **A rule made with "Always allow" remembers which model asked** (`created_by_model` and, for an own model, its id, D117). It is shown with the rule and changes nothing about what the rule allows. Deleting that
  own model offers to delete its rules too ([23 §6](23%20-%20Own%20AI%20Models.md#6-machines-and-scripts-the-same-rules-for-every-model)).
- At most 50 rules per subject. A rule for a deleted machine is removed with the machine; it never falls back to a
  wider one.

**Limits per subject**, which the user may lower or raise up to the account's own limits
([04 §8](04%20-%20Node%20Protocol.md#8-limits-enforced-in-code-not-by-prompt)): 5 active jobs and 20 new jobs per hour
by default. They count inside the account's 20 active and 60 per hour. A workflow counts as one job in all of them (D87). Because one can become
thousands of jobs, a subject also has at most **2 running workflows** by default, inside the account's 5 (D115). At most 20 requests may wait for an answer; more
are refused with 429. Waiting requests do not use up the account's 20 active jobs, so a model cannot block the user's
own; each counts toward the subject's and the account's hourly limit when it is created. A `node.run` token lives at most 30 days.

## 5. Asking
**In the Assistant's chat** the confirmation card of [10 §4.1](10%20-%20Web%20UI.md#41-the-ai-assistant-stage-1-tools-and-stage-3-scripts) is the question:

```
┌ The AI Assistant wants to run 'Solar radiation — buildings' ─────────┐
│ County 1201 Kraków · radii 0, 50, 100 · skip existing                 │
│ Machine  [Studio workstation ▼]  ✓ fits                               │
│ Results stay private to you.                                          │
│ [Deny]   [Run once]   [Always allow this script on this machine]      │
└───────────────────────────────────────────────────────────────────────┘
```

**From a token** nobody is looking at a chat, so the job is created in the state **`AwaitingApproval`**:
1. The caller gets 202 with the job id and `status: AwaitingApproval`, and polls the job as usual. No machine can claim it.
2. The user sees a **Decision** in the bell and in the Nodes tab, with the token's name ("Claude desktop wants to run …"),
   the same card and the same three buttons ([17 §3.4](17%20-%20User%20Information%20and%20Notifications.md#34-account-tokens-and-the-assistant)).
3. **Run** → `Queued`, after the server has checked access, fit, limits, the pause switch and the rules again: an action
   that is now denied stays denied. **Deny** → `Canceled` with
   the reason `ApprovalDenied`.
4. No answer within **24 hours** (the user can choose 1 to 72, [24 §3](24%20-%20Settings.md#3-for-the-user)) → `Canceled` with the reason `ApprovalExpired`, by the 60-second sweep
   ([05 §4](05%20-%20Database.md#4-claim-sql-shape)). The caller is never left waiting.

- **Asking about a cancel** works in the Assistant's chat only, with a card; nothing is stored. A token that may not cancel a job without asking gets
  **403 `AskUser`**, and the user gets a Notice with the button "Cancel the job". It has no waiting state, because a cancel that is answered a day later
  helps nobody.
- The Assistant's card goes through the same check on **Run**; pressing it never overrides a Deny.
- **The server stores the Assistant's request too.** A request with `X-DiGi-Subject: Assistant` whose answer is "Ask" answers 202 with a job or a workflow in
  `AwaitingApproval`, the same as a token's, and the card's buttons call `approve` and `deny` without the header. A cancel the Assistant may not do without asking answers
  403 `AskUser`; the card's button calls `cancel` without the header.
- A create request may carry `reason`, the model's own words.
- The answer covers exactly the stored request: script version, input and target. The user may change the machine in the
  card; the model cannot change anything afterwards.
- Every value in the card comes from the server's data. The model's `reason` is shown as quoted text, marked as the
  model's own words, rendered with `textContent` and cut at 300 characters.
- **The card carries the estimate** when there is one ([25 §3](25%20-%20Runs%20and%20Results.md#3-estimate-and-trial-run-d127), D127). A trial is a run like any other, and an answer for it is no answer for the full run.
- **A corrected run** after a failure shows only what differs, computed by the server. After 2 in a row without the user's click the next one always asks, whatever the rules and the mode say ([25 §7](25%20-%20Runs%20and%20Results.md#7-explain-this-failure-d131), D131).
  **Not built yet:** nothing records that a job corrects another one (`corrected_from_job_id`), so this rule comes with the Assistant's corrected run.
- **"Always allow"** creates the narrowest rule: this script on this machine (with the target "any of my machines": this
  script on own machines). It is not offered for an action that cannot be allowed (§2), and the
  server refuses such a rule with 400.
- Only the web page answers, with the user's session. The tray cannot: it knows the machine, not the user.

## 6. Where the user sets it
Settings → **Integrations**, card **AI permissions**: the pause switch, the Assistant's mode, and one mode per `node.run`
token. "Custom" opens the table of §2 and the rules of §4. Each rule shows when and how it was created ("from a
question by My Claude, 18 Dec") and has a delete button. Creating a `node.run` token asks for its mode on the same form.

- **Loosening needs a fresh session** (signed in within the last hour), as deleting a machine does: a new Allow, a mode
  with more rights, a higher limit, or "Always allow" in a card. Tightening and pausing work at once.
- Choosing **Automatic** or **Allow** shows what it means: "The model can start calculations on your machines without
  asking. Text it reads, for example a web page, could trick it into starting one. It cannot change shared data, run
  unsigned scripts or manage your machines."
- Every loosening is a **Security** event, every automatic run a normal job event with the subject and the rule that
  allowed it ("Allowed by: Solar radiation on Studio workstation"). Jobs show the badge "Started by Claude desktop".

## 7. Protocol, storage and code
| Part | Design |
|---|---|
| Routes (session only) | `GET node/user/ai/permissions`, `POST node/user/ai/permissions` (one subject's mode, actions, rules and limits), `POST node/user/ai/pause` `{ paused, cancelJobs }`, `POST node/user/jobs/{id}/approve` `{ nodeId?, always }`, `POST node/user/jobs/{id}/deny`, and the same two for a workflow (`node/user/workflows/{id}/…`) |
| Who is asking | Derived by the server from the credential, stored as `node.job.created_by`, and never read from the body: a personal access token → `AccessToken` with its id; a session with `X-DiGi-Subject: Assistant` → `Assistant`; a session without it → `User`. The header can only lower what a request may do, so forging it gains nothing. An unknown value is refused with 400. The browser relay neither sends nor forwards it |
| Budget | The chat that leads to a run counts against the limits of the model that answers (§1.1): messages and tokens with DiGi's models, messages only with an own one. This is the per-user budget that `Coding - AI Assistant.md` §8 requires before a host is opened beyond an allowlist. It comes with issue M4 (D116) and stays a condition of phase 5 ([12](12%20-%20Roadmap.md)) |
| Routes a `node.run` token may call | The list of [04 §6.1](04%20-%20Node%20Protocol.md#61-what-a-token-may-call): start and cancel a job or a workflow, and every `node.read` route. Each write checks the rules of §4 |
| Table `node.ai_permission` | One row per subject: `id uuid` PK, `user_id` + e-mail copy ([05 §1.1](05%20-%20Database.md#11-the-account-key-and-the-user-directory)), `subject smallint` (`NodePermissionSubject`: `Undefined = 0`, `Assistant = 1`, `AccessToken = 2`), `access_token_id uuid NULL`, `mode smallint` (`NodePermissionMode`: `Undefined = 0`, `ReadOnly = 1`, `AskMe = 2`, `AutomaticOwnMachines = 3`, `Custom = 4`), `settings jsonb` (actions, rules, limits; ≤ 32 KiB), `updated_at`. `UNIQUE NULLS NOT DISTINCT (user_id, subject, access_token_id)` |
| Pause | `node.ai_pause`: `user_id` PK, `paused_at`. Checked before the rules |
| Answers | `NodePermission`: `Undefined = 0`, `Deny = 1`, `Ask = 2`, `Allow = 3`. `Undefined`, an unknown value or unreadable settings count as `Deny` |
| No row | "Ask me" |
| Job | `NodeJobStatus.AwaitingApproval = 6` (active, never claimable); `NodeJobReason.ApprovalDenied = 17`, `ApprovalExpired = 18`, `AiPaused = 19`; `node.job.permission` `jsonb NULL`: the answer and the rule that gave it, for the audit; `node.job.allowed_node_ids` `uuid[] NULL` (§4) |
| Table `node.access_token_notice` | The `node.*` tokens already told about, so the **Security** event of [17 §3.4](17%20-%20User%20Information%20and%20Notifications.md#34-account-tokens-and-the-assistant) is written once. The 60-second sweep writes it; the first sweep after the deployment also tells about tokens that exist already |
| Errors | 403 `AiPaused`, 403 `AiDenied`, 403 `AskUser`, 403 `NotForModels`, 403 `SessionNotFresh`, 429 at a limit of the subject |
| Token identity | `IAccessTokenValidator.EmailAsync` returns only the owner's e-mail, for one scope. The rules need the token's **id** and name and more than one accepted scope, so DiGi.WebAPI gets a second method that returns an `AccessTokenIdentity` (e-mail, id, name, scope). Existing callers stay as they are |
| Revoked or expired token | Its requests still waiting are cancelled by the sweep, its row is deleted with the token; running jobs go on and stay listed |

## 8. When it is built
| Phase | What |
|---|---|
| 1–2 (pilot) | `node.read` only. No model runs anything |
| 3, after the pilot gate | The rules engine, the AI permissions card, `AwaitingApproval`, the `node.run` scope |
| 5, first part | The Assistant's `run_node_job` uses the same rules; its card gains "Always allow" |
| 4–5 | The action for scripts written by the user or a model |

**Facts:** a table of cases for `Query.NodePermissionResult` (deny beats ask beats allow, no match → mode, an unknown value →
deny, a target with one denied machine); a `node.read` token cannot create a job with any rules; every session-only route
refuses a token; `AwaitingApproval` is never claimed; a rule for a signed script does not match an unsigned one with the same name; a machine
paired after the answer does not get the job; an approval after the rules became stricter is refused; a
request older than the chosen time is cancelled; a workflow started by a token passes the same table of cases, creates no job before the answer, and a third running one of
the same subject is refused with 429; pause stops new runs of every subject, and cancels existing jobs only with `cancelJobs`; a token's cancel under "Ask"
→ 403 and one event; loosening without a fresh session → 403;
settings that allow shared data or unsigned scripts are refused with 400. Browser check of the card on desktop and phone.

## 9. Alternatives considered
| Alternative | Why not |
|---|---|
| Read only for external models | No automation, and the last step always needs the website |
| One fixed set of limits for everyone | Too strict for a nightly script, too loose for a model that reads web pages. The user knows which it is |
| Rules in the prompt or in the client | A tricked model or another client ignores them |
| Allow everything, shared data included | One bad instruction would change data other people use |
| Approve in the tray | The tray is signed in as a machine, and on a shared machine another person sits in front of it |
