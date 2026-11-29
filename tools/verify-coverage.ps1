<#
.SYNOPSIS
    Line coverage gate for the L1 tests (D-062 8., ROADMAP P07: expression parser >= 90%).

.DESCRIPTION
    1. Runs dotnet test on src/tests/Nexyl.Pure.Tests with the coverlet collector (Cobertura output).
    2. Sums the line coverage of every class whose full name starts with one of the -Include prefixes
       (each source line counted once).
    3. Writes artifacts/coverage/summary.json (per class and total). Exit code 0 when the total is at least -Minimum.
    Compatible with Windows PowerShell 5.1 and PowerShell 7 (D-037).
#>
[CmdletBinding()]
param(
    [string[]]$Include = @('Nexyl.Inspector.Editor.Expressions'),
    [double]$Minimum = 90,
    [string]$ArtifactsDir = 'artifacts/coverage'
)

Set-StrictMode -Version 2.0
$ErrorActionPreference = 'Stop'
Import-Module (Join-Path $PSScriptRoot 'lib/Nexyl.Tools.psm1') -Force

$root = Get-NexylRepoRoot
$project = Join-Path $root 'src/tests/Nexyl.Pure.Tests/Nexyl.Pure.Tests.csproj'
$artifacts = Resolve-NexylPath $ArtifactsDir
$raw = Join-Path $artifacts 'raw'
if (Test-Path $raw) { Remove-Item -Recurse -Force $raw }

# Windows PowerShell 5.1 splits "a,b" passed with -File into one string (K-20).
$prefixes = New-Object System.Collections.Generic.List[string]
foreach ($item in $Include) { foreach ($p in ($item -split ',')) { if ($p.Trim().Length -gt 0) { $prefixes.Add($p.Trim()) } } }

$ErrorActionPreference = 'Continue'
# PathMap (src/Directory.Build.props) maps source paths to /_/, so coverlet would drop the assemblies as "without
# sources"; only the line numbers are needed here.
$output = & dotnet test $project -nologo --collect:'XPlat Code Coverage' --results-directory $raw -- `
    'DataCollectionRunSettings.DataCollectors.DataCollector.Configuration.ExcludeAssembliesWithoutSources=None' `
    'DataCollectionRunSettings.DataCollectors.DataCollector.Configuration.Include=[Nexyl.Pure]*' 2>&1 | ForEach-Object { "$_" }
$testExit = $LASTEXITCODE
$ErrorActionPreference = 'Stop'
Write-NexylUtf8File -Path (Join-Path $artifacts 'test.log') -Text (($output -join "`n") + "`n")

$result = [ordered]@{
    tool          = 'verify-coverage'
    include       = @($prefixes)
    minimum       = $Minimum
    testExitCode  = $testExit
    linesValid    = 0
    linesCovered  = 0
    lineRate      = 0.0
    classes       = @()
    success       = $false
    timestampUtc  = [DateTime]::UtcNow.ToString('yyyy-MM-ddTHH:mm:ss.fffZ')
}

$report = Get-ChildItem -Path $raw -Recurse -Filter 'coverage.cobertura.xml' -ErrorAction SilentlyContinue | Select-Object -First 1
if ($null -ne $report) {
    [xml]$xml = [IO.File]::ReadAllText($report.FullName)
    $lines = @{}
    $perClass = @{}
    foreach ($cls in $xml.SelectNodes('//class')) {
        $name = $cls.GetAttribute('name')
        $matched = $false
        foreach ($p in $prefixes) { if ($name.StartsWith($p, [StringComparison]::Ordinal)) { $matched = $true } }
        if (-not $matched) { continue }
        # Compiler-generated nested classes (name/<...>) are folded into their outer class.
        $outer = ($name -split '/')[0]
        $file = $cls.GetAttribute('filename')
        if (-not $perClass.ContainsKey($outer)) { $perClass[$outer] = @{} }
        foreach ($line in $cls.SelectNodes('lines/line')) {
            $key = $file + ':' + $line.GetAttribute('number')
            $hit = [int64]$line.GetAttribute('hits') -gt 0
            if ($lines.ContainsKey($key)) { $lines[$key] = $lines[$key] -or $hit } else { $lines[$key] = $hit }
            if ($perClass[$outer].ContainsKey($key)) { $perClass[$outer][$key] = $perClass[$outer][$key] -or $hit } else { $perClass[$outer][$key] = $hit }
        }
    }

    $covered = 0
    foreach ($v in $lines.Values) { if ($v) { $covered++ } }
    $result.linesValid = $lines.Count
    $result.linesCovered = $covered
    if ($lines.Count -gt 0) { $result.lineRate = [Math]::Round(100.0 * $covered / $lines.Count, 2) }

    $classes = New-Object System.Collections.Generic.List[object]
    foreach ($name in ($perClass.Keys | Sort-Object)) {
        $c = 0
        foreach ($v in $perClass[$name].Values) { if ($v) { $c++ } }
        $n = $perClass[$name].Count
        $rate = 0.0
        if ($n -gt 0) { $rate = [Math]::Round(100.0 * $c / $n, 2) }
        $classes.Add([ordered]@{ name = $name; linesValid = $n; linesCovered = $c; lineRate = $rate })
    }
    $result.classes = $classes.ToArray()
}

$result.success = ($testExit -eq 0) -and ($result.linesValid -gt 0) -and ($result.lineRate -ge $Minimum)
Write-NexylJson -Path (Join-Path $artifacts 'summary.json') -Value $result

foreach ($c in $result.classes) { Write-Host ("  {0,-60} {1,4}/{2,-4} {3,6}%" -f $c.name, $c.linesCovered, $c.linesValid, $c.lineRate) }
Write-Host ("tests={0} lines={1}/{2} lineRate={3}% minimum={4}%" -f $testExit, $result.linesCovered, $result.linesValid, $result.lineRate, $Minimum)
if ($result.success) { Write-Host 'Coverage: PASSED'; exit 0 }
Write-Host 'Coverage: FAILED'
exit 1
