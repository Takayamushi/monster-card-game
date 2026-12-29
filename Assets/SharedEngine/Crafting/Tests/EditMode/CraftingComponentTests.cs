using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace SharedEngine.Crafting.Tests
{
    public class CraftingComponentTests
    {
        private CraftingTestData testData;
        private CraftingComponent workbench;
        private List<(CraftingRecipe, int)> notices;

        [SetUp]
        public void SetUp()
        {
            testData = new CraftingTestData();
            workbench = new GameObject("Workbench").AddComponent<CraftingComponent>();
            notices = new List<(CraftingRecipe, int)>();
            workbench.Crafted += (craftingRecipe, craftCount) => notices.Add((craftingRecipe, craftCount));
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(workbench.gameObject);

        [Test]
        public void AnUnknownRecipeIsRefused()
        {
            TestItemContainer itemContainer = testData.Container(5, 1);

            Assert.AreEqual(CraftingRefusal.RecipeNotKnown,
                workbench.CheckCrafting(testData.AxeRecipe, itemContainer));
            Assert.AreEqual(CraftingRefusal.RecipeNotKnown, workbench.Craft(testData.AxeRecipe, itemContainer));

            Assert.AreEqual(5, itemContainer.CountOf(testData.Wood));
            Assert.IsEmpty(notices);
        }

        [Test]
        public void CraftingSeveralGivesOneNotice()
        {
            workbench.AddRecipe(testData.AxeRecipe);
            TestItemContainer itemContainer = testData.Container(4, 2);

            Assert.AreEqual(CraftingRefusal.None, workbench.Craft(testData.AxeRecipe, itemContainer, 2));

            Assert.AreEqual(2, itemContainer.CountOf(testData.Axe));
            CollectionAssert.AreEqual(new[] { (testData.AxeRecipe, 2) }, notices);
        }

        [Test]
        public void ARefusalGivesNoNotice()
        {
            workbench.AddRecipe(testData.AxeRecipe);

            Assert.AreEqual(CraftingRefusal.NotEnoughItems,
                workbench.Craft(testData.AxeRecipe, testData.Container(1, 1)));

            Assert.IsEmpty(notices);
        }

        [Test]
        public void ARecipeIsListedOnceAndCanBeForgotten()
        {
            workbench.AddRecipe(testData.AxeRecipe);
            workbench.AddRecipe(testData.AxeRecipe);
            CollectionAssert.AreEqual(new[] { testData.AxeRecipe }, workbench.KnownRecipes);

            workbench.RemoveRecipe(testData.AxeRecipe);

            Assert.IsEmpty(workbench.KnownRecipes);
        }
    }
}
