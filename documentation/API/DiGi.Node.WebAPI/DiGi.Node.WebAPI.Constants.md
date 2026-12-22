#### [DiGi\.Node\.WebAPI](DiGi.Node.WebAPI.Overview.md 'DiGi\.Node\.WebAPI\.Overview')

## DiGi\.Node\.WebAPI\.Constants Namespace
### Classes

<a name='DiGi.Node.WebAPI.Constants.Default'></a>

## Default Class

The fixed values of the DiGi Node web API\.

```csharp
public static class Default
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Default
### Fields

<a name='DiGi.Node.WebAPI.Constants.Default.ManifestMaximumBytes'></a>

## Default\.ManifestMaximumBytes Field

The most bytes of `manifest.json` the operator route reads out of a package before it checks its signature\.

```csharp
public const int ManifestMaximumBytes = 1048576;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.WebAPI.Constants.Default.ReasonMaximumLength'></a>

## Default\.ReasonMaximumLength Field

The most characters of the reason of an operator action\.

```csharp
public const int ReasonMaximumLength = 500;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.WebAPI.Constants.Default.RetryAfterSeconds'></a>

## Default\.RetryAfterSeconds Field

The number of seconds a caller is asked to wait after a 503\.

```csharp
public const int RetryAfterSeconds = 30;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.WebAPI.Constants.Default.RuntimeApiMaximum'></a>

## Default\.RuntimeApiMaximum Field

The highest `runtimeApi` a package published through the operator route may state: the highest version of the runtime surface the workers support\. It rises together with `DiGi.Node.Runtime`\.

```csharp
public const int RuntimeApiMaximum = 1;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.WebAPI.Constants.FileName'></a>

## FileName Class

The names of the files the DiGi Node web API reads\.

```csharp
public static class FileName
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → FileName
### Fields

<a name='DiGi.Node.WebAPI.Constants.FileName.KeyList'></a>

## FileName\.KeyList Field

The signed list of server keys, in the folder of the releases\.

```csharp
public const string KeyList = "keylist.json";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.WebAPI.Constants.FileName.NodeAdminConfiguration'></a>

## FileName\.NodeAdminConfiguration Field

The key of the operator routes, beside the extension\.

```csharp
public const string NodeAdminConfiguration = "NodeAdmin.json";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.WebAPI.Constants.FileName.NodeConfiguration'></a>

## FileName\.NodeConfiguration Field

The settings of the service, beside the extension\.

```csharp
public const string NodeConfiguration = "Node.json";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.WebAPI.Constants.FileName.NodeRelease'></a>

## FileName\.NodeRelease Field

The description of the current installer, in the folder of the releases\.

```csharp
public const string NodeRelease = "release.json";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')