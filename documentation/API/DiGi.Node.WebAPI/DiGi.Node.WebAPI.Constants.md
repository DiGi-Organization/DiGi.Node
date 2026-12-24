#### [DiGi\.Node\.WebAPI](DiGi.Node.WebAPI.Overview.md 'DiGi\.Node\.WebAPI\.Overview')

## DiGi\.Node\.WebAPI\.Constants Namespace
### Classes

<a name='DiGi.Node.WebAPI.Constants.BuildingTiles'></a>

## BuildingTiles Class

What the steps `server.gis.buildingtiles` and `server.gis.epw` may be asked for \(11 §2\)\. The defaults are those of the package `digi.solar.buildingradiation`\.

```csharp
public static class BuildingTiles
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → BuildingTiles
### Fields

<a name='DiGi.Node.WebAPI.Constants.BuildingTiles.CountyParts'></a>

## BuildingTiles\.CountyParts Field

The most county parts of one step\.

```csharp
public const int CountyParts = 50;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.WebAPI.Constants.BuildingTiles.DefaultReceiverCount'></a>

## BuildingTiles\.DefaultReceiverCount Field

The most faces a building may have to be solved when nothing else is asked for\.

```csharp
public const int DefaultReceiverCount = 400;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.WebAPI.Constants.BuildingTiles.DefaultTileSize'></a>

## BuildingTiles\.DefaultTileSize Field

The edge of a tile in m when nothing else is asked for\.

```csharp
public const int DefaultTileSize = 250;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.WebAPI.Constants.BuildingTiles.MaxTileSize'></a>

## BuildingTiles\.MaxTileSize Field

The largest edge of a tile in m\.

```csharp
public const int MaxTileSize = 1000;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.WebAPI.Constants.BuildingTiles.MinTileSize'></a>

## BuildingTiles\.MinTileSize Field

The smallest edge of a tile in m\.

```csharp
public const int MinTileSize = 50;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.WebAPI.Constants.BuildingTiles.Radii'></a>

## BuildingTiles\.Radii Field

The most neighbour radii of one step\.

```csharp
public const int Radii = 10;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.WebAPI.Constants.BuildingTiles.Radius'></a>

## BuildingTiles\.Radius Field

The largest neighbour radius in m\.

```csharp
public const int Radius = 500;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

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

<a name='DiGi.Node.WebAPI.Constants.DirectoryName'></a>

## DirectoryName Class

The names of the folders the service makes\.

```csharp
public static class DirectoryName
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → DirectoryName
### Fields

<a name='DiGi.Node.WebAPI.Constants.DirectoryName.SplitPrefix'></a>

## DirectoryName\.SplitPrefix Field

The beginning of the name of a folder, beside those of the uploads, in which a collection is taken apart\.

```csharp
public const string SplitPrefix = "split-";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.WebAPI.Constants.DirectoryName.Uploads'></a>

## DirectoryName\.Uploads Field

The folder of the unfinished uploads inside the folder of the artifacts\. The folders beside it have two hexadecimal digits, so the names never meet\.

```csharp
public const string Uploads = "uploads";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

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

<a name='DiGi.Node.WebAPI.Constants.ServerUpload'></a>

## ServerUpload Class

What a user may upload \(`server.upload`, 18 §7\)\. Everything else is refused\.

```csharp
public static class ServerUpload
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → ServerUpload
### Fields

<a name='DiGi.Node.WebAPI.Constants.ServerUpload.MediaTypes'></a>

## ServerUpload\.MediaTypes Field

The media types an uploaded file may have\.

```csharp
public static readonly string[] MediaTypes;
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

<a name='DiGi.Node.WebAPI.Constants.ServerUpload.TypeNames'></a>

## ServerUpload\.TypeNames Field

The full names of the types an uploaded object may have\.

```csharp
public static readonly string[] TypeNames;
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')