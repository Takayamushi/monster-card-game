# Monster Card Game

Unity 6000.3.11f1, Universal Render Pipeline. A tactical monster card game on a 7 by 7 grid.

Read this file before the code. Update the code map in the same change that adds a script or changes what one does.

## Folder layout

Everything made for the game goes under `Assets/Game/`. Folders are created when their first file arrives.

| Folder | Holds |
| --- | --- |
| `Assets/Game/Scripts/Runtime/<Feature>/` | Game code |
| `Assets/Game/Scripts/Editor/<Feature>/` | Editor-only tools |
| `Assets/Game/Data/` | Cards, encounters and settings exported from the balancing sheet |
| `Assets/Game/Scenes/` | Game scenes |
| `Assets/Game/Prefabs/` | Prefabs |
| `Assets/Game/Art/Models/`, `Assets/Game/Art/Textures/` | 3D models, textures and images |
| `Assets/Game/Audio/` | Music and sound effects |
| `Assets/Game/Tests/EditMode/<Feature>/` | Tests that need no running scene |
| `Assets/Game/Tests/PlayMode/<Feature>/` | Tests that need the game running |
| `Assets/Game/Tests/Support/` | Code shared by tests |

Outside `Assets/Game/`, `Assets/Scenes/`, `Assets/Settings/`, `Assets/TutorialInfo/` and the files at the root of `Assets/` come from the Unity URP template.

Features: `Foundation`, `Data`, `Combat`, `Cards`, `Monsters`, `Enemy`, `Interface`, `Simulation`.

## Code map

| Script | Role |
| --- | --- |
| `Assets/Game/Tests/Support/MuteAudioDuringTests.cs` | Sets the game volume to zero while tests run, then restores it |
| `Assets/Game/Tests/EditMode/Foundation/FoundationEditModeTests.cs` | Checks that sound is muted in Edit Mode tests |
| `Assets/Game/Tests/PlayMode/Foundation/FoundationPlayModeTests.cs` | Checks that sound is muted in Play Mode tests |
| `Assets/TutorialInfo/Scripts/Readme.cs` | URP template readme asset (not game code) |
| `Assets/TutorialInfo/Scripts/Editor/ReadmeEditor.cs` | URP template readme inspector (not game code) |

## Tests

Each feature has its own test assembly, named `Game.<Feature>.EditModeTests` or `Game.<Feature>.PlayModeTests`.

- A new test assembly references `Game.Tests.Support`, which mutes the game.
- Game code must not raise `AudioListener.volume` on its own during a test.
- Run only the assemblies for the features a change touches. Run everything only when asked.

In the editor: Window > General > Test Runner, then pick the feature's assembly.

From the command line, with the editor closed:

```
Unity -batchmode -projectPath . -runTests -testPlatform EditMode -assemblyNames Game.Foundation.EditModeTests -testResults ClaudeTests/results.xml -logFile ClaudeTests/test.log
```

## Git

- Models, textures, audio, video and fonts are stored with Git LFS (see `.gitattributes`). Run `git lfs install` once per machine.
- Add a pattern to `.gitattributes` before committing a new kind of large file.
- Commit every `.meta` file together with its asset.
