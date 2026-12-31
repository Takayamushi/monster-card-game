using System.Collections.Generic;
using System.Linq;
using SharedEngine.Abilities;
using SharedEngine.Crafting;
using SharedEngine.Stats;
using UnityEditor;
using UnityEngine;

namespace Game.Data.Editor
{
    /// <summary>
    /// Keeps what an asset owns inside its file, so it moves and goes with it: stat sets, a card's abilities and
    /// their effects, and the card item a recipe makes.
    /// </summary>
    public static class OwnedSubAssets
    {
        /// <summary>The asset and everything it owns.</summary>
        public static IEnumerable<Object> With(Object asset) => Owned(asset).Prepend(asset);

        /// <summary>An asset's values, with those of everything inside it, to tell whether it changed.</summary>
        public static string Snapshot(Object asset) =>
            string.Join("\n", With(asset).Select(EditorJsonUtility.ToJson));

        /// <summary>Whether the file still holds something the asset no longer has.</summary>
        public static bool HasUnused(Object asset) => Unused(asset).Any();

        /// <summary>Adds what is new to the asset's file and removes what it no longer has.</summary>
        public static void Save(Object asset)
        {
            var owned = Owned(asset).ToList();
            foreach (var subAsset in Unused(asset).ToList())
            {
                Object.DestroyImmediate(subAsset, true);
                EditorUtility.SetDirty(asset);
            }

            foreach (var subAsset in owned)
            {
                if (!AssetDatabase.Contains(subAsset))
                {
                    AssetDatabase.AddObjectToAsset(subAsset, asset);
                    EditorUtility.SetDirty(asset);
                }

                EditorUtility.SetDirty(subAsset);
            }
        }

        private static IEnumerable<Object> Unused(Object asset)
        {
            var owned = Owned(asset).ToList();
            return AssetDatabase.LoadAllAssetsAtPath(AssetDatabase.GetAssetPath(asset))
                .Where(subAsset => subAsset is StatSet || subAsset is CardAbilityDefinition
                    || subAsset is AbilityEffect || subAsset is CardGameItemData)
                .Where(subAsset => !owned.Contains(subAsset));
        }

        private static IEnumerable<Object> Owned(Object asset)
        {
            if (asset is IStatSetOwner statSetOwner)
            {
                foreach (var statSet in statSetOwner.StatSets.Where(statSet => statSet != null))
                {
                    yield return statSet;
                }
            }

            if (asset is CraftingRecipe recipe)
            {
                var cardGameItems = recipe.outputItems.Select(output => output.itemData).OfType<CardGameItemData>();
                foreach (var cardGameItem in cardGameItems)
                {
                    yield return cardGameItem;
                }
            }

            if (asset is CardDefinition card)
            {
                foreach (var cardAbility in card.AllAbilities)
                {
                    yield return cardAbility;
                    foreach (var abilityEffect in cardAbility.abilityEffects)
                    {
                        yield return abilityEffect;
                    }
                }
            }
        }
    }
}
