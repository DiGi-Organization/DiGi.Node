#### [DiGi\.Node\.PostgreSQL](DiGi.Node.PostgreSQL.Overview.md 'DiGi\.Node\.PostgreSQL\.Overview')

## DiGi\.Node\.PostgreSQL\.Constants Namespace
### Classes

<a name='DiGi.Node.PostgreSQL.Constants.AdvisoryLockName'></a>

## AdvisoryLockName Class

The names of the advisory locks, hashed to their keys by the database\.

```csharp
public static class AdvisoryLockName
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → AdvisoryLockName
### Fields

<a name='DiGi.Node.PostgreSQL.Constants.AdvisoryLockName.Account'></a>

## AdvisoryLockName\.Account Field

Held, together with the account id, while the limits of one account are counted and used, so two requests cannot both take the last place\. The id 0 stands for everybody\.

```csharp
public const string Account = "digi_node.account";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.AdvisoryLockName.Artifact'></a>

## AdvisoryLockName\.Artifact Field

Held, together with the id of the artifact, while its file is put in place or taken away, so the file and its row always belong together \(18 §4\.2\)\.

```csharp
public const string Artifact = "digi_node.artifact";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.AdvisoryLockName.MapRows'></a>

## AdvisoryLockName\.MapRows Field

The start of the lock a finishing job holds while the map rows of its workflow are counted\.

```csharp
public const string MapRows = "digi_node.map_rows:";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.AdvisoryLockName.MapSerial'></a>

## AdvisoryLockName\.MapSerial Field

The start of the lock one reader of a workflow's map holds while it numbers finished jobs\.

```csharp
public const string MapSerial = "digi_node.map_serial:";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.AdvisoryLockName.Schema'></a>

## AdvisoryLockName\.Schema Field

Held while the tables are created, so two first runs do not create them at once\.

```csharp
public const string Schema = "digi_node.schema";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.AdvisoryLockName.Service'></a>

## AdvisoryLockName\.Service Field

Held shared by every transaction that gives a job to a machine or takes its result, and alone by a stop, so a stop misses none of them\.

```csharp
public const string Service = "digi_node.service";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.AdvisoryLockName.Sweep'></a>

## AdvisoryLockName\.Sweep Field

Held for the length of a timer pass, so only one host sweeps at a time \(17 §7\.2\)\.

```csharp
public const string Sweep = "digi_node.sweep";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.FileName'></a>

## FileName Class

The names of the files DiGi\.Node\.PostgreSQL reads\.

```csharp
public static class FileName
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → FileName
### Fields

<a name='DiGi.Node.PostgreSQL.Constants.FileName.PostgreSQL_Main'></a>

## FileName\.PostgreSQL\_Main Field

The connection file of the database `node_main`\.

```csharp
public const string PostgreSQL_Main = "Node_PostgreSQL_Main.conf";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.IndexName'></a>

## IndexName Class

The names of the indexes of the schema `node`\.

```csharp
public static class IndexName
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → IndexName
### Fields

<a name='DiGi.Node.PostgreSQL.Constants.IndexName.AlarmOpen'></a>

## IndexName\.AlarmOpen Field

The unique index `idx_alarm_open`: one open alarm for each key\.

```csharp
public const string AlarmOpen = "idx_alarm_open";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.IndexName.AlarmRaised'></a>

## IndexName\.AlarmRaised Field

The index `idx_alarm_raised`\.

```csharp
public const string AlarmRaised = "idx_alarm_raised";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.IndexName.ArtifactReferenceArtifact'></a>

## IndexName\.ArtifactReferenceArtifact Field

The index `idx_artifact_ref_sha256`\.

```csharp
public const string ArtifactReferenceArtifact = "idx_artifact_ref_sha256";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.IndexName.ArtifactReferenceExpiry'></a>

## IndexName\.ArtifactReferenceExpiry Field

The index `idx_artifact_ref_expires_at`\.

```csharp
public const string ArtifactReferenceExpiry = "idx_artifact_ref_expires_at";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.IndexName.ArtifactReferenceWorkflow'></a>

## IndexName\.ArtifactReferenceWorkflow Field

The index `idx_artifact_ref_workflow_id`\.

```csharp
public const string ArtifactReferenceWorkflow = "idx_artifact_ref_workflow_id";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.IndexName.ArtifactUploadUpdated'></a>

## IndexName\.ArtifactUploadUpdated Field

The index `idx_artifact_upload_updated_at`\.

```csharp
public const string ArtifactUploadUpdated = "idx_artifact_upload_updated_at";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.IndexName.ArtifactUploadUser'></a>

## IndexName\.ArtifactUploadUser Field

The index `idx_artifact_upload_user_id`\.

```csharp
public const string ArtifactUploadUser = "idx_artifact_upload_user_id";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.IndexName.EventNode'></a>

## IndexName\.EventNode Field

The index `idx_event_node_id_created_at`\.

```csharp
public const string EventNode = "idx_event_node_id_created_at";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.IndexName.EventOpenDecision'></a>

## IndexName\.EventOpenDecision Field

The index `idx_event_open_decision`\.

```csharp
public const string EventOpenDecision = "idx_event_open_decision";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.IndexName.EventRecipient'></a>

## IndexName\.EventRecipient Field

The index `idx_event_recipient`\.

```csharp
public const string EventRecipient = "idx_event_recipient";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.IndexName.EventUnread'></a>

## IndexName\.EventUnread Field

The index `idx_event_unread`\.

```csharp
public const string EventUnread = "idx_event_unread";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.IndexName.EventUnsent'></a>

## IndexName\.EventUnsent Field

The index `idx_event_unsent`\.

```csharp
public const string EventUnsent = "idx_event_unsent";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.IndexName.JobAttempts'></a>

## IndexName\.JobAttempts Field

The index `idx_job_attempts`\.

```csharp
public const string JobAttempts = "idx_job_attempts";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.IndexName.JobAwaitingApproval'></a>

## IndexName\.JobAwaitingApproval Field

The index `idx_job_awaiting_approval`\.

```csharp
public const string JobAwaitingApproval = "idx_job_awaiting_approval";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.IndexName.JobClaimJob'></a>

## IndexName\.JobClaimJob Field

The index `idx_job_claim_job_id`\.

```csharp
public const string JobClaimJob = "idx_job_claim_job_id";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.IndexName.JobClaimNode'></a>

## IndexName\.JobClaimNode Field

The index `idx_job_claim_node_id`\.

```csharp
public const string JobClaimNode = "idx_job_claim_node_id";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.IndexName.JobClaimOrder'></a>

## IndexName\.JobClaimOrder Field

The index `idx_job_claim_order`\.

```csharp
public const string JobClaimOrder = "idx_job_claim_order";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.IndexName.JobDeliveryToken'></a>

## IndexName\.JobDeliveryToken Field

The index `idx_job_delivery_token_hash`\.

```csharp
public const string JobDeliveryToken = "idx_job_delivery_token_hash";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.IndexName.JobHeld'></a>

## IndexName\.JobHeld Field

The index `idx_job_held`\.

```csharp
public const string JobHeld = "idx_job_held";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.IndexName.JobInterrupted'></a>

## IndexName\.JobInterrupted Field

The index `idx_job_interrupted`\.

```csharp
public const string JobInterrupted = "idx_job_interrupted";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.IndexName.JobLease'></a>

## IndexName\.JobLease Field

The index `idx_job_lease`\.

```csharp
public const string JobLease = "idx_job_lease";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.IndexName.JobMap'></a>

## IndexName\.JobMap Field

The index `idx_job_workflow_id_map_serial`\.

```csharp
public const string JobMap = "idx_job_workflow_id_map_serial";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.IndexName.JobMemo'></a>

## IndexName\.JobMemo Field

The index `idx_job_user_id_memo_key`\.

```csharp
public const string JobMemo = "idx_job_user_id_memo_key";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.IndexName.JobPackage'></a>

## IndexName\.JobPackage Field

The index `idx_job_package_id`\.

```csharp
public const string JobPackage = "idx_job_package_id";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.IndexName.JobRequest'></a>

## IndexName\.JobRequest Field

The index `idx_job_user_id_request_id`\.

```csharp
public const string JobRequest = "idx_job_user_id_request_id";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.IndexName.JobToken'></a>

## IndexName\.JobToken Field

The index `idx_job_job_token_hash`\.

```csharp
public const string JobToken = "idx_job_job_token_hash";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.IndexName.JobUser'></a>

## IndexName\.JobUser Field

The index `idx_job_user_id_created_at`\.

```csharp
public const string JobUser = "idx_job_user_id_created_at";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.IndexName.JobWorkflow'></a>

## IndexName\.JobWorkflow Field

The index `idx_job_workflow_id_step_id`\.

```csharp
public const string JobWorkflow = "idx_job_workflow_id_step_id";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.IndexName.NodeAccessDefault'></a>

## IndexName\.NodeAccessDefault Field

The index `idx_node_access_default`\.

```csharp
public const string NodeAccessDefault = "idx_node_access_default";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.IndexName.NodeAccessNode'></a>

## IndexName\.NodeAccessNode Field

The index `idx_node_access_node_id`\.

```csharp
public const string NodeAccessNode = "idx_node_access_node_id";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.IndexName.NodeAccessUser'></a>

## IndexName\.NodeAccessUser Field

The index `idx_node_access_user_id`\.

```csharp
public const string NodeAccessUser = "idx_node_access_user_id";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.IndexName.NodeSessionNode'></a>

## IndexName\.NodeSessionNode Field

The index `idx_node_session_node_id`\.

```csharp
public const string NodeSessionNode = "idx_node_session_node_id";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.IndexName.NodeUser'></a>

## IndexName\.NodeUser Field

The index `idx_node_user_id`\.

```csharp
public const string NodeUser = "idx_node_user_id";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.IndexName.ServiceStopOpen'></a>

## IndexName\.ServiceStopOpen Field

The index `idx_service_stop_open`\.

```csharp
public const string ServiceStopOpen = "idx_service_stop_open";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.IndexName.WorkflowActive'></a>

## IndexName\.WorkflowActive Field

The index `idx_workflow_active`\.

```csharp
public const string WorkflowActive = "idx_workflow_active";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.IndexName.WorkflowOwner'></a>

## IndexName\.WorkflowOwner Field

The index `idx_workflow_owner_user_id_created_at`\.

```csharp
public const string WorkflowOwner = "idx_workflow_owner_user_id_created_at";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.IndexName.WorkflowRequest'></a>

## IndexName\.WorkflowRequest Field

The index `idx_workflow_owner_user_id_request_id`\.

```csharp
public const string WorkflowRequest = "idx_workflow_owner_user_id_request_id";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.TableName'></a>

## TableName Class

The names of the tables, with their schema\.

```csharp
public static class TableName
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → TableName
### Fields

<a name='DiGi.Node.PostgreSQL.Constants.TableName.AccessTokenNotice'></a>

## TableName\.AccessTokenNotice Field

The access tokens whose creation the owner was told about \(17 §3\.4\)\.

```csharp
public const string AccessTokenNotice = "node.access_token_notice";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.TableName.AiPause'></a>

## TableName\.AiPause Field

The accounts whose AI models are all paused \(19 §7\)\.

```csharp
public const string AiPause = "node.ai_pause";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.TableName.AiPermission'></a>

## TableName\.AiPermission Field

The permissions of the AI subjects \(19 §7\)\.

```csharp
public const string AiPermission = "node.ai_permission";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.TableName.Alarm'></a>

## TableName\.Alarm Field

The alarms of the service that are told to the operator \(17 §3\.6, D92\)\.

```csharp
public const string Alarm = "node.alarm";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.TableName.Artifact'></a>

## TableName\.Artifact Field

The stored artifacts, one row for each content, without an owner\.

```csharp
public const string Artifact = "node.artifact";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.TableName.ArtifactReference'></a>

## TableName\.ArtifactReference Field

What gives an account access to an artifact, one row for each account and artifact\.

```csharp
public const string ArtifactReference = "node.artifact_ref";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.TableName.ArtifactUpload'></a>

## TableName\.ArtifactUpload Field

The unfinished uploads\.

```csharp
public const string ArtifactUpload = "node.artifact_upload";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.TableName.Event'></a>

## TableName\.Event Field

The activity record\.

```csharp
public const string Event = "node.event";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.TableName.Job'></a>

## TableName\.Job Field

The jobs\.

```csharp
public const string Job = "node.job";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.TableName.JobClaim'></a>

## TableName\.JobClaim Field

The claim history of the jobs\.

```csharp
public const string JobClaim = "node.job_claim";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.TableName.JobLog'></a>

## TableName\.JobLog Field

The log lines of the jobs\.

```csharp
public const string JobLog = "node.job_log";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.TableName.MapSerial'></a>

## TableName\.MapSerial Field

The sequence the finished jobs of maps are numbered from\.

```csharp
public const string MapSerial = "node.map_serial";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.TableName.Node'></a>

## TableName\.Node Field

The machines\.

```csharp
public const string Node = "node.node";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.TableName.NodeAccess'></a>

## TableName\.NodeAccess Field

The accounts that may run jobs on a machine\.

```csharp
public const string NodeAccess = "node.node_access";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.TableName.NodeSession'></a>

## TableName\.NodeSession Field

The session tokens of the machines\.

```csharp
public const string NodeSession = "node.node_session";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.TableName.NotificationPreference'></a>

## TableName\.NotificationPreference Field

The notification preferences of the accounts\.

```csharp
public const string NotificationPreference = "node.notification_preference";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.TableName.OrphanedAccount'></a>

## TableName\.OrphanedAccount Field

The accounts that no longer exist and wait for their data to be deleted\.

```csharp
public const string OrphanedAccount = "node.orphaned_account";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.TableName.Package'></a>

## TableName\.Package Field

The script packages\.

```csharp
public const string Package = "node.package";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.TableName.Pairing'></a>

## TableName\.Pairing Field

The pairings in progress\.

```csharp
public const string Pairing = "node.pairing";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.TableName.RunSetup'></a>

## TableName\.RunSetup Field

The saved setups of the users \(25 §6\)\.

```csharp
public const string RunSetup = "node.run_setup";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.TableName.ServiceStop'></a>

## TableName\.ServiceStop Field

The stops of the whole service\.

```csharp
public const string ServiceStop = "node.service_stop";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.TableName.Setting'></a>

## TableName\.Setting Field

The changed values of settings\.

```csharp
public const string Setting = "node.setting";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.TableName.Workflow'></a>

## TableName\.Workflow Field

The workflows\.

```csharp
public const string Workflow = "node.workflow";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Constants.TableName.WorkflowStep'></a>

## TableName\.WorkflowStep Field

The steps of the workflows\.

```csharp
public const string WorkflowStep = "node.workflow_step";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')