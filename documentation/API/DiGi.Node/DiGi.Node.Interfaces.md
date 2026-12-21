#### [DiGi\.Node](DiGi.Node.Overview.md 'DiGi\.Node\.Overview')

## DiGi\.Node\.Interfaces Namespace
### Interfaces

<a name='DiGi.Node.Interfaces.INodeObject'></a>

## INodeObject Interface

Defines the base contract of every DiGi Node object\.

```csharp
public interface INodeObject : DiGi.Core.Interfaces.IObject
```

Derived  
↳ [BenchmarkSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.BenchmarkSpecification 'DiGi\.Node\.Classes\.BenchmarkSpecification')  
↳ [CapabilityRoute](DiGi.Node.Classes.md#DiGi.Node.Classes.CapabilityRoute 'DiGi\.Node\.Classes\.CapabilityRoute')  
↳ [CpuSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.CpuSpecification 'DiGi\.Node\.Classes\.CpuSpecification')  
↳ [GpuSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.GpuSpecification 'DiGi\.Node\.Classes\.GpuSpecification')  
↳ [MachineRequirement](DiGi.Node.Classes.md#DiGi.Node.Classes.MachineRequirement 'DiGi\.Node\.Classes\.MachineRequirement')  
↳ [Node](DiGi.Node.Classes.md#DiGi.Node.Classes.Node 'DiGi\.Node\.Classes\.Node')  
↳ [NodeBudget](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeBudget 'DiGi\.Node\.Classes\.NodeBudget')  
↳ [NodeErrorResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeErrorResult 'DiGi\.Node\.Classes\.NodeErrorResult')  
↳ [NodeFitItem](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeFitItem 'DiGi\.Node\.Classes\.NodeFitItem')  
↳ [NodeFitResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeFitResult 'DiGi\.Node\.Classes\.NodeFitResult')  
↳ [NodeJob](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJob 'DiGi\.Node\.Classes\.NodeJob')  
↳ [NodeJobMeasures](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobMeasures 'DiGi\.Node\.Classes\.NodeJobMeasures')  
↳ [NodeRelease](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeRelease 'DiGi\.Node\.Classes\.NodeRelease')  
↳ [NodeSettingDefinition](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingDefinition 'DiGi\.Node\.Classes\.NodeSettingDefinition')  
↳ [NodeSettingResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingResult 'DiGi\.Node\.Classes\.NodeSettingResult')  
↳ [NodeSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSpecification 'DiGi\.Node\.Classes\.NodeSpecification')  
↳ [NodeStatusOptions](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeStatusOptions 'DiGi\.Node\.Classes\.NodeStatusOptions')  
↳ [NodeTaskResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeTaskResult 'DiGi\.Node\.Classes\.NodeTaskResult')  
↳ [NodeUser](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeUser 'DiGi\.Node\.Classes\.NodeUser')  
↳ [PackageEntryPoint](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageEntryPoint 'DiGi\.Node\.Classes\.PackageEntryPoint')  
↳ [PackageExecution](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageExecution 'DiGi\.Node\.Classes\.PackageExecution')  
↳ [PackageFile](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageFile 'DiGi\.Node\.Classes\.PackageFile')  
↳ [PackageKey](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageKey 'DiGi\.Node\.Classes\.PackageKey')  
↳ [PackageKeyList](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageKeyList 'DiGi\.Node\.Classes\.PackageKeyList')  
↳ [PackageLimits](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageLimits 'DiGi\.Node\.Classes\.PackageLimits')  
↳ [PackageManifest](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageManifest 'DiGi\.Node\.Classes\.PackageManifest')  
↳ [PackageRequirements](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageRequirements 'DiGi\.Node\.Classes\.PackageRequirements')  
↳ [PackageResources](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageResources 'DiGi\.Node\.Classes\.PackageResources')  
↳ [PackageSignature](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageSignature 'DiGi\.Node\.Classes\.PackageSignature')  
↳ [PackageVerificationResult](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageVerificationResult 'DiGi\.Node\.Classes\.PackageVerificationResult')  
↳ [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject')

Implements [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')

<a name='DiGi.Node.Interfaces.INodeSerializableObject'></a>

## INodeSerializableObject Interface

Defines the contract of a DiGi Node object that can be written to and read from JSON\.

```csharp
public interface INodeSerializableObject : DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Derived  
↳ [BenchmarkSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.BenchmarkSpecification 'DiGi\.Node\.Classes\.BenchmarkSpecification')  
↳ [CapabilityRoute](DiGi.Node.Classes.md#DiGi.Node.Classes.CapabilityRoute 'DiGi\.Node\.Classes\.CapabilityRoute')  
↳ [CpuSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.CpuSpecification 'DiGi\.Node\.Classes\.CpuSpecification')  
↳ [GpuSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.GpuSpecification 'DiGi\.Node\.Classes\.GpuSpecification')  
↳ [MachineRequirement](DiGi.Node.Classes.md#DiGi.Node.Classes.MachineRequirement 'DiGi\.Node\.Classes\.MachineRequirement')  
↳ [Node](DiGi.Node.Classes.md#DiGi.Node.Classes.Node 'DiGi\.Node\.Classes\.Node')  
↳ [NodeBudget](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeBudget 'DiGi\.Node\.Classes\.NodeBudget')  
↳ [NodeErrorResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeErrorResult 'DiGi\.Node\.Classes\.NodeErrorResult')  
↳ [NodeFitItem](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeFitItem 'DiGi\.Node\.Classes\.NodeFitItem')  
↳ [NodeFitResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeFitResult 'DiGi\.Node\.Classes\.NodeFitResult')  
↳ [NodeJob](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJob 'DiGi\.Node\.Classes\.NodeJob')  
↳ [NodeJobMeasures](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobMeasures 'DiGi\.Node\.Classes\.NodeJobMeasures')  
↳ [NodeRelease](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeRelease 'DiGi\.Node\.Classes\.NodeRelease')  
↳ [NodeSettingDefinition](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingDefinition 'DiGi\.Node\.Classes\.NodeSettingDefinition')  
↳ [NodeSettingResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingResult 'DiGi\.Node\.Classes\.NodeSettingResult')  
↳ [NodeSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSpecification 'DiGi\.Node\.Classes\.NodeSpecification')  
↳ [NodeStatusOptions](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeStatusOptions 'DiGi\.Node\.Classes\.NodeStatusOptions')  
↳ [NodeTaskResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeTaskResult 'DiGi\.Node\.Classes\.NodeTaskResult')  
↳ [NodeUser](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeUser 'DiGi\.Node\.Classes\.NodeUser')  
↳ [PackageEntryPoint](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageEntryPoint 'DiGi\.Node\.Classes\.PackageEntryPoint')  
↳ [PackageExecution](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageExecution 'DiGi\.Node\.Classes\.PackageExecution')  
↳ [PackageFile](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageFile 'DiGi\.Node\.Classes\.PackageFile')  
↳ [PackageKey](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageKey 'DiGi\.Node\.Classes\.PackageKey')  
↳ [PackageKeyList](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageKeyList 'DiGi\.Node\.Classes\.PackageKeyList')  
↳ [PackageLimits](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageLimits 'DiGi\.Node\.Classes\.PackageLimits')  
↳ [PackageManifest](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageManifest 'DiGi\.Node\.Classes\.PackageManifest')  
↳ [PackageRequirements](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageRequirements 'DiGi\.Node\.Classes\.PackageRequirements')  
↳ [PackageResources](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageResources 'DiGi\.Node\.Classes\.PackageResources')  
↳ [PackageSignature](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageSignature 'DiGi\.Node\.Classes\.PackageSignature')  
↳ [PackageVerificationResult](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageVerificationResult 'DiGi\.Node\.Classes\.PackageVerificationResult')

Implements [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')

<a name='DiGi.Node.Interfaces.IUserDirectory'></a>

## IUserDirectory Interface

The only way DiGi\.Node reads accounts\. It is implemented outside DiGi\.Node, over the user database, so DiGi\.Node never holds the connection to it\.

```csharp
public interface IUserDirectory
```
### Methods

<a name='DiGi.Node.Interfaces.IUserDirectory.ExistingUserIdsAsync(System.Collections.Generic.IEnumerable_int_,int,System.Threading.CancellationToken)'></a>

## IUserDirectory\.ExistingUserIdsAsync\(IEnumerable\<int\>, int, CancellationToken\) Method

Gets those of the identifiers that belong to an existing account\. This is the only answer from which an account is taken to be gone\.

```csharp
System.Threading.Tasks.Task<System.Collections.Generic.List<int>?> ExistingUserIdsAsync(System.Collections.Generic.IEnumerable<int>? userIds, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.Interfaces.IUserDirectory.ExistingUserIdsAsync(System.Collections.Generic.IEnumerable_int_,int,System.Threading.CancellationToken).userIds'></a>

`userIds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The identifiers\.

<a name='DiGi.Node.Interfaces.IUserDirectory.ExistingUserIdsAsync(System.Collections.Generic.IEnumerable_int_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a database command in seconds\.

<a name='DiGi.Node.Interfaces.IUserDirectory.ExistingUserIdsAsync(System.Collections.Generic.IEnumerable_int_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The existing identifiers, empty when none exists; null when they could not be read, which says nothing about any account\.

<a name='DiGi.Node.Interfaces.IUserDirectory.IsSharedDataWriterAsync(int,int,System.Threading.CancellationToken)'></a>

## IUserDirectory\.IsSharedDataWriterAsync\(int, int, CancellationToken\) Method

Gets the answer whether an account may write shared data\.

```csharp
System.Threading.Tasks.Task<bool> IsSharedDataWriterAsync(int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.Interfaces.IUserDirectory.IsSharedDataWriterAsync(int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the account\.

<a name='DiGi.Node.Interfaces.IUserDirectory.IsSharedDataWriterAsync(int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a database command in seconds\.

<a name='DiGi.Node.Interfaces.IUserDirectory.IsSharedDataWriterAsync(int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the account may; false when it may not, does not exist or could not be read\.

<a name='DiGi.Node.Interfaces.IUserDirectory.TryGetUserAsync(int,int,System.Threading.CancellationToken)'></a>

## IUserDirectory\.TryGetUserAsync\(int, int, CancellationToken\) Method

Gets the account with an identifier\.

```csharp
System.Threading.Tasks.Task<DiGi.Node.Classes.NodeUser?> TryGetUserAsync(int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.Interfaces.IUserDirectory.TryGetUserAsync(int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the account\.

<a name='DiGi.Node.Interfaces.IUserDirectory.TryGetUserAsync(int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a database command in seconds\.

<a name='DiGi.Node.Interfaces.IUserDirectory.TryGetUserAsync(int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeUser](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeUser 'DiGi\.Node\.Classes\.NodeUser')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The account, or null when there is no such account or it could not be read\.

<a name='DiGi.Node.Interfaces.IUserDirectory.TryGetUserAsync(string,int,System.Threading.CancellationToken)'></a>

## IUserDirectory\.TryGetUserAsync\(string, int, CancellationToken\) Method

Gets the account with an email\.

```csharp
System.Threading.Tasks.Task<DiGi.Node.Classes.NodeUser?> TryGetUserAsync(string? email, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.Interfaces.IUserDirectory.TryGetUserAsync(string,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email\.

<a name='DiGi.Node.Interfaces.IUserDirectory.TryGetUserAsync(string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a database command in seconds\.

<a name='DiGi.Node.Interfaces.IUserDirectory.TryGetUserAsync(string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeUser](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeUser 'DiGi\.Node\.Classes\.NodeUser')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The account, or null when there is no such account or it could not be read\.