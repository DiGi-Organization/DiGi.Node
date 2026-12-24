#### [DiGi\.Node\.Runtime\.Testing](DiGi.Node.Runtime.Testing.Overview.md 'DiGi\.Node\.Runtime\.Testing\.Overview')

## DiGi\.Node\.Runtime\.Testing\.Classes Namespace
### Classes

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestArtifact'></a>

## NodeStepTestArtifact Class

One artifact of an input: a file, or DiGi objects as JSON texts\. Every reading makes new objects, as on a machine\.

```csharp
public class NodeStepTestArtifact : DiGi.Node.Runtime.Interfaces.INodeStepArtifact
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeStepTestArtifact

Implements [DiGi\.Node\.Runtime\.Interfaces\.INodeStepArtifact](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepartifact 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepArtifact')
### Constructors

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestArtifact.NodeStepTestArtifact(string,string,string,string)'></a>

## NodeStepTestArtifact\(string, string, string, string\) Constructor

Initializes a new instance of the [NodeStepTestArtifact](DiGi.Node.Runtime.Testing.Classes.md#DiGi.Node.Runtime.Testing.Classes.NodeStepTestArtifact 'DiGi\.Node\.Runtime\.Testing\.Classes\.NodeStepTestArtifact') class for a file\.

```csharp
public NodeStepTestArtifact(string sha256, string path, string? fileName, string? mediaType);
```
#### Parameters

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestArtifact.NodeStepTestArtifact(string,string,string,string).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The id of the artifact\.

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestArtifact.NodeStepTestArtifact(string,string,string,string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file\.

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestArtifact.NodeStepTestArtifact(string,string,string,string).fileName'></a>

`fileName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The label of the file\.

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestArtifact.NodeStepTestArtifact(string,string,string,string).mediaType'></a>

`mediaType` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The media type of the file\.

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestArtifact.NodeStepTestArtifact(string,System.Collections.Generic.IEnumerable_string_)'></a>

## NodeStepTestArtifact\(string, IEnumerable\<string\>\) Constructor

Initializes a new instance of the [NodeStepTestArtifact](DiGi.Node.Runtime.Testing.Classes.md#DiGi.Node.Runtime.Testing.Classes.NodeStepTestArtifact 'DiGi\.Node\.Runtime\.Testing\.Classes\.NodeStepTestArtifact') class for objects\.

```csharp
public NodeStepTestArtifact(string sha256, System.Collections.Generic.IEnumerable<string> jsons);
```
#### Parameters

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestArtifact.NodeStepTestArtifact(string,System.Collections.Generic.IEnumerable_string_).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The id of the artifact\.

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestArtifact.NodeStepTestArtifact(string,System.Collections.Generic.IEnumerable_string_).jsons'></a>

`jsons` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The JSON text of every object\.
### Properties

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestArtifact.FileName'></a>

## NodeStepTestArtifact\.FileName Property

Gets the file name of an artifact that is a file, or null\. It is a label and never a path\.

```csharp
public string? FileName { get; }
```

Implements [FileName](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepartifact.filename 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepArtifact\.FileName')

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestArtifact.MediaType'></a>

## NodeStepTestArtifact\.MediaType Property

Gets the media type of an artifact that is a file, or null\.

```csharp
public string? MediaType { get; }
```

Implements [MediaType](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepartifact.mediatype 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepArtifact\.MediaType')

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestArtifact.Path'></a>

## NodeStepTestArtifact\.Path Property

Gets the file, or null for objects\.

```csharp
public string? Path { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestArtifact.Sha256'></a>

## NodeStepTestArtifact\.Sha256 Property

Gets the id of the artifact as lower\-case hexadecimal\.

```csharp
public string Sha256 { get; }
```

Implements [Sha256](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepartifact.sha256 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepArtifact\.Sha256')

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')
### Methods

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestArtifact.ObjectsAsync_T_(System.Threading.CancellationToken)'></a>

## NodeStepTestArtifact\.ObjectsAsync\<T\>\(CancellationToken\) Method

Reads the objects of the artifact\. Every type in it is checked against the manifest and the files of the package before any object is made\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<T>?> ObjectsAsync<T>(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken))
    where T : class;
```
#### Type parameters

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestArtifact.ObjectsAsync_T_(System.Threading.CancellationToken).T'></a>

`T`

The type of the objects, one the manifest allows for the input\.
#### Parameters

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestArtifact.ObjectsAsync_T_(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token of the job\.

Implements [ObjectsAsync&lt;T&gt;\(CancellationToken\)](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepartifact.objectsasync--1#digi-node-runtime-interfaces-inodestepartifact-objectsasync--1(system-threading-cancellationtoken) 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepArtifact\.ObjectsAsync\`\`1\(System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[T](DiGi.Node.Runtime.Testing.Classes.md#DiGi.Node.Runtime.Testing.Classes.NodeStepTestArtifact.ObjectsAsync_T_(System.Threading.CancellationToken).T 'DiGi\.Node\.Runtime\.Testing\.Classes\.NodeStepTestArtifact\.ObjectsAsync\<T\>\(System\.Threading\.CancellationToken\)\.T')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The objects in their order, or null when the artifact is a file or holds an object of another type\.

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestArtifact.OpenAsync(System.Threading.CancellationToken)'></a>

## NodeStepTestArtifact\.OpenAsync\(CancellationToken\) Method

Opens the uncompressed content of a file\. The caller disposes the stream\.

```csharp
public System.Threading.Tasks.Task<System.IO.Stream?> OpenAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestArtifact.OpenAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token of the job\.

Implements [OpenAsync\(CancellationToken\)](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepartifact.openasync#digi-node-runtime-interfaces-inodestepartifact-openasync(system-threading-cancellationtoken) 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepArtifact\.OpenAsync\(System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.IO\.Stream](https://learn.microsoft.com/en-us/dotnet/api/system.io.stream 'System\.IO\.Stream')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The stream, or null for an artifact of objects: those are read only through [DiGi\.Node\.Runtime\.Interfaces\.INodeStepArtifact\.ObjectsAsync&lt;&gt;\.Threading\.CancellationToken\)](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepartifact.objectsasync--1#digi-node-runtime-interfaces-inodestepartifact-objectsasync--1(system-threading-cancellationtoken) 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepArtifact\.ObjectsAsync\`\`1\(System\.Threading\.CancellationToken\)'), which checks their types\.

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext'></a>

## NodeStepTestContext Class

A step context for tests\. It holds a step to the rules of the worker and records what the step does; it has no network, as the real one has none\.

Make it with [NodeStepTestContext\(string, IEnumerable&lt;KeyValuePair&lt;string,NodeStepTestInput&gt;&gt;, IEnumerable&lt;PackagePort&gt;, IEnumerable&lt;KeyValuePair&lt;string,string&gt;&gt;, string, CancellationToken\)](DiGi.Node.Runtime.Testing.md#DiGi.Node.Runtime.Testing.Create.NodeStepTestContext(string,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_string,DiGi.Node.Runtime.Testing.Classes.NodeStepTestInput__,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_string,string__,string,System.Threading.CancellationToken) 'DiGi\.Node\.Runtime\.Testing\.Create\.NodeStepTestContext\(string, System\.Collections\.Generic\.IEnumerable\<System\.Collections\.Generic\.KeyValuePair\<string,DiGi\.Node\.Runtime\.Testing\.Classes\.NodeStepTestInput\>\>, System\.Collections\.Generic\.IEnumerable\<DiGi\.Node\.Classes\.PackagePort\>, System\.Collections\.Generic\.IEnumerable\<System\.Collections\.Generic\.KeyValuePair\<string,string\>\>, string, System\.Threading\.CancellationToken\)'), which also makes its folder. Disposing it removes the folder.

Not checked here: the types and media types of an output, and the size limits of a manifest.

```csharp
public sealed class NodeStepTestContext : DiGi.Node.Runtime.Interfaces.INodeStepContext, System.IDisposable
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeStepTestContext

Implements [DiGi\.Node\.Runtime\.Interfaces\.INodeStepContext](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepcontext 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepContext'), [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')
### Constructors

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext.NodeStepTestContext(string,string,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_string,DiGi.Node.Runtime.Testing.Classes.NodeStepTestInput__,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_string,string__,string,System.Threading.CancellationToken)'></a>

## NodeStepTestContext\(string, string, IEnumerable\<KeyValuePair\<string,NodeStepTestInput\>\>, IEnumerable\<PackagePort\>, IEnumerable\<KeyValuePair\<string,string\>\>, string, CancellationToken\) Constructor

Initializes a new instance of the [NodeStepTestContext](DiGi.Node.Runtime.Testing.Classes.md#DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext 'DiGi\.Node\.Runtime\.Testing\.Classes\.NodeStepTestContext') class\.

```csharp
public NodeStepTestContext(string directory, string? parametersJson, System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<string,DiGi.Node.Runtime.Testing.Classes.NodeStepTestInput>>? inputs, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.PackagePort>? packagePorts, System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<string,string>>? toolDirectories, string? checkpointJson, System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext.NodeStepTestContext(string,string,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_string,DiGi.Node.Runtime.Testing.Classes.NodeStepTestInput__,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_string,string__,string,System.Threading.CancellationToken).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder of the context\. It is removed with the context\.

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext.NodeStepTestContext(string,string,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_string,DiGi.Node.Runtime.Testing.Classes.NodeStepTestInput__,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_string,string__,string,System.Threading.CancellationToken).parametersJson'></a>

`parametersJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The parameters of the step as JSON text, or null\.

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext.NodeStepTestContext(string,string,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_string,DiGi.Node.Runtime.Testing.Classes.NodeStepTestInput__,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_string,string__,string,System.Threading.CancellationToken).inputs'></a>

`inputs` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Collections\.Generic\.KeyValuePair&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.keyvaluepair-2 'System\.Collections\.Generic\.KeyValuePair\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.keyvaluepair-2 'System\.Collections\.Generic\.KeyValuePair\`2')[NodeStepTestInput](DiGi.Node.Runtime.Testing.Classes.md#DiGi.Node.Runtime.Testing.Classes.NodeStepTestInput 'DiGi\.Node\.Runtime\.Testing\.Classes\.NodeStepTestInput')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.keyvaluepair-2 'System\.Collections\.Generic\.KeyValuePair\`2')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The inputs by name, or null\.

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext.NodeStepTestContext(string,string,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_string,DiGi.Node.Runtime.Testing.Classes.NodeStepTestInput__,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_string,string__,string,System.Threading.CancellationToken).packagePorts'></a>

`packagePorts` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Node\.Classes\.PackagePort](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packageport 'DiGi\.Node\.Classes\.PackagePort')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The outputs the manifest would declare, or null\.

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext.NodeStepTestContext(string,string,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_string,DiGi.Node.Runtime.Testing.Classes.NodeStepTestInput__,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_string,string__,string,System.Threading.CancellationToken).toolDirectories'></a>

`toolDirectories` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Collections\.Generic\.KeyValuePair&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.keyvaluepair-2 'System\.Collections\.Generic\.KeyValuePair\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.keyvaluepair-2 'System\.Collections\.Generic\.KeyValuePair\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.keyvaluepair-2 'System\.Collections\.Generic\.KeyValuePair\`2')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The folders of the tools by their name without the version, or null\.

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext.NodeStepTestContext(string,string,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_string,DiGi.Node.Runtime.Testing.Classes.NodeStepTestInput__,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_string,string__,string,System.Threading.CancellationToken).checkpointJson'></a>

`checkpointJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The checkpoint the job continues from, or null\.

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext.NodeStepTestContext(string,string,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_string,DiGi.Node.Runtime.Testing.Classes.NodeStepTestInput__,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_string,string__,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token the step sees\.
### Properties

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext.CancellationToken'></a>

## NodeStepTestContext\.CancellationToken Property

Gets the token that is cancelled when the job must stop\.

```csharp
public System.Threading.CancellationToken CancellationToken { get; }
```

Implements [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepcontext.cancellationtoken 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepContext\.CancellationToken')

#### Property Value
[System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext.CheckpointJson'></a>

## NodeStepTestContext\.CheckpointJson Property

Gets the checkpoint the job continues from, or null\. As on a machine, a checkpoint saved during the run does not change it: that one is [SavedCheckpointJson](DiGi.Node.Runtime.Testing.Classes.md#DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext.SavedCheckpointJson 'DiGi\.Node\.Runtime\.Testing\.Classes\.NodeStepTestContext\.SavedCheckpointJson')\.

```csharp
public string? CheckpointJson { get; }
```

Implements [CheckpointJson](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepcontext.checkpointjson 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepContext\.CheckpointJson')

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext.Inputs'></a>

## NodeStepTestContext\.Inputs Property

Gets the inputs of the step by the names of its manifest\.

```csharp
public System.Collections.Generic.IReadOnlyDictionary<string,DiGi.Node.Runtime.Interfaces.INodeStepInput> Inputs { get; }
```

Implements [Inputs](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepcontext.inputs 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepContext\.Inputs')

#### Property Value
[System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[DiGi\.Node\.Runtime\.Interfaces\.INodeStepInput](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepinput 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepInput')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext.Logs'></a>

## NodeStepTestContext\.Logs Property

Gets the log lines so far, in order\.

```csharp
public System.Collections.Generic.IReadOnlyList<DiGi.Node.Runtime.Testing.Classes.NodeStepTestLog> Logs { get; }
```

#### Property Value
[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[NodeStepTestLog](DiGi.Node.Runtime.Testing.Classes.md#DiGi.Node.Runtime.Testing.Classes.NodeStepTestLog 'DiGi\.Node\.Runtime\.Testing\.Classes\.NodeStepTestLog')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext.Outputs'></a>

## NodeStepTestContext\.Outputs Property

Gets the objects and files added to the outputs so far, in the order of the calls\.

```csharp
public System.Collections.Generic.IReadOnlyList<DiGi.Node.Runtime.Testing.Classes.NodeStepTestOutput> Outputs { get; }
```

#### Property Value
[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[NodeStepTestOutput](DiGi.Node.Runtime.Testing.Classes.md#DiGi.Node.Runtime.Testing.Classes.NodeStepTestOutput 'DiGi\.Node\.Runtime\.Testing\.Classes\.NodeStepTestOutput')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext.ParametersJson'></a>

## NodeStepTestContext\.ParametersJson Property

Gets the parameters of the step as JSON text, already checked against the schema of its manifest\.

```csharp
public string? ParametersJson { get; }
```

Implements [ParametersJson](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepcontext.parametersjson 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepContext\.ParametersJson')

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext.Reports'></a>

## NodeStepTestContext\.Reports Property

Gets the progress reports so far, in order\. A machine sends only the last one of a short time\.

```csharp
public System.Collections.Generic.IReadOnlyList<DiGi.Node.Runtime.Testing.Classes.NodeStepTestReport> Reports { get; }
```

#### Property Value
[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[NodeStepTestReport](DiGi.Node.Runtime.Testing.Classes.md#DiGi.Node.Runtime.Testing.Classes.NodeStepTestReport 'DiGi\.Node\.Runtime\.Testing\.Classes\.NodeStepTestReport')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext.SavedCheckpointJson'></a>

## NodeStepTestContext\.SavedCheckpointJson Property

Gets the last checkpoint the step saved, or null\. Give it to the next context to test that the step continues from it\.

```csharp
public string? SavedCheckpointJson { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext.ScratchDirectory'></a>

## NodeStepTestContext\.ScratchDirectory Property

Gets the folder the step may write to\. It is deleted after the job\.

```csharp
public string? ScratchDirectory { get; }
```

Implements [ScratchDirectory](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepcontext.scratchdirectory 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepContext\.ScratchDirectory')

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')
### Methods

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext.AddOutputAsync(string,object,System.Threading.CancellationToken)'></a>

## NodeStepTestContext\.AddOutputAsync\(string, object, CancellationToken\) Method

Adds a DiGi object to an output\. It throws when the manifest does not declare the output, and at a second object of an output that takes one\.

```csharp
public System.Threading.Tasks.Task AddOutputAsync(string name, object value, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext.AddOutputAsync(string,object,System.Threading.CancellationToken).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the output in the manifest\.

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext.AddOutputAsync(string,object,System.Threading.CancellationToken).value'></a>

`value` [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object')

The object, an `ISerializableObject` of the DiGi\.Core the package brings\. This assembly references nothing, so it cannot name that type; the worker refuses any other object\.

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext.AddOutputAsync(string,object,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token of the job\.

Implements [AddOutputAsync\(string, object, CancellationToken\)](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepcontext.addoutputasync#digi-node-runtime-interfaces-inodestepcontext-addoutputasync(system-string-system-object-system-threading-cancellationtoken) 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepContext\.AddOutputAsync\(System\.String,System\.Object,System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')  
The task that ends when the object is stored on this machine\.

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext.AddOutputFileAsync(string,string,System.Threading.CancellationToken)'></a>

## NodeStepTestContext\.AddOutputFileAsync\(string, string, CancellationToken\) Method

Adds a file to an output\. It throws when the manifest does not declare the output, and at a second file of an output that takes one\.

```csharp
public System.Threading.Tasks.Task AddOutputFileAsync(string name, string path, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext.AddOutputFileAsync(string,string,System.Threading.CancellationToken).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the output in the manifest\.

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext.AddOutputFileAsync(string,string,System.Threading.CancellationToken).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file, inside [DiGi\.Node\.Runtime\.Interfaces\.INodeStepContext\.ScratchDirectory](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepcontext.scratchdirectory 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepContext\.ScratchDirectory')\. Its name becomes the label of the artifact\.

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext.AddOutputFileAsync(string,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token of the job\.

Implements [AddOutputFileAsync\(string, string, CancellationToken\)](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepcontext.addoutputfileasync#digi-node-runtime-interfaces-inodestepcontext-addoutputfileasync(system-string-system-string-system-threading-cancellationtoken) 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepContext\.AddOutputFileAsync\(System\.String,System\.String,System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')  
The task that ends when the file is stored on this machine\.

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext.Dispose()'></a>

## NodeStepTestContext\.Dispose\(\) Method

Removes the folder of the context with everything in it\.

```csharp
public void Dispose();
```

Implements [Dispose\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable.dispose 'System\.IDisposable\.Dispose')

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext.Log(DiGi.Node.Runtime.Enums.NodeLogLevel,string,object[])'></a>

## NodeStepTestContext\.Log\(NodeLogLevel, string, object\[\]\) Method

Writes a line to the log of the job\.

```csharp
public void Log(DiGi.Node.Runtime.Enums.NodeLogLevel nodeLogLevel, string? template, params object?[] values);
```
#### Parameters

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext.Log(DiGi.Node.Runtime.Enums.NodeLogLevel,string,object[]).nodeLogLevel'></a>

`nodeLogLevel` [DiGi\.Node\.Runtime\.Enums\.NodeLogLevel](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.enums.nodeloglevel 'DiGi\.Node\.Runtime\.Enums\.NodeLogLevel')

The level of the line\.

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext.Log(DiGi.Node.Runtime.Enums.NodeLogLevel,string,object[]).template'></a>

`template` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The message template with named placeholders\.

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext.Log(DiGi.Node.Runtime.Enums.NodeLogLevel,string,object[]).values'></a>

`values` [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The values of the placeholders, in order\.

Implements [Log\(NodeLogLevel, string, object\[\]\)](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepcontext.log#digi-node-runtime-interfaces-inodestepcontext-log(digi-node-runtime-enums-nodeloglevel-system-string-system-object[]) 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepContext\.Log\(DiGi\.Node\.Runtime\.Enums\.NodeLogLevel,System\.String,System\.Object\[\]\)')

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext.Report(long,System.Nullable_long_,string)'></a>

## NodeStepTestContext\.Report\(long, Nullable\<long\>, string\) Method

Reports the progress of the job\.

```csharp
public void Report(long current, System.Nullable<long> total=null, string? message=null);
```
#### Parameters

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext.Report(long,System.Nullable_long_,string).current'></a>

`current` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The number of finished units\.

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext.Report(long,System.Nullable_long_,string).total'></a>

`total` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The number of all units, or null when it is unknown\.

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext.Report(long,System.Nullable_long_,string).message'></a>

`message` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The message for the user\.

Implements [Report\(long, Nullable&lt;long&gt;, string\)](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepcontext.report#digi-node-runtime-interfaces-inodestepcontext-report(system-int64-system-nullable{system-int64}-system-string) 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepContext\.Report\(System\.Int64,System\.Nullable\{System\.Int64\},System\.String\)')

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext.SaveCheckpointAsync(string,System.Threading.CancellationToken)'></a>

## NodeStepTestContext\.SaveCheckpointAsync\(string, CancellationToken\) Method

Keeps a checkpoint in [SavedCheckpointJson](DiGi.Node.Runtime.Testing.Classes.md#DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext.SavedCheckpointJson 'DiGi\.Node\.Runtime\.Testing\.Classes\.NodeStepTestContext\.SavedCheckpointJson')\. It is kept before the token is looked at, because a stopping job passes a cancelled token with its last checkpoint\.

```csharp
public System.Threading.Tasks.Task<bool> SaveCheckpointAsync(string? checkpointJson, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext.SaveCheckpointAsync(string,System.Threading.CancellationToken).checkpointJson'></a>

`checkpointJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The checkpoint as JSON text, at most 256 KiB\.

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext.SaveCheckpointAsync(string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token of the job\.

Implements [SaveCheckpointAsync\(string, CancellationToken\)](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepcontext.savecheckpointasync#digi-node-runtime-interfaces-inodestepcontext-savecheckpointasync(system-string-system-threading-cancellationtoken) 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepContext\.SaveCheckpointAsync\(System\.String,System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when it was kept; false when it is null, too large or no JSON\.

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext.ToolDirectory(string)'></a>

## NodeStepTestContext\.ToolDirectory\(string\) Method

Gets the folder of a tool package the manifest declares\. A step may read it and start its programs, not write to it\.

```csharp
public string? ToolDirectory(string toolName);
```
#### Parameters

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestContext.ToolDirectory(string).toolName'></a>

`toolName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the tool without its version, for example energyplus\.

Implements [ToolDirectory\(string\)](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepcontext.tooldirectory#digi-node-runtime-interfaces-inodestepcontext-tooldirectory(system-string) 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepContext\.ToolDirectory\(System\.String\)')

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The folder, or null when the manifest does not declare the tool\.

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestInput'></a>

## NodeStepTestInput Class

One input of a step under test\.

```csharp
public class NodeStepTestInput : DiGi.Node.Runtime.Interfaces.INodeStepInput
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeStepTestInput

Implements [DiGi\.Node\.Runtime\.Interfaces\.INodeStepInput](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepinput 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepInput')
### Constructors

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestInput.NodeStepTestInput(System.Collections.Generic.IEnumerable_DiGi.Node.Runtime.Testing.Classes.NodeStepTestArtifact_)'></a>

## NodeStepTestInput\(IEnumerable\<NodeStepTestArtifact\>\) Constructor

Initializes a new instance of the [NodeStepTestInput](DiGi.Node.Runtime.Testing.Classes.md#DiGi.Node.Runtime.Testing.Classes.NodeStepTestInput 'DiGi\.Node\.Runtime\.Testing\.Classes\.NodeStepTestInput') class with a count of one element per artifact\.

```csharp
public NodeStepTestInput(params System.Collections.Generic.IEnumerable<DiGi.Node.Runtime.Testing.Classes.NodeStepTestArtifact> nodeStepTestArtifacts);
```
#### Parameters

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestInput.NodeStepTestInput(System.Collections.Generic.IEnumerable_DiGi.Node.Runtime.Testing.Classes.NodeStepTestArtifact_).nodeStepTestArtifacts'></a>

`nodeStepTestArtifacts` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[NodeStepTestArtifact](DiGi.Node.Runtime.Testing.Classes.md#DiGi.Node.Runtime.Testing.Classes.NodeStepTestArtifact 'DiGi\.Node\.Runtime\.Testing\.Classes\.NodeStepTestArtifact')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The artifacts, in order\.
### Properties

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestInput.ActualCount'></a>

## NodeStepTestInput\.ActualCount Property

Gets or sets the number of elements there are\.

```csharp
public int ActualCount { get; set; }
```

Implements [ActualCount](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepinput.actualcount 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepInput\.ActualCount')

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestInput.Artifacts'></a>

## NodeStepTestInput\.Artifacts Property

Gets the artifacts\.

```csharp
public System.Collections.Generic.IReadOnlyList<DiGi.Node.Runtime.Interfaces.INodeStepArtifact> Artifacts { get; }
```

Implements [Artifacts](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepinput.artifacts 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepInput\.Artifacts')

#### Property Value
[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[DiGi\.Node\.Runtime\.Interfaces\.INodeStepArtifact](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepartifact 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepArtifact')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestInput.ExpectedCount'></a>

## NodeStepTestInput\.ExpectedCount Property

Gets or sets the number of elements there should be\. Set it above [ActualCount](DiGi.Node.Runtime.Testing.Classes.md#DiGi.Node.Runtime.Testing.Classes.NodeStepTestInput.ActualCount 'DiGi\.Node\.Runtime\.Testing\.Classes\.NodeStepTestInput\.ActualCount') to test a step that collects the outputs of a map of which elements failed\.

```csharp
public int ExpectedCount { get; set; }
```

Implements [ExpectedCount](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepinput.expectedcount 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepInput\.ExpectedCount')

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')
### Methods

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestInput.SingleAsync_T_(System.Threading.CancellationToken)'></a>

## NodeStepTestInput\.SingleAsync\<T\>\(CancellationToken\) Method

Reads the only object of an input that takes one\.

```csharp
public System.Threading.Tasks.Task<T?> SingleAsync<T>(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken))
    where T : class;
```
#### Type parameters

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestInput.SingleAsync_T_(System.Threading.CancellationToken).T'></a>

`T`

The type of the object, one the manifest allows for the input\.
#### Parameters

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestInput.SingleAsync_T_(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token of the job\.

Implements [SingleAsync&lt;T&gt;\(CancellationToken\)](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepinput.singleasync--1#digi-node-runtime-interfaces-inodestepinput-singleasync--1(system-threading-cancellationtoken) 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepInput\.SingleAsync\`\`1\(System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[T](DiGi.Node.Runtime.Testing.Classes.md#DiGi.Node.Runtime.Testing.Classes.NodeStepTestInput.SingleAsync_T_(System.Threading.CancellationToken).T 'DiGi\.Node\.Runtime\.Testing\.Classes\.NodeStepTestInput\.SingleAsync\<T\>\(System\.Threading\.CancellationToken\)\.T')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The object, or null when the input does not hold exactly one or it is of another type\.

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestInput.SingleFileAsync(System.Threading.CancellationToken)'></a>

## NodeStepTestInput\.SingleFileAsync\(CancellationToken\) Method

Puts the only file of an input that takes one on this machine, under a name the worker chooses\.

```csharp
public System.Threading.Tasks.Task<string?> SingleFileAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestInput.SingleFileAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token of the job\.

Implements [SingleFileAsync\(CancellationToken\)](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepinput.singlefileasync#digi-node-runtime-interfaces-inodestepinput-singlefileasync(system-threading-cancellationtoken) 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepInput\.SingleFileAsync\(System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The path of the file, or null when the input does not hold exactly one file\.

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestLog'></a>

## NodeStepTestLog Class

One line a step wrote to its log\.

```csharp
public class NodeStepTestLog
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeStepTestLog
### Constructors

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestLog.NodeStepTestLog(DiGi.Node.Runtime.Enums.NodeLogLevel,string,System.Collections.Generic.IEnumerable_object_)'></a>

## NodeStepTestLog\(NodeLogLevel, string, IEnumerable\<object\>\) Constructor

Initializes a new instance of the [NodeStepTestLog](DiGi.Node.Runtime.Testing.Classes.md#DiGi.Node.Runtime.Testing.Classes.NodeStepTestLog 'DiGi\.Node\.Runtime\.Testing\.Classes\.NodeStepTestLog') class\.

```csharp
public NodeStepTestLog(DiGi.Node.Runtime.Enums.NodeLogLevel nodeLogLevel, string? template, System.Collections.Generic.IEnumerable<object?>? values);
```
#### Parameters

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestLog.NodeStepTestLog(DiGi.Node.Runtime.Enums.NodeLogLevel,string,System.Collections.Generic.IEnumerable_object_).nodeLogLevel'></a>

`nodeLogLevel` [DiGi\.Node\.Runtime\.Enums\.NodeLogLevel](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.enums.nodeloglevel 'DiGi\.Node\.Runtime\.Enums\.NodeLogLevel')

The level of the line\.

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestLog.NodeStepTestLog(DiGi.Node.Runtime.Enums.NodeLogLevel,string,System.Collections.Generic.IEnumerable_object_).template'></a>

`template` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The message template\.

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestLog.NodeStepTestLog(DiGi.Node.Runtime.Enums.NodeLogLevel,string,System.Collections.Generic.IEnumerable_object_).values'></a>

`values` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The values of the placeholders, in order\.
### Properties

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestLog.NodeLogLevel'></a>

## NodeStepTestLog\.NodeLogLevel Property

Gets the level of the line\.

```csharp
public DiGi.Node.Runtime.Enums.NodeLogLevel NodeLogLevel { get; }
```

#### Property Value
[DiGi\.Node\.Runtime\.Enums\.NodeLogLevel](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.enums.nodeloglevel 'DiGi\.Node\.Runtime\.Enums\.NodeLogLevel')

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestLog.Template'></a>

## NodeStepTestLog\.Template Property

Gets the message template\.

```csharp
public string? Template { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestLog.Values'></a>

## NodeStepTestLog\.Values Property

Gets the values of the placeholders, in order\.

```csharp
public System.Collections.Generic.IReadOnlyList<object?> Values { get; }
```

#### Property Value
[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestMap'></a>

## NodeStepTestMap Class

The content of the `map` output of a step\. [NodeStepTestMap\(IEnumerable&lt;string&gt;, IEnumerable&lt;NodeStepTestMapRow&gt;\)](DiGi.Node.Runtime.Testing.md#DiGi.Node.Runtime.Testing.Create.NodeStepTestMap(System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_DiGi.Node.Runtime.Testing.Classes.NodeStepTestMapRow_) 'DiGi\.Node\.Runtime\.Testing\.Create\.NodeStepTestMap\(System\.Collections\.Generic\.IEnumerable\<string\>, System\.Collections\.Generic\.IEnumerable\<DiGi\.Node\.Runtime\.Testing\.Classes\.NodeStepTestMapRow\>\)') makes one that keeps the rules\.

```csharp
public class NodeStepTestMap
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeStepTestMap
### Constructors

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestMap.NodeStepTestMap(System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_DiGi.Node.Runtime.Testing.Classes.NodeStepTestMapRow_)'></a>

## NodeStepTestMap\(IEnumerable\<string\>, IEnumerable\<NodeStepTestMapRow\>\) Constructor

Initializes a new instance of the [NodeStepTestMap](DiGi.Node.Runtime.Testing.Classes.md#DiGi.Node.Runtime.Testing.Classes.NodeStepTestMap 'DiGi\.Node\.Runtime\.Testing\.Classes\.NodeStepTestMap') class\.

```csharp
public NodeStepTestMap(System.Collections.Generic.IEnumerable<string> columns, System.Collections.Generic.IEnumerable<DiGi.Node.Runtime.Testing.Classes.NodeStepTestMapRow> nodeStepTestMapRows);
```
#### Parameters

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestMap.NodeStepTestMap(System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_DiGi.Node.Runtime.Testing.Classes.NodeStepTestMapRow_).columns'></a>

`columns` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The names of the value columns\.

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestMap.NodeStepTestMap(System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_DiGi.Node.Runtime.Testing.Classes.NodeStepTestMapRow_).nodeStepTestMapRows'></a>

`nodeStepTestMapRows` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[NodeStepTestMapRow](DiGi.Node.Runtime.Testing.Classes.md#DiGi.Node.Runtime.Testing.Classes.NodeStepTestMapRow 'DiGi\.Node\.Runtime\.Testing\.Classes\.NodeStepTestMapRow')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The rows\.
### Properties

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestMap.Columns'></a>

## NodeStepTestMap\.Columns Property

Gets the names of the value columns\.

```csharp
public System.Collections.Generic.IReadOnlyList<string> Columns { get; }
```

#### Property Value
[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestMap.Rows'></a>

## NodeStepTestMap\.Rows Property

Gets the rows\.

```csharp
public System.Collections.Generic.IReadOnlyList<DiGi.Node.Runtime.Testing.Classes.NodeStepTestMapRow> Rows { get; }
```

#### Property Value
[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[NodeStepTestMapRow](DiGi.Node.Runtime.Testing.Classes.md#DiGi.Node.Runtime.Testing.Classes.NodeStepTestMapRow 'DiGi\.Node\.Runtime\.Testing\.Classes\.NodeStepTestMapRow')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestMapRow'></a>

## NodeStepTestMapRow Class

One building in the `map` output of a step\. Its key is `(CountyId, Reference)`, because a reference is unique only within a county part\.

```csharp
public class NodeStepTestMapRow
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeStepTestMapRow
### Constructors

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestMapRow.NodeStepTestMapRow(int,string,System.Collections.Generic.IEnumerable_double_)'></a>

## NodeStepTestMapRow\(int, string, IEnumerable\<double\>\) Constructor

Initializes a new instance of the [NodeStepTestMapRow](DiGi.Node.Runtime.Testing.Classes.md#DiGi.Node.Runtime.Testing.Classes.NodeStepTestMapRow 'DiGi\.Node\.Runtime\.Testing\.Classes\.NodeStepTestMapRow') class\.

```csharp
public NodeStepTestMapRow(int countyId, string reference, params System.Collections.Generic.IEnumerable<double> values);
```
#### Parameters

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestMapRow.NodeStepTestMapRow(int,string,System.Collections.Generic.IEnumerable_double_).countyId'></a>

`countyId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The id of the county part\.

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestMapRow.NodeStepTestMapRow(int,string,System.Collections.Generic.IEnumerable_double_).reference'></a>

`reference` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The reference of the building\.

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestMapRow.NodeStepTestMapRow(int,string,System.Collections.Generic.IEnumerable_double_).values'></a>

`values` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The values, in the order of the columns\.
### Properties

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestMapRow.CountyId'></a>

## NodeStepTestMapRow\.CountyId Property

Gets the id of the county part\.

```csharp
public int CountyId { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestMapRow.Reference'></a>

## NodeStepTestMapRow\.Reference Property

Gets the reference of the building\.

```csharp
public string Reference { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestMapRow.Values'></a>

## NodeStepTestMapRow\.Values Property

Gets the values, in the order of the columns\.

```csharp
public System.Collections.Generic.IReadOnlyList<double> Values { get; }
```

#### Property Value
[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestOutput'></a>

## NodeStepTestOutput Class

One object or file a step added to an output, as it was at that moment\.

```csharp
public class NodeStepTestOutput
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeStepTestOutput
### Constructors

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestOutput.NodeStepTestOutput(string,DiGi.Core.Interfaces.ISerializableObject,string,string)'></a>

## NodeStepTestOutput\(string, ISerializableObject, string, string\) Constructor

Initializes a new instance of the [NodeStepTestOutput](DiGi.Node.Runtime.Testing.Classes.md#DiGi.Node.Runtime.Testing.Classes.NodeStepTestOutput 'DiGi\.Node\.Runtime\.Testing\.Classes\.NodeStepTestOutput') class\.

```csharp
public NodeStepTestOutput(string name, DiGi.Core.Interfaces.ISerializableObject? serializableObject, string? fileName, string? path);
```
#### Parameters

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestOutput.NodeStepTestOutput(string,DiGi.Core.Interfaces.ISerializableObject,string,string).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the output\.

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestOutput.NodeStepTestOutput(string,DiGi.Core.Interfaces.ISerializableObject,string,string).serializableObject'></a>

`serializableObject` [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')

The object read back from its JSON text, or null for a file\.

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestOutput.NodeStepTestOutput(string,DiGi.Core.Interfaces.ISerializableObject,string,string).fileName'></a>

`fileName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The label of the file, or null for an object\.

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestOutput.NodeStepTestOutput(string,DiGi.Core.Interfaces.ISerializableObject,string,string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The copy of the file, or null for an object\.
### Properties

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestOutput.FileName'></a>

## NodeStepTestOutput\.FileName Property

Gets the label of the file, or null for an object\.

```csharp
public string? FileName { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestOutput.Name'></a>

## NodeStepTestOutput\.Name Property

Gets the name of the output\.

```csharp
public string Name { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestOutput.Path'></a>

## NodeStepTestOutput\.Path Property

Gets the copy of the file, or null for an object\. It is removed with the context\.

```csharp
public string? Path { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestOutput.SerializableObject'></a>

## NodeStepTestOutput\.SerializableObject Property

Gets the object, or null for a file\. It is read back from its JSON text, so what the text does not hold is missing here, as it is for the next step\.

```csharp
public DiGi.Core.Interfaces.ISerializableObject? SerializableObject { get; }
```

#### Property Value
[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestReport'></a>

## NodeStepTestReport Class

One progress report of a step\.

```csharp
public class NodeStepTestReport
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeStepTestReport
### Constructors

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestReport.NodeStepTestReport(long,System.Nullable_long_,string)'></a>

## NodeStepTestReport\(long, Nullable\<long\>, string\) Constructor

Initializes a new instance of the [NodeStepTestReport](DiGi.Node.Runtime.Testing.Classes.md#DiGi.Node.Runtime.Testing.Classes.NodeStepTestReport 'DiGi\.Node\.Runtime\.Testing\.Classes\.NodeStepTestReport') class\.

```csharp
public NodeStepTestReport(long current, System.Nullable<long> total, string? message);
```
#### Parameters

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestReport.NodeStepTestReport(long,System.Nullable_long_,string).current'></a>

`current` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The number of finished units\.

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestReport.NodeStepTestReport(long,System.Nullable_long_,string).total'></a>

`total` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The number of all units, or null\.

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestReport.NodeStepTestReport(long,System.Nullable_long_,string).message'></a>

`message` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The message for the user, or null\.
### Properties

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestReport.Current'></a>

## NodeStepTestReport\.Current Property

Gets the number of finished units\.

```csharp
public long Current { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestReport.Message'></a>

## NodeStepTestReport\.Message Property

Gets the message for the user, or null\.

```csharp
public string? Message { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Runtime.Testing.Classes.NodeStepTestReport.Total'></a>

## NodeStepTestReport\.Total Property

Gets the number of all units, or null\.

```csharp
public System.Nullable<long> Total { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')