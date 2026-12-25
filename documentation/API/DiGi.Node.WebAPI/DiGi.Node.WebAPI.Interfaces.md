#### [DiGi\.Node\.WebAPI](DiGi.Node.WebAPI.Overview.md 'DiGi\.Node\.WebAPI\.Overview')

## DiGi\.Node\.WebAPI\.Interfaces Namespace
### Interfaces

<a name='DiGi.Node.WebAPI.Interfaces.INodeServerStep'></a>

## INodeServerStep Interface

A step of a workflow that the server itself runs \(18 §7\)\. It is code of a server release, not a package\. Register it as a singleton of this interface\.

One runs at a time on the whole server. It may be stopped and started again, so running it twice must not change more than running it once.

```csharp
public interface INodeServerStep
```

Derived  
↳ [NodeBuildingTilesServerStep](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeBuildingTilesServerStep 'DiGi\.Node\.WebAPI\.Classes\.NodeBuildingTilesServerStep')  
↳ [NodeEPWServerStep](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeEPWServerStep 'DiGi\.Node\.WebAPI\.Classes\.NodeEPWServerStep')  
↳ [NodeResultServerStep](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeResultServerStep 'DiGi\.Node\.WebAPI\.Classes\.NodeResultServerStep')  
↳ [NodeStoreSolarRadiationServerStep](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeStoreSolarRadiationServerStep 'DiGi\.Node\.WebAPI\.Classes\.NodeStoreSolarRadiationServerStep')  
↳ [INodeSourceServerStep](DiGi.Node.WebAPI.Interfaces.md#DiGi.Node.WebAPI.Interfaces.INodeSourceServerStep 'DiGi\.Node\.WebAPI\.Interfaces\.INodeSourceServerStep')
### Properties

<a name='DiGi.Node.WebAPI.Interfaces.INodeServerStep.PackageManifest'></a>

## INodeServerStep\.PackageManifest Property

Gets its name, which begins with `server.`, its version, its inputs and its outputs, declared as a package declares them\. An input without a kind takes everything\.

```csharp
DiGi.Node.Classes.PackageManifest PackageManifest { get; }
```

#### Property Value
[DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')

<a name='DiGi.Node.WebAPI.Interfaces.INodeServerStep.Timeout'></a>

## INodeServerStep\.Timeout Property

Gets the longest time one run may take\.

```csharp
System.TimeSpan Timeout { get; }
```

#### Property Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')
### Methods

<a name='DiGi.Node.WebAPI.Interfaces.INodeServerStep.ExecuteAsync(DiGi.Node.WebAPI.Classes.NodeServerStepContext,System.Threading.CancellationToken)'></a>

## INodeServerStep\.ExecuteAsync\(NodeServerStepContext, CancellationToken\) Method

Runs the step\. It starts on the threads that hold the processor limit of server steps, and what it awaits returns to them unless it says `ConfigureAwait(false)`; parallel work must use [System\.Threading\.Tasks\.TaskScheduler\.Current](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.taskscheduler.current 'System\.Threading\.Tasks\.TaskScheduler\.Current')\. It must never block on a task\.

```csharp
System.Threading.Tasks.Task<DiGi.Node.WebAPI.Classes.NodeServerStepResult> ExecuteAsync(DiGi.Node.WebAPI.Classes.NodeServerStepContext nodeServerStepContext, System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Interfaces.INodeServerStep.ExecuteAsync(DiGi.Node.WebAPI.Classes.NodeServerStepContext,System.Threading.CancellationToken).nodeServerStepContext'></a>

`nodeServerStepContext` [NodeServerStepContext](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServerStepContext 'DiGi\.Node\.WebAPI\.Classes\.NodeServerStepContext')

What it works on\.

<a name='DiGi.Node.WebAPI.Interfaces.INodeServerStep.ExecuteAsync(DiGi.Node.WebAPI.Classes.NodeServerStepContext,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

Says that the time is over, or that the workflow or the service was stopped\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeServerStepResult](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeServerStepResult 'DiGi\.Node\.WebAPI\.Classes\.NodeServerStepResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The outputs, or why it failed\.

<a name='DiGi.Node.WebAPI.Interfaces.INodeSourceServerStep'></a>

## INodeSourceServerStep Interface

A server step whose output a mapped step runs over, which can say beforehand how much that is \(25 §3\.2\) and can give only the few elements of a trial run \(25 §3\.3\)\.

Its [ExecuteAsync\(NodeServerStepContext, CancellationToken\)](DiGi.Node.WebAPI.Interfaces.md#DiGi.Node.WebAPI.Interfaces.INodeServerStep.ExecuteAsync(DiGi.Node.WebAPI.Classes.NodeServerStepContext,System.Threading.CancellationToken) 'DiGi\.Node\.WebAPI\.Interfaces\.INodeServerStep\.ExecuteAsync\(DiGi\.Node\.WebAPI\.Classes\.NodeServerStepContext, System\.Threading\.CancellationToken\)') gives a trial's elements only when the context says the run is a trial, the same ones every time for the same parameters.

```csharp
public interface INodeSourceServerStep : DiGi.Node.WebAPI.Interfaces.INodeServerStep
```

Derived  
↳ [NodeBuildingTilesServerStep](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeBuildingTilesServerStep 'DiGi\.Node\.WebAPI\.Classes\.NodeBuildingTilesServerStep')

Implements [INodeServerStep](DiGi.Node.WebAPI.Interfaces.md#DiGi.Node.WebAPI.Interfaces.INodeServerStep 'DiGi\.Node\.WebAPI\.Interfaces\.INodeServerStep')
### Methods

<a name='DiGi.Node.WebAPI.Interfaces.INodeSourceServerStep.CountAsync(string,System.Threading.CancellationToken)'></a>

## INodeSourceServerStep\.CountAsync\(string, CancellationToken\) Method

Counts the elements and units a run with these parameters would have, with the same selection as the run itself and without reading what makes them large\.

```csharp
System.Threading.Tasks.Task<DiGi.Node.WebAPI.Classes.NodeSourceCount?> CountAsync(string parametersJson, System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='DiGi.Node.WebAPI.Interfaces.INodeSourceServerStep.CountAsync(string,System.Threading.CancellationToken).parametersJson'></a>

`parametersJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The parameters of the step\.

<a name='DiGi.Node.WebAPI.Interfaces.INodeSourceServerStep.CountAsync(string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeSourceCount](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeSourceCount 'DiGi\.Node\.WebAPI\.Classes\.NodeSourceCount')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The count, or null when the parameters are not valid\.

<a name='DiGi.Node.WebAPI.Interfaces.INodeWebAPIObject'></a>

## INodeWebAPIObject Interface

Defines the base contract of every object of the DiGi Node web API\.

```csharp
public interface INodeWebAPIObject : DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject
```

Derived  
↳ [NodeAdminConfiguration](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeAdminConfiguration 'DiGi\.Node\.WebAPI\.Classes\.NodeAdminConfiguration')  
↳ [NodeConfiguration](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeConfiguration 'DiGi\.Node\.WebAPI\.Classes\.NodeConfiguration')  
↳ [INodeWebAPISerializableObject](DiGi.Node.WebAPI.Interfaces.md#DiGi.Node.WebAPI.Interfaces.INodeWebAPISerializableObject 'DiGi\.Node\.WebAPI\.Interfaces\.INodeWebAPISerializableObject')

Implements [DiGi\.Node\.Interfaces\.INodeObject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.inodeobject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')

<a name='DiGi.Node.WebAPI.Interfaces.INodeWebAPISerializableObject'></a>

## INodeWebAPISerializableObject Interface

Defines the contract of an object of the DiGi Node web API that can be written to and read from JSON\.

```csharp
public interface INodeWebAPISerializableObject : DiGi.Node.WebAPI.Interfaces.INodeWebAPIObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Derived  
↳ [NodeAdminConfiguration](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeAdminConfiguration 'DiGi\.Node\.WebAPI\.Classes\.NodeAdminConfiguration')  
↳ [NodeConfiguration](DiGi.Node.WebAPI.Classes.md#DiGi.Node.WebAPI.Classes.NodeConfiguration 'DiGi\.Node\.WebAPI\.Classes\.NodeConfiguration')

Implements [INodeWebAPIObject](DiGi.Node.WebAPI.Interfaces.md#DiGi.Node.WebAPI.Interfaces.INodeWebAPIObject 'DiGi\.Node\.WebAPI\.Interfaces\.INodeWebAPIObject'), [DiGi\.Node\.Interfaces\.INodeObject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.inodeobject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Node\.Interfaces\.INodeSerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.inodeserializableobject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')