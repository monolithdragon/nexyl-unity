<#
.SYNOPSIS
    Negative probe for D-014: a Unity reference in a Pure/ file must break the dotnet build.

.DESCRIPTION
    1. Builds src/Nexyl.Pure and expects success (baseline).
    2. Temporarily adds a Pure/ source file that uses UnityEngine, builds again and expects failure
       with CS0246 or CS0234.
    3. Removes the probe in a finally block and builds again, expecting success.
    Writes artifacts/verify/pure-isolation.json and pure-isolation.log. Exit code 0 means the rule holds.
    Compatible with Windows PowerShell 5.1 and PowerShell 7 (D-037).
#>
[CmdletBinding()]
param(
    [string]$PureFolder = 'Packages/com.nexyl.core/Runtime/Pure',
    [string]$ArtifactsDir = 'artifacts/verify'
)

Set-StrictMode -Version 2.0
$ErrorActionPreference = 'Stop'
Import-Module (Join-Path $PSScriptRoot 'lib/Nexyl.Tools.psm1') -Force

$root = Get-NexylRepoRoot
$project = Join-Path $root 'src/Nexyl.Pure/Nexyl.Pure.csproj'
$pureDir = Resolve-NexylPath $PureFolder
$artifacts = Resolve-NexylPath $ArtifactsDir
$probe = Join-Path $pureDir 'PureIsolationProbe.cs'
$logLines = New-Object System.Collections.Generic.List[string]

function Invoke-PureBuild([string]$label) {
    # Native stderr must not become a terminating error on Windows PowerShell 5.1.
    $ErrorActionPreference = 'Continue'
    $output = & dotnet build $project -c Release -nologo -v quiet 2>&1 | ForEach-Object { "$_" }
    $code = $LASTEXITCODE
    $logLines.Add("=== $label (exit $code) ===")
    foreach ($l in $output) { $logLines.Add($l) }
    return [pscustomobject]@{ ExitCode = $code; Output = ($output -join "`n") }
}

$createdDir = $false
$result = [ordered]@{
    tool              = 'verify-pure-isolation'
    probeFile         = $PureFolder + '/PureIsolationProbe.cs'
    baselineExitCode  = $null
    probeExitCode     = $null
    probeErrorCode    = $null
    restoredExitCode  = $null
    probeRemoved      = $false
    success           = $false
    timestampUtc      = [DateTime]::UtcNow.ToString('yyyy-MM-ddTHH:mm:ss.fffZ')
}

try {
    $baseline = Invoke-PureBuild 'baseline'
    $result.baselineExitCode = $baseline.ExitCode

    if (-not (Test-Path $pureDir)) { New-Item -ItemType Directory -Force -Path $pureDir | Out-Null; $createdDir = $true }
    $probeSource = "using UnityEngine;`n`nnamespace Nexyl.Core`n{`n    internal static class PureIsolationProbe`n    {`n        internal static void Touch() { Debug.Log(""probe""); }`n    }`n}`n"
    Write-NexylUtf8File -Path $probe -Text $probeSource

    $withProbe = Invoke-PureBuild 'with Unity reference probe'
    $result.probeExitCode = $withProbe.ExitCode
    if ($withProbe.Output -match '(CS0246|CS0234)') { $result.probeErrorCode = $Matches[1] }
}
finally {
    if (Test-Path $probe) { Remove-Item -Force $probe }
    if ($createdDir -and (Test-Path $pureDir)) { Remove-Item -Force -Recurse $pureDir }
    $result.probeRemoved = -not (Test-Path $probe)
}

$restored = Invoke-PureBuild 'restored'
$result.restoredExitCode = $restored.ExitCode

$result.success = ($result.baselineExitCode -eq 0) -and ($result.probeExitCode -ne 0) -and ($null -ne $result.probeErrorCode) `
    -and $result.probeRemoved -and ($result.restoredExitCode -eq 0)

Write-NexylUtf8File -Path (Join-Path $artifacts 'pure-isolation.log') -Text (($logLines -join "`n") + "`n")
Write-NexylJson -Path (Join-Path $artifacts 'pure-isolation.json') -Value $result

Write-Host ("baseline={0} probe={1} ({2}) restored={3} probeRemoved={4}" -f `
        $result.baselineExitCode, $result.probeExitCode, $result.probeErrorCode, $result.restoredExitCode, $result.probeRemoved)
if ($result.success) { Write-Host 'Pure isolation: PASSED (Unity reference breaks the dotnet build)'; exit 0 }
Write-Host 'Pure isolation: FAILED'
exit 1
