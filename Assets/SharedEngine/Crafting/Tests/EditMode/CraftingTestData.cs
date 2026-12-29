using SharedEngine.Items;
using UnityEngine;

namespace SharedEngine.Crafting.Tests
{
    /// <summary>Made-up items and a recipe, new for each test.</summary>
    internal sealed class CraftingTestData
    {
        public readonly ItemData Wood = Item("Wood");
        public readonly ItemData Rope = Item("Rope");
        public readonly ItemData Axe = Item("Axe");

        /// <summary>2 wood and 1 rope make 1 axe.</summary>
        public readonly CraftingRecipe AxeRecipe;

        public CraftingTestData()
        {
            AxeRecipe = ScriptableObject.CreateInstance<CraftingRecipe>();
            AxeRecipe.name = "Axe recipe";
            AxeRecipe.inputItems.Add(new CraftingItem(Wood, 2));
            AxeRecipe.inputItems.Add(new CraftingItem(Rope, 1));
            AxeRecipe.outputItems.Add(new CraftingItem(Axe, 1));
        }

        public static ItemData Item(string itemName)
        {
            var itemData = ScriptableObject.CreateInstance<ItemData>();
            itemData.name = itemName;
            return itemData;
        }

        public TestItemContainer Container(int woodCount, int ropeCount)
        {
            var itemContainer = new TestItemContainer();
            if (woodCount > 0)
                itemContainer.Add(Wood, woodCount);
            if (ropeCount > 0)
                itemContainer.Add(Rope, ropeCount);
            return itemContainer;
        }
    }
}
