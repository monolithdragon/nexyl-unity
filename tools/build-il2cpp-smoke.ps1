<#
.SYNOPSIS
    IL2CPP smoke test (P02 criterion 5): builds the sandbox player with IL2CPP and checks that generated code runs.

.DESCRIPTION
    1. Batchmode build: -executeMethod Nexyl.Sandbox.Editor.SandboxBuild.BuildWin64Il2Cpp
       into artifacts/il2cpp/player/NexylSandbox.exe (log: artifacts/il2cpp/build.log).
    2. Checks the IL2CPP output (GameAssembly.dll).
    3. Runs the player with -batchmode -nographics -nexylSmoke and waits for it to quit.
    4. Expects "NEXYL_SMOKE_OK backend=IL2CPP" in artifacts/il2cpp/player.log.
    Writes artifacts/il2cpp/summary.json. Windows only (StandaloneWindows64).
    Compatible with Windows PowerShell 5.1 and PowerShell 7 (D-037).
#>
[CmdletBinding()]
param(
    [string]$Project = 'Sandbox/UnityLatest',
    [string]$UnityPath,
    [string]$ArtifactsDir = 'artifacts/il2cpp',
    [int]$BuildTimeoutMinutes = 60,
    [int]$PlayerTimeoutSeconds = 120,
    # Full IL2CPP rebuild (BuildOptions.CleanBuildCache).
    [switch]$Clean
)

Set-StrictMode -Version 2.0
$ErrorActionPreference = 'Stop'
Import-Module (Join-Path $PSScriptRoot 'lib/Nexyl.Tools.psm1') -Force

if (-not (Test-NexylIsWindows)) { throw 'build-il2cpp-smoke.ps1 builds StandaloneWindows64 and runs only on Windows.' }

$projectPath = Resolve-NexylPath $Project
$artifacts = Resolve-NexylPath $ArtifactsDir
$playerDir = Join-Path $artifacts 'player'
$exe = Join-Path $playerDir 'NexylSandbox.exe'
$buildLog = Join-Path $artifacts 'build.log'
$playerLog = Join-Path $artifacts 'player.log'

$unity = Resolve-NexylUnityPath -UnityPath $UnityPath -ProjectPath $projectPath
Assert-NexylProjectNotOpen -ProjectPath $projectPath
if (Test-Path $playerDir) { Remove-Item -Recurse -Force $playerDir }
New-Item -ItemType Directory -Force -Path $playerDir | Out-Null
foreach ($f in @($buildLog, $playerLog)) { if (Test-Path $f) { Remove-Item -Force $f } }

$result = [ordered]@{
    tool             = 'build-il2cpp-smoke'
    unityVersion     = (Get-NexylProjectUnityVersion -ProjectPath $projectPath)
    buildExitCode    = $null
    buildSeconds     = $null
    cleanBuild       = [bool]$Clean
    buildWarnings    = @()
    il2cppOutput     = $false
    playerExitCode   = $null
    markerLine       = $null
    success          = $false
    timestampUtc     = [DateTime]::UtcNow.ToString('yyyy-MM-ddTHH:mm:ss.fffZ')
}

$watch = [System.Diagnostics.Stopwatch]::StartNew()
$buildArgs = @('-batchmode', '-quit', '-nographics', '-projectPath', $projectPath,
    '-executeMethod', 'Nexyl.Sandbox.Editor.SandboxBuild.BuildWin64Il2Cpp',
    '-nexylBuildOutput', $exe, '-logFile', $buildLog)
if ($Clean) { $buildArgs += '-nexylCleanBuild' }
$result.buildExitCode = Invoke-NexylUnity -UnityPath $unity -TimeoutMinutes $BuildTimeoutMinutes -Arguments $buildArgs
$watch.Stop()
$result.buildSeconds = [Math]::Round($watch.Elapsed.TotalSeconds, 1)

foreach ($line in (Read-NexylSharedLines -Path $buildLog)) {
    if ($line -match '^\[Nexyl\.Sandbox\] Build (Warning|Error|Assert|Exception) ') { $result.buildWarnings += $line.Trim() }
}

# GameAssembly.dll only exists in an IL2CPP player (Mono players ship managed DLLs instead).
$result.il2cppOutput = (Test-Path (Join-Path $playerDir 'GameAssembly.dll'))

if ($result.buildExitCode -eq 0 -and (Test-Path $exe)) {
    $argString = ConvertTo-NexylArgumentString -Arguments @('-batchmode', '-nographics', '-nexylSmoke', '-logFile', $playerLog)
    $player = Start-Process -FilePath $exe -ArgumentList $argString -PassThru
    $null = $player.Handle
    if ($player.WaitForExit($PlayerTimeoutSeconds * 1000)) {
        $player.WaitForExit()
        $result.playerExitCode = [int]$player.ExitCode
    }
    else {
        try { $player.Kill() } catch { }
        $result.playerExitCode = -1
    }

    if (Test-Path $playerLog) {
        foreach ($line in (Read-NexylSharedLines -Path $playerLog)) {
            if ($line -match 'NEXYL_SMOKE_OK') { $result.markerLine = $line.Trim(); break }
        }
    }
}
else {
    Write-Host "Build failed. See $buildLog"
    $issues = Get-NexylUnityLogIssues -LogFile $buildLog
    foreach ($e in $issues.compilerErrors) { Write-Host "  COMPILER ERROR: $e" }
}

$result.success = ($result.buildExitCode -eq 0) -and $result.il2cppOutput -and ($result.playerExitCode -eq 0) `
    -and ($null -ne $result.markerLine) -and ($result.markerLine -match 'backend=IL2CPP')
Write-NexylJson -Path (Join-Path $artifacts 'summary.json') -Value $result

Write-Host ("build exit={0} ({1}s) il2cpp={2} player exit={3}" -f $result.buildExitCode, $result.buildSeconds, $result.il2cppOutput, $result.playerExitCode)
Write-Host ("marker: {0}" -f $result.markerLine)
if ($result.success) { Write-Host 'IL2CPP smoke: PASSED'; exit 0 }
Write-Host 'IL2CPP smoke: FAILED'
exit 1
