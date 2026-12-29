using System;
using NUnit.Framework;

namespace SharedEngine.Crafting.Tests
{
    public class CraftingRecipeTests
    {
        private CraftingTestData testData;

        [SetUp]
        public void SetUp() => testData = new CraftingTestData();

        [Test]
        public void CraftUsesUpTheInputsAndAddsTheOutputs()
        {
            TestItemContainer itemContainer = testData.Container(5, 1);

            Assert.AreEqual(CraftingRefusal.None, testData.AxeRecipe.Craft(itemContainer));

            AssertCounts(itemContainer, 3, 0, 1);
        }

        [Test]
        public void SeveralAreCraftedAtOnce()
        {
            TestItemContainer itemContainer = testData.Container(7, 3);

            Assert.AreEqual(CraftingRefusal.None, testData.AxeRecipe.Craft(itemContainer, 3));

            AssertCounts(itemContainer, 1, 0, 3);
        }

        [TestCase(0, 0, 0)]
        [TestCase(1, 5, 0)]
        [TestCase(7, 2, 2)]
        [TestCase(5, 9, 2)]
        public void CountCraftableFollowsTheScarcestInput(int woodCount, int ropeCount, int craftableCount)
        {
            Assert.AreEqual(craftableCount,
                testData.AxeRecipe.CountCraftable(testData.Container(woodCount, ropeCount)));
        }

        [Test]
        public void TooFewItemsRefuseAndChangeNothing()
        {
            TestItemContainer itemContainer = testData.Container(5, 1);

            Assert.AreEqual(CraftingRefusal.NotEnoughItems, testData.AxeRecipe.CheckCrafting(itemContainer, 2));
            Assert.AreEqual(CraftingRefusal.NotEnoughItems, testData.AxeRecipe.Craft(itemContainer, 2));

            AssertCounts(itemContainer, 5, 1, 0);
        }

        [Test]
        public void NoRoomForTheOutputsRefusesAndChangesNothing()
        {
            TestItemContainer itemContainer = testData.Container(5, 2);
            itemContainer.MaximumKinds = 2;

            Assert.AreEqual(1, testData.AxeRecipe.CountCraftable(testData.Container(2, 1)));
            Assert.AreEqual(CraftingRefusal.NotEnoughSpace, testData.AxeRecipe.CheckCrafting(itemContainer));
            Assert.AreEqual(CraftingRefusal.NotEnoughSpace, testData.AxeRecipe.Craft(itemContainer));

            AssertCounts(itemContainer, 5, 2, 0);
        }

        [Test]
        public void UsingUpTheInputsCanMakeRoomForTheOutput()
        {
            TestItemContainer itemContainer = testData.Container(2, 1);
            itemContainer.MaximumKinds = 2;

            Assert.AreEqual(CraftingRefusal.None, testData.AxeRecipe.Craft(itemContainer));

            AssertCounts(itemContainer, 0, 0, 1);
            Assert.AreEqual(1, itemContainer.KindCount);
        }

        [Test]
        public void MoreThanACountCanSayNeverFits()
        {
            testData.AxeRecipe.outputItems[0] = new CraftingItem(testData.Axe, int.MaxValue);

            Assert.AreEqual(CraftingRefusal.NotEnoughSpace,
                testData.AxeRecipe.Craft(testData.Container(4, 2), 2));
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void CraftingFewerThanOnceIsAMistake(int craftCount)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => testData.AxeRecipe.Craft(testData.Container(5, 1), craftCount));
        }

        [Test]
        public void AnEmptyInputListIsAMistake()
        {
            testData.AxeRecipe.inputItems.Clear();
            AssertMistake();
        }

        [Test]
        public void AnEmptyOutputListIsAMistake()
        {
            testData.AxeRecipe.outputItems.Clear();
            AssertMistake();
        }

        [Test]
        public void AMissingItemIsAMistake()
        {
            testData.AxeRecipe.inputItems[0] = new CraftingItem(null, 1);
            AssertMistake();
        }

        [Test]
        public void ACountBelowOneIsAMistake()
        {
            testData.AxeRecipe.outputItems[0] = new CraftingItem(testData.Axe, 0);
            AssertMistake();
        }

        [Test]
        public void TheSameItemTwiceInOneListIsAMistake()
        {
            testData.AxeRecipe.inputItems.Add(new CraftingItem(testData.Wood, 1));
            AssertMistake();
        }

        private void AssertMistake()
        {
            TestItemContainer itemContainer = testData.Container(5, 1);

            var mistake = Assert.Throws<InvalidOperationException>(() => testData.AxeRecipe.Craft(itemContainer));

            StringAssert.Contains("Axe recipe", mistake.Message);
            AssertCounts(itemContainer, 5, 1, 0);
        }

        private void AssertCounts(TestItemContainer itemContainer, int woodCount, int ropeCount, int axeCount)
        {
            Assert.AreEqual(woodCount, itemContainer.CountOf(testData.Wood), "Wood");
            Assert.AreEqual(ropeCount, itemContainer.CountOf(testData.Rope), "Rope");
            Assert.AreEqual(axeCount, itemContainer.CountOf(testData.Axe), "Axe");
        }
    }
}
