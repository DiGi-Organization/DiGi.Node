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