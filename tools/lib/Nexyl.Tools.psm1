# Shared helpers for the Nexyl tools scripts.
# Compatible with Windows PowerShell 5.1 and PowerShell 7 (D-037). Keep this file ASCII-only.

Set-StrictMode -Version 2.0

function Get-NexylRepoRoot {
    # tools/lib -> repository root
    return (Resolve-Path (Join-Path (Join-Path $PSScriptRoot '..') '..')).Path
}

function Test-NexylIsWindows {
    return [System.IO.Path]::DirectorySeparatorChar -eq '\'
}

function Resolve-NexylPath {
    param([Parameter(Mandatory = $true)][string]$Path)
    if ([System.IO.Path]::IsPathRooted($Path)) { return [System.IO.Path]::GetFullPath($Path) }
    return [System.IO.Path]::GetFullPath((Join-Path (Get-NexylRepoRoot) $Path))
}

function Write-NexylUtf8File {
    param(
        [Parameter(Mandatory = $true)][string]$Path,
        [Parameter(Mandatory = $true)][AllowEmptyString()][string]$Text
    )
    $dir = Split-Path -Parent $Path
    if ($dir -and -not (Test-Path $dir)) { New-Item -ItemType Directory -Force -Path $dir | Out-Null }
    $normalized = $Text -replace "`r`n", "`n"
    [System.IO.File]::WriteAllText($Path, $normalized, (New-Object System.Text.UTF8Encoding $false))
}

function Write-NexylJson {
    param(
        [Parameter(Mandatory = $true)][string]$Path,
        [Parameter(Mandatory = $true)]$Value
    )
    Write-NexylUtf8File -Path $Path -Text (($Value | ConvertTo-Json -Depth 8) + "`n")
}

function Get-NexylProjectUnityVersion {
    param([Parameter(Mandatory = $true)][string]$ProjectPath)
    $file = Join-Path (Join-Path $ProjectPath 'ProjectSettings') 'ProjectVersion.txt'
    if (-not (Test-Path $file)) { throw "ProjectVersion.txt not found: $file" }
    foreach ($line in [System.IO.File]::ReadAllLines($file)) {
        if ($line -match '^m_EditorVersion:\s*(\S+)\s*$') { return $Matches[1] }
    }
    throw "m_EditorVersion not found in $file"
}

function Resolve-NexylUnityPath {
    # Order: -UnityPath, NEXYL_UNITY_PATH, default Unity Hub folder for the project's version.
    param(
        [string]$UnityPath,
        [Parameter(Mandatory = $true)][string]$ProjectPath
    )
    if ($UnityPath) {
        if (-not (Test-Path $UnityPath)) { throw "Unity editor not found at -UnityPath: $UnityPath" }
        return (Resolve-Path $UnityPath).Path
    }
    if ($env:NEXYL_UNITY_PATH) {
        if (-not (Test-Path $env:NEXYL_UNITY_PATH)) { throw "Unity editor not found at NEXYL_UNITY_PATH: $($env:NEXYL_UNITY_PATH)" }
        return (Resolve-Path $env:NEXYL_UNITY_PATH).Path
    }
    $version = Get-NexylProjectUnityVersion -ProjectPath $ProjectPath
    if (Test-NexylIsWindows) {
        $candidate = Join-Path $env:ProgramFiles "Unity\Hub\Editor\$version\Editor\Unity.exe"
    }
    elseif (Test-Path '/Applications') {
        $candidate = "/Applications/Unity/Hub/Editor/$version/Unity.app/Contents/MacOS/Unity"
    }
    else {
        $candidate = Join-Path $HOME "Unity/Hub/Editor/$version/Editor/Unity"
    }
    if (-not (Test-Path $candidate)) {
        throw "Unity $version not found at $candidate. Install it with Unity Hub, or pass -UnityPath / set NEXYL_UNITY_PATH."
    }
    return $candidate
}

function Assert-NexylProjectNotOpen {
    param([Parameter(Mandatory = $true)][string]$ProjectPath)
    $lock = Join-Path (Join-Path $ProjectPath 'Temp') 'UnityLockfile'
    if (-not (Test-Path $lock)) { return }
    try {
        $stream = [System.IO.File]::Open($lock, 'Open', 'ReadWrite', 'None')
        $stream.Close()
    }
    catch {
        throw "The project is open in another Unity Editor ($ProjectPath). Close that Editor and run the script again."
    }
}

function ConvertTo-NexylArgumentString {
    param([string[]]$Arguments)
    $parts = @()
    foreach ($a in $Arguments) {
        if ($a -match '[\s"]') { $parts += '"' + ($a -replace '"', '\"') + '"' } else { $parts += $a }
    }
    return ($parts -join ' ')
}

function Invoke-NexylUnity {
    # Runs Unity and waits. Returns the exit code; -1 on timeout (the process is killed).
    param(
        [Parameter(Mandatory = $true)][string]$UnityPath,
        [Parameter(Mandatory = $true)][string[]]$Arguments,
        [int]$TimeoutMinutes = 30
    )
    $argString = ConvertTo-NexylArgumentString -Arguments $Arguments
    Write-Host "> Unity $argString"
    $process = Start-Process -FilePath $UnityPath -ArgumentList $argString -PassThru -NoNewWindow
    # Touching Handle keeps the process handle open, otherwise ExitCode stays empty on Windows PowerShell 5.1.
    $null = $process.Handle
    if (-not $process.WaitForExit($TimeoutMinutes * 60 * 1000)) {
        Write-Warning "Unity did not exit within $TimeoutMinutes minutes; killing it."
        try { $process.Kill() } catch { }
        return -1
    }
    $process.WaitForExit()
    return [int]$process.ExitCode
}

function Get-NexylUnityLogIssues {
    # Extracts compiler errors and warnings and Console warnings, errors and exceptions from a Unity log.
    param([Parameter(Mandatory = $true)][string]$LogFile)
    $result = [ordered]@{
        compilerErrors   = @()
        compilerWarnings = @()
        consoleErrors    = 0
        consoleWarnings  = 0
        exceptions       = 0
    }
    if (-not (Test-Path $LogFile)) { return $result }
    $seen = @{}
    foreach ($line in (Read-NexylSharedLines -Path $LogFile)) {
        if ($line -match '^(?<file>[^(]+)\((?<line>\d+),(?<col>\d+)\): (?<kind>error|warning) (?<code>[A-Z]+\d+): (?<msg>.*)$') {
            $entry = "$($Matches.file)($($Matches.line),$($Matches.col)): $($Matches.code): $($Matches.msg)"
            if ($seen.ContainsKey($entry)) { continue }
            $seen[$entry] = $true
            if ($Matches.kind -eq 'error') { $result.compilerErrors += $entry } else { $result.compilerWarnings += $entry }
            continue
        }
        if ($line -match '^UnityEngine\.Debug:(LogError|LogErrorFormat|LogAssertion|LogAssertionFormat)\b') { $result.consoleErrors++; continue }
        if ($line -match '^UnityEngine\.Debug:(LogWarning|LogWarningFormat)\b') { $result.consoleWarnings++; continue }
        if ($line -match '^UnityEngine\.Debug:LogException\b') { $result.exceptions++; continue }
    }
    return $result
}

function Read-NexylSharedLines {
    # Reads a text file that another process (for example a Unity helper process) may still hold open.
    param([Parameter(Mandatory = $true)][string]$Path)
    $lines = New-Object System.Collections.Generic.List[string]
    $stream = New-Object System.IO.FileStream($Path, [System.IO.FileMode]::Open, [System.IO.FileAccess]::Read,
        ([System.IO.FileShare]::ReadWrite -bor [System.IO.FileShare]::Delete))
    try {
        $reader = New-Object System.IO.StreamReader($stream, [System.Text.Encoding]::UTF8)
        while ($null -ne ($line = $reader.ReadLine())) { $lines.Add($line) }
        $reader.Dispose()
    }
    finally {
        $stream.Dispose()
    }
    return , $lines.ToArray()
}

function Test-NexylIssueIsNexyl {
    param([string]$Entry)
    return ($Entry -match 'com\.nexyl\.' -or $Entry -match 'Nexyl\.')
}

Export-ModuleMember -Function Get-NexylRepoRoot, Test-NexylIsWindows, Resolve-NexylPath, Write-NexylUtf8File, Write-NexylJson, `
    Get-NexylProjectUnityVersion, Resolve-NexylUnityPath, Assert-NexylProjectNotOpen, Invoke-NexylUnity, `
    Get-NexylUnityLogIssues, Test-NexylIssueIsNexyl, ConvertTo-NexylArgumentString, Read-NexylSharedLines
