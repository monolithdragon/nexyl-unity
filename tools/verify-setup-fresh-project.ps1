<#
.SYNOPSIS
    ROADMAP P05 criteria 1 and 2 end to end: sets up a new empty Unity project with a profile, through the
    batchmode command entry point.

.DESCRIPTION
    1. Creates an empty project in <ArtifactsDir>/project (ProjectVersion, a manifest with com.nexyl.core and
       com.nexyl.setup from this repository, an empty Assets folder) and imports it (0 errors / 0 warnings expected).
    2. nexyl.setup.plan                 -> at least one action.
    3. nexyl.setup.apply (no confirm)   -> PlannedOnly, and the project files are byte-identical before and after.
    4. nexyl.setup.apply confirm=true   -> Succeeded.
    5. nexyl.setup.plan again           -> 0 actions (idempotent).
    Output: <ArtifactsDir>/summary.json and the command results. Exit code 0 when every step passes.

.EXAMPLE
    powershell -NoProfile -ExecutionPolicy Bypass -File tools/verify-setup-fresh-project.ps1
#>
param(
    [string]$UnityVersion = '6000.6.11f1',
    [string]$SetupProfile = 'builtin:default',
    [string]$UnityPath,
    [string]$ArtifactsDir = 'artifacts/setup'
)

Set-StrictMode -Version 2.0
$ErrorActionPreference = 'Stop'
Import-Module (Join-Path $PSScriptRoot 'lib/Nexyl.Tools.psm1') -Force

$repo = Get-NexylRepoRoot
$artifacts = Resolve-NexylPath $ArtifactsDir
$projectRel = "$ArtifactsDir/project"
$project = Resolve-NexylPath $projectRel
if (Test-Path $project) { Remove-Item -Recurse -Force $project }
New-Item -ItemType Directory -Force -Path (Join-Path $project 'Assets') | Out-Null

$packagesAbs = (Join-Path $repo 'Packages') -replace '\\', '/'
Write-NexylUtf8File -Path (Join-Path $project 'ProjectSettings/ProjectVersion.txt') -Text "m_EditorVersion: $UnityVersion`n"
Write-NexylUtf8File -Path (Join-Path $project 'Packages/manifest.json') -Text (@"
{
  "dependencies": {
    "com.nexyl.core": "file:$packagesAbs/com.nexyl.core",
    "com.nexyl.setup": "file:$packagesAbs/com.nexyl.setup",
    "com.unity.modules.imgui": "1.0.0",
    "com.unity.modules.jsonserialize": "1.0.0",
    "com.unity.modules.ui": "1.0.0",
    "com.unity.modules.uielements": "1.0.0"
  }
}
"@)

function Get-ProjectSnapshot {
    # Relative path and SHA-256 of every file outside the folders that Unity and Nexyl regenerate.
    $ignored = @('Library', 'Temp', 'Logs', 'UserSettings', 'obj')
    $lines = @()
    foreach ($item in (Get-ChildItem -LiteralPath $project -Recurse -Force)) {
        $relative = $item.FullName.Substring($project.Length + 1) -replace '\\', '/'
        if ($ignored -contains ($relative.Split('/')[0])) { continue }
        if ($item.PSIsContainer) { $lines += "$relative/" } else { $lines += "$relative=" + (Get-FileHash -LiteralPath $item.FullName -Algorithm SHA256).Hash }
    }
    return (($lines | Sort-Object) -join "`n")
}

function Invoke-SetupCommand([string]$Id, [string[]]$CommandArgs, [string]$Name) {
    $toolArgs = @('-Project', $projectRel, '-Command', $Id, '-ArtifactsDir', "$ArtifactsDir/$Name")
    if ($UnityPath) { $toolArgs += @('-UnityPath', $UnityPath) }
    if ($CommandArgs.Count -gt 0) { $toolArgs += @('-Arg', ($CommandArgs -join ',')) }
    & powershell -NoProfile -ExecutionPolicy Bypass -File (Join-Path $PSScriptRoot 'run-nexyl-command.ps1') @toolArgs | ForEach-Object { Write-Host $_ }
    $file = Resolve-NexylPath "$ArtifactsDir/$Name/$Id.json"
    if (-not (Test-Path $file)) { return $null }
    $result = [IO.File]::ReadAllText($file) | ConvertFrom-Json
    $log = Resolve-NexylPath "$ArtifactsDir/$Name/$Id.log"
    $issues = Get-NexylUnityLogIssues -LogFile $log
    $result | Add-Member -NotePropertyName unityIssues -NotePropertyValue ($issues.compilerErrors.Count + $issues.compilerWarnings.Count + $issues.consoleErrors + $issues.consoleWarnings)
    return $result
}

function Get-ActionCount($Result) {
    if ($null -eq $Result -or $null -eq $Result.data) { return -1 }
    if ($Result.data.PSObject.Properties.Name -contains 'actionCount') { return [int]$Result.data.actionCount }
    return [int]$Result.data.plan.actionCount
}

$unity = Resolve-NexylUnityPath -UnityPath $UnityPath -ProjectPath $project
$importLog = Join-Path $artifacts 'import.log'
$importExit = Invoke-NexylUnity -UnityPath $unity -TimeoutMinutes 30 -Arguments @(
    '-batchmode', '-quit', '-nographics', '-projectPath', $project, '-logFile', $importLog)
$import = Get-NexylUnityLogIssues -LogFile $importLog
$importClean = ($importExit -eq 0) -and ($import.compilerErrors.Count + $import.compilerWarnings.Count + $import.consoleErrors + $import.consoleWarnings -eq 0)

$profileArg = "profile=$SetupProfile"
$plan1 = Invoke-SetupCommand 'nexyl.setup.plan' @($profileArg) '1-plan'
$before = Get-ProjectSnapshot
$dry = Invoke-SetupCommand 'nexyl.setup.apply' @($profileArg) '2-dry-run'
$after = Get-ProjectSnapshot
$apply = Invoke-SetupCommand 'nexyl.setup.apply' @($profileArg, 'confirm=true') '3-apply'
$plan2 = Invoke-SetupCommand 'nexyl.setup.plan' @($profileArg) '4-plan-again'

$steps = [ordered]@{
    importClean         = $importClean
    firstPlanActions    = (Get-ActionCount $plan1)
    dryRunStatus        = $(if ($dry) { $dry.status } else { $null })
    dryRunUnchanged     = ($before -eq $after)
    applyStatus         = $(if ($apply) { $apply.status } else { $null })
    applied             = $(if ($apply -and $apply.data) { [int]$apply.data.applied } else { -1 })
    secondPlanActions   = (Get-ActionCount $plan2)
    unityIssuesPerStep  = @(@($plan1, $dry, $apply, $plan2) | ForEach-Object { if ($_) { $_.unityIssues } else { -1 } })
}
$success = $steps.importClean -and ($steps.firstPlanActions -gt 0) -and ($steps.dryRunStatus -eq 'PlannedOnly') -and
    $steps.dryRunUnchanged -and ($steps.applyStatus -eq 'Succeeded') -and ($steps.applied -eq $steps.firstPlanActions) -and
    ($steps.secondPlanActions -eq 0) -and (@($steps.unityIssuesPerStep | Where-Object { $_ -ne 0 }).Count -eq 0)

$summary = [ordered]@{
    tool         = 'verify-setup-fresh-project'
    unityVersion = $UnityVersion
    profile      = $SetupProfile
    steps        = $steps
    importIssues = $import
    success      = $success
    timestampUtc = [DateTime]::UtcNow.ToString('yyyy-MM-ddTHH:mm:ss.fffZ')
}
Write-NexylJson -Path (Join-Path $artifacts 'summary.json') -Value $summary
Write-Host ("import={0} plan={1} dryRun={2} unchanged={3} apply={4} applied={5} secondPlan={6} issues={7}" -f $steps.importClean,
    $steps.firstPlanActions, $steps.dryRunStatus, $steps.dryRunUnchanged, $steps.applyStatus, $steps.applied, $steps.secondPlanActions,
    ($steps.unityIssuesPerStep -join '/'))
if ($success) { Write-Host 'Setup on a fresh project: PASSED'; exit 0 }
Write-Host 'Setup on a fresh project: FAILED'
exit 1
