#### [DiGi\.Node](DiGi.Node.Overview.md 'DiGi\.Node\.Overview')

## DiGi\.Node\.Classes Namespace
### Classes

<a name='DiGi.Node.Classes.BenchmarkSpecification'></a>

## BenchmarkSpecification Class

The result of the benchmark package on a machine\. Only scores of the same version are comparable\.

```csharp
public class BenchmarkSpecification : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → BenchmarkSpecification

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.BenchmarkSpecification.BenchmarkSpecification(DiGi.Node.Classes.BenchmarkSpecification)'></a>

## BenchmarkSpecification\(BenchmarkSpecification\) Constructor

Initializes a new instance of the [BenchmarkSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.BenchmarkSpecification 'DiGi\.Node\.Classes\.BenchmarkSpecification') class as a copy of another instance\.

```csharp
public BenchmarkSpecification(DiGi.Node.Classes.BenchmarkSpecification? benchmarkSpecification);
```
#### Parameters

<a name='DiGi.Node.Classes.BenchmarkSpecification.BenchmarkSpecification(DiGi.Node.Classes.BenchmarkSpecification).benchmarkSpecification'></a>

`benchmarkSpecification` [BenchmarkSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.BenchmarkSpecification 'DiGi\.Node\.Classes\.BenchmarkSpecification')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.BenchmarkSpecification.BenchmarkSpecification(System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_System.DateTimeOffset_)'></a>

## BenchmarkSpecification\(Nullable\<int\>, Nullable\<int\>, Nullable\<int\>, Nullable\<int\>, Nullable\<DateTimeOffset\>\) Constructor

Initializes a new instance of the [BenchmarkSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.BenchmarkSpecification 'DiGi\.Node\.Classes\.BenchmarkSpecification') class\.

```csharp
public BenchmarkSpecification(System.Nullable<int> singleThread, System.Nullable<int> multiThread, System.Nullable<int> threads, System.Nullable<int> version, System.Nullable<System.DateTimeOffset> measuredAt);
```
#### Parameters

<a name='DiGi.Node.Classes.BenchmarkSpecification.BenchmarkSpecification(System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_System.DateTimeOffset_).singleThread'></a>

`singleThread` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The score on one thread\.

<a name='DiGi.Node.Classes.BenchmarkSpecification.BenchmarkSpecification(System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_System.DateTimeOffset_).multiThread'></a>

`multiThread` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The score on as many threads as jobs may use\.

<a name='DiGi.Node.Classes.BenchmarkSpecification.BenchmarkSpecification(System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_System.DateTimeOffset_).threads'></a>

`threads` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The number of threads the multi\-thread score was measured on\.

<a name='DiGi.Node.Classes.BenchmarkSpecification.BenchmarkSpecification(System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_System.DateTimeOffset_).version'></a>

`version` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The version of the scale\.

<a name='DiGi.Node.Classes.BenchmarkSpecification.BenchmarkSpecification(System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_System.DateTimeOffset_).measuredAt'></a>

`measuredAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The time of the measurement\.

<a name='DiGi.Node.Classes.BenchmarkSpecification.BenchmarkSpecification(System.Text.Json.Nodes.JsonObject)'></a>

## BenchmarkSpecification\(JsonObject\) Constructor

Initializes a new instance of the [BenchmarkSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.BenchmarkSpecification 'DiGi\.Node\.Classes\.BenchmarkSpecification') class from its JSON representation\.

```csharp
public BenchmarkSpecification(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.BenchmarkSpecification.BenchmarkSpecification(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.BenchmarkSpecification.MeasuredAt'></a>

## BenchmarkSpecification\.MeasuredAt Property

Gets the time of the measurement\.

```csharp
public System.Nullable<System.DateTimeOffset> MeasuredAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.BenchmarkSpecification.MultiThread'></a>

## BenchmarkSpecification\.MultiThread Property

Gets the score on as many threads as jobs may use\.

```csharp
public System.Nullable<int> MultiThread { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.BenchmarkSpecification.SingleThread'></a>

## BenchmarkSpecification\.SingleThread Property

Gets the score on one thread\.

```csharp
public System.Nullable<int> SingleThread { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.BenchmarkSpecification.Threads'></a>

## BenchmarkSpecification\.Threads Property

Gets the number of threads the multi\-thread score was measured on\.

```csharp
public System.Nullable<int> Threads { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.BenchmarkSpecification.Version'></a>

## BenchmarkSpecification\.Version Property

Gets the version of the scale\.

```csharp
public System.Nullable<int> Version { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.CapabilityRoute'></a>

## CapabilityRoute Class

One API route a capability opens for a job\.

```csharp
public class CapabilityRoute : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → CapabilityRoute

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.CapabilityRoute.CapabilityRoute(DiGi.Node.Classes.CapabilityRoute)'></a>

## CapabilityRoute\(CapabilityRoute\) Constructor

Initializes a new instance of the [CapabilityRoute](DiGi.Node.Classes.md#DiGi.Node.Classes.CapabilityRoute 'DiGi\.Node\.Classes\.CapabilityRoute') class as a copy of another instance\.

```csharp
public CapabilityRoute(DiGi.Node.Classes.CapabilityRoute? capabilityRoute);
```
#### Parameters

<a name='DiGi.Node.Classes.CapabilityRoute.CapabilityRoute(DiGi.Node.Classes.CapabilityRoute).capabilityRoute'></a>

`capabilityRoute` [CapabilityRoute](DiGi.Node.Classes.md#DiGi.Node.Classes.CapabilityRoute 'DiGi\.Node\.Classes\.CapabilityRoute')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.CapabilityRoute.CapabilityRoute(string,string,string,System.Collections.Generic.IEnumerable_string_,bool)'></a>

## CapabilityRoute\(string, string, string, IEnumerable\<string\>, bool\) Constructor

Initializes a new instance of the [CapabilityRoute](DiGi.Node.Classes.md#DiGi.Node.Classes.CapabilityRoute 'DiGi\.Node\.Classes\.CapabilityRoute') class\.

```csharp
public CapabilityRoute(string? capability, string? httpMethod, string? routeTemplate, System.Collections.Generic.IEnumerable<string>? queryNames, bool isIdempotentWrite);
```
#### Parameters

<a name='DiGi.Node.Classes.CapabilityRoute.CapabilityRoute(string,string,string,System.Collections.Generic.IEnumerable_string_,bool).capability'></a>

`capability` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The capability\.

<a name='DiGi.Node.Classes.CapabilityRoute.CapabilityRoute(string,string,string,System.Collections.Generic.IEnumerable_string_,bool).httpMethod'></a>

`httpMethod` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The HTTP method\.

<a name='DiGi.Node.Classes.CapabilityRoute.CapabilityRoute(string,string,string,System.Collections.Generic.IEnumerable_string_,bool).routeTemplate'></a>

`routeTemplate` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The route template, relative and in lower case; routes are compared without regard to case\.

<a name='DiGi.Node.Classes.CapabilityRoute.CapabilityRoute(string,string,string,System.Collections.Generic.IEnumerable_string_,bool).queryNames'></a>

`queryNames` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The names of the allowed query parameters\.

<a name='DiGi.Node.Classes.CapabilityRoute.CapabilityRoute(string,string,string,System.Collections.Generic.IEnumerable_string_,bool).isIdempotentWrite'></a>

`isIdempotentWrite` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The answer whether the route writes and a repeat is harmless; false for every reading route\.

<a name='DiGi.Node.Classes.CapabilityRoute.CapabilityRoute(System.Text.Json.Nodes.JsonObject)'></a>

## CapabilityRoute\(JsonObject\) Constructor

Initializes a new instance of the [CapabilityRoute](DiGi.Node.Classes.md#DiGi.Node.Classes.CapabilityRoute 'DiGi\.Node\.Classes\.CapabilityRoute') class from its JSON representation\.

```csharp
public CapabilityRoute(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.CapabilityRoute.CapabilityRoute(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.CapabilityRoute.Capability'></a>

## CapabilityRoute\.Capability Property

Gets the capability\.

```csharp
public string? Capability { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.CapabilityRoute.HttpMethod'></a>

## CapabilityRoute\.HttpMethod Property

Gets the HTTP method\.

```csharp
public string? HttpMethod { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.CapabilityRoute.IsIdempotentWrite'></a>

## CapabilityRoute\.IsIdempotentWrite Property

Gets the answer whether the route writes and a repeat is harmless; false for every reading route\.

```csharp
public bool IsIdempotentWrite { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.Classes.CapabilityRoute.QueryNames'></a>

## CapabilityRoute\.QueryNames Property

Gets the names of the allowed query parameters\.

```csharp
public System.Collections.Generic.List<string>? QueryNames { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.Classes.CapabilityRoute.RouteTemplate'></a>

## CapabilityRoute\.RouteTemplate Property

Gets the route template, relative and in lower case; routes are compared without regard to case\.

```csharp
public string? RouteTemplate { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.CpuSpecification'></a>

## CpuSpecification Class

The processor of a machine\. A value the tray could not read is null, never 0\.

```csharp
public class CpuSpecification : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → CpuSpecification

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.CpuSpecification.CpuSpecification(DiGi.Node.Classes.CpuSpecification)'></a>

## CpuSpecification\(CpuSpecification\) Constructor

Initializes a new instance of the [CpuSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.CpuSpecification 'DiGi\.Node\.Classes\.CpuSpecification') class as a copy of another instance\.

```csharp
public CpuSpecification(DiGi.Node.Classes.CpuSpecification? cpuSpecification);
```
#### Parameters

<a name='DiGi.Node.Classes.CpuSpecification.CpuSpecification(DiGi.Node.Classes.CpuSpecification).cpuSpecification'></a>

`cpuSpecification` [CpuSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.CpuSpecification 'DiGi\.Node\.Classes\.CpuSpecification')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.CpuSpecification.CpuSpecification(string,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_)'></a>

## CpuSpecification\(string, Nullable\<int\>, Nullable\<int\>, Nullable\<int\>\) Constructor

Initializes a new instance of the [CpuSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.CpuSpecification 'DiGi\.Node\.Classes\.CpuSpecification') class\.

```csharp
public CpuSpecification(string? model, System.Nullable<int> physicalCores, System.Nullable<int> logicalProcessors, System.Nullable<int> baseClockMHz);
```
#### Parameters

<a name='DiGi.Node.Classes.CpuSpecification.CpuSpecification(string,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_).model'></a>

`model` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the processor\.

<a name='DiGi.Node.Classes.CpuSpecification.CpuSpecification(string,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_).physicalCores'></a>

`physicalCores` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The number of physical cores\.

<a name='DiGi.Node.Classes.CpuSpecification.CpuSpecification(string,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_).logicalProcessors'></a>

`logicalProcessors` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The number of logical processors\.

<a name='DiGi.Node.Classes.CpuSpecification.CpuSpecification(string,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_).baseClockMHz'></a>

`baseClockMHz` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The base clock in MHz\.

<a name='DiGi.Node.Classes.CpuSpecification.CpuSpecification(System.Text.Json.Nodes.JsonObject)'></a>

## CpuSpecification\(JsonObject\) Constructor

Initializes a new instance of the [CpuSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.CpuSpecification 'DiGi\.Node\.Classes\.CpuSpecification') class from its JSON representation\.

```csharp
public CpuSpecification(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.CpuSpecification.CpuSpecification(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.CpuSpecification.BaseClockMHz'></a>

## CpuSpecification\.BaseClockMHz Property

Gets the base clock in MHz\.

```csharp
public System.Nullable<int> BaseClockMHz { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.CpuSpecification.LogicalProcessors'></a>

## CpuSpecification\.LogicalProcessors Property

Gets the number of logical processors\.

```csharp
public System.Nullable<int> LogicalProcessors { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.CpuSpecification.Model'></a>

## CpuSpecification\.Model Property

Gets the name of the processor\.

```csharp
public string? Model { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.CpuSpecification.PhysicalCores'></a>

## CpuSpecification\.PhysicalCores Property

Gets the number of physical cores\.

```csharp
public System.Nullable<int> PhysicalCores { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.GpuSpecification'></a>

## GpuSpecification Class

One graphics adapter of a machine\. A value the tray could not read is null and never passes a requirement\.

```csharp
public class GpuSpecification : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → GpuSpecification

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.GpuSpecification.GpuSpecification(DiGi.Node.Classes.GpuSpecification)'></a>

## GpuSpecification\(GpuSpecification\) Constructor

Initializes a new instance of the [GpuSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.GpuSpecification 'DiGi\.Node\.Classes\.GpuSpecification') class as a copy of another instance\.

```csharp
public GpuSpecification(DiGi.Node.Classes.GpuSpecification? gpuSpecification);
```
#### Parameters

<a name='DiGi.Node.Classes.GpuSpecification.GpuSpecification(DiGi.Node.Classes.GpuSpecification).gpuSpecification'></a>

`gpuSpecification` [GpuSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.GpuSpecification 'DiGi\.Node\.Classes\.GpuSpecification')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.GpuSpecification.GpuSpecification(string,string,System.Nullable_int_,System.Nullable_bool_)'></a>

## GpuSpecification\(string, string, Nullable\<int\>, Nullable\<bool\>\) Constructor

Initializes a new instance of the [GpuSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.GpuSpecification 'DiGi\.Node\.Classes\.GpuSpecification') class\.

```csharp
public GpuSpecification(string? name, string? vendor, System.Nullable<int> dedicatedMemoryMiB, System.Nullable<bool> direct3D12);
```
#### Parameters

<a name='DiGi.Node.Classes.GpuSpecification.GpuSpecification(string,string,System.Nullable_int_,System.Nullable_bool_).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the adapter\.

<a name='DiGi.Node.Classes.GpuSpecification.GpuSpecification(string,string,System.Nullable_int_,System.Nullable_bool_).vendor'></a>

`vendor` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The vendor of the adapter\.

<a name='DiGi.Node.Classes.GpuSpecification.GpuSpecification(string,string,System.Nullable_int_,System.Nullable_bool_).dedicatedMemoryMiB'></a>

`dedicatedMemoryMiB` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The dedicated memory in MiB\.

<a name='DiGi.Node.Classes.GpuSpecification.GpuSpecification(string,string,System.Nullable_int_,System.Nullable_bool_).direct3D12'></a>

`direct3D12` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The answer whether a Direct3D 12 device can be created on the adapter\.

<a name='DiGi.Node.Classes.GpuSpecification.GpuSpecification(System.Text.Json.Nodes.JsonObject)'></a>

## GpuSpecification\(JsonObject\) Constructor

Initializes a new instance of the [GpuSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.GpuSpecification 'DiGi\.Node\.Classes\.GpuSpecification') class from its JSON representation\.

```csharp
public GpuSpecification(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.GpuSpecification.GpuSpecification(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.GpuSpecification.DedicatedMemoryMiB'></a>

## GpuSpecification\.DedicatedMemoryMiB Property

Gets the dedicated memory in MiB\.

```csharp
public System.Nullable<int> DedicatedMemoryMiB { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.GpuSpecification.Direct3D12'></a>

## GpuSpecification\.Direct3D12 Property

Gets the answer whether a Direct3D 12 device can be created on the adapter\.

```csharp
public System.Nullable<bool> Direct3D12 { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.GpuSpecification.Name'></a>

## GpuSpecification\.Name Property

Gets the name of the adapter\.

```csharp
public string? Name { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.GpuSpecification.Vendor'></a>

## GpuSpecification\.Vendor Property

Gets the vendor of the adapter\.

```csharp
public string? Vendor { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.MachineRequirement'></a>

## MachineRequirement Class

One set of values a machine is compared with\. A null value is not compared\.

```csharp
public class MachineRequirement : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → MachineRequirement

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.MachineRequirement.MachineRequirement(DiGi.Node.Classes.MachineRequirement)'></a>

## MachineRequirement\(MachineRequirement\) Constructor

Initializes a new instance of the [MachineRequirement](DiGi.Node.Classes.md#DiGi.Node.Classes.MachineRequirement 'DiGi\.Node\.Classes\.MachineRequirement') class as a copy of another instance\.

```csharp
public MachineRequirement(DiGi.Node.Classes.MachineRequirement? machineRequirement);
```
#### Parameters

<a name='DiGi.Node.Classes.MachineRequirement.MachineRequirement(DiGi.Node.Classes.MachineRequirement).machineRequirement'></a>

`machineRequirement` [MachineRequirement](DiGi.Node.Classes.md#DiGi.Node.Classes.MachineRequirement 'DiGi\.Node\.Classes\.MachineRequirement')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.MachineRequirement.MachineRequirement(System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_)'></a>

## MachineRequirement\(Nullable\<int\>, Nullable\<int\>, Nullable\<int\>, Nullable\<bool\>, Nullable\<int\>, Nullable\<int\>, Nullable\<int\>, Nullable\<bool\>\) Constructor

Initializes a new instance of the [MachineRequirement](DiGi.Node.Classes.md#DiGi.Node.Classes.MachineRequirement 'DiGi\.Node\.Classes\.MachineRequirement') class\.

```csharp
public MachineRequirement(System.Nullable<int> logicalProcessors, System.Nullable<int> memoryMiB, System.Nullable<int> freeDiskGiB, System.Nullable<bool> gpu, System.Nullable<int> gpuMemoryMiB, System.Nullable<int> benchmarkMultiThread, System.Nullable<int> downKbps, System.Nullable<bool> allowOnBattery);
```
#### Parameters

<a name='DiGi.Node.Classes.MachineRequirement.MachineRequirement(System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_).logicalProcessors'></a>

`logicalProcessors` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The number of logical processors jobs may use\.

<a name='DiGi.Node.Classes.MachineRequirement.MachineRequirement(System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_).memoryMiB'></a>

`memoryMiB` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The physical memory in MiB\.

<a name='DiGi.Node.Classes.MachineRequirement.MachineRequirement(System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_).freeDiskGiB'></a>

`freeDiskGiB` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The free disk space in GiB\.

<a name='DiGi.Node.Classes.MachineRequirement.MachineRequirement(System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_).gpu'></a>

`gpu` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The need for a GPU with Direct3D 12\.

<a name='DiGi.Node.Classes.MachineRequirement.MachineRequirement(System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_).gpuMemoryMiB'></a>

`gpuMemoryMiB` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The dedicated GPU memory in MiB; it implies a GPU\.

<a name='DiGi.Node.Classes.MachineRequirement.MachineRequirement(System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_).benchmarkMultiThread'></a>

`benchmarkMultiThread` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The multi\-thread benchmark score\.

<a name='DiGi.Node.Classes.MachineRequirement.MachineRequirement(System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_).downKbps'></a>

`downKbps` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The download speed in kbit/s; only a recommendation, ignored in a minimum\.

<a name='DiGi.Node.Classes.MachineRequirement.MachineRequirement(System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_).allowOnBattery'></a>

`allowOnBattery` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The permission to run on battery; counts only in a minimum, and null means true\.

<a name='DiGi.Node.Classes.MachineRequirement.MachineRequirement(System.Text.Json.Nodes.JsonObject)'></a>

## MachineRequirement\(JsonObject\) Constructor

Initializes a new instance of the [MachineRequirement](DiGi.Node.Classes.md#DiGi.Node.Classes.MachineRequirement 'DiGi\.Node\.Classes\.MachineRequirement') class from its JSON representation\.

```csharp
public MachineRequirement(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.MachineRequirement.MachineRequirement(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.MachineRequirement.AllowOnBattery'></a>

## MachineRequirement\.AllowOnBattery Property

Gets the permission to run on battery; counts only in a minimum, and null means true\.

```csharp
public System.Nullable<bool> AllowOnBattery { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.MachineRequirement.BenchmarkMultiThread'></a>

## MachineRequirement\.BenchmarkMultiThread Property

Gets the multi\-thread benchmark score\.

```csharp
public System.Nullable<int> BenchmarkMultiThread { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.MachineRequirement.DownKbps'></a>

## MachineRequirement\.DownKbps Property

Gets the download speed in kbit/s; only a recommendation, ignored in a minimum\.

```csharp
public System.Nullable<int> DownKbps { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.MachineRequirement.FreeDiskGiB'></a>

## MachineRequirement\.FreeDiskGiB Property

Gets the free disk space in GiB\.

```csharp
public System.Nullable<int> FreeDiskGiB { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.MachineRequirement.Gpu'></a>

## MachineRequirement\.Gpu Property

Gets the need for a GPU with Direct3D 12\.

```csharp
public System.Nullable<bool> Gpu { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.MachineRequirement.GpuMemoryMiB'></a>

## MachineRequirement\.GpuMemoryMiB Property

Gets the dedicated GPU memory in MiB; it implies a GPU\.

```csharp
public System.Nullable<int> GpuMemoryMiB { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.MachineRequirement.LogicalProcessors'></a>

## MachineRequirement\.LogicalProcessors Property

Gets the number of logical processors jobs may use\.

```csharp
public System.Nullable<int> LogicalProcessors { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.MachineRequirement.MemoryMiB'></a>

## MachineRequirement\.MemoryMiB Property

Gets the physical memory in MiB\.

```csharp
public System.Nullable<int> MemoryMiB { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.Node'></a>

## Node Class

A machine paired with an account, with the values of its last heartbeat\. It carries no key and no token\. Its status is derived by [NodeStatus\(this Node, IEnumerable&lt;NodeJob&gt;, NodeStatusOptions, bool, DateTimeOffset\)](DiGi.Node.md#DiGi.Node.Query.NodeStatus(thisDiGi.Node.Classes.Node,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeJob_,DiGi.Node.Classes.NodeStatusOptions,bool,System.DateTimeOffset) 'DiGi\.Node\.Query\.NodeStatus\(this DiGi\.Node\.Classes\.Node, System\.Collections\.Generic\.IEnumerable\<DiGi\.Node\.Classes\.NodeJob\>, DiGi\.Node\.Classes\.NodeStatusOptions, bool, System\.DateTimeOffset\)') and not part of it\.

```csharp
public class Node : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → Node

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.Node.Node(DiGi.Node.Classes.Node)'></a>

## Node\(Node\) Constructor

Initializes a new instance of the [Node](DiGi.Node.Classes.md#DiGi.Node.Classes.Node 'DiGi\.Node\.Classes\.Node') class as a copy of another instance\.

```csharp
public Node(DiGi.Node.Classes.Node? node);
```
#### Parameters

<a name='DiGi.Node.Classes.Node.Node(DiGi.Node.Classes.Node).node'></a>

`node` [Node](DiGi.Node.Classes.md#DiGi.Node.Classes.Node 'DiGi\.Node\.Classes\.Node')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.Node.Node(System.Guid,int,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,string,string,string,string,System.Nullable_int_,DiGi.Node.Classes.NodeSpecification,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_bool_,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,bool,bool,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_)'></a>

## Node\(Guid, int, string, NodeKeyKind, Nullable\<DateTimeOffset\>, string, string, string, string, Nullable\<int\>, NodeSpecification, Nullable\<DateTimeOffset\>, NodeBudget, Nullable\<int\>, Nullable\<bool\>, Nullable\<bool\>, Nullable\<int\>, Nullable\<int\>, Nullable\<int\>, Nullable\<int\>, Nullable\<bool\>, NodeState, NodeBusyReason, bool, bool, Nullable\<DateTimeOffset\>, Nullable\<DateTimeOffset\>, Nullable\<DateTimeOffset\>, Nullable\<DateTimeOffset\>\) Constructor

Initializes a new instance of the [Node](DiGi.Node.Classes.md#DiGi.Node.Classes.Node 'DiGi\.Node\.Classes\.Node') class\.

```csharp
public Node(System.Guid id, int userId, string? email, DiGi.Node.Enums.NodeKeyKind keyKind, System.Nullable<System.DateTimeOffset> keyCreatedAt, string? machineName, string? displayName, string? appVersion, string? workerVersion, System.Nullable<int> runtimeApi, DiGi.Node.Classes.NodeSpecification? nodeSpecification, System.Nullable<System.DateTimeOffset> specificationAt, DiGi.Node.Classes.NodeBudget? nodeBudget, System.Nullable<int> maxCpuPercent, System.Nullable<bool> onBattery, System.Nullable<bool> runOnBattery, System.Nullable<int> cpuPercent, System.Nullable<int> availableMemoryMiB, System.Nullable<int> downKbps, System.Nullable<int> rttMs, System.Nullable<bool> sandboxOk, DiGi.Node.Enums.NodeState nodeState, DiGi.Node.Enums.NodeBusyReason nodeBusyReason, bool acceptSharedJobs, bool ownerJobsFirst, System.Nullable<System.DateTimeOffset> lastSeenAt, System.Nullable<System.DateTimeOffset> disputedAt, System.Nullable<System.DateTimeOffset> createdAt, System.Nullable<System.DateTimeOffset> revokedAt);
```
#### Parameters

<a name='DiGi.Node.Classes.Node.Node(System.Guid,int,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,string,string,string,string,System.Nullable_int_,DiGi.Node.Classes.NodeSpecification,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_bool_,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,bool,bool,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the machine\.

<a name='DiGi.Node.Classes.Node.Node(System.Guid,int,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,string,string,string,string,System.Nullable_int_,DiGi.Node.Classes.NodeSpecification,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_bool_,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,bool,bool,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The id of the account that paired the machine\.

<a name='DiGi.Node.Classes.Node.Node(System.Guid,int,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,string,string,string,string,System.Nullable_int_,DiGi.Node.Classes.NodeSpecification,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_bool_,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,bool,bool,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The display copy of the e\-mail address of that account\.

<a name='DiGi.Node.Classes.Node.Node(System.Guid,int,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,string,string,string,string,System.Nullable_int_,DiGi.Node.Classes.NodeSpecification,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_bool_,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,bool,bool,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_).keyKind'></a>

`keyKind` [NodeKeyKind](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeKeyKind 'DiGi\.Node\.Enums\.NodeKeyKind')

The place the machine keeps its key, as reported\.

<a name='DiGi.Node.Classes.Node.Node(System.Guid,int,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,string,string,string,string,System.Nullable_int_,DiGi.Node.Classes.NodeSpecification,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_bool_,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,bool,bool,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_).keyCreatedAt'></a>

`keyCreatedAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The time the current key was created\.

<a name='DiGi.Node.Classes.Node.Node(System.Guid,int,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,string,string,string,string,System.Nullable_int_,DiGi.Node.Classes.NodeSpecification,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_bool_,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,bool,bool,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_).machineName'></a>

`machineName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the machine as Windows reports it\.

<a name='DiGi.Node.Classes.Node.Node(System.Guid,int,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,string,string,string,string,System.Nullable_int_,DiGi.Node.Classes.NodeSpecification,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_bool_,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,bool,bool,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_).displayName'></a>

`displayName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name the user gave the machine, or null to use the machine name\.

<a name='DiGi.Node.Classes.Node.Node(System.Guid,int,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,string,string,string,string,System.Nullable_int_,DiGi.Node.Classes.NodeSpecification,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_bool_,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,bool,bool,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_).appVersion'></a>

`appVersion` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version of the tray application\.

<a name='DiGi.Node.Classes.Node.Node(System.Guid,int,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,string,string,string,string,System.Nullable_int_,DiGi.Node.Classes.NodeSpecification,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_bool_,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,bool,bool,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_).workerVersion'></a>

`workerVersion` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version of the worker\.

<a name='DiGi.Node.Classes.Node.Node(System.Guid,int,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,string,string,string,string,System.Nullable_int_,DiGi.Node.Classes.NodeSpecification,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_bool_,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,bool,bool,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_).runtimeApi'></a>

`runtimeApi` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The highest runtime API version the worker supports\.

<a name='DiGi.Node.Classes.Node.Node(System.Guid,int,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,string,string,string,string,System.Nullable_int_,DiGi.Node.Classes.NodeSpecification,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_bool_,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,bool,bool,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_).nodeSpecification'></a>

`nodeSpecification` [NodeSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSpecification 'DiGi\.Node\.Classes\.NodeSpecification')

The machine specification\.

<a name='DiGi.Node.Classes.Node.Node(System.Guid,int,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,string,string,string,string,System.Nullable_int_,DiGi.Node.Classes.NodeSpecification,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_bool_,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,bool,bool,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_).specificationAt'></a>

`specificationAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The time the specification was reported\.

<a name='DiGi.Node.Classes.Node.Node(System.Guid,int,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,string,string,string,string,System.Nullable_int_,DiGi.Node.Classes.NodeSpecification,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_bool_,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,bool,bool,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_).nodeBudget'></a>

`nodeBudget` [NodeBudget](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeBudget 'DiGi\.Node\.Classes\.NodeBudget')

The machine budget\.

<a name='DiGi.Node.Classes.Node.Node(System.Guid,int,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,string,string,string,string,System.Nullable_int_,DiGi.Node.Classes.NodeSpecification,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_bool_,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,bool,bool,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_).maxCpuPercent'></a>

`maxCpuPercent` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The processor share for all jobs in percent\.

<a name='DiGi.Node.Classes.Node.Node(System.Guid,int,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,string,string,string,string,System.Nullable_int_,DiGi.Node.Classes.NodeSpecification,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_bool_,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,bool,bool,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_).onBattery'></a>

`onBattery` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The live answer whether the machine is on battery\.

<a name='DiGi.Node.Classes.Node.Node(System.Guid,int,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,string,string,string,string,System.Nullable_int_,DiGi.Node.Classes.NodeSpecification,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_bool_,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,bool,bool,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_).runOnBattery'></a>

`runOnBattery` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The tray setting whether jobs run on battery\.

<a name='DiGi.Node.Classes.Node.Node(System.Guid,int,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,string,string,string,string,System.Nullable_int_,DiGi.Node.Classes.NodeSpecification,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_bool_,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,bool,bool,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_).cpuPercent'></a>

`cpuPercent` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The live processor load of the whole machine in percent\.

<a name='DiGi.Node.Classes.Node.Node(System.Guid,int,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,string,string,string,string,System.Nullable_int_,DiGi.Node.Classes.NodeSpecification,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_bool_,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,bool,bool,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_).availableMemoryMiB'></a>

`availableMemoryMiB` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The free physical memory in MiB\.

<a name='DiGi.Node.Classes.Node.Node(System.Guid,int,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,string,string,string,string,System.Nullable_int_,DiGi.Node.Classes.NodeSpecification,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_bool_,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,bool,bool,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_).downKbps'></a>

`downKbps` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The measured download speed in kbit/s\.

<a name='DiGi.Node.Classes.Node.Node(System.Guid,int,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,string,string,string,string,System.Nullable_int_,DiGi.Node.Classes.NodeSpecification,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_bool_,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,bool,bool,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_).rttMs'></a>

`rttMs` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The measured round\-trip time in milliseconds\.

<a name='DiGi.Node.Classes.Node.Node(System.Guid,int,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,string,string,string,string,System.Nullable_int_,DiGi.Node.Classes.NodeSpecification,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_bool_,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,bool,bool,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_).sandboxOk'></a>

`sandboxOk` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The result of the last sandbox check\.

<a name='DiGi.Node.Classes.Node.Node(System.Guid,int,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,string,string,string,string,System.Nullable_int_,DiGi.Node.Classes.NodeSpecification,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_bool_,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,bool,bool,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_).nodeState'></a>

`nodeState` [NodeState](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeState 'DiGi\.Node\.Enums\.NodeState')

The state the node reports\.

<a name='DiGi.Node.Classes.Node.Node(System.Guid,int,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,string,string,string,string,System.Nullable_int_,DiGi.Node.Classes.NodeSpecification,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_bool_,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,bool,bool,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_).nodeBusyReason'></a>

`nodeBusyReason` [NodeBusyReason](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeBusyReason 'DiGi\.Node\.Enums\.NodeBusyReason')

The reason a busy node claims nothing\.

<a name='DiGi.Node.Classes.Node.Node(System.Guid,int,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,string,string,string,string,System.Nullable_int_,DiGi.Node.Classes.NodeSpecification,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_bool_,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,bool,bool,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_).acceptSharedJobs'></a>

`acceptSharedJobs` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The consent given at the machine to jobs of other accounts\.

<a name='DiGi.Node.Classes.Node.Node(System.Guid,int,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,string,string,string,string,System.Nullable_int_,DiGi.Node.Classes.NodeSpecification,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_bool_,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,bool,bool,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_).ownerJobsFirst'></a>

`ownerJobsFirst` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The tray setting whether jobs of the owners come first\.

<a name='DiGi.Node.Classes.Node.Node(System.Guid,int,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,string,string,string,string,System.Nullable_int_,DiGi.Node.Classes.NodeSpecification,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_bool_,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,bool,bool,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_).lastSeenAt'></a>

`lastSeenAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The time of the last request of the machine\.

<a name='DiGi.Node.Classes.Node.Node(System.Guid,int,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,string,string,string,string,System.Nullable_int_,DiGi.Node.Classes.NodeSpecification,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_bool_,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,bool,bool,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_).disputedAt'></a>

`disputedAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The time a server check disagreed with the results of the machine\.

<a name='DiGi.Node.Classes.Node.Node(System.Guid,int,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,string,string,string,string,System.Nullable_int_,DiGi.Node.Classes.NodeSpecification,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_bool_,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,bool,bool,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_).createdAt'></a>

`createdAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The time the machine was paired\.

<a name='DiGi.Node.Classes.Node.Node(System.Guid,int,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,string,string,string,string,System.Nullable_int_,DiGi.Node.Classes.NodeSpecification,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_bool_,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,bool,bool,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_).revokedAt'></a>

`revokedAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The time the machine was removed\.

<a name='DiGi.Node.Classes.Node.Node(System.Text.Json.Nodes.JsonObject)'></a>

## Node\(JsonObject\) Constructor

Initializes a new instance of the [Node](DiGi.Node.Classes.md#DiGi.Node.Classes.Node 'DiGi\.Node\.Classes\.Node') class from its JSON representation\.

```csharp
public Node(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.Node.Node(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.Node.AcceptSharedJobs'></a>

## Node\.AcceptSharedJobs Property

Gets the consent given at the machine to jobs of other accounts\.

```csharp
public bool AcceptSharedJobs { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.Classes.Node.AppVersion'></a>

## Node\.AppVersion Property

Gets the version of the tray application\.

```csharp
public string? AppVersion { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.Node.AvailableMemoryMiB'></a>

## Node\.AvailableMemoryMiB Property

Gets the free physical memory in MiB\.

```csharp
public System.Nullable<int> AvailableMemoryMiB { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.Node.Budget'></a>

## Node\.Budget Property

Gets the machine budget\.

```csharp
public DiGi.Node.Classes.NodeBudget? Budget { get; }
```

#### Property Value
[NodeBudget](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeBudget 'DiGi\.Node\.Classes\.NodeBudget')

<a name='DiGi.Node.Classes.Node.BusyReason'></a>

## Node\.BusyReason Property

Gets the reason a busy node claims nothing\.

```csharp
public DiGi.Node.Enums.NodeBusyReason BusyReason { get; }
```

#### Property Value
[NodeBusyReason](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeBusyReason 'DiGi\.Node\.Enums\.NodeBusyReason')

<a name='DiGi.Node.Classes.Node.CpuPercent'></a>

## Node\.CpuPercent Property

Gets the live processor load of the whole machine in percent\.

```csharp
public System.Nullable<int> CpuPercent { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.Node.CreatedAt'></a>

## Node\.CreatedAt Property

Gets the time the machine was paired\.

```csharp
public System.Nullable<System.DateTimeOffset> CreatedAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.Node.DisplayName'></a>

## Node\.DisplayName Property

Gets the name the user gave the machine, or null to use the machine name\.

```csharp
public string? DisplayName { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.Node.DisputedAt'></a>

## Node\.DisputedAt Property

Gets the time a server check disagreed with the results of the machine\.

```csharp
public System.Nullable<System.DateTimeOffset> DisputedAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.Node.DownKbps'></a>

## Node\.DownKbps Property

Gets the measured download speed in kbit/s\.

```csharp
public System.Nullable<int> DownKbps { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.Node.Email'></a>

## Node\.Email Property

Gets the display copy of the e\-mail address of that account\.

```csharp
public string? Email { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.Node.Id'></a>

## Node\.Id Property

Gets the id of the machine\.

```csharp
public System.Guid Id { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.Classes.Node.KeyCreatedAt'></a>

## Node\.KeyCreatedAt Property

Gets the time the current key was created\.

```csharp
public System.Nullable<System.DateTimeOffset> KeyCreatedAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.Node.KeyKind'></a>

## Node\.KeyKind Property

Gets the place the machine keeps its key, as reported\.

```csharp
public DiGi.Node.Enums.NodeKeyKind KeyKind { get; }
```

#### Property Value
[NodeKeyKind](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeKeyKind 'DiGi\.Node\.Enums\.NodeKeyKind')

<a name='DiGi.Node.Classes.Node.LastSeenAt'></a>

## Node\.LastSeenAt Property

Gets the time of the last request of the machine\.

```csharp
public System.Nullable<System.DateTimeOffset> LastSeenAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.Node.MachineName'></a>

## Node\.MachineName Property

Gets the name of the machine as Windows reports it\.

```csharp
public string? MachineName { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.Node.MaxCpuPercent'></a>

## Node\.MaxCpuPercent Property

Gets the processor share for all jobs in percent\.

```csharp
public System.Nullable<int> MaxCpuPercent { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.Node.OnBattery'></a>

## Node\.OnBattery Property

Gets the live answer whether the machine is on battery\.

```csharp
public System.Nullable<bool> OnBattery { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.Node.OwnerJobsFirst'></a>

## Node\.OwnerJobsFirst Property

Gets the tray setting whether jobs of the owners come first\.

```csharp
public bool OwnerJobsFirst { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.Classes.Node.RevokedAt'></a>

## Node\.RevokedAt Property

Gets the time the machine was removed\.

```csharp
public System.Nullable<System.DateTimeOffset> RevokedAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.Node.RttMs'></a>

## Node\.RttMs Property

Gets the measured round\-trip time in milliseconds\.

```csharp
public System.Nullable<int> RttMs { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.Node.RunOnBattery'></a>

## Node\.RunOnBattery Property

Gets the tray setting whether jobs run on battery\.

```csharp
public System.Nullable<bool> RunOnBattery { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.Node.RuntimeApi'></a>

## Node\.RuntimeApi Property

Gets the highest runtime API version the worker supports\.

```csharp
public System.Nullable<int> RuntimeApi { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.Node.SandboxOk'></a>

## Node\.SandboxOk Property

Gets the result of the last sandbox check\.

```csharp
public System.Nullable<bool> SandboxOk { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.Node.Specification'></a>

## Node\.Specification Property

Gets the machine specification\.

```csharp
public DiGi.Node.Classes.NodeSpecification? Specification { get; }
```

#### Property Value
[NodeSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSpecification 'DiGi\.Node\.Classes\.NodeSpecification')

<a name='DiGi.Node.Classes.Node.SpecificationAt'></a>

## Node\.SpecificationAt Property

Gets the time the specification was reported\.

```csharp
public System.Nullable<System.DateTimeOffset> SpecificationAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.Node.State'></a>

## Node\.State Property

Gets the state the node reports\.

```csharp
public DiGi.Node.Enums.NodeState State { get; }
```

#### Property Value
[NodeState](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeState 'DiGi\.Node\.Enums\.NodeState')

<a name='DiGi.Node.Classes.Node.UserId'></a>

## Node\.UserId Property

Gets the id of the account that paired the machine\.

```csharp
public int UserId { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Classes.Node.WorkerVersion'></a>

## Node\.WorkerVersion Property

Gets the version of the worker\.

```csharp
public string? WorkerVersion { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeAccessApproval'></a>

## NodeAccessApproval Class

One account that was approved at the machine\.

```csharp
public class NodeAccessApproval : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeAccessApproval

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeAccessApproval.NodeAccessApproval(DiGi.Node.Classes.NodeAccessApproval)'></a>

## NodeAccessApproval\(NodeAccessApproval\) Constructor

Initializes a new instance of the [NodeAccessApproval](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAccessApproval 'DiGi\.Node\.Classes\.NodeAccessApproval') class as a copy of another instance\.

```csharp
public NodeAccessApproval(DiGi.Node.Classes.NodeAccessApproval? nodeAccessApproval);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeAccessApproval.NodeAccessApproval(DiGi.Node.Classes.NodeAccessApproval).nodeAccessApproval'></a>

`nodeAccessApproval` [NodeAccessApproval](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAccessApproval 'DiGi\.Node\.Classes\.NodeAccessApproval')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeAccessApproval.NodeAccessApproval(System.Guid,System.Nullable_System.DateTimeOffset_)'></a>

## NodeAccessApproval\(Guid, Nullable\<DateTimeOffset\>\) Constructor

Initializes a new instance of the [NodeAccessApproval](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAccessApproval 'DiGi\.Node\.Classes\.NodeAccessApproval') class\.

```csharp
public NodeAccessApproval(System.Guid accessId, System.Nullable<System.DateTimeOffset> acceptedAt);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeAccessApproval.NodeAccessApproval(System.Guid,System.Nullable_System.DateTimeOffset_).accessId'></a>

`accessId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the access grant\.

<a name='DiGi.Node.Classes.NodeAccessApproval.NodeAccessApproval(System.Guid,System.Nullable_System.DateTimeOffset_).acceptedAt'></a>

`acceptedAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The time the account accepted the grant, or null when it is unknown; an approval with another time is ignored\.

<a name='DiGi.Node.Classes.NodeAccessApproval.NodeAccessApproval(System.Text.Json.Nodes.JsonObject)'></a>

## NodeAccessApproval\(JsonObject\) Constructor

Initializes a new instance of the [NodeAccessApproval](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAccessApproval 'DiGi\.Node\.Classes\.NodeAccessApproval') class from its JSON representation\.

```csharp
public NodeAccessApproval(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeAccessApproval.NodeAccessApproval(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeAccessApproval.AcceptedAt'></a>

## NodeAccessApproval\.AcceptedAt Property

Gets the time the account accepted the grant, or null when it is unknown; an approval with another time is ignored\.

```csharp
public System.Nullable<System.DateTimeOffset> AcceptedAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeAccessApproval.AccessId'></a>

## NodeAccessApproval\.AccessId Property

Gets the id of the access grant\.

```csharp
public System.Guid AccessId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.Classes.NodeAdminActionResult'></a>

## NodeAdminActionResult Class

How much an operator action stopped or removed\.

```csharp
public class NodeAdminActionResult : DiGi.Core.Classes.SerializableResult, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableresult 'DiGi\.Core\.Classes\.SerializableResult') → NodeAdminActionResult

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeAdminActionResult.NodeAdminActionResult(DiGi.Node.Classes.NodeAdminActionResult)'></a>

## NodeAdminActionResult\(NodeAdminActionResult\) Constructor

Initializes a new instance of the [NodeAdminActionResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAdminActionResult 'DiGi\.Node\.Classes\.NodeAdminActionResult') class as a copy of another instance\.

```csharp
public NodeAdminActionResult(DiGi.Node.Classes.NodeAdminActionResult? nodeAdminActionResult);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeAdminActionResult.NodeAdminActionResult(DiGi.Node.Classes.NodeAdminActionResult).nodeAdminActionResult'></a>

`nodeAdminActionResult` [NodeAdminActionResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAdminActionResult 'DiGi\.Node\.Classes\.NodeAdminActionResult')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeAdminActionResult.NodeAdminActionResult(int,int)'></a>

## NodeAdminActionResult\(int, int\) Constructor

Initializes a new instance of the [NodeAdminActionResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAdminActionResult 'DiGi\.Node\.Classes\.NodeAdminActionResult') class\.

```csharp
public NodeAdminActionResult(int nodeCount, int jobCount);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeAdminActionResult.NodeAdminActionResult(int,int).nodeCount'></a>

`nodeCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of machines removed\.

<a name='DiGi.Node.Classes.NodeAdminActionResult.NodeAdminActionResult(int,int).jobCount'></a>

`jobCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of jobs ended\.

<a name='DiGi.Node.Classes.NodeAdminActionResult.NodeAdminActionResult(System.Text.Json.Nodes.JsonObject)'></a>

## NodeAdminActionResult\(JsonObject\) Constructor

Initializes a new instance of the [NodeAdminActionResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAdminActionResult 'DiGi\.Node\.Classes\.NodeAdminActionResult') class from its JSON representation\.

```csharp
public NodeAdminActionResult(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeAdminActionResult.NodeAdminActionResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeAdminActionResult.JobCount'></a>

## NodeAdminActionResult\.JobCount Property

Gets the number of jobs ended\.

```csharp
public int JobCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Classes.NodeAdminActionResult.NodeCount'></a>

## NodeAdminActionResult\.NodeCount Property

Gets the number of machines removed\.

```csharp
public int NodeCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Classes.NodeAdminSettingRequest'></a>

## NodeAdminSettingRequest Class

Sets a setting by the operator, for everybody or for one account\.

```csharp
public class NodeAdminSettingRequest : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeAdminSettingRequest

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeAdminSettingRequest.NodeAdminSettingRequest(DiGi.Node.Classes.NodeAdminSettingRequest)'></a>

## NodeAdminSettingRequest\(NodeAdminSettingRequest\) Constructor

Initializes a new instance of the [NodeAdminSettingRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAdminSettingRequest 'DiGi\.Node\.Classes\.NodeAdminSettingRequest') class as a copy of another instance\.

```csharp
public NodeAdminSettingRequest(DiGi.Node.Classes.NodeAdminSettingRequest? nodeAdminSettingRequest);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeAdminSettingRequest.NodeAdminSettingRequest(DiGi.Node.Classes.NodeAdminSettingRequest).nodeAdminSettingRequest'></a>

`nodeAdminSettingRequest` [NodeAdminSettingRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAdminSettingRequest 'DiGi\.Node\.Classes\.NodeAdminSettingRequest')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeAdminSettingRequest.NodeAdminSettingRequest(string,System.Nullable_int_,System.Nullable_long_,string)'></a>

## NodeAdminSettingRequest\(string, Nullable\<int\>, Nullable\<long\>, string\) Constructor

Initializes a new instance of the [NodeAdminSettingRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAdminSettingRequest 'DiGi\.Node\.Classes\.NodeAdminSettingRequest') class\.

```csharp
public NodeAdminSettingRequest(string? key, System.Nullable<int> userId, System.Nullable<long> value, string? reason);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeAdminSettingRequest.NodeAdminSettingRequest(string,System.Nullable_int_,System.Nullable_long_,string).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The key of the setting\.

<a name='DiGi.Node.Classes.NodeAdminSettingRequest.NodeAdminSettingRequest(string,System.Nullable_int_,System.Nullable_long_,string).userId'></a>

`userId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The account the setting is set for, or null for everybody\.

<a name='DiGi.Node.Classes.NodeAdminSettingRequest.NodeAdminSettingRequest(string,System.Nullable_int_,System.Nullable_long_,string).value'></a>

`value` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The value of the setting, or null to reset it\.

<a name='DiGi.Node.Classes.NodeAdminSettingRequest.NodeAdminSettingRequest(string,System.Nullable_int_,System.Nullable_long_,string).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Why the operator changes the setting\.

<a name='DiGi.Node.Classes.NodeAdminSettingRequest.NodeAdminSettingRequest(System.Text.Json.Nodes.JsonObject)'></a>

## NodeAdminSettingRequest\(JsonObject\) Constructor

Initializes a new instance of the [NodeAdminSettingRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAdminSettingRequest 'DiGi\.Node\.Classes\.NodeAdminSettingRequest') class from its JSON representation\.

```csharp
public NodeAdminSettingRequest(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeAdminSettingRequest.NodeAdminSettingRequest(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeAdminSettingRequest.Key'></a>

## NodeAdminSettingRequest\.Key Property

Gets the key of the setting\.

```csharp
public string? Key { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeAdminSettingRequest.Reason'></a>

## NodeAdminSettingRequest\.Reason Property

Gets why the operator changes the setting\.

```csharp
public string? Reason { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeAdminSettingRequest.UserId'></a>

## NodeAdminSettingRequest\.UserId Property

Gets the account the setting is set for, or null for everybody\.

```csharp
public System.Nullable<int> UserId { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeAdminSettingRequest.Value'></a>

## NodeAdminSettingRequest\.Value Property

Gets the value of the setting, or null to reset it\.

```csharp
public System.Nullable<long> Value { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeAlarm'></a>

## NodeAlarm Class

An alarm of the service, told to the operator\.

```csharp
public class NodeAlarm : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeAlarm

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeAlarm.NodeAlarm(DiGi.Node.Classes.NodeAlarm)'></a>

## NodeAlarm\(NodeAlarm\) Constructor

Initializes a new instance of the [NodeAlarm](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAlarm 'DiGi\.Node\.Classes\.NodeAlarm') class as a copy of another instance\.

```csharp
public NodeAlarm(DiGi.Node.Classes.NodeAlarm? nodeAlarm);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeAlarm.NodeAlarm(DiGi.Node.Classes.NodeAlarm).nodeAlarm'></a>

`nodeAlarm` [NodeAlarm](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAlarm 'DiGi\.Node\.Classes\.NodeAlarm')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeAlarm.NodeAlarm(string,DiGi.Node.Enums.NodeEventSeverity,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,string)'></a>

## NodeAlarm\(string, NodeEventSeverity, Nullable\<DateTimeOffset\>, Nullable\<DateTimeOffset\>, string\) Constructor

Initializes a new instance of the [NodeAlarm](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAlarm 'DiGi\.Node\.Classes\.NodeAlarm') class\.

```csharp
public NodeAlarm(string? key, DiGi.Node.Enums.NodeEventSeverity severity, System.Nullable<System.DateTimeOffset> raisedAt, System.Nullable<System.DateTimeOffset> overAt, string? dataJson);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeAlarm.NodeAlarm(string,DiGi.Node.Enums.NodeEventSeverity,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,string).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

What the alarm is about, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodeAlarm.NodeAlarm(string,DiGi.Node.Enums.NodeEventSeverity,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,string).severity'></a>

`severity` [NodeEventSeverity](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeEventSeverity 'DiGi\.Node\.Enums\.NodeEventSeverity')

How important the alarm is\.

<a name='DiGi.Node.Classes.NodeAlarm.NodeAlarm(string,DiGi.Node.Enums.NodeEventSeverity,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,string).raisedAt'></a>

`raisedAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The time the alarm was raised, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodeAlarm.NodeAlarm(string,DiGi.Node.Enums.NodeEventSeverity,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,string).overAt'></a>

`overAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The time the alarm was over, or null while it is open\.

<a name='DiGi.Node.Classes.NodeAlarm.NodeAlarm(string,DiGi.Node.Enums.NodeEventSeverity,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,string).dataJson'></a>

`dataJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The values of the alarm as JSON, or null when they are unknown\.

<a name='DiGi.Node.Classes.NodeAlarm.NodeAlarm(System.Text.Json.Nodes.JsonObject)'></a>

## NodeAlarm\(JsonObject\) Constructor

Initializes a new instance of the [NodeAlarm](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAlarm 'DiGi\.Node\.Classes\.NodeAlarm') class from its JSON representation\.

```csharp
public NodeAlarm(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeAlarm.NodeAlarm(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeAlarm.DataJson'></a>

## NodeAlarm\.DataJson Property

Gets the values of the alarm as JSON, or null when they are unknown\.

```csharp
public string? DataJson { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeAlarm.Key'></a>

## NodeAlarm\.Key Property

Gets what the alarm is about, or null when it is unknown\.

```csharp
public string? Key { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeAlarm.OverAt'></a>

## NodeAlarm\.OverAt Property

Gets the time the alarm was over, or null while it is open\.

```csharp
public System.Nullable<System.DateTimeOffset> OverAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeAlarm.RaisedAt'></a>

## NodeAlarm\.RaisedAt Property

Gets the time the alarm was raised, or null when it is unknown\.

```csharp
public System.Nullable<System.DateTimeOffset> RaisedAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeAlarm.Severity'></a>

## NodeAlarm\.Severity Property

Gets how important the alarm is\.

```csharp
public DiGi.Node.Enums.NodeEventSeverity Severity { get; }
```

#### Property Value
[NodeEventSeverity](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeEventSeverity 'DiGi\.Node\.Enums\.NodeEventSeverity')

<a name='DiGi.Node.Classes.NodeAlarmsResult'></a>

## NodeAlarmsResult Class

The open alarms and the recent ones\.

```csharp
public class NodeAlarmsResult : DiGi.Core.Classes.SerializableResult, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableresult 'DiGi\.Core\.Classes\.SerializableResult') → NodeAlarmsResult

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeAlarmsResult.NodeAlarmsResult(DiGi.Node.Classes.NodeAlarmsResult)'></a>

## NodeAlarmsResult\(NodeAlarmsResult\) Constructor

Initializes a new instance of the [NodeAlarmsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAlarmsResult 'DiGi\.Node\.Classes\.NodeAlarmsResult') class as a copy of another instance\.

```csharp
public NodeAlarmsResult(DiGi.Node.Classes.NodeAlarmsResult? nodeAlarmsResult);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeAlarmsResult.NodeAlarmsResult(DiGi.Node.Classes.NodeAlarmsResult).nodeAlarmsResult'></a>

`nodeAlarmsResult` [NodeAlarmsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAlarmsResult 'DiGi\.Node\.Classes\.NodeAlarmsResult')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeAlarmsResult.NodeAlarmsResult(System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeAlarm_)'></a>

## NodeAlarmsResult\(IEnumerable\<NodeAlarm\>\) Constructor

Initializes a new instance of the [NodeAlarmsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAlarmsResult 'DiGi\.Node\.Classes\.NodeAlarmsResult') class\.

```csharp
public NodeAlarmsResult(System.Collections.Generic.IEnumerable<DiGi.Node.Classes.NodeAlarm>? nodeAlarms);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeAlarmsResult.NodeAlarmsResult(System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeAlarm_).nodeAlarms'></a>

`nodeAlarms` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[NodeAlarm](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAlarm 'DiGi\.Node\.Classes\.NodeAlarm')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The alarms\.

<a name='DiGi.Node.Classes.NodeAlarmsResult.NodeAlarmsResult(System.Text.Json.Nodes.JsonObject)'></a>

## NodeAlarmsResult\(JsonObject\) Constructor

Initializes a new instance of the [NodeAlarmsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAlarmsResult 'DiGi\.Node\.Classes\.NodeAlarmsResult') class from its JSON representation\.

```csharp
public NodeAlarmsResult(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeAlarmsResult.NodeAlarmsResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeAlarmsResult.NodeAlarms'></a>

## NodeAlarmsResult\.NodeAlarms Property

Gets the alarms\.

```csharp
public System.Collections.Generic.List<DiGi.Node.Classes.NodeAlarm>? NodeAlarms { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeAlarm](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAlarm 'DiGi\.Node\.Classes\.NodeAlarm')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.Classes.NodeArtifactContentResult'></a>

## NodeArtifactContentResult Class

What reading the whole content of an artifact found \(18 §4\.1, §4\.4\)\.

```csharp
public class NodeArtifactContentResult : DiGi.Core.Classes.SerializableResult, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableresult 'DiGi\.Core\.Classes\.SerializableResult') → NodeArtifactContentResult

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeArtifactContentResult.NodeArtifactContentResult(DiGi.Node.Classes.NodeArtifactContentResult)'></a>

## NodeArtifactContentResult\(NodeArtifactContentResult\) Constructor

Initializes a new instance of the [NodeArtifactContentResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeArtifactContentResult 'DiGi\.Node\.Classes\.NodeArtifactContentResult') class as a copy of another instance\.

```csharp
public NodeArtifactContentResult(DiGi.Node.Classes.NodeArtifactContentResult? nodeArtifactContentResult);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeArtifactContentResult.NodeArtifactContentResult(DiGi.Node.Classes.NodeArtifactContentResult).nodeArtifactContentResult'></a>

`nodeArtifactContentResult` [NodeArtifactContentResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeArtifactContentResult 'DiGi\.Node\.Classes\.NodeArtifactContentResult')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeArtifactContentResult.NodeArtifactContentResult(string,string,long,System.Nullable_int_,System.Collections.Generic.IEnumerable_string_)'></a>

## NodeArtifactContentResult\(string, string, long, Nullable\<int\>, IEnumerable\<string\>\) Constructor

Initializes a new instance of the [NodeArtifactContentResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeArtifactContentResult 'DiGi\.Node\.Classes\.NodeArtifactContentResult') class\.

```csharp
public NodeArtifactContentResult(string? message, string? sha256, long contentBytes, System.Nullable<int> elementCount, System.Collections.Generic.IEnumerable<string>? typeNames);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeArtifactContentResult.NodeArtifactContentResult(string,string,long,System.Nullable_int_,System.Collections.Generic.IEnumerable_string_).message'></a>

`message` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The first rule the content breaks, or null when it keeps them all\.

<a name='DiGi.Node.Classes.NodeArtifactContentResult.NodeArtifactContentResult(string,string,long,System.Nullable_int_,System.Collections.Generic.IEnumerable_string_).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The id of the artifact as lower\-case hexadecimal, or null for a refused content\.

<a name='DiGi.Node.Classes.NodeArtifactContentResult.NodeArtifactContentResult(string,string,long,System.Nullable_int_,System.Collections.Generic.IEnumerable_string_).contentBytes'></a>

`contentBytes` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The size of the uncompressed content that was read\.

<a name='DiGi.Node.Classes.NodeArtifactContentResult.NodeArtifactContentResult(string,string,long,System.Nullable_int_,System.Collections.Generic.IEnumerable_string_).elementCount'></a>

`elementCount` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The number of elements of an artifact of objects; null for a file and for a refused content\.

<a name='DiGi.Node.Classes.NodeArtifactContentResult.NodeArtifactContentResult(string,string,long,System.Nullable_int_,System.Collections.Generic.IEnumerable_string_).typeNames'></a>

`typeNames` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The full type names of the elements, each once and in ordinal order; null for a file and for a refused content\.

<a name='DiGi.Node.Classes.NodeArtifactContentResult.NodeArtifactContentResult(System.Text.Json.Nodes.JsonObject)'></a>

## NodeArtifactContentResult\(JsonObject\) Constructor

Initializes a new instance of the [NodeArtifactContentResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeArtifactContentResult 'DiGi\.Node\.Classes\.NodeArtifactContentResult') class from its JSON representation\.

```csharp
public NodeArtifactContentResult(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeArtifactContentResult.NodeArtifactContentResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeArtifactContentResult.ContentBytes'></a>

## NodeArtifactContentResult\.ContentBytes Property

Gets the size of the uncompressed content that was read\.

```csharp
public long ContentBytes { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Node.Classes.NodeArtifactContentResult.ElementCount'></a>

## NodeArtifactContentResult\.ElementCount Property

Gets the number of elements of an artifact of objects; null for a file and for a refused content\.

```csharp
public System.Nullable<int> ElementCount { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeArtifactContentResult.Message'></a>

## NodeArtifactContentResult\.Message Property

Gets the first rule the content breaks, or null when it keeps them all\.

```csharp
public string? Message { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeArtifactContentResult.Sha256'></a>

## NodeArtifactContentResult\.Sha256 Property

Gets the id of the artifact as lower\-case hexadecimal, or null for a refused content\.

```csharp
public string? Sha256 { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeArtifactContentResult.TypeNames'></a>

## NodeArtifactContentResult\.TypeNames Property

Gets the full type names of the elements, each once and in ordinal order; null for a file and for a refused content\.

```csharp
public System.Collections.Generic.List<string>? TypeNames { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.Classes.NodeBudget'></a>

## NodeBudget Class

What the tray lets all jobs of a machine use together\.

```csharp
public class NodeBudget : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeBudget

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeBudget.NodeBudget(DiGi.Node.Classes.NodeBudget)'></a>

## NodeBudget\(NodeBudget\) Constructor

Initializes a new instance of the [NodeBudget](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeBudget 'DiGi\.Node\.Classes\.NodeBudget') class as a copy of another instance\.

```csharp
public NodeBudget(DiGi.Node.Classes.NodeBudget? nodeBudget);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeBudget.NodeBudget(DiGi.Node.Classes.NodeBudget).nodeBudget'></a>

`nodeBudget` [NodeBudget](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeBudget 'DiGi\.Node\.Classes\.NodeBudget')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeBudget.NodeBudget(System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_)'></a>

## NodeBudget\(Nullable\<int\>, Nullable\<int\>, Nullable\<int\>, Nullable\<int\>\) Constructor

Initializes a new instance of the [NodeBudget](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeBudget 'DiGi\.Node\.Classes\.NodeBudget') class\.

```csharp
public NodeBudget(System.Nullable<int> threads, System.Nullable<int> memoryMiB, System.Nullable<int> diskGiB, System.Nullable<int> maxConcurrentJobs);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeBudget.NodeBudget(System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_).threads'></a>

`threads` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The number of threads\.

<a name='DiGi.Node.Classes.NodeBudget.NodeBudget(System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_).memoryMiB'></a>

`memoryMiB` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The memory in MiB\.

<a name='DiGi.Node.Classes.NodeBudget.NodeBudget(System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_).diskGiB'></a>

`diskGiB` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The disk space in GiB\.

<a name='DiGi.Node.Classes.NodeBudget.NodeBudget(System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_).maxConcurrentJobs'></a>

`maxConcurrentJobs` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The highest number of jobs at once; 0 means as many as fit\.

<a name='DiGi.Node.Classes.NodeBudget.NodeBudget(System.Text.Json.Nodes.JsonObject)'></a>

## NodeBudget\(JsonObject\) Constructor

Initializes a new instance of the [NodeBudget](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeBudget 'DiGi\.Node\.Classes\.NodeBudget') class from its JSON representation\.

```csharp
public NodeBudget(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeBudget.NodeBudget(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeBudget.DiskGiB'></a>

## NodeBudget\.DiskGiB Property

Gets the disk space in GiB\.

```csharp
public System.Nullable<int> DiskGiB { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeBudget.MaxConcurrentJobs'></a>

## NodeBudget\.MaxConcurrentJobs Property

Gets the highest number of jobs at once; 0 means as many as fit\.

```csharp
public System.Nullable<int> MaxConcurrentJobs { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeBudget.MemoryMiB'></a>

## NodeBudget\.MemoryMiB Property

Gets the memory in MiB\.

```csharp
public System.Nullable<int> MemoryMiB { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeBudget.Threads'></a>

## NodeBudget\.Threads Property

Gets the number of threads\.

```csharp
public System.Nullable<int> Threads { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeConsent'></a>

## NodeConsent Class

The consent given at a machine to jobs of other accounts; its JSON text is what the machine signs\.

```csharp
public class NodeConsent : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeConsent

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeConsent.NodeConsent(bool,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeAccessApproval_)'></a>

## NodeConsent\(bool, IEnumerable\<NodeAccessApproval\>\) Constructor

Initializes a new instance of the [NodeConsent](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeConsent 'DiGi\.Node\.Classes\.NodeConsent') class\.

```csharp
public NodeConsent(bool acceptSharedJobs, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.NodeAccessApproval>? nodeAccessApprovals);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeConsent.NodeConsent(bool,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeAccessApproval_).acceptSharedJobs'></a>

`acceptSharedJobs` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The answer whether the machine takes jobs of other accounts\.

<a name='DiGi.Node.Classes.NodeConsent.NodeConsent(bool,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeAccessApproval_).nodeAccessApprovals'></a>

`nodeAccessApprovals` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[NodeAccessApproval](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAccessApproval 'DiGi\.Node\.Classes\.NodeAccessApproval')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The accounts approved at the machine\.

<a name='DiGi.Node.Classes.NodeConsent.NodeConsent(DiGi.Node.Classes.NodeConsent)'></a>

## NodeConsent\(NodeConsent\) Constructor

Initializes a new instance of the [NodeConsent](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeConsent 'DiGi\.Node\.Classes\.NodeConsent') class as a copy of another instance\.

```csharp
public NodeConsent(DiGi.Node.Classes.NodeConsent? nodeConsent);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeConsent.NodeConsent(DiGi.Node.Classes.NodeConsent).nodeConsent'></a>

`nodeConsent` [NodeConsent](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeConsent 'DiGi\.Node\.Classes\.NodeConsent')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeConsent.NodeConsent(System.Text.Json.Nodes.JsonObject)'></a>

## NodeConsent\(JsonObject\) Constructor

Initializes a new instance of the [NodeConsent](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeConsent 'DiGi\.Node\.Classes\.NodeConsent') class from its JSON representation\.

```csharp
public NodeConsent(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeConsent.NodeConsent(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeConsent.AcceptSharedJobs'></a>

## NodeConsent\.AcceptSharedJobs Property

Gets the answer whether the machine takes jobs of other accounts\.

```csharp
public bool AcceptSharedJobs { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.Classes.NodeConsent.NodeAccessApprovals'></a>

## NodeConsent\.NodeAccessApprovals Property

Gets the accounts approved at the machine\.

```csharp
public System.Collections.Generic.List<DiGi.Node.Classes.NodeAccessApproval>? NodeAccessApprovals { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeAccessApproval](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAccessApproval 'DiGi\.Node\.Classes\.NodeAccessApproval')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.Classes.NodeConsentRequest'></a>

## NodeConsentRequest Class

Replaces the consent given at a machine, signed by its key\.

```csharp
public class NodeConsentRequest : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeConsentRequest

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeConsentRequest.NodeConsentRequest(DiGi.Node.Classes.NodeConsentRequest)'></a>

## NodeConsentRequest\(NodeConsentRequest\) Constructor

Initializes a new instance of the [NodeConsentRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeConsentRequest 'DiGi\.Node\.Classes\.NodeConsentRequest') class as a copy of another instance\.

```csharp
public NodeConsentRequest(DiGi.Node.Classes.NodeConsentRequest? nodeConsentRequest);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeConsentRequest.NodeConsentRequest(DiGi.Node.Classes.NodeConsentRequest).nodeConsentRequest'></a>

`nodeConsentRequest` [NodeConsentRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeConsentRequest 'DiGi\.Node\.Classes\.NodeConsentRequest')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeConsentRequest.NodeConsentRequest(string,string,string)'></a>

## NodeConsentRequest\(string, string, string\) Constructor

Initializes a new instance of the [NodeConsentRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeConsentRequest 'DiGi\.Node\.Classes\.NodeConsentRequest') class\.

```csharp
public NodeConsentRequest(string? consent, string? challenge, string? signature);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeConsentRequest.NodeConsentRequest(string,string,string).consent'></a>

`consent` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The JSON text of a [NodeConsent](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeConsent 'DiGi\.Node\.Classes\.NodeConsent') exactly as signed, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodeConsentRequest.NodeConsentRequest(string,string,string).challenge'></a>

`challenge` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The challenge of the server, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodeConsentRequest.NodeConsentRequest(string,string,string).signature'></a>

`signature` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The signature of the consent text, Base64, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodeConsentRequest.NodeConsentRequest(System.Text.Json.Nodes.JsonObject)'></a>

## NodeConsentRequest\(JsonObject\) Constructor

Initializes a new instance of the [NodeConsentRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeConsentRequest 'DiGi\.Node\.Classes\.NodeConsentRequest') class from its JSON representation\.

```csharp
public NodeConsentRequest(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeConsentRequest.NodeConsentRequest(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeConsentRequest.Challenge'></a>

## NodeConsentRequest\.Challenge Property

Gets the challenge of the server, or null when it is unknown\.

```csharp
public string? Challenge { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeConsentRequest.Consent'></a>

## NodeConsentRequest\.Consent Property

Gets the JSON text of a [NodeConsent](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeConsent 'DiGi\.Node\.Classes\.NodeConsent') exactly as signed, or null when it is unknown\.

```csharp
public string? Consent { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeConsentRequest.Signature'></a>

## NodeConsentRequest\.Signature Property

Gets the signature of the consent text, Base64, or null when it is unknown\.

```csharp
public string? Signature { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeDefaultRequest'></a>

## NodeDefaultRequest Class

Makes a machine the default machine of the caller, or stops\.

```csharp
public class NodeDefaultRequest : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeDefaultRequest

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeDefaultRequest.NodeDefaultRequest(bool)'></a>

## NodeDefaultRequest\(bool\) Constructor

Initializes a new instance of the [NodeDefaultRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeDefaultRequest 'DiGi\.Node\.Classes\.NodeDefaultRequest') class\.

```csharp
public NodeDefaultRequest(bool isDefault);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeDefaultRequest.NodeDefaultRequest(bool).isDefault'></a>

`isDefault` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The answer whether the machine is the default machine\.

<a name='DiGi.Node.Classes.NodeDefaultRequest.NodeDefaultRequest(DiGi.Node.Classes.NodeDefaultRequest)'></a>

## NodeDefaultRequest\(NodeDefaultRequest\) Constructor

Initializes a new instance of the [NodeDefaultRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeDefaultRequest 'DiGi\.Node\.Classes\.NodeDefaultRequest') class as a copy of another instance\.

```csharp
public NodeDefaultRequest(DiGi.Node.Classes.NodeDefaultRequest? nodeDefaultRequest);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeDefaultRequest.NodeDefaultRequest(DiGi.Node.Classes.NodeDefaultRequest).nodeDefaultRequest'></a>

`nodeDefaultRequest` [NodeDefaultRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeDefaultRequest 'DiGi\.Node\.Classes\.NodeDefaultRequest')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeDefaultRequest.NodeDefaultRequest(System.Text.Json.Nodes.JsonObject)'></a>

## NodeDefaultRequest\(JsonObject\) Constructor

Initializes a new instance of the [NodeDefaultRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeDefaultRequest 'DiGi\.Node\.Classes\.NodeDefaultRequest') class from its JSON representation\.

```csharp
public NodeDefaultRequest(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeDefaultRequest.NodeDefaultRequest(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeDefaultRequest.IsDefault'></a>

## NodeDefaultRequest\.IsDefault Property

Gets the answer whether the machine is the default machine\.

```csharp
public bool IsDefault { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.Classes.NodeErrorResult'></a>

## NodeErrorResult Class

The body of a failed answer of the DiGi Node web API\.

```csharp
public class NodeErrorResult : DiGi.Core.Classes.SerializableResult, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableresult 'DiGi\.Core\.Classes\.SerializableResult') → NodeErrorResult

Derived  
↳ [NodePackageDisabledResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackageDisabledResult 'DiGi\.Node\.Classes\.NodePackageDisabledResult')  
↳ [NodeUpdateRequiredResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeUpdateRequiredResult 'DiGi\.Node\.Classes\.NodeUpdateRequiredResult')

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeErrorResult.NodeErrorResult(DiGi.Node.Classes.NodeErrorResult)'></a>

## NodeErrorResult\(NodeErrorResult\) Constructor

Initializes a new instance of the [NodeErrorResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeErrorResult 'DiGi\.Node\.Classes\.NodeErrorResult') class as a copy of another instance\.

```csharp
public NodeErrorResult(DiGi.Node.Classes.NodeErrorResult? nodeErrorResult);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeErrorResult.NodeErrorResult(DiGi.Node.Classes.NodeErrorResult).nodeErrorResult'></a>

`nodeErrorResult` [NodeErrorResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeErrorResult 'DiGi\.Node\.Classes\.NodeErrorResult')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeErrorResult.NodeErrorResult(string,string)'></a>

## NodeErrorResult\(string, string\) Constructor

Initializes a new instance of the [NodeErrorResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeErrorResult 'DiGi\.Node\.Classes\.NodeErrorResult') class\.

```csharp
public NodeErrorResult(string? code, string? message);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeErrorResult.NodeErrorResult(string,string).code'></a>

`code` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The stable error code\.

<a name='DiGi.Node.Classes.NodeErrorResult.NodeErrorResult(string,string).message'></a>

`message` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The text for a person, or null\.

<a name='DiGi.Node.Classes.NodeErrorResult.NodeErrorResult(System.Text.Json.Nodes.JsonObject)'></a>

## NodeErrorResult\(JsonObject\) Constructor

Initializes a new instance of the [NodeErrorResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeErrorResult 'DiGi\.Node\.Classes\.NodeErrorResult') class from its JSON representation\.

```csharp
public NodeErrorResult(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeErrorResult.NodeErrorResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeErrorResult.Code'></a>

## NodeErrorResult\.Code Property

Gets the stable error code\.

```csharp
public string? Code { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeErrorResult.Message'></a>

## NodeErrorResult\.Message Property

Gets the text for a person, or null\.

```csharp
public string? Message { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeEvent'></a>

## NodeEvent Class

One event told to a user or a machine\.

```csharp
public class NodeEvent : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeEvent

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeEvent.NodeEvent(DiGi.Node.Classes.NodeEvent)'></a>

## NodeEvent\(NodeEvent\) Constructor

Initializes a new instance of the [NodeEvent](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeEvent 'DiGi\.Node\.Classes\.NodeEvent') class as a copy of another instance\.

```csharp
public NodeEvent(DiGi.Node.Classes.NodeEvent? nodeEvent);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeEvent.NodeEvent(DiGi.Node.Classes.NodeEvent).nodeEvent'></a>

`nodeEvent` [NodeEvent](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeEvent 'DiGi\.Node\.Classes\.NodeEvent')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeEvent.NodeEvent(System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,string)'></a>

## NodeEvent\(Guid, NodeEventType, NodeEventSeverity, NodeEventActor, Nullable\<Guid\>, Nullable\<Guid\>, string, Nullable\<DateTimeOffset\>, Nullable\<DateTimeOffset\>, Nullable\<DateTimeOffset\>, string\) Constructor

Initializes a new instance of the [NodeEvent](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeEvent 'DiGi\.Node\.Classes\.NodeEvent') class\.

```csharp
public NodeEvent(System.Guid id, DiGi.Node.Enums.NodeEventType type, DiGi.Node.Enums.NodeEventSeverity severity, DiGi.Node.Enums.NodeEventActor actor, System.Nullable<System.Guid> nodeId, System.Nullable<System.Guid> jobId, string? dataJson, System.Nullable<System.DateTimeOffset> createdAt, System.Nullable<System.DateTimeOffset> readAt, System.Nullable<System.DateTimeOffset> resolvedAt, string? text);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeEvent.NodeEvent(System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,string).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the event\.

<a name='DiGi.Node.Classes.NodeEvent.NodeEvent(System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,string).type'></a>

`type` [NodeEventType](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeEventType 'DiGi\.Node\.Enums\.NodeEventType')

What happened\.

<a name='DiGi.Node.Classes.NodeEvent.NodeEvent(System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,string).severity'></a>

`severity` [NodeEventSeverity](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeEventSeverity 'DiGi\.Node\.Enums\.NodeEventSeverity')

How important it is\.

<a name='DiGi.Node.Classes.NodeEvent.NodeEvent(System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,string).actor'></a>

`actor` [NodeEventActor](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeEventActor 'DiGi\.Node\.Enums\.NodeEventActor')

Who did it\.

<a name='DiGi.Node.Classes.NodeEvent.NodeEvent(System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,string).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The machine concerned, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodeEvent.NodeEvent(System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,string).jobId'></a>

`jobId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The job concerned, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodeEvent.NodeEvent(System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,string).dataJson'></a>

`dataJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The values of the event, or null when there are none\.

<a name='DiGi.Node.Classes.NodeEvent.NodeEvent(System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,string).createdAt'></a>

`createdAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The time it happened, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodeEvent.NodeEvent(System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,string).readAt'></a>

`readAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The time it was read, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodeEvent.NodeEvent(System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,string).resolvedAt'></a>

`resolvedAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The time a decision was resolved, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodeEvent.NodeEvent(System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,string).text'></a>

`text` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The sentence about the event, or null when there is none\.

<a name='DiGi.Node.Classes.NodeEvent.NodeEvent(System.Text.Json.Nodes.JsonObject)'></a>

## NodeEvent\(JsonObject\) Constructor

Initializes a new instance of the [NodeEvent](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeEvent 'DiGi\.Node\.Classes\.NodeEvent') class from its JSON representation\.

```csharp
public NodeEvent(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeEvent.NodeEvent(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeEvent.Actor'></a>

## NodeEvent\.Actor Property

Gets who did it\.

```csharp
public DiGi.Node.Enums.NodeEventActor Actor { get; }
```

#### Property Value
[NodeEventActor](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeEventActor 'DiGi\.Node\.Enums\.NodeEventActor')

<a name='DiGi.Node.Classes.NodeEvent.CreatedAt'></a>

## NodeEvent\.CreatedAt Property

Gets the time it happened, or null when it is unknown\.

```csharp
public System.Nullable<System.DateTimeOffset> CreatedAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeEvent.DataJson'></a>

## NodeEvent\.DataJson Property

Gets the values of the event, or null when there are none\.

```csharp
public string? DataJson { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeEvent.Id'></a>

## NodeEvent\.Id Property

Gets the id of the event\.

```csharp
public System.Guid Id { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.Classes.NodeEvent.JobId'></a>

## NodeEvent\.JobId Property

Gets the job concerned, or null when it is unknown\.

```csharp
public System.Nullable<System.Guid> JobId { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeEvent.NodeId'></a>

## NodeEvent\.NodeId Property

Gets the machine concerned, or null when it is unknown\.

```csharp
public System.Nullable<System.Guid> NodeId { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeEvent.ReadAt'></a>

## NodeEvent\.ReadAt Property

Gets the time it was read, or null when it is unknown\.

```csharp
public System.Nullable<System.DateTimeOffset> ReadAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeEvent.ResolvedAt'></a>

## NodeEvent\.ResolvedAt Property

Gets the time a decision was resolved, or null when it is unknown\.

```csharp
public System.Nullable<System.DateTimeOffset> ResolvedAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeEvent.Severity'></a>

## NodeEvent\.Severity Property

Gets how important the event is\.

```csharp
public DiGi.Node.Enums.NodeEventSeverity Severity { get; }
```

#### Property Value
[NodeEventSeverity](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeEventSeverity 'DiGi\.Node\.Enums\.NodeEventSeverity')

<a name='DiGi.Node.Classes.NodeEvent.Text'></a>

## NodeEvent\.Text Property

Gets the sentence about the event, or null when there is none\.

```csharp
public string? Text { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeEvent.Type'></a>

## NodeEvent\.Type Property

Gets what happened\.

```csharp
public DiGi.Node.Enums.NodeEventType Type { get; }
```

#### Property Value
[NodeEventType](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeEventType 'DiGi\.Node\.Enums\.NodeEventType')

<a name='DiGi.Node.Classes.NodeEventReadRequest'></a>

## NodeEventReadRequest Class

Marks events of the caller as read\.

```csharp
public class NodeEventReadRequest : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeEventReadRequest

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeEventReadRequest.NodeEventReadRequest(DiGi.Node.Classes.NodeEventReadRequest)'></a>

## NodeEventReadRequest\(NodeEventReadRequest\) Constructor

Initializes a new instance of the [NodeEventReadRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeEventReadRequest 'DiGi\.Node\.Classes\.NodeEventReadRequest') class as a copy of another instance\.

```csharp
public NodeEventReadRequest(DiGi.Node.Classes.NodeEventReadRequest? nodeEventReadRequest);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeEventReadRequest.NodeEventReadRequest(DiGi.Node.Classes.NodeEventReadRequest).nodeEventReadRequest'></a>

`nodeEventReadRequest` [NodeEventReadRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeEventReadRequest 'DiGi\.Node\.Classes\.NodeEventReadRequest')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeEventReadRequest.NodeEventReadRequest(System.Collections.Generic.IEnumerable_System.Guid_,System.Nullable_System.DateTimeOffset_)'></a>

## NodeEventReadRequest\(IEnumerable\<Guid\>, Nullable\<DateTimeOffset\>\) Constructor

Initializes a new instance of the [NodeEventReadRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeEventReadRequest 'DiGi\.Node\.Classes\.NodeEventReadRequest') class\.

```csharp
public NodeEventReadRequest(System.Collections.Generic.IEnumerable<System.Guid>? ids, System.Nullable<System.DateTimeOffset> upTo);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeEventReadRequest.NodeEventReadRequest(System.Collections.Generic.IEnumerable_System.Guid_,System.Nullable_System.DateTimeOffset_).ids'></a>

`ids` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The ids of the events, or null\.

<a name='DiGi.Node.Classes.NodeEventReadRequest.NodeEventReadRequest(System.Collections.Generic.IEnumerable_System.Guid_,System.Nullable_System.DateTimeOffset_).upTo'></a>

`upTo` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

Marks every event created up to this time, or null\.

<a name='DiGi.Node.Classes.NodeEventReadRequest.NodeEventReadRequest(System.Text.Json.Nodes.JsonObject)'></a>

## NodeEventReadRequest\(JsonObject\) Constructor

Initializes a new instance of the [NodeEventReadRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeEventReadRequest 'DiGi\.Node\.Classes\.NodeEventReadRequest') class from its JSON representation\.

```csharp
public NodeEventReadRequest(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeEventReadRequest.NodeEventReadRequest(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeEventReadRequest.Ids'></a>

## NodeEventReadRequest\.Ids Property

Gets the ids of the events, or null\.

```csharp
public System.Collections.Generic.List<System.Guid>? Ids { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.Classes.NodeEventReadRequest.UpTo'></a>

## NodeEventReadRequest\.UpTo Property

Gets the time up to which every event is marked as read, or null\.

```csharp
public System.Nullable<System.DateTimeOffset> UpTo { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeEventsResult'></a>

## NodeEventsResult Class

A page of events\.

```csharp
public class NodeEventsResult : DiGi.Core.Classes.SerializableResult, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableresult 'DiGi\.Core\.Classes\.SerializableResult') → NodeEventsResult

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeEventsResult.NodeEventsResult(DiGi.Node.Classes.NodeEventsResult)'></a>

## NodeEventsResult\(NodeEventsResult\) Constructor

Initializes a new instance of the [NodeEventsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeEventsResult 'DiGi\.Node\.Classes\.NodeEventsResult') class as a copy of another instance\.

```csharp
public NodeEventsResult(DiGi.Node.Classes.NodeEventsResult? nodeEventsResult);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeEventsResult.NodeEventsResult(DiGi.Node.Classes.NodeEventsResult).nodeEventsResult'></a>

`nodeEventsResult` [NodeEventsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeEventsResult 'DiGi\.Node\.Classes\.NodeEventsResult')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeEventsResult.NodeEventsResult(System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeEvent_,string,string)'></a>

## NodeEventsResult\(IEnumerable\<NodeEvent\>, string, string\) Constructor

Initializes a new instance of the [NodeEventsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeEventsResult 'DiGi\.Node\.Classes\.NodeEventsResult') class\.

```csharp
public NodeEventsResult(System.Collections.Generic.IEnumerable<DiGi.Node.Classes.NodeEvent>? nodeEvents, string? cursor, string? olderCursor=null);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeEventsResult.NodeEventsResult(System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeEvent_,string,string).nodeEvents'></a>

`nodeEvents` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[NodeEvent](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeEvent 'DiGi\.Node\.Classes\.NodeEvent')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The events\.

<a name='DiGi.Node.Classes.NodeEventsResult.NodeEventsResult(System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeEvent_,string,string).cursor'></a>

`cursor` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The value to ask for the events after these\.

<a name='DiGi.Node.Classes.NodeEventsResult.NodeEventsResult(System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeEvent_,string,string).olderCursor'></a>

`olderCursor` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The value to ask for the events before these, or null when there are none or the route does not page back\.

<a name='DiGi.Node.Classes.NodeEventsResult.NodeEventsResult(System.Text.Json.Nodes.JsonObject)'></a>

## NodeEventsResult\(JsonObject\) Constructor

Initializes a new instance of the [NodeEventsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeEventsResult 'DiGi\.Node\.Classes\.NodeEventsResult') class from its JSON representation\.

```csharp
public NodeEventsResult(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeEventsResult.NodeEventsResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeEventsResult.Cursor'></a>

## NodeEventsResult\.Cursor Property

Gets the value to ask for the events after these\.

```csharp
public string? Cursor { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeEventsResult.NodeEvents'></a>

## NodeEventsResult\.NodeEvents Property

Gets the events\.

```csharp
public System.Collections.Generic.List<DiGi.Node.Classes.NodeEvent>? NodeEvents { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeEvent](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeEvent 'DiGi\.Node\.Classes\.NodeEvent')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.Classes.NodeEventsResult.OlderCursor'></a>

## NodeEventsResult\.OlderCursor Property

Gets the value to ask for the events before these, as `before` of `GET node/user/events`, or null when there are none\. The events of a machine \(`GET node/events`\) are not paged back and carry none\.

```csharp
public string? OlderCursor { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeEventSummaryResult'></a>

## NodeEventSummaryResult Class

What the bell of the web page shows\.

```csharp
public class NodeEventSummaryResult : DiGi.Core.Classes.SerializableResult, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableresult 'DiGi\.Core\.Classes\.SerializableResult') → NodeEventSummaryResult

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeEventSummaryResult.NodeEventSummaryResult(DiGi.Node.Classes.NodeEventSummaryResult)'></a>

## NodeEventSummaryResult\(NodeEventSummaryResult\) Constructor

Initializes a new instance of the [NodeEventSummaryResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeEventSummaryResult 'DiGi\.Node\.Classes\.NodeEventSummaryResult') class as a copy of another instance\.

```csharp
public NodeEventSummaryResult(DiGi.Node.Classes.NodeEventSummaryResult? nodeEventSummaryResult);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeEventSummaryResult.NodeEventSummaryResult(DiGi.Node.Classes.NodeEventSummaryResult).nodeEventSummaryResult'></a>

`nodeEventSummaryResult` [NodeEventSummaryResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeEventSummaryResult 'DiGi\.Node\.Classes\.NodeEventSummaryResult')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeEventSummaryResult.NodeEventSummaryResult(int,bool,bool)'></a>

## NodeEventSummaryResult\(int, bool, bool\) Constructor

Initializes a new instance of the [NodeEventSummaryResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeEventSummaryResult 'DiGi\.Node\.Classes\.NodeEventSummaryResult') class\.

```csharp
public NodeEventSummaryResult(int unread, bool pinned, bool poll);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeEventSummaryResult.NodeEventSummaryResult(int,bool,bool).unread'></a>

`unread` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of unread warnings, decisions and security events\.

<a name='DiGi.Node.Classes.NodeEventSummaryResult.NodeEventSummaryResult(int,bool,bool).pinned'></a>

`pinned` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The answer whether a decision or security event is among them\.

<a name='DiGi.Node.Classes.NodeEventSummaryResult.NodeEventSummaryResult(int,bool,bool).poll'></a>

`poll` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The answer whether the page should keep asking\.

<a name='DiGi.Node.Classes.NodeEventSummaryResult.NodeEventSummaryResult(System.Text.Json.Nodes.JsonObject)'></a>

## NodeEventSummaryResult\(JsonObject\) Constructor

Initializes a new instance of the [NodeEventSummaryResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeEventSummaryResult 'DiGi\.Node\.Classes\.NodeEventSummaryResult') class from its JSON representation\.

```csharp
public NodeEventSummaryResult(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeEventSummaryResult.NodeEventSummaryResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeEventSummaryResult.Pinned'></a>

## NodeEventSummaryResult\.Pinned Property

Gets the answer whether a decision or security event is among them\.

```csharp
public bool Pinned { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.Classes.NodeEventSummaryResult.Poll'></a>

## NodeEventSummaryResult\.Poll Property

Gets the answer whether the page should keep asking\.

```csharp
public bool Poll { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.Classes.NodeEventSummaryResult.Unread'></a>

## NodeEventSummaryResult\.Unread Property

Gets the number of unread warnings, decisions and security events\.

```csharp
public int Unread { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Classes.NodeFitItem'></a>

## NodeFitItem Class

One requirement a machine does not meet\.

```csharp
public class NodeFitItem : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeFitItem

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeFitItem.NodeFitItem(DiGi.Node.Classes.NodeFitItem)'></a>

## NodeFitItem\(NodeFitItem\) Constructor

Initializes a new instance of the [NodeFitItem](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeFitItem 'DiGi\.Node\.Classes\.NodeFitItem') class as a copy of another instance\.

```csharp
public NodeFitItem(DiGi.Node.Classes.NodeFitItem? nodeFitItem);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeFitItem.NodeFitItem(DiGi.Node.Classes.NodeFitItem).nodeFitItem'></a>

`nodeFitItem` [NodeFitItem](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeFitItem 'DiGi\.Node\.Classes\.NodeFitItem')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeFitItem.NodeFitItem(string,bool,System.Nullable_long_,System.Nullable_long_,string)'></a>

## NodeFitItem\(string, bool, Nullable\<long\>, Nullable\<long\>, string\) Constructor

Initializes a new instance of the [NodeFitItem](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeFitItem 'DiGi\.Node\.Classes\.NodeFitItem') class\.

```csharp
public NodeFitItem(string? requirement, bool isMinimum, System.Nullable<long> requiredValue, System.Nullable<long> actualValue, string? message);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeFitItem.NodeFitItem(string,bool,System.Nullable_long_,System.Nullable_long_,string).requirement'></a>

`requirement` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the requirement, as in [MachineRequirement](DiGi.Node.Classes.md#DiGi.Node.Classes.MachineRequirement 'DiGi\.Node\.Classes\.MachineRequirement')\.

<a name='DiGi.Node.Classes.NodeFitItem.NodeFitItem(string,bool,System.Nullable_long_,System.Nullable_long_,string).isMinimum'></a>

`isMinimum` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The answer whether it is a minimum, not a recommendation\.

<a name='DiGi.Node.Classes.NodeFitItem.NodeFitItem(string,bool,System.Nullable_long_,System.Nullable_long_,string).requiredValue'></a>

`requiredValue` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The required value, or null when it is not a number\.

<a name='DiGi.Node.Classes.NodeFitItem.NodeFitItem(string,bool,System.Nullable_long_,System.Nullable_long_,string).actualValue'></a>

`actualValue` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The value of the machine, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodeFitItem.NodeFitItem(string,bool,System.Nullable_long_,System.Nullable_long_,string).message'></a>

`message` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The text for the user\.

<a name='DiGi.Node.Classes.NodeFitItem.NodeFitItem(System.Text.Json.Nodes.JsonObject)'></a>

## NodeFitItem\(JsonObject\) Constructor

Initializes a new instance of the [NodeFitItem](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeFitItem 'DiGi\.Node\.Classes\.NodeFitItem') class from its JSON representation\.

```csharp
public NodeFitItem(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeFitItem.NodeFitItem(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeFitItem.ActualValue'></a>

## NodeFitItem\.ActualValue Property

Gets the value of the machine, or null when it is unknown\.

```csharp
public System.Nullable<long> ActualValue { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeFitItem.IsMinimum'></a>

## NodeFitItem\.IsMinimum Property

Gets the answer whether it is a minimum, not a recommendation\.

```csharp
public bool IsMinimum { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.Classes.NodeFitItem.Message'></a>

## NodeFitItem\.Message Property

Gets the text for the user\.

```csharp
public string? Message { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeFitItem.RequiredValue'></a>

## NodeFitItem\.RequiredValue Property

Gets the required value, or null when it is not a number\.

```csharp
public System.Nullable<long> RequiredValue { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeFitItem.Requirement'></a>

## NodeFitItem\.Requirement Property

Gets the name of the requirement, as in [MachineRequirement](DiGi.Node.Classes.md#DiGi.Node.Classes.MachineRequirement 'DiGi\.Node\.Classes\.MachineRequirement')\.

```csharp
public string? Requirement { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeFitResult'></a>

## NodeFitResult Class

The verdict whether a machine can run a package, with everything it lacks\.

```csharp
public class NodeFitResult : DiGi.Core.Classes.SerializableResult, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableresult 'DiGi\.Core\.Classes\.SerializableResult') → NodeFitResult

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeFitResult.NodeFitResult(DiGi.Node.Classes.NodeFitResult)'></a>

## NodeFitResult\(NodeFitResult\) Constructor

Initializes a new instance of the [NodeFitResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeFitResult 'DiGi\.Node\.Classes\.NodeFitResult') class as a copy of another instance\.

```csharp
public NodeFitResult(DiGi.Node.Classes.NodeFitResult? nodeFitResult);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeFitResult.NodeFitResult(DiGi.Node.Classes.NodeFitResult).nodeFitResult'></a>

`nodeFitResult` [NodeFitResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeFitResult 'DiGi\.Node\.Classes\.NodeFitResult')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeFitResult.NodeFitResult(DiGi.Node.Enums.NodeFit,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeFitItem_)'></a>

## NodeFitResult\(NodeFit, IEnumerable\<NodeFitItem\>\) Constructor

Initializes a new instance of the [NodeFitResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeFitResult 'DiGi\.Node\.Classes\.NodeFitResult') class\.

```csharp
public NodeFitResult(DiGi.Node.Enums.NodeFit nodeFit, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.NodeFitItem>? nodeFitItems);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeFitResult.NodeFitResult(DiGi.Node.Enums.NodeFit,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeFitItem_).nodeFit'></a>

`nodeFit` [NodeFit](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeFit 'DiGi\.Node\.Enums\.NodeFit')

The verdict\.

<a name='DiGi.Node.Classes.NodeFitResult.NodeFitResult(DiGi.Node.Enums.NodeFit,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeFitItem_).nodeFitItems'></a>

`nodeFitItems` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[NodeFitItem](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeFitItem 'DiGi\.Node\.Classes\.NodeFitItem')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The unmet requirements, minimums first\.

<a name='DiGi.Node.Classes.NodeFitResult.NodeFitResult(System.Text.Json.Nodes.JsonObject)'></a>

## NodeFitResult\(JsonObject\) Constructor

Initializes a new instance of the [NodeFitResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeFitResult 'DiGi\.Node\.Classes\.NodeFitResult') class from its JSON representation\.

```csharp
public NodeFitResult(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeFitResult.NodeFitResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeFitResult.NodeFit'></a>

## NodeFitResult\.NodeFit Property

Gets the verdict\.

```csharp
public DiGi.Node.Enums.NodeFit NodeFit { get; }
```

#### Property Value
[NodeFit](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeFit 'DiGi\.Node\.Enums\.NodeFit')

<a name='DiGi.Node.Classes.NodeFitResult.NodeFitItems'></a>

## NodeFitResult\.NodeFitItems Property

Gets the unmet requirements, minimums first\.

```csharp
public System.Collections.Generic.List<DiGi.Node.Classes.NodeFitItem>? NodeFitItems { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeFitItem](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeFitItem 'DiGi\.Node\.Classes\.NodeFitItem')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.Classes.NodeHeartbeatRequest'></a>

## NodeHeartbeatRequest Class

The heartbeat of a machine\.

```csharp
public class NodeHeartbeatRequest : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeHeartbeatRequest

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.NodeHeartbeatRequest(DiGi.Node.Classes.NodeHeartbeatRequest)'></a>

## NodeHeartbeatRequest\(NodeHeartbeatRequest\) Constructor

Initializes a new instance of the [NodeHeartbeatRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeHeartbeatRequest 'DiGi\.Node\.Classes\.NodeHeartbeatRequest') class as a copy of another instance\.

```csharp
public NodeHeartbeatRequest(DiGi.Node.Classes.NodeHeartbeatRequest? nodeHeartbeatRequest);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.NodeHeartbeatRequest(DiGi.Node.Classes.NodeHeartbeatRequest).nodeHeartbeatRequest'></a>

`nodeHeartbeatRequest` [NodeHeartbeatRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeHeartbeatRequest 'DiGi\.Node\.Classes\.NodeHeartbeatRequest')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.NodeHeartbeatRequest(string,string,string,System.Nullable_int_,string,string,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,System.Nullable_bool_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeHeldJob_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_int_,string,DiGi.Node.Classes.NodeSpecification,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,DiGi.Node.Classes.NodeHeartbeatSettings)'></a>

## NodeHeartbeatRequest\(string, string, string, Nullable\<int\>, string, string, NodeState, NodeBusyReason, Nullable\<bool\>, IEnumerable\<NodeHeldJob\>, NodeBudget, Nullable\<int\>, Nullable\<int\>, string, NodeSpecification, Nullable\<bool\>, Nullable\<int\>, Nullable\<int\>, NodeHeartbeatSettings\) Constructor

Initializes a new instance of the [NodeHeartbeatRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeHeartbeatRequest 'DiGi\.Node\.Classes\.NodeHeartbeatRequest') class\.

```csharp
public NodeHeartbeatRequest(string? appVersion, string? workerVersion, string? runtimeVersion, System.Nullable<int> runtimeApi, string? machineName, string? displayName, DiGi.Node.Enums.NodeState state, DiGi.Node.Enums.NodeBusyReason busyReason, System.Nullable<bool> sandboxOk, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.NodeHeldJob>? nodeHeldJobs, DiGi.Node.Classes.NodeBudget? budget, System.Nullable<int> availableMemoryMiB, System.Nullable<int> cpuPercent, string? specificationHash, DiGi.Node.Classes.NodeSpecification? specification, System.Nullable<bool> onBattery, System.Nullable<int> downKbps, System.Nullable<int> rttMs, DiGi.Node.Classes.NodeHeartbeatSettings? settings);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.NodeHeartbeatRequest(string,string,string,System.Nullable_int_,string,string,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,System.Nullable_bool_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeHeldJob_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_int_,string,DiGi.Node.Classes.NodeSpecification,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,DiGi.Node.Classes.NodeHeartbeatSettings).appVersion'></a>

`appVersion` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version of the tray application\.

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.NodeHeartbeatRequest(string,string,string,System.Nullable_int_,string,string,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,System.Nullable_bool_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeHeldJob_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_int_,string,DiGi.Node.Classes.NodeSpecification,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,DiGi.Node.Classes.NodeHeartbeatSettings).workerVersion'></a>

`workerVersion` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version of the worker\.

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.NodeHeartbeatRequest(string,string,string,System.Nullable_int_,string,string,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,System.Nullable_bool_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeHeldJob_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_int_,string,DiGi.Node.Classes.NodeSpecification,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,DiGi.Node.Classes.NodeHeartbeatSettings).runtimeVersion'></a>

`runtimeVersion` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version of the \.NET runtime\.

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.NodeHeartbeatRequest(string,string,string,System.Nullable_int_,string,string,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,System.Nullable_bool_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeHeldJob_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_int_,string,DiGi.Node.Classes.NodeSpecification,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,DiGi.Node.Classes.NodeHeartbeatSettings).runtimeApi'></a>

`runtimeApi` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The version of the runtime interface packages are loaded against\.

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.NodeHeartbeatRequest(string,string,string,System.Nullable_int_,string,string,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,System.Nullable_bool_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeHeldJob_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_int_,string,DiGi.Node.Classes.NodeSpecification,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,DiGi.Node.Classes.NodeHeartbeatSettings).machineName'></a>

`machineName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the computer\.

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.NodeHeartbeatRequest(string,string,string,System.Nullable_int_,string,string,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,System.Nullable_bool_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeHeldJob_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_int_,string,DiGi.Node.Classes.NodeSpecification,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,DiGi.Node.Classes.NodeHeartbeatSettings).displayName'></a>

`displayName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name the user gave the machine, or null\.

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.NodeHeartbeatRequest(string,string,string,System.Nullable_int_,string,string,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,System.Nullable_bool_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeHeldJob_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_int_,string,DiGi.Node.Classes.NodeSpecification,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,DiGi.Node.Classes.NodeHeartbeatSettings).state'></a>

`state` [NodeState](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeState 'DiGi\.Node\.Enums\.NodeState')

The state of the machine in its own view\.

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.NodeHeartbeatRequest(string,string,string,System.Nullable_int_,string,string,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,System.Nullable_bool_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeHeldJob_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_int_,string,DiGi.Node.Classes.NodeSpecification,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,DiGi.Node.Classes.NodeHeartbeatSettings).busyReason'></a>

`busyReason` [NodeBusyReason](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeBusyReason 'DiGi\.Node\.Enums\.NodeBusyReason')

The reason a busy machine claims nothing\.

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.NodeHeartbeatRequest(string,string,string,System.Nullable_int_,string,string,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,System.Nullable_bool_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeHeldJob_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_int_,string,DiGi.Node.Classes.NodeSpecification,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,DiGi.Node.Classes.NodeHeartbeatSettings).sandboxOk'></a>

`sandboxOk` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The result of the last sandbox check\.

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.NodeHeartbeatRequest(string,string,string,System.Nullable_int_,string,string,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,System.Nullable_bool_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeHeldJob_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_int_,string,DiGi.Node.Classes.NodeSpecification,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,DiGi.Node.Classes.NodeHeartbeatSettings).nodeHeldJobs'></a>

`nodeHeldJobs` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[NodeHeldJob](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeHeldJob 'DiGi\.Node\.Classes\.NodeHeldJob')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The jobs the machine holds\.

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.NodeHeartbeatRequest(string,string,string,System.Nullable_int_,string,string,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,System.Nullable_bool_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeHeldJob_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_int_,string,DiGi.Node.Classes.NodeSpecification,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,DiGi.Node.Classes.NodeHeartbeatSettings).budget'></a>

`budget` [NodeBudget](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeBudget 'DiGi\.Node\.Classes\.NodeBudget')

The machine budget from the tray settings\.

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.NodeHeartbeatRequest(string,string,string,System.Nullable_int_,string,string,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,System.Nullable_bool_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeHeldJob_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_int_,string,DiGi.Node.Classes.NodeSpecification,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,DiGi.Node.Classes.NodeHeartbeatSettings).availableMemoryMiB'></a>

`availableMemoryMiB` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The free physical memory in MiB\.

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.NodeHeartbeatRequest(string,string,string,System.Nullable_int_,string,string,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,System.Nullable_bool_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeHeldJob_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_int_,string,DiGi.Node.Classes.NodeSpecification,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,DiGi.Node.Classes.NodeHeartbeatSettings).cpuPercent'></a>

`cpuPercent` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The processor use of the whole machine in percent\.

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.NodeHeartbeatRequest(string,string,string,System.Nullable_int_,string,string,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,System.Nullable_bool_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeHeldJob_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_int_,string,DiGi.Node.Classes.NodeSpecification,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,DiGi.Node.Classes.NodeHeartbeatSettings).specificationHash'></a>

`specificationHash` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The hash of the current specification\.

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.NodeHeartbeatRequest(string,string,string,System.Nullable_int_,string,string,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,System.Nullable_bool_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeHeldJob_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_int_,string,DiGi.Node.Classes.NodeSpecification,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,DiGi.Node.Classes.NodeHeartbeatSettings).specification'></a>

`specification` [NodeSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSpecification 'DiGi\.Node\.Classes\.NodeSpecification')

The specification, only when its hash changed or the server asked\.

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.NodeHeartbeatRequest(string,string,string,System.Nullable_int_,string,string,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,System.Nullable_bool_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeHeldJob_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_int_,string,DiGi.Node.Classes.NodeSpecification,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,DiGi.Node.Classes.NodeHeartbeatSettings).onBattery'></a>

`onBattery` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The answer whether the machine runs on battery\.

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.NodeHeartbeatRequest(string,string,string,System.Nullable_int_,string,string,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,System.Nullable_bool_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeHeldJob_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_int_,string,DiGi.Node.Classes.NodeSpecification,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,DiGi.Node.Classes.NodeHeartbeatSettings).downKbps'></a>

`downKbps` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The measured download speed in kbit/s\.

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.NodeHeartbeatRequest(string,string,string,System.Nullable_int_,string,string,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,System.Nullable_bool_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeHeldJob_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_int_,string,DiGi.Node.Classes.NodeSpecification,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,DiGi.Node.Classes.NodeHeartbeatSettings).rttMs'></a>

`rttMs` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The measured round trip in milliseconds\.

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.NodeHeartbeatRequest(string,string,string,System.Nullable_int_,string,string,DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,System.Nullable_bool_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeHeldJob_,DiGi.Node.Classes.NodeBudget,System.Nullable_int_,System.Nullable_int_,string,DiGi.Node.Classes.NodeSpecification,System.Nullable_bool_,System.Nullable_int_,System.Nullable_int_,DiGi.Node.Classes.NodeHeartbeatSettings).settings'></a>

`settings` [NodeHeartbeatSettings](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeHeartbeatSettings 'DiGi\.Node\.Classes\.NodeHeartbeatSettings')

The local settings of the tray\.

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.NodeHeartbeatRequest(System.Text.Json.Nodes.JsonObject)'></a>

## NodeHeartbeatRequest\(JsonObject\) Constructor

Initializes a new instance of the [NodeHeartbeatRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeHeartbeatRequest 'DiGi\.Node\.Classes\.NodeHeartbeatRequest') class from its JSON representation\.

```csharp
public NodeHeartbeatRequest(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.NodeHeartbeatRequest(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.AppVersion'></a>

## NodeHeartbeatRequest\.AppVersion Property

Gets the version of the tray application\.

```csharp
public string? AppVersion { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.AvailableMemoryMiB'></a>

## NodeHeartbeatRequest\.AvailableMemoryMiB Property

Gets the free physical memory in MiB\.

```csharp
public System.Nullable<int> AvailableMemoryMiB { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.Budget'></a>

## NodeHeartbeatRequest\.Budget Property

Gets the machine budget from the tray settings\.

```csharp
public DiGi.Node.Classes.NodeBudget? Budget { get; }
```

#### Property Value
[NodeBudget](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeBudget 'DiGi\.Node\.Classes\.NodeBudget')

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.BusyReason'></a>

## NodeHeartbeatRequest\.BusyReason Property

Gets the reason a busy machine claims nothing\.

```csharp
public DiGi.Node.Enums.NodeBusyReason BusyReason { get; }
```

#### Property Value
[NodeBusyReason](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeBusyReason 'DiGi\.Node\.Enums\.NodeBusyReason')

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.CpuPercent'></a>

## NodeHeartbeatRequest\.CpuPercent Property

Gets the processor use of the whole machine in percent\.

```csharp
public System.Nullable<int> CpuPercent { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.DisplayName'></a>

## NodeHeartbeatRequest\.DisplayName Property

Gets the name the user gave the machine, or null\.

```csharp
public string? DisplayName { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.DownKbps'></a>

## NodeHeartbeatRequest\.DownKbps Property

Gets the measured download speed in kbit/s\.

```csharp
public System.Nullable<int> DownKbps { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.MachineName'></a>

## NodeHeartbeatRequest\.MachineName Property

Gets the name of the computer\.

```csharp
public string? MachineName { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.NodeHeldJobs'></a>

## NodeHeartbeatRequest\.NodeHeldJobs Property

Gets the jobs the machine holds\.

```csharp
public System.Collections.Generic.List<DiGi.Node.Classes.NodeHeldJob>? NodeHeldJobs { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeHeldJob](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeHeldJob 'DiGi\.Node\.Classes\.NodeHeldJob')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.OnBattery'></a>

## NodeHeartbeatRequest\.OnBattery Property

Gets the answer whether the machine runs on battery\.

```csharp
public System.Nullable<bool> OnBattery { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.RttMs'></a>

## NodeHeartbeatRequest\.RttMs Property

Gets the measured round trip in milliseconds\.

```csharp
public System.Nullable<int> RttMs { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.RuntimeApi'></a>

## NodeHeartbeatRequest\.RuntimeApi Property

Gets the version of the runtime interface packages are loaded against\.

```csharp
public System.Nullable<int> RuntimeApi { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.RuntimeVersion'></a>

## NodeHeartbeatRequest\.RuntimeVersion Property

Gets the version of the \.NET runtime\.

```csharp
public string? RuntimeVersion { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.SandboxOk'></a>

## NodeHeartbeatRequest\.SandboxOk Property

Gets the result of the last sandbox check\.

```csharp
public System.Nullable<bool> SandboxOk { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.Settings'></a>

## NodeHeartbeatRequest\.Settings Property

Gets the local settings of the tray\.

```csharp
public DiGi.Node.Classes.NodeHeartbeatSettings? Settings { get; }
```

#### Property Value
[NodeHeartbeatSettings](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeHeartbeatSettings 'DiGi\.Node\.Classes\.NodeHeartbeatSettings')

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.Specification'></a>

## NodeHeartbeatRequest\.Specification Property

Gets the specification, only when its hash changed or the server asked\.

```csharp
public DiGi.Node.Classes.NodeSpecification? Specification { get; }
```

#### Property Value
[NodeSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSpecification 'DiGi\.Node\.Classes\.NodeSpecification')

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.SpecificationHash'></a>

## NodeHeartbeatRequest\.SpecificationHash Property

Gets the hash of the current specification\.

```csharp
public string? SpecificationHash { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.State'></a>

## NodeHeartbeatRequest\.State Property

Gets the state of the machine in its own view\.

```csharp
public DiGi.Node.Enums.NodeState State { get; }
```

#### Property Value
[NodeState](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeState 'DiGi\.Node\.Enums\.NodeState')

<a name='DiGi.Node.Classes.NodeHeartbeatRequest.WorkerVersion'></a>

## NodeHeartbeatRequest\.WorkerVersion Property

Gets the version of the worker\.

```csharp
public string? WorkerVersion { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeHeartbeatResult'></a>

## NodeHeartbeatResult Class

The answer to a heartbeat\.

```csharp
public class NodeHeartbeatResult : DiGi.Core.Classes.SerializableResult, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableresult 'DiGi\.Core\.Classes\.SerializableResult') → NodeHeartbeatResult

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeHeartbeatResult.NodeHeartbeatResult(bool,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeJobCancellation_,string,string,System.Nullable_int_,string,System.Nullable_System.DateTimeOffset_,string,int,int,string,int,long,long,int,int,int,bool,bool,string)'></a>

## NodeHeartbeatResult\(bool, IEnumerable\<NodeJobCancellation\>, string, string, Nullable\<int\>, string, Nullable\<DateTimeOffset\>, string, int, int, string, int, long, long, int, int, int, bool, bool, string\) Constructor

Initializes a new instance of the [NodeHeartbeatResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeHeartbeatResult 'DiGi\.Node\.Classes\.NodeHeartbeatResult') class\.

```csharp
public NodeHeartbeatResult(bool jobAvailable, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.NodeJobCancellation>? nodeJobCancellations, string? minimumVersion, string? latestVersion, System.Nullable<int> minimumWindowsBuild, string? nextMinimumVersion, System.Nullable<System.DateTimeOffset> nextMinimumVersionAt, string? problemReportAddress, int nextHeartbeatSeconds, int maxWaitSeconds, string? displayName, int keyListSerial, long accessSerial, long eventSerial, int leaseSeconds, int resumeWindowSeconds, int resumeLimitSeconds, bool specificationRequested, bool consentRequested, string? code);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeHeartbeatResult.NodeHeartbeatResult(bool,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeJobCancellation_,string,string,System.Nullable_int_,string,System.Nullable_System.DateTimeOffset_,string,int,int,string,int,long,long,int,int,int,bool,bool,string).jobAvailable'></a>

`jobAvailable` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The answer whether there is a job the machine could claim\.

<a name='DiGi.Node.Classes.NodeHeartbeatResult.NodeHeartbeatResult(bool,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeJobCancellation_,string,string,System.Nullable_int_,string,System.Nullable_System.DateTimeOffset_,string,int,int,string,int,long,long,int,int,int,bool,bool,string).nodeJobCancellations'></a>

`nodeJobCancellations` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[NodeJobCancellation](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobCancellation 'DiGi\.Node\.Classes\.NodeJobCancellation')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The jobs the machine must stop\.

<a name='DiGi.Node.Classes.NodeHeartbeatResult.NodeHeartbeatResult(bool,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeJobCancellation_,string,string,System.Nullable_int_,string,System.Nullable_System.DateTimeOffset_,string,int,int,string,int,long,long,int,int,int,bool,bool,string).minimumVersion'></a>

`minimumVersion` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The lowest tray version that gets jobs\.

<a name='DiGi.Node.Classes.NodeHeartbeatResult.NodeHeartbeatResult(bool,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeJobCancellation_,string,string,System.Nullable_int_,string,System.Nullable_System.DateTimeOffset_,string,int,int,string,int,long,long,int,int,int,bool,bool,string).latestVersion'></a>

`latestVersion` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The newest released tray version\.

<a name='DiGi.Node.Classes.NodeHeartbeatResult.NodeHeartbeatResult(bool,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeJobCancellation_,string,string,System.Nullable_int_,string,System.Nullable_System.DateTimeOffset_,string,int,int,string,int,long,long,int,int,int,bool,bool,string).minimumWindowsBuild'></a>

`minimumWindowsBuild` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The lowest Windows build that gets jobs\.

<a name='DiGi.Node.Classes.NodeHeartbeatResult.NodeHeartbeatResult(bool,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeJobCancellation_,string,string,System.Nullable_int_,string,System.Nullable_System.DateTimeOffset_,string,int,int,string,int,long,long,int,int,int,bool,bool,string).nextMinimumVersion'></a>

`nextMinimumVersion` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The announced next minimum version\.

<a name='DiGi.Node.Classes.NodeHeartbeatResult.NodeHeartbeatResult(bool,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeJobCancellation_,string,string,System.Nullable_int_,string,System.Nullable_System.DateTimeOffset_,string,int,int,string,int,long,long,int,int,int,bool,bool,string).nextMinimumVersionAt'></a>

`nextMinimumVersionAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The time the next minimum version applies\.

<a name='DiGi.Node.Classes.NodeHeartbeatResult.NodeHeartbeatResult(bool,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeJobCancellation_,string,string,System.Nullable_int_,string,System.Nullable_System.DateTimeOffset_,string,int,int,string,int,long,long,int,int,int,bool,bool,string).problemReportAddress'></a>

`problemReportAddress` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Where problems are reported\.

<a name='DiGi.Node.Classes.NodeHeartbeatResult.NodeHeartbeatResult(bool,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeJobCancellation_,string,string,System.Nullable_int_,string,System.Nullable_System.DateTimeOffset_,string,int,int,string,int,long,long,int,int,int,bool,bool,string).nextHeartbeatSeconds'></a>

`nextHeartbeatSeconds` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of seconds to the next heartbeat of an idle machine\.

<a name='DiGi.Node.Classes.NodeHeartbeatResult.NodeHeartbeatResult(bool,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeJobCancellation_,string,string,System.Nullable_int_,string,System.Nullable_System.DateTimeOffset_,string,int,int,string,int,long,long,int,int,int,bool,bool,string).maxWaitSeconds'></a>

`maxWaitSeconds` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The longest time a heartbeat may be held, zero to poll\.

<a name='DiGi.Node.Classes.NodeHeartbeatResult.NodeHeartbeatResult(bool,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeJobCancellation_,string,string,System.Nullable_int_,string,System.Nullable_System.DateTimeOffset_,string,int,int,string,int,long,long,int,int,int,bool,bool,string).displayName'></a>

`displayName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the machine as the server holds it\.

<a name='DiGi.Node.Classes.NodeHeartbeatResult.NodeHeartbeatResult(bool,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeJobCancellation_,string,string,System.Nullable_int_,string,System.Nullable_System.DateTimeOffset_,string,int,int,string,int,long,long,int,int,int,bool,bool,string).keyListSerial'></a>

`keyListSerial` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The serial of the current server key list\.

<a name='DiGi.Node.Classes.NodeHeartbeatResult.NodeHeartbeatResult(bool,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeJobCancellation_,string,string,System.Nullable_int_,string,System.Nullable_System.DateTimeOffset_,string,int,int,string,int,long,long,int,int,int,bool,bool,string).accessSerial'></a>

`accessSerial` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The serial of the access grants of the machine\.

<a name='DiGi.Node.Classes.NodeHeartbeatResult.NodeHeartbeatResult(bool,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeJobCancellation_,string,string,System.Nullable_int_,string,System.Nullable_System.DateTimeOffset_,string,int,int,string,int,long,long,int,int,int,bool,bool,string).eventSerial'></a>

`eventSerial` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The serial of the events about the machine\.

<a name='DiGi.Node.Classes.NodeHeartbeatResult.NodeHeartbeatResult(bool,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeJobCancellation_,string,string,System.Nullable_int_,string,System.Nullable_System.DateTimeOffset_,string,int,int,string,int,long,long,int,int,int,bool,bool,string).leaseSeconds'></a>

`leaseSeconds` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of seconds a claim stays valid without progress\.

<a name='DiGi.Node.Classes.NodeHeartbeatResult.NodeHeartbeatResult(bool,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeJobCancellation_,string,string,System.Nullable_int_,string,System.Nullable_System.DateTimeOffset_,string,int,int,string,int,long,long,int,int,int,bool,bool,string).resumeWindowSeconds'></a>

`resumeWindowSeconds` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of seconds an interrupted job waits for its machine only\.

<a name='DiGi.Node.Classes.NodeHeartbeatResult.NodeHeartbeatResult(bool,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeJobCancellation_,string,string,System.Nullable_int_,string,System.Nullable_System.DateTimeOffset_,string,int,int,string,int,long,long,int,int,int,bool,bool,string).resumeLimitSeconds'></a>

`resumeLimitSeconds` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of seconds after which an interrupted job cannot be resumed\.

<a name='DiGi.Node.Classes.NodeHeartbeatResult.NodeHeartbeatResult(bool,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeJobCancellation_,string,string,System.Nullable_int_,string,System.Nullable_System.DateTimeOffset_,string,int,int,string,int,long,long,int,int,int,bool,bool,string).specificationRequested'></a>

`specificationRequested` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The answer whether the server asks for the specification\.

<a name='DiGi.Node.Classes.NodeHeartbeatResult.NodeHeartbeatResult(bool,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeJobCancellation_,string,string,System.Nullable_int_,string,System.Nullable_System.DateTimeOffset_,string,int,int,string,int,long,long,int,int,int,bool,bool,string).consentRequested'></a>

`consentRequested` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The answer whether the server asks for the signed consent again\.

<a name='DiGi.Node.Classes.NodeHeartbeatResult.NodeHeartbeatResult(bool,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeJobCancellation_,string,string,System.Nullable_int_,string,System.Nullable_System.DateTimeOffset_,string,int,int,string,int,long,long,int,int,int,bool,bool,string).code'></a>

`code` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The reason no job is given, for example that the node service is disabled, or null\.

<a name='DiGi.Node.Classes.NodeHeartbeatResult.NodeHeartbeatResult(DiGi.Node.Classes.NodeHeartbeatResult)'></a>

## NodeHeartbeatResult\(NodeHeartbeatResult\) Constructor

Initializes a new instance of the [NodeHeartbeatResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeHeartbeatResult 'DiGi\.Node\.Classes\.NodeHeartbeatResult') class as a copy of another instance\.

```csharp
public NodeHeartbeatResult(DiGi.Node.Classes.NodeHeartbeatResult? nodeHeartbeatResult);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeHeartbeatResult.NodeHeartbeatResult(DiGi.Node.Classes.NodeHeartbeatResult).nodeHeartbeatResult'></a>

`nodeHeartbeatResult` [NodeHeartbeatResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeHeartbeatResult 'DiGi\.Node\.Classes\.NodeHeartbeatResult')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeHeartbeatResult.NodeHeartbeatResult(System.Text.Json.Nodes.JsonObject)'></a>

## NodeHeartbeatResult\(JsonObject\) Constructor

Initializes a new instance of the [NodeHeartbeatResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeHeartbeatResult 'DiGi\.Node\.Classes\.NodeHeartbeatResult') class from its JSON representation\.

```csharp
public NodeHeartbeatResult(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeHeartbeatResult.NodeHeartbeatResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeHeartbeatResult.AccessSerial'></a>

## NodeHeartbeatResult\.AccessSerial Property

Gets the serial of the access grants of the machine\.

```csharp
public long AccessSerial { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Node.Classes.NodeHeartbeatResult.Code'></a>

## NodeHeartbeatResult\.Code Property

Gets the reason no job is given, for example that the node service is disabled, or null\.

```csharp
public string? Code { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeHeartbeatResult.ConsentRequested'></a>

## NodeHeartbeatResult\.ConsentRequested Property

Gets the answer whether the server asks for the signed consent again\.

```csharp
public bool ConsentRequested { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.Classes.NodeHeartbeatResult.DisplayName'></a>

## NodeHeartbeatResult\.DisplayName Property

Gets the name of the machine as the server holds it\.

```csharp
public string? DisplayName { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeHeartbeatResult.EventSerial'></a>

## NodeHeartbeatResult\.EventSerial Property

Gets the serial of the events about the machine\.

```csharp
public long EventSerial { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Node.Classes.NodeHeartbeatResult.JobAvailable'></a>

## NodeHeartbeatResult\.JobAvailable Property

Gets the answer whether there is a job the machine could claim\.

```csharp
public bool JobAvailable { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.Classes.NodeHeartbeatResult.KeyListSerial'></a>

## NodeHeartbeatResult\.KeyListSerial Property

Gets the serial of the current server key list\.

```csharp
public int KeyListSerial { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Classes.NodeHeartbeatResult.LatestVersion'></a>

## NodeHeartbeatResult\.LatestVersion Property

Gets the newest released tray version\.

```csharp
public string? LatestVersion { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeHeartbeatResult.LeaseSeconds'></a>

## NodeHeartbeatResult\.LeaseSeconds Property

Gets the number of seconds a claim stays valid without progress\.

```csharp
public int LeaseSeconds { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Classes.NodeHeartbeatResult.MaxWaitSeconds'></a>

## NodeHeartbeatResult\.MaxWaitSeconds Property

Gets the longest time a heartbeat may be held, zero to poll\.

```csharp
public int MaxWaitSeconds { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Classes.NodeHeartbeatResult.MinimumVersion'></a>

## NodeHeartbeatResult\.MinimumVersion Property

Gets the lowest tray version that gets jobs\.

```csharp
public string? MinimumVersion { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeHeartbeatResult.MinimumWindowsBuild'></a>

## NodeHeartbeatResult\.MinimumWindowsBuild Property

Gets the lowest Windows build that gets jobs\.

```csharp
public System.Nullable<int> MinimumWindowsBuild { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeHeartbeatResult.NextHeartbeatSeconds'></a>

## NodeHeartbeatResult\.NextHeartbeatSeconds Property

Gets the number of seconds to the next heartbeat of an idle machine\.

```csharp
public int NextHeartbeatSeconds { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Classes.NodeHeartbeatResult.NextMinimumVersion'></a>

## NodeHeartbeatResult\.NextMinimumVersion Property

Gets the announced next minimum version\.

```csharp
public string? NextMinimumVersion { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeHeartbeatResult.NextMinimumVersionAt'></a>

## NodeHeartbeatResult\.NextMinimumVersionAt Property

Gets the time the next minimum version applies\.

```csharp
public System.Nullable<System.DateTimeOffset> NextMinimumVersionAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeHeartbeatResult.NodeJobCancellations'></a>

## NodeHeartbeatResult\.NodeJobCancellations Property

Gets the jobs the machine must stop\.

```csharp
public System.Collections.Generic.List<DiGi.Node.Classes.NodeJobCancellation>? NodeJobCancellations { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeJobCancellation](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobCancellation 'DiGi\.Node\.Classes\.NodeJobCancellation')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.Classes.NodeHeartbeatResult.ProblemReportAddress'></a>

## NodeHeartbeatResult\.ProblemReportAddress Property

Gets where problems are reported\.

```csharp
public string? ProblemReportAddress { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeHeartbeatResult.ResumeLimitSeconds'></a>

## NodeHeartbeatResult\.ResumeLimitSeconds Property

Gets the number of seconds after which an interrupted job cannot be resumed\.

```csharp
public int ResumeLimitSeconds { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Classes.NodeHeartbeatResult.ResumeWindowSeconds'></a>

## NodeHeartbeatResult\.ResumeWindowSeconds Property

Gets the number of seconds an interrupted job waits for its machine only\.

```csharp
public int ResumeWindowSeconds { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Classes.NodeHeartbeatResult.SpecificationRequested'></a>

## NodeHeartbeatResult\.SpecificationRequested Property

Gets the answer whether the server asks for the specification\.

```csharp
public bool SpecificationRequested { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.Classes.NodeHeartbeatSettings'></a>

## NodeHeartbeatSettings Class

The local settings of the tray, sent with a heartbeat\.

```csharp
public class NodeHeartbeatSettings : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeHeartbeatSettings

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeHeartbeatSettings.NodeHeartbeatSettings(DiGi.Node.Classes.NodeHeartbeatSettings)'></a>

## NodeHeartbeatSettings\(NodeHeartbeatSettings\) Constructor

Initializes a new instance of the [NodeHeartbeatSettings](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeHeartbeatSettings 'DiGi\.Node\.Classes\.NodeHeartbeatSettings') class as a copy of another instance\.

```csharp
public NodeHeartbeatSettings(DiGi.Node.Classes.NodeHeartbeatSettings? nodeHeartbeatSettings);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeHeartbeatSettings.NodeHeartbeatSettings(DiGi.Node.Classes.NodeHeartbeatSettings).nodeHeartbeatSettings'></a>

`nodeHeartbeatSettings` [NodeHeartbeatSettings](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeHeartbeatSettings 'DiGi\.Node\.Classes\.NodeHeartbeatSettings')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeHeartbeatSettings.NodeHeartbeatSettings(System.Nullable_int_,System.Nullable_int_,bool,bool,bool,bool)'></a>

## NodeHeartbeatSettings\(Nullable\<int\>, Nullable\<int\>, bool, bool, bool, bool\) Constructor

Initializes a new instance of the [NodeHeartbeatSettings](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeHeartbeatSettings 'DiGi\.Node\.Classes\.NodeHeartbeatSettings') class\.

```csharp
public NodeHeartbeatSettings(System.Nullable<int> maxCpuPercent, System.Nullable<int> maxMemoryPercent, bool onlyWhenIdle, bool runOnBattery, bool acceptSharedJobs, bool ownerJobsFirst);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeHeartbeatSettings.NodeHeartbeatSettings(System.Nullable_int_,System.Nullable_int_,bool,bool,bool,bool).maxCpuPercent'></a>

`maxCpuPercent` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The largest share of the processor jobs may use in percent, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodeHeartbeatSettings.NodeHeartbeatSettings(System.Nullable_int_,System.Nullable_int_,bool,bool,bool,bool).maxMemoryPercent'></a>

`maxMemoryPercent` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The largest share of the memory jobs may use in percent, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodeHeartbeatSettings.NodeHeartbeatSettings(System.Nullable_int_,System.Nullable_int_,bool,bool,bool,bool).onlyWhenIdle'></a>

`onlyWhenIdle` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether jobs run only while nobody uses the PC\.

<a name='DiGi.Node.Classes.NodeHeartbeatSettings.NodeHeartbeatSettings(System.Nullable_int_,System.Nullable_int_,bool,bool,bool,bool).runOnBattery'></a>

`runOnBattery` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether jobs run on battery\.

<a name='DiGi.Node.Classes.NodeHeartbeatSettings.NodeHeartbeatSettings(System.Nullable_int_,System.Nullable_int_,bool,bool,bool,bool).acceptSharedJobs'></a>

`acceptSharedJobs` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether jobs of other accounts are taken; in a heartbeat it can only switch sharing off\.

<a name='DiGi.Node.Classes.NodeHeartbeatSettings.NodeHeartbeatSettings(System.Nullable_int_,System.Nullable_int_,bool,bool,bool,bool).ownerJobsFirst'></a>

`ownerJobsFirst` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether jobs of the owner go first\.

<a name='DiGi.Node.Classes.NodeHeartbeatSettings.NodeHeartbeatSettings(System.Text.Json.Nodes.JsonObject)'></a>

## NodeHeartbeatSettings\(JsonObject\) Constructor

Initializes a new instance of the [NodeHeartbeatSettings](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeHeartbeatSettings 'DiGi\.Node\.Classes\.NodeHeartbeatSettings') class from its JSON representation\.

```csharp
public NodeHeartbeatSettings(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeHeartbeatSettings.NodeHeartbeatSettings(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeHeartbeatSettings.AcceptSharedJobs'></a>

## NodeHeartbeatSettings\.AcceptSharedJobs Property

Gets whether jobs of other accounts are taken; in a heartbeat it can only switch sharing off\.

```csharp
public bool AcceptSharedJobs { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.Classes.NodeHeartbeatSettings.MaxCpuPercent'></a>

## NodeHeartbeatSettings\.MaxCpuPercent Property

Gets the largest share of the processor jobs may use in percent, or null when it is unknown\.

```csharp
public System.Nullable<int> MaxCpuPercent { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeHeartbeatSettings.MaxMemoryPercent'></a>

## NodeHeartbeatSettings\.MaxMemoryPercent Property

Gets the largest share of the memory jobs may use in percent, or null when it is unknown\.

```csharp
public System.Nullable<int> MaxMemoryPercent { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeHeartbeatSettings.OnlyWhenIdle'></a>

## NodeHeartbeatSettings\.OnlyWhenIdle Property

Gets whether jobs run only while nobody uses the PC\.

```csharp
public bool OnlyWhenIdle { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.Classes.NodeHeartbeatSettings.OwnerJobsFirst'></a>

## NodeHeartbeatSettings\.OwnerJobsFirst Property

Gets whether jobs of the owner go first\.

```csharp
public bool OwnerJobsFirst { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.Classes.NodeHeartbeatSettings.RunOnBattery'></a>

## NodeHeartbeatSettings\.RunOnBattery Property

Gets whether jobs run on battery\.

```csharp
public bool RunOnBattery { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.Classes.NodeHeldJob'></a>

## NodeHeldJob Class

A job a machine holds, named in its heartbeat\.

```csharp
public class NodeHeldJob : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeHeldJob

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeHeldJob.NodeHeldJob(DiGi.Node.Classes.NodeHeldJob)'></a>

## NodeHeldJob\(NodeHeldJob\) Constructor

Initializes a new instance of the [NodeHeldJob](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeHeldJob 'DiGi\.Node\.Classes\.NodeHeldJob') class as a copy of another instance\.

```csharp
public NodeHeldJob(DiGi.Node.Classes.NodeHeldJob? nodeHeldJob);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeHeldJob.NodeHeldJob(DiGi.Node.Classes.NodeHeldJob).nodeHeldJob'></a>

`nodeHeldJob` [NodeHeldJob](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeHeldJob 'DiGi\.Node\.Classes\.NodeHeldJob')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeHeldJob.NodeHeldJob(System.Guid,System.Guid)'></a>

## NodeHeldJob\(Guid, Guid\) Constructor

Initializes a new instance of the [NodeHeldJob](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeHeldJob 'DiGi\.Node\.Classes\.NodeHeldJob') class\.

```csharp
public NodeHeldJob(System.Guid jobId, System.Guid claimId);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeHeldJob.NodeHeldJob(System.Guid,System.Guid).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the job\.

<a name='DiGi.Node.Classes.NodeHeldJob.NodeHeldJob(System.Guid,System.Guid).claimId'></a>

`claimId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the claim\.

<a name='DiGi.Node.Classes.NodeHeldJob.NodeHeldJob(System.Text.Json.Nodes.JsonObject)'></a>

## NodeHeldJob\(JsonObject\) Constructor

Initializes a new instance of the [NodeHeldJob](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeHeldJob 'DiGi\.Node\.Classes\.NodeHeldJob') class from its JSON representation\.

```csharp
public NodeHeldJob(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeHeldJob.NodeHeldJob(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeHeldJob.ClaimId'></a>

## NodeHeldJob\.ClaimId Property

Gets the id of the claim\.

```csharp
public System.Guid ClaimId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.Classes.NodeHeldJob.JobId'></a>

## NodeHeldJob\.JobId Property

Gets the id of the job\.

```csharp
public System.Guid JobId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.Classes.NodeIdResult'></a>

## NodeIdResult Class

Answers with the id of the machine an action applied to\.

```csharp
public class NodeIdResult : DiGi.Core.Classes.SerializableResult, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableresult 'DiGi\.Core\.Classes\.SerializableResult') → NodeIdResult

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeIdResult.NodeIdResult(DiGi.Node.Classes.NodeIdResult)'></a>

## NodeIdResult\(NodeIdResult\) Constructor

Initializes a new instance of the [NodeIdResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeIdResult 'DiGi\.Node\.Classes\.NodeIdResult') class as a copy of another instance\.

```csharp
public NodeIdResult(DiGi.Node.Classes.NodeIdResult? nodeIdResult);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeIdResult.NodeIdResult(DiGi.Node.Classes.NodeIdResult).nodeIdResult'></a>

`nodeIdResult` [NodeIdResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeIdResult 'DiGi\.Node\.Classes\.NodeIdResult')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeIdResult.NodeIdResult(System.Guid)'></a>

## NodeIdResult\(Guid\) Constructor

Initializes a new instance of the [NodeIdResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeIdResult 'DiGi\.Node\.Classes\.NodeIdResult') class\.

```csharp
public NodeIdResult(System.Guid nodeId);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeIdResult.NodeIdResult(System.Guid).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the machine\.

<a name='DiGi.Node.Classes.NodeIdResult.NodeIdResult(System.Text.Json.Nodes.JsonObject)'></a>

## NodeIdResult\(JsonObject\) Constructor

Initializes a new instance of the [NodeIdResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeIdResult 'DiGi\.Node\.Classes\.NodeIdResult') class from its JSON representation\.

```csharp
public NodeIdResult(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeIdResult.NodeIdResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeIdResult.NodeId'></a>

## NodeIdResult\.NodeId Property

Gets the id of the machine\.

```csharp
public System.Guid NodeId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.Classes.NodeJob'></a>

## NodeJob Class

One job: a package with its input, its state and its result\. It carries no token\. The status is the stored one\.

```csharp
public class NodeJob : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeJob

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeJob.NodeJob(DiGi.Node.Classes.NodeJob)'></a>

## NodeJob\(NodeJob\) Constructor

Initializes a new instance of the [NodeJob](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJob 'DiGi\.Node\.Classes\.NodeJob') class as a copy of another instance\.

```csharp
public NodeJob(DiGi.Node.Classes.NodeJob? nodeJob);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJob.NodeJob(DiGi.Node.Classes.NodeJob).nodeJob'></a>

`nodeJob` [NodeJob](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJob 'DiGi\.Node\.Classes\.NodeJob')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeJob.NodeJob(System.Guid,int,string,System.Guid,DiGi.Node.Classes.PackageExecution,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_int_,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason,System.Nullable_long_,System.Nullable_long_,string,int,string,int,string,string,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,bool)'></a>

## NodeJob\(Guid, int, string, Guid, PackageExecution, NodeJobTarget, Nullable\<Guid\>, Nullable\<Guid\>, Nullable\<Guid\>, Nullable\<Guid\>, string, Nullable\<int\>, NodeJobStatus, NodeJobReason, Nullable\<long\>, Nullable\<long\>, string, int, string, int, string, string, string, Nullable\<DateTimeOffset\>, Nullable\<DateTimeOffset\>, Nullable\<DateTimeOffset\>, Nullable\<DateTimeOffset\>, Nullable\<DateTimeOffset\>, bool\) Constructor

Initializes a new instance of the [NodeJob](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJob 'DiGi\.Node\.Classes\.NodeJob') class\.

```csharp
public NodeJob(System.Guid id, int userId, string? email, System.Guid packageId, DiGi.Node.Classes.PackageExecution? packageExecution, DiGi.Node.Enums.NodeJobTarget nodeJobTarget, System.Nullable<System.Guid> nodeId, System.Nullable<System.Guid> requestId, System.Nullable<System.Guid> claimedNodeId, System.Nullable<System.Guid> claimId, string? inputJson, System.Nullable<int> memoryLimitMiB, DiGi.Node.Enums.NodeJobStatus nodeJobStatus, DiGi.Node.Enums.NodeJobReason nodeJobReason, System.Nullable<long> progressCurrent, System.Nullable<long> progressTotal, string? progressMessage, int attempts, string? checkpointJson, int checkpointSeq, string? resultJson, string? errorType, string? errorMessage, System.Nullable<System.DateTimeOffset> claimedAt, System.Nullable<System.DateTimeOffset> interruptedAt, System.Nullable<System.DateTimeOffset> createdAt, System.Nullable<System.DateTimeOffset> startedAt, System.Nullable<System.DateTimeOffset> finishedAt, bool finishedLate);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJob.NodeJob(System.Guid,int,string,System.Guid,DiGi.Node.Classes.PackageExecution,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_int_,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason,System.Nullable_long_,System.Nullable_long_,string,int,string,int,string,string,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,bool).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the job\.

<a name='DiGi.Node.Classes.NodeJob.NodeJob(System.Guid,int,string,System.Guid,DiGi.Node.Classes.PackageExecution,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_int_,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason,System.Nullable_long_,System.Nullable_long_,string,int,string,int,string,string,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,bool).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The id of the account that created the job\.

<a name='DiGi.Node.Classes.NodeJob.NodeJob(System.Guid,int,string,System.Guid,DiGi.Node.Classes.PackageExecution,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_int_,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason,System.Nullable_long_,System.Nullable_long_,string,int,string,int,string,string,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,bool).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The display copy of the e\-mail address of that account\.

<a name='DiGi.Node.Classes.NodeJob.NodeJob(System.Guid,int,string,System.Guid,DiGi.Node.Classes.PackageExecution,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_int_,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason,System.Nullable_long_,System.Nullable_long_,string,int,string,int,string,string,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,bool).packageId'></a>

`packageId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the package\.

<a name='DiGi.Node.Classes.NodeJob.NodeJob(System.Guid,int,string,System.Guid,DiGi.Node.Classes.PackageExecution,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_int_,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason,System.Nullable_long_,System.Nullable_long_,string,int,string,int,string,string,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,bool).packageExecution'></a>

`packageExecution` [PackageExecution](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageExecution 'DiGi\.Node\.Classes\.PackageExecution')

The execution rules of the package, after the caps of the server\.

<a name='DiGi.Node.Classes.NodeJob.NodeJob(System.Guid,int,string,System.Guid,DiGi.Node.Classes.PackageExecution,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_int_,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason,System.Nullable_long_,System.Nullable_long_,string,int,string,int,string,string,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,bool).nodeJobTarget'></a>

`nodeJobTarget` [NodeJobTarget](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeJobTarget 'DiGi\.Node\.Enums\.NodeJobTarget')

The machines the job may go to\.

<a name='DiGi.Node.Classes.NodeJob.NodeJob(System.Guid,int,string,System.Guid,DiGi.Node.Classes.PackageExecution,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_int_,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason,System.Nullable_long_,System.Nullable_long_,string,int,string,int,string,string,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,bool).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The named machine, or null for a wider target\.

<a name='DiGi.Node.Classes.NodeJob.NodeJob(System.Guid,int,string,System.Guid,DiGi.Node.Classes.PackageExecution,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_int_,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason,System.Nullable_long_,System.Nullable_long_,string,int,string,int,string,string,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,bool).requestId'></a>

`requestId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The id the client gave the request, so a repeated request returns the same job\.

<a name='DiGi.Node.Classes.NodeJob.NodeJob(System.Guid,int,string,System.Guid,DiGi.Node.Classes.PackageExecution,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_int_,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason,System.Nullable_long_,System.Nullable_long_,string,int,string,int,string,string,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,bool).claimedNodeId'></a>

`claimedNodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The machine that holds, or last held, the lease\.

<a name='DiGi.Node.Classes.NodeJob.NodeJob(System.Guid,int,string,System.Guid,DiGi.Node.Classes.PackageExecution,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_int_,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason,System.Nullable_long_,System.Nullable_long_,string,int,string,int,string,string,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,bool).claimId'></a>

`claimId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The id of the current claim\.

<a name='DiGi.Node.Classes.NodeJob.NodeJob(System.Guid,int,string,System.Guid,DiGi.Node.Classes.PackageExecution,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_int_,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason,System.Nullable_long_,System.Nullable_long_,string,int,string,int,string,string,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,bool).inputJson'></a>

`inputJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The input as JSON text\.

<a name='DiGi.Node.Classes.NodeJob.NodeJob(System.Guid,int,string,System.Guid,DiGi.Node.Classes.PackageExecution,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_int_,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason,System.Nullable_long_,System.Nullable_long_,string,int,string,int,string,string,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,bool).memoryLimitMiB'></a>

`memoryLimitMiB` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The raised memory limit of this job in MiB, or null for the limit of the package\.

<a name='DiGi.Node.Classes.NodeJob.NodeJob(System.Guid,int,string,System.Guid,DiGi.Node.Classes.PackageExecution,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_int_,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason,System.Nullable_long_,System.Nullable_long_,string,int,string,int,string,string,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,bool).nodeJobStatus'></a>

`nodeJobStatus` [NodeJobStatus](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeJobStatus 'DiGi\.Node\.Enums\.NodeJobStatus')

The stored status\.

<a name='DiGi.Node.Classes.NodeJob.NodeJob(System.Guid,int,string,System.Guid,DiGi.Node.Classes.PackageExecution,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_int_,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason,System.Nullable_long_,System.Nullable_long_,string,int,string,int,string,string,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,bool).nodeJobReason'></a>

`nodeJobReason` [NodeJobReason](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeJobReason 'DiGi\.Node\.Enums\.NodeJobReason')

The reason of the last interruption or of the end\.

<a name='DiGi.Node.Classes.NodeJob.NodeJob(System.Guid,int,string,System.Guid,DiGi.Node.Classes.PackageExecution,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_int_,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason,System.Nullable_long_,System.Nullable_long_,string,int,string,int,string,string,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,bool).progressCurrent'></a>

`progressCurrent` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The number of finished units\.

<a name='DiGi.Node.Classes.NodeJob.NodeJob(System.Guid,int,string,System.Guid,DiGi.Node.Classes.PackageExecution,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_int_,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason,System.Nullable_long_,System.Nullable_long_,string,int,string,int,string,string,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,bool).progressTotal'></a>

`progressTotal` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The number of all units\.

<a name='DiGi.Node.Classes.NodeJob.NodeJob(System.Guid,int,string,System.Guid,DiGi.Node.Classes.PackageExecution,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_int_,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason,System.Nullable_long_,System.Nullable_long_,string,int,string,int,string,string,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,bool).progressMessage'></a>

`progressMessage` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The last progress message\.

<a name='DiGi.Node.Classes.NodeJob.NodeJob(System.Guid,int,string,System.Guid,DiGi.Node.Classes.PackageExecution,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_int_,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason,System.Nullable_long_,System.Nullable_long_,string,int,string,int,string,string,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,bool).attempts'></a>

`attempts` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of claims so far\.

<a name='DiGi.Node.Classes.NodeJob.NodeJob(System.Guid,int,string,System.Guid,DiGi.Node.Classes.PackageExecution,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_int_,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason,System.Nullable_long_,System.Nullable_long_,string,int,string,int,string,string,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,bool).checkpointJson'></a>

`checkpointJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The last checkpoint as JSON text\.

<a name='DiGi.Node.Classes.NodeJob.NodeJob(System.Guid,int,string,System.Guid,DiGi.Node.Classes.PackageExecution,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_int_,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason,System.Nullable_long_,System.Nullable_long_,string,int,string,int,string,string,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,bool).checkpointSeq'></a>

`checkpointSeq` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of the last checkpoint\.

<a name='DiGi.Node.Classes.NodeJob.NodeJob(System.Guid,int,string,System.Guid,DiGi.Node.Classes.PackageExecution,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_int_,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason,System.Nullable_long_,System.Nullable_long_,string,int,string,int,string,string,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,bool).resultJson'></a>

`resultJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The result as JSON text\.

<a name='DiGi.Node.Classes.NodeJob.NodeJob(System.Guid,int,string,System.Guid,DiGi.Node.Classes.PackageExecution,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_int_,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason,System.Nullable_long_,System.Nullable_long_,string,int,string,int,string,string,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,bool).errorType'></a>

`errorType` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The type of the error\.

<a name='DiGi.Node.Classes.NodeJob.NodeJob(System.Guid,int,string,System.Guid,DiGi.Node.Classes.PackageExecution,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_int_,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason,System.Nullable_long_,System.Nullable_long_,string,int,string,int,string,string,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,bool).errorMessage'></a>

`errorMessage` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The message of the error\.

<a name='DiGi.Node.Classes.NodeJob.NodeJob(System.Guid,int,string,System.Guid,DiGi.Node.Classes.PackageExecution,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_int_,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason,System.Nullable_long_,System.Nullable_long_,string,int,string,int,string,string,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,bool).claimedAt'></a>

`claimedAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The time the lease started or was last renewed\.

<a name='DiGi.Node.Classes.NodeJob.NodeJob(System.Guid,int,string,System.Guid,DiGi.Node.Classes.PackageExecution,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_int_,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason,System.Nullable_long_,System.Nullable_long_,string,int,string,int,string,string,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,bool).interruptedAt'></a>

`interruptedAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The time of the interruption\.

<a name='DiGi.Node.Classes.NodeJob.NodeJob(System.Guid,int,string,System.Guid,DiGi.Node.Classes.PackageExecution,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_int_,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason,System.Nullable_long_,System.Nullable_long_,string,int,string,int,string,string,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,bool).createdAt'></a>

`createdAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The time the job was created\.

<a name='DiGi.Node.Classes.NodeJob.NodeJob(System.Guid,int,string,System.Guid,DiGi.Node.Classes.PackageExecution,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_int_,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason,System.Nullable_long_,System.Nullable_long_,string,int,string,int,string,string,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,bool).startedAt'></a>

`startedAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The time the worker started\.

<a name='DiGi.Node.Classes.NodeJob.NodeJob(System.Guid,int,string,System.Guid,DiGi.Node.Classes.PackageExecution,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_int_,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason,System.Nullable_long_,System.Nullable_long_,string,int,string,int,string,string,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,bool).finishedAt'></a>

`finishedAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The time the job ended\.

<a name='DiGi.Node.Classes.NodeJob.NodeJob(System.Guid,int,string,System.Guid,DiGi.Node.Classes.PackageExecution,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,System.Nullable_int_,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason,System.Nullable_long_,System.Nullable_long_,string,int,string,int,string,string,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,bool).finishedLate'></a>

`finishedLate` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The answer whether the result arrived after the job had expired\.

<a name='DiGi.Node.Classes.NodeJob.NodeJob(System.Text.Json.Nodes.JsonObject)'></a>

## NodeJob\(JsonObject\) Constructor

Initializes a new instance of the [NodeJob](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJob 'DiGi\.Node\.Classes\.NodeJob') class from its JSON representation\.

```csharp
public NodeJob(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJob.NodeJob(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeJob.Attempts'></a>

## NodeJob\.Attempts Property

Gets the number of claims so far\.

```csharp
public int Attempts { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Classes.NodeJob.CheckpointJson'></a>

## NodeJob\.CheckpointJson Property

Gets the last checkpoint as JSON text\.

```csharp
public string? CheckpointJson { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeJob.CheckpointSeq'></a>

## NodeJob\.CheckpointSeq Property

Gets the number of the last checkpoint\.

```csharp
public int CheckpointSeq { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Classes.NodeJob.ClaimedAt'></a>

## NodeJob\.ClaimedAt Property

Gets the time the lease started or was last renewed\.

```csharp
public System.Nullable<System.DateTimeOffset> ClaimedAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeJob.ClaimedNodeId'></a>

## NodeJob\.ClaimedNodeId Property

Gets the machine that holds, or last held, the lease\.

```csharp
public System.Nullable<System.Guid> ClaimedNodeId { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeJob.ClaimId'></a>

## NodeJob\.ClaimId Property

Gets the id of the current claim\.

```csharp
public System.Nullable<System.Guid> ClaimId { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeJob.CreatedAt'></a>

## NodeJob\.CreatedAt Property

Gets the time the job was created\.

```csharp
public System.Nullable<System.DateTimeOffset> CreatedAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeJob.Email'></a>

## NodeJob\.Email Property

Gets the display copy of the e\-mail address of that account\.

```csharp
public string? Email { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeJob.ErrorMessage'></a>

## NodeJob\.ErrorMessage Property

Gets the message of the error\.

```csharp
public string? ErrorMessage { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeJob.ErrorType'></a>

## NodeJob\.ErrorType Property

Gets the type of the error\.

```csharp
public string? ErrorType { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeJob.Execution'></a>

## NodeJob\.Execution Property

Gets the execution rules of the package, after the caps of the server\.

```csharp
public DiGi.Node.Classes.PackageExecution? Execution { get; }
```

#### Property Value
[PackageExecution](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageExecution 'DiGi\.Node\.Classes\.PackageExecution')

<a name='DiGi.Node.Classes.NodeJob.FinishedAt'></a>

## NodeJob\.FinishedAt Property

Gets the time the job ended\.

```csharp
public System.Nullable<System.DateTimeOffset> FinishedAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeJob.FinishedLate'></a>

## NodeJob\.FinishedLate Property

Gets the answer whether the result arrived after the job had expired\.

```csharp
public bool FinishedLate { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.Classes.NodeJob.Id'></a>

## NodeJob\.Id Property

Gets the id of the job\.

```csharp
public System.Guid Id { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.Classes.NodeJob.InputJson'></a>

## NodeJob\.InputJson Property

Gets the input as JSON text\.

```csharp
public string? InputJson { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeJob.InterruptedAt'></a>

## NodeJob\.InterruptedAt Property

Gets the time of the interruption\.

```csharp
public System.Nullable<System.DateTimeOffset> InterruptedAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeJob.MemoryLimitMiB'></a>

## NodeJob\.MemoryLimitMiB Property

Gets the raised memory limit of this job in MiB, or null for the limit of the package\.

```csharp
public System.Nullable<int> MemoryLimitMiB { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeJob.NodeId'></a>

## NodeJob\.NodeId Property

Gets the named machine, or null for a wider target\.

```csharp
public System.Nullable<System.Guid> NodeId { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeJob.PackageId'></a>

## NodeJob\.PackageId Property

Gets the id of the package\.

```csharp
public System.Guid PackageId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.Classes.NodeJob.ProgressCurrent'></a>

## NodeJob\.ProgressCurrent Property

Gets the number of finished units\.

```csharp
public System.Nullable<long> ProgressCurrent { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeJob.ProgressMessage'></a>

## NodeJob\.ProgressMessage Property

Gets the last progress message\.

```csharp
public string? ProgressMessage { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeJob.ProgressTotal'></a>

## NodeJob\.ProgressTotal Property

Gets the number of all units\.

```csharp
public System.Nullable<long> ProgressTotal { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeJob.Reason'></a>

## NodeJob\.Reason Property

Gets the reason of the last interruption or of the end\.

```csharp
public DiGi.Node.Enums.NodeJobReason Reason { get; }
```

#### Property Value
[NodeJobReason](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeJobReason 'DiGi\.Node\.Enums\.NodeJobReason')

<a name='DiGi.Node.Classes.NodeJob.RequestId'></a>

## NodeJob\.RequestId Property

Gets the id the client gave the request, so a repeated request returns the same job\.

```csharp
public System.Nullable<System.Guid> RequestId { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeJob.ResultJson'></a>

## NodeJob\.ResultJson Property

Gets the result as JSON text\.

```csharp
public string? ResultJson { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeJob.StartedAt'></a>

## NodeJob\.StartedAt Property

Gets the time the worker started\.

```csharp
public System.Nullable<System.DateTimeOffset> StartedAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeJob.Status'></a>

## NodeJob\.Status Property

Gets the stored status\.

```csharp
public DiGi.Node.Enums.NodeJobStatus Status { get; }
```

#### Property Value
[NodeJobStatus](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeJobStatus 'DiGi\.Node\.Enums\.NodeJobStatus')

<a name='DiGi.Node.Classes.NodeJob.Target'></a>

## NodeJob\.Target Property

Gets the machines the job may go to\.

```csharp
public DiGi.Node.Enums.NodeJobTarget Target { get; }
```

#### Property Value
[NodeJobTarget](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeJobTarget 'DiGi\.Node\.Enums\.NodeJobTarget')

<a name='DiGi.Node.Classes.NodeJob.UserId'></a>

## NodeJob\.UserId Property

Gets the id of the account that created the job\.

```csharp
public int UserId { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Classes.NodeJobAbandonRequest'></a>

## NodeJobAbandonRequest Class

Hands a job back before the machine shuts down, sleeps, exits or updates\.

```csharp
public class NodeJobAbandonRequest : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeJobAbandonRequest

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeJobAbandonRequest.NodeJobAbandonRequest(DiGi.Node.Classes.NodeJobAbandonRequest)'></a>

## NodeJobAbandonRequest\(NodeJobAbandonRequest\) Constructor

Initializes a new instance of the [NodeJobAbandonRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobAbandonRequest 'DiGi\.Node\.Classes\.NodeJobAbandonRequest') class as a copy of another instance\.

```csharp
public NodeJobAbandonRequest(DiGi.Node.Classes.NodeJobAbandonRequest? nodeJobAbandonRequest);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobAbandonRequest.NodeJobAbandonRequest(DiGi.Node.Classes.NodeJobAbandonRequest).nodeJobAbandonRequest'></a>

`nodeJobAbandonRequest` [NodeJobAbandonRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobAbandonRequest 'DiGi\.Node\.Classes\.NodeJobAbandonRequest')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeJobAbandonRequest.NodeJobAbandonRequest(System.Guid,DiGi.Node.Enums.NodeJobReason,bool,DiGi.Node.Classes.NodeJobMeasures)'></a>

## NodeJobAbandonRequest\(Guid, NodeJobReason, bool, NodeJobMeasures\) Constructor

Initializes a new instance of the [NodeJobAbandonRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobAbandonRequest 'DiGi\.Node\.Classes\.NodeJobAbandonRequest') class\.

```csharp
public NodeJobAbandonRequest(System.Guid claimId, DiGi.Node.Enums.NodeJobReason reason, bool workerAlive, DiGi.Node.Classes.NodeJobMeasures? measures);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobAbandonRequest.NodeJobAbandonRequest(System.Guid,DiGi.Node.Enums.NodeJobReason,bool,DiGi.Node.Classes.NodeJobMeasures).claimId'></a>

`claimId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the claim\.

<a name='DiGi.Node.Classes.NodeJobAbandonRequest.NodeJobAbandonRequest(System.Guid,DiGi.Node.Enums.NodeJobReason,bool,DiGi.Node.Classes.NodeJobMeasures).reason'></a>

`reason` [NodeJobReason](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeJobReason 'DiGi\.Node\.Enums\.NodeJobReason')

Why the job is handed back\.

<a name='DiGi.Node.Classes.NodeJobAbandonRequest.NodeJobAbandonRequest(System.Guid,DiGi.Node.Enums.NodeJobReason,bool,DiGi.Node.Classes.NodeJobMeasures).workerAlive'></a>

`workerAlive` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The answer whether the worker process still runs\.

<a name='DiGi.Node.Classes.NodeJobAbandonRequest.NodeJobAbandonRequest(System.Guid,DiGi.Node.Enums.NodeJobReason,bool,DiGi.Node.Classes.NodeJobMeasures).measures'></a>

`measures` [NodeJobMeasures](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobMeasures 'DiGi\.Node\.Classes\.NodeJobMeasures')

What the job really used, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodeJobAbandonRequest.NodeJobAbandonRequest(System.Text.Json.Nodes.JsonObject)'></a>

## NodeJobAbandonRequest\(JsonObject\) Constructor

Initializes a new instance of the [NodeJobAbandonRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobAbandonRequest 'DiGi\.Node\.Classes\.NodeJobAbandonRequest') class from its JSON representation\.

```csharp
public NodeJobAbandonRequest(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobAbandonRequest.NodeJobAbandonRequest(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeJobAbandonRequest.ClaimId'></a>

## NodeJobAbandonRequest\.ClaimId Property

Gets the id of the claim\.

```csharp
public System.Guid ClaimId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.Classes.NodeJobAbandonRequest.Measures'></a>

## NodeJobAbandonRequest\.Measures Property

Gets what the job really used, or null when it is unknown\.

```csharp
public DiGi.Node.Classes.NodeJobMeasures? Measures { get; }
```

#### Property Value
[NodeJobMeasures](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobMeasures 'DiGi\.Node\.Classes\.NodeJobMeasures')

<a name='DiGi.Node.Classes.NodeJobAbandonRequest.Reason'></a>

## NodeJobAbandonRequest\.Reason Property

Gets why the job is handed back\.

```csharp
public DiGi.Node.Enums.NodeJobReason Reason { get; }
```

#### Property Value
[NodeJobReason](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeJobReason 'DiGi\.Node\.Enums\.NodeJobReason')

<a name='DiGi.Node.Classes.NodeJobAbandonRequest.WorkerAlive'></a>

## NodeJobAbandonRequest\.WorkerAlive Property

Gets the answer whether the worker process still runs\.

```csharp
public bool WorkerAlive { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.Classes.NodeJobCanceledRequest'></a>

## NodeJobCanceledRequest Class

Acknowledges a cancellation, or reports one made at the machine\.

```csharp
public class NodeJobCanceledRequest : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeJobCanceledRequest

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeJobCanceledRequest.NodeJobCanceledRequest(DiGi.Node.Classes.NodeJobCanceledRequest)'></a>

## NodeJobCanceledRequest\(NodeJobCanceledRequest\) Constructor

Initializes a new instance of the [NodeJobCanceledRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobCanceledRequest 'DiGi\.Node\.Classes\.NodeJobCanceledRequest') class as a copy of another instance\.

```csharp
public NodeJobCanceledRequest(DiGi.Node.Classes.NodeJobCanceledRequest? nodeJobCanceledRequest);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobCanceledRequest.NodeJobCanceledRequest(DiGi.Node.Classes.NodeJobCanceledRequest).nodeJobCanceledRequest'></a>

`nodeJobCanceledRequest` [NodeJobCanceledRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobCanceledRequest 'DiGi\.Node\.Classes\.NodeJobCanceledRequest')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeJobCanceledRequest.NodeJobCanceledRequest(System.Guid,DiGi.Node.Enums.NodeJobReason,string,DiGi.Node.Classes.NodeJobMeasures)'></a>

## NodeJobCanceledRequest\(Guid, NodeJobReason, string, NodeJobMeasures\) Constructor

Initializes a new instance of the [NodeJobCanceledRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobCanceledRequest 'DiGi\.Node\.Classes\.NodeJobCanceledRequest') class\.

```csharp
public NodeJobCanceledRequest(System.Guid claimId, DiGi.Node.Enums.NodeJobReason reason, string? activityJson, DiGi.Node.Classes.NodeJobMeasures? measures);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobCanceledRequest.NodeJobCanceledRequest(System.Guid,DiGi.Node.Enums.NodeJobReason,string,DiGi.Node.Classes.NodeJobMeasures).claimId'></a>

`claimId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the claim\.

<a name='DiGi.Node.Classes.NodeJobCanceledRequest.NodeJobCanceledRequest(System.Guid,DiGi.Node.Enums.NodeJobReason,string,DiGi.Node.Classes.NodeJobMeasures).reason'></a>

`reason` [NodeJobReason](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeJobReason 'DiGi\.Node\.Enums\.NodeJobReason')

Why the job ended\.

<a name='DiGi.Node.Classes.NodeJobCanceledRequest.NodeJobCanceledRequest(System.Guid,DiGi.Node.Enums.NodeJobReason,string,DiGi.Node.Classes.NodeJobMeasures).activityJson'></a>

`activityJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

What the job read and wrote through the broker, or null\.

<a name='DiGi.Node.Classes.NodeJobCanceledRequest.NodeJobCanceledRequest(System.Guid,DiGi.Node.Enums.NodeJobReason,string,DiGi.Node.Classes.NodeJobMeasures).measures'></a>

`measures` [NodeJobMeasures](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobMeasures 'DiGi\.Node\.Classes\.NodeJobMeasures')

What the job really used, or null\.

<a name='DiGi.Node.Classes.NodeJobCanceledRequest.NodeJobCanceledRequest(System.Text.Json.Nodes.JsonObject)'></a>

## NodeJobCanceledRequest\(JsonObject\) Constructor

Initializes a new instance of the [NodeJobCanceledRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobCanceledRequest 'DiGi\.Node\.Classes\.NodeJobCanceledRequest') class from its JSON representation\.

```csharp
public NodeJobCanceledRequest(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobCanceledRequest.NodeJobCanceledRequest(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeJobCanceledRequest.ActivityJson'></a>

## NodeJobCanceledRequest\.ActivityJson Property

Gets what the job read and wrote through the broker, or null\.

```csharp
public string? ActivityJson { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeJobCanceledRequest.ClaimId'></a>

## NodeJobCanceledRequest\.ClaimId Property

Gets the id of the claim\.

```csharp
public System.Guid ClaimId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.Classes.NodeJobCanceledRequest.Measures'></a>

## NodeJobCanceledRequest\.Measures Property

Gets what the job really used, or null\.

```csharp
public DiGi.Node.Classes.NodeJobMeasures? Measures { get; }
```

#### Property Value
[NodeJobMeasures](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobMeasures 'DiGi\.Node\.Classes\.NodeJobMeasures')

<a name='DiGi.Node.Classes.NodeJobCanceledRequest.Reason'></a>

## NodeJobCanceledRequest\.Reason Property

Gets why the job ended\.

```csharp
public DiGi.Node.Enums.NodeJobReason Reason { get; }
```

#### Property Value
[NodeJobReason](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeJobReason 'DiGi\.Node\.Enums\.NodeJobReason')

<a name='DiGi.Node.Classes.NodeJobCancellation'></a>

## NodeJobCancellation Class

A job a machine must stop\.

```csharp
public class NodeJobCancellation : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeJobCancellation

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeJobCancellation.NodeJobCancellation(DiGi.Node.Classes.NodeJobCancellation)'></a>

## NodeJobCancellation\(NodeJobCancellation\) Constructor

Initializes a new instance of the [NodeJobCancellation](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobCancellation 'DiGi\.Node\.Classes\.NodeJobCancellation') class as a copy of another instance\.

```csharp
public NodeJobCancellation(DiGi.Node.Classes.NodeJobCancellation? nodeJobCancellation);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobCancellation.NodeJobCancellation(DiGi.Node.Classes.NodeJobCancellation).nodeJobCancellation'></a>

`nodeJobCancellation` [NodeJobCancellation](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobCancellation 'DiGi\.Node\.Classes\.NodeJobCancellation')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeJobCancellation.NodeJobCancellation(System.Guid,DiGi.Node.Enums.NodeJobReason)'></a>

## NodeJobCancellation\(Guid, NodeJobReason\) Constructor

Initializes a new instance of the [NodeJobCancellation](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobCancellation 'DiGi\.Node\.Classes\.NodeJobCancellation') class\.

```csharp
public NodeJobCancellation(System.Guid jobId, DiGi.Node.Enums.NodeJobReason reason);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobCancellation.NodeJobCancellation(System.Guid,DiGi.Node.Enums.NodeJobReason).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the job\.

<a name='DiGi.Node.Classes.NodeJobCancellation.NodeJobCancellation(System.Guid,DiGi.Node.Enums.NodeJobReason).reason'></a>

`reason` [NodeJobReason](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeJobReason 'DiGi\.Node\.Enums\.NodeJobReason')

Why the job must be stopped; a job stopped by the operator is ended without a grace period\.

<a name='DiGi.Node.Classes.NodeJobCancellation.NodeJobCancellation(System.Text.Json.Nodes.JsonObject)'></a>

## NodeJobCancellation\(JsonObject\) Constructor

Initializes a new instance of the [NodeJobCancellation](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobCancellation 'DiGi\.Node\.Classes\.NodeJobCancellation') class from its JSON representation\.

```csharp
public NodeJobCancellation(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobCancellation.NodeJobCancellation(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeJobCancellation.JobId'></a>

## NodeJobCancellation\.JobId Property

Gets the id of the job\.

```csharp
public System.Guid JobId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.Classes.NodeJobCancellation.Reason'></a>

## NodeJobCancellation\.Reason Property

Gets why the job must be stopped; a job stopped by the operator is ended without a grace period\.

```csharp
public DiGi.Node.Enums.NodeJobReason Reason { get; }
```

#### Property Value
[NodeJobReason](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeJobReason 'DiGi\.Node\.Enums\.NodeJobReason')

<a name='DiGi.Node.Classes.NodeJobClaimResult'></a>

## NodeJobClaimResult Class

A job given to a machine\.

```csharp
public class NodeJobClaimResult : DiGi.Core.Classes.SerializableResult, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableresult 'DiGi\.Core\.Classes\.SerializableResult') → NodeJobClaimResult

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeJobClaimResult.NodeJobClaimResult(DiGi.Node.Classes.NodeJobClaimResult)'></a>

## NodeJobClaimResult\(NodeJobClaimResult\) Constructor

Initializes a new instance of the [NodeJobClaimResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobClaimResult 'DiGi\.Node\.Classes\.NodeJobClaimResult') class as a copy of another instance\.

```csharp
public NodeJobClaimResult(DiGi.Node.Classes.NodeJobClaimResult? nodeJobClaimResult);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobClaimResult.NodeJobClaimResult(DiGi.Node.Classes.NodeJobClaimResult).nodeJobClaimResult'></a>

`nodeJobClaimResult` [NodeJobClaimResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobClaimResult 'DiGi\.Node\.Classes\.NodeJobClaimResult')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeJobClaimResult.NodeJobClaimResult(System.Guid,System.Guid,int,int,int,DiGi.Node.Classes.NodeJobOwner,string,int,int,DiGi.Node.Classes.NodePackageReference,string,System.Collections.Generic.IEnumerable_string_,string,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.NodeJobLimits,DiGi.Node.Classes.NodeJobReservation)'></a>

## NodeJobClaimResult\(Guid, Guid, int, int, int, NodeJobOwner, string, int, int, NodePackageReference, string, IEnumerable\<string\>, string, Nullable\<DateTimeOffset\>, PackageExecution, NodeJobLimits, NodeJobReservation\) Constructor

Initializes a new instance of the [NodeJobClaimResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobClaimResult 'DiGi\.Node\.Classes\.NodeJobClaimResult') class\.

```csharp
public NodeJobClaimResult(System.Guid jobId, System.Guid claimId, int leaseSeconds, int resumeWindowSeconds, int resumeLimitSeconds, DiGi.Node.Classes.NodeJobOwner? jobOwner, string? checkpointJson, int checkpointSeq, int attempt, DiGi.Node.Classes.NodePackageReference? package, string? inputJson, System.Collections.Generic.IEnumerable<string>? capabilities, string? jobToken, System.Nullable<System.DateTimeOffset> jobTokenExpiresAt, DiGi.Node.Classes.PackageExecution? execution, DiGi.Node.Classes.NodeJobLimits? limits, DiGi.Node.Classes.NodeJobReservation? reservation);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobClaimResult.NodeJobClaimResult(System.Guid,System.Guid,int,int,int,DiGi.Node.Classes.NodeJobOwner,string,int,int,DiGi.Node.Classes.NodePackageReference,string,System.Collections.Generic.IEnumerable_string_,string,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.NodeJobLimits,DiGi.Node.Classes.NodeJobReservation).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the job\.

<a name='DiGi.Node.Classes.NodeJobClaimResult.NodeJobClaimResult(System.Guid,System.Guid,int,int,int,DiGi.Node.Classes.NodeJobOwner,string,int,int,DiGi.Node.Classes.NodePackageReference,string,System.Collections.Generic.IEnumerable_string_,string,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.NodeJobLimits,DiGi.Node.Classes.NodeJobReservation).claimId'></a>

`claimId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the claim\.

<a name='DiGi.Node.Classes.NodeJobClaimResult.NodeJobClaimResult(System.Guid,System.Guid,int,int,int,DiGi.Node.Classes.NodeJobOwner,string,int,int,DiGi.Node.Classes.NodePackageReference,string,System.Collections.Generic.IEnumerable_string_,string,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.NodeJobLimits,DiGi.Node.Classes.NodeJobReservation).leaseSeconds'></a>

`leaseSeconds` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of seconds the claim stays valid without progress\.

<a name='DiGi.Node.Classes.NodeJobClaimResult.NodeJobClaimResult(System.Guid,System.Guid,int,int,int,DiGi.Node.Classes.NodeJobOwner,string,int,int,DiGi.Node.Classes.NodePackageReference,string,System.Collections.Generic.IEnumerable_string_,string,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.NodeJobLimits,DiGi.Node.Classes.NodeJobReservation).resumeWindowSeconds'></a>

`resumeWindowSeconds` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of seconds an interrupted job waits for its machine only\.

<a name='DiGi.Node.Classes.NodeJobClaimResult.NodeJobClaimResult(System.Guid,System.Guid,int,int,int,DiGi.Node.Classes.NodeJobOwner,string,int,int,DiGi.Node.Classes.NodePackageReference,string,System.Collections.Generic.IEnumerable_string_,string,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.NodeJobLimits,DiGi.Node.Classes.NodeJobReservation).resumeLimitSeconds'></a>

`resumeLimitSeconds` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of seconds after which an interrupted job cannot be resumed\.

<a name='DiGi.Node.Classes.NodeJobClaimResult.NodeJobClaimResult(System.Guid,System.Guid,int,int,int,DiGi.Node.Classes.NodeJobOwner,string,int,int,DiGi.Node.Classes.NodePackageReference,string,System.Collections.Generic.IEnumerable_string_,string,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.NodeJobLimits,DiGi.Node.Classes.NodeJobReservation).jobOwner'></a>

`jobOwner` [NodeJobOwner](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobOwner 'DiGi\.Node\.Classes\.NodeJobOwner')

The account the job belongs to\.

<a name='DiGi.Node.Classes.NodeJobClaimResult.NodeJobClaimResult(System.Guid,System.Guid,int,int,int,DiGi.Node.Classes.NodeJobOwner,string,int,int,DiGi.Node.Classes.NodePackageReference,string,System.Collections.Generic.IEnumerable_string_,string,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.NodeJobLimits,DiGi.Node.Classes.NodeJobReservation).checkpointJson'></a>

`checkpointJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The checkpoint to start from, or null\.

<a name='DiGi.Node.Classes.NodeJobClaimResult.NodeJobClaimResult(System.Guid,System.Guid,int,int,int,DiGi.Node.Classes.NodeJobOwner,string,int,int,DiGi.Node.Classes.NodePackageReference,string,System.Collections.Generic.IEnumerable_string_,string,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.NodeJobLimits,DiGi.Node.Classes.NodeJobReservation).checkpointSeq'></a>

`checkpointSeq` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of the checkpoint\.

<a name='DiGi.Node.Classes.NodeJobClaimResult.NodeJobClaimResult(System.Guid,System.Guid,int,int,int,DiGi.Node.Classes.NodeJobOwner,string,int,int,DiGi.Node.Classes.NodePackageReference,string,System.Collections.Generic.IEnumerable_string_,string,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.NodeJobLimits,DiGi.Node.Classes.NodeJobReservation).attempt'></a>

`attempt` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of this attempt\.

<a name='DiGi.Node.Classes.NodeJobClaimResult.NodeJobClaimResult(System.Guid,System.Guid,int,int,int,DiGi.Node.Classes.NodeJobOwner,string,int,int,DiGi.Node.Classes.NodePackageReference,string,System.Collections.Generic.IEnumerable_string_,string,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.NodeJobLimits,DiGi.Node.Classes.NodeJobReservation).package'></a>

`package` [NodePackageReference](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackageReference 'DiGi\.Node\.Classes\.NodePackageReference')

The package to run\.

<a name='DiGi.Node.Classes.NodeJobClaimResult.NodeJobClaimResult(System.Guid,System.Guid,int,int,int,DiGi.Node.Classes.NodeJobOwner,string,int,int,DiGi.Node.Classes.NodePackageReference,string,System.Collections.Generic.IEnumerable_string_,string,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.NodeJobLimits,DiGi.Node.Classes.NodeJobReservation).inputJson'></a>

`inputJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The input of the job\.

<a name='DiGi.Node.Classes.NodeJobClaimResult.NodeJobClaimResult(System.Guid,System.Guid,int,int,int,DiGi.Node.Classes.NodeJobOwner,string,int,int,DiGi.Node.Classes.NodePackageReference,string,System.Collections.Generic.IEnumerable_string_,string,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.NodeJobLimits,DiGi.Node.Classes.NodeJobReservation).capabilities'></a>

`capabilities` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

What the job may do\.

<a name='DiGi.Node.Classes.NodeJobClaimResult.NodeJobClaimResult(System.Guid,System.Guid,int,int,int,DiGi.Node.Classes.NodeJobOwner,string,int,int,DiGi.Node.Classes.NodePackageReference,string,System.Collections.Generic.IEnumerable_string_,string,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.NodeJobLimits,DiGi.Node.Classes.NodeJobReservation).jobToken'></a>

`jobToken` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The token of the job\.

<a name='DiGi.Node.Classes.NodeJobClaimResult.NodeJobClaimResult(System.Guid,System.Guid,int,int,int,DiGi.Node.Classes.NodeJobOwner,string,int,int,DiGi.Node.Classes.NodePackageReference,string,System.Collections.Generic.IEnumerable_string_,string,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.NodeJobLimits,DiGi.Node.Classes.NodeJobReservation).jobTokenExpiresAt'></a>

`jobTokenExpiresAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The time the token expires\.

<a name='DiGi.Node.Classes.NodeJobClaimResult.NodeJobClaimResult(System.Guid,System.Guid,int,int,int,DiGi.Node.Classes.NodeJobOwner,string,int,int,DiGi.Node.Classes.NodePackageReference,string,System.Collections.Generic.IEnumerable_string_,string,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.NodeJobLimits,DiGi.Node.Classes.NodeJobReservation).execution'></a>

`execution` [PackageExecution](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageExecution 'DiGi\.Node\.Classes\.PackageExecution')

How the job may be run again\.

<a name='DiGi.Node.Classes.NodeJobClaimResult.NodeJobClaimResult(System.Guid,System.Guid,int,int,int,DiGi.Node.Classes.NodeJobOwner,string,int,int,DiGi.Node.Classes.NodePackageReference,string,System.Collections.Generic.IEnumerable_string_,string,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.NodeJobLimits,DiGi.Node.Classes.NodeJobReservation).limits'></a>

`limits` [NodeJobLimits](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobLimits 'DiGi\.Node\.Classes\.NodeJobLimits')

The limits of the job\.

<a name='DiGi.Node.Classes.NodeJobClaimResult.NodeJobClaimResult(System.Guid,System.Guid,int,int,int,DiGi.Node.Classes.NodeJobOwner,string,int,int,DiGi.Node.Classes.NodePackageReference,string,System.Collections.Generic.IEnumerable_string_,string,System.Nullable_System.DateTimeOffset_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.NodeJobLimits,DiGi.Node.Classes.NodeJobReservation).reservation'></a>

`reservation` [NodeJobReservation](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobReservation 'DiGi\.Node\.Classes\.NodeJobReservation')

What the job reserves\.

<a name='DiGi.Node.Classes.NodeJobClaimResult.NodeJobClaimResult(System.Text.Json.Nodes.JsonObject)'></a>

## NodeJobClaimResult\(JsonObject\) Constructor

Initializes a new instance of the [NodeJobClaimResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobClaimResult 'DiGi\.Node\.Classes\.NodeJobClaimResult') class from its JSON representation\.

```csharp
public NodeJobClaimResult(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobClaimResult.NodeJobClaimResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeJobClaimResult.Attempt'></a>

## NodeJobClaimResult\.Attempt Property

Gets the number of this attempt\.

```csharp
public int Attempt { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Classes.NodeJobClaimResult.Capabilities'></a>

## NodeJobClaimResult\.Capabilities Property

Gets what the job may do\.

```csharp
public System.Collections.Generic.List<string>? Capabilities { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.Classes.NodeJobClaimResult.CheckpointJson'></a>

## NodeJobClaimResult\.CheckpointJson Property

Gets the checkpoint to start from, or null\.

```csharp
public string? CheckpointJson { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeJobClaimResult.CheckpointSeq'></a>

## NodeJobClaimResult\.CheckpointSeq Property

Gets the number of the checkpoint\.

```csharp
public int CheckpointSeq { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Classes.NodeJobClaimResult.ClaimId'></a>

## NodeJobClaimResult\.ClaimId Property

Gets the id of the claim\.

```csharp
public System.Guid ClaimId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.Classes.NodeJobClaimResult.Execution'></a>

## NodeJobClaimResult\.Execution Property

Gets how the job may be run again\.

```csharp
public DiGi.Node.Classes.PackageExecution? Execution { get; }
```

#### Property Value
[PackageExecution](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageExecution 'DiGi\.Node\.Classes\.PackageExecution')

<a name='DiGi.Node.Classes.NodeJobClaimResult.InputJson'></a>

## NodeJobClaimResult\.InputJson Property

Gets the input of the job\.

```csharp
public string? InputJson { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeJobClaimResult.JobId'></a>

## NodeJobClaimResult\.JobId Property

Gets the id of the job\.

```csharp
public System.Guid JobId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.Classes.NodeJobClaimResult.JobOwner'></a>

## NodeJobClaimResult\.JobOwner Property

Gets the account the job belongs to\.

```csharp
public DiGi.Node.Classes.NodeJobOwner? JobOwner { get; }
```

#### Property Value
[NodeJobOwner](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobOwner 'DiGi\.Node\.Classes\.NodeJobOwner')

<a name='DiGi.Node.Classes.NodeJobClaimResult.JobToken'></a>

## NodeJobClaimResult\.JobToken Property

Gets the token of the job\.

```csharp
public string? JobToken { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeJobClaimResult.JobTokenExpiresAt'></a>

## NodeJobClaimResult\.JobTokenExpiresAt Property

Gets the time the token expires\.

```csharp
public System.Nullable<System.DateTimeOffset> JobTokenExpiresAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeJobClaimResult.LeaseSeconds'></a>

## NodeJobClaimResult\.LeaseSeconds Property

Gets the number of seconds the claim stays valid without progress\.

```csharp
public int LeaseSeconds { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Classes.NodeJobClaimResult.Limits'></a>

## NodeJobClaimResult\.Limits Property

Gets the limits of the job\.

```csharp
public DiGi.Node.Classes.NodeJobLimits? Limits { get; }
```

#### Property Value
[NodeJobLimits](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobLimits 'DiGi\.Node\.Classes\.NodeJobLimits')

<a name='DiGi.Node.Classes.NodeJobClaimResult.Package'></a>

## NodeJobClaimResult\.Package Property

Gets the package to run\.

```csharp
public DiGi.Node.Classes.NodePackageReference? Package { get; }
```

#### Property Value
[NodePackageReference](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackageReference 'DiGi\.Node\.Classes\.NodePackageReference')

<a name='DiGi.Node.Classes.NodeJobClaimResult.Reservation'></a>

## NodeJobClaimResult\.Reservation Property

Gets what the job reserves\.

```csharp
public DiGi.Node.Classes.NodeJobReservation? Reservation { get; }
```

#### Property Value
[NodeJobReservation](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobReservation 'DiGi\.Node\.Classes\.NodeJobReservation')

<a name='DiGi.Node.Classes.NodeJobClaimResult.ResumeLimitSeconds'></a>

## NodeJobClaimResult\.ResumeLimitSeconds Property

Gets the number of seconds after which an interrupted job cannot be resumed\.

```csharp
public int ResumeLimitSeconds { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Classes.NodeJobClaimResult.ResumeWindowSeconds'></a>

## NodeJobClaimResult\.ResumeWindowSeconds Property

Gets the number of seconds an interrupted job waits for its machine only\.

```csharp
public int ResumeWindowSeconds { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Classes.NodeJobCompleteRequest'></a>

## NodeJobCompleteRequest Class

Reports that a job finished\.

```csharp
public class NodeJobCompleteRequest : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeJobCompleteRequest

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeJobCompleteRequest.NodeJobCompleteRequest(DiGi.Node.Classes.NodeJobCompleteRequest)'></a>

## NodeJobCompleteRequest\(NodeJobCompleteRequest\) Constructor

Initializes a new instance of the [NodeJobCompleteRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobCompleteRequest 'DiGi\.Node\.Classes\.NodeJobCompleteRequest') class as a copy of another instance\.

```csharp
public NodeJobCompleteRequest(DiGi.Node.Classes.NodeJobCompleteRequest? nodeJobCompleteRequest);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobCompleteRequest.NodeJobCompleteRequest(DiGi.Node.Classes.NodeJobCompleteRequest).nodeJobCompleteRequest'></a>

`nodeJobCompleteRequest` [NodeJobCompleteRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobCompleteRequest 'DiGi\.Node\.Classes\.NodeJobCompleteRequest')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeJobCompleteRequest.NodeJobCompleteRequest(System.Guid,string,string,DiGi.Node.Classes.NodeJobMeasures)'></a>

## NodeJobCompleteRequest\(Guid, string, string, NodeJobMeasures\) Constructor

Initializes a new instance of the [NodeJobCompleteRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobCompleteRequest 'DiGi\.Node\.Classes\.NodeJobCompleteRequest') class\.

```csharp
public NodeJobCompleteRequest(System.Guid claimId, string? resultJson, string? activityJson, DiGi.Node.Classes.NodeJobMeasures? measures);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobCompleteRequest.NodeJobCompleteRequest(System.Guid,string,string,DiGi.Node.Classes.NodeJobMeasures).claimId'></a>

`claimId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the claim\.

<a name='DiGi.Node.Classes.NodeJobCompleteRequest.NodeJobCompleteRequest(System.Guid,string,string,DiGi.Node.Classes.NodeJobMeasures).resultJson'></a>

`resultJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The result of the job, or null when the job produced none\.

<a name='DiGi.Node.Classes.NodeJobCompleteRequest.NodeJobCompleteRequest(System.Guid,string,string,DiGi.Node.Classes.NodeJobMeasures).activityJson'></a>

`activityJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

What the job read and wrote through the broker, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodeJobCompleteRequest.NodeJobCompleteRequest(System.Guid,string,string,DiGi.Node.Classes.NodeJobMeasures).measures'></a>

`measures` [NodeJobMeasures](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobMeasures 'DiGi\.Node\.Classes\.NodeJobMeasures')

What the job really used, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodeJobCompleteRequest.NodeJobCompleteRequest(System.Text.Json.Nodes.JsonObject)'></a>

## NodeJobCompleteRequest\(JsonObject\) Constructor

Initializes a new instance of the [NodeJobCompleteRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobCompleteRequest 'DiGi\.Node\.Classes\.NodeJobCompleteRequest') class from its JSON representation\.

```csharp
public NodeJobCompleteRequest(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobCompleteRequest.NodeJobCompleteRequest(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeJobCompleteRequest.ActivityJson'></a>

## NodeJobCompleteRequest\.ActivityJson Property

Gets what the job read and wrote through the broker, or null when it is unknown\.

```csharp
public string? ActivityJson { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeJobCompleteRequest.ClaimId'></a>

## NodeJobCompleteRequest\.ClaimId Property

Gets the id of the claim\.

```csharp
public System.Guid ClaimId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.Classes.NodeJobCompleteRequest.Measures'></a>

## NodeJobCompleteRequest\.Measures Property

Gets what the job really used, or null when it is unknown\.

```csharp
public DiGi.Node.Classes.NodeJobMeasures? Measures { get; }
```

#### Property Value
[NodeJobMeasures](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobMeasures 'DiGi\.Node\.Classes\.NodeJobMeasures')

<a name='DiGi.Node.Classes.NodeJobCompleteRequest.ResultJson'></a>

## NodeJobCompleteRequest\.ResultJson Property

Gets the result of the job, or null when the job produced none\.

```csharp
public string? ResultJson { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeJobCreateRequest'></a>

## NodeJobCreateRequest Class

Creates a job\.

```csharp
public class NodeJobCreateRequest : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeJobCreateRequest

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeJobCreateRequest.NodeJobCreateRequest(DiGi.Node.Classes.NodeJobCreateRequest)'></a>

## NodeJobCreateRequest\(NodeJobCreateRequest\) Constructor

Initializes a new instance of the [NodeJobCreateRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobCreateRequest 'DiGi\.Node\.Classes\.NodeJobCreateRequest') class as a copy of another instance\.

```csharp
public NodeJobCreateRequest(DiGi.Node.Classes.NodeJobCreateRequest? nodeJobCreateRequest);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobCreateRequest.NodeJobCreateRequest(DiGi.Node.Classes.NodeJobCreateRequest).nodeJobCreateRequest'></a>

`nodeJobCreateRequest` [NodeJobCreateRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobCreateRequest 'DiGi\.Node\.Classes\.NodeJobCreateRequest')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeJobCreateRequest.NodeJobCreateRequest(System.Guid,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,string,System.Guid)'></a>

## NodeJobCreateRequest\(Guid, NodeJobTarget, Nullable\<Guid\>, string, Guid\) Constructor

Initializes a new instance of the [NodeJobCreateRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobCreateRequest 'DiGi\.Node\.Classes\.NodeJobCreateRequest') class\.

```csharp
public NodeJobCreateRequest(System.Guid packageId, DiGi.Node.Enums.NodeJobTarget target, System.Nullable<System.Guid> nodeId, string? inputJson, System.Guid requestId);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobCreateRequest.NodeJobCreateRequest(System.Guid,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,string,System.Guid).packageId'></a>

`packageId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the package\.

<a name='DiGi.Node.Classes.NodeJobCreateRequest.NodeJobCreateRequest(System.Guid,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,string,System.Guid).target'></a>

`target` [NodeJobTarget](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeJobTarget 'DiGi\.Node\.Enums\.NodeJobTarget')

Which machines may run the job\.

<a name='DiGi.Node.Classes.NodeJobCreateRequest.NodeJobCreateRequest(System.Guid,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,string,System.Guid).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The machine, when the target is one machine\.

<a name='DiGi.Node.Classes.NodeJobCreateRequest.NodeJobCreateRequest(System.Guid,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,string,System.Guid).inputJson'></a>

`inputJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The input of the job\.

<a name='DiGi.Node.Classes.NodeJobCreateRequest.NodeJobCreateRequest(System.Guid,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,string,System.Guid).requestId'></a>

`requestId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

An id of the request; a repeat answers the job it already created\.

<a name='DiGi.Node.Classes.NodeJobCreateRequest.NodeJobCreateRequest(System.Text.Json.Nodes.JsonObject)'></a>

## NodeJobCreateRequest\(JsonObject\) Constructor

Initializes a new instance of the [NodeJobCreateRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobCreateRequest 'DiGi\.Node\.Classes\.NodeJobCreateRequest') class from its JSON representation\.

```csharp
public NodeJobCreateRequest(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobCreateRequest.NodeJobCreateRequest(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeJobCreateRequest.InputJson'></a>

## NodeJobCreateRequest\.InputJson Property

Gets the input of the job\.

```csharp
public string? InputJson { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeJobCreateRequest.NodeId'></a>

## NodeJobCreateRequest\.NodeId Property

Gets the machine, when the target is one machine\.

```csharp
public System.Nullable<System.Guid> NodeId { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeJobCreateRequest.PackageId'></a>

## NodeJobCreateRequest\.PackageId Property

Gets the id of the package\.

```csharp
public System.Guid PackageId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.Classes.NodeJobCreateRequest.RequestId'></a>

## NodeJobCreateRequest\.RequestId Property

Gets an id of the request; a repeat answers the job it already created\.

```csharp
public System.Guid RequestId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.Classes.NodeJobCreateRequest.Target'></a>

## NodeJobCreateRequest\.Target Property

Gets which machines may run the job\.

```csharp
public DiGi.Node.Enums.NodeJobTarget Target { get; }
```

#### Property Value
[NodeJobTarget](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeJobTarget 'DiGi\.Node\.Enums\.NodeJobTarget')

<a name='DiGi.Node.Classes.NodeJobDeliveryResult'></a>

## NodeJobDeliveryResult Class

A token that only uploads the outputs of a job that finished after its lease ended\.

```csharp
public class NodeJobDeliveryResult : DiGi.Core.Classes.SerializableResult, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableresult 'DiGi\.Core\.Classes\.SerializableResult') → NodeJobDeliveryResult

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeJobDeliveryResult.NodeJobDeliveryResult(DiGi.Node.Classes.NodeJobDeliveryResult)'></a>

## NodeJobDeliveryResult\(NodeJobDeliveryResult\) Constructor

Initializes a new instance of the [NodeJobDeliveryResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobDeliveryResult 'DiGi\.Node\.Classes\.NodeJobDeliveryResult') class as a copy of another instance\.

```csharp
public NodeJobDeliveryResult(DiGi.Node.Classes.NodeJobDeliveryResult? nodeJobDeliveryResult);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobDeliveryResult.NodeJobDeliveryResult(DiGi.Node.Classes.NodeJobDeliveryResult).nodeJobDeliveryResult'></a>

`nodeJobDeliveryResult` [NodeJobDeliveryResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobDeliveryResult 'DiGi\.Node\.Classes\.NodeJobDeliveryResult')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeJobDeliveryResult.NodeJobDeliveryResult(string,int)'></a>

## NodeJobDeliveryResult\(string, int\) Constructor

Initializes a new instance of the [NodeJobDeliveryResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobDeliveryResult 'DiGi\.Node\.Classes\.NodeJobDeliveryResult') class\.

```csharp
public NodeJobDeliveryResult(string? deliveryToken, int expiresIn);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobDeliveryResult.NodeJobDeliveryResult(string,int).deliveryToken'></a>

`deliveryToken` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The token\.

<a name='DiGi.Node.Classes.NodeJobDeliveryResult.NodeJobDeliveryResult(string,int).expiresIn'></a>

`expiresIn` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of seconds it stays valid\.

<a name='DiGi.Node.Classes.NodeJobDeliveryResult.NodeJobDeliveryResult(System.Text.Json.Nodes.JsonObject)'></a>

## NodeJobDeliveryResult\(JsonObject\) Constructor

Initializes a new instance of the [NodeJobDeliveryResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobDeliveryResult 'DiGi\.Node\.Classes\.NodeJobDeliveryResult') class from its JSON representation\.

```csharp
public NodeJobDeliveryResult(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobDeliveryResult.NodeJobDeliveryResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeJobDeliveryResult.DeliveryToken'></a>

## NodeJobDeliveryResult\.DeliveryToken Property

Gets the token\.

```csharp
public string? DeliveryToken { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeJobDeliveryResult.ExpiresIn'></a>

## NodeJobDeliveryResult\.ExpiresIn Property

Gets the number of seconds it stays valid\.

```csharp
public int ExpiresIn { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Classes.NodeJobDetailsResult'></a>

## NodeJobDetailsResult Class

One job with its last log lines\.

```csharp
public class NodeJobDetailsResult : DiGi.Core.Classes.SerializableResult, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableresult 'DiGi\.Core\.Classes\.SerializableResult') → NodeJobDetailsResult

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeJobDetailsResult.NodeJobDetailsResult(DiGi.Node.Classes.NodeJob,System.Collections.Generic.IEnumerable_string_)'></a>

## NodeJobDetailsResult\(NodeJob, IEnumerable\<string\>\) Constructor

Initializes a new instance of the [NodeJobDetailsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobDetailsResult 'DiGi\.Node\.Classes\.NodeJobDetailsResult') class\.

```csharp
public NodeJobDetailsResult(DiGi.Node.Classes.NodeJob? nodeJob, System.Collections.Generic.IEnumerable<string>? logLines);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobDetailsResult.NodeJobDetailsResult(DiGi.Node.Classes.NodeJob,System.Collections.Generic.IEnumerable_string_).nodeJob'></a>

`nodeJob` [NodeJob](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJob 'DiGi\.Node\.Classes\.NodeJob')

The job\.

<a name='DiGi.Node.Classes.NodeJobDetailsResult.NodeJobDetailsResult(DiGi.Node.Classes.NodeJob,System.Collections.Generic.IEnumerable_string_).logLines'></a>

`logLines` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The last log lines\.

<a name='DiGi.Node.Classes.NodeJobDetailsResult.NodeJobDetailsResult(DiGi.Node.Classes.NodeJobDetailsResult)'></a>

## NodeJobDetailsResult\(NodeJobDetailsResult\) Constructor

Initializes a new instance of the [NodeJobDetailsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobDetailsResult 'DiGi\.Node\.Classes\.NodeJobDetailsResult') class as a copy of another instance\.

```csharp
public NodeJobDetailsResult(DiGi.Node.Classes.NodeJobDetailsResult? nodeJobDetailsResult);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobDetailsResult.NodeJobDetailsResult(DiGi.Node.Classes.NodeJobDetailsResult).nodeJobDetailsResult'></a>

`nodeJobDetailsResult` [NodeJobDetailsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobDetailsResult 'DiGi\.Node\.Classes\.NodeJobDetailsResult')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeJobDetailsResult.NodeJobDetailsResult(System.Text.Json.Nodes.JsonObject)'></a>

## NodeJobDetailsResult\(JsonObject\) Constructor

Initializes a new instance of the [NodeJobDetailsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobDetailsResult 'DiGi\.Node\.Classes\.NodeJobDetailsResult') class from its JSON representation\.

```csharp
public NodeJobDetailsResult(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobDetailsResult.NodeJobDetailsResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeJobDetailsResult.LogLines'></a>

## NodeJobDetailsResult\.LogLines Property

Gets the last log lines\.

```csharp
public System.Collections.Generic.List<string>? LogLines { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.Classes.NodeJobDetailsResult.NodeJob'></a>

## NodeJobDetailsResult\.NodeJob Property

Gets the job\.

```csharp
public DiGi.Node.Classes.NodeJob? NodeJob { get; }
```

#### Property Value
[NodeJob](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJob 'DiGi\.Node\.Classes\.NodeJob')

<a name='DiGi.Node.Classes.NodeJobFailRequest'></a>

## NodeJobFailRequest Class

Reports that a job failed\.

```csharp
public class NodeJobFailRequest : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeJobFailRequest

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeJobFailRequest.NodeJobFailRequest(DiGi.Node.Classes.NodeJobFailRequest)'></a>

## NodeJobFailRequest\(NodeJobFailRequest\) Constructor

Initializes a new instance of the [NodeJobFailRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobFailRequest 'DiGi\.Node\.Classes\.NodeJobFailRequest') class as a copy of another instance\.

```csharp
public NodeJobFailRequest(DiGi.Node.Classes.NodeJobFailRequest? nodeJobFailRequest);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobFailRequest.NodeJobFailRequest(DiGi.Node.Classes.NodeJobFailRequest).nodeJobFailRequest'></a>

`nodeJobFailRequest` [NodeJobFailRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobFailRequest 'DiGi\.Node\.Classes\.NodeJobFailRequest')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeJobFailRequest.NodeJobFailRequest(System.Guid,DiGi.Node.Enums.NodeJobReason,string,string,string,string,DiGi.Node.Classes.NodeJobMeasures)'></a>

## NodeJobFailRequest\(Guid, NodeJobReason, string, string, string, string, NodeJobMeasures\) Constructor

Initializes a new instance of the [NodeJobFailRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobFailRequest 'DiGi\.Node\.Classes\.NodeJobFailRequest') class\.

```csharp
public NodeJobFailRequest(System.Guid claimId, DiGi.Node.Enums.NodeJobReason reason, string? errorType, string? message, string? details, string? activityJson, DiGi.Node.Classes.NodeJobMeasures? measures);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobFailRequest.NodeJobFailRequest(System.Guid,DiGi.Node.Enums.NodeJobReason,string,string,string,string,DiGi.Node.Classes.NodeJobMeasures).claimId'></a>

`claimId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the claim\.

<a name='DiGi.Node.Classes.NodeJobFailRequest.NodeJobFailRequest(System.Guid,DiGi.Node.Enums.NodeJobReason,string,string,string,string,DiGi.Node.Classes.NodeJobMeasures).reason'></a>

`reason` [NodeJobReason](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeJobReason 'DiGi\.Node\.Enums\.NodeJobReason')

Why the job failed\.

<a name='DiGi.Node.Classes.NodeJobFailRequest.NodeJobFailRequest(System.Guid,DiGi.Node.Enums.NodeJobReason,string,string,string,string,DiGi.Node.Classes.NodeJobMeasures).errorType'></a>

`errorType` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The type of the error, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodeJobFailRequest.NodeJobFailRequest(System.Guid,DiGi.Node.Enums.NodeJobReason,string,string,string,string,DiGi.Node.Classes.NodeJobMeasures).message'></a>

`message` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The message of the error, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodeJobFailRequest.NodeJobFailRequest(System.Guid,DiGi.Node.Enums.NodeJobReason,string,string,string,string,DiGi.Node.Classes.NodeJobMeasures).details'></a>

`details` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Further details of the error, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodeJobFailRequest.NodeJobFailRequest(System.Guid,DiGi.Node.Enums.NodeJobReason,string,string,string,string,DiGi.Node.Classes.NodeJobMeasures).activityJson'></a>

`activityJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

What the job read and wrote through the broker, or null\.

<a name='DiGi.Node.Classes.NodeJobFailRequest.NodeJobFailRequest(System.Guid,DiGi.Node.Enums.NodeJobReason,string,string,string,string,DiGi.Node.Classes.NodeJobMeasures).measures'></a>

`measures` [NodeJobMeasures](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobMeasures 'DiGi\.Node\.Classes\.NodeJobMeasures')

What the job really used, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodeJobFailRequest.NodeJobFailRequest(System.Text.Json.Nodes.JsonObject)'></a>

## NodeJobFailRequest\(JsonObject\) Constructor

Initializes a new instance of the [NodeJobFailRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobFailRequest 'DiGi\.Node\.Classes\.NodeJobFailRequest') class from its JSON representation\.

```csharp
public NodeJobFailRequest(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobFailRequest.NodeJobFailRequest(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeJobFailRequest.ActivityJson'></a>

## NodeJobFailRequest\.ActivityJson Property

Gets what the job read and wrote through the broker, or null\.

```csharp
public string? ActivityJson { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeJobFailRequest.ClaimId'></a>

## NodeJobFailRequest\.ClaimId Property

Gets the id of the claim\.

```csharp
public System.Guid ClaimId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.Classes.NodeJobFailRequest.Details'></a>

## NodeJobFailRequest\.Details Property

Gets further details of the error, or null when it is unknown\.

```csharp
public string? Details { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeJobFailRequest.ErrorType'></a>

## NodeJobFailRequest\.ErrorType Property

Gets the type of the error, or null when it is unknown\.

```csharp
public string? ErrorType { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeJobFailRequest.Measures'></a>

## NodeJobFailRequest\.Measures Property

Gets what the job really used, or null when it is unknown\.

```csharp
public DiGi.Node.Classes.NodeJobMeasures? Measures { get; }
```

#### Property Value
[NodeJobMeasures](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobMeasures 'DiGi\.Node\.Classes\.NodeJobMeasures')

<a name='DiGi.Node.Classes.NodeJobFailRequest.Message'></a>

## NodeJobFailRequest\.Message Property

Gets the message of the error, or null when it is unknown\.

```csharp
public string? Message { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeJobFailRequest.Reason'></a>

## NodeJobFailRequest\.Reason Property

Gets why the job failed\.

```csharp
public DiGi.Node.Enums.NodeJobReason Reason { get; }
```

#### Property Value
[NodeJobReason](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeJobReason 'DiGi\.Node\.Enums\.NodeJobReason')

<a name='DiGi.Node.Classes.NodeJobLimits'></a>

## NodeJobLimits Class

The limits of a claimed job\.

```csharp
public class NodeJobLimits : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeJobLimits

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeJobLimits.NodeJobLimits(DiGi.Node.Classes.NodeJobLimits)'></a>

## NodeJobLimits\(NodeJobLimits\) Constructor

Initializes a new instance of the [NodeJobLimits](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobLimits 'DiGi\.Node\.Classes\.NodeJobLimits') class as a copy of another instance\.

```csharp
public NodeJobLimits(DiGi.Node.Classes.NodeJobLimits? nodeJobLimits);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobLimits.NodeJobLimits(DiGi.Node.Classes.NodeJobLimits).nodeJobLimits'></a>

`nodeJobLimits` [NodeJobLimits](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobLimits 'DiGi\.Node\.Classes\.NodeJobLimits')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeJobLimits.NodeJobLimits(System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_)'></a>

## NodeJobLimits\(Nullable\<int\>, Nullable\<int\>, Nullable\<int\>, Nullable\<int\>\) Constructor

Initializes a new instance of the [NodeJobLimits](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobLimits 'DiGi\.Node\.Classes\.NodeJobLimits') class\.

```csharp
public NodeJobLimits(System.Nullable<int> wallClockMinutes, System.Nullable<int> memoryMiB, System.Nullable<int> maxCpuPercent, System.Nullable<int> outputMiB);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobLimits.NodeJobLimits(System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_).wallClockMinutes'></a>

`wallClockMinutes` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The longest run time in minutes, or null when it is unlimited\.

<a name='DiGi.Node.Classes.NodeJobLimits.NodeJobLimits(System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_).memoryMiB'></a>

`memoryMiB` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The memory limit in MiB, or null when it is unlimited\.

<a name='DiGi.Node.Classes.NodeJobLimits.NodeJobLimits(System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_).maxCpuPercent'></a>

`maxCpuPercent` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The largest share of the processor in percent, or null when it is unlimited\.

<a name='DiGi.Node.Classes.NodeJobLimits.NodeJobLimits(System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_).outputMiB'></a>

`outputMiB` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The largest output in MiB, or null when it is unlimited\.

<a name='DiGi.Node.Classes.NodeJobLimits.NodeJobLimits(System.Text.Json.Nodes.JsonObject)'></a>

## NodeJobLimits\(JsonObject\) Constructor

Initializes a new instance of the [NodeJobLimits](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobLimits 'DiGi\.Node\.Classes\.NodeJobLimits') class from its JSON representation\.

```csharp
public NodeJobLimits(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobLimits.NodeJobLimits(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeJobLimits.MaxCpuPercent'></a>

## NodeJobLimits\.MaxCpuPercent Property

Gets the largest share of the processor in percent, or null when it is unlimited\.

```csharp
public System.Nullable<int> MaxCpuPercent { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeJobLimits.MemoryMiB'></a>

## NodeJobLimits\.MemoryMiB Property

Gets the memory limit in MiB, or null when it is unlimited\.

```csharp
public System.Nullable<int> MemoryMiB { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeJobLimits.OutputMiB'></a>

## NodeJobLimits\.OutputMiB Property

Gets the largest output in MiB, or null when it is unlimited\.

```csharp
public System.Nullable<int> OutputMiB { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeJobLimits.WallClockMinutes'></a>

## NodeJobLimits\.WallClockMinutes Property

Gets the longest run time in minutes, or null when it is unlimited\.

```csharp
public System.Nullable<int> WallClockMinutes { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeJobMeasures'></a>

## NodeJobMeasures Class

What one claim of a job really used\. The tray sends it once, when the claim ends\. Every unknown value is null, never 0\.

```csharp
public class NodeJobMeasures : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeJobMeasures

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeJobMeasures.NodeJobMeasures(DiGi.Node.Classes.NodeJobMeasures)'></a>

## NodeJobMeasures\(NodeJobMeasures\) Constructor

Initializes a new instance of the [NodeJobMeasures](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobMeasures 'DiGi\.Node\.Classes\.NodeJobMeasures') class as a copy of another instance\.

```csharp
public NodeJobMeasures(DiGi.Node.Classes.NodeJobMeasures? nodeJobMeasures);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobMeasures.NodeJobMeasures(DiGi.Node.Classes.NodeJobMeasures).nodeJobMeasures'></a>

`nodeJobMeasures` [NodeJobMeasures](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobMeasures 'DiGi\.Node\.Classes\.NodeJobMeasures')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeJobMeasures.NodeJobMeasures(System.Nullable_int_,System.Nullable_double_,System.Nullable_double_,System.Nullable_long_,System.Nullable_long_,System.Nullable_int_,System.Nullable_int_,System.Nullable_long_)'></a>

## NodeJobMeasures\(Nullable\<int\>, Nullable\<double\>, Nullable\<double\>, Nullable\<long\>, Nullable\<long\>, Nullable\<int\>, Nullable\<int\>, Nullable\<long\>\) Constructor

Initializes a new instance of the [NodeJobMeasures](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobMeasures 'DiGi\.Node\.Classes\.NodeJobMeasures') class\.

```csharp
public NodeJobMeasures(System.Nullable<int> peakMemoryMiB, System.Nullable<double> cpuSeconds, System.Nullable<double> runSeconds, System.Nullable<long> inputBytes, System.Nullable<long> outputBytes, System.Nullable<int> grantedThreads, System.Nullable<int> speedSingle, System.Nullable<long> units);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobMeasures.NodeJobMeasures(System.Nullable_int_,System.Nullable_double_,System.Nullable_double_,System.Nullable_long_,System.Nullable_long_,System.Nullable_int_,System.Nullable_int_,System.Nullable_long_).peakMemoryMiB'></a>

`peakMemoryMiB` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The highest memory of all processes of the job in MiB\.

<a name='DiGi.Node.Classes.NodeJobMeasures.NodeJobMeasures(System.Nullable_int_,System.Nullable_double_,System.Nullable_double_,System.Nullable_long_,System.Nullable_long_,System.Nullable_int_,System.Nullable_int_,System.Nullable_long_).cpuSeconds'></a>

`cpuSeconds` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The processor time of all processes in seconds\.

<a name='DiGi.Node.Classes.NodeJobMeasures.NodeJobMeasures(System.Nullable_int_,System.Nullable_double_,System.Nullable_double_,System.Nullable_long_,System.Nullable_long_,System.Nullable_int_,System.Nullable_int_,System.Nullable_long_).runSeconds'></a>

`runSeconds` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The time from the start to the end of the worker in seconds, without time asleep or offline\.

<a name='DiGi.Node.Classes.NodeJobMeasures.NodeJobMeasures(System.Nullable_int_,System.Nullable_double_,System.Nullable_double_,System.Nullable_long_,System.Nullable_long_,System.Nullable_int_,System.Nullable_int_,System.Nullable_long_).inputBytes'></a>

`inputBytes` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The number of bytes really received; an input from the cache counts 0\.

<a name='DiGi.Node.Classes.NodeJobMeasures.NodeJobMeasures(System.Nullable_int_,System.Nullable_double_,System.Nullable_double_,System.Nullable_long_,System.Nullable_long_,System.Nullable_int_,System.Nullable_int_,System.Nullable_long_).outputBytes'></a>

`outputBytes` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The number of bytes really sent\.

<a name='DiGi.Node.Classes.NodeJobMeasures.NodeJobMeasures(System.Nullable_int_,System.Nullable_double_,System.Nullable_double_,System.Nullable_long_,System.Nullable_long_,System.Nullable_int_,System.Nullable_int_,System.Nullable_long_).grantedThreads'></a>

`grantedThreads` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The number of threads granted to the job\.

<a name='DiGi.Node.Classes.NodeJobMeasures.NodeJobMeasures(System.Nullable_int_,System.Nullable_double_,System.Nullable_double_,System.Nullable_long_,System.Nullable_long_,System.Nullable_int_,System.Nullable_int_,System.Nullable_long_).speedSingle'></a>

`speedSingle` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The single\-thread score of the machine at that time\.

<a name='DiGi.Node.Classes.NodeJobMeasures.NodeJobMeasures(System.Nullable_int_,System.Nullable_double_,System.Nullable_double_,System.Nullable_long_,System.Nullable_long_,System.Nullable_int_,System.Nullable_int_,System.Nullable_long_).units'></a>

`units` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The number of units of work done\.

<a name='DiGi.Node.Classes.NodeJobMeasures.NodeJobMeasures(System.Text.Json.Nodes.JsonObject)'></a>

## NodeJobMeasures\(JsonObject\) Constructor

Initializes a new instance of the [NodeJobMeasures](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobMeasures 'DiGi\.Node\.Classes\.NodeJobMeasures') class from its JSON representation\.

```csharp
public NodeJobMeasures(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobMeasures.NodeJobMeasures(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeJobMeasures.CpuSeconds'></a>

## NodeJobMeasures\.CpuSeconds Property

Gets the processor time of all processes in seconds\.

```csharp
public System.Nullable<double> CpuSeconds { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeJobMeasures.GrantedThreads'></a>

## NodeJobMeasures\.GrantedThreads Property

Gets the number of threads granted to the job\.

```csharp
public System.Nullable<int> GrantedThreads { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeJobMeasures.InputBytes'></a>

## NodeJobMeasures\.InputBytes Property

Gets the number of bytes really received; an input from the cache counts 0\.

```csharp
public System.Nullable<long> InputBytes { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeJobMeasures.OutputBytes'></a>

## NodeJobMeasures\.OutputBytes Property

Gets the number of bytes really sent\.

```csharp
public System.Nullable<long> OutputBytes { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeJobMeasures.PeakMemoryMiB'></a>

## NodeJobMeasures\.PeakMemoryMiB Property

Gets the highest memory of all processes of the job in MiB\.

```csharp
public System.Nullable<int> PeakMemoryMiB { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeJobMeasures.RunSeconds'></a>

## NodeJobMeasures\.RunSeconds Property

Gets the time from the start to the end of the worker in seconds, without time asleep or offline\.

```csharp
public System.Nullable<double> RunSeconds { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeJobMeasures.SpeedSingle'></a>

## NodeJobMeasures\.SpeedSingle Property

Gets the single\-thread score of the machine at that time\.

```csharp
public System.Nullable<int> SpeedSingle { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeJobMeasures.Units'></a>

## NodeJobMeasures\.Units Property

Gets the number of units of work done\.

```csharp
public System.Nullable<long> Units { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeJobOwner'></a>

## NodeJobOwner Class

The account a claimed job belongs to\.

```csharp
public class NodeJobOwner : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeJobOwner

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeJobOwner.NodeJobOwner(bool,string,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_)'></a>

## NodeJobOwner\(bool, string, Nullable\<Guid\>, Nullable\<DateTimeOffset\>\) Constructor

Initializes a new instance of the [NodeJobOwner](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobOwner 'DiGi\.Node\.Classes\.NodeJobOwner') class\.

```csharp
public NodeJobOwner(bool isNodeOwner, string? maskedEmail, System.Nullable<System.Guid> accessId, System.Nullable<System.DateTimeOffset> acceptedAt);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobOwner.NodeJobOwner(bool,string,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_).isNodeOwner'></a>

`isNodeOwner` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The answer whether the account owns the machine\.

<a name='DiGi.Node.Classes.NodeJobOwner.NodeJobOwner(bool,string,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_).maskedEmail'></a>

`maskedEmail` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The masked e\-mail address of the account, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodeJobOwner.NodeJobOwner(bool,string,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_).accessId'></a>

`accessId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The id of its access grant, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodeJobOwner.NodeJobOwner(bool,string,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_).acceptedAt'></a>

`acceptedAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The time it accepted the grant, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodeJobOwner.NodeJobOwner(DiGi.Node.Classes.NodeJobOwner)'></a>

## NodeJobOwner\(NodeJobOwner\) Constructor

Initializes a new instance of the [NodeJobOwner](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobOwner 'DiGi\.Node\.Classes\.NodeJobOwner') class as a copy of another instance\.

```csharp
public NodeJobOwner(DiGi.Node.Classes.NodeJobOwner? nodeJobOwner);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobOwner.NodeJobOwner(DiGi.Node.Classes.NodeJobOwner).nodeJobOwner'></a>

`nodeJobOwner` [NodeJobOwner](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobOwner 'DiGi\.Node\.Classes\.NodeJobOwner')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeJobOwner.NodeJobOwner(System.Text.Json.Nodes.JsonObject)'></a>

## NodeJobOwner\(JsonObject\) Constructor

Initializes a new instance of the [NodeJobOwner](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobOwner 'DiGi\.Node\.Classes\.NodeJobOwner') class from its JSON representation\.

```csharp
public NodeJobOwner(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobOwner.NodeJobOwner(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeJobOwner.AcceptedAt'></a>

## NodeJobOwner\.AcceptedAt Property

Gets the time it accepted the grant, or null when it is unknown\.

```csharp
public System.Nullable<System.DateTimeOffset> AcceptedAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeJobOwner.AccessId'></a>

## NodeJobOwner\.AccessId Property

Gets the id of its access grant, or null when it is unknown\.

```csharp
public System.Nullable<System.Guid> AccessId { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeJobOwner.IsNodeOwner'></a>

## NodeJobOwner\.IsNodeOwner Property

Gets the answer whether the account owns the machine\.

```csharp
public bool IsNodeOwner { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.Classes.NodeJobOwner.MaskedEmail'></a>

## NodeJobOwner\.MaskedEmail Property

Gets the masked e\-mail address of the account, or null when it is unknown\.

```csharp
public string? MaskedEmail { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeJobProgressRequest'></a>

## NodeJobProgressRequest Class

The progress of a running job; it renews the lease\.

```csharp
public class NodeJobProgressRequest : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeJobProgressRequest

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeJobProgressRequest.NodeJobProgressRequest(DiGi.Node.Classes.NodeJobProgressRequest)'></a>

## NodeJobProgressRequest\(NodeJobProgressRequest\) Constructor

Initializes a new instance of the [NodeJobProgressRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobProgressRequest 'DiGi\.Node\.Classes\.NodeJobProgressRequest') class as a copy of another instance\.

```csharp
public NodeJobProgressRequest(DiGi.Node.Classes.NodeJobProgressRequest? nodeJobProgressRequest);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobProgressRequest.NodeJobProgressRequest(DiGi.Node.Classes.NodeJobProgressRequest).nodeJobProgressRequest'></a>

`nodeJobProgressRequest` [NodeJobProgressRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobProgressRequest 'DiGi\.Node\.Classes\.NodeJobProgressRequest')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeJobProgressRequest.NodeJobProgressRequest(System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_int_,System.Nullable_int_)'></a>

## NodeJobProgressRequest\(Guid, int, Nullable\<long\>, Nullable\<long\>, string, IEnumerable\<string\>, string, int, Nullable\<int\>, Nullable\<int\>\) Constructor

Initializes a new instance of the [NodeJobProgressRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobProgressRequest 'DiGi\.Node\.Classes\.NodeJobProgressRequest') class\.

```csharp
public NodeJobProgressRequest(System.Guid claimId, int seq, System.Nullable<long> current, System.Nullable<long> total, string? message, System.Collections.Generic.IEnumerable<string>? logLines, string? checkpointJson, int checkpointSeq, System.Nullable<int> cpuPercent, System.Nullable<int> availableMemoryMiB);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobProgressRequest.NodeJobProgressRequest(System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_int_,System.Nullable_int_).claimId'></a>

`claimId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the claim\.

<a name='DiGi.Node.Classes.NodeJobProgressRequest.NodeJobProgressRequest(System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_int_,System.Nullable_int_).seq'></a>

`seq` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of the message; an older one is ignored\.

<a name='DiGi.Node.Classes.NodeJobProgressRequest.NodeJobProgressRequest(System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_int_,System.Nullable_int_).current'></a>

`current` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The work done\.

<a name='DiGi.Node.Classes.NodeJobProgressRequest.NodeJobProgressRequest(System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_int_,System.Nullable_int_).total'></a>

`total` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The work in total\.

<a name='DiGi.Node.Classes.NodeJobProgressRequest.NodeJobProgressRequest(System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_int_,System.Nullable_int_).message'></a>

`message` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

A short text about the progress\.

<a name='DiGi.Node.Classes.NodeJobProgressRequest.NodeJobProgressRequest(System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_int_,System.Nullable_int_).logLines'></a>

`logLines` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

New log lines\.

<a name='DiGi.Node.Classes.NodeJobProgressRequest.NodeJobProgressRequest(System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_int_,System.Nullable_int_).checkpointJson'></a>

`checkpointJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

A checkpoint to resume from, or null\.

<a name='DiGi.Node.Classes.NodeJobProgressRequest.NodeJobProgressRequest(System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_int_,System.Nullable_int_).checkpointSeq'></a>

`checkpointSeq` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of the checkpoint; an older one is ignored\.

<a name='DiGi.Node.Classes.NodeJobProgressRequest.NodeJobProgressRequest(System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_int_,System.Nullable_int_).cpuPercent'></a>

`cpuPercent` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The processor use of the whole machine in percent\.

<a name='DiGi.Node.Classes.NodeJobProgressRequest.NodeJobProgressRequest(System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_int_,System.Nullable_int_).availableMemoryMiB'></a>

`availableMemoryMiB` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The free physical memory in MiB\.

<a name='DiGi.Node.Classes.NodeJobProgressRequest.NodeJobProgressRequest(System.Text.Json.Nodes.JsonObject)'></a>

## NodeJobProgressRequest\(JsonObject\) Constructor

Initializes a new instance of the [NodeJobProgressRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobProgressRequest 'DiGi\.Node\.Classes\.NodeJobProgressRequest') class from its JSON representation\.

```csharp
public NodeJobProgressRequest(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobProgressRequest.NodeJobProgressRequest(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeJobProgressRequest.AvailableMemoryMiB'></a>

## NodeJobProgressRequest\.AvailableMemoryMiB Property

Gets the free physical memory in MiB\.

```csharp
public System.Nullable<int> AvailableMemoryMiB { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeJobProgressRequest.CheckpointJson'></a>

## NodeJobProgressRequest\.CheckpointJson Property

Gets a checkpoint to resume from, or null\.

```csharp
public string? CheckpointJson { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeJobProgressRequest.CheckpointSeq'></a>

## NodeJobProgressRequest\.CheckpointSeq Property

Gets the number of the checkpoint; an older one is ignored\.

```csharp
public int CheckpointSeq { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Classes.NodeJobProgressRequest.ClaimId'></a>

## NodeJobProgressRequest\.ClaimId Property

Gets the id of the claim\.

```csharp
public System.Guid ClaimId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.Classes.NodeJobProgressRequest.CpuPercent'></a>

## NodeJobProgressRequest\.CpuPercent Property

Gets the processor use of the whole machine in percent\.

```csharp
public System.Nullable<int> CpuPercent { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeJobProgressRequest.Current'></a>

## NodeJobProgressRequest\.Current Property

Gets the work done\.

```csharp
public System.Nullable<long> Current { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeJobProgressRequest.LogLines'></a>

## NodeJobProgressRequest\.LogLines Property

Gets new log lines\.

```csharp
public System.Collections.Generic.List<string>? LogLines { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.Classes.NodeJobProgressRequest.Message'></a>

## NodeJobProgressRequest\.Message Property

Gets a short text about the progress\.

```csharp
public string? Message { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeJobProgressRequest.Seq'></a>

## NodeJobProgressRequest\.Seq Property

Gets the number of the message; an older one is ignored\.

```csharp
public int Seq { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Classes.NodeJobProgressRequest.Total'></a>

## NodeJobProgressRequest\.Total Property

Gets the work in total\.

```csharp
public System.Nullable<long> Total { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeJobProgressResult'></a>

## NodeJobProgressResult Class

The answer to a progress message\.

```csharp
public class NodeJobProgressResult : DiGi.Core.Classes.SerializableResult, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableresult 'DiGi\.Core\.Classes\.SerializableResult') → NodeJobProgressResult

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeJobProgressResult.NodeJobProgressResult(bool,DiGi.Node.Enums.NodeJobReason,int,string,System.Nullable_System.DateTimeOffset_)'></a>

## NodeJobProgressResult\(bool, NodeJobReason, int, string, Nullable\<DateTimeOffset\>\) Constructor

Initializes a new instance of the [NodeJobProgressResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobProgressResult 'DiGi\.Node\.Classes\.NodeJobProgressResult') class\.

```csharp
public NodeJobProgressResult(bool cancel, DiGi.Node.Enums.NodeJobReason reason, int leaseSeconds, string? jobToken, System.Nullable<System.DateTimeOffset> jobTokenExpiresAt);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobProgressResult.NodeJobProgressResult(bool,DiGi.Node.Enums.NodeJobReason,int,string,System.Nullable_System.DateTimeOffset_).cancel'></a>

`cancel` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The answer whether the machine must stop the job\.

<a name='DiGi.Node.Classes.NodeJobProgressResult.NodeJobProgressResult(bool,DiGi.Node.Enums.NodeJobReason,int,string,System.Nullable_System.DateTimeOffset_).reason'></a>

`reason` [NodeJobReason](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeJobReason 'DiGi\.Node\.Enums\.NodeJobReason')

Why it must stop\.

<a name='DiGi.Node.Classes.NodeJobProgressResult.NodeJobProgressResult(bool,DiGi.Node.Enums.NodeJobReason,int,string,System.Nullable_System.DateTimeOffset_).leaseSeconds'></a>

`leaseSeconds` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of seconds the lease now lasts\.

<a name='DiGi.Node.Classes.NodeJobProgressResult.NodeJobProgressResult(bool,DiGi.Node.Enums.NodeJobReason,int,string,System.Nullable_System.DateTimeOffset_).jobToken'></a>

`jobToken` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

A renewed job token, or null\.

<a name='DiGi.Node.Classes.NodeJobProgressResult.NodeJobProgressResult(bool,DiGi.Node.Enums.NodeJobReason,int,string,System.Nullable_System.DateTimeOffset_).jobTokenExpiresAt'></a>

`jobTokenExpiresAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The time the token expires\.

<a name='DiGi.Node.Classes.NodeJobProgressResult.NodeJobProgressResult(DiGi.Node.Classes.NodeJobProgressResult)'></a>

## NodeJobProgressResult\(NodeJobProgressResult\) Constructor

Initializes a new instance of the [NodeJobProgressResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobProgressResult 'DiGi\.Node\.Classes\.NodeJobProgressResult') class as a copy of another instance\.

```csharp
public NodeJobProgressResult(DiGi.Node.Classes.NodeJobProgressResult? nodeJobProgressResult);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobProgressResult.NodeJobProgressResult(DiGi.Node.Classes.NodeJobProgressResult).nodeJobProgressResult'></a>

`nodeJobProgressResult` [NodeJobProgressResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobProgressResult 'DiGi\.Node\.Classes\.NodeJobProgressResult')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeJobProgressResult.NodeJobProgressResult(System.Text.Json.Nodes.JsonObject)'></a>

## NodeJobProgressResult\(JsonObject\) Constructor

Initializes a new instance of the [NodeJobProgressResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobProgressResult 'DiGi\.Node\.Classes\.NodeJobProgressResult') class from its JSON representation\.

```csharp
public NodeJobProgressResult(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobProgressResult.NodeJobProgressResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeJobProgressResult.Cancel'></a>

## NodeJobProgressResult\.Cancel Property

Gets the answer whether the machine must stop the job\.

```csharp
public bool Cancel { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.Classes.NodeJobProgressResult.JobToken'></a>

## NodeJobProgressResult\.JobToken Property

Gets a renewed job token, or null\.

```csharp
public string? JobToken { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeJobProgressResult.JobTokenExpiresAt'></a>

## NodeJobProgressResult\.JobTokenExpiresAt Property

Gets the time the token expires\.

```csharp
public System.Nullable<System.DateTimeOffset> JobTokenExpiresAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeJobProgressResult.LeaseSeconds'></a>

## NodeJobProgressResult\.LeaseSeconds Property

Gets the number of seconds the lease now lasts\.

```csharp
public int LeaseSeconds { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Classes.NodeJobProgressResult.Reason'></a>

## NodeJobProgressResult\.Reason Property

Gets why it must stop\.

```csharp
public DiGi.Node.Enums.NodeJobReason Reason { get; }
```

#### Property Value
[NodeJobReason](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeJobReason 'DiGi\.Node\.Enums\.NodeJobReason')

<a name='DiGi.Node.Classes.NodeJobRequest'></a>

## NodeJobRequest Class

The body of a request about a claimed job that carries nothing but the claim\.

```csharp
public class NodeJobRequest : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeJobRequest

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeJobRequest.NodeJobRequest(DiGi.Node.Classes.NodeJobRequest)'></a>

## NodeJobRequest\(NodeJobRequest\) Constructor

Initializes a new instance of the [NodeJobRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobRequest 'DiGi\.Node\.Classes\.NodeJobRequest') class as a copy of another instance\.

```csharp
public NodeJobRequest(DiGi.Node.Classes.NodeJobRequest? nodeJobRequest);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobRequest.NodeJobRequest(DiGi.Node.Classes.NodeJobRequest).nodeJobRequest'></a>

`nodeJobRequest` [NodeJobRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobRequest 'DiGi\.Node\.Classes\.NodeJobRequest')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeJobRequest.NodeJobRequest(System.Guid)'></a>

## NodeJobRequest\(Guid\) Constructor

Initializes a new instance of the [NodeJobRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobRequest 'DiGi\.Node\.Classes\.NodeJobRequest') class\.

```csharp
public NodeJobRequest(System.Guid claimId);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobRequest.NodeJobRequest(System.Guid).claimId'></a>

`claimId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the claim\.

<a name='DiGi.Node.Classes.NodeJobRequest.NodeJobRequest(System.Text.Json.Nodes.JsonObject)'></a>

## NodeJobRequest\(JsonObject\) Constructor

Initializes a new instance of the [NodeJobRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobRequest 'DiGi\.Node\.Classes\.NodeJobRequest') class from its JSON representation\.

```csharp
public NodeJobRequest(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobRequest.NodeJobRequest(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeJobRequest.ClaimId'></a>

## NodeJobRequest\.ClaimId Property

Gets the id of the claim\.

```csharp
public System.Guid ClaimId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.Classes.NodeJobRerunRequest'></a>

## NodeJobRerunRequest Class

Runs an ended job again\.

```csharp
public class NodeJobRerunRequest : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeJobRerunRequest

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeJobRerunRequest.NodeJobRerunRequest(DiGi.Node.Classes.NodeJobRerunRequest)'></a>

## NodeJobRerunRequest\(NodeJobRerunRequest\) Constructor

Initializes a new instance of the [NodeJobRerunRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobRerunRequest 'DiGi\.Node\.Classes\.NodeJobRerunRequest') class as a copy of another instance\.

```csharp
public NodeJobRerunRequest(DiGi.Node.Classes.NodeJobRerunRequest? nodeJobRerunRequest);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobRerunRequest.NodeJobRerunRequest(DiGi.Node.Classes.NodeJobRerunRequest).nodeJobRerunRequest'></a>

`nodeJobRerunRequest` [NodeJobRerunRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobRerunRequest 'DiGi\.Node\.Classes\.NodeJobRerunRequest')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeJobRerunRequest.NodeJobRerunRequest(System.Nullable_System.Guid_,System.Nullable_System.Guid_)'></a>

## NodeJobRerunRequest\(Nullable\<Guid\>, Nullable\<Guid\>\) Constructor

Initializes a new instance of the [NodeJobRerunRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobRerunRequest 'DiGi\.Node\.Classes\.NodeJobRerunRequest') class\.

```csharp
public NodeJobRerunRequest(System.Nullable<System.Guid> packageId, System.Nullable<System.Guid> requestId);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobRerunRequest.NodeJobRerunRequest(System.Nullable_System.Guid_,System.Nullable_System.Guid_).packageId'></a>

`packageId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

Another package version to run, or null for the same one\.

<a name='DiGi.Node.Classes.NodeJobRerunRequest.NodeJobRerunRequest(System.Nullable_System.Guid_,System.Nullable_System.Guid_).requestId'></a>

`requestId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

An id of the request; a repeat answers the job it already created\.

<a name='DiGi.Node.Classes.NodeJobRerunRequest.NodeJobRerunRequest(System.Text.Json.Nodes.JsonObject)'></a>

## NodeJobRerunRequest\(JsonObject\) Constructor

Initializes a new instance of the [NodeJobRerunRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobRerunRequest 'DiGi\.Node\.Classes\.NodeJobRerunRequest') class from its JSON representation\.

```csharp
public NodeJobRerunRequest(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobRerunRequest.NodeJobRerunRequest(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeJobRerunRequest.PackageId'></a>

## NodeJobRerunRequest\.PackageId Property

Gets another package version to run, or null for the same one\.

```csharp
public System.Nullable<System.Guid> PackageId { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeJobRerunRequest.RequestId'></a>

## NodeJobRerunRequest\.RequestId Property

Gets an id of the request; a repeat answers the job it already created\.

```csharp
public System.Nullable<System.Guid> RequestId { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeJobReservation'></a>

## NodeJobReservation Class

What a claimed job reserves of the machine budget\.

```csharp
public class NodeJobReservation : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeJobReservation

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeJobReservation.NodeJobReservation(DiGi.Node.Classes.NodeJobReservation)'></a>

## NodeJobReservation\(NodeJobReservation\) Constructor

Initializes a new instance of the [NodeJobReservation](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobReservation 'DiGi\.Node\.Classes\.NodeJobReservation') class as a copy of another instance\.

```csharp
public NodeJobReservation(DiGi.Node.Classes.NodeJobReservation? nodeJobReservation);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobReservation.NodeJobReservation(DiGi.Node.Classes.NodeJobReservation).nodeJobReservation'></a>

`nodeJobReservation` [NodeJobReservation](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobReservation 'DiGi\.Node\.Classes\.NodeJobReservation')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeJobReservation.NodeJobReservation(int,int,int,int)'></a>

## NodeJobReservation\(int, int, int, int\) Constructor

Initializes a new instance of the [NodeJobReservation](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobReservation 'DiGi\.Node\.Classes\.NodeJobReservation') class\.

```csharp
public NodeJobReservation(int threads, int memoryMiB, int diskGiB, int processes);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobReservation.NodeJobReservation(int,int,int,int).threads'></a>

`threads` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of threads\.

<a name='DiGi.Node.Classes.NodeJobReservation.NodeJobReservation(int,int,int,int).memoryMiB'></a>

`memoryMiB` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The memory in MiB\.

<a name='DiGi.Node.Classes.NodeJobReservation.NodeJobReservation(int,int,int,int).diskGiB'></a>

`diskGiB` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The disk space in GiB\.

<a name='DiGi.Node.Classes.NodeJobReservation.NodeJobReservation(int,int,int,int).processes'></a>

`processes` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of processes\.

<a name='DiGi.Node.Classes.NodeJobReservation.NodeJobReservation(System.Text.Json.Nodes.JsonObject)'></a>

## NodeJobReservation\(JsonObject\) Constructor

Initializes a new instance of the [NodeJobReservation](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobReservation 'DiGi\.Node\.Classes\.NodeJobReservation') class from its JSON representation\.

```csharp
public NodeJobReservation(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobReservation.NodeJobReservation(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeJobReservation.DiskGiB'></a>

## NodeJobReservation\.DiskGiB Property

Gets the disk space in GiB\.

```csharp
public int DiskGiB { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Classes.NodeJobReservation.MemoryMiB'></a>

## NodeJobReservation\.MemoryMiB Property

Gets the memory in MiB\.

```csharp
public int MemoryMiB { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Classes.NodeJobReservation.Processes'></a>

## NodeJobReservation\.Processes Property

Gets the number of processes\.

```csharp
public int Processes { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Classes.NodeJobReservation.Threads'></a>

## NodeJobReservation\.Threads Property

Gets the number of threads\.

```csharp
public int Threads { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Classes.NodeJobResumeRequest'></a>

## NodeJobResumeRequest Class

Takes an interrupted job back\.

```csharp
public class NodeJobResumeRequest : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeJobResumeRequest

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeJobResumeRequest.NodeJobResumeRequest(DiGi.Node.Classes.NodeJobResumeRequest)'></a>

## NodeJobResumeRequest\(NodeJobResumeRequest\) Constructor

Initializes a new instance of the [NodeJobResumeRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobResumeRequest 'DiGi\.Node\.Classes\.NodeJobResumeRequest') class as a copy of another instance\.

```csharp
public NodeJobResumeRequest(DiGi.Node.Classes.NodeJobResumeRequest? nodeJobResumeRequest);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobResumeRequest.NodeJobResumeRequest(DiGi.Node.Classes.NodeJobResumeRequest).nodeJobResumeRequest'></a>

`nodeJobResumeRequest` [NodeJobResumeRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobResumeRequest 'DiGi\.Node\.Classes\.NodeJobResumeRequest')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeJobResumeRequest.NodeJobResumeRequest(System.Guid,bool)'></a>

## NodeJobResumeRequest\(Guid, bool\) Constructor

Initializes a new instance of the [NodeJobResumeRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobResumeRequest 'DiGi\.Node\.Classes\.NodeJobResumeRequest') class\.

```csharp
public NodeJobResumeRequest(System.Guid claimId, bool workerAlive);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobResumeRequest.NodeJobResumeRequest(System.Guid,bool).claimId'></a>

`claimId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the claim\.

<a name='DiGi.Node.Classes.NodeJobResumeRequest.NodeJobResumeRequest(System.Guid,bool).workerAlive'></a>

`workerAlive` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The answer whether the worker process still runs\.

<a name='DiGi.Node.Classes.NodeJobResumeRequest.NodeJobResumeRequest(System.Text.Json.Nodes.JsonObject)'></a>

## NodeJobResumeRequest\(JsonObject\) Constructor

Initializes a new instance of the [NodeJobResumeRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobResumeRequest 'DiGi\.Node\.Classes\.NodeJobResumeRequest') class from its JSON representation\.

```csharp
public NodeJobResumeRequest(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobResumeRequest.NodeJobResumeRequest(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeJobResumeRequest.ClaimId'></a>

## NodeJobResumeRequest\.ClaimId Property

Gets the id of the claim\.

```csharp
public System.Guid ClaimId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.Classes.NodeJobResumeRequest.WorkerAlive'></a>

## NodeJobResumeRequest\.WorkerAlive Property

Gets the answer whether the worker process still runs\.

```csharp
public bool WorkerAlive { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.Classes.NodeJobResumeResult'></a>

## NodeJobResumeResult Class

The new lease of a resumed job\.

```csharp
public class NodeJobResumeResult : DiGi.Core.Classes.SerializableResult, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableresult 'DiGi\.Core\.Classes\.SerializableResult') → NodeJobResumeResult

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeJobResumeResult.NodeJobResumeResult(DiGi.Node.Classes.NodeJobResumeResult)'></a>

## NodeJobResumeResult\(NodeJobResumeResult\) Constructor

Initializes a new instance of the [NodeJobResumeResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobResumeResult 'DiGi\.Node\.Classes\.NodeJobResumeResult') class as a copy of another instance\.

```csharp
public NodeJobResumeResult(DiGi.Node.Classes.NodeJobResumeResult? nodeJobResumeResult);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobResumeResult.NodeJobResumeResult(DiGi.Node.Classes.NodeJobResumeResult).nodeJobResumeResult'></a>

`nodeJobResumeResult` [NodeJobResumeResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobResumeResult 'DiGi\.Node\.Classes\.NodeJobResumeResult')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeJobResumeResult.NodeJobResumeResult(System.Guid,int,string,System.Nullable_System.DateTimeOffset_,string,int,int)'></a>

## NodeJobResumeResult\(Guid, int, string, Nullable\<DateTimeOffset\>, string, int, int\) Constructor

Initializes a new instance of the [NodeJobResumeResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobResumeResult 'DiGi\.Node\.Classes\.NodeJobResumeResult') class\.

```csharp
public NodeJobResumeResult(System.Guid claimId, int leaseSeconds, string? jobToken, System.Nullable<System.DateTimeOffset> jobTokenExpiresAt, string? checkpointJson, int checkpointSeq, int attempt);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobResumeResult.NodeJobResumeResult(System.Guid,int,string,System.Nullable_System.DateTimeOffset_,string,int,int).claimId'></a>

`claimId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the claim, a new one when the worker was gone\.

<a name='DiGi.Node.Classes.NodeJobResumeResult.NodeJobResumeResult(System.Guid,int,string,System.Nullable_System.DateTimeOffset_,string,int,int).leaseSeconds'></a>

`leaseSeconds` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of seconds the lease lasts\.

<a name='DiGi.Node.Classes.NodeJobResumeResult.NodeJobResumeResult(System.Guid,int,string,System.Nullable_System.DateTimeOffset_,string,int,int).jobToken'></a>

`jobToken` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The token of the job, or null\.

<a name='DiGi.Node.Classes.NodeJobResumeResult.NodeJobResumeResult(System.Guid,int,string,System.Nullable_System.DateTimeOffset_,string,int,int).jobTokenExpiresAt'></a>

`jobTokenExpiresAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The time the token expires, or null\.

<a name='DiGi.Node.Classes.NodeJobResumeResult.NodeJobResumeResult(System.Guid,int,string,System.Nullable_System.DateTimeOffset_,string,int,int).checkpointJson'></a>

`checkpointJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The checkpoint to start from, or null\.

<a name='DiGi.Node.Classes.NodeJobResumeResult.NodeJobResumeResult(System.Guid,int,string,System.Nullable_System.DateTimeOffset_,string,int,int).checkpointSeq'></a>

`checkpointSeq` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of the checkpoint\.

<a name='DiGi.Node.Classes.NodeJobResumeResult.NodeJobResumeResult(System.Guid,int,string,System.Nullable_System.DateTimeOffset_,string,int,int).attempt'></a>

`attempt` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of this attempt\.

<a name='DiGi.Node.Classes.NodeJobResumeResult.NodeJobResumeResult(System.Text.Json.Nodes.JsonObject)'></a>

## NodeJobResumeResult\(JsonObject\) Constructor

Initializes a new instance of the [NodeJobResumeResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobResumeResult 'DiGi\.Node\.Classes\.NodeJobResumeResult') class from its JSON representation\.

```csharp
public NodeJobResumeResult(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobResumeResult.NodeJobResumeResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeJobResumeResult.Attempt'></a>

## NodeJobResumeResult\.Attempt Property

Gets the number of this attempt\.

```csharp
public int Attempt { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Classes.NodeJobResumeResult.CheckpointJson'></a>

## NodeJobResumeResult\.CheckpointJson Property

Gets the checkpoint to start from, or null\.

```csharp
public string? CheckpointJson { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeJobResumeResult.CheckpointSeq'></a>

## NodeJobResumeResult\.CheckpointSeq Property

Gets the number of the checkpoint\.

```csharp
public int CheckpointSeq { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Classes.NodeJobResumeResult.ClaimId'></a>

## NodeJobResumeResult\.ClaimId Property

Gets the id of the claim, a new one when the worker was gone\.

```csharp
public System.Guid ClaimId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.Classes.NodeJobResumeResult.JobToken'></a>

## NodeJobResumeResult\.JobToken Property

Gets the token of the job, or null\.

```csharp
public string? JobToken { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeJobResumeResult.JobTokenExpiresAt'></a>

## NodeJobResumeResult\.JobTokenExpiresAt Property

Gets the time the token expires, or null\.

```csharp
public System.Nullable<System.DateTimeOffset> JobTokenExpiresAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeJobResumeResult.LeaseSeconds'></a>

## NodeJobResumeResult\.LeaseSeconds Property

Gets the number of seconds the lease lasts\.

```csharp
public int LeaseSeconds { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Classes.NodeJobsResult'></a>

## NodeJobsResult Class

The jobs of the caller\.

```csharp
public class NodeJobsResult : DiGi.Core.Classes.SerializableResult, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableresult 'DiGi\.Core\.Classes\.SerializableResult') → NodeJobsResult

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeJobsResult.NodeJobsResult(DiGi.Node.Classes.NodeJobsResult)'></a>

## NodeJobsResult\(NodeJobsResult\) Constructor

Initializes a new instance of the [NodeJobsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobsResult 'DiGi\.Node\.Classes\.NodeJobsResult') class as a copy of another instance\.

```csharp
public NodeJobsResult(DiGi.Node.Classes.NodeJobsResult? nodeJobsResult);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobsResult.NodeJobsResult(DiGi.Node.Classes.NodeJobsResult).nodeJobsResult'></a>

`nodeJobsResult` [NodeJobsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobsResult 'DiGi\.Node\.Classes\.NodeJobsResult')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeJobsResult.NodeJobsResult(System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeJob_)'></a>

## NodeJobsResult\(IEnumerable\<NodeJob\>\) Constructor

Initializes a new instance of the [NodeJobsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobsResult 'DiGi\.Node\.Classes\.NodeJobsResult') class\.

```csharp
public NodeJobsResult(System.Collections.Generic.IEnumerable<DiGi.Node.Classes.NodeJob>? nodeJobs);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobsResult.NodeJobsResult(System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeJob_).nodeJobs'></a>

`nodeJobs` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[NodeJob](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJob 'DiGi\.Node\.Classes\.NodeJob')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The jobs\.

<a name='DiGi.Node.Classes.NodeJobsResult.NodeJobsResult(System.Text.Json.Nodes.JsonObject)'></a>

## NodeJobsResult\(JsonObject\) Constructor

Initializes a new instance of the [NodeJobsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobsResult 'DiGi\.Node\.Classes\.NodeJobsResult') class from its JSON representation\.

```csharp
public NodeJobsResult(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobsResult.NodeJobsResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeJobsResult.NodeJobs'></a>

## NodeJobsResult\.NodeJobs Property

Gets the jobs\.

```csharp
public System.Collections.Generic.List<DiGi.Node.Classes.NodeJob>? NodeJobs { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeJob](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJob 'DiGi\.Node\.Classes\.NodeJob')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.Classes.NodeJobStateResult'></a>

## NodeJobStateResult Class

The state of a job after a transition, also answered when the transition is repeated\.

```csharp
public class NodeJobStateResult : DiGi.Core.Classes.SerializableResult, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableresult 'DiGi\.Core\.Classes\.SerializableResult') → NodeJobStateResult

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeJobStateResult.NodeJobStateResult(DiGi.Node.Classes.NodeJobStateResult)'></a>

## NodeJobStateResult\(NodeJobStateResult\) Constructor

Initializes a new instance of the [NodeJobStateResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobStateResult 'DiGi\.Node\.Classes\.NodeJobStateResult') class as a copy of another instance\.

```csharp
public NodeJobStateResult(DiGi.Node.Classes.NodeJobStateResult? nodeJobStateResult);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobStateResult.NodeJobStateResult(DiGi.Node.Classes.NodeJobStateResult).nodeJobStateResult'></a>

`nodeJobStateResult` [NodeJobStateResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobStateResult 'DiGi\.Node\.Classes\.NodeJobStateResult')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeJobStateResult.NodeJobStateResult(System.Guid,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason)'></a>

## NodeJobStateResult\(Guid, NodeJobStatus, NodeJobReason\) Constructor

Initializes a new instance of the [NodeJobStateResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobStateResult 'DiGi\.Node\.Classes\.NodeJobStateResult') class\.

```csharp
public NodeJobStateResult(System.Guid jobId, DiGi.Node.Enums.NodeJobStatus status, DiGi.Node.Enums.NodeJobReason reason);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobStateResult.NodeJobStateResult(System.Guid,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the job\.

<a name='DiGi.Node.Classes.NodeJobStateResult.NodeJobStateResult(System.Guid,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason).status'></a>

`status` [NodeJobStatus](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeJobStatus 'DiGi\.Node\.Enums\.NodeJobStatus')

The status of the job\.

<a name='DiGi.Node.Classes.NodeJobStateResult.NodeJobStateResult(System.Guid,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.Enums.NodeJobReason).reason'></a>

`reason` [NodeJobReason](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeJobReason 'DiGi\.Node\.Enums\.NodeJobReason')

The reason of the status\.

<a name='DiGi.Node.Classes.NodeJobStateResult.NodeJobStateResult(System.Text.Json.Nodes.JsonObject)'></a>

## NodeJobStateResult\(JsonObject\) Constructor

Initializes a new instance of the [NodeJobStateResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobStateResult 'DiGi\.Node\.Classes\.NodeJobStateResult') class from its JSON representation\.

```csharp
public NodeJobStateResult(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeJobStateResult.NodeJobStateResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeJobStateResult.JobId'></a>

## NodeJobStateResult\.JobId Property

Gets the id of the job\.

```csharp
public System.Guid JobId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.Classes.NodeJobStateResult.Reason'></a>

## NodeJobStateResult\.Reason Property

Gets the reason of the status\.

```csharp
public DiGi.Node.Enums.NodeJobReason Reason { get; }
```

#### Property Value
[NodeJobReason](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeJobReason 'DiGi\.Node\.Enums\.NodeJobReason')

<a name='DiGi.Node.Classes.NodeJobStateResult.Status'></a>

## NodeJobStateResult\.Status Property

Gets the status of the job\.

```csharp
public DiGi.Node.Enums.NodeJobStatus Status { get; }
```

#### Property Value
[NodeJobStatus](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeJobStatus 'DiGi\.Node\.Enums\.NodeJobStatus')

<a name='DiGi.Node.Classes.NodeKeyRotateRequest'></a>

## NodeKeyRotateRequest Class

Registers a new key of a machine as pending\.

```csharp
public class NodeKeyRotateRequest : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeKeyRotateRequest

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeKeyRotateRequest.NodeKeyRotateRequest(DiGi.Node.Classes.NodeKeyRotateRequest)'></a>

## NodeKeyRotateRequest\(NodeKeyRotateRequest\) Constructor

Initializes a new instance of the [NodeKeyRotateRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeKeyRotateRequest 'DiGi\.Node\.Classes\.NodeKeyRotateRequest') class as a copy of another instance\.

```csharp
public NodeKeyRotateRequest(DiGi.Node.Classes.NodeKeyRotateRequest? nodeKeyRotateRequest);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeKeyRotateRequest.NodeKeyRotateRequest(DiGi.Node.Classes.NodeKeyRotateRequest).nodeKeyRotateRequest'></a>

`nodeKeyRotateRequest` [NodeKeyRotateRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeKeyRotateRequest 'DiGi\.Node\.Classes\.NodeKeyRotateRequest')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeKeyRotateRequest.NodeKeyRotateRequest(string,DiGi.Node.Enums.NodeKeyKind,string,string,string)'></a>

## NodeKeyRotateRequest\(string, NodeKeyKind, string, string, string\) Constructor

Initializes a new instance of the [NodeKeyRotateRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeKeyRotateRequest 'DiGi\.Node\.Classes\.NodeKeyRotateRequest') class\.

```csharp
public NodeKeyRotateRequest(string? newPublicKey, DiGi.Node.Enums.NodeKeyKind newKeyKind, string? challenge, string? oldKeySignature, string? newKeySignature);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeKeyRotateRequest.NodeKeyRotateRequest(string,DiGi.Node.Enums.NodeKeyKind,string,string,string).newPublicKey'></a>

`newPublicKey` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The new public key, Base64 SubjectPublicKeyInfo\.

<a name='DiGi.Node.Classes.NodeKeyRotateRequest.NodeKeyRotateRequest(string,DiGi.Node.Enums.NodeKeyKind,string,string,string).newKeyKind'></a>

`newKeyKind` [NodeKeyKind](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeKeyKind 'DiGi\.Node\.Enums\.NodeKeyKind')

The place the new key is kept, as reported\.

<a name='DiGi.Node.Classes.NodeKeyRotateRequest.NodeKeyRotateRequest(string,DiGi.Node.Enums.NodeKeyKind,string,string,string).challenge'></a>

`challenge` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The challenge of the server\.

<a name='DiGi.Node.Classes.NodeKeyRotateRequest.NodeKeyRotateRequest(string,DiGi.Node.Enums.NodeKeyKind,string,string,string).oldKeySignature'></a>

`oldKeySignature` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The signature of the rotation text by the old key, Base64\.

<a name='DiGi.Node.Classes.NodeKeyRotateRequest.NodeKeyRotateRequest(string,DiGi.Node.Enums.NodeKeyKind,string,string,string).newKeySignature'></a>

`newKeySignature` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The signature of the rotation text by the new key, Base64\.

<a name='DiGi.Node.Classes.NodeKeyRotateRequest.NodeKeyRotateRequest(System.Text.Json.Nodes.JsonObject)'></a>

## NodeKeyRotateRequest\(JsonObject\) Constructor

Initializes a new instance of the [NodeKeyRotateRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeKeyRotateRequest 'DiGi\.Node\.Classes\.NodeKeyRotateRequest') class from its JSON representation\.

```csharp
public NodeKeyRotateRequest(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeKeyRotateRequest.NodeKeyRotateRequest(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeKeyRotateRequest.Challenge'></a>

## NodeKeyRotateRequest\.Challenge Property

Gets the challenge of the server\.

```csharp
public string? Challenge { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeKeyRotateRequest.NewKeyKind'></a>

## NodeKeyRotateRequest\.NewKeyKind Property

Gets the place the new key is kept, as reported\.

```csharp
public DiGi.Node.Enums.NodeKeyKind NewKeyKind { get; }
```

#### Property Value
[NodeKeyKind](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeKeyKind 'DiGi\.Node\.Enums\.NodeKeyKind')

<a name='DiGi.Node.Classes.NodeKeyRotateRequest.NewKeySignature'></a>

## NodeKeyRotateRequest\.NewKeySignature Property

Gets the signature of the rotation text by the new key, Base64\.

```csharp
public string? NewKeySignature { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeKeyRotateRequest.NewPublicKey'></a>

## NodeKeyRotateRequest\.NewPublicKey Property

Gets the new public key, Base64 SubjectPublicKeyInfo\.

```csharp
public string? NewPublicKey { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeKeyRotateRequest.OldKeySignature'></a>

## NodeKeyRotateRequest\.OldKeySignature Property

Gets the signature of the rotation text by the old key, Base64\.

```csharp
public string? OldKeySignature { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeMachineFit'></a>

## NodeMachineFit Class

Whether one machine can run a package\.

```csharp
public class NodeMachineFit : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeMachineFit

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeMachineFit.NodeMachineFit(DiGi.Node.Classes.NodeMachineFit)'></a>

## NodeMachineFit\(NodeMachineFit\) Constructor

Initializes a new instance of the [NodeMachineFit](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeMachineFit 'DiGi\.Node\.Classes\.NodeMachineFit') class as a copy of another instance\.

```csharp
public NodeMachineFit(DiGi.Node.Classes.NodeMachineFit? nodeMachineFit);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeMachineFit.NodeMachineFit(DiGi.Node.Classes.NodeMachineFit).nodeMachineFit'></a>

`nodeMachineFit` [NodeMachineFit](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeMachineFit 'DiGi\.Node\.Classes\.NodeMachineFit')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeMachineFit.NodeMachineFit(System.Guid,string,DiGi.Node.Enums.NodeStatus,DiGi.Node.Classes.NodeFitResult)'></a>

## NodeMachineFit\(Guid, string, NodeStatus, NodeFitResult\) Constructor

Initializes a new instance of the [NodeMachineFit](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeMachineFit 'DiGi\.Node\.Classes\.NodeMachineFit') class\.

```csharp
public NodeMachineFit(System.Guid nodeId, string? name, DiGi.Node.Enums.NodeStatus status, DiGi.Node.Classes.NodeFitResult? fit);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeMachineFit.NodeMachineFit(System.Guid,string,DiGi.Node.Enums.NodeStatus,DiGi.Node.Classes.NodeFitResult).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the machine\.

<a name='DiGi.Node.Classes.NodeMachineFit.NodeMachineFit(System.Guid,string,DiGi.Node.Enums.NodeStatus,DiGi.Node.Classes.NodeFitResult).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the machine, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodeMachineFit.NodeMachineFit(System.Guid,string,DiGi.Node.Enums.NodeStatus,DiGi.Node.Classes.NodeFitResult).status'></a>

`status` [NodeStatus](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeStatus 'DiGi\.Node\.Enums\.NodeStatus')

The status of the machine\.

<a name='DiGi.Node.Classes.NodeMachineFit.NodeMachineFit(System.Guid,string,DiGi.Node.Enums.NodeStatus,DiGi.Node.Classes.NodeFitResult).fit'></a>

`fit` [NodeFitResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeFitResult 'DiGi\.Node\.Classes\.NodeFitResult')

The verdict and the reasons, or null when they are unknown\.

<a name='DiGi.Node.Classes.NodeMachineFit.NodeMachineFit(System.Text.Json.Nodes.JsonObject)'></a>

## NodeMachineFit\(JsonObject\) Constructor

Initializes a new instance of the [NodeMachineFit](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeMachineFit 'DiGi\.Node\.Classes\.NodeMachineFit') class from its JSON representation\.

```csharp
public NodeMachineFit(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeMachineFit.NodeMachineFit(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeMachineFit.Fit'></a>

## NodeMachineFit\.Fit Property

Gets the verdict and the reasons, or null when they are unknown\.

```csharp
public DiGi.Node.Classes.NodeFitResult? Fit { get; }
```

#### Property Value
[NodeFitResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeFitResult 'DiGi\.Node\.Classes\.NodeFitResult')

<a name='DiGi.Node.Classes.NodeMachineFit.Name'></a>

## NodeMachineFit\.Name Property

Gets the name of the machine, or null when it is unknown\.

```csharp
public string? Name { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeMachineFit.NodeId'></a>

## NodeMachineFit\.NodeId Property

Gets the id of the machine\.

```csharp
public System.Guid NodeId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.Classes.NodeMachineFit.Status'></a>

## NodeMachineFit\.Status Property

Gets the status of the machine\.

```csharp
public DiGi.Node.Enums.NodeStatus Status { get; }
```

#### Property Value
[NodeStatus](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeStatus 'DiGi\.Node\.Enums\.NodeStatus')

<a name='DiGi.Node.Classes.NodeMachineFitsResult'></a>

## NodeMachineFitsResult Class

Every machine of the caller for one package, best first\.

```csharp
public class NodeMachineFitsResult : DiGi.Core.Classes.SerializableResult, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableresult 'DiGi\.Core\.Classes\.SerializableResult') → NodeMachineFitsResult

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeMachineFitsResult.NodeMachineFitsResult(DiGi.Node.Classes.NodeMachineFitsResult)'></a>

## NodeMachineFitsResult\(NodeMachineFitsResult\) Constructor

Initializes a new instance of the [NodeMachineFitsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeMachineFitsResult 'DiGi\.Node\.Classes\.NodeMachineFitsResult') class as a copy of another instance\.

```csharp
public NodeMachineFitsResult(DiGi.Node.Classes.NodeMachineFitsResult? nodeMachineFitsResult);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeMachineFitsResult.NodeMachineFitsResult(DiGi.Node.Classes.NodeMachineFitsResult).nodeMachineFitsResult'></a>

`nodeMachineFitsResult` [NodeMachineFitsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeMachineFitsResult 'DiGi\.Node\.Classes\.NodeMachineFitsResult')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeMachineFitsResult.NodeMachineFitsResult(System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeMachineFit_)'></a>

## NodeMachineFitsResult\(IEnumerable\<NodeMachineFit\>\) Constructor

Initializes a new instance of the [NodeMachineFitsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeMachineFitsResult 'DiGi\.Node\.Classes\.NodeMachineFitsResult') class\.

```csharp
public NodeMachineFitsResult(System.Collections.Generic.IEnumerable<DiGi.Node.Classes.NodeMachineFit>? nodeMachineFits);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeMachineFitsResult.NodeMachineFitsResult(System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeMachineFit_).nodeMachineFits'></a>

`nodeMachineFits` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[NodeMachineFit](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeMachineFit 'DiGi\.Node\.Classes\.NodeMachineFit')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The machines, best first\.

<a name='DiGi.Node.Classes.NodeMachineFitsResult.NodeMachineFitsResult(System.Text.Json.Nodes.JsonObject)'></a>

## NodeMachineFitsResult\(JsonObject\) Constructor

Initializes a new instance of the [NodeMachineFitsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeMachineFitsResult 'DiGi\.Node\.Classes\.NodeMachineFitsResult') class from its JSON representation\.

```csharp
public NodeMachineFitsResult(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeMachineFitsResult.NodeMachineFitsResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeMachineFitsResult.NodeMachineFits'></a>

## NodeMachineFitsResult\.NodeMachineFits Property

Gets the machines, best first\.

```csharp
public System.Collections.Generic.List<DiGi.Node.Classes.NodeMachineFit>? NodeMachineFits { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeMachineFit](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeMachineFit 'DiGi\.Node\.Classes\.NodeMachineFit')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.Classes.NodeNotificationPreference'></a>

## NodeNotificationPreference Class

Where the events of one category also go\.

```csharp
public class NodeNotificationPreference : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeNotificationPreference

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeNotificationPreference.NodeNotificationPreference(DiGi.Node.Classes.NodeNotificationPreference)'></a>

## NodeNotificationPreference\(NodeNotificationPreference\) Constructor

Initializes a new instance of the [NodeNotificationPreference](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeNotificationPreference 'DiGi\.Node\.Classes\.NodeNotificationPreference') class as a copy of another instance\.

```csharp
public NodeNotificationPreference(DiGi.Node.Classes.NodeNotificationPreference? nodeNotificationPreference);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeNotificationPreference.NodeNotificationPreference(DiGi.Node.Classes.NodeNotificationPreference).nodeNotificationPreference'></a>

`nodeNotificationPreference` [NodeNotificationPreference](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeNotificationPreference 'DiGi\.Node\.Classes\.NodeNotificationPreference')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeNotificationPreference.NodeNotificationPreference(DiGi.Node.Enums.NodeEventCategory,System.Collections.Generic.IEnumerable_DiGi.Node.Enums.NodeNotificationChannel_)'></a>

## NodeNotificationPreference\(NodeEventCategory, IEnumerable\<NodeNotificationChannel\>\) Constructor

Initializes a new instance of the [NodeNotificationPreference](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeNotificationPreference 'DiGi\.Node\.Classes\.NodeNotificationPreference') class\.

```csharp
public NodeNotificationPreference(DiGi.Node.Enums.NodeEventCategory category, System.Collections.Generic.IEnumerable<DiGi.Node.Enums.NodeNotificationChannel>? channels);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeNotificationPreference.NodeNotificationPreference(DiGi.Node.Enums.NodeEventCategory,System.Collections.Generic.IEnumerable_DiGi.Node.Enums.NodeNotificationChannel_).category'></a>

`category` [NodeEventCategory](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeEventCategory 'DiGi\.Node\.Enums\.NodeEventCategory')

The category\.

<a name='DiGi.Node.Classes.NodeNotificationPreference.NodeNotificationPreference(DiGi.Node.Enums.NodeEventCategory,System.Collections.Generic.IEnumerable_DiGi.Node.Enums.NodeNotificationChannel_).channels'></a>

`channels` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[NodeNotificationChannel](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeNotificationChannel 'DiGi\.Node\.Enums\.NodeNotificationChannel')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The channels besides the feed\.

<a name='DiGi.Node.Classes.NodeNotificationPreference.NodeNotificationPreference(System.Text.Json.Nodes.JsonObject)'></a>

## NodeNotificationPreference\(JsonObject\) Constructor

Initializes a new instance of the [NodeNotificationPreference](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeNotificationPreference 'DiGi\.Node\.Classes\.NodeNotificationPreference') class from its JSON representation\.

```csharp
public NodeNotificationPreference(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeNotificationPreference.NodeNotificationPreference(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeNotificationPreference.Category'></a>

## NodeNotificationPreference\.Category Property

Gets the category\.

```csharp
public DiGi.Node.Enums.NodeEventCategory Category { get; }
```

#### Property Value
[NodeEventCategory](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeEventCategory 'DiGi\.Node\.Enums\.NodeEventCategory')

<a name='DiGi.Node.Classes.NodeNotificationPreference.Channels'></a>

## NodeNotificationPreference\.Channels Property

Gets the channels besides the feed\.

```csharp
public System.Collections.Generic.List<DiGi.Node.Enums.NodeNotificationChannel>? Channels { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeNotificationChannel](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeNotificationChannel 'DiGi\.Node\.Enums\.NodeNotificationChannel')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.Classes.NodeNotificationPreferenceSet'></a>

## NodeNotificationPreferenceSet Class

The notification preferences of an account, read and written as a whole\.

```csharp
public class NodeNotificationPreferenceSet : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeNotificationPreferenceSet

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeNotificationPreferenceSet.NodeNotificationPreferenceSet(DiGi.Node.Classes.NodeNotificationPreferenceSet)'></a>

## NodeNotificationPreferenceSet\(NodeNotificationPreferenceSet\) Constructor

Initializes a new instance of the [NodeNotificationPreferenceSet](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeNotificationPreferenceSet 'DiGi\.Node\.Classes\.NodeNotificationPreferenceSet') class as a copy of another instance\.

```csharp
public NodeNotificationPreferenceSet(DiGi.Node.Classes.NodeNotificationPreferenceSet? nodeNotificationPreferenceSet);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeNotificationPreferenceSet.NodeNotificationPreferenceSet(DiGi.Node.Classes.NodeNotificationPreferenceSet).nodeNotificationPreferenceSet'></a>

`nodeNotificationPreferenceSet` [NodeNotificationPreferenceSet](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeNotificationPreferenceSet 'DiGi\.Node\.Classes\.NodeNotificationPreferenceSet')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeNotificationPreferenceSet.NodeNotificationPreferenceSet(System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeNotificationPreference_)'></a>

## NodeNotificationPreferenceSet\(IEnumerable\<NodeNotificationPreference\>\) Constructor

Initializes a new instance of the [NodeNotificationPreferenceSet](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeNotificationPreferenceSet 'DiGi\.Node\.Classes\.NodeNotificationPreferenceSet') class\.

```csharp
public NodeNotificationPreferenceSet(System.Collections.Generic.IEnumerable<DiGi.Node.Classes.NodeNotificationPreference>? nodeNotificationPreferences);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeNotificationPreferenceSet.NodeNotificationPreferenceSet(System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeNotificationPreference_).nodeNotificationPreferences'></a>

`nodeNotificationPreferences` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[NodeNotificationPreference](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeNotificationPreference 'DiGi\.Node\.Classes\.NodeNotificationPreference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The preferences by category\.

<a name='DiGi.Node.Classes.NodeNotificationPreferenceSet.NodeNotificationPreferenceSet(System.Text.Json.Nodes.JsonObject)'></a>

## NodeNotificationPreferenceSet\(JsonObject\) Constructor

Initializes a new instance of the [NodeNotificationPreferenceSet](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeNotificationPreferenceSet 'DiGi\.Node\.Classes\.NodeNotificationPreferenceSet') class from its JSON representation\.

```csharp
public NodeNotificationPreferenceSet(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeNotificationPreferenceSet.NodeNotificationPreferenceSet(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeNotificationPreferenceSet.NodeNotificationPreferences'></a>

## NodeNotificationPreferenceSet\.NodeNotificationPreferences Property

Gets the preferences by category\.

```csharp
public System.Collections.Generic.List<DiGi.Node.Classes.NodeNotificationPreference>? NodeNotificationPreferences { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeNotificationPreference](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeNotificationPreference 'DiGi\.Node\.Classes\.NodeNotificationPreference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.Classes.NodeOverview'></a>

## NodeOverview Class

A machine as its user sees it, with what the server derives\.

```csharp
public class NodeOverview : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeOverview

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeOverview.NodeOverview(DiGi.Node.Classes.Node,DiGi.Node.Enums.NodeStatus,DiGi.Node.Enums.NodeLoadLevel,DiGi.Node.Enums.NodeAccessRole,bool,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_)'></a>

## NodeOverview\(Node, NodeStatus, NodeLoadLevel, NodeAccessRole, bool, Nullable\<int\>, Nullable\<int\>, Nullable\<int\>\) Constructor

Initializes a new instance of the [NodeOverview](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeOverview 'DiGi\.Node\.Classes\.NodeOverview') class\.

```csharp
public NodeOverview(DiGi.Node.Classes.Node? node, DiGi.Node.Enums.NodeStatus status, DiGi.Node.Enums.NodeLoadLevel loadLevel, DiGi.Node.Enums.NodeAccessRole role, bool isDefault, System.Nullable<int> runningJobCount, System.Nullable<int> reservedThreads, System.Nullable<int> reservedMemoryMiB);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeOverview.NodeOverview(DiGi.Node.Classes.Node,DiGi.Node.Enums.NodeStatus,DiGi.Node.Enums.NodeLoadLevel,DiGi.Node.Enums.NodeAccessRole,bool,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_).node'></a>

`node` [Node](DiGi.Node.Classes.md#DiGi.Node.Classes.Node 'DiGi\.Node\.Classes\.Node')

The machine, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodeOverview.NodeOverview(DiGi.Node.Classes.Node,DiGi.Node.Enums.NodeStatus,DiGi.Node.Enums.NodeLoadLevel,DiGi.Node.Enums.NodeAccessRole,bool,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_).status'></a>

`status` [NodeStatus](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeStatus 'DiGi\.Node\.Enums\.NodeStatus')

The status of the machine\.

<a name='DiGi.Node.Classes.NodeOverview.NodeOverview(DiGi.Node.Classes.Node,DiGi.Node.Enums.NodeStatus,DiGi.Node.Enums.NodeLoadLevel,DiGi.Node.Enums.NodeAccessRole,bool,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_).loadLevel'></a>

`loadLevel` [NodeLoadLevel](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeLoadLevel 'DiGi\.Node\.Enums\.NodeLoadLevel')

The level of the processor use\.

<a name='DiGi.Node.Classes.NodeOverview.NodeOverview(DiGi.Node.Classes.Node,DiGi.Node.Enums.NodeStatus,DiGi.Node.Enums.NodeLoadLevel,DiGi.Node.Enums.NodeAccessRole,bool,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_).role'></a>

`role` [NodeAccessRole](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeAccessRole 'DiGi\.Node\.Enums\.NodeAccessRole')

The role of the caller on the machine\.

<a name='DiGi.Node.Classes.NodeOverview.NodeOverview(DiGi.Node.Classes.Node,DiGi.Node.Enums.NodeStatus,DiGi.Node.Enums.NodeLoadLevel,DiGi.Node.Enums.NodeAccessRole,bool,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_).isDefault'></a>

`isDefault` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

A value indicating whether it is the default machine of the caller\.

<a name='DiGi.Node.Classes.NodeOverview.NodeOverview(DiGi.Node.Classes.Node,DiGi.Node.Enums.NodeStatus,DiGi.Node.Enums.NodeLoadLevel,DiGi.Node.Enums.NodeAccessRole,bool,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_).runningJobCount'></a>

`runningJobCount` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The number of jobs the machine runs now, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodeOverview.NodeOverview(DiGi.Node.Classes.Node,DiGi.Node.Enums.NodeStatus,DiGi.Node.Enums.NodeLoadLevel,DiGi.Node.Enums.NodeAccessRole,bool,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_).reservedThreads'></a>

`reservedThreads` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The threads of the machine budget those jobs hold, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodeOverview.NodeOverview(DiGi.Node.Classes.Node,DiGi.Node.Enums.NodeStatus,DiGi.Node.Enums.NodeLoadLevel,DiGi.Node.Enums.NodeAccessRole,bool,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_).reservedMemoryMiB'></a>

`reservedMemoryMiB` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The memory of the machine budget those jobs hold in MiB, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodeOverview.NodeOverview(DiGi.Node.Classes.NodeOverview)'></a>

## NodeOverview\(NodeOverview\) Constructor

Initializes a new instance of the [NodeOverview](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeOverview 'DiGi\.Node\.Classes\.NodeOverview') class as a copy of another instance\.

```csharp
public NodeOverview(DiGi.Node.Classes.NodeOverview? nodeOverview);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeOverview.NodeOverview(DiGi.Node.Classes.NodeOverview).nodeOverview'></a>

`nodeOverview` [NodeOverview](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeOverview 'DiGi\.Node\.Classes\.NodeOverview')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeOverview.NodeOverview(System.Text.Json.Nodes.JsonObject)'></a>

## NodeOverview\(JsonObject\) Constructor

Initializes a new instance of the [NodeOverview](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeOverview 'DiGi\.Node\.Classes\.NodeOverview') class from its JSON representation\.

```csharp
public NodeOverview(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeOverview.NodeOverview(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeOverview.IsDefault'></a>

## NodeOverview\.IsDefault Property

Gets a value indicating whether it is the default machine of the caller\.

```csharp
public bool IsDefault { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.Classes.NodeOverview.LoadLevel'></a>

## NodeOverview\.LoadLevel Property

Gets the level of the processor use\.

```csharp
public DiGi.Node.Enums.NodeLoadLevel LoadLevel { get; }
```

#### Property Value
[NodeLoadLevel](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeLoadLevel 'DiGi\.Node\.Enums\.NodeLoadLevel')

<a name='DiGi.Node.Classes.NodeOverview.Node'></a>

## NodeOverview\.Node Property

Gets the machine, or null when it is unknown\.

```csharp
public DiGi.Node.Classes.Node? Node { get; }
```

#### Property Value
[Node](DiGi.Node.Classes.md#DiGi.Node.Classes.Node 'DiGi\.Node\.Classes\.Node')

<a name='DiGi.Node.Classes.NodeOverview.ReservedMemoryMiB'></a>

## NodeOverview\.ReservedMemoryMiB Property

Gets the memory of the machine budget the jobs of [RunningJobCount](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeOverview.RunningJobCount 'DiGi\.Node\.Classes\.NodeOverview\.RunningJobCount') hold in MiB, or null when it is unknown\.

```csharp
public System.Nullable<int> ReservedMemoryMiB { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeOverview.ReservedThreads'></a>

## NodeOverview\.ReservedThreads Property

Gets the threads of the machine budget the jobs of [RunningJobCount](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeOverview.RunningJobCount 'DiGi\.Node\.Classes\.NodeOverview\.RunningJobCount') hold, from the server's record of the reservations \(06 §3\.2\), or null when it is unknown\.

```csharp
public System.Nullable<int> ReservedThreads { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeOverview.Role'></a>

## NodeOverview\.Role Property

Gets the role of the caller on the machine\.

```csharp
public DiGi.Node.Enums.NodeAccessRole Role { get; }
```

#### Property Value
[NodeAccessRole](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeAccessRole 'DiGi\.Node\.Enums\.NodeAccessRole')

<a name='DiGi.Node.Classes.NodeOverview.RunningJobCount'></a>

## NodeOverview\.RunningJobCount Property

Gets the number of jobs the machine runs now: claimed, running or waiting for a cancellation\. An interrupted job is not counted\. Null when it is unknown\.

```csharp
public System.Nullable<int> RunningJobCount { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeOverview.Status'></a>

## NodeOverview\.Status Property

Gets the status of the machine\.

```csharp
public DiGi.Node.Enums.NodeStatus Status { get; }
```

#### Property Value
[NodeStatus](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeStatus 'DiGi\.Node\.Enums\.NodeStatus')

<a name='DiGi.Node.Classes.NodeOverviewsResult'></a>

## NodeOverviewsResult Class

The machines of the caller\.

```csharp
public class NodeOverviewsResult : DiGi.Core.Classes.SerializableResult, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableresult 'DiGi\.Core\.Classes\.SerializableResult') → NodeOverviewsResult

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeOverviewsResult.NodeOverviewsResult(DiGi.Node.Classes.NodeOverviewsResult)'></a>

## NodeOverviewsResult\(NodeOverviewsResult\) Constructor

Initializes a new instance of the [NodeOverviewsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeOverviewsResult 'DiGi\.Node\.Classes\.NodeOverviewsResult') class as a copy of another instance\.

```csharp
public NodeOverviewsResult(DiGi.Node.Classes.NodeOverviewsResult? nodeOverviewsResult);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeOverviewsResult.NodeOverviewsResult(DiGi.Node.Classes.NodeOverviewsResult).nodeOverviewsResult'></a>

`nodeOverviewsResult` [NodeOverviewsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeOverviewsResult 'DiGi\.Node\.Classes\.NodeOverviewsResult')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeOverviewsResult.NodeOverviewsResult(System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeOverview_)'></a>

## NodeOverviewsResult\(IEnumerable\<NodeOverview\>\) Constructor

Initializes a new instance of the [NodeOverviewsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeOverviewsResult 'DiGi\.Node\.Classes\.NodeOverviewsResult') class\.

```csharp
public NodeOverviewsResult(System.Collections.Generic.IEnumerable<DiGi.Node.Classes.NodeOverview>? nodeOverviews);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeOverviewsResult.NodeOverviewsResult(System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeOverview_).nodeOverviews'></a>

`nodeOverviews` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[NodeOverview](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeOverview 'DiGi\.Node\.Classes\.NodeOverview')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The machines\.

<a name='DiGi.Node.Classes.NodeOverviewsResult.NodeOverviewsResult(System.Text.Json.Nodes.JsonObject)'></a>

## NodeOverviewsResult\(JsonObject\) Constructor

Initializes a new instance of the [NodeOverviewsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeOverviewsResult 'DiGi\.Node\.Classes\.NodeOverviewsResult') class from its JSON representation\.

```csharp
public NodeOverviewsResult(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeOverviewsResult.NodeOverviewsResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeOverviewsResult.NodeOverviews'></a>

## NodeOverviewsResult\.NodeOverviews Property

Gets the machines\.

```csharp
public System.Collections.Generic.List<DiGi.Node.Classes.NodeOverview>? NodeOverviews { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeOverview](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeOverview 'DiGi\.Node\.Classes\.NodeOverview')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.Classes.NodePackage'></a>

## NodePackage Class

A package a user can run\.

```csharp
public class NodePackage : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodePackage

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodePackage.NodePackage(DiGi.Node.Classes.NodePackage)'></a>

## NodePackage\(NodePackage\) Constructor

Initializes a new instance of the [NodePackage](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackage 'DiGi\.Node\.Classes\.NodePackage') class as a copy of another instance\.

```csharp
public NodePackage(DiGi.Node.Classes.NodePackage? nodePackage);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePackage.NodePackage(DiGi.Node.Classes.NodePackage).nodePackage'></a>

`nodePackage` [NodePackage](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackage 'DiGi\.Node\.Classes\.NodePackage')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodePackage.NodePackage(System.Guid,string,DiGi.Node.Classes.PackageManifest,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_)'></a>

## NodePackage\(Guid, string, PackageManifest, Nullable\<DateTimeOffset\>, Nullable\<DateTimeOffset\>\) Constructor

Initializes a new instance of the [NodePackage](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackage 'DiGi\.Node\.Classes\.NodePackage') class\.

```csharp
public NodePackage(System.Guid id, string? sha256, DiGi.Node.Classes.PackageManifest? manifest, System.Nullable<System.DateTimeOffset> createdAt, System.Nullable<System.DateTimeOffset> disabledAt);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePackage.NodePackage(System.Guid,string,DiGi.Node.Classes.PackageManifest,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the package\.

<a name='DiGi.Node.Classes.NodePackage.NodePackage(System.Guid,string,DiGi.Node.Classes.PackageManifest,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 of the package ZIP, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodePackage.NodePackage(System.Guid,string,DiGi.Node.Classes.PackageManifest,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_).manifest'></a>

`manifest` [PackageManifest](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageManifest 'DiGi\.Node\.Classes\.PackageManifest')

The manifest, with the parameter schema and the requirements, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodePackage.NodePackage(System.Guid,string,DiGi.Node.Classes.PackageManifest,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_).createdAt'></a>

`createdAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The time it was published, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodePackage.NodePackage(System.Guid,string,DiGi.Node.Classes.PackageManifest,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_).disabledAt'></a>

`disabledAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The time it was disabled, or null while it is enabled\.

<a name='DiGi.Node.Classes.NodePackage.NodePackage(System.Text.Json.Nodes.JsonObject)'></a>

## NodePackage\(JsonObject\) Constructor

Initializes a new instance of the [NodePackage](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackage 'DiGi\.Node\.Classes\.NodePackage') class from its JSON representation\.

```csharp
public NodePackage(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePackage.NodePackage(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodePackage.CreatedAt'></a>

## NodePackage\.CreatedAt Property

Gets the time it was published, or null when it is unknown\.

```csharp
public System.Nullable<System.DateTimeOffset> CreatedAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodePackage.DisabledAt'></a>

## NodePackage\.DisabledAt Property

Gets the time it was disabled, or null while it is enabled\.

```csharp
public System.Nullable<System.DateTimeOffset> DisabledAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodePackage.Id'></a>

## NodePackage\.Id Property

Gets the id of the package\.

```csharp
public System.Guid Id { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.Classes.NodePackage.Manifest'></a>

## NodePackage\.Manifest Property

Gets the manifest, with the parameter schema and the requirements, or null when it is unknown\.

```csharp
public DiGi.Node.Classes.PackageManifest? Manifest { get; }
```

#### Property Value
[PackageManifest](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageManifest 'DiGi\.Node\.Classes\.PackageManifest')

<a name='DiGi.Node.Classes.NodePackage.Sha256'></a>

## NodePackage\.Sha256 Property

Gets the SHA\-256 of the package ZIP, or null when it is unknown\.

```csharp
public string? Sha256 { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodePackageDisabledResult'></a>

## NodePackageDisabledResult Class

The failed answer to running a job whose package version is disabled\.

```csharp
public class NodePackageDisabledResult : DiGi.Node.Classes.NodeErrorResult
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableresult 'DiGi\.Core\.Classes\.SerializableResult') → [NodeErrorResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeErrorResult 'DiGi\.Node\.Classes\.NodeErrorResult') → NodePackageDisabledResult
### Constructors

<a name='DiGi.Node.Classes.NodePackageDisabledResult.NodePackageDisabledResult(DiGi.Node.Classes.NodePackageDisabledResult)'></a>

## NodePackageDisabledResult\(NodePackageDisabledResult\) Constructor

Initializes a new instance of the [NodePackageDisabledResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackageDisabledResult 'DiGi\.Node\.Classes\.NodePackageDisabledResult') class as a copy of another instance\.

```csharp
public NodePackageDisabledResult(DiGi.Node.Classes.NodePackageDisabledResult? nodePackageDisabledResult);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePackageDisabledResult.NodePackageDisabledResult(DiGi.Node.Classes.NodePackageDisabledResult).nodePackageDisabledResult'></a>

`nodePackageDisabledResult` [NodePackageDisabledResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackageDisabledResult 'DiGi\.Node\.Classes\.NodePackageDisabledResult')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodePackageDisabledResult.NodePackageDisabledResult(string,string,System.Nullable_System.Guid_)'></a>

## NodePackageDisabledResult\(string, string, Nullable\<Guid\>\) Constructor

Initializes a new instance of the [NodePackageDisabledResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackageDisabledResult 'DiGi\.Node\.Classes\.NodePackageDisabledResult') class\.

```csharp
public NodePackageDisabledResult(string? code, string? message, System.Nullable<System.Guid> packageId);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePackageDisabledResult.NodePackageDisabledResult(string,string,System.Nullable_System.Guid_).code'></a>

`code` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The stable error code\.

<a name='DiGi.Node.Classes.NodePackageDisabledResult.NodePackageDisabledResult(string,string,System.Nullable_System.Guid_).message'></a>

`message` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The text for a person, or null\.

<a name='DiGi.Node.Classes.NodePackageDisabledResult.NodePackageDisabledResult(string,string,System.Nullable_System.Guid_).packageId'></a>

`packageId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The newest package version, or null when there is none\.

<a name='DiGi.Node.Classes.NodePackageDisabledResult.NodePackageDisabledResult(System.Text.Json.Nodes.JsonObject)'></a>

## NodePackageDisabledResult\(JsonObject\) Constructor

Initializes a new instance of the [NodePackageDisabledResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackageDisabledResult 'DiGi\.Node\.Classes\.NodePackageDisabledResult') class from its JSON representation\.

```csharp
public NodePackageDisabledResult(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePackageDisabledResult.NodePackageDisabledResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodePackageDisabledResult.PackageId'></a>

## NodePackageDisabledResult\.PackageId Property

Gets the newest package version, or null when there is none\.

```csharp
public System.Nullable<System.Guid> PackageId { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodePackageFit'></a>

## NodePackageFit Class

Whether one package can run on a machine\.

```csharp
public class NodePackageFit : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodePackageFit

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodePackageFit.NodePackageFit(DiGi.Node.Classes.NodePackageFit)'></a>

## NodePackageFit\(NodePackageFit\) Constructor

Initializes a new instance of the [NodePackageFit](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackageFit 'DiGi\.Node\.Classes\.NodePackageFit') class as a copy of another instance\.

```csharp
public NodePackageFit(DiGi.Node.Classes.NodePackageFit? nodePackageFit);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePackageFit.NodePackageFit(DiGi.Node.Classes.NodePackageFit).nodePackageFit'></a>

`nodePackageFit` [NodePackageFit](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackageFit 'DiGi\.Node\.Classes\.NodePackageFit')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodePackageFit.NodePackageFit(System.Guid,string,string,DiGi.Node.Classes.NodeFitResult)'></a>

## NodePackageFit\(Guid, string, string, NodeFitResult\) Constructor

Initializes a new instance of the [NodePackageFit](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackageFit 'DiGi\.Node\.Classes\.NodePackageFit') class\.

```csharp
public NodePackageFit(System.Guid packageId, string? name, string? version, DiGi.Node.Classes.NodeFitResult? fit);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePackageFit.NodePackageFit(System.Guid,string,string,DiGi.Node.Classes.NodeFitResult).packageId'></a>

`packageId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the package\.

<a name='DiGi.Node.Classes.NodePackageFit.NodePackageFit(System.Guid,string,string,DiGi.Node.Classes.NodeFitResult).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the package, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodePackageFit.NodePackageFit(System.Guid,string,string,DiGi.Node.Classes.NodeFitResult).version'></a>

`version` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version of the package, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodePackageFit.NodePackageFit(System.Guid,string,string,DiGi.Node.Classes.NodeFitResult).fit'></a>

`fit` [NodeFitResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeFitResult 'DiGi\.Node\.Classes\.NodeFitResult')

The verdict and the reasons, or null when they are unknown\.

<a name='DiGi.Node.Classes.NodePackageFit.NodePackageFit(System.Text.Json.Nodes.JsonObject)'></a>

## NodePackageFit\(JsonObject\) Constructor

Initializes a new instance of the [NodePackageFit](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackageFit 'DiGi\.Node\.Classes\.NodePackageFit') class from its JSON representation\.

```csharp
public NodePackageFit(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePackageFit.NodePackageFit(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodePackageFit.Fit'></a>

## NodePackageFit\.Fit Property

Gets the verdict and the reasons, or null when they are unknown\.

```csharp
public DiGi.Node.Classes.NodeFitResult? Fit { get; }
```

#### Property Value
[NodeFitResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeFitResult 'DiGi\.Node\.Classes\.NodeFitResult')

<a name='DiGi.Node.Classes.NodePackageFit.Name'></a>

## NodePackageFit\.Name Property

Gets the name of the package, or null when it is unknown\.

```csharp
public string? Name { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodePackageFit.PackageId'></a>

## NodePackageFit\.PackageId Property

Gets the id of the package\.

```csharp
public System.Guid PackageId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.Classes.NodePackageFit.Version'></a>

## NodePackageFit\.Version Property

Gets the version of the package, or null when it is unknown\.

```csharp
public string? Version { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodePackageFitsResult'></a>

## NodePackageFitsResult Class

Every runnable package for one machine\.

```csharp
public class NodePackageFitsResult : DiGi.Core.Classes.SerializableResult, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableresult 'DiGi\.Core\.Classes\.SerializableResult') → NodePackageFitsResult

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodePackageFitsResult.NodePackageFitsResult(DiGi.Node.Classes.NodePackageFitsResult)'></a>

## NodePackageFitsResult\(NodePackageFitsResult\) Constructor

Initializes a new instance of the [NodePackageFitsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackageFitsResult 'DiGi\.Node\.Classes\.NodePackageFitsResult') class as a copy of another instance\.

```csharp
public NodePackageFitsResult(DiGi.Node.Classes.NodePackageFitsResult? nodePackageFitsResult);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePackageFitsResult.NodePackageFitsResult(DiGi.Node.Classes.NodePackageFitsResult).nodePackageFitsResult'></a>

`nodePackageFitsResult` [NodePackageFitsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackageFitsResult 'DiGi\.Node\.Classes\.NodePackageFitsResult')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodePackageFitsResult.NodePackageFitsResult(System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodePackageFit_)'></a>

## NodePackageFitsResult\(IEnumerable\<NodePackageFit\>\) Constructor

Initializes a new instance of the [NodePackageFitsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackageFitsResult 'DiGi\.Node\.Classes\.NodePackageFitsResult') class\.

```csharp
public NodePackageFitsResult(System.Collections.Generic.IEnumerable<DiGi.Node.Classes.NodePackageFit>? nodePackageFits);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePackageFitsResult.NodePackageFitsResult(System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodePackageFit_).nodePackageFits'></a>

`nodePackageFits` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[NodePackageFit](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackageFit 'DiGi\.Node\.Classes\.NodePackageFit')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The packages\.

<a name='DiGi.Node.Classes.NodePackageFitsResult.NodePackageFitsResult(System.Text.Json.Nodes.JsonObject)'></a>

## NodePackageFitsResult\(JsonObject\) Constructor

Initializes a new instance of the [NodePackageFitsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackageFitsResult 'DiGi\.Node\.Classes\.NodePackageFitsResult') class from its JSON representation\.

```csharp
public NodePackageFitsResult(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePackageFitsResult.NodePackageFitsResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodePackageFitsResult.NodePackageFits'></a>

## NodePackageFitsResult\.NodePackageFits Property

Gets the packages\.

```csharp
public System.Collections.Generic.List<DiGi.Node.Classes.NodePackageFit>? NodePackageFits { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodePackageFit](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackageFit 'DiGi\.Node\.Classes\.NodePackageFit')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.Classes.NodePackagePublishRequest'></a>

## NodePackagePublishRequest Class

Publishes a package\.

```csharp
public class NodePackagePublishRequest : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodePackagePublishRequest

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodePackagePublishRequest.NodePackagePublishRequest(DiGi.Node.Classes.NodePackagePublishRequest)'></a>

## NodePackagePublishRequest\(NodePackagePublishRequest\) Constructor

Initializes a new instance of the [NodePackagePublishRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackagePublishRequest 'DiGi\.Node\.Classes\.NodePackagePublishRequest') class as a copy of another instance\.

```csharp
public NodePackagePublishRequest(DiGi.Node.Classes.NodePackagePublishRequest? nodePackagePublishRequest);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePackagePublishRequest.NodePackagePublishRequest(DiGi.Node.Classes.NodePackagePublishRequest).nodePackagePublishRequest'></a>

`nodePackagePublishRequest` [NodePackagePublishRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackagePublishRequest 'DiGi\.Node\.Classes\.NodePackagePublishRequest')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodePackagePublishRequest.NodePackagePublishRequest(DiGi.Node.Classes.PackageSignature,string)'></a>

## NodePackagePublishRequest\(PackageSignature, string\) Constructor

Initializes a new instance of the [NodePackagePublishRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackagePublishRequest 'DiGi\.Node\.Classes\.NodePackagePublishRequest') class\.

```csharp
public NodePackagePublishRequest(DiGi.Node.Classes.PackageSignature? signature, string? content);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePackagePublishRequest.NodePackagePublishRequest(DiGi.Node.Classes.PackageSignature,string).signature'></a>

`signature` [PackageSignature](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageSignature 'DiGi\.Node\.Classes\.PackageSignature')

The signature over the manifest inside the package, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodePackagePublishRequest.NodePackagePublishRequest(DiGi.Node.Classes.PackageSignature,string).content'></a>

`content` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The package ZIP as Base64, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodePackagePublishRequest.NodePackagePublishRequest(System.Text.Json.Nodes.JsonObject)'></a>

## NodePackagePublishRequest\(JsonObject\) Constructor

Initializes a new instance of the [NodePackagePublishRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackagePublishRequest 'DiGi\.Node\.Classes\.NodePackagePublishRequest') class from its JSON representation\.

```csharp
public NodePackagePublishRequest(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePackagePublishRequest.NodePackagePublishRequest(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodePackagePublishRequest.Content'></a>

## NodePackagePublishRequest\.Content Property

Gets the package ZIP as Base64, or null when it is unknown\.

```csharp
public string? Content { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodePackagePublishRequest.Signature'></a>

## NodePackagePublishRequest\.Signature Property

Gets the signature over the manifest inside the package, or null when it is unknown\.

```csharp
public DiGi.Node.Classes.PackageSignature? Signature { get; }
```

#### Property Value
[PackageSignature](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageSignature 'DiGi\.Node\.Classes\.PackageSignature')

<a name='DiGi.Node.Classes.NodePackagePublishResult'></a>

## NodePackagePublishResult Class

A published package\.

```csharp
public class NodePackagePublishResult : DiGi.Core.Classes.SerializableResult, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableresult 'DiGi\.Core\.Classes\.SerializableResult') → NodePackagePublishResult

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodePackagePublishResult.NodePackagePublishResult(DiGi.Node.Classes.NodePackagePublishResult)'></a>

## NodePackagePublishResult\(NodePackagePublishResult\) Constructor

Initializes a new instance of the [NodePackagePublishResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackagePublishResult 'DiGi\.Node\.Classes\.NodePackagePublishResult') class as a copy of another instance\.

```csharp
public NodePackagePublishResult(DiGi.Node.Classes.NodePackagePublishResult? nodePackagePublishResult);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePackagePublishResult.NodePackagePublishResult(DiGi.Node.Classes.NodePackagePublishResult).nodePackagePublishResult'></a>

`nodePackagePublishResult` [NodePackagePublishResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackagePublishResult 'DiGi\.Node\.Classes\.NodePackagePublishResult')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodePackagePublishResult.NodePackagePublishResult(System.Guid,string)'></a>

## NodePackagePublishResult\(Guid, string\) Constructor

Initializes a new instance of the [NodePackagePublishResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackagePublishResult 'DiGi\.Node\.Classes\.NodePackagePublishResult') class\.

```csharp
public NodePackagePublishResult(System.Guid id, string? sha256);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePackagePublishResult.NodePackagePublishResult(System.Guid,string).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the package\.

<a name='DiGi.Node.Classes.NodePackagePublishResult.NodePackagePublishResult(System.Guid,string).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 of the package ZIP, or null\.

<a name='DiGi.Node.Classes.NodePackagePublishResult.NodePackagePublishResult(System.Text.Json.Nodes.JsonObject)'></a>

## NodePackagePublishResult\(JsonObject\) Constructor

Initializes a new instance of the [NodePackagePublishResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackagePublishResult 'DiGi\.Node\.Classes\.NodePackagePublishResult') class from its JSON representation\.

```csharp
public NodePackagePublishResult(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePackagePublishResult.NodePackagePublishResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodePackagePublishResult.Id'></a>

## NodePackagePublishResult\.Id Property

Gets the id of the package\.

```csharp
public System.Guid Id { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.Classes.NodePackagePublishResult.Sha256'></a>

## NodePackagePublishResult\.Sha256 Property

Gets the SHA\-256 of the package ZIP, or null\.

```csharp
public string? Sha256 { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodePackageReference'></a>

## NodePackageReference Class

The package a claimed job runs\.

```csharp
public class NodePackageReference : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodePackageReference

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodePackageReference.NodePackageReference(DiGi.Node.Classes.NodePackageReference)'></a>

## NodePackageReference\(NodePackageReference\) Constructor

Initializes a new instance of the [NodePackageReference](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackageReference 'DiGi\.Node\.Classes\.NodePackageReference') class as a copy of another instance\.

```csharp
public NodePackageReference(DiGi.Node.Classes.NodePackageReference? nodePackageReference);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePackageReference.NodePackageReference(DiGi.Node.Classes.NodePackageReference).nodePackageReference'></a>

`nodePackageReference` [NodePackageReference](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackageReference 'DiGi\.Node\.Classes\.NodePackageReference')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodePackageReference.NodePackageReference(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Classes.PackageEntryPoint)'></a>

## NodePackageReference\(string, string, PackageTrust, PackageEntryPoint\) Constructor

Initializes a new instance of the [NodePackageReference](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackageReference 'DiGi\.Node\.Classes\.NodePackageReference') class\.

```csharp
public NodePackageReference(string? sha256, string? manifestSha256, DiGi.Node.Enums.PackageTrust trust, DiGi.Node.Classes.PackageEntryPoint? entryPoint);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePackageReference.NodePackageReference(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Classes.PackageEntryPoint).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 of the package ZIP as lower\-case hexadecimal, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodePackageReference.NodePackageReference(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Classes.PackageEntryPoint).manifestSha256'></a>

`manifestSha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 of the manifest as lower\-case hexadecimal, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodePackageReference.NodePackageReference(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Classes.PackageEntryPoint).trust'></a>

`trust` [PackageTrust](DiGi.Node.Enums.md#DiGi.Node.Enums.PackageTrust 'DiGi\.Node\.Enums\.PackageTrust')

The trust level of the package\.

<a name='DiGi.Node.Classes.NodePackageReference.NodePackageReference(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Classes.PackageEntryPoint).entryPoint'></a>

`entryPoint` [PackageEntryPoint](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageEntryPoint 'DiGi\.Node\.Classes\.PackageEntryPoint')

The type to run, or null when the package declares none\.

<a name='DiGi.Node.Classes.NodePackageReference.NodePackageReference(System.Text.Json.Nodes.JsonObject)'></a>

## NodePackageReference\(JsonObject\) Constructor

Initializes a new instance of the [NodePackageReference](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackageReference 'DiGi\.Node\.Classes\.NodePackageReference') class from its JSON representation\.

```csharp
public NodePackageReference(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePackageReference.NodePackageReference(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodePackageReference.EntryPoint'></a>

## NodePackageReference\.EntryPoint Property

Gets the type to run, or null when the package declares none\.

```csharp
public DiGi.Node.Classes.PackageEntryPoint? EntryPoint { get; }
```

#### Property Value
[PackageEntryPoint](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageEntryPoint 'DiGi\.Node\.Classes\.PackageEntryPoint')

<a name='DiGi.Node.Classes.NodePackageReference.ManifestSha256'></a>

## NodePackageReference\.ManifestSha256 Property

Gets the SHA\-256 of the manifest as lower\-case hexadecimal, or null when it is unknown\.

```csharp
public string? ManifestSha256 { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodePackageReference.Sha256'></a>

## NodePackageReference\.Sha256 Property

Gets the SHA\-256 of the package ZIP as lower\-case hexadecimal, or null when it is unknown\.

```csharp
public string? Sha256 { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodePackageReference.Trust'></a>

## NodePackageReference\.Trust Property

Gets the trust level of the package\.

```csharp
public DiGi.Node.Enums.PackageTrust Trust { get; }
```

#### Property Value
[PackageTrust](DiGi.Node.Enums.md#DiGi.Node.Enums.PackageTrust 'DiGi\.Node\.Enums\.PackageTrust')

<a name='DiGi.Node.Classes.NodePackagesResult'></a>

## NodePackagesResult Class

The packages a user can run\.

```csharp
public class NodePackagesResult : DiGi.Core.Classes.SerializableResult, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableresult 'DiGi\.Core\.Classes\.SerializableResult') → NodePackagesResult

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodePackagesResult.NodePackagesResult(DiGi.Node.Classes.NodePackagesResult)'></a>

## NodePackagesResult\(NodePackagesResult\) Constructor

Initializes a new instance of the [NodePackagesResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackagesResult 'DiGi\.Node\.Classes\.NodePackagesResult') class as a copy of another instance\.

```csharp
public NodePackagesResult(DiGi.Node.Classes.NodePackagesResult? nodePackagesResult);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePackagesResult.NodePackagesResult(DiGi.Node.Classes.NodePackagesResult).nodePackagesResult'></a>

`nodePackagesResult` [NodePackagesResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackagesResult 'DiGi\.Node\.Classes\.NodePackagesResult')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodePackagesResult.NodePackagesResult(System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodePackage_)'></a>

## NodePackagesResult\(IEnumerable\<NodePackage\>\) Constructor

Initializes a new instance of the [NodePackagesResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackagesResult 'DiGi\.Node\.Classes\.NodePackagesResult') class\.

```csharp
public NodePackagesResult(System.Collections.Generic.IEnumerable<DiGi.Node.Classes.NodePackage>? nodePackages);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePackagesResult.NodePackagesResult(System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodePackage_).nodePackages'></a>

`nodePackages` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[NodePackage](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackage 'DiGi\.Node\.Classes\.NodePackage')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The packages\.

<a name='DiGi.Node.Classes.NodePackagesResult.NodePackagesResult(System.Text.Json.Nodes.JsonObject)'></a>

## NodePackagesResult\(JsonObject\) Constructor

Initializes a new instance of the [NodePackagesResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackagesResult 'DiGi\.Node\.Classes\.NodePackagesResult') class from its JSON representation\.

```csharp
public NodePackagesResult(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePackagesResult.NodePackagesResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodePackagesResult.NodePackages'></a>

## NodePackagesResult\.NodePackages Property

Gets the packages\.

```csharp
public System.Collections.Generic.List<DiGi.Node.Classes.NodePackage>? NodePackages { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodePackage](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackage 'DiGi\.Node\.Classes\.NodePackage')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.Classes.NodePairing'></a>

## NodePairing Class

One pairing in progress, the node\.pairing table row: the hash of the secret device code that identifies it, the codes traded with the user, and the machine created for it\.

```csharp
public class NodePairing : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodePairing

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodePairing.NodePairing(DiGi.Node.Classes.NodePairing)'></a>

## NodePairing\(NodePairing\) Constructor

Initializes a new instance of the [NodePairing](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePairing 'DiGi\.Node\.Classes\.NodePairing') class as a copy of another instance\.

```csharp
public NodePairing(DiGi.Node.Classes.NodePairing? nodePairing);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePairing.NodePairing(DiGi.Node.Classes.NodePairing).nodePairing'></a>

`nodePairing` [NodePairing](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePairing 'DiGi\.Node\.Classes\.NodePairing')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodePairing.NodePairing(string,string,string,string,string,DiGi.Node.Classes.NodeSpecification,string,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,System.Nullable_int_,string,string,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_)'></a>

## NodePairing\(string, string, string, string, string, NodeSpecification, string, string, NodeKeyKind, Nullable\<DateTimeOffset\>, Nullable\<int\>, string, string, Nullable\<Guid\>, Nullable\<DateTimeOffset\>\) Constructor

Initializes a new instance of the [NodePairing](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePairing 'DiGi\.Node\.Classes\.NodePairing') class\.

```csharp
public NodePairing(string? deviceCodeHash, string? userCode, string? machineName, string? osVersion, string? appVersion, DiGi.Node.Classes.NodeSpecification? hardware, string? requestIpCountry, string? publicKey, DiGi.Node.Enums.NodeKeyKind keyKind, System.Nullable<System.DateTimeOffset> expiresAt, System.Nullable<int> approvedUserId, string? approvedEmail, string? approvedName, System.Nullable<System.Guid> nodeId, System.Nullable<System.DateTimeOffset> tokenIssuedAt);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePairing.NodePairing(string,string,string,string,string,DiGi.Node.Classes.NodeSpecification,string,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,System.Nullable_int_,string,string,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_).deviceCodeHash'></a>

`deviceCodeHash` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 \(hexadecimal\) of the secret device code; the identifier of the pairing row\.

<a name='DiGi.Node.Classes.NodePairing.NodePairing(string,string,string,string,string,DiGi.Node.Classes.NodeSpecification,string,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,System.Nullable_int_,string,string,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_).userCode'></a>

`userCode` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The eight characters shown in the tray and typed by the user\.

<a name='DiGi.Node.Classes.NodePairing.NodePairing(string,string,string,string,string,DiGi.Node.Classes.NodeSpecification,string,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,System.Nullable_int_,string,string,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_).machineName'></a>

`machineName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the computer as the tray reported it\.

<a name='DiGi.Node.Classes.NodePairing.NodePairing(string,string,string,string,string,DiGi.Node.Classes.NodeSpecification,string,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,System.Nullable_int_,string,string,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_).osVersion'></a>

`osVersion` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version of the operating system as reported, or null\.

<a name='DiGi.Node.Classes.NodePairing.NodePairing(string,string,string,string,string,DiGi.Node.Classes.NodeSpecification,string,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,System.Nullable_int_,string,string,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_).appVersion'></a>

`appVersion` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version of the tray application as reported, or null\.

<a name='DiGi.Node.Classes.NodePairing.NodePairing(string,string,string,string,string,DiGi.Node.Classes.NodeSpecification,string,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,System.Nullable_int_,string,string,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_).hardware'></a>

`hardware` [NodeSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSpecification 'DiGi\.Node\.Classes\.NodeSpecification')

The specification of the machine as reported, or null\.

<a name='DiGi.Node.Classes.NodePairing.NodePairing(string,string,string,string,string,DiGi.Node.Classes.NodeSpecification,string,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,System.Nullable_int_,string,string,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_).requestIpCountry'></a>

`requestIpCountry` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The country of the requesting address, or null\.

<a name='DiGi.Node.Classes.NodePairing.NodePairing(string,string,string,string,string,DiGi.Node.Classes.NodeSpecification,string,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,System.Nullable_int_,string,string,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_).publicKey'></a>

`publicKey` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The public key of the machine, Base64 SubjectPublicKeyInfo\.

<a name='DiGi.Node.Classes.NodePairing.NodePairing(string,string,string,string,string,DiGi.Node.Classes.NodeSpecification,string,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,System.Nullable_int_,string,string,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_).keyKind'></a>

`keyKind` [NodeKeyKind](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeKeyKind 'DiGi\.Node\.Enums\.NodeKeyKind')

The place the key is kept, as reported\.

<a name='DiGi.Node.Classes.NodePairing.NodePairing(string,string,string,string,string,DiGi.Node.Classes.NodeSpecification,string,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,System.Nullable_int_,string,string,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_).expiresAt'></a>

`expiresAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

When the codes stop being valid\.

<a name='DiGi.Node.Classes.NodePairing.NodePairing(string,string,string,string,string,DiGi.Node.Classes.NodeSpecification,string,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,System.Nullable_int_,string,string,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_).approvedUserId'></a>

`approvedUserId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The account that approved the pairing, or null while it waits\.

<a name='DiGi.Node.Classes.NodePairing.NodePairing(string,string,string,string,string,DiGi.Node.Classes.NodeSpecification,string,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,System.Nullable_int_,string,string,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_).approvedEmail'></a>

`approvedEmail` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The display copy of that account's address, or null\.

<a name='DiGi.Node.Classes.NodePairing.NodePairing(string,string,string,string,string,DiGi.Node.Classes.NodeSpecification,string,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,System.Nullable_int_,string,string,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_).approvedName'></a>

`approvedName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name the user gave the machine, or null\.

<a name='DiGi.Node.Classes.NodePairing.NodePairing(string,string,string,string,string,DiGi.Node.Classes.NodeSpecification,string,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,System.Nullable_int_,string,string,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The machine created for this pairing, or null while it waits\.

<a name='DiGi.Node.Classes.NodePairing.NodePairing(string,string,string,string,string,DiGi.Node.Classes.NodeSpecification,string,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,System.Nullable_int_,string,string,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_).tokenIssuedAt'></a>

`tokenIssuedAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

When the tray first received its answer, or null\.

<a name='DiGi.Node.Classes.NodePairing.NodePairing(System.Text.Json.Nodes.JsonObject)'></a>

## NodePairing\(JsonObject\) Constructor

Initializes a new instance of the [NodePairing](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePairing 'DiGi\.Node\.Classes\.NodePairing') class from its JSON representation\.

```csharp
public NodePairing(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePairing.NodePairing(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodePairing.ApprovedEmail'></a>

## NodePairing\.ApprovedEmail Property

Gets the display copy of that account's address, or null\.

```csharp
public string? ApprovedEmail { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodePairing.ApprovedName'></a>

## NodePairing\.ApprovedName Property

Gets the name the user gave the machine, or null\.

```csharp
public string? ApprovedName { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodePairing.ApprovedUserId'></a>

## NodePairing\.ApprovedUserId Property

Gets the account that approved the pairing, or null while it waits\.

```csharp
public System.Nullable<int> ApprovedUserId { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodePairing.AppVersion'></a>

## NodePairing\.AppVersion Property

Gets the version of the tray application as reported, or null\.

```csharp
public string? AppVersion { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodePairing.DeviceCodeHash'></a>

## NodePairing\.DeviceCodeHash Property

Gets the SHA\-256 \(hexadecimal\) of the secret device code; the identifier of the pairing row\.

```csharp
public string? DeviceCodeHash { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodePairing.ExpiresAt'></a>

## NodePairing\.ExpiresAt Property

Gets when the codes stop being valid\.

```csharp
public System.Nullable<System.DateTimeOffset> ExpiresAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodePairing.Hardware'></a>

## NodePairing\.Hardware Property

Gets the specification of the machine as reported, or null\.

```csharp
public DiGi.Node.Classes.NodeSpecification? Hardware { get; }
```

#### Property Value
[NodeSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSpecification 'DiGi\.Node\.Classes\.NodeSpecification')

<a name='DiGi.Node.Classes.NodePairing.KeyKind'></a>

## NodePairing\.KeyKind Property

Gets the place the key is kept, as reported\.

```csharp
public DiGi.Node.Enums.NodeKeyKind KeyKind { get; }
```

#### Property Value
[NodeKeyKind](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeKeyKind 'DiGi\.Node\.Enums\.NodeKeyKind')

<a name='DiGi.Node.Classes.NodePairing.MachineName'></a>

## NodePairing\.MachineName Property

Gets the name of the computer as the tray reported it\.

```csharp
public string? MachineName { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodePairing.NodeId'></a>

## NodePairing\.NodeId Property

Gets the machine created for this pairing, or null while it waits\.

```csharp
public System.Nullable<System.Guid> NodeId { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodePairing.OsVersion'></a>

## NodePairing\.OsVersion Property

Gets the version of the operating system as reported, or null\.

```csharp
public string? OsVersion { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodePairing.PublicKey'></a>

## NodePairing\.PublicKey Property

Gets the public key of the machine, Base64 SubjectPublicKeyInfo\.

```csharp
public string? PublicKey { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodePairing.RequestIpCountry'></a>

## NodePairing\.RequestIpCountry Property

Gets the country of the requesting address, or null\.

```csharp
public string? RequestIpCountry { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodePairing.TokenIssuedAt'></a>

## NodePairing\.TokenIssuedAt Property

Gets when the tray first received its answer, or null\.

```csharp
public System.Nullable<System.DateTimeOffset> TokenIssuedAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodePairing.UserCode'></a>

## NodePairing\.UserCode Property

Gets the eight characters shown in the tray and typed by the user\.

```csharp
public string? UserCode { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodePairingApproveRequest'></a>

## NodePairingApproveRequest Class

The approval of a pairing by a signed\-in user\.

```csharp
public class NodePairingApproveRequest : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodePairingApproveRequest

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodePairingApproveRequest.NodePairingApproveRequest(DiGi.Node.Classes.NodePairingApproveRequest)'></a>

## NodePairingApproveRequest\(NodePairingApproveRequest\) Constructor

Initializes a new instance of the [NodePairingApproveRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePairingApproveRequest 'DiGi\.Node\.Classes\.NodePairingApproveRequest') class as a copy of another instance\.

```csharp
public NodePairingApproveRequest(DiGi.Node.Classes.NodePairingApproveRequest? nodePairingApproveRequest);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePairingApproveRequest.NodePairingApproveRequest(DiGi.Node.Classes.NodePairingApproveRequest).nodePairingApproveRequest'></a>

`nodePairingApproveRequest` [NodePairingApproveRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePairingApproveRequest 'DiGi\.Node\.Classes\.NodePairingApproveRequest')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodePairingApproveRequest.NodePairingApproveRequest(string,string,System.Nullable_System.Guid_)'></a>

## NodePairingApproveRequest\(string, string, Nullable\<Guid\>\) Constructor

Initializes a new instance of the [NodePairingApproveRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePairingApproveRequest 'DiGi\.Node\.Classes\.NodePairingApproveRequest') class\.

```csharp
public NodePairingApproveRequest(string? userCode, string? name, System.Nullable<System.Guid> replaceNodeId);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePairingApproveRequest.NodePairingApproveRequest(string,string,System.Nullable_System.Guid_).userCode'></a>

`userCode` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The code shown in the tray\.

<a name='DiGi.Node.Classes.NodePairingApproveRequest.NodePairingApproveRequest(string,string,System.Nullable_System.Guid_).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name the user gives the machine, or null\.

<a name='DiGi.Node.Classes.NodePairingApproveRequest.NodePairingApproveRequest(string,string,System.Nullable_System.Guid_).replaceNodeId'></a>

`replaceNodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The machine of the user that the new one takes the place of, or null\.

<a name='DiGi.Node.Classes.NodePairingApproveRequest.NodePairingApproveRequest(System.Text.Json.Nodes.JsonObject)'></a>

## NodePairingApproveRequest\(JsonObject\) Constructor

Initializes a new instance of the [NodePairingApproveRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePairingApproveRequest 'DiGi\.Node\.Classes\.NodePairingApproveRequest') class from its JSON representation\.

```csharp
public NodePairingApproveRequest(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePairingApproveRequest.NodePairingApproveRequest(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodePairingApproveRequest.Name'></a>

## NodePairingApproveRequest\.Name Property

Gets the name the user gives the machine, or null\.

```csharp
public string? Name { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodePairingApproveRequest.ReplaceNodeId'></a>

## NodePairingApproveRequest\.ReplaceNodeId Property

Gets the machine of the user that the new one takes the place of, or null\.

```csharp
public System.Nullable<System.Guid> ReplaceNodeId { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodePairingApproveRequest.UserCode'></a>

## NodePairingApproveRequest\.UserCode Property

Gets the code shown in the tray\.

```csharp
public string? UserCode { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodePairingLookupResult'></a>

## NodePairingLookupResult Class

The waiting pairing request shown on the approval page\.

```csharp
public class NodePairingLookupResult : DiGi.Core.Classes.SerializableResult, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableresult 'DiGi\.Core\.Classes\.SerializableResult') → NodePairingLookupResult

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodePairingLookupResult.NodePairingLookupResult(DiGi.Node.Classes.NodePairingLookupResult)'></a>

## NodePairingLookupResult\(NodePairingLookupResult\) Constructor

Initializes a new instance of the [NodePairingLookupResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePairingLookupResult 'DiGi\.Node\.Classes\.NodePairingLookupResult') class as a copy of another instance\.

```csharp
public NodePairingLookupResult(DiGi.Node.Classes.NodePairingLookupResult? nodePairingLookupResult);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePairingLookupResult.NodePairingLookupResult(DiGi.Node.Classes.NodePairingLookupResult).nodePairingLookupResult'></a>

`nodePairingLookupResult` [NodePairingLookupResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePairingLookupResult 'DiGi\.Node\.Classes\.NodePairingLookupResult')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodePairingLookupResult.NodePairingLookupResult(string,string,string)'></a>

## NodePairingLookupResult\(string, string, string\) Constructor

Initializes a new instance of the [NodePairingLookupResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePairingLookupResult 'DiGi\.Node\.Classes\.NodePairingLookupResult') class\.

```csharp
public NodePairingLookupResult(string? machineName, string? osVersion, string? country);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePairingLookupResult.NodePairingLookupResult(string,string,string).machineName'></a>

`machineName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the computer\.

<a name='DiGi.Node.Classes.NodePairingLookupResult.NodePairingLookupResult(string,string,string).osVersion'></a>

`osVersion` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version of the operating system\.

<a name='DiGi.Node.Classes.NodePairingLookupResult.NodePairingLookupResult(string,string,string).country'></a>

`country` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The country of the requesting address, or null\.

<a name='DiGi.Node.Classes.NodePairingLookupResult.NodePairingLookupResult(System.Text.Json.Nodes.JsonObject)'></a>

## NodePairingLookupResult\(JsonObject\) Constructor

Initializes a new instance of the [NodePairingLookupResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePairingLookupResult 'DiGi\.Node\.Classes\.NodePairingLookupResult') class from its JSON representation\.

```csharp
public NodePairingLookupResult(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePairingLookupResult.NodePairingLookupResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodePairingLookupResult.Country'></a>

## NodePairingLookupResult\.Country Property

Gets the country of the requesting address, or null\.

```csharp
public string? Country { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodePairingLookupResult.MachineName'></a>

## NodePairingLookupResult\.MachineName Property

Gets the name of the computer\.

```csharp
public string? MachineName { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodePairingLookupResult.OsVersion'></a>

## NodePairingLookupResult\.OsVersion Property

Gets the version of the operating system\.

```csharp
public string? OsVersion { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodePairingRequest'></a>

## NodePairingRequest Class

The request of an unpaired tray to start a pairing\.

```csharp
public class NodePairingRequest : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodePairingRequest

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodePairingRequest.NodePairingRequest(DiGi.Node.Classes.NodePairingRequest)'></a>

## NodePairingRequest\(NodePairingRequest\) Constructor

Initializes a new instance of the [NodePairingRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePairingRequest 'DiGi\.Node\.Classes\.NodePairingRequest') class as a copy of another instance\.

```csharp
public NodePairingRequest(DiGi.Node.Classes.NodePairingRequest? nodePairingRequest);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePairingRequest.NodePairingRequest(DiGi.Node.Classes.NodePairingRequest).nodePairingRequest'></a>

`nodePairingRequest` [NodePairingRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePairingRequest 'DiGi\.Node\.Classes\.NodePairingRequest')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodePairingRequest.NodePairingRequest(string,string,string,DiGi.Node.Classes.NodeSpecification,string,DiGi.Node.Enums.NodeKeyKind)'></a>

## NodePairingRequest\(string, string, string, NodeSpecification, string, NodeKeyKind\) Constructor

Initializes a new instance of the [NodePairingRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePairingRequest 'DiGi\.Node\.Classes\.NodePairingRequest') class\.

```csharp
public NodePairingRequest(string? machineName, string? osVersion, string? appVersion, DiGi.Node.Classes.NodeSpecification? hardware, string? publicKey, DiGi.Node.Enums.NodeKeyKind keyKind);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePairingRequest.NodePairingRequest(string,string,string,DiGi.Node.Classes.NodeSpecification,string,DiGi.Node.Enums.NodeKeyKind).machineName'></a>

`machineName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the computer, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodePairingRequest.NodePairingRequest(string,string,string,DiGi.Node.Classes.NodeSpecification,string,DiGi.Node.Enums.NodeKeyKind).osVersion'></a>

`osVersion` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version of the operating system, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodePairingRequest.NodePairingRequest(string,string,string,DiGi.Node.Classes.NodeSpecification,string,DiGi.Node.Enums.NodeKeyKind).appVersion'></a>

`appVersion` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version of the tray application, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodePairingRequest.NodePairingRequest(string,string,string,DiGi.Node.Classes.NodeSpecification,string,DiGi.Node.Enums.NodeKeyKind).hardware'></a>

`hardware` [NodeSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSpecification 'DiGi\.Node\.Classes\.NodeSpecification')

The specification of the machine, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodePairingRequest.NodePairingRequest(string,string,string,DiGi.Node.Classes.NodeSpecification,string,DiGi.Node.Enums.NodeKeyKind).publicKey'></a>

`publicKey` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The public key of the machine, Base64 SubjectPublicKeyInfo, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodePairingRequest.NodePairingRequest(string,string,string,DiGi.Node.Classes.NodeSpecification,string,DiGi.Node.Enums.NodeKeyKind).keyKind'></a>

`keyKind` [NodeKeyKind](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeKeyKind 'DiGi\.Node\.Enums\.NodeKeyKind')

The place the key is kept, as reported\.

<a name='DiGi.Node.Classes.NodePairingRequest.NodePairingRequest(System.Text.Json.Nodes.JsonObject)'></a>

## NodePairingRequest\(JsonObject\) Constructor

Initializes a new instance of the [NodePairingRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePairingRequest 'DiGi\.Node\.Classes\.NodePairingRequest') class from its JSON representation\.

```csharp
public NodePairingRequest(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePairingRequest.NodePairingRequest(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodePairingRequest.AppVersion'></a>

## NodePairingRequest\.AppVersion Property

Gets the version of the tray application, or null when it is unknown\.

```csharp
public string? AppVersion { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodePairingRequest.Hardware'></a>

## NodePairingRequest\.Hardware Property

Gets the specification of the machine, or null when it is unknown\.

```csharp
public DiGi.Node.Classes.NodeSpecification? Hardware { get; }
```

#### Property Value
[NodeSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSpecification 'DiGi\.Node\.Classes\.NodeSpecification')

<a name='DiGi.Node.Classes.NodePairingRequest.KeyKind'></a>

## NodePairingRequest\.KeyKind Property

Gets the place the key is kept, as reported\.

```csharp
public DiGi.Node.Enums.NodeKeyKind KeyKind { get; }
```

#### Property Value
[NodeKeyKind](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeKeyKind 'DiGi\.Node\.Enums\.NodeKeyKind')

<a name='DiGi.Node.Classes.NodePairingRequest.MachineName'></a>

## NodePairingRequest\.MachineName Property

Gets the name of the computer, or null when it is unknown\.

```csharp
public string? MachineName { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodePairingRequest.OsVersion'></a>

## NodePairingRequest\.OsVersion Property

Gets the version of the operating system, or null when it is unknown\.

```csharp
public string? OsVersion { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodePairingRequest.PublicKey'></a>

## NodePairingRequest\.PublicKey Property

Gets the public key of the machine, Base64 SubjectPublicKeyInfo, or null when it is unknown\.

```csharp
public string? PublicKey { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodePairingResult'></a>

## NodePairingResult Class

The answer to the start of a pairing\.

```csharp
public class NodePairingResult : DiGi.Core.Classes.SerializableResult, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableresult 'DiGi\.Core\.Classes\.SerializableResult') → NodePairingResult

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodePairingResult.NodePairingResult(DiGi.Node.Classes.NodePairingResult)'></a>

## NodePairingResult\(NodePairingResult\) Constructor

Initializes a new instance of the [NodePairingResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePairingResult 'DiGi\.Node\.Classes\.NodePairingResult') class as a copy of another instance\.

```csharp
public NodePairingResult(DiGi.Node.Classes.NodePairingResult? nodePairingResult);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePairingResult.NodePairingResult(DiGi.Node.Classes.NodePairingResult).nodePairingResult'></a>

`nodePairingResult` [NodePairingResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePairingResult 'DiGi\.Node\.Classes\.NodePairingResult')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodePairingResult.NodePairingResult(string,string,string,int,int)'></a>

## NodePairingResult\(string, string, string, int, int\) Constructor

Initializes a new instance of the [NodePairingResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePairingResult 'DiGi\.Node\.Classes\.NodePairingResult') class\.

```csharp
public NodePairingResult(string? deviceCode, string? userCode, string? verificationUri, int expiresIn, int interval);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePairingResult.NodePairingResult(string,string,string,int,int).deviceCode'></a>

`deviceCode` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The secret code the tray polls with\.

<a name='DiGi.Node.Classes.NodePairingResult.NodePairingResult(string,string,string,int,int).userCode'></a>

`userCode` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The code the user types or confirms\.

<a name='DiGi.Node.Classes.NodePairingResult.NodePairingResult(string,string,string,int,int).verificationUri'></a>

`verificationUri` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The page where the user approves\.

<a name='DiGi.Node.Classes.NodePairingResult.NodePairingResult(string,string,string,int,int).expiresIn'></a>

`expiresIn` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of seconds the codes stay valid\.

<a name='DiGi.Node.Classes.NodePairingResult.NodePairingResult(string,string,string,int,int).interval'></a>

`interval` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The shortest number of seconds between two polls\.

<a name='DiGi.Node.Classes.NodePairingResult.NodePairingResult(System.Text.Json.Nodes.JsonObject)'></a>

## NodePairingResult\(JsonObject\) Constructor

Initializes a new instance of the [NodePairingResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePairingResult 'DiGi\.Node\.Classes\.NodePairingResult') class from its JSON representation\.

```csharp
public NodePairingResult(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePairingResult.NodePairingResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodePairingResult.DeviceCode'></a>

## NodePairingResult\.DeviceCode Property

Gets the secret code the tray polls with\.

```csharp
public string? DeviceCode { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodePairingResult.ExpiresIn'></a>

## NodePairingResult\.ExpiresIn Property

Gets the number of seconds the codes stay valid\.

```csharp
public int ExpiresIn { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Classes.NodePairingResult.Interval'></a>

## NodePairingResult\.Interval Property

Gets the shortest number of seconds between two polls\.

```csharp
public int Interval { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Classes.NodePairingResult.UserCode'></a>

## NodePairingResult\.UserCode Property

Gets the code the user types or confirms\.

```csharp
public string? UserCode { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodePairingResult.VerificationUri'></a>

## NodePairingResult\.VerificationUri Property

Gets the page where the user approves\.

```csharp
public string? VerificationUri { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodePairingTokenRequest'></a>

## NodePairingTokenRequest Class

The poll of a tray for the result of its pairing\.

```csharp
public class NodePairingTokenRequest : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodePairingTokenRequest

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodePairingTokenRequest.NodePairingTokenRequest(DiGi.Node.Classes.NodePairingTokenRequest)'></a>

## NodePairingTokenRequest\(NodePairingTokenRequest\) Constructor

Initializes a new instance of the [NodePairingTokenRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePairingTokenRequest 'DiGi\.Node\.Classes\.NodePairingTokenRequest') class as a copy of another instance\.

```csharp
public NodePairingTokenRequest(DiGi.Node.Classes.NodePairingTokenRequest? nodePairingTokenRequest);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePairingTokenRequest.NodePairingTokenRequest(DiGi.Node.Classes.NodePairingTokenRequest).nodePairingTokenRequest'></a>

`nodePairingTokenRequest` [NodePairingTokenRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePairingTokenRequest 'DiGi\.Node\.Classes\.NodePairingTokenRequest')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodePairingTokenRequest.NodePairingTokenRequest(string,string)'></a>

## NodePairingTokenRequest\(string, string\) Constructor

Initializes a new instance of the [NodePairingTokenRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePairingTokenRequest 'DiGi\.Node\.Classes\.NodePairingTokenRequest') class\.

```csharp
public NodePairingTokenRequest(string? deviceCode, string? signature);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePairingTokenRequest.NodePairingTokenRequest(string,string).deviceCode'></a>

`deviceCode` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The secret device code of the pairing, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodePairingTokenRequest.NodePairingTokenRequest(string,string).signature'></a>

`signature` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The signature of the pairing text by the key of the request, Base64, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodePairingTokenRequest.NodePairingTokenRequest(System.Text.Json.Nodes.JsonObject)'></a>

## NodePairingTokenRequest\(JsonObject\) Constructor

Initializes a new instance of the [NodePairingTokenRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePairingTokenRequest 'DiGi\.Node\.Classes\.NodePairingTokenRequest') class from its JSON representation\.

```csharp
public NodePairingTokenRequest(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodePairingTokenRequest.NodePairingTokenRequest(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodePairingTokenRequest.DeviceCode'></a>

## NodePairingTokenRequest\.DeviceCode Property

Gets the secret device code of the pairing, or null when it is unknown\.

```csharp
public string? DeviceCode { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodePairingTokenRequest.Signature'></a>

## NodePairingTokenRequest\.Signature Property

Gets the signature of the pairing text by the key of the request, Base64, or null when it is unknown\.

```csharp
public string? Signature { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeReasonRequest'></a>

## NodeReasonRequest Class

The body of an operator action\.

```csharp
public class NodeReasonRequest : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeReasonRequest

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeReasonRequest.NodeReasonRequest(DiGi.Node.Classes.NodeReasonRequest)'></a>

## NodeReasonRequest\(NodeReasonRequest\) Constructor

Initializes a new instance of the [NodeReasonRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeReasonRequest 'DiGi\.Node\.Classes\.NodeReasonRequest') class as a copy of another instance\.

```csharp
public NodeReasonRequest(DiGi.Node.Classes.NodeReasonRequest? nodeReasonRequest);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeReasonRequest.NodeReasonRequest(DiGi.Node.Classes.NodeReasonRequest).nodeReasonRequest'></a>

`nodeReasonRequest` [NodeReasonRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeReasonRequest 'DiGi\.Node\.Classes\.NodeReasonRequest')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeReasonRequest.NodeReasonRequest(string)'></a>

## NodeReasonRequest\(string\) Constructor

Initializes a new instance of the [NodeReasonRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeReasonRequest 'DiGi\.Node\.Classes\.NodeReasonRequest') class\.

```csharp
public NodeReasonRequest(string? reason);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeReasonRequest.NodeReasonRequest(string).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Why the operator acts, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodeReasonRequest.NodeReasonRequest(System.Text.Json.Nodes.JsonObject)'></a>

## NodeReasonRequest\(JsonObject\) Constructor

Initializes a new instance of the [NodeReasonRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeReasonRequest 'DiGi\.Node\.Classes\.NodeReasonRequest') class from its JSON representation\.

```csharp
public NodeReasonRequest(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeReasonRequest.NodeReasonRequest(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeReasonRequest.Reason'></a>

## NodeReasonRequest\.Reason Property

Gets why the operator acts, or null when it is unknown\.

```csharp
public string? Reason { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeRelease'></a>

## NodeRelease Class

The current installer of DiGi Node that the download page shows\.

```csharp
public class NodeRelease : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeRelease

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeRelease.NodeRelease(DiGi.Node.Classes.NodeRelease)'></a>

## NodeRelease\(NodeRelease\) Constructor

Initializes a new instance of the [NodeRelease](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeRelease 'DiGi\.Node\.Classes\.NodeRelease') class as a copy of another instance\.

```csharp
public NodeRelease(DiGi.Node.Classes.NodeRelease? nodeRelease);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeRelease.NodeRelease(DiGi.Node.Classes.NodeRelease).nodeRelease'></a>

`nodeRelease` [NodeRelease](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeRelease 'DiGi\.Node\.Classes\.NodeRelease')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeRelease.NodeRelease(string,System.Nullable_System.DateTimeOffset_,long,string,string)'></a>

## NodeRelease\(string, Nullable\<DateTimeOffset\>, long, string, string\) Constructor

Initializes a new instance of the [NodeRelease](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeRelease 'DiGi\.Node\.Classes\.NodeRelease') class\.

```csharp
public NodeRelease(string? version, System.Nullable<System.DateTimeOffset> releasedAt, long size, string? sha256, string? fileName);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeRelease.NodeRelease(string,System.Nullable_System.DateTimeOffset_,long,string,string).version'></a>

`version` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version of the installer, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodeRelease.NodeRelease(string,System.Nullable_System.DateTimeOffset_,long,string,string).releasedAt'></a>

`releasedAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The moment the installer was released, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodeRelease.NodeRelease(string,System.Nullable_System.DateTimeOffset_,long,string,string).size'></a>

`size` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The size of the installer in bytes\.

<a name='DiGi.Node.Classes.NodeRelease.NodeRelease(string,System.Nullable_System.DateTimeOffset_,long,string,string).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 hash of the installer as lower\-case hexadecimal, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodeRelease.NodeRelease(string,System.Nullable_System.DateTimeOffset_,long,string,string).fileName'></a>

`fileName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file name of the installer, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodeRelease.NodeRelease(System.Text.Json.Nodes.JsonObject)'></a>

## NodeRelease\(JsonObject\) Constructor

Initializes a new instance of the [NodeRelease](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeRelease 'DiGi\.Node\.Classes\.NodeRelease') class from its JSON representation\.

```csharp
public NodeRelease(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeRelease.NodeRelease(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeRelease.FileName'></a>

## NodeRelease\.FileName Property

Gets the file name of the installer, or null when it is unknown\.

```csharp
public string? FileName { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeRelease.ReleasedAt'></a>

## NodeRelease\.ReleasedAt Property

Gets the moment the installer was released, or null when it is unknown\.

```csharp
public System.Nullable<System.DateTimeOffset> ReleasedAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeRelease.Sha256'></a>

## NodeRelease\.Sha256 Property

Gets the SHA\-256 hash of the installer as lower\-case hexadecimal, or null when it is unknown\.

```csharp
public string? Sha256 { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeRelease.Size'></a>

## NodeRelease\.Size Property

Gets the size of the installer in bytes\.

```csharp
public long Size { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Node.Classes.NodeRelease.Version'></a>

## NodeRelease\.Version Property

Gets the version of the installer, or null when it is unknown\.

```csharp
public string? Version { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeReleaseIndex'></a>

## NodeReleaseIndex Class

What a release key signs for a release: the version, the feed of the updater and every file of the full package\.

The files are listed one by one because a package rebuilt from a delta has the same files as the released one but is another ZIP, so one hash over the package cannot check it.

```csharp
public class NodeReleaseIndex : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeReleaseIndex

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeReleaseIndex.NodeReleaseIndex(DiGi.Node.Classes.NodeReleaseIndex)'></a>

## NodeReleaseIndex\(NodeReleaseIndex\) Constructor

Initializes a new instance of the [NodeReleaseIndex](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeReleaseIndex 'DiGi\.Node\.Classes\.NodeReleaseIndex') class as a copy of another instance\.

```csharp
public NodeReleaseIndex(DiGi.Node.Classes.NodeReleaseIndex? nodeReleaseIndex);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeReleaseIndex.NodeReleaseIndex(DiGi.Node.Classes.NodeReleaseIndex).nodeReleaseIndex'></a>

`nodeReleaseIndex` [NodeReleaseIndex](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeReleaseIndex 'DiGi\.Node\.Classes\.NodeReleaseIndex')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeReleaseIndex.NodeReleaseIndex(string,System.Nullable_System.DateTimeOffset_,string,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_)'></a>

## NodeReleaseIndex\(string, Nullable\<DateTimeOffset\>, string, string, IEnumerable\<PackageFile\>\) Constructor

Initializes a new instance of the [NodeReleaseIndex](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeReleaseIndex 'DiGi\.Node\.Classes\.NodeReleaseIndex') class\.

```csharp
public NodeReleaseIndex(string? version, System.Nullable<System.DateTimeOffset> releasedAt, string? runtimeVersion, string? feed, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.PackageFile>? packageFiles);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeReleaseIndex.NodeReleaseIndex(string,System.Nullable_System.DateTimeOffset_,string,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_).version'></a>

`version` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version of the release\.

<a name='DiGi.Node.Classes.NodeReleaseIndex.NodeReleaseIndex(string,System.Nullable_System.DateTimeOffset_,string,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_).releasedAt'></a>

`releasedAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The moment of the release\.

<a name='DiGi.Node.Classes.NodeReleaseIndex.NodeReleaseIndex(string,System.Nullable_System.DateTimeOffset_,string,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_).runtimeVersion'></a>

`runtimeVersion` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version of \.NET inside the release\.

<a name='DiGi.Node.Classes.NodeReleaseIndex.NodeReleaseIndex(string,System.Nullable_System.DateTimeOffset_,string,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_).feed'></a>

`feed` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The exact text of the feed the packaging tool wrote \(`releases.stable.json`\)\.

<a name='DiGi.Node.Classes.NodeReleaseIndex.NodeReleaseIndex(string,System.Nullable_System.DateTimeOffset_,string,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_).packageFiles'></a>

`packageFiles` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[PackageFile](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageFile 'DiGi\.Node\.Classes\.PackageFile')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

Every file of the full package of this version\.

<a name='DiGi.Node.Classes.NodeReleaseIndex.NodeReleaseIndex(System.Text.Json.Nodes.JsonObject)'></a>

## NodeReleaseIndex\(JsonObject\) Constructor

Initializes a new instance of the [NodeReleaseIndex](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeReleaseIndex 'DiGi\.Node\.Classes\.NodeReleaseIndex') class from its JSON representation\.

```csharp
public NodeReleaseIndex(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeReleaseIndex.NodeReleaseIndex(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeReleaseIndex.Feed'></a>

## NodeReleaseIndex\.Feed Property

Gets the exact text of the feed the packaging tool wrote \(`releases.stable.json`\)\.

```csharp
public string? Feed { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeReleaseIndex.Files'></a>

## NodeReleaseIndex\.Files Property

Gets every file of the full package of this version\.

```csharp
public System.Collections.Generic.List<DiGi.Node.Classes.PackageFile>? Files { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[PackageFile](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageFile 'DiGi\.Node\.Classes\.PackageFile')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.Classes.NodeReleaseIndex.ReleasedAt'></a>

## NodeReleaseIndex\.ReleasedAt Property

Gets the moment of the release\.

```csharp
public System.Nullable<System.DateTimeOffset> ReleasedAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeReleaseIndex.RuntimeVersion'></a>

## NodeReleaseIndex\.RuntimeVersion Property

Gets the version of \.NET inside the release\.

```csharp
public string? RuntimeVersion { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeReleaseIndex.Version'></a>

## NodeReleaseIndex\.Version Property

Gets the version of the release\.

```csharp
public string? Version { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeSelfRemoveRequest'></a>

## NodeSelfRemoveRequest Class

Removes the machine that sends it, signed by its key\.

```csharp
public class NodeSelfRemoveRequest : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeSelfRemoveRequest

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeSelfRemoveRequest.NodeSelfRemoveRequest(DiGi.Node.Classes.NodeSelfRemoveRequest)'></a>

## NodeSelfRemoveRequest\(NodeSelfRemoveRequest\) Constructor

Initializes a new instance of the [NodeSelfRemoveRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSelfRemoveRequest 'DiGi\.Node\.Classes\.NodeSelfRemoveRequest') class as a copy of another instance\.

```csharp
public NodeSelfRemoveRequest(DiGi.Node.Classes.NodeSelfRemoveRequest? nodeSelfRemoveRequest);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeSelfRemoveRequest.NodeSelfRemoveRequest(DiGi.Node.Classes.NodeSelfRemoveRequest).nodeSelfRemoveRequest'></a>

`nodeSelfRemoveRequest` [NodeSelfRemoveRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSelfRemoveRequest 'DiGi\.Node\.Classes\.NodeSelfRemoveRequest')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeSelfRemoveRequest.NodeSelfRemoveRequest(System.Guid,string,string)'></a>

## NodeSelfRemoveRequest\(Guid, string, string\) Constructor

Initializes a new instance of the [NodeSelfRemoveRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSelfRemoveRequest 'DiGi\.Node\.Classes\.NodeSelfRemoveRequest') class\.

```csharp
public NodeSelfRemoveRequest(System.Guid nodeId, string? challenge, string? signature);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeSelfRemoveRequest.NodeSelfRemoveRequest(System.Guid,string,string).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the machine\.

<a name='DiGi.Node.Classes.NodeSelfRemoveRequest.NodeSelfRemoveRequest(System.Guid,string,string).challenge'></a>

`challenge` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The challenge of the server, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodeSelfRemoveRequest.NodeSelfRemoveRequest(System.Guid,string,string).signature'></a>

`signature` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The signature of the removal text, Base64, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodeSelfRemoveRequest.NodeSelfRemoveRequest(System.Text.Json.Nodes.JsonObject)'></a>

## NodeSelfRemoveRequest\(JsonObject\) Constructor

Initializes a new instance of the [NodeSelfRemoveRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSelfRemoveRequest 'DiGi\.Node\.Classes\.NodeSelfRemoveRequest') class from its JSON representation\.

```csharp
public NodeSelfRemoveRequest(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeSelfRemoveRequest.NodeSelfRemoveRequest(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeSelfRemoveRequest.Challenge'></a>

## NodeSelfRemoveRequest\.Challenge Property

Gets the challenge of the server, or null when it is unknown\.

```csharp
public string? Challenge { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeSelfRemoveRequest.NodeId'></a>

## NodeSelfRemoveRequest\.NodeId Property

Gets the id of the machine\.

```csharp
public System.Guid NodeId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.Classes.NodeSelfRemoveRequest.Signature'></a>

## NodeSelfRemoveRequest\.Signature Property

Gets the signature of the removal text, Base64, or null when it is unknown\.

```csharp
public string? Signature { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeSessionChallengeRequest'></a>

## NodeSessionChallengeRequest Class

Asks for a challenge a machine signs to get a session\.

```csharp
public class NodeSessionChallengeRequest : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeSessionChallengeRequest

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeSessionChallengeRequest.NodeSessionChallengeRequest(DiGi.Node.Classes.NodeSessionChallengeRequest)'></a>

## NodeSessionChallengeRequest\(NodeSessionChallengeRequest\) Constructor

Initializes a new instance of the [NodeSessionChallengeRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSessionChallengeRequest 'DiGi\.Node\.Classes\.NodeSessionChallengeRequest') class as a copy of another instance\.

```csharp
public NodeSessionChallengeRequest(DiGi.Node.Classes.NodeSessionChallengeRequest? nodeSessionChallengeRequest);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeSessionChallengeRequest.NodeSessionChallengeRequest(DiGi.Node.Classes.NodeSessionChallengeRequest).nodeSessionChallengeRequest'></a>

`nodeSessionChallengeRequest` [NodeSessionChallengeRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSessionChallengeRequest 'DiGi\.Node\.Classes\.NodeSessionChallengeRequest')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeSessionChallengeRequest.NodeSessionChallengeRequest(System.Guid)'></a>

## NodeSessionChallengeRequest\(Guid\) Constructor

Initializes a new instance of the [NodeSessionChallengeRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSessionChallengeRequest 'DiGi\.Node\.Classes\.NodeSessionChallengeRequest') class\.

```csharp
public NodeSessionChallengeRequest(System.Guid nodeId);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeSessionChallengeRequest.NodeSessionChallengeRequest(System.Guid).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the machine\.

<a name='DiGi.Node.Classes.NodeSessionChallengeRequest.NodeSessionChallengeRequest(System.Text.Json.Nodes.JsonObject)'></a>

## NodeSessionChallengeRequest\(JsonObject\) Constructor

Initializes a new instance of the [NodeSessionChallengeRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSessionChallengeRequest 'DiGi\.Node\.Classes\.NodeSessionChallengeRequest') class from its JSON representation\.

```csharp
public NodeSessionChallengeRequest(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeSessionChallengeRequest.NodeSessionChallengeRequest(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeSessionChallengeRequest.NodeId'></a>

## NodeSessionChallengeRequest\.NodeId Property

Gets the id of the machine\.

```csharp
public System.Guid NodeId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.Classes.NodeSessionChallengeResult'></a>

## NodeSessionChallengeResult Class

A challenge a machine signs to get a session\.

```csharp
public class NodeSessionChallengeResult : DiGi.Core.Classes.SerializableResult, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableresult 'DiGi\.Core\.Classes\.SerializableResult') → NodeSessionChallengeResult

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeSessionChallengeResult.NodeSessionChallengeResult(DiGi.Node.Classes.NodeSessionChallengeResult)'></a>

## NodeSessionChallengeResult\(NodeSessionChallengeResult\) Constructor

Initializes a new instance of the [NodeSessionChallengeResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSessionChallengeResult 'DiGi\.Node\.Classes\.NodeSessionChallengeResult') class as a copy of another instance\.

```csharp
public NodeSessionChallengeResult(DiGi.Node.Classes.NodeSessionChallengeResult? nodeSessionChallengeResult);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeSessionChallengeResult.NodeSessionChallengeResult(DiGi.Node.Classes.NodeSessionChallengeResult).nodeSessionChallengeResult'></a>

`nodeSessionChallengeResult` [NodeSessionChallengeResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSessionChallengeResult 'DiGi\.Node\.Classes\.NodeSessionChallengeResult')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeSessionChallengeResult.NodeSessionChallengeResult(string,int)'></a>

## NodeSessionChallengeResult\(string, int\) Constructor

Initializes a new instance of the [NodeSessionChallengeResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSessionChallengeResult 'DiGi\.Node\.Classes\.NodeSessionChallengeResult') class\.

```csharp
public NodeSessionChallengeResult(string? challenge, int expiresIn);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeSessionChallengeResult.NodeSessionChallengeResult(string,int).challenge'></a>

`challenge` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The challenge, usable once\.

<a name='DiGi.Node.Classes.NodeSessionChallengeResult.NodeSessionChallengeResult(string,int).expiresIn'></a>

`expiresIn` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of seconds it stays valid\.

<a name='DiGi.Node.Classes.NodeSessionChallengeResult.NodeSessionChallengeResult(System.Text.Json.Nodes.JsonObject)'></a>

## NodeSessionChallengeResult\(JsonObject\) Constructor

Initializes a new instance of the [NodeSessionChallengeResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSessionChallengeResult 'DiGi\.Node\.Classes\.NodeSessionChallengeResult') class from its JSON representation\.

```csharp
public NodeSessionChallengeResult(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeSessionChallengeResult.NodeSessionChallengeResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeSessionChallengeResult.Challenge'></a>

## NodeSessionChallengeResult\.Challenge Property

Gets the challenge, usable once\.

```csharp
public string? Challenge { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeSessionChallengeResult.ExpiresIn'></a>

## NodeSessionChallengeResult\.ExpiresIn Property

Gets the number of seconds it stays valid\.

```csharp
public int ExpiresIn { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Classes.NodeSessionRequest'></a>

## NodeSessionRequest Class

Asks for a session token with a signed challenge\.

```csharp
public class NodeSessionRequest : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeSessionRequest

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeSessionRequest.NodeSessionRequest(DiGi.Node.Classes.NodeSessionRequest)'></a>

## NodeSessionRequest\(NodeSessionRequest\) Constructor

Initializes a new instance of the [NodeSessionRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSessionRequest 'DiGi\.Node\.Classes\.NodeSessionRequest') class as a copy of another instance\.

```csharp
public NodeSessionRequest(DiGi.Node.Classes.NodeSessionRequest? nodeSessionRequest);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeSessionRequest.NodeSessionRequest(DiGi.Node.Classes.NodeSessionRequest).nodeSessionRequest'></a>

`nodeSessionRequest` [NodeSessionRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSessionRequest 'DiGi\.Node\.Classes\.NodeSessionRequest')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeSessionRequest.NodeSessionRequest(System.Guid,string,string)'></a>

## NodeSessionRequest\(Guid, string, string\) Constructor

Initializes a new instance of the [NodeSessionRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSessionRequest 'DiGi\.Node\.Classes\.NodeSessionRequest') class\.

```csharp
public NodeSessionRequest(System.Guid nodeId, string? challenge, string? signature);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeSessionRequest.NodeSessionRequest(System.Guid,string,string).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the machine\.

<a name='DiGi.Node.Classes.NodeSessionRequest.NodeSessionRequest(System.Guid,string,string).challenge'></a>

`challenge` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The challenge of the server, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodeSessionRequest.NodeSessionRequest(System.Guid,string,string).signature'></a>

`signature` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The signature of the session text as Base64, or null when it is unknown\.

<a name='DiGi.Node.Classes.NodeSessionRequest.NodeSessionRequest(System.Text.Json.Nodes.JsonObject)'></a>

## NodeSessionRequest\(JsonObject\) Constructor

Initializes a new instance of the [NodeSessionRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSessionRequest 'DiGi\.Node\.Classes\.NodeSessionRequest') class from its JSON representation\.

```csharp
public NodeSessionRequest(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeSessionRequest.NodeSessionRequest(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeSessionRequest.Challenge'></a>

## NodeSessionRequest\.Challenge Property

Gets the challenge of the server, or null when it is unknown\.

```csharp
public string? Challenge { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeSessionRequest.NodeId'></a>

## NodeSessionRequest\.NodeId Property

Gets the id of the machine\.

```csharp
public System.Guid NodeId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.Classes.NodeSessionRequest.Signature'></a>

## NodeSessionRequest\.Signature Property

Gets the signature of the session text as Base64, or null when it is unknown\.

```csharp
public string? Signature { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeSessionResult'></a>

## NodeSessionResult Class

A session of a machine\.

```csharp
public class NodeSessionResult : DiGi.Core.Classes.SerializableResult, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableresult 'DiGi\.Core\.Classes\.SerializableResult') → NodeSessionResult

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeSessionResult.NodeSessionResult(DiGi.Node.Classes.NodeSessionResult)'></a>

## NodeSessionResult\(NodeSessionResult\) Constructor

Initializes a new instance of the [NodeSessionResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSessionResult 'DiGi\.Node\.Classes\.NodeSessionResult') class as a copy of another instance\.

```csharp
public NodeSessionResult(DiGi.Node.Classes.NodeSessionResult? nodeSessionResult);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeSessionResult.NodeSessionResult(DiGi.Node.Classes.NodeSessionResult).nodeSessionResult'></a>

`nodeSessionResult` [NodeSessionResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSessionResult 'DiGi\.Node\.Classes\.NodeSessionResult')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeSessionResult.NodeSessionResult(string,int)'></a>

## NodeSessionResult\(string, int\) Constructor

Initializes a new instance of the [NodeSessionResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSessionResult 'DiGi\.Node\.Classes\.NodeSessionResult') class\.

```csharp
public NodeSessionResult(string? sessionToken, int expiresIn);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeSessionResult.NodeSessionResult(string,int).sessionToken'></a>

`sessionToken` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The token of the session\.

<a name='DiGi.Node.Classes.NodeSessionResult.NodeSessionResult(string,int).expiresIn'></a>

`expiresIn` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of seconds it stays valid\.

<a name='DiGi.Node.Classes.NodeSessionResult.NodeSessionResult(System.Text.Json.Nodes.JsonObject)'></a>

## NodeSessionResult\(JsonObject\) Constructor

Initializes a new instance of the [NodeSessionResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSessionResult 'DiGi\.Node\.Classes\.NodeSessionResult') class from its JSON representation\.

```csharp
public NodeSessionResult(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeSessionResult.NodeSessionResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeSessionResult.ExpiresIn'></a>

## NodeSessionResult\.ExpiresIn Property

Gets the number of seconds it stays valid\.

```csharp
public int ExpiresIn { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Classes.NodeSessionResult.SessionToken'></a>

## NodeSessionResult\.SessionToken Property

Gets the token of the session\.

```csharp
public string? SessionToken { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeSettingDefinition'></a>

## NodeSettingDefinition Class

One setting: its key, its default and the range its value may take\. The list is code; keys are added, never renamed\.

```csharp
public class NodeSettingDefinition : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeSettingDefinition

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeSettingDefinition.NodeSettingDefinition(DiGi.Node.Classes.NodeSettingDefinition)'></a>

## NodeSettingDefinition\(NodeSettingDefinition\) Constructor

Initializes a new instance of the [NodeSettingDefinition](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingDefinition 'DiGi\.Node\.Classes\.NodeSettingDefinition') class as a copy of another instance\.

```csharp
public NodeSettingDefinition(DiGi.Node.Classes.NodeSettingDefinition? nodeSettingDefinition);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeSettingDefinition.NodeSettingDefinition(DiGi.Node.Classes.NodeSettingDefinition).nodeSettingDefinition'></a>

`nodeSettingDefinition` [NodeSettingDefinition](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingDefinition 'DiGi\.Node\.Classes\.NodeSettingDefinition')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeSettingDefinition.NodeSettingDefinition(string,string,long,long,long,System.Nullable_long_,System.Collections.Generic.IEnumerable_DiGi.Node.Enums.NodeSettingSource_,bool)'></a>

## NodeSettingDefinition\(string, string, long, long, long, Nullable\<long\>, IEnumerable\<NodeSettingSource\>, bool\) Constructor

Initializes a new instance of the [NodeSettingDefinition](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingDefinition 'DiGi\.Node\.Classes\.NodeSettingDefinition') class\.

```csharp
public NodeSettingDefinition(string? key, string? unit, long defaultValue, long minimum, long maximum, System.Nullable<long> userMinimum, System.Collections.Generic.IEnumerable<DiGi.Node.Enums.NodeSettingSource>? nodeSettingSources, bool isFreeChoice);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeSettingDefinition.NodeSettingDefinition(string,string,long,long,long,System.Nullable_long_,System.Collections.Generic.IEnumerable_DiGi.Node.Enums.NodeSettingSource_,bool).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The key\.

<a name='DiGi.Node.Classes.NodeSettingDefinition.NodeSettingDefinition(string,string,long,long,long,System.Nullable_long_,System.Collections.Generic.IEnumerable_DiGi.Node.Enums.NodeSettingSource_,bool).unit'></a>

`unit` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The unit of the value\.

<a name='DiGi.Node.Classes.NodeSettingDefinition.NodeSettingDefinition(string,string,long,long,long,System.Nullable_long_,System.Collections.Generic.IEnumerable_DiGi.Node.Enums.NodeSettingSource_,bool).defaultValue'></a>

`defaultValue` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The value that counts when nobody stored one\.

<a name='DiGi.Node.Classes.NodeSettingDefinition.NodeSettingDefinition(string,string,long,long,long,System.Nullable_long_,System.Collections.Generic.IEnumerable_DiGi.Node.Enums.NodeSettingSource_,bool).minimum'></a>

`minimum` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The smallest value\.

<a name='DiGi.Node.Classes.NodeSettingDefinition.NodeSettingDefinition(string,string,long,long,long,System.Nullable_long_,System.Collections.Generic.IEnumerable_DiGi.Node.Enums.NodeSettingSource_,bool).maximum'></a>

`maximum` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The largest value\.

<a name='DiGi.Node.Classes.NodeSettingDefinition.NodeSettingDefinition(string,string,long,long,long,System.Nullable_long_,System.Collections.Generic.IEnumerable_DiGi.Node.Enums.NodeSettingSource_,bool).userMinimum'></a>

`userMinimum` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The smallest own value of a user, or null when it is the minimum\.

<a name='DiGi.Node.Classes.NodeSettingDefinition.NodeSettingDefinition(string,string,long,long,long,System.Nullable_long_,System.Collections.Generic.IEnumerable_DiGi.Node.Enums.NodeSettingSource_,bool).nodeSettingSources'></a>

`nodeSettingSources` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[NodeSettingSource](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeSettingSource 'DiGi\.Node\.Enums\.NodeSettingSource')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The levels a value may be stored at; empty for a setting only the person at the machine changes\.

<a name='DiGi.Node.Classes.NodeSettingDefinition.NodeSettingDefinition(string,string,long,long,long,System.Nullable_long_,System.Collections.Generic.IEnumerable_DiGi.Node.Enums.NodeSettingSource_,bool).isFreeChoice'></a>

`isFreeChoice` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The answer whether the own value of a user replaces the allowed one instead of only tightening it\.

<a name='DiGi.Node.Classes.NodeSettingDefinition.NodeSettingDefinition(System.Text.Json.Nodes.JsonObject)'></a>

## NodeSettingDefinition\(JsonObject\) Constructor

Initializes a new instance of the [NodeSettingDefinition](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingDefinition 'DiGi\.Node\.Classes\.NodeSettingDefinition') class from its JSON representation\.

```csharp
public NodeSettingDefinition(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeSettingDefinition.NodeSettingDefinition(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeSettingDefinition.DefaultValue'></a>

## NodeSettingDefinition\.DefaultValue Property

Gets the value that counts when nobody stored one\.

```csharp
public long DefaultValue { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Node.Classes.NodeSettingDefinition.IsFreeChoice'></a>

## NodeSettingDefinition\.IsFreeChoice Property

Gets the answer whether the own value of a user replaces the allowed one instead of only tightening it\.

```csharp
public bool IsFreeChoice { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.Classes.NodeSettingDefinition.Key'></a>

## NodeSettingDefinition\.Key Property

Gets the key\.

```csharp
public string? Key { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeSettingDefinition.Maximum'></a>

## NodeSettingDefinition\.Maximum Property

Gets the largest value\.

```csharp
public long Maximum { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Node.Classes.NodeSettingDefinition.Minimum'></a>

## NodeSettingDefinition\.Minimum Property

Gets the smallest value\.

```csharp
public long Minimum { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Node.Classes.NodeSettingDefinition.NodeSettingSources'></a>

## NodeSettingDefinition\.NodeSettingSources Property

Gets the levels a value may be stored at; empty for a setting only the person at the machine changes\.

```csharp
public System.Collections.Generic.List<DiGi.Node.Enums.NodeSettingSource>? NodeSettingSources { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeSettingSource](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeSettingSource 'DiGi\.Node\.Enums\.NodeSettingSource')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.Classes.NodeSettingDefinition.Unit'></a>

## NodeSettingDefinition\.Unit Property

Gets the unit of the value\.

```csharp
public string? Unit { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeSettingDefinition.UserMinimum'></a>

## NodeSettingDefinition\.UserMinimum Property

Gets the smallest own value of a user, or null when it is the minimum\.

```csharp
public System.Nullable<long> UserMinimum { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeSettingResult'></a>

## NodeSettingResult Class

The value of a setting that counts for an account, and where it comes from\. Stored values are given as stored, so a page can show every level\.

```csharp
public class NodeSettingResult : DiGi.Core.Classes.SerializableResult, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableresult 'DiGi\.Core\.Classes\.SerializableResult') → NodeSettingResult

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeSettingResult.NodeSettingResult(DiGi.Node.Classes.NodeSettingResult)'></a>

## NodeSettingResult\(NodeSettingResult\) Constructor

Initializes a new instance of the [NodeSettingResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingResult 'DiGi\.Node\.Classes\.NodeSettingResult') class as a copy of another instance\.

```csharp
public NodeSettingResult(DiGi.Node.Classes.NodeSettingResult? nodeSettingResult);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeSettingResult.NodeSettingResult(DiGi.Node.Classes.NodeSettingResult).nodeSettingResult'></a>

`nodeSettingResult` [NodeSettingResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingResult 'DiGi\.Node\.Classes\.NodeSettingResult')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeSettingResult.NodeSettingResult(string,long,DiGi.Node.Enums.NodeSettingSource,long,System.Nullable_long_,System.Nullable_long_,System.Nullable_long_,long,long,long,System.Nullable_long_,bool)'></a>

## NodeSettingResult\(string, long, NodeSettingSource, long, Nullable\<long\>, Nullable\<long\>, Nullable\<long\>, long, long, long, Nullable\<long\>, bool\) Constructor

Initializes a new instance of the [NodeSettingResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingResult 'DiGi\.Node\.Classes\.NodeSettingResult') class\.

```csharp
public NodeSettingResult(string? key, long value, DiGi.Node.Enums.NodeSettingSource nodeSettingSource, long allowed, System.Nullable<long> platformValue, System.Nullable<long> accountValue, System.Nullable<long> userValue, long defaultValue, long minimum, long maximum, System.Nullable<long> userMinimum, bool isOutOfRange);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeSettingResult.NodeSettingResult(string,long,DiGi.Node.Enums.NodeSettingSource,long,System.Nullable_long_,System.Nullable_long_,System.Nullable_long_,long,long,long,System.Nullable_long_,bool).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The key\.

<a name='DiGi.Node.Classes.NodeSettingResult.NodeSettingResult(string,long,DiGi.Node.Enums.NodeSettingSource,long,System.Nullable_long_,System.Nullable_long_,System.Nullable_long_,long,long,long,System.Nullable_long_,bool).value'></a>

`value` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The value that counts\.

<a name='DiGi.Node.Classes.NodeSettingResult.NodeSettingResult(string,long,DiGi.Node.Enums.NodeSettingSource,long,System.Nullable_long_,System.Nullable_long_,System.Nullable_long_,long,long,long,System.Nullable_long_,bool).nodeSettingSource'></a>

`nodeSettingSource` [NodeSettingSource](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeSettingSource 'DiGi\.Node\.Enums\.NodeSettingSource')

The level the value comes from; [Undefined](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeSettingSource.Undefined 'DiGi\.Node\.Enums\.NodeSettingSource\.Undefined') for the default\.

<a name='DiGi.Node.Classes.NodeSettingResult.NodeSettingResult(string,long,DiGi.Node.Enums.NodeSettingSource,long,System.Nullable_long_,System.Nullable_long_,System.Nullable_long_,long,long,long,System.Nullable_long_,bool).allowed'></a>

`allowed` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The value the operator allows the account\.

<a name='DiGi.Node.Classes.NodeSettingResult.NodeSettingResult(string,long,DiGi.Node.Enums.NodeSettingSource,long,System.Nullable_long_,System.Nullable_long_,System.Nullable_long_,long,long,long,System.Nullable_long_,bool).platformValue'></a>

`platformValue` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The stored value for everybody\.

<a name='DiGi.Node.Classes.NodeSettingResult.NodeSettingResult(string,long,DiGi.Node.Enums.NodeSettingSource,long,System.Nullable_long_,System.Nullable_long_,System.Nullable_long_,long,long,long,System.Nullable_long_,bool).accountValue'></a>

`accountValue` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The stored value of the operator for the account\.

<a name='DiGi.Node.Classes.NodeSettingResult.NodeSettingResult(string,long,DiGi.Node.Enums.NodeSettingSource,long,System.Nullable_long_,System.Nullable_long_,System.Nullable_long_,long,long,long,System.Nullable_long_,bool).userValue'></a>

`userValue` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The stored own value of the account\.

<a name='DiGi.Node.Classes.NodeSettingResult.NodeSettingResult(string,long,DiGi.Node.Enums.NodeSettingSource,long,System.Nullable_long_,System.Nullable_long_,System.Nullable_long_,long,long,long,System.Nullable_long_,bool).defaultValue'></a>

`defaultValue` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The default\.

<a name='DiGi.Node.Classes.NodeSettingResult.NodeSettingResult(string,long,DiGi.Node.Enums.NodeSettingSource,long,System.Nullable_long_,System.Nullable_long_,System.Nullable_long_,long,long,long,System.Nullable_long_,bool).minimum'></a>

`minimum` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The smallest value\.

<a name='DiGi.Node.Classes.NodeSettingResult.NodeSettingResult(string,long,DiGi.Node.Enums.NodeSettingSource,long,System.Nullable_long_,System.Nullable_long_,System.Nullable_long_,long,long,long,System.Nullable_long_,bool).maximum'></a>

`maximum` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The largest value\.

<a name='DiGi.Node.Classes.NodeSettingResult.NodeSettingResult(string,long,DiGi.Node.Enums.NodeSettingSource,long,System.Nullable_long_,System.Nullable_long_,System.Nullable_long_,long,long,long,System.Nullable_long_,bool).userMinimum'></a>

`userMinimum` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The smallest own value of a user, or null when it is the minimum\.

<a name='DiGi.Node.Classes.NodeSettingResult.NodeSettingResult(string,long,DiGi.Node.Enums.NodeSettingSource,long,System.Nullable_long_,System.Nullable_long_,System.Nullable_long_,long,long,long,System.Nullable_long_,bool).isOutOfRange'></a>

`isOutOfRange` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The answer whether a stored value lies outside its range and was counted as the nearest end; the caller logs it at Error\.

<a name='DiGi.Node.Classes.NodeSettingResult.NodeSettingResult(System.Text.Json.Nodes.JsonObject)'></a>

## NodeSettingResult\(JsonObject\) Constructor

Initializes a new instance of the [NodeSettingResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingResult 'DiGi\.Node\.Classes\.NodeSettingResult') class from its JSON representation\.

```csharp
public NodeSettingResult(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeSettingResult.NodeSettingResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeSettingResult.AccountValue'></a>

## NodeSettingResult\.AccountValue Property

Gets the stored value of the operator for the account\.

```csharp
public System.Nullable<long> AccountValue { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeSettingResult.Allowed'></a>

## NodeSettingResult\.Allowed Property

Gets the value the operator allows the account\.

```csharp
public long Allowed { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Node.Classes.NodeSettingResult.DefaultValue'></a>

## NodeSettingResult\.DefaultValue Property

Gets the default\.

```csharp
public long DefaultValue { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Node.Classes.NodeSettingResult.IsOutOfRange'></a>

## NodeSettingResult\.IsOutOfRange Property

Gets the answer whether a stored value lies outside its range and was counted as the nearest end; the caller logs it at Error\.

```csharp
public bool IsOutOfRange { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.Classes.NodeSettingResult.Key'></a>

## NodeSettingResult\.Key Property

Gets the key\.

```csharp
public string? Key { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeSettingResult.Maximum'></a>

## NodeSettingResult\.Maximum Property

Gets the largest value\.

```csharp
public long Maximum { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Node.Classes.NodeSettingResult.Minimum'></a>

## NodeSettingResult\.Minimum Property

Gets the smallest value\.

```csharp
public long Minimum { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Node.Classes.NodeSettingResult.PlatformValue'></a>

## NodeSettingResult\.PlatformValue Property

Gets the stored value for everybody\.

```csharp
public System.Nullable<long> PlatformValue { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeSettingResult.Source'></a>

## NodeSettingResult\.Source Property

Gets the level the value comes from; [Undefined](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeSettingSource.Undefined 'DiGi\.Node\.Enums\.NodeSettingSource\.Undefined') for the default\.

```csharp
public DiGi.Node.Enums.NodeSettingSource Source { get; }
```

#### Property Value
[NodeSettingSource](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeSettingSource 'DiGi\.Node\.Enums\.NodeSettingSource')

<a name='DiGi.Node.Classes.NodeSettingResult.UserMinimum'></a>

## NodeSettingResult\.UserMinimum Property

Gets the smallest own value of a user, or null when it is [Minimum](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingResult.Minimum 'DiGi\.Node\.Classes\.NodeSettingResult\.Minimum')\. It may lie below [Minimum](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingResult.Minimum 'DiGi\.Node\.Classes\.NodeSettingResult\.Minimum'), which limits the values the operator stores\.

```csharp
public System.Nullable<long> UserMinimum { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeSettingResult.UserValue'></a>

## NodeSettingResult\.UserValue Property

Gets the stored own value of the account\.

```csharp
public System.Nullable<long> UserValue { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeSettingResult.Value'></a>

## NodeSettingResult\.Value Property

Gets the value that counts\.

```csharp
public long Value { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Node.Classes.NodeSettingsResult'></a>

## NodeSettingsResult Class

The settings of an account\.

```csharp
public class NodeSettingsResult : DiGi.Core.Classes.SerializableResult, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableresult 'DiGi\.Core\.Classes\.SerializableResult') → NodeSettingsResult

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeSettingsResult.NodeSettingsResult(DiGi.Node.Classes.NodeSettingsResult)'></a>

## NodeSettingsResult\(NodeSettingsResult\) Constructor

Initializes a new instance of the [NodeSettingsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingsResult 'DiGi\.Node\.Classes\.NodeSettingsResult') class as a copy of another instance\.

```csharp
public NodeSettingsResult(DiGi.Node.Classes.NodeSettingsResult? nodeSettingsResult);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeSettingsResult.NodeSettingsResult(DiGi.Node.Classes.NodeSettingsResult).nodeSettingsResult'></a>

`nodeSettingsResult` [NodeSettingsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingsResult 'DiGi\.Node\.Classes\.NodeSettingsResult')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeSettingsResult.NodeSettingsResult(System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeSettingResult_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeSettingUsage_)'></a>

## NodeSettingsResult\(IEnumerable\<NodeSettingResult\>, IEnumerable\<NodeSettingUsage\>\) Constructor

Initializes a new instance of the [NodeSettingsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingsResult 'DiGi\.Node\.Classes\.NodeSettingsResult') class\.

```csharp
public NodeSettingsResult(System.Collections.Generic.IEnumerable<DiGi.Node.Classes.NodeSettingResult>? nodeSettingResults, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.NodeSettingUsage>? nodeSettingUsages);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeSettingsResult.NodeSettingsResult(System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeSettingResult_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeSettingUsage_).nodeSettingResults'></a>

`nodeSettingResults` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[NodeSettingResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingResult 'DiGi\.Node\.Classes\.NodeSettingResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The effective values with their ranges\.

<a name='DiGi.Node.Classes.NodeSettingsResult.NodeSettingsResult(System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeSettingResult_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeSettingUsage_).nodeSettingUsages'></a>

`nodeSettingUsages` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[NodeSettingUsage](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingUsage 'DiGi\.Node\.Classes\.NodeSettingUsage')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The current use\.

<a name='DiGi.Node.Classes.NodeSettingsResult.NodeSettingsResult(System.Text.Json.Nodes.JsonObject)'></a>

## NodeSettingsResult\(JsonObject\) Constructor

Initializes a new instance of the [NodeSettingsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingsResult 'DiGi\.Node\.Classes\.NodeSettingsResult') class from its JSON representation\.

```csharp
public NodeSettingsResult(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeSettingsResult.NodeSettingsResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeSettingsResult.NodeSettingResults'></a>

## NodeSettingsResult\.NodeSettingResults Property

Gets the effective values with their ranges\.

```csharp
public System.Collections.Generic.List<DiGi.Node.Classes.NodeSettingResult>? NodeSettingResults { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeSettingResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingResult 'DiGi\.Node\.Classes\.NodeSettingResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.Classes.NodeSettingsResult.NodeSettingUsages'></a>

## NodeSettingsResult\.NodeSettingUsages Property

Gets the current use\.

```csharp
public System.Collections.Generic.List<DiGi.Node.Classes.NodeSettingUsage>? NodeSettingUsages { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeSettingUsage](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingUsage 'DiGi\.Node\.Classes\.NodeSettingUsage')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.Classes.NodeSettingUsage'></a>

## NodeSettingUsage Class

How much of a limit an account uses now\.

```csharp
public class NodeSettingUsage : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeSettingUsage

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeSettingUsage.NodeSettingUsage(DiGi.Node.Classes.NodeSettingUsage)'></a>

## NodeSettingUsage\(NodeSettingUsage\) Constructor

Initializes a new instance of the [NodeSettingUsage](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingUsage 'DiGi\.Node\.Classes\.NodeSettingUsage') class as a copy of another instance\.

```csharp
public NodeSettingUsage(DiGi.Node.Classes.NodeSettingUsage? nodeSettingUsage);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeSettingUsage.NodeSettingUsage(DiGi.Node.Classes.NodeSettingUsage).nodeSettingUsage'></a>

`nodeSettingUsage` [NodeSettingUsage](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingUsage 'DiGi\.Node\.Classes\.NodeSettingUsage')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeSettingUsage.NodeSettingUsage(string,long)'></a>

## NodeSettingUsage\(string, long\) Constructor

Initializes a new instance of the [NodeSettingUsage](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingUsage 'DiGi\.Node\.Classes\.NodeSettingUsage') class\.

```csharp
public NodeSettingUsage(string? key, long value);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeSettingUsage.NodeSettingUsage(string,long).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The key of the setting\.

<a name='DiGi.Node.Classes.NodeSettingUsage.NodeSettingUsage(string,long).value'></a>

`value` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The current use\.

<a name='DiGi.Node.Classes.NodeSettingUsage.NodeSettingUsage(System.Text.Json.Nodes.JsonObject)'></a>

## NodeSettingUsage\(JsonObject\) Constructor

Initializes a new instance of the [NodeSettingUsage](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingUsage 'DiGi\.Node\.Classes\.NodeSettingUsage') class from its JSON representation\.

```csharp
public NodeSettingUsage(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeSettingUsage.NodeSettingUsage(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeSettingUsage.Key'></a>

## NodeSettingUsage\.Key Property

Gets the key of the setting\.

```csharp
public string? Key { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeSettingUsage.Value'></a>

## NodeSettingUsage\.Value Property

Gets the current use\.

```csharp
public long Value { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Node.Classes.NodeSignedContent'></a>

## NodeSignedContent Class

A document signed with a release key: the release index \([NodeReleaseIndex](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeReleaseIndex 'DiGi\.Node\.Classes\.NodeReleaseIndex')\) or the list of server keys \([PackageKeyList](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageKeyList 'DiGi\.Node\.Classes\.PackageKeyList')\)\. The exact bytes travel beside the signature, so nothing has to be written again to check them\.

```csharp
public class NodeSignedContent : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeSignedContent

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeSignedContent.NodeSignedContent(DiGi.Node.Classes.NodeSignedContent)'></a>

## NodeSignedContent\(NodeSignedContent\) Constructor

Initializes a new instance of the [NodeSignedContent](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSignedContent 'DiGi\.Node\.Classes\.NodeSignedContent') class as a copy of another instance\.

```csharp
public NodeSignedContent(DiGi.Node.Classes.NodeSignedContent? nodeSignedContent);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeSignedContent.NodeSignedContent(DiGi.Node.Classes.NodeSignedContent).nodeSignedContent'></a>

`nodeSignedContent` [NodeSignedContent](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSignedContent 'DiGi\.Node\.Classes\.NodeSignedContent')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeSignedContent.NodeSignedContent(string,DiGi.Node.Classes.PackageSignature)'></a>

## NodeSignedContent\(string, PackageSignature\) Constructor

Initializes a new instance of the [NodeSignedContent](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSignedContent 'DiGi\.Node\.Classes\.NodeSignedContent') class\.

```csharp
public NodeSignedContent(string? content, DiGi.Node.Classes.PackageSignature? signature);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeSignedContent.NodeSignedContent(string,DiGi.Node.Classes.PackageSignature).content'></a>

`content` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The exact bytes of the document, Base64\.

<a name='DiGi.Node.Classes.NodeSignedContent.NodeSignedContent(string,DiGi.Node.Classes.PackageSignature).signature'></a>

`signature` [PackageSignature](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageSignature 'DiGi\.Node\.Classes\.PackageSignature')

The signature over the purpose of the document and its bytes, or null\.

<a name='DiGi.Node.Classes.NodeSignedContent.NodeSignedContent(System.Text.Json.Nodes.JsonObject)'></a>

## NodeSignedContent\(JsonObject\) Constructor

Initializes a new instance of the [NodeSignedContent](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSignedContent 'DiGi\.Node\.Classes\.NodeSignedContent') class from its JSON representation\.

```csharp
public NodeSignedContent(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeSignedContent.NodeSignedContent(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeSignedContent.Content'></a>

## NodeSignedContent\.Content Property

Gets the exact bytes of the document, Base64\.

```csharp
public string? Content { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeSignedContent.Signature'></a>

## NodeSignedContent\.Signature Property

Gets the signature over the purpose of the document and its bytes, or null\.

```csharp
public DiGi.Node.Classes.PackageSignature? Signature { get; }
```

#### Property Value
[PackageSignature](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageSignature 'DiGi\.Node\.Classes\.PackageSignature')

<a name='DiGi.Node.Classes.NodeSignedManifestResult'></a>

## NodeSignedManifestResult Class

The manifest of a package with its signature\.

```csharp
public class NodeSignedManifestResult : DiGi.Core.Classes.SerializableResult, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableresult 'DiGi\.Core\.Classes\.SerializableResult') → NodeSignedManifestResult

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeSignedManifestResult.NodeSignedManifestResult(DiGi.Node.Classes.NodeSignedManifestResult)'></a>

## NodeSignedManifestResult\(NodeSignedManifestResult\) Constructor

Initializes a new instance of the [NodeSignedManifestResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSignedManifestResult 'DiGi\.Node\.Classes\.NodeSignedManifestResult') class as a copy of another instance\.

```csharp
public NodeSignedManifestResult(DiGi.Node.Classes.NodeSignedManifestResult? nodeSignedManifestResult);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeSignedManifestResult.NodeSignedManifestResult(DiGi.Node.Classes.NodeSignedManifestResult).nodeSignedManifestResult'></a>

`nodeSignedManifestResult` [NodeSignedManifestResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSignedManifestResult 'DiGi\.Node\.Classes\.NodeSignedManifestResult')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeSignedManifestResult.NodeSignedManifestResult(string,DiGi.Node.Classes.PackageSignature)'></a>

## NodeSignedManifestResult\(string, PackageSignature\) Constructor

Initializes a new instance of the [NodeSignedManifestResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSignedManifestResult 'DiGi\.Node\.Classes\.NodeSignedManifestResult') class\.

```csharp
public NodeSignedManifestResult(string? manifest, DiGi.Node.Classes.PackageSignature? signature);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeSignedManifestResult.NodeSignedManifestResult(string,DiGi.Node.Classes.PackageSignature).manifest'></a>

`manifest` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The exact bytes of the manifest, Base64\.

<a name='DiGi.Node.Classes.NodeSignedManifestResult.NodeSignedManifestResult(string,DiGi.Node.Classes.PackageSignature).signature'></a>

`signature` [PackageSignature](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageSignature 'DiGi\.Node\.Classes\.PackageSignature')

The signature over the manifest, or null\.

<a name='DiGi.Node.Classes.NodeSignedManifestResult.NodeSignedManifestResult(System.Text.Json.Nodes.JsonObject)'></a>

## NodeSignedManifestResult\(JsonObject\) Constructor

Initializes a new instance of the [NodeSignedManifestResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSignedManifestResult 'DiGi\.Node\.Classes\.NodeSignedManifestResult') class from its JSON representation\.

```csharp
public NodeSignedManifestResult(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeSignedManifestResult.NodeSignedManifestResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeSignedManifestResult.Manifest'></a>

## NodeSignedManifestResult\.Manifest Property

Gets the exact bytes of the manifest, Base64\.

```csharp
public string? Manifest { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeSignedManifestResult.Signature'></a>

## NodeSignedManifestResult\.Signature Property

Gets the signature over the manifest, or null\.

```csharp
public DiGi.Node.Classes.PackageSignature? Signature { get; }
```

#### Property Value
[PackageSignature](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageSignature 'DiGi\.Node\.Classes\.PackageSignature')

<a name='DiGi.Node.Classes.NodeSpecification'></a>

## NodeSpecification Class

What a machine can do, as its tray reports it\. It describes capacity, never identity: no serial numbers, addresses or user names\. A value that could not be read is null\.

```csharp
public class NodeSpecification : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeSpecification

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeSpecification.NodeSpecification(DiGi.Node.Classes.CpuSpecification,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.GpuSpecification_,System.Nullable_int_,string,System.Nullable_int_,System.Nullable_System.DateTimeOffset_,string,System.Nullable_bool_,DiGi.Node.Classes.BenchmarkSpecification)'></a>

## NodeSpecification\(CpuSpecification, Nullable\<int\>, IEnumerable\<GpuSpecification\>, Nullable\<int\>, string, Nullable\<int\>, Nullable\<DateTimeOffset\>, string, Nullable\<bool\>, BenchmarkSpecification\) Constructor

Initializes a new instance of the [NodeSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSpecification 'DiGi\.Node\.Classes\.NodeSpecification') class\.

```csharp
public NodeSpecification(DiGi.Node.Classes.CpuSpecification? cpuSpecification, System.Nullable<int> memoryMiB, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.GpuSpecification>? gpuSpecifications, System.Nullable<int> freeDiskGiB, string? osVersion, System.Nullable<int> osBuild, System.Nullable<System.DateTimeOffset> osUpdatedAt, string? dotNetRuntime, System.Nullable<bool> hasBattery, DiGi.Node.Classes.BenchmarkSpecification? benchmarkSpecification);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeSpecification.NodeSpecification(DiGi.Node.Classes.CpuSpecification,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.GpuSpecification_,System.Nullable_int_,string,System.Nullable_int_,System.Nullable_System.DateTimeOffset_,string,System.Nullable_bool_,DiGi.Node.Classes.BenchmarkSpecification).cpuSpecification'></a>

`cpuSpecification` [CpuSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.CpuSpecification 'DiGi\.Node\.Classes\.CpuSpecification')

The processor\.

<a name='DiGi.Node.Classes.NodeSpecification.NodeSpecification(DiGi.Node.Classes.CpuSpecification,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.GpuSpecification_,System.Nullable_int_,string,System.Nullable_int_,System.Nullable_System.DateTimeOffset_,string,System.Nullable_bool_,DiGi.Node.Classes.BenchmarkSpecification).memoryMiB'></a>

`memoryMiB` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The physical memory in MiB\.

<a name='DiGi.Node.Classes.NodeSpecification.NodeSpecification(DiGi.Node.Classes.CpuSpecification,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.GpuSpecification_,System.Nullable_int_,string,System.Nullable_int_,System.Nullable_System.DateTimeOffset_,string,System.Nullable_bool_,DiGi.Node.Classes.BenchmarkSpecification).gpuSpecifications'></a>

`gpuSpecifications` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[GpuSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.GpuSpecification 'DiGi\.Node\.Classes\.GpuSpecification')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The graphics adapters, without software adapters\.

<a name='DiGi.Node.Classes.NodeSpecification.NodeSpecification(DiGi.Node.Classes.CpuSpecification,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.GpuSpecification_,System.Nullable_int_,string,System.Nullable_int_,System.Nullable_System.DateTimeOffset_,string,System.Nullable_bool_,DiGi.Node.Classes.BenchmarkSpecification).freeDiskGiB'></a>

`freeDiskGiB` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The free space of the data volume in whole GiB\.

<a name='DiGi.Node.Classes.NodeSpecification.NodeSpecification(DiGi.Node.Classes.CpuSpecification,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.GpuSpecification_,System.Nullable_int_,string,System.Nullable_int_,System.Nullable_System.DateTimeOffset_,string,System.Nullable_bool_,DiGi.Node.Classes.BenchmarkSpecification).osVersion'></a>

`osVersion` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the Windows version\.

<a name='DiGi.Node.Classes.NodeSpecification.NodeSpecification(DiGi.Node.Classes.CpuSpecification,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.GpuSpecification_,System.Nullable_int_,string,System.Nullable_int_,System.Nullable_System.DateTimeOffset_,string,System.Nullable_bool_,DiGi.Node.Classes.BenchmarkSpecification).osBuild'></a>

`osBuild` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The Windows build number\.

<a name='DiGi.Node.Classes.NodeSpecification.NodeSpecification(DiGi.Node.Classes.CpuSpecification,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.GpuSpecification_,System.Nullable_int_,string,System.Nullable_int_,System.Nullable_System.DateTimeOffset_,string,System.Nullable_bool_,DiGi.Node.Classes.BenchmarkSpecification).osUpdatedAt'></a>

`osUpdatedAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The day of the last Windows quality update\.

<a name='DiGi.Node.Classes.NodeSpecification.NodeSpecification(DiGi.Node.Classes.CpuSpecification,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.GpuSpecification_,System.Nullable_int_,string,System.Nullable_int_,System.Nullable_System.DateTimeOffset_,string,System.Nullable_bool_,DiGi.Node.Classes.BenchmarkSpecification).dotNetRuntime'></a>

`dotNetRuntime` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version of the \.NET runtime\.

<a name='DiGi.Node.Classes.NodeSpecification.NodeSpecification(DiGi.Node.Classes.CpuSpecification,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.GpuSpecification_,System.Nullable_int_,string,System.Nullable_int_,System.Nullable_System.DateTimeOffset_,string,System.Nullable_bool_,DiGi.Node.Classes.BenchmarkSpecification).hasBattery'></a>

`hasBattery` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The answer whether the machine has a battery\.

<a name='DiGi.Node.Classes.NodeSpecification.NodeSpecification(DiGi.Node.Classes.CpuSpecification,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.GpuSpecification_,System.Nullable_int_,string,System.Nullable_int_,System.Nullable_System.DateTimeOffset_,string,System.Nullable_bool_,DiGi.Node.Classes.BenchmarkSpecification).benchmarkSpecification'></a>

`benchmarkSpecification` [BenchmarkSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.BenchmarkSpecification 'DiGi\.Node\.Classes\.BenchmarkSpecification')

The last benchmark result\.

<a name='DiGi.Node.Classes.NodeSpecification.NodeSpecification(DiGi.Node.Classes.NodeSpecification)'></a>

## NodeSpecification\(NodeSpecification\) Constructor

Initializes a new instance of the [NodeSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSpecification 'DiGi\.Node\.Classes\.NodeSpecification') class as a copy of another instance\.

```csharp
public NodeSpecification(DiGi.Node.Classes.NodeSpecification? nodeSpecification);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeSpecification.NodeSpecification(DiGi.Node.Classes.NodeSpecification).nodeSpecification'></a>

`nodeSpecification` [NodeSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSpecification 'DiGi\.Node\.Classes\.NodeSpecification')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeSpecification.NodeSpecification(System.Text.Json.Nodes.JsonObject)'></a>

## NodeSpecification\(JsonObject\) Constructor

Initializes a new instance of the [NodeSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSpecification 'DiGi\.Node\.Classes\.NodeSpecification') class from its JSON representation\.

```csharp
public NodeSpecification(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeSpecification.NodeSpecification(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeSpecification.Benchmark'></a>

## NodeSpecification\.Benchmark Property

Gets the last benchmark result\.

```csharp
public DiGi.Node.Classes.BenchmarkSpecification? Benchmark { get; }
```

#### Property Value
[BenchmarkSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.BenchmarkSpecification 'DiGi\.Node\.Classes\.BenchmarkSpecification')

<a name='DiGi.Node.Classes.NodeSpecification.Cpu'></a>

## NodeSpecification\.Cpu Property

Gets the processor\.

```csharp
public DiGi.Node.Classes.CpuSpecification? Cpu { get; }
```

#### Property Value
[CpuSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.CpuSpecification 'DiGi\.Node\.Classes\.CpuSpecification')

<a name='DiGi.Node.Classes.NodeSpecification.DotNetRuntime'></a>

## NodeSpecification\.DotNetRuntime Property

Gets the version of the \.NET runtime\.

```csharp
public string? DotNetRuntime { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeSpecification.FreeDiskGiB'></a>

## NodeSpecification\.FreeDiskGiB Property

Gets the free space of the data volume in whole GiB\.

```csharp
public System.Nullable<int> FreeDiskGiB { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeSpecification.Gpus'></a>

## NodeSpecification\.Gpus Property

Gets the graphics adapters, without software adapters\.

```csharp
public System.Collections.Generic.List<DiGi.Node.Classes.GpuSpecification>? Gpus { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[GpuSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.GpuSpecification 'DiGi\.Node\.Classes\.GpuSpecification')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.Classes.NodeSpecification.HasBattery'></a>

## NodeSpecification\.HasBattery Property

Gets the answer whether the machine has a battery\.

```csharp
public System.Nullable<bool> HasBattery { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeSpecification.MemoryMiB'></a>

## NodeSpecification\.MemoryMiB Property

Gets the physical memory in MiB\.

```csharp
public System.Nullable<int> MemoryMiB { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeSpecification.OsBuild'></a>

## NodeSpecification\.OsBuild Property

Gets the Windows build number\.

```csharp
public System.Nullable<int> OsBuild { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeSpecification.OsUpdatedAt'></a>

## NodeSpecification\.OsUpdatedAt Property

Gets the day of the last Windows quality update\.

```csharp
public System.Nullable<System.DateTimeOffset> OsUpdatedAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeSpecification.OsVersion'></a>

## NodeSpecification\.OsVersion Property

Gets the name of the Windows version\.

```csharp
public string? OsVersion { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeStatusOptions'></a>

## NodeStatusOptions Class

The server values the status of a machine depends on\. The defaults are the agreed ones\.

```csharp
public class NodeStatusOptions : DiGi.Core.Classes.SerializableOptions, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableOptions](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableoptions 'DiGi\.Core\.Classes\.SerializableOptions') → NodeStatusOptions

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeStatusOptions.NodeStatusOptions()'></a>

## NodeStatusOptions\(\) Constructor

Initializes a new instance of the [NodeStatusOptions](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeStatusOptions 'DiGi\.Node\.Classes\.NodeStatusOptions') class with the default values\.

```csharp
public NodeStatusOptions();
```

<a name='DiGi.Node.Classes.NodeStatusOptions.NodeStatusOptions(DiGi.Node.Classes.NodeStatusOptions)'></a>

## NodeStatusOptions\(NodeStatusOptions\) Constructor

Initializes a new instance of the [NodeStatusOptions](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeStatusOptions 'DiGi\.Node\.Classes\.NodeStatusOptions') class as a copy of another instance\.

```csharp
public NodeStatusOptions(DiGi.Node.Classes.NodeStatusOptions? nodeStatusOptions);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeStatusOptions.NodeStatusOptions(DiGi.Node.Classes.NodeStatusOptions).nodeStatusOptions'></a>

`nodeStatusOptions` [NodeStatusOptions](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeStatusOptions 'DiGi\.Node\.Classes\.NodeStatusOptions')

The instance to copy, or null for the default values\.

<a name='DiGi.Node.Classes.NodeStatusOptions.NodeStatusOptions(System.Text.Json.Nodes.JsonObject)'></a>

## NodeStatusOptions\(JsonObject\) Constructor

Initializes a new instance of the [NodeStatusOptions](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeStatusOptions 'DiGi\.Node\.Classes\.NodeStatusOptions') class from its JSON representation\.

```csharp
public NodeStatusOptions(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeStatusOptions.NodeStatusOptions(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeStatusOptions.LeaseSeconds'></a>

## NodeStatusOptions\.LeaseSeconds Property

Gets or sets the number of seconds a lease lasts without a renewal\.

```csharp
public int LeaseSeconds { get; set; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Classes.NodeStatusOptions.MaxWaitSeconds'></a>

## NodeStatusOptions\.MaxWaitSeconds Property

Gets or sets the number of seconds a heartbeat is held open; 0 switches the long\-poll off\.

```csharp
public int MaxWaitSeconds { get; set; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Classes.NodeStatusOptions.MinimumVersion'></a>

## NodeStatusOptions\.MinimumVersion Property

Gets or sets the oldest application version that gets jobs, or null when there is none\.

```csharp
public string? MinimumVersion { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeStatusOptions.MinimumWindowsBuild'></a>

## NodeStatusOptions\.MinimumWindowsBuild Property

Gets or sets the oldest Windows build that gets jobs, or null when there is none\. An unknown build of a machine is refused either way\.

```csharp
public System.Nullable<int> MinimumWindowsBuild { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeStatusOptions.NextHeartbeatSeconds'></a>

## NodeStatusOptions\.NextHeartbeatSeconds Property

Gets or sets the number of seconds between two heartbeats without the long\-poll\.

```csharp
public int NextHeartbeatSeconds { get; set; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Classes.NodeStatusOptions.ServerStartedAt'></a>

## NodeStatusOptions\.ServerStartedAt Property

Gets or sets the time the server started, or the kill switch was turned on again; null when there is no start to wait for\.

```csharp
public System.Nullable<System.DateTimeOffset> ServerStartedAt { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeStatusOptions.StartGraceSeconds'></a>

## NodeStatusOptions\.StartGraceSeconds Property

Gets or sets the number of seconds after a server start in which a silent machine is not called unavailable and no lease runs out\.

```csharp
public int StartGraceSeconds { get; set; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Classes.NodeTaskResult'></a>

## NodeTaskResult Class

What a task package returns\.

```csharp
public class NodeTaskResult : DiGi.Core.Classes.SerializableResult, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableresult 'DiGi\.Core\.Classes\.SerializableResult') → NodeTaskResult

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeTaskResult.NodeTaskResult(bool,string,string)'></a>

## NodeTaskResult\(bool, string, string\) Constructor

Initializes a new instance of the [NodeTaskResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeTaskResult 'DiGi\.Node\.Classes\.NodeTaskResult') class\.

```csharp
public NodeTaskResult(bool succeeded, string? resultJson, string? message);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeTaskResult.NodeTaskResult(bool,string,string).succeeded'></a>

`succeeded` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The answer whether the task succeeded\.

<a name='DiGi.Node.Classes.NodeTaskResult.NodeTaskResult(bool,string,string).resultJson'></a>

`resultJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The result as JSON text\.

<a name='DiGi.Node.Classes.NodeTaskResult.NodeTaskResult(bool,string,string).message'></a>

`message` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The message for the user, for example why the task failed\.

<a name='DiGi.Node.Classes.NodeTaskResult.NodeTaskResult(DiGi.Node.Classes.NodeTaskResult)'></a>

## NodeTaskResult\(NodeTaskResult\) Constructor

Initializes a new instance of the [NodeTaskResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeTaskResult 'DiGi\.Node\.Classes\.NodeTaskResult') class as a copy of another instance\.

```csharp
public NodeTaskResult(DiGi.Node.Classes.NodeTaskResult? nodeTaskResult);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeTaskResult.NodeTaskResult(DiGi.Node.Classes.NodeTaskResult).nodeTaskResult'></a>

`nodeTaskResult` [NodeTaskResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeTaskResult 'DiGi\.Node\.Classes\.NodeTaskResult')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeTaskResult.NodeTaskResult(System.Text.Json.Nodes.JsonObject)'></a>

## NodeTaskResult\(JsonObject\) Constructor

Initializes a new instance of the [NodeTaskResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeTaskResult 'DiGi\.Node\.Classes\.NodeTaskResult') class from its JSON representation\.

```csharp
public NodeTaskResult(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeTaskResult.NodeTaskResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeTaskResult.Message'></a>

## NodeTaskResult\.Message Property

Gets the message for the user, for example why the task failed\.

```csharp
public string? Message { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeTaskResult.ResultJson'></a>

## NodeTaskResult\.ResultJson Property

Gets the result as JSON text\.

```csharp
public string? ResultJson { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeTaskResult.Succeeded'></a>

## NodeTaskResult\.Succeeded Property

Gets the answer whether the task succeeded\.

```csharp
public bool Succeeded { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.Classes.NodeUpdateRequiredResult'></a>

## NodeUpdateRequiredResult Class

The failed answer to a tray below the minimum version\.

```csharp
public class NodeUpdateRequiredResult : DiGi.Node.Classes.NodeErrorResult
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableresult 'DiGi\.Core\.Classes\.SerializableResult') → [NodeErrorResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeErrorResult 'DiGi\.Node\.Classes\.NodeErrorResult') → NodeUpdateRequiredResult
### Constructors

<a name='DiGi.Node.Classes.NodeUpdateRequiredResult.NodeUpdateRequiredResult(DiGi.Node.Classes.NodeUpdateRequiredResult)'></a>

## NodeUpdateRequiredResult\(NodeUpdateRequiredResult\) Constructor

Initializes a new instance of the [NodeUpdateRequiredResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeUpdateRequiredResult 'DiGi\.Node\.Classes\.NodeUpdateRequiredResult') class as a copy of another instance\.

```csharp
public NodeUpdateRequiredResult(DiGi.Node.Classes.NodeUpdateRequiredResult? nodeUpdateRequiredResult);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeUpdateRequiredResult.NodeUpdateRequiredResult(DiGi.Node.Classes.NodeUpdateRequiredResult).nodeUpdateRequiredResult'></a>

`nodeUpdateRequiredResult` [NodeUpdateRequiredResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeUpdateRequiredResult 'DiGi\.Node\.Classes\.NodeUpdateRequiredResult')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeUpdateRequiredResult.NodeUpdateRequiredResult(string,string,string)'></a>

## NodeUpdateRequiredResult\(string, string, string\) Constructor

Initializes a new instance of the [NodeUpdateRequiredResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeUpdateRequiredResult 'DiGi\.Node\.Classes\.NodeUpdateRequiredResult') class\.

```csharp
public NodeUpdateRequiredResult(string? code, string? message, string? minimumVersion);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeUpdateRequiredResult.NodeUpdateRequiredResult(string,string,string).code'></a>

`code` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The stable error code\.

<a name='DiGi.Node.Classes.NodeUpdateRequiredResult.NodeUpdateRequiredResult(string,string,string).message'></a>

`message` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The text for a person, or null\.

<a name='DiGi.Node.Classes.NodeUpdateRequiredResult.NodeUpdateRequiredResult(string,string,string).minimumVersion'></a>

`minimumVersion` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The lowest tray version that gets jobs\.

<a name='DiGi.Node.Classes.NodeUpdateRequiredResult.NodeUpdateRequiredResult(System.Text.Json.Nodes.JsonObject)'></a>

## NodeUpdateRequiredResult\(JsonObject\) Constructor

Initializes a new instance of the [NodeUpdateRequiredResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeUpdateRequiredResult 'DiGi\.Node\.Classes\.NodeUpdateRequiredResult') class from its JSON representation\.

```csharp
public NodeUpdateRequiredResult(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeUpdateRequiredResult.NodeUpdateRequiredResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeUpdateRequiredResult.MinimumVersion'></a>

## NodeUpdateRequiredResult\.MinimumVersion Property

Gets the lowest tray version that gets jobs\.

```csharp
public string? MinimumVersion { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeUser'></a>

## NodeUser Class

An account of the DiGi platform as DiGi\.Node sees it\. The email is a copy for display and mail only, never used to compare accounts\.

```csharp
public class NodeUser : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeUser

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeUser.NodeUser(DiGi.Node.Classes.NodeUser)'></a>

## NodeUser\(NodeUser\) Constructor

Initializes a new instance of the [NodeUser](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeUser 'DiGi\.Node\.Classes\.NodeUser') class as a copy of another instance\.

```csharp
public NodeUser(DiGi.Node.Classes.NodeUser? nodeUser);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeUser.NodeUser(DiGi.Node.Classes.NodeUser).nodeUser'></a>

`nodeUser` [NodeUser](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeUser 'DiGi\.Node\.Classes\.NodeUser')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeUser.NodeUser(int,string)'></a>

## NodeUser\(int, string\) Constructor

Initializes a new instance of the [NodeUser](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeUser 'DiGi\.Node\.Classes\.NodeUser') class\.

```csharp
public NodeUser(int userId, string? email);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeUser.NodeUser(int,string).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The users\.id of the account\.

<a name='DiGi.Node.Classes.NodeUser.NodeUser(int,string).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the account, for display and mail only\.

<a name='DiGi.Node.Classes.NodeUser.NodeUser(System.Text.Json.Nodes.JsonObject)'></a>

## NodeUser\(JsonObject\) Constructor

Initializes a new instance of the [NodeUser](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeUser 'DiGi\.Node\.Classes\.NodeUser') class from its JSON representation\.

```csharp
public NodeUser(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeUser.NodeUser(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeUser.Email'></a>

## NodeUser\.Email Property

Gets the email of the account, a copy for display and mail only\.

```csharp
public string? Email { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeUser.UserId'></a>

## NodeUser\.UserId Property

Gets the users\.id of the account\.

```csharp
public int UserId { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Classes.NodeUserResult'></a>

## NodeUserResult Class

The answer of a read of one account that was made: the account, or none when there is no such account\. A read that could not be made has no result at all\.

```csharp
public class NodeUserResult : DiGi.Core.Classes.SerializableResult, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableresult 'DiGi\.Core\.Classes\.SerializableResult') → NodeUserResult

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeUserResult.NodeUserResult(DiGi.Node.Classes.NodeUser)'></a>

## NodeUserResult\(NodeUser\) Constructor

Initializes a new instance of the [NodeUserResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeUserResult 'DiGi\.Node\.Classes\.NodeUserResult') class\.

```csharp
public NodeUserResult(DiGi.Node.Classes.NodeUser? nodeUser);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeUserResult.NodeUserResult(DiGi.Node.Classes.NodeUser).nodeUser'></a>

`nodeUser` [NodeUser](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeUser 'DiGi\.Node\.Classes\.NodeUser')

The account that was found, or null when there is no such account\.

<a name='DiGi.Node.Classes.NodeUserResult.NodeUserResult(DiGi.Node.Classes.NodeUserResult)'></a>

## NodeUserResult\(NodeUserResult\) Constructor

Initializes a new instance of the [NodeUserResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeUserResult 'DiGi\.Node\.Classes\.NodeUserResult') class as a copy of another instance\.

```csharp
public NodeUserResult(DiGi.Node.Classes.NodeUserResult? nodeUserResult);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeUserResult.NodeUserResult(DiGi.Node.Classes.NodeUserResult).nodeUserResult'></a>

`nodeUserResult` [NodeUserResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeUserResult 'DiGi\.Node\.Classes\.NodeUserResult')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeUserResult.NodeUserResult(System.Text.Json.Nodes.JsonObject)'></a>

## NodeUserResult\(JsonObject\) Constructor

Initializes a new instance of the [NodeUserResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeUserResult 'DiGi\.Node\.Classes\.NodeUserResult') class from its JSON representation\.

```csharp
public NodeUserResult(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeUserResult.NodeUserResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeUserResult.NodeUser'></a>

## NodeUserResult\.NodeUser Property

Gets the account, or null when there is no such account\.

```csharp
public DiGi.Node.Classes.NodeUser? NodeUser { get; }
```

#### Property Value
[NodeUser](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeUser 'DiGi\.Node\.Classes\.NodeUser')

<a name='DiGi.Node.Classes.NodeUserSettingRequest'></a>

## NodeUserSettingRequest Class

Sets a setting of the caller\.

```csharp
public class NodeUserSettingRequest : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeUserSettingRequest

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeUserSettingRequest.NodeUserSettingRequest(DiGi.Node.Classes.NodeUserSettingRequest)'></a>

## NodeUserSettingRequest\(NodeUserSettingRequest\) Constructor

Initializes a new instance of the [NodeUserSettingRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeUserSettingRequest 'DiGi\.Node\.Classes\.NodeUserSettingRequest') class as a copy of another instance\.

```csharp
public NodeUserSettingRequest(DiGi.Node.Classes.NodeUserSettingRequest? nodeUserSettingRequest);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeUserSettingRequest.NodeUserSettingRequest(DiGi.Node.Classes.NodeUserSettingRequest).nodeUserSettingRequest'></a>

`nodeUserSettingRequest` [NodeUserSettingRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeUserSettingRequest 'DiGi\.Node\.Classes\.NodeUserSettingRequest')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeUserSettingRequest.NodeUserSettingRequest(string,System.Nullable_long_)'></a>

## NodeUserSettingRequest\(string, Nullable\<long\>\) Constructor

Initializes a new instance of the [NodeUserSettingRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeUserSettingRequest 'DiGi\.Node\.Classes\.NodeUserSettingRequest') class\.

```csharp
public NodeUserSettingRequest(string? key, System.Nullable<long> value);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeUserSettingRequest.NodeUserSettingRequest(string,System.Nullable_long_).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The key of the setting\.

<a name='DiGi.Node.Classes.NodeUserSettingRequest.NodeUserSettingRequest(string,System.Nullable_long_).value'></a>

`value` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The value of the setting, or null to reset it\.

<a name='DiGi.Node.Classes.NodeUserSettingRequest.NodeUserSettingRequest(System.Text.Json.Nodes.JsonObject)'></a>

## NodeUserSettingRequest\(JsonObject\) Constructor

Initializes a new instance of the [NodeUserSettingRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeUserSettingRequest 'DiGi\.Node\.Classes\.NodeUserSettingRequest') class from its JSON representation\.

```csharp
public NodeUserSettingRequest(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeUserSettingRequest.NodeUserSettingRequest(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeUserSettingRequest.Key'></a>

## NodeUserSettingRequest\.Key Property

Gets the key of the setting\.

```csharp
public string? Key { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeUserSettingRequest.Value'></a>

## NodeUserSettingRequest\.Value Property

Gets the value of the setting, or null to reset it\.

```csharp
public System.Nullable<long> Value { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeWorkflow'></a>

## NodeWorkflow Class

The definition of a workflow: a graph of steps without circles \(18 §5\.1\)\. It holds no values of a run; those come with the request that starts it\.

```csharp
public class NodeWorkflow : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeWorkflow

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeWorkflow.NodeWorkflow(DiGi.Node.Classes.NodeWorkflow)'></a>

## NodeWorkflow\(NodeWorkflow\) Constructor

Initializes a new instance of the [NodeWorkflow](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflow 'DiGi\.Node\.Classes\.NodeWorkflow') class as a copy of another instance\.

```csharp
public NodeWorkflow(DiGi.Node.Classes.NodeWorkflow? nodeWorkflow);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeWorkflow.NodeWorkflow(DiGi.Node.Classes.NodeWorkflow).nodeWorkflow'></a>

`nodeWorkflow` [NodeWorkflow](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflow 'DiGi\.Node\.Classes\.NodeWorkflow')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeWorkflow.NodeWorkflow(string,string,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeWorkflowStep_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeWorkflowFailurePolicy_)'></a>

## NodeWorkflow\(string, string, string, IEnumerable\<NodeWorkflowStep\>, IEnumerable\<NodeWorkflowFailurePolicy\>\) Constructor

Initializes a new instance of the [NodeWorkflow](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflow 'DiGi\.Node\.Classes\.NodeWorkflow') class\.

```csharp
public NodeWorkflow(string? name, string? version, string? parametersJson, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.NodeWorkflowStep>? nodeWorkflowSteps, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.NodeWorkflowFailurePolicy>? nodeWorkflowFailurePolicies);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeWorkflow.NodeWorkflow(string,string,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeWorkflowStep_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeWorkflowFailurePolicy_).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the workflow\.

<a name='DiGi.Node.Classes.NodeWorkflow.NodeWorkflow(string,string,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeWorkflowStep_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeWorkflowFailurePolicy_).version'></a>

`version` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version of the workflow\.

<a name='DiGi.Node.Classes.NodeWorkflow.NodeWorkflow(string,string,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeWorkflowStep_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeWorkflowFailurePolicy_).parametersJson'></a>

`parametersJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The JSON Schema of the parameters as text\. It is text because a JSON object member is lost in a round trip\.

<a name='DiGi.Node.Classes.NodeWorkflow.NodeWorkflow(string,string,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeWorkflowStep_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeWorkflowFailurePolicy_).nodeWorkflowSteps'></a>

`nodeWorkflowSteps` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[NodeWorkflowStep](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowStep 'DiGi\.Node\.Classes\.NodeWorkflowStep')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The steps\.

<a name='DiGi.Node.Classes.NodeWorkflow.NodeWorkflow(string,string,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeWorkflowStep_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeWorkflowFailurePolicy_).nodeWorkflowFailurePolicies'></a>

`nodeWorkflowFailurePolicies` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[NodeWorkflowFailurePolicy](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowFailurePolicy 'DiGi\.Node\.Classes\.NodeWorkflowFailurePolicy')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

How many elements of a mapped step may fail\. A step without an entry allows none\.

<a name='DiGi.Node.Classes.NodeWorkflow.NodeWorkflow(System.Text.Json.Nodes.JsonObject)'></a>

## NodeWorkflow\(JsonObject\) Constructor

Initializes a new instance of the [NodeWorkflow](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflow 'DiGi\.Node\.Classes\.NodeWorkflow') class from its JSON representation\.

```csharp
public NodeWorkflow(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeWorkflow.NodeWorkflow(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeWorkflow.FailurePolicies'></a>

## NodeWorkflow\.FailurePolicies Property

Gets how many elements of a mapped step may fail\. A step without an entry allows none\.

```csharp
public System.Collections.Generic.List<DiGi.Node.Classes.NodeWorkflowFailurePolicy>? FailurePolicies { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeWorkflowFailurePolicy](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowFailurePolicy 'DiGi\.Node\.Classes\.NodeWorkflowFailurePolicy')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.Classes.NodeWorkflow.Name'></a>

## NodeWorkflow\.Name Property

Gets the name of the workflow\.

```csharp
public string? Name { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeWorkflow.ParametersJson'></a>

## NodeWorkflow\.ParametersJson Property

Gets the JSON Schema of the parameters as text\. It is text because a JSON object member is lost in a round trip\.

```csharp
public string? ParametersJson { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeWorkflow.Steps'></a>

## NodeWorkflow\.Steps Property

Gets the steps\.

```csharp
public System.Collections.Generic.List<DiGi.Node.Classes.NodeWorkflowStep>? Steps { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeWorkflowStep](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowStep 'DiGi\.Node\.Classes\.NodeWorkflowStep')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.Classes.NodeWorkflow.Version'></a>

## NodeWorkflow\.Version Property

Gets the version of the workflow\.

```csharp
public string? Version { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeWorkflowBinding'></a>

## NodeWorkflowBinding Class

A binding of a workflow, taken apart \(18 §5\.1\)\.

```csharp
public class NodeWorkflowBinding : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeWorkflowBinding

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeWorkflowBinding.NodeWorkflowBinding(DiGi.Node.Classes.NodeWorkflowBinding)'></a>

## NodeWorkflowBinding\(NodeWorkflowBinding\) Constructor

Initializes a new instance of the [NodeWorkflowBinding](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowBinding 'DiGi\.Node\.Classes\.NodeWorkflowBinding') class as a copy of another instance\.

```csharp
public NodeWorkflowBinding(DiGi.Node.Classes.NodeWorkflowBinding? nodeWorkflowBinding);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeWorkflowBinding.NodeWorkflowBinding(DiGi.Node.Classes.NodeWorkflowBinding).nodeWorkflowBinding'></a>

`nodeWorkflowBinding` [NodeWorkflowBinding](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowBinding 'DiGi\.Node\.Classes\.NodeWorkflowBinding')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeWorkflowBinding.NodeWorkflowBinding(DiGi.Node.Enums.NodeWorkflowBindingKind,string,string)'></a>

## NodeWorkflowBinding\(NodeWorkflowBindingKind, string, string\) Constructor

Initializes a new instance of the [NodeWorkflowBinding](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowBinding 'DiGi\.Node\.Classes\.NodeWorkflowBinding') class\.

```csharp
public NodeWorkflowBinding(DiGi.Node.Enums.NodeWorkflowBindingKind nodeWorkflowBindingKind, string? stepId, string? name);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeWorkflowBinding.NodeWorkflowBinding(DiGi.Node.Enums.NodeWorkflowBindingKind,string,string).nodeWorkflowBindingKind'></a>

`nodeWorkflowBindingKind` [NodeWorkflowBindingKind](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeWorkflowBindingKind 'DiGi\.Node\.Enums\.NodeWorkflowBindingKind')

What the binding points to\.

<a name='DiGi.Node.Classes.NodeWorkflowBinding.NodeWorkflowBinding(DiGi.Node.Enums.NodeWorkflowBindingKind,string,string).stepId'></a>

`stepId` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The id of the step whose output is bound, or null\.

<a name='DiGi.Node.Classes.NodeWorkflowBinding.NodeWorkflowBinding(DiGi.Node.Enums.NodeWorkflowBindingKind,string,string).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the parameter or of the output, or null for the element of a map\.

<a name='DiGi.Node.Classes.NodeWorkflowBinding.NodeWorkflowBinding(System.Text.Json.Nodes.JsonObject)'></a>

## NodeWorkflowBinding\(JsonObject\) Constructor

Initializes a new instance of the [NodeWorkflowBinding](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowBinding 'DiGi\.Node\.Classes\.NodeWorkflowBinding') class from its JSON representation\.

```csharp
public NodeWorkflowBinding(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeWorkflowBinding.NodeWorkflowBinding(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeWorkflowBinding.Kind'></a>

## NodeWorkflowBinding\.Kind Property

Gets what the binding points to\.

```csharp
public DiGi.Node.Enums.NodeWorkflowBindingKind Kind { get; }
```

#### Property Value
[NodeWorkflowBindingKind](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeWorkflowBindingKind 'DiGi\.Node\.Enums\.NodeWorkflowBindingKind')

<a name='DiGi.Node.Classes.NodeWorkflowBinding.Name'></a>

## NodeWorkflowBinding\.Name Property

Gets the name of the parameter or of the output, or null for the element of a map\.

```csharp
public string? Name { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeWorkflowBinding.StepId'></a>

## NodeWorkflowBinding\.StepId Property

Gets the id of the step whose output is bound, or null\.

```csharp
public string? StepId { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeWorkflowFailurePolicy'></a>

## NodeWorkflowFailurePolicy Class

How many elements of a mapped step may fail before the workflow fails \(D101\)\. One of the two limits is set, not both\.

```csharp
public class NodeWorkflowFailurePolicy : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeWorkflowFailurePolicy

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeWorkflowFailurePolicy.NodeWorkflowFailurePolicy(DiGi.Node.Classes.NodeWorkflowFailurePolicy)'></a>

## NodeWorkflowFailurePolicy\(NodeWorkflowFailurePolicy\) Constructor

Initializes a new instance of the [NodeWorkflowFailurePolicy](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowFailurePolicy 'DiGi\.Node\.Classes\.NodeWorkflowFailurePolicy') class as a copy of another instance\.

```csharp
public NodeWorkflowFailurePolicy(DiGi.Node.Classes.NodeWorkflowFailurePolicy? nodeWorkflowFailurePolicy);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeWorkflowFailurePolicy.NodeWorkflowFailurePolicy(DiGi.Node.Classes.NodeWorkflowFailurePolicy).nodeWorkflowFailurePolicy'></a>

`nodeWorkflowFailurePolicy` [NodeWorkflowFailurePolicy](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowFailurePolicy 'DiGi\.Node\.Classes\.NodeWorkflowFailurePolicy')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeWorkflowFailurePolicy.NodeWorkflowFailurePolicy(string,System.Nullable_int_,System.Nullable_int_)'></a>

## NodeWorkflowFailurePolicy\(string, Nullable\<int\>, Nullable\<int\>\) Constructor

Initializes a new instance of the [NodeWorkflowFailurePolicy](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowFailurePolicy 'DiGi\.Node\.Classes\.NodeWorkflowFailurePolicy') class\.

```csharp
public NodeWorkflowFailurePolicy(string? stepId, System.Nullable<int> maxFailed, System.Nullable<int> maxFailedPercent);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeWorkflowFailurePolicy.NodeWorkflowFailurePolicy(string,System.Nullable_int_,System.Nullable_int_).stepId'></a>

`stepId` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The id of the mapped step\.

<a name='DiGi.Node.Classes.NodeWorkflowFailurePolicy.NodeWorkflowFailurePolicy(string,System.Nullable_int_,System.Nullable_int_).maxFailed'></a>

`maxFailed` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The number of elements that may fail, or null\.

<a name='DiGi.Node.Classes.NodeWorkflowFailurePolicy.NodeWorkflowFailurePolicy(string,System.Nullable_int_,System.Nullable_int_).maxFailedPercent'></a>

`maxFailedPercent` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The share of the elements that may fail in percent, rounded down but at least one element, or null\.

<a name='DiGi.Node.Classes.NodeWorkflowFailurePolicy.NodeWorkflowFailurePolicy(System.Text.Json.Nodes.JsonObject)'></a>

## NodeWorkflowFailurePolicy\(JsonObject\) Constructor

Initializes a new instance of the [NodeWorkflowFailurePolicy](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowFailurePolicy 'DiGi\.Node\.Classes\.NodeWorkflowFailurePolicy') class from its JSON representation\.

```csharp
public NodeWorkflowFailurePolicy(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeWorkflowFailurePolicy.NodeWorkflowFailurePolicy(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeWorkflowFailurePolicy.MaxFailed'></a>

## NodeWorkflowFailurePolicy\.MaxFailed Property

Gets the number of elements that may fail, or null\.

```csharp
public System.Nullable<int> MaxFailed { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeWorkflowFailurePolicy.MaxFailedPercent'></a>

## NodeWorkflowFailurePolicy\.MaxFailedPercent Property

Gets the share of the elements that may fail in percent, rounded down but at least one element, or null\.

```csharp
public System.Nullable<int> MaxFailedPercent { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeWorkflowFailurePolicy.StepId'></a>

## NodeWorkflowFailurePolicy\.StepId Property

Gets the id of the mapped step\.

```csharp
public string? StepId { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeWorkflowInput'></a>

## NodeWorkflowInput Class

Where one input of a step comes from\.

```csharp
public class NodeWorkflowInput : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeWorkflowInput

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeWorkflowInput.NodeWorkflowInput(DiGi.Node.Classes.NodeWorkflowInput)'></a>

## NodeWorkflowInput\(NodeWorkflowInput\) Constructor

Initializes a new instance of the [NodeWorkflowInput](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowInput 'DiGi\.Node\.Classes\.NodeWorkflowInput') class as a copy of another instance\.

```csharp
public NodeWorkflowInput(DiGi.Node.Classes.NodeWorkflowInput? nodeWorkflowInput);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeWorkflowInput.NodeWorkflowInput(DiGi.Node.Classes.NodeWorkflowInput).nodeWorkflowInput'></a>

`nodeWorkflowInput` [NodeWorkflowInput](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowInput 'DiGi\.Node\.Classes\.NodeWorkflowInput')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeWorkflowInput.NodeWorkflowInput(string,string)'></a>

## NodeWorkflowInput\(string, string\) Constructor

Initializes a new instance of the [NodeWorkflowInput](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowInput 'DiGi\.Node\.Classes\.NodeWorkflowInput') class\.

```csharp
public NodeWorkflowInput(string? name, string? binding);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeWorkflowInput.NodeWorkflowInput(string,string).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the input in the manifest of the package\.

<a name='DiGi.Node.Classes.NodeWorkflowInput.NodeWorkflowInput(string,string).binding'></a>

`binding` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The binding: $params\.name, $item, step\.output or step\.output\[\*\]\.

<a name='DiGi.Node.Classes.NodeWorkflowInput.NodeWorkflowInput(System.Text.Json.Nodes.JsonObject)'></a>

## NodeWorkflowInput\(JsonObject\) Constructor

Initializes a new instance of the [NodeWorkflowInput](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowInput 'DiGi\.Node\.Classes\.NodeWorkflowInput') class from its JSON representation\.

```csharp
public NodeWorkflowInput(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeWorkflowInput.NodeWorkflowInput(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeWorkflowInput.Binding'></a>

## NodeWorkflowInput\.Binding Property

Gets the binding: $params\.name, $item, step\.output or step\.output\[\*\]\.

```csharp
public string? Binding { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeWorkflowInput.Name'></a>

## NodeWorkflowInput\.Name Property

Gets the name of the input in the manifest of the package\.

```csharp
public string? Name { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeWorkflowMap'></a>

## NodeWorkflowMap Class

How a step is spread over the elements of a collection \(18 §5\.2\)\.

```csharp
public class NodeWorkflowMap : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeWorkflowMap

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeWorkflowMap.NodeWorkflowMap(DiGi.Node.Classes.NodeWorkflowMap)'></a>

## NodeWorkflowMap\(NodeWorkflowMap\) Constructor

Initializes a new instance of the [NodeWorkflowMap](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowMap 'DiGi\.Node\.Classes\.NodeWorkflowMap') class as a copy of another instance\.

```csharp
public NodeWorkflowMap(DiGi.Node.Classes.NodeWorkflowMap? nodeWorkflowMap);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeWorkflowMap.NodeWorkflowMap(DiGi.Node.Classes.NodeWorkflowMap).nodeWorkflowMap'></a>

`nodeWorkflowMap` [NodeWorkflowMap](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowMap 'DiGi\.Node\.Classes\.NodeWorkflowMap')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeWorkflowMap.NodeWorkflowMap(string,System.Nullable_int_)'></a>

## NodeWorkflowMap\(string, Nullable\<int\>\) Constructor

Initializes a new instance of the [NodeWorkflowMap](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowMap 'DiGi\.Node\.Classes\.NodeWorkflowMap') class\.

```csharp
public NodeWorkflowMap(string? over, System.Nullable<int> batchSize);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeWorkflowMap.NodeWorkflowMap(string,System.Nullable_int_).over'></a>

`over` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The binding that names the collection\.

<a name='DiGi.Node.Classes.NodeWorkflowMap.NodeWorkflowMap(string,System.Nullable_int_).batchSize'></a>

`batchSize` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The number of elements one job takes\. Null means one\.

<a name='DiGi.Node.Classes.NodeWorkflowMap.NodeWorkflowMap(System.Text.Json.Nodes.JsonObject)'></a>

## NodeWorkflowMap\(JsonObject\) Constructor

Initializes a new instance of the [NodeWorkflowMap](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowMap 'DiGi\.Node\.Classes\.NodeWorkflowMap') class from its JSON representation\.

```csharp
public NodeWorkflowMap(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeWorkflowMap.NodeWorkflowMap(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeWorkflowMap.BatchSize'></a>

## NodeWorkflowMap\.BatchSize Property

Gets the number of elements one job takes\. Null means one\.

```csharp
public System.Nullable<int> BatchSize { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.NodeWorkflowMap.Over'></a>

## NodeWorkflowMap\.Over Property

Gets the binding that names the collection\.

```csharp
public string? Over { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeWorkflowStep'></a>

## NodeWorkflowStep Class

One step of a workflow\.

```csharp
public class NodeWorkflowStep : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeWorkflowStep

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.NodeWorkflowStep.NodeWorkflowStep(DiGi.Node.Classes.NodeWorkflowStep)'></a>

## NodeWorkflowStep\(NodeWorkflowStep\) Constructor

Initializes a new instance of the [NodeWorkflowStep](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowStep 'DiGi\.Node\.Classes\.NodeWorkflowStep') class as a copy of another instance\.

```csharp
public NodeWorkflowStep(DiGi.Node.Classes.NodeWorkflowStep? nodeWorkflowStep);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeWorkflowStep.NodeWorkflowStep(DiGi.Node.Classes.NodeWorkflowStep).nodeWorkflowStep'></a>

`nodeWorkflowStep` [NodeWorkflowStep](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowStep 'DiGi\.Node\.Classes\.NodeWorkflowStep')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.NodeWorkflowStep.NodeWorkflowStep(string,string,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeWorkflowInput_,string,DiGi.Node.Classes.NodeWorkflowMap,bool)'></a>

## NodeWorkflowStep\(string, string, string, IEnumerable\<NodeWorkflowInput\>, string, NodeWorkflowMap, bool\) Constructor

Initializes a new instance of the [NodeWorkflowStep](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowStep 'DiGi\.Node\.Classes\.NodeWorkflowStep') class\.

```csharp
public NodeWorkflowStep(string? id, string? packageName, string? packageVersion, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.NodeWorkflowInput>? nodeWorkflowInputs, string? parametersJson, DiGi.Node.Classes.NodeWorkflowMap? nodeWorkflowMap, bool allowEmpty);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeWorkflowStep.NodeWorkflowStep(string,string,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeWorkflowInput_,string,DiGi.Node.Classes.NodeWorkflowMap,bool).id'></a>

`id` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The id of the step, unique in the workflow\.

<a name='DiGi.Node.Classes.NodeWorkflowStep.NodeWorkflowStep(string,string,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeWorkflowInput_,string,DiGi.Node.Classes.NodeWorkflowMap,bool).packageName'></a>

`packageName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the package, or of a server step\.

<a name='DiGi.Node.Classes.NodeWorkflowStep.NodeWorkflowStep(string,string,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeWorkflowInput_,string,DiGi.Node.Classes.NodeWorkflowMap,bool).packageVersion'></a>

`packageVersion` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version of the package\.

<a name='DiGi.Node.Classes.NodeWorkflowStep.NodeWorkflowStep(string,string,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeWorkflowInput_,string,DiGi.Node.Classes.NodeWorkflowMap,bool).nodeWorkflowInputs'></a>

`nodeWorkflowInputs` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[NodeWorkflowInput](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowInput 'DiGi\.Node\.Classes\.NodeWorkflowInput')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

Where each input comes from\.

<a name='DiGi.Node.Classes.NodeWorkflowStep.NodeWorkflowStep(string,string,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeWorkflowInput_,string,DiGi.Node.Classes.NodeWorkflowMap,bool).parametersJson'></a>

`parametersJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The parameters of the step as a JSON object in text form\. A string of the form $params\.name takes the value of that parameter of the workflow\.

<a name='DiGi.Node.Classes.NodeWorkflowStep.NodeWorkflowStep(string,string,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeWorkflowInput_,string,DiGi.Node.Classes.NodeWorkflowMap,bool).nodeWorkflowMap'></a>

`nodeWorkflowMap` [NodeWorkflowMap](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowMap 'DiGi\.Node\.Classes\.NodeWorkflowMap')

The collection the step runs over, or null for a step that runs once\.

<a name='DiGi.Node.Classes.NodeWorkflowStep.NodeWorkflowStep(string,string,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeWorkflowInput_,string,DiGi.Node.Classes.NodeWorkflowMap,bool).allowEmpty'></a>

`allowEmpty` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The answer whether the step may run over an empty collection\. Otherwise an empty one fails the workflow\.

<a name='DiGi.Node.Classes.NodeWorkflowStep.NodeWorkflowStep(System.Text.Json.Nodes.JsonObject)'></a>

## NodeWorkflowStep\(JsonObject\) Constructor

Initializes a new instance of the [NodeWorkflowStep](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowStep 'DiGi\.Node\.Classes\.NodeWorkflowStep') class from its JSON representation\.

```csharp
public NodeWorkflowStep(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeWorkflowStep.NodeWorkflowStep(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.NodeWorkflowStep.AllowEmpty'></a>

## NodeWorkflowStep\.AllowEmpty Property

Gets the answer whether the step may run over an empty collection\. Otherwise an empty one fails the workflow\.

```csharp
public bool AllowEmpty { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.Classes.NodeWorkflowStep.Id'></a>

## NodeWorkflowStep\.Id Property

Gets the id of the step, unique in the workflow\.

```csharp
public string? Id { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeWorkflowStep.Inputs'></a>

## NodeWorkflowStep\.Inputs Property

Gets where each input comes from\.

```csharp
public System.Collections.Generic.List<DiGi.Node.Classes.NodeWorkflowInput>? Inputs { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeWorkflowInput](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowInput 'DiGi\.Node\.Classes\.NodeWorkflowInput')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.Classes.NodeWorkflowStep.Map'></a>

## NodeWorkflowStep\.Map Property

Gets the collection the step runs over, or null for a step that runs once\.

```csharp
public DiGi.Node.Classes.NodeWorkflowMap? Map { get; }
```

#### Property Value
[NodeWorkflowMap](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowMap 'DiGi\.Node\.Classes\.NodeWorkflowMap')

<a name='DiGi.Node.Classes.NodeWorkflowStep.PackageName'></a>

## NodeWorkflowStep\.PackageName Property

Gets the name of the package, or of a server step\.

```csharp
public string? PackageName { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeWorkflowStep.PackageVersion'></a>

## NodeWorkflowStep\.PackageVersion Property

Gets the version of the package\.

```csharp
public string? PackageVersion { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.NodeWorkflowStep.ParametersJson'></a>

## NodeWorkflowStep\.ParametersJson Property

Gets the parameters of the step as a JSON object in text form\. A string of the form $params\.name takes the value of that parameter of the workflow\.

```csharp
public string? ParametersJson { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.PackageEntryPoint'></a>

## PackageEntryPoint Class

Where the worker starts a package\.

```csharp
public class PackageEntryPoint : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → PackageEntryPoint

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.PackageEntryPoint.PackageEntryPoint(DiGi.Node.Classes.PackageEntryPoint)'></a>

## PackageEntryPoint\(PackageEntryPoint\) Constructor

Initializes a new instance of the [PackageEntryPoint](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageEntryPoint 'DiGi\.Node\.Classes\.PackageEntryPoint') class as a copy of another instance\.

```csharp
public PackageEntryPoint(DiGi.Node.Classes.PackageEntryPoint? packageEntryPoint);
```
#### Parameters

<a name='DiGi.Node.Classes.PackageEntryPoint.PackageEntryPoint(DiGi.Node.Classes.PackageEntryPoint).packageEntryPoint'></a>

`packageEntryPoint` [PackageEntryPoint](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageEntryPoint 'DiGi\.Node\.Classes\.PackageEntryPoint')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.PackageEntryPoint.PackageEntryPoint(string,string)'></a>

## PackageEntryPoint\(string, string\) Constructor

Initializes a new instance of the [PackageEntryPoint](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageEntryPoint 'DiGi\.Node\.Classes\.PackageEntryPoint') class\.

```csharp
public PackageEntryPoint(string? assembly, string? type);
```
#### Parameters

<a name='DiGi.Node.Classes.PackageEntryPoint.PackageEntryPoint(string,string).assembly'></a>

`assembly` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file name of the assembly in the lib folder of the package\.

<a name='DiGi.Node.Classes.PackageEntryPoint.PackageEntryPoint(string,string).type'></a>

`type` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The full name of the type\.

<a name='DiGi.Node.Classes.PackageEntryPoint.PackageEntryPoint(System.Text.Json.Nodes.JsonObject)'></a>

## PackageEntryPoint\(JsonObject\) Constructor

Initializes a new instance of the [PackageEntryPoint](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageEntryPoint 'DiGi\.Node\.Classes\.PackageEntryPoint') class from its JSON representation\.

```csharp
public PackageEntryPoint(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.PackageEntryPoint.PackageEntryPoint(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.PackageEntryPoint.Assembly'></a>

## PackageEntryPoint\.Assembly Property

Gets the file name of the assembly in the lib folder of the package\.

```csharp
public string? Assembly { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.PackageEntryPoint.Type'></a>

## PackageEntryPoint\.Type Property

Gets the full name of the type\.

```csharp
public string? Type { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.PackageExecution'></a>

## PackageExecution Class

How often a package may run\. The server caps the attempts by trust level\.

```csharp
public class PackageExecution : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → PackageExecution

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.PackageExecution.PackageExecution(bool,bool,int,bool)'></a>

## PackageExecution\(bool, bool, int, bool\) Constructor

Initializes a new instance of the [PackageExecution](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageExecution 'DiGi\.Node\.Classes\.PackageExecution') class\.

```csharp
public PackageExecution(bool idempotent, bool deterministic, int maxAttempts, bool checkpoints);
```
#### Parameters

<a name='DiGi.Node.Classes.PackageExecution.PackageExecution(bool,bool,int,bool).idempotent'></a>

`idempotent` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The promise that running the job twice gives the same stored state\.

<a name='DiGi.Node.Classes.PackageExecution.PackageExecution(bool,bool,int,bool).deterministic'></a>

`deterministic` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The promise that the same input gives the same output\.

<a name='DiGi.Node.Classes.PackageExecution.PackageExecution(bool,bool,int,bool).maxAttempts'></a>

`maxAttempts` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of claims the package asks for\.

<a name='DiGi.Node.Classes.PackageExecution.PackageExecution(bool,bool,int,bool).checkpoints'></a>

`checkpoints` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The answer whether the package saves checkpoints\.

<a name='DiGi.Node.Classes.PackageExecution.PackageExecution(DiGi.Node.Classes.PackageExecution)'></a>

## PackageExecution\(PackageExecution\) Constructor

Initializes a new instance of the [PackageExecution](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageExecution 'DiGi\.Node\.Classes\.PackageExecution') class as a copy of another instance\.

```csharp
public PackageExecution(DiGi.Node.Classes.PackageExecution? packageExecution);
```
#### Parameters

<a name='DiGi.Node.Classes.PackageExecution.PackageExecution(DiGi.Node.Classes.PackageExecution).packageExecution'></a>

`packageExecution` [PackageExecution](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageExecution 'DiGi\.Node\.Classes\.PackageExecution')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.PackageExecution.PackageExecution(System.Text.Json.Nodes.JsonObject)'></a>

## PackageExecution\(JsonObject\) Constructor

Initializes a new instance of the [PackageExecution](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageExecution 'DiGi\.Node\.Classes\.PackageExecution') class from its JSON representation\.

```csharp
public PackageExecution(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.PackageExecution.PackageExecution(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.PackageExecution.Checkpoints'></a>

## PackageExecution\.Checkpoints Property

Gets the answer whether the package saves checkpoints\.

```csharp
public bool Checkpoints { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.Classes.PackageExecution.Deterministic'></a>

## PackageExecution\.Deterministic Property

Gets the promise that the same input gives the same output\.

```csharp
public bool Deterministic { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.Classes.PackageExecution.Idempotent'></a>

## PackageExecution\.Idempotent Property

Gets the promise that running the job twice gives the same stored state\.

```csharp
public bool Idempotent { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.Classes.PackageExecution.MaxAttempts'></a>

## PackageExecution\.MaxAttempts Property

Gets the number of claims the package asks for\.

```csharp
public int MaxAttempts { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Classes.PackageFile'></a>

## PackageFile Class

One file of a package\.

```csharp
public class PackageFile : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → PackageFile

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.PackageFile.PackageFile(DiGi.Node.Classes.PackageFile)'></a>

## PackageFile\(PackageFile\) Constructor

Initializes a new instance of the [PackageFile](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageFile 'DiGi\.Node\.Classes\.PackageFile') class as a copy of another instance\.

```csharp
public PackageFile(DiGi.Node.Classes.PackageFile? packageFile);
```
#### Parameters

<a name='DiGi.Node.Classes.PackageFile.PackageFile(DiGi.Node.Classes.PackageFile).packageFile'></a>

`packageFile` [PackageFile](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageFile 'DiGi\.Node\.Classes\.PackageFile')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.PackageFile.PackageFile(string,string,long)'></a>

## PackageFile\(string, string, long\) Constructor

Initializes a new instance of the [PackageFile](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageFile 'DiGi\.Node\.Classes\.PackageFile') class\.

```csharp
public PackageFile(string? path, string? sha256, long size);
```
#### Parameters

<a name='DiGi.Node.Classes.PackageFile.PackageFile(string,string,long).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The relative path inside the package, with forward slashes\.

<a name='DiGi.Node.Classes.PackageFile.PackageFile(string,string,long).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 of the file as 64 lowercase hexadecimal digits\.

<a name='DiGi.Node.Classes.PackageFile.PackageFile(string,string,long).size'></a>

`size` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The size of the file in bytes\.

<a name='DiGi.Node.Classes.PackageFile.PackageFile(System.Text.Json.Nodes.JsonObject)'></a>

## PackageFile\(JsonObject\) Constructor

Initializes a new instance of the [PackageFile](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageFile 'DiGi\.Node\.Classes\.PackageFile') class from its JSON representation\.

```csharp
public PackageFile(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.PackageFile.PackageFile(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.PackageFile.Path'></a>

## PackageFile\.Path Property

Gets the relative path inside the package, with forward slashes\.

```csharp
public string? Path { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.PackageFile.Sha256'></a>

## PackageFile\.Sha256 Property

Gets the SHA\-256 of the file as 64 lowercase hexadecimal digits\.

```csharp
public string? Sha256 { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.PackageFile.Size'></a>

## PackageFile\.Size Property

Gets the size of the file in bytes\.

```csharp
public long Size { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Node.Classes.PackageKey'></a>

## PackageKey Class

The public half of a signing key\.

```csharp
public class PackageKey : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → PackageKey

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.PackageKey.PackageKey(DiGi.Node.Classes.PackageKey)'></a>

## PackageKey\(PackageKey\) Constructor

Initializes a new instance of the [PackageKey](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageKey 'DiGi\.Node\.Classes\.PackageKey') class as a copy of another instance\.

```csharp
public PackageKey(DiGi.Node.Classes.PackageKey? packageKey);
```
#### Parameters

<a name='DiGi.Node.Classes.PackageKey.PackageKey(DiGi.Node.Classes.PackageKey).packageKey'></a>

`packageKey` [PackageKey](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageKey 'DiGi\.Node\.Classes\.PackageKey')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.PackageKey.PackageKey(string,string)'></a>

## PackageKey\(string, string\) Constructor

Initializes a new instance of the [PackageKey](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageKey 'DiGi\.Node\.Classes\.PackageKey') class\.

```csharp
public PackageKey(string? keyId, string? publicKey);
```
#### Parameters

<a name='DiGi.Node.Classes.PackageKey.PackageKey(string,string).keyId'></a>

`keyId` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The id of the key\.

<a name='DiGi.Node.Classes.PackageKey.PackageKey(string,string).publicKey'></a>

`publicKey` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The P\-256 public key \(SubjectPublicKeyInfo\) as Base64 text\.

<a name='DiGi.Node.Classes.PackageKey.PackageKey(System.Text.Json.Nodes.JsonObject)'></a>

## PackageKey\(JsonObject\) Constructor

Initializes a new instance of the [PackageKey](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageKey 'DiGi\.Node\.Classes\.PackageKey') class from its JSON representation\.

```csharp
public PackageKey(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.PackageKey.PackageKey(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.PackageKey.KeyId'></a>

## PackageKey\.KeyId Property

Gets the id of the key\.

```csharp
public string? KeyId { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.PackageKey.PublicKey'></a>

## PackageKey\.PublicKey Property

Gets the P\-256 public key \(SubjectPublicKeyInfo\) as Base64 text\.

```csharp
public string? PublicKey { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.PackageKeyList'></a>

## PackageKeyList Class

The server keys a tray trusts for user packages\. The list itself is signed with the release key; the tray checks that signature and the serial before it uses the list\.

```csharp
public class PackageKeyList : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → PackageKeyList

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.PackageKeyList.PackageKeyList(DiGi.Node.Classes.PackageKeyList)'></a>

## PackageKeyList\(PackageKeyList\) Constructor

Initializes a new instance of the [PackageKeyList](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageKeyList 'DiGi\.Node\.Classes\.PackageKeyList') class as a copy of another instance\.

```csharp
public PackageKeyList(DiGi.Node.Classes.PackageKeyList? packageKeyList);
```
#### Parameters

<a name='DiGi.Node.Classes.PackageKeyList.PackageKeyList(DiGi.Node.Classes.PackageKeyList).packageKeyList'></a>

`packageKeyList` [PackageKeyList](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageKeyList 'DiGi\.Node\.Classes\.PackageKeyList')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.PackageKeyList.PackageKeyList(int,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_)'></a>

## PackageKeyList\(int, Nullable\<DateTimeOffset\>, Nullable\<DateTimeOffset\>, IEnumerable\<PackageKey\>\) Constructor

Initializes a new instance of the [PackageKeyList](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageKeyList 'DiGi\.Node\.Classes\.PackageKeyList') class\.

```csharp
public PackageKeyList(int serial, System.Nullable<System.DateTimeOffset> issuedAt, System.Nullable<System.DateTimeOffset> validUntil, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.PackageKey>? packageKeys);
```
#### Parameters

<a name='DiGi.Node.Classes.PackageKeyList.PackageKeyList(int,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_).serial'></a>

`serial` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The serial number; a lower one never replaces a higher one\.

<a name='DiGi.Node.Classes.PackageKeyList.PackageKeyList(int,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_).issuedAt'></a>

`issuedAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The time the list was issued\.

<a name='DiGi.Node.Classes.PackageKeyList.PackageKeyList(int,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_).validUntil'></a>

`validUntil` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The end of the validity; null means not valid\.

<a name='DiGi.Node.Classes.PackageKeyList.PackageKeyList(int,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_).packageKeys'></a>

`packageKeys` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[PackageKey](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageKey 'DiGi\.Node\.Classes\.PackageKey')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The trusted server keys\.

<a name='DiGi.Node.Classes.PackageKeyList.PackageKeyList(System.Text.Json.Nodes.JsonObject)'></a>

## PackageKeyList\(JsonObject\) Constructor

Initializes a new instance of the [PackageKeyList](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageKeyList 'DiGi\.Node\.Classes\.PackageKeyList') class from its JSON representation\.

```csharp
public PackageKeyList(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.PackageKeyList.PackageKeyList(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.PackageKeyList.IssuedAt'></a>

## PackageKeyList\.IssuedAt Property

Gets the time the list was issued\.

```csharp
public System.Nullable<System.DateTimeOffset> IssuedAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.PackageKeyList.Serial'></a>

## PackageKeyList\.Serial Property

Gets the serial number; a lower one never replaces a higher one\.

```csharp
public int Serial { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Classes.PackageKeyList.ServerKeys'></a>

## PackageKeyList\.ServerKeys Property

Gets the trusted server keys\.

```csharp
public System.Collections.Generic.List<DiGi.Node.Classes.PackageKey>? ServerKeys { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[PackageKey](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageKey 'DiGi\.Node\.Classes\.PackageKey')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.Classes.PackageKeyList.ValidUntil'></a>

## PackageKeyList\.ValidUntil Property

Gets the end of the validity; null means not valid\.

```csharp
public System.Nullable<System.DateTimeOffset> ValidUntil { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.PackageLimits'></a>

## PackageLimits Class

The limits of one job of a package\.

```csharp
public class PackageLimits : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → PackageLimits

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.PackageLimits.PackageLimits(DiGi.Node.Classes.PackageLimits)'></a>

## PackageLimits\(PackageLimits\) Constructor

Initializes a new instance of the [PackageLimits](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageLimits 'DiGi\.Node\.Classes\.PackageLimits') class as a copy of another instance\.

```csharp
public PackageLimits(DiGi.Node.Classes.PackageLimits? packageLimits);
```
#### Parameters

<a name='DiGi.Node.Classes.PackageLimits.PackageLimits(DiGi.Node.Classes.PackageLimits).packageLimits'></a>

`packageLimits` [PackageLimits](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageLimits 'DiGi\.Node\.Classes\.PackageLimits')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.PackageLimits.PackageLimits(System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_)'></a>

## PackageLimits\(Nullable\<int\>, Nullable\<int\>, Nullable\<int\>, Nullable\<int\>\) Constructor

Initializes a new instance of the [PackageLimits](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageLimits 'DiGi\.Node\.Classes\.PackageLimits') class\.

```csharp
public PackageLimits(System.Nullable<int> wallClockMinutes, System.Nullable<int> memoryMiB, System.Nullable<int> memoryMaxMiB, System.Nullable<int> outputMiB);
```
#### Parameters

<a name='DiGi.Node.Classes.PackageLimits.PackageLimits(System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_).wallClockMinutes'></a>

`wallClockMinutes` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The longest run time in minutes; required\.

<a name='DiGi.Node.Classes.PackageLimits.PackageLimits(System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_).memoryMiB'></a>

`memoryMiB` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The memory limit in MiB, also the reservation; required\.

<a name='DiGi.Node.Classes.PackageLimits.PackageLimits(System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_).memoryMaxMiB'></a>

`memoryMaxMiB` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The value in MiB one job may be raised to, or null when it may not be raised\.

<a name='DiGi.Node.Classes.PackageLimits.PackageLimits(System.Nullable_int_,System.Nullable_int_,System.Nullable_int_,System.Nullable_int_).outputMiB'></a>

`outputMiB` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The most all outputs may take together, compressed, in MiB; required for a step\.

<a name='DiGi.Node.Classes.PackageLimits.PackageLimits(System.Text.Json.Nodes.JsonObject)'></a>

## PackageLimits\(JsonObject\) Constructor

Initializes a new instance of the [PackageLimits](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageLimits 'DiGi\.Node\.Classes\.PackageLimits') class from its JSON representation\.

```csharp
public PackageLimits(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.PackageLimits.PackageLimits(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.PackageLimits.MemoryMaxMiB'></a>

## PackageLimits\.MemoryMaxMiB Property

Gets the value in MiB one job may be raised to, or null when it may not be raised\.

```csharp
public System.Nullable<int> MemoryMaxMiB { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.PackageLimits.MemoryMiB'></a>

## PackageLimits\.MemoryMiB Property

Gets the memory limit in MiB, also the reservation; required\.

```csharp
public System.Nullable<int> MemoryMiB { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.PackageLimits.OutputMiB'></a>

## PackageLimits\.OutputMiB Property

Gets the most all outputs may take together, compressed, in MiB; required for a step\.

```csharp
public System.Nullable<int> OutputMiB { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.PackageLimits.WallClockMinutes'></a>

## PackageLimits\.WallClockMinutes Property

Gets the longest run time in minutes; required\.

```csharp
public System.Nullable<int> WallClockMinutes { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.PackageManifest'></a>

## PackageManifest Class

The signed description of a package\. The file manifest\.json is its canonical form\.

The canonical form leaves out null values. A member added later must therefore be nullable, or the packages signed before it no longer verify.

```csharp
public class PackageManifest : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → PackageManifest

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(DiGi.Node.Classes.PackageManifest)'></a>

## PackageManifest\(PackageManifest\) Constructor

Initializes a new instance of the [PackageManifest](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageManifest 'DiGi\.Node\.Classes\.PackageManifest') class as a copy of another instance\.

```csharp
public PackageManifest(DiGi.Node.Classes.PackageManifest? packageManifest);
```
#### Parameters

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(DiGi.Node.Classes.PackageManifest).packageManifest'></a>

`packageManifest` [PackageManifest](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageManifest 'DiGi\.Node\.Classes\.PackageManifest')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Enums.PackageKind,int,string,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Classes.PackageEntryPoint,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Enums.NodeSandboxMode,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.PackageRequirements,DiGi.Node.Classes.PackageResources,DiGi.Node.Classes.PackageLimits,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_string_)'></a>

## PackageManifest\(string, string, PackageTrust, PackageKind, int, string, IEnumerable\<string\>, PackageEntryPoint, IEnumerable\<string\>, NodeSandboxMode, string, IEnumerable\<PackageFile\>, PackageExecution, PackageRequirements, PackageResources, PackageLimits, Nullable\<int\>, IEnumerable\<PackagePort\>, IEnumerable\<PackagePort\>, IEnumerable\<string\>\) Constructor

Initializes a new instance of the [PackageManifest](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageManifest 'DiGi\.Node\.Classes\.PackageManifest') class\.

```csharp
public PackageManifest(string? name, string? version, DiGi.Node.Enums.PackageTrust packageTrust, DiGi.Node.Enums.PackageKind packageKind, int runtimeApi, string? targetFramework, System.Collections.Generic.IEnumerable<string>? frameworks, DiGi.Node.Classes.PackageEntryPoint? packageEntryPoint, System.Collections.Generic.IEnumerable<string>? capabilities, DiGi.Node.Enums.NodeSandboxMode nodeSandboxMode, string? parametersJson, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.PackageFile>? packageFiles, DiGi.Node.Classes.PackageExecution? packageExecution, DiGi.Node.Classes.PackageRequirements? packageRequirements, DiGi.Node.Classes.PackageResources? packageResources, DiGi.Node.Classes.PackageLimits? packageLimits, System.Nullable<int> solverVersion=null, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.PackagePort>? packagePorts_Input=null, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.PackagePort>? packagePorts_Output=null, System.Collections.Generic.IEnumerable<string>? tools=null);
```
#### Parameters

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Enums.PackageKind,int,string,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Classes.PackageEntryPoint,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Enums.NodeSandboxMode,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.PackageRequirements,DiGi.Node.Classes.PackageResources,DiGi.Node.Classes.PackageLimits,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_string_).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the package\.

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Enums.PackageKind,int,string,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Classes.PackageEntryPoint,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Enums.NodeSandboxMode,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.PackageRequirements,DiGi.Node.Classes.PackageResources,DiGi.Node.Classes.PackageLimits,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_string_).version'></a>

`version` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version of the package\.

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Enums.PackageKind,int,string,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Classes.PackageEntryPoint,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Enums.NodeSandboxMode,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.PackageRequirements,DiGi.Node.Classes.PackageResources,DiGi.Node.Classes.PackageLimits,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_string_).packageTrust'></a>

`packageTrust` [PackageTrust](DiGi.Node.Enums.md#DiGi.Node.Enums.PackageTrust 'DiGi\.Node\.Enums\.PackageTrust')

The trust level, which decides the key that must have signed the package\.

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Enums.PackageKind,int,string,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Classes.PackageEntryPoint,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Enums.NodeSandboxMode,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.PackageRequirements,DiGi.Node.Classes.PackageResources,DiGi.Node.Classes.PackageLimits,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_string_).packageKind'></a>

`packageKind` [PackageKind](DiGi.Node.Enums.md#DiGi.Node.Enums.PackageKind 'DiGi\.Node\.Enums\.PackageKind')

The kind of the package\.

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Enums.PackageKind,int,string,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Classes.PackageEntryPoint,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Enums.NodeSandboxMode,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.PackageRequirements,DiGi.Node.Classes.PackageResources,DiGi.Node.Classes.PackageLimits,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_string_).runtimeApi'></a>

`runtimeApi` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The runtime API version the package needs\.

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Enums.PackageKind,int,string,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Classes.PackageEntryPoint,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Enums.NodeSandboxMode,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.PackageRequirements,DiGi.Node.Classes.PackageResources,DiGi.Node.Classes.PackageLimits,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_string_).targetFramework'></a>

`targetFramework` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The target framework\.

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Enums.PackageKind,int,string,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Classes.PackageEntryPoint,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Enums.NodeSandboxMode,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.PackageRequirements,DiGi.Node.Classes.PackageResources,DiGi.Node.Classes.PackageLimits,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_string_).frameworks'></a>

`frameworks` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The shared frameworks the package uses\.

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Enums.PackageKind,int,string,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Classes.PackageEntryPoint,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Enums.NodeSandboxMode,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.PackageRequirements,DiGi.Node.Classes.PackageResources,DiGi.Node.Classes.PackageLimits,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_string_).packageEntryPoint'></a>

`packageEntryPoint` [PackageEntryPoint](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageEntryPoint 'DiGi\.Node\.Classes\.PackageEntryPoint')

The entry point; required for a step and a task\.

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Enums.PackageKind,int,string,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Classes.PackageEntryPoint,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Enums.NodeSandboxMode,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.PackageRequirements,DiGi.Node.Classes.PackageResources,DiGi.Node.Classes.PackageLimits,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_string_).capabilities'></a>

`capabilities` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The capabilities the package asks for\.

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Enums.PackageKind,int,string,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Classes.PackageEntryPoint,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Enums.NodeSandboxMode,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.PackageRequirements,DiGi.Node.Classes.PackageResources,DiGi.Node.Classes.PackageLimits,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_string_).nodeSandboxMode'></a>

`nodeSandboxMode` [NodeSandboxMode](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeSandboxMode 'DiGi\.Node\.Enums\.NodeSandboxMode')

The sandbox the package runs in\.

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Enums.PackageKind,int,string,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Classes.PackageEntryPoint,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Enums.NodeSandboxMode,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.PackageRequirements,DiGi.Node.Classes.PackageResources,DiGi.Node.Classes.PackageLimits,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_string_).parametersJson'></a>

`parametersJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The JSON Schema of the parameters as text\. It is text because a JSON object member is lost in a round trip\.

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Enums.PackageKind,int,string,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Classes.PackageEntryPoint,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Enums.NodeSandboxMode,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.PackageRequirements,DiGi.Node.Classes.PackageResources,DiGi.Node.Classes.PackageLimits,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_string_).packageFiles'></a>

`packageFiles` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[PackageFile](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageFile 'DiGi\.Node\.Classes\.PackageFile')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The files of the package\.

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Enums.PackageKind,int,string,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Classes.PackageEntryPoint,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Enums.NodeSandboxMode,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.PackageRequirements,DiGi.Node.Classes.PackageResources,DiGi.Node.Classes.PackageLimits,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_string_).packageExecution'></a>

`packageExecution` [PackageExecution](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageExecution 'DiGi\.Node\.Classes\.PackageExecution')

The execution rules\.

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Enums.PackageKind,int,string,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Classes.PackageEntryPoint,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Enums.NodeSandboxMode,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.PackageRequirements,DiGi.Node.Classes.PackageResources,DiGi.Node.Classes.PackageLimits,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_string_).packageRequirements'></a>

`packageRequirements` [PackageRequirements](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageRequirements 'DiGi\.Node\.Classes\.PackageRequirements')

The machine requirements\.

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Enums.PackageKind,int,string,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Classes.PackageEntryPoint,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Enums.NodeSandboxMode,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.PackageRequirements,DiGi.Node.Classes.PackageResources,DiGi.Node.Classes.PackageLimits,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_string_).packageResources'></a>

`packageResources` [PackageResources](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageResources 'DiGi\.Node\.Classes\.PackageResources')

The reserved resources\.

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Enums.PackageKind,int,string,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Classes.PackageEntryPoint,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Enums.NodeSandboxMode,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.PackageRequirements,DiGi.Node.Classes.PackageResources,DiGi.Node.Classes.PackageLimits,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_string_).packageLimits'></a>

`packageLimits` [PackageLimits](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageLimits 'DiGi\.Node\.Classes\.PackageLimits')

The limits\.

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Enums.PackageKind,int,string,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Classes.PackageEntryPoint,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Enums.NodeSandboxMode,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.PackageRequirements,DiGi.Node.Classes.PackageResources,DiGi.Node.Classes.PackageLimits,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_string_).solverVersion'></a>

`solverVersion` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The version of the solver whose results a server step checks, or null for a package no step checks\.

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Enums.PackageKind,int,string,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Classes.PackageEntryPoint,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Enums.NodeSandboxMode,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.PackageRequirements,DiGi.Node.Classes.PackageResources,DiGi.Node.Classes.PackageLimits,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_string_).packagePorts_Input'></a>

`packagePorts_Input` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[PackagePort](DiGi.Node.Classes.md#DiGi.Node.Classes.PackagePort 'DiGi\.Node\.Classes\.PackagePort')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The inputs of a step, or null\.

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Enums.PackageKind,int,string,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Classes.PackageEntryPoint,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Enums.NodeSandboxMode,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.PackageRequirements,DiGi.Node.Classes.PackageResources,DiGi.Node.Classes.PackageLimits,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_string_).packagePorts_Output'></a>

`packagePorts_Output` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[PackagePort](DiGi.Node.Classes.md#DiGi.Node.Classes.PackagePort 'DiGi\.Node\.Classes\.PackagePort')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The outputs of a step, or null\.

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Enums.PackageKind,int,string,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Classes.PackageEntryPoint,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Enums.NodeSandboxMode,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.PackageRequirements,DiGi.Node.Classes.PackageResources,DiGi.Node.Classes.PackageLimits,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackagePort_,System.Collections.Generic.IEnumerable_string_).tools'></a>

`tools` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The tool packages a step needs, each as name@version, or null\.

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(System.Text.Json.Nodes.JsonObject)'></a>

## PackageManifest\(JsonObject\) Constructor

Initializes a new instance of the [PackageManifest](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageManifest 'DiGi\.Node\.Classes\.PackageManifest') class from its JSON representation\.

```csharp
public PackageManifest(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.PackageManifest.Capabilities'></a>

## PackageManifest\.Capabilities Property

Gets the capabilities the package asks for\.

```csharp
public System.Collections.Generic.List<string>? Capabilities { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.Classes.PackageManifest.EntryPoint'></a>

## PackageManifest\.EntryPoint Property

Gets the entry point; required for a step and a task\.

```csharp
public DiGi.Node.Classes.PackageEntryPoint? EntryPoint { get; }
```

#### Property Value
[PackageEntryPoint](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageEntryPoint 'DiGi\.Node\.Classes\.PackageEntryPoint')

<a name='DiGi.Node.Classes.PackageManifest.Execution'></a>

## PackageManifest\.Execution Property

Gets the execution rules\.

```csharp
public DiGi.Node.Classes.PackageExecution? Execution { get; }
```

#### Property Value
[PackageExecution](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageExecution 'DiGi\.Node\.Classes\.PackageExecution')

<a name='DiGi.Node.Classes.PackageManifest.Files'></a>

## PackageManifest\.Files Property

Gets the files of the package\.

```csharp
public System.Collections.Generic.List<DiGi.Node.Classes.PackageFile>? Files { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[PackageFile](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageFile 'DiGi\.Node\.Classes\.PackageFile')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.Classes.PackageManifest.Frameworks'></a>

## PackageManifest\.Frameworks Property

Gets the shared frameworks the package uses\.

```csharp
public System.Collections.Generic.List<string>? Frameworks { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.Classes.PackageManifest.Inputs'></a>

## PackageManifest\.Inputs Property

Gets the inputs of a step, or null \(18 §3\.2\)\.

```csharp
public System.Collections.Generic.List<DiGi.Node.Classes.PackagePort>? Inputs { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[PackagePort](DiGi.Node.Classes.md#DiGi.Node.Classes.PackagePort 'DiGi\.Node\.Classes\.PackagePort')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.Classes.PackageManifest.Kind'></a>

## PackageManifest\.Kind Property

Gets the kind of the package\.

```csharp
public DiGi.Node.Enums.PackageKind Kind { get; }
```

#### Property Value
[PackageKind](DiGi.Node.Enums.md#DiGi.Node.Enums.PackageKind 'DiGi\.Node\.Enums\.PackageKind')

<a name='DiGi.Node.Classes.PackageManifest.Limits'></a>

## PackageManifest\.Limits Property

Gets the limits\.

```csharp
public DiGi.Node.Classes.PackageLimits? Limits { get; }
```

#### Property Value
[PackageLimits](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageLimits 'DiGi\.Node\.Classes\.PackageLimits')

<a name='DiGi.Node.Classes.PackageManifest.Name'></a>

## PackageManifest\.Name Property

Gets the name of the package\.

```csharp
public string? Name { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.PackageManifest.Outputs'></a>

## PackageManifest\.Outputs Property

Gets the outputs of a step, or null \(18 §3\.2\)\.

```csharp
public System.Collections.Generic.List<DiGi.Node.Classes.PackagePort>? Outputs { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[PackagePort](DiGi.Node.Classes.md#DiGi.Node.Classes.PackagePort 'DiGi\.Node\.Classes\.PackagePort')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.Classes.PackageManifest.ParametersJson'></a>

## PackageManifest\.ParametersJson Property

Gets the JSON Schema of the parameters as text\. It is text because a JSON object member is lost in a round trip\.

```csharp
public string? ParametersJson { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.PackageManifest.Requirements'></a>

## PackageManifest\.Requirements Property

Gets the machine requirements\.

```csharp
public DiGi.Node.Classes.PackageRequirements? Requirements { get; }
```

#### Property Value
[PackageRequirements](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageRequirements 'DiGi\.Node\.Classes\.PackageRequirements')

<a name='DiGi.Node.Classes.PackageManifest.Resources'></a>

## PackageManifest\.Resources Property

Gets the reserved resources\.

```csharp
public DiGi.Node.Classes.PackageResources? Resources { get; }
```

#### Property Value
[PackageResources](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageResources 'DiGi\.Node\.Classes\.PackageResources')

<a name='DiGi.Node.Classes.PackageManifest.RuntimeApi'></a>

## PackageManifest\.RuntimeApi Property

Gets the runtime API version the package needs\.

```csharp
public int RuntimeApi { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Classes.PackageManifest.Sandbox'></a>

## PackageManifest\.Sandbox Property

Gets the sandbox the package runs in\.

```csharp
public DiGi.Node.Enums.NodeSandboxMode Sandbox { get; }
```

#### Property Value
[NodeSandboxMode](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeSandboxMode 'DiGi\.Node\.Enums\.NodeSandboxMode')

<a name='DiGi.Node.Classes.PackageManifest.SolverVersion'></a>

## PackageManifest\.SolverVersion Property

Gets the version of the solver whose results a server step checks, or null for a package no step checks \(D102, 06 §5\.1\)\. The server disables a package made for another solver version than its own\.

```csharp
public System.Nullable<int> SolverVersion { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.PackageManifest.TargetFramework'></a>

## PackageManifest\.TargetFramework Property

Gets the target framework\.

```csharp
public string? TargetFramework { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.PackageManifest.Tools'></a>

## PackageManifest\.Tools Property

Gets the tool packages a step needs, each as name@version, or null \(18 §6\)\.

```csharp
public System.Collections.Generic.List<string>? Tools { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.Classes.PackageManifest.Trust'></a>

## PackageManifest\.Trust Property

Gets the trust level, which decides the key that must have signed the package\.

```csharp
public DiGi.Node.Enums.PackageTrust Trust { get; }
```

#### Property Value
[PackageTrust](DiGi.Node.Enums.md#DiGi.Node.Enums.PackageTrust 'DiGi\.Node\.Enums\.PackageTrust')

<a name='DiGi.Node.Classes.PackageManifest.Version'></a>

## PackageManifest\.Version Property

Gets the version of the package\.

```csharp
public string? Version { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.PackagePort'></a>

## PackagePort Class

One named input or output of a step \(18 §3\.2\)\.

```csharp
public class PackagePort : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → PackagePort

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.PackagePort.PackagePort(DiGi.Node.Classes.PackagePort)'></a>

## PackagePort\(PackagePort\) Constructor

Initializes a new instance of the [PackagePort](DiGi.Node.Classes.md#DiGi.Node.Classes.PackagePort 'DiGi\.Node\.Classes\.PackagePort') class as a copy of another instance\.

```csharp
public PackagePort(DiGi.Node.Classes.PackagePort? packagePort);
```
#### Parameters

<a name='DiGi.Node.Classes.PackagePort.PackagePort(DiGi.Node.Classes.PackagePort).packagePort'></a>

`packagePort` [PackagePort](DiGi.Node.Classes.md#DiGi.Node.Classes.PackagePort 'DiGi\.Node\.Classes\.PackagePort')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.PackagePort.PackagePort(string,DiGi.Node.Enums.NodeArtifactKind,DiGi.Node.Enums.PackagePortCount,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_string_)'></a>

## PackagePort\(string, NodeArtifactKind, PackagePortCount, IEnumerable\<string\>, IEnumerable\<string\>\) Constructor

Initializes a new instance of the [PackagePort](DiGi.Node.Classes.md#DiGi.Node.Classes.PackagePort 'DiGi\.Node\.Classes\.PackagePort') class\.

```csharp
public PackagePort(string? name, DiGi.Node.Enums.NodeArtifactKind nodeArtifactKind, DiGi.Node.Enums.PackagePortCount packagePortCount, System.Collections.Generic.IEnumerable<string>? types, System.Collections.Generic.IEnumerable<string>? mediaTypes);
```
#### Parameters

<a name='DiGi.Node.Classes.PackagePort.PackagePort(string,DiGi.Node.Enums.NodeArtifactKind,DiGi.Node.Enums.PackagePortCount,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_string_).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name, unique among the inputs or among the outputs of the package\.

<a name='DiGi.Node.Classes.PackagePort.PackagePort(string,DiGi.Node.Enums.NodeArtifactKind,DiGi.Node.Enums.PackagePortCount,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_string_).nodeArtifactKind'></a>

`nodeArtifactKind` [NodeArtifactKind](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeArtifactKind 'DiGi\.Node\.Enums\.NodeArtifactKind')

What the artifacts of the port hold\.

<a name='DiGi.Node.Classes.PackagePort.PackagePort(string,DiGi.Node.Enums.NodeArtifactKind,DiGi.Node.Enums.PackagePortCount,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_string_).packagePortCount'></a>

`packagePortCount` [PackagePortCount](DiGi.Node.Enums.md#DiGi.Node.Enums.PackagePortCount 'DiGi\.Node\.Enums\.PackagePortCount')

How many objects or files the port takes or gives\.

<a name='DiGi.Node.Classes.PackagePort.PackagePort(string,DiGi.Node.Enums.NodeArtifactKind,DiGi.Node.Enums.PackagePortCount,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_string_).types'></a>

`types` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The full names of the types allowed in a port for objects\. Null for files; at an input of a server step null allows every type\.

<a name='DiGi.Node.Classes.PackagePort.PackagePort(string,DiGi.Node.Enums.NodeArtifactKind,DiGi.Node.Enums.PackagePortCount,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_string_).mediaTypes'></a>

`mediaTypes` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The media types allowed in a port for files\. Null for objects\.

<a name='DiGi.Node.Classes.PackagePort.PackagePort(System.Text.Json.Nodes.JsonObject)'></a>

## PackagePort\(JsonObject\) Constructor

Initializes a new instance of the [PackagePort](DiGi.Node.Classes.md#DiGi.Node.Classes.PackagePort 'DiGi\.Node\.Classes\.PackagePort') class from its JSON representation\.

```csharp
public PackagePort(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.PackagePort.PackagePort(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.PackagePort.Count'></a>

## PackagePort\.Count Property

Gets how many objects or files the port takes or gives\.

```csharp
public DiGi.Node.Enums.PackagePortCount Count { get; }
```

#### Property Value
[PackagePortCount](DiGi.Node.Enums.md#DiGi.Node.Enums.PackagePortCount 'DiGi\.Node\.Enums\.PackagePortCount')

<a name='DiGi.Node.Classes.PackagePort.Kind'></a>

## PackagePort\.Kind Property

Gets what the artifacts of the port hold\.

```csharp
public DiGi.Node.Enums.NodeArtifactKind Kind { get; }
```

#### Property Value
[NodeArtifactKind](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeArtifactKind 'DiGi\.Node\.Enums\.NodeArtifactKind')

<a name='DiGi.Node.Classes.PackagePort.MediaTypes'></a>

## PackagePort\.MediaTypes Property

Gets the media types allowed in a port for files\. Null for objects\.

```csharp
public System.Collections.Generic.List<string>? MediaTypes { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.Classes.PackagePort.Name'></a>

## PackagePort\.Name Property

Gets the name, unique among the inputs or among the outputs of the package\.

```csharp
public string? Name { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.PackagePort.Types'></a>

## PackagePort\.Types Property

Gets the full names of the types allowed in a port for objects\. Null for files; at an input of a server step null allows every type\.

```csharp
public System.Collections.Generic.List<string>? Types { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.Classes.PackageRequirements'></a>

## PackageRequirements Class

What a package needs from a machine: the minimum is enforced, the recommendation is advice\.

```csharp
public class PackageRequirements : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → PackageRequirements

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.PackageRequirements.PackageRequirements(DiGi.Node.Classes.MachineRequirement,DiGi.Node.Classes.MachineRequirement)'></a>

## PackageRequirements\(MachineRequirement, MachineRequirement\) Constructor

Initializes a new instance of the [PackageRequirements](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageRequirements 'DiGi\.Node\.Classes\.PackageRequirements') class\.

```csharp
public PackageRequirements(DiGi.Node.Classes.MachineRequirement? minimum, DiGi.Node.Classes.MachineRequirement? recommended);
```
#### Parameters

<a name='DiGi.Node.Classes.PackageRequirements.PackageRequirements(DiGi.Node.Classes.MachineRequirement,DiGi.Node.Classes.MachineRequirement).minimum'></a>

`minimum` [MachineRequirement](DiGi.Node.Classes.md#DiGi.Node.Classes.MachineRequirement 'DiGi\.Node\.Classes\.MachineRequirement')

The minimum\.

<a name='DiGi.Node.Classes.PackageRequirements.PackageRequirements(DiGi.Node.Classes.MachineRequirement,DiGi.Node.Classes.MachineRequirement).recommended'></a>

`recommended` [MachineRequirement](DiGi.Node.Classes.md#DiGi.Node.Classes.MachineRequirement 'DiGi\.Node\.Classes\.MachineRequirement')

The recommendation\.

<a name='DiGi.Node.Classes.PackageRequirements.PackageRequirements(DiGi.Node.Classes.PackageRequirements)'></a>

## PackageRequirements\(PackageRequirements\) Constructor

Initializes a new instance of the [PackageRequirements](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageRequirements 'DiGi\.Node\.Classes\.PackageRequirements') class as a copy of another instance\.

```csharp
public PackageRequirements(DiGi.Node.Classes.PackageRequirements? packageRequirements);
```
#### Parameters

<a name='DiGi.Node.Classes.PackageRequirements.PackageRequirements(DiGi.Node.Classes.PackageRequirements).packageRequirements'></a>

`packageRequirements` [PackageRequirements](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageRequirements 'DiGi\.Node\.Classes\.PackageRequirements')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.PackageRequirements.PackageRequirements(System.Text.Json.Nodes.JsonObject)'></a>

## PackageRequirements\(JsonObject\) Constructor

Initializes a new instance of the [PackageRequirements](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageRequirements 'DiGi\.Node\.Classes\.PackageRequirements') class from its JSON representation\.

```csharp
public PackageRequirements(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.PackageRequirements.PackageRequirements(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.PackageRequirements.Minimum'></a>

## PackageRequirements\.Minimum Property

Gets the minimum\.

```csharp
public DiGi.Node.Classes.MachineRequirement? Minimum { get; }
```

#### Property Value
[MachineRequirement](DiGi.Node.Classes.md#DiGi.Node.Classes.MachineRequirement 'DiGi\.Node\.Classes\.MachineRequirement')

<a name='DiGi.Node.Classes.PackageRequirements.Recommended'></a>

## PackageRequirements\.Recommended Property

Gets the recommendation\.

```csharp
public DiGi.Node.Classes.MachineRequirement? Recommended { get; }
```

#### Property Value
[MachineRequirement](DiGi.Node.Classes.md#DiGi.Node.Classes.MachineRequirement 'DiGi\.Node\.Classes\.MachineRequirement')

<a name='DiGi.Node.Classes.PackageResources'></a>

## PackageResources Class

What one job of a package reserves\.

```csharp
public class PackageResources : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → PackageResources

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.PackageResources.PackageResources(DiGi.Node.Classes.PackageResources)'></a>

## PackageResources\(PackageResources\) Constructor

Initializes a new instance of the [PackageResources](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageResources 'DiGi\.Node\.Classes\.PackageResources') class as a copy of another instance\.

```csharp
public PackageResources(DiGi.Node.Classes.PackageResources? packageResources);
```
#### Parameters

<a name='DiGi.Node.Classes.PackageResources.PackageResources(DiGi.Node.Classes.PackageResources).packageResources'></a>

`packageResources` [PackageResources](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageResources 'DiGi\.Node\.Classes\.PackageResources')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.PackageResources.PackageResources(System.Nullable_int_,System.Nullable_int_,System.Nullable_int_)'></a>

## PackageResources\(Nullable\<int\>, Nullable\<int\>, Nullable\<int\>\) Constructor

Initializes a new instance of the [PackageResources](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageResources 'DiGi\.Node\.Classes\.PackageResources') class\.

```csharp
public PackageResources(System.Nullable<int> minThreads, System.Nullable<int> preferredThreads, System.Nullable<int> processes);
```
#### Parameters

<a name='DiGi.Node.Classes.PackageResources.PackageResources(System.Nullable_int_,System.Nullable_int_,System.Nullable_int_).minThreads'></a>

`minThreads` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The lowest number of threads; null means 1\.

<a name='DiGi.Node.Classes.PackageResources.PackageResources(System.Nullable_int_,System.Nullable_int_,System.Nullable_int_).preferredThreads'></a>

`preferredThreads` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The preferred number of threads; null or 0 means as many as are free\.

<a name='DiGi.Node.Classes.PackageResources.PackageResources(System.Nullable_int_,System.Nullable_int_,System.Nullable_int_).processes'></a>

`processes` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The highest number of processes; null means 1\.

<a name='DiGi.Node.Classes.PackageResources.PackageResources(System.Text.Json.Nodes.JsonObject)'></a>

## PackageResources\(JsonObject\) Constructor

Initializes a new instance of the [PackageResources](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageResources 'DiGi\.Node\.Classes\.PackageResources') class from its JSON representation\.

```csharp
public PackageResources(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.PackageResources.PackageResources(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.PackageResources.MinThreads'></a>

## PackageResources\.MinThreads Property

Gets the lowest number of threads; null means 1\.

```csharp
public System.Nullable<int> MinThreads { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.PackageResources.PreferredThreads'></a>

## PackageResources\.PreferredThreads Property

Gets the preferred number of threads; null or 0 means as many as are free\.

```csharp
public System.Nullable<int> PreferredThreads { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.PackageResources.Processes'></a>

## PackageResources\.Processes Property

Gets the highest number of processes; null means 1\.

```csharp
public System.Nullable<int> Processes { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.Classes.PackageSignature'></a>

## PackageSignature Class

The signature of a manifest\. It is sent beside the manifest, not inside it\.

```csharp
public class PackageSignature : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → PackageSignature

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.PackageSignature.PackageSignature(DiGi.Node.Classes.PackageSignature)'></a>

## PackageSignature\(PackageSignature\) Constructor

Initializes a new instance of the [PackageSignature](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageSignature 'DiGi\.Node\.Classes\.PackageSignature') class as a copy of another instance\.

```csharp
public PackageSignature(DiGi.Node.Classes.PackageSignature? packageSignature);
```
#### Parameters

<a name='DiGi.Node.Classes.PackageSignature.PackageSignature(DiGi.Node.Classes.PackageSignature).packageSignature'></a>

`packageSignature` [PackageSignature](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageSignature 'DiGi\.Node\.Classes\.PackageSignature')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.PackageSignature.PackageSignature(DiGi.Node.Enums.NodeSignatureAlgorithm,string,string)'></a>

## PackageSignature\(NodeSignatureAlgorithm, string, string\) Constructor

Initializes a new instance of the [PackageSignature](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageSignature 'DiGi\.Node\.Classes\.PackageSignature') class\.

```csharp
public PackageSignature(DiGi.Node.Enums.NodeSignatureAlgorithm nodeSignatureAlgorithm, string? keyId, string? value);
```
#### Parameters

<a name='DiGi.Node.Classes.PackageSignature.PackageSignature(DiGi.Node.Enums.NodeSignatureAlgorithm,string,string).nodeSignatureAlgorithm'></a>

`nodeSignatureAlgorithm` [NodeSignatureAlgorithm](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeSignatureAlgorithm 'DiGi\.Node\.Enums\.NodeSignatureAlgorithm')

The algorithm\.

<a name='DiGi.Node.Classes.PackageSignature.PackageSignature(DiGi.Node.Enums.NodeSignatureAlgorithm,string,string).keyId'></a>

`keyId` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The id of the key that signed\.

<a name='DiGi.Node.Classes.PackageSignature.PackageSignature(DiGi.Node.Enums.NodeSignatureAlgorithm,string,string).value'></a>

`value` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The signature as Base64 text of 64 bytes\.

<a name='DiGi.Node.Classes.PackageSignature.PackageSignature(System.Text.Json.Nodes.JsonObject)'></a>

## PackageSignature\(JsonObject\) Constructor

Initializes a new instance of the [PackageSignature](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageSignature 'DiGi\.Node\.Classes\.PackageSignature') class from its JSON representation\.

```csharp
public PackageSignature(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.PackageSignature.PackageSignature(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.PackageSignature.Algorithm'></a>

## PackageSignature\.Algorithm Property

Gets the algorithm\.

```csharp
public DiGi.Node.Enums.NodeSignatureAlgorithm Algorithm { get; }
```

#### Property Value
[NodeSignatureAlgorithm](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeSignatureAlgorithm 'DiGi\.Node\.Enums\.NodeSignatureAlgorithm')

<a name='DiGi.Node.Classes.PackageSignature.KeyId'></a>

## PackageSignature\.KeyId Property

Gets the id of the key that signed\.

```csharp
public string? KeyId { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.PackageSignature.Value'></a>

## PackageSignature\.Value Property

Gets the signature as Base64 text of 64 bytes\.

```csharp
public string? Value { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.PackageVerificationResult'></a>

## PackageVerificationResult Class

The answer whether a package may be loaded\.

Only [Verified](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageVerificationResult.Verified 'DiGi\.Node\.Classes\.PackageVerificationResult\.Verified') opens anything: an empty or unreadable result is a refusal.

```csharp
public class PackageVerificationResult : DiGi.Core.Classes.SerializableResult, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableresult 'DiGi\.Core\.Classes\.SerializableResult') → PackageVerificationResult

Implements [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.Classes.PackageVerificationResult.PackageVerificationResult(bool,DiGi.Node.Enums.NodeJobReason,string,DiGi.Node.Classes.PackageManifest)'></a>

## PackageVerificationResult\(bool, NodeJobReason, string, PackageManifest\) Constructor

Initializes a new instance of the [PackageVerificationResult](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageVerificationResult 'DiGi\.Node\.Classes\.PackageVerificationResult') class\.

```csharp
public PackageVerificationResult(bool verified, DiGi.Node.Enums.NodeJobReason nodeJobReason, string? message, DiGi.Node.Classes.PackageManifest? packageManifest);
```
#### Parameters

<a name='DiGi.Node.Classes.PackageVerificationResult.PackageVerificationResult(bool,DiGi.Node.Enums.NodeJobReason,string,DiGi.Node.Classes.PackageManifest).verified'></a>

`verified` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The answer whether every check passed\.

<a name='DiGi.Node.Classes.PackageVerificationResult.PackageVerificationResult(bool,DiGi.Node.Enums.NodeJobReason,string,DiGi.Node.Classes.PackageManifest).nodeJobReason'></a>

`nodeJobReason` [NodeJobReason](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeJobReason 'DiGi\.Node\.Enums\.NodeJobReason')

The reason the job fails with: [PackageRejected](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeJobReason.PackageRejected 'DiGi\.Node\.Enums\.NodeJobReason\.PackageRejected'), or [Undefined](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeJobReason.Undefined 'DiGi\.Node\.Enums\.NodeJobReason\.Undefined') when verified\.

<a name='DiGi.Node.Classes.PackageVerificationResult.PackageVerificationResult(bool,DiGi.Node.Enums.NodeJobReason,string,DiGi.Node.Classes.PackageManifest).message'></a>

`message` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The failed check, or null when verified\.

<a name='DiGi.Node.Classes.PackageVerificationResult.PackageVerificationResult(bool,DiGi.Node.Enums.NodeJobReason,string,DiGi.Node.Classes.PackageManifest).packageManifest'></a>

`packageManifest` [PackageManifest](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageManifest 'DiGi\.Node\.Classes\.PackageManifest')

The verified manifest, or null when rejected\.

<a name='DiGi.Node.Classes.PackageVerificationResult.PackageVerificationResult(DiGi.Node.Classes.PackageVerificationResult)'></a>

## PackageVerificationResult\(PackageVerificationResult\) Constructor

Initializes a new instance of the [PackageVerificationResult](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageVerificationResult 'DiGi\.Node\.Classes\.PackageVerificationResult') class as a copy of another instance\.

```csharp
public PackageVerificationResult(DiGi.Node.Classes.PackageVerificationResult? packageVerificationResult);
```
#### Parameters

<a name='DiGi.Node.Classes.PackageVerificationResult.PackageVerificationResult(DiGi.Node.Classes.PackageVerificationResult).packageVerificationResult'></a>

`packageVerificationResult` [PackageVerificationResult](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageVerificationResult 'DiGi\.Node\.Classes\.PackageVerificationResult')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.Classes.PackageVerificationResult.PackageVerificationResult(System.Text.Json.Nodes.JsonObject)'></a>

## PackageVerificationResult\(JsonObject\) Constructor

Initializes a new instance of the [PackageVerificationResult](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageVerificationResult 'DiGi\.Node\.Classes\.PackageVerificationResult') class from its JSON representation\.

```csharp
public PackageVerificationResult(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.Classes.PackageVerificationResult.PackageVerificationResult(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.Classes.PackageVerificationResult.Message'></a>

## PackageVerificationResult\.Message Property

Gets the failed check, or null when verified\.

```csharp
public string? Message { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Classes.PackageVerificationResult.PackageManifest'></a>

## PackageVerificationResult\.PackageManifest Property

Gets the verified manifest, or null when rejected\.

```csharp
public DiGi.Node.Classes.PackageManifest? PackageManifest { get; }
```

#### Property Value
[PackageManifest](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageManifest 'DiGi\.Node\.Classes\.PackageManifest')

<a name='DiGi.Node.Classes.PackageVerificationResult.Reason'></a>

## PackageVerificationResult\.Reason Property

Gets the reason the job fails with: [PackageRejected](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeJobReason.PackageRejected 'DiGi\.Node\.Enums\.NodeJobReason\.PackageRejected'), or [Undefined](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeJobReason.Undefined 'DiGi\.Node\.Enums\.NodeJobReason\.Undefined') when verified\.

```csharp
public DiGi.Node.Enums.NodeJobReason Reason { get; }
```

#### Property Value
[NodeJobReason](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeJobReason 'DiGi\.Node\.Enums\.NodeJobReason')

<a name='DiGi.Node.Classes.PackageVerificationResult.Verified'></a>

## PackageVerificationResult\.Verified Property

Gets the answer whether every check passed\.

```csharp
public bool Verified { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')