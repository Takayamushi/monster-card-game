# Crafting

Recipes that turn items into other items, and the recipes an object knows.

Uses [Items](../Items/README.md): copy both folders. It reaches any inventory through `IItemContainer`, so it does not need Inventories.

Assemblies: `SharedEngine.Crafting.Model`, `SharedEngine.Crafting.Controller`.

Tests: `SharedEngine.Crafting.EditModeTests`, `SharedEngine.Crafting.TestScene` (the hand-try scene).

## Code map

Update it in the same change that adds a script or changes what one does.

| Script | Role |
| --- | --- |
| `Model/CraftingItem.cs` | One input or output of a recipe: item data and a count |
| `Model/CraftingRefusal.cs` | Why a recipe cannot be crafted |
| `Model/CraftingRecipe.cs` | A recipe asset with its name, description and icon; checks and crafts through `IItemContainer`, and reports mistakes in it |
| `Controller/CraftingComponent.cs` | The recipes one object knows; crafts with them and tells when it did |
| `Tests/EditMode/TestItemContainer.cs` | A made-up container, so Crafting is tested without Inventory |
| `Tests/EditMode/CraftingTestData.cs` | Made-up items and a recipe |
| `Tests/EditMode/CraftingRecipeTests.cs` | Crafting, refusals that change nothing and each mistake |
| `Tests/EditMode/CraftingComponentTests.cs` | Known recipes and notices |
| `Tests/Scene/TestSceneContainer.cs` | The stand-in inventory of the test scene `CraftingTest.unity` beside it |
| `Tests/Scene/CraftingTestDriver.cs` | Tries crafting in that scene from its component menu and logs the results |
