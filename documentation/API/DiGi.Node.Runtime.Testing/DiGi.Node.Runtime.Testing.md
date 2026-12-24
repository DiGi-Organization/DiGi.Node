#### [DiGi\.Node\.Runtime\.Testing](DiGi.Node.Runtime.Testing.Overview.md 'DiGi\.Node\.Runtime\.Testing\.Overview')

## DiGi\.Node\.Runtime\.Testing Namespace
### Classes

<a name='DiGi.Node.Runtime.Testing.Convert'></a>

## Convert Class

```csharp
public static class Convert
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Convert
### Methods

<a name='DiGi.Node.Runtime.Testing.Convert.ToSystem_String(thisDiGi.Node.Runtime.Testing.Classes.NodeStepTestMap)'></a>

## Convert\.ToSystem\_String\(this NodeStepTestMap\) Method

Converts a map to its text: a header with `countyId`, `reference` and the value columns, and a line per row, the numbers in invariant culture\.

```csharp
public static string? ToSystem_String(this DiGi.Node.Runtime.Testing.Classes.NodeStepTestMap? nodeStepTestMap);
```
#### Parameters

<a name='DiGi.Node.Runtime.Testing.Convert.ToSystem_String(thisDiGi.Node.Runtime.Testing.Classes.NodeStepTestMap).nodeStepTestMap'></a>

`nodeStepTestMap` [NodeStepTestMap](DiGi.Node.Runtime.Testing.Classes.md#DiGi.Node.Runtime.Testing.Classes.NodeStepTestMap 'DiGi\.Node\.Runtime\.Testing\.Classes\.NodeStepTestMap')

The map\. This value can be null\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The text as `text/csv`, or null when the map is null\.

<a name='DiGi.Node.Runtime.Testing.Create'></a>

## Create Class

```csharp
public static class Create
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Create
### Methods

<a name='DiGi.Node.Runtime.Testing.Create.NodeStepTestArtifact(string,string)'></a>

## Create\.NodeStepTestArtifact\(string, string\) Method

Makes an artifact of a file, for example one of the folder `files` of the test repository\. The step gets the file itself, so it must not write to it\.

```csharp
public static DiGi.Node.Runtime.Testing.Classes.NodeStepTestArtifact? NodeStepTestArtifact(string? path, string? mediaType);
```
#### Parameters

<a name='DiGi.Node.Runtime.Testing.Create.NodeStepTestArtifact(string,string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file\.

<a name='DiGi.Node.Runtime.Testing.Create.NodeStepTestArtifact(string,string).mediaType'></a>

`mediaType` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The media type the manifest declares\.

#### Returns
[NodeStepTestArtifact](DiGi.Node.Runtime.Testing.Classes.md#DiGi.Node.Runtime.Testing.Classes.NodeStepTestArtifact 'DiGi\.Node\.Runtime\.Testing\.Classes\.NodeStepTestArtifact')  
The artifact, or null when there is no such file\.

<a name='DiGi.Node.Runtime.Testing.Create.NodeStepTestArtifact(System.Collections.Generic.IEnumerable_DiGi.Core.Interfaces.ISerializableObject_)'></a>

## Create\.NodeStepTestArtifact\(IEnumerable\<ISerializableObject\>\) Method

Makes an artifact of DiGi objects\.

```csharp
public static DiGi.Node.Runtime.Testing.Classes.NodeStepTestArtifact? NodeStepTestArtifact(System.Collections.Generic.IEnumerable<DiGi.Core.Interfaces.ISerializableObject>? serializableObjects);
```
#### Parameters

<a name='DiGi.Node.Runtime.Testing.Create.NodeStepTestArtifact(System.Collections.Generic.IEnumerable_DiGi.Core.Interfaces.ISerializableObject_).serializableObjects'></a>

`serializableObjects` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The objects\. They are written as JSON now, so a later change of them does not reach the step\.

#### Returns
[NodeStepTestArtifact](DiGi.Node.Runtime.Testing.Classes.md#DiGi.Node.Runtime.Testing.Classes.NodeStepTestArtifact 'DiGi\.Node\.Runtime\.Testing\.Classes\.NodeStepTestArtifact')  
The artifact, or null when there are none or one cannot be written\.

<a name='DiGi.Node.Runtime.Testing.Create.NodeStepTestContext(string,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_string,DiGi.Node.Runtime.Testing.Classes.NodeStepTestInput__,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_string,string__,string,System.Threading.CancellationToken)'></a>

## Create\.NodeStepTestContext\(string, IEnumerable\<KeyValuePair\<string,NodeStepTestInput\>\>, IEnumerable\<PackagePort\>, IEnumerable\<KeyValuePair\<string,string\>\>, string, CancellationToken\) Method

Makes a step context for a test, with an empty folder of its own under the temporary one of the user\. Dispose it to remove the folder\.

```csharp
public static DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext NodeStepTestContext(string? parametersJson=null, System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<string,DiGi.Node.Runtime.Testing.Classes.NodeStepTestInput>>? inputs=null, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.PackagePort>? packagePorts=null, System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<string,string>>? toolDirectories=null, string? checkpointJson=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.Runtime.Testing.Create.NodeStepTestContext(string,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_string,DiGi.Node.Runtime.Testing.Classes.NodeStepTestInput__,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_string,string__,string,System.Threading.CancellationToken).parametersJson'></a>

`parametersJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The parameters of the step as JSON text, or null\.

<a name='DiGi.Node.Runtime.Testing.Create.NodeStepTestContext(string,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_string,DiGi.Node.Runtime.Testing.Classes.NodeStepTestInput__,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_string,string__,string,System.Threading.CancellationToken).inputs'></a>

`inputs` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Collections\.Generic\.KeyValuePair&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.keyvaluepair-2 'System\.Collections\.Generic\.KeyValuePair\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.keyvaluepair-2 'System\.Collections\.Generic\.KeyValuePair\`2')[NodeStepTestInput](DiGi.Node.Runtime.Testing.Classes.md#DiGi.Node.Runtime.Testing.Classes.NodeStepTestInput 'DiGi\.Node\.Runtime\.Testing\.Classes\.NodeStepTestInput')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.keyvaluepair-2 'System\.Collections\.Generic\.KeyValuePair\`2')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The inputs by the names of the manifest, or null\.

<a name='DiGi.Node.Runtime.Testing.Create.NodeStepTestContext(string,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_string,DiGi.Node.Runtime.Testing.Classes.NodeStepTestInput__,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_string,string__,string,System.Threading.CancellationToken).packagePorts'></a>

`packagePorts` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Node\.Classes\.PackagePort](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packageport 'DiGi\.Node\.Classes\.PackagePort')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The outputs of the manifest, or null\. The step can add to no other\.

<a name='DiGi.Node.Runtime.Testing.Create.NodeStepTestContext(string,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_string,DiGi.Node.Runtime.Testing.Classes.NodeStepTestInput__,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_string,string__,string,System.Threading.CancellationToken).toolDirectories'></a>

`toolDirectories` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Collections\.Generic\.KeyValuePair&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.keyvaluepair-2 'System\.Collections\.Generic\.KeyValuePair\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.keyvaluepair-2 'System\.Collections\.Generic\.KeyValuePair\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.keyvaluepair-2 'System\.Collections\.Generic\.KeyValuePair\`2')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The folders of the tools by their name without the version, or null\.

<a name='DiGi.Node.Runtime.Testing.Create.NodeStepTestContext(string,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_string,DiGi.Node.Runtime.Testing.Classes.NodeStepTestInput__,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_string,string__,string,System.Threading.CancellationToken).checkpointJson'></a>

`checkpointJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The checkpoint the job continues from, or null\.

<a name='DiGi.Node.Runtime.Testing.Create.NodeStepTestContext(string,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_string,DiGi.Node.Runtime.Testing.Classes.NodeStepTestInput__,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_string,string__,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token the step sees\.

#### Returns
[NodeStepTestContext](DiGi.Node.Runtime.Testing.Classes.md#DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext 'DiGi\.Node\.Runtime\.Testing\.Classes\.NodeStepTestContext')  
The context\.

<a name='DiGi.Node.Runtime.Testing.Create.NodeStepTestMap(string)'></a>

## Create\.NodeStepTestMap\(string\) Method

Reads the text of a `map` output, for a test of what a step wrote\. The numbers are read in invariant culture\.

```csharp
public static DiGi.Node.Runtime.Testing.Classes.NodeStepTestMap? NodeStepTestMap(string? text);
```
#### Parameters

<a name='DiGi.Node.Runtime.Testing.Create.NodeStepTestMap(string).text'></a>

`text` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The text, as `text/csv` with a header\.

#### Returns
[NodeStepTestMap](DiGi.Node.Runtime.Testing.Classes.md#DiGi.Node.Runtime.Testing.Classes.NodeStepTestMap 'DiGi\.Node\.Runtime\.Testing\.Classes\.NodeStepTestMap')  
The map, or null when the text is not one that keeps the rules of [NodeStepTestMap\(IEnumerable&lt;string&gt;, IEnumerable&lt;NodeStepTestMapRow&gt;\)](DiGi.Node.Runtime.Testing.md#DiGi.Node.Runtime.Testing.Create.NodeStepTestMap(System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_DiGi.Node.Runtime.Testing.Classes.NodeStepTestMapRow_) 'DiGi\.Node\.Runtime\.Testing\.Create\.NodeStepTestMap\(System\.Collections\.Generic\.IEnumerable\<string\>, System\.Collections\.Generic\.IEnumerable\<DiGi\.Node\.Runtime\.Testing\.Classes\.NodeStepTestMapRow\>\)')\.

<a name='DiGi.Node.Runtime.Testing.Create.NodeStepTestMap(System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_DiGi.Node.Runtime.Testing.Classes.NodeStepTestMapRow_)'></a>

## Create\.NodeStepTestMap\(IEnumerable\<string\>, IEnumerable\<NodeStepTestMapRow\>\) Method

Makes the content of a `map` output, as a fixture or as the expected answer of a step\.

```csharp
public static DiGi.Node.Runtime.Testing.Classes.NodeStepTestMap? NodeStepTestMap(System.Collections.Generic.IEnumerable<string>? columns, System.Collections.Generic.IEnumerable<DiGi.Node.Runtime.Testing.Classes.NodeStepTestMapRow>? nodeStepTestMapRows);
```
#### Parameters

<a name='DiGi.Node.Runtime.Testing.Create.NodeStepTestMap(System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_DiGi.Node.Runtime.Testing.Classes.NodeStepTestMapRow_).columns'></a>

`columns` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The names of the value columns, 1 to 10, each once\.

<a name='DiGi.Node.Runtime.Testing.Create.NodeStepTestMap(System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_DiGi.Node.Runtime.Testing.Classes.NodeStepTestMapRow_).nodeStepTestMapRows'></a>

`nodeStepTestMapRows` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[NodeStepTestMapRow](DiGi.Node.Runtime.Testing.Classes.md#DiGi.Node.Runtime.Testing.Classes.NodeStepTestMapRow 'DiGi\.Node\.Runtime\.Testing\.Classes\.NodeStepTestMapRow')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The rows, each with a finite value for every column and a key of its own\.

#### Returns
[NodeStepTestMap](DiGi.Node.Runtime.Testing.Classes.md#DiGi.Node.Runtime.Testing.Classes.NodeStepTestMap 'DiGi\.Node\.Runtime\.Testing\.Classes\.NodeStepTestMap')  
The map, or null when it breaks one of these rules, or a text holds a comma, a quote or a line break\.