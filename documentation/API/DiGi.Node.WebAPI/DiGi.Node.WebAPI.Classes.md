#### [DiGi\.Node\.WebAPI](DiGi.Node.WebAPI.Overview.md 'DiGi\.Node\.WebAPI\.Overview')

## DiGi\.Node\.WebAPI\.Classes Namespace
### Classes

<a name='DiGi.Node.WebAPI.Classes.NodeAccessController'></a>

## NodeAccessController Class

The consent a machine gives for the jobs of other accounts \(`node/access`, 04 §2\.6, 15 §3\.1\): the machine replaces its own consent with a request its key signed over a fresh challenge\.

Consent can be withdrawn without a signature - a heartbeat with `acceptSharedJobs: false` turns sharing off at once - but it can only be given signed. A stolen owner session or a copied session token cannot produce this signature.

```csharp
public class NodeAccessController : DiGi.WebAPI.Classes.WebAPIController
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.AspNetCore\.Mvc\.ControllerBase](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase 'Microsoft\.AspNetCore\.Mvc\.ControllerBase') → [DiGi\.WebAPI\.Classes\.WebAPIController](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.webapicontroller 'DiGi\.WebAPI\.Classes\.WebAPIController') → NodeAccessController
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeAccessController.NodeAccessController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSessionChallengeStore)'></a>

## NodeAccessController\(NodePostgreSQLConverter, NodeSessionChallengeStore\) Constructor

Initializes a new instance of the [NodeAccessController](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeAccessController 'DiGi\.Node\.WebAPI\.Classes\.NodeAccessController') class\.

```csharp
public NodeAccessController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodeSessionChallengeStore nodeSessionChallengeStore);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeAccessController.NodeAccessController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSessionChallengeStore).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Classes.NodeAccessController.NodeAccessController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSessionChallengeStore).nodeSessionChallengeStore'></a>

`nodeSessionChallengeStore` [NodeSessionChallengeStore](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeSessionChallengeStore 'DiGi\.Node\.WebAPI\.Classes\.NodeSessionChallengeStore')

The challenges the server handed out\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeAccessController.ApprovedAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodeAccessController\.ApprovedAsync\(JsonObject, CancellationToken\) Method

Replaces the consent of the machine: whether it takes other accounts' jobs and which accounts its person approved at it \(04 §2\.6\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> ApprovedAsync(System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeAccessController.ApprovedAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body, a [DiGi\.Node\.Classes\.NodeConsentRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeconsentrequest 'DiGi\.Node\.Classes\.NodeConsentRequest') \(D1\); its `Consent` is the JSON text of a [DiGi\.Node\.Classes\.NodeConsent](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeconsent 'DiGi\.Node\.Classes\.NodeConsent') exactly as signed\.

<a name='DiGi.Node.WebAPI.Classes.NodeAccessController.ApprovedAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeIdResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeidresult 'DiGi\.Node\.Classes\.NodeIdResult'); 400 for an invalid body; 401 for a missing or wrong signature, challenge or session; 404 for a machine that is gone; 503 when the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminAccountsController'></a>

## NodeAdminAccountsController Class

The operator routes about one account \(`node/admin/accounts/{userId}/...`\): "Disconnect all machines of this account" \(04 §5\.2, D104\)\.

Operator only: the `key` header of `NodeAdmin.json` decides, and a user session, a personal access token, a machine session or a job token opens nothing here. The route works while the node features are off or stopped. It works for the operator's own account too. The action is logged with its reason, never with the key.

```csharp
public class NodeAdminAccountsController : DiGi.WebAPI.Classes.WebAPIController
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.AspNetCore\.Mvc\.ControllerBase](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase 'Microsoft\.AspNetCore\.Mvc\.ControllerBase') → [DiGi\.WebAPI\.Classes\.WebAPIController](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.webapicontroller 'DiGi\.WebAPI\.Classes\.WebAPIController') → NodeAdminAccountsController
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeAdminAccountsController.NodeAdminAccountsController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.IUserDirectory)'></a>

## NodeAdminAccountsController\(NodePostgreSQLConverter, NodeAdminConfiguration, NodeHeartbeatSignal, IUserDirectory\) Constructor

Initializes a new instance of the [NodeAdminAccountsController](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeAdminAccountsController 'DiGi\.Node\.WebAPI\.Classes\.NodeAdminAccountsController') class\.

```csharp
public NodeAdminAccountsController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodeAdminConfiguration nodeAdminConfiguration, DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal nodeHeartbeatSignal, DiGi.Node.Interfaces.IUserDirectory? userDirectory=null);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeAdminAccountsController.NodeAdminAccountsController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.IUserDirectory).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminAccountsController.NodeAdminAccountsController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.IUserDirectory).nodeAdminConfiguration'></a>

`nodeAdminConfiguration` [NodeAdminConfiguration](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeAdminConfiguration 'DiGi\.Node\.WebAPI\.Classes\.NodeAdminConfiguration')

The key of the operator routes\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminAccountsController.NodeAdminAccountsController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.IUserDirectory).nodeHeartbeatSignal'></a>

`nodeHeartbeatSignal` [NodeHeartbeatSignal](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal 'DiGi\.Node\.WebAPI\.Classes\.NodeHeartbeatSignal')

The signal that wakes a held heartbeat\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminAccountsController.NodeAdminAccountsController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.IUserDirectory).userDirectory'></a>

`userDirectory` [DiGi\.Node\.Interfaces\.IUserDirectory](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.iuserdirectory 'DiGi\.Node\.Interfaces\.IUserDirectory')

The accounts of the platform; null on a host without the user extension\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeAdminAccountsController.AccountAsync(int,System.Threading.CancellationToken)'></a>

## NodeAdminAccountsController\.AccountAsync\(int, CancellationToken\) Method

Looks an account up for a route of this controller\.

```csharp
private System.Threading.Tasks.Task<(DiGi.Node.Classes.NodeUser? NodeUser,DiGi.Node.WebAPI.Classes.NodeErrorContentResult? NodeErrorContentResult)> AccountAsync(int userId, System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeAdminAccountsController.AccountAsync(int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminAccountsController.AccountAsync(int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[NodeErrorContentResult](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeErrorContentResult 'DiGi\.Node\.WebAPI\.Classes\.NodeErrorContentResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The account, or the refusal: 404 for an account that does not exist, 503 when the accounts cannot be read\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminAccountsController.Denied()'></a>

## NodeAdminAccountsController\.Denied\(\) Method

Answers a request without a valid operator key\. The key that was sent is never logged\.

```csharp
private DiGi.Node.WebAPI.Classes.NodeErrorContentResult Denied();
```

#### Returns
[NodeErrorContentResult](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeErrorContentResult 'DiGi\.Node\.WebAPI\.Classes\.NodeErrorContentResult')  
A 401\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminAccountsController.DisconnectAsync(int,System.Text.Json.Nodes.JsonObject,string,System.Threading.CancellationToken)'></a>

## NodeAdminAccountsController\.DisconnectAsync\(int, JsonObject, string, CancellationToken\) Method

Disconnects all machines of one account \(04 §5\.2\): its waiting and running jobs become `Canceled` with the reason `StoppedByOperator` in one step, so a result that arrives later is refused; the machines it owns are removed as in 04 §2\.3, so each gets 401 at its next request and must be paired again; a machine another account owns as well, and a machine the account only had a grant on, lose only this account\. Nothing else is deleted, and the other accounts' machines and jobs are untouched\. The account gets one `Security` event with the numbers of machines and jobs\.

The accounts are looked up in the user directory, as the settings route of the operator does: an account that does not exist answers 404 and a directory that cannot be read answers 503. A repeat answers 200 with zero counts, and the account is told again.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> DisconnectAsync(int userId, System.Text.Json.Nodes.JsonObject? jsonObject, string? key=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeAdminAccountsController.DisconnectAsync(int,System.Text.Json.Nodes.JsonObject,string,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminAccountsController.DisconnectAsync(int,System.Text.Json.Nodes.JsonObject,string,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body, a [DiGi\.Node\.Classes\.NodeReasonRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodereasonrequest 'DiGi\.Node\.Classes\.NodeReasonRequest'); its reason is required\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminAccountsController.DisconnectAsync(int,System.Text.Json.Nodes.JsonObject,string,System.Threading.CancellationToken).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The operator key, in the header `key`\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminAccountsController.DisconnectAsync(int,System.Text.Json.Nodes.JsonObject,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeAdminActionResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeadminactionresult 'DiGi\.Node\.Classes\.NodeAdminActionResult') that counts the machines and the jobs ended; 400 for an invalid body or a missing, blank or too long reason; 401 without the operator key; 404 for an account that does not exist; 503 when the database or the accounts do not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminAlarmsController'></a>

## NodeAdminAlarmsController Class

The alarms route of the operator \(`node/admin/alarms`, 17 §3\.6, D92\): the alarms that are open and those of the last 90 days\.

Operator only: the `key` header of `NodeAdmin.json` decides, and a user session, a personal access token, a machine session or a job token opens nothing here. The route works while the node features are off or stopped, because the operator needs it then. An alarm holds its text and the name of the machine or step, never a job's input, result or log.

```csharp
public class NodeAdminAlarmsController : DiGi.WebAPI.Classes.WebAPIController
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.AspNetCore\.Mvc\.ControllerBase](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase 'Microsoft\.AspNetCore\.Mvc\.ControllerBase') → [DiGi\.WebAPI\.Classes\.WebAPIController](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.webapicontroller 'DiGi\.WebAPI\.Classes\.WebAPIController') → NodeAdminAlarmsController
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeAdminAlarmsController.NodeAdminAlarmsController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration)'></a>

## NodeAdminAlarmsController\(NodePostgreSQLConverter, NodeAdminConfiguration\) Constructor

Initializes a new instance of the [NodeAdminAlarmsController](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeAdminAlarmsController 'DiGi\.Node\.WebAPI\.Classes\.NodeAdminAlarmsController') class\.

```csharp
public NodeAdminAlarmsController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodeAdminConfiguration nodeAdminConfiguration);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeAdminAlarmsController.NodeAdminAlarmsController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminAlarmsController.NodeAdminAlarmsController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration).nodeAdminConfiguration'></a>

`nodeAdminConfiguration` [NodeAdminConfiguration](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeAdminConfiguration 'DiGi\.Node\.WebAPI\.Classes\.NodeAdminConfiguration')

The key of the operator routes\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeAdminAlarmsController.GetAsync(string,System.Threading.CancellationToken)'></a>

## NodeAdminAlarmsController\.GetAsync\(string, CancellationToken\) Method

Lists the alarms of the operator: the ones that are open, however old, and the ones that were over within the last 90 days, the newest raised first\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetAsync(string? key=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeAdminAlarmsController.GetAsync(string,System.Threading.CancellationToken).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The operator key, in the header `key`\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminAlarmsController.GetAsync(string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeAlarmsResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodealarmsresult 'DiGi\.Node\.Classes\.NodeAlarmsResult'); 401 without the operator key; 503 when the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminConfiguration'></a>

## NodeAdminConfiguration Class

The operator configuration of a node Web API, read from NodeAdmin\.json; it guards the operator routes with an API key and denies access by default\.

```csharp
public class NodeAdminConfiguration : DiGi.Core.Classes.SerializableObject, DiGi.Node.WebAPI.Interfaces.INodeWebAPISerializableObject, DiGi.Node.WebAPI.Interfaces.INodeWebAPIObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeAdminConfiguration

Implements [INodeWebAPISerializableObject](DiGi.Node.WebAPI.Interfaces.md#DiGi.Node.WebAPI.Interfaces.INodeWebAPISerializableObject 'DiGi\.Node\.WebAPI\.Interfaces\.INodeWebAPISerializableObject'), [INodeWebAPIObject](DiGi.Node.WebAPI.Interfaces.md#DiGi.Node.WebAPI.Interfaces.INodeWebAPIObject 'DiGi\.Node\.WebAPI\.Interfaces\.INodeWebAPIObject'), [DiGi\.Node\.Interfaces\.INodeObject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.inodeobject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Node\.Interfaces\.INodeSerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.inodeserializableobject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeAdminConfiguration.NodeAdminConfiguration(bool,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_)'></a>

## NodeAdminConfiguration\(bool, string, IEnumerable\<PackageKey\>\) Constructor

Initializes a new instance of the [NodeAdminConfiguration](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeAdminConfiguration 'DiGi\.Node\.WebAPI\.Classes\.NodeAdminConfiguration') class\.

```csharp
public NodeAdminConfiguration(bool enabled, string? key, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.PackageKey>? releaseKeys=null);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeAdminConfiguration.NodeAdminConfiguration(bool,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_).enabled'></a>

`enabled` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The value indicating whether the operator routes are open; false denies every operator request\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminConfiguration.NodeAdminConfiguration(bool,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The secret API key the operator routes expect, or null when no key is configured\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminConfiguration.NodeAdminConfiguration(bool,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_).releaseKeys'></a>

`releaseKeys` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Node\.Classes\.PackageKey](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagekey 'DiGi\.Node\.Classes\.PackageKey')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The public halves of the release keys that may sign a package published through the operator route \(06 §7\), or null for none, which refuses every package\.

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

<a name='DiGi.Node.WebAPI.Classes.NodeAdminConfiguration.ReleaseKeys'></a>

## NodeAdminConfiguration\.ReleaseKeys Property

Gets the public halves of the release keys that may sign a package published through the operator route\. They are public, so they sit in the committed file; a package signed by any other key is refused\.

```csharp
public System.Collections.Generic.List<DiGi.Node.Classes.PackageKey>? ReleaseKeys { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.PackageKey](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagekey 'DiGi\.Node\.Classes\.PackageKey')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.WebAPI.Classes.NodeAdminJobsController'></a>

## NodeAdminJobsController Class

The jobs and workflows of every account for the operator \(`node/admin/jobs`, 04, operator routes, D92\)\. No input, result, log or error message is read, because each of them can quote data\.

Operator only: the `key` header of `NodeAdmin.json` decides, and a user session, a personal access token, a machine session or a job token opens nothing here. The route works while the node features are off and while the service is stopped.

```csharp
public class NodeAdminJobsController : DiGi.WebAPI.Classes.WebAPIController
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.AspNetCore\.Mvc\.ControllerBase](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase 'Microsoft\.AspNetCore\.Mvc\.ControllerBase') → [DiGi\.WebAPI\.Classes\.WebAPIController](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.webapicontroller 'DiGi\.WebAPI\.Classes\.WebAPIController') → NodeAdminJobsController
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeAdminJobsController.NodeAdminJobsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration)'></a>

## NodeAdminJobsController\(NodeServiceState, NodePostgreSQLConverter, NodeAdminConfiguration\) Constructor

Initializes a new instance of the [NodeAdminJobsController](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeAdminJobsController 'DiGi\.Node\.WebAPI\.Classes\.NodeAdminJobsController') class\.

```csharp
public NodeAdminJobsController(DiGi.Node.WebAPI.Classes.NodeServiceState nodeServiceState, DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodeAdminConfiguration nodeAdminConfiguration);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeAdminJobsController.NodeAdminJobsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration).nodeServiceState'></a>

`nodeServiceState` [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState')

The settings of the running service\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminJobsController.NodeAdminJobsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminJobsController.NodeAdminJobsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration).nodeAdminConfiguration'></a>

`nodeAdminConfiguration` [NodeAdminConfiguration](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeAdminConfiguration 'DiGi\.Node\.WebAPI\.Classes\.NodeAdminConfiguration')

The key of the operator routes\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeAdminJobsController.GetAsync(System.Nullable_int_,System.Nullable_System.Guid_,System.Nullable_int_,string,System.Threading.CancellationToken)'></a>

## NodeAdminJobsController\.GetAsync\(Nullable\<int\>, Nullable\<Guid\>, Nullable\<int\>, string, CancellationToken\) Method

Lists the jobs and the workflows of every account, newest first: account, script, machine, state, times and error type\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetAsync(System.Nullable<int> state=null, System.Nullable<System.Guid> nodeId=null, System.Nullable<int> take=null, string? key=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeAdminJobsController.GetAsync(System.Nullable_int_,System.Nullable_System.Guid_,System.Nullable_int_,string,System.Threading.CancellationToken).state'></a>

`state` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

Only jobs and workflows in this state, a [DiGi\.Node\.Enums\.NodeJobStatus](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobstatus 'DiGi\.Node\.Enums\.NodeJobStatus') number; the workflow states share the numbers, and a state no workflow has gives none\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminJobsController.GetAsync(System.Nullable_int_,System.Nullable_System.Guid_,System.Nullable_int_,string,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

Only jobs and workflows of this machine\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminJobsController.GetAsync(System.Nullable_int_,System.Nullable_System.Guid_,System.Nullable_int_,string,System.Threading.CancellationToken).take'></a>

`take` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The largest number of jobs, and of workflows, to return\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminJobsController.GetAsync(System.Nullable_int_,System.Nullable_System.Guid_,System.Nullable_int_,string,System.Threading.CancellationToken).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The operator key, in the header `key`\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminJobsController.GetAsync(System.Nullable_int_,System.Nullable_System.Guid_,System.Nullable_int_,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeAdminJobsResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeadminjobsresult 'DiGi\.Node\.Classes\.NodeAdminJobsResult'); 400 for a state that is none; 401 without the operator key; 503 when the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminKeyAttribute'></a>

## NodeAdminKeyAttribute Class

Refuses a request to an operator route without a valid `key` header before its body is read \(`Coding - WebAPI Simple Authorization.md`\)\.

The check inside each action comes only after the body was read and parsed, up to about 70 MB for a package. It stays there, so a controller without this attribute still refuses.

```csharp
public sealed class NodeAdminKeyAttribute : System.Attribute, Microsoft.AspNetCore.Mvc.Filters.IAuthorizationFilter, Microsoft.AspNetCore.Mvc.Filters.IFilterMetadata
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [System\.Attribute](https://learn.microsoft.com/en-us/dotnet/api/system.attribute 'System\.Attribute') → NodeAdminKeyAttribute

Implements [Microsoft\.AspNetCore\.Mvc\.Filters\.IAuthorizationFilter](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.filters.iauthorizationfilter 'Microsoft\.AspNetCore\.Mvc\.Filters\.IAuthorizationFilter'), [Microsoft\.AspNetCore\.Mvc\.Filters\.IFilterMetadata](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.filters.ifiltermetadata 'Microsoft\.AspNetCore\.Mvc\.Filters\.IFilterMetadata')
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeAdminKeyAttribute.OnAuthorization(Microsoft.AspNetCore.Mvc.Filters.AuthorizationFilterContext)'></a>

## NodeAdminKeyAttribute\.OnAuthorization\(AuthorizationFilterContext\) Method

Answers 401 when the key of the request does not open the operator routes\. The key that was sent is never logged\.

```csharp
public void OnAuthorization(Microsoft.AspNetCore.Mvc.Filters.AuthorizationFilterContext context);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeAdminKeyAttribute.OnAuthorization(Microsoft.AspNetCore.Mvc.Filters.AuthorizationFilterContext).context'></a>

`context` [Microsoft\.AspNetCore\.Mvc\.Filters\.AuthorizationFilterContext](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.filters.authorizationfiltercontext 'Microsoft\.AspNetCore\.Mvc\.Filters\.AuthorizationFilterContext')

The request, before its body is bound\.

Implements [OnAuthorization\(AuthorizationFilterContext\)](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.filters.iauthorizationfilter.onauthorization#microsoft-aspnetcore-mvc-filters-iauthorizationfilter-onauthorization(microsoft-aspnetcore-mvc-filters-authorizationfiltercontext) 'Microsoft\.AspNetCore\.Mvc\.Filters\.IAuthorizationFilter\.OnAuthorization\(Microsoft\.AspNetCore\.Mvc\.Filters\.AuthorizationFilterContext\)')

<a name='DiGi.Node.WebAPI.Classes.NodeAdminNodesController'></a>

## NodeAdminNodesController Class

The machines of the service for the operator \(`node/admin/nodes`, 04, operator routes, D92\) and the clearing of a dispute mark \(07 §6\)\.

Operator only: the `key` header of `NodeAdmin.json` decides, and a user session, a personal access token, a machine session or a job token opens nothing here. The routes work while the node features are off and while the service is stopped.

```csharp
public class NodeAdminNodesController : DiGi.WebAPI.Classes.WebAPIController
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.AspNetCore\.Mvc\.ControllerBase](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase 'Microsoft\.AspNetCore\.Mvc\.ControllerBase') → [DiGi\.WebAPI\.Classes\.WebAPIController](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.webapicontroller 'DiGi\.WebAPI\.Classes\.WebAPIController') → NodeAdminNodesController
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeAdminNodesController.NodeAdminNodesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider)'></a>

## NodeAdminNodesController\(NodeServiceState, NodePostgreSQLConverter, NodeSettingCache, NodeAdminConfiguration, NodeHeartbeatSignal, TimeProvider\) Constructor

Initializes a new instance of the [NodeAdminNodesController](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeAdminNodesController 'DiGi\.Node\.WebAPI\.Classes\.NodeAdminNodesController') class\.

```csharp
public NodeAdminNodesController(DiGi.Node.WebAPI.Classes.NodeServiceState nodeServiceState, DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodeSettingCache nodeSettingCache, DiGi.Node.WebAPI.Classes.NodeAdminConfiguration nodeAdminConfiguration, DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal nodeHeartbeatSignal, System.TimeProvider timeProvider);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeAdminNodesController.NodeAdminNodesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider).nodeServiceState'></a>

`nodeServiceState` [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState')

The settings of the running service\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminNodesController.NodeAdminNodesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminNodesController.NodeAdminNodesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider).nodeSettingCache'></a>

`nodeSettingCache` [NodeSettingCache](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeSettingCache 'DiGi\.Node\.WebAPI\.Classes\.NodeSettingCache')

The settings for everybody, kept in memory\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminNodesController.NodeAdminNodesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider).nodeAdminConfiguration'></a>

`nodeAdminConfiguration` [NodeAdminConfiguration](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeAdminConfiguration 'DiGi\.Node\.WebAPI\.Classes\.NodeAdminConfiguration')

The key of the operator routes\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminNodesController.NodeAdminNodesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider).nodeHeartbeatSignal'></a>

`nodeHeartbeatSignal` [NodeHeartbeatSignal](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal 'DiGi\.Node\.WebAPI\.Classes\.NodeHeartbeatSignal')

The held heartbeats, which count as hearing from a machine\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminNodesController.NodeAdminNodesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock of the service\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeAdminNodesController.ClearDisputeAsync(System.Guid,System.Text.Json.Nodes.JsonObject,string,System.Threading.CancellationToken)'></a>

## NodeAdminNodesController\.ClearDisputeAsync\(Guid, JsonObject, string, CancellationToken\) Method

Clears the dispute mark of a machine, the third one within 30 days included, and tells its owners \(07 §6\)\. A machine without a mark answers 200 and nobody is told\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> ClearDisputeAsync(System.Guid id, System.Text.Json.Nodes.JsonObject? jsonObject, string? key=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeAdminNodesController.ClearDisputeAsync(System.Guid,System.Text.Json.Nodes.JsonObject,string,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminNodesController.ClearDisputeAsync(System.Guid,System.Text.Json.Nodes.JsonObject,string,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body, a [DiGi\.Node\.Classes\.NodeReasonRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodereasonrequest 'DiGi\.Node\.Classes\.NodeReasonRequest')\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminNodesController.ClearDisputeAsync(System.Guid,System.Text.Json.Nodes.JsonObject,string,System.Threading.CancellationToken).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The operator key, in the header `key`\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminNodesController.ClearDisputeAsync(System.Guid,System.Text.Json.Nodes.JsonObject,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeAdminActionResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeadminactionresult 'DiGi\.Node\.Classes\.NodeAdminActionResult') whose machine count is 1 when a mark was cleared; 400 without a usable reason; 401 without the operator key; 404 for no machine or a removed one; 503 when the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminNodesController.Denied()'></a>

## NodeAdminNodesController\.Denied\(\) Method

Answers a request without a valid operator key\. The key that was sent is never logged\.

```csharp
private DiGi.Node.WebAPI.Classes.NodeErrorContentResult Denied();
```

#### Returns
[NodeErrorContentResult](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeErrorContentResult 'DiGi\.Node\.WebAPI\.Classes\.NodeErrorContentResult')  
A 401\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminNodesController.GetAsync(string,System.Threading.CancellationToken)'></a>

## NodeAdminNodesController\.GetAsync\(string, CancellationToken\) Method

Lists every machine that was not removed: its name, owners, derived status, tray version, the time it was last heard from, and the dispute mark with its evidence\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetAsync(string? key=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeAdminNodesController.GetAsync(string,System.Threading.CancellationToken).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The operator key, in the header `key`\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminNodesController.GetAsync(string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeAdminNodesResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeadminnodesresult 'DiGi\.Node\.Classes\.NodeAdminNodesResult'); 401 without the operator key; 503 when the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminPackagesController'></a>

## NodeAdminPackagesController Class

The packages of the service for the operator: their list \(`GET node/admin/packages`, 04, operator routes, D92\), the publishing of system packages \(`POST node/admin/packages`, 06 §7\) and the withdrawal of a package \(`POST node/admin/packages/{id}/disable`\)\.

Operator only: the `key` header of `NodeAdmin.json` decides, and a user session, a personal access token, a machine session or a job token opens nothing here. The key is not what makes a package trusted: the route checks the signature of a release key over the exact bytes of `manifest.json`, every file hash and every path, so a stolen operator key uploads nothing a machine would run.

```csharp
public class NodeAdminPackagesController : DiGi.WebAPI.Classes.WebAPIController
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.AspNetCore\.Mvc\.ControllerBase](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase 'Microsoft\.AspNetCore\.Mvc\.ControllerBase') → [DiGi\.WebAPI\.Classes\.WebAPIController](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.webapicontroller 'DiGi\.WebAPI\.Classes\.WebAPIController') → NodeAdminPackagesController
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeAdminPackagesController.NodeAdminPackagesController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,System.TimeProvider)'></a>

## NodeAdminPackagesController\(NodePostgreSQLConverter, NodeAdminConfiguration, TimeProvider\) Constructor

Initializes a new instance of the [NodeAdminPackagesController](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeAdminPackagesController 'DiGi\.Node\.WebAPI\.Classes\.NodeAdminPackagesController') class\.

```csharp
public NodeAdminPackagesController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodeAdminConfiguration nodeAdminConfiguration, System.TimeProvider timeProvider);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeAdminPackagesController.NodeAdminPackagesController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,System.TimeProvider).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminPackagesController.NodeAdminPackagesController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,System.TimeProvider).nodeAdminConfiguration'></a>

`nodeAdminConfiguration` [NodeAdminConfiguration](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeAdminConfiguration 'DiGi\.Node\.WebAPI\.Classes\.NodeAdminConfiguration')

The key of the operator routes and the release keys\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminPackagesController.NodeAdminPackagesController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,System.TimeProvider).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeAdminPackagesController.Denied()'></a>

## NodeAdminPackagesController\.Denied\(\) Method

Answers a request without a valid operator key\. The key that was sent is never logged\.

```csharp
private DiGi.Node.WebAPI.Classes.NodeErrorContentResult Denied();
```

#### Returns
[NodeErrorContentResult](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeErrorContentResult 'DiGi\.Node\.WebAPI\.Classes\.NodeErrorContentResult')  
A 401\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminPackagesController.DisableAsync(System.Guid,System.Text.Json.Nodes.JsonObject,string,System.Threading.CancellationToken)'></a>

## NodeAdminPackagesController\.DisableAsync\(Guid, JsonObject, string, CancellationToken\) Method

Withdraws a package \(05, the table `node.package`\): it can no longer be queued or claimed and its waiting jobs are cancelled by the next pass of the sweep, while its running jobs still finish\. `POST node/admin/packages/{id}/stop` is the other way, which ends them too\.

A package that is already withdrawn answers 200.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> DisableAsync(System.Guid id, System.Text.Json.Nodes.JsonObject? jsonObject, string? key=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeAdminPackagesController.DisableAsync(System.Guid,System.Text.Json.Nodes.JsonObject,string,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The package\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminPackagesController.DisableAsync(System.Guid,System.Text.Json.Nodes.JsonObject,string,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body, a [DiGi\.Node\.Classes\.NodeReasonRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodereasonrequest 'DiGi\.Node\.Classes\.NodeReasonRequest')\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminPackagesController.DisableAsync(System.Guid,System.Text.Json.Nodes.JsonObject,string,System.Threading.CancellationToken).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The operator key, in the header `key`\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminPackagesController.DisableAsync(System.Guid,System.Text.Json.Nodes.JsonObject,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeAdminActionResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeadminactionresult 'DiGi\.Node\.Classes\.NodeAdminActionResult') that counts no job, because none is ended here; 400 without a usable reason; 401 without the operator key; 404 for no such package; 503 when the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminPackagesController.GetAsync(string,System.Threading.CancellationToken)'></a>

## NodeAdminPackagesController\.GetAsync\(string, CancellationToken\) Method

Lists every package: the system packages and those of accounts, the withdrawn ones too, ordered by name and then the newest first\. Each carries its id, name, version, SHA\-256, trust, owner, time of publishing and the times it was withdrawn and stopped, and nothing of the package itself\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetAsync(string? key=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeAdminPackagesController.GetAsync(string,System.Threading.CancellationToken).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The operator key, in the header `key`\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminPackagesController.GetAsync(string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeAdminPackagesResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeadminpackagesresult 'DiGi\.Node\.Classes\.NodeAdminPackagesResult'); 401 without the operator key; 503 when the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminPackagesController.PostAsync(System.Text.Json.Nodes.JsonObject,string,System.Threading.CancellationToken)'></a>

## NodeAdminPackagesController\.PostAsync\(JsonObject, string, CancellationToken\) Method

Publishes a system package: the ZIP, as Base64, and the signature of a release key over the bytes of its `manifest.json` exactly as they lie in the ZIP \(D6\)\. The route checks the size \(50 MiB\), the signature against the release keys of `NodeAdmin.json`, the manifest and its canonical form, every file path, size and SHA\-256, the runtime API and the capabilities, and stores the ZIP under its SHA\-256 with the received manifest bytes\.

The same ZIP again answers 200 with the package it already is. A name and version that exist with another ZIP answer 409. Without release keys in the configuration every package is refused.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> PostAsync(System.Text.Json.Nodes.JsonObject? jsonObject, string? key=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeAdminPackagesController.PostAsync(System.Text.Json.Nodes.JsonObject,string,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body, a [DiGi\.Node\.Classes\.NodePackagePublishRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepackagepublishrequest 'DiGi\.Node\.Classes\.NodePackagePublishRequest')\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminPackagesController.PostAsync(System.Text.Json.Nodes.JsonObject,string,System.Threading.CancellationToken).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The operator key, in the header `key`\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminPackagesController.PostAsync(System.Text.Json.Nodes.JsonObject,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodePackagePublishResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepackagepublishresult 'DiGi\.Node\.Classes\.NodePackagePublishResult'); 400 for an invalid body, a signature that no release key made, or a package that breaks a rule \(the message names it\); 401 without the operator key; 409 for a name and version that exist with other content; 413 for a package over 50 MiB; 503 when the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminPackagesController.TooLarge()'></a>

## NodeAdminPackagesController\.TooLarge\(\) Method

Answers a package over the size of a system package\.

```csharp
private static DiGi.Node.WebAPI.Classes.NodeErrorContentResult TooLarge();
```

#### Returns
[NodeErrorContentResult](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeErrorContentResult 'DiGi\.Node\.WebAPI\.Classes\.NodeErrorContentResult')  
A 413\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminSettingsController'></a>

## NodeAdminSettingsController Class

The settings routes of the operator \(`node/admin/settings`, 24 §6\): the list with the values for everybody and, for one account, its values, and the change of one value\.

Operator only: the `key` header of `NodeAdmin.json` decides, and a user session, a personal access token or a machine session opens nothing here. They work while the node features are off or stopped, because the operator needs them then.

```csharp
public class NodeAdminSettingsController : DiGi.WebAPI.Classes.WebAPIController
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.AspNetCore\.Mvc\.ControllerBase](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase 'Microsoft\.AspNetCore\.Mvc\.ControllerBase') → [DiGi\.WebAPI\.Classes\.WebAPIController](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.webapicontroller 'DiGi\.WebAPI\.Classes\.WebAPIController') → NodeAdminSettingsController
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeAdminSettingsController.NodeAdminSettingsController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.Interfaces.IUserDirectory)'></a>

## NodeAdminSettingsController\(NodePostgreSQLConverter, NodeAdminConfiguration, NodeSettingCache, IUserDirectory\) Constructor

Initializes a new instance of the [NodeAdminSettingsController](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeAdminSettingsController 'DiGi\.Node\.WebAPI\.Classes\.NodeAdminSettingsController') class\.

```csharp
public NodeAdminSettingsController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodeAdminConfiguration nodeAdminConfiguration, DiGi.Node.WebAPI.Classes.NodeSettingCache nodeSettingCache, DiGi.Node.Interfaces.IUserDirectory? userDirectory=null);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeAdminSettingsController.NodeAdminSettingsController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.Interfaces.IUserDirectory).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminSettingsController.NodeAdminSettingsController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.Interfaces.IUserDirectory).nodeAdminConfiguration'></a>

`nodeAdminConfiguration` [NodeAdminConfiguration](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeAdminConfiguration 'DiGi\.Node\.WebAPI\.Classes\.NodeAdminConfiguration')

The key of the operator routes\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminSettingsController.NodeAdminSettingsController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.Interfaces.IUserDirectory).nodeSettingCache'></a>

`nodeSettingCache` [NodeSettingCache](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeSettingCache 'DiGi\.Node\.WebAPI\.Classes\.NodeSettingCache')

The settings for everybody, kept in memory\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminSettingsController.NodeAdminSettingsController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.Interfaces.IUserDirectory).userDirectory'></a>

`userDirectory` [DiGi\.Node\.Interfaces\.IUserDirectory](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.iuserdirectory 'DiGi\.Node\.Interfaces\.IUserDirectory')

The accounts of the platform; null on a host without the user extension\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeAdminSettingsController.AccountAsync(int,System.Threading.CancellationToken)'></a>

## NodeAdminSettingsController\.AccountAsync\(int, CancellationToken\) Method

Looks an account up for a route of this controller\.

```csharp
private System.Threading.Tasks.Task<(DiGi.Node.Classes.NodeUser? NodeUser,DiGi.Node.WebAPI.Classes.NodeErrorContentResult? NodeErrorContentResult)> AccountAsync(int userId, System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeAdminSettingsController.AccountAsync(int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminSettingsController.AccountAsync(int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[NodeErrorContentResult](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeErrorContentResult 'DiGi\.Node\.WebAPI\.Classes\.NodeErrorContentResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The account, or the refusal: 404 for an account that does not exist, 503 when the accounts cannot be read\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminSettingsController.Denied()'></a>

## NodeAdminSettingsController\.Denied\(\) Method

Answers a request without a valid operator key\. The key that was sent is never logged\.

```csharp
private DiGi.Node.WebAPI.Classes.NodeErrorContentResult Denied();
```

#### Returns
[NodeErrorContentResult](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeErrorContentResult 'DiGi\.Node\.WebAPI\.Classes\.NodeErrorContentResult')  
A 401\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminSettingsController.GetAsync(System.Nullable_int_,string,System.Threading.CancellationToken)'></a>

## NodeAdminSettingsController\.GetAsync\(Nullable\<int\>, string, CancellationToken\) Method

Lists every setting that a route can change, with its default, its range and the value for everybody and, with [userId](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeAdminSettingsController.GetAsync(System.Nullable_int_,string,System.Threading.CancellationToken).userId 'DiGi\.Node\.WebAPI\.Classes\.NodeAdminSettingsController\.GetAsync\(System\.Nullable\<int\>, string, System\.Threading\.CancellationToken\)\.userId'), the values for that account and what it uses \(24 §6\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetAsync(System.Nullable<int> userId=null, string? key=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeAdminSettingsController.GetAsync(System.Nullable_int_,string,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The account whose values are wanted, or nothing for the values for everybody\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminSettingsController.GetAsync(System.Nullable_int_,string,System.Threading.CancellationToken).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The operator key, in the header `key`\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminSettingsController.GetAsync(System.Nullable_int_,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeSettingsResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodesettingsresult 'DiGi\.Node\.Classes\.NodeSettingsResult'); 401 without the operator key; 404 for an account that does not exist; 503 when the database or the accounts do not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminSettingsController.PostAsync(System.Text.Json.Nodes.JsonObject,string,System.Threading.CancellationToken)'></a>

## NodeAdminSettingsController\.PostAsync\(JsonObject, string, CancellationToken\) Method

Sets one value for everybody or, with `UserId`, for one account, or resets it with `Value: null` \(24 §6\)\. A value outside the range, a pair of settings that would disagree and a missing reason are refused; a shorter retention starts after seven days \(24 §7\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> PostAsync(System.Text.Json.Nodes.JsonObject? jsonObject, string? key=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeAdminSettingsController.PostAsync(System.Text.Json.Nodes.JsonObject,string,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body, a [DiGi\.Node\.Classes\.NodeAdminSettingRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeadminsettingrequest 'DiGi\.Node\.Classes\.NodeAdminSettingRequest'); its `Value` must be there, and `null` resets\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminSettingsController.PostAsync(System.Text.Json.Nodes.JsonObject,string,System.Threading.CancellationToken).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The operator key, in the header `key`\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminSettingsController.PostAsync(System.Text.Json.Nodes.JsonObject,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with the [DiGi\.Node\.Classes\.NodeSettingResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodesettingresult 'DiGi\.Node\.Classes\.NodeSettingResult') as it counts now for the account or for everybody; 400 for an invalid body, a value outside the range \(naming it\), a missing reason or a level the setting does not have; 401 without the operator key; 404 for an unknown setting or account; 409 for values that would disagree \(naming both\); 503 when the database or the accounts do not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminStopController'></a>

## NodeAdminStopController Class

"Stop now" and its end \(`node/admin/stop`, `node/admin/resume`, `node/admin/packages/{id}/stop`, 04 §5\.1, D93\)\.

Operator only: the `key` header of `NodeAdmin.json` decides, and a user session, a personal access token, a machine session or a job token opens nothing here. The routes work while the node features are off or stopped, because the operator needs them then. Every action is logged with its reason, never with the key.

```csharp
public class NodeAdminStopController : DiGi.WebAPI.Classes.WebAPIController
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.AspNetCore\.Mvc\.ControllerBase](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase 'Microsoft\.AspNetCore\.Mvc\.ControllerBase') → [DiGi\.WebAPI\.Classes\.WebAPIController](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.webapicontroller 'DiGi\.WebAPI\.Classes\.WebAPIController') → NodeAdminStopController
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeAdminStopController.NodeAdminStopController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace)'></a>

## NodeAdminStopController\(NodePostgreSQLConverter, NodeAdminConfiguration, NodeHeartbeatSignal, NodeStartupGrace\) Constructor

Initializes a new instance of the [NodeAdminStopController](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeAdminStopController 'DiGi\.Node\.WebAPI\.Classes\.NodeAdminStopController') class\.

```csharp
public NodeAdminStopController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodeAdminConfiguration nodeAdminConfiguration, DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal nodeHeartbeatSignal, DiGi.Node.PostgreSQL.Classes.NodeStartupGrace nodeStartupGrace);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeAdminStopController.NodeAdminStopController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminStopController.NodeAdminStopController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace).nodeAdminConfiguration'></a>

`nodeAdminConfiguration` [NodeAdminConfiguration](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeAdminConfiguration 'DiGi\.Node\.WebAPI\.Classes\.NodeAdminConfiguration')

The key of the operator routes\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminStopController.NodeAdminStopController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace).nodeHeartbeatSignal'></a>

`nodeHeartbeatSignal` [NodeHeartbeatSignal](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal 'DiGi\.Node\.WebAPI\.Classes\.NodeHeartbeatSignal')

The signal that wakes a held heartbeat\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminStopController.NodeAdminStopController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace).nodeStartupGrace'></a>

`nodeStartupGrace` [DiGi\.Node\.PostgreSQL\.Classes\.NodeStartupGrace](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodestartupgrace 'DiGi\.Node\.PostgreSQL\.Classes\.NodeStartupGrace')

The grace after a start of the service, which an end of the stop starts anew\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeAdminStopController.Denied()'></a>

## NodeAdminStopController\.Denied\(\) Method

Answers a request without a valid operator key\. The key that was sent is never logged\.

```csharp
private DiGi.Node.WebAPI.Classes.NodeErrorContentResult Denied();
```

#### Returns
[NodeErrorContentResult](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeErrorContentResult 'DiGi\.Node\.WebAPI\.Classes\.NodeErrorContentResult')  
A 401\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminStopController.Failure(DiGi.Node.PostgreSQL.Classes.NodeStopResult)'></a>

## NodeAdminStopController\.Failure\(NodeStopResult\) Method

Turns the outcome of a stop that did not happen into its answer\. A repeat is no failure \(04 §1\)\.

```csharp
private static DiGi.Node.WebAPI.Classes.NodeErrorContentResult? Failure(DiGi.Node.PostgreSQL.Classes.NodeStopResult nodeStopResult);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeAdminStopController.Failure(DiGi.Node.PostgreSQL.Classes.NodeStopResult).nodeStopResult'></a>

`nodeStopResult` [DiGi\.Node\.PostgreSQL\.Classes\.NodeStopResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodestopresult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeStopResult')

What the database answered\.

#### Returns
[NodeErrorContentResult](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeErrorContentResult 'DiGi\.Node\.WebAPI\.Classes\.NodeErrorContentResult')  
The answer for a refusal, or null when the stop is done or was already done\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminStopController.Reason(System.Text.Json.Nodes.JsonObject)'></a>

## NodeAdminStopController\.Reason\(JsonObject\) Method

Reads the reason of an action out of its body\.

```csharp
private (string? Reason,DiGi.Node.WebAPI.Classes.NodeErrorContentResult? NodeErrorContentResult) Reason(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeAdminStopController.Reason(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body as it arrived\.

#### Returns
[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[NodeErrorContentResult](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeErrorContentResult 'DiGi\.Node\.WebAPI\.Classes\.NodeErrorContentResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')  
The reason, or the refusal: 400 for a body that is not JSON or holds no usable reason\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminStopController.ResumeAsync(System.Text.Json.Nodes.JsonObject,string,System.Threading.CancellationToken)'></a>

## NodeAdminStopController\.ResumeAsync\(JsonObject, string, CancellationToken\) Method

Ends the stop of everything \(04 §5\.1\): waiting jobs can be claimed again, after the startup grace that starts anew\. A repeat while nothing is stopped answers 200 and changes nothing\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> ResumeAsync(System.Text.Json.Nodes.JsonObject? jsonObject, string? key=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeAdminStopController.ResumeAsync(System.Text.Json.Nodes.JsonObject,string,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body, a [DiGi\.Node\.Classes\.NodeReasonRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodereasonrequest 'DiGi\.Node\.Classes\.NodeReasonRequest'); its reason is required\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminStopController.ResumeAsync(System.Text.Json.Nodes.JsonObject,string,System.Threading.CancellationToken).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The operator key, in the header `key`\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminStopController.ResumeAsync(System.Text.Json.Nodes.JsonObject,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeAdminActionResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeadminactionresult 'DiGi\.Node\.Classes\.NodeAdminActionResult'); 400 for an invalid body or a missing, blank or too long reason; 401 without the operator key; 503 when the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminStopController.StopAsync(System.Text.Json.Nodes.JsonObject,string,System.Threading.CancellationToken)'></a>

## NodeAdminStopController\.StopAsync\(JsonObject, string, CancellationToken\) Method

"Stop now, everything" \(04 §5\.1\): stores the stop, so it survives a restart, and ends every `Claimed`, `Running`, `CancelRequested` and `Interrupted` job in one step as `Canceled` with the reason `StoppedByOperator`\. A result that arrives later is refused with 409, a held heartbeat is answered at once, and the tray ends the worker without the grace period\. Waiting jobs wait until the stop is ended\. A repeat while the stop is open answers 200 and ends nothing\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> StopAsync(System.Text.Json.Nodes.JsonObject? jsonObject, string? key=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeAdminStopController.StopAsync(System.Text.Json.Nodes.JsonObject,string,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body, a [DiGi\.Node\.Classes\.NodeReasonRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodereasonrequest 'DiGi\.Node\.Classes\.NodeReasonRequest'); its reason is required\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminStopController.StopAsync(System.Text.Json.Nodes.JsonObject,string,System.Threading.CancellationToken).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The operator key, in the header `key`\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminStopController.StopAsync(System.Text.Json.Nodes.JsonObject,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeAdminActionResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeadminactionresult 'DiGi\.Node\.Classes\.NodeAdminActionResult') that counts the jobs ended; 400 for an invalid body or a missing, blank or too long reason; 401 without the operator key; 503 when the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminStopController.StopPackageAsync(System.Guid,System.Text.Json.Nodes.JsonObject,string,System.Threading.CancellationToken)'></a>

## NodeAdminStopController\.StopPackageAsync\(Guid, JsonObject, string, CancellationToken\) Method

"Stop now, one package" \(04 §5\.1\): withdraws the package and ends each of its jobs that is not finished, waiting ones included, in one step as `Canceled` with the reason `StoppedByOperator`\. The jobs of other packages run on, and a result of an ended job is refused with 409\. A repeat answers 200 and ends nothing\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> StopPackageAsync(System.Guid id, System.Text.Json.Nodes.JsonObject? jsonObject, string? key=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeAdminStopController.StopPackageAsync(System.Guid,System.Text.Json.Nodes.JsonObject,string,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The package\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminStopController.StopPackageAsync(System.Guid,System.Text.Json.Nodes.JsonObject,string,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body, a [DiGi\.Node\.Classes\.NodeReasonRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodereasonrequest 'DiGi\.Node\.Classes\.NodeReasonRequest'); its reason is required\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminStopController.StopPackageAsync(System.Guid,System.Text.Json.Nodes.JsonObject,string,System.Threading.CancellationToken).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The operator key, in the header `key`\.

<a name='DiGi.Node.WebAPI.Classes.NodeAdminStopController.StopPackageAsync(System.Guid,System.Text.Json.Nodes.JsonObject,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeAdminActionResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeadminactionresult 'DiGi\.Node\.Classes\.NodeAdminActionResult') that counts the jobs ended; 400 for an invalid body or a missing, blank or too long reason; 401 without the operator key; 404 for a package that does not exist; 503 when the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactDisk'></a>

## NodeArtifactDisk Class

Measures the disk of the artifact folder \(18 §4\.6\)\. A host may register its own, for example for a folder on a network drive\.

```csharp
public class NodeArtifactDisk
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeArtifactDisk
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactDisk.Space(string)'></a>

## NodeArtifactDisk\.Space\(string\) Method

Gets the free space and the size of the disk a folder lies on\.

```csharp
public virtual System.Nullable<(long FreeBytes,long TotalBytes)> Space(string directory);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactDisk.Space(string).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The full path of the folder, which need not exist yet\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
Both in bytes, or null when they cannot be read; nothing is stored then\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartReceipt'></a>

## NodeArtifactPartReceipt Class

What became of the body of a part\.

```csharp
public class NodeArtifactPartReceipt
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeArtifactPartReceipt
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartReceipt.NodeArtifactPartReceipt(DiGi.Node.PostgreSQL.Classes.NodeArtifactPart,string,bool)'></a>

## NodeArtifactPartReceipt\(NodeArtifactPart, string, bool\) Constructor

Initializes a new instance of the [NodeArtifactPartReceipt](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeArtifactPartReceipt 'DiGi\.Node\.WebAPI\.Classes\.NodeArtifactPartReceipt') class\.

```csharp
public NodeArtifactPartReceipt(DiGi.Node.PostgreSQL.Classes.NodeArtifactPart? nodeArtifactPart, string? message=null, bool isTooLarge=false);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartReceipt.NodeArtifactPartReceipt(DiGi.Node.PostgreSQL.Classes.NodeArtifactPart,string,bool).nodeArtifactPart'></a>

`nodeArtifactPart` [DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactPart](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodeartifactpart 'DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactPart')

The part, or null when it was refused\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartReceipt.NodeArtifactPartReceipt(DiGi.Node.PostgreSQL.Classes.NodeArtifactPart,string,bool).message'></a>

`message` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Why it was refused, or null\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartReceipt.NodeArtifactPartReceipt(DiGi.Node.PostgreSQL.Classes.NodeArtifactPart,string,bool).isTooLarge'></a>

`isTooLarge` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The answer whether it was refused for its size\.
### Properties

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartReceipt.IsTooLarge'></a>

## NodeArtifactPartReceipt\.IsTooLarge Property

Gets the answer whether it was refused for its size\.

```csharp
public bool IsTooLarge { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartReceipt.Message'></a>

## NodeArtifactPartReceipt\.Message Property

Gets why it was refused, or null\.

```csharp
public string? Message { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartReceipt.NodeArtifactPart'></a>

## NodeArtifactPartReceipt\.NodeArtifactPart Property

Gets the part, or null when it was refused\.

```csharp
public DiGi.Node.PostgreSQL.Classes.NodeArtifactPart? NodeArtifactPart { get; }
```

#### Property Value
[DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactPart](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodeartifactpart 'DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactPart')

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartStream'></a>

## NodeArtifactPartStream Class

Passes the body of a part through to its reader and on the way writes it to a file, counts it and hashes it, so a part is received, stored and unpacked in one pass without being kept in memory \(18 §4\.2\)\.

```csharp
public sealed class NodeArtifactPartStream : System.IO.Stream
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [System\.MarshalByRefObject](https://learn.microsoft.com/en-us/dotnet/api/system.marshalbyrefobject 'System\.MarshalByRefObject') → [System\.IO\.Stream](https://learn.microsoft.com/en-us/dotnet/api/system.io.stream 'System\.IO\.Stream') → NodeArtifactPartStream
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.NodeArtifactPartStream(System.IO.Stream,System.IO.Stream,long)'></a>

## NodeArtifactPartStream\(Stream, Stream, long\) Constructor

Initializes a new instance of the [NodeArtifactPartStream](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeArtifactPartStream 'DiGi\.Node\.WebAPI\.Classes\.NodeArtifactPartStream') class\.

```csharp
public NodeArtifactPartStream(System.IO.Stream stream_Source, System.IO.Stream stream_Target, long maxBytes);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.NodeArtifactPartStream(System.IO.Stream,System.IO.Stream,long).stream_Source'></a>

`stream_Source` [System\.IO\.Stream](https://learn.microsoft.com/en-us/dotnet/api/system.io.stream 'System\.IO\.Stream')

The body, which is left open\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.NodeArtifactPartStream(System.IO.Stream,System.IO.Stream,long).stream_Target'></a>

`stream_Target` [System\.IO\.Stream](https://learn.microsoft.com/en-us/dotnet/api/system.io.stream 'System\.IO\.Stream')

The file, which is left open\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.NodeArtifactPartStream(System.IO.Stream,System.IO.Stream,long).maxBytes'></a>

`maxBytes` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The most bytes that are taken\.
### Properties

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.CanRead'></a>

## NodeArtifactPartStream\.CanRead Property

When overridden in a derived class, gets a value indicating whether the current stream supports reading\.

```csharp
public override bool CanRead { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.CanSeek'></a>

## NodeArtifactPartStream\.CanSeek Property

When overridden in a derived class, gets a value indicating whether the current stream supports seeking\.

```csharp
public override bool CanSeek { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.CanWrite'></a>

## NodeArtifactPartStream\.CanWrite Property

When overridden in a derived class, gets a value indicating whether the current stream supports writing\.

```csharp
public override bool CanWrite { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.Count'></a>

## NodeArtifactPartStream\.Count Property

Gets the number of bytes that passed\.

```csharp
public long Count { get; private set; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.IsTooLarge'></a>

## NodeArtifactPartStream\.IsTooLarge Property

Gets the answer whether there was more than allowed; reading ends there\.

```csharp
public bool IsTooLarge { get; private set; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.LastBytes'></a>

## NodeArtifactPartStream\.LastBytes Property

Gets the last four bytes as a number\. In a complete gzip stream they are its uncompressed size \(RFC 1952 §2\.3\.1\)\.

```csharp
public uint LastBytes { get; }
```

#### Property Value
[System\.UInt32](https://learn.microsoft.com/en-us/dotnet/api/system.uint32 'System\.UInt32')

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.Length'></a>

## NodeArtifactPartStream\.Length Property

When overridden in a derived class, gets the length in bytes of the stream\.

```csharp
public override long Length { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

#### Exceptions

[System\.NotSupportedException](https://learn.microsoft.com/en-us/dotnet/api/system.notsupportedexception 'System\.NotSupportedException')  
A class derived from [Stream](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/Stream 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/Stream') does not support seeking\.

[System\.ObjectDisposedException](https://learn.microsoft.com/en-us/dotnet/api/system.objectdisposedexception 'System\.ObjectDisposedException')  
Methods were called after the stream was closed\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.Position'></a>

## NodeArtifactPartStream\.Position Property

When overridden in a derived class, gets or sets the position within the current stream\.

```csharp
public override long Position { get; set; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

#### Exceptions

[System\.IO\.IOException](https://learn.microsoft.com/en-us/dotnet/api/system.io.ioexception 'System\.IO\.IOException')  
An I/O error occurs\.

[System\.NotSupportedException](https://learn.microsoft.com/en-us/dotnet/api/system.notsupportedexception 'System\.NotSupportedException')  
The stream does not support seeking\.

[System\.ObjectDisposedException](https://learn.microsoft.com/en-us/dotnet/api/system.objectdisposedexception 'System\.ObjectDisposedException')  
Methods were called after the stream was closed\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.Dispose(bool)'></a>

## NodeArtifactPartStream\.Dispose\(bool\) Method

Releases the unmanaged resources used by the [System\.IO\.Stream](https://learn.microsoft.com/en-us/dotnet/api/system.io.stream 'System\.IO\.Stream') and optionally releases the managed resources\.

```csharp
protected override void Dispose(bool disposing);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.Dispose(bool).disposing'></a>

`disposing` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

[true](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') to release both managed and unmanaged resources; [false](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') to release only unmanaged resources\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.Flush()'></a>

## NodeArtifactPartStream\.Flush\(\) Method

When overridden in a derived class, clears all buffers for this stream and causes any buffered data to be written to the underlying device\.

```csharp
public override void Flush();
```

#### Exceptions

[System\.IO\.IOException](https://learn.microsoft.com/en-us/dotnet/api/system.io.ioexception 'System\.IO\.IOException')  
An I/O error occurs\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.Read(byte[],int,int)'></a>

## NodeArtifactPartStream\.Read\(byte\[\], int, int\) Method

When overridden in a derived class, reads a sequence of bytes from the current stream and advances the position within the stream by the number of bytes read\.

```csharp
public override int Read(byte[] buffer, int offset, int count);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.Read(byte[],int,int).buffer'></a>

`buffer` [System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

An array of bytes\. When this method returns, the buffer contains the specified byte array with the values between [offset](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.Read(byte[],int,int).offset 'DiGi\.Node\.WebAPI\.Classes\.NodeArtifactPartStream\.Read\(byte\[\], int, int\)\.offset') and \([offset](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.Read(byte[],int,int).offset 'DiGi\.Node\.WebAPI\.Classes\.NodeArtifactPartStream\.Read\(byte\[\], int, int\)\.offset') \+ [count](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.Read(byte[],int,int).count 'DiGi\.Node\.WebAPI\.Classes\.NodeArtifactPartStream\.Read\(byte\[\], int, int\)\.count') \- 1\) replaced by the bytes read from the current source\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.Read(byte[],int,int).offset'></a>

`offset` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The zero\-based byte offset in [buffer](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.Read(byte[],int,int).buffer 'DiGi\.Node\.WebAPI\.Classes\.NodeArtifactPartStream\.Read\(byte\[\], int, int\)\.buffer') at which to begin storing the data read from the current stream\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.Read(byte[],int,int).count'></a>

`count` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The maximum number of bytes to be read from the current stream\.

#### Returns
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')  
The total number of bytes read into the buffer\. This can be less than the number of bytes requested if that many bytes are not currently available, or zero \(0\) if the end of the stream has been reached\.

#### Exceptions

[System\.ArgumentException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentexception 'System\.ArgumentException')  
The sum of [offset](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.Read(byte[],int,int).offset 'DiGi\.Node\.WebAPI\.Classes\.NodeArtifactPartStream\.Read\(byte\[\], int, int\)\.offset') and [count](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.Read(byte[],int,int).count 'DiGi\.Node\.WebAPI\.Classes\.NodeArtifactPartStream\.Read\(byte\[\], int, int\)\.count') is larger than the buffer length\.

[System\.ArgumentNullException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentnullexception 'System\.ArgumentNullException')  
[buffer](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.Read(byte[],int,int).buffer 'DiGi\.Node\.WebAPI\.Classes\.NodeArtifactPartStream\.Read\(byte\[\], int, int\)\.buffer') is [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null')\.

[System\.ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception 'System\.ArgumentOutOfRangeException')  
[offset](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.Read(byte[],int,int).offset 'DiGi\.Node\.WebAPI\.Classes\.NodeArtifactPartStream\.Read\(byte\[\], int, int\)\.offset') or [count](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.Read(byte[],int,int).count 'DiGi\.Node\.WebAPI\.Classes\.NodeArtifactPartStream\.Read\(byte\[\], int, int\)\.count') is negative\.

[System\.IO\.IOException](https://learn.microsoft.com/en-us/dotnet/api/system.io.ioexception 'System\.IO\.IOException')  
An I/O error occurs\.

[System\.NotSupportedException](https://learn.microsoft.com/en-us/dotnet/api/system.notsupportedexception 'System\.NotSupportedException')  
The stream does not support reading\.

[System\.ObjectDisposedException](https://learn.microsoft.com/en-us/dotnet/api/system.objectdisposedexception 'System\.ObjectDisposedException')  
Methods were called after the stream was closed\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.ReadAsync(byte[],int,int,System.Threading.CancellationToken)'></a>

## NodeArtifactPartStream\.ReadAsync\(byte\[\], int, int, CancellationToken\) Method

Asynchronously reads a sequence of bytes from the current stream, advances the position within the stream by the number of bytes read, and monitors cancellation requests\.

```csharp
public override System.Threading.Tasks.Task<int> ReadAsync(byte[] buffer, int offset, int count, System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.ReadAsync(byte[],int,int,System.Threading.CancellationToken).buffer'></a>

`buffer` [System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The buffer to write the data into\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.ReadAsync(byte[],int,int,System.Threading.CancellationToken).offset'></a>

`offset` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The byte offset in [buffer](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.ReadAsync(byte[],int,int,System.Threading.CancellationToken).buffer 'DiGi\.Node\.WebAPI\.Classes\.NodeArtifactPartStream\.ReadAsync\(byte\[\], int, int, System\.Threading\.CancellationToken\)\.buffer') at which to begin writing data from the stream\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.ReadAsync(byte[],int,int,System.Threading.CancellationToken).count'></a>

`count` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The maximum number of bytes to read\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.ReadAsync(byte[],int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token to monitor for cancellation requests\. The default value is [System\.Threading\.CancellationToken\.None](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken.none 'System\.Threading\.CancellationToken\.None')\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous read operation\. The value of the TResult parameter contains the total number of bytes read into the buffer\. The result value can be less than the number of bytes requested if the number of bytes currently available is less than the requested number, or it can be 0 \(zero\) if the end of the stream has been reached\.

#### Exceptions

[System\.ArgumentNullException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentnullexception 'System\.ArgumentNullException')  
[buffer](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.ReadAsync(byte[],int,int,System.Threading.CancellationToken).buffer 'DiGi\.Node\.WebAPI\.Classes\.NodeArtifactPartStream\.ReadAsync\(byte\[\], int, int, System\.Threading\.CancellationToken\)\.buffer') is [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null')\.

[System\.ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception 'System\.ArgumentOutOfRangeException')  
[offset](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.ReadAsync(byte[],int,int,System.Threading.CancellationToken).offset 'DiGi\.Node\.WebAPI\.Classes\.NodeArtifactPartStream\.ReadAsync\(byte\[\], int, int, System\.Threading\.CancellationToken\)\.offset') or [count](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.ReadAsync(byte[],int,int,System.Threading.CancellationToken).count 'DiGi\.Node\.WebAPI\.Classes\.NodeArtifactPartStream\.ReadAsync\(byte\[\], int, int, System\.Threading\.CancellationToken\)\.count') is negative\.

[System\.ArgumentException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentexception 'System\.ArgumentException')  
The sum of [offset](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.ReadAsync(byte[],int,int,System.Threading.CancellationToken).offset 'DiGi\.Node\.WebAPI\.Classes\.NodeArtifactPartStream\.ReadAsync\(byte\[\], int, int, System\.Threading\.CancellationToken\)\.offset') and [count](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.ReadAsync(byte[],int,int,System.Threading.CancellationToken).count 'DiGi\.Node\.WebAPI\.Classes\.NodeArtifactPartStream\.ReadAsync\(byte\[\], int, int, System\.Threading\.CancellationToken\)\.count') is larger than the buffer length\.

[System\.NotSupportedException](https://learn.microsoft.com/en-us/dotnet/api/system.notsupportedexception 'System\.NotSupportedException')  
The stream does not support reading\.

[System\.ObjectDisposedException](https://learn.microsoft.com/en-us/dotnet/api/system.objectdisposedexception 'System\.ObjectDisposedException')  
The stream has been disposed\.

[System\.InvalidOperationException](https://learn.microsoft.com/en-us/dotnet/api/system.invalidoperationexception 'System\.InvalidOperationException')  
The stream is currently in use by a previous read operation\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.Seek(long,System.IO.SeekOrigin)'></a>

## NodeArtifactPartStream\.Seek\(long, SeekOrigin\) Method

When overridden in a derived class, sets the position within the current stream\.

```csharp
public override long Seek(long offset, System.IO.SeekOrigin origin);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.Seek(long,System.IO.SeekOrigin).offset'></a>

`offset` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

A byte offset relative to the [origin](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.Seek(long,System.IO.SeekOrigin).origin 'DiGi\.Node\.WebAPI\.Classes\.NodeArtifactPartStream\.Seek\(long, System\.IO\.SeekOrigin\)\.origin') parameter\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.Seek(long,System.IO.SeekOrigin).origin'></a>

`origin` [System\.IO\.SeekOrigin](https://learn.microsoft.com/en-us/dotnet/api/system.io.seekorigin 'System\.IO\.SeekOrigin')

A value of type [System\.IO\.SeekOrigin](https://learn.microsoft.com/en-us/dotnet/api/system.io.seekorigin 'System\.IO\.SeekOrigin') indicating the reference point used to obtain the new position\.

#### Returns
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')  
The new position within the current stream\.

#### Exceptions

[System\.IO\.IOException](https://learn.microsoft.com/en-us/dotnet/api/system.io.ioexception 'System\.IO\.IOException')  
An I/O error occurs\.

[System\.NotSupportedException](https://learn.microsoft.com/en-us/dotnet/api/system.notsupportedexception 'System\.NotSupportedException')  
The stream does not support seeking, such as if the stream is constructed from a pipe or console output\.

[System\.ObjectDisposedException](https://learn.microsoft.com/en-us/dotnet/api/system.objectdisposedexception 'System\.ObjectDisposedException')  
Methods were called after the stream was closed\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.SetLength(long)'></a>

## NodeArtifactPartStream\.SetLength\(long\) Method

When overridden in a derived class, sets the length of the current stream\.

```csharp
public override void SetLength(long value);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.SetLength(long).value'></a>

`value` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The desired length of the current stream in bytes\.

#### Exceptions

[System\.IO\.IOException](https://learn.microsoft.com/en-us/dotnet/api/system.io.ioexception 'System\.IO\.IOException')  
An I/O error occurs\.

[System\.NotSupportedException](https://learn.microsoft.com/en-us/dotnet/api/system.notsupportedexception 'System\.NotSupportedException')  
The stream does not support both writing and seeking, such as if the stream is constructed from a pipe or console output\.

[System\.ObjectDisposedException](https://learn.microsoft.com/en-us/dotnet/api/system.objectdisposedexception 'System\.ObjectDisposedException')  
Methods were called after the stream was closed\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.Sha256()'></a>

## NodeArtifactPartStream\.Sha256\(\) Method

Gets the SHA\-256 of the bytes that passed\. It ends the hash, so it is asked once\.

```csharp
public string Sha256();
```

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The hash as lower\-case hexadecimal digits\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.Write(byte[],int,int)'></a>

## NodeArtifactPartStream\.Write\(byte\[\], int, int\) Method

When overridden in a derived class, writes a sequence of bytes to the current stream and advances the current position within this stream by the number of bytes written\.

```csharp
public override void Write(byte[] buffer, int offset, int count);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.Write(byte[],int,int).buffer'></a>

`buffer` [System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

An array of bytes\. This method copies [count](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.Write(byte[],int,int).count 'DiGi\.Node\.WebAPI\.Classes\.NodeArtifactPartStream\.Write\(byte\[\], int, int\)\.count') bytes from [buffer](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.Write(byte[],int,int).buffer 'DiGi\.Node\.WebAPI\.Classes\.NodeArtifactPartStream\.Write\(byte\[\], int, int\)\.buffer') to the current stream\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.Write(byte[],int,int).offset'></a>

`offset` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The zero\-based byte offset in [buffer](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.Write(byte[],int,int).buffer 'DiGi\.Node\.WebAPI\.Classes\.NodeArtifactPartStream\.Write\(byte\[\], int, int\)\.buffer') at which to begin copying bytes to the current stream\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.Write(byte[],int,int).count'></a>

`count` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of bytes to be written to the current stream\.

#### Exceptions

[System\.ArgumentException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentexception 'System\.ArgumentException')  
The sum of [offset](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.Write(byte[],int,int).offset 'DiGi\.Node\.WebAPI\.Classes\.NodeArtifactPartStream\.Write\(byte\[\], int, int\)\.offset') and [count](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.Write(byte[],int,int).count 'DiGi\.Node\.WebAPI\.Classes\.NodeArtifactPartStream\.Write\(byte\[\], int, int\)\.count') is greater than the buffer length\.

[System\.ArgumentNullException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentnullexception 'System\.ArgumentNullException')  
[buffer](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.Write(byte[],int,int).buffer 'DiGi\.Node\.WebAPI\.Classes\.NodeArtifactPartStream\.Write\(byte\[\], int, int\)\.buffer') is [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null')\.

[System\.ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception 'System\.ArgumentOutOfRangeException')  
[offset](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.Write(byte[],int,int).offset 'DiGi\.Node\.WebAPI\.Classes\.NodeArtifactPartStream\.Write\(byte\[\], int, int\)\.offset') or [count](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeArtifactPartStream.Write(byte[],int,int).count 'DiGi\.Node\.WebAPI\.Classes\.NodeArtifactPartStream\.Write\(byte\[\], int, int\)\.count') is negative\.

[System\.IO\.IOException](https://learn.microsoft.com/en-us/dotnet/api/system.io.ioexception 'System\.IO\.IOException')  
An I/O error occured, such as the specified file cannot be found\.

[System\.NotSupportedException](https://learn.microsoft.com/en-us/dotnet/api/system.notsupportedexception 'System\.NotSupportedException')  
The stream does not support writing\.

[System\.ObjectDisposedException](https://learn.microsoft.com/en-us/dotnet/api/system.objectdisposedexception 'System\.ObjectDisposedException')  
[System\.IO\.Stream\.Write\(System\.Byte\[\],System\.Int32,System\.Int32\)](https://learn.microsoft.com/en-us/dotnet/api/system.io.stream.write#system-io-stream-write(system-byte[]-system-int32-system-int32) 'System\.IO\.Stream\.Write\(System\.Byte\[\],System\.Int32,System\.Int32\)') was called after the stream was closed\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactsControllerBase'></a>

## NodeArtifactsControllerBase Class

What the artifact routes of a user and those of a job have in common \(18 §4\.2, §5\.6\): the upload in parts, its commit and the download\. Who may call them, and what may be uploaded, is decided by the two controllers\.

```csharp
public abstract class NodeArtifactsControllerBase : DiGi.WebAPI.Classes.WebAPIController
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.AspNetCore\.Mvc\.ControllerBase](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase 'Microsoft\.AspNetCore\.Mvc\.ControllerBase') → [DiGi\.WebAPI\.Classes\.WebAPIController](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.webapicontroller 'DiGi\.WebAPI\.Classes\.WebAPIController') → NodeArtifactsControllerBase

Derived  
↳ [NodeJobArtifactsController](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeJobArtifactsController 'DiGi\.Node\.WebAPI\.Classes\.NodeJobArtifactsController')  
↳ [NodeUserArtifactsController](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeUserArtifactsController 'DiGi\.Node\.WebAPI\.Classes\.NodeUserArtifactsController')
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactsControllerBase.NodeArtifactsControllerBase(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,System.TimeProvider)'></a>

## NodeArtifactsControllerBase\(NodeServiceState, NodePostgreSQLConverter, NodeArtifactDisk, TimeProvider\) Constructor

Initializes a new instance of the [NodeArtifactsControllerBase](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeArtifactsControllerBase 'DiGi\.Node\.WebAPI\.Classes\.NodeArtifactsControllerBase') class\.

```csharp
protected NodeArtifactsControllerBase(DiGi.Node.WebAPI.Classes.NodeServiceState nodeServiceState, DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodeArtifactDisk nodeArtifactDisk, System.TimeProvider timeProvider);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactsControllerBase.NodeArtifactsControllerBase(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,System.TimeProvider).nodeServiceState'></a>

`nodeServiceState` [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState')

The settings of the running service\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactsControllerBase.NodeArtifactsControllerBase(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,System.TimeProvider).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactsControllerBase.NodeArtifactsControllerBase(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,System.TimeProvider).nodeArtifactDisk'></a>

`nodeArtifactDisk` [NodeArtifactDisk](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeArtifactDisk 'DiGi\.Node\.WebAPI\.Classes\.NodeArtifactDisk')

The measure of the disk the artifacts lie on\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactsControllerBase.NodeArtifactsControllerBase(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,System.TimeProvider).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock\.
### Properties

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactsControllerBase.NodePostgreSQLConverter'></a>

## NodeArtifactsControllerBase\.NodePostgreSQLConverter Property

Gets the database of the service\.

```csharp
protected DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter NodePostgreSQLConverter { protected get; }
```

#### Property Value
[DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactsControllerBase.NodeServiceState'></a>

## NodeArtifactsControllerBase\.NodeServiceState Property

Gets the settings of the running service\.

```csharp
protected DiGi.Node.WebAPI.Classes.NodeServiceState NodeServiceState { protected get; }
```

#### Property Value
[NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState')
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactsControllerBase.CommitAnswerAsync(System.Guid,int,DiGi.Node.PostgreSQL.Classes.NodeArtifactJob,System.Threading.CancellationToken)'></a>

## NodeArtifactsControllerBase\.CommitAnswerAsync\(Guid, int, NodeArtifactJob, CancellationToken\) Method

Gives the answer to a commit as far as it needs no look at the content\.

```csharp
protected System.Threading.Tasks.Task<(Microsoft.AspNetCore.Mvc.IActionResult? Answer,DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload? NodeArtifactUpload,string Directory,System.Collections.Generic.List<DiGi.Node.Classes.NodeSettingResult>? NodeSettingResults)> CommitAnswerAsync(System.Guid uploadId, int userId, DiGi.Node.PostgreSQL.Classes.NodeArtifactJob? nodeArtifactJob, System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactsControllerBase.CommitAnswerAsync(System.Guid,int,DiGi.Node.PostgreSQL.Classes.NodeArtifactJob,System.Threading.CancellationToken).uploadId'></a>

`uploadId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The upload\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactsControllerBase.CommitAnswerAsync(System.Guid,int,DiGi.Node.PostgreSQL.Classes.NodeArtifactJob,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account of the upload\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactsControllerBase.CommitAnswerAsync(System.Guid,int,DiGi.Node.PostgreSQL.Classes.NodeArtifactJob,System.Threading.CancellationToken).nodeArtifactJob'></a>

`nodeArtifactJob` [DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactJob](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodeartifactjob 'DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactJob')

The job whose output it is, or null for an upload of the user\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactsControllerBase.CommitAnswerAsync(System.Guid,int,DiGi.Node.PostgreSQL.Classes.NodeArtifactJob,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactUpload](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodeartifactupload 'DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactUpload')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeSettingResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodesettingresult 'DiGi\.Node\.Classes\.NodeSettingResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer, or null with the upload, the folder of the artifacts and the settings when the content has to be checked\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactsControllerBase.Download(DiGi.Node.PostgreSQL.Classes.NodeArtifactFile)'></a>

## NodeArtifactsControllerBase\.Download\(NodeArtifactFile\) Method

Gives the stored file of an artifact, or the part a `Range` asks for\. It is a gzip file, whatever the artifact is\.

```csharp
protected Microsoft.AspNetCore.Mvc.IActionResult Download(DiGi.Node.PostgreSQL.Classes.NodeArtifactFile? nodeArtifactFile);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactsControllerBase.Download(DiGi.Node.PostgreSQL.Classes.NodeArtifactFile).nodeArtifactFile'></a>

`nodeArtifactFile` [DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactFile](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodeartifactfile 'DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactFile')

The artifact the caller may read, or null\.

#### Returns
[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')  
200 or 206 with the file; 404 for null; 410 when the file is gone from the disk; 503 when it cannot be opened or no folder is configured\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactsControllerBase.ReceivePartAsync(System.Guid,string,int,DiGi.Node.PostgreSQL.Classes.NodeArtifactJob,System.Threading.CancellationToken)'></a>

## NodeArtifactsControllerBase\.ReceivePartAsync\(Guid, string, int, NodeArtifactJob, CancellationToken\) Method

Receives one part of an upload\.

```csharp
protected System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> ReceivePartAsync(System.Guid uploadId, string? number, int userId, DiGi.Node.PostgreSQL.Classes.NodeArtifactJob? nodeArtifactJob, System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactsControllerBase.ReceivePartAsync(System.Guid,string,int,DiGi.Node.PostgreSQL.Classes.NodeArtifactJob,System.Threading.CancellationToken).uploadId'></a>

`uploadId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The upload\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactsControllerBase.ReceivePartAsync(System.Guid,string,int,DiGi.Node.PostgreSQL.Classes.NodeArtifactJob,System.Threading.CancellationToken).number'></a>

`number` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The number of the part, as text of the route\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactsControllerBase.ReceivePartAsync(System.Guid,string,int,DiGi.Node.PostgreSQL.Classes.NodeArtifactJob,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account of the upload\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactsControllerBase.ReceivePartAsync(System.Guid,string,int,DiGi.Node.PostgreSQL.Classes.NodeArtifactJob,System.Threading.CancellationToken).nodeArtifactJob'></a>

`nodeArtifactJob` [DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactJob](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodeartifactjob 'DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactJob')

The job whose output it is, or null for an upload of the user\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactsControllerBase.ReceivePartAsync(System.Guid,string,int,DiGi.Node.PostgreSQL.Classes.NodeArtifactJob,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
204 when the part is kept, or the refusal\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactsControllerBase.StartUploadAsync(DiGi.Node.Classes.NodeArtifactUploadRequest,int,DiGi.Node.PostgreSQL.Classes.NodeArtifactJob,System.Threading.CancellationToken)'></a>

## NodeArtifactsControllerBase\.StartUploadAsync\(NodeArtifactUploadRequest, int, NodeArtifactJob, CancellationToken\) Method

Starts an upload\.

```csharp
protected System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> StartUploadAsync(DiGi.Node.Classes.NodeArtifactUploadRequest nodeArtifactUploadRequest, int userId, DiGi.Node.PostgreSQL.Classes.NodeArtifactJob? nodeArtifactJob, System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactsControllerBase.StartUploadAsync(DiGi.Node.Classes.NodeArtifactUploadRequest,int,DiGi.Node.PostgreSQL.Classes.NodeArtifactJob,System.Threading.CancellationToken).nodeArtifactUploadRequest'></a>

`nodeArtifactUploadRequest` [DiGi\.Node\.Classes\.NodeArtifactUploadRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeartifactuploadrequest 'DiGi\.Node\.Classes\.NodeArtifactUploadRequest')

The checked request\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactsControllerBase.StartUploadAsync(DiGi.Node.Classes.NodeArtifactUploadRequest,int,DiGi.Node.PostgreSQL.Classes.NodeArtifactJob,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account the upload counts for\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactsControllerBase.StartUploadAsync(DiGi.Node.Classes.NodeArtifactUploadRequest,int,DiGi.Node.PostgreSQL.Classes.NodeArtifactJob,System.Threading.CancellationToken).nodeArtifactJob'></a>

`nodeArtifactJob` [DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactJob](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodeartifactjob 'DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactJob')

The job whose output it is, or null for an upload of the user\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactsControllerBase.StartUploadAsync(DiGi.Node.Classes.NodeArtifactUploadRequest,int,DiGi.Node.PostgreSQL.Classes.NodeArtifactJob,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeArtifactUploadResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeartifactuploadresult 'DiGi\.Node\.Classes\.NodeArtifactUploadResult'), or the refusal\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactsControllerBase.Unavailable(string)'></a>

## NodeArtifactsControllerBase\.Unavailable\(string\) Method

Answers that the database or the folder of the artifacts does not answer now\.

```csharp
protected static Microsoft.AspNetCore.Mvc.IActionResult Unavailable(string? code=null);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactsControllerBase.Unavailable(string).code'></a>

`code` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The code of the answer, or null for the folder\.

#### Returns
[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')  
503 with `Retry-After`\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactsControllerBase.UploadRequest(System.Text.Json.Nodes.JsonObject,string)'></a>

## NodeArtifactsControllerBase\.UploadRequest\(JsonObject, string\) Method

Reads the request that starts an upload and checks what both kinds of upload ask of it\.

```csharp
protected DiGi.Node.Classes.NodeArtifactUploadRequest? UploadRequest(System.Text.Json.Nodes.JsonObject? jsonObject, out string? message);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactsControllerBase.UploadRequest(System.Text.Json.Nodes.JsonObject,string).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body as it arrived\.

<a name='DiGi.Node.WebAPI.Classes.NodeArtifactsControllerBase.UploadRequest(System.Text.Json.Nodes.JsonObject,string).message'></a>

`message` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The rule it breaks, or null\.

#### Returns
[DiGi\.Node\.Classes\.NodeArtifactUploadRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeartifactuploadrequest 'DiGi\.Node\.Classes\.NodeArtifactUploadRequest')  
The request, or null when it breaks a rule\.

<a name='DiGi.Node.WebAPI.Classes.NodeBuildingTilesParameters'></a>

## NodeBuildingTilesParameters Class

What the steps `server.gis.buildingtiles` and `server.gis.epw` were asked for, checked by `Create.NodeBuildingTilesParameters`\.

```csharp
public class NodeBuildingTilesParameters
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeBuildingTilesParameters
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeBuildingTilesParameters.NodeBuildingTilesParameters(System.Collections.Generic.IEnumerable_int_,System.Collections.Generic.IEnumerable_double_,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSelection,bool,System.Nullable_int_,int,int)'></a>

## NodeBuildingTilesParameters\(IEnumerable\<int\>, IEnumerable\<double\>, BuildingSelection, bool, Nullable\<int\>, int, int\) Constructor

Initializes a new instance of the [NodeBuildingTilesParameters](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeBuildingTilesParameters 'DiGi\.Node\.WebAPI\.Classes\.NodeBuildingTilesParameters') class\.

```csharp
public NodeBuildingTilesParameters(System.Collections.Generic.IEnumerable<int> countyIds, System.Collections.Generic.IEnumerable<double> radii, DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSelection selection, bool includeUnknownAge, System.Nullable<int> buildingCountMax, int tileSize, int receiverCountMax);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeBuildingTilesParameters.NodeBuildingTilesParameters(System.Collections.Generic.IEnumerable_int_,System.Collections.Generic.IEnumerable_double_,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSelection,bool,System.Nullable_int_,int,int).countyIds'></a>

`countyIds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The ids of the county parts, never their codes\.

<a name='DiGi.Node.WebAPI.Classes.NodeBuildingTilesParameters.NodeBuildingTilesParameters(System.Collections.Generic.IEnumerable_int_,System.Collections.Generic.IEnumerable_double_,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSelection,bool,System.Nullable_int_,int,int).radii'></a>

`radii` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The neighbour radii in m, each once and ascending\.

<a name='DiGi.Node.WebAPI.Classes.NodeBuildingTilesParameters.NodeBuildingTilesParameters(System.Collections.Generic.IEnumerable_int_,System.Collections.Generic.IEnumerable_double_,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSelection,bool,System.Nullable_int_,int,int).selection'></a>

`selection` [DiGi\.GIS\.PostgreSQL\.Solar\.Enums\.BuildingSelection](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.postgresql.solar.enums.buildingselection 'DiGi\.GIS\.PostgreSQL\.Solar\.Enums\.BuildingSelection')

Which buildings are taken, for each radius\.

<a name='DiGi.Node.WebAPI.Classes.NodeBuildingTilesParameters.NodeBuildingTilesParameters(System.Collections.Generic.IEnumerable_int_,System.Collections.Generic.IEnumerable_double_,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSelection,bool,System.Nullable_int_,int,int).includeUnknownAge'></a>

`includeUnknownAge` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The answer whether, with only the missing and changed ones, results whose age cannot be told are taken too\.

<a name='DiGi.Node.WebAPI.Classes.NodeBuildingTilesParameters.NodeBuildingTilesParameters(System.Collections.Generic.IEnumerable_int_,System.Collections.Generic.IEnumerable_double_,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSelection,bool,System.Nullable_int_,int,int).buildingCountMax'></a>

`buildingCountMax` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The most buildings taken of each county part, or null for all\.

<a name='DiGi.Node.WebAPI.Classes.NodeBuildingTilesParameters.NodeBuildingTilesParameters(System.Collections.Generic.IEnumerable_int_,System.Collections.Generic.IEnumerable_double_,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSelection,bool,System.Nullable_int_,int,int).tileSize'></a>

`tileSize` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The edge of a tile in m\.

<a name='DiGi.Node.WebAPI.Classes.NodeBuildingTilesParameters.NodeBuildingTilesParameters(System.Collections.Generic.IEnumerable_int_,System.Collections.Generic.IEnumerable_double_,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSelection,bool,System.Nullable_int_,int,int).receiverCountMax'></a>

`receiverCountMax` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The most faces a building may have to be solved\.
### Properties

<a name='DiGi.Node.WebAPI.Classes.NodeBuildingTilesParameters.BuildingCountMax'></a>

## NodeBuildingTilesParameters\.BuildingCountMax Property

Gets the most buildings taken of each county part, or null for all\.

```csharp
public System.Nullable<int> BuildingCountMax { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.WebAPI.Classes.NodeBuildingTilesParameters.CountyIds'></a>

## NodeBuildingTilesParameters\.CountyIds Property

Gets the ids of the county parts\.

```csharp
public System.Collections.Generic.IReadOnlyList<int> CountyIds { get; }
```

#### Property Value
[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

<a name='DiGi.Node.WebAPI.Classes.NodeBuildingTilesParameters.IncludeUnknownAge'></a>

## NodeBuildingTilesParameters\.IncludeUnknownAge Property

Gets the answer whether, with only the missing and changed ones, results whose age cannot be told are taken too\.

```csharp
public bool IncludeUnknownAge { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.WebAPI.Classes.NodeBuildingTilesParameters.Radii'></a>

## NodeBuildingTilesParameters\.Radii Property

Gets the neighbour radii in m\.

```csharp
public System.Collections.Generic.IReadOnlyList<double> Radii { get; }
```

#### Property Value
[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

<a name='DiGi.Node.WebAPI.Classes.NodeBuildingTilesParameters.ReceiverCountMax'></a>

## NodeBuildingTilesParameters\.ReceiverCountMax Property

Gets the most faces a building may have to be solved\.

```csharp
public int ReceiverCountMax { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.WebAPI.Classes.NodeBuildingTilesParameters.Selection'></a>

## NodeBuildingTilesParameters\.Selection Property

Gets which buildings are taken, for each radius\.

```csharp
public DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSelection Selection { get; }
```

#### Property Value
[DiGi\.GIS\.PostgreSQL\.Solar\.Enums\.BuildingSelection](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.postgresql.solar.enums.buildingselection 'DiGi\.GIS\.PostgreSQL\.Solar\.Enums\.BuildingSelection')

<a name='DiGi.Node.WebAPI.Classes.NodeBuildingTilesParameters.TileSize'></a>

## NodeBuildingTilesParameters\.TileSize Property

Gets the edge of a tile in m\.

```csharp
public int TileSize { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.WebAPI.Classes.NodeBuildingTilesServerStep'></a>

## NodeBuildingTilesServerStep Class

The step `server.gis.buildingtiles` \(18 §7\): the buildings of county parts in tiles, one artifact for each, with every model that can shade them and the input hash of each building\. It writes no shared data\.

The tiles are read one after the other, so only one is in memory. The same data gives the same artifacts, so a step that starts again after a restart stores nothing twice.

It reads what the routes `gis/building2d`, `gis/buildingmodel`, `gis/buildingsolarradiation` and `gis/epwfile` give to everybody without an account, so there is no permission to check. When one of them asks for a permission, this step has to ask the same for [UserId](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServerStepContext.UserId 'DiGi\.Node\.WebAPI\.Classes\.NodeServerStepContext\.UserId').

```csharp
public class NodeBuildingTilesServerStep : DiGi.Node.WebAPI.Interfaces.INodeSourceServerStep, DiGi.Node.WebAPI.Interfaces.INodeServerStep
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeBuildingTilesServerStep

Implements [INodeSourceServerStep](DiGi.Node.WebAPI.Interfaces.md#DiGi.Node.WebAPI.Interfaces.INodeSourceServerStep 'DiGi\.Node\.WebAPI\.Interfaces\.INodeSourceServerStep'), [INodeServerStep](DiGi.Node.WebAPI.Interfaces.md#DiGi.Node.WebAPI.Interfaces.INodeServerStep 'DiGi\.Node\.WebAPI\.Interfaces\.INodeServerStep')
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeBuildingTilesServerStep.NodeBuildingTilesServerStep(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeResultOverviewCache)'></a>

## NodeBuildingTilesServerStep\(NodePostgreSQLConverter, NodeServiceState, NodeArtifactDisk, Building2DPostgreSQLConverter, BuildingModelPostgreSQLConverter, BuildingSolarRadiationPostgreSQLConverter, EPWFilePostgreSQLConverter, NodeResultOverviewCache\) Constructor

Initializes a new instance of the [NodeBuildingTilesServerStep](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeBuildingTilesServerStep 'DiGi\.Node\.WebAPI\.Classes\.NodeBuildingTilesServerStep') class\.

```csharp
public NodeBuildingTilesServerStep(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodeServiceState nodeServiceState, DiGi.Node.WebAPI.Classes.NodeArtifactDisk nodeArtifactDisk, DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter? building2DPostgreSQLConverter, DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter? buildingModelPostgreSQLConverter, DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter? buildingSolarRadiationPostgreSQLConverter, DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter? ePWFilePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodeResultOverviewCache nodeResultOverviewCache);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeBuildingTilesServerStep.NodeBuildingTilesServerStep(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeResultOverviewCache).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Classes.NodeBuildingTilesServerStep.NodeBuildingTilesServerStep(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeResultOverviewCache).nodeServiceState'></a>

`nodeServiceState` [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState')

The settings of the running service\.

<a name='DiGi.Node.WebAPI.Classes.NodeBuildingTilesServerStep.NodeBuildingTilesServerStep(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeResultOverviewCache).nodeArtifactDisk'></a>

`nodeArtifactDisk` [NodeArtifactDisk](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeArtifactDisk 'DiGi\.Node\.WebAPI\.Classes\.NodeArtifactDisk')

The measure of the disk the artifacts lie on\.

<a name='DiGi.Node.WebAPI.Classes.NodeBuildingTilesServerStep.NodeBuildingTilesServerStep(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeResultOverviewCache).building2DPostgreSQLConverter'></a>

`building2DPostgreSQLConverter` [DiGi\.GIS\.PostgreSQL\.Classes\.Building2DPostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.postgresql.classes.building2dpostgresqlconverter 'DiGi\.GIS\.PostgreSQL\.Classes\.Building2DPostgreSQLConverter')

The buildings, or null when the server has no GIS data\.

<a name='DiGi.Node.WebAPI.Classes.NodeBuildingTilesServerStep.NodeBuildingTilesServerStep(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeResultOverviewCache).buildingModelPostgreSQLConverter'></a>

`buildingModelPostgreSQLConverter` [DiGi\.GIS\.PostgreSQL\.Classes\.BuildingModelPostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.postgresql.classes.buildingmodelpostgresqlconverter 'DiGi\.GIS\.PostgreSQL\.Classes\.BuildingModelPostgreSQLConverter')

The building models, or null when the server has no GIS data\.

<a name='DiGi.Node.WebAPI.Classes.NodeBuildingTilesServerStep.NodeBuildingTilesServerStep(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeResultOverviewCache).buildingSolarRadiationPostgreSQLConverter'></a>

`buildingSolarRadiationPostgreSQLConverter` [DiGi\.GIS\.PostgreSQL\.Classes\.BuildingSolarRadiationPostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.postgresql.classes.buildingsolarradiationpostgresqlconverter 'DiGi\.GIS\.PostgreSQL\.Classes\.BuildingSolarRadiationPostgreSQLConverter')

The stored results, or null when the server has no GIS data\.

<a name='DiGi.Node.WebAPI.Classes.NodeBuildingTilesServerStep.NodeBuildingTilesServerStep(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeResultOverviewCache).ePWFilePostgreSQLConverter'></a>

`ePWFilePostgreSQLConverter` [DiGi\.GIS\.PostgreSQL\.Classes\.EPWFilePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.postgresql.classes.epwfilepostgresqlconverter 'DiGi\.GIS\.PostgreSQL\.Classes\.EPWFilePostgreSQLConverter')

The weather files, or null when the server has no GIS data\.

<a name='DiGi.Node.WebAPI.Classes.NodeBuildingTilesServerStep.NodeBuildingTilesServerStep(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeResultOverviewCache).nodeResultOverviewCache'></a>

`nodeResultOverviewCache` [NodeResultOverviewCache](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeResultOverviewCache 'DiGi\.Node\.WebAPI\.Classes\.NodeResultOverviewCache')

The comparisons of stored results made for the overview\.
### Properties

<a name='DiGi.Node.WebAPI.Classes.NodeBuildingTilesServerStep.PackageManifest'></a>

## NodeBuildingTilesServerStep\.PackageManifest Property

Gets its name, its version and its one output, a collection of tiles\. It has no input\.

```csharp
public DiGi.Node.Classes.PackageManifest PackageManifest { get; }
```

Implements [PackageManifest](DiGi.Node.WebAPI.Interfaces.md#DiGi.Node.WebAPI.Interfaces.INodeServerStep.PackageManifest 'DiGi\.Node\.WebAPI\.Interfaces\.INodeServerStep\.PackageManifest')

#### Property Value
[DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')

<a name='DiGi.Node.WebAPI.Classes.NodeBuildingTilesServerStep.Timeout'></a>

## NodeBuildingTilesServerStep\.Timeout Property

Gets the longest time one run may take\. No other server step runs meanwhile\.

```csharp
public System.TimeSpan Timeout { get; }
```

Implements [Timeout](DiGi.Node.WebAPI.Interfaces.md#DiGi.Node.WebAPI.Interfaces.INodeServerStep.Timeout 'DiGi\.Node\.WebAPI\.Interfaces\.INodeServerStep\.Timeout')

#### Property Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeBuildingTilesServerStep.CountAsync(string,System.Threading.CancellationToken)'></a>

## NodeBuildingTilesServerStep\.CountAsync\(string, CancellationToken\) Method

Counts the elements and units a run with these parameters would have, with the same selection as the run itself and without reading what makes them large\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.WebAPI.Classes.NodeSourceCount?> CountAsync(string parametersJson, System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeBuildingTilesServerStep.CountAsync(string,System.Threading.CancellationToken).parametersJson'></a>

`parametersJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The parameters of the step\.

<a name='DiGi.Node.WebAPI.Classes.NodeBuildingTilesServerStep.CountAsync(string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

Implements [CountAsync\(string, CancellationToken\)](DiGi.Node.WebAPI.Interfaces.md#DiGi.Node.WebAPI.Interfaces.INodeSourceServerStep.CountAsync(string,System.Threading.CancellationToken) 'DiGi\.Node\.WebAPI\.Interfaces\.INodeSourceServerStep\.CountAsync\(string, System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeSourceCount](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeSourceCount 'DiGi\.Node\.WebAPI\.Classes\.NodeSourceCount')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The count, or null when the parameters are not valid\.

<a name='DiGi.Node.WebAPI.Classes.NodeBuildingTilesServerStep.ExecuteAsync(DiGi.Node.WebAPI.Classes.NodeServerStepContext,System.Threading.CancellationToken)'></a>

## NodeBuildingTilesServerStep\.ExecuteAsync\(NodeServerStepContext, CancellationToken\) Method

Reads the tiles and stores each; for a trial run only a few of them, one small, one middle and one large\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.WebAPI.Classes.NodeServerStepResult> ExecuteAsync(DiGi.Node.WebAPI.Classes.NodeServerStepContext nodeServerStepContext, System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeBuildingTilesServerStep.ExecuteAsync(DiGi.Node.WebAPI.Classes.NodeServerStepContext,System.Threading.CancellationToken).nodeServerStepContext'></a>

`nodeServerStepContext` [NodeServerStepContext](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServerStepContext 'DiGi\.Node\.WebAPI\.Classes\.NodeServerStepContext')

What it works on\.

<a name='DiGi.Node.WebAPI.Classes.NodeBuildingTilesServerStep.ExecuteAsync(DiGi.Node.WebAPI.Classes.NodeServerStepContext,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

Implements [ExecuteAsync\(NodeServerStepContext, CancellationToken\)](DiGi.Node.WebAPI.Interfaces.md#DiGi.Node.WebAPI.Interfaces.INodeServerStep.ExecuteAsync(DiGi.Node.WebAPI.Classes.NodeServerStepContext,System.Threading.CancellationToken) 'DiGi\.Node\.WebAPI\.Interfaces\.INodeServerStep\.ExecuteAsync\(DiGi\.Node\.WebAPI\.Classes\.NodeServerStepContext, System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeServerStepResult](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServerStepResult 'DiGi\.Node\.WebAPI\.Classes\.NodeServerStepResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The artifacts of the tiles, none when every building has its results, or the reason why there are none\.

<a name='DiGi.Node.WebAPI.Classes.NodeConfiguration'></a>

## NodeConfiguration Class

The settings of the DiGi Node web API, read from Node\.json\.

```csharp
public class NodeConfiguration : DiGi.Core.Classes.SerializableObject, DiGi.Node.WebAPI.Interfaces.INodeWebAPISerializableObject, DiGi.Node.WebAPI.Interfaces.INodeWebAPIObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeConfiguration

Implements [INodeWebAPISerializableObject](DiGi.Node.WebAPI.Interfaces.md#DiGi.Node.WebAPI.Interfaces.INodeWebAPISerializableObject 'DiGi\.Node\.WebAPI\.Interfaces\.INodeWebAPISerializableObject'), [INodeWebAPIObject](DiGi.Node.WebAPI.Interfaces.md#DiGi.Node.WebAPI.Interfaces.INodeWebAPIObject 'DiGi\.Node\.WebAPI\.Interfaces\.INodeWebAPIObject'), [DiGi\.Node\.Interfaces\.INodeObject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.inodeobject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Node\.Interfaces\.INodeSerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.inodeserializableobject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeConfiguration.NodeConfiguration(bool,System.Collections.Generic.IEnumerable_int_,string,System.Nullable_int_,string,string,System.Nullable_System.DateTimeOffset_,string,System.Nullable_int_,string,string)'></a>

## NodeConfiguration\(bool, IEnumerable\<int\>, string, Nullable\<int\>, string, string, Nullable\<DateTimeOffset\>, string, Nullable\<int\>, string, string\) Constructor

Initializes a new instance of the [NodeConfiguration](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeConfiguration 'DiGi\.Node\.WebAPI\.Classes\.NodeConfiguration') class\.

```csharp
public NodeConfiguration(bool enabled, System.Collections.Generic.IEnumerable<int>? operatorUserIds, string? problemReportAddress, System.Nullable<int> minimumWindowsBuild, string? minimumVersion, string? nextMinimumVersion, System.Nullable<System.DateTimeOffset> nextMinimumVersionAt, string? releasesDirectory, System.Nullable<int> solverVersion=null, string? artifactsDirectory=null, string? workflowsDirectory=null);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeConfiguration.NodeConfiguration(bool,System.Collections.Generic.IEnumerable_int_,string,System.Nullable_int_,string,string,System.Nullable_System.DateTimeOffset_,string,System.Nullable_int_,string,string).enabled'></a>

`enabled` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The kill switch; false switches every node feature off\.

<a name='DiGi.Node.WebAPI.Classes.NodeConfiguration.NodeConfiguration(bool,System.Collections.Generic.IEnumerable_int_,string,System.Nullable_int_,string,string,System.Nullable_System.DateTimeOffset_,string,System.Nullable_int_,string,string).operatorUserIds'></a>

`operatorUserIds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The account ids that receive operator alarms\.

<a name='DiGi.Node.WebAPI.Classes.NodeConfiguration.NodeConfiguration(bool,System.Collections.Generic.IEnumerable_int_,string,System.Nullable_int_,string,string,System.Nullable_System.DateTimeOffset_,string,System.Nullable_int_,string,string).problemReportAddress'></a>

`problemReportAddress` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The address problems are reported to\.

<a name='DiGi.Node.WebAPI.Classes.NodeConfiguration.NodeConfiguration(bool,System.Collections.Generic.IEnumerable_int_,string,System.Nullable_int_,string,string,System.Nullable_System.DateTimeOffset_,string,System.Nullable_int_,string,string).minimumWindowsBuild'></a>

`minimumWindowsBuild` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The minimum Windows build the node runs on\.

<a name='DiGi.Node.WebAPI.Classes.NodeConfiguration.NodeConfiguration(bool,System.Collections.Generic.IEnumerable_int_,string,System.Nullable_int_,string,string,System.Nullable_System.DateTimeOffset_,string,System.Nullable_int_,string,string).minimumVersion'></a>

`minimumVersion` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The minimum version of the node that is still supported\.

<a name='DiGi.Node.WebAPI.Classes.NodeConfiguration.NodeConfiguration(bool,System.Collections.Generic.IEnumerable_int_,string,System.Nullable_int_,string,string,System.Nullable_System.DateTimeOffset_,string,System.Nullable_int_,string,string).nextMinimumVersion'></a>

`nextMinimumVersion` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version the minimum version is raised to\.

<a name='DiGi.Node.WebAPI.Classes.NodeConfiguration.NodeConfiguration(bool,System.Collections.Generic.IEnumerable_int_,string,System.Nullable_int_,string,string,System.Nullable_System.DateTimeOffset_,string,System.Nullable_int_,string,string).nextMinimumVersionAt'></a>

`nextMinimumVersionAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The date and time the minimum version is raised at\.

<a name='DiGi.Node.WebAPI.Classes.NodeConfiguration.NodeConfiguration(bool,System.Collections.Generic.IEnumerable_int_,string,System.Nullable_int_,string,string,System.Nullable_System.DateTimeOffset_,string,System.Nullable_int_,string,string).releasesDirectory'></a>

`releasesDirectory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder of the published releases, absolute or relative to the folder of the extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeConfiguration.NodeConfiguration(bool,System.Collections.Generic.IEnumerable_int_,string,System.Nullable_int_,string,string,System.Nullable_System.DateTimeOffset_,string,System.Nullable_int_,string,string).solverVersion'></a>

`solverVersion` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The solver version the server checks results with, or null to leave the solver versions alone\.

<a name='DiGi.Node.WebAPI.Classes.NodeConfiguration.NodeConfiguration(bool,System.Collections.Generic.IEnumerable_int_,string,System.Nullable_int_,string,string,System.Nullable_System.DateTimeOffset_,string,System.Nullable_int_,string,string).artifactsDirectory'></a>

`artifactsDirectory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder of the artifacts, absolute or relative to the folder of the extension, or null to take and give none\.

<a name='DiGi.Node.WebAPI.Classes.NodeConfiguration.NodeConfiguration(bool,System.Collections.Generic.IEnumerable_int_,string,System.Nullable_int_,string,string,System.Nullable_System.DateTimeOffset_,string,System.Nullable_int_,string,string).workflowsDirectory'></a>

`workflowsDirectory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder of the signed workflow definitions, absolute or relative to the folder of the extension, or null to offer none\.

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

<a name='DiGi.Node.WebAPI.Classes.NodeConfiguration.ArtifactsDirectory'></a>

## NodeConfiguration\.ArtifactsDirectory Property

Gets the folder of the artifacts, absolute or relative to the folder of the extension, or null to take and give none \(18 §4\.2\)\. It belongs outside the folder of the service, which a deployment replaces\.

```csharp
public string? ArtifactsDirectory { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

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

<a name='DiGi.Node.WebAPI.Classes.NodeConfiguration.SolverVersion'></a>

## NodeConfiguration\.SolverVersion Property

Gets the solver version the server checks results with, or null for the version of the solver the server was built with\. A system package made for another version is disabled when the service sees it \(D102, 06 §5\.1\)\.

```csharp
public System.Nullable<int> SolverVersion { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.WebAPI.Classes.NodeConfiguration.WorkflowsDirectory'></a>

## NodeConfiguration\.WorkflowsDirectory Property

Gets the folder of the signed workflow definitions, absolute or relative to the folder of the extension, or null to offer none \(18 §5\.6\)\.

```csharp
public string? WorkflowsDirectory { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.WebAPI.Classes.NodeDatabaseExceptionFilterAttribute'></a>

## NodeDatabaseExceptionFilterAttribute Class

Answers 503 with `Retry-After` when a route of a node controller cannot reach the database \(04 §1\), instead of the 500 an open that throws would give\.

Only a connection that could not be made, broke or timed out is answered so: an error the server itself reports, such as a broken constraint, is a fault and stays a 500.

```csharp
public sealed class NodeDatabaseExceptionFilterAttribute : Microsoft.AspNetCore.Mvc.Filters.ExceptionFilterAttribute
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [System\.Attribute](https://learn.microsoft.com/en-us/dotnet/api/system.attribute 'System\.Attribute') → [Microsoft\.AspNetCore\.Mvc\.Filters\.ExceptionFilterAttribute](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.filters.exceptionfilterattribute 'Microsoft\.AspNetCore\.Mvc\.Filters\.ExceptionFilterAttribute') → NodeDatabaseExceptionFilterAttribute
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeDatabaseExceptionFilterAttribute.OnException(Microsoft.AspNetCore.Mvc.Filters.ExceptionContext)'></a>

## NodeDatabaseExceptionFilterAttribute\.OnException\(ExceptionContext\) Method

Turns the failure of a database connection into the 503 answer\.

```csharp
public override void OnException(Microsoft.AspNetCore.Mvc.Filters.ExceptionContext context);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeDatabaseExceptionFilterAttribute.OnException(Microsoft.AspNetCore.Mvc.Filters.ExceptionContext).context'></a>

`context` [Microsoft\.AspNetCore\.Mvc\.Filters\.ExceptionContext](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.filters.exceptioncontext 'Microsoft\.AspNetCore\.Mvc\.Filters\.ExceptionContext')

The exception and the request it happened in\.

Implements [OnException\(ExceptionContext\)](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.filters.iexceptionfilter.onexception#microsoft-aspnetcore-mvc-filters-iexceptionfilter-onexception(microsoft-aspnetcore-mvc-filters-exceptioncontext) 'Microsoft\.AspNetCore\.Mvc\.Filters\.IExceptionFilter\.OnException\(Microsoft\.AspNetCore\.Mvc\.Filters\.ExceptionContext\)')

<a name='DiGi.Node.WebAPI.Classes.NodeEPWServerStep'></a>

## NodeEPWServerStep Class

The step `server.gis.epw` \(18 §7\): the weather file of the station that the buildings of the given county parts belong to, as one artifact that every tile shares\. It writes no shared data\.

The solve takes one weather file for all tiles of a run. County parts whose buildings belong to several stations are therefore refused, never solved with a wrong station.

It reads what the routes `gis/epwfile` and `gis/building2d` give to everybody without an account, so there is no permission to check.

```csharp
public class NodeEPWServerStep : DiGi.Node.WebAPI.Interfaces.INodeServerStep
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeEPWServerStep

Implements [INodeServerStep](DiGi.Node.WebAPI.Interfaces.md#DiGi.Node.WebAPI.Interfaces.INodeServerStep 'DiGi\.Node\.WebAPI\.Interfaces\.INodeServerStep')
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeEPWServerStep.NodeEPWServerStep(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter)'></a>

## NodeEPWServerStep\(NodePostgreSQLConverter, NodeServiceState, NodeArtifactDisk, Building2DPostgreSQLConverter, EPWFilePostgreSQLConverter\) Constructor

Initializes a new instance of the [NodeEPWServerStep](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeEPWServerStep 'DiGi\.Node\.WebAPI\.Classes\.NodeEPWServerStep') class\.

```csharp
public NodeEPWServerStep(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodeServiceState nodeServiceState, DiGi.Node.WebAPI.Classes.NodeArtifactDisk nodeArtifactDisk, DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter? building2DPostgreSQLConverter, DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter? ePWFilePostgreSQLConverter);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeEPWServerStep.NodeEPWServerStep(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Classes.NodeEPWServerStep.NodeEPWServerStep(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter).nodeServiceState'></a>

`nodeServiceState` [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState')

The settings of the running service\.

<a name='DiGi.Node.WebAPI.Classes.NodeEPWServerStep.NodeEPWServerStep(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter).nodeArtifactDisk'></a>

`nodeArtifactDisk` [NodeArtifactDisk](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeArtifactDisk 'DiGi\.Node\.WebAPI\.Classes\.NodeArtifactDisk')

The measure of the disk the artifacts lie on\.

<a name='DiGi.Node.WebAPI.Classes.NodeEPWServerStep.NodeEPWServerStep(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter).building2DPostgreSQLConverter'></a>

`building2DPostgreSQLConverter` [DiGi\.GIS\.PostgreSQL\.Classes\.Building2DPostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.postgresql.classes.building2dpostgresqlconverter 'DiGi\.GIS\.PostgreSQL\.Classes\.Building2DPostgreSQLConverter')

The buildings, or null when the server has no GIS data\.

<a name='DiGi.Node.WebAPI.Classes.NodeEPWServerStep.NodeEPWServerStep(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter).ePWFilePostgreSQLConverter'></a>

`ePWFilePostgreSQLConverter` [DiGi\.GIS\.PostgreSQL\.Classes\.EPWFilePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.postgresql.classes.epwfilepostgresqlconverter 'DiGi\.GIS\.PostgreSQL\.Classes\.EPWFilePostgreSQLConverter')

The weather files, or null when the server has no GIS data\.
### Properties

<a name='DiGi.Node.WebAPI.Classes.NodeEPWServerStep.PackageManifest'></a>

## NodeEPWServerStep\.PackageManifest Property

Gets its name, its version and its one output, a weather file\. It has no input\.

```csharp
public DiGi.Node.Classes.PackageManifest PackageManifest { get; }
```

Implements [PackageManifest](DiGi.Node.WebAPI.Interfaces.md#DiGi.Node.WebAPI.Interfaces.INodeServerStep.PackageManifest 'DiGi\.Node\.WebAPI\.Interfaces\.INodeServerStep\.PackageManifest')

#### Property Value
[DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')

<a name='DiGi.Node.WebAPI.Classes.NodeEPWServerStep.Timeout'></a>

## NodeEPWServerStep\.Timeout Property

Gets the longest time one run may take\.

```csharp
public System.TimeSpan Timeout { get; }
```

Implements [Timeout](DiGi.Node.WebAPI.Interfaces.md#DiGi.Node.WebAPI.Interfaces.INodeServerStep.Timeout 'DiGi\.Node\.WebAPI\.Interfaces\.INodeServerStep\.Timeout')

#### Property Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeEPWServerStep.ExecuteAsync(DiGi.Node.WebAPI.Classes.NodeServerStepContext,System.Threading.CancellationToken)'></a>

## NodeEPWServerStep\.ExecuteAsync\(NodeServerStepContext, CancellationToken\) Method

Finds the weather station of the buildings and stores its file\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.WebAPI.Classes.NodeServerStepResult> ExecuteAsync(DiGi.Node.WebAPI.Classes.NodeServerStepContext nodeServerStepContext, System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeEPWServerStep.ExecuteAsync(DiGi.Node.WebAPI.Classes.NodeServerStepContext,System.Threading.CancellationToken).nodeServerStepContext'></a>

`nodeServerStepContext` [NodeServerStepContext](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServerStepContext 'DiGi\.Node\.WebAPI\.Classes\.NodeServerStepContext')

What it works on\.

<a name='DiGi.Node.WebAPI.Classes.NodeEPWServerStep.ExecuteAsync(DiGi.Node.WebAPI.Classes.NodeServerStepContext,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

Implements [ExecuteAsync\(NodeServerStepContext, CancellationToken\)](DiGi.Node.WebAPI.Interfaces.md#DiGi.Node.WebAPI.Interfaces.INodeServerStep.ExecuteAsync(DiGi.Node.WebAPI.Classes.NodeServerStepContext,System.Threading.CancellationToken) 'DiGi\.Node\.WebAPI\.Interfaces\.INodeServerStep\.ExecuteAsync\(DiGi\.Node\.WebAPI\.Classes\.NodeServerStepContext, System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeServerStepResult](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServerStepResult 'DiGi\.Node\.WebAPI\.Classes\.NodeServerStepResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The artifact of the weather file, or the reason why there is none\.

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

<a name='DiGi.Node.WebAPI.Classes.NodeEstimateLimiter'></a>

## NodeEstimateLimiter Class

Counts the estimates each account asked for in the last hour \(`estimates.maxPerHour`, 24 §2\)\. Register as a singleton\.

The counters live in this process (D8) and age out with their window, so a restart clears them; that costs nothing because the window is short.

```csharp
public class NodeEstimateLimiter
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeEstimateLimiter
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeEstimateLimiter.NodeEstimateLimiter(System.TimeProvider)'></a>

## NodeEstimateLimiter\(TimeProvider\) Constructor

Initializes a new instance of the [NodeEstimateLimiter](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeEstimateLimiter 'DiGi\.Node\.WebAPI\.Classes\.NodeEstimateLimiter') class\.

```csharp
public NodeEstimateLimiter(System.TimeProvider? timeProvider=null);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeEstimateLimiter.NodeEstimateLimiter(System.TimeProvider).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock the window is measured against; null uses [System\.TimeProvider\.System](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider.system 'System\.TimeProvider\.System')\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeEstimateLimiter.TryEstimate(int,long)'></a>

## NodeEstimateLimiter\.TryEstimate\(int, long\) Method

Counts one estimate and answers whether the account is within its limit\.

```csharp
public bool TryEstimate(int userId, long maxPerHour);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeEstimateLimiter.TryEstimate(int,long).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.WebAPI.Classes.NodeEstimateLimiter.TryEstimate(int,long).maxPerHour'></a>

`maxPerHour` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The limit of the account\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the estimate may be made; a refused one is not counted\.

<a name='DiGi.Node.WebAPI.Classes.NodeEventsController'></a>

## NodeEventsController Class

The events about a machine, for its own tray \(`node/events`, 04 §3 and §6, 17 §7\.3\): the toasts and the Activity list of the machine's window\.

The heartbeat answers `eventSerial`; when it is higher than the one the tray holds, the tray asks here for what is new. It sees only the events about its own machine and no data: no other machine's event, no job input or result.

```csharp
public class NodeEventsController : DiGi.WebAPI.Classes.WebAPIController
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.AspNetCore\.Mvc\.ControllerBase](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase 'Microsoft\.AspNetCore\.Mvc\.ControllerBase') → [DiGi\.WebAPI\.Classes\.WebAPIController](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.webapicontroller 'DiGi\.WebAPI\.Classes\.WebAPIController') → NodeEventsController
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeEventsController.NodeEventsController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter)'></a>

## NodeEventsController\(NodePostgreSQLConverter\) Constructor

Initializes a new instance of the [NodeEventsController](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeEventsController 'DiGi\.Node\.WebAPI\.Classes\.NodeEventsController') class\.

```csharp
public NodeEventsController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeEventsController.NodeEventsController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeEventsController.GetAsync(System.Nullable_long_,System.Nullable_int_,System.Threading.CancellationToken)'></a>

## NodeEventsController\.GetAsync\(Nullable\<long\>, Nullable\<int\>, CancellationToken\) Method

Lists the events about the calling machine after a cursor, oldest first \(04 §3\)\.

The cursor of the answer is the serial to ask for next; the heartbeat's `eventSerial` is the same number, so a tray that holds the cursor is up to date until the heartbeat answers a higher one.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetAsync(System.Nullable<long> after=null, System.Nullable<int> take=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeEventsController.GetAsync(System.Nullable_long_,System.Nullable_int_,System.Threading.CancellationToken).after'></a>

`after` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The serial after which events are listed, or nothing for all\.

<a name='DiGi.Node.WebAPI.Classes.NodeEventsController.GetAsync(System.Nullable_long_,System.Nullable_int_,System.Threading.CancellationToken).take'></a>

`take` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

How many at most; 50 by default, never over 200\. A page that is cut keeps every event of the serial it ends on\.

<a name='DiGi.Node.WebAPI.Classes.NodeEventsController.GetAsync(System.Nullable_long_,System.Nullable_int_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeEventsResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeeventsresult 'DiGi\.Node\.Classes\.NodeEventsResult'); 400 for a negative cursor; 401 without the session of a machine, with a pending key or a key that is due for its rotation; 503 when the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeHeartbeatController'></a>

## NodeHeartbeatController Class

The heartbeat of a machine \(`node/heartbeat`, 04 §3\): the control channel a tray keeps open, which stores what it reports and answers what the machine must know \- the jobs to stop, whether one is claimable, the serials that fetch changed data, and the version rules\.

A machine with room for another job long-polls (`?wait=`, D39): the answer is held up to `maxWaitSeconds` and comes at once when there is a job to claim or to stop, or something wakes the machine. A standing condition - the kill switch, a stored stop, an old version - is held like any other answer, so it never makes a machine ask in a loop. The server's hold is capped at 55 s (the proxies cut at 60 s, D33). With `maxWaitSeconds = 0` every machine falls back to plain polling.

The kill switch does not 503 here: the heartbeat answers with its `Code` and the cancels, and nothing is claimed (D36). A machine below the minimum version is answered as usual - it keeps heartbeating, so the web still sees it (04 §7).

```csharp
public class NodeHeartbeatController : DiGi.WebAPI.Classes.WebAPIController
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.AspNetCore\.Mvc\.ControllerBase](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase 'Microsoft\.AspNetCore\.Mvc\.ControllerBase') → [DiGi\.WebAPI\.Classes\.WebAPIController](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.webapicontroller 'DiGi\.WebAPI\.Classes\.WebAPIController') → NodeHeartbeatController
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeHeartbeatController.NodeHeartbeatController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider)'></a>

## NodeHeartbeatController\(NodeServiceState, NodePostgreSQLConverter, NodeHeartbeatSignal, TimeProvider\) Constructor

Initializes a new instance of the [NodeHeartbeatController](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeHeartbeatController 'DiGi\.Node\.WebAPI\.Classes\.NodeHeartbeatController') class\.

```csharp
public NodeHeartbeatController(DiGi.Node.WebAPI.Classes.NodeServiceState nodeServiceState, DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal nodeHeartbeatSignal, System.TimeProvider timeProvider);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeHeartbeatController.NodeHeartbeatController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider).nodeServiceState'></a>

`nodeServiceState` [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState')

The settings of the running service\.

<a name='DiGi.Node.WebAPI.Classes.NodeHeartbeatController.NodeHeartbeatController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Classes.NodeHeartbeatController.NodeHeartbeatController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider).nodeHeartbeatSignal'></a>

`nodeHeartbeatSignal` [NodeHeartbeatSignal](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal 'DiGi\.Node\.WebAPI\.Classes\.NodeHeartbeatSignal')

The signal that wakes a held heartbeat\.

<a name='DiGi.Node.WebAPI.Classes.NodeHeartbeatController.NodeHeartbeatController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeHeartbeatController.HeartbeatAsync(int,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodeHeartbeatController\.HeartbeatAsync\(int, JsonObject, CancellationToken\) Method

Reports the state of a machine and takes the answer back \(04 §3\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> HeartbeatAsync(int wait, System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeHeartbeatController.HeartbeatAsync(int,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).wait'></a>

`wait` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The longest time the machine lets this request be held, in seconds; 0 polls\.

<a name='DiGi.Node.WebAPI.Classes.NodeHeartbeatController.HeartbeatAsync(int,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body, a [DiGi\.Node\.Classes\.NodeHeartbeatRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeheartbeatrequest 'DiGi\.Node\.Classes\.NodeHeartbeatRequest') \(D1\)\.

<a name='DiGi.Node.WebAPI.Classes.NodeHeartbeatController.HeartbeatAsync(int,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeHeartbeatResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeheartbeatresult 'DiGi\.Node\.Classes\.NodeHeartbeatResult'); 400 for an invalid body; 401 for no session or a machine that is gone; 503 when the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal'></a>

## NodeHeartbeatSignal Class

The in\-process signal that answers a held heartbeat at once \(04 §3\.3, D39\): inserting a job, a cancel, a changed serial or a removed machine wakes the machines it concerns, so a job waits about a second for its machine instead of a poll interval\. A changed minimum version or kill switch of `Node.json` wakes nobody: the heartbeat reads it again when its hold ends\.

One process hosts the extension today (D39); if it ever runs as several, this signal moves to PostgreSQL `LISTEN/NOTIFY`. A restart only makes the trays ask again.

```csharp
public class NodeHeartbeatSignal
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeHeartbeatSignal
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal.IsHeld(System.Guid)'></a>

## NodeHeartbeatSignal\.IsHeld\(Guid\) Method

Says whether a heartbeat of the machine is held open now, which counts as hearing from it \(04 §3, the derived status\)\.

```csharp
public bool IsHeld(System.Guid nodeId);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal.IsHeld(System.Guid).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True while a heartbeat is held\.

<a name='DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal.Register(System.Guid)'></a>

## NodeHeartbeatSignal\.Register\(Guid\) Method

Registers the waiter of a heartbeat, before the heartbeat reads what there is to say: a wake that arrives between that read and the wait is then kept by the waiter instead of being lost\.

A machine has one waiter. A second heartbeat of the same machine takes its place, and the one it replaced is completed with false, so it answers instead of being held with nobody able to wake it.

```csharp
public System.Threading.Tasks.TaskCompletionSource<bool> Register(System.Guid nodeId);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal.Register(System.Guid).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine whose heartbeat is held\.

#### Returns
[System\.Threading\.Tasks\.TaskCompletionSource&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.taskcompletionsource-1 'System\.Threading\.Tasks\.TaskCompletionSource\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.taskcompletionsource-1 'System\.Threading\.Tasks\.TaskCompletionSource\`1')  
The waiter, to give to [WaitAsync\(TaskCompletionSource&lt;bool&gt;, TimeSpan, CancellationToken\)](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal.WaitAsync(System.Threading.Tasks.TaskCompletionSource_bool_,System.TimeSpan,System.Threading.CancellationToken) 'DiGi\.Node\.WebAPI\.Classes\.NodeHeartbeatSignal\.WaitAsync\(System\.Threading\.Tasks\.TaskCompletionSource\<bool\>, System\.TimeSpan, System\.Threading\.CancellationToken\)') and afterwards to [Unregister\(Guid, TaskCompletionSource&lt;bool&gt;\)](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal.Unregister(System.Guid,System.Threading.Tasks.TaskCompletionSource_bool_) 'DiGi\.Node\.WebAPI\.Classes\.NodeHeartbeatSignal\.Unregister\(System\.Guid, System\.Threading\.Tasks\.TaskCompletionSource\<bool\>\)')\.

<a name='DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal.Unregister(System.Guid,System.Threading.Tasks.TaskCompletionSource_bool_)'></a>

## NodeHeartbeatSignal\.Unregister\(Guid, TaskCompletionSource\<bool\>\) Method

Removes the waiter of a heartbeat that is answered\. A newer waiter of the same machine stays\.

```csharp
public void Unregister(System.Guid nodeId, System.Threading.Tasks.TaskCompletionSource<bool> taskCompletionSource);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal.Unregister(System.Guid,System.Threading.Tasks.TaskCompletionSource_bool_).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine\.

<a name='DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal.Unregister(System.Guid,System.Threading.Tasks.TaskCompletionSource_bool_).taskCompletionSource'></a>

`taskCompletionSource` [System\.Threading\.Tasks\.TaskCompletionSource&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.taskcompletionsource-1 'System\.Threading\.Tasks\.TaskCompletionSource\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.taskcompletionsource-1 'System\.Threading\.Tasks\.TaskCompletionSource\`1')

The waiter [Register\(Guid\)](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal.Register(System.Guid) 'DiGi\.Node\.WebAPI\.Classes\.NodeHeartbeatSignal\.Register\(System\.Guid\)') gave\.

<a name='DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal.WaitAsync(System.Threading.Tasks.TaskCompletionSource_bool_,System.TimeSpan,System.Threading.CancellationToken)'></a>

## NodeHeartbeatSignal\.WaitAsync\(TaskCompletionSource\<bool\>, TimeSpan, CancellationToken\) Method

Holds the caller until something wakes its waiter or the wait runs out\.

```csharp
public static System.Threading.Tasks.Task<bool> WaitAsync(System.Threading.Tasks.TaskCompletionSource<bool> taskCompletionSource, System.TimeSpan maxWait, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal.WaitAsync(System.Threading.Tasks.TaskCompletionSource_bool_,System.TimeSpan,System.Threading.CancellationToken).taskCompletionSource'></a>

`taskCompletionSource` [System\.Threading\.Tasks\.TaskCompletionSource&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.taskcompletionsource-1 'System\.Threading\.Tasks\.TaskCompletionSource\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.taskcompletionsource-1 'System\.Threading\.Tasks\.TaskCompletionSource\`1')

The waiter [Register\(Guid\)](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal.Register(System.Guid) 'DiGi\.Node\.WebAPI\.Classes\.NodeHeartbeatSignal\.Register\(System\.Guid\)') gave\.

<a name='DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal.WaitAsync(System.Threading.Tasks.TaskCompletionSource_bool_,System.TimeSpan,System.Threading.CancellationToken).maxWait'></a>

`maxWait` [System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

The longest time to hold it, [System\.TimeSpan\.Zero](https://learn.microsoft.com/en-us/dotnet/api/system.timespan.zero 'System\.TimeSpan\.Zero') to not hold at all\.

<a name='DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal.WaitAsync(System.Threading.Tasks.TaskCompletionSource_bool_,System.TimeSpan,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the machine was woken; false when the wait ran out or was zero, or a newer heartbeat took its place\.

<a name='DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal.Wake(System.Guid)'></a>

## NodeHeartbeatSignal\.Wake\(Guid\) Method

Wakes the held heartbeat of one machine, if there is one\. A wake that finds nobody is not kept: the next heartbeat of the machine finds the state itself\.

```csharp
public void Wake(System.Guid nodeId);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal.Wake(System.Guid).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine\.

<a name='DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal.WakeAll()'></a>

## NodeHeartbeatSignal\.WakeAll\(\) Method

Wakes every held heartbeat: a new minimum version, a stop of everything or a server\-wide change concerns every machine\.

```csharp
public void WakeAll();
```

<a name='DiGi.Node.WebAPI.Classes.NodeJobArtifactsController'></a>

## NodeJobArtifactsController Class

The files of a job \(`node/jobs/{id}/artifacts`, 18 §5\.6\): it downloads its inputs and uploads its declared outputs, and nothing else\.

They accept the token of the job (04 §4.2), never the session of a machine or of a user. The uploads take a delivery token too, for a job that finished while its lease was gone. The kill switch does not stop them, because a job that runs may finish.

```csharp
public class NodeJobArtifactsController : DiGi.Node.WebAPI.Classes.NodeArtifactsControllerBase
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.AspNetCore\.Mvc\.ControllerBase](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase 'Microsoft\.AspNetCore\.Mvc\.ControllerBase') → [DiGi\.WebAPI\.Classes\.WebAPIController](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.webapicontroller 'DiGi\.WebAPI\.Classes\.WebAPIController') → [NodeArtifactsControllerBase](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeArtifactsControllerBase 'DiGi\.Node\.WebAPI\.Classes\.NodeArtifactsControllerBase') → NodeJobArtifactsController
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeJobArtifactsController.NodeJobArtifactsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,System.TimeProvider)'></a>

## NodeJobArtifactsController\(NodeServiceState, NodePostgreSQLConverter, NodeArtifactDisk, TimeProvider\) Constructor

Initializes a new instance of the [NodeJobArtifactsController](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeJobArtifactsController 'DiGi\.Node\.WebAPI\.Classes\.NodeJobArtifactsController') class\.

```csharp
public NodeJobArtifactsController(DiGi.Node.WebAPI.Classes.NodeServiceState nodeServiceState, DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodeArtifactDisk nodeArtifactDisk, System.TimeProvider timeProvider);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeJobArtifactsController.NodeJobArtifactsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,System.TimeProvider).nodeServiceState'></a>

`nodeServiceState` [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState')

The settings of the running service\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobArtifactsController.NodeJobArtifactsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,System.TimeProvider).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobArtifactsController.NodeJobArtifactsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,System.TimeProvider).nodeArtifactDisk'></a>

`nodeArtifactDisk` [NodeArtifactDisk](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeArtifactDisk 'DiGi\.Node\.WebAPI\.Classes\.NodeArtifactDisk')

The measure of the disk the artifacts lie on\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobArtifactsController.NodeJobArtifactsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,System.TimeProvider).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock of the service\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeJobArtifactsController.CommitAsync(System.Guid,System.Guid,System.Threading.CancellationToken)'></a>

## NodeJobArtifactsController\.CommitAsync\(Guid, Guid, CancellationToken\) Method

Ends the upload of an output: checks the whole content against the promised id, the types of the declared output and the type list of the package\. No object is made and no package is loaded for the check\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> CommitAsync(System.Guid id, System.Guid uploadId, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeJobArtifactsController.CommitAsync(System.Guid,System.Guid,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobArtifactsController.CommitAsync(System.Guid,System.Guid,System.Threading.CancellationToken).uploadId'></a>

`uploadId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The upload\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobArtifactsController.CommitAsync(System.Guid,System.Guid,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeArtifactResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeartifactresult 'DiGi\.Node\.Classes\.NodeArtifactResult'), also when it is asked again; 400 when the content is refused, which deletes the upload; 401 without a token of this job; 404 for an upload of another claim; 409 when a part is missing; 503 as for the start\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobArtifactsController.GetAsync(System.Guid,string,System.Threading.CancellationToken)'></a>

## NodeJobArtifactsController\.GetAsync\(Guid, string, CancellationToken\) Method

Downloads an input of the job as a gzip file\. A part of it can be asked for with `Range`\. Only the job token counts here, not a delivery token\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetAsync(System.Guid id, string? sha256, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeJobArtifactsController.GetAsync(System.Guid,string,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobArtifactsController.GetAsync(System.Guid,string,System.Threading.CancellationToken).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The id of the artifact\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobArtifactsController.GetAsync(System.Guid,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 or 206 with the file; 401 without a token of this job; 404 for an artifact that is no input of it, whether or not it exists; 410 when the file is gone from the server; 503 when it cannot be read\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobArtifactsController.PartAsync(System.Guid,System.Guid,string,System.Threading.CancellationToken)'></a>

## NodeJobArtifactsController\.PartAsync\(Guid, Guid, string, CancellationToken\) Method

Takes one part of an output: the raw bytes of one complete gzip stream of at most 64 MiB\. Parts may come in any order, and a part sent again replaces the first\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> PartAsync(System.Guid id, System.Guid uploadId, string? number, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeJobArtifactsController.PartAsync(System.Guid,System.Guid,string,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobArtifactsController.PartAsync(System.Guid,System.Guid,string,System.Threading.CancellationToken).uploadId'></a>

`uploadId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The upload\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobArtifactsController.PartAsync(System.Guid,System.Guid,string,System.Threading.CancellationToken).number'></a>

`number` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The number of the part, from 1\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobArtifactsController.PartAsync(System.Guid,System.Guid,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
204 when the part is kept; 400 when it is no complete gzip stream; 401 without a token of this job; 404 for an upload of another claim; 409 when it is committed, the quota is reached or the outputs are larger than the package says \(`OutputLimitExceeded`\); 413 over a limit; 429 when the unfinished uploads are too large together; 503 as for the start\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobArtifactsController.StartAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodeJobArtifactsController\.StartAsync\(Guid, JsonObject, CancellationToken\) Method

Starts the upload of an output of the job, named as in the manifest of its package\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> StartAsync(System.Guid id, System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeJobArtifactsController.StartAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobArtifactsController.StartAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

A [DiGi\.Node\.Classes\.NodeArtifactUploadRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeartifactuploadrequest 'DiGi\.Node\.Classes\.NodeArtifactUploadRequest') with its `OutputName`\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobArtifactsController.StartAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeArtifactUploadResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeartifactuploadresult 'DiGi\.Node\.Classes\.NodeArtifactUploadResult'); 400 for an output the package does not declare, or another kind or media type; 401 without a token of this job; 409 `QuotaExceeded`; 429 with too many unfinished uploads; 503 when the server is short of space \(`StorageFull`\) or the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController'></a>

## NodeJobsController Class

The jobs a machine runs \(`node/jobs`, 04 §4\): claim, start, progress, complete, fail, canceled, deliver, abandon and resume\.

Every transition carries its `claimId`, is claim-checked and idempotent: a repeat answers 200 with the current state (04 §1). The routes of a job a machine already holds are never refused for an old tray - only the claim is (426, 04 §7). The kill switch hands out nothing (a claim answers 204) but a held job finishes.

```csharp
public class NodeJobsController : DiGi.WebAPI.Classes.WebAPIController
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.AspNetCore\.Mvc\.ControllerBase](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase 'Microsoft\.AspNetCore\.Mvc\.ControllerBase') → [DiGi\.WebAPI\.Classes\.WebAPIController](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.webapicontroller 'DiGi\.WebAPI\.Classes\.WebAPIController') → NodeJobsController
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.NodeJobsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,DiGi.Node.Interfaces.IUserDirectory,System.TimeProvider)'></a>

## NodeJobsController\(NodeServiceState, NodePostgreSQLConverter, NodeHeartbeatSignal, NodeWorkflowSignal, IUserDirectory, TimeProvider\) Constructor

Initializes a new instance of the [NodeJobsController](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeJobsController 'DiGi\.Node\.WebAPI\.Classes\.NodeJobsController') class\.

```csharp
public NodeJobsController(DiGi.Node.WebAPI.Classes.NodeServiceState nodeServiceState, DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal nodeHeartbeatSignal, DiGi.Node.WebAPI.Classes.NodeWorkflowSignal nodeWorkflowSignal, DiGi.Node.Interfaces.IUserDirectory? userDirectory=null, System.TimeProvider? timeProvider=null);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.NodeJobsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,DiGi.Node.Interfaces.IUserDirectory,System.TimeProvider).nodeServiceState'></a>

`nodeServiceState` [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState')

The settings of the running service\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.NodeJobsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,DiGi.Node.Interfaces.IUserDirectory,System.TimeProvider).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.NodeJobsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,DiGi.Node.Interfaces.IUserDirectory,System.TimeProvider).nodeHeartbeatSignal'></a>

`nodeHeartbeatSignal` [NodeHeartbeatSignal](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal 'DiGi\.Node\.WebAPI\.Classes\.NodeHeartbeatSignal')

The signal that wakes held heartbeats when a job returns to the queue\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.NodeJobsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,DiGi.Node.Interfaces.IUserDirectory,System.TimeProvider).nodeWorkflowSignal'></a>

`nodeWorkflowSignal` [NodeWorkflowSignal](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeWorkflowSignal 'DiGi\.Node\.WebAPI\.Classes\.NodeWorkflowSignal')

The signal that a job ended, so its workflow goes on\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.NodeJobsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,DiGi.Node.Interfaces.IUserDirectory,System.TimeProvider).userDirectory'></a>

`userDirectory` [DiGi\.Node\.Interfaces\.IUserDirectory](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.iuserdirectory 'DiGi\.Node\.Interfaces\.IUserDirectory')

The accounts of the platform; null on a host without the user extension, and the claim then gives out nothing\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.NodeJobsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,DiGi.Node.Interfaces.IUserDirectory,System.TimeProvider).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.AbandonAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodeJobsController\.AbandonAsync\(Guid, JsonObject, CancellationToken\) Method

Gives the job back for now or for good \(04 §4, 16 §6\.3\): shutdown, sleep, exit, update, or a hand\-back\. The job becomes `Interrupted` at once, so nobody waits for the lease\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> AbandonAsync(System.Guid id, System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.AbandonAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.AbandonAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body, a [DiGi\.Node\.Classes\.NodeJobAbandonRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobabandonrequest 'DiGi\.Node\.Classes\.NodeJobAbandonRequest') \(D1\)\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.AbandonAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeJobStateResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobstateresult 'DiGi\.Node\.Classes\.NodeJobStateResult'); 401 without a session; 404 for another machine's job; 409 for a wrong claim or a hand\-back of a job that may not run again\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.AuthenticateAsync(System.Threading.CancellationToken)'></a>

## NodeJobsController\.AuthenticateAsync\(CancellationToken\) Method

Authenticates the request as a machine's session, refusing a pending key and a key past its rotation \(04 §2\.1 rule 6\)\.

```csharp
private System.Threading.Tasks.Task<DiGi.Node.WebAPI.Classes.NodeSessionIdentity?> AuthenticateAsync(System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.AuthenticateAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeSessionIdentity](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeSessionIdentity 'DiGi\.Node\.WebAPI\.Classes\.NodeSessionIdentity')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The machine, or null when the request is refused\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.CanceledAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodeJobsController\.CanceledAsync\(Guid, JsonObject, CancellationToken\) Method

Acknowledges a cancellation, or reports one made at the machine \(04 §4, 04 §5\): `CancelRequested → Canceled`, or `→ Queued` when the reason is `HandedBack`\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> CanceledAsync(System.Guid id, System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.CanceledAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.CanceledAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body, a [DiGi\.Node\.Classes\.NodeJobCanceledRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobcanceledrequest 'DiGi\.Node\.Classes\.NodeJobCanceledRequest') \(D1\)\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.CanceledAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeJobStateResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobstateresult 'DiGi\.Node\.Classes\.NodeJobStateResult'); 401 without a session; 404 for another machine's job; 409 for a wrong claim\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.ClaimAsync(System.Threading.CancellationToken)'></a>

## NodeJobsController\.ClaimAsync\(CancellationToken\) Method

Claims the next job this machine may run now \(04 §4\)\. Several jobs per machine, as its budget allows; the tray claims again while it has room\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> ClaimAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.ClaimAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeJobClaimResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobclaimresult 'DiGi\.Node\.Classes\.NodeJobClaimResult'); 204 when there is none or none fits, or the service is switched off; 401 without a session; 426 below the minimum version; 503 without the user directory or the database\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.CompleteAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodeJobsController\.CompleteAsync\(Guid, JsonObject, CancellationToken\) Method

Stores the result of a job and marks it succeeded \(04 §4\)\. Accepted from any claim while the job is not terminal, and for seven days after it expired; a repeat answers 200\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> CompleteAsync(System.Guid id, System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.CompleteAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.CompleteAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body, a [DiGi\.Node\.Classes\.NodeJobCompleteRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobcompleterequest 'DiGi\.Node\.Classes\.NodeJobCompleteRequest') \(D1\)\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.CompleteAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeJobStateResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobstateresult 'DiGi\.Node\.Classes\.NodeJobStateResult'); 400 without a JSON result; 401 without a session; 404 for another machine's job; 409 when the result is not used; 413 over 1 MiB of result\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.DeliverAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodeJobsController\.DeliverAsync\(Guid, JsonObject, CancellationToken\) Method

Asks for the delivery token that uploads the outputs of a job that finished while its lease was gone \(04 §4\.2, D20\)\. Only the node that made the claim\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> DeliverAsync(System.Guid id, System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.DeliverAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.DeliverAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body, a [DiGi\.Node\.Classes\.NodeJobRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobrequest 'DiGi\.Node\.Classes\.NodeJobRequest') \(D1\)\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.DeliverAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeJobDeliveryResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobdeliveryresult 'DiGi\.Node\.Classes\.NodeJobDeliveryResult'); 401 without a session; 404 for another machine's job; 409 when a complete of that claim would be refused or the creator has no access any more\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.FailAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodeJobsController\.FailAsync\(Guid, JsonObject, CancellationToken\) Method

Marks a job as failed, with the type and message of its error \(04 §4\)\. No stack traces from user packages\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> FailAsync(System.Guid id, System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.FailAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.FailAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body, a [DiGi\.Node\.Classes\.NodeJobFailRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobfailrequest 'DiGi\.Node\.Classes\.NodeJobFailRequest') \(D1\)\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.FailAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeJobStateResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobstateresult 'DiGi\.Node\.Classes\.NodeJobStateResult'); 400 for a body that cannot be read; 401 without a session; 404 for another machine's job; 409 for a wrong claim; 413 over 4 KB of message\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.GateAsync(DiGi.Node.WebAPI.Classes.NodeSessionIdentity,bool,System.Threading.CancellationToken)'></a>

## NodeJobsController\.GateAsync\(NodeSessionIdentity, bool, CancellationToken\) Method

The gates before the claim: the version rule of 04 §7 and the state of the service\. A held job's routes never see these\.

```csharp
private System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult?> GateAsync(DiGi.Node.WebAPI.Classes.NodeSessionIdentity nodeSessionIdentity, bool isClaim, System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.GateAsync(DiGi.Node.WebAPI.Classes.NodeSessionIdentity,bool,System.Threading.CancellationToken).nodeSessionIdentity'></a>

`nodeSessionIdentity` [NodeSessionIdentity](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeSessionIdentity 'DiGi\.Node\.WebAPI\.Classes\.NodeSessionIdentity')

The machine\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.GateAsync(DiGi.Node.WebAPI.Classes.NodeSessionIdentity,bool,System.Threading.CancellationToken).isClaim'></a>

`isClaim` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True on the claim, the only route these gates cover\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.GateAsync(DiGi.Node.WebAPI.Classes.NodeSessionIdentity,bool,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer to send instead, or null to go on\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.ProgressAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodeJobsController\.ProgressAsync\(Guid, JsonObject, CancellationToken\) Method

Reports progress of a running job and renews its lease \(04 §4\)\. An older `seq` or `checkpointSeq` is ignored; the answer says when the worker must stop\.

A report sooner than 2 s after the last one answers 429 and changes nothing - the lease is then younger than that - and a checkpoint sooner than 30 s after the stored one is ignored. Neither limit holds for a job that waits for its worker to stop.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> ProgressAsync(System.Guid id, System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.ProgressAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.ProgressAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body, a [DiGi\.Node\.Classes\.NodeJobProgressRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobprogressrequest 'DiGi\.Node\.Classes\.NodeJobProgressRequest') \(D1\)\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.ProgressAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeJobProgressResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobprogressresult 'DiGi\.Node\.Classes\.NodeJobProgressResult'); 400 for a body that cannot be read; 401 without a session; 404 for another machine's job; 409 for a wrong claim; 413 over 256 KiB of checkpoint; 429 for a report that came too soon\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.ReadRequest_TRequest_(System.Text.Json.Nodes.JsonObject,System.Func_System.Text.Json.Nodes.JsonObject,TRequest_,DiGi.Node.Classes.NodeJobMeasures)'></a>

## NodeJobsController\.ReadRequest\<TRequest\>\(JsonObject, Func\<JsonObject,TRequest\>, NodeJobMeasures\) Method

Reads the body of a job route\. The measures are read apart, so they never refuse a call and no type the sender names is bound\.

```csharp
private static TRequest? ReadRequest<TRequest>(System.Text.Json.Nodes.JsonObject? jsonObject, System.Func<System.Text.Json.Nodes.JsonObject?,TRequest> func, out DiGi.Node.Classes.NodeJobMeasures? nodeJobMeasures)
    where TRequest : class;
```
#### Type parameters

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.ReadRequest_TRequest_(System.Text.Json.Nodes.JsonObject,System.Func_System.Text.Json.Nodes.JsonObject,TRequest_,DiGi.Node.Classes.NodeJobMeasures).TRequest'></a>

`TRequest`

The request of the route\.
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.ReadRequest_TRequest_(System.Text.Json.Nodes.JsonObject,System.Func_System.Text.Json.Nodes.JsonObject,TRequest_,DiGi.Node.Classes.NodeJobMeasures).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body, or null\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.ReadRequest_TRequest_(System.Text.Json.Nodes.JsonObject,System.Func_System.Text.Json.Nodes.JsonObject,TRequest_,DiGi.Node.Classes.NodeJobMeasures).func'></a>

`func` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[TRequest](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeJobsController.ReadRequest_TRequest_(System.Text.Json.Nodes.JsonObject,System.Func_System.Text.Json.Nodes.JsonObject,TRequest_,DiGi.Node.Classes.NodeJobMeasures).TRequest 'DiGi\.Node\.WebAPI\.Classes\.NodeJobsController\.ReadRequest\<TRequest\>\(System\.Text\.Json\.Nodes\.JsonObject, System\.Func\<System\.Text\.Json\.Nodes\.JsonObject,TRequest\>, DiGi\.Node\.Classes\.NodeJobMeasures\)\.TRequest')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')

Builds the request from the body\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.ReadRequest_TRequest_(System.Text.Json.Nodes.JsonObject,System.Func_System.Text.Json.Nodes.JsonObject,TRequest_,DiGi.Node.Classes.NodeJobMeasures).nodeJobMeasures'></a>

`nodeJobMeasures` [DiGi\.Node\.Classes\.NodeJobMeasures](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobmeasures 'DiGi\.Node\.Classes\.NodeJobMeasures')

What the job used, or null\.

#### Returns
[TRequest](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeJobsController.ReadRequest_TRequest_(System.Text.Json.Nodes.JsonObject,System.Func_System.Text.Json.Nodes.JsonObject,TRequest_,DiGi.Node.Classes.NodeJobMeasures).TRequest 'DiGi\.Node\.WebAPI\.Classes\.NodeJobsController\.ReadRequest\<TRequest\>\(System\.Text\.Json\.Nodes\.JsonObject, System\.Func\<System\.Text\.Json\.Nodes\.JsonObject,TRequest\>, DiGi\.Node\.Classes\.NodeJobMeasures\)\.TRequest')  
The request, or null when a field of the body cannot be read, such as a claim that is not an id\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.ResumeAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodeJobsController\.ResumeAsync\(Guid, JsonObject, CancellationToken\) Method

Takes an interrupted job back \(04 §4, D59\): only the machine that held it, while no other has claimed it, up to the resume limit\. With a gone worker the job counts a new attempt and answers its checkpoint\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> ResumeAsync(System.Guid id, System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.ResumeAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.ResumeAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body, a [DiGi\.Node\.Classes\.NodeJobResumeRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobresumerequest 'DiGi\.Node\.Classes\.NodeJobResumeRequest') \(D1\)\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.ResumeAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeJobResumeResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobresumeresult 'DiGi\.Node\.Classes\.NodeJobResumeResult'); 401 without a session; 404 for another machine's job; 409 when it went elsewhere, was cancelled or the limit passed\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.Setting(System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,string,int)'></a>

## NodeJobsController\.Setting\(List\<NodeSettingResult\>, string, int\) Method

Reads one setting of the list, with the agreed value when nothing is stored\.

```csharp
private static int Setting(System.Collections.Generic.List<DiGi.Node.Classes.NodeSettingResult> nodeSettingResults, string key, int fallback);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.Setting(System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,string,int).nodeSettingResults'></a>

`nodeSettingResults` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeSettingResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodesettingresult 'DiGi\.Node\.Classes\.NodeSettingResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

The settings as they count now\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.Setting(System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,string,int).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The setting\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.Setting(System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,string,int).fallback'></a>

`fallback` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The value when the key is not in the list\.

#### Returns
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')  
The value\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.StartAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodeJobsController\.StartAsync\(Guid, JsonObject, CancellationToken\) Method

Reports that the worker started, after the package was verified: `claimed → running` \(04 §4\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> StartAsync(System.Guid id, System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.StartAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.StartAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body, a [DiGi\.Node\.Classes\.NodeJobRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobrequest 'DiGi\.Node\.Classes\.NodeJobRequest') \(D1\)\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.StartAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeJobStateResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobstateresult 'DiGi\.Node\.Classes\.NodeJobStateResult'); 401 without a session; 404 for another machine's job; 409 for a wrong claim or a job in another state\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.TransitionAsync(DiGi.Node.PostgreSQL.Classes.NodeTransitionResult,System.Guid,System.Guid,System.Guid,System.Threading.CancellationToken)'></a>

## NodeJobsController\.TransitionAsync\(NodeTransitionResult, Guid, Guid, Guid, CancellationToken\) Method

Maps the outcome of a job transition to its answer: a repeat answers 200 with the current state \(04 §1\)\. A job another machine holds answers 404 \- someone else's resource, never 403 \- while a wrong claim on one's own job, or a claim the machine made and lost, answers 409, a lease lost\.

```csharp
private System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> TransitionAsync(DiGi.Node.PostgreSQL.Classes.NodeTransitionResult nodeTransitionResult, System.Guid nodeId, System.Guid jobId, System.Guid claimId, System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.TransitionAsync(DiGi.Node.PostgreSQL.Classes.NodeTransitionResult,System.Guid,System.Guid,System.Guid,System.Threading.CancellationToken).nodeTransitionResult'></a>

`nodeTransitionResult` [DiGi\.Node\.PostgreSQL\.Classes\.NodeTransitionResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodetransitionresult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeTransitionResult')

What became of the transition\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.TransitionAsync(DiGi.Node.PostgreSQL.Classes.NodeTransitionResult,System.Guid,System.Guid,System.Guid,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine that asked\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.TransitionAsync(DiGi.Node.PostgreSQL.Classes.NodeTransitionResult,System.Guid,System.Guid,System.Guid,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.TransitionAsync(DiGi.Node.PostgreSQL.Classes.NodeTransitionResult,System.Guid,System.Guid,System.Guid,System.Threading.CancellationToken).claimId'></a>

`claimId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The claim the machine named\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.TransitionAsync(DiGi.Node.PostgreSQL.Classes.NodeTransitionResult,System.Guid,System.Guid,System.Guid,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.UnreadableRequestResult()'></a>

## NodeJobsController\.UnreadableRequestResult\(\) Method

Answers a body that cannot be read\.

```csharp
private static DiGi.Node.WebAPI.Classes.NodeErrorContentResult UnreadableRequestResult();
```

#### Returns
[NodeErrorContentResult](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeErrorContentResult 'DiGi\.Node\.WebAPI\.Classes\.NodeErrorContentResult')  
The 400 answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.WakeWhenQueued(DiGi.Node.PostgreSQL.Classes.NodeTransitionResult)'></a>

## NodeJobsController\.WakeWhenQueued\(NodeTransitionResult\) Method

Wakes the held heartbeats when a committed change put a job back into the queue \(04 §3\.3\)\.

```csharp
private void WakeWhenQueued(DiGi.Node.PostgreSQL.Classes.NodeTransitionResult nodeTransitionResult);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeJobsController.WakeWhenQueued(DiGi.Node.PostgreSQL.Classes.NodeTransitionResult).nodeTransitionResult'></a>

`nodeTransitionResult` [DiGi\.Node\.PostgreSQL\.Classes\.NodeTransitionResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodetransitionresult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeTransitionResult')

What became of the transition\.

<a name='DiGi.Node.WebAPI.Classes.NodeKeyController'></a>

## NodeKeyController Class

The two\-phase rotation of a node key \(`node/key`, 04 §2\.1 rule 6, D37\): the old key and the new one together sign the registration of the new one as pending, and a session opened by the pending key confirms it and ends the old one\.

These are the only routes a session of a key older than 30 days may call, and the only route a pending key's session may call is `rotate/confirm` (D2). Each request carries its own signature over a fresh challenge, so a copied session token cannot replace the key of a machine.

```csharp
public class NodeKeyController : DiGi.WebAPI.Classes.WebAPIController
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.AspNetCore\.Mvc\.ControllerBase](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase 'Microsoft\.AspNetCore\.Mvc\.ControllerBase') → [DiGi\.WebAPI\.Classes\.WebAPIController](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.webapicontroller 'DiGi\.WebAPI\.Classes\.WebAPIController') → NodeKeyController
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeKeyController.NodeKeyController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSessionChallengeStore)'></a>

## NodeKeyController\(NodePostgreSQLConverter, NodeSessionChallengeStore\) Constructor

Initializes a new instance of the [NodeKeyController](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeKeyController 'DiGi\.Node\.WebAPI\.Classes\.NodeKeyController') class\.

```csharp
public NodeKeyController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodeSessionChallengeStore nodeSessionChallengeStore);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeKeyController.NodeKeyController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSessionChallengeStore).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Classes.NodeKeyController.NodeKeyController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSessionChallengeStore).nodeSessionChallengeStore'></a>

`nodeSessionChallengeStore` [NodeSessionChallengeStore](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeSessionChallengeStore 'DiGi\.Node\.WebAPI\.Classes\.NodeSessionChallengeStore')

The challenges the server handed out\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeKeyController.ConfirmAsync(System.Threading.CancellationToken)'></a>

## NodeKeyController\.ConfirmAsync\(CancellationToken\) Method

Ends the rotation: a session opened by the pending key confirms it, the pending key becomes the key of the machine and the sessions of the old key go \(04 §2\.1 rule 6, D2\)\. The tray then deletes its old key\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> ConfirmAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeKeyController.ConfirmAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeIdResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeidresult 'DiGi\.Node\.Classes\.NodeIdResult'); 401 when the session is not the pending key's; 409 when the pending key lapsed or was replaced; 503 when the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeKeyController.RotateAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodeKeyController\.RotateAsync\(JsonObject, CancellationToken\) Method

Registers a new key of a machine as pending, signed by the old key and the new one \(04 §2\.6\)\. A repeat with the same key answers 200 and a new call replaces the pending one, so a pending rotation never blocks the next; unconfirmed, the old key stays valid for seven days\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> RotateAsync(System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeKeyController.RotateAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body, a [DiGi\.Node\.Classes\.NodeKeyRotateRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodekeyrotaterequest 'DiGi\.Node\.Classes\.NodeKeyRotateRequest') \(D1\)\.

<a name='DiGi.Node.WebAPI.Classes.NodeKeyController.RotateAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeIdResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeidresult 'DiGi\.Node\.Classes\.NodeIdResult'); 400 for an invalid body; 401 for a missing or wrong signature, challenge or session; 409 when the key is another machine's; 503 when the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeMachineController'></a>

## NodeMachineController Class

A machine removing itself \(`node/nodes`, 04 §2\.6\): signed by its key over a fresh challenge, and needing no session, so the uninstaller can call it after the tray has ended\.

The removal is the one of 04 §2.3: the machine is revoked, every grant on it ends and the jobs that name it are cancelled. Its next request gets 401.

```csharp
public class NodeMachineController : DiGi.WebAPI.Classes.WebAPIController
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.AspNetCore\.Mvc\.ControllerBase](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase 'Microsoft\.AspNetCore\.Mvc\.ControllerBase') → [DiGi\.WebAPI\.Classes\.WebAPIController](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.webapicontroller 'DiGi\.WebAPI\.Classes\.WebAPIController') → NodeMachineController
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeMachineController.NodeMachineController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSessionChallengeStore)'></a>

## NodeMachineController\(NodePostgreSQLConverter, NodeSessionChallengeStore\) Constructor

Initializes a new instance of the [NodeMachineController](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeMachineController 'DiGi\.Node\.WebAPI\.Classes\.NodeMachineController') class\.

```csharp
public NodeMachineController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodeSessionChallengeStore nodeSessionChallengeStore);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeMachineController.NodeMachineController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSessionChallengeStore).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Classes.NodeMachineController.NodeMachineController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSessionChallengeStore).nodeSessionChallengeStore'></a>

`nodeSessionChallengeStore` [NodeSessionChallengeStore](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeSessionChallengeStore 'DiGi\.Node\.WebAPI\.Classes\.NodeSessionChallengeStore')

The challenges the server handed out\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeMachineController.SelfRemoveAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodeMachineController\.SelfRemoveAsync\(JsonObject, CancellationToken\) Method

Removes the machine that sends the request \(04 §2\.6\)\. A repeat answers 200: the removal is idempotent\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> SelfRemoveAsync(System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeMachineController.SelfRemoveAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body, a [DiGi\.Node\.Classes\.NodeSelfRemoveRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeselfremoverequest 'DiGi\.Node\.Classes\.NodeSelfRemoveRequest') \(D1\)\.

<a name='DiGi.Node.WebAPI.Classes.NodeMachineController.SelfRemoveAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeIdResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeidresult 'DiGi\.Node\.Classes\.NodeIdResult'); 400 for an invalid body; 401 for a missing or wrong signature or challenge; 404 for a machine that is gone; 503 when the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeModelReadAttribute'></a>

## NodeModelReadAttribute Class

Applies the pause switch and the choice "See" to a read by an AI model: the Assistant, or a token that can start runs
\(19 §2 and §3\)\. Every other request passes, and the route judges its credential as before\.

```csharp
public sealed class NodeModelReadAttribute : System.Attribute, Microsoft.AspNetCore.Mvc.Filters.IAsyncActionFilter, Microsoft.AspNetCore.Mvc.Filters.IFilterMetadata
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [System\.Attribute](https://learn.microsoft.com/en-us/dotnet/api/system.attribute 'System\.Attribute') → NodeModelReadAttribute

Implements [Microsoft\.AspNetCore\.Mvc\.Filters\.IAsyncActionFilter](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.filters.iasyncactionfilter 'Microsoft\.AspNetCore\.Mvc\.Filters\.IAsyncActionFilter'), [Microsoft\.AspNetCore\.Mvc\.Filters\.IFilterMetadata](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.filters.ifiltermetadata 'Microsoft\.AspNetCore\.Mvc\.Filters\.IFilterMetadata')

<a name='DiGi.Node.WebAPI.Classes.NodeNullMailSender'></a>

## NodeNullMailSender Class

The mail sender of phase 1: it takes nothing, so `node.event.emailed_at` stays `NULL` \(D40\)\.

```csharp
public class NodeNullMailSender : DiGi.Node.Interfaces.INodeMailSender
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeNullMailSender

Implements [DiGi\.Node\.Interfaces\.INodeMailSender](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.inodemailsender 'DiGi\.Node\.Interfaces\.INodeMailSender')
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeNullMailSender.SendAsync(DiGi.Node.Classes.NodeUser,System.Collections.Generic.List_DiGi.Node.Classes.NodeEvent_,System.Threading.CancellationToken)'></a>

## NodeNullMailSender\.SendAsync\(NodeUser, List\<NodeEvent\>, CancellationToken\) Method

Takes no event\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<System.Guid>?> SendAsync(DiGi.Node.Classes.NodeUser nodeUser, System.Collections.Generic.List<DiGi.Node.Classes.NodeEvent> nodeEvents, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeNullMailSender.SendAsync(DiGi.Node.Classes.NodeUser,System.Collections.Generic.List_DiGi.Node.Classes.NodeEvent_,System.Threading.CancellationToken).nodeUser'></a>

`nodeUser` [DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')

The account and its address\.

<a name='DiGi.Node.WebAPI.Classes.NodeNullMailSender.SendAsync(DiGi.Node.Classes.NodeUser,System.Collections.Generic.List_DiGi.Node.Classes.NodeEvent_,System.Threading.CancellationToken).nodeEvents'></a>

`nodeEvents` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeEvent](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeevent 'DiGi\.Node\.Classes\.NodeEvent')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

The events that are not mailed yet\.

<a name='DiGi.Node.WebAPI.Classes.NodeNullMailSender.SendAsync(DiGi.Node.Classes.NodeUser,System.Collections.Generic.List_DiGi.Node.Classes.NodeEvent_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

Implements [SendAsync\(NodeUser, List&lt;NodeEvent&gt;, CancellationToken\)](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.inodemailsender.sendasync#digi-node-interfaces-inodemailsender-sendasync(digi-node-classes-nodeuser-system-collections-generic-list{digi-node-classes-nodeevent}-system-threading-cancellationtoken) 'DiGi\.Node\.Interfaces\.INodeMailSender\.SendAsync\(DiGi\.Node\.Classes\.NodeUser,System\.Collections\.Generic\.List\{DiGi\.Node\.Classes\.NodeEvent\},System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
Null\.

<a name='DiGi.Node.WebAPI.Classes.NodePackagesController'></a>

## NodePackagesController Class

The packages a machine downloads \(`node/packages`, 04 §4\): the ZIP and its signed manifest\.

Only a package referenced by a job this machine holds a lease on is served - anything else answers 404. The bytes are immutable: `Cache-Control: private, immutable` (D13), `ETag` the package's SHA-256 and `Accept-Ranges: bytes`, so an interrupted download continues (16 §8.4).

```csharp
public class NodePackagesController : DiGi.WebAPI.Classes.WebAPIController
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.AspNetCore\.Mvc\.ControllerBase](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase 'Microsoft\.AspNetCore\.Mvc\.ControllerBase') → [DiGi\.WebAPI\.Classes\.WebAPIController](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.webapicontroller 'DiGi\.WebAPI\.Classes\.WebAPIController') → NodePackagesController
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodePackagesController.NodePackagesController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter)'></a>

## NodePackagesController\(NodePostgreSQLConverter\) Constructor

Initializes a new instance of the [NodePackagesController](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodePackagesController 'DiGi\.Node\.WebAPI\.Classes\.NodePackagesController') class\.

```csharp
public NodePackagesController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodePackagesController.NodePackagesController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodePackagesController.ContentAsync(string,System.Threading.CancellationToken)'></a>

## NodePackagesController\.ContentAsync\(string, CancellationToken\) Method

Downloads the ZIP of a package \(04 §4\), resumable through `Range`\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> ContentAsync(string sha256, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodePackagesController.ContentAsync(string,System.Threading.CancellationToken).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 of the package ZIP, lowercase hexadecimal\.

<a name='DiGi.Node.WebAPI.Classes.NodePackagesController.ContentAsync(string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 or 206 with the bytes; 304 when the caller's copy is current; 401 without a session; 404 without a live lease on a job that uses the package\.

<a name='DiGi.Node.WebAPI.Classes.NodePackagesController.ManifestAsync(string,System.Threading.CancellationToken)'></a>

## NodePackagesController\.ManifestAsync\(string, CancellationToken\) Method

Downloads the signed manifest of a package \(04 §4\), verified before the ZIP is used \(06 §2\)\. The signed bytes are served as they were received \(D6\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> ManifestAsync(string sha256, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodePackagesController.ManifestAsync(string,System.Threading.CancellationToken).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 of the package ZIP, lowercase hexadecimal\.

<a name='DiGi.Node.WebAPI.Classes.NodePackagesController.ManifestAsync(string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeSignedManifestResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodesignedmanifestresult 'DiGi\.Node\.Classes\.NodeSignedManifestResult'); 401 without a session; 404 without a live lease on a job that uses the package\.

<a name='DiGi.Node.WebAPI.Classes.NodePairingController'></a>

## NodePairingController Class

The start of a pairing and the poll for its result \(`node/pairings`\), modelled on the OAuth 2\.0 Device Authorization Grant \(04 §2\)\. Anonymous: an unpaired tray holds no credential yet\.

The kill switch does not refuse the poll of a pairing already started - a machine keeps its identity while the service is off - but no new pairing starts (D36).

```csharp
public class NodePairingController : DiGi.WebAPI.Classes.WebAPIController
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.AspNetCore\.Mvc\.ControllerBase](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase 'Microsoft\.AspNetCore\.Mvc\.ControllerBase') → [DiGi\.WebAPI\.Classes\.WebAPIController](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.webapicontroller 'DiGi\.WebAPI\.Classes\.WebAPIController') → NodePairingController
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodePairingController.NodePairingController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodePairingLimiter,System.TimeProvider)'></a>

## NodePairingController\(NodeServiceState, NodePostgreSQLConverter, NodePairingLimiter, TimeProvider\) Constructor

Initializes a new instance of the [NodePairingController](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodePairingController 'DiGi\.Node\.WebAPI\.Classes\.NodePairingController') class\.

```csharp
public NodePairingController(DiGi.Node.WebAPI.Classes.NodeServiceState nodeServiceState, DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodePairingLimiter nodePairingLimiter, System.TimeProvider timeProvider);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodePairingController.NodePairingController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodePairingLimiter,System.TimeProvider).nodeServiceState'></a>

`nodeServiceState` [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState')

The settings of the running service\.

<a name='DiGi.Node.WebAPI.Classes.NodePairingController.NodePairingController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodePairingLimiter,System.TimeProvider).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Classes.NodePairingController.NodePairingController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodePairingLimiter,System.TimeProvider).nodePairingLimiter'></a>

`nodePairingLimiter` [NodePairingLimiter](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodePairingLimiter 'DiGi\.Node\.WebAPI\.Classes\.NodePairingLimiter')

The counters of the pairing limits\.

<a name='DiGi.Node.WebAPI.Classes.NodePairingController.NodePairingController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodePairingLimiter,System.TimeProvider).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodePairingController.StartAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodePairingController\.StartAsync\(JsonObject, CancellationToken\) Method

Starts a pairing: the tray reports its machine and public key and receives the two codes it trades with the user \(04 §2\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> StartAsync(System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodePairingController.StartAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body, a [DiGi\.Node\.Classes\.NodePairingRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepairingrequest 'DiGi\.Node\.Classes\.NodePairingRequest') \(D1\)\.

<a name='DiGi.Node.WebAPI.Classes.NodePairingController.StartAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodePairingResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepairingresult 'DiGi\.Node\.Classes\.NodePairingResult'); 400 for an invalid body; 409 when the key is another machine's; 413 over the body limit; 429 over a pairing limit; 503 when the service is off or the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodePairingController.TokenAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodePairingController\.TokenAsync\(JsonObject, CancellationToken\) Method

The tray's poll for the result of its pairing, signed by the key it registered \(04 §2\.1 rule 4\)\. No secret is issued: the answer is only the machine id, so a repeat within two minutes of the first answer answers the same\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> TokenAsync(System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodePairingController.TokenAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body, a [DiGi\.Node\.Classes\.NodePairingTokenRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepairingtokenrequest 'DiGi\.Node\.Classes\.NodePairingTokenRequest') \(D1\)\.

<a name='DiGi.Node.WebAPI.Classes.NodePairingController.TokenAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeIdResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeidresult 'DiGi\.Node\.Classes\.NodeIdResult'); 400 with `authorization_pending`, `slow_down` or `expired_token`; 401 for a wrong signature\.

<a name='DiGi.Node.WebAPI.Classes.NodePairingLimiter'></a>

## NodePairingLimiter Class

Counts the pairing attempts that are limited in code \(04 §8\): ten pairing starts per address per hour, one hundred from all addresses together, ten failed approvals of one account per hour followed by a one\-hour lockout, five failed lookups or approvals of one pairing code, and one poll of a device code sooner than every five seconds\.

The counters live in this process (D8) and age out with their windows, so a restart clears them; that costs nothing because every window is short. A pairing code's counter is keyed on the code as typed and keeps for a day, which is far longer than any code lives.

Which address a request is counted against is decided by [DiGi\.WebAPI\.Query\.ClientAddress\(Microsoft\.AspNetCore\.Http\.HttpContext,DiGi\.WebAPI\.Classes\.ClientAddressOptions\)](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.query.clientaddress#digi-webapi-query-clientaddress(microsoft-aspnetcore-http-httpcontext-digi-webapi-classes-clientaddressoptions) 'DiGi\.WebAPI\.Query\.ClientAddress\(Microsoft\.AspNetCore\.Http\.HttpContext,DiGi\.WebAPI\.Classes\.ClientAddressOptions\)') with the options this limiter was created with - one rule shared by every limit that is per address (DiGi-Organization/DiGi.WebAPI#9).

```csharp
public class NodePairingLimiter
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodePairingLimiter
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodePairingLimiter.NodePairingLimiter(DiGi.WebAPI.Classes.ClientAddressOptions,System.TimeProvider)'></a>

## NodePairingLimiter\(ClientAddressOptions, TimeProvider\) Constructor

Initializes a new instance of the [NodePairingLimiter](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodePairingLimiter 'DiGi\.Node\.WebAPI\.Classes\.NodePairingLimiter') class\.

```csharp
public NodePairingLimiter(DiGi.WebAPI.Classes.ClientAddressOptions? clientAddressOptions=null, System.TimeProvider? timeProvider=null);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodePairingLimiter.NodePairingLimiter(DiGi.WebAPI.Classes.ClientAddressOptions,System.TimeProvider).clientAddressOptions'></a>

`clientAddressOptions` [DiGi\.WebAPI\.Classes\.ClientAddressOptions](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.clientaddressoptions 'DiGi\.WebAPI\.Classes\.ClientAddressOptions')

The proxies and relays whose forwarded headers are accepted when an address is resolved; null trusts nobody\.

<a name='DiGi.Node.WebAPI.Classes.NodePairingLimiter.NodePairingLimiter(DiGi.WebAPI.Classes.ClientAddressOptions,System.TimeProvider).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock the windows are measured against; null uses [System\.TimeProvider\.System](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider.system 'System\.TimeProvider\.System')\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodePairingLimiter.ApprovalLockout(int)'></a>

## NodePairingLimiter\.ApprovalLockout\(int\) Method

Answers how long the account may not approve a pairing, or null while it may\.

```csharp
public System.Nullable<System.TimeSpan> ApprovalLockout(int userId);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodePairingLimiter.ApprovalLockout(int).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The time left of the lockout, or null when there is none\.

<a name='DiGi.Node.WebAPI.Classes.NodePairingLimiter.ClientAddress(Microsoft.AspNetCore.Http.HttpContext)'></a>

## NodePairingLimiter\.ClientAddress\(HttpContext\) Method

The address a request is counted against, the shared rule of [DiGi\.WebAPI\.Query\.ClientAddress\(Microsoft\.AspNetCore\.Http\.HttpContext,DiGi\.WebAPI\.Classes\.ClientAddressOptions\)](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.query.clientaddress#digi-webapi-query-clientaddress(microsoft-aspnetcore-http-httpcontext-digi-webapi-classes-clientaddressoptions) 'DiGi\.WebAPI\.Query\.ClientAddress\(Microsoft\.AspNetCore\.Http\.HttpContext,DiGi\.WebAPI\.Classes\.ClientAddressOptions\)')\.

```csharp
public string? ClientAddress(Microsoft.AspNetCore.Http.HttpContext? httpContext);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodePairingLimiter.ClientAddress(Microsoft.AspNetCore.Http.HttpContext).httpContext'></a>

`httpContext` [Microsoft\.AspNetCore\.Http\.HttpContext](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.http.httpcontext 'Microsoft\.AspNetCore\.Http\.HttpContext')

The request\. This value can be null\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The address to count against, or null when the request names none\.

<a name='DiGi.Node.WebAPI.Classes.NodePairingLimiter.IsCodeInvalid(string)'></a>

## NodePairingLimiter\.IsCodeInvalid\(string\) Method

Answers whether the pairing code had its five failed lookups or approvals and is invalid now\.

```csharp
public bool IsCodeInvalid(string? codeKey);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodePairingLimiter.IsCodeInvalid(string).codeKey'></a>

`codeKey` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The pairing code as the caller typed it, normalized by the route\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the code is invalid and every further use answers 404\.

<a name='DiGi.Node.WebAPI.Classes.NodePairingLimiter.RecordApprovalFailure(int)'></a>

## NodePairingLimiter\.RecordApprovalFailure\(int\) Method

Counts one failed pairing approval of an account\. A failure inside a lockout is not counted, so the Security event is raised once at the start of the lockout\.

```csharp
public bool RecordApprovalFailure(int userId);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodePairingLimiter.RecordApprovalFailure(int).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account that tried to approve\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when this failure put the account into a fresh one\-hour lockout, which calls for a Security event\.

<a name='DiGi.Node.WebAPI.Classes.NodePairingLimiter.RecordCodeFailure(string)'></a>

## NodePairingLimiter\.RecordCodeFailure\(string\) Method

Counts one failed lookup or approval of a pairing code\.

```csharp
public bool RecordCodeFailure(string? codeKey);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodePairingLimiter.RecordCodeFailure(string).codeKey'></a>

`codeKey` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The pairing code as the caller typed it, normalized by the route\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when this failure made the code invalid\.

<a name='DiGi.Node.WebAPI.Classes.NodePairingLimiter.RecordPoll(string)'></a>

## NodePairingLimiter\.RecordPoll\(string\) Method

Records one poll of a device code and answers how long the tray must wait before polling again, or null when the poll was in time\.

```csharp
public System.Nullable<System.TimeSpan> RecordPoll(string? deviceCodeHash);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodePairingLimiter.RecordPoll(string).deviceCodeHash'></a>

`deviceCodeHash` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The hash of the device code, the identifier of the pairing\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The time still to wait, or null when the poll is allowed\.

<a name='DiGi.Node.WebAPI.Classes.NodePairingLimiter.ReleaseApproval(int)'></a>

## NodePairingLimiter\.ReleaseApproval\(int\) Method

Gives back an attempt taken with [ReserveApproval\(int\)](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodePairingLimiter.ReserveApproval(int) 'DiGi\.Node\.WebAPI\.Classes\.NodePairingLimiter\.ReserveApproval\(int\)')\. A failure stays counted through [RecordApprovalFailure\(int\)](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodePairingLimiter.RecordApprovalFailure(int) 'DiGi\.Node\.WebAPI\.Classes\.NodePairingLimiter\.RecordApprovalFailure\(int\)')\.

```csharp
public void ReleaseApproval(int userId);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodePairingLimiter.ReleaseApproval(int).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.WebAPI.Classes.NodePairingLimiter.ReserveApproval(int)'></a>

## NodePairingLimiter\.ReserveApproval\(int\) Method

Takes one of the approval attempts an account has left, in one step, so that approvals sent at the same time cannot all pass before the first failure is counted\. Every attempt taken is given back with [ReleaseApproval\(int\)](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodePairingLimiter.ReleaseApproval(int) 'DiGi\.Node\.WebAPI\.Classes\.NodePairingLimiter\.ReleaseApproval\(int\)') once its outcome is recorded\.

```csharp
public System.Nullable<System.TimeSpan> ReserveApproval(int userId);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodePairingLimiter.ReserveApproval(int).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
Null when the attempt may go on; otherwise how long the account has to wait, and nothing is taken\.

<a name='DiGi.Node.WebAPI.Classes.NodePairingLimiter.TryEndServerLimit()'></a>

## NodePairingLimiter\.TryEndServerLimit\(\) Method

Says once whether the budget of all addresses together is over, so that the operator alarm of it can end \(D92\): true after a start was accepted that followed a refusal by this budget, and also for the first start of a new process, which has a fresh budget\. A second call answers false until the budget is used up and recovers again\.

```csharp
public bool TryEndServerLimit();
```

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the alarm of the budget should be ended now; false otherwise\.

<a name='DiGi.Node.WebAPI.Classes.NodePairingLimiter.TryStartPairing(string,bool)'></a>

## NodePairingLimiter\.TryStartPairing\(string, bool\) Method

Counts one pairing start and answers whether it is within both start limits\.

```csharp
public bool TryStartPairing(string? address, out bool serverLimitReached);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodePairingLimiter.TryStartPairing(string,bool).address'></a>

`address` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The address the request came from, as [ClientAddress\(HttpContext\)](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodePairingLimiter.ClientAddress(Microsoft.AspNetCore.Http.HttpContext) 'DiGi\.Node\.WebAPI\.Classes\.NodePairingLimiter\.ClientAddress\(Microsoft\.AspNetCore\.Http\.HttpContext\)') answered it\.

<a name='DiGi.Node.WebAPI.Classes.NodePairingLimiter.TryStartPairing(string,bool).serverLimitReached'></a>

`serverLimitReached` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True when the limit of all addresses together is the one that refused, which calls for an operator alarm \(D92\)\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the pairing may start; false when a limit is reached\.

<a name='DiGi.Node.WebAPI.Classes.NodeReleaseController'></a>

## NodeReleaseController Class

The releases of DiGi Node \(`node/releases`\)\. Anonymous: the download page reads it before anybody signs in\.

Releases are not published through a route; the deployment copies the signed files to the releases folder. What a tray trusts is their signature, not this server. The kill switch does not apply here, because it guards the routes under `node/user/` and the machines.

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

<a name='DiGi.Node.WebAPI.Classes.NodeReleaseController.FileAsync(string,System.Threading.CancellationToken)'></a>

## NodeReleaseController\.FileAsync\(string, CancellationToken\) Method

Returns a file of a release: the signed index, the installer or an update package\. A part of it can be asked for with `Range`, so a broken download goes on where it stopped\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> FileAsync(string? fileName, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeReleaseController.FileAsync(string,System.Threading.CancellationToken).fileName'></a>

`fileName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the file; only the names of [DiGi\.Node\.Query\.IsReleaseFileName\(System\.String\)](https://learn.microsoft.com/en-us/dotnet/api/digi.node.query.isreleasefilename#digi-node-query-isreleasefilename(system-string) 'DiGi\.Node\.Query\.IsReleaseFileName\(System\.String\)') are served\.

<a name='DiGi.Node.WebAPI.Classes.NodeReleaseController.FileAsync(string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 or 206 with the file; 404 for another name or a file that is not published; 503 while the file cannot be opened\.

<a name='DiGi.Node.WebAPI.Classes.NodeReleaseController.KeysAsync(System.Threading.CancellationToken)'></a>

## NodeReleaseController\.KeysAsync\(CancellationToken\) Method

Returns the list of server keys with the signature of a release key\. The tray checks the signature and the serial\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> KeysAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeReleaseController.KeysAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeSignedContent](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodesignedcontent 'DiGi\.Node\.Classes\.NodeSignedContent'); 404 when no list is published; 503 when it cannot be read\.

<a name='DiGi.Node.WebAPI.Classes.NodeResultOverviewCache'></a>

## NodeResultOverviewCache Class

The comparisons of stored results made for the overview, each kept for `Duration.ResultOverviewKept` \(25 §4\.3\)\. They are lost when the host stops, and made again when asked\.

A comparison holds shared data every account can read, so one serves every account.

```csharp
public class NodeResultOverviewCache
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeResultOverviewCache
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeResultOverviewCache.NodeResultOverviewCache(System.TimeProvider)'></a>

## NodeResultOverviewCache\(TimeProvider\) Constructor

Initializes a new instance of the [NodeResultOverviewCache](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeResultOverviewCache 'DiGi\.Node\.WebAPI\.Classes\.NodeResultOverviewCache') class\.

```csharp
public NodeResultOverviewCache(System.TimeProvider? timeProvider=null);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeResultOverviewCache.NodeResultOverviewCache(System.TimeProvider).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeResultOverviewCache.Set(string,System.Collections.Generic.Dictionary_string,System.Collections.Generic.Dictionary_double,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationState__)'></a>

## NodeResultOverviewCache\.Set\(string, Dictionary\<string,Dictionary\<double,BuildingSolarRadiationState\>\>\) Method

Keeps a comparison, and forgets those kept long enough\.

```csharp
public void Set(string key, System.Collections.Generic.Dictionary<string,System.Collections.Generic.Dictionary<double,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationState>> states);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeResultOverviewCache.Set(string,System.Collections.Generic.Dictionary_string,System.Collections.Generic.Dictionary_double,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationState__).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

What was compared, as `Query.NodeResultOverviewKey` names it\.

<a name='DiGi.Node.WebAPI.Classes.NodeResultOverviewCache.Set(string,System.Collections.Generic.Dictionary_string,System.Collections.Generic.Dictionary_double,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationState__).states'></a>

`states` [System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[DiGi\.GIS\.PostgreSQL\.Solar\.Enums\.BuildingSolarRadiationState](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.postgresql.solar.enums.buildingsolarradiationstate 'DiGi\.GIS\.PostgreSQL\.Solar\.Enums\.BuildingSolarRadiationState')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')

The states by the reference of the building and the radius\. The cache keeps it; do not change it afterwards\.

<a name='DiGi.Node.WebAPI.Classes.NodeResultOverviewCache.TryGet(string,System.Collections.Generic.Dictionary_string,System.Collections.Generic.Dictionary_double,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationState__,System.DateTimeOffset)'></a>

## NodeResultOverviewCache\.TryGet\(string, Dictionary\<string,Dictionary\<double,BuildingSolarRadiationState\>\>, DateTimeOffset\) Method

Gets a kept comparison\.

```csharp
public bool TryGet(string key, out System.Collections.Generic.Dictionary<string,System.Collections.Generic.Dictionary<double,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationState>>? states, out System.DateTimeOffset computedAt);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeResultOverviewCache.TryGet(string,System.Collections.Generic.Dictionary_string,System.Collections.Generic.Dictionary_double,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationState__,System.DateTimeOffset).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

What was compared\.

<a name='DiGi.Node.WebAPI.Classes.NodeResultOverviewCache.TryGet(string,System.Collections.Generic.Dictionary_string,System.Collections.Generic.Dictionary_double,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationState__,System.DateTimeOffset).states'></a>

`states` [System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[DiGi\.GIS\.PostgreSQL\.Solar\.Enums\.BuildingSolarRadiationState](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.postgresql.solar.enums.buildingsolarradiationstate 'DiGi\.GIS\.PostgreSQL\.Solar\.Enums\.BuildingSolarRadiationState')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')

The states by the reference of the building and the radius; not to be changed\.

<a name='DiGi.Node.WebAPI.Classes.NodeResultOverviewCache.TryGet(string,System.Collections.Generic.Dictionary_string,System.Collections.Generic.Dictionary_double,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationState__,System.DateTimeOffset).computedAt'></a>

`computedAt` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

When the comparison was made\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when one is kept that is not too old\.

<a name='DiGi.Node.WebAPI.Classes.NodeResultServerStep'></a>

## NodeResultServerStep Class

The step `server.result` \(18 §7\): what it is given becomes the result of the workflow, whatever its type\. It writes no shared data\.

```csharp
public class NodeResultServerStep : DiGi.Node.WebAPI.Interfaces.INodeServerStep
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeResultServerStep

Implements [INodeServerStep](DiGi.Node.WebAPI.Interfaces.md#DiGi.Node.WebAPI.Interfaces.INodeServerStep 'DiGi\.Node\.WebAPI\.Interfaces\.INodeServerStep')
### Properties

<a name='DiGi.Node.WebAPI.Classes.NodeResultServerStep.PackageManifest'></a>

## NodeResultServerStep\.PackageManifest Property

Gets its name, its version and its one input and output, which take every kind and type\.

```csharp
public DiGi.Node.Classes.PackageManifest PackageManifest { get; }
```

Implements [PackageManifest](DiGi.Node.WebAPI.Interfaces.md#DiGi.Node.WebAPI.Interfaces.INodeServerStep.PackageManifest 'DiGi\.Node\.WebAPI\.Interfaces\.INodeServerStep\.PackageManifest')

#### Property Value
[DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')

<a name='DiGi.Node.WebAPI.Classes.NodeResultServerStep.Timeout'></a>

## NodeResultServerStep\.Timeout Property

Gets the longest time one run may take\.

```csharp
public System.TimeSpan Timeout { get; }
```

Implements [Timeout](DiGi.Node.WebAPI.Interfaces.md#DiGi.Node.WebAPI.Interfaces.INodeServerStep.Timeout 'DiGi\.Node\.WebAPI\.Interfaces\.INodeServerStep\.Timeout')

#### Property Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeResultServerStep.ExecuteAsync(DiGi.Node.WebAPI.Classes.NodeServerStepContext,System.Threading.CancellationToken)'></a>

## NodeResultServerStep\.ExecuteAsync\(NodeServerStepContext, CancellationToken\) Method

Gives back what it is given\. The end of the workflow marks the outputs of its last steps as its result\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.WebAPI.Classes.NodeServerStepResult> ExecuteAsync(DiGi.Node.WebAPI.Classes.NodeServerStepContext nodeServerStepContext, System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeResultServerStep.ExecuteAsync(DiGi.Node.WebAPI.Classes.NodeServerStepContext,System.Threading.CancellationToken).nodeServerStepContext'></a>

`nodeServerStepContext` [NodeServerStepContext](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServerStepContext 'DiGi\.Node\.WebAPI\.Classes\.NodeServerStepContext')

What it works on\.

<a name='DiGi.Node.WebAPI.Classes.NodeResultServerStep.ExecuteAsync(DiGi.Node.WebAPI.Classes.NodeServerStepContext,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

Implements [ExecuteAsync\(NodeServerStepContext, CancellationToken\)](DiGi.Node.WebAPI.Interfaces.md#DiGi.Node.WebAPI.Interfaces.INodeServerStep.ExecuteAsync(DiGi.Node.WebAPI.Classes.NodeServerStepContext,System.Threading.CancellationToken) 'DiGi\.Node\.WebAPI\.Interfaces\.INodeServerStep\.ExecuteAsync\(DiGi\.Node\.WebAPI\.Classes\.NodeServerStepContext, System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeServerStepResult](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServerStepResult 'DiGi\.Node\.WebAPI\.Classes\.NodeServerStepResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The inputs as outputs\.

<a name='DiGi.Node.WebAPI.Classes.NodeRunCaller'></a>

## NodeRunCaller Class

Who asks for a run or a cancel, derived from the credential and never from the body \(19 §7\)\.

```csharp
public class NodeRunCaller
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeRunCaller
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeRunCaller.NodeRunCaller(DiGi.Node.Classes.NodeUserResult,System.Nullable_DiGi.Node.Enums.NodeJobCreator_,DiGi.WebAPI.Classes.AccessTokenIdentity)'></a>

## NodeRunCaller\(NodeUserResult, Nullable\<NodeJobCreator\>, AccessTokenIdentity\) Constructor

Initializes a new instance of the [NodeRunCaller](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeRunCaller 'DiGi\.Node\.WebAPI\.Classes\.NodeRunCaller') class\.

```csharp
public NodeRunCaller(DiGi.Node.Classes.NodeUserResult? nodeUserResult, System.Nullable<DiGi.Node.Enums.NodeJobCreator> nodeJobCreator, DiGi.WebAPI.Classes.AccessTokenIdentity? accessTokenIdentity);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeRunCaller.NodeRunCaller(DiGi.Node.Classes.NodeUserResult,System.Nullable_DiGi.Node.Enums.NodeJobCreator_,DiGi.WebAPI.Classes.AccessTokenIdentity).nodeUserResult'></a>

`nodeUserResult` [DiGi\.Node\.Classes\.NodeUserResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuserresult 'DiGi\.Node\.Classes\.NodeUserResult')

The account, holding none without a credential; null when it cannot be read\.

<a name='DiGi.Node.WebAPI.Classes.NodeRunCaller.NodeRunCaller(DiGi.Node.Classes.NodeUserResult,System.Nullable_DiGi.Node.Enums.NodeJobCreator_,DiGi.WebAPI.Classes.AccessTokenIdentity).nodeJobCreator'></a>

`nodeJobCreator` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[DiGi\.Node\.Enums\.NodeJobCreator](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobcreator 'DiGi\.Node\.Enums\.NodeJobCreator')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The user, the AI Assistant or an access token; null for an unknown value of the subject header\.

<a name='DiGi.Node.WebAPI.Classes.NodeRunCaller.NodeRunCaller(DiGi.Node.Classes.NodeUserResult,System.Nullable_DiGi.Node.Enums.NodeJobCreator_,DiGi.WebAPI.Classes.AccessTokenIdentity).accessTokenIdentity'></a>

`accessTokenIdentity` [DiGi\.WebAPI\.Classes\.AccessTokenIdentity](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.accesstokenidentity 'DiGi\.WebAPI\.Classes\.AccessTokenIdentity')

The access token, or null for a session\.
### Properties

<a name='DiGi.Node.WebAPI.Classes.NodeRunCaller.AccessTokenIdentity'></a>

## NodeRunCaller\.AccessTokenIdentity Property

Gets the access token, or null for a session\.

```csharp
public DiGi.WebAPI.Classes.AccessTokenIdentity? AccessTokenIdentity { get; }
```

#### Property Value
[DiGi\.WebAPI\.Classes\.AccessTokenIdentity](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.accesstokenidentity 'DiGi\.WebAPI\.Classes\.AccessTokenIdentity')

<a name='DiGi.Node.WebAPI.Classes.NodeRunCaller.CreatedBy'></a>

## NodeRunCaller\.CreatedBy Property

Gets who asks; null for an unknown value of the subject header\.

```csharp
public System.Nullable<DiGi.Node.Enums.NodeJobCreator> CreatedBy { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[DiGi\.Node\.Enums\.NodeJobCreator](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobcreator 'DiGi\.Node\.Enums\.NodeJobCreator')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.WebAPI.Classes.NodeRunCaller.NodeUserResult'></a>

## NodeRunCaller\.NodeUserResult Property

Gets the account, holding none without a credential; null when it cannot be read\.

```csharp
public DiGi.Node.Classes.NodeUserResult? NodeUserResult { get; }
```

#### Property Value
[DiGi\.Node\.Classes\.NodeUserResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuserresult 'DiGi\.Node\.Classes\.NodeUserResult')

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepContext'></a>

## NodeServerStepContext Class

What a server step works on\.

```csharp
public class NodeServerStepContext
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeServerStepContext
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepContext.NodeServerStepContext(int,System.Guid,string,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.List_string__,bool,string)'></a>

## NodeServerStepContext\(int, Guid, string, IReadOnlyDictionary\<string,List\<string\>\>, bool, string\) Constructor

Initializes a new instance of the [NodeServerStepContext](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServerStepContext 'DiGi\.Node\.WebAPI\.Classes\.NodeServerStepContext') class\.

```csharp
public NodeServerStepContext(int userId, System.Guid workflowId, string parametersJson, System.Collections.Generic.IReadOnlyDictionary<string,System.Collections.Generic.List<string>> inputs, bool isTrial=false, string? stepId=null);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepContext.NodeServerStepContext(int,System.Guid,string,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.List_string__,bool,string).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account that owns the workflow\. A step reads and writes only what this account may\.

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepContext.NodeServerStepContext(int,System.Guid,string,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.List_string__,bool,string).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepContext.NodeServerStepContext(int,System.Guid,string,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.List_string__,bool,string).parametersJson'></a>

`parametersJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The parameters of the step\.

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepContext.NodeServerStepContext(int,System.Guid,string,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.List_string__,bool,string).inputs'></a>

`inputs` [System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

The ids of the artifacts of each input, in their order\.

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepContext.NodeServerStepContext(int,System.Guid,string,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.List_string__,bool,string).isTrial'></a>

`isTrial` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True for a trial run \(25 §3\.3\): a source gives a few elements and nothing is written to shared data\.

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepContext.NodeServerStepContext(int,System.Guid,string,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.List_string__,bool,string).stepId'></a>

`stepId` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The id of the step in its workflow, or null when it is not known\.
### Properties

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepContext.Inputs'></a>

## NodeServerStepContext\.Inputs Property

Gets the ids of the artifacts of each input, in their order\.

```csharp
public System.Collections.Generic.IReadOnlyDictionary<string,System.Collections.Generic.List<string>> Inputs { get; }
```

#### Property Value
[System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepContext.IsTrial'></a>

## NodeServerStepContext\.IsTrial Property

Gets whether the run is a trial: a source gives a few elements and nothing is written to shared data\.

```csharp
public bool IsTrial { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepContext.ParametersJson'></a>

## NodeServerStepContext\.ParametersJson Property

Gets the parameters of the step\.

```csharp
public string ParametersJson { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepContext.StepId'></a>

## NodeServerStepContext\.StepId Property

Gets the id of the step in its workflow, or null when it is not known\.

```csharp
public string? StepId { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepContext.UserId'></a>

## NodeServerStepContext\.UserId Property

Gets the account that owns the workflow\. A step reads and writes only what this account may\.

```csharp
public int UserId { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepContext.WorkflowId'></a>

## NodeServerStepContext\.WorkflowId Property

Gets the workflow\.

```csharp
public System.Guid WorkflowId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepItem'></a>

## NodeServerStepItem Class

A server step that waits or runs: a step of a workflow, or the check of what a user uploaded \(`server.upload`\)\.

```csharp
public class NodeServerStepItem
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeServerStepItem
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepItem.NodeServerStepItem(int,string,string,System.TimeSpan,System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_Microsoft.AspNetCore.Mvc.IActionResult__)'></a>

## NodeServerStepItem\(int, string, string, TimeSpan, Func\<CancellationToken,Task\<IActionResult\>\>\) Constructor

Initializes a new instance of the [NodeServerStepItem](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServerStepItem 'DiGi\.Node\.WebAPI\.Classes\.NodeServerStepItem') class for work a request waits for\.

```csharp
public NodeServerStepItem(int userId, string key, string packageKey, System.TimeSpan timeout, System.Func<System.Threading.CancellationToken,System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>> func);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepItem.NodeServerStepItem(int,string,string,System.TimeSpan,System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_Microsoft.AspNetCore.Mvc.IActionResult__).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account that asked for it\.

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepItem.NodeServerStepItem(int,string,string,System.TimeSpan,System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_Microsoft.AspNetCore.Mvc.IActionResult__).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

What names the work, so it waits only once\.

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepItem.NodeServerStepItem(int,string,string,System.TimeSpan,System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_Microsoft.AspNetCore.Mvc.IActionResult__).packageKey'></a>

`packageKey` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name the work counts under when it fails\.

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepItem.NodeServerStepItem(int,string,string,System.TimeSpan,System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_Microsoft.AspNetCore.Mvc.IActionResult__).timeout'></a>

`timeout` [System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

The longest time it may take\.

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepItem.NodeServerStepItem(int,string,string,System.TimeSpan,System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_Microsoft.AspNetCore.Mvc.IActionResult__).func'></a>

`func` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')

The work, which answers the request\.

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepItem.NodeServerStepItem(int,System.Guid,string,string)'></a>

## NodeServerStepItem\(int, Guid, string, string\) Constructor

Initializes a new instance of the [NodeServerStepItem](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServerStepItem 'DiGi\.Node\.WebAPI\.Classes\.NodeServerStepItem') class for a step of a workflow\.

```csharp
public NodeServerStepItem(int userId, System.Guid workflowId, string stepId, string packageKey);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepItem.NodeServerStepItem(int,System.Guid,string,string).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepItem.NodeServerStepItem(int,System.Guid,string,string).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepItem.NodeServerStepItem(int,System.Guid,string,string).stepId'></a>

`stepId` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The step\.

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepItem.NodeServerStepItem(int,System.Guid,string,string).packageKey'></a>

`packageKey` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name and version of the server step\.

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepItem.NodeServerStepItem(int,System.Guid,System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_Microsoft.AspNetCore.Mvc.IActionResult__)'></a>

## NodeServerStepItem\(int, Guid, Func\<CancellationToken,Task\<IActionResult\>\>\) Constructor

Initializes a new instance of the [NodeServerStepItem](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServerStepItem 'DiGi\.Node\.WebAPI\.Classes\.NodeServerStepItem') class for an upload\.

```csharp
public NodeServerStepItem(int userId, System.Guid uploadId, System.Func<System.Threading.CancellationToken,System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>> func);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepItem.NodeServerStepItem(int,System.Guid,System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_Microsoft.AspNetCore.Mvc.IActionResult__).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepItem.NodeServerStepItem(int,System.Guid,System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_Microsoft.AspNetCore.Mvc.IActionResult__).uploadId'></a>

`uploadId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The upload\.

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepItem.NodeServerStepItem(int,System.Guid,System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_Microsoft.AspNetCore.Mvc.IActionResult__).func'></a>

`func` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')

Checks the upload and gives the answer for the user\.
### Properties

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepItem.Completion'></a>

## NodeServerStepItem\.Completion Property

Gets where the answer for the user appears; for a step of a workflow it ends with null\.

```csharp
public System.Threading.Tasks.TaskCompletionSource<Microsoft.AspNetCore.Mvc.IActionResult?> Completion { get; }
```

#### Property Value
[System\.Threading\.Tasks\.TaskCompletionSource&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.taskcompletionsource-1 'System\.Threading\.Tasks\.TaskCompletionSource\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.taskcompletionsource-1 'System\.Threading\.Tasks\.TaskCompletionSource\`1')

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepItem.Func'></a>

## NodeServerStepItem\.Func Property

Gets the check of an upload, or null for a step of a workflow\.

```csharp
public System.Func<System.Threading.CancellationToken,System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>>? Func { get; }
```

#### Property Value
[System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepItem.Key'></a>

## NodeServerStepItem\.Key Property

Gets what tells the item apart, so the same work never waits twice\.

```csharp
public string Key { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepItem.PackageKey'></a>

## NodeServerStepItem\.PackageKey Property

Gets the name of the server step, with its version for a step of a workflow\.

```csharp
public string PackageKey { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepItem.StepId'></a>

## NodeServerStepItem\.StepId Property

Gets the step of the workflow, or null for an upload\.

```csharp
public string? StepId { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepItem.Timeout'></a>

## NodeServerStepItem\.Timeout Property

Gets the longest time the work of [Func](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServerStepItem.Func 'DiGi\.Node\.WebAPI\.Classes\.NodeServerStepItem\.Func') may take; zero for a step of a workflow, which has its own\.

```csharp
public System.TimeSpan Timeout { get; }
```

#### Property Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepItem.UserId'></a>

## NodeServerStepItem\.UserId Property

Gets the account\.

```csharp
public int UserId { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepItem.WorkflowId'></a>

## NodeServerStepItem\.WorkflowId Property

Gets the workflow, or null for an upload\.

```csharp
public System.Nullable<System.Guid> WorkflowId { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepQueue'></a>

## NodeServerStepQueue Class

The server steps that wait \(18 §7\)\. The accounts take turns, so one with much work does not hold up the others, and only so many wait for each\.

It is kept in memory alone. A step of a workflow that is lost with the process comes back with the timer, and an upload when it is committed again.

```csharp
public class NodeServerStepQueue
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeServerStepQueue
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepQueue.NodeServerStepQueue(System.Collections.Generic.IEnumerable_DiGi.Node.WebAPI.Interfaces.INodeServerStep_,System.TimeProvider)'></a>

## NodeServerStepQueue\(IEnumerable\<INodeServerStep\>, TimeProvider\) Constructor

Initializes a new instance of the [NodeServerStepQueue](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServerStepQueue 'DiGi\.Node\.WebAPI\.Classes\.NodeServerStepQueue') class\.

```csharp
public NodeServerStepQueue(System.Collections.Generic.IEnumerable<DiGi.Node.WebAPI.Interfaces.INodeServerStep> nodeServerSteps, System.TimeProvider timeProvider);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepQueue.NodeServerStepQueue(System.Collections.Generic.IEnumerable_DiGi.Node.WebAPI.Interfaces.INodeServerStep_,System.TimeProvider).nodeServerSteps'></a>

`nodeServerSteps` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[INodeServerStep](DiGi.Node.WebAPI.Interfaces.md#DiGi.Node.WebAPI.Interfaces.INodeServerStep 'DiGi\.Node\.WebAPI\.Interfaces\.INodeServerStep')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The steps this server can run in a workflow\.

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepQueue.NodeServerStepQueue(System.Collections.Generic.IEnumerable_DiGi.Node.WebAPI.Interfaces.INodeServerStep_,System.TimeProvider).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock\.
### Properties

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepQueue.AnswerTimeout'></a>

## NodeServerStepQueue\.AnswerTimeout Property

Gets or sets how long a request waits for the answer about its upload before it is told to ask again\. The tunnel gives up after 100 s without an answer \(16 §8\)\.

```csharp
public System.TimeSpan AnswerTimeout { get; set; }
```

#### Property Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepQueue.NodeServerSteps'></a>

## NodeServerStepQueue\.NodeServerSteps Property

Gets the steps this server can run in a workflow\.

```csharp
public System.Collections.Generic.IReadOnlyList<DiGi.Node.WebAPI.Interfaces.INodeServerStep> NodeServerSteps { get; }
```

#### Property Value
[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[INodeServerStep](DiGi.Node.WebAPI.Interfaces.md#DiGi.Node.WebAPI.Interfaces.INodeServerStep 'DiGi\.Node\.WebAPI\.Interfaces\.INodeServerStep')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepQueue.End(DiGi.Node.WebAPI.Classes.NodeServerStepItem)'></a>

## NodeServerStepQueue\.End\(NodeServerStepItem\) Method

Says that a step ended\. The answer about an upload is kept for a while, for a request that asks again\.

```csharp
public void End(DiGi.Node.WebAPI.Classes.NodeServerStepItem nodeServerStepItem);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepQueue.End(DiGi.Node.WebAPI.Classes.NodeServerStepItem).nodeServerStepItem'></a>

`nodeServerStepItem` [NodeServerStepItem](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServerStepItem 'DiGi\.Node\.WebAPI\.Classes\.NodeServerStepItem')

The step\.

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepQueue.Enqueue(DiGi.Node.WebAPI.Classes.NodeServerStepItem,long)'></a>

## NodeServerStepQueue\.Enqueue\(NodeServerStepItem, long\) Method

Lets a step wait for its turn\. One that waits, runs or whose answer nobody has read yet is given back instead of a second one\.

```csharp
public DiGi.Node.WebAPI.Classes.NodeServerStepItem? Enqueue(DiGi.Node.WebAPI.Classes.NodeServerStepItem nodeServerStepItem, long maxWaiting);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepQueue.Enqueue(DiGi.Node.WebAPI.Classes.NodeServerStepItem,long).nodeServerStepItem'></a>

`nodeServerStepItem` [NodeServerStepItem](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServerStepItem 'DiGi\.Node\.WebAPI\.Classes\.NodeServerStepItem')

The step\.

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepQueue.Enqueue(DiGi.Node.WebAPI.Classes.NodeServerStepItem,long).maxWaiting'></a>

`maxWaiting` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

How many may wait for the account\.

#### Returns
[NodeServerStepItem](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServerStepItem 'DiGi\.Node\.WebAPI\.Classes\.NodeServerStepItem')  
The step that waits, or null when too many wait for the account already\.

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepQueue.Find(string,int)'></a>

## NodeServerStepQueue\.Find\(string, int\) Method

Finds a step that waits or runs, or the check of an upload whose answer nobody has read yet\.

```csharp
public DiGi.Node.WebAPI.Classes.NodeServerStepItem? Find(string key, int userId);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepQueue.Find(string,int).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

What tells the step apart\.

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepQueue.Find(string,int).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account; the step of another one is not found\.

#### Returns
[NodeServerStepItem](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServerStepItem 'DiGi\.Node\.WebAPI\.Classes\.NodeServerStepItem')  
The step, or null\.

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepQueue.Forget(DiGi.Node.WebAPI.Classes.NodeServerStepItem)'></a>

## NodeServerStepQueue\.Forget\(NodeServerStepItem\) Method

Forgets the answer about an upload once it was read, so a commit after a passing fault is a new try\.

```csharp
public void Forget(DiGi.Node.WebAPI.Classes.NodeServerStepItem nodeServerStepItem);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepQueue.Forget(DiGi.Node.WebAPI.Classes.NodeServerStepItem).nodeServerStepItem'></a>

`nodeServerStepItem` [NodeServerStepItem](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServerStepItem 'DiGi\.Node\.WebAPI\.Classes\.NodeServerStepItem')

The step, which has ended\.

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepQueue.ReadAllAsync(System.Threading.CancellationToken)'></a>

## NodeServerStepQueue\.ReadAllAsync\(CancellationToken\) Method

Gives the steps in their turn: one of each account after the other\. For one reader, which runs one step at a time and says [End\(NodeServerStepItem\)](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServerStepQueue.End(DiGi.Node.WebAPI.Classes.NodeServerStepItem) 'DiGi\.Node\.WebAPI\.Classes\.NodeServerStepQueue\.End\(DiGi\.Node\.WebAPI\.Classes\.NodeServerStepItem\)') after each\.

```csharp
public System.Collections.Generic.IAsyncEnumerable<DiGi.Node.WebAPI.Classes.NodeServerStepItem> ReadAllAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepQueue.ReadAllAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Collections\.Generic\.IAsyncEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.iasyncenumerable-1 'System\.Collections\.Generic\.IAsyncEnumerable\`1')[NodeServerStepItem](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServerStepItem 'DiGi\.Node\.WebAPI\.Classes\.NodeServerStepItem')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.iasyncenumerable-1 'System\.Collections\.Generic\.IAsyncEnumerable\`1')  
The steps\.

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepResult'></a>

## NodeServerStepResult Class

How a server step ended\.

```csharp
public class NodeServerStepResult
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeServerStepResult
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepResult.NodeServerStepResult(DiGi.Node.Enums.NodeJobReason)'></a>

## NodeServerStepResult\(NodeJobReason\) Constructor

Initializes a new instance of the [NodeServerStepResult](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServerStepResult 'DiGi\.Node\.WebAPI\.Classes\.NodeServerStepResult') class for a step that failed\.

```csharp
public NodeServerStepResult(DiGi.Node.Enums.NodeJobReason nodeJobReason);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepResult.NodeServerStepResult(DiGi.Node.Enums.NodeJobReason).nodeJobReason'></a>

`nodeJobReason` [DiGi\.Node\.Enums\.NodeJobReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobreason 'DiGi\.Node\.Enums\.NodeJobReason')

Why it failed\. The workflow fails with this reason\.

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepResult.NodeServerStepResult(System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.List_string__,DiGi.Node.Classes.NodeServerStepReport)'></a>

## NodeServerStepResult\(IReadOnlyDictionary\<string,List\<string\>\>, NodeServerStepReport\) Constructor

Initializes a new instance of the [NodeServerStepResult](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServerStepResult 'DiGi\.Node\.WebAPI\.Classes\.NodeServerStepResult') class for a step that succeeded\.

```csharp
public NodeServerStepResult(System.Collections.Generic.IReadOnlyDictionary<string,System.Collections.Generic.List<string>> outputs, DiGi.Node.Classes.NodeServerStepReport? nodeServerStepReport=null);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepResult.NodeServerStepResult(System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.List_string__,DiGi.Node.Classes.NodeServerStepReport).outputs'></a>

`outputs` [System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

The ids of the artifacts of each output\. The account of the workflow must hold all of them\.

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepResult.NodeServerStepResult(System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.List_string__,DiGi.Node.Classes.NodeServerStepReport).nodeServerStepReport'></a>

`nodeServerStepReport` [DiGi\.Node\.Classes\.NodeServerStepReport](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeserverstepreport 'DiGi\.Node\.Classes\.NodeServerStepReport')

What the step did with what the machines sent, or null when it has nothing to tell\.
### Properties

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepResult.Outputs'></a>

## NodeServerStepResult\.Outputs Property

Gets the ids of the artifacts of each output, or null when the step failed\.

```csharp
public System.Collections.Generic.IReadOnlyDictionary<string,System.Collections.Generic.List<string>>? Outputs { get; }
```

#### Property Value
[System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepResult.Reason'></a>

## NodeServerStepResult\.Reason Property

Gets why the step failed, or Undefined\.

```csharp
public DiGi.Node.Enums.NodeJobReason Reason { get; }
```

#### Property Value
[DiGi\.Node\.Enums\.NodeJobReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobreason 'DiGi\.Node\.Enums\.NodeJobReason')

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepResult.Report'></a>

## NodeServerStepResult\.Report Property

Gets what the step did with what the machines sent, or null\.

```csharp
public DiGi.Node.Classes.NodeServerStepReport? Report { get; }
```

#### Property Value
[DiGi\.Node\.Classes\.NodeServerStepReport](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeserverstepreport 'DiGi\.Node\.Classes\.NodeServerStepReport')

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepScheduler'></a>

## NodeServerStepScheduler Class

Runs the work of one server step on a few threads of below\-normal priority, because the production database runs on the same machine \(18 §7, D88\)\.

```csharp
public sealed class NodeServerStepScheduler : System.Threading.Tasks.TaskScheduler, System.IDisposable
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [System\.Threading\.Tasks\.TaskScheduler](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.taskscheduler 'System\.Threading\.Tasks\.TaskScheduler') → NodeServerStepScheduler

Implements [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepScheduler.NodeServerStepScheduler(int)'></a>

## NodeServerStepScheduler\(int\) Constructor

Initializes a new instance of the [NodeServerStepScheduler](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServerStepScheduler 'DiGi\.Node\.WebAPI\.Classes\.NodeServerStepScheduler') class and starts its threads\.

```csharp
public NodeServerStepScheduler(int threadCount);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepScheduler.NodeServerStepScheduler(int).threadCount'></a>

`threadCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of threads, which is the number of processors the step can use\.
### Properties

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepScheduler.MaximumConcurrencyLevel'></a>

## NodeServerStepScheduler\.MaximumConcurrencyLevel Property

Gets the number of threads\.

```csharp
public override int MaximumConcurrencyLevel { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepScheduler.Dispose()'></a>

## NodeServerStepScheduler\.Dispose\(\) Method

Lets the threads end once they have done what waits\.

```csharp
public void Dispose();
```

Implements [Dispose\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable.dispose 'System\.IDisposable\.Dispose')

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepScheduler.GetScheduledTasks()'></a>

## NodeServerStepScheduler\.GetScheduledTasks\(\) Method

Gets the tasks that wait, for a debugger\.

```csharp
protected override System.Collections.Generic.IEnumerable<System.Threading.Tasks.Task> GetScheduledTasks();
```

#### Returns
[System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')  
The tasks\.

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepScheduler.QueueTask(System.Threading.Tasks.Task)'></a>

## NodeServerStepScheduler\.QueueTask\(Task\) Method

Lets a task wait for a thread\.

```csharp
protected override void QueueTask(System.Threading.Tasks.Task task);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepScheduler.QueueTask(System.Threading.Tasks.Task).task'></a>

`task` [System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')

The task\.

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepScheduler.TryExecuteTaskInline(System.Threading.Tasks.Task,bool)'></a>

## NodeServerStepScheduler\.TryExecuteTaskInline\(Task, bool\) Method

Runs a task at once when a thread of this scheduler asks for it\.

```csharp
protected override bool TryExecuteTaskInline(System.Threading.Tasks.Task task, bool taskWasPreviouslyQueued);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepScheduler.TryExecuteTaskInline(System.Threading.Tasks.Task,bool).task'></a>

`task` [System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')

The task\.

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepScheduler.TryExecuteTaskInline(System.Threading.Tasks.Task,bool).taskWasPreviouslyQueued'></a>

`taskWasPreviouslyQueued` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True when it waits already\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when it ran\.

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepService'></a>

## NodeServerStepService Class

Runs the server steps in the background, one at a time on the whole server \(18 §7, D88\): on a share of the processors, with a time limit, and not while the disk is nearly full\.

```csharp
public class NodeServerStepService : Microsoft.Extensions.Hosting.BackgroundService
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.Extensions\.Hosting\.BackgroundService](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.hosting.backgroundservice 'Microsoft\.Extensions\.Hosting\.BackgroundService') → NodeServerStepService
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepService.NodeServerStepService(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal)'></a>

## NodeServerStepService\(NodePostgreSQLConverter, NodeServiceState, NodeServerStepQueue, NodeWorkflowSignal, NodeHeartbeatSignal\) Constructor

Initializes a new instance of the [NodeServerStepService](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServerStepService 'DiGi\.Node\.WebAPI\.Classes\.NodeServerStepService') class\.

```csharp
public NodeServerStepService(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodeServiceState nodeServiceState, DiGi.Node.WebAPI.Classes.NodeServerStepQueue nodeServerStepQueue, DiGi.Node.WebAPI.Classes.NodeWorkflowSignal nodeWorkflowSignal, DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal nodeHeartbeatSignal);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepService.NodeServerStepService(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepService.NodeServerStepService(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal).nodeServiceState'></a>

`nodeServiceState` [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState')

The settings of the running service\.

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepService.NodeServerStepService(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal).nodeServerStepQueue'></a>

`nodeServerStepQueue` [NodeServerStepQueue](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServerStepQueue 'DiGi\.Node\.WebAPI\.Classes\.NodeServerStepQueue')

The steps that wait\.

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepService.NodeServerStepService(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal).nodeWorkflowSignal'></a>

`nodeWorkflowSignal` [NodeWorkflowSignal](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeWorkflowSignal 'DiGi\.Node\.WebAPI\.Classes\.NodeWorkflowSignal')

Where a workflow is brought forward after its step\.

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepService.NodeServerStepService(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal).nodeHeartbeatSignal'></a>

`nodeHeartbeatSignal` [NodeHeartbeatSignal](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal 'DiGi\.Node\.WebAPI\.Classes\.NodeHeartbeatSignal')

The held heartbeats, woken when a failed step cancelled jobs\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepService.ExecuteAsync(System.Threading.CancellationToken)'></a>

## NodeServerStepService\.ExecuteAsync\(CancellationToken\) Method

Runs one step after the other until the host stops\.

```csharp
protected override System.Threading.Tasks.Task ExecuteAsync(System.Threading.CancellationToken stoppingToken);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeServerStepService.ExecuteAsync(System.Threading.CancellationToken).stoppingToken'></a>

`stoppingToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token of the host\.

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')  
A task that ends when the host stops\.

<a name='DiGi.Node.WebAPI.Classes.NodeServiceState'></a>

## NodeServiceState Class

The settings of the running service\. `Node.json` is read again when the file or the `release.json` it points to changes, so the kill switch works without a restart\.

Switching the service on again starts the startup grace once more (16 §7.1): the machines that were silent while it was off are not taken as gone.

It is also where the service raises its operator alarms (17 §3.6, D92): [RaiseAlarm\(string, NodeEventSeverity, JsonObject\)](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState.RaiseAlarm(string,DiGi.Node.Enums.NodeEventSeverity,System.Text.Json.Nodes.JsonObject) 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState\.RaiseAlarm\(string, DiGi\.Node\.Enums\.NodeEventSeverity, System\.Text\.Json\.Nodes\.JsonObject\)') and [CloseAlarm\(string\)](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState.CloseAlarm(string) 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState\.CloseAlarm\(string\)') write them in the background, one after the other, so a request never waits for them and never fails because of them.

```csharp
public class NodeServiceState
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeServiceState
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeServiceState.NodeServiceState(string,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,System.TimeProvider,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Interfaces.IUserDirectory)'></a>

## NodeServiceState\(string, NodeStartupGrace, TimeProvider, NodePostgreSQLConverter, IUserDirectory\) Constructor

Initializes a new instance of the [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState') class\. The service starts now\.

```csharp
public NodeServiceState(string? directory, DiGi.Node.PostgreSQL.Classes.NodeStartupGrace? nodeStartupGrace=null, System.TimeProvider? timeProvider=null, DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter? nodePostgreSQLConverter=null, DiGi.Node.Interfaces.IUserDirectory? userDirectory=null);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeServiceState.NodeServiceState(string,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,System.TimeProvider,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Interfaces.IUserDirectory).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder of `Node.json`\.

<a name='DiGi.Node.WebAPI.Classes.NodeServiceState.NodeServiceState(string,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,System.TimeProvider,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Interfaces.IUserDirectory).nodeStartupGrace'></a>

`nodeStartupGrace` [DiGi\.Node\.PostgreSQL\.Classes\.NodeStartupGrace](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodestartupgrace 'DiGi\.Node\.PostgreSQL\.Classes\.NodeStartupGrace')

The grace the service started with, or null for a new one\.

<a name='DiGi.Node.WebAPI.Classes.NodeServiceState.NodeServiceState(string,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,System.TimeProvider,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Interfaces.IUserDirectory).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock, or null for the system clock\.

<a name='DiGi.Node.WebAPI.Classes.NodeServiceState.NodeServiceState(string,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,System.TimeProvider,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Interfaces.IUserDirectory).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database the operator alarms are written to; null writes none, and the log tells them\.

<a name='DiGi.Node.WebAPI.Classes.NodeServiceState.NodeServiceState(string,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,System.TimeProvider,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Interfaces.IUserDirectory).userDirectory'></a>

`userDirectory` [DiGi\.Node\.Interfaces\.IUserDirectory](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.iuserdirectory 'DiGi\.Node\.Interfaces\.IUserDirectory')

The accounts of the platform, to copy the address of an operator into its event; null on a host without the user extension\.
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

<a name='DiGi.Node.WebAPI.Classes.NodeServiceState.StorageState'></a>

## NodeServiceState\.StorageState Property

Gets or sets how much room the disk of the artifacts had when it was last measured, by an upload, a start of a workflow or the timer\. Undefined before the first time\.

```csharp
public DiGi.Node.Enums.NodeStorageState StorageState { get; set; }
```

#### Property Value
[DiGi\.Node\.Enums\.NodeStorageState](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodestoragestate 'DiGi\.Node\.Enums\.NodeStorageState')
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeServiceState.CloseAlarm(string)'></a>

## NodeServiceState\.CloseAlarm\(string\) Method

Ends the open operator alarm of a key in the background, so that the condition may raise it again\. The caller does not wait for the database and nothing is thrown\.

```csharp
public void CloseAlarm(string key);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeServiceState.CloseAlarm(string).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

What the alarm is about, one of [DiGi\.Node\.Constants\.AlarmKey](https://learn.microsoft.com/en-us/dotnet/api/digi.node.constants.alarmkey 'DiGi\.Node\.Constants\.AlarmKey')\.

<a name='DiGi.Node.WebAPI.Classes.NodeServiceState.RaiseAlarm(string,DiGi.Node.Enums.NodeEventSeverity,System.Text.Json.Nodes.JsonObject)'></a>

## NodeServiceState\.RaiseAlarm\(string, NodeEventSeverity, JsonObject\) Method

Raises an operator alarm in the background \(17 §3\.6, D92\): the caller does not wait for the database, and an alarm that cannot be written is logged, never thrown\. It is raised once and again only after it was over \([CloseAlarm\(string\)](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState.CloseAlarm(string) 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState\.CloseAlarm\(string\)')\)\. While a raise of the same key is still waiting to be written, a further one adds nothing, so a condition that repeats with every request cannot queue work without end\.

```csharp
public void RaiseAlarm(string key, DiGi.Node.Enums.NodeEventSeverity nodeEventSeverity, System.Text.Json.Nodes.JsonObject data);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeServiceState.RaiseAlarm(string,DiGi.Node.Enums.NodeEventSeverity,System.Text.Json.Nodes.JsonObject).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

What the alarm is about, one of [DiGi\.Node\.Constants\.AlarmKey](https://learn.microsoft.com/en-us/dotnet/api/digi.node.constants.alarmkey 'DiGi\.Node\.Constants\.AlarmKey')\.

<a name='DiGi.Node.WebAPI.Classes.NodeServiceState.RaiseAlarm(string,DiGi.Node.Enums.NodeEventSeverity,System.Text.Json.Nodes.JsonObject).nodeEventSeverity'></a>

`nodeEventSeverity` [DiGi\.Node\.Enums\.NodeEventSeverity](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventseverity 'DiGi\.Node\.Enums\.NodeEventSeverity')

How important the alarm is\.

<a name='DiGi.Node.WebAPI.Classes.NodeServiceState.RaiseAlarm(string,DiGi.Node.Enums.NodeEventSeverity,System.Text.Json.Nodes.JsonObject).data'></a>

`data` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The data of the alarm: `alarm` \(its text\) and the name of the machine or step, never a job's input, result or log, and no secret\.

<a name='DiGi.Node.WebAPI.Classes.NodeSessionChallengeStore'></a>

## NodeSessionChallengeStore Class

Holds the session challenges the server handed out and not yet received back: thirty\-two random bytes per challenge, held in memory for [DiGi\.Node\.Constants\.Duration\.SessionChallenge](https://learn.microsoft.com/en-us/dotnet/api/digi.node.constants.duration.sessionchallenge 'DiGi\.Node\.Constants\.Duration\.SessionChallenge') \(04 §2\.5\)\.

Each call of [Create\(Guid\)](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeSessionChallengeStore.Create(System.Guid) 'DiGi\.Node\.WebAPI\.Classes\.NodeSessionChallengeStore\.Create\(System\.Guid\)') makes a new challenge and several may be outstanding, so a stranger who asks for challenges with a known machine id takes nothing from its tray. A challenge is removed at its first use by [Take\(string\)](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeSessionChallengeStore.Take(string) 'DiGi\.Node\.WebAPI\.Classes\.NodeSessionChallengeStore\.Take\(string\)'), whether the signature that came with it is valid or not, so it can never be tried twice. A restart only makes the tray ask again.

```csharp
public class NodeSessionChallengeStore
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeSessionChallengeStore
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeSessionChallengeStore.NodeSessionChallengeStore(System.TimeProvider)'></a>

## NodeSessionChallengeStore\(TimeProvider\) Constructor

Initializes a new instance of the [NodeSessionChallengeStore](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeSessionChallengeStore 'DiGi\.Node\.WebAPI\.Classes\.NodeSessionChallengeStore') class\.

```csharp
public NodeSessionChallengeStore(System.TimeProvider? timeProvider=null);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeSessionChallengeStore.NodeSessionChallengeStore(System.TimeProvider).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock the lifetime is measured against; null uses [System\.TimeProvider\.System](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider.system 'System\.TimeProvider\.System')\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeSessionChallengeStore.Create(System.Guid)'></a>

## NodeSessionChallengeStore\.Create\(Guid\) Method

Makes a new challenge for a machine and holds it for [DiGi\.Node\.Constants\.Duration\.SessionChallenge](https://learn.microsoft.com/en-us/dotnet/api/digi.node.constants.duration.sessionchallenge 'DiGi\.Node\.Constants\.Duration\.SessionChallenge')\.

```csharp
public string? Create(System.Guid nodeId);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeSessionChallengeStore.Create(System.Guid).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine the challenge is for\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The challenge, unpadded Base64url of 32 random bytes, or null without a machine\.

<a name='DiGi.Node.WebAPI.Classes.NodeSessionChallengeStore.Take(string)'></a>

## NodeSessionChallengeStore\.Take\(string\) Method

Removes the challenge and answers the machine it was made for\. A challenge is gone after this call whatever the caller does with the answer \(04 §2\.5\)\.

```csharp
public System.Nullable<System.Guid> Take(string? challenge);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeSessionChallengeStore.Take(string).challenge'></a>

`challenge` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The challenge the request carries\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The machine the challenge was made for, or null when there is no such live challenge\.

<a name='DiGi.Node.WebAPI.Classes.NodeSessionController'></a>

## NodeSessionController Class

The challenge a machine signs and the session token it receives for it \(`node/session`, 04 §2\.5\)\. Anonymous until the session exists: the proof is the signature of the node key, not a token\.

The key never leaves the machine; what travels is a fifteen-minute bearer token of which only the SHA-256 is stored. These routes keep answering while the kill switch is off, so a machine keeps its identity; the jobs routes behind the token do not (D36).

```csharp
public class NodeSessionController : DiGi.WebAPI.Classes.WebAPIController
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.AspNetCore\.Mvc\.ControllerBase](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase 'Microsoft\.AspNetCore\.Mvc\.ControllerBase') → [DiGi\.WebAPI\.Classes\.WebAPIController](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.webapicontroller 'DiGi\.WebAPI\.Classes\.WebAPIController') → NodeSessionController
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeSessionController.NodeSessionController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSessionChallengeStore,DiGi.Node.WebAPI.Classes.NodeSessionLimiter,DiGi.Node.Interfaces.IUserDirectory,System.TimeProvider)'></a>

## NodeSessionController\(NodePostgreSQLConverter, NodeSessionChallengeStore, NodeSessionLimiter, IUserDirectory, TimeProvider\) Constructor

Initializes a new instance of the [NodeSessionController](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeSessionController 'DiGi\.Node\.WebAPI\.Classes\.NodeSessionController') class\.

```csharp
public NodeSessionController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodeSessionChallengeStore nodeSessionChallengeStore, DiGi.Node.WebAPI.Classes.NodeSessionLimiter nodeSessionLimiter, DiGi.Node.Interfaces.IUserDirectory? userDirectory=null, System.TimeProvider? timeProvider=null);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeSessionController.NodeSessionController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSessionChallengeStore,DiGi.Node.WebAPI.Classes.NodeSessionLimiter,DiGi.Node.Interfaces.IUserDirectory,System.TimeProvider).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Classes.NodeSessionController.NodeSessionController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSessionChallengeStore,DiGi.Node.WebAPI.Classes.NodeSessionLimiter,DiGi.Node.Interfaces.IUserDirectory,System.TimeProvider).nodeSessionChallengeStore'></a>

`nodeSessionChallengeStore` [NodeSessionChallengeStore](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeSessionChallengeStore 'DiGi\.Node\.WebAPI\.Classes\.NodeSessionChallengeStore')

The challenges the server handed out\.

<a name='DiGi.Node.WebAPI.Classes.NodeSessionController.NodeSessionController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSessionChallengeStore,DiGi.Node.WebAPI.Classes.NodeSessionLimiter,DiGi.Node.Interfaces.IUserDirectory,System.TimeProvider).nodeSessionLimiter'></a>

`nodeSessionLimiter` [NodeSessionLimiter](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeSessionLimiter 'DiGi\.Node\.WebAPI\.Classes\.NodeSessionLimiter')

The counters of the session limits\.

<a name='DiGi.Node.WebAPI.Classes.NodeSessionController.NodeSessionController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSessionChallengeStore,DiGi.Node.WebAPI.Classes.NodeSessionLimiter,DiGi.Node.Interfaces.IUserDirectory,System.TimeProvider).userDirectory'></a>

`userDirectory` [DiGi\.Node\.Interfaces\.IUserDirectory](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.iuserdirectory 'DiGi\.Node\.Interfaces\.IUserDirectory')

The accounts of the platform; null on a host without the user extension, and every session is then refused\.

<a name='DiGi.Node.WebAPI.Classes.NodeSessionController.NodeSessionController(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSessionChallengeStore,DiGi.Node.WebAPI.Classes.NodeSessionLimiter,DiGi.Node.Interfaces.IUserDirectory,System.TimeProvider).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeSessionController.ChallengeAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodeSessionController\.ChallengeAsync\(JsonObject, CancellationToken\) Method

Hands out a challenge a machine signs to open a session \(04 §2\.5\)\. Each call makes a new one and several may be outstanding, so a stranger asking with a known machine id takes nothing from its tray\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> ChallengeAsync(System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeSessionController.ChallengeAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body, a [DiGi\.Node\.Classes\.NodeSessionChallengeRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodesessionchallengerequest 'DiGi\.Node\.Classes\.NodeSessionChallengeRequest') \(D1\)\.

<a name='DiGi.Node.WebAPI.Classes.NodeSessionController.ChallengeAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeSessionChallengeResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodesessionchallengeresult 'DiGi\.Node\.Classes\.NodeSessionChallengeResult'); 400 for an invalid body; 429 over the challenge limit\.

<a name='DiGi.Node.WebAPI.Classes.NodeSessionController.CreateAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodeSessionController\.CreateAsync\(JsonObject, CancellationToken\) Method

Opens a session for a machine that signed a challenge with its key \(04 §2\.5\): the signature covers the machine and the challenge, so it cannot be replayed on another route or machine\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> CreateAsync(System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeSessionController.CreateAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body, a [DiGi\.Node\.Classes\.NodeSessionRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodesessionrequest 'DiGi\.Node\.Classes\.NodeSessionRequest') \(D1\)\.

<a name='DiGi.Node.WebAPI.Classes.NodeSessionController.CreateAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeSessionResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodesessionresult 'DiGi\.Node\.Classes\.NodeSessionResult'); 400 for an invalid body; 401 for a wrong, reused or expired challenge, a wrong signature or a machine that is gone; 429 over the session limits; 503 without the user directory or the database\.

<a name='DiGi.Node.WebAPI.Classes.NodeSessionIdentity'></a>

## NodeSessionIdentity Class

The machine a request authenticated as, and which of its keys proved it: the current key, or the pending one while a rotation waits for its confirmation \(D2\)\.

```csharp
public class NodeSessionIdentity
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeSessionIdentity
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeSessionIdentity.NodeSessionIdentity(DiGi.Node.Classes.Node,string,bool)'></a>

## NodeSessionIdentity\(Node, string, bool\) Constructor

Initializes a new instance of the [NodeSessionIdentity](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeSessionIdentity 'DiGi\.Node\.WebAPI\.Classes\.NodeSessionIdentity') class\.

```csharp
public NodeSessionIdentity(DiGi.Node.Classes.Node node, string? keyPublicHash, bool isPendingKey);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeSessionIdentity.NodeSessionIdentity(DiGi.Node.Classes.Node,string,bool).node'></a>

`node` [DiGi\.Node\.Classes\.Node](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.node 'DiGi\.Node\.Classes\.Node')

The machine the session belongs to\.

<a name='DiGi.Node.WebAPI.Classes.NodeSessionIdentity.NodeSessionIdentity(DiGi.Node.Classes.Node,string,bool).keyPublicHash'></a>

`keyPublicHash` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The hash of the public key that signed the session \([DiGi\.Node\.Query\.KeyPublicHash\(System\.String\)](https://learn.microsoft.com/en-us/dotnet/api/digi.node.query.keypublichash#digi-node-query-keypublichash(system-string) 'DiGi\.Node\.Query\.KeyPublicHash\(System\.String\)')\)\.

<a name='DiGi.Node.WebAPI.Classes.NodeSessionIdentity.NodeSessionIdentity(DiGi.Node.Classes.Node,string,bool).isPendingKey'></a>

`isPendingKey` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True when the pending key of a rotation signed the session, which opens only `node/key/rotate/confirm` \(D2\)\.
### Properties

<a name='DiGi.Node.WebAPI.Classes.NodeSessionIdentity.IsPendingKey'></a>

## NodeSessionIdentity\.IsPendingKey Property

Gets the answer whether the pending key of a rotation signed the session\.

```csharp
public bool IsPendingKey { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.WebAPI.Classes.NodeSessionIdentity.KeyPublicHash'></a>

## NodeSessionIdentity\.KeyPublicHash Property

Gets the hash of the public key that signed the session\.

```csharp
public string? KeyPublicHash { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.WebAPI.Classes.NodeSessionIdentity.Node'></a>

## NodeSessionIdentity\.Node Property

Gets the machine the session belongs to\.

```csharp
public DiGi.Node.Classes.Node Node { get; }
```

#### Property Value
[DiGi\.Node\.Classes\.Node](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.node 'DiGi\.Node\.Classes\.Node')

<a name='DiGi.Node.WebAPI.Classes.NodeSessionLimiter'></a>

## NodeSessionLimiter Class

Counts the session attempts that are limited in code \(04 §2\.5, 04 §8\): thirty challenges per address per minute, ten sessions of one machine per minute and sixty per hour, and the failed signatures of one machine whose owners are told after ten within an hour\.

The counters live in this process (D8) and age out with their windows, so a restart clears them. Only a session that is actually created counts against the session limits: a failed signature never locks the machine, because that would let a stranger lock its owner out of it (04 §2.5).

Which address a request is counted against is decided by [DiGi\.WebAPI\.Query\.ClientAddress\(Microsoft\.AspNetCore\.Http\.HttpContext,DiGi\.WebAPI\.Classes\.ClientAddressOptions\)](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.query.clientaddress#digi-webapi-query-clientaddress(microsoft-aspnetcore-http-httpcontext-digi-webapi-classes-clientaddressoptions) 'DiGi\.WebAPI\.Query\.ClientAddress\(Microsoft\.AspNetCore\.Http\.HttpContext,DiGi\.WebAPI\.Classes\.ClientAddressOptions\)') with the options this limiter was created with (DiGi-Organization/DiGi.WebAPI#9).

```csharp
public class NodeSessionLimiter
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeSessionLimiter
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeSessionLimiter.NodeSessionLimiter(DiGi.WebAPI.Classes.ClientAddressOptions,System.TimeProvider)'></a>

## NodeSessionLimiter\(ClientAddressOptions, TimeProvider\) Constructor

Initializes a new instance of the [NodeSessionLimiter](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeSessionLimiter 'DiGi\.Node\.WebAPI\.Classes\.NodeSessionLimiter') class\.

```csharp
public NodeSessionLimiter(DiGi.WebAPI.Classes.ClientAddressOptions? clientAddressOptions=null, System.TimeProvider? timeProvider=null);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeSessionLimiter.NodeSessionLimiter(DiGi.WebAPI.Classes.ClientAddressOptions,System.TimeProvider).clientAddressOptions'></a>

`clientAddressOptions` [DiGi\.WebAPI\.Classes\.ClientAddressOptions](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.clientaddressoptions 'DiGi\.WebAPI\.Classes\.ClientAddressOptions')

The proxies and relays whose forwarded headers are accepted when an address is resolved; null trusts nobody\.

<a name='DiGi.Node.WebAPI.Classes.NodeSessionLimiter.NodeSessionLimiter(DiGi.WebAPI.Classes.ClientAddressOptions,System.TimeProvider).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock the windows are measured against; null uses [System\.TimeProvider\.System](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider.system 'System\.TimeProvider\.System')\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeSessionLimiter.ClientAddress(Microsoft.AspNetCore.Http.HttpContext)'></a>

## NodeSessionLimiter\.ClientAddress\(HttpContext\) Method

The address a request is counted against, the shared rule of [DiGi\.WebAPI\.Query\.ClientAddress\(Microsoft\.AspNetCore\.Http\.HttpContext,DiGi\.WebAPI\.Classes\.ClientAddressOptions\)](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.query.clientaddress#digi-webapi-query-clientaddress(microsoft-aspnetcore-http-httpcontext-digi-webapi-classes-clientaddressoptions) 'DiGi\.WebAPI\.Query\.ClientAddress\(Microsoft\.AspNetCore\.Http\.HttpContext,DiGi\.WebAPI\.Classes\.ClientAddressOptions\)')\.

```csharp
public string? ClientAddress(Microsoft.AspNetCore.Http.HttpContext? httpContext);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeSessionLimiter.ClientAddress(Microsoft.AspNetCore.Http.HttpContext).httpContext'></a>

`httpContext` [Microsoft\.AspNetCore\.Http\.HttpContext](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.http.httpcontext 'Microsoft\.AspNetCore\.Http\.HttpContext')

The request\. This value can be null\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The address to count against, or null when the request names none\.

<a name='DiGi.Node.WebAPI.Classes.NodeSessionLimiter.RecordChallenge(string)'></a>

## NodeSessionLimiter\.RecordChallenge\(string\) Method

Counts one challenge request and answers how long the address must wait when its minute is full\.

```csharp
public System.Nullable<System.TimeSpan> RecordChallenge(string? address);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeSessionLimiter.RecordChallenge(string).address'></a>

`address` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The address the request came from, as [ClientAddress\(HttpContext\)](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeSessionLimiter.ClientAddress(Microsoft.AspNetCore.Http.HttpContext) 'DiGi\.Node\.WebAPI\.Classes\.NodeSessionLimiter\.ClientAddress\(Microsoft\.AspNetCore\.Http\.HttpContext\)') answered it\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
Null when the challenge may be issued; otherwise the time left of the minute, for the `Retry-After` header of the 429\.

<a name='DiGi.Node.WebAPI.Classes.NodeSessionLimiter.RecordSession(System.Guid)'></a>

## NodeSessionLimiter\.RecordSession\(Guid\) Method

Counts one created session of a machine and answers how long the machine must wait when its minute or its hour is full\.

```csharp
public System.Nullable<System.TimeSpan> RecordSession(System.Guid nodeId);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeSessionLimiter.RecordSession(System.Guid).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
Null when the session may be created; otherwise the time left of the window, for the `Retry-After` header of the 429\.

<a name='DiGi.Node.WebAPI.Classes.NodeSessionLimiter.RecordSignatureFailure(System.Guid)'></a>

## NodeSessionLimiter\.RecordSignatureFailure\(Guid\) Method

Counts one failed signature of a machine and answers whether its owners are to be told\. The machine itself is never locked out\.

```csharp
public bool RecordSignatureFailure(System.Guid nodeId);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeSessionLimiter.RecordSignatureFailure(System.Guid).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when this failure crossed the threshold and a [DiGi\.Node\.Enums\.NodeEventType\.NodeSessionFailures](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventtype.nodesessionfailures 'DiGi\.Node\.Enums\.NodeEventType\.NodeSessionFailures') event should be written\.

<a name='DiGi.Node.WebAPI.Classes.NodeSettingCache'></a>

## NodeSettingCache Class

The settings for everybody, kept in memory \(24 §6\): read again at once after a change through a route and otherwise every [DiGi\.Node\.Constants\.Duration\.SettingRenewal](https://learn.microsoft.com/en-us/dotnet/api/digi.node.constants.duration.settingrenewal 'DiGi\.Node\.Constants\.Duration\.SettingRenewal'), so a change needs no restart\.

Only what counts for everybody is kept; the values of one account are read from the database where they are needed. A value that cannot be read is never kept and never replaced by the default: the caller gets null and refuses with 503 (24 §7 rule 9).

```csharp
public class NodeSettingCache : System.IDisposable
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeSettingCache

Implements [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeSettingCache.NodeSettingCache(System.TimeProvider)'></a>

## NodeSettingCache\(TimeProvider\) Constructor

Initializes a new instance of the [NodeSettingCache](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeSettingCache 'DiGi\.Node\.WebAPI\.Classes\.NodeSettingCache') class\.

```csharp
public NodeSettingCache(System.TimeProvider? timeProvider=null);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeSettingCache.NodeSettingCache(System.TimeProvider).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeSettingCache.Dispose()'></a>

## NodeSettingCache\.Dispose\(\) Method

Releases the lock of the cache\.

```csharp
public void Dispose();
```

Implements [Dispose\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable.dispose 'System\.IDisposable\.Dispose')

<a name='DiGi.Node.WebAPI.Classes.NodeSettingCache.NodeSettingResultsAsync(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,System.Threading.CancellationToken)'></a>

## NodeSettingCache\.NodeSettingResultsAsync\(NodePostgreSQLConverter, CancellationToken\) Method

Gets the settings as they count for everybody, from memory while they are not older than the renewal time\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.NodeSettingResult>?> NodeSettingResultsAsync(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter? nodePostgreSQLConverter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeSettingCache.NodeSettingResultsAsync(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,System.Threading.CancellationToken).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database to read from when the values are older\.

<a name='DiGi.Node.WebAPI.Classes.NodeSettingCache.NodeSettingResultsAsync(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the read\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeSettingResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodesettingresult 'DiGi\.Node\.Classes\.NodeSettingResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The settings, or null when they could not be read\.

<a name='DiGi.Node.WebAPI.Classes.NodeSettingCache.RenewAsync(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,System.Threading.CancellationToken)'></a>

## NodeSettingCache\.RenewAsync\(NodePostgreSQLConverter, CancellationToken\) Method

Reads the settings for everybody again now\. A route calls it after a change, so the new value counts at once\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.NodeSettingResult>?> RenewAsync(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter? nodePostgreSQLConverter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeSettingCache.RenewAsync(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,System.Threading.CancellationToken).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database to read from\.

<a name='DiGi.Node.WebAPI.Classes.NodeSettingCache.RenewAsync(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the read\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeSettingResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodesettingresult 'DiGi\.Node\.Classes\.NodeSettingResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The settings, or null when they could not be read\.

<a name='DiGi.Node.WebAPI.Classes.NodeSolarBatchItem'></a>

## NodeSolarBatchItem Class

One result artifact of a batch that passed the checks of its elements: where it came from, and which of its results may be compared and stored\. The values stay in the artifact, so a large batch does not have to fit in memory\.

```csharp
public class NodeSolarBatchItem
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeSolarBatchItem
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeSolarBatchItem.NodeSolarBatchItem(DiGi.Node.PostgreSQL.Classes.NodeServerStepSourceResult,string,string)'></a>

## NodeSolarBatchItem\(NodeServerStepSourceResult, string, string\) Constructor

Initializes a new instance of the [NodeSolarBatchItem](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeSolarBatchItem 'DiGi\.Node\.WebAPI\.Classes\.NodeSolarBatchItem') class\.

```csharp
public NodeSolarBatchItem(DiGi.Node.PostgreSQL.Classes.NodeServerStepSourceResult nodeServerStepSourceResult, string sha256_Tile, string sha256_EPWFile);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeSolarBatchItem.NodeSolarBatchItem(DiGi.Node.PostgreSQL.Classes.NodeServerStepSourceResult,string,string).nodeServerStepSourceResult'></a>

`nodeServerStepSourceResult` [DiGi\.Node\.PostgreSQL\.Classes\.NodeServerStepSourceResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodeserverstepsourceresult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeServerStepSourceResult')

The job that produced the artifact\.

<a name='DiGi.Node.WebAPI.Classes.NodeSolarBatchItem.NodeSolarBatchItem(DiGi.Node.PostgreSQL.Classes.NodeServerStepSourceResult,string,string).sha256_Tile'></a>

`sha256_Tile` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The tile of the server that the job solved\.

<a name='DiGi.Node.WebAPI.Classes.NodeSolarBatchItem.NodeSolarBatchItem(DiGi.Node.PostgreSQL.Classes.NodeServerStepSourceResult,string,string).sha256_EPWFile'></a>

`sha256_EPWFile` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The weather file of the server that the job solved with\.
### Properties

<a name='DiGi.Node.WebAPI.Classes.NodeSolarBatchItem.Results'></a>

## NodeSolarBatchItem\.Results Property

Gets the results that passed the checks: for the place of each in the artifact, its building and radius\.

```csharp
public System.Collections.Generic.Dictionary<int,(string Reference,double Radius)> Results { get; }
```

#### Property Value
[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')

<a name='DiGi.Node.WebAPI.Classes.NodeSolarBatchItem.Sha256_EPWFile'></a>

## NodeSolarBatchItem\.Sha256\_EPWFile Property

Gets the weather file of the server that the job solved with\.

```csharp
public string Sha256_EPWFile { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.WebAPI.Classes.NodeSolarBatchItem.Sha256_Tile'></a>

## NodeSolarBatchItem\.Sha256\_Tile Property

Gets the tile of the server that the job solved\.

```csharp
public string Sha256_Tile { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.WebAPI.Classes.NodeSolarBatchItem.Source'></a>

## NodeSolarBatchItem\.Source Property

Gets the job that produced the artifact\.

```csharp
public DiGi.Node.PostgreSQL.Classes.NodeServerStepSourceResult Source { get; }
```

#### Property Value
[DiGi\.Node\.PostgreSQL\.Classes\.NodeServerStepSourceResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodeserverstepsourceresult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeServerStepSourceResult')

<a name='DiGi.Node.WebAPI.Classes.NodeSolarComparison'></a>

## NodeSolarComparison Class

What the comparison of the sample of one machine found\. The percentile limits are taken over all values of the sample, so the counts grow over its buildings\.

```csharp
public class NodeSolarComparison
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeSolarComparison
### Properties

<a name='DiGi.Node.WebAPI.Classes.NodeSolarComparison.Counts'></a>

## NodeSolarComparison\.Counts Property

Gets how many values of each quantity were compared\.

```csharp
public System.Collections.Generic.Dictionary<DiGi.Node.WebAPI.Enums.NodeSolarQuantity,long> Counts { get; }
```

#### Property Value
[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[NodeSolarQuantity](DiGi.Node.WebAPI.Enums.md#DiGi.Node.WebAPI.Enums.NodeSolarQuantity 'DiGi\.Node\.WebAPI\.Enums\.NodeSolarQuantity')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')

<a name='DiGi.Node.WebAPI.Classes.NodeSolarComparison.Counts_Exceeded'></a>

## NodeSolarComparison\.Counts\_Exceeded Property

Gets how many values of each quantity were beyond its percentile limit\.

```csharp
public System.Collections.Generic.Dictionary<DiGi.Node.WebAPI.Enums.NodeSolarQuantity,long> Counts_Exceeded { get; }
```

#### Property Value
[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[NodeSolarQuantity](DiGi.Node.WebAPI.Enums.md#DiGi.Node.WebAPI.Enums.NodeSolarQuantity 'DiGi\.Node\.WebAPI\.Enums\.NodeSolarQuantity')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')

<a name='DiGi.Node.WebAPI.Classes.NodeSolarComparison.Count_Refused'></a>

## NodeSolarComparison\.Count\_Refused Property

Gets how many values were beyond a limit no single value may pass, or could not be compared at all\.

```csharp
public long Count_Refused { get; set; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Node.WebAPI.Classes.NodeSolarComparison.Differences'></a>

## NodeSolarComparison\.Differences Property

Gets the first differences found, at most twenty\.

```csharp
public System.Collections.Generic.List<DiGi.Node.WebAPI.Classes.NodeSolarDifference> Differences { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeSolarDifference](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeSolarDifference 'DiGi\.Node\.WebAPI\.Classes\.NodeSolarDifference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.WebAPI.Classes.NodeSolarDifference'></a>

## NodeSolarDifference Class

One value of a machine that the server's own solve does not confirm: the evidence of a dispute \(07 §6\)\.

```csharp
public class NodeSolarDifference
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeSolarDifference
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeSolarDifference.NodeSolarDifference(int,string,double,string,DiGi.Node.WebAPI.Enums.NodeSolarQuantity,System.Nullable_double_,System.Nullable_double_,double)'></a>

## NodeSolarDifference\(int, string, double, string, NodeSolarQuantity, Nullable\<double\>, Nullable\<double\>, double\) Constructor

Initializes a new instance of the [NodeSolarDifference](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeSolarDifference 'DiGi\.Node\.WebAPI\.Classes\.NodeSolarDifference') class\.

```csharp
public NodeSolarDifference(int countyId, string? reference, double radius, string? surfaceReference, DiGi.Node.WebAPI.Enums.NodeSolarQuantity nodeSolarQuantity, System.Nullable<double> value_Node, System.Nullable<double> value_Server, double limit);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeSolarDifference.NodeSolarDifference(int,string,double,string,DiGi.Node.WebAPI.Enums.NodeSolarQuantity,System.Nullable_double_,System.Nullable_double_,double).countyId'></a>

`countyId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The county part of the building\.

<a name='DiGi.Node.WebAPI.Classes.NodeSolarDifference.NodeSolarDifference(int,string,double,string,DiGi.Node.WebAPI.Enums.NodeSolarQuantity,System.Nullable_double_,System.Nullable_double_,double).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The reference of the building\.

<a name='DiGi.Node.WebAPI.Classes.NodeSolarDifference.NodeSolarDifference(int,string,double,string,DiGi.Node.WebAPI.Enums.NodeSolarQuantity,System.Nullable_double_,System.Nullable_double_,double).radius'></a>

`radius` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The neighbour radius\.

<a name='DiGi.Node.WebAPI.Classes.NodeSolarDifference.NodeSolarDifference(int,string,double,string,DiGi.Node.WebAPI.Enums.NodeSolarQuantity,System.Nullable_double_,System.Nullable_double_,double).surfaceReference'></a>

`surfaceReference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The reference of the surface, or null for a value of the whole building\.

<a name='DiGi.Node.WebAPI.Classes.NodeSolarDifference.NodeSolarDifference(int,string,double,string,DiGi.Node.WebAPI.Enums.NodeSolarQuantity,System.Nullable_double_,System.Nullable_double_,double).nodeSolarQuantity'></a>

`nodeSolarQuantity` [NodeSolarQuantity](DiGi.Node.WebAPI.Enums.md#DiGi.Node.WebAPI.Enums.NodeSolarQuantity 'DiGi\.Node\.WebAPI\.Enums\.NodeSolarQuantity')

The quantity\.

<a name='DiGi.Node.WebAPI.Classes.NodeSolarDifference.NodeSolarDifference(int,string,double,string,DiGi.Node.WebAPI.Enums.NodeSolarQuantity,System.Nullable_double_,System.Nullable_double_,double).value_Node'></a>

`value_Node` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The value of the machine\.

<a name='DiGi.Node.WebAPI.Classes.NodeSolarDifference.NodeSolarDifference(int,string,double,string,DiGi.Node.WebAPI.Enums.NodeSolarQuantity,System.Nullable_double_,System.Nullable_double_,double).value_Server'></a>

`value_Server` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The value of the server\.

<a name='DiGi.Node.WebAPI.Classes.NodeSolarDifference.NodeSolarDifference(int,string,double,string,DiGi.Node.WebAPI.Enums.NodeSolarQuantity,System.Nullable_double_,System.Nullable_double_,double).limit'></a>

`limit` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The limit that was passed\.
### Properties

<a name='DiGi.Node.WebAPI.Classes.NodeSolarDifference.CountyId'></a>

## NodeSolarDifference\.CountyId Property

Gets the county part of the building\.

```csharp
public int CountyId { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.WebAPI.Classes.NodeSolarDifference.Limit'></a>

## NodeSolarDifference\.Limit Property

Gets the limit that was passed\.

```csharp
public double Limit { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.Node.WebAPI.Classes.NodeSolarDifference.Quantity'></a>

## NodeSolarDifference\.Quantity Property

Gets the quantity\.

```csharp
public DiGi.Node.WebAPI.Enums.NodeSolarQuantity Quantity { get; }
```

#### Property Value
[NodeSolarQuantity](DiGi.Node.WebAPI.Enums.md#DiGi.Node.WebAPI.Enums.NodeSolarQuantity 'DiGi\.Node\.WebAPI\.Enums\.NodeSolarQuantity')

<a name='DiGi.Node.WebAPI.Classes.NodeSolarDifference.Radius'></a>

## NodeSolarDifference\.Radius Property

Gets the neighbour radius\.

```csharp
public double Radius { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.Node.WebAPI.Classes.NodeSolarDifference.Reference'></a>

## NodeSolarDifference\.Reference Property

Gets the reference of the building\.

```csharp
public string? Reference { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.WebAPI.Classes.NodeSolarDifference.SurfaceReference'></a>

## NodeSolarDifference\.SurfaceReference Property

Gets the reference of the surface, or null for a value of the whole building\.

```csharp
public string? SurfaceReference { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.WebAPI.Classes.NodeSolarDifference.Value_Node'></a>

## NodeSolarDifference\.Value\_Node Property

Gets the value of the machine\.

```csharp
public System.Nullable<double> Value_Node { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.WebAPI.Classes.NodeSolarDifference.Value_Server'></a>

## NodeSolarDifference\.Value\_Server Property

Gets the value of the server\.

```csharp
public System.Nullable<double> Value_Server { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.WebAPI.Classes.NodeSolarTolerances'></a>

## NodeSolarTolerances Class

How much a result of a machine may differ from the server's own solve, for one solver version \(07 §6\.2, D100\)\. The owner approves the final values from a measurement on several processor types\.

```csharp
public class NodeSolarTolerances
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeSolarTolerances
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeSolarTolerances.NodeSolarTolerances(double,int,double,double,double,double,double,double)'></a>

## NodeSolarTolerances\(double, int, double, double, double, double, double, double\) Constructor

Initializes a new instance of the [NodeSolarTolerances](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeSolarTolerances 'DiGi\.Node\.WebAPI\.Classes\.NodeSolarTolerances') class\.

```csharp
public NodeSolarTolerances(double percentile, int shadingFactorSteps, double visibility_Percentile, double visibility_Maximum, double surfaceValue_Percentile, double surfaceValue_Maximum, double buildingEnergy_Maximum, double nearZero);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeSolarTolerances.NodeSolarTolerances(double,int,double,double,double,double,double,double).percentile'></a>

`percentile` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The share of the values of a sample that must be within the percentile limits\.

<a name='DiGi.Node.WebAPI.Classes.NodeSolarTolerances.NodeSolarTolerances(double,int,double,double,double,double,double,double).shadingFactorSteps'></a>

`shadingFactorSteps` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of steps of 1/255 no hourly shading factor may differ by more than\.

<a name='DiGi.Node.WebAPI.Classes.NodeSolarTolerances.NodeSolarTolerances(double,int,double,double,double,double,double,double).visibility_Percentile'></a>

`visibility_Percentile` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The percentile limit of the visibility, absolute\.

<a name='DiGi.Node.WebAPI.Classes.NodeSolarTolerances.NodeSolarTolerances(double,int,double,double,double,double,double,double).visibility_Maximum'></a>

`visibility_Maximum` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The limit no visibility may differ by more than, absolute\.

<a name='DiGi.Node.WebAPI.Classes.NodeSolarTolerances.NodeSolarTolerances(double,int,double,double,double,double,double,double).surfaceValue_Percentile'></a>

`surfaceValue_Percentile` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The percentile limit of a value of a surface, relative\.

<a name='DiGi.Node.WebAPI.Classes.NodeSolarTolerances.NodeSolarTolerances(double,int,double,double,double,double,double,double).surfaceValue_Maximum'></a>

`surfaceValue_Maximum` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The limit no value of a surface may differ by more than, relative\.

<a name='DiGi.Node.WebAPI.Classes.NodeSolarTolerances.NodeSolarTolerances(double,int,double,double,double,double,double,double).buildingEnergy_Maximum'></a>

`buildingEnergy_Maximum` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The limit no energy of a building may differ by more than, relative\.

<a name='DiGi.Node.WebAPI.Classes.NodeSolarTolerances.NodeSolarTolerances(double,int,double,double,double,double,double,double).nearZero'></a>

`nearZero` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The absolute difference below which two values count as equal\.
### Properties

<a name='DiGi.Node.WebAPI.Classes.NodeSolarTolerances.BuildingEnergy_Maximum'></a>

## NodeSolarTolerances\.BuildingEnergy\_Maximum Property

Gets the limit no energy of a building may differ by more than, relative\.

```csharp
public double BuildingEnergy_Maximum { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.Node.WebAPI.Classes.NodeSolarTolerances.NearZero'></a>

## NodeSolarTolerances\.NearZero Property

Gets the absolute difference below which two values count as equal\.

```csharp
public double NearZero { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.Node.WebAPI.Classes.NodeSolarTolerances.Percentile'></a>

## NodeSolarTolerances\.Percentile Property

Gets the share of the values of a sample that must be within the percentile limits\.

```csharp
public double Percentile { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.Node.WebAPI.Classes.NodeSolarTolerances.ShadingFactorSteps'></a>

## NodeSolarTolerances\.ShadingFactorSteps Property

Gets the number of steps of 1/255 no hourly shading factor may differ by more than\. A step is possible on an honest machine: a value halfway between two steps rounds either way\.

```csharp
public int ShadingFactorSteps { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.WebAPI.Classes.NodeSolarTolerances.SurfaceValue_Maximum'></a>

## NodeSolarTolerances\.SurfaceValue\_Maximum Property

Gets the limit no value of a surface may differ by more than, relative\.

```csharp
public double SurfaceValue_Maximum { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.Node.WebAPI.Classes.NodeSolarTolerances.SurfaceValue_Percentile'></a>

## NodeSolarTolerances\.SurfaceValue\_Percentile Property

Gets the percentile limit of a value of a surface, relative\.

```csharp
public double SurfaceValue_Percentile { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.Node.WebAPI.Classes.NodeSolarTolerances.Visibility_Maximum'></a>

## NodeSolarTolerances\.Visibility\_Maximum Property

Gets the limit no visibility may differ by more than, absolute\.

```csharp
public double Visibility_Maximum { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.Node.WebAPI.Classes.NodeSolarTolerances.Visibility_Percentile'></a>

## NodeSolarTolerances\.Visibility\_Percentile Property

Gets the percentile limit of the visibility, absolute\.

```csharp
public double Visibility_Percentile { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.Node.WebAPI.Classes.NodeSourceCount'></a>

## NodeSourceCount Class

How much a source step would give a mapped step\.

```csharp
public class NodeSourceCount
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeSourceCount
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeSourceCount.NodeSourceCount(int,long)'></a>

## NodeSourceCount\(int, long\) Constructor

Initializes a new instance of the [NodeSourceCount](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeSourceCount 'DiGi\.Node\.WebAPI\.Classes\.NodeSourceCount') class\.

```csharp
public NodeSourceCount(int elementCount, long unitCount);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeSourceCount.NodeSourceCount(int,long).elementCount'></a>

`elementCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The elements of the output\.

<a name='DiGi.Node.WebAPI.Classes.NodeSourceCount.NodeSourceCount(int,long).unitCount'></a>

`unitCount` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The work of all of them in the unit of the step, for example buildings\.
### Properties

<a name='DiGi.Node.WebAPI.Classes.NodeSourceCount.ElementCount'></a>

## NodeSourceCount\.ElementCount Property

Gets the elements of the output\.

```csharp
public int ElementCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.WebAPI.Classes.NodeSourceCount.UnitCount'></a>

## NodeSourceCount\.UnitCount Property

Gets the work of all of them in the unit of the step\.

```csharp
public long UnitCount { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Node.WebAPI.Classes.NodeStoreSolarRadiationServerStep'></a>

## NodeStoreSolarRadiationServerStep Class

The server step `server.gis.storesolarradiation` \(18 §7\): the only way a workflow writes solar results to the shared table\.

Each result is checked against the tile the server itself made for its job, a random sample of each machine is solved again by the server, and only then are the results stored, and only for an account that may write shared data (D38, D99). A disagreement stores nothing and marks the machine as disputed.

```csharp
public class NodeStoreSolarRadiationServerStep : DiGi.Node.WebAPI.Interfaces.INodeServerStep
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeStoreSolarRadiationServerStep

Implements [INodeServerStep](DiGi.Node.WebAPI.Interfaces.md#DiGi.Node.WebAPI.Interfaces.INodeServerStep 'DiGi\.Node\.WebAPI\.Interfaces\.INodeServerStep')
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeStoreSolarRadiationServerStep.NodeStoreSolarRadiationServerStep(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,DiGi.Node.Interfaces.IUserDirectory)'></a>

## NodeStoreSolarRadiationServerStep\(NodePostgreSQLConverter, NodeServiceState, BuildingSolarRadiationPostgreSQLConverter, IUserDirectory\) Constructor

Initializes a new instance of the [NodeStoreSolarRadiationServerStep](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeStoreSolarRadiationServerStep 'DiGi\.Node\.WebAPI\.Classes\.NodeStoreSolarRadiationServerStep') class\.

```csharp
public NodeStoreSolarRadiationServerStep(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodeServiceState nodeServiceState, DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter? buildingSolarRadiationPostgreSQLConverter, DiGi.Node.Interfaces.IUserDirectory? userDirectory);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeStoreSolarRadiationServerStep.NodeStoreSolarRadiationServerStep(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,DiGi.Node.Interfaces.IUserDirectory).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The node database\.

<a name='DiGi.Node.WebAPI.Classes.NodeStoreSolarRadiationServerStep.NodeStoreSolarRadiationServerStep(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,DiGi.Node.Interfaces.IUserDirectory).nodeServiceState'></a>

`nodeServiceState` [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState')

The state of the service\.

<a name='DiGi.Node.WebAPI.Classes.NodeStoreSolarRadiationServerStep.NodeStoreSolarRadiationServerStep(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,DiGi.Node.Interfaces.IUserDirectory).buildingSolarRadiationPostgreSQLConverter'></a>

`buildingSolarRadiationPostgreSQLConverter` [DiGi\.GIS\.PostgreSQL\.Classes\.BuildingSolarRadiationPostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.postgresql.classes.buildingsolarradiationpostgresqlconverter 'DiGi\.GIS\.PostgreSQL\.Classes\.BuildingSolarRadiationPostgreSQLConverter')

The stored solar results, or null on a server without GIS data\.

<a name='DiGi.Node.WebAPI.Classes.NodeStoreSolarRadiationServerStep.NodeStoreSolarRadiationServerStep(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,DiGi.Node.Interfaces.IUserDirectory).userDirectory'></a>

`userDirectory` [DiGi\.Node\.Interfaces\.IUserDirectory](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.iuserdirectory 'DiGi\.Node\.Interfaces\.IUserDirectory')

The accounts, or null on a host without them; then nobody may write shared data\.
### Properties

<a name='DiGi.Node.WebAPI.Classes.NodeStoreSolarRadiationServerStep.PackageManifest'></a>

## NodeStoreSolarRadiationServerStep\.PackageManifest Property

Gets its name, which begins with `server.`, its version, its inputs and its outputs, declared as a package declares them\. An input without a kind takes everything\.

```csharp
public DiGi.Node.Classes.PackageManifest PackageManifest { get; }
```

Implements [PackageManifest](DiGi.Node.WebAPI.Interfaces.md#DiGi.Node.WebAPI.Interfaces.INodeServerStep.PackageManifest 'DiGi\.Node\.WebAPI\.Interfaces\.INodeServerStep\.PackageManifest')

#### Property Value
[DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')

<a name='DiGi.Node.WebAPI.Classes.NodeStoreSolarRadiationServerStep.Timeout'></a>

## NodeStoreSolarRadiationServerStep\.Timeout Property

Gets the longest time one run may take\.

```csharp
public System.TimeSpan Timeout { get; }
```

Implements [Timeout](DiGi.Node.WebAPI.Interfaces.md#DiGi.Node.WebAPI.Interfaces.INodeServerStep.Timeout 'DiGi\.Node\.WebAPI\.Interfaces\.INodeServerStep\.Timeout')

#### Property Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeStoreSolarRadiationServerStep.ExecuteAsync(DiGi.Node.WebAPI.Classes.NodeServerStepContext,System.Threading.CancellationToken)'></a>

## NodeStoreSolarRadiationServerStep\.ExecuteAsync\(NodeServerStepContext, CancellationToken\) Method

Runs the step\. It starts on the threads that hold the processor limit of server steps, and what it awaits returns to them unless it says `ConfigureAwait(false)`; parallel work must use [System\.Threading\.Tasks\.TaskScheduler\.Current](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.taskscheduler.current 'System\.Threading\.Tasks\.TaskScheduler\.Current')\. It must never block on a task\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.WebAPI.Classes.NodeServerStepResult> ExecuteAsync(DiGi.Node.WebAPI.Classes.NodeServerStepContext nodeServerStepContext, System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeStoreSolarRadiationServerStep.ExecuteAsync(DiGi.Node.WebAPI.Classes.NodeServerStepContext,System.Threading.CancellationToken).nodeServerStepContext'></a>

`nodeServerStepContext` [NodeServerStepContext](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServerStepContext 'DiGi\.Node\.WebAPI\.Classes\.NodeServerStepContext')

What it works on\.

<a name='DiGi.Node.WebAPI.Classes.NodeStoreSolarRadiationServerStep.ExecuteAsync(DiGi.Node.WebAPI.Classes.NodeServerStepContext,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

Says that the time is over, or that the workflow or the service was stopped\.

Implements [ExecuteAsync\(NodeServerStepContext, CancellationToken\)](DiGi.Node.WebAPI.Interfaces.md#DiGi.Node.WebAPI.Interfaces.INodeServerStep.ExecuteAsync(DiGi.Node.WebAPI.Classes.NodeServerStepContext,System.Threading.CancellationToken) 'DiGi\.Node\.WebAPI\.Interfaces\.INodeServerStep\.ExecuteAsync\(DiGi\.Node\.WebAPI\.Classes\.NodeServerStepContext, System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeServerStepResult](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServerStepResult 'DiGi\.Node\.WebAPI\.Classes\.NodeServerStepResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The outputs, or why it failed\.

<a name='DiGi.Node.WebAPI.Classes.NodeSweepService'></a>

## NodeSweepService Class

The hosted timer of the web API \(D26, 17 §7\.2\): every 60 seconds it runs one pass of [RunNodeSweepAsync\(this NodePostgreSQLConverter, NodeServiceState, NodeSweepState, NodeHeartbeatSignal, INodeMailSender, IUserDirectory, TimeProvider, NodeServerStepQueue, NodeArtifactDisk, CancellationToken\)](DiGi.Node.WebAPI.md#DiGi.Node.WebAPI.Modify.RunNodeSweepAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeSweepState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.INodeMailSender,DiGi.Node.Interfaces.IUserDirectory,System.TimeProvider,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,System.Threading.CancellationToken) 'DiGi\.Node\.WebAPI\.Modify\.RunNodeSweepAsync\(this DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter, DiGi\.Node\.WebAPI\.Classes\.NodeServiceState, DiGi\.Node\.WebAPI\.Classes\.NodeSweepState, DiGi\.Node\.WebAPI\.Classes\.NodeHeartbeatSignal, DiGi\.Node\.Interfaces\.INodeMailSender, DiGi\.Node\.Interfaces\.IUserDirectory, System\.TimeProvider, DiGi\.Node\.WebAPI\.Classes\.NodeServerStepQueue, DiGi\.Node\.WebAPI\.Classes\.NodeArtifactDisk, System\.Threading\.CancellationToken\)')\. It adds events only; status stays derived on read\. A pass that fails is logged and the next one runs\.

```csharp
public class NodeSweepService : Microsoft.Extensions.Hosting.BackgroundService
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.Extensions\.Hosting\.BackgroundService](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.hosting.backgroundservice 'Microsoft\.Extensions\.Hosting\.BackgroundService') → NodeSweepService
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeSweepService.NodeSweepService(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeSweepState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.INodeMailSender,System.TimeProvider,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.Node.Interfaces.IUserDirectory)'></a>

## NodeSweepService\(NodePostgreSQLConverter, NodeServiceState, NodeSweepState, NodeHeartbeatSignal, INodeMailSender, TimeProvider, NodeServerStepQueue, NodeArtifactDisk, IUserDirectory\) Constructor

Initializes a new instance of the [NodeSweepService](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeSweepService 'DiGi\.Node\.WebAPI\.Classes\.NodeSweepService') class\.

```csharp
public NodeSweepService(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodeServiceState nodeServiceState, DiGi.Node.WebAPI.Classes.NodeSweepState nodeSweepState, DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal nodeHeartbeatSignal, DiGi.Node.Interfaces.INodeMailSender nodeMailSender, System.TimeProvider timeProvider, DiGi.Node.WebAPI.Classes.NodeServerStepQueue nodeServerStepQueue, DiGi.Node.WebAPI.Classes.NodeArtifactDisk nodeArtifactDisk, DiGi.Node.Interfaces.IUserDirectory? userDirectory=null);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeSweepService.NodeSweepService(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeSweepState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.INodeMailSender,System.TimeProvider,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.Node.Interfaces.IUserDirectory).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Classes.NodeSweepService.NodeSweepService(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeSweepState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.INodeMailSender,System.TimeProvider,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.Node.Interfaces.IUserDirectory).nodeServiceState'></a>

`nodeServiceState` [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState')

The settings of the running service\.

<a name='DiGi.Node.WebAPI.Classes.NodeSweepService.NodeSweepService(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeSweepState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.INodeMailSender,System.TimeProvider,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.Node.Interfaces.IUserDirectory).nodeSweepState'></a>

`nodeSweepState` [NodeSweepState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeSweepState 'DiGi\.Node\.WebAPI\.Classes\.NodeSweepState')

Where the times of the passes are kept\.

<a name='DiGi.Node.WebAPI.Classes.NodeSweepService.NodeSweepService(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeSweepState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.INodeMailSender,System.TimeProvider,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.Node.Interfaces.IUserDirectory).nodeHeartbeatSignal'></a>

`nodeHeartbeatSignal` [NodeHeartbeatSignal](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal 'DiGi\.Node\.WebAPI\.Classes\.NodeHeartbeatSignal')

The held heartbeats, to read which machines are connected\.

<a name='DiGi.Node.WebAPI.Classes.NodeSweepService.NodeSweepService(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeSweepState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.INodeMailSender,System.TimeProvider,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.Node.Interfaces.IUserDirectory).nodeMailSender'></a>

`nodeMailSender` [DiGi\.Node\.Interfaces\.INodeMailSender](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.inodemailsender 'DiGi\.Node\.Interfaces\.INodeMailSender')

The seam to the mail queue\.

<a name='DiGi.Node.WebAPI.Classes.NodeSweepService.NodeSweepService(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeSweepState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.INodeMailSender,System.TimeProvider,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.Node.Interfaces.IUserDirectory).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock\.

<a name='DiGi.Node.WebAPI.Classes.NodeSweepService.NodeSweepService(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeSweepState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.INodeMailSender,System.TimeProvider,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.Node.Interfaces.IUserDirectory).nodeServerStepQueue'></a>

`nodeServerStepQueue` [NodeServerStepQueue](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServerStepQueue 'DiGi\.Node\.WebAPI\.Classes\.NodeServerStepQueue')

Where the steps wait that the server itself runs\.

<a name='DiGi.Node.WebAPI.Classes.NodeSweepService.NodeSweepService(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeSweepState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.INodeMailSender,System.TimeProvider,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.Node.Interfaces.IUserDirectory).nodeArtifactDisk'></a>

`nodeArtifactDisk` [NodeArtifactDisk](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeArtifactDisk 'DiGi\.Node\.WebAPI\.Classes\.NodeArtifactDisk')

The measure of the disk the artifacts lie on\.

<a name='DiGi.Node.WebAPI.Classes.NodeSweepService.NodeSweepService(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeSweepState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.INodeMailSender,System.TimeProvider,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.Node.Interfaces.IUserDirectory).userDirectory'></a>

`userDirectory` [DiGi\.Node\.Interfaces\.IUserDirectory](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.iuserdirectory 'DiGi\.Node\.Interfaces\.IUserDirectory')

The accounts of the platform; null on a host without the user extension\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeSweepService.ExecuteAsync(System.Threading.CancellationToken)'></a>

## NodeSweepService\.ExecuteAsync\(CancellationToken\) Method

Runs the passes until the host stops\.

```csharp
protected override System.Threading.Tasks.Task ExecuteAsync(System.Threading.CancellationToken stoppingToken);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeSweepService.ExecuteAsync(System.Threading.CancellationToken).stoppingToken'></a>

`stoppingToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token of the host\.

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')  
A task that ends when the host stops\.

<a name='DiGi.Node.WebAPI.Classes.NodeSweepState'></a>

## NodeSweepState Class

When the timer of the sweeps and timely events last ran\. It lives in memory \(D8, one host process\), so that a request can tell that the timer stands\.

```csharp
public class NodeSweepState
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeSweepState
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeSweepState.NodeSweepState(System.TimeProvider)'></a>

## NodeSweepState\(TimeProvider\) Constructor

Initializes a new instance of the [NodeSweepState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeSweepState 'DiGi\.Node\.WebAPI\.Classes\.NodeSweepState') class\. The timer starts now\.

```csharp
public NodeSweepState(System.TimeProvider? timeProvider=null);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeSweepState.NodeSweepState(System.TimeProvider).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock, or null for the system clock\.
### Properties

<a name='DiGi.Node.WebAPI.Classes.NodeSweepState.LastCompletedAt'></a>

## NodeSweepState\.LastCompletedAt Property

Gets or sets the time the last pass finished, or null when none did\.

```csharp
public System.Nullable<System.DateTimeOffset> LastCompletedAt { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.WebAPI.Classes.NodeSweepState.LastDailyAt'></a>

## NodeSweepState\.LastDailyAt Property

Gets or sets the time the daily work last finished, or null when it did not yet\.

```csharp
public System.Nullable<System.DateTimeOffset> LastDailyAt { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.WebAPI.Classes.NodeSweepState.StartedAt'></a>

## NodeSweepState\.StartedAt Property

Gets the time the state was created, counted as the start of the timer\.

```csharp
public System.DateTimeOffset StartedAt { get; }
```

#### Property Value
[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

<a name='DiGi.Node.WebAPI.Classes.NodeUserAiController'></a>

## NodeUserAiController Class

What the AI models of an account may do with its machines, and the switch that pauses all of them \(`node/user/ai`, 19 §6 and §7\)\.

Session only: a personal access token is refused, and so is a request with `X-DiGi-Subject`, with 403 `NotForModels`, because a model must not change its own permissions. A change that allows more needs a session its user signed in to with a password within the last hour (a fresh session).

```csharp
public class NodeUserAiController : DiGi.WebAPI.Classes.WebAPIController
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.AspNetCore\.Mvc\.ControllerBase](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase 'Microsoft\.AspNetCore\.Mvc\.ControllerBase') → [DiGi\.WebAPI\.Classes\.WebAPIController](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.webapicontroller 'DiGi\.WebAPI\.Classes\.WebAPIController') → NodeUserAiController
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeUserAiController.NodeUserAiController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore)'></a>

## NodeUserAiController\(NodeServiceState, NodePostgreSQLConverter, NodeHeartbeatSignal, IUserDirectory, SecurityKeyManager, TokenRevocationStore, SessionValidityStore\) Constructor

Initializes a new instance of the [NodeUserAiController](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeUserAiController 'DiGi\.Node\.WebAPI\.Classes\.NodeUserAiController') class\.

```csharp
public NodeUserAiController(DiGi.Node.WebAPI.Classes.NodeServiceState nodeServiceState, DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal nodeHeartbeatSignal, DiGi.Node.Interfaces.IUserDirectory? userDirectory=null, DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager=null, DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore=null, DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore=null);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserAiController.NodeUserAiController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore).nodeServiceState'></a>

`nodeServiceState` [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState')

The state of the node service\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserAiController.NodeUserAiController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The node database\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserAiController.NodeUserAiController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore).nodeHeartbeatSignal'></a>

`nodeHeartbeatSignal` [NodeHeartbeatSignal](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal 'DiGi\.Node\.WebAPI\.Classes\.NodeHeartbeatSignal')

The signal that wakes the machines\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserAiController.NodeUserAiController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore).userDirectory'></a>

`userDirectory` [DiGi\.Node\.Interfaces\.IUserDirectory](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.iuserdirectory 'DiGi\.Node\.Interfaces\.IUserDirectory')

The user directory; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserAiController.NodeUserAiController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore).securityKeyManager'></a>

`securityKeyManager` [DiGi\.WebAPI\.Classes\.SecurityKeyManager](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.securitykeymanager 'DiGi\.WebAPI\.Classes\.SecurityKeyManager')

The user extension's security key manager; null on a host without it\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserAiController.NodeUserAiController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore).tokenRevocationStore'></a>

`tokenRevocationStore` [DiGi\.WebAPI\.Classes\.TokenRevocationStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.tokenrevocationstore 'DiGi\.WebAPI\.Classes\.TokenRevocationStore')

The user extension's token revocation store; null on a host without it\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserAiController.NodeUserAiController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore).sessionValidityStore'></a>

`sessionValidityStore` [DiGi\.WebAPI\.Classes\.SessionValidityStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.sessionvaliditystore 'DiGi\.WebAPI\.Classes\.SessionValidityStore')

The user extension's store of the time from which sessions are valid; null on a host without it\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeUserAiController.GetPermissionsAsync(System.Threading.CancellationToken)'></a>

## NodeUserAiController\.GetPermissionsAsync\(CancellationToken\) Method

Gives the pause switch, the number of jobs AI models started, and the permissions of the Assistant and of every token that can start runs\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetPermissionsAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserAiController.GetPermissionsAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeAiPermissionsResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeaipermissionsresult 'DiGi\.Node\.Classes\.NodeAiPermissionsResult'); 401 without a session, also with a personal access token; 403 `NotForModels`; 503 when the service is off or the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserAiController.PauseAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodeUserAiController\.PauseAsync\(JsonObject, CancellationToken\) Method

Pauses or resumes all AI models of the account \(19 §3\)\. Pausing ends the waiting requests; jobs that already exist go on unless they are to be cancelled\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> PauseAsync(System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserAiController.PauseAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body, a [DiGi\.Node\.Classes\.NodeAiPauseRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeaipauserequest 'DiGi\.Node\.Classes\.NodeAiPauseRequest')\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserAiController.PauseAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeAiPermissionsResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeaipermissionsresult 'DiGi\.Node\.Classes\.NodeAiPermissionsResult'); 400; 401 without a session; 403 `NotForModels`, or `SessionNotFresh` for a resume; 503\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserAiController.PostPermissionsAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodeUserAiController\.PostPermissionsAsync\(JsonObject, CancellationToken\) Method

Stores the permissions of one subject: the Assistant, or a token that can start runs \(19 §3, §4\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> PostPermissionsAsync(System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserAiController.PostPermissionsAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body, a [DiGi\.Node\.Classes\.NodeAiPermissionRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeaipermissionrequest 'DiGi\.Node\.Classes\.NodeAiPermissionRequest')\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserAiController.PostPermissionsAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeAiPermissionsResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeaipermissionsresult 'DiGi\.Node\.Classes\.NodeAiPermissionsResult'); 400 for settings that allow what cannot be allowed or raise a limit above the account's; 401 without a session; 403 `NotForModels` or `SessionNotFresh`; 404 for a token or a machine that is not the account's; 503\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserArtifactsController'></a>

## NodeUserArtifactsController Class

The artifacts of a signed\-in account \(`node/user/artifacts`, 18 §5\.6\): upload, download and keep\.

They accept a user session only; every token is refused, for the download too (04 §6.1). An artifact of another account is answered 404, as one that does not exist.

```csharp
public class NodeUserArtifactsController : DiGi.Node.WebAPI.Classes.NodeArtifactsControllerBase
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.AspNetCore\.Mvc\.ControllerBase](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase 'Microsoft\.AspNetCore\.Mvc\.ControllerBase') → [DiGi\.WebAPI\.Classes\.WebAPIController](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.webapicontroller 'DiGi\.WebAPI\.Classes\.WebAPIController') → [NodeArtifactsControllerBase](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeArtifactsControllerBase 'DiGi\.Node\.WebAPI\.Classes\.NodeArtifactsControllerBase') → NodeUserArtifactsController
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeUserArtifactsController.NodeUserArtifactsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,System.TimeProvider,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore)'></a>

## NodeUserArtifactsController\(NodeServiceState, NodePostgreSQLConverter, NodeArtifactDisk, TimeProvider, NodeServerStepQueue, IUserDirectory, SecurityKeyManager, TokenRevocationStore, SessionValidityStore\) Constructor

Initializes a new instance of the [NodeUserArtifactsController](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeUserArtifactsController 'DiGi\.Node\.WebAPI\.Classes\.NodeUserArtifactsController') class\.

```csharp
public NodeUserArtifactsController(DiGi.Node.WebAPI.Classes.NodeServiceState nodeServiceState, DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodeArtifactDisk nodeArtifactDisk, System.TimeProvider timeProvider, DiGi.Node.WebAPI.Classes.NodeServerStepQueue nodeServerStepQueue, DiGi.Node.Interfaces.IUserDirectory? userDirectory=null, DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager=null, DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore=null, DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore=null);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserArtifactsController.NodeUserArtifactsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,System.TimeProvider,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore).nodeServiceState'></a>

`nodeServiceState` [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState')

The settings of the running service\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserArtifactsController.NodeUserArtifactsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,System.TimeProvider,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserArtifactsController.NodeUserArtifactsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,System.TimeProvider,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore).nodeArtifactDisk'></a>

`nodeArtifactDisk` [NodeArtifactDisk](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeArtifactDisk 'DiGi\.Node\.WebAPI\.Classes\.NodeArtifactDisk')

The measure of the disk the artifacts lie on\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserArtifactsController.NodeUserArtifactsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,System.TimeProvider,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock of the service\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserArtifactsController.NodeUserArtifactsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,System.TimeProvider,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore).nodeServerStepQueue'></a>

`nodeServerStepQueue` [NodeServerStepQueue](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServerStepQueue 'DiGi\.Node\.WebAPI\.Classes\.NodeServerStepQueue')

Where the check of an upload waits for its turn\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserArtifactsController.NodeUserArtifactsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,System.TimeProvider,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore).userDirectory'></a>

`userDirectory` [DiGi\.Node\.Interfaces\.IUserDirectory](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.iuserdirectory 'DiGi\.Node\.Interfaces\.IUserDirectory')

The accounts of the platform; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserArtifactsController.NodeUserArtifactsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,System.TimeProvider,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore).securityKeyManager'></a>

`securityKeyManager` [DiGi\.WebAPI\.Classes\.SecurityKeyManager](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.securitykeymanager 'DiGi\.WebAPI\.Classes\.SecurityKeyManager')

The keys the user sessions are signed with; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserArtifactsController.NodeUserArtifactsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,System.TimeProvider,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore).tokenRevocationStore'></a>

`tokenRevocationStore` [DiGi\.WebAPI\.Classes\.TokenRevocationStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.tokenrevocationstore 'DiGi\.WebAPI\.Classes\.TokenRevocationStore')

The revoked user sessions; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserArtifactsController.NodeUserArtifactsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,System.TimeProvider,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore).sessionValidityStore'></a>

`sessionValidityStore` [DiGi\.WebAPI\.Classes\.SessionValidityStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.sessionvaliditystore 'DiGi\.WebAPI\.Classes\.SessionValidityStore')

The time from which the sessions of an account are valid; null on a host without the user extension\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeUserArtifactsController.CommitAsync(System.Guid,System.Threading.CancellationToken)'></a>

## NodeUserArtifactsController\.CommitAsync\(Guid, CancellationToken\) Method

Ends an upload: checks the whole content against the promised id and the allowed types and makes the artifact usable\. No object is made for the check\.

The check is the server step `server.upload`, so it waits for its turn and goes on when the caller leaves (18 §7). Whoever gets 202 asks again and gets the same answer.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> CommitAsync(System.Guid uploadId, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserArtifactsController.CommitAsync(System.Guid,System.Threading.CancellationToken).uploadId'></a>

`uploadId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The upload\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserArtifactsController.CommitAsync(System.Guid,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeArtifactResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeartifactresult 'DiGi\.Node\.Classes\.NodeArtifactResult'), also when it is asked again; 202 with a [DiGi\.Node\.Classes\.NodeArtifactUploadResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeartifactuploadresult 'DiGi\.Node\.Classes\.NodeArtifactUploadResult') and `Retry-After` while it still waits or runs; 400 when the content is refused, which deletes the upload; 401 without a session; 404 for an unknown upload; 409 when a part is missing; 429 when too many server steps of the account wait; 503 as for the start\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserArtifactsController.GetAsync(string,System.Threading.CancellationToken)'></a>

## NodeUserArtifactsController\.GetAsync\(string, CancellationToken\) Method

Downloads an artifact of the caller as a gzip file\. A part of it can be asked for with `Range`\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetAsync(string? sha256, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserArtifactsController.GetAsync(string,System.Threading.CancellationToken).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The id of the artifact\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserArtifactsController.GetAsync(string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 or 206 with the file; 401 without a session; 404 for an artifact the caller has no reference for, whether or not it exists; 410 when the file is gone from the server; 503 when the service is off or cannot read it\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserArtifactsController.PartAsync(System.Guid,string,System.Threading.CancellationToken)'></a>

## NodeUserArtifactsController\.PartAsync\(Guid, string, CancellationToken\) Method

Takes one part of an upload: the raw bytes of one complete gzip stream of at most 64 MiB\. Parts may come in any order, and a part sent again replaces the first\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> PartAsync(System.Guid uploadId, string? number, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserArtifactsController.PartAsync(System.Guid,string,System.Threading.CancellationToken).uploadId'></a>

`uploadId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The upload\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserArtifactsController.PartAsync(System.Guid,string,System.Threading.CancellationToken).number'></a>

`number` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The number of the part, from 1\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserArtifactsController.PartAsync(System.Guid,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
204 when the part is kept; 400 when it is no complete gzip stream; 401 without a session; 404 for an unknown upload; 409 when it is committed or the quota is reached; 413 over a limit; 429 when the unfinished uploads are too large together; 503 as for the start\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserArtifactsController.PinAsync(string,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodeUserArtifactsController\.PinAsync\(string, JsonObject, CancellationToken\) Method

Keeps an artifact of the caller beyond its retention, or releases it \(18 §4\.3\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> PinAsync(string? sha256, System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserArtifactsController.PinAsync(string,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The id of the artifact\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserArtifactsController.PinAsync(string,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

A [DiGi\.Node\.Classes\.NodeArtifactPinRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeartifactpinrequest 'DiGi\.Node\.Classes\.NodeArtifactPinRequest')\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserArtifactsController.PinAsync(string,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
204 when it is done; 400 for another body; 401 without a session; 404 for an artifact the caller has no reference for; 503 when the service is off or the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserArtifactsController.StartAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodeUserArtifactsController\.StartAsync\(JsonObject, CancellationToken\) Method

Starts an upload: a DiGi object of the types of [ServerUpload](DiGi.Node.WebAPI.Constants.md#DiGi.Node.WebAPI.Constants.ServerUpload 'DiGi\.Node\.WebAPI\.Constants\.ServerUpload') or a file of its media types \(`server.upload`, 18 §7\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> StartAsync(System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserArtifactsController.StartAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

A [DiGi\.Node\.Classes\.NodeArtifactUploadRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeartifactuploadrequest 'DiGi\.Node\.Classes\.NodeArtifactUploadRequest')\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserArtifactsController.StartAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeArtifactUploadResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeartifactuploadresult 'DiGi\.Node\.Classes\.NodeArtifactUploadResult'); 400 for a request that is not allowed; 401 without a session; 409 `QuotaExceeded`; 429 with too many unfinished uploads; 503 when the service is off, short of space \(`StorageFull`\) or the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserArtifactsController.UserAsync(System.Threading.CancellationToken)'></a>

## NodeUserArtifactsController\.UserAsync\(CancellationToken\) Method

Resolves the caller from the user session alone and asks whether the service is on\.

```csharp
private System.Threading.Tasks.Task<(DiGi.Node.Classes.NodeUser? NodeUser,Microsoft.AspNetCore.Mvc.IActionResult? Refusal)> UserAsync(System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserArtifactsController.UserAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The account, or the answer to send instead\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserEstimatesController'></a>

## NodeUserEstimatesController Class

What a run would need, before it is started \(`node/user/estimates`, 25 §3\.2\)\. It accepts a session or a personal access token of the scope `node.run` \(04 §6\.1\), creates nothing and promises nothing\.

Only the caller's own finished jobs give the speed, and anything that is not the caller's is answered 404.

```csharp
public class NodeUserEstimatesController : DiGi.WebAPI.Classes.WebAPIController
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.AspNetCore\.Mvc\.ControllerBase](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase 'Microsoft\.AspNetCore\.Mvc\.ControllerBase') → [DiGi\.WebAPI\.Classes\.WebAPIController](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.webapicontroller 'DiGi\.WebAPI\.Classes\.WebAPIController') → NodeUserEstimatesController
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeUserEstimatesController.NodeUserEstimatesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeEstimateLimiter,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator)'></a>

## NodeUserEstimatesController\(NodeServiceState, NodePostgreSQLConverter, NodeAdminConfiguration, NodeHeartbeatSignal, NodeServerStepQueue, NodeEstimateLimiter, TimeProvider, IUserDirectory, SecurityKeyManager, TokenRevocationStore, SessionValidityStore, IAccessTokenValidator\) Constructor

Initializes a new instance of the [NodeUserEstimatesController](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeUserEstimatesController 'DiGi\.Node\.WebAPI\.Classes\.NodeUserEstimatesController') class\.

```csharp
public NodeUserEstimatesController(DiGi.Node.WebAPI.Classes.NodeServiceState nodeServiceState, DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodeAdminConfiguration nodeAdminConfiguration, DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal nodeHeartbeatSignal, DiGi.Node.WebAPI.Classes.NodeServerStepQueue nodeServerStepQueue, DiGi.Node.WebAPI.Classes.NodeEstimateLimiter nodeEstimateLimiter, System.TimeProvider timeProvider, DiGi.Node.Interfaces.IUserDirectory? userDirectory=null, DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager=null, DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore=null, DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore=null, DiGi.WebAPI.Interfaces.IAccessTokenValidator? accessTokenValidator=null);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserEstimatesController.NodeUserEstimatesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeEstimateLimiter,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).nodeServiceState'></a>

`nodeServiceState` [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState')

The settings of the running service\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserEstimatesController.NodeUserEstimatesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeEstimateLimiter,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserEstimatesController.NodeUserEstimatesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeEstimateLimiter,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).nodeAdminConfiguration'></a>

`nodeAdminConfiguration` [NodeAdminConfiguration](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeAdminConfiguration 'DiGi\.Node\.WebAPI\.Classes\.NodeAdminConfiguration')

The keys of the system definitions\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserEstimatesController.NodeUserEstimatesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeEstimateLimiter,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).nodeHeartbeatSignal'></a>

`nodeHeartbeatSignal` [NodeHeartbeatSignal](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal 'DiGi\.Node\.WebAPI\.Classes\.NodeHeartbeatSignal')

The held heartbeats, to read which machines are connected\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserEstimatesController.NodeUserEstimatesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeEstimateLimiter,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).nodeServerStepQueue'></a>

`nodeServerStepQueue` [NodeServerStepQueue](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServerStepQueue 'DiGi\.Node\.WebAPI\.Classes\.NodeServerStepQueue')

The steps the server itself runs\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserEstimatesController.NodeUserEstimatesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeEstimateLimiter,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).nodeEstimateLimiter'></a>

`nodeEstimateLimiter` [NodeEstimateLimiter](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeEstimateLimiter 'DiGi\.Node\.WebAPI\.Classes\.NodeEstimateLimiter')

The estimates of each account in the last hour\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserEstimatesController.NodeUserEstimatesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeEstimateLimiter,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock of the service\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserEstimatesController.NodeUserEstimatesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeEstimateLimiter,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).userDirectory'></a>

`userDirectory` [DiGi\.Node\.Interfaces\.IUserDirectory](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.iuserdirectory 'DiGi\.Node\.Interfaces\.IUserDirectory')

The accounts of the platform; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserEstimatesController.NodeUserEstimatesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeEstimateLimiter,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).securityKeyManager'></a>

`securityKeyManager` [DiGi\.WebAPI\.Classes\.SecurityKeyManager](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.securitykeymanager 'DiGi\.WebAPI\.Classes\.SecurityKeyManager')

The keys the user sessions are signed with; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserEstimatesController.NodeUserEstimatesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeEstimateLimiter,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).tokenRevocationStore'></a>

`tokenRevocationStore` [DiGi\.WebAPI\.Classes\.TokenRevocationStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.tokenrevocationstore 'DiGi\.WebAPI\.Classes\.TokenRevocationStore')

The revoked user sessions; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserEstimatesController.NodeUserEstimatesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeEstimateLimiter,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).sessionValidityStore'></a>

`sessionValidityStore` [DiGi\.WebAPI\.Classes\.SessionValidityStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.sessionvaliditystore 'DiGi\.WebAPI\.Classes\.SessionValidityStore')

The time from which the sessions of an account are valid; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserEstimatesController.NodeUserEstimatesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeEstimateLimiter,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).accessTokenValidator'></a>

`accessTokenValidator` [DiGi\.WebAPI\.Interfaces\.IAccessTokenValidator](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.interfaces.iaccesstokenvalidator 'DiGi\.WebAPI\.Interfaces\.IAccessTokenValidator')

The personal access tokens; null on a host without the user extension\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeUserEstimatesController.PostAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodeUserEstimatesController\.PostAsync\(JsonObject, CancellationToken\) Method

Estimates a run of a script or a workflow: the amount of work, the time as a range from the caller's own finished jobs, the free machines counted and the expected transfer \(25 §3\.2\)\. A workflow's amount comes from the count of its source, which reads no model\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> PostAsync(System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserEstimatesController.PostAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

A [DiGi\.Node\.Classes\.NodeEstimateRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeestimaterequest 'DiGi\.Node\.Classes\.NodeEstimateRequest')\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserEstimatesController.PostAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeRunEstimate](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.noderunestimate 'DiGi\.Node\.Classes\.NodeRunEstimate'), without a range when there are fewer than three finished jobs or no free machine; 400 for a request or parameters that do not fit; 401 without a session or a `node.run` token; 404 for a script, workflow, artifact or machine the caller cannot use; 409 for a disabled script; 429 over `estimates.maxPerHour`; 503 when the service is off or the data cannot be read\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserEventsController'></a>

## NodeUserEventsController Class

The activity feed of a signed\-in account \(`node/user/events`, 04 §6, 17 §7\.3\): the events it is told, the summary of its bell and the marking of events as read\.

The feed accepts a session or a personal access token of the scope `node.read`, and a token never gets an event of severity Security (04 §6.1, D115). The summary and the marking accept a session only.

The events are the caller's own rows, one per recipient, so another account's events are never in the answer.

```csharp
public class NodeUserEventsController : DiGi.WebAPI.Classes.WebAPIController
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.AspNetCore\.Mvc\.ControllerBase](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase 'Microsoft\.AspNetCore\.Mvc\.ControllerBase') → [DiGi\.WebAPI\.Classes\.WebAPIController](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.webapicontroller 'DiGi\.WebAPI\.Classes\.WebAPIController') → NodeUserEventsController
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeUserEventsController.NodeUserEventsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator,DiGi.Node.WebAPI.Classes.NodeSweepState,System.TimeProvider)'></a>

## NodeUserEventsController\(NodeServiceState, NodePostgreSQLConverter, IUserDirectory, SecurityKeyManager, TokenRevocationStore, SessionValidityStore, IAccessTokenValidator, NodeSweepState, TimeProvider\) Constructor

Initializes a new instance of the [NodeUserEventsController](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeUserEventsController 'DiGi\.Node\.WebAPI\.Classes\.NodeUserEventsController') class\.

```csharp
public NodeUserEventsController(DiGi.Node.WebAPI.Classes.NodeServiceState nodeServiceState, DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.Interfaces.IUserDirectory? userDirectory=null, DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager=null, DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore=null, DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore=null, DiGi.WebAPI.Interfaces.IAccessTokenValidator? accessTokenValidator=null, DiGi.Node.WebAPI.Classes.NodeSweepState? nodeSweepState=null, System.TimeProvider? timeProvider=null);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserEventsController.NodeUserEventsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator,DiGi.Node.WebAPI.Classes.NodeSweepState,System.TimeProvider).nodeServiceState'></a>

`nodeServiceState` [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState')

The settings of the running service\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserEventsController.NodeUserEventsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator,DiGi.Node.WebAPI.Classes.NodeSweepState,System.TimeProvider).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserEventsController.NodeUserEventsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator,DiGi.Node.WebAPI.Classes.NodeSweepState,System.TimeProvider).userDirectory'></a>

`userDirectory` [DiGi\.Node\.Interfaces\.IUserDirectory](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.iuserdirectory 'DiGi\.Node\.Interfaces\.IUserDirectory')

The accounts of the platform; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserEventsController.NodeUserEventsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator,DiGi.Node.WebAPI.Classes.NodeSweepState,System.TimeProvider).securityKeyManager'></a>

`securityKeyManager` [DiGi\.WebAPI\.Classes\.SecurityKeyManager](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.securitykeymanager 'DiGi\.WebAPI\.Classes\.SecurityKeyManager')

The keys the user sessions are signed with; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserEventsController.NodeUserEventsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator,DiGi.Node.WebAPI.Classes.NodeSweepState,System.TimeProvider).tokenRevocationStore'></a>

`tokenRevocationStore` [DiGi\.WebAPI\.Classes\.TokenRevocationStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.tokenrevocationstore 'DiGi\.WebAPI\.Classes\.TokenRevocationStore')

The revoked user sessions; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserEventsController.NodeUserEventsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator,DiGi.Node.WebAPI.Classes.NodeSweepState,System.TimeProvider).sessionValidityStore'></a>

`sessionValidityStore` [DiGi\.WebAPI\.Classes\.SessionValidityStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.sessionvaliditystore 'DiGi\.WebAPI\.Classes\.SessionValidityStore')

The time from which the sessions of an account are valid; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserEventsController.NodeUserEventsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator,DiGi.Node.WebAPI.Classes.NodeSweepState,System.TimeProvider).accessTokenValidator'></a>

`accessTokenValidator` [DiGi\.WebAPI\.Interfaces\.IAccessTokenValidator](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.interfaces.iaccesstokenvalidator 'DiGi\.WebAPI\.Interfaces\.IAccessTokenValidator')

The personal access tokens; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserEventsController.NodeUserEventsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator,DiGi.Node.WebAPI.Classes.NodeSweepState,System.TimeProvider).nodeSweepState'></a>

`nodeSweepState` [NodeSweepState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeSweepState 'DiGi\.Node\.WebAPI\.Classes\.NodeSweepState')

When the timer of the sweeps last ran, or null on a host without the timer\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserEventsController.NodeUserEventsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator,DiGi.Node.WebAPI.Classes.NodeSweepState,System.TimeProvider).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock, or null for the system clock\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeUserEventsController.GetAsync(System.Nullable_long_,System.Nullable_int_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,string,System.Threading.CancellationToken)'></a>

## NodeUserEventsController\.GetAsync\(Nullable\<long\>, Nullable\<int\>, Nullable\<Guid\>, Nullable\<Guid\>, string, string, CancellationToken\) Method

Lists the caller's events, newest first, with the cursor to ask for the newer ones and the one for the older ones \(04 §6\)\.

The cursor is the serial of an event, the microseconds since the epoch of its time. A token never gets an event of severity Security; the session of the same account does.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetAsync(System.Nullable<long> after=null, System.Nullable<int> take=null, System.Nullable<System.Guid> nodeId=null, System.Nullable<System.Guid> jobId=null, string? category=null, string? before=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserEventsController.GetAsync(System.Nullable_long_,System.Nullable_int_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,string,System.Threading.CancellationToken).after'></a>

`after` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The serial after which events are listed, or nothing for the newest ones\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserEventsController.GetAsync(System.Nullable_long_,System.Nullable_int_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,string,System.Threading.CancellationToken).take'></a>

`take` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

How many at most; 50 by default, never over 200\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserEventsController.GetAsync(System.Nullable_long_,System.Nullable_int_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,string,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

A machine, to list only the events about it\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserEventsController.GetAsync(System.Nullable_long_,System.Nullable_int_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,string,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

A job, to list only the events about it\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserEventsController.GetAsync(System.Nullable_long_,System.Nullable_int_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,string,System.Threading.CancellationToken).category'></a>

`category` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

A [DiGi\.Node\.Enums\.NodeEventCategory](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventcategory 'DiGi\.Node\.Enums\.NodeEventCategory') by name or number, to list only the events in it \(17 §6\)\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserEventsController.GetAsync(System.Nullable_long_,System.Nullable_int_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,string,System.Threading.CancellationToken).before'></a>

`before` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The `OlderCursor` of a page, to list the events older than it with the same filters, or nothing for no upper end\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserEventsController.GetAsync(System.Nullable_long_,System.Nullable_int_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeEventsResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeeventsresult 'DiGi\.Node\.Classes\.NodeEventsResult'); 400 for a negative cursor, a `before` that is no cursor or an unknown category; 401 without a session or a `node.read` token; 404 for a machine or a job the caller does not know; 503 when the service is off or the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserEventsController.ReadAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodeUserEventsController\.ReadAsync\(JsonObject, CancellationToken\) Method

Marks events of the caller as read, by their ids or up to a time \(04 §6\)\. An id that is not one of the caller's events is ignored\. A decision stays in the banner until it is resolved\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> ReadAsync(System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserEventsController.ReadAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

A [DiGi\.Node\.Classes\.NodeEventReadRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeeventreadrequest 'DiGi\.Node\.Classes\.NodeEventReadRequest') with `Ids` \(at most 200\) or `UpTo`, not both\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserEventsController.ReadAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with the [DiGi\.Node\.Classes\.NodeEventSummaryResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeeventsummaryresult 'DiGi\.Node\.Classes\.NodeEventSummaryResult') after the change; 400 without a JSON content type, for a body that does not match, for neither or both of `Ids` and `UpTo` or for too many ids; 401 without a session; 503 when the service is off or the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserEventsController.ReaderAsync(System.Threading.CancellationToken)'></a>

## NodeUserEventsController\.ReaderAsync\(CancellationToken\) Method

Resolves the caller of a read from a session or a token of the scope `node.read`, failing closed \(04 §6\.1\), and tells which of the two it was\.

```csharp
private System.Threading.Tasks.Task<(DiGi.Node.Classes.NodeUserResult? NodeUserResult,bool IsSession)> ReaderAsync(System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserEventsController.ReaderAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[DiGi\.Node\.Classes\.NodeUserResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuserresult 'DiGi\.Node\.Classes\.NodeUserResult')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer of the account read and whether the credential was a user session\. The answer holds no account when there is no such credential; it is null when the account or the validity of its session cannot be read, or there is no user extension to ask\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserEventsController.SummaryAsync(System.Threading.CancellationToken)'></a>

## NodeUserEventsController\.SummaryAsync\(CancellationToken\) Method

Gives what the bell of the page shows: how many events wait, whether a decision or a security event is among them, and whether the page should keep asking \(04 §6, D62\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> SummaryAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserEventsController.SummaryAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeEventSummaryResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeeventsummaryresult 'DiGi\.Node\.Classes\.NodeEventSummaryResult'); 401 without a session; 503 when the service is off or the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserEventsController.UserAsync(System.Threading.CancellationToken)'></a>

## NodeUserEventsController\.UserAsync\(CancellationToken\) Method

Resolves the caller of a route that takes the user session alone, failing closed \(04 §6\)\.

```csharp
private System.Threading.Tasks.Task<DiGi.Node.Classes.NodeUserResult?> UserAsync(System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserEventsController.UserAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodeUserResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuserresult 'DiGi\.Node\.Classes\.NodeUserResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer, holding no account when there is no session for an existing account; null when the account or the validity of its session cannot be read, or there is no user extension to ask\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController'></a>

## NodeUserJobsController Class

The job routes of a signed\-in account \(`node/user/jobs`, 04 §6\): run a script, list and read the jobs, cancel one and run one again\.

The two reads accept a session or a personal access token of the scope `node.read`. The writes accept a session only: running with a token is the scope `node.run` of phase 3 (04 §6.1).

Every job is the creator's: another account's job is answered 404, as one that does not exist.

```csharp
public class NodeUserJobsController : DiGi.WebAPI.Classes.WebAPIController
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.AspNetCore\.Mvc\.ControllerBase](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase 'Microsoft\.AspNetCore\.Mvc\.ControllerBase') → [DiGi\.WebAPI\.Classes\.WebAPIController](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.webapicontroller 'DiGi\.WebAPI\.Classes\.WebAPIController') → NodeUserJobsController
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.NodeUserJobsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator)'></a>

## NodeUserJobsController\(NodeServiceState, NodePostgreSQLConverter, NodeHeartbeatSignal, NodeWorkflowSignal, NodeAdminConfiguration, NodeServerStepQueue, TimeProvider, IUserDirectory, SecurityKeyManager, TokenRevocationStore, SessionValidityStore, IAccessTokenValidator\) Constructor

Initializes a new instance of the [NodeUserJobsController](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeUserJobsController 'DiGi\.Node\.WebAPI\.Classes\.NodeUserJobsController') class\.

```csharp
public NodeUserJobsController(DiGi.Node.WebAPI.Classes.NodeServiceState nodeServiceState, DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal nodeHeartbeatSignal, DiGi.Node.WebAPI.Classes.NodeWorkflowSignal nodeWorkflowSignal, DiGi.Node.WebAPI.Classes.NodeAdminConfiguration nodeAdminConfiguration, DiGi.Node.WebAPI.Classes.NodeServerStepQueue nodeServerStepQueue, System.TimeProvider timeProvider, DiGi.Node.Interfaces.IUserDirectory? userDirectory=null, DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager=null, DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore=null, DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore=null, DiGi.WebAPI.Interfaces.IAccessTokenValidator? accessTokenValidator=null);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.NodeUserJobsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).nodeServiceState'></a>

`nodeServiceState` [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState')

The settings of the running service\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.NodeUserJobsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.NodeUserJobsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).nodeHeartbeatSignal'></a>

`nodeHeartbeatSignal` [NodeHeartbeatSignal](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal 'DiGi\.Node\.WebAPI\.Classes\.NodeHeartbeatSignal')

The held heartbeats, woken when a job arrives or is cancelled\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.NodeUserJobsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).nodeWorkflowSignal'></a>

`nodeWorkflowSignal` [NodeWorkflowSignal](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeWorkflowSignal 'DiGi\.Node\.WebAPI\.Classes\.NodeWorkflowSignal')

The signal that a job ended, so its workflow goes on\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.NodeUserJobsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).nodeAdminConfiguration'></a>

`nodeAdminConfiguration` [NodeAdminConfiguration](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeAdminConfiguration 'DiGi\.Node\.WebAPI\.Classes\.NodeAdminConfiguration')

The keys of the system definitions, for the check of a saved setup\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.NodeUserJobsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).nodeServerStepQueue'></a>

`nodeServerStepQueue` [NodeServerStepQueue](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServerStepQueue 'DiGi\.Node\.WebAPI\.Classes\.NodeServerStepQueue')

The steps the server itself runs, for the check of a saved setup\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.NodeUserJobsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock of the service\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.NodeUserJobsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).userDirectory'></a>

`userDirectory` [DiGi\.Node\.Interfaces\.IUserDirectory](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.iuserdirectory 'DiGi\.Node\.Interfaces\.IUserDirectory')

The accounts of the platform; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.NodeUserJobsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).securityKeyManager'></a>

`securityKeyManager` [DiGi\.WebAPI\.Classes\.SecurityKeyManager](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.securitykeymanager 'DiGi\.WebAPI\.Classes\.SecurityKeyManager')

The keys the user sessions are signed with; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.NodeUserJobsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).tokenRevocationStore'></a>

`tokenRevocationStore` [DiGi\.WebAPI\.Classes\.TokenRevocationStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.tokenrevocationstore 'DiGi\.WebAPI\.Classes\.TokenRevocationStore')

The revoked user sessions; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.NodeUserJobsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).sessionValidityStore'></a>

`sessionValidityStore` [DiGi\.WebAPI\.Classes\.SessionValidityStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.sessionvaliditystore 'DiGi\.WebAPI\.Classes\.SessionValidityStore')

The time from which the sessions of an account are valid; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.NodeUserJobsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).accessTokenValidator'></a>

`accessTokenValidator` [DiGi\.WebAPI\.Interfaces\.IAccessTokenValidator](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.interfaces.iaccesstokenvalidator 'DiGi\.WebAPI\.Interfaces\.IAccessTokenValidator')

The personal access tokens; null on a host without the user extension\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.ApproveAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodeUserJobsController\.ApproveAsync\(Guid, JsonObject, CancellationToken\) Method

Checks a new job against the script and the machines it may go to, stores it and wakes those machines\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> ApproveAsync(System.Guid id, System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.ApproveAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.ApproveAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body, a [DiGi\.Node\.Classes\.NodeApprovalRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeapprovalrequest 'DiGi\.Node\.Classes\.NodeApprovalRequest'): another machine, and whether to always allow\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.ApproveAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with the [DiGi\.Node\.Classes\.NodeJob](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejob 'DiGi\.Node\.Classes\.NodeJob'); 401 without a session, also with a personal access token; 403 `NotForModels`, `AiPaused`, `AiDenied` or `SessionNotFresh`; 404 for no such job or machine; 409 when it does not wait; 429 at a limit\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.CancelAsync(System.Guid,System.Threading.CancellationToken)'></a>

## NodeUserJobsController\.CancelAsync\(Guid, CancellationToken\) Method

Cancels one of the caller's jobs: a queued or interrupted one ends at once, one a machine works on is asked to stop \(04 §6\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> CancelAsync(System.Guid id, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.CancelAsync(System.Guid,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.CancelAsync(System.Guid,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeJobStateResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobstateresult 'DiGi\.Node\.Classes\.NodeJobStateResult'); 400 without a JSON content type; 401 without a session; 404 for a job that is not the caller's; 409 for a job that has ended; 503 when the service is off or the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.DeleteAsync(System.Nullable_System.Guid_,System.Threading.CancellationToken)'></a>

## NodeUserJobsController\.DeleteAsync\(Nullable\<Guid\>, CancellationToken\) Method

Deletes one of the caller's ended jobs with its log, its result and its files \(05 §5, D95\)\. It cannot be undone\. A file another run of the account uses, or that the user uploaded, stays\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> DeleteAsync(System.Nullable<System.Guid> id=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.DeleteAsync(System.Nullable_System.Guid_,System.Threading.CancellationToken).id'></a>

`id` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The job\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.DeleteAsync(System.Nullable_System.Guid_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200; 400 without an id; 401 without the user's session; 403 for an AI model; 404 for a job that is not the caller's; 409 for a job that has not ended, or that is part of a workflow; 503 when the service is off or the data cannot be written\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.DenyAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodeUserJobsController\.DenyAsync\(Guid, JsonObject, CancellationToken\) Method

The user's Deny for a job of an AI model that waits \(19 §5\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> DenyAsync(System.Guid id, System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.DenyAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.DenyAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

An empty JSON object, so only a page of the same site can send it\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.DenyAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with the [DiGi\.Node\.Classes\.NodeJob](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejob 'DiGi\.Node\.Classes\.NodeJob'); 401 without a session; 403 `NotForModels`; 404; 409 when it does not wait\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.GetAsync(System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,System.Threading.CancellationToken)'></a>

## NodeUserJobsController\.GetAsync\(Nullable\<int\>, Nullable\<int\>, Nullable\<bool\>, CancellationToken\) Method

Lists the caller's jobs, newest first, with their progress \(04 §6\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetAsync(System.Nullable<int> state=null, System.Nullable<int> take=null, System.Nullable<bool> standalone=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.GetAsync(System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,System.Threading.CancellationToken).state'></a>

`state` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

A [DiGi\.Node\.Enums\.NodeJobStatus](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobstatus 'DiGi\.Node\.Enums\.NodeJobStatus') to list only the jobs in it, or nothing for all\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.GetAsync(System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,System.Threading.CancellationToken).take'></a>

`take` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

How many at most; 50 by default, never over 200\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.GetAsync(System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,System.Threading.CancellationToken).standalone'></a>

`standalone` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

True to list only the jobs that belong to no workflow, as a page does that lists workflows of its own\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.GetAsync(System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeJobsResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobsresult 'DiGi\.Node\.Classes\.NodeJobsResult'); 400 for an unknown state; 401 without a session or a `node.read` token; 503 when the service is off or the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.GetByIdAsync(System.Guid,System.Threading.CancellationToken)'></a>

## NodeUserJobsController\.GetByIdAsync\(Guid, CancellationToken\) Method

Reads one of the caller's jobs with its last log lines and its result \(04 §6\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetByIdAsync(System.Guid id, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.GetByIdAsync(System.Guid,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.GetByIdAsync(System.Guid,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeJobDetailsResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobdetailsresult 'DiGi\.Node\.Classes\.NodeJobDetailsResult'); 401 without a session or a `node.read` token; 404 for a job that is not the caller's; 503 when the service is off or the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.PossibleMachines(System.Collections.Generic.List_DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult_,DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_)'></a>

## NodeUserJobsController\.PossibleMachines\(List\<NodeUserMachineResult\>, PackageManifest, NodeJobTarget, Nullable\<Guid\>\) Method

Picks the machines a job of the target may go to, or says why the named machine cannot run it\.

```csharp
private static (System.Collections.Generic.List<DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult> NodeUserMachineResults,DiGi.Node.WebAPI.Classes.NodeErrorContentResult? NodeErrorContentResult) PossibleMachines(System.Collections.Generic.List<DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult> nodeUserMachineResults, DiGi.Node.Classes.PackageManifest? packageManifest, DiGi.Node.Enums.NodeJobTarget nodeJobTarget, System.Nullable<System.Guid> nodeId);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.PossibleMachines(System.Collections.Generic.List_DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult_,DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_).nodeUserMachineResults'></a>

`nodeUserMachineResults` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.PostgreSQL\.Classes\.NodeUserMachineResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodeusermachineresult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeUserMachineResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.PossibleMachines(System.Collections.Generic.List_DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult_,DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_).packageManifest'></a>

`packageManifest` [DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.PossibleMachines(System.Collections.Generic.List_DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult_,DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_).nodeJobTarget'></a>

`nodeJobTarget` [DiGi\.Node\.Enums\.NodeJobTarget](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobtarget 'DiGi\.Node\.Enums\.NodeJobTarget')

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.PossibleMachines(System.Collections.Generic.List_DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult_,DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

#### Returns
[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.PostgreSQL\.Classes\.NodeUserMachineResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodeusermachineresult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeUserMachineResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[NodeErrorContentResult](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeErrorContentResult 'DiGi\.Node\.WebAPI\.Classes\.NodeErrorContentResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.PostAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodeUserJobsController\.PostAsync\(JsonObject, CancellationToken\) Method

Runs a script: creates a queued job, gives the best free machine a head start and wakes the machines that may take it \(04 §6, D57\)\.

A repeated `requestId` answers the job it already created, so a click lost on a slow link never runs twice. A request with the header `X-DiGi-Subject: Assistant` is recorded as made by the assistant (19 §7).

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> PostAsync(System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.PostAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

A [DiGi\.Node\.Classes\.NodeJobCreateRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobcreaterequest 'DiGi\.Node\.Classes\.NodeJobCreateRequest')\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.PostAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with the [DiGi\.Node\.Classes\.NodeJob](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejob 'DiGi\.Node\.Classes\.NodeJob'); 400 for a request or input that does not fit; 401 without a session; 404 for a script or machine the caller cannot use; 409 for a disabled script \(with the newest version\) or a reused `requestId`; 413 for an input over the limit; 429 when the account has too many jobs; 503 when the service is off or the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.ReaderAsync(System.Threading.CancellationToken)'></a>

## NodeUserJobsController\.ReaderAsync\(CancellationToken\) Method

Resolves the caller of a read from a session or a token of the scope `node.read`, failing closed \(04 §6\.1\)\.

```csharp
private System.Threading.Tasks.Task<DiGi.Node.Classes.NodeUserResult?> ReaderAsync(System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.ReaderAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodeUserResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuserresult 'DiGi\.Node\.Classes\.NodeUserResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer, holding no account when there is no such credential; null when the account or the validity of its session cannot be read, or there is no user extension to ask\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.RequestNodeJobCreator()'></a>

## NodeUserJobsController\.RequestNodeJobCreator\(\) Method

Says who asks for a job from the request's subject header \(19 §7\); null for a value the service does not know\.

```csharp
private System.Nullable<DiGi.Node.Enums.NodeJobCreator> RequestNodeJobCreator();
```

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[DiGi\.Node\.Enums\.NodeJobCreator](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobcreator 'DiGi\.Node\.Enums\.NodeJobCreator')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.RerunAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodeUserJobsController\.RerunAsync\(Guid, JsonObject, CancellationToken\) Method

Runs an expired, failed or cancelled job again with the same input, continuing from its checkpoint \(04 §6\)\.

When its version of the script is disabled, the answer is 409 with the newest one; sending that as `packageId` starts it from the beginning (D102).

With `memoryLimitMiB` the new job may use more memory than the manifest's limit, up to its signed upper end; 400 above it, for a user's package, or when no machine gives a job that much (25 §2, D126). Without it the job keeps the limit it had, for the same package.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> RerunAsync(System.Guid id, System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.RerunAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job to run again\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.RerunAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

A [DiGi\.Node\.Classes\.NodeJobRerunRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobrerunrequest 'DiGi\.Node\.Classes\.NodeJobRerunRequest'), or an empty object\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.RerunAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with the new [DiGi\.Node\.Classes\.NodeJob](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejob 'DiGi\.Node\.Classes\.NodeJob'); otherwise the answers of [PostAsync\(JsonObject, CancellationToken\)](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeUserJobsController.PostAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken) 'DiGi\.Node\.WebAPI\.Classes\.NodeUserJobsController\.PostAsync\(System\.Text\.Json\.Nodes\.JsonObject, System\.Threading\.CancellationToken\)'), and 409 for a job that has not expired, failed or been cancelled\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.UserAsync(System.Threading.CancellationToken)'></a>

## NodeUserJobsController\.UserAsync\(CancellationToken\) Method

Resolves the caller of a write from the user session alone, failing closed \(04 §6\)\.

```csharp
private System.Threading.Tasks.Task<DiGi.Node.Classes.NodeUserResult?> UserAsync(System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.UserAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodeUserResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuserresult 'DiGi\.Node\.Classes\.NodeUserResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer, holding no account when there is no session for an existing account; null when the account or the validity of its session cannot be read, or there is no user extension to ask\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.Wake(System.Collections.Generic.List_System.Guid_,System.Nullable_System.Guid_)'></a>

## NodeUserJobsController\.Wake\(List\<Guid\>, Nullable\<Guid\>\) Method

Wakes the machine with the head start at once and the others when it ends; without one, all at once\.

```csharp
private void Wake(System.Collections.Generic.List<System.Guid> nodeIds, System.Nullable<System.Guid> preferredNodeId);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.Wake(System.Collections.Generic.List_System.Guid_,System.Nullable_System.Guid_).nodeIds'></a>

`nodeIds` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.WebAPI.Classes.NodeUserJobsController.Wake(System.Collections.Generic.List_System.Guid_,System.Nullable_System.Guid_).preferredNodeId'></a>

`preferredNodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.WebAPI.Classes.NodeUserMachinesController'></a>

## NodeUserMachinesController Class

The read routes about the machines of a signed\-in account \(`node/user/nodes`, 04 §6\): the list with the derived status, and for one machine the scripts that can run on it\.

Both accept a session or a personal access token of the scope `node.read` (04 §6.1). A member of a shared machine sees only what 15 §7 allows.

```csharp
public class NodeUserMachinesController : DiGi.WebAPI.Classes.WebAPIController
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.AspNetCore\.Mvc\.ControllerBase](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase 'Microsoft\.AspNetCore\.Mvc\.ControllerBase') → [DiGi\.WebAPI\.Classes\.WebAPIController](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.webapicontroller 'DiGi\.WebAPI\.Classes\.WebAPIController') → NodeUserMachinesController
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeUserMachinesController.NodeUserMachinesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator)'></a>

## NodeUserMachinesController\(NodeServiceState, NodePostgreSQLConverter, NodeSettingCache, NodeHeartbeatSignal, TimeProvider, IUserDirectory, SecurityKeyManager, TokenRevocationStore, SessionValidityStore, IAccessTokenValidator\) Constructor

Initializes a new instance of the [NodeUserMachinesController](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeUserMachinesController 'DiGi\.Node\.WebAPI\.Classes\.NodeUserMachinesController') class\.

```csharp
public NodeUserMachinesController(DiGi.Node.WebAPI.Classes.NodeServiceState nodeServiceState, DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodeSettingCache nodeSettingCache, DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal nodeHeartbeatSignal, System.TimeProvider timeProvider, DiGi.Node.Interfaces.IUserDirectory? userDirectory=null, DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager=null, DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore=null, DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore=null, DiGi.WebAPI.Interfaces.IAccessTokenValidator? accessTokenValidator=null);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserMachinesController.NodeUserMachinesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).nodeServiceState'></a>

`nodeServiceState` [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState')

The settings of the running service\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserMachinesController.NodeUserMachinesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserMachinesController.NodeUserMachinesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).nodeSettingCache'></a>

`nodeSettingCache` [NodeSettingCache](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeSettingCache 'DiGi\.Node\.WebAPI\.Classes\.NodeSettingCache')

The settings for everybody, kept in memory\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserMachinesController.NodeUserMachinesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).nodeHeartbeatSignal'></a>

`nodeHeartbeatSignal` [NodeHeartbeatSignal](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal 'DiGi\.Node\.WebAPI\.Classes\.NodeHeartbeatSignal')

The held heartbeats, which count as hearing from a machine\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserMachinesController.NodeUserMachinesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock of the service\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserMachinesController.NodeUserMachinesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).userDirectory'></a>

`userDirectory` [DiGi\.Node\.Interfaces\.IUserDirectory](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.iuserdirectory 'DiGi\.Node\.Interfaces\.IUserDirectory')

The accounts of the platform; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserMachinesController.NodeUserMachinesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).securityKeyManager'></a>

`securityKeyManager` [DiGi\.WebAPI\.Classes\.SecurityKeyManager](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.securitykeymanager 'DiGi\.WebAPI\.Classes\.SecurityKeyManager')

The keys the user sessions are signed with; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserMachinesController.NodeUserMachinesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).tokenRevocationStore'></a>

`tokenRevocationStore` [DiGi\.WebAPI\.Classes\.TokenRevocationStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.tokenrevocationstore 'DiGi\.WebAPI\.Classes\.TokenRevocationStore')

The revoked user sessions; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserMachinesController.NodeUserMachinesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).sessionValidityStore'></a>

`sessionValidityStore` [DiGi\.WebAPI\.Classes\.SessionValidityStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.sessionvaliditystore 'DiGi\.WebAPI\.Classes\.SessionValidityStore')

The time from which the sessions of an account are valid; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserMachinesController.NodeUserMachinesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).accessTokenValidator'></a>

`accessTokenValidator` [DiGi\.WebAPI\.Interfaces\.IAccessTokenValidator](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.interfaces.iaccesstokenvalidator 'DiGi\.WebAPI\.Interfaces\.IAccessTokenValidator')

The personal access tokens; null on a host without the user extension\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeUserMachinesController.GetAsync(System.Threading.CancellationToken)'></a>

## NodeUserMachinesController\.GetAsync\(CancellationToken\) Method

Lists the machines the caller owns and those shared with the caller \(04 §6\): the derived status, for an owner the live load \(§3\.5\), the caller's role and default choice\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserMachinesController.GetAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeOverviewsResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeoverviewsresult 'DiGi\.Node\.Classes\.NodeOverviewsResult'); 401 without a session or a `node.read` token; 503 when the service is off or the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserMachinesController.GetFitAsync(System.Guid,System.Threading.CancellationToken)'></a>

## NodeUserMachinesController\.GetFitAsync\(Guid, CancellationToken\) Method

For one machine, every script the caller can run with a verdict whether it fits \(04 §6\): the machine's "Can run" list\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetFitAsync(System.Guid id, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserMachinesController.GetFitAsync(System.Guid,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserMachinesController.GetFitAsync(System.Guid,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodePackageFitsResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepackagefitsresult 'DiGi\.Node\.Classes\.NodePackageFitsResult'); 401 without a session or a `node.read` token; 404 for a machine the caller has no grant on; 503 when the service is off or the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserMachinesController.UserAsync(System.Threading.CancellationToken)'></a>

## NodeUserMachinesController\.UserAsync\(CancellationToken\) Method

Resolves the caller from a session or a token of the scope `node.read`, failing closed \(04 §6\.1\)\.

```csharp
private System.Threading.Tasks.Task<DiGi.Node.Classes.NodeUserResult?> UserAsync(System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserMachinesController.UserAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodeUserResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuserresult 'DiGi\.Node\.Classes\.NodeUserResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer, holding no account when there is no such credential; null when the account or the validity of its session cannot be read, or there is no user extension to ask\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserNodesController'></a>

## NodeUserNodesController Class

The machines of a signed\-in account \(`node/user/nodes`, 04 §2\.3, D53, D58\): removing one, choosing the account's default machine and clearing its dispute mark \(07 §6\)\.

Session only - a personal access token is refused - and removing a machine or clearing its mark needs a session its user signed in to with a password within the last hour (D53). A machine of another account answers 404, never 403 (04 §1).

```csharp
public class NodeUserNodesController : DiGi.WebAPI.Classes.WebAPIController
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.AspNetCore\.Mvc\.ControllerBase](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase 'Microsoft\.AspNetCore\.Mvc\.ControllerBase') → [DiGi\.WebAPI\.Classes\.WebAPIController](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.webapicontroller 'DiGi\.WebAPI\.Classes\.WebAPIController') → NodeUserNodesController
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeUserNodesController.NodeUserNodesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore)'></a>

## NodeUserNodesController\(NodeServiceState, NodePostgreSQLConverter, NodeHeartbeatSignal, IUserDirectory, SecurityKeyManager, TokenRevocationStore, SessionValidityStore\) Constructor

Initializes a new instance of the [NodeUserNodesController](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeUserNodesController 'DiGi\.Node\.WebAPI\.Classes\.NodeUserNodesController') class\.

```csharp
public NodeUserNodesController(DiGi.Node.WebAPI.Classes.NodeServiceState nodeServiceState, DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal nodeHeartbeatSignal, DiGi.Node.Interfaces.IUserDirectory? userDirectory=null, DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager=null, DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore=null, DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore=null);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserNodesController.NodeUserNodesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore).nodeServiceState'></a>

`nodeServiceState` [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState')

The settings of the running service\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserNodesController.NodeUserNodesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserNodesController.NodeUserNodesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore).nodeHeartbeatSignal'></a>

`nodeHeartbeatSignal` [NodeHeartbeatSignal](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal 'DiGi\.Node\.WebAPI\.Classes\.NodeHeartbeatSignal')

The signal that wakes a held heartbeat\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserNodesController.NodeUserNodesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore).userDirectory'></a>

`userDirectory` [DiGi\.Node\.Interfaces\.IUserDirectory](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.iuserdirectory 'DiGi\.Node\.Interfaces\.IUserDirectory')

The accounts of the platform; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserNodesController.NodeUserNodesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore).securityKeyManager'></a>

`securityKeyManager` [DiGi\.WebAPI\.Classes\.SecurityKeyManager](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.securitykeymanager 'DiGi\.WebAPI\.Classes\.SecurityKeyManager')

The keys the user sessions are signed with; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserNodesController.NodeUserNodesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore).tokenRevocationStore'></a>

`tokenRevocationStore` [DiGi\.WebAPI\.Classes\.TokenRevocationStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.tokenrevocationstore 'DiGi\.WebAPI\.Classes\.TokenRevocationStore')

The revoked user sessions; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserNodesController.NodeUserNodesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore).sessionValidityStore'></a>

`sessionValidityStore` [DiGi\.WebAPI\.Classes\.SessionValidityStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.sessionvaliditystore 'DiGi\.WebAPI\.Classes\.SessionValidityStore')

The time from which the sessions of an account are valid; null on a host without the user extension\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeUserNodesController.ClearDisputeAsync(System.Guid,System.Threading.CancellationToken)'></a>

## NodeUserNodesController\.ClearDisputeAsync\(Guid, CancellationToken\) Method

Clears the dispute mark of a machine of the caller and tells its owners \(07 §6\): the machine is chosen again by "any of my machines" and "any machine I can use"\. A machine without a mark answers 200 and nobody is told\. The third mark within 30 days only the operator can clear\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> ClearDisputeAsync(System.Guid id, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserNodesController.ClearDisputeAsync(System.Guid,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserNodesController.ClearDisputeAsync(System.Guid,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeIdResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeidresult 'DiGi\.Node\.Classes\.NodeIdResult'); 400 for a body that is not JSON or without an id; 401 without a session; 403 for a session that is not fresh; 404 for a machine the caller does not own; 409 for a mark only the operator can clear; 503 when the service is off or the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserNodesController.DeleteAsync(System.Guid,System.Threading.CancellationToken)'></a>

## NodeUserNodesController\.DeleteAsync\(Guid, CancellationToken\) Method

Removes a machine of the caller \(04 §2\.3\): it is revoked, every grant on it ends, the queued and running jobs that name it are cancelled with reason `NodeDeleted`, and its next request gets 401\. Jobs with a wider target stay queued for other machines\. A repeat answers 200\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> DeleteAsync(System.Guid id, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserNodesController.DeleteAsync(System.Guid,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserNodesController.DeleteAsync(System.Guid,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeIdResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeidresult 'DiGi\.Node\.Classes\.NodeIdResult'); 400 without an id; 401 without a session; 403 for a session that is not fresh; 404 for a machine the caller does not own; 503 when the service is off or the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserNodesController.SetDefaultAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodeUserNodesController\.SetDefaultAsync\(Guid, JsonObject, CancellationToken\) Method

Makes a machine the default machine of the caller, or stops \(D58\): the default machine comes first when a job that names no machine is given out\. Setting one clears the account's previous default in the same transaction\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> SetDefaultAsync(System.Guid id, System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserNodesController.SetDefaultAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserNodesController.SetDefaultAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body, a [DiGi\.Node\.Classes\.NodeDefaultRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodedefaultrequest 'DiGi\.Node\.Classes\.NodeDefaultRequest') \(D1\)\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserNodesController.SetDefaultAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeIdResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeidresult 'DiGi\.Node\.Classes\.NodeIdResult'); 400 for an invalid body; 401 without a session; 404 for a machine the caller has no grant on; 503 when the service is off or the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserNodesController.UserAsync(System.Threading.CancellationToken)'></a>

## NodeUserNodesController\.UserAsync\(CancellationToken\) Method

Resolves the caller of a route of this controller from the user session, failing closed \(04 §6\)\.

```csharp
private System.Threading.Tasks.Task<DiGi.Node.Classes.NodeUserResult?> UserAsync(System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserNodesController.UserAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodeUserResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuserresult 'DiGi\.Node\.Classes\.NodeUserResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer, holding no account when there is no session for an existing account; null when the account or the validity of its session cannot be read, or there is no user extension to ask\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserNotificationsController'></a>

## NodeUserNotificationsController Class

The notification preferences of a signed\-in account \(`node/user/notifications/preferences`, 04 §6, 17 §6\): where each category of events also goes, besides the feed, which keeps everything\.

Both routes accept the user session alone. Security cannot be muted: its channels are always on, whatever is stored or sent.

```csharp
public class NodeUserNotificationsController : DiGi.WebAPI.Classes.WebAPIController
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.AspNetCore\.Mvc\.ControllerBase](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase 'Microsoft\.AspNetCore\.Mvc\.ControllerBase') → [DiGi\.WebAPI\.Classes\.WebAPIController](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.webapicontroller 'DiGi\.WebAPI\.Classes\.WebAPIController') → NodeUserNotificationsController
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeUserNotificationsController.NodeUserNotificationsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore)'></a>

## NodeUserNotificationsController\(NodeServiceState, NodePostgreSQLConverter, IUserDirectory, SecurityKeyManager, TokenRevocationStore, SessionValidityStore\) Constructor

Initializes a new instance of the [NodeUserNotificationsController](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeUserNotificationsController 'DiGi\.Node\.WebAPI\.Classes\.NodeUserNotificationsController') class\.

```csharp
public NodeUserNotificationsController(DiGi.Node.WebAPI.Classes.NodeServiceState nodeServiceState, DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.Interfaces.IUserDirectory? userDirectory=null, DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager=null, DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore=null, DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore=null);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserNotificationsController.NodeUserNotificationsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore).nodeServiceState'></a>

`nodeServiceState` [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState')

The settings of the running service\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserNotificationsController.NodeUserNotificationsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserNotificationsController.NodeUserNotificationsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore).userDirectory'></a>

`userDirectory` [DiGi\.Node\.Interfaces\.IUserDirectory](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.iuserdirectory 'DiGi\.Node\.Interfaces\.IUserDirectory')

The accounts of the platform; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserNotificationsController.NodeUserNotificationsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore).securityKeyManager'></a>

`securityKeyManager` [DiGi\.WebAPI\.Classes\.SecurityKeyManager](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.securitykeymanager 'DiGi\.WebAPI\.Classes\.SecurityKeyManager')

The keys the user sessions are signed with; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserNotificationsController.NodeUserNotificationsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore).tokenRevocationStore'></a>

`tokenRevocationStore` [DiGi\.WebAPI\.Classes\.TokenRevocationStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.tokenrevocationstore 'DiGi\.WebAPI\.Classes\.TokenRevocationStore')

The revoked user sessions; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserNotificationsController.NodeUserNotificationsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore).sessionValidityStore'></a>

`sessionValidityStore` [DiGi\.WebAPI\.Classes\.SessionValidityStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.sessionvaliditystore 'DiGi\.WebAPI\.Classes\.SessionValidityStore')

The time from which the sessions of an account are valid; null on a host without the user extension\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeUserNotificationsController.Answer(System.Collections.Generic.List_DiGi.Node.Classes.NodeNotificationPreference_,bool)'></a>

## NodeUserNotificationsController\.Answer\(List\<NodeNotificationPreference\>, bool\) Method

Answers the preferences as the contract can carry them for the account: a category or a channel this version has no name for stays in the database but is not sent, because the contract would show it as Undefined, and the Operator category is sent only to an account the settings name as an operator \(17 §6, D92\)\.

```csharp
private Microsoft.AspNetCore.Mvc.ContentResult Answer(System.Collections.Generic.List<DiGi.Node.Classes.NodeNotificationPreference> nodeNotificationPreferences, bool isOperator);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserNotificationsController.Answer(System.Collections.Generic.List_DiGi.Node.Classes.NodeNotificationPreference_,bool).nodeNotificationPreferences'></a>

`nodeNotificationPreferences` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeNotificationPreference](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodenotificationpreference 'DiGi\.Node\.Classes\.NodeNotificationPreference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

The preferences that count for the account\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserNotificationsController.Answer(System.Collections.Generic.List_DiGi.Node.Classes.NodeNotificationPreference_,bool).isOperator'></a>

`isOperator` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the account is one of the operators of `Node.json`\.

#### Returns
[Microsoft\.AspNetCore\.Mvc\.ContentResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.contentresult 'Microsoft\.AspNetCore\.Mvc\.ContentResult')  
The answer, 200 with a [DiGi\.Node\.Classes\.NodeNotificationPreferenceSet](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodenotificationpreferenceset 'DiGi\.Node\.Classes\.NodeNotificationPreferenceSet')\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserNotificationsController.GetAsync(System.Threading.CancellationToken)'></a>

## NodeUserNotificationsController\.GetAsync\(CancellationToken\) Method

Gives where each category of events goes: the stored choices over the defaults of 17 §6, with the channels that cannot be muted on\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserNotificationsController.GetAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeNotificationPreferenceSet](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodenotificationpreferenceset 'DiGi\.Node\.Classes\.NodeNotificationPreferenceSet'), one preference per category, the Operator one only for an account in `OperatorUserIds` \(17 §6, D92\); 401 without a session; 503 when the service is off or the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserNotificationsController.IsOperator(DiGi.Node.Classes.NodeUser)'></a>

## NodeUserNotificationsController\.IsOperator\(NodeUser\) Method

Tells whether the account is one the settings name as an operator \(17 §6, D92\): only those are shown the Operator category\.

```csharp
private bool IsOperator(DiGi.Node.Classes.NodeUser nodeUser);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserNotificationsController.IsOperator(DiGi.Node.Classes.NodeUser).nodeUser'></a>

`nodeUser` [DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')

The account that asked\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when `OperatorUserIds` of `Node.json` holds its id; a file without the list names nobody\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserNotificationsController.PostAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodeUserNotificationsController\.PostAsync\(JsonObject, CancellationToken\) Method

Stores where the categories given go; the categories not given keep what they had \(04 §6\)\.

Security keeps its channels whatever is sent; a channel stored earlier that this version has no name for stays (D63).

The Operator category is stored for any account but answered only to an account in `OperatorUserIds` (17 §6, D92).

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> PostAsync(System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserNotificationsController.PostAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

A [DiGi\.Node\.Classes\.NodeNotificationPreferenceSet](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodenotificationpreferenceset 'DiGi\.Node\.Classes\.NodeNotificationPreferenceSet'), at most 32 categories of at most 16 channels each; a channel is its number\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserNotificationsController.PostAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with the [DiGi\.Node\.Classes\.NodeNotificationPreferenceSet](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodenotificationpreferenceset 'DiGi\.Node\.Classes\.NodeNotificationPreferenceSet') after the change, the Operator one only for an account in `OperatorUserIds` \(17 §6, D92\); 400 without a JSON content type, for a body that does not match, for an unknown category or channel, a category given twice or too many; 401 without a session; 503 when the service is off or the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserNotificationsController.UserAsync(System.Threading.CancellationToken)'></a>

## NodeUserNotificationsController\.UserAsync\(CancellationToken\) Method

Resolves the caller from the user session alone, failing closed \(04 §6\)\.

```csharp
private System.Threading.Tasks.Task<DiGi.Node.Classes.NodeUserResult?> UserAsync(System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserNotificationsController.UserAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodeUserResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuserresult 'DiGi\.Node\.Classes\.NodeUserResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer, holding no account when there is no session for an existing account; null when the account or the validity of its session cannot be read, or there is no user extension to ask\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserPackagesController'></a>

## NodeUserPackagesController Class

The read routes about the scripts a signed\-in account can run \(`node/user/packages`, 04 §6\): the list with parameter schema and requirements, and for one script every machine that could run it\.

Both accept a session or a personal access token of the scope `node.read` (04 §6.1).

```csharp
public class NodeUserPackagesController : DiGi.WebAPI.Classes.WebAPIController
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.AspNetCore\.Mvc\.ControllerBase](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase 'Microsoft\.AspNetCore\.Mvc\.ControllerBase') → [DiGi\.WebAPI\.Classes\.WebAPIController](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.webapicontroller 'DiGi\.WebAPI\.Classes\.WebAPIController') → NodeUserPackagesController
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeUserPackagesController.NodeUserPackagesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator)'></a>

## NodeUserPackagesController\(NodeServiceState, NodePostgreSQLConverter, NodeSettingCache, NodeHeartbeatSignal, TimeProvider, IUserDirectory, SecurityKeyManager, TokenRevocationStore, SessionValidityStore, IAccessTokenValidator\) Constructor

Initializes a new instance of the [NodeUserPackagesController](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeUserPackagesController 'DiGi\.Node\.WebAPI\.Classes\.NodeUserPackagesController') class\.

```csharp
public NodeUserPackagesController(DiGi.Node.WebAPI.Classes.NodeServiceState nodeServiceState, DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodeSettingCache nodeSettingCache, DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal nodeHeartbeatSignal, System.TimeProvider timeProvider, DiGi.Node.Interfaces.IUserDirectory? userDirectory=null, DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager=null, DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore=null, DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore=null, DiGi.WebAPI.Interfaces.IAccessTokenValidator? accessTokenValidator=null);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserPackagesController.NodeUserPackagesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).nodeServiceState'></a>

`nodeServiceState` [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState')

The settings of the running service\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserPackagesController.NodeUserPackagesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserPackagesController.NodeUserPackagesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).nodeSettingCache'></a>

`nodeSettingCache` [NodeSettingCache](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeSettingCache 'DiGi\.Node\.WebAPI\.Classes\.NodeSettingCache')

The settings for everybody, kept in memory\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserPackagesController.NodeUserPackagesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).nodeHeartbeatSignal'></a>

`nodeHeartbeatSignal` [NodeHeartbeatSignal](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal 'DiGi\.Node\.WebAPI\.Classes\.NodeHeartbeatSignal')

The held heartbeats, which count as hearing from a machine\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserPackagesController.NodeUserPackagesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock of the service\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserPackagesController.NodeUserPackagesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).userDirectory'></a>

`userDirectory` [DiGi\.Node\.Interfaces\.IUserDirectory](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.iuserdirectory 'DiGi\.Node\.Interfaces\.IUserDirectory')

The accounts of the platform; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserPackagesController.NodeUserPackagesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).securityKeyManager'></a>

`securityKeyManager` [DiGi\.WebAPI\.Classes\.SecurityKeyManager](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.securitykeymanager 'DiGi\.WebAPI\.Classes\.SecurityKeyManager')

The keys the user sessions are signed with; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserPackagesController.NodeUserPackagesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).tokenRevocationStore'></a>

`tokenRevocationStore` [DiGi\.WebAPI\.Classes\.TokenRevocationStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.tokenrevocationstore 'DiGi\.WebAPI\.Classes\.TokenRevocationStore')

The revoked user sessions; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserPackagesController.NodeUserPackagesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).sessionValidityStore'></a>

`sessionValidityStore` [DiGi\.WebAPI\.Classes\.SessionValidityStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.sessionvaliditystore 'DiGi\.WebAPI\.Classes\.SessionValidityStore')

The time from which the sessions of an account are valid; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserPackagesController.NodeUserPackagesController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).accessTokenValidator'></a>

`accessTokenValidator` [DiGi\.WebAPI\.Interfaces\.IAccessTokenValidator](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.interfaces.iaccesstokenvalidator 'DiGi\.WebAPI\.Interfaces\.IAccessTokenValidator')

The personal access tokens; null on a host without the user extension\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeUserPackagesController.GetAsync(System.Threading.CancellationToken)'></a>

## NodeUserPackagesController\.GetAsync\(CancellationToken\) Method

Lists the scripts the caller can run: the system ones and the caller's own, without disabled versions, each with its manifest \(parameter schema, capabilities, requirements\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserPackagesController.GetAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodePackagesResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepackagesresult 'DiGi\.Node\.Classes\.NodePackagesResult'); 401 without a session or a `node.read` token; 503 when the service is off or the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserPackagesController.GetFitAsync(System.Guid,System.Threading.CancellationToken)'></a>

## NodeUserPackagesController\.GetFitAsync\(Guid, CancellationToken\) Method

For one script, every machine the caller can use with a fit verdict and its reasons, in the server's ranking \(10 §4\.1\): a machine that does not fit comes last\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetFitAsync(System.Guid id, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserPackagesController.GetFitAsync(System.Guid,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The script\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserPackagesController.GetFitAsync(System.Guid,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeMachineFitsResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodemachinefitsresult 'DiGi\.Node\.Classes\.NodeMachineFitsResult'); 401 without a session or a `node.read` token; 404 for a script the caller cannot run; 503 when the service is off or the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserPackagesController.UserAsync(System.Threading.CancellationToken)'></a>

## NodeUserPackagesController\.UserAsync\(CancellationToken\) Method

Resolves the caller from a session or a token of the scope `node.read`, failing closed \(04 §6\.1\)\.

```csharp
private System.Threading.Tasks.Task<DiGi.Node.Classes.NodeUserResult?> UserAsync(System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserPackagesController.UserAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodeUserResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuserresult 'DiGi\.Node\.Classes\.NodeUserResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer, holding no account when there is no such credential; null when the account or the validity of its session cannot be read, or there is no user extension to ask\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserPairingsController'></a>

## NodeUserPairingsController Class

The approval page of a pairing \(`node/user/pairings`, 04 §2\): the signed\-in user looks a code up and approves it, which creates the machine\.

Session only - a personal access token is refused - and the approval needs a session its user signed in to with a password within the last hour (a fresh session, D53). The relay posts it as JSON, so it inherits the JSON-only CSRF defence.

```csharp
public class NodeUserPairingsController : DiGi.WebAPI.Classes.WebAPIController
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.AspNetCore\.Mvc\.ControllerBase](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase 'Microsoft\.AspNetCore\.Mvc\.ControllerBase') → [DiGi\.WebAPI\.Classes\.WebAPIController](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.webapicontroller 'DiGi\.WebAPI\.Classes\.WebAPIController') → NodeUserPairingsController
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeUserPairingsController.NodeUserPairingsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodePairingLimiter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,System.TimeProvider)'></a>

## NodeUserPairingsController\(NodeServiceState, NodePostgreSQLConverter, NodePairingLimiter, NodeHeartbeatSignal, IUserDirectory, SecurityKeyManager, TokenRevocationStore, SessionValidityStore, TimeProvider\) Constructor

Initializes a new instance of the [NodeUserPairingsController](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeUserPairingsController 'DiGi\.Node\.WebAPI\.Classes\.NodeUserPairingsController') class\.

```csharp
public NodeUserPairingsController(DiGi.Node.WebAPI.Classes.NodeServiceState nodeServiceState, DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodePairingLimiter nodePairingLimiter, DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal nodeHeartbeatSignal, DiGi.Node.Interfaces.IUserDirectory? userDirectory=null, DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager=null, DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore=null, DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore=null, System.TimeProvider? timeProvider=null);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserPairingsController.NodeUserPairingsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodePairingLimiter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,System.TimeProvider).nodeServiceState'></a>

`nodeServiceState` [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState')

The settings of the running service\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserPairingsController.NodeUserPairingsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodePairingLimiter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,System.TimeProvider).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserPairingsController.NodeUserPairingsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodePairingLimiter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,System.TimeProvider).nodePairingLimiter'></a>

`nodePairingLimiter` [NodePairingLimiter](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodePairingLimiter 'DiGi\.Node\.WebAPI\.Classes\.NodePairingLimiter')

The counters of the pairing limits\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserPairingsController.NodeUserPairingsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodePairingLimiter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,System.TimeProvider).nodeHeartbeatSignal'></a>

`nodeHeartbeatSignal` [NodeHeartbeatSignal](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal 'DiGi\.Node\.WebAPI\.Classes\.NodeHeartbeatSignal')

The signal that wakes a held heartbeat\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserPairingsController.NodeUserPairingsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodePairingLimiter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,System.TimeProvider).userDirectory'></a>

`userDirectory` [DiGi\.Node\.Interfaces\.IUserDirectory](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.iuserdirectory 'DiGi\.Node\.Interfaces\.IUserDirectory')

The accounts of the platform; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserPairingsController.NodeUserPairingsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodePairingLimiter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,System.TimeProvider).securityKeyManager'></a>

`securityKeyManager` [DiGi\.WebAPI\.Classes\.SecurityKeyManager](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.securitykeymanager 'DiGi\.WebAPI\.Classes\.SecurityKeyManager')

The keys the user sessions are signed with; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserPairingsController.NodeUserPairingsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodePairingLimiter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,System.TimeProvider).tokenRevocationStore'></a>

`tokenRevocationStore` [DiGi\.WebAPI\.Classes\.TokenRevocationStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.tokenrevocationstore 'DiGi\.WebAPI\.Classes\.TokenRevocationStore')

The revoked user sessions; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserPairingsController.NodeUserPairingsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodePairingLimiter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,System.TimeProvider).sessionValidityStore'></a>

`sessionValidityStore` [DiGi\.WebAPI\.Classes\.SessionValidityStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.sessionvaliditystore 'DiGi\.WebAPI\.Classes\.SessionValidityStore')

The time from which the sessions of an account are valid; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserPairingsController.NodeUserPairingsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodePairingLimiter,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,System.TimeProvider).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeUserPairingsController.ApproveAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodeUserPairingsController\.ApproveAsync\(JsonObject, CancellationToken\) Method

Approves a pairing for the signed\-in account and creates the machine \(04 §2\), optionally taking the place of one of the account's machines \(D118\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> ApproveAsync(System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserPairingsController.ApproveAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body, a [DiGi\.Node\.Classes\.NodePairingApproveRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepairingapproverequest 'DiGi\.Node\.Classes\.NodePairingApproveRequest') \(D1\)\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserPairingsController.ApproveAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeIdResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeidresult 'DiGi\.Node\.Classes\.NodeIdResult'); 400 for an invalid body; 401 without a session; 403 for a session that is not fresh; 404 for an unknown code or a machine of another account; 409 at the machine limit or with a key that is taken; 429 in a lockout; 503 when the service is off or the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserPairingsController.ApproveReservedAsync(DiGi.Node.Classes.NodeUser,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodeUserPairingsController\.ApproveReservedAsync\(NodeUser, JsonObject, CancellationToken\) Method

The approval itself, run while one attempt of the account is taken\.

```csharp
private System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> ApproveReservedAsync(DiGi.Node.Classes.NodeUser nodeUser, System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserPairingsController.ApproveReservedAsync(DiGi.Node.Classes.NodeUser,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).nodeUser'></a>

`nodeUser` [DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')

The account that approves\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserPairingsController.ApproveReservedAsync(DiGi.Node.Classes.NodeUser,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body of the request\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserPairingsController.ApproveReservedAsync(DiGi.Node.Classes.NodeUser,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer of [ApproveAsync\(JsonObject, CancellationToken\)](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeUserPairingsController.ApproveAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken) 'DiGi\.Node\.WebAPI\.Classes\.NodeUserPairingsController\.ApproveAsync\(System\.Text\.Json\.Nodes\.JsonObject, System\.Threading\.CancellationToken\)')\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserPairingsController.LookupAsync(string,System.Threading.CancellationToken)'></a>

## NodeUserPairingsController\.LookupAsync\(string, CancellationToken\) Method

Shows the waiting pairing behind a user code: the machine name, the operating system and the country of the requesting address, so the user can answer "Is this your machine?" \(04 §2\.1 rule 2\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> LookupAsync(string? userCode, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserPairingsController.LookupAsync(string,System.Threading.CancellationToken).userCode'></a>

`userCode` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The code shown in the tray, with or without its display hyphen\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserPairingsController.LookupAsync(string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodePairingLookupResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepairinglookupresult 'DiGi\.Node\.Classes\.NodePairingLookupResult'); 400 without a code; 401 without a session; 404 for an unknown, expired or already used code; 503 when the service is off or the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserPairingsController.RefuseApprovalAsync(DiGi.Node.Classes.NodeUser,string,System.Threading.CancellationToken)'></a>

## NodeUserPairingsController\.RefuseApprovalAsync\(NodeUser, string, CancellationToken\) Method

Answers a failed approval: the code and the account are counted, and a lockout reached now raises its Security event before the 429 \(04 §8\)\.

```csharp
private System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> RefuseApprovalAsync(DiGi.Node.Classes.NodeUser nodeUser, string codeKey, System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserPairingsController.RefuseApprovalAsync(DiGi.Node.Classes.NodeUser,string,System.Threading.CancellationToken).nodeUser'></a>

`nodeUser` [DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')

The account that tried to approve\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserPairingsController.RefuseApprovalAsync(DiGi.Node.Classes.NodeUser,string,System.Threading.CancellationToken).codeKey'></a>

`codeKey` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The pairing code as typed, normalized\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserPairingsController.RefuseApprovalAsync(DiGi.Node.Classes.NodeUser,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
404 while the account may still approve, 429 from the failure that locked it out\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserPairingsController.UserAsync(System.Threading.CancellationToken)'></a>

## NodeUserPairingsController\.UserAsync\(CancellationToken\) Method

Resolves the caller of a route of this controller from the user session, failing closed \(04 §6\)\.

```csharp
private System.Threading.Tasks.Task<DiGi.Node.Classes.NodeUserResult?> UserAsync(System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserPairingsController.UserAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodeUserResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuserresult 'DiGi\.Node\.Classes\.NodeUserResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer, holding no account when there is no session for an existing account; null when the account or the validity of its session cannot be read, or there is no user extension to ask\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserResultsController'></a>

## NodeUserResultsController Class

What a signed\-in user can ask about stored results \(`node/user/results`, 25 §9\.2\)\.

```csharp
public class NodeUserResultsController : DiGi.WebAPI.Classes.WebAPIController
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.AspNetCore\.Mvc\.ControllerBase](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase 'Microsoft\.AspNetCore\.Mvc\.ControllerBase') → [DiGi\.WebAPI\.Classes\.WebAPIController](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.webapicontroller 'DiGi\.WebAPI\.Classes\.WebAPIController') → NodeUserResultsController
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeUserResultsController.NodeUserResultsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeResultOverviewCache,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter)'></a>

## NodeUserResultsController\(NodeServiceState, NodePostgreSQLConverter, NodeAdminConfiguration, NodeServerStepQueue, NodeResultOverviewCache, IUserDirectory, SecurityKeyManager, TokenRevocationStore, SessionValidityStore, Building2DPostgreSQLConverter, BuildingModelPostgreSQLConverter, BuildingSolarRadiationPostgreSQLConverter, EPWFilePostgreSQLConverter\) Constructor

Initializes a new instance of the [NodeUserResultsController](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeUserResultsController 'DiGi\.Node\.WebAPI\.Classes\.NodeUserResultsController') class\.

```csharp
public NodeUserResultsController(DiGi.Node.WebAPI.Classes.NodeServiceState nodeServiceState, DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodeAdminConfiguration nodeAdminConfiguration, DiGi.Node.WebAPI.Classes.NodeServerStepQueue nodeServerStepQueue, DiGi.Node.WebAPI.Classes.NodeResultOverviewCache nodeResultOverviewCache, DiGi.Node.Interfaces.IUserDirectory? userDirectory=null, DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager=null, DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore=null, DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore=null, DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter? building2DPostgreSQLConverter=null, DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter? buildingModelPostgreSQLConverter=null, DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter? buildingSolarRadiationPostgreSQLConverter=null, DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter? ePWFilePostgreSQLConverter=null);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserResultsController.NodeUserResultsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeResultOverviewCache,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter).nodeServiceState'></a>

`nodeServiceState` [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState')

The settings of the running service\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserResultsController.NodeUserResultsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeResultOverviewCache,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserResultsController.NodeUserResultsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeResultOverviewCache,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter).nodeAdminConfiguration'></a>

`nodeAdminConfiguration` [NodeAdminConfiguration](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeAdminConfiguration 'DiGi\.Node\.WebAPI\.Classes\.NodeAdminConfiguration')

The release keys the workflow files are checked with\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserResultsController.NodeUserResultsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeResultOverviewCache,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter).nodeServerStepQueue'></a>

`nodeServerStepQueue` [NodeServerStepQueue](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServerStepQueue 'DiGi\.Node\.WebAPI\.Classes\.NodeServerStepQueue')

The queue of the server steps\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserResultsController.NodeUserResultsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeResultOverviewCache,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter).nodeResultOverviewCache'></a>

`nodeResultOverviewCache` [NodeResultOverviewCache](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeResultOverviewCache 'DiGi\.Node\.WebAPI\.Classes\.NodeResultOverviewCache')

The comparisons made before\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserResultsController.NodeUserResultsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeResultOverviewCache,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter).userDirectory'></a>

`userDirectory` [DiGi\.Node\.Interfaces\.IUserDirectory](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.iuserdirectory 'DiGi\.Node\.Interfaces\.IUserDirectory')

The accounts, or null when the host has none\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserResultsController.NodeUserResultsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeResultOverviewCache,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter).securityKeyManager'></a>

`securityKeyManager` [DiGi\.WebAPI\.Classes\.SecurityKeyManager](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.securitykeymanager 'DiGi\.WebAPI\.Classes\.SecurityKeyManager')

The keys of the sessions\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserResultsController.NodeUserResultsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeResultOverviewCache,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter).tokenRevocationStore'></a>

`tokenRevocationStore` [DiGi\.WebAPI\.Classes\.TokenRevocationStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.tokenrevocationstore 'DiGi\.WebAPI\.Classes\.TokenRevocationStore')

The sessions that were signed out\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserResultsController.NodeUserResultsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeResultOverviewCache,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter).sessionValidityStore'></a>

`sessionValidityStore` [DiGi\.WebAPI\.Classes\.SessionValidityStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.sessionvaliditystore 'DiGi\.WebAPI\.Classes\.SessionValidityStore')

The accounts whose sessions ended\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserResultsController.NodeUserResultsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeResultOverviewCache,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter).building2DPostgreSQLConverter'></a>

`building2DPostgreSQLConverter` [DiGi\.GIS\.PostgreSQL\.Classes\.Building2DPostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.postgresql.classes.building2dpostgresqlconverter 'DiGi\.GIS\.PostgreSQL\.Classes\.Building2DPostgreSQLConverter')

The buildings, or null when the server has no GIS data\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserResultsController.NodeUserResultsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeResultOverviewCache,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter).buildingModelPostgreSQLConverter'></a>

`buildingModelPostgreSQLConverter` [DiGi\.GIS\.PostgreSQL\.Classes\.BuildingModelPostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.postgresql.classes.buildingmodelpostgresqlconverter 'DiGi\.GIS\.PostgreSQL\.Classes\.BuildingModelPostgreSQLConverter')

The building models, or null when the server has no GIS data\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserResultsController.NodeUserResultsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeResultOverviewCache,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter).buildingSolarRadiationPostgreSQLConverter'></a>

`buildingSolarRadiationPostgreSQLConverter` [DiGi\.GIS\.PostgreSQL\.Classes\.BuildingSolarRadiationPostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.postgresql.classes.buildingsolarradiationpostgresqlconverter 'DiGi\.GIS\.PostgreSQL\.Classes\.BuildingSolarRadiationPostgreSQLConverter')

The stored results, or null when the server has no GIS data\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserResultsController.NodeUserResultsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeResultOverviewCache,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.GIS.PostgreSQL.Classes.Building2DPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingModelPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.BuildingSolarRadiationPostgreSQLConverter,DiGi.GIS.PostgreSQL.Classes.EPWFilePostgreSQLConverter).ePWFilePostgreSQLConverter'></a>

`ePWFilePostgreSQLConverter` [DiGi\.GIS\.PostgreSQL\.Classes\.EPWFilePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.postgresql.classes.epwfilepostgresqlconverter 'DiGi\.GIS\.PostgreSQL\.Classes\.EPWFilePostgreSQLConverter')

The weather files, or null when the server has no GIS data\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeUserResultsController.GetOverviewAsync(string,System.Nullable_int_,string,string,System.Threading.CancellationToken)'></a>

## NodeUserResultsController\.GetOverviewAsync\(string, Nullable\<int\>, string, string, CancellationToken\) Method

Gets how the stored results of one county part compare with what a workflow would calculate them from today \(25 §4\.3\)\.

The comparison is a server step: it waits in the queue of the server steps and is kept for an hour. Until it is made the answer is 202, and the same request asks again.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetOverviewAsync(string? workflow=null, System.Nullable<int> countyId=null, string? parameters=null, string? version=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserResultsController.GetOverviewAsync(string,System.Nullable_int_,string,string,System.Threading.CancellationToken).workflow'></a>

`workflow` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the workflow\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserResultsController.GetOverviewAsync(string,System.Nullable_int_,string,string,System.Threading.CancellationToken).countyId'></a>

`countyId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The id of the county part, never its code\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserResultsController.GetOverviewAsync(string,System.Nullable_int_,string,string,System.Threading.CancellationToken).parameters'></a>

`parameters` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The parameters of a run as JSON, without `countyIds`; empty for the defaults\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserResultsController.GetOverviewAsync(string,System.Nullable_int_,string,string,System.Threading.CancellationToken).version'></a>

`version` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version of the workflow; empty for the newest\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserResultsController.GetOverviewAsync(string,System.Nullable_int_,string,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a `NodeResultOverview`; 202 while the step waits; 400 for parameters the workflow does not take; 401 without a session; 404 for a workflow that does not exist or writes no such results; 429 when too many steps of the account wait; 503 when the service is off or cannot read its data\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserSettingsController'></a>

## NodeUserSettingsController Class

The settings routes of a signed\-in account \(`node/user/settings`, 24 §6\): the values that count for it with their ranges and its use of the limits, and the change of its own values\.

Session only: a personal access token is refused, and so is a request with `X-DiGi-Subject: Assistant`, with 403 `NotForModels`, because a model could otherwise loosen its own limits (24 §6). The change needs a session its user signed in to with a password within the last hour (a fresh session).

```csharp
public class NodeUserSettingsController : DiGi.WebAPI.Classes.WebAPIController
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.AspNetCore\.Mvc\.ControllerBase](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase 'Microsoft\.AspNetCore\.Mvc\.ControllerBase') → [DiGi\.WebAPI\.Classes\.WebAPIController](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.webapicontroller 'DiGi\.WebAPI\.Classes\.WebAPIController') → NodeUserSettingsController
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeUserSettingsController.NodeUserSettingsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore)'></a>

## NodeUserSettingsController\(NodeServiceState, NodePostgreSQLConverter, NodeSettingCache, IUserDirectory, SecurityKeyManager, TokenRevocationStore, SessionValidityStore\) Constructor

Initializes a new instance of the [NodeUserSettingsController](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeUserSettingsController 'DiGi\.Node\.WebAPI\.Classes\.NodeUserSettingsController') class\.

```csharp
public NodeUserSettingsController(DiGi.Node.WebAPI.Classes.NodeServiceState nodeServiceState, DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodeSettingCache nodeSettingCache, DiGi.Node.Interfaces.IUserDirectory? userDirectory=null, DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager=null, DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore=null, DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore=null);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserSettingsController.NodeUserSettingsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore).nodeServiceState'></a>

`nodeServiceState` [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState')

The settings of the running service\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserSettingsController.NodeUserSettingsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserSettingsController.NodeUserSettingsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore).nodeSettingCache'></a>

`nodeSettingCache` [NodeSettingCache](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeSettingCache 'DiGi\.Node\.WebAPI\.Classes\.NodeSettingCache')

The settings for everybody, kept in memory\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserSettingsController.NodeUserSettingsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore).userDirectory'></a>

`userDirectory` [DiGi\.Node\.Interfaces\.IUserDirectory](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.iuserdirectory 'DiGi\.Node\.Interfaces\.IUserDirectory')

The accounts of the platform; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserSettingsController.NodeUserSettingsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore).securityKeyManager'></a>

`securityKeyManager` [DiGi\.WebAPI\.Classes\.SecurityKeyManager](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.securitykeymanager 'DiGi\.WebAPI\.Classes\.SecurityKeyManager')

The keys the user sessions are signed with; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserSettingsController.NodeUserSettingsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore).tokenRevocationStore'></a>

`tokenRevocationStore` [DiGi\.WebAPI\.Classes\.TokenRevocationStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.tokenrevocationstore 'DiGi\.WebAPI\.Classes\.TokenRevocationStore')

The revoked user sessions; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserSettingsController.NodeUserSettingsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeSettingCache,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore).sessionValidityStore'></a>

`sessionValidityStore` [DiGi\.WebAPI\.Classes\.SessionValidityStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.sessionvaliditystore 'DiGi\.WebAPI\.Classes\.SessionValidityStore')

The time from which the sessions of an account are valid; null on a host without the user extension\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeUserSettingsController.GetAsync(System.Threading.CancellationToken)'></a>

## NodeUserSettingsController\.GetAsync\(CancellationToken\) Method

Gives the settings as they count for the caller with the range of each, the value of each level and the use of the limits that are counted \(24 §3, §6\)\. It names no other account\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserSettingsController.GetAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeSettingsResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodesettingsresult 'DiGi\.Node\.Classes\.NodeSettingsResult'); 400 for an unknown subject header; 401 without a session, also with a personal access token; 403 `NotForModels` for the assistant; 503 when the service is off or the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserSettingsController.PostAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodeUserSettingsController\.PostAsync\(JsonObject, CancellationToken\) Method

Sets one of the caller's own values, or resets it with `Value: null` \(24 §6\)\. A user can only make a limit stricter than the one allowed for the account; a free choice has a range and nothing above it\. A shorter retention starts after seven days \(24 §7\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> PostAsync(System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserSettingsController.PostAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body, a [DiGi\.Node\.Classes\.NodeUserSettingRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeusersettingrequest 'DiGi\.Node\.Classes\.NodeUserSettingRequest'); its `Value` must be there, and `null` resets\. A body that names another account is refused\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserSettingsController.PostAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with the [DiGi\.Node\.Classes\.NodeSettingResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodesettingresult 'DiGi\.Node\.Classes\.NodeSettingResult') as it counts now for the caller; 400 for an invalid body or a value outside the range \(naming it\); 401 without a session, also with a personal access token; 403 for the assistant \(`NotForModels`\), a session that is not fresh, a key the user may not set, another account's value or a looser limit; 404 for an unknown setting; 409 for values that would disagree \(naming both\); 503 when the service is off or the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserSettingsController.SubjectError()'></a>

## NodeUserSettingsController\.SubjectError\(\) Method

Checks the subject header: these routes are closed to models \(24 §6\), so the assistant is refused, and a value this service does not know is not guessed\.

```csharp
private DiGi.Node.WebAPI.Classes.NodeErrorContentResult? SubjectError();
```

#### Returns
[NodeErrorContentResult](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeErrorContentResult 'DiGi\.Node\.WebAPI\.Classes\.NodeErrorContentResult')  
The refusal, or null for a request without the header\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserSettingsController.UserAsync(System.Threading.CancellationToken)'></a>

## NodeUserSettingsController\.UserAsync\(CancellationToken\) Method

Resolves the caller of a route of this controller from the user session, failing closed \(04 §6\)\. A personal access token is not a session and finds no account\.

```csharp
private System.Threading.Tasks.Task<DiGi.Node.Classes.NodeUserResult?> UserAsync(System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserSettingsController.UserAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodeUserResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuserresult 'DiGi\.Node\.Classes\.NodeUserResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer, holding no account when there is no session for an existing account; null when the account or the validity of its session cannot be read, or there is no user extension to ask\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserSetupsController'></a>

## NodeUserSetupsController Class

The saved setups of an account \(`node/user/setups`, 25 §6\): a script or a workflow with its parameters and its machine choice under a name\.

Reading accepts a session or a personal access token (04 §6.1). Creating, changing and deleting need the user's own session: a changed setup would make their next click start something else. A setup is started through the normal run routes.

```csharp
public class NodeUserSetupsController : DiGi.WebAPI.Classes.WebAPIController
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.AspNetCore\.Mvc\.ControllerBase](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase 'Microsoft\.AspNetCore\.Mvc\.ControllerBase') → [DiGi\.WebAPI\.Classes\.WebAPIController](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.webapicontroller 'DiGi\.WebAPI\.Classes\.WebAPIController') → NodeUserSetupsController
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeUserSetupsController.NodeUserSetupsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator)'></a>

## NodeUserSetupsController\(NodeServiceState, NodePostgreSQLConverter, NodeAdminConfiguration, NodeServerStepQueue, IUserDirectory, SecurityKeyManager, TokenRevocationStore, SessionValidityStore, IAccessTokenValidator\) Constructor

Initializes a new instance of the [NodeUserSetupsController](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeUserSetupsController 'DiGi\.Node\.WebAPI\.Classes\.NodeUserSetupsController') class\.

```csharp
public NodeUserSetupsController(DiGi.Node.WebAPI.Classes.NodeServiceState nodeServiceState, DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodeAdminConfiguration nodeAdminConfiguration, DiGi.Node.WebAPI.Classes.NodeServerStepQueue nodeServerStepQueue, DiGi.Node.Interfaces.IUserDirectory? userDirectory=null, DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager=null, DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore=null, DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore=null, DiGi.WebAPI.Interfaces.IAccessTokenValidator? accessTokenValidator=null);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserSetupsController.NodeUserSetupsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).nodeServiceState'></a>

`nodeServiceState` [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState')

The settings of the running service\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserSetupsController.NodeUserSetupsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserSetupsController.NodeUserSetupsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).nodeAdminConfiguration'></a>

`nodeAdminConfiguration` [NodeAdminConfiguration](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeAdminConfiguration 'DiGi\.Node\.WebAPI\.Classes\.NodeAdminConfiguration')

The keys of the system definitions\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserSetupsController.NodeUserSetupsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).nodeServerStepQueue'></a>

`nodeServerStepQueue` [NodeServerStepQueue](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServerStepQueue 'DiGi\.Node\.WebAPI\.Classes\.NodeServerStepQueue')

The steps the server itself runs\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserSetupsController.NodeUserSetupsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).userDirectory'></a>

`userDirectory` [DiGi\.Node\.Interfaces\.IUserDirectory](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.iuserdirectory 'DiGi\.Node\.Interfaces\.IUserDirectory')

The accounts of the platform; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserSetupsController.NodeUserSetupsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).securityKeyManager'></a>

`securityKeyManager` [DiGi\.WebAPI\.Classes\.SecurityKeyManager](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.securitykeymanager 'DiGi\.WebAPI\.Classes\.SecurityKeyManager')

The keys the user sessions are signed with; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserSetupsController.NodeUserSetupsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).tokenRevocationStore'></a>

`tokenRevocationStore` [DiGi\.WebAPI\.Classes\.TokenRevocationStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.tokenrevocationstore 'DiGi\.WebAPI\.Classes\.TokenRevocationStore')

The revoked user sessions; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserSetupsController.NodeUserSetupsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).sessionValidityStore'></a>

`sessionValidityStore` [DiGi\.WebAPI\.Classes\.SessionValidityStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.sessionvaliditystore 'DiGi\.WebAPI\.Classes\.SessionValidityStore')

The time from which the sessions of an account are valid; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserSetupsController.NodeUserSetupsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).accessTokenValidator'></a>

`accessTokenValidator` [DiGi\.WebAPI\.Interfaces\.IAccessTokenValidator](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.interfaces.iaccesstokenvalidator 'DiGi\.WebAPI\.Interfaces\.IAccessTokenValidator')

The personal access tokens; null on a host without the user extension\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeUserSetupsController.ContentAsync(DiGi.Node.Classes.NodeUser,DiGi.Node.Classes.NodeRunSetupRequest,System.Threading.CancellationToken)'></a>

## NodeUserSetupsController\.ContentAsync\(NodeUser, NodeRunSetupRequest, CancellationToken\) Method

What the request says a setup runs, checked as a run of it would be\. The id and the name of the answer are not set\.

```csharp
private System.Threading.Tasks.Task<(DiGi.Node.Classes.NodeRunSetup? NodeRunSetup,Microsoft.AspNetCore.Mvc.IActionResult? Refusal)> ContentAsync(DiGi.Node.Classes.NodeUser nodeUser, DiGi.Node.Classes.NodeRunSetupRequest nodeRunSetupRequest, System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserSetupsController.ContentAsync(DiGi.Node.Classes.NodeUser,DiGi.Node.Classes.NodeRunSetupRequest,System.Threading.CancellationToken).nodeUser'></a>

`nodeUser` [DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')

<a name='DiGi.Node.WebAPI.Classes.NodeUserSetupsController.ContentAsync(DiGi.Node.Classes.NodeUser,DiGi.Node.Classes.NodeRunSetupRequest,System.Threading.CancellationToken).nodeRunSetupRequest'></a>

`nodeRunSetupRequest` [DiGi\.Node\.Classes\.NodeRunSetupRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.noderunsetuprequest 'DiGi\.Node\.Classes\.NodeRunSetupRequest')

<a name='DiGi.Node.WebAPI.Classes.NodeUserSetupsController.ContentAsync(DiGi.Node.Classes.NodeUser,DiGi.Node.Classes.NodeRunSetupRequest,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[DiGi\.Node\.Classes\.NodeRunSetup](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.noderunsetup 'DiGi\.Node\.Classes\.NodeRunSetup')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')

<a name='DiGi.Node.WebAPI.Classes.NodeUserSetupsController.DeleteAsync(System.Nullable_System.Guid_,System.Threading.CancellationToken)'></a>

## NodeUserSetupsController\.DeleteAsync\(Nullable\<Guid\>, CancellationToken\) Method

Deletes a setup of the caller\. Runs started from it stay\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> DeleteAsync(System.Nullable<System.Guid> id=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserSetupsController.DeleteAsync(System.Nullable_System.Guid_,System.Threading.CancellationToken).id'></a>

`id` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The setup\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserSetupsController.DeleteAsync(System.Nullable_System.Guid_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200; 400 without an id; 401 without the user's session; 403 for an AI model; 404 for a setup that is not the caller's; 503 when the service is off or the data cannot be written\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserSetupsController.GetAsync(System.Threading.CancellationToken)'></a>

## NodeUserSetupsController\.GetAsync\(CancellationToken\) Method

Lists the saved setups of the caller, each with the version a run would take, what differs from the last time and the last run\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserSetupsController.GetAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeRunSetupsResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.noderunsetupsresult 'DiGi\.Node\.Classes\.NodeRunSetupsResult') ordered by name; 401 without a session or a token; 403 for an AI model the account does not let see; 503 when the service is off or the data cannot be read\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserSetupsController.OwnerAsync(System.Threading.CancellationToken)'></a>

## NodeUserSetupsController\.OwnerAsync\(CancellationToken\) Method

The user of a session, for the routes that change a setup: a token and the assistant cannot\.

```csharp
private System.Threading.Tasks.Task<(DiGi.Node.Classes.NodeUser? NodeUser,Microsoft.AspNetCore.Mvc.IActionResult? Refusal)> OwnerAsync(System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserSetupsController.OwnerAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')

<a name='DiGi.Node.WebAPI.Classes.NodeUserSetupsController.PostAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodeUserSetupsController\.PostAsync\(JsonObject, CancellationToken\) Method

Saves a setup under a new name: a finished run of the caller, or a script or workflow with its parameters and its machine choice\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> PostAsync(System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserSetupsController.PostAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

A [DiGi\.Node\.Classes\.NodeRunSetupRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.noderunsetuprequest 'DiGi\.Node\.Classes\.NodeRunSetupRequest') with a name and one of `JobId`, `WorkflowId`, `PackageId` or `Workflow`\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserSetupsController.PostAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeRunSetupResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.noderunsetupresult 'DiGi\.Node\.Classes\.NodeRunSetupResult'); 400 for a request, a name or parameters that do not fit; 401 without the user's session; 403 for an AI model; 404 for a run, script, workflow or machine the caller cannot use; 409 for a name already used, a disabled script or over `setups.maxPerAccount`; 503 when the service is off or the data cannot be read\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserSetupsController.UpdateAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodeUserSetupsController\.UpdateAsync\(Guid, JsonObject, CancellationToken\) Method

Changes a setup of the caller: its name, what it runs, or both\. A change of what it runs sends all of it again\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> UpdateAsync(System.Guid id, System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserSetupsController.UpdateAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The setup\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserSetupsController.UpdateAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

A [DiGi\.Node\.Classes\.NodeRunSetupRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.noderunsetuprequest 'DiGi\.Node\.Classes\.NodeRunSetupRequest') with what changes\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserSetupsController.UpdateAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeRunSetupResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.noderunsetupresult 'DiGi\.Node\.Classes\.NodeRunSetupResult'); the refusals of [PostAsync\(JsonObject, CancellationToken\)](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeUserSetupsController.PostAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken) 'DiGi\.Node\.WebAPI\.Classes\.NodeUserSetupsController\.PostAsync\(System\.Text\.Json\.Nodes\.JsonObject, System\.Threading\.CancellationToken\)'), with 404 also for a setup that is not the caller's\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController'></a>

## NodeUserWorkflowsController Class

The workflow routes of a signed\-in account \(`node/user/workflows`, 18 §10\): see what can be started, start a workflow, list and read the runs, and cancel one\.

The reads accept a session or a personal access token of the scope `node.read`. Starting and cancelling accept a session only.

Every workflow is its creator's: another account's is answered 404, as one that does not exist.

```csharp
public class NodeUserWorkflowsController : DiGi.WebAPI.Classes.WebAPIController
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.AspNetCore\.Mvc\.ControllerBase](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase 'Microsoft\.AspNetCore\.Mvc\.ControllerBase') → [DiGi\.WebAPI\.Classes\.WebAPIController](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.webapicontroller 'DiGi\.WebAPI\.Classes\.WebAPIController') → NodeUserWorkflowsController
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.NodeUserWorkflowsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator)'></a>

## NodeUserWorkflowsController\(NodeServiceState, NodePostgreSQLConverter, NodeAdminConfiguration, NodeArtifactDisk, NodeHeartbeatSignal, NodeWorkflowSignal, NodeServerStepQueue, TimeProvider, IUserDirectory, SecurityKeyManager, TokenRevocationStore, SessionValidityStore, IAccessTokenValidator\) Constructor

Initializes a new instance of the [NodeUserWorkflowsController](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController 'DiGi\.Node\.WebAPI\.Classes\.NodeUserWorkflowsController') class\.

```csharp
public NodeUserWorkflowsController(DiGi.Node.WebAPI.Classes.NodeServiceState nodeServiceState, DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodeAdminConfiguration nodeAdminConfiguration, DiGi.Node.WebAPI.Classes.NodeArtifactDisk nodeArtifactDisk, DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal nodeHeartbeatSignal, DiGi.Node.WebAPI.Classes.NodeWorkflowSignal nodeWorkflowSignal, DiGi.Node.WebAPI.Classes.NodeServerStepQueue nodeServerStepQueue, System.TimeProvider timeProvider, DiGi.Node.Interfaces.IUserDirectory? userDirectory=null, DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager=null, DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore=null, DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore=null, DiGi.WebAPI.Interfaces.IAccessTokenValidator? accessTokenValidator=null);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.NodeUserWorkflowsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).nodeServiceState'></a>

`nodeServiceState` [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState')

The settings of the running service\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.NodeUserWorkflowsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.NodeUserWorkflowsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).nodeAdminConfiguration'></a>

`nodeAdminConfiguration` [NodeAdminConfiguration](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeAdminConfiguration 'DiGi\.Node\.WebAPI\.Classes\.NodeAdminConfiguration')

The release keys the definitions are signed with\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.NodeUserWorkflowsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).nodeArtifactDisk'></a>

`nodeArtifactDisk` [NodeArtifactDisk](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeArtifactDisk 'DiGi\.Node\.WebAPI\.Classes\.NodeArtifactDisk')

The measure of the disk the artifacts lie on\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.NodeUserWorkflowsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).nodeHeartbeatSignal'></a>

`nodeHeartbeatSignal` [NodeHeartbeatSignal](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal 'DiGi\.Node\.WebAPI\.Classes\.NodeHeartbeatSignal')

The held heartbeats, woken when a job is cancelled\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.NodeUserWorkflowsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).nodeWorkflowSignal'></a>

`nodeWorkflowSignal` [NodeWorkflowSignal](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeWorkflowSignal 'DiGi\.Node\.WebAPI\.Classes\.NodeWorkflowSignal')

The signal that starts the work on a new workflow\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.NodeUserWorkflowsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).nodeServerStepQueue'></a>

`nodeServerStepQueue` [NodeServerStepQueue](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServerStepQueue 'DiGi\.Node\.WebAPI\.Classes\.NodeServerStepQueue')

The steps the server itself runs\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.NodeUserWorkflowsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock of the service\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.NodeUserWorkflowsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).userDirectory'></a>

`userDirectory` [DiGi\.Node\.Interfaces\.IUserDirectory](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.iuserdirectory 'DiGi\.Node\.Interfaces\.IUserDirectory')

The accounts of the platform; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.NodeUserWorkflowsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).securityKeyManager'></a>

`securityKeyManager` [DiGi\.WebAPI\.Classes\.SecurityKeyManager](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.securitykeymanager 'DiGi\.WebAPI\.Classes\.SecurityKeyManager')

The keys the user sessions are signed with; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.NodeUserWorkflowsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).tokenRevocationStore'></a>

`tokenRevocationStore` [DiGi\.WebAPI\.Classes\.TokenRevocationStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.tokenrevocationstore 'DiGi\.WebAPI\.Classes\.TokenRevocationStore')

The revoked user sessions; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.NodeUserWorkflowsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).sessionValidityStore'></a>

`sessionValidityStore` [DiGi\.WebAPI\.Classes\.SessionValidityStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.sessionvaliditystore 'DiGi\.WebAPI\.Classes\.SessionValidityStore')

The time from which the sessions of an account are valid; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.NodeUserWorkflowsController(DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,System.TimeProvider,DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator).accessTokenValidator'></a>

`accessTokenValidator` [DiGi\.WebAPI\.Interfaces\.IAccessTokenValidator](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.interfaces.iaccesstokenvalidator 'DiGi\.WebAPI\.Interfaces\.IAccessTokenValidator')

The personal access tokens; null on a host without the user extension\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.ApproveAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodeUserWorkflowsController\.ApproveAsync\(Guid, JsonObject, CancellationToken\) Method

The user's Run for a workflow of an AI model that waits \(19 §5\)\. Everything is checked again\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> ApproveAsync(System.Guid id, System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.ApproveAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.ApproveAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body, a [DiGi\.Node\.Classes\.NodeApprovalRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeapprovalrequest 'DiGi\.Node\.Classes\.NodeApprovalRequest'): another machine, and whether to always allow\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.ApproveAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeWorkflowStateResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeworkflowstateresult 'DiGi\.Node\.Classes\.NodeWorkflowStateResult'); 401 without a session; 403 `NotForModels`, `AiPaused`, `AiDenied` or `SessionNotFresh`; 404; 409 when it does not wait; 429 at a limit\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.CancelAsync(System.Guid,System.Threading.CancellationToken)'></a>

## NodeUserWorkflowsController\.CancelAsync\(Guid, CancellationToken\) Method

Cancels one of the caller's workflows: waiting jobs end at once, running ones are asked to stop, and no new ones are made \(18 §5\.5\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> CancelAsync(System.Guid id, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.CancelAsync(System.Guid,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.CancelAsync(System.Guid,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeWorkflowStateResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeworkflowstateresult 'DiGi\.Node\.Classes\.NodeWorkflowStateResult'); 400 without a JSON content type; 401 without a session; 404 for a workflow that is not the caller's; 409 for one that has ended; 503 when the service is off or the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.DeleteAsync(System.Nullable_System.Guid_,System.Threading.CancellationToken)'></a>

## NodeUserWorkflowsController\.DeleteAsync\(Nullable\<Guid\>, CancellationToken\) Method

Deletes one of the caller's ended workflows with its jobs, logs, results and files \(05 §5, D95\)\. It cannot be undone\. A file another run of the account uses, or that the user uploaded, stays, and so does data a step stored in a shared table\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> DeleteAsync(System.Nullable<System.Guid> id=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.DeleteAsync(System.Nullable_System.Guid_,System.Threading.CancellationToken).id'></a>

`id` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The workflow\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.DeleteAsync(System.Nullable_System.Guid_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200; 400 without an id; 401 without the user's session; 403 for an AI model; 404 for a workflow that is not the caller's; 409 while it, or one of its jobs, has not ended; 503 when the service is off or the data cannot be written\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.DenyAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodeUserWorkflowsController\.DenyAsync\(Guid, JsonObject, CancellationToken\) Method

The user's Deny for a workflow of an AI model that waits \(19 §5\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> DenyAsync(System.Guid id, System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.DenyAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.DenyAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

An empty JSON object, so only a page of the same site can send it\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.DenyAsync(System.Guid,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeWorkflowStateResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeworkflowstateresult 'DiGi\.Node\.Classes\.NodeWorkflowStateResult'); 401 without a session; 403 `NotForModels`; 404; 409 when it does not wait\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.GetAsync(System.Nullable_int_,System.Nullable_int_,System.Threading.CancellationToken)'></a>

## NodeUserWorkflowsController\.GetAsync\(Nullable\<int\>, Nullable\<int\>, CancellationToken\) Method

Lists the caller's workflows, newest first\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetAsync(System.Nullable<int> state=null, System.Nullable<int> take=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.GetAsync(System.Nullable_int_,System.Nullable_int_,System.Threading.CancellationToken).state'></a>

`state` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

A [DiGi\.Node\.Enums\.NodeWorkflowStatus](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeworkflowstatus 'DiGi\.Node\.Enums\.NodeWorkflowStatus') to list only the workflows in it, or nothing for all\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.GetAsync(System.Nullable_int_,System.Nullable_int_,System.Threading.CancellationToken).take'></a>

`take` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

How many at most; 50 by default, never over 200\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.GetAsync(System.Nullable_int_,System.Nullable_int_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeWorkflowsResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeworkflowsresult 'DiGi\.Node\.Classes\.NodeWorkflowsResult'); 400 for an unknown state; 401 without a session or a `node.read` token; 503 when the service is off or the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.GetByIdAsync(System.Guid,System.Threading.CancellationToken)'></a>

## NodeUserWorkflowsController\.GetByIdAsync\(Guid, CancellationToken\) Method

Reads one of the caller's workflows with its steps, the elements that failed and, once it ended, its result\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetByIdAsync(System.Guid id, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.GetByIdAsync(System.Guid,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.GetByIdAsync(System.Guid,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeWorkflowDetailsResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeworkflowdetailsresult 'DiGi\.Node\.Classes\.NodeWorkflowDetailsResult'); 401 without a session or a `node.read` token; 404 for a workflow that is not the caller's; 503 when the service is off or the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.GetDefinitionsAsync(System.Threading.CancellationToken)'></a>

## NodeUserWorkflowsController\.GetDefinitionsAsync\(CancellationToken\) Method

Lists the workflows that can be started now, with the schema of their parameters\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetDefinitionsAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.GetDefinitionsAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeWorkflowDefinitionsResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeworkflowdefinitionsresult 'DiGi\.Node\.Classes\.NodeWorkflowDefinitionsResult'); 401 without a session or a `node.read` token; 503 when the service is off or the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.GetMapAsync(System.Guid,string,long,System.Threading.CancellationToken)'></a>

## NodeUserWorkflowsController\.GetMapAsync\(Guid, string, long, CancellationToken\) Method

Reads the map values of the tiles of one of the caller's workflows that finished since the last answer \(25 §5\.2\)\. For a session only, not for a token\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetMapAsync(System.Guid id, string? value=null, long after=0L, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.GetMapAsync(System.Guid,string,long,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.GetMapAsync(System.Guid,string,long,System.Threading.CancellationToken).value'></a>

`value` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The column of the value to read; the first declared one when omitted\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.GetMapAsync(System.Guid,string,long,System.Threading.CancellationToken).after'></a>

`after` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The number of the last answer; 0 for the first one\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.GetMapAsync(System.Guid,string,long,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeMapResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodemapresult 'DiGi\.Node\.Classes\.NodeMapResult'); 400 for a value the workflow does not have; 401 without a session; 404 for a workflow that is not the caller's; 503 when the service is off or the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.NodeAiRunOf(DiGi.Node.Enums.NodeJobCreator,DiGi.WebAPI.Classes.AccessTokenIdentity,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.List_DiGi.Node.Classes.PackageManifest_,System.Collections.Generic.List_DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult_,bool)'></a>

## NodeUserWorkflowsController\.NodeAiRunOf\(NodeJobCreator, AccessTokenIdentity, string, NodeJobTarget, Nullable\<Guid\>, List\<PackageManifest\>, List\<NodeUserMachineResult\>, bool\) Method

The run of a workflow as the AI permissions need it: the machines it could go to, and whether they are all the account's own\.

```csharp
private static DiGi.Node.PostgreSQL.Classes.NodeAiRun NodeAiRunOf(DiGi.Node.Enums.NodeJobCreator nodeJobCreator, DiGi.WebAPI.Classes.AccessTokenIdentity? accessTokenIdentity, string? reason, DiGi.Node.Enums.NodeJobTarget nodeJobTarget, System.Nullable<System.Guid> nodeId, System.Collections.Generic.List<DiGi.Node.Classes.PackageManifest> packageManifests, System.Collections.Generic.List<DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult> nodeUserMachineResults, bool isSharedData);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.NodeAiRunOf(DiGi.Node.Enums.NodeJobCreator,DiGi.WebAPI.Classes.AccessTokenIdentity,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.List_DiGi.Node.Classes.PackageManifest_,System.Collections.Generic.List_DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult_,bool).nodeJobCreator'></a>

`nodeJobCreator` [DiGi\.Node\.Enums\.NodeJobCreator](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobcreator 'DiGi\.Node\.Enums\.NodeJobCreator')

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.NodeAiRunOf(DiGi.Node.Enums.NodeJobCreator,DiGi.WebAPI.Classes.AccessTokenIdentity,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.List_DiGi.Node.Classes.PackageManifest_,System.Collections.Generic.List_DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult_,bool).accessTokenIdentity'></a>

`accessTokenIdentity` [DiGi\.WebAPI\.Classes\.AccessTokenIdentity](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.accesstokenidentity 'DiGi\.WebAPI\.Classes\.AccessTokenIdentity')

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.NodeAiRunOf(DiGi.Node.Enums.NodeJobCreator,DiGi.WebAPI.Classes.AccessTokenIdentity,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.List_DiGi.Node.Classes.PackageManifest_,System.Collections.Generic.List_DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult_,bool).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.NodeAiRunOf(DiGi.Node.Enums.NodeJobCreator,DiGi.WebAPI.Classes.AccessTokenIdentity,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.List_DiGi.Node.Classes.PackageManifest_,System.Collections.Generic.List_DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult_,bool).nodeJobTarget'></a>

`nodeJobTarget` [DiGi\.Node\.Enums\.NodeJobTarget](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobtarget 'DiGi\.Node\.Enums\.NodeJobTarget')

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.NodeAiRunOf(DiGi.Node.Enums.NodeJobCreator,DiGi.WebAPI.Classes.AccessTokenIdentity,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.List_DiGi.Node.Classes.PackageManifest_,System.Collections.Generic.List_DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult_,bool).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.NodeAiRunOf(DiGi.Node.Enums.NodeJobCreator,DiGi.WebAPI.Classes.AccessTokenIdentity,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.List_DiGi.Node.Classes.PackageManifest_,System.Collections.Generic.List_DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult_,bool).packageManifests'></a>

`packageManifests` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.NodeAiRunOf(DiGi.Node.Enums.NodeJobCreator,DiGi.WebAPI.Classes.AccessTokenIdentity,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.List_DiGi.Node.Classes.PackageManifest_,System.Collections.Generic.List_DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult_,bool).nodeUserMachineResults'></a>

`nodeUserMachineResults` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.PostgreSQL\.Classes\.NodeUserMachineResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodeusermachineresult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeUserMachineResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.NodeAiRunOf(DiGi.Node.Enums.NodeJobCreator,DiGi.WebAPI.Classes.AccessTokenIdentity,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.List_DiGi.Node.Classes.PackageManifest_,System.Collections.Generic.List_DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult_,bool).isSharedData'></a>

`isSharedData` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

#### Returns
[DiGi\.Node\.PostgreSQL\.Classes\.NodeAiRun](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodeairun 'DiGi\.Node\.PostgreSQL\.Classes\.NodeAiRun')

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.PostAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodeUserWorkflowsController\.PostAsync\(JsonObject, CancellationToken\) Method

Starts a workflow \(18 §5\.6\)\. Everything that can be known now is checked now: the parameters, the artifacts, the size, the machine and the storage\. Its first jobs follow within moments\.

With `trial` only a few elements of the first mapped step run, and nothing is written to shared data (25 §3.3); 400 for a workflow without such a step. What the run is expected to need is estimated and stored with it (25 §3.2).

A repeated `requestId` answers the workflow it already started. A request with the header `X-DiGi-Subject: Assistant` is recorded as made by the assistant (19 §7).

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> PostAsync(System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.PostAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

A [DiGi\.Node\.Classes\.NodeWorkflowCreateRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeworkflowcreaterequest 'DiGi\.Node\.Classes\.NodeWorkflowCreateRequest')\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.PostAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 with a [DiGi\.Node\.Classes\.NodeWorkflowStateResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeworkflowstateresult 'DiGi\.Node\.Classes\.NodeWorkflowStateResult'); 400 for a request or parameters that do not fit; 401 without a session; 404 for a workflow, artifact or machine the caller cannot use; 409 for a reused `requestId`, too many elements or a full account; 429 when the account runs too much; 503 when the service is off, the disk is full or the database does not answer\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.ReaderAsync(System.Threading.CancellationToken)'></a>

## NodeUserWorkflowsController\.ReaderAsync\(CancellationToken\) Method

Resolves the caller of a read from a session or a token of the scope `node.read`, failing closed \(04 §6\.1\)\.

```csharp
private System.Threading.Tasks.Task<DiGi.Node.Classes.NodeUserResult?> ReaderAsync(System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.ReaderAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodeUserResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuserresult 'DiGi\.Node\.Classes\.NodeUserResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer, holding no account when there is no such credential; null when the account or the validity of its session cannot be read, or there is no user extension to ask\.

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.UserAsync(System.Threading.CancellationToken)'></a>

## NodeUserWorkflowsController\.UserAsync\(CancellationToken\) Method

Resolves the caller of a write from the user session alone, failing closed \(04 §6\)\.

```csharp
private System.Threading.Tasks.Task<DiGi.Node.Classes.NodeUserResult?> UserAsync(System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeUserWorkflowsController.UserAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodeUserResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuserresult 'DiGi\.Node\.Classes\.NodeUserResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer, holding no account when there is no session for an existing account; null when the account or the validity of its session cannot be read, or there is no user extension to ask\.

<a name='DiGi.Node.WebAPI.Classes.NodeWorkflowService'></a>

## NodeWorkflowService Class

Brings workflows forward in the background, one after the other, as soon as one was started or one of its jobs ended \(18 §5\.3\)\.

```csharp
public class NodeWorkflowService : Microsoft.Extensions.Hosting.BackgroundService
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.Extensions\.Hosting\.BackgroundService](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.hosting.backgroundservice 'Microsoft\.Extensions\.Hosting\.BackgroundService') → NodeWorkflowService
### Constructors

<a name='DiGi.Node.WebAPI.Classes.NodeWorkflowService.NodeWorkflowService(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,System.TimeProvider,DiGi.Node.WebAPI.Classes.NodeServerStepQueue)'></a>

## NodeWorkflowService\(NodePostgreSQLConverter, NodeServiceState, NodeHeartbeatSignal, NodeWorkflowSignal, TimeProvider, NodeServerStepQueue\) Constructor

Initializes a new instance of the [NodeWorkflowService](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeWorkflowService 'DiGi\.Node\.WebAPI\.Classes\.NodeWorkflowService') class\.

```csharp
public NodeWorkflowService(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodeServiceState nodeServiceState, DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal nodeHeartbeatSignal, DiGi.Node.WebAPI.Classes.NodeWorkflowSignal nodeWorkflowSignal, System.TimeProvider timeProvider, DiGi.Node.WebAPI.Classes.NodeServerStepQueue nodeServerStepQueue);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeWorkflowService.NodeWorkflowService(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,System.TimeProvider,DiGi.Node.WebAPI.Classes.NodeServerStepQueue).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Classes.NodeWorkflowService.NodeWorkflowService(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,System.TimeProvider,DiGi.Node.WebAPI.Classes.NodeServerStepQueue).nodeServiceState'></a>

`nodeServiceState` [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState')

The settings of the running service\.

<a name='DiGi.Node.WebAPI.Classes.NodeWorkflowService.NodeWorkflowService(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,System.TimeProvider,DiGi.Node.WebAPI.Classes.NodeServerStepQueue).nodeHeartbeatSignal'></a>

`nodeHeartbeatSignal` [NodeHeartbeatSignal](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal 'DiGi\.Node\.WebAPI\.Classes\.NodeHeartbeatSignal')

The held heartbeats, woken when jobs were made or cancelled\.

<a name='DiGi.Node.WebAPI.Classes.NodeWorkflowService.NodeWorkflowService(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,System.TimeProvider,DiGi.Node.WebAPI.Classes.NodeServerStepQueue).nodeWorkflowSignal'></a>

`nodeWorkflowSignal` [NodeWorkflowSignal](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeWorkflowSignal 'DiGi\.Node\.WebAPI\.Classes\.NodeWorkflowSignal')

The notes about workflows that may go on\.

<a name='DiGi.Node.WebAPI.Classes.NodeWorkflowService.NodeWorkflowService(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,System.TimeProvider,DiGi.Node.WebAPI.Classes.NodeServerStepQueue).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock\.

<a name='DiGi.Node.WebAPI.Classes.NodeWorkflowService.NodeWorkflowService(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeWorkflowSignal,System.TimeProvider,DiGi.Node.WebAPI.Classes.NodeServerStepQueue).nodeServerStepQueue'></a>

`nodeServerStepQueue` [NodeServerStepQueue](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServerStepQueue 'DiGi\.Node\.WebAPI\.Classes\.NodeServerStepQueue')

Where the steps wait that the server itself runs\.
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeWorkflowService.ExecuteAsync(System.Threading.CancellationToken)'></a>

## NodeWorkflowService\.ExecuteAsync\(CancellationToken\) Method

Works through the notes until the host stops\.

```csharp
protected override System.Threading.Tasks.Task ExecuteAsync(System.Threading.CancellationToken stoppingToken);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeWorkflowService.ExecuteAsync(System.Threading.CancellationToken).stoppingToken'></a>

`stoppingToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token of the host\.

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')  
A task that ends when the host stops\.

<a name='DiGi.Node.WebAPI.Classes.NodeWorkflowSignal'></a>

## NodeWorkflowSignal Class

Tells the service that a workflow may go on\. A request only leaves the note here and does not wait for the work\.

The notes are kept in memory alone. One that is lost with the process is made up for by the timer.

```csharp
public class NodeWorkflowSignal
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeWorkflowSignal
### Methods

<a name='DiGi.Node.WebAPI.Classes.NodeWorkflowSignal.ReadAllAsync(System.Threading.CancellationToken)'></a>

## NodeWorkflowSignal\.ReadAllAsync\(CancellationToken\) Method

Reads the notes in their order, each once however often it was written meanwhile\. For one reader\.

```csharp
public System.Collections.Generic.IAsyncEnumerable<(System.Guid Id,bool IsJob)> ReadAllAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeWorkflowSignal.ReadAllAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Collections\.Generic\.IAsyncEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.iasyncenumerable-1 'System\.Collections\.Generic\.IAsyncEnumerable\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.iasyncenumerable-1 'System\.Collections\.Generic\.IAsyncEnumerable\`1')  
The id of a workflow, or of a job\.

<a name='DiGi.Node.WebAPI.Classes.NodeWorkflowSignal.Signal(System.Guid)'></a>

## NodeWorkflowSignal\.Signal\(Guid\) Method

Says that a workflow was started or may go on\.

```csharp
public void Signal(System.Guid workflowId);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeWorkflowSignal.Signal(System.Guid).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.WebAPI.Classes.NodeWorkflowSignal.SignalJob(System.Guid)'></a>

## NodeWorkflowSignal\.SignalJob\(Guid\) Method

Says that a job ended\. Whether it belongs to a workflow is looked up later\.

```csharp
public void SignalJob(System.Guid jobId);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Classes.NodeWorkflowSignal.SignalJob(System.Guid).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.