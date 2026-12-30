# Items

Kinds of item as assets, the items made from them and the interface of anything that holds them.

Uses no other system.

Assemblies: `SharedEngine.Items.Model`.

Tests: `SharedEngine.Items.EditModeTests`.

## Code map

Update it in the same change that adds a script or changes what one does.

| Script | Role |
| --- | --- |
| `Model/ItemData.cs` | One kind of item as an asset: name, description, icon and maximum stack; makes its items |
| `Model/Item.cs` | The actual item, and which items stack |
| `Model/ItemCount.cs` | A kind of item and how many |
| `Model/IItemContainer.cs` | Anything that holds items: counting and all-or-nothing exchanges |
| `Tests/EditMode/ItemTestData.cs` | Made-up items |
| `Tests/EditMode/ItemTests.cs` | Which items stack, and items knowing their data |
