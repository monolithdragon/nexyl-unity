<#
.SYNOPSIS
    P03-T03 spike: static state scan, source location (U-06), play mode snapshot diff, [AutoStaticsCleanup] traps.

.DESCRIPTION
    Throwaway spike on Spikes/p03-statics/Project (Unity version from its ProjectVersion.txt).
    1. Generates a performance corpus (Assets/Generated, gitignored): -GeneratedTypes types in one assembly.
    2. Fresh open -> import.log.
    3. Scan of the annotated corpus (scan.json) and of the generated corpus (perf.json).
    4. EditMode test: play mode snapshot diff (leaks.json, unity/editmode-results.xml).
    5. Approach B for U-06: Assets/Default.globalconfig turns on Unity's UAL statics analyzers; the UAL warnings are
       matched against the corpus ground truth (ual.json).
    6. K-01/K-06 probes: [AutoStaticsCleanup] without partial (probe.json), then the project is restored.
    Output: artifacts/spikes/statics/. Windows PowerShell 5.1 and PowerShell 7 (D-037).
#>
[CmdletBinding()]
param(
    [int]$GeneratedTypes = 5000
)

Set-StrictMode -Version 2.0
$ErrorActionPreference = 'Stop'
$repo = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
Import-Module (Join-Path $repo 'tools/lib/Nexyl.Tools.psm1') -Force

$projectRel = 'Spikes/p03-statics/Project'
$project = Join-Path $repo $projectRel
$artifactsRel = 'artifacts/spikes/statics'
$artifacts = Join-Path $repo $artifactsRel
if (Test-Path $artifacts) { Remove-Item -Recurse -Force $artifacts }
New-Item -ItemType Directory -Force -Path $artifacts | Out-Null
$env:NEXYL_SPIKE_OUT = $artifacts
$unity = Resolve-NexylUnityPath -ProjectPath $project
Assert-NexylProjectNotOpen -ProjectPath $project
$summary = [ordered]@{ spike = 'p03-statics'; unityVersion = (Get-NexylProjectUnityVersion -ProjectPath $project) }

function Open-Project([string]$LogName, [string[]]$Extra) {
    $log = Join-Path $artifacts $LogName
    $args2 = @('-batchmode', '-quit', '-nographics', '-projectPath', $project, '-logFile', $log) + $Extra
    $exit = Invoke-NexylUnity -UnityPath $unity -TimeoutMinutes 30 -Arguments $args2
    return [ordered]@{ exit = $exit; issues = (Get-NexylUnityLogIssues -LogFile $log) }
}
function Remove-AssetPath([string]$Rel) {
    $p = Join-Path $project $Rel
    if (Test-Path $p) { Remove-Item -Recurse -Force $p }
    if (Test-Path "$p.meta") { Remove-Item -Force "$p.meta" }
}

# 1. Generated performance corpus.
$gen = Join-Path $project 'Assets/Generated'
Remove-AssetPath 'Assets/Generated'
New-Item -ItemType Directory -Force -Path $gen | Out-Null
Write-NexylUtf8File -Path (Join-Path $gen 'Spike.Statics.Generated.asmdef') -Text '{ "name": "Spike.Statics.Generated", "autoReferenced": false }'
$perFile = 100
for ($f = 0; $f -lt [Math]::Ceiling($GeneratedTypes / $perFile); $f++) {
    $sb = New-Object System.Text.StringBuilder
    [void]$sb.AppendLine('using System.Collections.Generic;').AppendLine('namespace Spike.Statics.Generated {')
    for ($t = 0; $t -lt $perFile; $t++) {
        $n = $f * $perFile + $t
        if ($n -ge $GeneratedTypes) { break }
        [void]$sb.AppendLine("public static class G$n { public static int s_a; public static readonly List<int> s_b = new List<int>(); public static int P { get; set; } public const int C = 1; }")
    }
    [void]$sb.AppendLine('}')
    Write-NexylUtf8File -Path (Join-Path $gen "Generated$f.cs") -Text $sb.ToString()
}

# 2. Fresh open.
$summary.import = Open-Project 'import.log' @()
Write-Host "[import] exit=$($summary.import.exit) errors=$($summary.import.issues.compilerErrors.Count) warnings=$($summary.import.issues.compilerWarnings.Count)"
if ($summary.import.issues.compilerErrors.Count -gt 0) {
    $summary.import.issues.compilerErrors | ForEach-Object { Write-Host "  COMPILER ERROR: $_" }
    throw 'The spike project does not compile.'
}

# 3. Scans.
$summary.scanCorpus = (Open-Project 'scan-corpus.log' @('-executeMethod', 'Spike.Statics.Editor.SpikeRunner.ScanCorpus')).exit
$summary.scanGenerated = (Open-Project 'scan-generated.log' @('-executeMethod', 'Spike.Statics.Editor.SpikeRunner.ScanGenerated')).exit

# 4. Snapshot diff test.
& powershell -NoProfile -ExecutionPolicy Bypass -File (Join-Path $repo 'tools/run-unity-tests.ps1') -Project $projectRel -Platform EditMode -ArtifactsDir "$artifactsRel/unity" | ForEach-Object { Write-Host $_ }
$summary.snapshotTest = $LASTEXITCODE
Remove-AssetPath 'Assets/Generated'

# 5. Unity UAL analyzers (approach B), same content as Unity's own Default.globalconfig template.
$globalconfig = "is_global = true`nbuild_property.UnityEnableAutoStaticsCleanupAnalysis = true`n" +
    "dotnet_diagnostic.UAL0010.severity = warning`ndotnet_diagnostic.UAL0011.severity = warning`n" +
    "dotnet_diagnostic.UAL0012.severity = warning`ndotnet_diagnostic.UAL0013.severity = warning`n"
Write-NexylUtf8File -Path (Join-Path $project 'Assets/Default.globalconfig') -Text $globalconfig
$ual = Open-Project 'ual.log' @()
Remove-AssetPath 'Assets/Default.globalconfig'
$scan = Get-Content -Raw (Join-Path $artifacts 'scan.json') | ConvertFrom-Json
$ualLines = @($ual.issues.compilerWarnings | Where-Object { $_ -match ': UAL00\d\d: ' })
$ualRows = @()
foreach ($f in $scan.findings) {
    if (-not $f.hasExpectation -or -not $f.reported) { continue }
    $file = [IO.Path]::GetFileName($f.expectedFile)
    $hit = @($ualLines | Where-Object { $_ -match ([regex]::Escape($file) + '\(' + $f.expectedLine + ',') })
    $typeHit = @($ualLines | Where-Object { $_ -match ': UAL0010: ' -and $_ -match ('Static members: .*\b' + [regex]::Escape($f.member) + '\b') -and $_ -match [regex]::Escape($file) })
    $ualRows += [ordered]@{ member = "$($f.type).$($f.member)"; expectedRisk = $f.expectedRisk; memberLine = ($hit | ForEach-Object { ($_ -split ': ')[1] }) -join ','; namedInUal0010 = ($typeHit.Count -gt 0) }
}
$summary.ual = [ordered]@{ exit = $ual.exit; warnings = $ualLines.Count; errors = $ual.issues.compilerErrors.Count; rows = $ualRows; raw = $ualLines }
Write-NexylJson -Path (Join-Path $artifacts 'ual.json') -Value $summary.ual

# 6. Probes: K-01 (attribute without partial) and the containing-type rule.
$probeDir = Join-Path $project 'Assets/Spike.Statics/Probe'
Remove-AssetPath 'Assets/Spike.Statics/Probe'
New-Item -ItemType Directory -Force -Path $probeDir | Out-Null
Write-NexylUtf8File -Path (Join-Path $probeDir 'Spike.Statics.Probe.asmdef') -Text '{ "name": "Spike.Statics.Probe" }'
Write-NexylUtf8File -Path (Join-Path $probeDir 'Probe.cs') -Text (
    "using Unity.Scripting.LifecycleManagement;`n" +
    "namespace Spike.Statics.Probe {`n" +
    "  [AutoStaticsCleanup] public class NotPartial { public static int s_x; }`n" +
    "  public class OuterNotPartial { [AutoStaticsCleanup] public partial class InnerPartial { public static int s_y; } }`n" +
    "  [AutoStaticsCleanup] public partial class WithStaticCtor { public static int s_z; static WithStaticCtor() { s_z = 1; } }`n" +
    "}`n")
$probe = Open-Project 'probe.log' @()
Remove-AssetPath 'Assets/Spike.Statics/Probe'
$restore = Open-Project 'restore.log' @()
$summary.probe = [ordered]@{ exit = $probe.exit; errors = $probe.issues.compilerErrors; warnings = $probe.issues.compilerWarnings; restoreExit = $restore.exit; restoreErrors = $restore.issues.compilerErrors.Count }
Write-NexylJson -Path (Join-Path $artifacts 'probe.json') -Value $summary.probe

Write-NexylJson -Path (Join-Path $artifacts 'summary.json') -Value $summary
Write-Host "Statics spike: import=$($summary.import.exit) scan=$($summary.scanCorpus)/$($summary.scanGenerated) snapshotTest=$($summary.snapshotTest) ual=$($ualLines.Count) probe=$($probe.exit) restore=$($restore.exit)"
