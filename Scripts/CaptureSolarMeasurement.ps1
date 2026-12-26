<#
.SYNOPSIS
    Captures buildings and weather of a county part for DiGi.Node.SolarMeasurement, with read-only requests to the deployed API.

.DESCRIPTION
    Takes whole tiles of 250 m, spread evenly over the county part, until about -BuildingCount buildings are reached, and keeps
    the answers of the API as they come. One request after the other, GETs only, no key. DiGi.Test/DiGi.Node.SolarMeasurement
    makes the set from these files ("prepare") that every machine solves (DiGi-Organization/DiGi.Node#15).

    The surroundings reach 200 m beyond the outermost centroid of a tile: the largest radius (100 m) and room for the size of
    the buildings. A building near a very large one can miss a neighbour the server would find. That does not matter here,
    because every machine solves the same files.

    The files hold building data. They stay in the git-ignored 'user files' and are never committed or attached to an issue.

    Needs PowerShell 7.4. Exit codes: 0 captured, 1 the API refused or did not answer, 2 refused before sending.

.PARAMETER CountyId
    The id of the county part (not the county code), for example 78249.

.PARAMETER BuildingCount
    About how many buildings to take. Whole tiles are taken as they come, so a small number can be missed by far.

.PARAMETER Directory
    The folder of the measurement. The answers go into its folder 'captured', which must not hold a finished capture.

.PARAMETER HostUri
    The API.

.EXAMPLE
    pwsh -NoProfile -ExecutionPolicy Bypass -File ".\CaptureSolarMeasurement.ps1" -CountyId 78249 -BuildingCount 1000
#>
#Requires -Version 7.4
param (
    [Parameter(Mandatory)][ValidateRange(1, [int]::MaxValue)][int]$CountyId,
    [ValidateRange(1, [int]::MaxValue)][int]$BuildingCount = 1000,
    [string]$Directory = "$PSScriptRoot\..\..\DiGi.Test\user files\Node_SolarMeasurement",
    [string]$HostUri = "https://api.digiproject.uk"
)

$ErrorActionPreference = "Stop"

$tileSize = 250
$radius_Max = 100
$referenceCountMax = 40 # In one request, so that its address stays short.

$directory_Captured = Join-Path $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Directory) "captured"
$path_Capture = Join-Path $directory_Captured "capture.json"
if (Test-Path -LiteralPath $path_Capture) {
    [Console]::Error.WriteLine("$path_Capture exists. Delete that folder, or name another one with -Directory.")
    exit 2
}

$httpClientHandler = [System.Net.Http.HttpClientHandler]::new()
$httpClientHandler.AutomaticDecompression = [System.Net.DecompressionMethods]::All
$httpClient = [System.Net.Http.HttpClient]::new($httpClientHandler)
$httpClient.Timeout = [TimeSpan]::FromMinutes(2)

# The text of an answer, or $null for 204 and 404, which say that there is nothing. Another failure is tried twice more.
function Get-Text {
    param([string]$Path)

    for ($attempt = 1; ; $attempt++) {
        $failure = ""
        try {
            $response = $httpClient.GetAsync("$($HostUri.TrimEnd('/'))/$Path").GetAwaiter().GetResult()
            $status = [int]$response.StatusCode
            if ($status -in @(204, 404)) {
                return $null
            }

            if ($status -eq 200) {
                return $response.Content.ReadAsStringAsync().GetAwaiter().GetResult()
            }

            $failure = "HTTP $status"
        }
        catch {
            $failure = $_.Exception.GetBaseException().Message
        }

        if ($attempt -eq 3) {
            throw "GET $($Path.Split('?')[0]) failed: $failure"
        }

        Start-Sleep -Seconds (5 * $attempt)
    }
}

function Save-Text {
    param([string]$Name, [string]$Text)

    [System.IO.File]::WriteAllText((Join-Path $directory_Captured $Name), $Text)
}

try {
    $null = New-Item -ItemType Directory -Force -Path $directory_Captured

    # --- The tiles, in the order the solve of a county part walks them: by Y, then by X, references in ordinal order ---
    $text = Get-Text "gis/building2d/centroidsbycountyid?countyid=$CountyId"
    if (-not $text) {
        throw "The county part $CountyId has no buildings."
    }

    $centroids = $text | ConvertFrom-Json
    $xs = $centroids.X
    $ys = $centroids.Y
    $seen = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::Ordinal)
    $tiles = [System.Collections.Generic.Dictionary[string, object]]::new()
    for ($i = 0; $i -lt $centroids.References.Count; $i++) {
        $reference = $centroids.References[$i]
        if ([string]::IsNullOrWhiteSpace($reference) -or -not $seen.Add($reference)) {
            continue
        }

        $x = [long][Math]::Floor($xs[$i] / $tileSize)
        $y = [long][Math]::Floor($ys[$i] / $tileSize)
        if (-not $tiles.ContainsKey("$x $y")) {
            $tiles["$x $y"] = [PSCustomObject]@{ X = $x; Y = $y; Buildings = [System.Collections.Generic.List[object]]::new() }
        }

        $tiles["$x $y"].Buildings.Add([PSCustomObject]@{ Reference = $reference; X = $xs[$i]; Y = $ys[$i] })
    }

    $tiles_Sorted = @($tiles.Values | Sort-Object Y, X)

    # --- Whole tiles at an even stride. The number of buildings is taken as it comes: choosing the stride by it would prefer sparse tiles ---
    $count = [Math]::Max(1, [Math]::Min($tiles_Sorted.Count, [Math]::Ceiling($BuildingCount * $tiles_Sorted.Count / $seen.Count)))
    $indexes = @(for ($i = 0; $i -lt $count; $i++) { [int][Math]::Floor(($i + 0.5) * $tiles_Sorted.Count / $count) })

    $locations = Get-Text "gis/epwfile/locations"
    if (-not $locations) {
        throw "The API has no weather stations."
    }

    $locations = $locations | ConvertFrom-Json

    # --- The models of each tile and around it ---
    $captureTiles = @()
    $count_Building = 0
    $count_Model = 0
    $ePWFileIds = [System.Collections.Generic.HashSet[int]]::new()
    foreach ($index in $indexes) {
        $buildings = $tiles_Sorted[$index].Buildings
        $references = [string[]]@($buildings.Reference)
        [Array]::Sort($references, [System.StringComparer]::Ordinal)

        $x = ($buildings.X | Measure-Object -Average).Average
        $y = ($buildings.Y | Measure-Object -Average).Average
        $distance = ($buildings | ForEach-Object { [Math]::Sqrt([Math]::Pow($_.X - $x, 2) + [Math]::Pow($_.Y - $y, 2)) } | Measure-Object -Maximum).Maximum
        $ePWFileId = [int]($locations | Sort-Object { [Math]::Pow($_.X - $x, 2) + [Math]::Pow($_.Y - $y, 2) } | Select-Object -First 1).Id
        $null = $ePWFileIds.Add($ePWFileId)

        $prefix = "tile_{0:D5}" -f $index
        $fileNames_Receiver = @()
        $count_Model_Tile = 0
        for ($i = 0; $i -lt $references.Count; $i += $referenceCountMax) {
            $query = ($references[$i..([Math]::Min($references.Count, $i + $referenceCountMax) - 1)] | ForEach-Object { "references=" + [System.Uri]::EscapeDataString($_) }) -join "&"
            $text = Get-Text "gis/buildingmodel/itemsbyreferences?$query&countyid=$CountyId"
            if ($text) {
                $name = "${prefix}_receivers_$([int]($i / $referenceCountMax)).json"
                Save-Text $name $text
                $fileNames_Receiver += $name
                $jsonDocument = [System.Text.Json.JsonDocument]::Parse($text)
                $count_Model_Tile += $jsonDocument.RootElement.GetArrayLength()
                $jsonDocument.Dispose()
            }
        }

        $text = Get-Text "gis/buildingmodel/itemsbycircle?x=$x&y=$y&radius=$($distance + $radius_Max + 100)&tolerance=0.001"
        if (-not $text -or $count_Model_Tile -eq 0) {
            Write-Host "Tile ${index}: none of its $($references.Count) buildings has a model, left out."
            continue
        }

        Save-Text "${prefix}_context.json" $text
        $captureTiles += [ordered]@{ Index = $index; EPWFileId = $ePWFileId; References = $references; FileNames_Receiver = $fileNames_Receiver; FileName_Context = "${prefix}_context.json" }
        $count_Building += $references.Count
        $count_Model += $count_Model_Tile
        Write-Host "Tile ${index}: $($references.Count) buildings, $count_Model_Tile with a model."
    }

    foreach ($ePWFileId in $ePWFileIds) {
        $text = Get-Text "gis/epwfile/itembyid?id=$ePWFileId"
        if (-not $text) {
            throw "The weather file $ePWFileId is missing."
        }

        Save-Text "epw_$ePWFileId.json" $text
    }

    if ($captureTiles.Count -eq 0) {
        throw "No chosen tile has a building model."
    }

    # Last, so a capture that was stopped is not taken for a finished one.
    Save-Text "capture.json" (ConvertTo-Json ([ordered]@{ CountyId = $CountyId; Radius_Max = $radius_Max; Tiles = @($captureTiles) }) -Depth 5)
    Write-Host "$count_Building buildings, $count_Model with a model, in $($captureTiles.Count) of $($tiles_Sorted.Count) tiles, in $directory_Captured."
    if ($count_Model -lt $count_Building) {
        Write-Warning "$($count_Building - $count_Model) buildings have no model. They are not solved, so the sample is smaller."
    }

    exit 0
}
catch {
    [Console]::Error.WriteLine($_.Exception.Message)
    exit 1
}
finally {
    $httpClient.Dispose()
}
