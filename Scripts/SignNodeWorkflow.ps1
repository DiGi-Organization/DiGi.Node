<#
.SYNOPSIS
    Signs a system workflow of DiGi Node. Nothing is uploaded.

.DESCRIPTION
    For the owner, by hand (DiGi.Node D7, 18 §5.1). Connect the drive with the release key only for this step.

    Signed are the exact bytes of the definition, for the purpose of a workflow. The definition is not changed; the result
    is written beside it as <definition>.signed.json, only after it was read back the way the server reads it. That file
    goes into the folder WorkflowsDirectory of the server's Node.json.

    Whether the steps fit their packages is checked by the server: a definition that does not fit is logged and left out.

    Refused is a key that DiGi.Node.UI does not trust. Needs PowerShell 7.4. Exit codes: 0 signed, 1 failed, 2 refused.

.PARAMETER Definition
    The definition, for example ..\files\workflows\solar.buildingradiation.json.

.PARAMETER KeyFile
    The key on the drive, for example E:\key-1.pem. A key whose name starts with "trial-" is for a test server only.

.PARAMETER Passphrase
    Only for a trial key. The passphrase of a release key is always asked for.

.EXAMPLE
    pwsh -NoProfile -ExecutionPolicy Bypass -File ".\SignNodeWorkflow.ps1" -Definition "..\files\workflows\solar.buildingradiation.json" -KeyFile "E:\key-1.pem"
#>
#Requires -Version 7.4
param (
    [Parameter(Mandatory)][string]$Definition,
    [Parameter(Mandatory)][string]$KeyFile,
    [securestring]$Passphrase
)

$ErrorActionPreference = "Stop"

$directory_Assemblies = Join-Path (Resolve-Path "$PSScriptRoot\..\..").Path "DiGi.Node.UI\bin"
$key = $null

class RefusedException : System.Exception {
    RefusedException([string]$message) : base($message) { }
}

try {
    foreach ($path in @($Definition, $KeyFile)) {
        if (-not (Test-Path -LiteralPath $path -PathType Leaf)) {
            throw [RefusedException]::new("There is no file $path.")
        }
    }

    $Definition = (Resolve-Path -LiteralPath $Definition).ProviderPath
    if ($Definition.EndsWith(".signed.json", [System.StringComparison]::OrdinalIgnoreCase)) {
        throw [RefusedException]::new("This file is signed already. Name the definition.")
    }

    $keyId = [System.IO.Path]::GetFileNameWithoutExtension($KeyFile)
    $isTrial = $keyId.StartsWith("trial-", [System.StringComparison]::Ordinal)
    if ($Passphrase -and -not $isTrial) {
        throw [RefusedException]::new("The passphrase of a release key is typed, never passed on.")
    }

    if ([System.AppDomain]::CurrentDomain.GetAssemblies() | Where-Object { $_.GetName().Name -ceq "DiGi.Node" }) {
        throw [RefusedException]::new("This PowerShell has DiGi Node loaded from a run before. Start the script in a new one, as in the example.")
    }

    foreach ($name in @("DiGi.Core", "DiGi.Node", "DiGi.Node.UI")) {
        [void][System.Reflection.Assembly]::LoadFrom((Join-Path $directory_Assemblies "$name.dll"))
    }

    # Read once, so what is shown is what is signed.
    $bytes = [System.IO.File]::ReadAllBytes($Definition)
    try {
        $nodeWorkflow = [DiGi.Node.Classes.NodeWorkflow]::new([System.Text.Json.Nodes.JsonNode]::Parse([System.Text.Encoding]::UTF8.GetString($bytes)))
    }
    catch {
        throw [RefusedException]::new("$Definition is no workflow definition.")
    }

    if (-not $nodeWorkflow.Name -or -not $nodeWorkflow.Version -or @($nodeWorkflow.Steps).Count -eq 0) {
        throw [RefusedException]::new("The workflow has no name, version or steps.")
    }

    Write-Host "Signing the workflow $($nodeWorkflow.Name) $($nodeWorkflow.Version) with key $keyId. Its steps:"
    foreach ($nodeWorkflowStep in $nodeWorkflow.Steps) {
        Write-Host "  $($nodeWorkflowStep.Id): $($nodeWorkflowStep.PackageName) $($nodeWorkflowStep.PackageVersion)"
    }

    if (-not $Passphrase) {
        $Passphrase = Read-Host "Passphrase of $keyId" -AsSecureString
    }

    $key = [System.Security.Cryptography.ECDsa]::Create()
    try {
        $key.ImportFromEncryptedPem([System.IO.File]::ReadAllText($KeyFile).ToCharArray(), [System.Net.NetworkCredential]::new("", $Passphrase).Password.ToCharArray())
    }
    catch {
        throw [RefusedException]::new("The key could not be opened. Is the passphrase right?")
    }

    $packageKey = [DiGi.Node.Classes.PackageKey]::new($keyId, [System.Convert]::ToBase64String($key.ExportSubjectPublicKeyInfo()))
    if (-not $isTrial -and -not ([DiGi.Node.UI.Query]::ReleasePackageKeys() | Where-Object { $_.KeyId -ceq $packageKey.KeyId -and $_.PublicKey -ceq $packageKey.PublicKey })) {
        throw [RefusedException]::new("DiGi Node does not trust this key.")
    }

    $purpose = [DiGi.Node.Constants.SignaturePurpose]::Workflow
    $value = [System.Convert]::ToBase64String($key.SignData([DiGi.Node.Query]::PurposeSignatureBytes($purpose, $bytes), [System.Security.Cryptography.HashAlgorithmName]::SHA256))
    $key.Dispose()
    $key = $null

    $signedContent = [DiGi.Node.Classes.NodeSignedContent]::new([System.Convert]::ToBase64String($bytes), [DiGi.Node.Classes.PackageSignature]::new([DiGi.Node.Enums.NodeSignatureAlgorithm]::EcdsaP256Sha256, $keyId, $value))

    # From here on what the server does: only the text of the file and the key.
    $text = [DiGi.Core.Convert]::ToSystem_String($signedContent)
    $signedContent_Read = [DiGi.Node.Classes.NodeSignedContent]::new([System.Text.Json.Nodes.JsonNode]::Parse($text))
    [DiGi.Node.Classes.NodeWorkflow]$nodeWorkflow_Read = $null
    $isRead = [DiGi.Node.Query]::TryGetSignedContent[DiGi.Node.Classes.NodeWorkflow]($signedContent_Read, $purpose, [DiGi.Node.Classes.PackageKey[]]@($packageKey), [ref]$nodeWorkflow_Read)
    if (-not $isRead) {
        throw [RefusedException]::new("The server would refuse it: the signature is not valid or the definition cannot be read.")
    }

    $path_Signed = [System.IO.Path]::ChangeExtension($Definition, ".signed.json")
    [System.IO.File]::WriteAllText("$path_Signed.new", $text, [System.Text.UTF8Encoding]::new($false))
    [System.IO.File]::Move("$path_Signed.new", $path_Signed, $true)

    Write-Host "Signed: $path_Signed" -ForegroundColor Green
    if ($isTrial) {
        Write-Host "Public half: $keyId|$($packageKey.PublicKey)"
    }
    else {
        Write-Host "Remove the drive now." -ForegroundColor Yellow
    }

    exit 0
}
catch [RefusedException] {
    Write-Host "Not signed. $($_.Exception.Message)" -ForegroundColor Red
    exit 2
}
catch {
    Write-Host "Not signed. $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}
finally {
    if ($key) {
        $key.Dispose()
    }
}
