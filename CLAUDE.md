# Monster Card Game

Unity 6000.3.11f1, Universal Render Pipeline. A tactical monster card game on a 7 by 7 grid.

Read this file before the code. Update the code map in the same change that adds a script or changes what one does. Scripts in `Assets/SharedEngine/` are mapped in the `README.md` of their system's folder, not here.

## Folder layout

Everything made for the game goes under `Assets/Game/`. Folders are created when their first file arrives.

| Folder | Holds |
| --- | --- |
| `Assets/Game/Scripts/Runtime/<Feature>/` | Game code |
| `Assets/Game/Scripts/Editor/<Feature>/` | Editor-only tools |
| `Assets/Game/Data/` | Scriptable Objects with modifiable data. Cards and card effects (`Cards/`, `CardEffects/`) are edited in the Card Editor. Those built from the balancing sheet are never edited by hand; view settings such as `BoardViewSettings`, the world map in `WorldMap/` and the zones in `Zones/` are edited in Unity |
| `Assets/Game/Data/Stats/` | Stat definitions, made by hand. Stat sets are inside the card, encounter and settings assets, filled by the Card Editor or the import |
| `Assets/Game/Data/Source/` | The downloaded balancing sheet they are built from |
| `Assets/Game/Scenes/` | Game scenes |
| `Assets/Game/UI/<Feature>/` | UI Toolkit layouts, style sheets, fonts and panel settings |
| `Assets/Game/Prefabs/` | Prefabs |
| `Assets/Game/Art/Models/`, `Assets/Game/Art/Textures/`, `Assets/Game/Art/Materials/` | 3D models, textures, images and materials |
| `Assets/Game/Audio/` | Music and sound effects |
| `Assets/Game/Tests/EditMode/<Feature>/` | Tests that need no running scene |
| `Assets/Game/Tests/PlayMode/<Feature>/` | Tests that need the game running |
| `Assets/Game/Tests/Support/` | Code shared by tests |

`Assets/SharedEngine/` holds systems that several games can use, one folder per system. Nothing in it refers to this game: read [its README](Assets/SharedEngine/README.md) before adding to it.

`Assets/URP/` holds what came with the Unity URP template: the sample scene, render pipeline settings, input actions and tutorial files.

Features: `Foundation`, `Data`, `Combat`, `Cards`, `Monsters`, `Enemy`, `Interface`, `Simulation`, `EncounterPicker`, `MainMenu`, `Settings`, `WorldMap`, `Zones`, `Dialogue`, `OverworldMenu`, `Builds`.

## Code map

| Script | Role |
| --- | --- |
| `Assets/Game/Scripts/Runtime/Data/DataDefinition.cs` | What every data asset shares |
| `Assets/Game/Scripts/Runtime/Data/CardDefinition.cs` | What every card shares: card stat set, default copies, status and the effects it is made of |
| `Assets/Game/Scripts/Runtime/Data/StatReferences.cs` | Names each stat of heroes, creatures and cards for code; its asset and the stats are in `Data/Stats` |
| `Assets/Game/Scripts/Runtime/Data/CombatStatSets.cs` | Which stats a hero, creature and card stat set has; fills and reads them |
| `Assets/Game/Scripts/Runtime/Data/IStatSetOwner.cs` | An asset with stat sets saved inside it |
| `Assets/Game/Scripts/Runtime/Data/MonsterCard.cs` | A monster card, with the creature stat set and the items it drops |
| `Assets/Game/Scripts/Runtime/Data/EquipmentCard.cs` | An equipment card |
| `Assets/Game/Scripts/Runtime/Data/AbilityCard.cs` | An ability card |
| `Assets/Game/Scripts/Runtime/Data/CardAbilityDefinition.cs` | One ability of one card, with its text; saved inside the card with its effects |
| `Assets/Game/Scripts/Runtime/Data/CardAbilityScript.cs` | Base of what a card ability does, shared between cards |
| `Assets/Game/Scripts/Runtime/Data/CardEffectDefinition.cs` | An effect cards are made of, such as Damage: script, stat, change, length and text |
| `Assets/Game/Scripts/Runtime/Data/CardEffectEntry.cs` | One effect on one card, with its amount and turns |
| `Assets/Game/Scripts/Runtime/Data/CardType.cs` | Monster, equipment or ability |
| `Assets/Game/Scripts/Runtime/Data/CardStatus.cs` | How far a card is agreed |
| `Assets/Game/Scripts/Runtime/Data/StatChangeType.cs` | Add, subtract or set to zero |
| `Assets/Game/Scripts/Runtime/Data/CardScriptAttribute.cs` | A script's name in the Card Editor, the numbers it takes and whether it changes stats |
| `Assets/Game/Scripts/Runtime/Data/EncounterDefinition.cs` | A fight. A Leader has the enemy hero's stat set and names its enemy deck and AI |
| `Assets/Game/Scripts/Runtime/Data/EncounterType.cs` | Wild or Leader |
| `Assets/Game/Scripts/Runtime/Data/EncounterMonster.cs` | A monster and its starting square |
| `Assets/Game/Scripts/Runtime/Data/EnemyDeck.cs` | The preset deck of an enemy hero |
| `Assets/Game/Scripts/Runtime/Data/EnemyDeckCard.cs` | A card in an enemy deck, with its copies and how many start in hand |
| `Assets/Game/Scripts/Runtime/Data/EnemyAiTemplate.cs` | How an enemy hero decides: its priorities in order, and the round it stops being careful |
| `Assets/Game/Scripts/Runtime/Data/HeroPriorityType.cs` | The priorities code knows |
| `Assets/Game/Scripts/Runtime/Data/BehaviourDefinition.cs` | A monster behaviour asset |
| `Assets/Game/Scripts/Runtime/Data/MonsterBehaviour.cs` | The behaviours code knows |
| `Assets/Game/Scripts/Runtime/Data/KeywordDefinition.cs` | A monster keyword asset, with its balance points |
| `Assets/Game/Scripts/Runtime/Data/MonsterKeyword.cs` | The keywords code knows |
| `Assets/Game/Scripts/Runtime/Data/AllowedTarget.cs` | Which pieces an ability card can be used on |
| `Assets/Game/Scripts/Runtime/Data/GameSettings.cs` | The Settings tab, one field per setting, and the player hero's stat set |
| `Assets/Game/Scripts/Runtime/Data/SheetSettingAttribute.cs` | Links a settings field to its sheet row |
| `Assets/Game/Scripts/Runtime/Data/GameDatabase.cs` | Lists every data asset; `GameDatabase.Load()` is the way in |
| `Assets/Game/Scripts/Runtime/Data/ISheetAsset.cs` | The ID and name of every imported asset |
| `Assets/Game/Scripts/Runtime/Data/GameItemDefinition.cs` | An item from the sheet, with its category |
| `Assets/Game/Scripts/Runtime/Data/GameItemCategory.cs` | Monster part, magical item or material item |
| `Assets/Game/Scripts/Runtime/Data/CardGameItemData.cs` | Stands for a card as a recipe's output; saved inside the recipe |
| `Assets/Game/Scripts/Runtime/Data/SaveFolder.cs` | Where saved files go; tests point it elsewhere |
| `Assets/Game/Scripts/Runtime/Cards/Model/CardInstance.cs` | One copy of a card in a fight, with its own number and stats |
| `Assets/Game/Scripts/Runtime/Cards/Model/CardPiles.cs` | A side's deck, hand and discard pile; drawing and reshuffling |
| `Assets/Game/Scripts/Runtime/Cards/Model/ShuffleRandom.cs` | Seeded random order that can be copied |
| `Assets/Game/Scripts/Runtime/Cards/Model/DeckList.cs` | The deck of one side and its chosen starting hand |
| `Assets/Game/Scripts/Runtime/Cards/Model/DeckProblem.cs` | Why a deck is not allowed |
| `Assets/Game/Scripts/Runtime/Cards/Model/DeckRules.cs` | Deck size, copy limits by card type and the starting hand |
| `Assets/Game/Scripts/Runtime/Cards/Model/DeckDraft.cs` | A deck being built: adding, removing, the starting hand, saving and unsaved changes |
| `Assets/Game/Scripts/Runtime/Cards/Model/CardSorting.cs` | Cards listed by mana cost, then name |
| `Assets/Game/Scripts/Runtime/Cards/Model/PrototypeDeck.cs` | The player's deck until they save their own |
| `Assets/Game/Scripts/Runtime/Cards/Model/EncounterPickerDeck.cs` | The deck saved for the Encounter picker, or the prototype deck; read from its file when first needed, written on Save |
| `Assets/Game/Scripts/Runtime/Cards/Model/DeckFile.cs` | What a saved deck file holds |
| `Assets/Game/Scripts/Runtime/Cards/Model/DeckFileCard.cs` | A card in that file, by ID and name |
| `Assets/Game/Scripts/Runtime/Cards/Model/DeckStore.cs` | Writes and reads one deck file, given its name |
| `Assets/Game/Scripts/Runtime/Cards/Model/DeckRepair.cs` | Fits a saved deck to the current cards and rules |
| `Assets/Game/Scripts/Runtime/Cards/Model/DeckChanges.cs` | What that removed, added to the hand or moved out of it |
| `Assets/Game/Scripts/Runtime/Cards/View/CardTypeLook.cs` | Name, shape and colours of each card type |
| `Assets/Game/Scripts/Runtime/Cards/View/CardIcon.cs` | Paints card type shapes, the heart and swords |
| `Assets/Game/Scripts/Runtime/Cards/View/CardIconShape.cs` | Those shapes |
| `Assets/Game/Scripts/Runtime/Cards/View/OutlineShape.cs` | Paints dashed and glowing outlines |
| `Assets/Game/Scripts/Runtime/Cards/View/CardText.cs` | A card's kind line, rules and monster values |
| `Assets/Game/Scripts/Runtime/Cards/View/OutlineButton.cs` | A button that can be dashed, ringed and hold a button name, for screens that move their own cursor |
| `Assets/Game/Scripts/Runtime/Cards/View/DeckBuilderView.cs` | The deck builder screen; its layouts are in `UI/Cards` |
| `Assets/Game/Scripts/Runtime/Cards/View/DeckCardView.cs` | One card in the list of all cards |
| `Assets/Game/Scripts/Runtime/Cards/View/CardPreviewView.cs` | The selected card in full, with add and remove |
| `Assets/Game/Scripts/Runtime/Cards/View/DeckPanelView.cs` | The deck, starting hand, Clear and Save |
| `Assets/Game/Scripts/Runtime/Cards/View/LeaveDialogView.cs` | The "Save your changes?" prompt |
| `Assets/Game/Scripts/Runtime/Cards/View/SaveDialogView.cs` | The "Save your deck?" question before saving and leaving |
| `Assets/Game/Scripts/Runtime/Cards/View/CardTypeFilter.cs` | The tabs |
| `Assets/Game/Scripts/Runtime/Cards/View/DeckTarget.cs` | Something that can be pressed in the deck panel |
| `Assets/Game/Scripts/Runtime/Cards/View/DeckTargetType.cs` | Those kinds |
| `Assets/Game/Scripts/Runtime/Cards/View/LeaveChoice.cs` | The prompt's answers |
| `Assets/Game/Scripts/Runtime/Cards/Controller/DeckBuilderController.cs` | Runs the deck builder: the cursor, the inputs, the button names and what was saved |
| `Assets/Game/Scripts/Runtime/Cards/Controller/DeckBuilderKeys.cs` | Its keys and gamepad buttons, and their names |
| `Assets/Game/Scripts/Runtime/Cards/Controller/DeckBuilderCommand.cs` | What they ask for |
| `Assets/Game/Scripts/Runtime/Combat/Model/CombatSide.cs` | Player or enemy |
| `Assets/Game/Scripts/Runtime/Combat/Model/EncounterPhase.cs` | Placing the hero, fighting, won or lost |
| `Assets/Game/Scripts/Runtime/Combat/Model/CombatGrid.cs` | Squares, which piece is on each, neighbours and distance |
| `Assets/Game/Scripts/Runtime/Combat/Model/Piece.cs` | What heroes and monsters share: number, side, square, equipment and stats from a stat set |
| `Assets/Game/Scripts/Runtime/Combat/Model/HeroPiece.cs` | A hero, built from its stat set; holds mana |
| `Assets/Game/Scripts/Runtime/Combat/Model/MonsterPiece.cs` | A monster, built from its card's creature stat set, with hold and chosen target |
| `Assets/Game/Scripts/Runtime/Combat/Model/Encounter.cs` | A running fight with each side's cards. Checks and performs actions, deals damage, and can be copied |
| `Assets/Game/Scripts/Runtime/Combat/Model/CombatAction.cs` | Base of every action: a check, then the change |
| `Assets/Game/Scripts/Runtime/Combat/Model/ActionRefusal.cs` | The reasons an action can be refused |
| `Assets/Game/Scripts/Runtime/Combat/Model/ActionReport.cs` | The answer to an action: the refusal, or the list of results |
| `Assets/Game/Scripts/Runtime/Combat/Model/CombatResult.cs` | Base of everything that can happen in a fight |
| `Assets/Game/Scripts/Runtime/Combat/Model/PlaceHeroAction.cs` | Puts the player's hero on a starting square |
| `Assets/Game/Scripts/Runtime/Combat/Model/PiecePlacedResult.cs` | A piece entered the grid |
| `Assets/Game/Scripts/Runtime/Combat/Model/TurnStep.cs` | The four steps of a round |
| `Assets/Game/Scripts/Runtime/Combat/Model/TurnOrder.cs` | The current round and turn, and which monster acts next |
| `Assets/Game/Scripts/Runtime/Combat/Model/TurnStartedResult.cs` | A piece's turn began |
| `Assets/Game/Scripts/Runtime/Combat/Model/EndHeroTurnAction.cs` | Ends a hero's turn |
| `Assets/Game/Scripts/Runtime/Combat/Model/TakeMonsterTurnAction.cs` | Lets the next monster act on its own behaviour |
| `Assets/Game/Scripts/Runtime/Combat/Model/PathFinder.cs` | Reachable squares and the shortest path |
| `Assets/Game/Scripts/Runtime/Combat/Model/WalkMap.cs` | The squares found by walking outwards, with the path to each |
| `Assets/Game/Scripts/Runtime/Combat/Model/PieceMovement.cs` | Every walk, push and jump goes through here, so Watchful monsters notice them |
| `Assets/Game/Scripts/Runtime/Combat/Model/MoveAction.cs` | A hero moves along the shortest path |
| `Assets/Game/Scripts/Runtime/Combat/Model/AttackAction.cs` | A hero attacks an opponent in range |
| `Assets/Game/Scripts/Runtime/Combat/Model/Monsters/MonsterPlanner.cs` | Plans a monster's turn. The rules of new behaviours are added here |
| `Assets/Game/Scripts/Runtime/Combat/Model/Monsters/MonsterPlan.cs` | A walk, then an attack, a heal or nothing |
| `Assets/Game/Scripts/Runtime/Combat/Model/Monsters/MonsterActType.cs` | Attack, heal or nothing |
| `Assets/Game/Scripts/Runtime/Combat/Model/Monsters/MonsterGoal.cs` | Who a behaviour goes for and where it wants to stand |
| `Assets/Game/Scripts/Runtime/Combat/Model/Monsters/MonsterOutlook.cs` | The grid as one monster sees it: opponents, allies and where it can walk |
| `Assets/Game/Scripts/Runtime/Combat/Model/Monsters/TargetOrder.cs` | Ties between targets: less health, then placed first |
| `Assets/Game/Scripts/Runtime/Combat/Model/Monsters/BehaviourRules.cs` | Base of every behaviour's rules |
| `Assets/Game/Scripts/Runtime/Combat/Model/Monsters/HunterRules.cs` | Hunter |
| `Assets/Game/Scripts/Runtime/Combat/Model/Monsters/GuardianRules.cs` | Guardian |
| `Assets/Game/Scripts/Runtime/Combat/Model/Monsters/SniperRules.cs` | Sniper |
| `Assets/Game/Scripts/Runtime/Combat/Model/Monsters/StalkerRules.cs` | Stalker |
| `Assets/Game/Scripts/Runtime/Combat/Model/Monsters/SupporterRules.cs` | Supporter |
| `Assets/Game/Scripts/Runtime/Combat/Model/Monsters/ChosenTargetRules.cs` | Goes for the target an ability card chose |
| `Assets/Game/Scripts/Runtime/Combat/Model/Monsters/MonsterTurn.cs` | Plans a turn and carries it out |
| `Assets/Game/Scripts/Runtime/Combat/Model/Monsters/MonsterTurnPreview.cs` | What one monster will do next |
| `Assets/Game/Scripts/Runtime/Combat/Model/Monsters/MonsterTurnPreviews.cs` | Plays the coming monster turns on a copy; use `Encounter.PreviewMonsterTurns()` |
| `Assets/Game/Scripts/Runtime/Combat/Model/PieceAttackedResult.cs` | A piece attacked another |
| `Assets/Game/Scripts/Runtime/Combat/Model/WatchfulHitResult.cs` | A Watchful monster hit a piece that moved next to it |
| `Assets/Game/Scripts/Runtime/Combat/Model/PieceMovedResult.cs` | A piece moved, with its path |
| `Assets/Game/Scripts/Runtime/Combat/Model/PieceDamagedResult.cs` | A piece lost health |
| `Assets/Game/Scripts/Runtime/Combat/Model/PieceDefeatedResult.cs` | A piece left the grid |
| `Assets/Game/Scripts/Runtime/Combat/Model/EncounterOutcome.cs` | Decides whether the fight is won, lost or going |
| `Assets/Game/Scripts/Runtime/Combat/Model/EncounterEndedResult.cs` | The fight is over, and who won |
| `Assets/Game/Scripts/Runtime/Combat/Model/SideCards.cs` | One side's card piles |
| `Assets/Game/Scripts/Runtime/Combat/Model/PlayCardAction.cs` | Base of playing a card: turn, hand and mana checks, then running its abilities |
| `Assets/Game/Scripts/Runtime/Combat/Model/PlayMonsterAction.cs` | Places a monster near the hero |
| `Assets/Game/Scripts/Runtime/Combat/Model/PlayEquipmentAction.cs` | Gives equipment to the hero or an own monster |
| `Assets/Game/Scripts/Runtime/Combat/Model/PlayAbilityAction.cs` | Checks the target, then runs the card's abilities in order |
| `Assets/Game/Scripts/Runtime/Combat/Model/CardPlayCheck.cs` | Whether a card can be played on anything; use `Encounter.CheckCard()` |
| `Assets/Game/Scripts/Runtime/Combat/Model/PlayerActionOptions.cs` | Every allowed walk, attack, placement and card play by target, and why a square is none |
| `Assets/Game/Scripts/Runtime/Combat/Model/PlayerActionOption.cs` | One of those: the action and what it is aimed at |
| `Assets/Game/Scripts/Runtime/Combat/Model/ActionPreview.cs` | What an action would do, on a copy; use `Encounter.PreviewAction()` |
| `Assets/Game/Scripts/Runtime/Combat/Model/PieceAbilityOwner.cs` | Holds a piece's ability system, inside the Combat model only |
| `Assets/Game/Scripts/Runtime/Combat/Model/CardAbilities/CombatAbilityScript.cs` | Base of the scripts on the grid: the reason for a refusal, then the change |
| `Assets/Game/Scripts/Runtime/Combat/Model/CardAbilities/CombatAbilityContext.cs` | One use of an ability: the fight, who uses it, the card and the target |
| `Assets/Game/Scripts/Runtime/Combat/Model/CardAbilities/CombatAbilityEffects.cs` | Tells from an effect's stats whether it damages, heals or holds |
| `Assets/Game/Scripts/Runtime/Combat/Model/CardAbilities/ChangeStatsScript.cs` | Applies effects to the pieces found from the main target; splash and bounce derive from it |
| `Assets/Game/Scripts/Runtime/Combat/Model/CardAbilities/SummonCreatureScript.cs` | Places a monster near the hero |
| `Assets/Game/Scripts/Runtime/Combat/Model/CardAbilities/EquipItemScript.cs` | Gives equipment to the hero or an own monster |
| `Assets/Game/Scripts/Runtime/Combat/Model/CardAbilities/JumpScript.cs` | The hero jumps |
| `Assets/Game/Scripts/Runtime/Combat/Model/CardAbilities/PushScript.cs` | Push, zig-zag off the line, through pieces |
| `Assets/Game/Scripts/Runtime/Combat/Model/CardAbilities/ChooseTargetScript.cs` | Tells a monster which opponent to attack |
| `Assets/Game/Scripts/Runtime/Combat/Model/ManaChangedResult.cs` | Mana was refilled or spent |
| `Assets/Game/Scripts/Runtime/Combat/Model/CardDrawnResult.cs` | A card was drawn |
| `Assets/Game/Scripts/Runtime/Combat/Model/DiscardPileShuffledResult.cs` | The discard pile became the deck |
| `Assets/Game/Scripts/Runtime/Combat/Model/CardPlayedResult.cs` | A card left a hand |
| `Assets/Game/Scripts/Runtime/Combat/Model/CardDiscardedResult.cs` | A card went to the discard pile |
| `Assets/Game/Scripts/Runtime/Combat/Model/CardEquippedResult.cs` | A piece got equipment |
| `Assets/Game/Scripts/Runtime/Combat/Model/PieceHealedResult.cs` | A piece got health back |
| `Assets/Game/Scripts/Runtime/Combat/Model/PieceJumpedResult.cs` | A piece jumped |
| `Assets/Game/Scripts/Runtime/Combat/Model/PiecePushedResult.cs` | A piece was pushed, with its path |
| `Assets/Game/Scripts/Runtime/Combat/Model/PieceHeldResult.cs` | A monster was held |
| `Assets/Game/Scripts/Runtime/Combat/Model/TargetChosenResult.cs` | A monster was given a target |
| `Assets/Game/Scripts/Runtime/Combat/Model/AssemblyInfo.cs` | Lets the combat and enemy tests place monsters directly |
| `Assets/Game/Scripts/Runtime/Enemy/Model/HeroPlanner.cs` | The way in: `ChooseNextAction(encounter, enemyAiTemplate)` gives a hero's next action, for either side |
| `Assets/Game/Scripts/Runtime/Enemy/Model/HeroOutlook.cs` | What a hero may know: the grid, its own hand and mana. Tries actions on a copy; never gives out the fight itself |
| `Assets/Game/Scripts/Runtime/Enemy/Model/DangerEstimate.cs` | How much damage pieces could do to a square next round |
| `Assets/Game/Scripts/Runtime/Enemy/Model/AssemblyInfo.cs` | Lets the enemy tests see the rules |
| `Assets/Game/Scripts/Runtime/Enemy/Model/Priorities/HeroPriority.cs` | Base of every priority: an action, or nothing |
| `Assets/Game/Scripts/Runtime/Enemy/Model/Priorities/HeroPriorities.cs` | The rules of each priority; new priorities are added here |
| `Assets/Game/Scripts/Runtime/Enemy/Model/Priorities/WinNowPriority.cs` | Defeats the opposing hero this turn, with cards if needed |
| `Assets/Game/Scripts/Runtime/Enemy/Model/Priorities/StayAlivePriority.cs` | Only in danger: attack, walk away, play a card or jump |
| `Assets/Game/Scripts/Runtime/Enemy/Model/Priorities/PlaceMonsterPriority.cs` | Which monster to place, and where |
| `Assets/Game/Scripts/Runtime/Enemy/Model/Priorities/PlayCardPriority.cs` | Plays the first useful card |
| `Assets/Game/Scripts/Runtime/Enemy/Model/Priorities/AttackPriority.cs` | Which piece to attack, and from where |
| `Assets/Game/Scripts/Runtime/Enemy/Model/Priorities/AttackOption.cs` | One attack it could make, and the grid after it |
| `Assets/Game/Scripts/Runtime/Enemy/Model/Priorities/WalkCloserPriority.cs` | Goes for the nearest opponent |
| `Assets/Game/Scripts/Runtime/Enemy/Model/CardUses/CardUse.cs` | Base of the rules per effect: when a card is useful, and on what |
| `Assets/Game/Scripts/Runtime/Enemy/Model/CardUses/AbilityPurpose.cs` | What an ability can be for; new purposes are added here |
| `Assets/Game/Scripts/Runtime/Enemy/Model/CardUses/CardPurpose.cs` | One purpose of a card and how much |
| `Assets/Game/Scripts/Runtime/Enemy/Model/CardUses/AbilityPurposes.cs` | Tells a card's purposes from its scripts and stats |
| `Assets/Game/Scripts/Runtime/Enemy/Model/CardUses/CardUses.cs` | The rule of each purpose, in the order cards are played |
| `Assets/Game/Scripts/Runtime/Enemy/Model/CardUses/CardPlays.cs` | Every allowed way to play a card |
| `Assets/Game/Scripts/Runtime/Enemy/Model/CardUses/DamageCardUse.cs` | Damage |
| `Assets/Game/Scripts/Runtime/Enemy/Model/CardUses/ChooseTargetCardUse.cs` | Choose target |
| `Assets/Game/Scripts/Runtime/Enemy/Model/CardUses/HoldCardUse.cs` | Hold |
| `Assets/Game/Scripts/Runtime/Enemy/Model/CardUses/HealCardUse.cs` | Heal |
| `Assets/Game/Scripts/Runtime/Enemy/Model/CardUses/FightingEquipmentUse.cs` | Attack, move and range bonuses |
| `Assets/Game/Scripts/Runtime/Enemy/Model/CardUses/ProtectingEquipmentUse.cs` | Health bonus and block damage |
| `Assets/Game/Scripts/Runtime/Enemy/Model/CardUses/EscapeCardUse.cs` | Push and jump: kept until the hero is in danger |
| `Assets/Game/Scripts/Runtime/Combat/View/BoardViewSettings.cs` | How the board looks: camera angle, distance and colours |
| `Assets/Game/Scripts/Runtime/Combat/View/BoardLayout.cs` | Where each square is in the world |
| `Assets/Game/Scripts/Runtime/Combat/View/BoardView.cs` | Draws the squares and frame |
| `Assets/Game/Scripts/Runtime/Combat/View/BoardCameraOrbit.cs` | Where the camera is, circling the board at the set distance, or stepped back to fit part of the screen |
| `Assets/Game/Scripts/Runtime/Combat/View/BoardCamera.cs` | Applies the view settings to the camera |
| `Assets/Game/Scripts/Runtime/Combat/View/PlainMeshes.cs` | Makes the boxes, cones, stars and balls |
| `Assets/Game/Scripts/Runtime/Combat/View/PlainShapeBuilder.cs` | The plain silhouette of each monster and hero, and the bases |
| `Assets/Game/Scripts/Runtime/Combat/View/PieceView.cs` | One piece on the board |
| `Assets/Game/Scripts/Runtime/Combat/View/BadgeShape.cs` | Paints a round or pointed badge outline |
| `Assets/Game/Scripts/Runtime/Combat/View/PieceBadgeView.cs` | The health badge under a piece |
| `Assets/Game/Scripts/Runtime/Combat/View/CombatView.cs` | Creates the board and pieces from the running fight, and places badges and labels |
| `Assets/Game/Scripts/Runtime/Combat/View/CombatPlayback.cs` | Animates the results of an action, one at a time |
| `Assets/Game/Scripts/Runtime/Combat/View/EffectLabelKind.cs` | Damage, heal, defeated or Watchful |
| `Assets/Game/Scripts/Runtime/Combat/View/EffectLabelView.cs` | A number or word over a piece |
| `Assets/Game/Scripts/Runtime/Combat/View/BurstShape.cs` | Paints the burst behind a damage number |
| `Assets/Game/Scripts/Runtime/Combat/View/CombatHudView.cs` | The interface over the board: its parts, and the pointer on the board |
| `Assets/Game/Scripts/Runtime/Combat/View/HandView.cs` | The hand: cards, scrolling and swiping |
| `Assets/Game/Scripts/Runtime/Combat/View/HandCardView.cs` | One card in hand |
| `Assets/Game/Scripts/Runtime/Combat/View/HandCardState.cs` | A card and whether it can be played |
| `Assets/Game/Scripts/Runtime/Combat/View/HandLayout.cs` | Where the cards of the hand go |
| `Assets/Game/Scripts/Runtime/Combat/View/DetailsPanelView.cs` | Everything about the open card or piece |
| `Assets/Game/Scripts/Runtime/Combat/View/HeroPanelView.cs` | Your health, mana, move and attack |
| `Assets/Game/Scripts/Runtime/Combat/View/HeroPanelState.cs` | What that panel shows |
| `Assets/Game/Scripts/Runtime/Combat/View/TurnPanelView.cs` | Deck and discard counts, the End turn button and the result panel |
| `Assets/Game/Scripts/Runtime/Combat/View/LeaveFightView.cs` | The Encounters button and the question before leaving a fight |
| `Assets/Game/Scripts/Runtime/Combat/View/EncounterMenuView.cs` | The menu button top right and the menu it opens over the fight |
| `Assets/Game/Scripts/Runtime/Combat/View/EncounterMenuButton.cs` | Settings or Quit game |
| `Assets/Game/Scripts/Runtime/Combat/View/TurnStripView.cs` | The steps of a round and its number |
| `Assets/Game/Scripts/Runtime/Combat/View/PieceName.cs` | What a piece is called on screen |
| `Assets/Game/Scripts/Runtime/Combat/View/ManaPip.cs` | Paints one mana pip |
| `Assets/Game/Scripts/Runtime/Combat/View/ManaPipState.cs` | Available, would spend, spent or later |
| `Assets/Game/Scripts/Runtime/Combat/View/Aiming/AimPictureReader.cs` | Reads the result of the aimed action into marks and words |
| `Assets/Game/Scripts/Runtime/Combat/View/Aiming/AimPicture.cs` | Everything shown on the board while aiming |
| `Assets/Game/Scripts/Runtime/Combat/View/Aiming/AimAmountMark.cs` | Damage or healing on one square |
| `Assets/Game/Scripts/Runtime/Combat/View/Aiming/AimWordMark.cs` | A word over a square |
| `Assets/Game/Scripts/Runtime/Combat/View/Aiming/AimArrowMark.cs` | An arrow from one square to another |
| `Assets/Game/Scripts/Runtime/Combat/View/Aiming/AimText.cs` | Every word shown while aiming |
| `Assets/Game/Scripts/Runtime/Combat/View/Aiming/AimPrompt.cs` | One button and what it does now |
| `Assets/Game/Scripts/Runtime/Combat/View/Aiming/AimPanelView.cs` | The panel on the right: title, instruction, result and buttons |
| `Assets/Game/Scripts/Runtime/Combat/View/Aiming/AimMarksView.cs` | Draws the amounts, words, arrows and walk over the board |
| `Assets/Game/Scripts/Runtime/Combat/View/Aiming/AimGroundView.cs` | Draws the lit squares, brackets and outlines on the board |
| `Assets/Game/Scripts/Runtime/Combat/View/Aiming/CardDragView.cs` | The dotted line and ring while a card is dragged |
| `Assets/Game/Scripts/Runtime/Combat/Controller/CombatSceneController.cs` | Starts the requested fight, or the Inspector's, at the player's chosen speed, and goes back to the scene that asked |
| `Assets/Game/Scripts/Runtime/Combat/Controller/FightRequest.cs` | What another scene starts a fight with, and the scene to go back to |
| `Assets/Game/Scripts/Runtime/Combat/Controller/CombatHudController.cs` | Keeps the interface in step with the fight, turns every input into opening, aiming, confirming and going back, ends the turn and leaves the fight |
| `Assets/Game/Scripts/Runtime/Combat/Controller/CombatTurnLoop.cs` | The next action nobody has to choose: monsters and the enemy hero |
| `Assets/Game/Scripts/Runtime/Combat/Controller/CombatSelection.cs` | The one card or piece that is open |
| `Assets/Game/Scripts/Runtime/Combat/Controller/CombatKeys.cs` | Keys and gamepad buttons |
| `Assets/Game/Scripts/Runtime/Combat/Controller/EncounterMenuController.cs` | The Encounter menu: opens and closes it, makes the fight wait, opens Settings and asks before quitting |
| `Assets/Game/Scripts/Runtime/Combat/Controller/CombatCommand.cs` | What they ask for |
| `Assets/Game/Scripts/Runtime/Combat/Controller/CombatAiming.cs` | What is open for aiming: its targets, the aimed one and the first of two choices |
| `Assets/Game/Scripts/Runtime/Combat/Controller/AimingSourceType.cs` | Nothing, placement, hero or card |
| `Assets/Game/Scripts/Runtime/Combat/Controller/TargetStepper.cs` | The next lit target in a direction |
| `Assets/Game/Scripts/Runtime/Combat/Controller/CombatAimPresenter.cs` | Turns what is aimed at into the board marks and the panel |
| `Assets/Game/Scripts/Runtime/Combat/Controller/CardReason.cs` | The line that says why a card cannot be played |
| `Assets/Game/Scripts/Runtime/Combat/View/MonsterPreview/MonsterPreviewReader.cs` | Turns the preview of the monster turns into the selected monster's marks and words |
| `Assets/Game/Scripts/Runtime/Combat/View/MonsterPreview/MonsterPreviewContribution.cs` | One expected hit or heal while they are read |
| `Assets/Game/Scripts/Runtime/Combat/View/MonsterPreview/MonsterPreviewPicture.cs` | Everything the preview shows now |
| `Assets/Game/Scripts/Runtime/Combat/View/MonsterPreview/MonsterWalkMark.cs` | One walk, its end square and turn number |
| `Assets/Game/Scripts/Runtime/Combat/View/MonsterPreview/MonsterArrowMark.cs` | An expected attack or heal |
| `Assets/Game/Scripts/Runtime/Combat/View/MonsterPreview/MonsterAmountMark.cs` | Expected damage or healing on one square |
| `Assets/Game/Scripts/Runtime/Combat/View/MonsterPreview/MonsterTagMark.cs` | A named state over a square |
| `Assets/Game/Scripts/Runtime/Combat/View/MonsterPreview/MonsterPreviewTagType.cs` | Held, next round, stays or Watchful |
| `Assets/Game/Scripts/Runtime/Combat/View/MonsterPreview/MonsterPreviewOutcome.cs` | Defeated or won |
| `Assets/Game/Scripts/Runtime/Combat/View/MonsterPreview/MonsterPlanDescription.cs` | The selected monster's plan in words |
| `Assets/Game/Scripts/Runtime/Combat/View/MonsterPreview/MonsterPreviewText.cs` | Every word of the preview |
| `Assets/Game/Scripts/Runtime/Combat/View/MonsterPreview/MonsterPreviewView.cs` | Draws the selected monster's arrows, amounts, names and plan panel over the board |
| `Assets/Game/Scripts/Runtime/Combat/View/MonsterPreview/MonsterPreviewGroundView.cs` | Draws the selected monster's walk and end square on the board |
| `Assets/Game/Scripts/Runtime/Combat/View/MonsterPreview/MonsterPreviewArrowShape.cs` | Paints a solid or dotted arrow |
| `Assets/Game/Scripts/Runtime/Combat/View/MonsterPreview/MonsterPreviewMarkShape.cs` | Paints a dashed burst, circle or box |
| `Assets/Game/Scripts/Runtime/Combat/Controller/MonsterPreviewController.cs` | Redraws the preview after each action and selection, and hides it while turns play |
| `Assets/Game/Scripts/Editor/Combat/CombatSceneBuilder.cs` | Creates the Combat scene and its assets; Game menu |
| `Assets/Game/Tests/EditMode/Combat/BoardCameraTests.cs` | Camera angle, distance and view settings |
| `Assets/Game/Tests/PlayMode/Combat/CombatSceneTests.cs` | Every line-up in the Combat scene; live camera edits |
| `Assets/Game/Tests/PlayMode/Combat/CombatHudTests.cs` | The interface, selection and ending turns on every line-up |
| `Assets/Game/Tests/PlayMode/Combat/SavedDeckFightTests.cs` | A fight uses the deck read from the file |
| `Assets/Game/Tests/PlayMode/Combat/EncounterMenuTests.cs` | Opening the menu and going back, the fight waiting, Settings, speed and quitting |
| `Assets/Game/Tests/PlayMode/Combat/CombatScreenshotTests.cs` | Saves a picture of each line-up; run by name |
| `Assets/Game/Tests/PlayMode/Combat/CombatControlsTests.cs` | A whole fight with each input, and dragging cards |
| `Assets/Game/Scripts/Runtime/EncounterPicker/Model/MonsterLimitChoice.cs` | Usual, the fewest or the most monsters |
| `Assets/Game/Scripts/Runtime/EncounterPicker/View/EncounterPickerView.cs` | The list, details, monster limit, Start and button names, and the room left for the board |
| `Assets/Game/Scripts/Runtime/EncounterPicker/View/EncounterPickerText.cs` | Every word of the picker that depends on the Encounter |
| `Assets/Game/Scripts/Runtime/EncounterPicker/Controller/EncounterPickerController.cs` | What is picked, its preview on the board and sending the fight; remembers the choices |
| `Assets/Game/Scripts/Runtime/EncounterPicker/Controller/EncounterPickerKeys.cs` | Keys and gamepad buttons of the picker, and their names |
| `Assets/Game/Scripts/Runtime/EncounterPicker/Controller/EncounterPickerCommand.cs` | What they ask for |
| `Assets/Game/Scripts/Editor/EncounterPicker/EncounterPickerSceneBuilder.cs` | Creates the picker scene and puts it first in the build; Game menu |
| `Assets/Game/Tests/PlayMode/EncounterPicker/EncounterPickerTests.cs` | Listing, preview, leaving, playing again and the Combat scene on its own |
| `Assets/Game/Scripts/Runtime/MainMenu/View/MainMenuView.cs` | Title and buttons, which one is chosen, its Enter or A hint, and the room left for the board |
| `Assets/Game/Scripts/Runtime/MainMenu/View/MainMenuButton.cs` | Encounters, Deck builder, Settings or Quit |
| `Assets/Game/Scripts/Runtime/MainMenu/View/DeckMessageView.cs` | Tells how the saved deck was changed; its layout is `UI/MainMenu/DeckMessage.uxml` |
| `Assets/Game/Scripts/Runtime/MainMenu/Controller/MainMenuController.cs` | Opens what is chosen, asks before quitting, remembers the last button and shows the decoration board |
| `Assets/Game/Scripts/Runtime/MainMenu/Controller/MainMenuKeys.cs` | Keys and gamepad buttons of the main menu, and the name of the one that presses |
| `Assets/Game/Scripts/Runtime/MainMenu/Controller/MainMenuCommand.cs` | What they ask for |
| `Assets/Game/Scripts/Editor/MainMenu/MainMenuSceneBuilder.cs` | Creates the main menu scene, puts it first in the build and gives the picker its way back; Game menu |
| `Assets/Game/Tests/PlayMode/MainMenu/MainMenuTests.cs` | The way to the picker and back, the deck builder and a deck saved from it, the changed deck message, Settings, quitting, the board, the button hint and colours |
| `Assets/Game/Scripts/Runtime/WorldMap/Model/WorldMapDefinition.cs` | The world map asset: nodes, paths, the start node and what can be reached |
| `Assets/Game/Scripts/Runtime/WorldMap/Model/WorldMapNode.cs` | A node: ID, name, type, position, where its name is, and its button and message |
| `Assets/Game/Scripts/Runtime/WorldMap/Model/WorldMapNodeType.cs` | Stop, zone, lore, end or gate |
| `Assets/Game/Scripts/Runtime/WorldMap/Model/WorldMapNameSide.cs` | Whether a name is centred on its point, ends there or starts there |
| `Assets/Game/Scripts/Runtime/WorldMap/Model/WorldMapPath.cs` | The two nodes a path joins, its curve points and whether the gate blocks it |
| `Assets/Game/Scripts/Runtime/WorldMap/Model/WorldMapCurve.cs` | Turns curve points into a line, and finds a point along it |
| `Assets/Game/Scripts/Runtime/WorldMap/Model/WorldMapTravel.cs` | Where the hero is, the ways open from there and what a held direction does |
| `Assets/Game/Scripts/Runtime/WorldMap/Model/WorldMapExit.cs` | A way the hero can go from their place, and its direction |
| `Assets/Game/Scripts/Runtime/WorldMap/View/WorldMapViewSettings.cs` | Colours, path widths, walking speed, arrow size and the area the camera always shows |
| `Assets/Game/Scripts/Runtime/WorldMap/View/FlatMeshes.cs` | Makes the flat polygons, bands and outlines |
| `Assets/Game/Scripts/Runtime/WorldMap/View/WorldMapLandView.cs` | The plain land: ground, trees, ridge, hills and standing stones |
| `Assets/Game/Scripts/Runtime/WorldMap/View/WorldMapView.cs` | Draws paths, nodes, names, the gate and the hero from the data; moves the hero and shakes the padlock |
| `Assets/Game/Scripts/Runtime/WorldMap/View/WorldMapArrowsView.cs` | An arrow on each way the hero can go |
| `Assets/Game/Scripts/Runtime/WorldMap/View/WorldMapPromptView.cs` | The button above the hero, its message and the first hint |
| `Assets/Game/Scripts/Runtime/WorldMap/View/WorldMapCamera.cs` | Fits the map to the screen shape |
| `Assets/Game/Scripts/Runtime/WorldMap/Controller/WorldMapSceneController.cs` | Shows the map with the hero on the starting node and starts the travel; the Inspector's checkbox opens the gate |
| `Assets/Game/Scripts/Runtime/WorldMap/Controller/WorldMapTravelController.cs` | Passes the held direction and Interact to the travel, and updates the views |
| `Assets/Game/Scripts/Runtime/WorldMap/Controller/HeldScreenInput.cs` | The direction of a press held on the screen, seen from the hero |
| `Assets/Game/Scripts/Editor/WorldMap/WorldMapSceneBuilder.cs` | Creates the world map scene and its assets, outside the build; Game menu |
| `Assets/Game/Tests/EditMode/WorldMap/WorldMapDefinitionTests.cs` | Node IDs, paths, what is reachable with the gate open or closed, and the 4:3 area |
| `Assets/Game/Tests/EditMode/WorldMap/WorldMapTravelTests.cs` | Walking, stopping, turning round, the gate and what has a button |
| `Assets/Game/Tests/EditMode/WorldMap/HeldScreenInputTests.cs` | The direction of a press on the screen |
| `Assets/Game/Tests/PlayMode/WorldMap/WorldMapSceneTests.cs` | The map as shown, the hint, the gate's button and message, the padlock, the open gate and the safe area |
| `Assets/Game/Scripts/Runtime/Zones/Model/ZoneDefinition.cs` | A zone asset: its rooms, how their exits connect and the entrance; what can be reached, where an exit leads and where the player arrives |
| `Assets/Game/Scripts/Runtime/Zones/Model/ZoneRoom.cs` | ID, name, prefab and size of a room, and whether a position walks off a side |
| `Assets/Game/Scripts/Runtime/Zones/Model/ZoneConnection.cs` | Two exits that lead to each other, or an exit to the world map |
| `Assets/Game/Scripts/Runtime/Zones/Model/RoomExitSide.cs` | North, east, south or west |
| `Assets/Game/Scripts/Runtime/Zones/Model/RoomMarkerType.cs` | Exit, person, fight, puzzle, chest or checkpoint |
| `Assets/Game/Scripts/Runtime/Zones/View/RoomMarker.cs` | A place in a room prefab that later tasks put content on |
| `Assets/Game/Scripts/Runtime/Zones/View/ZoneViewSettings.cs` | Camera angle, distance, field of view, framed area and following, walking speed, fade time and background colour |
| `Assets/Game/Scripts/Runtime/Zones/View/ZoneCamera.cs` | Looks down on the room, follows the hero in a room larger than the framed area and stops at its edges |
| `Assets/Game/Scripts/Runtime/Zones/View/ZoneView.cs` | Shows one room and hides the others, with the hero at an exit, and works out the walkable ground |
| `Assets/Game/Scripts/Runtime/Zones/View/ZoneHeroView.cs` | Moves the hero on the walkable ground: steering that slides, walking to a spot, placing |
| `Assets/Game/Scripts/Runtime/Zones/View/WalkTargetView.cs` | The ring on the clicked spot; its layout is in `UI/Zones` |
| `Assets/Game/Scripts/Runtime/Zones/View/ThumbstickView.cs` | The ring and knob under the thumb |
| `Assets/Game/Scripts/Runtime/Zones/View/WorldMapExitMark.cs` | Marks the banner of a way to the world map and where its name goes |
| `Assets/Game/Scripts/Runtime/Zones/View/ExitNameView.cs` | The name over that banner, kept inside the safe area |
| `Assets/Game/Scripts/Runtime/Zones/Controller/ZoneSceneController.cs` | Shows a room with the camera on it: the entrance, the one walked to or the one picked in the Inspector |
| `Assets/Game/Scripts/Runtime/Zones/Controller/ZoneWalkController.cs` | Turns mouse, touch, keys and gamepad into walking, changes rooms with a fade; `IsPaused` for menus and fights |
| `Assets/Game/Scripts/Runtime/Zones/Controller/TouchWalkInput.cs` | Tells what a finger does: thumbstick at the bottom left, aiming elsewhere |
| `Assets/Game/Scripts/Editor/Zones/ForestZoneBuilder.cs` | Creates the zone scene and the forest's zone asset and room prefabs, outside the build; never replaces one that exists; Game menu |
| `Assets/Game/Scripts/Editor/Zones/ForestRoomBuilder.cs` | The starting layout of each of the nine forest rooms |
| `Assets/Game/Scripts/Editor/Zones/RoomShapes.cs` | Puts plain shapes into a room and keeps their mesh and material assets |
| `Assets/Game/Scripts/Editor/Zones/RoomWalkSetup.cs` | Adds colliders and water areas to the room prefabs and the walking screen to the zone scene; run again after rebuilding that scene; Game menu |
| `Assets/Game/Scripts/Editor/Zones/WorldMapExitMarkBuilder.cs` | The banner, star and arrow of a way to the world map; run through `RoomWalkSetup` |
| `Assets/Game/Tests/EditMode/Zones/ForestZoneTests.cs` | Room IDs, connections and exit markers, reachability and the places the rooms hold |
| `Assets/Game/Tests/EditMode/Zones/RoomExitTests.cs` | Where exits lead and when the hero walks off a path |
| `Assets/Game/Tests/EditMode/Zones/ZoneCameraPanTests.cs` | How far the camera moves in a room that fits and in a larger one |
| `Assets/Game/Tests/EditMode/Zones/TouchWalkInputTests.cs` | Tap, thumbstick and ignored presses |
| `Assets/Game/Tests/EditMode/Zones/WorldMapExitMarkTests.cs` | Which rooms have the banner, that only its pole is in the way and that its name stays in an area |
| `Assets/Game/Tests/PlayMode/Zones/ZoneSceneTests.cs` | The scene shows each of the nine rooms on its own |
| `Assets/Game/Tests/PlayMode/Zones/ZoneWalkTests.cs` | Reaching every place, water, obstacles and edges, changing rooms and the camera |
| `Assets/Game/Scripts/Runtime/Dialogue/Model/LetterReveal.cs` | How many letters of a line are shown after a time, at a speed, and showing them all |
| `Assets/Game/Scripts/Runtime/Dialogue/Model/HoldToSkip.cs` | Tells from the time held whether to skip, when to go on and how full the wheel is |
| `Assets/Game/Scripts/Runtime/Dialogue/View/DialogueViewSettings.cs` | An asset with the seconds per letter, the hold time and the time per skipped line |
| `Assets/Game/Scripts/Runtime/Dialogue/View/DialogueView.cs` | The dialogue panel: picture, name, text, Next and Hold to skip; its layout is in `UI/Dialogue` |
| `Assets/Game/Scripts/Runtime/Dialogue/View/HoldWheel.cs` | Paints the wheel that fills while the input is held |
| `Assets/Game/Scripts/Runtime/Dialogue/View/NextMark.cs` | Paints the shape after Next or Close |
| `Assets/Game/Scripts/Runtime/Dialogue/Controller/DialogueKeys.cs` | The keys and buttons that are pressed or held in a dialogue, and their names |
| `Assets/Game/Scripts/Runtime/Dialogue/Controller/DialogueController.cs` | The screen of `SimpleDialogueSystem` for any scene: runs the text and the skipping, asks for the next entry, and tells the game it holds the input |
| `Assets/Game/Scripts/Runtime/Dialogue/Controller/DialogueSampleStarter.cs` | Shows a sample dialogue from its component menu |
| `Assets/Game/Scripts/Editor/Dialogue/DialogueSceneBuilder.cs` | Adds the screen and a sample dialogue to the zone scene; run again after rebuilding that scene; Game menu |
| `Assets/Game/Tests/EditMode/Dialogue/LetterRevealTests.cs` | Letters over time, a speed of 0 and showing all |
| `Assets/Game/Tests/EditMode/Dialogue/HoldToSkipTests.cs` | The hold time, skipping, stopping and the wheel |
| `Assets/Game/Tests/PlayMode/Dialogue/DialogueScreenTests.cs` | Reading with each input, skipping, the opening press, narrator and missing picture, hints, steady text and the phone safe area |
| `Assets/Game/Scripts/Runtime/OverworldMenu/View/OverworldMenuView.cs` | The Menu button over the world and the menu: list, chosen entry, key names and the room for a screen; layouts in `UI/OverworldMenu` |
| `Assets/Game/Scripts/Runtime/OverworldMenu/Controller/OverworldMenuController.cs` | Opens and closes the overworld menu, switches screens and remembers the last one |
| `Assets/Game/Scripts/Runtime/OverworldMenu/Controller/OverworldMenuKeys.cs` | Its keys and gamepad buttons, and their names |
| `Assets/Game/Scripts/Runtime/OverworldMenu/Controller/OverworldMenuCommand.cs` | What they ask for |
| `Assets/Game/Scripts/Runtime/OverworldMenu/Controller/OverworldMenuScreen.cs` | What every screen of the menu shares; a new one is added to the menu's list without changing the menu |
| `Assets/Game/Scripts/Runtime/OverworldMenu/Controller/OverworldMenuPanelScreen.cs` | A screen on the right of the menu (Character, Inventory, Crafting, Deck, when built) |
| `Assets/Game/Scripts/Runtime/OverworldMenu/Controller/OverworldMenuFullScreen.cs` | A screen that opens over the menu and returns to its entry |
| `Assets/Game/Scripts/Runtime/OverworldMenu/Controller/SettingsMenuScreen.cs` | The Settings entry |
| `Assets/Game/Scripts/Runtime/OverworldMenu/Controller/QuitMenuScreen.cs` | The Quit game entry and its question |
| `Assets/Game/Scripts/Runtime/OverworldMenu/Controller/OverworldMenuWorld.cs` | The world under the menu: says whether it may open and stops while it is open |
| `Assets/Game/Scripts/Runtime/OverworldMenu/Controller/ZoneMenuWorld.cs` | That for a zone |
| `Assets/Game/Scripts/Runtime/OverworldMenu/Controller/WorldMapMenuWorld.cs` | That for the world map |
| `Assets/Game/Scripts/Editor/OverworldMenu/OverworldMenuSceneBuilder.cs` | Adds the menu to the zone and world map scenes; run again after rebuilding one; Game menu |
| `Assets/Game/Tests/PlayMode/OverworldMenu/OverworldMenuTests.cs` | Opening, the world stopping, Settings, quitting, screens, key names and the phone safe area |
| `Assets/Game/Tests/PlayMode/OverworldMenu/OverworldMenuWorldMapTests.cs` | Travel stopping and Esc with a message open |
| `Assets/Game/Tests/PlayMode/OverworldMenu/TestPanelScreen.cs` | A made-up screen with a right side |
| `Assets/Game/Scripts/Runtime/Settings/Model/PlayerPreferences.cs` | The player's choices: loads, saves and tells when one changes |
| `Assets/Game/Scripts/Runtime/Settings/Model/AnimationSpeed.cs` | Slow, Normal, Fast or Very fast |
| `Assets/Game/Scripts/Runtime/Settings/View/SettingsView.cs` | The Settings screen shared by every menu: rows, choices and the cursor; layouts in `UI/Settings` |
| `Assets/Game/Scripts/Runtime/Settings/View/SettingsRow.cs` | Its rows |
| `Assets/Game/Scripts/Runtime/Settings/View/ControlsListView.cs` | The list of what every button does |
| `Assets/Game/Scripts/Runtime/Settings/Controller/SettingsController.cs` | Opens Settings over a menu, closes it and changes a setting |
| `Assets/Game/Scripts/Runtime/Settings/Controller/SettingsKeys.cs` | Its keys and gamepad buttons |
| `Assets/Game/Scripts/Runtime/Settings/Controller/SettingsCommand.cs` | What they ask for |
| `Assets/Game/Scripts/Runtime/Interface/View/SafeAreaFitter.cs` | Keeps a screen's panels inside the phone's safe area; every new game screen calls it and marks its panels with the `safe-` classes |
| `Assets/Game/Scripts/Runtime/Interface/View/ScreenFadeView.cs` | Darkens the whole screen and clears it again |
| `Assets/Game/Scripts/Runtime/Interface/View/SafeAreaGaps.cs` | The room a safe area asks for beside and below the panels |
| `Assets/Game/Scripts/Runtime/Interface/View/InputDeviceType.cs` | Mouse, keyboard, gamepad or touch |
| `Assets/Game/Scripts/Runtime/Interface/View/InputHint.cs` | A key or gamepad button name shown by what it does |
| `Assets/Game/Scripts/Runtime/Interface/View/ButtonPress.cs` | Whether a press is on a button, so that it does not walk |
| `Assets/Game/Scripts/Runtime/Interface/Controller/InputDeviceTracker.cs` | Which input was used last, remembered between screens, for the button names |
| `Assets/Game/Scripts/Runtime/Interface/Controller/WalkInput.cs` | The direction held on the keyboard or gamepad to walk |
| `Assets/Game/Scripts/Runtime/Interface/Controller/InteractInput.cs` | The interact and back presses, and what to call the interact button |
| `Assets/Game/Scripts/Runtime/Interface/View/QuitQuestionView.cs` | The question before quitting, shared by the main menu and the Encounter menu |
| `Assets/Game/Scripts/Runtime/Interface/Controller/GameQuit.cs` | Closes the game, or stops Play mode in Unity |
| `Assets/Game/Tests/EditMode/Settings/PlayerPreferencesTests.cs` | Choices are kept, bad values and notices |
| `Assets/Game/Tests/EditMode/Interface/SafeAreaGapsTests.cs` | Gap sizes on an iPhone, an Android phone either way round and a computer |
| `Assets/Game/Tests/Support/SafeArea/SafeAreaTestScreen.cs` | Stands in an iPhone screen for tests and checks what is inside it |
| `Assets/Game/Tests/PlayMode/Combat/CombatSafeAreaTests.cs` | A fight on a phone: panels, covers, the raised board and hand buttons |
| `Assets/Game/Tests/PlayMode/EncounterPicker/EncounterPickerSafeAreaTests.cs` | The picker's panels and board on a phone |
| `Assets/Game/Tests/PlayMode/MainMenu/MainMenuSafeAreaTests.cs` | The main menu, deck builder and Settings on a phone |
| `Assets/Game/Scripts/Editor/Data/XlsxReader.cs` | Reads the cells of an .xlsx file |
| `Assets/Game/Scripts/Editor/Data/SheetParser.cs` | Checks every entry against the sheet and the project's cards, and reports all bad ones |
| `Assets/Game/Scripts/Editor/Data/SheetRow.cs` | One row of a tab and its problems |
| `Assets/Game/Scripts/Editor/Data/SheetException.cs` | The list of bad entries |
| `Assets/Game/Scripts/Editor/Data/SheetData.cs` | The checked entries before they become assets |
| `Assets/Game/Scripts/Editor/Data/SheetEntry.cs` | One checked entry |
| `Assets/Game/Scripts/Editor/Data/CardAbilityAssets.cs` | Builds a card's abilities and effects from the effects listed on it, and their text |
| `Assets/Game/Scripts/Editor/Data/CardInSheet.cs` | A card and what the sheet says it drops and costs to craft |
| `Assets/Game/Scripts/Editor/Data/GameItemInSheet.cs` | A checked Items row |
| `Assets/Game/Scripts/Editor/Data/GameItemCountRow.cs` | An item and how many, from a Monster drops or Recipes row |
| `Assets/Game/Scripts/Editor/Data/DeckInSheet.cs` | An enemy deck and the cards the sheet gives it |
| `Assets/Game/Scripts/Editor/Data/DeckCardRow.cs` | A checked Enemy deck cards row |
| `Assets/Game/Scripts/Editor/Data/AssetLinks.cs` | Built assets by ID, for links between them |
| `Assets/Game/Scripts/Editor/Data/CardAssets.cs` | Finds card, effect and script assets and lists the cards in the database |
| `Assets/Game/Scripts/Editor/Data/MonsterBalance.cs` | A monster's points against its mana, and the hits its fights take |
| `Assets/Game/Scripts/Editor/Data/BalanceVerdict.cs` | Weak, fair or strong |
| `Assets/Game/Scripts/Editor/Data/GameDataBuilder.cs` | Creates, updates and removes assets from the sheet, matched by ID, and rebuilds every card |
| `Assets/Game/Scripts/Editor/Data/OwnedSubAssets.cs` | Keeps each asset's stat sets, abilities, effects and card item inside its file |
| `Assets/Game/Scripts/Editor/Data/GameDataImport.cs` | Rebuilds when the sheet file changes; Game menu |
| `Assets/Game/Scripts/Editor/Cards/Model/CardCatalog.cs` | Every card and effect, their IDs and file names; rebuilds a card after a change |
| `Assets/Game/Scripts/Editor/Cards/Model/CardAssetCommands.cs` | Creates, duplicates and deletes cards and effects |
| `Assets/Game/Scripts/Editor/Cards/Model/CreationHistory.cs` | What the window has made, so that undo can delete it |
| `Assets/Game/Scripts/Editor/Cards/Model/CardEdits.cs` | Changes to cards and effects, with undo and values kept in range |
| `Assets/Game/Scripts/Editor/Cards/Model/CardEffectRules.cs` | Which scripts, stats, changes and lengths each card type's effects can use |
| `Assets/Game/Scripts/Editor/Cards/Model/CardProblems.cs` | What is half finished about a card or effect; used by the window, a test and a build check |
| `Assets/Game/Scripts/Editor/Cards/Model/CardProblem.cs` | One such problem |
| `Assets/Game/Scripts/Editor/Cards/Model/CardUsage.cs` | Where a card or effect is used |
| `Assets/Game/Scripts/Editor/Cards/Model/CardField.cs` | A field of a card or effect |
| `Assets/Game/Scripts/Editor/Cards/Model/CardNames.cs` | What the window calls their values |
| `Assets/Game/Scripts/Editor/Cards/Controller/CardEditorWindow.cs` | The Card Editor window (Game > Card editor), its opening and shortcuts |
| `Assets/Game/Scripts/Editor/Cards/Controller/CardEditorController.cs` | Turns its input into changes and keeps what it shows up to date |
| `Assets/Game/Scripts/Editor/Cards/View/CardListView.cs` | Search, the new button and the grouped list |
| `Assets/Game/Scripts/Editor/Cards/View/CardListEntry.cs` | A row of that list |
| `Assets/Game/Scripts/Editor/Cards/View/CardListGroup.cs` | A heading and what is under it |
| `Assets/Game/Scripts/Editor/Cards/View/CardHeaderView.cs` | Name, ID, buttons and problems |
| `Assets/Game/Scripts/Editor/Cards/View/CardDetailView.cs` | The fields of the selected card |
| `Assets/Game/Scripts/Editor/Cards/View/CardEffectRowView.cs` | One effect on that card |
| `Assets/Game/Scripts/Editor/Cards/View/CardKeywordRowView.cs` | One keyword of that monster |
| `Assets/Game/Scripts/Editor/Cards/View/CardFactsView.cs` | Its text, balance, sheet data and use |
| `Assets/Game/Scripts/Editor/Cards/View/EffectDetailView.cs` | The fields of the selected effect |
| `Assets/Game/Scripts/Editor/Cards/View/EffectFactsView.cs` | What a card sets for it, how it reads and which cards have it |
| `Assets/Game/Scripts/Editor/Cards/View/CardEditorTab.cs` | Cards or Effects |
| `Assets/Game/Scripts/Editor/Cards/View/CardEditorLayouts.cs` | Loads its layouts, which are in `UI/Cards/Editor` |
| `Assets/Game/Tests/EditMode/Data/GameDataTests.cs` | Building assets, bad entries, committed assets match the sheet and cards, each recipe crafts its card |
| `Assets/Game/Tests/EditMode/Data/SampleSheet.cs` | A small sheet the tests write and change |
| `Assets/Game/Tests/EditMode/Data/SampleCards.cs` | The cards that sheet names |
| `Assets/Game/Tests/EditMode/Combat/CombatTestData.cs` | Settings, cards and fights made for the combat tests |
| `Assets/Game/Tests/EditMode/Combat/CombatGridTests.cs` | Grid size, neighbours, distance, one piece per square |
| `Assets/Game/Tests/EditMode/Combat/PieceTests.cs` | Stats match settings and cards |
| `Assets/Game/Tests/EditMode/Combat/SheetEncounterTests.cs` | Every Encounter in the sheet sets up correctly and can be played |
| `Assets/Game/Tests/EditMode/Combat/PlaceHeroTests.cs` | Where the hero may start |
| `Assets/Game/Tests/EditMode/Combat/CopyAndReplayTests.cs` | Copies stay separate; replays match |
| `Assets/Game/Tests/EditMode/Combat/TurnOrderTests.cs` | Turn order and what each turn allows |
| `Assets/Game/Tests/EditMode/Combat/MovementTests.cs` | Paths, blocking and reach |
| `Assets/Game/Tests/EditMode/Combat/AttackTests.cs` | Range, damage and defeat |
| `Assets/Game/Tests/EditMode/Combat/EncounterEndingTests.cs` | Winning and losing |
| `Assets/Game/Tests/EditMode/Combat/FullFightTests.cs` | Whole fights by actions alone |
| `Assets/Game/Tests/EditMode/Combat/ManaTests.cs` | Mana growth, refill and spending |
| `Assets/Game/Tests/EditMode/Combat/CardTurnTests.cs` | Mana and draws each turn, the enemy deck, copies and seeds |
| `Assets/Game/Tests/EditMode/Combat/PlayMonsterTests.cs` | Placing monsters and the limit |
| `Assets/Game/Tests/EditMode/Combat/PlayEquipmentTests.cs` | Bonuses, block damage and discard |
| `Assets/Game/Tests/EditMode/Combat/PlayAbilityTests.cs` | Each ability script and its refusals, and cards with several abilities |
| `Assets/Game/Tests/EditMode/Combat/CardPlayCheckTests.cs` | Whether a card can be played, and why not |
| `Assets/Game/Tests/EditMode/Combat/PlayerActionOptionsTests.cs` | Lit targets match the rules |
| `Assets/Game/Tests/EditMode/Combat/ActionPreviewTests.cs` | The preview matches the real action and changes nothing |
| `Assets/Game/Tests/EditMode/Combat/TargetStepperTests.cs` | Directions reach every target, and two-choice aiming |
| `Assets/Game/Tests/EditMode/Combat/HandLayoutTests.cs` | Where the cards of the hand go |
| `Assets/Game/Tests/EditMode/Combat/TwoPieceScript.cs` | A made-up splash for those tests |
| `Assets/Game/Tests/EditMode/Combat/MonsterPlanningTests.cs` | Rules all behaviours share: ties, ways around, chosen target, held |
| `Assets/Game/Tests/EditMode/Combat/HunterTests.cs` | Hunter |
| `Assets/Game/Tests/EditMode/Combat/GuardianTests.cs` | Guardian |
| `Assets/Game/Tests/EditMode/Combat/SniperTests.cs` | Sniper |
| `Assets/Game/Tests/EditMode/Combat/StalkerTests.cs` | Stalker |
| `Assets/Game/Tests/EditMode/Combat/SupporterTests.cs` | Supporter |
| `Assets/Game/Tests/EditMode/Combat/MonsterPreviewTests.cs` | The preview matches the real turns and changes nothing |
| `Assets/Game/Tests/EditMode/Combat/MonsterPreviewReaderTests.cs` | The preview's marks, shares and named states |
| `Assets/Game/Tests/EditMode/Combat/BattleReadyTests.cs` | Acting on the turn it is placed |
| `Assets/Game/Tests/EditMode/Combat/WatchfulTests.cs` | Hits on walks, pushes and jumps |
| `Assets/Game/Tests/EditMode/Cards/CardTestData.cs` | Settings and cards made for the card tests |
| `Assets/Game/Tests/EditMode/Cards/CardPilesTests.cs` | Reshuffling and seeded order |
| `Assets/Game/Tests/EditMode/Cards/DeckRulesTests.cs` | Deck size, copy limits and starting hand |
| `Assets/Game/Tests/EditMode/Cards/DeckDraftTests.cs` | Limits, the starting hand, saving and unsaved changes |
| `Assets/Game/Tests/EditMode/Cards/DeckRepairTests.cs` | A saved deck after cards or rules changed |
| `Assets/Game/Tests/EditMode/Cards/DeckStoreTests.cs` | The deck file: writing, reading and failures |
| `Assets/Game/Tests/EditMode/Cards/CardEditorTests.cs` | New, duplicate, delete, effects, problems and text of cards |
| `Assets/Game/Tests/EditMode/Enemy/EnemyTestData.cs` | AI templates and fights made for the enemy tests |
| `Assets/Game/Tests/EditMode/Enemy/WinNowTests.cs` | Wins when it can, with and without cards |
| `Assets/Game/Tests/EditMode/Enemy/StayAliveTests.cs` | Backs off only in danger, and each card that helps |
| `Assets/Game/Tests/EditMode/Enemy/AttackAndWalkTests.cs` | Targets, squares, Watchful hits and ways around pieces |
| `Assets/Game/Tests/EditMode/Enemy/PlaceMonsterTests.cs` | Which monster, which square and the limit |
| `Assets/Game/Tests/EditMode/Enemy/PlayCardTests.cs` | When each card is played or kept; every effect has a rule |
| `Assets/Game/Tests/EditMode/Enemy/EnemyAiTemplateTests.cs` | Another order or a missing priority changes the hero |
| `Assets/Game/Tests/EditMode/Enemy/FairPlayTests.cs` | Your cards change nothing; the same fight gives the same actions |
| `Assets/Game/Tests/EditMode/Enemy/RivalFullFightTests.cs` | The rival in the sheet plays whole fights against itself |
| `Assets/Game/Scripts/Runtime/Simulation/Model/PlaytestPlan.cs` | How many fights each part of a session plays |
| `Assets/Game/Scripts/Runtime/Simulation/Model/FightSetup.cs` | What decides how one simulated fight goes |
| `Assets/Game/Scripts/Runtime/Simulation/Model/FightOutcome.cs` | How one simulated fight went |
| `Assets/Game/Scripts/Runtime/Simulation/Model/FightSimulator.cs` | Plays a fight without a scene, the planner deciding for both heroes |
| `Assets/Game/Scripts/Runtime/Simulation/Model/RandomMonsterPlacement.cs` | Puts a monster on a random allowed square |
| `Assets/Game/Scripts/Runtime/Simulation/Model/RandomDeck.cs` | A seeded random deck within the copy limits |
| `Assets/Game/Scripts/Runtime/Simulation/Model/PlaytestVariant.cs` | A way of thinking tried against the standard one |
| `Assets/Game/Scripts/Runtime/Simulation/Model/PlaytestVariants.cs` | The variants of every session |
| `Assets/Game/Scripts/Runtime/Simulation/Model/PlaytestResult.cs` | The numbers of one session |
| `Assets/Game/Scripts/Runtime/Simulation/Model/PlaytestSession.cs` | The fixed, seeded fights of a session and their totals |
| `Assets/Game/Scripts/Runtime/Simulation/Model/PlaytestJson.cs` | Writes a result as the dashboard's file |
| `Assets/Game/Scripts/Editor/Simulation/PlaytestRunner.cs` | Runs a session and saves it in `Playtests/`; Game menu |
| `Assets/Game/Tests/EditMode/Simulation/PlaytestSessionTests.cs` | Same seeds same results, totals, stopping, the file |
| `Assets/Game/Tests/EditMode/Builds/BuildCheckTests.cs` | Each build check on made-up builds: good passes, each bad part reported |
| `Assets/Game/Tests/EditMode/Builds/BuildCheckRunnerTests.cs` | Report lines, stop and note results, skipped checks, long lists cut short |
| `Assets/Game/Tests/EditMode/Builds/BuildContextFactory.cs` | A made-up build that passes every check |
| `Assets/Game/Tests/EditMode/Builds/FakeBuildCheck.cs` | A check that reports the problems it is given |
| `Assets/Game/Tests/EditMode/Builds/FakeBuildPlatform.cs` | A made-up platform with missing or present Build Support |
| `Assets/Game/Tests/Support/PrepareTestRun.cs` | The one test run callback: passes each run on to the two below |
| `Assets/Game/Tests/Support/MuteAudioDuringTests.cs` | Sets the game volume to zero while tests run, then restores it |
| `Assets/Game/Tests/Support/UseTemporarySaveFolderDuringTests.cs` | Keeps test runs away from the player's saved files |
| `Assets/Game/Tests/EditMode/Foundation/FoundationEditModeTests.cs` | Checks that sound is muted in Edit Mode tests |
| `Assets/Game/Tests/PlayMode/Foundation/FoundationPlayModeTests.cs` | Checks that sound is muted in Play Mode tests |
| `Tools/run-tests.ps1` | The testing step: tests and playtest comparison for what changed; `run-tests.cmd` runs it |
| `Tools/update-game-data.ps1` | Rebuilds the game data with the editor closed; `update-game-data.cmd` runs it |
| `Assets/Game/Scripts/Editor/Builds/BuildCommand.cs` | What the build script runs in Unity: the checks, the build and a check of the result |
| `Assets/Game/Scripts/Editor/Builds/BuildCheck.cs` | Base of every check: its id, its fix and whether it stops the build |
| `Assets/Game/Scripts/Editor/Builds/BuildCheckRunner.cs` | Runs checks and writes their lines of the report |
| `Assets/Game/Scripts/Editor/Builds/BuildContext.cs` | What the checks look at, and which assemblies the game reaches |
| `Assets/Game/Scripts/Editor/Builds/BuildAssembly.cs` | One of the project's assemblies as the checks see it |
| `Assets/Game/Scripts/Editor/Builds/ProjectReader.cs` | Fills that from the open project |
| `Assets/Game/Scripts/Editor/Builds/SceneRecorder.cs` | Notes the scenes Unity puts into a build |
| `Assets/Game/Scripts/Editor/Builds/AssemblyList.cs` | Reads a finished build's list of assemblies |
| `Assets/Game/Scripts/Editor/Builds/BuildPlatform.cs` | Base of a platform: its target, file name and own checks; a new one is also added to `BuildCommand` and the script |
| `Assets/Game/Scripts/Editor/Builds/WindowsPlatform.cs` | 64-bit Windows |
| `Assets/Game/Scripts/Editor/Builds/AndroidPlatform.cs` | An APK for 64-bit phones |
| `Assets/Game/Scripts/Editor/Builds/Checks/SceneCheck.cs` | Only game scenes, MainMenu first |
| `Assets/Game/Scripts/Editor/Builds/Checks/TestCodeCheck.cs` | No test code, no development build |
| `Assets/Game/Scripts/Editor/Builds/Checks/EditorOnlyCodeCheck.cs` | No game assembly that nothing reaches |
| `Assets/Game/Scripts/Editor/Builds/Checks/LooseScriptCheck.cs` | No script outside an assembly |
| `Assets/Game/Scripts/Editor/Builds/Checks/TemplateNameCheck.cs` | No Unity template names |
| `Assets/Game/Scripts/Editor/Builds/Checks/CardProblemCheck.cs` | No half finished card or effect |
| `Assets/Game/Scripts/Editor/Builds/Checks/PlatformSupportCheck.cs` | Unity has what the platform needs |
| `Assets/Game/Scripts/Editor/Builds/Checks/AndroidArchitectureCheck.cs` | The APK is 64-bit only |
| `Assets/Game/Scripts/Editor/Builds/Checks/MissingSceneCheck.cs` | Reports a game scene left out |
| `Assets/Game/Scripts/Editor/Builds/Checks/UnusedSharedCodeCheck.cs` | Reports unused shared systems |
| `Assets/Game/Scripts/Editor/Builds/Checks/UncommittedFilesCheck.cs` | Reports uncommitted files |
| `Assets/Game/Scripts/Editor/Builds/Checks/BuildContentCheck.cs` | The finished build holds the expected scenes and no editor, test or remote control code |
| `Tools/build-game.ps1` | Checks and builds the game with the editor closed, and prints a short report |
| `Tools/copy-old-saves.ps1` | One-off: copies saves from the folder of the template names |
| `Tools/Plugins/unity-game-builds/` | The Claude plugin with the skills Build for Windows and Build for Android; listed in `.claude-plugin/marketplace.json` |
| `Assets/URP/TutorialInfo/Scripts/Editor/Readme.cs` | URP template readme asset; editor only (not game code) |
| `Assets/URP/TutorialInfo/Scripts/Editor/ReadmeEditor.cs` | URP template readme inspector (not game code) |

## Builds

Builds are made with `Tools/build-game.ps1`, through the `unity-game-builds` plugin's skills, into `Builds/`. Always ask before closing Unity for a build. A failed check stops the build; checks are skipped only when the person says to build anyway.

## UI

Read [UI.md](UI.md) before any UI work. All in-game UI and editor windows use UI Toolkit. Every UI change needs an approved UX pass before it is built. Settings for how things look are adjusted in Unity; the balancing sheet holds gameplay and balance numbers.

## Playtests

Read [PLAYTEST.md](PLAYTEST.md) before running a playtest session or adding one to the dashboard.

## Balancing sheet

The [balancing sheet](https://claude.ai/artifact/WetuuFKKNQKN1d8TqCyfkq) is the source of every encounter, enemy deck, item, drop, recipe, keyword, behaviour and setting. Cards and card effects are not in it. To bring a change into the game, export the sheet as .xlsx (Claude Docs `read` with `{"export":{"format":"xlsx"}}`, or the download button) and save it as `Assets/Game/Data/Source/balancing_sheet.xlsx`. Unity rebuilds the assets when it sees the file, or use Game > Rebuild game data. With the editor closed, double-click `Tools/update-game-data.cmd` (add `-Test` from a terminal to run the data tests too), or run:

```
Unity -batchmode -quit -projectPath . -executeMethod Game.Data.Editor.GameDataImport.RebuildFromCommandLine -logFile ClaudeTests/import.log
```

Commit the sheet file and the assets together. Nothing changes if any entry is bad. The sheet names a card by ID and name, such as "MON-001 Gravehound"; only the ID counts, so renaming a card needs no change to the sheet. Monsters drop the items of the Monster drops tab, listed on the Items tab. A card with 0 default copies is crafted and needs rows on the Recipes tab. A Leader starts without monsters and names an enemy deck (Enemy decks and Enemy deck cards tabs) and an AI (Enemy AI tab). The Keywords tab's Points count in a monster's balance.

## Cards

Cards and the effects they are made of are made in Game > Card editor. An effect says what it is made of (card type, script, stat, change, how long it lasts), so a new stat effect needs no code unless the rival must value it in a new way. A new behaviour, keyword, script, priority or setting also needs code. A half finished card or effect stops a build and fails a test. Commit the card and effect assets like any other file. A design change that concerns cards also updates the Card Editor, in the same change.

## Code best practices

Code follows Model/View/Controller. A feature keeps them in `Model/`, `View/` and `Controller/` folders, each with its own assembly. The model holds the data and rules and never references the view or controller.

One type per file, named after it. Names say what they hold (`monsterKeyword`, not `kind`; `copiesPerDeck`, not `copies`). The `coding-best-practices` skill has the full list.

## Tests

Each feature has its own test assembly, named `Game.<Feature>.EditModeTests` or `Game.<Feature>.PlayModeTests`. Each shared system has its own too, named in its README.

- A new game test assembly references `Game.Tests.Support`, which mutes the game. SharedEngine tests make no sound and never reference it.
- Game code must not raise `AudioListener.volume` on its own during a test.
- Run only the assemblies for the features a change touches and the features that use them. Run everything only when asked.

In the editor: Window > General > Test Runner, then pick the feature's assembly.

The testing step is one command, with the editor closed. It picks the assemblies from the files that differ from `origin/main` and the references in the `.asmdef` files, runs them in Unity, compares a playtest session with the last saved one when fight code or data changed, and prints totals and failures grouped by message. Use it instead of choosing assemblies or reading the result files and logs; open those only for a failure the summary does not explain.

```
powershell -ExecutionPolicy Bypass -File Tools/run-tests.ps1
```

Add `-Base HEAD^` for work already merged into `main`, `-List` to see what would run, and `-All` only when asked to run everything. `Tools/run-tests.cmd` can be double-clicked.

Tests are written as part of the build, so that the testing step only runs them. Tests are always run by Haiku: a testing thread runs on Haiku. Fixing what a run finds goes to Sonnet.

## Git

- Models, textures, audio, video and fonts are stored with Git LFS (see `.gitattributes`). Run `git lfs install` once per machine.
- Add a pattern to `.gitattributes` before committing a new kind of large file.
- Commit every `.meta` file together with its asset.
