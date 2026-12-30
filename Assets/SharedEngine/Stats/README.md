# Stats

Numbers an owner has, with limits, rounding and modifiers.

Uses no other system.

Assemblies: `SharedEngine.Stats.Model`, `SharedEngine.Stats.Editor`.

Tests: `SharedEngine.Stats.EditModeTests`.

## Code map

Update it in the same change that adds a script or changes what one does.

| Script | Role |
| --- | --- |
| `Model/StatDefinition.cs` | A kind of number, with its limits and rounding |
| `Model/StatRounding.cs` | Keep decimals, down, nearest or up |
| `Model/StatSet.cs` | The stats an owner has |
| `Model/StatSetEntry.cs` | One stat in a set, with its starting value |
| `Model/StatCollection.cs` | The stats of one owner: base and current values, modifiers, limits, copies and change notices |
| `Model/StatValue.cs` | The base and current value of one stat |
| `Model/StatModifier.cs` | One change to a stat, with its source |
| `Model/StatModifierOperation.cs` | Add, percentage or override |
| `Model/StatChange.cs` | What a change notice says |
| `Editor/StatSetEntryDrawer.cs` | Titles each stat set entry in the Inspector with its stat's name |
| `Tests/EditMode/StatTestData.cs` | Made-up stats for the tests |
| `Tests/EditMode/StatOrderTests.cs` | The order of add, percentage, override, rounding and limits |
| `Tests/EditMode/StatRemovalTests.cs` | Removing a source |
| `Tests/EditMode/StatLimitTests.cs` | Fixed limits and a limit set by another stat |
| `Tests/EditMode/StatCopyTests.cs` | Copies stay separate |
| `Tests/EditMode/StatNoticeTests.cs` | One notice per real change, none from copies |
| `Tests/EditMode/StatMistakeTests.cs` | Missing, repeated and circular stats are reported |
