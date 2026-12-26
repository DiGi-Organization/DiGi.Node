#### [DiGi\.Node\.PostgreSQL](DiGi.Node.PostgreSQL.Overview.md 'DiGi\.Node\.PostgreSQL\.Overview')

## DiGi\.Node\.PostgreSQL Namespace
### Classes

<a name='DiGi.Node.PostgreSQL.Create'></a>

## Create Class

```csharp
public static class Create
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Create
### Methods

<a name='DiGi.Node.PostgreSQL.Create.Node(thisNpgsql.NpgsqlDataReader)'></a>

## Create\.Node\(this NpgsqlDataReader\) Method

Builds the contract [DiGi\.Node\.Classes\.Node](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.node 'DiGi\.Node\.Classes\.Node') from the current row of `SELECT * FROM node.node`\. The contract carries no key\.

```csharp
public static DiGi.Node.Classes.Node? Node(this Npgsql.NpgsqlDataReader? npgsqlDataReader);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Create.Node(thisNpgsql.NpgsqlDataReader).npgsqlDataReader'></a>

`npgsqlDataReader` [Npgsql\.NpgsqlDataReader](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqldatareader 'Npgsql\.NpgsqlDataReader')

The reader positioned on the row, or null\.

#### Returns
[DiGi\.Node\.Classes\.Node](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.node 'DiGi\.Node\.Classes\.Node')  
The contract of the current row, or null without a reader\.

<a name='DiGi.Node.PostgreSQL.Create.NodeArtifactUpload(thisNpgsql.NpgsqlDataReader)'></a>

## Create\.NodeArtifactUpload\(this NpgsqlDataReader\) Method

Reads an upload from a row of `node.artifact_upload`\.

```csharp
public static DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload? NodeArtifactUpload(this Npgsql.NpgsqlDataReader? npgsqlDataReader);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Create.NodeArtifactUpload(thisNpgsql.NpgsqlDataReader).npgsqlDataReader'></a>

`npgsqlDataReader` [Npgsql\.NpgsqlDataReader](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqldatareader 'Npgsql\.NpgsqlDataReader')

The reader positioned on the row\.

#### Returns
[NodeArtifactUpload](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload 'DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactUpload')  
The upload, or null when there is no reader\.

<a name='DiGi.Node.PostgreSQL.Create.NodeEvent(thisNpgsql.NpgsqlDataReader,bool)'></a>

## Create\.NodeEvent\(this NpgsqlDataReader, bool\) Method

Builds the contract [DiGi\.Node\.Classes\.NodeEvent](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeevent 'DiGi\.Node\.Classes\.NodeEvent') from the current row of a select of `node.event` with the columns `id`, `type`, `severity`, `actor`, `node_id`, `job_id`, `workflow_id`, `data_text` \(the data as text\), `created_at`, `read_at` and `resolved_at`\. The sentence is rendered from the type and the data by [DiGi\.Node\.Query\.NodeEventText\(DiGi\.Node\.Enums\.NodeEventType,System\.String,DiGi\.Node\.Enums\.NodeEventActor\)](https://learn.microsoft.com/en-us/dotnet/api/digi.node.query.nodeeventtext#digi-node-query-nodeeventtext(digi-node-enums-nodeeventtype-system-string-digi-node-enums-nodeeventactor) 'DiGi\.Node\.Query\.NodeEventText\(DiGi\.Node\.Enums\.NodeEventType,System\.String,DiGi\.Node\.Enums\.NodeEventActor\)')\.

```csharp
public static DiGi.Node.Classes.NodeEvent? NodeEvent(this Npgsql.NpgsqlDataReader? npgsqlDataReader, bool forMachine=false);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Create.NodeEvent(thisNpgsql.NpgsqlDataReader,bool).npgsqlDataReader'></a>

`npgsqlDataReader` [Npgsql\.NpgsqlDataReader](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqldatareader 'Npgsql\.NpgsqlDataReader')

The reader positioned on the row, or null\.

<a name='DiGi.Node.PostgreSQL.Create.NodeEvent(thisNpgsql.NpgsqlDataReader,bool).forMachine'></a>

`forMachine` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True to build the event as the machine may see it: without its data, without the read and resolved times, which belong to the account that is told \(04 §3, 17 §7\.3\)\.

#### Returns
[DiGi\.Node\.Classes\.NodeEvent](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeevent 'DiGi\.Node\.Classes\.NodeEvent')  
The new instance, or null without a reader\.

<a name='DiGi.Node.PostgreSQL.Create.NodeJob(thisNpgsql.NpgsqlDataReader,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_)'></a>

## Create\.NodeJob\(this NpgsqlDataReader, Nullable\<DateTimeOffset\>, Nullable\<DateTimeOffset\>\) Method

Builds the contract [DiGi\.Node\.Classes\.NodeJob](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejob 'DiGi\.Node\.Classes\.NodeJob') from the current row of `SELECT * FROM node.job`\.

```csharp
public static DiGi.Node.Classes.NodeJob? NodeJob(this Npgsql.NpgsqlDataReader? npgsqlDataReader, System.Nullable<System.DateTimeOffset> now=null, System.Nullable<System.DateTimeOffset> graceEndsAt=null);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Create.NodeJob(thisNpgsql.NpgsqlDataReader,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_).npgsqlDataReader'></a>

`npgsqlDataReader` [Npgsql\.NpgsqlDataReader](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqldatareader 'Npgsql\.NpgsqlDataReader')

The reader positioned on the row, or null\.

<a name='DiGi.Node.PostgreSQL.Create.NodeJob(thisNpgsql.NpgsqlDataReader,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_).now'></a>

`now` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The time of the database, to give a claim whose lease ran out its derived status; or null to keep the stored status\.

<a name='DiGi.Node.PostgreSQL.Create.NodeJob(thisNpgsql.NpgsqlDataReader,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_).graceEndsAt'></a>

`graceEndsAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The end of the grace after a start of the server, before which no claim reads as interrupted, or null\.

#### Returns
[DiGi\.Node\.Classes\.NodeJob](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejob 'DiGi\.Node\.Classes\.NodeJob')  
The new instance, or null without a reader\.

<a name='DiGi.Node.PostgreSQL.Create.NodeJobPermission(string)'></a>

## Create\.NodeJobPermission\(string\) Method

Reads the stored answer of the AI permissions of a job or a workflow\.

```csharp
public static DiGi.Node.Classes.NodeJobPermission? NodeJobPermission(string? json);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Create.NodeJobPermission(string).json'></a>

`json` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The content of the column `permission`\.

#### Returns
[DiGi\.Node\.Classes\.NodeJobPermission](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobpermission 'DiGi\.Node\.Classes\.NodeJobPermission')  
The record, or null when there is none or it cannot be read\.

<a name='DiGi.Node.PostgreSQL.Create.NodeNotificationPreferencesFromJson(string)'></a>

## Create\.NodeNotificationPreferencesFromJson\(string\) Method

Reads the preferences of `node.notification_preference.preferences`: an object whose names are the numbers of categories and whose values are arrays of the numbers of channels\.

The numbers are kept as they are stored, also those this version of the server has no name for (D63): a stored channel is never dropped.

```csharp
public static System.Collections.Generic.List<DiGi.Node.Classes.NodeNotificationPreference> NodeNotificationPreferencesFromJson(string? json);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Create.NodeNotificationPreferencesFromJson(string).json'></a>

`json` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The stored text, or null\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeNotificationPreference](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodenotificationpreference 'DiGi\.Node\.Classes\.NodeNotificationPreference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The preferences, in the order they are stored; empty when the text is missing or does not have that shape\.

<a name='DiGi.Node.PostgreSQL.Create.NodePackage(thisNpgsql.NpgsqlDataReader)'></a>

## Create\.NodePackage\(this NpgsqlDataReader\) Method

Reads a package from a row that holds the columns `id`, `sha256`, `manifest`, `created_at` and `disabled_at` of the package table\.

The manifest comes from the `jsonb` column, which is for reading only: the signed bytes are those of `manifest_bytes`.

```csharp
public static DiGi.Node.Classes.NodePackage? NodePackage(this Npgsql.NpgsqlDataReader? npgsqlDataReader);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Create.NodePackage(thisNpgsql.NpgsqlDataReader).npgsqlDataReader'></a>

`npgsqlDataReader` [Npgsql\.NpgsqlDataReader](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqldatareader 'Npgsql\.NpgsqlDataReader')

The reader positioned on the row\.

#### Returns
[DiGi\.Node\.Classes\.NodePackage](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepackage 'DiGi\.Node\.Classes\.NodePackage')  
The package, or null when there is no reader\.

<a name='DiGi.Node.PostgreSQL.Create.NodePairing(thisNpgsql.NpgsqlDataReader)'></a>

## Create\.NodePairing\(this NpgsqlDataReader\) Method

Builds the contract [DiGi\.Node\.Classes\.NodePairing](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepairing 'DiGi\.Node\.Classes\.NodePairing') from the current row of `SELECT * FROM node.pairing`\.

```csharp
public static DiGi.Node.Classes.NodePairing? NodePairing(this Npgsql.NpgsqlDataReader? npgsqlDataReader);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Create.NodePairing(thisNpgsql.NpgsqlDataReader).npgsqlDataReader'></a>

`npgsqlDataReader` [Npgsql\.NpgsqlDataReader](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqldatareader 'Npgsql\.NpgsqlDataReader')

The reader positioned on the row, or null\.

#### Returns
[DiGi\.Node\.Classes\.NodePairing](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepairing 'DiGi\.Node\.Classes\.NodePairing')  
The contract of the current row, or null without a reader\.

<a name='DiGi.Node.PostgreSQL.Create.NodePostgreSQLConverterManager(string)'></a>

## Create\.NodePostgreSQLConverterManager\(string\) Method

Creates the converter manager from the connection file in [directory](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Create.NodePostgreSQLConverterManager(string).directory 'DiGi\.Node\.PostgreSQL\.Create\.NodePostgreSQLConverterManager\(string\)\.directory'), or in the folder of this assembly when none is given\.

A WebAPI extension passes its own folder. The service host loads every extension into one load context, so a shared assembly is loaded once, from the first extension folder that ships it - which need not be the folder that holds the configuration (DiGi-Organization/DiGi.User.WebAPI#12).

```csharp
public static DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverterManager? NodePostgreSQLConverterManager(string? directory=null);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Create.NodePostgreSQLConverterManager(string).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The directory that holds the connection file; null uses the directory of this assembly\.

#### Returns
[NodePostgreSQLConverterManager](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverterManager 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverterManager')  
The manager, holding no converter without the file; null when the directory does not exist\.

<a name='DiGi.Node.PostgreSQL.Create.NodeRunEstimate(string)'></a>

## Create\.NodeRunEstimate\(string\) Method

Reads the stored estimate of a job or a workflow\.

```csharp
public static DiGi.Node.Classes.NodeRunEstimate? NodeRunEstimate(string? json);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Create.NodeRunEstimate(string).json'></a>

`json` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The content of the column `estimate`\.

#### Returns
[DiGi\.Node\.Classes\.NodeRunEstimate](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.noderunestimate 'DiGi\.Node\.Classes\.NodeRunEstimate')  
The estimate, or null when there is none or it cannot be read\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_AccessTokenNotice(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_AccessTokenNotice\(this NpgsqlConnection, int, CancellationToken\) Method

Creates the table `node.access_token_notice` where it is missing\. It runs inside the transaction [TablesAsync\(this NpgsqlConnection, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Create.TablesAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Create\.TablesAsync\(this Npgsql\.NpgsqlConnection, int, System\.Threading\.CancellationToken\)') holds\.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_AccessTokenNotice(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_AccessTokenNotice(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_AccessTokenNotice(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_AccessTokenNotice(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the command ran, false without a connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_AiPause(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_AiPause\(this NpgsqlConnection, int, CancellationToken\) Method

Creates the table `node.ai_pause` where it is missing\. It runs inside the transaction [TablesAsync\(this NpgsqlConnection, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Create.TablesAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Create\.TablesAsync\(this Npgsql\.NpgsqlConnection, int, System\.Threading\.CancellationToken\)') holds\.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_AiPause(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_AiPause(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_AiPause(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_AiPause(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the command ran, false without a connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_AiPermission(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_AiPermission\(this NpgsqlConnection, int, CancellationToken\) Method

Creates the table `node.ai_permission` where it is missing\. It runs inside the transaction [TablesAsync\(this NpgsqlConnection, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Create.TablesAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Create\.TablesAsync\(this Npgsql\.NpgsqlConnection, int, System\.Threading\.CancellationToken\)') holds\.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_AiPermission(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_AiPermission(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_AiPermission(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_AiPermission(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the command ran, false without a connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_Alarm(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_Alarm\(this NpgsqlConnection, int, CancellationToken\) Method

Creates the table `node.alarm` and its indexes where they are missing\. It runs inside the transaction [TablesAsync\(this NpgsqlConnection, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Create.TablesAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Create\.TablesAsync\(this Npgsql\.NpgsqlConnection, int, System\.Threading\.CancellationToken\)') holds\.

One row per alarm (17 §3.6, D92): its key, how important it is, when it was raised and when it was over, and its data (the text and the name of the machine or step, never a job's input, result or log). A unique index allows one open alarm for each key, so an alarm that is open cannot be raised again.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_Alarm(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_Alarm(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_Alarm(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_Alarm(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the command ran, false without a connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_Artifact(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_Artifact\(this NpgsqlConnection, int, CancellationToken\) Method

Creates the table `node.artifact` where it is missing\. It runs inside the transaction [TablesAsync\(this NpgsqlConnection, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Create.TablesAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Create\.TablesAsync\(this Npgsql\.NpgsqlConnection, int, System\.Threading\.CancellationToken\)') holds\.

The id names the file of the artifact, so the table takes nothing but 64 lower-case hexadecimal digits.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_Artifact(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_Artifact(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_Artifact(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_Artifact(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the command ran, false without a connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_ArtifactReference(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_ArtifactReference\(this NpgsqlConnection, int, CancellationToken\) Method

Creates the table `node.artifact_ref` and its indexes where they are missing\. It runs inside the transaction [TablesAsync\(this NpgsqlConnection, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Create.TablesAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Create\.TablesAsync\(this Npgsql\.NpgsqlConnection, int, System\.Threading\.CancellationToken\)') holds\.

The foreign key keeps an artifact from being deleted while an account still refers to it, also when the reference is made at the same moment.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_ArtifactReference(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_ArtifactReference(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_ArtifactReference(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_ArtifactReference(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the command ran, false without a connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_ArtifactUpload(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_ArtifactUpload\(this NpgsqlConnection, int, CancellationToken\) Method

Creates the table `node.artifact_upload` and its indexes where they are missing\. It runs inside the transaction [TablesAsync\(this NpgsqlConnection, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Create.TablesAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Create\.TablesAsync\(this Npgsql\.NpgsqlConnection, int, System\.Threading\.CancellationToken\)') holds\.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_ArtifactUpload(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_ArtifactUpload(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_ArtifactUpload(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_ArtifactUpload(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the command ran, false without a connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_Event(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_Event\(this NpgsqlConnection, int, CancellationToken\) Method

Creates the table `node.event` and its indexes where they are missing\. It runs inside the transaction [TablesAsync\(this NpgsqlConnection, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Create.TablesAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Create\.TablesAsync\(this Npgsql\.NpgsqlConnection, int, System\.Threading\.CancellationToken\)') holds\.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_Event(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_Event(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_Event(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_Event(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the command ran, false without a connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_Job(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_Job\(this NpgsqlConnection, int, CancellationToken\) Method

Creates the table `node.job` and its indexes where they are missing\. It runs inside the transaction [TablesAsync\(this NpgsqlConnection, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Create.TablesAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Create\.TablesAsync\(this Npgsql\.NpgsqlConnection, int, System\.Threading\.CancellationToken\)') holds\.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_Job(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_Job(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_Job(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_Job(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the command ran, false without a connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_JobClaim(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_JobClaim\(this NpgsqlConnection, int, CancellationToken\) Method

Creates the table `node.job_claim` and its indexes where they are missing\. It runs inside the transaction [TablesAsync\(this NpgsqlConnection, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Create.TablesAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Create\.TablesAsync\(this Npgsql\.NpgsqlConnection, int, System\.Threading\.CancellationToken\)') holds\.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_JobClaim(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_JobClaim(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_JobClaim(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_JobClaim(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the command ran, false without a connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_JobLog(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_JobLog\(this NpgsqlConnection, int, CancellationToken\) Method

Creates the table `node.job_log` and its indexes where they are missing\. It runs inside the transaction [TablesAsync\(this NpgsqlConnection, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Create.TablesAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Create\.TablesAsync\(this Npgsql\.NpgsqlConnection, int, System\.Threading\.CancellationToken\)') holds\.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_JobLog(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_JobLog(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_JobLog(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_JobLog(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the command ran, false without a connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_Node(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_Node\(this NpgsqlConnection, int, CancellationToken\) Method

Creates the table `node.node` and its indexes where they are missing\. It runs inside the transaction [TablesAsync\(this NpgsqlConnection, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Create.TablesAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Create\.TablesAsync\(this Npgsql\.NpgsqlConnection, int, System\.Threading\.CancellationToken\)') holds\.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_Node(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_Node(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_Node(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_Node(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the command ran, false without a connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_NodeAccess(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_NodeAccess\(this NpgsqlConnection, int, CancellationToken\) Method

Creates the table `node.node_access` and its indexes where they are missing\. It runs inside the transaction [TablesAsync\(this NpgsqlConnection, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Create.TablesAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Create\.TablesAsync\(this Npgsql\.NpgsqlConnection, int, System\.Threading\.CancellationToken\)') holds\.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_NodeAccess(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_NodeAccess(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_NodeAccess(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_NodeAccess(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the command ran, false without a connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_NodeSession(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_NodeSession\(this NpgsqlConnection, int, CancellationToken\) Method

Creates the table `node.node_session` and its indexes where they are missing\. It runs inside the transaction [TablesAsync\(this NpgsqlConnection, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Create.TablesAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Create\.TablesAsync\(this Npgsql\.NpgsqlConnection, int, System\.Threading\.CancellationToken\)') holds\.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_NodeSession(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_NodeSession(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_NodeSession(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_NodeSession(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the command ran, false without a connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_NotificationPreference(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_NotificationPreference\(this NpgsqlConnection, int, CancellationToken\) Method

Creates the table `node.notification_preference` and its indexes where they are missing\. It runs inside the transaction [TablesAsync\(this NpgsqlConnection, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Create.TablesAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Create\.TablesAsync\(this Npgsql\.NpgsqlConnection, int, System\.Threading\.CancellationToken\)') holds\.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_NotificationPreference(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_NotificationPreference(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_NotificationPreference(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_NotificationPreference(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the command ran, false without a connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_OrphanedAccount(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_OrphanedAccount\(this NpgsqlConnection, int, CancellationToken\) Method

Creates the table `node.orphaned_account` and its indexes where they are missing\. It runs inside the transaction [TablesAsync\(this NpgsqlConnection, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Create.TablesAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Create\.TablesAsync\(this Npgsql\.NpgsqlConnection, int, System\.Threading\.CancellationToken\)') holds\.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_OrphanedAccount(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_OrphanedAccount(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_OrphanedAccount(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_OrphanedAccount(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the command ran, false without a connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_Package(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_Package\(this NpgsqlConnection, int, CancellationToken\) Method

Creates the table `node.package` and its indexes where they are missing\. It runs inside the transaction [TablesAsync\(this NpgsqlConnection, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Create.TablesAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Create\.TablesAsync\(this Npgsql\.NpgsqlConnection, int, System\.Threading\.CancellationToken\)') holds\.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_Package(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_Package(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_Package(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_Package(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the command ran, false without a connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_Pairing(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_Pairing\(this NpgsqlConnection, int, CancellationToken\) Method

Creates the table `node.pairing` and its indexes where they are missing\. It runs inside the transaction [TablesAsync\(this NpgsqlConnection, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Create.TablesAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Create\.TablesAsync\(this Npgsql\.NpgsqlConnection, int, System\.Threading\.CancellationToken\)') holds\.

A database created before the column `hardware` gains it here.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_Pairing(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_Pairing(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_Pairing(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_Pairing(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the command ran, false without a connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_RunSetup(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_RunSetup\(this NpgsqlConnection, int, CancellationToken\) Method

Creates the table `node.run_setup` where it is missing\. It runs inside the transaction [TablesAsync\(this NpgsqlConnection, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Create.TablesAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Create\.TablesAsync\(this Npgsql\.NpgsqlConnection, int, System\.Threading\.CancellationToken\)') holds\.

The size of `parameters` is checked by the service on the bytes that were sent, not here: the stored text of `jsonb` is longer.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_RunSetup(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_RunSetup(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_RunSetup(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_RunSetup(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the command ran, false without a connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_ServiceStop(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_ServiceStop\(this NpgsqlConnection, int, CancellationToken\) Method

Creates the table `node.service_stop` and its indexes where they are missing\. It runs inside the transaction [TablesAsync\(this NpgsqlConnection, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Create.TablesAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Create\.TablesAsync\(this Npgsql\.NpgsqlConnection, int, System\.Threading\.CancellationToken\)') holds\.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_ServiceStop(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_ServiceStop(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_ServiceStop(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_ServiceStop(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the command ran, false without a connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_Setting(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_Setting\(this NpgsqlConnection, int, CancellationToken\) Method

Creates the table `node.setting` and its indexes where they are missing\. It runs inside the transaction [TablesAsync\(this NpgsqlConnection, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Create.TablesAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Create\.TablesAsync\(this Npgsql\.NpgsqlConnection, int, System\.Threading\.CancellationToken\)') holds\.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_Setting(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_Setting(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_Setting(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_Setting(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the command ran, false without a connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_Workflow(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_Workflow\(this NpgsqlConnection, int, CancellationToken\) Method

Creates the table `node.workflow` and its indexes where they are missing\. It runs inside the transaction [TablesAsync\(this NpgsqlConnection, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Create.TablesAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Create\.TablesAsync\(this Npgsql\.NpgsqlConnection, int, System\.Threading\.CancellationToken\)') holds\.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_Workflow(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_Workflow(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_Workflow(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_Workflow(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the command ran, false without a connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_WorkflowStep(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_WorkflowStep\(this NpgsqlConnection, int, CancellationToken\) Method

Creates the table `node.workflow_step` where it is missing\. It runs inside the transaction [TablesAsync\(this NpgsqlConnection, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Create.TablesAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Create\.TablesAsync\(this Npgsql\.NpgsqlConnection, int, System\.Threading\.CancellationToken\)') holds\.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_WorkflowStep(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_WorkflowStep(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_WorkflowStep(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Create.TableAsync_WorkflowStep(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the command ran, false without a connection\.

<a name='DiGi.Node.PostgreSQL.Create.TablesAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TablesAsync\(this NpgsqlConnection, int, CancellationToken\) Method

Creates the tables and indexes of the schema `node` where they are missing\. The database and the schema are made by the setup script\.

A complete schema is found with one read and nothing is changed: `CREATE INDEX IF NOT EXISTS` locks its table even when the index exists, which would hold up every claim.

```csharp
public static System.Threading.Tasks.Task<bool> TablesAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Create.TablesAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Create.TablesAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Create.TablesAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the tables exist, false without a connection\.

<a name='DiGi.Node.PostgreSQL.Modify'></a>

## Modify Class

```csharp
public static class Modify
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Modify
### Methods

<a name='DiGi.Node.PostgreSQL.Modify.AbandonNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,bool,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken)'></a>

## Modify\.AbandonNodeJobAsync\(this NpgsqlConnection, Guid, Guid, Guid, NodeJobReason, bool, NodeJobMeasures, int, CancellationToken\) Method

Records that a machine gives up a job for now or for good: at a shutdown, sleep, exit or update, or to hand it back \(16 §3, §6\.3\)\.

The job becomes interrupted at once, so its resume window starts without waiting for the lease. A job that may not run again and whose worker is gone expires at once. A hand-back returns a job that may run again to the queue without counting the attempt; a cancel in progress wins.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeTransitionResult> AbandonNodeJobAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid nodeId, System.Guid jobId, System.Guid claimId, DiGi.Node.Enums.NodeJobReason nodeJobReason, bool workerAlive, DiGi.Node.Classes.NodeJobMeasures? nodeJobMeasures, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.AbandonNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,bool,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.AbandonNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,bool,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine that holds the claim\.

<a name='DiGi.Node.PostgreSQL.Modify.AbandonNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,bool,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Modify.AbandonNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,bool,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).claimId'></a>

`claimId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The claim of the machine\.

<a name='DiGi.Node.PostgreSQL.Modify.AbandonNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,bool,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).nodeJobReason'></a>

`nodeJobReason` [DiGi\.Node\.Enums\.NodeJobReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobreason 'DiGi\.Node\.Enums\.NodeJobReason')

Why the machine gives it up\.

<a name='DiGi.Node.PostgreSQL.Modify.AbandonNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,bool,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).workerAlive'></a>

`workerAlive` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True when the worker still exists and can go on\.

<a name='DiGi.Node.PostgreSQL.Modify.AbandonNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,bool,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).nodeJobMeasures'></a>

`nodeJobMeasures` [DiGi\.Node\.Classes\.NodeJobMeasures](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobmeasures 'DiGi\.Node\.Classes\.NodeJobMeasures')

What the job used so far, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.AbandonNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,bool,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.AbandonNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,bool,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeTransitionResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeTransitionResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeTransitionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the change, and the job after it\.

<a name='DiGi.Node.PostgreSQL.Modify.AcknowledgeNodeJobCancellationAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken)'></a>

## Modify\.AcknowledgeNodeJobCancellationAsync\(this NpgsqlConnection, Guid, Guid, Guid, NodeJobReason, NodeJobMeasures, int, CancellationToken\) Method

Records that a machine stopped the worker of a job: the confirmation of a cancel or a hand\-back, or a cancel made at the machine \(04 §5\)\. It is taken for the current claim also after its lease lapsed and the job reads interrupted\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeTransitionResult> AcknowledgeNodeJobCancellationAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid nodeId, System.Guid jobId, System.Guid claimId, DiGi.Node.Enums.NodeJobReason nodeJobReason, DiGi.Node.Classes.NodeJobMeasures? nodeJobMeasures, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.AcknowledgeNodeJobCancellationAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.AcknowledgeNodeJobCancellationAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine that holds the claim\.

<a name='DiGi.Node.PostgreSQL.Modify.AcknowledgeNodeJobCancellationAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Modify.AcknowledgeNodeJobCancellationAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).claimId'></a>

`claimId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The claim of the machine\.

<a name='DiGi.Node.PostgreSQL.Modify.AcknowledgeNodeJobCancellationAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).nodeJobReason'></a>

`nodeJobReason` [DiGi\.Node\.Enums\.NodeJobReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobreason 'DiGi\.Node\.Enums\.NodeJobReason')

Why the machine stopped it when nothing asked for it, such as at the machine\.

<a name='DiGi.Node.PostgreSQL.Modify.AcknowledgeNodeJobCancellationAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).nodeJobMeasures'></a>

`nodeJobMeasures` [DiGi\.Node\.Classes\.NodeJobMeasures](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobmeasures 'DiGi\.Node\.Classes\.NodeJobMeasures')

What the job used, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.AcknowledgeNodeJobCancellationAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.AcknowledgeNodeJobCancellationAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeTransitionResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeTransitionResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeTransitionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the change, and the job after it\.

<a name='DiGi.Node.PostgreSQL.Modify.AddNodeAiRulesAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodePermissionRule_,int,System.Threading.CancellationToken)'></a>

## Modify\.AddNodeAiRulesAsync\(this NpgsqlConnection, NodeUser, NodePermissionSubject, Nullable\<Guid\>, string, IEnumerable\<NodePermissionRule\>, int, CancellationToken\) Method

Adds the rules "Always allow" makes to the permissions of a subject, replacing a rule about the same, and leaves a
Security event \(19 §5\)\.

```csharp
public static System.Threading.Tasks.Task<bool> AddNodeAiRulesAsync(this Npgsql.NpgsqlConnection npgsqlConnection, DiGi.Node.Classes.NodeUser nodeUser, DiGi.Node.Enums.NodePermissionSubject nodePermissionSubject, System.Nullable<System.Guid> accessTokenId, string? tokenName, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.NodePermissionRule> nodePermissionRules, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.AddNodeAiRulesAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodePermissionRule_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, inside a transaction that holds the lock of the account\.

<a name='DiGi.Node.PostgreSQL.Modify.AddNodeAiRulesAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodePermissionRule_,int,System.Threading.CancellationToken).nodeUser'></a>

`nodeUser` [DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')

The account\.

<a name='DiGi.Node.PostgreSQL.Modify.AddNodeAiRulesAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodePermissionRule_,int,System.Threading.CancellationToken).nodePermissionSubject'></a>

`nodePermissionSubject` [DiGi\.Node\.Enums\.NodePermissionSubject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodepermissionsubject 'DiGi\.Node\.Enums\.NodePermissionSubject')

The kind of the subject\.

<a name='DiGi.Node.PostgreSQL.Modify.AddNodeAiRulesAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodePermissionRule_,int,System.Threading.CancellationToken).accessTokenId'></a>

`accessTokenId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The access token, or null for the AI Assistant\.

<a name='DiGi.Node.PostgreSQL.Modify.AddNodeAiRulesAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodePermissionRule_,int,System.Threading.CancellationToken).tokenName'></a>

`tokenName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the token, for the event\.

<a name='DiGi.Node.PostgreSQL.Modify.AddNodeAiRulesAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodePermissionRule_,int,System.Threading.CancellationToken).nodePermissionRules'></a>

`nodePermissionRules` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Node\.Classes\.NodePermissionRule](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepermissionrule 'DiGi\.Node\.Classes\.NodePermissionRule')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The new rules\.

<a name='DiGi.Node.PostgreSQL.Modify.AddNodeAiRulesAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodePermissionRule_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.AddNodeAiRulesAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodePermissionRule_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
False when the saved permissions cannot be read or would hold too many rules\.

<a name='DiGi.Node.PostgreSQL.Modify.AdvanceNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles,System.Func_DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Collections.Generic.List_System.Guid__,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,int,System.Threading.CancellationToken)'></a>

## Modify\.AdvanceNodeWorkflowAsync\(this NpgsqlConnection, Guid, NodeWorkflowFiles, Func\<PackageManifest,NodeJobTarget,List\<Guid\>\>, Nullable\<int\>, IEnumerable\<PackageManifest\>, int, CancellationToken\) Method

Does everything a running workflow is ready for \(18 §5\.3–5\.5\): it ends finished steps, applies their failure limits and the deadline, makes the jobs of steps that became ready, and ends the workflow\.

It reads what is stored and repeats nothing, so it may be called at any time and as often as wanted: after a job ended, and by the timer for whatever was missed. When the answer names a collection, take it apart, add its elements to [nodeWorkflowFiles](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Modify.AdvanceNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles,System.Func_DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Collections.Generic.List_System.Guid__,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,int,System.Threading.CancellationToken).nodeWorkflowFiles 'DiGi\.Node\.PostgreSQL\.Modify\.AdvanceNodeWorkflowAsync\(this Npgsql\.NpgsqlConnection, System\.Guid, DiGi\.Node\.PostgreSQL\.Classes\.NodeWorkflowFiles, System\.Func\<DiGi\.Node\.Classes\.PackageManifest,DiGi\.Node\.Enums\.NodeJobTarget,System\.Collections\.Generic\.List\<System\.Guid\>\>, System\.Nullable\<int\>, System\.Collections\.Generic\.IEnumerable\<DiGi\.Node\.Classes\.PackageManifest\>, int, System\.Threading\.CancellationToken\)\.nodeWorkflowFiles') and call again.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeWorkflowAdvanceResult> AdvanceNodeWorkflowAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid workflowId, DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles? nodeWorkflowFiles, System.Func<DiGi.Node.Classes.PackageManifest?,DiGi.Node.Enums.NodeJobTarget,System.Collections.Generic.List<System.Guid>>? func_PreferredNodeIds=null, System.Nullable<int> minimumWindowsBuild=null, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.PackageManifest>? packageManifests_ServerStep=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.AdvanceNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles,System.Func_DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Collections.Generic.List_System.Guid__,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.AdvanceNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles,System.Func_DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Collections.Generic.List_System.Guid__,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.PostgreSQL.Modify.AdvanceNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles,System.Func_DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Collections.Generic.List_System.Guid__,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,int,System.Threading.CancellationToken).nodeWorkflowFiles'></a>

`nodeWorkflowFiles` [NodeWorkflowFiles](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles 'DiGi\.Node\.PostgreSQL\.Classes\.NodeWorkflowFiles')

The files of the artifacts\.

<a name='DiGi.Node.PostgreSQL.Modify.AdvanceNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles,System.Func_DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Collections.Generic.List_System.Guid__,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,int,System.Threading.CancellationToken).func_PreferredNodeIds'></a>

`func_PreferredNodeIds` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[DiGi\.Node\.Enums\.NodeJobTarget](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobtarget 'DiGi\.Node\.Enums\.NodeJobTarget')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')

Ranks the machines of the account for the head start of a single job, or null for none\.

<a name='DiGi.Node.PostgreSQL.Modify.AdvanceNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles,System.Func_DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Collections.Generic.List_System.Guid__,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,int,System.Threading.CancellationToken).minimumWindowsBuild'></a>

`minimumWindowsBuild` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The oldest Windows build that may run jobs, or null for no minimum\.

<a name='DiGi.Node.PostgreSQL.Modify.AdvanceNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles,System.Func_DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Collections.Generic.List_System.Guid__,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,int,System.Threading.CancellationToken).packageManifests_ServerStep'></a>

`packageManifests_ServerStep` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The steps this server itself can run \(18 §7\), or null for none\. The answer names those that are ready\.

<a name='DiGi.Node.PostgreSQL.Modify.AdvanceNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles,System.Func_DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Collections.Generic.List_System.Guid__,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.AdvanceNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles,System.Func_DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Collections.Generic.List_System.Guid__,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeWorkflowAdvanceResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeWorkflowAdvanceResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeWorkflowAdvanceResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What changed\. The status is Undefined when nothing could be done, for example while the service is stopped\.

<a name='DiGi.Node.PostgreSQL.Modify.ApproveNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Classes.PackageManifest,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,System.Nullable_int_,int,System.Threading.CancellationToken)'></a>

## Modify\.ApproveNodeJobAsync\(this NpgsqlConnection, Guid, NodeUser, NodeJobTarget, Nullable\<Guid\>, PackageManifest, IReadOnlyList\<Guid\>, IReadOnlyList\<Guid\>, bool, Nullable\<int\>, int, CancellationToken\) Method

The user's Run for a job of an AI model that waits \(19 §5\): the pause switch, the permissions and the limits are checked
again, so an action that is now denied stays denied\. The caller has checked access to the machines and fit\.

```csharp
public static System.Threading.Tasks.Task<(DiGi.Node.PostgreSQL.Enums.NodeAiOutcome Outcome,System.Nullable<System.Guid> PreferredNodeId)> ApproveNodeJobAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid jobId, DiGi.Node.Classes.NodeUser? nodeUser, DiGi.Node.Enums.NodeJobTarget nodeJobTarget, System.Nullable<System.Guid> nodeId, DiGi.Node.Classes.PackageManifest? packageManifest, System.Collections.Generic.IReadOnlyList<System.Guid>? nodeIds, System.Collections.Generic.IReadOnlyList<System.Guid>? preferredNodeIds, bool isAlways, System.Nullable<int> minimumWindowsBuild=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.ApproveNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Classes.PackageManifest,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,System.Nullable_int_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Modify.ApproveNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Classes.PackageManifest,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,System.Nullable_int_,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Modify.ApproveNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Classes.PackageManifest,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,System.Nullable_int_,int,System.Threading.CancellationToken).nodeUser'></a>

`nodeUser` [DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')

The account\.

<a name='DiGi.Node.PostgreSQL.Modify.ApproveNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Classes.PackageManifest,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,System.Nullable_int_,int,System.Threading.CancellationToken).nodeJobTarget'></a>

`nodeJobTarget` [DiGi\.Node\.Enums\.NodeJobTarget](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobtarget 'DiGi\.Node\.Enums\.NodeJobTarget')

The target to run it with\.

<a name='DiGi.Node.PostgreSQL.Modify.ApproveNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Classes.PackageManifest,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,System.Nullable_int_,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The machine, with the target Node\.

<a name='DiGi.Node.PostgreSQL.Modify.ApproveNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Classes.PackageManifest,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,System.Nullable_int_,int,System.Threading.CancellationToken).packageManifest'></a>

`packageManifest` [DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')

The script of the job\.

<a name='DiGi.Node.PostgreSQL.Modify.ApproveNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Classes.PackageManifest,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,System.Nullable_int_,int,System.Threading.CancellationToken).nodeIds'></a>

`nodeIds` [System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

The machines it may go to\.

<a name='DiGi.Node.PostgreSQL.Modify.ApproveNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Classes.PackageManifest,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,System.Nullable_int_,int,System.Threading.CancellationToken).preferredNodeIds'></a>

`preferredNodeIds` [System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

The machines that get a head start\.

<a name='DiGi.Node.PostgreSQL.Modify.ApproveNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Classes.PackageManifest,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,System.Nullable_int_,int,System.Threading.CancellationToken).isAlways'></a>

`isAlways` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether to allow the same from now on; the caller has checked that the session is fresh\.

<a name='DiGi.Node.PostgreSQL.Modify.ApproveNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Classes.PackageManifest,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,System.Nullable_int_,int,System.Threading.CancellationToken).minimumWindowsBuild'></a>

`minimumWindowsBuild` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The oldest Windows build that gets jobs, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.ApproveNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Classes.PackageManifest,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,System.Nullable_int_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.ApproveNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Classes.PackageManifest,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,System.Nullable_int_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[NodeAiOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeAiOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeAiOutcome')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What happened, and the machine with a head start\.

<a name='DiGi.Node.PostgreSQL.Modify.ApproveNodePairingAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodePairing,DiGi.Node.Classes.NodeUser,string,System.Nullable_System.Guid_,int,System.Threading.CancellationToken)'></a>

## Modify\.ApproveNodePairingAsync\(this NpgsqlConnection, NodePairing, NodeUser, string, Nullable\<Guid\>, int, CancellationToken\) Method

Approves a pairing and creates the machine it names, in one transaction: the owner row of the account that approved, the optional replacement of one of its machines, and the marking of the pairing row that the tray's poll reads \(04 §2\)\.

A replacement (D118) hands the old machine's name, its recorded history and every active grant over to the new machine, revokes the old machine and cancels the jobs that name it, as a deletion would. The approver's own grant is renewed rather than moved, and keeps the account's default machine. Nothing is handed over without [replaceNodeId](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Modify.ApproveNodePairingAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodePairing,DiGi.Node.Classes.NodeUser,string,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).replaceNodeId 'DiGi\.Node\.PostgreSQL\.Modify\.ApproveNodePairingAsync\(this Npgsql\.NpgsqlConnection, DiGi\.Node\.Classes\.NodePairing, DiGi\.Node\.Classes\.NodeUser, string, System\.Nullable\<System\.Guid\>, int, System\.Threading\.CancellationToken\)\.replaceNodeId'), and no approval given at the old machine travels: the new machine takes no other account's jobs until somebody at it approves them again (15 §3.1).

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeApproveResult> ApproveNodePairingAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, DiGi.Node.Classes.NodePairing? nodePairing, DiGi.Node.Classes.NodeUser? nodeUser, string? name, System.Nullable<System.Guid> replaceNodeId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.ApproveNodePairingAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodePairing,DiGi.Node.Classes.NodeUser,string,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.ApproveNodePairingAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodePairing,DiGi.Node.Classes.NodeUser,string,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).nodePairing'></a>

`nodePairing` [DiGi\.Node\.Classes\.NodePairing](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepairing 'DiGi\.Node\.Classes\.NodePairing')

The pairing row as it was read: its device code hash, machine name, key and reported hardware\.

<a name='DiGi.Node.PostgreSQL.Modify.ApproveNodePairingAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodePairing,DiGi.Node.Classes.NodeUser,string,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).nodeUser'></a>

`nodeUser` [DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')

The account that approves\.

<a name='DiGi.Node.PostgreSQL.Modify.ApproveNodePairingAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodePairing,DiGi.Node.Classes.NodeUser,string,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name the user gives the machine, or null for the machine name; at a replacement without a name the old machine's name is kept\.

<a name='DiGi.Node.PostgreSQL.Modify.ApproveNodePairingAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodePairing,DiGi.Node.Classes.NodeUser,string,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).replaceNodeId'></a>

`replaceNodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The machine of the caller that the new one takes the place of, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.ApproveNodePairingAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodePairing,DiGi.Node.Classes.NodeUser,string,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.ApproveNodePairingAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodePairing,DiGi.Node.Classes.NodeUser,string,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeApproveResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeApproveResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeApproveResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the approval, with the id of the new machine when there is one\.

<a name='DiGi.Node.PostgreSQL.Modify.ApproveNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.PackageManifest_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,bool,int,System.Threading.CancellationToken)'></a>

## Modify\.ApproveNodeWorkflowAsync\(this NpgsqlConnection, Guid, NodeUser, NodeJobTarget, Nullable\<Guid\>, IReadOnlyList\<PackageManifest\>, IReadOnlyList\<Guid\>, bool, bool, int, CancellationToken\) Method

The user's Run for a workflow of an AI model that waits \(19 §5\)\. As for a job, everything is checked again\. A step that
writes shared data may do so afterwards when the permissions ask about it, which this answers\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Enums.NodeAiOutcome> ApproveNodeWorkflowAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid workflowId, DiGi.Node.Classes.NodeUser? nodeUser, DiGi.Node.Enums.NodeJobTarget nodeJobTarget, System.Nullable<System.Guid> nodeId, System.Collections.Generic.IReadOnlyList<DiGi.Node.Classes.PackageManifest>? packageManifests, System.Collections.Generic.IReadOnlyList<System.Guid>? nodeIds, bool isSharedData, bool isAlways, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.ApproveNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.PackageManifest_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,bool,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Modify.ApproveNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.PackageManifest_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,bool,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.PostgreSQL.Modify.ApproveNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.PackageManifest_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,bool,int,System.Threading.CancellationToken).nodeUser'></a>

`nodeUser` [DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')

The account\.

<a name='DiGi.Node.PostgreSQL.Modify.ApproveNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.PackageManifest_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,bool,int,System.Threading.CancellationToken).nodeJobTarget'></a>

`nodeJobTarget` [DiGi\.Node\.Enums\.NodeJobTarget](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobtarget 'DiGi\.Node\.Enums\.NodeJobTarget')

The target to run it with\.

<a name='DiGi.Node.PostgreSQL.Modify.ApproveNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.PackageManifest_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,bool,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The machine, with the target Node\.

<a name='DiGi.Node.PostgreSQL.Modify.ApproveNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.PackageManifest_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,bool,int,System.Threading.CancellationToken).packageManifests'></a>

`packageManifests` [System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

The scripts its steps run on machines\.

<a name='DiGi.Node.PostgreSQL.Modify.ApproveNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.PackageManifest_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,bool,int,System.Threading.CancellationToken).nodeIds'></a>

`nodeIds` [System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

The machines its jobs may go to\.

<a name='DiGi.Node.PostgreSQL.Modify.ApproveNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.PackageManifest_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,bool,int,System.Threading.CancellationToken).isSharedData'></a>

`isSharedData` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether it has a step that writes shared data and the account may write it\.

<a name='DiGi.Node.PostgreSQL.Modify.ApproveNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.PackageManifest_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,bool,int,System.Threading.CancellationToken).isAlways'></a>

`isAlways` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether to allow the same from now on; the caller has checked that the session is fresh\.

<a name='DiGi.Node.PostgreSQL.Modify.ApproveNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.PackageManifest_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,bool,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.ApproveNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.PackageManifest_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,bool,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeAiOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeAiOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeAiOutcome')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What happened\.

<a name='DiGi.Node.PostgreSQL.Modify.CancelNodeAiJobsAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_DiGi.Node.Enums.NodeJobCreator_,System.Nullable_System.Guid_,bool,DiGi.Node.Enums.NodeJobReason,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken)'></a>

## Modify\.CancelNodeAiJobsAsync\(this NpgsqlConnection, int, Nullable\<NodeJobCreator\>, Nullable\<Guid\>, bool, NodeJobReason, NodeEventActor, int, CancellationToken\) Method

Cancels jobs and workflows AI models started: those of one subject or of all, only the waiting ones or every unfinished one\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<System.Guid>?> CancelNodeAiJobsAsync(this Npgsql.NpgsqlConnection npgsqlConnection, int userId, System.Nullable<DiGi.Node.Enums.NodeJobCreator> nodeJobCreator, System.Nullable<System.Guid> accessTokenId, bool isWaitingOnly, DiGi.Node.Enums.NodeJobReason nodeJobReason, DiGi.Node.Enums.NodeEventActor nodeEventActor, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.CancelNodeAiJobsAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_DiGi.Node.Enums.NodeJobCreator_,System.Nullable_System.Guid_,bool,DiGi.Node.Enums.NodeJobReason,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, inside a transaction that holds the lock of the account\.

<a name='DiGi.Node.PostgreSQL.Modify.CancelNodeAiJobsAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_DiGi.Node.Enums.NodeJobCreator_,System.Nullable_System.Guid_,bool,DiGi.Node.Enums.NodeJobReason,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Modify.CancelNodeAiJobsAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_DiGi.Node.Enums.NodeJobCreator_,System.Nullable_System.Guid_,bool,DiGi.Node.Enums.NodeJobReason,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken).nodeJobCreator'></a>

`nodeJobCreator` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[DiGi\.Node\.Enums\.NodeJobCreator](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobcreator 'DiGi\.Node\.Enums\.NodeJobCreator')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The kind of the subject, or null for every model\.

<a name='DiGi.Node.PostgreSQL.Modify.CancelNodeAiJobsAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_DiGi.Node.Enums.NodeJobCreator_,System.Nullable_System.Guid_,bool,DiGi.Node.Enums.NodeJobReason,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken).accessTokenId'></a>

`accessTokenId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The access token of the subject; read only with a kind\.

<a name='DiGi.Node.PostgreSQL.Modify.CancelNodeAiJobsAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_DiGi.Node.Enums.NodeJobCreator_,System.Nullable_System.Guid_,bool,DiGi.Node.Enums.NodeJobReason,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken).isWaitingOnly'></a>

`isWaitingOnly` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether only the requests that wait for an answer are ended\.

<a name='DiGi.Node.PostgreSQL.Modify.CancelNodeAiJobsAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_DiGi.Node.Enums.NodeJobCreator_,System.Nullable_System.Guid_,bool,DiGi.Node.Enums.NodeJobReason,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken).nodeJobReason'></a>

`nodeJobReason` [DiGi\.Node\.Enums\.NodeJobReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobreason 'DiGi\.Node\.Enums\.NodeJobReason')

Why\.

<a name='DiGi.Node.PostgreSQL.Modify.CancelNodeAiJobsAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_DiGi.Node.Enums.NodeJobCreator_,System.Nullable_System.Guid_,bool,DiGi.Node.Enums.NodeJobReason,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken).nodeEventActor'></a>

`nodeEventActor` [DiGi\.Node\.Enums\.NodeEventActor](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventactor 'DiGi\.Node\.Enums\.NodeEventActor')

Who did it\.

<a name='DiGi.Node.PostgreSQL.Modify.CancelNodeAiJobsAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_DiGi.Node.Enums.NodeJobCreator_,System.Nullable_System.Guid_,bool,DiGi.Node.Enums.NodeJobReason,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.CancelNodeAiJobsAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_DiGi.Node.Enums.NodeJobCreator_,System.Nullable_System.Guid_,bool,DiGi.Node.Enums.NodeJobReason,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The machines that have to stop a job, or null when a workflow could not be ended\.

<a name='DiGi.Node.PostgreSQL.Modify.CancelNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,int,System.Threading.CancellationToken)'></a>

## Modify\.CancelNodeJobAsync\(this NpgsqlConnection, Guid, int, Nullable\<Guid\>, int, CancellationToken\) Method

Cancels a job from the web: by its creator, or by an owner of the machine that holds it or that it names \(04 §5\)\.

A waiting or interrupted job ends at once. A job with a live claim is asked to stop, and ends when its machine confirms or its lease runs out; a cancel wins over a hand-back in progress.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeTransitionResult> CancelNodeJobAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid jobId, int userId, System.Nullable<System.Guid> nodeId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.CancelNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.CancelNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Modify.CancelNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account that cancels\.

<a name='DiGi.Node.PostgreSQL.Modify.CancelNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The machine, when an owner cancels a job on it; null when the creator cancels\.

<a name='DiGi.Node.PostgreSQL.Modify.CancelNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.CancelNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeTransitionResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeTransitionResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeTransitionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the change, and the job after it\.

<a name='DiGi.Node.PostgreSQL.Modify.CancelNodeJobsForNodeAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Enums.NodeJobReason,int,System.Threading.CancellationToken)'></a>

## Modify\.CancelNodeJobsForNodeAsync\(this NpgsqlConnection, Guid, NodeJobReason, int, CancellationToken\) Method

Cancels every job that names one machine and is not finished yet, when the machine goes away\. It is called inside the transaction of the change it belongs to\.

Exactly the transitions of [CancelNodeJobAsync\(this NpgsqlConnection, Guid, int, Nullable&lt;Guid&gt;, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Modify.CancelNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Modify\.CancelNodeJobAsync\(this Npgsql\.NpgsqlConnection, System\.Guid, int, System\.Nullable\<System\.Guid\>, int, System\.Threading\.CancellationToken\)'): a job with a live claim is asked to stop and ends when its machine confirms or its lease runs out; a job without one ends at once. Jobs with a wider target are not touched.

```csharp
public static System.Threading.Tasks.Task<int> CancelNodeJobsForNodeAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid nodeId, DiGi.Node.Enums.NodeJobReason nodeJobReason, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.CancelNodeJobsForNodeAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Enums.NodeJobReason,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Modify.CancelNodeJobsForNodeAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Enums.NodeJobReason,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine the jobs name\.

<a name='DiGi.Node.PostgreSQL.Modify.CancelNodeJobsForNodeAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Enums.NodeJobReason,int,System.Threading.CancellationToken).nodeJobReason'></a>

`nodeJobReason` [DiGi\.Node\.Enums\.NodeJobReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobreason 'DiGi\.Node\.Enums\.NodeJobReason')

Why the jobs end\.

<a name='DiGi.Node.PostgreSQL.Modify.CancelNodeJobsForNodeAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Enums.NodeJobReason,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.CancelNodeJobsForNodeAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Enums.NodeJobReason,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of jobs changed, or \-1 without a connection\.

<a name='DiGi.Node.PostgreSQL.Modify.CancelNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken)'></a>

## Modify\.CancelNodeWorkflowAsync\(this NpgsqlConnection, Guid, int, int, CancellationToken\) Method

Cancels a workflow for its owner: its unfinished jobs are cancelled and no new ones are made \(18 §5\.5\)\.

```csharp
public static System.Threading.Tasks.Task<(DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome Outcome,DiGi.Node.PostgreSQL.Classes.NodeWorkflowAdvanceResult? NodeWorkflowAdvanceResult)> CancelNodeWorkflowAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid workflowId, int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.CancelNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.CancelNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.PostgreSQL.Modify.CancelNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\. A workflow of another account looks like no workflow\.

<a name='DiGi.Node.PostgreSQL.Modify.CancelNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.CancelNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[NodeTransitionOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[NodeWorkflowAdvanceResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeWorkflowAdvanceResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeWorkflowAdvanceResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the request, and the workflow after it with the machines that must stop\.

<a name='DiGi.Node.PostgreSQL.Modify.ClaimNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,DiGi.Node.Interfaces.IUserDirectory,int,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,bool,int,System.Threading.CancellationToken)'></a>

## Modify\.ClaimNodeJobAsync\(this NpgsqlConnection, Guid, string, IUserDirectory, int, NodeStartupGrace, bool, int, CancellationToken\) Method

Gives one waiting job to a machine, in the fairness order of its accounts \(05 §4\)\.

The user directory is asked before the transaction: a job of an account that no longer exists is never claimed, and a machine without an existing owner claims nothing. Inside one transaction the claim takes the lock of the service and the row of the machine, so two claims of one machine cannot book the same threads, and no claim is made while the service is stopped.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeClaimResult> ClaimNodeJobAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid nodeId, string? jobTokenHash, DiGi.Node.Interfaces.IUserDirectory? userDirectory, int minimumWindowsBuild, DiGi.Node.PostgreSQL.Classes.NodeStartupGrace? nodeStartupGrace=null, bool isStepAllowed=true, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.ClaimNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,DiGi.Node.Interfaces.IUserDirectory,int,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,bool,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.ClaimNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,DiGi.Node.Interfaces.IUserDirectory,int,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,bool,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine\.

<a name='DiGi.Node.PostgreSQL.Modify.ClaimNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,DiGi.Node.Interfaces.IUserDirectory,int,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,bool,int,System.Threading.CancellationToken).jobTokenHash'></a>

`jobTokenHash` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 of the job token the machine will use for this claim\.

<a name='DiGi.Node.PostgreSQL.Modify.ClaimNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,DiGi.Node.Interfaces.IUserDirectory,int,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,bool,int,System.Threading.CancellationToken).userDirectory'></a>

`userDirectory` [DiGi\.Node\.Interfaces\.IUserDirectory](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.iuserdirectory 'DiGi\.Node\.Interfaces\.IUserDirectory')

The directory of the accounts\.

<a name='DiGi.Node.PostgreSQL.Modify.ClaimNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,DiGi.Node.Interfaces.IUserDirectory,int,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,bool,int,System.Threading.CancellationToken).minimumWindowsBuild'></a>

`minimumWindowsBuild` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The oldest Windows build that may run jobs\.

<a name='DiGi.Node.PostgreSQL.Modify.ClaimNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,DiGi.Node.Interfaces.IUserDirectory,int,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,bool,int,System.Threading.CancellationToken).nodeStartupGrace'></a>

`nodeStartupGrace` [NodeStartupGrace](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeStartupGrace 'DiGi\.Node\.PostgreSQL\.Classes\.NodeStartupGrace')

The grace after a start of the server, or null for none\.

<a name='DiGi.Node.PostgreSQL.Modify.ClaimNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,DiGi.Node.Interfaces.IUserDirectory,int,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,bool,int,System.Threading.CancellationToken).isStepAllowed'></a>

`isStepAllowed` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

False while the disk of the artifacts is nearly full: no job of a step is given out then \(18 §4\.6\)\.

<a name='DiGi.Node.PostgreSQL.Modify.ClaimNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,DiGi.Node.Interfaces.IUserDirectory,int,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,bool,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.ClaimNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,DiGi.Node.Interfaces.IUserDirectory,int,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,bool,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeClaimResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeClaimResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeClaimResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the claim, and the job when one was given\.

<a name='DiGi.Node.PostgreSQL.Modify.ClearNodeDisputeAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,int,System.Threading.CancellationToken)'></a>

## Modify\.ClearNodeDisputeAsync\(this NpgsqlConnection, Guid, string, int, CancellationToken\) Method

Clears the dispute mark of a machine for the operator, however often it was marked before, and tells its owners \(07 §6, D92\)\. The mark, the disputed job and the evidence are removed in one step with the events; the time of the mark is kept in the history of the machine\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome> ClearNodeDisputeAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid nodeId, string? reason, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.ClearNodeDisputeAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.ClearNodeDisputeAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine\.

<a name='DiGi.Node.PostgreSQL.Modify.ClearNodeDisputeAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,int,System.Threading.CancellationToken).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Why the operator clears the mark\.

<a name='DiGi.Node.PostgreSQL.Modify.ClearNodeDisputeAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.ClearNodeDisputeAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeTransitionOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
[Done](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome.Done 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome\.Done') when the mark was cleared, [Repeated](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome.Repeated 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome\.Repeated') when the machine has none, [NotFound](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome.NotFound 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome\.NotFound') for no machine or a removed one, [Invalid](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome.Invalid 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome\.Invalid') without a reason, [Undefined](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome.Undefined 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome\.Undefined') without a database\.

<a name='DiGi.Node.PostgreSQL.Modify.ClearNodeDisputeByOwnerAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken)'></a>

## Modify\.ClearNodeDisputeByOwnerAsync\(this NpgsqlConnection, Guid, int, int, CancellationToken\) Method

Clears the dispute mark of a machine for one of its owners and tells the owners \(07 §6\)\. A mark after [DiGi\.Node\.Constants\.Limit\.OwnerClearableDisputes](https://learn.microsoft.com/en-us/dotnet/api/digi.node.constants.limit.ownerclearabledisputes 'DiGi\.Node\.Constants\.Limit\.OwnerClearableDisputes') cleared marks within [DiGi\.Node\.Constants\.Duration\.DisputeWindow](https://learn.microsoft.com/en-us/dotnet/api/digi.node.constants.duration.disputewindow 'DiGi\.Node\.Constants\.Duration\.DisputeWindow') before it stays, however late the owner asks: only the operator clears it\.

The row of the machine is locked first, so that a grant that ends at the same moment counts.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome> ClearNodeDisputeByOwnerAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid nodeId, int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.ClearNodeDisputeByOwnerAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.ClearNodeDisputeByOwnerAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine\.

<a name='DiGi.Node.PostgreSQL.Modify.ClearNodeDisputeByOwnerAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account that clears the mark; it must hold an active owner grant on the machine\.

<a name='DiGi.Node.PostgreSQL.Modify.ClearNodeDisputeByOwnerAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.ClearNodeDisputeByOwnerAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeTransitionOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
[Done](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome.Done 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome\.Done') when the mark was cleared, [Repeated](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome.Repeated 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome\.Repeated') when the machine has none, [NotFound](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome.NotFound 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome\.NotFound') for no machine, a removed one or one the account does not own, [Conflict](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome.Conflict 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome\.Conflict') for a mark only the operator can clear, [Undefined](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome.Undefined 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome\.Undefined') without a database\.

<a name='DiGi.Node.PostgreSQL.Modify.CloseNodeAlarmAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken)'></a>

## Modify\.CloseNodeAlarmAsync\(this NpgsqlConnection, string, int, CancellationToken\) Method

Ends the open alarm of a key \(17 §3\.6, D92\): the condition it told is over\. The alarm stays in the list of the last 90 days, and the key may be raised again\.

```csharp
public static System.Threading.Tasks.Task<int> CloseNodeAlarmAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, string? key, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.CloseNodeAlarmAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.CloseNodeAlarmAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

What the alarm is about, one of [DiGi\.Node\.Constants\.AlarmKey](https://learn.microsoft.com/en-us/dotnet/api/digi.node.constants.alarmkey 'DiGi\.Node\.Constants\.AlarmKey')\.

<a name='DiGi.Node.PostgreSQL.Modify.CloseNodeAlarmAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.CloseNodeAlarmAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of alarms that were ended, 0 or 1; \-1 without a connection, with a blank key or without the tables\.

<a name='DiGi.Node.PostgreSQL.Modify.CommitNodeArtifactUploadAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeArtifactContentResult,string,long,System.Func_bool,bool_,DiGi.Node.Enums.NodeArtifactRole,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken)'></a>

## Modify\.CommitNodeArtifactUploadAsync\(this NpgsqlConnection, Guid, int, Nullable\<Guid\>, NodeArtifactContentResult, string, long, Func\<bool,bool\>, NodeArtifactRole, Nullable\<Guid\>, Nullable\<DateTimeOffset\>, int, CancellationToken\) Method

Makes an uploaded artifact visible: its file, its row and the reference of the account, all or none \(18 §4\.2\)\. The caller has checked the content\.

Bytes the server already holds keep their first file, unless that file is gone. The answer does not say which it was, so it tells nothing about other accounts (18 §4.3).

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeArtifactCommitResult> CommitNodeArtifactUploadAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid uploadId, int userId, System.Nullable<System.Guid> claimId, DiGi.Node.Classes.NodeArtifactContentResult? nodeArtifactContentResult, string? storedSha256, long storedBytes, System.Func<bool,bool>? func_Place, DiGi.Node.Enums.NodeArtifactRole nodeArtifactRole, System.Nullable<System.Guid> workflowId, System.Nullable<System.DateTimeOffset> expiresAt, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.CommitNodeArtifactUploadAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeArtifactContentResult,string,long,System.Func_bool,bool_,DiGi.Node.Enums.NodeArtifactRole,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.CommitNodeArtifactUploadAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeArtifactContentResult,string,long,System.Func_bool,bool_,DiGi.Node.Enums.NodeArtifactRole,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).uploadId'></a>

`uploadId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The upload\.

<a name='DiGi.Node.PostgreSQL.Modify.CommitNodeArtifactUploadAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeArtifactContentResult,string,long,System.Func_bool,bool_,DiGi.Node.Enums.NodeArtifactRole,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account that gets the reference\.

<a name='DiGi.Node.PostgreSQL.Modify.CommitNodeArtifactUploadAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeArtifactContentResult,string,long,System.Func_bool,bool_,DiGi.Node.Enums.NodeArtifactRole,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).claimId'></a>

`claimId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The claim whose output it is, or null for an upload of the user\.

<a name='DiGi.Node.PostgreSQL.Modify.CommitNodeArtifactUploadAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeArtifactContentResult,string,long,System.Func_bool,bool_,DiGi.Node.Enums.NodeArtifactRole,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).nodeArtifactContentResult'></a>

`nodeArtifactContentResult` [DiGi\.Node\.Classes\.NodeArtifactContentResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeartifactcontentresult 'DiGi\.Node\.Classes\.NodeArtifactContentResult')

What the check of the content found; its id must be the promised one\.

<a name='DiGi.Node.PostgreSQL.Modify.CommitNodeArtifactUploadAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeArtifactContentResult,string,long,System.Func_bool,bool_,DiGi.Node.Enums.NodeArtifactRole,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).storedSha256'></a>

`storedSha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 of the joined file\.

<a name='DiGi.Node.PostgreSQL.Modify.CommitNodeArtifactUploadAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeArtifactContentResult,string,long,System.Func_bool,bool_,DiGi.Node.Enums.NodeArtifactRole,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).storedBytes'></a>

`storedBytes` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The size of the joined file\.

<a name='DiGi.Node.PostgreSQL.Modify.CommitNodeArtifactUploadAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeArtifactContentResult,string,long,System.Func_bool,bool_,DiGi.Node.Enums.NodeArtifactRole,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).func_Place'></a>

`func_Place` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')

Puts the joined file in its place\. It is told whether the artifact has a row, and then may leave a file that is there; it answers whether it placed its own\. It runs under the lock of the artifact\.

<a name='DiGi.Node.PostgreSQL.Modify.CommitNodeArtifactUploadAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeArtifactContentResult,string,long,System.Func_bool,bool_,DiGi.Node.Enums.NodeArtifactRole,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).nodeArtifactRole'></a>

`nodeArtifactRole` [DiGi\.Node\.Enums\.NodeArtifactRole](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeartifactrole 'DiGi\.Node\.Enums\.NodeArtifactRole')

What the artifact is for the account\.

<a name='DiGi.Node.PostgreSQL.Modify.CommitNodeArtifactUploadAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeArtifactContentResult,string,long,System.Func_bool,bool_,DiGi.Node.Enums.NodeArtifactRole,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The workflow that made it, whose end decides how long it is kept, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.CommitNodeArtifactUploadAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeArtifactContentResult,string,long,System.Func_bool,bool_,DiGi.Node.Enums.NodeArtifactRole,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).expiresAt'></a>

`expiresAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

When the reference ends, or null while its workflow runs\. An existing reference is never shortened\.

<a name='DiGi.Node.PostgreSQL.Modify.CommitNodeArtifactUploadAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeArtifactContentResult,string,long,System.Func_bool,bool_,DiGi.Node.Enums.NodeArtifactRole,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.CommitNodeArtifactUploadAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeArtifactContentResult,string,long,System.Func_bool,bool_,DiGi.Node.Enums.NodeArtifactRole,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeArtifactCommitResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeArtifactCommitResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactCommitResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of it, with the artifact when it is visible\. An upload that was committed before gives the same answer again\.

<a name='DiGi.Node.PostgreSQL.Modify.CompleteNodeServerStepAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,DiGi.Node.Enums.NodeJobReason,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.List_string__,DiGi.Node.Classes.NodeServerStepReport,int,System.Threading.CancellationToken)'></a>

## Modify\.CompleteNodeServerStepAsync\(this NpgsqlConnection, Guid, string, NodeJobReason, IReadOnlyDictionary\<string,List\<string\>\>, NodeServerStepReport, int, CancellationToken\) Method

Stores how a step ended that the server ran \(18 §7\)\. A step that failed fails its workflow in the same transaction\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeWorkflowAdvanceResult> CompleteNodeServerStepAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid workflowId, string stepId, DiGi.Node.Enums.NodeJobReason nodeJobReason, System.Collections.Generic.IReadOnlyDictionary<string,System.Collections.Generic.List<string>>? outputs, DiGi.Node.Classes.NodeServerStepReport? nodeServerStepReport=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.CompleteNodeServerStepAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,DiGi.Node.Enums.NodeJobReason,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.List_string__,DiGi.Node.Classes.NodeServerStepReport,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.CompleteNodeServerStepAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,DiGi.Node.Enums.NodeJobReason,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.List_string__,DiGi.Node.Classes.NodeServerStepReport,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.PostgreSQL.Modify.CompleteNodeServerStepAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,DiGi.Node.Enums.NodeJobReason,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.List_string__,DiGi.Node.Classes.NodeServerStepReport,int,System.Threading.CancellationToken).stepId'></a>

`stepId` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The step\.

<a name='DiGi.Node.PostgreSQL.Modify.CompleteNodeServerStepAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,DiGi.Node.Enums.NodeJobReason,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.List_string__,DiGi.Node.Classes.NodeServerStepReport,int,System.Threading.CancellationToken).nodeJobReason'></a>

`nodeJobReason` [DiGi\.Node\.Enums\.NodeJobReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobreason 'DiGi\.Node\.Enums\.NodeJobReason')

Why it failed, or Undefined when it succeeded\.

<a name='DiGi.Node.PostgreSQL.Modify.CompleteNodeServerStepAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,DiGi.Node.Enums.NodeJobReason,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.List_string__,DiGi.Node.Classes.NodeServerStepReport,int,System.Threading.CancellationToken).outputs'></a>

`outputs` [System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

The ids of the artifacts of each output; the account must hold all of them\. Null without a reason means that the step was stopped and waits again\.

<a name='DiGi.Node.PostgreSQL.Modify.CompleteNodeServerStepAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,DiGi.Node.Enums.NodeJobReason,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.List_string__,DiGi.Node.Classes.NodeServerStepReport,int,System.Threading.CancellationToken).nodeServerStepReport'></a>

`nodeServerStepReport` [DiGi\.Node\.Classes\.NodeServerStepReport](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeserverstepreport 'DiGi\.Node\.Classes\.NodeServerStepReport')

What the step did with what the machines sent, or null; kept only for a step that succeeded\.

<a name='DiGi.Node.PostgreSQL.Modify.CompleteNodeServerStepAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,DiGi.Node.Enums.NodeJobReason,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.List_string__,DiGi.Node.Classes.NodeServerStepReport,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.CompleteNodeServerStepAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,DiGi.Node.Enums.NodeJobReason,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.List_string__,DiGi.Node.Classes.NodeServerStepReport,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeWorkflowAdvanceResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeWorkflowAdvanceResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeWorkflowAdvanceResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The status of the workflow, or Undefined when the workflow or the step had ended already and nothing was stored\.

<a name='DiGi.Node.PostgreSQL.Modify.ConfirmNodeKeyAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,int,System.Threading.CancellationToken)'></a>

## Modify\.ConfirmNodeKeyAsync\(this NpgsqlConnection, Guid, string, int, CancellationToken\) Method

Confirms the pending key of a machine: the new key takes over, and the sessions of the old one end at once \(05 §2\)\.

Only the pending key of this machine that has not lapsed confirms. A rotation down from a TPM to a software key is told to the owners.

```csharp
public static System.Threading.Tasks.Task<System.Nullable<bool>> ConfirmNodeKeyAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid nodeId, string? pendingPublicKey, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.ConfirmNodeKeyAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.ConfirmNodeKeyAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine that rotates its key\.

<a name='DiGi.Node.PostgreSQL.Modify.ConfirmNodeKeyAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,int,System.Threading.CancellationToken).pendingPublicKey'></a>

`pendingPublicKey` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The public part of the pending key, SPKI Base64; the one the machine signed its confirmation with\.

<a name='DiGi.Node.PostgreSQL.Modify.ConfirmNodeKeyAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.ConfirmNodeKeyAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the pending key was confirmed, false when nothing matched \(the machine is gone, or the key is not its waiting one or its waiting has lapsed\), or null without a connection or tables, or on invalid input\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteExpiredNodeArtifactReferencesAsync(thisNpgsql.NpgsqlConnection,bool,int,System.Threading.CancellationToken)'></a>

## Modify\.DeleteExpiredNodeArtifactReferencesAsync\(this NpgsqlConnection, bool, int, CancellationToken\) Method

Ends the hold of accounts on artifacts whose time is over \(18 §4\.3\)\. Pinned ones stay\. The files follow with [DeleteNodeArtifactsAsync\(this NpgsqlConnection, string, IEnumerable&lt;string&gt;, Func&lt;string,bool&gt;, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Modify.DeleteNodeArtifactsAsync(thisNpgsql.NpgsqlConnection,string,System.Collections.Generic.IEnumerable_string_,System.Func_string,bool_,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Modify\.DeleteNodeArtifactsAsync\(this Npgsql\.NpgsqlConnection, string, System\.Collections\.Generic\.IEnumerable\<string\>, System\.Func\<string,bool\>, int, System\.Threading\.CancellationToken\)')\.

The dates are first reckoned anew from the periods that hold now, those of an account included, so a period that was made longer or shorter counts for what is stored already (24 §7). Without readable settings nothing is deleted.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<string>?> DeleteExpiredNodeArtifactReferencesAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, bool isFull=true, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.DeleteExpiredNodeArtifactReferencesAsync(thisNpgsql.NpgsqlConnection,bool,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteExpiredNodeArtifactReferencesAsync(thisNpgsql.NpgsqlConnection,bool,int,System.Threading.CancellationToken).isFull'></a>

`isFull` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True to reckon every date anew, false for those only that seem to be over\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteExpiredNodeArtifactReferencesAsync(thisNpgsql.NpgsqlConnection,bool,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteExpiredNodeArtifactReferencesAsync(thisNpgsql.NpgsqlConnection,bool,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The ids of the artifacts an account no longer holds, each once, or null when nothing could be done\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteExpiredNodeArtifactUploadsAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Modify\.DeleteExpiredNodeArtifactUploadsAsync\(this NpgsqlConnection, int, CancellationToken\) Method

Deletes the uploads nobody finishes any more \(18 §4\.2\): unfinished ones 24 hours after their last part or as soon as their job has ended, and committed ones after 24 hours, those of a job not before it has ended\.

An `Expired` job still takes a late result (D20), so its uploads wait for the 24 hours.

```csharp
public static System.Threading.Tasks.Task<int> DeleteExpiredNodeArtifactUploadsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.DeleteExpiredNodeArtifactUploadsAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteExpiredNodeArtifactUploadsAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteExpiredNodeArtifactUploadsAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of deleted rows; 0 without a connection\. Their files are deleted by the caller, who asks which uploads still exist\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteExpiredNodeDataAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Modify\.DeleteExpiredNodeDataAsync\(this NpgsqlConnection, int, CancellationToken\) Method

Deletes what is older than its retention period \(05 §5\)\. Run it once a day\.

Finished jobs go after the `retention.jobDays` of their account, and their creators are told seven days before. Events go after `retention.eventDays`, except unresolved decisions and unread security events. Revoked machines and grants go after 30 days; expired sessions, finished pairings and withdrawn scripts no job uses go at once. Operator alarms go 90 days after they are over. When the settings cannot be read, nothing is deleted, and a value outside its range counts as the nearest end of the range.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeRetentionResult?> DeleteExpiredNodeDataAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.DeleteExpiredNodeDataAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteExpiredNodeDataAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteExpiredNodeDataAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeRetentionResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeRetentionResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeRetentionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What was deleted, or null when the settings could not be read\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeAiRulesAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken)'></a>

## Modify\.DeleteNodeAiRulesAsync\(this NpgsqlConnection, Guid, int, CancellationToken\) Method

Removes the rules about a machine that is removed: a rule goes with its machine and never falls back to a wider one
\(19 §4\)\.

```csharp
public static System.Threading.Tasks.Task DeleteNodeAiRulesAsync(this Npgsql.NpgsqlConnection npgsqlConnection, System.Guid nodeId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeAiRulesAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, inside the transaction that removes the machine\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeAiRulesAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeAiRulesAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeAiRulesAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')  
A task that ends when done\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeArtifactsAsync(thisNpgsql.NpgsqlConnection,string,System.Collections.Generic.IEnumerable_string_,System.Func_string,bool_,int,System.Threading.CancellationToken)'></a>

## Modify\.DeleteNodeArtifactsAsync\(this NpgsqlConnection, string, IEnumerable\<string\>, Func\<string,bool\>, int, CancellationToken\) Method

Deletes the artifacts of one folder that no account holds any more, each file with its row, and files that have no row \(18 §4\.3\)\.

It runs under the lock that a commit takes, so a file that arrives again at the same time is not lost. A row whose file could not be deleted stays for the next time.

```csharp
public static System.Threading.Tasks.Task<System.Nullable<int>> DeleteNodeArtifactsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, string? prefix, System.Collections.Generic.IEnumerable<string>? sha256s_File, System.Func<string,bool>? func_Delete, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeArtifactsAsync(thisNpgsql.NpgsqlConnection,string,System.Collections.Generic.IEnumerable_string_,System.Func_string,bool_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeArtifactsAsync(thisNpgsql.NpgsqlConnection,string,System.Collections.Generic.IEnumerable_string_,System.Func_string,bool_,int,System.Threading.CancellationToken).prefix'></a>

`prefix` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The first two digits of the ids, the name of the folder\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeArtifactsAsync(thisNpgsql.NpgsqlConnection,string,System.Collections.Generic.IEnumerable_string_,System.Func_string,bool_,int,System.Threading.CancellationToken).sha256s_File'></a>

`sha256s_File` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The ids of files found in the folder, to look for those without a row; or null\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeArtifactsAsync(thisNpgsql.NpgsqlConnection,string,System.Collections.Generic.IEnumerable_string_,System.Func_string,bool_,int,System.Threading.CancellationToken).func_Delete'></a>

`func_Delete` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')

Deletes the file of an artifact and answers whether it is gone\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeArtifactsAsync(thisNpgsql.NpgsqlConnection,string,System.Collections.Generic.IEnumerable_string_,System.Func_string,bool_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeArtifactsAsync(thisNpgsql.NpgsqlConnection,string,System.Collections.Generic.IEnumerable_string_,System.Func_string,bool_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of artifacts deleted, or null when nothing could be done\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeArtifactUploadAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken)'></a>

## Modify\.DeleteNodeArtifactUploadAsync\(this NpgsqlConnection, Guid, int, CancellationToken\) Method

Deletes an unfinished upload whose content was refused\. Its files are deleted by the caller\.

```csharp
public static System.Threading.Tasks.Task<bool> DeleteNodeArtifactUploadAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid uploadId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeArtifactUploadAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeArtifactUploadAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).uploadId'></a>

`uploadId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The upload, which the caller has checked to be its own\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeArtifactUploadAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeArtifactUploadAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when it was deleted; false when it is gone or committed, or without a connection\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken)'></a>

## Modify\.DeleteNodeJobAsync\(this NpgsqlConnection, Guid, int, int, CancellationToken\) Method

Deletes an ended job of an account, that is not part of a workflow, with what is only its own \([DeleteNodeRunRecordsAsync\(this NpgsqlConnection, int, Guid\[\], Nullable&lt;Guid&gt;, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Modify.DeleteNodeRunRecordsAsync(thisNpgsql.NpgsqlConnection,int,System.Guid[],System.Nullable_System.Guid_,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Modify\.DeleteNodeRunRecordsAsync\(this Npgsql\.NpgsqlConnection, int, System\.Guid\[\], System\.Nullable\<System\.Guid\>, int, System\.Threading\.CancellationToken\)')\)\. It cannot be undone\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome> DeleteNodeJobAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid jobId, int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account that started it\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeTransitionOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
[Done](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome.Done 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome\.Done') when it is gone; [NotFound](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome.NotFound 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome\.NotFound') for a job that is not the account's; [Conflict](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome.Conflict 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome\.Conflict') for a job that has not ended; [Invalid](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome.Invalid 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome\.Invalid') for a job of a workflow, which goes with its workflow; [Undefined](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome.Undefined 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome\.Undefined') when nothing could be done\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodePairingAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken)'></a>

## Modify\.DeleteNodePairingAsync\(this NpgsqlConnection, string, int, CancellationToken\) Method

Removes one pairing request, once it is answered or no longer wanted\.

```csharp
public static System.Threading.Tasks.Task<System.Nullable<bool>> DeleteNodePairingAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, string? deviceCodeHash, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodePairingAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodePairingAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).deviceCodeHash'></a>

`deviceCodeHash` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 \(hexadecimal\) of the secret device code; the identifier of the pairing row\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodePairingAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodePairingAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the row was removed, false when there was none, or null without a connection or when the tables are missing\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodePairingsAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken)'></a>

## Modify\.DeleteNodePairingsAsync\(this NpgsqlConnection, Guid, int, CancellationToken\) Method

Removes every pairing request that waits for a machine, once the machine has its first session\. It runs at the first session of a machine\.

```csharp
public static System.Threading.Tasks.Task<int> DeleteNodePairingsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid nodeId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodePairingsAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodePairingsAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine created for these pairings\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodePairingsAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodePairingsAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of rows removed, or \-1 without a connection\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeRunRecordsAsync(thisNpgsql.NpgsqlConnection,int,System.Guid[],System.Nullable_System.Guid_,int,System.Threading.CancellationToken)'></a>

## Modify\.DeleteNodeRunRecordsAsync\(this NpgsqlConnection, int, Guid\[\], Nullable\<Guid\>, int, CancellationToken\) Method

Removes ended jobs, and their workflow when there is one, with everything that is only theirs \(05 §5, D95\)\. It runs inside the transaction of the caller, which holds the lock of the account and has checked that the runs are the account's and have ended\.

Gone: the rows with their claims, log and steps, the account's notices about them, their committed uploads, and the references to the files they made or took, kept ones too. The "last run" of a saved setup that pointed here is emptied.

Kept: a file another run of the account has, takes or is just uploading, a file the user uploaded, and the notice that a machine is disputed. The files themselves leave the disk when nothing refers to them, with the next daily sweep.

```csharp
public static System.Threading.Tasks.Task<bool> DeleteNodeRunRecordsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, int userId, System.Guid[]? jobIds, System.Nullable<System.Guid> workflowId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeRunRecordsAsync(thisNpgsql.NpgsqlConnection,int,System.Guid[],System.Nullable_System.Guid_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, inside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeRunRecordsAsync(thisNpgsql.NpgsqlConnection,int,System.Guid[],System.Nullable_System.Guid_,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeRunRecordsAsync(thisNpgsql.NpgsqlConnection,int,System.Guid[],System.Nullable_System.Guid_,int,System.Threading.CancellationToken).jobIds'></a>

`jobIds` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The jobs\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeRunRecordsAsync(thisNpgsql.NpgsqlConnection,int,System.Guid[],System.Nullable_System.Guid_,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The workflow of the jobs, or null for a job on its own\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeRunRecordsAsync(thisNpgsql.NpgsqlConnection,int,System.Guid[],System.Nullable_System.Guid_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeRunRecordsAsync(thisNpgsql.NpgsqlConnection,int,System.Guid[],System.Nullable_System.Guid_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the rows are removed; false without a connection or jobs\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeRunSetupAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken)'></a>

## Modify\.DeleteNodeRunSetupAsync\(this NpgsqlConnection, Guid, int, int, CancellationToken\) Method

Deletes a saved setup of an account\.

```csharp
public static System.Threading.Tasks.Task<System.Nullable<bool>> DeleteNodeRunSetupAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid id, int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeRunSetupAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeRunSetupAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The setup\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeRunSetupAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeRunSetupAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeRunSetupAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when it was deleted, false when the account has no such setup, null without a connection\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken)'></a>

## Modify\.DeleteNodeWorkflowAsync\(this NpgsqlConnection, Guid, int, int, CancellationToken\) Method

Deletes an ended workflow of an account as a whole, with its steps, jobs and what is only theirs \([DeleteNodeRunRecordsAsync\(this NpgsqlConnection, int, Guid\[\], Nullable&lt;Guid&gt;, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Modify.DeleteNodeRunRecordsAsync(thisNpgsql.NpgsqlConnection,int,System.Guid[],System.Nullable_System.Guid_,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Modify\.DeleteNodeRunRecordsAsync\(this Npgsql\.NpgsqlConnection, int, System\.Guid\[\], System\.Nullable\<System\.Guid\>, int, System\.Threading\.CancellationToken\)')\)\. It cannot be undone\. Data a sink has stored in a shared table stays\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome> DeleteNodeWorkflowAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid workflowId, int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account that started it\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeTransitionOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
[Done](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome.Done 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome\.Done') when it is gone; [NotFound](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome.NotFound 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome\.NotFound') for a workflow that is not the account's; [Conflict](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome.Conflict 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome\.Conflict') while it, or one of its jobs, has not ended; [Undefined](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome.Undefined 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome\.Undefined') when nothing could be done\.

<a name='DiGi.Node.PostgreSQL.Modify.DenyNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken)'></a>

## Modify\.DenyNodeJobAsync\(this NpgsqlConnection, Guid, int, int, CancellationToken\) Method

The user's Deny for a job of an AI model that waits \(19 §5\): cancelled with the reason ApprovalDenied\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Enums.NodeAiOutcome> DenyNodeJobAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid jobId, int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.DenyNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Modify.DenyNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Modify.DenyNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Modify.DenyNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.DenyNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeAiOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeAiOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeAiOutcome')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What happened\.

<a name='DiGi.Node.PostgreSQL.Modify.DenyNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken)'></a>

## Modify\.DenyNodeWorkflowAsync\(this NpgsqlConnection, Guid, int, int, CancellationToken\) Method

The user's Deny for a workflow of an AI model that waits \(19 §5\)\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Enums.NodeAiOutcome> DenyNodeWorkflowAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid workflowId, int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.DenyNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Modify.DenyNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.PostgreSQL.Modify.DenyNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Modify.DenyNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.DenyNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeAiOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeAiOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeAiOutcome')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What happened\.

<a name='DiGi.Node.PostgreSQL.Modify.DisableNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,int,System.Threading.CancellationToken)'></a>

## Modify\.DisableNodePackageAsync\(this NpgsqlConnection, Guid, string, int, CancellationToken\) Method

Withdraws a package for the operator \(05, the table `node.package`\): it can no longer be queued or claimed, its waiting jobs are cancelled by the next pass of the sweep, and its running jobs finish\. [StopNodePackageAsync\(this NpgsqlConnection, Guid, string, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Modify.StopNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Modify\.StopNodePackageAsync\(this Npgsql\.NpgsqlConnection, System\.Guid, string, int, System\.Threading\.CancellationToken\)') is the other way, which ends them too\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome> DisableNodePackageAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid packageId, string? reason, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.DisableNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Modify.DisableNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,int,System.Threading.CancellationToken).packageId'></a>

`packageId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The package\.

<a name='DiGi.Node.PostgreSQL.Modify.DisableNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,int,System.Threading.CancellationToken).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Why the operator withdraws it\.

<a name='DiGi.Node.PostgreSQL.Modify.DisableNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.DisableNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeTransitionOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
[Done](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome.Done 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome\.Done') when the package was withdrawn, [Repeated](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome.Repeated 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome\.Repeated') when it already was, [NotFound](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome.NotFound 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome\.NotFound') for no such package, [Invalid](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome.Invalid 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome\.Invalid') without a reason, [Undefined](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome.Undefined 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome\.Undefined') without a database\.

<a name='DiGi.Node.PostgreSQL.Modify.DisableOutdatedNodePackagesAsync(thisNpgsql.NpgsqlConnection,System.Nullable_int_,int,System.Threading.CancellationToken)'></a>

## Modify\.DisableOutdatedNodePackagesAsync\(this NpgsqlConnection, Nullable\<int\>, int, CancellationToken\) Method

Disables the system scripts that run as jobs and may no longer be queued \(D102, 06 §5\.1\): an old version whose newer version of the same solver version was published more than `packages.oldVersionDays` ago, and every version made for another solver version than the server has\.

The newest version of a script is never disabled by age, a user's own script never at all. The waiting jobs of a disabled script are canceled by the sweep; a running one finishes.

```csharp
public static System.Threading.Tasks.Task<int> DisableOutdatedNodePackagesAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Nullable<int> solverVersion, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.DisableOutdatedNodePackagesAsync(thisNpgsql.NpgsqlConnection,System.Nullable_int_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Modify.DisableOutdatedNodePackagesAsync(thisNpgsql.NpgsqlConnection,System.Nullable_int_,int,System.Threading.CancellationToken).solverVersion'></a>

`solverVersion` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The solver version the server checks results with, or null to leave the solver versions alone\.

<a name='DiGi.Node.PostgreSQL.Modify.DisableOutdatedNodePackagesAsync(thisNpgsql.NpgsqlConnection,System.Nullable_int_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.DisableOutdatedNodePackagesAsync(thisNpgsql.NpgsqlConnection,System.Nullable_int_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of versions disabled, or \-1 without a connection\.

<a name='DiGi.Node.PostgreSQL.Modify.DisconnectNodeAccountAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,string,int,System.Threading.CancellationToken)'></a>

## Modify\.DisconnectNodeAccountAsync\(this NpgsqlConnection, NodeUser, string, int, CancellationToken\) Method

"Disconnect all machines of this account" \(04 §5\.2, D104\): ends every job of the account that is not finished, removes the machines it owns and tells it once\.

The jobs become `Canceled` with the reason `StoppedByOperator` in one step, so a result that arrives a moment later is refused. A machine the account alone owns is removed as in 04 §2.3: revoked, every grant on it ended, its sessions deleted, and the jobs of other accounts that name it cancelled as a deletion does. A machine another account owns as well, and a machine the account only had a grant on, lose only the grants of this account. Nothing else is deleted: results, scripts, job history and settings stay, and so do the jobs and machines of every other account.

The account gets one event of severity `Security` with the numbers, also when it had no machine and no job. Everything happens in one transaction, under the lock of the service that a stop takes, so a claim already under way finishes first and none starts until the commit.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeDisconnectResult> DisconnectNodeAccountAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, DiGi.Node.Classes.NodeUser? nodeUser, string? reason, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.DisconnectNodeAccountAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.DisconnectNodeAccountAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,string,int,System.Threading.CancellationToken).nodeUser'></a>

`nodeUser` [DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')

The account to disconnect\.

<a name='DiGi.Node.PostgreSQL.Modify.DisconnectNodeAccountAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,string,int,System.Threading.CancellationToken).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Why the operator does it; it is logged\.

<a name='DiGi.Node.PostgreSQL.Modify.DisconnectNodeAccountAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.DisconnectNodeAccountAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeDisconnectResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeDisconnectResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeDisconnectResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the request, the numbers of machines and jobs it ended, and the machines to wake\.

<a name='DiGi.Node.PostgreSQL.Modify.EndNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun,DiGi.Node.Enums.NodeWorkflowStatus,DiGi.Node.Enums.NodeJobReason,System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,System.Nullable_long_,int,System.Threading.CancellationToken)'></a>

## Modify\.EndNodeWorkflowAsync\(this NpgsqlConnection, NodeWorkflowRun, NodeWorkflowStatus, NodeJobReason, List\<NodeSettingResult\>, Nullable\<long\>, int, CancellationToken\) Method

Ends a running workflow \(18 §5\.5\): its unfinished jobs and steps are cancelled, its result is marked, its artifacts get the date they are kept until, and its reserved storage is free again\.

Its owner is told in the same transaction, unless the owner cancelled it (17 §3.5).

Call it inside a transaction that holds the lock of the account and the row of the workflow.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeWorkflowAdvanceResult> EndNodeWorkflowAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun? nodeWorkflowRun, DiGi.Node.Enums.NodeWorkflowStatus nodeWorkflowStatus, DiGi.Node.Enums.NodeJobReason nodeJobReason, System.Collections.Generic.List<DiGi.Node.Classes.NodeSettingResult>? nodeSettingResults, System.Nullable<long> refusedJobCount=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.EndNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun,DiGi.Node.Enums.NodeWorkflowStatus,DiGi.Node.Enums.NodeJobReason,System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,System.Nullable_long_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, inside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.EndNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun,DiGi.Node.Enums.NodeWorkflowStatus,DiGi.Node.Enums.NodeJobReason,System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,System.Nullable_long_,int,System.Threading.CancellationToken).nodeWorkflowRun'></a>

`nodeWorkflowRun` [NodeWorkflowRun](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun 'DiGi\.Node\.PostgreSQL\.Classes\.NodeWorkflowRun')

The run\.

<a name='DiGi.Node.PostgreSQL.Modify.EndNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun,DiGi.Node.Enums.NodeWorkflowStatus,DiGi.Node.Enums.NodeJobReason,System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,System.Nullable_long_,int,System.Threading.CancellationToken).nodeWorkflowStatus'></a>

`nodeWorkflowStatus` [DiGi\.Node\.Enums\.NodeWorkflowStatus](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeworkflowstatus 'DiGi\.Node\.Enums\.NodeWorkflowStatus')

How it ended\.

<a name='DiGi.Node.PostgreSQL.Modify.EndNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun,DiGi.Node.Enums.NodeWorkflowStatus,DiGi.Node.Enums.NodeJobReason,System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,System.Nullable_long_,int,System.Threading.CancellationToken).nodeJobReason'></a>

`nodeJobReason` [DiGi\.Node\.Enums\.NodeJobReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobreason 'DiGi\.Node\.Enums\.NodeJobReason')

Why it ended\.

<a name='DiGi.Node.PostgreSQL.Modify.EndNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun,DiGi.Node.Enums.NodeWorkflowStatus,DiGi.Node.Enums.NodeJobReason,System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,System.Nullable_long_,int,System.Threading.CancellationToken).nodeSettingResults'></a>

`nodeSettingResults` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeSettingResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodesettingresult 'DiGi\.Node\.Classes\.NodeSettingResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

The settings, for the time artifacts are kept\.

<a name='DiGi.Node.PostgreSQL.Modify.EndNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun,DiGi.Node.Enums.NodeWorkflowStatus,DiGi.Node.Enums.NodeJobReason,System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,System.Nullable_long_,int,System.Threading.CancellationToken).refusedJobCount'></a>

`refusedJobCount` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The number of jobs a step would have made when that was too many, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.EndNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun,DiGi.Node.Enums.NodeWorkflowStatus,DiGi.Node.Enums.NodeJobReason,System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,System.Nullable_long_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.EndNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun,DiGi.Node.Enums.NodeWorkflowStatus,DiGi.Node.Enums.NodeJobReason,System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,System.Nullable_long_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeWorkflowAdvanceResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeWorkflowAdvanceResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeWorkflowAdvanceResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The status, the reason and the machines that run a cancelled job\.

<a name='DiGi.Node.PostgreSQL.Modify.ExpandNodeWorkflowStepAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun,DiGi.Node.Classes.NodeWorkflowStep,DiGi.Node.Classes.NodePackage,DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles,System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,System.Func_DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Collections.Generic.List_System.Guid__,System.Nullable_int_,int,System.Threading.CancellationToken)'></a>

## Modify\.ExpandNodeWorkflowStepAsync\(this NpgsqlConnection, NodeWorkflowRun, NodeWorkflowStep, NodePackage, NodeWorkflowFiles, List\<NodeSettingResult\>, Func\<PackageManifest,NodeJobTarget,List\<Guid\>\>, Nullable\<int\>, int, CancellationToken\) Method

Makes the jobs of a step whose producers all succeeded \(18 §5\.2–5\.4\): one for each batch of its map, or one for a step without a map\. A job whose result an earlier run of the account made already is stored as finished with that result, unless the check of the server rejected a run with it\.

Every limit is checked before anything is written, so a step that cannot run leaves no job. Call it inside a transaction that holds the lock of the account and the row of the workflow.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeWorkflowExpandResult> ExpandNodeWorkflowStepAsync(this Npgsql.NpgsqlConnection npgsqlConnection, DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun nodeWorkflowRun, DiGi.Node.Classes.NodeWorkflowStep nodeWorkflowStep, DiGi.Node.Classes.NodePackage nodePackage, DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles nodeWorkflowFiles, System.Collections.Generic.List<DiGi.Node.Classes.NodeSettingResult> nodeSettingResults, System.Func<DiGi.Node.Classes.PackageManifest?,DiGi.Node.Enums.NodeJobTarget,System.Collections.Generic.List<System.Guid>>? func_PreferredNodeIds, System.Nullable<int> minimumWindowsBuild, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.ExpandNodeWorkflowStepAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun,DiGi.Node.Classes.NodeWorkflowStep,DiGi.Node.Classes.NodePackage,DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles,System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,System.Func_DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Collections.Generic.List_System.Guid__,System.Nullable_int_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, inside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.ExpandNodeWorkflowStepAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun,DiGi.Node.Classes.NodeWorkflowStep,DiGi.Node.Classes.NodePackage,DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles,System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,System.Func_DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Collections.Generic.List_System.Guid__,System.Nullable_int_,int,System.Threading.CancellationToken).nodeWorkflowRun'></a>

`nodeWorkflowRun` [NodeWorkflowRun](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun 'DiGi\.Node\.PostgreSQL\.Classes\.NodeWorkflowRun')

The run\.

<a name='DiGi.Node.PostgreSQL.Modify.ExpandNodeWorkflowStepAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun,DiGi.Node.Classes.NodeWorkflowStep,DiGi.Node.Classes.NodePackage,DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles,System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,System.Func_DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Collections.Generic.List_System.Guid__,System.Nullable_int_,int,System.Threading.CancellationToken).nodeWorkflowStep'></a>

`nodeWorkflowStep` [DiGi\.Node\.Classes\.NodeWorkflowStep](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeworkflowstep 'DiGi\.Node\.Classes\.NodeWorkflowStep')

The step\.

<a name='DiGi.Node.PostgreSQL.Modify.ExpandNodeWorkflowStepAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun,DiGi.Node.Classes.NodeWorkflowStep,DiGi.Node.Classes.NodePackage,DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles,System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,System.Func_DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Collections.Generic.List_System.Guid__,System.Nullable_int_,int,System.Threading.CancellationToken).nodePackage'></a>

`nodePackage` [DiGi\.Node\.Classes\.NodePackage](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepackage 'DiGi\.Node\.Classes\.NodePackage')

The package of the step\.

<a name='DiGi.Node.PostgreSQL.Modify.ExpandNodeWorkflowStepAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun,DiGi.Node.Classes.NodeWorkflowStep,DiGi.Node.Classes.NodePackage,DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles,System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,System.Func_DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Collections.Generic.List_System.Guid__,System.Nullable_int_,int,System.Threading.CancellationToken).nodeWorkflowFiles'></a>

`nodeWorkflowFiles` [NodeWorkflowFiles](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles 'DiGi\.Node\.PostgreSQL\.Classes\.NodeWorkflowFiles')

The files of the artifacts\.

<a name='DiGi.Node.PostgreSQL.Modify.ExpandNodeWorkflowStepAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun,DiGi.Node.Classes.NodeWorkflowStep,DiGi.Node.Classes.NodePackage,DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles,System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,System.Func_DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Collections.Generic.List_System.Guid__,System.Nullable_int_,int,System.Threading.CancellationToken).nodeSettingResults'></a>

`nodeSettingResults` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeSettingResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodesettingresult 'DiGi\.Node\.Classes\.NodeSettingResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

The settings of the account\.

<a name='DiGi.Node.PostgreSQL.Modify.ExpandNodeWorkflowStepAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun,DiGi.Node.Classes.NodeWorkflowStep,DiGi.Node.Classes.NodePackage,DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles,System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,System.Func_DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Collections.Generic.List_System.Guid__,System.Nullable_int_,int,System.Threading.CancellationToken).func_PreferredNodeIds'></a>

`func_PreferredNodeIds` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[DiGi\.Node\.Enums\.NodeJobTarget](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobtarget 'DiGi\.Node\.Enums\.NodeJobTarget')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')

Ranks the machines for the head start of a single job, or null for none\.

<a name='DiGi.Node.PostgreSQL.Modify.ExpandNodeWorkflowStepAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun,DiGi.Node.Classes.NodeWorkflowStep,DiGi.Node.Classes.NodePackage,DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles,System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,System.Func_DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Collections.Generic.List_System.Guid__,System.Nullable_int_,int,System.Threading.CancellationToken).minimumWindowsBuild'></a>

`minimumWindowsBuild` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The oldest Windows build that may run jobs, or null for no minimum\.

<a name='DiGi.Node.PostgreSQL.Modify.ExpandNodeWorkflowStepAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun,DiGi.Node.Classes.NodeWorkflowStep,DiGi.Node.Classes.NodePackage,DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles,System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,System.Func_DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Collections.Generic.List_System.Guid__,System.Nullable_int_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.ExpandNodeWorkflowStepAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun,DiGi.Node.Classes.NodeWorkflowStep,DiGi.Node.Classes.NodePackage,DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles,System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,System.Func_DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Collections.Generic.List_System.Guid__,System.Nullable_int_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeWorkflowExpandResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeWorkflowExpandResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeWorkflowExpandResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of new jobs, why the workflow must fail, or the collection to take apart first\.

<a name='DiGi.Node.PostgreSQL.Modify.FailNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken)'></a>

## Modify\.FailNodeJobAsync\(this NpgsqlConnection, Guid, Guid, Guid, NodeJobReason, string, string, string, NodeJobMeasures, int, CancellationToken\) Method

Marks a job as failed, with the type and message of its error\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeTransitionResult> FailNodeJobAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid nodeId, System.Guid jobId, System.Guid claimId, DiGi.Node.Enums.NodeJobReason nodeJobReason, string? errorType, string? errorMessage, string? activityJson, DiGi.Node.Classes.NodeJobMeasures? nodeJobMeasures, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.FailNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.FailNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine that holds the claim\.

<a name='DiGi.Node.PostgreSQL.Modify.FailNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Modify.FailNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).claimId'></a>

`claimId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The claim of the machine\.

<a name='DiGi.Node.PostgreSQL.Modify.FailNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).nodeJobReason'></a>

`nodeJobReason` [DiGi\.Node\.Enums\.NodeJobReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobreason 'DiGi\.Node\.Enums\.NodeJobReason')

Why it failed, such as a crash or a time limit, or Undefined for an error of the script\.

<a name='DiGi.Node.PostgreSQL.Modify.FailNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).errorType'></a>

`errorType` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The type of the error, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.FailNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).errorMessage'></a>

`errorMessage` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The message, at most 4,000 characters are kept, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.FailNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).activityJson'></a>

`activityJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

What the job read and wrote through the broker, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.FailNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).nodeJobMeasures'></a>

`nodeJobMeasures` [DiGi\.Node\.Classes\.NodeJobMeasures](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobmeasures 'DiGi\.Node\.Classes\.NodeJobMeasures')

What the job used, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.FailNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.FailNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeTransitionResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeTransitionResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeTransitionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the change, and the job after it\.

<a name='DiGi.Node.PostgreSQL.Modify.HandBackNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Nullable_System.Guid_,System.Guid,int,int,System.Threading.CancellationToken)'></a>

## Modify\.HandBackNodeJobAsync\(this NpgsqlConnection, Nullable\<Guid\>, Guid, int, int, CancellationToken\) Method

Asks a machine to give a job back to the queue, on the word of one of its owners on the web \(15 §5\.1\)\. Only a job that may run again, and that holds a part of the machine, can be handed back\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeTransitionResult> HandBackNodeJobAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Nullable<System.Guid> nodeId, System.Guid jobId, int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.HandBackNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Nullable_System.Guid_,System.Guid,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.HandBackNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Nullable_System.Guid_,System.Guid,int,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The machine that holds the job\.

<a name='DiGi.Node.PostgreSQL.Modify.HandBackNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Nullable_System.Guid_,System.Guid,int,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Modify.HandBackNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Nullable_System.Guid_,System.Guid,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The owner who asks\.

<a name='DiGi.Node.PostgreSQL.Modify.HandBackNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Nullable_System.Guid_,System.Guid,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.HandBackNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Nullable_System.Guid_,System.Guid,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeTransitionResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeTransitionResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeTransitionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the change, and the job after it\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeArtifactUploadAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload,long,bool,int,System.Threading.CancellationToken)'></a>

## Modify\.InsertNodeArtifactUploadAsync\(this NpgsqlConnection, NodeArtifactUpload, long, bool, int, CancellationToken\) Method

Starts an upload of an artifact, while the account has room for it \(18 §4\.2, §4\.3\)\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Enums.NodeArtifactOutcome> InsertNodeArtifactUploadAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload? nodeArtifactUpload, long quotaBytes, bool isReserved=false, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeArtifactUploadAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload,long,bool,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeArtifactUploadAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload,long,bool,int,System.Threading.CancellationToken).nodeArtifactUpload'></a>

`nodeArtifactUpload` [NodeArtifactUpload](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload 'DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactUpload')

The upload; its parts are not read\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeArtifactUploadAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload,long,bool,int,System.Threading.CancellationToken).quotaBytes'></a>

`quotaBytes` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

What the account may have stored \(`artifacts.quotaGB`\)\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeArtifactUploadAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload,long,bool,int,System.Threading.CancellationToken).isReserved'></a>

`isReserved` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The answer whether the workflow of the job reserved the space, so the reservations of the account do not count again\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeArtifactUploadAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload,long,bool,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeArtifactUploadAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload,long,bool,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeArtifactOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeArtifactOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeArtifactOutcome')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of it\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.Node,string,int,System.Threading.CancellationToken)'></a>

## Modify\.InsertNodeAsync\(this NpgsqlConnection, Node, string, int, CancellationToken\) Method

Adds a paired machine with the accepted owner row of the account that paired it, and tells that account\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome> InsertNodeAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, DiGi.Node.Classes.Node? node, string? publicKey, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.Node,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.Node,string,int,System.Threading.CancellationToken).node'></a>

`node` [DiGi\.Node\.Classes\.Node](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.node 'DiGi\.Node\.Classes\.Node')

The machine: its id, account, kind of key, name and the hardware it reported at pairing\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.Node,string,int,System.Threading.CancellationToken).publicKey'></a>

`publicKey` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The public part of its key, SPKI Base64\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.Node,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.Node,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeInsertOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeInsertOutcome')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the request: added, the key or the id already known, the account at its machine limit, or the settings unreadable\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeCancelRequestEventAsync(thisNpgsql.NpgsqlConnection,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,int,System.Threading.CancellationToken)'></a>

## Modify\.InsertNodeCancelRequestEventAsync\(this NpgsqlConnection, Nullable\<Guid\>, Nullable\<Guid\>, string, int, CancellationToken\) Method

Tells the user once that an access token wanted to cancel a job or a workflow it may not cancel without asking
\(19 §5\)\. A token that asks again gets the same answer and no second notice\.

```csharp
public static System.Threading.Tasks.Task<bool> InsertNodeCancelRequestEventAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Nullable<System.Guid> jobId, System.Nullable<System.Guid> workflowId, string? tokenName, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeCancelRequestEventAsync(thisNpgsql.NpgsqlConnection,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeCancelRequestEventAsync(thisNpgsql.NpgsqlConnection,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The job, or null for a workflow\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeCancelRequestEventAsync(thisNpgsql.NpgsqlConnection,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The workflow, or null for a job\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeCancelRequestEventAsync(thisNpgsql.NpgsqlConnection,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,int,System.Threading.CancellationToken).tokenName'></a>

`tokenName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the token\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeCancelRequestEventAsync(thisNpgsql.NpgsqlConnection,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeCancelRequestEventAsync(thisNpgsql.NpgsqlConnection,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when a notice was written\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeEventAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,System.Text.Json.Nodes.JsonObject,int,System.Threading.CancellationToken)'></a>

## Modify\.InsertNodeEventAsync\(this NpgsqlConnection, NodeUser, NodeEventType, NodeEventSeverity, NodeEventActor, JsonObject, int, CancellationToken\) Method

Records one event for one account\. It is called inside the transaction of the change it records\.

```csharp
public static System.Threading.Tasks.Task<bool> InsertNodeEventAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, DiGi.Node.Classes.NodeUser? nodeUser, DiGi.Node.Enums.NodeEventType nodeEventType, DiGi.Node.Enums.NodeEventSeverity nodeEventSeverity, DiGi.Node.Enums.NodeEventActor nodeEventActor, System.Text.Json.Nodes.JsonObject? data, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeEventAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,System.Text.Json.Nodes.JsonObject,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeEventAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,System.Text.Json.Nodes.JsonObject,int,System.Threading.CancellationToken).nodeUser'></a>

`nodeUser` [DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')

The account that is told\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeEventAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,System.Text.Json.Nodes.JsonObject,int,System.Threading.CancellationToken).nodeEventType'></a>

`nodeEventType` [DiGi\.Node\.Enums\.NodeEventType](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventtype 'DiGi\.Node\.Enums\.NodeEventType')

What happened\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeEventAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,System.Text.Json.Nodes.JsonObject,int,System.Threading.CancellationToken).nodeEventSeverity'></a>

`nodeEventSeverity` [DiGi\.Node\.Enums\.NodeEventSeverity](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventseverity 'DiGi\.Node\.Enums\.NodeEventSeverity')

How loudly it is told\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeEventAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,System.Text.Json.Nodes.JsonObject,int,System.Threading.CancellationToken).nodeEventActor'></a>

`nodeEventActor` [DiGi\.Node\.Enums\.NodeEventActor](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventactor 'DiGi\.Node\.Enums\.NodeEventActor')

Who caused it\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeEventAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,System.Text.Json.Nodes.JsonObject,int,System.Threading.CancellationToken).data'></a>

`data` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The values of the message: names, counts and reasons, never a secret, an input or a result; or null\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeEventAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,System.Text.Json.Nodes.JsonObject,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeEventAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,System.Text.Json.Nodes.JsonObject,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the event was written\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeJobAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeJob,DiGi.Node.Enums.NodeJobCreator,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_int_,DiGi.Node.PostgreSQL.Classes.NodeAiRun,int,System.Threading.CancellationToken)'></a>

## Modify\.InsertNodeJobAsync\(this NpgsqlConnection, NodeJob, NodeJobCreator, IReadOnlyList\<Guid\>, Nullable\<Guid\>, Nullable\<Guid\>, Nullable\<int\>, NodeAiRun, int, CancellationToken\) Method

Creates a queued job and tells its creator\.

A repeated request with the same request id and the same content answers the job made before; the same id with other content is a conflict. The limits `jobs.maxActive` and `jobs.maxPerHour` of the account are counted under a lock of the account. Nothing is created while the service is stopped or the settings cannot be read.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeJobInsertResult> InsertNodeJobAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, DiGi.Node.Classes.NodeJob? nodeJob, DiGi.Node.Enums.NodeJobCreator nodeJobCreator, System.Collections.Generic.IReadOnlyList<System.Guid>? preferredNodeIds, System.Nullable<System.Guid> accessTokenId, System.Nullable<System.Guid> resumeFromJobId=null, System.Nullable<int> minimumWindowsBuild=null, DiGi.Node.PostgreSQL.Classes.NodeAiRun? nodeAiRun=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeJobAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeJob,DiGi.Node.Enums.NodeJobCreator,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_int_,DiGi.Node.PostgreSQL.Classes.NodeAiRun,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeJobAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeJob,DiGi.Node.Enums.NodeJobCreator,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_int_,DiGi.Node.PostgreSQL.Classes.NodeAiRun,int,System.Threading.CancellationToken).nodeJob'></a>

`nodeJob` [DiGi\.Node\.Classes\.NodeJob](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejob 'DiGi\.Node\.Classes\.NodeJob')

The job: id, account, package, target, machine, request id, input and raised memory limit\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeJobAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeJob,DiGi.Node.Enums.NodeJobCreator,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_int_,DiGi.Node.PostgreSQL.Classes.NodeAiRun,int,System.Threading.CancellationToken).nodeJobCreator'></a>

`nodeJobCreator` [DiGi\.Node\.Enums\.NodeJobCreator](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobcreator 'DiGi\.Node\.Enums\.NodeJobCreator')

Who asked for the job\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeJobAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeJob,DiGi.Node.Enums.NodeJobCreator,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_int_,DiGi.Node.PostgreSQL.Classes.NodeAiRun,int,System.Threading.CancellationToken).preferredNodeIds'></a>

`preferredNodeIds` [System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

The available machines in the server's ranking, the best first \(04 §3\.4, D57\); the first that can claim the job right now gets the head start\. Null or empty for no head start\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeJobAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeJob,DiGi.Node.Enums.NodeJobCreator,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_int_,DiGi.Node.PostgreSQL.Classes.NodeAiRun,int,System.Threading.CancellationToken).accessTokenId'></a>

`accessTokenId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The token that asked for the job, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeJobAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeJob,DiGi.Node.Enums.NodeJobCreator,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_int_,DiGi.Node.PostgreSQL.Classes.NodeAiRun,int,System.Threading.CancellationToken).resumeFromJobId'></a>

`resumeFromJobId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The job "Run again" continues from \(D102\): its checkpoint is taken over when the package is the same\. Null for a new job\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeJobAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeJob,DiGi.Node.Enums.NodeJobCreator,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_int_,DiGi.Node.PostgreSQL.Classes.NodeAiRun,int,System.Threading.CancellationToken).minimumWindowsBuild'></a>

`minimumWindowsBuild` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The oldest Windows build that gets jobs, as the claim asks it, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeJobAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeJob,DiGi.Node.Enums.NodeJobCreator,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_int_,DiGi.Node.PostgreSQL.Classes.NodeAiRun,int,System.Threading.CancellationToken).nodeAiRun'></a>

`nodeAiRun` [NodeAiRun](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeAiRun 'DiGi\.Node\.PostgreSQL\.Classes\.NodeAiRun')

The run as the AI permissions need it, required when a model asks and refused when the user does, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeJobAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeJob,DiGi.Node.Enums.NodeJobCreator,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_int_,DiGi.Node.PostgreSQL.Classes.NodeAiRun,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeJobAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeJob,DiGi.Node.Enums.NodeJobCreator,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_int_,DiGi.Node.PostgreSQL.Classes.NodeAiRun,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeJobInsertResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeJobInsertResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeJobInsertResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the request, and the job\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeJobEventAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_System.Guid_,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken)'></a>

## Modify\.InsertNodeJobEventAsync\(this NpgsqlConnection, IEnumerable\<Guid\>, NodeEventType, NodeEventSeverity, NodeEventActor, int, CancellationToken\) Method

Records one event for the creator of each job, with the script, the reason and the machine\. It is called inside the transaction of the change it records, after the change\.

Only an owner of the machine is told its Windows name; anybody else gets the name it was given, if any (07 §7).

A job of a workflow gets none: a workflow is told about as a whole (17 §3.5).

```csharp
public static System.Threading.Tasks.Task<int> InsertNodeJobEventAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Collections.Generic.IEnumerable<System.Guid>? jobIds, DiGi.Node.Enums.NodeEventType nodeEventType, DiGi.Node.Enums.NodeEventSeverity nodeEventSeverity, DiGi.Node.Enums.NodeEventActor nodeEventActor, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeJobEventAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_System.Guid_,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeJobEventAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_System.Guid_,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken).jobIds'></a>

`jobIds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The jobs\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeJobEventAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_System.Guid_,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken).nodeEventType'></a>

`nodeEventType` [DiGi\.Node\.Enums\.NodeEventType](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventtype 'DiGi\.Node\.Enums\.NodeEventType')

What happened\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeJobEventAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_System.Guid_,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken).nodeEventSeverity'></a>

`nodeEventSeverity` [DiGi\.Node\.Enums\.NodeEventSeverity](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventseverity 'DiGi\.Node\.Enums\.NodeEventSeverity')

How loudly it is told\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeJobEventAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_System.Guid_,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken).nodeEventActor'></a>

`nodeEventActor` [DiGi\.Node\.Enums\.NodeEventActor](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventactor 'DiGi\.Node\.Enums\.NodeEventActor')

Who caused it\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeJobEventAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_System.Guid_,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeJobEventAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_System.Guid_,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of events written, or \-1 without a connection\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeLongWaitingJobEventsAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Modify\.InsertNodeLongWaitingJobEventsAsync\(this NpgsqlConnection, int, CancellationToken\) Method

Tells the creator of each single job that has waited for a machine for all but one day of `jobs.waitingDays` that it ends tomorrow \(17 §3\.3, D95\), once for each time it began to wait\.

```csharp
public static System.Threading.Tasks.Task<int> InsertNodeLongWaitingJobEventsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeLongWaitingJobEventsAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeLongWaitingJobEventsAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeLongWaitingJobEventsAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of events written, or \-1 without a connection or readable settings\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeMachineTimelyEventsAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Modify\.InsertNodeMachineTimelyEventsAsync\(this NpgsqlConnection, int, CancellationToken\) Method

Writes the events that only time causes for a machine \(17 §7\.2\): it went offline while it held a job, it has been offline for 24 hours, it came back after that, and it has been unused for 83 days\.

Each is told once per silence of the machine, and a short flap of less than ten minutes is one event. One event per machine, not one per job it held: the owners are told, and for a job that is interrupted also its creator, never the creator of a workflow's job. The caller skips this in the startup grace.

```csharp
public static System.Threading.Tasks.Task<int> InsertNodeMachineTimelyEventsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeMachineTimelyEventsAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeMachineTimelyEventsAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeMachineTimelyEventsAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of events written, or \-1 without a connection\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeOwnerEventAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken)'></a>

## Modify\.InsertNodeOwnerEventAsync\(this NpgsqlConnection, Guid, NodeEventType, NodeEventSeverity, NodeEventActor, int, CancellationToken\) Method

Records one event about a machine for each of its active owners, with the name of the machine\. It is called inside the transaction of the change it records\.

```csharp
public static System.Threading.Tasks.Task<int> InsertNodeOwnerEventAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid nodeId, DiGi.Node.Enums.NodeEventType nodeEventType, DiGi.Node.Enums.NodeEventSeverity nodeEventSeverity, DiGi.Node.Enums.NodeEventActor nodeEventActor, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeOwnerEventAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeOwnerEventAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeOwnerEventAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken).nodeEventType'></a>

`nodeEventType` [DiGi\.Node\.Enums\.NodeEventType](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventtype 'DiGi\.Node\.Enums\.NodeEventType')

What happened\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeOwnerEventAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken).nodeEventSeverity'></a>

`nodeEventSeverity` [DiGi\.Node\.Enums\.NodeEventSeverity](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventseverity 'DiGi\.Node\.Enums\.NodeEventSeverity')

How loudly it is told\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeOwnerEventAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken).nodeEventActor'></a>

`nodeEventActor` [DiGi\.Node\.Enums\.NodeEventActor](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventactor 'DiGi\.Node\.Enums\.NodeEventActor')

Who caused it\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeOwnerEventAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeOwnerEventAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of events written, or \-1 without a connection\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,byte[],int,System.Threading.CancellationToken)'></a>

## Modify\.InsertNodePackageAsync\(this NpgsqlConnection, Guid, PackageManifest, string, byte\[\], NodeSignatureAlgorithm, byte\[\], string, NodeUser, NodePackageCreator, string, byte\[\], int, CancellationToken\) Method

Adds a package, with the columns the claim filters on taken from its manifest\. The signature is stored as given; checking it is the caller's duty\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome> InsertNodePackageAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid id, DiGi.Node.Classes.PackageManifest? packageManifest, string? sha256, byte[]? signature, DiGi.Node.Enums.NodeSignatureAlgorithm nodeSignatureAlgorithm, byte[]? content, string? contentPath, DiGi.Node.Classes.NodeUser? nodeUser, DiGi.Node.Enums.NodePackageCreator nodePackageCreator, string? source, byte[]? manifestBytes=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,byte[],int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,byte[],int,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the package\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,byte[],int,System.Threading.CancellationToken).packageManifest'></a>

`packageManifest` [DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')

The manifest\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,byte[],int,System.Threading.CancellationToken).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 of the ZIP, the content address\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,byte[],int,System.Threading.CancellationToken).signature'></a>

`signature` [System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The signature over the canonical manifest bytes\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,byte[],int,System.Threading.CancellationToken).nodeSignatureAlgorithm'></a>

`nodeSignatureAlgorithm` [DiGi\.Node\.Enums\.NodeSignatureAlgorithm](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodesignaturealgorithm 'DiGi\.Node\.Enums\.NodeSignatureAlgorithm')

The algorithm of the signature\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,byte[],int,System.Threading.CancellationToken).content'></a>

`content` [System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The ZIP, or null when it is stored as a file\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,byte[],int,System.Threading.CancellationToken).contentPath'></a>

`contentPath` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file of the ZIP in the package store, or null when the ZIP is stored here\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,byte[],int,System.Threading.CancellationToken).nodeUser'></a>

`nodeUser` [DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')

The account that owns a user package, or null for a system package\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,byte[],int,System.Threading.CancellationToken).nodePackageCreator'></a>

`nodePackageCreator` [DiGi\.Node\.Enums\.NodePackageCreator](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodepackagecreator 'DiGi\.Node\.Enums\.NodePackageCreator')

Who created the package\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,byte[],int,System.Threading.CancellationToken).source'></a>

`source` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The C\# source of a user package, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,byte[],int,System.Threading.CancellationToken).manifestBytes'></a>

`manifestBytes` [System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The manifest bytes exactly as received, which the manifest route serves \(D6\); the jsonb copy is for the claim's filters and is never signed over\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,byte[],int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,byte[],int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeInsertOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeInsertOutcome')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the request: added, the same content already stored, the name and version taken, or an incomplete request\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodePairingAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodePairing,int,System.Threading.CancellationToken)'></a>

## Modify\.InsertNodePairingAsync\(this NpgsqlConnection, NodePairing, int, CancellationToken\) Method

Adds a pairing request: the codes, the reported machine with its hardware, and its public key\. No event is recorded here; the approval tells the account\.

```csharp
public static System.Threading.Tasks.Task<System.Nullable<bool>> InsertNodePairingAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, DiGi.Node.Classes.NodePairing? nodePairing, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodePairingAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodePairing,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodePairingAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodePairing,int,System.Threading.CancellationToken).nodePairing'></a>

`nodePairing` [DiGi\.Node\.Classes\.NodePairing](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepairing 'DiGi\.Node\.Classes\.NodePairing')

The pairing request: codes, machine, hardware, public key and expiry\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodePairingAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodePairing,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodePairingAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodePairing,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the row was added, false when the input is invalid or the device code is already known, or null without a connection or when the tables are missing\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeRowAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.Node,string,int,System.Threading.CancellationToken)'></a>

## Modify\.InsertNodeRowAsync\(this NpgsqlConnection, Node, string, int, CancellationToken\) Method

Adds a machine row with the accepted owner row of the account that pairs it\. It is called inside the transaction of the change it belongs to, with no limit check of its own\.

The hardware reported at pairing becomes the machine's first specification (decision D5). An id or a public key that is already known adds nothing.

```csharp
public static System.Threading.Tasks.Task<bool> InsertNodeRowAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, DiGi.Node.Classes.Node? node, string? publicKey, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeRowAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.Node,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeRowAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.Node,string,int,System.Threading.CancellationToken).node'></a>

`node` [DiGi\.Node\.Classes\.Node](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.node 'DiGi\.Node\.Classes\.Node')

The machine: its id, account, kind of key, name and first specification\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeRowAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.Node,string,int,System.Threading.CancellationToken).publicKey'></a>

`publicKey` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The public part of its key, SPKI Base64\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeRowAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.Node,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeRowAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.Node,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when one machine row was added, false when the input is invalid or the id or the key is already known\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeRunSetupAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeRunSetup,int,long,int,System.Threading.CancellationToken)'></a>

## Modify\.InsertNodeRunSetupAsync\(this NpgsqlConnection, NodeRunSetup, int, long, int, CancellationToken\) Method

Stores a new saved setup of an account, unless the account holds as many as it may\.

The count and the insert are one step under a lock of the account, so two at once cannot both take the last place.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome> InsertNodeRunSetupAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, DiGi.Node.Classes.NodeRunSetup? nodeRunSetup, int userId, long countMax, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeRunSetupAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeRunSetup,int,long,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeRunSetupAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeRunSetup,int,long,int,System.Threading.CancellationToken).nodeRunSetup'></a>

`nodeRunSetup` [DiGi\.Node\.Classes\.NodeRunSetup](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.noderunsetup 'DiGi\.Node\.Classes\.NodeRunSetup')

The setup\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeRunSetupAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeRunSetup,int,long,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeRunSetupAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeRunSetup,int,long,int,System.Threading.CancellationToken).countMax'></a>

`countMax` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The most setups an account may hold\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeRunSetupAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeRunSetup,int,long,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeRunSetupAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeRunSetup,int,long,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeInsertOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeInsertOutcome')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
[Inserted](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome.Inserted 'DiGi\.Node\.PostgreSQL\.Enums\.NodeInsertOutcome\.Inserted'); [LimitReached](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome.LimitReached 'DiGi\.Node\.PostgreSQL\.Enums\.NodeInsertOutcome\.LimitReached'); [Conflict](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome.Conflict 'DiGi\.Node\.PostgreSQL\.Enums\.NodeInsertOutcome\.Conflict') when the account has a setup of that name; [Unavailable](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome.Unavailable 'DiGi\.Node\.PostgreSQL\.Enums\.NodeInsertOutcome\.Unavailable') without a connection\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeSessionAsync(thisNpgsql.NpgsqlConnection,string,System.Guid,string,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken)'></a>

## Modify\.InsertNodeSessionAsync\(this NpgsqlConnection, string, Guid, string, Nullable\<DateTimeOffset\>, int, CancellationToken\) Method

Adds a session of a machine: the hash of the session token, the machine, and the hash of the public key that signs its requests\.

```csharp
public static System.Threading.Tasks.Task<System.Nullable<bool>> InsertNodeSessionAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, string? tokenHash, System.Guid nodeId, string? keyPublicHash, System.Nullable<System.DateTimeOffset> expiresAt, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeSessionAsync(thisNpgsql.NpgsqlConnection,string,System.Guid,string,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeSessionAsync(thisNpgsql.NpgsqlConnection,string,System.Guid,string,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).tokenHash'></a>

`tokenHash` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The hash of the session token the machine will carry\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeSessionAsync(thisNpgsql.NpgsqlConnection,string,System.Guid,string,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine the session belongs to\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeSessionAsync(thisNpgsql.NpgsqlConnection,string,System.Guid,string,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).keyPublicHash'></a>

`keyPublicHash` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The hash of the public key that signed the session\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeSessionAsync(thisNpgsql.NpgsqlConnection,string,System.Guid,string,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).expiresAt'></a>

`expiresAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

When the session stops being valid\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeSessionAsync(thisNpgsql.NpgsqlConnection,string,System.Guid,string,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeSessionAsync(thisNpgsql.NpgsqlConnection,string,System.Guid,string,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the session was added, false when the token is already known, or null when the input is invalid, without a connection, or when the tables are missing\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun,long,DiGi.Node.PostgreSQL.Classes.NodeAiRun,int,System.Threading.CancellationToken)'></a>

## Modify\.InsertNodeWorkflowAsync\(this NpgsqlConnection, NodeWorkflowRun, long, NodeAiRun, int, CancellationToken\) Method

Stores a new workflow with its steps, all waiting\. `AdvanceNodeWorkflowAsync` makes the jobs\.

The definition and the parameters must be checked before. Here only what other requests of the account can change at the same time is checked again: the request id, the limits, the artifacts and the storage.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeWorkflowInsertResult> InsertNodeWorkflowAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun? nodeWorkflowRun, long reservedBytes, DiGi.Node.PostgreSQL.Classes.NodeAiRun? nodeAiRun=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun,long,DiGi.Node.PostgreSQL.Classes.NodeAiRun,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun,long,DiGi.Node.PostgreSQL.Classes.NodeAiRun,int,System.Threading.CancellationToken).nodeWorkflowRun'></a>

`nodeWorkflowRun` [NodeWorkflowRun](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun 'DiGi\.Node\.PostgreSQL\.Classes\.NodeWorkflowRun')

The run\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun,long,DiGi.Node.PostgreSQL.Classes.NodeAiRun,int,System.Threading.CancellationToken).reservedBytes'></a>

`reservedBytes` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The storage to reserve for its outputs\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun,long,DiGi.Node.PostgreSQL.Classes.NodeAiRun,int,System.Threading.CancellationToken).nodeAiRun'></a>

`nodeAiRun` [NodeAiRun](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeAiRun 'DiGi\.Node\.PostgreSQL\.Classes\.NodeAiRun')

The run as the AI permissions need it, required when a model asks and refused when the user does, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun,long,DiGi.Node.PostgreSQL.Classes.NodeAiRun,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun,long,DiGi.Node.PostgreSQL.Classes.NodeAiRun,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeWorkflowInsertResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeWorkflowInsertResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeWorkflowInsertResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What happened, and the workflow\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeWorkflowEventAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_System.Guid_,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,System.Text.Json.Nodes.JsonObject,int,System.Threading.CancellationToken)'></a>

## Modify\.InsertNodeWorkflowEventAsync\(this NpgsqlConnection, IEnumerable\<Guid\>, NodeEventType, NodeEventSeverity, NodeEventActor, JsonObject, int, CancellationToken\) Method

Records one event for the owner of each workflow, with the name and version of its definition \(17 §3\.5\)\. It is called inside the transaction of the change it records\.

```csharp
public static System.Threading.Tasks.Task<int> InsertNodeWorkflowEventAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Collections.Generic.IEnumerable<System.Guid>? workflowIds, DiGi.Node.Enums.NodeEventType nodeEventType, DiGi.Node.Enums.NodeEventSeverity nodeEventSeverity, DiGi.Node.Enums.NodeEventActor nodeEventActor, System.Text.Json.Nodes.JsonObject? data=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeWorkflowEventAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_System.Guid_,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,System.Text.Json.Nodes.JsonObject,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeWorkflowEventAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_System.Guid_,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,System.Text.Json.Nodes.JsonObject,int,System.Threading.CancellationToken).workflowIds'></a>

`workflowIds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The workflows\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeWorkflowEventAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_System.Guid_,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,System.Text.Json.Nodes.JsonObject,int,System.Threading.CancellationToken).nodeEventType'></a>

`nodeEventType` [DiGi\.Node\.Enums\.NodeEventType](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventtype 'DiGi\.Node\.Enums\.NodeEventType')

What happened\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeWorkflowEventAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_System.Guid_,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,System.Text.Json.Nodes.JsonObject,int,System.Threading.CancellationToken).nodeEventSeverity'></a>

`nodeEventSeverity` [DiGi\.Node\.Enums\.NodeEventSeverity](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventseverity 'DiGi\.Node\.Enums\.NodeEventSeverity')

How loudly it is told\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeWorkflowEventAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_System.Guid_,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,System.Text.Json.Nodes.JsonObject,int,System.Threading.CancellationToken).nodeEventActor'></a>

`nodeEventActor` [DiGi\.Node\.Enums\.NodeEventActor](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventactor 'DiGi\.Node\.Enums\.NodeEventActor')

Who caused it\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeWorkflowEventAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_System.Guid_,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,System.Text.Json.Nodes.JsonObject,int,System.Threading.CancellationToken).data'></a>

`data` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

Further values of the message: names, counts and reasons, never a secret, an input or a result; or null\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeWorkflowEventAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_System.Guid_,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,System.Text.Json.Nodes.JsonObject,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeWorkflowEventAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_System.Guid_,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,System.Text.Json.Nodes.JsonObject,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of events written, or \-1 without a connection\.

<a name='DiGi.Node.PostgreSQL.Modify.LapseNodePendingKeysAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Modify\.LapseNodePendingKeysAsync\(this NpgsqlConnection, int, CancellationToken\) Method

Clears the pending key of every machine whose waiting has lapsed \(04 §2\.1 rule 6\)\. No event is recorded\.

```csharp
public static System.Threading.Tasks.Task<int> LapseNodePendingKeysAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.LapseNodePendingKeysAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.LapseNodePendingKeysAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.LapseNodePendingKeysAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of machines whose pending key was cleared, or \-1 without a connection\.

<a name='DiGi.Node.PostgreSQL.Modify.LockNodeAccountAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken)'></a>

## Modify\.LockNodeAccountAsync\(this NpgsqlConnection, int, int, CancellationToken\) Method

Takes the two locks a change to the limits or the workflows of an account needs, until the transaction ends: the shared lock of the service, so it is not stopped meanwhile, and the lock of the account\.

```csharp
public static System.Threading.Tasks.Task<bool> LockNodeAccountAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.LockNodeAccountAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, inside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.LockNodeAccountAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Modify.LockNodeAccountAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.LockNodeAccountAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the locks are held; false without a connection\.

<a name='DiGi.Node.PostgreSQL.Modify.MarkNodeEventsReadAsync(thisNpgsql.NpgsqlConnection,int,System.Collections.Generic.IEnumerable_System.Guid_,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken)'></a>

## Modify\.MarkNodeEventsReadAsync\(this NpgsqlConnection, int, IEnumerable\<Guid\>, Nullable\<DateTimeOffset\>, int, CancellationToken\) Method

Marks events of one account as read \(04 §6\): the ones named by their ids, or every one written up to a time\.

Only the account's own events are touched; an id that is not one of them is ignored, never reported. An event that is already read keeps the time it was read at. A decision is marked read like any event: it stays a banner until it is resolved, which is another change.

```csharp
public static System.Threading.Tasks.Task<int> MarkNodeEventsReadAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, int userId, System.Collections.Generic.IEnumerable<System.Guid>? ids, System.Nullable<System.DateTimeOffset> upTo, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.MarkNodeEventsReadAsync(thisNpgsql.NpgsqlConnection,int,System.Collections.Generic.IEnumerable_System.Guid_,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.MarkNodeEventsReadAsync(thisNpgsql.NpgsqlConnection,int,System.Collections.Generic.IEnumerable_System.Guid_,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the account that reads\.

<a name='DiGi.Node.PostgreSQL.Modify.MarkNodeEventsReadAsync(thisNpgsql.NpgsqlConnection,int,System.Collections.Generic.IEnumerable_System.Guid_,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).ids'></a>

`ids` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The ids of the events to mark, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.MarkNodeEventsReadAsync(thisNpgsql.NpgsqlConnection,int,System.Collections.Generic.IEnumerable_System.Guid_,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).upTo'></a>

`upTo` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The time up to which, inclusive, every event of the account is marked, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.MarkNodeEventsReadAsync(thisNpgsql.NpgsqlConnection,int,System.Collections.Generic.IEnumerable_System.Guid_,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.MarkNodeEventsReadAsync(thisNpgsql.NpgsqlConnection,int,System.Collections.Generic.IEnumerable_System.Guid_,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of events that were marked, 0 when neither ids nor a time are given or the table is missing; \-1 without a connection\.

<a name='DiGi.Node.PostgreSQL.Modify.PinNodeArtifactAsync(thisNpgsql.NpgsqlConnection,string,int,bool,int,System.Threading.CancellationToken)'></a>

## Modify\.PinNodeArtifactAsync\(this NpgsqlConnection, string, int, bool, int, CancellationToken\) Method

Keeps an artifact of an account until it is released, or releases it \(18 §4\.3\)\.

```csharp
public static System.Threading.Tasks.Task<System.Nullable<bool>> PinNodeArtifactAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, string? sha256, int userId, bool pinned, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.PinNodeArtifactAsync(thisNpgsql.NpgsqlConnection,string,int,bool,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Modify.PinNodeArtifactAsync(thisNpgsql.NpgsqlConnection,string,int,bool,int,System.Threading.CancellationToken).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The id of the artifact\.

<a name='DiGi.Node.PostgreSQL.Modify.PinNodeArtifactAsync(thisNpgsql.NpgsqlConnection,string,int,bool,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Modify.PinNodeArtifactAsync(thisNpgsql.NpgsqlConnection,string,int,bool,int,System.Threading.CancellationToken).pinned'></a>

`pinned` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The answer whether it is kept\.

<a name='DiGi.Node.PostgreSQL.Modify.PinNodeArtifactAsync(thisNpgsql.NpgsqlConnection,string,int,bool,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.PinNodeArtifactAsync(thisNpgsql.NpgsqlConnection,string,int,bool,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the account has the artifact; false when it does not, or its time is over; null without a connection\.

<a name='DiGi.Node.PostgreSQL.Modify.RaiseNodeAlarmAsync(thisNpgsql.NpgsqlConnection,string,DiGi.Node.Enums.NodeEventSeverity,System.Text.Json.Nodes.JsonObject,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeUser_,int,System.Threading.CancellationToken)'></a>

## Modify\.RaiseNodeAlarmAsync\(this NpgsqlConnection, string, NodeEventSeverity, JsonObject, IEnumerable\<NodeUser\>, int, CancellationToken\) Method

Raises an operator alarm \(17 §3\.6, D92\): it is stored once and told to each account in [nodeUsers](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Modify.RaiseNodeAlarmAsync(thisNpgsql.NpgsqlConnection,string,DiGi.Node.Enums.NodeEventSeverity,System.Text.Json.Nodes.JsonObject,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeUser_,int,System.Threading.CancellationToken).nodeUsers 'DiGi\.Node\.PostgreSQL\.Modify\.RaiseNodeAlarmAsync\(this Npgsql\.NpgsqlConnection, string, DiGi\.Node\.Enums\.NodeEventSeverity, System\.Text\.Json\.Nodes\.JsonObject, System\.Collections\.Generic\.IEnumerable\<DiGi\.Node\.Classes\.NodeUser\>, int, System\.Threading\.CancellationToken\)\.nodeUsers'), in the same transaction, as an event of type [DiGi\.Node\.Enums\.NodeEventType\.OperatorAlarm](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventtype.operatoralarm 'DiGi\.Node\.Enums\.NodeEventType\.OperatorAlarm') in the category Operator\.

An alarm is raised once and again only after it was over: while an alarm with the same key is open nothing is stored and nobody is told again, and [CloseNodeAlarmAsync\(this NpgsqlConnection, string, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Modify.CloseNodeAlarmAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Modify\.CloseNodeAlarmAsync\(this Npgsql\.NpgsqlConnection, string, int, System\.Threading\.CancellationToken\)') ends it. Without accounts the alarm is stored and only the server log tells it.

The data is checked by [DiGi\.Node\.Query\.IsNodeAlarmData\(System\.Text\.Json\.Nodes\.JsonObject\)](https://learn.microsoft.com/en-us/dotnet/api/digi.node.query.isnodealarmdata#digi-node-query-isnodealarmdata(system-text-json-nodes-jsonobject) 'DiGi\.Node\.Query\.IsNodeAlarmData\(System\.Text\.Json\.Nodes\.JsonObject\)'): the text of the alarm and the name of the machine or step, never a job's input, result or log, and no secret.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeAlarmRaiseResult> RaiseNodeAlarmAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, string? key, DiGi.Node.Enums.NodeEventSeverity nodeEventSeverity, System.Text.Json.Nodes.JsonObject? data, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.NodeUser>? nodeUsers=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.RaiseNodeAlarmAsync(thisNpgsql.NpgsqlConnection,string,DiGi.Node.Enums.NodeEventSeverity,System.Text.Json.Nodes.JsonObject,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeUser_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.RaiseNodeAlarmAsync(thisNpgsql.NpgsqlConnection,string,DiGi.Node.Enums.NodeEventSeverity,System.Text.Json.Nodes.JsonObject,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeUser_,int,System.Threading.CancellationToken).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

What the alarm is about, one of [DiGi\.Node\.Constants\.AlarmKey](https://learn.microsoft.com/en-us/dotnet/api/digi.node.constants.alarmkey 'DiGi\.Node\.Constants\.AlarmKey'); at most 100 characters\.

<a name='DiGi.Node.PostgreSQL.Modify.RaiseNodeAlarmAsync(thisNpgsql.NpgsqlConnection,string,DiGi.Node.Enums.NodeEventSeverity,System.Text.Json.Nodes.JsonObject,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeUser_,int,System.Threading.CancellationToken).nodeEventSeverity'></a>

`nodeEventSeverity` [DiGi\.Node\.Enums\.NodeEventSeverity](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventseverity 'DiGi\.Node\.Enums\.NodeEventSeverity')

How important the alarm is, shown in the bell\.

<a name='DiGi.Node.PostgreSQL.Modify.RaiseNodeAlarmAsync(thisNpgsql.NpgsqlConnection,string,DiGi.Node.Enums.NodeEventSeverity,System.Text.Json.Nodes.JsonObject,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeUser_,int,System.Threading.CancellationToken).data'></a>

`data` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The data of the alarm: `alarm` \(its text\) and the names it is about\.

<a name='DiGi.Node.PostgreSQL.Modify.RaiseNodeAlarmAsync(thisNpgsql.NpgsqlConnection,string,DiGi.Node.Enums.NodeEventSeverity,System.Text.Json.Nodes.JsonObject,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeUser_,int,System.Threading.CancellationToken).nodeUsers'></a>

`nodeUsers` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The accounts that are told, the operators; null or empty for none\. An account that is listed twice is told once\.

<a name='DiGi.Node.PostgreSQL.Modify.RaiseNodeAlarmAsync(thisNpgsql.NpgsqlConnection,string,DiGi.Node.Enums.NodeEventSeverity,System.Text.Json.Nodes.JsonObject,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeUser_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.RaiseNodeAlarmAsync(thisNpgsql.NpgsqlConnection,string,DiGi.Node.Enums.NodeEventSeverity,System.Text.Json.Nodes.JsonObject,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeUser_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeAlarmRaiseResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeAlarmRaiseResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeAlarmRaiseResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the request, and the number of events written\.

<a name='DiGi.Node.PostgreSQL.Modify.RaiseNodeJobMemoryLimitAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken)'></a>

## Modify\.RaiseNodeJobMemoryLimitAsync\(this NpgsqlConnection, Guid, int, CancellationToken\) Method

Queues a job of a mapped step again, once, with the most memory its signed manifest allows \(25 §2, D126\), so one large element does not cost its whole part\.

Nothing is done for a single job, for a user's package, without an upper end, for a job whose limit was raised before, without an attempt left, or when no machine the job may go to gives a job that much.

```csharp
public static System.Threading.Tasks.Task<bool> RaiseNodeJobMemoryLimitAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid jobId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.RaiseNodeJobMemoryLimitAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, inside the transaction that holds the row of the job\.

<a name='DiGi.Node.PostgreSQL.Modify.RaiseNodeJobMemoryLimitAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job that needed more memory than it had\.

<a name='DiGi.Node.PostgreSQL.Modify.RaiseNodeJobMemoryLimitAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.RaiseNodeJobMemoryLimitAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the job waits again\.

<a name='DiGi.Node.PostgreSQL.Modify.ReconcileNodeAccountsAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Interfaces.IUserDirectory,int,System.Threading.CancellationToken)'></a>

## Modify\.ReconcileNodeAccountsAsync\(this NpgsqlConnection, IUserDirectory, int, CancellationToken\) Method

Brings node\_main in line with the accounts that exist \(05 §1\.2\)\. Run it once a day\.

The e-mail copies of existing accounts are refreshed, by the account id only. A missing account is marked; after seven days its machines are revoked where it was the last owner, its grants are revoked its unfinished jobs and workflows are canceled and its artifact references expire. One run later its remaining data is deleted, so no row carries its id. An account that is back is unmarked. When the directory cannot be read, nothing changes.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeReconcileResult?> ReconcileNodeAccountsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, DiGi.Node.Interfaces.IUserDirectory? userDirectory, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.ReconcileNodeAccountsAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Interfaces.IUserDirectory,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.ReconcileNodeAccountsAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Interfaces.IUserDirectory,int,System.Threading.CancellationToken).userDirectory'></a>

`userDirectory` [DiGi\.Node\.Interfaces\.IUserDirectory](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.iuserdirectory 'DiGi\.Node\.Interfaces\.IUserDirectory')

The directory of the accounts\.

<a name='DiGi.Node.PostgreSQL.Modify.ReconcileNodeAccountsAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Interfaces.IUserDirectory,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.ReconcileNodeAccountsAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Interfaces.IUserDirectory,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeReconcileResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeReconcileResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeReconcileResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What changed, or null when nothing could be done\.

<a name='DiGi.Node.PostgreSQL.Modify.ReleaseNodeWorkflowArtifactsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,System.Nullable_int_,int,System.Threading.CancellationToken)'></a>

## Modify\.ReleaseNodeWorkflowArtifactsAsync\(this NpgsqlConnection, List\<NodeSettingResult\>, Nullable\<int\>, int, CancellationToken\) Method

Gives a date to every artifact that no running workflow of its account uses any more: intermediate ones are kept a few days, results and uploads longer \(18 §4\.3\)\.

While a workflow runs, the references of what it uses have no date. The timer calls this too, because an output may still arrive after its workflow ended.

```csharp
public static System.Threading.Tasks.Task<System.Nullable<int>> ReleaseNodeWorkflowArtifactsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Collections.Generic.List<DiGi.Node.Classes.NodeSettingResult>? nodeSettingResults, System.Nullable<int> userId=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.ReleaseNodeWorkflowArtifactsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,System.Nullable_int_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Modify.ReleaseNodeWorkflowArtifactsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,System.Nullable_int_,int,System.Threading.CancellationToken).nodeSettingResults'></a>

`nodeSettingResults` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeSettingResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodesettingresult 'DiGi\.Node\.Classes\.NodeSettingResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

The settings, for the time artifacts are kept\.

<a name='DiGi.Node.PostgreSQL.Modify.ReleaseNodeWorkflowArtifactsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,System.Nullable_int_,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The account, or null for all\.

<a name='DiGi.Node.PostgreSQL.Modify.ReleaseNodeWorkflowArtifactsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,System.Nullable_int_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.ReleaseNodeWorkflowArtifactsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,System.Nullable_int_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of artifacts that got a date, or null when nothing could be done\.

<a name='DiGi.Node.PostgreSQL.Modify.RemoveNodeDisputeMarkAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken)'></a>

## Modify\.RemoveNodeDisputeMarkAsync\(this NpgsqlConnection, Guid, int, CancellationToken\) Method

Removes the dispute mark of a machine with its job and evidence and keeps the time of the mark in `disputed_history`, from which the marks within [DiGi\.Node\.Constants\.Duration\.DisputeWindow](https://learn.microsoft.com/en-us/dotnet/api/digi.node.constants.duration.disputewindow 'DiGi\.Node\.Constants\.Duration\.DisputeWindow') are counted \(07 §6\)\. Times older than that window before this mark are dropped\. It is called inside the transaction that holds the row of the machine\.

```csharp
public static System.Threading.Tasks.Task<bool> RemoveNodeDisputeMarkAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid nodeId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.RemoveNodeDisputeMarkAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Modify.RemoveNodeDisputeMarkAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine\.

<a name='DiGi.Node.PostgreSQL.Modify.RemoveNodeDisputeMarkAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.RemoveNodeDisputeMarkAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when a mark was removed, false when there is none or no connection\.

<a name='DiGi.Node.PostgreSQL.Modify.RenewNodeJobTokenAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,string,int,System.Threading.CancellationToken)'></a>

## Modify\.RenewNodeJobTokenAsync\(this NpgsqlConnection, Guid, Guid, string, int, CancellationToken\) Method

Renews the job token of a running job: a new secret replaces the old one \(04 §4\.2\)\.

Only for the claim that holds the job now, so a token of an interrupted or moved job never renews. The row has no job-token expiry column: the token is valid while the claim and its lease are, and its 15 minutes travel in the answer.

```csharp
public static System.Threading.Tasks.Task<System.Nullable<bool>> RenewNodeJobTokenAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid jobId, System.Guid claimId, string? jobTokenHash, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.RenewNodeJobTokenAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Modify.RenewNodeJobTokenAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,string,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Modify.RenewNodeJobTokenAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,string,int,System.Threading.CancellationToken).claimId'></a>

`claimId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The claim that holds it\.

<a name='DiGi.Node.PostgreSQL.Modify.RenewNodeJobTokenAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,string,int,System.Threading.CancellationToken).jobTokenHash'></a>

`jobTokenHash` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 of the new token\.

<a name='DiGi.Node.PostgreSQL.Modify.RenewNodeJobTokenAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.RenewNodeJobTokenAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when it was renewed, false when the claim is not the job's current one, or null without a connection or tables\.

<a name='DiGi.Node.PostgreSQL.Modify.ResetNodeSettingAsync(thisNpgsql.NpgsqlConnection,string,DiGi.Node.Enums.NodeSettingSource,DiGi.Node.Classes.NodeUser,string,int,System.Threading.CancellationToken)'></a>

## Modify\.ResetNodeSettingAsync\(this NpgsqlConnection, string, NodeSettingSource, NodeUser, string, int, CancellationToken\) Method

Removes the value of a setting at one level, so the next level or the default counts\. A reset that shortens a retention period waits like any other change that does\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeSettingChangeResult> ResetNodeSettingAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, string? key, DiGi.Node.Enums.NodeSettingSource nodeSettingSource, DiGi.Node.Classes.NodeUser? nodeUser, string? reason, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.ResetNodeSettingAsync(thisNpgsql.NpgsqlConnection,string,DiGi.Node.Enums.NodeSettingSource,DiGi.Node.Classes.NodeUser,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.ResetNodeSettingAsync(thisNpgsql.NpgsqlConnection,string,DiGi.Node.Enums.NodeSettingSource,DiGi.Node.Classes.NodeUser,string,int,System.Threading.CancellationToken).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The key of the setting\.

<a name='DiGi.Node.PostgreSQL.Modify.ResetNodeSettingAsync(thisNpgsql.NpgsqlConnection,string,DiGi.Node.Enums.NodeSettingSource,DiGi.Node.Classes.NodeUser,string,int,System.Threading.CancellationToken).nodeSettingSource'></a>

`nodeSettingSource` [DiGi\.Node\.Enums\.NodeSettingSource](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodesettingsource 'DiGi\.Node\.Enums\.NodeSettingSource')

The level: everybody, one account set by the operator, or the own value of a user\.

<a name='DiGi.Node.PostgreSQL.Modify.ResetNodeSettingAsync(thisNpgsql.NpgsqlConnection,string,DiGi.Node.Enums.NodeSettingSource,DiGi.Node.Classes.NodeUser,string,int,System.Threading.CancellationToken).nodeUser'></a>

`nodeUser` [DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')

The account of an account or user value; null for everybody\.

<a name='DiGi.Node.PostgreSQL.Modify.ResetNodeSettingAsync(thisNpgsql.NpgsqlConnection,string,DiGi.Node.Enums.NodeSettingSource,DiGi.Node.Classes.NodeUser,string,int,System.Threading.CancellationToken).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The reason, required for a change of the operator\.

<a name='DiGi.Node.PostgreSQL.Modify.ResetNodeSettingAsync(thisNpgsql.NpgsqlConnection,string,DiGi.Node.Enums.NodeSettingSource,DiGi.Node.Classes.NodeUser,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.ResetNodeSettingAsync(thisNpgsql.NpgsqlConnection,string,DiGi.Node.Enums.NodeSettingSource,DiGi.Node.Classes.NodeUser,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeSettingChangeResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeSettingChangeResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeSettingChangeResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the change\.

<a name='DiGi.Node.PostgreSQL.Modify.ResolveNodeDecisionsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_int_,int,System.Threading.CancellationToken)'></a>

## Modify\.ResolveNodeDecisionsAsync\(this NpgsqlConnection, IEnumerable\<int\>, int, CancellationToken\) Method

Closes the decisions about requests of AI models that no longer wait \(17 §2\), whatever ended them: the answer of the user, the time, a cancel or the operator\. From then on they are not pinned, not mailed and are deleted with the other events \(05 §5\)\.

The answer of the user calls it in its own transaction, so the bell is right at once; the sweep of each minute does the rest.

```csharp
public static System.Threading.Tasks.Task<int> ResolveNodeDecisionsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Collections.Generic.IEnumerable<int>? userIds, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.ResolveNodeDecisionsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_int_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Modify.ResolveNodeDecisionsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_int_,int,System.Threading.CancellationToken).userIds'></a>

`userIds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

Only these accounts, or null for all\.

<a name='DiGi.Node.PostgreSQL.Modify.ResolveNodeDecisionsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_int_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.ResolveNodeDecisionsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_int_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of decisions closed, or \-1 without a connection\.

<a name='DiGi.Node.PostgreSQL.Modify.ResumeNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,bool,string,int,System.Threading.CancellationToken)'></a>

## Modify\.ResumeNodeJobAsync\(this NpgsqlConnection, Guid, Guid, Guid, bool, string, int, CancellationToken\) Method

Lets the machine that held a job take it back \(16 §3, D59\)\.

With a live worker the claim stays and only its lease and token are new. Without one the job gets a new claim, counts an attempt and starts from its last checkpoint; a job that may not run again, or has no attempt left, expires instead. A repeat of the restart with the old claim answers the same new claim as long as it has not started. Nothing is taken back while the service is stopped, after the resume limit, or when another machine holds the job.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeTransitionResult> ResumeNodeJobAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid nodeId, System.Guid jobId, System.Guid claimId, bool workerAlive, string? jobTokenHash, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.ResumeNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,bool,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.ResumeNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,bool,string,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine that held the job\.

<a name='DiGi.Node.PostgreSQL.Modify.ResumeNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,bool,string,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Modify.ResumeNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,bool,string,int,System.Threading.CancellationToken).claimId'></a>

`claimId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The claim it held\.

<a name='DiGi.Node.PostgreSQL.Modify.ResumeNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,bool,string,int,System.Threading.CancellationToken).workerAlive'></a>

`workerAlive` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True when the worker still exists and can go on\.

<a name='DiGi.Node.PostgreSQL.Modify.ResumeNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,bool,string,int,System.Threading.CancellationToken).jobTokenHash'></a>

`jobTokenHash` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 of the new job token\.

<a name='DiGi.Node.PostgreSQL.Modify.ResumeNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,bool,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.ResumeNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,bool,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeTransitionResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeTransitionResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeTransitionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the change, and the job after it\.

<a name='DiGi.Node.PostgreSQL.Modify.ResumeNodeServiceAsync(thisNpgsql.NpgsqlConnection,string,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,int,System.Threading.CancellationToken)'></a>

## Modify\.ResumeNodeServiceAsync\(this NpgsqlConnection, string, NodeStartupGrace, int, CancellationToken\) Method

Ends the stop of the whole service, so waiting jobs can be claimed again\. The caller starts the startup grace anew\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeStopResult> ResumeNodeServiceAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, string? reason, DiGi.Node.PostgreSQL.Classes.NodeStartupGrace? nodeStartupGrace, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.ResumeNodeServiceAsync(thisNpgsql.NpgsqlConnection,string,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.ResumeNodeServiceAsync(thisNpgsql.NpgsqlConnection,string,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,int,System.Threading.CancellationToken).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Why the operator turns the service on\.

<a name='DiGi.Node.PostgreSQL.Modify.ResumeNodeServiceAsync(thisNpgsql.NpgsqlConnection,string,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,int,System.Threading.CancellationToken).nodeStartupGrace'></a>

`nodeStartupGrace` [NodeStartupGrace](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeStartupGrace 'DiGi\.Node\.PostgreSQL\.Classes\.NodeStartupGrace')

The grace that starts anew, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.ResumeNodeServiceAsync(thisNpgsql.NpgsqlConnection,string,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.ResumeNodeServiceAsync(thisNpgsql.NpgsqlConnection,string,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeStopResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeStopResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeStopResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the request, and the number of jobs it ended\.

<a name='DiGi.Node.PostgreSQL.Modify.RevokeNodeAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,DiGi.Node.Enums.NodeJobReason,int,System.Threading.CancellationToken)'></a>

## Modify\.RevokeNodeAsync\(this NpgsqlConnection, Guid, NodeEventType, NodeEventSeverity, NodeEventActor, NodeJobReason, int, CancellationToken\) Method

Removes a machine: it is revoked, its owners are told, every grant on it is revoked, its sessions end and its jobs are cancelled\.

The removal is idempotent and a repeat answers 200 (04 §1): an already revoked machine is answered as revoked. The event for the owners is written before their grants are revoked, so it reaches every one of them.

```csharp
public static System.Threading.Tasks.Task<System.Nullable<bool>> RevokeNodeAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid nodeId, DiGi.Node.Enums.NodeEventType nodeEventType, DiGi.Node.Enums.NodeEventSeverity nodeEventSeverity, DiGi.Node.Enums.NodeEventActor nodeEventActor, DiGi.Node.Enums.NodeJobReason nodeJobReason, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.RevokeNodeAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,DiGi.Node.Enums.NodeJobReason,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.RevokeNodeAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,DiGi.Node.Enums.NodeJobReason,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine\.

<a name='DiGi.Node.PostgreSQL.Modify.RevokeNodeAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,DiGi.Node.Enums.NodeJobReason,int,System.Threading.CancellationToken).nodeEventType'></a>

`nodeEventType` [DiGi\.Node\.Enums\.NodeEventType](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventtype 'DiGi\.Node\.Enums\.NodeEventType')

What happened, for the event of the owners\.

<a name='DiGi.Node.PostgreSQL.Modify.RevokeNodeAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,DiGi.Node.Enums.NodeJobReason,int,System.Threading.CancellationToken).nodeEventSeverity'></a>

`nodeEventSeverity` [DiGi\.Node\.Enums\.NodeEventSeverity](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventseverity 'DiGi\.Node\.Enums\.NodeEventSeverity')

How loudly it is told\.

<a name='DiGi.Node.PostgreSQL.Modify.RevokeNodeAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,DiGi.Node.Enums.NodeJobReason,int,System.Threading.CancellationToken).nodeEventActor'></a>

`nodeEventActor` [DiGi\.Node\.Enums\.NodeEventActor](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventactor 'DiGi\.Node\.Enums\.NodeEventActor')

Who caused it\.

<a name='DiGi.Node.PostgreSQL.Modify.RevokeNodeAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,DiGi.Node.Enums.NodeJobReason,int,System.Threading.CancellationToken).nodeJobReason'></a>

`nodeJobReason` [DiGi\.Node\.Enums\.NodeJobReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobreason 'DiGi\.Node\.Enums\.NodeJobReason')

Why the jobs of the machine end\.

<a name='DiGi.Node.PostgreSQL.Modify.RevokeNodeAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,DiGi.Node.Enums.NodeJobReason,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.RevokeNodeAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,DiGi.Node.Enums.NodeJobReason,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the machine is revoked after this call, false when there is no such machine, or null without a connection or tables\.

<a name='DiGi.Node.PostgreSQL.Modify.RevokeUnusedNodeKeysAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Modify\.RevokeUnusedNodeKeysAsync\(this NpgsqlConnection, int, CancellationToken\) Method

Disconnects every machine that has been unseen for too long \(04 §2\.1 rule 6\): its key is unused, so the machine goes\.

Each machine is removed with [RevokeNodeAsync\(this NpgsqlConnection, Guid, NodeEventType, NodeEventSeverity, NodeEventActor, NodeJobReason, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Modify.RevokeNodeAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,DiGi.Node.Enums.NodeJobReason,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Modify\.RevokeNodeAsync\(this Npgsql\.NpgsqlConnection, System\.Guid, DiGi\.Node\.Enums\.NodeEventType, DiGi\.Node\.Enums\.NodeEventSeverity, DiGi\.Node\.Enums\.NodeEventActor, DiGi\.Node\.Enums\.NodeJobReason, int, System\.Threading\.CancellationToken\)') in its own transaction, which tells its owners and ends its jobs.

```csharp
public static System.Threading.Tasks.Task<int> RevokeUnusedNodeKeysAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.RevokeUnusedNodeKeysAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.RevokeUnusedNodeKeysAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.RevokeUnusedNodeKeysAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of machines disconnected, or \-1 without a connection\.

<a name='DiGi.Node.PostgreSQL.Modify.SaveNodeAiPermissionAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,DiGi.Node.Classes.NodePermissionSettings,int,System.Threading.CancellationToken)'></a>

## Modify\.SaveNodeAiPermissionAsync\(this NpgsqlConnection, NodeUser, NodePermissionSubject, Nullable\<Guid\>, NodePermissionSettings, int, CancellationToken\) Method

Writes the permissions of one AI subject, with no check of them\.

```csharp
public static System.Threading.Tasks.Task<bool> SaveNodeAiPermissionAsync(this Npgsql.NpgsqlConnection npgsqlConnection, DiGi.Node.Classes.NodeUser nodeUser, DiGi.Node.Enums.NodePermissionSubject nodePermissionSubject, System.Nullable<System.Guid> accessTokenId, DiGi.Node.Classes.NodePermissionSettings nodePermissionSettings, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.SaveNodeAiPermissionAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,DiGi.Node.Classes.NodePermissionSettings,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, inside a transaction that holds the lock of the account\.

<a name='DiGi.Node.PostgreSQL.Modify.SaveNodeAiPermissionAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,DiGi.Node.Classes.NodePermissionSettings,int,System.Threading.CancellationToken).nodeUser'></a>

`nodeUser` [DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')

The account\.

<a name='DiGi.Node.PostgreSQL.Modify.SaveNodeAiPermissionAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,DiGi.Node.Classes.NodePermissionSettings,int,System.Threading.CancellationToken).nodePermissionSubject'></a>

`nodePermissionSubject` [DiGi\.Node\.Enums\.NodePermissionSubject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodepermissionsubject 'DiGi\.Node\.Enums\.NodePermissionSubject')

The kind of the subject\.

<a name='DiGi.Node.PostgreSQL.Modify.SaveNodeAiPermissionAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,DiGi.Node.Classes.NodePermissionSettings,int,System.Threading.CancellationToken).accessTokenId'></a>

`accessTokenId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The access token, or null for the AI Assistant\.

<a name='DiGi.Node.PostgreSQL.Modify.SaveNodeAiPermissionAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,DiGi.Node.Classes.NodePermissionSettings,int,System.Threading.CancellationToken).nodePermissionSettings'></a>

`nodePermissionSettings` [DiGi\.Node\.Classes\.NodePermissionSettings](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepermissionsettings 'DiGi\.Node\.Classes\.NodePermissionSettings')

The permissions\.

<a name='DiGi.Node.PostgreSQL.Modify.SaveNodeAiPermissionAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,DiGi.Node.Classes.NodePermissionSettings,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.SaveNodeAiPermissionAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,DiGi.Node.Classes.NodePermissionSettings,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when written; false when they are over the largest size\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeAiPauseAsync(thisNpgsql.NpgsqlConnection,int,bool,bool,bool,int,System.Threading.CancellationToken)'></a>

## Modify\.SetNodeAiPauseAsync\(this NpgsqlConnection, int, bool, bool, bool, int, CancellationToken\) Method

Switches all AI models of an account off or on \(19 §3\)\. Pausing ends every waiting request; jobs that exist go on unless
asked\. Switching them on again loosens, so it needs a fresh session\.

```csharp
public static System.Threading.Tasks.Task<(DiGi.Node.PostgreSQL.Enums.NodeAiOutcome Outcome,System.Collections.Generic.List<System.Guid> NodeIds)> SetNodeAiPauseAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, int userId, bool isPaused, bool isCancelJobs, bool isSessionFresh, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeAiPauseAsync(thisNpgsql.NpgsqlConnection,int,bool,bool,bool,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeAiPauseAsync(thisNpgsql.NpgsqlConnection,int,bool,bool,bool,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeAiPauseAsync(thisNpgsql.NpgsqlConnection,int,bool,bool,bool,int,System.Threading.CancellationToken).isPaused'></a>

`isPaused` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether to pause\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeAiPauseAsync(thisNpgsql.NpgsqlConnection,int,bool,bool,bool,int,System.Threading.CancellationToken).isCancelJobs'></a>

`isCancelJobs` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether to also cancel the queued and running jobs the models started\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeAiPauseAsync(thisNpgsql.NpgsqlConnection,int,bool,bool,bool,int,System.Threading.CancellationToken).isSessionFresh'></a>

`isSessionFresh` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the user signed in within the last hour\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeAiPauseAsync(thisNpgsql.NpgsqlConnection,int,bool,bool,bool,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeAiPauseAsync(thisNpgsql.NpgsqlConnection,int,bool,bool,bool,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[NodeAiOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeAiOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeAiOutcome')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What happened and the machines that have to stop a job\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeAiPermissionAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,string,DiGi.Node.Classes.NodePermissionSettings,bool,bool,int,System.Threading.CancellationToken)'></a>

## Modify\.SetNodeAiPermissionAsync\(this NpgsqlConnection, NodeUser, NodePermissionSubject, Nullable\<Guid\>, string, NodePermissionSettings, bool, bool, int, CancellationToken\) Method

Saves the permissions of one AI subject \(19 §6\)\. The moment a rule was made and the model that asked for it are the
server's: they are kept from the saved rule, never taken from the request\. A change that loosens needs a fresh session
and leaves a Security event\.

```csharp
public static System.Threading.Tasks.Task<(DiGi.Node.PostgreSQL.Enums.NodeAiOutcome Outcome,string? Error,System.Collections.Generic.List<System.Guid> NodeIds)> SetNodeAiPermissionAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, DiGi.Node.Classes.NodeUser? nodeUser, DiGi.Node.Enums.NodePermissionSubject nodePermissionSubject, System.Nullable<System.Guid> accessTokenId, string? tokenName, DiGi.Node.Classes.NodePermissionSettings? nodePermissionSettings, bool isSessionFresh, bool isCancelJobs, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeAiPermissionAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,string,DiGi.Node.Classes.NodePermissionSettings,bool,bool,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeAiPermissionAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,string,DiGi.Node.Classes.NodePermissionSettings,bool,bool,int,System.Threading.CancellationToken).nodeUser'></a>

`nodeUser` [DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')

The account\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeAiPermissionAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,string,DiGi.Node.Classes.NodePermissionSettings,bool,bool,int,System.Threading.CancellationToken).nodePermissionSubject'></a>

`nodePermissionSubject` [DiGi\.Node\.Enums\.NodePermissionSubject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodepermissionsubject 'DiGi\.Node\.Enums\.NodePermissionSubject')

The kind of the subject\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeAiPermissionAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,string,DiGi.Node.Classes.NodePermissionSettings,bool,bool,int,System.Threading.CancellationToken).accessTokenId'></a>

`accessTokenId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The access token, or null for the AI Assistant\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeAiPermissionAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,string,DiGi.Node.Classes.NodePermissionSettings,bool,bool,int,System.Threading.CancellationToken).tokenName'></a>

`tokenName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the token, for the event\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeAiPermissionAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,string,DiGi.Node.Classes.NodePermissionSettings,bool,bool,int,System.Threading.CancellationToken).nodePermissionSettings'></a>

`nodePermissionSettings` [DiGi\.Node\.Classes\.NodePermissionSettings](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepermissionsettings 'DiGi\.Node\.Classes\.NodePermissionSettings')

The new permissions\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeAiPermissionAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,string,DiGi.Node.Classes.NodePermissionSettings,bool,bool,int,System.Threading.CancellationToken).isSessionFresh'></a>

`isSessionFresh` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the user signed in within the last hour\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeAiPermissionAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,string,DiGi.Node.Classes.NodePermissionSettings,bool,bool,int,System.Threading.CancellationToken).isCancelJobs'></a>

`isCancelJobs` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether to also cancel the queued and running jobs of the subject\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeAiPermissionAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,string,DiGi.Node.Classes.NodePermissionSettings,bool,bool,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeAiPermissionAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,string,DiGi.Node.Classes.NodePermissionSettings,bool,bool,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[NodeAiOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeAiOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeAiOutcome')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What happened, why it cannot be saved when it is invalid, and the machines that have to stop a job\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeArtifactPartAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.PostgreSQL.Classes.NodeArtifactPart,System.Action,long,bool,System.Nullable_long_,int,System.Threading.CancellationToken)'></a>

## Modify\.SetNodeArtifactPartAsync\(this NpgsqlConnection, Guid, int, Nullable\<Guid\>, NodeArtifactPart, Action, long, bool, Nullable\<long\>, int, CancellationToken\) Method

Records a received part of an upload, while it stays within the limits\. A part with the same number is replaced, so a part sent twice is kept once\.

The limits are counted again here, under the lock of the account, because several parts may arrive at once.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Enums.NodeArtifactOutcome> SetNodeArtifactPartAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid uploadId, int userId, System.Nullable<System.Guid> claimId, DiGi.Node.PostgreSQL.Classes.NodeArtifactPart? nodeArtifactPart, System.Action? action_Place, long quotaBytes, bool isReserved=false, System.Nullable<long> outputBytes=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeArtifactPartAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.PostgreSQL.Classes.NodeArtifactPart,System.Action,long,bool,System.Nullable_long_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeArtifactPartAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.PostgreSQL.Classes.NodeArtifactPart,System.Action,long,bool,System.Nullable_long_,int,System.Threading.CancellationToken).uploadId'></a>

`uploadId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The upload\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeArtifactPartAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.PostgreSQL.Classes.NodeArtifactPart,System.Action,long,bool,System.Nullable_long_,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeArtifactPartAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.PostgreSQL.Classes.NodeArtifactPart,System.Action,long,bool,System.Nullable_long_,int,System.Threading.CancellationToken).claimId'></a>

`claimId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The claim whose output it is, or null for an upload of the user\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeArtifactPartAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.PostgreSQL.Classes.NodeArtifactPart,System.Action,long,bool,System.Nullable_long_,int,System.Threading.CancellationToken).nodeArtifactPart'></a>

`nodeArtifactPart` [NodeArtifactPart](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeArtifactPart 'DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactPart')

The part\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeArtifactPartAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.PostgreSQL.Classes.NodeArtifactPart,System.Action,long,bool,System.Nullable_long_,int,System.Threading.CancellationToken).action_Place'></a>

`action_Place` [System\.Action](https://learn.microsoft.com/en-us/dotnet/api/system.action 'System\.Action')

Puts the received file in its place\. It runs last, while the row is held, so the file and the row belong together; when it throws, nothing is recorded\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeArtifactPartAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.PostgreSQL.Classes.NodeArtifactPart,System.Action,long,bool,System.Nullable_long_,int,System.Threading.CancellationToken).quotaBytes'></a>

`quotaBytes` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

What the account may have stored \(`artifacts.quotaGB`\)\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeArtifactPartAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.PostgreSQL.Classes.NodeArtifactPart,System.Action,long,bool,System.Nullable_long_,int,System.Threading.CancellationToken).isReserved'></a>

`isReserved` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The answer whether the workflow of the job reserved the space, so the reservations of the account do not count again\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeArtifactPartAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.PostgreSQL.Classes.NodeArtifactPart,System.Action,long,bool,System.Nullable_long_,int,System.Threading.CancellationToken).outputBytes'></a>

`outputBytes` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The most all outputs of the job may take together, or null for an upload of a user\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeArtifactPartAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.PostgreSQL.Classes.NodeArtifactPart,System.Action,long,bool,System.Nullable_long_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeArtifactPartAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.PostgreSQL.Classes.NodeArtifactPart,System.Action,long,bool,System.Nullable_long_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeArtifactOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeArtifactOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeArtifactOutcome')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of it\. Only [Done](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeArtifactOutcome.Done 'DiGi\.Node\.PostgreSQL\.Enums\.NodeArtifactOutcome\.Done') has put the file in its place\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeConsentAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.NodeConsent,int,System.Threading.CancellationToken)'></a>

## Modify\.SetNodeConsentAsync\(this NpgsqlConnection, Guid, NodeConsent, int, CancellationToken\) Method

Stores the signed replacement of the consent of a machine to jobs of other accounts \(04 §2\.6, 15 §3\.1\)\.

The whole approval list is replaced: an approval whose `acceptedAt` is missing or is not the grant's current one is ignored (05 §2).

```csharp
public static System.Threading.Tasks.Task<System.Nullable<bool>> SetNodeConsentAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid nodeId, DiGi.Node.Classes.NodeConsent? nodeConsent, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeConsentAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.NodeConsent,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeConsentAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.NodeConsent,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine that gives its consent\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeConsentAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.NodeConsent,int,System.Threading.CancellationToken).nodeConsent'></a>

`nodeConsent` [DiGi\.Node\.Classes\.NodeConsent](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeconsent 'DiGi\.Node\.Classes\.NodeConsent')

The consent: the sharing setting and the accounts approved at the machine\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeConsentAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.NodeConsent,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeConsentAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.NodeConsent,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the consent was stored, false when the machine is missing or revoked, or null without a connection or tables, or on invalid input\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeDefaultAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,bool,int,System.Threading.CancellationToken)'></a>

## Modify\.SetNodeDefaultAsync\(this NpgsqlConnection, Guid, int, bool, int, CancellationToken\) Method

Makes one machine the default of an account, or takes that back\.

The account must hold an active grant on the machine. An account has at most one default machine, so giving one takes the badge from another.

```csharp
public static System.Threading.Tasks.Task<System.Nullable<bool>> SetNodeDefaultAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid nodeId, int userId, bool isDefault, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeDefaultAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,bool,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeDefaultAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,bool,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeDefaultAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,bool,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account that owns the grant\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeDefaultAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,bool,int,System.Threading.CancellationToken).isDefault'></a>

`isDefault` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True to make the machine the default of the account, false to take it back\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeDefaultAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,bool,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeDefaultAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,bool,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the change was stored, false when the account holds no active grant on the machine, or null without a connection or tables\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeDisputeAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,System.Text.Json.Nodes.JsonObject,int,System.Threading.CancellationToken)'></a>

## Modify\.SetNodeDisputeAsync\(this NpgsqlConnection, Guid, Guid, Guid, JsonObject, int, CancellationToken\) Method

Marks a machine as disputed after the server's own check disagreed with its results \(07 §6, D38\)\. The first mark tells the account that started the workflow and the owner of the machine; a further disagreement only adds to the evidence\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeDisputeResult> SetNodeDisputeAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid nodeId, System.Guid jobId, System.Guid workflowId, System.Text.Json.Nodes.JsonObject? jsonObject_Evidence, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeDisputeAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,System.Text.Json.Nodes.JsonObject,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeDisputeAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,System.Text.Json.Nodes.JsonObject,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeDisputeAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,System.Text.Json.Nodes.JsonObject,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job whose results disagreed\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeDisputeAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,System.Text.Json.Nodes.JsonObject,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow of that job\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeDisputeAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,System.Text.Json.Nodes.JsonObject,int,System.Threading.CancellationToken).jsonObject_Evidence'></a>

`jsonObject_Evidence` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

What differed: added to the items of the stored evidence, of which the latest twenty are kept\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeDisputeAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,System.Text.Json.Nodes.JsonObject,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeDisputeAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,System.Text.Json.Nodes.JsonObject,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeDisputeResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeDisputeResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeDisputeResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What was done\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeEventsEmailedAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_System.Guid_,int,System.Threading.CancellationToken)'></a>

## Modify\.SetNodeEventsEmailedAsync\(this NpgsqlConnection, IEnumerable\<Guid\>, int, CancellationToken\) Method

Records that the mail sender took these events, so they are not handed to it again \(D40\)\.

```csharp
public static System.Threading.Tasks.Task<int> SetNodeEventsEmailedAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Collections.Generic.IEnumerable<System.Guid>? ids, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeEventsEmailedAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_System.Guid_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeEventsEmailedAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_System.Guid_,int,System.Threading.CancellationToken).ids'></a>

`ids` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The events the sender took\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeEventsEmailedAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_System.Guid_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeEventsEmailedAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_System.Guid_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of events marked, or \-1 without a connection\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeJobDeliveryTokenAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,string,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken)'></a>

## Modify\.SetNodeJobDeliveryTokenAsync\(this NpgsqlConnection, Guid, Guid, Guid, string, Nullable\<DateTimeOffset\>, int, CancellationToken\) Method

Stores the delivery token of one claim of a job \(the token of D20, 04 §4\.2\) on the row of `node.job`, so the upload of the outputs of that claim can be authenticated after its lease is gone\.

The token is stored exactly when a `complete` of that claim by this machine would be taken (04 §4.2): any claim the machine made of the job, while the job is not terminal or expired within the late-result period, unless the operator stopped it, and only while the creator has active access to the machine. A new token replaces the old one. The expiry of the token (`delivery_token_expires_at`) and the claim it was issued under (`delivery_token_claim_id`) are stored beside its hash.

```csharp
public static System.Threading.Tasks.Task<System.Nullable<bool>> SetNodeJobDeliveryTokenAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid jobId, System.Guid nodeId, System.Guid claimId, string? deliveryTokenHash, System.Nullable<System.DateTimeOffset> expiresAt, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeJobDeliveryTokenAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,string,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeJobDeliveryTokenAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,string,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeJobDeliveryTokenAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,string,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine that asks; it must have made the claim\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeJobDeliveryTokenAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,string,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).claimId'></a>

`claimId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The claim that asked for the token\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeJobDeliveryTokenAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,string,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).deliveryTokenHash'></a>

`deliveryTokenHash` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 of the delivery token\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeJobDeliveryTokenAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,string,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).expiresAt'></a>

`expiresAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The time the token expires, or null when no expiry is stored\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeJobDeliveryTokenAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,string,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeJobDeliveryTokenAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,string,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the token was stored; false when a result of that claim would not be taken, the creator has no access, or the job is gone; null when the input is invalid, without a connection, or when the tables are missing\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeJobMapSerialsAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken)'></a>

## Modify\.SetNodeJobMapSerialsAsync\(this NpgsqlConnection, Guid, int, CancellationToken\) Method

Numbers the finished jobs of a workflow's maps that have no number yet, so a caller can ask for what is new since a number\.

The numbers are given by the reader and one reader at a time, so a later number is never seen before an earlier one, however the jobs finished.

```csharp
public static System.Threading.Tasks.Task<int> SetNodeJobMapSerialsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid workflowId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeJobMapSerialsAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeJobMapSerialsAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeJobMapSerialsAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeJobMapSerialsAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of jobs numbered now\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeJobPreferredNodeAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Collections.Generic.IEnumerable_System.Guid_,System.Nullable_int_,int,System.Threading.CancellationToken)'></a>

## Modify\.SetNodeJobPreferredNodeAsync\(this NpgsqlConnection, Guid, IEnumerable\<Guid\>, Nullable\<int\>, int, CancellationToken\) Method

Gives a new job its head start \(D57\): the first ranked machine the claim itself would give this job to may take it before the others, for a few seconds\. Call it in the transaction that makes the job, while the job is still invisible to everybody else\.

```csharp
public static System.Threading.Tasks.Task<System.Nullable<System.Guid>> SetNodeJobPreferredNodeAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid jobId, System.Collections.Generic.IEnumerable<System.Guid>? preferredNodeIds, System.Nullable<int> minimumWindowsBuild, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeJobPreferredNodeAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Collections.Generic.IEnumerable_System.Guid_,System.Nullable_int_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, inside the transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeJobPreferredNodeAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Collections.Generic.IEnumerable_System.Guid_,System.Nullable_int_,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeJobPreferredNodeAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Collections.Generic.IEnumerable_System.Guid_,System.Nullable_int_,int,System.Threading.CancellationToken).preferredNodeIds'></a>

`preferredNodeIds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The machines from the best one down, or null for no head start\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeJobPreferredNodeAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Collections.Generic.IEnumerable_System.Guid_,System.Nullable_int_,int,System.Threading.CancellationToken).minimumWindowsBuild'></a>

`minimumWindowsBuild` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The oldest Windows build that may run jobs, or null for no minimum\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeJobPreferredNodeAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Collections.Generic.IEnumerable_System.Guid_,System.Nullable_int_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeJobPreferredNodeAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Collections.Generic.IEnumerable_System.Guid_,System.Nullable_int_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The machine with the head start, or null when there is none\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeNotificationPreferencesAsync(thisNpgsql.NpgsqlConnection,int,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeNotificationPreference_,int,System.Threading.CancellationToken)'></a>

## Modify\.SetNodeNotificationPreferencesAsync\(this NpgsqlConnection, int, IEnumerable\<NodeNotificationPreference\>, int, CancellationToken\) Method

Stores the notification preferences of an account for the categories given \(17 §6\); the categories not given keep what they had\.

The channels that cannot be muted are stored on whatever was asked (Security always reaches the bell, the tray and e-mail). A channel stored earlier that this version has no name for stays in its category (D63): a client that does not know it cannot send it, and must not lose it. An undefined category or channel is not stored.

```csharp
public static System.Threading.Tasks.Task<bool> SetNodeNotificationPreferencesAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, int userId, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.NodeNotificationPreference>? nodeNotificationPreferences, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeNotificationPreferencesAsync(thisNpgsql.NpgsqlConnection,int,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeNotificationPreference_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeNotificationPreferencesAsync(thisNpgsql.NpgsqlConnection,int,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeNotificationPreference_,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the account\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeNotificationPreferencesAsync(thisNpgsql.NpgsqlConnection,int,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeNotificationPreference_,int,System.Threading.CancellationToken).nodeNotificationPreferences'></a>

`nodeNotificationPreferences` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Node\.Classes\.NodeNotificationPreference](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodenotificationpreference 'DiGi\.Node\.Classes\.NodeNotificationPreference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The preferences to store, one per category; the last one of a category counts\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeNotificationPreferencesAsync(thisNpgsql.NpgsqlConnection,int,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeNotificationPreference_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeNotificationPreferencesAsync(thisNpgsql.NpgsqlConnection,int,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeNotificationPreference_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when they were stored or there was nothing to store; false without a connection\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodePairingTokenIssuedAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken)'></a>

## Modify\.SetNodePairingTokenIssuedAsync\(this NpgsqlConnection, string, int, CancellationToken\) Method

Marks a pairing as answered: the tray received its answer for the first time\. Only the first answer counts\.

```csharp
public static System.Threading.Tasks.Task<System.Nullable<bool>> SetNodePairingTokenIssuedAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, string? deviceCodeHash, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.SetNodePairingTokenIssuedAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodePairingTokenIssuedAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).deviceCodeHash'></a>

`deviceCodeHash` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 \(hexadecimal\) of the secret device code; the identifier of the pairing row\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodePairingTokenIssuedAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodePairingTokenIssuedAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the first answer was marked, false when the row is missing or was already marked, or null without a connection or when the tables are missing\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodePendingKeyAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,DiGi.Node.Enums.NodeKeyKind,string,int,System.Threading.CancellationToken)'></a>

## Modify\.SetNodePendingKeyAsync\(this NpgsqlConnection, Guid, string, NodeKeyKind, string, int, CancellationToken\) Method

Registers the new key of a machine as pending, ready for its confirmation \(04 §2\.1 rule 6\)\.

A repeat with the same key keeps its `pending_since` until it lapses, after which the waiting starts again; a different key replaces the pending one. A key that is already another machine's is refused.

```csharp
public static System.Threading.Tasks.Task<System.Nullable<bool>> SetNodePendingKeyAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid nodeId, string? newPublicKey, DiGi.Node.Enums.NodeKeyKind newKeyKind, string? publicKey=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.SetNodePendingKeyAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,DiGi.Node.Enums.NodeKeyKind,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodePendingKeyAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,DiGi.Node.Enums.NodeKeyKind,string,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine that rotates its key\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodePendingKeyAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,DiGi.Node.Enums.NodeKeyKind,string,int,System.Threading.CancellationToken).newPublicKey'></a>

`newPublicKey` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The public part of the new key, SPKI Base64\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodePendingKeyAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,DiGi.Node.Enums.NodeKeyKind,string,int,System.Threading.CancellationToken).newKeyKind'></a>

`newKeyKind` [DiGi\.Node\.Enums\.NodeKeyKind](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodekeykind 'DiGi\.Node\.Enums\.NodeKeyKind')

Where the new key is kept\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodePendingKeyAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,DiGi.Node.Enums.NodeKeyKind,string,int,System.Threading.CancellationToken).publicKey'></a>

`publicKey` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The current key the rotation was signed with; when it is no longer the machine's key nothing is stored\. Null does not compare\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodePendingKeyAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,DiGi.Node.Enums.NodeKeyKind,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodePendingKeyAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,DiGi.Node.Enums.NodeKeyKind,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the pending key was stored, false when the machine is missing or revoked, its current key has changed or the new key is taken, or null without a connection or tables, or on invalid input\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeRunSetupRunAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,bool,int,System.Threading.CancellationToken)'></a>

## Modify\.SetNodeRunSetupRunAsync\(this NpgsqlConnection, Guid, int, Nullable\<Guid\>, Nullable\<Guid\>, string, bool, int, CancellationToken\) Method

Records the run the user started from a saved setup: it becomes the "last time" the next differences are measured against \(25 §6\)\.

Only a run of the user themself is recorded: what an AI model starts must not change what the user's next click does.

```csharp
public static System.Threading.Tasks.Task<System.Nullable<bool>> SetNodeRunSetupRunAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid id, int userId, System.Nullable<System.Guid> jobId, System.Nullable<System.Guid> workflowId, string version, bool sharedDataWriter, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeRunSetupRunAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,bool,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeRunSetupRunAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,bool,int,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The setup\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeRunSetupRunAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,bool,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeRunSetupRunAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,bool,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The job, or null for a workflow\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeRunSetupRunAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,bool,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The workflow, or null for a job\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeRunSetupRunAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,bool,int,System.Threading.CancellationToken).version'></a>

`version` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version that was run\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeRunSetupRunAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,bool,int,System.Threading.CancellationToken).sharedDataWriter'></a>

`sharedDataWriter` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the account could write shared data\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeRunSetupRunAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,bool,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeRunSetupRunAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,bool,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when it was recorded, false when the account has no such setup, null without a connection\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeSettingAsync(thisNpgsql.NpgsqlConnection,string,DiGi.Node.Enums.NodeSettingSource,DiGi.Node.Classes.NodeUser,System.Nullable_long_,string,int,System.Threading.CancellationToken)'></a>

## Modify\.SetNodeSettingAsync\(this NpgsqlConnection, string, NodeSettingSource, NodeUser, Nullable\<long\>, string, int, CancellationToken\) Method

Sets or resets the value of a setting at one level, with the rules of 24 §7\.

A value outside the range is refused; a user can only tighten a limit; a pair of settings that depend on each other stays in order. A change that shortens a retention period starts after [DiGi\.Node\.Constants\.Duration\.RetentionDelay](https://learn.microsoft.com/en-us/dotnet/api/digi.node.constants.duration.retentiondelay 'DiGi\.Node\.Constants\.Duration\.RetentionDelay') and can be taken back until then. The change is logged, and the accounts it concerns are told.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeSettingChangeResult> SetNodeSettingAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, string? key, DiGi.Node.Enums.NodeSettingSource nodeSettingSource, DiGi.Node.Classes.NodeUser? nodeUser, System.Nullable<long> value, string? reason, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeSettingAsync(thisNpgsql.NpgsqlConnection,string,DiGi.Node.Enums.NodeSettingSource,DiGi.Node.Classes.NodeUser,System.Nullable_long_,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeSettingAsync(thisNpgsql.NpgsqlConnection,string,DiGi.Node.Enums.NodeSettingSource,DiGi.Node.Classes.NodeUser,System.Nullable_long_,string,int,System.Threading.CancellationToken).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The key of the setting\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeSettingAsync(thisNpgsql.NpgsqlConnection,string,DiGi.Node.Enums.NodeSettingSource,DiGi.Node.Classes.NodeUser,System.Nullable_long_,string,int,System.Threading.CancellationToken).nodeSettingSource'></a>

`nodeSettingSource` [DiGi\.Node\.Enums\.NodeSettingSource](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodesettingsource 'DiGi\.Node\.Enums\.NodeSettingSource')

The level: everybody, one account set by the operator, or the own value of a user\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeSettingAsync(thisNpgsql.NpgsqlConnection,string,DiGi.Node.Enums.NodeSettingSource,DiGi.Node.Classes.NodeUser,System.Nullable_long_,string,int,System.Threading.CancellationToken).nodeUser'></a>

`nodeUser` [DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')

The account of an account or user value; null for everybody\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeSettingAsync(thisNpgsql.NpgsqlConnection,string,DiGi.Node.Enums.NodeSettingSource,DiGi.Node.Classes.NodeUser,System.Nullable_long_,string,int,System.Threading.CancellationToken).value'></a>

`value` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The value, or null to reset the level\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeSettingAsync(thisNpgsql.NpgsqlConnection,string,DiGi.Node.Enums.NodeSettingSource,DiGi.Node.Classes.NodeUser,System.Nullable_long_,string,int,System.Threading.CancellationToken).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The reason, required for a change of the operator\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeSettingAsync(thisNpgsql.NpgsqlConnection,string,DiGi.Node.Enums.NodeSettingSource,DiGi.Node.Classes.NodeUser,System.Nullable_long_,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeSettingAsync(thisNpgsql.NpgsqlConnection,string,DiGi.Node.Enums.NodeSettingSource,DiGi.Node.Classes.NodeUser,System.Nullable_long_,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeSettingChangeResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeSettingChangeResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeSettingChangeResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the change\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeStuckWorkflowsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_System.Guid_,int,System.Threading.CancellationToken)'></a>

## Modify\.SetNodeStuckWorkflowsAsync\(this NpgsqlConnection, IEnumerable\<Guid\>, int, CancellationToken\) Method

Stores which running workflows cannot go on now, and tells the owner of each that has been so for ten minutes \(17 §3\.5\): once, and again only after a machine took one of its jobs in between\.

```csharp
public static System.Threading.Tasks.Task<int> SetNodeStuckWorkflowsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Collections.Generic.IEnumerable<System.Guid>? workflowIds, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeStuckWorkflowsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_System.Guid_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeStuckWorkflowsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_System.Guid_,int,System.Threading.CancellationToken).workflowIds'></a>

`workflowIds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

Every workflow that cannot go on now\. The time of all others starts anew\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeStuckWorkflowsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_System.Guid_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.SetNodeStuckWorkflowsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_System.Guid_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of events written, or \-1 without a connection\.

<a name='DiGi.Node.PostgreSQL.Modify.StartNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Threading.CancellationToken)'></a>

## Modify\.StartNodeJobAsync\(this NpgsqlConnection, Guid, Guid, Guid, int, CancellationToken\) Method

Marks a claimed job as running, once its worker started, and renews its lease\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeTransitionResult> StartNodeJobAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid nodeId, System.Guid jobId, System.Guid claimId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.StartNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.StartNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine that holds the claim\.

<a name='DiGi.Node.PostgreSQL.Modify.StartNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Modify.StartNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Threading.CancellationToken).claimId'></a>

`claimId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The claim of the machine\.

<a name='DiGi.Node.PostgreSQL.Modify.StartNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.StartNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeTransitionResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeTransitionResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeTransitionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the change, and the job after it\.

<a name='DiGi.Node.PostgreSQL.Modify.StartNodeServerStepAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,int,System.Threading.CancellationToken)'></a>

## Modify\.StartNodeServerStepAsync\(this NpgsqlConnection, Guid, string, int, CancellationToken\) Method

Marks a step of a workflow that the server runs as running, and reads what it works on \(18 §7\)\. A step that was running when the server stopped starts again\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeServerStepStartResult?> StartNodeServerStepAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid workflowId, string stepId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.StartNodeServerStepAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.StartNodeServerStepAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.PostgreSQL.Modify.StartNodeServerStepAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,int,System.Threading.CancellationToken).stepId'></a>

`stepId` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The step\.

<a name='DiGi.Node.PostgreSQL.Modify.StartNodeServerStepAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.StartNodeServerStepAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeServerStepStartResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeServerStepStartResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeServerStepStartResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The step, or null when it must not run now: the workflow or the step ended, a producer has not ended, or everything is stopped\.

<a name='DiGi.Node.PostgreSQL.Modify.StopNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,int,System.Threading.CancellationToken)'></a>

## Modify\.StopNodePackageAsync\(this NpgsqlConnection, Guid, string, int, CancellationToken\) Method

"Stop now" of one package \(04 §5\.1, D93\): withdraws it, records the stop \(`stopped_at`, the first one kept\) and ends each of its jobs that is not finished, waiting ones included, in one step\. A result of an ended job is refused\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeStopResult> StopNodePackageAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid packageId, string? reason, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.StopNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.StopNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,int,System.Threading.CancellationToken).packageId'></a>

`packageId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The package\.

<a name='DiGi.Node.PostgreSQL.Modify.StopNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,int,System.Threading.CancellationToken).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Why the operator stops it\.

<a name='DiGi.Node.PostgreSQL.Modify.StopNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.StopNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeStopResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeStopResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeStopResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the request, and the number of jobs it ended\.

<a name='DiGi.Node.PostgreSQL.Modify.StopNodeServiceAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken)'></a>

## Modify\.StopNodeServiceAsync\(this NpgsqlConnection, string, int, CancellationToken\) Method

"Stop now, everything" \(04 §5\.1, D93\): stores the stop, so it survives a restart, and ends every job a machine holds or may take back, in one step\.

Waiting jobs stay queued until the stop is ended. A result of an ended job is refused. While the stop is open nothing is claimed, taken back or created.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeStopResult> StopNodeServiceAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, string? reason, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.StopNodeServiceAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.StopNodeServiceAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Why the operator stops the service\.

<a name='DiGi.Node.PostgreSQL.Modify.StopNodeServiceAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.StopNodeServiceAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeStopResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeStopResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeStopResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the request, and the number of jobs it ended\.

<a name='DiGi.Node.PostgreSQL.Modify.StopNodeWorkflowsAsync(thisNpgsql.NpgsqlConnection,System.Nullable_System.Guid_,System.Nullable_int_,int,System.Threading.CancellationToken)'></a>

## Modify\.StopNodeWorkflowsAsync\(this NpgsqlConnection, Nullable\<Guid\>, Nullable\<int\>, int, CancellationToken\) Method

Cancels each running workflow that a stop of the operator hit \(04 §5\.1, §5\.2\): one of its jobs was stopped, it still needs the stopped script, or it belongs to the disconnected account\.

Call it after the stop is committed. Each workflow has a transaction of its own, which takes the locks in the usual order; [AdvanceNodeWorkflowAsync\(this NpgsqlConnection, Guid, NodeWorkflowFiles, Func&lt;PackageManifest,NodeJobTarget,List&lt;Guid&gt;&gt;, Nullable&lt;int&gt;, IEnumerable&lt;PackageManifest&gt;, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Modify.AdvanceNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles,System.Func_DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Collections.Generic.List_System.Guid__,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Modify\.AdvanceNodeWorkflowAsync\(this Npgsql\.NpgsqlConnection, System\.Guid, DiGi\.Node\.PostgreSQL\.Classes\.NodeWorkflowFiles, System\.Func\<DiGi\.Node\.Classes\.PackageManifest,DiGi\.Node\.Enums\.NodeJobTarget,System\.Collections\.Generic\.List\<System\.Guid\>\>, System\.Nullable\<int\>, System\.Collections\.Generic\.IEnumerable\<DiGi\.Node\.Classes\.PackageManifest\>, int, System\.Threading\.CancellationToken\)') cancels one that a failure in between left.

```csharp
public static System.Threading.Tasks.Task<int> StopNodeWorkflowsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Nullable<System.Guid> packageId=null, System.Nullable<int> userId=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.StopNodeWorkflowsAsync(thisNpgsql.NpgsqlConnection,System.Nullable_System.Guid_,System.Nullable_int_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.StopNodeWorkflowsAsync(thisNpgsql.NpgsqlConnection,System.Nullable_System.Guid_,System.Nullable_int_,int,System.Threading.CancellationToken).packageId'></a>

`packageId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The stopped script, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.StopNodeWorkflowsAsync(thisNpgsql.NpgsqlConnection,System.Nullable_System.Guid_,System.Nullable_int_,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The disconnected account, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.StopNodeWorkflowsAsync(thisNpgsql.NpgsqlConnection,System.Nullable_System.Guid_,System.Nullable_int_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.StopNodeWorkflowsAsync(thisNpgsql.NpgsqlConnection,System.Nullable_System.Guid_,System.Nullable_int_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of workflows cancelled, or \-1 without a connection\.

<a name='DiGi.Node.PostgreSQL.Modify.SweepNodeAiAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_int_,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.NodeAccessToken_,int,int,System.Threading.CancellationToken)'></a>

## Modify\.SweepNodeAiAsync\(this NpgsqlConnection, IEnumerable\<int\>, IReadOnlyList\<NodeAccessToken\>, int, int, CancellationToken\) Method

The minute's work of the AI permissions beside the jobs \(19 §5 and §7, 17 §3\.4\): ends the waiting workflows nobody
answered in time; closes the decisions about requests that no longer wait; for the tokens that are no longer active, ends their waiting requests and removes their permissions;
and tells the owner once, with a Security event, about each token with a node scope that was created\. The tokens are
only told apart when they were read: with none to compare, nothing is ended\.

```csharp
public static System.Threading.Tasks.Task<System.Nullable<(int ExpiredCount,int NoticeCount)>> SweepNodeAiAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Collections.Generic.IEnumerable<int>? userIds, System.Collections.Generic.IReadOnlyList<DiGi.Node.Classes.NodeAccessToken>? nodeAccessTokens, int batchSize=1000, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.SweepNodeAiAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_int_,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.NodeAccessToken_,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Modify.SweepNodeAiAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_int_,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.NodeAccessToken_,int,int,System.Threading.CancellationToken).userIds'></a>

`userIds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

Only these accounts, or null for all\.

<a name='DiGi.Node.PostgreSQL.Modify.SweepNodeAiAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_int_,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.NodeAccessToken_,int,int,System.Threading.CancellationToken).nodeAccessTokens'></a>

`nodeAccessTokens` [System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[DiGi\.Node\.Classes\.NodeAccessToken](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeaccesstoken 'DiGi\.Node\.Classes\.NodeAccessToken')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

Every active token with a node scope, or null when they could not be read\.

<a name='DiGi.Node.PostgreSQL.Modify.SweepNodeAiAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_int_,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.NodeAccessToken_,int,int,System.Threading.CancellationToken).batchSize'></a>

`batchSize` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The most accounts or tokens one call handles\.

<a name='DiGi.Node.PostgreSQL.Modify.SweepNodeAiAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_int_,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.NodeAccessToken_,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.SweepNodeAiAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_int_,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.NodeAccessToken_,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of requests ended and of notices written, or null when the database could not be used\.

<a name='DiGi.Node.PostgreSQL.Modify.SweepNodeJobsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_int_,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,int,int,System.Threading.CancellationToken)'></a>

## Modify\.SweepNodeJobsAsync\(this NpgsqlConnection, IEnumerable\<int\>, NodeStartupGrace, int, int, CancellationToken\) Method

Ends what time has ended \(05 §4\): claims whose lease ran out, resume windows, unanswered requests, jobs whose package or machine is gone, and jobs that waited too long\.

Each step takes at most one batch of rows and skips rows another transaction holds, so call it again while [HasMore](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeSweepResult.HasMore 'DiGi\.Node\.PostgreSQL\.Classes\.NodeSweepResult\.HasMore'). Each change writes its claim history and event in the same transaction. In the startup grace no lease and no window ends. When the settings cannot be read, nothing that depends on a period is ended. Each job that expires is logged as an error.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeSweepResult?> SweepNodeJobsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Collections.Generic.IEnumerable<int>? userIds, DiGi.Node.PostgreSQL.Classes.NodeStartupGrace? nodeStartupGrace, int batchSize=1000, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.SweepNodeJobsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_int_,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.SweepNodeJobsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_int_,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,int,int,System.Threading.CancellationToken).userIds'></a>

`userIds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The accounts whose jobs are swept, or null for all\.

<a name='DiGi.Node.PostgreSQL.Modify.SweepNodeJobsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_int_,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,int,int,System.Threading.CancellationToken).nodeStartupGrace'></a>

`nodeStartupGrace` [NodeStartupGrace](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeStartupGrace 'DiGi\.Node\.PostgreSQL\.Classes\.NodeStartupGrace')

The grace after a start of the server, or null for none\.

<a name='DiGi.Node.PostgreSQL.Modify.SweepNodeJobsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_int_,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,int,int,System.Threading.CancellationToken).batchSize'></a>

`batchSize` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The most rows one step takes\.

<a name='DiGi.Node.PostgreSQL.Modify.SweepNodeJobsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_int_,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.SweepNodeJobsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_int_,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeSweepResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeSweepResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeSweepResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What the pass changed, or null without a connection\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeHeartbeatAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.Node,int,System.Threading.CancellationToken)'></a>

## Modify\.UpdateNodeHeartbeatAsync\(this NpgsqlConnection, Node, int, CancellationToken\) Method

Stores what a heartbeat of a machine reports: the one UPDATE of 04 §3, which also carries `display_name` \- the tray echoes the name the last answer held and clears it with null, where the machine name is used\.

The columns the claim filters on are taken from the specification; a heartbeat without one keeps the stored values, as it does for the budget and the versions. The consent to shared jobs can only be withdrawn here, never given. A processor load or a processor share outside 0-100 is stored as null (04 §3.5).

```csharp
public static System.Threading.Tasks.Task<bool> UpdateNodeHeartbeatAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, DiGi.Node.Classes.Node? node, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeHeartbeatAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.Node,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeHeartbeatAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.Node,int,System.Threading.CancellationToken).node'></a>

`node` [DiGi\.Node\.Classes\.Node](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.node 'DiGi\.Node\.Classes\.Node')

The machine as it reports itself\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeHeartbeatAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.Node,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeHeartbeatAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.Node,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the machine was found and is not revoked\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeJobClaimEndAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken)'></a>

## Modify\.UpdateNodeJobClaimEndAsync\(this NpgsqlConnection, Guid, NodeJobStatus, NodeJobReason, NodeJobMeasures, int, CancellationToken\) Method

Writes how a claim ended into its history row, with what the job really used\. A later end replaces an earlier one; a measure that is not given keeps its stored value\.

```csharp
public static System.Threading.Tasks.Task<bool> UpdateNodeJobClaimEndAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid claimId, DiGi.Node.Enums.NodeJobStatus nodeJobStatus, DiGi.Node.Enums.NodeJobReason nodeJobReason, DiGi.Node.Classes.NodeJobMeasures? nodeJobMeasures, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeJobClaimEndAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeJobClaimEndAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).claimId'></a>

`claimId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The claim of the machine\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeJobClaimEndAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).nodeJobStatus'></a>

`nodeJobStatus` [DiGi\.Node\.Enums\.NodeJobStatus](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobstatus 'DiGi\.Node\.Enums\.NodeJobStatus')

The status the job had when the claim ended\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeJobClaimEndAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).nodeJobReason'></a>

`nodeJobReason` [DiGi\.Node\.Enums\.NodeJobReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobreason 'DiGi\.Node\.Enums\.NodeJobReason')

Why it ended\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeJobClaimEndAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).nodeJobMeasures'></a>

`nodeJobMeasures` [DiGi\.Node\.Classes\.NodeJobMeasures](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobmeasures 'DiGi\.Node\.Classes\.NodeJobMeasures')

What the job used, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeJobClaimEndAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeJobClaimEndAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the claim was found\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeJobProgressAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_System.TimeSpan_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken)'></a>

## Modify\.UpdateNodeJobProgressAsync\(this NpgsqlConnection, Guid, Guid, Guid, int, Nullable\<long\>, Nullable\<long\>, string, IEnumerable\<string\>, string, int, Nullable\<TimeSpan\>, Nullable\<TimeSpan\>, int, CancellationToken\) Method

Stores what a machine reports about a running job and renews its lease \(04 §4\)\.

A report that is not newer than the stored one changes neither the progress nor the log, and an older checkpoint is ignored. The answer says when the worker must stop: a cancel or a hand-back waits, the operator stopped the job, or another machine finished it first.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeTransitionResult> UpdateNodeJobProgressAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid nodeId, System.Guid jobId, System.Guid claimId, int seq, System.Nullable<long> progressCurrent, System.Nullable<long> progressTotal, string? progressMessage, System.Collections.Generic.IEnumerable<string>? logLines, string? checkpointJson, int checkpointSeq, System.Nullable<System.TimeSpan> progressInterval=null, System.Nullable<System.TimeSpan> checkpointInterval=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeJobProgressAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_System.TimeSpan_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeJobProgressAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_System.TimeSpan_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine that holds the claim\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeJobProgressAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_System.TimeSpan_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeJobProgressAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_System.TimeSpan_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken).claimId'></a>

`claimId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The claim of the machine\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeJobProgressAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_System.TimeSpan_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken).seq'></a>

`seq` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of this report within the claim, growing\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeJobProgressAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_System.TimeSpan_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken).progressCurrent'></a>

`progressCurrent` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

How much is done, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeJobProgressAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_System.TimeSpan_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken).progressTotal'></a>

`progressTotal` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

How much there is, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeJobProgressAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_System.TimeSpan_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken).progressMessage'></a>

`progressMessage` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

A short text, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeJobProgressAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_System.TimeSpan_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken).logLines'></a>

`logLines` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The new lines of the log, at most 20 of 500 characters are kept, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeJobProgressAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_System.TimeSpan_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken).checkpointJson'></a>

`checkpointJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

A checkpoint of at most 256 KiB, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeJobProgressAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_System.TimeSpan_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken).checkpointSeq'></a>

`checkpointSeq` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of the checkpoint, growing over the whole job\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeJobProgressAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_System.TimeSpan_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken).progressInterval'></a>

`progressInterval` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The shortest time between two reports of a claimed or running job; a sooner one changes nothing and answers [TooEarly](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome.TooEarly 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome\.TooEarly')\. Null for no limit\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeJobProgressAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_System.TimeSpan_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken).checkpointInterval'></a>

`checkpointInterval` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The shortest time between two stored checkpoints of a claimed or running job; a sooner one is ignored\. Null for no limit\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeJobProgressAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_System.TimeSpan_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeJobProgressAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_System.TimeSpan_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeTransitionResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeTransitionResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeTransitionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the change, and the job after it\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeLiveLoadAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Nullable_int_,System.Nullable_int_,int,System.Threading.CancellationToken)'></a>

## Modify\.UpdateNodeLiveLoadAsync\(this NpgsqlConnection, Guid, Nullable\<int\>, Nullable\<int\>, int, CancellationToken\) Method

Stores the live load a machine reports on its progress posts, which count as heartbeats \(04 §3, 04 §3\.5\): the processor use of the whole machine and its free memory replace the stored values, and the machine is seen again\.

Each report replaces the stored value, also with null, and there is no history (D108).

```csharp
public static System.Threading.Tasks.Task<System.Nullable<bool>> UpdateNodeLiveLoadAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid nodeId, System.Nullable<int> cpuPercent, System.Nullable<int> availableMemoryMiB, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeLiveLoadAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Nullable_int_,System.Nullable_int_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeLiveLoadAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Nullable_int_,System.Nullable_int_,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeLiveLoadAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Nullable_int_,System.Nullable_int_,int,System.Threading.CancellationToken).cpuPercent'></a>

`cpuPercent` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The processor use in percent, or null when it could not be read\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeLiveLoadAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Nullable_int_,System.Nullable_int_,int,System.Threading.CancellationToken).availableMemoryMiB'></a>

`availableMemoryMiB` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The free physical memory in MiB, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeLiveLoadAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Nullable_int_,System.Nullable_int_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeLiveLoadAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Nullable_int_,System.Nullable_int_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the machine was found and is not revoked, or null without a connection\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeRunSetupAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeRunSetup,int,int,System.Threading.CancellationToken)'></a>

## Modify\.UpdateNodeRunSetupAsync\(this NpgsqlConnection, NodeRunSetup, int, int, CancellationToken\) Method

Writes a changed saved setup of an account over the stored one\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome> UpdateNodeRunSetupAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, DiGi.Node.Classes.NodeRunSetup? nodeRunSetup, int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeRunSetupAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeRunSetup,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeRunSetupAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeRunSetup,int,int,System.Threading.CancellationToken).nodeRunSetup'></a>

`nodeRunSetup` [DiGi\.Node\.Classes\.NodeRunSetup](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.noderunsetup 'DiGi\.Node\.Classes\.NodeRunSetup')

The setup as it shall be\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeRunSetupAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeRunSetup,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeRunSetupAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeRunSetup,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeRunSetupAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeRunSetup,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeInsertOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeInsertOutcome')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
[Inserted](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome.Inserted 'DiGi\.Node\.PostgreSQL\.Enums\.NodeInsertOutcome\.Inserted') when it was written; [NotFound](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome.NotFound 'DiGi\.Node\.PostgreSQL\.Enums\.NodeInsertOutcome\.NotFound') when the account has no such setup; [Conflict](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome.Conflict 'DiGi\.Node\.PostgreSQL\.Enums\.NodeInsertOutcome\.Conflict') when another one has that name; [Unavailable](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome.Unavailable 'DiGi\.Node\.PostgreSQL\.Enums\.NodeInsertOutcome\.Unavailable') without a connection\.

<a name='DiGi.Node.PostgreSQL.Query'></a>

## Query Class

```csharp
public static class Query
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Query
### Methods

<a name='DiGi.Node.PostgreSQL.Query.ActiveNodeWorkflowIdsAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Query\.ActiveNodeWorkflowIdsAsync\(this NpgsqlConnection, int, CancellationToken\) Method

Gets the running workflows, the oldest first\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<System.Guid>?> ActiveNodeWorkflowIdsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.ActiveNodeWorkflowIdsAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.ActiveNodeWorkflowIdsAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.ActiveNodeWorkflowIdsAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The ids of the workflows, or null without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.ExistingNodeArtifactUploadIdsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_System.Guid_,int,System.Threading.CancellationToken)'></a>

## Query\.ExistingNodeArtifactUploadIdsAsync\(this NpgsqlConnection, IEnumerable\<Guid\>, int, CancellationToken\) Method

Gets which of the given uploads still exist unfinished, so the folders of the others can be deleted\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<System.Guid>?> ExistingNodeArtifactUploadIdsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Collections.Generic.IEnumerable<System.Guid>? uploadIds, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.ExistingNodeArtifactUploadIdsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_System.Guid_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.ExistingNodeArtifactUploadIdsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_System.Guid_,int,System.Threading.CancellationToken).uploadIds'></a>

`uploadIds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The uploads\.

<a name='DiGi.Node.PostgreSQL.Query.ExistingNodeArtifactUploadIdsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_System.Guid_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.ExistingNodeArtifactUploadIdsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_System.Guid_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The unfinished ones among them, or null without a connection; the caller then deletes nothing\.

<a name='DiGi.Node.PostgreSQL.Query.HasClaimableNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Nullable_int_,System.Nullable_System.Guid_,bool,int,System.Threading.CancellationToken)'></a>

## Query\.HasClaimableNodeJobAsync\(this NpgsqlConnection, Guid, Nullable\<int\>, Nullable\<Guid\>, bool, int, CancellationToken\) Method

Gets the answer whether the machine could claim a job right now: the `jobAvailable` of the heartbeat \(04 §3\), an EXISTS form of the job selection of [ClaimNodeJobAsync\(this NpgsqlConnection, Guid, string, IUserDirectory, int, NodeStartupGrace, bool, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Modify.ClaimNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,DiGi.Node.Interfaces.IUserDirectory,int,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,bool,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Modify\.ClaimNodeJobAsync\(this Npgsql\.NpgsqlConnection, System\.Guid, string, DiGi\.Node\.Interfaces\.IUserDirectory, int, DiGi\.Node\.PostgreSQL\.Classes\.NodeStartupGrace, bool, int, System\.Threading\.CancellationToken\)') \(05 §4\)\.

Copied verbatim from the claim: the conditions of the access rows of the machine (accepted and not revoked, and the consent rule of the pairing account), the 24-hour rule behind a wider target (`any_machine` and `NOT @node_disputed`), the head start of another machine (`preferred_node_id` within `preferred_until`), an enabled package with `attempts` below `max_attempts`, the waiting owner's job that holds member jobs back (`owner_waiting`), the concurrency gate over the jobs the machine holds, and the fit of [NodeFitCondition\(string, string, string\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Query.NodeFitCondition(string,string,string) 'DiGi\.Node\.PostgreSQL\.Query\.NodeFitCondition\(string, string, string\)') with the free budget — the package's runtime API against `node.runtime_api` and the other requirements of the row of the machine — beside the gates the claim applies from that row: `sandbox_ok` is true, `os_build` is known and not below the given minimum, and the specification, runtime API and budgets the claim reads as not ready when they are unknown.

Not reproduced here, so the answer may say yes where the claim would refuse: the user directory (the claim drops the jobs of an account that no longer exists and needs an owner that still exists), the "the service is stopped" gate, and the locks and the sweep around the claim. The answer is only the hint that decides whether the machine asks for a job (04 §3.3).

```csharp
public static System.Threading.Tasks.Task<System.Nullable<bool>> HasClaimableNodeJobAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid nodeId, System.Nullable<int> minimumWindowsBuild, System.Nullable<System.Guid> jobId=null, bool isStepAllowed=true, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.HasClaimableNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Nullable_int_,System.Nullable_System.Guid_,bool,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, or null\.

<a name='DiGi.Node.PostgreSQL.Query.HasClaimableNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Nullable_int_,System.Nullable_System.Guid_,bool,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the machine\.

<a name='DiGi.Node.PostgreSQL.Query.HasClaimableNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Nullable_int_,System.Nullable_System.Guid_,bool,int,System.Threading.CancellationToken).minimumWindowsBuild'></a>

`minimumWindowsBuild` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The oldest Windows build that may run jobs, or null for no minimum\.

<a name='DiGi.Node.PostgreSQL.Query.HasClaimableNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Nullable_int_,System.Nullable_System.Guid_,bool,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The one job to ask about, for the head start of D57 \(04 §3\.4\); null asks about every queued job\.

<a name='DiGi.Node.PostgreSQL.Query.HasClaimableNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Nullable_int_,System.Nullable_System.Guid_,bool,int,System.Threading.CancellationToken).isStepAllowed'></a>

`isStepAllowed` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

False while the disk of the artifacts is nearly full: no job of a step is given out then \(18 §4\.6\)\.

<a name='DiGi.Node.PostgreSQL.Query.HasClaimableNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Nullable_int_,System.Nullable_System.Guid_,bool,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.HasClaimableNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Nullable_int_,System.Nullable_System.Guid_,bool,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when a job could be claimed now, false when none could \(a machine that is gone or not ready included\); null when the answer is unknown: the table is missing or without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.HasNodeEventSubjectAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,int,System.Threading.CancellationToken)'></a>

## Query\.HasNodeEventSubjectAsync\(this NpgsqlConnection, int, Nullable\<Guid\>, Nullable\<Guid\>, int, CancellationToken\) Method

Says whether an account knows the machine and the job a feed is filtered by \(04 §6: an id that is not the caller's is answered as one that does not exist\)\.

An account knows a machine through a grant on it, accepted or not, or through an event it was told about it - so the feed of a machine that was removed stays readable - and a job through one of its own jobs or an event about it.

```csharp
public static System.Threading.Tasks.Task<System.Nullable<bool>> HasNodeEventSubjectAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, int userId, System.Nullable<System.Guid> nodeId, System.Nullable<System.Guid> jobId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.HasNodeEventSubjectAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, or null\.

<a name='DiGi.Node.PostgreSQL.Query.HasNodeEventSubjectAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the account\.

<a name='DiGi.Node.PostgreSQL.Query.HasNodeEventSubjectAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The machine, or null when the feed is not filtered by one\.

<a name='DiGi.Node.PostgreSQL.Query.HasNodeEventSubjectAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The job, or null when the feed is not filtered by one\.

<a name='DiGi.Node.PostgreSQL.Query.HasNodeEventSubjectAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.HasNodeEventSubjectAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when every id given is known to the account, also when none is given; false when one is not; null when it could not be read or without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.HasNodeJobClaimAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Threading.CancellationToken)'></a>

## Query\.HasNodeJobClaimAsync\(this NpgsqlConnection, Guid, Guid, Guid, int, CancellationToken\) Method

Says whether a machine made the given claim of a job, so a route can tell a lease it lost \(409\) from somebody else's job \(404\)\.

```csharp
public static System.Threading.Tasks.Task<bool> HasNodeJobClaimAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid jobId, System.Guid nodeId, System.Guid claimId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.HasNodeJobClaimAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, or null\.

<a name='DiGi.Node.PostgreSQL.Query.HasNodeJobClaimAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Query.HasNodeJobClaimAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine\.

<a name='DiGi.Node.PostgreSQL.Query.HasNodeJobClaimAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Threading.CancellationToken).claimId'></a>

`claimId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The claim\.

<a name='DiGi.Node.PostgreSQL.Query.HasNodeJobClaimAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.HasNodeJobClaimAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the history of the job holds that claim of that machine; false when not, when an identifier is empty, when the table is missing, or without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.HasNodeWorkflowMapQuotaAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,long,int,System.Threading.CancellationToken)'></a>

## Query\.HasNodeWorkflowMapQuotaAsync\(this NpgsqlConnection, Guid, string, long, int, CancellationToken\) Method

Tells whether the account can still store what the steps that map over an output will reserve, before the elements of that output are made \(18 §4\.3\)\.

It refuses only what [ExpandNodeWorkflowStepAsync\(this NpgsqlConnection, NodeWorkflowRun, NodeWorkflowStep, NodePackage, NodeWorkflowFiles, List&lt;NodeSettingResult&gt;, Func&lt;PackageManifest,NodeJobTarget,List&lt;Guid&gt;&gt;, Nullable&lt;int&gt;, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Modify.ExpandNodeWorkflowStepAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun,DiGi.Node.Classes.NodeWorkflowStep,DiGi.Node.Classes.NodePackage,DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles,System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,System.Func_DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Collections.Generic.List_System.Guid__,System.Nullable_int_,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Modify\.ExpandNodeWorkflowStepAsync\(this Npgsql\.NpgsqlConnection, DiGi\.Node\.PostgreSQL\.Classes\.NodeWorkflowRun, DiGi\.Node\.Classes\.NodeWorkflowStep, DiGi\.Node\.Classes\.NodePackage, DiGi\.Node\.PostgreSQL\.Classes\.NodeWorkflowFiles, System\.Collections\.Generic\.List\<DiGi\.Node\.Classes\.NodeSettingResult\>, System\.Func\<DiGi\.Node\.Classes\.PackageManifest,DiGi\.Node\.Enums\.NodeJobTarget,System\.Collections\.Generic\.List\<System\.Guid\>\>, System\.Nullable\<int\>, int, System\.Threading\.CancellationToken\)') would refuse too: every result of the same package that the account has may be taken over and needs no space, so all of them are subtracted. That method decides in the end.

```csharp
public static System.Threading.Tasks.Task<System.Nullable<bool>> HasNodeWorkflowMapQuotaAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid workflowId, string? binding, long elementCount, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.HasNodeWorkflowMapQuotaAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,long,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.HasNodeWorkflowMapQuotaAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,long,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.PostgreSQL.Query.HasNodeWorkflowMapQuotaAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,long,int,System.Threading.CancellationToken).binding'></a>

`binding` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The output, as a map names it: `step.output`\.

<a name='DiGi.Node.PostgreSQL.Query.HasNodeWorkflowMapQuotaAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,long,int,System.Threading.CancellationToken).elementCount'></a>

`elementCount` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The number of elements the output will have\.

<a name='DiGi.Node.PostgreSQL.Query.HasNodeWorkflowMapQuotaAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,long,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.HasNodeWorkflowMapQuotaAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,long,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
False when it does not fit; true when it does or when nothing maps over the output; null when it could not be read\.

<a name='DiGi.Node.PostgreSQL.Query.IsNodeAiLimitReachedAsync(thisNpgsql.NpgsqlConnection,int,DiGi.Node.PostgreSQL.Classes.NodeAiRun,DiGi.Node.Classes.NodePermissionSettings,bool,bool,bool,int,System.Threading.CancellationToken)'></a>

## Query\.IsNodeAiLimitReachedAsync\(this NpgsqlConnection, int, NodeAiRun, NodePermissionSettings, bool, bool, bool, int, CancellationToken\) Method

Says whether a run of an AI subject would pass one of its limits \(19 §4\)\. A workflow counts as one job\. A request that
waits for an answer is not active; it counts in the hour it was made and against the most requests that wait\.

```csharp
public static System.Threading.Tasks.Task<bool> IsNodeAiLimitReachedAsync(this Npgsql.NpgsqlConnection npgsqlConnection, int userId, DiGi.Node.PostgreSQL.Classes.NodeAiRun nodeAiRun, DiGi.Node.Classes.NodePermissionSettings? nodePermissionSettings, bool isWaiting, bool isWorkflow, bool isNew=true, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.IsNodeAiLimitReachedAsync(thisNpgsql.NpgsqlConnection,int,DiGi.Node.PostgreSQL.Classes.NodeAiRun,DiGi.Node.Classes.NodePermissionSettings,bool,bool,bool,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection; the caller holds the lock of the account\.

<a name='DiGi.Node.PostgreSQL.Query.IsNodeAiLimitReachedAsync(thisNpgsql.NpgsqlConnection,int,DiGi.Node.PostgreSQL.Classes.NodeAiRun,DiGi.Node.Classes.NodePermissionSettings,bool,bool,bool,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Query.IsNodeAiLimitReachedAsync(thisNpgsql.NpgsqlConnection,int,DiGi.Node.PostgreSQL.Classes.NodeAiRun,DiGi.Node.Classes.NodePermissionSettings,bool,bool,bool,int,System.Threading.CancellationToken).nodeAiRun'></a>

`nodeAiRun` [NodeAiRun](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeAiRun 'DiGi\.Node\.PostgreSQL\.Classes\.NodeAiRun')

The run\.

<a name='DiGi.Node.PostgreSQL.Query.IsNodeAiLimitReachedAsync(thisNpgsql.NpgsqlConnection,int,DiGi.Node.PostgreSQL.Classes.NodeAiRun,DiGi.Node.Classes.NodePermissionSettings,bool,bool,bool,int,System.Threading.CancellationToken).nodePermissionSettings'></a>

`nodePermissionSettings` [DiGi\.Node\.Classes\.NodePermissionSettings](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepermissionsettings 'DiGi\.Node\.Classes\.NodePermissionSettings')

The permissions of the subject, which hold its limits\.

<a name='DiGi.Node.PostgreSQL.Query.IsNodeAiLimitReachedAsync(thisNpgsql.NpgsqlConnection,int,DiGi.Node.PostgreSQL.Classes.NodeAiRun,DiGi.Node.Classes.NodePermissionSettings,bool,bool,bool,int,System.Threading.CancellationToken).isWaiting'></a>

`isWaiting` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the run would wait for an answer\.

<a name='DiGi.Node.PostgreSQL.Query.IsNodeAiLimitReachedAsync(thisNpgsql.NpgsqlConnection,int,DiGi.Node.PostgreSQL.Classes.NodeAiRun,DiGi.Node.Classes.NodePermissionSettings,bool,bool,bool,int,System.Threading.CancellationToken).isWorkflow'></a>

`isWorkflow` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the run is a workflow\.

<a name='DiGi.Node.PostgreSQL.Query.IsNodeAiLimitReachedAsync(thisNpgsql.NpgsqlConnection,int,DiGi.Node.PostgreSQL.Classes.NodeAiRun,DiGi.Node.Classes.NodePermissionSettings,bool,bool,bool,int,System.Threading.CancellationToken).isNew'></a>

`isNew` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the run is a new one; false when a waiting request is being answered, which was counted when made\.

<a name='DiGi.Node.PostgreSQL.Query.IsNodeAiLimitReachedAsync(thisNpgsql.NpgsqlConnection,int,DiGi.Node.PostgreSQL.Classes.NodeAiRun,DiGi.Node.Classes.NodePermissionSettings,bool,bool,bool,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.IsNodeAiLimitReachedAsync(thisNpgsql.NpgsqlConnection,int,DiGi.Node.PostgreSQL.Classes.NodeAiRun,DiGi.Node.Classes.NodePermissionSettings,bool,bool,bool,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when a limit is reached\.

<a name='DiGi.Node.PostgreSQL.Query.IsNodeAiPausedAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken)'></a>

## Query\.IsNodeAiPausedAsync\(this NpgsqlConnection, int, int, CancellationToken\) Method

Says whether all AI models of an account are paused \(19 §3\)\.

```csharp
public static System.Threading.Tasks.Task<bool> IsNodeAiPausedAsync(this Npgsql.NpgsqlConnection npgsqlConnection, int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.IsNodeAiPausedAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.IsNodeAiPausedAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Query.IsNodeAiPausedAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.IsNodeAiPausedAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when paused\.

<a name='DiGi.Node.PostgreSQL.Query.IsNodeJobOfWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken)'></a>

## Query\.IsNodeJobOfWorkflowAsync\(this NpgsqlConnection, Guid, int, int, CancellationToken\) Method

Whether a job of an account is a step of a workflow\. The engine gives such a job its input, so it cannot be run again by itself\.

```csharp
public static System.Threading.Tasks.Task<System.Nullable<bool>> IsNodeJobOfWorkflowAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid jobId, int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.IsNodeJobOfWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.IsNodeJobOfWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Query.IsNodeJobOfWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Query.IsNodeJobOfWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.IsNodeJobOfWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True or false, or null when the account has no such job or without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.IsNodeRemovedFromOwnerAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken)'></a>

## Query\.IsNodeRemovedFromOwnerAsync\(this NpgsqlConnection, Guid, int, int, CancellationToken\) Method

Says whether the account owned the machine until its removal: the removal and the end of the owner grant are of one transaction, so a grant ended then, or later, was ended by it\. A repeat of a removal is answered from this \(04 §1\)\.

```csharp
public static System.Threading.Tasks.Task<System.Nullable<bool>> IsNodeRemovedFromOwnerAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid nodeId, int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.IsNodeRemovedFromOwnerAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, or null\.

<a name='DiGi.Node.PostgreSQL.Query.IsNodeRemovedFromOwnerAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the machine\.

<a name='DiGi.Node.PostgreSQL.Query.IsNodeRemovedFromOwnerAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Query.IsNodeRemovedFromOwnerAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.IsNodeRemovedFromOwnerAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the removal of the machine ended the owner grant of the account; false for every other account and for a grant ended before; null when it could not be read or without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.IsNodeServiceStoppedAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Query\.IsNodeServiceStoppedAsync\(this NpgsqlConnection, int, CancellationToken\) Method

Gets the answer whether the operator has stopped the whole service\.

A database that holds no tables yet has stopped nothing: every table is created at the first write, so a missing one reads as not stopped rather than as unreachable.

```csharp
public static System.Threading.Tasks.Task<System.Nullable<bool>> IsNodeServiceStoppedAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.IsNodeServiceStoppedAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.IsNodeServiceStoppedAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.IsNodeServiceStoppedAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True or false, or null when it could not be read; a caller that cannot read it gives out nothing\.

<a name='DiGi.Node.PostgreSQL.Query.IsNodeWorkflowActiveAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken)'></a>

## Query\.IsNodeWorkflowActiveAsync\(this NpgsqlConnection, Guid, int, CancellationToken\) Method

Tells whether the server may go on with a step of a workflow: the workflow has not ended and not everything is stopped\.

```csharp
public static System.Threading.Tasks.Task<System.Nullable<bool>> IsNodeWorkflowActiveAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid workflowId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.IsNodeWorkflowActiveAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.IsNodeWorkflowActiveAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.PostgreSQL.Query.IsNodeWorkflowActiveAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.IsNodeWorkflowActiveAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer, or null when it is not known\.

<a name='DiGi.Node.PostgreSQL.Query.IsNodeWorkflowSharedDataAllowedAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken)'></a>

## Query\.IsNodeWorkflowSharedDataAllowedAsync\(this NpgsqlConnection, Guid, int, CancellationToken\) Method

Says whether a workflow may write shared data as far as the AI permissions go \(19 §2\): a workflow of the user may; one of
an AI model only when the permissions asked about shared data and the user answered Run\.

```csharp
public static System.Threading.Tasks.Task<bool> IsNodeWorkflowSharedDataAllowedAsync(this Npgsql.NpgsqlConnection npgsqlConnection, System.Guid workflowId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.IsNodeWorkflowSharedDataAllowedAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.IsNodeWorkflowSharedDataAllowedAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.PostgreSQL.Query.IsNodeWorkflowSharedDataAllowedAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.IsNodeWorkflowSharedDataAllowedAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when it may\.

<a name='DiGi.Node.PostgreSQL.Query.IsPostgreSQLJson(thisstring)'></a>

## Query\.IsPostgreSQLJson\(this string\) Method

Says whether a text is JSON that a `jsonb` column takes: it parses, no name or string value holds the character NUL or half a surrogate pair, and every number is finite\.

PostgreSQL accepts less than a JSON parser does, so JSON a machine sent is checked here before it reaches a command.

```csharp
public static bool IsPostgreSQLJson(this string? json);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.IsPostgreSQLJson(thisstring).json'></a>

`json` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The text, or null\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when it can be stored as `jsonb`\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAccessSerialAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken)'></a>

## Query\.NodeAccessSerialAsync\(this NpgsqlConnection, Guid, int, CancellationToken\) Method

Gets the serial of the access grants of the machine \(04 §3\): the microseconds since the epoch of the newest change of any grant of the machine, revoked ones included, so a revocation counts\.

```csharp
public static System.Threading.Tasks.Task<System.Nullable<long>> NodeAccessSerialAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid nodeId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeAccessSerialAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, or null\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAccessSerialAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the machine\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAccessSerialAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAccessSerialAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The serial, 0 when no grant was written yet; null when the table is missing or without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeActiveCountCondition()'></a>

## Query\.NodeActiveCountCondition\(\) Method

Gets the SQL that counts the unfinished jobs of the account `@user_id`\. A workflow counts as one, and the jobs it made do not \(D87\)\.

```csharp
public static string NodeActiveCountCondition();
```

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The scalar query\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAdminJobsAsync(thisNpgsql.NpgsqlConnection,System.Nullable_DiGi.Node.Enums.NodeJobStatus_,System.Nullable_System.Guid_,int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken)'></a>

## Query\.NodeAdminJobsAsync\(this NpgsqlConnection, Nullable\<NodeJobStatus\>, Nullable\<Guid\>, int, Nullable\<DateTimeOffset\>, int, CancellationToken\) Method

Reads the jobs of every account for the operator, newest first \(04, operator routes, D92\)\. The input, the result, the progress text and the error message are never read, because each of them can quote data\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.NodeAdminJob>?> NodeAdminJobsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Nullable<DiGi.Node.Enums.NodeJobStatus> nodeJobStatus=null, System.Nullable<System.Guid> nodeId=null, int count=100, System.Nullable<System.DateTimeOffset> graceEndsAt=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeAdminJobsAsync(thisNpgsql.NpgsqlConnection,System.Nullable_DiGi.Node.Enums.NodeJobStatus_,System.Nullable_System.Guid_,int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAdminJobsAsync(thisNpgsql.NpgsqlConnection,System.Nullable_DiGi.Node.Enums.NodeJobStatus_,System.Nullable_System.Guid_,int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).nodeJobStatus'></a>

`nodeJobStatus` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[DiGi\.Node\.Enums\.NodeJobStatus](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobstatus 'DiGi\.Node\.Enums\.NodeJobStatus')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

Only jobs that read as this status, or null for any\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAdminJobsAsync(thisNpgsql.NpgsqlConnection,System.Nullable_DiGi.Node.Enums.NodeJobStatus_,System.Nullable_System.Guid_,int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

Only jobs this machine claimed, or that name it and no machine claimed, or null for any\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAdminJobsAsync(thisNpgsql.NpgsqlConnection,System.Nullable_DiGi.Node.Enums.NodeJobStatus_,System.Nullable_System.Guid_,int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).count'></a>

`count` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The largest number of jobs to return\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAdminJobsAsync(thisNpgsql.NpgsqlConnection,System.Nullable_DiGi.Node.Enums.NodeJobStatus_,System.Nullable_System.Guid_,int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).graceEndsAt'></a>

`graceEndsAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The end of the grace after a start of the server, before which no claim reads as interrupted, or null\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAdminJobsAsync(thisNpgsql.NpgsqlConnection,System.Nullable_DiGi.Node.Enums.NodeJobStatus_,System.Nullable_System.Guid_,int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAdminJobsAsync(thisNpgsql.NpgsqlConnection,System.Nullable_DiGi.Node.Enums.NodeJobStatus_,System.Nullable_System.Guid_,int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeAdminJob](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeadminjob 'DiGi\.Node\.Classes\.NodeAdminJob')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The jobs; an empty list when there is none or a table is missing, or null without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAdminMachineResultsAsync(thisNpgsql.NpgsqlConnection,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken)'></a>

## Query\.NodeAdminMachineResultsAsync\(this NpgsqlConnection, Nullable\<DateTimeOffset\>, int, CancellationToken\) Method

Reads every machine that was not removed, with its owners, the jobs it holds and the evidence of its dispute mark, for the operator \(04, operator routes, D92\)\. The jobs are read without their input, result, progress text and error message\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.PostgreSQL.Classes.NodeAdminMachineResult>?> NodeAdminMachineResultsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Nullable<System.DateTimeOffset> graceEndsAt=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeAdminMachineResultsAsync(thisNpgsql.NpgsqlConnection,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAdminMachineResultsAsync(thisNpgsql.NpgsqlConnection,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).graceEndsAt'></a>

`graceEndsAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The end of the grace after a start of the server, before which no claim reads as interrupted, or null\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAdminMachineResultsAsync(thisNpgsql.NpgsqlConnection,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAdminMachineResultsAsync(thisNpgsql.NpgsqlConnection,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeAdminMachineResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeAdminMachineResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeAdminMachineResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The machines, the oldest first; an empty list when there is none or a table is missing, or null without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAdminPackagesAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Query\.NodeAdminPackagesAsync\(this NpgsqlConnection, int, CancellationToken\) Method

Reads every package for the operator \(04, operator routes, D92\): the system packages and those of accounts, the withdrawn ones too\. Neither the content of a package nor its manifest, signature or source is read\.

A system package also carries the 95th percentile of the peak memory of its runs next to its limit, over all accounts and without any of their names (25 §2).

A database that no write has upgraded yet has no column of stops and answers without one: it recorded none.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.NodeAdminPackage>?> NodeAdminPackagesAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeAdminPackagesAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAdminPackagesAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAdminPackagesAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeAdminPackage](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeadminpackage 'DiGi\.Node\.Classes\.NodeAdminPackage')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The packages ordered by name, then created\_at descending, then id, or an empty list when the table is missing, or null without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAdminWorkflowsAsync(thisNpgsql.NpgsqlConnection,System.Nullable_DiGi.Node.Enums.NodeWorkflowStatus_,System.Nullable_System.Guid_,int,int,System.Threading.CancellationToken)'></a>

## Query\.NodeAdminWorkflowsAsync\(this NpgsqlConnection, Nullable\<NodeWorkflowStatus\>, Nullable\<Guid\>, int, int, CancellationToken\) Method

Reads the workflows of every account for the operator, newest first \(04, operator routes, D92\)\. No parameter, input or output is read\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.NodeAdminWorkflow>?> NodeAdminWorkflowsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Nullable<DiGi.Node.Enums.NodeWorkflowStatus> nodeWorkflowStatus=null, System.Nullable<System.Guid> nodeId=null, int count=100, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeAdminWorkflowsAsync(thisNpgsql.NpgsqlConnection,System.Nullable_DiGi.Node.Enums.NodeWorkflowStatus_,System.Nullable_System.Guid_,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAdminWorkflowsAsync(thisNpgsql.NpgsqlConnection,System.Nullable_DiGi.Node.Enums.NodeWorkflowStatus_,System.Nullable_System.Guid_,int,int,System.Threading.CancellationToken).nodeWorkflowStatus'></a>

`nodeWorkflowStatus` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[DiGi\.Node\.Enums\.NodeWorkflowStatus](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeworkflowstatus 'DiGi\.Node\.Enums\.NodeWorkflowStatus')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

Only workflows in this status, or null for any\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAdminWorkflowsAsync(thisNpgsql.NpgsqlConnection,System.Nullable_DiGi.Node.Enums.NodeWorkflowStatus_,System.Nullable_System.Guid_,int,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

Only workflows that name this machine or have a job it claimed, or null for any\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAdminWorkflowsAsync(thisNpgsql.NpgsqlConnection,System.Nullable_DiGi.Node.Enums.NodeWorkflowStatus_,System.Nullable_System.Guid_,int,int,System.Threading.CancellationToken).count'></a>

`count` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The largest number of workflows to return\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAdminWorkflowsAsync(thisNpgsql.NpgsqlConnection,System.Nullable_DiGi.Node.Enums.NodeWorkflowStatus_,System.Nullable_System.Guid_,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAdminWorkflowsAsync(thisNpgsql.NpgsqlConnection,System.Nullable_DiGi.Node.Enums.NodeWorkflowStatus_,System.Nullable_System.Guid_,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeAdminWorkflow](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeadminworkflow 'DiGi\.Node\.Classes\.NodeAdminWorkflow')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The workflows; an empty list when there is none or a table is missing, or null without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAiDecisionAsync(thisNpgsql.NpgsqlConnection,int,DiGi.Node.PostgreSQL.Classes.NodeAiRun,int,System.Threading.CancellationToken)'></a>

## Query\.NodeAiDecisionAsync\(this NpgsqlConnection, int, NodeAiRun, int, CancellationToken\) Method

Answers one run an AI model asks for: the pause switch first, then the permissions of its subject for every script and
machine of the run \(19 §4\)\. A run that would write shared data with the choice Ask waits for the user even when the run
alone is allowed\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeAiDecision> NodeAiDecisionAsync(this Npgsql.NpgsqlConnection npgsqlConnection, int userId, DiGi.Node.PostgreSQL.Classes.NodeAiRun nodeAiRun, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeAiDecisionAsync(thisNpgsql.NpgsqlConnection,int,DiGi.Node.PostgreSQL.Classes.NodeAiRun,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection; the caller holds the lock of the account\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAiDecisionAsync(thisNpgsql.NpgsqlConnection,int,DiGi.Node.PostgreSQL.Classes.NodeAiRun,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAiDecisionAsync(thisNpgsql.NpgsqlConnection,int,DiGi.Node.PostgreSQL.Classes.NodeAiRun,int,System.Threading.CancellationToken).nodeAiRun'></a>

`nodeAiRun` [NodeAiRun](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeAiRun 'DiGi\.Node\.PostgreSQL\.Classes\.NodeAiRun')

The run\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAiDecisionAsync(thisNpgsql.NpgsqlConnection,int,DiGi.Node.PostgreSQL.Classes.NodeAiRun,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAiDecisionAsync(thisNpgsql.NpgsqlConnection,int,DiGi.Node.PostgreSQL.Classes.NodeAiRun,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeAiDecision](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeAiDecision 'DiGi\.Node\.PostgreSQL\.Classes\.NodeAiDecision')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The decision\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAiJobCountsAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken)'></a>

## Query\.NodeAiJobCountsAsync\(this NpgsqlConnection, int, int, CancellationToken\) Method

Counts the queued and the running standalone jobs and the running workflows AI models started \(19 §3\)\.

```csharp
public static System.Threading.Tasks.Task<(int Queued,int Running)> NodeAiJobCountsAsync(this Npgsql.NpgsqlConnection npgsqlConnection, int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeAiJobCountsAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAiJobCountsAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAiJobCountsAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAiJobCountsAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The two numbers\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAiPermissionAsync(thisNpgsql.NpgsqlConnection,int,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,int,System.Threading.CancellationToken)'></a>

## Query\.NodeAiPermissionAsync\(this NpgsqlConnection, int, NodePermissionSubject, Nullable\<Guid\>, int, CancellationToken\) Method

Reads the permissions of one AI subject\. A subject with none saved has the mode Ask me \(19 §7\)\.

```csharp
public static System.Threading.Tasks.Task<(DiGi.Node.Classes.NodePermissionSettings? Settings,System.Nullable<System.DateTimeOffset> UpdatedAt)> NodeAiPermissionAsync(this Npgsql.NpgsqlConnection npgsqlConnection, int userId, DiGi.Node.Enums.NodePermissionSubject nodePermissionSubject, System.Nullable<System.Guid> accessTokenId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeAiPermissionAsync(thisNpgsql.NpgsqlConnection,int,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAiPermissionAsync(thisNpgsql.NpgsqlConnection,int,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAiPermissionAsync(thisNpgsql.NpgsqlConnection,int,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).nodePermissionSubject'></a>

`nodePermissionSubject` [DiGi\.Node\.Enums\.NodePermissionSubject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodepermissionsubject 'DiGi\.Node\.Enums\.NodePermissionSubject')

The kind of the subject\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAiPermissionAsync(thisNpgsql.NpgsqlConnection,int,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).accessTokenId'></a>

`accessTokenId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The identifier of the access token, or null for the AI Assistant\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAiPermissionAsync(thisNpgsql.NpgsqlConnection,int,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAiPermissionAsync(thisNpgsql.NpgsqlConnection,int,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[DiGi\.Node\.Classes\.NodePermissionSettings](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepermissionsettings 'DiGi\.Node\.Classes\.NodePermissionSettings')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The permissions, null when the stored ones cannot be read, and the moment they were saved, null for the default\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAlarmsAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Query\.NodeAlarmsAsync\(this NpgsqlConnection, int, CancellationToken\) Method

Gets the alarms of the operator \(17 §3\.6, D92\): the ones that are open, however old, and the ones that were over within the last 90 days, the newest raised first\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.NodeAlarm>?> NodeAlarmsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeAlarmsAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, or null\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAlarmsAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAlarmsAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeAlarm](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodealarm 'DiGi\.Node\.Classes\.NodeAlarm')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The alarms; an empty list when the table is missing; null without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeApprovalExpiredCondition(string,string)'></a>

## Query\.NodeApprovalExpiredCondition\(string, string\) Method

The condition that a waiting request of an AI model is older than the time its user gives an answer \(24 §3\): 24 hours,
or the user's own choice from 1 to 72\.

```csharp
public static string NodeApprovalExpiredCondition(string userColumn, string createdColumn);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeApprovalExpiredCondition(string,string).userColumn'></a>

`userColumn` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The column of the row that holds the account\.

<a name='DiGi.Node.PostgreSQL.Query.NodeApprovalExpiredCondition(string,string).createdColumn'></a>

`createdColumn` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The column of the row that holds the moment it was made\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The condition\.

<a name='DiGi.Node.PostgreSQL.Query.NodeArtifactBytesAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Query\.NodeArtifactBytesAsync\(this NpgsqlConnection, int, CancellationToken\) Method

Gets the size of all stored artifacts and unfinished uploads of all accounts together \(18 §4\.6\)\.

```csharp
public static System.Threading.Tasks.Task<System.Nullable<long>> NodeArtifactBytesAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeArtifactBytesAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeArtifactBytesAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeArtifactBytesAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The size in bytes, or null without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeArtifactFileAsync(thisNpgsql.NpgsqlConnection,string,int,int,System.Threading.CancellationToken)'></a>

## Query\.NodeArtifactFileAsync\(this NpgsqlConnection, string, int, int, CancellationToken\) Method

Gets an artifact an account may download: one it has a reference of its own for \(18 §4\.3\)\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeArtifactFile?> NodeArtifactFileAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, string? sha256, int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeArtifactFileAsync(thisNpgsql.NpgsqlConnection,string,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeArtifactFileAsync(thisNpgsql.NpgsqlConnection,string,int,int,System.Threading.CancellationToken).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The id of the artifact\.

<a name='DiGi.Node.PostgreSQL.Query.NodeArtifactFileAsync(thisNpgsql.NpgsqlConnection,string,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Query.NodeArtifactFileAsync(thisNpgsql.NpgsqlConnection,string,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeArtifactFileAsync(thisNpgsql.NpgsqlConnection,string,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeArtifactFile](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeArtifactFile 'DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactFile')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The artifact, or null when the account has no reference for it or its time is over, whether or not the artifact exists; null without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeArtifactItemsAsync(thisNpgsql.NpgsqlConnection,int,System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken)'></a>

## Query\.NodeArtifactItemsAsync\(this NpgsqlConnection, int, IEnumerable\<string\>, int, CancellationToken\) Method

Reads what a workflow must know of artifacts\. Only those the account has a reference for are found; an id of another account looks like no artifact\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.Dictionary<string,DiGi.Node.PostgreSQL.Classes.NodeArtifactItem>?> NodeArtifactItemsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, int userId, System.Collections.Generic.IEnumerable<string>? sha256s, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeArtifactItemsAsync(thisNpgsql.NpgsqlConnection,int,System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeArtifactItemsAsync(thisNpgsql.NpgsqlConnection,int,System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Query.NodeArtifactItemsAsync(thisNpgsql.NpgsqlConnection,int,System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken).sha256s'></a>

`sha256s` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The ids of the artifacts\.

<a name='DiGi.Node.PostgreSQL.Query.NodeArtifactItemsAsync(thisNpgsql.NpgsqlConnection,int,System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeArtifactItemsAsync(thisNpgsql.NpgsqlConnection,int,System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[NodeArtifactItem](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeArtifactItem 'DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactItem')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The artifacts found, by their ids, or null without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeArtifactJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,bool,int,System.Threading.CancellationToken)'></a>

## Query\.NodeArtifactJobAsync\(this NpgsqlConnection, Guid, string, bool, int, CancellationToken\) Method

Gets the job a token acts for at the artifact routes \(04 §4\.2\)\.

A job token counts only while the job is claimed or running, its lease is alive and its creator has access to the machine. A delivery token counts where it is allowed, for the claim it was issued to.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeArtifactJob?> NodeArtifactJobAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid jobId, string? tokenHash, bool isDeliveryAllowed, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeArtifactJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,bool,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeArtifactJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,bool,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job of the route\.

<a name='DiGi.Node.PostgreSQL.Query.NodeArtifactJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,bool,int,System.Threading.CancellationToken).tokenHash'></a>

`tokenHash` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 of the token\.

<a name='DiGi.Node.PostgreSQL.Query.NodeArtifactJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,bool,int,System.Threading.CancellationToken).isDeliveryAllowed'></a>

`isDeliveryAllowed` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The answer whether a delivery token counts too, as for an upload\.

<a name='DiGi.Node.PostgreSQL.Query.NodeArtifactJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,bool,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeArtifactJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,bool,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeArtifactJob](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeArtifactJob 'DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactJob')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The job, or null when the token does not count for it or without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeArtifactResultAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken)'></a>

## Query\.NodeArtifactResultAsync\(this NpgsqlConnection, string, int, CancellationToken\) Method

Gets what is known of a stored artifact\. It does not ask whose it is, so the caller has checked that before\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.Classes.NodeArtifactResult?> NodeArtifactResultAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, string? sha256, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeArtifactResultAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeArtifactResultAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The id of the artifact\.

<a name='DiGi.Node.PostgreSQL.Query.NodeArtifactResultAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeArtifactResultAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodeArtifactResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeartifactresult 'DiGi\.Node\.Classes\.NodeArtifactResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The artifact, or null when it is not stored or without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeArtifactUploadAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,bool,int,System.Threading.CancellationToken)'></a>

## Query\.NodeArtifactUploadAsync\(this NpgsqlConnection, Guid, int, Nullable\<Guid\>, bool, int, CancellationToken\) Method

Gets an upload of an account, or of one claim of a job\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload?> NodeArtifactUploadAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid uploadId, int userId, System.Nullable<System.Guid> claimId, bool isLocked=false, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeArtifactUploadAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,bool,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeArtifactUploadAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,bool,int,System.Threading.CancellationToken).uploadId'></a>

`uploadId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The upload\.

<a name='DiGi.Node.PostgreSQL.Query.NodeArtifactUploadAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,bool,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Query.NodeArtifactUploadAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,bool,int,System.Threading.CancellationToken).claimId'></a>

`claimId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The claim whose output it must be, or null for an upload of the user\.

<a name='DiGi.Node.PostgreSQL.Query.NodeArtifactUploadAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,bool,int,System.Threading.CancellationToken).isLocked'></a>

`isLocked` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Holds the row until the transaction ends\.

<a name='DiGi.Node.PostgreSQL.Query.NodeArtifactUploadAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,bool,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeArtifactUploadAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.Guid_,bool,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeArtifactUpload](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload 'DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactUpload')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The upload, or null when it does not exist for the account and the claim, or without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeArtifactUsageAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken)'></a>

## Query\.NodeArtifactUsageAsync\(this NpgsqlConnection, int, int, CancellationToken\) Method

Gets what an account has stored: its artifacts, its unfinished uploads and what its running workflows reserved \(18 §4\.3\)\. An artifact whose time is over does not count, although the sweep may not have deleted it yet\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeArtifactUsage?> NodeArtifactUsageAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeArtifactUsageAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeArtifactUsageAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Query.NodeArtifactUsageAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeArtifactUsageAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeArtifactUsage](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeArtifactUsage 'DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactUsage')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The usage, or null without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken)'></a>

## Query\.NodeAsync\(this NpgsqlConnection, Guid, int, CancellationToken\) Method

Gets the contract [DiGi\.Node\.Classes\.Node](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.node 'DiGi\.Node\.Classes\.Node') of the machine with the given identifier from `SELECT * FROM node.node`\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.Classes.Node?> NodeAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid nodeId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, or null\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the machine\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.Node](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.node 'DiGi\.Node\.Classes\.Node')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The contract of the machine, or null when there is no such machine, when the table is missing, or without a connection; a caller that cannot read it gives out nothing\.

<a name='DiGi.Node.PostgreSQL.Query.NodeCancelSubjectAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,bool,int,System.Threading.CancellationToken)'></a>

## Query\.NodeCancelSubjectAsync\(this NpgsqlConnection, Guid, int, bool, int, CancellationToken\) Method

Reads who created a job or a workflow of the account, and what a rule about cancelling it matches\.

```csharp
public static System.Threading.Tasks.Task<System.Nullable<(DiGi.Node.Enums.NodeJobCreator CreatedBy,System.Nullable<System.Guid> AccessTokenId,string? PackageName,DiGi.Node.Enums.PackageTrust PackageTrust,System.Nullable<System.Guid> NodeId)>> NodeCancelSubjectAsync(this Npgsql.NpgsqlConnection npgsqlConnection, System.Guid id, int userId, bool isWorkflow, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeCancelSubjectAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,bool,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeCancelSubjectAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,bool,int,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job or the workflow\.

<a name='DiGi.Node.PostgreSQL.Query.NodeCancelSubjectAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,bool,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Query.NodeCancelSubjectAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,bool,int,System.Threading.CancellationToken).isWorkflow'></a>

`isWorkflow` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether it is a workflow\.

<a name='DiGi.Node.PostgreSQL.Query.NodeCancelSubjectAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,bool,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeCancelSubjectAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,bool,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[DiGi\.Node\.Enums\.NodeJobCreator](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobcreator 'DiGi\.Node\.Enums\.NodeJobCreator')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[DiGi\.Node\.Enums\.PackageTrust](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.packagetrust 'DiGi\.Node\.Enums\.PackageTrust')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The values, or null when the account has no such job or workflow\.

<a name='DiGi.Node.PostgreSQL.Query.NodeEventSerialAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken)'></a>

## Query\.NodeEventSerialAsync\(this NpgsqlConnection, Guid, int, CancellationToken\) Method

Gets the serial of the events about the machine \(04 §3\): the microseconds since the epoch of the newest event, a number that only grows as events are written, so the tray refetches them when the server's is higher\.

```csharp
public static System.Threading.Tasks.Task<System.Nullable<long>> NodeEventSerialAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid nodeId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeEventSerialAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, or null\.

<a name='DiGi.Node.PostgreSQL.Query.NodeEventSerialAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the machine\.

<a name='DiGi.Node.PostgreSQL.Query.NodeEventSerialAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeEventSerialAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The serial, 0 when no event was written yet; null when the table is missing or without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeEventSummaryAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken)'></a>

## Query\.NodeEventSummaryAsync\(this NpgsqlConnection, int, int, CancellationToken\) Method

Gets what the bell of an account shows \(04 §6, D62\): how many events wait, whether one of them pins the bell, and whether the page should keep asking\.

An event waits while it is unread and of severity Warning, Decision or Security; a decision that has been resolved no longer waits. It pins the bell when it is a decision or a security event. The page keeps polling when the account has anything to report: an unread event of any severity, a machine, an invitation or a job - an account with none of them asks once per page load.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.Classes.NodeEventSummaryResult?> NodeEventSummaryAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeEventSummaryAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, or null\.

<a name='DiGi.Node.PostgreSQL.Query.NodeEventSummaryAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the account\.

<a name='DiGi.Node.PostgreSQL.Query.NodeEventSummaryAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeEventSummaryAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodeEventSummaryResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeeventsummaryresult 'DiGi\.Node\.Classes\.NodeEventSummaryResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The summary; zero events, nothing pinned and no polling when the table is missing; null without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeFitCondition(string,string,string)'></a>

## Query\.NodeFitCondition\(string, string, string\) Method

Gets the conditions that decide whether a job may run on the claiming machine, for the claim statement, where `j` is the job, `p` its package and `a` the access row of its account\.

Both places of the claim that need them take them from here, so they cannot differ (05 §4). The same rules answer the fit routes of the web in [DiGi\.Node\.Query\.NodeFitResult\(DiGi\.Node\.Classes\.NodeSpecification,DiGi\.Node\.Classes\.PackageRequirements,System\.Int32,System\.Nullable\{System\.Boolean\},System\.Nullable\{System\.Boolean\},System\.Nullable\{System\.Int32\}\)](https://learn.microsoft.com/en-us/dotnet/api/digi.node.query.nodefitresult#digi-node-query-nodefitresult(digi-node-classes-nodespecification-digi-node-classes-packagerequirements-system-int32-system-nullable{system-boolean}-system-nullable{system-boolean}-system-nullable{system-int32}) 'DiGi\.Node\.Query\.NodeFitResult\(DiGi\.Node\.Classes\.NodeSpecification,DiGi\.Node\.Classes\.PackageRequirements,System\.Int32,System\.Nullable\{System\.Boolean\},System\.Nullable\{System\.Boolean\},System\.Nullable\{System\.Int32\}\)'). A value the machine could not report is null, which never passes a minimum.

```csharp
public static string NodeFitCondition(string threads, string memoryMiB, string diskGiB);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeFitCondition(string,string,string).threads'></a>

`threads` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The parameter that holds the threads the job may take\.

<a name='DiGi.Node.PostgreSQL.Query.NodeFitCondition(string,string,string).memoryMiB'></a>

`memoryMiB` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The parameter that holds the memory the job may take\.

<a name='DiGi.Node.PostgreSQL.Query.NodeFitCondition(string,string,string).diskGiB'></a>

`diskGiB` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The parameter that holds the disk space the job may take\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The conditions, joined with AND\.

<a name='DiGi.Node.PostgreSQL.Query.NodeHourCountCondition()'></a>

## Query\.NodeHourCountCondition\(\) Method

Gets the SQL that counts the jobs the account `@user_id` made in the last hour\. A workflow counts as one, and the jobs it made do not \(D87\)\.

```csharp
public static string NodeHourCountCondition();
```

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The scalar query\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobArtifactFileAsync(thisNpgsql.NpgsqlConnection,string,System.Guid,int,System.Threading.CancellationToken)'></a>

## Query\.NodeJobArtifactFileAsync\(this NpgsqlConnection, string, Guid, int, CancellationToken\) Method

Gets an input artifact of a job, which is all a job token may download \(18 §4\.3\)\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeArtifactFile?> NodeJobArtifactFileAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, string? sha256, System.Guid jobId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeJobArtifactFileAsync(thisNpgsql.NpgsqlConnection,string,System.Guid,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobArtifactFileAsync(thisNpgsql.NpgsqlConnection,string,System.Guid,int,System.Threading.CancellationToken).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The id of the artifact\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobArtifactFileAsync(thisNpgsql.NpgsqlConnection,string,System.Guid,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job of the token\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobArtifactFileAsync(thisNpgsql.NpgsqlConnection,string,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobArtifactFileAsync(thisNpgsql.NpgsqlConnection,string,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeArtifactFile](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeArtifactFile 'DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactFile')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The artifact, or null when it is no input of the job, whether or not it exists; null without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken)'></a>

## Query\.NodeJobAsync\(this NpgsqlConnection, Guid, int, Nullable\<DateTimeOffset\>, int, CancellationToken\) Method

Gets the job of the account from `node.job`; an account reads only its own jobs\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.Classes.NodeJob?> NodeJobAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid jobId, int userId, System.Nullable<System.DateTimeOffset> graceEndsAt=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the job\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the account that owns the job\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).graceEndsAt'></a>

`graceEndsAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The end of the grace after a start of the server, before which no claim reads as interrupted, or null\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodeJob](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejob 'DiGi\.Node\.Classes\.NodeJob')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The [DiGi\.Node\.Classes\.NodeJob](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejob 'DiGi\.Node\.Classes\.NodeJob'), or null when there is none, when the account does not own it, or when the table is missing\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobByDeliveryTokenAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken)'></a>

## Query\.NodeJobByDeliveryTokenAsync\(this NpgsqlConnection, string, int, CancellationToken\) Method

Gets the job a live delivery token belongs to \(the token of D20, 04 §4\.2\), read from the row of `node.job` the hash matches\.

The hash matches the row, the claim the token was issued under is a claim of this job whose result would still be taken, the creator has active access to the machine of that claim, and the token has not expired. The claim need not be the current one: a job that moved on still takes the result of an earlier claim (04 §4.2). A stored null expiry counts as no expiry.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.Classes.NodeJob?> NodeJobByDeliveryTokenAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, string? deliveryTokenHash, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeJobByDeliveryTokenAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobByDeliveryTokenAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).deliveryTokenHash'></a>

`deliveryTokenHash` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 of the delivery token\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobByDeliveryTokenAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobByDeliveryTokenAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodeJob](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejob 'DiGi\.Node\.Classes\.NodeJob')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The job the token belongs to, or null when the token is unknown, expired or no longer bound to the claim of the job, when the hash is blank, when the table is missing, or without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobCancellationsAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeHeldJob_,int,System.Threading.CancellationToken)'></a>

## Query\.NodeJobCancellationsAsync\(this NpgsqlConnection, Guid, IEnumerable\<NodeHeldJob\>, int, CancellationToken\) Method

Gets the jobs the machine must stop \(04 §3, §5\.1\): every job it holds whose stored state is [DiGi\.Node\.Enums\.NodeJobStatus\.CancelRequested](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobstatus.cancelrequested 'DiGi\.Node\.Enums\.NodeJobStatus\.CancelRequested'), and every job the machine says it holds whose claim of this machine is no longer to be worked on, with the reason\.

A listed job is answered when it is [DiGi\.Node\.Enums\.NodeJobStatus\.Canceled](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobstatus.canceled 'DiGi\.Node\.Enums\.NodeJobStatus\.Canceled') (a "Stop now" ends a job that way, without a cancel request), when another claim finished it ([DiGi\.Node\.Enums\.NodeJobReason\.CompletedElsewhere](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobreason.completedelsewhere 'DiGi\.Node\.Enums\.NodeJobReason\.CompletedElsewhere')), or when another machine holds it now. A job whose claim this machine may still resume or deliver - interrupted, waiting again or expired - is not answered, and a listed claim the machine never made is ignored.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.NodeJobCancellation>?> NodeJobCancellationsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid nodeId, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.NodeHeldJob>? nodeHeldJobs=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeJobCancellationsAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeHeldJob_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, or null\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobCancellationsAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeHeldJob_,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the machine\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobCancellationsAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeHeldJob_,int,System.Threading.CancellationToken).nodeHeldJobs'></a>

`nodeHeldJobs` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Node\.Classes\.NodeHeldJob](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeheldjob 'DiGi\.Node\.Classes\.NodeHeldJob')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The jobs the machine says it holds, or null\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobCancellationsAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeHeldJob_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobCancellationsAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeHeldJob_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeJobCancellation](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobcancellation 'DiGi\.Node\.Classes\.NodeJobCancellation')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The jobs to stop with their reasons; an empty list when there is none, or null when the table is missing or without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobClaimDetailsAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,int,System.Threading.CancellationToken)'></a>

## Query\.NodeJobClaimDetailsAsync\(this NpgsqlConnection, Guid, Guid, int, CancellationToken\) Method

Gets the pieces of the answer to a claim of a job \(04 §4\.1\) that the row of `node.job` does not carry, for the machine that holds the claim\.

One read joins the job with its package and with the access row of the job owner to the claiming machine. It fills [Package](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeJobClaimDetails.Package 'DiGi\.Node\.PostgreSQL\.Classes\.NodeJobClaimDetails\.Package') (the SHA-256 of the ZIP, the trust level and the entry point of the manifest), [Execution](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeJobClaimDetails.Execution 'DiGi\.Node\.PostgreSQL\.Classes\.NodeJobClaimDetails\.Execution') (the stored idempotence and attempt columns of `node.package`, which are the manifest's asks after the caps of the server, with the promises of the manifest), [Limits](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeJobClaimDetails.Limits 'DiGi\.Node\.PostgreSQL\.Classes\.NodeJobClaimDetails\.Limits') (the wall clock and the output of the manifest, the raised memory limit of the job or the memory limit of the package), [Reservation](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeJobClaimDetails.Reservation 'DiGi\.Node\.PostgreSQL\.Classes\.NodeJobClaimDetails\.Reservation') (the booked columns of the job with the processes of the package), [JobOwner](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeJobClaimDetails.JobOwner 'DiGi\.Node\.PostgreSQL\.Classes\.NodeJobClaimDetails\.JobOwner') and [Capabilities](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeJobClaimDetails.Capabilities 'DiGi\.Node\.PostgreSQL\.Classes\.NodeJobClaimDetails\.Capabilities') (the capabilities of the manifest). Two pieces no row stores and this method therefore never fills: the SHA-256 of the manifest ([DiGi\.Node\.Classes\.NodePackageReference\.ManifestSha256](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepackagereference.manifestsha256 'DiGi\.Node\.Classes\.NodePackageReference\.ManifestSha256')) and a per-job processor cap ([DiGi\.Node\.Classes\.NodeJobLimits\.MaxCpuPercent](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejoblimits.maxcpupercent 'DiGi\.Node\.Classes\.NodeJobLimits\.MaxCpuPercent')) are always null.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeJobClaimDetails?> NodeJobClaimDetailsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid jobId, System.Guid nodeId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeJobClaimDetailsAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobClaimDetailsAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job the machine claimed\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobClaimDetailsAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine that holds the claim; its access row gives the owner\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobClaimDetailsAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobClaimDetailsAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeJobClaimDetails](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeJobClaimDetails 'DiGi\.Node\.PostgreSQL\.Classes\.NodeJobClaimDetails')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The details of the claim answer, or null when there is no such job, when an identifier is empty, when the table is missing, or without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobClaimNodeIdAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken)'></a>

## Query\.NodeJobClaimNodeIdAsync\(this NpgsqlConnection, Guid, int, CancellationToken\) Method

Gets the machine whose live claim holds a job now \- one in `Claimed`, `Running` or `CancelRequested` \- so a route can tell a job another machine is running \(404, someone else's resource, 04 §1\) from a state conflict \(409: a wrong claim on one's own job, or a job that ended while the request travelled, 04 §4\.3\)\.

```csharp
public static System.Threading.Tasks.Task<System.Nullable<System.Guid>> NodeJobClaimNodeIdAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid jobId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeJobClaimNodeIdAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, or null\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobClaimNodeIdAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobClaimNodeIdAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobClaimNodeIdAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The machine that holds the live claim, or null when the job is terminal, unclaimed, unknown, the table is missing, or without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobForUpdateAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken)'></a>

## Query\.NodeJobForUpdateAsync\(this NpgsqlConnection, Guid, int, CancellationToken\) Method

Gets a job and locks its row until the transaction ends, so two changes of one job run one after the other\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.Classes.NodeJob?> NodeJobForUpdateAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid jobId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeJobForUpdateAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, inside a transaction\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobForUpdateAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobForUpdateAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobForUpdateAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodeJob](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejob 'DiGi\.Node\.Classes\.NodeJob')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The job with its stored status, or null when there is none\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobIdByRequestIdAsync(thisNpgsql.NpgsqlConnection,int,System.Guid,int,System.Threading.CancellationToken)'></a>

## Query\.NodeJobIdByRequestIdAsync\(this NpgsqlConnection, int, Guid, int, CancellationToken\) Method

Gets the id of the job an account already created with a request id, so a repeated request answers with the job it started instead of starting another one\.

The lookup uses the unique index on `(user_id, request_id)` of the job table, so at most one job carries a given request id for a given account.

```csharp
public static System.Threading.Tasks.Task<System.Nullable<System.Guid>> NodeJobIdByRequestIdAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, int userId, System.Guid requestId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeJobIdByRequestIdAsync(thisNpgsql.NpgsqlConnection,int,System.Guid,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobIdByRequestIdAsync(thisNpgsql.NpgsqlConnection,int,System.Guid,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account that created the job\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobIdByRequestIdAsync(thisNpgsql.NpgsqlConnection,int,System.Guid,int,System.Threading.CancellationToken).requestId'></a>

`requestId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The request id the account sent\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobIdByRequestIdAsync(thisNpgsql.NpgsqlConnection,int,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobIdByRequestIdAsync(thisNpgsql.NpgsqlConnection,int,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The id of the job, or null when no job of the account carries the request id, when the request id is empty, when the table is missing, or without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobLogLinesAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken)'></a>

## Query\.NodeJobLogLinesAsync\(this NpgsqlConnection, Guid, int, int, CancellationToken\) Method

Gets the last [count](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Query.NodeJobLogLinesAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).count 'DiGi\.Node\.PostgreSQL\.Query\.NodeJobLogLinesAsync\(this Npgsql\.NpgsqlConnection, System\.Guid, int, int, System\.Threading\.CancellationToken\)\.count') log lines of a job, oldest first\. The caller checks that the job belongs to the account asking for it\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<string>?> NodeJobLogLinesAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid jobId, int count=200, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeJobLogLinesAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobLogLinesAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job whose log lines are read\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobLogLinesAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).count'></a>

`count` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of log lines to read, at least 1\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobLogLinesAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobLogLinesAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The log lines, oldest first, or an empty list when the job is empty, when the input is unusable, when the table is missing, or without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobMapAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.List_string__,int,System.Threading.CancellationToken)'></a>

## Query\.NodeJobMapAsync\(this NpgsqlConnection, Guid, IReadOnlyDictionary\<string,List\<string\>\>, int, CancellationToken\) Method

Reads what is needed to check the map file of a workflow's job: nothing for a job of no workflow and for a package that declares no map\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeJobMap?> NodeJobMapAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid jobId, System.Collections.Generic.IReadOnlyDictionary<string,System.Collections.Generic.List<string>>? outputs, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeJobMapAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.List_string__,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobMapAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.List_string__,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobMapAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.List_string__,int,System.Threading.CancellationToken).outputs'></a>

`outputs` [System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

The artifacts of its outputs by their names\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobMapAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.List_string__,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobMapAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.List_string__,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeJobMap](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeJobMap 'DiGi\.Node\.PostgreSQL\.Classes\.NodeJobMap')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The map of the job, or null when there is nothing to check\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobMeasuresAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken)'></a>

## Query\.NodeJobMeasuresAsync\(this NpgsqlConnection, Guid, int, CancellationToken\) Method

Reads what the last ended claim of a job really used \(25 §1\), for the details of the job\. The caller has checked that the job is the account's own\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.Classes.NodeJobMeasures?> NodeJobMeasuresAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid jobId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeJobMeasuresAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobMeasuresAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobMeasuresAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobMeasuresAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodeJobMeasures](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobmeasures 'DiGi\.Node\.Classes\.NodeJobMeasures')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The measures, or null when no claim reported one, when the table is missing, or without a connection\. An unknown value is null, never 0\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobOutputBytesAsync(thisNpgsql.NpgsqlConnection,System.Nullable_System.Guid_,int,System.Threading.CancellationToken)'></a>

## Query\.NodeJobOutputBytesAsync\(this NpgsqlConnection, Nullable\<Guid\>, int, CancellationToken\) Method

Gets the size of everything one claim of a job uploaded so far, to hold it to `limits.outputMiB` of its package\. An artifact given under two outputs counts once\.

```csharp
public static System.Threading.Tasks.Task<long> NodeJobOutputBytesAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Nullable<System.Guid> claimId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeJobOutputBytesAsync(thisNpgsql.NpgsqlConnection,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobOutputBytesAsync(thisNpgsql.NpgsqlConnection,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).claimId'></a>

`claimId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The claim\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobOutputBytesAsync(thisNpgsql.NpgsqlConnection,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobOutputBytesAsync(thisNpgsql.NpgsqlConnection,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The size in bytes, 0 for no claim or without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobOutputsAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,int,System.Threading.CancellationToken)'></a>

## Query\.NodeJobOutputsAsync\(this NpgsqlConnection, Guid, Guid, int, CancellationToken\) Method

Reads what a claim uploaded for the outputs of its job and compares it with the manifest: an output that takes one needs exactly one element, and a collection may be empty\.

The same artifact twice under one name counts once, because a machine that lost an answer sends its output again.

```csharp
public static System.Threading.Tasks.Task<(System.Collections.Generic.Dictionary<string,System.Collections.Generic.List<string>>? Outputs,string? Message)> NodeJobOutputsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid jobId, System.Guid claimId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeJobOutputsAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobOutputsAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobOutputsAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,int,System.Threading.CancellationToken).claimId'></a>

`claimId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The claim that uploaded the outputs\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobOutputsAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobOutputsAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The ids by the names of the outputs, or null for a job that runs no step; and what does not match, or null\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobPermissionAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeAiRun,DiGi.Node.PostgreSQL.Classes.NodeAiDecision,int,System.Threading.CancellationToken)'></a>

## Query\.NodeJobPermissionAsync\(this NpgsqlConnection, NodeAiRun, NodeAiDecision, int, CancellationToken\) Method

Makes the record stored with a job or a workflow of an AI model, with the words on what allowed it \(19 §6\)\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.Classes.NodeJobPermission> NodeJobPermissionAsync(this Npgsql.NpgsqlConnection npgsqlConnection, DiGi.Node.PostgreSQL.Classes.NodeAiRun nodeAiRun, DiGi.Node.PostgreSQL.Classes.NodeAiDecision nodeAiDecision, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeJobPermissionAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeAiRun,DiGi.Node.PostgreSQL.Classes.NodeAiDecision,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobPermissionAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeAiRun,DiGi.Node.PostgreSQL.Classes.NodeAiDecision,int,System.Threading.CancellationToken).nodeAiRun'></a>

`nodeAiRun` [NodeAiRun](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeAiRun 'DiGi\.Node\.PostgreSQL\.Classes\.NodeAiRun')

The run\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobPermissionAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeAiRun,DiGi.Node.PostgreSQL.Classes.NodeAiDecision,int,System.Threading.CancellationToken).nodeAiDecision'></a>

`nodeAiDecision` [NodeAiDecision](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeAiDecision 'DiGi\.Node\.PostgreSQL\.Classes\.NodeAiDecision')

The decision on it\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobPermissionAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeAiRun,DiGi.Node.PostgreSQL.Classes.NodeAiDecision,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobPermissionAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeAiRun,DiGi.Node.PostgreSQL.Classes.NodeAiDecision,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodeJobPermission](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobpermission 'DiGi\.Node\.Classes\.NodeJobPermission')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The record\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobsAsync(thisNpgsql.NpgsqlConnection,int,int,System.Nullable_System.DateTimeOffset_,System.Nullable_DiGi.Node.Enums.NodeJobStatus_,bool,int,System.Threading.CancellationToken)'></a>

## Query\.NodeJobsAsync\(this NpgsqlConnection, int, int, Nullable\<DateTimeOffset\>, Nullable\<NodeJobStatus\>, bool, int, CancellationToken\) Method

Gets the jobs of one account, newest first, without their input, checkpoint and result, which only one job read at a time carries: a list of them has no bound on its size\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.NodeJob>?> NodeJobsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, int userId, int count=100, System.Nullable<System.DateTimeOffset> graceEndsAt=null, System.Nullable<DiGi.Node.Enums.NodeJobStatus> nodeJobStatus=null, bool isStandalone=false, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeJobsAsync(thisNpgsql.NpgsqlConnection,int,int,System.Nullable_System.DateTimeOffset_,System.Nullable_DiGi.Node.Enums.NodeJobStatus_,bool,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobsAsync(thisNpgsql.NpgsqlConnection,int,int,System.Nullable_System.DateTimeOffset_,System.Nullable_DiGi.Node.Enums.NodeJobStatus_,bool,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the account\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobsAsync(thisNpgsql.NpgsqlConnection,int,int,System.Nullable_System.DateTimeOffset_,System.Nullable_DiGi.Node.Enums.NodeJobStatus_,bool,int,System.Threading.CancellationToken).count'></a>

`count` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The maximum number of jobs to read\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobsAsync(thisNpgsql.NpgsqlConnection,int,int,System.Nullable_System.DateTimeOffset_,System.Nullable_DiGi.Node.Enums.NodeJobStatus_,bool,int,System.Threading.CancellationToken).graceEndsAt'></a>

`graceEndsAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The end of the grace after a start of the server, before which no claim reads as interrupted, or null\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobsAsync(thisNpgsql.NpgsqlConnection,int,int,System.Nullable_System.DateTimeOffset_,System.Nullable_DiGi.Node.Enums.NodeJobStatus_,bool,int,System.Threading.CancellationToken).nodeJobStatus'></a>

`nodeJobStatus` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[DiGi\.Node\.Enums\.NodeJobStatus](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobstatus 'DiGi\.Node\.Enums\.NodeJobStatus')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The status to keep, as it reads now; null keeps every job\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobsAsync(thisNpgsql.NpgsqlConnection,int,int,System.Nullable_System.DateTimeOffset_,System.Nullable_DiGi.Node.Enums.NodeJobStatus_,bool,int,System.Threading.CancellationToken).isStandalone'></a>

`isStandalone` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The answer whether only jobs that belong to no workflow are read\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobsAsync(thisNpgsql.NpgsqlConnection,int,int,System.Nullable_System.DateTimeOffset_,System.Nullable_DiGi.Node.Enums.NodeJobStatus_,bool,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobsAsync(thisNpgsql.NpgsqlConnection,int,int,System.Nullable_System.DateTimeOffset_,System.Nullable_DiGi.Node.Enums.NodeJobStatus_,bool,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeJob](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejob 'DiGi\.Node\.Classes\.NodeJob')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The jobs, newest first; an empty list when there is none or the table is missing, or null when it could not be read\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobStoredStatuses(thisSystem.Nullable_DiGi.Node.Enums.NodeJobStatus_)'></a>

## Query\.NodeJobStoredStatuses\(this Nullable\<NodeJobStatus\>\) Method

Gives the stored statuses whose jobs can read as the one asked for\. A claim whose lease ran out reads as Interrupted, and a cancel request as Canceled or Queued, before the sweep stores it, so a filter reads these and keeps only the jobs that do read so\.

```csharp
public static short[]? NodeJobStoredStatuses(this System.Nullable<DiGi.Node.Enums.NodeJobStatus> nodeJobStatus);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeJobStoredStatuses(thisSystem.Nullable_DiGi.Node.Enums.NodeJobStatus_).nodeJobStatus'></a>

`nodeJobStatus` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[DiGi\.Node\.Enums\.NodeJobStatus](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobstatus 'DiGi\.Node\.Enums\.NodeJobStatus')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The status asked for, or null for any\.

#### Returns
[System\.Int16](https://learn.microsoft.com/en-us/dotnet/api/system.int16 'System\.Int16')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
The stored status numbers, or null for any\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobWorkflowIdAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken)'></a>

## Query\.NodeJobWorkflowIdAsync\(this NpgsqlConnection, Guid, int, CancellationToken\) Method

Gets the workflow a job belongs to\.

```csharp
public static System.Threading.Tasks.Task<System.Nullable<System.Guid>> NodeJobWorkflowIdAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid jobId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeJobWorkflowIdAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobWorkflowIdAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobWorkflowIdAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobWorkflowIdAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The id of the workflow, or null for a single job\.

<a name='DiGi.Node.PostgreSQL.Query.NodeKeyAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken)'></a>

## Query\.NodeKeyAsync\(this NpgsqlConnection, Guid, int, CancellationToken\) Method

Gets the key material of the machine with the given identifier: the key that signs its requests now, and the one that waits for its confirmation\.

The contract [DiGi\.Node\.Classes\.Node](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.node 'DiGi\.Node\.Classes\.Node') deliberately carries no part of it.

A pending key that has waited longer than [DiGi\.Node\.Constants\.Duration\.PendingKey](https://learn.microsoft.com/en-us/dotnet/api/digi.node.constants.duration.pendingkey 'DiGi\.Node\.Constants\.Duration\.PendingKey') is not answered, so it opens no session and signs nothing although its columns are still set (04 §2.1 rule 6).

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeKeyResult?> NodeKeyAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid nodeId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeKeyAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, or null\.

<a name='DiGi.Node.PostgreSQL.Query.NodeKeyAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the machine\.

<a name='DiGi.Node.PostgreSQL.Query.NodeKeyAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeKeyAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeKeyResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeKeyResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeKeyResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The key material of the machine, or null when there is no such machine, when the table is missing, or without a connection; a caller that cannot read it gives out nothing\.

<a name='DiGi.Node.PostgreSQL.Query.NodeMachineEventsAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Nullable_long_,int,int,System.Threading.CancellationToken)'></a>

## Query\.NodeMachineEventsAsync\(this NpgsqlConnection, Guid, Nullable\<long\>, int, int, CancellationToken\) Method

Gets the events about one machine as its tray may show them \(04 §3, 17 §7\.3\), oldest first, those after a cursor\.

Only the events about that machine, told to its active owners (the owners of a machine sit at it); an event told to several owners at once is one event. The event carries its sentence, which is rendered from the data, but not the data itself, and not the read and resolved times, which belong to the account that is told. No other machine's event, no job input or result is in it. A page that is cut keeps every event of the serial it ends on, so the next page starts after it without losing one.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.Classes.NodeEventsResult?> NodeMachineEventsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid nodeId, System.Nullable<long> after=null, int take=50, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeMachineEventsAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Nullable_long_,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, or null\.

<a name='DiGi.Node.PostgreSQL.Query.NodeMachineEventsAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Nullable_long_,int,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the machine\.

<a name='DiGi.Node.PostgreSQL.Query.NodeMachineEventsAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Nullable_long_,int,int,System.Threading.CancellationToken).after'></a>

`after` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The serial after which events are read, or null for all\.

<a name='DiGi.Node.PostgreSQL.Query.NodeMachineEventsAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Nullable_long_,int,int,System.Threading.CancellationToken).take'></a>

`take` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

How many events at most, between 1 and the limit of [DiGi\.Node\.Constants\.Limit\.MaxTake](https://learn.microsoft.com/en-us/dotnet/api/digi.node.constants.limit.maxtake 'DiGi\.Node\.Constants\.Limit\.MaxTake')\.

<a name='DiGi.Node.PostgreSQL.Query.NodeMachineEventsAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Nullable_long_,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeMachineEventsAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Nullable_long_,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodeEventsResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeeventsresult 'DiGi\.Node\.Classes\.NodeEventsResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The events with the cursor to continue from: the serial of the last event of a full page, or else the newest serial of any event about the machine \- the number the heartbeat answers \- so a tray that has read the answer is not told again of events it may not see; an empty result when the table is missing; null without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeMapJobsAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,long,int,int,System.Threading.CancellationToken)'></a>

## Query\.NodeMapJobsAsync\(this NpgsqlConnection, Guid, int, long, int, int, CancellationToken\) Method

Reads the finished jobs of a caller's workflow maps with a number above the given one, numbered before by [SetNodeJobMapSerialsAsync\(this NpgsqlConnection, Guid, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Modify.SetNodeJobMapSerialsAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Modify\.SetNodeJobMapSerialsAsync\(this Npgsql\.NpgsqlConnection, System\.Guid, int, System\.Threading\.CancellationToken\)')\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeMapJobs?> NodeMapJobsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid workflowId, int userId, long after, int count, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeMapJobsAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,long,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeMapJobsAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,long,int,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.PostgreSQL.Query.NodeMapJobsAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,long,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account of the caller\.

<a name='DiGi.Node.PostgreSQL.Query.NodeMapJobsAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,long,int,int,System.Threading.CancellationToken).after'></a>

`after` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The number of the last answer; 0 for the first one\.

<a name='DiGi.Node.PostgreSQL.Query.NodeMapJobsAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,long,int,int,System.Threading.CancellationToken).count'></a>

`count` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The largest number of jobs to answer\.

<a name='DiGi.Node.PostgreSQL.Query.NodeMapJobsAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,long,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeMapJobsAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,long,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeMapJobs](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeMapJobs 'DiGi\.Node\.PostgreSQL\.Classes\.NodeMapJobs')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The jobs and what holds for the workflow, or null for a workflow that is not the caller's\.

<a name='DiGi.Node.PostgreSQL.Query.NodeNotificationPreferencesAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken)'></a>

## Query\.NodeNotificationPreferencesAsync\(this NpgsqlConnection, int, int, CancellationToken\) Method

Gets the notification preferences that count for an account \(17 §6\): the stored ones over the defaults, with the channels that cannot be muted on\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.NodeNotificationPreference>?> NodeNotificationPreferencesAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeNotificationPreferencesAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, or null\.

<a name='DiGi.Node.PostgreSQL.Query.NodeNotificationPreferencesAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the account\.

<a name='DiGi.Node.PostgreSQL.Query.NodeNotificationPreferencesAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeNotificationPreferencesAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeNotificationPreference](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodenotificationpreference 'DiGi\.Node\.Classes\.NodeNotificationPreference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
One preference per category, see [DiGi\.Node\.Query\.NodeNotificationPreferences\(System\.Collections\.Generic\.IEnumerable\{DiGi\.Node\.Classes\.NodeNotificationPreference\}\)](https://learn.microsoft.com/en-us/dotnet/api/digi.node.query.nodenotificationpreferences#digi-node-query-nodenotificationpreferences(system-collections-generic-ienumerable{digi-node-classes-nodenotificationpreference}) 'DiGi\.Node\.Query\.NodeNotificationPreferences\(System\.Collections\.Generic\.IEnumerable\{DiGi\.Node\.Classes\.NodeNotificationPreference\}\)'); the defaults when the account stored none or the table is missing; null without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeOrphanedUserIdsAsync(thisNpgsql.NpgsqlConnection,bool,int,System.Threading.CancellationToken)'></a>

## Query\.NodeOrphanedUserIdsAsync\(this NpgsqlConnection, bool, int, CancellationToken\) Method

Gets the missing accounts whose data is due for the next step: already released, to be deleted; or missing for longer than the grace, to be released\.

```csharp
public static System.Threading.Tasks.Task<int[]> NodeOrphanedUserIdsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, bool released, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeOrphanedUserIdsAsync(thisNpgsql.NpgsqlConnection,bool,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeOrphanedUserIdsAsync(thisNpgsql.NpgsqlConnection,bool,int,System.Threading.CancellationToken).released'></a>

`released` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True for the accounts released by an earlier run, false for the ones whose grace has ended\.

<a name='DiGi.Node.PostgreSQL.Query.NodeOrphanedUserIdsAsync(thisNpgsql.NpgsqlConnection,bool,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeOrphanedUserIdsAsync(thisNpgsql.NpgsqlConnection,bool,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The account ids\.

<a name='DiGi.Node.PostgreSQL.Query.NodeOwnerUserIdsAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken)'></a>

## Query\.NodeOwnerUserIdsAsync\(this NpgsqlConnection, Guid, int, CancellationToken\) Method

Gets the accounts that hold an active owner grant on a machine \(15 §2\), the accounts its events are written for and whose existence a session request checks \(05 §1\.2\)\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<int>?> NodeOwnerUserIdsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid nodeId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeOwnerUserIdsAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, or null\.

<a name='DiGi.Node.PostgreSQL.Query.NodeOwnerUserIdsAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the machine\.

<a name='DiGi.Node.PostgreSQL.Query.NodeOwnerUserIdsAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeOwnerUserIdsAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The account ids, empty when no owner is left; null when it could not be read or without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken)'></a>

## Query\.NodePackageAsync\(this NpgsqlConnection, Guid, int, int, CancellationToken\) Method

Gets the package with the given id that this account may see, disabled ones included: the caller tells a disabled version from a missing one\.

A package is visible to an account when it is public (`owner_user_id IS NULL`) or owned by that account; the `disabled_at` column is read but never filtered on.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.Classes.NodePackage?> NodePackageAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid packageId, int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).packageId'></a>

`packageId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the package\.

<a name='DiGi.Node.PostgreSQL.Query.NodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account that asks for it\.

<a name='DiGi.Node.PostgreSQL.Query.NodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodePackage](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepackage 'DiGi\.Node\.Classes\.NodePackage')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The package, or null when the input is empty, when no row matches, when the table is missing, or without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodePackageContentAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken)'></a>

## Query\.NodePackageContentAsync\(this NpgsqlConnection, Guid, int, CancellationToken\) Method

Gets the content of the ZIP of the package\.

```csharp
public static System.Threading.Tasks.Task<byte[]?> NodePackageContentAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid packageId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodePackageContentAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodePackageContentAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).packageId'></a>

`packageId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the package\.

<a name='DiGi.Node.PostgreSQL.Query.NodePackageContentAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodePackageContentAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The content of the ZIP of the package, or null when it could not be read; a caller that cannot read it gives out nothing\.

<a name='DiGi.Node.PostgreSQL.Query.NodePackageForNodeBySha256Async(thisNpgsql.NpgsqlConnection,string,System.Guid,int,System.Threading.CancellationToken)'></a>

## Query\.NodePackageForNodeBySha256Async\(this NpgsqlConnection, string, Guid, int, CancellationToken\) Method

Gets the package with the given SHA\-256 that a job of this machine needs \(04 §4\): only a package a live lease of the machine references, never one of a job it does not hold\.

The route answers 404 for anything else. The lease of a job is live while the job is claimed, running, or waiting for its acknowledgement of a stop, and its lease has not run out (the same columns and period the sweep of 05 §4 ends a claim on).

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.Classes.NodePackage?> NodePackageForNodeBySha256Async(this Npgsql.NpgsqlConnection? npgsqlConnection, string? sha256, System.Guid nodeId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodePackageForNodeBySha256Async(thisNpgsql.NpgsqlConnection,string,System.Guid,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodePackageForNodeBySha256Async(thisNpgsql.NpgsqlConnection,string,System.Guid,int,System.Threading.CancellationToken).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 of the package ZIP\.

<a name='DiGi.Node.PostgreSQL.Query.NodePackageForNodeBySha256Async(thisNpgsql.NpgsqlConnection,string,System.Guid,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine that must hold the lease\.

<a name='DiGi.Node.PostgreSQL.Query.NodePackageForNodeBySha256Async(thisNpgsql.NpgsqlConnection,string,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodePackageForNodeBySha256Async(thisNpgsql.NpgsqlConnection,string,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodePackage](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepackage 'DiGi\.Node\.Classes\.NodePackage')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The package, or null when no live lease of the machine references it, when the input is blank, when the table is missing, or without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodePackageIdBySha256Async(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken)'></a>

## Query\.NodePackageIdBySha256Async\(this NpgsqlConnection, string, int, CancellationToken\) Method

Gets the id of the package stored for a content address, so a package published again is answered with the row it already has\.

```csharp
public static System.Threading.Tasks.Task<System.Nullable<System.Guid>> NodePackageIdBySha256Async(this Npgsql.NpgsqlConnection? npgsqlConnection, string? sha256, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodePackageIdBySha256Async(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodePackageIdBySha256Async(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 of the ZIP, lowercase hexadecimal\.

<a name='DiGi.Node.PostgreSQL.Query.NodePackageIdBySha256Async(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodePackageIdBySha256Async(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The id, or null when no package has that hash, when the input is blank, when the table is missing, or without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodePackageLatestIdAsync(thisNpgsql.NpgsqlConnection,string,int,int,System.Threading.CancellationToken)'></a>

## Query\.NodePackageLatestIdAsync\(this NpgsqlConnection, string, int, int, CancellationToken\) Method

Gets the id of the newest enabled version of a script: among the package rows with the given name that are not disabled and that this user owns \(or that no user owns\), the one with the latest created\_at, ties broken by id\.

```csharp
public static System.Threading.Tasks.Task<System.Nullable<System.Guid>> NodePackageLatestIdAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, string? name, int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodePackageLatestIdAsync(thisNpgsql.NpgsqlConnection,string,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodePackageLatestIdAsync(thisNpgsql.NpgsqlConnection,string,int,int,System.Threading.CancellationToken).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the script\.

<a name='DiGi.Node.PostgreSQL.Query.NodePackageLatestIdAsync(thisNpgsql.NpgsqlConnection,string,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The user whose owned rows count alongside the rows owned by no user\.

<a name='DiGi.Node.PostgreSQL.Query.NodePackageLatestIdAsync(thisNpgsql.NpgsqlConnection,string,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodePackageLatestIdAsync(thisNpgsql.NpgsqlConnection,string,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The id, or null when no enabled row matches, when the input is blank, when the table is missing, or without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodePackageManifestAsync(thisNpgsql.NpgsqlConnection,string,System.Guid,int,System.Threading.CancellationToken)'></a>

## Query\.NodePackageManifestAsync\(this NpgsqlConnection, string, Guid, int, CancellationToken\) Method

Gets the signed manifest of a package a machine holds a lease for \(04 §4\): the bytes exactly as they were received \(D6 \- the jsonb copy is re\-serialised and never signed over\) and the signature over them\.

The gate is the one of the package download: only a package referenced by a job this machine holds a live lease on answers.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.Classes.NodeSignedManifestResult?> NodePackageManifestAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, string? sha256, System.Guid nodeId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodePackageManifestAsync(thisNpgsql.NpgsqlConnection,string,System.Guid,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, or null\.

<a name='DiGi.Node.PostgreSQL.Query.NodePackageManifestAsync(thisNpgsql.NpgsqlConnection,string,System.Guid,int,System.Threading.CancellationToken).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 of the package ZIP, lowercase hexadecimal\.

<a name='DiGi.Node.PostgreSQL.Query.NodePackageManifestAsync(thisNpgsql.NpgsqlConnection,string,System.Guid,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine that asks\.

<a name='DiGi.Node.PostgreSQL.Query.NodePackageManifestAsync(thisNpgsql.NpgsqlConnection,string,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodePackageManifestAsync(thisNpgsql.NpgsqlConnection,string,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodeSignedManifestResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodesignedmanifestresult 'DiGi\.Node\.Classes\.NodeSignedManifestResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The manifest and its signature, or null without a live lease, without manifest bytes, when the table is missing, or without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodePackagesAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken)'></a>

## Query\.NodePackagesAsync\(this NpgsqlConnection, int, int, CancellationToken\) Method

Gets the packages an account may run: the rows of the package table that are not disabled and are either system packages or owned by the account\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.NodePackage>?> NodePackagesAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodePackagesAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodePackagesAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the account whose own packages are included next to the system packages\.

<a name='DiGi.Node.PostgreSQL.Query.NodePackagesAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodePackagesAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodePackage](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepackage 'DiGi\.Node\.Classes\.NodePackage')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The packages ordered by name, then created\_at descending, then id, or an empty list when the table is missing, or null without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodePackagesNewestAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_string_,int,int,System.Threading.CancellationToken)'></a>

## Query\.NodePackagesNewestAsync\(this NpgsqlConnection, IEnumerable\<string\>, int, int, CancellationToken\) Method

Reads the newest enabled version of each named script, the system ones and the account's own apart: the two may share a name\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.Dictionary<(string Name,DiGi.Node.Enums.PackageTrust Trust),DiGi.Node.Classes.NodePackage>?> NodePackagesNewestAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Collections.Generic.IEnumerable<string>? names, int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodePackagesNewestAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_string_,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodePackagesNewestAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_string_,int,int,System.Threading.CancellationToken).names'></a>

`names` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The names of the scripts\.

<a name='DiGi.Node.PostgreSQL.Query.NodePackagesNewestAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_string_,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Query.NodePackagesNewestAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_string_,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodePackagesNewestAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_string_,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[DiGi\.Node\.Enums\.PackageTrust](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.packagetrust 'DiGi\.Node\.Enums\.PackageTrust')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[DiGi\.Node\.Classes\.NodePackage](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepackage 'DiGi\.Node\.Classes\.NodePackage')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The versions by name and trust; a script with no enabled version is missing; null without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodePairingByDeviceCodeAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken)'></a>

## Query\.NodePairingByDeviceCodeAsync\(this NpgsqlConnection, string, int, CancellationToken\) Method

Gets the pairing request with the given device code from `SELECT * FROM node.pairing`: the SHA\-256 \(hexadecimal\) of the secret device code identifies it\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.Classes.NodePairing?> NodePairingByDeviceCodeAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, string? deviceCodeHash, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodePairingByDeviceCodeAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, or null\.

<a name='DiGi.Node.PostgreSQL.Query.NodePairingByDeviceCodeAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).deviceCodeHash'></a>

`deviceCodeHash` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 \(hexadecimal\) of the secret device code; the identifier of the pairing row\.

<a name='DiGi.Node.PostgreSQL.Query.NodePairingByDeviceCodeAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodePairingByDeviceCodeAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodePairing](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepairing 'DiGi\.Node\.Classes\.NodePairing')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The pairing request, or null when there is none, when the code is blank, when the table is missing, or without a connection; a caller that cannot read it gives out nothing\.

<a name='DiGi.Node.PostgreSQL.Query.NodePairingByUserCodeAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken)'></a>

## Query\.NodePairingByUserCodeAsync\(this NpgsqlConnection, string, int, CancellationToken\) Method

Gets the pairing request with the given user code from `SELECT * FROM node.pairing`: the eight characters the user typed identify it\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.Classes.NodePairing?> NodePairingByUserCodeAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, string? userCode, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodePairingByUserCodeAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, or null\.

<a name='DiGi.Node.PostgreSQL.Query.NodePairingByUserCodeAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).userCode'></a>

`userCode` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The eight characters shown in the tray and typed by the user\.

<a name='DiGi.Node.PostgreSQL.Query.NodePairingByUserCodeAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodePairingByUserCodeAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodePairing](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepairing 'DiGi\.Node\.Classes\.NodePairing')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The pairing request, or null when there is none, when the code is blank, when the table is missing, or without a connection; a caller that cannot read it gives out nothing\.

<a name='DiGi.Node.PostgreSQL.Query.NodePendingMailEventsAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken)'></a>

## Query\.NodePendingMailEventsAsync\(this NpgsqlConnection, int, int, CancellationToken\) Method

Reads the events of the last 24 hours that no mail sender has taken yet and that may be mailed \(severity Notice and above\), per account, oldest first \(17 §7\.2\)\. Older ones are never mailed, and neither is a decision that was answered first\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<(DiGi.Node.Classes.NodeUser NodeUser,System.Collections.Generic.List<DiGi.Node.Classes.NodeEvent> NodeEvents)>?> NodePendingMailEventsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, int limit=1000, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodePendingMailEventsAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodePendingMailEventsAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).limit'></a>

`limit` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The most events read\.

<a name='DiGi.Node.PostgreSQL.Query.NodePendingMailEventsAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodePendingMailEventsAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeEvent](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeevent 'DiGi\.Node\.Classes\.NodeEvent')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The accounts with their events, or null without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeRunMeasuresAsync(thisNpgsql.NpgsqlConnection,int,string,string,int,System.Threading.CancellationToken)'></a>

## Query\.NodeRunMeasuresAsync\(this NpgsqlConnection, int, string, string, int, CancellationToken\) Method

Reads what the account's own finished jobs of a package and version measured, the newest first, at most 200 \(25 §3\.2\)\. Another account's jobs are never read\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.NodeRunMeasure>?> NodeRunMeasuresAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, int userId, string? name, string? version, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeRunMeasuresAsync(thisNpgsql.NpgsqlConnection,int,string,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeRunMeasuresAsync(thisNpgsql.NpgsqlConnection,int,string,string,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Query.NodeRunMeasuresAsync(thisNpgsql.NpgsqlConnection,int,string,string,int,System.Threading.CancellationToken).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the package\.

<a name='DiGi.Node.PostgreSQL.Query.NodeRunMeasuresAsync(thisNpgsql.NpgsqlConnection,int,string,string,int,System.Threading.CancellationToken).version'></a>

`version` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version of the package\.

<a name='DiGi.Node.PostgreSQL.Query.NodeRunMeasuresAsync(thisNpgsql.NpgsqlConnection,int,string,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeRunMeasuresAsync(thisNpgsql.NpgsqlConnection,int,string,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeRunMeasure](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.noderunmeasure 'DiGi\.Node\.Classes\.NodeRunMeasure')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The measures, or null without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeRunPermissionActionAsync(thisNpgsql.NpgsqlConnection,int,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,int,System.Threading.CancellationToken)'></a>

## Query\.NodeRunPermissionActionAsync\(this NpgsqlConnection, int, NodeJobTarget, Nullable\<Guid\>, int, CancellationToken\) Method

Says which action a run with this target is: on own machines, or on shared ones\. "Any machine I can use" is always the
shared action \(19 §4\)\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.Enums.NodePermissionAction> NodeRunPermissionActionAsync(this Npgsql.NpgsqlConnection npgsqlConnection, int userId, DiGi.Node.Enums.NodeJobTarget nodeJobTarget, System.Nullable<System.Guid> nodeId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeRunPermissionActionAsync(thisNpgsql.NpgsqlConnection,int,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeRunPermissionActionAsync(thisNpgsql.NpgsqlConnection,int,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Query.NodeRunPermissionActionAsync(thisNpgsql.NpgsqlConnection,int,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).nodeJobTarget'></a>

`nodeJobTarget` [DiGi\.Node\.Enums\.NodeJobTarget](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobtarget 'DiGi\.Node\.Enums\.NodeJobTarget')

The target\.

<a name='DiGi.Node.PostgreSQL.Query.NodeRunPermissionActionAsync(thisNpgsql.NpgsqlConnection,int,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The machine, with the target Node\.

<a name='DiGi.Node.PostgreSQL.Query.NodeRunPermissionActionAsync(thisNpgsql.NpgsqlConnection,int,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeRunPermissionActionAsync(thisNpgsql.NpgsqlConnection,int,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Enums\.NodePermissionAction](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodepermissionaction 'DiGi\.Node\.Enums\.NodePermissionAction')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The action\.

<a name='DiGi.Node.PostgreSQL.Query.NodeRunSetupResultsAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_System.Guid_,int,System.Threading.CancellationToken)'></a>

## Query\.NodeRunSetupResultsAsync\(this NpgsqlConnection, int, Nullable\<Guid\>, int, CancellationToken\) Method

Reads the saved setups of an account with their last run\. What differs and the version a run would take are not read here: they come from the scripts, the machines and the files as they are now\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.NodeRunSetupResult>?> NodeRunSetupResultsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, int userId, System.Nullable<System.Guid> id=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeRunSetupResultsAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeRunSetupResultsAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Query.NodeRunSetupResultsAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).id'></a>

`id` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

One setup, or null for all of them\.

<a name='DiGi.Node.PostgreSQL.Query.NodeRunSetupResultsAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeRunSetupResultsAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeRunSetupResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.noderunsetupresult 'DiGi\.Node\.Classes\.NodeRunSetupResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The setups ordered by name; empty when there are none or the table does not exist yet; null without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodesAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken)'></a>

## Query\.NodesAsync\(this NpgsqlConnection, int, int, CancellationToken\) Method

Gets the machines an account may use, that is the nodes whose access grant for the account is accepted and not revoked\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.Node>?> NodesAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodesAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, or null\.

<a name='DiGi.Node.PostgreSQL.Query.NodesAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the account whose usable machines are asked for\.

<a name='DiGi.Node.PostgreSQL.Query.NodesAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodesAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.Node](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.node 'DiGi\.Node\.Classes\.Node')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The usable machines ordered by creation and identifier, an empty list when there is none or the table is missing, or null without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeServerStepSourceResultsAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken)'></a>

## Query\.NodeServerStepSourceResultsAsync\(this NpgsqlConnection, Guid, IEnumerable\<string\>, int, CancellationToken\) Method

Reads which job of a workflow produced each of the given artifacts, and which machine computed it\. A result taken from an earlier run keeps the machine of that run\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.PostgreSQL.Classes.NodeServerStepSourceResult>?> NodeServerStepSourceResultsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid workflowId, System.Collections.Generic.IEnumerable<string>? sha256s, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeServerStepSourceResultsAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeServerStepSourceResultsAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.PostgreSQL.Query.NodeServerStepSourceResultsAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken).sha256s'></a>

`sha256s` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The artifacts\.

<a name='DiGi.Node.PostgreSQL.Query.NodeServerStepSourceResultsAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeServerStepSourceResultsAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeServerStepSourceResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeServerStepSourceResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeServerStepSourceResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
One entry for each artifact a finished job of the workflow produced, or null when they could not be read\.

<a name='DiGi.Node.PostgreSQL.Query.NodeSessionAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken)'></a>

## Query\.NodeSessionAsync\(this NpgsqlConnection, string, int, CancellationToken\) Method

Gets the machine of a live session and the hash of the public key that signed it\.

Deny by default: a session that has expired and a machine that is revoked both resolve to nothing, so the caller answers 401.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeSessionLookupResult?> NodeSessionAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, string? tokenHash, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeSessionAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, or null\.

<a name='DiGi.Node.PostgreSQL.Query.NodeSessionAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).tokenHash'></a>

`tokenHash` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The hash of the session token the request carries\.

<a name='DiGi.Node.PostgreSQL.Query.NodeSessionAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeSessionAsync(thisNpgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeSessionLookupResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeSessionLookupResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeSessionLookupResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The machine and the key hash, or null when the session is unknown or expired, the machine is revoked, the table is missing, or without a connection; a caller then refuses the request\.

<a name='DiGi.Node.PostgreSQL.Query.NodeSettingResultsAsync(thisNpgsql.NpgsqlConnection,System.Nullable_int_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken)'></a>

## Query\.NodeSettingResultsAsync\(this NpgsqlConnection, Nullable\<int\>, Nullable\<TimeSpan\>, int, CancellationToken\) Method

Gets every setting as it counts now, for an account or for everybody\.

Without a stored value a setting has its default. Where the values of two levels break a pair of settings that depend on each other, the stricter value counts for both (24 §7 rule 3). A stored value outside its range is logged as an error.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.NodeSettingResult>?> NodeSettingResultsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Nullable<int> userId, System.Nullable<System.TimeSpan> ahead=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeSettingResultsAsync(thisNpgsql.NpgsqlConnection,System.Nullable_int_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeSettingResultsAsync(thisNpgsql.NpgsqlConnection,System.Nullable_int_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The account, or null for the values for everybody\.

<a name='DiGi.Node.PostgreSQL.Query.NodeSettingResultsAsync(thisNpgsql.NpgsqlConnection,System.Nullable_int_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken).ahead'></a>

`ahead` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

How far ahead to look, so that a change that still waits counts, or null for the values in effect now\.

<a name='DiGi.Node.PostgreSQL.Query.NodeSettingResultsAsync(thisNpgsql.NpgsqlConnection,System.Nullable_int_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeSettingResultsAsync(thisNpgsql.NpgsqlConnection,System.Nullable_int_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeSettingResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodesettingresult 'DiGi\.Node\.Classes\.NodeSettingResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The settings, or null when the stored values could not be read; a caller then deletes nothing and adds nothing\.

<a name='DiGi.Node.PostgreSQL.Query.NodeSettingUsagesAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken)'></a>

## Query\.NodeSettingUsagesAsync\(this NpgsqlConnection, int, int, CancellationToken\) Method

Gets what an account uses of the limits that are counted in the database, so nobody meets a limit by surprise \(24 §3\): the machines it owns, its queued and running jobs, and the jobs it created in the last hour\.

The counts are those the limits are checked against when a machine is paired and a job is created.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.NodeSettingUsage>?> NodeSettingUsagesAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeSettingUsagesAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeSettingUsagesAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Query.NodeSettingUsagesAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeSettingUsagesAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeSettingUsage](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodesettingusage 'DiGi\.Node\.Classes\.NodeSettingUsage')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
One usage per counted limit, keyed by the key of the setting that limits it, or null without a connection or when the counts could not be read\.

<a name='DiGi.Node.PostgreSQL.Query.NodeSystemPackagesAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken)'></a>

## Query\.NodeSystemPackagesAsync\(this NpgsqlConnection, IEnumerable\<string\>, int, CancellationToken\) Method

Reads system packages, the disabled ones too\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.NodePackage>?> NodeSystemPackagesAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Collections.Generic.IEnumerable<string>? keys, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeSystemPackagesAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeSystemPackagesAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken).keys'></a>

`keys` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The packages, each by its SHA\-256 or as name@version\.

<a name='DiGi.Node.PostgreSQL.Query.NodeSystemPackagesAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeSystemPackagesAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodePackage](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepackage 'DiGi\.Node\.Classes\.NodePackage')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The packages found, or null without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeUserEventsAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_long_,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_DiGi.Node.Enums.NodeEventCategory_,bool,string,int,System.Threading.CancellationToken)'></a>

## Query\.NodeUserEventsAsync\(this NpgsqlConnection, int, Nullable\<long\>, int, Nullable\<Guid\>, Nullable\<Guid\>, Nullable\<NodeEventCategory\>, bool, string, int, CancellationToken\) Method

Gets the activity feed of one account \(17 §7\.3\): its own events, newest first, those newer than a cursor or older than one, narrowed by machine, job and category\.

The cursor is the serial of an event, the microseconds since the epoch of its time, the same number the heartbeat answers as `eventSerial`. The feed is the account's own rows, so another account's events never appear whatever the filters say.

Older events are paged with [before](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Query.NodeUserEventsAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_long_,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_DiGi.Node.Enums.NodeEventCategory_,bool,string,int,System.Threading.CancellationToken).before 'DiGi\.Node\.PostgreSQL\.Query\.NodeUserEventsAsync\(this Npgsql\.NpgsqlConnection, int, System\.Nullable\<long\>, int, System\.Nullable\<System\.Guid\>, System\.Nullable\<System\.Guid\>, System\.Nullable\<DiGi\.Node\.Enums\.NodeEventCategory\>, bool, string, int, System\.Threading\.CancellationToken\)\.before'): the `OlderCursor` of a page lists the events that follow its last one, newest first, with the same filters.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.Classes.NodeEventsResult?> NodeUserEventsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, int userId, System.Nullable<long> after=null, int take=50, System.Nullable<System.Guid> nodeId=null, System.Nullable<System.Guid> jobId=null, System.Nullable<DiGi.Node.Enums.NodeEventCategory> nodeEventCategory=null, bool excludeSecurity=false, string? before=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeUserEventsAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_long_,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_DiGi.Node.Enums.NodeEventCategory_,bool,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, or null\.

<a name='DiGi.Node.PostgreSQL.Query.NodeUserEventsAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_long_,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_DiGi.Node.Enums.NodeEventCategory_,bool,string,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the account that is told\.

<a name='DiGi.Node.PostgreSQL.Query.NodeUserEventsAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_long_,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_DiGi.Node.Enums.NodeEventCategory_,bool,string,int,System.Threading.CancellationToken).after'></a>

`after` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The serial after which events are read, or null for the newest ones\.

<a name='DiGi.Node.PostgreSQL.Query.NodeUserEventsAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_long_,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_DiGi.Node.Enums.NodeEventCategory_,bool,string,int,System.Threading.CancellationToken).take'></a>

`take` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

How many events at most, between 1 and the limit of [DiGi\.Node\.Constants\.Limit\.MaxTake](https://learn.microsoft.com/en-us/dotnet/api/digi.node.constants.limit.maxtake 'DiGi\.Node\.Constants\.Limit\.MaxTake')\.

<a name='DiGi.Node.PostgreSQL.Query.NodeUserEventsAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_long_,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_DiGi.Node.Enums.NodeEventCategory_,bool,string,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The machine the events are about, or null for every one\.

<a name='DiGi.Node.PostgreSQL.Query.NodeUserEventsAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_long_,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_DiGi.Node.Enums.NodeEventCategory_,bool,string,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The job the events are about, or null for every one\.

<a name='DiGi.Node.PostgreSQL.Query.NodeUserEventsAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_long_,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_DiGi.Node.Enums.NodeEventCategory_,bool,string,int,System.Threading.CancellationToken).nodeEventCategory'></a>

`nodeEventCategory` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[DiGi\.Node\.Enums\.NodeEventCategory](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventcategory 'DiGi\.Node\.Enums\.NodeEventCategory')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The category of the events, or null for every one\.

<a name='DiGi.Node.PostgreSQL.Query.NodeUserEventsAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_long_,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_DiGi.Node.Enums.NodeEventCategory_,bool,string,int,System.Threading.CancellationToken).excludeSecurity'></a>

`excludeSecurity` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True to leave out the events of severity Security, which a personal access token never gets \(04 §6\.1, D115\)\.

<a name='DiGi.Node.PostgreSQL.Query.NodeUserEventsAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_long_,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_DiGi.Node.Enums.NodeEventCategory_,bool,string,int,System.Threading.CancellationToken).before'></a>

`before` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The `OlderCursor` of a page, to read the events that are older than it, or null for no upper end\. A text that is no cursor reads nothing\.

<a name='DiGi.Node.PostgreSQL.Query.NodeUserEventsAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_long_,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_DiGi.Node.Enums.NodeEventCategory_,bool,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeUserEventsAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_long_,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_DiGi.Node.Enums.NodeEventCategory_,bool,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodeEventsResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeeventsresult 'DiGi\.Node\.Classes\.NodeEventsResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The events with the cursor to continue from: the serial of the newest event read, or the given serial, or 0, when there was none; with them the cursor of the older events, or null when there are none\. An empty result when the table is missing; null without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeUserMachineResultsAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken)'></a>

## Query\.NodeUserMachineResultsAsync\(this NpgsqlConnection, int, Nullable\<DateTimeOffset\>, int, CancellationToken\) Method

Reads the machines an account has an accepted grant on, with that grant, the queued jobs that name each, the jobs each holds and what the running ones reserve of its budget\.

A removed machine and an ended grant are not listed. The members of a shared machine get it too: what they may see of it is decided by the caller (15 §7).

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult>?> NodeUserMachineResultsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, int userId, System.Nullable<System.DateTimeOffset> graceEndsAt=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeUserMachineResultsAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeUserMachineResultsAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Query.NodeUserMachineResultsAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).graceEndsAt'></a>

`graceEndsAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The end of the startup grace, for the derived status of the held jobs\.

<a name='DiGi.Node.PostgreSQL.Query.NodeUserMachineResultsAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeUserMachineResultsAsync(thisNpgsql.NpgsqlConnection,int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeUserMachineResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeUserMachineResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The machines, oldest first; empty when there are none; null without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWaitingJobResultsAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken)'></a>

## Query\.NodeWaitingJobResultsAsync\(this NpgsqlConnection, int, int, CancellationToken\) Method

Reads the single queued jobs that have waited at least two minutes and were not told "cannot start" within the last hour \(17 §7\.2\), oldest first\. The caller applies the creator's own delay and decides whether a machine could start each\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.PostgreSQL.Classes.NodeWaitingJobResult>?> NodeWaitingJobResultsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, int limit=1000, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeWaitingJobResultsAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWaitingJobResultsAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).limit'></a>

`limit` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The most jobs read\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWaitingJobResultsAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWaitingJobResultsAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeWaitingJobResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeWaitingJobResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeWaitingJobResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The jobs, or null without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWaitingWorkflowResultsAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Query\.NodeWaitingWorkflowResultsAsync\(this NpgsqlConnection, int, CancellationToken\) Method

Reads the running workflows that have jobs left of which none is on a machine now \(17 §3\.5\)\. The caller decides whether a machine could start one\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.PostgreSQL.Classes.NodeWaitingWorkflowResult>?> NodeWaitingWorkflowResultsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeWaitingWorkflowResultsAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWaitingWorkflowResultsAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWaitingWorkflowResultsAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeWaitingWorkflowResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeWaitingWorkflowResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeWaitingWorkflowResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The workflows, or null without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowDetailsResultAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken)'></a>

## Query\.NodeWorkflowDetailsResultAsync\(this NpgsqlConnection, Guid, int, int, CancellationToken\) Method

Reads one workflow of an account with its steps, the elements that failed and, once it ended, its result\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.Classes.NodeWorkflowDetailsResult?> NodeWorkflowDetailsResultAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid workflowId, int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowDetailsResultAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowDetailsResultAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowDetailsResultAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\. A workflow of another account looks like no workflow\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowDetailsResultAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowDetailsResultAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodeWorkflowDetailsResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeworkflowdetailsresult 'DiGi\.Node\.Classes\.NodeWorkflowDetailsResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The workflow, or null when there is none\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowElementCount(thisDiGi.Node.Classes.NodeWorkflowStep,string,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.PostgreSQL.Classes.NodeArtifactItem_)'></a>

## Query\.NodeWorkflowElementCount\(this NodeWorkflowStep, string, IReadOnlyDictionary\<string,NodeArtifactItem\>\) Method

Gets how many elements a step runs over, as far as the parameters of the workflow tell it: one without a map, and the elements of the given artifacts for a map over a parameter\.

```csharp
public static System.Nullable<long> NodeWorkflowElementCount(this DiGi.Node.Classes.NodeWorkflowStep? nodeWorkflowStep, string? parametersJson, System.Collections.Generic.IReadOnlyDictionary<string,DiGi.Node.PostgreSQL.Classes.NodeArtifactItem>? nodeArtifactItems);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowElementCount(thisDiGi.Node.Classes.NodeWorkflowStep,string,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.PostgreSQL.Classes.NodeArtifactItem_).nodeWorkflowStep'></a>

`nodeWorkflowStep` [DiGi\.Node\.Classes\.NodeWorkflowStep](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeworkflowstep 'DiGi\.Node\.Classes\.NodeWorkflowStep')

The step\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowElementCount(thisDiGi.Node.Classes.NodeWorkflowStep,string,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.PostgreSQL.Classes.NodeArtifactItem_).parametersJson'></a>

`parametersJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The values of the parameters of the workflow\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowElementCount(thisDiGi.Node.Classes.NodeWorkflowStep,string,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.PostgreSQL.Classes.NodeArtifactItem_).nodeArtifactItems'></a>

`nodeArtifactItems` [System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[NodeArtifactItem](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeArtifactItem 'DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactItem')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

The artifacts the parameters name, by their ids\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The number, or null when only an earlier step decides it\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowIdByRequestIdAsync(thisNpgsql.NpgsqlConnection,int,System.Guid,string,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,bool,int,System.Threading.CancellationToken)'></a>

## Query\.NodeWorkflowIdByRequestIdAsync\(this NpgsqlConnection, int, Guid, string, string, string, NodeJobTarget, Nullable\<Guid\>, bool, int, CancellationToken\) Method

Looks for the workflow an earlier request with the same id made\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeWorkflowInsertResult?> NodeWorkflowIdByRequestIdAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, int userId, System.Guid requestId, string? name, string? version, string? parametersJson, DiGi.Node.Enums.NodeJobTarget nodeJobTarget, System.Nullable<System.Guid> nodeId, bool isTrial=false, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowIdByRequestIdAsync(thisNpgsql.NpgsqlConnection,int,System.Guid,string,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,bool,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowIdByRequestIdAsync(thisNpgsql.NpgsqlConnection,int,System.Guid,string,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,bool,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowIdByRequestIdAsync(thisNpgsql.NpgsqlConnection,int,System.Guid,string,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,bool,int,System.Threading.CancellationToken).requestId'></a>

`requestId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the request\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowIdByRequestIdAsync(thisNpgsql.NpgsqlConnection,int,System.Guid,string,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,bool,int,System.Threading.CancellationToken).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the workflow asked for\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowIdByRequestIdAsync(thisNpgsql.NpgsqlConnection,int,System.Guid,string,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,bool,int,System.Threading.CancellationToken).version'></a>

`version` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version of the workflow asked for\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowIdByRequestIdAsync(thisNpgsql.NpgsqlConnection,int,System.Guid,string,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,bool,int,System.Threading.CancellationToken).parametersJson'></a>

`parametersJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The values of the parameters\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowIdByRequestIdAsync(thisNpgsql.NpgsqlConnection,int,System.Guid,string,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,bool,int,System.Threading.CancellationToken).nodeJobTarget'></a>

`nodeJobTarget` [DiGi\.Node\.Enums\.NodeJobTarget](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobtarget 'DiGi\.Node\.Enums\.NodeJobTarget')

Which machines may run its jobs\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowIdByRequestIdAsync(thisNpgsql.NpgsqlConnection,int,System.Guid,string,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,bool,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The machine, when the target is one machine\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowIdByRequestIdAsync(thisNpgsql.NpgsqlConnection,int,System.Guid,string,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,bool,int,System.Threading.CancellationToken).isTrial'></a>

`isTrial` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True when a trial run was asked for\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowIdByRequestIdAsync(thisNpgsql.NpgsqlConnection,int,System.Guid,string,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,bool,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowIdByRequestIdAsync(thisNpgsql.NpgsqlConnection,int,System.Guid,string,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,bool,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeWorkflowInsertResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeWorkflowInsertResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeWorkflowInsertResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
Repeated with the workflow when the request asked for the same; Conflict when it asked for something else; or null when there was none\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowInputErrors(thisDiGi.Node.Classes.NodeWorkflow,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.Classes.PackageManifest_,string,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.PostgreSQL.Classes.NodeArtifactItem_)'></a>

## Query\.NodeWorkflowInputErrors\(this NodeWorkflow, IReadOnlyDictionary\<string,PackageManifest\>, string, IReadOnlyDictionary\<string,NodeArtifactItem\>\) Method

Checks the values a workflow is started with against its steps: the artifacts a parameter names against the inputs they go to, and the parameters of each step against the schema of its package\.

The definition itself is checked by `NodeWorkflowErrors`, which cannot know the values.

```csharp
public static System.Collections.Generic.List<string> NodeWorkflowInputErrors(this DiGi.Node.Classes.NodeWorkflow? nodeWorkflow, System.Collections.Generic.IReadOnlyDictionary<string,DiGi.Node.Classes.PackageManifest>? packageManifests, string? parametersJson, System.Collections.Generic.IReadOnlyDictionary<string,DiGi.Node.PostgreSQL.Classes.NodeArtifactItem>? nodeArtifactItems);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowInputErrors(thisDiGi.Node.Classes.NodeWorkflow,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.Classes.PackageManifest_,string,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.PostgreSQL.Classes.NodeArtifactItem_).nodeWorkflow'></a>

`nodeWorkflow` [DiGi\.Node\.Classes\.NodeWorkflow](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeworkflow 'DiGi\.Node\.Classes\.NodeWorkflow')

The definition, already found valid\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowInputErrors(thisDiGi.Node.Classes.NodeWorkflow,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.Classes.PackageManifest_,string,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.PostgreSQL.Classes.NodeArtifactItem_).packageManifests'></a>

`packageManifests` [System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

The manifest of each step, by the id of the step\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowInputErrors(thisDiGi.Node.Classes.NodeWorkflow,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.Classes.PackageManifest_,string,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.PostgreSQL.Classes.NodeArtifactItem_).parametersJson'></a>

`parametersJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The values of the parameters\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowInputErrors(thisDiGi.Node.Classes.NodeWorkflow,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.Classes.PackageManifest_,string,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.PostgreSQL.Classes.NodeArtifactItem_).nodeArtifactItems'></a>

`nodeArtifactItems` [System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[NodeArtifactItem](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeArtifactItem 'DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactItem')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

The artifacts the parameters name, by their ids\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The problems, each a sentence for the user, or an empty list\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowJobCount(thisDiGi.Node.Classes.NodeWorkflowStep,long)'></a>

## Query\.NodeWorkflowJobCount\(this NodeWorkflowStep, long\) Method

Gets how many jobs a step makes for a number of elements: one for each batch\.

```csharp
public static long NodeWorkflowJobCount(this DiGi.Node.Classes.NodeWorkflowStep? nodeWorkflowStep, long elementCount);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowJobCount(thisDiGi.Node.Classes.NodeWorkflowStep,long).nodeWorkflowStep'></a>

`nodeWorkflowStep` [DiGi\.Node\.Classes\.NodeWorkflowStep](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeworkflowstep 'DiGi\.Node\.Classes\.NodeWorkflowStep')

The step\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowJobCount(thisDiGi.Node.Classes.NodeWorkflowStep,long).elementCount'></a>

`elementCount` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The number of elements\.

#### Returns
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')  
The number of jobs\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowOutputResultsAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Collections.Generic.IEnumerable_string_,System.Nullable_int_,int,System.Threading.CancellationToken)'></a>

## Query\.NodeWorkflowOutputResultsAsync\(this NpgsqlConnection, Guid, IEnumerable\<string\>, Nullable\<int\>, int, CancellationToken\) Method

Reads the outputs of the succeeded jobs of some steps: for each step in the order of the elements, and for each output in the order the machine uploaded it\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.NodeWorkflowOutputResult>?> NodeWorkflowOutputResultsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid workflowId, System.Collections.Generic.IEnumerable<string>? stepIds, System.Nullable<int> count=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowOutputResultsAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Collections.Generic.IEnumerable_string_,System.Nullable_int_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowOutputResultsAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Collections.Generic.IEnumerable_string_,System.Nullable_int_,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowOutputResultsAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Collections.Generic.IEnumerable_string_,System.Nullable_int_,int,System.Threading.CancellationToken).stepIds'></a>

`stepIds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The steps\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowOutputResultsAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Collections.Generic.IEnumerable_string_,System.Nullable_int_,int,System.Threading.CancellationToken).count'></a>

`count` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The largest number to read, or null for all\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowOutputResultsAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Collections.Generic.IEnumerable_string_,System.Nullable_int_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowOutputResultsAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Collections.Generic.IEnumerable_string_,System.Nullable_int_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeWorkflowOutputResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeworkflowoutputresult 'DiGi\.Node\.Classes\.NodeWorkflowOutputResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The outputs, or null without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowOwnerUserIdAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken)'></a>

## Query\.NodeWorkflowOwnerUserIdAsync\(this NpgsqlConnection, Guid, int, CancellationToken\) Method

Gets the account a workflow belongs to\.

```csharp
public static System.Threading.Tasks.Task<System.Nullable<int>> NodeWorkflowOwnerUserIdAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid workflowId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowOwnerUserIdAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowOwnerUserIdAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowOwnerUserIdAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowOwnerUserIdAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The id of the account, or null when there is no such workflow\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowPackageManifestsAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken)'></a>

## Query\.NodeWorkflowPackageManifestsAsync\(this NpgsqlConnection, Guid, int, CancellationToken\) Method

Reads the manifests of the scripts the steps of a workflow run on machines; the server's own steps have no stored script\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.PackageManifest>> NodeWorkflowPackageManifestsAsync(this Npgsql.NpgsqlConnection npgsqlConnection, System.Guid workflowId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowPackageManifestsAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowPackageManifestsAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowPackageManifestsAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowPackageManifestsAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The manifests\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowReservedBytes(thisDiGi.Node.Classes.NodeWorkflow,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.Classes.PackageManifest_,string,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.PostgreSQL.Classes.NodeArtifactItem_,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.PostgreSQL.Classes.NodeWorkflowStepState_)'></a>

## Query\.NodeWorkflowReservedBytes\(this NodeWorkflow, IReadOnlyDictionary\<string,PackageManifest\>, string, IReadOnlyDictionary\<string,NodeArtifactItem\>, IReadOnlyDictionary\<string,NodeWorkflowStepState\>\) Method

Gets the storage a workflow may still need: the output limit of the package for each job that did not end and for each job a waiting step is known to make \(18 §4\.3\)\.

A step whose number of jobs only an earlier step decides counts nothing here; its storage is reserved when it expands.

```csharp
public static long NodeWorkflowReservedBytes(this DiGi.Node.Classes.NodeWorkflow? nodeWorkflow, System.Collections.Generic.IReadOnlyDictionary<string,DiGi.Node.Classes.PackageManifest>? packageManifests, string? parametersJson, System.Collections.Generic.IReadOnlyDictionary<string,DiGi.Node.PostgreSQL.Classes.NodeArtifactItem>? nodeArtifactItems, System.Collections.Generic.IReadOnlyDictionary<string,DiGi.Node.PostgreSQL.Classes.NodeWorkflowStepState>? nodeWorkflowStepStates=null);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowReservedBytes(thisDiGi.Node.Classes.NodeWorkflow,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.Classes.PackageManifest_,string,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.PostgreSQL.Classes.NodeArtifactItem_,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.PostgreSQL.Classes.NodeWorkflowStepState_).nodeWorkflow'></a>

`nodeWorkflow` [DiGi\.Node\.Classes\.NodeWorkflow](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeworkflow 'DiGi\.Node\.Classes\.NodeWorkflow')

The definition of the workflow\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowReservedBytes(thisDiGi.Node.Classes.NodeWorkflow,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.Classes.PackageManifest_,string,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.PostgreSQL.Classes.NodeArtifactItem_,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.PostgreSQL.Classes.NodeWorkflowStepState_).packageManifests'></a>

`packageManifests` [System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

The manifest of each step, by the id of the step\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowReservedBytes(thisDiGi.Node.Classes.NodeWorkflow,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.Classes.PackageManifest_,string,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.PostgreSQL.Classes.NodeArtifactItem_,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.PostgreSQL.Classes.NodeWorkflowStepState_).parametersJson'></a>

`parametersJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The values of the parameters\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowReservedBytes(thisDiGi.Node.Classes.NodeWorkflow,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.Classes.PackageManifest_,string,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.PostgreSQL.Classes.NodeArtifactItem_,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.PostgreSQL.Classes.NodeWorkflowStepState_).nodeArtifactItems'></a>

`nodeArtifactItems` [System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[NodeArtifactItem](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeArtifactItem 'DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactItem')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

The artifacts the parameters name, by their ids\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowReservedBytes(thisDiGi.Node.Classes.NodeWorkflow,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.Classes.PackageManifest_,string,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.PostgreSQL.Classes.NodeArtifactItem_,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.PostgreSQL.Classes.NodeWorkflowStepState_).nodeWorkflowStepStates'></a>

`nodeWorkflowStepStates` [System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[NodeWorkflowStepState](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeWorkflowStepState 'DiGi\.Node\.PostgreSQL\.Classes\.NodeWorkflowStepState')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

The stored steps, or null before the workflow is stored\.

#### Returns
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')  
The storage in bytes\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowResultsAsync(thisNpgsql.NpgsqlConnection,int,int,System.Nullable_DiGi.Node.Enums.NodeWorkflowStatus_,System.Nullable_System.Guid_,int,System.Threading.CancellationToken)'></a>

## Query\.NodeWorkflowResultsAsync\(this NpgsqlConnection, int, int, Nullable\<NodeWorkflowStatus\>, Nullable\<Guid\>, int, CancellationToken\) Method

Reads workflows of an account, the newest first\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.NodeWorkflowResult>?> NodeWorkflowResultsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, int userId, int count, System.Nullable<DiGi.Node.Enums.NodeWorkflowStatus> nodeWorkflowStatus=null, System.Nullable<System.Guid> workflowId=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowResultsAsync(thisNpgsql.NpgsqlConnection,int,int,System.Nullable_DiGi.Node.Enums.NodeWorkflowStatus_,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowResultsAsync(thisNpgsql.NpgsqlConnection,int,int,System.Nullable_DiGi.Node.Enums.NodeWorkflowStatus_,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowResultsAsync(thisNpgsql.NpgsqlConnection,int,int,System.Nullable_DiGi.Node.Enums.NodeWorkflowStatus_,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).count'></a>

`count` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The largest number to read\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowResultsAsync(thisNpgsql.NpgsqlConnection,int,int,System.Nullable_DiGi.Node.Enums.NodeWorkflowStatus_,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).nodeWorkflowStatus'></a>

`nodeWorkflowStatus` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[DiGi\.Node\.Enums\.NodeWorkflowStatus](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeworkflowstatus 'DiGi\.Node\.Enums\.NodeWorkflowStatus')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The status to read, or null for all\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowResultsAsync(thisNpgsql.NpgsqlConnection,int,int,System.Nullable_DiGi.Node.Enums.NodeWorkflowStatus_,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The only workflow to read, or null for all\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowResultsAsync(thisNpgsql.NpgsqlConnection,int,int,System.Nullable_DiGi.Node.Enums.NodeWorkflowStatus_,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowResultsAsync(thisNpgsql.NpgsqlConnection,int,int,System.Nullable_DiGi.Node.Enums.NodeWorkflowStatus_,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeWorkflowResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeworkflowresult 'DiGi\.Node\.Classes\.NodeWorkflowResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The workflows, or null without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowRunForUpdateAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken)'></a>

## Query\.NodeWorkflowRunForUpdateAsync\(this NpgsqlConnection, Guid, int, CancellationToken\) Method

Reads the row of a workflow and locks it until the transaction ends\. The packages of its steps are not read\.

```csharp
public static System.Threading.Tasks.Task<(DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun? NodeWorkflowRun,DiGi.Node.Enums.NodeWorkflowStatus Status,DiGi.Node.Enums.NodeJobReason Reason,System.TimeSpan Age)> NodeWorkflowRunForUpdateAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid workflowId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowRunForUpdateAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, inside a transaction\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowRunForUpdateAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowRunForUpdateAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowRunForUpdateAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[NodeWorkflowRun](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun 'DiGi\.Node\.PostgreSQL\.Classes\.NodeWorkflowRun')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[DiGi\.Node\.Enums\.NodeWorkflowStatus](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeworkflowstatus 'DiGi\.Node\.Enums\.NodeWorkflowStatus')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[DiGi\.Node\.Enums\.NodeJobReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobreason 'DiGi\.Node\.Enums\.NodeJobReason')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The run, or null when there is none; its status, why it ended and when it was started\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowStepArtifactsAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,int,System.Threading.CancellationToken)'></a>

## Query\.NodeWorkflowStepArtifactsAsync\(this NpgsqlConnection, Guid, string, int, CancellationToken\) Method

Reads the artifacts that the steps of one package made in a workflow, for example everything a server step of the workflow produced\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.HashSet<string>?> NodeWorkflowStepArtifactsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid workflowId, string? packageName, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowStepArtifactsAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowStepArtifactsAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowStepArtifactsAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,int,System.Threading.CancellationToken).packageName'></a>

`packageName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the package of the steps, of any version\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowStepArtifactsAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowStepArtifactsAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.HashSet&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The artifacts, or null when they could not be read\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowStepStatesAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken)'></a>

## Query\.NodeWorkflowStepStatesAsync\(this NpgsqlConnection, Guid, int, CancellationToken\) Method

Reads the steps of a workflow with the counts over their jobs\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.Dictionary<string,DiGi.Node.PostgreSQL.Classes.NodeWorkflowStepState>?> NodeWorkflowStepStatesAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid workflowId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowStepStatesAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowStepStatesAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowStepStatesAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeWorkflowStepStatesAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[NodeWorkflowStepState](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeWorkflowStepState 'DiGi\.Node\.PostgreSQL\.Classes\.NodeWorkflowStepState')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The steps by their ids, or null without a connection\.

<a name='DiGi.Node.PostgreSQL.Query.PostgreSQLText(thisstring,System.Nullable_int_)'></a>

## Query\.PostgreSQLText\(this string, Nullable\<int\>\) Method

Makes a text a machine sent storable in PostgreSQL: the character NUL is dropped, a surrogate without its pair becomes U\+FFFD, and the text is cut to the given length without splitting a surrogate pair\.

PostgreSQL refuses NUL in a text and the encoding refuses half a pair, so a text of a script would otherwise fail the whole change it travels with.

```csharp
public static string? PostgreSQLText(this string? text, System.Nullable<int> maximumLength=null);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.PostgreSQLText(thisstring,System.Nullable_int_).text'></a>

`text` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The text as it was sent, or null\.

<a name='DiGi.Node.PostgreSQL.Query.PostgreSQLText(thisstring,System.Nullable_int_).maximumLength'></a>

`maximumLength` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The largest number of UTF\-16 characters to keep, or null to keep all\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The text that can be stored, or null when there is none\.