using System.Collections.Generic;
using NUnit.Framework;
using SharedEngine.Items;
using static SharedEngine.Inventories.Tests.InventoryTestData;

namespace SharedEngine.Inventories.Tests
{
    public class NoticeTests
    {
        private readonly ItemData wood = Data("Wood", 10);
        private readonly ItemData rope = Data("Rope");

        [Test]
        public void OneNoticePerKindAfterTheWholeExchange()
        {
            var inventory = new Inventory();
            inventory.AddItem(wood, 15);
            var notices = new List<(ItemData, int, int, int)>();
            inventory.CountChanged += inventoryChange => notices.Add((inventoryChange.ItemData,
                inventoryChange.OldCount, inventoryChange.NewCount, inventory.CountOf(rope)));

            inventory.Exchange(new[] { new ItemCount(wood, 12) }, new[] { new ItemCount(rope, 2) });

            CollectionAssert.AreEqual(new[] { (wood, 15, 3, 2), (rope, 0, 2, 2) }, notices);
        }

        [Test]
        public void NothingIsToldWhenNothingChanges()
        {
            var inventory = new Inventory(1);
            inventory.AddItem(wood, 5);
            int noticeCount = 0;
            inventory.CountChanged += _ => noticeCount++;

            inventory.AddItem(rope, 1);
            inventory.CanExchange(new[] { new ItemCount(wood, 1) }, new ItemCount[0]);
            inventory.Exchange(new[] { new ItemCount(wood, 1) }, new[] { new ItemCount(wood, 1) });

            Assert.AreEqual(0, noticeCount);
        }

        [Test]
        public void ClearingTellsEveryKind()
        {
            var inventory = new Inventory();
            inventory.AddItem(wood, 5);
            inventory.AddItem(rope, 1);
            var newCounts = new List<int>();
            inventory.CountChanged += inventoryChange => newCounts.Add(inventoryChange.NewCount);

            inventory.Clear();

            CollectionAssert.AreEqual(new[] { 0, 0 }, newCounts);
            Assert.IsEmpty(inventory.InventoryItems);
        }

        [Test]
        public void BothInventoriesHaveChangedBeforeAMoveTells()
        {
            var chest = new Inventory();
            var bag = new Inventory();
            chest.AddItem(wood, 5);
            var totals = new List<int>();
            chest.CountChanged += _ => totals.Add(chest.CountOf(wood) + bag.CountOf(wood));
            bag.CountChanged += _ => totals.Add(chest.CountOf(wood) + bag.CountOf(wood));

            chest.MoveItem(chest.InventoryItems[0], 2, bag);

            CollectionAssert.AreEqual(new[] { 5, 5 }, totals);
        }
    }
}
