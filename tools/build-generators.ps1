<#
.SYNOPSIS
    Builds the Nexyl source generators and copies each DLL into its package.

.DESCRIPTION
    Release build of every generator (netstandard2.0, Roslyn 4.3), then copies the DLL to
    Packages/<package>/Runtime/Analyzers/:
      src/Nexyl.Serialization.Generator -> com.nexyl.serialization (D-041)
      src/Nexyl.Inspector.Generator     -> com.nexyl.inspector (D-058, D-059)
    The .meta file next to each DLL is committed and carries the RoslynAnalyzer label (D-041); this script never
    touches it. Fails if a DLL contains a machine-specific path.
    -Verify only checks that every committed DLL is identical to a fresh build (nothing is copied).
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
$artifacts = Resolve-NexylPath $ArtifactsDir
$generators = @(
    @{ name = 'Nexyl.Serialization.Generator'; package = 'com.nexyl.serialization' },
    @{ name = 'Nexyl.Inspector.Generator'; package = 'com.nexyl.inspector' }
)

function Get-Sha256([string]$path) {
    $sha = [System.Security.Cryptography.SHA256]::Create()
    try {
        $bytes = [System.IO.File]::ReadAllBytes($path)
        return ([BitConverter]::ToString($sha.ComputeHash($bytes)) -replace '-', '').ToLowerInvariant()
    }
    finally { $sha.Dispose() }
}

$results = @()
$allOk = $true
foreach ($g in $generators) {
    $name = $g.name
    $project = Join-Path $root "src/$name/$name.csproj"
    $built = Join-Path $root "src/$name/bin/Release/netstandard2.0/$name.dll"
    $relativeTarget = "Packages/$($g.package)/Runtime/Analyzers/$name.dll"
    $target = Join-Path $root $relativeTarget
    $targetDir = Split-Path -Parent $target

    $ErrorActionPreference = 'Continue'
    & dotnet build $project -c Release -nologo -v quiet
    $buildExit = $LASTEXITCODE
    $ErrorActionPreference = 'Stop'
    if ($buildExit -ne 0 -or -not (Test-Path $built)) {
        Write-Host "Generator build FAILED: $name (exit $buildExit)."
        exit 1
    }

    # No machine-specific path may end up in a shipped DLL (CLAUDE.md 10).
    $latin1 = [System.Text.Encoding]::GetEncoding(28591)
    $content = $latin1.GetString([System.IO.File]::ReadAllBytes($built))
    $unicode = [System.Text.Encoding]::Unicode.GetString([System.IO.File]::ReadAllBytes($built))
    $leaks = @()
    foreach ($needle in @($root, ($root -replace '\\', '/'), $env:USERPROFILE, $HOME)) {
        if ($needle -and ($content.Contains($needle) -or $unicode.Contains($needle))) { $leaks += $needle }
    }
    if ($leaks.Count -gt 0) {
        Write-Host "Generator DLL $name contains machine-specific paths: $($leaks -join ', ')"
        exit 1
    }

    $builtHash = Get-Sha256 $built
    $r = [ordered]@{
        generator     = $name
        builtSha256   = $builtHash
        packageDll    = $relativeTarget
        packageSha256 = $null
        upToDate      = $false
    }
    if ($Verify) {
        if (Test-Path $target) { $r.packageSha256 = Get-Sha256 $target }
        $r.upToDate = ($r.packageSha256 -eq $builtHash)
    }
    else {
        if (-not (Test-Path $targetDir)) { New-Item -ItemType Directory -Force -Path $targetDir | Out-Null }
        Copy-Item -Force $built $target
        $r.packageSha256 = Get-Sha256 $target
        $r.upToDate = $true
    }
    if (-not $r.upToDate) { $allOk = $false }
    $results += $r
    Write-Host ("Generator {0} {1}: sha256={2} package={3} upToDate={4}" -f $name, $(if ($Verify) { 'verify' } else { 'build' }), $builtHash, $r.packageSha256, $r.upToDate)
}

$result = [ordered]@{
    tool         = 'build-generators'
    mode         = $(if ($Verify) { 'verify' } else { 'build' })
    generators   = $results
    success      = $allOk
    timestampUtc = [DateTime]::UtcNow.ToString('yyyy-MM-ddTHH:mm:ss.fffZ')
}
Write-NexylJson -Path (Join-Path $artifacts 'build.json') -Value $result
if ($allOk) { exit 0 }
Write-Host 'A committed generator DLL is out of date. Run tools/build-generators.ps1 and commit the DLL.'
exit 1
