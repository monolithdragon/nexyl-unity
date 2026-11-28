<#
.SYNOPSIS
    P03-T02 spike: minimal GTK graph -> ScriptedImporter -> runtime model -> executor, per Unity version.

.DESCRIPTION
    Throwaway. -UnityVersion '' runs on Spikes/p03-gtk/Project itself (its ProjectVersion.txt, 6000.6.11f1).
    Any other version runs on a copy in artifacts/spikes/gtk-<version>/project with the version switched,
    so the committed project is never upgraded. Output: artifacts/spikes/gtk-<version>/ (gtk.json, editor.log).
    Windows PowerShell 5.1 and PowerShell 7 (D-037).
#>
[CmdletBinding()]
param(
    [string]$UnityVersion = ''
)

Set-StrictMode -Version 2.0
$ErrorActionPreference = 'Stop'
$repo = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
Import-Module (Join-Path $repo 'tools/lib/Nexyl.Tools.psm1') -Force

$source = Join-Path $repo 'Spikes/p03-gtk/Project'
$project = $source
$label = Get-NexylProjectUnityVersion -ProjectPath $source
if ($UnityVersion -and $UnityVersion -ne $label) {
    $label = $UnityVersion
    $project = Join-Path $repo "artifacts/spikes/gtk-$label/project"
    if (Test-Path $project) { Remove-Item -Recurse -Force $project }
    New-Item -ItemType Directory -Force -Path $project | Out-Null
    foreach ($dir in @('Assets', 'Packages', 'ProjectSettings')) {
        Copy-Item -Recurse -Path (Join-Path $source $dir) -Destination (Join-Path $project $dir) -Force
    }
    $gen = Join-Path $project 'Assets/Generated'
    if (Test-Path $gen) { Remove-Item -Recurse -Force $gen }
    Write-NexylUtf8File -Path (Join-Path $project 'ProjectSettings/ProjectVersion.txt') -Text "m_EditorVersion: $UnityVersion`n"
}
$out = Join-Path $repo "artifacts/spikes/gtk-$label"
New-Item -ItemType Directory -Force -Path $out | Out-Null
$env:NEXYL_SPIKE_OUT = $out
$unity = Resolve-NexylUnityPath -ProjectPath $project
Assert-NexylProjectNotOpen -ProjectPath $project
$log = Join-Path $out 'editor.log'
$exit = Invoke-NexylUnity -UnityPath $unity -TimeoutMinutes 30 -Arguments @('-batchmode', '-quit', '-nographics', '-projectPath', $project, '-logFile', $log, '-executeMethod', 'Spike.Gtk.Editor.GtkSpikeRunner.Run')
$issues = Get-NexylUnityLogIssues -LogFile $log
$r = [ordered]@{ unityVersion = $label; exit = $exit; compilerErrors = $issues.compilerErrors; compilerWarnings = $issues.compilerWarnings; consoleErrors = $issues.consoleErrors; consoleWarnings = $issues.consoleWarnings; exceptions = $issues.exceptions }
$gtk = Join-Path $out 'gtk.json'
if (Test-Path $gtk) { $r.gtk = (Get-Content -Raw $gtk | ConvertFrom-Json) }
Write-NexylJson -Path (Join-Path $out 'result.json') -Value $r
Write-Host "[gtk $label] exit=$exit errors=$($issues.compilerErrors.Count) warnings=$($issues.compilerWarnings.Count) consoleErrors=$($issues.consoleErrors) exceptions=$($issues.exceptions)"
foreach ($e in $issues.compilerErrors) { Write-Host "  COMPILER ERROR: $e" }
