using System.Collections.Generic;
using SharedEngine.Items;
using UnityEngine;

namespace SharedEngine.Crafting.TestScene
{
    /// <summary>Tries crafting from the component's menu in Play mode and logs what happened.</summary>
    public class CraftingTestDriver : MonoBehaviour
    {
        [SerializeField]
        private CraftingComponent craftingComponent;

        [SerializeField]
        private TestSceneContainer testSceneContainer;

        /// <summary>The recipe the menu actions use.</summary>
        [SerializeField]
        private CraftingRecipe craftingRecipe;

        [SerializeField, Min(1)]
        private int craftCount = 1;

        /// <summary>Every item the log lists.</summary>
        [SerializeField]
        private List<ItemData> loggedItems = new List<ItemData>();

        private void OnEnable() => craftingComponent.Crafted += LogCrafted;

        private void OnDisable() => craftingComponent.Crafted -= LogCrafted;

        private void Start() =>
            Debug.Log("Crafting test: enter your choices on this object, then use the menu of Crafting Test Driver.");

        [ContextMenu("Check")]
        private void Check()
        {
            if (IsPlaying())
                Debug.Log($"Check {Describe()}: " +
                    craftingComponent.CheckCrafting(craftingRecipe, testSceneContainer, craftCount));
        }

        [ContextMenu("Craft")]
        private void Craft()
        {
            if (!IsPlaying())
                return;
            CraftingRefusal craftingRefusal =
                craftingComponent.Craft(craftingRecipe, testSceneContainer, craftCount);
            Debug.Log($"Craft {Describe()}: {craftingRefusal}");
            LogInventory();
        }

        [ContextMenu("Count craftable")]
        private void CountCraftable()
        {
            if (IsPlaying())
                Debug.Log($"'{craftingRecipe.displayName}' can be crafted " +
                    $"{craftingRecipe.CountCraftable(testSceneContainer)} times with these items.");
        }

        [ContextMenu("Learn recipe")]
        private void LearnRecipe()
        {
            if (!IsPlaying())
                return;
            craftingComponent.AddRecipe(craftingRecipe);
            Debug.Log($"Learned '{craftingRecipe.displayName}'.");
        }

        [ContextMenu("Forget recipe")]
        private void ForgetRecipe()
        {
            if (!IsPlaying())
                return;
            craftingComponent.RemoveRecipe(craftingRecipe);
            Debug.Log($"Forgot '{craftingRecipe.displayName}'.");
        }

        [ContextMenu("Log inventory")]
        private void LogInventory()
        {
            if (!IsPlaying())
                return;
            var lines = new List<string>();
            foreach (ItemData itemData in loggedItems)
                lines.Add($"{itemData.displayName} {testSceneContainer.CountOf(itemData)}");
            Debug.Log("Inventory: " + string.Join(", ", lines));
        }

        [ContextMenu("Restore starting items")]
        private void RestoreStartingItems()
        {
            if (!IsPlaying())
                return;
            testSceneContainer.RestoreStartingItems();
            LogInventory();
        }

        private void LogCrafted(CraftingRecipe craftedRecipe, int craftedCount) =>
            Debug.Log($"Crafted notice: '{craftedRecipe.displayName}' x{craftedCount}.");

        private string Describe() => $"'{craftingRecipe.displayName}' x{craftCount}";

        private static bool IsPlaying()
        {
            if (!Application.isPlaying)
                Debug.Log("Press Play first.");
            return Application.isPlaying;
        }
    }
}
