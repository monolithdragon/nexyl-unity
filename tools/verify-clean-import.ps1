<#
.SYNOPSIS
    P02 criterion 1: fresh clone -> open the sandbox -> 0 errors and 0 warnings.

.DESCRIPTION
    Clones the committed state of this repository (HEAD) into a temporary folder, opens the sandbox there in
    batchmode (a full first import with no Library/), and scans the log for:
      - compiler errors and warnings
      - Console errors, warnings and exceptions (detected from their managed stack trace)
    It also reports whether the import changed any tracked file in the clone.
    Native Unity messages without a managed stack trace are not detected; check the Console by hand when in doubt.
    Writes artifacts/verify/clean-import.log and clean-import.json.
    Compatible with Windows PowerShell 5.1 and PowerShell 7 (D-037).
#>
[CmdletBinding()]
param(
    [string]$Project = 'Sandbox/UnityLatest',
    [string]$UnityPath,
    [string]$ArtifactsDir = 'artifacts/verify',
    [switch]$KeepClone
)

Set-StrictMode -Version 2.0
$ErrorActionPreference = 'Stop'
Import-Module (Join-Path $PSScriptRoot 'lib/Nexyl.Tools.psm1') -Force

$root = Get-NexylRepoRoot
$artifacts = Resolve-NexylPath $ArtifactsDir
$log = Join-Path $artifacts 'clean-import.log'
$clone = Join-Path ([System.IO.Path]::GetTempPath()) ('nexyl-clean-' + [Guid]::NewGuid().ToString('N').Substring(0, 8))
if (-not (Test-Path $artifacts)) { New-Item -ItemType Directory -Force -Path $artifacts | Out-Null }

$ErrorActionPreference = 'Continue'
$head = (& git -C $root rev-parse --short HEAD) | Select-Object -First 1
& git clone --quiet $root $clone 2>&1 | Out-Null
$cloneExit = $LASTEXITCODE
$ErrorActionPreference = 'Stop'
if ($cloneExit -ne 0) { throw "git clone failed ($cloneExit)." }

$projectPath = Join-Path $clone $Project
$unity = Resolve-NexylUnityPath -UnityPath $UnityPath -ProjectPath $projectPath

$result = [ordered]@{
    tool              = 'verify-clean-import'
    commit            = "$head"
    unityVersion      = (Get-NexylProjectUnityVersion -ProjectPath $projectPath)
    exitCode          = $null
    importSeconds     = $null
    compilerErrors    = @()
    compilerWarnings  = @()
    consoleErrors     = 0
    consoleWarnings   = 0
    exceptions        = 0
    changedFiles      = @()
    success           = $false
    timestampUtc      = [DateTime]::UtcNow.ToString('yyyy-MM-ddTHH:mm:ss.fffZ')
}

try {
    $watch = [System.Diagnostics.Stopwatch]::StartNew()
    $result.exitCode = Invoke-NexylUnity -UnityPath $unity -Arguments @(
        '-batchmode', '-quit', '-nographics', '-projectPath', $projectPath, '-logFile', $log)
    $watch.Stop()
    $result.importSeconds = [Math]::Round($watch.Elapsed.TotalSeconds, 1)

    $issues = Get-NexylUnityLogIssues -LogFile $log
    $result.compilerErrors = $issues.compilerErrors
    $result.compilerWarnings = $issues.compilerWarnings
    $result.consoleErrors = $issues.consoleErrors
    $result.consoleWarnings = $issues.consoleWarnings
    $result.exceptions = $issues.exceptions

    $ErrorActionPreference = 'Continue'
    $result.changedFiles = @(& git -C $clone status --porcelain | ForEach-Object { "$_" })
    $ErrorActionPreference = 'Stop'
}
finally {
    if (-not $KeepClone -and (Test-Path $clone)) { Remove-Item -Recurse -Force $clone -ErrorAction SilentlyContinue }
}

$result.success = ($result.exitCode -eq 0) -and (@($result.compilerErrors).Count -eq 0) -and (@($result.compilerWarnings).Count -eq 0) `
    -and ($result.consoleErrors -eq 0) -and ($result.consoleWarnings -eq 0) -and ($result.exceptions -eq 0)
Write-NexylJson -Path (Join-Path $artifacts 'clean-import.json') -Value $result

Write-Host ("commit={0} unity={1} exit={2} import={3}s" -f $result.commit, $result.unityVersion, $result.exitCode, $result.importSeconds)
Write-Host ("compilerErrors={0} compilerWarnings={1} consoleErrors={2} consoleWarnings={3} exceptions={4}" -f `
        @($result.compilerErrors).Count, @($result.compilerWarnings).Count, $result.consoleErrors, $result.consoleWarnings, $result.exceptions)
foreach ($e in @($result.compilerErrors) + @($result.compilerWarnings)) { Write-Host "  $e" }
if (@($result.changedFiles).Count -gt 0) { Write-Host "Files changed by the import (informational):"; foreach ($f in $result.changedFiles) { Write-Host "  $f" } }
if ($result.success) { Write-Host 'Clean import: PASSED'; exit 0 }
Write-Host 'Clean import: FAILED'
exit 1
