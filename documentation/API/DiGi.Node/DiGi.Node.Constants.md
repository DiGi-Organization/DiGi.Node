#### [DiGi\.Node](DiGi.Node.Overview.md 'DiGi\.Node\.Overview')

## DiGi\.Node\.Constants Namespace
### Classes

<a name='DiGi.Node.Constants.AlarmKey'></a>

## AlarmKey Class

The keys of the operator alarms \(17 §3\.6, D92\)\. An alarm with a key is open until it is over, and the key names what it is about, never the data of a user\.

```csharp
public static class AlarmKey
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → AlarmKey
### Fields

<a name='DiGi.Node.Constants.AlarmKey.MachineDisputed'></a>

## AlarmKey\.MachineDisputed Field

A machine got its third dispute within 30 days, so only the operator can clear the mark\. The id of the machine follows\. Severity Decision\.

```csharp
public const string MachineDisputed = "machine.disputed";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.AlarmKey.MinimumVersionIgnored'></a>

## AlarmKey\.MinimumVersionIgnored Field

A `minimumVersion` above the newest published release was ignored\. Severity Warning\.

```csharp
public const string MinimumVersionIgnored = "version.minimumIgnored";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.AlarmKey.PairingBudget'></a>

## AlarmKey\.PairingBudget Field

The pairing budget of all addresses together is used up\. Severity Security\.

```csharp
public const string PairingBudget = "pairing.budget";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.AlarmKey.ServerStepFailed'></a>

## AlarmKey\.ServerStepFailed Field

The same server step failed three times in a row\. The name of the step follows\. Severity Warning\.

```csharp
public const string ServerStepFailed = "serverStep.failed";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.AlarmKey.SweepStalled'></a>

## AlarmKey\.SweepStalled Field

The timer of the sweeps and timely events has not finished a run for too long\.

```csharp
public const string SweepStalled = "sweep.stalled";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.Capability'></a>

## Capability Class

The names of the capabilities a package may ask for\. Which trust level may have which one is decided by [IsCapabilityAllowed\(string, PackageTrust\)](DiGi.Node.md#DiGi.Node.Query.IsCapabilityAllowed(string,DiGi.Node.Enums.PackageTrust) 'DiGi\.Node\.Query\.IsCapabilityAllowed\(string, DiGi\.Node\.Enums\.PackageTrust\)')\.

```csharp
public static class Capability
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Capability
### Fields

<a name='DiGi.Node.Constants.Capability.FilesReadUserPicked'></a>

## Capability\.FilesReadUserPicked Field

Reading a file or folder the person at the machine picks for this one job\.

```csharp
public const string FilesReadUserPicked = "files.read.user-picked";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.Capability.GisRead'></a>

## Capability\.GisRead Field

Reading the GIS data routes as the owner of the job\.

```csharp
public const string GisRead = "gis.read";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.Capability.Gpu'></a>

## Capability\.Gpu Field

Direct3D 12 device access, in a plain AppContainer only\.

```csharp
public const string Gpu = "gpu";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.Capability.NetworkAny'></a>

## Capability\.NetworkAny Field

Direct internet access\. Never allowed\.

```csharp
public const string NetworkAny = "network.any";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.Capability.ProcessSpawn'></a>

## Capability\.ProcessSpawn Field

Starting child processes, which stay in the same sandbox\.

```csharp
public const string ProcessSpawn = "process.spawn";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.Default'></a>

## Default Class

The fixed addresses and formats of DiGi Node\.

```csharp
public static class Default
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Default
### Fields

<a name='DiGi.Node.Constants.Default.NodeWebAPIUri'></a>

## Default\.NodeWebAPIUri Field

The base address of the web API of DiGi Node\.

```csharp
public const string NodeWebAPIUri = "https://api.digiproject.uk";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.Default.PairingVerificationUri'></a>

## Default\.PairingVerificationUri Field

The page where the user approves a pairing\. The tray opens it with `?code=` and the user code\. The page itself comes with DiGi\-Organization/DiGi\.User\.WebAPI\.UI\#4; until then this is the site it will live on\.

```csharp
public const string PairingVerificationUri = "https://gis.digiproject.uk";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.Default.UserCodeAlphabet'></a>

## Default\.UserCodeAlphabet Field

The characters of a user code: no zero, one, letter O, letter I or letter L\.

```csharp
public const string UserCodeAlphabet = "23456789ABCDEFGHJKMNPQRSTUVWXYZ";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.Default.UserCodeLength'></a>

## Default\.UserCodeLength Field

The number of characters of a user code, shown in two groups of four\.

```csharp
public const int UserCodeLength = 8;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.DirectoryName'></a>

## DirectoryName Class

The names of the folders a package may contain\.

```csharp
public static class DirectoryName
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → DirectoryName
### Fields

<a name='DiGi.Node.Constants.DirectoryName.Lib'></a>

## DirectoryName\.Lib Field

The folder of the managed assemblies\.

```csharp
public const string Lib = "lib";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.DirectoryName.Runtimes'></a>

## DirectoryName\.Runtimes Field

The folder of the native libraries\.

```csharp
public const string Runtimes = "runtimes";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.DirectoryName.Tool'></a>

## DirectoryName\.Tool Field

The folder of the files of a tool package\.

```csharp
public const string Tool = "tool";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.Duration'></a>

## Duration Class

The periods of a job that are fixed by the design\. A period that can be changed is a setting, not listed here\.

```csharp
public static class Duration
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Duration
### Fields

<a name='DiGi.Node.Constants.Duration.AlarmHistory'></a>

## Duration\.AlarmHistory Field

How far back the operator's list of alarms reaches for the alarms that are over \(17 §3\.6\); an alarm that is still open is always listed\.

```csharp
public static readonly TimeSpan AlarmHistory;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.Constants.Duration.AnyMachineAge'></a>

## Duration\.AnyMachineAge Field

The age a machine and a grant on it must have before the machine claims a job that does not name it\.

```csharp
public static readonly TimeSpan AnyMachineAge;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.Constants.Duration.ArtifactUpload'></a>

## Duration\.ArtifactUpload Field

How long an unfinished upload of an artifact is kept after its last part \(18 §4\.2\)\.

```csharp
public static readonly TimeSpan ArtifactUpload;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.Constants.Duration.Checkpoint'></a>

## Duration\.Checkpoint Field

The shortest time between two accepted checkpoints of a job\.

```csharp
public static readonly TimeSpan Checkpoint;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.Constants.Duration.DailySweep'></a>

## Duration\.DailySweep Field

The pause between two passes of the daily work: account reconciliation, unused machines and retention\.

```csharp
public static readonly TimeSpan DailySweep;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.Constants.Duration.DisputeWindow'></a>

## Duration\.DisputeWindow Field

The time within which the dispute marks of a machine are counted against [OwnerClearableDisputes](DiGi.Node.Constants.md#DiGi.Node.Constants.Limit.OwnerClearableDisputes 'DiGi\.Node\.Constants\.Limit\.OwnerClearableDisputes') \(07 §6\)\.

```csharp
public static readonly TimeSpan DisputeWindow;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.Constants.Duration.HandBackHold'></a>

## Duration\.HandBackHold Field

The time for which a machine does not claim a job it handed back\.

```csharp
public static readonly TimeSpan HandBackHold;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.Constants.Duration.HeadStart'></a>

## Duration\.HeadStart Field

The time for which only the best\-ranked free machine may claim a job that any machine may run\.

```csharp
public static readonly TimeSpan HeadStart;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.Constants.Duration.JobToken'></a>

## Duration\.JobToken Field

The time a job token or a delivery token stays valid\.

```csharp
public static readonly TimeSpan JobToken;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.Constants.Duration.KeyRotation'></a>

## Duration\.KeyRotation Field

The age of a key from which a session opens only the rotation routes\.

```csharp
public static readonly TimeSpan KeyRotation;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.Constants.Duration.LateResult'></a>

## Duration\.LateResult Field

The time after its end during which the result of an expired job is still accepted\.

```csharp
public static readonly TimeSpan LateResult;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.Constants.Duration.Lease'></a>

## Duration\.Lease Field

The time a claim stays valid without a progress message\.

```csharp
public static readonly TimeSpan Lease;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.Constants.Duration.OrphanGrace'></a>

## Duration\.OrphanGrace Field

The time for which the data of an account that no longer exists is kept before it is deleted\.

```csharp
public static readonly TimeSpan OrphanGrace;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.Constants.Duration.PairingApprovalLockout'></a>

## Duration\.PairingApprovalLockout Field

The time an account is locked out of pairing approvals after too many failures \(04 §8\)\.

```csharp
public static readonly TimeSpan PairingApprovalLockout;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.Constants.Duration.PairingCode'></a>

## Duration\.PairingCode Field

The time a pairing code stays valid\.

```csharp
public static readonly TimeSpan PairingCode;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.Constants.Duration.PairingPoll'></a>

## Duration\.PairingPoll Field

The shortest time between two polls of the pairing token\.

```csharp
public static readonly TimeSpan PairingPoll;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.Constants.Duration.PairingRepeat'></a>

## Duration\.PairingRepeat Field

The time after the first answer of the pairing token during which a repeat answers the same\.

```csharp
public static readonly TimeSpan PairingRepeat;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.Constants.Duration.PendingKey'></a>

## Duration\.PendingKey Field

The time a new key waits for its confirmation before it is dropped\.

```csharp
public static readonly TimeSpan PendingKey;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.Constants.Duration.Progress'></a>

## Duration\.Progress Field

The shortest time between two progress messages of a job\.

```csharp
public static readonly TimeSpan Progress;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.Constants.Duration.ResultOverview'></a>

## Duration\.ResultOverview Field

The longest time the comparison of one county part for the overview may take \(`server.results.overview`, 25 §4\.3\)\.

```csharp
public static readonly TimeSpan ResultOverview;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.Constants.Duration.ResultOverviewKept'></a>

## Duration\.ResultOverviewKept Field

How long the comparison of one county part is answered from memory \(25 §4\.3\)\.

```csharp
public static readonly TimeSpan ResultOverviewKept;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.Constants.Duration.RetentionDelay'></a>

## Duration\.RetentionDelay Field

The time from a change that shortens a retention period to its start, in which it can be taken back\.

```csharp
public static readonly TimeSpan RetentionDelay;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.Constants.Duration.ServerStepAnswer'></a>

## Duration\.ServerStepAnswer Field

How long the answer about an upload is kept for a request that asks again \(18 §7\)\.

```csharp
public static readonly TimeSpan ServerStepAnswer;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.Constants.Duration.ServerUpload'></a>

## Duration\.ServerUpload Field

The longest time the check of one upload of a user may take \(`server.upload`, 18 §7\)\.

```csharp
public static readonly TimeSpan ServerUpload;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.Constants.Duration.Session'></a>

## Duration\.Session Field

The time a session token of a machine stays valid\.

```csharp
public static readonly TimeSpan Session;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.Constants.Duration.SessionChallenge'></a>

## Duration\.SessionChallenge Field

The time a session challenge stays valid\.

```csharp
public static readonly TimeSpan SessionChallenge;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.Constants.Duration.SessionFailureWindow'></a>

## Duration\.SessionFailureWindow Field

The window of [SessionSignatureFailuresBeforeEvent](DiGi.Node.Constants.md#DiGi.Node.Constants.Limit.SessionSignatureFailuresBeforeEvent 'DiGi\.Node\.Constants\.Limit\.SessionSignatureFailuresBeforeEvent') failed session signatures of one machine\.

```csharp
public static readonly TimeSpan SessionFailureWindow;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.Constants.Duration.SettingRenewal'></a>

## Duration\.SettingRenewal Field

How long the server keeps the settings for everybody in memory before it reads them again \(24 §6\)\.

```csharp
public static readonly TimeSpan SettingRenewal;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.Constants.Duration.StartGrace'></a>

## Duration\.StartGrace Field

The time after a start of the server during which no lease and no interrupted job is ended, so an outage of the server ends nobody's job\.

```csharp
public static readonly TimeSpan StartGrace;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.Constants.Duration.SweepInterval'></a>

## Duration\.SweepInterval Field

The pause between two passes of the timer of the sweeps and timely events \(17 §7\.2, D26\)\.

```csharp
public static readonly TimeSpan SweepInterval;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.Constants.Duration.SweepStall'></a>

## Duration\.SweepStall Field

The time without a finished pass after which the operator is told that the timer stands \(17 §3\.6\)\.

```csharp
public static readonly TimeSpan SweepStall;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.Constants.Duration.UnusedKey'></a>

## Duration\.UnusedKey Field

The time after which an unused key is revoked\.

```csharp
public static readonly TimeSpan UnusedKey;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.Constants.Duration.WorkflowStuck'></a>

## Duration\.WorkflowStuck Field

How long no job of a workflow can run or start before its owner is told that it is stuck \(17 §3\.5\)\.

```csharp
public static readonly TimeSpan WorkflowStuck;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.Constants.Estimate'></a>

## Estimate Class

The fixed values of the estimate of a run \(25 §3\.2, D127\)\.

```csharp
public static class Estimate
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Estimate
### Fields

<a name='DiGi.Node.Constants.Estimate.DisagreementRatio'></a>

## Estimate\.DisagreementRatio Field

Claims with different granted threads disagree when the median work per unit of one group is this many times that of another; the range then covers both\.

```csharp
public const double DisagreementRatio = 1.25;
```

#### Field Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.Node.Constants.Estimate.LongStepSeconds'></a>

## Estimate\.LongStepSeconds Field

The step a bound of an hour or more is rounded to, in seconds\.

```csharp
public const int LongStepSeconds = 600;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.Estimate.MeasureCountMax'></a>

## Estimate\.MeasureCountMax Field

The most finished jobs an estimate is made from, the newest\.

```csharp
public const int MeasureCountMax = 200;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.Estimate.MeasureCountMin'></a>

## Estimate\.MeasureCountMin Field

The fewest finished jobs an estimate is made from\.

```csharp
public const int MeasureCountMin = 3;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.Estimate.ShortStepSeconds'></a>

## Estimate\.ShortStepSeconds Field

The step a bound under an hour is rounded to, in seconds\.

```csharp
public const int ShortStepSeconds = 300;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.FileName'></a>

## FileName Class

The names of the files with a fixed meaning in a package\.

```csharp
public static class FileName
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → FileName
### Fields

<a name='DiGi.Node.Constants.FileName.Manifest'></a>

## FileName\.Manifest Field

The manifest of a package\.

```csharp
public const string Manifest = "manifest.json";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.HeaderName'></a>

## HeaderName Class

The names of the headers of the node protocol\.

```csharp
public static class HeaderName
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → HeaderName
### Fields

<a name='DiGi.Node.Constants.HeaderName.IpCountry'></a>

## HeaderName\.IpCountry Field

The two\-letter country code Cloudflare attaches to a request from its edge, the only country a request is ever given \(04 §2\.1 rule 2\)\. Information for the owner, never a security control\.

```csharp
public const string IpCountry = "CF-IPCountry";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.HeaderName.Subject'></a>

## HeaderName\.Subject Field

Says who speaks for a session: the AI Assistant of the site adds it to every call it makes \(19 §7\)\. It can only lower what a request may do, so forging it gains nothing\.

```csharp
public const string Subject = "X-DiGi-Subject";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.HeaderName.SubjectAssistant'></a>

## HeaderName\.SubjectAssistant Field

The value of [Subject](DiGi.Node.Constants.md#DiGi.Node.Constants.HeaderName.Subject 'DiGi\.Node\.Constants\.HeaderName\.Subject') for the AI Assistant\.

```csharp
public const string SubjectAssistant = "Assistant";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.HeaderName.Version'></a>

## HeaderName\.Version Field

The version of the tray application, on every request of a machine\.

```csharp
public const string Version = "X-DiGi-Node-Version";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.Limit'></a>

## Limit Class

The fixed limits of the node protocol, shared by the server and the tray\. A limit that can be changed is a setting, not listed here\.

```csharp
public static class Limit
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Limit
### Fields

<a name='DiGi.Node.Constants.Limit.AiActiveJobs'></a>

## Limit\.AiActiveJobs Field

The most jobs and workflows of one AI subject queued or running, unless the user changed it \(19 §4\)\.

```csharp
public const int AiActiveJobs = 5;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.Limit.AiJobsPerHour'></a>

## Limit\.AiJobsPerHour Field

The most jobs and workflows one AI subject creates in an hour, unless the user changed it \(19 §4\)\.

```csharp
public const int AiJobsPerHour = 20;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.Limit.AiReasonLength'></a>

## Limit\.AiReasonLength Field

The most characters of a model's reason that are kept \(19 §5\)\.

```csharp
public const int AiReasonLength = 300;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.Limit.AiRules'></a>

## Limit\.AiRules Field

The most rules of one AI subject \(19 §4\)\.

```csharp
public const int AiRules = 50;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.Limit.AiRunningWorkflows'></a>

## Limit\.AiRunningWorkflows Field

The most workflows of one AI subject running, unless the user changed it \(19 §4, D115\)\.

```csharp
public const int AiRunningWorkflows = 2;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.Limit.AiSettingsBytes'></a>

## Limit\.AiSettingsBytes Field

The largest stored permissions of one AI subject, in bytes \(19 §7\)\.

```csharp
public const int AiSettingsBytes = 32768;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.Limit.AiWaitingRequests'></a>

## Limit\.AiWaitingRequests Field

The most requests of AI models of one account that wait for an answer \(19 §4\)\.

```csharp
public const int AiWaitingRequests = 20;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.Limit.ArtifactContentBytes'></a>

## Limit\.ArtifactContentBytes Field

The largest size of the uncompressed content of an artifact in bytes: 1 GiB \(18 §4\.1\)\.

```csharp
public const long ArtifactContentBytes = 1073741824;
```

#### Field Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Node.Constants.Limit.ArtifactElements'></a>

## Limit\.ArtifactElements Field

The largest number of elements of an artifact of objects \(18 §4\.1\)\.

```csharp
public const int ArtifactElements = 1000000;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.Limit.ArtifactFileNameLength'></a>

## Limit\.ArtifactFileNameLength Field

The largest number of characters of the file name of an artifact \(18 §4\.1\)\.

```csharp
public const int ArtifactFileNameLength = 255;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.Limit.ArtifactPartBytes'></a>

## Limit\.ArtifactPartBytes Field

The largest size of one part of an upload, compressed: 64 MiB, below what the proxy lets through \(18 §4\.2\)\.

```csharp
public const int ArtifactPartBytes = 67108864;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.Limit.ArtifactParts'></a>

## Limit\.ArtifactParts Field

The largest number of parts of one upload\. The parts of a slow link are small, but each costs a file\.

```csharp
public const int ArtifactParts = 1000;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.Limit.ArtifactStoredBytes'></a>

## Limit\.ArtifactStoredBytes Field

The largest size of an artifact as it is stored, compressed: 256 MiB \(18 §4\.1\)\.

```csharp
public const long ArtifactStoredBytes = 268435456;
```

#### Field Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Node.Constants.Limit.ArtifactTokenBytes'></a>

## Limit\.ArtifactTokenBytes Field

The largest size of a single text or number inside an artifact of objects in bytes: 64 MiB\. It bounds the memory the check of an upload takes\.

```csharp
public const int ArtifactTokenBytes = 67108864;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.Limit.ArtifactUploadBytes'></a>

## Limit\.ArtifactUploadBytes Field

What the unfinished uploads of an account may take together, compressed: 2 GiB \(18 §4\.2\)\.

```csharp
public const long ArtifactUploadBytes = 2147483648;
```

#### Field Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Node.Constants.Limit.ArtifactUploads'></a>

## Limit\.ArtifactUploads Field

The number of unfinished uploads an account may have \(18 §4\.2\)\.

```csharp
public const int ArtifactUploads = 20;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.Limit.CheckpointJsonBytes'></a>

## Limit\.CheckpointJsonBytes Field

The largest size of a checkpoint JSON in bytes\.

```csharp
public const int CheckpointJsonBytes = 262144;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.Limit.DefaultTake'></a>

## Limit\.DefaultTake Field

The number of items a list answers when the caller does not say\.

```csharp
public const int DefaultTake = 50;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.Limit.ErrorMessageBytes'></a>

## Limit\.ErrorMessageBytes Field

The largest size of the message of a failed job in bytes\.

```csharp
public const int ErrorMessageBytes = 4096;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.Limit.GigabyteBytes'></a>

## Limit\.GigabyteBytes Field

The number of bytes the settings in GB count as one\.

```csharp
public const long GigabyteBytes = 1073741824;
```

#### Field Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Node.Constants.Limit.InputJsonBytes'></a>

## Limit\.InputJsonBytes Field

The largest size of the input JSON of a job in bytes\.

```csharp
public const int InputJsonBytes = 262144;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.Limit.JobLogLines'></a>

## Limit\.JobLogLines Field

The largest number of log lines kept for a job; the oldest are dropped\.

```csharp
public const int JobLogLines = 2000;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.Limit.LogLineLength'></a>

## Limit\.LogLineLength Field

The largest number of characters of one log line\.

```csharp
public const int LogLineLength = 500;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.Limit.MapLineCharacters'></a>

## Limit\.MapLineCharacters Field

The longest line of a map file, in characters\.

```csharp
public const int MapLineCharacters = 1024;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.Limit.MapRows'></a>

## Limit\.MapRows Field

The largest number of rows the map files of one workflow have together \(25 §5\.2\)\.

```csharp
public const int MapRows = 1000000;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.Limit.MapTiles'></a>

## Limit\.MapTiles Field

The largest number of finished tiles one answer of the map route holds\.

```csharp
public const int MapTiles = 200;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.Limit.MapValues'></a>

## Limit\.MapValues Field

The largest number of values a map declares \(25 §5\.2\)\.

```csharp
public const int MapValues = 10;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.Limit.MaxTake'></a>

## Limit\.MaxTake Field

The largest number of items a list answers\.

```csharp
public const int MaxTake = 200;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.Limit.OwnerClearableDisputes'></a>

## Limit\.OwnerClearableDisputes Field

The number of dispute marks within [DisputeWindow](DiGi.Node.Constants.md#DiGi.Node.Constants.Duration.DisputeWindow 'DiGi\.Node\.Constants\.Duration\.DisputeWindow') that an owner of a machine may clear; a later mark only the operator can clear \(07 §6\)\.

```csharp
public const int OwnerClearableDisputes = 2;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.Limit.PairingApprovalsPerAccountPerHour'></a>

## Limit\.PairingApprovalsPerAccountPerHour Field

The number of failed pairing approvals of one account in an hour, after which the account is locked out of approvals for an hour with a Security event \(04 §8\)\.

```csharp
public const int PairingApprovalsPerAccountPerHour = 10;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.Limit.PairingCodeFailures'></a>

## Limit\.PairingCodeFailures Field

The number of failed lookups or approvals of one pairing code, after which the code is invalid \(04 §8\)\.

```csharp
public const int PairingCodeFailures = 5;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.Limit.PairingStartsAllAddressesPerHour'></a>

## Limit\.PairingStartsAllAddressesPerHour Field

The number of pairings all addresses together may start in an hour\. Beyond it the answer is 429 and an operator alarm is raised \(04 §8\); set in DiGi\-Organization/DiGi\.Node\#6\.

```csharp
public const int PairingStartsAllAddressesPerHour = 100;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.Limit.PairingStartsPerAddressPerHour'></a>

## Limit\.PairingStartsPerAddressPerHour Field

The number of pairings one address may start in an hour, counted on `Query.ClientAddress` \(04 §8, D133\)\.

```csharp
public const int PairingStartsPerAddressPerHour = 10;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.Limit.ProgressLogLines'></a>

## Limit\.ProgressLogLines Field

The largest number of log lines in one progress message\.

```csharp
public const int ProgressLogLines = 20;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.Limit.ResultJsonBytes'></a>

## Limit\.ResultJsonBytes Field

The largest size of the result JSON of a job in bytes\.

```csharp
public const int ResultJsonBytes = 1048576;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.Limit.SessionChallengesPerAddressPerMinute'></a>

## Limit\.SessionChallengesPerAddressPerMinute Field

The number of session challenges one address may ask for in a minute, counted on `Query.ClientAddress` \(04 §8, D133\)\.

```csharp
public const int SessionChallengesPerAddressPerMinute = 30;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.Limit.SessionSignatureFailuresBeforeEvent'></a>

## Limit\.SessionSignatureFailuresBeforeEvent Field

The number of failed session signatures of one machine within [SessionFailureWindow](DiGi.Node.Constants.md#DiGi.Node.Constants.Duration.SessionFailureWindow 'DiGi\.Node\.Constants\.Duration\.SessionFailureWindow'), after which an event is raised for its owners \(04 §2\.5\)\. The machine itself is never locked out\.

```csharp
public const int SessionSignatureFailuresBeforeEvent = 10;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.Limit.SessionTokensPerNodePerHour'></a>

## Limit\.SessionTokensPerNodePerHour Field

The number of sessions one machine may open in an hour \(04 §8\)\.

```csharp
public const int SessionTokensPerNodePerHour = 60;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.Limit.SessionTokensPerNodePerMinute'></a>

## Limit\.SessionTokensPerNodePerMinute Field

The number of sessions one machine may open in a minute \(04 §8\)\.

```csharp
public const int SessionTokensPerNodePerMinute = 10;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.Limit.SetupNameLength'></a>

## Limit\.SetupNameLength Field

The longest name of a saved setup, in characters\.

```csharp
public const int SetupNameLength = 60;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.Limit.SystemPackageBytes'></a>

## Limit\.SystemPackageBytes Field

The largest size of a system package in bytes\.

```csharp
public const int SystemPackageBytes = 52428800;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.Limit.SystemWallClockMinutes'></a>

## Limit\.SystemWallClockMinutes Field

The longest wall\-clock limit a system package may declare, in minutes: 12 hours \(04 §8\)\.

```csharp
public const int SystemWallClockMinutes = 720;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.Limit.UserWallClockMinutes'></a>

## Limit\.UserWallClockMinutes Field

The longest wall\-clock limit a user package may declare, in minutes: 1 hour \(04 §8\)\.

```csharp
public const int UserWallClockMinutes = 60;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Constants.MapColumn'></a>

## MapColumn Class

The columns every map file starts with, before the declared values \(25 §5\.2\)\.

```csharp
public static class MapColumn
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → MapColumn
### Fields

<a name='DiGi.Node.Constants.MapColumn.CountyId'></a>

## MapColumn\.CountyId Field

The id of the county part\.

```csharp
public const string CountyId = "countyId";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.MapColumn.Reference'></a>

## MapColumn\.Reference Field

The reference of the building, unique only within its county part\.

```csharp
public const string Reference = "reference";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.MediaType'></a>

## MediaType Class

The media types the protocol itself names\.

```csharp
public static class MediaType
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → MediaType
### Fields

<a name='DiGi.Node.Constants.MediaType.Csv'></a>

## MediaType\.Csv Field

The type of a map file \(25 §5\.2\)\.

```csharp
public const string Csv = "text/csv";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.NodeErrorCode'></a>

## NodeErrorCode Class

The stable codes of the failed answers of the DiGi Node web API\. A code is part of the wire contract: it is added and never renamed\.

```csharp
public static class NodeErrorCode
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeErrorCode
### Fields

<a name='DiGi.Node.Constants.NodeErrorCode.AiDenied'></a>

## NodeErrorCode\.AiDenied Field

The AI permissions of the account deny this \(403, 19 §2\)\.

```csharp
public const string AiDenied = "AiDenied";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.NodeErrorCode.AiPaused'></a>

## NodeErrorCode\.AiPaused Field

All AI models of the account are paused \(403, 19 §3\)\.

```csharp
public const string AiPaused = "AiPaused";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.NodeErrorCode.ArtifactsUnavailable'></a>

## NodeErrorCode\.ArtifactsUnavailable Field

The folder of the artifacts is not configured or cannot be read or written \(503\)\.

```csharp
public const string ArtifactsUnavailable = "ArtifactsUnavailable";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.NodeErrorCode.AskUser'></a>

## NodeErrorCode\.AskUser Field

A token may not cancel this without asking; the user was told and can cancel it \(403, 19 §5\)\.

```csharp
public const string AskUser = "AskUser";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.NodeErrorCode.AuthorizationPending'></a>

## NodeErrorCode\.AuthorizationPending Field

The pairing was not approved yet \(400, the spelling of RFC 8628\)\.

```csharp
public const string AuthorizationPending = "authorization_pending";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.NodeErrorCode.Conflict'></a>

## NodeErrorCode\.Conflict Field

The state of the resource refuses the change \(409\)\.

```csharp
public const string Conflict = "Conflict";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable'></a>

## NodeErrorCode\.DatabaseUnavailable Field

The database of the service does not answer, or is not configured \(503\)\.

```csharp
public const string DatabaseUnavailable = "DatabaseUnavailable";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.NodeErrorCode.ExpiredToken'></a>

## NodeErrorCode\.ExpiredToken Field

The pairing code is no longer valid \(400, the spelling of RFC 8628\)\.

```csharp
public const string ExpiredToken = "expired_token";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.NodeErrorCode.FanOutLimitExceeded'></a>

## NodeErrorCode\.FanOutLimitExceeded Field

A step of the workflow would make more jobs than allowed \(400, 18 §5\.3\)\.

```csharp
public const string FanOutLimitExceeded = "FanOutLimitExceeded";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.NodeErrorCode.FileMissing'></a>

## NodeErrorCode\.FileMissing Field

The artifact is known, but its file is gone from the server \(410, 05 §1\.3\)\.

```csharp
public const string FileMissing = "FileMissing";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.NodeErrorCode.InvalidRequest'></a>

## NodeErrorCode\.InvalidRequest Field

The request body is structurally wrong: a missing or unreadable field \(400\)\.

```csharp
public const string InvalidRequest = "InvalidRequest";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.NodeErrorCode.InvalidSignature'></a>

## NodeErrorCode\.InvalidSignature Field

A signature, a challenge or a credential did not prove what it had to \(401\)\.

```csharp
public const string InvalidSignature = "InvalidSignature";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.NodeErrorCode.NodeOwnerDeleted'></a>

## NodeErrorCode\.NodeOwnerDeleted Field

The account that owns the machine no longer exists \(401\)\.

```csharp
public const string NodeOwnerDeleted = "NodeOwnerDeleted";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.NodeErrorCode.NodeServiceDisabled'></a>

## NodeErrorCode\.NodeServiceDisabled Field

The node features are switched off, by the kill switch or by a stop of everything \(503\)\.

```csharp
public const string NodeServiceDisabled = "NodeServiceDisabled";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.NodeErrorCode.NotForModels'></a>

## NodeErrorCode\.NotForModels Field

The action is not open to an AI model \(403\)\.

```csharp
public const string NotForModels = "NotForModels";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.NodeErrorCode.NotFound'></a>

## NodeErrorCode\.NotFound Field

The resource does not exist or is not the caller's \(404\)\.

```csharp
public const string NotFound = "NotFound";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.NodeErrorCode.OutputLimitExceeded'></a>

## NodeErrorCode\.OutputLimitExceeded Field

The outputs of the job are larger than its package says \(409, 18 §3\.2\)\. The job ends with the same reason\.

```csharp
public const string OutputLimitExceeded = "OutputLimitExceeded";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.NodeErrorCode.PackageDisabled'></a>

## NodeErrorCode\.PackageDisabled Field

The package version of the job is disabled \(409\)\.

```csharp
public const string PackageDisabled = "PackageDisabled";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.NodeErrorCode.PayloadTooLarge'></a>

## NodeErrorCode\.PayloadTooLarge Field

The body is over its limit \(413\)\.

```csharp
public const string PayloadTooLarge = "PayloadTooLarge";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.NodeErrorCode.QuotaExceeded'></a>

## NodeErrorCode\.QuotaExceeded Field

The upload does not fit into the stored files the account may have \(409, 18 §4\.3\)\. A job ends with the same reason\.

```csharp
public const string QuotaExceeded = "QuotaExceeded";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.NodeErrorCode.RateLimited'></a>

## NodeErrorCode\.RateLimited Field

A limit of 04 §8 was reached \(429\); the answer carries `Retry-After`\.

```csharp
public const string RateLimited = "RateLimited";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.NodeErrorCode.ReleaseUnreadable'></a>

## NodeErrorCode\.ReleaseUnreadable Field

The description of the current release is present but cannot be read \(503\)\.

```csharp
public const string ReleaseUnreadable = "ReleaseUnreadable";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.NodeErrorCode.SessionNotFresh'></a>

## NodeErrorCode\.SessionNotFresh Field

The action needs a sign\-in with a password within the last hour \(403\)\.

```csharp
public const string SessionNotFresh = "SessionNotFresh";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.NodeErrorCode.SetupDiffers'></a>

## NodeErrorCode\.SetupDiffers Field

A saved setup differs from the last time it ran, so nothing was started \(409, 25 §6\)\.

```csharp
public const string SetupDiffers = "SetupDiffers";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.NodeErrorCode.SlowDown'></a>

## NodeErrorCode\.SlowDown Field

The pairing token is polled too often \(400, the spelling of RFC 8628\)\.

```csharp
public const string SlowDown = "slow_down";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.NodeErrorCode.StorageFull'></a>

## NodeErrorCode\.StorageFull Field

The server is short of space for artifacts \(503, 18 §4\.6\)\. An output of a job carries `Retry-After` and stays on the machine until then\.

```csharp
public const string StorageFull = "StorageFull";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.NodeErrorCode.UpdateRequired'></a>

## NodeErrorCode\.UpdateRequired Field

The tray is below the minimum version \(426\)\.

```csharp
public const string UpdateRequired = "UpdateRequired";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.ReleaseFileName'></a>

## ReleaseFileName Class

The names of the files of a release, as the release script writes them and `node/releases/{fileName}` serves them\.

```csharp
public static class ReleaseFileName
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → ReleaseFileName
### Fields

<a name='DiGi.Node.Constants.ReleaseFileName.Index'></a>

## ReleaseFileName\.Index Field

The signed index of the newest release, a [NodeSignedContent](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSignedContent 'DiGi\.Node\.Classes\.NodeSignedContent') with a [NodeReleaseIndex](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeReleaseIndex 'DiGi\.Node\.Classes\.NodeReleaseIndex')\. The tray looks for updates in it\.

```csharp
public const string Index = "release-index.json";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.ReleaseFileName.Setup'></a>

## ReleaseFileName\.Setup Field

The installer of the newest release\. The name stays the same for every version, because the download page links to it\.

```csharp
public const string Setup = "DiGi.Node-win-Setup.exe";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.ServerStep'></a>

## ServerStep Class

The names of the steps that the server itself runs \(18 §7\)\. They are part of a server release and no packages\.

```csharp
public static class ServerStep
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → ServerStep
### Fields

<a name='DiGi.Node.Constants.ServerStep.GISBuildingTiles'></a>

## ServerStep\.GISBuildingTiles Field

Reads the buildings of county parts with everything that can shade them, one artifact for each tile \(18 §7\)\.

```csharp
public const string GISBuildingTiles = "server.gis.buildingtiles";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.ServerStep.GISEPW'></a>

## ServerStep\.GISEPW Field

Reads the weather file of the station that the buildings of county parts belong to \(18 §7\)\.

```csharp
public const string GISEPW = "server.gis.epw";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.ServerStep.GISStoreSolarRadiation'></a>

## ServerStep\.GISStoreSolarRadiation Field

Checks solar results against the server's own solve and writes them to the shared table for an account that may \(18 §7, D38\)\.

```csharp
public const string GISStoreSolarRadiation = "server.gis.storesolarradiation";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.ServerStep.Prefix'></a>

## ServerStep\.Prefix Field

How the name of every server step begins\. No package may use it\.

```csharp
public const string Prefix = "server.";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.ServerStep.Result'></a>

## ServerStep\.Result Field

Marks what it is given as the result of the workflow\.

```csharp
public const string Result = "server.result";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.ServerStep.ResultOverview'></a>

## ServerStep\.ResultOverview Field

The comparison of stored results with what they would be calculated from today \(25 §4\.3\)\. No step of a workflow: it waits in the queue of the server steps\.

```csharp
public const string ResultOverview = "server.results.overview";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.ServerStep.Upload'></a>

## ServerStep\.Upload Field

Turns what a user uploads into an artifact\. It is no step of a workflow: a workflow takes the artifact through a parameter\.

```csharp
public const string Upload = "server.upload";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.SignaturePurpose'></a>

## SignaturePurpose Class

The first line of each text a machine or a release key signs, so a signature made for one purpose cannot be used for another\.

```csharp
public static class SignaturePurpose
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → SignaturePurpose
### Fields

<a name='DiGi.Node.Constants.SignaturePurpose.Consent'></a>

## SignaturePurpose\.Consent Field

Replacing the consent given at the machine\.

```csharp
public const string Consent = "digi-node-consent";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.SignaturePurpose.KeyList'></a>

## SignaturePurpose\.KeyList Field

The list of server keys, signed with a release key\.

```csharp
public const string KeyList = "digi-node-keys";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.SignaturePurpose.KeyRotation'></a>

## SignaturePurpose\.KeyRotation Field

Rotating the key\.

```csharp
public const string KeyRotation = "digi-node-rotate";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.SignaturePurpose.Pairing'></a>

## SignaturePurpose\.Pairing Field

Proving the key of a pairing request\.

```csharp
public const string Pairing = "digi-node-pairing";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.SignaturePurpose.Release'></a>

## SignaturePurpose\.Release Field

The index of a release, signed with a release key\.

```csharp
public const string Release = "digi-node-release";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.SignaturePurpose.Removal'></a>

## SignaturePurpose\.Removal Field

Removing the machine\.

```csharp
public const string Removal = "digi-node-remove";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.SignaturePurpose.Session'></a>

## SignaturePurpose\.Session Field

Asking for a session\.

```csharp
public const string Session = "digi-node-session";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.SignaturePurpose.Workflow'></a>

## SignaturePurpose\.Workflow Field

The definition of a system workflow, signed with a release key\.

```csharp
public const string Workflow = "digi-node-workflow";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.TokenPrefix'></a>

## TokenPrefix Class

The first characters of the tokens of DiGi Node\.

```csharp
public static class TokenPrefix
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → TokenPrefix
### Fields

<a name='DiGi.Node.Constants.TokenPrefix.Job'></a>

## TokenPrefix\.Job Field

A token of one job, also used for a delivery\.

```csharp
public const string Job = "digi_job_";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.TokenPrefix.Session'></a>

## TokenPrefix\.Session Field

A session token of a machine\.

```csharp
public const string Session = "digi_node_";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')