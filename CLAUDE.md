# Monster Card Game

Unity 6000.3.11f1, Universal Render Pipeline. A tactical monster card game on a 7 by 7 grid.

Read this file before the code. Update the code map in the same change that adds a script or changes what one does.

## Folder layout

Everything made for the game goes under `Assets/Game/`. Folders are created when their first file arrives.

| Folder | Holds |
| --- | --- |
| `Assets/Game/Scripts/Runtime/<Feature>/` | Game code |
| `Assets/Game/Scripts/Editor/<Feature>/` | Editor-only tools |
| `Assets/Game/Data/Resources/GameData/` | Cards, encounters and settings exported from the balancing sheet. Never edit by hand |
| `Tools/` | Scripts run outside Unity, and their tests in `Tools/tests/` |
| `Assets/Game/Scenes/` | Game scenes |
| `Assets/Game/Prefabs/` | Prefabs |
| `Assets/Game/Art/Models/`, `Assets/Game/Art/Textures/` | 3D models, textures and images |
| `Assets/Game/Audio/` | Music and sound effects |
| `Assets/Game/Tests/EditMode/<Feature>/` | Tests that need no running scene |
| `Assets/Game/Tests/PlayMode/<Feature>/` | Tests that need the game running |
| `Assets/Game/Tests/Support/` | Code shared by tests |

`Assets/URP/` holds what came with the Unity URP template: the sample scene, render pipeline settings, input actions and tutorial files.

Features: `Foundation`, `Data`, `Combat`, `Cards`, `Monsters`, `Enemy`, `Interface`, `Simulation`.

## Code map

| Script | Role |
| --- | --- |
| `Tools/export_balancing_sheet.py` | Checks a downloaded balancing sheet and writes the data files |
| `Tools/tests/test_export_balancing_sheet.py` | Tests of the export |
| `Assets/Game/Scripts/Runtime/Data/GameData.cs` | All loaded data, with lookups by ID |
| `Assets/Game/Scripts/Runtime/Data/Definitions.cs` | Types of a monster, card, encounter, keyword, behaviour and setting |
| `Assets/Game/Scripts/Runtime/Data/KnownIds.cs` | Behaviours, keywords, effects and settings that code depends on |
| `Assets/Game/Scripts/Runtime/Data/GridSquare.cs` | Reads a square such as D6 |
| `Assets/Game/Scripts/Runtime/Data/GameDataLoader.cs` | Loads the data files and reports every bad entry |
| `Assets/Game/Scripts/Runtime/Data/GameDataValidator.cs` | The checks on loaded data |
| `Assets/Game/Scripts/Editor/Data/CheckGameDataMenu.cs` | Game > Check game data menu |
| `Assets/Game/Tests/EditMode/Data/GameDataTests.cs` | Committed data loads; bad entries are reported |
| `Assets/Game/Tests/Support/MuteAudioDuringTests.cs` | Sets the game volume to zero while tests run, then restores it |
| `Assets/Game/Tests/EditMode/Foundation/FoundationEditModeTests.cs` | Checks that sound is muted in Edit Mode tests |
| `Assets/Game/Tests/PlayMode/Foundation/FoundationPlayModeTests.cs` | Checks that sound is muted in Play Mode tests |
| `Assets/URP/TutorialInfo/Scripts/Readme.cs` | URP template readme asset (not game code) |
| `Assets/URP/TutorialInfo/Scripts/Editor/ReadmeEditor.cs` | URP template readme inspector (not game code) |

## Balancing sheet

The [balancing sheet](https://claude.ai/artifact/WetuuFKKNQKN1d8TqCyfkq) is the source of every card, encounter and setting. To bring a change into the game, export the sheet as .xlsx (Claude Docs `read` with `{"export":{"format":"xlsx"}}`, or the download button), then run:

```
python3 Tools/export_balancing_sheet.py <sheet.xlsx>
```

It writes nothing if any entry is bad. A new behaviour, keyword, effect or setting also needs a change in `KnownIds.cs` and the script.

## Tests

Each feature has its own test assembly, named `Game.<Feature>.EditModeTests` or `Game.<Feature>.PlayModeTests`.

- A new test assembly references `Game.Tests.Support`, which mutes the game.
- Game code must not raise `AudioListener.volume` on its own during a test.
- Run only the assemblies for the features a change touches. Run everything only when asked.

In the editor: Window > General > Test Runner, then pick the feature's assembly.

The export has its own tests: `python3 -m unittest discover -s Tools/tests`.

From the command line, with the editor closed:

```
Unity -batchmode -projectPath . -runTests -testPlatform EditMode -assemblyNames Game.Foundation.EditModeTests -testResults ClaudeTests/results.xml -logFile ClaudeTests/test.log
```

## Git

- Models, textures, audio, video and fonts are stored with Git LFS (see `.gitattributes`). Run `git lfs install` once per machine.
- Add a pattern to `.gitattributes` before committing a new kind of large file.
- Commit every `.meta` file together with its asset.
