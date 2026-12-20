#### [DiGi\.Node\.Runtime](DiGi.Node.Runtime.Overview.md 'DiGi\.Node\.Runtime\.Overview')

## DiGi\.Node\.Runtime\.Enums Namespace
### Enums

<a name='DiGi.Node.Runtime.Enums.NodeLogLevel'></a>

## NodeLogLevel Enum

The level of a log line a job writes\. Values are added, never renumbered\.

```csharp
public enum NodeLogLevel
```
### Fields

<a name='DiGi.Node.Runtime.Enums.NodeLogLevel.Undefined'></a>

`Undefined` 0

Not declared; written as [Information](DiGi.Node.Runtime.Enums.md#DiGi.Node.Runtime.Enums.NodeLogLevel.Information 'DiGi\.Node\.Runtime\.Enums\.NodeLogLevel\.Information')\.

<a name='DiGi.Node.Runtime.Enums.NodeLogLevel.Debug'></a>

`Debug` 1

Detail for the author of the package\.

<a name='DiGi.Node.Runtime.Enums.NodeLogLevel.Information'></a>

`Information` 2

Normal progress\.

<a name='DiGi.Node.Runtime.Enums.NodeLogLevel.Warning'></a>

`Warning` 3

Something unexpected the job can continue after\.

<a name='DiGi.Node.Runtime.Enums.NodeLogLevel.Error'></a>

`Error` 4

A failure\.