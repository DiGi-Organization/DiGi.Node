#### [DiGi\.Node\.Runtime](DiGi.Node.Runtime.Overview.md 'DiGi\.Node\.Runtime\.Overview')

## DiGi\.Node\.Runtime\.Interfaces Namespace
### Interfaces

<a name='DiGi.Node.Runtime.Interfaces.INodeJobContext'></a>

## INodeJobContext Interface

Defines everything a task package sees of the node that runs it\.

Packages compile against this interface, so a released version never changes: a later member goes to a new interface that extends this one.

```csharp
public interface INodeJobContext
```
### Properties

<a name='DiGi.Node.Runtime.Interfaces.INodeJobContext.CancellationToken'></a>

## INodeJobContext\.CancellationToken Property

Gets the token that is cancelled when the job must stop\.

```csharp
System.Threading.CancellationToken CancellationToken { get; }
```

#### Property Value
[System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

<a name='DiGi.Node.Runtime.Interfaces.INodeJobContext.CheckpointJson'></a>

## INodeJobContext\.CheckpointJson Property

Gets the last checkpoint stored on the server for this job, or null when the job starts from the beginning\.

```csharp
string? CheckpointJson { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Runtime.Interfaces.INodeJobContext.HttpClient'></a>

## INodeJobContext\.HttpClient Property

Gets the client whose requests go through the broker of the tray, or null when the node has no broker\. The worker itself has no network\.

```csharp
System.Net.Http.HttpClient? HttpClient { get; }
```

#### Property Value
[System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')

<a name='DiGi.Node.Runtime.Interfaces.INodeJobContext.InputJson'></a>

## INodeJobContext\.InputJson Property

Gets the input of the job as JSON text\.

```csharp
string? InputJson { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Runtime.Interfaces.INodeJobContext.ScratchDirectory'></a>

## INodeJobContext\.ScratchDirectory Property

Gets the folder the job may write to\. It is deleted after the job\.

```csharp
string? ScratchDirectory { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')
### Methods

<a name='DiGi.Node.Runtime.Interfaces.INodeJobContext.Log(DiGi.Node.Runtime.Enums.NodeLogLevel,string,object[])'></a>

## INodeJobContext\.Log\(NodeLogLevel, string, object\[\]\) Method

Writes a line to the log of the job\.

```csharp
void Log(DiGi.Node.Runtime.Enums.NodeLogLevel nodeLogLevel, string? template, params object?[] values);
```
#### Parameters

<a name='DiGi.Node.Runtime.Interfaces.INodeJobContext.Log(DiGi.Node.Runtime.Enums.NodeLogLevel,string,object[]).nodeLogLevel'></a>

`nodeLogLevel` [NodeLogLevel](DiGi.Node.Runtime.Enums.md#DiGi.Node.Runtime.Enums.NodeLogLevel 'DiGi\.Node\.Runtime\.Enums\.NodeLogLevel')

The level of the line\.

<a name='DiGi.Node.Runtime.Interfaces.INodeJobContext.Log(DiGi.Node.Runtime.Enums.NodeLogLevel,string,object[]).template'></a>

`template` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The message template with named placeholders\.

<a name='DiGi.Node.Runtime.Interfaces.INodeJobContext.Log(DiGi.Node.Runtime.Enums.NodeLogLevel,string,object[]).values'></a>

`values` [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The values of the placeholders, in order\.

<a name='DiGi.Node.Runtime.Interfaces.INodeJobContext.Report(long,System.Nullable_long_,string)'></a>

## INodeJobContext\.Report\(long, Nullable\<long\>, string\) Method

Reports the progress of the job\.

```csharp
void Report(long current, System.Nullable<long> total=null, string? message=null);
```
#### Parameters

<a name='DiGi.Node.Runtime.Interfaces.INodeJobContext.Report(long,System.Nullable_long_,string).current'></a>

`current` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The number of finished units\.

<a name='DiGi.Node.Runtime.Interfaces.INodeJobContext.Report(long,System.Nullable_long_,string).total'></a>

`total` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The number of all units, or null when it is unknown\.

<a name='DiGi.Node.Runtime.Interfaces.INodeJobContext.Report(long,System.Nullable_long_,string).message'></a>

`message` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The message for the user\.

<a name='DiGi.Node.Runtime.Interfaces.INodeJobContext.SaveCheckpointAsync(string,System.Threading.CancellationToken)'></a>

## INodeJobContext\.SaveCheckpointAsync\(string, CancellationToken\) Method

Saves a checkpoint from which the job can continue on any machine\.

```csharp
System.Threading.Tasks.Task<bool> SaveCheckpointAsync(string? checkpointJson, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.Runtime.Interfaces.INodeJobContext.SaveCheckpointAsync(string,System.Threading.CancellationToken).checkpointJson'></a>

`checkpointJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The checkpoint as JSON text, at most 256 KiB\.

<a name='DiGi.Node.Runtime.Interfaces.INodeJobContext.SaveCheckpointAsync(string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token of the job\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the tray accepted the checkpoint for delivery; false when it is null, too large, or the job is ending\.

<a name='DiGi.Node.Runtime.Interfaces.INodeStep'></a>

## INodeStep Interface

Defines the entry point of a step package: a pure function from its inputs and parameters to its outputs\. The worker creates one instance through its public constructor without parameters and calls it once\.

Packages compile against this interface, so a released version never changes.

```csharp
public interface INodeStep
```
### Methods

<a name='DiGi.Node.Runtime.Interfaces.INodeStep.ExecuteAsync(DiGi.Node.Runtime.Interfaces.INodeStepContext)'></a>

## INodeStep\.ExecuteAsync\(INodeStepContext\) Method

Runs the step\. An exception means that the step failed; a [System\.OperationCanceledException](https://learn.microsoft.com/en-us/dotnet/api/system.operationcanceledexception 'System\.OperationCanceledException') after [CancellationToken](DiGi.Node.Runtime.Interfaces.md#DiGi.Node.Runtime.Interfaces.INodeStepContext.CancellationToken 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepContext\.CancellationToken') was cancelled means that it stopped as asked\.

```csharp
System.Threading.Tasks.Task<DiGi.Node.Runtime.Classes.NodeStepResult> ExecuteAsync(DiGi.Node.Runtime.Interfaces.INodeStepContext nodeStepContext);
```
#### Parameters

<a name='DiGi.Node.Runtime.Interfaces.INodeStep.ExecuteAsync(DiGi.Node.Runtime.Interfaces.INodeStepContext).nodeStepContext'></a>

`nodeStepContext` [INodeStepContext](DiGi.Node.Runtime.Interfaces.md#DiGi.Node.Runtime.Interfaces.INodeStepContext 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepContext')

What the step sees of the node that runs it\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeStepResult](DiGi.Node.Runtime.Classes.md#DiGi.Node.Runtime.Classes.NodeStepResult 'DiGi\.Node\.Runtime\.Classes\.NodeStepResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The result\. When it says succeeded, the outputs added must match the manifest of the package, or the job fails\.

<a name='DiGi.Node.Runtime.Interfaces.INodeStepArtifact'></a>

## INodeStepArtifact Interface

Defines the handle of one artifact of an input\.

Packages compile against this interface, so a released version never changes: a later member goes to a new interface that extends this one.

```csharp
public interface INodeStepArtifact
```
### Properties

<a name='DiGi.Node.Runtime.Interfaces.INodeStepArtifact.FileName'></a>

## INodeStepArtifact\.FileName Property

Gets the file name of an artifact that is a file, or null\. It is a label and never a path\.

```csharp
string? FileName { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Runtime.Interfaces.INodeStepArtifact.MediaType'></a>

## INodeStepArtifact\.MediaType Property

Gets the media type of an artifact that is a file, or null\.

```csharp
string? MediaType { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Runtime.Interfaces.INodeStepArtifact.Sha256'></a>

## INodeStepArtifact\.Sha256 Property

Gets the id of the artifact as lower\-case hexadecimal\.

```csharp
string Sha256 { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')
### Methods

<a name='DiGi.Node.Runtime.Interfaces.INodeStepArtifact.ObjectsAsync_T_(System.Threading.CancellationToken)'></a>

## INodeStepArtifact\.ObjectsAsync\<T\>\(CancellationToken\) Method

Reads the objects of the artifact\. Every type in it is checked against the manifest and the files of the package before any object is made\.

```csharp
System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<T>?> ObjectsAsync<T>(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken))
    where T : class;
```
#### Type parameters

<a name='DiGi.Node.Runtime.Interfaces.INodeStepArtifact.ObjectsAsync_T_(System.Threading.CancellationToken).T'></a>

`T`

The type of the objects, one the manifest allows for the input\.
#### Parameters

<a name='DiGi.Node.Runtime.Interfaces.INodeStepArtifact.ObjectsAsync_T_(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token of the job\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[T](DiGi.Node.Runtime.Interfaces.md#DiGi.Node.Runtime.Interfaces.INodeStepArtifact.ObjectsAsync_T_(System.Threading.CancellationToken).T 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepArtifact\.ObjectsAsync\<T\>\(System\.Threading\.CancellationToken\)\.T')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The objects in their order, or null when the artifact is a file or holds an object of another type\.

<a name='DiGi.Node.Runtime.Interfaces.INodeStepArtifact.OpenAsync(System.Threading.CancellationToken)'></a>

## INodeStepArtifact\.OpenAsync\(CancellationToken\) Method

Opens the uncompressed content of a file\. The caller disposes the stream\.

```csharp
System.Threading.Tasks.Task<System.IO.Stream?> OpenAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.Runtime.Interfaces.INodeStepArtifact.OpenAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token of the job\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.IO\.Stream](https://learn.microsoft.com/en-us/dotnet/api/system.io.stream 'System\.IO\.Stream')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The stream, or null for an artifact of objects: those are read only through [ObjectsAsync&lt;T&gt;\(CancellationToken\)](DiGi.Node.Runtime.Interfaces.md#DiGi.Node.Runtime.Interfaces.INodeStepArtifact.ObjectsAsync_T_(System.Threading.CancellationToken) 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepArtifact\.ObjectsAsync\<T\>\(System\.Threading\.CancellationToken\)'), which checks their types\.

<a name='DiGi.Node.Runtime.Interfaces.INodeStepContext'></a>

## INodeStepContext Interface

Defines everything a step package sees of the node that runs it\. A step has no network, so there is no client here\.

Packages compile against this interface, so a released version never changes: a later member goes to a new interface that extends this one.

```csharp
public interface INodeStepContext
```
### Properties

<a name='DiGi.Node.Runtime.Interfaces.INodeStepContext.CancellationToken'></a>

## INodeStepContext\.CancellationToken Property

Gets the token that is cancelled when the job must stop\.

```csharp
System.Threading.CancellationToken CancellationToken { get; }
```

#### Property Value
[System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

<a name='DiGi.Node.Runtime.Interfaces.INodeStepContext.CheckpointJson'></a>

## INodeStepContext\.CheckpointJson Property

Gets the last checkpoint stored on the server for this job, or null when the job starts from the beginning\. A checkpoint is complete in itself: nothing else of an earlier run is there\.

```csharp
string? CheckpointJson { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Runtime.Interfaces.INodeStepContext.Inputs'></a>

## INodeStepContext\.Inputs Property

Gets the inputs of the step by the names of its manifest\.

```csharp
System.Collections.Generic.IReadOnlyDictionary<string,DiGi.Node.Runtime.Interfaces.INodeStepInput> Inputs { get; }
```

#### Property Value
[System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[INodeStepInput](DiGi.Node.Runtime.Interfaces.md#DiGi.Node.Runtime.Interfaces.INodeStepInput 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepInput')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

<a name='DiGi.Node.Runtime.Interfaces.INodeStepContext.ParametersJson'></a>

## INodeStepContext\.ParametersJson Property

Gets the parameters of the step as JSON text, already checked against the schema of its manifest\.

```csharp
string? ParametersJson { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Runtime.Interfaces.INodeStepContext.ScratchDirectory'></a>

## INodeStepContext\.ScratchDirectory Property

Gets the folder the step may write to\. It is deleted after the job\.

```csharp
string? ScratchDirectory { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')
### Methods

<a name='DiGi.Node.Runtime.Interfaces.INodeStepContext.AddOutputAsync(string,object,System.Threading.CancellationToken)'></a>

## INodeStepContext\.AddOutputAsync\(string, object, CancellationToken\) Method

Adds a DiGi object to an output\. It throws when the manifest does not declare the output, and at a second object of an output that takes one\.

```csharp
System.Threading.Tasks.Task AddOutputAsync(string name, object value, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.Runtime.Interfaces.INodeStepContext.AddOutputAsync(string,object,System.Threading.CancellationToken).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the output in the manifest\.

<a name='DiGi.Node.Runtime.Interfaces.INodeStepContext.AddOutputAsync(string,object,System.Threading.CancellationToken).value'></a>

`value` [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object')

The object, an `ISerializableObject` of the DiGi\.Core the package brings\. This assembly references nothing, so it cannot name that type; the worker refuses any other object\.

<a name='DiGi.Node.Runtime.Interfaces.INodeStepContext.AddOutputAsync(string,object,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token of the job\.

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')  
The task that ends when the object is stored on this machine\.

<a name='DiGi.Node.Runtime.Interfaces.INodeStepContext.AddOutputFileAsync(string,string,System.Threading.CancellationToken)'></a>

## INodeStepContext\.AddOutputFileAsync\(string, string, CancellationToken\) Method

Adds a file to an output\. It throws when the manifest does not declare the output, and at a second file of an output that takes one\.

```csharp
System.Threading.Tasks.Task AddOutputFileAsync(string name, string path, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.Runtime.Interfaces.INodeStepContext.AddOutputFileAsync(string,string,System.Threading.CancellationToken).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the output in the manifest\.

<a name='DiGi.Node.Runtime.Interfaces.INodeStepContext.AddOutputFileAsync(string,string,System.Threading.CancellationToken).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file, inside [ScratchDirectory](DiGi.Node.Runtime.Interfaces.md#DiGi.Node.Runtime.Interfaces.INodeStepContext.ScratchDirectory 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepContext\.ScratchDirectory')\. Its name becomes the label of the artifact\.

<a name='DiGi.Node.Runtime.Interfaces.INodeStepContext.AddOutputFileAsync(string,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token of the job\.

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')  
The task that ends when the file is stored on this machine\.

<a name='DiGi.Node.Runtime.Interfaces.INodeStepContext.Log(DiGi.Node.Runtime.Enums.NodeLogLevel,string,object[])'></a>

## INodeStepContext\.Log\(NodeLogLevel, string, object\[\]\) Method

Writes a line to the log of the job\.

```csharp
void Log(DiGi.Node.Runtime.Enums.NodeLogLevel nodeLogLevel, string? template, params object?[] values);
```
#### Parameters

<a name='DiGi.Node.Runtime.Interfaces.INodeStepContext.Log(DiGi.Node.Runtime.Enums.NodeLogLevel,string,object[]).nodeLogLevel'></a>

`nodeLogLevel` [NodeLogLevel](DiGi.Node.Runtime.Enums.md#DiGi.Node.Runtime.Enums.NodeLogLevel 'DiGi\.Node\.Runtime\.Enums\.NodeLogLevel')

The level of the line\.

<a name='DiGi.Node.Runtime.Interfaces.INodeStepContext.Log(DiGi.Node.Runtime.Enums.NodeLogLevel,string,object[]).template'></a>

`template` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The message template with named placeholders\.

<a name='DiGi.Node.Runtime.Interfaces.INodeStepContext.Log(DiGi.Node.Runtime.Enums.NodeLogLevel,string,object[]).values'></a>

`values` [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The values of the placeholders, in order\.

<a name='DiGi.Node.Runtime.Interfaces.INodeStepContext.Report(long,System.Nullable_long_,string)'></a>

## INodeStepContext\.Report\(long, Nullable\<long\>, string\) Method

Reports the progress of the job\.

```csharp
void Report(long current, System.Nullable<long> total=null, string? message=null);
```
#### Parameters

<a name='DiGi.Node.Runtime.Interfaces.INodeStepContext.Report(long,System.Nullable_long_,string).current'></a>

`current` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The number of finished units\.

<a name='DiGi.Node.Runtime.Interfaces.INodeStepContext.Report(long,System.Nullable_long_,string).total'></a>

`total` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The number of all units, or null when it is unknown\.

<a name='DiGi.Node.Runtime.Interfaces.INodeStepContext.Report(long,System.Nullable_long_,string).message'></a>

`message` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The message for the user\.

<a name='DiGi.Node.Runtime.Interfaces.INodeStepContext.SaveCheckpointAsync(string,System.Threading.CancellationToken)'></a>

## INodeStepContext\.SaveCheckpointAsync\(string, CancellationToken\) Method

Saves a checkpoint from which the job can continue on any machine\.

```csharp
System.Threading.Tasks.Task<bool> SaveCheckpointAsync(string? checkpointJson, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.Runtime.Interfaces.INodeStepContext.SaveCheckpointAsync(string,System.Threading.CancellationToken).checkpointJson'></a>

`checkpointJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The checkpoint as JSON text, at most 256 KiB\.

<a name='DiGi.Node.Runtime.Interfaces.INodeStepContext.SaveCheckpointAsync(string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token of the job\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the tray accepted the checkpoint for delivery; false when it is null, too large, or the job is ending\.

<a name='DiGi.Node.Runtime.Interfaces.INodeStepContext.ToolDirectory(string)'></a>

## INodeStepContext\.ToolDirectory\(string\) Method

Gets the folder of a tool package the manifest declares\. A step may read it and start its programs, not write to it\.

```csharp
string? ToolDirectory(string toolName);
```
#### Parameters

<a name='DiGi.Node.Runtime.Interfaces.INodeStepContext.ToolDirectory(string).toolName'></a>

`toolName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the tool without its version, for example energyplus\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The folder, or null when the manifest does not declare the tool\.

<a name='DiGi.Node.Runtime.Interfaces.INodeStepInput'></a>

## INodeStepInput Interface

Defines one named input of a step: its artifacts in the order the server gave them\.

Packages compile against this interface, so a released version never changes: a later member goes to a new interface that extends this one.

```csharp
public interface INodeStepInput
```
### Properties

<a name='DiGi.Node.Runtime.Interfaces.INodeStepInput.ActualCount'></a>

## INodeStepInput\.ActualCount Property

Gets the number of elements there are\.

```csharp
int ActualCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Runtime.Interfaces.INodeStepInput.Artifacts'></a>

## INodeStepInput\.Artifacts Property

Gets the artifacts\.

```csharp
System.Collections.Generic.IReadOnlyList<DiGi.Node.Runtime.Interfaces.INodeStepArtifact> Artifacts { get; }
```

#### Property Value
[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[INodeStepArtifact](DiGi.Node.Runtime.Interfaces.md#DiGi.Node.Runtime.Interfaces.INodeStepArtifact 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepArtifact')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

<a name='DiGi.Node.Runtime.Interfaces.INodeStepInput.ExpectedCount'></a>

## INodeStepInput\.ExpectedCount Property

Gets the number of elements there should be\. For a step that collects the outputs of a map it is higher than [ActualCount](DiGi.Node.Runtime.Interfaces.md#DiGi.Node.Runtime.Interfaces.INodeStepInput.ActualCount 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepInput\.ActualCount') when elements failed within the limit of the workflow\.

```csharp
int ExpectedCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')
### Methods

<a name='DiGi.Node.Runtime.Interfaces.INodeStepInput.SingleAsync_T_(System.Threading.CancellationToken)'></a>

## INodeStepInput\.SingleAsync\<T\>\(CancellationToken\) Method

Reads the only object of an input that takes one\.

```csharp
System.Threading.Tasks.Task<T?> SingleAsync<T>(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken))
    where T : class;
```
#### Type parameters

<a name='DiGi.Node.Runtime.Interfaces.INodeStepInput.SingleAsync_T_(System.Threading.CancellationToken).T'></a>

`T`

The type of the object, one the manifest allows for the input\.
#### Parameters

<a name='DiGi.Node.Runtime.Interfaces.INodeStepInput.SingleAsync_T_(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token of the job\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[T](DiGi.Node.Runtime.Interfaces.md#DiGi.Node.Runtime.Interfaces.INodeStepInput.SingleAsync_T_(System.Threading.CancellationToken).T 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepInput\.SingleAsync\<T\>\(System\.Threading\.CancellationToken\)\.T')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The object, or null when the input does not hold exactly one or it is of another type\.

<a name='DiGi.Node.Runtime.Interfaces.INodeStepInput.SingleFileAsync(System.Threading.CancellationToken)'></a>

## INodeStepInput\.SingleFileAsync\(CancellationToken\) Method

Puts the only file of an input that takes one on this machine, under a name the worker chooses\.

```csharp
System.Threading.Tasks.Task<string?> SingleFileAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.Runtime.Interfaces.INodeStepInput.SingleFileAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token of the job\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The path of the file, or null when the input does not hold exactly one file\.

<a name='DiGi.Node.Runtime.Interfaces.INodeTask'></a>

## INodeTask Interface

Defines the entry point of a task package\. The worker creates one instance through its public constructor without parameters and calls it once\.

Packages compile against this interface, so a released version never changes.

```csharp
public interface INodeTask
```
### Methods

<a name='DiGi.Node.Runtime.Interfaces.INodeTask.ExecuteAsync(DiGi.Node.Runtime.Interfaces.INodeJobContext)'></a>

## INodeTask\.ExecuteAsync\(INodeJobContext\) Method

Runs the job\. An exception means that the job failed; a [System\.OperationCanceledException](https://learn.microsoft.com/en-us/dotnet/api/system.operationcanceledexception 'System\.OperationCanceledException') after [CancellationToken](DiGi.Node.Runtime.Interfaces.md#DiGi.Node.Runtime.Interfaces.INodeJobContext.CancellationToken 'DiGi\.Node\.Runtime\.Interfaces\.INodeJobContext\.CancellationToken') was cancelled means that it stopped as asked\.

```csharp
System.Threading.Tasks.Task<string?> ExecuteAsync(DiGi.Node.Runtime.Interfaces.INodeJobContext nodeJobContext);
```
#### Parameters

<a name='DiGi.Node.Runtime.Interfaces.INodeTask.ExecuteAsync(DiGi.Node.Runtime.Interfaces.INodeJobContext).nodeJobContext'></a>

`nodeJobContext` [INodeJobContext](DiGi.Node.Runtime.Interfaces.md#DiGi.Node.Runtime.Interfaces.INodeJobContext 'DiGi\.Node\.Runtime\.Interfaces\.INodeJobContext')

What the job sees of the node that runs it\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The result as JSON text, at most 1 MiB, or null for a job without one\.