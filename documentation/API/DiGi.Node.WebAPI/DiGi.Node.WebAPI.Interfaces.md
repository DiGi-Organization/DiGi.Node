#### [DiGi\.Node\.WebAPI](DiGi.Node.WebAPI.Overview.md 'DiGi\.Node\.WebAPI\.Overview')

## DiGi\.Node\.WebAPI\.Interfaces Namespace
### Interfaces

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