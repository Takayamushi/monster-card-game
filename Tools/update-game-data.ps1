# Rebuilds the game data from Assets/Game/Data/Source/balancing_sheet.xlsx with the Unity editor closed.
# -Test also runs the data tests. The UNITY_EDITOR environment variable can point to another Unity.exe.
param([switch]$Test)

$ErrorActionPreference = 'Stop'
$projectPath = Split-Path -Parent $PSScriptRoot
$logFolder = Join-Path $projectPath 'ClaudeTests'

function Stop-WithMessage([string]$message) {
    Write-Host $message -ForegroundColor Red
    exit 1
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
    catch { Stop-WithMessage 'The project is open in Unity. Use Game > Rebuild game data there, or close Unity.' }
}

New-Item -ItemType Directory -Force -Path $logFolder | Out-Null

function Invoke-Unity([string]$arguments, [string]$logName) {
    $logPath = Join-Path $logFolder $logName
    $allArguments = "-batchmode -projectPath `"$projectPath`" -logFile `"$logPath`" $arguments"
    $unityProcess = Start-Process -FilePath $unityEditor -ArgumentList $allArguments -PassThru
    # Reading the handle now is what makes the exit code readable later.
    $null = $unityProcess.Handle
    $unityProcess.WaitForExit()
    return $unityProcess.ExitCode
}

Write-Host 'Rebuilding the game data...'
$exitCode = Invoke-Unity '-quit -executeMethod Game.Data.Editor.GameDataImport.RebuildFromCommandLine' 'import.log'
if ($exitCode -ne 0) {
    $importLog = Join-Path $logFolder 'import.log'
    if (Test-Path $importLog) {
        Select-String -Path $importLog -Pattern 'error CS\d+', 'Exception' -Context 0, 10 | Select-Object -First 5
    }
    Stop-WithMessage "The rebuild failed. The full log is $importLog"
}

if ($Test) {
    Write-Host 'Running the data tests...'
    $resultsPath = Join-Path $logFolder 'results-data.xml'
    Remove-Item $resultsPath -ErrorAction SilentlyContinue
    $exitCode = Invoke-Unity "-runTests -testPlatform EditMode -assemblyNames Game.Data.EditModeTests -testResults `"$resultsPath`"" 'test-data.log'
    if ($exitCode -ne 0) {
        Stop-WithMessage "The data tests failed. See $resultsPath"
    }
}

Write-Host 'Game data is up to date.' -ForegroundColor Green
if (Get-Command git -ErrorAction SilentlyContinue) {
    Write-Host 'Files to commit:'
    git -C $projectPath status --short -- Assets/Game
}
