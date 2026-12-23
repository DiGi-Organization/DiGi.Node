# 21 — E-mail System (Later)

> [!NOTE]
> **Out of scope now** (D68, owner decision 2026-12-18). Nothing here is built yet, and no account with a provider is needed. The design
> and the decisions D64–D67 stay valid for later.

## 0. Why it can wait
Checked on 2026-12-18 against every issue, gate and flow.

| Without e-mail | What happens instead | Acceptable while |
|---|---|---|
| Phases 1–5 | No issue waits for track E. `INodeMailSender` is registered with a sender that does nothing (D40), so adding mail later changes no node code but that class | always |
| Security events and decisions | The bell on every page (pinned until read), the activity feed and the tray ([17 §2](17%20-%20User%20Information%20and%20Notifications.md#2-channels)). A user away from both learns of them at the next visit | users look at the site or their machine regularly |
| An invitation to a shared machine | Shown in the invited account's Nodes tab and bell; the owner tells the person | owner and member know each other |
| New users | The operator sets the password and passes it on, as today | the operator knows every user personally |
| A forgotten password | The operator sets a new one in the GIS tray (issue 1.18, phase 1) and passes it on. Until that issue is done no tool does this | few users |

**When to take it up again:** before the first user the operator does not know personally, and at the latest the question is asked again before
stage 2 (the condition of D40).

**Two parts need no e-mail and were moved to phase 1** (D69, [12](12%20-%20Roadmap.md)): the limit on sign-in attempts (issue 1.17), and
**Change password** with a new password set by the operator (issue 1.18). Track E builds on them.

One e-mail service for all of DiGi: account messages (set or reset a password), security messages, and the notifications of
DiGi.Node. Decisions D64–D67; the provider is Zoho ZeptoMail (Q36, D67). The service is its own track and,
once taken up, does not wait for the node phases ([12](12%20-%20Roadmap.md), issues E0–E9). When the repository `DiGi.Mail` exists, this document moves there.

## 1. What exists today
Checked in the code and in DNS on 2026-12-18.

| Area | Today | Consequence |
|---|---|---|
| Sending | Nothing in the workspace sends e-mail | Everything below is new |
| New accounts | The operator types the user's **password** in the GIS tray (`UIPostgreSQLUserCreateTask`) and has to pass it on | The operator knows every password |
| Changing a password | There is no route or page for it, and no "Forgot password" | A forgotten password needs the operator |
| Ending sessions | `TokenRevocationStore` ends one token at a time, in memory | A password change could not sign out other devices |
| Sign-in attempts | `user/login` has its own limiter since issue 1.17 (DiGi-Organization/DiGi.User.WebAPI#6), counted against the address of D133 | The limiter built here (§6) extends it to the link routes and reset requests |
| Domain | Mailboxes at Zoho; SPF `include:zoho.com ~all`; a Zoho DKIM key; DMARC `p=none` with reports | Mail from any other server fails SPF until DNS is extended |

## 2. Shape
```mermaid
flowchart LR
    U["DiGi.User.WebAPI: account"] --> Q[("mail.message")]
    G["GIS tray: new user"] --> Q
    N["DiGi.Node.WebAPI: events"] --> Q
    Q --> W["MailSendService"]
    W -- HTTPS --> P["Provider"]
    P --> I["Recipient"]
    P -- "signed webhook" --> H["POST mail/webhook"]
    H --> Q
```

| Project (new repository **DiGi.Mail**, public, GPL-3.0) | Target | Responsibility |
|---|---|---|
| `DiGi.Mail` | `netstandard2.0` | Contracts: `MailMessage`, `MailOptions`, enums (`MailType`, `MailCategory`, `MailStatus`, `MailMode`, each starting with `Undefined = 0`), interfaces `IMailQueue`, `IMailProvider`, `IMailContentProvider`; text and HTML rendering |
| `DiGi.Mail.PostgreSQL` | `net10.0` | Schema `mail`, the queue, the address block list |
| `DiGi.Mail.WebAPI` | `net10.0`, Web API extension | `MailSendService`, the provider's adapter, the webhook, unsubscribe, the operator routes. Runs in the same service as the User and Node extensions on `api.digiproject.uk` |

- **A flow never talks to the provider.** It calls `IMailQueue.EnqueueAsync` with a type, a recipient `user_id` and parameters.
  Changing the provider changes one class.
- **The recipient is always a DiGi account,** never a free address. Nobody can use DiGi to send mail to strangers.
- **Our own mail server is not used** (checked 2026-12-18 from the operator's connection). Port 25 is open, but the address has only the internet
  provider's generic reverse name. It would need a fixed address, its own reverse name and constant care, a new address has no reputation, so
  password links could land in spam unnoticed, and every message would show the server's address that Cloudflare hides.

## 3. Messages
Three categories. They decide what the user can turn off and what goes first when a limit is near.

| Category | User can turn it off | Order |
|---|---|---|
| **Account**: needed to use the account, asked for by the user or the operator | no | 1 |
| **Security**: something happened to the account or a machine | no | 2 |
| **Notification**: chosen in the preferences | yes, per category | 3 |

| Message | Category | Sent when | Expires |
|---|---|---|---|
| **Set your password** | Account | The operator creates an account. The operator no longer types a password | link 7 days |
| **Reset your password** | Account | "Forgot password" on the sign-in page | link 30 min |
| **Confirm your address** | Account | An account created before this system asks for it in Settings | link 24 h |
| Password was set or changed | Security | After the change, with "This wasn't me" | — |
| A personal access token was created | Security | `POST user/accesstokens`, any scope | — |
| A personal access token expires in 7 days | Notification | Daily check | 3 days |
| Every Security event of [17 §3](17%20-%20User%20Information%20and%20Notifications.md#3-event-catalogue): new pairing, new country, co-owner changes, AI permissions loosened | Security | The event | — |
| Decisions: an invitation, approval waiting at a machine, an AI model asks to run a job | Notification, on | The event; not sent if it is resolved first | with the decision |
| Jobs and workflows finished, failed, expired or stuck | Notification, jobs over 30 min | The event | 24 h |
| Machine offline, updates, interruptions | Notification, off | The event | 24 h |

The defaults for node events are those of [17 §6](17%20-%20User%20Information%20and%20Notifications.md#6-preferences). The page **Settings → Account** gets the
one notification that is not about nodes (token expiry).

**Not included:**
- **Newsletters and marketing.** They need consent lists and a separate sending reputation.
- **Changing an account's address.** The address is stored as the user's identity in several GIS tables, so this is a
  migration of its own.
- **Receiving mail.** Replies go to a normal mailbox at Zoho (`Reply-To`, set in the configuration).
- **Self-registration:** not for now; the operator creates accounts (Q37). Registration by request is proposed in
  [22 §5.2](22%20-%20Organizations%20and%20Permissions.md#52-registration) (D74, Q38); it sends nothing by itself.

## 4. Sending reliably
### 4.1 Queue
Schema `mail` in the **user database**, with its own role `digi_mail` that can read `users(id, email, email_verified_at)` and nothing
else of it. An account change and its message are written in one transaction, and deleting an account removes its messages
(`ON DELETE CASCADE`).

| Table | Columns |
|---|---|
| `mail.message` | `id uuid` PK, `user_id` FK, `type`, `category`, `parameters jsonb` (≤ 4 KiB, never a link or a secret), `dedupe_key text UNIQUE`, `status`, `attempts`, `next_attempt_at`, `lease_until`, `expires_at`, `provider_message_id`, `last_error` (a code, no content), `created_at`, `sent_at`, `delivered_at` |
| `mail.address_block` | `user_id` FK, `reason` (`HardBounce`, `Complaint`), `created_at` |
| `mail.webhook_event` | `provider_event_id` PK, `received_at`; drops repeated webhooks; kept 30 days |

`MailStatus`: `Queued` → `Sending` → `Sent` (accepted by the provider) → `Delivered`, or `Bounced`, `Complained`, `Failed`, `Blocked` (the address
is on the block list), `Expired`, `Canceled`.

**DiGi.Node** stays separate (D10). Its events are already a queue: the 60 s timer takes rows with `emailed_at IS NULL`, calls
`IMailQueue` with the key `node-event:<id>`, and then sets `emailed_at`. If the server stops in between, the repeated call finds the
same `dedupe_key` and adds nothing. `INodeMailSender` becomes this small adapter.

### 4.2 Sending
- `MailSendService` claims rows with `FOR UPDATE SKIP LOCKED` and a 2-minute lease, in the order of §3. It wakes at once when
  a message is queued in its own process and every 15 s otherwise. Target: an account message reaches the provider within 5 s.
- **Retry** after 1 min, 5 min, 30 min, 2 h and 6 h for a timeout, 429 or 5xx, never past `expires_at`. Another 4xx is `Failed` at once. The provider's
  `Retry-After` wins over our own delay.
- **At least once:** after a timeout nobody knows whether the provider accepted the message. It is sent again, with an
  idempotency key where the provider has one. A rare second copy is better than a lost password link.
- **The text is made at the moment of sending,** not when queued. For a message with a link, the link's secret is created
  then, so no usable secret is ever stored (§5) and its lifetime starts when the mail leaves. A retry creates a new link, and the
  earlier one stays valid until it expires, because that copy may have arrived.
- **Combining:** Account and Security messages go at once; Security messages of one type to one user are combined after the
  first for an hour, with a count. Notifications wait 5 min and become one message, at most 20 a day for each user; the
  rest is in the activity feed.
- **Daily limit** below the provider's quota (`DailyMaximum`). The last 30 % is kept for Account and Security messages.

### 4.3 What comes back
`POST mail/webhook/{provider}` (anonymous, HMAC signature over the **raw** body, constant-time compare, body ≤ 256 KB). A provider
timestamp, if signed, must be under 5 minutes old. An unknown message id answers 200 and is logged.
- **Hard bounce or complaint:** the address is blocked. Settings shows "We can't reach your e-mail address", with **Try again** once
  a day after a bounce. Nothing is sent to a blocked address, because repeated bounces harm delivery for everybody.
- **Soft bounce:** the provider retries; we only record it.
- **Protection:** when more than 4 % of the last 100 messages bounce, or the provider refuses the key, Notifications stop and the
  operator is told (§8). Account and Security messages continue.

## 5. Links that act on an account
Table `user_action_token` in the user database: `token_hash` PK, `user_id` FK, `purpose` (`SetPassword`, `ResetPassword`, `ConfirmEmail`),
`expires_at`, `used_at`.

1. **Secret:** 32 random bytes, only its SHA-256 is stored, valid **once** and for one purpose. Using one ends the user's other open
   links of that purpose.
2. **The secret is after `#`** in the address (`/account/password#t=…`), so it never reaches a server log, the proxies or a
   `Referer` header. The page sends it in a JSON POST, removes it from the address bar and has `Referrer-Policy: no-referrer` and no
   third-party content.
3. **Opening the link changes nothing.** Mail scanners open links, so only the button acts.
4. **The address comes from the configuration** (`gis.` or `digi.`, an allowlist), never from the request's `Host` header.
5. **"Forgot password" always answers the same**, in the same time: "If this address has an account, we have sent a link." The
   request only writes a queue row in the background; the account is not touched until the link is used.
6. **Setting a password** ends all sessions of the account (`sessions_valid_from`, §7), also ends its personal access tokens unless
   the user unticks it, confirms the address, sends the Security message, and does **not** sign the user in. Paired machines stay and
   are listed with a link to check them.
7. **Password rules:** at least 12 characters, at most 128, no composition rules, refused when it contains the address or is in a local
   list of common passwords. Existing passwords stay valid.

A notification link only opens a page. Every action there needs the normal sign-in, so a forwarded or stolen mail gives nothing.

## 6. Abuse and security
| Risk | Control |
|---|---|
| Somebody floods a user with reset mails | 3 an hour and 6 a day for each account, 10 an hour for each IP address; above that the same answer, no mail |
| Guessing passwords or links | The same limiter on `user/login` (10 failures in 15 min for each account and IP address together, 50 for each IP address) and on the link routes. An account is never locked, so nobody can lock out another user. The address is read from `CF-Connecting-IP` only when the request comes from our own proxy. The relay of the web pages passes the browser's address on in `X-DiGi-Client-IP`, read only from our own web servers (`DIGI_TRUSTED_RELAYS`): Cloudflare refuses a request that already carries `CF-Connecting-IP` (issue 1.17, DiGi-Organization/DiGi.User.WebAPI.UI#18) |
| Finding out who has an account | One answer and one timing; sharing a machine still answers the same for an unknown address ([15 §3](15%20-%20Shared%20Nodes.md#3-granting-access)) and sends nothing |
| Phishing text inside our mail, for example a machine named "Your account is closed, visit evil.example" | Names chosen by others never appear in a subject. In the body they are HTML-encoded, cut to 60 characters, and replaced with "a shared machine" when they contain an address, `/`, `@` or a dot between letters |
| Header injection | A subject is a fixed text per type; the provider's JSON API is used, never a hand-built message |
| Others send mail as `digiproject.uk` | SPF, DKIM and DMARC (§9) |
| A forged webhook blocks an address | HMAC signature; a block never stops signing in |
| The provider's key leaks | Only in `user files/Mail.json`, a key that can only send, replaced by a configuration change; the provider's own quota bounds the damage |
| The mailbox itself is taken over | The attacker can reset the password, like on most sites. Bounded by the Security events in the bell and the tray, and by the approvals at the machine, which need no mailbox ([15 §3.1](15%20-%20Shared%20Nodes.md#31-consent-at-the-machine)) |

## 7. Changes in existing flows
| Flow | Change | Where |
|---|---|---|
| New user | The window asks for address, names and level. The password fields go; the task writes the user and the "Set your password" message in one transaction. An account without a password cannot sign in (already so). **Send again** for a link that expired | DiGi.GIS.PostgreSQL.UI, DiGi.User.PostgreSQL |
| Sign-in page | "Forgot password?" | DiGi.User.WebAPI.UI, both hosts |
| Settings → Account | **Change password** (asks for the current one), address state with **Confirm** and "We can't reach…", token-expiry mail | DiGi.User.WebAPI.UI |
| Password page | One page for set and reset, shared by both hosts | DiGi.User.WebAPI.UI |
| Session check | `users.sessions_valid_from`: a session whose user signed in with the password earlier is refused (`auth_time`; `iat` for a token without it), so refreshing it does not bring it back. The JWT pipeline, `DiGi.GIS.WebAPI`'s own user check and the `node/user/` routes of DiGi.Node check it through one shared store, which reads the value from the database and keeps it for at most 60 s, so a restart forgets nothing | DiGi.WebAPI, DiGi.User.WebAPI, DiGi.GIS.WebAPI, DiGi.Node |
| Access tokens | Created and expiring messages | DiGi.User.WebAPI |
| Node events | The **E-mail** column of the preferences becomes active | DiGi.Node.WebAPI, DiGi.User.WebAPI.UI |
| Invitation to a machine | The invited account gets a mail with a link to Settings → Nodes; accepting still needs a fresh sign-in | DiGi.Node.WebAPI |

**Routes** (DiGi.User.WebAPI): `POST user/password/forgot` and `POST user/password/set` (anonymous, limited), `POST user/password/change`,
`POST user/email/confirm/request` (session), `POST user/email/confirm` (anonymous, the secret). Each has a relay route. They work without
the relay, as D63 asks.

**Only confirmed addresses get Notifications.** Setting a password through the link confirms the address; older accounts press
**Confirm** once. Account and Security messages are sent to every account.

## 8. Running it
- **Configuration** `Mail.json`: the committed file in `files/` has `Mode: Off` and no key; the real one is in `user files/`.
  Never printed. `MailMode`: `Off` (queue nothing, the pages hide what needs mail), `File` (write `.eml` files, for development),
  `AllowList` (send only to listed accounts, for the first weeks), `Live`.
- **Tests never send:** facts use a fake provider, and a live key with a test database is refused at start.
- **Health:** `GET information/health` gets the age of the oldest waiting message and the last successful send. The operator gets an
  event in the bell when a message waits over 10 min, the key is refused, the bounce limit is reached, or the **credit** ends within 30 days or has
  fewer than 1,000 messages left. The credit's end date and size are entered in `Mail.json` at each purchase, and our own count of
  sent messages gives the rest. The bell, because
  mail may be the part that is broken.
- **Operator view** (UserLevel `Admin` and above): counts per day and status, failed messages with their error code, **Send again**. No message content.
- **Logs:** the message id, type and status; never a link, a secret or the content. The user is logged as the id.
- **A provider outage** loses nothing within the retry window. A longer one ends in `Failed`, shown to the operator; the user can ask again.

## 9. Domain and appearance
- **Sender:** `DiGi <no-reply@mail.digiproject.uk>`. The subdomain keeps the reputation of automatic mail apart from the Zoho mailboxes.
- **DNS in Cloudflare:** SPF and DKIM for `mail.digiproject.uk` as the provider gives them. The mailboxes' records stay as they are.
- **DMARC in steps:** today `p=none`. After two weeks of clean reports `p=quarantine`, after four more `p=reject`. The operator reads
  the reports before each step.
- **Google** asks every sender for SPF or DKIM, TLS and a spam rate below 0.3 %, and for one-click unsubscribe on subscribed mail [1]. Our
  volume is far below its bulk limit of 5,000 a day, but Notifications carry `List-Unsubscribe` with one-click (RFC 8058) anyway: it turns
  off that one category. Account and Security messages have no such link and say why.
- **Content:** short English text, HTML and plain text from the same data, one button, the link also as text. What happened, who
  did it, when, what to do ([17 §1](17%20-%20User%20Information%20and%20Notifications.md#1-principles)). No job input, result or other user's address.
- **No tracking:** open and click tracking are off, and there are no remote images.
- Templates are code in `DiGi.Mail`, with one fact per type that compares the text with a stored example. English only now; the type and
  its parameters are kept apart from the text, so a language can be added.

## 10. Privacy
- The provider receives the address, the name and the text. It is named in Settings and in "What DiGi Node collects"
  ([17 §4.1](17%20-%20User%20Information%20and%20Notifications.md#41-what-digi-node-collects-panel)). Its data-processing agreement is accepted by the owner before the first real message.
- `mail.message` is kept 90 days and never holds the text. A block is kept until it is lifted or the account is deleted.
- Account and Security messages are needed to run the service; Notifications are the user's choice.

## 11. Provider (Q36)
**Decided (2026-12-18, D67): Zoho ZeptoMail**, with **Brevo** as the fallback.

Read from the providers' own pages on 2026-12-18. Prices and limits change, so they are checked again before signing up.

| | Zoho ZeptoMail (now part of Zoho CPaaS) | Resend | Brevo | Amazon SES |
|---|---|---|---|---|
| Free | first 10,000 messages, valid 6 months [2] | 3,000 a month, 100 a day [3] | 300 a day [4] | not checked |
| Then | credits of 10,000 messages, no monthly fee [2] | $20 a month for 50,000 [3] | monthly plan | $0.10 per 1,000 [5] |
| Webhook (bounce, complaint, delivered) | yes, signed with HMAC-SHA256 [6] | yes, signed [7] | yes; a signature was not confirmed | not checked |
| Idempotency key | none found | yes, 24 hours [8] | not checked | not checked |
| Where data is stored | Zoho has EU and UK data centres; **which one holds our account must be checked** | United States, also with the EU sending region [9] | says it is hosted in the EU [10] | not checked |
| New company with our data | **no**: our mailboxes are there | yes | yes | yes |

**Why ZeptoMail:** no new company receives user data, the domain is already known there, it signs its webhooks, and at
our volume it costs close to nothing. The missing idempotency key only means a rare second copy (§4.2). Conditions, checked in E1:
the account's data centre is in the EU or UK, or the owner accepts another; and Zoho approves the account for this use. If either
fails, the fallback is **Brevo**: hosted in the EU and 300 messages a day free, but one more company gets names and addresses.

**Cost and credits:** not free for ever. After the first 10,000 messages one credit covers 10,000, and every credit ends after 6 months. A
third-party listing gives about $2.50 a credit, so about $5 a year; the price and the smallest purchase are checked in E1. Without credit no mail leaves,
so the operator is warned (§8).

## 12. Facts and checks
- A server stop between two steps neither loses nor doubles a queue row (each step is tested). Two senders never claim the same row.
- 429, timeout, 5xx, 4xx and a refused key each end in the right state; nothing is sent after `expires_at`.
- No secret in `mail.message`, in a log, or in a page address after loading. A used, expired or wrong-purpose link is refused, and a
  `GET` never uses one.
- "Forgot password" gives the same answer and comparable time for a known, an unknown and a blocked address.
- After a password change every older session is refused on the User, Node and GIS routes, also after a restart.
- Hostile names (HTML, an address, a line break, 10,000 characters) are harmless in the HTML, the text and the subject.
- Webhook: a wrong signature, a changed body, a repeated event.
- Every event type of [17 §3](17%20-%20User%20Information%20and%20Notifications.md#3-event-catalogue) has either a message or a stated "never by e-mail".
- **Before `Live`:** real messages to Gmail, Outlook and a Zoho mailbox arrive in the inbox with SPF, DKIM and DMARC passing; phone and
  desktop layout; set and reset a password on both sites in a real browser; a bounced test message blocks the address, and **Try again** lifts it.

## Sources
1. [Google: e-mail sender guidelines](https://support.google.com/mail/answer/81126?hl=en)
2. [Zoho CPaaS (ZeptoMail) pricing](https://www.zoho.com/zeptomail/pricing.html)
3. [Resend pricing](https://resend.com/pricing)
4. [Brevo pricing](https://www.brevo.com/pricing/)
5. [Amazon SES pricing](https://aws.amazon.com/ses/pricing/)
6. [Zoho CPaaS webhooks](https://www.zoho.com/zeptomail/help/webhooks.html)
7. [Resend: verify webhooks](https://resend.com/docs/webhooks/verify-webhooks-requests)
8. [Resend: idempotency keys](https://resend.com/docs/dashboard/emails/idempotency-keys)
9. [Resend: regions and data residency](https://resend.com/docs/dashboard/domains/regions)
10. [Brevo: GDPR](https://www.brevo.com/gdpr/)
11. [OWASP: Forgot Password Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Forgot_Password_Cheat_Sheet.html) (the basis of §5)
