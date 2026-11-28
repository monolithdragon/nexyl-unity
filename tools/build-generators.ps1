<#
.SYNOPSIS
    Builds the Nexyl source generator and copies the DLL into com.nexyl.serialization.

.DESCRIPTION
    Release build of src/Nexyl.Serialization.Generator (netstandard2.0, Roslyn 4.3), then copies the DLL to
    Packages/com.nexyl.serialization/Runtime/Analyzers/. The .meta file next to it is committed and carries the
    RoslynAnalyzer label (D-041); this script never touches it.
    Fails if the DLL contains a machine-specific path.
    -Verify only checks that the committed DLL is identical to a fresh build (nothing is copied).
    Writes artifacts/generators/build.json. Compatible with Windows PowerShell 5.1 and PowerShell 7 (D-037).

.EXAMPLE
    powershell -NoProfile -ExecutionPolicy Bypass -File tools/build-generators.ps1
#>
[CmdletBinding()]
param(
    [switch]$Verify,
    [string]$ArtifactsDir = 'artifacts/generators'
)

Set-StrictMode -Version 2.0
$ErrorActionPreference = 'Stop'
Import-Module (Join-Path $PSScriptRoot 'lib/Nexyl.Tools.psm1') -Force

$root = Get-NexylRepoRoot
$project = Join-Path $root 'src/Nexyl.Serialization.Generator/Nexyl.Serialization.Generator.csproj'
$built = Join-Path $root 'src/Nexyl.Serialization.Generator/bin/Release/netstandard2.0/Nexyl.Serialization.Generator.dll'
$targetDir = Join-Path $root 'Packages/com.nexyl.serialization/Runtime/Analyzers'
$target = Join-Path $targetDir 'Nexyl.Serialization.Generator.dll'
$artifacts = Resolve-NexylPath $ArtifactsDir

function Get-Sha256([string]$path) {
    $sha = [System.Security.Cryptography.SHA256]::Create()
    try {
        $bytes = [System.IO.File]::ReadAllBytes($path)
        return ([BitConverter]::ToString($sha.ComputeHash($bytes)) -replace '-', '').ToLowerInvariant()
    }
    finally { $sha.Dispose() }
}

$ErrorActionPreference = 'Continue'
& dotnet build $project -c Release -nologo -v quiet
$buildExit = $LASTEXITCODE
$ErrorActionPreference = 'Stop'
if ($buildExit -ne 0 -or -not (Test-Path $built)) {
    Write-Host "Generator build FAILED (exit $buildExit)."
    exit 1
}

# No machine-specific path may end up in the shipped DLL (CLAUDE.md 10).
$latin1 = [System.Text.Encoding]::GetEncoding(28591)
$content = $latin1.GetString([System.IO.File]::ReadAllBytes($built))
$unicode = [System.Text.Encoding]::Unicode.GetString([System.IO.File]::ReadAllBytes($built))
$leaks = @()
foreach ($needle in @($root, ($root -replace '\\', '/'), $env:USERPROFILE, $HOME)) {
    if ($needle -and ($content.Contains($needle) -or $unicode.Contains($needle))) { $leaks += $needle }
}
if ($leaks.Count -gt 0) {
    Write-Host "Generator DLL contains machine-specific paths: $($leaks -join ', ')"
    exit 1
}

$builtHash = Get-Sha256 $built
$result = [ordered]@{
    tool          = 'build-generators'
    mode          = $(if ($Verify) { 'verify' } else { 'build' })
    builtSha256   = $builtHash
    packageDll    = 'Packages/com.nexyl.serialization/Runtime/Analyzers/Nexyl.Serialization.Generator.dll'
    packageSha256 = $null
    upToDate      = $false
    success       = $false
    timestampUtc  = [DateTime]::UtcNow.ToString('yyyy-MM-ddTHH:mm:ss.fffZ')
}

if ($Verify) {
    if (Test-Path $target) { $result.packageSha256 = Get-Sha256 $target }
    $result.upToDate = ($result.packageSha256 -eq $builtHash)
    $result.success = $result.upToDate
}
else {
    if (-not (Test-Path $targetDir)) { New-Item -ItemType Directory -Force -Path $targetDir | Out-Null }
    Copy-Item -Force $built $target
    $result.packageSha256 = Get-Sha256 $target
    $result.upToDate = $true
    $result.success = $true
}

Write-NexylJson -Path (Join-Path $artifacts 'build.json') -Value $result
Write-Host ("Generator {0}: sha256={1} package={2} upToDate={3}" -f $result.mode, $builtHash, $result.packageSha256, $result.upToDate)
if ($result.success) { exit 0 }
Write-Host 'The committed generator DLL is out of date. Run tools/build-generators.ps1 and commit the DLL.'
exit 1
