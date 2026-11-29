<#
.SYNOPSIS
    Runs the Unity Test Framework tests of a Unity project in batchmode.

.DESCRIPTION
    Runs EditMode and/or PlayMode tests and writes, per platform:
      artifacts/unity/<platform>-results.xml   NUnit XML from Unity
      artifacts/unity/<platform>.log           Unity log
    and artifacts/unity/summary.json with the totals.
    The exit code is 0 only if every requested platform ran and had no failures.
    -Graphics runs batchmode with a graphics device (no -nographics): needed by tests that open an EditorWindow
    panel, such as the inspector performance tests (D-058 8., K-22).
    Compatible with Windows PowerShell 5.1 and PowerShell 7 (D-037).

.EXAMPLE
    powershell -NoProfile -ExecutionPolicy Bypass -File tools/run-unity-tests.ps1 -Project Sandbox/UnityLatest -Platform All
.EXAMPLE
    powershell -NoProfile -ExecutionPolicy Bypass -File tools/run-unity-tests.ps1 -Platform EditMode -Category Performance -Graphics -ArtifactsDir artifacts/perf
#>
[CmdletBinding()]
param(
    [string]$Project = 'Sandbox/UnityLatest',
    [ValidateSet('EditMode', 'PlayMode', 'All')][string]$Platform = 'All',
    [string]$UnityPath,
    # Passed to -testCategory, e.g. "!Performance" or "Performance".
    [string]$Category = '!Performance',
    [string]$TestFilter,
    [string]$ArtifactsDir = 'artifacts/unity',
    [int]$TimeoutMinutes = 30,
    [switch]$Graphics
)

Set-StrictMode -Version 2.0
$ErrorActionPreference = 'Stop'
Import-Module (Join-Path $PSScriptRoot 'lib/Nexyl.Tools.psm1') -Force

$projectPath = Resolve-NexylPath $Project
$artifacts = Resolve-NexylPath $ArtifactsDir
if (-not (Test-Path $artifacts)) { New-Item -ItemType Directory -Force -Path $artifacts | Out-Null }

$unity = Resolve-NexylUnityPath -UnityPath $UnityPath -ProjectPath $projectPath
$unityVersion = Get-NexylProjectUnityVersion -ProjectPath $projectPath
Assert-NexylProjectNotOpen -ProjectPath $projectPath

if ($Platform -eq 'All') { $platforms = @('EditMode', 'PlayMode') } else { $platforms = @($Platform) }

$runs = @()
$allOk = $true

foreach ($p in $platforms) {
    $name = $p.ToLowerInvariant()
    $xml = Join-Path $artifacts "$name-results.xml"
    $log = Join-Path $artifacts "$name.log"
    if (Test-Path $xml) { Remove-Item -Force $xml }

    $unityArgs = @('-batchmode', '-projectPath', $projectPath, '-runTests', '-testPlatform', $p,
        '-testResults', $xml, '-logFile', $log)
    if (-not $Graphics) { $unityArgs = @('-nographics') + $unityArgs }
    if ($Category) { $unityArgs += @('-testCategory', $Category) }
    if ($TestFilter) { $unityArgs += @('-testFilter', $TestFilter) }

    $watch = [System.Diagnostics.Stopwatch]::StartNew()
    $exitCode = Invoke-NexylUnity -UnityPath $unity -Arguments $unityArgs -TimeoutMinutes $TimeoutMinutes
    $watch.Stop()

    $run = [ordered]@{
        platform        = $p
        exitCode        = $exitCode
        result          = 'Missing'
        total           = 0
        passed          = 0
        failed          = 0
        skipped         = 0
        durationSeconds = [Math]::Round($watch.Elapsed.TotalSeconds, 1)
        failedTests     = @()
        resultsFile     = $xml
        logFile         = $log
    }

    if (Test-Path $xml) {
        [xml]$doc = [System.IO.File]::ReadAllText($xml)
        $tr = $doc.SelectSingleNode('/test-run')
        $run.result = $tr.GetAttribute('result')
        $run.total = [int]$tr.GetAttribute('total')
        $run.passed = [int]$tr.GetAttribute('passed')
        $run.failed = [int]$tr.GetAttribute('failed')
        $run.skipped = [int]$tr.GetAttribute('skipped') + [int]$tr.GetAttribute('inconclusive')
        foreach ($tc in $doc.SelectNodes("//test-case[@result='Failed']")) { $run.failedTests += $tc.GetAttribute('fullname') }
    }

    $issues = Get-NexylUnityLogIssues -LogFile $log
    $run.compilerErrors = $issues.compilerErrors
    $run.compilerWarnings = $issues.compilerWarnings

    $ok = ($exitCode -eq 0) -and (Test-Path $xml) -and ($run.failed -eq 0) -and ($run.total -gt 0)
    if (-not $ok) { $allOk = $false }

    Write-Host ("[{0}] exit={1} result={2} total={3} passed={4} failed={5} skipped={6} ({7}s)" -f `
            $p, $exitCode, $run.result, $run.total, $run.passed, $run.failed, $run.skipped, $run.durationSeconds)
    foreach ($f in $run.failedTests) { Write-Host "  FAILED: $f" }
    foreach ($e in $issues.compilerErrors) { Write-Host "  COMPILER ERROR: $e" }
    if (-not (Test-Path $xml)) { Write-Host "  No results file was written. See $log" }

    $runs += $run
}

$summary = [ordered]@{
    tool         = 'run-unity-tests'
    project      = $Project
    unityVersion = $unityVersion
    category     = $Category
    graphics     = [bool]$Graphics
    success      = $allOk
    timestampUtc = [DateTime]::UtcNow.ToString('yyyy-MM-ddTHH:mm:ss.fffZ')
    runs         = $runs
}
Write-NexylJson -Path (Join-Path $artifacts 'summary.json') -Value $summary

if ($allOk) { Write-Host 'Unity tests: PASSED'; exit 0 }
Write-Host 'Unity tests: FAILED'
exit 1
