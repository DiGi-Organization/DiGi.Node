#### [DiGi\.Node\.PostgreSQL](DiGi.Node.PostgreSQL.Overview.md 'DiGi\.Node\.PostgreSQL\.Overview')

## DiGi\.Node\.PostgreSQL\.Enums Namespace
### Enums

<a name='DiGi.Node.PostgreSQL.Enums.NodeAiOutcome'></a>

## NodeAiOutcome Enum

What a change of the AI permissions, or an answer to a waiting request, did\.

```csharp
public enum NodeAiOutcome
```
### Fields

<a name='DiGi.Node.PostgreSQL.Enums.NodeAiOutcome.Undefined'></a>

`Undefined` 0

The database could not be asked\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeAiOutcome.Done'></a>

`Done` 1

It was done\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeAiOutcome.Repeated'></a>

`Repeated` 2

It was already so\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeAiOutcome.Conflict'></a>

`Conflict` 3

The request is not in a state that allows it\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeAiOutcome.NotFound'></a>

`NotFound` 4

There is no such job, workflow, machine or token\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeAiOutcome.Invalid'></a>

`Invalid` 5

What was asked cannot be saved or done\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeAiOutcome.Unavailable'></a>

`Unavailable` 6

The service is stopped\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeAiOutcome.AiPaused'></a>

`AiPaused` 7

All AI models of the account are paused\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeAiOutcome.AiDenied'></a>

`AiDenied` 8

The permissions deny it\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeAiOutcome.LimitReached'></a>

`LimitReached` 9

A limit is reached\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeAiOutcome.SessionNotFresh'></a>

`SessionNotFresh` 10

It loosens the permissions, which needs a sign\-in within the last hour\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeApproveOutcome'></a>

## NodeApproveOutcome Enum

What became of the approval of a pairing\.

```csharp
public enum NodeApproveOutcome
```
### Fields

<a name='DiGi.Node.PostgreSQL.Enums.NodeApproveOutcome.Undefined'></a>

`Undefined` 0

No outcome\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeApproveOutcome.Invalid'></a>

`Invalid` 1

The request or the pairing row is not usable\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeApproveOutcome.NotFound'></a>

`NotFound` 2

There is no such pairing to approve, or the machine to replace is not one of the caller's\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeApproveOutcome.Unavailable'></a>

`Unavailable` 3

The database does not answer or is not configured\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeApproveOutcome.LimitReached'></a>

`LimitReached` 4

The account is at its machine limit and replaces nothing\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeApproveOutcome.KeyTaken'></a>

`KeyTaken` 5

The public key is already registered to a machine\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeApproveOutcome.Approved'></a>

`Approved` 6

The pairing was approved and the machine exists\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeArtifactOutcome'></a>

## NodeArtifactOutcome Enum

What became of a step of an upload of an artifact\.

```csharp
public enum NodeArtifactOutcome
```
### Fields

<a name='DiGi.Node.PostgreSQL.Enums.NodeArtifactOutcome.Undefined'></a>

`Undefined` 0

Nothing was tried: there is no connection\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeArtifactOutcome.Done'></a>

`Done` 1

It was done, or had been done before\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeArtifactOutcome.NotFound'></a>

`NotFound` 2

The upload does not exist for this account or this claim\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeArtifactOutcome.Conflict'></a>

`Conflict` 3

The upload is committed already and takes no more parts\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeArtifactOutcome.TooLarge'></a>

`TooLarge` 4

The parts together are larger than an artifact may be\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeArtifactOutcome.LimitReached'></a>

`LimitReached` 5

The account has too many unfinished uploads, or they are too large together\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeArtifactOutcome.QuotaExceeded'></a>

`QuotaExceeded` 6

The upload does not fit into the stored files the account may have\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeArtifactOutcome.OutputLimitExceeded'></a>

`OutputLimitExceeded` 7

The outputs of the job are larger than its package says\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeClaimOutcome'></a>

## NodeClaimOutcome Enum

What became of a claim of a job by a machine\.

```csharp
public enum NodeClaimOutcome
```
### Fields

<a name='DiGi.Node.PostgreSQL.Enums.NodeClaimOutcome.Undefined'></a>

`Undefined` 0

Nothing was tried: there is no connection or the request is not complete\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeClaimOutcome.Claimed'></a>

`Claimed` 1

A job was given to the machine\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeClaimOutcome.NoJob'></a>

`NoJob` 2

No job waits that this machine may run now\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeClaimOutcome.ServiceStopped'></a>

`ServiceStopped` 3

The operator has stopped the service\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeClaimOutcome.NodeNotFound'></a>

`NodeNotFound` 4

The machine is unknown or revoked\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeClaimOutcome.OwnerDeleted'></a>

`OwnerDeleted` 5

The machine has no owner whose account still exists\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeClaimOutcome.NotReady'></a>

`NotReady` 6

The machine has not passed its sandbox check, has too old a Windows, or has not reported its specification, budget or runtime\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeClaimOutcome.Unavailable'></a>

`Unavailable` 7

The accounts or the stop could not be read; try again later\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome'></a>

## NodeInsertOutcome Enum

What became of a request to add something\.

```csharp
public enum NodeInsertOutcome
```
### Fields

<a name='DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome.Undefined'></a>

`Undefined` 0

Nothing was tried: there is no connection\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome.Inserted'></a>

`Inserted` 1

It was added\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome.Repeated'></a>

`Repeated` 2

The same request was answered before; nothing was added\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome.Conflict'></a>

`Conflict` 3

Something else already holds the key, the name or the request id\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome.LimitReached'></a>

`LimitReached` 4

A limit of the account is reached\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome.Unavailable'></a>

`Unavailable` 5

The service is stopped or its settings could not be read; try again later\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome.NotFound'></a>

`NotFound` 6

The machine or the package does not exist for this account\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome.Invalid'></a>

`Invalid` 7

The request is not complete or not allowed\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome.QuotaExceeded'></a>

`QuotaExceeded` 8

The stored files of the account would exceed their limit\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome.AiPaused'></a>

`AiPaused` 9

All AI models of the account are paused\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome.AiDenied'></a>

`AiDenied` 10

The AI permissions deny the run\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeSettingChangeOutcome'></a>

## NodeSettingChangeOutcome Enum

What became of a change of a setting\.

```csharp
public enum NodeSettingChangeOutcome
```
### Fields

<a name='DiGi.Node.PostgreSQL.Enums.NodeSettingChangeOutcome.Undefined'></a>

`Undefined` 0

Nothing was tried: there is no connection\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeSettingChangeOutcome.Stored'></a>

`Stored` 1

The value counts now\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeSettingChangeOutcome.Delayed'></a>

`Delayed` 2

The value shortens a retention period and counts after the delay\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeSettingChangeOutcome.NotAllowed'></a>

`NotAllowed` 3

The setting or the level does not exist, or a user asked for a looser limit\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeSettingChangeOutcome.Invalid'></a>

`Invalid` 4

An account or a reason is missing\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeSettingChangeOutcome.OutOfRange'></a>

`OutOfRange` 5

The value is outside the range of the setting\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeSettingChangeOutcome.Conflict'></a>

`Conflict` 6

The value would break a pair of settings that depend on each other\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeSettingChangeOutcome.Unavailable'></a>

`Unavailable` 7

The stored values could not be read\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome'></a>

## NodeTransitionOutcome Enum

What became of a change of the state of a job\.

```csharp
public enum NodeTransitionOutcome
```
### Fields

<a name='DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome.Undefined'></a>

`Undefined` 0

Nothing was tried: there is no connection\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome.Done'></a>

`Done` 1

The change was made\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome.Repeated'></a>

`Repeated` 2

The change was made before; nothing was changed now\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome.Conflict'></a>

`Conflict` 3

The job is in another state or held by another claim, or the change is not allowed\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome.NotFound'></a>

`NotFound` 4

The job or the machine does not exist\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome.Invalid'></a>

`Invalid` 5

The request is not complete or a value is not allowed\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome.Unavailable'></a>

`Unavailable` 6

The service is stopped or its settings could not be read; try again later\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome.TooEarly'></a>

`TooEarly` 7

The report came sooner than the shortest time between two; nothing was changed, and it may be sent again\.