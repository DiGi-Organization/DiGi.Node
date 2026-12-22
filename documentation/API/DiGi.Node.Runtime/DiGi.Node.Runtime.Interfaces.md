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