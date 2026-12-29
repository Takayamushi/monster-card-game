using NUnit.Framework;
using SharedEngine.Items;
using UnityEngine;
using static SharedEngine.Inventories.Tests.InventoryTestData;

namespace SharedEngine.Inventories.Tests
{
    public class ExchangeAndMoveTests
    {
        private readonly ItemData wood = Data("Wood", 10);
        private readonly ItemData rope = Data("Rope");
        private readonly ItemData axe = Data("Axe", 1);

        [Test]
        public void AnExchangeCanUseTheSlotItFrees()
        {
            var inventory = new Inventory(2);
            inventory.AddItem(wood, 2);
            inventory.AddItem(rope, 1);
            ItemCount[] inputs = { new ItemCount(wood, 1), new ItemCount(rope, 1) };
            ItemCount[] outputs = { new ItemCount(axe, 1) };

            Assert.IsTrue(inventory.CanExchange(inputs, outputs));
            Assert.AreEqual(1, inventory.CountOf(rope));
            Assert.IsTrue(inventory.Exchange(inputs, outputs));

            Assert.AreEqual(1, inventory.CountOf(wood));
            Assert.AreEqual(0, inventory.CountOf(rope));
            Assert.AreEqual(1, inventory.CountOf(axe));
        }

        [Test]
        public void ARefusedExchangeChangesNothing()
        {
            var inventory = new Inventory(1);
            inventory.AddItem(wood, 5);
            InventoryItem woodSlot = inventory.InventoryItems[0];

            Assert.IsFalse(inventory.Exchange(new[] { new ItemCount(wood, 4) }, new[] { new ItemCount(axe, 1) }));
            Assert.IsFalse(inventory.Exchange(new[] { new ItemCount(wood, 5), new ItemCount(rope, 1) },
                new[] { new ItemCount(axe, 1) }));

            Assert.AreSame(woodSlot, inventory.InventoryItems[0]);
            CollectionAssert.AreEqual(new[] { 5 }, Counts(inventory));
        }

        [Test]
        public void MovingKeepsTheSameItem()
        {
            var sword = ScriptableObject.CreateInstance<SingleItemData>();
            var chest = new Inventory();
            var bag = new Inventory();
            chest.AddItem(sword, 1);
            Item item = chest.InventoryItems[0].Item;

            Assert.IsTrue(chest.MoveItem(chest.InventoryItems[0], 1, bag));

            Assert.IsEmpty(chest.InventoryItems);
            Assert.AreSame(item, bag.InventoryItems[0].Item);
        }

        [Test]
        public void MovingPartOfAStackJoinsTheStacksThere()
        {
            var chest = new Inventory();
            var bag = new Inventory();
            chest.AddItem(wood, 8);
            bag.AddItem(wood, 7);

            Assert.IsTrue(chest.MoveItem(chest.InventoryItems[0], 5, bag));

            CollectionAssert.AreEqual(new[] { 3 }, Counts(chest));
            CollectionAssert.AreEqual(new[] { 10, 2 }, Counts(bag));
        }

        [Test]
        public void AMoveThatDoesNotFitChangesNeither()
        {
            var chest = new Inventory();
            var bag = new Inventory(1);
            chest.AddItem(wood, 8);
            bag.AddItem(wood, 7);

            Assert.IsFalse(chest.MoveItem(chest.InventoryItems[0], 4, bag));
            Assert.IsFalse(chest.MoveItem(chest.InventoryItems[0], 9, bag));

            CollectionAssert.AreEqual(new[] { 8 }, Counts(chest));
            CollectionAssert.AreEqual(new[] { 7 }, Counts(bag));
        }
    }
}
