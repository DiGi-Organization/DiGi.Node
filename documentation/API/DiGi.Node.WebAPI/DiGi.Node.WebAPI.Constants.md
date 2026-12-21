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

<a name='DiGi.Node.WebAPI.Constants.Default.RetryAfterSeconds'></a>

## Default\.RetryAfterSeconds Field

The number of seconds a caller is asked to wait after a 503\.

```csharp
public const int RetryAfterSeconds = 30;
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