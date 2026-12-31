using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Game.Data.Editor
{
    /// <summary>Finds the card, effect and script assets under a data folder.</summary>
    public static class CardAssets
    {
        public static string CardFolder(string root) => $"{root}/Cards";

        public static string EffectFolder(string root) => $"{root}/CardEffects";

        /// <summary>In the order of their IDs.</summary>
        public static List<CardDefinition> Cards(string root) => Find<CardDefinition>(CardFolder(root))
            .OrderBy(card => card.id, System.StringComparer.Ordinal).ToList();

        /// <summary>In the order of their IDs.</summary>
        public static List<CardEffectDefinition> Effects(string root) => Find<CardEffectDefinition>(EffectFolder(root))
            .OrderBy(effect => effect.id, System.StringComparer.Ordinal).ToList();

        public static Dictionary<string, CardAbilityScript> AbilityScripts(string root) =>
            Find<CardAbilityScript>($"{root}/AbilityScripts").ToDictionary(script => script.name);

        /// <summary>Puts the cards into the game's card lists.</summary>
        public static void List(GameDatabase database, IReadOnlyList<CardDefinition> cards)
        {
            database.monsters = cards.OfType<MonsterCard>().ToArray();
            database.equipment = cards.OfType<EquipmentCard>().ToArray();
            database.abilities = cards.OfType<AbilityCard>().ToArray();
        }

        // A file with objects inside it can be found more than once; only its main asset counts.
        private static IEnumerable<T> Find<T>(string folder) where T : ScriptableObject =>
            !AssetDatabase.IsValidFolder(folder)
                ? Enumerable.Empty<T>()
                : AssetDatabase.FindAssets("t:ScriptableObject", new[] { folder }).Distinct()
                    .Select(guid => AssetDatabase.LoadMainAssetAtPath(AssetDatabase.GUIDToAssetPath(guid)) as T)
                    .Where(asset => asset != null);
    }
}
