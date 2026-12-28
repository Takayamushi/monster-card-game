using System.Collections.Generic;
using System.Linq;
using SharedEngine.Abilities;
using SharedEngine.Stats;
using UnityEditor;
using UnityEngine;

namespace Game.Data.Editor
{
    /// <summary>
    /// Keeps what an asset owns inside its file, so it moves and goes with it: stat sets, and a card's abilities and
    /// their effects.
    /// </summary>
    public static class OwnedSubAssets
    {
        /// <summary>The asset and everything it owns.</summary>
        public static IEnumerable<Object> With(Object asset) => Owned(asset).Prepend(asset);

        /// <summary>Adds what is new to the asset's file and removes what it no longer has.</summary>
        public static void Save(Object asset)
        {
            var path = AssetDatabase.GetAssetPath(asset);
            var owned = Owned(asset).ToList();
            var unused = AssetDatabase.LoadAllAssetsAtPath(path)
                .Where(subAsset => subAsset is StatSet || subAsset is CardAbilityDefinition
                    || subAsset is AbilityEffect)
                .Where(subAsset => !owned.Contains(subAsset))
                .ToList();
            foreach (var subAsset in unused)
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

        private static IEnumerable<Object> Owned(Object asset)
        {
            if (asset is IStatSetOwner statSetOwner)
            {
                foreach (var statSet in statSetOwner.StatSets.Where(statSet => statSet != null))
                {
                    yield return statSet;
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
