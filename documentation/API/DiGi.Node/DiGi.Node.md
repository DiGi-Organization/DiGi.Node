#### [DiGi\.Node](DiGi.Node.Overview.md 'DiGi\.Node\.Overview')

## DiGi\.Node Namespace
### Classes

<a name='DiGi.Node.Convert'></a>

## Convert Class

Provides the conversions of DiGi Node\.

```csharp
public static class Convert
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Convert
### Methods

<a name='DiGi.Node.Convert.ToSystem_Bytes(thisDiGi.Node.Classes.PackageManifest)'></a>

## Convert\.ToSystem\_Bytes\(this PackageManifest\) Method

Converts a manifest to its canonical bytes, which are the file manifest\.json and what is signed: canonical JSON as UTF\-8 without a byte order mark\.

```csharp
public static byte[]? ToSystem_Bytes(this DiGi.Node.Classes.PackageManifest? packageManifest);
```
#### Parameters

<a name='DiGi.Node.Convert.ToSystem_Bytes(thisDiGi.Node.Classes.PackageManifest).packageManifest'></a>

`packageManifest` [PackageManifest](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageManifest 'DiGi\.Node\.Classes\.PackageManifest')

The manifest\.

#### Returns
[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
The bytes, or null when there is no manifest or it has no canonical form\.

<a name='DiGi.Node.Convert.ToSystem_ECParameters(thisDiGi.Node.Classes.PackageKey)'></a>

## Convert\.ToSystem\_ECParameters\(this PackageKey\) Method

Converts a public key to the parameters of an ECDSA P\-256 key\. Only the 91\-byte SubjectPublicKeyInfo of an uncompressed P\-256 point is accepted; whether the point lies on the curve is checked when the key is used\.

```csharp
public static System.Nullable<System.Security.Cryptography.ECParameters> ToSystem_ECParameters(this DiGi.Node.Classes.PackageKey? packageKey);
```
#### Parameters

<a name='DiGi.Node.Convert.ToSystem_ECParameters(thisDiGi.Node.Classes.PackageKey).packageKey'></a>

`packageKey` [PackageKey](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageKey 'DiGi\.Node\.Classes\.PackageKey')

The public key\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Security\.Cryptography\.ECParameters](https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.ecparameters 'System\.Security\.Cryptography\.ECParameters')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The parameters, or null when the text is not such a key\.

<a name='DiGi.Node.Create'></a>

## Create Class

Provides static factory methods for the objects of DiGi Node\.

```csharp
public static class Create
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Create
### Methods

<a name='DiGi.Node.Create.CapabilityRoutes()'></a>

## Create\.CapabilityRoutes\(\) Method

Creates the table of the API routes each capability opens\. It is compiled into the tray, so a new route needs a tray release\.

The routes are exact, without wildcards, and each names its query parameters: the API ignores an unknown one silently. A capability that opens no route is not in the table. Every call returns a fresh list.

```csharp
public static System.Collections.Generic.List<DiGi.Node.Classes.CapabilityRoute> CapabilityRoutes();
```

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[CapabilityRoute](DiGi.Node.Classes.md#DiGi.Node.Classes.CapabilityRoute 'DiGi\.Node\.Classes\.CapabilityRoute')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The routes\.

<a name='DiGi.Node.Create.NodeMemoryRerun(int,System.Nullable_int_,System.Collections.Generic.IEnumerable_int_)'></a>

## Create\.NodeMemoryRerun\(int, Nullable\<int\>, IEnumerable\<int\>\) Method

Says whether a job that needed more memory can be run again: with twice its limit, at most the signed upper end, when one of the machines gives a job that much \(25 §2, D126\)\.

```csharp
public static DiGi.Node.Classes.NodeMemoryRerun? NodeMemoryRerun(int memoryMiB, System.Nullable<int> memoryMaxMiB, System.Collections.Generic.IEnumerable<int>? budgetMemoryMiBs);
```
#### Parameters

<a name='DiGi.Node.Create.NodeMemoryRerun(int,System.Nullable_int_,System.Collections.Generic.IEnumerable_int_).memoryMiB'></a>

`memoryMiB` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The limit the job had, in MiB\.

<a name='DiGi.Node.Create.NodeMemoryRerun(int,System.Nullable_int_,System.Collections.Generic.IEnumerable_int_).memoryMaxMiB'></a>

`memoryMaxMiB` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The upper end of the signed manifest, or null when the script has none or is a user's\.

<a name='DiGi.Node.Create.NodeMemoryRerun(int,System.Nullable_int_,System.Collections.Generic.IEnumerable_int_).budgetMemoryMiBs'></a>

`budgetMemoryMiBs` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The memory each machine the job may go to gives its jobs, in MiB\.

#### Returns
[NodeMemoryRerun](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeMemoryRerun 'DiGi\.Node\.Classes\.NodeMemoryRerun')  
The answer, or null when the limit of the job is not known\.

<a name='DiGi.Node.Create.NodeNotificationPreferences()'></a>

## Create\.NodeNotificationPreferences\(\) Method

Creates the preferences that count while an account stored none: the defaults of the table in 17 §6, one per category\.

The e-mail column is stored already (D40), so turning e-mail on needs no action of the user; "only for jobs longer than 30 minutes" is a rule of the sender, and the channel is on for jobs. Every call returns a fresh list.

```csharp
public static System.Collections.Generic.List<DiGi.Node.Classes.NodeNotificationPreference> NodeNotificationPreferences();
```

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeNotificationPreference](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeNotificationPreference 'DiGi\.Node\.Classes\.NodeNotificationPreference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The preferences, in the order of the categories\.

<a name='DiGi.Node.Create.NodePermissionSettings()'></a>

## Create\.NodePermissionSettings\(\) Method

Gives the permissions of a subject that has none saved: every run waits for the user's answer \(19 §3\)\.

```csharp
public static DiGi.Node.Classes.NodePermissionSettings NodePermissionSettings();
```

#### Returns
[NodePermissionSettings](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePermissionSettings 'DiGi\.Node\.Classes\.NodePermissionSettings')  
The mode Ask me, with no rule and the default limits\.

<a name='DiGi.Node.Create.NodeRunMachine(string,System.Nullable_int_,DiGi.Node.Classes.NodeBudget,DiGi.Node.Classes.PackageManifest,System.Nullable_int_)'></a>

## Create\.NodeRunMachine\(string, Nullable\<int\>, NodeBudget, PackageManifest, Nullable\<int\>\) Method

Counts what a free machine does with the jobs of one step: the threads it would grant each, as the claim does, and how many it runs at once within its budget \(25 §3\.2\)\.

```csharp
public static DiGi.Node.Classes.NodeRunMachine? NodeRunMachine(string? name, System.Nullable<int> speedSingle, DiGi.Node.Classes.NodeBudget? nodeBudget, DiGi.Node.Classes.PackageManifest? packageManifest, System.Nullable<int> memoryLimitMiB=null);
```
#### Parameters

<a name='DiGi.Node.Create.NodeRunMachine(string,System.Nullable_int_,DiGi.Node.Classes.NodeBudget,DiGi.Node.Classes.PackageManifest,System.Nullable_int_).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the machine\.

<a name='DiGi.Node.Create.NodeRunMachine(string,System.Nullable_int_,DiGi.Node.Classes.NodeBudget,DiGi.Node.Classes.PackageManifest,System.Nullable_int_).speedSingle'></a>

`speedSingle` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

Its single\-thread score, or null when it was not measured\.

<a name='DiGi.Node.Create.NodeRunMachine(string,System.Nullable_int_,DiGi.Node.Classes.NodeBudget,DiGi.Node.Classes.PackageManifest,System.Nullable_int_).nodeBudget'></a>

`nodeBudget` [NodeBudget](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeBudget 'DiGi\.Node\.Classes\.NodeBudget')

What the machine gives jobs\.

<a name='DiGi.Node.Create.NodeRunMachine(string,System.Nullable_int_,DiGi.Node.Classes.NodeBudget,DiGi.Node.Classes.PackageManifest,System.Nullable_int_).packageManifest'></a>

`packageManifest` [PackageManifest](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageManifest 'DiGi\.Node\.Classes\.PackageManifest')

The package of the step\.

<a name='DiGi.Node.Create.NodeRunMachine(string,System.Nullable_int_,DiGi.Node.Classes.NodeBudget,DiGi.Node.Classes.PackageManifest,System.Nullable_int_).memoryLimitMiB'></a>

`memoryLimitMiB` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

A raised memory limit of the job, or null for the limit of the package\.

#### Returns
[NodeRunMachine](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeRunMachine 'DiGi\.Node\.Classes\.NodeRunMachine')  
The machine, or null when it was not measured or takes no job of the package\.

<a name='DiGi.Node.Create.NodeSettingDefinitions()'></a>

## Create\.NodeSettingDefinitions\(\) Method

Creates the list of all settings with their defaults and ranges\. The list is code, not data: without any stored value every limit has its agreed value\. Keys are added, never renamed\.

Every call returns a fresh list.

```csharp
public static System.Collections.Generic.List<DiGi.Node.Classes.NodeSettingDefinition> NodeSettingDefinitions();
```

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeSettingDefinition](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingDefinition 'DiGi\.Node\.Classes\.NodeSettingDefinition')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The settings of the operator, the free choices of a user and the settings at the machine, in the order the documents list them\.

<a name='DiGi.Node.Create.NodeWorkflowBinding(string)'></a>

## Create\.NodeWorkflowBinding\(string\) Method

Takes the text of a binding apart: `$params.name`, `$item`, `step.output` or `step.output[*]` \(18 §5\.1\)\.

```csharp
public static DiGi.Node.Classes.NodeWorkflowBinding? NodeWorkflowBinding(string? binding);
```
#### Parameters

<a name='DiGi.Node.Create.NodeWorkflowBinding(string).binding'></a>

`binding` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The text\.

#### Returns
[NodeWorkflowBinding](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowBinding 'DiGi\.Node\.Classes\.NodeWorkflowBinding')  
The binding, or null when the text has none of the four forms\.

<a name='DiGi.Node.Create.PackageResources(DiGi.Node.Classes.PackageResources)'></a>

## Create\.PackageResources\(PackageResources\) Method

Creates the reservation of one job with the defaults filled in: one thread at least, as many as are free preferred, and one process\.

```csharp
public static DiGi.Node.Classes.PackageResources PackageResources(DiGi.Node.Classes.PackageResources? packageResources);
```
#### Parameters

<a name='DiGi.Node.Create.PackageResources(DiGi.Node.Classes.PackageResources).packageResources'></a>

`packageResources` [PackageResources](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageResources 'DiGi\.Node\.Classes\.PackageResources')

The declared resources, or null when the package declares none\.

#### Returns
[PackageResources](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageResources 'DiGi\.Node\.Classes\.PackageResources')  
The complete resources; no value is null\.

<a name='DiGi.Node.Modify'></a>

## Modify Class

Provides the methods that change an object of DiGi Node\.

```csharp
public static class Modify
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Modify
### Methods

<a name='DiGi.Node.Modify.AppendCanonicalJson(thisSystem.Text.StringBuilder,System.Text.Json.Nodes.JsonNode)'></a>

## Modify\.AppendCanonicalJson\(this StringBuilder, JsonNode\) Method

Appends the canonical form of a JSON node: keys in ordinal order at every level, no whitespace outside strings, object members without a value left out, whole numbers only\.

Strings are escaped here and not by the serializer, whose escaping may change with its version. Only the quotation mark, the backslash and control characters are escaped.

```csharp
public static bool AppendCanonicalJson(this System.Text.StringBuilder? stringBuilder, System.Text.Json.Nodes.JsonNode? jsonNode);
```
#### Parameters

<a name='DiGi.Node.Modify.AppendCanonicalJson(thisSystem.Text.StringBuilder,System.Text.Json.Nodes.JsonNode).stringBuilder'></a>

`stringBuilder` [System\.Text\.StringBuilder](https://learn.microsoft.com/en-us/dotnet/api/system.text.stringbuilder 'System\.Text\.StringBuilder')

The text to append to\.

<a name='DiGi.Node.Modify.AppendCanonicalJson(thisSystem.Text.StringBuilder,System.Text.Json.Nodes.JsonNode).jsonNode'></a>

`jsonNode` [System\.Text\.Json\.Nodes\.JsonNode](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonnode 'System\.Text\.Json\.Nodes\.JsonNode')

The node; null is written as a JSON null\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the node was appended; false when it has no canonical form, and the text is then not usable\.

<a name='DiGi.Node.Query'></a>

## Query Class

Provides read\-only queries for the objects of DiGi Node\.

```csharp
public static class Query
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Query
### Methods

<a name='DiGi.Node.Query.ConsentSignatureBytes(System.Guid,string,string)'></a>

## Query\.ConsentSignatureBytes\(Guid, string, string\) Method

The text a machine signs to replace its consent: the purpose, the machine, the challenge and the SHA\-256 \(hexadecimal\) of the consent text exactly as sent, one per line\.

```csharp
public static byte[]? ConsentSignatureBytes(System.Guid nodeId, string? challenge, string? consent);
```
#### Parameters

<a name='DiGi.Node.Query.ConsentSignatureBytes(System.Guid,string,string).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the machine\.

<a name='DiGi.Node.Query.ConsentSignatureBytes(System.Guid,string,string).challenge'></a>

`challenge` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The challenge of the server\.

<a name='DiGi.Node.Query.ConsentSignatureBytes(System.Guid,string,string).consent'></a>

`consent` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The consent JSON text as sent\.

#### Returns
[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
The UTF\-8 bytes of the text, or null when a part is missing or the challenge holds a line break\.

<a name='DiGi.Node.Query.CpuPercent(System.Nullable_int_)'></a>

## Query\.CpuPercent\(Nullable\<int\>\) Method

Gets the processor load to store for a reported one\.

```csharp
public static System.Nullable<int> CpuPercent(System.Nullable<int> cpuPercent);
```
#### Parameters

<a name='DiGi.Node.Query.CpuPercent(System.Nullable_int_).cpuPercent'></a>

`cpuPercent` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The reported load in percent\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The load, or null when it is missing or outside 0\-100\.

<a name='DiGi.Node.Query.CpuPercent(thisDiGi.Node.Classes.Node,DiGi.Node.Enums.NodeStatus)'></a>

## Query\.CpuPercent\(this Node, NodeStatus\) Method

Gets the processor load of a machine to show beside its status\.

```csharp
public static System.Nullable<int> CpuPercent(this DiGi.Node.Classes.Node? node, DiGi.Node.Enums.NodeStatus nodeStatus);
```
#### Parameters

<a name='DiGi.Node.Query.CpuPercent(thisDiGi.Node.Classes.Node,DiGi.Node.Enums.NodeStatus).node'></a>

`node` [Node](DiGi.Node.Classes.md#DiGi.Node.Classes.Node 'DiGi\.Node\.Classes\.Node')

The machine\.

<a name='DiGi.Node.Query.CpuPercent(thisDiGi.Node.Classes.Node,DiGi.Node.Enums.NodeStatus).nodeStatus'></a>

`nodeStatus` [NodeStatus](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeStatus 'DiGi\.Node\.Enums\.NodeStatus')

The derived status of the machine\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The load, or null when it is unknown or the status means that the last value is old\.

<a name='DiGi.Node.Query.IsArtifactFileName(string)'></a>

## Query\.IsArtifactFileName\(string\) Method

Determines whether a text may be the file name of an artifact \(18 §4\.1\)\. The name is a label and never a path, but it must be harmless where somebody uses it as one\.

```csharp
public static bool IsArtifactFileName(string? fileName);
```
#### Parameters

<a name='DiGi.Node.Query.IsArtifactFileName(string).fileName'></a>

`fileName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file name\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True for 1 to 255 characters without a slash, backslash, colon, control character or dot or space at the end, that are no device of Windows; otherwise, false\.

<a name='DiGi.Node.Query.IsCapabilityAllowed(string,DiGi.Node.Enums.PackageTrust)'></a>

## Query\.IsCapabilityAllowed\(string, PackageTrust\) Method

Determines whether a package of a trust level may have a capability\. This is the ceiling compiled into the tray: a server can ask for less, never for more\.

Everything not named here is refused, so an unknown name, every `gis.write.*` and [NetworkAny](DiGi.Node.Constants.md#DiGi.Node.Constants.Capability.NetworkAny 'DiGi\.Node\.Constants\.Capability\.NetworkAny') are.

```csharp
public static bool IsCapabilityAllowed(string? capability, DiGi.Node.Enums.PackageTrust packageTrust);
```
#### Parameters

<a name='DiGi.Node.Query.IsCapabilityAllowed(string,DiGi.Node.Enums.PackageTrust).capability'></a>

`capability` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The capability, compared exactly\.

<a name='DiGi.Node.Query.IsCapabilityAllowed(string,DiGi.Node.Enums.PackageTrust).packageTrust'></a>

`packageTrust` [PackageTrust](DiGi.Node.Enums.md#DiGi.Node.Enums.PackageTrust 'DiGi\.Node\.Enums\.PackageTrust')

The trust level of the package\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the capability is allowed; otherwise, false\.

<a name='DiGi.Node.Query.IsMediaType(string)'></a>

## Query\.IsMediaType\(string\) Method

Determines whether a text is a media type without parameters, such as `text/csv`\. It becomes a header of a download, so nothing else is taken\.

```csharp
public static bool IsMediaType(string? mediaType);
```
#### Parameters

<a name='DiGi.Node.Query.IsMediaType(string).mediaType'></a>

`mediaType` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The text\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True for a type and a subtype of letters, digits and the signs of RFC 6838, together at most 127 characters; otherwise, false\.

<a name='DiGi.Node.Query.IsNodeAlarmData(thisSystem.Text.Json.Nodes.JsonObject)'></a>

## Query\.IsNodeAlarmData\(this JsonObject\) Method

Says whether the data of an operator alarm is allowed to be stored and told \(17 §3\.6, D92\): it carries the text of the alarm and the name of the machine or step, never a job's input, result or log\.

The rule is by form, so a value that is not a name cannot hide in it: the data is a flat object, every value is a string of at most 200 characters, a number or a boolean, and the object holds a non-blank string `alarm` and is at most 4 KiB when written as JSON (the limit of the data of an event).

```csharp
public static bool IsNodeAlarmData(this System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Query.IsNodeAlarmData(thisSystem.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The data of the alarm, or null\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the data may be stored and told; false for null, a missing or blank `alarm`, a nested value or one that is too long, and an object over 4 KiB\.

<a name='DiGi.Node.Query.IsNodePermissionAllowable(thisDiGi.Node.Enums.NodePermissionAction)'></a>

## Query\.IsNodePermissionAllowable\(this NodePermissionAction\) Method

Says whether an action can be allowed without asking\. Changing shared data and running a script DiGi has not signed never can \(19 §2\)\.

```csharp
public static bool IsNodePermissionAllowable(this DiGi.Node.Enums.NodePermissionAction nodePermissionAction);
```
#### Parameters

<a name='DiGi.Node.Query.IsNodePermissionAllowable(thisDiGi.Node.Enums.NodePermissionAction).nodePermissionAction'></a>

`nodePermissionAction` [NodePermissionAction](DiGi.Node.Enums.md#DiGi.Node.Enums.NodePermissionAction 'DiGi\.Node\.Enums\.NodePermissionAction')

The action\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
False for those two and for no action\.

<a name='DiGi.Node.Query.IsNodePermissionLoosened(thisDiGi.Node.Classes.NodePermissionSettings,DiGi.Node.Classes.NodePermissionSettings)'></a>

## Query\.IsNodePermissionLoosened\(this NodePermissionSettings, NodePermissionSettings\) Method

Says whether new permissions let a subject do anything more than the old ones, which needs a fresh session \(19 §6\)\. It
compares the answers of every action for every script and machine a rule of either side names, and for any other\.

```csharp
public static bool IsNodePermissionLoosened(this DiGi.Node.Classes.NodePermissionSettings? nodePermissionSettings_Old, DiGi.Node.Classes.NodePermissionSettings? nodePermissionSettings_New);
```
#### Parameters

<a name='DiGi.Node.Query.IsNodePermissionLoosened(thisDiGi.Node.Classes.NodePermissionSettings,DiGi.Node.Classes.NodePermissionSettings).nodePermissionSettings_Old'></a>

`nodePermissionSettings_Old` [NodePermissionSettings](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePermissionSettings 'DiGi\.Node\.Classes\.NodePermissionSettings')

The permissions in force; null when they cannot be read\.

<a name='DiGi.Node.Query.IsNodePermissionLoosened(thisDiGi.Node.Classes.NodePermissionSettings,DiGi.Node.Classes.NodePermissionSettings).nodePermissionSettings_New'></a>

`nodePermissionSettings_New` [NodePermissionSettings](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePermissionSettings 'DiGi\.Node\.Classes\.NodePermissionSettings')

The new permissions\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True for a new allow or ask, a removed stricter rule, or a higher limit\.

<a name='DiGi.Node.Query.IsNodeSignatureValid(string,byte[],string)'></a>

## Query\.IsNodeSignatureValid\(string, byte\[\], string\) Method

Checks a signature of a machine: ECDSA P\-256 with SHA\-256 in IEEE P1363 encoding \(64 bytes\)\.

```csharp
public static bool IsNodeSignatureValid(string? publicKey, byte[]? bytes, string? signature);
```
#### Parameters

<a name='DiGi.Node.Query.IsNodeSignatureValid(string,byte[],string).publicKey'></a>

`publicKey` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The public key of the machine, Base64 SubjectPublicKeyInfo\.

<a name='DiGi.Node.Query.IsNodeSignatureValid(string,byte[],string).bytes'></a>

`bytes` [System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The signed text, see for example [SessionSignatureBytes\(Guid, string\)](DiGi.Node.md#DiGi.Node.Query.SessionSignatureBytes(System.Guid,string) 'DiGi\.Node\.Query\.SessionSignatureBytes\(System\.Guid, string\)')\.

<a name='DiGi.Node.Query.IsNodeSignatureValid(string,byte[],string).signature'></a>

`signature` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The signature, Base64\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the signature is valid; false for any missing or unreadable part\.

<a name='DiGi.Node.Query.IsPackagePathValid(string)'></a>

## Query\.IsPackagePathValid\(string\) Method

Determines whether the path of a package file is safe to extract on Windows: relative, with forward slashes, inside one of the package folders, and without a segment Windows would read as something else\.

```csharp
public static bool IsPackagePathValid(string? path);
```
#### Parameters

<a name='DiGi.Node.Query.IsPackagePathValid(string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path from the manifest\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the path is safe; otherwise, false\.

<a name='DiGi.Node.Query.IsPortName(string)'></a>

## Query\.IsPortName\(string\) Method

Determines whether a text may name an input or output of a step, a step or a parameter of a workflow: a small letter, then letters and digits of ASCII\. A name is a folder on the machine and a part of a binding, so nothing else is allowed\.

```csharp
public static bool IsPortName(string? name);
```
#### Parameters

<a name='DiGi.Node.Query.IsPortName(string).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the name is allowed; otherwise, false\.

<a name='DiGi.Node.Query.IsReleaseFileName(string)'></a>

## Query\.IsReleaseFileName\(string\) Method

Determines whether a name is one of the files of a release that everybody may download: the signed index, the installer, or a full or delta package of the channel `stable`\. Anything else is refused, so neither a path nor another file of the folder can be asked for\.

```csharp
public static bool IsReleaseFileName(string? fileName);
```
#### Parameters

<a name='DiGi.Node.Query.IsReleaseFileName(string).fileName'></a>

`fileName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name, compared with its case\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True for a file of a release; otherwise, false\.

<a name='DiGi.Node.Query.IsServerStepName(string)'></a>

## Query\.IsServerStepName\(string\) Method

Tells whether a name belongs to a step that the server itself runs \(18 §7\)\.

```csharp
public static bool IsServerStepName(string? name);
```
#### Parameters

<a name='DiGi.Node.Query.IsServerStepName(string).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of a package or step\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True for the name of a server step, whether or not this release has it\.

<a name='DiGi.Node.Query.IsSha256(string)'></a>

## Query\.IsSha256\(string\) Method

Determines whether a text is a SHA\-256 as the protocol writes it\. The id of an artifact names a file on the server, so nothing else may reach a path\.

```csharp
public static bool IsSha256(string? sha256);
```
#### Parameters

<a name='DiGi.Node.Query.IsSha256(string).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The text\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True for 64 lower\-case hexadecimal digits; otherwise, false\.

<a name='DiGi.Node.Query.IsSignatureValid(thisDiGi.Node.Classes.PackageKey,byte[],DiGi.Node.Classes.PackageSignature)'></a>

## Query\.IsSignatureValid\(this PackageKey, byte\[\], PackageSignature\) Method

Determines whether a signature over some bytes was made with a key\. The signature must be ECDSA P\-256 with SHA\-256 in IEEE P1363 encoding \(64 bytes\) and name the key\.

```csharp
public static bool IsSignatureValid(this DiGi.Node.Classes.PackageKey? packageKey, byte[]? bytes, DiGi.Node.Classes.PackageSignature? packageSignature);
```
#### Parameters

<a name='DiGi.Node.Query.IsSignatureValid(thisDiGi.Node.Classes.PackageKey,byte[],DiGi.Node.Classes.PackageSignature).packageKey'></a>

`packageKey` [PackageKey](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageKey 'DiGi\.Node\.Classes\.PackageKey')

The public key\.

<a name='DiGi.Node.Query.IsSignatureValid(thisDiGi.Node.Classes.PackageKey,byte[],DiGi.Node.Classes.PackageSignature).bytes'></a>

`bytes` [System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The signed bytes\.

<a name='DiGi.Node.Query.IsSignatureValid(thisDiGi.Node.Classes.PackageKey,byte[],DiGi.Node.Classes.PackageSignature).packageSignature'></a>

`packageSignature` [PackageSignature](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageSignature 'DiGi\.Node\.Classes\.PackageSignature')

The signature\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the signature is valid; false otherwise, also for a missing value or an unusable key\.

<a name='DiGi.Node.Query.IsValid(thisDiGi.Node.Classes.PackageKeyList,System.DateTimeOffset)'></a>

## Query\.IsValid\(this PackageKeyList, DateTimeOffset\) Method

Determines whether a key list still counts\. This checks the time only: the caller has already checked the signature of the list and its serial\.

```csharp
public static bool IsValid(this DiGi.Node.Classes.PackageKeyList? packageKeyList, System.DateTimeOffset now);
```
#### Parameters

<a name='DiGi.Node.Query.IsValid(thisDiGi.Node.Classes.PackageKeyList,System.DateTimeOffset).packageKeyList'></a>

`packageKeyList` [PackageKeyList](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageKeyList 'DiGi\.Node\.Classes\.PackageKeyList')

The key list\.

<a name='DiGi.Node.Query.IsValid(thisDiGi.Node.Classes.PackageKeyList,System.DateTimeOffset).now'></a>

`now` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

The current time\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True until the end of its validity; false without a list or without an end\.

<a name='DiGi.Node.Query.IsVersionNewer(string,string)'></a>

## Query\.IsVersionNewer\(string, string\) Method

Determines whether a version is higher than the installed one\. An equal or lower version is never an update, whoever offers it\.

```csharp
public static bool IsVersionNewer(string? version, string? version_Installed);
```
#### Parameters

<a name='DiGi.Node.Query.IsVersionNewer(string,string).version'></a>

`version` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The offered version\. One that cannot be read is not newer\.

<a name='DiGi.Node.Query.IsVersionNewer(string,string).version_Installed'></a>

`version_Installed` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The installed version\. Nothing is newer than one that is missing or cannot be read\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the offered version is higher; otherwise, false\.

<a name='DiGi.Node.Query.IsVersionSupported(string,string)'></a>

## Query\.IsVersionSupported\(string, string\) Method

Determines whether an application version is at least the minimum version\. Versions are compared as numbers, and a missing part counts as 0, so "1\.0" equals "1\.0\.0"\.

```csharp
public static bool IsVersionSupported(string? version, string? minimumVersion);
```
#### Parameters

<a name='DiGi.Node.Query.IsVersionSupported(string,string).version'></a>

`version` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version of the application\. One that cannot be read is not supported\.

<a name='DiGi.Node.Query.IsVersionSupported(string,string).minimumVersion'></a>

`minimumVersion` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The minimum version, or null when there is none\. One that cannot be read supports nothing\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the version is supported; otherwise, false\.

<a name='DiGi.Node.Query.IsWindowsDeviceName(string)'></a>

## Query\.IsWindowsDeviceName\(string\) Method

Determines whether Windows reads a file name as a device, such as `nul` or `com1`, also with an extension or with spaces before it\.

```csharp
public static bool IsWindowsDeviceName(string? fileName);
```
#### Parameters

<a name='DiGi.Node.Query.IsWindowsDeviceName(string).fileName'></a>

`fileName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file name, without a folder\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the name is a device; otherwise, false\.

<a name='DiGi.Node.Query.KeyListSignatureBytes(byte[])'></a>

## Query\.KeyListSignatureBytes\(byte\[\]\) Method

The bytes a release key signs for the list of server keys: the purpose, a line break and the bytes of the list\.

```csharp
public static byte[]? KeyListSignatureBytes(byte[]? bytes);
```
#### Parameters

<a name='DiGi.Node.Query.KeyListSignatureBytes(byte[]).bytes'></a>

`bytes` [System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The exact bytes of the list\.

#### Returns
[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
The bytes to sign, or null when there is nothing to sign\.

<a name='DiGi.Node.Query.KeyPublicHash(string)'></a>

## Query\.KeyPublicHash\(string\) Method

The identity of a public key in `node.node_session.key_public_hash`: the SHA\-256 \(hexadecimal\) of the key text exactly as it is stored, Base64 SubjectPublicKeyInfo\.

Hashing the stored text, not the decoded key, keeps the value reproducible from the database row alone.

```csharp
public static string? KeyPublicHash(string? publicKey);
```
#### Parameters

<a name='DiGi.Node.Query.KeyPublicHash(string).publicKey'></a>

`publicKey` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The public key of a machine, Base64 SubjectPublicKeyInfo\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The hash, lowercase hexadecimal, or null when the key is missing\.

<a name='DiGi.Node.Query.KeyRotationSignatureBytes(System.Guid,string,string)'></a>

## Query\.KeyRotationSignatureBytes\(Guid, string, string\) Method

The text both the old and the new key sign to rotate the key: the purpose, the machine, the challenge and the new public key, one per line\.

```csharp
public static byte[]? KeyRotationSignatureBytes(System.Guid nodeId, string? challenge, string? newPublicKey);
```
#### Parameters

<a name='DiGi.Node.Query.KeyRotationSignatureBytes(System.Guid,string,string).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the machine\.

<a name='DiGi.Node.Query.KeyRotationSignatureBytes(System.Guid,string,string).challenge'></a>

`challenge` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The challenge of the server\.

<a name='DiGi.Node.Query.KeyRotationSignatureBytes(System.Guid,string,string).newPublicKey'></a>

`newPublicKey` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The new public key, Base64 SubjectPublicKeyInfo\.

#### Returns
[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
The UTF\-8 bytes of the text, or null when a part is missing or holds a line break\.

<a name='DiGi.Node.Query.MapRejectionMessage(thisDiGi.Node.Classes.PackageMap,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_)'></a>

## Query\.MapRejectionMessage\(this PackageMap, IEnumerable\<PackagePort\>\) Method

Gets the first rule the map of a manifest breaks \(25 §5\.2\)\.

```csharp
public static string? MapRejectionMessage(this DiGi.Node.Classes.PackageMap? packageMap, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.PackagePort>? packagePorts_Output);
```
#### Parameters

<a name='DiGi.Node.Query.MapRejectionMessage(thisDiGi.Node.Classes.PackageMap,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_).packageMap'></a>

`packageMap` [PackageMap](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageMap 'DiGi\.Node\.Classes\.PackageMap')

The map, or null when the package has none\.

<a name='DiGi.Node.Query.MapRejectionMessage(thisDiGi.Node.Classes.PackageMap,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_).packagePorts_Output'></a>

`packagePorts_Output` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[PackagePort](DiGi.Node.Classes.md#DiGi.Node.Classes.PackagePort 'DiGi\.Node\.Classes\.PackagePort')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The outputs of the package\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The broken rule, or null when there is no map or it keeps them all\.

<a name='DiGi.Node.Query.MaxAttempts(thisDiGi.Node.Classes.PackageExecution,DiGi.Node.Enums.PackageTrust)'></a>

## Query\.MaxAttempts\(this PackageExecution, PackageTrust\) Method

Gets the number of claims a job may take, after the cap of the trust level: 1 when the package is not idempotent, at most 5 for a system package and 3 for a user package\.

The server sets [Idempotent](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageExecution.Idempotent 'DiGi\.Node\.Classes\.PackageExecution\.Idempotent') for every step before it calls this, because a step is idempotent by construction.

```csharp
public static int MaxAttempts(this DiGi.Node.Classes.PackageExecution? packageExecution, DiGi.Node.Enums.PackageTrust packageTrust);
```
#### Parameters

<a name='DiGi.Node.Query.MaxAttempts(thisDiGi.Node.Classes.PackageExecution,DiGi.Node.Enums.PackageTrust).packageExecution'></a>

`packageExecution` [PackageExecution](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageExecution 'DiGi\.Node\.Classes\.PackageExecution')

The execution rules of the package, or null for a package that is not idempotent\.

<a name='DiGi.Node.Query.MaxAttempts(thisDiGi.Node.Classes.PackageExecution,DiGi.Node.Enums.PackageTrust).packageTrust'></a>

`packageTrust` [PackageTrust](DiGi.Node.Enums.md#DiGi.Node.Enums.PackageTrust 'DiGi\.Node\.Enums\.PackageTrust')

The trust level of the package\.

#### Returns
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')  
The number of claims; 0 for an unknown trust level\.

<a name='DiGi.Node.Query.MaxFailedCount(thisDiGi.Node.Classes.NodeWorkflowFailurePolicy,int)'></a>

## Query\.MaxFailedCount\(this NodeWorkflowFailurePolicy, int\) Method

Gets the number of elements of a mapped step that may fail before the workflow fails \(D101\)\. A share is rounded down, but allows at least one element\.

```csharp
public static int MaxFailedCount(this DiGi.Node.Classes.NodeWorkflowFailurePolicy? nodeWorkflowFailurePolicy, int elementCount);
```
#### Parameters

<a name='DiGi.Node.Query.MaxFailedCount(thisDiGi.Node.Classes.NodeWorkflowFailurePolicy,int).nodeWorkflowFailurePolicy'></a>

`nodeWorkflowFailurePolicy` [NodeWorkflowFailurePolicy](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowFailurePolicy 'DiGi\.Node\.Classes\.NodeWorkflowFailurePolicy')

The policy of the step, or null for none\.

<a name='DiGi.Node.Query.MaxFailedCount(thisDiGi.Node.Classes.NodeWorkflowFailurePolicy,int).elementCount'></a>

`elementCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of elements of the step\.

#### Returns
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')  
The number; 0 without a policy and for a policy that sets both limits or one out of range\.

<a name='DiGi.Node.Query.MemberView(thisDiGi.Node.Classes.Node)'></a>

## Query\.MemberView\(this Node\) Method

Gives the copy of a machine a member of a shared machine may see \(15 §7\): the name it was given, its status input, its tray version and the hardware a member needs to choose it\.

Removed: the Windows machine name and version, the accounts, the live load, the settings only the person at the machine decides about, and every date that tells when somebody uses it.

```csharp
public static DiGi.Node.Classes.Node? MemberView(this DiGi.Node.Classes.Node? node);
```
#### Parameters

<a name='DiGi.Node.Query.MemberView(thisDiGi.Node.Classes.Node).node'></a>

`node` [Node](DiGi.Node.Classes.md#DiGi.Node.Classes.Node 'DiGi\.Node\.Classes\.Node')

The machine as the server holds it\.

#### Returns
[Node](DiGi.Node.Classes.md#DiGi.Node.Classes.Node 'DiGi\.Node\.Classes\.Node')  
The reduced copy, or null for null\.

<a name='DiGi.Node.Query.NodeArtifactContentResult(System.IO.Stream,DiGi.Node.Enums.NodeArtifactKind,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_string_,long,int,System.Threading.CancellationToken)'></a>

## Query\.NodeArtifactContentResult\(Stream, NodeArtifactKind, IEnumerable\<string\>, IEnumerable\<string\>, long, int, CancellationToken\) Method

Reads the whole uncompressed content of an artifact once and gets its id, its size and the types of its elements, or the first rule it breaks \(18 §4\.1, §4\.4\)\.

The names of the types are read as text. No type is looked up and no object is made, so checking a hostile upload runs none of its code. The content is not kept: only a token that is longer than the buffer makes the buffer grow, up to a fixed limit.

```csharp
public static DiGi.Node.Classes.NodeArtifactContentResult NodeArtifactContentResult(System.IO.Stream? stream, DiGi.Node.Enums.NodeArtifactKind nodeArtifactKind, System.Collections.Generic.IEnumerable<string>? typeNames, System.Collections.Generic.IEnumerable<string>? typeNames_Closure, long maxContentBytes=1073741824L, int maxElementCount=1000000, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.Query.NodeArtifactContentResult(System.IO.Stream,DiGi.Node.Enums.NodeArtifactKind,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_string_,long,int,System.Threading.CancellationToken).stream'></a>

`stream` [System\.IO\.Stream](https://learn.microsoft.com/en-us/dotnet/api/system.io.stream 'System\.IO\.Stream')

The uncompressed content from its start, which is left open\. A failure to read it is thrown, because it says nothing about the content\.

<a name='DiGi.Node.Query.NodeArtifactContentResult(System.IO.Stream,DiGi.Node.Enums.NodeArtifactKind,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_string_,long,int,System.Threading.CancellationToken).nodeArtifactKind'></a>

`nodeArtifactKind` [NodeArtifactKind](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeArtifactKind 'DiGi\.Node\.Enums\.NodeArtifactKind')

What the artifact holds\. It is a part of the id\.

<a name='DiGi.Node.Query.NodeArtifactContentResult(System.IO.Stream,DiGi.Node.Enums.NodeArtifactKind,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_string_,long,int,System.Threading.CancellationToken).typeNames'></a>

`typeNames` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The full names of the types an element may have\. Null or empty allows none\.

<a name='DiGi.Node.Query.NodeArtifactContentResult(System.IO.Stream,DiGi.Node.Enums.NodeArtifactKind,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_string_,long,int,System.Threading.CancellationToken).typeNames_Closure'></a>

`typeNames_Closure` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The full names of the types that may stand inside an element besides those of the elements, or null for no others\. A generic type is allowed when its definition and every argument are\.

<a name='DiGi.Node.Query.NodeArtifactContentResult(System.IO.Stream,DiGi.Node.Enums.NodeArtifactKind,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_string_,long,int,System.Threading.CancellationToken).maxContentBytes'></a>

`maxContentBytes` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The most bytes that are read\.

<a name='DiGi.Node.Query.NodeArtifactContentResult(System.IO.Stream,DiGi.Node.Enums.NodeArtifactKind,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_string_,long,int,System.Threading.CancellationToken).maxElementCount'></a>

`maxElementCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The most elements an artifact of objects may have\.

<a name='DiGi.Node.Query.NodeArtifactContentResult(System.IO.Stream,DiGi.Node.Enums.NodeArtifactKind,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_string_,long,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token, asked before each read\.

#### Returns
[NodeArtifactContentResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeArtifactContentResult 'DiGi\.Node\.Classes\.NodeArtifactContentResult')  
What was found; its message is null only when the content keeps every rule\.

<a name='DiGi.Node.Query.NodeEventCategory(DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity)'></a>

## Query\.NodeEventCategory\(NodeEventType, NodeEventSeverity\) Method

Gets the category of an event, the group it has in the feed and in the notification preferences \(17 §6\)\.

The severity decides first: a Security event is always [Security](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeEventCategory.Security 'DiGi\.Node\.Enums\.NodeEventCategory\.Security'), so it cannot be put in a group that is muted, a Decision is [Decisions](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeEventCategory.Decisions 'DiGi\.Node\.Enums\.NodeEventCategory\.Decisions') and an Info event is [Info](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeEventCategory.Info 'DiGi\.Node\.Enums\.NodeEventCategory\.Info'). The alarm of the operator is [Operator](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeEventCategory.Operator 'DiGi\.Node\.Enums\.NodeEventCategory\.Operator') whatever its severity. For the rest the type decides.

```csharp
public static DiGi.Node.Enums.NodeEventCategory NodeEventCategory(DiGi.Node.Enums.NodeEventType nodeEventType, DiGi.Node.Enums.NodeEventSeverity nodeEventSeverity);
```
#### Parameters

<a name='DiGi.Node.Query.NodeEventCategory(DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity).nodeEventType'></a>

`nodeEventType` [NodeEventType](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeEventType 'DiGi\.Node\.Enums\.NodeEventType')

What happened\.

<a name='DiGi.Node.Query.NodeEventCategory(DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity).nodeEventSeverity'></a>

`nodeEventSeverity` [NodeEventSeverity](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeEventSeverity 'DiGi\.Node\.Enums\.NodeEventSeverity')

How loudly it is told\.

#### Returns
[NodeEventCategory](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeEventCategory 'DiGi\.Node\.Enums\.NodeEventCategory')  
The category, or [Undefined](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeEventCategory.Undefined 'DiGi\.Node\.Enums\.NodeEventCategory\.Undefined') for an event of no type or of a type this version does not know\.

<a name='DiGi.Node.Query.NodeEventCursor(long,System.Guid)'></a>

## Query\.NodeEventCursor\(long, Guid\) Method

Gets the place of one event in the feed of an account, as the event route takes it in `before` to list the older ones \(04 §6\)\.

It holds the serial and the id, because several events of one transaction share their serial. A caller passes it back as it got it.

```csharp
public static string NodeEventCursor(long serial, System.Guid id);
```
#### Parameters

<a name='DiGi.Node.Query.NodeEventCursor(long,System.Guid).serial'></a>

`serial` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The serial of the event \([NodeEventSerial\(this Nullable&lt;DateTimeOffset&gt;\)](DiGi.Node.md#DiGi.Node.Query.NodeEventSerial(thisSystem.Nullable_System.DateTimeOffset_) 'DiGi\.Node\.Query\.NodeEventSerial\(this System\.Nullable\<System\.DateTimeOffset\>\)')\)\.

<a name='DiGi.Node.Query.NodeEventCursor(long,System.Guid).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the event\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The cursor\.

<a name='DiGi.Node.Query.NodeEventDataText(thisSystem.Text.Json.Nodes.JsonObject,string)'></a>

## Query\.NodeEventDataText\(this JsonObject, string\) Method

Reads one value of the data of an event as text that is safe to put into a sentence\.

The data of an event carries names chosen by others (a machine, a script), so the text has no control characters and is at most 100 characters long. Numbers are written with the invariant culture. A value that is not a string, a number or a boolean reads as missing.

```csharp
public static string? NodeEventDataText(this System.Text.Json.Nodes.JsonObject? jsonObject, string? key);
```
#### Parameters

<a name='DiGi.Node.Query.NodeEventDataText(thisSystem.Text.Json.Nodes.JsonObject,string).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The data of the event, or null\.

<a name='DiGi.Node.Query.NodeEventDataText(thisSystem.Text.Json.Nodes.JsonObject,string).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the value\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The text, or null when the data is null, the value is missing, empty or not a plain value\.

<a name='DiGi.Node.Query.NodeEventSerial(thisSystem.Nullable_System.DateTimeOffset_)'></a>

## Query\.NodeEventSerial\(this Nullable\<DateTimeOffset\>\) Method

Gets the serial of an event \(04 §3\): the microseconds since 1970\-01\-01 of the time it was written\. The same number the heartbeat answers as `eventSerial` and the event routes take as `after`, so it only grows as events are written\.

```csharp
public static System.Nullable<long> NodeEventSerial(this System.Nullable<System.DateTimeOffset> createdAt);
```
#### Parameters

<a name='DiGi.Node.Query.NodeEventSerial(thisSystem.Nullable_System.DateTimeOffset_).createdAt'></a>

`createdAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The time the event was written, or null\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The serial, or null when the time is unknown\.

<a name='DiGi.Node.Query.NodeEventText(DiGi.Node.Enums.NodeEventType,string,DiGi.Node.Enums.NodeEventActor)'></a>

## Query\.NodeEventText\(NodeEventType, string, NodeEventActor\) Method

Renders the sentence of an event in English from its type and its data \(17 §7\.1\)\. One place for the feed, the tray, e\-mail and the Assistant\.

Only the fields a sentence names are read, each through [NodeEventDataText\(this JsonObject, string\)](DiGi.Node.md#DiGi.Node.Query.NodeEventDataText(thisSystem.Text.Json.Nodes.JsonObject,string) 'DiGi\.Node\.Query\.NodeEventDataText\(this System\.Text\.Json\.Nodes\.JsonObject, string\)'), so a value the data carries that nobody planned for - a secret, a job input - never reaches the text. A value that is missing leaves the sentence shorter, never broken, and an event of a type without text still reads as a sentence. The names in the data are chosen by others and are text, not markup.

```csharp
public static string NodeEventText(DiGi.Node.Enums.NodeEventType nodeEventType, string? dataJson, DiGi.Node.Enums.NodeEventActor nodeEventActor=DiGi.Node.Enums.NodeEventActor.Undefined);
```
#### Parameters

<a name='DiGi.Node.Query.NodeEventText(DiGi.Node.Enums.NodeEventType,string,DiGi.Node.Enums.NodeEventActor).nodeEventType'></a>

`nodeEventType` [NodeEventType](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeEventType 'DiGi\.Node\.Enums\.NodeEventType')

What happened\.

<a name='DiGi.Node.Query.NodeEventText(DiGi.Node.Enums.NodeEventType,string,DiGi.Node.Enums.NodeEventActor).dataJson'></a>

`dataJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The data of the event as JSON, or null; text that is not a JSON object reads as no data\.

<a name='DiGi.Node.Query.NodeEventText(DiGi.Node.Enums.NodeEventType,string,DiGi.Node.Enums.NodeEventActor).nodeEventActor'></a>

`nodeEventActor` [NodeEventActor](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeEventActor 'DiGi\.Node\.Enums\.NodeEventActor')

Who caused the event; it adds "by you" and the like to the sentences that tell who started a job\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The sentence, never empty\.

<a name='DiGi.Node.Query.NodeFitItems(thisDiGi.Node.Classes.NodeSpecification,DiGi.Node.Classes.MachineRequirement,bool,int,System.Nullable_int_)'></a>

## Query\.NodeFitItems\(this NodeSpecification, MachineRequirement, bool, int, Nullable\<int\>\) Method

Gets every value of one requirement a machine does not meet\. An unknown value of the machine never meets a requirement, except the download speed, which is not compared until it is measured\.

The battery is not part of this, because it is a live value: see [NodeFitResult\(this NodeSpecification, PackageRequirements, int, Nullable&lt;bool&gt;, Nullable&lt;bool&gt;, Nullable&lt;int&gt;\)](DiGi.Node.md#DiGi.Node.Query.NodeFitResult(thisDiGi.Node.Classes.NodeSpecification,DiGi.Node.Classes.PackageRequirements,int,System.Nullable_bool_,System.Nullable_bool_,System.Nullable_int_) 'DiGi\.Node\.Query\.NodeFitResult\(this DiGi\.Node\.Classes\.NodeSpecification, DiGi\.Node\.Classes\.PackageRequirements, int, System\.Nullable\<bool\>, System\.Nullable\<bool\>, System\.Nullable\<int\>\)').

```csharp
public static System.Collections.Generic.List<DiGi.Node.Classes.NodeFitItem> NodeFitItems(this DiGi.Node.Classes.NodeSpecification? nodeSpecification, DiGi.Node.Classes.MachineRequirement? machineRequirement, bool isMinimum, int maxCpuPercent, System.Nullable<int> downKbps=null);
```
#### Parameters

<a name='DiGi.Node.Query.NodeFitItems(thisDiGi.Node.Classes.NodeSpecification,DiGi.Node.Classes.MachineRequirement,bool,int,System.Nullable_int_).nodeSpecification'></a>

`nodeSpecification` [NodeSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSpecification 'DiGi\.Node\.Classes\.NodeSpecification')

The specification of the machine\.

<a name='DiGi.Node.Query.NodeFitItems(thisDiGi.Node.Classes.NodeSpecification,DiGi.Node.Classes.MachineRequirement,bool,int,System.Nullable_int_).machineRequirement'></a>

`machineRequirement` [MachineRequirement](DiGi.Node.Classes.md#DiGi.Node.Classes.MachineRequirement 'DiGi\.Node\.Classes\.MachineRequirement')

The requirement, or null when there is none\.

<a name='DiGi.Node.Query.NodeFitItems(thisDiGi.Node.Classes.NodeSpecification,DiGi.Node.Classes.MachineRequirement,bool,int,System.Nullable_int_).isMinimum'></a>

`isMinimum` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The answer whether the requirement is a minimum\. The download speed is compared only in a recommendation\.

<a name='DiGi.Node.Query.NodeFitItems(thisDiGi.Node.Classes.NodeSpecification,DiGi.Node.Classes.MachineRequirement,bool,int,System.Nullable_int_).maxCpuPercent'></a>

`maxCpuPercent` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The processor share for jobs in percent, set at the machine\.

<a name='DiGi.Node.Query.NodeFitItems(thisDiGi.Node.Classes.NodeSpecification,DiGi.Node.Classes.MachineRequirement,bool,int,System.Nullable_int_).downKbps'></a>

`downKbps` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The measured download speed in kbit/s, or null when it is not measured\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeFitItem](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeFitItem 'DiGi\.Node\.Classes\.NodeFitItem')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The unmet values; empty when there are none\.

<a name='DiGi.Node.Query.NodeFitResult(thisDiGi.Node.Classes.NodeSpecification,DiGi.Node.Classes.PackageRequirements,int,System.Nullable_bool_,System.Nullable_bool_,System.Nullable_int_)'></a>

## Query\.NodeFitResult\(this NodeSpecification, PackageRequirements, int, Nullable\<bool\>, Nullable\<bool\>, Nullable\<int\>\) Method

Gets the verdict whether a machine can run a package\. The claim of the server applies the minimums in SQL, so a change here needs the same change there\.

```csharp
public static DiGi.Node.Classes.NodeFitResult NodeFitResult(this DiGi.Node.Classes.NodeSpecification? nodeSpecification, DiGi.Node.Classes.PackageRequirements? packageRequirements, int maxCpuPercent, System.Nullable<bool> onBattery=null, System.Nullable<bool> runOnBattery=null, System.Nullable<int> downKbps=null);
```
#### Parameters

<a name='DiGi.Node.Query.NodeFitResult(thisDiGi.Node.Classes.NodeSpecification,DiGi.Node.Classes.PackageRequirements,int,System.Nullable_bool_,System.Nullable_bool_,System.Nullable_int_).nodeSpecification'></a>

`nodeSpecification` [NodeSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSpecification 'DiGi\.Node\.Classes\.NodeSpecification')

The specification of the machine\. Without one nothing fits\.

<a name='DiGi.Node.Query.NodeFitResult(thisDiGi.Node.Classes.NodeSpecification,DiGi.Node.Classes.PackageRequirements,int,System.Nullable_bool_,System.Nullable_bool_,System.Nullable_int_).packageRequirements'></a>

`packageRequirements` [PackageRequirements](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageRequirements 'DiGi\.Node\.Classes\.PackageRequirements')

The requirements of the package, or null when it has none\.

<a name='DiGi.Node.Query.NodeFitResult(thisDiGi.Node.Classes.NodeSpecification,DiGi.Node.Classes.PackageRequirements,int,System.Nullable_bool_,System.Nullable_bool_,System.Nullable_int_).maxCpuPercent'></a>

`maxCpuPercent` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The processor share for jobs in percent, set at the machine\.

<a name='DiGi.Node.Query.NodeFitResult(thisDiGi.Node.Classes.NodeSpecification,DiGi.Node.Classes.PackageRequirements,int,System.Nullable_bool_,System.Nullable_bool_,System.Nullable_int_).onBattery'></a>

`onBattery` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The live answer whether the machine is on battery; null counts as no, because a desktop reports none\.

<a name='DiGi.Node.Query.NodeFitResult(thisDiGi.Node.Classes.NodeSpecification,DiGi.Node.Classes.PackageRequirements,int,System.Nullable_bool_,System.Nullable_bool_,System.Nullable_int_).runOnBattery'></a>

`runOnBattery` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The setting at the machine whether jobs run on battery; null counts as no\.

<a name='DiGi.Node.Query.NodeFitResult(thisDiGi.Node.Classes.NodeSpecification,DiGi.Node.Classes.PackageRequirements,int,System.Nullable_bool_,System.Nullable_bool_,System.Nullable_int_).downKbps'></a>

`downKbps` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The measured download speed in kbit/s, or null when it is not measured\.

#### Returns
[NodeFitResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeFitResult 'DiGi\.Node\.Classes\.NodeFitResult')  
The verdict with every unmet value, minimums first\.

<a name='DiGi.Node.Query.NodeJobCount(int,System.Nullable_int_)'></a>

## Query\.NodeJobCount\(int, Nullable\<int\>\) Method

Gets the number of jobs a mapped step needs: one for each full or partial batch of elements\. The caller compares it with `workflows.maxJobsPerStep` \(D87\)\.

```csharp
public static System.Nullable<int> NodeJobCount(int elementCount, System.Nullable<int> batchSize);
```
#### Parameters

<a name='DiGi.Node.Query.NodeJobCount(int,System.Nullable_int_).elementCount'></a>

`elementCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of elements\.

<a name='DiGi.Node.Query.NodeJobCount(int,System.Nullable_int_).batchSize'></a>

`batchSize` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The number of elements one job takes, or null for one\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The number of jobs, or null when a number is out of range\.

<a name='DiGi.Node.Query.NodeJobStatus(thisDiGi.Node.Classes.NodeJob,System.DateTimeOffset,int,System.Nullable_System.DateTimeOffset_)'></a>

## Query\.NodeJobStatus\(this NodeJob, DateTimeOffset, int, Nullable\<DateTimeOffset\>\) Method

Derives the status of a job that counts now, as the sweep of the server will store it: a job whose lease ran out is interrupted, and one that was being cancelled is cancelled, or queued again when it was handed back\.

```csharp
public static DiGi.Node.Enums.NodeJobStatus NodeJobStatus(this DiGi.Node.Classes.NodeJob? nodeJob, System.DateTimeOffset now, int leaseSeconds, System.Nullable<System.DateTimeOffset> graceEndsAt=null);
```
#### Parameters

<a name='DiGi.Node.Query.NodeJobStatus(thisDiGi.Node.Classes.NodeJob,System.DateTimeOffset,int,System.Nullable_System.DateTimeOffset_).nodeJob'></a>

`nodeJob` [NodeJob](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJob 'DiGi\.Node\.Classes\.NodeJob')

The job\.

<a name='DiGi.Node.Query.NodeJobStatus(thisDiGi.Node.Classes.NodeJob,System.DateTimeOffset,int,System.Nullable_System.DateTimeOffset_).now'></a>

`now` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

The current time\.

<a name='DiGi.Node.Query.NodeJobStatus(thisDiGi.Node.Classes.NodeJob,System.DateTimeOffset,int,System.Nullable_System.DateTimeOffset_).leaseSeconds'></a>

`leaseSeconds` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of seconds a lease lasts without a renewal\.

<a name='DiGi.Node.Query.NodeJobStatus(thisDiGi.Node.Classes.NodeJob,System.DateTimeOffset,int,System.Nullable_System.DateTimeOffset_).graceEndsAt'></a>

`graceEndsAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The end of the time after a server start in which no lease runs out, or null when there is none\.

#### Returns
[NodeJobStatus](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeJobStatus 'DiGi\.Node\.Enums\.NodeJobStatus')  
The status, or [Undefined](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeJobStatus.Undefined 'DiGi\.Node\.Enums\.NodeJobStatus\.Undefined') when there is no job\.

<a name='DiGi.Node.Query.NodeLoadLevel(System.Nullable_int_)'></a>

## Query\.NodeLoadLevel\(Nullable\<int\>\) Method

Gets the level of a processor load\.

```csharp
public static DiGi.Node.Enums.NodeLoadLevel NodeLoadLevel(System.Nullable<int> cpuPercent);
```
#### Parameters

<a name='DiGi.Node.Query.NodeLoadLevel(System.Nullable_int_).cpuPercent'></a>

`cpuPercent` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The load in percent\.

#### Returns
[NodeLoadLevel](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeLoadLevel 'DiGi\.Node\.Enums\.NodeLoadLevel')  
Low below 60 %, elevated below 85 %, otherwise high; [Undefined](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeLoadLevel.Undefined 'DiGi\.Node\.Enums\.NodeLoadLevel\.Undefined') when the load is missing or outside 0\-100\.

<a name='DiGi.Node.Query.NodeMemoKey(string,System.Collections.Generic.IEnumerable_string_,string,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.IReadOnlyList_string__)'></a>

## Query\.NodeMemoKey\(string, IEnumerable\<string\>, string, IReadOnlyDictionary\<string,IReadOnlyList\<string\>\>\) Method

Gets the key under which the outputs of a deterministic step are found again \(18 §5\.4\): the SHA\-256 over the package, its tools, the parameters in canonical form and the inputs by name\. The caller looks it up for one account only\.

Two texts of the same parameters give one key when they differ in white space or in the order of members. Numbers count as they are written, so 1 and 1.0 give two keys: the step then runs once more, and never gets a wrong result.

```csharp
public static string? NodeMemoKey(string? packageSha256, System.Collections.Generic.IEnumerable<string>? toolSha256s, string? parametersJson, System.Collections.Generic.IReadOnlyDictionary<string,System.Collections.Generic.IReadOnlyList<string>>? inputs);
```
#### Parameters

<a name='DiGi.Node.Query.NodeMemoKey(string,System.Collections.Generic.IEnumerable_string_,string,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.IReadOnlyList_string__).packageSha256'></a>

`packageSha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 of the package\.

<a name='DiGi.Node.Query.NodeMemoKey(string,System.Collections.Generic.IEnumerable_string_,string,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.IReadOnlyList_string__).toolSha256s'></a>

`toolSha256s` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The SHA\-256 of each tool package, or null for none\. Their order does not count\.

<a name='DiGi.Node.Query.NodeMemoKey(string,System.Collections.Generic.IEnumerable_string_,string,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.IReadOnlyList_string__).parametersJson'></a>

`parametersJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The parameters of the step as JSON text, or null for none\.

<a name='DiGi.Node.Query.NodeMemoKey(string,System.Collections.Generic.IEnumerable_string_,string,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.IReadOnlyList_string__).inputs'></a>

`inputs` [System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

The ids of the artifacts of each input, in their order, or null for none\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The key as lower\-case hexadecimal, or null when a part is missing or cannot be read\. A step without a key always runs\.

<a name='DiGi.Node.Query.NodeNotificationChannels(DiGi.Node.Enums.NodeEventCategory)'></a>

## Query\.NodeNotificationChannels\(NodeEventCategory\) Method

Gets the channels a category always reaches, which no preference can switch off \(17 §1 rule 4 and §6\)\.

Security reaches the bell, the tray and e-mail; a decision the bell and the tray; the alarms of the operator the bell. The feed is not a channel: it keeps everything.

```csharp
public static System.Collections.Generic.List<DiGi.Node.Enums.NodeNotificationChannel> NodeNotificationChannels(DiGi.Node.Enums.NodeEventCategory nodeEventCategory);
```
#### Parameters

<a name='DiGi.Node.Query.NodeNotificationChannels(DiGi.Node.Enums.NodeEventCategory).nodeEventCategory'></a>

`nodeEventCategory` [NodeEventCategory](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeEventCategory 'DiGi\.Node\.Enums\.NodeEventCategory')

The category\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeNotificationChannel](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeNotificationChannel 'DiGi\.Node\.Enums\.NodeNotificationChannel')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The channels in the order of their values; empty for a category that can be muted entirely\.

<a name='DiGi.Node.Query.NodeNotificationPreferences(System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeNotificationPreference_)'></a>

## Query\.NodeNotificationPreferences\(IEnumerable\<NodeNotificationPreference\>\) Method

Gets the preferences that count for an account: the stored ones over the defaults of 17 §6, with the channels that cannot be muted always on\.

A category the account stored replaces its default; a category it did not store keeps the default. A channel the server does not know (D63) and a category the server does not know are kept as they were stored, never dropped. A channel listed twice counts once, and the channels are in the order of their values.

```csharp
public static System.Collections.Generic.List<DiGi.Node.Classes.NodeNotificationPreference> NodeNotificationPreferences(System.Collections.Generic.IEnumerable<DiGi.Node.Classes.NodeNotificationPreference>? nodeNotificationPreferences);
```
#### Parameters

<a name='DiGi.Node.Query.NodeNotificationPreferences(System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeNotificationPreference_).nodeNotificationPreferences'></a>

`nodeNotificationPreferences` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[NodeNotificationPreference](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeNotificationPreference 'DiGi\.Node\.Classes\.NodeNotificationPreference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The stored preferences, or null for none\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeNotificationPreference](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeNotificationPreference 'DiGi\.Node\.Classes\.NodeNotificationPreference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
One preference per default category, in the order of the defaults, then the stored ones of other categories in the order of their values\.

<a name='DiGi.Node.Query.NodePermissionDefault(thisDiGi.Node.Enums.NodePermissionMode,DiGi.Node.Enums.NodePermissionAction,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodePermissionChoice_)'></a>

## Query\.NodePermissionDefault\(this NodePermissionMode, NodePermissionAction, IEnumerable\<NodePermissionChoice\>\) Method

Says what the mode alone answers for an action, with no rule \(19 §2 and §3\)\.

```csharp
public static DiGi.Node.Enums.NodePermission NodePermissionDefault(this DiGi.Node.Enums.NodePermissionMode nodePermissionMode, DiGi.Node.Enums.NodePermissionAction nodePermissionAction, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.NodePermissionChoice>? nodePermissionChoices=null);
```
#### Parameters

<a name='DiGi.Node.Query.NodePermissionDefault(thisDiGi.Node.Enums.NodePermissionMode,DiGi.Node.Enums.NodePermissionAction,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodePermissionChoice_).nodePermissionMode'></a>

`nodePermissionMode` [NodePermissionMode](DiGi.Node.Enums.md#DiGi.Node.Enums.NodePermissionMode 'DiGi\.Node\.Enums\.NodePermissionMode')

The mode\.

<a name='DiGi.Node.Query.NodePermissionDefault(thisDiGi.Node.Enums.NodePermissionMode,DiGi.Node.Enums.NodePermissionAction,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodePermissionChoice_).nodePermissionAction'></a>

`nodePermissionAction` [NodePermissionAction](DiGi.Node.Enums.md#DiGi.Node.Enums.NodePermissionAction 'DiGi\.Node\.Enums\.NodePermissionAction')

The action\.

<a name='DiGi.Node.Query.NodePermissionDefault(thisDiGi.Node.Enums.NodePermissionMode,DiGi.Node.Enums.NodePermissionAction,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodePermissionChoice_).nodePermissionChoices'></a>

`nodePermissionChoices` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[NodePermissionChoice](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePermissionChoice 'DiGi\.Node\.Classes\.NodePermissionChoice')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The choices of the mode Custom; not read in another mode\.

#### Returns
[NodePermission](DiGi.Node.Enums.md#DiGi.Node.Enums.NodePermission 'DiGi\.Node\.Enums\.NodePermission')  
The answer; [Deny](DiGi.Node.Enums.md#DiGi.Node.Enums.NodePermission.Deny 'DiGi\.Node\.Enums\.NodePermission\.Deny') for a mode or an action it does not know\.

<a name='DiGi.Node.Query.NodePermissionLimits(thisDiGi.Node.Classes.NodePermissionSettings)'></a>

## Query\.NodePermissionLimits\(this NodePermissionSettings\) Method

Gives the limits in force for one AI subject: what the user changed, and the defaults for the rest \(19 §4\)\.

```csharp
public static DiGi.Node.Classes.NodePermissionLimits NodePermissionLimits(this DiGi.Node.Classes.NodePermissionSettings? nodePermissionSettings);
```
#### Parameters

<a name='DiGi.Node.Query.NodePermissionLimits(thisDiGi.Node.Classes.NodePermissionSettings).nodePermissionSettings'></a>

`nodePermissionSettings` [NodePermissionSettings](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePermissionSettings 'DiGi\.Node\.Classes\.NodePermissionSettings')

The permissions of the subject\.

#### Returns
[NodePermissionLimits](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePermissionLimits 'DiGi\.Node\.Classes\.NodePermissionLimits')  
The limits, each with a value\.

<a name='DiGi.Node.Query.NodePermissionResult(thisDiGi.Node.Classes.NodePermissionSettings,DiGi.Node.Enums.NodePermissionAction,string,DiGi.Node.Enums.PackageTrust,System.Collections.Generic.IEnumerable_System.Guid_)'></a>

## Query\.NodePermissionResult\(this NodePermissionSettings, NodePermissionAction, string, PackageTrust, IEnumerable\<Guid\>\) Method

Answers whether an AI subject may do something: the one function of the page, the Assistant and the tokens \(19 §4\)\.
Deny comes before ask and ask before allow: of the matching rules the strictest wins, and only when none matches does
the mode decide\. With several machines the strictest answer among them wins, so a request for "any machine" is allowed
only when every machine it could go to is\. A script DiGi has not signed also needs the answer of
[RunUnsignedScript](DiGi.Node.Enums.md#DiGi.Node.Enums.NodePermissionAction.RunUnsignedScript 'DiGi\.Node\.Enums\.NodePermissionAction\.RunUnsignedScript')\.

```csharp
public static DiGi.Node.Classes.NodePermissionResult NodePermissionResult(this DiGi.Node.Classes.NodePermissionSettings? nodePermissionSettings, DiGi.Node.Enums.NodePermissionAction nodePermissionAction, string? packageName=null, DiGi.Node.Enums.PackageTrust packageTrust=DiGi.Node.Enums.PackageTrust.Undefined, System.Collections.Generic.IEnumerable<System.Guid>? nodeIds=null);
```
#### Parameters

<a name='DiGi.Node.Query.NodePermissionResult(thisDiGi.Node.Classes.NodePermissionSettings,DiGi.Node.Enums.NodePermissionAction,string,DiGi.Node.Enums.PackageTrust,System.Collections.Generic.IEnumerable_System.Guid_).nodePermissionSettings'></a>

`nodePermissionSettings` [NodePermissionSettings](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePermissionSettings 'DiGi\.Node\.Classes\.NodePermissionSettings')

The permissions of the subject; null when they cannot be read, which denies\.

<a name='DiGi.Node.Query.NodePermissionResult(thisDiGi.Node.Classes.NodePermissionSettings,DiGi.Node.Enums.NodePermissionAction,string,DiGi.Node.Enums.PackageTrust,System.Collections.Generic.IEnumerable_System.Guid_).nodePermissionAction'></a>

`nodePermissionAction` [NodePermissionAction](DiGi.Node.Enums.md#DiGi.Node.Enums.NodePermissionAction 'DiGi\.Node\.Enums\.NodePermissionAction')

The action\.

<a name='DiGi.Node.Query.NodePermissionResult(thisDiGi.Node.Classes.NodePermissionSettings,DiGi.Node.Enums.NodePermissionAction,string,DiGi.Node.Enums.PackageTrust,System.Collections.Generic.IEnumerable_System.Guid_).packageName'></a>

`packageName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the script, or null when the action is about none\.

<a name='DiGi.Node.Query.NodePermissionResult(thisDiGi.Node.Classes.NodePermissionSettings,DiGi.Node.Enums.NodePermissionAction,string,DiGi.Node.Enums.PackageTrust,System.Collections.Generic.IEnumerable_System.Guid_).packageTrust'></a>

`packageTrust` [PackageTrust](DiGi.Node.Enums.md#DiGi.Node.Enums.PackageTrust 'DiGi\.Node\.Enums\.PackageTrust')

The trust level of the script\.

<a name='DiGi.Node.Query.NodePermissionResult(thisDiGi.Node.Classes.NodePermissionSettings,DiGi.Node.Enums.NodePermissionAction,string,DiGi.Node.Enums.PackageTrust,System.Collections.Generic.IEnumerable_System.Guid_).nodeIds'></a>

`nodeIds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The machines the request could go to; null or none when no machine is involved\.

#### Returns
[NodePermissionResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePermissionResult 'DiGi\.Node\.Classes\.NodePermissionResult')  
The answer, with the rule that gave it\.

<a name='DiGi.Node.Query.NodePermissionSettingsError(thisDiGi.Node.Classes.NodePermissionSettings,long,long,long)'></a>

## Query\.NodePermissionSettingsError\(this NodePermissionSettings, long, long, long\) Method

Says why permissions cannot be saved \(19 §2 and §4\)\.

```csharp
public static string? NodePermissionSettingsError(this DiGi.Node.Classes.NodePermissionSettings? nodePermissionSettings, long maxActiveJobs, long maxJobsPerHour, long maxRunningWorkflows);
```
#### Parameters

<a name='DiGi.Node.Query.NodePermissionSettingsError(thisDiGi.Node.Classes.NodePermissionSettings,long,long,long).nodePermissionSettings'></a>

`nodePermissionSettings` [NodePermissionSettings](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePermissionSettings 'DiGi\.Node\.Classes\.NodePermissionSettings')

The permissions\.

<a name='DiGi.Node.Query.NodePermissionSettingsError(thisDiGi.Node.Classes.NodePermissionSettings,long,long,long).maxActiveJobs'></a>

`maxActiveJobs` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The limit of the account on active jobs, which a subject cannot pass\.

<a name='DiGi.Node.Query.NodePermissionSettingsError(thisDiGi.Node.Classes.NodePermissionSettings,long,long,long).maxJobsPerHour'></a>

`maxJobsPerHour` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The limit of the account on new jobs in an hour\.

<a name='DiGi.Node.Query.NodePermissionSettingsError(thisDiGi.Node.Classes.NodePermissionSettings,long,long,long).maxRunningWorkflows'></a>

`maxRunningWorkflows` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The limit of the account on running workflows\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The reason, or null when they can be saved\.

<a name='DiGi.Node.Query.NodeRankKey(DiGi.Node.Enums.NodeFit,DiGi.Node.Enums.NodeStatus,bool,bool,int,System.Nullable_int_)'></a>

## Query\.NodeRankKey\(NodeFit, NodeStatus, bool, bool, int, Nullable\<int\>\) Method

Builds the sort key of one machine for one script; machines are ordered ascending by this key, so the smaller key is the better machine\.

The key ranks in this order: a machine without a rank (no fit or undefined fit) comes last, then the default machine, then the fit of the script, then the availability, then the ownership, then the queue length and finally the speed.

```csharp
public static (int NoRank,int Default,int Fit,int Availability,int Shared,int Queued,long Speed) NodeRankKey(DiGi.Node.Enums.NodeFit nodeFit, DiGi.Node.Enums.NodeStatus nodeStatus, bool isDefault, bool isOwn, int queuedJobs, System.Nullable<int> speed);
```
#### Parameters

<a name='DiGi.Node.Query.NodeRankKey(DiGi.Node.Enums.NodeFit,DiGi.Node.Enums.NodeStatus,bool,bool,int,System.Nullable_int_).nodeFit'></a>

`nodeFit` [NodeFit](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeFit 'DiGi\.Node\.Enums\.NodeFit')

The fit of the machine for the script; a machine that does not fit or has no fit gets no rank and comes last\.

<a name='DiGi.Node.Query.NodeRankKey(DiGi.Node.Enums.NodeFit,DiGi.Node.Enums.NodeStatus,bool,bool,int,System.Nullable_int_).nodeStatus'></a>

`nodeStatus` [NodeStatus](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeStatus 'DiGi\.Node\.Enums\.NodeStatus')

The status of the machine; only an available machine can be the default one\.

<a name='DiGi.Node.Query.NodeRankKey(DiGi.Node.Enums.NodeFit,DiGi.Node.Enums.NodeStatus,bool,bool,int,System.Nullable_int_).isDefault'></a>

`isDefault` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The answer whether the machine is the default machine of the script\.

<a name='DiGi.Node.Query.NodeRankKey(DiGi.Node.Enums.NodeFit,DiGi.Node.Enums.NodeStatus,bool,bool,int,System.Nullable_int_).isOwn'></a>

`isOwn` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The answer whether the machine belongs to the current user; a foreign machine sorts later\.

<a name='DiGi.Node.Query.NodeRankKey(DiGi.Node.Enums.NodeFit,DiGi.Node.Enums.NodeStatus,bool,bool,int,System.Nullable_int_).queuedJobs'></a>

`queuedJobs` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of jobs queued on the machine; fewer jobs sort first\.

<a name='DiGi.Node.Query.NodeRankKey(DiGi.Node.Enums.NodeFit,DiGi.Node.Enums.NodeStatus,bool,bool,int,System.Nullable_int_).speed'></a>

`speed` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The speed score of the machine, or null when it has no score yet; a faster machine sorts first and a machine without a score sorts last among equals\.

#### Returns
[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')  
The sort key \(NoRank, Default, Fit, Availability, Shared, Queued, Speed\), ordered ascending\.

<a name='DiGi.Node.Query.NodeRunEstimate(thisSystem.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeRunStep_)'></a>

## Query\.NodeRunEstimate\(this IEnumerable\<NodeRunStep\>\) Method

Estimates a run from the caller's own finished jobs, the amount of work and the free machines \(25 §3\.2, D127\)\.

Each finished job gives one value of work per unit without the speed of its machine: `cpu_seconds × speed_single / units`. A step takes `units × work / Σ(speed_single × threads)` over the machines that get its jobs, the fastest first. The range goes from the 25th to the 75th percentile, and covers both when jobs with other granted threads disagree; steps run one after another, so their times add up. The bounds are rounded to 5 minutes under an hour and 10 minutes above.

A step whose work is not counted, such as a single script, takes its elements as its units.

```csharp
public static DiGi.Node.Classes.NodeRunEstimate? NodeRunEstimate(this System.Collections.Generic.IEnumerable<DiGi.Node.Classes.NodeRunStep>? nodeRunSteps);
```
#### Parameters

<a name='DiGi.Node.Query.NodeRunEstimate(thisSystem.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeRunStep_).nodeRunSteps'></a>

`nodeRunSteps` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[NodeRunStep](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeRunStep 'DiGi\.Node\.Classes\.NodeRunStep')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The steps the machines run\.

#### Returns
[NodeRunEstimate](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeRunEstimate 'DiGi\.Node\.Classes\.NodeRunEstimate')  
The estimate, without a range when a step has fewer than three finished jobs, no free machine or an unknown amount; null when no step runs on a machine\.

<a name='DiGi.Node.Query.NodeRunSetupDifferences(thisDiGi.Node.Classes.NodeRunSetup,string,string,string,System.Collections.Generic.IEnumerable_string_,System.Nullable_bool_)'></a>

## Query\.NodeRunSetupDifferences\(this NodeRunSetup, string, string, string, IEnumerable\<string\>, Nullable\<bool\>\) Method

What differs between a saved setup and the last time it ran \(the table of 25 §6\)\. Any difference keeps the setup from starting at once\.

```csharp
public static System.Collections.Generic.List<DiGi.Node.Classes.NodeRunSetupDifference>? NodeRunSetupDifferences(this DiGi.Node.Classes.NodeRunSetup? nodeRunSetup, string? version_Newest, string? parametersSchemaJson, string? machineMessage, System.Collections.Generic.IEnumerable<string>? artifactIds_Missing, System.Nullable<bool> isSharedDataWriter);
```
#### Parameters

<a name='DiGi.Node.Query.NodeRunSetupDifferences(thisDiGi.Node.Classes.NodeRunSetup,string,string,string,System.Collections.Generic.IEnumerable_string_,System.Nullable_bool_).nodeRunSetup'></a>

`nodeRunSetup` [NodeRunSetup](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeRunSetup 'DiGi\.Node\.Classes\.NodeRunSetup')

The setup\.

<a name='DiGi.Node.Query.NodeRunSetupDifferences(thisDiGi.Node.Classes.NodeRunSetup,string,string,string,System.Collections.Generic.IEnumerable_string_,System.Nullable_bool_).version_Newest'></a>

`version_Newest` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The newest enabled version of the script, or null when no version can run\.

<a name='DiGi.Node.Query.NodeRunSetupDifferences(thisDiGi.Node.Classes.NodeRunSetup,string,string,string,System.Collections.Generic.IEnumerable_string_,System.Nullable_bool_).parametersSchemaJson'></a>

`parametersSchemaJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The parameter schema of that version\.

<a name='DiGi.Node.Query.NodeRunSetupDifferences(thisDiGi.Node.Classes.NodeRunSetup,string,string,string,System.Collections.Generic.IEnumerable_string_,System.Nullable_bool_).machineMessage'></a>

`machineMessage` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Why the chosen machine cannot take the run, or null when it can or none is chosen\.

<a name='DiGi.Node.Query.NodeRunSetupDifferences(thisDiGi.Node.Classes.NodeRunSetup,string,string,string,System.Collections.Generic.IEnumerable_string_,System.Nullable_bool_).artifactIds_Missing'></a>

`artifactIds_Missing` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The input files of the parameters that are no longer stored\.

<a name='DiGi.Node.Query.NodeRunSetupDifferences(thisDiGi.Node.Classes.NodeRunSetup,string,string,string,System.Collections.Generic.IEnumerable_string_,System.Nullable_bool_).isSharedDataWriter'></a>

`isSharedDataWriter` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

Whether the account may write shared data now; null for a script that writes none\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeRunSetupDifference](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeRunSetupDifference 'DiGi\.Node\.Classes\.NodeRunSetupDifference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The differences in the order of the table; empty when the setup may start at once; null without a setup\.

<a name='DiGi.Node.Query.NodeSettingConflict(System.Collections.Generic.IReadOnlyDictionary_string,long_)'></a>

## Query\.NodeSettingConflict\(IReadOnlyDictionary\<string,long\>\) Method

Finds the first pair of settings that depend on each other and is broken by the given values\.

Two pairs depend on each other, each written as (lower key, upper key): the value of the lower key must not be above the value of the upper key. The pairs are ('retention.outputDays', 'retention.jobDays') and ('workflows.maxRunning', 'jobs.maxActive'), checked in that order. A key that [values](DiGi.Node.md#DiGi.Node.Query.NodeSettingConflict(System.Collections.Generic.IReadOnlyDictionary_string,long_).values 'DiGi\.Node\.Query\.NodeSettingConflict\(System\.Collections\.Generic\.IReadOnlyDictionary\<string,long\>\)\.values') does not hold takes the DefaultValue of its definition from [NodeSettingDefinitions\(\)](DiGi.Node.md#DiGi.Node.Create.NodeSettingDefinitions() 'DiGi\.Node\.Create\.NodeSettingDefinitions\(\)'). Equal values are allowed.

```csharp
public static System.Collections.Generic.List<string>? NodeSettingConflict(System.Collections.Generic.IReadOnlyDictionary<string,long>? values);
```
#### Parameters

<a name='DiGi.Node.Query.NodeSettingConflict(System.Collections.Generic.IReadOnlyDictionary_string,long_).values'></a>

`values` [System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

The effective values, mapped by setting key; a key it does not hold takes the default of its definition\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The two keys of the first broken pair, the lower one first, or null when no pair is broken or [values](DiGi.Node.md#DiGi.Node.Query.NodeSettingConflict(System.Collections.Generic.IReadOnlyDictionary_string,long_).values 'DiGi\.Node\.Query\.NodeSettingConflict\(System\.Collections\.Generic\.IReadOnlyDictionary\<string,long\>\)\.values') is null\.

<a name='DiGi.Node.Query.NodeSettingDefinition(string)'></a>

## Query\.NodeSettingDefinition\(string\) Method

Gets the definition of a setting by its key\.

The key is compared as it is written: keys are added, never renamed, and a different case is another key.

```csharp
public static DiGi.Node.Classes.NodeSettingDefinition? NodeSettingDefinition(string? key);
```
#### Parameters

<a name='DiGi.Node.Query.NodeSettingDefinition(string).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The key of the setting\.

#### Returns
[NodeSettingDefinition](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingDefinition 'DiGi\.Node\.Classes\.NodeSettingDefinition')  
The definition, or null for an unknown key\.

<a name='DiGi.Node.Query.NodeSettingDescription(string)'></a>

## Query\.NodeSettingDescription\(string\) Method

Gets what a setting means, in one line \(`24 - Settings.md`, sections 2 and 3\)\. A setting that a route lists has a meaning; a setting only the person at the machine changes has none here\.

```csharp
public static string? NodeSettingDescription(string? key);
```
#### Parameters

<a name='DiGi.Node.Query.NodeSettingDescription(string).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The key of the setting \([Key](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingDefinition.Key 'DiGi\.Node\.Classes\.NodeSettingDefinition\.Key')\)\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The meaning, or null for no key, an unknown key and a setting at the machine\.

<a name='DiGi.Node.Query.NodeSettingResult(string,System.Nullable_long_,System.Nullable_long_,System.Nullable_long_)'></a>

## Query\.NodeSettingResult\(string, Nullable\<long\>, Nullable\<long\>, Nullable\<long\>\) Method

Gets the value of a setting that counts for an account, and the level it comes from\.

```csharp
public static DiGi.Node.Classes.NodeSettingResult? NodeSettingResult(string? key, System.Nullable<long> platformValue, System.Nullable<long> accountValue, System.Nullable<long> userValue);
```
#### Parameters

<a name='DiGi.Node.Query.NodeSettingResult(string,System.Nullable_long_,System.Nullable_long_,System.Nullable_long_).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The key of the setting\.

<a name='DiGi.Node.Query.NodeSettingResult(string,System.Nullable_long_,System.Nullable_long_,System.Nullable_long_).platformValue'></a>

`platformValue` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The stored value for everybody, or null when there is none\.

<a name='DiGi.Node.Query.NodeSettingResult(string,System.Nullable_long_,System.Nullable_long_,System.Nullable_long_).accountValue'></a>

`accountValue` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The stored value of the operator for the account, or null when there is none\.

<a name='DiGi.Node.Query.NodeSettingResult(string,System.Nullable_long_,System.Nullable_long_,System.Nullable_long_).userValue'></a>

`userValue` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The stored own value of the account, or null when there is none\.

#### Returns
[NodeSettingResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingResult 'DiGi\.Node\.Classes\.NodeSettingResult')  
The result, or null when no setting has the key\.

<a name='DiGi.Node.Query.NodeSettingResult(thisDiGi.Node.Classes.NodeSettingDefinition,System.Nullable_long_,System.Nullable_long_,System.Nullable_long_)'></a>

## Query\.NodeSettingResult\(this NodeSettingDefinition, Nullable\<long\>, Nullable\<long\>, Nullable\<long\>\) Method

Gets the value of a setting that counts for an account, and the level it comes from\.

The allowed value is the one of the operator for the account, else the one for everybody, else the default. The own value of the user can only tighten it, so the smaller one counts; a free choice replaces it. A value at a level the setting does not have is ignored, and one outside its range counts as the nearest end.

```csharp
public static DiGi.Node.Classes.NodeSettingResult? NodeSettingResult(this DiGi.Node.Classes.NodeSettingDefinition? nodeSettingDefinition, System.Nullable<long> platformValue, System.Nullable<long> accountValue, System.Nullable<long> userValue);
```
#### Parameters

<a name='DiGi.Node.Query.NodeSettingResult(thisDiGi.Node.Classes.NodeSettingDefinition,System.Nullable_long_,System.Nullable_long_,System.Nullable_long_).nodeSettingDefinition'></a>

`nodeSettingDefinition` [NodeSettingDefinition](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingDefinition 'DiGi\.Node\.Classes\.NodeSettingDefinition')

The setting\.

<a name='DiGi.Node.Query.NodeSettingResult(thisDiGi.Node.Classes.NodeSettingDefinition,System.Nullable_long_,System.Nullable_long_,System.Nullable_long_).platformValue'></a>

`platformValue` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The stored value for everybody, or null when there is none\.

<a name='DiGi.Node.Query.NodeSettingResult(thisDiGi.Node.Classes.NodeSettingDefinition,System.Nullable_long_,System.Nullable_long_,System.Nullable_long_).accountValue'></a>

`accountValue` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The stored value of the operator for the account, or null when there is none\.

<a name='DiGi.Node.Query.NodeSettingResult(thisDiGi.Node.Classes.NodeSettingDefinition,System.Nullable_long_,System.Nullable_long_,System.Nullable_long_).userValue'></a>

`userValue` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The stored own value of the account, or null when there is none\.

#### Returns
[NodeSettingResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingResult 'DiGi\.Node\.Classes\.NodeSettingResult')  
The result, or null when there is no setting\.

<a name='DiGi.Node.Query.NodeSettingValue(System.Nullable_long_,System.Nullable_long_,System.DateTimeOffset,System.DateTimeOffset)'></a>

## Query\.NodeSettingValue\(Nullable\<long\>, Nullable\<long\>, DateTimeOffset, DateTimeOffset\) Method

Gets the stored value of one level of a setting that counts at the time now\.

A change can start later: from effectiveAt on (effectiveAt <= now) the value counts, before that the previousValue counts. Null means there is no value at this level, either a reset that has started or nothing before a change.

```csharp
public static System.Nullable<long> NodeSettingValue(System.Nullable<long> value, System.Nullable<long> previousValue, System.DateTimeOffset effectiveAt, System.DateTimeOffset now);
```
#### Parameters

<a name='DiGi.Node.Query.NodeSettingValue(System.Nullable_long_,System.Nullable_long_,System.DateTimeOffset,System.DateTimeOffset).value'></a>

`value` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The stored value of the level, or null when there is none\.

<a name='DiGi.Node.Query.NodeSettingValue(System.Nullable_long_,System.Nullable_long_,System.DateTimeOffset,System.DateTimeOffset).previousValue'></a>

`previousValue` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The stored value of the level before the change, or null when there was none\.

<a name='DiGi.Node.Query.NodeSettingValue(System.Nullable_long_,System.Nullable_long_,System.DateTimeOffset,System.DateTimeOffset).effectiveAt'></a>

`effectiveAt` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

The time on which the change starts to count\.

<a name='DiGi.Node.Query.NodeSettingValue(System.Nullable_long_,System.Nullable_long_,System.DateTimeOffset,System.DateTimeOffset).now'></a>

`now` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

The time at which the setting is read\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The value that counts at now, or null when the level has no value at that time\.

<a name='DiGi.Node.Query.NodeStatus(thisDiGi.Node.Classes.Node,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeJob_,DiGi.Node.Classes.NodeStatusOptions,bool,System.DateTimeOffset)'></a>

## Query\.NodeStatus\(this Node, IEnumerable\<NodeJob\>, NodeStatusOptions, bool, DateTimeOffset\) Method

Derives the status of a machine\. The first rule that matches wins, in the order of the values of [NodeStatus](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeStatus 'DiGi\.Node\.Enums\.NodeStatus')\. The result is never stored, so a dead node cannot stay "green"\.

A sandbox check without a result counts as failed, because such a machine gets no jobs. A machine that installs an update counts as busy, because it claims nothing.

A machine that runs jobs and has room for another reads [Available](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeStatus.Available 'DiGi\.Node\.Enums\.NodeStatus\.Available'): whether there is room is the node's own answer, which it gives as its state.

```csharp
public static DiGi.Node.Enums.NodeStatus NodeStatus(this DiGi.Node.Classes.Node? node, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.NodeJob>? nodeJobs, DiGi.Node.Classes.NodeStatusOptions? nodeStatusOptions, bool heartbeatHeld, System.DateTimeOffset now);
```
#### Parameters

<a name='DiGi.Node.Query.NodeStatus(thisDiGi.Node.Classes.Node,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeJob_,DiGi.Node.Classes.NodeStatusOptions,bool,System.DateTimeOffset).node'></a>

`node` [Node](DiGi.Node.Classes.md#DiGi.Node.Classes.Node 'DiGi\.Node\.Classes\.Node')

The machine\.

<a name='DiGi.Node.Query.NodeStatus(thisDiGi.Node.Classes.Node,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeJob_,DiGi.Node.Classes.NodeStatusOptions,bool,System.DateTimeOffset).nodeJobs'></a>

`nodeJobs` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[NodeJob](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJob 'DiGi\.Node\.Classes\.NodeJob')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The jobs of the machine; jobs of other machines are ignored\.

<a name='DiGi.Node.Query.NodeStatus(thisDiGi.Node.Classes.Node,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeJob_,DiGi.Node.Classes.NodeStatusOptions,bool,System.DateTimeOffset).nodeStatusOptions'></a>

`nodeStatusOptions` [NodeStatusOptions](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeStatusOptions 'DiGi\.Node\.Classes\.NodeStatusOptions')

The server values, or null for the defaults\.

<a name='DiGi.Node.Query.NodeStatus(thisDiGi.Node.Classes.Node,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeJob_,DiGi.Node.Classes.NodeStatusOptions,bool,System.DateTimeOffset).heartbeatHeld'></a>

`heartbeatHeld` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The answer whether the server holds a heartbeat of the machine open now, which counts as hearing from it now\.

<a name='DiGi.Node.Query.NodeStatus(thisDiGi.Node.Classes.Node,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeJob_,DiGi.Node.Classes.NodeStatusOptions,bool,System.DateTimeOffset).now'></a>

`now` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

The current time\.

#### Returns
[NodeStatus](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeStatus 'DiGi\.Node\.Enums\.NodeStatus')  
The status, or [Undefined](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeStatus.Undefined 'DiGi\.Node\.Enums\.NodeStatus\.Undefined') when there is no machine\.

<a name='DiGi.Node.Query.NodeStorageState(long,long,long,long,long,long)'></a>

## Query\.NodeStorageState\(long, long, long, long, long, long\) Method

Gets how much room the server has left for artifacts \(18 §4\.6, D88\)\.

```csharp
public static DiGi.Node.Enums.NodeStorageState NodeStorageState(long usedBytes, long freeBytes, long diskBytes, long totalGB, long floorGB, long floorPercent);
```
#### Parameters

<a name='DiGi.Node.Query.NodeStorageState(long,long,long,long,long,long).usedBytes'></a>

`usedBytes` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

All stored artifacts and unfinished uploads together\.

<a name='DiGi.Node.Query.NodeStorageState(long,long,long,long,long,long).freeBytes'></a>

`freeBytes` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The free space of the disk of the artifact folder\.

<a name='DiGi.Node.Query.NodeStorageState(long,long,long,long,long,long).diskBytes'></a>

`diskBytes` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The size of that disk\.

<a name='DiGi.Node.Query.NodeStorageState(long,long,long,long,long,long).totalGB'></a>

`totalGB` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The limit for all accounts together, `artifacts.totalGB`\.

<a name='DiGi.Node.Query.NodeStorageState(long,long,long,long,long,long).floorGB'></a>

`floorGB` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The free space that always stays, `artifacts.floorGB`\.

<a name='DiGi.Node.Query.NodeStorageState(long,long,long,long,long,long).floorPercent'></a>

`floorPercent` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The same as a share of the disk, `artifacts.floorPercent`; the larger one counts\.

#### Returns
[NodeStorageState](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeStorageState 'DiGi\.Node\.Enums\.NodeStorageState')  
The state\. What lies exactly on a limit is still within it\.

<a name='DiGi.Node.Query.NodeTrialElements(thisSystem.Collections.Generic.IReadOnlyList_long_,int)'></a>

## Query\.NodeTrialElements\(this IReadOnlyList\<long\>, int\) Method

Picks the elements of a trial run by their number of units: the smallest, the largest and evenly between them, so three are one small, one middle and one large \(25 §3\.3\)\.

The choice depends only on the units and their order, so a second trial of the same run takes the same elements.

```csharp
public static System.Collections.Generic.List<int> NodeTrialElements(this System.Collections.Generic.IReadOnlyList<long>? unitCounts, int count);
```
#### Parameters

<a name='DiGi.Node.Query.NodeTrialElements(thisSystem.Collections.Generic.IReadOnlyList_long_,int).unitCounts'></a>

`unitCounts` [System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

The units of each element, in the order of the elements\.

<a name='DiGi.Node.Query.NodeTrialElements(thisSystem.Collections.Generic.IReadOnlyList_long_,int).count'></a>

`count` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

How many to pick; one takes the middle one\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The indexes of the picked elements, ascending; all of them when there are no more than asked for\.

<a name='DiGi.Node.Query.NodeWorkflowArtifactIds(string,string)'></a>

## Query\.NodeWorkflowArtifactIds\(string, string\) Method

Reads the ids of the artifacts a parameter of a workflow names: one id as a text, or several as an array of texts\. An id may begin with "sha256:"\.

```csharp
public static System.Collections.Generic.List<string>? NodeWorkflowArtifactIds(string? parametersJson, string? name);
```
#### Parameters

<a name='DiGi.Node.Query.NodeWorkflowArtifactIds(string,string).parametersJson'></a>

`parametersJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The values of the parameters as a JSON object\.

<a name='DiGi.Node.Query.NodeWorkflowArtifactIds(string,string).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the parameter\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The ids in their order, or null when the parameter is missing or holds anything else\.

<a name='DiGi.Node.Query.NodeWorkflowErrors(thisDiGi.Node.Classes.NodeWorkflow,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_)'></a>

## Query\.NodeWorkflowErrors\(this NodeWorkflow, IEnumerable\<PackageManifest\>\) Method

Checks the definition of a workflow against the manifests of its packages \(18 §5\): the steps and their packages, every binding with its types, the maps, the failure limits, and that the graph has no circle\.

What a parameter holds is known only when somebody starts the workflow. The types of an artifact bound through `$params`, and whether it is a collection, are therefore checked there, with [PortRejectionMessage\(this PackagePort, PackagePort\)](DiGi.Node.md#DiGi.Node.Query.PortRejectionMessage(thisDiGi.Node.Classes.PackagePort,DiGi.Node.Classes.PackagePort) 'DiGi\.Node\.Query\.PortRejectionMessage\(this DiGi\.Node\.Classes\.PackagePort, DiGi\.Node\.Classes\.PackagePort\)').

```csharp
public static System.Collections.Generic.List<string> NodeWorkflowErrors(this DiGi.Node.Classes.NodeWorkflow? nodeWorkflow, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.PackageManifest>? packageManifests);
```
#### Parameters

<a name='DiGi.Node.Query.NodeWorkflowErrors(thisDiGi.Node.Classes.NodeWorkflow,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_).nodeWorkflow'></a>

`nodeWorkflow` [NodeWorkflow](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflow 'DiGi\.Node\.Classes\.NodeWorkflow')

The workflow\.

<a name='DiGi.Node.Query.NodeWorkflowErrors(thisDiGi.Node.Classes.NodeWorkflow,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_).packageManifests'></a>

`packageManifests` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[PackageManifest](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageManifest 'DiGi\.Node\.Classes\.PackageManifest')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The manifests of the packages and the server steps the workflow may use\. A step whose package is not among them is refused\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The problems as short English sentences, each with the id of its step; an empty list means the definition is valid\.

<a name='DiGi.Node.Query.NodeWorkflowFinalStepIds(thisDiGi.Node.Classes.NodeWorkflow,System.Collections.Generic.IEnumerable_string_)'></a>

## Query\.NodeWorkflowFinalStepIds\(this NodeWorkflow, IEnumerable\<string\>\) Method

Gets the steps whose outputs are the result of a workflow: those no other step takes an output of\.

```csharp
public static System.Collections.Generic.List<string> NodeWorkflowFinalStepIds(this DiGi.Node.Classes.NodeWorkflow? nodeWorkflow, System.Collections.Generic.IEnumerable<string>? stepIds_Unfinished=null);
```
#### Parameters

<a name='DiGi.Node.Query.NodeWorkflowFinalStepIds(thisDiGi.Node.Classes.NodeWorkflow,System.Collections.Generic.IEnumerable_string_).nodeWorkflow'></a>

`nodeWorkflow` [NodeWorkflow](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflow 'DiGi\.Node\.Classes\.NodeWorkflow')

The definition of the workflow\.

<a name='DiGi.Node.Query.NodeWorkflowFinalStepIds(thisDiGi.Node.Classes.NodeWorkflow,System.Collections.Generic.IEnumerable_string_).stepIds_Unfinished'></a>

`stepIds_Unfinished` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The steps that did not finish, or null\. What such a step takes counts as a result too, so finished work of a failed workflow is not lost\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The ids of the steps, in the order of the definition\.

<a name='DiGi.Node.Query.NodeWorkflowInputArtifactIds(thisDiGi.Node.Classes.NodeWorkflow,string)'></a>

## Query\.NodeWorkflowInputArtifactIds\(this NodeWorkflow, string\) Method

Gets the ids of the artifacts a workflow is started with: those named by the parameters that an input or a map of a step is bound to\.

```csharp
public static System.Collections.Generic.List<string> NodeWorkflowInputArtifactIds(this DiGi.Node.Classes.NodeWorkflow? nodeWorkflow, string? parametersJson);
```
#### Parameters

<a name='DiGi.Node.Query.NodeWorkflowInputArtifactIds(thisDiGi.Node.Classes.NodeWorkflow,string).nodeWorkflow'></a>

`nodeWorkflow` [NodeWorkflow](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflow 'DiGi\.Node\.Classes\.NodeWorkflow')

The definition of the workflow\.

<a name='DiGi.Node.Query.NodeWorkflowInputArtifactIds(thisDiGi.Node.Classes.NodeWorkflow,string).parametersJson'></a>

`parametersJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The values of the parameters\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The ids, each once\. A parameter that holds no id gives none\.

<a name='DiGi.Node.Query.NodeWorkflowProducerIds(thisDiGi.Node.Classes.NodeWorkflowStep)'></a>

## Query\.NodeWorkflowProducerIds\(this NodeWorkflowStep\) Method

Gets the steps a step of a workflow takes an output of, through its inputs or its map\. It is ready when all of them ended\.

```csharp
public static System.Collections.Generic.List<string> NodeWorkflowProducerIds(this DiGi.Node.Classes.NodeWorkflowStep? nodeWorkflowStep);
```
#### Parameters

<a name='DiGi.Node.Query.NodeWorkflowProducerIds(thisDiGi.Node.Classes.NodeWorkflowStep).nodeWorkflowStep'></a>

`nodeWorkflowStep` [NodeWorkflowStep](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowStep 'DiGi\.Node\.Classes\.NodeWorkflowStep')

The step\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The ids of the steps, each once\.

<a name='DiGi.Node.Query.NodeWorkflowStepParametersJson(string,string)'></a>

## Query\.NodeWorkflowStepParametersJson\(string, string\) Method

Puts the parameters of a workflow into the parameters of one of its steps: a text "$params\.name" anywhere in them becomes the value of that parameter, as it was written\.

A member whose parameter was not given is left out, so the schema of the package decides whether it may be missing; inside an array the value is null.

```csharp
public static string? NodeWorkflowStepParametersJson(string? stepParametersJson, string? parametersJson);
```
#### Parameters

<a name='DiGi.Node.Query.NodeWorkflowStepParametersJson(string,string).stepParametersJson'></a>

`stepParametersJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The parameters of the step in the definition, or null for none\.

<a name='DiGi.Node.Query.NodeWorkflowStepParametersJson(string,string).parametersJson'></a>

`parametersJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The values of the parameters of the workflow, or null for none\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The parameters of the step as a JSON object, or null when one of the two texts is not a JSON object\.

<a name='DiGi.Node.Query.PackageVerificationResult(byte[],DiGi.Node.Classes.PackageSignature,System.IO.Stream,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_,DiGi.Node.Classes.PackageKeyList,int,System.DateTimeOffset)'></a>

## Query\.PackageVerificationResult\(byte\[\], PackageSignature, Stream, IEnumerable\<PackageKey\>, PackageKeyList, int, DateTimeOffset\) Method

Gets the answer whether a package may be loaded\. The checks run in this order: the signature, the manifest, the files, the runtime API, the capabilities\. A missing value is a refusal, never a skipped check\.

The key decides the trust level: a release key signs system packages only, and a server key user packages only. Nothing of the manifest is read before its signature is valid.

The manifest must be its own canonical form, so a field this version does not know is refused and not ignored.

```csharp
public static DiGi.Node.Classes.PackageVerificationResult PackageVerificationResult(byte[]? bytes, DiGi.Node.Classes.PackageSignature? packageSignature, System.IO.Stream? stream, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.PackageKey>? packageKeys, DiGi.Node.Classes.PackageKeyList? packageKeyList, int runtimeApi, System.DateTimeOffset now);
```
#### Parameters

<a name='DiGi.Node.Query.PackageVerificationResult(byte[],DiGi.Node.Classes.PackageSignature,System.IO.Stream,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_,DiGi.Node.Classes.PackageKeyList,int,System.DateTimeOffset).bytes'></a>

`bytes` [System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The bytes of manifest\.json as received\.

<a name='DiGi.Node.Query.PackageVerificationResult(byte[],DiGi.Node.Classes.PackageSignature,System.IO.Stream,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_,DiGi.Node.Classes.PackageKeyList,int,System.DateTimeOffset).packageSignature'></a>

`packageSignature` [PackageSignature](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageSignature 'DiGi\.Node\.Classes\.PackageSignature')

The signature of these bytes\.

<a name='DiGi.Node.Query.PackageVerificationResult(byte[],DiGi.Node.Classes.PackageSignature,System.IO.Stream,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_,DiGi.Node.Classes.PackageKeyList,int,System.DateTimeOffset).stream'></a>

`stream` [System\.IO\.Stream](https://learn.microsoft.com/en-us/dotnet/api/system.io.stream 'System\.IO\.Stream')

The package as a readable and seekable stream, which is left open\. The caller extracts from this same stream, so the files cannot change after the check\.

<a name='DiGi.Node.Query.PackageVerificationResult(byte[],DiGi.Node.Classes.PackageSignature,System.IO.Stream,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_,DiGi.Node.Classes.PackageKeyList,int,System.DateTimeOffset).packageKeys'></a>

`packageKeys` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[PackageKey](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageKey 'DiGi\.Node\.Classes\.PackageKey')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The release keys compiled into the application\.

<a name='DiGi.Node.Query.PackageVerificationResult(byte[],DiGi.Node.Classes.PackageSignature,System.IO.Stream,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_,DiGi.Node.Classes.PackageKeyList,int,System.DateTimeOffset).packageKeyList'></a>

`packageKeyList` [PackageKeyList](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageKeyList 'DiGi\.Node\.Classes\.PackageKeyList')

The list of server keys, whose own signature and serial the caller has checked\.

<a name='DiGi.Node.Query.PackageVerificationResult(byte[],DiGi.Node.Classes.PackageSignature,System.IO.Stream,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_,DiGi.Node.Classes.PackageKeyList,int,System.DateTimeOffset).runtimeApi'></a>

`runtimeApi` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The highest runtime API version the worker supports\.

<a name='DiGi.Node.Query.PackageVerificationResult(byte[],DiGi.Node.Classes.PackageSignature,System.IO.Stream,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_,DiGi.Node.Classes.PackageKeyList,int,System.DateTimeOffset).now'></a>

`now` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

The current time\.

#### Returns
[PackageVerificationResult](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageVerificationResult 'DiGi\.Node\.Classes\.PackageVerificationResult')  
The result; [Verified](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageVerificationResult.Verified 'DiGi\.Node\.Classes\.PackageVerificationResult\.Verified') is true only when every check passed\.

<a name='DiGi.Node.Query.PairingSignatureBytes(string)'></a>

## Query\.PairingSignatureBytes\(string\) Method

The text a machine signs to prove the key of its pairing request: the purpose and the device code, one per line\.

```csharp
public static byte[]? PairingSignatureBytes(string? deviceCode);
```
#### Parameters

<a name='DiGi.Node.Query.PairingSignatureBytes(string).deviceCode'></a>

`deviceCode` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The device code of the pairing\.

#### Returns
[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
The UTF\-8 bytes of the text, or null when a part is missing or holds a line break\.

<a name='DiGi.Node.Query.ParameterErrors(string,string)'></a>

## Query\.ParameterErrors\(string, string\) Method

Validates the input of a job against the parameter schema of a script package \(a JSON Schema subset\) and returns the problems as short English sentences\.

```csharp
public static System.Collections.Generic.List<string> ParameterErrors(string? inputJson, string? parametersJson);
```
#### Parameters

<a name='DiGi.Node.Query.ParameterErrors(string,string).inputJson'></a>

`inputJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The input of the job as JSON text\.

<a name='DiGi.Node.Query.ParameterErrors(string,string).parametersJson'></a>

`parametersJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The parameter schema of the package as JSON text\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The problems with the input; an empty list means the input is valid\.

<a name='DiGi.Node.Query.PortRejectionMessage(thisDiGi.Node.Classes.PackagePort)'></a>

## Query\.PortRejectionMessage\(this PackagePort\) Method

Gets the first rule an input or output of a package breaks\.

```csharp
public static string? PortRejectionMessage(this DiGi.Node.Classes.PackagePort? packagePort);
```
#### Parameters

<a name='DiGi.Node.Query.PortRejectionMessage(thisDiGi.Node.Classes.PackagePort).packagePort'></a>

`packagePort` [PackagePort](DiGi.Node.Classes.md#DiGi.Node.Classes.PackagePort 'DiGi\.Node\.Classes\.PackagePort')

The port from the manifest\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The broken rule, or null when the port keeps them all\.

<a name='DiGi.Node.Query.PortRejectionMessage(thisDiGi.Node.Classes.PackagePort,DiGi.Node.Classes.PackagePort)'></a>

## Query\.PortRejectionMessage\(this PackagePort, PackagePort\) Method

Gets the reason why the artifacts of an output may not go into an input: another kind, or a type the input does not allow\. The counts are not compared, because a map or a reduce changes them\.

```csharp
public static string? PortRejectionMessage(this DiGi.Node.Classes.PackagePort? packagePort_Output, DiGi.Node.Classes.PackagePort? packagePort_Input);
```
#### Parameters

<a name='DiGi.Node.Query.PortRejectionMessage(thisDiGi.Node.Classes.PackagePort,DiGi.Node.Classes.PackagePort).packagePort_Output'></a>

`packagePort_Output` [PackagePort](DiGi.Node.Classes.md#DiGi.Node.Classes.PackagePort 'DiGi\.Node\.Classes\.PackagePort')

The output that gives the artifacts\.

<a name='DiGi.Node.Query.PortRejectionMessage(thisDiGi.Node.Classes.PackagePort,DiGi.Node.Classes.PackagePort).packagePort_Input'></a>

`packagePort_Input` [PackagePort](DiGi.Node.Classes.md#DiGi.Node.Classes.PackagePort 'DiGi\.Node\.Classes\.PackagePort')

The input that takes them\. Only the input of a server step may allow every type, by naming none\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The reason, or null when every type of the output is allowed in the input\.

<a name='DiGi.Node.Query.PurposeSignatureBytes(string,byte[])'></a>

## Query\.PurposeSignatureBytes\(string, byte\[\]\) Method

The bytes to sign for a document with a purpose: the purpose, a line break and the bytes of the document\. A manifest is signed without a purpose and starts with a brace, so neither can pass for the other\.

```csharp
public static byte[]? PurposeSignatureBytes(string? purpose, byte[]? bytes);
```
#### Parameters

<a name='DiGi.Node.Query.PurposeSignatureBytes(string,byte[]).purpose'></a>

`purpose` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The purpose, one of [SignaturePurpose](DiGi.Node.Constants.md#DiGi.Node.Constants.SignaturePurpose 'DiGi\.Node\.Constants\.SignaturePurpose')\.

<a name='DiGi.Node.Query.PurposeSignatureBytes(string,byte[]).bytes'></a>

`bytes` [System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The exact bytes of the document\.

#### Returns
[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
The bytes to sign, or null when the purpose is missing or holds a line break, or there is no document\.

<a name='DiGi.Node.Query.RejectionMessage(thisDiGi.Node.Classes.NodeReleaseIndex,string)'></a>

## Query\.RejectionMessage\(this NodeReleaseIndex, string\) Method

Gets the reason why a release may not be installed over the running version\. The signature of the index was checked before \([TryGetSignedContent&lt;T&gt;\(this NodeSignedContent, string, IEnumerable&lt;PackageKey&gt;, T\)](DiGi.Node.md#DiGi.Node.Query.TryGetSignedContent_T_(thisDiGi.Node.Classes.NodeSignedContent,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_,T) 'DiGi\.Node\.Query\.TryGetSignedContent\<T\>\(this DiGi\.Node\.Classes\.NodeSignedContent, string, System\.Collections\.Generic\.IEnumerable\<DiGi\.Node\.Classes\.PackageKey\>, T\)')\)\.

```csharp
public static string? RejectionMessage(this DiGi.Node.Classes.NodeReleaseIndex? nodeReleaseIndex, string? version);
```
#### Parameters

<a name='DiGi.Node.Query.RejectionMessage(thisDiGi.Node.Classes.NodeReleaseIndex,string).nodeReleaseIndex'></a>

`nodeReleaseIndex` [NodeReleaseIndex](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeReleaseIndex 'DiGi\.Node\.Classes\.NodeReleaseIndex')

The index of the release\.

<a name='DiGi.Node.Query.RejectionMessage(thisDiGi.Node.Classes.NodeReleaseIndex,string).version'></a>

`version` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The installed version\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The reason, or null when the release may be installed\.

<a name='DiGi.Node.Query.RejectionMessage(thisDiGi.Node.Classes.PackageKeyList,int,System.DateTimeOffset)'></a>

## Query\.RejectionMessage\(this PackageKeyList, int, DateTimeOffset\) Method

Gets the reason why a list of server keys may not replace the stored one\. The signature of the list was checked before \([TryGetSignedContent&lt;T&gt;\(this NodeSignedContent, string, IEnumerable&lt;PackageKey&gt;, T\)](DiGi.Node.md#DiGi.Node.Query.TryGetSignedContent_T_(thisDiGi.Node.Classes.NodeSignedContent,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_,T) 'DiGi\.Node\.Query\.TryGetSignedContent\<T\>\(this DiGi\.Node\.Classes\.NodeSignedContent, string, System\.Collections\.Generic\.IEnumerable\<DiGi\.Node\.Classes\.PackageKey\>, T\)')\)\.

```csharp
public static string? RejectionMessage(this DiGi.Node.Classes.PackageKeyList? packageKeyList, int serial, System.DateTimeOffset now);
```
#### Parameters

<a name='DiGi.Node.Query.RejectionMessage(thisDiGi.Node.Classes.PackageKeyList,int,System.DateTimeOffset).packageKeyList'></a>

`packageKeyList` [PackageKeyList](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageKeyList 'DiGi\.Node\.Classes\.PackageKeyList')

The list\.

<a name='DiGi.Node.Query.RejectionMessage(thisDiGi.Node.Classes.PackageKeyList,int,System.DateTimeOffset).serial'></a>

`serial` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The serial of the stored list, or 0 when there is none\.

<a name='DiGi.Node.Query.RejectionMessage(thisDiGi.Node.Classes.PackageKeyList,int,System.DateTimeOffset).now'></a>

`now` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

The current time\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The reason, or null when the list may be stored and used\.

<a name='DiGi.Node.Query.RejectionMessage(thisDiGi.Node.Classes.PackageManifest)'></a>

## Query\.RejectionMessage\(this PackageManifest\) Method

Gets the first rule a manifest breaks\. The publishing route and the tray both use it\. It checks neither the signature nor the runtime API nor the capabilities, see [PackageVerificationResult\(byte\[\], PackageSignature, Stream, IEnumerable&lt;PackageKey&gt;, PackageKeyList, int, DateTimeOffset\)](DiGi.Node.md#DiGi.Node.Query.PackageVerificationResult(byte[],DiGi.Node.Classes.PackageSignature,System.IO.Stream,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_,DiGi.Node.Classes.PackageKeyList,int,System.DateTimeOffset) 'DiGi\.Node\.Query\.PackageVerificationResult\(byte\[\], DiGi\.Node\.Classes\.PackageSignature, System\.IO\.Stream, System\.Collections\.Generic\.IEnumerable\<DiGi\.Node\.Classes\.PackageKey\>, DiGi\.Node\.Classes\.PackageKeyList, int, System\.DateTimeOffset\)')\.

```csharp
public static string? RejectionMessage(this DiGi.Node.Classes.PackageManifest? packageManifest);
```
#### Parameters

<a name='DiGi.Node.Query.RejectionMessage(thisDiGi.Node.Classes.PackageManifest).packageManifest'></a>

`packageManifest` [PackageManifest](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageManifest 'DiGi\.Node\.Classes\.PackageManifest')

The manifest\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The broken rule, or null when the manifest keeps them all\.

<a name='DiGi.Node.Query.RejectionMessage(thisDiGi.Node.Classes.PackageManifest,byte[],System.IO.Stream)'></a>

## Query\.RejectionMessage\(this PackageManifest, byte\[\], Stream\) Method

Gets the first difference between a package file and its manifest: every listed file must be there once with its size and SHA\-256, and nothing else but the manifest itself\.

No more bytes of a file are read than the manifest states, so a compressed file cannot fill the memory or the disk.

```csharp
public static string? RejectionMessage(this DiGi.Node.Classes.PackageManifest? packageManifest, byte[]? bytes, System.IO.Stream? stream);
```
#### Parameters

<a name='DiGi.Node.Query.RejectionMessage(thisDiGi.Node.Classes.PackageManifest,byte[],System.IO.Stream).packageManifest'></a>

`packageManifest` [PackageManifest](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageManifest 'DiGi\.Node\.Classes\.PackageManifest')

The manifest, already checked by the other overload\.

<a name='DiGi.Node.Query.RejectionMessage(thisDiGi.Node.Classes.PackageManifest,byte[],System.IO.Stream).bytes'></a>

`bytes` [System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The signed bytes of the manifest\.

<a name='DiGi.Node.Query.RejectionMessage(thisDiGi.Node.Classes.PackageManifest,byte[],System.IO.Stream).stream'></a>

`stream` [System\.IO\.Stream](https://learn.microsoft.com/en-us/dotnet/api/system.io.stream 'System\.IO\.Stream')

The package as a readable and seekable stream, which is left open\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The difference, or null when there is none\.

<a name='DiGi.Node.Query.ReleaseSignatureBytes(byte[])'></a>

## Query\.ReleaseSignatureBytes\(byte\[\]\) Method

The bytes a release key signs for the index of a release: the purpose, a line break and the bytes of the index\.

```csharp
public static byte[]? ReleaseSignatureBytes(byte[]? bytes);
```
#### Parameters

<a name='DiGi.Node.Query.ReleaseSignatureBytes(byte[]).bytes'></a>

`bytes` [System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The exact bytes of the index\.

#### Returns
[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
The bytes to sign, or null when there is nothing to sign\.

<a name='DiGi.Node.Query.RemovalSignatureBytes(System.Guid,string)'></a>

## Query\.RemovalSignatureBytes\(Guid, string\) Method

The text a machine signs to remove itself: the purpose, the machine and the challenge, one per line\.

```csharp
public static byte[]? RemovalSignatureBytes(System.Guid nodeId, string? challenge);
```
#### Parameters

<a name='DiGi.Node.Query.RemovalSignatureBytes(System.Guid,string).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the machine\.

<a name='DiGi.Node.Query.RemovalSignatureBytes(System.Guid,string).challenge'></a>

`challenge` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The challenge of the server\.

#### Returns
[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
The UTF\-8 bytes of the text, or null when a part is missing or holds a line break\.

<a name='DiGi.Node.Query.SerializableTypeNames(thisSystem.Collections.Generic.IEnumerable_System.Reflection.Assembly_)'></a>

## Query\.SerializableTypeNames\(this IEnumerable\<Assembly\>\) Method

Gets the names that go into the type list of a manifest \(18 §4\.4\): the public serializable types of the given assemblies and the simple types that may be arguments of a generic one\.

For the packaging step and for the list of `server.upload`. The server itself never calls it, because it loads no package.

```csharp
public static System.Collections.Generic.List<string>? SerializableTypeNames(this System.Collections.Generic.IEnumerable<System.Reflection.Assembly>? assemblies);
```
#### Parameters

<a name='DiGi.Node.Query.SerializableTypeNames(thisSystem.Collections.Generic.IEnumerable_System.Reflection.Assembly_).assemblies'></a>

`assemblies` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Reflection\.Assembly](https://learn.microsoft.com/en-us/dotnet/api/system.reflection.assembly 'System\.Reflection\.Assembly')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The DiGi assemblies of the package\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The full names in ordinal order, each once; a generic type as its definition\. Null without assemblies\.

<a name='DiGi.Node.Query.SessionSignatureBytes(System.Guid,string)'></a>

## Query\.SessionSignatureBytes\(Guid, string\) Method

The text a machine signs to ask for a session: the purpose, the machine and the challenge, one per line\.

```csharp
public static byte[]? SessionSignatureBytes(System.Guid nodeId, string? challenge);
```
#### Parameters

<a name='DiGi.Node.Query.SessionSignatureBytes(System.Guid,string).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the machine\.

<a name='DiGi.Node.Query.SessionSignatureBytes(System.Guid,string).challenge'></a>

`challenge` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The challenge of the server\.

#### Returns
[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
The UTF\-8 bytes of the text, or null when a part is missing or holds a line break\.

<a name='DiGi.Node.Query.SpecificationHash(DiGi.Node.Classes.NodeSpecification)'></a>

## Query\.SpecificationHash\(NodeSpecification\) Method

The hash of a machine specification as the server stores and compares it \(04 §3\): the SHA\-256 \(uppercase hexadecimal\) of its canonical JSON text\. The tray computes the same value with this shared code, so its `specificationHash` can be compared with the stored one\.

```csharp
public static string? SpecificationHash(DiGi.Node.Classes.NodeSpecification? nodeSpecification);
```
#### Parameters

<a name='DiGi.Node.Query.SpecificationHash(DiGi.Node.Classes.NodeSpecification).nodeSpecification'></a>

`nodeSpecification` [NodeSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSpecification 'DiGi\.Node\.Classes\.NodeSpecification')

The specification, or null\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The hash, uppercase hexadecimal, or null without a specification\.

<a name='DiGi.Node.Query.TryGetSignedContent_T_(thisDiGi.Node.Classes.NodeSignedContent,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_,T)'></a>

## Query\.TryGetSignedContent\<T\>\(this NodeSignedContent, string, IEnumerable\<PackageKey\>, T\) Method

Tries to read a document signed with a release key\. Nothing of the document is read before its signature is valid\. A field this version does not know is ignored, so an older tray can still read the index of the release that updates it\.

```csharp
public static bool TryGetSignedContent<T>(this DiGi.Node.Classes.NodeSignedContent? nodeSignedContent, string? purpose, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.PackageKey>? packageKeys, out T? result)
    where T : class, DiGi.Core.Interfaces.ISerializableObject;
```
#### Type parameters

<a name='DiGi.Node.Query.TryGetSignedContent_T_(thisDiGi.Node.Classes.NodeSignedContent,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_,T).T'></a>

`T`

The type of the document\.
#### Parameters

<a name='DiGi.Node.Query.TryGetSignedContent_T_(thisDiGi.Node.Classes.NodeSignedContent,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_,T).nodeSignedContent'></a>

`nodeSignedContent` [NodeSignedContent](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSignedContent 'DiGi\.Node\.Classes\.NodeSignedContent')

The document with its signature\.

<a name='DiGi.Node.Query.TryGetSignedContent_T_(thisDiGi.Node.Classes.NodeSignedContent,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_,T).purpose'></a>

`purpose` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The purpose the signature must be made for, one of [SignaturePurpose](DiGi.Node.Constants.md#DiGi.Node.Constants.SignaturePurpose 'DiGi\.Node\.Constants\.SignaturePurpose')\.

<a name='DiGi.Node.Query.TryGetSignedContent_T_(thisDiGi.Node.Classes.NodeSignedContent,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_,T).packageKeys'></a>

`packageKeys` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[PackageKey](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageKey 'DiGi\.Node\.Classes\.PackageKey')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The release keys compiled into the application\.

<a name='DiGi.Node.Query.TryGetSignedContent_T_(thisDiGi.Node.Classes.NodeSignedContent,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_,T).result'></a>

`result` [T](DiGi.Node.md#DiGi.Node.Query.TryGetSignedContent_T_(thisDiGi.Node.Classes.NodeSignedContent,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_,T).T 'DiGi\.Node\.Query\.TryGetSignedContent\<T\>\(this DiGi\.Node\.Classes\.NodeSignedContent, string, System\.Collections\.Generic\.IEnumerable\<DiGi\.Node\.Classes\.PackageKey\>, T\)\.T')

The document, or null when it is refused\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when a trusted release key signed the document for this purpose and it can be read; otherwise, false\.

<a name='DiGi.Node.Query.TryNodeEventCursor(string,System.DateTimeOffset,System.Guid)'></a>

## Query\.TryNodeEventCursor\(string, DateTimeOffset, Guid\) Method

Reads a cursor that [NodeEventCursor\(long, Guid\)](DiGi.Node.md#DiGi.Node.Query.NodeEventCursor(long,System.Guid) 'DiGi\.Node\.Query\.NodeEventCursor\(long, System\.Guid\)') gave: the time of the event it points at and its id\.

```csharp
public static bool TryNodeEventCursor(string? cursor, out System.DateTimeOffset createdAt, out System.Guid id);
```
#### Parameters

<a name='DiGi.Node.Query.TryNodeEventCursor(string,System.DateTimeOffset,System.Guid).cursor'></a>

`cursor` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The cursor, or null\.

<a name='DiGi.Node.Query.TryNodeEventCursor(string,System.DateTimeOffset,System.Guid).createdAt'></a>

`createdAt` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

The time the event was written, in UTC\.

<a name='DiGi.Node.Query.TryNodeEventCursor(string,System.DateTimeOffset,System.Guid).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the event\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True for a cursor; false for null and for any other text\.

<a name='DiGi.Node.Query.TypeNames(string)'></a>

## Query\.TypeNames\(string\) Method

Splits a type name as DiGi\.Core writes it into the full names it consists of: the type itself, which is the definition for a generic type, and then every argument, also those of an argument\.

The names of the assemblies are left out. The text is only read; no type is looked up. It is read without recursion, so a hostile name cannot exhaust the stack.

```csharp
public static System.Collections.Generic.List<string>? TypeNames(string? typeName);
```
#### Parameters

<a name='DiGi.Node.Query.TypeNames(string).typeName'></a>

`typeName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The type name, for example `A.B`1[[A.C,Assembly]],Assembly`\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The names, the type itself first, or null when the text is not such a name\.