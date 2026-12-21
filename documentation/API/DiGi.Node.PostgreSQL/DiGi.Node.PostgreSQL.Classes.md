#### [DiGi\.Node\.PostgreSQL](DiGi.Node.PostgreSQL.Overview.md 'DiGi\.Node\.PostgreSQL\.Overview')

## DiGi\.Node\.PostgreSQL\.Classes Namespace
### Classes

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter'></a>

## NodePostgreSQLConverter Class

Reads and writes the database `node_main`: machines, packages, jobs, events and settings\.

```csharp
public class NodePostgreSQLConverter : DiGi.PostgreSQL.Classes.PostgreSQLConverter<DiGi.Node.Classes.Node>, DiGi.Node.PostgreSQL.Interfaces.INodePostgreSQLConverter, DiGi.PostgreSQL.Interfaces.IPostgreSQLConverter, DiGi.PostgreSQL.Interfaces.IPostgreSQLObject, DiGi.Core.Interfaces.IObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.PostgreSQL\.Classes\.PostgreSQLConverter&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.postgresql.classes.postgresqlconverter-1 'DiGi\.PostgreSQL\.Classes\.PostgreSQLConverter\`1')[DiGi\.Node\.Classes\.Node](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.node 'DiGi\.Node\.Classes\.Node')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.postgresql.classes.postgresqlconverter-1 'DiGi\.PostgreSQL\.Classes\.PostgreSQLConverter\`1') → NodePostgreSQLConverter

Implements [INodePostgreSQLConverter](DiGi.Node.PostgreSQL.Interfaces.md#DiGi.Node.PostgreSQL.Interfaces.INodePostgreSQLConverter 'DiGi\.Node\.PostgreSQL\.Interfaces\.INodePostgreSQLConverter'), [DiGi\.PostgreSQL\.Interfaces\.IPostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.postgresql.interfaces.ipostgresqlconverter 'DiGi\.PostgreSQL\.Interfaces\.IPostgreSQLConverter'), [DiGi\.PostgreSQL\.Interfaces\.IPostgreSQLObject](https://learn.microsoft.com/en-us/dotnet/api/digi.postgresql.interfaces.ipostgresqlobject 'DiGi\.PostgreSQL\.Interfaces\.IPostgreSQLObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePostgreSQLConverter(DiGi.PostgreSQL.Classes.ConnectionData)'></a>

## NodePostgreSQLConverter\(ConnectionData\) Constructor

Initializes a new instance of the [NodePostgreSQLConverter](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter') class\.

```csharp
public NodePostgreSQLConverter(DiGi.PostgreSQL.Classes.ConnectionData? connectionData);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePostgreSQLConverter(DiGi.PostgreSQL.Classes.ConnectionData).connectionData'></a>

`connectionData` [DiGi\.PostgreSQL\.Classes\.ConnectionData](https://learn.microsoft.com/en-us/dotnet/api/digi.postgresql.classes.connectiondata 'DiGi\.PostgreSQL\.Classes\.ConnectionData')

The connection to `node_main`\.
### Methods

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CreateTablesAsync(int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.CreateTablesAsync\(int, CancellationToken\) Method

Creates the tables and indexes where they are missing\.

```csharp
public System.Threading.Tasks.Task<bool> CreateTablesAsync(int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CreateTablesAsync(int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CreateTablesAsync(int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the tables exist, false without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverterManager'></a>

## NodePostgreSQLConverterManager Class

Holds the converters of the database `node_main`\.

```csharp
public class NodePostgreSQLConverterManager : DiGi.PostgreSQL.Classes.PostgreSQLConverterManager<DiGi.Node.PostgreSQL.Interfaces.INodePostgreSQLConverter>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.PostgreSQL\.Classes\.PostgreSQLConverterManager&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.postgresql.classes.postgresqlconvertermanager-1 'DiGi\.PostgreSQL\.Classes\.PostgreSQLConverterManager\`1')[INodePostgreSQLConverter](DiGi.Node.PostgreSQL.Interfaces.md#DiGi.Node.PostgreSQL.Interfaces.INodePostgreSQLConverter 'DiGi\.Node\.PostgreSQL\.Interfaces\.INodePostgreSQLConverter')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.postgresql.classes.postgresqlconvertermanager-1 'DiGi\.PostgreSQL\.Classes\.PostgreSQLConverterManager\`1') → NodePostgreSQLConverterManager