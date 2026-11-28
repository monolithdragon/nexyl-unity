<#
.SYNOPSIS
    P03-T06 spike: runs the P02 sandbox, its tests, the generator and the IL2CPP smoke on Unity 7 (7000.x).

.DESCRIPTION
    Throwaway spike (Spikes/ is never referenced by packages or tools).
    1. Copies the git-tracked files of Sandbox/UnityLatest into artifacts/spikes/unity7/project (gitignored).
    2. Switches ProjectVersion.txt to -UnityVersion and rewrites the file: package references to absolute paths
       (the copy is at a different folder depth); deletes packages-lock.json.
    3. First open in batchmode (fresh import, no Library) -> import.log, compiler/Console issues.
    4. tools/run-unity-tests.ps1 -Platform All, tools/build-il2cpp-smoke.ps1 -Clean, tools/verify-warnings-as-errors.ps1.
    Writes artifacts/spikes/unity7/summary.json. Windows PowerShell 5.1 and PowerShell 7 (D-037).
#>
[CmdletBinding()]
param(
    [string]$UnityVersion = '7000.0.0a22',
    [switch]$SkipIl2Cpp,
    # Run 2: work around the two Unity 7 breaks found in run 1 inside the copy only
    # (drop com.unity.ide.rider, silence UAL0010/UAL0013 with Assets/Default.ruleset).
    [switch]$Workarounds,
    [string]$Name = 'unity7'
)

Set-StrictMode -Version 2.0
$ErrorActionPreference = 'Stop'
$repo = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
Import-Module (Join-Path $repo 'tools/lib/Nexyl.Tools.psm1') -Force

$artifactsRel = "artifacts/spikes/$Name"
$artifacts = Join-Path $repo $artifactsRel
$projectRel = "$artifactsRel/project"
$project = Join-Path $repo $projectRel
if (Test-Path $project) { Remove-Item -Recurse -Force $project }
New-Item -ItemType Directory -Force -Path $project | Out-Null

# 1. Copy tracked sandbox files.
Push-Location $repo
try { $files = @(git ls-files 'Sandbox/UnityLatest') } finally { Pop-Location }
foreach ($f in $files) {
    $rel = $f.Substring('Sandbox/UnityLatest/'.Length)
    $dest = Join-Path $project $rel
    New-Item -ItemType Directory -Force -Path (Split-Path $dest -Parent) | Out-Null
    Copy-Item -LiteralPath (Join-Path $repo $f) -Destination $dest
}

# 2. Version and manifest.
Write-NexylUtf8File -Path (Join-Path $project 'ProjectSettings/ProjectVersion.txt') -Text "m_EditorVersion: $UnityVersion`n"
$manifestPath = Join-Path $project 'Packages/manifest.json'
$packagesAbs = (Join-Path $repo 'Packages') -replace '\\', '/'
$manifest = [IO.File]::ReadAllText($manifestPath) -replace 'file:\.\./\.\./\.\./Packages', ('file:' + $packagesAbs)
Write-NexylUtf8File -Path $manifestPath -Text $manifest
Remove-Item -Force (Join-Path $project 'Packages/packages-lock.json')
if ($Workarounds) {
    $manifest = [IO.File]::ReadAllText($manifestPath) -replace '\s*"com\.unity\.ide\.rider":\s*"[^"]*",', ''
    Write-NexylUtf8File -Path $manifestPath -Text $manifest
    $ruleset = '<?xml version="1.0" encoding="utf-8"?>' + "`n" +
        '<RuleSet Name="P03 Unity 7 spike" ToolsVersion="16.0">' + "`n" +
        '  <Rules AnalyzerId="Unity.Analyzers.LongLiving" RuleNamespace="Unity.Analyzers.LongLiving">' + "`n" +
        '    <Rule Id="UAL0010" Action="None" />' + "`n" +
        '    <Rule Id="UAL0013" Action="None" />' + "`n" +
        '  </Rules>' + "`n" + '</RuleSet>' + "`n"
    Write-NexylUtf8File -Path (Join-Path $project 'Assets/Default.ruleset') -Text $ruleset
}

$unity = Resolve-NexylUnityPath -ProjectPath $project
$summary = [ordered]@{
    spike        = 'p03-unity7'
    workarounds  = [bool]$Workarounds
    unityVersion = $UnityVersion
    importExit   = $null
    importIssues = $null
    tests        = $null
    il2cpp       = $null
    warnAsError  = $null
    timestampUtc = [DateTime]::UtcNow.ToString('yyyy-MM-ddTHH:mm:ss.fffZ')
}

# 3. First open (fresh import).
$importLog = Join-Path $artifacts 'import.log'
$watch = [Diagnostics.Stopwatch]::StartNew()
$summary.importExit = Invoke-NexylUnity -UnityPath $unity -TimeoutMinutes 40 -Arguments @(
    '-batchmode', '-quit', '-nographics', '-projectPath', $project, '-logFile', $importLog)
$summary.importSeconds = [Math]::Round($watch.Elapsed.TotalSeconds, 1)
$summary.importIssues = Get-NexylUnityLogIssues -LogFile $importLog
Write-Host "[import] exit=$($summary.importExit) errors=$($summary.importIssues.compilerErrors.Count) warnings=$($summary.importIssues.compilerWarnings.Count)"

# 4. Existing tools against the copy.
function Invoke-Tool([string]$Script, [string[]]$ToolArgs) {
    & powershell -NoProfile -ExecutionPolicy Bypass -File (Join-Path $repo "tools/$Script") @ToolArgs | ForEach-Object { Write-Host $_ }
    return $LASTEXITCODE
}
$summary.tests = Invoke-Tool 'run-unity-tests.ps1' @('-Project', $projectRel, '-Platform', 'All', '-ArtifactsDir', "$artifactsRel/unity")
if (-not $SkipIl2Cpp) {
    $summary.il2cpp = Invoke-Tool 'build-il2cpp-smoke.ps1' @('-Project', $projectRel, '-ArtifactsDir', "$artifactsRel/il2cpp", '-Clean')
}
$summary.warnAsError = Invoke-Tool 'verify-warnings-as-errors.ps1' @('-Project', $projectRel, '-ArtifactsDir', "$artifactsRel/verify")

Write-NexylJson -Path (Join-Path $artifacts 'summary.json') -Value $summary
Write-Host "Unity 7 spike: import=$($summary.importExit) tests=$($summary.tests) il2cpp=$($summary.il2cpp) warnAsError=$($summary.warnAsError)"
