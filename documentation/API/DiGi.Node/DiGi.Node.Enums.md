#### [DiGi\.Node](DiGi.Node.Overview.md 'DiGi\.Node\.Overview')

## DiGi\.Node\.Enums Namespace
### Enums

<a name='DiGi.Node.Enums.NodeAccessRole'></a>

## NodeAccessRole Enum

The role of an account on a machine\. Values are added, never renumbered\.

```csharp
public enum NodeAccessRole
```
### Fields

<a name='DiGi.Node.Enums.NodeAccessRole.Undefined'></a>

`Undefined` 0

No role; grants nothing\.

<a name='DiGi.Node.Enums.NodeAccessRole.Owner'></a>

`Owner` 1

One of the equal owners of the machine\.

<a name='DiGi.Node.Enums.NodeAccessRole.Member'></a>

`Member` 2

An invited account that may run its own jobs on the machine\.

<a name='DiGi.Node.Enums.NodeArtifactKind'></a>

## NodeArtifactKind Enum

What an artifact holds\. It is a part of the id of the artifact\. Values are added, never renumbered\.

```csharp
public enum NodeArtifactKind
```
### Fields

<a name='DiGi.Node.Enums.NodeArtifactKind.Undefined'></a>

`Undefined` 0

Not declared; refused\.

<a name='DiGi.Node.Enums.NodeArtifactKind.Object'></a>

`Object` 1

A JSON array of DiGi objects\.

<a name='DiGi.Node.Enums.NodeArtifactKind.File'></a>

`File` 2

Any bytes, with a media type and a file name\.

<a name='DiGi.Node.Enums.NodeArtifactRole'></a>

## NodeArtifactRole Enum

What an artifact is to the account that holds a reference to it\. It decides how long the reference is kept\. Values are added, never renumbered\.

```csharp
public enum NodeArtifactRole
```
### Fields

<a name='DiGi.Node.Enums.NodeArtifactRole.Undefined'></a>

`Undefined` 0

Never stored\.

<a name='DiGi.Node.Enums.NodeArtifactRole.Input'></a>

`Input` 1

Uploaded by the account\.

<a name='DiGi.Node.Enums.NodeArtifactRole.Intermediate'></a>

`Intermediate` 2

Made by a step for another step\.

<a name='DiGi.Node.Enums.NodeArtifactRole.Output'></a>

`Output` 3

A result of the workflow\.

<a name='DiGi.Node.Enums.NodeBusyReason'></a>

## NodeBusyReason Enum

Why a node in the state [Busy](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeState.Busy 'DiGi\.Node\.Enums\.NodeState\.Busy') claims nothing\. Values are added, never renumbered\.

```csharp
public enum NodeBusyReason
```
### Fields

<a name='DiGi.Node.Enums.NodeBusyReason.Undefined'></a>

`Undefined` 0

The node is not busy, or gave no reason\.

<a name='DiGi.Node.Enums.NodeBusyReason.BudgetFull'></a>

`BudgetFull` 1

The reservations or the job limit leave no room for any job\.

<a name='DiGi.Node.Enums.NodeBusyReason.OtherWindowsUser'></a>

`OtherWindowsUser` 2

Another Windows profile on the same PC runs jobs or is due its turn\.

<a name='DiGi.Node.Enums.NodeBusyReason.LowMemory'></a>

`LowMemory` 3

The available memory is below the limit set in the tray\.

<a name='DiGi.Node.Enums.NodeBusyReason.UserActive'></a>

`UserActive` 4

The node works only when idle, and somebody uses the PC\.

<a name='DiGi.Node.Enums.NodeBusyReason.OnBattery'></a>

`OnBattery` 5

The PC is on battery, and running on battery is switched off\.

<a name='DiGi.Node.Enums.NodeEventActor'></a>

## NodeEventActor Enum

Who caused an event\. Values are added, never renumbered\.

```csharp
public enum NodeEventActor
```
### Fields

<a name='DiGi.Node.Enums.NodeEventActor.Undefined'></a>

`Undefined` 0

Not known\.

<a name='DiGi.Node.Enums.NodeEventActor.User'></a>

`User` 1

The user on a page\.

<a name='DiGi.Node.Enums.NodeEventActor.Assistant'></a>

`Assistant` 2

The AI Assistant, after the user's confirmation\.

<a name='DiGi.Node.Enums.NodeEventActor.AccessToken'></a>

`AccessToken` 3

A personal access token\.

<a name='DiGi.Node.Enums.NodeEventActor.NodeOwner'></a>

`NodeOwner` 4

An owner of the machine\.

<a name='DiGi.Node.Enums.NodeEventActor.Member'></a>

`Member` 5

An invited account\.

<a name='DiGi.Node.Enums.NodeEventActor.Node'></a>

`Node` 6

The machine itself\.

<a name='DiGi.Node.Enums.NodeEventActor.System'></a>

`System` 7

The server\.

<a name='DiGi.Node.Enums.NodeEventActor.Operator'></a>

`Operator` 8

The operator of the service\.

<a name='DiGi.Node.Enums.NodeEventCategory'></a>

## NodeEventCategory Enum

The group an event belongs to in the feed and in the notification preferences\. Values are added, never renumbered\.

```csharp
public enum NodeEventCategory
```
### Fields

<a name='DiGi.Node.Enums.NodeEventCategory.Undefined'></a>

`Undefined` 0

No category\.

<a name='DiGi.Node.Enums.NodeEventCategory.Security'></a>

`Security` 1

Events about the safety of the account or a machine; they cannot be muted\.

<a name='DiGi.Node.Enums.NodeEventCategory.Decisions'></a>

`Decisions` 2

Events that need the user to act\.

<a name='DiGi.Node.Enums.NodeEventCategory.Jobs'></a>

`Jobs` 3

A job or a workflow finished, failed, expired or is stuck\.

<a name='DiGi.Node.Enums.NodeEventCategory.Interruptions'></a>

`Interruptions` 4

A job was interrupted, resumed or moved\.

<a name='DiGi.Node.Enums.NodeEventCategory.Machines'></a>

`Machines` 5

A machine went offline or needs an update\.

<a name='DiGi.Node.Enums.NodeEventCategory.Sharing'></a>

`Sharing` 6

Events about shared machines\.

<a name='DiGi.Node.Enums.NodeEventCategory.Info'></a>

`Info` 7

Events that only inform\.

<a name='DiGi.Node.Enums.NodeEventCategory.Operator'></a>

`Operator` 8

Alarms of the service, for the operator only\.

<a name='DiGi.Node.Enums.NodeEventSeverity'></a>

## NodeEventSeverity Enum

How loudly an event is told\. A higher value is louder\. Values are added, never renumbered\.

```csharp
public enum NodeEventSeverity
```
### Fields

<a name='DiGi.Node.Enums.NodeEventSeverity.Undefined'></a>

`Undefined` 0

No severity\.

<a name='DiGi.Node.Enums.NodeEventSeverity.Info'></a>

`Info` 1

Shown in the feed only\.

<a name='DiGi.Node.Enums.NodeEventSeverity.Notice'></a>

`Notice` 2

Also sent to the tray and by e\-mail when chosen\.

<a name='DiGi.Node.Enums.NodeEventSeverity.Warning'></a>

`Warning` 3

Raises the bell and the tray\.

<a name='DiGi.Node.Enums.NodeEventSeverity.Decision'></a>

`Decision` 4

The user must act\.

<a name='DiGi.Node.Enums.NodeEventSeverity.Security'></a>

`Security` 5

Stays in the bell until read and cannot be muted\.

<a name='DiGi.Node.Enums.NodeEventType'></a>

## NodeEventType Enum

What happened, as recorded in `node.event` and told to a user\. Values are added, never renumbered\.

```csharp
public enum NodeEventType
```
### Fields

<a name='DiGi.Node.Enums.NodeEventType.Undefined'></a>

`Undefined` 0

No type\.

<a name='DiGi.Node.Enums.NodeEventType.NodePaired'></a>

`NodePaired` 1

A machine was added to an account\.

<a name='DiGi.Node.Enums.NodeEventType.NodeRemoved'></a>

`NodeRemoved` 2

A machine was removed\.

<a name='DiGi.Node.Enums.NodeEventType.JobCreated'></a>

`JobCreated` 3

A job was created\.

<a name='DiGi.Node.Enums.NodeEventType.JobStarted'></a>

`JobStarted` 4

A job started on a machine\.

<a name='DiGi.Node.Enums.NodeEventType.JobInterrupted'></a>

`JobInterrupted` 5

A job waits for its machine to come back\.

<a name='DiGi.Node.Enums.NodeEventType.JobResumed'></a>

`JobResumed` 6

A job resumed on the same machine\.

<a name='DiGi.Node.Enums.NodeEventType.JobMoved'></a>

`JobMoved` 7

A job continued on another machine\.

<a name='DiGi.Node.Enums.NodeEventType.JobHandedBack'></a>

`JobHandedBack` 8

A job was given back to the queue by its machine\.

<a name='DiGi.Node.Enums.NodeEventType.JobSucceeded'></a>

`JobSucceeded` 9

A job finished\.

<a name='DiGi.Node.Enums.NodeEventType.JobFailed'></a>

`JobFailed` 10

A job failed\.

<a name='DiGi.Node.Enums.NodeEventType.JobCanceled'></a>

`JobCanceled` 11

A job was cancelled\.

<a name='DiGi.Node.Enums.NodeEventType.JobExpired'></a>

`JobExpired` 12

A job ran out of time\.

<a name='DiGi.Node.Enums.NodeEventType.JobFinishedLate'></a>

`JobFinishedLate` 13

The result of an expired job arrived in time to be kept\.

<a name='DiGi.Node.Enums.NodeEventType.JobResultUnused'></a>

`JobResultUnused` 14

A result arrived after the job had ended another way\.

<a name='DiGi.Node.Enums.NodeEventType.JobDeletionUpcoming'></a>

`JobDeletionUpcoming` 15

The results and log of a job are about to be deleted\.

<a name='DiGi.Node.Enums.NodeEventType.SettingChanged'></a>

`SettingChanged` 16

The operator changed a limit of the account\.

<a name='DiGi.Node.Enums.NodeEventType.RetentionShortened'></a>

`RetentionShortened` 17

Data is kept for a shorter time from a later date on\.

<a name='DiGi.Node.Enums.NodeEventType.NodeReplaced'></a>

`NodeReplaced` 18

A new machine took the place of an old one, with its name, history and grants\.

<a name='DiGi.Node.Enums.NodeEventType.PairingFromNewCountry'></a>

`PairingFromNewCountry` 19

A pairing was approved for the account from a country not seen before\.

<a name='DiGi.Node.Enums.NodeEventType.NodeRenamed'></a>

`NodeRenamed` 20

A machine was renamed in its tray\.

<a name='DiGi.Node.Enums.NodeEventType.NodeOfflineWithJob'></a>

`NodeOfflineWithJob` 21

A machine went offline while it held a job\.

<a name='DiGi.Node.Enums.NodeEventType.NodeOffline'></a>

`NodeOffline` 22

A machine has been offline for more than a day\.

<a name='DiGi.Node.Enums.NodeEventType.NodeReturned'></a>

`NodeReturned` 23

A machine came back after more than a day offline\.

<a name='DiGi.Node.Enums.NodeEventType.NodeUnusedSoon'></a>

`NodeUnusedSoon` 24

A machine has been unused and will be disconnected in seven days\.

<a name='DiGi.Node.Enums.NodeEventType.NodeUnused'></a>

`NodeUnused` 25

A machine was disconnected because it was unused\.

<a name='DiGi.Node.Enums.NodeEventType.NodeKeyDowngraded'></a>

`NodeKeyDowngraded` 26

The key of a machine moved from the TPM to software storage at a rotation\.

<a name='DiGi.Node.Enums.NodeEventType.NodeSessionFailures'></a>

`NodeSessionFailures` 27

Sessions of a machine failed repeatedly on a wrong signature\.

<a name='DiGi.Node.Enums.NodeEventType.NodeKeyRenewed'></a>

`NodeKeyRenewed` 28

The key of a machine was renewed\.

<a name='DiGi.Node.Enums.NodeEventType.NodeUpdateAvailable'></a>

`NodeUpdateAvailable` 29

An update is available for a machine\.

<a name='DiGi.Node.Enums.NodeEventType.NodeUpdateRequired'></a>

`NodeUpdateRequired` 30

A machine must be updated before it takes jobs\.

<a name='DiGi.Node.Enums.NodeEventType.NodeUpdated'></a>

`NodeUpdated` 31

A machine was updated to a new version\.

<a name='DiGi.Node.Enums.NodeEventType.NodeSandboxFailed'></a>

`NodeSandboxFailed` 32

The sandbox check failed on a machine, so it takes no jobs\.

<a name='DiGi.Node.Enums.NodeEventType.NodeSpecificationChanged'></a>

`NodeSpecificationChanged` 33

The specification of a machine crossed a requirement of a recently used script\.

<a name='DiGi.Node.Enums.NodeEventType.NodeKeyListStale'></a>

`NodeKeyListStale` 34

A machine could not refresh the list of trusted keys\.

<a name='DiGi.Node.Enums.NodeEventType.JobCannotStart'></a>

`JobCannotStart` 35

No machine can start a queued job\.

<a name='DiGi.Node.Enums.NodeEventType.JobWaitingLong'></a>

`JobWaitingLong` 36

A job has waited for a machine for six days and ends tomorrow\.

<a name='DiGi.Node.Enums.NodeEventType.PairingLocked'></a>

`PairingLocked` 37

A pairing code was locked after repeated failures\.

<a name='DiGi.Node.Enums.NodeEventType.AccountDisconnected'></a>

`AccountDisconnected` 38

The operator disconnected every machine of the account\.

<a name='DiGi.Node.Enums.NodeEventType.OperatorAlarm'></a>

`OperatorAlarm` 39

Something is wrong with the service; told to the operator only\.

<a name='DiGi.Node.Enums.NodeEventType.WorkflowStarted'></a>

`WorkflowStarted` 40

A workflow was started\.

<a name='DiGi.Node.Enums.NodeEventType.WorkflowSucceeded'></a>

`WorkflowSucceeded` 41

A workflow finished; the elements that failed within its limit are counted\.

<a name='DiGi.Node.Enums.NodeEventType.WorkflowFailed'></a>

`WorkflowFailed` 42

A workflow failed\.

<a name='DiGi.Node.Enums.NodeEventType.WorkflowCanceled'></a>

`WorkflowCanceled` 43

A workflow was cancelled, not by its owner\.

<a name='DiGi.Node.Enums.NodeEventType.WorkflowStuck'></a>

`WorkflowStuck` 44

For ten minutes no job of a workflow has been on a machine, and no machine could start one\.

<a name='DiGi.Node.Enums.NodeEventType.NodeDisputeCleared'></a>

`NodeDisputeCleared` 45

An owner or the operator cleared the dispute mark of a machine; the actor of the event says which\.

<a name='DiGi.Node.Enums.NodeEventType.NodeResultsDisputed'></a>

`NodeResultsDisputed` 46

The server's own solve disagreed with the results of a machine, which is now marked as disputed \(D38\)\.

<a name='DiGi.Node.Enums.NodeEventType.ResultsKeptPrivate'></a>

`ResultsKeptPrivate` 47

The results of a workflow were not written to the shared table; they are kept as its private output \(D38, D102\)\.

<a name='DiGi.Node.Enums.NodeEventType.ApprovalRequested'></a>

`ApprovalRequested` 48

An AI model asks to run a job or a workflow and waits for the answer \(19 §5\)\.

<a name='DiGi.Node.Enums.NodeEventType.CancelRequested'></a>

`CancelRequested` 49

An access token wanted to cancel what it may not cancel without asking \(19 §5\)\.

<a name='DiGi.Node.Enums.NodeEventType.PermissionsLoosened'></a>

`PermissionsLoosened` 50

The permissions of an AI subject were loosened, or a rule that allows was added \(19 §6\)\.

<a name='DiGi.Node.Enums.NodeEventType.AccessTokenCreated'></a>

`AccessTokenCreated` 51

A personal access token with a node scope was created \(17 §3\.4\)\.

<a name='DiGi.Node.Enums.NodeFit'></a>

## NodeFit Enum

The verdict whether a machine can run a package\. Values are added, never renumbered\.

```csharp
public enum NodeFit
```
### Fields

<a name='DiGi.Node.Enums.NodeFit.Undefined'></a>

`Undefined` 0

No verdict\.

<a name='DiGi.Node.Enums.NodeFit.Fits'></a>

`Fits` 1

The machine meets the minimum and the recommendation\.

<a name='DiGi.Node.Enums.NodeFit.BelowRecommended'></a>

`BelowRecommended` 2

The machine meets the minimum, not the recommendation; the job may run\.

<a name='DiGi.Node.Enums.NodeFit.DoesNotFit'></a>

`DoesNotFit` 3

The machine is below a minimum; the claim never gives it the job\.

<a name='DiGi.Node.Enums.NodeJobCreator'></a>

## NodeJobCreator Enum

Who created a job\. Values are added, never renumbered\.

```csharp
public enum NodeJobCreator
```
### Fields

<a name='DiGi.Node.Enums.NodeJobCreator.Undefined'></a>

`Undefined` 0

Not known\.

<a name='DiGi.Node.Enums.NodeJobCreator.User'></a>

`User` 1

The user on a page\.

<a name='DiGi.Node.Enums.NodeJobCreator.Assistant'></a>

`Assistant` 2

The AI Assistant, confirmed by the user in the chat\.

<a name='DiGi.Node.Enums.NodeJobCreator.AccessToken'></a>

`AccessToken` 3

A personal access token of the scope `node.run`\.

<a name='DiGi.Node.Enums.NodeJobReason'></a>

## NodeJobReason Enum

Why a job was last interrupted, or why it ended\. Values are added, never renumbered\.

```csharp
public enum NodeJobReason
```
### Fields

<a name='DiGi.Node.Enums.NodeJobReason.Undefined'></a>

`Undefined` 0

No reason recorded\.

<a name='DiGi.Node.Enums.NodeJobReason.User'></a>

`User` 1

The user cancelled the job\.

<a name='DiGi.Node.Enums.NodeJobReason.NodeOwner'></a>

`NodeOwner` 2

An owner of the machine cancelled the job\.

<a name='DiGi.Node.Enums.NodeJobReason.AccessRevoked'></a>

`AccessRevoked` 3

The creator lost access to the machine\.

<a name='DiGi.Node.Enums.NodeJobReason.NodeDeleted'></a>

`NodeDeleted` 4

The machine was removed\.

<a name='DiGi.Node.Enums.NodeJobReason.LeaseExpired'></a>

`LeaseExpired` 5

The machine went silent until its lease ended\.

<a name='DiGi.Node.Enums.NodeJobReason.Shutdown'></a>

`Shutdown` 6

Windows was shut down\.

<a name='DiGi.Node.Enums.NodeJobReason.Sleep'></a>

`Sleep` 7

The PC went to sleep\.

<a name='DiGi.Node.Enums.NodeJobReason.NodeExit'></a>

`NodeExit` 8

The tray application was closed\.

<a name='DiGi.Node.Enums.NodeJobReason.Update'></a>

`Update` 9

The tray application was updated\.

<a name='DiGi.Node.Enums.NodeJobReason.CompletedElsewhere'></a>

`CompletedElsewhere` 10

Another machine finished the job\.

<a name='DiGi.Node.Enums.NodeJobReason.Timeout'></a>

`Timeout` 11

The job exceeded its wall\-clock limit\.

<a name='DiGi.Node.Enums.NodeJobReason.Crash'></a>

`Crash` 12

The worker process ended unexpectedly\.

<a name='DiGi.Node.Enums.NodeJobReason.PackageRejected'></a>

`PackageRejected` 13

The package failed a check, and nothing of it was loaded\.

<a name='DiGi.Node.Enums.NodeJobReason.LowMemory'></a>

`LowMemory` 14

The tray freed memory for the user's own work\.

<a name='DiGi.Node.Enums.NodeJobReason.UserActive'></a>

`UserActive` 15

A GPU job was interrupted because somebody uses the PC\.

<a name='DiGi.Node.Enums.NodeJobReason.HandedBack'></a>

`HandedBack` 16

The job was returned to the queue\.

<a name='DiGi.Node.Enums.NodeJobReason.ApprovalDenied'></a>

`ApprovalDenied` 17

The user denied the request of a model\.

<a name='DiGi.Node.Enums.NodeJobReason.ApprovalExpired'></a>

`ApprovalExpired` 18

Nobody answered the request of a model in time\.

<a name='DiGi.Node.Enums.NodeJobReason.AiPaused'></a>

`AiPaused` 19

The user paused AI requests\.

<a name='DiGi.Node.Enums.NodeJobReason.AccountDeleted'></a>

`AccountDeleted` 20

The account of the creator was deleted\.

<a name='DiGi.Node.Enums.NodeJobReason.PackageDisabled'></a>

`PackageDisabled` 21

The package was disabled while the job was queued\.

<a name='DiGi.Node.Enums.NodeJobReason.AtMachine'></a>

`AtMachine` 22

The person at the machine cancelled the job\.

<a name='DiGi.Node.Enums.NodeJobReason.GpuUnavailable'></a>

`GpuUnavailable` 23

The required GPU could not be used\.

<a name='DiGi.Node.Enums.NodeJobReason.OutputMismatch'></a>

`OutputMismatch` 24

The outputs do not match the manifest\.

<a name='DiGi.Node.Enums.NodeJobReason.OutputLimitExceeded'></a>

`OutputLimitExceeded` 25

The outputs exceed the limit of the manifest\.

<a name='DiGi.Node.Enums.NodeJobReason.QuotaExceeded'></a>

`QuotaExceeded` 26

The storage quota of the account is used up\.

<a name='DiGi.Node.Enums.NodeJobReason.StoppedByOperator'></a>

`StoppedByOperator` 27

The operator stopped the job\.

<a name='DiGi.Node.Enums.NodeJobReason.OnBattery'></a>

`OnBattery` 28

The battery fell to the limit set in the tray\.

<a name='DiGi.Node.Enums.NodeJobReason.NeverStarted'></a>

`NeverStarted` 29

The job waited too long for a machine\.

<a name='DiGi.Node.Enums.NodeJobReason.MemoryLimit'></a>

`MemoryLimit` 30

The job needed more than its own memory limit\.

<a name='DiGi.Node.Enums.NodeJobReason.FanOutLimitExceeded'></a>

`FanOutLimitExceeded` 31

The step of the workflow would make more jobs than allowed\.

<a name='DiGi.Node.Enums.NodeJobReason.DeadlineExceeded'></a>

`DeadlineExceeded` 32

The workflow did not end before its deadline\.

<a name='DiGi.Node.Enums.NodeJobReason.StepFailed'></a>

`StepFailed` 33

More elements of a step failed than the workflow allows\.

<a name='DiGi.Node.Enums.NodeJobReason.EmptyCollection'></a>

`EmptyCollection` 34

The collection a step runs over was empty\.

<a name='DiGi.Node.Enums.NodeJobReason.ArtifactMissing'></a>

`ArtifactMissing` 35

The file of an artifact is gone from the server\.

<a name='DiGi.Node.Enums.NodeJobReason.ParametersRefused'></a>

`ParametersRefused` 36

A step of the server cannot run with the parameters it was given\.

<a name='DiGi.Node.Enums.NodeJobReason.ResultMismatch'></a>

`ResultMismatch` 37

The server solved a sample of the results again and got other values, so none of them was stored \(D38\)\.

<a name='DiGi.Node.Enums.NodeJobStatus'></a>

## NodeJobStatus Enum

The status of a job\. Terminal values are 10 and above, so "active" is a comparison with 10\. Values are added, never renumbered\.

```csharp
public enum NodeJobStatus
```
### Fields

<a name='DiGi.Node.Enums.NodeJobStatus.Undefined'></a>

`Undefined` 0

Never stored\.

<a name='DiGi.Node.Enums.NodeJobStatus.Queued'></a>

`Queued` 1

Waiting for a machine\.

<a name='DiGi.Node.Enums.NodeJobStatus.Claimed'></a>

`Claimed` 2

A machine holds the lease; the worker has not started\.

<a name='DiGi.Node.Enums.NodeJobStatus.Running'></a>

`Running` 3

The worker runs\.

<a name='DiGi.Node.Enums.NodeJobStatus.CancelRequested'></a>

`CancelRequested` 4

A cancellation or a hand\-back waits for the acknowledgement of the machine\.

<a name='DiGi.Node.Enums.NodeJobStatus.Interrupted'></a>

`Interrupted` 5

The machine went silent or gave the job up; it may take it back\.

<a name='DiGi.Node.Enums.NodeJobStatus.AwaitingApproval'></a>

`AwaitingApproval` 6

The request of an AI model waits for the answer of the user; never claimable\.

<a name='DiGi.Node.Enums.NodeJobStatus.Succeeded'></a>

`Succeeded` 10

Finished with a result\.

<a name='DiGi.Node.Enums.NodeJobStatus.Failed'></a>

`Failed` 11

Finished with an error\.

<a name='DiGi.Node.Enums.NodeJobStatus.Canceled'></a>

`Canceled` 12

Ended by a requested cancellation\.

<a name='DiGi.Node.Enums.NodeJobStatus.Expired'></a>

`Expired` 13

No machine finished the job in time\.

<a name='DiGi.Node.Enums.NodeJobTarget'></a>

## NodeJobTarget Enum

Which machines a job may go to\. Values are added, never renumbered\.

```csharp
public enum NodeJobTarget
```
### Fields

<a name='DiGi.Node.Enums.NodeJobTarget.Undefined'></a>

`Undefined` 0

Never stored; the server refuses it\.

<a name='DiGi.Node.Enums.NodeJobTarget.Node'></a>

`Node` 1

One named machine\.

<a name='DiGi.Node.Enums.NodeJobTarget.OwnNodes'></a>

`OwnNodes` 2

Any of the creator's own machines\.

<a name='DiGi.Node.Enums.NodeJobTarget.AnyAccessibleNode'></a>

`AnyAccessibleNode` 3

Own machines and those shared with the creator\.

<a name='DiGi.Node.Enums.NodeKeyKind'></a>

## NodeKeyKind Enum

Where a machine keeps its node key\. The report of the tray itself, not verified, so it never grants anything\. Values are added, never renumbered\.

```csharp
public enum NodeKeyKind
```
### Fields

<a name='DiGi.Node.Enums.NodeKeyKind.Undefined'></a>

`Undefined` 0

Not reported\.

<a name='DiGi.Node.Enums.NodeKeyKind.Software'></a>

`Software` 1

The software key storage of Windows\.

<a name='DiGi.Node.Enums.NodeKeyKind.Tpm'></a>

`Tpm` 2

The TPM of the machine\.

<a name='DiGi.Node.Enums.NodeLoadLevel'></a>

## NodeLoadLevel Enum

The level of the live processor load of a machine\. Display only: it decides neither a claim nor the ranking\. Values are added, never renumbered\.

```csharp
public enum NodeLoadLevel
```
### Fields

<a name='DiGi.Node.Enums.NodeLoadLevel.Undefined'></a>

`Undefined` 0

No current value\.

<a name='DiGi.Node.Enums.NodeLoadLevel.Low'></a>

`Low` 1

Below 60 %\.

<a name='DiGi.Node.Enums.NodeLoadLevel.Elevated'></a>

`Elevated` 2

From 60 % to below 85 %\.

<a name='DiGi.Node.Enums.NodeLoadLevel.High'></a>

`High` 3

85 % and more\.

<a name='DiGi.Node.Enums.NodeMapCheck'></a>

## NodeMapCheck Enum

What the server has said about the values on a map \(25 §5\.2\)\. It holds for all of them: the server checks a sample of the whole batch\. Values are added, never renumbered\.

```csharp
public enum NodeMapCheck
```
### Fields

<a name='DiGi.Node.Enums.NodeMapCheck.Undefined'></a>

`Undefined` 0

Never sent\.

<a name='DiGi.Node.Enums.NodeMapCheck.NotChecked'></a>

`NotChecked` 1

The server has not checked them: the workflow still runs, it has no step that checks, or that step could not\.

<a name='DiGi.Node.Enums.NodeMapCheck.Accepted'></a>

`Accepted` 2

The batch passed the server's check\.

<a name='DiGi.Node.Enums.NodeMapCheck.Rejected'></a>

`Rejected` 3

The batch failed the server's check\. Its values stay readable, because that is where one wants to look\.

<a name='DiGi.Node.Enums.NodeNotificationChannel'></a>

## NodeNotificationChannel Enum

Where an event also goes, besides the feed, which keeps everything\. A stored channel the server does not know is kept\.

```csharp
public enum NodeNotificationChannel
```
### Fields

<a name='DiGi.Node.Enums.NodeNotificationChannel.Undefined'></a>

`Undefined` 0

No channel\.

<a name='DiGi.Node.Enums.NodeNotificationChannel.Bell'></a>

`Bell` 1

The bell of the web page\.

<a name='DiGi.Node.Enums.NodeNotificationChannel.Tray'></a>

`Tray` 2

The tray application of a machine\.

<a name='DiGi.Node.Enums.NodeNotificationChannel.Email'></a>

`Email` 3

E\-mail\.

<a name='DiGi.Node.Enums.NodePackageCreator'></a>

## NodePackageCreator Enum

Who created a package\. Values are added, never renumbered\.

```csharp
public enum NodePackageCreator
```
### Fields

<a name='DiGi.Node.Enums.NodePackageCreator.Undefined'></a>

`Undefined` 0

Not known\.

<a name='DiGi.Node.Enums.NodePackageCreator.Pipeline'></a>

`Pipeline` 1

The build pipeline of the operator\.

<a name='DiGi.Node.Enums.NodePackageCreator.User'></a>

`User` 2

A user\.

<a name='DiGi.Node.Enums.NodePackageCreator.Assistant'></a>

`Assistant` 3

The AI Assistant\.

<a name='DiGi.Node.Enums.NodePermission'></a>

## NodePermission Enum

The answer of the AI permissions\.

```csharp
public enum NodePermission
```
### Fields

<a name='DiGi.Node.Enums.NodePermission.Undefined'></a>

`Undefined` 0

No answer; it counts as Deny\.

<a name='DiGi.Node.Enums.NodePermission.Deny'></a>

`Deny` 1

It is not done\.

<a name='DiGi.Node.Enums.NodePermission.Ask'></a>

`Ask` 2

The user is asked first\.

<a name='DiGi.Node.Enums.NodePermission.Allow'></a>

`Allow` 3

It is done without asking\.

<a name='DiGi.Node.Enums.NodePermissionAction'></a>

## NodePermissionAction Enum

What an AI subject can be allowed to do \(DiGi\.Node documentation 19 §2\)\.

```csharp
public enum NodePermissionAction
```
### Fields

<a name='DiGi.Node.Enums.NodePermissionAction.Undefined'></a>

`Undefined` 0

No action\.

<a name='DiGi.Node.Enums.NodePermissionAction.Read'></a>

`Read` 1

See machines, scripts, jobs and events\.

<a name='DiGi.Node.Enums.NodePermissionAction.RunOnOwnMachines'></a>

`RunOnOwnMachines` 2

Run a signed DiGi script on the own machines\.

<a name='DiGi.Node.Enums.NodePermissionAction.RunOnSharedMachines'></a>

`RunOnSharedMachines` 3

Run a signed DiGi script on a shared machine, or on any machine the user can use\.

<a name='DiGi.Node.Enums.NodePermissionAction.CancelOwnJob'></a>

`CancelOwnJob` 4

Cancel a job or workflow the subject created\.

<a name='DiGi.Node.Enums.NodePermissionAction.CancelOtherJob'></a>

`CancelOtherJob` 5

Cancel any other job or workflow of the user\.

<a name='DiGi.Node.Enums.NodePermissionAction.ChangeSharedData'></a>

`ChangeSharedData` 6

Let a run change shared data\. Never without asking\.

<a name='DiGi.Node.Enums.NodePermissionAction.RunUnsignedScript'></a>

`RunUnsignedScript` 7

Run a script the user or a model wrote\. Never without asking\.

<a name='DiGi.Node.Enums.NodePermissionMode'></a>

## NodePermissionMode Enum

The mode of an AI subject \(DiGi\.Node documentation 19 §3\)\.

```csharp
public enum NodePermissionMode
```
### Fields

<a name='DiGi.Node.Enums.NodePermissionMode.Undefined'></a>

`Undefined` 0

No mode; everything is denied\.

<a name='DiGi.Node.Enums.NodePermissionMode.ReadOnly'></a>

`ReadOnly` 1

The model sees and recommends, and runs nothing, whatever the rules say\.

<a name='DiGi.Node.Enums.NodePermissionMode.AskMe'></a>

`AskMe` 2

Every run waits for the answer of the user\. The default\.

<a name='DiGi.Node.Enums.NodePermissionMode.AutomaticOwnMachines'></a>

`AutomaticOwnMachines` 3

Signed scripts run on the own machines without asking\.

<a name='DiGi.Node.Enums.NodePermissionMode.Custom'></a>

`Custom` 4

The choice of the user for each action\.

<a name='DiGi.Node.Enums.NodePermissionSubject'></a>

## NodePermissionSubject Enum

Whose AI permissions\.

```csharp
public enum NodePermissionSubject
```
### Fields

<a name='DiGi.Node.Enums.NodePermissionSubject.Undefined'></a>

`Undefined` 0

No subject\.

<a name='DiGi.Node.Enums.NodePermissionSubject.Assistant'></a>

`Assistant` 1

The AI Assistant of the site\.

<a name='DiGi.Node.Enums.NodePermissionSubject.AccessToken'></a>

`AccessToken` 2

One access token that can start runs\.

<a name='DiGi.Node.Enums.NodeRunSetupChange'></a>

## NodeRunSetupChange Enum

What differs between a saved setup and the last time it ran \(25 §6, D130\)\. Any of them keeps the setup from starting at once\.

```csharp
public enum NodeRunSetupChange
```
### Fields

<a name='DiGi.Node.Enums.NodeRunSetupChange.Undefined'></a>

`Undefined` 0

No change\.

<a name='DiGi.Node.Enums.NodeRunSetupChange.NewVersion'></a>

`NewVersion` 1

A newer version of the script is enabled\.

<a name='DiGi.Node.Enums.NodeRunSetupChange.Parameters'></a>

`Parameters` 2

The saved parameters no longer fit the schema\.

<a name='DiGi.Node.Enums.NodeRunSetupChange.Machine'></a>

`Machine` 3

The machine is gone, below the minimum or closed to the script\.

<a name='DiGi.Node.Enums.NodeRunSetupChange.InputFile'></a>

`InputFile` 4

An input file is no longer stored\.

<a name='DiGi.Node.Enums.NodeRunSetupChange.SharedData'></a>

`SharedData` 5

The account may write shared data now and could not before, or the other way round\.

<a name='DiGi.Node.Enums.NodeRunSetupChange.Unavailable'></a>

`Unavailable` 6

No version of the script can be run\.

<a name='DiGi.Node.Enums.NodeSandboxMode'></a>

## NodeSandboxMode Enum

The sandbox a package runs in\. Part of the signed manifest, so no server value can lower it\. Values are added, never renumbered\.

```csharp
public enum NodeSandboxMode
```
### Fields

<a name='DiGi.Node.Enums.NodeSandboxMode.Undefined'></a>

`Undefined` 0

Not declared; the package is rejected\.

<a name='DiGi.Node.Enums.NodeSandboxMode.AppContainer'></a>

`AppContainer` 1

A plain AppContainer\.

<a name='DiGi.Node.Enums.NodeSandboxMode.Lpac'></a>

`Lpac` 2

A less privileged AppContainer, the default for a new package\.

<a name='DiGi.Node.Enums.NodeSettingSource'></a>

## NodeSettingSource Enum

The level a setting value is stored at\. `Organization = 4` arrives with the organizations track\. Values are added, never renumbered\.

```csharp
public enum NodeSettingSource
```
### Fields

<a name='DiGi.Node.Enums.NodeSettingSource.Undefined'></a>

`Undefined` 0

No stored value counts; the default applies\.

<a name='DiGi.Node.Enums.NodeSettingSource.Platform'></a>

`Platform` 1

The value for everybody, set by the operator\.

<a name='DiGi.Node.Enums.NodeSettingSource.Account'></a>

`Account` 2

The value of the operator for one account; it stands in place of the value for everybody\.

<a name='DiGi.Node.Enums.NodeSettingSource.User'></a>

`User` 3

The own value of the account\.

<a name='DiGi.Node.Enums.NodeSignatureAlgorithm'></a>

## NodeSignatureAlgorithm Enum

The algorithm of a signature\. An unknown value is rejected, so a later algorithm is a new value and not a format change\. Values are added, never renumbered\.

```csharp
public enum NodeSignatureAlgorithm
```
### Fields

<a name='DiGi.Node.Enums.NodeSignatureAlgorithm.Undefined'></a>

`Undefined` 0

Not declared; the signature is rejected\.

<a name='DiGi.Node.Enums.NodeSignatureAlgorithm.EcdsaP256Sha256'></a>

`EcdsaP256Sha256` 1

ECDSA P\-256 with SHA\-256, 64 bytes in IEEE P1363 encoding\.

<a name='DiGi.Node.Enums.NodeState'></a>

## NodeState Enum

The view a node has of itself, as it reports it in the heartbeat\. Values are added, never renumbered\.

```csharp
public enum NodeState
```
### Fields

<a name='DiGi.Node.Enums.NodeState.Undefined'></a>

`Undefined` 0

Never reported, never sent\.

<a name='DiGi.Node.Enums.NodeState.Idle'></a>

`Idle` 1

The node has room for another job\.

<a name='DiGi.Node.Enums.NodeState.Busy'></a>

`Busy` 2

The node claims nothing more right now; [NodeBusyReason](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeBusyReason 'DiGi\.Node\.Enums\.NodeBusyReason') says why\.

<a name='DiGi.Node.Enums.NodeState.Paused'></a>

`Paused` 3

The user paused the node in the tray\.

<a name='DiGi.Node.Enums.NodeState.Updating'></a>

`Updating` 4

The node is installing an update\.

<a name='DiGi.Node.Enums.NodeStatus'></a>

## NodeStatus Enum

The status of a machine as the web shows it\. Derived by [NodeStatus\(this Node, IEnumerable&lt;NodeJob&gt;, NodeStatusOptions, bool, DateTimeOffset\)](DiGi.Node.md#DiGi.Node.Query.NodeStatus(thisDiGi.Node.Classes.Node,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeJob_,DiGi.Node.Classes.NodeStatusOptions,bool,System.DateTimeOffset) 'DiGi\.Node\.Query\.NodeStatus\(this DiGi\.Node\.Classes\.Node, System\.Collections\.Generic\.IEnumerable\<DiGi\.Node\.Classes\.NodeJob\>, DiGi\.Node\.Classes\.NodeStatusOptions, bool, System\.DateTimeOffset\)'), never stored, so a dead node cannot stay "green"\. Values are added, never renumbered\.

```csharp
public enum NodeStatus
```
### Fields

<a name='DiGi.Node.Enums.NodeStatus.Undefined'></a>

`Undefined` 0

No node to derive a status from\.

<a name='DiGi.Node.Enums.NodeStatus.Removed'></a>

`Removed` 1

The machine was removed from its account\.

<a name='DiGi.Node.Enums.NodeStatus.Pending'></a>

`Pending` 2

Paired, never seen\.

<a name='DiGi.Node.Enums.NodeStatus.UpdateRequired'></a>

`UpdateRequired` 3

The application is older than the minimum version, or its version cannot be read\.

<a name='DiGi.Node.Enums.NodeStatus.WindowsTooOld'></a>

`WindowsTooOld` 4

The Windows build is below the minimum or unknown\.

<a name='DiGi.Node.Enums.NodeStatus.SandboxCheckFailed'></a>

`SandboxCheckFailed` 5

The machine did not report a passed sandbox check, so it gets no jobs\.

<a name='DiGi.Node.Enums.NodeStatus.CheckingConnection'></a>

`CheckingConnection` 6

The server started a short time ago and has not heard from the machine since\.

<a name='DiGi.Node.Enums.NodeStatus.UnavailableJobWaiting'></a>

`UnavailableJobWaiting` 7

Unavailable, and the machine holds an interrupted job\.

<a name='DiGi.Node.Enums.NodeStatus.Unavailable'></a>

`Unavailable` 8

The machine has been silent for longer than a heartbeat allows\.

<a name='DiGi.Node.Enums.NodeStatus.Paused'></a>

`Paused` 9

The user paused the machine in the tray\.

<a name='DiGi.Node.Enums.NodeStatus.BusyConnectionDelayed'></a>

`BusyConnectionDelayed` 10

The machine holds a job with a live lease, but its last request is late\.

<a name='DiGi.Node.Enums.NodeStatus.Busy'></a>

`Busy` 11

The machine claims nothing more right now: it says it is busy, or it installs an update\.

<a name='DiGi.Node.Enums.NodeStatus.Available'></a>

`Available` 12

The machine can take a job, also while it runs others with room left\.

<a name='DiGi.Node.Enums.NodeStorageState'></a>

## NodeStorageState Enum

How much room the server has left for artifacts \(18 §4\.6\)\.

```csharp
public enum NodeStorageState
```
### Fields

<a name='DiGi.Node.Enums.NodeStorageState.Undefined'></a>

`Undefined` 0

It could not be measured; nothing is taken\.

<a name='DiGi.Node.Enums.NodeStorageState.Available'></a>

`Available` 1

There is room\.

<a name='DiGi.Node.Enums.NodeStorageState.Limited'></a>

`Limited` 2

Over the limit for all accounts or below the free space that always stays: no new workflow and no upload of a user; running workflows go on\.

<a name='DiGi.Node.Enums.NodeStorageState.Full'></a>

`Full` 3

Below half of the free space that always stays: outputs of jobs are refused, too\.

<a name='DiGi.Node.Enums.NodeWorkflowBindingKind'></a>

## NodeWorkflowBindingKind Enum

What a binding of a workflow points to\. Values are added, never renumbered\.

```csharp
public enum NodeWorkflowBindingKind
```
### Fields

<a name='DiGi.Node.Enums.NodeWorkflowBindingKind.Undefined'></a>

`Undefined` 0

Not known\.

<a name='DiGi.Node.Enums.NodeWorkflowBindingKind.Parameter'></a>

`Parameter` 1

A parameter of the workflow: `$params.name`\.

<a name='DiGi.Node.Enums.NodeWorkflowBindingKind.Item'></a>

`Item` 2

The elements one job of a map takes: `$item`\.

<a name='DiGi.Node.Enums.NodeWorkflowBindingKind.StepOutput'></a>

`StepOutput` 3

The output of a step that runs once: `step.output`\.

<a name='DiGi.Node.Enums.NodeWorkflowBindingKind.AllStepOutputs'></a>

`AllStepOutputs` 4

The outputs of all jobs of a mapped step: `step.output[*]`\.

<a name='DiGi.Node.Enums.NodeWorkflowStatus'></a>

## NodeWorkflowStatus Enum

The status of a workflow\. A value has the number of the same status in [NodeJobStatus](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeJobStatus 'DiGi\.Node\.Enums\.NodeJobStatus'), so terminal values are 10 and above there too\. Values are added, never renumbered\.

```csharp
public enum NodeWorkflowStatus
```
### Fields

<a name='DiGi.Node.Enums.NodeWorkflowStatus.Undefined'></a>

`Undefined` 0

Never stored\.

<a name='DiGi.Node.Enums.NodeWorkflowStatus.Running'></a>

`Running` 3

Its steps are being worked on, also while its jobs wait for a machine\.

<a name='DiGi.Node.Enums.NodeWorkflowStatus.AwaitingApproval'></a>

`AwaitingApproval` 6

The request of an AI model waits for the answer of the user; no step has started and no job exists\.

<a name='DiGi.Node.Enums.NodeWorkflowStatus.Succeeded'></a>

`Succeeded` 10

Finished, also with failed elements within the limit of its failure policy\.

<a name='DiGi.Node.Enums.NodeWorkflowStatus.Failed'></a>

`Failed` 11

Ended by a failed step, a limit or its deadline\.

<a name='DiGi.Node.Enums.NodeWorkflowStatus.Canceled'></a>

`Canceled` 12

Ended by a requested cancellation\.

<a name='DiGi.Node.Enums.NodeWorkflowStepStatus'></a>

## NodeWorkflowStepStatus Enum

The status of one step of a workflow\. A value has the number of the same status in [NodeJobStatus](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeJobStatus 'DiGi\.Node\.Enums\.NodeJobStatus'), so terminal values are 10 and above there too\. Values are added, never renumbered\.

```csharp
public enum NodeWorkflowStepStatus
```
### Fields

<a name='DiGi.Node.Enums.NodeWorkflowStepStatus.Undefined'></a>

`Undefined` 0

Never stored\.

<a name='DiGi.Node.Enums.NodeWorkflowStepStatus.Waiting'></a>

`Waiting` 1

Not all of its inputs exist yet\.

<a name='DiGi.Node.Enums.NodeWorkflowStepStatus.Running'></a>

`Running` 3

Its jobs were created, or the server runs it\.

<a name='DiGi.Node.Enums.NodeWorkflowStepStatus.Succeeded'></a>

`Succeeded` 10

Finished, also with failed elements within the limit of its failure policy\.

<a name='DiGi.Node.Enums.NodeWorkflowStepStatus.Failed'></a>

`Failed` 11

More elements failed than its failure policy allows, or it could not be started\.

<a name='DiGi.Node.Enums.NodeWorkflowStepStatus.Canceled'></a>

`Canceled` 12

Never finished, because the workflow ended before it\.

<a name='DiGi.Node.Enums.PackageKind'></a>

## PackageKind Enum

What a package contains\. Values are added, never renumbered\.

```csharp
public enum PackageKind
```
### Fields

<a name='DiGi.Node.Enums.PackageKind.Undefined'></a>

`Undefined` 0

Not declared; the package is rejected\.

<a name='DiGi.Node.Enums.PackageKind.Step'></a>

`Step` 1

A step of a workflow: typed inputs and outputs, no network\.

<a name='DiGi.Node.Enums.PackageKind.Task'></a>

`Task` 2

A task that sends its requests through the broker\.

<a name='DiGi.Node.Enums.PackageKind.Library'></a>

`Library` 3

Files other packages depend on; it has no entry point\.

<a name='DiGi.Node.Enums.PackageKind.Tool'></a>

`Tool` 4

Native files a step declares; it has no entry point\.

<a name='DiGi.Node.Enums.PackageMapScale'></a>

## PackageMapScale Enum

How the values of a map are coloured\. Values are added, never renumbered\.

```csharp
public enum PackageMapScale
```
### Fields

<a name='DiGi.Node.Enums.PackageMapScale.Undefined'></a>

`Undefined` 0

Not declared; refused\.

<a name='DiGi.Node.Enums.PackageMapScale.Sequential'></a>

`Sequential` 1

From low to high\.

<a name='DiGi.Node.Enums.PackageMapScale.Diverging'></a>

`Diverging` 2

Away from a middle in both directions, for differences\.

<a name='DiGi.Node.Enums.PackagePortCount'></a>

## PackagePortCount Enum

How many objects or files a port of a step takes or gives\. Values are added, never renumbered\.

```csharp
public enum PackagePortCount
```
### Fields

<a name='DiGi.Node.Enums.PackagePortCount.Undefined'></a>

`Undefined` 0

Not declared; refused\.

<a name='DiGi.Node.Enums.PackagePortCount.One'></a>

`One` 1

Exactly one\.

<a name='DiGi.Node.Enums.PackagePortCount.Many'></a>

`Many` 2

Any number, zero included: a collection\.

<a name='DiGi.Node.Enums.PackageTrust'></a>

## PackageTrust Enum

Who signed a package, which decides what it may ask for\. Values are added, never renumbered\.

```csharp
public enum PackageTrust
```
### Fields

<a name='DiGi.Node.Enums.PackageTrust.Undefined'></a>

`Undefined` 0

Not declared; the package is rejected\.

<a name='DiGi.Node.Enums.PackageTrust.System'></a>

`System` 1

Signed with the release key\.

<a name='DiGi.Node.Enums.PackageTrust.User'></a>

`User` 2

Signed with the server key on behalf of an account\.

<a name='DiGi.Node.Enums.ScriptLanguage'></a>

## ScriptLanguage Enum

The language of a user script\. Values are added, never renumbered\.

```csharp
public enum ScriptLanguage
```
### Fields

<a name='DiGi.Node.Enums.ScriptLanguage.Undefined'></a>

`Undefined` 0

Not declared\.

<a name='DiGi.Node.Enums.ScriptLanguage.CSharp'></a>

`CSharp` 1

C\#, compiled on the server\.