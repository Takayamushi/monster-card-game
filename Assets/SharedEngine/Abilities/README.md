# Abilities

Abilities with costs and cooldowns, and effects that change an owner's stats at once, for a time or until removed.

Uses [Stats](../Stats/README.md): copy both folders.

Assemblies: `SharedEngine.Abilities.Model`.

Tests: `SharedEngine.Abilities.EditModeTests`.

## Code map

Update it in the same change that adds a script or changes what one does.

| Script | Role |
| --- | --- |
| `Model/IAbilitySystemOwner.cs` | Anything that owns abilities and has effects put on it |
| `Model/AbilitySystem.cs` | One owner's abilities and running effects: activation, costs, cooldowns, time and copies |
| `Model/Ability.cs` | One ability of one owner, with its source and remaining cooldown |
| `Model/ActiveAbilityEffect.cs` | A Timed or UntilRemoved effect now on an owner |
| `Model/AbilityContext.cs` | One use of an ability: its owner and targets |
| `Model/AbilityDefinition.cs` | An ability asset: script, effects, costs and cooldown |
| `Model/AbilityScript.cs` | Base of what an ability does |
| `Model/ApplyEffectsScript.cs` | Applies every effect to every target |
| `Model/AbilityEffect.cs` | An effect asset: stat changes and how long they last |
| `Model/AbilityEffectModifier.cs` | One stat change in an effect |
| `Model/AbilityEffectDurationType.cs` | Instant, Timed or UntilRemoved |
| `Model/AbilityCost.cs` | A stat and the amount to pay |
| `Model/AbilityRefusal.cs` | Why an ability cannot be used |
| `Model/StatBaseValueChanges.cs` | Changes base values for instant effects and costs, limiting stats first |
| `Tests/EditMode/AbilityTestData.cs` | Made-up stats, effects and abilities |
| `Tests/EditMode/TestOwner.cs` | A made-up owner |
| `Tests/EditMode/RefusingScript.cs` | A script that always refuses |
| `Tests/EditMode/ActivationTests.cs` | Each refusal changes nothing |
| `Tests/EditMode/CostAndCooldownTests.cs` | Paying once and counting down |
| `Tests/EditMode/EffectTests.cs` | Each duration type, the multiplier and several targets |
| `Tests/EditMode/RemovalTests.cs` | Removing by source |
| `Tests/EditMode/AbilityCopyTests.cs` | Copies stay separate |
| `Tests/EditMode/NoticeTests.cs` | Notices when lasting effects start and end |
| `Tests/EditMode/MistakeTests.cs` | Each mistake is reported |
| `Tests/EditMode/StatAdditionTests.cs` | Adding several stat modifiers at once |
