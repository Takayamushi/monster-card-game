# Runs the whole testing step with the Unity editor closed, and prints only what is worth reading.
# It tests the features whose files differ from -Base (committed or not) and the features that use them,
# then compares a playtest session with the last saved one when fight code or data changed.
#   -Base HEAD^   for work that is already merged: the last merge
#   -All          every test assembly and the playtest, only when asked for
#   -List         say what would run and stop
# The UNITY_EDITOR environment variable can point to another Unity.exe.
param(
    [string]$Base = 'origin/main',
    [switch]$All,
    [switch]$List
)

$ErrorActionPreference = 'Stop'
$projectPath = Split-Path -Parent $PSScriptRoot
$logFolder = Join-Path $projectPath 'ClaudeTests'
$playtestFolder = Join-Path $projectPath 'Playtests'

# A change in one of these can change how a fight goes.
$fightAssemblies = 'Game.Data', 'Game.Cards.Model', 'Game.Combat.Model', 'Game.Enemy.Model',
    'Game.Simulation.Model', 'SharedEngine.Stats.Model'

function Stop-WithMessage([string]$message) {
    Write-Host $message -ForegroundColor Red
    exit 1
}

function Get-GitLines([string[]]$arguments) {
    $lines = & git -C $projectPath -c core.quotepath=false @arguments
    if ($LASTEXITCODE -ne 0) { Stop-WithMessage "git $($arguments -join ' ') failed." }
    return @($lines | Where-Object { $_ })
}

function Get-Assemblies {
    $rootLength = (Resolve-Path $projectPath).Path.Length + 1
    foreach ($file in Get-ChildItem (Join-Path $projectPath 'Assets') -Recurse -Filter '*.asmdef') {
        $definition = Get-Content $file.FullName -Raw | ConvertFrom-Json
        [pscustomobject]@{
            Name       = $definition.name
            Folder     = $file.DirectoryName.Substring($rootLength).Replace('\', '/') + '/'
            References = @($definition.references | Where-Object { $_ })
            IsTest     = $definition.name -match '(EditMode|PlayMode)Tests$'
        }
    }
}

# The assembly a changed file belongs to. Game files outside every assembly folder are matched by path.
function Get-ChangedAssembly([string]$path, $assemblies) {
    $owner = $assemblies | Where-Object { $path.StartsWith($_.Folder) } |
        Sort-Object { $_.Folder.Length } -Descending | Select-Object -First 1
    if ($owner) {
        # These editor tools have no tests of their own.
        if ($owner.Name -eq 'Game.Combat.Editor') { return 'Game.Combat.View' }
        if ($owner.Name -eq 'Game.EncounterPicker.Editor') { return 'Game.EncounterPicker.View' }
        if ($owner.Name -eq 'Game.Simulation.Editor') { return 'Game.Simulation.Model' }
        return $owner.Name
    }
    if ($path -match '^Assets/Game/Data/.*ViewSettings') { return 'Game.Combat.View' }
    if ($path -match '^Assets/Game/Data/') { return 'Game.Data' }
    if ($path -match '^Assets/Game/(Scenes|UI|Prefabs|Art|Audio)/') { return 'Game.Combat.View' }
    return $null
}

# The test assemblies that reach a changed assembly through their references.
function Get-AffectedTests([string[]]$changed, $assemblies) {
    $affected = @{}
    foreach ($name in $changed) { $affected[$name] = $true }
    do {
        $added = $false
        foreach ($assembly in $assemblies) {
            if ($affected[$assembly.Name]) { continue }
            foreach ($reference in $assembly.References) {
                if (-not $affected[$reference]) { continue }
                # Tests that borrow another feature's test data only follow when that data itself changed.
                $source = $assemblies | Where-Object { $_.Name -eq $reference }
                if ($source.IsTest -and $changed -notcontains $reference) { continue }
                $affected[$assembly.Name] = $true
                $added = $true
                break
            }
        }
    } while ($added)
    return @($assemblies | Where-Object { $_.IsTest -and $affected[$_.Name] } |
        ForEach-Object { $_.Name } | Sort-Object)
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

# For a run that produced nothing: the compile errors, or else the first exceptions.
function Write-LogErrors([string]$logName) {
    $logPath = Join-Path $logFolder $logName
    if (-not (Test-Path $logPath)) { return }
    $lines = @(Select-String -Path $logPath -Pattern 'error CS\d+' | ForEach-Object { $_.Line } | Select-Object -Unique)
    if (-not $lines) {
        $lines = @(Select-String -Path $logPath -Pattern 'Exception', 'Aborting batchmode' |
            ForEach-Object { $_.Line } | Select-Object -Unique)
    }
    $lines | Select-Object -First 10 | ForEach-Object { Write-Host "  $_" }
    Write-Host "  The full log is $logPath"
}

# Runs one test platform and returns whether everything passed.
function Invoke-Tests([string]$platform, [string[]]$assemblyNames) {
    $resultsPath = Join-Path $logFolder "results-$platform.xml"
    $logName = "test-$platform.log"
    Remove-Item $resultsPath -ErrorAction SilentlyContinue
    $exitCode = Invoke-Unity ("-runTests -testPlatform $platform -assemblyNames `"$($assemblyNames -join ';')`" " +
        "-testResults `"$resultsPath`"") $logName

    if (-not (Test-Path $resultsPath)) {
        Write-Host "$platform tests did not run (Unity exit code $exitCode)." -ForegroundColor Red
        Write-LogErrors $logName
        return $false
    }

    [xml]$results = Get-Content $resultsPath -Raw -Encoding UTF8
    $run = $results.'test-run'
    $failed = @($results.SelectNodes("//test-case[@result='Failed']"))
    $passedAll = $failed.Count -eq 0 -and [int]$run.failed -eq 0 -and [int]$run.total -gt 0
    $color = if ($passedAll) { 'Green' } else { 'Red' }
    Write-Host "$($platform): $($run.passed) passed, $($run.failed) failed, $($run.skipped) skipped" -ForegroundColor $color

    $groups = $failed | Group-Object {
        $message = $_.SelectSingleNode('failure/message')
        if ($message) { (@($message.InnerText.Trim() -split '\r?\n') | Select-Object -First 3) -join "`n" }
        else { 'No message' }
    } | Sort-Object Count -Descending
    foreach ($group in $groups) {
        Write-Host "  $($group.Count) x $($group.Name -replace "`n", "`n      ")"
        $group.Group | Select-Object -First 3 | ForEach-Object { Write-Host "      - $($_.fullname)" }
    }
    if (-not $passedAll) { Write-Host "  Full results: $resultsPath" }
    return $passedAll
}

# A session as name and value pairs, one per number, without what differs on every run.
function Get-SessionValues([string]$path) {
    $session = Get-Content $path -Raw -Encoding UTF8 | ConvertFrom-Json
    $values = @{}
    foreach ($field in $session.PSObject.Properties) {
        if ('date', 'code_version', 'note', 'number' -contains $field.Name) { continue }
        if ($field.Value -is [System.Management.Automation.PSCustomObject]) {
            foreach ($entry in $field.Value.PSObject.Properties) { $values["$($field.Name).$($entry.Name)"] = $entry.Value }
        }
        else { $values[$field.Name] = $field.Value }
    }
    return $values
}

# Plays a session, compares it with the last saved one and removes it again: recording a session is PLAYTEST.md.
function Invoke-Playtest {
    $before = @(Get-ChildItem $playtestFolder -Filter '*.json' -ErrorAction SilentlyContinue | Sort-Object Name)
    Invoke-Unity ('-quit -executeMethod Game.Simulation.Editor.PlaytestRunner.RunFromCommandLine ' +
        '-playtestNote "run-tests comparison"') 'playtest.log' | Out-Null
    $new = @(Get-ChildItem $playtestFolder -Filter '*.json' -ErrorAction SilentlyContinue |
        Where-Object { $before.Name -notcontains $_.Name })
    if (-not $new) {
        Write-Host 'The playtest session did not finish.' -ForegroundColor Red
        Write-LogErrors 'playtest.log'
        return $false
    }
    if (-not $before) {
        Write-Host "Playtest: saved $($new[0].Name); there is no earlier session to compare with."
        return $true
    }

    $last = $before[-1]
    $old = Get-SessionValues $last.FullName
    $current = Get-SessionValues $new[0].FullName
    Remove-Item $new[0].FullName
    $differences = @(@($old.Keys) + @($current.Keys) | Sort-Object -Unique |
        Where-Object { "$($old[$_])" -ne "$($current[$_])" })
    if (-not $differences) {
        Write-Host "Playtest: same as $($last.Name)." -ForegroundColor Green
    }
    else {
        # A difference is for the reader to judge: a rules or balance change is meant to move the numbers.
        Write-Host "Playtest: $($differences.Count) numbers differ from $($last.Name):" -ForegroundColor Yellow
        $differences | Select-Object -First 15 | ForEach-Object { Write-Host "  $($_): $($old[$_]) -> $($current[$_])" }
        if ($differences.Count -gt 15) { Write-Host "  and $($differences.Count - 15) more" }
    }
    return $true
}

$assemblies = @(Get-Assemblies)
$uncovered = @()
$runPlaytest = $false
if ($All) {
    $tests = @($assemblies | Where-Object { $_.IsTest } | ForEach-Object { $_.Name } | Sort-Object)
    $runPlaytest = $true
}
else {
    $mergeBase = @(Get-GitLines @('merge-base', $Base, 'HEAD'))[0]
    # Without rename detection a moved file counts at its old place and its new one.
    $files = @(Get-GitLines @('diff', '--name-only', '--no-renames', $mergeBase)) +
        @(Get-GitLines @('ls-files', '--others', '--exclude-standard'))
    $changed = @()
    foreach ($file in $files) {
        $path = $file -replace '\.meta$', ''
        # Notes are not tested, and neither is the .meta file of a folder.
        if ($path -like '*.md' -or (Test-Path (Join-Path $projectPath $path) -PathType Container)) { continue }
        $name = Get-ChangedAssembly $path $assemblies
        if ($name) { $changed += $name }
        elseif ($path -match '^(Assets|Packages|ProjectSettings)/') { $uncovered += $file }
    }
    $changed = @($changed | Sort-Object -Unique)
    $tests = @(Get-AffectedTests $changed $assemblies)
    $runPlaytest = @($changed | Where-Object { $fightAssemblies -contains $_ }).Count -gt 0
}

if ($uncovered) {
    Write-Host 'No tests are matched to these changes (use -All if they can affect the game):' -ForegroundColor Yellow
    $uncovered | Select-Object -First 10 | ForEach-Object { Write-Host "  $_" }
}
if (-not $tests) {
    Write-Host "Nothing to test compared with $Base. For work that is already merged, add -Base HEAD^"
    exit 0
}
Write-Host "Testing: $($tests -join ', ')$(if ($runPlaytest) { ', and a playtest comparison' })"
if ($List) { exit 0 }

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
    catch { Stop-WithMessage 'The project is open in Unity. Close it first.' }
}

New-Item -ItemType Directory -Force -Path $logFolder | Out-Null

$succeeded = $true
foreach ($platform in 'EditMode', 'PlayMode') {
    $selected = @($tests | Where-Object { $_.EndsWith("$($platform)Tests") })
    if ($selected -and -not (Invoke-Tests $platform $selected)) { $succeeded = $false }
}
if ($runPlaytest -and -not (Invoke-Playtest)) { $succeeded = $false }

$status = @(Get-GitLines @('status', '--short'))
if ($status) {
    Write-Host "Uncommitted files ($($status.Count)):"
    $status | Select-Object -First 15 | ForEach-Object { Write-Host "  $_" }
}
if (-not $succeeded) { exit 1 }
