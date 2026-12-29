using System;
using NUnit.Framework;
using UnityEngine;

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

        [Test]
        public void DerivedDataMakesItsOwnItems()
        {
            var itemData = ScriptableObject.CreateInstance<WornItemData>();

            Item item = itemData.CreateItem();

            Assert.IsInstanceOf<WornItem>(item);
            Assert.AreSame(itemData, item.ItemData);
        }

        [Test]
        public void DerivedItemsDoNotStackUnlessTheySaySo()
        {
            var itemData = ScriptableObject.CreateInstance<WornItemData>();
            Item wornItem = itemData.CreateItem();
            var plainItem = new Item(itemData);

            Assert.IsFalse(wornItem.CanStackWith(itemData.CreateItem()));
            Assert.IsFalse(wornItem.CanStackWith(plainItem));
            Assert.IsFalse(plainItem.CanStackWith(wornItem));
        }
    }
}
