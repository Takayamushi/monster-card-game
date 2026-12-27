# Monster Card Game

Unity 6000.3.11f1, Universal Render Pipeline. A tactical monster card game on a 7 by 7 grid.

Read this file before the code. Update the code map in the same change that adds a script or changes what one does.

## Folder layout

Everything made for the game goes under `Assets/Game/`. Folders are created when their first file arrives.

| Folder | Holds |
| --- | --- |
| `Assets/Game/Scripts/Runtime/<Feature>/` | Game code |
| `Assets/Game/Scripts/Editor/<Feature>/` | Editor-only tools |
| `Assets/Game/Data/` | Scriptable Objects built from the balancing sheet. Never edit by hand |
| `Assets/Game/Data/Source/` | The downloaded balancing sheet they are built from |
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
| `Assets/Game/Scripts/Runtime/Data/DataDefinition.cs` | What every data asset shares |
| `Assets/Game/Scripts/Runtime/Data/CardDefinition.cs` | What every card shares |
| `Assets/Game/Scripts/Runtime/Data/MonsterCard.cs` | A monster card |
| `Assets/Game/Scripts/Runtime/Data/EquipmentCard.cs` | An equipment card |
| `Assets/Game/Scripts/Runtime/Data/AbilityCard.cs` | An ability card |
| `Assets/Game/Scripts/Runtime/Data/CardEffect.cs` | A kind of effect, shared between cards, with its text template |
| `Assets/Game/Scripts/Runtime/Data/SheetEffectAttribute.cs` | Links an effect class to its sheet row and the numbers it takes |
| `Assets/Game/Scripts/Runtime/Data/CardEffectEntry.cs` | One effect on a card, with its amount and turns |
| `Assets/Game/Scripts/Runtime/Data/OneTimeEffect.cs` | Base of ability card effects |
| `Assets/Game/Scripts/Runtime/Data/WhileHeldEffect.cs` | Base of equipment effects |
| `Assets/Game/Scripts/Runtime/Data/MonsterAbilityEffect.cs` | Base of monster effects |
| `Assets/Game/Scripts/Runtime/Data/DamageEffect.cs` | One kind of effect |
| `Assets/Game/Scripts/Runtime/Data/HealEffect.cs` | One kind of effect |
| `Assets/Game/Scripts/Runtime/Data/JumpEffect.cs` | One kind of effect |
| `Assets/Game/Scripts/Runtime/Data/PushEffect.cs` | One kind of effect |
| `Assets/Game/Scripts/Runtime/Data/ChooseTargetEffect.cs` | One kind of effect |
| `Assets/Game/Scripts/Runtime/Data/HoldEffect.cs` | One kind of effect |
| `Assets/Game/Scripts/Runtime/Data/HealthBonusEffect.cs` | One kind of effect |
| `Assets/Game/Scripts/Runtime/Data/AttackBonusEffect.cs` | One kind of effect |
| `Assets/Game/Scripts/Runtime/Data/MoveBonusEffect.cs` | One kind of effect |
| `Assets/Game/Scripts/Runtime/Data/RangeBonusEffect.cs` | One kind of effect |
| `Assets/Game/Scripts/Runtime/Data/BlockDamageEffect.cs` | One kind of effect |
| `Assets/Game/Scripts/Runtime/Data/HealAllyEffect.cs` | One kind of effect |
| `Assets/Game/Scripts/Runtime/Data/EncounterDefinition.cs` | A fight |
| `Assets/Game/Scripts/Runtime/Data/EncounterType.cs` | Wild or Leader |
| `Assets/Game/Scripts/Runtime/Data/EncounterMonster.cs` | A monster and its starting square |
| `Assets/Game/Scripts/Runtime/Data/BehaviourDefinition.cs` | A monster behaviour asset |
| `Assets/Game/Scripts/Runtime/Data/MonsterBehaviour.cs` | The behaviours code knows |
| `Assets/Game/Scripts/Runtime/Data/KeywordDefinition.cs` | A monster keyword asset |
| `Assets/Game/Scripts/Runtime/Data/MonsterKeyword.cs` | The keywords code knows |
| `Assets/Game/Scripts/Runtime/Data/GameSettings.cs` | The Settings tab, one field per setting |
| `Assets/Game/Scripts/Runtime/Data/SheetSettingAttribute.cs` | Links a settings field to its sheet row |
| `Assets/Game/Scripts/Runtime/Data/GameDatabase.cs` | Lists every data asset; `GameDatabase.Load()` is the way in |
| `Assets/Game/Scripts/Editor/Data/XlsxReader.cs` | Reads the cells of an .xlsx file |
| `Assets/Game/Scripts/Editor/Data/SheetParser.cs` | Checks every entry and reports all bad ones |
| `Assets/Game/Scripts/Editor/Data/SheetRow.cs` | One row of a tab and its problems |
| `Assets/Game/Scripts/Editor/Data/SheetException.cs` | The list of bad entries |
| `Assets/Game/Scripts/Editor/Data/SheetData.cs` | The checked entries before they become assets |
| `Assets/Game/Scripts/Editor/Data/SheetEntry.cs` | One checked entry |
| `Assets/Game/Scripts/Editor/Data/EffectInSheet.cs` | An Effects row matched to its class |
| `Assets/Game/Scripts/Editor/Data/CardInSheet.cs` | A card and the effects the sheet gives it |
| `Assets/Game/Scripts/Editor/Data/CardEffectRow.cs` | A checked Card effects row |
| `Assets/Game/Scripts/Editor/Data/AssetLinks.cs` | Built assets by ID, for links between them |
| `Assets/Game/Scripts/Editor/Data/GameDataBuilder.cs` | Creates, updates and removes assets, matched by ID |
| `Assets/Game/Scripts/Editor/Data/GameDataImport.cs` | Rebuilds when the sheet file changes; Game menu |
| `Assets/Game/Tests/EditMode/Data/GameDataTests.cs` | Building assets, bad entries, committed assets match the sheet |
| `Assets/Game/Tests/EditMode/Data/SampleSheet.cs` | A small sheet the tests write and change |
| `Assets/Game/Tests/Support/MuteAudioDuringTests.cs` | Sets the game volume to zero while tests run, then restores it |
| `Assets/Game/Tests/EditMode/Foundation/FoundationEditModeTests.cs` | Checks that sound is muted in Edit Mode tests |
| `Assets/Game/Tests/PlayMode/Foundation/FoundationPlayModeTests.cs` | Checks that sound is muted in Play Mode tests |
| `Assets/URP/TutorialInfo/Scripts/Readme.cs` | URP template readme asset (not game code) |
| `Assets/URP/TutorialInfo/Scripts/Editor/ReadmeEditor.cs` | URP template readme inspector (not game code) |

## Balancing sheet

The [balancing sheet](https://claude.ai/artifact/WetuuFKKNQKN1d8TqCyfkq) is the source of every card, encounter and setting. To bring a change into the game, export the sheet as .xlsx (Claude Docs `read` with `{"export":{"format":"xlsx"}}`, or the download button) and save it as `Assets/Game/Data/Source/balancing_sheet.xlsx`. Unity rebuilds the assets when it sees the file, or use Game > Rebuild game data. With the editor closed:

```
Unity -batchmode -quit -projectPath . -executeMethod Game.Data.Editor.GameDataImport.RebuildFromCommandLine -logFile ClaudeTests/import.log
```

Commit the sheet file and the assets together. Nothing changes if any entry is bad. A new behaviour, keyword, kind of effect or setting also needs code. Cards get their effects on the Card effects tab.

## Code best practices

One type per file, named after it. Names say what they hold (`monsterKeyword`, not `kind`; `copiesPerDeck`, not `copies`). The `code-best-practices` skill has the full list.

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
