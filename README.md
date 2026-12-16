# DiGi.Node

DiGi.Node moves DiGi calculations from the server onto the user's own Windows machines. A small tray application
(**DiGi.Node.UI**, a separate repository) registers each machine with the user's DiGi account. The machine then appears
on the account's Settings page with its name, version and live status. It receives jobs: a script or a signed package,
plus JSON input. It runs them in an isolated worker process and reports progress and results back. A job can be
cancelled from the tray or from the web page.

This repository will hold the shared, UI-free parts:

| Project (planned) | Target | Role |
|---|---|---|
| `DiGi.Node` | `netstandard2.0` | Contracts: node, job, package manifest, statuses, progress; `Query`/`Create`/`Modify`/`Convert` |
| `DiGi.Node.Runtime` | `netstandard2.0` | The only API a script or package sees: `INodeJobContext` (input, progress, cancellation, brokered HTTP) |
| `DiGi.Node.PostgreSQL` | `net10.0` | Tables and the claim/acknowledge job queue |
| `DiGi.Node.WebAPI` | `net10.0` | Web API extension on `api.digiproject.uk`: pairing, heartbeat, jobs, packages; the user's machine list |

> [!IMPORTANT]
> **Status: design phase (stage 0).** There is no code yet. The design, its research and the open questions are in
> [documentation/](documentation/README.md). Read [Decisions and Open Questions](documentation/13%20-%20Decisions%20and%20Open%20Questions.md)
> before starting any implementation issue.

## Related repositories
- `DiGi.Node.UI`: the tray application, the sandboxed worker and the installer/updater (created later).
- `DiGi.User.WebAPI.UI`: the relay routes and `user.js` section for the machine list.
- `DiGi.GIS.WebAPI.UI`: the host markup of the Settings page.
- `DiGi.Scripting`: C# (Roslyn) and Python (IronPython) script execution.
- `DiGi.UI.Windows`: `TrayApplicationContext<TWindow>`.
- `DiGi.GIS.PostgreSQL.UI`: the tray application this work replaces, step by step.
