# Inventories

Items held in slots, for the whole game or for one object.

Uses [Items](../Items/README.md): copy both folders.

Assemblies: `SharedEngine.Inventories.Model`, `SharedEngine.Inventories.Controller`.

Tests: `SharedEngine.Inventories.EditModeTests`, `SharedEngine.Inventories.TestScene` (the hand-try scene).

## Code map

Update it in the same change that adds a script or changes what one does.

| Script | Role |
| --- | --- |
| `Model/Inventory.cs` | Items in slots: adding, removing, moving and exchanging, all or nothing, with change notices |
| `Model/InventoryItem.cs` | One slot: an item and its count |
| `Model/InventoryChange.cs` | What a change notice says |
| `Model/InventorySystem.cs` | The global inventory and its helpers |
| `Controller/InventoryComponent.cs` | An object's own inventory, with its slots and starting items |
| `Tests/EditMode/InventoryTestData.cs` | Made-up items |
| `Tests/EditMode/AddAndRemoveTests.cs` | Slots, stacks, order and what fits |
| `Tests/EditMode/ExchangeAndMoveTests.cs` | Exchanges and moving, and refusals that change nothing |
| `Tests/EditMode/NoticeTests.cs` | Notices after the whole change |
| `Tests/EditMode/InventoryOwnerTests.cs` | Starting items and the global inventory |
| `Tests/Scene/InventoryTester.cs` | Tries the inventory by hand in `InventoryTestScene.unity` beside it, from its component menu |
