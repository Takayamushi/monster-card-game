# Copies the saved deck and settings from the folder Unity used under the template names to the one under the game's
# names. It copies and never moves or overwrites, so running it again does nothing. Run it once, before the first
# Play after the names changed.
$ErrorActionPreference = 'Stop'
$oldName = 'DefaultCompany\monster-card-game'
$newName = 'Takayamushi\Monster Card Game'

$localLow = Join-Path $env:USERPROFILE 'AppData\LocalLow'
$deckFile = 'encounter-picker-deck.json'
$oldDeck = Join-Path $localLow "$oldName\$deckFile"
$newFolder = Join-Path $localLow $newName
$newDeck = Join-Path $newFolder $deckFile
if (-not (Test-Path $oldDeck)) { Write-Host 'No saved deck to copy.' }
elseif (Test-Path $newDeck) { Write-Host "A deck is already saved in $newFolder. Left as it is." }
else {
    New-Item -ItemType Directory -Force -Path $newFolder | Out-Null
    Copy-Item $oldDeck $newDeck
    Write-Host "Copied the saved deck to $newDeck"
}

# Settings are PlayerPrefs, which the editor keeps in the registry. Their value names start with the setting's key.
$oldKey = "HKCU:\Software\Unity\UnityEditor\$oldName"
$newKey = "HKCU:\Software\Unity\UnityEditor\$newName"
$settings = @()
if (Test-Path $oldKey) { $settings = @((Get-Item $oldKey).Property | Where-Object { $_ -like 'settings.*' }) }
if (-not $settings) { Write-Host 'No saved settings to copy.' }
foreach ($setting in $settings) {
    if (-not (Test-Path $newKey)) { New-Item -Path $newKey -Force | Out-Null }
    if ((Get-Item $newKey).Property -contains $setting) {
        Write-Host "$setting is already saved. Left as it is."
        continue
    }
    Copy-ItemProperty -Path $oldKey -Name $setting -Destination $newKey
    Write-Host "Copied $setting"
}
