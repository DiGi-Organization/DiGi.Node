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

<a name='DiGi.Node.PostgreSQL.Create.NodePostgreSQLConverterManager()'></a>

## Create\.NodePostgreSQLConverterManager\(\) Method

Creates the converter manager from the connection file beside this assembly\.

```csharp
public static DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverterManager? NodePostgreSQLConverterManager();
```

#### Returns
[NodePostgreSQLConverterManager](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverterManager 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverterManager')  
The manager, holding no converter without the file; null when the folder of the assembly is not known\.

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

Records that a machine stopped the worker of a job: the confirmation of a cancel or a hand\-back, or a cancel made at the machine \(04 §5\)\.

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

<a name='DiGi.Node.PostgreSQL.Modify.ClaimNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,DiGi.Node.Interfaces.IUserDirectory,int,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,int,System.Threading.CancellationToken)'></a>

## Modify\.ClaimNodeJobAsync\(this NpgsqlConnection, Guid, string, IUserDirectory, int, NodeStartupGrace, int, CancellationToken\) Method

Gives one waiting job to a machine, in the fairness order of its accounts \(05 §4\)\.

The user directory is asked before the transaction: a job of an account that no longer exists is never claimed, and a machine without an existing owner claims nothing. Inside one transaction the claim takes the lock of the service and the row of the machine, so two claims of one machine cannot book the same threads, and no claim is made while the service is stopped.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeClaimResult> ClaimNodeJobAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid nodeId, string? jobTokenHash, DiGi.Node.Interfaces.IUserDirectory? userDirectory, int minimumWindowsBuild, DiGi.Node.PostgreSQL.Classes.NodeStartupGrace? nodeStartupGrace=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.ClaimNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,DiGi.Node.Interfaces.IUserDirectory,int,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.ClaimNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,DiGi.Node.Interfaces.IUserDirectory,int,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine\.

<a name='DiGi.Node.PostgreSQL.Modify.ClaimNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,DiGi.Node.Interfaces.IUserDirectory,int,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,int,System.Threading.CancellationToken).jobTokenHash'></a>

`jobTokenHash` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 of the job token the machine will use for this claim\.

<a name='DiGi.Node.PostgreSQL.Modify.ClaimNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,DiGi.Node.Interfaces.IUserDirectory,int,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,int,System.Threading.CancellationToken).userDirectory'></a>

`userDirectory` [DiGi\.Node\.Interfaces\.IUserDirectory](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.iuserdirectory 'DiGi\.Node\.Interfaces\.IUserDirectory')

The directory of the accounts\.

<a name='DiGi.Node.PostgreSQL.Modify.ClaimNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,DiGi.Node.Interfaces.IUserDirectory,int,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,int,System.Threading.CancellationToken).minimumWindowsBuild'></a>

`minimumWindowsBuild` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The oldest Windows build that may run jobs\.

<a name='DiGi.Node.PostgreSQL.Modify.ClaimNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,DiGi.Node.Interfaces.IUserDirectory,int,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,int,System.Threading.CancellationToken).nodeStartupGrace'></a>

`nodeStartupGrace` [NodeStartupGrace](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeStartupGrace 'DiGi\.Node\.PostgreSQL\.Classes\.NodeStartupGrace')

The grace after a start of the server, or null for none\.

<a name='DiGi.Node.PostgreSQL.Modify.ClaimNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,DiGi.Node.Interfaces.IUserDirectory,int,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.ClaimNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,DiGi.Node.Interfaces.IUserDirectory,int,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeClaimResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeClaimResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeClaimResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the claim, and the job when one was given\.

<a name='DiGi.Node.PostgreSQL.Modify.CompleteNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,string,string,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken)'></a>

## Modify\.CompleteNodeJobAsync\(this NpgsqlConnection, Guid, Guid, Guid, string, string, NodeJobMeasures, int, CancellationToken\) Method

Stores the result of a job and marks it succeeded \(16 §6\.1\)\.

A result is accepted from any claim of the job while the job is not terminal, and for seven days after it expired, which is marked as finished late. A repeated call of the same claim changes nothing. A canceled or failed job, and one that another claim finished, refuses it; the creator is told once that a result was not used.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeTransitionResult> CompleteNodeJobAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid nodeId, System.Guid jobId, System.Guid claimId, string? resultJson, string? activityJson, DiGi.Node.Classes.NodeJobMeasures? nodeJobMeasures, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.CompleteNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,string,string,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.CompleteNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,string,string,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine that made the claim\.

<a name='DiGi.Node.PostgreSQL.Modify.CompleteNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,string,string,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Modify.CompleteNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,string,string,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).claimId'></a>

`claimId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The claim of the machine\.

<a name='DiGi.Node.PostgreSQL.Modify.CompleteNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,string,string,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).resultJson'></a>

`resultJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The result, JSON of at most 1 MiB\.

<a name='DiGi.Node.PostgreSQL.Modify.CompleteNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,string,string,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).activityJson'></a>

`activityJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

What the job read and wrote through the broker, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.CompleteNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,string,string,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).nodeJobMeasures'></a>

`nodeJobMeasures` [DiGi\.Node\.Classes\.NodeJobMeasures](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobmeasures 'DiGi\.Node\.Classes\.NodeJobMeasures')

What the job used, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.CompleteNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,string,string,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.CompleteNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,string,string,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeTransitionResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeTransitionResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeTransitionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the change, and the job after it\.

<a name='DiGi.Node.PostgreSQL.Modify.DeleteExpiredNodeDataAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Modify\.DeleteExpiredNodeDataAsync\(this NpgsqlConnection, int, CancellationToken\) Method

Deletes what is older than its retention period \(05 §5\)\. Run it once a day\.

Finished jobs go after the `retention.jobDays` of their account, and their creators are told seven days before. Events go after `retention.eventDays`, except unresolved decisions and unread security events. Revoked machines and grants go after 30 days; expired sessions, finished pairings and withdrawn scripts no job uses go at once. When the settings cannot be read, nothing is deleted, and a value outside its range counts as the nearest end of the range.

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

The machine: its id, account, kind of key and name\.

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

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeJobAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeJob,DiGi.Node.Enums.NodeJobCreator,System.Nullable_System.Guid_,System.Nullable_System.Guid_,int,System.Threading.CancellationToken)'></a>

## Modify\.InsertNodeJobAsync\(this NpgsqlConnection, NodeJob, NodeJobCreator, Nullable\<Guid\>, Nullable\<Guid\>, int, CancellationToken\) Method

Creates a queued job and tells its creator\.

A repeated request with the same request id and the same content answers the job made before; the same id with other content is a conflict. The limits `jobs.maxActive` and `jobs.maxPerHour` of the account are counted under a lock of the account. Nothing is created while the service is stopped or the settings cannot be read.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeJobInsertResult> InsertNodeJobAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, DiGi.Node.Classes.NodeJob? nodeJob, DiGi.Node.Enums.NodeJobCreator nodeJobCreator, System.Nullable<System.Guid> preferredNodeId, System.Nullable<System.Guid> accessTokenId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeJobAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeJob,DiGi.Node.Enums.NodeJobCreator,System.Nullable_System.Guid_,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeJobAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeJob,DiGi.Node.Enums.NodeJobCreator,System.Nullable_System.Guid_,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).nodeJob'></a>

`nodeJob` [DiGi\.Node\.Classes\.NodeJob](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejob 'DiGi\.Node\.Classes\.NodeJob')

The job: id, account, package, target, machine, request id, input and raised memory limit\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeJobAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeJob,DiGi.Node.Enums.NodeJobCreator,System.Nullable_System.Guid_,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).nodeJobCreator'></a>

`nodeJobCreator` [DiGi\.Node\.Enums\.NodeJobCreator](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobcreator 'DiGi\.Node\.Enums\.NodeJobCreator')

Who asked for the job\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeJobAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeJob,DiGi.Node.Enums.NodeJobCreator,System.Nullable_System.Guid_,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).preferredNodeId'></a>

`preferredNodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The machine that may claim it alone for the head start, or null for no head start\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeJobAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeJob,DiGi.Node.Enums.NodeJobCreator,System.Nullable_System.Guid_,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).accessTokenId'></a>

`accessTokenId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The token that asked for the job, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeJobAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeJob,DiGi.Node.Enums.NodeJobCreator,System.Nullable_System.Guid_,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeJobAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Classes.NodeJob,DiGi.Node.Enums.NodeJobCreator,System.Nullable_System.Guid_,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeJobInsertResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeJobInsertResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeJobInsertResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the request, and the job\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodeJobEventAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_System.Guid_,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken)'></a>

## Modify\.InsertNodeJobEventAsync\(this NpgsqlConnection, IEnumerable\<Guid\>, NodeEventType, NodeEventSeverity, NodeEventActor, int, CancellationToken\) Method

Records one event for the creator of each job, with the script, the reason and the machine\. It is called inside the transaction of the change it records, after the change\.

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

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,int,System.Threading.CancellationToken)'></a>

## Modify\.InsertNodePackageAsync\(this NpgsqlConnection, Guid, PackageManifest, string, byte\[\], NodeSignatureAlgorithm, byte\[\], string, NodeUser, NodePackageCreator, string, int, CancellationToken\) Method

Adds a package, with the columns the claim filters on taken from its manifest\. The signature is stored as given; checking it is the caller's duty\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome> InsertNodePackageAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid id, DiGi.Node.Classes.PackageManifest? packageManifest, string? sha256, byte[]? signature, DiGi.Node.Enums.NodeSignatureAlgorithm nodeSignatureAlgorithm, byte[]? content, string? contentPath, DiGi.Node.Classes.NodeUser? nodeUser, DiGi.Node.Enums.NodePackageCreator nodePackageCreator, string? source, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,int,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the package\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,int,System.Threading.CancellationToken).packageManifest'></a>

`packageManifest` [DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')

The manifest\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,int,System.Threading.CancellationToken).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 of the ZIP, the content address\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,int,System.Threading.CancellationToken).signature'></a>

`signature` [System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The signature over the canonical manifest bytes\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,int,System.Threading.CancellationToken).nodeSignatureAlgorithm'></a>

`nodeSignatureAlgorithm` [DiGi\.Node\.Enums\.NodeSignatureAlgorithm](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodesignaturealgorithm 'DiGi\.Node\.Enums\.NodeSignatureAlgorithm')

The algorithm of the signature\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,int,System.Threading.CancellationToken).content'></a>

`content` [System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The ZIP, or null when it is stored as a file\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,int,System.Threading.CancellationToken).contentPath'></a>

`contentPath` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file of the ZIP in the package store, or null when the ZIP is stored here\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,int,System.Threading.CancellationToken).nodeUser'></a>

`nodeUser` [DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')

The account that owns a user package, or null for a system package\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,int,System.Threading.CancellationToken).nodePackageCreator'></a>

`nodePackageCreator` [DiGi\.Node\.Enums\.NodePackageCreator](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodepackagecreator 'DiGi\.Node\.Enums\.NodePackageCreator')

Who created the package\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,int,System.Threading.CancellationToken).source'></a>

`source` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The C\# source of a user package, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.InsertNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeInsertOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeInsertOutcome')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the request: added, the same content already stored, the name and version taken, or an incomplete request\.

<a name='DiGi.Node.PostgreSQL.Modify.ReconcileNodeAccountsAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.Interfaces.IUserDirectory,int,System.Threading.CancellationToken)'></a>

## Modify\.ReconcileNodeAccountsAsync\(this NpgsqlConnection, IUserDirectory, int, CancellationToken\) Method

Brings node\_main in line with the accounts that exist \(05 §1\.2\)\. Run it once a day\.

The e-mail copies of existing accounts are refreshed, by the account id only. A missing account is marked; after seven days its machines are revoked where it was the last owner, its grants are revoked and its unfinished jobs are canceled. One run later its remaining data is deleted, so no row carries its id. An account that is back is unmarked. When the directory cannot be read, nothing changes.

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

<a name='DiGi.Node.PostgreSQL.Modify.StopNodePackageAsync(thisNpgsql.NpgsqlConnection,System.Guid,string,int,System.Threading.CancellationToken)'></a>

## Modify\.StopNodePackageAsync\(this NpgsqlConnection, Guid, string, int, CancellationToken\) Method

"Stop now" of one package \(04 §5\.1, D93\): withdraws it and ends each of its jobs that is not finished, waiting ones included, in one step\. A result of an ended job is refused\.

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

Stores what a heartbeat of a machine reports\.

The columns the claim filters on are taken from the specification; a heartbeat without one keeps the stored values, as it does for the budget and the versions. The consent to shared jobs can only be withdrawn here, never given.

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

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeJobProgressAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,int,System.Threading.CancellationToken)'></a>

## Modify\.UpdateNodeJobProgressAsync\(this NpgsqlConnection, Guid, Guid, Guid, int, Nullable\<long\>, Nullable\<long\>, string, IEnumerable\<string\>, string, int, int, CancellationToken\) Method

Stores what a machine reports about a running job and renews its lease \(04 §4\)\.

A report that is not newer than the stored one changes neither the progress nor the log, and an older checkpoint is ignored. The answer says when the worker must stop: a cancel or a hand-back waits, the operator stopped the job, or another machine finished it first.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeTransitionResult> UpdateNodeJobProgressAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, System.Guid nodeId, System.Guid jobId, System.Guid claimId, int seq, System.Nullable<long> progressCurrent, System.Nullable<long> progressTotal, string? progressMessage, System.Collections.Generic.IEnumerable<string>? logLines, string? checkpointJson, int checkpointSeq, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeJobProgressAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection, outside a transaction\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeJobProgressAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine that holds the claim\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeJobProgressAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeJobProgressAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,int,System.Threading.CancellationToken).claimId'></a>

`claimId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The claim of the machine\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeJobProgressAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,int,System.Threading.CancellationToken).seq'></a>

`seq` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of this report within the claim, growing\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeJobProgressAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,int,System.Threading.CancellationToken).progressCurrent'></a>

`progressCurrent` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

How much is done, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeJobProgressAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,int,System.Threading.CancellationToken).progressTotal'></a>

`progressTotal` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

How much there is, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeJobProgressAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,int,System.Threading.CancellationToken).progressMessage'></a>

`progressMessage` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

A short text, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeJobProgressAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,int,System.Threading.CancellationToken).logLines'></a>

`logLines` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The new lines of the log, at most 20 of 500 characters are kept, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeJobProgressAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,int,System.Threading.CancellationToken).checkpointJson'></a>

`checkpointJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

A checkpoint of at most 256 KiB, or null\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeJobProgressAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,int,System.Threading.CancellationToken).checkpointSeq'></a>

`checkpointSeq` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of the checkpoint, growing over the whole job\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeJobProgressAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Modify.UpdateNodeJobProgressAsync(thisNpgsql.NpgsqlConnection,System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeTransitionResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeTransitionResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeTransitionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the change, and the job after it\.

<a name='DiGi.Node.PostgreSQL.Query'></a>

## Query Class

```csharp
public static class Query
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Query
### Methods

<a name='DiGi.Node.PostgreSQL.Query.IsNodeServiceStoppedAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Query\.IsNodeServiceStoppedAsync\(this NpgsqlConnection, int, CancellationToken\) Method

Gets the answer whether the operator has stopped the whole service\.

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

<a name='DiGi.Node.PostgreSQL.Query.NodeJobsAsync(thisNpgsql.NpgsqlConnection,int,int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken)'></a>

## Query\.NodeJobsAsync\(this NpgsqlConnection, int, int, Nullable\<DateTimeOffset\>, int, CancellationToken\) Method

Gets the jobs of one account, newest first\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.NodeJob>?> NodeJobsAsync(this Npgsql.NpgsqlConnection? npgsqlConnection, int userId, int count=100, System.Nullable<System.DateTimeOffset> graceEndsAt=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Query.NodeJobsAsync(thisNpgsql.NpgsqlConnection,int,int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobsAsync(thisNpgsql.NpgsqlConnection,int,int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the account\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobsAsync(thisNpgsql.NpgsqlConnection,int,int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).count'></a>

`count` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The maximum number of jobs to read\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobsAsync(thisNpgsql.NpgsqlConnection,int,int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).graceEndsAt'></a>

`graceEndsAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The end of the grace after a start of the server, before which no claim reads as interrupted, or null\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobsAsync(thisNpgsql.NpgsqlConnection,int,int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Query.NodeJobsAsync(thisNpgsql.NpgsqlConnection,int,int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeJob](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejob 'DiGi\.Node\.Classes\.NodeJob')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The jobs, newest first; an empty list when there is none or the table is missing, or null when it could not be read\.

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