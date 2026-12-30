using System.Collections.Generic;
using System.Linq;
using Game.Data;
using Game.Data.Editor;
using SharedEngine.Items;
using UnityEditor;
using UnityEngine;

namespace Game.Cards.Editor
{
    /// <summary>Creates, duplicates and deletes cards and effects.</summary>
    public class CardAssetCommands
    {
        private readonly CardCatalog catalog;

        private readonly CreationHistory history;
        private readonly HashSet<string> createdGuids;

        public CardAssetCommands(CardCatalog catalog, CreationHistory history = null)
        {
            this.catalog = catalog;
            this.history = history != null ? history : ScriptableObject.CreateInstance<CreationHistory>();
            createdGuids = new HashSet<string>(this.history.AssetGuids);
        }

        /// <summary>Deletes the files of the cards and effects whose creation has been undone.</summary>
        public void DeleteUndone()
        {
            foreach (var assetGuid in createdGuids.Except(history.AssetGuids).ToList())
            {
                createdGuids.Remove(assetGuid);
                var asset = AssetDatabase.LoadAssetAtPath<DataDefinition>(AssetDatabase.GUIDToAssetPath(assetGuid));
                if (asset is CardDefinition card)
                {
                    Delete(card);
                }
                else if (asset is CardEffectDefinition effect)
                {
                    Delete(effect);
                }
            }
        }

        public CardDefinition CreateCard(CardType cardType)
        {
            CardDefinition card = cardType switch
            {
                CardType.Monster => ScriptableObject.CreateInstance<MonsterCard>(),
                CardType.Equipment => ScriptableObject.CreateInstance<EquipmentCard>(),
                _ => ScriptableObject.CreateInstance<AbilityCard>()
            };
            card.id = catalog.NextCardId(cardType);
            card.displayName = Unused($"New {cardType.ToString().ToLowerInvariant()}",
                catalog.Cards.Select(other => other.displayName));
            card.defaultCopies = 1;
            var rangeFromHero = 0;
            if (card is MonsterCard monster)
            {
                monster.behaviour = catalog.Database.behaviours.FirstOrDefault();
                monster.creatureStatSet = CombatStatSets.Creature(null, 1, 1, 1, 1, 1);
            }
            else if (card is AbilityCard)
            {
                rangeFromHero = 3;
            }

            card.cardStatSet = CombatStatSets.Card(null, 1, rangeFromHero);
            var folder = Folder($"{CardAssets.CardFolder(catalog.Root)}/{CardNames.Cards(cardType)}");
            AssetDatabase.CreateAsset(card, $"{folder}/{CardCatalog.FileName(card)}.asset");
            Added(card);
            Record(card);
            return card;
        }

        public CardDefinition Duplicate(CardDefinition card)
        {
            var id = catalog.NextCardId(card.CardType);
            var name = Unused($"{card.displayName} copy", catalog.Cards.Select(other => other.displayName));
            var copy = Copy(card, id, name);
            if (copy is MonsterCard monster)
            {
                // Drops are rows of the sheet, which the new card has none of.
                monster.drops = System.Array.Empty<ItemCount>();
            }

            Added(copy);
            Record(copy);
            return copy;
        }

        /// <summary>False, deleting nothing, while something still uses the card.</summary>
        public bool Delete(CardDefinition card)
        {
            if (CardUsage.Of(card, catalog.Database).Count > 0)
            {
                return false;
            }

            catalog.Cards.Remove(card);
            catalog.ListCards();
            AssetDatabase.DeleteAsset(AssetDatabase.GetAssetPath(card));
            return true;
        }

        public CardEffectDefinition CreateEffect(CardType cardType)
        {
            var effect = ScriptableObject.CreateInstance<CardEffectDefinition>();
            effect.id = catalog.NextEffectId();
            effect.displayName = Unused("New effect", catalog.Effects.Select(other => other.displayName));
            effect.cardType = cardType;
            effect.description = "";
            CardEffectRules.Fit(effect, catalog.AbilityScripts.Values.OrderBy(script => script.name));
            var folder = Folder(CardAssets.EffectFolder(catalog.Root));
            AssetDatabase.CreateAsset(effect, $"{folder}/{CardCatalog.FileName(effect)}.asset");
            List(effect);
            Record(effect);
            return effect;
        }

        public CardEffectDefinition Duplicate(CardEffectDefinition effect)
        {
            var id = catalog.NextEffectId();
            var name = Unused($"{effect.displayName} copy", catalog.Effects.Select(other => other.displayName));
            var copy = Copy(effect, id, name);
            List(copy);
            Record(copy);
            return copy;
        }

        /// <summary>False, deleting nothing, while a card has the effect.</summary>
        public bool Delete(CardEffectDefinition effect)
        {
            if (CardUsage.Of(effect, catalog.Cards).Count > 0)
            {
                return false;
            }

            catalog.Effects.Remove(effect);
            AssetDatabase.DeleteAsset(AssetDatabase.GetAssetPath(effect));
            return true;
        }

        private void Record(DataDefinition definition)
        {
            var assetGuid = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(definition));
            createdGuids.Add(assetGuid);
            history.Add(assetGuid);
        }

        private void Added(CardDefinition card)
        {
            OwnedSubAssets.Save(card);
            // Creating the file can make the window read all cards again, which already lists this one.
            if (!catalog.Cards.Contains(card))
            {
                catalog.Cards.Add(card);
            }

            catalog.Cards.Sort((first, second) => string.CompareOrdinal(first.id, second.id));
            catalog.Refresh(card);
            catalog.ListCards();
            AssetDatabase.SaveAssets();
        }

        private void List(CardEffectDefinition effect)
        {
            if (!catalog.Effects.Contains(effect))
            {
                catalog.Effects.Add(effect);
            }
        }

        private static T Copy<T>(T original, string id, string name) where T : DataDefinition
        {
            var originalPath = AssetDatabase.GetAssetPath(original);
            // Changes not yet saved belong to the copy too.
            AssetDatabase.SaveAssetIfDirty(original);
            var folder = originalPath.Substring(0, originalPath.LastIndexOf('/'));
            var path = AssetDatabase.GenerateUniqueAssetPath($"{folder}/{id}.asset");
            AssetDatabase.CopyAsset(originalPath, path);
            var copy = AssetDatabase.LoadAssetAtPath<T>(path);
            copy.id = id;
            copy.displayName = name;
            EditorUtility.SetDirty(copy);
            CardCatalog.MatchFileName(copy);
            return copy;
        }

        private static string Unused(string name, IEnumerable<string> usedNames)
        {
            var used = new HashSet<string>(usedNames);
            var candidate = name;
            for (var number = 2; used.Contains(candidate); number++)
            {
                candidate = $"{name} {number}";
            }

            return candidate;
        }

        private static string Folder(string path)
        {
            if (!AssetDatabase.IsValidFolder(path))
            {
                var split = path.LastIndexOf('/');
                AssetDatabase.CreateFolder(Folder(path.Substring(0, split)), path.Substring(split + 1));
            }

            return path;
        }
    }
}
