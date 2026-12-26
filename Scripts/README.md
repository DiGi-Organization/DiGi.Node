# Scripts of DiGi.Node — Index

Scripts that concern only DiGi Node (`DiGi.Node`, `DiGi.Node.UI` and their packages and releases). The scripts that serve every
repository, and the conventions for both, are in `DiGi.Maintenance/Scripts` (paths are relative to the workspace root;
`Maintenance - Scripts.md` in `DiGi.Maintenance/documentation/AI Guidelines`). Run them from this folder unless a section says
otherwise.

| Script | Run when |
|--------|----------|
| [PublishNode.ps1](PublishNode.ps1) | The self-contained program is needed in `DiGi.Node.UI\publish`: before the facts of `DiGi.Node.UI.xUnit` that start the shipped worker, and again after a change to the worker, the tray or `DiGi.Node.Runtime`, or after a trial. |
| [PackNode.ps1](PackNode.ps1) | Packing a release, only on the owner's request, or a trial (`-Trial`). |
| [NewNodeReleaseKey.ps1](NewNodeReleaseKey.ps1) | **Only the owner:** making a release key, once per key. An agent never runs it with a release key. |
| [SignNodeRelease.ps1](SignNodeRelease.ps1) | **Only the owner:** signing a packed release or a list of server keys, with the drive of the key connected. |
| [PublishNodeRelease.ps1](PublishNodeRelease.ps1) | **On the server:** publishing a signed release from the synchronized folder, `-Preview` first. `DiGi.Maintenance/Scripts/Deploy.ps1 -NodeRelease` calls it on the build computer. |
| [PublishNodePackage.ps1](PublishNodePackage.ps1) | Building and packing a package from a project and its `NodePackage.json`. |
| [CheckNodePackage.ps1](CheckNodePackage.ps1) | Started by `PublishNodePackage.ps1`: is everything the package needs in it? |
| [SignNodePackage.ps1](SignNodePackage.ps1) | **Only the owner:** signing a package, with the drive of the key connected. |
| [UploadNodePackage.ps1](UploadNodePackage.ps1) | Uploading a signed package to one named server, on the owner's request. |
| [SignNodeWorkflow.ps1](SignNodeWorkflow.ps1) | **Only the owner:** signing a system workflow, with the drive of the key connected. |
| [SetupNodeDatabase.ps1](SetupNodeDatabase.ps1) | Once per server: creating the database `node_main` and its role. Never against production without the owner. |
| [CaptureSolarMeasurement.ps1](CaptureSolarMeasurement.ps1) | Before a measurement of the limits of the solar check (07 §6.2): captures buildings and weather of a county part from the deployed API, GET only, for [DiGi.Node.SolarMeasurement](../../DiGi.Test/DiGi.Node.SolarMeasurement/README.md). |

Never ask for a passphrase. Keys and machine settings stay in `DiGi.Maintenance/user files`: the build copies the `user files` of this
repository into its output, and a deploy ships them. This folder is public.

How a release is made, step by step: [Maintenance - Releasing a Version.md](../documentation/AI%20Guidelines/Maintenance%20-%20Releasing%20a%20Version.md).

## Publish the program
Publishes the tray, the worker and the package of the self-check self-contained (`win-x64`, the .NET runtime inside) into the git-ignored `DiGi.Node.UI\publish`, without touching `DiGi.Node.UI\bin`. Build with `DiGi.Maintenance/Scripts/BuildAll.ps1` first: the libraries are taken as they are built. The folder is what the installer packs, and the facts of `DiGi.Node.UI.xUnit` that need the shipped worker read it.
```powershell
PowerShell -NoProfile -ExecutionPolicy Bypass -File ".\PublishNode.ps1"
```

## Release
Three steps, only on the owner's request. `PackNode.ps1` makes the installer, the full and the delta package in the git-ignored `DiGi.Node.UI\releases\stable` (keep that folder: the next delta needs it) with the pinned `vpk` of `.config\dotnet-tools.json`. `SignNodeRelease.ps1` signs it with the USB drive of a release key connected, writes `release-index.json` and `release.json`, and refuses what an installed tray would refuse. `NewNodeReleaseKey.ps1` makes a key once. The two scripts with a key need PowerShell 7, are run by hand by the owner, and ask for the passphrase. Checklist: DiGi.Node, document 09, section 2.1.
```powershell
# Once per key, each on an encrypted USB drive of its own
pwsh -NoProfile -ExecutionPolicy Bypass -File ".\NewNodeReleaseKey.ps1" -KeyId "release-2027-a" -Directory E:\

# Pack the version of DiGi.Node.UI\Directory.Build.props, then sign it
PowerShell -NoProfile -ExecutionPolicy Bypass -File ".\PackNode.ps1"
pwsh -NoProfile -ExecutionPolicy Bypass -File ".\SignNodeRelease.ps1" -KeyFile "E:\release-2027-a.pem"

# Sign a list of server keys instead
pwsh -NoProfile -ExecutionPolicy Bypass -File ".\SignNodeRelease.ps1" -KeyFile "E:\release-2027-a.pem" -KeyList "C:\Temp\keys.json"

# A trial that talks to a development server (a test database only: the connection is not encrypted)
pwsh -NoProfile -ExecutionPolicy Bypass -File ".\NewNodeReleaseKey.ps1" -KeyId "trial-dev" -Directory C:\Temp
PowerShell -NoProfile -ExecutionPolicy Bypass -File ".\PackNode.ps1" -Trial -Version 0.0.1 -TrialKey "trial-dev|<public key>" -TrialServer "http://localhost:5297/"
```

## Publish a release
`Deploy.ps1 -NodeRelease` copies only the signed release from `DiGi.Node.UI\releases\stable` to `SOFTWARE_DIRECTORY\DiGi.Node.Releases`; it builds nothing and synchronizes nothing else. `PublishNodeRelease.ps1` then runs **on the server** and copies it into `ReleasesDirectory` of the service's `Node.json`. Both check size and SHA-256 of the installer and of every package of the version first, copy only files the release names, and copy `release.json` last. Refused are an incomplete folder, a trial, an older version, and other content for a published package.
```powershell
# Build computer
pwsh -NoProfile -ExecutionPolicy Bypass -File "..\..\DiGi.Maintenance\Scripts\Deploy.ps1" -NodeRelease

# Server: check, then publish
powershell -NoProfile -ExecutionPolicy Bypass -File ".\PublishNodeRelease.ps1" -Preview
powershell -NoProfile -ExecutionPolicy Bypass -File ".\PublishNodeRelease.ps1"
```

## Build a package
`PublishNodePackage.ps1` builds a system package with `dotnet publish`, compares it with its `.deps.json`, runs `CheckNodePackage.ps1` on it, writes the manifest and packs `<repository>\packages\<name>-<version>.zip` (git-ignored). What the project cannot say (kind, entry point, sandbox, limits, …) is in `NodePackage.json` beside the project; an unknown field is refused. The version is the one of the project. The same commit and the same libraries give the same file. Uncommitted changes are refused, except with `-Trial`. Exit codes: 0 packed, 1 a step failed, 2 refused.

A step also has `Inputs` and `Outputs`, lists of ports, and `Tools`, a list of `name@version`. Only a step may have them. The same holds for `Map`, the results on a map ([25 §5.2](../documentation/25%20-%20Runs%20and%20Results.md#52-how-it-works)): an `Output` that is one `text/csv` file, and 1 to 10 `Values` with a `Column`, a `Label`, a `Unit` and a `Scale` (`Sequential` or `Diverging`).
```json
"Inputs":  [ { "Name": "weather", "Kind": "Object", "Count": "One", "Types": [ "DiGi.EPW.Classes.EPWFile" ] } ],
"Outputs": [ { "Name": "report", "Kind": "File", "Count": "Many", "MediaTypes": [ "text/csv" ] } ]
```
`Kind` is `Object` (with `Types`, full type names) or `File` (with `MediaTypes`), `Count` is `One` or `Many`. The script writes the `TypeNames` of the manifest itself, from the DiGi assemblies in the package. An output type that is not one of them is refused. A step without `Outputs` is packed with a warning.

`CheckNodePackage.ps1` is the closure check: every reference of every assembly is in the package or in `Microsoft.NETCore.App`, every assembly loads with all its types, and the entry point can be created and is an `INodeTask`, or an `INodeStep` for a step. It names an assembly that is missing (the `HintPath` trap) or that belongs to ASP.NET Core or Windows Desktop. It needs PowerShell 7.6 or newer and an installed .NET 10 runtime: the references are judged against .NET 10 in any such PowerShell, while the load test runs on the .NET of the PowerShell itself.
```powershell
# Build the libraries first: they are taken as they are built
pwsh -NoProfile -ExecutionPolicy Bypass -File ".\PublishNodePackage.ps1" -Project "..\..\DiGi.Node.UI\DiGi.Node.Canary\DiGi.Node.Canary.csproj"
```

## Sign and upload a package
`SignNodePackage.ps1` is run by the owner with the release key connected. It signs the exact bytes of `manifest.json`, checks the result as a server and a node do, and writes `<package>.signature.json` beside the package. Remove the drive afterwards. `UploadNodePackage.ps1` checks both again, sends them to `POST node/admin/packages`, and never prints the operator key. The same package again is no error; the same version with other content is (409).

The operator key is in `DiGi.Maintenance/user files/Node_WebAPI.conf`, for one server; `-HostUri` has to name the same one:
```
HostUri=https://api.example.com
Key=<Key of extensions\node\NodeAdmin.json on that server>
```
On the server, `NodeAdmin.json` needs `"Enabled": true`, this `Key`, and the public halves of the release keys in `ReleaseKeys` (`KeyId` and `PublicKey`).
```powershell
pwsh -NoProfile -ExecutionPolicy Bypass -File ".\SignNodePackage.ps1" -Package "..\..\DiGi.Node.UI\packages\digi.canary-0.1.0.zip" -KeyFile "E:\key-1.pem"
pwsh -NoProfile -ExecutionPolicy Bypass -File ".\UploadNodePackage.ps1" -Package "..\..\DiGi.Node.UI\packages\digi.canary-0.1.0.zip" -HostUri "https://api.example.com"
```

## Sign a system workflow
`SignNodeWorkflow.ps1` is run by the owner with the release key connected. It signs the exact bytes of a definition of `..\files\workflows`, reads the result back as the server does, and writes `<definition>.signed.json` beside it. Read the definition before signing it. Remove the drive afterwards.

On the server: put the signed file, and only it, into the folder that `WorkflowsDirectory` of `extensions\node\Node.json` names (relative to the folder of the extension), with `ArtifactsDirectory` set and the public half of the key in `ReleaseKeys` of `NodeAdmin.json`. The workflow is offered once every package it names is published; a definition that does not fit its packages is logged and left out (18 §5.1).
```powershell
pwsh -NoProfile -ExecutionPolicy Bypass -File ".\SignNodeWorkflow.ps1" -Definition "..\files\workflows\solar.buildingradiation.json" -KeyFile "E:\key-1.pem"
```

## Set up the database node_main (one-time, per server)
Creates what DiGi.Node needs before any table exists (DiGi.Maintenance#23): the database `node_main`, the
schema `node` inside it and the role `digi_node` that owns both. Nothing else - no tables (the converter of
DiGi.Node#5 creates them), no grants anywhere, and not one statement against the user database: `digi_node`
gets every right from ownership alone. The connection comes from a `Node_PostgreSQL_Main.conf` (production)
or `Node_PostgreSQL_Test.conf` (the facts) with the keys `HOST`, `PORT`, `USERNAME`, `PASSWORD`, `DATABASE`;
without `-ConfPath` every `user files` folder under the workspace is searched for one. A conf naming another
user or database is refused before a connection is opened, so pointing the script at the user-database conf
exits 2. `PASSWORD` is read from the conf and passed to psql through the process environment only - never
printed, never written to a file; the privileged password (default user `postgres`) is prompted for, hidden,
and only when something is missing. The script asks for a confirmation naming the server first and is never
run against production without the owner. It keeps every object it finds - an existing database, schema or
role is never recreated or dropped, and a wrong owner or an over-privileged role is reported with the
command that fixes it (exit 1, nothing changed). Idempotent: a second run changes nothing and needs no
privileged password. Exits 0 on success or a user cancel, 1 when the server refused or an object is wrong,
2 on an invalid invocation. Needs psql 15 or newer.
```powershell
# Test server - the conf the facts read, kept in the git-ignored DiGi.Test/user files/
PowerShell -NoProfile -ExecutionPolicy Bypass -File ".\SetupNodeDatabase.ps1" -ConfPath "<workspace>\DiGi.Test\user files\Node_PostgreSQL_Test.conf"

# Production - in person, with the owner; the conf is written by the owner
PowerShell -NoProfile -ExecutionPolicy Bypass -File ".\SetupNodeDatabase.ps1" -ConfPath "<workspace>\DiGi.Node\user files\Node_PostgreSQL_Main.conf"
```
