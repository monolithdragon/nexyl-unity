<#
.SYNOPSIS
    Verifies the optional Unity Pipeline adapter (FR-CORE-07, D-009) with and without com.unity.pipeline.

.DESCRIPTION
    Copies the tracked files of the sandbox to artifacts/pipeline/<variant>/project (the sandbox itself is not
    touched) and checks two variants:
      A  no com.unity.pipeline             -> 0 errors / 0 warnings, Nexyl.Core.Editor.Pipeline is not compiled
      B  com.unity.pipeline -PipelineVersion -> 0 errors / 0 warnings, the adapter is compiled, and the
                                              Nexyl.Core.Editor.Pipeline.Tests (registry discovery, run) pass
    The B variant downloads the Pipeline package from the Unity registry into the copy (a developer action, not
    network traffic of Nexyl, D-018). Output: artifacts/pipeline/summary.json. Exit code 0 when both pass.

.EXAMPLE
    powershell -NoProfile -ExecutionPolicy Bypass -File tools/verify-pipeline-adapter.ps1
#>
param(
    [string]$Project = 'Sandbox/UnityLatest',
    [string]$PipelineVersion = '1.0.1',
    [string]$UnityPath,
    [string]$ArtifactsDir = 'artifacts/pipeline'
)

Set-StrictMode -Version 2.0
$ErrorActionPreference = 'Stop'
Import-Module (Join-Path $PSScriptRoot 'lib/Nexyl.Tools.psm1') -Force

$repo = Get-NexylRepoRoot
$artifacts = Resolve-NexylPath $ArtifactsDir
if (-not (Test-Path $artifacts)) { New-Item -ItemType Directory -Force -Path $artifacts | Out-Null }
$sourceRel = ($Project -replace '\\', '/').TrimEnd('/')

function New-ProjectCopy([string]$Variant, [string]$Pipeline) {
    $projectRel = "$ArtifactsDir/$Variant/project"
    $project = Resolve-NexylPath $projectRel
    if (Test-Path $project) { Remove-Item -Recurse -Force $project }
    New-Item -ItemType Directory -Force -Path $project | Out-Null

    $ErrorActionPreference = 'Continue'
    $files = @(& git -C $repo ls-files $sourceRel)
    $ErrorActionPreference = 'Stop'
    foreach ($f in $files) {
        $dest = Join-Path $project $f.Substring($sourceRel.Length + 1)
        New-Item -ItemType Directory -Force -Path (Split-Path $dest -Parent) | Out-Null
        Copy-Item -LiteralPath (Join-Path $repo $f) -Destination $dest
    }

    $manifestPath = Join-Path $project 'Packages/manifest.json'
    $packagesAbs = (Join-Path $repo 'Packages') -replace '\\', '/'
    $manifest = [IO.File]::ReadAllText($manifestPath) -replace 'file:\.\./\.\./\.\./Packages', ('file:' + $packagesAbs)
    if ($Pipeline) {
        $manifest = $manifest -replace '"dependencies":\s*\{', ('"dependencies": {' + "`n    `"com.unity.pipeline`": `"$Pipeline`",")
    }
    Write-NexylUtf8File -Path $manifestPath -Text $manifest
    $lock = Join-Path $project 'Packages/packages-lock.json'
    if (Test-Path $lock) { Remove-Item -Force $lock }
    return $projectRel
}

function Invoke-Variant([string]$Variant, [string]$Pipeline) {
    $projectRel = New-ProjectCopy $Variant $Pipeline
    $project = Resolve-NexylPath $projectRel
    $unity = Resolve-NexylUnityPath -UnityPath $UnityPath -ProjectPath $project
    $log = Join-Path $artifacts "$Variant/import.log"
    $exit = Invoke-NexylUnity -UnityPath $unity -TimeoutMinutes 40 -Arguments @(
        '-batchmode', '-quit', '-nographics', '-projectPath', $project, '-logFile', $log)
    $issues = Get-NexylUnityLogIssues -LogFile $log
    $adapter = Test-Path (Join-Path $project 'Library/ScriptAssemblies/Nexyl.Core.Editor.Pipeline.dll')

    $testsExit = $null
    if ($Pipeline) {
        & powershell -NoProfile -ExecutionPolicy Bypass -File (Join-Path $PSScriptRoot 'run-unity-tests.ps1') `
            -Project $projectRel -Platform EditMode -ArtifactsDir "$ArtifactsDir/$Variant/unity" -TestFilter 'Nexyl.Core.Editor.Pipeline.Tests' |
            ForEach-Object { Write-Host $_ }
        $testsExit = $LASTEXITCODE
    }

    $result = [ordered]@{
        variant          = $Variant
        pipeline         = $Pipeline
        importExit       = $exit
        compilerErrors   = $issues.compilerErrors
        compilerWarnings = $issues.compilerWarnings
        consoleErrors    = $issues.consoleErrors
        consoleWarnings  = $issues.consoleWarnings
        adapterCompiled  = $adapter
        testsExit        = $testsExit
    }
    $clean = ($exit -eq 0) -and ($issues.compilerErrors.Count -eq 0) -and ($issues.compilerWarnings.Count -eq 0) -and
        ($issues.consoleErrors -eq 0) -and ($issues.consoleWarnings -eq 0)
    if ($Pipeline) { $result.success = $clean -and $adapter -and ($testsExit -eq 0) } else { $result.success = $clean -and (-not $adapter) }
    Write-Host ("[{0}] pipeline={1} import={2} errors={3} warnings={4} adapterCompiled={5} tests={6} success={7}" -f $Variant,
        $Pipeline, $exit, $issues.compilerErrors.Count, $issues.compilerWarnings.Count, $adapter, $testsExit, $result.success)
    return $result
}

$a = Invoke-Variant 'A-none' ''
$b = Invoke-Variant 'B-pipeline' $PipelineVersion

$summary = [ordered]@{
    tool         = 'verify-pipeline-adapter'
    unityVersion = (Get-NexylProjectUnityVersion -ProjectPath (Resolve-NexylPath $Project))
    variants     = @($a, $b)
    success      = $a.success -and $b.success
    timestampUtc = [DateTime]::UtcNow.ToString('yyyy-MM-ddTHH:mm:ss.fffZ')
}
Write-NexylJson -Path (Join-Path $artifacts 'summary.json') -Value $summary
if ($summary.success) { Write-Host 'Pipeline adapter: PASSED'; exit 0 }
Write-Host 'Pipeline adapter: FAILED'
exit 1
