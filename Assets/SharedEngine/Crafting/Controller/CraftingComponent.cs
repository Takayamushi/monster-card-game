using System;
using System.Collections.Generic;
using SharedEngine.Items;
using UnityEngine;

namespace SharedEngine.Crafting
{
    /// <summary>The recipes one object knows, such as a workbench, and crafting with them.</summary>
    public class CraftingComponent : MonoBehaviour
    {
        [SerializeField]
        private List<CraftingRecipe> knownRecipes = new List<CraftingRecipe>();

        public IReadOnlyList<CraftingRecipe> KnownRecipes => knownRecipes;

        /// <summary>Raised once per successful call, after the items have changed, with the times crafted.</summary>
        public event Action<CraftingRecipe, int> Crafted;

        /// <summary>Learns a recipe. A recipe already known is not listed twice.</summary>
        public void AddRecipe(CraftingRecipe craftingRecipe)
        {
            if (craftingRecipe == null)
                throw new ArgumentNullException(nameof(craftingRecipe));
            if (!knownRecipes.Contains(craftingRecipe))
                knownRecipes.Add(craftingRecipe);
        }

        public void RemoveRecipe(CraftingRecipe craftingRecipe) =>
            knownRecipes.RemoveAll(knownRecipe => knownRecipe == craftingRecipe);

        public CraftingRefusal CheckCrafting(CraftingRecipe craftingRecipe, IItemContainer itemContainer,
            int craftCount = 1)
        {
            if (craftingRecipe == null)
                throw new ArgumentNullException(nameof(craftingRecipe));
            return knownRecipes.Contains(craftingRecipe)
                ? craftingRecipe.CheckCrafting(itemContainer, craftCount)
                : CraftingRefusal.RecipeNotKnown;
        }

        public CraftingRefusal Craft(CraftingRecipe craftingRecipe, IItemContainer itemContainer, int craftCount = 1)
        {
            CraftingRefusal craftingRefusal = CheckCrafting(craftingRecipe, itemContainer, craftCount);
            if (craftingRefusal != CraftingRefusal.None)
                return craftingRefusal;

            craftingRefusal = craftingRecipe.Craft(itemContainer, craftCount);
            if (craftingRefusal == CraftingRefusal.None)
                Crafted?.Invoke(craftingRecipe, craftCount);
            return craftingRefusal;
        }
    }
}
