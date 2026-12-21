# 20 — Android App (Future)

> [!NOTE]
> **Out of scope now** (D63, owner request 2026-12-18). No app is designed or built in phases 1–5, and no date is set. This
> document records what the app would be, and the few rules the current work follows so that it can be added
> later without changing existing routes or tables.

## 1. What the app would do
An Android app for a DiGi **user**, to watch and control their machines from a phone. It is a second client next to the web
pages. It is **not a node**: it never runs jobs.

| The app can | Through |
|---|---|
| See own and shared machines, their status, load and specification | `GET node/user/nodes` |
| See jobs and workflows with progress, start one, cancel, run again, hand back | the job routes of [04 §6](04%20-%20Node%20Protocol.md#6-user-facing-routes-session-jwt-some-read-routes-also-accept-a-token) |
| Answer an AI model's request that waits for approval, and pause AI models | `approve`, `deny`, `node/user/ai/pause` ([19](19%20-%20AI%20Permissions.md)) |
| See the activity feed and get a push message when something needs the user | `node.event` ([17](17%20-%20User%20Information%20and%20Notifications.md)) |
| Approve a pairing code, share a machine, answer an invitation, remove a machine | the same routes as the web, with the same fresh sign-in |

**What it can never do:** give a consent that belongs **at the machine**. Allowing shared jobs, approving a person (D18) and
approving a new user script stay in the tray, because a stolen phone or account must not be able to give them
([07](07%20-%20Security.md) T2, T25). The app shows "Waiting for approval at the machine", like the web.

## 2. Rules the current work follows
These cost little now and would be expensive to add later.

| # | Rule | Where |
|---|---|---|
| A1 | **The API is the product, the web page is one client.** Everything a user can do has a JSON route under `node/user/...`. The relay of DiGi.User.WebAPI.UI only turns the cookie into a `Bearer` header and renames the path, with one exception: it encrypts the key of an own AI model (D110). It also names the browser's address in `X-DiGi-Client-IP` on routes with a limit per IP address (D133). That is transport, not a check: an app calls the API directly and is counted by its own address. No check, text or calculation lives only in the relay, a Razor view or `user.js`. The relay's protection of its own cookie (JSON only, `SameSite`) belongs to that transport, and an app with a `Bearer` token does not need it | [04 §6](04%20-%20Node%20Protocol.md#6-user-facing-routes-session-jwt-some-read-routes-also-accept-a-token), [10 §6](10%20-%20Web%20UI.md#6-relay-routes-digiuserwebapiui) |
| A2 | **The server sends values and text.** A status, fit verdict or event comes as its enum value, its parameters and the rendered English text, so no client derives them again | [17 §7.1](17%20-%20User%20Information%20and%20Notifications.md#71-the-event-record) |
| A3 | **Old clients keep working.** An installed app cannot be updated at once, unlike a web page. `node/user/...` follows the same rule as the tray's routes: additions only, a breaking change gets a new route, and a client shows an enum value it does not know as "Unknown" | [04 §7](04%20-%20Node%20Protocol.md#7-versioning-and-compatibility) |
| A4 | **"Fresh session" means a real sign-in**, read from the token's `auth_time`, never from the token's age. An app must stay signed in for weeks, so its tokens are renewed often | [04 §2.1](04%20-%20Node%20Protocol.md#21-rules), issue 1.16 |
| A5 | **A repeated request is harmless.** A phone loses its connection in the middle of a request. Creating a job already carries `requestId`; cancel, approve, deny and mark-as-read answer the same when repeated | [16 §8.6](16%20-%20Interruptions%20and%20Slow%20Networks.md#86-the-web-page-on-a-slow-link) |
| A6 | **A message channel can be added without touching the events.** `node.event` knows nothing about phones; preferences are stored per category **and channel**, and an unknown channel is kept, not dropped | [17 §6](17%20-%20User%20Information%20and%20Notifications.md#6-preferences) |
| A7 | **Every page the app may open has a stable address** (`/settings/nodes?job=<id>`, `/settings/nodes/pair?code=`), so a link can open in the app later | [10 §1.3](10%20-%20Web%20UI.md#13-routes-digiuserwebapiui) |
| A8 | **The contracts stay free of Windows.** `DiGi.Node` is `netstandard2.0` without Windows or ASP.NET types, so a .NET app could use it directly | [03 §2](03%20-%20Architecture.md#2-repositories-and-projects) |

**Check:** a fact in issue 1.3 calls every `node/user/...` route with only a `Bearer` token, without a cookie or the relay.

## 3. Decided when the app is built
Nothing here is built now, and each item can be added without changing what exists.

1. **Staying signed in.** A sign-in per phone, stored as a hash on the server, listed under Settings → Account and
   revocable one by one. It gives short session tokens. It keeps the first `auth_time`, so removing a machine or approving a
   pairing asks for the password again. **Not** a personal access token: `node.run` follows the rules for AI models (D61),
   and a token cannot approve or manage anything.
2. **Push messages.** They would go through Google's service (Firebase Cloud Messaging), so a message carries only the event's
   id and a general line ("A job needs your attention"); the app then loads the text from the DiGi server. New tables for the
   phones and the sent messages, a **Phone** column in the preferences, and a sender beside `INodeMailSender`, built like the mail queue of [21 §4](21%20-%20E-mail%20System.md#4-sending-reliably). Using
   Google's service is a decision for the owner at that time.
3. **Pausing a machine from away.** Today only the tray pauses a machine, and the web cannot either. A remote pause would be an additional
   field in the heartbeat answer. It may only stop a machine from taking work: it never lifts a pause set at the machine.
4. **Who started a job.** A new value `MobileApp` in `NodeJobCreator` and in `NodeEventActor`.
5. **Minimum version.** The app sends its name and version in a header; the server can answer 426, as it does for an old tray.
6. **Technology and place.** Kotlin or .NET MAUI, the repository's name, and distribution (Google Play needs a developer account
   and a signed app; an APK file needs the user to allow the installation).
7. **Threats.** A lost phone, other apps on it, screenshots and messages on the lock screen, as a new part of [07](07%20-%20Security.md).

An iPhone app would follow the same rules, with Apple's message service. It is not planned.
