using Game.Data.Editor;
using UnityEditor;
using UnityEngine;

namespace Game.Data.Tests
{
    /// <summary>The cards the sample sheet names, saved where the import looks for them.</summary>
    public static class SampleCards
    {
        public static void Create(string root)
        {
            var hound = ScriptableObject.CreateInstance<MonsterCard>();
            hound.creatureStatSet = CombatStatSets.Creature(null, 5, 3, 3, 1, 4);
            Save(root, hound, "MON-001", "Hound", 3, 0, 1);

            Save(root, ScriptableObject.CreateInstance<EquipmentCard>(), "EQP-001", "Blade", 1, 0, 1);
            Save(root, ScriptableObject.CreateInstance<AbilityCard>(), "ABL-001", "Snare", 2, 3, 0);
        }

        public static void Save(string root, CardDefinition card, string id, string displayName, int manaCost,
            int rangeFromHero, int defaultCopies)
        {
            card.id = id;
            card.displayName = displayName;
            card.cardStatSet = CombatStatSets.Card(null, manaCost, rangeFromHero);
            card.defaultCopies = defaultCopies;
            var folder = CardAssets.CardFolder(root);
            if (!AssetDatabase.IsValidFolder(root))
            {
                var split = root.LastIndexOf('/');
                AssetDatabase.CreateFolder(root.Substring(0, split), root.Substring(split + 1));
            }

            if (!AssetDatabase.IsValidFolder(folder))
            {
                AssetDatabase.CreateFolder(root, "Cards");
            }

            AssetDatabase.CreateAsset(card, $"{folder}/{id} {displayName}.asset");
            OwnedSubAssets.Save(card);
            AssetDatabase.SaveAssetIfDirty(card);
        }
    }
}
