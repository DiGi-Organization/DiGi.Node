#### [DiGi\.Node](DiGi.Node.Overview.md 'DiGi\.Node\.Overview')

## DiGi\.Node\.Constants Namespace
### Classes

<a name='DiGi.Node.Constants.Capability'></a>

## Capability Class

The names of the capabilities a package may ask for\. Which trust level may have which one is decided by [IsCapabilityAllowed\(string, PackageTrust\)](DiGi.Node.md#DiGi.Node.Query.IsCapabilityAllowed(string,DiGi.Node.Enums.PackageTrust) 'DiGi\.Node\.Query\.IsCapabilityAllowed\(string, DiGi\.Node\.Enums\.PackageTrust\)')\.

```csharp
public static class Capability
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Capability
### Fields

<a name='DiGi.Node.Constants.Capability.FilesReadUserPicked'></a>

## Capability\.FilesReadUserPicked Field

Reading a file or folder the person at the machine picks for this one job\.

```csharp
public const string FilesReadUserPicked = "files.read.user-picked";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.Capability.GisRead'></a>

## Capability\.GisRead Field

Reading the GIS data routes as the owner of the job\.

```csharp
public const string GisRead = "gis.read";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.Capability.Gpu'></a>

## Capability\.Gpu Field

Direct3D 12 device access, in a plain AppContainer only\.

```csharp
public const string Gpu = "gpu";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.Capability.NetworkAny'></a>

## Capability\.NetworkAny Field

Direct internet access\. Never allowed\.

```csharp
public const string NetworkAny = "network.any";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.Capability.ProcessSpawn'></a>

## Capability\.ProcessSpawn Field

Starting child processes, which stay in the same sandbox\.

```csharp
public const string ProcessSpawn = "process.spawn";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.DirectoryName'></a>

## DirectoryName Class

The names of the folders a package may contain\.

```csharp
public static class DirectoryName
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → DirectoryName
### Fields

<a name='DiGi.Node.Constants.DirectoryName.Lib'></a>

## DirectoryName\.Lib Field

The folder of the managed assemblies\.

```csharp
public const string Lib = "lib";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.DirectoryName.Runtimes'></a>

## DirectoryName\.Runtimes Field

The folder of the native libraries\.

```csharp
public const string Runtimes = "runtimes";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.DirectoryName.Tool'></a>

## DirectoryName\.Tool Field

The folder of the files of a tool package\.

```csharp
public const string Tool = "tool";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.Duration'></a>

## Duration Class

The periods of a job that are fixed by the design\. A period that can be changed is a setting, not listed here\.

```csharp
public static class Duration
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Duration
### Fields

<a name='DiGi.Node.Constants.Duration.AnyMachineAge'></a>

## Duration\.AnyMachineAge Field

The age a machine and a grant on it must have before the machine claims a job that does not name it\.

```csharp
public static readonly TimeSpan AnyMachineAge;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.Constants.Duration.HandBackHold'></a>

## Duration\.HandBackHold Field

The time for which a machine does not claim a job it handed back\.

```csharp
public static readonly TimeSpan HandBackHold;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.Constants.Duration.HeadStart'></a>

## Duration\.HeadStart Field

The time for which only the best\-ranked free machine may claim a job that any machine may run\.

```csharp
public static readonly TimeSpan HeadStart;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.Constants.Duration.LateResult'></a>

## Duration\.LateResult Field

The time after its end during which the result of an expired job is still accepted\.

```csharp
public static readonly TimeSpan LateResult;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.Constants.Duration.Lease'></a>

## Duration\.Lease Field

The time a claim stays valid without a progress message\.

```csharp
public static readonly TimeSpan Lease;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.Constants.Duration.OrphanGrace'></a>

## Duration\.OrphanGrace Field

The time for which the data of an account that no longer exists is kept before it is deleted\.

```csharp
public static readonly TimeSpan OrphanGrace;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.Constants.Duration.RetentionDelay'></a>

## Duration\.RetentionDelay Field

The time from a change that shortens a retention period to its start, in which it can be taken back\.

```csharp
public static readonly TimeSpan RetentionDelay;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.Constants.Duration.StartGrace'></a>

## Duration\.StartGrace Field

The time after a start of the server during which no lease and no interrupted job is ended, so an outage of the server ends nobody's job\.

```csharp
public static readonly TimeSpan StartGrace;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.Constants.FileName'></a>

## FileName Class

The names of the files with a fixed meaning in a package\.

```csharp
public static class FileName
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → FileName
### Fields

<a name='DiGi.Node.Constants.FileName.Manifest'></a>

## FileName\.Manifest Field

The manifest of a package\.

```csharp
public const string Manifest = "manifest.json";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.NodeErrorCode'></a>

## NodeErrorCode Class

The stable codes of the failed answers of the DiGi Node web API\. A code is part of the wire contract: it is added and never renamed\.

```csharp
public static class NodeErrorCode
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeErrorCode
### Fields

<a name='DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable'></a>

## NodeErrorCode\.DatabaseUnavailable Field

The database of the service does not answer, or is not configured \(503\)\.

```csharp
public const string DatabaseUnavailable = "DatabaseUnavailable";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.NodeErrorCode.NodeServiceDisabled'></a>

## NodeErrorCode\.NodeServiceDisabled Field

The node features are switched off, by the kill switch or by a stop of everything \(503\)\.

```csharp
public const string NodeServiceDisabled = "NodeServiceDisabled";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Constants.NodeErrorCode.ReleaseUnreadable'></a>

## NodeErrorCode\.ReleaseUnreadable Field

The description of the current release is present but cannot be read \(503\)\.

```csharp
public const string ReleaseUnreadable = "ReleaseUnreadable";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')