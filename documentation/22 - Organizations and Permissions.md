# 22 — Organizations and Permissions (Later)

> [!NOTE]
> **Out of scope now** (D76, owner decision 2026-12-18). DiGi needs two accounts: one Superuser and one user. The operator creates both in the GIS
> tray. Nothing below is built, and D70–D75 stay proposals until this is taken up.

## 0. Two accounts are enough for now
| Step | How | Needs e-mail |
|---|---|---|
| Create the Superuser | GIS tray, new-user task, level **Owner** | no |
| Create the user | The same task, level **User**; the operator passes the password on | no |
| A forgotten password | Issue 1.18 sets a new one in the tray. **Until it is done no tool does this**: the new-user task refuses an address that exists | no |
| Security messages | Bell, activity feed and tray ([21 §0](21%20-%20E-mail%20System.md#0-why-it-can-wait)) | no |

**The level grants nothing yet.** Until the checks of §4 exist, both accounts can do the same on the site. What only the operator can do today is done in the
GIS tray or with the `key` header, which the user does not have.

**When to take it up again:** when the user must be kept from a function the Superuser has (then O1–O4 are enough, without organizations), or before
a third person gets an account through anybody but the operator.

Organizations with seats, an Org Admin who manages their own people, and one rule that decides which functions each account
may use. Decisions D70–D75 (**Proposed**). The work is its own track ([12](12%20-%20Roadmap.md), issues O0–O8) and does not
hold up the node phases. Like [21](21%20-%20E-mail%20System.md), this document concerns all of DiGi, not only the nodes.

## 1. What exists today
Checked in the code on 2026-12-18.

| Subject | Today | Consequence |
|---|---|---|
| Levels | `users.level`: Guest 0, User 10, Admin 100, Owner 1000. **No route or page checks it** | A level grants nothing today, so giving it a meaning takes nothing away from anybody |
| Organizations, permissions | None | New tables; every signed-in account can do the same |
| Signed-in functions | Orto Data, Building shape, saving a solar result, the AI Assistant, access tokens | These can be controlled per account |
| Public functions | Maps, buildings, tables, 3D, terrain and typology need no sign-in, on the site and on `api.digiproject.uk` | **A permission cannot restrict what an anonymous visitor may read.** To control one of these, it must first require a sign-in (§12) |
| Bulk writes | The `key` header (`Coding - WebAPI Simple Authorization.md`) | Not a user function, stays as it is |
| The AI Assistant | Its own list, `AllowedUserIds` in `Harness.json` | Replaced by the setting per account of [23 §8](23%20-%20Own%20AI%20Models.md#8-who-may-use-an-own-model-d112) (D112), and that by `assistant.use` and `assistant.ownmodels` (§4). An empty list means everyone today |
| New accounts | The operator creates them in the GIS tray and passes the password on (D68) | §5 replaces the passed-on password with a link |
| Addresses | `users.email` is unique, but upper and lower case make different accounts | Must be fixed before other people add accounts (§3) |

## 2. Roles
Two separate things, stored in two places: what an account is **on the platform**, and what it is **in its organization**.

| Role | Stored as | Can | Cannot |
|---|---|---|---|
| **Superuser** | `users.level` = Owner (1000) | Create, suspend and close organizations; set seats; set which functions an organization may use; appoint Org Admins; decide requests; read the whole change history | See a person's data or act as another account. A Superuser is appointed only in the GIS tray, never on the web |
| **Org Admin** | `organization_members.role` = Admin | Edit the organization's profile; add, deactivate and remove members within the seats; choose which of the allowed functions members get; ask for more seats; read the organization's history | Raise the seats; turn on a function the Superuser did not allow; see members' data; set a member's password |
| **Member** | `organization_members.role` = Member | Use the functions that §4 allows; see the organization's name and its admins; leave | Everything above |
| **Solo** | No active membership, and `users.solo_allowed` | Manage their own account; use the functions allowed for Solo; ask to become an organization | Have members, seats or a function matrix |

- **Solo is not a small Org Admin.** Both manage themselves, but a Solo account has nobody to manage, and its functions come straight
  from the platform.
- `Admin` (100) in `users.level` is **not** Org Admin and still grants nothing. It stays free for platform staff later.
- **One active organization per account** (D70). The tables allow several over time. Several at once would need a switch on every page and an
  organization on every record.
- An organization may have several Org Admins and always keeps at least one.
- **Limits:** an Org Admin may also lower the limits marked **A** in [24 §2](24%20-%20Settings.md#2-for-the-superuser) for a member, never above what the Superuser allows ([24 §1](24%20-%20Settings.md#1-three-levels)). That part is added with track O.

## 3. Data model
In the user database, in DiGi.User.PostgreSQL. Accounts are referenced by `users.id`. Enums are stored as integers and start with
`Undefined = 0`.

```sql
ALTER TABLE users ADD COLUMN IF NOT EXISTS solo_allowed boolean NOT NULL DEFAULT false;
-- Once, in the migration: every account that exists on that day gets solo_allowed = true.
CREATE UNIQUE INDEX IF NOT EXISTS uq_users_email_lower ON users (lower(email));

CREATE TABLE IF NOT EXISTS organizations (
    id            SERIAL PRIMARY KEY,
    name          text NOT NULL,
    legal_name    text, tax_number text, address text, country text, contact_email text,
    status        smallint NOT NULL,              -- 1 Active, 2 Suspended, 3 Closed
    max_seats     integer NOT NULL CHECK (max_seats >= 1),
    version       integer NOT NULL DEFAULT 1,     -- raised by every change, §7
    created_at    timestamptz NOT NULL DEFAULT now(),
    updated_at    timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS organization_members (
    id              bigserial PRIMARY KEY,
    organization_id integer NOT NULL REFERENCES organizations (id),
    user_id         integer NOT NULL REFERENCES users (id) ON DELETE CASCADE,
    role            smallint NOT NULL,            -- 1 Member, 2 Admin
    status          smallint NOT NULL,            -- 1 Active, 2 Deactivated
    joined_at       timestamptz NOT NULL DEFAULT now(),
    UNIQUE (organization_id, user_id)
);
CREATE UNIQUE INDEX IF NOT EXISTS uq_member_active ON organization_members (user_id) WHERE status = 1;

CREATE TABLE IF NOT EXISTS organization_invitations (
    id              uuid PRIMARY KEY,
    organization_id integer NOT NULL REFERENCES organizations (id),
    email           text NOT NULL,
    role            smallint NOT NULL,
    token_hash      text NOT NULL UNIQUE,         -- SHA-256, the link itself is never stored
    created_by      integer, created_at timestamptz NOT NULL DEFAULT now(),
    expires_at      timestamptz NOT NULL,
    accepted_at     timestamptz, revoked_at timestamptz
);

CREATE TABLE IF NOT EXISTS organization_functions (
    organization_id integer NOT NULL REFERENCES organizations (id),
    function        text NOT NULL,
    allowed         boolean NOT NULL,             -- the Superuser's limit
    member_access   smallint NOT NULL,            -- the Org Admin's choice: 1 Off, 2 Everyone, 3 Selected
    PRIMARY KEY (organization_id, function)
);

CREATE TABLE IF NOT EXISTS user_functions (       -- exceptions for one person
    user_id         integer NOT NULL REFERENCES users (id) ON DELETE CASCADE,
    organization_id integer REFERENCES organizations (id),   -- NULL: set by the Superuser for a Solo account
    function        text NOT NULL,
    access          smallint NOT NULL,            -- 1 Allow, 2 Deny
    UNIQUE NULLS NOT DISTINCT (user_id, organization_id, function)
);

CREATE TABLE IF NOT EXISTS function_defaults (    -- what Solo gets, and what a new organization starts with
    function             text PRIMARY KEY,
    solo_allowed         boolean NOT NULL,
    organization_allowed boolean NOT NULL,
    member_access        smallint NOT NULL
);

CREATE TABLE IF NOT EXISTS account_requests (     -- registration, conversion, more seats
    id              uuid PRIMARY KEY,
    kind            smallint NOT NULL,            -- 1 Solo, 2 Organization, 3 Conversion, 4 Seats
    status          smallint NOT NULL,            -- 1 Open, 2 Approved, 3 Declined, 4 Withdrawn, 5 Expired
    user_id         integer REFERENCES users (id) ON DELETE CASCADE,   -- NULL while there is no account
    organization_id integer REFERENCES organizations (id),
    email           text NOT NULL,
    data            jsonb NOT NULL,               -- the form: names, organization fields, seats, reason
    created_at      timestamptz NOT NULL DEFAULT now(),
    decided_by      integer, decided_at timestamptz, decision_note text
);

CREATE TABLE IF NOT EXISTS account_audit (
    id              bigserial PRIMARY KEY,
    at              timestamptz NOT NULL DEFAULT now(),
    actor_user_id   integer, actor_email text,    -- no foreign key: the record outlives the account
    organization_id integer, subject_user_id integer,
    action          text NOT NULL,                -- e.g. organization.seats.changed
    before          jsonb, after jsonb, note text
);
```

- **Where the requested tables went:** the seat quota is `organizations.max_seats`, its history is in `account_audit` and a wish for more is
  a row in `account_requests`. A second table with the same number could only disagree with the first.
- **The list of functions is code, not a table** (§4.1): a function exists only where a route checks it.
- **Addresses:** the unique index on `lower(email)` fails if two accounts differ only in case, so the migration lists them first and the operator
  decides. Sign-in then looks up without case and puts the **stored** address in the session token, because every other service compares
  the address exactly.
- The link to set a password needs one more small table, `user_action_token` from [21 §5](21%20-%20E-mail%20System.md#5-links-that-act-on-an-account),
  built here instead of in track E.

## 4. Functions and the permission rule
### 4.1 First list of functions
Every entry is something that exists or is already planned. A key is stored with every setting, so keys are added and never renamed (the rule of
`AccessTokenScope`).

| Domain | Key | Controls | Needs | Start for Solo / organization / members |
|---|---|---|---|---|
| **Orto Data** | `gis.ortodata.view` | Opening Orto Data, images and area data | — | on / on / Everyone |
| | `gis.ortodata.label` | Saving labels, objects and a year of construction | `gis.ortodata.view` | on / on / Everyone |
| | `gis.ortodata.export` | Exporting labels as CSV | `gis.ortodata.view` | on / on / Everyone |
| **Building shape** | `gis.buildingshape.label` | Opening the tool and saving labels | — | on / on / Everyone |
| **Solar** | `gis.solar.save` | Storing a calculated result for others to see | — | on / on / Everyone |
| **AI** | `assistant.use` | The assistants with DiGi's models; until then the setting of D112 | — | on / on / Everyone |
| | `assistant.machines` | The Assistant's machine tools; replaces the switch of [19 §1.1](19%20-%20AI%20Permissions.md#11-who-may-let-the-assistant-use-machines-d107) | `assistant.use` | off / off / Selected |
| | `assistant.ownmodels` | Connecting an own AI model ([23](23%20-%20Own%20AI%20Models.md)); with `assistant.use` for DiGi's models it replaces the setting of [23 §8](23%20-%20Own%20AI%20Models.md#8-who-may-use-an-own-model-d112) | — | off / off / Selected |
| **Integrations** | `integrations.accesstokens` | Creating and using personal access tokens | — | on / on / Everyone |
| **Nodes** (phase 1) | `nodes.connect` | Connecting one's own machine | — | on / on / Everyone |
| | `nodes.run` | Starting calculations | — | on / on / Everyone |
| | `nodes.share` | Sharing a machine with other accounts | `nodes.connect` | on / on / **Off** |

- Everything that works today starts as **on**, so the change takes nothing from anyone.
- **Not functions, but fixed by the role:** the organization's profile, its members, its function settings, its history, and one's own account. If a
  matrix could turn them off, an organization could lock itself out.
- **Not included, because DiGi has none today:** projects or workspaces, and billing. Each adds its keys (`projects.*`, `billing.*`)
  when it is built. Until then the Superuser sets the seats, and nothing is sold on the site.
- Writing shared data from a node needs the operator's switch per account (D38, D99, [07 §6.1](07%20-%20Security.md#61-who-may-write-shared-data-d99)). No organization setting can grant it.

### 4.2 The rule
A function is allowed when **every** line that applies is true (D71):

```text
allowed(Superuser, f)  = true
allowed(Solo, f)       = solo_allowed  AND  default(f).solo_allowed  AND  no Deny for the person
allowed(Org Admin, f)  = organization Active  AND  organization.allowed(f)
allowed(Member, f)     = organization Active  AND  organization.allowed(f)  AND  member_access(f) lets this person in

member_access:  Off → nobody      Everyone → all without a Deny      Selected → only those with an Allow

and for all:    every function that f needs is allowed as well
```

This is the requested `superuser cap AND admin setting AND user override`. The three values of `member_access` make it possible to give a
function to **only a few** members, which a plain AND with on/off cannot express.

- **The Org Admin is not limited by the setting for members:** they could change it themselves, so a limit would only mislead.
- **Missing means no.** An unknown key, a missing row or an account without an organization and without `solo_allowed` gets nothing. When a new
  function covers something people already use, the migration writes its rows for every organization.
- **Turning the Superuser's limit off does not erase the admin's choices.** Turning it on again brings them back.
- Groups of members are not in the first version. They fit later as a fourth value of `member_access`.

### 4.3 Where it is checked
One pure function in DiGi.User decides, and every service asks it through an interface in DiGi.WebAPI, as with `IAccessTokenValidator`:

```csharp
namespace DiGi.User
{
    public static partial class Query
    {
        public static FunctionDecision FunctionDecision(this UserFunctionContext? userFunctionContext, string? function)
        {
            if (userFunctionContext is null || !Constants.Function.Definitions.TryGetValue(function ?? string.Empty, out FunctionDefinition? functionDefinition))
            {
                return new FunctionDecision(function, FunctionDenialReason.Unknown);
            }

            foreach (string function_Required in functionDefinition.Requires)
            {
                FunctionDecision functionDecision_Required = userFunctionContext.FunctionDecision(function_Required);
                if (!functionDecision_Required.Allowed)
                {
                    return new FunctionDecision(function, functionDecision_Required.Reason);
                }
            }

            return new FunctionDecision(function, userFunctionContext.FunctionDenialReason(function));
        }
    }
}
```

A route adds one check after the one it already has:

```csharp
string? email = Query.GetUserEmail(securityKeyManager, tokenRevocationStore, HttpContext.Request.Headers.Authorization);
if (email is null)
{
    return Unauthorized();
}

FunctionDecision functionDecision = await functionProvider.FunctionDecisionAsync(email, DiGi.WebAPI.Constants.Function.OrtoDataLabel, cancellationToken);
if (!functionDecision.Allowed)
{
    return this.FunctionRefusal(functionDecision);
}
```

| Situation | Answer |
|---|---|
| Not signed in | 401, as today |
| Signed in, not allowed | **403** with `code: FunctionNotAllowed`, the function and a reason: `OrganizationSuspended`, `NotInOrganizationPlan`, `DisabledByAdmin`, `DisabledForYou`, `NoOrganization` |
| Another organization's record | **404**, like an unknown one |
| The user database does not answer | **503**. Never "allowed" |
| A personal access token | Its scope **and** its owner's function must allow |

- **Permissions are not in the session token.** The token lives an hour, and a change must work at once. The provider keeps each account's
  settings in memory for at most 60 s and drops them immediately when a web route changes them. A change made directly in the database by the GIS
  tray works within 60 s.
- **A forgotten check must not go unnoticed:** a fact lists every route that needs a session and fails when one is neither tied to a function nor on
  the short list of exceptions (own account, sign-out).

### 4.4 In the pages
Hiding is a convenience; §4.3 protects.

```html
<!-- Server: the link is not rendered at all -->
@if (userFunctions.Contains(Function.OrtoDataView)) { <a href="~/ortodata" class="gis-nav-link">Orto Data</a> }

<!-- Page: a button inside a page the person may open -->
<button data-function="gis.ortodata.export" hidden>Export CSV</button>
```

`digiUser.setupFunctions()` reads `GET user/functions` and shows what is allowed. A page opened by its address without the permission answers 403 and
says why and whom to ask: *"Your organization's admin has turned this off."* The menu now depends on the cookie's presence only; it
will depend on the functions.

## 5. Accounts: adding, registering, converting
### 5.1 Adding a member, without e-mail
The Org Admin enters an address and gets a **link to copy**, which they send by their own means (D73).

1. The link works once, for 7 days, and its place counts as a used seat. The admin can withdraw it.
2. **A new person** opens it, enters their name and chooses a password. Nobody else ever knows it.
3. **A person with an account** signs in to that address and accepts. They keep the account and everything in it. They read beforehand what the admin will
   be able to do, and what not.
4. Somebody who is already in another organization must leave it first.

The Superuser creates the first Org Admin the same way. When e-mail is built ([21](21%20-%20E-mail%20System.md)), the same link is
sent automatically and nothing else changes.

**The address is not proven by this link**, because the admin holds it first. Such an account is marked "address not confirmed", and sharing a machine with it
([15 §3](15%20-%20Shared%20Nodes.md#3-granting-access)) shows that mark to the machine's owner.

### 5.2 Registration
Q37 decided that the operator creates accounts, because open registration would give strangers the shared resources at once. The proposal keeps that
control and still lets people register (D74, Q38):

1. A public page `/register` with two choices, **For me** and **For my organization**. It asks for no password.
2. The form creates a **request**, not an account. The answer is always the same, also when the address already has an account.
3. The Superuser approves or declines in Settings → Platform. Approving creates the account, and for an organization also the organization with its
   seats and first Org Admin, in one transaction.
4. The Superuser sends the set-password link from their own mailbox **to the address in the request**. This also proves the address.

Protection of a public form: 3 requests an hour for each IP address (the browser's address, which the relay passes on, D133), at most 200 open requests, a hidden field against simple bots, requests expire after
30 days, and names chosen by strangers are always shown as plain text. The page is behind a switch, **off by default**. Turning it on is the moment
when people the operator does not know arrive, which is also when D68 says to take e-mail up again.

### 5.3 From Solo to organization
**Settings → Organization** shows a Solo account the form: name, legal name, tax number, country, address, contact address, seats wanted.

- Sending it creates a request. Until it is approved the account works exactly as before.
- Approval creates the organization and makes the person its Org Admin. **The account, its id, data, tokens, machines and history stay untouched**,
  because all of them belong to the person (§5.4).
- Functions are the same or more: the approval window warns when the organization would allow less than the person has today.
- Withdrawing is possible while the request is open. A second open request is refused with 409.

### 5.4 Who owns the data
**People own their data; the organization owns nothing but its settings** (D75). The Org Admin does not see members' labels, jobs, machines or chats.

| When somebody leaves or is removed | Result |
|---|---|
| Had their own account before (`solo_allowed`) | Back to Solo, with everything they had |
| Came through the organization's link | Can sign in, see and delete their own account, and accept another invitation. No functions, until the Superuser allows Solo |

Without this rule, every link an admin creates would become a permanent platform account that the operator never approved.

## 6. Seats
**Only the Superuser sets the number; the Org Admin works within it and can ask for more** (D72).

- **Used seats = active members + open invitations.** Org Admins count. A deactivated member does not.
- Adding, inviting and reactivating lock the organization's row first, count, and then write, so two admins cannot take the last seat together.
- A full organization answers 409 `NoSeatsLeft`, and the page offers **Ask for more seats**.
- **Lowering below the used seats is allowed and cuts nobody off.** The Superuser confirms "14 in use, new limit 10". The organization is then
  *over its limit*: everyone keeps working, nobody can be added or reactivated until it fits. The software never chooses who loses access.
- When seats are sold on the site one day, the payment sets `max_seats` in the Superuser's place. Nothing else changes.

## 7. Edge cases
| Case | What happens |
|---|---|
| A function is turned off while somebody uses it | The next request gets 403 with the reason, and the page refreshes its buttons and keeps unsaved text on screen. A calculation that already started finishes; queued ones are cancelled with the reason |
| A member is deactivated | All sessions end (`users.sessions_valid_from`, issue 1.18) and the seat is free at once. Tokens stop because the functions are gone, and work again after reactivation. A person with `solo_allowed` signs in again as Solo |
| An organization is suspended | Everyone can sign in and sees "Your organization is suspended". All functions are off, also for Org Admins; invitations do not work. Nothing is deleted; activating restores everything |
| An organization is closed | Like removing every member (§5.4). The row and its history stay |
| The last Org Admin leaves, is removed, demoted or deactivated | 409 `LastAdmin`, checked under the same lock. If the operator deletes that account in the tray, Settings → Platform shows "No admin" |
| Two admins change the matrix at once | Every save sends the `version` it was based on; an older one gets 409 and "Changed by somebody else, reload" |
| An admin allows something the Superuser just turned off | 409, and nothing is saved |
| The invited address is already in the organization | 409 for a member, or the old link is replaced by a new one |
| The last Superuser | The tray refuses to lower or delete the last one |
| An admin opens another organization by its id | Not possible: Org Admin routes take **no** organization id. It comes from the caller's membership |

## 8. History
- Every change of seats, status, functions, roles, members, invitations and requests writes one `account_audit` row **in the same transaction**: who,
  when, what, before and after, and a note. No row, no change.
- Superusers read everything. Org Admins read their organization's rows, including what a Superuser changed for them. Both can filter by person, action and date.
- A trigger refuses `UPDATE` and `DELETE`. It guards against mistakes in our code; whoever administers the database can still remove it.
- It never holds passwords, links, token hashes or IP addresses. Rows are kept for 2 years after an organization closes. When an account is deleted, its
  address is replaced with "deleted account".
- The person concerned also sees the change in the activity feed once that exists ([17](17%20-%20User%20Information%20and%20Notifications.md)).

## 9. Routes
In DiGi.User.WebAPI, each with a relay in DiGi.User.WebAPI.UI. Session only, never a personal access token, and usable without the page (D63).
**F** = needs a fresh sign-in (issue 1.16).

| Route | Who | |
|---|---|---|
| `GET user/functions` | signed in | Own role, organization and allowed functions |
| `GET` / `POST user/organization` | member / Org Admin | Read / edit the profile |
| `GET user/organization/members` | Org Admin | Members, invitations, seats |
| `POST user/organization/members/update` | Org Admin | Role (**F**), deactivate, reactivate, remove |
| `POST user/organization/leave` | member | Leave |
| `POST user/organization/invitations`, `…/revoke` | Org Admin | Create a link (shown once), withdraw |
| `GET` / `POST user/organization/functions` | Org Admin | Matrix for members and exceptions for one person |
| `GET user/organization/audit` | Org Admin | History |
| `GET` / `POST user/requests`, `…/withdraw` | signed in | Conversion, more seats |
| `POST user/invitations/accept` | link, plus a session for an existing account | Join |
| `POST user/register` | anonymous, limited, behind the switch | Registration request |
| `GET` / `POST user/platform/organizations` | Superuser (**F** to write) | List and create; profile, seats, status |
| `GET` / `POST user/platform/organizations/functions` | Superuser (**F** to write) | The matrix "Allowed for this organization" |
| `GET` / `POST user/platform/defaults` | Superuser (**F** to write) | Solo, and the start values of a new organization |
| `GET user/platform/requests`, `POST …/decide` | Superuser (**F** to write) | Approve, decline |
| `GET user/platform/audit` | Superuser | All history |

## 10. Pages
Two new tabs in Settings ([10 §1](10%20-%20Web%20UI.md#1-settings-structure)), shared by both sites like the others (D50). **Organization** is there for everyone;
**Platform** only for Superusers, and answers 404 to anybody else.

```text
Settings → Organization   (Org Admin)
┌──────────────────────────────────────────────────────────────────────┐
│ Account   Integrations   Nodes   [Organization]                      │
├──────────────────────────────────────────────────────────────────────┤
│ Example Architects                          Active      [Edit]       │
│ Seats  ████████░░  8 of 10 used (7 members, 1 invitation)            │
│                                             [Ask for more seats]     │
├─ Members ─────────────────────────────────────── [Add a member] ─────┤
│ Name            Address               Role     Status                │
│ Anna Example    anna@example.com      Admin    Active          ⋯     │
│ Jan Example     jan@example.com       Member   Active          ⋯     │
│ —               new@example.com       Member   Link until 25 Dec ⋯   │
├─ What members can use ───────────────────────────────────────────────┤
│ Function                 Off    Everyone   Selected people           │
│ Orto Data · open         ○      ●          ○                         │
│ Orto Data · export       ○      ○          ●  2 people  [Choose]     │
│ Sharing machines         Not included for your organization          │
│                                                        [Save]        │
├─ History ────────────────────────────────────────────────────────────┤
│ 18 Dec  DigiProject team   Seats 5 → 10                              │
└──────────────────────────────────────────────────────────────────────┘

Settings → Organization   (Solo)
┌──────────────────────────────────────────────────────────────────────┐
│ Work as an organization                                              │
│ Add colleagues and choose what they can use. Your account and        │
│ everything in it stay yours.                                         │
│ Name*  [            ]   Legal name [            ]  Tax no. [       ] │
│ Country* [          ]   Address    [            ]  Seats*  [ 5 ]     │
│                                              [Send for approval]     │
└──────────────────────────────────────────────────────────────────────┘

Settings → Platform   (Superuser)
┌──────────────────────────────────────────────────────────────────────┐
│ [Organizations]   Requests (2)   Defaults   History                  │
├──────────────────────────────────────────────────────────────────────┤
│ Search [            ]  Status [All ▾]         [New organization]     │
│ Organization          Seats     Admins   Status                      │
│ Example Architects    8 / 10    1        Active                      │
│ Sample Engineers      14 / 10   2        Active, over its limit      │
│ Old Company           3 / 5     0        Active, no admin            │
├─ Example Architects ─────────────────────────────────────────────────┤
│ Seats [ 10 ]   Status [Active ▾]   Note [                        ]   │
│ Allowed for this organization          Members get it now            │
│ [x] Orto Data · open                   Everyone                      │
│ [x] Orto Data · export                 2 people                      │
│ [ ] Sharing machines                   —                             │
│ Turning off "Orto Data · open" affects 7 people and also turns off   │
│ label and export.                             [Cancel]  [Save]       │
└──────────────────────────────────────────────────────────────────────┘

/register                                      /join?…  (the link)
┌───────────────────────────────────┐          ┌──────────────────────────────┐
│ ( ) For me  (•) For my organization│         │ Example Architects invites   │
│ First name [     ] Last name [   ]│          │ new@example.com              │
│ E-mail     [                     ]│          │ [I am new]  [I have an       │
│ Organization [      ] Country [  ]│          │              account]        │
│ Seats wanted [ 5 ]                │          │ Name, password (twice)       │
│ What will you use DiGi for? [    ]│          │ What an admin can and cannot │
│                  [Send request]   │          │ do ▸              [Join]     │
└───────────────────────────────────┘          └──────────────────────────────┘
```

| Component | Repository, file |
|---|---|
| Views `SettingsOrganization`, `SettingsPlatform`, `Register`, `Join` | DiGi.User.WebAPI.UI, `Views/User/` |
| Partials `_OrganizationProfile`, `_OrganizationMembers`, `_FunctionMatrix` (used by both roles), `_AccountRequestForm` (used by conversion and registration), `_AuditList` | the same |
| `digiUser.setupOrganization`, `setupPlatform`, `setupFunctions`, `setupRegister`, `setupJoin` | DiGi.User.WebAPI.UI, `organization.js`, beside `user.js` |

On a phone the tables become cards, and the matrix becomes one list with a choice per function. The secret of a link is in the part of the address after `#`,
so it reaches no server log.

## 11. Security
| Risk | Control |
|---|---|
| An admin raises their own rights | Admin routes cannot write `allowed`, `max_seats`, `status` or `level`; the limit is read from the database in the same transaction |
| An admin reaches another organization | No id in the request (§7); a fact with two organizations goes through every route |
| An Org Admin takes over a member's account | They can neither set nor reset a password. A forgotten one goes to the operator (issue 1.18), later to e-mail |
| A stolen Superuser session | Fresh sign-in for every change, a history entry, and no route that makes a Superuser |
| Somebody is added against their will | An existing account must sign in and accept |
| Finding out who has an account | Registration always answers the same. An invitation link reveals it to its holder; this is bounded by the seats and by 20 invitations an hour |
| Names used for phishing | Organization names are plain text, at most 100 characters, and approved by a person |

## 12. Not included
- **Restricting pages that are public today.** This is a separate decision per page; its routes on `api.digiproject.uk` would need a sign-in too, and
  scripts that read them without one would stop.
- Billing, several organizations at once, groups, organization-owned data, machines shared with a whole organization (D17 decided against it),
  sign-in through a company's own system, "act as this user".

## 13. Order of work
| Phase | Result | Issues |
|---|---|---|
| **A. Foundation** | Tables, the rule, `GET user/functions`. Nothing visible changes | O1–O3 |
| **B. Enforcement** | Routes check. First two weeks **only logging** what would be refused, then refusing | O4 |
| **C. Organizations** | Platform and Organization tabs, links, seats, history. **Usable from here, with the operator creating organizations** | O5, O6 |
| **D. Requests** | Conversion, more seats, the registration page (switch off) | O7 |
| **E. Nodes** | `nodes.*` in the node service | O8 |

**Facts:** the rule as a table of cases (every role × limit × setting × exception × status); two organizations through every route; 20 parallel additions
for one free seat give exactly one; the last admin, also with two parallel demotions; a change refused on the next request; lowered seats; a lost
`version`; the history row missing means the change is missing; the migration leaves every existing account with exactly what it had. **Browser:** every page as
every role, on a desktop and a phone, on both sites.

**Going back:** the checks have a switch back to "only logging". The new tables are additions, so the previous version runs on the migrated database.
