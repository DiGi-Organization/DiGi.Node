# AI Guidelines of DiGi.Node — Index

Guidelines that concern only DiGi Node (`DiGi.Node`, `DiGi.Node.UI` and their release). Read them **in addition to** the
workspace guidelines, whose index is `DiGi.Maintenance/documentation/AI Guidelines/README.md` (relative to the workspace
root); the workspace guidelines apply here in full. Open a file only when its row matches the task.

| File | Read when |
|------|-----------|
| [Maintenance - Releasing a Version.md](Maintenance%20-%20Releasing%20a%20Version.md) | Preparing, packing, signing or publishing a release of DiGi Node, or changing `Node.json` on the server (`Enabled`, `ReleasesDirectory`, `MinimumWindowsBuild`, `OperatorUserIds`, `ProblemReportAddress`) - only on the owner's request, only the owner signs. |
| [Maintenance - Release Keys.md](Maintenance%20-%20Release%20Keys.md) | Anything about the two release keys: making, storing, building in or replacing one - by the owner's hand only, never by an agent, a build or a server. |

Both files are public: never add a passphrase, a password, a recovery key, a server address or login, the content of a
`.pem` file, or where a stick is kept.

The design of the system is in [documentation/README.md](../README.md). How to add a file here:
`Maintenance - AI Guidelines Propagation.md` §5 of the workspace guidelines.
