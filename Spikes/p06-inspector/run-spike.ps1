<#
.SYNOPSIS
    P06-T01 spike (U-04): how the Nexyl inspector gets drawn with public Unity API only, per Unity version.

.DESCRIPTION
    Throwaway. Builds the probe generator and the player checker (dotnet), then runs three variants on copies of
    Spikes/p06-inspector/Project in artifacts/spikes/p06-inspector-<version>-<variant>/project, so the committed
    project is never modified or upgraded:
      none            - no competing inspector; also compiles the player scripts (probe 3 and 6, player half)
      foreign         - a competing global editor [CustomEditor(typeof(Object), true)] (Odin-like, not a fallback)
      foreignFallback - the same competing editor with isFallback = true
    Output: artifacts/spikes/p06-inspector-<version>/result.json (+ per-variant probe.json and editor.log).
    Windows PowerShell 5.1 and PowerShell 7 (D-037).
#>
[CmdletBinding()]
param(
    [string]$UnityVersion = '',
    [string[]]$Variants = @('none', 'foreign', 'foreignFallback')
)

Set-StrictMode -Version 2.0
$ErrorActionPreference = 'Stop'
$repo = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
Import-Module (Join-Path $repo 'tools/lib/Nexyl.Tools.psm1') -Force

$source = Join-Path $PSScriptRoot 'Project'
$label = Get-NexylProjectUnityVersion -ProjectPath $source
if ($UnityVersion) { $label = $UnityVersion }
$out = Join-Path $repo "artifacts/spikes/p06-inspector-$label"
New-Item -ItemType Directory -Force -Path $out | Out-Null

# dotnet helpers (generator DLL, player checker).
$genBin = Join-Path $repo 'artifacts/spikes/p06-generator-bin'
$checkBin = Join-Path $repo 'artifacts/spikes/p06-playercheck-bin'
& dotnet build (Join-Path $PSScriptRoot 'Generator/Spike.Inspector.Generator.csproj') -c Release -o $genBin --nologo -v q | Out-Host
if ($LASTEXITCODE -ne 0) { throw 'Generator build failed.' }
& dotnet build (Join-Path $PSScriptRoot 'PlayerCheck/PlayerCheck.csproj') -c Release -o $checkBin --nologo -v q | Out-Host
if ($LASTEXITCODE -ne 0) { throw 'PlayerCheck build failed.' }

function New-ForeignEditor([string]$project, [bool]$isFallback) {
    $dir = Join-Path $project 'Assets/Spike.Foreign/Editor'
    New-Item -ItemType Directory -Force -Path $dir | Out-Null
    Write-NexylUtf8File -Path (Join-Path $dir 'Spike.Foreign.Editor.asmdef') -Text "{`n  `"name`": `"Spike.Foreign.Editor`",`n  `"includePlatforms`": [ `"Editor`" ],`n  `"autoReferenced`": false`n}`n"
    $flag = 'false'
    if ($isFallback) { $flag = 'true' }
    $code = @"
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace Spike.Foreign
{
    // Simulates a third-party global inspector (Odin-like): one editor for every UnityEngine.Object.
    [CustomEditor(typeof(UnityEngine.Object), true, isFallback = $flag)]
    [CanEditMultipleObjects]
    public sealed class ForeignGlobalEditor : Editor
    {
        public override VisualElement CreateInspectorGUI()
        {
            var root = new VisualElement { name = "foreign-root" };
            InspectorElement.FillDefaultInspector(root, serializedObject, this);
            return root;
        }
    }
}
"@
    Write-NexylUtf8File -Path (Join-Path $dir 'ForeignGlobalEditor.cs') -Text ($code -replace "`r`n", "`n")
}

$summary = [ordered]@{ unityVersion = $label; variants = [ordered]@{} }
foreach ($variant in $Variants) {
    $vout = Join-Path $out $variant
    $project = Join-Path $out "$variant-project"
    if (Test-Path $project) { Remove-Item -Recurse -Force $project }
    New-Item -ItemType Directory -Force -Path $project, $vout | Out-Null
    foreach ($dir in @('Assets', 'Packages', 'ProjectSettings')) {
        Copy-Item -Recurse -Path (Join-Path $source $dir) -Destination (Join-Path $project $dir) -Force
    }
    if ($UnityVersion) {
        Write-NexylUtf8File -Path (Join-Path $project 'ProjectSettings/ProjectVersion.txt') -Text "m_EditorVersion: $UnityVersion`n"
    }
    $analyzers = Join-Path $project 'Assets/Spike.Inspector/Analyzers'
    New-Item -ItemType Directory -Force -Path $analyzers | Out-Null
    Copy-Item (Join-Path $genBin 'Spike.Inspector.Generator.dll') (Join-Path $analyzers 'Spike.Inspector.Generator.dll')
    Copy-Item (Join-Path $PSScriptRoot 'Generator/Spike.Inspector.Generator.dll.meta.template') (Join-Path $analyzers 'Spike.Inspector.Generator.dll.meta')
    if ($variant -eq 'foreign') { New-ForeignEditor -project $project -isFallback $false }
    if ($variant -eq 'foreignFallback') { New-ForeignEditor -project $project -isFallback $true }

    $env:NEXYL_SPIKE_OUT = $vout
    $env:SPIKE_FOREIGN = $variant
    $env:SPIKE_PLAYER = '0'
    if ($variant -eq 'none') { $env:SPIKE_PLAYER = '1' }
    $unity = Resolve-NexylUnityPath -ProjectPath $project
    Assert-NexylProjectNotOpen -ProjectPath $project
    $log = Join-Path $vout 'editor.log'
    $exit = Invoke-NexylUnity -UnityPath $unity -TimeoutMinutes 30 -Arguments @('-batchmode', '-quit', '-nographics', '-projectPath', $project, '-logFile', $log, '-executeMethod', 'Spike.Probe.InspectorProbe.Run')
    $issues = Get-NexylUnityLogIssues -LogFile $log
    $r = [ordered]@{ exit = $exit; compilerErrors = $issues.compilerErrors; compilerWarnings = $issues.compilerWarnings; consoleErrors = $issues.consoleErrors; exceptions = $issues.exceptions }
    $probeFile = Join-Path $vout 'probe.json'
    if (Test-Path $probeFile) { $r.probe = (Get-Content -Raw $probeFile | ConvertFrom-Json) }
    $playerDir = Join-Path $vout 'player-scripts'
    if (Test-Path $playerDir) {
        $checkJson = & dotnet (Join-Path $checkBin 'PlayerCheck.dll') $playerDir
        $checkText = ($checkJson -join "`n")
        Write-NexylUtf8File -Path (Join-Path $vout 'playercheck.json') -Text $checkText
        $r.playerCheck = ($checkText | ConvertFrom-Json)
    }
    if ($variant -eq 'none') {
        # Probe 7 with a ticking editor loop (no -quit; UiProbe calls EditorApplication.Exit).
        foreach ($mode in @('nographics', 'graphics')) {
            $uout = Join-Path $vout "ui-$mode"
            New-Item -ItemType Directory -Force -Path $uout | Out-Null
            $env:NEXYL_SPIKE_OUT = $uout
            $uargs = @('-batchmode', '-projectPath', $project, '-logFile', (Join-Path $uout 'editor.log'), '-executeMethod', 'Spike.Probe.UiProbe.Run')
            if ($mode -eq 'nographics') { $uargs = @('-nographics') + $uargs }
            $uexit = Invoke-NexylUnity -UnityPath $unity -TimeoutMinutes 10 -Arguments $uargs
            $ui = [ordered]@{ exit = $uexit }
            $uiFile = Join-Path $uout 'ui.json'
            if (Test-Path $uiFile) { $ui.probe = (Get-Content -Raw $uiFile | ConvertFrom-Json) }
            $r["ui-$mode"] = $ui
            Write-Host "[p06-inspector $label/ui-$mode] exit=$uexit"
        }
    }
    $summary.variants[$variant] = $r
    Write-Host "[p06-inspector $label/$variant] exit=$exit errors=$($issues.compilerErrors.Count) warnings=$($issues.compilerWarnings.Count) consoleErrors=$($issues.consoleErrors) exceptions=$($issues.exceptions)"
    foreach ($e in $issues.compilerErrors) { Write-Host "  COMPILER ERROR: $e" }
    foreach ($w in $issues.compilerWarnings) { Write-Host "  COMPILER WARNING: $w" }
}
Remove-Item Env:\SPIKE_FOREIGN, Env:\SPIKE_PLAYER -ErrorAction SilentlyContinue
Write-NexylJson -Path (Join-Path $out 'result.json') -Value $summary
Write-Host "Result: $(Join-Path $out 'result.json')"
