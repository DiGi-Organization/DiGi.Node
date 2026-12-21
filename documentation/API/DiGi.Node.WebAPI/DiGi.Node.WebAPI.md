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

<a name='DiGi.Node.WebAPI.Create.DeviceCode()'></a>

## Create\.DeviceCode\(\) Method

Creates the secret device code of a pairing: 32 cryptographically random bytes as unpadded Base64url \(04 §2\.1 rule 1\)\.

The code is shown to the tray once and never stored; only [DeviceCodeHash\(string\)](DiGi.Node.WebAPI.md#DiGi.Node.WebAPI.Query.DeviceCodeHash(string) 'DiGi\.Node\.WebAPI\.Query\.DeviceCodeHash\(string\)') of it is.

```csharp
public static string DeviceCode();
```

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The device code\.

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

<a name='DiGi.Node.WebAPI.Create.NodeJobToken()'></a>

## Create\.NodeJobToken\(\) Method

Creates the token of one job or one delivery: [DiGi\.Node\.Constants\.TokenPrefix\.Job](https://learn.microsoft.com/en-us/dotnet/api/digi.node.constants.tokenprefix.job 'DiGi\.Node\.Constants\.TokenPrefix\.Job') followed by 32 cryptographically random bytes as unpadded Base64url \(04 §4\.2, D20\)\.

The token is held by the worker and never stored; only [JobTokenHash\(string\)](DiGi.Node.WebAPI.md#DiGi.Node.WebAPI.Query.JobTokenHash(string) 'DiGi\.Node\.WebAPI\.Query\.JobTokenHash\(string\)') of it is, on the job row.

```csharp
public static string NodeJobToken();
```

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The job token\.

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

<a name='DiGi.Node.WebAPI.Create.NodeSessionToken()'></a>

## Create\.NodeSessionToken\(\) Method

Creates the token of a new session of a machine: [DiGi\.Node\.Constants\.TokenPrefix\.Session](https://learn.microsoft.com/en-us/dotnet/api/digi.node.constants.tokenprefix.session 'DiGi\.Node\.Constants\.TokenPrefix\.Session') followed by 32 cryptographically random bytes as unpadded Base64url, the format of a personal access token \(04 §2\.5\)\.

The token is held in the tray's memory only and never stored; only [SessionTokenHash\(string\)](DiGi.Node.WebAPI.md#DiGi.Node.WebAPI.Query.SessionTokenHash(string) 'DiGi\.Node\.WebAPI\.Query\.SessionTokenHash\(string\)') of it is.

```csharp
public static string NodeSessionToken();
```

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The session token\.

<a name='DiGi.Node.WebAPI.Create.NodeUpdateRequiredContentResult(string)'></a>

## Create\.NodeUpdateRequiredContentResult\(string\) Method

Creates the 426 answer of a node below the minimum version \(04 §7, D91\): the tray shows "Update required" and keeps heartbeating, and the routes of the jobs it already holds stay open\.

```csharp
public static Microsoft.AspNetCore.Mvc.ContentResult NodeUpdateRequiredContentResult(string? minimumVersion);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Create.NodeUpdateRequiredContentResult(string).minimumVersion'></a>

`minimumVersion` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The lowest tray version that gets jobs\.

#### Returns
[Microsoft\.AspNetCore\.Mvc\.ContentResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.contentresult 'Microsoft\.AspNetCore\.Mvc\.ContentResult')  
The answer\.

<a name='DiGi.Node.WebAPI.Create.UserCode()'></a>

## Create\.UserCode\(\) Method

Creates a user code for a pairing: [DiGi\.Node\.Constants\.Default\.UserCodeLength](https://learn.microsoft.com/en-us/dotnet/api/digi.node.constants.default.usercodelength 'DiGi\.Node\.Constants\.Default\.UserCodeLength') characters from [DiGi\.Node\.Constants\.Default\.UserCodeAlphabet](https://learn.microsoft.com/en-us/dotnet/api/digi.node.constants.default.usercodealphabet 'DiGi\.Node\.Constants\.Default\.UserCodeAlphabet'), drawn with a cryptographic random generator and shown as two groups of four \(04 §2\.1 rule 1\)\.

```csharp
public static string UserCode();
```

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The user code, without the display hyphen\.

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

<a name='DiGi.Node.WebAPI.Query.DeviceCodeHash(string)'></a>

## Query\.DeviceCodeHash\(string\) Method

The identity of a device code in `node.pairing.device_code_hash`: the SHA\-256 \(hexadecimal\) of the code text exactly as the tray received it\. Only this is ever stored; the code itself exists in the answer and the tray's memory \(04 §2\.1 rule 1\)\.

```csharp
public static string? DeviceCodeHash(string? deviceCode);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.DeviceCodeHash(string).deviceCode'></a>

`deviceCode` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The secret device code of a pairing\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The hash, lowercase hexadecimal, or null when the code is missing\.

<a name='DiGi.Node.WebAPI.Query.HasControlCharacters(string)'></a>

## Query\.HasControlCharacters\(string\) Method

Says whether a text that came from outside holds a control character, which no name or message of the node protocol may \(04 §2\.1 rule 2\)\. Such text is refused on arrival and stripped before it is logged\.

```csharp
public static bool HasControlCharacters(string? text);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.HasControlCharacters(string).text'></a>

`text` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The text, or null\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the text holds a control character\.

<a name='DiGi.Node.WebAPI.Query.HttpRange(string,long)'></a>

## Query\.HttpRange\(string, long\) Method

Reads one byte range from a `Range` header, as an interrupted package download sends it \(16 §8\.4\)\. Only the form `bytes=start-end` of one range is answered; anything else is refused, and a missing header is the whole file\.

```csharp
public static System.Nullable<(long Offset,long Length)> HttpRange(string? rangeHeader, long length);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.HttpRange(string,long).rangeHeader'></a>

`rangeHeader` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The value of the `Range` header, or null\.

<a name='DiGi.Node.WebAPI.Query.HttpRange(string,long).length'></a>

`length` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The length of the file\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The offset and length of the part, \(0, length\) without a header, or null when the range cannot be satisfied\.

<a name='DiGi.Node.WebAPI.Query.IpCountry(Microsoft.AspNetCore.Http.HttpRequest)'></a>

## Query\.IpCountry\(HttpRequest\) Method

The country a request came from: the two\-letter code Cloudflare attached at its edge \([DiGi\.Node\.Constants\.HeaderName\.IpCountry](https://learn.microsoft.com/en-us/dotnet/api/digi.node.constants.headername.ipcountry 'DiGi\.Node\.Constants\.HeaderName\.IpCountry')\)\. It is shown to the owner of an account at a pairing \(04 §2\.1 rule 2\) and is information only, never a security control; anything but two letters is ignored\.

```csharp
public static string? IpCountry(Microsoft.AspNetCore.Http.HttpRequest? httpRequest);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.IpCountry(Microsoft.AspNetCore.Http.HttpRequest).httpRequest'></a>

`httpRequest` [Microsoft\.AspNetCore\.Http\.HttpRequest](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.http.httprequest 'Microsoft\.AspNetCore\.Http\.HttpRequest')

The request\. This value can be null\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The country code, uppercase, or null when the request carries none\.

<a name='DiGi.Node.WebAPI.Query.IsNodeKeyRotationDue(DiGi.Node.Classes.Node,System.Nullable_System.DateTimeOffset_)'></a>

## Query\.IsNodeKeyRotationDue\(Node, Nullable\<DateTimeOffset\>\) Method

Says whether the key of a machine is old enough that its sessions may open only the rotation routes: older than [DiGi\.Node\.Constants\.Duration\.KeyRotation](https://learn.microsoft.com/en-us/dotnet/api/digi.node.constants.duration.keyrotation 'DiGi\.Node\.Constants\.Duration\.KeyRotation') \(04 §2\.1 rule 6, enforced by the server, D37\)\.

```csharp
public static bool IsNodeKeyRotationDue(DiGi.Node.Classes.Node? node, System.Nullable<System.DateTimeOffset> dateTimeOffset=null);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.IsNodeKeyRotationDue(DiGi.Node.Classes.Node,System.Nullable_System.DateTimeOffset_).node'></a>

`node` [DiGi\.Node\.Classes\.Node](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.node 'DiGi\.Node\.Classes\.Node')

The machine, or null\.

<a name='DiGi.Node.WebAPI.Query.IsNodeKeyRotationDue(DiGi.Node.Classes.Node,System.Nullable_System.DateTimeOffset_).dateTimeOffset'></a>

`dateTimeOffset` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The present time; null reads the clock\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the key must be rotated first\.

<a name='DiGi.Node.WebAPI.Query.IsNodePublicKeyValid(string)'></a>

## Query\.IsNodePublicKeyValid\(string\) Method

Says whether a public key a request carries is a key this protocol can use: the 91\-byte SubjectPublicKeyInfo of an uncompressed P\-256 point, Base64 \(04 §2\.1 rule 5, D43\)\.

```csharp
public static bool IsNodePublicKeyValid(string? publicKey);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.IsNodePublicKeyValid(string).publicKey'></a>

`publicKey` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The public key, Base64 SubjectPublicKeyInfo, or null\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the text is such a key\.

<a name='DiGi.Node.WebAPI.Query.JobTokenHash(string)'></a>

## Query\.JobTokenHash\(string\) Method

The identity of a job or delivery token in `node.job`: the SHA\-256 \(hexadecimal\) of the token text exactly as it travels \(04 §4\.2\)\. Only this is ever stored\.

```csharp
public static string? JobTokenHash(string? jobToken);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.JobTokenHash(string).jobToken'></a>

`jobToken` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The job or delivery token\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The hash, lowercase hexadecimal, or null when the token is missing\.

<a name='DiGi.Node.WebAPI.Query.NodeRelease(string,string)'></a>

## Query\.NodeRelease\(string, string\) Method

Reads the description of the current installer from the folder of the releases, resolved against the folder of the extension as the release route resolves it \(D10\)\.

```csharp
public static DiGi.Node.Classes.NodeRelease? NodeRelease(string? directory, string? releasesDirectory);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.NodeRelease(string,string).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder of the extension, the base of a relative releases folder\.

<a name='DiGi.Node.WebAPI.Query.NodeRelease(string,string).releasesDirectory'></a>

`releasesDirectory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder of the published releases, from `Node.json`, absolute or relative to [directory](DiGi.Node.WebAPI.md#DiGi.Node.WebAPI.Query.NodeRelease(string,string).directory 'DiGi\.Node\.WebAPI\.Query\.NodeRelease\(string, string\)\.directory')\.

#### Returns
[DiGi\.Node\.Classes\.NodeRelease](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.noderelease 'DiGi\.Node\.Classes\.NodeRelease')  
The release, or null when it is not configured or cannot be read\.

<a name='DiGi.Node.WebAPI.Query.NodeServiceCodeAsync(thisDiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,System.Threading.CancellationToken)'></a>

## Query\.NodeServiceCodeAsync\(this NodeServiceState, NodePostgreSQLConverter, CancellationToken\) Method

Answers why the node features cannot be used now, as a stable code: the kill switch of `Node.json` or a stored stop of everything \([DiGi\.Node\.Constants\.NodeErrorCode\.NodeServiceDisabled](https://learn.microsoft.com/en-us/dotnet/api/digi.node.constants.nodeerrorcode.nodeservicedisabled 'DiGi\.Node\.Constants\.NodeErrorCode\.NodeServiceDisabled')\), or a database that does not answer \([DiGi\.Node\.Constants\.NodeErrorCode\.DatabaseUnavailable](https://learn.microsoft.com/en-us/dotnet/api/digi.node.constants.nodeerrorcode.databaseunavailable 'DiGi\.Node\.Constants\.NodeErrorCode\.DatabaseUnavailable')\)\.

Routes under `node/user/` answer 503 with this code (D36, D93); the heartbeat answers 200 with it as its `Code`, because a machine keeps heartbeating while the service is off.

```csharp
public static System.Threading.Tasks.Task<string?> NodeServiceCodeAsync(this DiGi.Node.WebAPI.Classes.NodeServiceState? nodeServiceState, DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter? nodePostgreSQLConverter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.NodeServiceCodeAsync(thisDiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,System.Threading.CancellationToken).nodeServiceState'></a>

`nodeServiceState` [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState')

The settings of the running service\.

<a name='DiGi.Node.WebAPI.Query.NodeServiceCodeAsync(thisDiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,System.Threading.CancellationToken).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Query.NodeServiceCodeAsync(thisDiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The code, or null when the node features are on\.

<a name='DiGi.Node.WebAPI.Query.NodeServiceErrorAsync(thisDiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,System.Threading.CancellationToken)'></a>

## Query\.NodeServiceErrorAsync\(this NodeServiceState, NodePostgreSQLConverter, CancellationToken\) Method

Answers why the node features cannot be used now: the kill switch of `Node.json`, a stored stop of everything, or a database that does not answer\.

Every route under `node/user/` returns this answer when there is one (D36, D93). The heartbeat instead answers 200 with the code as its `Code` ([NodeServiceCodeAsync\(this NodeServiceState, NodePostgreSQLConverter, CancellationToken\)](DiGi.Node.WebAPI.md#DiGi.Node.WebAPI.Query.NodeServiceCodeAsync(thisDiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,System.Threading.CancellationToken) 'DiGi\.Node\.WebAPI\.Query\.NodeServiceCodeAsync\(this DiGi\.Node\.WebAPI\.Classes\.NodeServiceState, DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter, System\.Threading\.CancellationToken\)')).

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

<a name='DiGi.Node.WebAPI.Query.NodeSessionIdentityAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,string,int,System.Threading.CancellationToken)'></a>

## Query\.NodeSessionIdentityAsync\(this NodePostgreSQLConverter, string, int, CancellationToken\) Method

Authenticates one request of a machine: the bearer token of a session it opened by signing a challenge, prefixed [DiGi\.Node\.Constants\.TokenPrefix\.Session](https://learn.microsoft.com/en-us/dotnet/api/digi.node.constants.tokenprefix.session 'DiGi\.Node\.Constants\.TokenPrefix\.Session')\.

Denies by default: a missing or foreign token, an expired session, a revoked machine, a key that is no longer one of the machine's keys (its rotation lapsed or was replaced), or an unreadable database all answer null, which the caller maps to 401. A user session or a job token is refused here, so a `node/user/` route is never reached with a machine's credential and the other way round (04 §6).

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.WebAPI.Classes.NodeSessionIdentity?> NodeSessionIdentityAsync(this DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter? nodePostgreSQLConverter, string? authorizationHeader, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.NodeSessionIdentityAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,string,int,System.Threading.CancellationToken).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Query.NodeSessionIdentityAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,string,int,System.Threading.CancellationToken).authorizationHeader'></a>

`authorizationHeader` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The value of the request's `Authorization` header, or null\.

<a name='DiGi.Node.WebAPI.Query.NodeSessionIdentityAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a database command in seconds\.

<a name='DiGi.Node.WebAPI.Query.NodeSessionIdentityAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeSessionIdentity](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeSessionIdentity 'DiGi\.Node\.WebAPI\.Classes\.NodeSessionIdentity')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The machine and the key that signed the session, or null on every denial path\.

<a name='DiGi.Node.WebAPI.Query.SessionTokenHash(string)'></a>

## Query\.SessionTokenHash\(string\) Method

The identity of a session token in `node.node_session.token_hash`: the SHA\-256 \(hexadecimal\) of the token text exactly as it travels\. Only this is ever stored; the token itself lives in the tray's memory \(04 §2\.5\)\.

```csharp
public static string? SessionTokenHash(string? sessionToken);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.SessionTokenHash(string).sessionToken'></a>

`sessionToken` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The session token of a machine\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The hash, lowercase hexadecimal, or null when the token is missing\.

<a name='DiGi.Node.WebAPI.Query.UserCodeKey(string)'></a>

## Query\.UserCodeKey\(string\) Method

The key a typed user code is looked up and counted by: the characters of [DiGi\.Node\.Constants\.Default\.UserCodeAlphabet](https://learn.microsoft.com/en-us/dotnet/api/digi.node.constants.default.usercodealphabet 'DiGi\.Node\.Constants\.Default\.UserCodeAlphabet') it holds, uppercased, so the hyphen and any spacing or case of the typing do not matter\.

```csharp
public static string? UserCodeKey(string? userCode);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.UserCodeKey(string).userCode'></a>

`userCode` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The code as the caller typed it, or null\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The lookup key, or null when the code holds no characters of the alphabet\.

<a name='DiGi.Node.WebAPI.Query.UserCodeText(string)'></a>

## Query\.UserCodeText\(string\) Method

The user code as it is shown and typed: two groups of four separated by a hyphen \(04 §2\.1 rule 1\)\.

```csharp
public static string? UserCodeText(string? userCode);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.UserCodeText(string).userCode'></a>

`userCode` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The user code without its display hyphen, or null\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The code for display, or null when it does not hold exactly eight characters\.

<a name='DiGi.Node.WebAPI.Query.UserEmail(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,string)'></a>

## Query\.UserEmail\(SecurityKeyManager, TokenRevocationStore, string\) Method

Validates a bearer token issued by the user extension and returns the account it carries\. The logic is the one of DiGi\.GIS\.WebAPI's `GetUserEmail`, copied here because an extension must not reference another extension\.

Denies by default, through [UserPrincipal\(SecurityKeyManager, TokenRevocationStore, string\)](DiGi.Node.WebAPI.md#DiGi.Node.WebAPI.Query.UserPrincipal(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,string) 'DiGi\.Node\.WebAPI\.Query\.UserPrincipal\(DiGi\.WebAPI\.Classes\.SecurityKeyManager, DiGi\.WebAPI\.Classes\.TokenRevocationStore, string\)') and one step further: a valid token that carries no usable identity cannot be attributed to a user, so it is a denial (a 401) rather than a write recorded under an empty account. A token that is not a user session - a `digi_node_` session of a machine or a `digi_job_` token - cannot validate here, so a node credential is refused on every `node/user/` route (04 §6).

```csharp
public static string? UserEmail(DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager, DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore, string? authorizationHeader);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.UserEmail(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,string).securityKeyManager'></a>

`securityKeyManager` [DiGi\.WebAPI\.Classes\.SecurityKeyManager](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.securitykeymanager 'DiGi\.WebAPI\.Classes\.SecurityKeyManager')

The user extension's security key manager; null on a host without it\.

<a name='DiGi.Node.WebAPI.Query.UserEmail(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,string).tokenRevocationStore'></a>

`tokenRevocationStore` [DiGi\.WebAPI\.Classes\.TokenRevocationStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.tokenrevocationstore 'DiGi\.WebAPI\.Classes\.TokenRevocationStore')

The user extension's token revocation store; null on a host without it\.

<a name='DiGi.Node.WebAPI.Query.UserEmail(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,string).authorizationHeader'></a>

`authorizationHeader` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The value of the request's `Authorization` header, or null\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The [System\.Security\.Claims\.ClaimTypes\.Email](https://learn.microsoft.com/en-us/dotnet/api/system.security.claims.claimtypes.email 'System\.Security\.Claims\.ClaimTypes\.Email') the token carries, or null on every denial path\.

<a name='DiGi.Node.WebAPI.Query.UserPrincipal(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,string)'></a>

## Query\.UserPrincipal\(SecurityKeyManager, TokenRevocationStore, string\) Method

Validates a bearer token issued by the user extension and returns the identity it carries, without asking it for an account\.

Denies by default: a missing [DiGi\.WebAPI\.Classes\.SecurityKeyManager](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.securitykeymanager 'DiGi\.WebAPI\.Classes\.SecurityKeyManager') or [DiGi\.WebAPI\.Classes\.TokenRevocationStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.tokenrevocationstore 'DiGi\.WebAPI\.Classes\.TokenRevocationStore') (a host without the user extension), a missing or malformed `Authorization` header, a failed signature or lifetime check, or a revoked `jti` all answer null. Callers map null to HTTP 401. The principal is where [DiGi\.WebAPI\.Query\.IsSessionFresh\(System\.Security\.Claims\.ClaimsPrincipal,System\.Int32,System\.Nullable\{System\.DateTimeOffset\}\)](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.query.issessionfresh#digi-webapi-query-issessionfresh(system-security-claims-claimsprincipal-system-int32-system-nullable{system-datetimeoffset}) 'DiGi\.WebAPI\.Query\.IsSessionFresh\(System\.Security\.Claims\.ClaimsPrincipal,System\.Int32,System\.Nullable\{System\.DateTimeOffset\}\)') reads the sign-in time: these controllers take no `[Authorize]` and the host never fills `ControllerBase.User`, so the freshness of a session is read from the token this method validated.

```csharp
public static System.Security.Claims.ClaimsPrincipal? UserPrincipal(DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager, DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore, string? authorizationHeader);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.UserPrincipal(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,string).securityKeyManager'></a>

`securityKeyManager` [DiGi\.WebAPI\.Classes\.SecurityKeyManager](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.securitykeymanager 'DiGi\.WebAPI\.Classes\.SecurityKeyManager')

The user extension's security key manager; null on a host without it\.

<a name='DiGi.Node.WebAPI.Query.UserPrincipal(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,string).tokenRevocationStore'></a>

`tokenRevocationStore` [DiGi\.WebAPI\.Classes\.TokenRevocationStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.tokenrevocationstore 'DiGi\.WebAPI\.Classes\.TokenRevocationStore')

The user extension's token revocation store; null on a host without it\.

<a name='DiGi.Node.WebAPI.Query.UserPrincipal(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,string).authorizationHeader'></a>

`authorizationHeader` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The value of the request's `Authorization` header, or null\.

#### Returns
[System\.Security\.Claims\.ClaimsPrincipal](https://learn.microsoft.com/en-us/dotnet/api/system.security.claims.claimsprincipal 'System\.Security\.Claims\.ClaimsPrincipal')  
The identity of the token, or null on every denial path\.