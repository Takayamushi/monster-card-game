using System.Text.RegularExpressions;
using NUnit.Framework;
using SharedEngine.Items;
using UnityEngine;
using UnityEngine.TestTools;
using static SharedEngine.Inventories.Tests.InventoryTestData;

namespace SharedEngine.Inventories.Tests
{
    /// <summary>The component and the global inventory.</summary>
    public class InventoryOwnerTests
    {
        private readonly ItemData wood = Data("Wood", 10);
        private GameObject gameObject;

        [TearDown]
        public void CleanUp()
        {
            if (gameObject != null) Object.DestroyImmediate(gameObject);
            InventorySystem.Inventory.Clear();
        }

        [Test]
        public void TheComponentStartsWithItsSlotsAndItems()
        {
            InventoryComponent inventoryComponent = Component();
            inventoryComponent.maximumSlots = 2;
            inventoryComponent.startingItems.Add(new ItemCount(wood, 12));

            Assert.AreEqual(2, inventoryComponent.Inventory.MaximumSlots);
            Assert.AreEqual(12, inventoryComponent.CountOf(wood));
        }

        [Test]
        public void StartingItemsThatDoNotFitAreReported()
        {
            InventoryComponent inventoryComponent = Component();
            inventoryComponent.maximumSlots = 1;
            inventoryComponent.startingItems.Add(new ItemCount(wood, 12));

            LogAssert.Expect(LogType.Error, new Regex("no room"));

            Assert.AreEqual(0, inventoryComponent.CountOf(wood));
        }

        [Test]
        public void TheGlobalInventoryIsSharedByItsHelpers()
        {
            Assert.IsTrue(InventorySystem.AddItem(wood, 5));
            Assert.IsTrue(InventorySystem.RemoveItem(wood, 2));

            Assert.AreEqual(3, InventorySystem.CountOf(wood));
            Assert.AreEqual(3, InventorySystem.Inventory.CountOf(wood));
        }

        private InventoryComponent Component()
        {
            gameObject = new GameObject("Chest");
            return gameObject.AddComponent<InventoryComponent>();
        }
    }
}
