#### [DiGi\.Node\.WebAPI](DiGi.Node.WebAPI.Overview.md 'DiGi\.Node\.WebAPI\.Overview')

## DiGi\.Node\.WebAPI Namespace
### Classes

<a name='DiGi.Node.WebAPI.Create'></a>

## Create Class

```csharp
public static class Create
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Create
### Methods

<a name='DiGi.Node.WebAPI.Create.NodeAdminConfiguration(string)'></a>

## Create\.NodeAdminConfiguration\(string\) Method

Loads the key of the operator routes from `NodeAdmin.json`\.

Fails closed: a missing or unreadable file answers a configuration that denies every operator request. The key is never logged.

```csharp
public static DiGi.Node.WebAPI.Classes.NodeAdminConfiguration NodeAdminConfiguration(string? directory);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Create.NodeAdminConfiguration(string).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder of the file\.

#### Returns
[NodeAdminConfiguration](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeAdminConfiguration 'DiGi\.Node\.WebAPI\.Classes\.NodeAdminConfiguration')  
The loaded configuration, or one that denies\.

<a name='DiGi.Node.WebAPI.Create.NodeConfiguration(string)'></a>

## Create\.NodeConfiguration\(string\) Method

Loads the settings of the service from `Node.json`\.

Fails closed: a missing or unreadable file answers settings with the service switched off.

```csharp
public static DiGi.Node.WebAPI.Classes.NodeConfiguration NodeConfiguration(string? directory);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Create.NodeConfiguration(string).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder of the file\.

#### Returns
[NodeConfiguration](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeConfiguration 'DiGi\.Node\.WebAPI\.Classes\.NodeConfiguration')  
The loaded settings, or ones that switch the service off\.

<a name='DiGi.Node.WebAPI.Create.NodeErrorContentResult(int,string,string,System.Nullable_int_)'></a>

## Create\.NodeErrorContentResult\(int, string, string, Nullable\<int\>\) Method

Creates the failed answer of a route\.

```csharp
public static DiGi.Node.WebAPI.Classes.NodeErrorContentResult NodeErrorContentResult(int statusCode, string? code, string? message=null, System.Nullable<int> retryAfterSeconds=null);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Create.NodeErrorContentResult(int,string,string,System.Nullable_int_).statusCode'></a>

`statusCode` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The HTTP status\.

<a name='DiGi.Node.WebAPI.Create.NodeErrorContentResult(int,string,string,System.Nullable_int_).code'></a>

`code` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The stable error code, see [DiGi\.Node\.Constants\.NodeErrorCode](https://learn.microsoft.com/en-us/dotnet/api/digi.node.constants.nodeerrorcode 'DiGi\.Node\.Constants\.NodeErrorCode')\.

<a name='DiGi.Node.WebAPI.Create.NodeErrorContentResult(int,string,string,System.Nullable_int_).message'></a>

`message` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

A text for a person, or null\.

<a name='DiGi.Node.WebAPI.Create.NodeErrorContentResult(int,string,string,System.Nullable_int_).retryAfterSeconds'></a>

`retryAfterSeconds` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The number of seconds of the `Retry-After` header, or null for no header\.

#### Returns
[NodeErrorContentResult](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeErrorContentResult 'DiGi\.Node\.WebAPI\.Classes\.NodeErrorContentResult')  
The answer\.

<a name='DiGi.Node.WebAPI.Create.NodeRelease(string)'></a>

## Create\.NodeRelease\(string\) Method

Loads the description of the current installer from `release.json` in the folder of the releases\.

```csharp
public static DiGi.Node.Classes.NodeRelease? NodeRelease(string? directory);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Create.NodeRelease(string).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder of the releases\.

#### Returns
[DiGi\.Node\.Classes\.NodeRelease](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.noderelease 'DiGi\.Node\.Classes\.NodeRelease')  
The release, or null when the file is missing or cannot be read, or names no version\.

<a name='DiGi.Node.WebAPI.Modify'></a>

## Modify Class

```csharp
public static class Modify
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Modify
### Methods

<a name='DiGi.Node.WebAPI.Modify.InitializeAsync(thisMicrosoft.Extensions.DependencyInjection.IServiceCollection)'></a>

## Modify\.InitializeAsync\(this IServiceCollection\) Method

Registers the services of the DiGi Node web API: the settings of `Node.json` and `NodeAdmin.json`, the startup grace, the client address rule and the database converter\.

Found by reflection by DiGi.WebAPI.WindowsService (a type named `Modify` with a public static `InitializeAsync(IServiceCollection)`). A service registered before is kept.

```csharp
public static System.Threading.Tasks.Task InitializeAsync(this Microsoft.Extensions.DependencyInjection.IServiceCollection serviceCollection);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Modify.InitializeAsync(thisMicrosoft.Extensions.DependencyInjection.IServiceCollection).serviceCollection'></a>

`serviceCollection` [Microsoft\.Extensions\.DependencyInjection\.IServiceCollection](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.dependencyinjection.iservicecollection 'Microsoft\.Extensions\.DependencyInjection\.IServiceCollection')

The service collection of the host\.

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')  
A task that completes when the services are registered\.

<a name='DiGi.Node.WebAPI.Query'></a>

## Query Class

```csharp
public static class Query
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Query
### Methods

<a name='DiGi.Node.WebAPI.Query.ConfigurationJsonObject(string,System.Type)'></a>

## Query\.ConfigurationJsonObject\(string, Type\) Method

Reads a settings file written by hand as the JSON of one DiGi object\.

The `_type` discriminator may be left out of the file; it is filled in. A missing or unreadable file answers null and is logged, so a caller falls back to its closed default.

```csharp
public static System.Text.Json.Nodes.JsonObject? ConfigurationJsonObject(string? path, System.Type? type);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.ConfigurationJsonObject(string,System.Type).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path of the file\.

<a name='DiGi.Node.WebAPI.Query.ConfigurationJsonObject(string,System.Type).type'></a>

`type` [System\.Type](https://learn.microsoft.com/en-us/dotnet/api/system.type 'System\.Type')

The type the file describes\.

#### Returns
[System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')  
The JSON object, or null when the file is missing, unreadable or not a JSON object\.

<a name='DiGi.Node.WebAPI.Query.NodeServiceErrorAsync(thisDiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,System.Threading.CancellationToken)'></a>

## Query\.NodeServiceErrorAsync\(this NodeServiceState, NodePostgreSQLConverter, CancellationToken\) Method

Answers why the node features cannot be used now: the kill switch of `Node.json`, a stored stop of everything, or a database that does not answer\.

Every route under `node/user/` returns this answer when there is one (D36, D93).

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.WebAPI.Classes.NodeErrorContentResult?> NodeServiceErrorAsync(this DiGi.Node.WebAPI.Classes.NodeServiceState? nodeServiceState, DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter? nodePostgreSQLConverter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.NodeServiceErrorAsync(thisDiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,System.Threading.CancellationToken).nodeServiceState'></a>

`nodeServiceState` [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState')

The settings of the running service\.

<a name='DiGi.Node.WebAPI.Query.NodeServiceErrorAsync(thisDiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,System.Threading.CancellationToken).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Query.NodeServiceErrorAsync(thisDiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeErrorContentResult](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeErrorContentResult 'DiGi\.Node\.WebAPI\.Classes\.NodeErrorContentResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The 503 answer, or null when the node features are on\.