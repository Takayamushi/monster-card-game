using System;
using NUnit.Framework;
using SharedEngine.Items;
using UnityEngine;
using static SharedEngine.Inventories.Tests.InventoryTestData;

namespace SharedEngine.Inventories.Tests
{
    public class AddAndRemoveTests
    {
        private readonly ItemData wood = Data("Wood", 10);
        private readonly ItemData rope = Data("Rope");

        [Test]
        public void AddingFillsOldStacksFirstThenFreeSlots()
        {
            var inventory = new Inventory();
            inventory.AddItem(wood, 4);
            inventory.AddItem(wood, 18);

            CollectionAssert.AreEqual(new[] { 10, 10, 2 }, Counts(inventory));
            Assert.AreEqual(22, inventory.CountOf(wood));
        }

        [Test]
        public void WhatDoesNotFitIsNotAddedAtAll()
        {
            var inventory = new Inventory(2);
            inventory.AddItem(wood, 15);

            Assert.IsFalse(inventory.AddItem(wood, 6));
            Assert.IsFalse(inventory.AddItem(rope, 1));
            CollectionAssert.AreEqual(new[] { 10, 5 }, Counts(inventory));
            Assert.AreEqual(5, inventory.CountThatFits(wood));
            Assert.AreEqual(0, inventory.CountThatFits(rope));
            Assert.IsTrue(inventory.AddItem(wood, 5));
        }

        [Test]
        public void ItemsThatDoNotStackTakeASlotEach()
        {
            var sword = ScriptableObject.CreateInstance<SingleItemData>();
            var inventory = new Inventory(3);

            Assert.AreEqual(3, inventory.CountThatFits(sword));
            Assert.IsTrue(inventory.AddItem(sword, 2));
            CollectionAssert.AreEqual(new[] { 1, 1 }, Counts(inventory));
            Assert.AreNotSame(inventory.InventoryItems[0].Item, inventory.InventoryItems[1].Item);
        }

        [Test]
        public void AddingOneItemKeepsThatObject()
        {
            var sword = ScriptableObject.CreateInstance<SingleItemData>();
            var inventory = new Inventory();
            Item item = sword.CreateItem();

            inventory.AddItem(item);

            Assert.AreSame(item, inventory.InventoryItems[0].Item);
        }

        [Test]
        public void RemovingByDataTakesTheOldestFirstAndFreesEmptySlots()
        {
            var inventory = new Inventory();
            inventory.AddItem(wood, 15);
            inventory.AddItem(rope, 1);

            Assert.IsTrue(inventory.RemoveItem(wood, 12));

            CollectionAssert.AreEqual(new[] { 3, 1 }, Counts(inventory));
        }

        [Test]
        public void RemovingBySlotTakesThatExactOne()
        {
            var inventory = new Inventory();
            inventory.AddItem(wood, 15);
            InventoryItem newerSlot = inventory.InventoryItems[1];

            Assert.IsTrue(inventory.RemoveItem(newerSlot, 5));

            CollectionAssert.AreEqual(new[] { 10 }, Counts(inventory));
            Assert.IsFalse(inventory.RemoveItem(newerSlot, 1));
        }

        [Test]
        public void TooFewRemovesNothing()
        {
            var inventory = new Inventory();
            inventory.AddItem(wood, 3);

            Assert.IsFalse(inventory.RemoveItem(wood, 4));
            Assert.IsFalse(inventory.RemoveItem(inventory.InventoryItems[0], 4));
            Assert.AreEqual(3, inventory.CountOf(wood));
            Assert.IsTrue(inventory.HasItem(wood, 3));
            Assert.IsFalse(inventory.HasItem(wood, 4));
        }

        [Test]
        public void LoweringTheSlotsKeepsTheItemsAndAllowsNoNewSlot()
        {
            var inventory = new Inventory();
            inventory.AddItem(wood, 25);

            inventory.MaximumSlots = 1;

            CollectionAssert.AreEqual(new[] { 10, 10, 5 }, Counts(inventory));
            Assert.IsFalse(inventory.AddItem(rope, 1));
            Assert.AreEqual(5, inventory.CountThatFits(wood));
        }

        [Test]
        public void ACountBelowOneIsAMistake()
        {
            var inventory = new Inventory();

            Assert.Throws<ArgumentOutOfRangeException>(() => inventory.AddItem(wood, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => inventory.RemoveItem(wood, -1));
            Assert.Throws<ArgumentOutOfRangeException>(() => inventory.MaximumSlots = -1);
        }
    }
}
