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
↳ [NodeFitItem](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeFitItem 'DiGi\.Node\.Classes\.NodeFitItem')  
↳ [NodeFitResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeFitResult 'DiGi\.Node\.Classes\.NodeFitResult')  
↳ [NodeJob](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJob 'DiGi\.Node\.Classes\.NodeJob')  
↳ [NodeJobMeasures](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobMeasures 'DiGi\.Node\.Classes\.NodeJobMeasures')  
↳ [NodeSettingDefinition](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingDefinition 'DiGi\.Node\.Classes\.NodeSettingDefinition')  
↳ [NodeSettingResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingResult 'DiGi\.Node\.Classes\.NodeSettingResult')  
↳ [NodeSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSpecification 'DiGi\.Node\.Classes\.NodeSpecification')  
↳ [NodeStatusOptions](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeStatusOptions 'DiGi\.Node\.Classes\.NodeStatusOptions')  
↳ [NodeTaskResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeTaskResult 'DiGi\.Node\.Classes\.NodeTaskResult')  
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
↳ [NodeFitItem](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeFitItem 'DiGi\.Node\.Classes\.NodeFitItem')  
↳ [NodeFitResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeFitResult 'DiGi\.Node\.Classes\.NodeFitResult')  
↳ [NodeJob](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJob 'DiGi\.Node\.Classes\.NodeJob')  
↳ [NodeJobMeasures](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobMeasures 'DiGi\.Node\.Classes\.NodeJobMeasures')  
↳ [NodeSettingDefinition](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingDefinition 'DiGi\.Node\.Classes\.NodeSettingDefinition')  
↳ [NodeSettingResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingResult 'DiGi\.Node\.Classes\.NodeSettingResult')  
↳ [NodeSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSpecification 'DiGi\.Node\.Classes\.NodeSpecification')  
↳ [NodeStatusOptions](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeStatusOptions 'DiGi\.Node\.Classes\.NodeStatusOptions')  
↳ [NodeTaskResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeTaskResult 'DiGi\.Node\.Classes\.NodeTaskResult')  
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