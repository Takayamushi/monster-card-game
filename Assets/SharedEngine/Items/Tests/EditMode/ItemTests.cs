using System;
using NUnit.Framework;

namespace SharedEngine.Items.Tests
{
    public class ItemTests
    {
        [Test]
        public void CreatedItemKnowsItsData()
        {
            ItemData itemData = ItemTestData.Data("Wood");

            Item item = itemData.CreateItem();

            Assert.AreSame(itemData, item.ItemData);
        }

        [Test]
        public void ItemWithoutDataIsAMistake()
        {
            Assert.Throws<ArgumentNullException>(() => new Item(null));
        }

        [Test]
        public void PlainItemsOfTheSameDataStack()
        {
            ItemData itemData = ItemTestData.Data("Wood");

            Assert.IsTrue(itemData.CreateItem().CanStackWith(itemData.CreateItem()));
        }

        [Test]
        public void ItemsOfDifferentDataDoNotStack()
        {
            Item wood = ItemTestData.Data("Wood").CreateItem();
            Item rope = ItemTestData.Data("Rope").CreateItem();

            Assert.IsFalse(wood.CanStackWith(rope));
            Assert.IsFalse(wood.CanStackWith(null));
        }
    }
}
