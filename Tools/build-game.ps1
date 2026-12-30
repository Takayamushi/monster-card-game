# Checks the game and builds it with the Unity editor closed, and prints a short report.
#   -Platform Windows or Android
#   -CheckOnly            run the checks and build nothing
#   -SkipChecks a,b       leave out the checks with these ids, only when asked to build anyway
# The UNITY_EDITOR environment variable can point to another Unity.exe.
# Exit codes: 0 done, 1 error, 2 stopped by a check, 3 Unity could not build,
# 4 the finished build failed its check, 5 the project is open in Unity.
param(
    [Parameter(Mandatory = $true)][ValidateSet('Windows', 'Android')][string]$Platform,
    [switch]$CheckOnly,
    [string[]]$SkipChecks
)

$ErrorActionPreference = 'Stop'
$projectPath = Split-Path -Parent $PSScriptRoot
$logFolder = Join-Path $projectPath 'ClaudeTests'
$buildsFolder = Join-Path $projectPath 'Builds'
# What Unity calls each platform on its command line. A new platform is added here.
$buildTargets = @{ Windows = 'Win64'; Android = 'Android' }
$Platform = @($buildTargets.Keys) | Where-Object { $_ -eq $Platform }

function Stop-WithMessage([string]$message, [int]$exitCode = 1) {
    Write-Host $message -ForegroundColor Red
    exit $exitCode
}

function Invoke-Unity([string]$arguments, [string]$logName) {
    $logPath = Join-Path $logFolder $logName
    Remove-Item $logPath -ErrorAction SilentlyContinue
    $allArguments = "-batchmode -projectPath `"$projectPath`" -logFile `"$logPath`" $arguments"
    $unityProcess = Start-Process -FilePath $unityEditor -ArgumentList $allArguments -PassThru
    # Reading the handle now is what makes the exit code readable later.
    $null = $unityProcess.Handle
    $unityProcess.WaitForExit()
    return $unityProcess.ExitCode
}

# Gradle, which builds the APK, connects to itself through a socket file in the temp folder. Windows
# refuses that under AppData for programs started by a packaged app, such as the Claude desktop app,
# and Gradle then stops with "Unable to establish loopback connection". So the build gets a temp folder
# in the project. Unity removes the Java option variables, so TEMP and TMP it is. They are put back
# afterwards, for a terminal that stays open.
function Invoke-UnityWithProjectTemp([string]$arguments, [string]$logName) {
    $tempFolder = Join-Path $logFolder 'temp'
    New-Item -ItemType Directory -Force -Path $tempFolder | Out-Null
    $tempBefore = $env:TEMP
    $tmpBefore = $env:TMP
    $env:TEMP = $env:TMP = $tempFolder
    try { return Invoke-Unity $arguments $logName }
    finally {
        $env:TEMP = $tempBefore
        $env:TMP = $tmpBefore
    }
}

# For a run that left no report or a failed build: the compile errors, or else the first errors.
function Write-LogErrors([string]$logName) {
    $logPath = Join-Path $logFolder $logName
    if (-not (Test-Path $logPath)) { return }
    $lines = @(Select-String -Path $logPath -Pattern 'error CS\d+' | ForEach-Object { $_.Line } | Select-Object -Unique)
    if (-not $lines) {
        $lines = @(Select-String -Path $logPath -Pattern 'Exception', 'Error building', 'BuildFailed', 'Aborting batchmode' |
            ForEach-Object { $_.Line } | Select-Object -Unique)
    }
    $lines | Select-Object -First 10 | ForEach-Object { Write-Host "  $_" }
    Write-Host "  The full log is $logPath"
}

function Get-FolderSize([string]$path) {
    $bytes = (Get-ChildItem $path -Recurse -File | Measure-Object Length -Sum).Sum
    return '{0:N1} MB' -f ($bytes / 1MB)
}

$versionFile = Join-Path $projectPath 'ProjectSettings/ProjectVersion.txt'
$editorVersion = (Select-String -Path $versionFile -Pattern '^m_EditorVersion: (.+)$').Matches[0].Groups[1].Value.Trim()
$unityEditor = $env:UNITY_EDITOR
if (-not $unityEditor) {
    $unityEditor = "$env:ProgramFiles\Unity\Hub\Editor\$editorVersion\Editor\Unity.exe"
}
if (-not (Test-Path $unityEditor)) {
    Stop-WithMessage "Unity $editorVersion was not found at $unityEditor. Set UNITY_EDITOR to the path of Unity.exe."
}

# Unity keeps this file locked while the project is open. A leftover one from a crash is not locked.
$lockFile = Join-Path $projectPath 'Temp/UnityLockfile'
if (Test-Path $lockFile) {
    try { [System.IO.File]::Open($lockFile, 'Open', 'ReadWrite', 'None').Close() }
    catch { Stop-WithMessage 'The project is open in Unity. Close it first.' 5 }
}

$branch = & git -C $projectPath rev-parse --abbrev-ref HEAD
$commit = & git -C $projectPath rev-parse --short HEAD
if ($LASTEXITCODE -ne 0) { Stop-WithMessage 'Git could not read the branch and commit.' }

New-Item -ItemType Directory -Force -Path $logFolder | Out-Null
$reportPath = Join-Path $logFolder "build-report-$Platform.txt"
Remove-Item $reportPath -ErrorAction SilentlyContinue
$logName = "build-$Platform.log"
$buildFolder = Join-Path $buildsFolder "$Platform/$(Get-Date -Format 'yyyy-MM-dd HHmmss') $commit"

$unityArguments = "-buildTarget $($buildTargets[$Platform]) -executeMethod Game.Builds.Editor.BuildCommand.Run " +
    "-buildPlatform $Platform -buildReport `"$reportPath`""
if ($CheckOnly) { $unityArguments += ' -checkOnly' }
else { $unityArguments += " -buildFolder `"$buildFolder`"" }
if ($SkipChecks) { $unityArguments += " -skipChecks `"$($SkipChecks -join ',')`"" }

$what = if ($CheckOnly) { "Checking the $Platform build" } else { "Building for $Platform" }
Write-Host "$what from $branch at $commit..."
$timer = [System.Diagnostics.Stopwatch]::StartNew()
$exitCode = if ($Platform -eq 'Android') { Invoke-UnityWithProjectTemp $unityArguments $logName }
else { Invoke-Unity $unityArguments $logName }
$timer.Stop()

if (Test-Path $reportPath) { Get-Content $reportPath -Encoding UTF8 | ForEach-Object { Write-Host $_ } }
else {
    Write-Host "Unity left no report (exit code $exitCode)." -ForegroundColor Red
    Write-LogErrors $logName
    if ($exitCode -eq 0) { $exitCode = 1 }
}
if ($exitCode -eq 3) { Write-LogErrors $logName }

if ($exitCode -eq 4 -and (Test-Path $buildFolder)) {
    Rename-Item $buildFolder "$(Split-Path -Leaf $buildFolder) FAILED"
    $buildFolder = "$buildFolder FAILED"
}

Write-Host "Branch $branch, commit $commit, took $($timer.Elapsed.ToString('hh\:mm\:ss'))."
if (-not $CheckOnly -and (Test-Path $buildFolder)) {
    Write-Host "Folder: $buildFolder ($(Get-FolderSize $buildFolder))"
    Write-Host "All builds together: $(Get-FolderSize $buildsFolder)"
}

# Unity stays on the platform it was last given, so put the editor back on Windows.
if ($Platform -eq 'Android') {
    Write-Host 'Switching Unity back to Windows...'
    if ((Invoke-Unity "-quit -buildTarget $($buildTargets['Windows'])" 'build-switch-back.log') -ne 0) {
        Write-Host 'Unity could not switch back to Windows. Switch in File > Build Profiles.' -ForegroundColor Yellow
        Write-LogErrors 'build-switch-back.log'
    }
}

if ($exitCode -eq 0) { Write-Host 'Done.' -ForegroundColor Green }
exit $exitCode
