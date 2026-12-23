#### [DiGi\.Node\.Runtime](DiGi.Node.Runtime.Overview.md 'DiGi\.Node\.Runtime\.Overview')

## DiGi\.Node\.Runtime\.Classes Namespace
### Classes

<a name='DiGi.Node.Runtime.Classes.NodeStepResult'></a>

## NodeStepResult Class

What a step package returns\. It carries no outputs: those are added through [INodeStepContext](DiGi.Node.Runtime.Interfaces.md#DiGi.Node.Runtime.Interfaces.INodeStepContext 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepContext')\.

It is a plain class and not a DiGi object, because this assembly references nothing. Packages compile against it, so a released member never changes.

```csharp
public sealed class NodeStepResult
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeStepResult
### Properties

<a name='DiGi.Node.Runtime.Classes.NodeStepResult.IsSucceeded'></a>

## NodeStepResult\.IsSucceeded Property

Gets the answer whether the step succeeded\. The outputs of a failed step are not uploaded\.

```csharp
public bool IsSucceeded { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.Runtime.Classes.NodeStepResult.Message'></a>

## NodeStepResult\.Message Property

Gets the message for the user that says why the step failed, or null\.

```csharp
public string? Message { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Runtime.Classes.NodeStepResult.SummaryJson'></a>

## NodeStepResult\.SummaryJson Property

Gets a short summary for the job details as JSON text, for example counts, or null\.

```csharp
public string? SummaryJson { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')
### Methods

<a name='DiGi.Node.Runtime.Classes.NodeStepResult.Failed(string)'></a>

## NodeStepResult\.Failed\(string\) Method

Creates the result of a step that failed\.

```csharp
public static DiGi.Node.Runtime.Classes.NodeStepResult Failed(string? message);
```
#### Parameters

<a name='DiGi.Node.Runtime.Classes.NodeStepResult.Failed(string).message'></a>

`message` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The message for the user that says why\.

#### Returns
[NodeStepResult](DiGi.Node.Runtime.Classes.md#DiGi.Node.Runtime.Classes.NodeStepResult 'DiGi\.Node\.Runtime\.Classes\.NodeStepResult')  
The result\.

<a name='DiGi.Node.Runtime.Classes.NodeStepResult.Succeeded(string)'></a>

## NodeStepResult\.Succeeded\(string\) Method

Creates the result of a step that succeeded\.

```csharp
public static DiGi.Node.Runtime.Classes.NodeStepResult Succeeded(string? summaryJson=null);
```
#### Parameters

<a name='DiGi.Node.Runtime.Classes.NodeStepResult.Succeeded(string).summaryJson'></a>

`summaryJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

A short summary for the job details as JSON text, or null\.

#### Returns
[NodeStepResult](DiGi.Node.Runtime.Classes.md#DiGi.Node.Runtime.Classes.NodeStepResult 'DiGi\.Node\.Runtime\.Classes\.NodeStepResult')  
The result\.