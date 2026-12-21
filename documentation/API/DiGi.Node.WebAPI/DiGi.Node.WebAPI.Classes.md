#### [DiGi\.Node\.WebAPI](DiGi.Node.WebAPI.Overview.md 'DiGi\.Node\.WebAPI\.Overview')

## DiGi\.Node\.WebAPI\.Classes Namespace
### Classes

<a name='DiGi.Node.WebAPI.Classes.NodeAdminConfiguration'></a>

## NodeAdminConfiguration Class

The operator configuration of a node Web API, read from NodeAdmin\.json; it guards the operator routes with an API key and denies access by default\.

```csharp
public class NodeAdminConfiguration : DiGi.Core.Classes.SerializableObject, DiGi.Node.WebAPI.Interfaces.INodeWebAPISerializableObject, DiGi.Node.WebAPI.Interfaces.INodeWebAPIObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeAdminConfiguration

Implements [INodeWebAPISerializableObject](DiGi.Node.WebAPI.Interfaces.md#DiGi.Node.WebAPI.Interfaces.INodeWebAPISerializableObject 'DiGi\.Node\.WebAPI\.Interfaces\.INodeWebAPISerializableObject'), [INodeWebAPIObject](DiGi.Node.WebAPI.Interfaces.md#DiGi.Node.WebAPI.Interfaces.INodeWebAPIObject 'DiGi\.Node\.WebAPI\.Interfaces\.INodeWebAPIObject'), [DiGi\.Node\.Interfaces\.INodeObject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.inodeobject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Node\.Interfaces\.INodeSerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.inodeserializableobject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeAdminConfiguration.NodeAdminConfiguration(bool,string)'></a>

## NodeAdminConfiguration\(bool, string\) Constructor

Initializes a new instance of the [NodeAdminConfiguration](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeAdminConfiguration 'DiGi\.Node\.WebAPI\.Classes\.NodeAdminConfiguration') class\.

```csharp
public NodeAdminConfiguration(bool enabled, string? key);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeAdminConfiguration.NodeAdminConfiguration(bool,string).enabled'></a>

`enabled` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The value indicating whether the operator routes are open; false denies every operator request\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminConfiguration.NodeAdminConfiguration(bool,string).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The secret API key the operator routes expect, or null when no key is configured\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminConfiguration.NodeAdminConfiguration(DiGi.Node.WebAPI.Classes.NodeAdminConfiguration)'></a>

## NodeAdminConfiguration\(NodeAdminConfiguration\) Constructor

Initializes a new instance of the [NodeAdminConfiguration](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeAdminConfiguration 'DiGi\.Node\.WebAPI\.Classes\.NodeAdminConfiguration') class as a copy of another instance\.

```csharp
public NodeAdminConfiguration(DiGi.Node.WebAPI.Classes.NodeAdminConfiguration? nodeAdminConfiguration);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeAdminConfiguration.NodeAdminConfiguration(DiGi.Node.WebAPI.Classes.NodeAdminConfiguration).nodeAdminConfiguration'></a>

`nodeAdminConfiguration` [NodeAdminConfiguration](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeAdminConfiguration 'DiGi\.Node\.WebAPI\.Classes\.NodeAdminConfiguration')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminConfiguration.NodeAdminConfiguration(System.Text.Json.Nodes.JsonObject)'></a>

## NodeAdminConfiguration\(JsonObject\) Constructor

Initializes a new instance of the [NodeAdminConfiguration](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeAdminConfiguration 'DiGi\.Node\.WebAPI\.Classes\.NodeAdminConfiguration') class from its JSON representation\.

```csharp
public NodeAdminConfiguration(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeAdminConfiguration.NodeAdminConfiguration(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.WebAPI.Classes.NodeAdminConfiguration.Enabled'></a>

## NodeAdminConfiguration\.Enabled Property

Gets the value indicating whether the operator routes are open; false denies every operator request, it does not open them\.

```csharp
public bool Enabled { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.WebAPI.Classes.NodeAdminConfiguration.Key'></a>

## NodeAdminConfiguration\.Key Property

Gets the secret API key the operator routes expect\.

```csharp
public string? Key { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.WebAPI.Classes.NodeConfiguration'></a>

## NodeConfiguration Class

The settings of the DiGi Node web API, read from Node\.json\.

```csharp
public class NodeConfiguration : DiGi.Core.Classes.SerializableObject, DiGi.Node.WebAPI.Interfaces.INodeWebAPISerializableObject, DiGi.Node.WebAPI.Interfaces.INodeWebAPIObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeConfiguration

Implements [INodeWebAPISerializableObject](DiGi.Node.WebAPI.Interfaces.md#DiGi.Node.WebAPI.Interfaces.INodeWebAPISerializableObject 'DiGi\.Node\.WebAPI\.Interfaces\.INodeWebAPISerializableObject'), [INodeWebAPIObject](DiGi.Node.WebAPI.Interfaces.md#DiGi.Node.WebAPI.Interfaces.INodeWebAPIObject 'DiGi\.Node\.WebAPI\.Interfaces\.INodeWebAPIObject'), [DiGi\.Node\.Interfaces\.INodeObject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.inodeobject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Node\.Interfaces\.INodeSerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.inodeserializableobject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeConfiguration.NodeConfiguration(bool,System.Collections.Generic.IEnumerable_int_,string,System.Nullable_int_,string,string,System.Nullable_System.DateTimeOffset_,string)'></a>

## NodeConfiguration\(bool, IEnumerable\<int\>, string, Nullable\<int\>, string, string, Nullable\<DateTimeOffset\>, string\) Constructor

Initializes a new instance of the [NodeConfiguration](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeConfiguration 'DiGi\.Node\.WebAPI\.Classes\.NodeConfiguration') class\.

```csharp
public NodeConfiguration(bool enabled, System.Collections.Generic.IEnumerable<int>? operatorUserIds, string? problemReportAddress, System.Nullable<int> minimumWindowsBuild, string? minimumVersion, string? nextMinimumVersion, System.Nullable<System.DateTimeOffset> nextMinimumVersionAt, string? releasesDirectory);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeConfiguration.NodeConfiguration(bool,System.Collections.Generic.IEnumerable_int_,string,System.Nullable_int_,string,string,System.Nullable_System.DateTimeOffset_,string).enabled'></a>

`enabled` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The kill switch; false switches every node feature off\.

<a name='DiGi.Node.WebAPI.Classes.NodeConfiguration.NodeConfiguration(bool,System.Collections.Generic.IEnumerable_int_,string,System.Nullable_int_,string,string,System.Nullable_System.DateTimeOffset_,string).operatorUserIds'></a>

`operatorUserIds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The account ids that receive operator alarms\.

<a name='DiGi.Node.WebAPI.Classes.NodeConfiguration.NodeConfiguration(bool,System.Collections.Generic.IEnumerable_int_,string,System.Nullable_int_,string,string,System.Nullable_System.DateTimeOffset_,string).problemReportAddress'></a>

`problemReportAddress` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The address problems are reported to\.

<a name='DiGi.Node.WebAPI.Classes.NodeConfiguration.NodeConfiguration(bool,System.Collections.Generic.IEnumerable_int_,string,System.Nullable_int_,string,string,System.Nullable_System.DateTimeOffset_,string).minimumWindowsBuild'></a>

`minimumWindowsBuild` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The minimum Windows build the node runs on\.

<a name='DiGi.Node.WebAPI.Classes.NodeConfiguration.NodeConfiguration(bool,System.Collections.Generic.IEnumerable_int_,string,System.Nullable_int_,string,string,System.Nullable_System.DateTimeOffset_,string).minimumVersion'></a>

`minimumVersion` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The minimum version of the node that is still supported\.

<a name='DiGi.Node.WebAPI.Classes.NodeConfiguration.NodeConfiguration(bool,System.Collections.Generic.IEnumerable_int_,string,System.Nullable_int_,string,string,System.Nullable_System.DateTimeOffset_,string).nextMinimumVersion'></a>

`nextMinimumVersion` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version the minimum version is raised to\.

<a name='DiGi.Node.WebAPI.Classes.NodeConfiguration.NodeConfiguration(bool,System.Collections.Generic.IEnumerable_int_,string,System.Nullable_int_,string,string,System.Nullable_System.DateTimeOffset_,string).nextMinimumVersionAt'></a>

`nextMinimumVersionAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The date and time the minimum version is raised at\.

<a name='DiGi.Node.WebAPI.Classes.NodeConfiguration.NodeConfiguration(bool,System.Collections.Generic.IEnumerable_int_,string,System.Nullable_int_,string,string,System.Nullable_System.DateTimeOffset_,string).releasesDirectory'></a>

`releasesDirectory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder of the published releases, absolute or relative to the folder of the extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeConfiguration.NodeConfiguration(DiGi.Node.WebAPI.Classes.NodeConfiguration)'></a>

## NodeConfiguration\(NodeConfiguration\) Constructor

Initializes a new instance of the [NodeConfiguration](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeConfiguration 'DiGi\.Node\.WebAPI\.Classes\.NodeConfiguration') class as a copy of another instance\.

```csharp
public NodeConfiguration(DiGi.Node.WebAPI.Classes.NodeConfiguration? nodeConfiguration);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeConfiguration.NodeConfiguration(DiGi.Node.WebAPI.Classes.NodeConfiguration).nodeConfiguration'></a>

`nodeConfiguration` [NodeConfiguration](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeConfiguration 'DiGi\.Node\.WebAPI\.Classes\.NodeConfiguration')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.WebAPI.Classes.NodeConfiguration.NodeConfiguration(System.Text.Json.Nodes.JsonObject)'></a>

## NodeConfiguration\(JsonObject\) Constructor

Initializes a new instance of the [NodeConfiguration](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeConfiguration 'DiGi\.Node\.WebAPI\.Classes\.NodeConfiguration') class from its JSON representation\.

```csharp
public NodeConfiguration(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeConfiguration.NodeConfiguration(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.WebAPI.Classes.NodeConfiguration.Enabled'></a>

## NodeConfiguration\.Enabled Property

Gets the kill switch; false switches every node feature off\.

```csharp
public bool Enabled { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.WebAPI.Classes.NodeConfiguration.MinimumVersion'></a>

## NodeConfiguration\.MinimumVersion Property

Gets the minimum version of the node that is still supported\.

```csharp
public string? MinimumVersion { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.WebAPI.Classes.NodeConfiguration.MinimumWindowsBuild'></a>

## NodeConfiguration\.MinimumWindowsBuild Property

Gets the minimum Windows build the node runs on\.

```csharp
public System.Nullable<int> MinimumWindowsBuild { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.WebAPI.Classes.NodeConfiguration.NextMinimumVersion'></a>

## NodeConfiguration\.NextMinimumVersion Property

Gets the version the minimum version is raised to\.

```csharp
public string? NextMinimumVersion { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.WebAPI.Classes.NodeConfiguration.NextMinimumVersionAt'></a>

## NodeConfiguration\.NextMinimumVersionAt Property

Gets the date and time the minimum version is raised at\.

```csharp
public System.Nullable<System.DateTimeOffset> NextMinimumVersionAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.WebAPI.Classes.NodeConfiguration.OperatorUserIds'></a>

## NodeConfiguration\.OperatorUserIds Property

Gets the account ids that receive operator alarms, as a new list copy\.

```csharp
public System.Collections.Generic.List<int>? OperatorUserIds { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.WebAPI.Classes.NodeConfiguration.ProblemReportAddress'></a>

## NodeConfiguration\.ProblemReportAddress Property

Gets the address problems are reported to\.

```csharp
public string? ProblemReportAddress { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.WebAPI.Classes.NodeConfiguration.ReleasesDirectory'></a>

## NodeConfiguration\.ReleasesDirectory Property

Gets the folder of the published releases, absolute or relative to the folder of the extension\.

```csharp
public string? ReleasesDirectory { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.WebAPI.Classes.NodeErrorContentResult'></a>

## NodeErrorContentResult Class

The failed answer of a route: the JSON of a [DiGi\.Node\.Classes\.NodeErrorResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeerrorresult 'DiGi\.Node\.Classes\.NodeErrorResult'), and a `Retry-After` header when the caller should try again later\.

```csharp
public class NodeErrorContentResult : Microsoft.AspNetCore.Mvc.ContentResult
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.AspNetCore\.Mvc\.ActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.actionresult 'Microsoft\.AspNetCore\.Mvc\.ActionResult') → [Microsoft\.AspNetCore\.Mvc\.ContentResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.contentresult 'Microsoft\.AspNetCore\.Mvc\.ContentResult') → NodeErrorContentResult
### Properties

<a name='DiGi.Node.WebAPI.Classes.NodeErrorContentResult.RetryAfterSeconds'></a>

## NodeErrorContentResult\.RetryAfterSeconds Property

Gets or sets the number of seconds of the `Retry-After` header, or null for no header\.

```csharp
public System.Nullable<int> RetryAfterSeconds { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.WebAPI.Classes.NodeReleaseController'></a>

## NodeReleaseController Class

The releases of DiGi Node \(`node/releases`\)\. Anonymous: the download page reads it before anybody signs in\.

Releases are not published through a route; the deployment copies the signed files to the releases folder. The kill switch does not apply here, because it guards the routes under `node/user/` and the machines.

```csharp
public class NodeReleaseController : DiGi.WebAPI.Classes.WebAPIController
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.AspNetCore\.Mvc\.ControllerBase](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase 'Microsoft\.AspNetCore\.Mvc\.ControllerBase') → [DiGi\.WebAPI\.Classes\.WebAPIController](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.webapicontroller 'DiGi\.WebAPI\.Classes\.WebAPIController') → NodeReleaseController
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeReleaseController.NodeReleaseController(DiGi.Node.WebAPI.Classes.NodeServiceState)'></a>

## NodeReleaseController\(NodeServiceState\) Constructor

Initializes a new instance of the [NodeReleaseController](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeReleaseController 'DiGi\.Node\.WebAPI\.Classes\.NodeReleaseController') class\.

```csharp
public NodeReleaseController(DiGi.Node.WebAPI.Classes.NodeServiceState nodeServiceState);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeReleaseController.NodeReleaseController(DiGi.Node.WebAPI.Classes.NodeServiceState).nodeServiceState'></a>

`nodeServiceState` [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState')

The settings of the running service\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeReleaseController.CurrentAsync(System.Threading.CancellationToken)'></a>

## NodeReleaseController\.CurrentAsync\(CancellationToken\) Method

Returns the current installer: version, date, size, SHA\-256 and file name\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> CurrentAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeReleaseController.CurrentAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeRelease](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.noderelease 'DiGi\.Node\.Classes\.NodeRelease'); 404 when nothing is published; 503 when the description cannot be read\.

<a name='DiGi.Node.WebAPI.Classes.NodeServiceState'></a>

## NodeServiceState Class

The settings of the running service\. `Node.json` is read again when the file changes, so the kill switch works without a restart\.

Switching the service on again starts the startup grace once more (16 §7.1): the machines that were silent while it was off are not taken as gone.

```csharp
public class NodeServiceState
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeServiceState
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeServiceState.NodeServiceState(string,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,System.TimeProvider)'></a>

## NodeServiceState\(string, NodeStartupGrace, TimeProvider\) Constructor

Initializes a new instance of the [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState') class\. The service starts now\.

```csharp
public NodeServiceState(string? directory, DiGi.Node.PostgreSQL.Classes.NodeStartupGrace? nodeStartupGrace=null, System.TimeProvider? timeProvider=null);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeServiceState.NodeServiceState(string,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,System.TimeProvider).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder of `Node.json`\.

<a name='DiGi.Node.WebAPI.Classes.NodeServiceState.NodeServiceState(string,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,System.TimeProvider).nodeStartupGrace'></a>

`nodeStartupGrace` [DiGi\.Node\.PostgreSQL\.Classes\.NodeStartupGrace](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodestartupgrace 'DiGi\.Node\.PostgreSQL\.Classes\.NodeStartupGrace')

The grace the service started with, or null for a new one\.

<a name='DiGi.Node.WebAPI.Classes.NodeServiceState.NodeServiceState(string,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,System.TimeProvider).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock, or null for the system clock\.
### Properties

<a name='DiGi.Node.WebAPI.Classes.NodeServiceState.Directory'></a>

## NodeServiceState\.Directory Property

Gets the folder of the extension the settings are read from\.

```csharp
public string? Directory { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.WebAPI.Classes.NodeServiceState.NodeConfiguration'></a>

## NodeServiceState\.NodeConfiguration Property

Gets the settings as the file holds them now\. A missing or unreadable file answers settings that switch the service off\.

```csharp
public DiGi.Node.WebAPI.Classes.NodeConfiguration NodeConfiguration { get; }
```

#### Property Value
[NodeConfiguration](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeConfiguration 'DiGi\.Node\.WebAPI\.Classes\.NodeConfiguration')

<a name='DiGi.Node.WebAPI.Classes.NodeServiceState.NodeStartupGrace'></a>

## NodeServiceState\.NodeStartupGrace Property

Gets the grace after a start, or after the service was switched on again\.

```csharp
public DiGi.Node.PostgreSQL.Classes.NodeStartupGrace NodeStartupGrace { get; }
```

#### Property Value
[DiGi\.Node\.PostgreSQL\.Classes\.NodeStartupGrace](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodestartupgrace 'DiGi\.Node\.PostgreSQL\.Classes\.NodeStartupGrace')

<a name='DiGi.Node.WebAPI.Classes.NodeServiceState.StartedAt'></a>

## NodeServiceState\.StartedAt Property

Gets the time the service started, or was last switched on again, as far as a request has seen it\.

```csharp
public System.DateTimeOffset StartedAt { get; }
```

#### Property Value
[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')