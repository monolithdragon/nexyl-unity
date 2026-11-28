<#
.SYNOPSIS
    Runs one Nexyl command in Unity batchmode and copies its JSON result to artifacts/ (FR-AGT-01, FR-SET-05).

.DESCRIPTION
    Calls Nexyl.Core.Editor.Commands.CommandLineEntry.Run. The command writes its nexyl.command-result/1 envelope
    inside the project (Logs/Nexyl/Commands/last-result.json, D-019); this script copies it to
    <ArtifactsDir>/<command id>.json. Destructive commands only plan unless -Arg confirm=true is given (D-019).
    Exit code: 0 for Succeeded or PlannedOnly, 1 otherwise.

.EXAMPLE
    powershell -NoProfile -ExecutionPolicy Bypass -File tools/run-nexyl-command.ps1 -Command nexyl.core.list_commands
.EXAMPLE
    powershell -NoProfile -ExecutionPolicy Bypass -File tools/run-nexyl-command.ps1 -Command nexyl.setup.apply -Arg profile=Assets/Settings/Nexyl/Default.asset,confirm=true
#>
param(
    [string]$Project = 'Sandbox/UnityLatest',
    [Parameter(Mandatory = $true)][string]$Command,
    # name=value items. Several items: -Arg a=1,b=2 (do not pass an empty string, Windows PowerShell 5.1 drops it).
    [string[]]$Arg = @(),
    [string]$UnityPath,
    [string]$ArtifactsDir = 'artifacts/commands',
    [int]$TimeoutMinutes = 20
)

Set-StrictMode -Version 2.0
$ErrorActionPreference = 'Stop'
Import-Module (Join-Path $PSScriptRoot 'lib/Nexyl.Tools.psm1') -Force

$projectPath = Resolve-NexylPath $Project
$artifacts = Resolve-NexylPath $ArtifactsDir
if (-not (Test-Path $artifacts)) { New-Item -ItemType Directory -Force -Path $artifacts | Out-Null }

$unity = Resolve-NexylUnityPath -UnityPath $UnityPath -ProjectPath $projectPath
Assert-NexylProjectNotOpen -ProjectPath $projectPath

$resultRelative = 'Logs/Nexyl/Commands/last-result.json'
$resultFile = Join-Path $projectPath $resultRelative
if (Test-Path $resultFile) { Remove-Item -Force $resultFile }

$log = Join-Path $artifacts "$Command.log"
$unityArgs = @('-batchmode', '-nographics', '-projectPath', $projectPath, '-logFile', $log,
    '-executeMethod', 'Nexyl.Core.Editor.Commands.CommandLineEntry.Run',
    '-nexylCommand', $Command, '-nexylResult', $resultRelative)
# With powershell -File, "-Arg a=1,b=2" arrives as one string, so split on ',' here (values cannot contain ',').
foreach ($item in $Arg) {
    foreach ($part in $item.Split(',')) {
        if ($part.Trim()) { $unityArgs += @('-nexylArg', $part.Trim()) }
    }
}

$exitCode = Invoke-NexylUnity -UnityPath $unity -Arguments $unityArgs -TimeoutMinutes $TimeoutMinutes

$target = Join-Path $artifacts "$Command.json"
if (-not (Test-Path $resultFile)) {
    Write-Host "No result file was written (Unity exit=$exitCode). See $log"
    exit 1
}

Copy-Item -Force $resultFile $target
$result = [System.IO.File]::ReadAllText($target) | ConvertFrom-Json
Write-Host ("command={0} status={1} dryRun={2} diagnostics={3} exit={4}" -f $result.command, $result.status,
    $result.dryRun, @($result.diagnostics).Count, $exitCode)
Write-Host "Result: $target"
if ($exitCode -ne 0) { exit 1 }
exit 0
