<#
.SYNOPSIS
    Probe for A-17: the per-assembly csc.rsp (-warnaserror+ -nullable:enable) is applied to Nexyl package assemblies.

.DESCRIPTION
    Temporarily adds Packages/com.nexyl.core/Runtime/WarningsAsErrorsProbe.cs, which contains
      - CS0219 (assigned but never used; normally a warning) and
      - CS8600 (null into a non-nullable local; reported only when nullable is enabled),
    opens the sandbox in batchmode and expects both as compiler *errors* in Nexyl.Core.
    The probe and its .meta are removed in a finally block, and the sandbox is opened again, which must compile cleanly.
    Writes artifacts/verify/warnings-as-errors.json. Compatible with Windows PowerShell 5.1 and PowerShell 7 (D-037).
#>
[CmdletBinding()]
param(
    [string]$Project = 'Sandbox/UnityLatest',
    [string]$UnityPath,
    [string]$ArtifactsDir = 'artifacts/verify'
)

Set-StrictMode -Version 2.0
$ErrorActionPreference = 'Stop'
Import-Module (Join-Path $PSScriptRoot 'lib/Nexyl.Tools.psm1') -Force

$root = Get-NexylRepoRoot
$projectPath = Resolve-NexylPath $Project
$artifacts = Resolve-NexylPath $ArtifactsDir
$probe = Join-Path $root 'Packages/com.nexyl.core/Runtime/WarningsAsErrorsProbe.cs'
$probeLog = Join-Path $artifacts 'warnings-as-errors-probe.log'
$restoreLog = Join-Path $artifacts 'warnings-as-errors-restore.log'
$unity = Resolve-NexylUnityPath -UnityPath $UnityPath -ProjectPath $projectPath
Assert-NexylProjectNotOpen -ProjectPath $projectPath

$result = [ordered]@{
    tool                 = 'verify-warnings-as-errors'
    unityVersion         = (Get-NexylProjectUnityVersion -ProjectPath $projectPath)
    probeExitCode        = $null
    cs0219AsError        = $false
    cs8600AsError        = $false
    probeErrors          = @()
    restoredExitCode     = $null
    restoredErrors       = 0
    probeRemoved         = $false
    success              = $false
    timestampUtc         = [DateTime]::UtcNow.ToString('yyyy-MM-ddTHH:mm:ss.fffZ')
}

$source = @(
    'namespace Nexyl.Core',
    '{',
    '    internal static class WarningsAsErrorsProbe',
    '    {',
    '        internal static void Probe()',
    '        {',
    '            int unused = 1;',
    '            string text = null;',
    '            System.GC.KeepAlive(text);',
    '        }',
    '    }',
    '}',
    '') -join "`n"

try {
    Write-NexylUtf8File -Path $probe -Text $source
    $result.probeExitCode = Invoke-NexylUnity -UnityPath $unity -Arguments @(
        '-batchmode', '-quit', '-nographics', '-projectPath', $projectPath, '-logFile', $probeLog)
    $issues = Get-NexylUnityLogIssues -LogFile $probeLog
    foreach ($e in $issues.compilerErrors) {
        if ($e -match 'WarningsAsErrorsProbe\.cs') {
            $result.probeErrors += $e
            if ($e -match 'CS0219') { $result.cs0219AsError = $true }
            if ($e -match 'CS8600') { $result.cs8600AsError = $true }
        }
    }
}
finally {
    foreach ($f in @($probe, "$probe.meta")) { if (Test-Path $f) { Remove-Item -Force $f } }
    $result.probeRemoved = -not (Test-Path $probe)
}

$result.restoredExitCode = Invoke-NexylUnity -UnityPath $unity -Arguments @(
    '-batchmode', '-quit', '-nographics', '-projectPath', $projectPath, '-logFile', $restoreLog)
$result.restoredErrors = @((Get-NexylUnityLogIssues -LogFile $restoreLog).compilerErrors).Count

$result.success = $result.cs0219AsError -and $result.cs8600AsError -and ($result.probeExitCode -ne 0) `
    -and $result.probeRemoved -and ($result.restoredExitCode -eq 0) -and ($result.restoredErrors -eq 0)
Write-NexylJson -Path (Join-Path $artifacts 'warnings-as-errors.json') -Value $result

foreach ($e in $result.probeErrors) { Write-Host "  $e" }
Write-Host ("probe exit={0} CS0219AsError={1} CS8600AsError={2} restored exit={3} restoredErrors={4}" -f `
        $result.probeExitCode, $result.cs0219AsError, $result.cs8600AsError, $result.restoredExitCode, $result.restoredErrors)
if ($result.success) { Write-Host 'Warnings as errors: PASSED (csc.rsp applies to the package assembly)'; exit 0 }
Write-Host 'Warnings as errors: FAILED'
exit 1
