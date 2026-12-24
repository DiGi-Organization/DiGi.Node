# 23 — Own AI Models (the user's key or the user's computer)

Today every DiGi assistant answers with a model the operator provides and pays for. This document lets each user connect **their own
model** in Settings: a cloud model with their own key, or a model that runs on their own computer (LM Studio, Ollama). The assistant
then works as before, machine tools and scripts included. Owner request of 2026-12-18 (D109). The owner also decided who may use it (D112), which services are
offered (D113) and when it is built (D114).

It applies to **every assistant built on `DiGi.Harness`**: the GIS Assistant on `gis.digiproject.uk` and the planned 3D View assistant on
`digi.digiproject.uk` (DiGi.WebAPI.UI#5). Both use the same chat controller, and both show the same Settings page (D50), so it is built once.

## 1. What exists today
Read from the code on 2026-12-18:

- The whole conversation loop (`Modify.RunTurnAsync`) runs on the **web server**. It calls the model, runs the tools and repeats.
- The models are the list `Providers` in one server file, `Harness.json`, with the operator's keys. Every user sees the same list.
- Two protocols are supported, **Anthropic Messages** and **OpenAI Chat Completions**. LM Studio, Ollama and most cloud services offer one of them, so no new
  protocol is needed.
- A "local" model in that file (`http://localhost:1234`) means a model **on the web server**. The server cannot reach a model on a user's PC.
- There is no limit on the size of a model's answer or on the number of tools it may call in one step. With trusted services this did not matter.

## 2. The ways to use an own model
| Way | What the user does | Where the conversation runs | Status |
|---|---|---|---|
| **A. Cloud model, own key** | Picks a service in Settings, pastes an API key, picks a model | DiGi assistant → the service, with the user's key | New (§4) |
| **B. Model on the own computer** | Turns on "Use the model on this computer" in the DiGi Node tray, then picks it in Settings | DiGi assistant → DiGi Node on that PC → LM Studio or Ollama | New (§5) |
| **C. Own program with an access token** | Connects Claude Desktop, Claude Code or a script to the DiGi API with a token | In the user's program, not in the DiGi assistant | Already designed ([10 §4.2](10%20-%20Web%20UI.md#42-external-ai-models-with-a-personal-access-token), D61) |

**A subscription is not a key.** A Claude Pro or Max plan may not be used through another company's product: Anthropic asks such products to use
API keys. ChatGPT Plus does not include API use either. The form says so: "You need an API key. A Claude or ChatGPT subscription does not work here." A
user who has only a subscription can use way C with the program that belongs to it.

## 3. What the user sees
Settings → **Integrations**, a new card **AI models** above "AI permissions":

```
┌ AI models ────────────────────────────────────────── [Add a model…] ┐
│ ● DiGi: Claude Opus 5.5              provided by DiGi               │
│ ● My Claude      Anthropic · claude-opus-5-5 · key …x7Qa  [Default]  │
│   Works, can use tools · tested 18 Dec · last used today   [Test] 🗑 │
│ ● Studio model   LM Studio on Studio workstation · qwen3-32b        │
│   Answers, but cannot use tools: chat only                 [Test] 🗑 │
└─────────────────────────────────────────────────────────────────────┘
```

- **Add a model** asks "Cloud service" or "My computer". For a service: the service (a list), the key, then the model from the list the service
  returns for that key. For a computer: one of the user's machines that offers a model (§5). "My computer" explains the steps when no machine offers one.
- **The key is shown never again**, only its last four characters. It can be replaced or deleted.
- **Test** runs by itself after adding, and on request. It sends the assistant's real instructions and tool descriptions with one harmless tool to call, and checks the answer. So it also finds a
  model whose context is too small, which is common for local models. The result is one of: *Works, can use tools* · *Answers, but cannot use tools: chat only* · *The instructions do not fit: raise the
  model's context length* · *The key was refused* · *No answer*.
  - **Before it runs, the form says what it sends and where,** as the chat does: "The test sends the assistant's instructions and tool descriptions to **your Anthropic account** and costs a
    little there." For a model on a computer: "… to **Studio workstation**."
  - A test on request needs a **fresh session**, and an account can run 10 tests per hour (D116), because each one spends the user's money. While it runs the button shows "Testing… (up to
    2 minutes)" with **Cancel**; a page that is closed ends the test.
- **Default:** one of the models, for new chats on both sites. The chat panel has the picker it has today, with the user's own models in it. A chat keeps its model until it ends.
- The chat panel always names where the conversation goes: "Answers come from **your Anthropic account**", "… from **Studio workstation**", "… from DiGi's model at Anthropic".
- **At the limit (10 models)** "Add a model…" is disabled and says why: "You have 10 models, the most an account can have. Remove one first."
- Advice next to the key field: create a separate key for DiGi and set a monthly spending limit at the service.

**No silent change of model (D111).** When the user's model does not answer, the assistant says so and offers the picker. It never continues with another model by itself: that
would send the conversation to a company the user did not choose, or spend money nobody agreed to. The same holds the other way round.

| Problem | Message |
|---|---|
| Key refused | "Anthropic refused your key. Replace it in Settings → Integrations." |
| No credit, or a limit at the service | "Your Anthropic account has reached its limit. Check it there, or choose another model." |
| Computer off | "Studio workstation is not connected. Turn it on, or choose another model." |
| Computer goes off during an answer | The part already received stays, marked "Incomplete: the connection to Studio workstation was lost." with **Try again** |
| Computer answers another chat | "Studio workstation is answering another chat. Try again in a moment." |
| The model program is not running | "LM Studio on Studio workstation does not answer. Start its server, or choose another model." |
| Too many requests at the service (429) | "Anthropic asks to wait. Try again in 20 seconds." with the time from `Retry-After`, if it sends one |
| The service has a fault (5xx, or no answer) | "Anthropic has a problem at the moment. Try again later, or choose another model." |
| The model no longer exists at the service | "Anthropic no longer offers this model. Choose another one in Settings → Integrations." |
| A tool call that is cut off or is not valid JSON | The tool is not run. The model gets an error result and may try again within the step limit; after that the chat says "The model's answer was incomplete." |
| The connection was deleted during a chat | The current answer ends normally. The next message says "This model was removed. Choose another one." |
| Daily limit reached (§7) | "You have used today's 200 messages with your own models. It continues tomorrow at 00:00 UTC." |

## 4. A cloud model with the user's own key
### 4.1 How the key is kept (D110)
The key can spend the user's money, so a stolen database or a stolen session must not be enough to read it.

```mermaid
flowchart LR
    B["Browser<br/>(key typed once)"] -- HTTPS --> W["Web server<br/>encrypts with its own secret"]
    W -- "encrypted key" --> A["User API + database<br/>(cannot read it)"]
    A -- "encrypted key, for one turn" --> W
    W -- "HTTPS, the user's key" --> P["The chosen service"]
```

- The **web server** encrypts the key with AES-256-GCM before it is stored. The **database server** stores only the encrypted form. The secret that opens it is in
  `user files/ModelKeys.json` on the web server, shared by both sites, and nowhere else. So the database, its backups and its administrator's tools show nothing usable.
- The encrypted key is bound to its account, connection and service (associated data of AES-GCM). Copied to another row or account, it does not open.
- No route returns the key. The encrypted form is returned only on `GET user/models/{id}/secret`, to the account's own session. It is useless without the web server.
  **The route is closed to models:** a token and a call with `X-DiGi-Subject: Assistant` get 403 `NotForModels`, and the general endpoint tool refuses every path under `user/models` and
  `user/assistant` itself, `GET` included, although it may read other routes freely ([19 §2](19%20-%20AI%20Permissions.md#2-actions-and-what-the-user-may-choose)). It asks for no
  fresh session, because the web server calls it for every message and a chat would otherwise stop one hour after the sign-in.
- The key is decrypted for one turn, lives in memory, and is never logged, exported, put into an error text or sent to the model. Text of a service's error passes through a filter that
  removes the key and anything that looks like one, because some services repeat part of it.
- **The secret has a number**, so it can be changed: new keys use the newest one, and an old one is encrypted again at its next use. If the secret is lost, the users enter their keys
  again. Nothing else is lost, so it needs no backup.
- **What this does not stop:** whoever controls the web server can read a key while it is used. No design in which the server calls the service can prevent that. This is
  why the form advises a separate key with a spending limit.

### 4.2 Only known addresses
A user chooses a **service from a list** and never types an address. Otherwise the server could be told to call any address, machines in its own network included. The list
is in `Harness.json` (`UserProviders`: name, protocol, address, the page where a key is created), so the operator adds a service without a release. At the start (D113): Anthropic,
OpenAI, Google Gemini, Mistral, DeepSeek and OpenRouter; the last one gives access to many models with one key. A service enters the list only after the test of §3 passes with it.

**Redirects are refused.** Measured on 2026-12-18 with .NET 10.0.16: when a server answers with a redirect (307) to another address, `HttpClient` drops the `Authorization` header but
sends **`x-api-key` and the whole conversation** to the new address. The client for models therefore uses `AllowAutoRedirect = false`. The assistant's client follows redirects today, so this is worth
changing before any user key exists.

## 5. A model on the user's own computer
The web server cannot reach a user's PC, and nothing may connect **to** a user's machine ([03 §1](03%20-%20Architecture.md)). DiGi Node already keeps a connection from that PC to the server, so it carries
the conversation. The user opens no port and installs no tunnel.

```mermaid
sequenceDiagram
    participant H as Assistant (web server)
    participant N as DiGi.Node.WebAPI
    participant T as DiGi Node tray
    participant M as LM Studio / Ollama
    T->>N: GET node/models/requests?wait=25 (held open)
    H->>N: POST node/user/models/{nodeId}/complete (user's session)
    N-->>T: the request
    T->>M: POST http://127.0.0.1:1234/v1/chat/completions
    M-->>T: the answer, piece by piece
    T->>N: POST node/models/requests/{id}/chunks (several a second)
    N-->>H: the answer as a stream
```

**In the tray** (setting `OfferModel`, off by default):
- "Use the model on this computer in my DiGi assistants". The tray looks for LM Studio (port 1234) and Ollama (port 11434); another port can be entered. It shows the models found, and the user ticks the ones to offer (`OfferedModels`).
- **Only the tray can turn it on**, and only for the account that paired the machine. Neither co-owners, members nor the web page can. The tray asks for requests only while it is on, so a
  compromised server cannot switch it on.
- If the local program wants its own token, it is entered in the tray, encrypted with Windows DPAPI, and never sent to the server.
- The window shows "Your model answered 12 requests today" and a switch to stop at once.

**What the tray sends and where:**
- Only to `127.0.0.1` on the chosen port, only to the paths `/v1/chat/completions` and `/v1/models`, with no redirect and no proxy. The server can choose neither an address nor a path.
- Only known fields of a request (`model`, `messages`, `tools`, `tool_choice`, `max_tokens`, `temperature`, `stream`, `stream_options`). Everything else is dropped, because a local program
  may offer more: LM Studio, for example, can let a request use plug-ins installed on that PC.
- **The allowed fields have rules of their own** (D119), and the tray refuses a request that breaks one:
  - `model` must be one the user ticked. A server that was taken over can therefore not start another model on that PC, or load a large one.
  - `tools` holds only entries of `type: "function"` with a name, a description and a parameter schema, at most 64. Every other type is refused, because it could name something the
    local program runs by itself. A function entry is only text for the model: nothing on the PC runs it.
  - `tool_choice` is `none`, `auto`, `required` or the name of a function in the same request.
- The tray never runs a tool itself. The model only answers; tools run where they run today.

**On the way:**
- DiGi.Node.WebAPI holds a request and its answer in memory only while it passes them on, never in the database or a log. The finished answer is then part of the chat, which the assistant
  holds like every chat today: in the web server's memory, until it ends or has been idle for 120 minutes. If a server restarts, the turn ends with a clear message and the user sends it again.
- One request at a time per machine; others wait up to 60 s and then end with "is answering another chat" (§3). Cancel in the chat stops the model: the answer to the next `chunks` call says `cancel: true`.
- The server sends its first byte at once and a comment line every 15 s, because Cloudflare ends a request that is silent for 100 s and a local model may read a long prompt for minutes.
- The answer goes up in small posts (about four a second), because a proxy may hold back a request body that is sent slowly as a stream.
- A model in use needs memory and the graphics card. Free memory is already in the heartbeat, so the machine takes fewer jobs then. Graphics memory is not: the card says "A calculation on the graphics card and
  your model may slow each other down".
- Way B needs a paired machine and therefore phase 1. Way A does not.

### 5.1 The chunk protocol (D119)
`GET node/models/requests?wait=25` answers 204, or `{ requestId, body }`, where `body` is the request with the fields above. The server repeats the same request until its first chunk
arrives, so a lost answer loses nothing; the tray ignores a `requestId` it already works on.

`POST node/models/requests/{id}/chunks`:

| Field | Meaning |
|---|---|
| `seq` | 0, 1, 2 … without gaps |
| `text` | The next piece of the local program's event stream, unchanged, at most 256 KiB. Empty = "still working" |
| `done` | `true` on the last one |
| `error` | Only with `done`: `UserModelRequestError`: `Undefined = 0`, `ProgramNotRunning = 1`, `ModelNotOffered = 2`, `RequestRefused = 3`, `TrayClosing = 4`, `Failed = 5` |

The answer is `{ cancel, nextSeq }`.

- **Order and repeats:** the server takes only the `seq` it expects. One it already has is answered with 200 and ignored, so the tray may repeat a post whose answer was lost. A gap is
  answered with 409 and `nextSeq`, and the tray sends again from there. It keeps what was not confirmed in memory, at most 2 MiB.
- **Who may post:** only the node session of the machine that got the request. An unknown, finished or foreign id answers 404, and the tray stops the model.
- **Silence:** while the model reads a long prompt the tray sends an empty chunk every 10 s. If the server hears nothing for 25 s, or no machine fetches the request within 30 s, the turn ends
  with "is not connected". There is no resume: after a restart of the tray the user sends the message again.

| What happens in the middle of an answer | Result |
|---|---|
| The machine is removed or its key revoked | The next post gets 401 and the tray stops the model. The server ends the turn at once |
| The connection (`user_model`) is deleted | The current answer ends normally, the next message is refused (§3) |
| The tray updates, exits or the switch is turned off | The tray stops the model and sends `done` with `TrayClosing`. `UpdateWhenIdle` waits until no model answers |
| The computer sleeps or loses the network | The 25 s rule |
| The server restarts | The post gets 404 and the tray stops the model |

## 6. Machines and scripts: the same rules for every model
An own model gets **no additional rights and no fewer tools**. It replaces only the part that answers; the tools still run on the server as the user:

- The switch "Assistant may use machines" (D107) and, for scripts, "May write own scripts" (D106) stay necessary. They are about what may happen to machines and data, not about who pays.
- The allow, ask and deny rules of [19](19%20-%20AI%20Permissions.md) apply unchanged. There is one set for the assistant, whichever model answers, and the default stays **Ask me**. The rules are checked by the server.
- A script the model writes passes the same compiler, sandbox and confirmation at the machine ([10 §4.1](10%20-%20Web%20UI.md#41-the-ai-assistant-stage-1-tools-and-stage-3-scripts)).
- **A small model is easier to trick** and makes more mistakes with tools. When the assistant's mode is "Automatic on my machines", the page says this while a new model is added.
- **A rule remembers its model** (D117). "Always allow" pressed for a request stores which model made that request: the name, and for an own model its id. The rule itself works for every model, as before. When
  the user deletes an own model, the page lists the rules that began with it and offers **Delete these rules too**, chosen beforehand: a model that talked the user into a rule must not leave it
  behind ([19 §4](19%20-%20AI%20Permissions.md#4-rules)).
- A job records which model asked for it (`created_by_model`, for example "My Claude (claude-opus-5-5)"), and Jobs shows it: "Started by the Assistant with My Claude".
- A model that cannot use tools can chat but not start anything. The chat says so at the top.

## 7. Cost and limits
The user pays the service directly; DiGi neither sees nor adds a price. The daily budget of D107 for messages and **tokens** counts only DiGi's own models. Own models have a daily limit of messages
(D116), so that somebody with a stolen session, or a script in a loop, cannot spend the user's money without end. It does not replace the spending limit at the service, because one message can be long.

| Limit | Value |
|---|---|
| Own models per account | 10 (`assistant.maxOwnModels`) |
| Messages per account | 60 per hour (`assistant.messagesPerHour`), 1 at a time per chat, whichever model answers |
| Messages with own models per account and day | 200 (`assistant.ownMessagesPerDay`); the user can choose a lower number in the card AI models |
| Messages and tokens with DiGi's models per account and day (D107) | `assistant.messagesPerDay`, `assistant.tokensPerDay`: 0 until the Superuser sets them, before issue M4 is deployed |
| Tests on request | 10 per hour |
| Tool steps per message | As today (`MaxToolIterations`) |
| Tool calls in one step | 16; the rest get "Too many calls in one step" (new; unlimited today) |
| Answer of one model call | 2 MiB of text, then the call ends (new; unlimited today) |
| Request to an own computer | 4 MiB, 10 minutes |

- The named values are settings in the user database, for everybody or for one account, each with a range ([24 §2.4](24%20-%20Settings.md#24-assistants-track-m), D124). So both sites use the same ones, and a change needs no deployment.
  **The two for DiGi's models start at 0,** so a forgotten value opens nothing. A value that cannot be read refuses the message.
- **The count is kept in the user database** (`assistant_usage`, §11), not in memory, so a restart does not reset it and both sites count together. A day is a day in UTC.
- The assistant adds the message before the first model call and the tokens after each call, and stops when a value is reached. So a day can pass the token budget by one model call at most.
  If the count cannot be read or written, the message is refused.

The panel shows the tokens used in a chat, as today, so the user can compare with the bill.

## 8. Who may use an own model (D112)
The list `AllowedUserIds` decides today who may use the assistant at all, and an empty list means everyone. With own models there are two questions: who may chat, and who may spend the operator's money. **One
setting per account in the GIS tray**, "Assistant":

| Value | Means |
|---|---|
| **Off** (default) | No assistant |
| **Own models only** | The user connects a model and pays for it |
| **DiGi and own models** | Also the models the operator pays for |

It follows the rules of [07 §6.1](07%20-%20Security.md#61-who-may-write-shared-data-d99) (stored with the account, a missing value or an error means Off; `users.assistant_access`, `AssistantAccess`: `Undefined = 0` (never set, counts as Off), `Off = 1`,
`OwnModels = 2`, `AllModels = 3`). The owner's account starts with the third value. `AllowedUserIds` then goes away, and with it the trap that an empty list means everyone. **An account that uses the assistant today loses it until the operator sets its value,** so the owner sets every existing account before issue M4 is deployed.
The GIS tray shows for this how many accounts still have no value set by hand, with their names. Every change is written to the server log ([05 §2.1](05%20-%20Database.md#21-tables-and-columns-in-the-user-database)). The kill switch `Enabled` stays and
stops own models too.

## 9. Security
| Risk | Answer |
|---|---|
| **A user's key is stolen** (database, backup, log, error text) ([07](07%20-%20Security.md) T36) | Encrypted on the web server, the secret only there, bound to account and service, never returned, filtered from error texts; advice for a separate key with a limit. Left over: control of the web server |
| **A thief of a session adds their own model as the default** and then reads the user's chats and steers the assistant (T36) | Adding, changing or deleting a model and changing the default need a **fresh session** (signed in within the last hour, issue 1.16). Each is a Security event once the bell exists; the chat always names its model |
| **A thief of a session spends the user's money** by chatting or testing (T36) | 60 messages per hour and 200 per day, 10 tests per hour with a fresh session (§7), and the advice to set a limit at the service. Left over: 200 messages a day until the user notices |
| **A name from a service or a local program gives orders or breaks the page** (T37) | Model names are treated like machine names ([10 §4.1](10%20-%20Web%20UI.md#41-the-ai-assistant-stage-1-tools-and-stage-3-scripts)): one with control characters or more than 200 characters is not offered; others are shown cut at 60 characters, as text only, in the picker, the card and the Jobs badge |
| **The server is sent to a foreign address** (T37) | A list of services, no typed address, HTTPS only, no redirects. A local address exists only inside the tray |
| **A hostile or broken model** answers endlessly, calls hundreds of tools, or sends harmful text (T37) | The limits of §7; tool inputs are checked as today; the chat shows no HTML, images or automatic links. The model was never trusted (`Coding - AI Assistant.md` §1) |
| **The way to the own computer is misused** (T38) | On only at the machine, one account, one address, two paths, known fields only, offered models only, function tools only. A compromised server could make the model work, but reach nothing else on that PC |

The assistant's instructions and tool descriptions go to the user's model, so the user can read them. They hold no secret, and must never hold one.

## 10. Privacy
- The chosen service gets the conversation, the results of the tools and the assistant's instructions, under the **user's** contract with it. **The results can hold other people's data:** names and addresses in GIS
  data, names of people who share a machine with the user, and text of their events.
- **The form says this before the first key is saved,** and the user confirms it: "Your messages and everything the assistant looks up for you go to **Anthropic** under your own contract: GIS data with
  addresses, your machines and jobs, and names of people who share machines with you. DiGi cannot call this data back." The chat panel keeps the short line of §3.
- **No allowlist of providers per capability (D120).** The operator's list of services (`UserProviders`, §4.2) is the only one, and the
  user chooses within it for all capabilities. The text above replaces the list per capability. `Coding - AI Assistant.md` §9 records this deviation (issue M7, [DiGi.Maintenance#26](https://github.com/DiGi-Organization/DiGi.Maintenance/issues/26)). The legal texts come later (D105).
- With way B nothing of the conversation goes to an AI company. It passes DiGi's server, which stores nothing of it and holds the chat in memory as it holds every chat today (§5).
- DiGi keeps: service, model name, encrypted key, its last four characters, time of adding, last use and last test. All of it is deleted with the connection or the account. The number of messages and tokens per day is kept for 90 days, or until the account is deleted. A row is added to "What DiGi Node collects"
  ([17 §4.1](17%20-%20User%20Information%20and%20Notifications.md#41-what-digi-node-collects-panel)).
- Members and co-owners of a machine do not see that it offers a model.

## 11. Data, routes and code
**Table `user_model`** in the user database (created by `DiGi.User.PostgreSQL`; not in `node_main`, because way A works without DiGi.Node):

| Column | Type | Notes |
|---|---|---|
| `id` | `uuid` PK | |
| `user_id` | `integer NOT NULL` | Foreign key to `users`, deleted with the account |
| `kind` | `smallint NOT NULL` | `UserModelKind`: `Undefined = 0`, `Cloud = 1`, `OwnComputer = 2` |
| `name` | `text NOT NULL` | 1–60 characters, no control characters; unique per account |
| `provider` | `text NULL` | Name from `UserProviders`. A service removed from the list makes the connection unusable, with a message |
| `model` | `text NOT NULL` | As the service or the local program names it, at most 200 characters |
| `key_encrypted`, `key_nonce`, `key_version`, `key_hint` | `bytea NULL`, `bytea NULL`, `smallint NULL`, `text NULL` | §4.1; `key_hint` = last four characters. All `NULL` for an own computer |
| `node_id` | `uuid NULL` | The machine, for an own computer. No foreign key (another database); a removed machine shows "Machine removed" |
| `is_default` | `boolean NOT NULL DEFAULT false` | At most one per account (partial unique index) |
| `created_at`, `last_used_at`, `tested_at`, `test_result` | `timestamptz`, `smallint` | `UserModelTestResult`: `Undefined = 0`, `Works = 1`, `ChatOnly = 2`, `ContextTooSmall = 3`, `KeyRefused = 4`, `NoAnswer = 5` |

**Table `assistant_usage`** (D116), in the same database: `user_id integer` (foreign key to `users`, deleted with the account), `day date` (UTC), `own_model boolean`, `messages int`, `tokens bigint`; primary key
`(user_id, day, own_model)`. Rows are kept 90 days.

Routes of the API:

| Route | Purpose |
|---|---|
| `GET user/models` | The account's connections, without the encrypted key |
| `POST user/models`, `POST user/models/{id}/update`, `DELETE user/models?id=` | Add, change, remove. Fresh session |
| `POST user/models/{id}/default` | Fresh session |
| `GET user/models/{id}/secret` | The encrypted key, for the web server's turn. Closed to models (§4.1) |
| `POST user/models/{id}/status` | `{ testResult?, used?, key? }`: the result of a test, the time of the last use, and the same key encrypted again with a newer secret (§4.1). Changes nothing else; a `key_version` that is not higher is refused. A thief of a session could store a key that does not open; the user then enters theirs again, and nothing is revealed |
| `GET user/assistant/settings`, `POST user/assistant/settings` | The effective limits, and the user's own lower one ([24 §6](24%20-%20Settings.md#6-storage-and-code)). The `POST` needs a fresh session |
| `POST user/assistant/usage` | `{ ownModel, messages, tokens }`: adds to today's count in one statement and answers with the totals. A negative number is refused, so nobody can win room with it |
| `POST node/user/models/{nodeId}/complete` | Way B: one model call, answered as a stream. The account that offers the model, only with its own session |
| `GET node/user/models` | Way B: the caller's machines that offer a model, with the model names |
| `GET node/models/requests?wait=`, `POST node/models/requests/{id}/chunks` | Way B, called by the tray with its node session (§5.1) |

Routes of the web server itself, in DiGi.Harness.WebAPI. They need the readable key, the list `UserProviders` or the assistant's instructions, which only the web server has, so the API has no twin of them:

| Route | Purpose |
|---|---|
| `GET harness/harnesschat/services` | The services of `UserProviders`: name and the page where a key is created |
| `POST harness/harnesschat/models/available` | `{ provider, key }` or `{ id }`: the models the service offers for a new or a stored key. A new key is used for this one call and not kept. Fresh session, 10 per hour |
| `POST harness/harnesschat/models/{id}/test` | The test of §3. Fresh session, 10 per hour. Stores its result through `user/models/{id}/status` |

- The **user and web server routes** are **session only**: a personal access token is refused. A call with `X-DiGi-Subject: Assistant` is refused on all of them, with 403 `NotForModels`. A model can neither add nor read a model.
- Every `POST` accepts only JSON (`HasJsonContentType()`, [10 §6](10%20-%20Web%20UI.md#6-relay-routes-digiuserwebapiui)) and has a `[RequestSizeLimit]`.
- The relay of DiGi.User.WebAPI.UI encrypts the key before it passes it on. This is the one place where it does more than add the header and rename the path ([10 §6](10%20-%20Web%20UI.md#6-relay-routes-digiuserwebapiui)), and the
  one exception to rule A1 of [20 §2](20%20-%20Android%20App%20%28Future%29.md#2-rules-the-current-work-follows): a later phone app would open this page for adding a key.
- In `DiGi.Harness` a user's connection becomes a `ProviderConfiguration` for one turn. The session stores its id (`own:<id>`), never the key, and looks it up again for each message, so a deleted connection stops at the next message.

## 12. Facts and checks
- The key: not in any answer, log line, error text or export, with a service that repeats it in its error; a changed byte, another account's id, another service and another connection each fail to open; an old secret number still opens and is renewed.
- A redirect is not followed, and neither the key nor the conversation arrives at the second address.
- Each changing route refuses a token, a session that is not fresh, and the Assistant's header; another account's id answers 404. `secret` refuses a token and the header, and works with a session that is no longer
  fresh; the general endpoint tool cannot read any path under `user/models` or `user/assistant`.
- Limits: the 201st message of a day with own models is refused, also after a restart and on the other site; a missing value for DiGi's models refuses; a changed limit counts for the next message on both sites, and the user's own lower limit wins; an unreachable count refuses; two messages at the same moment are both
  counted; the 11th test in an hour is refused.
- A model name with control characters is not offered, and one that looks like HTML appears as text in the picker and the Jobs badge.
- Deleting a model offers exactly the rules that began with it, and deletes none when the user unticks them.
- A failing own model never leads to a call of another model, and a failing DiGi model never to the user's.
- An endless answer, 100 tool calls in one step and a broken stream end with a message, and the next message works.
- Way B: no request reaches the tray while the switch is off; another account's session gets 404; an address, a path or an unknown field in a request changes nothing; a model that is not offered and a tool that is not a function are refused; a disconnect in the middle, a cancel, a server restart, a removed machine and
  an update of the tray each end the turn within 30 s; a repeated chunk appears once, a gap is sent again, and a chunk from another machine gets 404.
- Who may use it: Off, a missing value and an unknown value each refuse the chat; "Own models only" never reaches a DiGi model, also when the request names one; the kill switch stops both.
- The change to the new setting (D112): after the update an account without a value gets a plain refusal, the owner's account has the third value, the tray lists the accounts without a value, and each change leaves one log line with
  the old and the new value.
- Permissions: the table of cases of [19 §8](19%20-%20AI%20Permissions.md#8-when-it-is-built) gives the same answers with an own model.
- By hand, in a real browser on desktop and phone: one key of each listed service, LM Studio and Ollama, each with a question that needs a tool.

## 13. Alternatives considered
| Alternative | Why not |
|---|---|
| Keep the key only in the browser and send it with every message | It would be readable by any script error on the page, and has to be entered again on every device |
| The browser calls the model directly | The conversation loop and its tools would have to move into the page, where the user's limits are no longer checked in one place. Many services refuse calls from a page, and Chrome asks for permission before a site may reach a program on the PC |
| The user enters any address, for example a tunnel to their PC | The server would call addresses chosen by strangers, and a local model without a password would be open to the internet. A company's own server can be added to the list by the operator (D113) |
| The API server calls the service, so that the web server never sees the key | The secret and the keys would be on one machine, and each call takes a longer way |
| Store keys in plain text, as `Harness.json` does with the operator's | One copy of the database would give away every user's money |
| Only way C (own program with a token) | The user would not have DiGi's assistant, its 3D View tools or its confirmation cards |

## 14. Order of work
The issues are in [12, track M](12%20-%20Roadmap.md#track-m-own-ai-models-d109). **Way A does not need DiGi.Node** and can be built beside phase 1. **Way B** comes after the pilot (D114), because it needs the paired
tray. The machine tools come with phase 5 for every model.

## Sources
Read on 2026-12-18:
- DiGi.Harness and DiGi.Harness.WebAPI 0.8.0 source: `RunTurnAsync.cs`, `ReadServerSentEventsAsync.cs`, `HttpRequestMessage.cs`, `InitializeAsync.cs`, `HarnessChatController.cs`; `DiGi.GIS.WebAPI.UI/files/Harness.json`.
- Anthropic, subscription plans and other products: code.claude.com/docs/en/legal-and-compliance.
- OpenAI, API use is not part of ChatGPT Plus: help.openai.com/en/articles/8156019-is-api-usage-included-in-chatgpt-plus.
- LM Studio, tools and its OpenAI-compatible server: lmstudio.ai/docs/developer/openai-compat/tools. Ollama: docs.ollama.com/api/openai-compatibility.
- Chrome's permission for local addresses: developer.chrome.com/blog/local-network-access.
- Redirect test: two local listeners, the first answering 307, PowerShell 7 on .NET 10.0.16.
