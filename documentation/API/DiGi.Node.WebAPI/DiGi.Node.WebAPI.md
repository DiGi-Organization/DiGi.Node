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

<a name='DiGi.Node.WebAPI.Create.KeyListSignedContent(string)'></a>

## Create\.KeyListSignedContent\(string\) Method

Loads the signed list of server keys from `keylist.json` in the folder of the releases\. The server has no release key and does not check the signature; each tray does\.

```csharp
public static DiGi.Node.Classes.NodeSignedContent? KeyListSignedContent(string? directory);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Create.KeyListSignedContent(string).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder of the releases\.

#### Returns
[DiGi\.Node\.Classes\.NodeSignedContent](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodesignedcontent 'DiGi\.Node\.Classes\.NodeSignedContent')  
The signed list, or null when the file is missing or cannot be read, or lacks its content or signature\.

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

<a name='DiGi.Node.WebAPI.Create.NodeAiOutcomeContentResult(DiGi.Node.PostgreSQL.Enums.NodeAiOutcome,string)'></a>

## Create\.NodeAiOutcomeContentResult\(NodeAiOutcome, string\) Method

Gives the answer of a route for a change of the AI permissions, or an answer to a waiting request, that was not done\.

```csharp
public static DiGi.Node.WebAPI.Classes.NodeErrorContentResult? NodeAiOutcomeContentResult(DiGi.Node.PostgreSQL.Enums.NodeAiOutcome nodeAiOutcome, string? message=null);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Create.NodeAiOutcomeContentResult(DiGi.Node.PostgreSQL.Enums.NodeAiOutcome,string).nodeAiOutcome'></a>

`nodeAiOutcome` [DiGi\.Node\.PostgreSQL\.Enums\.NodeAiOutcome](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.enums.nodeaioutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeAiOutcome')

What happened\.

<a name='DiGi.Node.WebAPI.Create.NodeAiOutcomeContentResult(DiGi.Node.PostgreSQL.Enums.NodeAiOutcome,string).message'></a>

`message` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Why it is invalid or not found, or null\.

#### Returns
[NodeErrorContentResult](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeErrorContentResult 'DiGi\.Node\.WebAPI\.Classes\.NodeErrorContentResult')  
The error, or null when it was done or already so\.

<a name='DiGi.Node.WebAPI.Create.NodeBuildingTilesParameters(string)'></a>

## Create\.NodeBuildingTilesParameters\(string\) Method

Reads the parameters of the steps `server.gis.buildingtiles` and `server.gis.epw`\. Both take the same ones, so a workflow gives them the same values; the weather step uses the county parts only\.

```csharp
public static DiGi.Node.WebAPI.Classes.NodeBuildingTilesParameters? NodeBuildingTilesParameters(string? parametersJson);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Create.NodeBuildingTilesParameters(string).parametersJson'></a>

`parametersJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The parameters as JSON text: `countyIds` \(1 to 50, each counted once\) and, with a default each, `radii`, `selection` \(the number of a `BuildingSelection`, not `Undefined`\), `includeUnknownAge`, `buildingCountMax`, `tileSize` and `receiverCountMax`\.

#### Returns
[NodeBuildingTilesParameters](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeBuildingTilesParameters 'DiGi\.Node\.WebAPI\.Classes\.NodeBuildingTilesParameters')  
The parameters, or null when one is unknown, of another type or out of range, or `countyIds` is missing\.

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

<a name='DiGi.Node.WebAPI.Create.NodeDisputeEvidence(thisDiGi.Node.WebAPI.Classes.NodeSolarComparison,System.Guid,System.Guid,int)'></a>

## Create\.NodeDisputeEvidence\(this NodeSolarComparison, Guid, Guid, int\) Method

Writes down what the server's check found for one job, as it is added to the evidence of a disputed machine \(07 §6\)\.

```csharp
public static System.Text.Json.Nodes.JsonObject NodeDisputeEvidence(this DiGi.Node.WebAPI.Classes.NodeSolarComparison nodeSolarComparison, System.Guid workflowId, System.Guid jobId, int solverVersion);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Create.NodeDisputeEvidence(thisDiGi.Node.WebAPI.Classes.NodeSolarComparison,System.Guid,System.Guid,int).nodeSolarComparison'></a>

`nodeSolarComparison` [NodeSolarComparison](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeSolarComparison 'DiGi\.Node\.WebAPI\.Classes\.NodeSolarComparison')

What the comparison of the machine found\.

<a name='DiGi.Node.WebAPI.Create.NodeDisputeEvidence(thisDiGi.Node.WebAPI.Classes.NodeSolarComparison,System.Guid,System.Guid,int).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.WebAPI.Create.NodeDisputeEvidence(thisDiGi.Node.WebAPI.Classes.NodeSolarComparison,System.Guid,System.Guid,int).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The first job of the machine that differed\.

<a name='DiGi.Node.WebAPI.Create.NodeDisputeEvidence(thisDiGi.Node.WebAPI.Classes.NodeSolarComparison,System.Guid,System.Guid,int).solverVersion'></a>

`solverVersion` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The solver version of the check\.

#### Returns
[System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')  
The entry: the job, the number of values that could not be confirmed, and the first of them with both values and the limit\.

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

<a name='DiGi.Node.WebAPI.Create.NodeJobMeasures(System.Text.Json.Nodes.JsonNode)'></a>

## Create\.NodeJobMeasures\(JsonNode\) Method

Reads what a job really used from the body a machine sent \(04 §4, D126\)\. A measure never refuses a call: a value that is missing or unreadable is null, and the type named in the body is never used\.

```csharp
public static DiGi.Node.Classes.NodeJobMeasures? NodeJobMeasures(System.Text.Json.Nodes.JsonNode? jsonNode);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Create.NodeJobMeasures(System.Text.Json.Nodes.JsonNode).jsonNode'></a>

`jsonNode` [System\.Text\.Json\.Nodes\.JsonNode](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonnode 'System\.Text\.Json\.Nodes\.JsonNode')

The `Measures` part of the body, or null\.

#### Returns
[DiGi\.Node\.Classes\.NodeJobMeasures](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobmeasures 'DiGi\.Node\.Classes\.NodeJobMeasures')  
The measures, or null when the part is not an object\.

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

<a name='DiGi.Node.WebAPI.Create.NodeResultOverview(int,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.Dictionary_double,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationState__,System.DateTimeOffset,bool)'></a>

## Create\.NodeResultOverview\(int, IReadOnlyDictionary\<string,Dictionary\<double,BuildingSolarRadiationState\>\>, DateTimeOffset, bool\) Method

Counts the buildings of one county part by their state\. A building counts once, by the radius that needs the most\.

```csharp
public static DiGi.Node.Classes.NodeResultOverview? NodeResultOverview(int countyId, System.Collections.Generic.IReadOnlyDictionary<string,System.Collections.Generic.Dictionary<double,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationState>>? states, System.DateTimeOffset computedAt, bool isSharedDataWriter);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Create.NodeResultOverview(int,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.Dictionary_double,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationState__,System.DateTimeOffset,bool).countyId'></a>

`countyId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The id of the county part\.

<a name='DiGi.Node.WebAPI.Create.NodeResultOverview(int,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.Dictionary_double,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationState__,System.DateTimeOffset,bool).states'></a>

`states` [System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[DiGi\.GIS\.PostgreSQL\.Solar\.Enums\.BuildingSolarRadiationState](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.postgresql.solar.enums.buildingsolarradiationstate 'DiGi\.GIS\.PostgreSQL\.Solar\.Enums\.BuildingSolarRadiationState')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

The states by the reference of the building and the radius\.

<a name='DiGi.Node.WebAPI.Create.NodeResultOverview(int,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.Dictionary_double,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationState__,System.DateTimeOffset,bool).computedAt'></a>

`computedAt` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

When the comparison was made\.

<a name='DiGi.Node.WebAPI.Create.NodeResultOverview(int,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.Dictionary_double,DiGi.GIS.PostgreSQL.Solar.Enums.BuildingSolarRadiationState__,System.DateTimeOffset,bool).isSharedDataWriter'></a>

`isSharedDataWriter` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The answer whether results of a run of the caller are stored as shared results\.

#### Returns
[DiGi\.Node\.Classes\.NodeResultOverview](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.noderesultoverview 'DiGi\.Node\.Classes\.NodeResultOverview')  
The overview, or null without states\.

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

<a name='DiGi.Node.WebAPI.Create.NodeSettingErrorContentResult(DiGi.Node.Classes.NodeSettingDefinition,DiGi.Node.Enums.NodeSettingSource,DiGi.Node.PostgreSQL.Classes.NodeSettingChangeResult)'></a>

## Create\.NodeSettingErrorContentResult\(NodeSettingDefinition, NodeSettingSource, NodeSettingChangeResult\) Method

Creates the refusal for a change of a setting that was not stored, naming what is wrong: the range, the pair of settings that disagree, or the limit a user cannot loosen \(24 §6, §7\)\.

```csharp
public static DiGi.Node.WebAPI.Classes.NodeErrorContentResult? NodeSettingErrorContentResult(DiGi.Node.Classes.NodeSettingDefinition? nodeSettingDefinition, DiGi.Node.Enums.NodeSettingSource nodeSettingSource, DiGi.Node.PostgreSQL.Classes.NodeSettingChangeResult? nodeSettingChangeResult);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Create.NodeSettingErrorContentResult(DiGi.Node.Classes.NodeSettingDefinition,DiGi.Node.Enums.NodeSettingSource,DiGi.Node.PostgreSQL.Classes.NodeSettingChangeResult).nodeSettingDefinition'></a>

`nodeSettingDefinition` [DiGi\.Node\.Classes\.NodeSettingDefinition](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodesettingdefinition 'DiGi\.Node\.Classes\.NodeSettingDefinition')

The setting that was changed\.

<a name='DiGi.Node.WebAPI.Create.NodeSettingErrorContentResult(DiGi.Node.Classes.NodeSettingDefinition,DiGi.Node.Enums.NodeSettingSource,DiGi.Node.PostgreSQL.Classes.NodeSettingChangeResult).nodeSettingSource'></a>

`nodeSettingSource` [DiGi\.Node\.Enums\.NodeSettingSource](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodesettingsource 'DiGi\.Node\.Enums\.NodeSettingSource')

The level that was changed\.

<a name='DiGi.Node.WebAPI.Create.NodeSettingErrorContentResult(DiGi.Node.Classes.NodeSettingDefinition,DiGi.Node.Enums.NodeSettingSource,DiGi.Node.PostgreSQL.Classes.NodeSettingChangeResult).nodeSettingChangeResult'></a>

`nodeSettingChangeResult` [DiGi\.Node\.PostgreSQL\.Classes\.NodeSettingChangeResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodesettingchangeresult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeSettingChangeResult')

What became of the change\.

#### Returns
[NodeErrorContentResult](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeErrorContentResult 'DiGi\.Node\.WebAPI\.Classes\.NodeErrorContentResult')  
The refusal, or null when the change was stored, alone or after the delay\.

<a name='DiGi.Node.WebAPI.Create.NodeSolarSolveOptions(string)'></a>

## Create\.NodeSolarSolveOptions\(string\) Method

Reads from the parameters of a solve job the values that decide its results, so the server solves a sample with the same ones\. A parameter left out keeps the default of the solver, as on the machine\.

```csharp
public static DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions? NodeSolarSolveOptions(string? parametersJson);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Create.NodeSolarSolveOptions(string).parametersJson'></a>

`parametersJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The parameters the job was given, checked against the manifest of its script\.

#### Returns
[DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationSolveOptions](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.postgresql.solar.classes.buildingsolarradiationsolveoptions 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationSolveOptions')  
The options, or null when the parameters cannot be read\.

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

<a name='DiGi.Node.WebAPI.Create.NodeWorkflowDefinitions(string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_)'></a>

## Create\.NodeWorkflowDefinitions\(string, IEnumerable\<PackageKey\>\) Method

Reads the workflow definitions the service offers: every `*.json` file of the folder that a release key signed for this purpose \(18 §3\.2\)\. Any other file is logged and left out\.

```csharp
public static System.Collections.Generic.List<(DiGi.Node.Classes.NodeWorkflow NodeWorkflow,string Sha256)> NodeWorkflowDefinitions(string? directory, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.PackageKey>? packageKeys);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Create.NodeWorkflowDefinitions(string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder of the definitions, or null for none\.

<a name='DiGi.Node.WebAPI.Create.NodeWorkflowDefinitions(string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_).packageKeys'></a>

`packageKeys` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Node\.Classes\.PackageKey](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagekey 'DiGi\.Node\.Classes\.PackageKey')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The release keys the service trusts\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[DiGi\.Node\.Classes\.NodeWorkflow](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeworkflow 'DiGi\.Node\.Classes\.NodeWorkflow')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The definitions, each with the SHA\-256 of its signed text; of two with one name and version only the first\.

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

<a name='DiGi.Node.WebAPI.Modify.CloseNodeOperatorAlarmAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,string,System.Threading.CancellationToken)'></a>

## Modify\.CloseNodeOperatorAlarmAsync\(this NodePostgreSQLConverter, string, CancellationToken\) Method

Ends the open operator alarm of a key \(17 §3\.6, D92\), so that the condition may raise it again\.

It never fails the caller: an alarm that could not be ended is logged and answers false.

```csharp
public static System.Threading.Tasks.Task<bool> CloseNodeOperatorAlarmAsync(this DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter? nodePostgreSQLConverter, string? key, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Modify.CloseNodeOperatorAlarmAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,string,System.Threading.CancellationToken).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Modify.CloseNodeOperatorAlarmAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,string,System.Threading.CancellationToken).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

What the alarm is about, one of [DiGi\.Node\.Constants\.AlarmKey](https://learn.microsoft.com/en-us/dotnet/api/digi.node.constants.alarmkey 'DiGi\.Node\.Constants\.AlarmKey')\.

<a name='DiGi.Node.WebAPI.Modify.CloseNodeOperatorAlarmAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when an open alarm was ended; false when there was none or it could not be ended\.

<a name='DiGi.Node.WebAPI.Modify.CompareNodeSolarResults(thisDiGi.Node.WebAPI.Classes.NodeSolarComparison,DiGi.GIS.Classes.BuildingSolarRadiationResult,DiGi.GIS.Classes.BuildingSolarRadiationResult,DiGi.Node.WebAPI.Classes.NodeSolarTolerances)'></a>

## Modify\.CompareNodeSolarResults\(this NodeSolarComparison, BuildingSolarRadiationResult, BuildingSolarRadiationResult, NodeSolarTolerances\) Method

Compares the result of a machine for one building and radius with the server's own, and adds what it finds to the comparison of that machine \(07 §6\.2\)\.

```csharp
public static void CompareNodeSolarResults(this DiGi.Node.WebAPI.Classes.NodeSolarComparison nodeSolarComparison, DiGi.GIS.Classes.BuildingSolarRadiationResult buildingSolarRadiationResult_Node, DiGi.GIS.Classes.BuildingSolarRadiationResult? buildingSolarRadiationResult_Server, DiGi.Node.WebAPI.Classes.NodeSolarTolerances nodeSolarTolerances);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Modify.CompareNodeSolarResults(thisDiGi.Node.WebAPI.Classes.NodeSolarComparison,DiGi.GIS.Classes.BuildingSolarRadiationResult,DiGi.GIS.Classes.BuildingSolarRadiationResult,DiGi.Node.WebAPI.Classes.NodeSolarTolerances).nodeSolarComparison'></a>

`nodeSolarComparison` [NodeSolarComparison](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeSolarComparison 'DiGi\.Node\.WebAPI\.Classes\.NodeSolarComparison')

The comparison of the machine\.

<a name='DiGi.Node.WebAPI.Modify.CompareNodeSolarResults(thisDiGi.Node.WebAPI.Classes.NodeSolarComparison,DiGi.GIS.Classes.BuildingSolarRadiationResult,DiGi.GIS.Classes.BuildingSolarRadiationResult,DiGi.Node.WebAPI.Classes.NodeSolarTolerances).buildingSolarRadiationResult_Node'></a>

`buildingSolarRadiationResult_Node` [DiGi\.GIS\.Classes\.BuildingSolarRadiationResult](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.buildingsolarradiationresult 'DiGi\.GIS\.Classes\.BuildingSolarRadiationResult')

The result of the machine\.

<a name='DiGi.Node.WebAPI.Modify.CompareNodeSolarResults(thisDiGi.Node.WebAPI.Classes.NodeSolarComparison,DiGi.GIS.Classes.BuildingSolarRadiationResult,DiGi.GIS.Classes.BuildingSolarRadiationResult,DiGi.Node.WebAPI.Classes.NodeSolarTolerances).buildingSolarRadiationResult_Server'></a>

`buildingSolarRadiationResult_Server` [DiGi\.GIS\.Classes\.BuildingSolarRadiationResult](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.buildingsolarradiationresult 'DiGi\.GIS\.Classes\.BuildingSolarRadiationResult')

The result of the server, or null when the server's solve gave none\.

<a name='DiGi.Node.WebAPI.Modify.CompareNodeSolarResults(thisDiGi.Node.WebAPI.Classes.NodeSolarComparison,DiGi.GIS.Classes.BuildingSolarRadiationResult,DiGi.GIS.Classes.BuildingSolarRadiationResult,DiGi.Node.WebAPI.Classes.NodeSolarTolerances).nodeSolarTolerances'></a>

`nodeSolarTolerances` [NodeSolarTolerances](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeSolarTolerances 'DiGi\.Node\.WebAPI\.Classes\.NodeSolarTolerances')

The limits\.

<a name='DiGi.Node.WebAPI.Modify.DeleteNodeArtifactUploadDirectory(string,System.Guid)'></a>

## Modify\.DeleteNodeArtifactUploadDirectory\(string, Guid\) Method

Deletes the folder of an upload with everything in it\. What cannot be deleted now is left to the sweep\.

```csharp
public static bool DeleteNodeArtifactUploadDirectory(string directory, System.Guid uploadId);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Modify.DeleteNodeArtifactUploadDirectory(string,System.Guid).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder of the artifacts\.

<a name='DiGi.Node.WebAPI.Modify.DeleteNodeArtifactUploadDirectory(string,System.Guid).uploadId'></a>

`uploadId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The upload\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the folder is gone\.

<a name='DiGi.Node.WebAPI.Modify.InitializeAsync(thisMicrosoft.Extensions.DependencyInjection.IServiceCollection)'></a>

## Modify\.InitializeAsync\(this IServiceCollection\) Method

Registers the services of the DiGi Node web API: the settings of `Node.json` and `NodeAdmin.json`, the startup grace, the client address rule, the database converter and the timer of the sweeps\.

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

<a name='DiGi.Node.WebAPI.Modify.InsertNodeCannotStartEventsAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider,System.Threading.CancellationToken)'></a>

## Modify\.InsertNodeCannotStartEventsAsync\(this NodePostgreSQLConverter, NodeServiceState, NodeHeartbeatSignal, TimeProvider, CancellationToken\) Method

Tells the creator of each queued single job that has waited longer than their `notify.cannotStartMinutes` and that no machine could start, at most once an hour per job \(17 §3\.3, §7\.2\)\.

A machine could start it when the job may use it, the script is allowed on it and fits it, and it is not offline, paused or below the minimum version or Windows build. A busy machine counts: its job waits for its turn.

```csharp
public static System.Threading.Tasks.Task<int> InsertNodeCannotStartEventsAsync(this DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodeServiceState nodeServiceState, DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal nodeHeartbeatSignal, System.TimeProvider timeProvider, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Modify.InsertNodeCannotStartEventsAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider,System.Threading.CancellationToken).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Modify.InsertNodeCannotStartEventsAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider,System.Threading.CancellationToken).nodeServiceState'></a>

`nodeServiceState` [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState')

The settings of the running service\.

<a name='DiGi.Node.WebAPI.Modify.InsertNodeCannotStartEventsAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider,System.Threading.CancellationToken).nodeHeartbeatSignal'></a>

`nodeHeartbeatSignal` [NodeHeartbeatSignal](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal 'DiGi\.Node\.WebAPI\.Classes\.NodeHeartbeatSignal')

The held heartbeats, to read which machines are connected\.

<a name='DiGi.Node.WebAPI.Modify.InsertNodeCannotStartEventsAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider,System.Threading.CancellationToken).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock\.

<a name='DiGi.Node.WebAPI.Modify.InsertNodeCannotStartEventsAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of events written, or \-1 without a database or readable settings\.

<a name='DiGi.Node.WebAPI.Modify.InsertNodeWorkflowStuckEventsAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider,System.Threading.CancellationToken)'></a>

## Modify\.InsertNodeWorkflowStuckEventsAsync\(this NodePostgreSQLConverter, NodeServiceState, NodeHeartbeatSignal, TimeProvider, CancellationToken\) Method

Tells the owner of each running workflow that has been stuck for ten minutes: none of its jobs is on a machine and no machine could start one \(17 §3\.5\)\. It is told once, until the workflow moves again\.

```csharp
public static System.Threading.Tasks.Task<int> InsertNodeWorkflowStuckEventsAsync(this DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodeServiceState nodeServiceState, DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal nodeHeartbeatSignal, System.TimeProvider timeProvider, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Modify.InsertNodeWorkflowStuckEventsAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider,System.Threading.CancellationToken).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Modify.InsertNodeWorkflowStuckEventsAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider,System.Threading.CancellationToken).nodeServiceState'></a>

`nodeServiceState` [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState')

The settings of the running service\.

<a name='DiGi.Node.WebAPI.Modify.InsertNodeWorkflowStuckEventsAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider,System.Threading.CancellationToken).nodeHeartbeatSignal'></a>

`nodeHeartbeatSignal` [NodeHeartbeatSignal](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal 'DiGi\.Node\.WebAPI\.Classes\.NodeHeartbeatSignal')

The held heartbeats, to read which machines are connected\.

<a name='DiGi.Node.WebAPI.Modify.InsertNodeWorkflowStuckEventsAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider,System.Threading.CancellationToken).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock\.

<a name='DiGi.Node.WebAPI.Modify.InsertNodeWorkflowStuckEventsAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.TimeProvider,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of events written, or \-1 without a database or readable settings\.

<a name='DiGi.Node.WebAPI.Modify.JoinNodeArtifactPartsAsync(System.Collections.Generic.IEnumerable_string_,string,System.Threading.CancellationToken)'></a>

## Modify\.JoinNodeArtifactPartsAsync\(IEnumerable\<string\>, string, CancellationToken\) Method

Joins the parts of an upload into one file\. Joined gzip streams are a gzip file again \(RFC 1952 §2\.2\)\.

```csharp
public static System.Threading.Tasks.Task<(string StoredSha256,long StoredBytes)> JoinNodeArtifactPartsAsync(System.Collections.Generic.IEnumerable<string> paths, string path, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Modify.JoinNodeArtifactPartsAsync(System.Collections.Generic.IEnumerable_string_,string,System.Threading.CancellationToken).paths'></a>

`paths` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The files of the parts in their order\.

<a name='DiGi.Node.WebAPI.Modify.JoinNodeArtifactPartsAsync(System.Collections.Generic.IEnumerable_string_,string,System.Threading.CancellationToken).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file to write, which must not exist\.

<a name='DiGi.Node.WebAPI.Modify.JoinNodeArtifactPartsAsync(System.Collections.Generic.IEnumerable_string_,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The SHA\-256 and the size of the joined file\.

<a name='DiGi.Node.WebAPI.Modify.MeasureNodeStorageAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,System.Threading.CancellationToken)'></a>

## Modify\.MeasureNodeStorageAsync\(this NodePostgreSQLConverter, NodeServiceState, NodeArtifactDisk, List\<NodeSettingResult\>, CancellationToken\) Method

Measures the room for artifacts \(18 §4\.6\) and keeps the answer in the state of the service, where a claim reads it\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.Enums.NodeStorageState> MeasureNodeStorageAsync(this DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodeServiceState nodeServiceState, DiGi.Node.WebAPI.Classes.NodeArtifactDisk nodeArtifactDisk, System.Collections.Generic.List<DiGi.Node.Classes.NodeSettingResult>? nodeSettingResults, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Modify.MeasureNodeStorageAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,System.Threading.CancellationToken).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Modify.MeasureNodeStorageAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,System.Threading.CancellationToken).nodeServiceState'></a>

`nodeServiceState` [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState')

The settings of the running service\.

<a name='DiGi.Node.WebAPI.Modify.MeasureNodeStorageAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,System.Threading.CancellationToken).nodeArtifactDisk'></a>

`nodeArtifactDisk` [NodeArtifactDisk](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeArtifactDisk 'DiGi\.Node\.WebAPI\.Classes\.NodeArtifactDisk')

The measure of the disk\.

<a name='DiGi.Node.WebAPI.Modify.MeasureNodeStorageAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,System.Threading.CancellationToken).nodeSettingResults'></a>

`nodeSettingResults` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeSettingResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodesettingresult 'DiGi\.Node\.Classes\.NodeSettingResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

The settings of the service, or null\.

<a name='DiGi.Node.WebAPI.Modify.MeasureNodeStorageAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Enums\.NodeStorageState](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodestoragestate 'DiGi\.Node\.Enums\.NodeStorageState')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The state, or Undefined without a folder or when the disk or the database gives no answer; the state kept before stays then\.

<a name='DiGi.Node.WebAPI.Modify.RaiseNodeOperatorAlarmAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Interfaces.IUserDirectory,System.Collections.Generic.IEnumerable_int_,string,DiGi.Node.Enums.NodeEventSeverity,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## Modify\.RaiseNodeOperatorAlarmAsync\(this NodePostgreSQLConverter, IUserDirectory, IEnumerable\<int\>, string, NodeEventSeverity, JsonObject, CancellationToken\) Method

Raises an operator alarm \(17 §3\.6, D92\) and tells the accounts of `OperatorUserIds` in the bell\. It is raised once and again only after it was over; with no operator accounts the alarm is stored and only the server log tells it\.

It never fails the caller: an alarm that could not be written, because the database or the accounts do not answer, is logged and answers false. A request that raises an alarm should not wait for it, so the callers start it in the background.

```csharp
public static System.Threading.Tasks.Task<bool> RaiseNodeOperatorAlarmAsync(this DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter? nodePostgreSQLConverter, DiGi.Node.Interfaces.IUserDirectory? userDirectory, System.Collections.Generic.IEnumerable<int>? operatorUserIds, string? key, DiGi.Node.Enums.NodeEventSeverity nodeEventSeverity, System.Text.Json.Nodes.JsonObject? data, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Modify.RaiseNodeOperatorAlarmAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Interfaces.IUserDirectory,System.Collections.Generic.IEnumerable_int_,string,DiGi.Node.Enums.NodeEventSeverity,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Modify.RaiseNodeOperatorAlarmAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Interfaces.IUserDirectory,System.Collections.Generic.IEnumerable_int_,string,DiGi.Node.Enums.NodeEventSeverity,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).userDirectory'></a>

`userDirectory` [DiGi\.Node\.Interfaces\.IUserDirectory](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.iuserdirectory 'DiGi\.Node\.Interfaces\.IUserDirectory')

The accounts of the platform, to copy the address of an operator into its event; null on a host without the user extension, and the event is then written without the copy\.

<a name='DiGi.Node.WebAPI.Modify.RaiseNodeOperatorAlarmAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Interfaces.IUserDirectory,System.Collections.Generic.IEnumerable_int_,string,DiGi.Node.Enums.NodeEventSeverity,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).operatorUserIds'></a>

`operatorUserIds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The accounts that are told, `OperatorUserIds` of `Node.json`; null or empty for nobody\.

<a name='DiGi.Node.WebAPI.Modify.RaiseNodeOperatorAlarmAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Interfaces.IUserDirectory,System.Collections.Generic.IEnumerable_int_,string,DiGi.Node.Enums.NodeEventSeverity,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

What the alarm is about, one of [DiGi\.Node\.Constants\.AlarmKey](https://learn.microsoft.com/en-us/dotnet/api/digi.node.constants.alarmkey 'DiGi\.Node\.Constants\.AlarmKey')\.

<a name='DiGi.Node.WebAPI.Modify.RaiseNodeOperatorAlarmAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Interfaces.IUserDirectory,System.Collections.Generic.IEnumerable_int_,string,DiGi.Node.Enums.NodeEventSeverity,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).nodeEventSeverity'></a>

`nodeEventSeverity` [DiGi\.Node\.Enums\.NodeEventSeverity](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventseverity 'DiGi\.Node\.Enums\.NodeEventSeverity')

How important the alarm is\.

<a name='DiGi.Node.WebAPI.Modify.RaiseNodeOperatorAlarmAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Interfaces.IUserDirectory,System.Collections.Generic.IEnumerable_int_,string,DiGi.Node.Enums.NodeEventSeverity,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).data'></a>

`data` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The data of the alarm: `alarm` \(its text\) and the name of the machine or step, never a job's input, result or log, and no secret\.

<a name='DiGi.Node.WebAPI.Modify.RaiseNodeOperatorAlarmAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Interfaces.IUserDirectory,System.Collections.Generic.IEnumerable_int_,string,DiGi.Node.Enums.NodeEventSeverity,System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the alarm was raised now; false when it is open already, when its data is not allowed, or when it could not be written\.

<a name='DiGi.Node.WebAPI.Modify.ReceiveNodeArtifactPartAsync(thisSystem.IO.Stream,string,int,long,long,System.Threading.CancellationToken)'></a>

## Modify\.ReceiveNodeArtifactPartAsync\(this Stream, string, int, long, long, CancellationToken\) Method

Receives one part of an upload into a file and unpacks it on the way through one small buffer, keeping none of the unpacked bytes \(18 §4\.2\)\. It stops at the first limit it passes, so a gzip bomb takes no more than its compressed size\.

A part must be one complete gzip stream. .NET reads a stream that is cut off without an error, so the size at its end is compared with what was unpacked.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.WebAPI.Classes.NodeArtifactPartReceipt> ReceiveNodeArtifactPartAsync(this System.IO.Stream stream, string path, int number, long maxStoredBytes, long maxContentBytes, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Modify.ReceiveNodeArtifactPartAsync(thisSystem.IO.Stream,string,int,long,long,System.Threading.CancellationToken).stream'></a>

`stream` [System\.IO\.Stream](https://learn.microsoft.com/en-us/dotnet/api/system.io.stream 'System\.IO\.Stream')

The body of the request\.

<a name='DiGi.Node.WebAPI.Modify.ReceiveNodeArtifactPartAsync(thisSystem.IO.Stream,string,int,long,long,System.Threading.CancellationToken).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file to write, which must not exist\. The caller deletes it when the part is refused\.

<a name='DiGi.Node.WebAPI.Modify.ReceiveNodeArtifactPartAsync(thisSystem.IO.Stream,string,int,long,long,System.Threading.CancellationToken).number'></a>

`number` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of the part\.

<a name='DiGi.Node.WebAPI.Modify.ReceiveNodeArtifactPartAsync(thisSystem.IO.Stream,string,int,long,long,System.Threading.CancellationToken).maxStoredBytes'></a>

`maxStoredBytes` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The most compressed bytes that are taken\.

<a name='DiGi.Node.WebAPI.Modify.ReceiveNodeArtifactPartAsync(thisSystem.IO.Stream,string,int,long,long,System.Threading.CancellationToken).maxContentBytes'></a>

`maxContentBytes` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The most unpacked bytes that are taken\.

<a name='DiGi.Node.WebAPI.Modify.ReceiveNodeArtifactPartAsync(thisSystem.IO.Stream,string,int,long,long,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeArtifactPartReceipt](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeArtifactPartReceipt 'DiGi\.Node\.WebAPI\.Classes\.NodeArtifactPartReceipt')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The part, or why it was refused\.

<a name='DiGi.Node.WebAPI.Modify.RunNodeSweepAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeSweepState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.INodeMailSender,DiGi.Node.Interfaces.IUserDirectory,System.TimeProvider,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,System.Threading.CancellationToken)'></a>

## Modify\.RunNodeSweepAsync\(this NodePostgreSQLConverter, NodeServiceState, NodeSweepState, NodeHeartbeatSignal, INodeMailSender, IUserDirectory, TimeProvider, NodeServerStepQueue, NodeArtifactDisk, CancellationToken\) Method

Runs one pass of the timer \(17 §7\.2\): old script versions, the sweeps of 05 §4 for everybody, lapsed keys and the events only time causes, the pending mail, the running workflows, once a day the account reconciliation, unused machines and retention, and the unfinished uploads\.

Only one pass runs at a time, also across hosts. While the node features are off only the daily work and the clean-up of uploads run. In the startup grace no lease and no window ends and no machine is told about. While everything is stopped nobody is told that a job cannot start or waits, or that a workflow is stuck.

```csharp
public static System.Threading.Tasks.Task<bool> RunNodeSweepAsync(this DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodeServiceState nodeServiceState, DiGi.Node.WebAPI.Classes.NodeSweepState nodeSweepState, DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal nodeHeartbeatSignal, DiGi.Node.Interfaces.INodeMailSender nodeMailSender, DiGi.Node.Interfaces.IUserDirectory? userDirectory, System.TimeProvider timeProvider, DiGi.Node.WebAPI.Classes.NodeServerStepQueue nodeServerStepQueue, DiGi.Node.WebAPI.Classes.NodeArtifactDisk? nodeArtifactDisk=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Modify.RunNodeSweepAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeSweepState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.INodeMailSender,DiGi.Node.Interfaces.IUserDirectory,System.TimeProvider,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,System.Threading.CancellationToken).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Modify.RunNodeSweepAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeSweepState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.INodeMailSender,DiGi.Node.Interfaces.IUserDirectory,System.TimeProvider,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,System.Threading.CancellationToken).nodeServiceState'></a>

`nodeServiceState` [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState')

The settings of the running service\.

<a name='DiGi.Node.WebAPI.Modify.RunNodeSweepAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeSweepState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.INodeMailSender,DiGi.Node.Interfaces.IUserDirectory,System.TimeProvider,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,System.Threading.CancellationToken).nodeSweepState'></a>

`nodeSweepState` [NodeSweepState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeSweepState 'DiGi\.Node\.WebAPI\.Classes\.NodeSweepState')

Where the times of the passes are kept\.

<a name='DiGi.Node.WebAPI.Modify.RunNodeSweepAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeSweepState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.INodeMailSender,DiGi.Node.Interfaces.IUserDirectory,System.TimeProvider,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,System.Threading.CancellationToken).nodeHeartbeatSignal'></a>

`nodeHeartbeatSignal` [NodeHeartbeatSignal](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal 'DiGi\.Node\.WebAPI\.Classes\.NodeHeartbeatSignal')

The held heartbeats, to read which machines are connected\.

<a name='DiGi.Node.WebAPI.Modify.RunNodeSweepAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeSweepState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.INodeMailSender,DiGi.Node.Interfaces.IUserDirectory,System.TimeProvider,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,System.Threading.CancellationToken).nodeMailSender'></a>

`nodeMailSender` [DiGi\.Node\.Interfaces\.INodeMailSender](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.inodemailsender 'DiGi\.Node\.Interfaces\.INodeMailSender')

The seam to the mail queue\.

<a name='DiGi.Node.WebAPI.Modify.RunNodeSweepAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeSweepState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.INodeMailSender,DiGi.Node.Interfaces.IUserDirectory,System.TimeProvider,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,System.Threading.CancellationToken).userDirectory'></a>

`userDirectory` [DiGi\.Node\.Interfaces\.IUserDirectory](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.iuserdirectory 'DiGi\.Node\.Interfaces\.IUserDirectory')

The accounts of the platform, or null; without it no account is reconciled\.

<a name='DiGi.Node.WebAPI.Modify.RunNodeSweepAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeSweepState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.INodeMailSender,DiGi.Node.Interfaces.IUserDirectory,System.TimeProvider,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,System.Threading.CancellationToken).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock\.

<a name='DiGi.Node.WebAPI.Modify.RunNodeSweepAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeSweepState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.INodeMailSender,DiGi.Node.Interfaces.IUserDirectory,System.TimeProvider,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,System.Threading.CancellationToken).nodeServerStepQueue'></a>

`nodeServerStepQueue` [NodeServerStepQueue](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServerStepQueue 'DiGi\.Node\.WebAPI\.Classes\.NodeServerStepQueue')

Where the steps wait that the server itself runs\.

<a name='DiGi.Node.WebAPI.Modify.RunNodeSweepAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeSweepState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.INodeMailSender,DiGi.Node.Interfaces.IUserDirectory,System.TimeProvider,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,System.Threading.CancellationToken).nodeArtifactDisk'></a>

`nodeArtifactDisk` [NodeArtifactDisk](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeArtifactDisk 'DiGi\.Node\.WebAPI\.Classes\.NodeArtifactDisk')

The measure of the disk the artifacts lie on, or null to leave the state of the storage as it is\.

<a name='DiGi.Node.WebAPI.Modify.RunNodeSweepAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeSweepState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.Interfaces.INodeMailSender,DiGi.Node.Interfaces.IUserDirectory,System.TimeProvider,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the pass finished; false when another pass runs or the database is not available\.

<a name='DiGi.Node.WebAPI.Modify.RunNodeWorkflowAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,System.TimeProvider,System.Guid,System.Threading.CancellationToken)'></a>

## Modify\.RunNodeWorkflowAsync\(this NodePostgreSQLConverter, NodeServiceState, NodeHeartbeatSignal, NodeServerStepQueue, TimeProvider, Guid, CancellationToken\) Method

Brings one workflow as far as it can go now \(18 §5\.3\): it takes the collections apart that its steps run over, lets the database make the jobs, and wakes the machines that may take or must stop them\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.Enums.NodeWorkflowStatus> RunNodeWorkflowAsync(this DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodeServiceState nodeServiceState, DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal nodeHeartbeatSignal, DiGi.Node.WebAPI.Classes.NodeServerStepQueue nodeServerStepQueue, System.TimeProvider timeProvider, System.Guid workflowId, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Modify.RunNodeWorkflowAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,System.TimeProvider,System.Guid,System.Threading.CancellationToken).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Modify.RunNodeWorkflowAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,System.TimeProvider,System.Guid,System.Threading.CancellationToken).nodeServiceState'></a>

`nodeServiceState` [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState')

The settings of the running service\.

<a name='DiGi.Node.WebAPI.Modify.RunNodeWorkflowAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,System.TimeProvider,System.Guid,System.Threading.CancellationToken).nodeHeartbeatSignal'></a>

`nodeHeartbeatSignal` [NodeHeartbeatSignal](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal 'DiGi\.Node\.WebAPI\.Classes\.NodeHeartbeatSignal')

The held heartbeats\.

<a name='DiGi.Node.WebAPI.Modify.RunNodeWorkflowAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,System.TimeProvider,System.Guid,System.Threading.CancellationToken).nodeServerStepQueue'></a>

`nodeServerStepQueue` [NodeServerStepQueue](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServerStepQueue 'DiGi\.Node\.WebAPI\.Classes\.NodeServerStepQueue')

Where the steps wait that the server itself runs\.

<a name='DiGi.Node.WebAPI.Modify.RunNodeWorkflowAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,System.TimeProvider,System.Guid,System.Threading.CancellationToken).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock\.

<a name='DiGi.Node.WebAPI.Modify.RunNodeWorkflowAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,System.TimeProvider,System.Guid,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.WebAPI.Modify.RunNodeWorkflowAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,DiGi.Node.WebAPI.Classes.NodeServerStepQueue,System.TimeProvider,System.Guid,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Enums\.NodeWorkflowStatus](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeworkflowstatus 'DiGi\.Node\.Enums\.NodeWorkflowStatus')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The status of the workflow after it; Undefined when nothing could be done, for example while the service is off\.

<a name='DiGi.Node.WebAPI.Modify.SplitNodeArtifactAsync(string,string,System.Threading.CancellationToken)'></a>

## Modify\.SplitNodeArtifactAsync\(string, string, CancellationToken\) Method

Takes a stored collection of objects apart: each element becomes an artifact of one element with exactly the text it has in the collection, so an equal element has the same id in every collection \(18 §4\.1, §5\.2\)\.

The elements are read as text, one at a time. No type is looked up and no object is made.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.PostgreSQL.Classes.NodeWorkflowElement>?> SplitNodeArtifactAsync(string? path, string directory, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Modify.SplitNodeArtifactAsync(string,string,System.Threading.CancellationToken).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file of the collection\.

<a name='DiGi.Node.WebAPI.Modify.SplitNodeArtifactAsync(string,string,System.Threading.CancellationToken).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder to write the elements to\. It is made when it is missing\.

<a name='DiGi.Node.WebAPI.Modify.SplitNodeArtifactAsync(string,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.PostgreSQL\.Classes\.NodeWorkflowElement](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodeworkflowelement 'DiGi\.Node\.PostgreSQL\.Classes\.NodeWorkflowElement')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The elements in their order, equal ones each time; null when the file is gone or cannot be read as a collection\.

<a name='DiGi.Node.WebAPI.Modify.StoreNodeArtifactAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.Node.WebAPI.Classes.NodeServerStepContext,DiGi.Core.Interfaces.ISerializableObject,System.Collections.Generic.IEnumerable_string_,System.Threading.CancellationToken)'></a>

## Modify\.StoreNodeArtifactAsync\(this NodePostgreSQLConverter, NodeServiceState, NodeArtifactDisk, NodeServerStepContext, ISerializableObject, IEnumerable\<string\>, CancellationToken\) Method

Stores one object that a step of the server made as an artifact of the account \(18 §4\), for a workflow that is running\.

It goes the way of every upload: the quota of the account, the room on the disk, the check of the types and the commit are the same. The same object gives the same artifact, so a step that starts again after a restart stores nothing twice.

```csharp
public static System.Threading.Tasks.Task<(string? Sha256,DiGi.Node.Enums.NodeJobReason Reason)> StoreNodeArtifactAsync(this DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodeServiceState nodeServiceState, DiGi.Node.WebAPI.Classes.NodeArtifactDisk nodeArtifactDisk, DiGi.Node.WebAPI.Classes.NodeServerStepContext nodeServerStepContext, DiGi.Core.Interfaces.ISerializableObject serializableObject, System.Collections.Generic.IEnumerable<string> typeNames_Closure, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Modify.StoreNodeArtifactAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.Node.WebAPI.Classes.NodeServerStepContext,DiGi.Core.Interfaces.ISerializableObject,System.Collections.Generic.IEnumerable_string_,System.Threading.CancellationToken).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Modify.StoreNodeArtifactAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.Node.WebAPI.Classes.NodeServerStepContext,DiGi.Core.Interfaces.ISerializableObject,System.Collections.Generic.IEnumerable_string_,System.Threading.CancellationToken).nodeServiceState'></a>

`nodeServiceState` [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState')

The settings of the running service\.

<a name='DiGi.Node.WebAPI.Modify.StoreNodeArtifactAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.Node.WebAPI.Classes.NodeServerStepContext,DiGi.Core.Interfaces.ISerializableObject,System.Collections.Generic.IEnumerable_string_,System.Threading.CancellationToken).nodeArtifactDisk'></a>

`nodeArtifactDisk` [NodeArtifactDisk](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeArtifactDisk 'DiGi\.Node\.WebAPI\.Classes\.NodeArtifactDisk')

The measure of the disk\.

<a name='DiGi.Node.WebAPI.Modify.StoreNodeArtifactAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.Node.WebAPI.Classes.NodeServerStepContext,DiGi.Core.Interfaces.ISerializableObject,System.Collections.Generic.IEnumerable_string_,System.Threading.CancellationToken).nodeServerStepContext'></a>

`nodeServerStepContext` [NodeServerStepContext](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServerStepContext 'DiGi\.Node\.WebAPI\.Classes\.NodeServerStepContext')

The step that made the object, for the account and the workflow\.

<a name='DiGi.Node.WebAPI.Modify.StoreNodeArtifactAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.Node.WebAPI.Classes.NodeServerStepContext,DiGi.Core.Interfaces.ISerializableObject,System.Collections.Generic.IEnumerable_string_,System.Threading.CancellationToken).serializableObject'></a>

`serializableObject` [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')

The object\.

<a name='DiGi.Node.WebAPI.Modify.StoreNodeArtifactAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.Node.WebAPI.Classes.NodeServerStepContext,DiGi.Core.Interfaces.ISerializableObject,System.Collections.Generic.IEnumerable_string_,System.Threading.CancellationToken).typeNames_Closure'></a>

`typeNames_Closure` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The full names of the types that may stand inside the object\.

<a name='DiGi.Node.WebAPI.Modify.StoreNodeArtifactAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeArtifactDisk,DiGi.Node.WebAPI.Classes.NodeServerStepContext,DiGi.Core.Interfaces.ISerializableObject,System.Collections.Generic.IEnumerable_string_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[DiGi\.Node\.Enums\.NodeJobReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobreason 'DiGi\.Node\.Enums\.NodeJobReason')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The id of the artifact, or null with the reason for the end of the workflow\.

#### Exceptions

[System\.InvalidOperationException](https://learn.microsoft.com/en-us/dotnet/api/system.invalidoperationexception 'System\.InvalidOperationException')  
The artifact could not be stored although the account may store it: no folder or no room on the disk, too many unfinished uploads, or a content that breaks a rule of the artifacts\.

<a name='DiGi.Node.WebAPI.Modify.SweepNodeArtifactsAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,string,bool,System.Threading.CancellationToken)'></a>

## Modify\.SweepNodeArtifactsAsync\(this NodePostgreSQLConverter, string, bool, CancellationToken\) Method

Deletes the artifacts whose time is over: first the hold of each account, then the files nobody holds any more \(18 §4\.3\)\. Nothing goes before its time, also when space is short\.

```csharp
public static System.Threading.Tasks.Task<int> SweepNodeArtifactsAsync(this DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, string? directory, bool isFull, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Modify.SweepNodeArtifactsAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,string,bool,System.Threading.CancellationToken).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Modify.SweepNodeArtifactsAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,string,bool,System.Threading.CancellationToken).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder of the artifacts, or null when none is configured; no file and no artifact is deleted then\.

<a name='DiGi.Node.WebAPI.Modify.SweepNodeArtifactsAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,string,bool,System.Threading.CancellationToken).isFull'></a>

`isFull` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True for the daily work: every date is reckoned anew and every folder is looked through, also for files without a row\.

<a name='DiGi.Node.WebAPI.Modify.SweepNodeArtifactsAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,string,bool,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of artifacts deleted\.

<a name='DiGi.Node.WebAPI.Modify.SweepNodeArtifactUploadsAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,string,System.Threading.CancellationToken)'></a>

## Modify\.SweepNodeArtifactUploadsAsync\(this NodePostgreSQLConverter, string, CancellationToken\) Method

Deletes the uploads nobody finishes any more, and then every folder of an upload that has no unfinished row: of those just deleted, of a deleted account \(05 §1\.2\) and what a stopped server left behind \(18 §4\.2\)\.

```csharp
public static System.Threading.Tasks.Task<int> SweepNodeArtifactUploadsAsync(this DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, string? directory, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Modify.SweepNodeArtifactUploadsAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,string,System.Threading.CancellationToken).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Modify.SweepNodeArtifactUploadsAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,string,System.Threading.CancellationToken).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder of the artifacts, or null when none is configured; the rows are deleted then, too\.

<a name='DiGi.Node.WebAPI.Modify.SweepNodeArtifactUploadsAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of deleted folders; none when the rows could not be read\.

<a name='DiGi.Node.WebAPI.Modify.WakeAfterAsync(thisDiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.Collections.Generic.IReadOnlyList_System.Guid_,System.TimeSpan,System.TimeProvider,System.Threading.CancellationToken)'></a>

## Modify\.WakeAfterAsync\(this NodeHeartbeatSignal, IReadOnlyList\<Guid\>, TimeSpan, TimeProvider, CancellationToken\) Method

Wakes the held heartbeats of several machines after a delay: the machines a head start kept out of a job are woken when it ends \(04 §3\.4\)\.

Kept in memory only: a restart that loses the wake costs one poll, as the next heartbeat finds the job.

```csharp
public static System.Threading.Tasks.Task WakeAfterAsync(this DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal? nodeHeartbeatSignal, System.Collections.Generic.IReadOnlyList<System.Guid>? nodeIds, System.TimeSpan delay, System.TimeProvider? timeProvider=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Modify.WakeAfterAsync(thisDiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.Collections.Generic.IReadOnlyList_System.Guid_,System.TimeSpan,System.TimeProvider,System.Threading.CancellationToken).nodeHeartbeatSignal'></a>

`nodeHeartbeatSignal` [NodeHeartbeatSignal](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal 'DiGi\.Node\.WebAPI\.Classes\.NodeHeartbeatSignal')

The signal of the held heartbeats\.

<a name='DiGi.Node.WebAPI.Modify.WakeAfterAsync(thisDiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.Collections.Generic.IReadOnlyList_System.Guid_,System.TimeSpan,System.TimeProvider,System.Threading.CancellationToken).nodeIds'></a>

`nodeIds` [System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

The machines to wake\.

<a name='DiGi.Node.WebAPI.Modify.WakeAfterAsync(thisDiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.Collections.Generic.IReadOnlyList_System.Guid_,System.TimeSpan,System.TimeProvider,System.Threading.CancellationToken).delay'></a>

`delay` [System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

How long to wait first\.

<a name='DiGi.Node.WebAPI.Modify.WakeAfterAsync(thisDiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.Collections.Generic.IReadOnlyList_System.Guid_,System.TimeSpan,System.TimeProvider,System.Threading.CancellationToken).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock the delay is measured by\.

<a name='DiGi.Node.WebAPI.Modify.WakeAfterAsync(thisDiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.Collections.Generic.IReadOnlyList_System.Guid_,System.TimeSpan,System.TimeProvider,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that drops the wake\.

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')  
A task that completes when the machines are woken\.

<a name='DiGi.Node.WebAPI.Query'></a>

## Query Class

```csharp
public static class Query
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Query
### Methods

<a name='DiGi.Node.WebAPI.Query.ArtifactPath(string,string)'></a>

## Query\.ArtifactPath\(string, string\) Method

Gets the path of the file of an artifact: its id, in a folder of the first two digits \(18 §4\.2\)\.

```csharp
public static string? ArtifactPath(string? directory, string? sha256);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.ArtifactPath(string,string).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder of the artifacts\.

<a name='DiGi.Node.WebAPI.Query.ArtifactPath(string,string).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The id of the artifact\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The path, or null without a folder or for a text that is no id\. No other text of a request ever reaches a path\.

<a name='DiGi.Node.WebAPI.Query.ArtifactsDirectory(string,string)'></a>

## Query\.ArtifactsDirectory\(string, string\) Method

Gets the full path of the folder of the artifacts\. A relative folder is resolved against the folder of the extension\.

```csharp
public static string? ArtifactsDirectory(string? directory, string? artifactsDirectory);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.ArtifactsDirectory(string,string).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder of the extension, or null for the current folder\.

<a name='DiGi.Node.WebAPI.Query.ArtifactsDirectory(string,string).artifactsDirectory'></a>

`artifactsDirectory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder of the artifacts, from `Node.json`\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The full path, or null when no folder is configured\.

<a name='DiGi.Node.WebAPI.Query.ArtifactUploadDirectory(string,System.Nullable_System.Guid_)'></a>

## Query\.ArtifactUploadDirectory\(string, Nullable\<Guid\>\) Method

Gets the folder that holds the parts of an unfinished upload\.

```csharp
public static string ArtifactUploadDirectory(string directory, System.Nullable<System.Guid> uploadId=null);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.ArtifactUploadDirectory(string,System.Nullable_System.Guid_).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder of the artifacts\.

<a name='DiGi.Node.WebAPI.Query.ArtifactUploadDirectory(string,System.Nullable_System.Guid_).uploadId'></a>

`uploadId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The upload, or null for the folder of all uploads\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The path\.

<a name='DiGi.Node.WebAPI.Query.CanStartNodePackage(thisSystem.Collections.Generic.IEnumerable_DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult_,DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.List_System.Guid_,DiGi.Node.Classes.NodeStatusOptions,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.DateTimeOffset)'></a>

## Query\.CanStartNodePackage\(this IEnumerable\<NodeUserMachineResult\>, PackageManifest, NodeJobTarget, Nullable\<Guid\>, List\<Guid\>, NodeStatusOptions, NodeHeartbeatSignal, DateTimeOffset\) Method

Tells whether one of the machines could start a script: it is one the choice of machine names, the script is allowed on it and fits it, and it is not offline, paused or below the minimum version or Windows build\. A busy machine counts, because its job waits for its turn\.

```csharp
public static bool CanStartNodePackage(this System.Collections.Generic.IEnumerable<DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult> nodeUserMachineResults, DiGi.Node.Classes.PackageManifest? packageManifest, DiGi.Node.Enums.NodeJobTarget nodeJobTarget, System.Nullable<System.Guid> nodeId, System.Collections.Generic.List<System.Guid>? allowedNodeIds, DiGi.Node.Classes.NodeStatusOptions nodeStatusOptions, DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal nodeHeartbeatSignal, System.DateTimeOffset dateTimeOffset);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.CanStartNodePackage(thisSystem.Collections.Generic.IEnumerable_DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult_,DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.List_System.Guid_,DiGi.Node.Classes.NodeStatusOptions,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.DateTimeOffset).nodeUserMachineResults'></a>

`nodeUserMachineResults` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Node\.PostgreSQL\.Classes\.NodeUserMachineResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodeusermachineresult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeUserMachineResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The machines the account can use\.

<a name='DiGi.Node.WebAPI.Query.CanStartNodePackage(thisSystem.Collections.Generic.IEnumerable_DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult_,DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.List_System.Guid_,DiGi.Node.Classes.NodeStatusOptions,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.DateTimeOffset).packageManifest'></a>

`packageManifest` [DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')

The manifest of the script\.

<a name='DiGi.Node.WebAPI.Query.CanStartNodePackage(thisSystem.Collections.Generic.IEnumerable_DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult_,DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.List_System.Guid_,DiGi.Node.Classes.NodeStatusOptions,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.DateTimeOffset).nodeJobTarget'></a>

`nodeJobTarget` [DiGi\.Node\.Enums\.NodeJobTarget](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobtarget 'DiGi\.Node\.Enums\.NodeJobTarget')

The choice of machine\.

<a name='DiGi.Node.WebAPI.Query.CanStartNodePackage(thisSystem.Collections.Generic.IEnumerable_DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult_,DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.List_System.Guid_,DiGi.Node.Classes.NodeStatusOptions,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.DateTimeOffset).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The named machine, or null\.

<a name='DiGi.Node.WebAPI.Query.CanStartNodePackage(thisSystem.Collections.Generic.IEnumerable_DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult_,DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.List_System.Guid_,DiGi.Node.Classes.NodeStatusOptions,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.DateTimeOffset).allowedNodeIds'></a>

`allowedNodeIds` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

The machines the job may run on, or null for any\.

<a name='DiGi.Node.WebAPI.Query.CanStartNodePackage(thisSystem.Collections.Generic.IEnumerable_DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult_,DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.List_System.Guid_,DiGi.Node.Classes.NodeStatusOptions,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.DateTimeOffset).nodeStatusOptions'></a>

`nodeStatusOptions` [DiGi\.Node\.Classes\.NodeStatusOptions](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodestatusoptions 'DiGi\.Node\.Classes\.NodeStatusOptions')

What the status of a machine depends on\.

<a name='DiGi.Node.WebAPI.Query.CanStartNodePackage(thisSystem.Collections.Generic.IEnumerable_DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult_,DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.List_System.Guid_,DiGi.Node.Classes.NodeStatusOptions,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.DateTimeOffset).nodeHeartbeatSignal'></a>

`nodeHeartbeatSignal` [NodeHeartbeatSignal](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal 'DiGi\.Node\.WebAPI\.Classes\.NodeHeartbeatSignal')

The held heartbeats, to read which machines are connected\.

<a name='DiGi.Node.WebAPI.Query.CanStartNodePackage(thisSystem.Collections.Generic.IEnumerable_DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult_,DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.List_System.Guid_,DiGi.Node.Classes.NodeStatusOptions,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.DateTimeOffset).dateTimeOffset'></a>

`dateTimeOffset` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

The time now\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when a machine could start it\.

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

<a name='DiGi.Node.WebAPI.Query.IsAuthorized(thisDiGi.Node.WebAPI.Classes.NodeAdminConfiguration,string)'></a>

## Query\.IsAuthorized\(this NodeAdminConfiguration, string\) Method

Checks the `key` header of an operator route against the key of `NodeAdmin.json` \(`Coding - WebAPI Simple Authorization.md`\)\.

Fails closed: a missing configuration, [Enabled](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeAdminConfiguration.Enabled 'DiGi\.Node\.WebAPI\.Classes\.NodeAdminConfiguration\.Enabled') off, a blank configured key and a blank or different supplied key all deny. `Enabled` off means "no key check configured", never "let everybody in". The comparison takes the same time whatever part of the key matches, and neither key is logged.

```csharp
public static bool IsAuthorized(this DiGi.Node.WebAPI.Classes.NodeAdminConfiguration? nodeAdminConfiguration, string? key);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.IsAuthorized(thisDiGi.Node.WebAPI.Classes.NodeAdminConfiguration,string).nodeAdminConfiguration'></a>

`nodeAdminConfiguration` [NodeAdminConfiguration](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeAdminConfiguration 'DiGi\.Node\.WebAPI\.Classes\.NodeAdminConfiguration')

The configuration of the operator routes\.

<a name='DiGi.Node.WebAPI.Query.IsAuthorized(thisDiGi.Node.WebAPI.Classes.NodeAdminConfiguration,string).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The value of the `key` header, or null when the request has none\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True only for an enabled configuration and an exact match of the key\.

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

<a name='DiGi.Node.WebAPI.Query.IsNodePackageAllowed(thisDiGi.Node.PostgreSQL.Classes.NodeUserMachineResult,DiGi.Node.Classes.PackageManifest)'></a>

## Query\.IsNodePackageAllowed\(this NodeUserMachineResult, PackageManifest\) Method

Says whether a script may run on a machine for the account that holds this grant \(07 §3, 15 §4\): an owner may run anything; a member may not use the files of the person at the machine, needs the owner's consent for own scripts and its own consent for a writing script\.

```csharp
public static bool IsNodePackageAllowed(this DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult? nodeUserMachineResult, DiGi.Node.Classes.PackageManifest? packageManifest);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.IsNodePackageAllowed(thisDiGi.Node.PostgreSQL.Classes.NodeUserMachineResult,DiGi.Node.Classes.PackageManifest).nodeUserMachineResult'></a>

`nodeUserMachineResult` [DiGi\.Node\.PostgreSQL\.Classes\.NodeUserMachineResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodeusermachineresult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeUserMachineResult')

The machine with the account's grant\.

<a name='DiGi.Node.WebAPI.Query.IsNodePackageAllowed(thisDiGi.Node.PostgreSQL.Classes.NodeUserMachineResult,DiGi.Node.Classes.PackageManifest).packageManifest'></a>

`packageManifest` [DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')

The script\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the claim could give such a job to the machine as far as the grant is concerned\.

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

<a name='DiGi.Node.WebAPI.Query.IsNodeSolarDisagreement(thisDiGi.Node.WebAPI.Classes.NodeSolarComparison,DiGi.Node.WebAPI.Classes.NodeSolarTolerances)'></a>

## Query\.IsNodeSolarDisagreement\(this NodeSolarComparison, NodeSolarTolerances\) Method

Tells whether the sample of a machine disagrees with the server: one value beyond a limit no value may pass, or too many values of a quantity beyond its percentile limit \(07 §6\.2\)\.

```csharp
public static bool IsNodeSolarDisagreement(this DiGi.Node.WebAPI.Classes.NodeSolarComparison nodeSolarComparison, DiGi.Node.WebAPI.Classes.NodeSolarTolerances nodeSolarTolerances);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.IsNodeSolarDisagreement(thisDiGi.Node.WebAPI.Classes.NodeSolarComparison,DiGi.Node.WebAPI.Classes.NodeSolarTolerances).nodeSolarComparison'></a>

`nodeSolarComparison` [NodeSolarComparison](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeSolarComparison 'DiGi\.Node\.WebAPI\.Classes\.NodeSolarComparison')

What the comparison found\.

<a name='DiGi.Node.WebAPI.Query.IsNodeSolarDisagreement(thisDiGi.Node.WebAPI.Classes.NodeSolarComparison,DiGi.Node.WebAPI.Classes.NodeSolarTolerances).nodeSolarTolerances'></a>

`nodeSolarTolerances` [NodeSolarTolerances](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeSolarTolerances 'DiGi\.Node\.WebAPI\.Classes\.NodeSolarTolerances')

The limits\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when nothing of the batch may be written\.

<a name='DiGi.Node.WebAPI.Query.IsNodeSolarSurfaceSetValid(thisSystem.Collections.Generic.IReadOnlyCollection_DiGi.GIS.Classes.SurfaceSolarRadiation_,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Geometry.Spatial.Classes.Vector3D_,double)'></a>

## Query\.IsNodeSolarSurfaceSetValid\(this IReadOnlyCollection\<SurfaceSolarRadiation\>, IReadOnlyDictionary\<string,Vector3D\>, double\) Method

Tells whether a machine sent exactly the surfaces of a building that the server's own model has \(07 §6\.2\): each of them once, with possible values and facing where the model says, and none missing\.

It holds for every result, not only for the sample the server solves again: a missing surface or a wrong direction would falsify the sums of the building and its statistics by direction.

```csharp
public static bool IsNodeSolarSurfaceSetValid(this System.Collections.Generic.IReadOnlyCollection<DiGi.GIS.Classes.SurfaceSolarRadiation>? surfaceSolarRadiations, System.Collections.Generic.IReadOnlyDictionary<string,DiGi.Geometry.Spatial.Classes.Vector3D>? normals, double tolerance=1E-06);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.IsNodeSolarSurfaceSetValid(thisSystem.Collections.Generic.IReadOnlyCollection_DiGi.GIS.Classes.SurfaceSolarRadiation_,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Geometry.Spatial.Classes.Vector3D_,double).surfaceSolarRadiations'></a>

`surfaceSolarRadiations` [System\.Collections\.Generic\.IReadOnlyCollection&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlycollection-1 'System\.Collections\.Generic\.IReadOnlyCollection\`1')[DiGi\.GIS\.Classes\.SurfaceSolarRadiation](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.surfacesolarradiation 'DiGi\.GIS\.Classes\.SurfaceSolarRadiation')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlycollection-1 'System\.Collections\.Generic\.IReadOnlyCollection\`1')

The surfaces the machine sent\.

<a name='DiGi.Node.WebAPI.Query.IsNodeSolarSurfaceSetValid(thisSystem.Collections.Generic.IReadOnlyCollection_DiGi.GIS.Classes.SurfaceSolarRadiation_,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Geometry.Spatial.Classes.Vector3D_,double).normals'></a>

`normals` [System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[DiGi\.Geometry\.Spatial\.Classes\.Vector3D](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.spatial.classes.vector3d 'DiGi\.Geometry\.Spatial\.Classes\.Vector3D')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

The outward unit normal of each receiving surface of the server's model, by its reference\.

<a name='DiGi.Node.WebAPI.Query.IsNodeSolarSurfaceSetValid(thisSystem.Collections.Generic.IReadOnlyCollection_DiGi.GIS.Classes.SurfaceSolarRadiation_,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Geometry.Spatial.Classes.Vector3D_,double).tolerance'></a>

`tolerance` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The largest difference of a coordinate of a normal\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the surfaces are those of the model; false also for a model without receiving surfaces\.

<a name='DiGi.Node.WebAPI.Query.IsNodeSolarSurfaceValid(thisDiGi.GIS.Classes.SurfaceSolarRadiation)'></a>

## Query\.IsNodeSolarSurfaceValid\(this SurfaceSolarRadiation\) Method

Tells whether the values of a surface a machine sent are possible at all: visibilities from 0 to 1, finite radiation values that are not negative, and shading factors of a whole reference year\.

```csharp
public static bool IsNodeSolarSurfaceValid(this DiGi.GIS.Classes.SurfaceSolarRadiation? surfaceSolarRadiation);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.IsNodeSolarSurfaceValid(thisDiGi.GIS.Classes.SurfaceSolarRadiation).surfaceSolarRadiation'></a>

`surfaceSolarRadiation` [DiGi\.GIS\.Classes\.SurfaceSolarRadiation](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.surfacesolarradiation 'DiGi\.GIS\.Classes\.SurfaceSolarRadiation')

The surface\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the values are in their ranges\.

<a name='DiGi.Node.WebAPI.Query.IsNodeSweepStalled(thisDiGi.Node.WebAPI.Classes.NodeSweepState,System.DateTimeOffset)'></a>

## Query\.IsNodeSweepStalled\(this NodeSweepState, DateTimeOffset\) Method

Determines whether the timer of the sweeps has not finished a pass for [DiGi\.Node\.Constants\.Duration\.SweepStall](https://learn.microsoft.com/en-us/dotnet/api/digi.node.constants.duration.sweepstall 'DiGi\.Node\.Constants\.Duration\.SweepStall') \(17 §3\.6\)\.

```csharp
public static bool IsNodeSweepStalled(this DiGi.Node.WebAPI.Classes.NodeSweepState? nodeSweepState, System.DateTimeOffset now);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.IsNodeSweepStalled(thisDiGi.Node.WebAPI.Classes.NodeSweepState,System.DateTimeOffset).nodeSweepState'></a>

`nodeSweepState` [NodeSweepState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeSweepState 'DiGi\.Node\.WebAPI\.Classes\.NodeSweepState')

The times of the passes, or null\.

<a name='DiGi.Node.WebAPI.Query.IsNodeSweepStalled(thisDiGi.Node.WebAPI.Classes.NodeSweepState,System.DateTimeOffset).now'></a>

`now` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

The time now\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the timer stands\.

<a name='DiGi.Node.WebAPI.Query.IsNodeWorkflowTrialable(thisDiGi.Node.Classes.NodeWorkflow,System.Collections.Generic.IEnumerable_DiGi.Node.WebAPI.Interfaces.INodeServerStep_)'></a>

## Query\.IsNodeWorkflowTrialable\(this NodeWorkflow, IEnumerable\<INodeServerStep\>\) Method

Says whether a workflow has a trial \(25 §3\.3\): its first mapped step runs over the output of a server source that can give a few elements\.

```csharp
public static bool IsNodeWorkflowTrialable(this DiGi.Node.Classes.NodeWorkflow? nodeWorkflow, System.Collections.Generic.IEnumerable<DiGi.Node.WebAPI.Interfaces.INodeServerStep>? nodeServerSteps);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.IsNodeWorkflowTrialable(thisDiGi.Node.Classes.NodeWorkflow,System.Collections.Generic.IEnumerable_DiGi.Node.WebAPI.Interfaces.INodeServerStep_).nodeWorkflow'></a>

`nodeWorkflow` [DiGi\.Node\.Classes\.NodeWorkflow](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeworkflow 'DiGi\.Node\.Classes\.NodeWorkflow')

The definition\.

<a name='DiGi.Node.WebAPI.Query.IsNodeWorkflowTrialable(thisDiGi.Node.Classes.NodeWorkflow,System.Collections.Generic.IEnumerable_DiGi.Node.WebAPI.Interfaces.INodeServerStep_).nodeServerSteps'></a>

`nodeServerSteps` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[INodeServerStep](DiGi.Node.WebAPI.Interfaces.md#DiGi.Node.WebAPI.Interfaces.INodeServerStep 'DiGi\.Node\.WebAPI\.Interfaces\.INodeServerStep')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The steps this server runs\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when a trial can be run\.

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

<a name='DiGi.Node.WebAPI.Query.KeyListSerial(thisDiGi.Node.Classes.NodeSignedContent)'></a>

## Query\.KeyListSerial\(this NodeSignedContent\) Method

Gets the serial of the published list of server keys, which the heartbeat tells every machine\. The signature is not checked here; a tray that fetches the list checks it\.

```csharp
public static int KeyListSerial(this DiGi.Node.Classes.NodeSignedContent? nodeSignedContent);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.KeyListSerial(thisDiGi.Node.Classes.NodeSignedContent).nodeSignedContent'></a>

`nodeSignedContent` [DiGi\.Node\.Classes\.NodeSignedContent](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodesignedcontent 'DiGi\.Node\.Classes\.NodeSignedContent')

The signed list, or null when none is published\.

#### Returns
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')  
The serial, or 0 when there is no list or it cannot be read\.

<a name='DiGi.Node.WebAPI.Query.MinimumVersion(thisDiGi.Node.WebAPI.Classes.NodeConfiguration,System.DateTimeOffset)'></a>

## Query\.MinimumVersion\(this NodeConfiguration, DateTimeOffset\) Method

Gives the minimum tray version that applies now \(D91, 09 §5\.1\): the current one, or the announced one once its date has come \- whichever is the higher\.

An announcement left over from an earlier release therefore never lowers a minimum that was raised afterwards.

```csharp
public static string? MinimumVersion(this DiGi.Node.WebAPI.Classes.NodeConfiguration? nodeConfiguration, System.DateTimeOffset now);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.MinimumVersion(thisDiGi.Node.WebAPI.Classes.NodeConfiguration,System.DateTimeOffset).nodeConfiguration'></a>

`nodeConfiguration` [NodeConfiguration](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeConfiguration 'DiGi\.Node\.WebAPI\.Classes\.NodeConfiguration')

The settings of the running service; null means there is no minimum\.

<a name='DiGi.Node.WebAPI.Query.MinimumVersion(thisDiGi.Node.WebAPI.Classes.NodeConfiguration,System.DateTimeOffset).now'></a>

`now` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

The time to judge the announced date against\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The minimum version, or null when none applies\.

<a name='DiGi.Node.WebAPI.Query.NodeAdminReason(string)'></a>

## Query\.NodeAdminReason\(string\) Method

Gets the reason an operator gives for an action, ready to be logged: trimmed, and neither blank nor longer than [ReasonMaximumLength](DiGi.Node.WebAPI.Constants.md#DiGi.Node.WebAPI.Constants.Default.ReasonMaximumLength 'DiGi\.Node\.WebAPI\.Constants\.Default\.ReasonMaximumLength') characters\.

```csharp
public static string? NodeAdminReason(string? reason);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.NodeAdminReason(string).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The reason as sent\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The trimmed reason, or null when it is missing, blank or too long\.

<a name='DiGi.Node.WebAPI.Query.NodeAdminReasonOfRequest(System.Text.Json.Nodes.JsonObject)'></a>

## Query\.NodeAdminReasonOfRequest\(JsonObject\) Method

Gets the reason of an operator action from its body, a [DiGi\.Node\.Classes\.NodeReasonRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodereasonrequest 'DiGi\.Node\.Classes\.NodeReasonRequest'), checked as [NodeAdminReason\(string\)](DiGi.Node.WebAPI.md#DiGi.Node.WebAPI.Query.NodeAdminReason(string) 'DiGi\.Node\.WebAPI\.Query\.NodeAdminReason\(string\)') does\.

```csharp
public static string? NodeAdminReasonOfRequest(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.NodeAdminReasonOfRequest(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body as it arrived\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The trimmed reason, or null when the body does not hold a usable one: a member of another kind, a missing, blank or too long reason, or a reason with a control character\.

<a name='DiGi.Node.WebAPI.Query.NodeAiCancelRefusalAsync(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeRunCaller,DiGi.Node.Classes.NodeUser,System.Guid,bool,System.Threading.CancellationToken)'></a>

## Query\.NodeAiCancelRefusalAsync\(NodePostgreSQLConverter, NodeRunCaller, NodeUser, Guid, bool, CancellationToken\) Method

Says why an AI model may not cancel a job or a workflow \(19 §2 and §5\)\. A choice of Ask answers 403 `AskUser` with
no waiting state; a token's user is told once\. The Assistant's own card calls the route again without the header\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.WebAPI.Classes.NodeErrorContentResult?> NodeAiCancelRefusalAsync(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodeRunCaller nodeRunCaller, DiGi.Node.Classes.NodeUser nodeUser, System.Guid id, bool isWorkflow, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.NodeAiCancelRefusalAsync(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeRunCaller,DiGi.Node.Classes.NodeUser,System.Guid,bool,System.Threading.CancellationToken).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The node database\.

<a name='DiGi.Node.WebAPI.Query.NodeAiCancelRefusalAsync(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeRunCaller,DiGi.Node.Classes.NodeUser,System.Guid,bool,System.Threading.CancellationToken).nodeRunCaller'></a>

`nodeRunCaller` [NodeRunCaller](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeRunCaller 'DiGi\.Node\.WebAPI\.Classes\.NodeRunCaller')

The caller, a model\.

<a name='DiGi.Node.WebAPI.Query.NodeAiCancelRefusalAsync(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeRunCaller,DiGi.Node.Classes.NodeUser,System.Guid,bool,System.Threading.CancellationToken).nodeUser'></a>

`nodeUser` [DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')

The account\.

<a name='DiGi.Node.WebAPI.Query.NodeAiCancelRefusalAsync(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeRunCaller,DiGi.Node.Classes.NodeUser,System.Guid,bool,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job or the workflow\.

<a name='DiGi.Node.WebAPI.Query.NodeAiCancelRefusalAsync(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeRunCaller,DiGi.Node.Classes.NodeUser,System.Guid,bool,System.Threading.CancellationToken).isWorkflow'></a>

`isWorkflow` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether it is a workflow\.

<a name='DiGi.Node.WebAPI.Query.NodeAiCancelRefusalAsync(DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeRunCaller,DiGi.Node.Classes.NodeUser,System.Guid,bool,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeErrorContentResult](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeErrorContentResult 'DiGi\.Node\.WebAPI\.Classes\.NodeErrorContentResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The refusal, or null when the model may cancel or there is nothing of the account to cancel\.

<a name='DiGi.Node.WebAPI.Query.NodeArtifactObjectAsync_T_(string,string,System.Threading.CancellationToken)'></a>

## Query\.NodeArtifactObjectAsync\<T\>\(string, string, CancellationToken\) Method

Reads the single object an artifact of the server holds\.

```csharp
public static System.Threading.Tasks.Task<T?> NodeArtifactObjectAsync<T>(string directory, string sha256, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken))
    where T : class, DiGi.Core.Interfaces.ISerializableObject;
```
#### Type parameters

<a name='DiGi.Node.WebAPI.Query.NodeArtifactObjectAsync_T_(string,string,System.Threading.CancellationToken).T'></a>

`T`

The type of the object\.
#### Parameters

<a name='DiGi.Node.WebAPI.Query.NodeArtifactObjectAsync_T_(string,string,System.Threading.CancellationToken).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder of the artifacts\.

<a name='DiGi.Node.WebAPI.Query.NodeArtifactObjectAsync_T_(string,string,System.Threading.CancellationToken).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The artifact\.

<a name='DiGi.Node.WebAPI.Query.NodeArtifactObjectAsync_T_(string,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[T](DiGi.Node.WebAPI.md#DiGi.Node.WebAPI.Query.NodeArtifactObjectAsync_T_(string,string,System.Threading.CancellationToken).T 'DiGi\.Node\.WebAPI\.Query\.NodeArtifactObjectAsync\<T\>\(string, string, System\.Threading\.CancellationToken\)\.T')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The object, or null when the artifact does not hold exactly one object of this type\.

#### Exceptions

[System\.IO\.IOException](https://learn.microsoft.com/en-us/dotnet/api/system.io.ioexception 'System\.IO\.IOException')  
Thrown when the file of the artifact cannot be read\.

<a name='DiGi.Node.WebAPI.Query.NodeFitResult(thisDiGi.Node.PostgreSQL.Classes.NodeUserMachineResult,DiGi.Node.Classes.PackageManifest)'></a>

## Query\.NodeFitResult\(this NodeUserMachineResult, PackageManifest\) Method

Gives the verdict of a script on a machine with the live values the claim also reads: the machine's budget, whether it runs on battery and its measured connection \(06 §2\.1\)\.

```csharp
public static DiGi.Node.Classes.NodeFitResult NodeFitResult(this DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult nodeUserMachineResult, DiGi.Node.Classes.PackageManifest? packageManifest);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.NodeFitResult(thisDiGi.Node.PostgreSQL.Classes.NodeUserMachineResult,DiGi.Node.Classes.PackageManifest).nodeUserMachineResult'></a>

`nodeUserMachineResult` [DiGi\.Node\.PostgreSQL\.Classes\.NodeUserMachineResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodeusermachineresult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeUserMachineResult')

The machine\.

<a name='DiGi.Node.WebAPI.Query.NodeFitResult(thisDiGi.Node.PostgreSQL.Classes.NodeUserMachineResult,DiGi.Node.Classes.PackageManifest).packageManifest'></a>

`packageManifest` [DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')

The script\.

#### Returns
[DiGi\.Node\.Classes\.NodeFitResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodefitresult 'DiGi\.Node\.Classes\.NodeFitResult')  
The verdict and what the machine lacks\.

<a name='DiGi.Node.WebAPI.Query.NodeJobMapRowCountAsync(string,DiGi.Node.PostgreSQL.Classes.NodeJobMap,System.Threading.CancellationToken)'></a>

## Query\.NodeJobMapRowCountAsync\(string, NodeJobMap, CancellationToken\) Method

Checks the map file a job gave as its result is stored \(25 §5\.2\) and counts its rows\.

```csharp
public static System.Threading.Tasks.Task<(int RowCount,string? Message)> NodeJobMapRowCountAsync(string? directory, DiGi.Node.PostgreSQL.Classes.NodeJobMap nodeJobMap, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.NodeJobMapRowCountAsync(string,DiGi.Node.PostgreSQL.Classes.NodeJobMap,System.Threading.CancellationToken).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder of the artifacts, or null when it is not known\.

<a name='DiGi.Node.WebAPI.Query.NodeJobMapRowCountAsync(string,DiGi.Node.PostgreSQL.Classes.NodeJobMap,System.Threading.CancellationToken).nodeJobMap'></a>

`nodeJobMap` [DiGi\.Node\.PostgreSQL\.Classes\.NodeJobMap](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodejobmap 'DiGi\.Node\.PostgreSQL\.Classes\.NodeJobMap')

The declaration, the file and the inputs of the job\.

<a name='DiGi.Node.WebAPI.Query.NodeJobMapRowCountAsync(string,DiGi.Node.PostgreSQL.Classes.NodeJobMap,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of rows, or what is wrong with the file\.

<a name='DiGi.Node.WebAPI.Query.NodeMachineName(thisDiGi.Node.PostgreSQL.Classes.NodeUserMachineResult)'></a>

## Query\.NodeMachineName\(this NodeUserMachineResult\) Method

Gives the name a machine is shown under: the name it was given, and for an owner the Windows machine name when it has none\. A member never learns the Windows name \(15 §7\)\.

```csharp
public static string? NodeMachineName(this DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult nodeUserMachineResult);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.NodeMachineName(thisDiGi.Node.PostgreSQL.Classes.NodeUserMachineResult).nodeUserMachineResult'></a>

`nodeUserMachineResult` [DiGi\.Node\.PostgreSQL\.Classes\.NodeUserMachineResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodeusermachineresult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeUserMachineResult')

The machine with the account's grant\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The name, or null when the account may see none\.

<a name='DiGi.Node.WebAPI.Query.NodeMapInputKeysAsync(string,System.Collections.Generic.IEnumerable_string_,System.Threading.CancellationToken)'></a>

## Query\.NodeMapInputKeysAsync\(string, IEnumerable\<string\>, CancellationToken\) Method

Reads which buildings the objects of a job's inputs list \(25 §5\.2\): every object with a whole number `CountyId` and a list `Buildings` of objects with a `Reference`, as a tile of the server is\.

Only these members are read, so the server holds no knowledge of the types.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.HashSet<(int CountyId,string Reference)>?> NodeMapInputKeysAsync(string directory, System.Collections.Generic.IEnumerable<string> sha256s, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.NodeMapInputKeysAsync(string,System.Collections.Generic.IEnumerable_string_,System.Threading.CancellationToken).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder of the artifacts\.

<a name='DiGi.Node.WebAPI.Query.NodeMapInputKeysAsync(string,System.Collections.Generic.IEnumerable_string_,System.Threading.CancellationToken).sha256s'></a>

`sha256s` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The artifacts of objects the job read\.

<a name='DiGi.Node.WebAPI.Query.NodeMapInputKeysAsync(string,System.Collections.Generic.IEnumerable_string_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.HashSet&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The buildings, empty when no input lists any, or null when an input is not stored\.

<a name='DiGi.Node.WebAPI.Query.NodeModelRefusal(Microsoft.AspNetCore.Http.IHeaderDictionary)'></a>

## Query\.NodeModelRefusal\(IHeaderDictionary\) Method

Refuses a route that is closed to AI models when the request carries the subject header \(19 §2\): pairing, the machines,
the settings, the permissions and the answers to requests\.

```csharp
public static DiGi.Node.WebAPI.Classes.NodeErrorContentResult? NodeModelRefusal(Microsoft.AspNetCore.Http.IHeaderDictionary headerDictionary);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.NodeModelRefusal(Microsoft.AspNetCore.Http.IHeaderDictionary).headerDictionary'></a>

`headerDictionary` [Microsoft\.AspNetCore\.Http\.IHeaderDictionary](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.http.iheaderdictionary 'Microsoft\.AspNetCore\.Http\.IHeaderDictionary')

The headers of the request\.

#### Returns
[NodeErrorContentResult](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeErrorContentResult 'DiGi\.Node\.WebAPI\.Classes\.NodeErrorContentResult')  
403 `NotForModels` for the assistant, 400 for an unknown value, null without the header\.

<a name='DiGi.Node.WebAPI.Query.NodeOverview(thisDiGi.Node.PostgreSQL.Classes.NodeUserMachineResult,DiGi.Node.Enums.NodeStatus)'></a>

## Query\.NodeOverview\(this NodeUserMachineResult, NodeStatus\) Method

Gives the row of the machine list for one machine \(04 §6\): an owner gets the machine with its load only while that is current \(§3\.5\), a member only what 15 §7 allows\. Both get the number of running jobs and what they reserve, which name no job and no account\.

```csharp
public static DiGi.Node.Classes.NodeOverview NodeOverview(this DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult nodeUserMachineResult, DiGi.Node.Enums.NodeStatus nodeStatus);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.NodeOverview(thisDiGi.Node.PostgreSQL.Classes.NodeUserMachineResult,DiGi.Node.Enums.NodeStatus).nodeUserMachineResult'></a>

`nodeUserMachineResult` [DiGi\.Node\.PostgreSQL\.Classes\.NodeUserMachineResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodeusermachineresult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeUserMachineResult')

The machine with the account's grant\.

<a name='DiGi.Node.WebAPI.Query.NodeOverview(thisDiGi.Node.PostgreSQL.Classes.NodeUserMachineResult,DiGi.Node.Enums.NodeStatus).nodeStatus'></a>

`nodeStatus` [DiGi\.Node\.Enums\.NodeStatus](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodestatus 'DiGi\.Node\.Enums\.NodeStatus')

The status of the machine now\.

#### Returns
[DiGi\.Node\.Classes\.NodeOverview](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeoverview 'DiGi\.Node\.Classes\.NodeOverview')  
The row\.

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

<a name='DiGi.Node.WebAPI.Query.NodeResultOverviewKey(thisDiGi.Node.WebAPI.Classes.NodeBuildingTilesParameters,int)'></a>

## Query\.NodeResultOverviewKey\(this NodeBuildingTilesParameters, int\) Method

Gets what names the comparison of one county part: the part and every parameter that changes its answer\.

```csharp
public static string NodeResultOverviewKey(this DiGi.Node.WebAPI.Classes.NodeBuildingTilesParameters nodeBuildingTilesParameters, int countyId);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.NodeResultOverviewKey(thisDiGi.Node.WebAPI.Classes.NodeBuildingTilesParameters,int).nodeBuildingTilesParameters'></a>

`nodeBuildingTilesParameters` [NodeBuildingTilesParameters](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeBuildingTilesParameters 'DiGi\.Node\.WebAPI\.Classes\.NodeBuildingTilesParameters')

The parameters of the tile step\.

<a name='DiGi.Node.WebAPI.Query.NodeResultOverviewKey(thisDiGi.Node.WebAPI.Classes.NodeBuildingTilesParameters,int).countyId'></a>

`countyId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The id of the county part\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The name\.

<a name='DiGi.Node.WebAPI.Query.NodeRunCallerAsync(DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator,Microsoft.AspNetCore.Http.IHeaderDictionary,System.Threading.CancellationToken)'></a>

## Query\.NodeRunCallerAsync\(IUserDirectory, SecurityKeyManager, TokenRevocationStore, SessionValidityStore, IAccessTokenValidator, IHeaderDictionary, CancellationToken\) Method

Resolves the caller of a route that starts or cancels a run: the user's session, or a personal access token of the scope
`node.run` \(04 §6\.1\)\. A token is its own subject; a session is the AI Assistant when it carries the subject header\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.WebAPI.Classes.NodeRunCaller> NodeRunCallerAsync(DiGi.Node.Interfaces.IUserDirectory? userDirectory, DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager, DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore, DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore, DiGi.WebAPI.Interfaces.IAccessTokenValidator? accessTokenValidator, Microsoft.AspNetCore.Http.IHeaderDictionary headerDictionary, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.NodeRunCallerAsync(DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator,Microsoft.AspNetCore.Http.IHeaderDictionary,System.Threading.CancellationToken).userDirectory'></a>

`userDirectory` [DiGi\.Node\.Interfaces\.IUserDirectory](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.iuserdirectory 'DiGi\.Node\.Interfaces\.IUserDirectory')

The user directory; null on a host without the user extension\.

<a name='DiGi.Node.WebAPI.Query.NodeRunCallerAsync(DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator,Microsoft.AspNetCore.Http.IHeaderDictionary,System.Threading.CancellationToken).securityKeyManager'></a>

`securityKeyManager` [DiGi\.WebAPI\.Classes\.SecurityKeyManager](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.securitykeymanager 'DiGi\.WebAPI\.Classes\.SecurityKeyManager')

The user extension's security key manager\.

<a name='DiGi.Node.WebAPI.Query.NodeRunCallerAsync(DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator,Microsoft.AspNetCore.Http.IHeaderDictionary,System.Threading.CancellationToken).tokenRevocationStore'></a>

`tokenRevocationStore` [DiGi\.WebAPI\.Classes\.TokenRevocationStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.tokenrevocationstore 'DiGi\.WebAPI\.Classes\.TokenRevocationStore')

The user extension's token revocation store\.

<a name='DiGi.Node.WebAPI.Query.NodeRunCallerAsync(DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator,Microsoft.AspNetCore.Http.IHeaderDictionary,System.Threading.CancellationToken).sessionValidityStore'></a>

`sessionValidityStore` [DiGi\.WebAPI\.Classes\.SessionValidityStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.sessionvaliditystore 'DiGi\.WebAPI\.Classes\.SessionValidityStore')

The user extension's store of the time from which sessions are valid\.

<a name='DiGi.Node.WebAPI.Query.NodeRunCallerAsync(DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator,Microsoft.AspNetCore.Http.IHeaderDictionary,System.Threading.CancellationToken).accessTokenValidator'></a>

`accessTokenValidator` [DiGi\.WebAPI\.Interfaces\.IAccessTokenValidator](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.interfaces.iaccesstokenvalidator 'DiGi\.WebAPI\.Interfaces\.IAccessTokenValidator')

The personal access tokens\.

<a name='DiGi.Node.WebAPI.Query.NodeRunCallerAsync(DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator,Microsoft.AspNetCore.Http.IHeaderDictionary,System.Threading.CancellationToken).headerDictionary'></a>

`headerDictionary` [Microsoft\.AspNetCore\.Http\.IHeaderDictionary](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.http.iheaderdictionary 'Microsoft\.AspNetCore\.Http\.IHeaderDictionary')

The headers of the request\.

<a name='DiGi.Node.WebAPI.Query.NodeRunCallerAsync(DiGi.Node.Interfaces.IUserDirectory,DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator,Microsoft.AspNetCore.Http.IHeaderDictionary,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the lookup\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeRunCaller](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeRunCaller 'DiGi\.Node\.WebAPI\.Classes\.NodeRunCaller')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The caller\.

<a name='DiGi.Node.WebAPI.Query.NodeRunEstimateAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,int,DiGi.Node.Classes.NodeWorkflow,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.Classes.PackageManifest_,string,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.PostgreSQL.Classes.NodeArtifactItem_,System.Collections.Generic.IEnumerable_DiGi.Node.WebAPI.Interfaces.INodeServerStep_,System.Func_DiGi.Node.Classes.PackageManifest,System.Collections.Generic.List_DiGi.Node.Classes.NodeRunMachine__,bool,System.Threading.CancellationToken)'></a>

## Query\.NodeRunEstimateAsync\(this NodePostgreSQLConverter, int, NodeWorkflow, IReadOnlyDictionary\<string,PackageManifest\>, string, IReadOnlyDictionary\<string,NodeArtifactItem\>, IEnumerable\<INodeServerStep\>, Func\<PackageManifest,List\<NodeRunMachine\>\>, bool, CancellationToken\) Method

Estimates a run of a workflow \(25 §3\.2\): the amount of work from the count of each source a mapped step runs over, and the time from the caller's own finished jobs of each step's package and version\.

Only the steps machines run count; the server's own steps take no machine. A mapped step over anything but a countable source or the artifacts of a parameter has an unknown amount.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.Classes.NodeRunEstimate?> NodeRunEstimateAsync(this DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, int userId, DiGi.Node.Classes.NodeWorkflow nodeWorkflow, System.Collections.Generic.IReadOnlyDictionary<string,DiGi.Node.Classes.PackageManifest> packageManifests, string parametersJson, System.Collections.Generic.IReadOnlyDictionary<string,DiGi.Node.PostgreSQL.Classes.NodeArtifactItem> nodeArtifactItems, System.Collections.Generic.IEnumerable<DiGi.Node.WebAPI.Interfaces.INodeServerStep> nodeServerSteps, System.Func<DiGi.Node.Classes.PackageManifest,System.Collections.Generic.List<DiGi.Node.Classes.NodeRunMachine>> func_NodeRunMachines, bool isCountedWithoutMeasures, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.NodeRunEstimateAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,int,DiGi.Node.Classes.NodeWorkflow,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.Classes.PackageManifest_,string,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.PostgreSQL.Classes.NodeArtifactItem_,System.Collections.Generic.IEnumerable_DiGi.Node.WebAPI.Interfaces.INodeServerStep_,System.Func_DiGi.Node.Classes.PackageManifest,System.Collections.Generic.List_DiGi.Node.Classes.NodeRunMachine__,bool,System.Threading.CancellationToken).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Query.NodeRunEstimateAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,int,DiGi.Node.Classes.NodeWorkflow,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.Classes.PackageManifest_,string,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.PostgreSQL.Classes.NodeArtifactItem_,System.Collections.Generic.IEnumerable_DiGi.Node.WebAPI.Interfaces.INodeServerStep_,System.Func_DiGi.Node.Classes.PackageManifest,System.Collections.Generic.List_DiGi.Node.Classes.NodeRunMachine__,bool,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account that would start the run\.

<a name='DiGi.Node.WebAPI.Query.NodeRunEstimateAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,int,DiGi.Node.Classes.NodeWorkflow,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.Classes.PackageManifest_,string,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.PostgreSQL.Classes.NodeArtifactItem_,System.Collections.Generic.IEnumerable_DiGi.Node.WebAPI.Interfaces.INodeServerStep_,System.Func_DiGi.Node.Classes.PackageManifest,System.Collections.Generic.List_DiGi.Node.Classes.NodeRunMachine__,bool,System.Threading.CancellationToken).nodeWorkflow'></a>

`nodeWorkflow` [DiGi\.Node\.Classes\.NodeWorkflow](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeworkflow 'DiGi\.Node\.Classes\.NodeWorkflow')

The definition\.

<a name='DiGi.Node.WebAPI.Query.NodeRunEstimateAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,int,DiGi.Node.Classes.NodeWorkflow,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.Classes.PackageManifest_,string,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.PostgreSQL.Classes.NodeArtifactItem_,System.Collections.Generic.IEnumerable_DiGi.Node.WebAPI.Interfaces.INodeServerStep_,System.Func_DiGi.Node.Classes.PackageManifest,System.Collections.Generic.List_DiGi.Node.Classes.NodeRunMachine__,bool,System.Threading.CancellationToken).packageManifests'></a>

`packageManifests` [System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

The package of each step, by its id\.

<a name='DiGi.Node.WebAPI.Query.NodeRunEstimateAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,int,DiGi.Node.Classes.NodeWorkflow,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.Classes.PackageManifest_,string,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.PostgreSQL.Classes.NodeArtifactItem_,System.Collections.Generic.IEnumerable_DiGi.Node.WebAPI.Interfaces.INodeServerStep_,System.Func_DiGi.Node.Classes.PackageManifest,System.Collections.Generic.List_DiGi.Node.Classes.NodeRunMachine__,bool,System.Threading.CancellationToken).parametersJson'></a>

`parametersJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The parameters of the run\.

<a name='DiGi.Node.WebAPI.Query.NodeRunEstimateAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,int,DiGi.Node.Classes.NodeWorkflow,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.Classes.PackageManifest_,string,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.PostgreSQL.Classes.NodeArtifactItem_,System.Collections.Generic.IEnumerable_DiGi.Node.WebAPI.Interfaces.INodeServerStep_,System.Func_DiGi.Node.Classes.PackageManifest,System.Collections.Generic.List_DiGi.Node.Classes.NodeRunMachine__,bool,System.Threading.CancellationToken).nodeArtifactItems'></a>

`nodeArtifactItems` [System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactItem](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodeartifactitem 'DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactItem')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

The artifacts the parameters name\.

<a name='DiGi.Node.WebAPI.Query.NodeRunEstimateAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,int,DiGi.Node.Classes.NodeWorkflow,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.Classes.PackageManifest_,string,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.PostgreSQL.Classes.NodeArtifactItem_,System.Collections.Generic.IEnumerable_DiGi.Node.WebAPI.Interfaces.INodeServerStep_,System.Func_DiGi.Node.Classes.PackageManifest,System.Collections.Generic.List_DiGi.Node.Classes.NodeRunMachine__,bool,System.Threading.CancellationToken).nodeServerSteps'></a>

`nodeServerSteps` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[INodeServerStep](DiGi.Node.WebAPI.Interfaces.md#DiGi.Node.WebAPI.Interfaces.INodeServerStep 'DiGi\.Node\.WebAPI\.Interfaces\.INodeServerStep')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The steps this server runs\.

<a name='DiGi.Node.WebAPI.Query.NodeRunEstimateAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,int,DiGi.Node.Classes.NodeWorkflow,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.Classes.PackageManifest_,string,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.PostgreSQL.Classes.NodeArtifactItem_,System.Collections.Generic.IEnumerable_DiGi.Node.WebAPI.Interfaces.INodeServerStep_,System.Func_DiGi.Node.Classes.PackageManifest,System.Collections.Generic.List_DiGi.Node.Classes.NodeRunMachine__,bool,System.Threading.CancellationToken).func_NodeRunMachines'></a>

`func_NodeRunMachines` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeRunMachine](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.noderunmachine 'DiGi\.Node\.Classes\.NodeRunMachine')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')

Gives the free machines of a step's package\.

<a name='DiGi.Node.WebAPI.Query.NodeRunEstimateAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,int,DiGi.Node.Classes.NodeWorkflow,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.Classes.PackageManifest_,string,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.PostgreSQL.Classes.NodeArtifactItem_,System.Collections.Generic.IEnumerable_DiGi.Node.WebAPI.Interfaces.INodeServerStep_,System.Func_DiGi.Node.Classes.PackageManifest,System.Collections.Generic.List_DiGi.Node.Classes.NodeRunMachine__,bool,System.Threading.CancellationToken).isCountedWithoutMeasures'></a>

`isCountedWithoutMeasures` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True to count the work also when no step has enough finished jobs for a time\.

<a name='DiGi.Node.WebAPI.Query.NodeRunEstimateAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,int,DiGi.Node.Classes.NodeWorkflow,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.Classes.PackageManifest_,string,System.Collections.Generic.IReadOnlyDictionary_string,DiGi.Node.PostgreSQL.Classes.NodeArtifactItem_,System.Collections.Generic.IEnumerable_DiGi.Node.WebAPI.Interfaces.INodeServerStep_,System.Func_DiGi.Node.Classes.PackageManifest,System.Collections.Generic.List_DiGi.Node.Classes.NodeRunMachine__,bool,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodeRunEstimate](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.noderunestimate 'DiGi\.Node\.Classes\.NodeRunEstimate')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The estimate; null when no step runs on a machine, when nothing can be estimated and counting was not asked for, or when the database does not answer\.

<a name='DiGi.Node.WebAPI.Query.NodeRunEstimateOrNullAsync(System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_DiGi.Node.Classes.NodeRunEstimate__,System.Threading.CancellationToken)'></a>

## Query\.NodeRunEstimateOrNullAsync\(Func\<CancellationToken,Task\<NodeRunEstimate\>\>, CancellationToken\) Method

Gets the estimate to store with a run that is being started\. It must never keep the run from starting: after 15 s, or on a failure, the run goes without one\.

```csharp
public static System.Threading.Tasks.Task<DiGi.Node.Classes.NodeRunEstimate?> NodeRunEstimateOrNullAsync(System.Func<System.Threading.CancellationToken,System.Threading.Tasks.Task<DiGi.Node.Classes.NodeRunEstimate?>> func, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.NodeRunEstimateOrNullAsync(System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_DiGi.Node.Classes.NodeRunEstimate__,System.Threading.CancellationToken).func'></a>

`func` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodeRunEstimate](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.noderunestimate 'DiGi\.Node\.Classes\.NodeRunEstimate')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')

Makes the estimate\.

<a name='DiGi.Node.WebAPI.Query.NodeRunEstimateOrNullAsync(System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_DiGi.Node.Classes.NodeRunEstimate__,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token of the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodeRunEstimate](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.noderunestimate 'DiGi\.Node\.Classes\.NodeRunEstimate')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The estimate, or null\.

<a name='DiGi.Node.WebAPI.Query.NodeRunMachines(thisSystem.Collections.Generic.IEnumerable_DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult_,DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeStatusOptions,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.DateTimeOffset)'></a>

## Query\.NodeRunMachines\(this IEnumerable\<NodeUserMachineResult\>, PackageManifest, NodeJobTarget, Nullable\<Guid\>, NodeStatusOptions, NodeHeartbeatSignal, DateTimeOffset\) Method

Gets the free machines an estimate counts for a step: those of the target that may run its package, fit it and are available now; busy and paused ones do not count \(25 §3\.2\)\.

```csharp
public static System.Collections.Generic.List<DiGi.Node.Classes.NodeRunMachine> NodeRunMachines(this System.Collections.Generic.IEnumerable<DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult>? nodeUserMachineResults, DiGi.Node.Classes.PackageManifest? packageManifest, DiGi.Node.Enums.NodeJobTarget nodeJobTarget, System.Nullable<System.Guid> nodeId, DiGi.Node.Classes.NodeStatusOptions nodeStatusOptions, DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal nodeHeartbeatSignal, System.DateTimeOffset dateTimeOffset);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.NodeRunMachines(thisSystem.Collections.Generic.IEnumerable_DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult_,DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeStatusOptions,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.DateTimeOffset).nodeUserMachineResults'></a>

`nodeUserMachineResults` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Node\.PostgreSQL\.Classes\.NodeUserMachineResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodeusermachineresult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeUserMachineResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The machines of the account\.

<a name='DiGi.Node.WebAPI.Query.NodeRunMachines(thisSystem.Collections.Generic.IEnumerable_DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult_,DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeStatusOptions,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.DateTimeOffset).packageManifest'></a>

`packageManifest` [DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')

The package of the step\.

<a name='DiGi.Node.WebAPI.Query.NodeRunMachines(thisSystem.Collections.Generic.IEnumerable_DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult_,DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeStatusOptions,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.DateTimeOffset).nodeJobTarget'></a>

`nodeJobTarget` [DiGi\.Node\.Enums\.NodeJobTarget](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobtarget 'DiGi\.Node\.Enums\.NodeJobTarget')

Which machines may run it\.

<a name='DiGi.Node.WebAPI.Query.NodeRunMachines(thisSystem.Collections.Generic.IEnumerable_DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult_,DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeStatusOptions,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.DateTimeOffset).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The named machine, or null for a wider target\.

<a name='DiGi.Node.WebAPI.Query.NodeRunMachines(thisSystem.Collections.Generic.IEnumerable_DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult_,DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeStatusOptions,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.DateTimeOffset).nodeStatusOptions'></a>

`nodeStatusOptions` [DiGi\.Node\.Classes\.NodeStatusOptions](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodestatusoptions 'DiGi\.Node\.Classes\.NodeStatusOptions')

The values the status of a machine is read with\.

<a name='DiGi.Node.WebAPI.Query.NodeRunMachines(thisSystem.Collections.Generic.IEnumerable_DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult_,DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeStatusOptions,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.DateTimeOffset).nodeHeartbeatSignal'></a>

`nodeHeartbeatSignal` [NodeHeartbeatSignal](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal 'DiGi\.Node\.WebAPI\.Classes\.NodeHeartbeatSignal')

The held heartbeats, to read which machines are connected\.

<a name='DiGi.Node.WebAPI.Query.NodeRunMachines(thisSystem.Collections.Generic.IEnumerable_DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult_,DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeStatusOptions,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.DateTimeOffset).dateTimeOffset'></a>

`dateTimeOffset` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

The time now\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeRunMachine](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.noderunmachine 'DiGi\.Node\.Classes\.NodeRunMachine')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The machines with what each does with jobs of the step\.

<a name='DiGi.Node.WebAPI.Query.NodeRunSetupOfRunAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Classes.NodeUser,System.Guid,string,DiGi.Node.Enums.PackageTrust,string,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,DiGi.Node.Interfaces.IUserDirectory,System.Threading.CancellationToken)'></a>

## Query\.NodeRunSetupOfRunAsync\(this NodePostgreSQLConverter, NodeUser, Guid, string, PackageTrust, string, NodeServiceState, NodeAdminConfiguration, IEnumerable\<PackageManifest\>, IUserDirectory, CancellationToken\) Method

The saved setup a run request names, as it stands now: it must be the caller's and run the script of the request\.

```csharp
public static System.Threading.Tasks.Task<(DiGi.Node.Classes.NodeRunSetupResult? NodeRunSetupResult,Microsoft.AspNetCore.Mvc.IActionResult? Refusal)> NodeRunSetupOfRunAsync(this DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.Classes.NodeUser nodeUser, System.Guid setupId, string? packageName, DiGi.Node.Enums.PackageTrust packageTrust, string? workflowName, DiGi.Node.WebAPI.Classes.NodeServiceState nodeServiceState, DiGi.Node.WebAPI.Classes.NodeAdminConfiguration nodeAdminConfiguration, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.PackageManifest> packageManifests_ServerStep, DiGi.Node.Interfaces.IUserDirectory? userDirectory, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.NodeRunSetupOfRunAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Classes.NodeUser,System.Guid,string,DiGi.Node.Enums.PackageTrust,string,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,DiGi.Node.Interfaces.IUserDirectory,System.Threading.CancellationToken).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Query.NodeRunSetupOfRunAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Classes.NodeUser,System.Guid,string,DiGi.Node.Enums.PackageTrust,string,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,DiGi.Node.Interfaces.IUserDirectory,System.Threading.CancellationToken).nodeUser'></a>

`nodeUser` [DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')

The account\.

<a name='DiGi.Node.WebAPI.Query.NodeRunSetupOfRunAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Classes.NodeUser,System.Guid,string,DiGi.Node.Enums.PackageTrust,string,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,DiGi.Node.Interfaces.IUserDirectory,System.Threading.CancellationToken).setupId'></a>

`setupId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The setup the request names\.

<a name='DiGi.Node.WebAPI.Query.NodeRunSetupOfRunAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Classes.NodeUser,System.Guid,string,DiGi.Node.Enums.PackageTrust,string,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,DiGi.Node.Interfaces.IUserDirectory,System.Threading.CancellationToken).packageName'></a>

`packageName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The script of the request, or null for a workflow\.

<a name='DiGi.Node.WebAPI.Query.NodeRunSetupOfRunAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Classes.NodeUser,System.Guid,string,DiGi.Node.Enums.PackageTrust,string,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,DiGi.Node.Interfaces.IUserDirectory,System.Threading.CancellationToken).packageTrust'></a>

`packageTrust` [DiGi\.Node\.Enums\.PackageTrust](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.packagetrust 'DiGi\.Node\.Enums\.PackageTrust')

Whose script that is\.

<a name='DiGi.Node.WebAPI.Query.NodeRunSetupOfRunAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Classes.NodeUser,System.Guid,string,DiGi.Node.Enums.PackageTrust,string,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,DiGi.Node.Interfaces.IUserDirectory,System.Threading.CancellationToken).workflowName'></a>

`workflowName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The workflow of the request, or null for a script\.

<a name='DiGi.Node.WebAPI.Query.NodeRunSetupOfRunAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Classes.NodeUser,System.Guid,string,DiGi.Node.Enums.PackageTrust,string,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,DiGi.Node.Interfaces.IUserDirectory,System.Threading.CancellationToken).nodeServiceState'></a>

`nodeServiceState` [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState')

The settings of the running service\.

<a name='DiGi.Node.WebAPI.Query.NodeRunSetupOfRunAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Classes.NodeUser,System.Guid,string,DiGi.Node.Enums.PackageTrust,string,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,DiGi.Node.Interfaces.IUserDirectory,System.Threading.CancellationToken).nodeAdminConfiguration'></a>

`nodeAdminConfiguration` [NodeAdminConfiguration](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeAdminConfiguration 'DiGi\.Node\.WebAPI\.Classes\.NodeAdminConfiguration')

The keys of the system definitions\.

<a name='DiGi.Node.WebAPI.Query.NodeRunSetupOfRunAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Classes.NodeUser,System.Guid,string,DiGi.Node.Enums.PackageTrust,string,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,DiGi.Node.Interfaces.IUserDirectory,System.Threading.CancellationToken).packageManifests_ServerStep'></a>

`packageManifests_ServerStep` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The steps the server itself runs\.

<a name='DiGi.Node.WebAPI.Query.NodeRunSetupOfRunAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Classes.NodeUser,System.Guid,string,DiGi.Node.Enums.PackageTrust,string,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,DiGi.Node.Interfaces.IUserDirectory,System.Threading.CancellationToken).userDirectory'></a>

`userDirectory` [DiGi\.Node\.Interfaces\.IUserDirectory](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.iuserdirectory 'DiGi\.Node\.Interfaces\.IUserDirectory')

The accounts of the platform\.

<a name='DiGi.Node.WebAPI.Query.NodeRunSetupOfRunAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Classes.NodeUser,System.Guid,string,DiGi.Node.Enums.PackageTrust,string,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,DiGi.Node.Interfaces.IUserDirectory,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[DiGi\.Node\.Classes\.NodeRunSetupResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.noderunsetupresult 'DiGi\.Node\.Classes\.NodeRunSetupResult')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The setup, or the refusal: 404 for a setup that is not the caller's, 400 for another script, 503 when the data cannot be read\.

<a name='DiGi.Node.WebAPI.Query.NodeRunSetupRefusal(thisDiGi.Node.Classes.NodeRunSetupResult,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,bool)'></a>

## Query\.NodeRunSetupRefusal\(this NodeRunSetupResult, string, string, NodeJobTarget, Nullable\<Guid\>, bool\) Method

Whether a run of a saved setup may start \(25 §6\)\. Unless the user saw what differs and starts it anyway, nothing may differ, and the request must be the setup as it is\.

```csharp
public static Microsoft.AspNetCore.Mvc.IActionResult? NodeRunSetupRefusal(this DiGi.Node.Classes.NodeRunSetupResult? nodeRunSetupResult, string? version, string? parametersJson, DiGi.Node.Enums.NodeJobTarget nodeJobTarget, System.Nullable<System.Guid> nodeId, bool isConfirmed);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.NodeRunSetupRefusal(thisDiGi.Node.Classes.NodeRunSetupResult,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,bool).nodeRunSetupResult'></a>

`nodeRunSetupResult` [DiGi\.Node\.Classes\.NodeRunSetupResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.noderunsetupresult 'DiGi\.Node\.Classes\.NodeRunSetupResult')

The setup as it stands now\.

<a name='DiGi.Node.WebAPI.Query.NodeRunSetupRefusal(thisDiGi.Node.Classes.NodeRunSetupResult,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,bool).version'></a>

`version` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version the request runs\.

<a name='DiGi.Node.WebAPI.Query.NodeRunSetupRefusal(thisDiGi.Node.Classes.NodeRunSetupResult,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,bool).parametersJson'></a>

`parametersJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The parameters of the request\.

<a name='DiGi.Node.WebAPI.Query.NodeRunSetupRefusal(thisDiGi.Node.Classes.NodeRunSetupResult,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,bool).nodeJobTarget'></a>

`nodeJobTarget` [DiGi\.Node\.Enums\.NodeJobTarget](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobtarget 'DiGi\.Node\.Enums\.NodeJobTarget')

The machine selection of the request\.

<a name='DiGi.Node.WebAPI.Query.NodeRunSetupRefusal(thisDiGi.Node.Classes.NodeRunSetupResult,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,bool).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The machine of the request\.

<a name='DiGi.Node.WebAPI.Query.NodeRunSetupRefusal(thisDiGi.Node.Classes.NodeRunSetupResult,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,bool).isConfirmed'></a>

`isConfirmed` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True when the user's own session said the differences were seen\.

#### Returns
[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')  
Null when the run may start; 409 with the differences; 400 for a request that is not the setup\.

<a name='DiGi.Node.WebAPI.Query.NodeRunSetupStatesAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Classes.NodeUser,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.NodeRunSetupResult_,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,DiGi.Node.Interfaces.IUserDirectory,System.Threading.CancellationToken)'></a>

## Query\.NodeRunSetupStatesAsync\(this NodePostgreSQLConverter, NodeUser, IReadOnlyList\<NodeRunSetupResult\>, NodeServiceState, NodeAdminConfiguration, IEnumerable\<PackageManifest\>, IUserDirectory, CancellationToken\) Method

Adds to saved setups what only the present tells: the version a run would take and what differs from the last time \(25 §6\)\.

Everything is read once for all the setups: the scripts, the workflow definitions, the machines, the input files and the right to write shared data.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.NodeRunSetupResult>?> NodeRunSetupStatesAsync(this DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.Classes.NodeUser nodeUser, System.Collections.Generic.IReadOnlyList<DiGi.Node.Classes.NodeRunSetupResult> nodeRunSetupResults, DiGi.Node.WebAPI.Classes.NodeServiceState nodeServiceState, DiGi.Node.WebAPI.Classes.NodeAdminConfiguration nodeAdminConfiguration, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.PackageManifest> packageManifests_ServerStep, DiGi.Node.Interfaces.IUserDirectory userDirectory, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.NodeRunSetupStatesAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Classes.NodeUser,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.NodeRunSetupResult_,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,DiGi.Node.Interfaces.IUserDirectory,System.Threading.CancellationToken).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Query.NodeRunSetupStatesAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Classes.NodeUser,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.NodeRunSetupResult_,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,DiGi.Node.Interfaces.IUserDirectory,System.Threading.CancellationToken).nodeUser'></a>

`nodeUser` [DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')

The account\.

<a name='DiGi.Node.WebAPI.Query.NodeRunSetupStatesAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Classes.NodeUser,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.NodeRunSetupResult_,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,DiGi.Node.Interfaces.IUserDirectory,System.Threading.CancellationToken).nodeRunSetupResults'></a>

`nodeRunSetupResults` [System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[DiGi\.Node\.Classes\.NodeRunSetupResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.noderunsetupresult 'DiGi\.Node\.Classes\.NodeRunSetupResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

The stored setups with their last runs\.

<a name='DiGi.Node.WebAPI.Query.NodeRunSetupStatesAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Classes.NodeUser,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.NodeRunSetupResult_,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,DiGi.Node.Interfaces.IUserDirectory,System.Threading.CancellationToken).nodeServiceState'></a>

`nodeServiceState` [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState')

The settings of the running service\.

<a name='DiGi.Node.WebAPI.Query.NodeRunSetupStatesAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Classes.NodeUser,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.NodeRunSetupResult_,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,DiGi.Node.Interfaces.IUserDirectory,System.Threading.CancellationToken).nodeAdminConfiguration'></a>

`nodeAdminConfiguration` [NodeAdminConfiguration](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeAdminConfiguration 'DiGi\.Node\.WebAPI\.Classes\.NodeAdminConfiguration')

The keys of the system definitions\.

<a name='DiGi.Node.WebAPI.Query.NodeRunSetupStatesAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Classes.NodeUser,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.NodeRunSetupResult_,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,DiGi.Node.Interfaces.IUserDirectory,System.Threading.CancellationToken).packageManifests_ServerStep'></a>

`packageManifests_ServerStep` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The steps the server itself runs\.

<a name='DiGi.Node.WebAPI.Query.NodeRunSetupStatesAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Classes.NodeUser,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.NodeRunSetupResult_,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,DiGi.Node.Interfaces.IUserDirectory,System.Threading.CancellationToken).userDirectory'></a>

`userDirectory` [DiGi\.Node\.Interfaces\.IUserDirectory](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.iuserdirectory 'DiGi\.Node\.Interfaces\.IUserDirectory')

The accounts of the platform\.

<a name='DiGi.Node.WebAPI.Query.NodeRunSetupStatesAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.Classes.NodeUser,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.NodeRunSetupResult_,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,DiGi.Node.Interfaces.IUserDirectory,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeRunSetupResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.noderunsetupresult 'DiGi\.Node\.Classes\.NodeRunSetupResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The setups in the same order, or null when the data cannot be read\.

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

<a name='DiGi.Node.WebAPI.Query.NodeSettingResultsSettable(System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeSettingResult_)'></a>

## Query\.NodeSettingResultsSettable\(IEnumerable\<NodeSettingResult\>\) Method

Keeps the settings a route can change or show: those with a level a value may be stored at\. The settings at the machine \(24 §4\) have none, because only the person at the PC changes them\.

```csharp
public static System.Collections.Generic.List<DiGi.Node.Classes.NodeSettingResult>? NodeSettingResultsSettable(System.Collections.Generic.IEnumerable<DiGi.Node.Classes.NodeSettingResult>? nodeSettingResults);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.NodeSettingResultsSettable(System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeSettingResult_).nodeSettingResults'></a>

`nodeSettingResults` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Node\.Classes\.NodeSettingResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodesettingresult 'DiGi\.Node\.Classes\.NodeSettingResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The settings as they count\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeSettingResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodesettingresult 'DiGi\.Node\.Classes\.NodeSettingResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The settings with a stored level, in their order, or null for no settings\.

<a name='DiGi.Node.WebAPI.Query.NodeSolarSampleCount(int,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeSettingResult_)'></a>

## Query\.NodeSolarSampleCount\(int, IEnumerable\<NodeSettingResult\>\) Method

Gets how many buildings of a machine the server solves again \(07 §6, D38\): the share of `results.spotCheckPercent`, at least `results.spotCheckMinimum`, and all of them when there are fewer\.

```csharp
public static int NodeSolarSampleCount(int buildingCount, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.NodeSettingResult>? nodeSettingResults=null);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.NodeSolarSampleCount(int,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeSettingResult_).buildingCount'></a>

`buildingCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of buildings of the machine in the batch\.

<a name='DiGi.Node.WebAPI.Query.NodeSolarSampleCount(int,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeSettingResult_).nodeSettingResults'></a>

`nodeSettingResults` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Node\.Classes\.NodeSettingResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodesettingresult 'DiGi\.Node\.Classes\.NodeSettingResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The settings that count; one that is missing, or null when they could not be read, gives its default: 2 % and 5 buildings, which are also the least the operator can set\.

#### Returns
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')  
The size of the sample\.

<a name='DiGi.Node.WebAPI.Query.NodeSolarTolerances(int)'></a>

## Query\.NodeSolarTolerances\(int\) Method

Gets the limits of the server's check for a solver version \(07 §6\.2, D100\)\.

These are the starting values. They are replaced by the values the owner approves from a measurement on several processor types.

```csharp
public static DiGi.Node.WebAPI.Classes.NodeSolarTolerances? NodeSolarTolerances(int solverVersion);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.NodeSolarTolerances(int).solverVersion'></a>

`solverVersion` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The solver version\.

#### Returns
[NodeSolarTolerances](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeSolarTolerances 'DiGi\.Node\.WebAPI\.Classes\.NodeSolarTolerances')  
The limits, or null when none are set for this version, so that its results cannot be checked\.

<a name='DiGi.Node.WebAPI.Query.NodeStatusOptions(thisDiGi.Node.WebAPI.Classes.NodeServiceState,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeSettingResult_,System.DateTimeOffset)'></a>

## Query\.NodeStatusOptions\(this NodeServiceState, IEnumerable\<NodeSettingResult\>, DateTimeOffset\) Method

Gives the values the derived status of a machine is read with now \(04 §3\): the version and build minimums of `Node.json`, the heartbeat settings and the start of the grace after a restart\.

```csharp
public static DiGi.Node.Classes.NodeStatusOptions NodeStatusOptions(this DiGi.Node.WebAPI.Classes.NodeServiceState nodeServiceState, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.NodeSettingResult>? nodeSettingResults, System.DateTimeOffset now);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.NodeStatusOptions(thisDiGi.Node.WebAPI.Classes.NodeServiceState,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeSettingResult_,System.DateTimeOffset).nodeServiceState'></a>

`nodeServiceState` [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState')

The settings of the running service\.

<a name='DiGi.Node.WebAPI.Query.NodeStatusOptions(thisDiGi.Node.WebAPI.Classes.NodeServiceState,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeSettingResult_,System.DateTimeOffset).nodeSettingResults'></a>

`nodeSettingResults` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Node\.Classes\.NodeSettingResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodesettingresult 'DiGi\.Node\.Classes\.NodeSettingResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The effective settings for everybody\.

<a name='DiGi.Node.WebAPI.Query.NodeStatusOptions(thisDiGi.Node.WebAPI.Classes.NodeServiceState,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeSettingResult_,System.DateTimeOffset).now'></a>

`now` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

The time the announced minimum version is judged against\.

#### Returns
[DiGi\.Node\.Classes\.NodeStatusOptions](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodestatusoptions 'DiGi\.Node\.Classes\.NodeStatusOptions')  
The values\.

<a name='DiGi.Node.WebAPI.Query.NodeWorkflowDefinitionsAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,System.Threading.CancellationToken)'></a>

## Query\.NodeWorkflowDefinitionsAsync\(this NodePostgreSQLConverter, NodeServiceState, NodeAdminConfiguration, IEnumerable\<PackageManifest\>, CancellationToken\) Method

Gets the workflows that can be started now: signed, without a mistake against the packages of their steps, and with none of these packages disabled \(18 §5\.6\)\. The others are logged and left out\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<(DiGi.Node.Classes.NodeWorkflow NodeWorkflow,string Sha256,System.Collections.Generic.Dictionary<string,DiGi.Node.Classes.NodePackage> NodePackages)>?> NodeWorkflowDefinitionsAsync(this DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter nodePostgreSQLConverter, DiGi.Node.WebAPI.Classes.NodeServiceState nodeServiceState, DiGi.Node.WebAPI.Classes.NodeAdminConfiguration nodeAdminConfiguration, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.PackageManifest> packageManifests_ServerStep, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.NodeWorkflowDefinitionsAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,System.Threading.CancellationToken).nodePostgreSQLConverter'></a>

`nodePostgreSQLConverter` [DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodepostgresqlconverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter')

The database of the service\.

<a name='DiGi.Node.WebAPI.Query.NodeWorkflowDefinitionsAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,System.Threading.CancellationToken).nodeServiceState'></a>

`nodeServiceState` [NodeServiceState](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServiceState 'DiGi\.Node\.WebAPI\.Classes\.NodeServiceState')

The settings of the running service\.

<a name='DiGi.Node.WebAPI.Query.NodeWorkflowDefinitionsAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,System.Threading.CancellationToken).nodeAdminConfiguration'></a>

`nodeAdminConfiguration` [NodeAdminConfiguration](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeAdminConfiguration 'DiGi\.Node\.WebAPI\.Classes\.NodeAdminConfiguration')

The release keys the service trusts\.

<a name='DiGi.Node.WebAPI.Query.NodeWorkflowDefinitionsAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,System.Threading.CancellationToken).packageManifests_ServerStep'></a>

`packageManifests_ServerStep` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The steps the server itself runs \(18 §7\)\.

<a name='DiGi.Node.WebAPI.Query.NodeWorkflowDefinitionsAsync(thisDiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter,DiGi.Node.WebAPI.Classes.NodeServiceState,DiGi.Node.WebAPI.Classes.NodeAdminConfiguration,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[DiGi\.Node\.Classes\.NodeWorkflow](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeworkflow 'DiGi\.Node\.Classes\.NodeWorkflow')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[DiGi\.Node\.Classes\.NodePackage](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepackage 'DiGi\.Node\.Classes\.NodePackage')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The definitions, each with the SHA\-256 of its signed text and the package of each step by the id of the step; null when the database does not answer\.

<a name='DiGi.Node.WebAPI.Query.PackageManifestBytes(System.IO.Stream)'></a>

## Query\.PackageManifestBytes\(Stream\) Method

Gets the bytes of `manifest.json` as they lie in a package, which are what the release key signed \(06 §2, D6\)\. They are read, never written again from the object\.

At most [ManifestMaximumBytes](DiGi.Node.WebAPI.Constants.md#DiGi.Node.WebAPI.Constants.Default.ManifestMaximumBytes 'DiGi\.Node\.WebAPI\.Constants\.Default\.ManifestMaximumBytes') are read, so a package cannot make the route read an endless entry before its signature has been checked.

```csharp
public static byte[]? PackageManifestBytes(System.IO.Stream? stream);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.PackageManifestBytes(System.IO.Stream).stream'></a>

`stream` [System\.IO\.Stream](https://learn.microsoft.com/en-us/dotnet/api/system.io.stream 'System\.IO\.Stream')

The package as a readable and seekable stream, which is left open\.

#### Returns
[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
The bytes of the first entry named `manifest.json`, or null when there is none, it is larger than the limit, or the package cannot be read\.

<a name='DiGi.Node.WebAPI.Query.PreferredNodeIds(thisSystem.Collections.Generic.IEnumerable_DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult_,DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,DiGi.Node.Classes.NodeStatusOptions,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.DateTimeOffset)'></a>

## Query\.PreferredNodeIds\(this IEnumerable\<NodeUserMachineResult\>, PackageManifest, NodeJobTarget, NodeStatusOptions, NodeHeartbeatSignal, DateTimeOffset\) Method

Ranks the machines that could start a job now, the best first; the first of them gets the head start \(04 §3\.4, D57\)\.

```csharp
public static System.Collections.Generic.List<System.Guid> PreferredNodeIds(this System.Collections.Generic.IEnumerable<DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult>? nodeUserMachineResults, DiGi.Node.Classes.PackageManifest? packageManifest, DiGi.Node.Enums.NodeJobTarget nodeJobTarget, DiGi.Node.Classes.NodeStatusOptions nodeStatusOptions, DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal nodeHeartbeatSignal, System.DateTimeOffset dateTimeOffset);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.PreferredNodeIds(thisSystem.Collections.Generic.IEnumerable_DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult_,DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,DiGi.Node.Classes.NodeStatusOptions,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.DateTimeOffset).nodeUserMachineResults'></a>

`nodeUserMachineResults` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Node\.PostgreSQL\.Classes\.NodeUserMachineResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.postgresql.classes.nodeusermachineresult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeUserMachineResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The machines of the account\.

<a name='DiGi.Node.WebAPI.Query.PreferredNodeIds(thisSystem.Collections.Generic.IEnumerable_DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult_,DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,DiGi.Node.Classes.NodeStatusOptions,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.DateTimeOffset).packageManifest'></a>

`packageManifest` [DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')

The script of the job\.

<a name='DiGi.Node.WebAPI.Query.PreferredNodeIds(thisSystem.Collections.Generic.IEnumerable_DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult_,DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,DiGi.Node.Classes.NodeStatusOptions,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.DateTimeOffset).nodeJobTarget'></a>

`nodeJobTarget` [DiGi\.Node\.Enums\.NodeJobTarget](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobtarget 'DiGi\.Node\.Enums\.NodeJobTarget')

Which machines may run the job\.

<a name='DiGi.Node.WebAPI.Query.PreferredNodeIds(thisSystem.Collections.Generic.IEnumerable_DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult_,DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,DiGi.Node.Classes.NodeStatusOptions,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.DateTimeOffset).nodeStatusOptions'></a>

`nodeStatusOptions` [DiGi\.Node\.Classes\.NodeStatusOptions](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodestatusoptions 'DiGi\.Node\.Classes\.NodeStatusOptions')

The values the status of a machine is read with\.

<a name='DiGi.Node.WebAPI.Query.PreferredNodeIds(thisSystem.Collections.Generic.IEnumerable_DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult_,DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,DiGi.Node.Classes.NodeStatusOptions,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.DateTimeOffset).nodeHeartbeatSignal'></a>

`nodeHeartbeatSignal` [NodeHeartbeatSignal](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal 'DiGi\.Node\.WebAPI\.Classes\.NodeHeartbeatSignal')

The held heartbeats, to read which machines are connected\.

<a name='DiGi.Node.WebAPI.Query.PreferredNodeIds(thisSystem.Collections.Generic.IEnumerable_DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult_,DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,DiGi.Node.Classes.NodeStatusOptions,DiGi.Node.WebAPI.Classes.NodeHeartbeatSignal,System.DateTimeOffset).dateTimeOffset'></a>

`dateTimeOffset` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

The time now\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The ids of the machines; empty when none is available or fits\.

<a name='DiGi.Node.WebAPI.Query.ReleasesDirectory(string,string)'></a>

## Query\.ReleasesDirectory\(string, string\) Method

Gets the full path of the folder of the releases\. A relative folder is resolved against the folder of the extension \(D10\)\.

```csharp
public static string? ReleasesDirectory(string? directory, string? releasesDirectory);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.ReleasesDirectory(string,string).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder of the extension, or null for the current folder\.

<a name='DiGi.Node.WebAPI.Query.ReleasesDirectory(string,string).releasesDirectory'></a>

`releasesDirectory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder of the published releases, from `Node.json`\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The full path, or null when no folder is configured\.

<a name='DiGi.Node.WebAPI.Query.RequestJsonObject(System.Text.Json.Nodes.JsonObject,System.Type,string)'></a>

## Query\.RequestJsonObject\(JsonObject, Type, string\) Method

Rebuilds the body of a request against the contract it is read into, before anything is constructed from it \(D1, 07 T9\): only the members of the contract are kept, every nested object gets the type the contract declares \- never one the sender names \- every value must have the kind of its member, and no text may hold a control character\.

```csharp
public static System.Text.Json.Nodes.JsonObject? RequestJsonObject(System.Text.Json.Nodes.JsonObject? jsonObject, System.Type? type, string? jsonTextName=null);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.RequestJsonObject(System.Text.Json.Nodes.JsonObject,System.Type,string).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body as it arrived, or null\.

<a name='DiGi.Node.WebAPI.Query.RequestJsonObject(System.Text.Json.Nodes.JsonObject,System.Type,string).type'></a>

`type` [System\.Type](https://learn.microsoft.com/en-us/dotnet/api/system.type 'System\.Type')

The contract the body is read into\.

<a name='DiGi.Node.WebAPI.Query.RequestJsonObject(System.Text.Json.Nodes.JsonObject,System.Type,string).jsonTextName'></a>

`jsonTextName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The member that holds JSON text of its own, where line breaks and tabs are part of the text that was signed, or null\.

#### Returns
[System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')  
The rebuilt body, empty for a null body; null when the body does not fit the contract\.

<a name='DiGi.Node.WebAPI.Query.ServerUploadTypeNames()'></a>

## Query\.ServerUploadTypeNames\(\) Method

Gets the names of the types that may stand inside an object a user uploads \(`server.upload`, 18 §7\)\. They are a fixed list of this release, because an upload is checked as text only: the server never makes objects of what a user sends in order to check it\.

```csharp
public static System.Collections.Generic.List<string> ServerUploadTypeNames();
```

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The full names; empty when the list is missing, so that nothing is allowed\.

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

<a name='DiGi.Node.WebAPI.Query.SessionUserEmailAsync(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,string,System.Threading.CancellationToken)'></a>

## Query\.SessionUserEmailAsync\(SecurityKeyManager, TokenRevocationStore, SessionValidityStore, string, CancellationToken\) Method

Resolves the caller of a route that takes the user session alone: validates a bearer token issued by the user extension and returns the account it carries\. A personal access token is not a session and resolves to no account\. The token checks are the ones of DiGi\.GIS\.WebAPI's `GetUserEmail`, copied here because an extension must not reference another extension\.

Denies by default, through [UserPrincipalAsync\(SecurityKeyManager, TokenRevocationStore, SessionValidityStore, string, CancellationToken\)](DiGi.Node.WebAPI.md#DiGi.Node.WebAPI.Query.UserPrincipalAsync(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,string,System.Threading.CancellationToken) 'DiGi\.Node\.WebAPI\.Query\.UserPrincipalAsync\(DiGi\.WebAPI\.Classes\.SecurityKeyManager, DiGi\.WebAPI\.Classes\.TokenRevocationStore, DiGi\.WebAPI\.Classes\.SessionValidityStore, string, System\.Threading\.CancellationToken\)'): a valid token that carries no usable identity cannot be attributed to a user, so it is a denial (a 401) rather than a write recorded under an empty account. A token that is not a user session - a `digi_node_` session of a machine or a `digi_job_` token - cannot validate here, so a node credential is refused on every `node/user/` route (04 §6).

```csharp
public static System.Threading.Tasks.Task<(string? Email,bool IsUnavailable)> SessionUserEmailAsync(DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager, DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore, DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore, string? authorizationHeader, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.SessionUserEmailAsync(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,string,System.Threading.CancellationToken).securityKeyManager'></a>

`securityKeyManager` [DiGi\.WebAPI\.Classes\.SecurityKeyManager](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.securitykeymanager 'DiGi\.WebAPI\.Classes\.SecurityKeyManager')

The user extension's security key manager; null on a host without it\.

<a name='DiGi.Node.WebAPI.Query.SessionUserEmailAsync(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,string,System.Threading.CancellationToken).tokenRevocationStore'></a>

`tokenRevocationStore` [DiGi\.WebAPI\.Classes\.TokenRevocationStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.tokenrevocationstore 'DiGi\.WebAPI\.Classes\.TokenRevocationStore')

The user extension's token revocation store; null on a host without it\.

<a name='DiGi.Node.WebAPI.Query.SessionUserEmailAsync(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,string,System.Threading.CancellationToken).sessionValidityStore'></a>

`sessionValidityStore` [DiGi\.WebAPI\.Classes\.SessionValidityStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.sessionvaliditystore 'DiGi\.WebAPI\.Classes\.SessionValidityStore')

The user extension's store of the time from which the sessions of an account are valid; null on a host without it\.

<a name='DiGi.Node.WebAPI.Query.SessionUserEmailAsync(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,string,System.Threading.CancellationToken).authorizationHeader'></a>

`authorizationHeader` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The value of the request's `Authorization` header, or null\.

<a name='DiGi.Node.WebAPI.Query.SessionUserEmailAsync(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the lookup\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The [System\.Security\.Claims\.ClaimTypes\.Email](https://learn.microsoft.com/en-us/dotnet/api/system.security.claims.claimtypes.email 'System\.Security\.Claims\.ClaimTypes\.Email') the token carries, or null on every denial path; `IsUnavailable` is true only when a valid token could not be judged, which the route answers with 503\.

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
The lookup key, or null when the code does not hold exactly [DiGi\.Node\.Constants\.Default\.UserCodeLength](https://learn.microsoft.com/en-us/dotnet/api/digi.node.constants.default.usercodelength 'DiGi\.Node\.Constants\.Default\.UserCodeLength') characters of the alphabet\.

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

<a name='DiGi.Node.WebAPI.Query.UserEmailAsync(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator,string,string,System.Threading.CancellationToken)'></a>

## Query\.UserEmailAsync\(SecurityKeyManager, TokenRevocationStore, SessionValidityStore, IAccessTokenValidator, string, string, CancellationToken\) Method

Resolves the caller of a route that accepts both credentials of a user: the session token \([SessionUserEmailAsync\(SecurityKeyManager, TokenRevocationStore, SessionValidityStore, string, CancellationToken\)](DiGi.Node.WebAPI.md#DiGi.Node.WebAPI.Query.SessionUserEmailAsync(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,string,System.Threading.CancellationToken) 'DiGi\.Node\.WebAPI\.Query\.SessionUserEmailAsync\(DiGi\.WebAPI\.Classes\.SecurityKeyManager, DiGi\.WebAPI\.Classes\.TokenRevocationStore, DiGi\.WebAPI\.Classes\.SessionValidityStore, string, System\.Threading\.CancellationToken\)')\) and, when the session does not resolve, a personal access token issued for [scope](DiGi.Node.WebAPI.md#DiGi.Node.WebAPI.Query.UserEmailAsync(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator,string,string,System.Threading.CancellationToken).scope 'DiGi\.Node\.WebAPI\.Query\.UserEmailAsync\(DiGi\.WebAPI\.Classes\.SecurityKeyManager, DiGi\.WebAPI\.Classes\.TokenRevocationStore, DiGi\.WebAPI\.Classes\.SessionValidityStore, DiGi\.WebAPI\.Interfaces\.IAccessTokenValidator, string, string, System\.Threading\.CancellationToken\)\.scope')\.

Only a route that calls this method accepts a token; the table of 04 §6.1 is the only list of those. Denies by default: a host without the user extension passes a null validator, and an unknown, revoked, expired or other-scope token resolves to null. A personal access token is not a session, so a password change is not checked for it here.

```csharp
public static System.Threading.Tasks.Task<(string? Email,bool IsSession,bool IsUnavailable)> UserEmailAsync(DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager, DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore, DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore, DiGi.WebAPI.Interfaces.IAccessTokenValidator? accessTokenValidator, string? authorizationHeader, string scope, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.UserEmailAsync(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator,string,string,System.Threading.CancellationToken).securityKeyManager'></a>

`securityKeyManager` [DiGi\.WebAPI\.Classes\.SecurityKeyManager](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.securitykeymanager 'DiGi\.WebAPI\.Classes\.SecurityKeyManager')

The user extension's security key manager; null on a host without it\.

<a name='DiGi.Node.WebAPI.Query.UserEmailAsync(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator,string,string,System.Threading.CancellationToken).tokenRevocationStore'></a>

`tokenRevocationStore` [DiGi\.WebAPI\.Classes\.TokenRevocationStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.tokenrevocationstore 'DiGi\.WebAPI\.Classes\.TokenRevocationStore')

The user extension's token revocation store; null on a host without it\.

<a name='DiGi.Node.WebAPI.Query.UserEmailAsync(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator,string,string,System.Threading.CancellationToken).sessionValidityStore'></a>

`sessionValidityStore` [DiGi\.WebAPI\.Classes\.SessionValidityStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.sessionvaliditystore 'DiGi\.WebAPI\.Classes\.SessionValidityStore')

The user extension's store of the time from which the sessions of an account are valid; null on a host without it\.

<a name='DiGi.Node.WebAPI.Query.UserEmailAsync(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator,string,string,System.Threading.CancellationToken).accessTokenValidator'></a>

`accessTokenValidator` [DiGi\.WebAPI\.Interfaces\.IAccessTokenValidator](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.interfaces.iaccesstokenvalidator 'DiGi\.WebAPI\.Interfaces\.IAccessTokenValidator')

The user extension's personal access token validator; null on a host without it\.

<a name='DiGi.Node.WebAPI.Query.UserEmailAsync(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator,string,string,System.Threading.CancellationToken).authorizationHeader'></a>

`authorizationHeader` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The value of the request's `Authorization` header, or null\.

<a name='DiGi.Node.WebAPI.Query.UserEmailAsync(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator,string,string,System.Threading.CancellationToken).scope'></a>

`scope` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The scope the route requires of a token, one of [DiGi\.WebAPI\.Constants\.AccessTokenScope](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.constants.accesstokenscope 'DiGi\.WebAPI\.Constants\.AccessTokenScope')\.

<a name='DiGi.Node.WebAPI.Query.UserEmailAsync(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,DiGi.WebAPI.Interfaces.IAccessTokenValidator,string,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the lookup\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The caller's email, or null on every denial path, and whether it came from a session; `IsUnavailable` is true only when a valid session token could not be judged, which the route answers with 503\.

<a name='DiGi.Node.WebAPI.Query.UserPrincipalAsync(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,string,System.Threading.CancellationToken)'></a>

## Query\.UserPrincipalAsync\(SecurityKeyManager, TokenRevocationStore, SessionValidityStore, string, CancellationToken\) Method

Validates a bearer token issued by the user extension and returns the identity it carries, without asking it for an account\.

Denies by default: a missing [DiGi\.WebAPI\.Classes\.SecurityKeyManager](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.securitykeymanager 'DiGi\.WebAPI\.Classes\.SecurityKeyManager'), [DiGi\.WebAPI\.Classes\.TokenRevocationStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.tokenrevocationstore 'DiGi\.WebAPI\.Classes\.TokenRevocationStore') or [DiGi\.WebAPI\.Classes\.SessionValidityStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.sessionvaliditystore 'DiGi\.WebAPI\.Classes\.SessionValidityStore') (a host without the user extension), a missing or malformed `Authorization` header, a failed signature or lifetime check, a revoked `jti`, a token without an account or a time, and a session a password change ended all answer no principal. A session is ended when its user signed in with the password (`auth_time`; `iat` for a token without it) before `users.sessions_valid_from`, compared in whole seconds, so refreshing an ended session does not bring it back. Callers map that to HTTP 401. A failed read of `sessions_valid_from` also answers no principal, but says so apart: the caller answers 503, because the web pages sign the user out on a 401 (DiGi-Organization/DiGi.Node#33).

The principal is where [DiGi\.WebAPI\.Query\.IsSessionFresh\(System\.Security\.Claims\.ClaimsPrincipal,System\.Int32,System\.Nullable\{System\.DateTimeOffset\}\)](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.query.issessionfresh#digi-webapi-query-issessionfresh(system-security-claims-claimsprincipal-system-int32-system-nullable{system-datetimeoffset}) 'DiGi\.WebAPI\.Query\.IsSessionFresh\(System\.Security\.Claims\.ClaimsPrincipal,System\.Int32,System\.Nullable\{System\.DateTimeOffset\}\)') reads the sign-in time: these controllers take no `[Authorize]` and the host never fills `ControllerBase.User`, so the freshness of a session is read from the token this method validated.

```csharp
public static System.Threading.Tasks.Task<(System.Security.Claims.ClaimsPrincipal? ClaimsPrincipal,bool IsUnavailable)> UserPrincipalAsync(DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager, DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore, DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore, string? authorizationHeader, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.WebAPI.Query.UserPrincipalAsync(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,string,System.Threading.CancellationToken).securityKeyManager'></a>

`securityKeyManager` [DiGi\.WebAPI\.Classes\.SecurityKeyManager](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.securitykeymanager 'DiGi\.WebAPI\.Classes\.SecurityKeyManager')

The user extension's security key manager; null on a host without it\.

<a name='DiGi.Node.WebAPI.Query.UserPrincipalAsync(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,string,System.Threading.CancellationToken).tokenRevocationStore'></a>

`tokenRevocationStore` [DiGi\.WebAPI\.Classes\.TokenRevocationStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.tokenrevocationstore 'DiGi\.WebAPI\.Classes\.TokenRevocationStore')

The user extension's token revocation store; null on a host without it\.

<a name='DiGi.Node.WebAPI.Query.UserPrincipalAsync(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,string,System.Threading.CancellationToken).sessionValidityStore'></a>

`sessionValidityStore` [DiGi\.WebAPI\.Classes\.SessionValidityStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.sessionvaliditystore 'DiGi\.WebAPI\.Classes\.SessionValidityStore')

The user extension's store of the time from which the sessions of an account are valid; null on a host without it\.

<a name='DiGi.Node.WebAPI.Query.UserPrincipalAsync(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,string,System.Threading.CancellationToken).authorizationHeader'></a>

`authorizationHeader` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The value of the request's `Authorization` header, or null\.

<a name='DiGi.Node.WebAPI.Query.UserPrincipalAsync(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.WebAPI.Classes.SessionValidityStore,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the lookup\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Security\.Claims\.ClaimsPrincipal](https://learn.microsoft.com/en-us/dotnet/api/system.security.claims.claimsprincipal 'System\.Security\.Claims\.ClaimsPrincipal')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The identity of the token, or null on every denial path; `IsUnavailable` is true only when a valid token could not be judged because `sessions_valid_from` was not read\.