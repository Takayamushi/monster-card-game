using System.Collections.Generic;
using System.Linq;
using SharedEngine.Stats;
using UnityEditor;
using UnityEngine;

namespace Game.Data.Editor
{
    /// <summary>Keeps an asset's stat sets inside its file, so they move and go with it.</summary>
    public static class StatSetAssets
    {
        /// <summary>The asset and the stat sets it has.</summary>
        public static IEnumerable<Object> With(Object asset) => asset is IStatSetOwner owner
            ? owner.StatSets.Where(statSet => statSet != null).Cast<Object>().Prepend(asset)
            : new[] { asset };

        /// <summary>Adds new sets to the asset's file and removes those it no longer has.</summary>
        public static void Save(Object asset)
        {
            if (!(asset is IStatSetOwner owner))
            {
                return;
            }

            var path = AssetDatabase.GetAssetPath(asset);
            var statSets = owner.StatSets.Where(statSet => statSet != null).ToList();
            var unused = AssetDatabase.LoadAllAssetsAtPath(path).OfType<StatSet>()
                .Where(statSet => !statSets.Contains(statSet)).ToList();
            foreach (var statSet in unused)
            {
                Object.DestroyImmediate(statSet, true);
                EditorUtility.SetDirty(asset);
            }

            foreach (var statSet in statSets)
            {
                if (!AssetDatabase.Contains(statSet))
                {
                    AssetDatabase.AddObjectToAsset(statSet, asset);
                    EditorUtility.SetDirty(asset);
                }

                EditorUtility.SetDirty(statSet);
            }
        }
    }
}
