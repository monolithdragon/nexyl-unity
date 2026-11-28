<#
.SYNOPSIS
    P03-T05 spike: optional Pipeline adapter with Version Defines + Define Constraints (A-16, U-08).

.DESCRIPTION
    Throwaway. Three opens of Spikes/p03-pipeline/Project, each with a different manifest:
      A  no com.unity.pipeline            -> adapter must be skipped, 0 errors / 0 warnings
      B  com.unity.pipeline -PipelineVersion (1.0.1) -> adapter compiles, the [CliCommand] is discovered and runs
      C  com.unity.pipeline -OldVersion (0.10.0-exp.1) -> below the versionDefines expression, adapter skipped
    The committed manifest (variant A) is restored at the end. Output: artifacts/spikes/pipeline/<variant>/.
    Windows PowerShell 5.1 and PowerShell 7 (D-037).
#>
[CmdletBinding()]
param(
    [string]$PipelineVersion = '1.0.1',
    [string]$OldVersion = '0.10.0-exp.1'
)

Set-StrictMode -Version 2.0
$ErrorActionPreference = 'Stop'
$repo = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
Import-Module (Join-Path $repo 'tools/lib/Nexyl.Tools.psm1') -Force

$project = Join-Path $repo 'Spikes/p03-pipeline/Project'
$artifacts = Join-Path $repo 'artifacts/spikes/pipeline'
if (Test-Path $artifacts) { Remove-Item -Recurse -Force $artifacts }
$unity = Resolve-NexylUnityPath -ProjectPath $project
Assert-NexylProjectNotOpen -ProjectPath $project
$manifestPath = Join-Path $project 'Packages/manifest.json'
$lockPath = Join-Path $project 'Packages/packages-lock.json'
$original = [IO.File]::ReadAllText($manifestPath)

function Invoke-Variant([string]$Name, [string]$Version, [string]$Method) {
    $out = Join-Path $artifacts $Name
    New-Item -ItemType Directory -Force -Path $out | Out-Null
    $env:NEXYL_SPIKE_OUT = $out
    $manifest = $original
    if ($Version) { $manifest = $original -replace '"dependencies": \{', ('"dependencies": {' + "`n    `"com.unity.pipeline`": `"$Version`",") }
    Write-NexylUtf8File -Path $manifestPath -Text $manifest
    if (Test-Path $lockPath) { Remove-Item -Force $lockPath }
    $log = Join-Path $out 'editor.log'
    $exit = Invoke-NexylUnity -UnityPath $unity -TimeoutMinutes 30 -Arguments @('-batchmode', '-quit', '-nographics', '-projectPath', $project, '-logFile', $log, '-executeMethod', $Method)
    $issues = Get-NexylUnityLogIssues -LogFile $log
    $spikeErrors = @($issues.compilerErrors | Where-Object { $_ -match 'Spike\.Pipeline' })
    $spikeWarnings = @($issues.compilerWarnings | Where-Object { $_ -match 'Spike\.Pipeline' })
    $r = [ordered]@{ variant = $Name; pipeline = $Version; exit = $exit; spikeErrors = $spikeErrors; spikeWarnings = $spikeWarnings;
        allCompilerErrors = $issues.compilerErrors.Count; allCompilerWarnings = $issues.compilerWarnings.Count; consoleErrors = $issues.consoleErrors; consoleWarnings = $issues.consoleWarnings }
    foreach ($f in @('report.json', 'probe.json')) {
        $p = Join-Path $out $f
        if (Test-Path $p) { $r[$f] = (Get-Content -Raw $p | ConvertFrom-Json) }
    }
    Write-NexylJson -Path (Join-Path $out 'result.json') -Value $r
    Write-Host "[$Name] pipeline=$Version exit=$exit errors=$($issues.compilerErrors.Count) warnings=$($issues.compilerWarnings.Count) report=$((Get-Content -Raw (Join-Path $out 'report.json') -ErrorAction SilentlyContinue))"
    return $r
}

try {
    $a = Invoke-Variant 'A-none' '' 'Spike.Pipeline.SpikeCommands.Report'
    $b = Invoke-Variant 'B-current' $PipelineVersion 'Spike.Pipeline.Probe.PipelineProbe.Run'
    $c = Invoke-Variant 'C-old' $OldVersion 'Spike.Pipeline.SpikeCommands.Report'
}
finally {
    Write-NexylUtf8File -Path $manifestPath -Text $original
    if (Test-Path $lockPath) { Remove-Item -Force $lockPath }
}
Write-NexylJson -Path (Join-Path $artifacts 'summary.json') -Value ([ordered]@{ A = $a; B = $b; C = $c })
