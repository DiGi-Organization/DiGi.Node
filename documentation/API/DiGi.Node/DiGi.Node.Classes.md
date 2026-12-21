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

<a name='DiGi.Node.Classes.NodeErrorResult'></a>

## NodeErrorResult Class

The body of a failed answer of the DiGi Node web API\.

```csharp
public class NodeErrorResult : DiGi.Core.Classes.SerializableResult, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableResult](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableresult 'DiGi\.Core\.Classes\.SerializableResult') → NodeErrorResult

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

<a name='DiGi.Node.Classes.NodeSettingResult.NodeSettingResult(string,long,DiGi.Node.Enums.NodeSettingSource,long,System.Nullable_long_,System.Nullable_long_,System.Nullable_long_,long,long,long,bool)'></a>

## NodeSettingResult\(string, long, NodeSettingSource, long, Nullable\<long\>, Nullable\<long\>, Nullable\<long\>, long, long, long, bool\) Constructor

Initializes a new instance of the [NodeSettingResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingResult 'DiGi\.Node\.Classes\.NodeSettingResult') class\.

```csharp
public NodeSettingResult(string? key, long value, DiGi.Node.Enums.NodeSettingSource nodeSettingSource, long allowed, System.Nullable<long> platformValue, System.Nullable<long> accountValue, System.Nullable<long> userValue, long defaultValue, long minimum, long maximum, bool isOutOfRange);
```
#### Parameters

<a name='DiGi.Node.Classes.NodeSettingResult.NodeSettingResult(string,long,DiGi.Node.Enums.NodeSettingSource,long,System.Nullable_long_,System.Nullable_long_,System.Nullable_long_,long,long,long,bool).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The key\.

<a name='DiGi.Node.Classes.NodeSettingResult.NodeSettingResult(string,long,DiGi.Node.Enums.NodeSettingSource,long,System.Nullable_long_,System.Nullable_long_,System.Nullable_long_,long,long,long,bool).value'></a>

`value` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The value that counts\.

<a name='DiGi.Node.Classes.NodeSettingResult.NodeSettingResult(string,long,DiGi.Node.Enums.NodeSettingSource,long,System.Nullable_long_,System.Nullable_long_,System.Nullable_long_,long,long,long,bool).nodeSettingSource'></a>

`nodeSettingSource` [NodeSettingSource](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeSettingSource 'DiGi\.Node\.Enums\.NodeSettingSource')

The level the value comes from; [Undefined](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeSettingSource.Undefined 'DiGi\.Node\.Enums\.NodeSettingSource\.Undefined') for the default\.

<a name='DiGi.Node.Classes.NodeSettingResult.NodeSettingResult(string,long,DiGi.Node.Enums.NodeSettingSource,long,System.Nullable_long_,System.Nullable_long_,System.Nullable_long_,long,long,long,bool).allowed'></a>

`allowed` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The value the operator allows the account\.

<a name='DiGi.Node.Classes.NodeSettingResult.NodeSettingResult(string,long,DiGi.Node.Enums.NodeSettingSource,long,System.Nullable_long_,System.Nullable_long_,System.Nullable_long_,long,long,long,bool).platformValue'></a>

`platformValue` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The stored value for everybody\.

<a name='DiGi.Node.Classes.NodeSettingResult.NodeSettingResult(string,long,DiGi.Node.Enums.NodeSettingSource,long,System.Nullable_long_,System.Nullable_long_,System.Nullable_long_,long,long,long,bool).accountValue'></a>

`accountValue` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The stored value of the operator for the account\.

<a name='DiGi.Node.Classes.NodeSettingResult.NodeSettingResult(string,long,DiGi.Node.Enums.NodeSettingSource,long,System.Nullable_long_,System.Nullable_long_,System.Nullable_long_,long,long,long,bool).userValue'></a>

`userValue` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The stored own value of the account\.

<a name='DiGi.Node.Classes.NodeSettingResult.NodeSettingResult(string,long,DiGi.Node.Enums.NodeSettingSource,long,System.Nullable_long_,System.Nullable_long_,System.Nullable_long_,long,long,long,bool).defaultValue'></a>

`defaultValue` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The default\.

<a name='DiGi.Node.Classes.NodeSettingResult.NodeSettingResult(string,long,DiGi.Node.Enums.NodeSettingSource,long,System.Nullable_long_,System.Nullable_long_,System.Nullable_long_,long,long,long,bool).minimum'></a>

`minimum` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The smallest value\.

<a name='DiGi.Node.Classes.NodeSettingResult.NodeSettingResult(string,long,DiGi.Node.Enums.NodeSettingSource,long,System.Nullable_long_,System.Nullable_long_,System.Nullable_long_,long,long,long,bool).maximum'></a>

`maximum` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The largest value\.

<a name='DiGi.Node.Classes.NodeSettingResult.NodeSettingResult(string,long,DiGi.Node.Enums.NodeSettingSource,long,System.Nullable_long_,System.Nullable_long_,System.Nullable_long_,long,long,long,bool).isOutOfRange'></a>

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

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Enums.PackageKind,int,string,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Classes.PackageEntryPoint,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Enums.NodeSandboxMode,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.PackageRequirements,DiGi.Node.Classes.PackageResources,DiGi.Node.Classes.PackageLimits)'></a>

## PackageManifest\(string, string, PackageTrust, PackageKind, int, string, IEnumerable\<string\>, PackageEntryPoint, IEnumerable\<string\>, NodeSandboxMode, string, IEnumerable\<PackageFile\>, PackageExecution, PackageRequirements, PackageResources, PackageLimits\) Constructor

Initializes a new instance of the [PackageManifest](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageManifest 'DiGi\.Node\.Classes\.PackageManifest') class\.

```csharp
public PackageManifest(string? name, string? version, DiGi.Node.Enums.PackageTrust packageTrust, DiGi.Node.Enums.PackageKind packageKind, int runtimeApi, string? targetFramework, System.Collections.Generic.IEnumerable<string>? frameworks, DiGi.Node.Classes.PackageEntryPoint? packageEntryPoint, System.Collections.Generic.IEnumerable<string>? capabilities, DiGi.Node.Enums.NodeSandboxMode nodeSandboxMode, string? parametersJson, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.PackageFile>? packageFiles, DiGi.Node.Classes.PackageExecution? packageExecution, DiGi.Node.Classes.PackageRequirements? packageRequirements, DiGi.Node.Classes.PackageResources? packageResources, DiGi.Node.Classes.PackageLimits? packageLimits);
```
#### Parameters

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Enums.PackageKind,int,string,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Classes.PackageEntryPoint,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Enums.NodeSandboxMode,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.PackageRequirements,DiGi.Node.Classes.PackageResources,DiGi.Node.Classes.PackageLimits).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the package\.

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Enums.PackageKind,int,string,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Classes.PackageEntryPoint,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Enums.NodeSandboxMode,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.PackageRequirements,DiGi.Node.Classes.PackageResources,DiGi.Node.Classes.PackageLimits).version'></a>

`version` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version of the package\.

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Enums.PackageKind,int,string,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Classes.PackageEntryPoint,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Enums.NodeSandboxMode,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.PackageRequirements,DiGi.Node.Classes.PackageResources,DiGi.Node.Classes.PackageLimits).packageTrust'></a>

`packageTrust` [PackageTrust](DiGi.Node.Enums.md#DiGi.Node.Enums.PackageTrust 'DiGi\.Node\.Enums\.PackageTrust')

The trust level, which decides the key that must have signed the package\.

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Enums.PackageKind,int,string,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Classes.PackageEntryPoint,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Enums.NodeSandboxMode,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.PackageRequirements,DiGi.Node.Classes.PackageResources,DiGi.Node.Classes.PackageLimits).packageKind'></a>

`packageKind` [PackageKind](DiGi.Node.Enums.md#DiGi.Node.Enums.PackageKind 'DiGi\.Node\.Enums\.PackageKind')

The kind of the package\.

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Enums.PackageKind,int,string,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Classes.PackageEntryPoint,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Enums.NodeSandboxMode,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.PackageRequirements,DiGi.Node.Classes.PackageResources,DiGi.Node.Classes.PackageLimits).runtimeApi'></a>

`runtimeApi` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The runtime API version the package needs\.

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Enums.PackageKind,int,string,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Classes.PackageEntryPoint,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Enums.NodeSandboxMode,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.PackageRequirements,DiGi.Node.Classes.PackageResources,DiGi.Node.Classes.PackageLimits).targetFramework'></a>

`targetFramework` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The target framework\.

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Enums.PackageKind,int,string,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Classes.PackageEntryPoint,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Enums.NodeSandboxMode,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.PackageRequirements,DiGi.Node.Classes.PackageResources,DiGi.Node.Classes.PackageLimits).frameworks'></a>

`frameworks` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The shared frameworks the package uses\.

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Enums.PackageKind,int,string,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Classes.PackageEntryPoint,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Enums.NodeSandboxMode,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.PackageRequirements,DiGi.Node.Classes.PackageResources,DiGi.Node.Classes.PackageLimits).packageEntryPoint'></a>

`packageEntryPoint` [PackageEntryPoint](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageEntryPoint 'DiGi\.Node\.Classes\.PackageEntryPoint')

The entry point; required for a step and a task\.

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Enums.PackageKind,int,string,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Classes.PackageEntryPoint,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Enums.NodeSandboxMode,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.PackageRequirements,DiGi.Node.Classes.PackageResources,DiGi.Node.Classes.PackageLimits).capabilities'></a>

`capabilities` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The capabilities the package asks for\.

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Enums.PackageKind,int,string,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Classes.PackageEntryPoint,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Enums.NodeSandboxMode,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.PackageRequirements,DiGi.Node.Classes.PackageResources,DiGi.Node.Classes.PackageLimits).nodeSandboxMode'></a>

`nodeSandboxMode` [NodeSandboxMode](DiGi.Node.Enums.md#DiGi.Node.Enums.NodeSandboxMode 'DiGi\.Node\.Enums\.NodeSandboxMode')

The sandbox the package runs in\.

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Enums.PackageKind,int,string,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Classes.PackageEntryPoint,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Enums.NodeSandboxMode,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.PackageRequirements,DiGi.Node.Classes.PackageResources,DiGi.Node.Classes.PackageLimits).parametersJson'></a>

`parametersJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The JSON Schema of the parameters as text\. It is text because a JSON object member is lost in a round trip\.

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Enums.PackageKind,int,string,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Classes.PackageEntryPoint,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Enums.NodeSandboxMode,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.PackageRequirements,DiGi.Node.Classes.PackageResources,DiGi.Node.Classes.PackageLimits).packageFiles'></a>

`packageFiles` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[PackageFile](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageFile 'DiGi\.Node\.Classes\.PackageFile')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The files of the package\.

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Enums.PackageKind,int,string,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Classes.PackageEntryPoint,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Enums.NodeSandboxMode,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.PackageRequirements,DiGi.Node.Classes.PackageResources,DiGi.Node.Classes.PackageLimits).packageExecution'></a>

`packageExecution` [PackageExecution](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageExecution 'DiGi\.Node\.Classes\.PackageExecution')

The execution rules\.

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Enums.PackageKind,int,string,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Classes.PackageEntryPoint,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Enums.NodeSandboxMode,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.PackageRequirements,DiGi.Node.Classes.PackageResources,DiGi.Node.Classes.PackageLimits).packageRequirements'></a>

`packageRequirements` [PackageRequirements](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageRequirements 'DiGi\.Node\.Classes\.PackageRequirements')

The machine requirements\.

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Enums.PackageKind,int,string,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Classes.PackageEntryPoint,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Enums.NodeSandboxMode,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.PackageRequirements,DiGi.Node.Classes.PackageResources,DiGi.Node.Classes.PackageLimits).packageResources'></a>

`packageResources` [PackageResources](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageResources 'DiGi\.Node\.Classes\.PackageResources')

The reserved resources\.

<a name='DiGi.Node.Classes.PackageManifest.PackageManifest(string,string,DiGi.Node.Enums.PackageTrust,DiGi.Node.Enums.PackageKind,int,string,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Classes.PackageEntryPoint,System.Collections.Generic.IEnumerable_string_,DiGi.Node.Enums.NodeSandboxMode,string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.PackageRequirements,DiGi.Node.Classes.PackageResources,DiGi.Node.Classes.PackageLimits).packageLimits'></a>

`packageLimits` [PackageLimits](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageLimits 'DiGi\.Node\.Classes\.PackageLimits')

The limits\.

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

<a name='DiGi.Node.Classes.PackageManifest.TargetFramework'></a>

## PackageManifest\.TargetFramework Property

Gets the target framework\.

```csharp
public string? TargetFramework { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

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