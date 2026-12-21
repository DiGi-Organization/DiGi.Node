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