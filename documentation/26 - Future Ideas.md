# 26 — Future Ideas

Ideas for DiGi.Node that are **not designed and not planned**. They have no decision, no issue and no date. This document keeps them, so that they are not lost and the current work does not close the door on them. They were proposed on
2026-12-18 together with the seven additions of [25](25%20-%20Runs%20and%20Results.md).

| § | Idea | In one sentence | Needs first |
|---|---|---|---|
| 1 | Schedules and triggers | Calculations start by time or when data changes | [25 §4](25%20-%20Runs%20and%20Results.md#4-only-what-changed-d128), [25 §6](25%20-%20Runs%20and%20Results.md#6-saved-setups-d130) |
| 2 | Compare two runs | The differences between two results, on the map and in a table | [25 §5](25%20-%20Runs%20and%20Results.md#5-results-on-the-map-d129) |
| 3 | Grasshopper, Revit and Dynamo | Send a model to a machine from the design program | Uploads of files (phase 3), the scope `node.run` |
| 4 | Result passport | One page that says how a result was made | The input hash of [25 §4](25%20-%20Runs%20and%20Results.md#4-only-what-changed-d128) |
| 5 | Visual workflow builder | Connect approved steps as blocks, without code | User-composed workflows (phase 4) |
| 6 | Contribution page | What your machines have done, and what it cost | The measurements of [25 §1](25%20-%20Runs%20and%20Results.md#1-what-every-job-records-d126) |

**How an idea becomes work:** the owner picks one, it gets a design of its own (or a part of an existing document), decisions in [13](13%20-%20Decisions%20and%20Open%20Questions.md), issues in [12](12%20-%20Roadmap.md), and its section here becomes a link.

## 1. Schedules and triggers
**What:** a saved setup starts by itself: "every Sunday at 02:00", "when new building data was imported", "when my PC has been idle for an hour". Together with "only what changed", shared results stay fresh without anybody thinking of them.

**How it could fit:** `NodeSweepService` already runs every 60 seconds (D26) and could create the job. A trigger would point to a saved setup, so there is one place with the parameters.

**Open questions:**
- **Nobody is there.** Every start so far is a click, or a rule for a model. A schedule would need a consent of its own that names the script, the machines, the longest time and an end date, and a fresh session to create it.
- **What if it goes wrong?** After a few failures in a row it should pause and tell the user once, not every week.
- **Missed times:** one run when the machine is back, not five.
- **A new script version:** stop and ask, or go on? For a signed system script going on may be fine; for the user's own it is not.
- **Time zones and the change to summer time;** many schedules at the same full hour.
- **Models** must not create or change schedules: that would be a way around "ask me".

**Keep ready now:** saved setups have an id of their own and no field that assumes a click. The creator of a job (`NodeJobCreator`) is an enum that can get a new value.

## 2. Compare two runs
**What:** choose two runs and see what differs: old and new solver version, variant A and B, before and after a correction. Buildings with a large difference are marked on the map, and a table lists the largest ones with both values.

**How it could fit:** the map page gets a second workflow and a diverging colour scale, which [25 §5](25%20-%20Runs%20and%20Results.md#5-results-on-the-map-d129) already plans. The two limits per quantity of [07 §6.2](07%20-%20Security.md#62-how-much-a-solar-result-may-differ-d100) could say what
counts as "the same". It would also help with the approval of a new solver version, which is done with a report today.

**Open questions:** which runs may be compared (same script, same area, same unit); buildings that exist in only one run; runs whose files are gone after 90 days; whether a run can be compared with the shared data that is stored now.

**Keep ready now:** map values have a fixed key `(countyId, reference)` and a declared unit.

## 3. Grasshopper, Revit and Dynamo as clients
**What:** a component "Run on DiGi Node" takes a model from the design program, sends it to one of the user's machines and returns the result. The program stays usable while the calculation runs. DiGi builds plugins for these programs already.

**How it could fit:** it is one more client of the `node/user/...` routes, which are complete without the web page ([20 §2](20%20-%20Android%20App%20%28Future%29.md#2-rules-the-current-work-follows), D63). DiGi has component libraries for these programs. The model would be uploaded with `server.upload`, and the result downloaded.

**Open questions:**
- **Signing in.** A token with `node.run` can start a job, but by decision it cannot load or store **files** ([04 §6.1](04%20-%20Node%20Protocol.md#61-what-a-token-may-call)). Either a new narrow scope or a sign-in window in the component is needed. The component must not save a password in the file of the project.
- **Recalculation.** Grasshopper runs again at every change of a slider. The component needs a button or a wait, and memoisation for inputs that were there before.
- **Versions.** Model and step must understand the same `DiGi.Analytical` types ([18 §4.5](18%20-%20Workflows%20and%20Artifacts.md#45-versions-are-a-contract)).
- **A shortcut:** if DiGi Node runs on the same PC, should the data still go through the server? Today everything does, and one source of control is a principle.

**Keep ready now:** nothing beyond the rules for the Android app.

## 4. Result passport
**What:** a page that can be attached to a report: script and version, parameters, state of the input data, machine, time, the server's check and its outcome, and a code with which anybody can verify that the page is genuine.

**How it could fit:** most of it is in "What this job did" ([17 §4.2](17%20-%20User%20Information%20and%20Notifications.md#42-what-this-job-did-job-details)). The input hash proves later whether the data is still the same.

**Open questions:**
- **How long?** Records are deleted after 90 days unless an output is pinned (D95). A passport must outlive them, so either it carries everything itself and a signature, or it keeps the record.
- **What may it claim?** "Calculated with this script from this data", never "correct". This belongs to the terms of use (D105).
- **Which key signs it?** Not the server key for user packages, which has one purpose only ([07 §5](07%20-%20Security.md#5-signing-and-key-management)).
- **Personal data:** the name of the machine and of the account only if the user wants it.

**Keep ready now:** the input hash, and parameters stored exactly as they were sent.

## 5. Visual workflow builder
**What:** the user connects steps as blocks on a canvas: read buildings, change the windows, simulate, compare. Only connections that fit can be made. An AI model could propose the same graph, and the user sees it as a picture before it runs.

**How it could fit:** the definition is JSON with typed inputs and outputs already, and the server checks it when it is submitted ([18 §5.1](18%20-%20Workflows%20and%20Artifacts.md#51-definition)). Composed workflows are planned for phase 4 and the "call plans" of a model for phase 5; this would be their page. It is safer than code, because every
block is an approved step.

**Open questions:** whether a list of steps is enough for most users and the canvas is only for the rest; a way to use it with the keyboard and on a phone; whether users may pass workflows on to each other; what happens to a saved workflow when a step gets a new version.

**Keep ready now:** every input and output of a step has a plain name and a description in its manifest, not only a type.

## 6. Contribution page
**What:** "This month your machines calculated 12,400 buildings in 31 hours, using about 9 kWh." Per machine and per script, with the results that went into the shared data.

**How it could fit:** a sum over the measurements of [25 §1](25%20-%20Runs%20and%20Results.md#1-what-every-job-records-d126).

**Open questions:**
- **The electricity is a guess.** Windows gives no reliable number for a whole PC without extra rights. The user could enter the watts of the machine, and the page would say "about".
- **Longer than 90 days:** monthly sums would have to be kept separately, as numbers without jobs.
- **Privacy on a shared machine:** the owner sees a total, not who calculated what.
- **No ranking between users.** It would reward leaving PCs on.

**Keep ready now:** processor time and units of work are recorded per claim from phase 1.

## 7. Considered and not kept
| Idea | Why not |
|---|---|
| Machines exchange files directly in the same network | Opens an inbound port at the user (N5) and a second way for data. The cache already avoids most repeated downloads |
| A public pool of strangers' machines | Out of scope since stage 0 ([01 §4](01%20-%20Overview%20and%20Goals.md#4-scope)): another trust model |
